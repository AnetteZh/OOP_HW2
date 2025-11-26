using CoursesSystem.Core;

namespace CoursesSystem.Tests
{
    public class ErrorHandlingTests
    {
        private readonly ManagementSystem _system;

        public ErrorHandlingTests()
        {
            _system = ManagementSystem.Instance;
        }

        [Fact]
        public void GetNonExistingCourse_ShouldThrowException()
        {
            Assert.Throws<ArgumentException>(() => _system.GetCourse("NonExisting"));
        }

        [Fact]
        public void GetNonExistingStudent_ShouldThrowException()
        {

            Assert.Throws<ArgumentException>(() => _system.GetStudent("NonExisting"));
        }

        [Fact]
        public void GetNonExistingProfessor_ShouldThrowException()
        {
            Assert.Throws<ArgumentException>(() => _system.GetProfessor("NonExisting"));
        }

        [Fact]
        public void EnrollNonExistingStudent_ShouldThrowException()
        {
            var professor = new Professor("Иван", "Петров", "P001");
            var course = new OnlineCourse("C# Programming", professor, "Вт, 17.00");
            _system.AddCourse(course);

            Assert.Throws<ArgumentException>(() => _system.EnrollStudentInCourse("NonExisting", "C# Programming"));
        }

        [Fact]
        public void EnrollStudentInNonExistingCourse_ShouldThrowException()
        {
            var student = new Student("Алексей", "Иванов", "S001");
            _system.AddStudent(student);

            Assert.Throws<ArgumentException>(() => _system.EnrollStudentInCourse("S001", "NonExisting"));
        }

        [Fact]
        public void AddNullStudent_ShouldThrowException()
        {
            Assert.Throws<ArgumentNullException>(() => _system.AddStudent(null));
        }

        [Fact]
        public void AddNullProfessor_ShouldThrowException()
        {
            Assert.Throws<ArgumentNullException>(() => _system.AddProfessor(null));
        }

        [Fact]
        public void AddNullCourse_ShouldThrowException()
        {
            Assert.Throws<ArgumentNullException>(() => _system.AddCourse(null));
        }
    }
}
