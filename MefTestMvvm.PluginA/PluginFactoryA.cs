using MefTestMvvm.Core;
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
    public class PluginFactoryA : IPluginFactory
    {
        public string PluginName => nameof(PluginFactoryA);

        public FrameworkElement CreatePluginView(IMainAppService service)
        {
            var vm = new PluginViewModelA(service);
            var v = new PluginViewA();
            v.DataContext = vm;
            return v;
        }
    }
}
