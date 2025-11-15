using System;

namespace CarPartsProject
{
    public class Parts
    {
        public int PartNum { get; set; }
        public string PartName { get; set; }
        public string PartDescription { get; set; }
        public double Cost { get; set; }

        public Parts(int partNum, string partName, string partDescription, double cost)
        {
            PartNum = partNum;
            PartName = partName;
            PartDescription = partDescription;
            Cost = cost;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("How many parts would you like to enter? ");
            if (!int.TryParse(Console.ReadLine(), out int partCount) || partCount <= 0)
            {
                Console.WriteLine("Invalid number. Exiting.");
                return;
            }

            Parts[] partsArray = new Parts[partCount];

            for (int i = 0; i < partCount; i++)
            {
                Console.WriteLine($"\nEntering data for Part #{i + 1}");

                Console.Write("Enter Part Number: ");
                int partNum = int.TryParse(Console.ReadLine(), out int pn) ? pn : 0;

                Console.Write("Enter Part Name: ");
                string partName = Console.ReadLine() ?? "";

                Console.Write("Enter Part Description: ");
                string description = Console.ReadLine() ?? "";

                Console.Write("Enter Part Cost: ");
                double cost = double.TryParse(Console.ReadLine(), out double c) ? c : 0.0;

                partsArray[i] = new Parts(partNum, partName, description, cost);
            }

            Console.WriteLine("\n----- Parts Menu -----");
            for (int i = 0; i < partsArray.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {partsArray[i].PartName}");
            }

            Console.Write("\nEnter the number of the part you want to view: ");
            if (int.TryParse(Console.ReadLine(), out int choice) && choice >= 1 && choice <= partsArray.Length)
            {
                PrintPart(partsArray[choice - 1]);
            }
            else
            {
                Console.WriteLine("Invalid selection.");
            }

            Console.WriteLine("\nProgram finished. Press any key to exit.");
            Console.ReadKey();
        }

        static void PrintPart(Parts part)
        {
            Console.WriteLine("\n----- Part Details -----");
            Console.WriteLine($"Part Number: {part.PartNum}");
            Console.WriteLine($"Part Name: {part.PartName}");
            Console.WriteLine($"Description: {part.PartDescription}");
            Console.WriteLine($"Cost: ${part.Cost:F2}");
        }
    }
}
