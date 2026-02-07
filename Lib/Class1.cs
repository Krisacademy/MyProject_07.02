namespace Lib
{
    public class Student
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int Age { get; set; }

        public Student() { }
        public Student(string name, int age, string description)
        {
            Name = name;
            Age = age;
            Description = description;
        }
        public override string ToString()
        {
            return $"Name: {Name}\t Age: {Age}\tDescription: {Description}\n";
        }
    }
}
