using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Application.Commit;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Connections;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Drawing;
using Microsoft.Win32;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse;

internal sealed class SteelWarehouseWorkspaceViewModel : INotifyPropertyChanged
{
	private readonly FramePresetFactory AUeM2WhgylG = new FramePresetFactory();

	private Action<SteelWarehouseRevitRequestKind, WarehouseRevitPayload>? Mu1M2875oad;

	private WarehouseFrameDesign? fM0M256VoId;

	private FramePresetOption JrYM2ua0fqo;

	private PreviewViewMode L6UM21Q9HOh;

	private PreviewDisplayMode YHPM275QTr8 = PreviewDisplayMode.PhysicalFootprint;

	private double uTxM2ORW9qq = 33000.0;

	private double UOrM2qEwOYi = 8000.0;

	private double KhRM2gGAAKo = 10.0;

	private double k1bM2a5ttPs = 8500.0;

	private int PhIM2K2Yvdb = 5;

	private FrameSnapshotMember? m3AM2EZ7xKx;

	private SpatialMember? PqoM24GxO2r;

	private string xJyM2o4ygmF = string.Empty;

	private string PtkM2kLrypi = string.Empty;

	private bool XOpM2ATXrUd;

	private bool KJTM2FayJcl;

	private bool BYiM2YyV2AM;

	private string OHeM2dxiRlF = "Structural Plan";

	private string rBbM2pGbBvd = "Building Section";

	private string oF8M2tbFSG2 = "Detail View";

	private string UiUM2zgQ4Bj = "A1 metric";

	private string S17MfVRPBI5 = "Title w Line";

	private bool pZHMfnZGaZy;

	private bool vvWMfsUA5Cj;

	private bool CktMfHVQ5LK;

	private bool pHCMfUCl8UT;

	[CompilerGenerated]
	private readonly ObservableCollection<FramePresetOption> SnEMfLDVYpf;

	[CompilerGenerated]
	private readonly ICommand gVwMfC1WeqZ;

	[CompilerGenerated]
	private readonly ICommand dl5MfirkSr3;

	[CompilerGenerated]
	private readonly ICommand d5SMfeR8qqP;

	[CompilerGenerated]
	private readonly ICommand I3tMfliqNrB;

	[CompilerGenerated]
	private readonly ICommand xdIMfMX8jLN;

	[CompilerGenerated]
	private readonly ICommand kRuMf928Ykb;

	[CompilerGenerated]
	private readonly ICommand no9Mfxmygis;

	[CompilerGenerated]
	private readonly ICommand nl5Mfm2iyUt;

	internal static object ikFRfcQuYlHiANQIb8ym;

	public ObservableCollection<FramePresetOption> Presets
	{
		[CompilerGenerated]
		get
		{
			return SnEMfLDVYpf;
		}
	}

	public ICommand RebuildCommand
	{
		[CompilerGenerated]
		get
		{
			return gVwMfC1WeqZ;
		}
	}

	public ICommand Show2DCommand
	{
		[CompilerGenerated]
		get
		{
			return dl5MfirkSr3;
		}
	}

	public ICommand Show3DCommand
	{
		[CompilerGenerated]
		get
		{
			return d5SMfeR8qqP;
		}
	}

	public ICommand SetDisplayModeCommand
	{
		[CompilerGenerated]
		get
		{
			return I3tMfliqNrB;
		}
	}

	public ICommand CheckRevitCommand
	{
		[CompilerGenerated]
		get
		{
			return xdIMfMX8jLN;
		}
	}

	public ICommand CommitRevitCommand
	{
		[CompilerGenerated]
		get
		{
			return kRuMf928Ykb;
		}
	}

	public ICommand ExportBomCommand
	{
		[CompilerGenerated]
		get
		{
			return no9Mfxmygis;
		}
	}

	public ICommand GenerateDocumentationCommand
	{
		[CompilerGenerated]
		get
		{
			return nl5Mfm2iyUt;
		}
	}

	public FramePresetOption SelectedPreset
	{
		get
		{
			return JrYM2ua0fqo;
		}
		set
		{
			if (value != null && JrYM2ua0fqo != value)
			{
				JrYM2ua0fqo = value;
				iTZM2rYuQWW("SelectedPreset");
				NWYM2vpNKCT();
			}
		}
	}

