using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestTask_InlyIT_WPF.Services;

namespace TestTask_InlyIT_WPF.ViewModel
{
    public class MovieFavoriteListViewModel : MovieListViewModelBase
    {
        public override bool IsSpecialElementsVisible => false;

        public MovieFavoriteListViewModel(MovieManager movieManager, FilterManager filterManager)
        : base(movieManager, filterManager)
        {
            _pageTitle = "Избранное";
            _currentFilter.IsFavorite = true;
        }
    }
}
