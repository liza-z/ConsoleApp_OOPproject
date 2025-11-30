namespace ConsoleApp_OOPproject.Models
{
    public class Student
    {
        private string? _name;
        private string? _grade;
        private int _rollNumber;

        public required string Name
        {
            get => _name ?? string.Empty;
            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException();
                }
                else
                {
                    _name = value;
                }
            }
        }
        public int RollNumber
        {
            get => _rollNumber;
            set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException();
                }
                else
                {
                    _rollNumber = value;
                }
            }
        }

        public string Grade
        {
            get => _grade ?? string.Empty;
            set
            {
                if ("ABCDEF".Contains(value) && value.Length == 1)
                {
                    _grade = value;
                }
                else
                {
                    throw new Exception();
                }
            }
        }

        public Student() { }
        public Student(string Name, int RollNumber, char Grade)
        {
            this.Name = Name;
            this.RollNumber = RollNumber;
            this.Grade = Grade.ToString();
        }


        public override string ToString()
        {
            return $"Roll number: {RollNumber}, Name: {Name}, Grade: {Grade}";
        }

    }
}
