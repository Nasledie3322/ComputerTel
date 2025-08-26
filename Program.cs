
SmartPhone smartPhone = new SmartPhone();
Laptop laptop = new Laptop();
Computer computer = new Computer();
List<Computer> comp = new List<Computer>();
System.Console.WriteLine("Count gb ozu is Nout:");
int Ram = Convert.ToInt32(Console.ReadLine());
System.Console.WriteLine("Count gb pamyat is Nout:");
int Storage = Convert.ToInt32(Console.ReadLine());
laptop.AddRam(Ram);
laptop.AddStorage(Storage);
System.Console.WriteLine("Count gb ozu is Tel:");
int Ram_ = Convert.ToInt32(Console.ReadLine());
System.Console.WriteLine("Count gb pamyat is Tel:");
int Storage_ = Convert.ToInt32(Console.ReadLine());
smartPhone.AddRam(Ram_);
smartPhone.AddStorage(Storage_);
System.Console.WriteLine("Count Selfies is Tel:");
int a = Convert.ToInt32(Console.ReadLine());
smartPhone.TakeSelfies();
System.Console.WriteLine("Kg of Nout:");
int b = Convert.ToInt32(Console.ReadLine());
laptop.AddWeight(b);
smartPhone.Keyboard = "Electric";
laptop.Keyboard = "Mehanical";
comp.Add(smartPhone);
comp.Add(laptop);
foreach (var item in comp)
{
    System.Console.WriteLine($"Ram: {item.Ram} \n Storage: {item.Storage} \n Keyboards: {item.Keyboard}");
    if (item is SmartPhone)
    {
        smartPhone.TakeSelfies();
    }
    else if(item is Laptop)
    {
        laptop.WeightCheck();
    }
}