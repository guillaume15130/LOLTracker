using System;
using Newtonsoft.Json;

namespace LOLTracker.Models
{
    public class GameRecord
    {
        public string MatchId { get; set; } = "";
        public long GameCreation { get; set; }
        public int GameDuration { get; set; }
        public string QueueType { get; set; } = "";
        public int QueueId { get; set; }
        public string ChampionName { get; set; } = "";
        public int ChampionId { get; set; }
        public bool Win { get; set; }
        public int Kills { get; set; }
        public int Deaths { get; set; }
        public int Assists { get; set; }
        public int CS { get; set; }
        public int TotalDamageDealt { get; set; }
        public int GoldEarned { get; set; }
        public string Role { get; set; } = "";
        public string Lane { get; set; } = "";

        [JsonIgnore]
        public DateTime GameDate => DateTimeOffset.FromUnixTimeMilliseconds(GameCreation).LocalDateTime;

        [JsonIgnore]
        public string GameDateFormatted => GameDate.ToString("dd/MM/yyyy HH:mm");

        [JsonIgnore]
        public string DurationFormatted => $"{GameDuration / 60}m {GameDuration % 60}s";

        [JsonIgnore]
        public double KDA => Deaths == 0 ? (Kills + Assists) : Math.Round((double)(Kills + Assists) / Deaths, 2);

        [JsonIgnore]
        public string ChampIconUrl => $"https://ddragon.leagueoflegends.com/cdn/14.24.1/img/champion/{ChampionName}.png";

        [JsonIgnore]
        public string QueueLabel => QueueId switch
        {
            420 => "Ranked Solo",
            440 => "Ranked Flex",
            400 => "Draft Pick",
            450 => "ARAM",
            900 => "ARAM Chaos",
            430 => "Normal Blind",
            _ => "Other"
        };
    }

    public class PlayerGamesData
    {
        public string PlayerName { get; set; } = "";
        public string PlayerTag { get; set; } = "";
        public System.Collections.Generic.List<GameRecord> Games { get; set; } = new();
        public DateTime LastSync { get; set; }
    }
}
