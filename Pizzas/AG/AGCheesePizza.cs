namespace PizzaShops;

public class AGCheesePizza : Pizza
{
    public AGCheesePizza()
    {
        Name = "AG The best  cheese pizza";
        Dough = "AG Very thin dough";
        Sauce = "AG Very spicy sauce";
        Toppings.Add("Black olives");
        Toppings.Add("Cheese");
    }
    public override void Box()
    {
        base.Box();
        System.Console.WriteLine(Dough);
    }
}
