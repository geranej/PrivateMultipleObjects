using System;
using System.Security.Cryptography;

namespace PrivateMultipleObjects
{

    class Machine
    {
        private string name;
        private string description;
        private string manufacturer;



        public Machine()
        {
            this.name = string.Empty;
            this.description = string.Empty;
            this.manufacturer = string.Empty;
        }

        public Machine(string name, string description, string manufacturer)
        {
            this.name = name;
            this.description = description;
            this.manufacturer = manufacturer;
        }
        public string GetName() 
        { 
            return name; 
        }
        public void SetName(string name) 
        { 
            this.name = name;
        }

        public string GetDescription() {
            return description; 
        }
        public void SetDescription(string description) 
        { 
            this.description = description;
        }

        public string GetManufacturer()
        { 
            return manufacturer;
        }
        public void SetManufacturer(string manufacturer) 
        { 
            this.manufacturer = manufacturer;
        }
        public virtual void addChange()
        {
            Console.WriteLine("Machine Name:");
            SetName(Console.ReadLine());
            Console.WriteLine("Machine Description:");
            SetDescription(Console.ReadLine());
            Console.WriteLine("Machine Manufacturer:");
            SetManufacturer(Console.ReadLine());

        }
        public virtual void printMachine()
        {
            Console.WriteLine();
            Console.WriteLine($"    NAME: {GetName()}");
            Console.WriteLine($"    DESCRIPTION: {GetDescription()}");
            Console.WriteLine($"    MANUFACTURED BY: {GetManufacturer()}");
        }
    }
    class Battlemech : Machine
    {
        private int weight;
        private string weightClass;

        public Battlemech() 
            :base()
        { 
            this.weight = 0;
            this.weightClass = string.Empty;

        }
        public Battlemech(string name, string description, string manufacturer, int weight, string weightclass)
            : base(name, description, manufacturer)
        {
            this.weight = weight;
            this.weightClass = weightclass;
        }

        public void SetWeight(int weight)
        {
            this.weight = weight; 
        }
        public void SetWeightClass(string weightclass)
        {
            this.weightClass = weightclass;
        }
        public int GetWeight()
        {
            return this.weight;
        }
        public string GetWeightClass()
        {
            return this.weightClass;
        }

        public override void addChange()
        {
            base.addChange();
            Console.WriteLine("Weight:");
            SetWeight(int.Parse(Console.ReadLine()));
            Console.WriteLine("Weight Class:");
            SetWeightClass(Console.ReadLine());
        }

        public override void printMachine()
        {
            base.printMachine();
            Console.WriteLine($"    Weight:{GetWeight()}");
            Console.WriteLine($"    Weight Class:{GetWeightClass()}");
        }
    }
    
    
    
    
    
    
    
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("How Many Machines would you like to enter?");
            int maxMachines;
            while (!int.TryParse(Console.ReadLine(),out maxMachines))
                Console.WriteLine("Please Enter a Whole Number.");

            Machine[] machines = new Machine[maxMachines];
            
            Console.WriteLine("How Many Battlemechs do you want to enter?");
            int maxBattlemechs;
            while (!int.TryParse(Console.ReadLine(), out maxBattlemechs))
                Console.WriteLine("Please Enter a Whole Number.");

            Battlemech[] battlemechs = new Battlemech[maxBattlemechs];

            int choice, edit, type;
            int machineCounter = 0;
            int battlemechCounter = 0;

            choice = Menu();

            while (choice != 4)
            {
                Console.WriteLine("Enter 1 for Battlemech, Enter 2 for Machine");
                while (!int.TryParse(Console.ReadLine(), out type))
                    Console.WriteLine("Enter 1 for Battlemech,  Enter 2 for Machine");
                try
                {
                    switch (choice)
                    {
                        case 1:
                            if (type == 1)
                            {
                                if (battlemechCounter <= maxBattlemechs)
                                {
                                    battlemechs[battlemechCounter] = new Battlemech();
                                    battlemechs[battlemechCounter].addChange();
                                    battlemechCounter++;
                                }
                                else
                                    Console.WriteLine("Maximum Battlemechs Entered");
                            }
                            else
                            {
                                if (machineCounter <= maxMachines)
                                {
                                    machines[machineCounter] = new Machine();
                                    machines[machineCounter].addChange();
                                    machineCounter++;
                                }
                                else
                                    Console.WriteLine("Maximum Machines Entered.");
                            }
                            break;
                        case 2:
                            Console.WriteLine("Enter the entry you wish to edit.");
                            while (!int.TryParse(Console.ReadLine(), out edit))
                                Console.WriteLine("Enter the entry you wish to edit");
                            edit--;
                            if (type == 1)
                            {
                                while (edit > battlemechCounter - 1 || edit < 0)
                                {
                                    Console.WriteLine("Invalid entry. Try Again.");
                                    while (!int.TryParse(Console.ReadLine(), out edit))
                                        Console.WriteLine("Enter the entry you wish to edit");
                                    edit--;
                                }
                                battlemechs[edit].addChange();
                            }
                            else
                            {
                                while (edit > machineCounter - 1 || edit < 0)
                                {
                                    Console.WriteLine("Invalid entry. Try Again.");
                                    while (!int.TryParse(Console.ReadLine(), out edit))
                                        Console.WriteLine("Enter the entry you wish to edit");
                                    edit--;
                                }
                            }
                            break;
                        case 3:
                            if (type == 1)
                            {
                                for (int i = 0; i < battlemechCounter; i++)
                                    battlemechs[i].printMachine();
                            }
                            else
                            {
                                for (int i = 0; i < machineCounter; i++)
                                    machines[i].printMachine();
                            }
                            break;
                        default:
                            Console.WriteLine("Invalid Selection.Try again");
                            break;
                    }
                }
                catch (IndexOutOfRangeException e)
                {
                    Console.WriteLine(e.Message);
                }
                catch (FormatException e)
                {
                    Console.WriteLine(e.Message);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }
                choice = Menu();



            }


        }
        private static int Menu()
        {
            Console.WriteLine("Please Make a Selection");
            Console.WriteLine("1) Add \n2) Change  \n3) Print  \n4) Quit");
            int selection = 0;
            while (selection < 1 || selection > 4)
                while (!int.TryParse(Console.ReadLine(), out selection))
                    Console.WriteLine("\n1) Add  \n2) Change  \n3) Print  \n4) Quit");
            return selection;
        }
    }
}