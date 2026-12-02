using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetBanBich;

public sealed class BeamSplicePlateDesignViewModel : INotifyPropertyChanged
{
	private bool ntVxJVoyRsf;

	private string xjPxJnB10V8 = "Sẵn sàng tính toán liên kết bản bích dầm - dầm theo TCVN 5575:2024.";

	private bool ctExJsxkeKZ = true;

	private BeamSpliceConnectionItem WtVxJHcDx1a;

	[CompilerGenerated]
	private ObservableCollection<BeamSpliceConnectionItem> vd4xJU1L0iD = new ObservableCollection<BeamSpliceConnectionItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<BeamSpliceEtabsComboItem> jqvxJLDCXCZ = new ObservableCollection<BeamSpliceEtabsComboItem>();

	[CompilerGenerated]
	private Action BFUxJChMySQ;

	[CompilerGenerated]
	private readonly List<BeamSpliceSectionPreset> n2ixJiCUb1l;

	[CompilerGenerated]
	private readonly List<BeamSpliceSteelPreset> FOyxJeSmnsK;

	[CompilerGenerated]
	private readonly List<BeamSpliceBoltGradePreset> TthxJlPuUOl;

	[CompilerGenerated]
	private readonly List<BeamSpliceBoltSizePreset> zssxJMoNMKe;

	[CompilerGenerated]
	private readonly List<BeamSpliceOptionItem<BeamSpliceEndPlatePattern>> UiOxJ9LAOQV;

	[CompilerGenerated]
	private readonly List<BeamSpliceOptionItem<BeamSpliceWeldMethod>> J8yxJxtM71O;

	[CompilerGenerated]
	private readonly List<BeamSpliceBoltLayoutPreset> m3ixJmewJch;

	internal static object AYLVto6ldG7LvI6EeiwP;

	public ObservableCollection<BeamSpliceConnectionItem> Items
	{
		[CompilerGenerated]
		get
		{
			return vd4xJU1L0iD;
		}
		[CompilerGenerated]
		set
		{
			vd4xJU1L0iD = value;
		}
	}

	public ObservableCollection<BeamSpliceEtabsComboItem> EtabsCombos
	{
		[CompilerGenerated]
		get
		{
			return jqvxJLDCXCZ;
		}
	}

	public BeamSpliceConnectionItem SelectedItem
	{
		get
		{
			return WtVxJHcDx1a;
		}
		set
		{
			if (WtVxJHcDx1a != value)
			{
				if (WtVxJHcDx1a?.Input != null)
				{
					WtVxJHcDx1a.Input.PropertyChanged -= OlZxRqF4Y9i;
				}
				WtVxJHcDx1a = value;
				if (WtVxJHcDx1a?.Input != null)
				{
					WtVxJHcDx1a.Input.PropertyChanged += OlZxRqF4Y9i;
				}
				kFExRzgUf6W("SelectedItem");
				kFExRzgUf6W("HasSelectedItem");
				kFExRzgUf6W("Input");
				kFExRzgUf6W("Result");
				PreviewChanged?.Invoke();
			}
		}
	}

	public bool HasSelectedItem => SelectedItem != null;

	public BeamSplicePlateDesignInput Input => SelectedItem?.Input;

	public BeamSpliceDesignResult Result => SelectedItem?.Result;

	public bool AutoSyncSettings
	{
		get
		{
			return ctExJsxkeKZ;
		}
		set
		{
			if (ctExJsxkeKZ != value)
			{
				ctExJsxkeKZ = value;
				kFExRzgUf6W("AutoSyncSettings");
			}
		}
	}

	public string Status
	{
		get
		{
			return xjPxJnB10V8;
		}
		set
		{
			if (xjPxJnB10V8 != value)
			{
				xjPxJnB10V8 = value;
				kFExRzgUf6W("Status");
			}
		}
	}

	public Action PreviewChanged
	{
		[CompilerGenerated]
		get
		{
			return BFUxJChMySQ;
		}
		[CompilerGenerated]
		set
		{
			BFUxJChMySQ = value;
		}
	}

	public List<BeamSpliceSectionPreset> SectionPresets
	{
		[CompilerGenerated]
		get
		{
			return n2ixJiCUb1l;
		}
	}

