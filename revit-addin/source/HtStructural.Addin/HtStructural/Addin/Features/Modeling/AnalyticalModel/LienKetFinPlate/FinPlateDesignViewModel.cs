using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetFinPlate;

public sealed class FinPlateDesignViewModel : FinPlateObservableBase
{
	[CompilerGenerated]
	private readonly ObservableCollection<FinPlateConnectionItem> dMLxBvvbeFo = new ObservableCollection<FinPlateConnectionItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<FinPlateEtabsComboItem> KAexBBG7PxG = new ObservableCollection<FinPlateEtabsComboItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<FinPlateInputGroup> wSlxBGSdsGk = new ObservableCollection<FinPlateInputGroup>();

	[CompilerGenerated]
	private readonly ObservableCollection<FinPlateCheckItem> Ip3xBhKVM3D = new ObservableCollection<FinPlateCheckItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<FinPlateComboResult> BIkxBwYN4mO = new ObservableCollection<FinPlateComboResult>();

	[CompilerGenerated]
	private readonly ObservableCollection<FinPlateBoltResult> A6exBQQO8Bp = new ObservableCollection<FinPlateBoltResult>();

	[CompilerGenerated]
	private readonly ObservableCollection<FinPlateBoltPreset> zIVxB62T1KJ = new ObservableCollection<FinPlateBoltPreset>();

	[CompilerGenerated]
	private readonly ObservableCollection<FinPlateSteelGradePreset> wLyxBrrA3fK = new ObservableCollection<FinPlateSteelGradePreset>();

	[CompilerGenerated]
	private readonly ObservableCollection<FinPlateWeldPreset> vKoxBXFLoFd = new ObservableCollection<FinPlateWeldPreset>();

	private FinPlateConnectionItem d59xB0kEceJ;

	private FinPlateComboResult NXexB2h1Fv5;

	private string ywSxBfWJKM2 = "Sẵn sàng. Phạm vi: bản chữ nhật, I/H vuông góc, tải trong mặt phẳng.";

	private bool XijxBI0OcYO = true;

	private bool Q2kxBy13IOF;

	[CompilerGenerated]
	private Action XlIxBSRJUw0;

	private static object R5ncfD693IctbjTDW7iv;

	public ObservableCollection<FinPlateConnectionItem> Items
	{
		[CompilerGenerated]
		get
		{
			return dMLxBvvbeFo;
		}
	}

	public ObservableCollection<FinPlateEtabsComboItem> EtabsCombos
	{
		[CompilerGenerated]
		get
		{
			return KAexBBG7PxG;
		}
	}

	public ObservableCollection<FinPlateInputGroup> Groups
	{
		[CompilerGenerated]
		get
		{
			return wSlxBGSdsGk;
		}
	}

	public ObservableCollection<FinPlateCheckItem> Checks
	{
		[CompilerGenerated]
		get
		{
			return Ip3xBhKVM3D;
		}
	}

	public ObservableCollection<FinPlateComboResult> ComboResults
	{
		[CompilerGenerated]
		get
		{
			return BIkxBwYN4mO;
		}
	}

	public ObservableCollection<FinPlateBoltResult> BoltResults
	{
		[CompilerGenerated]
		get
		{
			return A6exBQQO8Bp;
		}
	}

	public ObservableCollection<FinPlateBoltPreset> BoltPresets
	{
		[CompilerGenerated]
		get
		{
			return zIVxB62T1KJ;
		}
	}

	public ObservableCollection<FinPlateSteelGradePreset> SteelGradePresets
	{
		[CompilerGenerated]
		get
		{
			return wLyxBrrA3fK;
		}
	}

	public ObservableCollection<FinPlateWeldPreset> WeldPresets
	{
		[CompilerGenerated]
		get
		{
			return vKoxBXFLoFd;
		}
	}

	public bool AutoSyncSettings
	{
		get
		{
			return XijxBI0OcYO;
		}
		set
		{
			XijxBI0OcYO = value;
			l8bxbmtgAMW("AutoSyncSettings");
		}
	}

