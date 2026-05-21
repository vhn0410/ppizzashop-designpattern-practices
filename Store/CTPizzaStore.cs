namespace PizzaShops;

public class CTPizzaStore : PizzaStore
{
    public CTPizzaStore() : base()
    {
    }

    public CTPizzaStore(IPizzaRepository pizzaRepository) : base(pizzaRepository)
    {
    }

    protected override string StoreCode => "CT";
}
