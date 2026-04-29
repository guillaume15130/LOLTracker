using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using LOLTracker.Models;
using LOLTracker.Services;

namespace LOLTracker.ViewModels
{
    public class SearchRecentItem
    {
        private readonly RecentPlayer _p;
        public SearchRecentItem(RecentPlayer p) => _p = p;
        public string RiotId => $"{_p.Name}#{_p.Tag}";
        public string LevelText => $"Niveau {_p.SummonerLevel}";
        public string IconUrl => $"https://ddragon.leagueoflegends.com/cdn/14.24.1/img/profileicon/{_p.ProfileIconId}.png";
        public RecentPlayer Source => _p;
    }

    public class SearchViewModel : BaseViewModel
    {
        private readonly MainViewModel _main;

        private string _searchName = "";
        public string SearchName { get => _searchName; set => Set(ref _searchName, value); }

        private string _searchTag = "";
        public string SearchTag { get => _searchTag; set => Set(ref _searchTag, value); }

        private string _statusMessage = "";
        public string StatusMessage { get => _statusMessage; set { Set(ref _statusMessage, value); OnPropertyChanged(nameof(HasError)); } }

        public bool HasError => !string.IsNullOrEmpty(StatusMessage);
        public bool IsNotBusy => !_main.IsBusy;

        public ObservableCollection<SearchRecentItem> RecentPlayers { get; } = new();
        public bool HasRecent => RecentPlayers.Count > 0;

        public RelayCommand SearchCommand { get; }
        public RelayCommand<SearchRecentItem> SelectRecentCommand { get; }

        public AppSettings Settings => _main.GetSettings();

        public SearchViewModel(MainViewModel main)
        {
            _main = main;
            _main.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName == nameof(MainViewModel.IsBusy))
                    OnPropertyChanged(nameof(IsNotBusy));
                if (e.PropertyName == nameof(MainViewModel.StatusMessage))
                    StatusMessage = _main.StatusMessage;
            };

            SearchCommand = new RelayCommand(async () => await DoSearch(), () => !_main.IsBusy);
            SelectRecentCommand = new RelayCommand<SearchRecentItem>(async item =>
            {
                if (item != null)
                    await _main.SearchPlayerAsync(item.Source.Name, item.Source.Tag);
            });

            RefreshRecent();
            _main.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName == nameof(MainViewModel.CurrentView))
                    RefreshRecent();
            };
        }

        private async Task DoSearch()
        {
            StatusMessage = "";
            await _main.SearchPlayerAsync(SearchName, SearchTag);
            if (_main.CurrentView == ViewModels.AppView.Search)
                StatusMessage = _main.StatusMessage;
        }

        public void SaveApiKey(string key, string region, string route)
            => _main.SaveApiKey(key, region, route);

        private void RefreshRecent()
        {
            RecentPlayers.Clear();
            foreach (var r in _main.RecentPlayers)
                RecentPlayers.Add(new SearchRecentItem(r));
            OnPropertyChanged(nameof(HasRecent));
        }
    }
}
