
public class SmartPhone : Computer
{
    public int NumberSelfies;
    public void TakeSelfies()
    {
        NumberSelfies++;
        System.Console.WriteLine("Selfied: " + NumberSelfies);
    }
    
}