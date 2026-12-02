using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.CreateAnalyticalModel;

public class AnalyticalPreviewArea : AnalyticalPreviewElement
{
	[CompilerGenerated]
	private string v5FjHC5gyus;

	[CompilerGenerated]
	private List<XYZ> ijmjHinsQPT = new List<XYZ>();

	[CompilerGenerated]
	private double UNCjHeOv9AE;

	[CompilerGenerated]
	private AnalyticalStructuralRole A3njHlkUHYL;

	private static object yGfXrK6rg9WMF5PVhtXo;

	public string AreaType
	{
		[CompilerGenerated]
		get
		{
			return v5FjHC5gyus;
		}
		[CompilerGenerated]
		set
		{
			v5FjHC5gyus = value;
		}
	}

	public List<XYZ> Points
	{
		[CompilerGenerated]
		get
		{
			return ijmjHinsQPT;
		}
		[CompilerGenerated]
		set
		{
			ijmjHinsQPT = value;
		}
	}

	public double Thickness
	{
		[CompilerGenerated]
		get
		{
			return UNCjHeOv9AE;
		}
		[CompilerGenerated]
		set
		{
			UNCjHeOv9AE = value;
		}
	}

	public AnalyticalStructuralRole StructuralRole
	{
		[CompilerGenerated]
		get
		{
			return A3njHlkUHYL;
		}
		[CompilerGenerated]
		set
		{
			A3njHlkUHYL = value;
		}
	}

	public string CoordinatesDisplay
	{
		get
		{
			if (Points == null || Points.Count == 0)
			{
				return "Khong co diem";
			}
			if (Points.Count != 1)
			{
				return $"[{Points.Count} d] ({Points[0].X:F2}, {Points[0].Y:F2}, {Points[0].Z:F2})";
			}
			return $"({Points[0].X:F2}, {Points[0].Y:F2}, {Points[0].Z:F2})";
		}
	}

	public double ThicknessDisplay => Math.Round(Thickness * 1000.0, 0);

	public double Area
	{
		get
		{
			if (Points == null || Points.Count < 3)
			{
				return 0.0;
			}
			double num = 0.0;
			int index = Points.Count - 1;
			for (int i = 0; i < Points.Count; i++)
			{
				num += (Points[index].X + Points[i].X) * (Points[index].Y - Points[i].Y);
				index = i;
			}
			return Math.Abs(num / 2.0);
		}
	}

	internal static bool ABfcgK6raq6RfYFMxKBZ()
	{
		return yGfXrK6rg9WMF5PVhtXo == null;
	}
}
