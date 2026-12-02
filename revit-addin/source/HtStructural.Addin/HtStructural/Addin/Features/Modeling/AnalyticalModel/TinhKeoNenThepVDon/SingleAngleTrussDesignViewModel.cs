using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Input;
using Autodesk.Revit.UI;
using Microsoft.Win32;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepVDon;

public class SingleAngleTrussDesignViewModel : INotifyPropertyChanged
{
	private readonly UIDocument FByMAhXsLca;

	private SingleAngleTrussItem EbhMAwXVC8s;

	private string HpjMAQ4kBZq = "Sẵn sàng";

	private SingleAngleSectionPreset p7cMA6oHTBF;

	private SingleAngleMaterialPreset yUOMAr0nOVS;

	[CompilerGenerated]
	private ObservableCollection<SingleAngleTrussItem> RKfMAXoVAQO;

	[CompilerGenerated]
	private ObservableCollection<SingleAngleComboItem> Mw6MA0vctjF;

	[CompilerGenerated]
	private List<SingleAngleSectionPreset> RXnMA2JAmHq;

	[CompilerGenerated]
	private List<SingleAngleMaterialPreset> vUwMAf7InGm;

	[CompilerGenerated]
	private readonly ICommand kb1MAIvtK1R;

	[CompilerGenerated]
	private readonly ICommand KKUMAyyARQY;

	[CompilerGenerated]
	private readonly ICommand eE8MASdxuWS;

	[CompilerGenerated]
	private readonly ICommand znvMAWdm1rR;

	[CompilerGenerated]
	private readonly ICommand rE5MA8Usyhv;

	[CompilerGenerated]
	private readonly ICommand jrhMA5XxUuN;

	[CompilerGenerated]
	private readonly ICommand vwrMAusHxgT;

	[CompilerGenerated]
	private readonly ICommand IinMA1NRC99;

	[CompilerGenerated]
	private readonly ICommand TQfMA7Hn48k;

	[CompilerGenerated]
	private readonly ICommand Vo0MAOZ65yo;

	[CompilerGenerated]
	private readonly ICommand YeQMAqmfVRm;

	[CompilerGenerated]
	private readonly ICommand n8hMAgLf9iQ;

	[CompilerGenerated]
	private readonly ICommand Y45MAaNA5Xs;

	[CompilerGenerated]
	private readonly ICommand jNlMAKsDuqK;

	[CompilerGenerated]
	private readonly ICommand gyGMAElxGNZ;

	[CompilerGenerated]
	private readonly ICommand BWBMA4xqcAb;

	[CompilerGenerated]
	private readonly ICommand Kt8MAol9skv;

	private static object AVSCDDQEoS4LV22amgSA;

	public ObservableCollection<SingleAngleTrussItem> Items
	{
		[CompilerGenerated]
		get
		{
			return RKfMAXoVAQO;
		}
		[CompilerGenerated]
		set
		{
			RKfMAXoVAQO = value;
		}
	}

	public ObservableCollection<SingleAngleComboItem> AvailableCombosList
	{
		[CompilerGenerated]
		get
		{
			return Mw6MA0vctjF;
		}
		[CompilerGenerated]
		set
		{
			Mw6MA0vctjF = value;
		}
	}

	public List<SingleAngleSectionPreset> SectionPresets
	{
		[CompilerGenerated]
		get
		{
			return RXnMA2JAmHq;
		}
		[CompilerGenerated]
		set
		{
			RXnMA2JAmHq = value;
		}
	}

	public List<SingleAngleMaterialPreset> MaterialPresets
	{
		[CompilerGenerated]
		get
		{
			return vUwMAf7InGm;
		}
		[CompilerGenerated]
		set
		{
			vUwMAf7InGm = value;
		}
	}

	public SingleAngleTrussItem SelectedItem
	{
		get
		{
			return EbhMAwXVC8s;
		}
		set
		{
			if (EbhMAwXVC8s != null && EbhMAwXVC8s.Input != null)
			{
				EbhMAwXVC8s.Input.PropertyChanged -= SDlMkAT0usr;
			}
			EbhMAwXVC8s = value;
			if (EbhMAwXVC8s != null && EbhMAwXVC8s.Input != null)
			{
				EbhMAwXVC8s.Input.PropertyChanged += SDlMkAT0usr;
			}
			EQ5MAM38873("SelectedItem");
			EQ5MAM38873("SelectedHtmlReport");
		}
	}