	public double SpanMm
	{
		get
		{
			return uTxM2ORW9qq;
		}
		set
		{
			tdVM2QC217P(ref uTxM2ORW9qq, value, "SpanMm");
		}
	}

	public double EaveHeightMm
	{
		get
		{
			return UOrM2qEwOYi;
		}
		set
		{
			tdVM2QC217P(ref UOrM2qEwOYi, value, "EaveHeightMm");
		}
	}

	public double RoofPitchPercent
	{
		get
		{
			return KhRM2gGAAKo;
		}
		set
		{
			tdVM2QC217P(ref KhRM2gGAAKo, value, "RoofPitchPercent");
		}
	}

	public double FrameSpacingMm
	{
		get
		{
			return k1bM2a5ttPs;
		}
		set
		{
			tdVM2QC217P(ref k1bM2a5ttPs, value, "FrameSpacingMm");
		}
	}

	public int FrameCount
	{
		get
		{
			return PhIM2K2Yvdb;
		}
		set
		{
			if (PhIM2K2Yvdb != value)
			{
				PhIM2K2Yvdb = value;
				iTZM2rYuQWW("FrameCount");
				NWYM2vpNKCT();
			}
		}
	}

	public PreviewViewMode ViewMode
	{
		get
		{
			return L6UM21Q9HOh;
		}
		set
		{
			if (L6UM21Q9HOh != value)
			{
				L6UM21Q9HOh = value;
				iTZM2rYuQWW("ViewMode");
				iTZM2rYuQWW("Is2D");
				iTZM2rYuQWW("Is3D");
			}
		}
	}

	public PreviewDisplayMode DisplayMode
	{
		get
		{
			return YHPM275QTr8;
		}
		set
		{
			if (YHPM275QTr8 != value)
			{
				YHPM275QTr8 = value;
				iTZM2rYuQWW("DisplayMode");
			}
		}
	}

	public bool Is2D => ViewMode == PreviewViewMode.Elevation2D;

	public bool Is3D => ViewMode == PreviewViewMode.FrameArray3D;

	public object? PreviewSnapshot => fM0M256VoId?.Snapshot;

	public object? FrameStations => fM0M256VoId?.FrameStationsMm;

	public object? PreviewSpatialMembers => fM0M256VoId?.SpatialMembers;

	public string StatusText
	{
		get
		{
			return xJyM2o4ygmF;
		}
		private set
		{
			xJyM2o4ygmF = value;
			iTZM2rYuQWW("StatusText");
		}
	}

	public string ErrorText
	{
		get
		{
			return PtkM2kLrypi;
		}
		private set
		{
			PtkM2kLrypi = value;
			iTZM2rYuQWW("ErrorText");
			iTZM2rYuQWW("HasError");
		}
	}

	public bool HasError => !string.IsNullOrWhiteSpace(ErrorText);

	public bool CreateReferenceGeometry
	{
		get
		{
			return XOpM2ATXrUd;
		}
		set
		{
			if (XOpM2ATXrUd != value)
			{
				XOpM2ATXrUd = value;
				iTZM2rYuQWW("CreateReferenceGeometry");
			}
		}
	}

	public bool AllowDirectShapeFallback
	{
		get
		{
			return KJTM2FayJcl;
		}
		set
		{
			if (KJTM2FayJcl != value)
			{
				KJTM2FayJcl = value;
				iTZM2rYuQWW("AllowDirectShapeFallback");
			}
		}
	}

	public bool IsRevitBusy
	{
		get
		{
			return BYiM2YyV2AM;
		}
		private set
		{
			if (BYiM2YyV2AM != value)
			{
				BYiM2YyV2AM = value;
				iTZM2rYuQWW("IsRevitBusy");
			}
		}
	}

	public string PlanViewFamilyType
	{
		get
		{
			return OHeM2dxiRlF;
		}
		set
		{
			OHeM2dxiRlF = value ?? string.Empty;
			iTZM2rYuQWW("PlanViewFamilyType");
		}
	}

	public string SectionViewFamilyType
	{
		get
		{
			return rBbM2pGbBvd;
		}
		set
		{
			rBbM2pGbBvd = value ?? string.Empty;
			iTZM2rYuQWW("SectionViewFamilyType");
		}
	}

