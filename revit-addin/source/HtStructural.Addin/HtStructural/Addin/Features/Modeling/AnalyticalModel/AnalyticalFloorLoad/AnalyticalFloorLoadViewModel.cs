using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using HtStructural.Addin.Models;
using Microsoft.Win32;
using Newtonsoft.Json;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.WallLoad;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.AnalyticalFloorLoad;

public class AnalyticalFloorLoadViewModel : ObservableObject, IDisposable
{
	private object n3djch1NWQP;

	private LiveLoadConfig zsajcwoBdZx;

	private double KvLjcQCvqDi;

	private double JQcjc6tcXxq;

	private double jRmjcrqEVuI;

	private double ppbjcXwZb6N;

	[CompilerGenerated]
	private ObservableCollection<DeadLoadConfig> Xcwjc0vOPX1;

	[CompilerGenerated]
	private ObservableCollection<LiveLoadConfig> O70jc2KD0TQ;

	[CompilerGenerated]
	private ObservableCollection<FloorLoadTargetItem> pNujcfSvQXl;

	[CompilerGenerated]
	private ObservableCollection<HtStructural.Addin.Models.Material> RdEjcIyj0WS;

	[CompilerGenerated]
	private readonly ICommand ck8jcywDKac;

	[CompilerGenerated]
	private readonly ICommand iU9jcSVTdGW;

	[CompilerGenerated]
	private readonly ICommand oZCjcWQv8Ou;

	[CompilerGenerated]
	private readonly ICommand aZVjc8YX6gq;

	[CompilerGenerated]
	private readonly ICommand T0Yjc5tEEbt;

	[CompilerGenerated]
	private readonly ICommand H1NjcuxC3kf;

	[CompilerGenerated]
	private readonly ICommand Glhjc1DCaFQ;

	private readonly AnalyticalFloorLoadHandler aPAjc7wyrIw;

	private readonly ExternalEvent OFsjcOPU6NM;

	private UIDocument C5ojcqhJrER;

	private Document rVwjcgMVNhh;

	private bool W1djcaAYtyB;

	private FloorLoadTargetItem knijcKAqipm;

	[CompilerGenerated]
	private ObservableCollection<LoadCase> pSGjcEFStgB;

	private LoadCase sL8jc4JE9Ha;

	private LoadCase MMijcoJffoI;

	internal static object KrCRAB62G4oB4Y4PjbY4;

	public ObservableCollection<DeadLoadConfig> DeadConfigs
	{
		[CompilerGenerated]
		get
		{
			return Xcwjc0vOPX1;
		}
		[CompilerGenerated]
		set
		{
			Xcwjc0vOPX1 = value;
		}
	}

	public ObservableCollection<LiveLoadConfig> LiveConfigs
	{
		[CompilerGenerated]
		get
		{
			return O70jc2KD0TQ;
		}
		[CompilerGenerated]
		set
		{
			O70jc2KD0TQ = value;
		}
	}

	public ObservableCollection<FloorLoadTargetItem> TargetItems
	{
		[CompilerGenerated]
		get
		{
			return pNujcfSvQXl;
		}
		[CompilerGenerated]
		set
		{
			pNujcfSvQXl = value;
		}
	}

	public ObservableCollection<HtStructural.Addin.Models.Material> MaterialsDatabase
	{
		[CompilerGenerated]
		get
		{
			return RdEjcIyj0WS;
		}
		[CompilerGenerated]
		set
		{
			RdEjcIyj0WS = value;
		}
	}

	public DeadLoadConfig SelectedDeadConfig
	{
		get
		{
			return (DeadLoadConfig)n3djch1NWQP;
		}
		set
		{
			if (n3djch1NWQP == value)
			{
				return;
			}
			if (n3djch1NWQP != null)
			{
				((ObservableObject)n3djch1NWQP).PropertyChanged -= e64jcH6tKhZ;
			}
			n3djch1NWQP = value;
			OnPropertyChanged("SelectedDeadConfig");
			if (n3djch1NWQP != null)
			{
				((ObservableObject)n3djch1NWQP).PropertyChanged += e64jcH6tKhZ;
				if (!string.IsNullOrEmpty(((DeadLoadConfig)n3djch1NWQP).AssociatedLiveLoadName) && LiveConfigs != null)
				{
					LiveLoadConfig liveLoadConfig2 = LiveConfigs.FirstOrDefault((LiveLoadConfig liveLoadConfig_0) => liveLoadConfig_0.TenCongNang == ((DeadLoadConfig)n3djch1NWQP).AssociatedLiveLoadName);
					if (liveLoadConfig2 != null)
					{
						SelectedLiveConfig = liveLoadConfig2;
					}
				}
			}
			ooAjcjSkKAg();
		}
	}