	public string SelectedHtmlReport
	{
		get
		{
			if (SelectedItem == null)
			{
				return string.Empty;
			}
			return SingleAngleTrussReportExporter.omeMFUafKFD(SelectedItem);
		}
	}

	public string StatusText
	{
		get
		{
			return HpjMAQ4kBZq;
		}
		set
		{
			HpjMAQ4kBZq = value;
			EQ5MAM38873("StatusText");
		}
	}

	public SingleAngleSectionPreset SelectedSectionPreset
	{
		get
		{
			return p7cMA6oHTBF;
		}
		set
		{
			p7cMA6oHTBF = value;
			EQ5MAM38873("SelectedSectionPreset");
			if (value != null && SelectedItem?.Input != null)
			{
				SelectedItem.Input.SectionName = value.Name;
				SelectedItem.Input.LegBMm = value.LegBMm;
				SelectedItem.Input.ThicknessTMm = value.ThicknessTMm;
				houMkFfPtBV();
			}
		}
	}

	public SingleAngleMaterialPreset SelectedMaterialPreset
	{
		get
		{
			return yUOMAr0nOVS;
		}
		set
		{
			yUOMAr0nOVS = value;
			EQ5MAM38873("SelectedMaterialPreset");
			if (value != null && SelectedItem?.Input != null)
			{
				SelectedItem.Input.FyMpa = value.FyMpa;
				SelectedItem.Input.FuMpa = value.FuMpa;
				SelectedItem.Input.ElasticModulusMpa = value.ElasticModulusMpa;
				SelectedItem.Input.GammaM = value.GammaM;
				SelectedItem.Input.GammaC = value.GammaC;
				houMkFfPtBV();
			}
		}
	}

	public string SelectedCombosSummary
	{
		get
		{
			List<string> list = (from c in AvailableCombosList
				where c.IsSelected
				select c.Name).ToList();
			if (list.Count == 0)
			{
				return "Chưa chọn tổ hợp (sẽ lấy tất cả)";
			}
			return $"Đã chọn {list.Count}/{AvailableCombosList.Count} tổ hợp";
		}
	}

	public ICommand ImportFromEtabsCommand
	{
		[CompilerGenerated]
		get
		{
			return kb1MAIvtK1R;
		}
	}

