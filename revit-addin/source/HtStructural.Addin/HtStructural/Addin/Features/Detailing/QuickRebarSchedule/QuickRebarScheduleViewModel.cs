using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Detailing.QuickRebarSchedule;

using Parameter = Autodesk.Revit.DB.Parameter;
using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public class QuickRebarScheduleViewModel : ObservableObject
{
	private string d9ECcNw3KKk = "M";

	private string QmnCccpbXG0 = "TẦNG 1";

	private string ruQCcT0B9aT;

	private string iJyCc3enslc;

	private int f6mCcZi8vLf = 30;

	private double oniCcP6nMSJ = 11.7;

	private bool moFCcRaQQup = true;

	private bool Si9CcJF6D4L;

	private string B3mCcDLKOfe = "5.0";

	private bool VvPCcbPnfrm = true;

	private bool n7yCcv2xUlP;

	private bool YblCcBqjhtJ = true;

	private bool UhBCcGBCfOx = true;

	[CompilerGenerated]
	private QuickRebarActionType UaYCchCZ1RN;

	[CompilerGenerated]
	private ObservableCollection<ScheduleCategoryItem> vKVCcwsPNqX;

	[CompilerGenerated]
	private ObservableCollection<ScheduleTemplateItem> XX3CcQxImZR;

	[CompilerGenerated]
	private ObservableCollection<SheetItem> lmICc6UvBmj;

	[CompilerGenerated]
	private ObservableCollection<ScheduleFieldItem> KOTCcrNIBsl;

	private ScheduleFieldItem h79CcXTnp1e;

	[CompilerGenerated]
	private ObservableCollection<TextStyleItem> nlqCc07r4AV;

	[CompilerGenerated]
	private ObservableCollection<TextStyleItem> P49Cc2kjFyG;

	private TextStyleItem tWVCcfn0wiZ;

	private TextStyleItem n0WCcIvARJs;

	private SheetItem rRHCcy110kg;

	private ObservableCollection<ScheduleColumnWidth> Kk8CcStR7tO;

	private double pPsCcWcHDbC = 25.0;

	private ScheduleTemplateItem qqXCc8FXapj;

	private ScheduleCategoryItem F7oCc54xIu8;

	private bool GI1CcuTlDG5 = true;

	private string amJCc1nunpD = "HT Mẫu Bảng Thống Kê Thép";

	[CompilerGenerated]
	private ObservableCollection<ScheduleFontStyle> S1RCc76Cf7J;

	private ScheduleFontStyle nS8CcOh7ke8;

	private ScheduleFontStyle tEuCcqrtEwX;

	[CompilerGenerated]
	private ScheduleColorItem qGqCcgoIj1y = new ScheduleColorItem(220, 220, 220);

	[CompilerGenerated]
	private ScheduleColorItem TpNCcarnJsE = new ScheduleColorItem(0, 0, 0);

	[CompilerGenerated]
	private ScheduleColorItem r5LCcKNectP = new ScheduleColorItem(0, 0, 0);

	[CompilerGenerated]
	private RelayCommand rtfCcEh2dEG;

	[CompilerGenerated]
	private RelayCommand GZRCc4bZoAF;

	[CompilerGenerated]
	private RelayCommand fd0CcoNubLH;

	[CompilerGenerated]
	private RelayCommand QKFCckPMHwT;

	[CompilerGenerated]
	private RelayCommand DZWCcAki4Fe;

	private Document YsCCcF9kXfN;

	internal static object EvlGTewKFAQ6oF635YaA;

	public string ElementPrefix
	{
		get
		{
			return d9ECcNw3KKk;
		}
		set
		{
			d9ECcNw3KKk = value;
			OnPropertyChanged("ElementPrefix");
		}
	}

	public string ScheduleNameSuffix
	{
		get
		{
			return QmnCccpbXG0;
		}
		set
		{
			QmnCccpbXG0 = value;
			OnPropertyChanged("ScheduleNameSuffix");
			hl2CcecvlFe();
		}
	}

	public string DetailScheduleName
	{
		get
		{
			return ruQCcT0B9aT;
		}
		set
		{
			ruQCcT0B9aT = value;
			OnPropertyChanged("DetailScheduleName");
		}
	}

	public string SummaryScheduleName
	{
		get
		{
			return iJyCc3enslc;
		}
		set
		{
			iJyCc3enslc = value;
			OnPropertyChanged("SummaryScheduleName");
		}
	}

	public int LapSpliceRatio
	{
		get
		{
			return f6mCcZi8vLf;
		}
		set
		{
			f6mCcZi8vLf = value;
			OnPropertyChanged("LapSpliceRatio");
		}
	}

	public double StandardLength
	{
		get
		{
			return oniCcP6nMSJ;
		}
		set
		{
			oniCcP6nMSJ = value;
			OnPropertyChanged("StandardLength");
		}
	}

	public bool IsAutoUpdate
	{
		get
		{
			return moFCcRaQQup;
		}
		set
		{
			moFCcRaQQup = value;
			OnPropertyChanged("IsAutoUpdate");
		}
	}

	public bool UseSegmentSumLength
	{
		get
		{
			return Si9CcJF6D4L;
		}
		set
		{
			Si9CcJF6D4L = value;
			OnPropertyChanged("UseSegmentSumLength");
			OnPropertyChanged("UseBuiltInLength");
		}
	}

	public bool UseBuiltInLength
	{
		get
		{
			return !Si9CcJF6D4L;
		}
		set
		{
			Si9CcJF6D4L = !value;
			OnPropertyChanged("UseBuiltInLength");
			OnPropertyChanged("UseSegmentSumLength");
		}
	}

	public string RoundingLengthStr
	{
		get
		{
			return B3mCcDLKOfe;
		}
		set
		{
			B3mCcDLKOfe = value;
			OnPropertyChanged("RoundingLengthStr");
			OnPropertyChanged("RoundingLength");
		}
	}

	public double RoundingLength
	{
		get
		{
			if (double.TryParse(B3mCcDLKOfe.Replace(",", "."), NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
			{
				return result;
			}
			return 5.0;
		}
	}

	public bool IsCreateSchedule
	{
		get
		{
			return VvPCcbPnfrm;
		}
		set
		{
			VvPCcbPnfrm = value;
			OnPropertyChanged("IsCreateSchedule");
		}
	}

	public bool IsCreateSummaryTable
	{
		get
		{
			return n7yCcv2xUlP;
		}
		set
		{
			n7yCcv2xUlP = value;
			OnPropertyChanged("IsCreateSummaryTable");
		}
	}

	public bool IsHideEmptyDiameterColumns
	{
		get
		{
			return YblCcBqjhtJ;
		}
		set
		{
			YblCcBqjhtJ = value;
			OnPropertyChanged("IsHideEmptyDiameterColumns");
		}
	}

	public bool UseBendingDetail
	{
		get
		{
			return UhBCcGBCfOx;
		}
		set
		{
			UhBCcGBCfOx = value;
			OnPropertyChanged("UseBendingDetail");
		}
	}

	public QuickRebarActionType CurrentAction
	{
		[CompilerGenerated]
		get
		{
			return UaYCchCZ1RN;
		}
		[CompilerGenerated]
		set
		{
			UaYCchCZ1RN = value;
		}
	}

	public ObservableCollection<ScheduleCategoryItem> Categories
	{
		[CompilerGenerated]
		get
		{
			return vKVCcwsPNqX;
		}
		[CompilerGenerated]
		set
		{
			vKVCcwsPNqX = value;
		}
	}

	public ObservableCollection<ScheduleTemplateItem> ExistingSchedules
	{
		[CompilerGenerated]
		get
		{
			return XX3CcQxImZR;
		}
		[CompilerGenerated]
		set
		{
			XX3CcQxImZR = value;
		}
	}

	public ObservableCollection<SheetItem> Sheets
	{
		[CompilerGenerated]
		get
		{
			return lmICc6UvBmj;
		}
		[CompilerGenerated]
		set
		{
			lmICc6UvBmj = value;
		}
	}

	public ObservableCollection<ScheduleFieldItem> BendingDetailFields
	{
		[CompilerGenerated]
		get
		{
			return KOTCcrNIBsl;
		}
		[CompilerGenerated]
		set
		{
			KOTCcrNIBsl = value;
		}
	}

	public ScheduleFieldItem SelectedBendingDetailField
	{
		get
		{
			return h79CcXTnp1e;
		}
		set
		{
			h79CcXTnp1e = value;
			OnPropertyChanged("SelectedBendingDetailField");
		}
	}

	public ObservableCollection<TextStyleItem> AvailableBendingLineStyles
	{
		[CompilerGenerated]
		get
		{
			return nlqCc07r4AV;
		}
		[CompilerGenerated]
		set
		{
			nlqCc07r4AV = value;
		}
	}

	public ObservableCollection<TextStyleItem> AvailableBendingDimStyles
	{
		[CompilerGenerated]
		get
		{
			return P49Cc2kjFyG;
		}
		[CompilerGenerated]
		set
		{
			P49Cc2kjFyG = value;
		}
	}

	public TextStyleItem SelectedBendingLineStyle
	{
		get
		{
			return tWVCcfn0wiZ;
		}
		set
		{
			tWVCcfn0wiZ = value;
			OnPropertyChanged("SelectedBendingLineStyle");
		}
	}

	public TextStyleItem SelectedBendingDimStyle
	{
		get
		{
			return n0WCcIvARJs;
		}
		set
		{
			n0WCcIvARJs = value;
			OnPropertyChanged("SelectedBendingDimStyle");
		}
	}

	public SheetItem SelectedSheet
	{
		get
		{
			return rRHCcy110kg;
		}
		set
		{
			rRHCcy110kg = value;
			OnPropertyChanged("SelectedSheet");
		}
	}

	public ObservableCollection<ScheduleColumnWidth> ColumnsConfig
	{
		get
		{
			return Kk8CcStR7tO;
		}
		set
		{
			Kk8CcStR7tO = value;
			OnPropertyChanged("ColumnsConfig");
		}
	}

	public double ImageRowHeightMm
	{
		get
		{
			return pPsCcWcHDbC;
		}
		set
		{
			pPsCcWcHDbC = value;
			OnPropertyChanged("ImageRowHeightMm");
		}
	}

	public ScheduleTemplateItem SelectedSchedule
	{
		get
		{
			return qqXCc8FXapj;
		}
		set
		{
			qqXCc8FXapj = value;
			OnPropertyChanged("SelectedSchedule");
			if (qqXCc8FXapj != null)
			{
				KvNCcjKOTo4(qqXCc8FXapj.Schedule);
			}
		}
	}

	public ScheduleCategoryItem SelectedCategory
	{
		get
		{
			return F7oCc54xIu8;
		}
		set
		{
			F7oCc54xIu8 = value;
			OnPropertyChanged("SelectedCategory");
			hl2CcecvlFe();
		}
	}

	public bool CreateViewTemplate
	{
		get
		{
			return GI1CcuTlDG5;
		}
		set
		{
			GI1CcuTlDG5 = value;
			OnPropertyChanged("CreateViewTemplate");
		}
	}

	public string TemplateName
	{
		get
		{
			return amJCc1nunpD;
		}
		set
		{
			amJCc1nunpD = value;
			OnPropertyChanged("TemplateName");
		}
	}

	public ObservableCollection<ScheduleFontStyle> AvailableTextStyles
	{
		[CompilerGenerated]
		get
		{
			return S1RCc76Cf7J;
		}
		[CompilerGenerated]
		set
		{
			S1RCc76Cf7J = value;
		}
	}

	public ScheduleFontStyle SelectedHeaderTextStyle
	{
		get
		{
			return nS8CcOh7ke8;
		}
		set
		{
			nS8CcOh7ke8 = value;
			OnPropertyChanged("SelectedHeaderTextStyle");
		}
	}

	public ScheduleFontStyle SelectedBodyTextStyle
	{
		get
		{
			return tEuCcqrtEwX;
		}
		set
		{
			tEuCcqrtEwX = value;
			OnPropertyChanged("SelectedBodyTextStyle");
		}
	}

	public ScheduleColorItem HeaderBgColor
	{
		[CompilerGenerated]
		get
		{
			return qGqCcgoIj1y;
		}
		[CompilerGenerated]
		set
		{
			qGqCcgoIj1y = value;
		}
	}

	public ScheduleColorItem HeaderTextColor
	{
		[CompilerGenerated]
		get
		{
			return TpNCcarnJsE;
		}
		[CompilerGenerated]
		set
		{
			TpNCcarnJsE = value;
		}
	}

	public ScheduleColorItem BodyTextColor
	{
		[CompilerGenerated]
		get
		{
			return r5LCcKNectP;
		}
		[CompilerGenerated]
		set
		{
			r5LCcKNectP = value;
		}
	}

	public RelayCommand CreateCommand
	{
		[CompilerGenerated]
		get
		{
			return rtfCcEh2dEG;
		}
		[CompilerGenerated]
		set
		{
			rtfCcEh2dEG = value;
		}
	}

	public RelayCommand UpdateParametersCommand
	{
		[CompilerGenerated]
		get
		{
			return GZRCc4bZoAF;
		}
		[CompilerGenerated]
		set
		{
			GZRCc4bZoAF = value;
		}
	}

	public RelayCommand UpdateScheduleSizeCommand
	{
		[CompilerGenerated]
		get
		{
			return fd0CcoNubLH;
		}
		[CompilerGenerated]
		set
		{
			fd0CcoNubLH = value;
		}
	}

	public RelayCommand CancelCommand
	{
		[CompilerGenerated]
		get
		{
			return QKFCckPMHwT;
		}
		[CompilerGenerated]
		set
		{
			QKFCckPMHwT = value;
		}
	}

	public RelayCommand SaveConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return DZWCcAki4Fe;
		}
		[CompilerGenerated]
		set
		{
			DZWCcAki4Fe = value;
		}
	}

	private void hl2CcecvlFe()
	{
		string text = "THÉP";
		if (F7oCc54xIu8 != null)
		{
			string text2 = F7oCc54xIu8.Name.ToUpperInvariant();
			if (text2.Contains("FRAMING") || text2.Contains("DAM") || text2.Contains("DẦM"))
			{
				text = "THÉP DẦM";
			}
			else if (text2.Contains("FOUNDATION") || text2.Contains("MONG") || text2.Contains("MÓNG"))
			{
				text = "THÉP MÓNG";
			}
			else if (text2.Contains("COLUMN") || text2.Contains("COT") || text2.Contains("CỘT"))
			{
				text = "THÉP CỘT";
			}
			else if (text2.Contains("FLOOR") || text2.Contains("SAN") || text2.Contains("SÀN"))
			{
				text = "THÉP SÀN";
			}
			else if (!text2.Contains("WALL") && !text2.Contains("VACH") && !text2.Contains("VÁCH"))
			{
				if (text2.Contains("GENERIC") || text2.Contains("CAU KIEN") || text2.Contains("CẤU KIỆN"))
				{
					text = "THÉP CẤU KIỆN CHUNG";
				}
			}
			else
			{
				text = "THÉP VÁCH";
			}
		}
		string text3 = QmnCccpbXG0?.Trim();
		string text4 = (string.IsNullOrEmpty(text3) ? text : (text + " - " + text3));
		DetailScheduleName = "HT.THỐNG KÊ " + text4;
		SummaryScheduleName = "RB.TỔNG HỢP " + text4;
	}

	public QuickRebarScheduleViewModel(Document document_1, Action action_0, Action action_1, Action action_2, Action action_3)
	{
		QuickRebarScheduleViewModel TfDRH8A5kpl = this;
		YsCCcF9kXfN = document_1;
		Categories = new ObservableCollection<ScheduleCategoryItem>
		{
			new ScheduleCategoryItem
			{
				Name = "Structural Foundations (Móng)",
				Category = BuiltInCategory.OST_StructuralFoundation
			},
			new ScheduleCategoryItem
			{
				Name = "Structural Framing (Dầm)",
				Category = BuiltInCategory.OST_StructuralFraming
			},
			new ScheduleCategoryItem
			{
				Name = "Structural Columns (Cột)",
				Category = BuiltInCategory.OST_StructuralColumns
			},
			new ScheduleCategoryItem
			{
				Name = "Floors (Sàn)",
				Category = BuiltInCategory.OST_Floors
			},
			new ScheduleCategoryItem
			{
				Name = "Walls (Vách)",
				Category = BuiltInCategory.OST_Walls
			},
			new ScheduleCategoryItem
			{
				Name = "Generic Models (Cấu kiện chung)",
				Category = BuiltInCategory.OST_GenericModel
			}
		};
		SelectedCategory = Categories[0];
		maNCcmqeJfy();
		WwxCcMgqqK4();
		qTICc9r0QKb();
		iiNCcxrtJdl();
		RxeCclmit1q();
		ColumnsConfig = new ObservableCollection<ScheduleColumnWidth>
		{
			new ScheduleColumnWidth
			{
				HeaderName = "SỐ CK",
				WidthMm = 15.0
			},
			new ScheduleColumnWidth
			{
				HeaderName = "SỐ HIỆU",
				WidthMm = 15.0
			},
			new ScheduleColumnWidth
			{
				HeaderName = "HÌNH DẠNG",
				WidthMm = 50.0
			},
			new ScheduleColumnWidth
			{
				HeaderName = "D (mm)",
				WidthMm = 15.0
			},
			new ScheduleColumnWidth
			{
				HeaderName = "S.LƯỢNG",
				WidthMm = 15.0
			},
			new ScheduleColumnWidth
			{
				HeaderName = "1 THANH (MM)",
				WidthMm = 20.0
			},
			new ScheduleColumnWidth
			{
				HeaderName = "DÀI TỔNG (M)",
				WidthMm = 20.0
			},
			new ScheduleColumnWidth
			{
				HeaderName = "1 C.KIỆN (Kg)",
				WidthMm = 20.0
			},
			new ScheduleColumnWidth
			{
				HeaderName = "TỔNG",
				WidthMm = 20.0
			}
		};
		CreateCommand = new RelayCommand((object o) =>
		{
			action_0?.Invoke();
		});
		UpdateParametersCommand = new RelayCommand((object o) =>
		{
			action_1?.Invoke();
		});
		UpdateScheduleSizeCommand = new RelayCommand((object o) =>
		{
			action_2?.Invoke();
		});
		CancelCommand = new RelayCommand((object o) =>
		{
			action_3?.Invoke();
		});
		SaveConfigCommand = new RelayCommand((object o) =>
		{
			QuickRebarScheduleConfigStorage.Save(TfDRH8A5kpl);
		});
		QuickRebarScheduleConfigStorage.Load(this);
	}

	private void RxeCclmit1q()
	{
		List<ScheduleFontStyle> list = new List<ScheduleFontStyle>();
		list.Add(new ScheduleFontStyle
		{
			DisplayName = "(Mặc định Revit)",
			FontName = null
		});
		try
		{
			foreach (TextNoteType item in (from TextNoteType t in new FilteredElementCollector(YsCCcF9kXfN).OfClass(typeof(TextNoteType))
				orderby t.Name
				select t).ToList())
			{
				try
				{
					Parameter parameter = ((Element)item).get_Parameter(BuiltInParameter.TEXT_FONT);
					object obj;
					if (parameter != null)
					{
						obj = parameter.AsString();
						if (obj != null)
						{
							goto IL_008c;
						}
					}
					else
					{
						obj = null;
					}
					obj = "";
					goto IL_008c;
					IL_008c:
					string fontName = (string)obj;
					double num = ((Element)item).get_Parameter(BuiltInParameter.TEXT_SIZE)?.AsDouble() ?? 0.0;
					double num2 = Math.Round(num * 25.4 / (1.0 / 12.0) / 25.4 * 304.8 / 304.8 * 25.4, 2);
					num2 = Math.Round(num * 304.8, 2);
					bool isBold = (((Element)item).get_Parameter(BuiltInParameter.TEXT_STYLE_BOLD)?.AsInteger() ?? 0) == 1;
					bool isItalic = (((Element)item).get_Parameter(BuiltInParameter.TEXT_STYLE_ITALIC)?.AsInteger() ?? 0) == 1;
					list.Add(new ScheduleFontStyle
					{
						DisplayName = item.Name,
						FontName = fontName,
						FontSizeMm = num2,
						IsBold = isBold,
						IsItalic = isItalic
					});
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
		AvailableTextStyles = new ObservableCollection<ScheduleFontStyle>(list);
		SelectedHeaderTextStyle = AvailableTextStyles[0];
		SelectedBodyTextStyle = AvailableTextStyles[0];
	}

	private void WwxCcMgqqK4()
	{
		List<ScheduleFieldItem> list = new List<ScheduleFieldItem>();
		list.Add(new ScheduleFieldItem
		{
			DisplayName = "(Không dùng)",
			FieldName = null
		});
		list.Add(new ScheduleFieldItem
		{
			DisplayName = "Bending Detail",
			FieldName = "Bending Detail"
		});
		list.Add(new ScheduleFieldItem
		{
			DisplayName = "Rebar Shape Image",
			FieldName = "Rebar Shape Image"
		});
		BendingDetailFields = new ObservableCollection<ScheduleFieldItem>(list);
		SelectedBendingDetailField = BendingDetailFields[1];
	}

	private void qTICc9r0QKb()
	{
		List<TextStyleItem> list = new List<TextStyleItem>();
		list.Add(new TextStyleItem
		{
			DisplayName = "(Mặc định)",
			StyleId = ElementId.InvalidElementId
		});
		List<TextStyleItem> list2 = new List<TextStyleItem>();
		list2.Add(new TextStyleItem
		{
			DisplayName = "(Mặc định)",
			StyleId = ElementId.InvalidElementId
		});
		try
		{
			Category category = YsCCcF9kXfN.Settings.Categories.get_Item(BuiltInCategory.OST_Lines);
			if (category != null)
			{
				List<TextStyleItem> list3 = new List<TextStyleItem>();
				foreach (Category subCategory in category.SubCategories)
				{
					if (subCategory.GetGraphicsStyle(GraphicsStyleType.Projection) != null)
					{
						list3.Add(new TextStyleItem
						{
							DisplayName = subCategory.Name,
							StyleId = subCategory.Id
						});
					}
				}
				list3.Sort((TextStyleItem a, TextStyleItem b) => string.Compare(a.DisplayName, b.DisplayName, StringComparison.OrdinalIgnoreCase));
				list.AddRange(list3);
			}
		}
		catch
		{
		}
		try
		{
			foreach (DimensionType item in from DimensionType d in new FilteredElementCollector(YsCCcF9kXfN).OfClass(typeof(DimensionType))
				orderby d.Name
				select d)
			{
				list2.Add(new TextStyleItem
				{
					DisplayName = item.Name,
					StyleId = item.Id
				});
			}
		}
		catch
		{
		}
		AvailableBendingLineStyles = new ObservableCollection<TextStyleItem>(list);
		AvailableBendingDimStyles = new ObservableCollection<TextStyleItem>(list2);
		SelectedBendingLineStyle = AvailableBendingLineStyles[0];
		SelectedBendingDimStyle = AvailableBendingDimStyles[0];
	}

	private void iiNCcxrtJdl()
	{
		try
		{
			List<SheetItem> list = (from ViewSheet s in new FilteredElementCollector(YsCCcF9kXfN).OfClass(typeof(ViewSheet))
				where !s.IsTemplate
				select new SheetItem
				{
					Name = s.SheetNumber + " - " + s.Name,
					Sheet = s
				} into s
				orderby s.Name
				select s).ToList();
			Sheets = new ObservableCollection<SheetItem>(list);
			Sheets.Insert(0, new SheetItem
			{
				Name = "(Không chèn vào Sheet)",
				Sheet = null
			});
			SelectedSheet = Sheets[0];
		}
		catch
		{
		}
	}

	private void maNCcmqeJfy()
	{
		try
		{
			List<ScheduleTemplateItem> list = (from ViewSchedule vs in new FilteredElementCollector(YsCCcF9kXfN).OfClass(typeof(ViewSchedule))
				where !vs.IsTemplate && vs.Definition.CategoryId.Value == -2009000L
				select new ScheduleTemplateItem
				{
					Name = vs.Name,
					Schedule = vs
				} into v
				orderby v.Name
				select v).ToList();
			ExistingSchedules = new ObservableCollection<ScheduleTemplateItem>(list);
		}
		catch
		{
		}
	}

	private void KvNCcjKOTo4(ViewSchedule viewSchedule_0)
	{
		try
		{
			ScheduleDefinition definition = viewSchedule_0.Definition;
			IList<ScheduleFieldId> fieldOrder = definition.GetFieldOrder();
			ObservableCollection<ScheduleColumnWidth> observableCollection = new ObservableCollection<ScheduleColumnWidth>();
			foreach (ScheduleFieldId item in fieldOrder)
			{
				ScheduleField field = definition.GetField(item);
				if (!field.IsHidden)
				{
					string headerName = ((!string.IsNullOrEmpty(field.ColumnHeading)) ? field.ColumnHeading : field.GetName());
					double widthMm = Math.Round(field.SheetColumnWidth * 304.8, 1);
					observableCollection.Add(new ScheduleColumnWidth
					{
						HeaderName = headerName,
						WidthMm = widthMm
					});
				}
			}
			if (observableCollection.Count > 0)
			{
				ColumnsConfig = observableCollection;
			}
			PropertyInfo property = definition.GetType().GetProperty("ImageRowHeight");
			if (property != null)
			{
				double num = (double)property.GetValue(definition);
				ImageRowHeightMm = Math.Round(num * 304.8, 1);
			}
		}
		catch
		{
		}
	}

	internal static bool z8LQYCwKYaDkQasJhSEI()
	{
		return EvlGTewKFAQ6oF635YaA == null;
	}
}
