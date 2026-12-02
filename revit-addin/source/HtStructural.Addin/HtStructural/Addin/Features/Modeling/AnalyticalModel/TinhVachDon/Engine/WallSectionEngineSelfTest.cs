using System;
using System.Collections.Generic;
using System.Linq;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.Engine;

public static class WallSectionEngineSelfTest
{
	private static int jOKleRvV76;

	internal static object NlcvEnhIBrYhxZBb8ZcJ;

	private static void Check(bool ok, string message)
	{
		if (!ok)
		{
			throw new Exception(message);
		}
		jOKleRvV76++;
	}

	private static void Near(double a, double b, double tol, object message)
	{
		Check(Math.Abs(a - b) <= tol * Math.Max(1.0, Math.Abs(b)), (string)message + ": " + a + " != " + b);
	}

	private static DiscretizedSection Section(double mesh)
	{
		List<SectionBar> list = new List<SectionBar>();
		double[] array = new double[2] { 40.0, 260.0 };
		foreach (double double_ in array)
		{
			double[] array2 = new double[4] { 40.0, 180.0, 320.0, 460.0 };
			foreach (double double_2 in array2)
			{
				list.Add(new SectionBar(double_, double_2, 20.0));
			}
		}
		return SectionDiscretizer.oP8NLHGeyi6(new WallSectionModelInput
		{
			Regions = new List<ISectionRegion>
			{
				new RectangularRegion(500.0, 300.0)
			},
			Bars = list,
			MeshDx = mesh,
			MeshDy = mesh
		});
	}

