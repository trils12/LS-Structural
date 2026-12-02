using System.Runtime.CompilerServices;
using HtStructural.Addin.Models;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class BeamRebarTypeCheckItem : ObservableObject
{
	[CompilerGenerated]
	private BeamRebarType WlIHJQhZoOK;

	[CompilerGenerated]
	private string rUxHJ6EqHeS;

	private bool Rj4HJrOIMd9;

	internal static object pZ25l2wj9l6q9hKLANe4;

	public BeamRebarType Type
	{
		[CompilerGenerated]
		get
		{
			return WlIHJQhZoOK;
		}
		[CompilerGenerated]
		set
		{
			WlIHJQhZoOK = value;
		}
	}

	public string DisplayName
	{
		[CompilerGenerated]
		get
		{
			return rUxHJ6EqHeS;
		}
		[CompilerGenerated]
		set
		{
			rUxHJ6EqHeS = value;
		}
	}

	public bool IsChecked
	{
		get
		{
			return Rj4HJrOIMd9;
		}
		set
		{
			Rj4HJrOIMd9 = value;
			OnPropertyChanged("IsChecked");
		}
	}

	internal static bool wpMLY6wjxZtgyUxbYo07()
	{
		return pZ25l2wj9l6q9hKLANe4 == null;
	}
}
