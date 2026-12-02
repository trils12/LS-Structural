using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB.Structure;

namespace HtStructural.Addin.Features.Rebar.Utility.VaryingRebarSet;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

internal sealed class VaryingRebarSetResult
{
	[CompilerGenerated]
	private IList<Rebar> FUFeHsTiV5r = new List<Rebar>();

	[CompilerGenerated]
	private int RtCeHH3IUQ1;

	[CompilerGenerated]
	private int EGPeHUZJFr1;

	[CompilerGenerated]
	private int jXueHLtRDPG;

	[CompilerGenerated]
	private int QeBeHC0lpFZ;

	[CompilerGenerated]
	private bool pD3eHir1dsF;

	[CompilerGenerated]
	private string LxYeHewl77N;

	[CompilerGenerated]
	private string oUUeHl2PO96;

	private static object ttLfEJQljaO8y98a8DtJ;

	public IList<Rebar> Rebars
	{
		[CompilerGenerated]
		get
		{
			return FUFeHsTiV5r;
		}
		[CompilerGenerated]
		set
		{
			FUFeHsTiV5r = value;
		}
	}

	public int BarCount
	{
		[CompilerGenerated]
		get
		{
			return RtCeHH3IUQ1;
		}
		[CompilerGenerated]
		set
		{
			RtCeHH3IUQ1 = value;
		}
	}

	public int SetCount
	{
		[CompilerGenerated]
		get
		{
			return EGPeHUZJFr1;
		}
		[CompilerGenerated]
		set
		{
			EGPeHUZJFr1 = value;
		}
	}

	public int VaryingSetCount
	{
		[CompilerGenerated]
		get
		{
			return jXueHLtRDPG;
		}
		[CompilerGenerated]
		set
		{
			jXueHLtRDPG = value;
		}
	}

	public int UniformSetCount
	{
		[CompilerGenerated]
		get
		{
			return QeBeHC0lpFZ;
		}
		[CompilerGenerated]
		set
		{
			QeBeHC0lpFZ = value;
		}
	}

	public bool HasVariableLengthBars
	{
		[CompilerGenerated]
		get
		{
			return pD3eHir1dsF;
		}
		[CompilerGenerated]
		set
		{
			pD3eHir1dsF = value;
		}
	}

	public string ApiMode
	{
		[CompilerGenerated]
		get
		{
			return LxYeHewl77N;
		}
		[CompilerGenerated]
		set
		{
			LxYeHewl77N = value;
		}
	}

	public string ValidationMessage
	{
		[CompilerGenerated]
		get
		{
			return oUUeHl2PO96;
		}
		[CompilerGenerated]
		set
		{
			oUUeHl2PO96 = value;
		}
	}

	internal static bool AFeuD6QlNgGhETdLuBri()
	{
		return ttLfEJQljaO8y98a8DtJ == null;
	}
}
