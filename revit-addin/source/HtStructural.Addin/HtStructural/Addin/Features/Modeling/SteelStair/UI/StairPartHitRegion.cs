using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Windows;

namespace HtStructural.Addin.Features.Modeling.SteelStair.UI;

public sealed class StairPartHitRegion
{
	[CompilerGenerated]
	private string US4e8Ps6vyU = string.Empty;

	[CompilerGenerated]
	private string QYye8RX62Qd = string.Empty;

	[CompilerGenerated]
	private StairPart cgFe8JLEo1Q;

	[CompilerGenerated]
	private readonly List<Point> Pmqe8D9XZFN = new List<Point>();

	[CompilerGenerated]
	private Rect jnbe8bXDA7I = Rect.Empty;

	[CompilerGenerated]
	private double zMYe8vL5C49;

	private static object S9IGCYQ3j9wKvHeD3q2e;

	public string PartId
	{
		[CompilerGenerated]
		get
		{
			return US4e8Ps6vyU;
		}
		[CompilerGenerated]
		set
		{
			US4e8Ps6vyU = value;
		}
	}

	public string Mark
	{
		[CompilerGenerated]
		get
		{
			return QYye8RX62Qd;
		}
		[CompilerGenerated]
		set
		{
			QYye8RX62Qd = value;
		}
	}

	public StairPart Part
	{
		[CompilerGenerated]
		get
		{
			return cgFe8JLEo1Q;
		}
		[CompilerGenerated]
		set
		{
			cgFe8JLEo1Q = value;
		}
	}

	public List<Point> Hull
	{
		[CompilerGenerated]
		get
		{
			return Pmqe8D9XZFN;
		}
	}

	public Rect Bounds
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return jnbe8bXDA7I;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			jnbe8bXDA7I = value;
		}
	}

	public double Area
	{
		[CompilerGenerated]
		get
		{
			return zMYe8vL5C49;
		}
		[CompilerGenerated]
		set
		{
			zMYe8vL5C49 = value;
		}
	}

	public Point Center
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			Rect bounds = Bounds;
			if (bounds.IsEmpty)
			{
				return default;
			}
			bounds = Bounds;
			double left = bounds.Left;
			bounds = Bounds;
			double num = left + bounds.Width / 2.0;
			bounds = Bounds;
			double top = bounds.Top;
			bounds = Bounds;
			return new Point(num, top + bounds.Height / 2.0);
		}
	}

	public bool Contains(Point p, double tol)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		Rect bounds = Bounds;
		if (!bounds.IsEmpty)
		{
			Rect bounds2 = Bounds;
			bounds2.Inflate(tol, tol);
			if (!bounds2.Contains(p))
			{
				return false;
			}
			if (Hull.Count >= 3)
			{
				for (int i = 0; i < Hull.Count; i++)
				{
					Point val = Hull[i];
					Point val2 = Hull[(i + 1) % Hull.Count];
					double num = val2.X - val.X;
					double num2 = val2.Y - val.Y;
					double num3 = Math.Sqrt(num * num + num2 * num2);
					if (!(num3 < 1E-09) && (num * (p.Y - val.Y) - num2 * (p.X - val.X)) / num3 < 0.0 - tol)
					{
						return false;
					}
				}
				return true;
			}
			return true;
		}
		return false;
	}

	public StairPartHitRegion()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
	}

	internal static bool rCsGYNQ3NoKiGJgR1Csy()
	{
		return S9IGCYQ3j9wKvHeD3q2e == null;
	}
}
