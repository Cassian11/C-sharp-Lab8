using System.Windows;

namespace WpfApplication {
        public partial class MainWindow : Window {
                public MainWindow(PiesViewModel vm) {
                        InitializeComponent();
                        this.DataContext = vm;
                }
        }
}
