using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Play.ViewModels
{
	public partial class AppShellViewModel : ObservableObject
	{
		[ObservableProperty]
		string _userName;

		public AppShellViewModel()
		{
			//TODO: ADD AUTH USER HERE
			UserName = "Jane Smith";
			
		}

		[RelayCommand]
		async Task Logout()
		{
			//TODO: LOG OUT AUTH USER
			Preferences.Default.Remove("logged_in");
			await Shell.Current.GoToAsync("//LoginPage");
		}
	}
}
