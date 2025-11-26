namespace CoursesSystem.Core
{
    public class Professor : Student
    {
        public string Degree { get; set; }

        public Professor(string name, string surname, string professorId, string degree = null)
            : base(name, surname, professorId)
        {
            Degree = degree;
        }

        public override void EnrollInCourse(Course course)
        {
            base.EnrollInCourse(course);
            course.Professor = this;
        }

        public override string GetInfo()
        {
            return $"{FullName} - ID {ID}, ({Degree ?? "Степень не указана"}), Курсов: {Courses.Count}";
        }
    }
}