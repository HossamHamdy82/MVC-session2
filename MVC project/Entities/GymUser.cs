namespace MVC_project.Entities
{
    public class UserAddress
    {
        public string City { get; set; } =  default!;
        public string Street { get; set; } = default!;
        public int BuildingNumber { get; set; }
    }
    public abstract class GymUser : BaseEntity
    {
        public DateOnly DOB { get; set; }
        public Gender Gender { get; set; }
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string phoneNumber { get; set; } = default!;
        public UserAddress Address { get; set; } = default!;
    }
}
public enum Gender
{
    Male = 1,
    Female
}