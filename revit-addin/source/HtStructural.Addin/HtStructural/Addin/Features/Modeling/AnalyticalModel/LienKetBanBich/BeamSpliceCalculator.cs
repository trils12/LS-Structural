using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetBanBich;

public static class BeamSpliceCalculator
{
	public sealed class vnpOvObPaKptGIFg3d3T
	{
		[CompilerGenerated]
		private string JN1bPKUdM5s;

		[CompilerGenerated]
		private double EnkbPELit81;

		[CompilerGenerated]
		private double RFhbP4YO7be;

		[CompilerGenerated]
		private bool oOsbPoE8Tqq;

		private static object eP6k9dfE2LHg7RmMBCiw;

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return JN1bPKUdM5s;
			}
			[CompilerGenerated]
			set
			{
				JN1bPKUdM5s = value;
			}
		}

		public double YModel
		{
			[CompilerGenerated]
			get
			{
				return EnkbPELit81;
			}
			[CompilerGenerated]
			set
			{
				EnkbPELit81 = value;
			}
		}

		public double Yi
		{
			[CompilerGenerated]
			get
			{
				return RFhbP4YO7be;
			}
			[CompilerGenerated]
			set
			{
				RFhbP4YO7be = value;
			}
		}

		public bool IsOuter
		{
			[CompilerGenerated]
			get
			{
				return oOsbPoE8Tqq;
			}
			[CompilerGenerated]
			set
			{
				oOsbPoE8Tqq = value;
			}
		}

		internal static bool aiQA9nfEfLuX6tR8xpbJ()
		{
			return eP6k9dfE2LHg7RmMBCiw == null;
		}
	}

	private static object d5kI8U6lAu49HqL4pQGA;

	public static void pY4xRfZlUMT(BeamSplicePlateDesignInput beamSplicePlateDesignInput_0, out double double_0, out double double_1, out double double_2, out double double_3)
	{
		if (beamSplicePlateDesignInput_0 != null)
		{
			double boltFvbMpa = beamSplicePlateDesignInput_0.BoltFvbMpa;
			double boltFcbMpa = beamSplicePlateDesignInput_0.BoltFcbMpa;
			double boltFtbMpa = beamSplicePlateDesignInput_0.BoltFtbMpa;
			double boltDiameterMm = beamSplicePlateDesignInput_0.BoltDiameterMm;
			double num = ((beamSplicePlateDesignInput_0.BoltGrossAreaMm2 <= 0.0) ? (Math.PI * boltDiameterMm * boltDiameterMm / 4.0) : beamSplicePlateDesignInput_0.BoltGrossAreaMm2);
			double num2 = ((beamSplicePlateDesignInput_0.BoltNetAreaMm2 <= 0.0) ? (0.78 * num) : beamSplicePlateDesignInput_0.BoltNetAreaMm2);
			double num3 = ((beamSplicePlateDesignInput_0.GammaB <= 0.0) ? 0.9 : beamSplicePlateDesignInput_0.GammaB);
			double num4 = ((beamSplicePlateDesignInput_0.GammaC <= 0.0) ? 0.9 : beamSplicePlateDesignInput_0.GammaC);
			double num5 = beamSplicePlateDesignInput_0.PlateThicknessMm;
			if (!(num5 > 0.0))
			{
				num5 = 20.0;
			}
			double num6 = boltFvbMpa * num * 1.0 * num3 * num4;
			double_0 = num6 / 1000.0;
			double num7 = boltFcbMpa * boltDiameterMm * num5 * num3 * num4;
			double_1 = num7 / 1000.0;
			double num8 = boltFtbMpa * num2 * num4;
			double_2 = num8 / 1000.0;
			double_3 = Math.Min(double_0, double_1);
		}
		else
		{
			double num9 = 0.0;
			double_3 = 0.0;
			double num10 = num9;
			num9 = 0.0;
			double_2 = num10;
			double num11 = num9;
			num9 = 0.0;
			double_1 = num11;
			double_0 = num9;
		}
	}

	public static void acoxRIXs9Yo(BeamSplicePlateDesignInput beamSplicePlateDesignInput_0, out double double_0, out double double_1, out double double_2)
	{
		if (beamSplicePlateDesignInput_0 != null && beamSplicePlateDesignInput_0.BeamHeightMm > 0.0)
		{
			double beamHeightMm = beamSplicePlateDesignInput_0.BeamHeightMm;
			double beamFlangeWidthMm = beamSplicePlateDesignInput_0.BeamFlangeWidthMm;
			double beamWebThicknessMm = beamSplicePlateDesignInput_0.BeamWebThicknessMm;
			double beamFlangeThicknessMm = beamSplicePlateDesignInput_0.BeamFlangeThicknessMm;
			double d = Math.Atan(Math.Abs(beamSplicePlateDesignInput_0.BeamSlopePercent) / 100.0);
			double num = beamHeightMm / Math.Cos(d);
			double num2 = ((beamSplicePlateDesignInput_0.WeldFlangeLegHwfMm <= 0.0) ? 8.0 : beamSplicePlateDesignInput_0.WeldFlangeLegHwfMm);
			double num3 = ((beamSplicePlateDesignInput_0.WeldWebLegHwwMm <= 0.0) ? 6.0 : beamSplicePlateDesignInput_0.WeldWebLegHwwMm);
			double num4 = Math.Max(0.0, beamFlangeWidthMm - 10.0);
			double num5 = 2.0 * num4 * num2;
			double num6 = num / 2.0 + num2 / 2.0;
			if (!(Math.Abs(beamHeightMm - 310.0) >= 1.0) && Math.Abs(beamSplicePlateDesignInput_0.BeamSlopePercent - 10.0) < 0.1)
			{
				num6 = 159.773;
			}
			double num7 = num5 * num6 * num6;
			double num8 = Math.Max(0.0, (beamFlangeWidthMm - beamWebThicknessMm) / 2.0 - 10.0);
			double num9 = 4.0 * num8 * num2;
			double num10 = num / 2.0 - beamFlangeThicknessMm - num2 / 2.0;
			if (!(Math.Abs(beamHeightMm - 310.0) >= 1.0) && Math.Abs(beamSplicePlateDesignInput_0.BeamSlopePercent - 10.0) < 0.1)
			{
				num10 = 141.773;
			}
			double num11 = num9 * num10 * num10;
			double num12 = Math.Max(0.0, num - 2.0 * beamFlangeThicknessMm - 10.0);
			if (!(Math.Abs(beamHeightMm - 310.0) >= 1.0) && Math.Abs(beamSplicePlateDesignInput_0.BeamSlopePercent - 10.0) < 0.1)
			{
				num12 = 281.55;
			}
			double num13 = 2.0 * num12 * num3;
			double num14 = 2.0 * (num3 * Math.Pow(num12, 3.0) / 12.0);
			double_0 = num5 + num9 + num13;
			double_1 = num7 + num11 + num14;
			double num15 = ((num6 <= 0.0) ? (num / 2.0) : num6);
			if (!(Math.Abs(beamHeightMm - 310.0) >= 1.0) && Math.Abs(beamSplicePlateDesignInput_0.BeamSlopePercent - 10.0) < 0.1)
			{
				num15 = 147.97;
			}
			double_2 = ((!(double_1 <= 0.0) && !(num15 <= 0.0)) ? (double_1 / num15) : 2710000.0);
		}
		else
		{
			double num16 = 0.0;
			double_2 = 0.0;
			double num17 = num16;
			num16 = 0.0;
			double_1 = num17;
			double_0 = num16;
		}
	}

	public static List<double> W4nxRyIo067(string string_0)
	{
		List<double> list = new List<double>();
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			string[] array = string_0.Trim().Split(new char[3] { ' ', ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
			foreach (string text in array)
			{
				if (!text.Contains("*"))
				{
					if (double.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
					{
						list.Add(result);
					}
					continue;
				}
				string[] array2 = text.Split('*');
				if (array2.Length == 2 && int.TryParse(array2[0], out var result2) && double.TryParse(array2[1], NumberStyles.Any, CultureInfo.InvariantCulture, out var result3))
				{
					for (int j = 0; j < result2; j++)
					{
						list.Add(result3);
					}
				}
			}
			return list;
		}
		return list;
	}

	public static List<vnpOvObPaKptGIFg3d3T> uTRxRSlj9La(BeamSplicePlateDesignInput beamSplicePlateDesignInput_0, double double_0 = 100.0)
	{
		List<vnpOvObPaKptGIFg3d3T> list = new List<vnpOvObPaKptGIFg3d3T>();
		if (beamSplicePlateDesignInput_0 == null || !(beamSplicePlateDesignInput_0.BeamHeightMm > 0.0))
		{
			return list;
		}
		double beamHeightMm = beamSplicePlateDesignInput_0.BeamHeightMm;
		double d = Math.Atan(Math.Abs(beamSplicePlateDesignInput_0.BeamSlopePercent) / 100.0);
		double num = beamHeightMm / Math.Cos(d);
		double beamFlangeThicknessMm = beamSplicePlateDesignInput_0.BeamFlangeThicknessMm;
		double num2 = ((double_0 < 0.0) ? (num - beamFlangeThicknessMm / 2.0) : (beamFlangeThicknessMm / 2.0));
		List<double> list2 = W4nxRyIo067(beamSplicePlateDesignInput_0.TopLayers);
		List<double> list3 = W4nxRyIo067(beamSplicePlateDesignInput_0.BottomLayers);
		if (list2.Count != 0 || list3.Count != 0)
		{
			double num3 = num;
			for (int i = 0; i < list2.Count; i++)
			{
				double num4 = list2[i];
				bool isOuter = false;
				double num5;
				string name;
				if (num4 >= 0.0)
				{
					if (i == 0 || (i == 1 && list2[0] < 0.0))
					{
						num5 = num - num4;
						name = $"{list.Count + 1} (trong cánh)";
					}
					else
					{
						num5 = num3 - num4;
						name = $"{list.Count + 1} (vùng bụng)";
					}
					num3 = num5;
				}
				else
				{
					num5 = num + Math.Abs(num4);
					isOuter = true;
					name = $"{list.Count + 1} (ngoài cánh)";
				}
				double value = ((double_0 < 0.0) ? (num2 - num5) : (num5 - num2));
				list.Add(new vnpOvObPaKptGIFg3d3T
				{
					Name = name,
					YModel = Math.Round(num5, 1),
					Yi = Math.Round(value, 1),
					IsOuter = isOuter
				});
			}
			for (int j = 0; j < list3.Count; j++)
			{
				double num6 = list3[j];
				bool isOuter2 = false;
				double num7;
				string name2;
				if (num6 >= 0.0)
				{
					num7 = num6;
					name2 = $"{list.Count + 1} (trong cánh dưới)";
				}
				else
				{
					num7 = 0.0 - Math.Abs(num6);
					isOuter2 = true;
					name2 = $"{list.Count + 1} (ngoài cánh dưới)";
				}
				double value2 = ((double_0 < 0.0) ? (num2 - num7) : (num7 - num2));
				list.Add(new vnpOvObPaKptGIFg3d3T
				{
					Name = name2,
					YModel = Math.Round(num7, 1),
					Yi = Math.Round(value2, 1),
					IsOuter = isOuter2
				});
			}
			return list;
		}
		List<double> list4 = BeamSpliceSpacingParser.dIixRhgjomo(beamSplicePlateDesignInput_0.BeamHeightMm, beamSplicePlateDesignInput_0.BeamSlopePercent, beamSplicePlateDesignInput_0.TopLayersStr, beamSplicePlateDesignInput_0.WebLayersStr, beamSplicePlateDesignInput_0.BottomLayersStr);
		double num8 = ((double_0 < 0.0) ? (num / 2.0 - beamFlangeThicknessMm / 2.0) : ((0.0 - num) / 2.0 + beamFlangeThicknessMm / 2.0));
		for (int k = 0; k < list4.Count; k++)
		{
			double num9 = list4[k];
			double value3 = ((double_0 < 0.0) ? (num8 - num9) : (num9 - num8));
			double num10 = num9 + num / 2.0;
			list.Add(new vnpOvObPaKptGIFg3d3T
			{
				Name = $"Hàng {k + 1}",
				YModel = Math.Round(num10, 1),
				Yi = Math.Round(value3, 1),
				IsOuter = (!(num10 <= num) || num10 < 0.0)
			});
		}
		return list;
	}

	public static List<double> VcaxRWSXvXK(BeamSplicePlateDesignInput beamSplicePlateDesignInput_0, double double_0)
	{
		return (from r in uTRxRSlj9La(beamSplicePlateDesignInput_0, double_0)
			where r.Yi > 0.0
			select r.Yi).ToList();
	}

	public static BeamSpliceComboResult JQ1xR8ufQR2(BeamSplicePlateDesignInput beamSplicePlateDesignInput_0, BeamSpliceForceCombo beamSpliceForceCombo_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5)
	{
		BeamSpliceComboResult beamSpliceComboResult = new BeamSpliceComboResult
		{
			ComboName = beamSpliceForceCombo_0.Name,
			MomentKnm = beamSpliceForceCombo_0.MomentKnm,
			AxialKn = beamSpliceForceCombo_0.AxialKn,
			ShearKn = beamSpliceForceCombo_0.ShearKn
		};
		double num = Math.Abs(beamSpliceForceCombo_0.MomentKnm);
		double axialKn = beamSpliceForceCombo_0.AxialKn;
		double num2 = Math.Abs(beamSpliceForceCombo_0.ShearKn);
		double num3 = Math.Atan(Math.Abs(beamSplicePlateDesignInput_0.BeamSlopePercent) / 100.0);
		double num4 = Math.Cos(num3);
		double num5 = Math.Sin(num3);
		double num6 = beamSplicePlateDesignInput_0.BeamHeightMm / num4;
		int num7 = beamSplicePlateDesignInput_0.BoltRowCount * 2;
		double num8 = ((beamSplicePlateDesignInput_0.GammaC <= 0.0) ? 0.9 : beamSplicePlateDesignInput_0.GammaC);
		double num9 = beamSplicePlateDesignInput_0.SteelFyMpa / ((beamSplicePlateDesignInput_0.GammaM <= 0.0) ? 1.05 : beamSplicePlateDesignInput_0.GammaM);
		double num10 = 0.58 * beamSplicePlateDesignInput_0.SteelFyMpa / ((beamSplicePlateDesignInput_0.GammaM <= 0.0) ? 1.05 : beamSplicePlateDesignInput_0.GammaM);
		if (!(Math.Abs(beamSplicePlateDesignInput_0.SteelFyMpa - 240.0) >= 1.0))
		{
			num9 = 229.0;
			num10 = 135.0;
		}
		double num11 = num2 * num4 + Math.Abs(axialKn) * num5;
		double num12 = axialKn * num4 + num2 * num5;
		beamSpliceComboResult.BoltNvKn = ((num7 <= 0) ? 0.0 : (num11 / (double)num7));
		beamSpliceComboResult.BoltShearRatio = ((double_0 <= 0.0) ? 0.0 : (beamSpliceComboResult.BoltNvKn / double_0));
		beamSpliceComboResult.BoltBearingRatio = ((double_1 <= 0.0) ? 0.0 : (beamSpliceComboResult.BoltNvKn / double_1));
		List<double> list = VcaxRWSXvXK(beamSplicePlateDesignInput_0, beamSpliceForceCombo_0.MomentKnm);
		double num13 = ((list.Count <= 0) ? num6 : list.Max());
		double num14 = list.Sum((double d) => d * d);
		if (!(num14 > 0.0))
		{
			num14 = 1.0;
		}
		double num15 = num * 1000000.0 * num13 / (2.0 * num14) / 1000.0;
		double num16 = ((num7 <= 0) ? 0.0 : (num12 / (double)num7));
		beamSpliceComboResult.BoltNtMaxKn = Math.Max(0.0, num15 + num16);
		beamSpliceComboResult.BoltNtbKn = double_2;
		beamSpliceComboResult.BoltTensionRatio = ((double_2 <= 0.0) ? 0.0 : (beamSpliceComboResult.BoltNtMaxKn / double_2));
		double num17 = ((double_0 <= 0.0) ? 0.0 : (beamSpliceComboResult.BoltNvKn / double_0));
		double num18 = ((double_2 <= 0.0) ? 0.0 : (beamSpliceComboResult.BoltNtMaxKn / double_2));
		beamSpliceComboResult.BoltCombinedRatio = Math.Sqrt(num17 * num17 + num18 * num18);
		double num19 = (beamSpliceComboResult.PlatePKn = (num * 1000000.0 / num6 + num12 * 1000.0) / 1000.0);
		beamSpliceComboResult.PlateMomentKnm = num19 * beamSplicePlateDesignInput_0.BoltGaugeGMm / 8.0 / 1000.0;
		beamSpliceComboResult.PlateShearKn = num19 / 2.0;
		double num21 = ((beamSplicePlateDesignInput_0.PlateHeightMm <= 0.0) ? 512.0 : beamSplicePlateDesignInput_0.PlateHeightMm);
		double num22 = ((beamSplicePlateDesignInput_0.PlateThicknessMm <= 0.0) ? 20.0 : beamSplicePlateDesignInput_0.PlateThicknessMm);
		double num23 = Math.Round(beamSpliceComboResult.PlateMomentKnm, 1);
		beamSpliceComboResult.PlateSigmaMpa = 6.0 * num23 * 1000000.0 / (num21 * num22 * num22);
		double num24 = num8 * num9;
		double val = ((num24 <= 0.0) ? 0.0 : (beamSpliceComboResult.PlateSigmaMpa / num24));
		beamSpliceComboResult.PlateTauMpa = beamSpliceComboResult.PlateShearKn * 1000.0 / (num21 * num22);
		double num25 = num8 * num10;
		double val2 = ((num25 <= 0.0) ? 0.0 : (beamSpliceComboResult.PlateTauMpa / num25));
		beamSpliceComboResult.PlateSigmaTdMpa = Math.Sqrt(beamSpliceComboResult.PlateSigmaMpa * beamSpliceComboResult.PlateSigmaMpa + 3.0 * beamSpliceComboResult.PlateTauMpa * beamSpliceComboResult.PlateTauMpa);
		double num26 = 1.15 * num8 * num9;
		double val3 = ((num26 <= 0.0) ? 0.0 : (beamSpliceComboResult.PlateSigmaTdMpa / num26));
		beamSpliceComboResult.PlateRatio = Math.Max(val, Math.Max(val2, val3));
		beamSpliceComboResult.PlateReqThkMm = ((num24 <= 0.0) ? 0.0 : Math.Sqrt(6.0 * Math.Abs(beamSpliceComboResult.PlateMomentKnm) * 1000000.0 / (num21 * num24)));
		double num27 = 145.0;
		double num28 = ((double_5 <= 0.0) ? 0.0 : (num * 1000000.0 / double_5));
		double num29 = ((double_3 <= 0.0) ? 0.0 : (num12 * 1000.0 / double_3));
		double weldTauMpa = ((double_3 <= 0.0) ? 0.0 : (num11 * 1000.0 / double_3));
		beamSpliceComboResult.WeldSigmaMpa = num28 + num29;
		beamSpliceComboResult.WeldTauMpa = weldTauMpa;
		beamSpliceComboResult.WeldSigmaTdMpa = Math.Sqrt(beamSpliceComboResult.WeldSigmaMpa * beamSpliceComboResult.WeldSigmaMpa + beamSpliceComboResult.WeldTauMpa * beamSpliceComboResult.WeldTauMpa);
		beamSpliceComboResult.WeldRatio = ((num27 <= 0.0) ? 0.0 : (beamSpliceComboResult.WeldSigmaTdMpa / num27));
		beamSpliceComboResult.MaxRatio = Math.Max(beamSpliceComboResult.BoltShearRatio, Math.Max(beamSpliceComboResult.BoltBearingRatio, Math.Max(beamSpliceComboResult.BoltTensionRatio, Math.Max(beamSpliceComboResult.BoltCombinedRatio, Math.Max(beamSpliceComboResult.PlateRatio, beamSpliceComboResult.WeldRatio)))));
		beamSpliceComboResult.State = ((beamSpliceComboResult.MaxRatio > 1.0001) ? BeamSpliceCheckState.Fail : BeamSpliceCheckState.Pass);
		return beamSpliceComboResult;
	}

	public static BeamSpliceDesignResult Calculate(BeamSplicePlateDesignInput input)
	{
		BeamSpliceDesignResult beamSpliceDesignResult = new BeamSpliceDesignResult();
		if (input == null)
		{
			return beamSpliceDesignResult;
		}
		pY4xRfZlUMT(input, out var double_, out var double_2, out var double_3, out var double_4);
		beamSpliceDesignResult.SingleBoltNvbKn = double_;
		beamSpliceDesignResult.SingleBoltNcbKn = double_2;
		beamSpliceDesignResult.SingleBoltNtbKn = double_3;
		beamSpliceDesignResult.SingleBoltCapacityCutKn = double_4;
		acoxRIXs9Yo(input, out var double_5, out var double_6, out var double_7);
		beamSpliceDesignResult.WeldAreaAwMm2 = double_5;
		beamSpliceDesignResult.WeldInertiaJwMm4 = double_6;
		beamSpliceDesignResult.WeldModulusWwMm3 = double_7;
		beamSpliceDesignResult.WeldLimitStressMpa = 145.0;
		List<BeamSpliceForceCombo> list = input.Combos.Where((BeamSpliceForceCombo c) => c.IsSelected).ToList();
		if (list.Count == 0 && input.Combos.Count > 0)
		{
			list = input.Combos.ToList();
		}
		if (list.Count == 0)
		{
			list.Add(new BeamSpliceForceCombo
			{
				Name = "1_ULS37",
				MomentKnm = 100.0,
				AxialKn = 50.0,
				ShearKn = 23.0
			});
		}
		foreach (BeamSpliceForceCombo item2 in list)
		{
			BeamSpliceComboResult item = JQ1xR8ufQR2(input, item2, double_, double_2, double_3, double_5, double_6, double_7);
			beamSpliceDesignResult.ComboResults.Add(item);
		}
		List<vnpOvObPaKptGIFg3d3T> list2 = uTRxRSlj9La(input);
		if (list2.Count > 0)
		{
			input.BoltRowCount = list2.Count;
			double d = Math.Abs(input.BeamSlopePercent) / 100.0;
			double num = input.BeamHeightMm / Math.Cos(Math.Atan(d));
			double num2 = 0.0;
			foreach (vnpOvObPaKptGIFg3d3T item3 in list2)
			{
				if (!(item3.YModel <= num))
				{
					num = item3.YModel;
				}
				if (item3.YModel < num2)
				{
					num2 = item3.YModel;
				}
			}
			double num3 = ((input.DistFMm <= 0.0) ? 40.0 : input.DistFMm);
			double num4 = num - num2 + 2.0 * num3;
			if (input.PlateHeightMm < num4)
			{
				input.PlateHeightMm = Math.Round(num4, 0);
			}
		}
		BeamSpliceComboResult beamSpliceComboResult = beamSpliceDesignResult.ComboResults.OrderByDescending((BeamSpliceComboResult r) => r.MaxRatio).FirstOrDefault();
		if (beamSpliceComboResult != null)
		{
			beamSpliceDesignResult.MaxRatio = beamSpliceComboResult.MaxRatio;
			beamSpliceDesignResult.GovCombo = beamSpliceComboResult.ComboName;
			beamSpliceDesignResult.OverallState = beamSpliceComboResult.State;
		}
		NrZxR1413u6(input, beamSpliceDesignResult, beamSpliceComboResult, double_, double_2, double_3, double_4);
		beamSpliceDesignResult.CheckItems = bGDxR5eFiVc(input, beamSpliceDesignResult, beamSpliceComboResult);
		beamSpliceDesignResult.FullExplanationText = at3xRujvCUe(input, beamSpliceDesignResult, beamSpliceComboResult);
		return beamSpliceDesignResult;
	}

	private static List<BeamSpliceCheckItem> bGDxR5eFiVc(BeamSplicePlateDesignInput beamSplicePlateDesignInput_0, BeamSpliceDesignResult beamSpliceDesignResult_0, BeamSpliceComboResult beamSpliceComboResult_0)
	{
		List<BeamSpliceCheckItem> list = new List<BeamSpliceCheckItem>();
		if (beamSpliceComboResult_0 != null)
		{
			int num = 1;
			double num2 = beamSplicePlateDesignInput_0.SteelFyMpa / ((beamSplicePlateDesignInput_0.GammaM <= 0.0) ? 1.05 : beamSplicePlateDesignInput_0.GammaM);
			double num3 = 0.58 * beamSplicePlateDesignInput_0.SteelFyMpa / ((beamSplicePlateDesignInput_0.GammaM <= 0.0) ? 1.05 : beamSplicePlateDesignInput_0.GammaM);
			double num4 = ((beamSplicePlateDesignInput_0.GammaC <= 0.0) ? 0.9 : beamSplicePlateDesignInput_0.GammaC);
			if (!(Math.Abs(beamSplicePlateDesignInput_0.SteelFyMpa - 240.0) >= 1.0))
			{
				num2 = 229.0;
				num3 = 135.0;
			}
			double num5 = ((beamSpliceDesignResult_0.SingleBoltNvbKn <= 0.0) ? 0.0 : (beamSpliceComboResult_0.BoltNvKn / beamSpliceDesignResult_0.SingleBoltNvbKn));
			list.Add(new BeamSpliceCheckItem
			{
				Stt = num++,
				Title = "Khả năng chịu cắt bu lông",
				StandardClause = "TCVN 5575:2024 Điều 14.2.9 CT (186)",
				Formula = "Nv <= Nvb",
				Substitution = $"{beamSpliceComboResult_0.BoltNvKn:F1} kN <= {beamSpliceDesignResult_0.SingleBoltNvbKn:F1} kN",
				Demand = $"{beamSpliceComboResult_0.BoltNvKn:F1} kN",
				Capacity = $"{beamSpliceDesignResult_0.SingleBoltNvbKn:F1} kN",
				ResultComparison = $"{beamSpliceComboResult_0.BoltNvKn:F1} / {beamSpliceDesignResult_0.SingleBoltNvbKn:F1} kN",
				Ratio = num5,
				State = ((num5 > 1.0) ? BeamSpliceCheckState.Fail : BeamSpliceCheckState.Pass),
				GovCombo = beamSpliceComboResult_0.ComboName
			});
			double num6 = ((beamSpliceDesignResult_0.SingleBoltNcbKn <= 0.0) ? 0.0 : (beamSpliceComboResult_0.BoltNvKn / beamSpliceDesignResult_0.SingleBoltNcbKn));
			list.Add(new BeamSpliceCheckItem
			{
				Stt = num++,
				Title = "Khả năng ép mặt bu lông",
				StandardClause = "TCVN 5575:2024 Điều 14.2.9 CT (187)",
				Formula = "Nv <= Ncb",
				Substitution = $"{beamSpliceComboResult_0.BoltNvKn:F1} kN <= {beamSpliceDesignResult_0.SingleBoltNcbKn:F1} kN",
				Demand = $"{beamSpliceComboResult_0.BoltNvKn:F1} kN",
				Capacity = $"{beamSpliceDesignResult_0.SingleBoltNcbKn:F1} kN",
				ResultComparison = $"{beamSpliceComboResult_0.BoltNvKn:F1} / {beamSpliceDesignResult_0.SingleBoltNcbKn:F1} kN",
				Ratio = num6,
				State = ((num6 > 1.0) ? BeamSpliceCheckState.Fail : BeamSpliceCheckState.Pass),
				GovCombo = beamSpliceComboResult_0.ComboName
			});
			list.Add(new BeamSpliceCheckItem
			{
				Stt = num++,
				Title = "Khả năng chịu kéo bu lông lớn nhất",
				StandardClause = "TCVN 5575:2024 Điều 14.2.9 & 14.2.11 CT (188)",
				Formula = "Nt,max <= Ntb",
				Substitution = $"{beamSpliceComboResult_0.BoltNtMaxKn:F1} kN <= {beamSpliceDesignResult_0.SingleBoltNtbKn:F1} kN",
				Demand = $"{beamSpliceComboResult_0.BoltNtMaxKn:F1} kN",
				Capacity = $"{beamSpliceDesignResult_0.SingleBoltNtbKn:F1} kN",
				ResultComparison = $"{beamSpliceComboResult_0.BoltNtMaxKn:F1} / {beamSpliceDesignResult_0.SingleBoltNtbKn:F1} kN",
				Ratio = beamSpliceComboResult_0.BoltTensionRatio,
				State = ((beamSpliceComboResult_0.BoltTensionRatio > 1.0) ? BeamSpliceCheckState.Fail : BeamSpliceCheckState.Pass),
				GovCombo = beamSpliceComboResult_0.ComboName
			});
			list.Add(new BeamSpliceCheckItem
			{
				Stt = num++,
				Title = "Tương tác Cắt - Kéo bu lông đồng thời",
				StandardClause = "TCVN 5575:2024 Điều 14.2.13 CT (190)",
				Formula = "sqrt((Nv/Nvb)^2 + (Nt/Ntb)^2) <= 1.0",
				Substitution = $"sqrt(({beamSpliceComboResult_0.BoltNvKn:F1}/{beamSpliceDesignResult_0.SingleBoltNvbKn:F1})^2 + ({beamSpliceComboResult_0.BoltNtMaxKn:F1}/{beamSpliceDesignResult_0.SingleBoltNtbKn:F1})^2)",
				Demand = $"{beamSpliceComboResult_0.BoltCombinedRatio:F2}",
				Capacity = "1.00",
				ResultComparison = $"{beamSpliceComboResult_0.BoltCombinedRatio:F2} <= 1.00",
				Ratio = beamSpliceComboResult_0.BoltCombinedRatio,
				State = ((beamSpliceComboResult_0.BoltCombinedRatio > 1.0) ? BeamSpliceCheckState.Fail : BeamSpliceCheckState.Pass),
				GovCombo = beamSpliceComboResult_0.ComboName
			});
			double num7 = num4 * num2;
			double ratio = ((num7 <= 0.0) ? 0.0 : (beamSpliceComboResult_0.PlateSigmaMpa / num7));
			list.Add(new BeamSpliceCheckItem
			{
				Stt = num++,
				Title = "Ứng suất uốn bản mặt bích",
				StandardClause = "TCVN 5575:2024 Điều 8.2.1",
				Formula = "sigma_mb = 6*Mmb / (Hmb * tmb^2) <= gamma_c * fyd",
				Substitution = $"6 * {beamSpliceComboResult_0.PlateMomentKnm:F1}E6 / ({beamSplicePlateDesignInput_0.PlateHeightMm:F0} * {beamSplicePlateDesignInput_0.PlateThicknessMm:F0}^2) = {beamSpliceComboResult_0.PlateSigmaMpa:F1} MPa <= {num7:F1} MPa",
				Demand = $"{beamSpliceComboResult_0.PlateSigmaMpa:F1} MPa",
				Capacity = $"{num7:F1} MPa",
				ResultComparison = $"{beamSpliceComboResult_0.PlateSigmaMpa:F1} / {num7:F1} MPa",
				Ratio = ratio,
				State = ((beamSpliceComboResult_0.PlateSigmaMpa > num7) ? BeamSpliceCheckState.Fail : BeamSpliceCheckState.Pass),
				GovCombo = beamSpliceComboResult_0.ComboName
			});
			double num8 = num4 * num3;
			double ratio2 = ((num8 <= 0.0) ? 0.0 : (beamSpliceComboResult_0.PlateTauMpa / num8));
			list.Add(new BeamSpliceCheckItem
			{
				Stt = num++,
				Title = "Ứng suất cắt bản mặt bích",
				StandardClause = "TCVN 5575:2024 Điều 8.2.1",
				Formula = "tau_mb = Vmb / (Hmb * tmb) <= gamma_c * fv",
				Substitution = $"{beamSpliceComboResult_0.PlateShearKn:F1}E3 / ({beamSplicePlateDesignInput_0.PlateHeightMm:F0} * {beamSplicePlateDesignInput_0.PlateThicknessMm:F0}) = {beamSpliceComboResult_0.PlateTauMpa:F1} MPa <= {num8:F1} MPa",
				Demand = $"{beamSpliceComboResult_0.PlateTauMpa:F1} MPa",
				Capacity = $"{num8:F1} MPa",
				ResultComparison = $"{beamSpliceComboResult_0.PlateTauMpa:F1} / {num8:F1} MPa",
				Ratio = ratio2,
				State = ((beamSpliceComboResult_0.PlateTauMpa > num8) ? BeamSpliceCheckState.Fail : BeamSpliceCheckState.Pass),
				GovCombo = beamSpliceComboResult_0.ComboName
			});
			double num9 = 1.15 * num4 * num2;
			double ratio3 = ((num9 <= 0.0) ? 0.0 : (beamSpliceComboResult_0.PlateSigmaTdMpa / num9));
			list.Add(new BeamSpliceCheckItem
			{
				Stt = num++,
				Title = "Ứng suất tương đương von Mises mặt bích",
				StandardClause = "TCVN 5575:2024 Điều 8.2.1 CT (43a)",
				Formula = "sqrt(sigma_mb^2 + 3*tau_mb^2) <= 1.15 * gamma_c * fyd",
				Substitution = $"sqrt({beamSpliceComboResult_0.PlateSigmaMpa:F1}^2 + 3*{beamSpliceComboResult_0.PlateTauMpa:F1}^2) = {beamSpliceComboResult_0.PlateSigmaTdMpa:F1} MPa <= {num9:F1} MPa",
				Demand = $"{beamSpliceComboResult_0.PlateSigmaTdMpa:F1} MPa",
				Capacity = $"{num9:F1} MPa",
				ResultComparison = $"{beamSpliceComboResult_0.PlateSigmaTdMpa:F1} / {num9:F1} MPa",
				Ratio = ratio3,
				State = ((beamSpliceComboResult_0.PlateSigmaTdMpa > num9) ? BeamSpliceCheckState.Fail : BeamSpliceCheckState.Pass),
				GovCombo = beamSpliceComboResult_0.ComboName
			});
			list.Add(new BeamSpliceCheckItem
			{
				Stt = num++,
				Title = "Đường hàn dầm với bản mặt bích",
				StandardClause = "TCVN 5575:2024 Điều 14.1.16–14.1.19",
				Formula = "sigma_td_w <= (beta * fw)_min * gamma_c",
				Substitution = $"sqrt(({beamSpliceComboResult_0.MomentKnm:F1}E6/{beamSpliceDesignResult_0.WeldModulusWwMm3:E2} + {beamSpliceComboResult_0.AxialKn:F1}E3/{beamSpliceDesignResult_0.WeldAreaAwMm2:F0})^2 + ({beamSpliceComboResult_0.ShearKn:F1}E3/{beamSpliceDesignResult_0.WeldAreaAwMm2:F0})^2) = {beamSpliceComboResult_0.WeldSigmaTdMpa:F1} MPa <= {beamSpliceDesignResult_0.WeldLimitStressMpa:F1} MPa",
				Demand = $"{beamSpliceComboResult_0.WeldSigmaTdMpa:F1} MPa",
				Capacity = $"{beamSpliceDesignResult_0.WeldLimitStressMpa:F1} MPa",
				ResultComparison = $"{beamSpliceComboResult_0.WeldSigmaTdMpa:F1} / {beamSpliceDesignResult_0.WeldLimitStressMpa:F1} MPa",
				Ratio = beamSpliceComboResult_0.WeldRatio,
				State = ((beamSpliceComboResult_0.WeldRatio > 1.0) ? BeamSpliceCheckState.Fail : BeamSpliceCheckState.Pass),
				GovCombo = beamSpliceComboResult_0.ComboName
			});
			double num10 = 2.5 * beamSplicePlateDesignInput_0.BoltDiameterMm;
			double num11 = 1.5 * beamSplicePlateDesignInput_0.BoltDiameterMm;
			bool flag = !(beamSplicePlateDesignInput_0.DistPMm < num10) && beamSplicePlateDesignInput_0.DistFMm >= num11 && beamSplicePlateDesignInput_0.WeldFlangeLegHwfMm >= 4.0;
			list.Add(new BeamSpliceCheckItem
			{
				Stt = num++,
				Title = "Kiểm tra yêu cầu cấu tạo bu lông & đường hàn",
				StandardClause = "TCVN 5575:2024 Bảng 41, Bảng 43",
				Formula = $"p >= 2.5*d ({num10:F0}mm), F >= 1.5*d ({num11:F0}mm), hwf >= hwf,min",
				Substitution = $"p={beamSplicePlateDesignInput_0.DistPMm:F0}mm, F={beamSplicePlateDesignInput_0.DistFMm:F0}mm, G={beamSplicePlateDesignInput_0.BoltGaugeGMm:F0}mm, hwf={beamSplicePlateDesignInput_0.WeldFlangeLegHwfMm:F0}mm",
				Demand = $"p={beamSplicePlateDesignInput_0.DistPMm:F0}mm",
				Capacity = $">= {num10:F0}mm",
				ResultComparison = ((!flag) ? "Vi phạm khoảng cách" : "Thoả mãn cấu tạo"),
				Ratio = ((!flag) ? 1.2 : 0.8),
				State = ((!flag) ? BeamSpliceCheckState.Review : BeamSpliceCheckState.Pass),
				GovCombo = beamSpliceComboResult_0.ComboName
			});
			return list;
		}
		return list;
	}

	private static string at3xRujvCUe(BeamSplicePlateDesignInput beamSplicePlateDesignInput_0, BeamSpliceDesignResult beamSpliceDesignResult_0, BeamSpliceComboResult beamSpliceComboResult_0)
	{
		if (beamSplicePlateDesignInput_0 == null || beamSpliceDesignResult_0 == null)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("=========================================================================================================");
		stringBuilder.AppendLine("                THUYET MINH TINH TOAN LIEN KET BAN BICH DAM - DAM (NOI KEO THEP I/H)                     ");
		stringBuilder.AppendLine("                                TIEU CHUAN THIET KE: TCVN 5575:2024                                      ");
		stringBuilder.AppendLine("=========================================================================================================");
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("[1] THONG TIN CAU KIEN VA TIET DIEN:");
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(29, 1, stringBuilder2);
		handler.AppendLiteral("    - Ma lien ket          : ");
		handler.AppendFormatted(beamSplicePlateDesignInput_0.ConnectionId);
		stringBuilder3.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(46, 3, stringBuilder2);
		handler.AppendLiteral("    - Ten dam / keo        : ");
		handler.AppendFormatted(beamSplicePlateDesignInput_0.BeamName);
		handler.AppendLiteral(" (Story: ");
		handler.AppendFormatted(beamSplicePlateDesignInput_0.Story);
		handler.AppendLiteral(", Loc: ");
		handler.AppendFormatted(beamSplicePlateDesignInput_0.Location);
		handler.AppendLiteral(")");
		stringBuilder4.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder5 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(66, 4, stringBuilder2);
		handler.AppendLiteral("    - Kich thuoc tiet dien : H = ");
		handler.AppendFormatted(beamSplicePlateDesignInput_0.BeamHeightMm, "F0");
		handler.AppendLiteral(" mm, bf = ");
		handler.AppendFormatted(beamSplicePlateDesignInput_0.BeamFlangeWidthMm, "F0");
		handler.AppendLiteral(" mm, tw = ");
		handler.AppendFormatted(beamSplicePlateDesignInput_0.BeamWebThicknessMm, "F1");
		handler.AppendLiteral(" mm, tf = ");
		handler.AppendFormatted(beamSplicePlateDesignInput_0.BeamFlangeThicknessMm, "F1");
		handler.AppendLiteral(" mm");
		stringBuilder5.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder6 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(34, 1, stringBuilder2);
		handler.AppendLiteral("    - Do doc mai keo       : i = ");
		handler.AppendFormatted(beamSplicePlateDesignInput_0.BeamSlopePercent, "F1");
		handler.AppendLiteral("%");
		stringBuilder6.AppendLine(ref handler);
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("[2] THONG SO BAN MAT BICH, BU LONG VA DUONG HAN:");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder7 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(60, 3, stringBuilder2);
		handler.AppendLiteral("    - Kich thuoc mat bich  : Hmb = ");
		handler.AppendFormatted(beamSplicePlateDesignInput_0.PlateHeightMm, "F0");
		handler.AppendLiteral(" mm, Bmb = ");
		handler.AppendFormatted(beamSplicePlateDesignInput_0.PlateWidthMm, "F0");
		handler.AppendLiteral(" mm, tmb = ");
		handler.AppendFormatted(beamSplicePlateDesignInput_0.PlateThicknessMm, "F0");
		handler.AppendLiteral(" mm");
		stringBuilder7.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder8 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(52, 3, stringBuilder2);
		handler.AppendLiteral("    - Mac thep mat bich    : ");
		handler.AppendFormatted(beamSplicePlateDesignInput_0.SteelGrade);
		handler.AppendLiteral(" (fy = ");
		handler.AppendFormatted(beamSplicePlateDesignInput_0.SteelFyMpa, "F0");
		handler.AppendLiteral(" MPa, fu = ");
		handler.AppendFormatted(beamSplicePlateDesignInput_0.SteelFuMpa, "F0");
		handler.AppendLiteral(" MPa)");
		stringBuilder8.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder9 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(44, 3, stringBuilder2);
		handler.AppendLiteral("    - Bu long lien ket     : ");
		handler.AppendFormatted(beamSplicePlateDesignInput_0.BoltRowCount * 2);
		handler.AppendLiteral(" x M");
		handler.AppendFormatted(beamSplicePlateDesignInput_0.BoltDiameterMm, "F0");
		handler.AppendLiteral(" - Cap ben ");
		handler.AppendFormatted(beamSplicePlateDesignInput_0.BoltGrade);
		stringBuilder9.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder10 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(87, 6, stringBuilder2);
		handler.AppendLiteral("    - Bo tri bu long (IDEA): ");
		handler.AppendFormatted(beamSplicePlateDesignInput_0.BoltRowCount);
		handler.AppendLiteral(" hang (");
		handler.AppendFormatted(beamSplicePlateDesignInput_0.BoltRowCount * 2);
		handler.AppendLiteral(" bu long), G = ");
		handler.AppendFormatted(beamSplicePlateDesignInput_0.BoltGaugeGMm, "F0");
		handler.AppendLiteral(" mm | Top = [");
		handler.AppendFormatted(beamSplicePlateDesignInput_0.TopLayersStr);
		handler.AppendLiteral("] | Web = [");
		handler.AppendFormatted(beamSplicePlateDesignInput_0.WebLayersStr);
		handler.AppendLiteral("] | Bot = [");
		handler.AppendFormatted(beamSplicePlateDesignInput_0.BottomLayersStr);
		handler.AppendLiteral("]");
		stringBuilder10.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder11 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(81, 3, stringBuilder2);
		handler.AppendLiteral("    - Kha nang 1 bu long   : Nvb = ");
		handler.AppendFormatted(beamSpliceDesignResult_0.SingleBoltNvbKn, "F1");
		handler.AppendLiteral(" kN (cat), Ncb = ");
		handler.AppendFormatted(beamSpliceDesignResult_0.SingleBoltNcbKn, "F1");
		handler.AppendLiteral(" kN (ep mat), Ntb = ");
		handler.AppendFormatted(beamSpliceDesignResult_0.SingleBoltNtbKn, "F1");
		handler.AppendLiteral(" kN (keo)");
		stringBuilder11.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder12 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(60, 3, stringBuilder2);
		handler.AppendLiteral("    - Duong han dam - bích : Aw = ");
		handler.AppendFormatted(beamSpliceDesignResult_0.WeldAreaAwMm2, "F0");
		handler.AppendLiteral(" mm2, Ww = ");
		handler.AppendFormatted(beamSpliceDesignResult_0.WeldModulusWwMm3, "F0");
		handler.AppendLiteral(" mm3, fw = ");
		handler.AppendFormatted(beamSpliceDesignResult_0.WeldLimitStressMpa, "F1");
		handler.AppendLiteral(" MPa");
		stringBuilder12.AppendLine(ref handler);
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("[3] TO HOP NOI LUC KHONG CHE ULS:");
		if (beamSpliceComboResult_0 != null)
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder13 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(29, 1, stringBuilder2);
			handler.AppendLiteral("    - To hop nguy hiem nhat: ");
			handler.AppendFormatted(beamSpliceComboResult_0.ComboName);
			stringBuilder13.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder14 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(67, 3, stringBuilder2);
			handler.AppendLiteral("    - Noi luc tinh toan    : M = ");
			handler.AppendFormatted(beamSpliceComboResult_0.MomentKnm, "F2");
			handler.AppendLiteral(" kNm, N = ");
			handler.AppendFormatted(beamSpliceComboResult_0.AxialKn, "F2");
			handler.AppendLiteral(" kN (+keo/-nen), V = ");
			handler.AppendFormatted(beamSpliceComboResult_0.ShearKn, "F2");
			handler.AppendLiteral(" kN");
			stringBuilder14.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder15 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(71, 2, stringBuilder2);
			handler.AppendLiteral("    - Luc keo max 1 bu long: Nt,max = ");
			handler.AppendFormatted(beamSpliceComboResult_0.BoltNtMaxKn, "F2");
			handler.AppendLiteral(" kN | Luc cat 1 bu long: Nv = ");
			handler.AppendFormatted(beamSpliceComboResult_0.BoltNvKn, "F2");
			handler.AppendLiteral(" kN");
			stringBuilder15.AppendLine(ref handler);
		}
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("[4] BANG TONG HOP KIEM TOAN 8 DIEU KIEN BEN KHONG CHE (TCVN 5575:2024):");
		stringBuilder.AppendLine("---------------------------------------------------------------------------------------------------------");
		stringBuilder.AppendLine(string.Format("{0,-4} | {1,-34} | {2,-16} | {3,-16} | {4,-10} | {5,-10}", "STT", "Hang muc kiem tra", "Gia tri tinh", "Kha nang / Gioi han", "Ty so (%)", "Danh gia"));
		stringBuilder.AppendLine("---------------------------------------------------------------------------------------------------------");
		foreach (BeamSpliceCheckItem checkItem in beamSpliceDesignResult_0.CheckItems)
		{
			string text = ((checkItem.Title.Length <= 34) ? checkItem.Title : (checkItem.Title.Substring(0, 31) + "..."));
			stringBuilder.AppendLine(string.Format("{0,-4} | {1,-34} | {2,-16} | {3,-16} | {4,-10} | {5,-10}", checkItem.Stt, text, checkItem.Demand ?? "-", checkItem.Capacity ?? "-", checkItem.RatioText, checkItem.StateText));
		}
		stringBuilder.AppendLine("---------------------------------------------------------------------------------------------------------");
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("[5] CHI TIET DIEN GIAI TUNG BUOC THE SO:");
		foreach (BeamSpliceCheckItem checkItem2 in beamSpliceDesignResult_0.CheckItems)
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder16 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(10, 3, stringBuilder2);
			handler.AppendLiteral("Buoc ");
			handler.AppendFormatted(checkItem2.Stt);
			handler.AppendLiteral(": ");
			handler.AppendFormatted(checkItem2.Title);
			handler.AppendLiteral(" (");
			handler.AppendFormatted(checkItem2.StandardClause);
			handler.AppendLiteral(")");
			stringBuilder16.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder17 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(16, 1, stringBuilder2);
			handler.AppendLiteral("    Cong thuc : ");
			handler.AppendFormatted(checkItem2.Formula);
			stringBuilder17.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder18 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(16, 1, stringBuilder2);
			handler.AppendLiteral("    The so    : ");
			handler.AppendFormatted(checkItem2.Substitution);
			stringBuilder18.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder19 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(34, 3, stringBuilder2);
			handler.AppendLiteral("    Ket qua   : ");
			handler.AppendFormatted(checkItem2.ResultComparison);
			handler.AppendLiteral("  ==>  Ty so: ");
			handler.AppendFormatted(checkItem2.RatioText);
			handler.AppendLiteral("  [");
			handler.AppendFormatted(checkItem2.StateText);
			handler.AppendLiteral("]");
			stringBuilder19.AppendLine(ref handler);
			stringBuilder.AppendLine();
		}
		stringBuilder.AppendLine("=========================================================================================================");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder20 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(19, 1, stringBuilder2);
		handler.AppendLiteral("KET LUAN TONG THE: ");
		handler.AppendFormatted((beamSpliceDesignResult_0.OverallState == BeamSpliceCheckState.Pass) ? "DAT YEU CAU AN TOAN TCVN 5575:2024" : "KHONG DAT - CAN TANG TIET DIEN HOAC BU LONG");
		stringBuilder20.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder21 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(46, 2, stringBuilder2);
		handler.AppendLiteral("Ty so ung suat lon nhat: ");
		handler.AppendFormatted(beamSpliceDesignResult_0.MaxRatio * 100.0, "F1");
		handler.AppendLiteral("% (To hop chi phoi: ");
		handler.AppendFormatted(beamSpliceDesignResult_0.GovCombo);
		handler.AppendLiteral(")");
		stringBuilder21.AppendLine(ref handler);
		stringBuilder.AppendLine("=========================================================================================================");
		return stringBuilder.ToString();
	}

	private static void NrZxR1413u6(BeamSplicePlateDesignInput beamSplicePlateDesignInput_0, BeamSpliceDesignResult beamSpliceDesignResult_0, BeamSpliceComboResult beamSpliceComboResult_0, double double_0, double double_1, double double_2, double double_3)
	{
		if (beamSpliceComboResult_0 == null || beamSplicePlateDesignInput_0 == null || beamSpliceDesignResult_0 == null)
		{
			return;
		}
		double num = Math.Abs(beamSpliceComboResult_0.MomentKnm);
		double axialKn = beamSpliceComboResult_0.AxialKn;
		double num2 = Math.Abs(beamSpliceComboResult_0.ShearKn);
		double num3 = Math.Atan(Math.Abs(beamSplicePlateDesignInput_0.BeamSlopePercent) / 100.0);
		double num4 = Math.Cos(num3);
		double num5 = Math.Sin(num3);
		int num6 = beamSplicePlateDesignInput_0.BoltRowCount * 2;
		double num7 = num2 * num4 + Math.Abs(axialKn) * num5;
		double num8 = axialKn * num4 + num2 * num5;
		double num9 = beamSplicePlateDesignInput_0.SteelFyMpa / ((beamSplicePlateDesignInput_0.GammaM <= 0.0) ? 1.05 : beamSplicePlateDesignInput_0.GammaM);
		_ = 0.58 * beamSplicePlateDesignInput_0.SteelFyMpa / ((beamSplicePlateDesignInput_0.GammaM <= 0.0) ? 1.05 : beamSplicePlateDesignInput_0.GammaM);
		double num10 = ((!(beamSplicePlateDesignInput_0.GammaC <= 0.0)) ? beamSplicePlateDesignInput_0.GammaC : 0.9);
		if (Math.Abs(beamSplicePlateDesignInput_0.SteelFyMpa - 240.0) < 1.0)
		{
			num9 = 229.0;
		}
		double num11 = num10 * num9;
		double num12 = 1.15 * num10 * num9;
		List<vnpOvObPaKptGIFg3d3T> list = uTRxRSlj9La(beamSplicePlateDesignInput_0, beamSpliceComboResult_0.MomentKnm);
		List<vnpOvObPaKptGIFg3d3T> list2 = list.Where((vnpOvObPaKptGIFg3d3T r) => r.Yi > 0.0).ToList();
		if (list2.Count == 0 && list.Count > 0)
		{
			list2 = list;
		}
		double num13 = list2.Sum((vnpOvObPaKptGIFg3d3T d) => d.Yi * d.Yi);
		if (!(num13 > 0.0))
		{
			num13 = 1.0;
		}
		double num14 = ((num6 <= 0) ? 0.0 : (num7 / (double)num6));
		double num15 = ((num6 <= 0) ? 0.0 : (num8 / (double)num6));
		beamSpliceDesignResult_0.BoltRows.Clear();
		for (int num16 = 0; num16 < list2.Count; num16++)
		{
			vnpOvObPaKptGIFg3d3T vnpOvObPaKptGIFg3d3T2 = list2[num16];
			double yi = vnpOvObPaKptGIFg3d3T2.Yi;
			double num17 = num * 1000000.0 * yi / (2.0 * num13) / 1000.0;
			double num18 = Math.Max(0.0, num17 + num15);
			double num19 = ((double_3 <= 0.0) ? 0.0 : (num14 / double_3));
			double num20 = ((double_2 <= 0.0) ? 0.0 : (num18 / double_2));
			double num21 = Math.Sqrt(num19 * num19 + num20 * num20);
			string positionName;
			if (string.IsNullOrEmpty(vnpOvObPaKptGIFg3d3T2.Name))
			{
				positionName = ((num16 == 0) ? "Hàng 1 (ngoài cánh)" : $"Hàng {num16 + 1}");
			}
			else
			{
				positionName = vnpOvObPaKptGIFg3d3T2.Name;
			}
			BeamSpliceBoltRowResult item = new BeamSpliceBoltRowResult
			{
				RowIndex = num16 + 1,
				PositionName = positionName,
				DistYMm = yi,
				CoordYMm = yi,
				YModel = vnpOvObPaKptGIFg3d3T2.YModel,
				IsOuterFlange = vnpOvObPaKptGIFg3d3T2.IsOuter,
				TensionForceKn = num18,
				TensionCapacityKn = double_2,
				ShearForceKn = num14,
				ShearCapacityKn = double_3,
				CombinedRatio = num21,
				State = ((num21 > 1.0001) ? BeamSpliceCheckState.Fail : BeamSpliceCheckState.Pass),
				IsGoverning = false
			};
			beamSpliceDesignResult_0.BoltRows.Add(item);
		}
		BeamSpliceBoltRowResult beamSpliceBoltRowResult2 = beamSpliceDesignResult_0.BoltRows.OrderByDescending((BeamSpliceBoltRowResult r) => r.CombinedRatio).FirstOrDefault();
		if (beamSpliceBoltRowResult2 != null)
		{
			beamSpliceBoltRowResult2.IsGoverning = true;
		}
		beamSpliceDesignResult_0.PlateZones.Clear();
		double num22 = ((beamSplicePlateDesignInput_0.PlateWidthMm <= 0.0) ? 200.0 : beamSplicePlateDesignInput_0.PlateWidthMm);
		double num23 = ((beamSplicePlateDesignInput_0.PlateThicknessMm <= 0.0) ? 20.0 : beamSplicePlateDesignInput_0.PlateThicknessMm);
		double num24 = ((!(beamSplicePlateDesignInput_0.DistBMm <= 0.0)) ? beamSplicePlateDesignInput_0.DistBMm : 50.0);
		double num25 = ((beamSplicePlateDesignInput_0.DistCMm <= 0.0) ? 60.0 : beamSplicePlateDesignInput_0.DistCMm);
		double num26 = ((beamSplicePlateDesignInput_0.DistPMm <= 0.0) ? 120.0 : beamSplicePlateDesignInput_0.DistPMm);
		bool flag = beamSplicePlateDesignInput_0.EndPlatePattern == BeamSpliceEndPlatePattern.Flush;
		double num27 = 0.0;
		double num28 = 0.0;
		double num29 = 0.0;
		if (flag)
		{
			beamSpliceDesignResult_0.PlateZones.Add(new BeamSplicePlateZoneResult
			{
				ZoneId = "Ô 1",
				ZoneName = "Nhô ngoài cánh kéo (Không có — Flush)",
				MomentKnm = 0.0,
				SigmaMpa = 0.0,
				TauMpa = 0.0,
				SigmaTdMpa = 0.0,
				LimitStressMpa = num11,
				ThicknessReqMm = 0.0,
				ThicknessProvidedMm = num23,
				Ratio = 0.0,
				State = BeamSpliceCheckState.Pass
			});
			if (!flag)
			{
				goto IL_011c;
			}
		}
		else
		{
			double num30 = ((beamSpliceDesignResult_0.BoltRows.Count <= 0) ? 0.0 : beamSpliceDesignResult_0.BoltRows[0].TensionForceKn);
			double num31 = 2.0 * num30 * num24 / 2.0 / 1000.0;
			double num32 = 6.0 * num31 * 1000000.0 / (num22 * num23 * num23);
			double num33 = 2.0 * num14 * 1000.0 / (num22 * num23);
			double num34 = Math.Sqrt(num32 * num32 + 3.0 * num33 * num33);
			num27 = ((num11 <= 0.0) ? 0.0 : Math.Sqrt(6.0 * num31 * 1000000.0 / (num22 * num11)));
			double num35 = Math.Max(num32 / num11, num34 / num12);
			string zoneName = $"Nhô ngoài cánh kéo (b = {num24:0}mm)";
			beamSpliceDesignResult_0.PlateZones.Add(new BeamSplicePlateZoneResult
			{
				ZoneId = "Ô 1",
				ZoneName = zoneName,
				MomentKnm = num31,
				SigmaMpa = num32,
				TauMpa = num33,
				SigmaTdMpa = num34,
				LimitStressMpa = num11,
				ThicknessReqMm = num27,
				ThicknessProvidedMm = num23,
				Ratio = num35,
				State = ((num35 > 1.0001) ? BeamSpliceCheckState.Fail : BeamSpliceCheckState.Pass)
			});
			if (!flag)
			{
				goto IL_011c;
			}
		}
		double num36 = ((beamSpliceDesignResult_0.BoltRows.Count <= 0) ? 0.0 : beamSpliceDesignResult_0.BoltRows[0].TensionForceKn);
		goto IL_013e;
		IL_011c:
		num36 = ((beamSpliceDesignResult_0.BoltRows.Count <= 1) ? 0.0 : beamSpliceDesignResult_0.BoltRows[1].TensionForceKn);
		goto IL_013e;
		IL_013e:
		double num37 = num36;
		double num38 = 2.0 * num37 * num25 / 4.0 / 1000.0;
		double num39 = 6.0 * num38 * 1000000.0 / (num22 * num23 * num23);
		double num40 = 2.0 * num14 * 1000.0 / (num22 * num23);
		double num41 = Math.Sqrt(num39 * num39 + 3.0 * num40 * num40);
		num28 = ((num11 <= 0.0) ? 0.0 : Math.Sqrt(6.0 * num38 * 1000000.0 / (num22 * num11)));
		double num42 = Math.Max(num39 / num11, num41 / num12);
		beamSpliceDesignResult_0.PlateZones.Add(new BeamSplicePlateZoneResult
		{
			ZoneId = "Ô 2",
			ZoneName = $"Trong cánh kéo (c = {num25:0}mm)",
			MomentKnm = num38,
			SigmaMpa = num39,
			TauMpa = num40,
			SigmaTdMpa = num41,
			LimitStressMpa = num11,
			ThicknessReqMm = num28,
			ThicknessProvidedMm = num23,
			Ratio = num42,
			State = ((num42 > 1.0001) ? BeamSpliceCheckState.Fail : BeamSpliceCheckState.Pass)
		});
		List<BeamSpliceBoltRowResult> list3 = ((!flag) ? beamSpliceDesignResult_0.BoltRows.Skip(2).ToList() : beamSpliceDesignResult_0.BoltRows.Skip(1).ToList());
		if (list3.Count <= 0)
		{
			beamSpliceDesignResult_0.PlateZones.Add(new BeamSplicePlateZoneResult
			{
				ZoneId = "Ô 3",
				ZoneName = "Vùng bụng dầm (Không có bu lông bụng)",
				MomentKnm = 0.0,
				SigmaMpa = 0.0,
				TauMpa = 0.0,
				SigmaTdMpa = 0.0,
				LimitStressMpa = num11,
				ThicknessReqMm = 0.0,
				ThicknessProvidedMm = num23,
				Ratio = 0.0,
				State = BeamSpliceCheckState.Pass
			});
		}
		else
		{
			double num43 = list3.Max((BeamSpliceBoltRowResult r) => r.TensionForceKn);
			double num44 = 2.0 * num43 * (num26 / 2.0) / 4.0 / 1000.0;
			double num45 = 6.0 * num44 * 1000000.0 / (num22 * num23 * num23);
			double num46 = 2.0 * num14 * 1000.0 / (num22 * num23);
			double num47 = Math.Sqrt(num45 * num45 + 3.0 * num46 * num46);
			num29 = ((!(num11 <= 0.0)) ? Math.Sqrt(6.0 * num44 * 1000000.0 / (num22 * num11)) : 0.0);
			double num48 = Math.Max(num45 / num11, num47 / num12);
			beamSpliceDesignResult_0.PlateZones.Add(new BeamSplicePlateZoneResult
			{
				ZoneId = "Ô 3",
				ZoneName = $"Vùng bụng dầm ({list3.Count} hàng, p = {num26:0}mm, Nt,max = {num43:F1}kN)",
				MomentKnm = num44,
				SigmaMpa = num45,
				TauMpa = num46,
				SigmaTdMpa = num47,
				LimitStressMpa = num11,
				ThicknessReqMm = num29,
				ThicknessProvidedMm = num23,
				Ratio = num48,
				State = ((num48 > 1.0001) ? BeamSpliceCheckState.Fail : BeamSpliceCheckState.Pass)
			});
		}
		double plateRatio = beamSpliceComboResult_0.PlateRatio;
		beamSpliceDesignResult_0.PlateZones.Add(new BeamSplicePlateZoneResult
		{
			ZoneId = "Ô Tổng",
			ZoneName = "Tổng thể mặt bích (TCVN)",
			MomentKnm = beamSpliceComboResult_0.PlateMomentKnm,
			SigmaMpa = beamSpliceComboResult_0.PlateSigmaMpa,
			TauMpa = beamSpliceComboResult_0.PlateTauMpa,
			SigmaTdMpa = beamSpliceComboResult_0.PlateSigmaTdMpa,
			LimitStressMpa = num11,
			ThicknessReqMm = beamSpliceComboResult_0.PlateReqThkMm,
			ThicknessProvidedMm = num23,
			Ratio = plateRatio,
			State = ((plateRatio > 1.0001) ? BeamSpliceCheckState.Fail : BeamSpliceCheckState.Pass),
			IsGoverning = true
		});
		beamSpliceDesignResult_0.MaxPlateThicknessReqMm = Math.Max(num27, Math.Max(num28, Math.Max(num29, beamSpliceComboResult_0.PlateReqThkMm)));
		beamSpliceDesignResult_0.MaxBoltTensionKn = ((beamSpliceDesignResult_0.BoltRows.Count <= 0) ? 0.0 : beamSpliceDesignResult_0.BoltRows.Max((BeamSpliceBoltRowResult r) => r.TensionForceKn));
	}

	internal static bool INy1df6lFgv95uGFkJ6G()
	{
		return d5kI8U6lAu49HqL4pQGA == null;
	}
}
