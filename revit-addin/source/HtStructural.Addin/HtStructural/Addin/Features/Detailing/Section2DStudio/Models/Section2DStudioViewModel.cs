using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Detailing.Section2DStudio;
using HtStructural.Addin.Features.Detailing.Section2DStudio.Services;
using Newtonsoft.Json;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Detailing.Section2DStudio.UI;

using Point = System.Windows.Point;

namespace HtStructural.Addin.Features.Detailing.Section2DStudio.Models;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public class Section2DStudioViewModel : ObservableObject
{
	private class ClKvqqRUenXShgEEYEel
	{
		[CompilerGenerated]
		private bool jkkRUlovSFd;

		[CompilerGenerated]
		private List<long> r91RUMsPGdC = new List<long>();

		[CompilerGenerated]
		private List<string> aK8RU9VOqRc = new List<string>();

		private static object qgKSZc0kU5KxJ3uSmBZB;

		public bool UseExisting
		{
			[CompilerGenerated]
			get
			{
				return jkkRUlovSFd;
			}
			[CompilerGenerated]
			set
			{
				jkkRUlovSFd = value;
			}
		}

		public List<long> Ids
		{
			[CompilerGenerated]
			get
			{
				return r91RUMsPGdC;
			}
			[CompilerGenerated]
			set
			{
				r91RUMsPGdC = value;
			}
		}

		public List<string> Labels
		{
			[CompilerGenerated]
			get
			{
				return aK8RU9VOqRc;
			}
			[CompilerGenerated]
			set
			{
				aK8RU9VOqRc = value;
			}
		}

		internal static bool e5CBxp0kLm1IisYEmM8G()
		{
			return qgKSZc0kU5KxJ3uSmBZB == null;
		}
	}

	private UIDocument Rl9CRxaEeRF;

	private Document JwxCRmLS3qH;

	private readonly Section2DStudioHandler uLdCRjiYeQI;

	private readonly ExternalEvent OYACRNeyCWY;

	private bool nRjCRcrjAPB;

	private Section2DRebarSpec t9mCRTXk7fJ;

	[CompilerGenerated]
	private Action NwlCR3Q8FDs;

	[CompilerGenerated]
	private Action InxCRZEk16T;

	[CompilerGenerated]
	private Action<bool> UAbCRPT9Kgj;

	[CompilerGenerated]
	private readonly ObservableCollection<Section2DElementItem> CjXCRRfYqpe = new ObservableCollection<Section2DElementItem>();

	[CompilerGenerated]
	private readonly ICollectionView Sn1CRJvqt3I;

	[CompilerGenerated]
	private readonly ObservableCollection<string> WdJCRDD5hIL = new ObservableCollection<string>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> UYKCRbO9Ds3 = new ObservableCollection<string>();

	[CompilerGenerated]
	private readonly ObservableCollection<ViewFamilyTypeItem> LN4CRv872c8 = new ObservableCollection<ViewFamilyTypeItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<ViewTemplateOption> pY6CRBxuMnU = new ObservableCollection<ViewTemplateOption>();

	[CompilerGenerated]
	private readonly ObservableCollection<TitleBlockSymbolItem> mqYCRGXTfEv = new ObservableCollection<TitleBlockSymbolItem>();

	[CompilerGenerated]
	private readonly List<int> CkWCRhQY913 = new List<int>
	{
		6, 8, 10, 12, 14, 16, 18, 20, 22, 25,
		28, 32
	};

	[CompilerGenerated]
	private readonly List<int> uX1CRwre14l = new List<int> { 2, 3, 4, 6 };

	[CompilerGenerated]
	private readonly List<int> vQ9CRQovGlt = new List<int> { 10, 15, 20, 25, 30, 50 };

	[CompilerGenerated]
	private readonly List<string> CQaCR6d4IaR = new List<string>(MaterialStrengthHelper.ConcreteGrades);

	[CompilerGenerated]
	private readonly List<string> ibTCRrtGh2l = new List<string>(MaterialStrengthHelper.SteelGrades);

	[CompilerGenerated]
	private readonly List<int> AgoCRXA9ZpT = new List<int> { 3, 4 };

	[CompilerGenerated]
	private readonly List<double> j95CR0lN1hU = new List<double> { 0.75, 1.0 };

	[CompilerGenerated]
	private readonly List<LabeledOption<Section2DBeamScheduleMode>> z8OCR2p5pPq = new List<LabeledOption<Section2DBeamScheduleMode>>
	{
		new LabeledOption<Section2DBeamScheduleMode>
		{
			Value = Section2DBeamScheduleMode.PerLevel,
			Label = "Gộp 1 bảng / tầng (Sheet riêng)"
		},
		new LabeledOption<Section2DBeamScheduleMode>
		{
			Value = Section2DBeamScheduleMode.AllSelected,
			Label = "Gộp 1 bảng toàn bộ (Sheet riêng)"
		},
		new LabeledOption<Section2DBeamScheduleMode>
		{
			Value = Section2DBeamScheduleMode.PerBeam,
			Label = "Kèm riêng cạnh từng dầm"
		}
	};

	[CompilerGenerated]
	private readonly List<string> mUeCRf3Q0sp = new List<string> { "Arial", "Tahoma", "ISOCPEUR", "Segoe UI", "Consolas" };

	[CompilerGenerated]
	private readonly List<LabeledOption<Section2DTagStyle>> LIWCRIuvW6R = new List<LabeledOption<Section2DTagStyle>>
	{
		new LabeledOption<Section2DTagStyle>
		{
			Value = Section2DTagStyle.SideStacked,
			Label = "Kiểu 1: Tag xếp tầng bên phải"
		},
		new LabeledOption<Section2DTagStyle>
		{
			Value = Section2DTagStyle.TopBottomComb,
			Label = "Kiểu 2: Tag răng lược trên / dưới"
		},
		new LabeledOption<Section2DTagStyle>
		{
			Value = Section2DTagStyle.SideWithStirrupDetail,
			Label = "Kiểu 3: Tag cạnh + Tách hình đai"
		}
	};

	[CompilerGenerated]
	private readonly List<LabeledOption<ConcreteEdgeMode>> q4kCRyIvAkv = new List<LabeledOption<ConcreteEdgeMode>>
	{
		new LabeledOption<ConcreteEdgeMode>
		{
			Value = ConcreteEdgeMode.Overlay2DBoundary,
			Label = "Vẽ đè biên bê tông 2D + Thép"
		},
		new LabeledOption<ConcreteEdgeMode>
		{
			Value = ConcreteEdgeMode.Use3DSectionCut,
			Label = "Dùng nét cắt 3D + Vẽ đè Thép 2D"
		},
		new LabeledOption<ConcreteEdgeMode>
		{
			Value = ConcreteEdgeMode.Pure2DDraftingView,
			Label = "Tạo Drafting View thuần 2D (Không chứa 3D)"
		}
	};

	[CompilerGenerated]
	private readonly List<LabeledOption<ColumnTiePattern>> L71CRSmQubN = new List<LabeledOption<ColumnTiePattern>>
	{
		new LabeledOption<ColumnTiePattern>
		{
			Value = ColumnTiePattern.SingleBox,
			Label = "Đai đơn bao ngoài"
		},
		new LabeledOption<ColumnTiePattern>
		{
			Value = ColumnTiePattern.BoxWithDiamond,
			Label = "Đai bao + Đai lồng chữ thoi"
		},
		new LabeledOption<ColumnTiePattern>
		{
			Value = ColumnTiePattern.BoxWithCrossTies,
			Label = "Đai bao + Đai C móc thanh giữa"
		},
		new LabeledOption<ColumnTiePattern>
		{
			Value = ColumnTiePattern.DoubleBox,
			Label = "Đai hộp lồng kép"
		}
	};

	private Section2DCategory tIdCRWAri14;

	private readonly Dictionary<Section2DCategory, List<long>> kBhCR8EPgYF = new Dictionary<Section2DCategory, List<long>>();

	private readonly Dictionary<Section2DCategory, bool> RoECR5QrfTc = new Dictionary<Section2DCategory, bool>();

	private readonly Dictionary<Section2DCategory, List<string>> wtQCRuOjb3r = new Dictionary<Section2DCategory, List<string>>();

	private Section2DSubViewMode m3oCR1r1uxu;

	private string JgRCR7hGEVV = "<Tất cả tầng>";

	private string XCmCROH8i2O = "";

	private object aBICRqkYvWH;

	private Section2DPresentationSpec gG3CRgfPvCk = new Section2DPresentationSpec();

	private ViewFamilyTypeItem Y56CRaCVXCO;

	private ViewTemplateOption TTeCRKapiXV;

	private TitleBlockSymbolItem bc7CRENUaeB;

	private string ULgCR4sANBZ = "Default";

	private Section2DScene Yl7CRoAOFKB;

	private string KI1CRkL3CUv = "Sẵn sàng - Chọn cấu kiện hoặc tinh chỉnh thiết kế thép để xem trước mặt cắt 2D.";

	[CompilerGenerated]
	private readonly ICommand mKZCRAXC7vw;

	[CompilerGenerated]
	private readonly ICommand tniCRFk0jmB;

	[CompilerGenerated]
	private readonly ICommand KHPCRYIKoRa;

	[CompilerGenerated]
	private readonly ICommand eT0CRdJ81iM;

	[CompilerGenerated]
	private readonly ICommand f3fCRpIukbf;

	[CompilerGenerated]
	private readonly ICommand gogCRtexHQt;

	[CompilerGenerated]
	private readonly ICommand pRZCRzLn1J5;

	[CompilerGenerated]
	private readonly ICommand HrpCJVFnuM9;

	[CompilerGenerated]
	private readonly ICommand VQFCJn11KLy;

	[CompilerGenerated]
	private readonly ICommand qAeCJsvvVMt;

	[CompilerGenerated]
	private readonly ICommand IaNCJHKIESl;

	[CompilerGenerated]
	private readonly ICommand wjTCJUYgfq7;

	[CompilerGenerated]
	private readonly ICommand xbCCJL3HLgk;

	[CompilerGenerated]
	private readonly ICommand meyCJCG0fDo;

	[CompilerGenerated]
	private readonly ICommand oDeCJioOxSW;

	[CompilerGenerated]
	private readonly ICommand tvdCJe0UfGM;

	[CompilerGenerated]
	private readonly ICommand VrjCJlAfEtH;

	internal static object wmM70RwEEBb2Cy7Bhiyc;

	public Action CloseAction
	{
		[CompilerGenerated]
		get
		{
			return InxCRZEk16T;
		}
		[CompilerGenerated]
		set
		{
			InxCRZEk16T = value;
		}
	}

