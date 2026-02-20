using OOP.calculator;
using OOP.exercise;
using OOP.overloading;
using OOP.properties;

var rectangle1 = new Rectangle(5, 10);
Rectangle.Describe();
rectangle1.Width = 7;
var shape = new ShapeMeasurementCalculator();
Console.WriteLine("numer of rectangle is" + Rectangle.CountofInstanceOfRect);

//Console.WriteLine("Height is " + rectangle1.GetHeight());
//Console.WriteLine("perimeter is " + shape.CalculatePerimeter(rectangle1));
//Console.WriteLine("Width is " + rectangle1.Width);
//Console.WriteLine("Area of a rectangle is" + rectangle1.CalculateArea());

//var booking = new HotelBooking("sumit", new DateTime(2026, 02, 18), 5);
//Console.WriteLine("my booking ends on" + booking.EndDate);

//var medicalAppointment = new MedicalAppointment("sumit", new DateTime(2024 / 2 / 20));
//medicalAppointment.Reschedule(new DateTime(2026, 10, 5));
//medicalAppointment.Reschedule(2, 5);

//var triangle = new Triangle(5, 10);
//int area = triangle.CalculateArea();
//Console.WriteLine("The area of a triangle is {0}", area);


////calculator
//var calculator1 = new Calculator();
//int result2=calculator1.Multiply(5, 10);
//int result=Calculator.Add(1, 2);
//Console.WriteLine("the result is " + result);
//Console.WriteLine("the result is " + result2);

public class ShapeMeasurementCalculator
{
    public int CalculatePerimeter(Rectangle rec) => 2 * (rec.Width + rec.GetHeight());

    public int CalculateArea(Rectangle rec) => rec.Width * rec.GetHeight();

}

