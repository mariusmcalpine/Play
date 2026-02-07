using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Play.Models;

namespace Play.ViewModels
{
	public partial class DashboardViewModel : ObservableObject
	{
		[RelayCommand]
		private async Task Appearing()
		{
			//TODO: GET DATA FROM DB FOR SELECTED CHILD

			//TODO: BUILD UP THE CHART DATA HERE
		}
	}
}
