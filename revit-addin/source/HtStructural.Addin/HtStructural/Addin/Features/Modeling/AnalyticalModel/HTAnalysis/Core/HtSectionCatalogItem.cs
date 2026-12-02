using System;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public class HtSectionCatalogItem
{
	private static object futBb56kZeIKHBgAwUPa;

	public string SectionName { get; set; } = string.Empty;

	public string Type { get; set; } = "Beam";

	public int Count { get; set; }

	public HtSectionShapeType ShapeType { get; set; }

	public HtMaterialKind MaterialKind { get; set; }

	public string MaterialName { get; set; } = "B25";

	public string ConcreteMaterial { get; set; } = "B25 (E = 30.0 GPa)";

	public string DisplayWithMaterial
	{
		get
		{
			if (string.IsNullOrEmpty(MaterialName))
			{
				return SectionName;
			}
			return SectionName + " · " + MaterialName;
		}
	}

	public double WidthB { get; set; } = 200.0;

	public double DepthH { get; set; } = 500.0;

	public double FlangeTf { get; set; }

	public double WebTw { get; set; }

	public double DiameterD { get; set; }

	public double WallThicknessT { get; set; }

	public double SeparationS { get; set; } = 10.0;

	public double AreaA
	{
		get
		{
			switch (ShapeType)
			{
			case HtSectionShapeType.SteelDoubleChannel:
			{
				double num22 = WidthB / 1000.0;
				double num23 = DepthH / 1000.0;
				double num24 = ((FlangeTf <= 0.0) ? 8.0 : FlangeTf) / 1000.0;
				double num25 = ((WebTw <= 0.0) ? 5.0 : WebTw) / 1000.0;
				return 2.0 * Math.Max(1E-06, 2.0 * num22 * num24 + Math.Max(0.0, num23 - 2.0 * num24) * num25);
			}
			case HtSectionShapeType.ConcreteTee:
			case HtSectionShapeType.SteelTee:
			{
				double num29 = WidthB / 1000.0;
				double num30 = DepthH / 1000.0;
				double num31 = ((FlangeTf <= 0.0) ? 10.0 : FlangeTf) / 1000.0;
				double num32 = ((WebTw <= 0.0) ? 6.0 : WebTw) / 1000.0;
				return Math.Max(1E-06, num29 * num31 + Math.Max(0.0, num30 - num31) * num32);
			}
			case HtSectionShapeType.ConcreteI:
			case HtSectionShapeType.SteelI:
			{
				double num11 = WidthB / 1000.0;
				double num12 = DepthH / 1000.0;
				double num13 = ((FlangeTf <= 0.0) ? 10.0 : FlangeTf) / 1000.0;
				double num14 = ((!(WebTw <= 0.0)) ? WebTw : 6.0) / 1000.0;
				return Math.Max(1E-06, 2.0 * num11 * num13 + Math.Max(0.0, num12 - 2.0 * num13) * num14);
			}
			default:
				return WidthB * DepthH / 1000000.0;
			case HtSectionShapeType.SteelPipe:
			{
				double num26 = ((DiameterD <= 0.0) ? WidthB : DiameterD) / 1000.0;
				double num27 = ((WallThicknessT <= 0.0) ? ((!(FlangeTf > 0.0)) ? 4.0 : FlangeTf) : WallThicknessT) / 1000.0;
				double num28 = Math.Max(0.001, num26 - 2.0 * num27);
				return Math.PI * (num26 * num26 - num28 * num28) / 4.0;
			}
			case HtSectionShapeType.ConcreteCircle:
			{
				double num10 = ((DiameterD <= 0.0) ? WidthB : DiameterD) / 2000.0;
				return Math.PI * num10 * num10;
			}
			case HtSectionShapeType.SteelAngle:
			{
				double num19 = WidthB / 1000.0;
				double num20 = DepthH / 1000.0;
				double num21 = ((!(WallThicknessT <= 0.0)) ? WallThicknessT : ((FlangeTf <= 0.0) ? 5.0 : FlangeTf)) / 1000.0;
				return Math.Max(1E-06, (num20 + num19 - num21) * num21);
			}
			case HtSectionShapeType.SteelBox:
			{
				double num4 = WidthB / 1000.0;
				double num5 = DepthH / 1000.0;
				double num6 = ((!(FlangeTf <= 0.0)) ? FlangeTf : ((WallThicknessT <= 0.0) ? 4.0 : WallThicknessT)) / 1000.0;
				double num7 = ((!(WebTw <= 0.0)) ? WebTw : ((WallThicknessT > 0.0) ? WallThicknessT : 4.0)) / 1000.0;
				double num8 = Math.Max(0.001, num4 - 2.0 * num7);
				double num9 = Math.Max(0.001, num5 - 2.0 * num6);
				return Math.Max(1E-06, num4 * num5 - num8 * num9);
			}
			case HtSectionShapeType.SteelChannel:
			{
				double num15 = WidthB / 1000.0;
				double num16 = DepthH / 1000.0;
				double num17 = ((!(FlangeTf <= 0.0)) ? FlangeTf : 8.0) / 1000.0;
				double num18 = ((!(WebTw <= 0.0)) ? WebTw : 5.0) / 1000.0;
				return Math.Max(1E-06, 2.0 * num15 * num17 + Math.Max(0.0, num16 - 2.0 * num17) * num18);
			}
			case HtSectionShapeType.SteelDoubleAngle:
			{
				double num = WidthB / 1000.0;
				double num2 = DepthH / 1000.0;
				double num3 = ((!(WallThicknessT <= 0.0)) ? WallThicknessT : 5.0) / 1000.0;
				return 2.0 * Math.Max(1E-06, (num2 + num - num3) * num3);
			}
			}
		}
	}

	public double InertiaI3
	{
		get
		{
			switch (ShapeType)
			{
			case HtSectionShapeType.SteelDoubleChannel:
			{
				double num27 = WidthB / 1000.0;
				double num28 = DepthH / 1000.0;
				double num29 = ((FlangeTf <= 0.0) ? 8.0 : FlangeTf) / 1000.0;
				double num30 = ((WebTw <= 0.0) ? 5.0 : WebTw) / 1000.0;
				double x3 = Math.Max(0.001, num28 - 2.0 * num29);
				return 2.0 * Math.Max(1E-09, (num27 * Math.Pow(num28, 3.0) - (num27 - num30) * Math.Pow(x3, 3.0)) / 12.0);
			}
			case HtSectionShapeType.SteelDoubleAngle:
			{
				double num15 = WidthB / 1000.0;
				double num16 = DepthH / 1000.0;
				double num17 = ((WallThicknessT <= 0.0) ? 5.0 : WallThicknessT) / 1000.0;
				double num18 = (num16 + num15 - num17) * num17;
				double num19 = (num16 * num17 * (num16 / 2.0) + (num15 - num17) * num17 * (num17 / 2.0)) / num18;
				double val2 = num17 * Math.Pow(num16, 3.0) / 12.0 + num16 * num17 * Math.Pow(num16 / 2.0 - num19, 2.0) + (num15 - num17) * Math.Pow(num17, 3.0) / 12.0 + (num15 - num17) * num17 * Math.Pow(num19 - num17 / 2.0, 2.0);
				return 2.0 * Math.Max(1E-09, val2);
			}
			case HtSectionShapeType.ConcreteTee:
			case HtSectionShapeType.SteelTee:
			{
				double num20 = WidthB / 1000.0;
				double num21 = DepthH / 1000.0;
				double num22 = ((FlangeTf <= 0.0) ? 10.0 : FlangeTf) / 1000.0;
				double num23 = ((WebTw <= 0.0) ? 6.0 : WebTw) / 1000.0;
				double num24 = Math.Max(0.001, num21 - num22);
				double num25 = num20 * num22 + num24 * num23;
				double num26 = (num20 * num22 * (num21 - num22 / 2.0) + num24 * num23 * (num24 / 2.0)) / num25;
				double val3 = num20 * Math.Pow(num22, 3.0) / 12.0 + num20 * num22 * Math.Pow(num21 - num22 / 2.0 - num26, 2.0) + num23 * Math.Pow(num24, 3.0) / 12.0 + num24 * num23 * Math.Pow(num26 - num24 / 2.0, 2.0);
				return Math.Max(1E-09, val3);
			}
			case HtSectionShapeType.SteelPipe:
			{
				double num35 = ((DiameterD <= 0.0) ? WidthB : DiameterD) / 1000.0;
				double num36 = ((!(WallThicknessT <= 0.0)) ? WallThicknessT : ((FlangeTf <= 0.0) ? 4.0 : FlangeTf)) / 1000.0;
				double x6 = Math.Max(0.001, num35 - 2.0 * num36);
				return Math.PI * (Math.Pow(num35, 4.0) - Math.Pow(x6, 4.0)) / 64.0;
			}
			case HtSectionShapeType.SteelChannel:
			{
				double num31 = WidthB / 1000.0;
				double num32 = DepthH / 1000.0;
				double num33 = ((FlangeTf <= 0.0) ? 8.0 : FlangeTf) / 1000.0;
				double num34 = ((WebTw <= 0.0) ? 5.0 : WebTw) / 1000.0;
				double x4 = Math.Max(0.001, num32 - 2.0 * num33);
				return Math.Max(1E-09, (num31 * Math.Pow(num32, 3.0) - (num31 - num34) * Math.Pow(x4, 3.0)) / 12.0);
			}
			case HtSectionShapeType.SteelAngle:
			{
				double num5 = WidthB / 1000.0;
				double num6 = DepthH / 1000.0;
				double num7 = ((!(WallThicknessT <= 0.0)) ? WallThicknessT : 5.0) / 1000.0;
				double num8 = (num6 + num5 - num7) * num7;
				double num9 = (num6 * num7 * (num6 / 2.0) + (num5 - num7) * num7 * (num7 / 2.0)) / num8;
				double val = num7 * Math.Pow(num6, 3.0) / 12.0 + num6 * num7 * Math.Pow(num6 / 2.0 - num9, 2.0) + (num5 - num7) * Math.Pow(num7, 3.0) / 12.0 + (num5 - num7) * num7 * Math.Pow(num9 - num7 / 2.0, 2.0);
				return Math.Max(1E-09, val);
			}
			case HtSectionShapeType.SteelBox:
			{
				double num10 = WidthB / 1000.0;
				double num11 = DepthH / 1000.0;
				double num12 = ((!(FlangeTf <= 0.0)) ? FlangeTf : ((WallThicknessT <= 0.0) ? 4.0 : WallThicknessT)) / 1000.0;
				double num13 = ((WebTw <= 0.0) ? ((!(WallThicknessT > 0.0)) ? 4.0 : WallThicknessT) : WebTw) / 1000.0;
				double num14 = Math.Max(0.001, num10 - 2.0 * num13);
				double x2 = Math.Max(0.001, num11 - 2.0 * num12);
				return Math.Max(1E-09, (num10 * Math.Pow(num11, 3.0) - num14 * Math.Pow(x2, 3.0)) / 12.0);
			}
			case HtSectionShapeType.ConcreteCircle:
			{
				double x5 = ((DiameterD <= 0.0) ? WidthB : DiameterD) / 1000.0;
				return Math.PI * Math.Pow(x5, 4.0) / 64.0;
			}
			case HtSectionShapeType.ConcreteI:
			case HtSectionShapeType.SteelI:
			{
				double num = WidthB / 1000.0;
				double num2 = DepthH / 1000.0;
				double num3 = ((!(FlangeTf <= 0.0)) ? FlangeTf : 10.0) / 1000.0;
				double num4 = ((WebTw <= 0.0) ? 6.0 : WebTw) / 1000.0;
				double x = Math.Max(0.001, num2 - 2.0 * num3);
				return Math.Max(1E-09, (num * Math.Pow(num2, 3.0) - (num - num4) * Math.Pow(x, 3.0)) / 12.0);
			}
			default:
				return WidthB * Math.Pow(DepthH, 3.0) / 12000000000000.0;
			}
		}
	}

	public double InertiaI2
	{
		get
		{
			switch (ShapeType)
			{
			case HtSectionShapeType.SteelDoubleChannel:
			{
				double num6 = WidthB / 1000.0;
				double num7 = DepthH / 1000.0;
				double num8 = ((FlangeTf <= 0.0) ? 8.0 : FlangeTf) / 1000.0;
				double num9 = ((WebTw <= 0.0) ? 5.0 : WebTw) / 1000.0;
				double num10 = SeparationS / 1000.0;
				double num11 = Math.Max(0.001, num7 - 2.0 * num8);
				double num12 = 2.0 * num6 * num8 + num11 * num9;
				double num13 = (2.0 * (num6 * num8 * (num6 / 2.0)) + num11 * num9 * (num9 / 2.0)) / num12;
				double num14 = 2.0 * (num8 * Math.Pow(num6, 3.0) / 12.0 + num6 * num8 * Math.Pow(num6 / 2.0 - num13, 2.0)) + num11 * Math.Pow(num9, 3.0) / 12.0 + num11 * num9 * Math.Pow(num13 - num9 / 2.0, 2.0);
				double num15 = num10 / 2.0 + (num6 - num13);
				return 2.0 * (num14 + num12 * num15 * num15);
			}
			case HtSectionShapeType.SteelChannel:
			{
				double num24 = WidthB / 1000.0;
				double num25 = DepthH / 1000.0;
				double num26 = ((FlangeTf <= 0.0) ? 8.0 : FlangeTf) / 1000.0;
				double num27 = ((WebTw <= 0.0) ? 5.0 : WebTw) / 1000.0;
				double num28 = Math.Max(0.001, num25 - 2.0 * num26);
				double num29 = 2.0 * num24 * num26 + num28 * num27;
				double num30 = (2.0 * (num24 * num26 * (num24 / 2.0)) + num28 * num27 * (num27 / 2.0)) / num29;
				double val2 = 2.0 * (num26 * Math.Pow(num24, 3.0) / 12.0 + num24 * num26 * Math.Pow(num24 / 2.0 - num30, 2.0)) + num28 * Math.Pow(num27, 3.0) / 12.0 + num28 * num27 * Math.Pow(num30 - num27 / 2.0, 2.0);
				return Math.Max(1E-09, val2);
			}
			case HtSectionShapeType.ConcreteTee:
			case HtSectionShapeType.SteelTee:
			{
				double x2 = WidthB / 1000.0;
				double num16 = DepthH / 1000.0;
				double num17 = ((FlangeTf <= 0.0) ? 10.0 : FlangeTf) / 1000.0;
				double x3 = ((!(WebTw <= 0.0)) ? WebTw : 6.0) / 1000.0;
				double num18 = Math.Max(0.001, num16 - num17);
				return Math.Max(1E-09, (num17 * Math.Pow(x2, 3.0) + num18 * Math.Pow(x3, 3.0)) / 12.0);
			}
			case HtSectionShapeType.ConcreteCircle:
			{
				double x = ((DiameterD <= 0.0) ? WidthB : DiameterD) / 1000.0;
				return Math.PI * Math.Pow(x, 4.0) / 64.0;
			}
			case HtSectionShapeType.SteelDoubleAngle:
			{
				double num36 = WidthB / 1000.0;
				double num37 = DepthH / 1000.0;
				double num38 = ((!(WallThicknessT <= 0.0)) ? WallThicknessT : 5.0) / 1000.0;
				double num39 = SeparationS / 1000.0;
				double num40 = (num37 + num36 - num38) * num38;
				double num41 = (num36 * num38 * (num36 / 2.0) + (num37 - num38) * num38 * (num38 / 2.0)) / num40;
				double num42 = num38 * Math.Pow(num36, 3.0) / 12.0 + num36 * num38 * Math.Pow(num36 / 2.0 - num41, 2.0) + (num37 - num38) * Math.Pow(num38, 3.0) / 12.0 + (num37 - num38) * num38 * Math.Pow(num41 - num38 / 2.0, 2.0);
				double num43 = num39 / 2.0 + num41;
				return 2.0 * (num42 + num40 * num43 * num43);
			}
			case HtSectionShapeType.ConcreteI:
			case HtSectionShapeType.SteelI:
			{
				double x5 = WidthB / 1000.0;
				double num31 = DepthH / 1000.0;
				double num32 = ((FlangeTf <= 0.0) ? 10.0 : FlangeTf) / 1000.0;
				double x6 = ((!(WebTw <= 0.0)) ? WebTw : 6.0) / 1000.0;
				double num33 = Math.Max(0.001, num31 - 2.0 * num32);
				return Math.Max(1E-09, (2.0 * num32 * Math.Pow(x5, 3.0) + num33 * Math.Pow(x6, 3.0)) / 12.0);
			}
			case HtSectionShapeType.SteelPipe:
			{
				double num34 = ((DiameterD <= 0.0) ? WidthB : DiameterD) / 1000.0;
				double num35 = ((!(WallThicknessT <= 0.0)) ? WallThicknessT : ((!(FlangeTf <= 0.0)) ? FlangeTf : 4.0)) / 1000.0;
				double x7 = Math.Max(0.001, num34 - 2.0 * num35);
				return Math.PI * (Math.Pow(num34, 4.0) - Math.Pow(x7, 4.0)) / 64.0;
			}
			case HtSectionShapeType.SteelBox:
			{
				double num19 = WidthB / 1000.0;
				double num20 = DepthH / 1000.0;
				double num21 = ((!(FlangeTf <= 0.0)) ? FlangeTf : ((WallThicknessT <= 0.0) ? 4.0 : WallThicknessT)) / 1000.0;
				double num22 = ((!(WebTw <= 0.0)) ? WebTw : ((WallThicknessT > 0.0) ? WallThicknessT : 4.0)) / 1000.0;
				double x4 = Math.Max(0.001, num19 - 2.0 * num22);
				double num23 = Math.Max(0.001, num20 - 2.0 * num21);
				return Math.Max(1E-09, (num20 * Math.Pow(num19, 3.0) - num23 * Math.Pow(x4, 3.0)) / 12.0);
			}
			case HtSectionShapeType.SteelAngle:
			{
				double num = WidthB / 1000.0;
				double num2 = DepthH / 1000.0;
				double num3 = ((!(WallThicknessT <= 0.0)) ? WallThicknessT : 5.0) / 1000.0;
				double num4 = (num2 + num - num3) * num3;
				double num5 = (num * num3 * (num / 2.0) + (num2 - num3) * num3 * (num3 / 2.0)) / num4;
				double val = num3 * Math.Pow(num, 3.0) / 12.0 + num * num3 * Math.Pow(num / 2.0 - num5, 2.0) + (num2 - num3) * Math.Pow(num3, 3.0) / 12.0 + (num2 - num3) * num3 * Math.Pow(num5 - num3 / 2.0, 2.0);
				return Math.Max(1E-09, val);
			}
			default:
				return DepthH * Math.Pow(WidthB, 3.0) / 12000000000000.0;
			}
		}
	}

	public double TorsionJ
	{
		get
		{
			switch (ShapeType)
			{
			case HtSectionShapeType.SteelDoubleChannel:
			{
				double num23 = WidthB / 1000.0;
				double num24 = DepthH / 1000.0;
				double num25 = ((FlangeTf <= 0.0) ? 8.0 : FlangeTf) / 1000.0;
				double x5 = ((WebTw <= 0.0) ? 5.0 : WebTw) / 1000.0;
				double num26 = Math.Max(0.001, num24 - 2.0 * num25);
				return 2.0 * ((2.0 * num23 * Math.Pow(num25, 3.0) + num26 * Math.Pow(x5, 3.0)) / 3.0);
			}
			case HtSectionShapeType.SteelAngle:
			{
				double num12 = WidthB / 1000.0;
				double num13 = DepthH / 1000.0;
				double num14 = ((WallThicknessT <= 0.0) ? 5.0 : WallThicknessT) / 1000.0;
				return (num13 + num12 - num14) * Math.Pow(num14, 3.0) / 3.0;
			}
			case HtSectionShapeType.ConcreteCircle:
			{
				double x4 = ((DiameterD <= 0.0) ? WidthB : DiameterD) / 1000.0;
				return Math.PI * Math.Pow(x4, 4.0) / 32.0;
			}
			case HtSectionShapeType.SteelChannel:
			{
				double num19 = WidthB / 1000.0;
				double num20 = DepthH / 1000.0;
				double num21 = ((!(FlangeTf <= 0.0)) ? FlangeTf : 8.0) / 1000.0;
				double x3 = ((WebTw <= 0.0) ? 5.0 : WebTw) / 1000.0;
				double num22 = Math.Max(0.001, num20 - 2.0 * num21);
				return (2.0 * num19 * Math.Pow(num21, 3.0) + num22 * Math.Pow(x3, 3.0)) / 3.0;
			}
			case HtSectionShapeType.ConcreteI:
			case HtSectionShapeType.SteelI:
			{
				double num27 = WidthB / 1000.0;
				double num28 = DepthH / 1000.0;
				double num29 = ((!(FlangeTf <= 0.0)) ? FlangeTf : 10.0) / 1000.0;
				double x6 = ((!(WebTw <= 0.0)) ? WebTw : 6.0) / 1000.0;
				double num30 = Math.Max(0.001, num28 - 2.0 * num29);
				return (2.0 * num27 * Math.Pow(num29, 3.0) + num30 * Math.Pow(x6, 3.0)) / 3.0;
			}
			default:
			{
				double num31 = Math.Max(WidthB, DepthH) / 1000.0;
				double num32 = Math.Min(WidthB, DepthH) / 1000.0;
				return Math.Max(1E-09, num31 * num32 * num32 * num32 * (1.0 / 3.0 - 0.21 * (num32 / num31) * (1.0 - Math.Pow(num32 / num31, 4.0) / 12.0)));
			}
			case HtSectionShapeType.SteelBox:
			{
				double num6 = WidthB / 1000.0;
				double num7 = DepthH / 1000.0;
				double num8 = ((!(FlangeTf <= 0.0)) ? FlangeTf : ((!(WallThicknessT <= 0.0)) ? WallThicknessT : 4.0)) / 1000.0;
				double num9 = ((WebTw <= 0.0) ? ((!(WallThicknessT > 0.0)) ? 4.0 : WallThicknessT) : WebTw) / 1000.0;
				double num10 = (num6 - num9) * (num7 - num8);
				double num11 = 2.0 * (num6 - num9) / num8 + 2.0 * (num7 - num8) / num9;
				if (!(num11 <= 0.0))
				{
					return 4.0 * num10 * num10 / num11;
				}
				return 1E-09;
			}
			case HtSectionShapeType.SteelPipe:
			{
				double num4 = ((DiameterD <= 0.0) ? WidthB : DiameterD) / 1000.0;
				double num5 = ((WallThicknessT <= 0.0) ? ((FlangeTf > 0.0) ? FlangeTf : 4.0) : WallThicknessT) / 1000.0;
				double x = Math.Max(0.001, num4 - 2.0 * num5);
				return Math.PI * (Math.Pow(num4, 4.0) - Math.Pow(x, 4.0)) / 32.0;
			}
			case HtSectionShapeType.ConcreteTee:
			case HtSectionShapeType.SteelTee:
			{
				double num15 = WidthB / 1000.0;
				double num16 = DepthH / 1000.0;
				double num17 = ((FlangeTf <= 0.0) ? 10.0 : FlangeTf) / 1000.0;
				double x2 = ((WebTw <= 0.0) ? 6.0 : WebTw) / 1000.0;
				double num18 = Math.Max(0.001, num16 - num17);
				return (num15 * Math.Pow(num17, 3.0) + num18 * Math.Pow(x2, 3.0)) / 3.0;
			}
			case HtSectionShapeType.SteelDoubleAngle:
			{
				double num = WidthB / 1000.0;
				double num2 = DepthH / 1000.0;
				double num3 = ((!(WallThicknessT <= 0.0)) ? WallThicknessT : 5.0) / 1000.0;
				return 2.0 * ((num2 + num - num3) * Math.Pow(num3, 3.0) / 3.0);
			}
			}
		}
	}

	public double ShearAreaAv2
	{
		get
		{
			switch (ShapeType)
			{
			case HtSectionShapeType.SteelPipe:
				return 0.5 * AreaA;
			case HtSectionShapeType.SteelBox:
			{
				double num3 = WidthB / 1000.0;
				double num4 = ((FlangeTf <= 0.0) ? 4.0 : FlangeTf) / 1000.0;
				return 2.0 * num3 * num4;
			}
			case HtSectionShapeType.ConcreteI:
			case HtSectionShapeType.SteelI:
			{
				double num = WidthB / 1000.0;
				double num2 = ((!(FlangeTf <= 0.0)) ? FlangeTf : 10.0) / 1000.0;
				return 5.0 / 6.0 * (2.0 * num * num2);
			}
			case HtSectionShapeType.ConcreteCircle:
				return 0.9 * AreaA;
			default:
				return 5.0 / 6.0 * AreaA;
			}
		}
	}

	public double ShearAreaAv3
	{
		get
		{
			switch (ShapeType)
			{
			case HtSectionShapeType.SteelPipe:
				return 0.5 * AreaA;
			case HtSectionShapeType.ConcreteCircle:
				return 0.9 * AreaA;
			default:
				return 5.0 / 6.0 * AreaA;
			case HtSectionShapeType.ConcreteI:
			case HtSectionShapeType.SteelI:
			{
				double num3 = DepthH / 1000.0;
				double num4 = ((WebTw <= 0.0) ? 6.0 : WebTw) / 1000.0;
				return num3 * num4;
			}
			case HtSectionShapeType.SteelBox:
			{
				double num = DepthH / 1000.0;
				double num2 = ((!(WebTw <= 0.0)) ? WebTw : 4.0) / 1000.0;
				return 2.0 * num * num2;
			}
			}
		}
	}

	public double WeightPerMeter
	{
		get
		{
			double num = ((MaterialKind != HtMaterialKind.Steel) ? 2500.0 : 7850.0);
			return AreaA * num;
		}
	}

	public double SectionModulusW3
	{
		get
		{
			double num = ((ShapeType != HtSectionShapeType.ConcreteCircle && ShapeType != HtSectionShapeType.SteelPipe) ? (DepthH / 10.0) : (((DiameterD <= 0.0) ? WidthB : DiameterD) / 10.0));
			if (!(num <= 0.0))
			{
				return InertiaI3 * 100000000.0 / (num / 2.0);
			}
			return 0.0;
		}
	}

	public double SectionModulusW2
	{
		get
		{
			double num = ((ShapeType != HtSectionShapeType.ConcreteCircle && ShapeType != HtSectionShapeType.SteelPipe) ? (WidthB / 10.0) : (((DiameterD <= 0.0) ? WidthB : DiameterD) / 10.0));
			if (!(num <= 0.0))
			{
				return InertiaI2 * 100000000.0 / (num / 2.0);
			}
			return 0.0;
		}
	}

	public double RadiusR3
	{
		get
		{
			if (!(AreaA <= 0.0))
			{
				return Math.Sqrt(InertiaI3 * 100000000.0 / (AreaA * 10000.0));
			}
			return 0.0;
		}
	}

	public double RadiusR2
	{
		get
		{
			if (!(AreaA <= 0.0))
			{
				return Math.Sqrt(InertiaI2 * 100000000.0 / (AreaA * 10000.0));
			}
			return 0.0;
		}
	}

	public string AreaDisplay => $"{AreaA:F4}";

	public string AreaCm2Display => $"{AreaA * 10000.0:F1} cm²";

	public string InertiaDisplay => $"{InertiaI3:E2}";

	public string InertiaI2Display => $"{InertiaI2:E2}";

	public string TorsionDisplay => $"{TorsionJ:E2}";

	public string WeightDisplay => $"{WeightPerMeter:F1} kg/m";

	public string DimensionsDisplay
	{
		get
		{
			switch (ShapeType)
			{
			case HtSectionShapeType.Wall:
				return $"t={Math.Round(DepthH)} mm";
			case HtSectionShapeType.SteelDoubleAngle:
				return $"2L {Math.Round(DepthH)}x{Math.Round(WidthB)}x{Math.Round(WallThicknessT, 1)}+{Math.Round(SeparationS)}";
			case HtSectionShapeType.SteelChannel:
				return $"C {Math.Round(DepthH)}x{Math.Round(WidthB)}x{Math.Round(WebTw, 1)}x{Math.Round(FlangeTf, 1)}";
			case HtSectionShapeType.ConcreteCircle:
				return $"D{Math.Round((DiameterD <= 0.0) ? WidthB : DiameterD)}";
			case HtSectionShapeType.SteelBox:
				return $"{Math.Round(DepthH)}x{Math.Round(WidthB)}x{Math.Round((FlangeTf <= 0.0) ? WallThicknessT : FlangeTf, 1)}";
			case HtSectionShapeType.ConcreteTee:
			case HtSectionShapeType.SteelTee:
				return $"T {Math.Round(DepthH)}x{Math.Round(WidthB)}x{Math.Round(WebTw, 1)}x{Math.Round(FlangeTf, 1)}";
			case HtSectionShapeType.SteelDoubleChannel:
				return $"2C {Math.Round(DepthH)}x{Math.Round(WidthB)}x{Math.Round(WebTw, 1)}x{Math.Round(FlangeTf, 1)}+{Math.Round(SeparationS)}";
			case HtSectionShapeType.ConcreteI:
			case HtSectionShapeType.SteelI:
				return $"I {Math.Round(DepthH)}x{Math.Round(WidthB)}x{Math.Round(WebTw, 1)}x{Math.Round(FlangeTf, 1)}";
			case HtSectionShapeType.SteelAngle:
				return $"L {Math.Round(DepthH)}x{Math.Round(WidthB)}x{Math.Round((WallThicknessT <= 0.0) ? FlangeTf : WallThicknessT, 1)}";
			default:
				return $"{Math.Round(WidthB)}x{Math.Round(DepthH)}";
			case HtSectionShapeType.SteelPipe:
				return $"D{Math.Round((DiameterD <= 0.0) ? WidthB : DiameterD)}x{Math.Round((WallThicknessT <= 0.0) ? FlangeTf : WallThicknessT, 1)}";
			}
		}
	}

	public override string ToString()
	{
		return DisplayWithMaterial;
	}

	internal static bool OfqcnA6kPeBoEDJxipZQ()
	{
		return futBb56kZeIKHBgAwUPa == null;
	}
}
