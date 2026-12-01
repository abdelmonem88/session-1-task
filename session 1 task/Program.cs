namespace session_1_task
{
    internal class Program
    {
        static void Main(string[] args)
        {   // Declare variables for carpet charges and sales tax
            int smallCarpetCharge = 25;
            int largeCarpetCharge = 35;
            double salesTax = .06;

            // Display welcome message and prompt user for input
            Console.WriteLine("Welcome to the Carpet Cleaning Service!");
            Console.WriteLine("Enter the number of small carpets:");
            int numOfSmallCarpets = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter the number of large carpets:");
            int numOfLargeCarpets = int.Parse(Console.ReadLine());

            // Calculate total cost, tax, and grand total
            double totalCost = (numOfSmallCarpets * smallCarpetCharge) + (numOfLargeCarpets * largeCarpetCharge);
            double tax = totalCost * salesTax;
            double grandTotal = totalCost + tax;

            // Display the invoice
            string invoice = $@"Estimate for carpet cleaning service
                             Number of small carpets: {numOfSmallCarpets}
                             Number of large carpets: {numOfLargeCarpets}
                             Price per small carpet: ${smallCarpetCharge}
                             Price per large carpet: ${largeCarpetCharge}
                             Cost: ${totalCost}
                             Tax: ${tax}
                             ============================================
                             Grand total: ${grandTotal}
                             This estimate is valid for 30 days";
            Console.WriteLine(invoice);
            Console.ReadLine();
        }
    }
}
