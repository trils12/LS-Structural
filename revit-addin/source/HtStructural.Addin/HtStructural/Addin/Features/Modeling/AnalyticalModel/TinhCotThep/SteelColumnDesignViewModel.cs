using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotThep;

public sealed class SteelColumnDesignViewModel : INotifyPropertyChanged
{
	private readonly ExternalEvent eHpx33TKHEv;

	private SteelColumnItem Cvcx3ZvmJdM;

	private string EvJx3PqqX0f = "Chọn cột Structural Columns trong Revit rồi bấm Lấy lựa chọn Revit, hoặc bấm Lấy từ ETABS.";

	private bool dUYx3RNiZnJ;

	[CompilerGenerated]
	private readonly ObservableCollection<SteelColumnComboItem> mdFx3Jkl58N = new ObservableCollection<SteelColumnComboItem>();

	[CompilerGenerated]
	private readonly List<SteelColumnShapeOption> nsXx3Ds77l5 = new List<SteelColumnShapeOption>
	{
		new SteelColumnShapeOption
		{
			Type = SteelColumnShapeType.IShape,
			DisplayName = "Chữ I / H (Đều & Vát PEB)"
		},
		new SteelColumnShapeOption
		{
			Type = SteelColumnShapeType.BoxShape,
			DisplayName = "Hộp chữ nhật / vuông (RHS / SHS)"
		},
		new SteelColumnShapeOption
		{
			Type = SteelColumnShapeType.PipeShape,
			DisplayName = "Ống tròn (CHS / Pipe)"
		}
	};

	[CompilerGenerated]
	private readonly ObservableCollection<SteelColumnItem> vyix3boBnyi;

	[CompilerGenerated]
	private readonly ICommand Dd4x3vj7So8;

	[CompilerGenerated]
	private readonly ICommand zuDx3BNvXE6;

	[CompilerGenerated]
	private readonly ICommand ay4x3G1ewnW;

	[CompilerGenerated]
	private readonly ICommand zpvx3hNhWQm;

	[CompilerGenerated]
	private readonly ICommand detx3wKghmM;

	[CompilerGenerated]
	private readonly ICommand q9ix3Q7nXDt;

	[CompilerGenerated]
	private readonly ICommand ctFx36J8iPc;

	[CompilerGenerated]
	private readonly ICommand Dd3x3rgySbE;

	[CompilerGenerated]
	private readonly ICommand Bjbx3XdsWkG;

	[CompilerGenerated]
	private readonly ICommand hU2x303FeLR;

	[CompilerGenerated]
	private readonly ICommand iYGx32RJh6I;

	[CompilerGenerated]
	private readonly ICommand m7Dx3fsR0RW;

	internal static object yTm6G76e7qViwZ3EJ3vO;

	public ObservableCollection<SteelColumnComboItem> AvailableCombosList
	{
		[CompilerGenerated]
		get
		{
			return mdFx3Jkl58N;
		}
	}

	public string SelectedCombosSummary => $"Đã chọn: {Enumerable.Count(AvailableCombosList, (SteelColumnComboItem c) => c.IsSelected)}/{AvailableCombosList.Count} tổ hợp";

	public List<SteelColumnShapeOption> ShapeTypes
	{
		[CompilerGenerated]
		get
		{
			return nsXx3Ds77l5;
		}
	}

	public ObservableCollection<SteelColumnItem> Items
	{
		[CompilerGenerated]
		get
		{
			return vyix3boBnyi;
		}
	}

	public List<SteelColumnMaterialPreset> MaterialPresets => SteelColumnPresetCatalog.Materials;

	public List<SteelColumnSectionPreset> SectionPresets => SteelColumnPresetCatalog.Sections;

	public List<SteelColumnSectionPreset> FilteredSectionPresets
	{
		get
		{
			if (SelectedItem?.Input != null)
			{
				return SteelColumnPresetCatalog.Sections.FindAll((SteelColumnSectionPreset steelColumnSectionPreset_0) => steelColumnSectionPreset_0.ShapeType == SelectedItem.Input.ShapeType);
			}
			return SteelColumnPresetCatalog.Sections;
		}
	}

