using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class TownhouseFastModelLevelRowItem : INotifyPropertyChanged
{
	private string PiUlX1mjujn = string.Empty;

	private double CitlX7e1GM7;

	private double eaplXOeBjVI;

	private bool zkPlXqVs4Bj;

	[CompilerGenerated]
	private readonly DraftLevelId FdulXgNHkpZ;

	[CompilerGenerated]
	private readonly bool hPqlXajLV5M;

	[CompilerGenerated]
	private Action<TownhouseFastModelLevelRowItem, string>? PFPlXKfVcdQ;

	internal static object Ubu9ZlQrmqaQF9qdMXCp;

	public DraftLevelId Id
	{
		[CompilerGenerated]
		get
		{
			return FdulXgNHkpZ;
		}
	}

	public bool IsFirst
	{
		[CompilerGenerated]
		get
		{
			return hPqlXajLV5M;
		}
	}

	public Action<TownhouseFastModelLevelRowItem, string>? OnPropertyChangedCallback
	{
		[CompilerGenerated]
		get
		{
			return PFPlXKfVcdQ;
		}
		[CompilerGenerated]
		set
		{
			PFPlXKfVcdQ = value;
		}
	}

	public string Name
	{
		get
		{
			return PiUlX1mjujn;
		}
		set
		{
			if (PiUlX1mjujn != value)
			{
				PiUlX1mjujn = value;
				GDjlXuC7xYP("Name");
				OnPropertyChangedCallback?.Invoke(this, "Name");
			}
		}
	}

	public double HeightMm
	{
		get
		{
			return CitlX7e1GM7;
		}
		set
		{
			if (!(Math.Abs(CitlX7e1GM7 - value) <= 0.001))
			{
				CitlX7e1GM7 = Math.Max(0.0, value);
				GDjlXuC7xYP("HeightMm");
				GDjlXuC7xYP("HeightDisplay");
				OnPropertyChangedCallback?.Invoke(this, "HeightMm");
			}
		}
	}

	public string HeightDisplay => (HeightMm / 1000.0).ToString("F2", CultureInfo.InvariantCulture) + "m";

	public double ElevationMm
	{
		get
		{
			return eaplXOeBjVI;
		}
		set
		{
			if (!(Math.Abs(eaplXOeBjVI - value) <= 0.001))
			{
				eaplXOeBjVI = value;
				GDjlXuC7xYP("ElevationMm");
				GDjlXuC7xYP("ElevationDisplay");
				GDjlXuC7xYP("ElevationMmDisplay");
				OnPropertyChangedCallback?.Invoke(this, "ElevationMm");
			}
		}
	}

	public string ElevationDisplay => ((ElevationMm < 0.0) ? "" : "+") + (ElevationMm / 1000.0).ToString("F2", CultureInfo.InvariantCulture) + "m";

	public string ElevationMmDisplay => ((ElevationMm < 0.0) ? "" : "+") + ElevationMm.ToString("N0", CultureInfo.InvariantCulture);

	public bool IsCurrent
	{
		get
		{
			return zkPlXqVs4Bj;
		}
		set
		{
			if (zkPlXqVs4Bj != value)
			{
				zkPlXqVs4Bj = value;
				GDjlXuC7xYP("IsCurrent");
			}
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	public TownhouseFastModelLevelRowItem(DraftLevelId cg7MEClqRoP1PRRXRqF0_1, string string_1, double double_2, double double_3, bool bool_2, bool bool_3)
	{
		FdulXgNHkpZ = cg7MEClqRoP1PRRXRqF0_1;
		PiUlX1mjujn = string_1;
		CitlX7e1GM7 = double_2;
		eaplXOeBjVI = double_3;
		hPqlXajLV5M = bool_2;
		zkPlXqVs4Bj = bool_3;
	}

	private void GDjlXuC7xYP([CallerMemberName] string? propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool AyR7VUQrj6l0Rhw1IymQ()
	{
		return Ubu9ZlQrmqaQF9qdMXCp == null;
	}
}
