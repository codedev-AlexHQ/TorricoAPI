namespace TorricoAPI.Models
{
    public class Student
    {
        public int StudentID { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string Email { get; set; }
        //por defecto true el active
        public bool Active { get; set; } = true;
    }
}
