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
	public partial class OnboardingViewModel : ObservableObject
	{
		[ObservableProperty]
		private string _title;

		[ObservableProperty]
		private string _description;


		public OnboardingViewModel()
		{
			Title = "Play and Prosper";
			Description = "Tracking development helps us understand how play supports your child’s learning, emotional growth, and overall wellbeing—so we can celebrate progress and gently guide them toward thriving at every stage.";
		}


		[RelayCommand]
		async Task Continue()
		{
			//TODO: GO TO NEXT ONBOARDING SCREEN, IF THERE ARE MULTIPLES
			await Shell.Current.GoToAsync($"//{nameof(DashboardPage)}");
		}


		[RelayCommand]
		async Task Skip() => await Shell.Current.GoToAsync($"//{nameof(DashboardPage)}");
	}
}
