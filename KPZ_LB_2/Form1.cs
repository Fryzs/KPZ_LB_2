using KPZ_LB_2.PizzaClases;
using KPZ_LB_2.PizzeriaClases;

namespace KPZ_LB_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            UiTheme.Theme.Apply(this);
        }

        private void ShowPizza(Pizzeria pizzeria)
        {
            // Фабричний метод: конкретна піцерія вирішує, яку піцу створити.
            Pizza pizza = pizzeria.CreatePizza();
            textBox1.Lines = new[]
            {
                $"Назва: {pizza.Name}",
                $"Тісто: {pizza.Dough}",
                $"Соус: {pizza.Sauce}",
                $"Ціна: {pizza.Price} грн",
                "",
                $"Опис: {pizza.GetDescription()}",
                // Раніше цей текст писався в консоль, якої у WinForms не видно.
                $"Приготування: {pizza.Prepare()}",
            };
        }

        private void button1_Click(object sender, EventArgs e) => ShowPizza(new PizzeriaFirst());

        private void button2_Click(object sender, EventArgs e) => ShowPizza(new PizzeriaSecond());

        private void button3_Click(object sender, EventArgs e) => ShowPizza(new PizzeriaThird());
    }
}
