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

            items.Add(new Item("Шкаф", 20000, "kbgygjl8c0u9jov_53541192.jpg"));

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
