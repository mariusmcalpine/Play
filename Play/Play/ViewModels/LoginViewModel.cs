using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Play.Pages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Play.ViewModels
{
	public partial class LoginViewModel : ObservableObject
	{
		[ObservableProperty] 
		string _email;

		[ObservableProperty] 
		string _password;


		[RelayCommand]
		async Task Login()
		{
			//TODO: LOG IN AUTH USER
			Preferences.Default.Set("logged_in", true);
			await Shell.Current.GoToAsync("//OnboardingPage");
		}


		[RelayCommand]
		async Task GoToRegister()
		{
			await Shell.Current.GoToAsync(nameof(RegisterPage));
		}
	}
}
