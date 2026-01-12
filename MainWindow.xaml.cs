using Edge_tts_sharp;
using LearnLanguages.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Forms.VisualStyles;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;


namespace LearnLanguages
{

    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public ObservableCollection<Language> Languages { get; } = new();
        public ObservableCollection<WordList> WordLists { get; } = new();

        private int? _currentWordListId = null;
        private readonly Random _rng = new Random();
        private readonly List<Edge_tts_sharp.Model.eVoice> voices;
        
        public MainWindow()
        {
            InitializeComponent();

            CB_Language.ItemsSource = Languages;
            CB_Language.DisplayMemberPath = "Name";

            CB_Word_List.ItemsSource = WordLists;
            CB_Word_List.DisplayMemberPath = "Name";

            voices = Edge_tts_sharp.Edge_tts.GetVoice();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            using var db = new LinguaDbContext();

            Languages.Clear();
            foreach (var lang in db.Languages.OrderBy(l => l.Name))
            Languages.Add(lang);
        }

        private void CB_Language_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CB_Language.SelectedItem is not Language lang)
                return;

            using var db = new LinguaDbContext();

            WordLists.Clear();
            foreach (var list in db.WordLists
                                  .Where(w => w.LanguageId == lang.Id)
                                  .OrderBy(w => w.Name))
            {
                WordLists.Add(list);
            }
        }

        private void CB_Word_List_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CB_Word_List.SelectedItem is not WordList list)
                return;

            _currentWordListId = list.Id;

            ShowRandomWord();
        }

        private void PlaySound_Click(object sender, RoutedEventArgs e)
        {
            var word = L_Word.Content.ToString();
            var language_code = entry.Language.Code + ""; // e.g., fr
            // tts

            if (voices == null || !voices.Any())
            {
                MessageBox.Show("Voice not found.");
                return;
            }

            var targetVoice = voices.FirstOrDefault(v =>
            v.Locale.StartsWith(language_code, StringComparison.OrdinalIgnoreCase) &&
            v.Gender == "Female" 
            );
            targetVoice ??= voices.FirstOrDefault(v =>
            v.Locale.StartsWith(language_code, StringComparison.OrdinalIgnoreCase)
            );

            if (targetVoice == null)
            {
                MessageBox.Show($"Cannot found TTS for language code : '{language_code}' ");
                return;
            }
            Edge_tts_sharp.Model.PlayOption opt = new Edge_tts_sharp.Model.PlayOption();
            opt.Text = word;

            Edge_tts.PlayText(opt, targetVoice);
        }

        WordEntry entry;

        private async void ShowRandomWord()
        {
            if (_currentWordListId == null)
            {
                L_Word.Content = "Please select a word list.";
                L_Description.Content = "";
                L_IPA.Content = "";
                return;
            }

            using var db = new LinguaDbContext();

            // Load all WordEntry IDs in this list
            var ids = db.WordEntries
                        .Where(w => w.WordListId == _currentWordListId)
                        .Select(w => w.Id)
                        .ToList();

            if (ids.Count == 0)
            {
                L_Word.Content = "(This list is empty)";
                L_Description.Content = "";
                L_IPA.Content = "";
                return;
            }

            // Pick a random ID
            var selectedId = ids[_rng.Next(ids.Count)];

            // Load the full entry including language
            entry = db.WordEntries
                          .Include(w => w.Language)
                          .First(w => w.Id == selectedId);

            // Show word
            L_Word.Content = entry.Term;

            // === IPA handling ===
            if (string.IsNullOrWhiteSpace(entry.IpaCached))
            {
                var ipa = await GenerateIpaAsync(entry.Term, entry.Language.Code);

                entry.IpaCached = ipa;
                entry.IpaSource = "espeak";
                db.SaveChanges();

                L_IPA.Content = ipa;
            }
            else
            {
                L_IPA.Content = entry.IpaCached;
            }

            // === Meanings ===
            var meanings = db.Meanings
                             .Where(m => m.WordEntryId == entry.Id)
                             .OrderBy(m => m.OrderIndex)
                             .Select(m => m.MeaningText)
                             .ToList();

            L_Description.Content = meanings.Count == 0
                ? "(no meaning)"
                : string.Join("\n", meanings);
        }
        private static readonly HttpClient httpClient = new HttpClient();


        private async Task<string> GetFrenchIpaFromWiktionary(string word)
        {
            try
            {
                // Use Wiktionary API
                var url = $"https://fr.wiktionary.org/api/rest_v1/page/html/{Uri.EscapeDataString(word)}";

                httpClient.DefaultRequestHeaders.Clear();
                httpClient.DefaultRequestHeaders.Add("User-Agent", "IPA-Lookup/1.0");

                var html = await httpClient.GetStringAsync(url);

                // Extract IPA from HTML (look for pronunciation section)
                var ipaPattern = @"<span class=""API"">\/([^\/]+)\/</span>";
                var match = Regex.Match(html, ipaPattern);

                if (match.Success)
                {
                    return "/" + match.Groups[1].Value + "/";
                }

                // Alternative pattern
                ipaPattern = @"\\([^\\]+)\\";
                match = Regex.Match(html, ipaPattern);
                if (match.Success)
                {
                    return "\\" + match.Groups[1].Value + "\\";
                }

                return "IPA not found";
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }

        private async Task<string> GenerateIpaAsync(string word, string langCode)
        {
            if (langCode == "fr")
            {
                return await GetFrenchIpaFromWiktionary(word);
            }
            return "Language not supported";
        }

      

        private void L_Word_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            ShowRandomWord();
        }

        private void L_Description_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {

        }
    }
}