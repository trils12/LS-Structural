using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Windows.Media;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Management.TagDesigner;

using Family = Autodesk.Revit.DB.Family;
using Parameter = Autodesk.Revit.DB.Parameter;

public class TagDesignerViewModel : INotifyPropertyChanged
{
	private readonly ExternalEvent T20LJF4gGCN;

	private readonly TagDesignerHandler cpyLJYqZb2p;

	private readonly Document PHiLJdUf32x;

	private TagLayoutModel Pn2LJpYT23O;

	private string U0WLJt1fQGG;

	private TagDesignerToolMode aI7LJzNwf2m;

	private TagGeometryItem gjFLDVBlgQS;

	private string iauLDnTfwnc = "San sang thiet ke Tag Family.";

	[CompilerGenerated]
	private readonly ObservableCollection<string> G9ILDsoxO4v = new ObservableCollection<string> { "Structural Framing", "Structural Columns", "Floors", "Walls", "Structural Foundations", "Structural Rebar" };

	[CompilerGenerated]
	private readonly ObservableCollection<string> LI2LDHfrObo = new ObservableCollection<string>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> tGmLDUoPHlx = new ObservableCollection<string>();

	private string NYuLDLeeZQ0;

	[CompilerGenerated]
	private readonly ObservableCollection<string> kZELDCIFMlI = new ObservableCollection<string>();

	[CompilerGenerated]
	private readonly ICommand R71LDih1YdX;

	[CompilerGenerated]
	private readonly ICommand THkLDeMjq0k;

	[CompilerGenerated]
	private readonly ICommand H7fLDluovjv;

	[CompilerGenerated]
	private readonly ICommand kpnLDMTWjcf;

	[CompilerGenerated]
	private readonly ICommand c7dLD9IAkQd;

	[CompilerGenerated]
	private readonly ICommand qsNLDxFn2na;

	[CompilerGenerated]
	private readonly ICommand G3LLDm32dDX;

	[CompilerGenerated]
	private readonly ICommand momLDjyly2m;

	[CompilerGenerated]
	private readonly ICommand aOcLDNq8NXe;

	internal static object Nl5qFcwy1YhonQIqVfGc;

	public ObservableCollection<string> Categories
	{
		[CompilerGenerated]
		get
		{
			return G9ILDsoxO4v;
		}
	}

	public ObservableCollection<string> AvailableParameters
	{
		[CompilerGenerated]
		get
		{
			return LI2LDHfrObo;
		}
	}

	public ObservableCollection<string> AvailableTagTypes
	{
		[CompilerGenerated]
		get
		{
			return tGmLDUoPHlx;
		}
	}

	public string SelectedTagType
	{
		get
		{
			return NYuLDLeeZQ0;
		}
		set
		{
			NYuLDLeeZQ0 = value;
			if (LayoutModel != null)
			{
				LayoutModel.SelectedTypeName = value ?? string.Empty;
			}
			BtyLJu4Ek5B("SelectedTagType");
		}
	}

	public bool HasTagTypes => AvailableTagTypes.Count > 0;

	public ObservableCollection<string> AvailableFonts
	{
		[CompilerGenerated]
		get
		{
			return kZELDCIFMlI;
		}
	}

	public TagLayoutModel LayoutModel
	{
		get
		{
			return Pn2LJpYT23O;
		}
		set
		{
			Pn2LJpYT23O = value;
			BtyLJu4Ek5B("LayoutModel");
		}
	}

	public string SelectedCategory
	{
		get
		{
			return U0WLJt1fQGG;
		}
		set
		{
			if (U0WLJt1fQGG != value)
			{
				U0WLJt1fQGG = value;
				BtyLJu4Ek5B("SelectedCategory");
				LibLJWOML1P();
				string targetBuiltInCategoryName = RhDLJSf1kV6(U0WLJt1fQGG);
				LayoutModel.TargetCategoryName = U0WLJt1fQGG;
				LayoutModel.TargetBuiltInCategoryName = targetBuiltInCategoryName;
				LayoutModel.FamilyName = "HT_Tag_" + U0WLJt1fQGG.Replace(" ", "");
				UDoLJIvBxDQ();
			}
		}
	}

