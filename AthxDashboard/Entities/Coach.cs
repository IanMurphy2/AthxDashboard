namespace AthxDashboard.Entities
{
    public class Coach : Athlete
    {
        public int? PaymentPeriodity { get; set; }
        public decimal? PaymentAmount { get; set; }
        public List<string> CoachOf { get; set; } = new List<string>();
        public List<Athlete> Athletes { get; set; } = new List<Athlete>();
    }
}
