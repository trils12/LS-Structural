using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;

namespace HtStructural.Addin.Features.Rebar.Beam.Main;

public class RebarComponentExportItem : INotifyPropertyChanged
{
	[CompilerGenerated]
	private Action GjksTm1MyQK;

	private bool RhasTj77dIr = true;

	[CompilerGenerated]
	private string U3nsTNwA8C5 = "";

	[CompilerGenerated]
	private int kjpsTcbJr8O = 1;

	[CompilerGenerated]
	private int vnIsTTSEYan;

	[CompilerGenerated]
	private double DZHsT3YKDmY;

	internal static object ToPbrawiINi1wcry132t;

	public bool IsChecked
	{
		get
		{
			return RhasTj77dIr;
		}
		set
		{
			if (RhasTj77dIr != value)
			{
				RhasTj77dIr = value;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("IsChecked"));
				GjksTm1MyQK?.Invoke();
			}
		}
	}

	public string CompName
	{
		[CompilerGenerated]
		get
		{
			return U3nsTNwA8C5;
		}
		[CompilerGenerated]
		set
		{
			U3nsTNwA8C5 = value;
		}
	}

	public int NumComps
	{
		[CompilerGenerated]
		get
		{
			return kjpsTcbJr8O;
		}
		[CompilerGenerated]
		set
		{
			kjpsTcbJr8O = value;
		}
	}

	public int RowCount
	{
		[CompilerGenerated]
		get
		{
			return vnIsTTSEYan;
		}
		[CompilerGenerated]
		set
		{
			vnIsTTSEYan = value;
		}
	}

	public double TotalWeightKg
	{
		[CompilerGenerated]
		get
		{
			return DZHsT3YKDmY;
		}
		[CompilerGenerated]
		set
		{
			DZHsT3YKDmY = value;
		}
	}

	public string SummaryText => $"SL: {Math.Max(1, NumComps)} | {TotalWeightKg:N1} kg";

	public event PropertyChangedEventHandler PropertyChanged;

	public event Action CheckChanged
	{
		[CompilerGenerated]
		add
		{
			Action action = GjksTm1MyQK;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref GjksTm1MyQK, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = GjksTm1MyQK;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref GjksTm1MyQK, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	internal static bool Aym1k5wiygHgMnrgFWNK()
	{
		return ToPbrawiINi1wcry132t == null;
	}
}
