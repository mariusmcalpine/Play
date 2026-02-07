using Play.ViewModels;

namespace Play.Pages;

public partial class ChildListPage : ContentPage
{
	public ChildListPage(ChildListViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}
}