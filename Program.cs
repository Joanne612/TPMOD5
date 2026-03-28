public class HelloGeneric
{
    public void SapaUser<T>(T x)
    {
        Console.WriteLine("Halo user " + x); 
    }
}
class Program
{
    static void Main(string[] args)
    {
        HelloGeneric halo = new HelloGeneric();
        halo.SapaUser<string>("Joanne");
    }
}