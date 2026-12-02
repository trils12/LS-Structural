using System;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Numbering.DanhSoToHopDam;

public class BeamSectionFilterItem : ObservableObject
{
	[CompilerGenerated]
	private string qgOU6BCYs2M = "";

	[CompilerGenerated]
	private int lukU6G6aZvB;

	private bool aJFU6hpJZ5Q = true;

	[CompilerGenerated]
	private Action? FekU6wBprY8;

	internal static object hpxZ77wBD2WKDHWimhvh;

	public string SectionName
	{
		[CompilerGenerated]
		get
		{
			return qgOU6BCYs2M;
		}
		[CompilerGenerated]
		set
		{
			qgOU6BCYs2M = value;
		}
	}

	public int BeamCount
	{
		[CompilerGenerated]
		get
		{
			return lukU6G6aZvB;
		}
		[CompilerGenerated]
		set
		{
			lukU6G6aZvB = value;
		}
	}

	public bool IsChecked
	{
		get
		{
			return aJFU6hpJZ5Q;
		}
		set
		{
			if (aJFU6hpJZ5Q != value)
			{
				aJFU6hpJZ5Q = value;
				OnPropertyChanged("IsChecked");
				OnChanged?.Invoke();
			}
		}
	}

	public Action? OnChanged
	{
		[CompilerGenerated]
		get
		{
			return FekU6wBprY8;
		}
		[CompilerGenerated]
		set
		{
			FekU6wBprY8 = value;
		}
	}

	public string DisplayText => $"{SectionName} ({BeamCount})";

	internal static bool K4PSkHwBb3X2IcmnnEM9()
	{
		return hpxZ77wBD2WKDHWimhvh == null;
	}
}
