namespace PizzaShops;

public class HCMPizzaStore : PizzaStore
{
    protected override Pizza CreatePizza(string type)
    {
        Pizza pizza;
        switch(type)
        {
            case "cheese": 
                pizza = new HCMCheesePizza();
                break;
            case "greek": 
                pizza = new HCMGreekPizza();
                break;
            case "pepperoni": 
                pizza = new HCMPepperoniPizza();
                break;
            default: 
                throw new Exception("We do not have " + type + " pizza.");
        }

        return pizza;
    }
}
