using System;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Beam.MainV2;

public class BeamQuickLayoutGroupItemV2 : ObservableObject
{
	[CompilerGenerated]
	private Action nHVnoF7037F;

	private bool IM5noYJJZGb;

	[CompilerGenerated]
	private string qetnodbvuyV;

	[CompilerGenerated]
	private int zD5nopCwNRK;

	[CompilerGenerated]
	private string KDNnotZWCMf;

	[CompilerGenerated]
	private double ebwnozjP2xG;

	[CompilerGenerated]
	private double dtSnkV1xSKA;

	[CompilerGenerated]
	private double spYnkncR1Ge;

	[CompilerGenerated]
	private int Ix2nksH650a;

	[CompilerGenerated]
	private string i6ynkHSvrY0;

	[CompilerGenerated]
	private bool z1ynkUsQyNb;

	private bool hsdnkL3NvPi = true;

	internal static object VDLGlrhzye8WMT6SmADs;

	internal Action SelectionChangedCallback
	{
		[CompilerGenerated]
		get
		{
			return nHVnoF7037F;
		}
		[CompilerGenerated]
		set
		{
			nHVnoF7037F = value;
		}
	}

	public bool IsSelected
	{
		get
		{
			return IM5noYJJZGb;
		}
		set
		{
			if (IM5noYJJZGb != value)
			{
				IM5noYJJZGb = value;
				OnPropertyChanged("IsSelected");
				SelectionChangedCallback?.Invoke();
			}
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return qetnodbvuyV;
		}
		[CompilerGenerated]
		set
		{
			qetnodbvuyV = value;
		}
	}

	public int Index
	{
		[CompilerGenerated]
		get
		{
			return zD5nopCwNRK;
		}
		[CompilerGenerated]
		set
		{
			zD5nopCwNRK = value;
		}
	}

	public string LevelName
	{
		[CompilerGenerated]
		get
		{
			return KDNnotZWCMf;
		}
		[CompilerGenerated]
		set
		{
			KDNnotZWCMf = value;
		}
	}

	public double TotalLength
	{
		[CompilerGenerated]
		get
		{
			return ebwnozjP2xG;
		}
		[CompilerGenerated]
		set
		{
			ebwnozjP2xG = value;
		}
	}

	public double Width
	{
		[CompilerGenerated]
		get
		{
			return dtSnkV1xSKA;
		}
		[CompilerGenerated]
		set
		{
			dtSnkV1xSKA = value;
		}
	}

	public double Height
	{
		[CompilerGenerated]
		get
		{
			return spYnkncR1Ge;
		}
		[CompilerGenerated]
		set
		{
			spYnkncR1Ge = value;
		}
	}

	public int SpanCount
	{
		[CompilerGenerated]
		get
		{
			return Ix2nksH650a;
		}
		[CompilerGenerated]
		set
		{
			Ix2nksH650a = value;
		}
	}

	public string FilterCategory
	{
		[CompilerGenerated]
		get
		{
			return i6ynkHSvrY0;
		}
		[CompilerGenerated]
		set
		{
			i6ynkHSvrY0 = value;
		}
	}

	public bool HasRebarConfig
	{
		[CompilerGenerated]
		get
		{
			return z1ynkUsQyNb;
		}
		[CompilerGenerated]
		set
		{
			z1ynkUsQyNb = value;
		}
	}

	public bool IsVisible
	{
		get
		{
			return hsdnkL3NvPi;
		}
		set
		{
			hsdnkL3NvPi = value;
			OnPropertyChanged("IsVisible");
		}
	}

	internal static bool noyctqhzShdve3rpmMW5()
	{
		return VDLGlrhzye8WMT6SmADs == null;
	}
}
