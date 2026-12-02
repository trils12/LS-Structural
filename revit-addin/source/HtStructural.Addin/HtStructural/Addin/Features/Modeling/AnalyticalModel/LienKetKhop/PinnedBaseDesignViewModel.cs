using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetKhop;

public sealed class PinnedBaseDesignViewModel : INotifyPropertyChanged, IDisposable
{
	private static readonly HashSet<string> jh6x5oVKV9c;

	[CompilerGenerated]
	private readonly ObservableCollection<PinnedBaseConnectionItem> zCOx5ktVpp7 = new ObservableCollection<PinnedBaseConnectionItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<PinnedBaseEtabsComboItem> zvTx5ArQxHb = new ObservableCollection<PinnedBaseEtabsComboItem>();

	private PinnedBaseConnectionItem hFGx5FIOnhI;

	private string SrPx5Yd5tnp = "Nhập hình học bằng mm; lực kN, mô-men kNm. N dương: nén; N âm: nhổ.";

	private bool HVFx5dX30kx = true;

	private bool Dexx5pg38Nk;

	[CompilerGenerated]
	private Action jtbx5tEub5c;

	private static object U1aJCR6NAj1fUbLTEm7i;

	public ObservableCollection<PinnedBaseConnectionItem> Items
	{
		[CompilerGenerated]
		get
		{
			return zCOx5ktVpp7;
		}
	}

	public ObservableCollection<PinnedBaseEtabsComboItem> EtabsCombos
	{
		[CompilerGenerated]
		get
		{
			return zvTx5ArQxHb;
		}
	}

	public string Status
	{
		get
		{
			return SrPx5Yd5tnp;
		}
		set
		{
			SrPx5Yd5tnp = value;
			IRgx5EhdG6Y("Status");
		}
	}

	public bool AutoSyncSettings
	{
		get
		{
			return HVFx5dX30kx;
		}
		set
		{
			HVFx5dX30kx = value;
			IRgx5EhdG6Y("AutoSyncSettings");
		}
	}

	public PinnedBaseConnectionItem SelectedItem
	{
		get
		{
			return hFGx5FIOnhI;
		}
		set
		{
			hFGx5FIOnhI = value;
			IRgx5EhdG6Y("SelectedItem");
			IRgx5EhdG6Y("Input");
			IRgx5EhdG6Y("Result");
			jtbx5tEub5c?.Invoke();
		}
	}

	public PinnedBaseDesignInput Input => SelectedItem?.Input;

	public PinnedBaseDesignResult Result => SelectedItem?.Result;

