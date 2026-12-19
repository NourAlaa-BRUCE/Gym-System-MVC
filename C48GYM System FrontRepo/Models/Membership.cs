namespace C48GYM_System_FrontRepo.Models
{
    public class Membership
    {
        public int Id { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public int MemberId { get; set; }

        public Member Member { get; set; } = default!;

        public int PlanId { get; set; }

        public Plan Plan { get; set; } = default!;

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
