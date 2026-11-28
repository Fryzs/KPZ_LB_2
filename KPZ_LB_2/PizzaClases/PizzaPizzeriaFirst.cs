namespace KPZ_LB_2.PizzaClases
{
    class PizzaPizzeriaFirst : Pizza
    {
        public PizzaPizzeriaFirst()
        {
            Name = "Маргарита";
            Dough = "Тонке тісто";
            Sauce = "Томатний";
            Price = 150.0;
        }

        public override string Prepare() => "Готується піца Маргарита з тонким тістом і томатним соусом.";
    }
}
