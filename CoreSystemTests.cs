using Xunit;
using System;
using System.Linq;
using CoursesSystem.Core;

namespace CoursesSystem.Tests
{
    public class CoreSystemTests
    {
        private readonly ManagementSystem _system;

        public CoreSystemTests()
        {
            _system = ManagementSystem.Instance;
            _system.Clear();
        }

        [Fact]
        public void AddAndGetCourse_ShouldWorkCorrectly()
        {
            var professor = new Professor("Иван", "Петров", "P001", "Доктор наук");
            var course = new OnlineCourse("C# Programming", professor, "Microsoft Teams");

            _system.AddCourse(course);
            var result = _system.GetCourse("C# Programming");

            Assert.NotNull(result);
            Assert.Equal("C# Programming", result.Name);
            Assert.Equal("онлайн", result.Type);
        }

        [Fact]
        public void AddDuplicateCourse_ShouldThrowException()
        {
            var professor = new Professor("Иван", "Петров", "P001");
            var course1 = new OnlineCourse("C# Programming", professor, "Вт, 17.00");
            var course2 = new OfflineCourse("C# Programming", professor, "Вт, 17.00");

            _system.AddCourse(course1);

            Assert.Throws<ArgumentException>(() => _system.AddCourse(course2));
        }

        [Fact]
        public void RemoveCourse_ShouldWorkCorrectly()
        {
            var professor = new Professor("Иван", "Петров", "P001");
            var course = new OnlineCourse("C# Programming", professor, "Вт, 17.00");
            _system.AddCourse(course);

            _system.RemoveCourse("C# Programming");

            Assert.Throws<ArgumentException>(() => _system.GetCourse("C# Programming"));
        }

        [Fact]
        public void AddAndGetStudent_ShouldWorkCorrectly()
        {


            var student = new Student("Алексей", "Иванов", "S001");

            _system.AddStudent(student);
            var result = _system.GetStudent("S001");

            Assert.NotNull(result);
            Assert.Equal("Алексей Иванов", result.FullName);
        }

        [Fact]
        public void AddAndGetProfessor_ShouldWorkCorrectly()
        {
            var professor = new Professor("Мария", "Сидорова", "P002", "Кандидат наук");

            _system.AddProfessor(professor);
            var result = _system.GetProfessor("P002");

            Assert.NotNull(result);
            Assert.Equal("Мария Сидорова", result.FullName);
            Assert.Equal("Кандидат наук", result.Degree);
        }

        [Fact]
        public void EnrollStudentInCourse_ShouldAddStudentToCourse()
        {
            var professor = new Professor("Иван", "Петров", "P001");
            var student = new Student("Алексей", "Иванов", "S001");
            var course = new OnlineCourse("C# Programming", professor, "Вт, 17.00");

            _system.AddCourse(course);
            _system.AddStudent(student);

            _system.EnrollStudentInCourse("S001", "C# Programming");

            var retrievedCourse = _system.GetCourse("C# Programming");
            var retrievedStudent = _system.GetStudent("S001");

            Assert.Single(retrievedCourse.Students);
            Assert.Single(retrievedStudent.Courses);
        }

        [Fact]
        public void DropStudentFromCourse_ShouldRemoveStudentFromCourse()
        {
            var professor = new Professor("Иван", "Петров", "P001");
            var student = new Student("Алексей", "Иванов", "S001");
            var course = new OnlineCourse("C# Programming", professor, "Вт, 17.00");

            _system.AddCourse(course);
            _system.AddStudent(student);
            _system.EnrollStudentInCourse("S001", "C# Programming");

            _system.DropStudentFromCourse("S001", "C# Programming");

            var retrievedCourse = _system.GetCourse("C# Programming");
            var retrievedStudent = _system.GetStudent("S001");

            Assert.Empty(retrievedCourse.Students);
            Assert.Empty(retrievedStudent.Courses);
        }

