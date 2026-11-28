using KPZ_LB_2.PizzaClases;

namespace KPZ_LB_2.PizzeriaClases
{
    abstract class Pizzeria
    {
        /// <summary>Фабричний метод: кожна піцерія створює свою піцу.</summary>
        public abstract Pizza CreatePizza();

        /// <summary>Створює і готує піцу, повертаючи текст замовлення.</summary>
        public string PreparePizza()
        {
            Pizza pizza = CreatePizza();
            return pizza.Prepare() + Environment.NewLine + pizza.GetDescription();
        }
    }
}
