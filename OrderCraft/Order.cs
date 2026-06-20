namespace OrderCraft;

public class Order
{
    public string ItemName { get; set; }
    public string Sauce { get; set; }
    public bool ExtraCheese { get; set; }
    public int Quantity { get; set; }
    public string Notes { get; set; }

    private Order()
    {
    }

    public void PrintSummary()
    {
        // Format the cheese and sauce options nicely
        string cheeseText = ExtraCheese ? "Yes" : "No";
        string sauceText = string.IsNullOrWhiteSpace(Sauce) ? "None" : Sauce;
        string notesText = string.IsNullOrWhiteSpace(Notes) ? "None" : Notes;

        Console.WriteLine($"""
                           ===================================
                                      ORDER SUMMARY           
                           ===================================
                           Item:        {ItemName}
                           Quantity:    {Quantity}
                           Sauce:       {sauceText}
                           Extra Cheese: {cheeseText}
                           -----------------------------------
                           Notes: 
                           {notesText}
                           ===================================
                           """);
    }

    public class OrderBuilder
    {
        private string _itemName;

        private string _sauce;

        private bool _extraCheese;

        private int _quantity = 1;

        private string _notes;

        public OrderBuilder WithSauce(string sauce)
        {
            _sauce = sauce;
            return this;
        }

        public OrderBuilder WithExtraCheese()
        {
            _extraCheese = true;
            return this;
        }

        public OrderBuilder WithQuantity(int quantity)
        {
            _quantity = quantity;
            return this;
        }

        public OrderBuilder WithNotes(string notes)
        {
            _notes = notes;
            return this;
        }

        public OrderBuilder(string itemName)
        {
            _itemName = itemName;
        }

        public Order Build()
        {
            var order = new Order();

            order.ItemName = _itemName;
            order.ExtraCheese = _extraCheese;
            order.Notes = _notes;
            order.Quantity = _quantity;
            order.Sauce = _sauce;

            return order;
        }
    }
}