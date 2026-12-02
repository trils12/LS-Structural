using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.RevitToCadBridge.Models;
using HtStructural.Addin.UI.Controls;
using Microsoft.Win32;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.RevitToCadBridge.UI;

public sealed class RevitToCadBridgeViewModel : ObservableObject
{
	private readonly RevitToCadBridgeHandler z6seBZcxlsi;

	private readonly ExternalEvent imteBPJT9y6;

	private readonly List<long> U7CeBR4JkN9 = new List<long>();

	private readonly StringBuilder yLLeBJKkjGK = new StringBuilder();

	private string jMDeBDVQX4y = "RevitProject";

	private bool d4neBbZikRt;

	private int Jc5eBvYxa6C = 9877;

	private string hQqeBBMhwqY = "9877";

	private string kbCeBGRp724 = "Đang kiểm tra kết nối AutoCAD...";

	private BridgeScopeMode MgkeBhNUqrO = BridgeScopeMode.EntireModel;

	private bool ajoeBwDpMkm = true;

	private bool TFyeBQlB8R9 = true;

	private bool i4qeB6FI9Wa;

	private bool WCIeBruShrH;

	private bool fCHeBXdBZgv;

	private bool HrteB0qbCPB;

	private bool nhqeB2ftyMi;

	private bool CujeBfQm6jM;

	private RevitToCadBridgeLabeledOption<BridgeRebarSourceMode> HTIeBIl3F7x;

	private RevitToCadBridgeLabeledOption<BridgeSheetPaper> APCeBy1JpM5;

	private string K7weBSmON3y = "100";

	private string FIJeBWtk95K = "50";

	private string Ds1eB8Uutj9 = "25";

	private string bY0eB5i3SZU = "B25";

	private string HAreBuC8Tg1 = "CB400-V";

	private string k53eB1aEhgL = "CB300-V";

	private bool CNpeB7SBukZ;

	private string nDIeBOkcxo8 = "Chế độ Quản lý HTBIM (Khuyên dùng): Gửi mô hình 3D & Mặt bằng sang cửa sổ HTBIM trên AutoCAD, giữ ModelSpace phẳng Z=0.";

	private StatusLevel ssxeBqKHbIO;

	private string FwAeBgIFynR = "";

	[CompilerGenerated]
	private Action ppyeBavwbIo;

	[CompilerGenerated]
	private readonly ObservableCollection<BridgeLevelOption> PA0eBKHQFdt;

	[CompilerGenerated]
	private readonly IReadOnlyList<RevitToCadBridgeLabeledOption<BridgeRebarSourceMode>> YyreBEpuEQw;

	[CompilerGenerated]
	private readonly IReadOnlyList<RevitToCadBridgeLabeledOption<BridgeSheetPaper>> HQZeB4DyK0d;

	[CompilerGenerated]
	private readonly IReadOnlyList<string> J9WeBoFa89k;

	[CompilerGenerated]
	private readonly IReadOnlyList<string> T58eBkWXD95;

	[CompilerGenerated]
	private readonly IReadOnlyList<string> J5ReBAjc6h5;

	[CompilerGenerated]
	private readonly IReadOnlyList<string> kAgeBF9bqZh;

	[CompilerGenerated]
	private readonly IReadOnlyList<string> YHpeBYFsvko;

	[CompilerGenerated]
	private readonly IReadOnlyList<string> sGMeBdvAVkv;

	[CompilerGenerated]
	private readonly ICommand oBLeBpe0COe;

	[CompilerGenerated]
	private readonly ICommand KEqeBtq8EsP;

	[CompilerGenerated]
	private readonly ICommand m3NeBzGGhM3;

	[CompilerGenerated]
	private readonly ICommand FY4eGVFaYuS;

	[CompilerGenerated]
	private readonly ICommand wRAeGne4WVe;

	[CompilerGenerated]
	private readonly ICommand CdReGsUYBDT;

	[CompilerGenerated]
	private readonly ICommand bJMeGHj2WDW;

	[CompilerGenerated]
	private readonly ICommand CSReGUTExfT;

	[CompilerGenerated]
	private readonly ICommand C4LeGLPvBQD;

	[CompilerGenerated]
	private readonly ICommand F9aeGCSUiam;

	[CompilerGenerated]
	private readonly ICommand o8SeGiLN5ge;

	[CompilerGenerated]
	private readonly ICommand LRjeGe2pVtn;

	internal static object yL08M5QjvCUd3X6VfRn7;

	public Action RequestClose
	{
		[CompilerGenerated]
		get
		{
			return ppyeBavwbIo;
		}
		[CompilerGenerated]
		set
		{
			ppyeBavwbIo = value;
		}
	}

	public ObservableCollection<BridgeLevelOption> Levels
	{
		[CompilerGenerated]
		get
		{
			return PA0eBKHQFdt;
		}
	}

	public IReadOnlyList<RevitToCadBridgeLabeledOption<BridgeRebarSourceMode>> RebarSourceOptions
	{
		[CompilerGenerated]
		get
		{
			return YyreBEpuEQw;
		}
	}

	public IReadOnlyList<RevitToCadBridgeLabeledOption<BridgeSheetPaper>> SheetPaperOptions
	{
		[CompilerGenerated]
		get
		{
			return HQZeB4DyK0d;
		}
	}

	public IReadOnlyList<string> PlanScalePresets
	{
		[CompilerGenerated]
		get
		{
			return J9WeBoFa89k;
		}
	}

	public IReadOnlyList<string> ElevationScalePresets
	{
		[CompilerGenerated]
		get
		{
			return T58eBkWXD95;
		}
	}

	public IReadOnlyList<string> SectionScalePresets
	{
		[CompilerGenerated]
		get
		{
			return J5ReBAjc6h5;
		}
	}

	public IReadOnlyList<string> ConcreteGrades
	{
		[CompilerGenerated]
		get
		{
			return kAgeBF9bqZh;
		}
	}

	public IReadOnlyList<string> MainSteelGrades
	{
		[CompilerGenerated]
		get
		{
			return YHpeBYFsvko;
		}
	}

