using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Play.Models
{
	public class Child
	{
		public int ID { get; set; }
		public string Name { get; set; }
		public string Surname { get; set; }
		public string Gender { get; set; }
		public DateTime DateOfBirth { get; set; }
		public bool IsPremature { get; set; }
		public string FullName => $"{Name} {Surname}";
	}
}
