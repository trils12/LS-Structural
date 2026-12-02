using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Estimation.Quantity;

public class EstimationComponent
{
	[CompilerGenerated]
	private int PVHnRVZkQIK;

	[CompilerGenerated]
	private int gaXnRn18Z04;

	[CompilerGenerated]
	private int? RZWnRsKTQd3;

	[CompilerGenerated]
	private ElementId pYenRHKWS1W;

	[CompilerGenerated]
	private int XTpnRU6pLfA;

	[CompilerGenerated]
	private string XRSnRLxPHGY = string.Empty;

	[CompilerGenerated]
	private double pIfnRCYy6sd;

	[CompilerGenerated]
	private double NP8nRir9Pjy;

	[CompilerGenerated]
	private string iNPnRei3OEO = string.Empty;

	[CompilerGenerated]
	private string z4enRl8Xhr0 = string.Empty;

	[CompilerGenerated]
	private string XlTnRMSsYBQ = "0";

	internal static object t4vooVhoHHgIsXR3Jchy;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return PVHnRVZkQIK;
		}
		[CompilerGenerated]
		set
		{
			PVHnRVZkQIK = value;
		}
	}

	public int WorkItemId
	{
		[CompilerGenerated]
		get
		{
			return gaXnRn18Z04;
		}
		[CompilerGenerated]
		set
		{
			gaXnRn18Z04 = value;
		}
	}

	public int? WorkCodeId
	{
		[CompilerGenerated]
		get
		{
			return RZWnRsKTQd3;
		}
		[CompilerGenerated]
		set
		{
			RZWnRsKTQd3 = value;
		}
	}

	public ElementId ElementId
	{
		[CompilerGenerated]
		get
		{
			return pYenRHKWS1W;
		}
		[CompilerGenerated]
		set
		{
			pYenRHKWS1W = value;
		}
	}

	public int Quantity
	{
		[CompilerGenerated]
		get
		{
			return XTpnRU6pLfA;
		}
		[CompilerGenerated]
		set
		{
			XTpnRU6pLfA = value;
		}
	}

	public string Dimensions
	{
		[CompilerGenerated]
		get
		{
			return XRSnRLxPHGY;
		}
		[CompilerGenerated]
		set
		{
			XRSnRLxPHGY = value;
		}
	}

	public double PerPart
	{
		[CompilerGenerated]
		get
		{
			return pIfnRCYy6sd;
		}
		[CompilerGenerated]
		set
		{
			pIfnRCYy6sd = value;
		}
	}

	public double Volume
	{
		[CompilerGenerated]
		get
		{
			return NP8nRir9Pjy;
		}
		[CompilerGenerated]
		set
		{
			NP8nRir9Pjy = value;
		}
	}

	public string Mark
	{
		[CompilerGenerated]
		get
		{
			return iNPnRei3OEO;
		}
		[CompilerGenerated]
		set
		{
			iNPnRei3OEO = value;
		}
	}

	public string ElementType
	{
		[CompilerGenerated]
		get
		{
			return z4enRl8Xhr0;
		}
		[CompilerGenerated]
		set
		{
			z4enRl8Xhr0 = value;
		}
	}

	public string Width
	{
		get
		{
			string[] array = Cn5nPzrCVfS();
			if (array.Length == 0)
			{
				return "0";
			}
			return array[0];
		}
	}

	public string Height
	{
		get
		{
			string[] array = Cn5nPzrCVfS();
			if (array.Length <= 1)
			{
				return "0";
			}
			return array[1];
		}
	}

	public string Length
	{
		get
		{
			string[] array = Cn5nPzrCVfS();
			if (array.Length <= 2)
			{
				return "0";
			}
			return array[2];
		}
	}

	public string Thickness
	{
		[CompilerGenerated]
		get
		{
			return XlTnRMSsYBQ;
		}
		[CompilerGenerated]
		set
		{
			XlTnRMSsYBQ = value;
		}
	}

	private string[] Cn5nPzrCVfS()
	{
		if (!string.IsNullOrEmpty(Dimensions))
		{
			return Dimensions.Split(new char[2] { 'x', 'X' }, StringSplitOptions.None);
		}
		return new string[0];
	}

	internal static bool gPkD7jhoUgcwKm0fpCh3()
	{
		return t4vooVhoHHgIsXR3Jchy == null;
	}
}
