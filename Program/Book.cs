namespace Program
{
    public class Book : Publication
    {
        public string Author { get; set; }

        public Book(string title, string author, double price, int copies)
            : base(title, price, copies)
        {
            Author = author;
        }

        public void OrderCopies(int quantity)
        {
            Copies += quantity;
            Console.WriteLine($"Ordered {quantity} copies of '{Title}' by {Author}. Total copies: {Copies}");
        }
    }
}
