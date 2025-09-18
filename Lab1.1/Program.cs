using Lab1._1;

class Program
{
    static void Main(string[] args)
    {
        // Book example
        Book book = new Book("C# Programming", 29.99, 10, "John Doe");
        Console.WriteLine(book.ToString());
        // book.OrderCopies(5);
        // book.SellCopy(3);

        // Magazine example
        Magazine magazine = new Magazine("Tech Monthly", 5.99, 20, 50, 1);
        Console.WriteLine(magazine.ToString());
        // mag.AdjustQty(60);
        //  mag.RecNewIssue();
        //  mag.SellCopy(10);
    }
}
 