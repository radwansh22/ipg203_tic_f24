using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ipg203f24.Company;

namespace ipg203f24
{
    internal class Program
    {

        public delegate void Start();
        static Bmw[] car_bmw;
        static kiy[] car_kiy;
        static mazada[] car_mazada;
        static void Main(string[] args)
        {
            Start go = UI;
            go += choies;
            while (true)
            {
                go();
            }
        }
        static void UI()
        {
            Console.WriteLine("Car shop");
            Console.WriteLine("1- add new car");
            Console.WriteLine("2- Sale car ");
            Console.WriteLine("3- Get count of all car");
            Console.WriteLine("4- Get count saled car");
            Console.WriteLine("5- show all car ");
            Console.WriteLine("6- Exit");
        }
        static void choies()
        {
            string cho = Console.ReadLine();
            if (cho == "1")
            {
                add_car();
            }
            else if (cho == "2")
            {
                show_all_car();
                Make_sale();  
            }
            else if (cho == "3")
            {
                Console.WriteLine("Number of Cars you have : "+ car_base.all_car_count);
            }
            else if (cho == "4")
            {
                Console.WriteLine("Number of Cars you sale : " + car_base.car_sale);
            }
            else if (cho == "5")
            {
                show_all_car();
            }
            else if (cho == "6")
            {
                Environment.Exit(0);
            }

        }
        static void add_car()
        {
            car_type t_c = car_type.none;

            Console.Write("1- Bmw 2-kiy 3-mazada");
            string ask_type = Console.ReadLine();

            if (ask_type == "1")
            {
                t_c = car_type.Bmw;
            }
            if (ask_type == "2")
            {
                t_c = car_type.kiy;
            }
            if (ask_type == "3")
            {
                t_c = car_type.mazada;
            }

            Console.Write("Number Car Want add : ");
            int number_of_car = int.Parse(Console.ReadLine());

            switch (t_c)
            {
                case car_type.Bmw:
                    car_bmw = new Bmw[number_of_car];

                    for (int i = 0; i < car_bmw.Length; i++)
                    {
                        car_bmw[i] = new Bmw();
                        Console.Write("ID : ");
                        int id = int.Parse(Console.ReadLine());
                        Console.Write("Type : 1-normal 2-auto");
                        string type = Console.ReadLine();
                        Console.Write("name : ");
                        string name = Console.ReadLine();
                        Console.Write("description : ");
                        string description = Console.ReadLine();

                        car_bmw[i].ADD(id , type , name, description);
                    }

                    break;
                case car_type.kiy:
                    car_kiy = new kiy[number_of_car];

                    for (int i = 0; i < car_kiy.Length; i++)
                    {
                        car_kiy[i] = new kiy();
                        Console.Write("ID : ");
                        int id = int.Parse(Console.ReadLine());
                        Console.Write("Type : 1-normal 2-auto");
                        string type = Console.ReadLine();
                        Console.Write("name : ");
                        string name = Console.ReadLine();
                        Console.Write("description : ");
                        string description = Console.ReadLine();

                        car_kiy[i].ADD(id, type, name, description);
                    }
                    break;
                case car_type.mazada:
                    car_mazada = new mazada[number_of_car];

                    for (int i = 0; i < car_mazada.Length; i++)
                    {
                        car_mazada[i] = new mazada();

                        Console.Write("ID : ");
                        int id = int.Parse(Console.ReadLine());
                        Console.Write("Type : 1-normal 2-auto");
                        string type = Console.ReadLine();
                        Console.Write("name : ");
                        string name = Console.ReadLine();
                        Console.Write("description : ");
                        string description = Console.ReadLine();

                        car_mazada[i].ADD(id, type, name, description);
                    }

                    break;
                default:
                    Console.WriteLine("not found type");
                    break;
            }
        }
        public static void show_all_car()
        {
            if (car_bmw != null)
            {
                for (int i = 0; i < car_bmw.Length; i++)
                {
                    car_bmw[i].print();
                }
            }
            if (car_kiy != null)
            {
                for (int i = 0; i < car_kiy.Length; i++)
                {
                    car_kiy[i].print();
                }
            }
            if (car_mazada != null)
            {
                for (int i = 0; i < car_mazada.Length; i++)
                {
                    car_mazada[i].print();
                }
            }
        }

        public static void Make_sale()
        {
            Console.WriteLine("Give number car want Sale : ");
            int number_sale = int.Parse(Console.ReadLine());

            if (car_bmw != null)
            {
                for (int i = 0; i < car_bmw.Length; i++)
                {
                    if (number_sale == car_bmw[i].get_ID())
                    {
                        car_bmw[i].Car_sale();
                    }
                }
            }
            if (car_kiy != null)
            {
                for (int i = 0; i < car_kiy.Length; i++)
                {
                    if (number_sale == car_kiy[i].get_ID())
                    {
                        car_kiy[i].Car_sale();
                    }
                }
            }
            if (car_mazada != null)
            {
                for (int i = 0; i < car_mazada.Length; i++)
                {
                    if (number_sale == car_mazada[i].get_ID())
                    {
                        car_mazada[i].Car_sale();
                    }
                }
            }
        }

        public enum car_type
        {
            Bmw,
            kiy,
            mazada,
            none
        }
    }
}
