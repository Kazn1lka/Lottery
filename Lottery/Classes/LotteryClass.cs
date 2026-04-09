using System.Text.Json.Serialization;

namespace Lottery.Classes
{
    public class LotteryDatabase
    {
        public List<LotteryClass> lotteries { get; set; }
        public List<TicketClass> tickets { get; set; }
        public List<PrizeClass> prizes { get; set; }
    }

    public enum LotteryType { Тиражная, Цифровая, Моментальная };
    public class Date
    {
        public string start { get; set; }
        public string end { get; set; }
    }
    public class PrizeFund
    {
        public int tickets_amount { get; set; }
        public int total_fund { get; set; }
    }
    public class LotteryClass
    {
        public int id { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]    
        public LotteryType type { get; set; }
        public string name { get; set; }
        public Date date { get; set; }
        public PrizeFund prize_fund { get; set; }

    }
}
