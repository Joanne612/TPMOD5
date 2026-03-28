class DataGeneric<T>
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
    public static void Main(string[] args)
    {
        string Y = Console.ReadLine();
        DataGeneric<string> data = new DataGeneric<string>(Y);
        data.PrintData<string>();
    }
}