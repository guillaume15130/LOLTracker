using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using LOLTracker.Models;
using LOLTracker.Services;

namespace LOLTracker.ViewModels
{
    public class PlayerOption
    {
        public string Name { get; set; } = "";
        public string Tag { get; set; } = "";
        public string RiotId => $"{Name}#{Tag}";
    }

    public class SettingsViewModel : BaseViewModel
    {
        private readonly MainViewModel _main;

        private string _apiKey = "";
        public string ApiKey { get => _apiKey; set => Set(ref _apiKey, value); }

        private string _selectedRegion = "euw1";
        public string SelectedRegion
        {
            get => _selectedRegion;
            set
            {
                Set(ref _selectedRegion, value);
                RegionalRoute = value switch
                {
                    "euw1" or "eun1" or "tr1" or "ru" => "europe",
                    "na1" or "br1" or "la1" or "la2" => "americas",
                    "kr" or "jp1" => "asia",
                    "oc1" or "ph2" or "sg2" or "th2" or "tw2" or "vn2" => "sea",
                    _ => "europe"
                };
            }
        }

        private string _regionalRoute = "europe";
        public string RegionalRoute { get => _regionalRoute; set => Set(ref _regionalRoute, value); }

        public List<string> Regions { get; } = new() { "euw1", "eun1", "na1", "kr", "br1", "jp1", "la1", "la2", "oc1", "tr1", "ru" };

        private string _saveStatus = "";
        public string SaveStatus { get => _saveStatus; set { Set(ref _saveStatus, value); OnPropertyChanged(nameof(HasSaveStatus)); } }
        public bool HasSaveStatus => !string.IsNullOrEmpty(SaveStatus);

        private List<PlayerOption> _knownPlayers = new();
        public List<PlayerOption> KnownPlayers { get => _knownPlayers; set => Set(ref _knownPlayers, value); }

        private PlayerOption? _selectedPlayerToDelete;
        public PlayerOption? SelectedPlayerToDelete { get => _selectedPlayerToDelete; set => Set(ref _selectedPlayerToDelete, value); }

        public RelayCommand SaveApiCommand { get; }
        public RelayCommand DeletePlayerCommand { get; }

        public SettingsViewModel(MainViewModel main)
        {
            _main = main;
            var settings = main.GetSettings();
            ApiKey = settings.ApiKey;
            SelectedRegion = settings.Region;

            SaveApiCommand = new RelayCommand(() =>
            {
                main.SaveApiKey(ApiKey, SelectedRegion, RegionalRoute);
                SaveStatus = "Configuration sauvegardée !";
            });

            DeletePlayerCommand = new RelayCommand(async () => await DeletePlayerAsync(), () => SelectedPlayerToDelete != null);

            RefreshPlayers();
        }

        public void RefreshPlayers()
        {
            var playersRoot = StorageService.GetPlayersRootDir();
            var players = new List<PlayerOption>();
            if (Directory.Exists(playersRoot))
            {
                foreach (var dir in Directory.GetDirectories(playersRoot))
                {
                    var dirName = Path.GetFileName(dir);
                    var parts = dirName.Split('#');
                    if (parts.Length == 2)
                        players.Add(new PlayerOption { Name = parts[0], Tag = parts[1] });
                }
            }
            KnownPlayers = players;
        }

        private async Task DeletePlayerAsync()
        {
            if (SelectedPlayerToDelete == null) return;

            var result = MessageBox.Show(
                $"Supprimer définitivement toutes les données de {SelectedPlayerToDelete.RiotId} ?\n\nCette action est IRRÉVERSIBLE.",
                "Confirmation suppression",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes) return;

            await _main.DeletePlayerAsync(SelectedPlayerToDelete.Name, SelectedPlayerToDelete.Tag);
            RefreshPlayers();
            SelectedPlayerToDelete = null;
        }
    }
}
