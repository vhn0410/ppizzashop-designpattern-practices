namespace PizzaShops;

public class CTPizzaStore : PizzaStore
{
    protected override Pizza CreatePizza(string type)
    {
        Pizza pizza;
        switch(type)
        {
            case "cheese": 
                pizza = new CTCheesePizza();
                break;
            case "greek": 
                pizza = new CTGreekPizza();
                break;
            case "pepperoni": 
                pizza = new CTPepperoniPizza();
                break;
            default: 
                throw new Exception("We do not have " + type + " pizza.");
        }

        return pizza;
    }
}
