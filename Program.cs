
class Program
{
    static void Main()
    {
        int a = 5;
        Console.WriteLine(a.IsOdd());
        Console.WriteLine(a.IsEven());

        string s1 = "abc123";
        Console.WriteLine(s1.HasDigit());

        string password = "Abc12345";
        Console.WriteLine(password.CheckPassword());

        string name = "aZer";
        Console.WriteLine(name.Capitalize());
    }
}