	public TagDesignerToolMode ActiveTool
	{
		get
		{
			return aI7LJzNwf2m;
		}
		set
		{
			aI7LJzNwf2m = value;
			BtyLJu4Ek5B("ActiveTool");
			BtyLJu4Ek5B("IsSelectToolActive");
			BtyLJu4Ek5B("IsAddLabelToolActive");
			BtyLJu4Ek5B("IsDrawLineToolActive");
			BtyLJu4Ek5B("IsDrawRectToolActive");
			BtyLJu4Ek5B("IsDrawCircleToolActive");
		}
	}

	public bool IsSelectToolActive
	{
		get
		{
			return ActiveTool == TagDesignerToolMode.Select;
		}
		set
		{
			if (value)
			{
				ActiveTool = TagDesignerToolMode.Select;
			}
		}
	}

	public bool IsAddLabelToolActive
	{
		get
		{
			return ActiveTool == TagDesignerToolMode.AddLabel;
		}
		set
		{
			if (value)
			{
				ActiveTool = TagDesignerToolMode.AddLabel;
			}
		}
	}

	public bool IsDrawLineToolActive
	{
		get
		{
			return ActiveTool == TagDesignerToolMode.DrawLine;
		}
		set
		{
			if (value)
			{
				ActiveTool = TagDesignerToolMode.DrawLine;
			}
		}
	}

	public bool IsDrawRectToolActive
	{
		get
		{
			return ActiveTool == TagDesignerToolMode.DrawRectangle;
		}
		set
		{
			if (value)
			{
				ActiveTool = TagDesignerToolMode.DrawRectangle;
			}
		}
	}

	public bool IsDrawCircleToolActive
	{
		get
		{
			return ActiveTool == TagDesignerToolMode.DrawCircle;
		}
		set
		{
			if (value)
			{
				ActiveTool = TagDesignerToolMode.DrawCircle;
			}
		}
	}

	public TagGeometryItem SelectedItem
	{
		get
		{
			return gjFLDVBlgQS;
		}
		set
		{
			gjFLDVBlgQS = value;
			BtyLJu4Ek5B("SelectedItem");
			BtyLJu4Ek5B("IsLabelSelected");
			BtyLJu4Ek5B("IsLineSelected");
			BtyLJu4Ek5B("IsCircleSelected");
			BtyLJu4Ek5B("IsRectangleSelected");
			BtyLJu4Ek5B("SelectedTextItem");
			BtyLJu4Ek5B("SelectedLineItem");
			BtyLJu4Ek5B("SelectedCircleItem");
			BtyLJu4Ek5B("SelectedRectangleItem");
		}
	}

	public bool IsLabelSelected => SelectedItem is TagLabelItem;

	public bool IsLineSelected => SelectedItem is TagLineItem;

	public bool IsCircleSelected => SelectedItem is TagCircleItem;

	public bool IsRectangleSelected => SelectedItem is TagRectangleItem;

	public TagLabelItem SelectedTextItem => SelectedItem as TagLabelItem;

	public TagLineItem SelectedLineItem => SelectedItem as TagLineItem;

	public TagCircleItem SelectedCircleItem => SelectedItem as TagCircleItem;

	public TagRectangleItem SelectedRectangleItem => SelectedItem as TagRectangleItem;

	public string StatusMessage
	{
		get
		{
			return iauLDnTfwnc;
		}
		set
		{
			iauLDnTfwnc = value;
			BtyLJu4Ek5B("StatusMessage");
		}
	}

	public ICommand SelectToolCommand
	{
		[CompilerGenerated]
		get
		{
			return R71LDih1YdX;
		}
	}

	public ICommand AddLabelToolCommand
	{
		[CompilerGenerated]
		get
		{
			return THkLDeMjq0k;
		}
	}

	public ICommand DrawLineToolCommand
	{
		[CompilerGenerated]
		get
		{
			return H7fLDluovjv;
		}
	}

