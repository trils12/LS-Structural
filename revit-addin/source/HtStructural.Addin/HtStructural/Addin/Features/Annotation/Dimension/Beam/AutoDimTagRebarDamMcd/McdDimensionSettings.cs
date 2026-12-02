using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Annotation.Dimension.Beam.AutoDimTagRebarDamMcd;

public class McdDimensionSettings
{
	[CompilerGenerated]
	private Element oGfUghgGnyI;

	[CompilerGenerated]
	private double Nt7UgwxBsy5;

	[CompilerGenerated]
	private double Ag7UgQkAT4C;

	[CompilerGenerated]
	private double udUUg6RuGPw;

	[CompilerGenerated]
	private double oClUgr6OKDc;

	[CompilerGenerated]
	private bool igsUgXkiKdN = true;

	[CompilerGenerated]
	private List<SupportAnchorPoint> zrPUg0byctn;

	private static object IX3WhZwwTuASkfiEHeuR;

	public Element DimensionType
	{
		[CompilerGenerated]
		get
		{
			return oGfUghgGnyI;
		}
		[CompilerGenerated]
		set
		{
			oGfUghgGnyI = value;
		}
	}

	public double DimLevel1Offset
	{
		[CompilerGenerated]
		get
		{
			return Nt7UgwxBsy5;
		}
		[CompilerGenerated]
		set
		{
			Nt7UgwxBsy5 = value;
		}
	}

	public double DimLevel2Offset
	{
		[CompilerGenerated]
		get
		{
			return Ag7UgQkAT4C;
		}
		[CompilerGenerated]
		set
		{
			Ag7UgQkAT4C = value;
		}
	}

	public double DimLevel3Offset
	{
		[CompilerGenerated]
		get
		{
			return udUUg6RuGPw;
		}
		[CompilerGenerated]
		set
		{
			udUUg6RuGPw = value;
		}
	}

	public double BeamHeightDimOffset
	{
		[CompilerGenerated]
		get
		{
			return oClUgr6OKDc;
		}
		[CompilerGenerated]
		set
		{
			oClUgr6OKDc = value;
		}
	}

	public bool SkipMidZoneStirrups
	{
		[CompilerGenerated]
		get
		{
			return igsUgXkiKdN;
		}
		[CompilerGenerated]
		set
		{
			igsUgXkiKdN = value;
		}
	}

	public List<SupportAnchorPoint> FoundationAnchors
	{
		[CompilerGenerated]
		get
		{
			return zrPUg0byctn;
		}
		[CompilerGenerated]
		set
		{
			zrPUg0byctn = value;
		}
	}

	internal static bool EMdKcyww3QrNrBBg642B()
	{
		return IX3WhZwwTuASkfiEHeuR == null;
	}
}
