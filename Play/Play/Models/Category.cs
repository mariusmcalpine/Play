using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Play.Models
{
	public class Category
	{
		public int ID { get; set; }
		public string Title { get; set; } = string.Empty;

		public override string ToString() => $"{Title}";
	}
}
