using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.RevitExportEtabs.Contracts;

public class EtabsAreaObjectDef
{
	[CompilerGenerated]
	private string PuSjGCDwpCa = string.Empty;

	[CompilerGenerated]
	private string p4bjGifSGgj = string.Empty;

	[CompilerGenerated]
	private List<EtabsPoint3D> ildjGe4wN4h = new List<EtabsPoint3D>();

	[CompilerGenerated]
	private string ntKjGlvcmPO = "Floor";

	[CompilerGenerated]
	private long G2QjGMFtJ0p;

	internal static object NDXGC66yxEuilkWdW1m5;

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return PuSjGCDwpCa;
		}
		[CompilerGenerated]
		set
		{
			PuSjGCDwpCa = value;
		}
	}

	public string SectionName
	{
		[CompilerGenerated]
		get
		{
			return p4bjGifSGgj;
		}
		[CompilerGenerated]
		set
		{
			p4bjGifSGgj = value;
		}
	}

	public List<EtabsPoint3D> BoundaryPoints
	{
		[CompilerGenerated]
		get
		{
			return ildjGe4wN4h;
		}
		[CompilerGenerated]
		set
		{
			ildjGe4wN4h = value;
		}
	}

	public string ElementType
	{
		[CompilerGenerated]
		get
		{
			return ntKjGlvcmPO;
		}
		[CompilerGenerated]
		set
		{
			ntKjGlvcmPO = value;
		}
	}

	public long HostRevitId
	{
		[CompilerGenerated]
		get
		{
			return G2QjGMFtJ0p;
		}
		[CompilerGenerated]
		set
		{
			G2QjGMFtJ0p = value;
		}
	}

	internal static bool hC2yyd6ymMpygp4bcV6e()
	{
		return NDXGC66yxEuilkWdW1m5 == null;
	}
}
