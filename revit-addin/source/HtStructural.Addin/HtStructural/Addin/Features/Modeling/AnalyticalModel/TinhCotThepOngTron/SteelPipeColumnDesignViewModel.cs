using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotThepOngTron;

public sealed class SteelPipeColumnDesignViewModel : INotifyPropertyChanged
{
	private readonly SteelPipeColumnDesignExternalEventHandler XYl9i8WubP3;

	private readonly ExternalEvent ry79i5X1tXo;

	private SteelPipeColumnItem AJ49iu5S8oY;

	private string cJm9i1LpgwJ = "Chọn cột ống Structural Columns trong Revit rồi bấm Lấy lựa chọn Revit, hoặc bấm Lấy từ ETABS.";

	private bool oi59i7695NT;

	[CompilerGenerated]
	private readonly ObservableCollection<SteelPipeComboItem> IUx9iONtjVA = new ObservableCollection<SteelPipeComboItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<SteelPipeColumnItem> OsQ9iqNYrow;

	[CompilerGenerated]
	private readonly ICommand g0J9igoVa3l;

	[CompilerGenerated]
	private readonly ICommand Pwh9ianoXyv;

	[CompilerGenerated]
	private readonly ICommand Kf69iKlRX1Y;

	[CompilerGenerated]
	private readonly ICommand V1e9iEW6J1F;

	[CompilerGenerated]
	private readonly ICommand ji19i43gnp7;

	[CompilerGenerated]
	private readonly ICommand ivf9iog3WZt;

	[CompilerGenerated]
	private readonly ICommand olr9iksrWfk;

	[CompilerGenerated]
	private readonly ICommand TmS9iANjXKU;

	[CompilerGenerated]
	private readonly ICommand EIE9iF9xmxV;

	[CompilerGenerated]
	private readonly ICommand vPS9iYHks2D;

	[CompilerGenerated]
	private readonly ICommand hfP9idlAn4t;

	internal static object wew0SNQAX02LYjAkOVXX;

	public ObservableCollection<SteelPipeComboItem> AvailableCombosList
	{
		[CompilerGenerated]
		get
		{
			return IUx9iONtjVA;
		}
	}

	public string SelectedCombosSummary => $"Đã chọn: {Enumerable.Count(AvailableCombosList, (SteelPipeComboItem c) => c.IsSelected)}/{AvailableCombosList.Count} tổ hợp";

	public ObservableCollection<SteelPipeColumnItem> Items
	{
		[CompilerGenerated]
		get
		{
			return OsQ9iqNYrow;
		}
	}

	public List<SteelPipeMaterialPreset> MaterialPresets => SteelPipePresetCatalog.MaterialPresets;

	public List<PipeSectionPreset> SectionPresets => SteelPipePresetCatalog.SectionPresets;

	public SteelPipeMaterialPreset SelectedMaterialPreset
	{
		get
		{
			if (SelectedItem?.Input == null)
			{
				return null;
			}
			return SteelPipePresetCatalog.MaterialPresets.Find((SteelPipeMaterialPreset d4YCrl9LCPCEX4eD7C37_0) => d4YCrl9LCPCEX4eD7C37_0.Name == SelectedItem.Input.MaterialPresetName) ?? SteelPipePresetCatalog.MaterialPresets[0];
		}
		set
		{
			if (value != null && SelectedItem?.Input != null)
			{
				SelectedItem.Input.MaterialPresetName = value.Name;
				SelectedItem.Input.FyMpa = value.FyMpa;
				SelectedItem.Input.ElasticModulusMpa = value.ElasticModulusMpa;
				SelectedItem.Input.ShearModulusMpa = value.ShearModulusMpa;
				SelectedItem.Input.GammaM = value.GammaM;
				SelectedItem.Input.GammaC = value.GammaC;
				v5G9iP9FsLn("SelectedMaterialPreset");
			}
		}
	}

	public PipeSectionPreset SelectedSectionPreset
	{
		get
		{
			if (SelectedItem?.Input != null)
			{
				return SteelPipePresetCatalog.SectionPresets.Find((PipeSectionPreset pipeSectionPreset_0) => pipeSectionPreset_0.Name == SelectedItem.Input.SectionPresetName) ?? SteelPipePresetCatalog.SectionPresets[0];
			}
			return null;
		}
		set
		{
			if (value != null && SelectedItem?.Input != null)
			{
				SelectedItem.Input.SectionPresetName = value.Name;
				SelectedItem.Input.OuterDiameterMm = value.OuterDiameterMm;
				SelectedItem.Input.WallThicknessMm = value.WallThicknessMm;
				v5G9iP9FsLn("SelectedSectionPreset");
			}
		}
	}

