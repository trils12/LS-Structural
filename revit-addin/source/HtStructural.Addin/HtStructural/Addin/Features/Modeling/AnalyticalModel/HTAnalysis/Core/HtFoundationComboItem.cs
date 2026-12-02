using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public class HtFoundationComboItem : INotifyPropertyChanged
{
	private bool _isSelected = true;

	private bool _isSelectedULS = true;

	private bool _isSelectedSLS = true;

	internal static object OGBLbL64BEIdlG8Kx5GY;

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
				SelectionChanged?.Invoke();
			}
		}
	}

	public bool IsSelectedULS
	{
		get
		{
			return _isSelectedULS;
		}
		set
		{
			if (_isSelectedULS != value)
			{
				_isSelectedULS = value;
				OnPropertyChanged("IsSelectedULS");
				SelectionChanged?.Invoke();
			}
		}
	}

	public bool IsSelectedSLS
	{
		get
		{
			return _isSelectedSLS;
		}
		set
		{
			if (_isSelectedSLS != value)
			{
				_isSelectedSLS = value;
				OnPropertyChanged("IsSelectedSLS");
				SelectionChanged?.Invoke();
			}
		}
	}

	public string Name { get; set; } = "";

	public string Type { get; set; } = "ULS";

	public string FormulaDisplay { get; set; } = "";

	public Dictionary<string, double> Components { get; set; } = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);

	public Action? SelectionChanged { get; set; }

	public event PropertyChangedEventHandler? PropertyChanged;

	protected void OnPropertyChanged([CallerMemberName] string? name = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}

	internal static bool cxjr8Z64GgOLV7lOByxs()
	{
		return OGBLbL64BEIdlG8Kx5GY == null;
	}
}
