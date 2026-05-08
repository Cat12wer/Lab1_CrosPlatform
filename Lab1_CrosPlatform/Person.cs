namespace HumanResourcesLib
{
    public class Person
    {
        public int Age { get; set; }
        public string Gender { get; set; }
        public double HeightCm { get; set; }
        public double WeightKg { get; set; }
        public string Nationality { get; set; }
        public string Religion { get; set; }
        public string ProfessionInfo { get; set; }
        public string PassportData { get; set; }

        public Person(int age, string gender, double heightCm, double weightKg,
                      string nationality, string religion, string professionInfo, string passportData)
        {
            Age = age;
            Gender = gender;
            HeightCm = heightCm;
            WeightKg = weightKg;
            Nationality = nationality;
            Religion = religion;
            ProfessionInfo = professionInfo;
            PassportData = passportData;
        }

        public double CalculateBMI()
        {
            double heightM = HeightCm / 100.0;
            return WeightKg / (heightM * heightM);
        }
    }
}