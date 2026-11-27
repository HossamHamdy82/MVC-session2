namespace MVC_project.Entities
{
    public class Trainer : GymUser
    {
        public DateTime HireDate { get; set; }
        public Specialities Specialities { get; set; }
        public ICollection<Session> Sessions { get; set; } = new HashSet<Session>();
    }
}
public enum Specialities
{
    GeneralFitness = 1, 
    Yoga, 
    Boxing, 
    CrossFit
}
