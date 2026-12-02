using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public class HtPileModel : INotifyPropertyChanged
{
	private double _actualForce;

	private double _settlementMm;

	private static object zTkASL642oVj1EUeBFSs;

	public int Id { get; set; }

	public int PileCapId { get; set; }

	public double X { get; set; }

	public double Y { get; set; }

	public double Diameter { get; set; } = 0.3;

	public double Rallow { get; set; } = 400.0;

	public double Kz { get; set; } = 25000.0;

	public double ActualForce
	{
		get
		{
			return _actualForce;
		}
		set
		{
			_actualForce = value;
			OnPropertyChanged("ActualForce");
			OnPropertyChanged("Ratio");
			OnPropertyChanged("Status");
		}
	}

	public double SettlementMm
	{
		get
		{
			return _settlementMm;
		}
		set
		{
			_settlementMm = value;
			OnPropertyChanged("SettlementMm");
		}
	}

	public string GoverningCombo { get; set; } = "-";

	public Dictionary<string, (double Force, double SettlementMm)> ComboResults { get; } = new Dictionary<string, (double, double)>(StringComparer.OrdinalIgnoreCase);

	public double MaxEnvelopeForce { get; set; }

	public double MaxEnvelopeSettlementMm { get; set; }

	public string MaxGoverningCombo { get; set; } = "-";

	public double Ratio
	{
		get
		{
			if (!(Rallow <= 0.0))
			{
				return ActualForce / Rallow;
			}
			return 0.0;
		}
	}

	public string Status
	{
		get
		{
			if (!(ActualForce >= 0.0))
			{
				return "NHO COC";
			}
			if (!(Ratio <= 1.2))
			{
				return "VUOT TAI";
			}
			if (Ratio > 1.0)
			{
				return "CANH BAO";
			}
			return "DAT";
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	protected void OnPropertyChanged([CallerMemberName] string? name = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}

	internal static bool kJj3ij64fdsCJ3x3Bt3y()
	{
		return zTkASL642oVj1EUeBFSs == null;
	}
}
