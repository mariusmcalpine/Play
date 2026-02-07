using Play.Pages;
using Play.ViewModels;

namespace Play
{
    public partial class AppShell : Shell
    {
        public AppShell(AppShellViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;

			Routing.RegisterRoute(nameof(LoadingPage), typeof(LoadingPage));
			Routing.RegisterRoute(nameof(LoginPage), typeof(LoginPage));
			Routing.RegisterRoute(nameof(RegisterPage), typeof(RegisterPage));
			Routing.RegisterRoute(nameof(MainPage), typeof(MainPage));
			Routing.RegisterRoute(nameof(OnboardingPage), typeof(OnboardingPage));
			Routing.RegisterRoute(nameof(ChildListPage), typeof(ChildListPage));
			Routing.RegisterRoute(nameof(ChildDetailPage), typeof(ChildDetailPage));
			Routing.RegisterRoute(nameof(DashboardPage), typeof(DashboardPage));
			Routing.RegisterRoute(nameof(CategoryListPage), typeof(CategoryListPage));

			//TODO: STILL NEED TO CREATE THE FOLLOWING PAGES
			//CATEGORY
			//QUESTIONS
			//RESULTS...
		}
    }
}
