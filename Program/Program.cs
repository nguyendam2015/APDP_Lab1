namespace Program
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var book = new Book("C# in Depth", "Jon Skeet", 45.99, 10);
            Console.WriteLine(book.ToString());

            // book.OrderCopies(5);
            //  book.SellCopy(3);

            var magazine = new Magazine("Tech Monthly", 5.99, 20, 50, 1);

            Console.WriteLine(magazine.ToString()); 

            // magazine.AdjustQty(60);
            //  magazine.RecNewIssue();
            //magazine.SellCopy(10);
        }
    }
}
