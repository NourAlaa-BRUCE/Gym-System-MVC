using C48GYM_System_FrontRepo.Entities.Enums;
using static System.Collections.Specialized.BitVector32;

namespace C48GYM_System_FrontRepo.Models
{
    public class Trainer
    {
        public int Id { get; set; }

        public string Name { get; set; } = default!;

        public string Email { get; set; } = default!;

        public string Phone { get; set; } = default!;

        public DateOnly DateOfBirth { get; set; }

        public Gender Gender { get; set; }

        public Address Address { get; set; } = default!;

        public DateTime HireDate { get; set; }

        public Specialties Specialties { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public ICollection<Session> Sessions { get; set; }
            = new List<Session>();
    }

}