	public LiveLoadConfig SelectedLiveConfig
	{
		get
		{
			return zsajcwoBdZx;
		}
		set
		{
			zsajcwoBdZx = value;
			OnPropertyChanged("SelectedLiveConfig");
			ooAjcjSkKAg();
		}
	}

	public double CurrentDeadLoadArea
	{
		get
		{
			return KvLjcQCvqDi;
		}
		set
		{
			KvLjcQCvqDi = value;
			OnPropertyChanged("CurrentDeadLoadArea");
		}
	}

	public double CurrentDeadLoadFactored
	{
		get
		{
			return JQcjc6tcXxq;
		}
		set
		{
			JQcjc6tcXxq = value;
			OnPropertyChanged("CurrentDeadLoadFactored");
		}
	}

	public double CurrentLiveLoadArea
	{
		get
		{
			return jRmjcrqEVuI;
		}
		set
		{
			jRmjcrqEVuI = value;
			OnPropertyChanged("CurrentLiveLoadArea");
		}
	}

	public double CurrentLiveLoadFactored
	{
		get
		{
			return ppbjcXwZb6N;
		}
		set
		{
			ppbjcXwZb6N = value;
			OnPropertyChanged("CurrentLiveLoadFactored");
		}
	}

	public ICommand PickCommand
	{
		[CompilerGenerated]
		get
		{
			return ck8jcywDKac;
		}
	}

	public ICommand LoadFromEtabsCommand
	{
		[CompilerGenerated]
		get
		{
			return iU9jcSVTdGW;
		}
	}

	public ICommand ApplyCommand
	{
		[CompilerGenerated]
		get
		{
			return oZCjcWQv8Ou;
		}
	}

	public ICommand AssignToEtabsCommand
	{
		[CompilerGenerated]
		get
		{
			return aZVjc8YX6gq;
		}
	}

	public ICommand OpenConfigManagerCommand
	{
		[CompilerGenerated]
		get
		{
			return T0Yjc5tEEbt;
		}
	}

	public ICommand ExportToExcelCommand
	{
		[CompilerGenerated]
		get
		{
			return H1NjcuxC3kf;
		}
	}

	public ICommand ExportHtmlCommand
	{
		[CompilerGenerated]
		get
		{
			return Glhjc1DCaFQ;
		}
	}

	public FloorLoadTargetItem SelectedTargetItem
	{
		get
		{
			return knijcKAqipm;
		}
		set
		{
			knijcKAqipm = value;
			OnPropertyChanged("SelectedTargetItem");
			if (value != null && !string.IsNullOrEmpty(value.ThongTin) && value.TenTang == "ETABS Data")
			{
				try
				{
					new EtabsModelExporter("").fMGjDvgGlLo(value.ThongTin);
				}
				catch
				{
				}
			}
		}
	}

	public ObservableCollection<LoadCase> LoadCases
	{
		[CompilerGenerated]
		get
		{
			return pSGjcEFStgB;
		}
		[CompilerGenerated]
		set
		{
			pSGjcEFStgB = value;
		}
	}

	public LoadCase SelectedDeadLoadCase
	{
		get
		{
			return sL8jc4JE9Ha;
		}
		set
		{
			sL8jc4JE9Ha = value;
			OnPropertyChanged("SelectedDeadLoadCase");
		}
	}

	public LoadCase SelectedLiveLoadCase
	{
		get
		{
			return MMijcoJffoI;
		}
		set
		{
			MMijcoJffoI = value;
			OnPropertyChanged("SelectedLiveLoadCase");
		}
	}

