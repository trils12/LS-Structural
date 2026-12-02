using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Foundation.CoreFoundation;

public class FoundationSelectableItem : ObservableObject
{
	private bool Oy9HOrxtjt8;

	[CompilerGenerated]
	private string YPvHOXhJ7rR;

	[CompilerGenerated]
	private int XcTHO0YjRHa;

	private static object yAOfjSwN7mWi6StMqPDh;

	public bool IsSelected
	{
		get
		{
			return Oy9HOrxtjt8;
		}
		set
		{
			Oy9HOrxtjt8 = value;
			OnPropertyChanged("IsSelected");
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return YPvHOXhJ7rR;
		}
		[CompilerGenerated]
		set
		{
			YPvHOXhJ7rR = value;
		}
	}

	public int Index
	{
		[CompilerGenerated]
		get
		{
			return XcTHO0YjRHa;
		}
		[CompilerGenerated]
		set
		{
			XcTHO0YjRHa = value;
		}
	}

	internal static bool v6XfwFwNOoQVMk75OWf8()
	{
		return yAOfjSwN7mWi6StMqPDh == null;
	}
}
