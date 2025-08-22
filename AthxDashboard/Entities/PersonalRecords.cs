namespace AthxDashboard.Entities
{
    public class PersonalRecords
    {
        public int Id { get; set; }
        // GYM
        public decimal? Bench { get; set; }
        public decimal? Squat { get; set; }
        public decimal? Deadlift { get; set; }
        public decimal? PullUps { get; set; }
        public decimal? OverHeadPress { get; set; }
        public decimal? Row { get; set; }
        public decimal? Dips { get; set; }

        // Running

        public decimal? OneKm { get; set; }
        public decimal? FiveKm { get; set; }
        public decimal? TenKm { get; set; }
        public decimal? HalfMarathon { get; set; }
        public decimal? Marathon { get; set; }

        // Swimming

        public decimal? Hundred { get; set; }
        public decimal? Thousand { get; set; }

        // ETC ETC
    }
}
