using _30Demo_MyLib;

namespace _32Demo_EmpClass
{
	[Obsolete]
    [Company(CompanyName ="Deloitte")]
    public class Emp
    {
		private string _Name;

		[Developer(DeveloperName ="Ajinkya")]
		public string Name
		{
			get { return _Name; }
			set { _Name = value; }
		}

	}
}
