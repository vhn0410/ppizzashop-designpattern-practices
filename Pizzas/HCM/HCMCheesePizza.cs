namespace PizzaShops;

public class HCMCheesePizza : Pizza
{
    public HCMCheesePizza()
    {
        Name = "HCM The best cheese pizza";
        Dough = "HCM Very thin dough";
        Sauce = "HCM Very spicy sauce";
        Toppings.Add("Black olives");
        Toppings.Add("Cheese");
    }
    public override void Box()
    {
        base.Box();
        System.Console.WriteLine(Dough);
    }
}
