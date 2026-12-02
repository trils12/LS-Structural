using System.ComponentModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.Tinhmongbang;

public class ContinuousFootingProfile : INotifyPropertyChanged
{
	private double _b = 1200.0;

	private double _h = 300.0;

	private double _bd = 300.0;

	private double _hd = 600.0;

	private double _e;

	private FootingAlignmentMode _alignment;

	internal static object jjVu6L6LGqryubLrioOk;

	public double B
	{
		get
		{
			return _b;
		}
		set
		{
			_b = value;
			OnPropertyChanged("B");
			UpdateEccentricity();
		}
	}

	public double H
	{
		get
		{
			return _h;
		}
		set
		{
			_h = value;
			OnPropertyChanged("H");
		}
	}

	public double Bd
	{
		get
		{
			return _bd;
		}
		set
		{
			_bd = value;
			OnPropertyChanged("Bd");
			UpdateEccentricity();
		}
	}

	public double Hd
	{
		get
		{
			return _hd;
		}
		set
		{
			_hd = value;
			OnPropertyChanged("Hd");
		}
	}

	public double E
	{
		get
		{
			return _e;
		}
		set
		{
			_e = value;
			OnPropertyChanged("E");
		}
	}

	public FootingAlignmentMode Alignment
	{
		get
		{
			return _alignment;
		}
		set
		{
			_alignment = value;
			OnPropertyChanged("Alignment");
			UpdateEccentricity();
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	private void UpdateEccentricity()
	{
		if (Alignment == FootingAlignmentMode.Center)
		{
			E = 0.0;
		}
		else if (Alignment != FootingAlignmentMode.Left)
		{
			if (Alignment == FootingAlignmentMode.Right)
			{
				E = 0.0 - (B / 2.0 - Bd / 2.0);
			}
		}
		else
		{
			E = B / 2.0 - Bd / 2.0;
		}
	}

	public ContinuousFootingProfile Clone()
	{
		return new ContinuousFootingProfile
		{
			B = B,
			H = H,
			Bd = Bd,
			Hd = Hd,
			Alignment = Alignment
		};
	}

	protected virtual void OnPropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool l06U5d6LhFMtK5nMdp0f()
	{
		return jjVu6L6LGqryubLrioOk == null;
	}
}
