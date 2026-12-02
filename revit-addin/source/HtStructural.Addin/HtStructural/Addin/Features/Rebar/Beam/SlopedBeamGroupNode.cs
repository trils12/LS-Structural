using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Beam;

public class SlopedBeamGroupNode : ObservableObject
{
	[CompilerGenerated]
	private int C7gnDxY5SkT;

	private string z13nDmqa33n;

	private string GDlnDjMluVJ;

	private string iUynDNoiqrs;

	private double AcZnDc9btkt;

	[CompilerGenerated]
	private string FAenDTGTGl0;

	[CompilerGenerated]
	private readonly ObservableCollection<SlopedBeamSpanNode> KG7nD3Ev86W = new ObservableCollection<SlopedBeamSpanNode>();

	private bool eJinDZoix7b = true;

	private bool Ue0nDPP0oUu;

	internal static object DZPXd2hog3JXRrxfFLGO;

	public int GroupIndex
	{
		[CompilerGenerated]
		get
		{
			return C7gnDxY5SkT;
		}
		[CompilerGenerated]
		set
		{
			C7gnDxY5SkT = value;
		}
	}

	public string DisplayName
	{
		get
		{
			return z13nDmqa33n;
		}
		set
		{
			z13nDmqa33n = value;
			OnPropertyChanged("DisplayName");
		}
	}

	public string Section
	{
		get
		{
			return GDlnDjMluVJ;
		}
		set
		{
			GDlnDjMluVJ = value;
			OnPropertyChanged("Section");
		}
	}

	public string SpanInfo
	{
		get
		{
			return iUynDNoiqrs;
		}
		set
		{
			iUynDNoiqrs = value;
			OnPropertyChanged("SpanInfo");
		}
	}

	public double SlopeAngle
	{
		get
		{
			return AcZnDc9btkt;
		}
		set
		{
			AcZnDc9btkt = value;
			OnPropertyChanged("SlopeAngle");
		}
	}

	public string LevelName
	{
		[CompilerGenerated]
		get
		{
			return FAenDTGTGl0;
		}
		[CompilerGenerated]
		set
		{
			FAenDTGTGl0 = value;
		}
	}

	public ObservableCollection<SlopedBeamSpanNode> SpanItems
	{
		[CompilerGenerated]
		get
		{
			return KG7nD3Ev86W;
		}
	}

	public bool IsExpanded
	{
		get
		{
			return eJinDZoix7b;
		}
		set
		{
			eJinDZoix7b = value;
			OnPropertyChanged("IsExpanded");
		}
	}

	public bool IsSelected
	{
		get
		{
			return Ue0nDPP0oUu;
		}
		set
		{
			Ue0nDPP0oUu = value;
			OnPropertyChanged("IsSelected");
		}
	}

	internal static bool As329nhoaPRRVtDqiIug()
	{
		return DZPXd2hog3JXRrxfFLGO == null;
	}
}