	public IReadOnlyList<string> StirrupSteelGrades
	{
		[CompilerGenerated]
		get
		{
			return sGMeBdvAVkv;
		}
	}

	public ICommand CheckConnectionCommand
	{
		[CompilerGenerated]
		get
		{
			return oBLeBpe0COe;
		}
	}

	public ICommand RefreshRevitCommand
	{
		[CompilerGenerated]
		get
		{
			return KEqeBtq8EsP;
		}
	}

	public ICommand PickElementsCommand
	{
		[CompilerGenerated]
		get
		{
			return m3NeBzGGhM3;
		}
	}

	public ICommand ClearPickedCommand
	{
		[CompilerGenerated]
		get
		{
			return FY4eGVFaYuS;
		}
	}

	public ICommand SelectAllLevelsCommand
	{
		[CompilerGenerated]
		get
		{
			return wRAeGne4WVe;
		}
	}

	public ICommand UnselectAllLevelsCommand
	{
		[CompilerGenerated]
		get
		{
			return CdReGsUYBDT;
		}
	}

	public ICommand SelectOnly3DModeCommand
	{
		[CompilerGenerated]
		get
		{
			return bJMeGHj2WDW;
		}
	}

	public ICommand SelectAll3DAnd2DCommand
	{
		[CompilerGenerated]
		get
		{
			return CSReGUTExfT;
		}
	}

	public ICommand SelectOnly2DModeCommand
	{
		[CompilerGenerated]
		get
		{
			return C4LeGLPvBQD;
		}
	}

	public ICommand ExportJsonCommand
	{
		[CompilerGenerated]
		get
		{
			return F9aeGCSUiam;
		}
	}

	public ICommand PushToCadCommand
	{
		[CompilerGenerated]
		get
		{
			return o8SeGiLN5ge;
		}
	}

	public ICommand CloseCommand
	{
		[CompilerGenerated]
		get
		{
			return LRjeGe2pVtn;
		}
	}

	public bool IsCadOnline
	{
		get
		{
			return d4neBbZikRt;
		}
		private set
		{
			if (d4neBbZikRt != value)
			{
				d4neBbZikRt = value;
				OnPropertyChanged("IsCadOnline");
			}
		}
	}

	public string ConnectionStatusText
	{
		get
		{
			return kbCeBGRp724;
		}
		private set
		{
			if (kbCeBGRp724 != value)
			{
				kbCeBGRp724 = value;
				OnPropertyChanged("ConnectionStatusText");
			}
		}
	}

	public string PreferredPortText
	{
		get
		{
			return hQqeBBMhwqY;
		}
		set
		{
			if (hQqeBBMhwqY != value)
			{
				hQqeBBMhwqY = value ?? "9877";
				OnPropertyChanged("PreferredPortText");
			}
		}
	}

	public BridgeScopeMode Scope
	{
		get
		{
			return MgkeBhNUqrO;
		}
		set
		{
			if (MgkeBhNUqrO != value)
			{
				MgkeBhNUqrO = value;
				OnPropertyChanged("Scope");
				OnPropertyChanged("IsEntireModelScope");
				OnPropertyChanged("IsSelectedLevelsScope");
				OnPropertyChanged("IsSelectionScope");
			}
		}
	}

	public bool IsEntireModelScope
	{
		get
		{
			return MgkeBhNUqrO == BridgeScopeMode.EntireModel;
		}
		set
		{
			if (value)
			{
				Scope = BridgeScopeMode.EntireModel;
			}
		}
	}

	public bool IsSelectedLevelsScope
	{
		get
		{
			return MgkeBhNUqrO == BridgeScopeMode.SelectedLevels;
		}
		set
		{
			if (value)
			{
				Scope = BridgeScopeMode.SelectedLevels;
			}
		}
	}

	public bool IsSelectionScope
	{
		get
		{
			return MgkeBhNUqrO == BridgeScopeMode.Selection;
		}
		set
		{
			if (value)
			{
				Scope = BridgeScopeMode.Selection;
			}
		}
	}

	public string SelectionSummaryText
	{
		get
		{
			if (U7CeBR4JkN9.Count <= 0)
			{
				return "Chưa chọn cấu kiện 3D trên màn hình";
			}
			return $"Đã chọn: {U7CeBR4JkN9.Count} cấu kiện 3D";
		}
	}

	public bool IncludeBim3DFrame
	{
		get
		{
			return ajoeBwDpMkm;
		}
		set
		{
			if (ajoeBwDpMkm != value)
			{
				ajoeBwDpMkm = value;
				OnPropertyChanged("IncludeBim3DFrame");
			}
		}
	}

	public bool IncludeBim3DGridsAndTags
	{
		get
		{
			return TFyeBQlB8R9;
		}
		set
		{
			if (TFyeBQlB8R9 != value)
			{
				TFyeBQlB8R9 = value;
				OnPropertyChanged("IncludeBim3DGridsAndTags");
			}
		}
	}

	public bool IncludeStructuralPlans
	{
		get
		{
			return i4qeB6FI9Wa;
		}
		set
		{
			if (i4qeB6FI9Wa != value)
			{
				i4qeB6FI9Wa = value;
				OnPropertyChanged("IncludeStructuralPlans");
			}
		}
	}

	public bool IncludeFoundationPlan
	{
		get
		{
			return WCIeBruShrH;
		}
		set
		{
			if (WCIeBruShrH != value)
			{
				WCIeBruShrH = value;
				OnPropertyChanged("IncludeFoundationPlan");
			}
		}
	}

	public bool IncludeBeamDetails
	{
		get
		{
			return fCHeBXdBZgv;
		}
		set
		{
			if (fCHeBXdBZgv != value)
			{
				fCHeBXdBZgv = value;
				OnPropertyChanged("IncludeBeamDetails");
			}
		}
	}

	public bool IncludeColumnDetails
	{
		get
		{
			return HrteB0qbCPB;
		}
		set
		{
			if (HrteB0qbCPB != value)
			{
				HrteB0qbCPB = value;
				OnPropertyChanged("IncludeColumnDetails");
			}
		}
	}