	public string DetailViewFamilyType
	{
		get
		{
			return oF8M2tbFSG2;
		}
		set
		{
			oF8M2tbFSG2 = value ?? string.Empty;
			iTZM2rYuQWW("DetailViewFamilyType");
		}
	}

	public string TitleBlockType
	{
		get
		{
			return UiUM2zgQ4Bj;
		}
		set
		{
			UiUM2zgQ4Bj = value ?? string.Empty;
			iTZM2rYuQWW("TitleBlockType");
		}
	}

	public string ViewportType
	{
		get
		{
			return S17MfVRPBI5;
		}
		set
		{
			S17MfVRPBI5 = value ?? string.Empty;
			iTZM2rYuQWW("ViewportType");
		}
	}

	public bool IncludeCrane
	{
		get
		{
			return pZHMfnZGaZy;
		}
		set
		{
			if (pZHMfnZGaZy != value)
			{
				pZHMfnZGaZy = value;
				iTZM2rYuQWW("IncludeCrane");
				NWYM2vpNKCT();
			}
		}
	}

	public bool IncludeMezzanine
	{
		get
		{
			return vvWMfsUA5Cj;
		}
		set
		{
			if (vvWMfsUA5Cj != value)
			{
				vvWMfsUA5Cj = value;
				iTZM2rYuQWW("IncludeMezzanine");
				NWYM2vpNKCT();
			}
		}
	}

	public bool IncludeLeanTo
	{
		get
		{
			return CktMfHVQ5LK;
		}
		set
		{
			if (CktMfHVQ5LK != value)
			{
				CktMfHVQ5LK = value;
				iTZM2rYuQWW("IncludeLeanTo");
				NWYM2vpNKCT();
			}
		}
	}

	public bool IncludeSkylight
	{
		get
		{
			return pHCMfUCl8UT;
		}
		set
		{
			if (pHCMfUCl8UT != value)
			{
				pHCMfUCl8UT = value;
				iTZM2rYuQWW("IncludeSkylight");
				NWYM2vpNKCT();
			}
		}
	}

	public string SelectedMemberMark
	{
		get
		{
			FrameSnapshotMember? frameSnapshotMember2 = m3AM2EZ7xKx;
			object obj;
			if (frameSnapshotMember2 == null)
			{
				obj = null;
			}
			else
			{
				obj = frameSnapshotMember2.Mark;
				if (obj != null)
				{
					goto IL_0032;
				}
			}
			SpatialMember? pqoM24GxO2r = PqoM24GxO2r;
			if (pqoM24GxO2r == null)
			{
				obj = null;
			}
			else
			{
				obj = pqoM24GxO2r.Mark;
				if (obj != null)
				{
					goto IL_0032;
				}
			}
			obj = "Chưa chọn cấu kiện";
			goto IL_0032;
			IL_0032:
			return (string)obj;
		}
	}

	public string SelectedMemberRole
	{
		get
		{
			FrameSnapshotMember? frameSnapshotMember2 = m3AM2EZ7xKx;
			object obj;
			if (frameSnapshotMember2 != null)
			{
				obj = frameSnapshotMember2.Role.ToString();
				if (obj != null)
				{
					goto IL_0050;
				}
			}
			else
			{
				obj = null;
			}
			SpatialMember? pqoM24GxO2r = PqoM24GxO2r;
			if (pqoM24GxO2r != null)
			{
				obj = pqoM24GxO2r.System.ToString();
				if (obj != null)
				{
					goto IL_0050;
				}
			}
			else
			{
				obj = null;
			}
			obj = "—";
			goto IL_0050;
			IL_0050:
			return (string)obj;
		}
	}

	public string SelectedMemberLength
	{
		get
		{
			if (m3AM2EZ7xKx != null)
			{
				return m3AM2EZ7xKx.LengthMm.ToString("N0") + " mm";
			}
			if (PqoM24GxO2r != null)
			{
				return PqoM24GxO2r.LengthMm.ToString("N0") + " mm";
			}
			return "—";
		}
	}

