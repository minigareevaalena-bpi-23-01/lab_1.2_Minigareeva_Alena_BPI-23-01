using System;
using System.Collections.Generic;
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

namespace lab_1._2_Minigareeva_Alena_BPI_23_01
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private void CalculateButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                double inputValue = double.Parse(InputTextBox.Text);
                BaseFunction arcsin = new ArcosFunction();
                BaseFunction arccos = new ArcosFunction();
                double arcsinValue = arcsin.GetValue(inputValue);
                ArcsinResult.Text = arcsinValue.ToString();

                IDerivative arcsinDerivative = arcsin.CreateDerivative();
                double arcsinDerivativeValue = arcsinDerivative.GetDerivativeValue(inputValue);
                ArcsinDerivativeResult.Text = arcsinDerivativeValue.ToString();

                // Вычисление арккосинуса
                double arccosValue = arccos.GetValue(inputValue);
                ArccosResult.Text = arccosValue.ToString();

                IDerivative arccosDerivative = arccos.CreateDerivative();
                double arccosDerivativeValue = arccosDerivative.GetDerivativeValue(inputValue);
                ArccosDerivativeResult.Text = arccosDerivativeValue.ToString();
            }
            catch (FormatException)
            {
                MessageBox.Show("Введите корректное число.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, (MessageBoxImage)MessageBoxButton.OK);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Произошла ошибка: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }
        
    }
}
