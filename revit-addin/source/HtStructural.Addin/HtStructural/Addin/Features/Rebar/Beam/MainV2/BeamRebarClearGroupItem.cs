using System;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Beam.MainV2;

public class BeamRebarClearGroupItem : ObservableObject
{
	private bool aV8syAQin1l;

	[CompilerGenerated]
	private readonly BeamGroupModelV2 Kk2syFchKoe;

	private static object utMquJw9PE4tsRJM7yv4;

	public bool IsSelected
	{
		get
		{
			return aV8syAQin1l;
		}
		set
		{
			aV8syAQin1l = value;
			OnPropertyChanged("IsSelected");
		}
	}

	public BeamGroupModelV2 Group
	{
		[CompilerGenerated]
		get
		{
			return Kk2syFchKoe;
		}
	}

	public string Name
	{
		get
		{
			BeamGroupModelV2 beamGroupModelV2 = Group;
			object obj;
			if (beamGroupModelV2 == null)
			{
				obj = null;
			}
			else
			{
				obj = beamGroupModelV2.Name;
				if (obj != null)
				{
					goto IL_001b;
				}
			}
			obj = "";
			goto IL_001b;
			IL_001b:
			return (string)obj;
		}
	}

	public string Info
	{
		get
		{
			if (Group != null && Group.Spans != null)
			{
				return $"{Group.Spans.Count} nhip, kich thuoc {(int)Math.Round(Group.BeamWidth)}x{(int)Math.Round(Group.BeamHeight)}";
			}
			return "";
		}
	}

	public BeamRebarClearGroupItem(BeamGroupModelV2 beamGroupModelV2_1)
	{
		Kk2syFchKoe = beamGroupModelV2_1;
	}

	internal static bool NfeK2xw9RCg7fs5NbD3p()
	{
		return utMquJw9PE4tsRJM7yv4 == null;
	}
}
