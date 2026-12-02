using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public class HtRevitLoadCombination : INotifyPropertyChanged
{
	private bool _isRun = true;

	private string? _customFormulaDisplay;

	internal static object CESn8F6kUB275uvIdtwh;

	public int Id { get; set; }

	public string Name { get; set; } = string.Empty;

	public string Type { get; set; } = "Combination";

	public string State { get; set; } = "ULS";

	public string TypeDisplay
	{
		get
		{
			if (Type == "Envelope")
			{
				if (!(State == "SLS"))
				{
					return "Envelope (ULS)";
				}
				return "Envelope (SLS)";
			}
			return State;
		}
	}

	public bool IsRun
	{
		get
		{
			return _isRun;
		}
		set
		{
			if (_isRun != value)
			{
				_isRun = value;
				OnPropertyChanged("IsRun");
			}
		}
	}

	public Dictionary<string, double> Components { get; } = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);

	public string FormulaDisplay
	{
		get
		{
			string text = _customFormulaDisplay;
			if (text == null)
			{
				if (Components.Count <= 0)
				{
					return "Rỗng";
				}
				text = string.Join(" + ", Components.Select((KeyValuePair<string, double> kv) => $"{kv.Value:0.##}*{kv.Key}"));
			}
			return text;
		}
		set
		{
			_customFormulaDisplay = value;
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	protected void OnPropertyChanged(string prop)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
	}

	internal static bool EanaKT6kLEihAIp7gIBk()
	{
		return CESn8F6kUB275uvIdtwh == null;
	}
}
