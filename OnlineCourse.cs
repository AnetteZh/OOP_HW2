namespace CoursesSystem.Core
{
    public class OnlineCourse : Course
    {
        public string PlatformName { get; set; }
        public override string Type => "онлайн";

        public OnlineCourse(string name, Professor professor, string schedule, string platform = null)
            : base(name, professor, schedule)
        {
            PlatformName = platform;
        }

        public override string GetCourseInfo()
        {
            return $"{Name} {Type} - преподаватель {Professor.FullName}, расписание:{Schedule}, платформа проведения: {PlatformName ?? "не указана"}";
        }

    }
}