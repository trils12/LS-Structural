using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.ModelFromIFCLink;

public class IfcTypeMappingGroup : ObservableObject
{
	private NamedFamilyOption WT6lGcrm8oN;

	private ElementTypeOption c4rlGT4Owx9;

	private bool EN3lG3KVDN3 = true;

	[CompilerGenerated]
	private BuiltInCategory FHZlGZtQpST;

	[CompilerGenerated]
	private string oiVlGPpnumA;

	[CompilerGenerated]
	private int Bo1lGRxTEOn;

	[CompilerGenerated]
	private ObservableCollection<NamedFamilyOption> OxElGJP2aLn = new ObservableCollection<NamedFamilyOption>();

	[CompilerGenerated]
	private ObservableCollection<ElementTypeOption> AgvlGDX6O6S = new ObservableCollection<ElementTypeOption>();

	[CompilerGenerated]
	private List<IfcElementData> iLqlGb0aQRS = new List<IfcElementData>();

	[CompilerGenerated]
	private double lFvlGv9H5qh;

	[CompilerGenerated]
	private double hOflGB3mpgE;

	[CompilerGenerated]
	private double iMSlGGgk7GM;

	[CompilerGenerated]
	private double eE0lGhXetgx;

	[CompilerGenerated]
	private bool fGZlGw6Xx0Q;

	private static object lys5gZQQsQbsXbcVgrSn;

	public BuiltInCategory Category
	{
		[CompilerGenerated]
		get
		{
			return FHZlGZtQpST;
		}
		[CompilerGenerated]
		set
		{
			FHZlGZtQpST = value;
		}
	}

	public string CategoryName
	{
		get
		{
			if (Category == BuiltInCategory.OST_StructuralColumns || Category == BuiltInCategory.OST_Columns)
			{
				return "Cot";
			}
			if (Category != BuiltInCategory.OST_StructuralFraming)
			{
				return "San";
			}
			return "Dam";
		}
	}

	public string DimensionsString
	{
		[CompilerGenerated]
		get
		{
			return oiVlGPpnumA;
		}
		[CompilerGenerated]
		set
		{
			oiVlGPpnumA = value;
		}
	}

	public int Count
	{
		[CompilerGenerated]
		get
		{
			return Bo1lGRxTEOn;
		}
		[CompilerGenerated]
		set
		{
			Bo1lGRxTEOn = value;
		}
	}

	public ObservableCollection<NamedFamilyOption> AvailableFamilies
	{
		[CompilerGenerated]
		get
		{
			return OxElGJP2aLn;
		}
		[CompilerGenerated]
		set
		{
			OxElGJP2aLn = value;
		}
	}

	public ObservableCollection<ElementTypeOption> AvailableSymbols
	{
		[CompilerGenerated]
		get
		{
			return AgvlGDX6O6S;
		}
		[CompilerGenerated]
		set
		{
			AgvlGDX6O6S = value;
		}
	}

	public NamedFamilyOption SelectedFamily
	{
		get
		{
			return WT6lGcrm8oN;
		}
		set
		{
			if (WT6lGcrm8oN != value)
			{
				WT6lGcrm8oN = value;
				OnPropertyChanged("SelectedFamily");
				bidlGNnjynr();
			}
		}
	}

	public ElementTypeOption SelectedSymbol
	{
		get
		{
			return c4rlGT4Owx9;
		}
		set
		{
			if (c4rlGT4Owx9 != value)
			{
				c4rlGT4Owx9 = value;
				OnPropertyChanged("SelectedSymbol");
			}
		}
	}

	public bool IsMapped
	{
		get
		{
			return EN3lG3KVDN3;
		}
		set
		{
			EN3lG3KVDN3 = value;
			OnPropertyChanged("IsMapped");
		}
	}

	public List<IfcElementData> Elements
	{
		[CompilerGenerated]
		get
		{
			return iLqlGb0aQRS;
		}
		[CompilerGenerated]
		set
		{
			iLqlGb0aQRS = value;
		}
	}

	public double Width
	{
		[CompilerGenerated]
		get
		{
			return lFvlGv9H5qh;
		}
		[CompilerGenerated]
		set
		{
			lFvlGv9H5qh = value;
		}
	}

	public double Height
	{
		[CompilerGenerated]
		get
		{
			return hOflGB3mpgE;
		}
		[CompilerGenerated]
		set
		{
			hOflGB3mpgE = value;
		}
	}

	public double Thickness
	{
		[CompilerGenerated]
		get
		{
			return iMSlGGgk7GM;
		}
		[CompilerGenerated]
		set
		{
			iMSlGGgk7GM = value;
		}
	}

	public double Diameter
	{
		[CompilerGenerated]
		get
		{
			return eE0lGhXetgx;
		}
		[CompilerGenerated]
		set
		{
			eE0lGhXetgx = value;
		}
	}

	public bool IsRound
	{
		[CompilerGenerated]
		get
		{
			return fGZlGw6Xx0Q;
		}
		[CompilerGenerated]
		set
		{
			fGZlGw6Xx0Q = value;
		}
	}

	public void bidlGNnjynr()
	{
		AvailableSymbols.Clear();
		if (SelectedFamily == null)
		{
			return;
		}
		object sourceObject = SelectedFamily.SourceObject;
		if (!(sourceObject is Family family))
		{
			ElementType pqkJGeyoqhu = sourceObject as ElementType;
			if (pqkJGeyoqhu != null)
			{
				foreach (ElementType item in (from ElementType t in new FilteredElementCollector(pqkJGeyoqhu.Document).OfClass(pqkJGeyoqhu.GetType())
					where t.Category != null && t.Category.Id.bqynAg4Pog4() == pqkJGeyoqhu.Category.Id.bqynAg4Pog4()
					select t).ToList())
				{
					AvailableSymbols.Add(new ElementTypeOption
					{
						Name = item.Name,
						SourceType = item
					});
				}
			}
		}
		else
		{
			foreach (ElementId familySymbolId in family.GetFamilySymbolIds())
			{
				if (family.Document.GetElement(familySymbolId) is FamilySymbol familySymbol)
				{
					AvailableSymbols.Add(new ElementTypeOption
					{
						Name = familySymbol.Name,
						SourceType = familySymbol
					});
				}
			}
		}
		if (AvailableSymbols.Count > 0)
		{
			SelectedSymbol = AvailableSymbols[0];
		}
	}

	internal static bool E9YnOZQQHoqPHDAWSDQM()
	{
		return lys5gZQQsQbsXbcVgrSn == null;
	}
}
