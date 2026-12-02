using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.SplitByLevel;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public sealed class DependentElementSnapshot
{
	[CompilerGenerated]
	private readonly Dictionary<int, int> yDolbTsVsLN = new Dictionary<int, int>();

	[CompilerGenerated]
	private readonly Dictionary<int, int> sPulb3pMmL0 = new Dictionary<int, int>();

	[CompilerGenerated]
	private readonly Dictionary<int, int> Bo0lbZd6kff = new Dictionary<int, int>();

	public static readonly DependentElementSnapshot KlmlbP8kXyB;

	internal static object AXvc7yQwMUB7Yuock0Y9;

	public Dictionary<int, int> Rebar
	{
		[CompilerGenerated]
		get
		{
			return yDolbTsVsLN;
		}
	}

	public Dictionary<int, int> Tags
	{
		[CompilerGenerated]
		get
		{
			return sPulb3pMmL0;
		}
	}

	public Dictionary<int, int> Dimensions
	{
		[CompilerGenerated]
		get
		{
			return Bo0lbZd6kff;
		}
	}

	private static void Q54lbxirwuA(Dictionary<int, int> dictionary_3, ElementId elementId_0)
	{
		if (!(elementId_0 == null) && !(elementId_0 == ElementId.InvalidElementId))
		{
			int key = elementId_0.bqynAg4Pog4();
			dictionary_3.TryGetValue(key, out var value);
			dictionary_3[key] = value + 1;
		}
	}

	public int TN5lbmKd1AH(int int_0)
	{
		Rebar.TryGetValue(int_0, out var value);
		return value;
	}

	public int wnKlbjX4qIq(int int_0)
	{
		Tags.TryGetValue(int_0, out var value);
		return value;
	}

	public int zPmlbNvHohH(int int_0)
	{
		Dimensions.TryGetValue(int_0, out var value);
		return value;
	}

	public static DependentElementSnapshot rOvlbc3Khap(Document document_0, bool bool_0, bool bool_1)
	{
		DependentElementSnapshot dependentElementSnapshot2 = new DependentElementSnapshot();
		if (document_0 == null)
		{
			return dependentElementSnapshot2;
		}
		if (bool_0)
		{
			foreach (Element item in new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_Rebar).WhereElementIsNotElementType())
			{
				try
				{
					if (item is Rebar rebar)
					{
						Q54lbxirwuA(dependentElementSnapshot2.Rebar, rebar.GetHostId());
					}
					else if (!(item is RebarInSystem rebarInSystem))
					{
						if (!(item is AreaReinforcement areaReinforcement))
						{
							if (item is PathReinforcement pathReinforcement)
							{
								Q54lbxirwuA(dependentElementSnapshot2.Rebar, pathReinforcement.GetHostId());
							}
						}
						else
						{
							Q54lbxirwuA(dependentElementSnapshot2.Rebar, areaReinforcement.GetHostId());
						}
					}
					else
					{
						Q54lbxirwuA(dependentElementSnapshot2.Rebar, rebarInSystem.GetHostId());
					}
				}
				catch
				{
				}
			}
			foreach (Element item2 in new FilteredElementCollector(document_0).OfClass(typeof(IndependentTag)))
			{
				if (!(item2 is IndependentTag independentTag))
				{
					continue;
				}
				try
				{
					foreach (ElementId taggedLocalElementId in independentTag.GetTaggedLocalElementIds())
					{
						Q54lbxirwuA(dependentElementSnapshot2.Tags, taggedLocalElementId);
					}
				}
				catch
				{
				}
			}
		}
		if (bool_1)
		{
			foreach (Element item3 in new FilteredElementCollector(document_0).OfClass(typeof(Dimension)))
			{
				if (!(item3 is Dimension dimension))
				{
					continue;
				}
				try
				{
					ReferenceArray references = dimension.References;
					if (references == null)
					{
						continue;
					}
					foreach (Reference item4 in references)
					{
						if (item4 != null)
						{
							Q54lbxirwuA(dependentElementSnapshot2.Dimensions, item4.ElementId);
						}
					}
				}
				catch
				{
				}
			}
		}
		return dependentElementSnapshot2;
	}

	static DependentElementSnapshot()
	{
		KlmlbP8kXyB = new DependentElementSnapshot();
	}

	internal static bool Qv1VblQw9dxrVYvVhrWw()
	{
		return AXvc7yQwMUB7Yuock0Y9 == null;
	}
}
