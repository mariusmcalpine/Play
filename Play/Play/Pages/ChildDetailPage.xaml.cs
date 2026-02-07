using Play.ViewModels;

namespace Play.Pages;

public partial class ChildDetailPage : ContentPage
{
	public ChildDetailPage(ChildDetailViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}
}