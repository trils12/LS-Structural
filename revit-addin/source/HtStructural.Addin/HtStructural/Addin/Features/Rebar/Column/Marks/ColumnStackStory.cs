using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Rebar.Column.Marks;

using Parameter = Autodesk.Revit.DB.Parameter;

public class ColumnStackStory
{
	[CompilerGenerated]
	private double XTMH1IsKIfg;

	[CompilerGenerated]
	private double w5TH1yIXimU;

	[CompilerGenerated]
	private double cRZH1S3rs1w;

	private static object EnLQLGwNbDSg8wgKGjLY;

	public double Elevation
	{
		[CompilerGenerated]
		get
		{
			return XTMH1IsKIfg;
		}
		[CompilerGenerated]
		set
		{
			XTMH1IsKIfg = value;
		}
	}

	public double Width
	{
		[CompilerGenerated]
		get
		{
			return w5TH1yIXimU;
		}
		[CompilerGenerated]
		set
		{
			w5TH1yIXimU = value;
		}
	}

	public double Depth
	{
		[CompilerGenerated]
		get
		{
			return cRZH1S3rs1w;
		}
		[CompilerGenerated]
		set
		{
			cRZH1S3rs1w = value;
		}
	}

	public ColumnStackStory(Document document_0, Element element_0)
	{
		Elevation = (document_0.GetElement(element_0.LevelId) as Level)?.Elevation ?? 0.0;
		khbH10Qk7q3(document_0, element_0, out var double_, out var double_2);
		Width = double_ * 304.8;
		Depth = double_2 * 304.8;
	}

	private void khbH10Qk7q3(Document document_0, Element element_0, out double double_3, out double double_4)
	{
		double_3 = 0.0;
		double_4 = 0.0;
		if (document_0.GetElement(element_0.GetTypeId()) is ElementType element_1)
		{
			double_3 = BJQH12coUds(element_1, "b", "width", "rộng", "bề rộng", "b bề rộng");
			double_4 = BJQH12coUds(element_1, "h", "depth", "length", "sâu", "chiều cao", "h chiều cao", "d");
		}
		if (double_3 == 0.0)
		{
			double_3 = BJQH12coUds(element_0, "b", "width", "rộng", "bề rộng", "b bề rộng");
		}
		if (double_4 == 0.0)
		{
			double_4 = BJQH12coUds(element_0, "h", "depth", "length", "sâu", "chiều cao", "h chiều cao", "d");
		}
		if (double_3 == 0.0)
		{
			double_3 = 1.0;
		}
		if (double_4 == 0.0)
		{
			double_4 = 1.0;
		}
	}

	private double BJQH12coUds(Element element_0, params string[] names)
	{
		foreach (Parameter parameter in element_0.Parameters)
		{
			string name = parameter.Definition.Name;
			foreach (string value in names)
			{
				if (name.Equals(value, StringComparison.OrdinalIgnoreCase) && parameter.StorageType == StorageType.Double)
				{
					double num = parameter.AsDouble();
					if (num > 0.0)
					{
						return num;
					}
				}
			}
		}
		return 0.0;
	}

	public bool Sm3H1f9ZGCl(ColumnStackStory columnStackStory_0)
	{
		if (Math.Abs(Width - columnStackStory_0.Width) >= 1.0 || !(Math.Abs(Depth - columnStackStory_0.Depth) < 1.0))
		{
			return false;
		}
		return Math.Abs(Elevation - columnStackStory_0.Elevation) < 0.01;
	}

	internal static bool kZSiNuwNv0uIJfLmIKYa()
	{
		return EnLQLGwNbDSg8wgKGjLY == null;
	}
}
