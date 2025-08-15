public class Book
{
    private string title;
    private string author;
    private int year;

    public Book(string title, string author, int year)
    {
        this.title = title;
        this.author = author;
        this.year = year;
    }
    public void GetInfo()
    {
        System.Console.WriteLine($"Имя Книги: {title}.");
        System.Console.WriteLine($"Автор: {author}.");
        System.Console.WriteLine($"Год Выпуска: {year}.");
    }
    public bool IsPublishedRecently()
    {
        if (year > 2010)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}