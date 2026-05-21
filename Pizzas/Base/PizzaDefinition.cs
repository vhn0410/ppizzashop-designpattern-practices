namespace PizzaShops;

public class PizzaDefinition
{
    public string StoreCode { get; init; } = string.Empty;
    public string Type { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string Dough { get; init; } = string.Empty;
    public string Sauce { get; init; } = string.Empty;
    public List<string> Toppings { get; init; } = new();
}
