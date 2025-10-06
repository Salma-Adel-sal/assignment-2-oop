namespace assignment_2_oop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 1
            //person[] people = new person[3];
            //people[0] = new person("salma", 21);
            //people[1] = new person("nora", 21);
            //people[2] = new person("yara", 22);


            //foreach (person person in people)
            //{
            //    Console.WriteLine(person.Name);
            //    Console.WriteLine(person.Age);
            //}
            #endregion

            #region 2
            //Console.WriteLine("enter x first point");
            //double.TryParse(Console.ReadLine(), out double x1);

            //Console.WriteLine("enter y first point");
            //double.TryParse(Console.ReadLine(), out double y1);

            //Point p1 = new Point(x1, y1);

            //Console.WriteLine("enter x for second point");
            //double.TryParse(Console.ReadLine(), out double x2);

            //Console.WriteLine(" enter y second point");
            //double.TryParse(Console.ReadLine(), out double y2);

            //Point p2 = new Point(x2, y2);

            //double dx = p2.X - p1.X;
            //double dy = p2.Y - p1.Y;

            //double distance = dx * dx + dy * dy;

            //Console.WriteLine(distance);
            #endregion

            #region 3

            //Console.WriteLine("enter first name : ");
            //string name1 = Console.ReadLine();

            //Console.WriteLine("enter first age");
            //int.TryParse(Console.ReadLine(), out int age1);

            //person p1 = new person(name1, age1);

            //Console.WriteLine("enter second name : ");
            //string name2 = Console.ReadLine();

            //Console.WriteLine("enter second age");
            //int.TryParse(Console.ReadLine(), out int age2);

            //person p2 = new person(name2, age2);

            //Console.WriteLine("enter third name : ");
            //string name3 = Console.ReadLine();

            //Console.WriteLine("enter third age");
            //int.TryParse(Console.ReadLine(), out int age3);

            //person p3 = new person(name3, age3);

            //Console.Clear();
            //Console.WriteLine("the oldest age");

            //if (p1.Age >= p2.Age && p1.Age >= p3.Age)
            //{
            //    Console.WriteLine(p1.Name);
            //    Console.WriteLine(p1.Age);
            //}

            //else if (p2.Age >= p1.Age && p2.Age >= p3.Age)
            //{
            //    Console.WriteLine(p2.Name)
            //        ; Console.WriteLine(p2.Age);
            //}
            //else
            //{
            //    Console.WriteLine(p3.Name);
            //    Console.WriteLine(p3.Age);
            //}


            #endregion

            #region 4
            Rectangle rectangle = new Rectangle();

            Console.WriteLine("enter width : ");
            double.TryParse(Console.ReadLine(), out double w);
            rectangle.Width = w;

            Console.WriteLine("enter height: ");
            double.TryParse(Console.ReadLine(), out double h);
            rectangle.Height = h;

            Console.Clear();
            rectangle.DispalyInfo();


            #endregion


        }
    }
}
