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
	public partial class LoadingViewModel : ObservableObject
	{
		[RelayCommand]
		private async Task Appearing()
		{
			await Task.Delay(3000);
			if (Preferences.Default.ContainsKey("logged_in"))
			{
				await Shell.Current.GoToAsync($"//MainTabs/{nameof(DashboardPage)}");
			}
			else
			{
				await Shell.Current.GoToAsync($"//{nameof(LoginPage)}");
			}
		}
	}
}
