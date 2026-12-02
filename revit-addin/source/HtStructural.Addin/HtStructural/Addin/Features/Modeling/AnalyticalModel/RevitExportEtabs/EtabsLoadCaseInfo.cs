using System;
using System.ComponentModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.RevitExportEtabs;

public class EtabsLoadCaseInfo : INotifyPropertyChanged
{
	private double _selfWeightMultiplier;

	private static object cmChfY6fdE1PMoymSlDu;

	public string Name { get; set; }

	public string LoadType { get; set; }

	public double SelfWeightMultiplier
	{
		get
		{
			return _selfWeightMultiplier;
		}
		set
		{
			if (!(Math.Abs(_selfWeightMultiplier - value) <= 1E-06))
			{
				_selfWeightMultiplier = value;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("SelfWeightMultiplier"));
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	internal static bool DrNwVu6fpUnulIvNps7Q()
	{
		return cmChfY6fdE1PMoymSlDu == null;
	}
}
