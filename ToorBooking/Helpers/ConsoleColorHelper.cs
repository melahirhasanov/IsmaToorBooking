namespace ToorBooking.Helpers
{
    public static class ConsoleColorHelper
    {
        public static void WriteLine(string message, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(message);
            Console.ResetColor();
        }

        public static void Red(string message) => WriteLine(message, ConsoleColor.Red);
        public static void Green(string message) => WriteLine(message, ConsoleColor.Green);
        public static void Yellow(string message) => WriteLine(message, ConsoleColor.Yellow);
        public static void Blue(string message) => WriteLine(message, ConsoleColor.Blue);
        public static void Cyan(string message) => WriteLine(message, ConsoleColor.Cyan);
        public static void Magenta(string message) => WriteLine(message, ConsoleColor.Magenta);
    }
}
