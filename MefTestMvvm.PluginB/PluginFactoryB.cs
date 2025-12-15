using MefTestMvvm.Core;
using MefTestMvvm.PluginB;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace MefTestMvvm.PluginA
{
    [Export(typeof(IPluginFactory))]
    public class PluginFactoryB : IPluginFactory
    {
        public string PluginName => nameof(PluginFactoryB);

        public FrameworkElement CreatePluginView(IMainAppService service)
        {
            var vm = new PluginViewModelB(service);
            var v = new PluginViewB();
            v.DataContext = vm;
            return v;
        }
    }
}