	public event Action PreviewChanged
	{
		[CompilerGenerated]
		add
		{
			Action action = jtbx5tEub5c;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref jtbx5tEub5c, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = jtbx5tEub5c;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref jtbx5tEub5c, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public void Add(PinnedBaseDesignInput input)
	{
		if (HVFx5dX30kx && SelectedItem?.Input != null)
		{
			input.ApplyConnectionSettingsFrom(SelectedItem.Input);
		}
		PinnedBaseConnectionItem pinnedBaseConnectionItem2 = new PinnedBaseConnectionItem(input);
		input.PropertyChanged += l6qx5gvxpVv;
		input.Combos.CollectionChanged += KBix5qdZ36s;
		foreach (PinnedBaseComboForce combo in input.Combos)
		{
			combo.PropertyChanged += l6qx5gvxpVv;
		}
		Items.Add(pinnedBaseConnectionItem2);
		SelectedItem = pinnedBaseConnectionItem2;
	}

	public void xFhx57I3g1u()
	{
		if (SelectedItem != null)
		{
			eXGx5Ki6fqo(SelectedItem.Input);
			Items.Remove(SelectedItem);
			SelectedItem = Items.FirstOrDefault();
		}
	}

	public void AsEx5O2V68G(PinnedBaseDesignInput pinnedBaseDesignInput_0 = null, bool bool_2 = true)
	{
		if (Dexx5pg38Nk)
		{
			return;
		}
		pinnedBaseDesignInput_0 = pinnedBaseDesignInput_0 ?? SelectedItem?.Input;
		if (pinnedBaseDesignInput_0 == null || Items.Count <= 1)
		{
			return;
		}
		Dexx5pg38Nk = true;
		try
		{
			foreach (PinnedBaseConnectionItem item in Items)
			{
				if (item.Input != pinnedBaseDesignInput_0)
				{
					item.Input.ApplyConnectionSettingsFrom(pinnedBaseDesignInput_0);
					item.Result = null;
				}
			}
		}
		finally
		{
			Dexx5pg38Nk = false;
		}
		if (bool_2)
		{
			Status = $"Đã áp dụng thiết lập liên kết cho tất cả {Items.Count} cột.";
		}
		IRgx5EhdG6Y("Result");
		jtbx5tEub5c?.Invoke();
	}

	private void KBix5qdZ36s(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.OldItems != null)
		{
			foreach (PinnedBaseComboForce oldItem in e.OldItems)
			{
				oldItem.PropertyChanged -= l6qx5gvxpVv;
			}
		}
		if (e.NewItems != null)
		{
			foreach (PinnedBaseComboForce newItem in e.NewItems)
			{
				newItem.PropertyChanged += l6qx5gvxpVv;
			}
		}
		QLEx5ayW6CA();
	}

	private void l6qx5gvxpVv(object sender, PropertyChangedEventArgs e)
	{
		if (!Dexx5pg38Nk)
		{
			if (HVFx5dX30kx && SelectedItem?.Input != null && sender == SelectedItem.Input && e.PropertyName != null && jh6x5oVKV9c.Contains(e.PropertyName))
			{
				AsEx5O2V68G(SelectedItem.Input, bool_2: false);
			}
			QLEx5ayW6CA();
		}
	}

	private void QLEx5ayW6CA()
	{
		foreach (PinnedBaseConnectionItem item in Items)
		{
			item.Result = null;
		}
		IRgx5EhdG6Y("Result");
		jtbx5tEub5c?.Invoke();
	}

	public void Calculate(bool all)
	{
		if (all && SelectedItem?.Input != null)
		{
			AsEx5O2V68G(SelectedItem.Input, bool_2: false);
		}
		List<PinnedBaseConnectionItem> list = ((!all) ? Items.Where((PinnedBaseConnectionItem pinnedBaseConnectionItem_1) => pinnedBaseConnectionItem_1 == SelectedItem).ToList() : Items.ToList());
		int num = 0;
		foreach (PinnedBaseConnectionItem item in list)
		{
			item.Result = null;
			try
			{
				item.Result = PinnedBaseCalculator.Calculate(item.Input);
				num++;
			}
			catch (Exception ex)
			{
				Status = item.Input.ColumnName + ": " + ex.Message;
				IRgx5EhdG6Y("Result");
				jtbx5tEub5c?.Invoke();
				return;
			}
		}
		Status = $"Đã kiểm toán {num} cột. Xem đầy đủ cảnh báo và giới hạn áp dụng trong thuyết minh.";
		IRgx5EhdG6Y("Result");
		jtbx5tEub5c?.Invoke();
	}

	private void eXGx5Ki6fqo(PinnedBaseDesignInput pinnedBaseDesignInput_0)
	{
		pinnedBaseDesignInput_0.PropertyChanged -= l6qx5gvxpVv;
		pinnedBaseDesignInput_0.Combos.CollectionChanged -= KBix5qdZ36s;
		foreach (PinnedBaseComboForce combo in pinnedBaseDesignInput_0.Combos)
		{
			combo.PropertyChanged -= l6qx5gvxpVv;
		}
	}

	public void Dispose()
	{
		foreach (PinnedBaseConnectionItem item in Items)
		{
			eXGx5Ki6fqo(item.Input);
		}
	}

	private void IRgx5EhdG6Y([CallerMemberName] string name = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}

	static PinnedBaseDesignViewModel()
	{
		jh6x5oVKV9c = new HashSet<string>
		{
			"PlateLengthMm", "PlateWidthMm", "PlateThicknessMm", "IsEndMilled", "GroutThicknessMm", "ForceOffsetZMm", "MinPlateThicknessMm", "HasWebStiffener", "WebStiffenerCount", "WebStiffenerSpacingMm",
			"WebStiffenerThicknessMm", "WebStiffenerHeightMm", "WebStiffenerWidthMm", "HasFlangeStiffener", "FlangeStiffenerCount", "FlangeStiffenerSpacingMm", "FlangeStiffenerThicknessMm", "FlangeStiffenerHeightMm", "FlangeStiffenerWidthMm", "AnchorType",
			"BoltSizeName", "BoltDiameterMm", "BoltAsaMm2", "AnchorSteelName", "AnchorFyMpa", "BoltCountX", "BoltCountY", "BoltSpacingXMm", "BoltSpacingYMm", "BoltHoleDiameterMm",
			"EmbedmentDepthMm", "FoundationEdgeDistanceMm", "HasWasherPlate", "WasherPlateThicknessMm", "BoltsCompressionSideCount", "LoadNature", "LoadCyclesMillions", "UseSp43ShearCheck", "HasShearKey", "ShearKeyDirection",
			"ShearKeyWidthMm", "ShearKeyThicknessMm", "ShearKeyDepthMm", "ShearKeyWeldSizeMm", "ShearKeyIgnoreFriction", "WeldMethod", "WeldRodName", "FwunMpa", "WeldSizeFlangeMm", "WeldSizeWebMm",
			"WeldSizeStiffenerMm", "MaterialPresetName", "FyMpa", "FuMpa", "GammaM", "GammaCColumn", "ConcreteName", "RbMpa", "RbtMpa", "PsiBearing",
			"FoundationWidthMm", "FoundationLengthMm", "FrictionCoefficient", "GammaB"
		};
	}

	[CompilerGenerated]
	private bool wJax54Ir5Qm(PinnedBaseConnectionItem pinnedBaseConnectionItem_1)
	{
		return pinnedBaseConnectionItem_1 == SelectedItem;
	}

	internal static bool u4mP3J6NF37WnUfOF7Ft()
	{
		return U1aJCR6NAj1fUbLTEm7i == null;
	}
}
