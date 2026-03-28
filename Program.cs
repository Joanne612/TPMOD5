public class HelloGeneric
{
    public void SapaUser<T>(T x)
    {
        Console.WriteLine("Halo user " + x);
    }
}
﻿class DataGeneric<T>
{
    private T data;
    public DataGeneric(T data)
    {
        this.data = data;
    }
    public void PrintData<T>()
    {
        Console.WriteLine("Data yang tersimpan adalah: " + data);
    }
}
class Program
{
    static void Main(string[] args)
    {
        HelloGeneric halo = new HelloGeneric();
        halo.SapaUser<string>("Joanne");

        string Y = Console.ReadLine();
        DataGeneric<string> data = new DataGeneric<string>(Y);
        data.PrintData<string>();
    }
}