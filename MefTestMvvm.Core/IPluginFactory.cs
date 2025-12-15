using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace MefTestMvvm.Core
{
    public interface IMainAppService
    {
        void Send(string msg);
    }

    public interface IPluginFactory
    {
        public string PluginName { get; }

        FrameworkElement CreatePluginView(IMainAppService service);
    }
}
