using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Parameter.CopyElementsFromLink;

using Parameter = Autodesk.Revit.DB.Parameter;

public class LinkElementItem
{
	[CompilerGenerated]
	private readonly Element YImHxZqaTCj;

	[CompilerGenerated]
	private readonly string qa7HxPU9tPE;

	[CompilerGenerated]
	private readonly string gf7HxR7jH1D;

	[CompilerGenerated]
	private readonly string KuEHxJjUF6H;

	internal static object JM5xR6wmIwWxMKVcjH98;

	public Element Element
	{
		[CompilerGenerated]
		get
		{
			return YImHxZqaTCj;
		}
	}

	public string Category
	{
		get
		{
			Category category = Element.Category;
			object obj;
			if (category != null)
			{
				obj = category.Name;
				if (obj != null)
				{
					goto IL_0023;
				}
			}
			else
			{
				obj = null;
			}
			obj = "Unknown";
			goto IL_0023;
			IL_0023:
			return (string)obj;
		}
	}

	public string FamilyAndType => Element.Name;

	public ElementId Id => Element.Id;

	public string B
	{
		[CompilerGenerated]
		get
		{
			return qa7HxPU9tPE;
		}
	}

	public string H
	{
		[CompilerGenerated]
		get
		{
			return gf7HxR7jH1D;
		}
	}

	public string Thickness
	{
		[CompilerGenerated]
		get
		{
			return KuEHxJjUF6H;
		}
	}

	public LinkElementItem(Element element_1)
	{
		YImHxZqaTCj = element_1;
		if (element_1.Category.Id.bqynAg4Pog4() != -2000032)
		{
			double? num = TZIHx3AbHaY(element_1, new string[5] { "b", "Width", "Base", "Rộng", "B" });
			double? num2 = TZIHx3AbHaY(element_1, new string[5] { "h", "Height", "Depth", "Cao", "H" });
			qa7HxPU9tPE = ((!num.HasValue) ? "" : Math.Round(UnitUtils.ConvertFromInternalUnits(num.Value, UnitTypeId.Millimeters)).ToString());
			gf7HxR7jH1D = (num2.HasValue ? Math.Round(UnitUtils.ConvertFromInternalUnits(num2.Value, UnitTypeId.Millimeters)).ToString() : "");
		}
		else
		{
			double? num3 = TZIHx3AbHaY(element_1, new string[5] { "Thickness", "Default Thickness", "Structure", "Chiều dày", "Dày" });
			KuEHxJjUF6H = ((!num3.HasValue) ? "" : Math.Round(UnitUtils.ConvertFromInternalUnits(num3.Value, UnitTypeId.Millimeters)).ToString());
		}
	}

	private double? TZIHx3AbHaY(Element element_1, string[] string_3)
	{
		foreach (string name in string_3)
		{
			Parameter parameter = element_1.LookupParameter(name);
			if (parameter == null)
			{
				parameter = element_1.get_Parameter(BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH);
			}
			if (parameter == null)
			{
				Element element = element_1.Document.GetElement(element_1.GetTypeId());
				if (element != null)
				{
					parameter = element.LookupParameter(name);
				}
			}
			if (parameter != null && parameter.StorageType == StorageType.Double)
			{
				return parameter.AsDouble();
			}
		}
		return null;
	}

	internal static bool qQ866gwmyEGj0pbFQxgy()
	{
		return JM5xR6wmIwWxMKVcjH98 == null;
	}
}
