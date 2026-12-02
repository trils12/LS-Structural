using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB.Structure;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LoadCombinations;

public class LoadCombinationPreviewRow : INotifyPropertyChanged
{
	private readonly Dictionary<string, double> A5rmdKg63UL = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);

	[CompilerGenerated]
	private string CpsmdEbOoCG;

	[CompilerGenerated]
	private readonly string f4Zmd4M29jk;

	[CompilerGenerated]
	private readonly LoadCombinationState b9UmdoWZYdw;

	[CompilerGenerated]
	private readonly LoadCombinationType CJKmdkXD18c;

	internal static object hUTpi066DPZIHVCEcGqu;

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return CpsmdEbOoCG;
		}
		[CompilerGenerated]
		set
		{
			CpsmdEbOoCG = value;
		}
	}

	public string LimitStateDisplay
	{
		[CompilerGenerated]
		get
		{
			return f4Zmd4M29jk;
		}
	}

	public LoadCombinationState State
	{
		[CompilerGenerated]
		get
		{
			return b9UmdoWZYdw;
		}
	}

	public LoadCombinationType Type
	{
		[CompilerGenerated]
		get
		{
			return CJKmdkXD18c;
		}
	}

	public string Formula
	{
		get
		{
			IEnumerable<string> values = from kv in A5rmdKg63UL
				where Math.Abs(kv.Value) > 1E-09
				select $"{kv.Key} * {kv.Value:0.##}";
			return string.Join(" + ", values);
		}
	}

	public string this[string string_1]
	{
		get
		{
			if (A5rmdKg63UL.TryGetValue(string_1, out var value))
			{
				return value.ToString("0.##", CultureInfo.InvariantCulture);
			}
			return "";
		}
		set
		{
			if (!double.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out var result) || Math.Abs(result) <= 1E-09)
			{
				A5rmdKg63UL.Remove(string_1);
			}
			else
			{
				A5rmdKg63UL[string_1] = result;
			}
			yCEmdavpwh1("Item[]");
			yCEmdavpwh1("Formula");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public LoadCombinationPreviewRow(LoadCombinationDefinition loadCombinationDefinition_0)
	{
		Name = loadCombinationDefinition_0.Name;
		b9UmdoWZYdw = loadCombinationDefinition_0.State;
		CJKmdkXD18c = loadCombinationDefinition_0.Type;
		f4Zmd4M29jk = ((loadCombinationDefinition_0.State != LoadCombinationState.Ultimate) ? "Serviceability" : "Ultimate");
		foreach (LoadCombinationComponent component in loadCombinationDefinition_0.Components)
		{
			A5rmdKg63UL[component.LoadCaseName] = component.Factor;
		}
	}

	public LoadCombinationDefinition e59mdgtURqR()
	{
		return new LoadCombinationDefinition
		{
			Name = Name,
			State = State,
			Type = Type,
			Components = (from kv in A5rmdKg63UL
				where Math.Abs(kv.Value) > 1E-09
				select new LoadCombinationComponent
				{
					LoadCaseName = kv.Key,
					Factor = kv.Value
				}).ToList()
		};
	}

	protected void yCEmdavpwh1([CallerMemberName] string p = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(p));
	}

	internal static bool CYJxe766bRF97A7bFsH2()
	{
		return hUTpi066DPZIHVCEcGqu == null;
	}
}
