namespace KPZ_LB_2.PizzaClases
{
    class PizzaPizzeriaSecond : Pizza
    {
        public PizzaPizzeriaSecond()
        {
            Name = "Пепероні";
            Dough = "Товсте тісто";
            Sauce = "Гострий томатний";
            Price = 180.0;
        }

        public override string Prepare() => "Готується піца Пепероні з товстим тістом і гострим соусом.";
    }
}