	public SteelColumnMaterialPreset SelectedMaterialPreset
	{
		get
		{
			if (SelectedItem?.Input != null)
			{
				return SteelColumnPresetCatalog.Materials.Find((SteelColumnMaterialPreset steelColumnMaterialPreset_0) => steelColumnMaterialPreset_0.Name == SelectedItem.Input.MaterialPresetName) ?? SteelColumnPresetCatalog.Materials[0];
			}
			return null;
		}
		set
		{
			if (value != null && SelectedItem?.Input != null)
			{
				SelectedItem.Input.MaterialPresetName = value.Name;
				if (!value.Name.StartsWith("--"))
				{
					SelectedItem.Input.FyMpa = value.FyMpa;
					SelectedItem.Input.ElasticModulusMpa = value.ElasticModulusMpa;
					SelectedItem.Input.GammaM = value.GammaM;
					SelectedItem.Input.GammaC = value.GammaC;
				}
				I4LxTYqQSaF("SelectedMaterialPreset");
			}
		}
	}

	public SteelColumnSectionPreset SelectedSectionPreset
	{
		get
		{
			if (SelectedItem?.Input != null)
			{
				return SteelColumnPresetCatalog.Sections.Find((SteelColumnSectionPreset steelColumnSectionPreset_0) => steelColumnSectionPreset_0.Name == SelectedItem.Input.SectionPresetName) ?? FilteredSectionPresets.FirstOrDefault() ?? SteelColumnPresetCatalog.Sections[0];
			}
			return null;
		}
		set
		{
			if (value != null && SelectedItem?.Input != null)
			{
				SelectedItem.Input.SectionPresetName = value.Name;
				if (!value.Name.StartsWith("--"))
				{
					SelectedItem.Input.ShapeType = value.ShapeType;
					SelectedItem.Input.HeightBaseMm = value.HeightBaseMm;
					SelectedItem.Input.HeightTopMm = value.HeightTopMm;
					SelectedItem.Input.HeightCheckMm = value.HeightCheckMm;
					SelectedItem.Input.FlangeWidthMm = value.FlangeWidthMm;
					SelectedItem.Input.WebThicknessMm = value.WebThicknessMm;
					SelectedItem.Input.FlangeThicknessMm = value.FlangeThicknessMm;
					SelectedItem.Input.IsTapered = value.IsTapered;
				}
				I4LxTYqQSaF("SelectedSectionPreset");
			}
		}
	}

	public SteelColumnItem SelectedItem
	{
		get
		{
			return Cvcx3ZvmJdM;
		}
		set
		{
			if (Cvcx3ZvmJdM == value)
			{
				return;
			}
			if (Cvcx3ZvmJdM?.Input != null)
			{
				Cvcx3ZvmJdM.Input.PropertyChanged -= sL5xTFp1u6Q;
			}
			Cvcx3ZvmJdM = value;
			if (Cvcx3ZvmJdM?.Input != null)
			{
				Cvcx3ZvmJdM.Input.PropertyChanged += sL5xTFp1u6Q;
				if (Cvcx3ZvmJdM.Result == null)
				{
					inwxTavjHWE();
				}
			}
			I4LxTYqQSaF("SelectedItem");
			I4LxTYqQSaF("FilteredSectionPresets");
			I4LxTYqQSaF("SelectedMaterialPreset");
			I4LxTYqQSaF("SelectedSectionPreset");
			CommandManager.InvalidateRequerySuggested();
		}
	}

	public string StatusText
	{
		get
		{
			return EvJx3PqqX0f;
		}
		private set
		{
			if (!(EvJx3PqqX0f == value))
			{
				EvJx3PqqX0f = value;
				I4LxTYqQSaF("StatusText");
			}
		}
	}

