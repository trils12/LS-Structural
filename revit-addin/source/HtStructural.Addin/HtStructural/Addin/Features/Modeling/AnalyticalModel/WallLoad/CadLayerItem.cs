using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.WallLoad;

public sealed class CadLayerItem : INotifyPropertyChanged
{
	private bool DlLnTh3Y8sr;

	[CompilerGenerated]
	private readonly string JvHnTwd8dHl;

	[CompilerGenerated]
	private readonly int j5qnTQkSgmr;

	private static object XGnpd2hK7OQKbl9wAwN8;

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return JvHnTwd8dHl;
		}
	}

	public int GeometryCount
	{
		[CompilerGenerated]
		get
		{
			return j5qnTQkSgmr;
		}
	}

	public string CountLabel => $"({GeometryCount})";

	public bool IsSelected
	{
		get
		{
			return DlLnTh3Y8sr;
		}
		set
		{
			if (DlLnTh3Y8sr != value)
			{
				DlLnTh3Y8sr = value;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("IsSelected"));
			}
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	public CadLayerItem(string string_1, int int_1 = 0)
	{
		JvHnTwd8dHl = string_1 ?? throw new ArgumentNullException("name");
		j5qnTQkSgmr = int_1;
	}

	public static List<CadLayerItem> SmAnTvHEsQd(Element element_0)
	{
		if (element_0 != null)
		{
			Document document_ = element_0.Document ?? throw new ArgumentNullException("Document");
			Dictionary<string, int> dictionary = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
			Options options = new Options
			{
				ComputeReferences = false,
				IncludeNonVisibleObjects = true,
				DetailLevel = ViewDetailLevel.Fine
			};
			GeometryElement geometryElement = element_0.get_Geometry(options);
			if (!(geometryElement == null))
			{
				yyDnTBoTAew(geometryElement, document_, dictionary);
				return dictionary.Select((KeyValuePair<string, int> kvp) => new CadLayerItem(kvp.Key, kvp.Value)).OrderBy((CadLayerItem item) => item.Name, StringComparer.OrdinalIgnoreCase).ToList();
			}
			return new List<CadLayerItem>();
		}
		throw new ArgumentNullException("instance");
	}

	private static void yyDnTBoTAew(GeometryElement geometryElement_0, Document document_0, IDictionary<string, int> idictionary_0)
	{
		foreach (GeometryObject item in geometryElement_0)
		{
			if (item is GeometryInstance geometryInstance)
			{
				GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
				if (instanceGeometry != null)
				{
					yyDnTBoTAew(instanceGeometry, document_0, idictionary_0);
				}
			}
			else if ((object)item != null)
			{
				GeometryObject geometryObject_ = item;
				string text = YMCnTGQechM(document_0, geometryObject_);
				if (!string.IsNullOrWhiteSpace(text))
				{
					idictionary_0.TryGetValue(text, out var value);
					idictionary_0[text] = value + 1;
				}
			}
		}
	}

	private static string? YMCnTGQechM(Document document_0, GeometryObject geometryObject_0)
	{
		ElementId graphicsStyleId = geometryObject_0.GraphicsStyleId;
		if (!(graphicsStyleId == ElementId.InvalidElementId))
		{
			if (!(document_0.GetElement(graphicsStyleId) is GraphicsStyle { GraphicsStyleCategory: not null } graphicsStyle))
			{
				return null;
			}
			return graphicsStyle.GraphicsStyleCategory.Name;
		}
		return null;
	}

	internal static bool XiS7aChKO4pFZtTmXNQd()
	{
		return XGnpd2hK7OQKbl9wAwN8 == null;
	}
}
