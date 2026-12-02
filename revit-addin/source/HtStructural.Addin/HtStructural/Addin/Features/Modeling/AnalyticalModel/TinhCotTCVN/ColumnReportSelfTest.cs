using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTCVN;

internal static class ColumnReportSelfTest
{
	internal static object qBDk5LhID9qICiL9OpXY;

	private static void Y55lnyijb4(bool bool_0, string string_0)
	{
		if (!bool_0)
		{
			throw new Exception("FAIL report: " + string_0);
		}
	}

	internal static void Gr0lsfAVbd()
	{
		CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
		string text = Environment.GetEnvironmentVariable("HT_COLUMN_REPORT_OUTPUT") ?? Path.Combine(Path.GetTempPath(), "HtColumnReportChecks");
		Directory.CreateDirectory(text);
		RectColumnSection rectColumnSection2 = new RectColumnSection
		{
			Cx = 300.0,
			Cy = 200.0,
			Nx = 3,
			Ny = 2,
			Cover = 30.0,
			BarDiameter = 20.0,
			ConcreteGrade = ConcreteGrade.B20,
			RebarGrade = RebarGrade.CB400V,
			GammaB = 0.85,
			ColumnHeight = 3300.0,
			PsiX = 0.8,
			PsiY = 0.8
		};
		ColumnComboForce bxzfw8mN0fYN0Zt1QWTM_ = new ColumnComboForce
		{
			P_kN = -135.1,
			M22_kNm = 34.8,
			M33_kNm = 11.9,
			Ratio_ML_X = 0.8,
			Ratio_ML_Y = 0.8,
			Combo = "UCOMBO13"
		};
		ColumnCheckResult columnCheckResult = ColumnCapacityCalculator.NVFmj8w4jIp(rectColumnSection2, bxzfw8mN0fYN0Zt1QWTM_);
		CJ8lHx5v5g(columnCheckResult, rectColumnSection2);
		Y55lnyijb4(columnCheckResult.CalculationInputsSummary.Contains("9.775") && columnCheckResult.AssessmentSummary.Contains("ĐẠT kiểm tra N–Mx–My") && columnCheckResult.ScopeSummary.Contains("Chưa kiểm tra"), "UI assessment scope and inputs");
		string calculationInputsSummary = columnCheckResult.CalculationInputsSummary;
		rectColumnSection2.GammaB = 1.0;
		Y55lnyijb4(columnCheckResult.CalculationInputsSummary == calculationInputsSummary, "UI preserves calculated input snapshot");
		rectColumnSection2.GammaB = 0.85;
		ColumnCheckResult columnCheckResult2 = new ColumnCheckResult();
		columnCheckResult2.UpdateCalculation(columnCheckResult);
		Y55lnyijb4(columnCheckResult2.CalculationInputsSummary == calculationInputsSummary && columnCheckResult2.StabilitySummary == columnCheckResult.StabilitySummary, "UI recalculation updates assessment");
		Y55lnyijb4(columnCheckResult.IsPass && Math.Round(columnCheckResult.FS, 2) == 1.19, "GC1 result unchanged");
		Y55lnyijb4(Math.Abs(columnCheckResult.Eta_y - 1.0 / (1.0 - columnCheckResult.Nz / columnCheckResult.Ncr_x)) < 1E-10, "Stored amplification keeps calculation precision");
		bool[] array = new bool[2] { false, true };
		foreach (bool flag in array)
		{
			string path = Path.Combine(text, flag ? "GC1-Robot.html" : "GC1-ETABS.html");
			Export(flag, path, rectColumnSection2, columnCheckResult);
			string text2 = File.ReadAllText(path);
			Y55lnyijb4(text2.Contains("9.775 MPa") && text2.Contains("0.850"), "Effective concrete strength");
			Y55lnyijb4(text2.Contains("0.800 / 0.800") && text2.Contains("1.800 / 1.800"), "Long term ratios");
			Y55lnyijb4(text2.Contains("Lực tới hạn Ncr,x / Ncr,y") && text2.Contains("η khuếch đại Mx / My"), "Stability values shown");
			Y55lnyijb4(!text2.Contains("N ≥ Ncr") && !text2.Contains("Lý do không đạt"), "No false instability warning");
			Y55lnyijb4(text2.Contains("ĐẠT kiểm tra N–Mx–My") && text2.Contains("c + Ø/2 = 40 mm"), "Scope and bar center distance");
			XElement xElement = XElement.Parse(Regex.Match(text2, "<svg\\b[\\s\\S]*?</svg>").Value);
			XElement arg = xElement.Descendants().First((XElement e) => e.Name.LocalName == "rect");
			Func<XElement, string, double> func = (XElement e, string a) => double.Parse(e.Attribute(a).Value, CultureInfo.InvariantCulture);
			List<XElement> list = (from e in xElement.Descendants()
				where e.Name.LocalName == "circle"
				select e).ToList();
			Y55lnyijb4(list.Count == 6, "Six longitudinal bars");
			foreach (XElement item in list)
			{
				double x = (func(item, "cx") - func(arg, "x")) / func(arg, "width") * 300.0 - 150.0;
				double value = 100.0 - (func(item, "cy") - func(arg, "y")) / func(arg, "height") * 200.0;
				Y55lnyijb4(new double[3] { -110.0, 0.0, 110.0 }.Any((double v) => Math.Abs(v - x) < 1E-06) && Math.Abs(Math.Abs(value) - 60.0) < 1E-06, "SVG physical bar coordinates");
			}
			Console.WriteLine("PASS: " + ((!flag) ? "ETABS" : "Robot") + " GC1 report, geometry and calculation values");
			rectColumnSection2.ColumnHeight = 100000.0;
			ColumnCheckResult columnCheckResult3 = ColumnCapacityCalculator.NVFmj8w4jIp(rectColumnSection2, bxzfw8mN0fYN0Zt1QWTM_);
			CJ8lHx5v5g(columnCheckResult3, rectColumnSection2);
			columnCheckResult2.UpdateCalculation(columnCheckResult3);
			Y55lnyijb4(columnCheckResult2.AssessmentSummary.StartsWith("KHÔNG ĐẠT:") && columnCheckResult2.StabilitySummary.Contains("không áp dụng"), "UI instability overrides strength conclusion");
			string path2 = Path.Combine(text, flag ? "Unstable-Robot.html" : "Unstable-ETABS.html");
			Export(flag, path2, rectColumnSection2, columnCheckResult3);
			string text3 = File.ReadAllText(path2);
			Y55lnyijb4(!columnCheckResult3.IsPass && text3.Contains("Lý do không đạt") && text3.Contains("Không áp dụng — xem lý do không đạt"), "Actual failure shows warning and suppresses eta");
			rectColumnSection2.ColumnHeight = 3300.0;
			Console.WriteLine("PASS: " + ((!flag) ? "ETABS" : "Robot") + " instability report");
		}
		Console.WriteLine("REPORT_OUTPUT=" + text);
	}

