namespace PizzaShops;

public class HCMPizzaStore : PizzaStore
{
    public HCMPizzaStore() : base()
    {
    }

    public HCMPizzaStore(IPizzaRepository pizzaRepository) : base(pizzaRepository)
    {
    }

    protected override string StoreCode => "HCM";
}
