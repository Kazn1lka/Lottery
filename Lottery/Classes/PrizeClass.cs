using System.Text.Json.Serialization;

namespace Lottery.Classes
{
    public enum PrizeType { Утешительный, Приз, Суперприз }
    public class info
    {
        public string name { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public PrizeType rank { get; set; }
    }   
    public class PrizeClass
    {
        public int id { get; set; }
        public int availibility { get; set; }   
        public info prize_info { get; set; }
    }
}
