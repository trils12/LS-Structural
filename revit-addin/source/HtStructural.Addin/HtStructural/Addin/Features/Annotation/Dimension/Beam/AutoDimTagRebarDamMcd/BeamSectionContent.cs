using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Annotation.Dimension.Beam.AutoDimTagRebarDamMcd.Strategies;

namespace HtStructural.Addin.Features.Annotation.Dimension.Beam.AutoDimTagRebarDamMcd;

public class BeamSectionContent
{
	[CompilerGenerated]
	private double s8oUa8auoPF;

	[CompilerGenerated]
	private double QRrUa5M3reH;

	[CompilerGenerated]
	private double LhBUaunKI6Q;

	[CompilerGenerated]
	private List<RebarInfo> FtCUa1tcFd3 = new List<RebarInfo>();

	[CompilerGenerated]
	private List<RebarInfo> lnJUa71KfQ7 = new List<RebarInfo>();

	[CompilerGenerated]
	private List<StirrupInfo> VZeUaOuhgy8 = new List<StirrupInfo>();

	[CompilerGenerated]
	private ElementId BVUUaqRFjrp;

	internal static object lxhsbmww2GbxSK8rFuFw;

	public double B
	{
		[CompilerGenerated]
		get
		{
			return s8oUa8auoPF;
		}
		[CompilerGenerated]
		set
		{
			s8oUa8auoPF = value;
		}
	}

	public double H
	{
		[CompilerGenerated]
		get
		{
			return QRrUa5M3reH;
		}
		[CompilerGenerated]
		set
		{
			QRrUa5M3reH = value;
		}
	}

	public double BeamCenterZ
	{
		[CompilerGenerated]
		get
		{
			return LhBUaunKI6Q;
		}
		[CompilerGenerated]
		set
		{
			LhBUaunKI6Q = value;
		}
	}

	public List<RebarInfo> MainBars
	{
		[CompilerGenerated]
		get
		{
			return FtCUa1tcFd3;
		}
		[CompilerGenerated]
		set
		{
			FtCUa1tcFd3 = value;
		}
	}

	public List<RebarInfo> ExtraBars
	{
		[CompilerGenerated]
		get
		{
			return lnJUa71KfQ7;
		}
		[CompilerGenerated]
		set
		{
			lnJUa71KfQ7 = value;
		}
	}

	public List<StirrupInfo> Stirrups
	{
		[CompilerGenerated]
		get
		{
			return VZeUaOuhgy8;
		}
		[CompilerGenerated]
		set
		{
			VZeUaOuhgy8 = value;
		}
	}

	public ElementId ViewId
	{
		[CompilerGenerated]
		get
		{
			return BVUUaqRFjrp;
		}
		[CompilerGenerated]
		set
		{
			BVUUaqRFjrp = value;
		}
	}

	internal static bool OxreyPwwfAfWowLGpNQk()
	{
		return lxhsbmww2GbxSK8rFuFw == null;
	}
}
