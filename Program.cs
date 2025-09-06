using System;

namespace program {

    class program {

        static void Main(string[] args) {
            // Console.WriteLine("введите ваше имя: ");
            //string? name =
            // Console.ReadLine();
            // Console.WriteLine($"ваше имя - {name}");
            //int number = 10;
            //Console.WriteLine(number);
            // Console.WriteLine("Введите ваше имя");
            //string? name =
            // Console.ReadLine();
            //int number = Convert.ToInt32(Console.ReadLine());
            //string city = Console.ReadLine();
            // Console.WriteLine($"ваше имя - {name}, ваш возраст - {number}, ваш город - {city}");
            //Console.Write("введите ваш возраст");
            //int age = int.Parse
            //(Console.ReadLine());
            //int age2 = Convert.ToInt32
            // (Console.ReadLine());
            //Console.WriteLine(age);
            //int number = 250;
            //byte number2 = (byte) (number =10);
            //Console.WriteLine(number2);
            //bool alive = true;
            //bool isDead = false;
            //double idouble = 4.5;
            //float iffloat = 4.3F;
            //decimal idecimal = 3.4m;
            //object fdf = 666;
            //var name = "DFS";
            //string name2;
            //name2 = "adghab";
            //char symbol = 'd';
            //Console.WriteLine(int.MinValue);

            // задание 1
            string a = "the last of as";
            int c = 9;
            double b= 3.4;
            char bukva = 'z';
            Console.WriteLine(a);
            Console.WriteLine(c);
            Console.WriteLine(b);
            Console.WriteLine(bukva);
            // zadanie 2
            Console.WriteLine("I need more power");
            Console.WriteLine("I need more power");
            Console.WriteLine("I need more power");
            Console.WriteLine("I need more power");
            //zadanie 3
            Console.WriteLine("\"I need more power\"");
            //zadanie 4
            int monitor = Convert.ToInt32(Console.ReadLine());
            int blok = Convert.ToInt32(Console.ReadLine());
            int klava = Convert.ToInt32(Console.ReadLine());
            int mish = Convert.ToInt32(Console.ReadLine());
            int zv = monitor + blok + klava + mish; 
            Console.WriteLine(zv);
            // 5 zadanie
            int aa = Convert.ToInt32(Console.ReadLine());
            int bb = Convert.ToInt32(Console.ReadLine());
            double v = 3 * Math.Pow((aa + bb), 3) + 275 * Math.Pow(bb, 2) - 127 * aa - 41;
            Console.WriteLine(v);
            //zadanie 6
            string imya = Console.ReadLine();
            int age = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine($"Привет, {imya}@\nСейчас тебе {age}\nВ следующем году тебе будет {age+1}");
            //zad 7
            string name = Console.ReadLine();
            int number = Convert.ToInt32(Console.ReadLine());
            string city = Console.ReadLine();
            Console.WriteLine($"Привет, {name}! Тебе {number} лет, ваш город - {city}");
            //zad 8
            int gradus = Convert.ToInt32(Console.ReadLine());
            double f = gradus * 9 / 5 + 32;
            Console.WriteLine(f);
        }
    }
}