	public string SelectedMemberSection
	{
		get
		{
			object obj;
			if (m3AM2EZ7xKx == null)
			{
				SpatialMember? pqoM24GxO2r = PqoM24GxO2r;
				if (pqoM24GxO2r != null)
				{
					obj = pqoM24GxO2r.Section.Name;
					if (obj != null)
					{
						goto IL_001e;
					}
				}
				else
				{
					obj = null;
				}
				return "—";
			}
			obj = NSPM2BukGJ4(m3AM2EZ7xKx.SectionId);
			goto IL_001e;
			IL_001e:
			return (string)obj;
		}
	}

	public string SelectedMemberFabrication
	{
		get
		{
			if (m3AM2EZ7xKx == null)
			{
				return "—";
			}
			return m3AM2EZ7xKx.FabricationSegmentIndex + 1 + "/" + m3AM2EZ7xKx.FabricationSegmentCount;
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	public SteelWarehouseWorkspaceViewModel()
	{
		SnEMfLDVYpf = new ObservableCollection<FramePresetOption>
		{
			new FramePresetOption(FramePresetType.K01PortalHaiMai, "K01", "Portal hai mái"),
			new FramePresetOption(FramePresetType.K02HaiMaiLech, "K02", "Hai mái lệch"),
			new FramePresetOption(FramePresetType.K03MotMaiDoc, "K03", "Một mái dốc"),
			new FramePresetOption(FramePresetType.K04NhieuNhip, "K04", "Nhiều nhịp"),
			new FramePresetOption(FramePresetType.K05PortalMaiPhu, "K05", "Portal + mái phụ"),
			new FramePresetOption(FramePresetType.K06KeoDan, "K06", "Kèo dàn"),
			new FramePresetOption(FramePresetType.K07CoCauTruc, "K07", "Có cầu trục"),
			new FramePresetOption(FramePresetType.K08CoSanLung, "K08", "Có sàn lửng")
		};
		JrYM2ua0fqo = Presets[0];
		gVwMfC1WeqZ = new RelayCommand((object object_1) =>
		{
			NWYM2vpNKCT();
		});
		dl5MfirkSr3 = new RelayCommand((object object_1) =>
		{
			ViewMode = PreviewViewMode.Elevation2D;
		});
		d5SMfeR8qqP = new RelayCommand((object object_1) =>
		{
			ViewMode = PreviewViewMode.FrameArray3D;
		});
		I3tMfliqNrB = new RelayCommand(CXtM2GfnBb7);
		xdIMfMX8jLN = new RelayCommand((object object_1) =>
		{
			a0tM2whjTKs(SteelWarehouseRevitRequestKind.Preflight);
		});
		kRuMf928Ykb = new RelayCommand((object object_1) =>
		{
			a0tM2whjTKs(SteelWarehouseRevitRequestKind.Commit);
		});
		no9Mfxmygis = new RelayCommand((object object_1) =>
		{
			kFvM2hqHtiB();
		});
		nl5Mfm2iyUt = new RelayCommand((object object_1) =>
		{
			a0tM2whjTKs(SteelWarehouseRevitRequestKind.Documentation);
		});
		NWYM2vpNKCT();
	}

	public void cHLM2PZyb3s(string string_7)
	{
		m3AM2EZ7xKx = fM0M256VoId?.Snapshot.Members.FirstOrDefault((FrameSnapshotMember item) => string.Equals(item.MemberId.ToString(), string_7, StringComparison.Ordinal));
		PqoM24GxO2r = ((m3AM2EZ7xKx != null) ? null : fM0M256VoId?.SpatialMembers.FirstOrDefault((SpatialMember item) => string.Equals(item.Id, string_7, StringComparison.Ordinal)));
		iTZM2rYuQWW("SelectedMemberMark");
		iTZM2rYuQWW("SelectedMemberRole");
		iTZM2rYuQWW("SelectedMemberLength");
		iTZM2rYuQWW("SelectedMemberSection");
		iTZM2rYuQWW("SelectedMemberFabrication");
	}

	public void kUDM2RXeEml(Action<SteelWarehouseRevitRequestKind, WarehouseRevitPayload> action_1)
	{
		Mu1M2875oad = action_1 ?? throw new ArgumentNullException("request");
	}

	public void exbM2JEofo1(WarehousePreflightResult warehousePreflightResult_0)
	{
		IsRevitBusy = false;
		ErrorText = ((!warehousePreflightResult_0.CanCommit) ? string.Join(Environment.NewLine, warehousePreflightResult_0.Errors) : string.Empty);
		StatusText = warehousePreflightResult_0.Summary + ((warehousePreflightResult_0.Warnings.Count <= 0) ? string.Empty : (" · " + string.Join(" | ", warehousePreflightResult_0.Warnings)));
	}

	public void lY7M2DTOek5(WarehouseCommitResult warehouseCommitResult_0)
	{
		IsRevitBusy = false;
		ErrorText = ((!warehouseCommitResult_0.Succeeded) ? (warehouseCommitResult_0.Error ?? "Lỗi dựng Revit.") : string.Empty);
		StatusText = warehouseCommitResult_0.Summary;
	}

	public void iuHM2b3381A(string string_7)
	{
		IsRevitBusy = false;
		ErrorText = string_7;
		StatusText = "Revit bridge gặp lỗi.";
	}

	private void NWYM2vpNKCT()
	{
		try
		{
			fM0M256VoId = AUeM2WhgylG.fyRMqIJ1kEh(SelectedPreset.Value, SpanMm, EaveHeightMm, RoofPitchPercent, FrameSpacingMm, FrameCount, IncludeCrane, IncludeMezzanine, bool_2: true, IncludeLeanTo, IncludeSkylight);
			m3AM2EZ7xKx = null;
			PqoM24GxO2r = null;
			ErrorText = string.Empty;
			double num = fM0M256VoId.Snapshot.Members.Sum((FrameSnapshotMember item) => item.LengthMm) * (double)fM0M256VoId.FrameStationsMm.Count + fM0M256VoId.SpatialMembers.Sum((SpatialMember item) => item.LengthMm);
			StatusText = $"{SelectedPreset.Code} · {fM0M256VoId.Snapshot.Members.Count} thanh/khung · {fM0M256VoId.SpatialMembers.Count} thanh hệ phụ · {FrameCount} khung · {num / 1000.0:N1} m tim thanh";
			LvKM26ea4iS();
		}
		catch (Exception ex)
		{
			ErrorText = ex.Message;
			StatusText = "Dữ liệu hình học chưa hợp lệ.";
		}
	}

	private string NSPM2BukGJ4(SectionId sectionId_0)
	{
		WarehouseFrameDesign? warehouseFrameDesign2 = fM0M256VoId;
		object obj;
		object obj2;
		if (warehouseFrameDesign2 != null)
		{
			obj = warehouseFrameDesign2.Sections.FirstOrDefault((SectionDefinition item) => item.Id.Equals(sectionId_0));
			if (obj != null)
			{
				obj2 = ((SectionDefinition)obj).Name;
				if (obj2 == null)
				{
					goto IL_0037;
				}
				goto IL_0051;
			}
		}
		else
		{
			obj = null;
		}
		obj2 = null;
		goto IL_0037;
		IL_0037:
		obj2 = sectionId_0.ToString();
		goto IL_0051;
		IL_0051:
		return (string)obj2;
	}

	private void CXtM2GfnBb7(object object_1)
	{
		if (object_1 is string value && Enum.TryParse<PreviewDisplayMode>(value, out var result))
		{
			DisplayMode = result;
		}
	}

	private void kFvM2hqHtiB()
	{
		try
		{
			if (fM0M256VoId != null)
			{
				IReadOnlyList<WarehouseConnection> connectionAssignments = WarehouseConnectionPlanner.bteM7dvk3hk(fM0M256VoId.Topology, ConnectionDetailLevel.Design);
				WarehouseBom warehouseBom2 = WarehouseBomCalculator.eMLMfq7OMLy(fM0M256VoId, connectionAssignments);
				SaveFileDialog saveFileDialog = new SaveFileDialog
				{
					Title = "Xuất BOM khung thép",
					Filter = "CSV UTF-8 (*.csv)|*.csv",
					DefaultExt = ".csv",
					AddExtension = true,
					FileName = "SteelWarehouse-" + SelectedPreset.Code + "-BOM.csv"
				};
				if (saveFileDialog.ShowDialog() == true)
				{
					BomCsvExporter.Export(saveFileDialog.FileName, warehouseBom2);
					ErrorText = string.Empty;
					StatusText = $"Đã xuất BOM: {warehouseBom2.TotalNetWeightKg:N1} kg net + {warehouseBom2.TotalWasteWeightKg:N1} kg hao hụt.";
				}
				return;
			}
			throw new InvalidOperationException("Chưa có preview hợp lệ.");
		}
		catch (Exception ex)
		{
			ErrorText = ex.Message;
		}
	}

	private void a0tM2whjTKs(SteelWarehouseRevitRequestKind steelWarehouseRevitRequestKind_0)
	{
		try
		{
			if (!IsRevitBusy)
			{
				if (fM0M256VoId != null)
				{
					if (Mu1M2875oad == null)
					{
						throw new InvalidOperationException("Revit bridge chưa được cấu hình.");
					}
					WarehouseRevitPayload arg = WarehouseRevitPayload.y7YMgPTVmbI("HT-SW-MAIN", fM0M256VoId, CreateReferenceGeometry, AllowDirectShapeFallback, bool_5: true, new DrawingTypeSelection(PlanViewFamilyType, SectionViewFamilyType, DetailViewFamilyType, TitleBlockType, ViewportType));
					IsRevitBusy = true;
					ErrorText = string.Empty;
					StatusText = steelWarehouseRevitRequestKind_0 switch
					{
						SteelWarehouseRevitRequestKind.Preflight => "Đang kiểm tra Revit...", 
						SteelWarehouseRevitRequestKind.Documentation => "Đang tạo/cập nhật bản vẽ và schedule...", 
						_ => "Đang dựng/cập nhật Revit...", 
					};
					Mu1M2875oad(steelWarehouseRevitRequestKind_0, arg);
					return;
				}
				throw new InvalidOperationException("Chưa có preview hợp lệ.");
			}
			throw new InvalidOperationException("Đang có một yêu cầu Revit chưa xử lý.");
		}
		catch (Exception ex)
		{
			IsRevitBusy = false;
			ErrorText = ex.Message;
		}
	}

	private void tdVM2QC217P(ref double double_4, double double_5, [CallerMemberName] string? propertyName = null)
	{
		if (Math.Abs(double_4 - double_5) > 0.001)
		{
			double_4 = double_5;
			iTZM2rYuQWW(propertyName);
			NWYM2vpNKCT();
		}
	}

	private void LvKM26ea4iS()
	{
		iTZM2rYuQWW("PreviewSnapshot");
		iTZM2rYuQWW("FrameStations");
		iTZM2rYuQWW("PreviewSpatialMembers");
		iTZM2rYuQWW("SelectedMemberMark");
		iTZM2rYuQWW("SelectedMemberRole");
		iTZM2rYuQWW("SelectedMemberLength");
		iTZM2rYuQWW("SelectedMemberSection");
		iTZM2rYuQWW("SelectedMemberFabrication");
	}

	private void iTZM2rYuQWW([CallerMemberName] string? propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	[CompilerGenerated]
	private void fX2M2XZeec0(object object_1)
	{
		NWYM2vpNKCT();
	}

	[CompilerGenerated]
	private void DGOM20CsX1D(object object_1)
	{
		ViewMode = PreviewViewMode.Elevation2D;
	}

	[CompilerGenerated]
	private void S2YM224AqWU(object object_1)
	{
		ViewMode = PreviewViewMode.FrameArray3D;
	}

	[CompilerGenerated]
	private void HmVM2fUCeJM(object object_1)
	{
		a0tM2whjTKs(SteelWarehouseRevitRequestKind.Preflight);
	}

	[CompilerGenerated]
	private void uIEM2IgglyT(object object_1)
	{
		a0tM2whjTKs(SteelWarehouseRevitRequestKind.Commit);
	}

	[CompilerGenerated]
	private void YiiM2yBy2nn(object object_1)
	{
		kFvM2hqHtiB();
	}

	[CompilerGenerated]
	private void oMbM2SCstfV(object object_1)
	{
		a0tM2whjTKs(SteelWarehouseRevitRequestKind.Documentation);
	}

	internal static bool uYqyJOQudNgA9ltBksqP()
	{
		return ikFRfcQuYlHiANQIb8ym == null;
	}
}
