using System;
using System.Collections.Generic;
using System.Linq;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.Engine;

public static class WallDemandEvaluator
{
	internal static object z4JytC6gJbNXtJZ9BD0f;

	public static WallDemandEvaluation Evaluate(DiscretizedSection section, ConcreteMaterial concrete, InteractionSurfaceSolver solver, object rawDemand, bool considerSecondOrder, double l0, double phiL, WallSteelMaterial steel = null, double? memberLength = null, double? effectiveLengthY = null, bool alreadyPDelta = false, bool determinate = false, bool subtractConcrete = true, bool reduceConcreteLimit = true)
	{
		if (rawDemand == null || ((Array)rawDemand).Length != 3)
		{
			throw new ArgumentException("Nội lực phải gồm N, Mx, My.", "rawDemand");
		}
		for (int i = 0; i < ((Array)rawDemand).Length; i++)
		{
			double d = ((double[])rawDemand)[i];
			if (double.IsNaN(d) || double.IsInfinity(d))
			{
				throw new ArgumentException("Nội lực đầu vào phải hữu hạn.", "rawDemand");
			}
		}
		double num = memberLength ?? l0;
		double num2 = effectiveLengthY ?? l0;
		if (!considerSecondOrder || alreadyPDelta || (l0 > 0.0 && !(num2 <= 0.0)))
		{
			double num3 = ueRNlb77hTw(section, bool_0: true);
			double num4 = ueRNlb77hTw(section, bool_0: false);
			double num5 = SlendernessCalculator.sdWNlHQ5hLq(num, num3);
			double num6 = SlendernessCalculator.sdWNlHQ5hLq(num, num4);
			bool flag;
			double num7 = ((!(flag = ((double[])rawDemand)[0] < 0.0)) ? 0.0 : (Math.Abs(((double[])rawDemand)[0]) * num5));
			double num8 = ((!flag) ? 0.0 : (Math.Abs(((double[])rawDemand)[0]) * num6));
			List<double> list = X17NlDso6Ir(((double[])rawDemand)[1], num7, determinate);
			List<double> list2 = X17NlDso6Ir(((double[])rawDemand)[2], num8, determinate);
			WallDemandEvaluation wallDemandEvaluation2 = null;
			foreach (double item in list)
			{
				foreach (double item2 in list2)
				{
					SlendernessResult slendernessResult = SlendernessCalculator.nOgNlsYKmOg(section, concrete, ((double[])rawDemand)[0], item, l0, "x", phiL);
					SlendernessResult slendernessResult2 = SlendernessCalculator.nOgNlsYKmOg(section, concrete, ((double[])rawDemand)[0], item2, num2, "y", phiL);
					double num9 = ((considerSecondOrder && !alreadyPDelta) ? slendernessResult.Eta : 1.0);
					double num10 = ((considerSecondOrder && !alreadyPDelta) ? slendernessResult2.Eta : 1.0);
					if (alreadyPDelta || !considerSecondOrder)
					{
						double eta = 1.0;
						slendernessResult2.Eta = 1.0;
						slendernessResult.Eta = eta;
						string note = (slendernessResult2.Note = ((!alreadyPDelta) ? "Không khuếch đại η; vẫn xét lệch tâm và hiển thị độ mảnh." : "Nội lực đã xét P–Delta; η = 1, không khuếch đại lần hai."));
						slendernessResult.Note = note;
					}
					double[] array = new double[3]
					{
						((double[])rawDemand)[0],
						item * num9,
						item2 * num10
					};
					InteractionCheckResult interactionCheckResult = solver.D2PNLE55ACw(array);
					if (steel != null)
					{
						if (interactionCheckResult.DCR > 1.000001)
						{
							double[] object_ = ((interactionCheckResult.Capacity != null && interactionCheckResult.Capacity.Length == 3 && !double.IsNaN(interactionCheckResult.Capacity[0])) ? interactionCheckResult.Capacity : array);
							interactionCheckResult.Strain = StrainEquilibriumSolver.tBANlas8AUJ(section, concrete, steel, object_, subtractConcrete, reduceConcreteLimit);
							if (interactionCheckResult.Strain != null)
							{
								interactionCheckResult.Strain.Note = "Demand vuot mat tuong tac (DCR > 1.0); hien thi bien dang tai suc khang Capacity MRd.";
							}
						}
						else
						{
							interactionCheckResult.Strain = StrainEquilibriumSolver.tBANlas8AUJ(section, concrete, steel, array, subtractConcrete, reduceConcreteLimit);
						}
					}
					double num11 = Severity(interactionCheckResult);
					if (wallDemandEvaluation2 == null || num11 > Severity(wallDemandEvaluation2.DCR))
					{
						WallDemandEvaluation wallDemandEvaluation3 = new WallDemandEvaluation();
						wallDemandEvaluation3.RawDemand = (double[])((Array)rawDemand).Clone();
						wallDemandEvaluation3.BeforeAmplification = new double[3]
						{
							((double[])rawDemand)[0],
							item,
							item2
						};
						wallDemandEvaluation3.DesignDemand = array;
						wallDemandEvaluation3.EaX = num5;
						wallDemandEvaluation3.EaY = num6;
						wallDemandEvaluation3.AppliedEaX = flag && Math.Abs(((double[])rawDemand)[1]) < num7 - 1E-09;
						wallDemandEvaluation3.AppliedEaY = flag && Math.Abs(((double[])rawDemand)[2]) < num8 - 1E-09;
						wallDemandEvaluation3.X = slendernessResult;
						wallDemandEvaluation3.Y = slendernessResult2;
						wallDemandEvaluation3.DCR = interactionCheckResult;
						wallDemandEvaluation3.MemberLength = num;
						wallDemandEvaluation3.EffectiveLengthX = l0;
						wallDemandEvaluation3.EffectiveLengthY = num2;
						WallDemandEvaluation wallDemandEvaluation4 = wallDemandEvaluation3;
						string secondOrderMode;
						if (alreadyPDelta)
						{
							secondOrderMode = "Đã xét P–Delta";
						}
						else
						{
							secondOrderMode = ((!considerSecondOrder) ? "Không khuếch đại η" : "TCVN η");
						}
						wallDemandEvaluation4.SecondOrderMode = secondOrderMode;
						wallDemandEvaluation2 = wallDemandEvaluation3;
					}
				}
			}
			if (wallDemandEvaluation2 != null && wallDemandEvaluation2.DCR?.Strain != null && wallDemandEvaluation2.DCR.Strain.Converged)
			{
				StrainEquilibriumResult strain = wallDemandEvaluation2.DCR.Strain;
				double num12 = Math.Sqrt(strain.KappaX * strain.KappaX + strain.KappaY * strain.KappaY);
				double neutralAxisDepthC;
				if (num12 <= 1E-12)
				{
					neutralAxisDepthC = ((strain.ConcreteMax <= 0.0) ? 0.0 : 1000000.0);
				}
				else
				{
					neutralAxisDepthC = strain.ConcreteMax / num12;
				}
				double maxConcreteStressMpa = concrete.FjtNH1AbYAD(0.0 - strain.ConcreteMax);
				double num13 = ((section.Sa != null && section.Sa.Length != 0) ? section.Sa.Select((double sa) => Math.Sqrt(4.0 * sa / Math.PI)).Min() : 16.0);
				double maxLongitudinalBarDia = ((section.Sa != null && section.Sa.Length != 0) ? section.Sa.Select((double sa) => Math.Sqrt(4.0 * sa / Math.PI)).Max() : num13);
				wallDemandEvaluation2.Confinement = BoundaryConfinementChecker.Check(num3, num4, neutralAxisDepthC, maxConcreteStressMpa, concrete.Rb, num13, maxLongitudinalBarDia, 0.15 * num3, 150.0, 10.0);
			}
			return wallDemandEvaluation2;
		}
		throw new ArgumentOutOfRangeException("l0", "Chiều dài tính toán l0 phải lớn hơn 0 khi kể uốn dọc.");
	}