        [Fact]
        public void GetCoursesByProfessor_ShouldReturnCorrectCourses()
        {
            var professor = new Professor("Иван", "Петров", "P001");
            var course1 = new OnlineCourse("C# Programming", professor, "Вт, 17.00");
            var course2 = new OfflineCourse("Algorithms", professor, "Вт, 17.00");

            _system.AddProfessor(professor);
            _system.AddCourse(course1);
            _system.AddCourse(course2);

            var courses = _system.GetCoursesByProfessor("P001");

            Assert.Equal(2, courses.Count);
            Assert.Contains(courses, c => c.Name == "C# Programming");
            Assert.Contains(courses, c => c.Name == "Algorithms");
        }

        [Fact]
        public void Student_EnrollInCourse_ShouldAddCourseToStudent()
        {
            var professor = new Professor("Иван", "Петров", "P001");
            var student = new Student("Алексей", "Иванов", "S001");
            var course = new OnlineCourse("C# Programming", professor, "Вт, 17.00");

            student.EnrollInCourse(course);

            Assert.Single(student.Courses);
            Assert.Equal(course, student.Courses[0]);
        }

        [Fact]
        public void Student_DropCourse_ShouldRemoveCourseFromStudent()
        {
            var professor = new Professor("Иван", "Петров", "P001");
            var student = new Student("Алексей", "Иванов", "S001");
            var course = new OnlineCourse("C# Programming", professor, "Вт, 17.00");
            student.EnrollInCourse(course);

            student.DropCourse(course);

            Assert.Empty(student.Courses);
        }

        [Fact]
        public void Professor_AssignToCourse_ShouldSetProfessorProperty()
        {
            var professor = new Professor("Иван", "Петров", "P001");
            var course = new OnlineCourse("C# Programming", professor, "Вт, 17.00" );

            professor.EnrollInCourse(course);

            Assert.Equal(professor, course.Professor);
            Assert.Contains(course, professor.Courses);
        }

        [Fact]
        public void Course_AddStudent_ShouldAddStudentToCourse()
        {
            var professor = new Professor("Иван", "Петров", "P001");
            var student = new Student("Алексей", "Иванов", "S001");
            var course = new OnlineCourse("C# Programming", professor, "Вт, 17.00");

            course.AddStudent(student);

            Assert.Single(course.Students);
            Assert.Equal(student, course.Students[0]);
            Assert.Single(student.Courses);
        }

        [Fact]
        public void Course_RemoveStudent_ShouldRemoveStudentFromCourse()
        {
            var professor = new Professor("Иван", "Петров", "P001");
            var student = new Student("Алексей", "Иванов", "S001");
            var course = new OnlineCourse("C# Programming", professor, "Вт, 17.00");
            course.AddStudent(student);

            course.RemoveStudent(student);

            Assert.Empty(course.Students);
            Assert.Empty(student.Courses);
        }

        [Theory]
        [InlineData("онлайн")]
        [InlineData("офлайн")]
        public void Course_HasCorrectType(string expectedType)
        {
            var professor = new Professor("Иван", "Петров", "P001");
            Course course = expectedType == "онлайн"
                ? new OnlineCourse("Test", professor, "Вт, 17.00")
                : new OfflineCourse("Test", professor, "Вт, 17.00");

            Assert.Equal(expectedType, course.Type);
        }

        [Fact]
        public void GetSystemStatistics_ShouldReturnCorrectCounts()
        {
            _system.Clear();
            var professor = new Professor("Иван", "Петров", "P001");
            var student = new Student("Алексей", "Иванов", "S001");
            var onlineCourse = new OnlineCourse("C#", professor, "Вт, 17.00");
            var offlineCourse = new OfflineCourse("Math", professor, "Вт 17.00");

            _system.AddCourse(onlineCourse);
            _system.AddCourse(offlineCourse);
            _system.AddProfessor(professor);
            _system.AddStudent(student);

            var statistics = _system.GetSystemStatistics();

            Assert.Contains("Курсов: 2", statistics);
            Assert.Contains("Преподавателей: 1", statistics);
            Assert.Contains("Студентов: 1", statistics);
        }
    }
}

