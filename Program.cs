class Student
{
    public static void Main(string[] args)
    {
     int bases, height;
     double area;
     Console.Write("Enter the the base of the triangle: ");
     bases = Convert.ToInt32(Console.ReadLine());
     Console.Write("Enter the height of the triangle: ");
     height = Convert.ToInt32(Console.ReadLine());
     area = (bases * height) / 2.0;
     Console.WriteLine("The area of the triangle is: " + area);
    }
}