using OOP.exercise;
using OOP.overloading;

var rectangle1 = new Rectangle(5, 10);
var shape = new ShapeMeasurementCalculator();

Console.WriteLine("Height is " + rectangle1.Height);
Console.WriteLine("perimeter is " + shape.CalculatePerimeter(rectangle1));
Console.WriteLine("Width is " + rectangle1.Width);
Console.WriteLine("Area of a rectangle is" + rectangle1.CalculateArea());

var booking = new HotelBooking("sumit", new DateTime(2026, 02, 18), 5);
Console.WriteLine("my booking ends on" + booking.EndDate);

var medicalAppointment = new MedicalAppointment("sumit", new DateTime(2024 / 2 / 20));
medicalAppointment.Reschedule(new DateTime(2026, 10, 5));
medicalAppointment.Reschedule(2, 5);

var triangle = new Triangle(5, 10);
int area = triangle.CalculateArea();
Console.WriteLine("The area of a triangle is {0}", area);


public class Rectangle(int width, int height)
{

    public int Width = width;
    public int Height = height;

    public int CalculatePerimeter() => 2 * (Width + Height);

    public int CalculateArea() => Width * Height;

}
public class ShapeMeasurementCalculator
{
    public int CalculatePerimeter(Rectangle rec) => 2 * (rec.Width + rec.Height);

    public int CalculateArea(Rectangle rec) => rec.Width * rec.Height;

}

