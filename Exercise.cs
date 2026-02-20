using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.exercise

{

    //hotel booking
    public class HotelBooking
    {
        public string GuestName;
        public DateTime StartDate;
        public DateTime EndDate;


        public HotelBooking(string guestName, DateTime startDate, int lengthOfStayInDays)
        {
            GuestName = guestName;
            StartDate = startDate;
            EndDate = StartDate.AddDays(lengthOfStayInDays);
        }
    }

    //Area of a triangle
    public class Triangle
    {
        private int _base;
        private int _height;

        public Triangle(int bas, int height)
        {
            _base = bas;
            _height = height;
        }

        public int CalculateArea()
        {
            return ((_base * _height) / 2);

        }
        public string AsString()
        {
            return "Base is " + _base + ", height is " + _height;
        }

    }


    //Dog class

    public class Dog
    {
        private string _name;
        private string _breed;
        private int _weight;

        public Dog(string name, string breed, int weight)

        {
            this._name = name;
            this._breed = breed;
            this._weight = weight;

        }

        public Dog(string name, int weight)
        {
            this._name = name;
            this._weight = weight;
            this._breed = "mixed-breed";
        }

        public string Describe()
        {
            return $"This dog is named {_name}, it's a {_breed}, and" +
                $" it weighs {_weight} kilograms, " +
                $"so it's a {GetSize(_weight)} dog.";
        }

        private string GetSize(int weight)
        {
            if (weight < 5)
            {
                return "tiny";
            }
            else if (weight > 5 && weight < 30)
            {
                return "medium";
            }
            else
            {
                return "large";
            }
        }

    }

    //Properties
    public class Order
    {

        private string _item;

        private DateTime _date;


        public string Item { get; private set; }


        public DateTime Date
        {
            get => _date;


        }
        public Order(string item, DateTime date)
        {
            _item = item;
            _date = date;
        }
    }


    public class NumberToDayOfWeekTranslator
    {
        public static string Translate(int num)
        {
            return num switch
            {
                1 => "Monday",
                2 => "Tuesday",
                3 => "Wednesday",
                4 => "Thursday",
                5 => "Friday",
                6 => "Saturday",
                7 => "Sunday",
                _ => "Invalid day of the week",
            };
        }
    }
}