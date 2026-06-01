using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using WpfApp9.Models;

namespace WpfApp9.Views
{
    /// <summary>
    /// Логика взаимодействия для AddEditWindow.xaml
    /// </summary>
    public partial class AddEditWindow : Window
    {
        public Tovar tovar { get; set; }
        public ObservableCollection<Tovar> tovars { get; set; } = new ObservableCollection<Tovar>();
        public ObservableCollection<TovarName> tovarNames { get; set; } = new ObservableCollection<TovarName>();
        public ObservableCollection<Creator> creators { get; set; } = new ObservableCollection<Creator>();
        public ObservableCollection<Category> categories { get; set; } = new ObservableCollection<Category>();
        public ObservableCollection<Supply> suppliers { get; set; } = new ObservableCollection<Supply>();
        public ObservableCollection<Photo> photos { get; set; } = new ObservableCollection<Photo>();
        public ShoesContext db = new ShoesContext();
        public bool isEdit = false;
        public User currentUser;
        public AddEditWindow(Tovar? editTovar = null, User? user = null)
        {
            currentUser = user;
            tovars = new ObservableCollection<Tovar>(db.Tovars.Include(p=>p.IdCategoryNavigation)
                .Include(p => p.IdCreatorNavigation)
                .Include(p => p.IdPhotoNavigation)
                .Include(p => p.IdSupplierNavigation)
                .Include(p => p.IdTovarNameNavigation));
            tovarNames = new ObservableCollection<TovarName>(db.TovarNames);
            creators = new ObservableCollection<Creator>(db.Creators);
            categories = new ObservableCollection<Category>(db.Categories);
            suppliers = new ObservableCollection<Supply>(db.Supplies);
            photos = new ObservableCollection<Photo>(db.Photos);
            if (editTovar != null)
            {
                tovar = editTovar;
                isEdit = true;
            }
            else
            {
                tovar = new Tovar();
                isEdit = false;
            }
            DataContext = tovar;
            InitializeComponent();
            NamesCB.ItemsSource = tovarNames;
            CreatorsCB.ItemsSource = creators;
            CategoryCB.ItemsSource = categories;
            SuppliersCB.ItemsSource = suppliers;
            PhotoCB.ItemsSource = photos;
            if (isEdit == true)
            {
                NamesCB.SelectedItem = tovarNames.FirstOrDefault(n => n.Id == tovar.IdTovarName);
                CreatorsCB.SelectedItem = creators.FirstOrDefault(n => n.Id == tovar.IdCreator);
                CategoryCB.SelectedItem = categories.FirstOrDefault(n => n.Id == tovar.IdCategory);
                SuppliersCB.SelectedItem = suppliers.FirstOrDefault(n => n.Id == tovar.IdSupplier);
                PhotoCB.SelectedItem = photos.FirstOrDefault(n => n.Id == tovar.IdPhoto);
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            tovar.IdPhoto = (PhotoCB.SelectedItem as Photo)?.Id ?? 0;
            tovar.IdTovarName = (NamesCB.SelectedItem as TovarName)?.Id ?? 0;
            tovar.IdCategory = (CategoryCB.SelectedItem as Category)?.Id ?? 0;
            tovar.IdCreator = (CreatorsCB.SelectedItem as Creator)?.Id ?? 0;
            tovar.IdSupplier = (SuppliersCB.SelectedItem as Supply)?.Id ?? 0;
            if (isEdit == false)
            {
                //Добавление нового товара
                var _tovar = new Tovar
                {
                   Articul = tovar.Articul,
                   IdTovarName = tovar.IdTovarName,
                   EdIzm = "шт.",
                   Price = tovar.Price,
                   IdSupplier = tovar.IdSupplier,
                   IdCreator = tovar.IdCreator,
                   IdCategory = tovar.IdCategory,
                   Discount = tovar.Discount,
                   CountInWarehouse = tovar.CountInWarehouse,
                   Discription = tovar.Discription,
                   IdPhoto = tovar.IdPhoto,
                };
                db.Add(_tovar);
                db.SaveChanges();
                MessageBox.Show("Товар успешно добавлен", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
                TovarsWindow tw = new TovarsWindow(currentUser);
                tw.Show();
                this.Close();
            }
            else
            {
                //Редактирование существующего товара
                var existing = db.Tovars.Find(tovar.Id);
                if (existing != null)
                {
                    existing.Articul = tovar.Articul;
                    existing.IdTovarName = tovar.IdTovarName;
                    existing.EdIzm = "шт.";
                    existing.Price = tovar.Price;
                    existing.IdSupplier = tovar.IdSupplier;
                    existing.IdCreator = tovar.IdCreator;
                    existing.IdCategory = tovar.IdCategory;
                    existing.Discount = tovar.Discount;
                    existing.CountInWarehouse = tovar.CountInWarehouse;
                    existing.Discription = tovar.Discription;
                    existing.IdPhoto = tovar.IdPhoto;

                    db.SaveChanges();
                    MessageBox.Show("Товар успешно обновлен", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
                    TovarsWindow tw = new TovarsWindow(currentUser);
                    tw.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Товара нет в базе данных", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    TovarsWindow tw = new TovarsWindow(currentUser);
                    tw.Show();
                    this.Close();
                }
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            TovarsWindow tw = new TovarsWindow(currentUser);
            tw.Show();
            this.Close();
        }
    }
}
