using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using LOLTracker.Models;
using LOLTracker.Services;

namespace LOLTracker.ViewModels
{
    public enum AppView { Search, Main }

    public class MainViewModel : BaseViewModel
    {
        private readonly RiotApiService _api;
        private AppSettings _settings;

        private AppView _currentView = AppView.Search;
        public AppView CurrentView { get => _currentView; set => Set(ref _currentView, value); }

        private Player? _currentPlayer;
        public Player? CurrentPlayer { get => _currentPlayer; set { Set(ref _currentPlayer, value); OnPropertyChanged(nameof(IsPlayerLoaded)); } }

        public bool IsPlayerLoaded => _currentPlayer != null;

        private PlayerGamesData _gamesData = new();
        public PlayerGamesData GamesData { get => _gamesData; set => Set(ref _gamesData, value); }

        private string _statusMessage = "";
        public string StatusMessage { get => _statusMessage; set => Set(ref _statusMessage, value); }

        private bool _isBusy;
        public bool IsBusy { get => _isBusy; set => Set(ref _isBusy, value); }

        private int _selectedTabIndex;
        public int SelectedTabIndex { get => _selectedTabIndex; set { Set(ref _selectedTabIndex, value); RefreshCurrentTab(); } }

        public ObservableCollection<RecentPlayer> RecentPlayers { get; } = new();

        // Sub-ViewModels
        public ChampionsViewModel ChampionsVM { get; }
        public GamesViewModel GamesVM { get; }
        public StatsViewModel StatsVM { get; }
        public SearchViewModel SearchVM { get; }
        public SettingsViewModel SettingsVM { get; }

        public bool HasRecentPlayers => RecentPlayers.Count > 1;

        // Commands
        public RelayCommand DisconnectCommand { get; }
        public RelayCommand SyncCommand { get; }
        public RelayCommand ExportExcelCommand { get; }
        public RelayCommand<RecentPlayer> SwitchPlayerCommand { get; }

        public MainViewModel()
        {
            _settings = StorageService.LoadSettings();
            _api = new RiotApiService(_settings.ApiKey, _settings.Region, _settings.RegionalRoute);

            // Load recent players before sub-VMs so SearchVM can read them
            LoadRecentPlayers();

            ChampionsVM = new ChampionsViewModel();
            GamesVM = new GamesViewModel();
            StatsVM = new StatsViewModel();
            SearchVM = new SearchViewModel(this);
            SettingsVM = new SettingsViewModel(this);

            DisconnectCommand = new RelayCommand(Disconnect);
            SyncCommand = new RelayCommand(async () => await SyncAsync(), () => !IsBusy && IsPlayerLoaded);
            ExportExcelCommand = new RelayCommand(ExportExcel, () => IsPlayerLoaded && GamesData.Games.Count > 0);
            SwitchPlayerCommand = new RelayCommand<RecentPlayer>(async p => await SwitchToPlayerAsync(p));

            if (!string.IsNullOrEmpty(_settings.CurrentPlayerName) && !string.IsNullOrEmpty(_settings.CurrentPlayerTag))
                _ = LoadSavedPlayerAsync();
        }

        private void LoadRecentPlayers()
        {
            RecentPlayers.Clear();
            foreach (var p in _settings.RecentPlayers)
                RecentPlayers.Add(p);
            OnPropertyChanged(nameof(HasRecentPlayers));
        }

