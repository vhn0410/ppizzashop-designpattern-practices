using System;
using System.Collections.Generic;
using System.Linq;

namespace PizzaShops;

public class InMemoryPizzaRepository : IPizzaRepository
{
    private readonly List<PizzaDefinition> _definitions = new()
    {
        new PizzaDefinition
        {
            StoreCode = "AG",
            Type = "cheese",
            Name = "AG The best cheese pizza",
            Dough = "AG Very thin dough",
            Sauce = "AG Very spicy sauce",
            Toppings = new List<string> { "Black olives", "Cheese" }
        },
        new PizzaDefinition
        {
            StoreCode = "AG",
            Type = "greek",
            Name = "AG Greek pizza",
            Dough = "AG Extra thin dough",
            Sauce = "AG Pesto sauce",
            Toppings = new List<string> { "Feta cheese", "Spinach", "Olives" }
        },
        new PizzaDefinition
        {
            StoreCode = "AG",
            Type = "pepperoni",
            Name = "AG Pepperoni pizza",
            Dough = "AG Thin dough",
            Sauce = "AG Mild sauce",
            Toppings = new List<string> { "Pepperoni", "Cheese" }
        },
        new PizzaDefinition
        {
            StoreCode = "CT",
            Type = "cheese",
            Name = "CT Cheese pizza",
            Dough = "CT Classic dough",
            Sauce = "CT Tomato sauce",
            Toppings = new List<string> { "Cheese", "Oregano" }
        },
        new PizzaDefinition
        {
            StoreCode = "CT",
            Type = "greek",
            Name = "CT Greek pizza",
            Dough = "CT Classic dough",
            Sauce = "CT Olive oil sauce",
            Toppings = new List<string> { "Feta cheese", "Tomatoes", "Olives" }
        },
        new PizzaDefinition
        {
            StoreCode = "CT",
            Type = "pepperoni",
            Name = "CT Pepperoni pizza",
            Dough = "CT Classic dough",
            Sauce = "CT Tomato sauce",
            Toppings = new List<string> { "Pepperoni", "Cheese" }
        },
        new PizzaDefinition
        {
            StoreCode = "HCM",
            Type = "cheese",
            Name = "HCM Cheese pizza",
            Dough = "HCM Soft dough",
            Sauce = "HCM Sweet sauce",
            Toppings = new List<string> { "Cheese", "Onions" }
        },
        new PizzaDefinition
        {
            StoreCode = "HCM",
            Type = "greek",
            Name = "HCM Greek pizza",
            Dough = "HCM Soft dough",
            Sauce = "HCM Herb sauce",
            Toppings = new List<string> { "Feta cheese", "Tomatoes", "Olives" }
        },
        new PizzaDefinition
        {
            StoreCode = "HCM",
            Type = "pepperoni",
            Name = "HCM Pepperoni pizza",
            Dough = "HCM Soft dough",
            Sauce = "HCM Spicy sauce",
            Toppings = new List<string> { "Pepperoni", "Cheese" }
        },
    };

    public PizzaDefinition? GetPizzaDefinition(string storeCode, string type)
    {
        return _definitions.FirstOrDefault(
            definition => definition.StoreCode.Equals(storeCode, StringComparison.OrdinalIgnoreCase)
                          && definition.Type.Equals(type, StringComparison.OrdinalIgnoreCase));
    }
}