	public static string fnslCq5RxK()
	{
		jOKleRvV76 = 0;
		DiscretizedSection discretizedSection = Section(10.0);
		ConcreteMaterial concreteMaterial = ConcreteMaterial.cN1NHuV0HO9("B30");
		WallSteelMaterial wallSteelMaterial2 = WallSteelMaterial.pVlNUnatRaP("CB400-V");
		Near(concreteMaterial.FjtNH1AbYAD(-0.0001), -3.25, 1E-12, "v12 concrete initial modulus");
		Near(concreteMaterial.FjtNH1AbYAD(-0.002), -17.5, 1E-12, "v12 concrete plateau");
		Near(concreteMaterial.FjtNH1AbYAD(0.001), 0.0, 1E-12, "no concrete tension");
		double[] array = new double[3] { -0.0003, 0.0, 0.0 };
		double[] array2 = StrainEquilibriumSolver.SVNNl7nV6go(discretizedSection, concreteMaterial, wallSteelMaterial2, array);
		Near(array2[0], (discretizedSection.Ag - discretizedSection.As) * concreteMaterial.FjtNH1AbYAD(array[0]) + discretizedSection.As * wallSteelMaterial2.QclNUsF4Uxg(array[0]), 1E-10, "pure compression independent area sum");
		StrainEquilibriumResult strainEquilibriumResult = StrainEquilibriumSolver.tBANlas8AUJ(discretizedSection, concreteMaterial, wallSteelMaterial2, array2);
		Check(strainEquilibriumResult.Passed, "pure compression converges and passes");
		Near(strainEquilibriumResult.Epsilon0, array[0], 1E-09, "pure compression analytical strain");
		Near(strainEquilibriumResult.ConcreteLimit, 0.002, 1E-09, "uniform compression limit");
		StrainEquilibriumResult strainEquilibriumResult2 = StrainEquilibriumSolver.tBANlas8AUJ(discretizedSection, concreteMaterial, wallSteelMaterial2, new double[3]
		{
			wallSteelMaterial2.Es * 0.0004 * discretizedSection.As,
			0.0,
			0.0
		});
		Check(strainEquilibriumResult2.Passed, "pure tension converges");
		Near(strainEquilibriumResult2.Epsilon0, 0.0004, 1E-09, "pure tension analytical strain");
		double[][] array3 = new double[3][]
		{
			new double[3] { -0.0002, 0.0007, 0.0002 },
			new double[3] { 0.00015, -0.0006, 0.0001 },
			new double[3] { -0.001, 0.001, -0.0004 }
		};
		foreach (double[] array4 in array3)
		{
			double[] object_ = StrainEquilibriumSolver.SVNNl7nV6go(discretizedSection, concreteMaterial, wallSteelMaterial2, array4);
			StrainEquilibriumResult strainEquilibriumResult3 = StrainEquilibriumSolver.tBANlas8AUJ(discretizedSection, concreteMaterial, wallSteelMaterial2, object_);
			Check(strainEquilibriumResult3.Converged && strainEquilibriumResult3.Residual < 1E-08, "biaxial equilibrium recovers demand");
			Near(strainEquilibriumResult3.Epsilon0, array4[0], 2E-08, "biaxial epsilon0 recovery");
			Near(strainEquilibriumResult3.KappaX * discretizedSection.URef, array4[1], 2E-08, "biaxial kappaX recovery");
			Near(strainEquilibriumResult3.KappaY * discretizedSection.URef, array4[2], 2E-08, "biaxial kappaY recovery");
		}
		Check(!StrainEquilibriumSolver.tBANlas8AUJ(discretizedSection, concreteMaterial, wallSteelMaterial2, new double[3] { -1000000000.0, 0.0, 0.0 }).Passed, "impossible compression cannot pass");
		Check(!StrainEquilibriumSolver.tBANlas8AUJ(discretizedSection, concreteMaterial, wallSteelMaterial2, new double[3]
		{
			double.NaN,
			0.0,
			0.0
		}).Converged, "nonfinite demand rejected");
		InteractionSurface interactionSurface2 = SectionNormalizationReporter.UgqNLh1g0U6(discretizedSection, concreteMaterial, wallSteelMaterial2, 72, 181);
		InteractionSurfaceSolver interactionSurfaceSolver2 = new InteractionSurfaceSolver(interactionSurface2);
		double[] array5 = new double[3] { -1000000.0, 80000000.0, 20000000.0 };
		InteractionCheckResult interactionCheckResult = interactionSurfaceSolver2.D2PNLE55ACw(array5);
		Check(interactionCheckResult.Passed && interactionCheckResult.FixedAxialForce, "fixed N capacity valid");
		Near(interactionCheckResult.Capacity[0], array5[0], 1E-12, "capacity retains NEd");
		Near(interactionCheckResult.Capacity[1] / interactionCheckResult.Capacity[2], array5[1] / array5[2], 1E-12, "capacity retains moment direction");
		Near(interactionSurfaceSolver2.D2PNLE55ACw(interactionCheckResult.Capacity).DCR, 1.0, 1E-07, "fixed N boundary recheck");
		Near(interactionSurfaceSolver2.D2PNLE55ACw(new double[3]
		{
			array5[0],
			array5[1] * 2.0,
			array5[2] * 2.0
		}).DCR, interactionCheckResult.DCR * 2.0, 1E-08, "fixed N moment scaling");
		Near(interactionSurfaceSolver2.D2PNLE55ACw(new double[3]
		{
			array5[0],
			0.0 - array5[1],
			0.0 - array5[2]
		}).DCR, interactionCheckResult.DCR, 0.002, "reverse symmetric demand");
		Check(!interactionSurfaceSolver2.D2PNLE55ACw(new double[3] { -1000000000.0, 0.0, 0.0 }).Passed, "axial domain overflow cannot pass");
		Check(interactionSurfaceSolver2.D2PNLE55ACw(new double[3] { -1000000.0, 0.0, 0.0 }).DCR == 0.0, "zero moment ratio independent of axial check");
		Check(interactionSurfaceSolver2.TujNL4y9WXk(array5[0]).Count > 20, "fixed N contour present");
		WallDemandEvaluation wallDemandEvaluation2 = WallDemandEvaluator.Evaluate(discretizedSection, concreteMaterial, interactionSurfaceSolver2, new double[3] { -1000000.0, 0.0, 0.0 }, considerSecondOrder: true, 8400.0, 2.0, wallSteelMaterial2, 12000.0, 4500.0, alreadyPDelta: true);
		Near(wallDemandEvaluation2.EaY, 20.0, 1E-10, "ea uses member length not effective length");
		Near(wallDemandEvaluation2.DesignDemand[1], wallDemandEvaluation2.BeforeAmplification[1], 1E-12, "PDelta no double amplification X");
		Near(wallDemandEvaluation2.DesignDemand[2], wallDemandEvaluation2.BeforeAmplification[2], 1E-12, "PDelta no double amplification Y");
		Near(wallDemandEvaluation2.Y.Lam / wallDemandEvaluation2.X.Lam, 4500.0 / wallDemandEvaluation2.Y.RadI / (8400.0 / wallDemandEvaluation2.X.RadI), 1E-10, "separate effective lengths");
		WallDemandEvaluation wallDemandEvaluation3 = WallDemandEvaluator.Evaluate(discretizedSection, concreteMaterial, interactionSurfaceSolver2, array5, considerSecondOrder: false, 3000.0, 2.0, wallSteelMaterial2, 3000.0, 3000.0, alreadyPDelta: false, determinate: true);
		Near(Math.Abs(wallDemandEvaluation3.BeforeAmplification[1]), Math.Abs(array5[1]) + 1000000.0 * wallDemandEvaluation3.EaX, 1E-12, "determinate adds eccentricity");
		Check(wallDemandEvaluation3.DCR.Strain != null, "production evaluator includes strain check");
		InteractionCheckResult interactionCheckResult2 = interactionSurfaceSolver2.D2PNLE55ACw(new double[3]
		{
			double.PositiveInfinity,
			1.0,
			1.0
		});
		Check(!interactionCheckResult2.Passed && !interactionCheckResult2.SectionPassed, "invalid fixed N cannot pass overall");
		EtabsMomentAxisMapping etabsMomentAxisMapping = new EtabsMomentAxisMapping("M2", "M3", -1.0, 1.0, -1.0);
		double[] array6 = etabsMomentAxisMapping.Apply(new EtabsPierForceRow
		{
			P = 100.0,
			M2 = 30.0,
			M3 = 40.0
		});
		Check(array6[0] == -100.0 && array6[1] == -30.0 && array6[2] == 40.0, "ETABS axis and sign mapping");
		bool ok = false;
		try
		{
			etabsMomentAxisMapping.Apply(new EtabsPierForceRow
			{
				P = double.NaN
			});
		}
		catch (InvalidOperationException)
		{
			ok = true;
		}
		Check(ok, "nonfinite ETABS row rejected");
		InteractionCheckResult interactionCheckResult3 = new InteractionCheckResult();
		interactionCheckResult3.DCR = 0.5;
		interactionCheckResult3.Capacity = new double[3] { -1000000.0, 100000000.0, 20000000.0 };
		interactionCheckResult3.Demand = array5;
		interactionCheckResult3.FixedAxialForce = true;
		interactionCheckResult3.Strain = new StrainEquilibriumResult
		{
			Converged = false,
			Note = "REVIEW"
		};
		InteractionCheckResult dCR = interactionCheckResult3;
		List<ReportBlock> list = WallReportGenerator.Va7N9F21lwi(concreteMaterial, wallSteelMaterial2, new Dictionary<string, InteractionAnalysisContext> { 
		{
			"T1",
			new InteractionAnalysisContext
			{
				Section = discretizedSection,
				Surface = interactionSurface2,
				Solver = interactionSurfaceSolver2
			}
		} }, new List<WallComboCheckResult>
		{
			new WallComboCheckResult
			{
				StoryName = "T1",
				ComboName = "C1",
				Demand = array5,
				DCR = dCR
			}
		});
		string text = string.Join("\n", list.Select((ReportBlock b) => b.ContentStr));
		Check(text.Contains("CẦN KIỂM TRA") && !text.Contains("KẾT LUẬN TỔNG THỂ: ĐẢM BẢO"), "nonconvergence blocks report PASS");
		List<ReportBlock> source = WallReportGenerator.ccTN9ALQkm9("W1", new List<WallStoryReportSummary>
		{
			new WallStoryReportSummary
			{
				Story = "T1",
				Blocks = list,
				Status = "REVIEW"
			}
		});
		Check(!string.Join("\n", source.Select((ReportBlock b) => b.ContentStr)).Contains("VÁCH ĐẠT"), "review floor blocks whole-wall PASS");
		Check(!new WallShearCheckResult
		{
			DCR = 0.1,
			Review = true,
			DiameterPassed = true,
			SpacingPassed = true,
			SpacingMinPassed = true,
			ClearPassed = true
		}.Passed, "unsupported shear cannot pass");
		return "PASS " + jOKleRvV76 + " v12 assertions; fixed N UR=" + interactionCheckResult.DCR.ToString("F6");
	}

