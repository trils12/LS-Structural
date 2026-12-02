using System.Runtime.CompilerServices;
using HtStructural.Addin.Models;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Slab.Main;

public class SlabRebarSetItem : ObservableObject
{
	[CompilerGenerated]
	private SlabRebarLayer eK7nWm1rJjE;

	[CompilerGenerated]
	private string qOonWjMFKxi;

	private string v5WnWNfTAj6 = "D10";

	private double Qb1nWct95Tc = 150.0;

	private double SXWnWTmO7Ms;

	private double kWEnW3TfCNM;

	private double YOrnWZLuykb;

	private static object VDvIwvhYW5OBNS4ovN37;

	public SlabRebarLayer Layer
	{
		[CompilerGenerated]
		get
		{
			return eK7nWm1rJjE;
		}
		[CompilerGenerated]
		set
		{
			eK7nWm1rJjE = value;
		}
	}

	public string Direction
	{
		[CompilerGenerated]
		get
		{
			return qOonWjMFKxi;
		}
		[CompilerGenerated]
		set
		{
			qOonWjMFKxi = value;
		}
	}

	public string Diameter
	{
		get
		{
			return v5WnWNfTAj6;
		}
		set
		{
			v5WnWNfTAj6 = value;
			OnPropertyChanged("Diameter");
		}
	}

	public double Spacing
	{
		get
		{
			return Qb1nWct95Tc;
		}
		set
		{
			Qb1nWct95Tc = value;
			OnPropertyChanged("Spacing");
		}
	}

	public double SpanLength
	{
		get
		{
			return SXWnWTmO7Ms;
		}
		set
		{
			SXWnWTmO7Ms = value;
			OnPropertyChanged("SpanLength");
		}
	}

	public double OffsetLength
	{
		get
		{
			return kWEnW3TfCNM;
		}
		set
		{
			kWEnW3TfCNM = value;
			OnPropertyChanged("OffsetLength");
		}
	}

	public double HookLength
	{
		get
		{
			return YOrnWZLuykb;
		}
		set
		{
			YOrnWZLuykb = value;
			OnPropertyChanged("HookLength");
		}
	}

	internal static bool B4KJfghY8RxqCXjk1Fli()
	{
		return VDvIwvhYW5OBNS4ovN37 == null;
	}
}