	public bool HasError
	{
		get
		{
			return dUYx3RNiZnJ;
		}
		private set
		{
			if (dUYx3RNiZnJ != value)
			{
				dUYx3RNiZnJ = value;
				I4LxTYqQSaF("HasError");
			}
		}
	}

	public ICommand RefreshSelectionCommand
	{
		[CompilerGenerated]
		get
		{
			return Dd4x3vj7So8;
		}
	}

	public ICommand ImportFromEtabsCommand
	{
		[CompilerGenerated]
		get
		{
			return zuDx3BNvXE6;
		}
	}

	public ICommand CalculateSelectedCommand
	{
		[CompilerGenerated]
		get
		{
			return ay4x3G1ewnW;
		}
	}

	public ICommand CalculateAllCommand
	{
		[CompilerGenerated]
		get
		{
			return zpvx3hNhWQm;
		}
	}

	public ICommand ExportHtmlCommand
	{
		[CompilerGenerated]
		get
		{
			return detx3wKghmM;
		}
	}

	public ICommand CopyExplanationCommand
	{
		[CompilerGenerated]
		get
		{
			return q9ix3Q7nXDt;
		}
	}

	public ICommand OpenTheoryPdfCommand
	{
		[CompilerGenerated]
		get
		{
			return ctFx36J8iPc;
		}
	}

	public ICommand AddManualCommand
	{
		[CompilerGenerated]
		get
		{
			return Dd3x3rgySbE;
		}
	}