	public string Status
	{
		get
		{
			return ywSxBfWJKM2;
		}
		set
		{
			ywSxBfWJKM2 = value;
			l8bxbmtgAMW("Status");
		}
	}

	public string Overall
	{
		get
		{
			FinPlateConnectionItem selected = Selected;
			object obj;
			if (selected == null)
			{
				obj = null;
			}
			else
			{
				obj = selected.State;
				if (obj != null)
				{
					goto IL_001c;
				}
			}
			obj = "Chưa có nút";
			goto IL_001c;
			IL_001c:
			return (string)obj;
		}
	}

	public string MaxRatio
	{
		get
		{
			FinPlateConnectionItem selected = Selected;
			object obj;
			if (selected != null)
			{
				obj = selected.Ratio;
				if (obj != null)
				{
					goto IL_001e;
				}
			}
			else
			{
				obj = null;
			}
			obj = "—";
			goto IL_001e;
			IL_001e:
			return (string)obj;
		}
	}

	public string FullExplanationText
	{
		get
		{
			FinPlateConnectionItem selected = Selected;
			object obj;
			if (selected == null)
			{
				obj = null;
			}
			else
			{
				FinPlateDesignResult result = selected.Result;
				if (result == null)
				{
					obj = null;
				}
				else
				{
					obj = result.FullExplanationText;
					if (obj != null)
					{
						goto IL_0027;
					}
				}
			}
			obj = "";
			goto IL_0027;
			IL_0027:
			return (string)obj;
		}
	}

	public FinPlateConnectionItem Selected
	{
		get
		{
			return d59xB0kEceJ;
		}
		set
		{
			d59xB0kEceJ = value;
			l8bxbmtgAMW("Selected");
			l8bxbmtgAMW("Input");
			l8bxbmtgAMW("Loads");
			l8bxbmtgAMW("SelectedBoltPreset");
			l8bxbmtgAMW("SelectedSteelGradePreset");
			l8bxbmtgAMW("SelectedWeldPreset");
			u86xBjKLcZZ();
			XDMxBciG2YC();
		}
	}

	public FinPlateInput Input => Selected?.Input;

	public ObservableCollection<FinPlateCombo> Loads => Selected?.Combos;

	public FinPlateBoltPreset SelectedBoltPreset
	{
		get
		{
			return BoltPresets.FirstOrDefault((FinPlateBoltPreset finPlateBoltPreset_0) => finPlateBoltPreset_0.Key == Input?.BoltPreset) ?? BoltPresets.FirstOrDefault();
		}
		set
		{
			if (value != null && Input != null && Input.BoltPreset != value.Key)
			{
				k8FxBUQ3iJr(value);
			}
		}
	}

	public FinPlateSteelGradePreset SelectedSteelGradePreset
	{
		get
		{
			return SteelGradePresets.FirstOrDefault((FinPlateSteelGradePreset finPlateSteelGradePreset_0) => finPlateSteelGradePreset_0.Key == Input?.PlateSteelGrade) ?? SteelGradePresets.FirstOrDefault();
		}
		set
		{
			if (value != null && Input != null && Input.PlateSteelGrade != value.Key)
			{
				rlOxBLVPGMB(value);
			}
		}
	}

	public FinPlateWeldPreset SelectedWeldPreset
	{
		get
		{
			return WeldPresets.FirstOrDefault((FinPlateWeldPreset finPlateWeldPreset_0) => finPlateWeldPreset_0.Key == Input?.WeldRodGrade) ?? WeldPresets.FirstOrDefault();
		}
		set
		{
			if (value != null && Input != null && Input.WeldRodGrade != value.Key)
			{
				aiXxBCS3b9E(value);
			}
		}
	}

