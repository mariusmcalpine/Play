using Play.ViewModels;
using System.Threading.Tasks;

namespace Play.Pages;

public partial class LoadingPage : ContentPage
{
	public LoadingPage(LoadingViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}
}