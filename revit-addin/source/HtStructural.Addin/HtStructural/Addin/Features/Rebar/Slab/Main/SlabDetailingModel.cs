using System.Collections.Generic;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Slab.Main;

public class SlabDetailingModel : ObservableObject
{
	[CompilerGenerated]
	private List<SlabDetailingSlab> CvtnuCmLip2 = new List<SlabDetailingSlab>();

	private SlabDetailingSlab hkdnui00ljl;

	private string OySnue34ItN = "";

	private double OM3nulr4FMn = 500.0;

	private double OjBnuMARwMr = 300.0;

	private double blKnu9CfIVT = 300.0;

	private static object qAdHv9hdeZD3xrthF0FA;

	public List<SlabDetailingSlab> SlabList
	{
		[CompilerGenerated]
		get
		{
			return CvtnuCmLip2;
		}
		[CompilerGenerated]
		set
		{
			CvtnuCmLip2 = value;
		}
	}

	public SlabDetailingSlab SelectedSlab
	{
		get
		{
			return hkdnui00ljl;
		}
		set
		{
			hkdnui00ljl = value;
			OnPropertyChanged("SelectedSlab");
		}
	}

	public string Partition
	{
		get
		{
			return OySnue34ItN;
		}
		set
		{
			OySnue34ItN = value;
			OnPropertyChanged("Partition");
		}
	}

	public double BeamTolerance
	{
		get
		{
			return OM3nulr4FMn;
		}
		set
		{
			OM3nulr4FMn = value;
			OnPropertyChanged("BeamTolerance");
		}
	}

	public double EdgeBeamWidth
	{
		get
		{
			return OjBnuMARwMr;
		}
		set
		{
			OjBnuMARwMr = value;
			OnPropertyChanged("EdgeBeamWidth");
		}
	}

	public double InternalBeamWidth
	{
		get
		{
			return blKnu9CfIVT;
		}
		set
		{
			blKnu9CfIVT = value;
			OnPropertyChanged("InternalBeamWidth");
		}
	}

	internal static bool QE41XEhdl38YaQZRNZpp()
	{
		return qAdHv9hdeZD3xrthF0FA == null;
	}
}