	private static void Export(bool robot, string path, RectColumnSection section, object result)
	{
		List<ColumnCheckResult> list_ = new List<ColumnCheckResult> { (ColumnCheckResult)result };
		if (robot)
		{
			RobotColumnHtmlReportBuilder.kDSmGI3QJbg(path, "GC1 verification", section, list_, bool_0: false);
		}
		else
		{
			ColumnHtmlReportBuilder.w5WmZiCQov4(path, "GC1 verification", section, list_, bool_0: false);
		}
	}

	private static void CJ8lHx5v5g(ColumnCheckResult columnCheckResult_0, RectColumnSection rectColumnSection_0)
	{
		columnCheckResult_0.Label = "GC1";
		columnCheckResult_0.Story = "MÁI";
		columnCheckResult_0.SectionDisplay = "300x200";
		columnCheckResult_0.HeightDisplay = rectColumnSection_0.ColumnHeight;
		columnCheckResult_0.Nx = 3;
		columnCheckResult_0.Ny = 2;
		columnCheckResult_0.BarDiameter = 20.0;
		columnCheckResult_0.SteelRatio = rectColumnSection_0.SteelRatio;
	}

	internal static bool XNCYQ4hIbL6PGmtOCMs8()
	{
		return qBDk5LhID9qICiL9OpXY == null;
	}
}
