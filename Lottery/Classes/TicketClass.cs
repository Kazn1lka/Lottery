namespace Lottery.Classes
{
    public class Owner
    {
        public string name { get; set; }
        public string date { get; set; }
    }
    public class Circulation
    {
        public int number { get; set; }
        public string lottery_name { get; set; }
    }
    public class TicketClass
    {
        public int id { get; set; }
        public int price { get; set; }
        public int benefit { get; set; }
        public Owner owner { get; set; }
        public Circulation circulation { get; set; }
    }
}
