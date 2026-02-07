using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Play.ViewModels
{
	public partial class RegisterViewModel : ObservableObject
	{
		[ObservableProperty]
		string _email;

		[ObservableProperty]
		string _password;


		[RelayCommand]
		async Task Register()
		{
			await Shell.Current.GoToAsync("..");
		}
	}
}
