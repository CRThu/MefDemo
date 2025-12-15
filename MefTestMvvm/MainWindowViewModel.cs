using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MefTestMvvm.Core;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition.Hosting;
using System.ComponentModel.Composition;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace MefTestMvvm
{
    public partial class MainWindowViewModel : ObservableObject
    {
        [ImportMany(typeof(IPluginFactory))]
        private IEnumerable<IPluginFactory> _factories;

        [ObservableProperty]
        private ObservableCollection<FrameworkElement> pluginViews = new();

        private readonly IMainAppService _mainAppService;

        public MainWindowViewModel()
        {
            _mainAppService = new MainAppServiceImpl();
        }

        [RelayCommand]
        private void LoadPlugins()
        {
            try
            {
                var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Plugins");
                if (!Directory.Exists(path))
                    Directory.CreateDirectory(path);

                var catalog = new DirectoryCatalog(path);
                var container = new CompositionContainer(catalog);
                container.ComposeParts(this);

                PluginViews.Clear();
                foreach (var factory in _factories)
                {
                    var view = factory.CreatePluginView(_mainAppService);
                    PluginViews.Add(view);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }
    }
}
