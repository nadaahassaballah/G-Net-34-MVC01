namespace G_Net_34_MVC01.Models
{
    public class Plan
    {
        public int Id { get; set; }
        public DateTime createdat { get; set; }
        public DateTime? updatedat { get; set; }
        public string name { get; set; } = null!;
        public string description { get; set; } = null!;
        public decimal price { get; set; }
        public int DurationInDays { get; set; }
        public bool isactive { get; set; }



    }
}
