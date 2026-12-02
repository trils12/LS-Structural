using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Detailing.Section2DStudio.Models;

public class Section2DElementItem : ObservableObject
{
	private bool HE3CB5gBSEw = true;

	[CompilerGenerated]
	private Section2DCategory WrXCBuTcd8G;

	private FoundationSubType TWxCB1lCO0j;

	private string xjmCB7MF2d8 = "D1";

	private string XNnCBOKYfE7 = "Tầng 1";

	private string X36CBqPCpIS = "";

	private double saNCBguhJud = 300.0;

	private double xwhCBai5Ddb = 600.0;

	private double kZmCBK38Zfl = 4000.0;

	private double a8eCBEBthGl = 300.0;

	private double xU2CB4q6r80 = 300.0;

	private double ggaCBogvWc6 = 120.0;

	private double es5CBktFy7Y = 120.0;

	private double Nb5CBAjJjUi = 300.0;

	private double AkGCBFcthi0 = 200.0;

	private double vEPCBYRxX1M = 300.0;

	private double nS2CBdfgbAN = 400.0;

	private string yUrCBpPXuAG = "1";

	[CompilerGenerated]
	private List<ElementId> t7LCBtOX0RH = new List<ElementId>();

	[CompilerGenerated]
	private List<ElementId> VRyCBzbYyYx = new List<ElementId>();

	private Section2DRebarSpec uGVCGVmSmU2 = new Section2DRebarSpec();

	private string CaXCGn9bAmV = "Chưa tạo View";

	private static object j872gRwo1xmKT2ytMNpr;

	public bool IsSelected
	{
		get
		{
			return HE3CB5gBSEw;
		}
		set
		{
			HE3CB5gBSEw = value;
			OnPropertyChanged("IsSelected");
		}
	}

	public Section2DCategory Category
	{
		[CompilerGenerated]
		get
		{
			return WrXCBuTcd8G;
		}
		[CompilerGenerated]
		set
		{
			WrXCBuTcd8G = value;
		}
	}

	public FoundationSubType FoundationSubType
	{
		get
		{
			return TWxCB1lCO0j;
		}
		set
		{
			if (TWxCB1lCO0j != value)
			{
				TWxCB1lCO0j = value;
				OnPropertyChanged("FoundationSubType");
				OnPropertyChanged("IsIsolatedFooting");
				OnPropertyChanged("IsStripFooting");
				OnPropertyChanged("IsPileCapFooting");
				OnPropertyChanged("FoundationSubTypeDisplay");
				OnPropertyChanged("CategoryDisplay");
				OnPropertyChanged("SectionSizeText");
				OnPropertyChanged("RebarSummary");
			}
		}
	}

	public bool IsIsolatedFooting
	{
		get
		{
			return TWxCB1lCO0j == FoundationSubType.IsolatedFooting;
		}
		set
		{
			if (value)
			{
				FoundationSubType = FoundationSubType.IsolatedFooting;
			}
		}
	}

	public bool IsStripFooting
	{
		get
		{
			return TWxCB1lCO0j == FoundationSubType.StripFooting;
		}
		set
		{
			if (value)
			{
				FoundationSubType = FoundationSubType.StripFooting;
			}
		}
	}

	public bool IsPileCapFooting
	{
		get
		{
			return TWxCB1lCO0j == FoundationSubType.PileCapFooting;
		}
		set
		{
			if (value)
			{
				FoundationSubType = FoundationSubType.PileCapFooting;
			}
		}
	}

	public string FoundationSubTypeDisplay => TWxCB1lCO0j switch
	{
		FoundationSubType.StripFooting => "Móng Băng", 
		FoundationSubType.PileCapFooting => "Móng Cọc", 
		_ => "Móng Đơn", 
	};

	public string CategoryDisplay => Category switch
	{
		Section2DCategory.Foundation => FoundationSubTypeDisplay, 
		Section2DCategory.Beam => "Dầm", 
		Section2DCategory.Column => "Cột", 
		Section2DCategory.Wall => "Vách", 
		_ => "", 
	};

	public string Mark
	{
		get
		{
			return xjmCB7MF2d8;
		}
		set
		{
			xjmCB7MF2d8 = value ?? "";
			OnPropertyChanged("Mark");
			OnPropertyChanged("DisplayName");
		}
	}

	public string LevelName
	{
		get
		{
			return XNnCBOKYfE7;
		}
		set
		{
			XNnCBOKYfE7 = value ?? "";
			OnPropertyChanged("LevelName");
		}
	}

	public string TypeName
	{
		get
		{
			return X36CBqPCpIS;
		}
		set
		{
			X36CBqPCpIS = value ?? "";
			OnPropertyChanged("TypeName");
		}
	}

	public double WidthMm
	{
		get
		{
			return saNCBguhJud;
		}
		set
		{
			saNCBguhJud = Math.Max(100.0, value);
			OnPropertyChanged("WidthMm");
			OnPropertyChanged("SectionSizeText");
		}
	}

	public double HeightMm
	{
		get
		{
			return xwhCBai5Ddb;
		}
		set
		{
			xwhCBai5Ddb = Math.Max(100.0, value);
			OnPropertyChanged("HeightMm");
			OnPropertyChanged("SectionSizeText");
		}
	}

	public double LengthMm
	{
		get
		{
			return kZmCBK38Zfl;
		}
		set
		{
			kZmCBK38Zfl = Math.Max(200.0, value);
			OnPropertyChanged("LengthMm");
			OnPropertyChanged("SectionSizeText");
			OnPropertyChanged("ClearLengthMm");
		}
	}