	public Action<bool> SetWindowVisibilityAction
	{
		[CompilerGenerated]
		get
		{
			return UAbCRPT9Kgj;
		}
		[CompilerGenerated]
		set
		{
			UAbCRPT9Kgj = value;
		}
	}

	public ObservableCollection<Section2DElementItem> AllElementItems
	{
		[CompilerGenerated]
		get
		{
			return CjXCRRfYqpe;
		}
	}

	public ICollectionView FilteredElementItems
	{
		[CompilerGenerated]
		get
		{
			return Sn1CRJvqt3I;
		}
	}

	public ObservableCollection<string> AvailableLevels
	{
		[CompilerGenerated]
		get
		{
			return WdJCRDD5hIL;
		}
	}

	public ObservableCollection<string> PresetNames
	{
		[CompilerGenerated]
		get
		{
			return UYKCRbO9Ds3;
		}
	}

	public ObservableCollection<ViewFamilyTypeItem> AvailableViewFamilyTypes
	{
		[CompilerGenerated]
		get
		{
			return LN4CRv872c8;
		}
	}

	public ObservableCollection<ViewTemplateOption> AvailableViewTemplates
	{
		[CompilerGenerated]
		get
		{
			return pY6CRBxuMnU;
		}
	}

	public ObservableCollection<TitleBlockSymbolItem> AvailableTitleBlocks
	{
		[CompilerGenerated]
		get
		{
			return mqYCRGXTfEv;
		}
	}

	public List<int> AvailableBarDiameters
	{
		[CompilerGenerated]
		get
		{
			return CkWCRhQY913;
		}
	}

	public List<int> AvailableStirrupLegs
	{
		[CompilerGenerated]
		get
		{
			return uX1CRwre14l;
		}
	}

	public List<int> AvailableScales
	{
		[CompilerGenerated]
		get
		{
			return vQ9CRQovGlt;
		}
	}

	public List<string> AvailableConcreteGrades
	{
		[CompilerGenerated]
		get
		{
			return CQaCR6d4IaR;
		}
	}

	public List<string> AvailableSteelGrades
	{
		[CompilerGenerated]
		get
		{
			return ibTCRrtGh2l;
		}
	}

	public List<int> AvailableSupportBarRatios
	{
		[CompilerGenerated]
		get
		{
			return AgoCRXA9ZpT;
		}
	}

	public List<double> AvailableBottomAlphas
	{
		[CompilerGenerated]
		get
		{
			return j95CR0lN1hU;
		}
	}

	public List<LabeledOption<Section2DBeamScheduleMode>> BeamScheduleModeOptions
	{
		[CompilerGenerated]
		get
		{
			return z8OCR2p5pPq;
		}
	}

	public List<string> AvailableFonts
	{
		[CompilerGenerated]
		get
		{
			return mUeCRf3Q0sp;
		}
	}

	public List<LabeledOption<Section2DTagStyle>> TagStyleOptions
	{
		[CompilerGenerated]
		get
		{
			return LIWCRIuvW6R;
		}
	}

	public List<LabeledOption<ConcreteEdgeMode>> ConcreteEdgeOptions
	{
		[CompilerGenerated]
		get
		{
			return q4kCRyIvAkv;
		}
	}

	public List<LabeledOption<ColumnTiePattern>> ColumnTiePatternOptions
	{
		[CompilerGenerated]
		get
		{
			return L71CRSmQubN;
		}
	}

	public Section2DCategory ActiveCategory
	{
		get
		{
			return tIdCRWAri14;
		}
		set
		{
			if (tIdCRWAri14 != value)
			{
				tIdCRWAri14 = value;
				OnPropertyChanged("ActiveCategory");
				OnPropertyChanged("IsBeamTab");
				OnPropertyChanged("IsColumnTab");
				OnPropertyChanged("IsWallTab");
				OnPropertyChanged("IsFoundationTab");
				OnPropertyChanged("HasMultipleSubViews");
				OnPropertyChanged("SubView1Label");
				OnPropertyChanged("SubView2Label");
				OnPropertyChanged("SubView3Label");
				OnPropertyChanged("UseExistingSheets");
				OnPropertyChanged("UseNewSheets");
				OnPropertyChanged("TargetSheetSummary");
				FilteredElementItems.Refresh();
				brHCPB1rK33();
				m5uCPwmvWst();
			}
		}
	}

	public bool UseExistingSheets
	{
		get
		{
			bool value;
			return RoECR5QrfTc.TryGetValue(ActiveCategory, out value) & value;
		}
		set
		{
			RoECR5QrfTc[ActiveCategory] = value;
			OnPropertyChanged("UseExistingSheets");
			OnPropertyChanged("UseNewSheets");
			OnPropertyChanged("TargetSheetSummary");
			E9pCPTfL0TR();
		}
	}

	public bool UseNewSheets
	{
		get
		{
			return !UseExistingSheets;
		}
		set
		{
			if (value)
			{
				UseExistingSheets = false;
			}
		}
	}

	public List<long> CurrentTargetSheetIds
	{
		get
		{
			if (!kBhCR8EPgYF.TryGetValue(ActiveCategory, out var value) || value == null)
			{
				return new List<long>();
			}
			return value;
		}
	}

	public string TargetSheetSummary
	{
		get
		{
			if (!UseExistingSheets)
			{
				return "Tạo sheet mới khi triển khai";
			}
			List<string> list = ((!wtQCRuOjb3r.TryGetValue(ActiveCategory, out var value)) ? null : value);
			if (list != null && list.Count != 0)
			{
				string value2 = string.Join(", ", list.Take(4));
				if (list.Count <= 4)
				{
					return $"{list.Count} sheet: {value2}";
				}
				return $"{list.Count} sheet: {value2}, ...";
			}
			return "Chưa chọn sheet - bấm Chọn sheet";
		}
	}

	public bool IsBeamTab
	{
		get
		{
			return ActiveCategory == Section2DCategory.Beam;
		}
		set
		{
			if (value)
			{
				ActiveCategory = Section2DCategory.Beam;
			}
		}
	}

	public bool IsColumnTab
	{
		get
		{
			return ActiveCategory == Section2DCategory.Column;
		}
		set
		{
			if (value)
			{
				ActiveCategory = Section2DCategory.Column;
			}
		}
	}

	public bool IsWallTab
	{
		get
		{
			return ActiveCategory == Section2DCategory.Wall;
		}
		set
		{
			if (value)
			{
				ActiveCategory = Section2DCategory.Wall;
			}
		}
	}

	public bool IsFoundationTab
	{
		get
		{
			return ActiveCategory == Section2DCategory.Foundation;
		}
		set
		{
			if (value)
			{
				ActiveCategory = Section2DCategory.Foundation;
			}
		}
	}

	public Section2DSubViewMode ActiveSubView
	{
		get
		{
			return m3oCR1r1uxu;
		}
		set
		{
			if (m3oCR1r1uxu != value)
			{
				m3oCR1r1uxu = value;
				OnPropertyChanged("ActiveSubView");
				OnPropertyChanged("IsSubView11");
				OnPropertyChanged("IsSubView22");
				OnPropertyChanged("IsSubView33");
				m5uCPwmvWst();
			}
		}
	}

	public bool IsSubView11
	{
		get
		{
			return ActiveSubView == Section2DSubViewMode.Section11;
		}
		set
		{
			if (value)
			{
				ActiveSubView = Section2DSubViewMode.Section11;
			}
		}
	}

	public bool IsSubView22
	{
		get
		{
			return ActiveSubView == Section2DSubViewMode.Section22;
		}
		set
		{
			if (value)
			{
				ActiveSubView = Section2DSubViewMode.Section22;
			}
		}
	}

	public bool IsSubView33
	{
		get
		{
			return ActiveSubView == Section2DSubViewMode.Section33;
		}
		set
		{
			if (value)
			{
				ActiveSubView = Section2DSubViewMode.Section33;
			}
		}
	}

	public bool HasMultipleSubViews => ActiveCategory == Section2DCategory.Foundation;

	public string SubView1Label
	{
		get
		{
			if (ActiveCategory == Section2DCategory.Beam)
			{
				return "1-1 · Gối trái";
			}
			return "MC 1-1";
		}
	}

	public string SubView2Label
	{
		get
		{
			if (ActiveCategory != Section2DCategory.Beam)
			{
				return "MC 2-2";
			}
			return "2-2 · Nhịp";
		}
	}

	public string SubView3Label
	{
		get
		{
			if (ActiveCategory != Section2DCategory.Beam)
			{
				return "Mặt bằng";
			}
			return "3-3 · Gối phải";
		}
	}

	public string SelectedLevelFilter
	{
		get
		{
			return JgRCR7hGEVV;
		}
		set
		{
			if (!(JgRCR7hGEVV == value))
			{
				JgRCR7hGEVV = value;
				OnPropertyChanged("SelectedLevelFilter");
				FilteredElementItems.Refresh();
				brHCPB1rK33();
			}
		}
	}

	public string SearchKeyword
	{
		get
		{
			return XCmCROH8i2O;
		}
		set
		{
			if (!(XCmCROH8i2O == value))
			{
				XCmCROH8i2O = value ?? "";
				OnPropertyChanged("SearchKeyword");
				FilteredElementItems.Refresh();
			}
		}
	}

	public Section2DElementItem SelectedElement
	{
		get
		{
			return (Section2DElementItem)aBICRqkYvWH;
		}
		set
		{
			if (aBICRqkYvWH == value)
			{
				return;
			}
			if (aBICRqkYvWH != null)
			{
				((ObservableObject)aBICRqkYvWH).PropertyChanged -= e6oCPGY6UNV;
				if (((Section2DElementItem)aBICRqkYvWH).RebarSpec != null)
				{
					((Section2DElementItem)aBICRqkYvWH).RebarSpec.PropertyChanged -= e6oCPGY6UNV;
				}
			}
			aBICRqkYvWH = value;
			if (aBICRqkYvWH != null)
			{
				((ObservableObject)aBICRqkYvWH).PropertyChanged += e6oCPGY6UNV;
				if (((Section2DElementItem)aBICRqkYvWH).RebarSpec != null)
				{
					((Section2DElementItem)aBICRqkYvWH).RebarSpec.PropertyChanged += e6oCPGY6UNV;
				}
			}
			OnPropertyChanged("SelectedElement");
			m5uCPwmvWst();
		}
	}

	public Section2DPresentationSpec Presentation
	{
		get
		{
			return gG3CRgfPvCk;
		}
		set
		{
			if (gG3CRgfPvCk != null)
			{
				gG3CRgfPvCk.PropertyChanged -= R8RCPhgDFFt;
			}
			gG3CRgfPvCk = value ?? new Section2DPresentationSpec();
			gG3CRgfPvCk.PropertyChanged += R8RCPhgDFFt;
			OnPropertyChanged("Presentation");
			m5uCPwmvWst();
		}
	}

