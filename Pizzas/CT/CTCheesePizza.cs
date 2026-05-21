namespace PizzaShops;

public class CTCheesePizza : Pizza
{
    public CTCheesePizza()
    {
        Name = "CT The best cheese pizza";
        Dough = "CT Very thin dough";
        Sauce = "CT Very spicy sauce";
        Toppings.Add("Black olives");
        Toppings.Add("Cheese");
    }
    public override void Box()
    {
        base.Box();
        System.Console.WriteLine(Dough);
    }
}
