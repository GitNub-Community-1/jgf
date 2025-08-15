System.Console.Write("Введите название книги: ");
string a = Console.ReadLine();
System.Console.Write("Введите автора книги: ");
string b = Console.ReadLine();
System.Console.Write("Введите год выпуска книги: ");
int c = Convert.ToInt32(Console.ReadLine());
Book book = new Book(a, b, c);

book.GetInfo();
System.Console.WriteLine($"Книга опубликовано после 2010? - {book.IsPublishedRecently()}");