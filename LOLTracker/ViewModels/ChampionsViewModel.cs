using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using LOLTracker.Models;

namespace LOLTracker.ViewModels
{
    public class ChampionsViewModel : BaseViewModel
    {
        private ObservableCollection<ChampionStats> _champions = new();
        public ObservableCollection<ChampionStats> Champions { get => _champions; set => Set(ref _champions, value); }

        private string _sortColumn = "Games";
        public string SortColumn { get => _sortColumn; set { Set(ref _sortColumn, value); ApplySort(); } }

        private ListSortDirection _sortDirection = ListSortDirection.Descending;
        public ListSortDirection SortDirection { get => _sortDirection; set { Set(ref _sortDirection, value); ApplySort(); } }

        private List<ChampionStats> _allChampions = new();

        public RelayCommand<string> SortCommand { get; }

        public ChampionsViewModel()
        {
            SortCommand = new RelayCommand<string>(col =>
            {
                if (col == null) return Task.CompletedTask;
                if (SortColumn == col)
                    SortDirection = SortDirection == ListSortDirection.Ascending
                        ? ListSortDirection.Descending
                        : ListSortDirection.Ascending;
                else
                {
                    SortColumn = col;
                    SortDirection = ListSortDirection.Descending;
                }
                return Task.CompletedTask;
            });
        }

        public void Refresh(List<GameRecord> games)
        {
            _allChampions = games
                .GroupBy(g => g.ChampionName)
                .Select(g => new ChampionStats
                {
                    ChampionName = g.Key,
                    ChampionId = g.First().ChampionId,
                    Games = g.Count(),
                    Wins = g.Count(x => x.Win),
                    TotalKills = g.Sum(x => x.Kills),
                    TotalDeaths = g.Sum(x => x.Deaths),
                    TotalAssists = g.Sum(x => x.Assists),
                    TotalDurationSeconds = g.Sum(x => x.GameDuration)
                })
                .ToList();

            ApplySort();
        }

        private void ApplySort()
        {
            var sorted = SortColumn switch
            {
                "ChampionName" => SortDirection == ListSortDirection.Ascending
                    ? _allChampions.OrderBy(c => c.ChampionName)
                    : _allChampions.OrderByDescending(c => c.ChampionName),
                "Winrate" => SortDirection == ListSortDirection.Ascending
                    ? _allChampions.OrderBy(c => c.Winrate)
                    : _allChampions.OrderByDescending(c => c.Winrate),
                "KDA" => SortDirection == ListSortDirection.Ascending
                    ? _allChampions.OrderBy(c => c.KDA)
                    : _allChampions.OrderByDescending(c => c.KDA),
                "TotalTimePlayed" => SortDirection == ListSortDirection.Ascending
                    ? _allChampions.OrderBy(c => c.TotalDurationSeconds)
                    : _allChampions.OrderByDescending(c => c.TotalDurationSeconds),
                _ => SortDirection == ListSortDirection.Ascending
                    ? _allChampions.OrderBy(c => c.Games)
                    : _allChampions.OrderByDescending(c => c.Games)
            };

            Champions = new ObservableCollection<ChampionStats>(sorted);
        }
    }
}
