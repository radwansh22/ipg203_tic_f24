using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ipg203f24.Company
{
    internal class Bmw : car_base, car_edit
    {
        public string m_name { get; private set; }
        public string m_description { get; private set; }


        private string IsSale;

        
        public void ADD(int id, string type, string name, string description)
        {
            newm(id, type);
            m_name = name;
            m_description = description;
            IsSale = "not Sale";
            all_car_count++;
        }

        public override void newm(int id, string type)
        {
            m_id = id;
            m_type = type;
        }

        public void Car_sale()
        {
            IsSale = "Saled";
            car_sale++;
            Console.WriteLine("The car is Saled");
        }

        public int get_ID()
        {
            return m_id;
        }

        public void print()
        {
            Console.WriteLine("Car ID");
            Console.WriteLine(m_id);
            Console.WriteLine("Car type");
            Console.WriteLine(m_type);
            Console.WriteLine("Car Name");
            Console.WriteLine(m_name);
            Console.WriteLine("Car Descriptio");
            Console.WriteLine(m_description);
            Console.WriteLine("Car stat");
            Console.WriteLine(IsSale);
        }
    }
}
