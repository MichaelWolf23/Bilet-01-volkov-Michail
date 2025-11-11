// Задание 11

class Program
{
    public static int[] ArrAdd(int[] array)
    {
        return array.Where(n => n % 2 == 0).ToArray();
    }
    public static void Main(string[] args)
    {
        int[] a = ArrAdd(new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16 });
        foreach (int i in a)
        {
            Console.WriteLine(i);
        }
        Console.WriteLine();
    }
}