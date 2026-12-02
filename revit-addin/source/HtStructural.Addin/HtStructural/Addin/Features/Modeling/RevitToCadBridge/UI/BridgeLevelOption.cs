using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.RevitToCadBridge.UI;

public sealed class BridgeLevelOption : ObservableObject
{
	private bool b4HevPErvmG = true;

	[CompilerGenerated]
	private long FFsevRV7sHZ;

	[CompilerGenerated]
	private string GlFevJcDF8F = "";

	[CompilerGenerated]
	private double A2gevDb9S6D;

	private static object qCQfdfQjJ93AuxHhC71v;

	public long LevelIdValue
	{
		[CompilerGenerated]
		get
		{
			return FFsevRV7sHZ;
		}
		[CompilerGenerated]
		set
		{
			FFsevRV7sHZ = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return GlFevJcDF8F;
		}
		[CompilerGenerated]
		set
		{
			GlFevJcDF8F = value;
		}
	}

	public double ElevationMm
	{
		[CompilerGenerated]
		get
		{
			return A2gevDb9S6D;
		}
		[CompilerGenerated]
		set
		{
			A2gevDb9S6D = value;
		}
	}

	public string ElevationDisplay
	{
		get
		{
			long num = (long)Math.Round(ElevationMm);
			if (num >= 0L)
			{
				return "+" + num.ToString(CultureInfo.InvariantCulture);
			}
			return num.ToString(CultureInfo.InvariantCulture);
		}
	}

	public bool IsSelected
	{
		get
		{
			return b4HevPErvmG;
		}
		set
		{
			if (b4HevPErvmG != value)
			{
				b4HevPErvmG = value;
				OnPropertyChanged("IsSelected");
			}
		}
	}

	internal static bool u7jFO7QjDft9c2dPKuZk()
	{
		return qCQfdfQjJ93AuxHhC71v == null;
	}
}
