namespace CoursesSystem.Core
{
    public class Student
    {
        public string Name { get; protected set; }
        public string Surname { get; protected set; }
        public string FullName => $"{Name} {Surname}";
        public string ID { get; protected set; }
        public List<Course> Courses { get; protected set; }

        public Student(string name, string surname, string id)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Поле 'имя' не может быть пустым");
            if (string.IsNullOrWhiteSpace(surname))
                throw new ArgumentException("Поле 'фамилия' не может быть пустым");
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("ID не может быть пустым");

            Name = name;
            Surname = surname;
            ID = id;
            Courses = new List<Course>();
        }

        public virtual void EnrollInCourse(Course course)
        {
            if (course == null)
                throw new ArgumentNullException(nameof(course));

            if (!Courses.Contains(course))
            {
                Courses.Add(course);
            }
        }

        public virtual void DropCourse(Course course)
        {
            if (course == null)
                throw new ArgumentNullException(nameof(course));

            if (!Courses.Contains(course))
                throw new ArgumentException("Такого курса не существует");

            Courses.Remove(course);
        }

        public List<Course> GetCoursesByType(string type)
        {
            return Courses.Where(c => c.Type.ToLower() == type.ToLower()).ToList();
        }

        public virtual string GetInfo()
        {
            return $"{FullName} - ID {ID}, Курсов: {Courses.Count}";
        }
    }
}