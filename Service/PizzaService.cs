using System.Collections.Generic;

using App325.Models;
namespace App325.Service
{
    public class PizzaService
    {
        public List<Pizza> GetPizzas()
        {
            return new List<Pizza>
            {
                new Pizza { Name = "Margherita", Price = 2000 },
                new Pizza { Name = "Pepperoni", Price = 2500 },
                new Pizza { Name = "Veggie", Price = 2200 }
            };
        }
    }
}