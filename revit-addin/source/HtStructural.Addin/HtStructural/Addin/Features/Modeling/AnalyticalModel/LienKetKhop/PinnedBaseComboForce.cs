using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetKhop;

public sealed class PinnedBaseComboForce : INotifyPropertyChanged
{
	private string _comboName = "ULS";

	private double _axialKn;

	private double _shearXKn;

	private double _shearYKn;

	private double _momentXKnm;

	private double _momentYKnm;

	private double _torsionKnm;

	internal static object LbmLeG6NZ7bgVLVQMyf8;

	public string ComboName
	{
		get
		{
			return _comboName;
		}
		set
		{
			_comboName = value;
			OnPropertyChanged("ComboName");
		}
	}

	public double AxialKn
	{
		get
		{
			return _axialKn;
		}
		set
		{
			_axialKn = Clean(value);
			OnPropertyChanged("AxialKn");
			OnPropertyChanged("IsUplift");
		}
	}

	public double ShearXKn
	{
		get
		{
			return _shearXKn;
		}
		set
		{
			_shearXKn = Clean(value);
			OnPropertyChanged("ShearXKn");
		}
	}

	public double ShearYKn
	{
		get
		{
			return _shearYKn;
		}
		set
		{
			_shearYKn = Clean(value);
			OnPropertyChanged("ShearYKn");
		}
	}

	public double MomentXKnm
	{
		get
		{
			return _momentXKnm;
		}
		set
		{
			_momentXKnm = Clean(value);
			OnPropertyChanged("MomentXKnm");
		}
	}

	public double MomentYKnm
	{
		get
		{
			return _momentYKnm;
		}
		set
		{
			_momentYKnm = Clean(value);
			OnPropertyChanged("MomentYKnm");
		}
	}

	public double TorsionKnm
	{
		get
		{
			return _torsionKnm;
		}
		set
		{
			_torsionKnm = Clean(value);
			OnPropertyChanged("TorsionKnm");
		}
	}

	public bool IsUplift => _axialKn < 0.0;

	public double ResultantShearKn => Clean(Math.Sqrt(_shearXKn * _shearXKn + _shearYKn * _shearYKn));

	public double ResultantMomentKnm => Clean(Math.Sqrt(_momentXKnm * _momentXKnm + _momentYKnm * _momentYKnm));

	public event PropertyChangedEventHandler PropertyChanged;

	private static double Clean(double v)
	{
		if (!(Math.Abs(v) >= 1E-05))
		{
			return 0.0;
		}
		return Math.Round(v, 3);
	}

	private void OnPropertyChanged([CallerMemberName] string propName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	internal static bool PhUasO6NPxRq3mPHC1xq()
	{
		return LbmLeG6NZ7bgVLVQMyf8 == null;
	}
}