	private static double Severity(InteractionCheckResult result)
	{
		if (result.Strain == null)
		{
			return result.DCR;
		}
		return Math.Max(result.DCR, Math.Max(result.Strain.ConcreteUR, result.Strain.SteelUR));
	}

	private static List<double> X17NlDso6Ir(double double_0, double double_1, bool bool_0)
	{
		if (!bool_0 || !(double_1 > 0.0))
		{
			if (!(double_1 > 0.0) || !(Math.Abs(double_0) < double_1 - 1E-09))
			{
				return new List<double> { double_0 };
			}
			if (Math.Abs(double_0) <= 1E-09)
			{
				return new List<double>
				{
					double_1,
					0.0 - double_1
				};
			}
			return new List<double>
			{
				(double)Math.Sign(double_0) * double_1,
				(double)(-Math.Sign(double_0)) * double_1
			};
		}
		if (!(Math.Abs(double_0) <= 1E-09))
		{
			return new List<double> { double_0 + (double)Math.Sign(double_0) * double_1 };
		}
		return new List<double>
		{
			double_1,
			0.0 - double_1
		};
	}

	private static double ueRNlb77hTw(DiscretizedSection discretizedSection_0, bool bool_0)
	{
		double num = double.PositiveInfinity;
		double num2 = double.NegativeInfinity;
		if (discretizedSection_0.Outlines != null)
		{
			foreach (List<(double, double)> outline in discretizedSection_0.Outlines)
			{
				foreach (var item in outline)
				{
					double num3;
					if (bool_0)
					{
						num3 = item.Item2;
					}
					else
					{
						(num3, _) = item;
					}
					double val = num3;
					num = Math.Min(num, val);
					num2 = Math.Max(num2, val);
				}
			}
		}
		if (double.IsInfinity(num) || !(num2 > num))
		{
			double[] array = (bool_0 ? discretizedSection_0.Cy : discretizedSection_0.Cx);
			if (array == null || array.Length == 0)
			{
				return 0.0;
			}
			num = (num2 = array[0]);
			double[] array2 = array;
			foreach (double val2 in array2)
			{
				num = Math.Min(num, val2);
				num2 = Math.Max(num2, val2);
			}
			return num2 - num;
		}
		return num2 - num;
	}

	internal static bool q8Wa3a6gDjBQP3hKklFp()
	{
		return z4JytC6gJbNXtJZ9BD0f == null;
	}
}
