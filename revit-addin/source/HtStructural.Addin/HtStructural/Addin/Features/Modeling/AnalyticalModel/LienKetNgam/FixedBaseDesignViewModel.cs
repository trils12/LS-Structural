using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetNgam;

public sealed class FixedBaseDesignViewModel : INotifyPropertyChanged, IDisposable
{
	private static readonly HashSet<string> C5xxIQdm5nV;

	[CompilerGenerated]
	private readonly ObservableCollection<FixedBaseConnectionItem> IZCxI6s6lNW = new ObservableCollection<FixedBaseConnectionItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<FixedBaseEtabsComboItem> akpxIrQ4mMD = new ObservableCollection<FixedBaseEtabsComboItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<FixedBaseSectionPreset> fpFxIX0ZlKG = new ObservableCollection<FixedBaseSectionPreset>();

	[CompilerGenerated]
	private readonly ObservableCollection<FixedBaseSteelPreset> NsXxI0tPEed = new ObservableCollection<FixedBaseSteelPreset>();

	[CompilerGenerated]
	private readonly ObservableCollection<FixedBaseConcretePreset> jnwxI2P3xhW = new ObservableCollection<FixedBaseConcretePreset>();

	[CompilerGenerated]
	private readonly ObservableCollection<FixedBaseBoltSizePreset> NnixIfAhoRM = new ObservableCollection<FixedBaseBoltSizePreset>();

	[CompilerGenerated]
	private readonly ObservableCollection<FixedBaseAnchorSteelPreset> noaxIIax4aL = new ObservableCollection<FixedBaseAnchorSteelPreset>();

	[CompilerGenerated]
	private readonly ObservableCollection<FixedBaseWeldRodPreset> BRpxIyFjrSy = new ObservableCollection<FixedBaseWeldRodPreset>();

	private FixedBaseConnectionItem u4bxISvXKo2;

	private string dIUxIWcxMMf = "Sẵn sàng tính toán liên kết chân cột ngàm I/H theo TCVN 5575:2024 & TCVN 5574:2018.";

	private bool STexI8MCX75 = true;

	private bool fF0xI5VBcnA;

	[CompilerGenerated]
	private Action yuixIuQIYfs;

	private static object tcR1IY6j3PZxmrCFvI31;

	public ObservableCollection<FixedBaseConnectionItem> Items
	{
		[CompilerGenerated]
		get
		{
			return IZCxI6s6lNW;
		}
	}

	public ObservableCollection<FixedBaseEtabsComboItem> EtabsCombos
	{
		[CompilerGenerated]
		get
		{
			return akpxIrQ4mMD;
		}
	}

	public ObservableCollection<FixedBaseSectionPreset> SectionPresets
	{
		[CompilerGenerated]
		get
		{
			return fpFxIX0ZlKG;
		}
	}

	public ObservableCollection<FixedBaseSteelPreset> MaterialPresets
	{
		[CompilerGenerated]
		get
		{
			return NsXxI0tPEed;
		}
	}

	public ObservableCollection<FixedBaseConcretePreset> ConcretePresets
	{
		[CompilerGenerated]
		get
		{
			return jnwxI2P3xhW;
		}
	}

	public ObservableCollection<FixedBaseBoltSizePreset> BoltSizePresets
	{
		[CompilerGenerated]
		get
		{
			return NnixIfAhoRM;
		}
	}

	public ObservableCollection<FixedBaseAnchorSteelPreset> AnchorSteelPresets
	{
		[CompilerGenerated]
		get
		{
			return noaxIIax4aL;
		}
	}

	public ObservableCollection<FixedBaseWeldRodPreset> WeldRodPresets
	{
		[CompilerGenerated]
		get
		{
			return BRpxIyFjrSy;
		}
	}

	public string Status
	{
		get
		{
			return dIUxIWcxMMf;
		}
		set
		{
			dIUxIWcxMMf = value;
			QKBxIw7DQ05("Status");
		}
	}

	public bool AutoSyncSettings
	{
		get
		{
			return STexI8MCX75;
		}
		set
		{
			STexI8MCX75 = value;
			QKBxIw7DQ05("AutoSyncSettings");
		}
	}