	private void e64jcH6tKhZ(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "Layers")
		{
			ooAjcjSkKAg();
		}
	}

	public AnalyticalFloorLoadViewModel(AnalyticalFloorLoadHandler analyticalFloorLoadHandler_1, ExternalEvent externalEvent_1, UIDocument uidocument_1)
	{
		aPAjc7wyrIw = analyticalFloorLoadHandler_1;
		OFsjcOPU6NM = externalEvent_1;
		C5ojcqhJrER = uidocument_1;
		rVwjcgMVNhh = uidocument_1.Document;
		n6ejcCjaEKj();
		p4LjcUEXAAE();
		LiveConfigs = new ObservableCollection<LiveLoadConfig>(LiveLoadConfig.AJvjNrVfdBw());
		TargetItems = new ObservableCollection<FloorLoadTargetItem>();
		PIyjcxY7vyo();
		ck8jcywDKac = new RelayCommand(esXjccflgxY);
		iU9jcSVTdGW = new RelayCommand(qD4jc3Bknta);
		oZCjcWQv8Ou = new RelayCommand(YxBjcTNU6FT);
		aZVjc8YX6gq = new RelayCommand(QBZjcZqR3aX, (object object_3) => SelectedDeadLoadCase != null || SelectedLiveLoadCase != null);
		T0Yjc5tEEbt = new RelayCommand(ubFjcNisM3n);
		H1NjcuxC3kf = new RelayCommand(PdOjcJnCe2e, (object object_3) => DeadConfigs != null && DeadConfigs.Count > 0);
		Glhjc1DCaFQ = new RelayCommand(Ailjce3uQ7n, (object object_3) => DeadConfigs != null && DeadConfigs.Count > 0);
		if (DeadConfigs.Any())
		{
			SelectedDeadConfig = DeadConfigs.First();
		}
		if (LiveConfigs.Any())
		{
			SelectedLiveConfig = LiveConfigs.First();
		}
		uxajcD8cWUh();
	}

	private void p4LjcUEXAAE()
	{
		List<DeadLoadConfig> list = (from c in DeadLoadConfig.cHojNRlnJLg()
			orderby c.TenCauTao
			select c).ToList();
		if (DeadConfigs == null)
		{
			DeadConfigs = new ObservableCollection<DeadLoadConfig>(list);
			return;
		}
		DeadConfigs.Clear();
		foreach (DeadLoadConfig item in list)
		{
			DeadConfigs.Add(item);
		}
	}

	private string d3vjcLLXqMB()
	{
		string text = LoadDatabasePathSettings.dX4nAN4ovsl("FloorDeadLoad");
		if (!string.IsNullOrEmpty(text))
		{
			return Path.Combine(text, "analytical_floor_materials.json");
		}
		string text2 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructuralSettings");
		if (!Directory.Exists(text2))
		{
			Directory.CreateDirectory(text2);
		}
		return Path.Combine(text2, "analytical_floor_materials.json");
	}

	private void n6ejcCjaEKj()
	{
		MaterialsDatabase = new ObservableCollection<HtStructural.Addin.Models.Material>();
		string path = d3vjcLLXqMB();
		try
		{
			if (File.Exists(path))
			{
				List<HtStructural.Addin.Models.Material> list = JsonConvert.DeserializeObject<List<HtStructural.Addin.Models.Material>>(File.ReadAllText(path, Encoding.UTF8));
				if (list != null && list.Count > 0)
				{
					FloorLoadDatabase floorLoadDatabase2 = FloorLoadDefaultDatabase.XONnZ93XhUq();
					foreach (HtStructural.Addin.Models.Material m in list)
					{
						if (string.IsNullOrWhiteSpace(m.Category))
						{
							HtStructural.Addin.Models.Material material = floorLoadDatabase2.Materials.FirstOrDefault((HtStructural.Addin.Models.Material d) => string.Equals(d.Name?.Trim(), m.Name?.Trim(), StringComparison.OrdinalIgnoreCase));
							if (material != null && !string.IsNullOrWhiteSpace(material.Category))
							{
								m.Category = material.Category;
							}
						}
						MaterialsDatabase.Add(m);
					}
					{
						foreach (HtStructural.Addin.Models.Material lPMBjf6EaOB in floorLoadDatabase2.Materials)
						{
							if (!MaterialsDatabase.Any((HtStructural.Addin.Models.Material material2) => string.Equals(material2.Name?.Trim(), lPMBjf6EaOB.Name?.Trim(), StringComparison.OrdinalIgnoreCase)))
							{
								MaterialsDatabase.Add(lPMBjf6EaOB);
							}
						}
						return;
					}
				}
			}
		}
		catch
		{
		}
		foreach (HtStructural.Addin.Models.Material material2 in FloorLoadDefaultDatabase.XONnZ93XhUq().Materials)
		{
			MaterialsDatabase.Add(material2);
		}
		y8Ijci2NNfs();
	}

	private void y8Ijci2NNfs()
	{
		try
		{
			string path = d3vjcLLXqMB();
			string contents = JsonConvert.SerializeObject(MaterialsDatabase.ToList(), Formatting.Indented);
			File.WriteAllText(path, contents, Encoding.UTF8);
		}
		catch
		{
		}
	}

	private void Ailjce3uQ7n(object object_3 = null)
	{
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Filter = "HTML Document (*.html)|*.html",
			Title = "Lưu thuyết minh HTML Tải Sàn (Không đổi tên file)",
			FileName = "ThuyetMinh_TaiSan.html"
		};
		if (saveFileDialog.ShowDialog() != true)
		{
			return;
		}
		try
		{
			uxajcD8cWUh();
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT_Structural", "Configs", "ThuyetMinh_TaiSan.html");
			if (File.Exists(text))
			{
				File.Copy(text, saveFileDialog.FileName, overwrite: true);
				MessageBox.Show("Xuất file HTML thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi khi xuất HTML: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void juyjclRN6Yc(object object_3 = null)
	{
		MaterialsDatabase.Add(new HtStructural.Addin.Models.Material
		{
			Name = "Vật liệu mới",
			UnitWeight = 18.0,
			LoadFactor = 1.1
		});
	}

	private void HfLjcMghtW2(object object_3)
	{
		if (object_3 is HtStructural.Addin.Models.Material item && MaterialsDatabase.Contains(item))
		{
			MaterialsDatabase.Remove(item);
		}
	}

	private void QHyjc9ue3Jb(object object_3 = null)
	{
		y8Ijci2NNfs();
		TaskDialog.Show("Thông báo", "Lưu CSDL vật liệu thành công!");
	}

	private void PIyjcxY7vyo()
	{
		List<LoadCase> list = (from LoadCase c in new FilteredElementCollector(rVwjcgMVNhh).OfClass(typeof(LoadCase))
			orderby c.Name
			select c).ToList();
		LoadCases = new ObservableCollection<LoadCase>(list);
		LoadCase loadCase = list.FirstOrDefault((LoadCase c) => c.Name.ToUpper().Contains("DEAD") || c.Name.ToUpper().Contains("TĨNH"));
		if (loadCase == null)
		{
			if (list.Any())
			{
				SelectedDeadLoadCase = list.First();
			}
		}
		else
		{
			SelectedDeadLoadCase = loadCase;
		}
		LoadCase loadCase2 = list.FirstOrDefault((LoadCase c) => c.Name.ToUpper().Contains("LIVE") || c.Name.ToUpper().Contains("HOẠT"));
		if (loadCase2 == null)
		{
			if (list.Any())
			{
				SelectedLiveLoadCase = list.First();
			}
		}
		else
		{
			SelectedLiveLoadCase = loadCase2;
		}
	}

	private double ktJjcmHhjti(string string_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return 0.0;
		}
		double.TryParse(string_0.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var result);
		return result;
	}

	private void ooAjcjSkKAg()
	{
		if (W1djcaAYtyB)
		{
			return;
		}
		double num = 0.0;
		double num2 = 0.0;
		if (SelectedDeadConfig != null && SelectedDeadConfig.Layers != null)
		{
			foreach (FloorLoadLayer layer in SelectedDeadConfig.Layers)
			{
				num += layer.Load;
				num2 += layer.DesignLoad;
			}
		}
		CurrentDeadLoadArea = Math.Round(num, 3);
		CurrentDeadLoadFactored = Math.Round(num2, 3);
		if (SelectedLiveConfig != null)
		{
			CurrentLiveLoadArea = Math.Round(SelectedLiveConfig.GiaTriTieuChuan, 2);
			CurrentLiveLoadFactored = Math.Round(SelectedLiveConfig.GiaTriTieuChuan * SelectedLiveConfig.HeSoVuotTai, 2);
		}
		else
		{
			CurrentLiveLoadArea = 0.0;
			CurrentLiveLoadFactored = 0.0;
		}
		if (TargetItems == null)
		{
			return;
		}
		foreach (FloorLoadTargetItem targetItem in TargetItems)
		{
			targetItem.DeadLoadInfo = CurrentDeadLoadArea.ToString("F2") + " (TC)";
			targetItem.LiveLoadInfo = CurrentLiveLoadArea.ToString("F2") + " (TC)";
			targetItem.TenGroup = ((SelectedDeadConfig == null) ? "" : SelectedDeadConfig.TenCauTao);
		}
	}

	private void ubFjcNisM3n(object object_3 = null)
	{
		try
		{
			string ByoBjya1Ugo = SelectedDeadConfig?.TenCauTao;
			FloorLoadConfigWindow floorLoadConfigWindow = new FloorLoadConfigWindow();
			new WindowInteropHelper(floorLoadConfigWindow).Owner = Process.GetCurrentProcess().MainWindowHandle;
			if (floorLoadConfigWindow.ShowDialog() != true)
			{
				return;
			}
			n6ejcCjaEKj();
			p4LjcUEXAAE();
			if (DeadConfigs.Any())
			{
				DeadLoadConfig deadLoadConfig2 = DeadConfigs.FirstOrDefault((DeadLoadConfig c) => c.TenCauTao == ByoBjya1Ugo);
				SelectedDeadConfig = deadLoadConfig2 ?? DeadConfigs.First();
			}
			uxajcD8cWUh();
		}
		catch (Exception ex)
		{
			TaskDialog.Show("Loi mo cua so", ex.ToString());
		}
	}

	private void esXjccflgxY(object object_3 = null)
	{
		aPAjc7wyrIw.Request = AnalyticalFloorLoadRequestId.PickObjects;
		OFsjcOPU6NM.Raise();
	}

	private void YxBjcTNU6FT(object object_3 = null)
	{
		aPAjc7wyrIw.Request = AnalyticalFloorLoadRequestId.ApplyLoads;
		OFsjcOPU6NM.Raise();
	}

	private void qD4jc3Bknta(object object_3 = null)
	{
		try
		{
			List<EtabsModelExporter.fhomrHBcnMqjpvjpNmvF> list = new EtabsModelExporter("").qEdjDGV9Ito(out var string_);
			if (string.IsNullOrEmpty(string_))
			{
				if (list != null && list.Count != 0)
				{
					TargetItems.Clear();
					{
						foreach (EtabsModelExporter.fhomrHBcnMqjpvjpNmvF item in list)
						{
							TargetItems.Add(new FloorLoadTargetItem
							{
								PanelId = ElementId.InvalidElementId,
								TenTang = "ETABS Data",
								CaoDo = item.Elevation,
								Area = 0.0,
								ThongTin = item.Name,
								TenGroup = ((SelectedDeadConfig != null) ? SelectedDeadConfig.TenCauTao : ""),
								DeadLoadInfo = CurrentDeadLoadArea.ToString("F2") + " (TC)",
								LiveLoadInfo = CurrentLiveLoadArea.ToString("F2") + " (TC)"
							});
						}
						return;
					}
				}
				TaskDialog.Show("Thông báo", "Không tìm thấy Sàn nào đang được chọn trong ETABS.");
			}
			else
			{
				TaskDialog.Show("Lỗi ETABS", string_);
			}
		}
		catch (Exception ex)
		{
			TaskDialog.Show("Lỗi", "Đã có lỗi xảy ra:\n" + ex.Message);
		}
	}

	private void QBZjcZqR3aX(object object_3 = null)
	{
		try
		{
			string text = SelectedDeadLoadCase?.Name;
			double num = Math.Round(CurrentDeadLoadArea, 3);
			string text2 = SelectedLiveLoadCase?.Name;
			double num2 = Math.Round(CurrentLiveLoadArea, 3);
			if (string.IsNullOrEmpty(text) && string.IsNullOrEmpty(text2))
			{
				TaskDialog.Show("Cảnh báo", "Vui lòng chọn ít nhất một Load Case để gán tải.");
				return;
			}
			if (TargetItems == null || TargetItems.Count == 0)
			{
				TaskDialog.Show("Cảnh báo", "Vui lòng 'Load Sàn (Etabs)' trước khi gán tải.");
				return;
			}
			List<string> list = (from x in TargetItems
				where x.PanelId == ElementId.InvalidElementId && x.TenTang == "ETABS Data"
				select x.ThongTin).ToList();
			if (list.Count != 0)
			{
				if (!new EtabsModelExporter("").ROdjDw0SRJp(list, text, num, text2, num2, out var string_))
				{
					TaskDialog.Show("Lỗi ETABS", "Không thể gán tải:\n" + string_);
					return;
				}
				TaskDialog.Show("Thành công", $"Đã gán Tĩnh tải ({num} kN/m²) và Hoạt tải ({num2} kN/m²) sang {list.Count} Sàn ETABS.");
			}
			else
			{
				TaskDialog.Show("Cảnh báo", "Không có cấu kiện ETABS nào trong bảng (Name column: " + string.Join(",", TargetItems.Select((FloorLoadTargetItem t) => t.ThongTin)) + "). Hãy chọn Sàn ở Etabs và bấm Load.");
			}
		}
		catch (Exception ex)
		{
			TaskDialog.Show("Lỗi", "Đã có lỗi xảy ra:\n" + ex.Message);
		}
	}

	public void XEUjcPhsggv(UIDocument uidocument_1)
	{
		C5ojcqhJrER = uidocument_1;
		rVwjcgMVNhh = uidocument_1.Document;
		FloorLoadPanelPicker.HXsjNKLkU1b(uidocument_1.Application, this);
	}

	public void dZXjcRS6geK(UIDocument uidocument_1)
	{
		C5ojcqhJrER = uidocument_1;
		rVwjcgMVNhh = uidocument_1.Document;
		FloorLoadPanelPicker.BSSjNaJ7bxs(uidocument_1.Application, this);
	}

	private void PdOjcJnCe2e(object object_3 = null)
	{
		if (DeadConfigs == null || DeadConfigs.Count == 0)
		{
			TaskDialog.Show("Thông báo", "Chưa có cấu hình sàn nào để xuất.");
			return;
		}
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Filter = "Excel Files|*.xlsx",
			Title = "Xuất thuyết minh tải trọng sàn",
			FileName = $"TaiTrongSan_{DateTime.Now:yyyyMMdd}.xlsx"
		};
		if (saveFileDialog.ShowDialog() != true)
		{
			return;
		}
		try
		{
			FloorLoadExcelExporter.Export(saveFileDialog.FileName, DeadConfigs.ToList(), LiveConfigs?.ToList());
			TaskDialog.Show("Thành công", $"Đã xuất {DeadConfigs.Count} loại sàn ra Excel thành công!");
		}
		catch (Exception ex)
		{
			TaskDialog.Show("Lỗi", "Không thể xuất Excel:\n" + ex.Message);
		}
	}

	public void Dispose()
	{
	}

	private void uxajcD8cWUh()
	{
		try
		{
			if (DeadConfigs != null && DeadConfigs.Count != 0)
			{
				string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT_Structural", "Configs");
				if (!Directory.Exists(text))
				{
					Directory.CreateDirectory(text);
				}
				FloorLoadHtmlExporter.wSBjNOUsZfX(text, DeadConfigs.ToList(), LiveConfigs?.ToList());
			}
		}
		catch
		{
		}
	}

	[CompilerGenerated]
	private bool js6jcbOEmyZ(LiveLoadConfig liveLoadConfig_0)
	{
		return liveLoadConfig_0.TenCongNang == ((DeadLoadConfig)n3djch1NWQP).AssociatedLiveLoadName;
	}

	[CompilerGenerated]
	private bool pIqjcv2Ys8H(object object_3)
	{
		if (SelectedDeadLoadCase == null)
		{
			return SelectedLiveLoadCase != null;
		}
		return true;
	}

	[CompilerGenerated]
	private bool rJFjcBRmmg2(object object_3)
	{
		if (DeadConfigs != null)
		{
			return DeadConfigs.Count > 0;
		}
		return false;
	}

	[CompilerGenerated]
	private bool LXqjcGFROcK(object object_3)
	{
		if (DeadConfigs == null)
		{
			return false;
		}
		return DeadConfigs.Count > 0;
	}

	internal static bool CSO1Dy62hocmuv5rV2dZ()
	{
		return KrCRAB62G4oB4Y4PjbY4 == null;
	}
}
