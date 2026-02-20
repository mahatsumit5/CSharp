using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.SingleRespPrinciple
{
     class Names
    {
        private List<string> _names = new();
    
        public void AddName(string name)
        {
            if (isValid(name))
            {

                _names.Add(name);

            }
        }

        private bool isValid(string name)
        {
            return name.Length >= 2 &&
                name.Length < 25 &&
                char.IsUpper(name[0]) &&
                name.All(char.IsLetter);
        }
}
}
