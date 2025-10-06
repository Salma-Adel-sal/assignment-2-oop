using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_2_oop
{
    internal struct Rectangle
    {
        private double width;
        private double height;


       

        public double Width 
        {
            get { return width; }
            set
            {
                if (value < 0)
                    Console.WriteLine("error");
                else
                   width = value; 
            }
        }

        public double Height
        {
            get { return  height; }
            set
            {
                if (value < 0)
                    Console.WriteLine("error");
                else
                   height = value;
            }
        }

        public double Area
        {
            get { return width * height; }
        }

        public void DispalyInfo()
        {
            Console.WriteLine(width);
            Console.WriteLine(height);
            Console.WriteLine(Area);
        }

    }
}
