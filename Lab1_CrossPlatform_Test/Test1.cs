using Microsoft.VisualStudio.TestTools.UnitTesting;
using HumanResourcesLib;

namespace HumanResourcesTests
{
    [TestClass]
    public class PersonTests
    {
        [TestMethod]
        public void TestCalculateBMI_CorrectCalculation()
        {
            Person person = new Person(
                age: 22,
                gender: "Чоловік",
                heightCm: 193.0,
                weightKg: 100.0,
                nationality: "-",
                religion: "-",
                professionInfo: "Dev",
                passportData: "-"
            );

            double expectedBMI = 100.0 / (1.93 * 1.93);
            double actualBMI = person.CalculateBMI();
            Assert.AreEqual(expectedBMI, actualBMI, 0.001, "Метод обчислення ІМТ працює некоректно.");
        }

        [TestMethod]
        public void TestInheritance_StudentInitialization()
        {
            Student student = new Student(20, "Ч", 180.0, 75.0, "-", "-", "-", "-", "12345", "Група-1");
            Assert.AreEqual(180.0, student.HeightCm);
            Assert.AreEqual("12345", student.RecordBookNumber);
        }
    }
}