using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetBanBich;

public sealed class BeamSpliceForceCombo : INotifyPropertyChanged
{
	private string _name = "1_ULS";

	private double _momentKnm;

	private double _axialKn;

	private double _shearKn;

	private bool _isSelected = true;

	internal static object bXurqb6lh1arNTqt0omw;

	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			if (_name != value)
			{
				_name = value;
				OnPropertyChanged("Name");
			}
		}
	}

	public double MomentKnm
	{
		get
		{
			return _momentKnm;
		}
		set
		{
			if (Math.Abs(_momentKnm - value) > 1E-06)
			{
				_momentKnm = value;
				OnPropertyChanged("MomentKnm");
			}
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
			if (Math.Abs(_axialKn - value) > 1E-06)
			{
				_axialKn = value;
				OnPropertyChanged("AxialKn");
			}
		}
	}

	public double ShearKn
	{
		get
		{
			return _shearKn;
		}
		set
		{
			if (Math.Abs(_shearKn - value) > 1E-06)
			{
				_shearKn = value;
				OnPropertyChanged("ShearKn");
			}
		}
	}

	public bool IsSelected
	{
		get
		{
			return _isSelected;
		}
		set
		{
			if (_isSelected != value)
			{
				_isSelected = value;
				OnPropertyChanged("IsSelected");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	private void OnPropertyChanged([CallerMemberName] string propName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	public BeamSpliceForceCombo Clone()
	{
		return new BeamSpliceForceCombo
		{
			Name = Name,
			MomentKnm = MomentKnm,
			AxialKn = AxialKn,
			ShearKn = ShearKn,
			IsSelected = IsSelected
		};
	}

	internal static bool uR2pyP6lwYqPUy2DHrr4()
	{
		return bXurqb6lh1arNTqt0omw == null;
	}
}
