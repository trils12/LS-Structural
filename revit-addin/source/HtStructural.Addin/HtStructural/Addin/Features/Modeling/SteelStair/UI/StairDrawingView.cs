using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Windows;
using HtStructural.Addin.Features.Modeling.SteelStair.Models;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;

namespace HtStructural.Addin.Features.Modeling.SteelStair.UI;

public sealed class StairDrawingView
{
	[CompilerGenerated]
	private string vUEe8SqZv07 = string.Empty;

	[CompilerGenerated]
	private string TPne8WU9i1W = string.Empty;

	[CompilerGenerated]
	private string SBGe88tyq4f = string.Empty;

	[CompilerGenerated]
	private StairViewKind qhRe85RDrA9;

	[CompilerGenerated]
	private int R3te8uBQu6F = 50;

	[CompilerGenerated]
	private int CDKe81AX0NT;

	[CompilerGenerated]
	private readonly DrawingScene Pl4e87KDjFg = new DrawingScene();

	[CompilerGenerated]
	private readonly List<StairAnnotation> JVEe8Oqo5yC = new List<StairAnnotation>();

	[CompilerGenerated]
	private readonly List<StairDrawingGrip> xUDe8qEWtFk = new List<StairDrawingGrip>();

	[CompilerGenerated]
	private readonly List<StairPartHitRegion> oJGe8gW31Ro = new List<StairPartHitRegion>();

	private static object DPYSiuQ3PlNTd72Au7c5;

	public string Key
	{
		[CompilerGenerated]
		get
		{
			return vUEe8SqZv07;
		}
		[CompilerGenerated]
		set
		{
			vUEe8SqZv07 = value;
		}
	}

	public string Title
	{
		[CompilerGenerated]
		get
		{
			return TPne8WU9i1W;
		}
		[CompilerGenerated]
		set
		{
			TPne8WU9i1W = value;
		}
	}

	public string Subtitle
	{
		[CompilerGenerated]
		get
		{
			return SBGe88tyq4f;
		}
		[CompilerGenerated]
		set
		{
			SBGe88tyq4f = value;
		}
	}

	public StairViewKind Kind
	{
		[CompilerGenerated]
		get
		{
			return qhRe85RDrA9;
		}
		[CompilerGenerated]
		set
		{
			qhRe85RDrA9 = value;
		}
	}

	public int Scale
	{
		[CompilerGenerated]
		get
		{
			return R3te8uBQu6F;
		}
		[CompilerGenerated]
		set
		{
			R3te8uBQu6F = value;
		}
	}

	public int Order
	{
		[CompilerGenerated]
		get
		{
			return CDKe81AX0NT;
		}
		[CompilerGenerated]
		set
		{
			CDKe81AX0NT = value;
		}
	}

	public DrawingScene Scene
	{
		[CompilerGenerated]
		get
		{
			return Pl4e87KDjFg;
		}
	}

	public List<StairAnnotation> Annotations
	{
		[CompilerGenerated]
		get
		{
			return JVEe8Oqo5yC;
		}
	}

	public List<StairDrawingGrip> Grips
	{
		[CompilerGenerated]
		get
		{
			return xUDe8qEWtFk;
		}
	}

	public List<StairPartHitRegion> PartHits
	{
		[CompilerGenerated]
		get
		{
			return oJGe8gW31Ro;
		}
	}

	public string DisplayName
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(Subtitle))
			{
				return Title + " - " + Subtitle;
			}
			return Title;
		}
	}

	public override string ToString()
	{
		return $"{DisplayName} (1:{Scale})";
	}

	public Rect bZge8yv7fnc()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		Rect result = SceneBoundsHelper.tWJe8opLORo(Scene);
		foreach (StairAnnotation annotation in Annotations)
		{
			Rect bounds = annotation.Bounds;
			if (!bounds.IsEmpty)
			{
				result.Union(annotation.Bounds);
			}
		}
		return result;
	}

	internal static bool PJTD4yQ3R1ycM6hJOhin()
	{
		return DPYSiuQ3PlNTd72Au7c5 == null;
	}
}
