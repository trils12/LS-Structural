using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetMoment;

public static class BeamColumnMomentCalculator
{
	public sealed class id0dhSbJ5YxaG2HMfrew
	{
		[CompilerGenerated]
		private string CEnbJuoiaZc;

		[CompilerGenerated]
		private double xFZbJ1RIVAL;

		[CompilerGenerated]
		private double yKybJ7EBXVH;

		[CompilerGenerated]
		private bool iq2bJOnPIgb;

		internal static object I0boK0fo6IUNr418PHNX;

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return CEnbJuoiaZc;
			}
			[CompilerGenerated]
			set
			{
				CEnbJuoiaZc = value;
			}
		}

		public double YModel
		{
			[CompilerGenerated]
			get
			{
				return xFZbJ1RIVAL;
			}
			[CompilerGenerated]
			set
			{
				xFZbJ1RIVAL = value;
			}
		}

		public double Yi
		{
			[CompilerGenerated]
			get
			{
				return yKybJ7EBXVH;
			}
			[CompilerGenerated]
			set
			{
				yKybJ7EBXVH = value;
			}
		}

		public bool IsOuter
		{
			[CompilerGenerated]
			get
			{
				return iq2bJOnPIgb;
			}
			[CompilerGenerated]
			set
			{
				iq2bJOnPIgb = value;
			}
		}

		internal static bool Yw0D6sforGYKMri3Y1KD()
		{
			return I0boK0fo6IUNr418PHNX == null;
		}
	}

	private static object v666Oo6xIRuKsgv4Sr3L;

	public static void VPmx63hJ40g(BeamColumnMomentDesignInput beamColumnMomentDesignInput_0, out double double_0, out double double_1, out double double_2, out double double_3)
	{
		if (beamColumnMomentDesignInput_0 == null)
		{
			double num = 0.0;
			double_3 = 0.0;
			double num2 = num;
			num = 0.0;
			double_2 = num2;
			double num3 = num;
			num = 0.0;
			double_1 = num3;
			double_0 = num;
			return;
		}
		double boltFvbMpa = beamColumnMomentDesignInput_0.BoltFvbMpa;
		double boltFcbMpa = beamColumnMomentDesignInput_0.BoltFcbMpa;
		double boltFtbMpa = beamColumnMomentDesignInput_0.BoltFtbMpa;
		double boltDiameterMm = beamColumnMomentDesignInput_0.BoltDiameterMm;
		double num4 = ((beamColumnMomentDesignInput_0.BoltGrossAreaMm2 <= 0.0) ? (Math.PI * boltDiameterMm * boltDiameterMm / 4.0) : beamColumnMomentDesignInput_0.BoltGrossAreaMm2);
		double num5 = ((beamColumnMomentDesignInput_0.BoltNetAreaMm2 <= 0.0) ? (0.78 * num4) : beamColumnMomentDesignInput_0.BoltNetAreaMm2);
		double num6 = ((beamColumnMomentDesignInput_0.GammaB <= 0.0) ? 0.9 : beamColumnMomentDesignInput_0.GammaB);
		double num7 = ((beamColumnMomentDesignInput_0.GammaC <= 0.0) ? 0.9 : beamColumnMomentDesignInput_0.GammaC);
		double num8 = Math.Min(beamColumnMomentDesignInput_0.PlateThicknessMm, beamColumnMomentDesignInput_0.ColFlangeThicknessMm);
		if (num8 <= 0.0)
		{
			num8 = beamColumnMomentDesignInput_0.PlateThicknessMm;
		}
		double num9 = boltFvbMpa * num4 * 1.0 * num6 * num7;
		double_0 = num9 / 1000.0;
		double num10 = boltFcbMpa * boltDiameterMm * num8 * num6 * num7;
		double_1 = num10 / 1000.0;
		double num11 = boltFtbMpa * num5 * num7;
		double_2 = num11 / 1000.0;
		double_3 = Math.Min(double_0, double_1);
	}

	public static void KODx6ZItkHW(BeamColumnMomentDesignInput beamColumnMomentDesignInput_0, out double double_0, out double double_1, out double double_2)
	{
		if (beamColumnMomentDesignInput_0 != null && beamColumnMomentDesignInput_0.BeamHeightMm > 0.0)
		{
			double beamHeightMm = beamColumnMomentDesignInput_0.BeamHeightMm;
			double beamFlangeWidthMm = beamColumnMomentDesignInput_0.BeamFlangeWidthMm;
			double beamWebThicknessMm = beamColumnMomentDesignInput_0.BeamWebThicknessMm;
			double beamFlangeThicknessMm = beamColumnMomentDesignInput_0.BeamFlangeThicknessMm;
			double num = ((beamColumnMomentDesignInput_0.WeldFlangeLegHwfMm <= 0.0) ? 8.0 : beamColumnMomentDesignInput_0.WeldFlangeLegHwfMm);
			double num2 = ((beamColumnMomentDesignInput_0.WeldWebLegHwwMm <= 0.0) ? 6.0 : beamColumnMomentDesignInput_0.WeldWebLegHwwMm);
			double num3 = Math.Max(0.0, beamFlangeWidthMm - 10.0);
			double num4 = 2.0 * num3 * num;
			double num5 = beamHeightMm / 2.0 + num / 2.0;
			double num6 = 2.0 * num4 * num5 * num5;
			double num7 = Math.Max(0.0, (beamFlangeWidthMm - beamWebThicknessMm) / 2.0 - 10.0);
			double num8 = 4.0 * num7 * num;
			double num9 = beamHeightMm / 2.0 - beamFlangeThicknessMm - num / 2.0;
			double num10 = 4.0 * num8 * num9 * num9;
			double num11 = Math.Max(0.0, beamHeightMm - 2.0 * beamFlangeThicknessMm - 10.0);
			double num12 = 2.0 * num11 * num2;
			double num13 = 2.0 * (num2 * Math.Pow(num11, 3.0) / 12.0);
			double_0 = num4 + num8 + num12;
			double_1 = num6 + num10 + num13;
			double num14 = beamHeightMm / 2.0 - beamFlangeThicknessMm + num / 2.0;
			if (!(num14 > 0.0))
			{
				num14 = 242.0;
			}
			double_2 = ((!(double_1 <= 0.0) && !(num14 <= 0.0)) ? (double_1 / num14) : 4610000.0);
		}
		else
		{
			double num15 = 0.0;
			double_2 = 0.0;
			double num16 = num15;
			num15 = 0.0;
			double_1 = num16;
			double_0 = num15;
		}
	}

	public static List<double> xYLx6PEv4QK(string string_0)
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

	public static List<id0dhSbJ5YxaG2HMfrew> gWfx6RY3XDR(BeamColumnMomentDesignInput beamColumnMomentDesignInput_0)
	{
		List<id0dhSbJ5YxaG2HMfrew> list = new List<id0dhSbJ5YxaG2HMfrew>();
		if (beamColumnMomentDesignInput_0 == null || !(beamColumnMomentDesignInput_0.BeamHeightMm > 0.0))
		{
			return list;
		}
		double beamHeightMm = beamColumnMomentDesignInput_0.BeamHeightMm;
		double beamFlangeThicknessMm = beamColumnMomentDesignInput_0.BeamFlangeThicknessMm;
		double num = beamFlangeThicknessMm / 2.0;
		List<double> list2 = xYLx6PEv4QK(beamColumnMomentDesignInput_0.TopLayers);
		List<double> list3 = xYLx6PEv4QK(beamColumnMomentDesignInput_0.BottomLayers);
		if (list2.Count != 0 || list3.Count != 0)
		{
			double num2 = beamHeightMm;
			for (int i = 0; i < list2.Count; i++)
			{
				double num3 = list2[i];
				bool isOuter = false;
				double num4;
				string name;
				if (num3 >= 0.0)
				{
					if (i == 0 || (i == 1 && list2[0] < 0.0))
					{
						num4 = beamHeightMm - num3;
						name = $"{list.Count + 1} (trong cánh)";
					}
					else
					{
						num4 = num2 - num3;
						name = $"{list.Count + 1}";
					}
					num2 = num4;
				}
				else
				{
					num4 = beamHeightMm + Math.Abs(num3);
					isOuter = true;
					name = $"{list.Count + 1} (ngoài cánh)";
				}
				double value = num4 - num;
				list.Add(new id0dhSbJ5YxaG2HMfrew
				{
					Name = name,
					YModel = Math.Round(num4, 1),
					Yi = Math.Round(value, 1),
					IsOuter = isOuter
				});
			}
			for (int j = 0; j < list3.Count; j++)
			{
				double num5 = list3[j];
				bool isOuter2 = false;
				double num6;
				string name2;
				if (num5 >= 0.0)
				{
					num6 = num5;
					name2 = $"{list.Count + 1} (trong cánh dưới)";
				}
				else
				{
					num6 = 0.0 - Math.Abs(num5);
					isOuter2 = true;
					name2 = $"{list.Count + 1} (ngoài cánh dưới)";
				}
				double value2 = num6 - num;
				list.Add(new id0dhSbJ5YxaG2HMfrew
				{
					Name = name2,
					YModel = Math.Round(num6, 1),
					Yi = Math.Round(value2, 1),
					IsOuter = isOuter2
				});
			}
			return list;
		}
		double distBMm = beamColumnMomentDesignInput_0.DistBMm;
		double distCMm = beamColumnMomentDesignInput_0.DistCMm;
		double distPMm = beamColumnMomentDesignInput_0.DistPMm;
		if (beamColumnMomentDesignInput_0.EndPlatePattern != MomentEndPlatePattern.Flush)
		{
			double value3 = beamHeightMm - beamFlangeThicknessMm / 2.0 + distBMm;
			list.Add(new id0dhSbJ5YxaG2HMfrew
			{
				Name = "1 (ngoai)",
				YModel = Math.Round(beamHeightMm + distBMm, 1),
				Yi = Math.Round(value3, 1),
				IsOuter = true
			});
			double num7 = beamHeightMm - 1.5 * beamFlangeThicknessMm - distCMm;
			if (!(num7 <= 0.0))
			{
				list.Add(new id0dhSbJ5YxaG2HMfrew
				{
					Name = "2 (trong)",
					YModel = Math.Round(beamHeightMm - beamFlangeThicknessMm - distCMm, 1),
					Yi = Math.Round(num7, 1),
					IsOuter = false
				});
			}
			int num8 = beamColumnMomentDesignInput_0.BoltRowCount - 2;
			double num9 = num7;
			for (int k = 0; k < num8; k++)
			{
				num9 -= distPMm;
				if (!(num9 <= 0.0))
				{
					list.Add(new id0dhSbJ5YxaG2HMfrew
					{
						Name = $"{list.Count + 1}",
						YModel = Math.Round(num9 + num, 1),
						Yi = Math.Round(num9, 1),
						IsOuter = false
					});
				}
			}
		}
		else
		{
			double num10 = beamHeightMm - 1.5 * beamFlangeThicknessMm - distCMm;
			for (int l = 0; l < beamColumnMomentDesignInput_0.BoltRowCount; l++)
			{
				if (!(num10 > 0.0))
				{
					break;
				}
				double value4 = num10 + num;
				list.Add(new id0dhSbJ5YxaG2HMfrew
				{
					Name = ((l != 0) ? $"{l + 1}" : "1 (trong)"),
					YModel = Math.Round(value4, 1),
					Yi = Math.Round(num10, 1),
					IsOuter = false
				});
				num10 -= distPMm;
			}
		}
		return list;
	}

	public static List<double> bmVx6JLFv8A(BeamColumnMomentDesignInput beamColumnMomentDesignInput_0, double double_0)
	{
		return (from r in gWfx6RY3XDR(beamColumnMomentDesignInput_0)
			where r.Yi > 0.0
			select r.Yi).ToList();
	}

	public static BeamColumnMomentComboResult NATx6Dqda7M(BeamColumnMomentDesignInput beamColumnMomentDesignInput_0, MomentForceCombo momentForceCombo_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6)
	{
		BeamColumnMomentComboResult beamColumnMomentComboResult = new BeamColumnMomentComboResult();
		if (beamColumnMomentDesignInput_0 == null || momentForceCombo_0 == null)
		{
			return beamColumnMomentComboResult;
		}
		beamColumnMomentComboResult.ColumnName = beamColumnMomentDesignInput_0.ColumnName;
		beamColumnMomentComboResult.Story = beamColumnMomentDesignInput_0.Story;
		beamColumnMomentComboResult.Location = beamColumnMomentDesignInput_0.Location;
		beamColumnMomentComboResult.SectionText = $"I {beamColumnMomentDesignInput_0.BeamHeightMm:0}x{beamColumnMomentDesignInput_0.BeamFlangeWidthMm:0}x{beamColumnMomentDesignInput_0.BeamWebThicknessMm:0}x{beamColumnMomentDesignInput_0.BeamFlangeThicknessMm:0}";
		beamColumnMomentComboResult.PlateText = $"{beamColumnMomentDesignInput_0.PlateHeightMm:0}x{beamColumnMomentDesignInput_0.PlateWidthMm:0}x{beamColumnMomentDesignInput_0.PlateThicknessMm:0}";
		beamColumnMomentComboResult.ComboName = momentForceCombo_0.Name;
		beamColumnMomentComboResult.MomentKnm = momentForceCombo_0.MomentKnm;
		beamColumnMomentComboResult.AxialKn = momentForceCombo_0.AxialKn;
		beamColumnMomentComboResult.ShearKn = momentForceCombo_0.ShearKn;
		double num = Math.Abs(momentForceCombo_0.MomentKnm);
		double axialKn = momentForceCombo_0.AxialKn;
		double num2 = Math.Abs(momentForceCombo_0.ShearKn);
		List<id0dhSbJ5YxaG2HMfrew> list = gWfx6RY3XDR(beamColumnMomentDesignInput_0);
		int num3 = list.Count * 2;
		if (num3 <= 0)
		{
			num3 = beamColumnMomentDesignInput_0.BoltRowCount * 2;
		}
		if (num3 <= 0)
		{
			num3 = 8;
		}
		beamColumnMomentComboResult.BoltNvKn = ((num3 <= 0) ? 0.0 : (num2 / (double)num3));
		beamColumnMomentComboResult.BoltShearRatio = ((double_0 <= 0.0) ? 0.0 : (beamColumnMomentComboResult.BoltNvKn / double_0));
		beamColumnMomentComboResult.BoltBearingRatio = ((double_1 <= 0.0) ? 0.0 : (beamColumnMomentComboResult.BoltNvKn / double_1));
		List<double> list2 = (from r in list
			where r.Yi > 0.0
			select r.Yi).ToList();
		double num4 = ((list2.Count > 0) ? list2.Max() : (beamColumnMomentDesignInput_0.BeamHeightMm + beamColumnMomentDesignInput_0.DistBMm));
		double num5 = list2.Sum((double h) => h * h);
		if (!(num5 > 0.0))
		{
			num5 = 670000.0;
		}
		double num6 = 0.0;
		if (!(num5 <= 0.0))
		{
			num6 = num * 1000000.0 * num4 / (2.0 * num5) / 1000.0;
		}
		double num7 = ((num3 <= 0) ? 0.0 : (Math.Max(0.0, axialKn) / (double)num3));
		beamColumnMomentComboResult.BoltNtMaxKn = Math.Max(0.0, num6 + num7);
		beamColumnMomentComboResult.BoltNtbKn = double_2;
		beamColumnMomentComboResult.BoltTensionRatio = ((double_2 <= 0.0) ? 0.0 : (beamColumnMomentComboResult.BoltNtMaxKn / double_2));
		double num8 = ((double_0 <= 0.0) ? 0.0 : (beamColumnMomentComboResult.BoltNvKn / double_0));
		double num9 = ((double_2 <= 0.0) ? 0.0 : (beamColumnMomentComboResult.BoltNtMaxKn / double_2));
		beamColumnMomentComboResult.BoltCombinedRatio = Math.Sqrt(num8 * num8 + num9 * num9);
		double num10 = beamColumnMomentDesignInput_0.BeamHeightMm / 1000.0;
		if (!(num10 > 0.0))
		{
			num10 = 0.5;
		}
		beamColumnMomentComboResult.FlangeTensionPKn = Math.Max(0.0, num / num10 + Math.Max(0.0, axialKn));
		double num11 = beamColumnMomentDesignInput_0.BoltGaugeGMm / 1000.0;
		beamColumnMomentComboResult.EndPlateMomentKnm = beamColumnMomentComboResult.FlangeTensionPKn * num11 / 8.0;
		beamColumnMomentComboResult.EndPlateShearKn = beamColumnMomentComboResult.FlangeTensionPKn / 2.0;
		double plateHeightMm = beamColumnMomentDesignInput_0.PlateHeightMm;
		double plateThicknessMm = beamColumnMomentDesignInput_0.PlateThicknessMm;
		if (!(plateHeightMm <= 0.0) && plateThicknessMm > 0.0)
		{
			beamColumnMomentComboResult.EndPlateSigmaMpa = 6.0 * beamColumnMomentComboResult.EndPlateMomentKnm * 1000000.0 / (plateHeightMm * plateThicknessMm * plateThicknessMm);
			beamColumnMomentComboResult.EndPlateTauMpa = beamColumnMomentComboResult.EndPlateShearKn * 1000.0 / (plateHeightMm * plateThicknessMm);
		}
		beamColumnMomentComboResult.EndPlateSigmaTdMpa = Math.Sqrt(beamColumnMomentComboResult.EndPlateSigmaMpa * beamColumnMomentComboResult.EndPlateSigmaMpa + 3.0 * beamColumnMomentComboResult.EndPlateTauMpa * beamColumnMomentComboResult.EndPlateTauMpa);
		double num12 = ((beamColumnMomentDesignInput_0.GammaC <= 0.0) ? 0.9 : beamColumnMomentDesignInput_0.GammaC);
		double num13 = beamColumnMomentDesignInput_0.SteelFyMpa / beamColumnMomentDesignInput_0.GammaM;
		double num14 = 1.15 * num12 * num13;
		beamColumnMomentComboResult.EndPlateRatio = ((num14 <= 0.0) ? 0.0 : (beamColumnMomentComboResult.EndPlateSigmaTdMpa / num14));
		if (!(plateHeightMm <= 0.0) && num12 > 0.0 && num13 > 0.0)
		{
			beamColumnMomentComboResult.EndPlateReqThkMm = Math.Sqrt(6.0 * beamColumnMomentComboResult.EndPlateMomentKnm * 1000000.0 / (plateHeightMm * num12 * num13));
		}
		double num15 = 0.0;
		double num16 = 0.0;
		if (!(double_6 <= 0.0) && double_4 > 0.0)
		{
			num15 = num * 1000000.0 / double_6 + axialKn * 1000.0 / double_4;
			num16 = num2 * 1000.0 / double_4;
		}
		beamColumnMomentComboResult.WeldSigmaMpa = num15;
		beamColumnMomentComboResult.WeldTauMpa = num16;
		beamColumnMomentComboResult.WeldSigmaTdMpa = Math.Sqrt(num15 * num15 + num16 * num16);
		double num17 = Math.Min(beamColumnMomentDesignInput_0.WeldBetaF * beamColumnMomentDesignInput_0.WeldFwfMpa, beamColumnMomentDesignInput_0.WeldBetaS * beamColumnMomentDesignInput_0.WeldFwsMpa);
		if (!(num17 > 0.0))
		{
			num17 = 140.0;
		}
		double num18 = num17 * num12;
		beamColumnMomentComboResult.WeldRatio = ((num18 <= 0.0) ? 0.0 : (beamColumnMomentComboResult.WeldSigmaTdMpa / num18));
		double colFlangeThicknessMm = beamColumnMomentDesignInput_0.ColFlangeThicknessMm;
		double colWebThicknessMm = beamColumnMomentDesignInput_0.ColWebThicknessMm;
		double colHeightMm = beamColumnMomentDesignInput_0.ColHeightMm;
		double num19 = beamColumnMomentDesignInput_0.SteelFyMpa / beamColumnMomentDesignInput_0.GammaM;
		double num20 = num19 * colFlangeThicknessMm * colFlangeThicknessMm * num12 * 4.0 / 1000.0;
		beamColumnMomentComboResult.ColFlangeBendingRatio = ((num20 <= 0.0) ? 0.0 : (beamColumnMomentComboResult.FlangeTensionPKn / num20));
		double num21 = beamColumnMomentDesignInput_0.BeamFlangeThicknessMm + 5.0 * (colFlangeThicknessMm + beamColumnMomentDesignInput_0.ColRootRadiusMm);
		double num22 = colWebThicknessMm * num21 * num19 * num12 / 1000.0;
		beamColumnMomentComboResult.ColWebTensionRatio = ((num22 <= 0.0) ? 0.0 : (beamColumnMomentComboResult.FlangeTensionPKn / num22));
		double num23 = beamColumnMomentDesignInput_0.BeamFlangeWidthMm + 2.0 * (beamColumnMomentDesignInput_0.PlateThicknessMm + beamColumnMomentDesignInput_0.WeldFlangeLegHwfMm);
		double num24 = beamColumnMomentComboResult.FlangeTensionPKn * 1000.0 / (num23 * colWebThicknessMm);
		beamColumnMomentComboResult.ColWebCrushingRatio = ((num19 * num12 <= 0.0) ? 0.0 : (num24 / (num19 * num12)));
		double num25 = num2 / 2.0;
		double num26 = Math.Max(0.0, num / num10 - num25);
		double num27 = 0.58 * num19 * colHeightMm * colWebThicknessMm * num12 / 1000.0;
		beamColumnMomentComboResult.ColWebPanelZoneRatio = ((num27 <= 0.0) ? 0.0 : (num26 / num27));
		beamColumnMomentComboResult.MaxRatio = Math.Max(beamColumnMomentComboResult.BoltShearRatio, Math.Max(beamColumnMomentComboResult.BoltBearingRatio, Math.Max(beamColumnMomentComboResult.BoltTensionRatio, Math.Max(beamColumnMomentComboResult.BoltCombinedRatio, Math.Max(beamColumnMomentComboResult.EndPlateRatio, beamColumnMomentComboResult.WeldRatio)))));
		if (!beamColumnMomentDesignInput_0.HasColumnStiffeners)
		{
			beamColumnMomentComboResult.MaxRatio = Math.Max(beamColumnMomentComboResult.MaxRatio, Math.Max(beamColumnMomentComboResult.ColFlangeBendingRatio, Math.Max(beamColumnMomentComboResult.ColWebTensionRatio, beamColumnMomentComboResult.ColWebCrushingRatio)));
		}
		beamColumnMomentComboResult.State = ((beamColumnMomentComboResult.MaxRatio > 1.0001) ? MomentCheckState.Fail : MomentCheckState.Pass);
		return beamColumnMomentComboResult;
	}

	public static BeamColumnMomentDesignResult Calculate(BeamColumnMomentDesignInput input)
	{
		BeamColumnMomentDesignResult beamColumnMomentDesignResult2 = new BeamColumnMomentDesignResult();
		double double_;
		double double_2;
		double double_3;
		double double_4;
		string text;
		BeamColumnMomentComboResult beamColumnMomentComboResult2;
		double num16;
		double num17;
		double num20;
		double num21;
		double num23;
		double num24;
		bool flag;
		double num26;
		double num32;
		if (input != null)
		{
			VPmx63hJ40g(input, out double_, out double_2, out double_3, out double_4);
			beamColumnMomentDesignResult2.SingleBoltNvbKn = double_;
			beamColumnMomentDesignResult2.SingleBoltNcbKn = double_2;
			beamColumnMomentDesignResult2.SingleBoltNtbKn = double_3;
			beamColumnMomentDesignResult2.SingleBoltCapacityCutKn = double_4;
			KODx6ZItkHW(input, out var double_5, out var double_6, out var double_7);
			beamColumnMomentDesignResult2.WeldAreaAwMm2 = double_5;
			beamColumnMomentDesignResult2.WeldInertiaJwMm4 = double_6;
			beamColumnMomentDesignResult2.WeldModulusWwMm3 = double_7;
			double num = Math.Min(input.WeldBetaF * input.WeldFwfMpa, input.WeldBetaS * input.WeldFwsMpa);
			if (!(num > 0.0))
			{
				num = 140.0;
			}
			beamColumnMomentDesignResult2.WeldLimitStressMpa = num * input.GammaC;
			List<id0dhSbJ5YxaG2HMfrew> list = gWfx6RY3XDR(input);
			input.BoltRowCount = list.Count;
			if (list.Count > 0)
			{
				double num2 = ((!(input.DistFMm <= 0.0)) ? input.DistFMm : 40.0);
				double num3 = input.BeamHeightMm;
				double num4 = 0.0;
				foreach (id0dhSbJ5YxaG2HMfrew item in list)
				{
					if (!(item.YModel <= num3))
					{
						num3 = item.YModel;
					}
					if (item.YModel < num4)
					{
						num4 = item.YModel;
					}
				}
				double num7;
				if (input.EndPlatePattern != MomentEndPlatePattern.Flush)
				{
					if (input.EndPlatePattern != MomentEndPlatePattern.ExtendedBothSides)
					{
						double num5 = Math.Max(input.BeamHeightMm, num3) + num2;
						if (input.StiffenerPattern != MomentStiffenerPattern.None && input.StiffenerHeightMm > 0.0)
						{
							num5 = Math.Max(num5, input.BeamHeightMm + input.StiffenerHeightMm);
						}
						double num6 = ((num4 >= 0.0) ? 0.0 : (num4 - num2));
						num7 = num5 - num6;
					}
					else
					{
						num7 = Math.Max(input.BeamHeightMm, num3) - Math.Min(0.0, num4) + 2.0 * num2;
					}
				}
				else
				{
					num7 = input.BeamHeightMm;
				}
				if (num7 > 0.0)
				{
					input.PlateHeightMm = Math.Round(num7, 0);
				}
			}
			List<MomentForceCombo> list2 = input.Combos?.Where((MomentForceCombo c) => c.IsSelected).ToList();
			if (list2 == null || list2.Count == 0)
			{
				list2 = new List<MomentForceCombo>
				{
					new MomentForceCombo
					{
						Name = "1_ULS_Default",
						MomentKnm = 0.0,
						AxialKn = 0.0,
						ShearKn = 0.0
					}
				};
			}
			beamColumnMomentDesignResult2.ComboResults.Clear();
			double num8 = 0.0;
			text = "-";
			foreach (MomentForceCombo item2 in list2)
			{
				BeamColumnMomentComboResult beamColumnMomentComboResult = NATx6Dqda7M(input, item2, double_, double_2, double_3, double_4, double_5, double_6, double_7);
				beamColumnMomentDesignResult2.ComboResults.Add(beamColumnMomentComboResult);
				if (beamColumnMomentComboResult.MaxRatio > num8)
				{
					num8 = beamColumnMomentComboResult.MaxRatio;
					text = item2.Name;
				}
			}
			beamColumnMomentDesignResult2.MaxRatio = num8;
			beamColumnMomentDesignResult2.GovCombo = text;
			beamColumnMomentDesignResult2.OverallState = ((num8 > 1.0001) ? MomentCheckState.Fail : MomentCheckState.Pass);
			beamColumnMomentDesignResult2.CheckItems = QZnx6bn6Ix3(input, beamColumnMomentDesignResult2, double_, double_2, double_3, double_4, double_5, double_6, double_7);
			beamColumnMomentComboResult2 = beamColumnMomentDesignResult2.ComboResults.OrderByDescending((BeamColumnMomentComboResult c) => c.MaxRatio).FirstOrDefault() ?? new BeamColumnMomentComboResult();
			List<id0dhSbJ5YxaG2HMfrew> list3 = gWfx6RY3XDR(input);
			double num9 = list3.Where((id0dhSbJ5YxaG2HMfrew r) => r.Yi > 0.0).ToList().Sum((id0dhSbJ5YxaG2HMfrew h) => h.Yi * h.Yi);
			double num10 = Math.Abs(beamColumnMomentComboResult2.MomentKnm);
			double axialKn = beamColumnMomentComboResult2.AxialKn;
			int num11 = list3.Count * 2;
			if (num11 <= 0)
			{
				num11 = input.BoltRowCount * 2;
			}
			input.SyncParamsFromLayers();
			beamColumnMomentDesignResult2.BoltRows.Clear();
			for (int num12 = 0; num12 < list3.Count; num12++)
			{
				id0dhSbJ5YxaG2HMfrew id0dhSbJ5YxaG2HMfrew2 = list3[num12];
				double num13 = Math.Max(0.0, id0dhSbJ5YxaG2HMfrew2.Yi);
				double value = num13 * num13;
				double num14 = ((!(num9 <= 0.0) && !(id0dhSbJ5YxaG2HMfrew2.Yi <= 0.0)) ? (num10 * 1000000.0 * id0dhSbJ5YxaG2HMfrew2.Yi / (2.0 * num9) / 1000.0) : 0.0);
				double num15 = ((num11 <= 0) ? 0.0 : (Math.Max(0.0, axialKn) / (double)num11));
				double value2 = Math.Max(0.0, num14 + num15);
				beamColumnMomentDesignResult2.BoltRows.Add(new BeamColumnMomentBoltRowResult
				{
					RowName = id0dhSbJ5YxaG2HMfrew2.Name,
					DimY = Math.Round(id0dhSbJ5YxaG2HMfrew2.Yi, 1),
					DimYSquared = Math.Round(value, 1),
					ForceNMKn = Math.Round(num14, 2),
					TotalForceKn = Math.Round(value2, 2),
					CapacityKn = Math.Round(double_3, 2),
					YModel = id0dhSbJ5YxaG2HMfrew2.YModel,
					IsOuterFlange = id0dhSbJ5YxaG2HMfrew2.IsOuter
				});
			}
			beamColumnMomentDesignResult2.PlateZones.Clear();
			num16 = ((input.PlateWidthMm <= 0.0) ? 200.0 : input.PlateWidthMm);
			num17 = ((input.PlateThicknessMm <= 0.0) ? 20.0 : input.PlateThicknessMm);
			double num18 = input.SteelFyMpa / ((input.GammaM <= 0.0) ? 1.05 : input.GammaM);
			double num19 = ((input.GammaC <= 0.0) ? 0.9 : input.GammaC);
			num20 = num19 * num18;
			num21 = 1.15 * num19 * num18;
			double num22 = ((input.DistBMm <= 0.0) ? 70.0 : input.DistBMm);
			num23 = ((!(input.DistCMm <= 0.0)) ? input.DistCMm : 80.0);
			num24 = ((input.DistPMm <= 0.0) ? 110.0 : input.DistPMm);
			flag = input.EndPlatePattern == MomentEndPlatePattern.Flush;
			bool flag2 = input.StiffenerPattern != MomentStiffenerPattern.None && input.StiffenerThicknessMm > 0.0 && input.StiffenerHeightMm > 0.0;
			double num25 = ((num11 <= 0) ? 0.0 : (Math.Abs(beamColumnMomentComboResult2.ShearKn) / (double)num11));
			num26 = ((!(num16 <= 0.0) && !(num17 <= 0.0)) ? (2.0 * num25 * 1000.0 / (num16 * num17)) : 0.0);
			if (flag)
			{
				beamColumnMomentDesignResult2.PlateZones.Add(new BeamColumnMomentPlateZoneResult
				{
					ZoneId = "Ô 1",
					ZoneName = "Nhô ngoài cánh kéo (Không có — Flush)",
					MomentKnm = 0.0,
					SigmaMpa = 0.0,
					TauMpa = 0.0,
					SigmaTdMpa = 0.0,
					LimitStressMpa = num20,
					ThicknessReqMm = 0.0,
					ThicknessProvidedMm = num17,
					Ratio = 0.0,
					State = MomentCheckState.Pass
				});
				if (!flag)
				{
					goto IL_05a1;
				}
			}
			else
			{
				double num27 = ((beamColumnMomentDesignResult2.BoltRows.Count <= 0) ? 0.0 : beamColumnMomentDesignResult2.BoltRows[0].TotalForceKn);
				double num28 = (flag2 ? (2.0 * num27 * num22 / 4.0 / 1000.0) : (2.0 * num27 * num22 / 2.0 / 1000.0));
				double num29 = ((!(num16 <= 0.0) && !(num17 <= 0.0)) ? (6.0 * num28 * 1000000.0 / (num16 * num17 * num17)) : 0.0);
				double num30 = Math.Sqrt(num29 * num29 + 3.0 * num26 * num26);
				double thicknessReqMm = ((num20 <= 0.0) ? 0.0 : Math.Sqrt(6.0 * num28 * 1000000.0 / (num16 * num20)));
				double num31 = Math.Max(num29 / num20, num30 / num21);
				string zoneName = ((!flag2) ? $"Nhô ngoài cánh kéo (b = {num22:0}mm)" : $"Nhô ngoài cánh kéo (Có sườn ts={input.StiffenerThicknessMm:0})");
				beamColumnMomentDesignResult2.PlateZones.Add(new BeamColumnMomentPlateZoneResult
				{
					ZoneId = "Ô 1",
					ZoneName = zoneName,
					MomentKnm = num28,
					SigmaMpa = num29,
					TauMpa = num26,
					SigmaTdMpa = num30,
					LimitStressMpa = num20,
					ThicknessReqMm = thicknessReqMm,
					ThicknessProvidedMm = num17,
					Ratio = num31,
					State = ((num31 > 1.0001) ? MomentCheckState.Fail : MomentCheckState.Pass)
				});
				if (!flag)
				{
					goto IL_05a1;
				}
			}
			num32 = ((beamColumnMomentDesignResult2.BoltRows.Count <= 0) ? 0.0 : beamColumnMomentDesignResult2.BoltRows[0].TotalForceKn);
			goto IL_05c3;
		}
		return beamColumnMomentDesignResult2;
		IL_05c3:
		double num33 = num32;
		double num34 = 2.0 * num33 * num23 / 4.0 / 1000.0;
		double num35 = ((!(num16 <= 0.0) && !(num17 <= 0.0)) ? (6.0 * num34 * 1000000.0 / (num16 * num17 * num17)) : 0.0);
		double num36 = Math.Sqrt(num35 * num35 + 3.0 * num26 * num26);
		double thicknessReqMm2 = ((num20 <= 0.0) ? 0.0 : Math.Sqrt(6.0 * num34 * 1000000.0 / (num16 * num20)));
		double num37 = Math.Max(num35 / num20, num36 / num21);
		beamColumnMomentDesignResult2.PlateZones.Add(new BeamColumnMomentPlateZoneResult
		{
			ZoneId = "Ô 2",
			ZoneName = $"Trong cánh kéo (c = {num23:0}mm)",
			MomentKnm = num34,
			SigmaMpa = num35,
			TauMpa = num26,
			SigmaTdMpa = num36,
			LimitStressMpa = num20,
			ThicknessReqMm = thicknessReqMm2,
			ThicknessProvidedMm = num17,
			Ratio = num37,
			State = ((num37 > 1.0001) ? MomentCheckState.Fail : MomentCheckState.Pass)
		});
		List<BeamColumnMomentBoltRowResult> list4 = (flag ? beamColumnMomentDesignResult2.BoltRows.Skip(1).ToList() : beamColumnMomentDesignResult2.BoltRows.Skip(2).ToList());
		if (list4.Count <= 0)
		{
			beamColumnMomentDesignResult2.PlateZones.Add(new BeamColumnMomentPlateZoneResult
			{
				ZoneId = "Ô 3",
				ZoneName = "Vùng bụng dầm (Không có bu lông bụng)",
				MomentKnm = 0.0,
				SigmaMpa = 0.0,
				TauMpa = 0.0,
				SigmaTdMpa = 0.0,
				LimitStressMpa = num20,
				ThicknessReqMm = 0.0,
				ThicknessProvidedMm = num17,
				Ratio = 0.0,
				State = MomentCheckState.Pass
			});
		}
		else
		{
			double num38 = list4.Max((BeamColumnMomentBoltRowResult r) => r.TotalForceKn);
			double num39 = 2.0 * num38 * (num24 / 2.0) / 4.0 / 1000.0;
			double num40 = ((num16 > 0.0 && !(num17 <= 0.0)) ? (6.0 * num39 * 1000000.0 / (num16 * num17 * num17)) : 0.0);
			double num41 = Math.Sqrt(num40 * num40 + 3.0 * num26 * num26);
			double thicknessReqMm3 = ((num20 <= 0.0) ? 0.0 : Math.Sqrt(6.0 * num39 * 1000000.0 / (num16 * num20)));
			double num42 = Math.Max(num40 / num20, num41 / num21);
			beamColumnMomentDesignResult2.PlateZones.Add(new BeamColumnMomentPlateZoneResult
			{
				ZoneId = "Ô 3",
				ZoneName = $"Vùng bụng dầm ({list4.Count} hàng, p = {num24:0}mm, Nt,max = {num38:F1}kN)",
				MomentKnm = num39,
				SigmaMpa = num40,
				TauMpa = num26,
				SigmaTdMpa = num41,
				LimitStressMpa = num20,
				ThicknessReqMm = thicknessReqMm3,
				ThicknessProvidedMm = num17,
				Ratio = num42,
				State = ((num42 > 1.0001) ? MomentCheckState.Fail : MomentCheckState.Pass)
			});
		}
		double endPlateRatio = beamColumnMomentComboResult2.EndPlateRatio;
		beamColumnMomentDesignResult2.PlateZones.Add(new BeamColumnMomentPlateZoneResult
		{
			ZoneId = "Ô Tổng",
			ZoneName = "Tổng thể mặt bích (TCVN)",
			MomentKnm = beamColumnMomentComboResult2.EndPlateMomentKnm,
			SigmaMpa = beamColumnMomentComboResult2.EndPlateSigmaMpa,
			TauMpa = beamColumnMomentComboResult2.EndPlateTauMpa,
			SigmaTdMpa = beamColumnMomentComboResult2.EndPlateSigmaTdMpa,
			LimitStressMpa = num20,
			ThicknessReqMm = beamColumnMomentComboResult2.EndPlateReqThkMm,
			ThicknessProvidedMm = num17,
			Ratio = endPlateRatio,
			State = ((endPlateRatio > 1.0001) ? MomentCheckState.Fail : MomentCheckState.Pass),
			IsGoverning = true
		});
		beamColumnMomentDesignResult2.MaxPlateThicknessReqMm = ((beamColumnMomentDesignResult2.ComboResults.Count <= 0) ? 0.0 : beamColumnMomentDesignResult2.ComboResults.Max((BeamColumnMomentComboResult c) => c.EndPlateReqThkMm));
		beamColumnMomentDesignResult2.MaxBoltTensionKn = ((beamColumnMomentDesignResult2.ComboResults.Count <= 0) ? 0.0 : beamColumnMomentDesignResult2.ComboResults.Max((BeamColumnMomentComboResult c) => c.BoltNtMaxKn));
		beamColumnMomentDesignResult2.GoverningComboName = text;
		beamColumnMomentDesignResult2.OverallText = $"TỔNG HỢP KIỂM TOÁN ULS NÚT {input.ConnectionId}: {((beamColumnMomentDesignResult2.OverallState == MomentCheckState.Pass) ? "ĐẠT" : "KHÔNG ĐẠT")} (Tỷ số lớn nhất: {beamColumnMomentDesignResult2.MaxRatio * 100.0:F1}%)";
		beamColumnMomentDesignResult2.Warnings.Clear();
		if (beamColumnMomentDesignResult2.MaxRatio > 1.0)
		{
			beamColumnMomentDesignResult2.Warnings.Add($"Ty so kiem toan vuot qua 100% (Max FS = {beamColumnMomentDesignResult2.MaxRatio * 100.0:F1}%) tai to hop {beamColumnMomentDesignResult2.GovCombo}.");
		}
		if (!(input.PlateThicknessMm >= beamColumnMomentDesignResult2.MaxPlateThicknessReqMm))
		{
			beamColumnMomentDesignResult2.Warnings.Add($"Chieu day ban mat bich thuc te tmb = {input.PlateThicknessMm:F1} mm nho hon yeu cau tmb,req = {beamColumnMomentDesignResult2.MaxPlateThicknessReqMm:F1} mm.");
		}
		if (!input.HasColumnStiffeners && beamColumnMomentDesignResult2.ComboResults.Any((BeamColumnMomentComboResult c) => !(c.ColFlangeBendingRatio <= 1.0) || c.ColWebTensionRatio > 1.0))
		{
			beamColumnMomentDesignResult2.Warnings.Add("Vung cot vuot ung suat cuc bo. Khuyen nghi bo tri Suon ngang tang cung cot (Continuity Plates).");
		}
		beamColumnMomentDesignResult2.FullExplanationText = J0xx6v8kg8h(input, beamColumnMomentDesignResult2, beamColumnMomentComboResult2, double_, double_2, double_3, double_4);
		return beamColumnMomentDesignResult2;
		IL_05a1:
		num32 = ((beamColumnMomentDesignResult2.BoltRows.Count <= 1) ? 0.0 : beamColumnMomentDesignResult2.BoltRows[1].TotalForceKn);
		goto IL_05c3;
	}

	private static List<BeamColumnMomentCheckItem> QZnx6bn6Ix3(BeamColumnMomentDesignInput beamColumnMomentDesignInput_0, BeamColumnMomentDesignResult beamColumnMomentDesignResult_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6)
	{
		List<BeamColumnMomentCheckItem> list = new List<BeamColumnMomentCheckItem>();
		int num = 1;
		BeamColumnMomentComboResult beamColumnMomentComboResult = beamColumnMomentDesignResult_0.ComboResults.OrderByDescending((BeamColumnMomentComboResult c) => c.MaxRatio).FirstOrDefault() ?? new BeamColumnMomentComboResult();
		List<id0dhSbJ5YxaG2HMfrew> list2 = gWfx6RY3XDR(beamColumnMomentDesignInput_0);
		int num2 = list2.Count * 2;
		if (num2 <= 0)
		{
			num2 = beamColumnMomentDesignInput_0.BoltRowCount * 2;
		}
		if (num2 <= 0)
		{
			num2 = 8;
		}
		List<id0dhSbJ5YxaG2HMfrew> list3 = list2.Where((id0dhSbJ5YxaG2HMfrew r) => r.Yi > 0.0).ToList();
		double value = ((list3.Count <= 0) ? (beamColumnMomentDesignInput_0.BeamHeightMm + beamColumnMomentDesignInput_0.DistBMm) : list3.Max((id0dhSbJ5YxaG2HMfrew r) => r.Yi));
		double num3 = list3.Sum((id0dhSbJ5YxaG2HMfrew h) => h.Yi * h.Yi);
		if (!(num3 > 0.0))
		{
			num3 = 670000.0;
		}
		double gammaC = beamColumnMomentDesignInput_0.GammaC;
		double num4 = beamColumnMomentDesignInput_0.SteelFyMpa / beamColumnMomentDesignInput_0.GammaM;
		double num5 = 0.58 * beamColumnMomentDesignInput_0.SteelFyMpa / beamColumnMomentDesignInput_0.GammaM;
		BeamColumnMomentComboResult beamColumnMomentComboResult2 = beamColumnMomentDesignResult_0.ComboResults.OrderByDescending((BeamColumnMomentComboResult c) => c.BoltShearRatio).FirstOrDefault() ?? beamColumnMomentComboResult;
		list.Add(new BeamColumnMomentCheckItem
		{
			Stt = num++,
			Title = "Kiểm tra bu lông chịu cắt",
			StandardClause = "TCVN 5575:2024 Điều 14.2.9 (CT 186)",
			Formula = "Nv = V / n <= Nvb = fvb * Ab * nv * gamma_b * gamma_c",
			Substitution = $"{beamColumnMomentComboResult2.ShearKn:F1} / {num2} = {beamColumnMomentComboResult2.BoltNvKn:F1} <= {beamColumnMomentDesignInput_0.BoltFvbMpa:F0} * {beamColumnMomentDesignInput_0.BoltGrossAreaMm2:F0} * 1 * {beamColumnMomentDesignInput_0.GammaB:F2} * {gammaC:F2} = {double_0:F1} kN",
			ResultComparison = $"{beamColumnMomentComboResult2.BoltNvKn:F1} <= {double_0:F1} kN",
			Demand = $"{beamColumnMomentComboResult2.BoltNvKn:F1} kN",
			Capacity = $"{double_0:F1} kN",
			Ratio = beamColumnMomentComboResult2.BoltShearRatio,
			State = ((beamColumnMomentComboResult2.BoltShearRatio > 1.0001) ? MomentCheckState.Fail : MomentCheckState.Pass),
			GovCombo = beamColumnMomentComboResult2.ComboName
		});
		BeamColumnMomentComboResult beamColumnMomentComboResult3 = beamColumnMomentDesignResult_0.ComboResults.OrderByDescending((BeamColumnMomentComboResult c) => c.BoltBearingRatio).FirstOrDefault() ?? beamColumnMomentComboResult;
		double value2 = Math.Min(beamColumnMomentDesignInput_0.PlateThicknessMm, beamColumnMomentDesignInput_0.ColFlangeThicknessMm);
		list.Add(new BeamColumnMomentCheckItem
		{
			Stt = num++,
			Title = "Kiểm tra bu lông chịu ép mặt",
			StandardClause = "TCVN 5575:2024 Điều 14.2.9 (CT 187)",
			Formula = "Nv = V / n <= Ncb = fcb * db * Sigma_t * gamma_b * gamma_c",
			Substitution = $"{beamColumnMomentComboResult3.ShearKn:F1} / {num2} = {beamColumnMomentComboResult3.BoltNvKn:F1} <= {beamColumnMomentDesignInput_0.BoltFcbMpa:F0} * {beamColumnMomentDesignInput_0.BoltDiameterMm:F0} * {value2:F0} * {beamColumnMomentDesignInput_0.GammaB:F2} * {gammaC:F2} = {double_1:F1} kN",
			ResultComparison = $"{beamColumnMomentComboResult3.BoltNvKn:F1} <= {double_1:F1} kN",
			Demand = $"{beamColumnMomentComboResult3.BoltNvKn:F1} kN",
			Capacity = $"{double_1:F1} kN",
			Ratio = beamColumnMomentComboResult3.BoltBearingRatio,
			State = ((beamColumnMomentComboResult3.BoltBearingRatio > 1.0001) ? MomentCheckState.Fail : MomentCheckState.Pass),
			GovCombo = beamColumnMomentComboResult3.ComboName
		});
		BeamColumnMomentComboResult beamColumnMomentComboResult4 = beamColumnMomentDesignResult_0.ComboResults.OrderByDescending((BeamColumnMomentComboResult c) => c.BoltTensionRatio).FirstOrDefault() ?? beamColumnMomentComboResult;
		double num6 = Math.Max(0.0, beamColumnMomentComboResult4.AxialKn);
		string value3;
		if (num6 <= 0.0)
		{
			value3 = ((beamColumnMomentComboResult4.AxialKn >= 0.0) ? "" : $" + (0/{num2})");
		}
		else
		{
			value3 = $" + ({num6:F1}/{num2})";
		}
		list.Add(new BeamColumnMomentCheckItem
		{
			Stt = num++,
			Title = "Kiểm tra bu lông chịu kéo lớn nhất (M, N)",
			StandardClause = "TCVN 5575:2024 Điều 15.9.7 & CT 188",
			Formula = "Nt_max = (M * h_max)/(m * sum(h_i^2)) + N/n <= Ntb = ftb * Abn * gamma_c",
			Substitution = $"({Math.Abs(beamColumnMomentComboResult4.MomentKnm):F1}*10^6 * {value:F0})/(2*{num3:F0}){value3} = {beamColumnMomentComboResult4.BoltNtMaxKn:F1} <= {beamColumnMomentDesignInput_0.BoltFtbMpa:F0} * {beamColumnMomentDesignInput_0.BoltNetAreaMm2:F0} * {gammaC:F2} = {double_2:F1} kN",
			ResultComparison = $"{beamColumnMomentComboResult4.BoltNtMaxKn:F1} <= {double_2:F1} kN",
			Demand = $"{beamColumnMomentComboResult4.BoltNtMaxKn:F1} kN",
			Capacity = $"{double_2:F1} kN",
			Ratio = beamColumnMomentComboResult4.BoltTensionRatio,
			State = ((beamColumnMomentComboResult4.BoltTensionRatio > 1.0001) ? MomentCheckState.Fail : MomentCheckState.Pass),
			GovCombo = beamColumnMomentComboResult4.ComboName
		});
		BeamColumnMomentComboResult beamColumnMomentComboResult5 = beamColumnMomentDesignResult_0.ComboResults.OrderByDescending((BeamColumnMomentComboResult c) => c.BoltCombinedRatio).FirstOrDefault() ?? beamColumnMomentComboResult;
		list.Add(new BeamColumnMomentCheckItem
		{
			Stt = num++,
			Title = "Tương tác Cắt - Kéo đồng thời của bu lông",
			StandardClause = "TCVN 5575:2024 Điều 14.2.13 (CT 190)",
			Formula = "sqrt((Nv/Nvb)^2 + (Nt/Ntb)^2) <= 1.0",
			Substitution = $"sqrt(({beamColumnMomentComboResult5.BoltNvKn:F1}/{double_0:F1})^2 + ({beamColumnMomentComboResult5.BoltNtMaxKn:F1}/{double_2:F1})^2) = {beamColumnMomentComboResult5.BoltCombinedRatio:F3} <= 1.000",
			ResultComparison = $"{beamColumnMomentComboResult5.BoltCombinedRatio:F3} <= 1.000",
			Demand = $"{beamColumnMomentComboResult5.BoltCombinedRatio:F3}",
			Capacity = "1.000",
			Ratio = beamColumnMomentComboResult5.BoltCombinedRatio,
			State = ((beamColumnMomentComboResult5.BoltCombinedRatio > 1.0001) ? MomentCheckState.Fail : MomentCheckState.Pass),
			GovCombo = beamColumnMomentComboResult5.ComboName
		});
		BeamColumnMomentComboResult beamColumnMomentComboResult6 = beamColumnMomentDesignResult_0.ComboResults.OrderByDescending((BeamColumnMomentComboResult c) => c.EndPlateRatio).FirstOrDefault() ?? beamColumnMomentComboResult;
		double num7 = gammaC * num4;
		double num8 = ((num7 <= 0.0) ? 0.0 : (beamColumnMomentComboResult6.EndPlateSigmaMpa / num7));
		list.Add(new BeamColumnMomentCheckItem
		{
			Stt = num++,
			Title = "Kiểm tra ứng suất uốn mặt bích",
			StandardClause = "TCVN 5575:2024 Điều 15.9.8c",
			Formula = "sigma_mb = 6*Mmb / (Hmb * tmb^2) <= gamma_c * fyd",
			Substitution = $"6*{beamColumnMomentComboResult6.EndPlateMomentKnm:F2}*1e6 / ({beamColumnMomentDesignInput_0.PlateHeightMm:F0} * {beamColumnMomentDesignInput_0.PlateThicknessMm:F0}^2) = {beamColumnMomentComboResult6.EndPlateSigmaMpa:F1} <= {num7:F1} MPa",
			ResultComparison = $"{beamColumnMomentComboResult6.EndPlateSigmaMpa:F1} <= {num7:F1} MPa",
			Demand = $"{beamColumnMomentComboResult6.EndPlateSigmaMpa:F1} MPa",
			Capacity = $"{num7:F1} MPa",
			Ratio = num8,
			State = ((num8 > 1.0001) ? MomentCheckState.Fail : MomentCheckState.Pass),
			GovCombo = beamColumnMomentComboResult6.ComboName
		});
		double num9 = gammaC * num5;
		double num10 = ((num9 <= 0.0) ? 0.0 : (beamColumnMomentComboResult6.EndPlateTauMpa / num9));
		list.Add(new BeamColumnMomentCheckItem
		{
			Stt = num++,
			Title = "Kiểm tra ứng suất cắt mặt bích",
			StandardClause = "TCVN 5575:2024 Điều 15.9.8c",
			Formula = "tau_mb = Vmb / (Hmb * tmb) <= gamma_c * fv",
			Substitution = $"{beamColumnMomentComboResult6.EndPlateShearKn:F1}*1e3 / ({beamColumnMomentDesignInput_0.PlateHeightMm:F0} * {beamColumnMomentDesignInput_0.PlateThicknessMm:F0}) = {beamColumnMomentComboResult6.EndPlateTauMpa:F1} <= {num9:F1} MPa",
			ResultComparison = $"{beamColumnMomentComboResult6.EndPlateTauMpa:F1} <= {num9:F1} MPa",
			Demand = $"{beamColumnMomentComboResult6.EndPlateTauMpa:F1} MPa",
			Capacity = $"{num9:F1} MPa",
			Ratio = num10,
			State = ((num10 > 1.0001) ? MomentCheckState.Fail : MomentCheckState.Pass),
			GovCombo = beamColumnMomentComboResult6.ComboName
		});
		double value4 = 1.15 * gammaC * num4;
		list.Add(new BeamColumnMomentCheckItem
		{
			Stt = num++,
			Title = "Kiểm tra ứng suất tương đương mặt bích",
			StandardClause = "TCVN 5575:2024 Điều 15.9.8c",
			Formula = "sigma_td = sqrt(sigma_mb^2 + 3*tau_mb^2) <= 1.15*gamma_c*fyd",
			Substitution = $"sqrt({beamColumnMomentComboResult6.EndPlateSigmaMpa:F1}^2 + 3*{beamColumnMomentComboResult6.EndPlateTauMpa:F1}^2) = {beamColumnMomentComboResult6.EndPlateSigmaTdMpa:F1} <= {value4:F1} MPa",
			ResultComparison = $"{beamColumnMomentComboResult6.EndPlateSigmaTdMpa:F1} <= {value4:F1} MPa",
			Demand = $"{beamColumnMomentComboResult6.EndPlateSigmaTdMpa:F1} MPa",
			Capacity = $"{value4:F1} MPa",
			Ratio = beamColumnMomentComboResult6.EndPlateRatio,
			State = ((beamColumnMomentComboResult6.EndPlateRatio > 1.0001) ? MomentCheckState.Fail : MomentCheckState.Pass),
			GovCombo = beamColumnMomentComboResult6.ComboName
		});
		BeamColumnMomentComboResult beamColumnMomentComboResult7 = beamColumnMomentDesignResult_0.ComboResults.OrderByDescending((BeamColumnMomentComboResult c) => c.WeldRatio).FirstOrDefault() ?? beamColumnMomentComboResult;
		double weldLimitStressMpa = beamColumnMomentDesignResult_0.WeldLimitStressMpa;
		list.Add(new BeamColumnMomentCheckItem
		{
			Stt = num++,
			Title = "Kiểm tra đường hàn dầm với mặt bích",
			StandardClause = "TCVN 5575:2024 Điều 14.1",
			Formula = "sigma_td = sqrt((M/Ww + N/Aw)^2 + (V/Aw)^2) <= (beta*fw)_min * gamma_c",
			Substitution = $"sqrt(({beamColumnMomentComboResult7.WeldSigmaMpa:F1})^2 + ({beamColumnMomentComboResult7.WeldTauMpa:F1})^2) = {beamColumnMomentComboResult7.WeldSigmaTdMpa:F1} <= {weldLimitStressMpa:F1} MPa",
			ResultComparison = $"{beamColumnMomentComboResult7.WeldSigmaTdMpa:F1} <= {weldLimitStressMpa:F1} MPa",
			Demand = $"{beamColumnMomentComboResult7.WeldSigmaTdMpa:F1} MPa",
			Capacity = $"{weldLimitStressMpa:F1} MPa",
			Ratio = beamColumnMomentComboResult7.WeldRatio,
			State = ((beamColumnMomentComboResult7.WeldRatio > 1.0001) ? MomentCheckState.Fail : MomentCheckState.Pass),
			GovCombo = beamColumnMomentComboResult7.ComboName
		});
		BeamColumnMomentComboResult beamColumnMomentComboResult8 = beamColumnMomentDesignResult_0.ComboResults.OrderByDescending((BeamColumnMomentComboResult c) => c.ColFlangeBendingRatio).FirstOrDefault() ?? beamColumnMomentComboResult;
		list.Add(new BeamColumnMomentCheckItem
		{
			Stt = num++,
			Title = "Kiểm tra uốn cục bộ cánh cột (Flange Bending)",
			StandardClause = "TCVN 5575:2024 Điều 15.9.9",
			Formula = "Pf <= Rfc (Canh cot chong uon)",
			Substitution = ((!beamColumnMomentDesignInput_0.HasColumnStiffeners) ? $"Pf = {beamColumnMomentComboResult8.FlangeTensionPKn:F1} kN so với sức kháng cánh cột" : "Đã có sườn ngang tăng cứng cánh cột"),
			ResultComparison = ((!beamColumnMomentDesignInput_0.HasColumnStiffeners) ? $"{beamColumnMomentComboResult8.ColFlangeBendingRatio * 100.0:F1}%" : "Có sườn ngang"),
			Demand = ((!beamColumnMomentDesignInput_0.HasColumnStiffeners) ? $"{beamColumnMomentComboResult8.ColFlangeBendingRatio * 100.0:F1}%" : "Có sườn"),
			Capacity = "100.0%",
			Ratio = ((!beamColumnMomentDesignInput_0.HasColumnStiffeners) ? beamColumnMomentComboResult8.ColFlangeBendingRatio : 0.0),
			State = (beamColumnMomentDesignInput_0.HasColumnStiffeners ? MomentCheckState.NotRequired : ((beamColumnMomentComboResult8.ColFlangeBendingRatio > 1.0001) ? MomentCheckState.Fail : MomentCheckState.Pass)),
			GovCombo = beamColumnMomentComboResult8.ComboName
		});
		BeamColumnMomentComboResult beamColumnMomentComboResult9 = beamColumnMomentDesignResult_0.ComboResults.OrderByDescending((BeamColumnMomentComboResult c) => c.ColWebTensionRatio).FirstOrDefault() ?? beamColumnMomentComboResult;
		list.Add(new BeamColumnMomentCheckItem
		{
			Stt = num++,
			Title = "Kiểm tra kéo cục bộ bụng cột (Web Tension)",
			StandardClause = "TCVN 5575:2024 Điều 15.9.9",
			Formula = "Pf <= Rtwc = twc * beff * fyd_c * gamma_c",
			Substitution = ((!beamColumnMomentDesignInput_0.HasColumnStiffeners) ? $"Pf = {beamColumnMomentComboResult9.FlangeTensionPKn:F1} kN" : "Đã có sườn ngang truyền lực kéo vào bụng cột"),
			ResultComparison = ((!beamColumnMomentDesignInput_0.HasColumnStiffeners) ? $"{beamColumnMomentComboResult9.ColWebTensionRatio * 100.0:F1}%" : "Có sườn ngang"),
			Demand = ((!beamColumnMomentDesignInput_0.HasColumnStiffeners) ? $"{beamColumnMomentComboResult9.ColWebTensionRatio * 100.0:F1}%" : "Có sườn"),
			Capacity = "100.0%",
			Ratio = ((!beamColumnMomentDesignInput_0.HasColumnStiffeners) ? beamColumnMomentComboResult9.ColWebTensionRatio : 0.0),
			State = (beamColumnMomentDesignInput_0.HasColumnStiffeners ? MomentCheckState.NotRequired : ((beamColumnMomentComboResult9.ColWebTensionRatio > 1.0001) ? MomentCheckState.Fail : MomentCheckState.Pass)),
			GovCombo = beamColumnMomentComboResult9.ComboName
		});
		BeamColumnMomentComboResult beamColumnMomentComboResult10 = beamColumnMomentDesignResult_0.ComboResults.OrderByDescending((BeamColumnMomentComboResult c) => c.ColWebCrushingRatio).FirstOrDefault() ?? beamColumnMomentComboResult;
		list.Add(new BeamColumnMomentCheckItem
		{
			Stt = num++,
			Title = "Kiểm tra nén ép mặt bụng cột (Web Crushing)",
			StandardClause = "TCVN 5575:2024 Điều 8.2.2 & 15.9.9",
			Formula = "sigma_loc = Pc / (Lef * twc) <= fyd_c * gamma_c",
			Substitution = ((!beamColumnMomentDesignInput_0.HasColumnStiffeners) ? $"{beamColumnMomentComboResult10.ColWebCrushingRatio * 100.0:F1}%" : "Đã có sườn ngang truyền lực nén"),
			ResultComparison = ((!beamColumnMomentDesignInput_0.HasColumnStiffeners) ? $"{beamColumnMomentComboResult10.ColWebCrushingRatio * 100.0:F1}%" : "Có sườn ngang"),
			Demand = ((!beamColumnMomentDesignInput_0.HasColumnStiffeners) ? $"{beamColumnMomentComboResult10.ColWebCrushingRatio * 100.0:F1}%" : "Có sườn"),
			Capacity = "100.0%",
			Ratio = ((!beamColumnMomentDesignInput_0.HasColumnStiffeners) ? beamColumnMomentComboResult10.ColWebCrushingRatio : 0.0),
			State = (beamColumnMomentDesignInput_0.HasColumnStiffeners ? MomentCheckState.NotRequired : ((beamColumnMomentComboResult10.ColWebCrushingRatio > 1.0001) ? MomentCheckState.Fail : MomentCheckState.Pass)),
			GovCombo = beamColumnMomentComboResult10.ComboName
		});
		BeamColumnMomentComboResult beamColumnMomentComboResult11 = beamColumnMomentDesignResult_0.ComboResults.OrderByDescending((BeamColumnMomentComboResult c) => c.ColWebPanelZoneRatio).FirstOrDefault() ?? beamColumnMomentComboResult;
		list.Add(new BeamColumnMomentCheckItem
		{
			Stt = num++,
			Title = "Kiểm tra trượt ô vách nút khung (Panel Zone Shear)",
			StandardClause = "TCVN 5575:2024 Điều 15.9.9",
			Formula = "Vwpz <= 0.58 * fyd_c * hc * twc * gamma_c",
			Substitution = $"Vwpz = {beamColumnMomentComboResult11.ColWebPanelZoneRatio * 100.0:F1}% khả năng cắt ô vách",
			ResultComparison = $"{beamColumnMomentComboResult11.ColWebPanelZoneRatio * 100.0:F1}%",
			Demand = $"{beamColumnMomentComboResult11.ColWebPanelZoneRatio * 100.0:F1}%",
			Capacity = "100.0%",
			Ratio = beamColumnMomentComboResult11.ColWebPanelZoneRatio,
			State = ((beamColumnMomentComboResult11.ColWebPanelZoneRatio > 1.0001) ? MomentCheckState.Review : MomentCheckState.Pass),
			GovCombo = beamColumnMomentComboResult11.ComboName
		});
		return list;
	}

	private static string J0xx6v8kg8h(BeamColumnMomentDesignInput beamColumnMomentDesignInput_0, BeamColumnMomentDesignResult beamColumnMomentDesignResult_0, BeamColumnMomentComboResult beamColumnMomentComboResult_0, double double_0, double double_1, double double_2, double double_3)
	{
		if (beamColumnMomentDesignInput_0 == null || beamColumnMomentDesignResult_0 == null || beamColumnMomentComboResult_0 == null)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		double num = beamColumnMomentDesignInput_0.SteelFyMpa / beamColumnMomentDesignInput_0.GammaM;
		double value = 0.58 * num;
		double gammaC = beamColumnMomentDesignInput_0.GammaC;
		int value2 = beamColumnMomentDesignInput_0.BoltRowCount * 2;
		stringBuilder.AppendLine("========================================================================================================");
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(103, 1, stringBuilder2);
		handler.AppendLiteral("                 THIẾT KẾ LIÊN KẾT MOMENT CỘT - DẦM (MẶT BÍCH) THEO TCVN 5575:2024 - ");
		handler.AppendFormatted(beamColumnMomentDesignInput_0.ConnectionId);
		handler.AppendLiteral("                  ");
		stringBuilder3.AppendLine(ref handler);
		stringBuilder.AppendLine("========================================================================================================");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(58, 3, stringBuilder2);
		handler.AppendLiteral("Dự án: HtStructural | Cấu kiện: Dầm ");
		handler.AppendFormatted(beamColumnMomentDesignInput_0.BeamName);
		handler.AppendLiteral(" gác Cột ");
		handler.AppendFormatted(beamColumnMomentDesignInput_0.ColumnName);
		handler.AppendLiteral(" | Ngày lập: ");
		handler.AppendFormatted(DateTime.Now, "dd/MM/yyyy");
		stringBuilder4.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder5 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(58, 4, stringBuilder2);
		handler.AppendLiteral("Tổ hợp kiểm tra khống chế: ");
		handler.AppendFormatted(beamColumnMomentComboResult_0.ComboName);
		handler.AppendLiteral(" (M = ");
		handler.AppendFormatted(beamColumnMomentComboResult_0.MomentKnm, "F2");
		handler.AppendLiteral(" kNm | N = ");
		handler.AppendFormatted(beamColumnMomentComboResult_0.AxialKn, "F2");
		handler.AppendLiteral(" kN | V = ");
		handler.AppendFormatted(beamColumnMomentComboResult_0.ShearKn, "F2");
		handler.AppendLiteral(" kN)");
		stringBuilder5.AppendLine(ref handler);
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("--------------------------------------------------------------------------------------------------------");
		stringBuilder.AppendLine("A. THÔNG TIN THIẾT KẾ");
		stringBuilder.AppendLine("--------------------------------------------------------------------------------------------------------");
		stringBuilder.AppendLine("1. Vật liệu:");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder6 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(38, 1, stringBuilder2);
		handler.AppendLiteral("   1.1 Thép dầm & cột & mặt bích: Mác ");
		handler.AppendFormatted(beamColumnMomentDesignInput_0.SteelGrade);
		stringBuilder6.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder7 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(88, 4, stringBuilder2);
		handler.AppendLiteral("       - Giới hạn chảy: fy = ");
		handler.AppendFormatted(beamColumnMomentDesignInput_0.SteelFyMpa, "0");
		handler.AppendLiteral(" MPa | fu = ");
		handler.AppendFormatted(beamColumnMomentDesignInput_0.SteelFuMpa, "0");
		handler.AppendLiteral(" MPa | Cường độ tính toán: f = ");
		handler.AppendFormatted(num, "F1");
		handler.AppendLiteral(" MPa | fv = ");
		handler.AppendFormatted(value, "F1");
		handler.AppendLiteral(" MPa");
		stringBuilder7.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder8 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(74, 3, stringBuilder2);
		handler.AppendLiteral("       - Hệ số độ tin cậy: γm = ");
		handler.AppendFormatted(beamColumnMomentDesignInput_0.GammaM, "F2");
		handler.AppendLiteral(" | Hệ số điều kiện làm việc: γc = ");
		handler.AppendFormatted(gammaC, "F2");
		handler.AppendLiteral(" | γb = ");
		handler.AppendFormatted(beamColumnMomentDesignInput_0.GammaB, "F2");
		stringBuilder8.AppendLine(ref handler);
		stringBuilder.AppendLine("   1.2 Bu lông cường độ cao:");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder9 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(65, 4, stringBuilder2);
		handler.AppendLiteral("       - Cấp bền: ");
		handler.AppendFormatted(beamColumnMomentDesignInput_0.BoltGrade);
		handler.AppendLiteral(" | Đường kính: d = ");
		handler.AppendFormatted(beamColumnMomentDesignInput_0.BoltDiameterMm, "0");
		handler.AppendLiteral(" mm | Ab = ");
		handler.AppendFormatted(beamColumnMomentDesignInput_0.BoltGrossAreaMm2, "0");
		handler.AppendLiteral(" mm² | Abn = ");
		handler.AppendFormatted(beamColumnMomentDesignInput_0.BoltNetAreaMm2, "0");
		handler.AppendLiteral(" mm²");
		stringBuilder9.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder10 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(82, 3, stringBuilder2);
		handler.AppendLiteral("       - Cường độ tính toán cắt: fvb = ");
		handler.AppendFormatted(beamColumnMomentDesignInput_0.BoltFvbMpa, "0");
		handler.AppendLiteral(" MPa | Ép mặt: fcb = ");
		handler.AppendFormatted(beamColumnMomentDesignInput_0.BoltFcbMpa, "0");
		handler.AppendLiteral(" MPa | Kéo: ftb = ");
		handler.AppendFormatted(beamColumnMomentDesignInput_0.BoltFtbMpa, "0");
		handler.AppendLiteral(" MPa");
		stringBuilder10.AppendLine(ref handler);
		stringBuilder.AppendLine("   1.3 Đường hàn dầm - mặt bích:");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder11 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(58, 4, stringBuilder2);
		handler.AppendLiteral("       - Que hàn: ");
		handler.AppendFormatted(beamColumnMomentDesignInput_0.WeldElectrode);
		handler.AppendLiteral(" | fwun = ");
		handler.AppendFormatted(beamColumnMomentDesignInput_0.WeldFwunMpa, "0");
		handler.AppendLiteral(" MPa | fwf = ");
		handler.AppendFormatted(beamColumnMomentDesignInput_0.WeldFwfMpa, "0");
		handler.AppendLiteral(" MPa | fws = ");
		handler.AppendFormatted(beamColumnMomentDesignInput_0.WeldFwsMpa, "0");
		handler.AppendLiteral(" MPa");
		stringBuilder11.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder12 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(58, 2, stringBuilder2);
		handler.AppendLiteral("       - Hàn cánh dầm: hwf = ");
		handler.AppendFormatted(beamColumnMomentDesignInput_0.WeldFlangeLegHwfMm, "0");
		handler.AppendLiteral(" mm | Hàn bụng dầm: hww = ");
		handler.AppendFormatted(beamColumnMomentDesignInput_0.WeldWebLegHwwMm, "0");
		handler.AppendLiteral(" mm");
		stringBuilder12.AppendLine(ref handler);
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("2. Tiết diện hình học:");
		stringBuilder.AppendLine("   2.1 Dầm thép:");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder13 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(69, 8, stringBuilder2);
		handler.AppendLiteral("       - Tiết diện: I ");
		handler.AppendFormatted(beamColumnMomentDesignInput_0.BeamHeightMm, "0");
		handler.AppendLiteral("x");
		handler.AppendFormatted(beamColumnMomentDesignInput_0.BeamFlangeWidthMm, "0");
		handler.AppendLiteral("x");
		handler.AppendFormatted(beamColumnMomentDesignInput_0.BeamWebThicknessMm, "0");
		handler.AppendLiteral("x");
		handler.AppendFormatted(beamColumnMomentDesignInput_0.BeamFlangeThicknessMm, "0");
		handler.AppendLiteral(" mm (hb = ");
		handler.AppendFormatted(beamColumnMomentDesignInput_0.BeamHeightMm, "0");
		handler.AppendLiteral(" mm, bb = ");
		handler.AppendFormatted(beamColumnMomentDesignInput_0.BeamFlangeWidthMm, "0");
		handler.AppendLiteral(" mm, tw = ");
		handler.AppendFormatted(beamColumnMomentDesignInput_0.BeamWebThicknessMm, "0");
		handler.AppendLiteral(" mm, tf = ");
		handler.AppendFormatted(beamColumnMomentDesignInput_0.BeamFlangeThicknessMm, "0");
		handler.AppendLiteral(" mm)");
		stringBuilder13.AppendLine(ref handler);
		stringBuilder.AppendLine("   2.2 Cột thép:");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder14 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(71, 8, stringBuilder2);
		handler.AppendLiteral("       - Tiết diện: H ");
		handler.AppendFormatted(beamColumnMomentDesignInput_0.ColHeightMm, "0");
		handler.AppendLiteral("x");
		handler.AppendFormatted(beamColumnMomentDesignInput_0.ColFlangeWidthMm, "0");
		handler.AppendLiteral("x");
		handler.AppendFormatted(beamColumnMomentDesignInput_0.ColWebThicknessMm, "0");
		handler.AppendLiteral("x");
		handler.AppendFormatted(beamColumnMomentDesignInput_0.ColFlangeThicknessMm, "0");
		handler.AppendLiteral(" mm (hc = ");
		handler.AppendFormatted(beamColumnMomentDesignInput_0.ColHeightMm, "0");
		handler.AppendLiteral(" mm, bc = ");
		handler.AppendFormatted(beamColumnMomentDesignInput_0.ColFlangeWidthMm, "0");
		handler.AppendLiteral(" mm, twc = ");
		handler.AppendFormatted(beamColumnMomentDesignInput_0.ColWebThicknessMm, "0");
		handler.AppendLiteral(" mm, tfc = ");
		handler.AppendFormatted(beamColumnMomentDesignInput_0.ColFlangeThicknessMm, "0");
		handler.AppendLiteral(" mm)");
		stringBuilder14.AppendLine(ref handler);
		stringBuilder.AppendLine("   2.3 Bản mặt bích (End Plate):");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder15 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(15, 1, stringBuilder2);
		handler.AppendLiteral("       - Kiểu: ");
		string value3;
		if (beamColumnMomentDesignInput_0.EndPlatePattern != MomentEndPlatePattern.ExtendedOneSide)
		{
			value3 = ((beamColumnMomentDesignInput_0.EndPlatePattern != MomentEndPlatePattern.ExtendedBothSides) ? "Mặt bích phẳng bằng cánh" : "Nhô 2 phía đối xứng");
		}
		else
		{
			value3 = "Nhô 1 phía cánh trên";
		}
		handler.AppendFormatted(value3);
		stringBuilder15.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder16 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(73, 3, stringBuilder2);
		handler.AppendLiteral("       - Chiều cao: Hmb = ");
		handler.AppendFormatted(beamColumnMomentDesignInput_0.PlateHeightMm, "0");
		handler.AppendLiteral(" mm | Bề rộng: Bmb = ");
		handler.AppendFormatted(beamColumnMomentDesignInput_0.PlateWidthMm, "0");
		handler.AppendLiteral(" mm | Chiều dày: tmb = ");
		handler.AppendFormatted(beamColumnMomentDesignInput_0.PlateThicknessMm, "0");
		handler.AppendLiteral(" mm");
		stringBuilder16.AppendLine(ref handler);
		stringBuilder.AppendLine("   2.4 Bố trí bu lông:");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder17 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(55, 2, stringBuilder2);
		handler.AppendLiteral("       - Tổng số: n = ");
		handler.AppendFormatted(value2);
		handler.AppendLiteral(" bu lông (");
		handler.AppendFormatted(beamColumnMomentDesignInput_0.BoltRowCount);
		handler.AppendLiteral(" hàng x 2 bu lông/hàng)");
		stringBuilder17.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder18 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(47, 1, stringBuilder2);
		handler.AppendLiteral("       - Khoảng cách tim 2 cột bu lông: G = ");
		handler.AppendFormatted(beamColumnMomentDesignInput_0.BoltGaugeGMm, "0");
		handler.AppendLiteral(" mm");
		stringBuilder18.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder19 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(80, 2, stringBuilder2);
		handler.AppendLiteral("       - Khoảng cách mép bích tới hàng 1: F = ");
		handler.AppendFormatted(beamColumnMomentDesignInput_0.DistFMm, "0");
		handler.AppendLiteral(" mm | Hàng 1 tới cánh dầm: B = ");
		handler.AppendFormatted(beamColumnMomentDesignInput_0.DistBMm, "0");
		handler.AppendLiteral(" mm");
		stringBuilder19.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder20 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(69, 2, stringBuilder2);
		handler.AppendLiteral("       - Cánh dầm tới hàng 2: C = ");
		handler.AppendFormatted(beamColumnMomentDesignInput_0.DistCMm, "0");
		handler.AppendLiteral(" mm | Bước hàng trong bụng: P = ");
		handler.AppendFormatted(beamColumnMomentDesignInput_0.DistPMm, "0");
		handler.AppendLiteral(" mm");
		stringBuilder20.AppendLine(ref handler);
		stringBuilder.AppendLine("   2.5 Sườn tăng cứng cột (Continuity Plates):");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder21 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(21, 1, stringBuilder2);
		handler.AppendLiteral("       - Trạng thái: ");
		handler.AppendFormatted((!beamColumnMomentDesignInput_0.HasColumnStiffeners) ? "Không bố trí" : $"Bố trí sườn dày {beamColumnMomentDesignInput_0.ColumnStiffenerThicknessMm:0} mm, rộng {beamColumnMomentDesignInput_0.ColumnStiffenerWidthMm:0} mm");
		stringBuilder21.AppendLine(ref handler);
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("3. Nội lực kiểm tra ULS:");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder22 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(62, 3, stringBuilder2);
		handler.AppendLiteral("   - Momen uốn: M = ");
		handler.AppendFormatted(beamColumnMomentComboResult_0.MomentKnm, "F2");
		handler.AppendLiteral(" kNm | Lực dọc: N = ");
		handler.AppendFormatted(beamColumnMomentComboResult_0.AxialKn, "F2");
		handler.AppendLiteral(" kN | Lực cắt: V = ");
		handler.AppendFormatted(beamColumnMomentComboResult_0.ShearKn, "F2");
		handler.AppendLiteral(" kN");
		stringBuilder22.AppendLine(ref handler);
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("----------------------------------------------------------------------------------------------------------------------------------------------------------------");
		stringBuilder.AppendLine("B. BẢNG TỔNG HỢP ĐỐI SOÁT KIỂM TOÁN VÀ CÔNG THỨC TOÁN HỌC (TCVN 5575:2024 / TCVN 2737:2023)");
		stringBuilder.AppendLine("----------------------------------------------------------------------------------------------------------------------------------------------------------------");
		stringBuilder.AppendLine(string.Format("{0,-4} | {1,-34} | {2,-38} | {3,-42} | {4,-10} | {5,-6} | {6,-15}", "STT", "Hạng mục kiểm tra", "Công thức toán học", "Diễn giải thế số", "Tỷ số (%)", "Đ.Giá", "Tiêu chuẩn"));
		stringBuilder.AppendLine("----------------------------------------------------------------------------------------------------------------------------------------------------------------");
		int num2 = 1;
		foreach (BeamColumnMomentCheckItem checkItem in beamColumnMomentDesignResult_0.CheckItems)
		{
			string text = checkItem.Title ?? "";
			if (text.Length > 34)
			{
				text = text.Substring(0, 31) + "...";
			}
			string text2 = checkItem.Formula ?? "—";
			if (text2.Length > 38)
			{
				text2 = text2.Substring(0, 35) + "...";
			}
			string text3 = checkItem.Substitution ?? "—";
			if (text3.Length > 42)
			{
				text3 = text3.Substring(0, 39) + "...";
			}
			double num3 = checkItem.Ratio * 100.0;
			string stateText = checkItem.StateText;
			string text4 = checkItem.StandardClause ?? "TCVN 5575:2024";
			if (text4.Length > 15)
			{
				text4 = text4.Substring(0, 13) + "..";
			}
			stringBuilder.AppendLine($"{num2++,-4} | {text,-34} | {text2,-38} | {text3,-42} | {num3,9:F1}% | {stateText,-6} | {text4,-15}");
		}
		stringBuilder.AppendLine("----------------------------------------------------------------------------------------------------------------------------------------------------------------");
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("--------------------------------------------------------------------------------------------------------");
		stringBuilder.AppendLine("C. PHỤ LỤC TÍNH TOÁN CHI TIẾT THEO TCVN 5575:2024");
		stringBuilder.AppendLine("--------------------------------------------------------------------------------------------------------");
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("1. Khả năng chịu lực của 1 bu lông (Điều 14.2.9):");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder23 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(70, 5, stringBuilder2);
		handler.AppendLiteral("   - Sức chịu cắt: Nvb = fvb * Ab * nv * γb * γc = ");
		handler.AppendFormatted(beamColumnMomentDesignInput_0.BoltFvbMpa, "0");
		handler.AppendLiteral(" * ");
		handler.AppendFormatted(beamColumnMomentDesignInput_0.BoltGrossAreaMm2, "0");
		handler.AppendLiteral(" * 1 * ");
		handler.AppendFormatted(beamColumnMomentDesignInput_0.GammaB, "F2");
		handler.AppendLiteral(" * ");
		handler.AppendFormatted(gammaC, "F2");
		handler.AppendLiteral(" = ");
		handler.AppendFormatted(double_0, "F2");
		handler.AppendLiteral(" kN");
		stringBuilder23.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder24 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(71, 6, stringBuilder2);
		handler.AppendLiteral("   - Sức chịu ép mặt: Ncb = fcb * d * Σt * γb * γc = ");
		handler.AppendFormatted(beamColumnMomentDesignInput_0.BoltFcbMpa, "0");
		handler.AppendLiteral(" * ");
		handler.AppendFormatted(beamColumnMomentDesignInput_0.BoltDiameterMm, "0");
		handler.AppendLiteral(" * ");
		handler.AppendFormatted(Math.Min(beamColumnMomentDesignInput_0.PlateThicknessMm, beamColumnMomentDesignInput_0.ColFlangeThicknessMm), "0");
		handler.AppendLiteral(" * ");
		handler.AppendFormatted(beamColumnMomentDesignInput_0.GammaB, "F2");
		handler.AppendLiteral(" * ");
		handler.AppendFormatted(gammaC, "F2");
		handler.AppendLiteral(" = ");
		handler.AppendFormatted(double_1, "F2");
		handler.AppendLiteral(" kN");
		stringBuilder24.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder25 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(54, 4, stringBuilder2);
		handler.AppendLiteral("   - Sức chịu kéo: Ntb = ftb * Abn * γc = ");
		handler.AppendFormatted(beamColumnMomentDesignInput_0.BoltFtbMpa, "0");
		handler.AppendLiteral(" * ");
		handler.AppendFormatted(beamColumnMomentDesignInput_0.BoltNetAreaMm2, "0");
		handler.AppendLiteral(" * ");
		handler.AppendFormatted(gammaC, "F2");
		handler.AppendLiteral(" = ");
		handler.AppendFormatted(double_2, "F2");
		handler.AppendLiteral(" kN");
		stringBuilder25.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder26 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(60, 1, stringBuilder2);
		handler.AppendLiteral("   → Khả năng chịu cắt khống chế: [Nv] = min(Nvb, Ncb) = ");
		handler.AppendFormatted(double_3, "F2");
		handler.AppendLiteral(" kN");
		stringBuilder26.AppendLine(ref handler);
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("2. Phân bố lực kéo các hàng bu long (Điều 15.9.7):");
		stringBuilder.AppendLine("   Quy ước tâm quay uốn tại mép cánh nén (cánh dưới dầm):");
		foreach (BeamColumnMomentBoltRowResult boltRow in beamColumnMomentDesignResult_0.BoltRows)
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder27 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(64, 6, stringBuilder2);
			handler.AppendLiteral("   - ");
			handler.AppendFormatted(boltRow.RowName);
			handler.AppendLiteral(": y = ");
			handler.AppendFormatted(boltRow.DimY, "F1");
			handler.AppendLiteral(" mm | y² = ");
			handler.AppendFormatted(boltRow.DimYSquared, "F0");
			handler.AppendLiteral(" mm² | NM = ");
			handler.AppendFormatted(boltRow.ForceNMKn, "F2");
			handler.AppendLiteral(" kN | N_total = ");
			handler.AppendFormatted(boltRow.TotalForceKn, "F2");
			handler.AppendLiteral(" kN (Tỷ số = ");
			handler.AppendFormatted(boltRow.RatioText);
			handler.AppendLiteral(")");
			stringBuilder27.AppendLine(ref handler);
		}
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder28 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(67, 3, stringBuilder2);
		handler.AppendLiteral("   → Lực kéo lớn nhất tại hàng ngoài: Nt,max = ");
		handler.AppendFormatted(beamColumnMomentDesignResult_0.MaxBoltTensionKn, "F2");
		handler.AppendLiteral(" kN ≤ [Ntb] = ");
		handler.AppendFormatted(double_2, "F2");
		handler.AppendLiteral(" kN (");
		handler.AppendFormatted((beamColumnMomentDesignResult_0.MaxBoltTensionKn > double_2) ? "KHÔNG ĐẠT" : "ĐẠT");
		handler.AppendLiteral(")");
		stringBuilder28.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder29 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(69, 2, stringBuilder2);
		handler.AppendLiteral("   → Tương tác Cắt - Kéo bu lông: (Nv/Nvb)² + (Nt/Ntb)² = ");
		handler.AppendFormatted(beamColumnMomentComboResult_0.BoltCombinedRatio, "F3");
		handler.AppendLiteral(" ≤ 1.000 (");
		handler.AppendFormatted((beamColumnMomentComboResult_0.BoltCombinedRatio > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT");
		handler.AppendLiteral(")");
		stringBuilder29.AppendLine(ref handler);
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("3. Bản mặt bích (End Plate) chịu uốn và cắt (Điều 15.9.8):");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder30 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(50, 1, stringBuilder2);
		handler.AppendLiteral("   - Lực kéo truyền từ cánh dầm: P = M/h + N = ");
		handler.AppendFormatted(beamColumnMomentComboResult_0.FlangeTensionPKn, "F2");
		handler.AppendLiteral(" kN");
		stringBuilder30.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder31 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(47, 1, stringBuilder2);
		handler.AppendLiteral("   - Momen uốn mặt bích: Mmb = P * G / 8 = ");
		handler.AppendFormatted(beamColumnMomentComboResult_0.EndPlateMomentKnm, "F2");
		handler.AppendLiteral(" kNm");
		stringBuilder31.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder32 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(52, 1, stringBuilder2);
		handler.AppendLiteral("   - Ứng suất uốn: σmb = 6*Mmb / (Hmb * tmb²) = ");
		handler.AppendFormatted(beamColumnMomentComboResult_0.EndPlateSigmaMpa, "F2");
		handler.AppendLiteral(" MPa");
		stringBuilder32.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder33 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(49, 1, stringBuilder2);
		handler.AppendLiteral("   - Ứng suất cắt: τmb = Vmb / (Hmb * tmb) = ");
		handler.AppendFormatted(beamColumnMomentComboResult_0.EndPlateTauMpa, "F2");
		handler.AppendLiteral(" MPa");
		stringBuilder33.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder34 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(77, 2, stringBuilder2);
		handler.AppendLiteral("   - Ứng suất tương đương: σtd = √(σmb² + 3*τmb²) = ");
		handler.AppendFormatted(beamColumnMomentComboResult_0.EndPlateSigmaTdMpa, "F2");
		handler.AppendLiteral(" MPa ≤ 1.15*γc*fyd = ");
		handler.AppendFormatted(1.15 * gammaC * num, "F1");
		handler.AppendLiteral(" MPa");
		stringBuilder34.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder35 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(69, 3, stringBuilder2);
		handler.AppendLiteral("   → Chiều dày mặt bích yêu cầu: tp,req = ");
		handler.AppendFormatted(beamColumnMomentDesignResult_0.MaxPlateThicknessReqMm, "F2");
		handler.AppendLiteral(" mm ≤ Đã chọn: tmb = ");
		handler.AppendFormatted(beamColumnMomentDesignInput_0.PlateThicknessMm, "F1");
		handler.AppendLiteral(" mm (");
		handler.AppendFormatted((beamColumnMomentDesignInput_0.PlateThicknessMm < beamColumnMomentDesignResult_0.MaxPlateThicknessReqMm) ? "KHÔNG ĐẠT" : "ĐẠT");
		handler.AppendLiteral(")");
		stringBuilder35.AppendLine(ref handler);
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("4. Đường hàn dầm vào bản mặt bích (Điều 14.1):");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder36 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(64, 2, stringBuilder2);
		handler.AppendLiteral("   - Diện tích đường hàn: Aw = ");
		handler.AppendFormatted(beamColumnMomentDesignResult_0.WeldAreaAwMm2, "F0");
		handler.AppendLiteral(" mm² | Momen kháng uốn: Ww = ");
		handler.AppendFormatted(beamColumnMomentDesignResult_0.WeldModulusWwMm3, "0.00E+00");
		handler.AppendLiteral(" mm³");
		stringBuilder36.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder37 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(77, 2, stringBuilder2);
		handler.AppendLiteral("   - Ứng suất pháp: σw = M/Ww + N/Aw = ");
		handler.AppendFormatted(beamColumnMomentComboResult_0.WeldSigmaMpa, "F2");
		handler.AppendLiteral(" MPa | Ứng suất tiếp: τw = V/Aw = ");
		handler.AppendFormatted(beamColumnMomentComboResult_0.WeldTauMpa, "F2");
		handler.AppendLiteral(" MPa");
		stringBuilder37.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder38 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(71, 3, stringBuilder2);
		handler.AppendLiteral("   - Ứng suất tương đương: σtd,w = √(σw² + τw²) = ");
		handler.AppendFormatted(beamColumnMomentComboResult_0.WeldSigmaTdMpa, "F2");
		handler.AppendLiteral(" MPa ≤ [fw] = ");
		handler.AppendFormatted(beamColumnMomentDesignResult_0.WeldLimitStressMpa, "F1");
		handler.AppendLiteral(" MPa (");
		handler.AppendFormatted((beamColumnMomentComboResult_0.WeldSigmaTdMpa > beamColumnMomentDesignResult_0.WeldLimitStressMpa) ? "KHÔNG ĐẠT" : "ĐẠT");
		handler.AppendLiteral(")");
		stringBuilder38.AppendLine(ref handler);
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("5. Kiểm tra vùng nút cột (Điều 15.9.9):");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder39 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(26, 1, stringBuilder2);
		handler.AppendLiteral("   - Uốn cục bộ cánh cột: ");
		handler.AppendFormatted((!beamColumnMomentDesignInput_0.HasColumnStiffeners) ? $"Tỷ số = {beamColumnMomentComboResult_0.ColFlangeBendingRatio * 100.0:F1}%" : "Thỏa mãn (Đã bố trí sườn ngang tăng cứng cánh cột)");
		stringBuilder39.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder40 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(26, 1, stringBuilder2);
		handler.AppendLiteral("   - Kéo cục bộ bụng cột: ");
		handler.AppendFormatted(beamColumnMomentDesignInput_0.HasColumnStiffeners ? "Thỏa mãn (Sườn ngang truyền lực trực tiếp vào bụng)" : $"Tỷ số = {beamColumnMomentComboResult_0.ColWebTensionRatio * 100.0:F1}%");
		stringBuilder40.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder41 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(26, 1, stringBuilder2);
		handler.AppendLiteral("   - Nén ép mặt bụng cột: ");
		handler.AppendFormatted(beamColumnMomentDesignInput_0.HasColumnStiffeners ? "Thỏa mãn (Sườn ngang chống ép mặt)" : $"Tỷ số = {beamColumnMomentComboResult_0.ColWebCrushingRatio * 100.0:F1}%");
		stringBuilder41.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder42 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(39, 2, stringBuilder2);
		handler.AppendLiteral("   - Cắt ô vách nút khung: Tỷ số = ");
		handler.AppendFormatted(beamColumnMomentComboResult_0.ColWebPanelZoneRatio * 100.0, "F1");
		handler.AppendLiteral("% (");
		handler.AppendFormatted((beamColumnMomentComboResult_0.ColWebPanelZoneRatio > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT");
		handler.AppendLiteral(")");
		stringBuilder42.AppendLine(ref handler);
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("--------------------------------------------------------------------------------------------------------");
		stringBuilder.AppendLine("D. KẾT LUẬN VÀ ĐÁNH GIÁ TỔNG THỂ");
		stringBuilder.AppendLine("--------------------------------------------------------------------------------------------------------");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder43 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(22, 1, stringBuilder2);
		handler.AppendLiteral("1. Đánh giá tổng thể: ");
		handler.AppendFormatted((beamColumnMomentDesignResult_0.OverallState != MomentCheckState.Pass) ? "KHÔNG ĐẠT - CẦN ĐIỀU CHỈNH TIẾT DIỆN" : "ĐẠT YÊU CẦU CHỊU LỰC THEO TCVN 5575:2024");
		stringBuilder43.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder44 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(56, 2, stringBuilder2);
		handler.AppendLiteral("2. Tỷ số khống chế nguy hiểm nhất: Max FS = ");
		handler.AppendFormatted(beamColumnMomentDesignResult_0.MaxRatio * 100.0, "F1");
		handler.AppendLiteral("% (Tổ hợp: ");
		handler.AppendFormatted(beamColumnMomentDesignResult_0.GovCombo);
		handler.AppendLiteral(")");
		stringBuilder44.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder45 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(62, 2, stringBuilder2);
		handler.AppendLiteral("3. Chiều dày bản mặt bích yêu cầu: tp,req = ");
		handler.AppendFormatted(beamColumnMomentDesignResult_0.MaxPlateThicknessReqMm, "F2");
		handler.AppendLiteral(" mm (Đã chọn: ");
		handler.AppendFormatted(beamColumnMomentDesignInput_0.PlateThicknessMm, "F1");
		handler.AppendLiteral(" mm)");
		stringBuilder45.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder46 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(66, 2, stringBuilder2);
		handler.AppendLiteral("4. Lực kéo bu lông lớn nhất: Nt,max = ");
		handler.AppendFormatted(beamColumnMomentDesignResult_0.MaxBoltTensionKn, "F2");
		handler.AppendLiteral(" kN (Khả năng chịu kéo: ");
		handler.AppendFormatted(double_2, "F2");
		handler.AppendLiteral(" kN)");
		stringBuilder46.AppendLine(ref handler);
		stringBuilder.AppendLine("========================================================================================================");
		return stringBuilder.ToString();
	}

	internal static bool L4eYa66xy3TU828vvdJQ()
	{
		return v666Oo6xIRuKsgv4Sr3L == null;
	}
}
