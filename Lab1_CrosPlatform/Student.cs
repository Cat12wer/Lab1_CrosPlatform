namespace HumanResourcesLib
{
    public class Student : Person
    {
        public string RecordBookNumber { get; set; }
        public string Group { get; set; }
        public Student(int age, string gender, double heightCm, double weightKg,
                       string nationality, string religion, string professionInfo, string passportData,
                       string recordBookNumber, string group)
            : base(age, gender, heightCm, weightKg, nationality, religion, professionInfo, passportData)
        {
            RecordBookNumber = recordBookNumber;
            Group = group;
        }
    }
}