	public ViewFamilyTypeItem SelectedViewFamilyType
	{
		get
		{
			return Y56CRaCVXCO;
		}
		set
		{
			Y56CRaCVXCO = value;
			OnPropertyChanged("SelectedViewFamilyType");
		}
	}

	public ViewTemplateOption SelectedViewTemplate
	{
		get
		{
			return TTeCRKapiXV;
		}
		set
		{
			TTeCRKapiXV = value;
			OnPropertyChanged("SelectedViewTemplate");
		}
	}

	public TitleBlockSymbolItem SelectedTitleBlock
	{
		get
		{
			return bc7CRENUaeB;
		}
		set
		{
			bc7CRENUaeB = value;
			OnPropertyChanged("SelectedTitleBlock");
		}
	}

	public string SelectedPresetName
	{
		get
		{
			return ULgCR4sANBZ;
		}
		set
		{
			if (!(ULgCR4sANBZ == value))
			{
				ULgCR4sANBZ = value ?? "Default";
				OnPropertyChanged("SelectedPresetName");
			}
		}
	}

	public Section2DScene CurrentScene
	{
		get
		{
			return Yl7CRoAOFKB;
		}
		private set
		{
			Yl7CRoAOFKB = value;
			OnPropertyChanged("CurrentScene");
		}
	}

	public string StatusMessage
	{
		get
		{
			return KI1CRkL3CUv;
		}
		set
		{
			KI1CRkL3CUv = value;
			OnPropertyChanged("StatusMessage");
		}
	}

	public ICommand PickElementsCommand
	{
		[CompilerGenerated]
		get
		{
			return mKZCRAXC7vw;
		}
	}

	public ICommand ScanActiveViewCommand
	{
		[CompilerGenerated]
		get
		{
			return tniCRFk0jmB;
		}
	}

	public ICommand ScanModelCommand
	{
		[CompilerGenerated]
		get
		{
			return KHPCRYIKoRa;
		}
	}

	public ICommand CheckAllCommand
	{
		[CompilerGenerated]
		get
		{
			return eT0CRdJ81iM;
		}
	}

	public ICommand UncheckAllCommand
	{
		[CompilerGenerated]
		get
		{
			return f3fCRpIukbf;
		}
	}

	public ICommand CopyRebarSpecCommand
	{
		[CompilerGenerated]
		get
		{
			return gogCRtexHQt;
		}
	}

	public ICommand PasteRebarSpecToCheckedCommand
	{
		[CompilerGenerated]
		get
		{
			return pRZCRzLn1J5;
		}
	}

	public ICommand LoadPresetCommand
	{
		[CompilerGenerated]
		get
		{
			return HrpCJVFnuM9;
		}
	}

	public ICommand SavePresetCommand
	{
		[CompilerGenerated]
		get
		{
			return VQFCJn11KLy;
		}
	}

	public ICommand DeletePresetCommand
	{
		[CompilerGenerated]
		get
		{
			return qAeCJsvvVMt;
		}
	}

	public ICommand CreateSingleSectionCommand
	{
		[CompilerGenerated]
		get
		{
			return IaNCJHKIESl;
		}
	}

	public ICommand BatchCreateSectionsCommand
	{
		[CompilerGenerated]
		get
		{
			return wjTCJUYgfq7;
		}
	}

	public ICommand ExportDraftingSheetCommand
	{
		[CompilerGenerated]
		get
		{
			return xbCCJL3HLgk;
		}
	}

	public ICommand SaveElementsToBimCommand
	{
		[CompilerGenerated]
		get
		{
			return meyCJCG0fDo;
		}
	}

	public ICommand ExportScheduleCommand
	{
		[CompilerGenerated]
		get
		{
			return oDeCJioOxSW;
		}
	}

	public ICommand PickTargetSheetsCommand
	{
		[CompilerGenerated]
		get
		{
			return tvdCJe0UfGM;
		}
	}

	public ICommand CloseCommand
	{
		[CompilerGenerated]
		get
		{
			return VrjCJlAfEtH;
		}
	}

