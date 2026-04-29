using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using LOLTracker.Models;

namespace LOLTracker.ViewModels
{
    public class GamesViewModel : BaseViewModel
    {
        private ObservableCollection<GameRecord> _games = new();
        public ObservableCollection<GameRecord> Games { get => _games; set => Set(ref _games, value); }

        private List<GameRecord> _allGames = new();

        private string _filterQueue = "Tous";
        public string FilterQueue { get => _filterQueue; set { Set(ref _filterQueue, value); ApplyFilters(); } }

        private string _filterChampion = "";
        public string FilterChampion { get => _filterChampion; set { Set(ref _filterChampion, value); ApplyFilters(); } }

        private string _filterPeriod = "Tous";
        public string FilterPeriod { get => _filterPeriod; set { Set(ref _filterPeriod, value); ApplyFilters(); } }

        public List<string> QueueOptions { get; } = new()
        {
            "Tous", "Ranked Solo", "Ranked Flex", "Draft Pick", "ARAM", "ARAM Chaos", "Normal Blind", "Other"
        };

        public List<string> PeriodOptions { get; } = new()
        {
            "Tous", "7 derniers jours", "30 derniers jours", "3 derniers mois", "Cette année"
        };

        public void Refresh(List<GameRecord> games)
        {
            _allGames = games.OrderByDescending(g => g.GameCreation).ToList();
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            var filtered = _allGames.AsEnumerable();

            if (FilterQueue != "Tous")
                filtered = filtered.Where(g => g.QueueLabel == FilterQueue);

            if (!string.IsNullOrWhiteSpace(FilterChampion))
                filtered = filtered.Where(g => g.ChampionName.Contains(FilterChampion, StringComparison.OrdinalIgnoreCase));

            if (FilterPeriod != "Tous")
            {
                var cutoff = FilterPeriod switch
                {
                    "7 derniers jours" => DateTime.Now.AddDays(-7),
                    "30 derniers jours" => DateTime.Now.AddDays(-30),
                    "3 derniers mois" => DateTime.Now.AddMonths(-3),
                    "Cette année" => new DateTime(DateTime.Now.Year, 1, 1),
                    _ => DateTime.MinValue
                };
                filtered = filtered.Where(g => g.GameDate >= cutoff);
            }

            Games = new ObservableCollection<GameRecord>(filtered);
        }
    }
}
