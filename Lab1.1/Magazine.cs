namespace Lab1._1
{
    public class Magazine : Publication
    {
        public int OrderQty { get; set; }
        public int CurrIssue { get; set; }

        public Magazine(string title, double price, int copies, int orderQty, int currIssue)
            : base(title, price, copies)
        {
            OrderQty = orderQty;
            CurrIssue = currIssue;
        }

        public void AdjustQty(int newQty)
        {
            OrderQty = newQty;
            System.Console.WriteLine($"Adjusted order quantity for magazine '{Title}' to {OrderQty}");
        }

        public void RecNewIssue()
        {
            CurrIssue++;
            System.Console.WriteLine($"Received new issue #{CurrIssue} of magazine '{Title}'");
        }
    }
}
