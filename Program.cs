class Program
{
    static void Main(string[] args)
    {
        List<int> numbers = new List<int> { 55, 200, 740, 76, 230, 482, 95};

        var results = from number in numbers
                     where number > 80
                     select number;

        foreach (var number in results)
        {
            Console.WriteLine(number);
        }
    }
}
