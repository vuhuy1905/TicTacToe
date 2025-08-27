using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;


namespace TicTacToe
{
    public class Stats
    {
        public int GamesPlayed { get; set; }
        public int WinsX { get; set; }
        public int WinsO { get; set; }
        public int Draws { get; set; }


        [JsonIgnore]
        public int WinsTotal => WinsX + WinsO;


        public override string ToString() =>
        $"Đã chơi: {GamesPlayed}, X thắng: {WinsX}, O thắng: {WinsO}, Hoà: {Draws}";
    }


    public static class StatsStore
    {
        private static readonly string FilePath = Path.Combine(AppContext.BaseDirectory, "tictactoe_stats.json");


        public static Stats Load()
        {
            try
            {
                if (!File.Exists(FilePath)) return new Stats();
                var json = File.ReadAllText(FilePath);
                var s = JsonSerializer.Deserialize<Stats>(json);
                return s ?? new Stats();
            }
            catch
            {
                return new Stats();
            }
        }


        public static void Save(Stats stats)
        {
            var json = JsonSerializer.Serialize(stats, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(FilePath, json);
        }


        public static string PathInfo() => FilePath;
    }
}