	public event Action SceneChanged
	{
		[CompilerGenerated]
		add
		{
			Action action = NwlCR3Q8FDs;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref NwlCR3Q8FDs, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = NwlCR3Q8FDs;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref NwlCR3Q8FDs, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	private string uTyCPNfemn8()
	{
		string text = Path.Combine(Section2DPresetStorage.d0ACvMSdWdP(), "SheetTargets");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return Path.Combine(text, Section2DElementStateStorage.DMnCb2FwxDW(JwxCRmLS3qH) + ".json");
	}

	private void SymCPcsZu5x()
	{
		try
		{
			string path = uTyCPNfemn8();
			if (!File.Exists(path))
			{
				return;
			}
			Dictionary<Section2DCategory, ClKvqqRUenXShgEEYEel> dictionary = JsonConvert.DeserializeObject<Dictionary<Section2DCategory, ClKvqqRUenXShgEEYEel>>(File.ReadAllText(path, Encoding.UTF8));
			if (dictionary == null)
			{
				return;
			}
			foreach (KeyValuePair<Section2DCategory, ClKvqqRUenXShgEEYEel> item in dictionary)
			{
				if (item.Value != null)
				{
					RoECR5QrfTc[item.Key] = item.Value.UseExisting;
					kBhCR8EPgYF[item.Key] = item.Value.Ids ?? new List<long>();
					wtQCRuOjb3r[item.Key] = item.Value.Labels ?? new List<string>();
				}
			}
		}
		catch
		{
		}
	}

	private void E9pCPTfL0TR()
	{
		try
		{
			Dictionary<Section2DCategory, ClKvqqRUenXShgEEYEel> dictionary = new Dictionary<Section2DCategory, ClKvqqRUenXShgEEYEel>();
			foreach (Section2DCategory value4 in Enum.GetValues(typeof(Section2DCategory)))
			{
				dictionary[value4] = new ClKvqqRUenXShgEEYEel
				{
					UseExisting = (RoECR5QrfTc.TryGetValue(value4, out var value) & value),
					Ids = ((kBhCR8EPgYF.TryGetValue(value4, out var value2) && value2 != null) ? value2 : new List<long>()),
					Labels = ((wtQCRuOjb3r.TryGetValue(value4, out var value3) && value3 != null) ? value3 : new List<string>())
				};
			}
			string contents = JsonConvert.SerializeObject(dictionary, Formatting.Indented);
			File.WriteAllText(uTyCPNfemn8(), contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		}
		catch
		{
		}
	}

	private List<ElementId> moTCP3m0yMM()
	{
		if (UseExistingSheets)
		{
			return (from v in CurrentTargetSheetIds
				select ElementIdCompat.pgWnAK5KghJ(v) into elementId_0
				where JwxCRmLS3qH.GetElement(elementId_0) is ViewSheet
				select elementId_0).ToList();
		}
		return new List<ElementId>();
	}

	public void Mo3CPZEgoG9(UIDocument uidocument_1)
	{
		Rl9CRxaEeRF = uidocument_1;
		JwxCRmLS3qH = uidocument_1.Document;
		List<ViewSheet> source = (from ViewSheet s in new FilteredElementCollector(JwxCRmLS3qH).OfClass(typeof(ViewSheet))
			where !s.IsPlaceholder && !s.IsTemplate
			orderby s.SheetNumber
			select s).ToList();
		List<Section2DSheetItem> FoCRU5C9Zy2 = source.Select((ViewSheet s) => new Section2DSheetItem
		{
			IdValue = s.Id.bqynAg4Pog4(),
			SheetNumber = s.SheetNumber,
			SheetName = s.Name,
			ViewportCount = s.GetAllViewports().Count
		}).ToList();
		string text;
		if (ActiveCategory != Section2DCategory.Beam)
		{
			if (ActiveCategory == Section2DCategory.Column)
			{
				text = "Cột";
			}
			else
			{
				text = ((ActiveCategory != Section2DCategory.Wall) ? "Móng" : "Vách");
			}
		}
		else
		{
			text = "Dầm";
		}
		Section2DSheetPickerWindow section2DSheetPickerWindow2 = new Section2DSheetPickerWindow(FoCRU5C9Zy2, CurrentTargetSheetIds, text);
		if (section2DSheetPickerWindow2.ShowDialog() == true)
		{
			List<long> selectedSheetIdsInOrder = section2DSheetPickerWindow2.SelectedSheetIdsInOrder;
			kBhCR8EPgYF[ActiveCategory] = selectedSheetIdsInOrder;
			wtQCRuOjb3r[ActiveCategory] = (from s in selectedSheetIdsInOrder.Select((long id) =>
				{
					Section2DSheetItem? section2DSheetItem = FoCRU5C9Zy2.FirstOrDefault((Section2DSheetItem x) => x.IdValue == id);
					object obj;
					if (section2DSheetItem != null)
					{
						obj = section2DSheetItem.SheetNumber;
						if (obj != null)
						{
							goto IL_003b;
						}
					}
					else
					{
						obj = null;
					}
					obj = "";
					goto IL_003b;
					IL_003b:
					return (string)obj;
				})
				where !string.IsNullOrEmpty(s)
				select s).ToList();
			UseExistingSheets = selectedSheetIdsInOrder.Count > 0;
			StatusMessage = ((selectedSheetIdsInOrder.Count > 0) ? $"Đã chọn {selectedSheetIdsInOrder.Count} sheet để chèn bản vẽ {text} (theo thứ tự)." : ("Bỏ chọn sheet - bản vẽ " + text + " sẽ đặt lên sheet mới."));
		}
		OnPropertyChanged("TargetSheetSummary");
	}

	private ViewSheet t2lCPPJaT33(Section2DRevitDrawer re8OdACbsrMo2GregVq0_0, List<View> list_12, string string_4, string string_5)
	{
		List<ElementId> list = moTCP3m0yMM();
		object obj;
		if (list.Count <= 0)
		{
			TitleBlockSymbolItem selectedTitleBlock = SelectedTitleBlock;
			if (selectedTitleBlock != null)
			{
				obj = selectedTitleBlock.SymbolId;
				if (obj != null)
				{
					goto IL_0023;
				}
			}
			else
			{
				obj = null;
			}
			obj = ElementId.InvalidElementId;
			goto IL_0023;
		}
		return re8OdACbsrMo2GregVq0_0.KUmCbN65duj(list_12, list).LastOrDefault();
		IL_0023:
		return re8OdACbsrMo2GregVq0_0.hqACbjle6UL(list_12, (ElementId)obj, string_4, string_5);
	}

	public Section2DStudioViewModel(UIDocument uidocument_1)
	{
		Rl9CRxaEeRF = uidocument_1;
		JwxCRmLS3qH = uidocument_1.Document;
		gG3CRgfPvCk.PropertyChanged += R8RCPhgDFFt;
		Sn1CRJvqt3I = CollectionViewSource.GetDefaultView(AllElementItems);
		FilteredElementItems.Filter = PrOCPRd1HZp;
		uLdCRjiYeQI = new Section2DStudioHandler(this);
		OYACRNeyCWY = ExternalEvent.Create(uLdCRjiYeQI);
		mKZCRAXC7vw = new RelayCommand((object object_3) =>
		{
			uLdCRjiYeQI.Request = Section2DStudioRequestId.PickElements;
			OYACRNeyCWY.Raise();
		});
		tniCRFk0jmB = new RelayCommand((object object_3) =>
		{
			uLdCRjiYeQI.Request = Section2DStudioRequestId.ScanActiveView;
			OYACRNeyCWY.Raise();
		});
		KHPCRYIKoRa = new RelayCommand((object object_3) =>
		{
			uLdCRjiYeQI.Request = Section2DStudioRequestId.ScanEntireModel;
			OYACRNeyCWY.Raise();
		});
		eT0CRdJ81iM = new RelayCommand((object object_3) =>
		{
			L0gCP6LyfB1(bool_1: true);
		});
		f3fCRpIukbf = new RelayCommand((object object_3) =>
		{
			L0gCP6LyfB1(bool_1: false);
		});
		gogCRtexHQt = new RelayCommand((object object_3) =>
		{
			cOjCPrKaJdq();
		});
		pRZCRzLn1J5 = new RelayCommand((object object_3) =>
		{
			qohCPXBPRxv();
		});
		HrpCJVFnuM9 = new RelayCommand((object object_3) =>
		{
			bbqCP2GNuAL();
		});
		VQFCJn11KLy = new RelayCommand((object object_3) =>
		{
			o7dCP0knd1h();
		});
		qAeCJsvvVMt = new RelayCommand((object object_3) =>
		{
			YkQCPfnqYgX();
		});
		IaNCJHKIESl = new RelayCommand((object object_3) =>
		{
			uLdCRjiYeQI.Request = Section2DStudioRequestId.CreateSingleSectionView;
			OYACRNeyCWY.Raise();
		});
		wjTCJUYgfq7 = new RelayCommand((object object_3) =>
		{
			uLdCRjiYeQI.Request = Section2DStudioRequestId.BatchCreateSectionViews;
			OYACRNeyCWY.Raise();
		});
		xbCCJL3HLgk = new RelayCommand((object object_3) =>
		{
			uLdCRjiYeQI.Request = Section2DStudioRequestId.ExportToDraftingSheet;
			OYACRNeyCWY.Raise();
		});
		meyCJCG0fDo = new RelayCommand((object object_3) =>
		{
			uLdCRjiYeQI.Request = Section2DStudioRequestId.SaveElementsToBim;
			OYACRNeyCWY.Raise();
		});
		oDeCJioOxSW = new RelayCommand((object object_3) =>
		{
			uUvCPEdsJM9();
		});
		tvdCJe0UfGM = new RelayCommand((object object_3) =>
		{
			uLdCRjiYeQI.Request = Section2DStudioRequestId.PickTargetSheets;
			OYACRNeyCWY.Raise();
		});
		VrjCJlAfEtH = new RelayCommand((object object_3) =>
		{
			CloseAction?.Invoke();
		});
		HM9CPJmoFkh();
		SymCPcsZu5x();
		g5MCPDQ3YyC();
		I7qCPbHoJ6Y();
	}

	private bool PrOCPRd1HZp(object object_3)
	{
		if (object_3 is Section2DElementItem section2DElementItem)
		{
			if (section2DElementItem.Category == ActiveCategory)
			{
				if (string.IsNullOrWhiteSpace(SelectedLevelFilter) || string.Equals(SelectedLevelFilter, "<Tất cả tầng>", StringComparison.OrdinalIgnoreCase) || string.Equals(section2DElementItem.LevelName, SelectedLevelFilter, StringComparison.OrdinalIgnoreCase))
				{
					if (!string.IsNullOrWhiteSpace(SearchKeyword))
					{
						string value = SearchKeyword.Trim();
						bool flag = (section2DElementItem.Mark ?? "").IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0;
						bool flag2 = (section2DElementItem.SectionSizeText ?? "").IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0;
						bool flag3 = (section2DElementItem.LevelName ?? "").IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0;
						if (!flag && !flag2 && !flag3)
						{
							return false;
						}
					}
					return true;
				}
				return false;
			}
			return false;
		}
		return false;
	}

	private void HM9CPJmoFkh()
	{
		AvailableViewFamilyTypes.Clear();
		AvailableViewTemplates.Clear();
		AvailableTitleBlocks.Clear();
		ViewTemplateOption viewTemplateOption2 = new ViewTemplateOption
		{
			ViewId = ElementId.InvalidElementId,
			Name = "<Không áp dụng>"
		};
		AvailableViewTemplates.Add(viewTemplateOption2);
		if (JwxCRmLS3qH == null)
		{
			return;
		}
		try
		{
			foreach (ViewFamilyType item in (from ViewFamilyType x in new FilteredElementCollector(JwxCRmLS3qH).OfClass(typeof(ViewFamilyType))
				where x.ViewFamily == ViewFamily.Detail || x.ViewFamily == ViewFamily.Section
				orderby (x.ViewFamily != ViewFamily.Detail) ? 1 : 0, x.Name
				select x).ToList())
			{
				AvailableViewFamilyTypes.Add(new ViewFamilyTypeItem
				{
					TypeId = item.Id,
					Name = (item.Name ?? ""),
					Family = item.ViewFamily
				});
			}
			SelectedViewFamilyType = AvailableViewFamilyTypes.FirstOrDefault();
			foreach (View item2 in (from View v in new FilteredElementCollector(JwxCRmLS3qH).OfClass(typeof(View))
				where v.IsTemplate && (v.ViewType == ViewType.Detail || v.ViewType == ViewType.Section || v.ViewType == ViewType.DraftingView)
				orderby v.Name
				select v).ToList())
			{
				AvailableViewTemplates.Add(new ViewTemplateOption
				{
					ViewId = item2.Id,
					Name = (item2.Name ?? "")
				});
			}
			SelectedViewTemplate = viewTemplateOption2;
			foreach (FamilySymbol item3 in (from s in new FilteredElementCollector(JwxCRmLS3qH).OfCategory(BuiltInCategory.OST_TitleBlocks).WhereElementIsElementType().OfType<FamilySymbol>()
				orderby s.FamilyName, s.Name
				select s).ToList())
			{
				AvailableTitleBlocks.Add(new TitleBlockSymbolItem
				{
					SymbolId = item3.Id,
					DisplayName = item3.FamilyName + " : " + item3.Name
				});
			}
			SelectedTitleBlock = AvailableTitleBlocks.FirstOrDefault((TitleBlockSymbolItem x) => x.DisplayName.IndexOf("A3", StringComparison.OrdinalIgnoreCase) >= 0) ?? AvailableTitleBlocks.FirstOrDefault();
		}
		catch
		{
		}
	}

	private void g5MCPDQ3YyC()
	{
		PresetNames.Clear();
		foreach (string item in Section2DPresetStorage.evMCv9i7ioS())
		{
			PresetNames.Add(item);
		}
		if (!PresetNames.Contains(SelectedPresetName))
		{
			SelectedPresetName = PresetNames.FirstOrDefault() ?? "Default";
		}
	}

	private void I7qCPbHoJ6Y()
	{
		nRjCRcrjAPB = true;
		try
		{
			List<Section2DElementItem> list = Section2DElementCollector.k0aCJQo9OYF(Rl9CRxaEeRF, bool_0: true);
			List<Section2DElementItem> source = Section2DElementCollector.eFjCJIt49WE();
			AllElementItems.Clear();
			foreach (Section2DElementItem item in list)
			{
				AllElementItems.Add(item);
			}
			foreach (Section2DCategory JL9RUj7r9wc in Enum.GetValues(typeof(Section2DCategory)))
			{
				if (AllElementItems.Any((Section2DElementItem x) => x.Category == JL9RUj7r9wc))
				{
					continue;
				}
				foreach (Section2DElementItem item2 in source.Where((Section2DElementItem x) => x.Category == JL9RUj7r9wc))
				{
					Section2DElementStateStorage.WSoCbuNsfBl(JwxCRmLS3qH, null, item2);
					AllElementItems.Add(item2);
				}
			}
			VpWCPv3Je9j();
			if (list.Count <= 0)
			{
				StatusMessage = "Đang hiển thị mẫu chuẩn cho 4 nhóm Dầm, Cột, Vách, Móng. Bấm 'Chọn 3D' hoặc 'Quét View' để lấy cấu kiện thực.";
			}
			else
			{
				ActiveCategory = list[0].Category;
				StatusMessage = $"Đã nhận diện {list.Sum((Section2DElementItem x) => x.Count)} cấu kiện 3D ({list.Count} nhóm điển hình) từ Revit.";
			}
			FilteredElementItems.Refresh();
			brHCPB1rK33();
		}
		finally
		{
			nRjCRcrjAPB = false;
		}
		m5uCPwmvWst();
	}

	private void VpWCPv3Je9j()
	{
		string selectedLevelFilter = SelectedLevelFilter;
		AvailableLevels.Clear();
		AvailableLevels.Add("<Tất cả tầng>");
		foreach (string item in from x in (from x in AllElementItems
				select x.LevelName into x
				where !string.IsNullOrWhiteSpace(x)
				select x).Distinct()
			orderby x
			select x)
		{
			AvailableLevels.Add(item);
		}
		SelectedLevelFilter = ((!AvailableLevels.Contains(selectedLevelFilter)) ? "<Tất cả tầng>" : selectedLevelFilter);
	}

	private void brHCPB1rK33()
	{
		Section2DElementItem selectedElement = ((IEnumerable)FilteredElementItems).Cast<Section2DElementItem>().FirstOrDefault();
		SelectedElement = selectedElement;
	}

	private void e6oCPGY6UNV(object sender, PropertyChangedEventArgs e)
	{
		if (!nRjCRcrjAPB)
		{
			if (SelectedElement != null)
			{
				Section2DElementStateStorage.raACbW2kA3W(Section2DElementStateStorage.DMnCb2FwxDW(JwxCRmLS3qH), SelectedElement);
			}
			m5uCPwmvWst();
		}
	}

	private void R8RCPhgDFFt(object sender, PropertyChangedEventArgs e)
	{
		if (!nRjCRcrjAPB)
		{
			m5uCPwmvWst();
		}
	}

	public void m5uCPwmvWst()
	{
		if (nRjCRcrjAPB)
		{
			return;
		}
		if (SelectedElement != null)
		{
			if (SelectedElement.Category != Section2DCategory.Beam || Presentation.BeamOutputMode != Section2DBeamOutputMode.LevelSheet)
			{
				CurrentScene = Section2DSceneBuilder.OA3CJkd68EY(SelectedElement, Presentation, ActiveSubView);
				NwlCR3Q8FDs?.Invoke();
			}
			else
			{
				List<Section2DElementItem> ilist_ = s5QCPQCeiM8(SelectedElement.LevelName);
				CurrentScene = Section2DSceneBuilder.x80CDVSgrp5(ilist_, Presentation, SelectedElement.LevelName);
				NwlCR3Q8FDs?.Invoke();
			}
		}
		else
		{
			CurrentScene = new Section2DScene();
			NwlCR3Q8FDs?.Invoke();
		}
	}

	private List<Section2DElementItem> s5QCPQCeiM8(string string_4)
	{
		List<Section2DElementItem> list = (from x in AllElementItems
			where x != null && x.Category == Section2DCategory.Beam && x.IsSelected && string.Equals(x.LevelName ?? "", string_4 ?? "", StringComparison.OrdinalIgnoreCase)
			orderby x.HeightMm * 10000.0 + x.WidthMm, x.Mark
			select x).ToList();
		if (list.Count == 0 && SelectedElement != null)
		{
			list.Add(SelectedElement);
		}
		return list;
	}

	private void L0gCP6LyfB1(bool bool_1)
	{
		foreach (Section2DElementItem item in ((IEnumerable)FilteredElementItems).Cast<Section2DElementItem>())
		{
			item.IsSelected = bool_1;
		}
	}

	private void cOjCPrKaJdq()
	{
		if (SelectedElement?.RebarSpec != null)
		{
			t9mCRTXk7fJ = SelectedElement.RebarSpec.Clone();
			StatusMessage = $"Đã sao chép cấu hình thép của '{SelectedElement.Mark}' ({SelectedElement.SectionSizeText}).";
		}
	}

	private void qohCPXBPRxv()
	{
		if (t9mCRTXk7fJ == null)
		{
			StatusMessage = "Chưa có cấu hình thép trong bộ nhớ tạm. Hãy bấm 'Sao chép thép' trước.";
			return;
		}
		int num = 0;
		nRjCRcrjAPB = true;
		try
		{
			foreach (Section2DElementItem item in from Section2DElementItem x in (IEnumerable)FilteredElementItems
				where x.IsSelected
				select x)
			{
				item.RebarSpec = t9mCRTXk7fJ.Clone();
				if (item == SelectedElement && item.RebarSpec != null)
				{
					item.RebarSpec.PropertyChanged += e6oCPGY6UNV;
				}
				Section2DElementStateStorage.raACbW2kA3W(Section2DElementStateStorage.DMnCb2FwxDW(JwxCRmLS3qH), item);
				num++;
			}
		}
		finally
		{
			nRjCRcrjAPB = false;
		}
		m5uCPwmvWst();
		StatusMessage = $"Đã áp dụng đồng loạt cấu hình thép cho {num} nhóm cấu kiện được tích chọn.";
	}

	private void o7dCP0knd1h()
	{
		string text = (string.IsNullOrWhiteSpace(SelectedPresetName) ? "Default" : SelectedPresetName.Trim());
		if (Section2DPresetStorage.Bm0Cvx82PlS(text, Presentation, SelectedElement?.RebarSpec))
		{
			g5MCPDQ3YyC();
			SelectedPresetName = text;
			StatusMessage = "Đã lưu Preset cấu hình '" + text + "' thành công.";
		}
	}

	private void bbqCP2GNuAL()
	{
		Section2DPresetFileModel section2DPresetFileModel = Section2DPresetStorage.QXBCvmOw02b(SelectedPresetName);
		if (section2DPresetFileModel == null)
		{
			return;
		}
		nRjCRcrjAPB = true;
		try
		{
			Presentation = section2DPresetFileModel.Presentation ?? new Section2DPresentationSpec();
			if (SelectedElement != null && section2DPresetFileModel.DefaultRebarSpec != null)
			{
				SelectedElement.RebarSpec = section2DPresetFileModel.DefaultRebarSpec.Clone();
				SelectedElement.RebarSpec.PropertyChanged += e6oCPGY6UNV;
			}
		}
		finally
		{
			nRjCRcrjAPB = false;
		}
		m5uCPwmvWst();
		StatusMessage = "Đã nạp Preset cấu hình '" + SelectedPresetName + "'.";
	}

	private void YkQCPfnqYgX()
	{
		if (Section2DPresetStorage.tjFCvjyLoMF(SelectedPresetName))
		{
			g5MCPDQ3YyC();
			StatusMessage = "Đã xóa Preset cấu hình.";
		}
	}

	public void sWACPIxR2ev(UIDocument uidocument_1)
	{
		Rl9CRxaEeRF = uidocument_1;
		JwxCRmLS3qH = uidocument_1.Document;
		List<Section2DElementItem> bgxRUPAwfyu = Section2DElementCollector.hg1CJwAf0kt(uidocument_1, null, SetWindowVisibilityAction);
		if (bgxRUPAwfyu != null && bgxRUPAwfyu.Count != 0)
		{
			YGfCPS99thg(bgxRUPAwfyu, bool_1: false);
			ActiveCategory = bgxRUPAwfyu[0].Category;
			SelectedElement = AllElementItems.FirstOrDefault((Section2DElementItem x) => x.Category == bgxRUPAwfyu[0].Category && x.Mark == bgxRUPAwfyu[0].Mark) ?? AllElementItems.FirstOrDefault((Section2DElementItem x) => x.Category == bgxRUPAwfyu[0].Category);
			m5uCPwmvWst();
			StatusMessage = $"Đã chọn và phân nhóm {bgxRUPAwfyu.Sum((Section2DElementItem x) => x.Count)} cấu kiện ({bgxRUPAwfyu.Count} nhóm điển hình).";
		}
	}

	public void SXnCPyfXMDA(UIDocument uidocument_1, bool bool_1)
	{
		Rl9CRxaEeRF = uidocument_1;
		JwxCRmLS3qH = uidocument_1.Document;
		List<Section2DElementItem> list = Section2DElementCollector.k0aCJQo9OYF(uidocument_1, bool_1);
		if (list == null || list.Count == 0)
		{
			TaskDialog.Show("HT Section 2D Studio", "Không tìm thấy cấu kiện Dầm, Cột, Vách, Móng nào trong phạm vi quét.");
			return;
		}
		YGfCPS99thg(list, bool_1: false);
		if (!list.Any((Section2DElementItem section2DElementItem_0) => section2DElementItem_0.Category == ActiveCategory))
		{
			ActiveCategory = list[0].Category;
		}
		FilteredElementItems.Refresh();
		brHCPB1rK33();
		m5uCPwmvWst();
		StatusMessage = $"Đã quét được {list.Sum((Section2DElementItem x) => x.Count)} cấu kiện ({list.Count} nhóm điển hình).";
	}

	private void YGfCPS99thg(List<Section2DElementItem> list_12, bool bool_1)
	{
		nRjCRcrjAPB = true;
		try
		{
			if (!bool_1)
			{
				HashSet<Section2DCategory> tRFRUJfsM74 = new HashSet<Section2DCategory>(list_12.Select((Section2DElementItem x) => x.Category));
				foreach (Section2DElementItem item in AllElementItems.Where((Section2DElementItem x) => tRFRUJfsM74.Contains(x.Category)).ToList())
				{
					AllElementItems.Remove(item);
				}
			}
			foreach (Section2DElementItem item2 in list_12)
			{
				AllElementItems.Add(item2);
			}
			VpWCPv3Je9j();
		}
		finally
		{
			nRjCRcrjAPB = false;
		}
	}

	public void LLbCPW9ysbS(Section2DBarPoint section2DBarPoint_0, Section2DBarPoint section2DBarPoint_1, StirrupPickToolMode stirrupPickToolMode_0)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		Section2DRebarSpec section2DRebarSpec = SelectedElement?.RebarSpec;
		if (section2DRebarSpec == null || section2DBarPoint_0 == null || section2DBarPoint_1 == null)
		{
			return;
		}
		section2DRebarSpec.UseCustomPickedStirrups = true;
		if (section2DRebarSpec.CustomStirrupLinks == null)
		{
			section2DRebarSpec.CustomStirrupLinks = new List<CustomStirrupLink>();
		}
		Point WK3RUGmi9hZ = section2DBarPoint_0.LocalCenter;
		Point QYTRUh8VUuA = section2DBarPoint_1.LocalCenter;
		string mnfRUbpjA4a = "BOX";
		if (stirrupPickToolMode_0 == StirrupPickToolMode.AddCTie || section2DBarPoint_0.Index == section2DBarPoint_1.Index)
		{
			double num = Math.Abs(WK3RUGmi9hZ.X - QYTRUh8VUuA.X);
			double num2 = Math.Abs(WK3RUGmi9hZ.Y - QYTRUh8VUuA.Y);
			mnfRUbpjA4a = ((section2DBarPoint_0.Index != section2DBarPoint_1.Index && !(num <= num2)) ? "CTIE_H" : "CTIE_V");
		}
		double r5ARUB8JG4b = 0.5 * (WK3RUGmi9hZ.X + QYTRUh8VUuA.X);
		double oDDRUvIL8X4 = 0.5 * (WK3RUGmi9hZ.Y + QYTRUh8VUuA.Y);
		section2DRebarSpec.CustomStirrupLinks.RemoveAll((CustomStirrupLink old) =>
		{
			if (old == null || !string.Equals(old.LinkType, mnfRUbpjA4a, StringComparison.OrdinalIgnoreCase))
			{
				return false;
			}
			if (mnfRUbpjA4a == "CTIE_H")
			{
				return Math.Abs(0.5 * (old.Y0 + old.Y1) - oDDRUvIL8X4) < 16.0;
			}
			if (mnfRUbpjA4a == "CTIE_V")
			{
				return Math.Abs(0.5 * (old.X0 + old.X1) - r5ARUB8JG4b) < 16.0;
			}
			return !(Math.Abs(Math.Min(old.X0, old.X1) - Math.Min(WK3RUGmi9hZ.X, QYTRUh8VUuA.X)) >= 16.0) && Math.Abs(Math.Max(old.X0, old.X1) - Math.Max(WK3RUGmi9hZ.X, QYTRUh8VUuA.X)) < 16.0;
		});
		section2DRebarSpec.CustomStirrupLinks.Add(new CustomStirrupLink
		{
			LinkType = mnfRUbpjA4a,
			StartBarIndex = -1,
			EndBarIndex = -1,
			X0 = WK3RUGmi9hZ.X,
			Y0 = WK3RUGmi9hZ.Y,
			X1 = QYTRUh8VUuA.X,
			Y1 = QYTRUh8VUuA.Y,
			R0 = section2DBarPoint_0.Radius,
			R1 = section2DBarPoint_1.Radius
		});
		section2DRebarSpec.NotifyCustomStirrupLinksChanged();
		int num3 = Enumerable.Count(section2DRebarSpec.CustomStirrupLinks, (CustomStirrupLink x) => x != null && x.LinkType == "BOX");
		int value = section2DRebarSpec.CustomStirrupLinks.Count - num3;
		StatusMessage = ((!(mnfRUbpjA4a == "BOX")) ? $"Đã thêm 1 đai C ({((!(mnfRUbpjA4a == "CTIE_H")) ? "đứng" : "ngang")}) - tổng: {num3} đai kín trong, {value} đai C." : $"Đã thêm 1 đai kín trong (tổng: {num3} đai kín trong, {value} đai C).");
	}

	public void nxLCP8DvrTH(Point point_0)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		Section2DRebarSpec section2DRebarSpec = SelectedElement?.RebarSpec;
		if (section2DRebarSpec == null)
		{
			return;
		}
		if (section2DRebarSpec.CustomStirrupLinks == null || section2DRebarSpec.CustomStirrupLinks.Count == 0)
		{
			section2DRebarSpec.NotifyCustomStirrupLinksChanged();
			StatusMessage = "Mặt cắt chỉ còn 1 đai bao ngoài.";
			return;
		}
		Section2DBarPoint section2DBarPoint = CurrentScene?.BarNodes?.OrderBy((Section2DBarPoint n) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			Vector val = n.Center - point_0;
			return val.Length;
		}).FirstOrDefault();
		if (section2DBarPoint != null)
		{
			point_0 -= section2DBarPoint.Center - section2DBarPoint.LocalCenter;
		}
		int index = section2DRebarSpec.CustomStirrupLinks.Count - 1;
		double num = double.MaxValue;
		for (int num2 = 0; num2 < section2DRebarSpec.CustomStirrupLinks.Count; num2++)
		{
			CustomStirrupLink customStirrupLink = section2DRebarSpec.CustomStirrupLinks[num2];
			double num3 = 0.5 * (customStirrupLink.X0 + customStirrupLink.X1);
			double num4 = 0.5 * (customStirrupLink.Y0 + customStirrupLink.Y1);
			double num5 = Math.Min(Math.Sqrt(Math.Pow(num3 - point_0.X, 2.0) + Math.Pow(num4 - point_0.Y, 2.0)), Math.Min(Math.Sqrt(Math.Pow(customStirrupLink.X0 - point_0.X, 2.0) + Math.Pow(customStirrupLink.Y0 - point_0.Y, 2.0)), Math.Sqrt(Math.Pow(customStirrupLink.X1 - point_0.X, 2.0) + Math.Pow(customStirrupLink.Y1 - point_0.Y, 2.0))));
			if (!(num5 >= num))
			{
				num = num5;
				index = num2;
			}
		}
		section2DRebarSpec.CustomStirrupLinks.RemoveAt(index);
		section2DRebarSpec.NotifyCustomStirrupLinksChanged();
		StatusMessage = $"Đã xóa nhánh đai phụ (Còn lại {section2DRebarSpec.CustomStirrupLinks.Count} nhánh phụ).";
	}

