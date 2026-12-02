using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Rebar.Column.Main;

public class DrawingStyleSettings
{
	[CompilerGenerated]
	private double s1PnQ3bG9Bo = 2.0;

	[CompilerGenerated]
	private bool DxTnQZ7d0y4;

	[CompilerGenerated]
	private bool X3unQPAoPhe = true;

	[CompilerGenerated]
	private Dictionary<string, double[]> ciAnQRbSQrn = new Dictionary<string, double[]>();

	[CompilerGenerated]
	private Dictionary<string, double> zqHnQJfkwYC = new Dictionary<string, double>();

	[CompilerGenerated]
	private Dictionary<string, List<object>> xbQnQDADldM = new Dictionary<string, List<object>>();

	private static object J8iE9WhA8yfj1XFaLRHU;

	public double TextMm
	{
		[CompilerGenerated]
		get
		{
			return s1PnQ3bG9Bo;
		}
		[CompilerGenerated]
		set
		{
			s1PnQ3bG9Bo = value;
		}
	}

	public bool OneLayoutPerFrame
	{
		[CompilerGenerated]
		get
		{
			return DxTnQZ7d0y4;
		}
		[CompilerGenerated]
		set
		{
			DxTnQZ7d0y4 = value;
		}
	}

	public bool SeparateScheduleFrame
	{
		[CompilerGenerated]
		get
		{
			return X3unQPAoPhe;
		}
		[CompilerGenerated]
		set
		{
			X3unQPAoPhe = value;
		}
	}

	public Dictionary<string, double[]> Scales
	{
		[CompilerGenerated]
		get
		{
			return ciAnQRbSQrn;
		}
		[CompilerGenerated]
		set
		{
			ciAnQRbSQrn = value;
		}
	}

	public Dictionary<string, double> BlockOver
	{
		[CompilerGenerated]
		get
		{
			return zqHnQJfkwYC;
		}
		[CompilerGenerated]
		set
		{
			zqHnQJfkwYC = value;
		}
	}

	public Dictionary<string, List<object>> Layers
	{
		[CompilerGenerated]
		get
		{
			return xbQnQDADldM;
		}
		[CompilerGenerated]
		set
		{
			xbQnQDADldM = value;
		}
	}

	[JsonIgnore]
	public double NoteTextHeightMm => Math.Max(0.8, TextMm);

	[JsonIgnore]
	public double SubTitleTextHeightMm => Math.Max(1.0, TextMm * 1.1);

	[JsonIgnore]
	public double TitleTextHeightMm => Math.Max(1.2, TextMm * 1.5);

	[JsonIgnore]
	public double ScaleBlockTag
	{
		get
		{
			if (BlockOver == null || !BlockOver.TryGetValue("tag", out var value) || value <= 0.0)
			{
				return 1.0;
			}
			return value;
		}
	}

	[JsonIgnore]
	public double ScaleBlockGrid
	{
		get
		{
			if (BlockOver != null && BlockOver.TryGetValue("grid", out var value) && !(value <= 0.0))
			{
				return value;
			}
			return 1.0;
		}
	}

	[JsonIgnore]
	public double ScaleBlockThep
	{
		get
		{
			if (BlockOver != null && BlockOver.TryGetValue("thep", out var value) && !(value <= 0.0))
			{
				return value;
			}
			return 1.0;
		}
	}

	internal static bool VGv8ANhA5nH1Tfr8GCe8()
	{
		return J8iE9WhA8yfj1XFaLRHU == null;
	}
}