	public bool IncludeFoundationDetails
	{
		get
		{
			return nhqeB2ftyMi;
		}
		set
		{
			if (nhqeB2ftyMi != value)
			{
				nhqeB2ftyMi = value;
				OnPropertyChanged("IncludeFoundationDetails");
			}
		}
	}

	public bool IncludeCombinedSchedule
	{
		get
		{
			return CujeBfQm6jM;
		}
		set
		{
			if (CujeBfQm6jM != value)
			{
				CujeBfQm6jM = value;
				OnPropertyChanged("IncludeCombinedSchedule");
			}
		}
	}

	public RevitToCadBridgeLabeledOption<BridgeRebarSourceMode> SelectedRebarSource
	{
		get
		{
			return HTIeBIl3F7x;
		}
		set
		{
			if (value != null && HTIeBIl3F7x != value)
			{
				HTIeBIl3F7x = value;
				OnPropertyChanged("SelectedRebarSource");
			}
		}
	}

	public RevitToCadBridgeLabeledOption<BridgeSheetPaper> SelectedSheetPaper
	{
		get
		{
			return APCeBy1JpM5;
		}
		set
		{
			if (value != null && APCeBy1JpM5 != value)
			{
				APCeBy1JpM5 = value;
				OnPropertyChanged("SelectedSheetPaper");
			}
		}
	}

	public string PlanScaleText
	{
		get
		{
			return K7weBSmON3y;
		}
		set
		{
			if (K7weBSmON3y != value)
			{
				K7weBSmON3y = value ?? "100";
				OnPropertyChanged("PlanScaleText");
			}
		}
	}

	public string ElevationScaleText
	{
		get
		{
			return FIJeBWtk95K;
		}
		set
		{
			if (FIJeBWtk95K != value)
			{
				FIJeBWtk95K = value ?? "50";
				OnPropertyChanged("ElevationScaleText");
			}
		}
	}

	public string SectionScaleText
	{
		get
		{
			return Ds1eB8Uutj9;
		}
		set
		{
			if (Ds1eB8Uutj9 != value)
			{
				Ds1eB8Uutj9 = value ?? "25";
				OnPropertyChanged("SectionScaleText");
			}
		}
	}

	public string ConcreteGrade
	{
		get
		{
			return bY0eB5i3SZU;
		}
		set
		{
			if (bY0eB5i3SZU != value)
			{
				bY0eB5i3SZU = value ?? "B25";
				OnPropertyChanged("ConcreteGrade");
			}
		}
	}

	public string MainSteelGrade
	{
		get
		{
			return HAreBuC8Tg1;
		}
		set
		{
			if (HAreBuC8Tg1 != value)
			{
				HAreBuC8Tg1 = value ?? "CB400-V";
				OnPropertyChanged("MainSteelGrade");
			}
		}
	}

	public string StirrupSteelGrade
	{
		get
		{
			return k53eB1aEhgL;
		}
		set
		{
			if (k53eB1aEhgL != value)
			{
				k53eB1aEhgL = value ?? "CB300-V";
				OnPropertyChanged("StirrupSteelGrade");
			}
		}
	}

	public bool IsBusy
	{
		get
		{
			return CNpeB7SBukZ;
		}
		private set
		{
			if (CNpeB7SBukZ != value)
			{
				CNpeB7SBukZ = value;
				OnPropertyChanged("IsBusy");
				OnPropertyChanged("IsIdle");
				CommandManager.InvalidateRequerySuggested();
			}
		}
	}

	public bool IsIdle => !CNpeB7SBukZ;

	public string StatusMessage
	{
		get
		{
			return nDIeBOkcxo8;
		}
		private set
		{
			if (nDIeBOkcxo8 != value)
			{
				nDIeBOkcxo8 = value;
				OnPropertyChanged("StatusMessage");
			}
		}
	}

	public StatusLevel FooterStatusType
	{
		get
		{
			return ssxeBqKHbIO;
		}
		private set
		{
			if (ssxeBqKHbIO != value)
			{
				ssxeBqKHbIO = value;
				OnPropertyChanged("FooterStatusType");
			}
		}
	}

	public string SyncLogText
	{
		get
		{
			return FwAeBgIFynR;
		}
		private set
		{
			if (FwAeBgIFynR != value)
			{
				FwAeBgIFynR = value;
				OnPropertyChanged("SyncLogText");
			}
		}
	}

