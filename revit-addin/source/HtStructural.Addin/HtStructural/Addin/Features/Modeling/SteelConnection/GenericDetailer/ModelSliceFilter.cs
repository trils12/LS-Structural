using System;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.HtSteel.Core;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer;

public sealed class ModelSliceFilter
{
	[CompilerGenerated]
	private string R8tMGvaDfwo = "All";

	[CompilerGenerated]
	private string HFrMGBBTZnk = string.Empty;

	[CompilerGenerated]
	private double YfoMGGrSk2C;

	[CompilerGenerated]
	private double DsTMGhPp7jl = -500.0;

	[CompilerGenerated]
	private double MirMGwQ878S = 600.0;

	[CompilerGenerated]
	private double B9kMGQrSeSt;

	[CompilerGenerated]
	private double DB5MG6wkcVf;

	[CompilerGenerated]
	private double hExMGrOZ97W;

	[CompilerGenerated]
	private double n1SMGXJQOcq = 1.0;

	[CompilerGenerated]
	private bool W7TMG00GKxA = true;

	[CompilerGenerated]
	private bool JUvMG2d9eS5 = true;

	[CompilerGenerated]
	private bool agkMGfXuNy6 = true;

	[CompilerGenerated]
	private bool KHMMGIi3dnd = true;

	[CompilerGenerated]
	private bool RDnMGyDf1xT = true;

	[CompilerGenerated]
	private bool RMHMGSDTpKx = true;

	[CompilerGenerated]
	private bool wYCMGWkoWvQ = true;

	[CompilerGenerated]
	private bool LelMG8OTFSL = true;

	private static object GUdwknQ5jFxCIKHSDB0K;

	public string SliceMode
	{
		[CompilerGenerated]
		get
		{
			return R8tMGvaDfwo;
		}
		[CompilerGenerated]
		set
		{
			R8tMGvaDfwo = value;
		}
	}

	public string SliceName
	{
		[CompilerGenerated]
		get
		{
			return HFrMGBBTZnk;
		}
		[CompilerGenerated]
		set
		{
			HFrMGBBTZnk = value;
		}
	}

	public double SliceCoordMm
	{
		[CompilerGenerated]
		get
		{
			return YfoMGGrSk2C;
		}
		[CompilerGenerated]
		set
		{
			YfoMGGrSk2C = value;
		}
	}

	public double RangeNegMm
	{
		[CompilerGenerated]
		get
		{
			return DsTMGhPp7jl;
		}
		[CompilerGenerated]
		set
		{
			DsTMGhPp7jl = value;
		}
	}

	public double RangePosMm
	{
		[CompilerGenerated]
		get
		{
			return MirMGwQ878S;
		}
		[CompilerGenerated]
		set
		{
			MirMGwQ878S = value;
		}
	}

	public double CustomOriginX
	{
		[CompilerGenerated]
		get
		{
			return B9kMGQrSeSt;
		}
		[CompilerGenerated]
		set
		{
			B9kMGQrSeSt = value;
		}
	}

	public double CustomOriginY
	{
		[CompilerGenerated]
		get
		{
			return DB5MG6wkcVf;
		}
		[CompilerGenerated]
		set
		{
			DB5MG6wkcVf = value;
		}
	}

	public double CustomNormalX
	{
		[CompilerGenerated]
		get
		{
			return hExMGrOZ97W;
		}
		[CompilerGenerated]
		set
		{
			hExMGrOZ97W = value;
		}
	}

	public double CustomNormalY
	{
		[CompilerGenerated]
		get
		{
			return n1SMGXJQOcq;
		}
		[CompilerGenerated]
		set
		{
			n1SMGXJQOcq = value;
		}
	}

	public bool ShowColumns
	{
		[CompilerGenerated]
		get
		{
			return W7TMG00GKxA;
		}
		[CompilerGenerated]
		set
		{
			W7TMG00GKxA = value;
		}
	}

	public bool ShowRaftersAndBeams
	{
		[CompilerGenerated]
		get
		{
			return JUvMG2d9eS5;
		}
		[CompilerGenerated]
		set
		{
			JUvMG2d9eS5 = value;
		}
	}

	public bool ShowPurlinsAndGirts
	{
		[CompilerGenerated]
		get
		{
			return agkMGfXuNy6;
		}
		[CompilerGenerated]
		set
		{
			agkMGfXuNy6 = value;
		}
	}

	public bool ShowBracingAndStruts
	{
		[CompilerGenerated]
		get
		{
			return KHMMGIi3dnd;
		}
		[CompilerGenerated]
		set
		{
			KHMMGIi3dnd = value;
		}
	}

	public bool ShowPlatesAndStiffeners
	{
		[CompilerGenerated]
		get
		{
			return RDnMGyDf1xT;
		}
		[CompilerGenerated]
		set
		{
			RDnMGyDf1xT = value;
		}
	}

	public bool ShowBoltsAndAnchors
	{
		[CompilerGenerated]
		get
		{
			return RMHMGSDTpKx;
		}
		[CompilerGenerated]
		set
		{
			RMHMGSDTpKx = value;
		}
	}

