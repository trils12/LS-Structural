using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class MassSourceViewModel : INotifyPropertyChanged
{
	private readonly EtabsMassSourceService phGxjMp5ASi = new EtabsMassSourceService();

	private string NHlxj9pveAr = "Chua ket noi";

	private string AhQxjxQkckn = "";

	private string IVgxjml72Cd = "GD";

	private bool SWJxjjtCnrC;

	private bool Rn7xjN3FOUb;

	private bool le9xjcwyrCY = true;

	private bool LXWxjTX5lY4 = true;

	[CompilerGenerated]
	private ObservableCollection<LoadPatternItem> W5Qxj3pB1fi = new ObservableCollection<LoadPatternItem>();

	[CompilerGenerated]
	private readonly ICommand awSxjZWnxrl;

	[CompilerGenerated]
	private readonly ICommand nkZxjPflpdw;

	[CompilerGenerated]
	private readonly ICommand z4HxjR2UT36;

	[CompilerGenerated]
	private readonly ICommand ujZxjJZFBpB;

	[CompilerGenerated]
	private readonly ICommand f3hxjD0p7Lk;

	[CompilerGenerated]
	private readonly ICommand zC7xjb2sp8w;

	private static object ewnUMi6i1rZROhT8TTuY;

	public ObservableCollection<LoadPatternItem> LoadPatterns
	{
		[CompilerGenerated]
		get
		{
			return W5Qxj3pB1fi;
		}
		[CompilerGenerated]
		set
		{
			W5Qxj3pB1fi = value;
		}
	}

	public ICommand ConnectEtabsCommand
	{
		[CompilerGenerated]
		get
		{
			return awSxjZWnxrl;
		}
	}

	public ICommand ApplyPresetWindCommand
	{
		[CompilerGenerated]
		get
		{
			return nkZxjPflpdw;
		}
	}

	public ICommand ApplyPresetSeismicCommand
	{
		[CompilerGenerated]
		get
		{
			return z4HxjR2UT36;
		}
	}

	public ICommand ApplyPreset1995Command
	{
		[CompilerGenerated]
		get
		{
			return ujZxjJZFBpB;
		}
	}

	public ICommand ResetMultipliersCommand
	{
		[CompilerGenerated]
		get
		{
			return f3hxjD0p7Lk;
		}
	}

	public ICommand SetMassSourceCommand
	{
		[CompilerGenerated]
		get
		{
			return zC7xjb2sp8w;
		}
	}

	public string EtabsStatus
	{
		get
		{
			return NHlxj9pveAr;
		}
		set
		{
			NHlxj9pveAr = value;
			HUcxjsia6LE("EtabsStatus");
			HUcxjsia6LE("IsEtabsConnected");
		}
	}

	public string EtabsModelName
	{
		get
		{
			return AhQxjxQkckn;
		}
		set
		{
			AhQxjxQkckn = value;
			HUcxjsia6LE("EtabsModelName");
		}
	}

	public bool IsEtabsConnected => EtabsStatus.Contains("Da ket noi");

	public string MassSourceName
	{
		get
		{
			return IVgxjml72Cd;
		}
		set
		{
			IVgxjml72Cd = value;
			HUcxjsia6LE("MassSourceName");
		}
	}

	public bool IncludeElements
	{
		get
		{
			return SWJxjjtCnrC;
		}
		set
		{
			SWJxjjtCnrC = value;
			HUcxjsia6LE("IncludeElements");
		}
	}

	public bool IncludeAddedMass
	{
		get
		{
			return Rn7xjN3FOUb;
		}
		set
		{
			Rn7xjN3FOUb = value;
			HUcxjsia6LE("IncludeAddedMass");
		}
	}

	public bool IncludeLoads
	{
		get
		{
			return le9xjcwyrCY;
		}
		set
		{
			le9xjcwyrCY = value;
			HUcxjsia6LE("IncludeLoads");
		}
	}

	public bool IsDefault
	{
		get
		{
			return LXWxjTX5lY4;
		}
		set
		{
			LXWxjTX5lY4 = value;
			HUcxjsia6LE("IsDefault");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public MassSourceViewModel()
	{
		awSxjZWnxrl = new DelegateCommand(E0HxjHxPaVZ);
		nkZxjPflpdw = new DelegateCommand(rrOxjLm01eX);
		z4HxjR2UT36 = new DelegateCommand(w7axjC47DRI);
		ujZxjJZFBpB = new DelegateCommand(FVKxjimL76u);
		f3hxjD0p7Lk = new DelegateCommand(mWDxjeIjXlV);
		zC7xjb2sp8w = new DelegateCommand(IrrxjlSFuVe);
		E0HxjHxPaVZ(null);
	}

	protected void HUcxjsia6LE(string string_2)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string_2));
	}

	private void E0HxjHxPaVZ(object object_1)
	{
		try
		{
			if (!phGxjMp5ASi.Connect(out var _))
			{
				EtabsModelName = string.Empty;
				EtabsStatus = "Chua ket noi";
				return;
			}
			EtabsModelName = phGxjMp5ASi.pcLxmo0S12W();
			EtabsStatus = "Da ket noi - " + EtabsModelName;
			List<(string, int)> list = phGxjMp5ASi.a11xmkmwkfZ();
			LoadPatterns.Clear();
			foreach (var item in list)
			{
				LoadPatternItem loadPatternItem2 = new LoadPatternItem(item.Item1, item.Item2);
				v39xjU2CqZg(loadPatternItem2);
				LoadPatterns.Add(loadPatternItem2);
			}
		}
		catch (Exception ex)
		{
			EtabsModelName = string.Empty;
			EtabsStatus = "Chua ket noi";
			MessageBox.Show("Khong the ket noi ETABS: " + ex.Message, "Loi ket noi", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private void v39xjU2CqZg(LoadPatternItem loadPatternItem_0)
	{
		string text = loadPatternItem_0.Name.ToLower();
		if (text.StartsWith("~") || text.Contains("wind") || text.Contains("seismic") || text.Contains("gio") || text.Contains("dongdat") || loadPatternItem_0.Type == 5 || loadPatternItem_0.Type == 6)
		{
			loadPatternItem_0.Multiplier = 0.0;
			loadPatternItem_0.IsSelected = false;
		}
		else if (loadPatternItem_0.Type != 1 && loadPatternItem_0.Type != 2 && !text.StartsWith("dead") && !text.StartsWith("sw") && !text.Contains("tinh") && !text.Contains("tt"))
		{
			if (loadPatternItem_0.Type == 3 || text.StartsWith("live") || text.Contains("hoat") || text.Contains("ht"))
			{
				loadPatternItem_0.Multiplier = 0.3;
				loadPatternItem_0.IsSelected = true;
			}
			else
			{
				loadPatternItem_0.Multiplier = 0.0;
				loadPatternItem_0.IsSelected = false;
			}
		}
		else
		{
			loadPatternItem_0.Multiplier = 1.0;
			loadPatternItem_0.IsSelected = true;
		}
	}

	private void rrOxjLm01eX(object object_1)
	{
		foreach (LoadPatternItem loadPattern in LoadPatterns)
		{
			string text = loadPattern.Name.ToLower();
			if (text.StartsWith("~") || text.Contains("wind") || text.Contains("seismic") || text.Contains("gio") || text.Contains("dongdat") || loadPattern.Type == 5 || loadPattern.Type == 6)
			{
				loadPattern.Multiplier = 0.0;
				loadPattern.IsSelected = false;
			}
			else if (loadPattern.Type == 1 || loadPattern.Type == 2 || text.StartsWith("dead") || text.StartsWith("sw") || text.Contains("tinh") || text.Contains("tt"))
			{
				loadPattern.Multiplier = 1.0;
				loadPattern.IsSelected = true;
			}
			else if (loadPattern.Type == 3 || text.StartsWith("live") || text.Contains("hoat") || text.Contains("ht"))
			{
				loadPattern.Multiplier = 0.3;
				loadPattern.IsSelected = true;
			}
			else
			{
				loadPattern.Multiplier = 0.0;
				loadPattern.IsSelected = false;
			}
		}
	}

	private void w7axjC47DRI(object object_1)
	{
		foreach (LoadPatternItem loadPattern in LoadPatterns)
		{
			string text = loadPattern.Name.ToLower();
			if (text.StartsWith("~") || text.Contains("wind") || text.Contains("seismic") || text.Contains("gio") || text.Contains("dongdat") || loadPattern.Type == 5 || loadPattern.Type == 6)
			{
				loadPattern.Multiplier = 0.0;
				loadPattern.IsSelected = false;
			}
			else if (loadPattern.Type == 1 || loadPattern.Type == 2 || text.StartsWith("dead") || text.StartsWith("sw") || text.Contains("tinh") || text.Contains("tt"))
			{
				loadPattern.Multiplier = 1.0;
				loadPattern.IsSelected = true;
			}
			else if (loadPattern.Type == 3 || text.StartsWith("live") || text.Contains("hoat") || text.Contains("ht"))
			{
				loadPattern.Multiplier = 0.15;
				loadPattern.IsSelected = true;
			}
			else
			{
				loadPattern.Multiplier = 0.0;
				loadPattern.IsSelected = false;
			}
		}
	}

	private void FVKxjimL76u(object object_1)
	{
		foreach (LoadPatternItem loadPattern in LoadPatterns)
		{
			string text = loadPattern.Name.ToLower();
			if (text.StartsWith("~") || text.Contains("wind") || text.Contains("seismic") || text.Contains("gio") || text.Contains("dongdat") || loadPattern.Type == 5 || loadPattern.Type == 6)
			{
				loadPattern.Multiplier = 0.0;
				loadPattern.IsSelected = false;
			}
			else if (loadPattern.Type == 1 || loadPattern.Type == 2 || text.StartsWith("dead") || text.StartsWith("sw") || text.Contains("tinh") || text.Contains("tt"))
			{
				loadPattern.Multiplier = 1.0;
				loadPattern.IsSelected = true;
			}
			else if (loadPattern.Type != 3 && !text.StartsWith("live") && !text.Contains("hoat") && !text.Contains("ht"))
			{
				loadPattern.Multiplier = 0.0;
				loadPattern.IsSelected = false;
			}
			else
			{
				loadPattern.Multiplier = 0.5;
				loadPattern.IsSelected = true;
			}
		}
	}

	private void mWDxjeIjXlV(object object_1)
	{
		foreach (LoadPatternItem loadPattern in LoadPatterns)
		{
			loadPattern.Multiplier = 0.0;
			loadPattern.IsSelected = false;
		}
	}

	private void IrrxjlSFuVe(object object_1)
	{
		if (IsEtabsConnected)
		{
			try
			{
				List<(string, double)> list = new List<(string, double)>();
				foreach (LoadPatternItem loadPattern in LoadPatterns)
				{
					if (loadPattern.IsSelected && loadPattern.Multiplier > 0.0)
					{
						list.Add((loadPattern.Name, loadPattern.Multiplier));
					}
				}
				if (!IncludeLoads || list.Count != 0 || MessageBox.Show("Ban dang chon 'Specified Load Patterns' nhung khong co tải trong nao co he so > 0.\nBan co chac chan muon tiep tuc khong?", "Xac nhan", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.No)
				{
					var (flag, text) = phGxjMp5ASi.xYFxmAoatvp(MassSourceName, IncludeElements, IncludeAddedMass, IncludeLoads, IsDefault, list);
					if (flag)
					{
						MessageBox.Show("Khai bao Mass Source '" + MassSourceName + "' len ETABS thanh cong!", "Hoan tat", MessageBoxButton.OK, MessageBoxImage.Asterisk);
					}
					else
					{
						MessageBox.Show("Loi khai bao: " + text, "That bai", MessageBoxButton.OK, MessageBoxImage.Hand);
					}
				}
				return;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Loi run-time: " + ex.Message, "Loi he thong", MessageBoxButton.OK, MessageBoxImage.Hand);
				return;
			}
		}
		MessageBox.Show("Chua ket noi duoc voi ETABS. Vui long kiem tra va thu lai.", "Khong co ket noi", MessageBoxButton.OK, MessageBoxImage.Exclamation);
	}

	internal static bool wVSPai6i7Rcjjy2Fg2wf()
	{
		return ewnUMi6i1rZROhT8TTuY == null;
	}
}
