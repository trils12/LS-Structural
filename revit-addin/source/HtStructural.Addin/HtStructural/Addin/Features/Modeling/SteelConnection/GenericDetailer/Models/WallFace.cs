using System;
using System.Collections.Generic;
using HtStructural.Addin.Features.Modeling.HtSteel.Core;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

internal sealed class WallFace
{
	public string Code = "A";

	public string Title = string.Empty;

	public bool v1FMrIaymyh;

	public int KUbMryfLZB0;

	public double hU2MrSZCr64;

	public double R3hMrWwPfMk;

	public List<WallFaceStation> kYsMr8OSCcG = new List<WallFaceStation>();

	public Func<double, double> TopZ = (double _) => 0.0;

	internal static object sktR0oQuNrOeWCtb0UB5;

	public V3 N
	{
		get
		{
			if (!v1FMrIaymyh)
			{
				return new V3(KUbMryfLZB0, 0.0, 0.0);
			}
			return new V3(0.0, KUbMryfLZB0, 0.0);
		}
	}

	public V3 U
	{
		get
		{
			if (!v1FMrIaymyh)
			{
				return new V3(0.0, 1.0, 0.0);
			}
			return new V3(1.0, 0.0, 0.0);
		}
	}

	public double UMin
	{
		get
		{
			if (kYsMr8OSCcG.Count > 0)
			{
				return kYsMr8OSCcG[0].U;
			}
			return 0.0;
		}
	}

	public double UMax
	{
		get
		{
			if (kYsMr8OSCcG.Count > 0)
			{
				return kYsMr8OSCcG[kYsMr8OSCcG.Count - 1].U;
			}
			return 0.0;
		}
	}

	public HtPoint3 Point(double u, double z, double outOffset)
	{
		if (v1FMrIaymyh)
		{
			return new HtPoint3(u, hU2MrSZCr64 + (double)KUbMryfLZB0 * outOffset, z);
		}
		return new HtPoint3(hU2MrSZCr64 + (double)KUbMryfLZB0 * outOffset, u, z);
	}

	internal static bool P93BOxQucv1rqGxdI7FQ()
	{
		return sktR0oQuNrOeWCtb0UB5 == null;
	}
}
