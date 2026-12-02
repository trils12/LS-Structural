using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.Truss.Models;

namespace HtStructural.Addin.Features.Modeling.Truss.UI;

public class CustomWebLink
{
	[CompilerGenerated]
	private CustomWebLinkKind i9slZ2fyTwR;

	[CompilerGenerated]
	private int wDElZfegtwy;

	[CompilerGenerated]
	private int cQNlZIhSZ8K;

	[CompilerGenerated]
	private TrussMemberType q1klZylNeal;

	[CompilerGenerated]
	private double NlylZSf6DY8;

	[CompilerGenerated]
	private double loAlZWsYAPV;

	[CompilerGenerated]
	private TrussMemberType IJwlZ8AYEHe = TrussMemberType.DiagonalWeb;

	[CompilerGenerated]
	private string aEKlZ5OgTRx = string.Empty;

	internal static object wkiXBlQGBD91snt5kTbe;

	public CustomWebLinkKind Kind
	{
		[CompilerGenerated]
		get
		{
			return i9slZ2fyTwR;
		}
		[CompilerGenerated]
		set
		{
			i9slZ2fyTwR = value;
		}
	}

	public int NodeAId
	{
		[CompilerGenerated]
		get
		{
			return wDElZfegtwy;
		}
		[CompilerGenerated]
		set
		{
			wDElZfegtwy = value;
		}
	}

	public int NodeBId
	{
		[CompilerGenerated]
		get
		{
			return cQNlZIhSZ8K;
		}
		[CompilerGenerated]
		set
		{
			cQNlZIhSZ8K = value;
		}
	}

	public TrussMemberType TargetMemberType
	{
		[CompilerGenerated]
		get
		{
			return q1klZylNeal;
		}
		[CompilerGenerated]
		set
		{
			q1klZylNeal = value;
		}
	}

	public double TargetHintXRatio
	{
		[CompilerGenerated]
		get
		{
			return NlylZSf6DY8;
		}
		[CompilerGenerated]
		set
		{
			NlylZSf6DY8 = value;
		}
	}

	public double TargetHintYRatio
	{
		[CompilerGenerated]
		get
		{
			return loAlZWsYAPV;
		}
		[CompilerGenerated]
		set
		{
			loAlZWsYAPV = value;
		}
	}

	public TrussMemberType Type
	{
		[CompilerGenerated]
		get
		{
			return IJwlZ8AYEHe;
		}
		[CompilerGenerated]
		set
		{
			IJwlZ8AYEHe = value;
		}
	}

	public string DisplayText
	{
		[CompilerGenerated]
		get
		{
			return aEKlZ5OgTRx;
		}
		[CompilerGenerated]
		set
		{
			aEKlZ5OgTRx = value;
		}
	}

	public string Key
	{
		get
		{
			if (Kind == CustomWebLinkKind.NodeToMemberPerpendicular)
			{
				return $"P{NodeAId}-{TargetMemberType}-{TargetHintXRatio:F3}-{TargetHintYRatio:F3}";
			}
			if (NodeAId >= NodeBId)
			{
				return $"{NodeBId}-{NodeAId}";
			}
			return $"{NodeAId}-{NodeBId}";
		}
	}

	public override string ToString()
	{
		return DisplayText;
	}

	internal static bool rVkj7GQGGNWoxCMvsIJ2()
	{
		return wkiXBlQGBD91snt5kTbe == null;
	}
}
