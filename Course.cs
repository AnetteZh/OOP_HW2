namespace CoursesSystem.Core
{
    public abstract class Course
    {
        public string Name { get; protected set; }
        public Professor Professor { get; set; }
        public abstract string Type { get; }
        public List<Student> Students { get; protected set; }
        public string Schedule { get; protected set; }

        protected Course(string name, Professor professor, string schedule)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Название курса не может быть пустым");

            Name = name;
            Professor = professor ?? throw new ArgumentNullException(nameof(professor));
            Students = new List<Student>();
            Schedule = schedule;
        }

        public virtual void AddStudent(Student student)
        {
            if (student == null)
                throw new ArgumentNullException(nameof(student));

            if (!Students.Contains(student))
            {
                Students.Add(student);
                student.EnrollInCourse(this);
            }
        }

        public virtual void RemoveStudent(Student student)
        {
            if (student != null && Students.Contains(student))
            {
                Students.Remove(student);
                student.DropCourse(this);
            }
        }

        public abstract string GetCourseInfo();
    }
}