	public static string zPPliYPT08(object object_1)
	{
		ConcreteMaterial concreteMaterial_ = ConcreteMaterial.cN1NHuV0HO9("B30");
		WallSteelMaterial twtMfjNHz8ynFtMBnutI_ = WallSteelMaterial.pVlNUnatRaP("CB400-V");
		InteractionSurfaceSolver interactionSurfaceSolver2 = new InteractionSurfaceSolver(SectionNormalizationReporter.UgqNLh1g0U6(Section(10.0), concreteMaterial_, twtMfjNHz8ynFtMBnutI_, 120, 721));
		double[][] array = new double[3][]
		{
			new double[3] { -1000000.0, 80000000.0, 20000000.0 },
			new double[3] { 0.0, 50000000.0, 10000000.0 },
			new double[3] { 200000.0, 20000000.0, 10000000.0 }
		};
		List<string> list = new List<string>();
		for (int i = 0; i < array.Length; i++)
		{
			double dCR = interactionSurfaceSolver2.D2PNLE55ACw(array[i]).DCR;
			Near(dCR, ((double[])object_1)[i], 0.005, "HTML v12 fixed N case " + i);
			list.Add($"case {i}: C#={dCR:F6}; HTML={((double[])object_1)[i]:F6}; delta={Math.Abs(dCR / ((double[])object_1)[i] - 1.0) * 100.0:F4}%");
		}
		InteractionSurfaceSolver interactionSurfaceSolver3 = new InteractionSurfaceSolver(SectionNormalizationReporter.UgqNLh1g0U6(Section(20.0), concreteMaterial_, twtMfjNHz8ynFtMBnutI_, 72, 181));
		Near(b: interactionSurfaceSolver2.D2PNLE55ACw(array[0]).DCR, a: interactionSurfaceSolver3.D2PNLE55ACw(array[0]).DCR, tol: 0.01, message: "mesh and angular convergence");
		return string.Join("\n", list) + "\nPASS HTML parity and refinement (<1% UR absolute tolerance)";
	}

	internal static bool ferT1qhIGyxUgbWWWLNB()
	{
		return NlcvEnhIBrYhxZBb8ZcJ == null;
	}
}
