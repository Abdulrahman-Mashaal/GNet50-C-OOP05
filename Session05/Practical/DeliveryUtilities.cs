namespace Session05.Practical
{
    // static class: contains only static members and cannot be instantiated:
    // DeliveryUtilities u = new DeliveryUtilities();   // compile error CS0712 / CS0723
    // Its methods are called on the class name, so Main() does not repeat the same printing code
    public static class DeliveryUtilities
    {
        private const int LineLength = 42;

        // Prints one line: '=' by default, or another symbol such as '-'
        public static void PrintSeparator(char symbol = '=')
        {
            Console.WriteLine(new string(symbol, LineLength));
        }

        // Prints a title between two separators, "Delivery Center" by default
        public static void PrintSystemTitle(string title = "Delivery Center", char symbol = '=')
        {
            PrintSeparator(symbol);
            Console.WriteLine(title);
            PrintSeparator(symbol);
        }
    }
}