	public SteelPipeColumnItem SelectedItem
	{
		get
		{
			return AJ49iu5S8oY;
		}
		set
		{
			if (AJ49iu5S8oY != null && AJ49iu5S8oY.Input != null)
			{
				AJ49iu5S8oY.Input.PropertyChanged -= E009iZ4r8wV;
			}
			AJ49iu5S8oY = value;
			if (AJ49iu5S8oY != null && AJ49iu5S8oY.Input != null)
			{
				AJ49iu5S8oY.Input.PropertyChanged += E009iZ4r8wV;
			}
			v5G9iP9FsLn("SelectedItem");
			v5G9iP9FsLn("SelectedSectionPreset");
			v5G9iP9FsLn("SelectedMaterialPreset");
		}
	}

	public string StatusText
	{
		get
		{
			return cJm9i1LpgwJ;
		}
		set
		{
			cJm9i1LpgwJ = value;
			v5G9iP9FsLn("StatusText");
		}
	}

	public bool HasError
	{
		get
		{
			return oi59i7695NT;
		}
		set
		{
			oi59i7695NT = value;
			v5G9iP9FsLn("HasError");
		}
	}

	public ICommand RefreshSelectionCommand
	{
		[CompilerGenerated]
		get
		{
			return g0J9igoVa3l;
		}
	}

	public ICommand ImportFromEtabsCommand
	{
		[CompilerGenerated]
		get
		{
			return Pwh9ianoXyv;
		}
	}

	public ICommand CalculateSelectedCommand
	{
		[CompilerGenerated]
		get
		{
			return Kf69iKlRX1Y;
		}
	}

	public ICommand CalculateAllCommand
	{
		[CompilerGenerated]
		get
		{
			return V1e9iEW6J1F;
		}
	}

	public ICommand ExportHtmlCommand
	{
		[CompilerGenerated]
		get
		{
			return ji19i43gnp7;
		}
	}

	public ICommand CopyExplanationCommand
	{
		[CompilerGenerated]
		get
		{
			return ivf9iog3WZt;
		}
	}

	public ICommand AddManualCommand
	{
		[CompilerGenerated]
		get
		{
			return olr9iksrWfk;
		}
	}

