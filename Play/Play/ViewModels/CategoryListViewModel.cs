using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Play.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Play.ViewModels
{
	public partial class CategoryListViewModel : ObservableObject
	{
		[ObservableProperty]
		private List<Category> _categories = [];

		public CategoryListViewModel()
		{
		}

		[RelayCommand]
		private async Task Appearing()
		{
			//TODO: GET DATA FROM DB
			Categories = new List<Category>()
			{ 
				new Category() { ID = 1, Title = "Body movement"},
				new Category() { ID = 2, Title = "Hand movement"},
				new Category() { ID = 3, Title = "Thinking and learning"},
				new Category() { ID = 4, Title = "Language"},
				new Category() { ID = 5, Title = "Feelings and relationships"}
			};
		}

		/*
		[RelayCommand]
		Task NavigateToCategory(Category category)
		   => Shell.Current.GoToAsync($"category?id={category.ID}");*/
	}
}
