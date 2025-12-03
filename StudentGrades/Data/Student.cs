namespace StudentGrades.Models
{
    public class Student
    {
        public int Id { get; set; }

        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string Patronymic { get; set; }

        public string FullName => $"{LastName} {FirstName} {Patronymic}";

        // Новые поля
        public string Course { get; set; }  // Например, "1 курс"
        public string Group { get; set; }   // Например, "A"

        public List<Grade> Grades { get; set; } = new();
    }
}