	public void u18CP52JIj9()
	{
		Section2DRebarSpec section2DRebarSpec = SelectedElement?.RebarSpec;
		if (section2DRebarSpec != null)
		{
			if (section2DRebarSpec.CustomStirrupLinks != null)
			{
				section2DRebarSpec.CustomStirrupLinks.Clear();
			}
			else
			{
				section2DRebarSpec.CustomStirrupLinks = new List<CustomStirrupLink>();
			}
			section2DRebarSpec.ColTiePattern = ColumnTiePattern.SingleBox;
			section2DRebarSpec.NotifyCustomStirrupLinksChanged();
			StatusMessage = "Đã xóa toàn bộ nhánh đai phụ / đai C và đưa về 1 đai bao ngoài (2 nhánh).";
		}
	}

	public void JZgCPuDXbgh(UIDocument uidocument_1, bool bool_1)
	{
		Rl9CRxaEeRF = uidocument_1;
		JwxCRmLS3qH = uidocument_1.Document;
		List<Section2DElementItem> list;
		if (bool_1)
		{
			list = (from Section2DElementItem x in (IEnumerable)FilteredElementItems
				where x.IsSelected
				select x).ToList();
		}
		else
		{
			list = ((SelectedElement == null) ? new List<Section2DElementItem>() : new List<Section2DElementItem> { SelectedElement });
		}
		if (list.Count == 0)
		{
			TaskDialog.Show("HT Section 2D Studio", "Vui lòng chọn ít nhất một cấu kiện trong danh sách.");
			return;
		}
		bool flag;
		List<View> list2;
		ViewSheet viewSheet;
		object obj;
		if (!list.All((Section2DElementItem t) => t.Category == Section2DCategory.Beam))
		{
			flag = Presentation.ConcreteMode == ConcreteEdgeMode.Pure2DDraftingView;
			bool flag2 = list.Any((Section2DElementItem section2DElementItem_0) => section2DElementItem_0.ElementIds != null && section2DElementItem_0.ElementIds.Any((ElementId id) => JwxCRmLS3qH.GetElement(id) != null));
			if (!flag && !flag2)
			{
				flag = true;
			}
			list2 = new List<View>();
			viewSheet = null;
			ViewFamilyTypeItem selectedViewFamilyType = SelectedViewFamilyType;
			if (selectedViewFamilyType == null)
			{
				obj = null;
			}
			else
			{
				obj = selectedViewFamilyType.TypeId;
				if (obj != null)
				{
					goto IL_0073;
				}
			}
			obj = ElementId.InvalidElementId;
			goto IL_0073;
		}
		PuGCP15QEZw(list);
		return;
		IL_0089:
		object obj2;
		ElementId elementId = (ElementId)obj2;
		ElementId elementId_;
		using (TransactionGroup transactionGroup = new TransactionGroup(JwxCRmLS3qH, "HT: Triển khai Mặt cắt Chi tiết 2D"))
		{
			transactionGroup.Start();
			Section2DRevitDrawer section2DRevitDrawer = new Section2DRevitDrawer(JwxCRmLS3qH);
			using (Transaction transaction = new Transaction(JwxCRmLS3qH, "HT: Chuẩn bị LineStyle & TextType 2D"))
			{
				transaction.Start();
				section2DRevitDrawer.KceCbUAEedN(Presentation);
				transaction.Commit();
			}
			foreach (Section2DElementItem item in list)
			{
				if (!flag && (item.ElementIds == null || !item.ElementIds.Any((ElementId id) => JwxCRmLS3qH.GetElement(id) != null)))
				{
					continue;
				}
				List<Section2DSubViewMode> list3 = AefCPgqPd9Z(item, bool_1);
				item.CreatedViewIds.Clear();
				foreach (Section2DSubViewMode item2 in list3)
				{
					View view = null;
					XYZ xyz_ = XYZ.Zero;
					using (Transaction transaction2 = new Transaction(JwxCRmLS3qH, "HT: Tạo View 2D " + item.Mark))
					{
						transaction2.Start();
						if (flag)
						{
							view = Section2DDraftingViewCreator.bNyCDATvECJ(JwxCRmLS3qH, item, Presentation, item2, elementId);
							xyz_ = XYZ.Zero;
						}
						else
						{
							view = Section2DDraftingViewCreator.UYaCDkbFOt4(JwxCRmLS3qH, item, Presentation, item2, elementId_, elementId, out xyz_);
						}
						JwxCRmLS3qH.Regenerate();
						transaction2.Commit();
					}
					if (view != null)
					{
						Section2DScene aEXX97CBJkqOyUKQTaV9_ = Section2DSceneBuilder.OA3CJkd68EY(item, Presentation, item2);
						using (Transaction transaction3 = new Transaction(JwxCRmLS3qH, "HT: Vẽ chi tiết 2D " + view.Name))
						{
							transaction3.Start();
							section2DRevitDrawer.vHeCbi0PaGX(view, xyz_, aEXX97CBJkqOyUKQTaV9_, Presentation);
							transaction3.Commit();
						}
						list2.Add(view);
						item.CreatedViewIds.Add(view.Id);
					}
				}
				Section2DElementItem section2DElementItem = item;
				string statusText;
				if (item.CreatedViewIds.Count <= 0)
				{
					statusText = "Lỗi tạo View";
				}
				else
				{
					statusText = (flag ? $"Đã tạo {item.CreatedViewIds.Count} Drafting View" : $"Đã tạo {item.CreatedViewIds.Count} View • Đã lưu");
				}
				section2DElementItem.StatusText = statusText;
			}
			Section2DElementStateStorage.fbpCb5dO2ya(JwxCRmLS3qH, list);
			if ((Presentation.PlaceOnSheetAfterCreate || UseExistingSheets) && list2.Count > 0)
			{
				using Transaction transaction4 = new Transaction(JwxCRmLS3qH, "HT: Dàn View 2D lên Sheet");
				transaction4.Start();
				viewSheet = t2lCPPJaT33(section2DRevitDrawer, list2, "KC-" + ActiveCategory.ToString().Substring(0, 1).ToUpperInvariant(), "CHI TIẾT MẶT CẮT 2D - " + ActiveCategory.ToString().ToUpperInvariant());
				transaction4.Commit();
			}
			transactionGroup.Assimilate();
		}
		if (viewSheet == null)
		{
			if (list2.Count > 0)
			{
				try
				{
					Rl9CRxaEeRF.ActiveView = list2.Last();
				}
				catch
				{
				}
				StatusMessage = (flag ? $"Đã tạo thành công {list2.Count} Drafting View thuần 2D (Không chứa cấu kiện 3D)." : $"Đã tạo/cập nhật thành công {list2.Count} ViewSection mặt cắt 2D.");
			}
		}
		else
		{
			try
			{
				Rl9CRxaEeRF.ActiveView = viewSheet;
			}
			catch
			{
			}
			StatusMessage = $"Đã tạo {list2.Count} View 2D và dàn lên Sheet '{viewSheet.SheetNumber}'.";
		}
		return;
		IL_0073:
		elementId_ = (ElementId)obj;
		ViewTemplateOption selectedViewTemplate = SelectedViewTemplate;
		if (selectedViewTemplate == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = selectedViewTemplate.ViewId;
			if (obj2 != null)
			{
				goto IL_0089;
			}
		}
		obj2 = ElementId.InvalidElementId;
		goto IL_0089;
	}