	public bool ShowWelds
	{
		[CompilerGenerated]
		get
		{
			return wYCMGWkoWvQ;
		}
		[CompilerGenerated]
		set
		{
			wYCMGWkoWvQ = value;
		}
	}

	public bool ShowDimensionsAndTags
	{
		[CompilerGenerated]
		get
		{
			return LelMG8OTFSL;
		}
		[CompilerGenerated]
		set
		{
			LelMG8OTFSL = value;
		}
	}

	public bool xaWMGDTDM87(string? string_2)
	{
		string text = string_2 ?? string.Empty;
		if (text.IndexOf("Weld", StringComparison.OrdinalIgnoreCase) < 0)
		{
			if (text.IndexOf("Column", StringComparison.OrdinalIgnoreCase) < 0)
			{
				if (text.IndexOf("Rafter", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Beam", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Chord", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Web", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Crane", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Mezzanine", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Skylight", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return ShowRaftersAndBeams;
				}
				if (text.IndexOf("Purlin", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Girt", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return ShowPurlinsAndGirts;
				}
				if (text.IndexOf("Brac", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Strut", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Tie", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("SagRod", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return ShowBracingAndStruts;
				}
				if (text.IndexOf("Plate", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Stiffener", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return ShowPlatesAndStiffeners;
				}
				if (text.IndexOf("Bolt", StringComparison.OrdinalIgnoreCase) < 0 && text.IndexOf("Anchor", StringComparison.OrdinalIgnoreCase) < 0)
				{
					return true;
				}
				return ShowBoltsAndAnchors;
			}
			return ShowColumns;
		}
		return ShowWelds;
	}

	public bool w0OMGboZfe4(HtPart? htPart_0, bool bool_8 = true)
	{
		if (htPart_0 == null)
		{
			return false;
		}
		if (!xaWMGDTDM87(htPart_0.Role))
		{
			return false;
		}
		if (!bool_8 || string.IsNullOrEmpty(SliceMode) || string.Equals(SliceMode, "All", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		double num = SliceCoordMm + Math.Min(RangeNegMm, RangePosMm);
		double num2 = SliceCoordMm + Math.Max(RangeNegMm, RangePosMm);
		if (string.Equals(SliceMode, "PlanLevel", StringComparison.OrdinalIgnoreCase))
		{
			double num3 = Math.Min(htPart_0.Start.Z, htPart_0.End.Z) - 120.0;
			if (!(Math.Max(htPart_0.Start.Z, htPart_0.End.Z) + 120.0 >= num))
			{
				return false;
			}
			return num3 <= num2;
		}
		if (string.Equals(SliceMode, "GridY", StringComparison.OrdinalIgnoreCase))
		{
			double num4 = 0.5 * (htPart_0.Start.Y + htPart_0.End.Y);
			if (Math.Abs(htPart_0.End.Y - htPart_0.Start.Y) <= 2000.0)
			{
				if (num4 < num)
				{
					return false;
				}
				return num4 <= num2;
			}
			double num5 = Math.Min(htPart_0.Start.Y, htPart_0.End.Y);
			double num6 = Math.Max(htPart_0.Start.Y, htPart_0.End.Y);
			if (SliceCoordMm < num5 - 200.0 || !(SliceCoordMm <= num6 + 200.0))
			{
				return false;
			}
			if (string.Equals(htPart_0.Role, "Purlin", StringComparison.OrdinalIgnoreCase) || string.Equals(htPart_0.Role, "Girt", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			return string.Equals(htPart_0.Role, "TieStrut", StringComparison.OrdinalIgnoreCase);
		}
		if (!string.Equals(SliceMode, "GridX", StringComparison.OrdinalIgnoreCase))
		{
			if (string.Equals(SliceMode, "Custom2Pt", StringComparison.OrdinalIgnoreCase))
			{
				double num7 = Math.Min(RangeNegMm, RangePosMm);
				double num8 = Math.Max(RangeNegMm, RangePosMm);
				double num9 = (htPart_0.Start.X - CustomOriginX) * CustomNormalX + (htPart_0.Start.Y - CustomOriginY) * CustomNormalY;
				double num10 = (htPart_0.End.X - CustomOriginX) * CustomNormalX + (htPart_0.End.Y - CustomOriginY) * CustomNormalY;
				double num11 = 0.5 * (num9 + num10);
				double num12 = Math.Min(num9, num10);
				double num13 = Math.Max(num9, num10);
				if (!(num11 < num7) && num11 <= num8)
				{
					return true;
				}
				if (!(num13 >= num7) || !(num12 <= num8))
				{
					return false;
				}
				return Math.Abs(num10 - num9) <= 2200.0;
			}
			return true;
		}
		double num14 = 0.5 * (htPart_0.Start.X + htPart_0.End.X);
		if (!(Math.Abs(htPart_0.End.X - htPart_0.Start.X) > 2000.0))
		{
			if (num14 < num)
			{
				return false;
			}
			return num14 <= num2;
		}
		return false;
	}

	internal static bool Mj4wakQ5NYWkhnomHYnM()
	{
		return GUdwknQ5jFxCIKHSDB0K == null;
	}
}
