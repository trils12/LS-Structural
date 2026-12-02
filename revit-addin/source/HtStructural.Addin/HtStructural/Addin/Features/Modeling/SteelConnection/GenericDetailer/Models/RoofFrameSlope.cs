using System;
using System.Collections.Generic;
using HtStructural.Addin.Features.Modeling.HtSteel.Core;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

internal sealed class RoofFrameSlope
{
	public double Y;

	public string Name = string.Empty;

	public int l28M6IQamCv;

	public double U3OM6yklkIa;

	public double xSfM6S0F7B1;

	public double W2MM6W2cWIJ;

	public double xBxM68V4NZP;

	public double jwDM65sfMDn;

	public List<HtPart> WLmM6u8wfyS = new List<HtPart>();

	private static object uQHcGGQuVZpnfWF1efWx;

	public V3 Normal => new V3((double)(-l28M6IQamCv) * Math.Sin(U3OM6yklkIa), 0.0, Math.Cos(U3OM6yklkIa));

	public double jn4M60wkK9N(double double_5)
	{
		return W2MM6W2cWIJ - Math.Tan(U3OM6yklkIa) * Math.Abs(xSfM6S0F7B1 - double_5);
	}

	public HtPoint3 AH7M62Hh0iZ(double double_5)
	{
		double num = xBxM68V4NZP + (double)l28M6IQamCv * double_5 * Math.Cos(U3OM6yklkIa);
		return new HtPoint3(num, Y, jn4M60wkK9N(num));
	}

	public double B06M6flcOBQ(double double_5)
	{
		return Math.Abs(double_5 - xBxM68V4NZP) / Math.Cos(U3OM6yklkIa);
	}

	internal static bool SBY0kUQun510pbyIejW4()
	{
		return uQHcGGQuVZpnfWF1efWx == null;
	}
}
