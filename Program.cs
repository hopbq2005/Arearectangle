public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Hay nhap chieu dai hinh chu nhat: ");
        double width = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Hay nhap chieu rong hinh chu nhat: ");
        double height = Convert.ToDouble(Console.ReadLine());

        double area = width * height;
        double perimeter = 2 * (width + height);

        Console.WriteLine("Dien tich hinh chu nhat la: " + area);
        Console.WriteLine("Chu vi hinh chu nhat la: " + perimeter);
    }
}