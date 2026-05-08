namespace HumanResourcesLib
{
    public class Employee : Person
    {
        public string Department { get; set; }
        public string Position { get; set; }
        public Employee(int age, string gender, double heightCm, double weightKg,
                        string nationality, string religion, string professionInfo, string passportData,
                        string department, string position)
            : base(age, gender, heightCm, weightKg, nationality, religion, professionInfo, passportData)
        {
            Department = department;
            Position = position;
        }
    }
}