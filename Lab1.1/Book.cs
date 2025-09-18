namespace Lab1._1
{
    public class Book : Publication
    {
        public string Author { get; set; }

        public Book(string title, double price, int copies, string author)
            : base(title, price, copies)
        {
            Author = author;
        }

        public void OrderCopies(int quantity)
        {
            Copies += quantity;
            System.Console.WriteLine($"Ordered {quantity} copies of book '{Title}' by {Author}. Total: {Copies}");
        }
        public override string ToString()
        {
            return base.ToString() + " by " + Author;
        }
    }
}