	private void PuGCP15QEZw(List<Section2DElementItem> list_12)
	{
		List<View> list = new List<View>();
		ViewSheet viewSheet = null;
		int num = 0;
		ViewTemplateOption selectedViewTemplate = SelectedViewTemplate;
		object obj;
		if (selectedViewTemplate != null)
		{
			obj = selectedViewTemplate.ViewId;
			if (obj != null)
			{
				goto IL_0021;
			}
		}
		else
		{
			obj = null;
		}
		obj = ElementId.InvalidElementId;
		goto IL_0021;
		IL_0021:
		ElementId elementId_ = (ElementId)obj;
		using (TransactionGroup transactionGroup = new TransactionGroup(JwxCRmLS3qH, "HT: Triển khai chi tiết dầm 2D"))
		{
			transactionGroup.Start();
			Section2DRevitDrawer section2DRevitDrawer = new Section2DRevitDrawer(JwxCRmLS3qH);
			using (Transaction transaction = new Transaction(JwxCRmLS3qH, "HT: Chuẩn bị LineStyle & TextType 2D"))
			{
				transaction.Start();
				section2DRevitDrawer.KceCbUAEedN(Presentation);
				transaction.Commit();
			}
			bool flag = ev7CP77p3i8(list_12);
			Section2DPresentationSpec section2DPresentationSpec_ = UpdCPOER1bo(flag);
			List<Tuple<string, Section2DScene, List<Section2DElementItem>>> list2 = new List<Tuple<string, Section2DScene, List<Section2DElementItem>>>();
			if (Presentation.BeamOutputMode != Section2DBeamOutputMode.LevelSheet)
			{
				foreach (Section2DElementItem item3 in list_12)
				{
					string item = Section2DDraftingViewCreator.nwLCbVromo7(item3, Presentation, Section2DSubViewMode.Section11);
					list2.Add(Tuple.Create(item, Section2DSceneBuilder.OA3CJkd68EY(item3, section2DPresentationSpec_, Section2DSubViewMode.Section11), new List<Section2DElementItem> { item3 }));
				}
			}
			else
			{
				foreach (IGrouping<string, Section2DElementItem> item4 in from t in list_12
					group t by t.LevelName ?? "")
				{
					List<Section2DElementItem> list3 = (from x in item4
						orderby x.HeightMm * 10000.0 + x.WidthMm, x.Mark
						select x).ToList();
					string item2 = ((!string.IsNullOrWhiteSpace(item4.Key)) ? ("MẶT CẮT DẦM ĐIỂN HÌNH - " + item4.Key) : "MẶT CẮT DẦM ĐIỂN HÌNH");
					list2.Add(Tuple.Create(item2, Section2DSceneBuilder.x80CDVSgrp5(list3, Presentation, item4.Key), list3));
				}
			}
			foreach (Tuple<string, Section2DScene, List<Section2DElementItem>> item5 in list2)
			{
				View view = null;
				using (Transaction transaction2 = new Transaction(JwxCRmLS3qH, "HT: Tạo Drafting View " + item5.Item1))
				{
					transaction2.Start();
					view = Section2DDraftingViewCreator.MggCDFkW92s(JwxCRmLS3qH, item5.Item1, Presentation, elementId_);
					transaction2.Commit();
				}
				if (view == null)
				{
					continue;
				}
				using (Transaction transaction3 = new Transaction(JwxCRmLS3qH, "HT: Vẽ chi tiết dầm " + view.Name))
				{
					transaction3.Start();
					section2DRevitDrawer.vHeCbi0PaGX(view, XYZ.Zero, item5.Item2, Presentation);
					transaction3.Commit();
				}
				list.Add(view);
				foreach (Section2DElementItem item6 in item5.Item3)
				{
					item6.CreatedViewIds.Clear();
					item6.CreatedViewIds.Add(view.Id);
					item6.StatusText = "Đã tạo: " + view.Name;
				}
			}
			Section2DElementStateStorage.fbpCb5dO2ya(JwxCRmLS3qH, list_12);
			if ((Presentation.PlaceOnSheetAfterCreate || UseExistingSheets) && list.Count > 0)
			{
				using Transaction transaction4 = new Transaction(JwxCRmLS3qH, "HT: Dàn View 2D lên Sheet");
				transaction4.Start();
				viewSheet = t2lCPPJaT33(section2DRevitDrawer, list, "KC-D", "CHI TIẾT DẦM");
				transaction4.Commit();
			}
			if (flag)
			{
				foreach (Tuple<string, Section2DScene> item7 in RjkCPqZO7fC(list_12))
				{
					View view2 = null;
					using (Transaction transaction5 = new Transaction(JwxCRmLS3qH, "HT: Tạo bảng thống kê " + item7.Item1))
					{
						transaction5.Start();
						view2 = Section2DDraftingViewCreator.MggCDFkW92s(JwxCRmLS3qH, item7.Item1, Presentation, elementId_);
						transaction5.Commit();
					}
					if (view2 == null)
					{
						continue;
					}
					using (Transaction transaction6 = new Transaction(JwxCRmLS3qH, "HT: Vẽ bảng thống kê " + view2.Name))
					{
						transaction6.Start();
						section2DRevitDrawer.vHeCbi0PaGX(view2, XYZ.Zero, item7.Item2, Presentation);
						transaction6.Commit();
					}
					using (Transaction transaction7 = new Transaction(JwxCRmLS3qH, "HT: Dàn bảng thống kê lên Sheet riêng"))
					{
						transaction7.Start();
						List<View> ireadOnlyList_ = new List<View> { view2 };
						TitleBlockSymbolItem selectedTitleBlock = SelectedTitleBlock;
						object obj2;
						if (selectedTitleBlock != null)
						{
							obj2 = selectedTitleBlock.SymbolId;
							if (obj2 != null)
							{
								goto IL_0515;
							}
						}
						else
						{
							obj2 = null;
						}
						obj2 = ElementId.InvalidElementId;
						goto IL_0515;
						IL_0515:
						ViewSheet viewSheet2 = section2DRevitDrawer.hqACbjle6UL(ireadOnlyList_, (ElementId)obj2, "KC-D-TK", item7.Item1);
						if (viewSheet2 != null)
						{
							viewSheet = viewSheet2;
						}
						transaction7.Commit();
					}
					num++;
				}
			}
			transactionGroup.Assimilate();
		}
		if (viewSheet == null)
		{
			if (list.Count > 0)
			{
				try
				{
					Rl9CRxaEeRF.ActiveView = list.Last();
				}
				catch
				{
				}
				StatusMessage = $"Đã tạo/cập nhật {list.Count} Drafting View chi tiết dầm.";
			}
			return;
		}
		try
		{
			Rl9CRxaEeRF.ActiveView = viewSheet;
		}
		catch
		{
		}
		StatusMessage = ((num <= 0) ? $"Đã tạo {list.Count} bản vẽ chi tiết dầm và dàn lên Sheet '{viewSheet.SheetNumber}'." : $"Đã tạo {list.Count} bản vẽ chi tiết dầm + {num} bảng thống kê gộp trên Sheet riêng ('{viewSheet.SheetNumber}').");
	}

