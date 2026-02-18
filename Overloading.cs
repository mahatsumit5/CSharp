using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.overloading
{
    class MedicalAppointment
    {

        private string _patientName;
        private DateTime _date;

        public DateTime GetMedicalDate() => _date;
        //constructor overloading
        public MedicalAppointment(string patientName, DateTime date)

        {
            _patientName = patientName;
            _date = date;
        }

        public MedicalAppointment(string patientName) : this(patientName, 7)
        {

        }

        public MedicalAppointment(string patientName, int daysFromNow)
        {
            _patientName = patientName;
            _date = DateTime.Now.AddDays(daysFromNow);
        }

        //method overloading
        public void Reschedule(DateTime date)
        {
            _date = date;
        }

        public void Reschedule(int month, int day)
        {
            _date = new DateTime(_date.Year, month, day);
            var printer = new MedicalAppointmentPrinter();
            printer.Print(this);
        }
    }

    class MedicalAppointmentPrinter
    {
        public  void Print(MedicalAppointment appointment) => Console.WriteLine("Your appointment will take place on {0}", appointment.GetMedicalDate());
    }
}
