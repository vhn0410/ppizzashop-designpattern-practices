namespace PizzaShops;

public abstract class Pizza
{
    protected string Name;
    protected string Dough;
    protected string Sauce;
    protected List<string> Toppings = new ();

    public void Prepare()
    {
        System.Console.WriteLine("Preparing " + Name);
        System.Console.WriteLine("Tossing..." + Dough);
        System.Console.WriteLine("Adding..." + Sauce);
        System.Console.WriteLine("Adding toppings:");
        Toppings?.ForEach((topping) => System.Console.WriteLine("\t"+topping));
    }
    public void Bake()
    {
        System.Console.WriteLine("Baking "+Name+" in 30 mins");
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
