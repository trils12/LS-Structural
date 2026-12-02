using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.Truss.UI;

public sealed class GussetJointDetail
{
	[CompilerGenerated]
	private int lOslRrUKeJi;

	[CompilerGenerated]
	private string pXdlRXoWBLU;

	[CompilerGenerated]
	private string qHxlR0qWBuN;

	[CompilerGenerated]
	private string jE8lR2XamMd;

	[CompilerGenerated]
	private TrussPoint2D YWolRfmwBZh;

	[CompilerGenerated]
	private TrussPoint2D[] hjelRIPNEa1;

	[CompilerGenerated]
	private List<GussetMemberStub> fMdlRykZWZJ = new List<GussetMemberStub>();

	[CompilerGenerated]
	private double foqlRSAU8EZ;

	[CompilerGenerated]
	private double LFAlRWURwCd;

	[CompilerGenerated]
	private double qo9lR8AAfOf;

	[CompilerGenerated]
	private double EWWlR5QH79k;

	[CompilerGenerated]
	private string i7glRuDQkbt;

	[CompilerGenerated]
	private List<string> XUwlR1aPmfY = new List<string>();

	private static object f47iwgQhG55ZfFodhR7l;

	public int NodeId
	{
		[CompilerGenerated]
		get
		{
			return lOslRrUKeJi;
		}
		[CompilerGenerated]
		set
		{
			lOslRrUKeJi = value;
		}
	}

	public string NodeKey
	{
		[CompilerGenerated]
		get
		{
			return pXdlRXoWBLU;
		}
		[CompilerGenerated]
		set
		{
			pXdlRXoWBLU = value;
		}
	}

	public string NodeType
	{
		[CompilerGenerated]
		get
		{
			return qHxlR0qWBuN;
		}
		[CompilerGenerated]
		set
		{
			qHxlR0qWBuN = value;
		}
	}

	public string PlateMark
	{
		[CompilerGenerated]
		get
		{
			return jE8lR2XamMd;
		}
		[CompilerGenerated]
		set
		{
			jE8lR2XamMd = value;
		}
	}

	public TrussPoint2D NodeGlobal
	{
		[CompilerGenerated]
		get
		{
			return YWolRfmwBZh;
		}
		[CompilerGenerated]
		set
		{
			YWolRfmwBZh = value;
		}
	}

	public TrussPoint2D[] PlatePolygon
	{
		[CompilerGenerated]
		get
		{
			return hjelRIPNEa1;
		}
		[CompilerGenerated]
		set
		{
			hjelRIPNEa1 = value;
		}
	}

	public List<GussetMemberStub> Stubs
	{
		[CompilerGenerated]
		get
		{
			return fMdlRykZWZJ;
		}
		[CompilerGenerated]
		set
		{
			fMdlRykZWZJ = value;
		}
	}

	public double PlateThicknessMm
	{
		[CompilerGenerated]
		get
		{
			return foqlRSAU8EZ;
		}
		[CompilerGenerated]
		set
		{
			foqlRSAU8EZ = value;
		}
	}

	public double PlateWidthMm
	{
		[CompilerGenerated]
		get
		{
			return LFAlRWURwCd;
		}
		[CompilerGenerated]
		set
		{
			LFAlRWURwCd = value;
		}
	}

	public double PlateHeightMm
	{
		[CompilerGenerated]
		get
		{
			return qo9lR8AAfOf;
		}
		[CompilerGenerated]
		set
		{
			qo9lR8AAfOf = value;
		}
	}

	public double PlateWeightKg
	{
		[CompilerGenerated]
		get
		{
			return EWWlR5QH79k;
		}
		[CompilerGenerated]
		set
		{
			EWWlR5QH79k = value;
		}
	}

	public string Signature
	{
		[CompilerGenerated]
		get
		{
			return i7glRuDQkbt;
		}
		[CompilerGenerated]
		set
		{
			i7glRuDQkbt = value;
		}
	}

	public List<string> MirrorOfKeys
	{
		[CompilerGenerated]
		get
		{
			return XUwlR1aPmfY;
		}
		[CompilerGenerated]
		set
		{
			XUwlR1aPmfY = value;
		}
	}

	public string TitleText
	{
		get
		{
			if (MirrorOfKeys.Count != 0)
			{
				return $"CHI TIẾT NÚT {NodeKey} (đối xứng {string.Join(", ", MirrorOfKeys)})";
			}
			return "CHI TIẾT NÚT " + NodeKey;
		}
	}

	internal static bool ACAZSWQhhp0AsYFPVtqB()
	{
		return f47iwgQhG55ZfFodhR7l == null;
	}
}