        private async Task LoadSavedPlayerAsync()
        {
            IsBusy = true;
            StatusMessage = "Chargement du profil sauvegardé...";
            try
            {
                var player = await _api.GetAccountByRiotId(_settings.CurrentPlayerName!, _settings.CurrentPlayerTag!);
                if (player != null)
                {
                    await LoadPlayer(player);
                }
                else
                {
                    StatusMessage = "Profil sauvegardé introuvable.";
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"Erreur: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        public async Task SearchPlayerAsync(string gameName, string tagLine)
        {
            if (string.IsNullOrWhiteSpace(gameName) || string.IsNullOrWhiteSpace(tagLine))
            {
                StatusMessage = "Entrez un nom et un tag valides.";
                return;
            }

            IsBusy = true;
            StatusMessage = "Recherche du compte...";
            try
            {
                var player = await _api.GetAccountByRiotId(gameName.Trim(), tagLine.Trim());
                if (player == null)
                {
                    StatusMessage = "Compte introuvable. Vérifiez le nom et le tag.";
                    return;
                }
                await LoadPlayer(player);
            }
            catch (Exception ex)
            {
                StatusMessage = $"Erreur: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task LoadPlayer(Player player)
        {
            CurrentPlayer = player;
            _settings.CurrentPlayerName = player.Name;
            _settings.CurrentPlayerTag = player.Tag;

            UpdateRecentPlayers(player);
            StorageService.SaveSettings(_settings);

            var data = StorageService.LoadPlayerGames(player.Name, player.Tag);
            GamesData = data;

            RefreshAllVMs();
            CurrentView = AppView.Main;
            StatusMessage = $"Connecté: {player.RiotId} — {data.Games.Count} parties chargées.";
        }

        private void UpdateRecentPlayers(Player player)
        {
            var existing = _settings.RecentPlayers.FirstOrDefault(r => r.Name == player.Name && r.Tag == player.Tag);
            if (existing != null) _settings.RecentPlayers.Remove(existing);

            _settings.RecentPlayers.Insert(0, new RecentPlayer
            {
                Name = player.Name,
                Tag = player.Tag,
                ProfileIconId = player.ProfileIconId.ToString(),
                SummonerLevel = player.SummonerLevel.ToString()
            });

            if (_settings.RecentPlayers.Count > 5)
                _settings.RecentPlayers = _settings.RecentPlayers.Take(5).ToList();

            LoadRecentPlayers();
        }

        private async Task SwitchToPlayerAsync(RecentPlayer recent)
        {
            await SearchPlayerAsync(recent.Name, recent.Tag);
        }

        private void Disconnect()
        {
            _settings.CurrentPlayerName = null;
            _settings.CurrentPlayerTag = null;
            StorageService.SaveSettings(_settings);
            CurrentPlayer = null;
            GamesData = new PlayerGamesData();
            CurrentView = AppView.Search;
            StatusMessage = "";
        }

        private async Task SyncAsync()
        {
            if (CurrentPlayer == null) return;
            IsBusy = true;
            try
            {
                var progress = new Progress<string>(msg => StatusMessage = msg);
                var (added, total) = await _api.SyncGames(CurrentPlayer, GamesData, progress);
                StorageService.SavePlayerGames(GamesData);
                RefreshAllVMs();
                StatusMessage = $"Sync terminée — {added} nouvelles parties ({total} au total).";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Erreur sync: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        private void ExportExcel()
        {
            try
            {
                var path = ExcelExportService.Export(GamesData);
                StatusMessage = $"Export Excel créé: {path}";
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(path) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                StatusMessage = $"Erreur export: {ex.Message}";
            }
        }

        public void SaveApiKey(string key, string region, string route)
        {
            _settings.ApiKey = key;
            _settings.Region = region;
            _settings.RegionalRoute = route;
            StorageService.SaveSettings(_settings);
            _api.UpdateConfig(key, region, route);
        }

        public AppSettings GetSettings() => _settings;

        public async Task DeletePlayerAsync(string playerName, string playerTag)
        {
            StorageService.DeletePlayer(playerName, playerTag);
            _settings.RecentPlayers.RemoveAll(r => r.Name == playerName && r.Tag == playerTag);
            StorageService.SaveSettings(_settings);
            LoadRecentPlayers();

            if (CurrentPlayer?.Name == playerName && CurrentPlayer?.Tag == playerTag)
                Disconnect();

            StatusMessage = $"Joueur {playerName}#{playerTag} supprimé.";
            await Task.CompletedTask;
        }

        private void RefreshAllVMs()
        {
            ChampionsVM.Refresh(GamesData.Games);
            GamesVM.Refresh(GamesData.Games);
            StatsVM.Refresh(GamesData.Games);
        }

        private void RefreshCurrentTab()
        {
            switch (SelectedTabIndex)
            {
                case 0: ChampionsVM.Refresh(GamesData.Games); break;
                case 1: GamesVM.Refresh(GamesData.Games); break;
                case 2: StatsVM.Refresh(GamesData.Games); break;
            }
        }
    }

    public class RelayCommand<T> : System.Windows.Input.ICommand
    {
        private readonly Func<T?, Task> _executeAsync;
        private readonly Func<T?, bool>? _canExecute;

        public RelayCommand(Func<T?, Task> executeAsync, Func<T?, bool>? canExecute = null)
        {
            _executeAsync = executeAsync;
            _canExecute = canExecute;
        }

        public event EventHandler? CanExecuteChanged
        {
            add => System.Windows.Input.CommandManager.RequerySuggested += value;
            remove => System.Windows.Input.CommandManager.RequerySuggested -= value;
        }

        public bool CanExecute(object? parameter) => _canExecute?.Invoke((T?)parameter) ?? true;
        public void Execute(object? parameter) => _executeAsync((T?)parameter);
    }
}