	public ICommand LoadEtabsCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return Bjbx3XdsWkG;
		}
	}

	public ICommand SelectAllCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return hU2x303FeLR;
		}
	}

	public ICommand DeselectAllCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return iYGx32RJh6I;
		}
	}

	public ICommand SelectOnlyUlsCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return m7Dx3fsR0RW;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public SteelColumnDesignViewModel(UIDocument uidocument_0)
	{
		vyix3boBnyi = new ObservableCollection<SteelColumnItem>();
		SteelColumnDesignExternalEventHandler handler = new SteelColumnDesignExternalEventHandler(this);
		eHpx33TKHEv = ExternalEvent.Create(handler);
		Dd4x3vj7So8 = new RelayCommand((object object_1) =>
		{
			RS4xTOAqko5();
		});
		zuDx3BNvXE6 = new RelayCommand((object object_1) =>
		{
			slbxTgku7xR();
		});
		ay4x3G1ewnW = new RelayCommand((object object_1) =>
		{
			inwxTavjHWE();
		}, (object object_1) => SelectedItem != null);
		zpvx3hNhWQm = new RelayCommand((object object_1) =>
		{
			gtSxTKdrYwl();
		}, (object object_1) => Items.Count > 0);
		detx3wKghmM = new RelayCommand((object object_1) =>
		{
			YRJxT4T2biq();
		}, (object object_1) => SelectedItem?.Result != null);
		q9ix3Q7nXDt = new RelayCommand((object object_1) =>
		{
			VK5xTo4ihwp();
		}, (object object_1) => SelectedItem?.Result != null);
		ctFx36J8iPc = new RelayCommand((object object_1) =>
		{
			BLTxTkmhfjs();
		});
		Dd3x3rgySbE = new RelayCommand((object object_1) =>
		{
			AvAxTEZI3Xo();
		});
		Bjbx3XdsWkG = new RelayCommand((object object_1) =>
		{
			jWfxTqoyi1n();
		});
		hU2x303FeLR = new RelayCommand((object object_1) =>
		{
			foreach (SteelColumnComboItem availableCombos in AvailableCombosList)
			{
				availableCombos.IsSelected = true;
			}
			I4LxTYqQSaF("SelectedCombosSummary");
		});
		iYGx32RJh6I = new RelayCommand((object object_1) =>
		{
			foreach (SteelColumnComboItem availableCombos2 in AvailableCombosList)
			{
				availableCombos2.IsSelected = false;
			}
			I4LxTYqQSaF("SelectedCombosSummary");
		});
		m7Dx3fsR0RW = new RelayCommand((object object_1) =>
		{
			foreach (SteelColumnComboItem availableCombos3 in AvailableCombosList)
			{
				availableCombos3.IsSelected = availableCombos3.Name.IndexOf("ULS", StringComparison.OrdinalIgnoreCase) >= 0;
			}
			I4LxTYqQSaF("SelectedCombosSummary");
		});
		string[] array = new string[4] { "ULS_MAX", "ULS_MIN", "ULS_01", "ULS_02" };
		foreach (string text in array)
		{
			SteelColumnComboItem steelColumnComboItem2 = new SteelColumnComboItem
			{
				Name = text,
				IsSelected = text.StartsWith("ULS")
			};
			steelColumnComboItem2.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
			{
				I4LxTYqQSaF("SelectedCombosSummary");
			};
			AvailableCombosList.Add(steelColumnComboItem2);
		}
		I4LxTYqQSaF("SelectedCombosSummary");
		bxlxT7tBfTE(uidocument_0);
		if (Items.Count == 0)
		{
			AvAxTEZI3Xo();
		}
		inwxTavjHWE();
		try
		{
			jWfxTqoyi1n();
		}
		catch
		{
		}
	}

	public void XEZxT1My4Qf(string string_1, bool bool_1 = false)
	{
		StatusText = string_1;
		HasError = bool_1;
	}

	public void bxlxT7tBfTE(UIDocument uidocument_0)
	{
		List<SteelColumnInput> list = SteelColumnRevitReader.GXLx34jlmuh(uidocument_0);
		if (list == null || list.Count == 0)
		{
			return;
		}
		Items.Clear();
		foreach (SteelColumnInput item2 in list)
		{
			SteelColumnItem item = new SteelColumnItem(item2);
			Items.Add(item);
		}
		SelectedItem = Items.FirstOrDefault();
		XEZxT1My4Qf($"Đã tải {Items.Count} cột thép từ mô hình Revit.");
	}

	private void RS4xTOAqko5()
	{
		eHpx33TKHEv.Raise();
	}

	private void jWfxTqoyi1n()
	{
		List<string> list = SteelColumnEtabsReader.StQx3SP7yWT(out var string_);
		if (list == null || list.Count <= 0)
		{
			XEZxT1My4Qf(string_, bool_1: true);
			return;
		}
		AvailableCombosList.Clear();
		foreach (string item in list)
		{
			bool isSelected = item.IndexOf("ULS", StringComparison.OrdinalIgnoreCase) >= 0 || item.IndexOf("TTGH1", StringComparison.OrdinalIgnoreCase) >= 0;
			SteelColumnComboItem steelColumnComboItem2 = new SteelColumnComboItem
			{
				Name = item,
				IsSelected = isSelected
			};
			steelColumnComboItem2.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
			{
				I4LxTYqQSaF("SelectedCombosSummary");
			};
			AvailableCombosList.Add(steelColumnComboItem2);
		}
		if (!AvailableCombosList.Any((SteelColumnComboItem x) => x.IsSelected))
		{
			foreach (SteelColumnComboItem availableCombos in AvailableCombosList)
			{
				availableCombos.IsSelected = true;
			}
		}
		I4LxTYqQSaF("SelectedCombosSummary");
		XEZxT1My4Qf(string_);
	}

	private void slbxTgku7xR()
	{
		if (AvailableCombosList.Count == 0)
		{
			jWfxTqoyi1n();
		}
		List<string> list = (from c in AvailableCombosList
			where c.IsSelected
			select c.Name).ToList();
		if (list.Count == 0 && AvailableCombosList.Count > 0)
		{
			foreach (SteelColumnComboItem availableCombos in AvailableCombosList)
			{
				availableCombos.IsSelected = true;
			}
			list = AvailableCombosList.Select((SteelColumnComboItem c) => c.Name).ToList();
			I4LxTYqQSaF("SelectedCombosSummary");
		}
		List<SteelColumnItem> list2 = SteelColumnEtabsReader.bQRx382UHOq(list, out var string_);
		if (list2 == null || list2.Count == 0)
		{
			XEZxT1My4Qf(string_, bool_1: true);
			return;
		}
		Items.Clear();
		foreach (SteelColumnItem item in list2)
		{
			Items.Add(item);
		}
		SelectedItem = Items.FirstOrDefault();
		gtSxTKdrYwl();
		XEZxT1My4Qf(string_);
	}

	public void inwxTavjHWE()
	{
		if (SelectedItem?.Input != null)
		{
			try
			{
				SelectedItem.Result = SteelColumnCalculator.Calculate(SelectedItem.Input);
				XEZxT1My4Qf($"Kiểm toán hoàn tất cho cột {SelectedItem.Input.ColumnName}: {SelectedItem.Result.OverallText}.");
			}
			catch (Exception ex)
			{
				XEZxT1My4Qf("Lỗi khi kiểm toán: " + ex.Message, bool_1: true);
			}
		}
	}

	public void gtSxTKdrYwl()
	{
		if (Items.Count == 0)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		foreach (SteelColumnItem item in Items)
		{
			try
			{
				item.Result = SteelColumnCalculator.Calculate(item.Input);
				if (!item.Result.IsPass)
				{
					num2++;
				}
				else
				{
					num++;
				}
			}
			catch
			{
				num2++;
			}
		}
		XEZxT1My4Qf($"Đã kiểm toán {Items.Count} cột thép: {num} ĐẠT, {num2} KHÔNG ĐẠT.");
	}

	public void AvAxTEZI3Xo()
	{
		SteelColumnSectionPreset steelColumnSectionPreset = SteelColumnPresetCatalog.Sections[0];
		SteelColumnItem steelColumnItem = new SteelColumnItem(new SteelColumnInput
		{
			ColumnName = $"Cột C{Items.Count + 1}",
			Story = "Base to Level 1",
			ComboName = "ULS_MAX",
			StationM = 8.66,
			ColumnHeightM = 8.66,
			SectionPresetName = steelColumnSectionPreset.Name,
			IsTapered = steelColumnSectionPreset.IsTapered,
			HeightBaseMm = steelColumnSectionPreset.HeightBaseMm,
			HeightTopMm = steelColumnSectionPreset.HeightTopMm,
			HeightCheckMm = steelColumnSectionPreset.HeightCheckMm,
			FlangeWidthMm = steelColumnSectionPreset.FlangeWidthMm,
			WebThicknessMm = steelColumnSectionPreset.WebThicknessMm,
			FlangeThicknessMm = steelColumnSectionPreset.FlangeThicknessMm,
			EffectiveLengthInPlaneM = 19.47,
			EffectiveLengthOutOfPlaneM = 2.0,
			AxialForceKn = 285.6,
			ShearForceKn = 297.9,
			MajorMomentKnm = 2186.6,
			MinorMomentKnm = 0.0,
			BimomentKnm2 = 0.0,
			MaterialPresetName = "CCT38",
			FyMpa = 240.0,
			ElasticModulusMpa = 206000.0,
			GammaM = 1.05,
			GammaC = 0.95
		});
		Items.Add(steelColumnItem);
		SelectedItem = steelColumnItem;
		inwxTavjHWE();
		XEZxT1My4Qf("Đã thêm một cột thép mới.");
	}

	private void YRJxT4T2biq()
	{
		if (SelectedItem?.Result == null)
		{
			return;
		}
		try
		{
			SteelColumnReportExporter.yOsx3go7elc(SelectedItem);
			XEZxT1My4Qf("Đã xuất báo cáo HTML thành công cho cột " + SelectedItem.Input.ColumnName + ".");
		}
		catch (Exception ex)
		{
			XEZxT1My4Qf("Lỗi khi xuất báo cáo: " + ex.Message, bool_1: true);
		}
	}

	private void VK5xTo4ihwp()
	{
		if (!string.IsNullOrWhiteSpace(SelectedItem?.Result?.FullExplanationText))
		{
			try
			{
				Clipboard.SetText(SelectedItem.Result.FullExplanationText);
				XEZxT1My4Qf("Đã sao chép toàn bộ thuyết minh cột thép vào Clipboard!");
			}
			catch (Exception ex)
			{
				XEZxT1My4Qf("Không thể sao chép: " + ex.Message, bool_1: true);
			}
		}
	}

	public void BLTxTkmhfjs()
	{
		try
		{
			SteelColumnShapeType valueOrDefault = (SelectedItem?.Input?.ShapeType).GetValueOrDefault();
			string text;
			if (valueOrDefault == SteelColumnShapeType.PipeShape)
			{
				text = "THUYET_MINH_THEP_ONG_TCVN5575_2024.pdf";
			}
			else
			{
				text = ((valueOrDefault != SteelColumnShapeType.BoxShape) ? "THUYET_MINH_COT_THEP_I_TCVN5575_2024.pdf" : "THUYET_MINH_COT_THEP_HOP_TCVN5575_2024.pdf");
			}
			string text2 = GZcxTAxyi08(text);
			if (File.Exists(text2))
			{
				Process.Start(new ProcessStartInfo(text2)
				{
					UseShellExecute = true
				});
				XEZxT1My4Qf("Đã mở tài liệu lý thuyết: " + text);
				return;
			}
			string text3 = text.Replace(".pdf", ".html");
			string text4 = GZcxTAxyi08(text3);
			if (File.Exists(text4))
			{
				Process.Start(new ProcessStartInfo(text4)
				{
					UseShellExecute = true
				});
				XEZxT1My4Qf("Đã mở tài liệu lý thuyết HTML: " + text3);
			}
			else
			{
				XEZxT1My4Qf("Không tìm thấy tệp lý thuyết: " + text, bool_1: true);
			}
		}
		catch (Exception ex)
		{
			XEZxT1My4Qf("Lỗi khi mở tài liệu lý thuyết: " + ex.Message, bool_1: true);
		}
	}

	private static string GZcxTAxyi08(string string_1)
	{
		string text = Path.Combine("f:\\00_HtCode\\Docs", string_1);
		if (!File.Exists(text))
		{
			string directoryName = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
			if (!string.IsNullOrEmpty(directoryName))
			{
				string text2 = Path.Combine(directoryName, "Docs", string_1);
				if (File.Exists(text2))
				{
					return text2;
				}
				DirectoryInfo directoryInfo = new DirectoryInfo(directoryName);
				for (int i = 0; i < 5; i++)
				{
					if (directoryInfo == null)
					{
						break;
					}
					string text3 = Path.Combine(directoryInfo.FullName, "Docs", string_1);
					if (!File.Exists(text3))
					{
						directoryInfo = directoryInfo.Parent;
						continue;
					}
					return text3;
				}
			}
			return text;
		}
		return text;
	}

	private void sL5xTFp1u6Q(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "ShapeType")
		{
			I4LxTYqQSaF("FilteredSectionPresets");
			List<SteelColumnSectionPreset> filteredSectionPresets = FilteredSectionPresets;
			if (filteredSectionPresets.Count <= 0 || filteredSectionPresets.Any((SteelColumnSectionPreset steelColumnSectionPreset_0) => steelColumnSectionPreset_0.Name == SelectedItem?.Input?.SectionPresetName))
			{
				I4LxTYqQSaF("SelectedSectionPreset");
			}
			else
			{
				SelectedSectionPreset = filteredSectionPresets[0];
			}
		}
		inwxTavjHWE();
	}

	private void I4LxTYqQSaF([CallerMemberName] string propName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	[CompilerGenerated]
	private void NNHxTd4Lbn3(object object_1)
	{
		RS4xTOAqko5();
	}

	[CompilerGenerated]
	private void Nq5xTphrdZc(object object_1)
	{
		slbxTgku7xR();
	}

	[CompilerGenerated]
	private void axPxTt2K5dO(object object_1)
	{
		inwxTavjHWE();
	}

	[CompilerGenerated]
	private bool rMVxTzGAjHu(object object_1)
	{
		return SelectedItem != null;
	}

	[CompilerGenerated]
	private void N6ax3VqsIax(object object_1)
	{
		gtSxTKdrYwl();
	}

	[CompilerGenerated]
	private bool DQnx3nF6fPZ(object object_1)
	{
		return Items.Count > 0;
	}

	[CompilerGenerated]
	private void bpMx3s0lfU6(object object_1)
	{
		YRJxT4T2biq();
	}

	[CompilerGenerated]
	private bool Y5nx3HT3ECY(object object_1)
	{
		return SelectedItem?.Result != null;
	}

	[CompilerGenerated]
	private void FVyx3UnM1jA(object object_1)
	{
		VK5xTo4ihwp();
	}

	[CompilerGenerated]
	private bool po6x3LPiZ9D(object object_1)
	{
		return SelectedItem?.Result != null;
	}

	[CompilerGenerated]
	private void eApx3CLLkXl(object object_1)
	{
		BLTxTkmhfjs();
	}

	[CompilerGenerated]
	private void OT1x3iUAyNM(object object_1)
	{
		AvAxTEZI3Xo();
	}

	[CompilerGenerated]
	private void sZCx3eoyDu7(object object_1)
	{
		jWfxTqoyi1n();
	}

	[CompilerGenerated]
	private void C7Qx3lggHSY(object object_1)
	{
		foreach (SteelColumnComboItem availableCombos in AvailableCombosList)
		{
			availableCombos.IsSelected = true;
		}
		I4LxTYqQSaF("SelectedCombosSummary");
	}

	[CompilerGenerated]
	private void hhQx3MSbOsN(object object_1)
	{
		foreach (SteelColumnComboItem availableCombos in AvailableCombosList)
		{
			availableCombos.IsSelected = false;
		}
		I4LxTYqQSaF("SelectedCombosSummary");
	}

	[CompilerGenerated]
	private void H6qx39fvt3r(object object_1)
	{
		foreach (SteelColumnComboItem availableCombos in AvailableCombosList)
		{
			availableCombos.IsSelected = availableCombos.Name.IndexOf("ULS", StringComparison.OrdinalIgnoreCase) >= 0;
		}
		I4LxTYqQSaF("SelectedCombosSummary");
	}

	[CompilerGenerated]
	private void Lu6x3xUeZ4a(object? sender, PropertyChangedEventArgs e)
	{
		I4LxTYqQSaF("SelectedCombosSummary");
	}

	[CompilerGenerated]
	private bool Yyhx3mrNipT(SteelColumnSectionPreset steelColumnSectionPreset_0)
	{
		return steelColumnSectionPreset_0.ShapeType == SelectedItem.Input.ShapeType;
	}

	[CompilerGenerated]
	private bool VXtx3jiUag4(SteelColumnMaterialPreset steelColumnMaterialPreset_0)
	{
		return steelColumnMaterialPreset_0.Name == SelectedItem.Input.MaterialPresetName;
	}

	[CompilerGenerated]
	private bool FZ2x3NLZtZk(SteelColumnSectionPreset steelColumnSectionPreset_0)
	{
		return steelColumnSectionPreset_0.Name == SelectedItem.Input.SectionPresetName;
	}

	[CompilerGenerated]
	private void wRgx3cnfVV1(object? sender, PropertyChangedEventArgs e)
	{
		I4LxTYqQSaF("SelectedCombosSummary");
	}

	[CompilerGenerated]
	private bool tPmx3TnFpLu(SteelColumnSectionPreset steelColumnSectionPreset_0)
	{
		return steelColumnSectionPreset_0.Name == SelectedItem?.Input?.SectionPresetName;
	}

	internal static bool OwevpE6eOBoglLES7OZ1()
	{
		return yTm6G76e7qViwZ3EJ3vO == null;
	}
}
