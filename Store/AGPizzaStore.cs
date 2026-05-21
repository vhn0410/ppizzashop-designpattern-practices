namespace PizzaShops;

public class AGPizzaStore : PizzaStore
{
    protected override Pizza CreatePizza(string type)
    {
        Pizza pizza;
        switch(type)
        {
            case "cheese": 
                pizza = new AGCheesePizza();
                break;
            case "greek": 
                pizza = new AGGreekPizza();
                break;
            case "pepperoni": 
                pizza = new AGPepperoniPizza();
                break;
            default: 
                throw new Exception("We do not have " + type + " pizza.");
        }

        return pizza;
    }
}
