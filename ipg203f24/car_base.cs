using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ipg203f24
{
    interface car_edit
    {
        void Car_sale();
        void print();
        int get_ID();

    }
    public abstract class car_base
    {

        public static int all_car_count = 0;
        public static int car_sale = 0;

        protected int m_id { set; get; }

        protected string m_type { set; get; }


        public abstract void newm(int id , string type);

       
    }
}