	public ICommand LoadEtabsCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return TmS9iANjXKU;
		}
	}

	public ICommand SelectAllCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return EIE9iF9xmxV;
		}
	}

	public ICommand DeselectAllCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return vPS9iYHks2D;
		}
	}

	public ICommand SelectOnlyUlsCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return hfP9idlAn4t;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public SteelPipeColumnDesignViewModel(UIDocument uidocument_0)
	{
		OsQ9iqNYrow = new ObservableCollection<SteelPipeColumnItem>();
		XYl9i8WubP3 = new SteelPipeColumnDesignExternalEventHandler();
		ry79i5X1tXo = ExternalEvent.Create(XYl9i8WubP3);
		g0J9igoVa3l = new RelayCommand((object object_1) =>
		{
			SuR9iMjHkcZ();
		});
		Pwh9ianoXyv = new RelayCommand((object object_1) =>
		{
			LAC9imVO7RQ();
		});
		Kf69iKlRX1Y = new RelayCommand((object object_1) =>
		{
			Hiu9ijkIcIF();
		}, (object object_1) => SelectedItem != null);
		V1e9iEW6J1F = new RelayCommand((object object_1) =>
		{
			tR49iNniA2E();
		}, (object object_1) => Items.Count > 0);
		ji19i43gnp7 = new RelayCommand((object object_1) =>
		{
			VmF9iTHB2h4();
		}, (object object_1) => SelectedItem?.Result != null);
		ivf9iog3WZt = new RelayCommand((object object_1) =>
		{
			gM39i32js5a();
		}, (object object_1) => SelectedItem?.Result != null);
		olr9iksrWfk = new RelayCommand((object object_1) =>
		{
			rCs9ic9Fk9f();
		});
		TmS9iANjXKU = new RelayCommand((object object_1) =>
		{
			VrO9ixPtIAX();
		});
		EIE9iF9xmxV = new RelayCommand((object object_1) =>
		{
			foreach (SteelPipeComboItem availableCombos in AvailableCombosList)
			{
				availableCombos.IsSelected = true;
			}
			v5G9iP9FsLn("SelectedCombosSummary");
		});
		vPS9iYHks2D = new RelayCommand((object object_1) =>
		{
			foreach (SteelPipeComboItem availableCombos2 in AvailableCombosList)
			{
				availableCombos2.IsSelected = false;
			}
			v5G9iP9FsLn("SelectedCombosSummary");
		});
		hfP9idlAn4t = new RelayCommand((object object_1) =>
		{
			foreach (SteelPipeComboItem availableCombos3 in AvailableCombosList)
			{
				availableCombos3.IsSelected = availableCombos3.Name.IndexOf("ULS", StringComparison.OrdinalIgnoreCase) >= 0;
			}
			v5G9iP9FsLn("SelectedCombosSummary");
		});
		string[] array = new string[4] { "ULS_MAX", "ULS_MIN", "ULS_01", "ULS_02" };
		foreach (string text in array)
		{
			SteelPipeComboItem steelPipeComboItem = new SteelPipeComboItem
			{
				Name = text,
				IsSelected = text.StartsWith("ULS")
			};
			steelPipeComboItem.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
			{
				v5G9iP9FsLn("SelectedCombosSummary");
			};
			AvailableCombosList.Add(steelPipeComboItem);
		}
		v5G9iP9FsLn("SelectedCombosSummary");
		O4D9i9ODyNC(uidocument_0);
		if (Items.Count == 0)
		{
			rCs9ic9Fk9f();
		}
		Hiu9ijkIcIF();
		try
		{
			VrO9ixPtIAX();
		}
		catch
		{
		}
	}

	public void o3q9ilLCHe8(string string_1, bool bool_1 = false)
	{
		StatusText = string_1;
		HasError = bool_1;
	}

	private void SuR9iMjHkcZ()
	{
		XYl9i8WubP3.wus9UtGTDxc((UIApplication uiapplication_0) =>
		{
			UIDocument activeUIDocument = uiapplication_0.ActiveUIDocument;
			O4D9i9ODyNC(activeUIDocument);
		});
		ry79i5X1tXo.Raise();
	}

	public void O4D9i9ODyNC(UIDocument uidocument_0)
	{
		if (uidocument_0 == null)
		{
			return;
		}
		try
		{
			List<SteelPipeColumnInput> list = SteelPipeColumnRevitReader.yGx9e9liuif(uidocument_0);
			if (list == null || list.Count <= 0)
			{
				return;
			}
			Items.Clear();
			foreach (SteelPipeColumnInput item2 in list)
			{
				SteelPipeColumnItem item = new SteelPipeColumnItem
				{
					Input = item2,
					Result = SteelPipeColumnCalculator.Calculate(item2)
				};
				Items.Add(item);
			}
			SelectedItem = Items[0];
			o3q9ilLCHe8($"Đã lấy thành công {Items.Count} cột thép ống từ mô hình Revit.");
		}
		catch (Exception ex)
		{
			o3q9ilLCHe8("Lỗi đọc lựa chọn từ Revit: " + ex.Message, bool_1: true);
		}
	}

	private void VrO9ixPtIAX()
	{
		try
		{
			List<string> list = SteelPipeColumnEtabsReader.bCB9izLJ1y1(out var string_);
			if (list == null || list.Count <= 0)
			{
				o3q9ilLCHe8(string.IsNullOrEmpty(string_) ? "Không tìm thấy tổ hợp nào từ ETABS." : string_, bool_1: true);
				return;
			}
			AvailableCombosList.Clear();
			foreach (string item in list)
			{
				SteelPipeComboItem steelPipeComboItem = new SteelPipeComboItem
				{
					Name = item,
					IsSelected = (item.IndexOf("ULS", StringComparison.OrdinalIgnoreCase) >= 0 || item.IndexOf("TH", StringComparison.OrdinalIgnoreCase) >= 0)
				};
				steelPipeComboItem.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
				{
					v5G9iP9FsLn("SelectedCombosSummary");
				};
				AvailableCombosList.Add(steelPipeComboItem);
			}
			v5G9iP9FsLn("SelectedCombosSummary");
			o3q9ilLCHe8(string_);
		}
		catch (Exception ex)
		{
			o3q9ilLCHe8("Lỗi tải tổ hợp ETABS: " + ex.Message, bool_1: true);
		}
	}

	private void LAC9imVO7RQ()
	{
		try
		{
			List<SteelPipeColumnItem> list = SteelPipeColumnEtabsReader.qK29en47QEQ((from c in AvailableCombosList
				where c.IsSelected
				select c.Name).ToList(), out var string_);
			if (list == null || list.Count <= 0)
			{
				o3q9ilLCHe8(string.IsNullOrEmpty(string_) ? "Không đọc được dữ liệu cột từ ETABS." : string_, bool_1: true);
				return;
			}
			Items.Clear();
			foreach (SteelPipeColumnItem item in list)
			{
				Items.Add(item);
			}
			SelectedItem = Items[0];
			o3q9ilLCHe8(string_);
		}
		catch (Exception ex)
		{
			o3q9ilLCHe8("Lỗi đọc dữ liệu từ ETABS: " + ex.Message, bool_1: true);
		}
	}

	public void Hiu9ijkIcIF()
	{
		if (SelectedItem?.Input == null)
		{
			return;
		}
		try
		{
			SelectedItem.Result = SteelPipeColumnCalculator.Calculate(SelectedItem.Input);
			SelectedItem.NhB9Cz0jVnn();
			o3q9ilLCHe8($"Đã kiểm toán cột {SelectedItem.ColumnName}: {(SelectedItem.Result.IsPassed ? "ĐẠT" : "KHÔNG ĐẠT")} (Max Ratio: {SelectedItem.Result.MaxRatioPercent})");
		}
		catch (Exception ex)
		{
			o3q9ilLCHe8("Lỗi kiểm toán: " + ex.Message, bool_1: true);
		}
	}

	public void tR49iNniA2E()
	{
		if (Items.Count == 0)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		foreach (SteelPipeColumnItem item in Items)
		{
			if (item.Input == null)
			{
				continue;
			}
			try
			{
				item.Result = SteelPipeColumnCalculator.Calculate(item.Input);
				item.NhB9Cz0jVnn();
				if (!item.Result.IsPassed)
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
		o3q9ilLCHe8($"Đã kiểm toán {Items.Count} cột thép ống tròn: {num} ĐẠT, {num2} KHÔNG ĐẠT.");
	}

	public void rCs9ic9Fk9f()
	{
		PipeSectionPreset pipeSectionPreset2 = SteelPipePresetCatalog.SectionPresets[0];
		SteelPipeColumnInput input = new SteelPipeColumnInput
		{
			ColumnName = $"Cột P{Items.Count + 1}",
			Story = "Base to Level 1",
			ComboName = "ULS_MAX",
			StationM = 5.48,
			ColumnHeightM = 6.0,
			MuX = 1.0,
			MuY = 2.0,
			EffectiveLengthX_M = 6.0,
			EffectiveLengthY_M = 12.0,
			SectionPresetName = pipeSectionPreset2.Name,
			OuterDiameterMm = pipeSectionPreset2.OuterDiameterMm,
			WallThicknessMm = pipeSectionPreset2.WallThicknessMm,
			AxialForceKn = -88.97,
			ShearForceXKn = 10.03,
			ShearForceYKn = 4.11,
			MajorMomentKnm = -22.5,
			MinorMomentKnm = -54.99,
			TorsionKnm = 0.23,
			MaterialPresetName = "SS400",
			FyMpa = 245.0,
			ElasticModulusMpa = 206000.0,
			ShearModulusMpa = 79000.0,
			GammaM = 1.05,
			GammaC = 0.95
		};
		SteelPipeColumnItem steelPipeColumnItem2 = new SteelPipeColumnItem
		{
			Input = input,
			Result = SteelPipeColumnCalculator.Calculate(input)
		};
		Items.Add(steelPipeColumnItem2);
		SelectedItem = steelPipeColumnItem2;
		Hiu9ijkIcIF();
		o3q9ilLCHe8("Đã thêm một cột thép ống tròn mới.");
	}

	private void VmF9iTHB2h4()
	{
		if (SelectedItem?.Result != null)
		{
			try
			{
				SteelPipeColumnReportExporter.ViB9eiWn0YG(SelectedItem);
				o3q9ilLCHe8("Đã xuất và mở thuyết minh HTML thành công!");
			}
			catch (Exception ex)
			{
				o3q9ilLCHe8("Lỗi khi xuất báo cáo: " + ex.Message, bool_1: true);
			}
		}
	}

	private void gM39i32js5a()
	{
		if (string.IsNullOrWhiteSpace(SelectedItem?.Result?.FullExplanationText))
		{
			return;
		}
		try
		{
			Clipboard.SetText(SelectedItem.Result.FullExplanationText);
			o3q9ilLCHe8("Đã sao chép toàn bộ thuyết minh cột thép ống tròn vào Clipboard!");
		}
		catch (Exception ex)
		{
			o3q9ilLCHe8("Không thể sao chép: " + ex.Message, bool_1: true);
		}
	}

	private void E009iZ4r8wV(object sender, PropertyChangedEventArgs e)
	{
		Hiu9ijkIcIF();
	}

	private void v5G9iP9FsLn([CallerMemberName] string propName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	[CompilerGenerated]
	private void f4l9iRlHxGa(object object_1)
	{
		SuR9iMjHkcZ();
	}

	[CompilerGenerated]
	private void kCy9iJJykp9(object object_1)
	{
		LAC9imVO7RQ();
	}

	[CompilerGenerated]
	private void sYu9iDZZyuG(object object_1)
	{
		Hiu9ijkIcIF();
	}

	[CompilerGenerated]
	private bool hit9ibqf5eD(object object_1)
	{
		return SelectedItem != null;
	}

	[CompilerGenerated]
	private void us59ivNce3g(object object_1)
	{
		tR49iNniA2E();
	}

	[CompilerGenerated]
	private bool QY19iBHfUPs(object object_1)
	{
		return Items.Count > 0;
	}

	[CompilerGenerated]
	private void lf99iGx2Xhj(object object_1)
	{
		VmF9iTHB2h4();
	}

	[CompilerGenerated]
	private bool PcG9ihx8rdV(object object_1)
	{
		return SelectedItem?.Result != null;
	}

	[CompilerGenerated]
	private void AuN9iwvwjhc(object object_1)
	{
		gM39i32js5a();
	}

	[CompilerGenerated]
	private bool Af99iQ5qxpC(object object_1)
	{
		return SelectedItem?.Result != null;
	}

	[CompilerGenerated]
	private void kHt9i6w8GAC(object object_1)
	{
		rCs9ic9Fk9f();
	}

	[CompilerGenerated]
	private void ttT9irjQweT(object object_1)
	{
		VrO9ixPtIAX();
	}

	[CompilerGenerated]
	private void K8w9iXTZvmy(object object_1)
	{
		foreach (SteelPipeComboItem availableCombos in AvailableCombosList)
		{
			availableCombos.IsSelected = true;
		}
		v5G9iP9FsLn("SelectedCombosSummary");
	}

	[CompilerGenerated]
	private void kaw9i0qv58w(object object_1)
	{
		foreach (SteelPipeComboItem availableCombos in AvailableCombosList)
		{
			availableCombos.IsSelected = false;
		}
		v5G9iP9FsLn("SelectedCombosSummary");
	}

	[CompilerGenerated]
	private void iWu9i2xCVVV(object object_1)
	{
		foreach (SteelPipeComboItem availableCombos in AvailableCombosList)
		{
			availableCombos.IsSelected = availableCombos.Name.IndexOf("ULS", StringComparison.OrdinalIgnoreCase) >= 0;
		}
		v5G9iP9FsLn("SelectedCombosSummary");
	}

	[CompilerGenerated]
	private void RXt9ifpCdDy(object? sender, PropertyChangedEventArgs e)
	{
		v5G9iP9FsLn("SelectedCombosSummary");
	}

	[CompilerGenerated]
	private bool qxs9iI178VO(SteelPipeMaterialPreset d4YCrl9LCPCEX4eD7C37_0)
	{
		return d4YCrl9LCPCEX4eD7C37_0.Name == SelectedItem.Input.MaterialPresetName;
	}

	[CompilerGenerated]
	private bool s6v9iynEmVe(PipeSectionPreset pipeSectionPreset_0)
	{
		return pipeSectionPreset_0.Name == SelectedItem.Input.SectionPresetName;
	}

	[CompilerGenerated]
	private void BjR9iSa5mYO(UIApplication uiapplication_0)
	{
		UIDocument activeUIDocument = uiapplication_0.ActiveUIDocument;
		O4D9i9ODyNC(activeUIDocument);
	}

	[CompilerGenerated]
	private void Olx9iW5YhcB(object? sender, PropertyChangedEventArgs e)
	{
		v5G9iP9FsLn("SelectedCombosSummary");
	}

	internal static bool PqU8UMQA0IoObrhh7yQu()
	{
		return wew0SNQAX02LYjAkOVXX == null;
	}
}
