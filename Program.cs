using PizzaShops;

var pizzaRepository = new InMemoryPizzaRepository();
var pizzaStoreLocation = 1;
PizzaStore pizzaStore = pizzaStoreLocation switch
{
    1 => new AGPizzaStore(pizzaRepository),
    2 => new CTPizzaStore(pizzaRepository),
    3 => new HCMPizzaStore(pizzaRepository),
    _ => throw new Exception("We do not have a store in this location."),
};

pizzaStore.OrderPizza("greek");
