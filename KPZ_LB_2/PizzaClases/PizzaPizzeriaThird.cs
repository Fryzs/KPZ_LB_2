namespace KPZ_LB_2.PizzaClases
{
    class PizzaPizzeriaThird : Pizza
    {
        public PizzaPizzeriaThird()
        {
            Name = "Гавайська";
            Dough = "Пухке тісто";
            Sauce = "Солодкий соус";
            Price = 200.0;
        }

        public override string Prepare() => "Готується піца Гавайська з ананасами і шинкою.";
    }

}
