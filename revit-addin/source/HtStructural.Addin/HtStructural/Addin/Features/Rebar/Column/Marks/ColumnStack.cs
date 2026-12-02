using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.ViewModels;

namespace HtStructural.Addin.Features.Rebar.Column.Marks;

public class ColumnStack
{
	private Document PvnH1vJ6rIP;

	[CompilerGenerated]
	private XYZ ldtH1BHZGki;

	[CompilerGenerated]
	private List<Element> oDkH1GcnwVN = new List<Element>();

	[CompilerGenerated]
	private List<ColumnStackStory> TkbH1hFs5tT = new List<ColumnStackStory>();

	[CompilerGenerated]
	private ColumnRole j6GH1wImCdh;

	[CompilerGenerated]
	private double XviH1QS16Ir;

	[CompilerGenerated]
	private double Q7OH16lE7ZA;

	private static object ajMX67wNR2DW9NBhl0oQ;

	public XYZ Location
	{
		[CompilerGenerated]
		get
		{
			return ldtH1BHZGki;
		}
		[CompilerGenerated]
		set
		{
			ldtH1BHZGki = value;
		}
	}

	public List<Element> Columns
	{
		[CompilerGenerated]
		get
		{
			return oDkH1GcnwVN;
		}
		[CompilerGenerated]
		set
		{
			oDkH1GcnwVN = value;
		}
	}

	public List<ColumnStackStory> Stories
	{
		[CompilerGenerated]
		get
		{
			return TkbH1hFs5tT;
		}
		[CompilerGenerated]
		set
		{
			TkbH1hFs5tT = value;
		}
	}

	public ColumnRole Role
	{
		[CompilerGenerated]
		get
		{
			return j6GH1wImCdh;
		}
		[CompilerGenerated]
		set
		{
			j6GH1wImCdh = value;
		}
	}

	public double MinElevation
	{
		[CompilerGenerated]
		get
		{
			return XviH1QS16Ir;
		}
		[CompilerGenerated]
		private set
		{
			XviH1QS16Ir = value;
		}
	}

	public double MaxElevation
	{
		[CompilerGenerated]
		get
		{
			return Q7OH16lE7ZA;
		}
		[CompilerGenerated]
		private set
		{
			Q7OH16lE7ZA = value;
		}
	}

	public ColumnStack(Document document_1)
	{
		PvnH1vJ6rIP = document_1;
	}

	public void n7YH1RdFDFD(Element element_0)
	{
		Columns.Add(element_0);
	}

	public void KVlH1JyDRJn()
	{
		Columns = Columns.OrderBy((Element element_0) => (PvnH1vJ6rIP.GetElement(element_0.LevelId) as Level)?.Elevation ?? 0.0).ToList();
		Stories.Clear();
		double num = double.MaxValue;
		double num2 = double.MinValue;
		foreach (Element column in Columns)
		{
			Stories.Add(new ColumnStackStory(PvnH1vJ6rIP, column));
			BoundingBoxXYZ boundingBoxXYZ = column.get_BoundingBox((View)null);
			if (boundingBoxXYZ != null)
			{
				if (!(boundingBoxXYZ.Min.Z >= num))
				{
					num = boundingBoxXYZ.Min.Z;
				}
				if (boundingBoxXYZ.Max.Z > num2)
				{
					num2 = boundingBoxXYZ.Max.Z;
				}
				continue;
			}
			double num3 = (PvnH1vJ6rIP.GetElement(column.LevelId) as Level)?.Elevation ?? 0.0;
			if (num3 < num)
			{
				num = num3;
			}
			if (num3 > num2)
			{
				num2 = num3;
			}
		}
		MinElevation = ((num != double.MaxValue) ? num : 0.0);
		MaxElevation = ((num2 != double.MinValue) ? num2 : 0.0);
	}

	public bool M8CH1Ds7etB(ColumnStack columnStack_0)
	{
		if (Role == columnStack_0.Role)
		{
			if (columnStack_0.Stories.Count == Stories.Count)
			{
				int num = 0;
				while (true)
				{
					if (num >= Stories.Count)
					{
						return true;
					}
					if (!Stories[num].Sm3H1f9ZGCl(columnStack_0.Stories[num]))
					{
						break;
					}
					num++;
				}
				return false;
			}
			return false;
		}
		return false;
	}

	[CompilerGenerated]
	private double UA2H1b1HTjV(Element element_0)
	{
		return (PvnH1vJ6rIP.GetElement(element_0.LevelId) as Level)?.Elevation ?? 0.0;
	}

	internal static bool VhhuAiwNJAb79mdXFLcG()
	{
		return ajMX67wNR2DW9NBhl0oQ == null;
	}
}
