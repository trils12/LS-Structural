using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Windows;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer;

public class PartHitRegion
{
	public int ntmT3RguCcw;

	public string mKbT3Jxyt5U = string.Empty;

	public string Mark = string.Empty;

	public string Section = string.Empty;

	public string Role = string.Empty;

	public double X1;

	public double Y1;

	public double X2;

	public double Y2;

	public Rect T4IT3DasnWY;

	[CompilerGenerated]
	private readonly List<Point> XQwT3bLhfqN = new List<Point>();

	internal static object CBgtskrM4mqWZoHiE1mm;

	public List<Point> Poly
	{
		[CompilerGenerated]
		get
		{
			return XQwT3bLhfqN;
		}
	}

	public string V6BT3P4PPjd()
	{
		string text = (Mark ?? string.Empty).Trim();
		string text2 = (Section ?? string.Empty).Trim();
		if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text2) || string.Equals(text, text2, StringComparison.OrdinalIgnoreCase))
		{
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
			if (string.IsNullOrEmpty(text2))
			{
				return "CK";
			}
			return text2;
		}
		if (text2.StartsWith(text + "-", StringComparison.OrdinalIgnoreCase))
		{
			return text2;
		}
		return text + " (" + text2 + ")";
	}

	internal static bool QGkQVhrMohOgTMRXWrVy()
	{
		return CBgtskrM4mqWZoHiE1mm == null;
	}
}
