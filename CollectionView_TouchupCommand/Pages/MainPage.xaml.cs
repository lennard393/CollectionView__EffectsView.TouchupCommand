using CollectionView_TouchupCommand.Models;
using CollectionView_TouchupCommand.PageModels;

namespace CollectionView_TouchupCommand.Pages
{
    public partial class MainPage : ContentPage
    {
        public MainPage(MainPageModel model)
        {
            InitializeComponent();
            BindingContext = model;
        }
    }
}