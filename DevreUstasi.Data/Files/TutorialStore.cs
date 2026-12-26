using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using DevreUstasi.Core.Models;
using Newtonsoft.Json;

namespace DevreUstasi.Data.Files
{
    public class TutorialStore
    {
        private readonly string _tutorialPath;
        private readonly string _settingsPath;

        public TutorialStore(string tutorialPath, string settingsPath)
        {
            _tutorialPath = tutorialPath;
            _settingsPath = settingsPath;
        }

        public IList<TutorialStep> LoadSteps() =>
            File.Exists(_tutorialPath)
                ? JsonConvert.DeserializeObject<List<TutorialStep>>(File.ReadAllText(_tutorialPath, Encoding.UTF8))
                : new List<TutorialStep>();

        public bool IsSeen => LoadSettings().TutorialSeen;

        public void MarkSeen()
        {
            try
            {
                var s = LoadSettings();
                s.TutorialSeen = true;
                File.WriteAllText(_settingsPath, JsonConvert.SerializeObject(s, Formatting.Indented), Encoding.UTF8);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                // Ayar yazılamazsa oyun yine de çalışsın
            }
        }

        private AppSettings LoadSettings() =>
            File.Exists(_settingsPath)
                ? JsonConvert.DeserializeObject<AppSettings>(File.ReadAllText(_settingsPath, Encoding.UTF8)) ?? new AppSettings()
                : new AppSettings();

        public class AppSettings
        {
            public bool TutorialSeen { get; set; }
        }
    }
}