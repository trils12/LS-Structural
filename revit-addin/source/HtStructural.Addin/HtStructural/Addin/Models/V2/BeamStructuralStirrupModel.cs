using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using Autodesk.Revit.DB.Structure;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Models.V2;

public class BeamStructuralStirrupModel : ObservableObject
{
	private int _spanIndex;

	private bool _useClosedStirrup;

	private string _spanName;

	public string _verticalIndicesString = "";

	public string _horizontalIndicesString = "";

	private string _diameter = "D6";

	private StirrupDistributionType _distributionType = StirrupDistributionType.Files3Zone;

	private double _spacingSupport = 100.0;

	private double _spacingCenter = 200.0;

	[JsonIgnore]
	private RebarShape _selectedShape;

	[JsonIgnore]
	private RebarHookType _selectedHook;

	private string _selectedHookName;

	private string _hDiameter = "D6";

	private double _hSpacing = 200.0;

	[JsonIgnore]
	private RebarHookType _hSelectedHook;

	private string _hSelectedHookName;

	private string _name;

	private string _verticalName;

	private string _horizontalName;

	internal static object f1qH9WhzB2WbyKdZhRTh;

	public int SpanIndex
	{
		get
		{
			return _spanIndex;
		}
		set
		{
			_spanIndex = value;
			OnPropertyChanged("SpanIndex");
			UpdateName();
		}
	}

	public bool UseClosedStirrup
	{
		get
		{
			return _useClosedStirrup;
		}
		set
		{
			_useClosedStirrup = value;
			OnPropertyChanged("UseClosedStirrup");
			UpdateName();
		}
	}

	public string SpanName
	{
		get
		{
			return _spanName;
		}
		set
		{
			_spanName = value;
			OnPropertyChanged("SpanName");
			UpdateName();
		}
	}

	public List<Tuple<int, int>> DefinedPairs { get; set; } = new List<Tuple<int, int>>();

	public List<int> VerticalIndicesList { get; set; } = new List<int>();

	public string VerticalIndicesString
	{
		get
		{
			return _verticalIndicesString;
		}
		set
		{
			_verticalIndicesString = value;
			OnPropertyChanged("VerticalIndicesString");
			VerticalIndicesList = ParseIndices(value);
			VerticalClosedRanges = ParseRanges(value);
			UpdateName();
		}
	}

	public List<Tuple<int, int>> VerticalClosedRanges { get; set; } = new List<Tuple<int, int>>();

	public List<int> HorizontalIndicesList { get; set; } = new List<int>();

	public string HorizontalIndicesString
	{
		get
		{
			return _horizontalIndicesString;
		}
		set
		{
			_horizontalIndicesString = value;
			OnPropertyChanged("HorizontalIndicesString");
			HorizontalIndicesList = ParseIndices(value);
			UpdateName();
		}
	}

	public string Diameter
	{
		get
		{
			return _diameter;
		}
		set
		{
			_diameter = value;
			OnPropertyChanged("Diameter");
			UpdateName();
		}
	}

	public StirrupDistributionType DistributionType
	{
		get
		{
			return _distributionType;
		}
		set
		{
			_distributionType = value;
			OnPropertyChanged("DistributionType");
		}
	}

	public double SpacingSupport
	{
		get
		{
			return _spacingSupport;
		}
		set
		{
			_spacingSupport = value;
			OnPropertyChanged("SpacingSupport");
			UpdateName();
		}
	}

	public double SpacingCenter
	{
		get
		{
			return _spacingCenter;
		}
		set
		{
			_spacingCenter = value;
			OnPropertyChanged("SpacingCenter");
			UpdateName();
		}
	}

	[JsonIgnore]
	public RebarShape SelectedShape
	{
		get
		{
			return _selectedShape;
		}
		set
		{
			_selectedShape = value;
			OnPropertyChanged("SelectedShape");
		}
	}

	[JsonIgnore]
	public RebarHookType SelectedHook
	{
		get
		{
			return _selectedHook;
		}
		set
		{
			_selectedHook = value;
			if (value != null)
			{
				_selectedHookName = value.Name;
			}
			OnPropertyChanged("SelectedHook");
			OnPropertyChanged("SelectedHookName");
		}
	}

	public string SelectedHookName
	{
		get
		{
			if (_selectedHook != null)
			{
				return _selectedHook.Name;
			}
			return _selectedHookName;
		}
		set
		{
			_selectedHookName = value;
			OnPropertyChanged("SelectedHookName");
		}
	}

	public string HDiameter
	{
		get
		{
			return _hDiameter;
		}
		set
		{
			_hDiameter = value;
			OnPropertyChanged("HDiameter");
			UpdateName();
		}
	}

	public double HSpacing
	{
		get
		{
			return _hSpacing;
		}
		set
		{
			_hSpacing = value;
			OnPropertyChanged("HSpacing");
			UpdateName();
		}
	}

