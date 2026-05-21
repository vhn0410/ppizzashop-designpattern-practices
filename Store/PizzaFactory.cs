using System;

namespace PizzaShops;

public static class PizzaFactory
{
    public static Pizza Create(PizzaDefinition definition)
    {
        if (definition is null)
        {
            throw new ArgumentNullException(nameof(definition));
        }

        return new Pizza(definition);
    }
}
