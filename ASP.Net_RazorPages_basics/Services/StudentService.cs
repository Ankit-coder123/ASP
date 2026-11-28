using AspNetRazorPagesBasics.Models;

namespace AspNetRazorPagesBasics.Services;

// Simple in-memory "database" (data is lost when the app stops)
public class StudentService
{
    private readonly List<Student> _students = new()
    {
        new Student { Id = 1, Name = "Ankit", Email = "ankit@example.com", Course = "B.Tech IT", Age = 21 },
        new Student { Id = 2, Name = "Riya",  Email = "riya@example.com",  Course = "B.Tech CSE", Age = 20 }
    };
    private int _nextId = 3;
    private readonly object _lock = new();

    public List<Student> GetAll()
    {
        lock (_lock) { return _students.OrderBy(s => s.Id).ToList(); }
    }

    public Student? GetById(int id)
    {
        lock (_lock) { return _students.FirstOrDefault(s => s.Id == id); }
    }

    public void Add(Student student)
    {
        lock (_lock)
        {
            student.Id = _nextId++;
            _students.Add(student);
        }
    }

    public bool Update(Student student)
    {
        lock (_lock)
        {
            var existing = _students.FirstOrDefault(s => s.Id == student.Id);
            if (existing == null) return false;
            existing.Name = student.Name;
            existing.Email = student.Email;
            existing.Course = student.Course;
            existing.Age = student.Age;
            return true;
        }
    }

    public bool Delete(int id)
    {
        lock (_lock) { return _students.RemoveAll(s => s.Id == id) > 0; }
    }
}
