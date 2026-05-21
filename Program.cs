using PizzaShops;

var pizzaStoreLocation = 1;
PizzaStore pizzaStore;
switch(pizzaStoreLocation)
{
    case 1: 
        pizzaStore = new AGPizzaStore();
        break;
    case 2:
        pizzaStore = new CTPizzaStore();
        break;
    case 3:
        pizzaStore = new HCMPizzaStore();
        break;
    default: 
        throw new Exception("We do not have a store in this location.");
};

pizzaStore.OrderPizza("greek");
