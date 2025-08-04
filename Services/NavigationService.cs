using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Navigation;
using TestTask_InlyIT_WPF.ViewModel;

namespace TestTask_InlyIT_WPF.Services
{
    public class NavigationService(IServiceProvider serviceProvider) : INavigationService
    {
        private readonly IServiceProvider _serviceProvider = serviceProvider;

        private ViewModelBase? _current;
        private readonly Stack<ViewModelBase> _history = new();

        public event Action<ViewModelBase> OnViewModelChanged;

        public void NavigateTo<TViewModel>() where TViewModel : ViewModelBase
        {
            var vm = _serviceProvider.GetRequiredService<TViewModel>();
            Navigate(vm);
        }

        public void NavigateTo<TViewModel>(object parameter) where TViewModel : ViewModelBase
        {
            if (ActivatorUtilities.CreateInstance(_serviceProvider, typeof(TViewModel), parameter) is not ViewModelBase vm) return;
            Navigate(vm);
        }

        private void Navigate(ViewModelBase viewModel)
        {
            if (_current is not null)
                _history.Push(_current);

            _current = viewModel;
            OnViewModelChanged?.Invoke(viewModel);
        }

        public void GoBack()
        {
            if (_history.Count > 0)
            {
                _current = _history.Pop();
                OnViewModelChanged?.Invoke(_current);
            }
        }
    }
}
