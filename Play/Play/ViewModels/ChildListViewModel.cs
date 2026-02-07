using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Play.Models;
using Play.Pages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Play.ViewModels
{
	public partial class ChildListViewModel : ObservableObject
	{
		[ObservableProperty]
		private List<Child> _children = [];

		public ChildListViewModel()
		{

		}

		[RelayCommand]
		private async Task Appearing()
		{			
			//TODO: GET CHILDREN FROM DB
			Children = new List<Child> 
			{ 
				new Child { ID = 1, Name = "Johnny", Surname = "Smith", Gender = "Male", IsPremature = false, DateOfBirth = DateTime.Now.AddMonths(-6) },
				new Child { ID = 1, Name = "Sarah", Surname = "Smith", Gender = "Female", IsPremature = false, DateOfBirth = DateTime.Now.AddMonths(-24) }
			};
		}

		[RelayCommand]
		Task NavigateToChild(Child child)
			=> Shell.Current.GoToAsync($"{nameof(ChildDetailPage)}?id={child.ID}");

		[RelayCommand]
		async Task AddChild()
		{
			await Shell.Current.GoToAsync(nameof(ChildDetailPage));
		}
	}
}