	public RevitToCadBridgeViewModel(RevitToCadBridgeHandler revitToCadBridgeHandler_1, ExternalEvent externalEvent_1, Document document_0, UIDocument uidocument_0)
	{
		z6seBZcxlsi = revitToCadBridgeHandler_1 ?? throw new ArgumentNullException("handler");
		imteBPJT9y6 = externalEvent_1 ?? throw new ArgumentNullException("externalEvent");
		PA0eBKHQFdt = new ObservableCollection<BridgeLevelOption>();
		YyreBEpuEQw = new List<RevitToCadBridgeLabeledOption<BridgeRebarSourceMode>>
		{
			new RevitToCadBridgeLabeledOption<BridgeRebarSourceMode>(BridgeRebarSourceMode.PreferRevit3DRebar, "Ưu tiên đọc thép 3D Revit (nếu có)"),
			new RevitToCadBridgeLabeledOption<BridgeRebarSourceMode>(BridgeRebarSourceMode.GeometryOnlyAutoTcvn, "Chỉ lấy hình học 3D - Tự sinh thép TCVN")
		};
		HTIeBIl3F7x = RebarSourceOptions[0];
		HQZeB4DyK0d = new List<RevitToCadBridgeLabeledOption<BridgeSheetPaper>>
		{
			new RevitToCadBridgeLabeledOption<BridgeSheetPaper>(BridgeSheetPaper.A3, "Khung A3"),
			new RevitToCadBridgeLabeledOption<BridgeSheetPaper>(BridgeSheetPaper.A1, "Khung A1"),
			new RevitToCadBridgeLabeledOption<BridgeSheetPaper>(BridgeSheetPaper.None, "Xếp tự do ModelSpace")
		};
		APCeBy1JpM5 = SheetPaperOptions[0];
		J9WeBoFa89k = new string[5] { "50", "75", "100", "150", "200" };
		T58eBkWXD95 = new string[4] { "25", "50", "75", "100" };
		J5ReBAjc6h5 = new string[4] { "20", "25", "30", "50" };
		kAgeBF9bqZh = new string[5] { "B20", "B25", "B30", "B35", "B40" };
		YHpeBYFsvko = new string[3] { "CB300-V", "CB400-V", "CB500-V" };
		sGMeBdvAVkv = new string[4] { "CB240-T", "CB300-T", "CB300-V", "CB400-V" };
		oBLeBpe0COe = new RelayCommand((object object_2) =>
		{
			VN7evGpRDkd();
		}, (object object_2) => IsIdle);
		KEqeBtq8EsP = new RelayCommand((object object_2) =>
		{
			fLpevIE0Lmn();
		}, (object object_2) => IsIdle);
		m3NeBzGGhM3 = new RelayCommand((object object_2) =>
		{
			SL8evynoluS();
		}, (object object_2) => IsIdle);
		FY4eGVFaYuS = new RelayCommand((object object_2) =>
		{
			wdmevr0cQHl();
		}, (object object_2) => IsIdle && U7CeBR4JkN9.Count > 0);
		wRAeGne4WVe = new RelayCommand((object object_2) =>
		{
			JbZevXUmNnB(bool_10: true);
		}, (object object_2) => IsIdle);
		CdReGsUYBDT = new RelayCommand((object object_2) =>
		{
			JbZevXUmNnB(bool_10: false);
		}, (object object_2) => IsIdle);
		bJMeGHj2WDW = new RelayCommand((object object_2) =>
		{
			B8wev0XKkZM();
		}, (object object_2) => IsIdle);
		CSReGUTExfT = new RelayCommand((object object_2) =>
		{
			caAev2hW9ag();
		}, (object object_2) => IsIdle);
		C4LeGLPvBQD = new RelayCommand((object object_2) =>
		{
			AJhevf0cD3w();
		}, (object object_2) => IsIdle);
		F9aeGCSUiam = new RelayCommand((object object_2) =>
		{
			jorev8qlABE();
		}, (object object_2) => IsIdle);
		o8SeGiLN5ge = new RelayCommand((object object_2) =>
		{
			oFfevWW1fN8();
		}, (object object_2) => IsIdle);
		LRjeGe2pVtn = new RelayCommand((object object_2) =>
		{
			RequestClose?.Invoke();
		});
		if (document_0 != null)
		{
			List<BridgeLevelItem> ilist_ = RevitToCadBridgeHandler.Wc0ebdPjtHe(document_0);
			List<long> ilist_2 = RevitToCadBridgeHandler.uZ1ebphAmfl(document_0, uidocument_0);
			lmXevw2vASZ(document_0.Title ?? "RevitProject", ilist_, ilist_2, bool_10: false);
		}
		YMnev4Vw4tG("Khởi tạo công cụ Đẩy 3D Revit sang AutoCAD (Dự án: " + jMDeBDVQX4y + ").");
		YMnev4Vw4tG("Mặc định: Chế độ 'Quản lý HTBIM' (mở trực tiếp cửa sổ HTBIM trong AutoCAD hoặc xuất .htcad.json, giữ ModelSpace phẳng Z=0).");
	}

	public int X2revBnN770()
	{
		if (!int.TryParse((hQqeBBMhwqY ?? "").Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) || result < 1024 || result > 65535)
		{
			return 9877;
		}
		return result;
	}

