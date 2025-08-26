
public class Laptop : Computer
{
    public int Weight;
    public void AddWeight(int a)
    {
        Weight = a;
    }
    public int Maxweight = 6;
    public void WeightCheck()
    {
        if (Weight <= Maxweight)
        {
            System.Console.WriteLine("This is Laptop");
        }
        else
        {
        System.Console.WriteLine("This is not Laptop");
    }
}
}