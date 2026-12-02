using System;
using System.ComponentModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public class HtRevitLoadCase : INotifyPropertyChanged
{
	private double _selfWeightMultiplier;

	private bool _isSelfWeight;

	private static object SkXj356knDJFgWZ4CmeM;

	public int Id { get; set; }

	public string Name { get; set; } = string.Empty;

	public string Nature { get; set; } = "Dead";

	public double SelfWeightMultiplier
	{
		get
		{
			return _selfWeightMultiplier;
		}
		set
		{
			if (Math.Abs(_selfWeightMultiplier - value) > 1E-06)
			{
				_selfWeightMultiplier = value;
				OnPropertyChanged("SelfWeightMultiplier");
			}
		}
	}

	public bool IsSelfWeight
	{
		get
		{
			return _isSelfWeight;
		}
		set
		{
			if (_isSelfWeight != value)
			{
				_isSelfWeight = value;
				_selfWeightMultiplier = ((!value) ? 0.0 : 1.0);
				OnPropertyChanged("IsSelfWeight");
				OnPropertyChanged("SelfWeightMultiplier");
			}
		}
	}

	public int LineLoadsCount { get; set; }

	public int AreaLoadsCount { get; set; }

	public string TotalLoadsDisplay => $"q: {LineLoadsCount}, p: {AreaLoadsCount}";

	public event PropertyChangedEventHandler? PropertyChanged;

	protected void OnPropertyChanged(string prop)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
	}

	internal static bool PYTG426ksvKJ9nt0Jm14()
	{
		return SkXj356knDJFgWZ4CmeM == null;
	}
}
