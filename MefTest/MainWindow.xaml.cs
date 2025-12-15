using MefTest.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition.Hosting;
using System.IO;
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

namespace MefTest
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var dir = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
            var catalog = new DirectoryCatalog(dir.FullName, "*.dll");
            using (CompositionContainer container = new CompositionContainer(catalog))
            {
                IEnumerable<IMessage> messages = container.GetExportedValues<IMessage>();
                if (messages != null)
                {
                    listview.Items.Clear();
                    foreach (var message in messages)
                    {
                        listview.Items.Add(message.GetMsg());
                    }
                }
            }
        }
    }
}
