namespace CoursesSystem.Core
{
    public class OfflineCourse : Course
    {
        public string Classroom { get; set; }
        public override string Type => "офлайн";

        public OfflineCourse(string name, Professor professor, string schedule, string classroom = null)
            : base(name, professor, schedule)
        {
            Classroom = classroom;
        }

        public override string GetCourseInfo()
        {
            return $"{Name} {Type} - преподаватель {Professor.FullName}, расписание:{Schedule}, аудитория: {Classroom ?? "не указана"}";
        }
    }
}