	public FixedBaseConnectionItem SelectedItem
	{
		get
		{
			return u4bxISvXKo2;
		}
		set
		{
			u4bxISvXKo2 = value;
			QKBxIw7DQ05("SelectedItem");
			QKBxIw7DQ05("Input");
			QKBxIw7DQ05("Output");
			QKBxIw7DQ05("CurrentForce");
			QKBxIw7DQ05("AllCombos");
			yuixIuQIYfs?.Invoke();
		}
	}

	public FixedBaseDesignInput Input => SelectedItem?.Input;

	public FixedBaseDesignResult Output => SelectedItem?.Output;

	public FixedBaseComboForce CurrentForce
	{
		get
		{
			return SelectedItem?.CurrentForce;
		}
		set
		{
			if (SelectedItem != null && SelectedItem.CurrentForce != value)
			{
				SelectedItem.CurrentForce = value;
				QKBxIw7DQ05("CurrentForce");
				zSrxIRyDBgm();
			}
		}
	}

	public ObservableCollection<FixedBaseComboForce> AllCombos => SelectedItem?.AllCombos;

	public event Action PreviewChanged
	{
		[CompilerGenerated]
		add
		{
			Action action = yuixIuQIYfs;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref yuixIuQIYfs, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = yuixIuQIYfs;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref yuixIuQIYfs, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public FixedBaseDesignViewModel()
	{
		jJgxIcKTs9c();
		AZSxITNhETJ();
	}

	private void jJgxIcKTs9c()
	{
		SectionPresets.Add(new FixedBaseSectionPreset
		{
			Name = "H450x200x6x12",
			DisplayText = "H450x200x6x12 (Thẩm tra)",
			HeightMm = 450.0,
			FlangeWidthMm = 200.0,
			WebThicknessMm = 6.0,
			FlangeThicknessMm = 12.0
		});
		SectionPresets.Add(new FixedBaseSectionPreset
		{
			Name = "H400x200x8x13",
			DisplayText = "H400x200x8x13",
			HeightMm = 400.0,
			FlangeWidthMm = 200.0,
			WebThicknessMm = 8.0,
			FlangeThicknessMm = 13.0
		});
		SectionPresets.Add(new FixedBaseSectionPreset
		{
			Name = "H500x200x10x16",
			DisplayText = "H500x200x10x16",
			HeightMm = 500.0,
			FlangeWidthMm = 200.0,
			WebThicknessMm = 10.0,
			FlangeThicknessMm = 16.0
		});
		SectionPresets.Add(new FixedBaseSectionPreset
		{
			Name = "H600x250x12x20",
			DisplayText = "H600x250x12x20",
			HeightMm = 600.0,
			FlangeWidthMm = 250.0,
			WebThicknessMm = 12.0,
			FlangeThicknessMm = 20.0
		});
		SectionPresets.Add(new FixedBaseSectionPreset
		{
			Name = "H700x300x14x24",
			DisplayText = "H700x300x14x24",
			HeightMm = 700.0,
			FlangeWidthMm = 300.0,
			WebThicknessMm = 14.0,
			FlangeThicknessMm = 24.0
		});
		MaterialPresets.Add(new FixedBaseSteelPreset
		{
			Name = "CCT38",
			DisplayText = "CCT38 (fy = 240, fu = 380 MPa)",
			FyMpa = 240.0,
			FuMpa = 380.0,
			GammaM = 1.05
		});
		MaterialPresets.Add(new FixedBaseSteelPreset
		{
			Name = "CCT34",
			DisplayText = "CCT34 (fy = 210, fu = 340 MPa)",
			FyMpa = 210.0,
			FuMpa = 340.0,
			GammaM = 1.05
		});
		MaterialPresets.Add(new FixedBaseSteelPreset
		{
			Name = "SS400",
			DisplayText = "SS400 (fy = 235, fu = 400 MPa)",
			FyMpa = 235.0,
			FuMpa = 400.0,
			GammaM = 1.05
		});
		MaterialPresets.Add(new FixedBaseSteelPreset
		{
			Name = "Q235B",
			DisplayText = "Q235B (fy = 235, fu = 370 MPa)",
			FyMpa = 235.0,
			FuMpa = 370.0,
			GammaM = 1.05
		});
		MaterialPresets.Add(new FixedBaseSteelPreset
		{
			Name = "Q345B",
			DisplayText = "Q345B (fy = 345, fu = 470 MPa)",
			FyMpa = 345.0,
			FuMpa = 470.0,
			GammaM = 1.05
		});
		MaterialPresets.Add(new FixedBaseSteelPreset
		{
			Name = "Q355B",
			DisplayText = "Q355B (fy = 355, fu = 490 MPa)",
			FyMpa = 355.0,
			FuMpa = 490.0,
			GammaM = 1.05
		});
		ConcretePresets.Add(new FixedBaseConcretePreset
		{
			Name = "B20",
			DisplayText = "B20 (Rb = 11.5, Rbt = 0.90 MPa)",
			RbMpa = 11.5,
			RbtMpa = 0.9
		});
		ConcretePresets.Add(new FixedBaseConcretePreset
		{
			Name = "B22.5",
			DisplayText = "B22.5 (Rb = 13.0, Rbt = 0.975 MPa)",
			RbMpa = 13.0,
			RbtMpa = 0.975
		});
		ConcretePresets.Add(new FixedBaseConcretePreset
		{
			Name = "B25",
			DisplayText = "B25 (Rb = 14.5, Rbt = 1.05 MPa)",
			RbMpa = 14.5,
			RbtMpa = 1.05
		});
		ConcretePresets.Add(new FixedBaseConcretePreset
		{
			Name = "B30",
			DisplayText = "B30 (Rb = 17.0, Rbt = 1.15 MPa)",
			RbMpa = 17.0,
			RbtMpa = 1.15
		});
		BoltSizePresets.Add(new FixedBaseBoltSizePreset
		{
			Name = "M20",
			DiameterMm = 20.0,
			AsaMm2 = 245.0
		});
		BoltSizePresets.Add(new FixedBaseBoltSizePreset
		{
			Name = "M22",
			DiameterMm = 22.0,
			AsaMm2 = 303.0
		});
		BoltSizePresets.Add(new FixedBaseBoltSizePreset
		{
			Name = "M24",
			DiameterMm = 24.0,
			AsaMm2 = 353.0
		});
		BoltSizePresets.Add(new FixedBaseBoltSizePreset
		{
			Name = "M27",
			DiameterMm = 27.0,
			AsaMm2 = 459.0
		});
		BoltSizePresets.Add(new FixedBaseBoltSizePreset
		{
			Name = "M30",
			DiameterMm = 30.0,
			AsaMm2 = 561.0
		});
		BoltSizePresets.Add(new FixedBaseBoltSizePreset
		{
			Name = "M36",
			DiameterMm = 36.0,
			AsaMm2 = 817.0
		});
		AnchorSteelPresets.Add(new FixedBaseAnchorSteelPreset
		{
			Name = "4.6",
			DisplayText = "Cấp bền 4.6 (fy = 240 MPa)",
			FyMpa = 240.0
		});
		AnchorSteelPresets.Add(new FixedBaseAnchorSteelPreset
		{
			Name = "5.6",
			DisplayText = "Cấp bền 5.6 (fy = 300 MPa)",
			FyMpa = 300.0
		});
		AnchorSteelPresets.Add(new FixedBaseAnchorSteelPreset
		{
			Name = "8.8",
			DisplayText = "Cấp bền 8.8 (fy = 640 MPa)",
			FyMpa = 640.0
		});
		WeldRodPresets.Add(new FixedBaseWeldRodPreset
		{
			Name = "N42",
			DisplayText = "N42 / E42 (fwun = 410 MPa)",
			FwunMpa = 410.0
		});
		WeldRodPresets.Add(new FixedBaseWeldRodPreset
		{
			Name = "N46",
			DisplayText = "N46 / E46 (fwun = 440 MPa)",
			FwunMpa = 440.0
		});
		WeldRodPresets.Add(new FixedBaseWeldRodPreset
		{
			Name = "N50",
			DisplayText = "N50 / E50 (fwun = 490 MPa)",
			FwunMpa = 490.0
		});
	}

	private void AZSxITNhETJ()
	{
		FixedBaseDesignInput fixedBaseDesignInput = new FixedBaseDesignInput();
		FixedBaseComboForce fixedBaseComboForce = new FixedBaseComboForce();
		FixedBaseConnectionItem fixedBaseConnectionItem = new FixedBaseConnectionItem
		{
			ConnectionId = "1",
			ColumnName = "CT1",
			Story = "Base",
			Input = fixedBaseDesignInput,
			CurrentForce = fixedBaseComboForce,
			IsSelected = true
		};
		fixedBaseConnectionItem.AllCombos.Add(fixedBaseComboForce);
		fixedBaseDesignInput.Combos.Add(fixedBaseComboForce);
		FixedBaseComboForce item = new FixedBaseComboForce
		{
			ComboName = "2_ULS_MaxM",
			AxialKn = 50.0,
			ShearXKn = 15.0,
			MomentXKnm = 45.0
		};
		FixedBaseComboForce item2 = new FixedBaseComboForce
		{
			ComboName = "3_ULS_Uplift",
			AxialKn = -30.0,
			ShearXKn = 12.0,
			MomentXKnm = 20.0
		};
		FixedBaseComboForce item3 = new FixedBaseComboForce
		{
			ComboName = "4_ULS_MaxN",
			AxialKn = 250.0,
			ShearXKn = 8.0,
			MomentXKnm = 15.0
		};
		fixedBaseConnectionItem.AllCombos.Add(item);
		fixedBaseDesignInput.Combos.Add(item);
		fixedBaseConnectionItem.AllCombos.Add(item2);
		fixedBaseDesignInput.Combos.Add(item2);
		fixedBaseConnectionItem.AllCombos.Add(item3);
		fixedBaseDesignInput.Combos.Add(item3);
		uh0xIBWa4ee(fixedBaseConnectionItem);
		Items.Add(fixedBaseConnectionItem);
		SelectedItem = fixedBaseConnectionItem;
		CpMxIDR2GOf(fixedBaseConnectionItem);
	}

	public void Add(FixedBaseDesignInput input)
	{
		ewyxI3QlnoV(input);
	}

	public void ewyxI3QlnoV(FixedBaseDesignInput fixedBaseDesignInput_0 = null, FixedBaseComboForce fixedBaseComboForce_0 = null)
	{
		fixedBaseDesignInput_0 = fixedBaseDesignInput_0 ?? new FixedBaseDesignInput
		{
			ColumnName = $"CT{Items.Count + 1}",
			Story = "Base"
		};
		if (STexI8MCX75 && SelectedItem?.Input != null)
		{
			B6GxIhglDTS(SelectedItem.Input, fixedBaseDesignInput_0);
		}
		fixedBaseComboForce_0 = fixedBaseComboForce_0 ?? new FixedBaseComboForce();
		if (fixedBaseDesignInput_0.Combos.Count == 0)
		{
			fixedBaseDesignInput_0.Combos.Add(fixedBaseComboForce_0);
		}
		FixedBaseConnectionItem fixedBaseConnectionItem = new FixedBaseConnectionItem
		{
			ConnectionId = (Items.Count + 1).ToString(),
			ColumnName = fixedBaseDesignInput_0.ColumnName,
			Story = fixedBaseDesignInput_0.Story,
			Input = fixedBaseDesignInput_0,
			CurrentForce = fixedBaseComboForce_0
		};
		if (fixedBaseConnectionItem.AllCombos.Count == 0)
		{
			fixedBaseConnectionItem.AllCombos.Add(fixedBaseComboForce_0);
		}
		uh0xIBWa4ee(fixedBaseConnectionItem);
		Items.Add(fixedBaseConnectionItem);
		SelectedItem = fixedBaseConnectionItem;
		CpMxIDR2GOf(fixedBaseConnectionItem);
		Status = "Đã thêm chân cột " + fixedBaseConnectionItem.ColumnName + " vào danh sách kiểm toán.";
	}

	public void uorxIZQAoIy()
	{
		if (SelectedItem != null)
		{
			FixedBaseConnectionItem selectedItem = SelectedItem;
			WPjxIGK7kWt(selectedItem);
			Items.Remove(selectedItem);
			SelectedItem = Items.FirstOrDefault();
			Status = "Đã xóa liên kết " + selectedItem.ColumnName + ".";
		}
	}

	public void FqBxIPLShDd(FixedBaseDesignInput fixedBaseDesignInput_0 = null)
	{
		if (fF0xI5VBcnA)
		{
			return;
		}
		fixedBaseDesignInput_0 = fixedBaseDesignInput_0 ?? SelectedItem?.Input;
		if (fixedBaseDesignInput_0 == null || Items.Count <= 1)
		{
			return;
		}
		fF0xI5VBcnA = true;
		try
		{
			foreach (FixedBaseConnectionItem item in Items)
			{
				if (item.Input != fixedBaseDesignInput_0)
				{
					B6GxIhglDTS(fixedBaseDesignInput_0, item.Input);
					CpMxIDR2GOf(item);
				}
			}
			Status = $"Đã đồng bộ thiết lập liên kết từ {fixedBaseDesignInput_0.ColumnName} cho toàn bộ {Items.Count} chân cột.";
		}
		finally
		{
			fF0xI5VBcnA = false;
			yuixIuQIYfs?.Invoke();
		}
	}

	public void Calculate(bool all)
	{
		if (all)
		{
			j6HxIJUZAPD();
		}
		else
		{
			zSrxIRyDBgm();
		}
	}

	public void zSrxIRyDBgm()
	{
		if (SelectedItem != null)
		{
			CpMxIDR2GOf(SelectedItem);
			yuixIuQIYfs?.Invoke();
		}
	}

	public void j6HxIJUZAPD()
	{
		foreach (FixedBaseConnectionItem item in Items)
		{
			CpMxIDR2GOf(item);
		}
		yuixIuQIYfs?.Invoke();
		Status = $"Đã hoàn tất kiểm toán toàn bộ {Items.Count} chân cột.";
	}

	public void CpMxIDR2GOf(FixedBaseConnectionItem fixedBaseConnectionItem_1)
	{
		if (fixedBaseConnectionItem_1?.Input == null)
		{
			return;
		}
		ObservableCollection<FixedBaseComboForce> observableCollection = ((fixedBaseConnectionItem_1.Input.Combos.Count <= 0) ? fixedBaseConnectionItem_1.AllCombos : fixedBaseConnectionItem_1.Input.Combos);
		if (observableCollection.Count == 0 && fixedBaseConnectionItem_1.CurrentForce != null)
		{
			observableCollection.Add(fixedBaseConnectionItem_1.CurrentForce);
		}
		if (observableCollection.Count == 0)
		{
			return;
		}
		FixedBaseDesignResult fixedBaseDesignResult = null;
		FixedBaseComboForce force = fixedBaseConnectionItem_1.CurrentForce ?? observableCollection.FirstOrDefault();
		double num = -1.0;
		List<FixedBaseComboResult> list = new List<FixedBaseComboResult>();
		foreach (FixedBaseComboForce item in observableCollection)
		{
			FixedBaseDesignResult fixedBaseDesignResult2 = FixedBaseCalculator.Calculate(fixedBaseConnectionItem_1.Input, item);
			FixedBaseComboResult fixedBaseComboResult = FixedBaseCalculator.J4UxIxkSuC7(fixedBaseConnectionItem_1.Input, item);
			if (fixedBaseComboResult != null)
			{
				list.Add(fixedBaseComboResult);
			}
			if (fixedBaseDesignResult2.OverallRatio > num)
			{
				num = fixedBaseDesignResult2.OverallRatio;
				fixedBaseDesignResult = fixedBaseDesignResult2;
				force = item;
			}
		}
		if (fixedBaseDesignResult == null)
		{
			fixedBaseDesignResult = FixedBaseCalculator.Calculate(fixedBaseConnectionItem_1.Input, force);
		}
		fixedBaseDesignResult.ComboResults.Clear();
		foreach (FixedBaseComboResult item2 in list)
		{
			fixedBaseDesignResult.ComboResults.Add(item2);
		}
		fixedBaseConnectionItem_1.Output = fixedBaseDesignResult;
		QKBxIw7DQ05("Output");
	}

	private void gwXxIbPpZHK(object sender, PropertyChangedEventArgs e)
	{
		if (!fF0xI5VBcnA && sender is FixedBaseDesignInput fixedBaseDesignInput_)
		{
			if (STexI8MCX75 && C5xxIQdm5nV.Contains(e.PropertyName))
			{
				FqBxIPLShDd(fixedBaseDesignInput_);
			}
			else
			{
				zSrxIRyDBgm();
			}
		}
	}

	private void piSxIvs0xfL(object sender, PropertyChangedEventArgs e)
	{
		if (!fF0xI5VBcnA)
		{
			zSrxIRyDBgm();
		}
	}

	private void uh0xIBWa4ee(FixedBaseConnectionItem fixedBaseConnectionItem_1)
	{
		if (fixedBaseConnectionItem_1?.Input != null)
		{
			fixedBaseConnectionItem_1.Input.PropertyChanged += gwXxIbPpZHK;
		}
		if (fixedBaseConnectionItem_1?.CurrentForce != null)
		{
			fixedBaseConnectionItem_1.CurrentForce.PropertyChanged += piSxIvs0xfL;
		}
		if (fixedBaseConnectionItem_1?.AllCombos == null)
		{
			return;
		}
		foreach (FixedBaseComboForce allCombo in fixedBaseConnectionItem_1.AllCombos)
		{
			allCombo.PropertyChanged += piSxIvs0xfL;
		}
	}

	private void WPjxIGK7kWt(FixedBaseConnectionItem fixedBaseConnectionItem_1)
	{
		if (fixedBaseConnectionItem_1?.Input != null)
		{
			fixedBaseConnectionItem_1.Input.PropertyChanged -= gwXxIbPpZHK;
		}
		if (fixedBaseConnectionItem_1?.CurrentForce != null)
		{
			fixedBaseConnectionItem_1.CurrentForce.PropertyChanged -= piSxIvs0xfL;
		}
		if (fixedBaseConnectionItem_1?.AllCombos == null)
		{
			return;
		}
		foreach (FixedBaseComboForce allCombo in fixedBaseConnectionItem_1.AllCombos)
		{
			allCombo.PropertyChanged -= piSxIvs0xfL;
		}
	}

	private static void B6GxIhglDTS(FixedBaseDesignInput fixedBaseDesignInput_0, FixedBaseDesignInput fixedBaseDesignInput_1)
	{
		if (fixedBaseDesignInput_0 != null && fixedBaseDesignInput_1 != null)
		{
			fixedBaseDesignInput_1.PlateLengthMm = fixedBaseDesignInput_0.PlateLengthMm;
			fixedBaseDesignInput_1.PlateWidthMm = fixedBaseDesignInput_0.PlateWidthMm;
			fixedBaseDesignInput_1.PlateThicknessMm = fixedBaseDesignInput_0.PlateThicknessMm;
			fixedBaseDesignInput_1.IsEndMilled = fixedBaseDesignInput_0.IsEndMilled;
			fixedBaseDesignInput_1.GroutThicknessMm = fixedBaseDesignInput_0.GroutThicknessMm;
			fixedBaseDesignInput_1.ForceOffsetZMm = fixedBaseDesignInput_0.ForceOffsetZMm;
			fixedBaseDesignInput_1.HasWebStiffener = fixedBaseDesignInput_0.HasWebStiffener;
			fixedBaseDesignInput_1.WebStiffenerCount = fixedBaseDesignInput_0.WebStiffenerCount;
			fixedBaseDesignInput_1.WebStiffenerSpacingMm = fixedBaseDesignInput_0.WebStiffenerSpacingMm;
			fixedBaseDesignInput_1.WebStiffenerThicknessMm = fixedBaseDesignInput_0.WebStiffenerThicknessMm;
			fixedBaseDesignInput_1.WebStiffenerHeightMm = fixedBaseDesignInput_0.WebStiffenerHeightMm;
			fixedBaseDesignInput_1.WebStiffenerWidthMm = fixedBaseDesignInput_0.WebStiffenerWidthMm;
			fixedBaseDesignInput_1.HasFlangeStiffener = fixedBaseDesignInput_0.HasFlangeStiffener;
			fixedBaseDesignInput_1.FlangeStiffenerCount = fixedBaseDesignInput_0.FlangeStiffenerCount;
			fixedBaseDesignInput_1.FlangeStiffenerSpacingMm = fixedBaseDesignInput_0.FlangeStiffenerSpacingMm;
			fixedBaseDesignInput_1.FlangeStiffenerThicknessMm = fixedBaseDesignInput_0.FlangeStiffenerThicknessMm;
			fixedBaseDesignInput_1.FlangeStiffenerHeightMm = fixedBaseDesignInput_0.FlangeStiffenerHeightMm;
			fixedBaseDesignInput_1.FlangeStiffenerWidthMm = fixedBaseDesignInput_0.FlangeStiffenerWidthMm;
			fixedBaseDesignInput_1.FlangeStiffenerWeldSizeMm = fixedBaseDesignInput_0.FlangeStiffenerWeldSizeMm;
			fixedBaseDesignInput_1.AnchorType = fixedBaseDesignInput_0.AnchorType;
			fixedBaseDesignInput_1.BoltSizeName = fixedBaseDesignInput_0.BoltSizeName;
			fixedBaseDesignInput_1.BoltDiameterMm = fixedBaseDesignInput_0.BoltDiameterMm;
			fixedBaseDesignInput_1.BoltAsaMm2 = fixedBaseDesignInput_0.BoltAsaMm2;
			fixedBaseDesignInput_1.AnchorSteelName = fixedBaseDesignInput_0.AnchorSteelName;
			fixedBaseDesignInput_1.AnchorFyMpa = fixedBaseDesignInput_0.AnchorFyMpa;
			fixedBaseDesignInput_1.BoltCountPerSide = fixedBaseDesignInput_0.BoltCountPerSide;
			fixedBaseDesignInput_1.BoltRowCountPerSide = fixedBaseDesignInput_0.BoltRowCountPerSide;
			fixedBaseDesignInput_1.BoltRow1OffsetMm = fixedBaseDesignInput_0.BoltRow1OffsetMm;
			fixedBaseDesignInput_1.BoltRow2OffsetMm = fixedBaseDesignInput_0.BoltRow2OffsetMm;
			fixedBaseDesignInput_1.BoltSpacingTransverseMm = fixedBaseDesignInput_0.BoltSpacingTransverseMm;
			fixedBaseDesignInput_1.BoltHoleDiameterMm = fixedBaseDesignInput_0.BoltHoleDiameterMm;
			fixedBaseDesignInput_1.EmbedmentDepthMm = fixedBaseDesignInput_0.EmbedmentDepthMm;
			fixedBaseDesignInput_1.FoundationEdgeDistanceMm = fixedBaseDesignInput_0.FoundationEdgeDistanceMm;
			fixedBaseDesignInput_1.HasWasherPlate = fixedBaseDesignInput_0.HasWasherPlate;
			fixedBaseDesignInput_1.WasherPlateThicknessMm = fixedBaseDesignInput_0.WasherPlateThicknessMm;
			fixedBaseDesignInput_1.LoadNature = fixedBaseDesignInput_0.LoadNature;
			fixedBaseDesignInput_1.LoadCyclesMillions = fixedBaseDesignInput_0.LoadCyclesMillions;
			fixedBaseDesignInput_1.HasShearKey = fixedBaseDesignInput_0.HasShearKey;
			fixedBaseDesignInput_1.ShearKeyDirection = fixedBaseDesignInput_0.ShearKeyDirection;
			fixedBaseDesignInput_1.ShearKeyWidthMm = fixedBaseDesignInput_0.ShearKeyWidthMm;
			fixedBaseDesignInput_1.ShearKeyThicknessMm = fixedBaseDesignInput_0.ShearKeyThicknessMm;
			fixedBaseDesignInput_1.ShearKeyDepthMm = fixedBaseDesignInput_0.ShearKeyDepthMm;
			fixedBaseDesignInput_1.ShearKeyWeldSizeMm = fixedBaseDesignInput_0.ShearKeyWeldSizeMm;
			fixedBaseDesignInput_1.ShearKeyIgnoreFriction = fixedBaseDesignInput_0.ShearKeyIgnoreFriction;
			fixedBaseDesignInput_1.WeldMethod = fixedBaseDesignInput_0.WeldMethod;
			fixedBaseDesignInput_1.WeldRodName = fixedBaseDesignInput_0.WeldRodName;
			fixedBaseDesignInput_1.FwunMpa = fixedBaseDesignInput_0.FwunMpa;
			fixedBaseDesignInput_1.WeldSizeFlangeMm = fixedBaseDesignInput_0.WeldSizeFlangeMm;
			fixedBaseDesignInput_1.WeldSizeWebMm = fixedBaseDesignInput_0.WeldSizeWebMm;
			fixedBaseDesignInput_1.WeldSizeStiffenerMm = fixedBaseDesignInput_0.WeldSizeStiffenerMm;
			fixedBaseDesignInput_1.MaterialPresetName = fixedBaseDesignInput_0.MaterialPresetName;
			fixedBaseDesignInput_1.FyMpa = fixedBaseDesignInput_0.FyMpa;
			fixedBaseDesignInput_1.FuMpa = fixedBaseDesignInput_0.FuMpa;
			fixedBaseDesignInput_1.GammaM = fixedBaseDesignInput_0.GammaM;
			fixedBaseDesignInput_1.GammaCColumn = fixedBaseDesignInput_0.GammaCColumn;
			fixedBaseDesignInput_1.ConcreteName = fixedBaseDesignInput_0.ConcreteName;
			fixedBaseDesignInput_1.RbMpa = fixedBaseDesignInput_0.RbMpa;
			fixedBaseDesignInput_1.RbtMpa = fixedBaseDesignInput_0.RbtMpa;
			fixedBaseDesignInput_1.PsiBearing = fixedBaseDesignInput_0.PsiBearing;
			fixedBaseDesignInput_1.RBlocMpa = fixedBaseDesignInput_0.RBlocMpa;
			fixedBaseDesignInput_1.FoundationWidthMm = fixedBaseDesignInput_0.FoundationWidthMm;
			fixedBaseDesignInput_1.FoundationLengthMm = fixedBaseDesignInput_0.FoundationLengthMm;
		}
	}

	public void Dispose()
	{
		foreach (FixedBaseConnectionItem item in Items)
		{
			WPjxIGK7kWt(item);
		}
		Items.Clear();
	}

	private void QKBxIw7DQ05([CallerMemberName] string propName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	static FixedBaseDesignViewModel()
	{
		C5xxIQdm5nV = new HashSet<string>
		{
			"PlateLengthMm", "PlateWidthMm", "PlateThicknessMm", "IsEndMilled", "GroutThicknessMm", "ForceOffsetZMm", "HasWebStiffener", "WebStiffenerCount", "WebStiffenerSpacingMm", "WebStiffenerThicknessMm",
			"WebStiffenerHeightMm", "WebStiffenerWidthMm", "HasFlangeStiffener", "FlangeStiffenerCount", "FlangeStiffenerSpacingMm", "FlangeStiffenerThicknessMm", "FlangeStiffenerHeightMm", "FlangeStiffenerWidthMm", "FlangeStiffenerWeldSizeMm", "AnchorType",
			"BoltSizeName", "BoltDiameterMm", "BoltAsaMm2", "AnchorSteelName", "AnchorFyMpa", "BoltCountPerSide", "BoltRowCountPerSide", "BoltRow1OffsetMm", "BoltRow2OffsetMm", "BoltSpacingTransverseMm",
			"BoltHoleDiameterMm", "EmbedmentDepthMm", "FoundationEdgeDistanceMm", "HasWasherPlate", "WasherPlateThicknessMm", "LoadNature", "LoadCyclesMillions", "HasShearKey", "ShearKeyDirection", "ShearKeyWidthMm",
			"ShearKeyThicknessMm", "ShearKeyDepthMm", "ShearKeyWeldSizeMm", "ShearKeyIgnoreFriction", "WeldMethod", "WeldRodName", "FwunMpa", "WeldSizeFlangeMm", "WeldSizeWebMm", "WeldSizeStiffenerMm",
			"MaterialPresetName", "FyMpa", "FuMpa", "GammaM", "GammaCColumn", "ConcreteName", "RbMpa", "RbtMpa", "PsiBearing", "RBlocMpa",
			"FoundationWidthMm", "FoundationLengthMm"
		};
	}

	internal static bool k9ODcR6jZZQDarC2Gt2t()
	{
		return tcR1IY6j3PZxmrCFvI31 == null;
	}
}
