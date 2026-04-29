namespace LOLTracker.Models
{
    public class Player
    {
        public string Name { get; set; } = "";
        public string Tag { get; set; } = "";
        public string Puuid { get; set; } = "";
        public string? SummonerId { get; set; }
        public int ProfileIconId { get; set; }
        public long SummonerLevel { get; set; }

        public string RiotId => $"{Name}#{Tag}";
        public string FolderSafeName => $"{Name}#{Tag}";
        public string ProfileIconUrl => $"https://ddragon.leagueoflegends.com/cdn/14.24.1/img/profileicon/{ProfileIconId}.png";
    }
}
