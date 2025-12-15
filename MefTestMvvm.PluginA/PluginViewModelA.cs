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
    public partial class PluginViewModelA : ObservableObject
    {
        private readonly IMainAppService _service;

        [ObservableProperty]
        private string text = nameof(PluginViewModelA);

        public PluginViewModelA(IMainAppService service)
        {
            _service = service;
        }

        [RelayCommand]
        private void Run()
        {
            _service.Send($"Msg from {nameof(PluginViewModelA)}");
        }
    }
}
