using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public class HtColumnBaseReaction : INotifyPropertyChanged
{
	private bool _isSelected = true;

	private double _n;

	private double _vx;

	private double _vy;

	private double _mx;

	private double _my;

	private double _mz;

	private static object tKDeJF64wvdR2IMkxrPU;

	public bool IsSelected
	{
		get
		{
			return _isSelected;
		}
		set
		{
			_isSelected = value;
			OnPropertyChanged("IsSelected");
		}
	}

	public int NodeId { get; set; }

	public int ColumnId { get; set; }

	public string ColumnName { get; set; } = "";

	public string ComboName { get; set; } = "UCOMBO1";

	public bool IsServiceability { get; set; }

	public double X { get; set; }

	public double Y { get; set; }

	public double Z { get; set; }

	public double Width { get; set; } = 0.22;

	public double Height { get; set; } = 0.35;

	public double RotationDeg { get; set; }

	public Dictionary<string, (double N, double Vx, double Vy, double Mx, double My)> ComboReactions { get; } = new Dictionary<string, (double, double, double, double, double)>(StringComparer.OrdinalIgnoreCase);

	public double N
	{
		get
		{
			return _n;
		}
		set
		{
			_n = value;
			OnPropertyChanged("N");
		}
	}

	public double Vx
	{
		get
		{
			return _vx;
		}
		set
		{
			_vx = value;
			OnPropertyChanged("Vx");
		}
	}

	public double Vy
	{
		get
		{
			return _vy;
		}
		set
		{
			_vy = value;
			OnPropertyChanged("Vy");
		}
	}

	public double Mx
	{
		get
		{
			return _mx;
		}
		set
		{
			_mx = value;
			OnPropertyChanged("Mx");
		}
	}

	public double My
	{
		get
		{
			return _my;
		}
		set
		{
			_my = value;
			OnPropertyChanged("My");
		}
	}

	public double Mz
	{
		get
		{
			return _mz;
		}
		set
		{
			_mz = value;
			OnPropertyChanged("Mz");
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	protected void OnPropertyChanged([CallerMemberName] string? name = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}

	internal static bool OcFNaw64QnjpZov1bBSr()
	{
		return tKDeJF64wvdR2IMkxrPU == null;
	}
}
