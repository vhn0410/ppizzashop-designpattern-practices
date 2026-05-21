namespace PizzaShops;

public class AGPizzaStore : PizzaStore
{
    public AGPizzaStore() : base()
    {
    }

    public AGPizzaStore(IPizzaRepository pizzaRepository) : base(pizzaRepository)
    {
    }

    protected override string StoreCode => "AG";
}