	public List<BeamSpliceSteelPreset> MaterialPresets
	{
		[CompilerGenerated]
		get
		{
			return FOyxJeSmnsK;
		}
	}

	public List<BeamSpliceBoltGradePreset> BoltGradePresets
	{
		[CompilerGenerated]
		get
		{
			return TthxJlPuUOl;
		}
	}

	public List<BeamSpliceBoltSizePreset> BoltSizePresets
	{
		[CompilerGenerated]
		get
		{
			return zssxJMoNMKe;
		}
	}

	public List<BeamSpliceOptionItem<BeamSpliceEndPlatePattern>> PatternPresets
	{
		[CompilerGenerated]
		get
		{
			return UiOxJ9LAOQV;
		}
	}

	public List<BeamSpliceOptionItem<BeamSpliceWeldMethod>> WeldMethodPresets
	{
		[CompilerGenerated]
		get
		{
			return J8yxJxtM71O;
		}
	}

	public List<BeamSpliceBoltLayoutPreset> BoltLayoutPresets
	{
		[CompilerGenerated]
		get
		{
			return m3ixJmewJch;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public BeamSplicePlateDesignViewModel()
	{
		n2ixJiCUb1l = new List<BeamSpliceSectionPreset>
		{
			new BeamSpliceSectionPreset
			{
				Name = "B_310x200x6x10",
				DisplayText = "I 310x200x6x10 (Kèo mẫu)",
				HeightMm = 310.0,
				FlangeWidthMm = 200.0,
				WebThicknessMm = 6.0,
				FlangeThicknessMm = 10.0
			},
			new BeamSpliceSectionPreset
			{
				Name = "I_300x150x6.5x9",
				DisplayText = "I 300x150x6.5x9 (Cán nóng)",
				HeightMm = 300.0,
				FlangeWidthMm = 150.0,
				WebThicknessMm = 6.5,
				FlangeThicknessMm = 9.0
			},
			new BeamSpliceSectionPreset
			{
				Name = "I_400x200x8x13",
				DisplayText = "I 400x200x8x13 (Cán nóng)",
				HeightMm = 400.0,
				FlangeWidthMm = 200.0,
				WebThicknessMm = 8.0,
				FlangeThicknessMm = 13.0
			},
			new BeamSpliceSectionPreset
			{
				Name = "I_500x200x10x16",
				DisplayText = "I 500x200x10x16 (Cán nóng)",
				HeightMm = 500.0,
				FlangeWidthMm = 200.0,
				WebThicknessMm = 10.0,
				FlangeThicknessMm = 16.0
			},
			new BeamSpliceSectionPreset
			{
				Name = "H_200x200x8x12",
				DisplayText = "H 200x200x8x12 (Cán nóng)",
				HeightMm = 200.0,
				FlangeWidthMm = 200.0,
				WebThicknessMm = 8.0,
				FlangeThicknessMm = 12.0
			},
			new BeamSpliceSectionPreset
			{
				Name = "H_250x250x9x14",
				DisplayText = "H 250x250x9x14 (Cán nóng)",
				HeightMm = 250.0,
				FlangeWidthMm = 250.0,
				WebThicknessMm = 9.0,
				FlangeThicknessMm = 14.0
			},
			new BeamSpliceSectionPreset
			{
				Name = "H_300x300x10x15",
				DisplayText = "H 300x300x10x15 (Cán nóng)",
				HeightMm = 300.0,
				FlangeWidthMm = 300.0,
				WebThicknessMm = 10.0,
				FlangeThicknessMm = 15.0
			}
		};
		FOyxJeSmnsK = new List<BeamSpliceSteelPreset>
		{
			new BeamSpliceSteelPreset
			{
				Name = "CCT38",
				DisplayText = "CCT38 (fy=240, fu=380)",
				FyMpa = 240.0,
				FuMpa = 380.0
			},
			new BeamSpliceSteelPreset
			{
				Name = "SS400",
				DisplayText = "SS400 (fy=245, fu=400)",
				FyMpa = 245.0,
				FuMpa = 400.0
			},
			new BeamSpliceSteelPreset
			{
				Name = "Q235B",
				DisplayText = "Q235B (fy=235, fu=375)",
				FyMpa = 235.0,
				FuMpa = 375.0
			},
			new BeamSpliceSteelPreset
			{
				Name = "Q345B",
				DisplayText = "Q345B (fy=345, fu=470)",
				FyMpa = 345.0,
				FuMpa = 470.0
			},
			new BeamSpliceSteelPreset
			{
				Name = "S275",
				DisplayText = "S275 (fy=275, fu=430)",
				FyMpa = 275.0,
				FuMpa = 430.0
			},
			new BeamSpliceSteelPreset
			{
				Name = "S355",
				DisplayText = "S355 (fy=355, fu=490)",
				FyMpa = 355.0,
				FuMpa = 490.0
			}
		};
		TthxJlPuUOl = new List<BeamSpliceBoltGradePreset>
		{
			new BeamSpliceBoltGradePreset
			{
				GradeName = "8.8",
				DisplayText = "8.8 (fub=830, fvb=332, ftb=448)",
				FubMpa = 830.0,
				FybMpa = 660.0,
				FvbMpa = 332.0,
				FtbMpa = 448.0
			},
			new BeamSpliceBoltGradePreset
			{
				GradeName = "10.9",
				DisplayText = "10.9 (fub=1040, fvb=416, ftb=728)",
				FubMpa = 1040.0,
				FybMpa = 940.0,
				FvbMpa = 416.0,
				FtbMpa = 728.0
			},
			new BeamSpliceBoltGradePreset
			{
				GradeName = "5.6",
				DisplayText = "5.6 (fub=500, fvb=210, ftb=225)",
				FubMpa = 500.0,
				FybMpa = 300.0,
				FvbMpa = 210.0,
				FtbMpa = 225.0
			},
			new BeamSpliceBoltGradePreset
			{
				GradeName = "5.8",
				DisplayText = "5.8 (fub=500, fvb=210, ftb=210)",
				FubMpa = 500.0,
				FybMpa = 400.0,
				FvbMpa = 210.0,
				FtbMpa = 210.0
			}
		};
		zssxJMoNMKe = new List<BeamSpliceBoltSizePreset>
		{
			new BeamSpliceBoltSizePreset
			{
				SizeName = "M16",
				DiameterMm = 16.0,
				GrossAreaMm2 = 201.0,
				NetAreaMm2 = 157.0,
				DefaultFMm = 50.0,
				DefaultBMm = 50.0,
				DefaultCMm = 60.0,
				DefaultPMm = 120.0
			},
			new BeamSpliceBoltSizePreset
			{
				SizeName = "M20",
				DiameterMm = 20.0,
				GrossAreaMm2 = 314.0,
				NetAreaMm2 = 245.0,
				DefaultFMm = 50.0,
				DefaultBMm = 50.0,
				DefaultCMm = 60.0,
				DefaultPMm = 120.0
			},
			new BeamSpliceBoltSizePreset
			{
				SizeName = "M22",
				DiameterMm = 22.0,
				GrossAreaMm2 = 380.0,
				NetAreaMm2 = 303.0,
				DefaultFMm = 50.0,
				DefaultBMm = 50.0,
				DefaultCMm = 60.0,
				DefaultPMm = 120.0
			},
			new BeamSpliceBoltSizePreset
			{
				SizeName = "M24",
				DiameterMm = 24.0,
				GrossAreaMm2 = 452.0,
				NetAreaMm2 = 353.0,
				DefaultFMm = 60.0,
				DefaultBMm = 70.0,
				DefaultCMm = 80.0,
				DefaultPMm = 150.0
			},
			new BeamSpliceBoltSizePreset
			{
				SizeName = "M27",
				DiameterMm = 27.0,
				GrossAreaMm2 = 572.0,
				NetAreaMm2 = 459.0,
				DefaultFMm = 60.0,
				DefaultBMm = 70.0,
				DefaultCMm = 80.0,
				DefaultPMm = 160.0
			},
			new BeamSpliceBoltSizePreset
			{
				SizeName = "M30",
				DiameterMm = 30.0,
				GrossAreaMm2 = 706.0,
				NetAreaMm2 = 561.0,
				DefaultFMm = 60.0,
				DefaultBMm = 70.0,
				DefaultCMm = 80.0,
				DefaultPMm = 200.0
			}
		};
		UiOxJ9LAOQV = new List<BeamSpliceOptionItem<BeamSpliceEndPlatePattern>>
		{
			new BeamSpliceOptionItem<BeamSpliceEndPlatePattern>
			{
				Value = BeamSpliceEndPlatePattern.ExtendedOneSide,
				DisplayName = "Nhô 1 phía (Cánh trên)"
			},
			new BeamSpliceOptionItem<BeamSpliceEndPlatePattern>
			{
				Value = BeamSpliceEndPlatePattern.ExtendedBothSides,
				DisplayName = "Nhô 2 phía (Đối xứng)"
			},
			new BeamSpliceOptionItem<BeamSpliceEndPlatePattern>
			{
				Value = BeamSpliceEndPlatePattern.Flush,
				DisplayName = "Bằng mặt phẳng cánh"
			}
		};
		J8yxJxtM71O = new List<BeamSpliceOptionItem<BeamSpliceWeldMethod>>
		{
			new BeamSpliceOptionItem<BeamSpliceWeldMethod>
			{
				Value = BeamSpliceWeldMethod.Manual,
				DisplayName = "Hàn tay / Bán tự động (βf=0.7, βs=1.0)"
			},
			new BeamSpliceOptionItem<BeamSpliceWeldMethod>
			{
				Value = BeamSpliceWeldMethod.AutoSmallWire,
				DisplayName = "Hàn tự động dây nhỏ d=1.4..2mm (βf=0.8)"
			},
			new BeamSpliceOptionItem<BeamSpliceWeldMethod>
			{
				Value = BeamSpliceWeldMethod.AutoLargeWire,
				DisplayName = "Hàn tự động dây lớn d=3..5mm (βf=0.9)"
			}
		};
		m3ixJmewJch = new List<BeamSpliceBoltLayoutPreset>
		{
			new BeamSpliceBoltLayoutPreset
			{
				Key = "Ext_8",
				DisplayText = "8 bu lông (4 hàng: 1 ngoài, 3 trong - Chuẩn)",
				RowCount = 4,
				Pattern = BeamSpliceEndPlatePattern.ExtendedOneSide,
				DefaultBMm = 70.0,
				DefaultCMm = 80.0,
				DefaultPitchMm = 110.0,
				DefaultFMm = 50.0,
				TopLayers = "-70 80 2*110",
				BottomLayers = ""
			},
			new BeamSpliceBoltLayoutPreset
			{
				Key = "Ext_4",
				DisplayText = "4 bu lông (2 hàng: 1 ngoài, 1 trong)",
				RowCount = 2,
				Pattern = BeamSpliceEndPlatePattern.ExtendedOneSide,
				DefaultBMm = 70.0,
				DefaultCMm = 80.0,
				DefaultPitchMm = 110.0,
				DefaultFMm = 50.0,
				TopLayers = "-70 80",
				BottomLayers = ""
			},
			new BeamSpliceBoltLayoutPreset
			{
				Key = "Ext_6",
				DisplayText = "6 bu lông (3 hàng: 1 ngoài, 2 trong)",
				RowCount = 3,
				Pattern = BeamSpliceEndPlatePattern.ExtendedOneSide,
				DefaultBMm = 70.0,
				DefaultCMm = 80.0,
				DefaultPitchMm = 110.0,
				DefaultFMm = 50.0,
				TopLayers = "-70 80 110",
				BottomLayers = ""
			},
			new BeamSpliceBoltLayoutPreset
			{
				Key = "Ext_10",
				DisplayText = "10 bu lông (5 hàng: 1 ngoài, 4 trong)",
				RowCount = 5,
				Pattern = BeamSpliceEndPlatePattern.ExtendedOneSide,
				DefaultBMm = 70.0,
				DefaultCMm = 80.0,
				DefaultPitchMm = 110.0,
				DefaultFMm = 50.0,
				TopLayers = "-70 80 3*110",
				BottomLayers = ""
			},
			new BeamSpliceBoltLayoutPreset
			{
				Key = "Ext_12",
				DisplayText = "12 bu lông (6 hàng: 1 ngoài, 5 trong)",
				RowCount = 6,
				Pattern = BeamSpliceEndPlatePattern.ExtendedOneSide,
				DefaultBMm = 70.0,
				DefaultCMm = 80.0,
				DefaultPitchMm = 110.0,
				DefaultFMm = 50.0,
				TopLayers = "-70 80 4*110",
				BottomLayers = ""
			},
			new BeamSpliceBoltLayoutPreset
			{
				Key = "Flush_4",
				DisplayText = "4 bu lông bằng cánh (Flush: 2 hàng trong)",
				RowCount = 2,
				Pattern = BeamSpliceEndPlatePattern.Flush,
				DefaultBMm = 0.0,
				DefaultCMm = 80.0,
				DefaultPitchMm = 110.0,
				DefaultFMm = 35.0,
				TopLayers = "80 110",
				BottomLayers = ""
			},
			new BeamSpliceBoltLayoutPreset
			{
				Key = "Flush_6",
				DisplayText = "6 bu lông bằng cánh (Flush: 3 hàng trong)",
				RowCount = 3,
				Pattern = BeamSpliceEndPlatePattern.Flush,
				DefaultBMm = 0.0,
				DefaultCMm = 80.0,
				DefaultPitchMm = 110.0,
				DefaultFMm = 35.0,
				TopLayers = "80 2*110",
				BottomLayers = ""
			},
			new BeamSpliceBoltLayoutPreset
			{
				Key = "Flush_8",
				DisplayText = "8 bu lông bằng cánh (Flush: 4 hàng trong)",
				RowCount = 4,
				Pattern = BeamSpliceEndPlatePattern.Flush,
				DefaultBMm = 0.0,
				DefaultCMm = 80.0,
				DefaultPitchMm = 110.0,
				DefaultFMm = 35.0,
				TopLayers = "80 3*110",
				BottomLayers = ""
			},
			new BeamSpliceBoltLayoutPreset
			{
				Key = "Both_8",
				DisplayText = "8 bu lông nhô 2 phía (1 ngoài trên, 2 trong, 1 ngoài dưới)",
				RowCount = 4,
				Pattern = BeamSpliceEndPlatePattern.ExtendedBothSides,
				DefaultBMm = 70.0,
				DefaultCMm = 80.0,
				DefaultPitchMm = 110.0,
				DefaultFMm = 50.0,
				TopLayers = "-70 80 110",
				BottomLayers = "-70"
			},
			new BeamSpliceBoltLayoutPreset
			{
				Key = "Both_10",
				DisplayText = "10 bu lông nhô 2 phía (1 ngoài trên, 3 trong, 1 ngoài dưới)",
				RowCount = 5,
				Pattern = BeamSpliceEndPlatePattern.ExtendedBothSides,
				DefaultBMm = 70.0,
				DefaultCMm = 80.0,
				DefaultPitchMm = 110.0,
				DefaultFMm = 50.0,
				TopLayers = "-70 80 2*110",
				BottomLayers = "-70"
			},
			new BeamSpliceBoltLayoutPreset
			{
				Key = "Custom",
				DisplayText = "Tùy biến tự do (Custom)",
				RowCount = 4,
				Pattern = BeamSpliceEndPlatePattern.ExtendedOneSide,
				DefaultBMm = 70.0,
				DefaultCMm = 80.0,
				DefaultPitchMm = 110.0,
				DefaultFMm = 50.0,
				TopLayers = "-70 80 2*110",
				BottomLayers = ""
			}
		};
		BeamSplicePlateDesignInput beamSplicePlateDesignInput = new BeamSplicePlateDesignInput
		{
			ConnectionId = "SP1",
			BeamName = "B_310x200x6x10",
			Story = "Story 1",
			Location = "(X=0, Y=0)",
			BeamHeightMm = 310.0,
			BeamFlangeWidthMm = 200.0,
			BeamWebThicknessMm = 6.0,
			BeamFlangeThicknessMm = 10.0,
			BeamSlopePercent = 10.0,
			PlateHeightMm = 512.0,
			PlateWidthMm = 212.0,
			PlateThicknessMm = 20.0,
			SteelGrade = "CCT38",
			SteelFyMpa = 240.0,
			SteelFuMpa = 380.0,
			BoltGrade = "8.8",
			BoltDiameterMm = 16.0,
			BoltGrossAreaMm2 = 201.0,
			BoltNetAreaMm2 = 157.0,
			BoltFvbMpa = 332.0,
			BoltFtbMpa = 448.0,
			BoltFcbMpa = 513.0,
			BoltRowCount = 4,
			BoltGaugeGMm = 120.0,
			TopLayers = "-70 80 3*110",
			BottomLayers = "",
			DistFMm = 50.0,
			DistBMm = 50.0,
			DistCMm = 60.0,
			DistPMm = 120.0,
			DistEQMm = 191.5,
			WeldRodGrade = "N46",
			WeldFlangeLegHwfMm = 8.0,
			WeldWebLegHwwMm = 6.0
		};
		beamSplicePlateDesignInput.Combos.Add(new BeamSpliceForceCombo
		{
			Name = "1_ULS37",
			MomentKnm = 100.0,
			AxialKn = 50.0,
			ShearKn = 23.0,
			IsSelected = true
		});
		beamSplicePlateDesignInput.Combos.Add(new BeamSpliceForceCombo
		{
			Name = "2_ULS38",
			MomentKnm = 80.0,
			AxialKn = 35.0,
			ShearKn = 18.0,
			IsSelected = true
		});
		BeamSpliceConnectionItem beamSpliceConnectionItem = new BeamSpliceConnectionItem
		{
			Input = beamSplicePlateDesignInput
		};
		beamSpliceConnectionItem.Result = BeamSpliceCalculator.Calculate(beamSplicePlateDesignInput);
		Items.Add(beamSpliceConnectionItem);
		SelectedItem = beamSpliceConnectionItem;
	}

	private void OlZxRqF4Y9i(object sender, PropertyChangedEventArgs e)
	{
		if (!ntVxJVoyRsf)
		{
			if (AutoSyncSettings && sender is BeamSplicePlateDesignInput beamSplicePlateDesignInput_)
			{
				FktxRgtEYLl(beamSplicePlateDesignInput_, bool_1: false);
			}
			if (SelectedItem != null)
			{
				SelectedItem.Result = BeamSpliceCalculator.Calculate(SelectedItem.Input);
				kFExRzgUf6W("Result");
				SelectedItem.GhRxR68vlhI("StatusText");
				SelectedItem.GhRxR68vlhI("MaxRatioText");
				SelectedItem.GhRxR68vlhI("State");
			}
			PreviewChanged?.Invoke();
		}
	}

	public void FktxRgtEYLl(BeamSplicePlateDesignInput beamSplicePlateDesignInput_0 = null, bool bool_1 = true)
	{
		if (ntVxJVoyRsf)
		{
			return;
		}
		beamSplicePlateDesignInput_0 = beamSplicePlateDesignInput_0 ?? SelectedItem?.Input;
		if (beamSplicePlateDesignInput_0 == null || Items.Count <= 1)
		{
			return;
		}
		ntVxJVoyRsf = true;
		try
		{
			foreach (BeamSpliceConnectionItem item in Items)
			{
				if (item.Input != beamSplicePlateDesignInput_0)
				{
					item.Input.ApplyConnectionSettingsFrom(beamSplicePlateDesignInput_0);
					item.Result = null;
				}
			}
		}
		finally
		{
			ntVxJVoyRsf = false;
		}
		if (bool_1)
		{
			Status = $"Đã áp dụng thiết lập liên kết của {beamSplicePlateDesignInput_0.ConnectionId} cho tất cả {Items.Count} cấu kiện.";
		}
		PreviewChanged?.Invoke();
	}

	public void s5oxRahI0gn(string string_1)
	{
		if (SelectedItem?.Input == null || string.IsNullOrWhiteSpace(string_1))
		{
			return;
		}
		BeamSpliceBoltLayoutPreset beamSpliceBoltLayoutPreset2 = BoltLayoutPresets.FirstOrDefault((BeamSpliceBoltLayoutPreset p) => p.Key == string_1);
		if (beamSpliceBoltLayoutPreset2 != null)
		{
			SelectedItem.Input.ApplyBoltPreset(beamSpliceBoltLayoutPreset2);
			if (AutoSyncSettings)
			{
				FktxRgtEYLl(SelectedItem.Input, bool_1: false);
			}
			LMdxR4IT4Bv();
		}
	}

	public void STwxRKYQpJU()
	{
		if (SelectedItem?.Input != null)
		{
			SelectedItem.Input.PlateHeightMm = SelectedItem.Input.AutoFitPlateHeight();
			if (AutoSyncSettings)
			{
				FktxRgtEYLl(SelectedItem.Input, bool_1: false);
			}
			LMdxR4IT4Bv();
		}
	}

	public void ol1xREvF8FA()
	{
		if (SelectedItem?.Input != null)
		{
			SelectedItem.Input.PlateWidthMm = SelectedItem.Input.AutoFitPlateWidth();
			if (AutoSyncSettings)
			{
				FktxRgtEYLl(SelectedItem.Input, bool_1: false);
			}
			LMdxR4IT4Bv();
		}
	}

	public void LMdxR4IT4Bv()
	{
		if (SelectedItem?.Input != null)
		{
			SelectedItem.Result = BeamSpliceCalculator.Calculate(SelectedItem.Input);
			kFExRzgUf6W("Result");
			Status = $"Đã kiểm toán thành công liên kết {SelectedItem.ConnectionId}: {SelectedItem.StatusText} (Max Ratio = {SelectedItem.MaxRatioText}).";
			PreviewChanged?.Invoke();
		}
	}

	public void YyVxRoD6dI0()
	{
		if (Items.Count == 0)
		{
			return;
		}
		if (SelectedItem?.Input != null)
		{
			FktxRgtEYLl(SelectedItem.Input, bool_1: false);
		}
		int num = 0;
		int num2 = 0;
		foreach (BeamSpliceConnectionItem item in Items)
		{
			item.Result = BeamSpliceCalculator.Calculate(item.Input);
			if (item.Result.OverallState != BeamSpliceCheckState.Pass)
			{
				num2++;
			}
			else
			{
				num++;
			}
		}
		kFExRzgUf6W("Result");
		Status = $"Đã kiểm toán toàn bộ {Items.Count} liên kết: {num} ĐẠT, {num2} KHÔNG ĐẠT.";
		PreviewChanged?.Invoke();
	}

	public void pjixRkSSSyn()
	{
		BeamSpliceConnectionItem selectedItem = SelectedItem;
		object obj;
		if (selectedItem == null)
		{
			obj = null;
		}
		else
		{
			obj = selectedItem.Input;
			if (obj != null)
			{
				goto IL_001b;
			}
		}
		obj = new BeamSplicePlateDesignInput();
		goto IL_001b;
		IL_001b:
		BeamSplicePlateDesignInput beamSplicePlateDesignInput = ((BeamSplicePlateDesignInput)obj).Clone();
		beamSplicePlateDesignInput.ConnectionId = $"SP{Items.Count + 1}";
		beamSplicePlateDesignInput.BeamName = $"B_Kèo_{Items.Count + 1}";
		BeamSpliceConnectionItem beamSpliceConnectionItem = new BeamSpliceConnectionItem
		{
			Input = beamSplicePlateDesignInput,
			Result = BeamSpliceCalculator.Calculate(beamSplicePlateDesignInput)
		};
		Items.Add(beamSpliceConnectionItem);
		SelectedItem = beamSpliceConnectionItem;
		Status = "Đã thêm mới liên kết " + beamSpliceConnectionItem.ConnectionId + ".";
	}

	public void ouYxRAKG2bY(BeamSplicePlateDesignInput beamSplicePlateDesignInput_0)
	{
		if (beamSplicePlateDesignInput_0 != null)
		{
			BeamSpliceConnectionItem beamSpliceConnectionItem = new BeamSpliceConnectionItem
			{
				Input = beamSplicePlateDesignInput_0,
				Result = BeamSpliceCalculator.Calculate(beamSplicePlateDesignInput_0)
			};
			Items.Add(beamSpliceConnectionItem);
			SelectedItem = beamSpliceConnectionItem;
			PreviewChanged?.Invoke();
		}
	}

	public void rBlxRFs0KxB()
	{
		if (SelectedItem != null && Items.Count > 1)
		{
			BeamSpliceConnectionItem selectedItem = SelectedItem;
			int num = Items.IndexOf(selectedItem);
			Items.Remove(selectedItem);
			SelectedItem = Items[Math.Max(0, num - 1)];
			Status = "Đã xóa liên kết " + selectedItem.ConnectionId + ".";
		}
		else
		{
			MessageBox.Show("Không thể xóa cấu kiện duy nhất còn lại trong danh sách.", "Thông Báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
	}

	public void pRUxRYAUTi9(UIDocument uidocument_0)
	{
		if (SelectedItem?.Input == null || uidocument_0 == null)
		{
			return;
		}
		try
		{
			BeamSpliceRevitReader.Iy3xJwxVAaJ(uidocument_0, SelectedItem.Input);
			LMdxR4IT4Bv();
			Status = "Đã đọc thông số hình học dầm/kèo từ Revit: " + SelectedItem.Input.BeamName + ".";
		}
		catch (Exception ex)
		{
			Status = "Lỗi đọc Revit: " + ex.Message;
			MessageBox.Show(ex.Message, "Lỗi Revit Selection", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	public void uBvxRduLiUV()
	{
		try
		{
			List<string> list = BeamSpliceEtabsReader.Tp4xJ2fILkp();
			EtabsCombos.Clear();
			foreach (string item in list)
			{
				EtabsCombos.Add(new BeamSpliceEtabsComboItem
				{
					Name = item,
					IsSelected = true
				});
			}
			Status = $"Đã tải {list.Count} tổ hợp từ ETABS. Tick các tổ hợp cần kiểm toán và bấm Lấy từ ETABS.";
		}
		catch (Exception ex)
		{
			Status = "Lỗi tải combo ETABS: " + ex.Message;
			MessageBox.Show(ex.Message, "Lỗi ETABS OAPI", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	public void dByxRp1kEDp()
	{
		List<string> list = (from c in EtabsCombos
			where c.IsSelected
			select c.Name).ToList();
		if (list.Count == 0)
		{
			try
			{
				List<string> list2 = BeamSpliceEtabsReader.Tp4xJ2fILkp();
				EtabsCombos.Clear();
				foreach (string item in list2)
				{
					EtabsCombos.Add(new BeamSpliceEtabsComboItem
					{
						Name = item,
						IsSelected = true
					});
				}
				list = list2;
			}
			catch (Exception ex)
			{
				Status = "Lỗi kết nối ETABS: " + ex.Message;
				MessageBox.Show("Không thể kết nối ETABS để lấy danh sách tổ hợp: " + ex.Message, "Thông Báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				return;
			}
		}
		if (list.Count == 0)
		{
			MessageBox.Show("Mô hình ETABS hiện không có tổ hợp tải trọng nào.", "Thông Báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			return;
		}
		try
		{
			List<BeamSpliceConnectionItem> list3 = BeamSpliceEtabsReader.tOOxJfAOjny(list);
			if (list3 == null || list3.Count <= 0)
			{
				return;
			}
			Items.Clear();
			foreach (BeamSpliceConnectionItem item2 in list3)
			{
				Items.Add(item2);
			}
			SelectedItem = Items.FirstOrDefault();
			Status = $"Đã nạp thành công {list3.Count} dầm/kèo từ ETABS.";
			PreviewChanged?.Invoke();
		}
		catch (Exception ex2)
		{
			Status = "Lỗi đọc ETABS: " + ex2.Message;
			MessageBox.Show(ex2.Message, "Lỗi ETABS OAPI", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	public void jMPxRtOkaxF(List<string> list_7)
	{
		if (SelectedItem?.Input == null)
		{
			return;
		}
		try
		{
			List<BeamSpliceForceCombo> list = BeamSpliceEtabsReader.KdlxJIoCA0O(list_7, out var string_);
			if (list == null || list.Count <= 0)
			{
				return;
			}
			SelectedItem.Input.Combos.Clear();
			foreach (BeamSpliceForceCombo item in list)
			{
				SelectedItem.Input.Combos.Add(item);
			}
			if (!string.IsNullOrEmpty(string_))
			{
				SelectedItem.Input.BeamName = string_;
			}
			LMdxR4IT4Bv();
			Status = $"Đã đọc thành công {list.Count} tổ hợp ULS từ ETABS cho frame {string_}.";
		}
		catch (Exception ex)
		{
			Status = "Lỗi đọc ETABS: " + ex.Message;
			MessageBox.Show(ex.Message, "Lỗi ETABS OAPI", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private void kFExRzgUf6W([CallerMemberName] string propName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	internal static bool Wc9Osi6lpjdcZ8sJwpKa()
	{
		return AYLVto6ldG7LvI6EeiwP == null;
	}
}
