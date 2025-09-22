using Grocery.App.ViewModels;

namespace Grocery.App.Views;

public partial class ProfileView : ContentPage
{
    public ProfileView(ProductViewModel viewModel)
    {
		InitializeComponent();
        BindingContext = viewModel;
    }
}