	public ICommand LoadEtabsCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return KKUMAyyARQY;
		}
	}

	public ICommand SelectAllCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return eE8MASdxuWS;
		}
	}

	public ICommand DeselectAllCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return znvMAWdm1rR;
		}
	}

	public ICommand SelectOnlyUlsCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return rE5MA8Usyhv;
		}
	}

	public ICommand PickRevitCommand
	{
		[CompilerGenerated]
		get
		{
			return jrhMA5XxUuN;
		}
	}

	public ICommand AddManualCommand
	{
		[CompilerGenerated]
		get
		{
			return vwrMAusHxgT;
		}
	}

	public ICommand DeleteMemberCommand
	{
		[CompilerGenerated]
		get
		{
			return IinMA1NRC99;
		}
	}

	public ICommand ClearAllCommand
	{
		[CompilerGenerated]
		get
		{
			return TQfMA7Hn48k;
		}
	}

	public ICommand CalculateSelectedCommand
	{
		[CompilerGenerated]
		get
		{
			return Vo0MAOZ65yo;
		}
	}

	public ICommand CalculateAllCommand
	{
		[CompilerGenerated]
		get
		{
			return YeQMAqmfVRm;
		}
	}

	public ICommand ExportHtmlCommand
	{
		[CompilerGenerated]
		get
		{
			return n8hMAgLf9iQ;
		}
	}

	public ICommand ExportBatchHtmlCommand
	{
		[CompilerGenerated]
		get
		{
			return Y45MAaNA5Xs;
		}
	}

	public ICommand ExportExcelCommand
	{
		[CompilerGenerated]
		get
		{
			return jNlMAKsDuqK;
		}
	}

	public ICommand CopyExplanationCommand
	{
		[CompilerGenerated]
		get
		{
			return gyGMAElxGNZ;
		}
	}

	public ICommand ApplyMaterialToAllCommand
	{
		[CompilerGenerated]
		get
		{
			return BWBMA4xqcAb;
		}
	}

	public ICommand ApplyFactorsToAllCommand
	{
		[CompilerGenerated]
		get
		{
			return Kt8MAol9skv;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public SingleAngleTrussDesignViewModel(UIDocument uidocument_1)
	{
		FByMAhXsLca = uidocument_1;
		Items = new ObservableCollection<SingleAngleTrussItem>();
		AvailableCombosList = new ObservableCollection<SingleAngleComboItem>();
		UbkMkoEm4lb();
		kb1MAIvtK1R = new SingleAngleRelayCommand((object object_1) =>
		{
			p4yMAH9U8Bm();
		});
		KKUMAyyARQY = new SingleAngleRelayCommand((object object_1) =>
		{
			Fb7MAVuAQLl();
		});
		eE8MASdxuWS = new SingleAngleRelayCommand((object object_1) =>
		{
			rLKMAng9ZcQ(bool_0: true);
		});
		znvMAWdm1rR = new SingleAngleRelayCommand((object object_1) =>
		{
			rLKMAng9ZcQ(bool_0: false);
		});
		rE5MA8Usyhv = new SingleAngleRelayCommand((object object_1) =>
		{
			RfWMAsBsnmP();
		});
		jrhMA5XxUuN = new SingleAngleRelayCommand((object object_1) =>
		{
			ubTMkzdgKrj();
		});
		vwrMAusHxgT = new SingleAngleRelayCommand((object object_1) =>
		{
			SLcMkdKdijU();
		});
		IinMA1NRC99 = new SingleAngleRelayCommand((object object_1) =>
		{
			UPMMkpXGMLT();
		});
		TQfMA7Hn48k = new SingleAngleRelayCommand((object object_1) =>
		{
			NyBMktp5aX0();
		});
		Vo0MAOZ65yo = new SingleAngleRelayCommand((object object_1) =>
		{
			houMkFfPtBV();
		});
		YeQMAqmfVRm = new SingleAngleRelayCommand((object object_1) =>
		{
			nlcMkYJfXrf();
		});
		n8hMAgLf9iQ = new SingleAngleRelayCommand((object object_1) =>
		{
			ukLMACTgHkI();
		});
		Y45MAaNA5Xs = new SingleAngleRelayCommand((object object_1) =>
		{
			WF3MAiZmohY();
		});
		jNlMAKsDuqK = new SingleAngleRelayCommand((object object_1) =>
		{
			EPpMAelvxR0();
		});
		gyGMAElxGNZ = new SingleAngleRelayCommand((object object_1) =>
		{
			D0WMAlVTv8H();
		});
		BWBMA4xqcAb = new SingleAngleRelayCommand((object object_1) =>
		{
			OacMAUR7fk0();
		});
		Kt8MAol9skv = new SingleAngleRelayCommand((object object_1) =>
		{
			aEqMALKrUVG();
		});
		yK9Mkk8FZZ9();
	}

	private void UbkMkoEm4lb()
	{
		SectionPresets = new List<SingleAngleSectionPreset>
		{
			new SingleAngleSectionPreset
			{
				Name = "L 50x5",
				LegBMm = 50.0,
				ThicknessTMm = 5.0
			},
			new SingleAngleSectionPreset
			{
				Name = "L 60x6",
				LegBMm = 60.0,
				ThicknessTMm = 6.0
			},
			new SingleAngleSectionPreset
			{
				Name = "L 65x6",
				LegBMm = 65.0,
				ThicknessTMm = 6.0
			},
			new SingleAngleSectionPreset
			{
				Name = "L 75x6",
				LegBMm = 75.0,
				ThicknessTMm = 6.0
			},
			new SingleAngleSectionPreset
			{
				Name = "L 75x8",
				LegBMm = 75.0,
				ThicknessTMm = 8.0
			},
			new SingleAngleSectionPreset
			{
				Name = "L 80x8",
				LegBMm = 80.0,
				ThicknessTMm = 8.0
			},
			new SingleAngleSectionPreset
			{
				Name = "L 90x8",
				LegBMm = 90.0,
				ThicknessTMm = 8.0
			},
			new SingleAngleSectionPreset
			{
				Name = "L 100x8",
				LegBMm = 100.0,
				ThicknessTMm = 8.0
			},
			new SingleAngleSectionPreset
			{
				Name = "L 100x10",
				LegBMm = 100.0,
				ThicknessTMm = 10.0
			},
			new SingleAngleSectionPreset
			{
				Name = "L 120x10",
				LegBMm = 120.0,
				ThicknessTMm = 10.0
			},
			new SingleAngleSectionPreset
			{
				Name = "L 125x10",
				LegBMm = 125.0,
				ThicknessTMm = 10.0
			},
			new SingleAngleSectionPreset
			{
				Name = "L 150x12",
				LegBMm = 150.0,
				ThicknessTMm = 12.0
			}
		};
		MaterialPresets = new List<SingleAngleMaterialPreset>
		{
			new SingleAngleMaterialPreset
			{
				Name = "CCT38",
				DisplayText = "CCT38 (fy=240, fu=380)",
				FyMpa = 240.0,
				FuMpa = 380.0,
				GammaM = 1.05,
				GammaC = 0.75,
				ElasticModulusMpa = 206000.0
			},
			new SingleAngleMaterialPreset
			{
				Name = "SS400",
				DisplayText = "SS400 (fy=245, fu=400)",
				FyMpa = 245.0,
				FuMpa = 400.0,
				GammaM = 1.05,
				GammaC = 0.75,
				ElasticModulusMpa = 206000.0
			},
			new SingleAngleMaterialPreset
			{
				Name = "Q235",
				DisplayText = "Q235 (fy=235, fu=370)",
				FyMpa = 235.0,
				FuMpa = 370.0,
				GammaM = 1.05,
				GammaC = 0.75,
				ElasticModulusMpa = 206000.0
			},
			new SingleAngleMaterialPreset
			{
				Name = "Q345",
				DisplayText = "Q345 (fy=345, fu=470)",
				FyMpa = 345.0,
				FuMpa = 470.0,
				GammaM = 1.05,
				GammaC = 0.75,
				ElasticModulusMpa = 206000.0
			},
			new SingleAngleMaterialPreset
			{
				Name = "S275",
				DisplayText = "S275 (fy=275, fu=410)",
				FyMpa = 275.0,
				FuMpa = 410.0,
				GammaM = 1.05,
				GammaC = 0.75,
				ElasticModulusMpa = 206000.0
			},
			new SingleAngleMaterialPreset
			{
				Name = "S355",
				DisplayText = "S355 (fy=355, fu=490)",
				FyMpa = 355.0,
				FuMpa = 490.0,
				GammaM = 1.05,
				GammaC = 0.75,
				ElasticModulusMpa = 206000.0
			}
		};
		yUOMAr0nOVS = MaterialPresets[0];
		p7cMA6oHTBF = SectionPresets[7];
	}

	private void yK9Mkk8FZZ9()
	{
		SingleAngleTrussItem singleAngleTrussItem = new SingleAngleTrussItem();
		singleAngleTrussItem.Input.MemberLabel = "101";
		singleAngleTrussItem.Input.SectionName = "L 100x100x8";
		singleAngleTrussItem.Input.StationM = 0.0;
		singleAngleTrussItem.Input.LengthM = 3.0;
		singleAngleTrussItem.Input.LegBMm = 100.0;
		singleAngleTrussItem.Input.ThicknessTMm = 8.0;
		singleAngleTrussItem.Input.ComboName = "ULS_COMP";
		singleAngleTrussItem.Input.AxialForceNKn = -45.0;
		singleAngleTrussItem.Input.Mu = 1.0;
		singleAngleTrussItem.Input.FyMpa = 240.0;
		singleAngleTrussItem.Input.FuMpa = 380.0;
		singleAngleTrussItem.Input.GammaM = 1.05;
		singleAngleTrussItem.Input.GammaC = 0.75;
		singleAngleTrussItem.Input.LamLimitComp = 150.0;
		singleAngleTrussItem.Input.LamLimitTens = 400.0;
		Items.Add(singleAngleTrussItem);
		SingleAngleTrussItem singleAngleTrussItem2 = new SingleAngleTrussItem();
		singleAngleTrussItem2.Input.MemberLabel = "102";
		singleAngleTrussItem2.Input.SectionName = "L 75x6";
		singleAngleTrussItem2.Input.StationM = 0.0;
		singleAngleTrussItem2.Input.LengthM = 2.2;
		singleAngleTrussItem2.Input.LegBMm = 75.0;
		singleAngleTrussItem2.Input.ThicknessTMm = 6.0;
		singleAngleTrussItem2.Input.ComboName = "ULS_TENS";
		singleAngleTrussItem2.Input.AxialForceNKn = 60.0;
		singleAngleTrussItem2.Input.Mu = 1.0;
		singleAngleTrussItem2.Input.FyMpa = 240.0;
		singleAngleTrussItem2.Input.FuMpa = 380.0;
		singleAngleTrussItem2.Input.GammaM = 1.05;
		singleAngleTrussItem2.Input.GammaC = 0.85;
		singleAngleTrussItem2.Input.LamLimitComp = 150.0;
		singleAngleTrussItem2.Input.LamLimitTens = 400.0;
		Items.Add(singleAngleTrussItem2);
		nlcMkYJfXrf();
		SelectedItem = Items[0];
	}

	private void SDlMkAT0usr(object sender, PropertyChangedEventArgs e)
	{
		if (SelectedItem != null)
		{
			houMkFfPtBV();
		}
	}

	public void houMkFfPtBV()
	{
		if (SelectedItem?.Input != null)
		{
			SelectedItem.Result = SingleAngleTrussCalculator.Calculate(SelectedItem.Input);
			EQ5MAM38873("SelectedHtmlReport");
			StatusText = $"Đã kiểm toán thanh #{SelectedItem.Input.MemberLabel}: {SelectedItem.Result.OverallText} (Max Ratio = {SelectedItem.Result.MaxRatio:F2})";
		}
	}

	public void nlcMkYJfXrf()
	{
		if (Items == null || Items.Count == 0)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		foreach (SingleAngleTrussItem item in Items)
		{
			item.Result = SingleAngleTrussCalculator.Calculate(item.Input);
			if (item.Result.OverallState == SingleAngleTrussCheckState.Pass)
			{
				num++;
			}
			else
			{
				num2++;
			}
		}
		EQ5MAM38873("SelectedHtmlReport");
		StatusText = $"Đã tính toán toàn bộ {Items.Count} thanh: {num} ĐẠT, {num2} KHÔNG ĐẠT";
	}

	private void SLcMkdKdijU()
	{
		SingleAngleTrussItem singleAngleTrussItem = new SingleAngleTrussItem();
		int num = Items.Count + 1;
		singleAngleTrussItem.Input.MemberLabel = num.ToString();
		SingleAngleTrussInput input = singleAngleTrussItem.Input;
		SingleAngleSectionPreset selectedSectionPreset = SelectedSectionPreset;
		object obj;
		if (selectedSectionPreset == null)
		{
			obj = null;
		}
		else
		{
			obj = selectedSectionPreset.Name;
			if (obj != null)
			{
				goto IL_0041;
			}
		}
		obj = "L 100x8";
		goto IL_0041;
		IL_0041:
		input.SectionName = (string)obj;
		singleAngleTrussItem.Input.LegBMm = SelectedSectionPreset?.LegBMm ?? 100.0;
		singleAngleTrussItem.Input.ThicknessTMm = SelectedSectionPreset?.ThicknessTMm ?? 8.0;
		singleAngleTrussItem.Input.LengthM = 2.5;
		singleAngleTrussItem.Input.ComboName = "ULS01";
		singleAngleTrussItem.Input.AxialForceNKn = -30.0;
		singleAngleTrussItem.Input.Mu = 1.0;
		singleAngleTrussItem.Input.FyMpa = SelectedMaterialPreset?.FyMpa ?? 240.0;
		singleAngleTrussItem.Input.FuMpa = SelectedMaterialPreset?.FuMpa ?? 380.0;
		singleAngleTrussItem.Input.GammaM = SelectedMaterialPreset?.GammaM ?? 1.05;
		singleAngleTrussItem.Input.GammaC = SelectedMaterialPreset?.GammaC ?? 0.75;
		singleAngleTrussItem.Input.LamLimitComp = 150.0;
		singleAngleTrussItem.Input.LamLimitTens = 400.0;
		singleAngleTrussItem.Result = SingleAngleTrussCalculator.Calculate(singleAngleTrussItem.Input);
		Items.Add(singleAngleTrussItem);
		SelectedItem = singleAngleTrussItem;
		StatusText = "Đã thêm thanh mới #" + singleAngleTrussItem.Input.MemberLabel;
	}

	private void UPMMkpXGMLT()
	{
		if (SelectedItem != null)
		{
			SingleAngleTrussItem selectedItem = SelectedItem;
			int val = Items.IndexOf(selectedItem);
			Items.Remove(selectedItem);
			if (Items.Count <= 0)
			{
				SelectedItem = null;
			}
			else
			{
				SelectedItem = Items[Math.Min(val, Items.Count - 1)];
			}
			StatusText = "Đã xóa thanh khỏi danh sách";
		}
	}

	private void NyBMktp5aX0()
	{
		if (MessageBox.Show("Bạn có chắc chắn muốn xóa toàn bộ danh sách cấu kiện?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			Items.Clear();
			SelectedItem = null;
			StatusText = "Đã làm trống danh sách thanh";
		}
	}

	private void ubTMkzdgKrj()
	{
		try
		{
			List<SingleAngleTrussItem> list = SingleAngleTrussRevitReader.rN0MFeI9L76(FByMAhXsLca);
			if (list == null || list.Count == 0)
			{
				MessageBox.Show("Vui lòng chọn các thanh giàn thép V đơn (Framing/Column) trong Revit trước khi nhấn nút.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				return;
			}
			foreach (SingleAngleTrussItem item in list)
			{
				if (SelectedMaterialPreset != null)
				{
					item.Input.FyMpa = SelectedMaterialPreset.FyMpa;
					item.Input.FuMpa = SelectedMaterialPreset.FuMpa;
					item.Input.GammaM = SelectedMaterialPreset.GammaM;
					item.Input.GammaC = SelectedMaterialPreset.GammaC;
				}
				item.Result = SingleAngleTrussCalculator.Calculate(item.Input);
				Items.Add(item);
			}
			if (Items.Count > 0)
			{
				SelectedItem = Items[Items.Count - 1];
			}
			StatusText = $"Đã nạp {list.Count} thanh từ Revit thành công!";
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi khi đọc phần tử Revit: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void Fb7MAVuAQLl()
	{
		try
		{
			List<string> list = SingleAngleTrussEtabsReader.pWuMAtbQ6f4(out var string_);
			AvailableCombosList.Clear();
			foreach (string item in list)
			{
				AvailableCombosList.Add(new SingleAngleComboItem
				{
					Name = item,
					IsSelected = true
				});
			}
			EQ5MAM38873("SelectedCombosSummary");
			StatusText = string_;
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi kết nối ETABS: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void rLKMAng9ZcQ(bool bool_0)
	{
		foreach (SingleAngleComboItem availableCombos in AvailableCombosList)
		{
			availableCombos.IsSelected = bool_0;
		}
		EQ5MAM38873("SelectedCombosSummary");
	}

	private void RfWMAsBsnmP()
	{
		foreach (SingleAngleComboItem availableCombos in AvailableCombosList)
		{
			string text = availableCombos.Name.ToUpperInvariant();
			availableCombos.IsSelected = text.Contains("ULS") || text.Contains("BAO") || text.Contains("ENV") || text.Contains("TH");
		}
		EQ5MAM38873("SelectedCombosSummary");
	}

	private void p4yMAH9U8Bm()
	{
		try
		{
			List<SingleAngleTrussItem> list = SingleAngleTrussEtabsReader.toyMAzOxDgg((from c in AvailableCombosList
				where c.IsSelected
				select c.Name).ToList(), out var string_);
			if (list == null || list.Count == 0)
			{
				MessageBox.Show(string_, "Thông báo ETABS", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				return;
			}
			foreach (SingleAngleTrussItem item in list)
			{
				if (SelectedMaterialPreset != null)
				{
					item.Input.FyMpa = SelectedMaterialPreset.FyMpa;
					item.Input.FuMpa = SelectedMaterialPreset.FuMpa;
					item.Input.GammaM = SelectedMaterialPreset.GammaM;
					item.Input.GammaC = SelectedMaterialPreset.GammaC;
				}
				item.Result = SingleAngleTrussCalculator.Calculate(item.Input);
				Items.Add(item);
			}
			if (Items.Count > 0)
			{
				SelectedItem = Items[Items.Count - 1];
			}
			StatusText = string_;
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi lấy nội lực ETABS: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void OacMAUR7fk0()
	{
		if (SelectedMaterialPreset == null || Items.Count == 0)
		{
			return;
		}
		foreach (SingleAngleTrussItem item in Items)
		{
			item.Input.FyMpa = SelectedMaterialPreset.FyMpa;
			item.Input.FuMpa = SelectedMaterialPreset.FuMpa;
			item.Input.ElasticModulusMpa = SelectedMaterialPreset.ElasticModulusMpa;
			item.Input.GammaM = SelectedMaterialPreset.GammaM;
			item.Input.GammaC = SelectedMaterialPreset.GammaC;
		}
		nlcMkYJfXrf();
		StatusText = $"Đã gán mác thép {SelectedMaterialPreset.Name} cho toàn bộ {Items.Count} thanh.";
	}

	private void aEqMALKrUVG()
	{
		if (SelectedItem?.Input == null || Items.Count == 0)
		{
			return;
		}
		double mu = SelectedItem.Input.Mu;
		double lamLimitComp = SelectedItem.Input.LamLimitComp;
		double lamLimitTens = SelectedItem.Input.LamLimitTens;
		foreach (SingleAngleTrussItem item in Items)
		{
			item.Input.Mu = mu;
			item.Input.LamLimitComp = lamLimitComp;
			item.Input.LamLimitTens = lamLimitTens;
		}
		nlcMkYJfXrf();
		StatusText = $"Đã đồng bộ hệ số tính toán (μ={mu}, [λu]={lamLimitComp}/{lamLimitTens}) cho toàn bộ {Items.Count} thanh.";
	}

	private void ukLMACTgHkI()
	{
		if (SelectedItem?.Result == null)
		{
			StatusText = "Vui lòng chọn hoặc tính toán cấu kiện trước khi xuất thuyết minh.";
			return;
		}
		try
		{
			SingleAngleTrussReportExporter.rVNMFHwrJLl(SelectedItem);
			StatusText = "Đã xuất thuyết minh thanh '" + SelectedItem.Name + "'.";
		}
		catch (Exception ex)
		{
			StatusText = "Lỗi khi xuất HTML: " + ex.Message;
		}
	}

	private void WF3MAiZmohY()
	{
		if (Items.Count != 0)
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog
			{
				Title = "Lưu báo cáo thuyết minh HTML hàng loạt",
				Filter = "HTML Files (*.html)|*.html",
				FileName = $"ThuyetMinh_KeoNen_ThepVDon_HangLoat_{DateTime.Now:yyyyMMdd_HHmmss}.html"
			};
			if (saveFileDialog.ShowDialog() == true)
			{
				try
				{
					SingleAngleTrussReportExporter.clPMFLxspJt(saveFileDialog.FileName, Items.ToList());
					StatusText = "Đã xuất báo cáo HTML: " + Path.GetFileName(saveFileDialog.FileName);
					Process.Start(new ProcessStartInfo(saveFileDialog.FileName)
					{
						UseShellExecute = true
					});
				}
				catch (Exception ex)
				{
					StatusText = "Lỗi khi xuất HTML: " + ex.Message;
				}
			}
		}
		else
		{
			StatusText = "Danh sách cấu kiện đang trống.";
		}
	}

	private void EPpMAelvxR0()
	{
		if (Items.Count == 0)
		{
			return;
		}
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Filter = "Excel CSV (*.csv)|*.csv",
			FileName = "BangTinh_KeoNen_ThepVDon.csv"
		};
		if (saveFileDialog.ShowDialog() != true)
		{
			return;
		}
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("Tên;Phần tử;Vị trí (m);L (m);b (mm);t (mm);A (cm²);Combo;N (kN);μ;L0 (m);ix (cm);imin (cm);λmax;λu;φ;FS;Kết luận");
			foreach (SingleAngleTrussItem item in Items)
			{
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(17, 18, stringBuilder2);
				handler.AppendFormatted(item.Name);
				handler.AppendLiteral(";");
				handler.AppendFormatted(item.ElementLabel);
				handler.AppendLiteral(";");
				handler.AppendFormatted(item.StationM, "F2");
				handler.AppendLiteral(";");
				handler.AppendFormatted(item.LengthM, "F2");
				handler.AppendLiteral(";");
				handler.AppendFormatted(item.LegBMm, "F0");
				handler.AppendLiteral(";");
				handler.AppendFormatted(item.ThicknessTMm, "F1");
				handler.AppendLiteral(";");
				handler.AppendFormatted(item.AreaCm2, "F2");
				handler.AppendLiteral(";");
				handler.AppendFormatted(item.ComboName);
				handler.AppendLiteral(";");
				handler.AppendFormatted(item.AxialForceNKn, "F2");
				handler.AppendLiteral(";");
				handler.AppendFormatted(item.Mu, "F2");
				handler.AppendLiteral(";");
				handler.AppendFormatted(item.Length0M, "F2");
				handler.AppendLiteral(";");
				handler.AppendFormatted(item.RadiusIxCm, "F2");
				handler.AppendLiteral(";");
				handler.AppendFormatted(item.RadiusIMinCm, "F2");
				handler.AppendLiteral(";");
				handler.AppendFormatted(item.LamMax, "F1");
				handler.AppendLiteral(";");
				handler.AppendFormatted(item.LamLimit, "F0");
				handler.AppendLiteral(";");
				handler.AppendFormatted(item.Phi, "F3");
				handler.AppendLiteral(";");
				handler.AppendFormatted(item.FsRatio, "F2");
				handler.AppendLiteral(";");
				handler.AppendFormatted(item.CheckStatusText);
				stringBuilder2.AppendLine(ref handler);
			}
			File.WriteAllText(saveFileDialog.FileName, stringBuilder.ToString(), Encoding.UTF8);
			StatusText = "Đã xuất bảng tính CSV: " + Path.GetFileName(saveFileDialog.FileName);
			MessageBox.Show("Xuất file bảng tính CSV thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi xuất CSV: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void D0WMAlVTv8H()
	{
		if (SelectedItem?.Result == null || string.IsNullOrWhiteSpace(SelectedItem.Result.FullExplanationText))
		{
			MessageBox.Show("Chưa có nội dung thuyết minh để sao chép. Vui lòng bấm 'Kiểm toán thanh' trước.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			return;
		}
		try
		{
			Clipboard.SetText(SelectedItem.Result.FullExplanationText);
			StatusText = $"Đã sao chép thuyết minh thanh '{SelectedItem.Name}' (Phần tử {SelectedItem.ElementLabel}) vào Clipboard.";
			MessageBox.Show("Đã sao chép toàn bộ thuyết minh chi tiết vào Clipboard!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			MessageBox.Show("Không thể truy cập Clipboard: " + ex.Message, "Lỗi Clipboard", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	protected void EQ5MAM38873([CallerMemberName] string prop = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
	}

	[CompilerGenerated]
	private void lchMA99uEM2(object object_1)
	{
		p4yMAH9U8Bm();
	}

	[CompilerGenerated]
	private void o4sMAxVVUiw(object object_1)
	{
		Fb7MAVuAQLl();
	}

	[CompilerGenerated]
	private void h81MAmShjrg(object object_1)
	{
		rLKMAng9ZcQ(bool_0: true);
	}

	[CompilerGenerated]
	private void zUGMAjYXfqa(object object_1)
	{
		rLKMAng9ZcQ(bool_0: false);
	}

	[CompilerGenerated]
	private void pV7MANKEOwK(object object_1)
	{
		RfWMAsBsnmP();
	}

	[CompilerGenerated]
	private void hWSMAcJCNlQ(object object_1)
	{
		ubTMkzdgKrj();
	}

	[CompilerGenerated]
	private void IhfMATCERog(object object_1)
	{
		SLcMkdKdijU();
	}

	[CompilerGenerated]
	private void TnZMA3o4psE(object object_1)
	{
		UPMMkpXGMLT();
	}

	[CompilerGenerated]
	private void P6JMAZriC74(object object_1)
	{
		NyBMktp5aX0();
	}

	[CompilerGenerated]
	private void lb9MAPsuMcl(object object_1)
	{
		houMkFfPtBV();
	}

	[CompilerGenerated]
	private void JloMAR8M6Uv(object object_1)
	{
		nlcMkYJfXrf();
	}

	[CompilerGenerated]
	private void ybqMAJLVYZm(object object_1)
	{
		ukLMACTgHkI();
	}

	[CompilerGenerated]
	private void ztvMADCbDDM(object object_1)
	{
		WF3MAiZmohY();
	}

	[CompilerGenerated]
	private void Lm7MAb5Yye2(object object_1)
	{
		EPpMAelvxR0();
	}

	[CompilerGenerated]
	private void hTjMAvdrW4E(object object_1)
	{
		D0WMAlVTv8H();
	}

	[CompilerGenerated]
	private void wQqMABoNEC7(object object_1)
	{
		OacMAUR7fk0();
	}

	[CompilerGenerated]
	private void zaOMAGcu8qD(object object_1)
	{
		aEqMALKrUVG();
	}

	internal static bool yJKOEUQEkcLQ1gqo2D1j()
	{
		return AVSCDDQEoS4LV22amgSA == null;
	}
}
