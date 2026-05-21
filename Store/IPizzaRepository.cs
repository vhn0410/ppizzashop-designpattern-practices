namespace PizzaShops;

public interface IPizzaRepository
{
    PizzaDefinition? GetPizzaDefinition(string storeCode, string type);
}
