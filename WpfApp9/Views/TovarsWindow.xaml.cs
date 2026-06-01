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
    /// Логика взаимодействия для TovarsWindow.xaml
    /// </summary>
    public partial class TovarsWindow : Window
    {
        public User currentUser;
        public ObservableCollection<Tovar> tovars;
        public Tovar tovar { get; set; }
        ShoesContext db = new ShoesContext();
        public TovarsWindow(User? user = null)
        {
            
            InitializeComponent();
            currentUser = user;
            VisibilityHidden();
            LoadData();
            if (user == null)
            {
                UserFio.Text = "Гость";
            }
            else
            {
                UserFio.Text = currentUser.Fio;
            }
            Sort.Items.Add("Без сортировки");
            Sort.Items.Add("По возрастанию");
            Sort.Items.Add("По убыванию");           
            Sort.SelectedItem = "Без сортировки";
            
        }

        public void LoadData()
        {
            tovars = new ObservableCollection<Tovar>(db.Tovars.Include(p=>p.IdCategoryNavigation)
                .Include(p=>p.IdCreatorNavigation)
                .Include(p=>p.IdPhotoNavigation)
                .Include(p=>p.IdSupplierNavigation)
                .Include(p=>p.IdTovarNameNavigation)
                .ToList());
            var suppliers = db.Supplies.Select(p=>p.Name).ToList();
            suppliers.Insert(0, "Все поставщики");
            Filtr.ItemsSource = suppliers;
            Filtr.SelectedIndex = 0;
            UpdateData();
        }

        public void UpdateData()
        {
            if (tovars == null)
            {
                MessageBox.Show("Товаров нет в базе данных", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            var currentTovar = tovars.AsEnumerable();
            if (currentUser != null)
            {
                if (Sort.SelectedIndex > 0)
                {
                    if (Sort.SelectedIndex == 1)
                    {
                        currentTovar = currentTovar.OrderBy(p => p.CountInWarehouse);
                    }
                    else if (Sort.SelectedIndex == 2)
                    {
                        currentTovar = currentTovar.OrderByDescending(p => p.CountInWarehouse);
                    }
                }

                if (Filtr.SelectedItem != null)
                {
                    string selected = Filtr.SelectedItem.ToString();
                    if (selected != "Все поставщики")
                    {
                        currentTovar = currentTovar.Where(p => p.IdSupplierNavigation != null && p.IdSupplierNavigation.Name == selected);
                    }
                }
            }
            ListTovar.ItemsSource = currentTovar.ToList();
        }

        private void Sort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateData();
        }
        
        public void VisibilityHidden()
        {
            if (currentUser == null || currentUser.IdRole == 2 || currentUser.IdRole == 3)
            {
                Sort.Visibility = Visibility.Collapsed;
                Filtr.Visibility = Visibility.Collapsed;
                AddButton.Visibility = Visibility.Collapsed;
                DeleteButton.Visibility = Visibility.Collapsed;
            }
            else if (currentUser.IdRole == 1)
            {
                Sort.Visibility = Visibility.Visible;
                Filtr.Visibility = Visibility.Visible;
                AddButton.Visibility = Visibility.Visible;
                DeleteButton.Visibility = Visibility.Visible;
            }
        }

        private void Filtr_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateData();
        }

        private void ListTovar_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            AddEditWindow aew = new AddEditWindow(tovar, currentUser);
            aew.Show();
            this.Close();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            AddEditWindow aew = new AddEditWindow(null, currentUser);
            aew.Show();
            this.Close();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {

        }
    }
}