	[JsonIgnore]
	public RebarHookType HSelectedHook
	{
		get
		{
			return _hSelectedHook;
		}
		set
		{
			_hSelectedHook = value;
			if (value != null)
			{
				_hSelectedHookName = value.Name;
			}
			OnPropertyChanged("HSelectedHook");
			OnPropertyChanged("HSelectedHookName");
		}
	}

	public string HSelectedHookName
	{
		get
		{
			if (_hSelectedHook == null)
			{
				return _hSelectedHookName;
			}
			return _hSelectedHook.Name;
		}
		set
		{
			_hSelectedHookName = value;
			OnPropertyChanged("HSelectedHookName");
		}
	}

	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			_name = value;
			OnPropertyChanged("Name");
		}
	}

	public string VerticalName
	{
		get
		{
			return _verticalName;
		}
		set
		{
			_verticalName = value;
			OnPropertyChanged("VerticalName");
		}
	}

	public string HorizontalName
	{
		get
		{
			return _horizontalName;
		}
		set
		{
			_horizontalName = value;
			OnPropertyChanged("HorizontalName");
		}
	}

	private List<Tuple<int, int>> ParseRanges(string input)
	{
		List<Tuple<int, int>> list = new List<Tuple<int, int>>();
		if (!string.IsNullOrWhiteSpace(input))
		{
			string[] array = input.Split(new char[3] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries);
			foreach (string text in array)
			{
				if (!text.Contains("-"))
				{
					continue;
				}
				string[] array2 = text.Split('-');
				if (array2.Length == 2)
				{
					string s = new string(array2[0].Where(char.IsDigit).ToArray());
					string s2 = new string(array2[1].Where(char.IsDigit).ToArray());
					if (int.TryParse(s, out var result) && int.TryParse(s2, out var result2))
					{
						list.Add(new Tuple<int, int>(Math.Min(result, result2) - 1, Math.Max(result, result2) - 1));
					}
				}
			}
			return list;
		}
		return list;
	}

	private List<int> ParseIndices(string input)
	{
		List<int> list = new List<int>();
		if (!string.IsNullOrWhiteSpace(input))
		{
			string[] array = input.Split(new char[3] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries);
			foreach (string text in array)
			{
				if (!text.Contains("-") && int.TryParse(new string(text.Where(char.IsDigit).ToArray()), out var result))
				{
					list.Add(result - 1);
				}
			}
			return list;
		}
		return list;
	}

	public void TogglePair(int idx1, int idx2)
	{
		Tuple<int, int> wuT3V7jYccr = ((idx1 < idx2) ? Tuple.Create(idx1, idx2) : Tuple.Create(idx2, idx1));
		Tuple<int, int> tuple = DefinedPairs.FirstOrDefault((Tuple<int, int> p) => p.Item1 == wuT3V7jYccr.Item1 && p.Item2 == wuT3V7jYccr.Item2);
		if (tuple == null)
		{
			DefinedPairs.Add(wuT3V7jYccr);
		}
		else
		{
			DefinedPairs.Remove(tuple);
		}
		OnPropertyChanged("DefinedPairs");
		UpdateName();
	}

	public void ClearPairs()
	{
		DefinedPairs.Clear();
		OnPropertyChanged("DefinedPairs");
		UpdateName();
	}

	private void UpdateName()
	{
		int num = ((DefinedPairs != null) ? DefinedPairs.Count : 0) + ((VerticalIndicesList != null) ? VerticalIndicesList.Count : 0) + ((VerticalClosedRanges != null) ? VerticalClosedRanges.Count : 0) + ((HorizontalIndicesList != null) ? HorizontalIndicesList.Count : 0);
		string value = ((num <= 0) ? "[none]" : $"[{num} ties]");
		string value2 = ((DistributionType != StirrupDistributionType.Uniform) ? $"a{SpacingSupport}/{SpacingCenter}" : $"a{SpacingSupport}");
		Name = $"Đai CT: {Diameter}{value2} {value} (Span {SpanIndex + 1})";
		List<string> list = new List<string>();
		if (VerticalIndicesList != null && VerticalIndicesList.Count > 0)
		{
			list.AddRange(VerticalIndicesList.Select((int x) => (x + 1).ToString()));
		}
		if (VerticalClosedRanges != null && VerticalClosedRanges.Count > 0)
		{
			list.AddRange(VerticalClosedRanges.Select((Tuple<int, int> x) => $"{x.Item1 + 1}-{x.Item2 + 1}"));
		}
		string value3 = ((list.Count <= 0) ? "none" : string.Join(",", list));
		VerticalName = $"S{SpanIndex + 1}: {Diameter}{value2} [{value3}]";
		string value4 = ((HorizontalIndicesList != null && HorizontalIndicesList.Count > 0) ? string.Join(",", HorizontalIndicesList.Select((int x) => x + 1)) : "none");
		HorizontalName = $"S{SpanIndex + 1}: {HDiameter}a{HSpacing} [{value4}]";
	}

	public BeamStructuralStirrupModel()
	{
		UpdateName();
	}

	internal static bool yK2p8ShzGXWPFIE7hoco()
	{
		return f1qH9WhzB2WbyKdZhRTh == null;
	}
}
