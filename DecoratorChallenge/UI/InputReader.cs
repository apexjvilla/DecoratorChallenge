namespace DecoratorChallenge.UI
{
    public class InputReader
    {
        public static int ReadInput(string msg = "Please enter a number: ")
        {
            Console.WriteLine(msg);

            int result;

            while (!int.TryParse(Console.ReadLine(), out result))
            {
                Console.Clear();
                Console.WriteLine("Invalid input.");
                Console.WriteLine(msg);
            }

            return result;
        }
    }
}