	private bool ev7CP77p3i8(List<Section2DElementItem> list_12)
	{
		if (list_12 == null || Enumerable.Count(list_12, (Section2DElementItem t) => t != null && t.Category == Section2DCategory.Beam) <= 1)
		{
			return false;
		}
		return Presentation.BeamScheduleMode != Section2DBeamScheduleMode.PerBeam;
	}

	private Section2DPresentationSpec UpdCPOER1bo(bool bool_1)
	{
		if (bool_1)
		{
			Section2DPresentationSpec section2DPresentationSpec = Presentation.Clone();
			section2DPresentationSpec.ShowRebarScheduleTable = false;
			return section2DPresentationSpec;
		}
		return Presentation;
	}

	private List<Tuple<string, Section2DScene>> RjkCPqZO7fC(List<Section2DElementItem> list_12)
	{
		List<Tuple<string, Section2DScene>> list = new List<Tuple<string, Section2DScene>>();
		List<Section2DElementItem> list2 = list_12.Where((Section2DElementItem t) => t != null && t.Category == Section2DCategory.Beam).ToList();
		if (list2.Count != 0)
		{
			if (Presentation.BeamScheduleMode != Section2DBeamScheduleMode.PerLevel)
			{
				List<Section2DElementItem> ilist_ = (from x in list2
					orderby x.LevelName, x.Mark
					select x).ToList();
				list.Add(Tuple.Create("BẢNG THỐNG KÊ CỐT THÉP DẦM", Section2DSceneBuilder.y8VCD9ZHVkk(ilist_, Presentation, "BẢNG THỐNG KÊ CỐT THÉP DẦM")));
			}
			else
			{
				foreach (IGrouping<string, Section2DElementItem> item in from t in list2
					group t by t.LevelName ?? "")
				{
					List<Section2DElementItem> ilist_2 = item.OrderBy((Section2DElementItem x) => x.Mark).ToList();
					string text = ((!string.IsNullOrWhiteSpace(item.Key)) ? ("BẢNG THỐNG KÊ CỐT THÉP DẦM - " + item.Key) : "BẢNG THỐNG KÊ CỐT THÉP DẦM");
					list.Add(Tuple.Create(text, Section2DSceneBuilder.y8VCD9ZHVkk(ilist_2, Presentation, text.ToUpperInvariant())));
				}
			}
			return list;
		}
		return list;
	}

	private List<Section2DSubViewMode> AefCPgqPd9Z(Section2DElementItem section2DElementItem_0, bool bool_1)
	{
		if (!((section2DElementItem_0.Category == Section2DCategory.Beam && Presentation.CreateAllBeamSubViews) & bool_1))
		{
			return new List<Section2DSubViewMode> { ActiveSubView };
		}
		return new List<Section2DSubViewMode>
		{
			Section2DSubViewMode.Section11,
			Section2DSubViewMode.Section22,
			Section2DSubViewMode.Section33
		};
	}

