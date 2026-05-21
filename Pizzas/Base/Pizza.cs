namespace PizzaShops;

public class Pizza
{
    public string Name { get; protected set; } = string.Empty;
    public string Dough { get; protected set; } = string.Empty;
    public string Sauce { get; protected set; } = string.Empty;
    public List<string> Toppings { get; protected set; } = new();

    public Pizza()
    {
    }

    public Pizza(PizzaDefinition definition)
    {
        Name = definition.Name;
        Dough = definition.Dough;
        Sauce = definition.Sauce;
        Toppings = definition.Toppings.ToList();
    }

    public void Prepare()
    {
        System.Console.WriteLine("Preparing " + Name);
        System.Console.WriteLine("Tossing..." + Dough);
        System.Console.WriteLine("Adding..." + Sauce);
        System.Console.WriteLine("Adding toppings:");
        Toppings?.ForEach((topping) => System.Console.WriteLine("\t" + topping));
    }
    public void Bake()
    {
        System.Console.WriteLine("Baking " + Name + " in 30 mins");
    }
    public void Cut()
    {
        System.Console.WriteLine("Cutting " + Name);
    }
    public virtual void Box()
    {
        System.Console.WriteLine("Boxing " + Name);
    }
}
