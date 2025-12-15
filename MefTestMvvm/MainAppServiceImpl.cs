using MefTestMvvm.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace MefTestMvvm
{
    public class MainAppServiceImpl : IMainAppService
    {
        public void Send(string msg)
        {
            MessageBox.Show(msg);
        }
    }
}