	public void VN7evGpRDkd()
	{
		int onFJssuZRGE = X2revBnN770();
		ConnectionStatusText = "Đang dò kết nối AutoCAD/ZWCAD (cổng " + onFJssuZRGE + "..)...";
		Task.Run(() =>
		{
			CadServiceStatus tYYJsLSalpm = null;
			try
			{
				tYYJsLSalpm = CadJsonRpcClient.sVFeGaSf4bv(onFJssuZRGE);
			}
			catch (Exception ex)
			{
				tYYJsLSalpm = new CadServiceStatus
				{
					IsOnline = false,
					Error = ex.Message
				};
			}
			if (Application.Current != null && ((DispatcherObject)Application.Current).Dispatcher != null)
			{
				((DispatcherObject)Application.Current).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
				{
					NyyevhhUQJB(tYYJsLSalpm);
				}), Array.Empty<object>());
			}
			else
			{
				NyyevhhUQJB(tYYJsLSalpm);
			}
		});
	}

	public void NyyevhhUQJB(CadServiceStatus cadServiceStatus_0)
	{
		if (cadServiceStatus_0 == null || !cadServiceStatus_0.IsOnline)
		{
			IsCadOnline = false;
			ConnectionStatusText = "Chưa mở AutoCAD - Có thể Xuất File JSON";
			return;
		}
		IsCadOnline = true;
		Jc5eBvYxa6C = cadServiceStatus_0.Port;
		string arg = (string.IsNullOrWhiteSpace(cadServiceStatus_0.Platform) ? "AutoCAD" : cadServiceStatus_0.Platform);
		string arg2 = (string.IsNullOrWhiteSpace(cadServiceStatus_0.DrawingName) ? "Drawing1.dwg" : cadServiceStatus_0.DrawingName);
		ConnectionStatusText = $"Đang kết nối {arg}: {arg2} (Cổng {cadServiceStatus_0.Port})";
	}

	public void lmXevw2vASZ(string string_11, IList<BridgeLevelItem> ilist_0, IList<long> ilist_1, bool bool_10)
	{
		if (!string.IsNullOrWhiteSpace(string_11))
		{
			jMDeBDVQX4y = string_11.Trim();
		}
		HashSet<long> hashSet = new HashSet<long>();
		for (int i = 0; i < Levels.Count; i++)
		{
			if (!Levels[i].IsSelected)
			{
				hashSet.Add(Levels[i].LevelIdValue);
			}
		}
		Levels.Clear();
		if (ilist_0 != null)
		{
			for (int j = 0; j < ilist_0.Count; j++)
			{
				BridgeLevelItem bridgeLevelItem2 = ilist_0[j];
				Levels.Add(new BridgeLevelOption
				{
					LevelIdValue = bridgeLevelItem2.LevelIdValue,
					Name = bridgeLevelItem2.Name,
					ElevationMm = bridgeLevelItem2.ElevationMm,
					IsSelected = (!hashSet.Contains(bridgeLevelItem2.LevelIdValue) && bridgeLevelItem2.IsSelected)
				});
			}
		}
		if (ilist_1 == null || ilist_1.Count <= 0)
		{
			if (!bool_10)
			{
				U7CeBR4JkN9.Clear();
			}
		}
		else
		{
			U7CeBR4JkN9.Clear();
			U7CeBR4JkN9.AddRange(ilist_1);
			Scope = BridgeScopeMode.Selection;
		}
		OnPropertyChanged("SelectionSummaryText");
		CommandManager.InvalidateRequerySuggested();
	}

	public void gUJevQv40Vj(IList<long> ilist_0)
	{
		U7CeBR4JkN9.Clear();
		if (ilist_0 != null)
		{
			for (int i = 0; i < ilist_0.Count; i++)
			{
				if (ilist_0[i] > 0L)
				{
					U7CeBR4JkN9.Add(ilist_0[i]);
				}
			}
		}
		OnPropertyChanged("SelectionSummaryText");
		CommandManager.InvalidateRequerySuggested();
		if (U7CeBR4JkN9.Count <= 0)
		{
			neceva6gV9J("Không có cấu kiện kết cấu 3D nào trong vùng quét chọn.", StatusLevel.Warning);
			YMnev4Vw4tG("Không có cấu kiện hợp lệ nào được chọn.");
		}
		else
		{
			Scope = BridgeScopeMode.Selection;
			neceva6gV9J($"Đã chọn {U7CeBR4JkN9.Count} cấu kiện 3D từ màn hình Revit.", StatusLevel.Success);
			YMnev4Vw4tG($"Đã chọn {U7CeBR4JkN9.Count} cấu kiện 3D để triển khai.");
		}
	}

	public void mVGev6jAtrD()
	{
		neceva6gV9J("Đã hủy thao tác chọn đối tượng trên màn hình.", StatusLevel.Info);
		YMnev4Vw4tG("Đã hủy chọn đối tượng (ESC).");
	}

	private void wdmevr0cQHl()
	{
		U7CeBR4JkN9.Clear();
		OnPropertyChanged("SelectionSummaryText");
		if (Scope == BridgeScopeMode.Selection)
		{
			Scope = BridgeScopeMode.EntireModel;
		}
		neceva6gV9J("Đã xóa danh sách chọn đối tượng, chuyển về Toàn bộ mô hình.", StatusLevel.Info);
		CommandManager.InvalidateRequerySuggested();
	}

	private void JbZevXUmNnB(bool bool_10)
	{
		for (int i = 0; i < Levels.Count; i++)
		{
			Levels[i].IsSelected = bool_10;
		}
	}

	private void B8wev0XKkZM()
	{
		IncludeBim3DFrame = true;
		IncludeBim3DGridsAndTags = true;
		IncludeStructuralPlans = false;
		IncludeFoundationPlan = false;
		IncludeBeamDetails = false;
		IncludeColumnDetails = false;
		IncludeFoundationDetails = false;
		IncludeCombinedSchedule = false;
		neceva6gV9J("Chế độ Quản lý HTBIM (Khuyên dùng): Mở cửa sổ HTBIM trong AutoCAD quản lý 3D & Mặt bằng, giữ ModelSpace phẳng Z=0.", StatusLevel.Info);
	}

	private void caAev2hW9ag()
	{
		IncludeBim3DFrame = true;
		IncludeBim3DGridsAndTags = true;
		IncludeStructuralPlans = true;
		IncludeFoundationPlan = true;
		IncludeBeamDetails = true;
		IncludeColumnDetails = true;
		IncludeFoundationDetails = true;
		IncludeCombinedSchedule = true;
		neceva6gV9J("Chế độ HTBIM + Vẽ 2D: Vừa mở cửa sổ HTBIM vừa vẽ sẵn toàn bộ bản vẽ 2D ra ModelSpace (Z=0).", StatusLevel.Info);
	}

	private void AJhevf0cD3w()
	{
		IncludeBim3DFrame = false;
		IncludeStructuralPlans = true;
		IncludeFoundationPlan = true;
		IncludeBeamDetails = true;
		IncludeColumnDetails = true;
		IncludeFoundationDetails = true;
		IncludeCombinedSchedule = true;
		neceva6gV9J("Chế độ Chỉ Vẽ 2D: Xuất trực tiếp mặt bằng kết cấu và chi tiết thép 2D ra ModelSpace.", StatusLevel.Info);
	}

	private void fLpevIE0Lmn()
	{
		z6seBZcxlsi.a1Kebk7PAAx();
		imteBPJT9y6.Raise();
		VN7evGpRDkd();
		neceva6gV9J("Đang đọc lại danh sách tầng và lựa chọn từ Revit...", StatusLevel.Info);
	}

	private void SL8evynoluS()
	{
		z6seBZcxlsi.n1gebAQClRd();
		imteBPJT9y6.Raise();
	}

	private bool V9eevSjA20Z(out BridgeExportOptions bridgeExportOptions_0)
	{
		bridgeExportOptions_0 = CNMev5ZElBh();
		if (bridgeExportOptions_0.IncludeBim3DFrame || bridgeExportOptions_0.IncludeStructuralPlans || bridgeExportOptions_0.IncludeFoundationPlan || bridgeExportOptions_0.IncludeBeamDetails || bridgeExportOptions_0.IncludeColumnDetails || bridgeExportOptions_0.IncludeFoundationDetails)
		{
			if (bridgeExportOptions_0.Scope != BridgeScopeMode.SelectedLevels || bridgeExportOptions_0.SelectedLevelIds.Count != 0)
			{
				return true;
			}
			EJpevqwWI3c("Vui lòng tích chọn ít nhất 1 tầng trong danh sách tầng Revit.");
			return false;
		}
		EJpevqwWI3c("Vui lòng tích chọn cửa sổ quản lý HTBIM hoặc ít nhất 1 hạng mục vẽ 2D.");
		return false;
	}

	private void oFfevWW1fN8()
	{
		if (V9eevSjA20Z(out var nrJxSRerfkaUMZMPMwdQ_))
		{
			int int_ = ((d4neBbZikRt && Jc5eBvYxa6C > 0) ? Jc5eBvYxa6C : X2revBnN770());
			z6seBZcxlsi.XrGebFgKCVe(nrJxSRerfkaUMZMPMwdQ_, int_);
			imteBPJT9y6.Raise();
		}
	}

	private void jorev8qlABE()
	{
		if (V9eevSjA20Z(out var nrJxSRerfkaUMZMPMwdQ_))
		{
			string text = bKGevkpHWcU(jMDeBDVQX4y);
			SaveFileDialog saveFileDialog = new SaveFileDialog
			{
				Title = "Xuất gói mô hình BIM Revit cho AutoCAD HTBIM (.htcad.json)",
				Filter = "HT Structural CAD Bundle (*.htcad.json)|*.htcad.json|JSON Files (*.json)|*.json",
				DefaultExt = ".htcad.json",
				FileName = text + ".htcad.json",
				AddExtension = true,
				OverwritePrompt = true
			};
			if (saveFileDialog.ShowDialog() == true && !string.IsNullOrWhiteSpace(saveFileDialog.FileName))
			{
				z6seBZcxlsi.gkRebYTiahc(nrJxSRerfkaUMZMPMwdQ_, saveFileDialog.FileName);
				imteBPJT9y6.Raise();
			}
		}
	}

	public BridgeExportOptions CNMev5ZElBh()
	{
		List<long> list = new List<long>();
		for (int i = 0; i < Levels.Count; i++)
		{
			if (Levels[i].IsSelected && Levels[i].LevelIdValue > 0L)
			{
				list.Add(Levels[i].LevelIdValue);
			}
		}
		List<long> preselectedElementIds = new List<long>(U7CeBR4JkN9);
		return new BridgeExportOptions
		{
			Scope = MgkeBhNUqrO,
			SelectedLevelIds = list,
			PreselectedElementIds = preselectedElementIds,
			RebarMode = ((HTIeBIl3F7x == null) ? BridgeRebarSourceMode.PreferRevit3DRebar : HTIeBIl3F7x.Value),
			IncludeBim3DFrame = ajoeBwDpMkm,
			IncludeBim3DGridsAndTags = TFyeBQlB8R9,
			IncludeStructuralPlans = i4qeB6FI9Wa,
			IncludeFoundationPlan = WCIeBruShrH,
			IncludeBeamDetails = fCHeBXdBZgv,
			IncludeColumnDetails = HrteB0qbCPB,
			IncludeFoundationDetails = nhqeB2ftyMi,
			IncludeCombinedSchedule = CujeBfQm6jM,
			SheetPaper = ((APCeBy1JpM5 == null) ? BridgeSheetPaper.A3 : APCeBy1JpM5.Value),
			PlanScale = Phpevo2Q9gA(K7weBSmON3y, 100.0),
			ElevationScale = Phpevo2Q9gA(FIJeBWtk95K, 50.0),
			SectionScale = Phpevo2Q9gA(Ds1eB8Uutj9, 25.0),
			ConcreteGrade = ((!string.IsNullOrWhiteSpace(bY0eB5i3SZU)) ? bY0eB5i3SZU.Trim() : "B25"),
			MainSteelGrade = (string.IsNullOrWhiteSpace(HAreBuC8Tg1) ? "CB400-V" : HAreBuC8Tg1.Trim()),
			StirrupSteelGrade = (string.IsNullOrWhiteSpace(k53eB1aEhgL) ? "CB300-V" : k53eB1aEhgL.Trim()),
			ProjectName = jMDeBDVQX4y,
			OriginXMm = 0.0,
			OriginYMm = 0.0
		};
	}

	public void zVoevuL0SCv(bool bool_10, string string_11)
	{
		IsBusy = bool_10;
		if (!string.IsNullOrWhiteSpace(string_11))
		{
			neceva6gV9J(string_11, StatusLevel.Info);
		}
	}

	public void Y3oev1bmLwi(BridgeBundleResult bridgeBundleResult_0)
	{
		IsBusy = false;
		jYtevK7tFXs(bridgeBundleResult_0?.Warnings);
		string string_ = "Không tìm thấy cấu kiện 3D phù hợp trong phạm vi đã chọn.";
		neceva6gV9J(string_, StatusLevel.Warning);
		YMnev4Vw4tG(string_);
	}

	public void uWLev7OlF6W(BridgeBundleResult bridgeBundleResult_0, CadServiceStatus cadServiceStatus_0, Dictionary<string, object> dictionary_0)
	{
		IsBusy = false;
		double num = S1nevFdivnm(dictionary_0, "totalSteelKg", "totalWeight", "totalRebarWeightKg", "rebarWeightKg");
		double num2 = S1nevFdivnm(dictionary_0, "totalConcreteM3");
		int num3 = mg0evYfnluN(dictionary_0, "entityCount", "totalEntities");
		int num4 = bridgeBundleResult_0.PlanCount + bridgeBundleResult_0.BeamCount + bridgeBundleResult_0.ColumnCount + bridgeBundleResult_0.FoundationCount;
		string text = (string.IsNullOrWhiteSpace(cadServiceStatus_0.DrawingName) ? "AutoCAD" : cadServiceStatus_0.DrawingName);
		string string_;
		if (bridgeBundleResult_0.Bim3DElementCount <= 0 || num4 != 0)
		{
			string text2 = ((bridgeBundleResult_0.Bim3DElementCount <= 0) ? "" : string.Format(CultureInfo.InvariantCulture, "HTBIM: {0} | ", bridgeBundleResult_0.Bim3DElementCount));
			string text3 = ((num <= 0.01) ? "" : string.Format(CultureInfo.InvariantCulture, " | Tổng thép: {0:F1} kg", num));
			string text4 = ((num2 <= 0.001) ? "" : string.Format(CultureInfo.InvariantCulture, " | BT: {0:F2} m3", num2));
			string text5 = ((num3 <= 0) ? "" : string.Format(CultureInfo.InvariantCulture, " ({0} đối tượng 2D)", num3));
			string_ = $"Đã đẩy sang {text} (Cổng {cadServiceStatus_0.Port}): {text2}MB: {bridgeBundleResult_0.PlanCount} | Dầm: {bridgeBundleResult_0.BeamCount} | Cột: {bridgeBundleResult_0.ColumnCount} | Móng: {bridgeBundleResult_0.FoundationCount}{text3}{text4}{text5}";
		}
		else
		{
			string_ = $"Đã đẩy sang {text} (Cổng {cadServiceStatus_0.Port}) -> Đã mở cửa sổ HTBIM ({bridgeBundleResult_0.Bim3DElementCount} cấu kiện BIM, giữ CAD phẳng Z=0).";
		}
		YMnev4Vw4tG(string_);
		if (bridgeBundleResult_0.Bim3DElementCount > 0)
		{
			YMnev4Vw4tG("  -> Trên AutoCAD: cửa sổ HTBIM hiển thị Khung 3D & Mặt bằng các tầng (hoặc gõ lệnh HTBIM bất kỳ lúc nào để mở lại, ModelSpace hoàn toàn phẳng Z=0).");
		}
		jYtevK7tFXs(bridgeBundleResult_0.Warnings);
		lU8evEQYQmj(dictionary_0);
		neceva6gV9J(string_, StatusLevel.Success);
	}

	public void EgCevOirheD(BridgeBundleResult bridgeBundleResult_0, string string_11)
	{
		IsBusy = false;
		string fileName = Path.GetFileName(string_11);
		int num = bridgeBundleResult_0.PlanCount + bridgeBundleResult_0.BeamCount + bridgeBundleResult_0.ColumnCount + bridgeBundleResult_0.FoundationCount;
		string string_12 = ((bridgeBundleResult_0.Bim3DElementCount > 0 && num == 0) ? $"Đã xuất {fileName} (Gói HTBIM: {bridgeBundleResult_0.Bim3DElementCount} cấu kiện BIM). Mở AutoCAD gõ HTBIM (Nạp JSON) hoặc HTNHAPREVIT!" : $"Đã xuất {fileName} (HTBIM: {bridgeBundleResult_0.Bim3DElementCount}, MB: {bridgeBundleResult_0.PlanCount}, Dầm: {bridgeBundleResult_0.BeamCount}, Cột: {bridgeBundleResult_0.ColumnCount}, Móng: {bridgeBundleResult_0.FoundationCount}). Gõ HTBIM hoặc HTNHAPREVIT trên CAD!");
		YMnev4Vw4tG("Đã lưu file UTF-8 JSON: " + string_11);
		YMnev4Vw4tG($"Thống kê gói: HTBIM={bridgeBundleResult_0.Bim3DElementCount} cấu kiện, Mặt bằng vẽ sẵn={bridgeBundleResult_0.PlanCount}, Dầm={bridgeBundleResult_0.BeamCount}, Cột={bridgeBundleResult_0.ColumnCount}, Móng={bridgeBundleResult_0.FoundationCount}. Trên AutoCAD/ZWCAD gõ lệnh HTBIM (bấm Nạp JSON) hoặc HTNHAPREVIT để làm việc với ModelSpace phẳng Z=0.");
		jYtevK7tFXs(bridgeBundleResult_0.Warnings);
		neceva6gV9J(string_12, StatusLevel.Success);
	}

	public void EJpevqwWI3c(string string_11)
	{
		IsBusy = false;
		neceva6gV9J(string_11, StatusLevel.Warning);
		YMnev4Vw4tG("[Cảnh báo] " + string_11);
	}

	public void BJIevg8r0lB(string string_11)
	{
		IsBusy = false;
		neceva6gV9J(string_11, StatusLevel.Error);
		YMnev4Vw4tG("[Lỗi] " + string_11);
	}

	private void neceva6gV9J(string string_11, StatusLevel statusLevel_1)
	{
		StatusMessage = string_11 ?? "";
		FooterStatusType = statusLevel_1;
	}

	private void jYtevK7tFXs(IList<string> ilist_0)
	{
		if (ilist_0 == null || ilist_0.Count == 0)
		{
			return;
		}
		int num = Math.Min(ilist_0.Count, 15);
		for (int i = 0; i < num; i++)
		{
			if (!string.IsNullOrWhiteSpace(ilist_0[i]))
			{
				YMnev4Vw4tG("  - Lưu ý: " + ilist_0[i]);
			}
		}
		if (ilist_0.Count > num)
		{
			YMnev4Vw4tG($"  ... và {ilist_0.Count - num} lưu ý khác.");
		}
	}

	private void lU8evEQYQmj(Dictionary<string, object> dictionary_0)
	{
		if (dictionary_0 == null || !tkmevAPsZWu(dictionary_0, "warnings", out var object_) || object_ == null || !(object_ is IEnumerable enumerable) || object_ is string)
		{
			return;
		}
		int num = 0;
		foreach (object item in enumerable)
		{
			if (item == null)
			{
				continue;
			}
			string text = item.ToString();
			if (!string.IsNullOrWhiteSpace(text))
			{
				YMnev4Vw4tG("  - [CAD] " + text);
				num++;
				if (num >= 15)
				{
					break;
				}
			}
		}
	}

	private void YMnev4Vw4tG(string string_11)
	{
		if (!string.IsNullOrWhiteSpace(string_11))
		{
			string value = DateTime.Now.ToString("HH:mm:ss", CultureInfo.InvariantCulture);
			if (yLLeBJKkjGK.Length > 0)
			{
				yLLeBJKkjGK.AppendLine();
			}
			yLLeBJKkjGK.Append('[').Append(value).Append("] ")
				.Append(string_11);
			SyncLogText = yLLeBJKkjGK.ToString();
		}
	}

	private static double Phpevo2Q9gA(string string_11, double double_0)
	{
		if (!string.IsNullOrWhiteSpace(string_11))
		{
			string text = string_11.Trim();
			int num = text.IndexOf(':');
			if (num >= 0 && num < text.Length - 1)
			{
				text = text.Substring(num + 1).Trim();
			}
			if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var result) || !(result >= 1.0) || !(result <= 2000.0))
			{
				return double_0;
			}
			return result;
		}
		return double_0;
	}

	private static string bKGevkpHWcU(string string_11)
	{
		if (string.IsNullOrWhiteSpace(string_11))
		{
			return "RevitCadBundle";
		}
		char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
		StringBuilder stringBuilder = new StringBuilder(string_11.Length);
		foreach (char c in string_11)
		{
			bool flag = false;
			for (int j = 0; j < invalidFileNameChars.Length; j++)
			{
				if (c == invalidFileNameChars[j])
				{
					flag = true;
					break;
				}
			}
			stringBuilder.Append((!flag) ? c : '_');
		}
		string text = stringBuilder.ToString().Trim();
		if (!string.IsNullOrWhiteSpace(text))
		{
			return text;
		}
		return "RevitCadBundle";
	}

	private static bool tkmevAPsZWu(Dictionary<string, object> dictionary_0, string string_11, out object object_2)
	{
		object_2 = null;
		if (dictionary_0 == null || string.IsNullOrEmpty(string_11))
		{
			return false;
		}
		if (!dictionary_0.TryGetValue(string_11, out object_2))
		{
			foreach (KeyValuePair<string, object> item in dictionary_0)
			{
				if (string.Equals(item.Key, string_11, StringComparison.OrdinalIgnoreCase))
				{
					object_2 = item.Value;
					return true;
				}
			}
			return false;
		}
		return true;
	}

	private static double S1nevFdivnm(Dictionary<string, object> dictionary_0, params string[] keys)
	{
		if (dictionary_0 == null || keys == null)
		{
			return 0.0;
		}
		for (int i = 0; i < keys.Length; i++)
		{
			if (tkmevAPsZWu(dictionary_0, keys[i], out var object_) && object_ != null)
			{
				if (object_ is double)
				{
					return (double)object_;
				}
				if (object_ is float)
				{
					return (float)object_;
				}
				if (object_ is int)
				{
					return (int)object_;
				}
				if (object_ is long)
				{
					return (long)object_;
				}
				if (double.TryParse(Convert.ToString(object_, CultureInfo.InvariantCulture), NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
				{
					return result;
				}
			}
		}
		return 0.0;
	}

	private static int mg0evYfnluN(Dictionary<string, object> dictionary_0, params string[] keys)
	{
		return (int)Math.Round(S1nevFdivnm(dictionary_0, keys));
	}

	[CompilerGenerated]
	private void zNmevdgvqA8(object object_2)
	{
		VN7evGpRDkd();
	}

	[CompilerGenerated]
	private bool dwuevpCpMn7(object object_2)
	{
		return IsIdle;
	}

	[CompilerGenerated]
	private void aGKevtrsgpe(object object_2)
	{
		fLpevIE0Lmn();
	}

	[CompilerGenerated]
	private bool ejNevz1X9qZ(object object_2)
	{
		return IsIdle;
	}

	[CompilerGenerated]
	private void kuneBVoM7vJ(object object_2)
	{
		SL8evynoluS();
	}

	[CompilerGenerated]
	private bool L74eBn3mV4W(object object_2)
	{
		return IsIdle;
	}

	[CompilerGenerated]
	private void vsOeBs5QiJo(object object_2)
	{
		wdmevr0cQHl();
	}

	[CompilerGenerated]
	private bool JrYeBH5PU3N(object object_2)
	{
		if (!IsIdle)
		{
			return false;
		}
		return U7CeBR4JkN9.Count > 0;
	}

	[CompilerGenerated]
	private void qFSeBUk0B15(object object_2)
	{
		JbZevXUmNnB(bool_10: true);
	}

	[CompilerGenerated]
	private bool ysFeBLIy5ZG(object object_2)
	{
		return IsIdle;
	}

	[CompilerGenerated]
	private void UgxeBCTghPW(object object_2)
	{
		JbZevXUmNnB(bool_10: false);
	}

	[CompilerGenerated]
	private bool yAEeBibOpPo(object object_2)
	{
		return IsIdle;
	}

	[CompilerGenerated]
	private void ogIeBeiQGjf(object object_2)
	{
		B8wev0XKkZM();
	}

	[CompilerGenerated]
	private bool yj6eBld7Ejw(object object_2)
	{
		return IsIdle;
	}

	[CompilerGenerated]
	private void efueBMwQ936(object object_2)
	{
		caAev2hW9ag();
	}

	[CompilerGenerated]
	private bool RM1eB9AR0uJ(object object_2)
	{
		return IsIdle;
	}

	[CompilerGenerated]
	private void fTceBxNhEeq(object object_2)
	{
		AJhevf0cD3w();
	}

	[CompilerGenerated]
	private bool p6VeBmugp7K(object object_2)
	{
		return IsIdle;
	}

	[CompilerGenerated]
	private void ECDeBjh6MKb(object object_2)
	{
		jorev8qlABE();
	}

	[CompilerGenerated]
	private bool wP8eBNwkHpP(object object_2)
	{
		return IsIdle;
	}

	[CompilerGenerated]
	private void abeeBceAuKX(object object_2)
	{
		oFfevWW1fN8();
	}

	[CompilerGenerated]
	private bool TdteBTnYbRd(object object_2)
	{
		return IsIdle;
	}

	[CompilerGenerated]
	private void tO4eB3v54cX(object object_2)
	{
		RequestClose?.Invoke();
	}

	internal static bool ReD287QjBPfAcpwZqyuS()
	{
		return yL08M5QjvCUd3X6VfRn7 == null;
	}
}
