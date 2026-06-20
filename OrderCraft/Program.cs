using OrderCraft;

var everythingOrder = new Order.OrderBuilder("Pizza")
    .WithExtraCheese()
    .WithQuantity(10)
    .WithSauce("Ketchup")
    .WithNotes("No Mushroom please")
    .Build();

var minimalOrder = new Order.OrderBuilder("Tacos")
    .Build();

Console.WriteLine("Everything Order : ");
everythingOrder.PrintSummary();

Console.WriteLine();
Console.WriteLine();
Console.WriteLine();

Console.WriteLine("Minimal Order : ");
minimalOrder.PrintSummary();