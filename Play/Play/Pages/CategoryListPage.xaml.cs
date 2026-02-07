using Play.ViewModels;

namespace Play.Pages;

public partial class CategoryListPage : ContentPage
{
	public CategoryListPage(CategoryListViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}
}