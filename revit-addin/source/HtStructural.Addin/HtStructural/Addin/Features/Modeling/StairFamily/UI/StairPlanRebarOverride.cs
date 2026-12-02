using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.StairFamily.Models;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

public sealed class StairPlanRebarOverride
{
	[CompilerGenerated]
	private string Dcicp4Q6L79 = string.Empty;

	[CompilerGenerated]
	private int rymcpo6Om8Y;

	[CompilerGenerated]
	private int KyHcpkKp7yj = 10;

	[CompilerGenerated]
	private double vHucpAL4OZd = 150.0;

	[CompilerGenerated]
	private string tWOcpF7bKPG = string.Empty;

	[CompilerGenerated]
	private double Q00cpYQZgac = 1200.0;

	[CompilerGenerated]
	private int ARYcpdJabWo;

	[CompilerGenerated]
	private string WZrcppi7tX8 = string.Empty;

	[CompilerGenerated]
	private List<StairPlanPoint> caacptutJqJ = new List<StairPlanPoint>();

	[CompilerGenerated]
	private StairPlanPoint fHocpzNIMRg;

	[CompilerGenerated]
	private StairPlanPoint DcgctVAljev;

	[CompilerGenerated]
	private bool IonctnKnvdw = true;

	internal static object oQuRFIrL26nbnNGiJCGS;

	public string OverrideKey
	{
		[CompilerGenerated]
		get
		{
			return Dcicp4Q6L79;
		}
		[CompilerGenerated]
		set
		{
			Dcicp4Q6L79 = value;
		}
	}

	public int Mark
	{
		[CompilerGenerated]
		get
		{
			return rymcpo6Om8Y;
		}
		[CompilerGenerated]
		set
		{
			rymcpo6Om8Y = value;
		}
	}

	public int DiameterMm
	{
		[CompilerGenerated]
		get
		{
			return KyHcpkKp7yj;
		}
		[CompilerGenerated]
		set
		{
			KyHcpkKp7yj = value;
		}
	}

	public double SpacingMm
	{
		[CompilerGenerated]
		get
		{
			return vHucpAL4OZd;
		}
		[CompilerGenerated]
		set
		{
			vHucpAL4OZd = value;
		}
	}

	public string Role
	{
		[CompilerGenerated]
		get
		{
			return tWOcpF7bKPG;
		}
		[CompilerGenerated]
		set
		{
			tWOcpF7bKPG = value;
		}
	}

	public double DistributionWidthMm
	{
		[CompilerGenerated]
		get
		{
			return Q00cpYQZgac;
		}
		[CompilerGenerated]
		set
		{
			Q00cpYQZgac = value;
		}
	}

	public int OverrideCount
	{
		[CompilerGenerated]
		get
		{
			return ARYcpdJabWo;
		}
		[CompilerGenerated]
		set
		{
			ARYcpdJabWo = value;
		}
	}

	public string Note
	{
		[CompilerGenerated]
		get
		{
			return WZrcppi7tX8;
		}
		[CompilerGenerated]
		set
		{
			WZrcppi7tX8 = value;
		}
	}

	public List<StairPlanPoint> Points
	{
		[CompilerGenerated]
		get
		{
			return caacptutJqJ;
		}
		[CompilerGenerated]
		set
		{
			caacptutJqJ = value;
		}
	}

	public StairPlanPoint PickPoint
	{
		[CompilerGenerated]
		get
		{
			return fHocpzNIMRg;
		}
		[CompilerGenerated]
		set
		{
			fHocpzNIMRg = value;
		}
	}

	public StairPlanPoint ShelfPoint
	{
		[CompilerGenerated]
		get
		{
			return DcgctVAljev;
		}
		[CompilerGenerated]
		set
		{
			DcgctVAljev = value;
		}
	}

	public bool CircleOnRight
	{
		[CompilerGenerated]
		get
		{
			return IonctnKnvdw;
		}
		[CompilerGenerated]
		set
		{
			IonctnKnvdw = value;
		}
	}

	public string SpecLabel
	{
		get
		{
			if (OverrideCount <= 0)
			{
				return $"Ø{DiameterMm}a{(int)Math.Round(SpacingMm)}";
			}
			return $"{OverrideCount}Ø{DiameterMm}";
		}
	}

	internal static bool XhCbm9rLfKruxV9FwWKL()
	{
		return oQuRFIrL26nbnNGiJCGS == null;
	}
}
