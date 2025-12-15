using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MefTestMvvm.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MefTestMvvm.PluginA
{
    public partial class PluginViewModelB : ObservableObject
    {
        private readonly IMainAppService _service;

        [ObservableProperty]
        private string text = nameof(PluginViewModelB);

        public PluginViewModelB(IMainAppService service)
        {
            _service = service;
        }

        [RelayCommand]
        private void Run()
        {
            _service.Send($"Msg from {nameof(PluginViewModelB)}");
        }
    }
}
