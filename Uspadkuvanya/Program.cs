namespace Uspadkuvanya
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Figura[] figuri = new Figura[]
            {
                new Pryamokut(3,4),
                new Kolo(5),
                new TrikutPryamokut(3,4),
                new Trapecia(3,4,5)
            };
            foreach (Figura figura in figuri)
            {
                Console.WriteLine($"Ploshad {figura.GetType().Name} = {figura.Ploshad():F2}");
            }
            Console.WriteLine("===================================================");

            int[] ages = new int[] { -1, 35, 120 };

            foreach (var item in ages)
            {
                try
                {
                    Person person = new Person(item);
                    Console.WriteLine("Uspishno sozdano" + person.Age);
                }

                catch (InvalidAgeException ex)
                {
                    Console.WriteLine($"ERROR:" + ex.Message);
                }
            }

        }
    }
    abstract class Figura
    {
        public abstract double Ploshad();
    }
    class Pryamokut : Figura
    {
        public double a, b;
        public Pryamokut(double a, double b)
        {
            this.a = a;
            this.b = b;
        }
        public override double Ploshad()
        {
            return a * b;
        }
    }
    class Kolo: Figura
    {
        public double r;
        public Kolo(double r)
        {
            this.r = r;
        }
        public override double Ploshad()
        {
            return Math.PI * r * r;
        }
    }
    class TrikutPryamokut: Figura
    {
        public double a, b;
        public TrikutPryamokut(double a, double b)
        {
            this.a = a;
            this.b = b;
           
        }
        public override double Ploshad()
        {
            
            return (05*a*b); 
        }
    }
    class Trapecia : Figura
    {
        double a, b, c;
        public Trapecia(double a, double b, double c)
        {
            this.a = a;
            this.b = b;
            this.c = c;
        }
        public override double Ploshad()
        {
            return ((a + b) /2) * c;
        }
    }
    class InvalidAgeException:ArgumentException
    {
        public InvalidAgeException(string message) : base(message) { }
    }
    class Person
    {
        int age;
        public int Age
        {
            get
            {
                return age;
            }
            set
            {
                if (value<0 || value>=120)
                {
                    throw new InvalidAgeException("Invalid age");
                }
                age = value;
            }
        }
        public Person(int age)
        {
            Age = age;
        }
    }
}
