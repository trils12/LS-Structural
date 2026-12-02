using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.AnalyticalModelManager;

public class AnalyticalAreaData : AnalyticalElementData
{
	[CompilerGenerated]
	private string b0Y9xjXZxTK;

	[CompilerGenerated]
	private List<XYZ> yPV9xNmiu7w = new List<XYZ>();

	[CompilerGenerated]
	private double ni99xcnTTlm;

	internal static object uFeHHiQF4AIKnPsUQ6FP;

	public string AreaType
	{
		[CompilerGenerated]
		get
		{
			return b0Y9xjXZxTK;
		}
		[CompilerGenerated]
		set
		{
			b0Y9xjXZxTK = value;
		}
	}

	public List<XYZ> Points
	{
		[CompilerGenerated]
		get
		{
			return yPV9xNmiu7w;
		}
		[CompilerGenerated]
		set
		{
			yPV9xNmiu7w = value;
		}
	}

	public double Thickness
	{
		[CompilerGenerated]
		get
		{
			return ni99xcnTTlm;
		}
		[CompilerGenerated]
		set
		{
			ni99xcnTTlm = value;
		}
	}

	public string AreaDisplay => $"{Math.Round(Area, 2)} m²";

	public double Area
	{
		get
		{
			if (Points != null && Points.Count >= 3)
			{
				double num = 0.0;
				int index = Points.Count - 1;
				for (int i = 0; i < Points.Count; i++)
				{
					num += (Points[index].X + Points[i].X) * (Points[index].Y - Points[i].Y);
					index = i;
				}
				return Math.Abs(num / 2.0);
			}
			return 0.0;
		}
	}

	internal static bool VLuyXdQFohlrrN1w1ySJ()
	{
		return uFeHHiQF4AIKnPsUQ6FP == null;
	}
}
