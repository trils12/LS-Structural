using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Models.V2;

namespace HtStructural.Addin.Features.Rebar.Beam.MainV2;

public class BeamDetailingModelV2
{
	[CompilerGenerated]
	private ObservableCollection<BeamGroupModelV2> gMJnous3Cws = new ObservableCollection<BeamGroupModelV2>();

	[CompilerGenerated]
	private List<BeamSpanModelV2> xHpno18wbaw = new List<BeamSpanModelV2>();

	[CompilerGenerated]
	private double Jheno7rbfh6;

	[CompilerGenerated]
	private double DwhnoO0VrXC;

	[CompilerGenerated]
	private double hrRnoqCuHN2 = 25.0;

	[CompilerGenerated]
	private string Ym8nogUiMru;

	[CompilerGenerated]
	private Element l3vnoaXLkIc;

	[CompilerGenerated]
	private ObservableCollection<RebarSetModel> ObKnoKcg1iK = new ObservableCollection<RebarSetModel>();

	[CompilerGenerated]
	private ObservableCollection<BeamStructuralStirrupModel> Y6knoEHRDBk = new ObservableCollection<BeamStructuralStirrupModel>();

	[CompilerGenerated]
	private List<string> nX6no4Ir36O = new List<string>();

	[CompilerGenerated]
	private List<SecondaryBeamInfo> m21noouCoCL = new List<SecondaryBeamInfo>();

	internal static object HsP5EwhzrXu0SvZmOmc4;

	public ObservableCollection<BeamGroupModelV2> BeamGroups
	{
		[CompilerGenerated]
		get
		{
			return gMJnous3Cws;
		}
		[CompilerGenerated]
		set
		{
			gMJnous3Cws = value;
		}
	}

	public List<BeamSpanModelV2> Spans
	{
		[CompilerGenerated]
		get
		{
			return xHpno18wbaw;
		}
		[CompilerGenerated]
		set
		{
			xHpno18wbaw = value;
		}
	}

	public double BeamWidth
	{
		[CompilerGenerated]
		get
		{
			return Jheno7rbfh6;
		}
		[CompilerGenerated]
		set
		{
			Jheno7rbfh6 = value;
		}
	}

	public double BeamHeight
	{
		[CompilerGenerated]
		get
		{
			return DwhnoO0VrXC;
		}
		[CompilerGenerated]
		set
		{
			DwhnoO0VrXC = value;
		}
	}

	public double Cover
	{
		[CompilerGenerated]
		get
		{
			return hrRnoqCuHN2;
		}
		[CompilerGenerated]
		set
		{
			hrRnoqCuHN2 = value;
		}
	}

	public string HostMark
	{
		[CompilerGenerated]
		get
		{
			return Ym8nogUiMru;
		}
		[CompilerGenerated]
		set
		{
			Ym8nogUiMru = value;
		}
	}

	public Element HostElement
	{
		[CompilerGenerated]
		get
		{
			return l3vnoaXLkIc;
		}
		[CompilerGenerated]
		set
		{
			l3vnoaXLkIc = value;
		}
	}

	public ObservableCollection<RebarSetModel> RebarSets
	{
		[CompilerGenerated]
		get
		{
			return ObKnoKcg1iK;
		}
		[CompilerGenerated]
		set
		{
			ObKnoKcg1iK = value;
		}
	}

	public ObservableCollection<BeamStructuralStirrupModel> StructuralStirrupList
	{
		[CompilerGenerated]
		get
		{
			return Y6knoEHRDBk;
		}
		[CompilerGenerated]
		set
		{
			Y6knoEHRDBk = value;
		}
	}

	public List<string> SupportLabels
	{
		[CompilerGenerated]
		get
		{
			return nX6no4Ir36O;
		}
		[CompilerGenerated]
		set
		{
			nX6no4Ir36O = value;
		}
	}

	public List<SecondaryBeamInfo> SecondaryBeams
	{
		[CompilerGenerated]
		get
		{
			return m21noouCoCL;
		}
		[CompilerGenerated]
		set
		{
			m21noouCoCL = value;
		}
	}

	internal static bool NY6ddvhzXgJ4Tnkga4b4()
	{
		return HsP5EwhzrXu0SvZmOmc4 == null;
	}
}
