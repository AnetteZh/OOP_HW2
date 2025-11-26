using CoursesSystem.Core;

namespace CoursesSystem.Tests
{
    public class InheritanceTests
    {
        [Fact]
        public void Professor_InheritsFromStudent_ShouldWorkCorrectly()
        {
            var professor = new Professor("Иван", "Петров", "P001", "Доктор наук");

            Assert.IsAssignableFrom<Student>(professor);
            Assert.Equal("Иван", professor.Name);
            Assert.Equal("Петров", professor.Surname);
            Assert.Equal("Иван Петров", professor.FullName);
            Assert.Equal("P001", professor.ID);
        }

        [Fact]
        public void Student_GetInfo_ReturnsCorrectFormat()
        {
            var student = new Student("Алексей", "Иванов", "S001");

            var info = student.GetInfo();

            Assert.Contains("Алексей Иванов", info);
            Assert.Contains("ID S001", info);
            Assert.Contains("Курсов: 0", info);
        }

        [Fact]
        public void Professor_GetInfo_ReturnsCorrectFormat()
        {
            var professor = new Professor("Иван", "Петров", "P001", "Доктор наук");

            var info = professor.GetInfo();

            Assert.Contains("Иван Петров", info);
            Assert.Contains("ID P001", info);
            Assert.Contains("Доктор наук", info);
            Assert.Contains("Курсов: 0", info);
        }

    }
}
