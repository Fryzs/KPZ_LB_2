namespace KPZ_LB_2.PizzaClases
{
    abstract class Pizza
    {
        public string Name { get; set; } = "";
        public string Dough { get; set; } = "";
        public string Sauce { get; set; } = "";
        public double Price { get; set; }

        /// <summary>Опис процесу приготування конкретної піци.</summary>
        public abstract string Prepare();

        /// <summary>Короткий опис (був однаковим у всіх піц, тож винесений у базовий клас).</summary>
        public virtual string GetDescription() => $"{Name}: {Dough}, {Sauce}, ціна {Price} грн";
    }
}
