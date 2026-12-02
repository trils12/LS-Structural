using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Rebar.Beam.DamGayKhuc2D.Models;

public class PolylineBeamSectionCut
{
	[CompilerGenerated]
	private int lwmeJLAZUbF;

	[CompilerGenerated]
	private string zbSeJCRb26D = string.Empty;

	[CompilerGenerated]
	private bool sMIeJiYO4Uo = true;

	[CompilerGenerated]
	private bool m7UeJedaTkX;

	[CompilerGenerated]
	private string Qv3eJlUQ9sq = string.Empty;

	[CompilerGenerated]
	private int f2LeJMNkof4;

	[CompilerGenerated]
	private double g9QeJ9Bctvm = 0.5;

	[CompilerGenerated]
	private string XbReJxYYyOL = string.Empty;

	[CompilerGenerated]
	private double QcMeJm7cwdu;

	[CompilerGenerated]
	private double uDweJjVBp0V;

	private static object lcWkSXQm5HguydDRoU86;

	public int CutIndex
	{
		[CompilerGenerated]
		get
		{
			return lwmeJLAZUbF;
		}
		[CompilerGenerated]
		set
		{
			lwmeJLAZUbF = value;
		}
	}

	public string DisplayLabel
	{
		[CompilerGenerated]
		get
		{
			return zbSeJCRb26D;
		}
		[CompilerGenerated]
		set
		{
			zbSeJCRb26D = value;
		}
	}

	public string CutLabel
	{
		get
		{
			if (string.IsNullOrWhiteSpace(DisplayLabel))
			{
				return $"{CutIndex + 1}";
			}
			return DisplayLabel;
		}
	}

	public bool IsUniqueRepresentative
	{
		[CompilerGenerated]
		get
		{
			return sMIeJiYO4Uo;
		}
		[CompilerGenerated]
		set
		{
			sMIeJiYO4Uo = value;
		}
	}

	public bool SuppressedOnMcd
	{
		[CompilerGenerated]
		get
		{
			return m7UeJedaTkX;
		}
		[CompilerGenerated]
		set
		{
			m7UeJedaTkX = value;
		}
	}

	public string SectionSignature
	{
		[CompilerGenerated]
		get
		{
			return Qv3eJlUQ9sq;
		}
		[CompilerGenerated]
		set
		{
			Qv3eJlUQ9sq = value;
		}
	}

	public int SegmentIndex
	{
		[CompilerGenerated]
		get
		{
			return f2LeJMNkof4;
		}
		[CompilerGenerated]
		set
		{
			f2LeJMNkof4 = value;
		}
	}

	public double RatioAlongSegment
	{
		[CompilerGenerated]
		get
		{
			return g9QeJ9Bctvm;
		}
		[CompilerGenerated]
		set
		{
			g9QeJ9Bctvm = value;
		}
	}

	public string ZoneHint
	{
		[CompilerGenerated]
		get
		{
			return XbReJxYYyOL;
		}
		[CompilerGenerated]
		set
		{
			XbReJxYYyOL = value;
		}
	}

	public double OffsetXScene
	{
		[CompilerGenerated]
		get
		{
			return QcMeJm7cwdu;
		}
		[CompilerGenerated]
		set
		{
			QcMeJm7cwdu = value;
		}
	}

	public double OffsetYScene
	{
		[CompilerGenerated]
		get
		{
			return uDweJjVBp0V;
		}
		[CompilerGenerated]
		set
		{
			uDweJjVBp0V = value;
		}
	}

	internal static bool lO1YAbQmubdvjAs5HvE3()
	{
		return lcWkSXQm5HguydDRoU86 == null;
	}
}
