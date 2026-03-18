using System.CodeDom.Compiler;

namespace InsuranceApp
{
    public class Program
    {
        // Global Variables
        public static string deviceName = "";
        public static int laptopCounter = 0;
        public static int desktopCounter = 0;
        public static int otherCounter = 0;
        public static decimal insuranceDiscount = 0;
        public static double deviceValueRate = 0.05;
        public static string generateSummary = "";
        public static int totalDeviceCost = 0;
        public static int numberDevices = 0;

        static void Main(string[] args)
        {
            // Display Insurance App Title Screen
            Console.WriteLine("                                                                             \r\n▄▄▄▄▄                                                     ▄▄▄▄               \r\n ███                                                    ▄██▀▀██▄             \r\n ███  ████▄ ▄█▀▀▀ ██ ██ ████▄  ▀▀█▄ ████▄ ▄████ ▄█▀█▄   ███  ███ ████▄ ████▄ \r\n ███  ██ ██ ▀███▄ ██ ██ ██ ▀▀ ▄█▀██ ██ ██ ██    ██▄█▀   ███▀▀███ ██ ██ ██ ██ \r\n▄███▄ ██ ██ ▄▄▄█▀ ▀██▀█ ██    ▀█▄██ ██ ██ ▀████ ▀█▄▄▄   ███  ███ ████▀ ████▀ \r\n                                                                 ██    ██    \r\n                                                                 ▀▀    ▀▀    ");
           
            Console.WriteLine("\n\nThis App Will Help You To Figure Out Your Device Value And Costs Using The Information Provided");
           
            Console.WriteLine("\n\nPress Enter To Continue...");
            Console.ReadLine();

            Console.Clear();

            // Repeat OneDevice() Until All Device Data Has Been Inputed
            char continueInput = 'y';
            while (continueInput == 'y' || continueInput.Equals('y'))
            {
                Console.WriteLine(OneDevice());

                Console.WriteLine("Press Enter To Continue...");
                Console.ReadLine();

                Console.Clear();

                Console.WriteLine();
                continueInput = CheckContinueInput("\n\nDo You Want To Process Another Device? (y/n)");

                Console.Clear();

            }


            Console.WriteLine(generateSummary);

            Console.WriteLine("\n\n---------Device Summary----------");
            Console.WriteLine($"Device Name: {deviceName}");
            Console.WriteLine($"Total Cost For {numberDevices} {deviceName} is {totalDeviceCost}");
            Console.WriteLine();



            // Capture Device data

            // Calculate Cost

            // Calculate Value Loss Over 6 Months 

            // Convert Number Into Device Category

            // Calculate Number Of Devices In Each Category

            // Calculate Total Inssurance Cost 

            // Calculate Most Expensive Device

            // Calculate Total Device Summary 
        }


        // Collect Device Data And Generate Summary

        public static string OneDevice()
        {
            // Declare Local Variables
            string deviceName;
            int numberDevices;
            decimal deviceCost;
            int deviceCategory;
            decimal deviceValue;
            decimal totalInsurance;
            string topDevice;
            decimal topCost;
            List<int> MONTHS = new List<int> { };


            Console.WriteLine("----------Insert Device Data----------");

            // Capture Device Data
            // Return Device Data

            Console.WriteLine("\n\nEnter Device Cost:");
            Console.ReadLine(deviceCost);

            return "OneDevice";
        }
    }
}
    