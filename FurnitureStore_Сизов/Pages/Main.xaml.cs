using System.Collections.Generic;
using System.Windows.Controls;
using FurnitureStore_Сизов.Classes;

namespace FurnitureStore_Сизов.Pages
{
    /// <summary>
    /// Логика взаимодействия для Main.xaml
    /// </summary>
    public partial class Main : Page
    {
        public List<Item> items = new List<Item>();

        public Main()
        {
            InitializeComponent();

            items.Add(new Item("Шкаф1", 20014200, "1.png"));
            items.Add(new Item("Шкаф2", 201000, "2.png"));
            items.Add(new Item("Шкаф3", 22000, "3.png"));
            items.Add(new Item("Шкаф4", 28000, "4.png"));
            items.Add(new Item("Шкаф5", 25000, "5.png"));


            LoadItems();
        }

        public void LoadItems()
        {
            parent.Children.Clear();

            foreach (Item item in items)
            {
                parent.Children.Add(new Elements.Item(item));
            }
        }
    }
}
