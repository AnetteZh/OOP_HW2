namespace CoursesSystem.Core
{
    public class ManagementSystem
    {
        private static ManagementSystem _instance;
        private Dictionary<string, Course> _courses;
        private Dictionary<string, Professor> _professors;
        private Dictionary<string, Student> _students;

        public static ManagementSystem Instance => _instance ??= new ManagementSystem();

        private ManagementSystem()
        {
            _courses = new Dictionary<string, Course>();
            _professors = new Dictionary<string, Professor>();
            _students = new Dictionary<string, Student>();
        }

        public void AddCourse(Course course)
        {
            if (course == null)
            {
                throw new ArgumentNullException(nameof(course));
            }
            if (_courses.ContainsKey(course.Name.ToLower()))
            {
                throw new ArgumentException($"Такое название ({course.Name}) уже существует");
            }
            _courses.Add(course.Name.ToLower(), course);

            string professorKey = course.Professor.ID.ToLower();
            if (!_professors.ContainsKey(professorKey))
            {
                _professors.Add(professorKey, course.Professor);
            }
        }

        public void RemoveCourse(string courseName)
        {
            string key = courseName.ToLower();

            if (!_courses.ContainsKey(key))
                throw new ArgumentException($"Курс с названием '{courseName}' не найден");

            var course = _courses[key];

            course.Professor.DropCourse(course);

            foreach (var student in course.Students.ToList())
            {
                student.DropCourse(course);
            }

            _courses.Remove(key);
        }

        public Course GetCourse(string courseName)
        {
            if (!_courses.ContainsKey(courseName.ToLower()))
            {
                throw new ArgumentException($"Курс с названием '{courseName}' не найден");
            }
            return _courses[courseName.ToLower()];
        }

        public List<Course> GetAllCourses()
        {
            return _courses.Values.ToList();
        }

        public void AddProfessor(Professor professor)
        {
            if (professor == null)
                throw new ArgumentNullException(nameof(professor));

            string key = professor.ID.ToLower();

            if (_professors.ContainsKey(key))
                throw new ArgumentException($"Преподаватель с ID '{professor.ID}' уже существует в системе");

            _professors.Add(key, professor);
        }

        public Professor GetProfessor(string professorId)
        {
            if (!_professors.ContainsKey(professorId.ToLower()))
            {
                throw new ArgumentException($"Преподаватель '{professorId}' не найден");
            }
            return _professors[professorId.ToLower()];
        }

        public List<Course> GetCoursesByProfessor(string professorId)
        {
            var professor = GetProfessor(professorId);
            return professor?.Courses ?? new List<Course>();
        }

        public void AddStudent(Student student)
        {
            if (student == null)
                throw new ArgumentNullException(nameof(student));

            string key = student.ID.ToLower();

            if (_students.ContainsKey(key))
                throw new ArgumentException($"Студент с ID '{student.ID}' уже существует в системе");

            _students.Add(key, student);
        }

        public Student GetStudent(string studentId)
        {
            if (!_students.ContainsKey(studentId.ToLower()))
            {
                throw new ArgumentException($"Студент '{studentId}' не найден");
            }
            return _students[studentId.ToLower()];
        }

        public void EnrollStudentInCourse(string studentId, string courseName)
        {
            var student = GetStudent(studentId);
            var course = GetCourse(courseName);

            if (student == null)
                throw new ArgumentException($"Студент с ID '{studentId}' не найден");
            if (course == null)
                throw new ArgumentException($"Курс '{courseName}' не найден");

            course.AddStudent(student);
        }

        public void DropStudentFromCourse(string studentId, string courseName)
        {
            var student = GetStudent(studentId);
            var course = GetCourse(courseName);

            if (student == null)
                throw new ArgumentException($"Студент с ID '{studentId}' не найден");
            if (course == null)
                throw new ArgumentException($"Курс '{courseName}' не найден");

            course.RemoveStudent(student);
        }

        public string GetSystemStatistics()
        {
            return $"Система управления курсами:\n" +
                   $"Курсов: {_courses.Count}\n" +
                   $"Преподавателей: {_professors.Count}\n" +
                   $"Студентов: {_students.Count}\n" +
                   $"Онлайн курсов: {_courses.Values.Count(c => c is OnlineCourse)}\n" +
                   $"Офлайн курсов: {_courses.Values.Count(c => c is OfflineCourse)}";
        }
        public void Clear()
        {
            _courses.Clear();
            _professors.Clear();
            _students.Clear();
        }
    }
}