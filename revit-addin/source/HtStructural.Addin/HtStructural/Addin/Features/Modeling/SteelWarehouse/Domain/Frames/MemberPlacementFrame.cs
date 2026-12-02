using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal sealed class MemberPlacementFrame
{
	[CompilerGenerated]
	private readonly XYZ bYHMfzBJ0TG;

	[CompilerGenerated]
	private readonly XYZ dEVMIVjQjsm;

	[CompilerGenerated]
	private readonly XYZ EhlMInFGP3U;

	[CompilerGenerated]
	private readonly XYZ YufMIs4nDoF;

	[CompilerGenerated]
	private readonly XYZ tNnMIHrjD8b;

	private static object QxvcDmQ1ZEvX8eYX3Ooa;

	public XYZ StartCenter
	{
		[CompilerGenerated]
		get
		{
			return bYHMfzBJ0TG;
		}
	}

	public XYZ EndCenter
	{
		[CompilerGenerated]
		get
		{
			return dEVMIVjQjsm;
		}
	}

	public XYZ Axis
	{
		[CompilerGenerated]
		get
		{
			return EhlMInFGP3U;
		}
	}

	public XYZ WidthAxis
	{
		[CompilerGenerated]
		get
		{
			return YufMIs4nDoF;
		}
	}

	public XYZ DepthAxis
	{
		[CompilerGenerated]
		get
		{
			return tNnMIHrjD8b;
		}
	}

	public MemberPlacementFrame(XYZ xyz_5, XYZ xyz_6, XYZ xyz_7, XYZ xyz_8, XYZ xyz_9)
	{
		bYHMfzBJ0TG = xyz_5;
		dEVMIVjQjsm = xyz_6;
		EhlMInFGP3U = xyz_7;
		YufMIs4nDoF = xyz_8;
		tNnMIHrjD8b = xyz_9;
	}

	internal static bool LAfDm5Q1PvJgKayG3Psc()
	{
		return QxvcDmQ1ZEvX8eYX3Ooa == null;
	}
}