	public double SupportLeftMm
	{
		get
		{
			return a8eCBEBthGl;
		}
		set
		{
			a8eCBEBthGl = Math.Max(0.0, Math.Min(2000.0, value));
			OnPropertyChanged("SupportLeftMm");
			OnPropertyChanged("ClearLengthMm");
		}
	}

	public double SupportRightMm
	{
		get
		{
			return xU2CB4q6r80;
		}
		set
		{
			xU2CB4q6r80 = Math.Max(0.0, Math.Min(2000.0, value));
			OnPropertyChanged("SupportRightMm");
			OnPropertyChanged("ClearLengthMm");
		}
	}

	public double ClearLengthMm => Math.Max(300.0, LengthMm - 0.5 * (SupportLeftMm + SupportRightMm));

	public double SlabLeftThickMm
	{
		get
		{
			return ggaCBogvWc6;
		}
		set
		{
			ggaCBogvWc6 = Math.Max(0.0, Math.Min(400.0, value));
			OnPropertyChanged("SlabLeftThickMm");
		}
	}

	public double SlabRightThickMm
	{
		get
		{
			return es5CBktFy7Y;
		}
		set
		{
			es5CBktFy7Y = Math.Max(0.0, Math.Min(400.0, value));
			OnPropertyChanged("SlabRightThickMm");
		}
	}

	public double BaseHeightH1Mm
	{
		get
		{
			return Nb5CBAjJjUi;
		}
		set
		{
			Nb5CBAjJjUi = Math.Max(100.0, value);
			OnPropertyChanged("BaseHeightH1Mm");
		}
	}

	public double ChamferHeightH2Mm
	{
		get
		{
			return AkGCBFcthi0;
		}
		set
		{
			AkGCBFcthi0 = Math.Max(0.0, value);
			OnPropertyChanged("ChamferHeightH2Mm");
		}
	}

	public double ColWidthMm
	{
		get
		{
			return vEPCBYRxX1M;
		}
		set
		{
			vEPCBYRxX1M = Math.Max(150.0, value);
			OnPropertyChanged("ColWidthMm");
		}
	}

	public double ColDepthMm
	{
		get
		{
			return nS2CBdfgbAN;
		}
		set
		{
			nS2CBdfgbAN = Math.Max(150.0, value);
			OnPropertyChanged("ColDepthMm");
		}
	}

	public string GridAxisName
	{
		get
		{
			return yUrCBpPXuAG;
		}
		set
		{
			yUrCBpPXuAG = value ?? "1";
			OnPropertyChanged("GridAxisName");
		}
	}

	public List<ElementId> ElementIds
	{
		[CompilerGenerated]
		get
		{
			return t7LCBtOX0RH;
		}
		[CompilerGenerated]
		set
		{
			t7LCBtOX0RH = value;
		}
	}

	public List<ElementId> CreatedViewIds
	{
		[CompilerGenerated]
		get
		{
			return VRyCBzbYyYx;
		}
		[CompilerGenerated]
		set
		{
			VRyCBzbYyYx = value;
		}
	}

	public int Count
	{
		get
		{
			if (ElementIds != null && ElementIds.Count > 0)
			{
				return ElementIds.Count;
			}
			return 1;
		}
	}

	public string SectionSizeText
	{
		get
		{
			switch (Category)
			{
			case Section2DCategory.Foundation:
				return $"{WidthMm:F0}x{LengthMm:F0}x{HeightMm:F0}";
			case Section2DCategory.Wall:
				return $"{WidthMm:F0}x{LengthMm:F0}";
			case Section2DCategory.Beam:
			case Section2DCategory.Column:
				return $"{WidthMm:F0}x{HeightMm:F0}";
			default:
				return $"{WidthMm:F0}x{HeightMm:F0}";
			}
		}
	}

	public string DisplayName => $"{Mark} ({SectionSizeText}) - {LevelName}";

	public Section2DRebarSpec RebarSpec
	{
		get
		{
			return uGVCGVmSmU2;
		}
		set
		{
			if (uGVCGVmSmU2 != null)
			{
				uGVCGVmSmU2.PropertyChanged -= eNZCB8XmXJm;
			}
			uGVCGVmSmU2 = value ?? new Section2DRebarSpec();
			uGVCGVmSmU2.PropertyChanged += eNZCB8XmXJm;
			OnPropertyChanged("RebarSpec");
			OnPropertyChanged("RebarSummary");
		}
	}

	public string RebarSummary
	{
		get
		{
			Section2DRebarSpec rebarSpec = RebarSpec;
			object obj;
			if (rebarSpec != null)
			{
				obj = rebarSpec.GetSummaryText(Category, FoundationSubType);
				if (obj != null)
				{
					goto IL_0029;
				}
			}
			else
			{
				obj = null;
			}
			obj = "";
			goto IL_0029;
			IL_0029:
			return (string)obj;
		}
	}

	public string StatusText
	{
		get
		{
			return CaXCGn9bAmV;
		}
		set
		{
			CaXCGn9bAmV = value ?? "";
			OnPropertyChanged("StatusText");
		}
	}

	public Section2DElementItem()
	{
		uGVCGVmSmU2.PropertyChanged += eNZCB8XmXJm;
	}

	private void eNZCB8XmXJm(object sender, PropertyChangedEventArgs e)
	{
		OnPropertyChanged("RebarSummary");
	}

	internal static bool mP6L2fwo7TQhb5YUGDhi()
	{
		return j872gRwo1xmKT2ytMNpr == null;
	}
}
