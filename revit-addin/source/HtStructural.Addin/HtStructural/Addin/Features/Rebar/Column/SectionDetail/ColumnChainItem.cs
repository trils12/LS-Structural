using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Column.SectionDetail;

using Parameter = Autodesk.Revit.DB.Parameter;

public class ColumnChainItem : ObservableObject
{
	[CompilerGenerated]
	private readonly List<FamilyInstance> k8tChTaVxxi;

	[CompilerGenerated]
	private readonly string k5LCh3hCbhu;

	[CompilerGenerated]
	private readonly int fluChZW8n0I;

	[CompilerGenerated]
	private readonly string ObiChP3tSxT;

	private ColumnLongitudinalDirection GmhChRKM1Bm;

	private static object Tv1h6GwkHrtnup9m0Gce;

	public List<FamilyInstance> Chain
	{
		[CompilerGenerated]
		get
		{
			return k8tChTaVxxi;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return k5LCh3hCbhu;
		}
	}

	public int Count
	{
		[CompilerGenerated]
		get
		{
			return fluChZW8n0I;
		}
	}

	public string Levels
	{
		[CompilerGenerated]
		get
		{
			return ObiChP3tSxT;
		}
	}

	public ColumnLongitudinalDirection Direction
	{
		get
		{
			return GmhChRKM1Bm;
		}
		set
		{
			GmhChRKM1Bm = value;
			OnPropertyChanged("Direction");
		}
	}

	public ColumnChainItem(List<FamilyInstance> list_1, Document document_0)
	{
		ColumnChainItem qkfRCXbLyBq = this;
		k8tChTaVxxi = list_1;
		fluChZW8n0I = list_1.Count;
		FamilyInstance familyInstance = list_1.OrderBy((FamilyInstance c) => qkfRCXbLyBq.YVLChcsrBGV(c, document_0)).FirstOrDefault();
		FamilyInstance familyInstance2 = list_1.OrderByDescending((FamilyInstance c) => qkfRCXbLyBq.YVLChcsrBGV(c, document_0)).FirstOrDefault();
		object obj;
		if (familyInstance != null)
		{
			Parameter parameter = ((Element)familyInstance).get_Parameter(BuiltInParameter.DOOR_NUMBER);
			if (parameter != null)
			{
				obj = parameter.AsString();
				if (obj != null)
				{
					goto IL_007a;
				}
			}
			else
			{
				obj = null;
			}
		}
		else
		{
			obj = null;
		}
		if (familyInstance != null)
		{
			Parameter parameter2 = ((Element)familyInstance).get_Parameter(BuiltInParameter.DOOR_NUMBER);
			if (parameter2 != null)
			{
				obj = parameter2.AsString();
				if (obj != null)
				{
					goto IL_007a;
				}
			}
			else
			{
				obj = null;
			}
		}
		else
		{
			obj = null;
		}
		obj = "Unmarked";
		goto IL_007a;
		IL_007a:
		string text = (string)obj;
		k5LCh3hCbhu = text;
		Element element = document_0.GetElement(familyInstance.LevelId);
		object obj2;
		if (element != null)
		{
			obj2 = element.Name;
			if (obj2 != null)
			{
				goto IL_009e;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = "?";
		goto IL_009e;
		IL_0105:
		object obj3;
		string text2 = (string)obj3;
		string text3;
		ObiChP3tSxT = text3 + " -> " + text2;
		return;
		IL_009e:
		text3 = (string)obj2;
		Element element2 = document_0.GetElement(familyInstance2.LevelId);
		if (element2 != null)
		{
			obj3 = element2.Name;
			if (obj3 != null)
			{
				goto IL_0105;
			}
		}
		else
		{
			obj3 = null;
		}
		obj3 = "?";
		goto IL_0105;
	}

	private double YVLChcsrBGV(FamilyInstance familyInstance_0, Document document_0)
	{
		if (familyInstance_0.LevelId != ElementId.InvalidElementId && document_0.GetElement(familyInstance_0.LevelId) is Level level)
		{
			double num = ((Element)familyInstance_0).get_Parameter(BuiltInParameter.FAMILY_BASE_LEVEL_OFFSET_PARAM)?.AsDouble() ?? 0.0;
			return level.Elevation + num;
		}
		return 0.0;
	}

	internal static bool hoYS2uwkUG7aNbPg5Zim()
	{
		return Tv1h6GwkHrtnup9m0Gce == null;
	}
}
