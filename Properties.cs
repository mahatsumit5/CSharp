using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.properties
{
    public class Rectangle
    {

        public static int CountofInstanceOfRect { get; private set; }
        private int _width;
        private int _height;
        public const int NumberOfSides = 4;
        public Rectangle(int width, int height)
        {
            _width = width;
            _height = height;
            ++CountofInstanceOfRect;
        }


        public int Width
        {
            get => _width;

            set => _width = value;
        }

        public int Height { get; private set; }



        public int GetHeight() => _height;
        public void SetHeight(int height)
        {
            _height = height;
        }
        public int CalculatePerimeter() => 2 * (Width + _height);

        public int CalculateArea() => Width * _height;

        public static void Describe()
        {
            Console.WriteLine("I am a rectangle");
        }
    }
}
