namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Animal[] animals =
            {
              new Tiger("Tiger", "Yellow"),
              new Cangaroo("Cangaroo", 2.5f),
              new Tiger("Pantera", "Black"),
              new Cangaroo("Jumping", 5.3f)
        };
            foreach (var animal in animals) 
            {
                animal.Show();
            }
        }
        class Animal
        {
            public string? Name {  get; set; }
            public Animal(string? name)
            {
                Name = name;
            }
            public virtual void Show()
            {
                Console.WriteLine($"Animal: {Name}");
            }

        }
        class Tiger: Animal
        {
            public string? Color { get; set; }
            public Tiger(string? name, string? color) : base(name)
            {
                Color = color;
            }
            public override void Show()
            {
                base.Show();
                Console.WriteLine($"Color: {Color}");
                Console.WriteLine("-------------------------------------------");
            }
        }
        class Cangaroo : Animal
        {
            float JumpHeight { get; set; }
            public Cangaroo(string? name,float jumpHeight) : base(name)
            {
                JumpHeight = jumpHeight;
            }
            public override void Show()
            {
                base.Show();
                Console.WriteLine($"Jump Height: {JumpHeight} meters");
                Console.WriteLine("-------------------------------------------");

            }
        }
    }
}
