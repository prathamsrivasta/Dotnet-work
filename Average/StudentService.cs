namespace MyApp.Services
{
    public class StudentService
    {
        public double CalculatePercentage(int marks, int totalMarks)
        {
            return (double)marks / totalMarks * 100;
        }
    }
}