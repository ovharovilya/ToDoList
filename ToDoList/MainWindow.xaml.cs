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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ToDoList
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private ObservableCollection<TaskItem> tasks;
        public MainWindow()
        {
            InitializeComponent();

            tasks = new ObservableCollection<TaskItem>
            {
                new TaskItem("Изучить WPF"),
                new TaskItem("Сделать ДЗ"),
                new TaskItem("Купить продукты")
            };

            TaskList.ItemsSource = tasks;


        }
    }
}
