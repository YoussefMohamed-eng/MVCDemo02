using MVCDemo03.Entities.Enums;

namespace MVCDemo03.Entities
{
    public class Trainer :GymUser
    {
       
        public DateTime HireDate { get; set; }
        public Specialties Specialties { get; set; }

        //Relationships
        public ICollection<Session> Sessions = default!;

    }
}