	public FinPlateComboResult SelectedCombo
	{
		get
		{
			return NXexB2h1Fv5;
		}
		set
		{
			NXexB2h1Fv5 = value;
			l8bxbmtgAMW("SelectedCombo");
			BoltResults.Clear();
			if (value != null)
			{
				foreach (FinPlateBoltResult bolt in value.Bolts)
				{
					BoltResults.Add(bolt);
				}
			}
			XlIxBSRJUw0?.Invoke();
		}
	}

	public event Action SceneChanged
	{
		[CompilerGenerated]
		add
		{
			Action action = XlIxBSRJUw0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref XlIxBSRJUw0, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = XlIxBSRJUw0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref XlIxBSRJUw0, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public FinPlateDesignViewModel()
	{
		CPUxBHDhKyb();
		Add();
	}

	private void CPUxBHDhKyb()
	{
		BoltPresets.Add(new FinPlateBoltPreset
		{
			Key = "M16-8.8",
			DisplayName = "M16 - Cấp 8.8 (fvb=332, fcb=513)",
			DiameterMm = 16.0,
			HoleDiameterMm = 18.0,
			NominalAreaMm2 = 201.0,
			ShearStrengthFvbMpa = 332.0,
			BearingFcbMpa = 513.0
		});
		BoltPresets.Add(new FinPlateBoltPreset
		{
			Key = "M20-8.8",
			DisplayName = "M20 - Cấp 8.8 (fvb=332, fcb=513)",
			DiameterMm = 20.0,
			HoleDiameterMm = 22.0,
			NominalAreaMm2 = 314.0,
			ShearStrengthFvbMpa = 332.0,
			BearingFcbMpa = 513.0
		});
		BoltPresets.Add(new FinPlateBoltPreset
		{
			Key = "M22-8.8",
			DisplayName = "M22 - Cấp 8.8 (fvb=332, fcb=513)",
			DiameterMm = 22.0,
			HoleDiameterMm = 24.0,
			NominalAreaMm2 = 380.0,
			ShearStrengthFvbMpa = 332.0,
			BearingFcbMpa = 513.0
		});
		BoltPresets.Add(new FinPlateBoltPreset
		{
			Key = "M24-8.8",
			DisplayName = "M24 - Cấp 8.8 (fvb=332, fcb=513)",
			DiameterMm = 24.0,
			HoleDiameterMm = 26.0,
			NominalAreaMm2 = 452.0,
			ShearStrengthFvbMpa = 332.0,
			BearingFcbMpa = 513.0
		});
		BoltPresets.Add(new FinPlateBoltPreset
		{
			Key = "M16-5.6",
			DisplayName = "M16 - Cấp 5.6 (fvb=210, fcb=420)",
			DiameterMm = 16.0,
			HoleDiameterMm = 18.0,
			NominalAreaMm2 = 201.0,
			ShearStrengthFvbMpa = 210.0,
			BearingFcbMpa = 420.0
		});
		BoltPresets.Add(new FinPlateBoltPreset
		{
			Key = "M20-5.6",
			DisplayName = "M20 - Cấp 5.6 (fvb=210, fcb=420)",
			DiameterMm = 20.0,
			HoleDiameterMm = 22.0,
			NominalAreaMm2 = 314.0,
			ShearStrengthFvbMpa = 210.0,
			BearingFcbMpa = 420.0
		});
		BoltPresets.Add(new FinPlateBoltPreset
		{
			Key = "M22-5.6",
			DisplayName = "M22 - Cấp 5.6 (fvb=210, fcb=420)",
			DiameterMm = 22.0,
			HoleDiameterMm = 24.0,
			NominalAreaMm2 = 380.0,
			ShearStrengthFvbMpa = 210.0,
			BearingFcbMpa = 420.0
		});
		BoltPresets.Add(new FinPlateBoltPreset
		{
			Key = "M24-5.6",
			DisplayName = "M24 - Cấp 5.6 (fvb=210, fcb=420)",
			DiameterMm = 24.0,
			HoleDiameterMm = 26.0,
			NominalAreaMm2 = 452.0,
			ShearStrengthFvbMpa = 210.0,
			BearingFcbMpa = 420.0
		});
		BoltPresets.Add(new FinPlateBoltPreset
		{
			Key = "M16-4.6",
			DisplayName = "M16 - Cấp 4.6 (fvb=170, fcb=370)",
			DiameterMm = 16.0,
			HoleDiameterMm = 18.0,
			NominalAreaMm2 = 201.0,
			ShearStrengthFvbMpa = 170.0,
			BearingFcbMpa = 370.0
		});
		BoltPresets.Add(new FinPlateBoltPreset
		{
			Key = "M20-4.6",
			DisplayName = "M20 - Cấp 4.6 (fvb=170, fcb=370)",
			DiameterMm = 20.0,
			HoleDiameterMm = 22.0,
			NominalAreaMm2 = 314.0,
			ShearStrengthFvbMpa = 170.0,
			BearingFcbMpa = 370.0
		});
		BoltPresets.Add(new FinPlateBoltPreset
		{
			Key = "M22-4.6",
			DisplayName = "M22 - Cấp 4.6 (fvb=170, fcb=370)",
			DiameterMm = 22.0,
			HoleDiameterMm = 24.0,
			NominalAreaMm2 = 380.0,
			ShearStrengthFvbMpa = 170.0,
			BearingFcbMpa = 370.0
		});
		BoltPresets.Add(new FinPlateBoltPreset
		{
			Key = "M24-4.6",
			DisplayName = "M24 - Cấp 4.6 (fvb=170, fcb=370)",
			DiameterMm = 24.0,
			HoleDiameterMm = 26.0,
			NominalAreaMm2 = 452.0,
			ShearStrengthFvbMpa = 170.0,
			BearingFcbMpa = 370.0
		});
		BoltPresets.Add(new FinPlateBoltPreset
		{
			Key = "M16-10.9",
			DisplayName = "M16 - Cấp 10.9 (fvb=400, fcb=600)",
			DiameterMm = 16.0,
			HoleDiameterMm = 18.0,
			NominalAreaMm2 = 201.0,
			ShearStrengthFvbMpa = 400.0,
			BearingFcbMpa = 600.0
		});
		BoltPresets.Add(new FinPlateBoltPreset
		{
			Key = "M20-10.9",
			DisplayName = "M20 - Cấp 10.9 (fvb=400, fcb=600)",
			DiameterMm = 20.0,
			HoleDiameterMm = 22.0,
			NominalAreaMm2 = 314.0,
			ShearStrengthFvbMpa = 400.0,
			BearingFcbMpa = 600.0
		});
		SteelGradePresets.Add(new FinPlateSteelGradePreset
		{
			Key = "SS400",
			DisplayName = "SS400 (fy=235, fu=380, fcb=513)",
			YieldFyMpa = 235.0,
			TensileFuMpa = 380.0,
			BearingFcbMpa = 513.0
		});
		SteelGradePresets.Add(new FinPlateSteelGradePreset
		{
			Key = "Q235",
			DisplayName = "Q235 (fy=235, fu=370, fcb=500)",
			YieldFyMpa = 235.0,
			TensileFuMpa = 370.0,
			BearingFcbMpa = 500.0
		});
		SteelGradePresets.Add(new FinPlateSteelGradePreset
		{
			Key = "Q345",
			DisplayName = "Q345 (fy=345, fu=490, fcb=660)",
			YieldFyMpa = 345.0,
			TensileFuMpa = 490.0,
			BearingFcbMpa = 660.0
		});
		SteelGradePresets.Add(new FinPlateSteelGradePreset
		{
			Key = "A36",
			DisplayName = "ASTM A36 (fy=250, fu=400, fcb=540)",
			YieldFyMpa = 250.0,
			TensileFuMpa = 400.0,
			BearingFcbMpa = 540.0
		});
		WeldPresets.Add(new FinPlateWeldPreset
		{
			Key = "N42",
			DisplayName = "N42 (fwf=180 MPa)",
			DesignStrengthFwfMpa = 180.0
		});
		WeldPresets.Add(new FinPlateWeldPreset
		{
			Key = "N46",
			DisplayName = "N46 (fwf=200 MPa)",
			DesignStrengthFwfMpa = 200.0
		});
		WeldPresets.Add(new FinPlateWeldPreset
		{
			Key = "N50",
			DisplayName = "N50 (fwf=215 MPa)",
			DesignStrengthFwfMpa = 215.0
		});
		WeldPresets.Add(new FinPlateWeldPreset
		{
			Key = "E70XX",
			DisplayName = "AWS E70XX (fwf=215 MPa)",
			DesignStrengthFwfMpa = 215.0
		});
	}

	public void k8FxBUQ3iJr(FinPlateBoltPreset finPlateBoltPreset_0)
	{
		if (finPlateBoltPreset_0 != null && Input != null)
		{
			Input.BoltPreset = finPlateBoltPreset_0.Key;
			Input.BoltD = finPlateBoltPreset_0.DiameterMm;
			Input.HoleD = finPlateBoltPreset_0.HoleDiameterMm;
			Input.BoltArea = finPlateBoltPreset_0.NominalAreaMm2;
			Input.BoltFv = finPlateBoltPreset_0.ShearStrengthFvbMpa;
			l8bxbmtgAMW("SelectedBoltPreset");
			w1MxBmgsE4f();
		}
	}

	public void rlOxBLVPGMB(FinPlateSteelGradePreset finPlateSteelGradePreset_0)
	{
		if (finPlateSteelGradePreset_0 != null && Input != null)
		{
			Input.PlateSteelGrade = finPlateSteelGradePreset_0.Key;
			Input.PlateFy = finPlateSteelGradePreset_0.YieldFyMpa;
			Input.PlateFu = finPlateSteelGradePreset_0.TensileFuMpa;
			Input.PlateFcb = finPlateSteelGradePreset_0.BearingFcbMpa;
			l8bxbmtgAMW("SelectedSteelGradePreset");
			w1MxBmgsE4f();
		}
	}

	public void aiXxBCS3b9E(FinPlateWeldPreset finPlateWeldPreset_0)
	{
		if (finPlateWeldPreset_0 != null && Input != null)
		{
			Input.WeldRodGrade = finPlateWeldPreset_0.Key;
			Input.WeldF = finPlateWeldPreset_0.DesignStrengthFwfMpa;
			l8bxbmtgAMW("SelectedWeldPreset");
			w1MxBmgsE4f();
		}
	}

	public void UxuxBivl2LV()
	{
		if (Input != null)
		{
			double num = Input.SecondaryH - 2.0 * (Input.SecondaryTf + Input.SecondaryR);
			double num2 = Math.Max(100.0, Math.Floor((num - 20.0) / 10.0) * 10.0);
			Input.PlateH = num2;
			Input.WeldL = Math.Max(50.0, num2 - 10.0);
			Status = $"Đã tự động tính chiều cao bản mã: h={num2} mm (lọt bụng dầm phụ {num:0.#} mm).";
			w1MxBmgsE4f();
		}
	}

	public void fjvxBeTg7Zx()
	{
		if (Input != null)
		{
			double num = Input.PlateH - 2.0 * Input.EdgeTop;
			if (num < 70.0)
			{
				Input.Rows = 2;
				Input.Pitch = Math.Max(50.0, num);
				Status = "Chiều cao bản mã nhỏ, bố trí 2 hàng bu lông tối thiểu.";
			}
			else
			{
				int num2 = Math.Max(2, (int)Math.Floor(num / 70.0) + 1);
				double num3 = Math.Round(num / (double)(num2 - 1), 0);
				Input.Rows = num2;
				Input.Pitch = num3;
				Status = $"Đã bố trí {num2} hàng bu lông với bước p={num3} mm.";
			}
			w1MxBmgsE4f();
		}
	}

	public void p27xBltBN7h(FinPlateInput finPlateInput_0 = null)
	{
		finPlateInput_0 = finPlateInput_0 ?? Input;
		if (finPlateInput_0 == null || Q2kxBy13IOF)
		{
			return;
		}
		Q2kxBy13IOF = true;
		try
		{
			foreach (FinPlateConnectionItem item in Items)
			{
				if (item.Input != finPlateInput_0)
				{
					item.Input.ApplyConnectionSettingsFrom(finPlateInput_0);
					item.Dirty = true;
					try
					{
						item.Result = FinPlateCalculator.Calculate(item.Input, item.Combos);
						item.Dirty = false;
					}
					catch
					{
						item.Dirty = true;
					}
					item.Refresh();
				}
			}
			Status = "Đã đồng bộ thiết lập liên kết cho tất cả các nút.";
		}
		finally
		{
			Q2kxBy13IOF = false;
		}
	}

	public void Add(FinPlateInput input = null, IEnumerable<FinPlateCombo> combos = null)
	{
		string fZbbRgnOm4w;
		for (fZbbRgnOm4w = "FP" + (Items.Count + 1).ToString("00"); Items.Any((FinPlateConnectionItem x) => x.Id == fZbbRgnOm4w); fZbbRgnOm4w += "A")
		{
		}
		FinPlateConnectionItem finPlateConnectionItem2 = new FinPlateConnectionItem
		{
			Input = (input ?? new FinPlateInput
			{
				ConnectionId = fZbbRgnOm4w
			})
		};
		O71xBMheihH(finPlateConnectionItem2);
		foreach (FinPlateCombo item in combos ?? new FinPlateCombo[1]
		{
			new FinPlateCombo()
		})
		{
			finPlateConnectionItem2.Combos.Add(item);
		}
		Items.Add(finPlateConnectionItem2);
		Selected = finPlateConnectionItem2;
		OfwxBNUCePg();
	}

	private void O71xBMheihH(FinPlateConnectionItem finPlateConnectionItem_1)
	{
		finPlateConnectionItem_1.Combos.CollectionChanged += (object? sender, NotifyCollectionChangedEventArgs e) =>
		{
			if (e.OldItems != null)
			{
				foreach (FinPlateCombo oldItem in e.OldItems)
				{
					oldItem.PropertyChanged -= eBwxB9oosLM;
				}
			}
			if (e.NewItems != null)
			{
				foreach (FinPlateCombo newItem in e.NewItems)
				{
					newItem.PropertyChanged += eBwxB9oosLM;
				}
			}
			sC1xBxkjFBf(finPlateConnectionItem_1);
		};
	}

	private void eBwxB9oosLM(object sender, PropertyChangedEventArgs e)
	{
		foreach (FinPlateConnectionItem item in Items.Where((FinPlateConnectionItem x) => x.Combos.Contains((FinPlateCombo)sender)))
		{
			sC1xBxkjFBf(item);
		}
	}

	public void sC1xBxkjFBf(FinPlateConnectionItem finPlateConnectionItem_1 = null)
	{
		finPlateConnectionItem_1 = finPlateConnectionItem_1 ?? Selected;
		if (finPlateConnectionItem_1 == null)
		{
			return;
		}
		finPlateConnectionItem_1.Dirty = true;
		finPlateConnectionItem_1.Refresh();
		if (finPlateConnectionItem_1 == Selected)
		{
			if (AutoSyncSettings && !Q2kxBy13IOF)
			{
				p27xBltBN7h(finPlateConnectionItem_1.Input);
			}
			OfwxBNUCePg();
		}
	}

	public void w1MxBmgsE4f()
	{
		u86xBjKLcZZ();
		l8bxbmtgAMW("Input");
		l8bxbmtgAMW("SelectedBoltPreset");
		l8bxbmtgAMW("SelectedSteelGradePreset");
		l8bxbmtgAMW("SelectedWeldPreset");
		sC1xBxkjFBf();
	}

	private void u86xBjKLcZZ()
	{
		Groups.Clear();
		if (Input == null)
		{
			return;
		}
		foreach (var item in from p in typeof(FinPlateInput).GetProperties()
			select new
			{
				P = p,
				A = p.GetCustomAttribute<FinPlateInputFieldAttribute>()
			} into x
			where x.A != null
			group x by x.A.Group)
		{
			Groups.Add(new FinPlateInputGroup
			{
				Name = item.Key,
				Fields = item.Select(anon => new FinPlateInputField(Input, anon.P, anon.A.Label, () =>
				{
					sC1xBxkjFBf();
				})).ToList()
			});
		}
	}

	public void OfwxBNUCePg()
	{
		if (Selected == null || Selected.Input == null)
		{
			return;
		}
		try
		{
			Selected.Result = FinPlateCalculator.Calculate(Selected.Input, Selected.Combos);
			Selected.Dirty = false;
			Selected.Refresh();
			XDMxBciG2YC();
		}
		catch
		{
			Selected.Dirty = true;
			Selected.Refresh();
		}
	}

	public void Calculate(bool all)
	{
		if (!Groups.SelectMany((FinPlateInputGroup g) => g.Fields).Any((FinPlateInputField f) => f.Error.Length > 0))
		{
			foreach (FinPlateConnectionItem item in (!all) ? new List<FinPlateConnectionItem> { Selected }.Where((FinPlateConnectionItem x) => x != null).ToList() : Items.ToList())
			{
				item.Result = FinPlateCalculator.Calculate(item.Input, item.Combos);
				item.Dirty = false;
				item.Refresh();
			}
			XDMxBciG2YC();
			Status = "Đã tính. " + Overall + ". Tỷ số là nhu cầu / sức chịu tải.";
			return;
		}
		throw new InvalidOperationException("Sửa các ô nhập không hợp lệ trước khi tính.");
	}

	private void XDMxBciG2YC()
	{
		Checks.Clear();
		ComboResults.Clear();
		SelectedCombo = null;
		if (Selected != null && !Selected.Dirty && Selected.Result != null)
		{
			foreach (FinPlateCheckItem check in Selected.Result.Checks)
			{
				Checks.Add(check);
			}
			foreach (FinPlateComboResult combo in Selected.Result.Combos)
			{
				ComboResults.Add(combo);
			}
			SelectedCombo = ComboResults.OrderByDescending((FinPlateComboResult c) => c.MaxRatio).FirstOrDefault();
		}
		l8bxbmtgAMW("Overall");
		l8bxbmtgAMW("MaxRatio");
		l8bxbmtgAMW("FullExplanationText");
		l8bxbmtgAMW("Selected");
		XlIxBSRJUw0?.Invoke();
	}

	public void u8txBTZ1c9N()
	{
		if (Selected != null)
		{
			Items.Remove(Selected);
			Selected = Items.FirstOrDefault();
		}
	}

	public void Save(string path)
	{
		if (Groups.SelectMany((FinPlateInputGroup g) => g.Fields).Any((FinPlateInputField f) => f.Error.Length > 0))
		{
			throw new InvalidOperationException("Sửa dữ liệu trước khi lưu.");
		}
		FinPlateSavedFile value = new FinPlateSavedFile
		{
			Items = Items.Select((FinPlateConnectionItem x) => new FinPlateSavedItem
			{
				Input = x.Input,
				Combos = x.Combos.ToList()
			}).ToList()
		};
		File.WriteAllText(path, JsonConvert.SerializeObject(value, Formatting.Indented), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		Status = "Đã lưu cấu hình: " + path;
	}

	public void Load(string path)
	{
		FinPlateSavedFile finPlateSavedFile = JsonConvert.DeserializeObject<FinPlateSavedFile>(File.ReadAllText(path));
		if (finPlateSavedFile == null || finPlateSavedFile.Version != 1 || finPlateSavedFile.Items == null || finPlateSavedFile.Items.Count > 1000 || finPlateSavedFile.Items.Any((FinPlateSavedItem x) => x.Input == null || x.Combos == null || x.Combos.Any((FinPlateCombo c) => c == null)))
		{
			throw new InvalidOperationException("Tệp cấu hình sai hoặc phiên bản chưa hỗ trợ.");
		}
		foreach (FinPlateSavedItem item in finPlateSavedFile.Items)
		{
			Add(item.Input, item.Combos);
		}
		Status = "Đã nhập thêm cấu hình; cần tính lại.";
	}

	public void XDFxB3r9YWn(string string_1)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("STT,Hạng mục kiểm tra,Căn cứ tiêu chuẩn,Công thức,Thế số,Tác dụng / Sức chịu tải (Sd ≤ Rd),Tỷ số,Đánh giá,Tổ hợp,Ghi chú");
		if (Selected?.Result != null)
		{
			foreach (FinPlateCheckItem check in Selected.Result.Checks)
			{
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(27, 10, stringBuilder2);
				handler.AppendFormatted(check.Stt);
				handler.AppendLiteral(",\"");
				handler.AppendFormatted(check.Title);
				handler.AppendLiteral("\",\"");
				handler.AppendFormatted(check.StandardClause);
				handler.AppendLiteral("\",\"");
				handler.AppendFormatted(check.Formula);
				handler.AppendLiteral("\",\"");
				handler.AppendFormatted(check.Substitution);
				handler.AppendLiteral("\",\"");
				handler.AppendFormatted(check.Comparison);
				handler.AppendLiteral("\",\"");
				handler.AppendFormatted(check.RatioText);
				handler.AppendLiteral("\",\"");
				handler.AppendFormatted(check.State);
				handler.AppendLiteral("\",\"");
				handler.AppendFormatted(check.Combo);
				handler.AppendLiteral("\",\"");
				handler.AppendFormatted(check.Note);
				handler.AppendLiteral("\"");
				stringBuilder2.AppendLine(ref handler);
			}
		}
		File.WriteAllText(string_1, stringBuilder.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
		Status = "Đã xuất bảng CSV: " + string_1;
	}

	public FinPlateDesignResult MYsxBZONh9c()
	{
		if (Selected == null || Selected.Dirty || Selected.Result == null)
		{
			throw new InvalidOperationException("Cần tính lại nút trước khi xuất thuyết minh.");
		}
		return Selected.Result;
	}

	[CompilerGenerated]
	private bool PZVxBPlyUJO(FinPlateBoltPreset finPlateBoltPreset_0)
	{
		return finPlateBoltPreset_0.Key == Input?.BoltPreset;
	}

	[CompilerGenerated]
	private bool S0BxBRkTpmq(FinPlateSteelGradePreset finPlateSteelGradePreset_0)
	{
		return finPlateSteelGradePreset_0.Key == Input?.PlateSteelGrade;
	}

	[CompilerGenerated]
	private bool Gt7xBJV2Pto(FinPlateWeldPreset finPlateWeldPreset_0)
	{
		return finPlateWeldPreset_0.Key == Input?.WeldRodGrade;
	}

	[CompilerGenerated]
	private FinPlateInputField rCVxBD8xSlP(dynamic _003C_003Ef__AnonymousType114_0)
	{
		return new FinPlateInputField(Input, (PropertyInfo)_003C_003Ef__AnonymousType114_0.P, (string)_003C_003Ef__AnonymousType114_0.A.Label, (Action)(() =>
		{
			sC1xBxkjFBf();
		}));
	}

	[CompilerGenerated]
	private void IG8xBbQhSIQ()
	{
		sC1xBxkjFBf();
	}

	internal static bool aWobNj69ZlTRwnIhNPGW()
	{
		return R5ncfD693IctbjTDW7iv == null;
	}
}
