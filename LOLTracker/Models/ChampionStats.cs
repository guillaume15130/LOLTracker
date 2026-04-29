using System;

namespace LOLTracker.Models
{
    public class ChampionStats
    {
        public string ChampionName { get; set; } = "";
        public int ChampionId { get; set; }
        public int Games { get; set; }
        public int Wins { get; set; }
        public int Losses => Games - Wins;
        public double Winrate => Games == 0 ? 0 : Math.Round((double)Wins / Games * 100, 1);
        public int TotalKills { get; set; }
        public int TotalDeaths { get; set; }
        public int TotalAssists { get; set; }
        public int TotalDurationSeconds { get; set; }

        public double KDA => TotalDeaths == 0 ? (TotalKills + TotalAssists) : Math.Round((double)(TotalKills + TotalAssists) / TotalDeaths, 2);
        public string TotalTimePlayed
        {
            get
            {
                int hours = TotalDurationSeconds / 3600;
                int minutes = (TotalDurationSeconds % 3600) / 60;
                return $"{hours}h {minutes}m";
            }
        }

        public string IconUrl => $"https://ddragon.leagueoflegends.com/cdn/14.24.1/img/champion/{ChampionName}.png";
    }
}
