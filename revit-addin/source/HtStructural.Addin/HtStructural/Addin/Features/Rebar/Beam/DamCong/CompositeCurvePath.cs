using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Rebar.Beam.DamCong;

internal class CompositeCurvePath
{
	[CompilerGenerated]
	private readonly List<Curve> WnfexFuPXIS;

	[CompilerGenerated]
	private readonly double YffexYoAJ2K;

	private readonly List<double> JXuexdmwfFA;

	internal static object doyHL3Q9ziVf1N9bwP74;

	public List<Curve> Curves
	{
		[CompilerGenerated]
		get
		{
			return WnfexFuPXIS;
		}
	}

	public double TotalLength
	{
		[CompilerGenerated]
		get
		{
			return YffexYoAJ2K;
		}
	}

	public CompositeCurvePath(List<Curve> list_2)
	{
		WnfexFuPXIS = list_2 ?? new List<Curve>();
		JXuexdmwfFA = new List<double>();
		double num = 0.0;
		foreach (Curve curf in Curves)
		{
			num += curf.Length;
			JXuexdmwfFA.Add(num);
		}
		YffexYoAJ2K = num;
	}

	public XYZ gtKexkekw80(double double_1)
	{
		if (Curves.Count != 0)
		{
			if (double_1 > 0.0)
			{
				if (double_1 < TotalLength)
				{
					for (int i = 0; i < Curves.Count; i++)
					{
						double num = ((i == 0) ? 0.0 : JXuexdmwfFA[i - 1]);
						double num2 = JXuexdmwfFA[i];
						if (!(double_1 > num2))
						{
							double num3 = double_1 - num;
							double parameter = ((Curves[i].Length <= 1E-06) ? 0.0 : (num3 / Curves[i].Length));
							return Curves[i].Evaluate(parameter, normalized: true);
						}
					}
					return Curves[Curves.Count - 1].Evaluate(1.0, normalized: true);
				}
				return Curves[Curves.Count - 1].Evaluate(1.0, normalized: true);
			}
			return Curves[0].Evaluate(0.0, normalized: true);
		}
		return XYZ.Zero;
	}

	public XYZ kCUexABEgWy(double double_1)
	{
		if (Curves.Count == 0)
		{
			return XYZ.BasisX;
		}
		if (double_1 > 0.0)
		{
			if (double_1 < TotalLength)
			{
				for (int i = 0; i < Curves.Count; i++)
				{
					double num = ((i != 0) ? JXuexdmwfFA[i - 1] : 0.0);
					double num2 = JXuexdmwfFA[i];
					if (!(double_1 > num2))
					{
						double num3 = double_1 - num;
						double parameter = ((!(Curves[i].Length <= 1E-06)) ? (num3 / Curves[i].Length) : 0.0);
						return Curves[i].ComputeDerivatives(parameter, normalized: true).BasisX.Normalize();
					}
				}
				return Curves[Curves.Count - 1].ComputeDerivatives(1.0, normalized: true).BasisX.Normalize();
			}
			return Curves[Curves.Count - 1].ComputeDerivatives(1.0, normalized: true).BasisX.Normalize();
		}
		return Curves[0].ComputeDerivatives(0.0, normalized: true).BasisX.Normalize();
	}

	internal static bool newYMyQxVQssms1w4gRF()
	{
		return doyHL3Q9ziVf1N9bwP74 == null;
	}
}
