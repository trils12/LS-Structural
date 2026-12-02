using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.RevitExportEtabs;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.RevitExportRobot;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class ExportRobotViewModel : ObservableObject
{
	private readonly ExportRobotHandler yaomW5vamn0;

	private readonly ExternalEvent JP7mWuVxwsp;

	private UIDocument PRcmW1DIbkM;

	private Document eUOmW7SJvEv;

	private double Sn4mWOQR3ge;

	private double e2WmWq4oxjr;

	private bool vR1mWgv75w4;

	private bool cBnmWaHJ6ne;

	private string fW6mWK50TlO;

	private StatusType lwVmWEIj64f;

	private string mWJmW4FYZPd;

	[CompilerGenerated]
	private EtabsExportData z4GmWoiTDBZ;

	[CompilerGenerated]
	private Dictionary<int, List<PanelOpeningData>> EcImWk2HrXa;

	[CompilerGenerated]
	private readonly RobotExportOptions eScmWAk0sBo = new RobotExportOptions();

	[CompilerGenerated]
	private readonly ObservableCollection<RobotSectionMapping> beZmWFKFrZ3 = new ObservableCollection<RobotSectionMapping>();

	[CompilerGenerated]
	private readonly ObservableCollection<RobotThicknessMapping> MsXmWYfGGei = new ObservableCollection<RobotThicknessMapping>();

	[CompilerGenerated]
	private readonly ObservableCollection<RobotMaterialMapping> uy0mWdo6v0v = new ObservableCollection<RobotMaterialMapping>();

	private List<string> YaymWpJGmx0 = RobotMaterialPresets.zvimu0g6A1J();

	private bool g6FmWtPovDO;

	private string mJAmWzbr56B = "Gốc mặc định (0, 0)";

	[CompilerGenerated]
	private readonly ICommand vfmm8VcEyi0;

	[CompilerGenerated]
	private readonly ICommand nD5m8nvX6X2;

	[CompilerGenerated]
	private readonly ICommand MZqm8sD5k7t;

	[CompilerGenerated]
	private readonly ICommand Mkgm8HxSmki;

	[CompilerGenerated]
	private readonly ICommand fgNm8UwLpgu;

	[CompilerGenerated]
	private readonly ICommand QZsm8L2n5Mr;

	[CompilerGenerated]
	private readonly ICommand Nsim8Cm2elY;

	[CompilerGenerated]
	private readonly ICommand sdim8insqYV;

	[CompilerGenerated]
	private Action lpIm8e5dWqI;

	[CompilerGenerated]
	private Action KlPm8le05yO;

	[CompilerGenerated]
	private Action gdJm8MY2W4T;

	private readonly HashSet<int> Nhqm89s6obm = new HashSet<int>();

	private string qGMm8x8fILH = "Chưa chọn cấu kiện nào";

	internal static object DmWHCk6GMeHEBfimOYxv;

	public bool IsProcessing
	{
		get
		{
			return vR1mWgv75w4;
		}
		set
		{
			vR1mWgv75w4 = value;
			OnPropertyChanged("IsProcessing");
			CommandManager.InvalidateRequerySuggested();
		}
	}

	public bool IsDataCollected
	{
		get
		{
			return cBnmWaHJ6ne;
		}
		set
		{
			cBnmWaHJ6ne = value;
			OnPropertyChanged("IsDataCollected");
			CommandManager.InvalidateRequerySuggested();
		}
	}

	public string StatusMessage
	{
		get
		{
			return fW6mWK50TlO;
		}
		private set
		{
			fW6mWK50TlO = value;
			OnPropertyChanged("StatusMessage");
		}
	}

	public StatusType StatusType
	{
		get
		{
			return lwVmWEIj64f;
		}
		private set
		{
			lwVmWEIj64f = value;
			OnPropertyChanged("StatusType");
		}
	}

	public string ResultSummary
	{
		get
		{
			return mWJmW4FYZPd;
		}
		private set
		{
			mWJmW4FYZPd = value;
			OnPropertyChanged("ResultSummary");
		}
	}

	public EtabsExportData ExportData
	{
		[CompilerGenerated]
		get
		{
			return z4GmWoiTDBZ;
		}
		[CompilerGenerated]
		private set
		{
			z4GmWoiTDBZ = value;
		}
	}

	public Dictionary<int, List<PanelOpeningData>> OpeningsByPanel
	{
		[CompilerGenerated]
		get
		{
			return EcImWk2HrXa;
		}
		[CompilerGenerated]
		private set
		{
			EcImWk2HrXa = value;
		}
	}

	public RobotExportOptions Options
	{
		[CompilerGenerated]
		get
		{
			return eScmWAk0sBo;
		}
	}

	public ObservableCollection<RobotSectionMapping> SectionMappings
	{
		[CompilerGenerated]
		get
		{
			return beZmWFKFrZ3;
		}
	}

	public ObservableCollection<RobotThicknessMapping> ThicknessMappings
	{
		[CompilerGenerated]
		get
		{
			return MsXmWYfGGei;
		}
	}

	public ObservableCollection<RobotMaterialMapping> MaterialMappings
	{
		[CompilerGenerated]
		get
		{
			return uy0mWdo6v0v;
		}
	}

	public List<string> RobotMaterialNames
	{
		get
		{
			return YaymWpJGmx0;
		}
		private set
		{
			YaymWpJGmx0 = value;
			OnPropertyChanged("RobotMaterialNames");
		}
	}

	public List<EtabsStoryInfo> Stories => ExportData?.Stories;

	public List<EtabsGridInfo> Grids => ExportData?.Grids;

	public List<EtabsFrameInfo> Frames => ExportData?.Frames;

	public List<EtabsAreaInfo> Areas => ExportData?.Areas;

	public List<EtabsLoadCaseInfo> LoadCases => ExportData?.LoadCases;

	public List<EtabsLoadComboInfo> LoadCombos => ExportData?.LoadCombos;

	public List<EtabsLoadAssignment> LoadAssignments => ExportData?.LoadAssignments;

	public int FrameCount => (ExportData?.Frames?.Count).GetValueOrDefault();

	public int AreaCount => (ExportData?.Areas?.Count).GetValueOrDefault();

	public int GridCount => (ExportData?.Grids?.Count).GetValueOrDefault();

	public int StoryCount => (ExportData?.Stories?.Count).GetValueOrDefault();

	public int LoadCaseCount => (ExportData?.LoadCases?.Count).GetValueOrDefault();

	public int LoadComboCount => (ExportData?.LoadCombos?.Count).GetValueOrDefault();

	public int LoadAssignCount => (ExportData?.LoadAssignments?.Count).GetValueOrDefault();

	public int OpeningCount => OpeningsByPanel?.Sum((KeyValuePair<int, List<PanelOpeningData>> kv) => kv.Value.Count) ?? 0;

	public int UnsupportedSectionCount => Enumerable.Count(SectionMappings, (RobotSectionMapping m) => !m.IsSupported);

	public bool HasCustomOrigin
	{
		get
		{
			return g6FmWtPovDO;
		}
		private set
		{
			g6FmWtPovDO = value;
			OnPropertyChanged("HasCustomOrigin");
		}
	}

	public string OriginDisplay
	{
		get
		{
			return mJAmWzbr56B;
		}
		private set
		{
			mJAmWzbr56B = value;
			OnPropertyChanged("OriginDisplay");
		}
	}

	public ICommand CollectDataCommand
	{
		[CompilerGenerated]
		get
		{
			return vfmm8VcEyi0;
		}
	}

	public ICommand ExportCommand
	{
		[CompilerGenerated]
		get
		{
			return nD5m8nvX6X2;
		}
	}

	public ICommand PickOriginCommand
	{
		[CompilerGenerated]
		get
		{
			return MZqm8sD5k7t;
		}
	}

	public ICommand ResetOriginCommand
	{
		[CompilerGenerated]
		get
		{
			return Mkgm8HxSmki;
		}
	}

	public ICommand PickElementsCommand
	{
		[CompilerGenerated]
		get
		{
			return fgNm8UwLpgu;
		}
	}

	public ICommand ClearSelectionCommand
	{
		[CompilerGenerated]
		get
		{
			return QZsm8L2n5Mr;
		}
	}

	public ICommand AddSelectionCommand
	{
		[CompilerGenerated]
		get
		{
			return Nsim8Cm2elY;
		}
	}

	public ICommand CloseCommand
	{
		[CompilerGenerated]
		get
		{
			return sdim8insqYV;
		}
	}

	public Action CloseAction
	{
		[CompilerGenerated]
		get
		{
			return lpIm8e5dWqI;
		}
		[CompilerGenerated]
		set
		{
			lpIm8e5dWqI = value;
		}
	}

	public Action HideAction
	{
		[CompilerGenerated]
		get
		{
			return KlPm8le05yO;
		}
		[CompilerGenerated]
		set
		{
			KlPm8le05yO = value;
		}
	}

	public Action ShowWindowAction
	{
		[CompilerGenerated]
		get
		{
			return gdJm8MY2W4T;
		}
		[CompilerGenerated]
		set
		{
			gdJm8MY2W4T = value;
		}
	}

	public int SelectedElementCount => Nhqm89s6obm.Count;

	public string SelectionSummary
	{
		get
		{
			return qGMm8x8fILH;
		}
		private set
		{
			qGMm8x8fILH = value;
			OnPropertyChanged("SelectionSummary");
		}
	}

	public ExportRobotViewModel(UIDocument uidocument_1)
	{
		PRcmW1DIbkM = uidocument_1;
		eUOmW7SJvEv = uidocument_1?.Document;
		yaomW5vamn0 = new ExportRobotHandler(this);
		JP7mWuVxwsp = ExternalEvent.Create(yaomW5vamn0);
		vfmm8VcEyi0 = new RelayCommand(f6UmWmn7Wuj, (object object_2) => !IsProcessing);
		nD5m8nvX6X2 = new RelayCommand(UolmWJgaea0, M0AmWRiDhW9);
		MZqm8sD5k7t = new RelayCommand(JhlmWXORXoA, (object object_2) => !IsProcessing);
		Mkgm8HxSmki = new RelayCommand(cJfmW2CWIve, (object object_2) => !IsProcessing);
		fgNm8UwLpgu = new RelayCommand(TBTmWv9LcGT, (object object_2) => !IsProcessing);
		QZsm8L2n5Mr = new RelayCommand(yqemWQINXct, (object object_2) => !IsProcessing && SelectedElementCount > 0);
		Nsim8Cm2elY = new RelayCommand(kpgmW6oVH2J, pb2mWbPl8Eb);
		sdim8insqYV = new RelayCommand((object object_2) =>
		{
			CloseAction?.Invoke();
		});
		Rt0mW9EhSYT("Mở Robot và một project bất kỳ, sau đó nhấn Thu thập.");
	}

	public void Rt0mW9EhSYT(string string_4, StatusType statusType_1 = StatusType.Info)
	{
		StatusMessage = statusType_1 switch
		{
			StatusType.Success => "✅", 
			StatusType.Warning => "⚠", 
			StatusType.Error => "❌", 
			_ => "ℹ", 
		} + " " + string_4;
		StatusType = statusType_1;
	}

	private void ykQmWxrcJCw()
	{
		OnPropertyChanged("Stories");
		OnPropertyChanged("Grids");
		OnPropertyChanged("Frames");
		OnPropertyChanged("Areas");
		OnPropertyChanged("LoadCases");
		OnPropertyChanged("LoadCombos");
		OnPropertyChanged("LoadAssignments");
		OnPropertyChanged("FrameCount");
		OnPropertyChanged("AreaCount");
		OnPropertyChanged("GridCount");
		OnPropertyChanged("StoryCount");
		OnPropertyChanged("LoadCaseCount");
		OnPropertyChanged("LoadComboCount");
		OnPropertyChanged("LoadAssignCount");
		OnPropertyChanged("OpeningCount");
		OnPropertyChanged("UnsupportedSectionCount");
	}

	private void f6UmWmn7Wuj(object object_2)
	{
		IsProcessing = true;
		Rt0mW9EhSYT("Đang thu thập sơ đồ tính từ mô hình Revit...");
		yaomW5vamn0.Request = ExportRobotRequestId.CollectData;
		JP7mWuVxwsp.Raise();
	}

	public void f8CmWj5iu1Z(UIDocument uidocument_1)
	{
		try
		{
			PRcmW1DIbkM = uidocument_1;
			eUOmW7SJvEv = uidocument_1.Document;
			EtabsCollector etabsCollector = new EtabsCollector(eUOmW7SJvEv);
			if (HasCustomOrigin)
			{
				etabsCollector.MPAjRA4o8GI(Sn4mWOQR3ge, e2WmWq4oxjr);
			}
			ExportData = etabsCollector.hBAjRpcMReJ();
			OpeningsByPanel = new RobotOpeningReader(eUOmW7SJvEv).LG8m1aoepcy((!HasCustomOrigin) ? 0.0 : Sn4mWOQR3ge, (!HasCustomOrigin) ? 0.0 : e2WmWq4oxjr).NlMm1KqttHP();
			Options.OriginOffsetXFeet = (HasCustomOrigin ? Sn4mWOQR3ge : 0.0);
			Options.OriginOffsetYFeet = ((!HasCustomOrigin) ? 0.0 : e2WmWq4oxjr);
			usumWcORhXW();
			EJpmWNJYR18();
			DPkmWPyepnn();
			IsDataCollected = true;
			ykQmWxrcJCw();
			string text = $"Thu thập xong: {FrameCount} thanh, {AreaCount} tấm, {OpeningCount} lỗ mở, {GridCount} lưới, {StoryCount} tầng, {LoadAssignCount} tải.";
			if (UnsupportedSectionCount <= 0)
			{
				Rt0mW9EhSYT(text, StatusType.Success);
				return;
			}
			Rt0mW9EhSYT(text + $" Có {UnsupportedSectionCount} tiết diện chưa hỗ trợ — " + "xem tab Tiết diện.", StatusType.Warning);
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("[ExportRobot] Thu thap du lieu that bai", ex);
			Rt0mW9EhSYT("Lỗi thu thập: " + ex.Message, StatusType.Error);
		}
		finally
		{
			IsProcessing = false;
		}
	}

	private void EJpmWNJYR18()
	{
		SectionMappings.Clear();
		if (ExportData?.FrameSections == null)
		{
			return;
		}
		Dictionary<string, int> dictionary = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
		foreach (EtabsFrameInfo frame in ExportData.Frames)
		{
			if (!string.IsNullOrWhiteSpace(frame.SectionName))
			{
				dictionary.TryGetValue(frame.SectionName, out var value);
				dictionary[frame.SectionName] = value + 1;
			}
		}
		foreach (EtabsSectionInfo item in ExportData.FrameSections.OrderBy((EtabsSectionInfo s) => s.Name))
		{
			bool flag = string.Equals(item.ShapeType, "Rectangular", StringComparison.OrdinalIgnoreCase);
			bool flag2 = !(item.Width <= 0.0) && item.Height > 0.0;
			bool flag4;
			bool flag3 = (flag4 = !(item.Width > 0.0) && item.Height <= 0.0 && item.Diameter <= 0.0 && (string.IsNullOrWhiteSpace(item.Name) || string.Equals(item.Name, "None", StringComparison.OrdinalIgnoreCase) || string.IsNullOrWhiteSpace(item.ShapeType) || string.Equals(item.ShapeType, "General", StringComparison.OrdinalIgnoreCase))) && Options.UseDefaultSectionForUndefined;
			bool flag5 = (flag & flag2) | flag3;
			dictionary.TryGetValue(item.Name ?? string.Empty, out var value2);
			RobotSectionMapping robotSectionMapping = new RobotSectionMapping
			{
				RevitSectionName = item.Name,
				ShapeType = item.ShapeType,
				WidthM = item.Width,
				HeightM = item.Height,
				UsageCount = value2,
				IsSupported = flag5
			};
			if (!flag3)
			{
				if (flag5)
				{
					robotSectionMapping.RobotSectionName = $"{Math.Round(item.Width * 1000.0)}x{Math.Round(item.Height * 1000.0)}";
					robotSectionMapping.Status = "Sẽ tạo tiết diện chữ nhật";
				}
				else if (!flag4)
				{
					robotSectionMapping.RobotSectionName = "—";
					robotSectionMapping.Status = ((!flag) ? ("BỎ QUA: dạng '" + item.ShapeType + "' chưa hỗ trợ") : "BỎ QUA: thiếu kích thước b/h");
				}
				else
				{
					robotSectionMapping.RobotSectionName = "—";
					robotSectionMapping.Status = "BỎ QUA: chưa gán tiết diện (bật tùy chọn tiết diện mặc định để xuất)";
				}
			}
			else
			{
				robotSectionMapping.RobotSectionName = Options.DefaultSectionName;
				robotSectionMapping.Status = $"Chưa gán tiết diện trong Revit → dùng mặc định {Options.DefaultSectionWidthM * 1000.0:F0}x{Options.DefaultSectionHeightM * 1000.0:F0} mm";
			}
			SectionMappings.Add(robotSectionMapping);
		}
	}

	private void usumWcORhXW()
	{
		foreach (RobotMaterialMapping materialMapping in MaterialMappings)
		{
			materialMapping.PropertyChanged -= x9amWTgqoTa;
		}
		MaterialMappings.Clear();
		Options.MaterialNameMap.Clear();
		if (ExportData?.Materials == null)
		{
			return;
		}
		Dictionary<string, int> dictionary = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
		Dictionary<string, string> dictionary2 = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		foreach (EtabsSectionInfo frameSection in ExportData.FrameSections)
		{
			if (!string.IsNullOrWhiteSpace(frameSection.Name))
			{
				dictionary2[frameSection.Name] = frameSection.MaterialName;
			}
		}
		foreach (EtabsFrameInfo frame in ExportData.Frames)
		{
			if (!string.IsNullOrWhiteSpace(frame.SectionName) && dictionary2.TryGetValue(frame.SectionName, out var value) && !string.IsNullOrWhiteSpace(value))
			{
				dictionary.TryGetValue(value, out var value2);
				dictionary[value] = value2 + 1;
			}
		}
		foreach (EtabsMaterialInfo item in ExportData.Materials.OrderBy((EtabsMaterialInfo m) => m.Name))
		{
			dictionary.TryGetValue(item.Name ?? string.Empty, out var value3);
			string text = RobotMaterialPresets.peVmu2cityi(item.Name) ?? RobotModelExporter.jcom130oSN2(item.Name);
			RobotMaterialMapping robotMaterialMapping2 = new RobotMaterialMapping
			{
				RevitMaterialName = item.Name,
				MaterialType = item.Type,
				E = item.E,
				Poisson = item.Poisson,
				UnitWeight = item.UnitWeight,
				Fc = item.Fc,
				Fy = item.Fy,
				UsageCount = value3,
				RobotMaterialName = text
			};
			C8xmW37ih4X(robotMaterialMapping2);
			robotMaterialMapping2.PropertyChanged += x9amWTgqoTa;
			MaterialMappings.Add(robotMaterialMapping2);
			if (!string.IsNullOrWhiteSpace(item.Name))
			{
				Options.MaterialNameMap[item.Name] = text;
			}
		}
	}

	private void x9amWTgqoTa(object sender, PropertyChangedEventArgs e)
	{
		if (!(e.PropertyName != "RobotMaterialName") && sender is RobotMaterialMapping oIdpZ9musZW9cC6eOhqq_)
		{
			C8xmW37ih4X(oIdpZ9musZW9cC6eOhqq_);
		}
	}

	private static void C8xmW37ih4X(RobotMaterialMapping robotMaterialMapping_0)
	{
		RobotMaterialPreset robotMaterialPreset2 = RobotMaterialPresets.Find(robotMaterialMapping_0.RobotMaterialName);
		if (robotMaterialPreset2 == null)
		{
			if (robotMaterialMapping_0.E > 0.0)
			{
				if (robotMaterialMapping_0.UnitWeight > 0.0)
				{
					robotMaterialMapping_0.Status = "Dùng thông số đọc từ Revit";
				}
				else
				{
					robotMaterialMapping_0.Status = "Thiếu trọng lượng riêng — trọng lượng bản thân sẽ bằng 0";
				}
			}
			else
			{
				robotMaterialMapping_0.Status = "THIẾU E trong Revit — hãy chọn một mác ở danh sách, nếu không Robot dùng mặc định và kết quả tính sẽ sai";
			}
		}
		else
		{
			robotMaterialMapping_0.Status = "Dùng thông số TCVN — " + robotMaterialPreset2.Description;
		}
	}

	private void elQmWZ3p5oa()
	{
		Options.MaterialNameMap.Clear();
		foreach (RobotMaterialMapping materialMapping in MaterialMappings)
		{
			if (!string.IsNullOrWhiteSpace(materialMapping.RevitMaterialName) && !string.IsNullOrWhiteSpace(materialMapping.RobotMaterialName))
			{
				Options.MaterialNameMap[materialMapping.RevitMaterialName] = materialMapping.RobotMaterialName;
			}
		}
	}

	private void DPkmWPyepnn()
	{
		ThicknessMappings.Clear();
		if (ExportData?.AreaSections == null)
		{
			return;
		}
		Dictionary<string, int> dictionary = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
		foreach (EtabsAreaInfo area in ExportData.Areas)
		{
			if (!string.IsNullOrWhiteSpace(area.SectionName))
			{
				dictionary.TryGetValue(area.SectionName, out var value);
				dictionary[area.SectionName] = value + 1;
			}
		}
		foreach (EtabsAreaSectionInfo item in ExportData.AreaSections.OrderBy((EtabsAreaSectionInfo s) => s.Name))
		{
			dictionary.TryGetValue(item.Name ?? string.Empty, out var value2);
			RobotThicknessMapping robotThicknessMapping2 = new RobotThicknessMapping
			{
				RevitSectionName = item.Name,
				ThicknessM = item.Thickness,
				UsageCount = value2
			};
			if (item.Thickness <= 0.0)
			{
				robotThicknessMapping2.RobotThicknessName = "—";
				robotThicknessMapping2.Status = "BỎ QUA: không xác định được chiều dày";
			}
			else
			{
				robotThicknessMapping2.RobotThicknessName = "S" + Math.Round(item.Thickness * 1000.0);
				robotThicknessMapping2.Status = "Sẽ tạo nhãn chiều dày";
			}
			ThicknessMappings.Add(robotThicknessMapping2);
		}
	}

	private bool M0AmWRiDhW9(object object_2)
	{
		if (!IsDataCollected || ExportData == null)
		{
			return false;
		}
		return !IsProcessing;
	}

	private void UolmWJgaea0(object object_2)
	{
		IsProcessing = true;
		Rt0mW9EhSYT("Đang kết nối Robot và dựng mô hình...");
		yaomW5vamn0.Request = ExportRobotRequestId.Export;
		JP7mWuVxwsp.Raise();
	}

	public void k86mWDw91Ov(UIDocument uidocument_1)
	{
		try
		{
			LogHelper.Log("[ExportRobot] ===== Bat dau xuat sang Robot =====");
			elQmWZ3p5oa();
			using RobotModelExporter robotModelExporter2 = new RobotModelExporter();
			RobotExportResult ltCFZqm5lkxwREvoOm11 = robotModelExporter2.Export(ExportData, Options.ExportOpenings ? OpeningsByPanel : null, Options);
			ResultSummary = ltCFZqm5lkxwREvoOm11.JdYm59LCSL0();
			if (!ltCFZqm5lkxwREvoOm11.Success)
			{
				string text = ltCFZqm5lkxwREvoOm11.Errors.FirstOrDefault() ?? "không rõ nguyên nhân";
				Rt0mW9EhSYT("Xuất thất bại: " + text, StatusType.Error);
			}
			else if (ltCFZqm5lkxwREvoOm11.Warnings.Count <= 0)
			{
				Rt0mW9EhSYT($"Xuất thành công: {ltCFZqm5lkxwREvoOm11.BarCount} thanh, {ltCFZqm5lkxwREvoOm11.PanelCount} tấm, {ltCFZqm5lkxwREvoOm11.LoadRecordCount} bản ghi tải.", StatusType.Success);
			}
			else
			{
				Rt0mW9EhSYT($"Xuất xong ({ltCFZqm5lkxwREvoOm11.BarCount} thanh, {ltCFZqm5lkxwREvoOm11.PanelCount} tấm) — {ltCFZqm5lkxwREvoOm11.Warnings.Count} cảnh báo, xem tab Kết quả.", StatusType.Warning);
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("[ExportRobot] Xuat that bai", ex);
			Rt0mW9EhSYT("Lỗi xuất: " + ex.Message, StatusType.Error);
		}
		finally
		{
			IsProcessing = false;
		}
	}

	private bool pb2mWbPl8Eb(object object_2)
	{
		if (!IsDataCollected || ExportData == null || IsProcessing)
		{
			return false;
		}
		return Nhqm89s6obm.Count > 0;
	}

	private void TBTmWv9LcGT(object object_2)
	{
		HideAction?.Invoke();
		yaomW5vamn0.Request = ExportRobotRequestId.PickElements;
		JP7mWuVxwsp.Raise();
	}

	public void Y6vmWBsjuHB(UIDocument uidocument_1)
	{
		try
		{
			PRcmW1DIbkM = uidocument_1;
			eUOmW7SJvEv = uidocument_1.Document;
			IList<Reference> list = PRcmW1DIbkM.Selection.PickObjects(ObjectType.Element, "Chọn cấu kiện cần thêm sang Robot, xong nhấn Finish");
			if (list == null || list.Count == 0)
			{
				return;
			}
			HashSet<int> hashSet = new HashSet<int>();
			int num = 0;
			foreach (Reference item in list)
			{
				int num2 = hNlmWGnfRZJ(item.ElementId);
				if (num2 <= 0)
				{
					num++;
				}
				else
				{
					hashSet.Add(num2);
				}
			}
			Nhqm89s6obm.Clear();
			foreach (int item2 in hashSet)
			{
				Nhqm89s6obm.Add(item2);
			}
			YlRmWwv61IY(num);
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
		}
		catch (Exception ex2)
		{
			Rt0mW9EhSYT("Lỗi chọn cấu kiện: " + ex2.Message, StatusType.Error);
		}
		finally
		{
			ShowWindowAction?.Invoke();
		}
	}

	private int hNlmWGnfRZJ(ElementId elementId_0)
	{
		Element element = eUOmW7SJvEv.GetElement(elementId_0);
		if (element != null)
		{
			if (!(element is AnalyticalMember) && !(element is AnalyticalPanel))
			{
				try
				{
					Type type = typeof(Element).Assembly.GetType("Autodesk.Revit.DB.Structure.AnalyticalToPhysicalAssociationManager");
					if (type == null)
					{
						return 0;
					}
					MethodInfo method = type.GetMethod("GetAnalyticalToPhysicalAssociationManager", new Type[1] { typeof(Document) });
					if (!(method == null))
					{
						object obj = method.Invoke(null, new object[1] { eUOmW7SJvEv });
						if (obj == null)
						{
							return 0;
						}
						MethodInfo method2 = type.GetMethod("GetAssociatedElementId", new Type[1] { typeof(ElementId) });
						if (method2 == null)
						{
							return 0;
						}
						ElementId elementId = method2.Invoke(obj, new object[1] { elementId_0 }) as ElementId;
						if (elementId == null || elementId == ElementId.InvalidElementId)
						{
							return 0;
						}
						return gJlmWhoKX1k(elementId);
					}
					return 0;
				}
				catch
				{
					return 0;
				}
			}
			return gJlmWhoKX1k(elementId_0);
		}
		return 0;
	}

	private static int gJlmWhoKX1k(ElementId elementId_0)
	{
		if (!(elementId_0 == null))
		{
			return (int)elementId_0.Value;
		}
		return 0;
	}

	private void YlRmWwv61IY(int int_0)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		if (ExportData != null)
		{
			HashSet<int> hashSet = new HashSet<int>();
			foreach (EtabsFrameInfo frame in ExportData.Frames)
			{
				hashSet.Add(frame.RevitId);
			}
			HashSet<int> hashSet2 = new HashSet<int>();
			foreach (EtabsAreaInfo area in ExportData.Areas)
			{
				hashSet2.Add(area.RevitId);
			}
			foreach (int item in Nhqm89s6obm)
			{
				if (!hashSet.Contains(item))
				{
					if (hashSet2.Contains(item))
					{
						num2++;
					}
					else
					{
						num3++;
					}
				}
				else
				{
					num++;
				}
			}
		}
		int num4 = 0;
		if (ExportData?.LoadAssignments != null)
		{
			foreach (EtabsLoadAssignment loadAssignment in ExportData.LoadAssignments)
			{
				if (Nhqm89s6obm.Contains(loadAssignment.HostRevitId))
				{
					num4++;
				}
			}
		}
		SelectionSummary = ((Nhqm89s6obm.Count != 0) ? ($"Đã chọn {Nhqm89s6obm.Count} cấu kiện: {num} thanh, {num2} tấm" + ((num3 <= 0) ? "" : $", {num3} không có trong dữ liệu đã thu thập") + $" — kèm {num4} tải trọng") : "Chưa chọn cấu kiện nào");
		OnPropertyChanged("SelectedElementCount");
		CommandManager.InvalidateRequerySuggested();
		if (Nhqm89s6obm.Count != 0)
		{
			if (int_0 > 0 || num3 > 0)
			{
				Rt0mW9EhSYT($"{SelectionSummary}. {int_0 + num3} đối tượng không có sơ đồ tính " + "tương ứng nên sẽ bị bỏ qua — hãy chọn trong khung nhìn sơ đồ tính.", StatusType.Warning);
			}
			else
			{
				Rt0mW9EhSYT(SelectionSummary, StatusType.Success);
			}
		}
		else
		{
			Rt0mW9EhSYT("Không chọn được cấu kiện nào.", StatusType.Warning);
		}
	}

	private void yqemWQINXct(object object_2)
	{
		Nhqm89s6obm.Clear();
		YlRmWwv61IY(0);
		Rt0mW9EhSYT("Đã bỏ chọn.");
	}

	private void kpgmW6oVH2J(object object_2)
	{
		IsProcessing = true;
		Rt0mW9EhSYT($"Đang thêm {Nhqm89s6obm.Count} cấu kiện vào mô hình Robot đang mở...");
		yaomW5vamn0.Request = ExportRobotRequestId.AddSelectionToRobot;
		JP7mWuVxwsp.Raise();
	}

	public void P0LmWrJuBGJ(UIDocument uidocument_1)
	{
		bool addToExistingModel = Options.AddToExistingModel;
		HashSet<int> selectedRevitIds = Options.SelectedRevitIds;
		try
		{
			LogHelper.Log($"[ExportRobot] ===== Them {Nhqm89s6obm.Count} cau kien vao Robot =====");
			elQmWZ3p5oa();
			Options.AddToExistingModel = true;
			Options.SelectedRevitIds = new HashSet<int>(Nhqm89s6obm);
			using RobotModelExporter robotModelExporter2 = new RobotModelExporter();
			RobotExportResult ltCFZqm5lkxwREvoOm11 = robotModelExporter2.Export(ExportData, Options.ExportOpenings ? OpeningsByPanel : null, Options);
			ResultSummary = ltCFZqm5lkxwREvoOm11.JdYm59LCSL0();
			if (ltCFZqm5lkxwREvoOm11.Success)
			{
				string text = $"Đã thêm {ltCFZqm5lkxwREvoOm11.BarCount} thanh, {ltCFZqm5lkxwREvoOm11.PanelCount} tấm, {ltCFZqm5lkxwREvoOm11.LoadRecordCount} bản ghi tải (dùng lại {ltCFZqm5lkxwREvoOm11.ReusedNodeCount} nút của mô hình cũ).";
				Rt0mW9EhSYT((ltCFZqm5lkxwREvoOm11.Warnings.Count <= 0) ? text : (text + $" {ltCFZqm5lkxwREvoOm11.Warnings.Count} cảnh báo, xem tab Kết quả."), (ltCFZqm5lkxwREvoOm11.Warnings.Count <= 0) ? StatusType.Success : StatusType.Warning);
			}
			else
			{
				string text2 = ltCFZqm5lkxwREvoOm11.Errors.FirstOrDefault() ?? "không rõ nguyên nhân";
				Rt0mW9EhSYT("Thêm thất bại: " + text2, StatusType.Error);
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("[ExportRobot] Them cau kien that bai", ex);
			Rt0mW9EhSYT("Lỗi khi thêm: " + ex.Message, StatusType.Error);
		}
		finally
		{
			Options.AddToExistingModel = addToExistingModel;
			Options.SelectedRevitIds = selectedRevitIds;
			IsProcessing = false;
		}
	}

	private void JhlmWXORXoA(object object_2)
	{
		HideAction?.Invoke();
		yaomW5vamn0.Request = ExportRobotRequestId.PickOrigin;
		JP7mWuVxwsp.Raise();
	}

	public void FIFmW0sf6oF(UIDocument uidocument_1)
	{
		try
		{
			PRcmW1DIbkM = uidocument_1;
			eUOmW7SJvEv = uidocument_1.Document;
			XYZ xYZ = PRcmW1DIbkM.Selection.PickPoint(ObjectSnapTypes.Endpoints | ObjectSnapTypes.Midpoints | ObjectSnapTypes.Nearest | ObjectSnapTypes.Intersections, "Chọn điểm làm gốc tọa độ (X,Y) cho Robot");
			Sn4mWOQR3ge = xYZ.X;
			e2WmWq4oxjr = xYZ.Y;
			HasCustomOrigin = true;
			double value = Math.Round(xYZ.X * 0.3048, 3);
			double value2 = Math.Round(xYZ.Y * 0.3048, 3);
			OriginDisplay = $"X={value:0.000}m, Y={value2:0.000}m";
			if (!IsDataCollected)
			{
				Rt0mW9EhSYT($"Đã chọn gốc: X={value:0.000}m, Y={value2:0.000}m", StatusType.Success);
			}
			else
			{
				IsDataCollected = false;
				Rt0mW9EhSYT("Gốc tọa độ đã thay đổi. Nhấn Thu thập lại.", StatusType.Warning);
			}
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
		}
		catch (Exception ex2)
		{
			Rt0mW9EhSYT("Lỗi chọn gốc: " + ex2.Message, StatusType.Error);
		}
		finally
		{
			ShowWindowAction?.Invoke();
		}
	}

	private void cJfmW2CWIve(object object_2)
	{
		Sn4mWOQR3ge = 0.0;
		e2WmWq4oxjr = 0.0;
		HasCustomOrigin = false;
		OriginDisplay = "Gốc mặc định (0, 0)";
		if (IsDataCollected)
		{
			IsDataCollected = false;
			Rt0mW9EhSYT("Gốc tọa độ đã reset. Nhấn Thu thập lại.", StatusType.Warning);
		}
	}

	[CompilerGenerated]
	private bool rgtmWfdwML8(object object_2)
	{
		return !IsProcessing;
	}

	[CompilerGenerated]
	private bool bPomWIKwAqw(object object_2)
	{
		return !IsProcessing;
	}

	[CompilerGenerated]
	private bool osnmWyZmsE9(object object_2)
	{
		return !IsProcessing;
	}

	[CompilerGenerated]
	private bool hvbmWSYokar(object object_2)
	{
		return !IsProcessing;
	}

	[CompilerGenerated]
	private bool zBYmWWTDFvW(object object_2)
	{
		if (!IsProcessing)
		{
			return SelectedElementCount > 0;
		}
		return false;
	}

	[CompilerGenerated]
	private void mVwmW8FlBP3(object object_2)
	{
		CloseAction?.Invoke();
	}

	internal static bool pbxnwg6G96d8movtX79Z()
	{
		return DmWHCk6GMeHEBfimOYxv == null;
	}
}