	public ICommand DrawRectangleToolCommand
	{
		[CompilerGenerated]
		get
		{
			return kpnLDMTWjcf;
		}
	}

	public ICommand DrawCircleToolCommand
	{
		[CompilerGenerated]
		get
		{
			return c7dLD9IAkQd;
		}
	}

	public ICommand DrawArcToolCommand
	{
		[CompilerGenerated]
		get
		{
			return qsNLDxFn2na;
		}
	}

	public ICommand DeleteSelectedCommand
	{
		[CompilerGenerated]
		get
		{
			return G3LLDm32dDX;
		}
	}

	public ICommand GenerateAndPlaceCommand
	{
		[CompilerGenerated]
		get
		{
			return momLDjyly2m;
		}
	}

	public ICommand OpenFamilyEditorCommand
	{
		[CompilerGenerated]
		get
		{
			return aOcLDNq8NXe;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public void UDoLJIvBxDQ()
	{
		string nYuLDLeeZQ = NYuLDLeeZQ0;
		AvailableTagTypes.Clear();
		if (PHiLJdUf32x != null && LayoutModel != null && !string.IsNullOrWhiteSpace(LayoutModel.FamilyName))
		{
			try
			{
				string wxcPDjZ8Ery = LayoutModel.FamilyName;
				Family family = new FilteredElementCollector(PHiLJdUf32x).OfClass(typeof(Family)).Cast<Family>().FirstOrDefault((Family f) => f.Name.Equals(wxcPDjZ8Ery, StringComparison.OrdinalIgnoreCase));
				if (family != null)
				{
					foreach (string item in (from elementId_0 in family.GetFamilySymbolIds()
						select PHiLJdUf32x.GetElement(elementId_0) as FamilySymbol into s
						where s != null
						select s.Name into n
						orderby n
						select n).ToList())
					{
						AvailableTagTypes.Add(item);
					}
				}
			}
			catch
			{
			}
		}
		BtyLJu4Ek5B("AvailableTagTypes");
		BtyLJu4Ek5B("HasTagTypes");
		SelectedTagType = ((nYuLDLeeZQ != null && AvailableTagTypes.Contains(nYuLDLeeZQ)) ? nYuLDLeeZQ : AvailableTagTypes.FirstOrDefault());
	}

	public TagDesignerViewModel(Document document_1, ExternalEvent externalEvent_1, TagDesignerHandler tagDesignerHandler_1)
	{
		PHiLJdUf32x = document_1;
		T20LJF4gGCN = externalEvent_1;
		cpyLJYqZb2p = tagDesignerHandler_1;
		U0WLJt1fQGG = "Structural Framing";
		Pn2LJpYT23O = TagLayoutModel.mXFLvGatKmb("Structural Framing", "OST_StructuralFramingTags");
		LibLJWOML1P();
		UDoLJIvBxDQ();
		IjXLJymZdDr();
		R71LDih1YdX = new RelayCommand((object object_1) =>
		{
			ActiveTool = TagDesignerToolMode.Select;
		});
		THkLDeMjq0k = new RelayCommand((object object_1) =>
		{
			ActiveTool = TagDesignerToolMode.AddLabel;
		});
		H7fLDluovjv = new RelayCommand((object object_1) =>
		{
			ActiveTool = TagDesignerToolMode.DrawLine;
		});
		kpnLDMTWjcf = new RelayCommand((object object_1) =>
		{
			ActiveTool = TagDesignerToolMode.DrawRectangle;
		});
		c7dLD9IAkQd = new RelayCommand((object object_1) =>
		{
			ActiveTool = TagDesignerToolMode.DrawCircle;
		});
		qsNLDxFn2na = new RelayCommand((object object_1) =>
		{
			ActiveTool = TagDesignerToolMode.DrawArc;
		});
		G3LLDm32dDX = new RelayCommand((object object_1) =>
		{
			List<TagGeometryItem> list = LayoutModel.GeometryItems.Where((TagGeometryItem i) => i.IsSelected).ToList();
			if (SelectedItem != null && !list.Contains(SelectedItem))
			{
				list.Add(SelectedItem);
			}
			if (list.Count != 0)
			{
				foreach (TagGeometryItem item in list)
				{
					LayoutModel.GeometryItems.Remove(item);
				}
				SelectedItem = null;
				StatusMessage = $"Đã xóa {list.Count} đối tượng.";
				BtyLJu4Ek5B("LayoutModel");
			}
		});
		momLDjyly2m = new RelayCommand((object object_1) =>
		{
			sKiLJ802L7X(bool_0: false);
		});
		aOcLDNq8NXe = new RelayCommand((object object_1) =>
		{
			sKiLJ802L7X(bool_0: true);
		});
	}

	private void IjXLJymZdDr()
	{
		AvailableFonts.Clear();
		List<string> list = new List<string> { "Arial", "Arial Narrow", "Tahoma", "Times New Roman", "Calibri", "Segoe UI", "Romans", "vnArial" };
		try
		{
			List<string> IQLPD97eQSf = (from n in (from f in Fonts.SystemFontFamilies
					select f.Source into n
					where !string.IsNullOrWhiteSpace(n)
					select n).Distinct()
				orderby n
				select n).ToList();
			foreach (string item in list.Where((string p) => IQLPD97eQSf.Contains(p)))
			{
				AvailableFonts.Add(item);
			}
			foreach (string item2 in IQLPD97eQSf.Where((string string_3) => !AvailableFonts.Contains(string_3)))
			{
				AvailableFonts.Add(item2);
			}
		}
		catch
		{
			foreach (string item3 in list)
			{
				AvailableFonts.Add(item3);
			}
		}
	}

	private string RhDLJSf1kV6(string string_3)
	{
		return string_3 switch
		{
			"Structural Framing" => "OST_StructuralFramingTags", 
			"Structural Columns" => "OST_StructuralColumnTags", 
			"Structural Rebar" => "OST_RebarTags", 
			"Floors" => "OST_FloorTags", 
			"Walls" => "OST_WallTags", 
			"Structural Foundations" => "OST_StructuralFoundationTags", 
			_ => "OST_GenericModelTags", 
		};
	}

	private void LibLJWOML1P()
	{
		AvailableParameters.Clear();
		HashSet<string> hashSet = new HashSet<string>();
		if (PHiLJdUf32x != null)
		{
			BuiltInCategory category = SelectedCategory switch
			{
				"Structural Columns" => BuiltInCategory.OST_StructuralColumns, 
				"Structural Framing" => BuiltInCategory.OST_StructuralFraming, 
				"Floors" => BuiltInCategory.OST_Floors, 
				"Walls" => BuiltInCategory.OST_Walls, 
				"Structural Rebar" => BuiltInCategory.OST_Rebar, 
				"Structural Foundations" => BuiltInCategory.OST_StructuralFoundation, 
				_ => BuiltInCategory.OST_GenericModel, 
			};
			Element element = new FilteredElementCollector(PHiLJdUf32x).OfCategory(category).WhereElementIsNotElementType().FirstOrDefault();
			if (element == null)
			{
				element = new FilteredElementCollector(PHiLJdUf32x).OfCategory(category).WhereElementIsElementType().FirstOrDefault();
			}
			if (element != null)
			{
				foreach (Parameter parameter3 in element.Parameters)
				{
					if (parameter3.Definition != null && !string.IsNullOrWhiteSpace(parameter3.Definition.Name))
					{
						hashSet.Add(parameter3.Definition.Name);
					}
				}
				Element element2 = PHiLJdUf32x.GetElement(element.GetTypeId());
				if (element2 != null)
				{
					foreach (Parameter parameter4 in element2.Parameters)
					{
						if (parameter4.Definition != null && !string.IsNullOrWhiteSpace(parameter4.Definition.Name))
						{
							hashSet.Add(parameter4.Definition.Name);
						}
					}
				}
			}
		}
		if (hashSet.Count == 0)
		{
			hashSet.Add("Mark");
			hashSet.Add("Type Name");
			hashSet.Add("Comments");
			hashSet.Add("Structural Material");
			hashSet.Add("Length");
			hashSet.Add("Volume");
		}
		foreach (string item in hashSet.OrderBy((string n) => n))
		{
			AvailableParameters.Add(item);
		}
	}

	private void sKiLJ802L7X(bool bool_0)
	{
		if (cpyLJYqZb2p == null || T20LJF4gGCN == null)
		{
			return;
		}
		StatusMessage = (bool_0 ? "Dang sinh Family va mo Family Editor de sua Label..." : "Dang khoi tao sinh Family Tag...");
		cpyLJYqZb2p.LayoutModel = LayoutModel;
		cpyLJYqZb2p.OpenFamilyEditorAfterCreate = bool_0;
		cpyLJYqZb2p.OnCompleted = (bool flag, string string_3) =>
		{
			StatusMessage = string_3;
			if (flag)
			{
				UDoLJIvBxDQ();
			}
		};
		T20LJF4gGCN.Raise();
	}

	public void xsOLJ5IpBK5()
	{
		BtyLJu4Ek5B("SelectedItem");
		BtyLJu4Ek5B("SelectedTextItem");
		BtyLJu4Ek5B("SelectedLineItem");
		BtyLJu4Ek5B("SelectedCircleItem");
		BtyLJu4Ek5B("SelectedRectangleItem");
	}

	protected void BtyLJu4Ek5B([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	[CompilerGenerated]
	private FamilySymbol h7sLJ1XIKSl(ElementId elementId_0)
	{
		return PHiLJdUf32x.GetElement(elementId_0) as FamilySymbol;
	}

	[CompilerGenerated]
	private void asvLJ7v3tHJ(object object_1)
	{
		ActiveTool = TagDesignerToolMode.Select;
	}

	[CompilerGenerated]
	private void WEaLJOrAgFD(object object_1)
	{
		ActiveTool = TagDesignerToolMode.AddLabel;
	}

	[CompilerGenerated]
	private void eutLJqrnBTp(object object_1)
	{
		ActiveTool = TagDesignerToolMode.DrawLine;
	}

	[CompilerGenerated]
	private void P6QLJgrHS5R(object object_1)
	{
		ActiveTool = TagDesignerToolMode.DrawRectangle;
	}

	[CompilerGenerated]
	private void igOLJaL2LJa(object object_1)
	{
		ActiveTool = TagDesignerToolMode.DrawCircle;
	}

	[CompilerGenerated]
	private void vZeLJK8LTUx(object object_1)
	{
		ActiveTool = TagDesignerToolMode.DrawArc;
	}

	[CompilerGenerated]
	private void eiVLJEB4VAB(object object_1)
	{
		List<TagGeometryItem> list = LayoutModel.GeometryItems.Where((TagGeometryItem i) => i.IsSelected).ToList();
		if (SelectedItem != null && !list.Contains(SelectedItem))
		{
			list.Add(SelectedItem);
		}
		if (list.Count == 0)
		{
			return;
		}
		foreach (TagGeometryItem item in list)
		{
			LayoutModel.GeometryItems.Remove(item);
		}
		SelectedItem = null;
		StatusMessage = $"Đã xóa {list.Count} đối tượng.";
		BtyLJu4Ek5B("LayoutModel");
	}

	[CompilerGenerated]
	private void Cf1LJ4Z0Ygh(object object_1)
	{
		sKiLJ802L7X(bool_0: false);
	}

	[CompilerGenerated]
	private void kNiLJoND0op(object object_1)
	{
		sKiLJ802L7X(bool_0: true);
	}

	[CompilerGenerated]
	private bool OOXLJk2FwhA(string string_3)
	{
		return !AvailableFonts.Contains(string_3);
	}

	[CompilerGenerated]
	private void o97LJAMVtJ8(bool bool_0, string string_3)
	{
		StatusMessage = string_3;
		if (bool_0)
		{
			UDoLJIvBxDQ();
		}
	}

	internal static bool aoEm8Nwy7DL6i72VnbnN()
	{
		return Nl5qFcwy1YhonQIqVfGc == null;
	}
}