	public void d5qCPaWt1Jl(UIDocument uidocument_1)
	{
		Rl9CRxaEeRF = uidocument_1;
		JwxCRmLS3qH = uidocument_1.Document;
		List<Section2DElementItem> list = (from Section2DElementItem x in (IEnumerable)FilteredElementItems
			where x.IsSelected
			select x).ToList();
		if (list.Count == 0 && SelectedElement != null)
		{
			list.Add(SelectedElement);
		}
		if (list.Count == 0)
		{
			return;
		}
		int num = Math.Max(10, Presentation.ViewScale);
		RevitDraftingRenderer revitDraftingRenderer = new RevitDraftingRenderer(JwxCRmLS3qH, num);
		revitDraftingRenderer.T4ysjDrZVID();
		TitleBlockSymbolItem selectedTitleBlock = SelectedTitleBlock;
		object obj;
		if (selectedTitleBlock == null)
		{
			obj = null;
		}
		else
		{
			obj = selectedTitleBlock.SymbolId;
			if (obj != null)
			{
				goto IL_00a4;
			}
		}
		obj = ElementId.InvalidElementId;
		goto IL_00a4;
		IL_00ba:
		object obj2;
		ElementId elementId_ = (ElementId)obj2;
		ViewSheet viewSheet = null;
		int num2 = 0;
		bool flag = ev7CP77p3i8(list);
		Section2DPresentationSpec section2DPresentationSpec = UpdCPOER1bo(flag);
		List<ViewSheet> WZPRU0V9cf7 = (from id in moTCP3m0yMM()
			select JwxCRmLS3qH.GetElement(id) as ViewSheet into s
			where s != null
			select s).ToList();
		int o8WRU2GyYr2 = 0;
		int Gb5RUfxPZVA = 0;
		Func<ViewSheet> func = () =>
		{
			if (WZPRU0V9cf7.Count == 0)
			{
				return (ViewSheet)null;
			}
			if (o8WRU2GyYr2 < WZPRU0V9cf7.Count)
			{
				return WZPRU0V9cf7[o8WRU2GyYr2++];
			}
			o8WRU2GyYr2++;
			ViewSheet viewSheet2 = null;
			using Transaction transaction = new Transaction(JwxCRmLS3qH, "HT: Nhân bản Sheet để chèn bản vẽ");
			transaction.Start();
			viewSheet2 = new Section2DRevitDrawer(JwxCRmLS3qH).Yb8CbcZHW3r(WZPRU0V9cf7[WZPRU0V9cf7.Count - 1], ++Gb5RUfxPZVA);
			transaction.Commit();
			return viewSheet2;
		};
		ElementId elementId_2;
		foreach (Section2DElementItem hjWRUyE4i5l in list)
		{
			Section2DScene aEXX97CBJkqOyUKQTaV10 = Section2DSceneBuilder.OA3CJkd68EY(hjWRUyE4i5l, (hjWRUyE4i5l.Category == Section2DCategory.Beam) ? section2DPresentationSpec : Presentation, ActiveSubView);
			string string_ = Section2DDraftingViewCreator.nwLCbVromo7(hjWRUyE4i5l, Presentation, ActiveSubView);
			DraftingSheetResult draftingSheetResult2 = revitDraftingRenderer.vJ4sjvsTXyd(aEXX97CBJkqOyUKQTaV10.i9rCBBgLhAf(), string_, elementId_2, func(), (ViewSheet s) =>
			{
				s.Name = "CHI TIẾT 2D - " + hjWRUyE4i5l.Mark;
			}, elementId_);
			if (draftingSheetResult2?.Sheet != null)
			{
				viewSheet = draftingSheetResult2.Sheet;
				hjWRUyE4i5l.StatusText = "Đã xuất Sheet " + draftingSheetResult2.Sheet.SheetNumber;
				num2++;
			}
		}
		if (flag)
		{
			foreach (Tuple<string, Section2DScene> item in RjkCPqZO7fC(list))
			{
				string UPdRUWVoiJm = item.Item1;
				DraftingSheetResult draftingSheetResult3 = revitDraftingRenderer.vJ4sjvsTXyd(item.Item2.i9rCBBgLhAf(), UPdRUWVoiJm, elementId_2, null, (ViewSheet s) =>
				{
					s.Name = UPdRUWVoiJm;
				}, elementId_);
				if (draftingSheetResult3?.Sheet != null)
				{
					viewSheet = draftingSheetResult3.Sheet;
					num2++;
				}
			}
		}
		if (viewSheet != null)
		{
			try
			{
				Rl9CRxaEeRF.ActiveView = viewSheet;
			}
			catch
			{
			}
			StatusMessage = $"Đã xuất {num2} bản vẽ 2D sang Drafting View & Revit Sheet ({viewSheet.SheetNumber}).";
		}
		return;
		IL_00a4:
		elementId_2 = (ElementId)obj;
		ViewTemplateOption selectedViewTemplate = SelectedViewTemplate;
		if (selectedViewTemplate == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = selectedViewTemplate.ViewId;
			if (obj2 != null)
			{
				goto IL_00ba;
			}
		}
		obj2 = ElementId.InvalidElementId;
		goto IL_00ba;
	}

	public void I6cCPKFjkOt(UIDocument uidocument_1)
	{
		Rl9CRxaEeRF = uidocument_1;
		JwxCRmLS3qH = uidocument_1.Document;
		int num = Section2DElementStateStorage.fbpCb5dO2ya(JwxCRmLS3qH, AllElementItems);
		foreach (Section2DElementItem allElementItem in AllElementItems)
		{
			if (string.IsNullOrWhiteSpace(allElementItem.StatusText) || allElementItem.StatusText == "Chưa tạo View")
			{
				allElementItem.StatusText = "Đã lưu cấu hình";
			}
		}
		StatusMessage = ((num <= 0) ? $"Đã lưu tự động toàn bộ {AllElementItems.Count} cấu kiện vào bộ nhớ dự án (Auto-Cache)." : $"Đã lưu thông số thiết kế vào {num} cấu kiện 3D (ExtensibleStorage + Auto-Cache).");
	}

	private void uUvCPEdsJM9()
	{
		List<Section2DElementItem> list = (from Section2DElementItem x in (IEnumerable)FilteredElementItems
			where x.IsSelected
			select x).ToList();
		if (list.Count == 0)
		{
			list = AllElementItems.ToList();
		}
		if (Section2DBarScheduleBuilder.MnDCvCsswlH(list, out var string_, out var string_2))
		{
			StatusMessage = "Đã xuất Bảng Tổng Hợp Thiết Kế & Thống Kê Thép: " + Path.GetFileName(string_) + " & " + Path.GetFileName(string_2);
			try
			{
				if (File.Exists(string_2))
				{
					Process.Start(new ProcessStartInfo(string_2)
					{
						UseShellExecute = true
					});
				}
				return;
			}
			catch
			{
				return;
			}
		}
		StatusMessage = "Không thể xuất bảng thống kê. Vui lòng kiểm tra danh sách cấu kiện.";
	}

	[CompilerGenerated]
	private bool wULCP448ySW(ElementId elementId_0)
	{
		return JwxCRmLS3qH.GetElement(elementId_0) is ViewSheet;
	}

	[CompilerGenerated]
	private void Ni2CPo0qklo(object object_3)
	{
		uLdCRjiYeQI.Request = Section2DStudioRequestId.PickElements;
		OYACRNeyCWY.Raise();
	}

	[CompilerGenerated]
	private void g8oCPkv6VmY(object object_3)
	{
		uLdCRjiYeQI.Request = Section2DStudioRequestId.ScanActiveView;
		OYACRNeyCWY.Raise();
	}

	[CompilerGenerated]
	private void DmJCPAtEpha(object object_3)
	{
		uLdCRjiYeQI.Request = Section2DStudioRequestId.ScanEntireModel;
		OYACRNeyCWY.Raise();
	}

	[CompilerGenerated]
	private void Kc0CPF2gnYS(object object_3)
	{
		L0gCP6LyfB1(bool_1: true);
	}

	[CompilerGenerated]
	private void RbSCPY99Ysu(object object_3)
	{
		L0gCP6LyfB1(bool_1: false);
	}

	[CompilerGenerated]
	private void sdBCPdOnEEt(object object_3)
	{
		cOjCPrKaJdq();
	}

	[CompilerGenerated]
	private void urxCPpEDZxO(object object_3)
	{
		qohCPXBPRxv();
	}

	[CompilerGenerated]
	private void apgCPtVu5pW(object object_3)
	{
		bbqCP2GNuAL();
	}

	[CompilerGenerated]
	private void SSACPzicq6P(object object_3)
	{
		o7dCP0knd1h();
	}

	[CompilerGenerated]
	private void lUOCRV0jqHC(object object_3)
	{
		YkQCPfnqYgX();
	}

	[CompilerGenerated]
	private void wMVCRnU89L5(object object_3)
	{
		uLdCRjiYeQI.Request = Section2DStudioRequestId.CreateSingleSectionView;
		OYACRNeyCWY.Raise();
	}

	[CompilerGenerated]
	private void SKbCRshZFN0(object object_3)
	{
		uLdCRjiYeQI.Request = Section2DStudioRequestId.BatchCreateSectionViews;
		OYACRNeyCWY.Raise();
	}

	[CompilerGenerated]
	private void uuYCRH1cLcV(object object_3)
	{
		uLdCRjiYeQI.Request = Section2DStudioRequestId.ExportToDraftingSheet;
		OYACRNeyCWY.Raise();
	}

	[CompilerGenerated]
	private void MWOCRUI3wVf(object object_3)
	{
		uLdCRjiYeQI.Request = Section2DStudioRequestId.SaveElementsToBim;
		OYACRNeyCWY.Raise();
	}

	[CompilerGenerated]
	private void lnGCRL9oDFH(object object_3)
	{
		uUvCPEdsJM9();
	}

	[CompilerGenerated]
	private void OROCRCSutOH(object object_3)
	{
		uLdCRjiYeQI.Request = Section2DStudioRequestId.PickTargetSheets;
		OYACRNeyCWY.Raise();
	}

	[CompilerGenerated]
	private void IGyCRiD8ooi(object object_3)
	{
		CloseAction?.Invoke();
	}

	[CompilerGenerated]
	private bool M0VCReISKlw(Section2DElementItem section2DElementItem_0)
	{
		return section2DElementItem_0.Category == ActiveCategory;
	}

	[CompilerGenerated]
	private bool rFJCRlWWaE1(Section2DElementItem section2DElementItem_0)
	{
		if (section2DElementItem_0.ElementIds == null)
		{
			return false;
		}
		return section2DElementItem_0.ElementIds.Any((ElementId elementId_0) => JwxCRmLS3qH.GetElement(elementId_0) != null);
	}

	[CompilerGenerated]
	private bool joyCRMYF656(ElementId elementId_0)
	{
		return JwxCRmLS3qH.GetElement(elementId_0) != null;
	}

	[CompilerGenerated]
	private bool gQ5CR9HXBfi(ElementId elementId_0)
	{
		return JwxCRmLS3qH.GetElement(elementId_0) != null;
	}

	internal static bool LmmuU4wE4bm0xfsfbvv4()
	{
		return wmM70RwEEBb2Cy7Bhiyc == null;
	}
}
