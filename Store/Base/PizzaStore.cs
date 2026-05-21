namespace PizzaShops;

public abstract class PizzaStore
{
    private readonly IPizzaRepository _pizzaRepository;

    protected PizzaStore() : this(new InMemoryPizzaRepository())
    {
    }

    protected PizzaStore(IPizzaRepository pizzaRepository)
    {
        _pizzaRepository = pizzaRepository ?? throw new ArgumentNullException(nameof(pizzaRepository));
    }

    public void OrderPizza(string type)
    {
        var pizza = CreatePizza(type);
        pizza.Prepare();
        pizza.Bake();
        pizza.Cut();
        pizza.Box();
    }

    private Pizza CreatePizza(string type)
    {
        var definition = _pizzaRepository.GetPizzaDefinition(StoreCode, type);
        if (definition is null)
        {
            throw new Exception($"We do not have {type} pizza in {StoreCode} store.");
        }

        return PizzaFactory.Create(definition);
    }

    protected abstract string StoreCode { get; }
}
