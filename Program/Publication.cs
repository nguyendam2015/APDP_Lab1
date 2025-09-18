namespace Program
{
    public class Publication
    {
        public string Title { get; set; }
        public double Price { get; set; }
        public int Copies { get; set; }

        public Publication(string title, double price, int copies)
        {
            Title = title;
            Price = price;
            Copies = copies;
        }

        public void SellCopy(int quantity)
        {
            if (quantity <= Copies)
            {
                Copies -= quantity;
                Console.WriteLine($"Sold {quantity} copies of '{Title}'. Remaining: {Copies}");
            }
            else
            {
                Console.WriteLine($"Not enough copies of '{Title}' to sell.");
            }
        }
        public override string ToString()
        {
            return $"Title: {Title}, Price: {Price:C}, Copies: {Copies}";
        }

    }
}
