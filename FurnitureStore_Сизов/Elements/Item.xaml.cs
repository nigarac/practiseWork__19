using System;
using System.IO;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace FurnitureStore_Сизов.Elements
{
    /// <summary>
    /// Логика взаимодействия для Item.xaml
    /// </summary>
    public partial class Item : UserControl
    {
        public Item(Classes.Item item)
        {
            InitializeComponent();

            if (item != null)
            {
                if (File.Exists(Directory.GetCurrentDirectory() + "/Images/" + item.src))
                    image.Source = new BitmapImage(new Uri(Directory.GetCurrentDirectory()
                        + "/Images/" + item.src));
                else
                    image.Source = new BitmapImage(new Uri(System.IO.Directory.GetCurrentDirectory()
                        + "/Images/1.png"));

                price.Content = item.price;
                name.Content = item.name;
            }
        }
    }
}
