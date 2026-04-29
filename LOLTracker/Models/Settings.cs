using System.Collections.Generic;

namespace LOLTracker.Models
{
    public class AppSettings
    {
        public string? CurrentPlayerName { get; set; }
        public string? CurrentPlayerTag { get; set; }
        public string ApiKey { get; set; } = "";
        public string Region { get; set; } = "euw1";
        public string RegionalRoute { get; set; } = "europe";
        public List<RecentPlayer> RecentPlayers { get; set; } = new();
    }

    public class RecentPlayer
    {
        public string Name { get; set; } = "";
        public string Tag { get; set; } = "";
        public string? ProfileIconId { get; set; }
        public string? SummonerLevel { get; set; }
    }
}
