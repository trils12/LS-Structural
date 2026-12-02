using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Models;

namespace HtStructural.Addin.Features.Rebar.Beam.Main;

public class BeamDetailingModel
{
	[CompilerGenerated]
	private ObservableCollection<BeamGroupModel> WDnnvJyPmQH = new ObservableCollection<BeamGroupModel>();

	[CompilerGenerated]
	private List<BeamSpanModel> VPOnvDpq3YL = new List<BeamSpanModel>();

	[CompilerGenerated]
	private double shdnvbHVPyb;

	[CompilerGenerated]
	private double lvtnvvTJc98;

	[CompilerGenerated]
	private double euvnvB2Scup = 25.0;

	[CompilerGenerated]
	private string X4tnvGqUa2A;

	[CompilerGenerated]
	private Element HmgnvhgM9JF;

	[CompilerGenerated]
	private ObservableCollection<RebarSetModel> p69nvw46CvZ = new ObservableCollection<RebarSetModel>();

	[CompilerGenerated]
	private ObservableCollection<BeamStructuralStirrupModel> AK2nvQWcZdP = new ObservableCollection<BeamStructuralStirrupModel>();

	[CompilerGenerated]
	private List<string> eNanv6iBLQd = new List<string>();

	[CompilerGenerated]
	private List<SecondaryBeamInfo> huanvr1XvmQ = new List<SecondaryBeamInfo>();

	internal static object VL74vDhku9iDD8ZFTQC0;

	public ObservableCollection<BeamGroupModel> BeamGroups
	{
		[CompilerGenerated]
		get
		{
			return WDnnvJyPmQH;
		}
		[CompilerGenerated]
		set
		{
			WDnnvJyPmQH = value;
		}
	}

	public List<BeamSpanModel> Spans
	{
		[CompilerGenerated]
		get
		{
			return VPOnvDpq3YL;
		}
		[CompilerGenerated]
		set
		{
			VPOnvDpq3YL = value;
		}
	}

	public double BeamWidth
	{
		[CompilerGenerated]
		get
		{
			return shdnvbHVPyb;
		}
		[CompilerGenerated]
		set
		{
			shdnvbHVPyb = value;
		}
	}

	public double BeamHeight
	{
		[CompilerGenerated]
		get
		{
			return lvtnvvTJc98;
		}
		[CompilerGenerated]
		set
		{
			lvtnvvTJc98 = value;
		}
	}

	public double Cover
	{
		[CompilerGenerated]
		get
		{
			return euvnvB2Scup;
		}
		[CompilerGenerated]
		set
		{
			euvnvB2Scup = value;
		}
	}

	public string HostMark
	{
		[CompilerGenerated]
		get
		{
			return X4tnvGqUa2A;
		}
		[CompilerGenerated]
		set
		{
			X4tnvGqUa2A = value;
		}
	}

	public Element HostElement
	{
		[CompilerGenerated]
		get
		{
			return HmgnvhgM9JF;
		}
		[CompilerGenerated]
		set
		{
			HmgnvhgM9JF = value;
		}
	}

	public ObservableCollection<RebarSetModel> RebarSets
	{
		[CompilerGenerated]
		get
		{
			return p69nvw46CvZ;
		}
		[CompilerGenerated]
		set
		{
			p69nvw46CvZ = value;
		}
	}

	public ObservableCollection<BeamStructuralStirrupModel> StructuralStirrupList
	{
		[CompilerGenerated]
		get
		{
			return AK2nvQWcZdP;
		}
		[CompilerGenerated]
		set
		{
			AK2nvQWcZdP = value;
		}
	}

	public List<string> SupportLabels
	{
		[CompilerGenerated]
		get
		{
			return eNanv6iBLQd;
		}
		[CompilerGenerated]
		set
		{
			eNanv6iBLQd = value;
		}
	}

	public List<SecondaryBeamInfo> SecondaryBeams
	{
		[CompilerGenerated]
		get
		{
			return huanvr1XvmQ;
		}
		[CompilerGenerated]
		set
		{
			huanvr1XvmQ = value;
		}
	}

	internal static bool aRMn1lhk1tnuWP2hGX0m()
	{
		return VL74vDhku9iDD8ZFTQC0 == null;
	}
}
