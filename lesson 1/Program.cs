namespace lesson_1
{
    public class Program
    {
        static void Main(string[] args)
        {
            car[] cars = new car[4];
            cars[0] = new car("mazda", "blue", 5, 2025, true);
            cars[1] = new car("toyota", "black", 8, 2000, true);
            cars[2] = new car("kadilak", "white", 7, 2015, false);
            cars[3] = new car("skoda", "red", 10, 1999, false);

            for (int i = 0; i < cars.Length; i++)
            {
                if (!cars[i].Rentedcar())
                 Console.WriteLine(cars[i]);
            }
            
            for(int i = 1; i < cars.Length; i++) {
                cars[i].Description();
        }
            for (int i = 1; i < cars.Length; i++)
            {
                cars[i].Bigcar();
            }
            for (int i = 1; i < cars.Length; i++)
            {
                cars[i].New();
            }

        }
}
