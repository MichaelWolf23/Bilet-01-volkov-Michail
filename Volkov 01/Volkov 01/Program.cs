// Задание 11
public class Book
{
    public string Title { get; set; }
    public int PageCount { get; set; }

    public Book(string title, int pageCount)
    {
        this.Title = title;
        this.PageCount = pageCount;
    }

    public void BookInfo()
    {
        Console.WriteLine($"Название: {Title}\n Кол-во страниц: {PageCount}\n");
    }

}
class Program
{
    public static int[] ArrAdd(int[] array)
    {
        return array.Where(n => n % 2 == 0).ToArray();
    }

    public static void Main(string[] args)
    {
        Book book1 = new Book("Пушкин", 254);
        Book book2 = new Book("Лермонтов", 436);
        Book book3 = new Book("Чуковский", 373);

        book1.BookInfo();
        book2.BookInfo();
        book3.BookInfo();
    }
}