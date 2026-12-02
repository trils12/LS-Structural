using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetNgam;

public static class FixedBaseCalculator
{
	private static object GXGiny6jNxIHIYRfZRKw;

	public static FixedBaseDesignResult Calculate(FixedBaseDesignInput input, FixedBaseComboForce force)
	{
		FixedBaseDesignResult fixedBaseDesignResult = new FixedBaseDesignResult();
		object obj;
		if (force == null)
		{
			obj = null;
		}
		else
		{
			obj = force.ComboName;
			if (obj != null)
			{
				goto IL_0014;
			}
		}
		obj = "ULS";
		goto IL_0014;
		IL_0014:
		fixedBaseDesignResult.GoverningComboName = (string)obj;
		FixedBaseDesignResult fixedBaseDesignResult2 = fixedBaseDesignResult;
		if (input != null && force != null)
		{
			double axialKn = force.AxialKn;
			double num = Math.Abs(force.ShearXKn);
			double num2 = Math.Abs(force.ShearYKn);
			double num3 = Math.Abs(force.MomentXKnm);
			double num4 = Math.Abs(force.MomentYKnm);
			if (!(input.ForceOffsetZMm <= 0.0))
			{
				double num5 = input.ForceOffsetZMm / 1000.0;
				num3 += num2 * num5;
				num4 += num * num5;
			}
			double num6 = Math.Sqrt(num * num + num2 * num2);
			double num7 = num3;
			double plateWidthMm = input.PlateWidthMm;
			double plateLengthMm = input.PlateLengthMm;
			double plateThicknessMm = input.PlateThicknessMm;
			double heightMm = input.HeightMm;
			double flangeWidthMm = input.FlangeWidthMm;
			double flangeThicknessMm = input.FlangeThicknessMm;
			double webThicknessMm = input.WebThicknessMm;
			double num8 = input.FyMpa / input.GammaM;
			double num9 = 0.8 * input.AnchorFyMpa;
			double num10 = FixedBaseCoefficientHelper.hfqxIUBZYCu(input.LoadNature);
			double num11 = FixedBaseCoefficientHelper.OAAxIn231jE(plateThicknessMm, input.FyMpa, out var string_);
			double rbMpa = input.RbMpa;
			double num12 = ((input.RBlocMpa <= 0.0) ? (1.1 * rbMpa) : input.RBlocMpa);
			double num13 = ((input.PsiBearing <= 0.0) ? 0.75 : input.PsiBearing);
			double num14 = (fixedBaseDesignResult2.LimitBearingStressMpa = Math.Min(rbMpa, num13 * num12));
			double anchorGroupCentroidC = input.AnchorGroupCentroidC;
			double num16 = plateLengthMm / 2.0 + anchorGroupCentroidC;
			int num17 = Math.Max(1, input.BoltCountPerSide);
			double num18 = 0.0;
			double num19 = 0.0;
			double num20 = 0.0;
			double num21 = 0.0;
			double num22 = 0.0;
			if (axialKn > 0.0)
			{
				double num23 = plateWidthMm * plateLengthMm;
				double num24 = plateWidthMm * plateLengthMm * plateLengthMm / 6.0;
				double num25 = axialKn * 1000.0 / num23;
				double num26 = num7 * 1000000.0 / num24;
				double num27 = num25 + num26;
				if (num25 - num26 < 0.0)
				{
					fixedBaseDesignResult2.ContactState = FixedBaseContactState.PartialCompression;
					double num28 = num7 * 1000000.0 + axialKn * 1000.0 * anchorGroupCentroidC;
					double num29 = num14 * plateWidthMm;
					double num30 = 2.0 * num16;
					double num31 = 2.0 * num28 / num29;
					num18 = ((!(num30 * num30 - 4.0 * num31 < 0.0) && num29 > 0.0) ? (num16 - Math.Sqrt(num16 * num16 - num31)) : num16);
					num19 = num14 * plateWidthMm * num18 / 1000.0;
					num20 = Math.Max(0.0, num19 - axialKn);
					num21 = num20 / (double)num17;
					num22 = num14;
				}
				else
				{
					fixedBaseDesignResult2.ContactState = FixedBaseContactState.FullCompression;
					num18 = plateLengthMm;
					num19 = axialKn;
					num20 = 0.0;
					num21 = 0.0;
					num22 = num27;
				}
			}
			else
			{
				fixedBaseDesignResult2.ContactState = FixedBaseContactState.Uplift;
				num18 = 0.0;
				num19 = 0.0;
				double num32 = Math.Abs(axialKn);
				double val = num32 / 2.0 + ((anchorGroupCentroidC <= 0.0) ? 0.0 : (num7 / (2.0 * anchorGroupCentroidC / 1000.0)));
				double val2 = num32 / 2.0 - ((anchorGroupCentroidC <= 0.0) ? 0.0 : (num7 / (2.0 * anchorGroupCentroidC / 1000.0)));
				num20 = Math.Max(val, val2);
				num21 = num20 / (double)num17;
				num22 = 0.0;
			}
			fixedBaseDesignResult2.NeutralAxisXMm = Math.Round(num18, 3);
			fixedBaseDesignResult2.CompressionForceCKn = Math.Round(num19, 3);
			fixedBaseDesignResult2.TensionForceTKn = Math.Round(num20, 3);
			fixedBaseDesignResult2.MaxBoltTensionKn = Math.Round(num21, 3);
			fixedBaseDesignResult2.MaxBearingStressMpa = Math.Round(num22, 3);
			double num33 = (plateLengthMm - heightMm) / 2.0;
			double num34 = 0.0;
			if (fixedBaseDesignResult2.ContactState != FixedBaseContactState.PartialCompression)
			{
				if (fixedBaseDesignResult2.ContactState == FixedBaseContactState.FullCompression)
				{
					num34 = 0.5 * num22 * (num33 * num33);
				}
			}
			else if (num18 > num33)
			{
				num34 = 0.5 * num14 * (num33 * num33);
			}
			else
			{
				double num35 = num14 * num18;
				double num36 = num33 - num18 / 2.0;
				num34 = num35 * num36;
			}
			fixedBaseDesignResult2.CantileverStripMomentNmm = Math.Round(num34, 3);
			double num37 = Math.Sqrt(6.0 * num34 / (num8 * num11));
			fixedBaseDesignResult2.CantileverStripThickReqMm = Math.Round(num37, 3);
			fixedBaseDesignResult2.Panels.Clear();
			double num38 = num37;
			fixedBaseDesignResult2.Panels.Add(new FixedBasePlatePanelResult
			{
				PanelId = "Ô 1A (Công-xôn đầu cánh trên)",
				ShortCode = "Ô 1A",
				TypeName = "Công-sôn đầu cánh trên",
				PanelType = FixedBasePanelType.Cantilever,
				DimA = Math.Round(num33, 1),
				DimD = Math.Round(plateWidthMm, 1),
				Ratio = 0.0,
				Alpha = 0.5,
				StressSigma = Math.Round(num22, 3),
				MomentM = Math.Round(num34, 1),
				ThicknessReq = Math.Round(num37, 2),
				State = ((num37 > plateThicknessMm) ? FixedBaseCheckState.Fail : FixedBaseCheckState.Pass),
				XMin = (0.0 - plateWidthMm) / 2.0,
				XMax = plateWidthMm / 2.0,
				YMin = heightMm / 2.0,
				YMax = plateLengthMm / 2.0,
				FormulaText = "M = 0.5·q·c²"
			});
			fixedBaseDesignResult2.Panels.Add(new FixedBasePlatePanelResult
			{
				PanelId = "Ô 1B (Công-xôn đầu cánh dưới)",
				ShortCode = "Ô 1B",
				TypeName = "Công-sôn đầu cánh dưới",
				PanelType = FixedBasePanelType.Cantilever,
				DimA = Math.Round(num33, 1),
				DimD = Math.Round(plateWidthMm, 1),
				Ratio = 0.0,
				Alpha = 0.5,
				StressSigma = Math.Round(num22, 3),
				MomentM = Math.Round(num34, 1),
				ThicknessReq = Math.Round(num37, 2),
				State = ((num37 > plateThicknessMm) ? FixedBaseCheckState.Fail : FixedBaseCheckState.Pass),
				XMin = (0.0 - plateWidthMm) / 2.0,
				XMax = plateWidthMm / 2.0,
				YMin = (0.0 - plateLengthMm) / 2.0,
				YMax = (0.0 - heightMm) / 2.0,
				FormulaText = "M = 0.5·q·c²"
			});
			double num39 = heightMm - 2.0 * flangeThicknessMm;
			double num40 = (flangeWidthMm - webThicknessMm) / 2.0;
			if (!input.HasWebStiffener || input.WebStiffenerCount <= 0)
			{
				double num41 = ((num39 <= 0.0) ? 0.5 : (num40 / num39));
				double num42 = FixedBaseCoefficientHelper.zZLxfzaeiW7(num41, out string_);
				double num43 = num42 * num22 * (num39 * num39);
				double num44 = Math.Sqrt(6.0 * num43 / (num8 * num11));
				if (!(num44 <= num38))
				{
					num38 = num44;
				}
				fixedBaseDesignResult2.Panels.Add(new FixedBasePlatePanelResult
				{
					PanelId = "Ô 2 (Bụng không sườn)",
					ShortCode = "Ô 2",
					TypeName = "Bụng không sườn (ngàm 3 cạnh)",
					PanelType = FixedBasePanelType.ThreeSides,
					DimA = Math.Round(num40, 1),
					DimD = Math.Round(num39, 1),
					Ratio = Math.Round(num41, 3),
					Alpha = Math.Round(num42, 4),
					StressSigma = Math.Round(num22, 3),
					MomentM = Math.Round(num43, 1),
					ThicknessReq = Math.Round(num44, 2),
					State = ((num44 > plateThicknessMm) ? FixedBaseCheckState.Fail : FixedBaseCheckState.Pass),
					XMin = webThicknessMm / 2.0,
					XMax = flangeWidthMm / 2.0,
					YMin = 0.0 - (heightMm / 2.0 - flangeThicknessMm),
					YMax = heightMm / 2.0 - flangeThicknessMm,
					FormulaText = "M = α₃·q·d² (Bảng E.2)"
				});
			}
			else
			{
				double num45 = num39 / (double)(input.WebStiffenerCount + 1);
				double num46 = num40;
				double num47 = ((num46 <= 0.0) ? 1.0 : (num45 / num46));
				double num48 = FixedBaseCoefficientHelper.zZLxfzaeiW7(num47, out string_);
				double num49 = num48 * num22 * (num46 * num46);
				double num50 = Math.Sqrt(6.0 * num49 / (num8 * num11));
				if (num50 > num38)
				{
					num38 = num50;
				}
				fixedBaseDesignResult2.Panels.Add(new FixedBasePlatePanelResult
				{
					PanelId = "Ô 2 (Bụng có sườn)",
					ShortCode = "Ô 2",
					TypeName = "Bụng có sườn (kê 3 cạnh)",
					PanelType = FixedBasePanelType.ThreeSides,
					DimA = Math.Round(num45, 1),
					DimD = Math.Round(num46, 1),
					Ratio = Math.Round(num47, 3),
					Alpha = Math.Round(num48, 4),
					StressSigma = Math.Round(num22, 3),
					MomentM = Math.Round(num49, 1),
					ThicknessReq = Math.Round(num50, 2),
					State = ((num50 > plateThicknessMm) ? FixedBaseCheckState.Fail : FixedBaseCheckState.Pass),
					XMin = webThicknessMm / 2.0,
					XMax = flangeWidthMm / 2.0,
					YMin = 0.0 - (heightMm / 2.0 - flangeThicknessMm),
					YMax = heightMm / 2.0 - flangeThicknessMm,
					FormulaText = "M = α₃·q·d² (Bảng E.2)"
				});
			}
			double num51 = (plateWidthMm - flangeWidthMm) / 2.0;
			if (!(num51 <= 0.0))
			{
				double num52 = 0.5 * num22 * (num51 * num51);
				double num53 = Math.Sqrt(6.0 * num52 / (num8 * num11));
				if (num53 > num38)
				{
					num38 = num53;
				}
				fixedBaseDesignResult2.Panels.Add(new FixedBasePlatePanelResult
				{
					PanelId = "Ô 3 (Công-xôn mép bên)",
					ShortCode = "Ô 3",
					TypeName = "Công-sôn mép bên ngoài cánh",
					PanelType = FixedBasePanelType.Cantilever,
					DimA = Math.Round(num51, 1),
					DimD = Math.Round(heightMm, 1),
					Ratio = 0.0,
					Alpha = 0.5,
					StressSigma = Math.Round(num22, 3),
					MomentM = Math.Round(num52, 1),
					ThicknessReq = Math.Round(num53, 2),
					State = ((num53 > plateThicknessMm) ? FixedBaseCheckState.Fail : FixedBaseCheckState.Pass),
					XMin = flangeWidthMm / 2.0,
					XMax = plateWidthMm / 2.0,
					YMin = (0.0 - heightMm) / 2.0,
					YMax = heightMm / 2.0,
					FormulaText = "M = 0.5·q·c²"
				});
			}
			foreach (FixedBasePlatePanelResult panel in fixedBaseDesignResult2.Panels)
			{
				panel.IsGoverning = Math.Abs(panel.ThicknessReq - num38) < 0.0001;
			}
			fixedBaseDesignResult2.MaxPlateThicknessReqMm = Math.Round(num38, 3);
			double boltAsaMm = input.BoltAsaMm2;
			double num54 = num10 * num21 * 1000.0 / num9;
			double num55 = ((boltAsaMm <= 0.0) ? 0.0 : (num54 / boltAsaMm));
			fixedBaseDesignResult2.BoltForces.Clear();
			for (int i = 0; i < input.TotalBoltCount; i++)
			{
				bool flag;
				double num56 = ((!(flag = i < input.BoltCountPerSide)) ? 0.0 : num21);
				double value = num6 / (double)Math.Max(1, input.TotalBoltCount);
				double num57 = ((boltAsaMm <= 0.0) ? 0.0 : (num10 * num56 * 1000.0 / (boltAsaMm * num9)));
				fixedBaseDesignResult2.BoltForces.Add(new FixedBaseBoltResult
				{
					BoltIndex = i + 1,
					CoordX = ((i % 2 == 0) ? ((0.0 - input.BoltSpacingTransverseMm) / 2.0) : (input.BoltSpacingTransverseMm / 2.0)),
					CoordY = (flag ? anchorGroupCentroidC : (0.0 - anchorGroupCentroidC)),
					TensionKn = Math.Round(num56, 3),
					ShearKn = Math.Round(value, 3),
					Ratio = Math.Round(num57, 4),
					State = ((num57 > 1.0) ? FixedBaseCheckState.Fail : FixedBaseCheckState.Pass)
				});
			}
			double num58 = 0.25;
			double num59 = ((axialKn <= 0.0) ? 0.0 : (num58 * axialKn));
			double num60 = ((num59 <= 0.0) ? 999.0 : (num6 / num59));
			fixedBaseDesignResult2.MaxShearRatio = Math.Round(num60, 4);
			FixedBaseCoefficientHelper.xcKxIHaubXL(input.WeldMethod, out var double_, out var double_2);
			double num61 = 0.55 * input.FwunMpa / 1.25;
			double num62 = 0.45 * input.FuMpa;
			double num63 = ((input.GammaCColumn <= 0.0) ? 1.0 : input.GammaCColumn);
			double num64 = Math.Max(50.0, heightMm - flangeThicknessMm);
			double num65 = Math.Max(0.0, num7 / (num64 / 1000.0) - axialKn / 2.0);
			double val3 = num7 / (num64 / 1000.0) + axialKn / 2.0;
			double num66 = ((!input.IsEndMilled) ? Math.Max(num65, val3) : num65);
			fixedBaseDesignResult2.MaxFlangeForceKn = Math.Round(num66, 3);
			double weldSizeFlangeMm = input.WeldSizeFlangeMm;
			double num67 = Math.Max(0.0, flangeWidthMm - 2.0 * weldSizeFlangeMm);
			double num68 = Math.Max(0.0, (flangeWidthMm - webThicknessMm) / 2.0 - 2.0 * weldSizeFlangeMm);
			double num69 = num67 + 2.0 * num68;
			double num70 = ((!(num69 <= 0.0)) ? (num66 * 1000.0 / (double_ * weldSizeFlangeMm * num69)) : 0.0);
			double num71 = ((!(num69 <= 0.0)) ? (num66 * 1000.0 / (double_2 * weldSizeFlangeMm * num69)) : 0.0);
			double num72 = Math.Max(num70 / (num61 * num63), num71 / (num62 * num63));
			double weldSizeWebMm = input.WeldSizeWebMm;
			double num73 = Math.Max(0.0, 2.0 * (heightMm - 2.0 * flangeThicknessMm - 2.0 * weldSizeWebMm));
			double num74 = ((num73 <= 0.0) ? 0.0 : (num6 * 1000.0 / (double_ * weldSizeWebMm * num73)));
			double num75 = num74 / (num61 * num63);
			fixedBaseDesignResult2.MaxWeldStressMpa = Math.Round(Math.Max(num70, num74), 3);
			double num76 = 0.0;
			if (input.HasFlangeStiffener && input.FlangeStiffenerCount > 0)
			{
				double flangeStiffenerWidthMm = input.FlangeStiffenerWidthMm;
				double flangeStiffenerHeightMm = input.FlangeStiffenerHeightMm;
				double flangeStiffenerThicknessMm = input.FlangeStiffenerThicknessMm;
				double num77 = num22 * (plateWidthMm / (double)input.FlangeStiffenerCount);
				double num78 = num77 * flangeStiffenerWidthMm;
				double num79 = 0.5 * num77 * flangeStiffenerWidthMm * flangeStiffenerWidthMm;
				double num80 = flangeStiffenerThicknessMm * flangeStiffenerHeightMm * flangeStiffenerHeightMm / 6.0;
				double num81 = flangeStiffenerThicknessMm * flangeStiffenerHeightMm;
				double num82 = ((num80 <= 0.0) ? 0.0 : (num79 / num80));
				double num83 = ((num81 <= 0.0) ? 0.0 : (num78 / num81));
				num76 = Math.Sqrt(num82 * num82 + 3.0 * num83 * num83) / (num8 * num11);
			}
			double num84 = 0.0;
			double num85 = 0.0;
			if (input.HasWebStiffener && input.WebStiffenerCount > 0)
			{
				double num86 = ((!(input.WebStiffenerWidthMm <= 0.0)) ? input.WebStiffenerWidthMm : ((flangeWidthMm - webThicknessMm) / 2.0));
				double num87 = ((!(input.WebStiffenerHeightMm <= 0.0)) ? input.WebStiffenerHeightMm : (heightMm - 2.0 * flangeThicknessMm));
				double num88 = ((input.WebStiffenerThicknessMm <= 0.0) ? 10.0 : input.WebStiffenerThicknessMm);
				double num89 = num22 * (num39 / (double)(input.WebStiffenerCount + 1));
				double num90 = num89 * num86;
				double num91 = 0.5 * num89 * num86 * num86;
				double num92 = num88 * num87 * num87 / 6.0;
				double num93 = num88 * num87;
				double num94 = ((num92 <= 0.0) ? 0.0 : (num91 / num92));
				double num95 = ((num93 <= 0.0) ? 0.0 : (num90 / num93));
				num85 = Math.Sqrt(num94 * num94 + 3.0 * num95 * num95);
				num84 = num85 / (num8 * num11);
			}
			fixedBaseDesignResult2.CheckItems.Clear();
			int num96 = 1;
			double num97 = num22 / num14;
			ObservableCollection<FixedBaseCheckItem> checkItems = fixedBaseDesignResult2.CheckItems;
			FixedBaseCheckItem fixedBaseCheckItem = new FixedBaseCheckItem();
			num96 = 2;
			fixedBaseCheckItem.Index = 1;
			fixedBaseCheckItem.Name = "Ép mặt bê tông móng ULS";
			fixedBaseCheckItem.Category = "Bê tông móng";
			fixedBaseCheckItem.Description = "Ứng suất nén mặt bệ móng bê tông dưới bản đế ULS";
			fixedBaseCheckItem.Formula = "σ_max ≤ q_d = min(R_b, ψ·R_b,loc)";
			fixedBaseCheckItem.Substitution = $"σ_max = {num22:F3} MPa ≤ q_d = {num14:F3} MPa (ψ = {input.PsiBearing:F2})";
			fixedBaseCheckItem.CalculatedValue = $"{num22:F3} MPa (x = {num18:F2} mm)";
			fixedBaseCheckItem.LimitValue = $"{num14:F3} MPa";
			fixedBaseCheckItem.Ratio = Math.Round(num97, 4);
			fixedBaseCheckItem.State = ((num97 > 1.0) ? FixedBaseCheckState.Fail : FixedBaseCheckState.Pass);
			fixedBaseCheckItem.StandardRef = "TCVN 5574:2018 Điều 8.1.5 & TCVN 5575:2024 Phụ lục L";
			FixedBaseCheckItem fixedBaseCheckItem2 = fixedBaseCheckItem;
			string note;
			if (fixedBaseDesignResult2.ContactState == FixedBaseContactState.PartialCompression)
			{
				note = "Tách bản (q_min < 0) -> Giải C-T phi tuyến";
			}
			else
			{
				note = ((fixedBaseDesignResult2.ContactState == FixedBaseContactState.FullCompression) ? "Nén toàn phần (không tách bản)" : "Nhổ chân cột");
			}
			fixedBaseCheckItem2.Note = note;
			checkItems.Add(fixedBaseCheckItem);
			double num98 = 0.59 * num16;
			double num99;
			FixedBaseCheckState state;
			string calculatedValue;
			string limitValue;
			string substitution;
			string note2;
			if (fixedBaseDesignResult2.ContactState == FixedBaseContactState.FullCompression)
			{
				num99 = num97;
				state = FixedBaseCheckState.Pass;
				calculatedValue = $"{num18:F0} mm (Nén toàn phần)";
				limitValue = "Thỏa mãn (T = 0 kN)";
				substitution = "Nén toàn phần: T = 0 kN (bu lông neo không chịu kéo) → Tự động thỏa mãn";
				note2 = "Nén toàn phần (T = 0, bu lông không chịu kéo) -> Thỏa mãn theo ứng suất nén móng";
			}
			else if (fixedBaseDesignResult2.ContactState == FixedBaseContactState.Uplift)
			{
				num99 = 0.0;
				state = FixedBaseCheckState.Pass;
				calculatedValue = "0.0 mm (Nhổ cột)";
				limitValue = "Thỏa mãn (x = 0)";
				substitution = "Nhổ chân cột (N <= 0) → Không phát sinh vùng nén bê tông";
				note2 = "Nhổ chân cột (N <= 0) -> Không có vùng nén bê tông";
			}
			else
			{
				num99 = ((num98 <= 0.0) ? 0.0 : (num18 / num98));
				state = ((num99 > 1.0) ? FixedBaseCheckState.Fail : FixedBaseCheckState.Pass);
				calculatedValue = $"{num18:F2} mm";
				limitValue = $"{num98:F2} mm";
				substitution = $"x = {num18:F1} mm ≤ [x] = {num98:F1} mm (ξ_R = 0.590, La = {num16:F1} mm)";
				note2 = $"L_a = {num16:F1} mm, ξ_R = 0.590 (Khống chế tránh phá hoại giòn bê tông)";
			}
			fixedBaseDesignResult2.CheckItems.Add(new FixedBaseCheckItem
			{
				Index = num96++,
				Name = "Khống chế chiều cao vùng nén móng",
				Category = "Bê tông móng",
				Description = "Khống chế chiều cao vùng nén x ≤ ξ_R · L_a (tránh phá hoại giòn bê tông)",
				Formula = "x ≤ [x] = ξ_R · L_a",
				Substitution = substitution,
				CalculatedValue = calculatedValue,
				LimitValue = limitValue,
				Ratio = Math.Round(num99, 4),
				State = state,
				StandardRef = "TCVN 5575:2024 Phụ lục L (Công thức L.5)",
				Note = note2
			});
			fixedBaseDesignResult2.CheckItems.Add(new FixedBaseCheckItem
			{
				Index = num96++,
				Name = "Khả năng chịu kéo bu lông neo",
				Category = "Bu lông neo",
				Description = "Cường độ bu lông neo chịu kéo (" + input.BoltSizeName + ")",
				Formula = "k_0 · P_max / (A_sa · f_ba) ≤ 1.0",
				Substitution = $"k0·P_max = {num10 * num21:F2} kN ≤ [Ptb] = {boltAsaMm * num9 / 1000.0:F2} kN (Asa,req = {num54:F1} mm²)",
				CalculatedValue = $"{num21:F3} kN/neo (A_sa,req = {num54:F2} mm²)",
				LimitValue = $"{boltAsaMm * num9 / (num10 * 1000.0):F2} kN (A_sa = {boltAsaMm:F0} mm²)",
				Ratio = Math.Round(num55, 4),
				State = ((num55 > 1.0) ? FixedBaseCheckState.Fail : FixedBaseCheckState.Pass),
				StandardRef = "TCVN 5575:2024 Điều 6.5 & Mục L.4.2",
				Note = $"f_ba = {num9:F1} MPa, k_0 = {num10:F2}"
			});
			double num100 = ((input.LoadNature != FixedBaseLoadNature.Dynamic) ? 0.75 : 1.1) * num21;
			fixedBaseDesignResult2.CheckItems.Add(new FixedBaseCheckItem
			{
				Index = num96++,
				Name = "Lực siết định mức bu lông neo",
				Category = "Bu lông neo",
				Description = "Lực siết định mức bu lông neo ban đầu trước khi truyền tải",
				Formula = "F_preload = 0.75·P (tĩnh) hoặc 1.10·P (động)",
				Substitution = $"F_preload = {num100:F2} kN ≤ 0.7·R_ba = {0.7 * boltAsaMm * num9 / 1000.0:F2} kN",
				CalculatedValue = $"{num100:F3} kN",
				LimitValue = $"{0.7 * boltAsaMm * num9 / 1000.0:F2} kN (0.7·R_ba)",
				Ratio = Math.Round(num100 * 1000.0 / (0.7 * boltAsaMm * num9), 4),
				State = FixedBaseCheckState.Pass,
				StandardRef = "TCVN 5575:2024 Mục L.4.1",
				Note = "Yêu cầu siết chặt đai ốc trước khi truyền tải trọng"
			});
			double num101 = ((input.AnchorType == FixedBaseAnchorType.LShaped) ? 25.0 : 15.0);
			double num102 = num101 * input.BoltDiameterMm;
			double num103 = ((input.EmbedmentDepthMm <= 0.0) ? 1.0 : (num102 / input.EmbedmentDepthMm));
			fixedBaseDesignResult2.CheckItems.Add(new FixedBaseCheckItem
			{
				Index = num96++,
				Name = "Chiều sâu chôn ngàm bu lông",
				Category = "Cấu tạo neo",
				Description = $"Chiều sâu chôn ngàm bu lông trong bê tông móng ({input.AnchorType})",
				Formula = "H_act ≥ H_0 = 25·d_b (chữ L) hoặc 15·d_b (bản neo)",
				Substitution = $"H_act = {input.EmbedmentDepthMm:F0} mm ≥ H_0 = {num102:F0} mm ({num101:F0}·d_b)",
				CalculatedValue = $"{input.EmbedmentDepthMm:F0} mm",
				LimitValue = $"≥ {num102:F0} mm",
				Ratio = Math.Round(num103, 4),
				State = ((num103 > 1.0) ? FixedBaseCheckState.Fail : FixedBaseCheckState.Pass),
				StandardRef = "TCVN 5575:2024 Bang L.1",
				Note = $"Loai {input.AnchorType}, d_b = {input.BoltDiameterMm} mm"
			});
			double num104 = num38 / plateThicknessMm * (num38 / plateThicknessMm);
			fixedBaseDesignResult2.CheckItems.Add(new FixedBaseCheckItem
			{
				Index = num96++,
				Name = "Chiều dày bản đế thép chịu uốn",
				Category = "Bản đế",
				Description = "Kiểm tra chiều dày bản đế thép chịu uốn (mô hình dải công-xôn & ô bản)",
				Formula = "M_max / M_Rd = (t_p,req / t_p)² ≤ 1.0",
				Substitution = $"t_p = {plateThicknessMm:F1} mm ≥ t_p,req = {num38:F2} mm (M_max = {num34:F1} N·mm/mm)",
				CalculatedValue = $"{plateThicknessMm:F1} mm (t_req = {num38:F2} mm)",
				LimitValue = $"≥ {num38:F2} mm (M_max = {num34:F1} Nmm/mm)",
				Ratio = Math.Round(num104, 4),
				State = ((num104 > 1.0) ? FixedBaseCheckState.Fail : FixedBaseCheckState.Pass),
				StandardRef = "TCVN 5575:2024 Điều 8.6 & Phụ lục E",
				Note = $"Tỷ số bề dày: {num38 / plateThicknessMm * 100.0:F2}%, Tỷ số mô-men: {num104 * 100.0:F2}%"
			});
			FixedBaseCheckState state2 = FixedBaseCheckState.Pass;
			string note3 = "Ma sát gối tựa tự chịu hoàn toàn";
			if (!(num60 <= 1.0))
			{
				if (!input.HasShearKey)
				{
					state2 = FixedBaseCheckState.Review;
					note3 = "V > V_friction! Cần bố trí chốt chống cắt hoặc tăng lực siết neo";
				}
				else
				{
					state2 = FixedBaseCheckState.Pass;
					note3 = "Chuyển tiếp lực cắt qua chốt chống cắt (Shear Key)";
				}
			}
			fixedBaseDesignResult2.CheckItems.Add(new FixedBaseCheckItem
			{
				Index = num96++,
				Name = "Khả năng chống trượt ngang chân cột",
				Category = "Chống trượt",
				Description = "Lực cắt ngang chân cột được truyền qua ma sát gối tựa và chốt cắt",
				Formula = "V ≤ V_friction = μ · N_min (μ = 0.25)",
				Substitution = $"V = {num6:F2} kN ≤ V_Rd = {num59:F2} kN (μ = 0.25)",
				CalculatedValue = $"{num6:F3} kN",
				LimitValue = $"{num59:F3} kN",
				Ratio = Math.Round(Math.Min(1.0, num60), 4),
				State = state2,
				StandardRef = "TCVN 5575:2024 Phụ lục L (Mục L.4.8)",
				Note = note3
			});
			fixedBaseDesignResult2.CheckItems.Add(new FixedBaseCheckItem
			{
				Index = num96++,
				Name = "Đường hàn cánh cột vào bản đế",
				Category = "Đường hàn",
				Description = "Ứng suất đường hàn liên kết bản cánh cột vào bản đế",
				Formula = "max(τ_wf / f_wf, τ_ws / f_ws) ≤ 1.0 (Điều 14.1.16)",
				Substitution = $"τ_w = {Math.Max(num70, num71):F2} MPa ≤ min(f_wf, f_ws) = {Math.Min(num61, num62):F2} MPa (hf = {weldSizeFlangeMm:F1} mm)",
				CalculatedValue = $"{Math.Max(num70, num71):F2} MPa (F_c = {num66:F2} kN)",
				LimitValue = $"{Math.Min(num61, num62):F2} MPa (hf = {weldSizeFlangeMm:F1} mm)",
				Ratio = Math.Round(num72, 4),
				State = ((num72 > 1.0) ? FixedBaseCheckState.Fail : FixedBaseCheckState.Pass),
				StandardRef = "TCVN 5575:2024 Điều 14.1.16 - 14.1.19",
				Note = (input.IsEndMilled ? "Đầu cột phay tì khít" : "Chịu đồng thời kéo và nén cực hạn Fc")
			});
			fixedBaseDesignResult2.CheckItems.Add(new FixedBaseCheckItem
			{
				Index = num96++,
				Name = "Đường hàn bụng cột vào bản đế",
				Category = "Đường hàn",
				Description = "Ứng suất đường hàn liên kết bản bụng cột chịu lực cắt",
				Formula = "τ_ww / f_wf ≤ 1.0 (Điều 14.1.16)",
				Substitution = $"τ_ww = {num74:F2} MPa ≤ f_wf = {num61:F2} MPa (hw = {weldSizeWebMm:F1} mm)",
				CalculatedValue = $"{num74:F2} MPa (V = {num6:F2} kN)",
				LimitValue = $"{num61:F2} MPa (hw = {weldSizeWebMm:F1} mm)",
				Ratio = Math.Round(num75, 4),
				State = ((num75 > 1.0) ? FixedBaseCheckState.Fail : FixedBaseCheckState.Pass),
				StandardRef = "TCVN 5575:2024 Điều 14.1.16",
				Note = $"L_w,bung = {num73:F1} mm"
			});
			if (input.HasWebStiffener && input.WebStiffenerCount > 0)
			{
				double value2 = ((input.WebStiffenerThicknessMm <= 0.0) ? 10.0 : input.WebStiffenerThicknessMm);
				fixedBaseDesignResult2.CheckItems.Add(new FixedBaseCheckItem
				{
					Index = num96++,
					Name = "Sườn gia cường bản bụng cột",
					Category = "Sườn tăng cứng",
					Description = "Ứng suất tương đương trong sườn bụng cột",
					Formula = "σ_eq = √(σ² + 3·τ²) ≤ f_yd · γ_c",
					Substitution = $"σ_eq = {num85:F2} MPa ≤ f_yd·γ_c = {num8 * num11:F2} MPa (ts = {value2:F0} mm)",
					CalculatedValue = $"{num85:F2} MPa",
					LimitValue = $"{num8 * num11:F2} MPa",
					Ratio = Math.Round(num84, 4),
					State = ((num84 > 1.0) ? FixedBaseCheckState.Fail : FixedBaseCheckState.Pass),
					StandardRef = "TCVN 5575:2024 Điều 8.2 & 14.1",
					Note = $"{input.WebStiffenerCount} sườn bụng, dày {value2:F0} mm"
				});
			}
			if (input.HasFlangeStiffener && input.FlangeStiffenerCount > 0)
			{
				fixedBaseDesignResult2.CheckItems.Add(new FixedBaseCheckItem
				{
					Index = num96++,
					Name = "Sườn gia cường cánh cột",
					Category = "Sườn tăng cứng",
					Description = "Ứng suất tương đương trong sườn cánh (Dầm đế)",
					Formula = "σ_eq = √(σ² + 3·τ²) ≤ f_yd · γ_c",
					Substitution = $"σ_eq = {num76 * num8 * num11:F2} MPa ≤ f_yd·γ_c = {num8 * num11:F2} MPa",
					CalculatedValue = $"{num76 * num8 * num11:F2} MPa",
					LimitValue = $"{num8 * num11:F2} MPa",
					Ratio = Math.Round(num76, 4),
					State = ((num76 > 1.0) ? FixedBaseCheckState.Fail : FixedBaseCheckState.Pass),
					StandardRef = "TCVN 5575:2024 Điều 8.2 & 14.1",
					Note = $"{input.FlangeStiffenerCount} sườn mỗi cánh, dày {input.FlangeStiffenerThicknessMm} mm"
				});
			}
			double num105 = (plateWidthMm - flangeWidthMm) / 2.0;
			double num106 = weldSizeFlangeMm + 15.0;
			double val4 = ((num105 <= 0.0) ? 999.0 : (num106 / num105));
			FixedBaseCheckState fixedBaseCheckState = ((num105 < num106) ? FixedBaseCheckState.Review : FixedBaseCheckState.Pass);
			fixedBaseDesignResult2.CheckItems.Add(new FixedBaseCheckItem
			{
				Index = num96++,
				Name = "Cấu tạo mép nhô bản đế",
				Category = "Cấu tạo",
				Description = "Khoảng nhô mép bản đế ngoài cánh cột để hàn",
				Formula = "c_side = (B_p - B_col)/2 ≥ h_wf + 15 mm",
				Substitution = $"c_side = {num105:F1} mm ≥ h_wf + 15 = {num106:F1} mm",
				CalculatedValue = $"{num105:F1} mm (B_p = {plateWidthMm:F0}, B_col = {flangeWidthMm:F0})",
				LimitValue = $"≥ {num106:F1} mm",
				Ratio = Math.Round(Math.Min(1.0, val4), 4),
				State = fixedBaseCheckState,
				StandardRef = "TCVN 5575:2024 Điều 14.1 & Hồ sơ kiểm toán 19 trang",
				Note = ((fixedBaseCheckState == FixedBaseCheckState.Pass) ? "Đủ không gian bố trí đường hàn góc" : "CẢNH BÁO: Mép bản đế hẹp, khó thi công mối hàn góc!")
			});
			foreach (FixedBaseCheckItem checkItem in fixedBaseDesignResult2.CheckItems)
			{
				checkItem.ComboName = force.ComboName;
			}
			double num107 = 0.0;
			bool flag2 = false;
			bool flag3 = false;
			foreach (FixedBaseCheckItem checkItem2 in fixedBaseDesignResult2.CheckItems)
			{
				if (((checkItem2.Category != "Cấu tạo neo" && checkItem2.Category != "Bu lông neo") || checkItem2.Formula.Contains("P_max")) && checkItem2.Ratio > num107 && checkItem2.Ratio < 100.0)
				{
					num107 = checkItem2.Ratio;
				}
				if (checkItem2.State == FixedBaseCheckState.Fail)
				{
					flag2 = true;
				}
				if (checkItem2.State == FixedBaseCheckState.Review)
				{
					flag3 = true;
				}
			}
			fixedBaseDesignResult2.OverallRatio = Math.Round(num107, 4);
			if (!flag2)
			{
				if (!flag3)
				{
					fixedBaseDesignResult2.OverallState = FixedBaseCheckState.Pass;
					fixedBaseDesignResult2.SummaryMessage = $"ĐẠT AN TOÀN (Tổ hợp {fixedBaseDesignResult2.GoverningComboName}: Tỷ số Max = {fixedBaseDesignResult2.OverallRatioPercentText})";
				}
				else
				{
					fixedBaseDesignResult2.OverallState = FixedBaseCheckState.Review;
					fixedBaseDesignResult2.SummaryMessage = $"CẦN LƯU Ý CẤU TẠO (Tổ hợp {fixedBaseDesignResult2.GoverningComboName}: Tỷ số Max = {fixedBaseDesignResult2.OverallRatioPercentText})";
				}
			}
			else
			{
				fixedBaseDesignResult2.OverallState = FixedBaseCheckState.Fail;
				fixedBaseDesignResult2.SummaryMessage = $"KHÔNG ĐẠT (Tổ hợp {fixedBaseDesignResult2.GoverningComboName}: Tỷ số Max = {fixedBaseDesignResult2.OverallRatioPercentText})";
			}
			fixedBaseDesignResult2.ExplanationSteps.Clear();
			foreach (FixedBaseCheckItem checkItem3 in fixedBaseDesignResult2.CheckItems)
			{
				fixedBaseDesignResult2.ExplanationSteps.Add(new FixedBaseExplanationStep
				{
					Index = checkItem3.Index,
					Title = checkItem3.Name,
					Clause = checkItem3.StandardRef,
					Formula = checkItem3.Formula,
					Substitution = checkItem3.Substitution,
					Evaluation = $"{checkItem3.CalculatedValue} (Giới hạn: {checkItem3.LimitValue}) → Tỷ số: {checkItem3.RatioPercentText}",
					Note = checkItem3.Note,
					State = checkItem3.State,
					StateBadgeText = checkItem3.StatusText
				});
			}
			fixedBaseDesignResult2.FullExplanationText = YAjxIm6HWSX(input, fixedBaseDesignResult2, force);
			return fixedBaseDesignResult2;
		}
		return fixedBaseDesignResult2;
	}

	public static FixedBaseComboResult J4UxIxkSuC7(FixedBaseDesignInput fixedBaseDesignInput_0, FixedBaseComboForce fixedBaseComboForce_0)
	{
		if (fixedBaseDesignInput_0 == null || fixedBaseComboForce_0 == null)
		{
			return null;
		}
		FixedBaseDesignResult fixedBaseDesignResult = Calculate(fixedBaseDesignInput_0, fixedBaseComboForce_0);
		FixedBaseComboResult fixedBaseComboResult = new FixedBaseComboResult
		{
			ColumnName = fixedBaseDesignInput_0.ColumnName,
			Story = fixedBaseDesignInput_0.Story,
			Location = "0.00",
			SectionText = $"H{fixedBaseDesignInput_0.HeightMm:0}x{fixedBaseDesignInput_0.FlangeWidthMm:0}x{fixedBaseDesignInput_0.WebThicknessMm:0}x{fixedBaseDesignInput_0.FlangeThicknessMm:0}",
			PlateText = $"{fixedBaseDesignInput_0.PlateLengthMm:0}x{fixedBaseDesignInput_0.PlateWidthMm:0}x{fixedBaseDesignInput_0.PlateThicknessMm:0}",
			ComboName = fixedBaseComboForce_0.ComboName,
			AxialKn = fixedBaseComboForce_0.AxialKn,
			ShearKn = fixedBaseComboForce_0.ResultantShearKn,
			MomentXKnm = fixedBaseComboForce_0.MomentXKnm,
			MaxRatio = fixedBaseDesignResult.OverallRatio,
			ContactText = ((fixedBaseDesignResult.ContactState == FixedBaseContactState.FullCompression) ? "Nén toàn phần" : ((fixedBaseDesignResult.ContactState != FixedBaseContactState.PartialCompression) ? "Nhổ cột" : "Tách bản"))
		};
		foreach (FixedBaseCheckItem checkItem in fixedBaseDesignResult.CheckItems)
		{
			if (checkItem.Formula.Contains("P_max") || checkItem.Name.Contains("bu lông neo"))
			{
				fixedBaseComboResult.BoltTensionKn = fixedBaseDesignResult.MaxBoltTensionKn;
				fixedBaseComboResult.BoltRatio = checkItem.Ratio;
			}
			else if (checkItem.Formula.Contains("σ_max") || checkItem.Formula.Contains("q_d") || checkItem.Name.Contains("Ép mặt"))
			{
				fixedBaseComboResult.BearingStressMpa = fixedBaseDesignResult.MaxBearingStressMpa;
				fixedBaseComboResult.BearingRatio = checkItem.Ratio;
			}
			else if (!checkItem.Formula.Contains("t_p,req") && !checkItem.Name.Contains("bản đế thép"))
			{
				if (checkItem.Formula.Contains("V_friction") || checkItem.Formula.Contains("V_u,cat") || checkItem.Name.Contains("trượt"))
				{
					fixedBaseComboResult.ShearRatio = checkItem.Ratio;
				}
				else if (checkItem.Name.Contains("Đường hàn cánh") || checkItem.Formula.Contains("L_w,canh"))
				{
					fixedBaseComboResult.FlangeWeldRatio = checkItem.Ratio;
				}
				else if (checkItem.Name.Contains("Đường hàn bụng") || checkItem.Formula.Contains("L_w,bung"))
				{
					fixedBaseComboResult.WebWeldRatio = checkItem.Ratio;
				}
			}
			else
			{
				fixedBaseComboResult.PlateRatio = checkItem.Ratio;
			}
		}
		return fixedBaseComboResult;
	}

	private static string YAjxIm6HWSX(FixedBaseDesignInput fixedBaseDesignInput_0, FixedBaseDesignResult fixedBaseDesignResult_0, FixedBaseComboForce fixedBaseComboForce_0)
	{
		StringBuilder stringBuilder;
		double num;
		double value;
		double num2;
		double value2;
		double value3;
		double value4;
		double value5;
		double num3;
		double num4;
		double limitBearingStressMpa;
		double neutralAxisXMm;
		double maxPlateThicknessReqMm;
		object obj;
		if (fixedBaseDesignInput_0 != null && fixedBaseDesignResult_0 != null && fixedBaseComboForce_0 != null)
		{
			stringBuilder = new StringBuilder();
			num = fixedBaseDesignInput_0.FyMpa / fixedBaseDesignInput_0.GammaM;
			value = 0.58 * num;
			num2 = 0.45 * fixedBaseDesignInput_0.AnchorFyMpa;
			value2 = 0.55 * fixedBaseDesignInput_0.FwunMpa / 1.25;
			value3 = 0.45 * fixedBaseDesignInput_0.FuMpa / 1.05;
			_ = (2.0 * fixedBaseDesignInput_0.FlangeWidthMm * fixedBaseDesignInput_0.FlangeThicknessMm + (fixedBaseDesignInput_0.HeightMm - 2.0 * fixedBaseDesignInput_0.FlangeThicknessMm) * fixedBaseDesignInput_0.WebThicknessMm) / 100.0;
			_ = fixedBaseDesignInput_0.PlateLengthMm * fixedBaseDesignInput_0.PlateWidthMm / 100.0;
			value4 = ((Math.Abs(fixedBaseComboForce_0.AxialKn) <= 0.0001) ? 0.0 : (fixedBaseComboForce_0.ResultantMomentKnm / Math.Abs(fixedBaseComboForce_0.AxialKn) * 1000.0));
			value5 = fixedBaseDesignInput_0.PlateLengthMm / 6.0;
			num3 = fixedBaseDesignInput_0.AnchorGroupCentroidC * 2.0;
			num4 = num2 * fixedBaseDesignInput_0.BoltAsaMm2 / 1000.0;
			limitBearingStressMpa = fixedBaseDesignResult_0.LimitBearingStressMpa;
			neutralAxisXMm = fixedBaseDesignResult_0.NeutralAxisXMm;
			maxPlateThicknessReqMm = fixedBaseDesignResult_0.MaxPlateThicknessReqMm;
			FixedBasePlatePanelResult? fixedBasePlatePanelResult = fixedBaseDesignResult_0.Panels.FirstOrDefault((FixedBasePlatePanelResult x) => x.IsGoverning);
			if (fixedBasePlatePanelResult != null)
			{
				obj = fixedBasePlatePanelResult.ShortCode;
				if (obj != null)
				{
					goto IL_019f;
				}
			}
			else
			{
				obj = null;
			}
			obj = "Ô 1A";
			goto IL_019f;
		}
		return string.Empty;
		IL_2443:
		object obj2;
		StringBuilder.AppendInterpolatedStringHandler handler;
		handler.AppendFormatted((string?)obj2);
		handler.AppendLiteral(" → ");
		FixedBaseCheckItem fixedBaseCheckItem;
		object obj3;
		if (fixedBaseCheckItem == null)
		{
			obj3 = null;
		}
		else
		{
			obj3 = fixedBaseCheckItem.StatusText;
			if (obj3 != null)
			{
				goto IL_2466;
			}
		}
		obj3 = "OK";
		goto IL_2466;
		IL_2aad:
		object obj4;
		handler.AppendFormatted((string?)obj4);
		handler.AppendLiteral(" → ");
		FixedBaseCheckItem fixedBaseCheckItem2;
		object obj5;
		if (fixedBaseCheckItem2 != null)
		{
			obj5 = fixedBaseCheckItem2.StatusText;
			if (obj5 != null)
			{
				goto IL_2ad9;
			}
		}
		else
		{
			obj5 = null;
		}
		obj5 = "OK";
		goto IL_2ad9;
		IL_20e0:
		object obj6;
		handler.AppendFormatted((string?)obj6);
		handler.AppendLiteral(" → ");
		FixedBaseCheckItem fixedBaseCheckItem3;
		object obj7;
		if (fixedBaseCheckItem3 != null)
		{
			obj7 = fixedBaseCheckItem3.StatusText;
			if (obj7 != null)
			{
				goto IL_2108;
			}
		}
		else
		{
			obj7 = null;
		}
		obj7 = "OK";
		goto IL_2108;
		IL_2466:
		handler.AppendFormatted((string?)obj3);
		StringBuilder stringBuilder2;
		stringBuilder2.AppendLine(ref handler);
		goto IL_1d42;
		IL_2026:
		object obj8;
		handler.AppendFormatted((string?)obj8);
		StringBuilder stringBuilder3;
		stringBuilder3.AppendLine(ref handler);
		stringBuilder.AppendLine("   - Công thức toán học kiểm toán bụng: τ_ww / f_wf ≤ 1.0 (TCVN 5575:2024 Điều 14.1.16)");
		StringBuilder stringBuilder4 = stringBuilder;
		StringBuilder stringBuilder5 = stringBuilder4;
		handler = new StringBuilder.AppendInterpolatedStringHandler(28, 1, stringBuilder4);
		handler.AppendLiteral("   - Diễn giải thế số bụng: ");
		object obj9;
		if (fixedBaseCheckItem3 != null)
		{
			obj9 = fixedBaseCheckItem3.Substitution;
			if (obj9 != null)
			{
				goto IL_20a7;
			}
		}
		else
		{
			obj9 = null;
		}
		object obj10;
		if (fixedBaseCheckItem3 != null)
		{
			obj10 = fixedBaseCheckItem3.CalculatedValue;
			if (obj10 != null)
			{
				goto IL_208d;
			}
		}
		else
		{
			obj10 = null;
		}
		obj10 = "—";
		goto IL_208d;
		IL_1d9a:
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("8. BƯỚC 8: KIỂM TRA ĐƯỜNG HÀN LIÊN KẾT CỘT VÀO BẢN ĐẾ VÀ SƯỜN");
		FixedBaseCheckItem fixedBaseCheckItem4 = fixedBaseDesignResult_0.CheckItems.FirstOrDefault((FixedBaseCheckItem x) => x.Name.Contains("Đường hàn cánh"));
		fixedBaseCheckItem3 = fixedBaseDesignResult_0.CheckItems.FirstOrDefault((FixedBaseCheckItem x) => x.Name.Contains("Đường hàn bụng"));
		stringBuilder4 = stringBuilder;
		StringBuilder stringBuilder6 = stringBuilder4;
		handler = new StringBuilder.AppendInterpolatedStringHandler(71, 3, stringBuilder4);
		handler.AppendLiteral("   - Mác que hàn sử dụng: ");
		handler.AppendFormatted(fixedBaseDesignInput_0.WeldRodName);
		handler.AppendLiteral(" (fwf = ");
		handler.AppendFormatted(value2, "F1");
		handler.AppendLiteral(" MPa, fws = ");
		handler.AppendFormatted(value3, "F1");
		handler.AppendLiteral(" MPa, βf = 0.7, βs = 1.0)");
		stringBuilder6.AppendLine(ref handler);
		stringBuilder4 = stringBuilder;
		StringBuilder stringBuilder7 = stringBuilder4;
		handler = new StringBuilder.AppendInterpolatedStringHandler(79, 2, stringBuilder4);
		handler.AppendLiteral("   - Đường hàn bản cánh cột: Chiều cao hf = ");
		handler.AppendFormatted(fixedBaseDesignInput_0.WeldSizeFlangeMm, "0");
		handler.AppendLiteral(" mm, Chiều dài tính toán Lw,c = ");
		handler.AppendFormatted(fixedBaseDesignInput_0.FlangeWidthMm * 2.0, "0");
		handler.AppendLiteral(" mm");
		stringBuilder7.AppendLine(ref handler);
		stringBuilder4 = stringBuilder;
		StringBuilder stringBuilder8 = stringBuilder4;
		handler = new StringBuilder.AppendInterpolatedStringHandler(79, 2, stringBuilder4);
		handler.AppendLiteral("   - Đường hàn bản bụng cột: Chiều cao hf = ");
		handler.AppendFormatted(fixedBaseDesignInput_0.WeldSizeWebMm, "0");
		handler.AppendLiteral(" mm, Chiều dài tính toán Lw,b = ");
		handler.AppendFormatted(fixedBaseDesignInput_0.HeightMm - 2.0 * fixedBaseDesignInput_0.FlangeThicknessMm, "0");
		handler.AppendLiteral(" mm");
		stringBuilder8.AppendLine(ref handler);
		stringBuilder.AppendLine("   - Công thức toán học kiểm toán cánh: max(τ_wf / f_wf, τ_ws / f_ws) ≤ 1.0 (TCVN 5575:2024 Điều 14.1.16 - 14.1.19)");
		stringBuilder4 = stringBuilder;
		StringBuilder stringBuilder9 = stringBuilder4;
		handler = new StringBuilder.AppendInterpolatedStringHandler(28, 1, stringBuilder4);
		handler.AppendLiteral("   - Diễn giải thế số cánh: ");
		object obj11;
		if (fixedBaseCheckItem4 != null)
		{
			obj11 = fixedBaseCheckItem4.Substitution;
			if (obj11 != null)
			{
				goto IL_1fc5;
			}
		}
		else
		{
			obj11 = null;
		}
		object obj12;
		if (fixedBaseCheckItem4 != null)
		{
			obj12 = fixedBaseCheckItem4.CalculatedValue;
			if (obj12 != null)
			{
				goto IL_1fa2;
			}
		}
		else
		{
			obj12 = null;
		}
		obj12 = "—";
		goto IL_1fa2;
		IL_1d42:
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("7. BƯỚC 7: KIỂM TRA SƯỜN GIA CƯỜNG BẢN CÁNH CỘT (FLANGE STIFFENER)");
		fixedBaseCheckItem2 = fixedBaseDesignResult_0.CheckItems.FirstOrDefault((FixedBaseCheckItem x) => x.Name.Contains("sườn") && x.Name.Contains("cánh"));
		if (!fixedBaseDesignInput_0.HasFlangeStiffener)
		{
			stringBuilder.AppendLine("   - Không bố trí sườn cánh cột.");
			goto IL_1d9a;
		}
		stringBuilder.AppendLine("   - Công thức toán học kiểm toán: σ_td ≤ f (TCVN 5575:2024 Điều 8.2)");
		stringBuilder4 = stringBuilder;
		StringBuilder stringBuilder10 = stringBuilder4;
		handler = new StringBuilder.AppendInterpolatedStringHandler(39, 2, stringBuilder4);
		handler.AppendLiteral("   - Diễn giải thế số: σ_td = ");
		object obj13;
		if (fixedBaseCheckItem2 == null)
		{
			obj13 = null;
		}
		else
		{
			obj13 = fixedBaseCheckItem2.CalculatedValue;
			if (obj13 != null)
			{
				goto IL_29b4;
			}
		}
		obj13 = "—";
		goto IL_29b4;
		IL_1ffe:
		object obj14;
		handler.AppendFormatted((string?)obj14);
		handler.AppendLiteral(" → ");
		if (fixedBaseCheckItem4 != null)
		{
			obj8 = fixedBaseCheckItem4.StatusText;
			if (obj8 != null)
			{
				goto IL_2026;
			}
		}
		else
		{
			obj8 = null;
		}
		obj8 = "OK";
		goto IL_2026;
		IL_1fc5:
		handler.AppendFormatted((string?)obj11);
		stringBuilder9.AppendLine(ref handler);
		stringBuilder4 = stringBuilder;
		stringBuilder3 = stringBuilder4;
		handler = new StringBuilder.AppendInterpolatedStringHandler(39, 2, stringBuilder4);
		handler.AppendLiteral("   - Kết quả kiểm tra cánh: Tỷ số = ");
		if (fixedBaseCheckItem4 == null)
		{
			obj14 = null;
		}
		else
		{
			obj14 = fixedBaseCheckItem4.RatioPercentText;
			if (obj14 != null)
			{
				goto IL_1ffe;
			}
		}
		obj14 = "—";
		goto IL_1ffe;
		IL_2108:
		handler.AppendFormatted((string?)obj7);
		StringBuilder stringBuilder11;
		stringBuilder11.AppendLine(ref handler);
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("--------------------------------------------------------------------------------------------------------");
		stringBuilder.AppendLine("IV. KẾT LUẬN & ĐÁNH GIÁ TỔNG THỂ LIÊN KẾT");
		stringBuilder.AppendLine("--------------------------------------------------------------------------------------------------------");
		stringBuilder4 = stringBuilder;
		StringBuilder stringBuilder12 = stringBuilder4;
		handler = new StringBuilder.AppendInterpolatedStringHandler(68, 1, stringBuilder4);
		handler.AppendLiteral("1. Đánh giá tổng quát: LIÊN KẾT CHÂN CỘT ĐẠT TIÊU CHUẨN THIẾT KẾ (");
		string text;
		handler.AppendFormatted(text.ToUpper());
		handler.AppendLiteral(").");
		stringBuilder12.AppendLine(ref handler);
		stringBuilder4 = stringBuilder;
		StringBuilder stringBuilder13 = stringBuilder4;
		handler = new StringBuilder.AppendInterpolatedStringHandler(90, 2, stringBuilder4);
		handler.AppendLiteral("2. Hệ số an toàn nguy hiểm nhất (Governing Check): Tỷ số ứng suất max = ");
		handler.AppendFormatted(fixedBaseDesignResult_0.OverallRatio * 100.0, "F2");
		handler.AppendLiteral("% tại hạng mục \"");
		string value6;
		handler.AppendFormatted(value6);
		handler.AppendLiteral("\".");
		stringBuilder13.AppendLine(ref handler);
		stringBuilder.AppendLine("3. Khuyến nghị thi công:");
		stringBuilder.AppendLine("   - Vệ sinh sạch sẽ bề mặt móng bê tông và làm nhám trước khi lắp dựng bản đế.");
		stringBuilder4 = stringBuilder;
		StringBuilder stringBuilder14 = stringBuilder4;
		handler = new StringBuilder.AppendInterpolatedStringHandler(94, 1, stringBuilder4);
		handler.AppendLiteral("   - Đổ vữa không co ngót (Non-shrink grout) mác cao chiều dày ");
		handler.AppendFormatted(fixedBaseDesignInput_0.GroutThicknessMm, "0");
		handler.AppendLiteral(" mm chèn kín khoang đáy bản đế.");
		stringBuilder14.AppendLine(ref handler);
		stringBuilder4 = stringBuilder;
		StringBuilder stringBuilder15 = stringBuilder4;
		handler = new StringBuilder.AppendInterpolatedStringHandler(70, 1, stringBuilder4);
		handler.AppendLiteral("   - Siết chặt bu lông neo theo lực siết tiêu chuẩn định mức P0 = ");
		handler.AppendFormatted(0.75 * num4, "F2");
		handler.AppendLiteral(" kN.");
		stringBuilder15.AppendLine(ref handler);
		stringBuilder.AppendLine("========================================================================================================");
		return stringBuilder.ToString();
		IL_231a:
		object obj15;
		handler.AppendFormatted((string?)obj15);
		StringBuilder stringBuilder16;
		stringBuilder16.AppendLine(ref handler);
		stringBuilder4 = stringBuilder;
		StringBuilder stringBuilder17 = stringBuilder4;
		handler = new StringBuilder.AppendInterpolatedStringHandler(80, 3, stringBuilder4);
		handler.AppendLiteral("   - Kích thước sườn bụng: Chiều dày ts = ");
		handler.AppendFormatted(fixedBaseDesignInput_0.WebStiffenerThicknessMm, "0");
		handler.AppendLiteral(" mm, Chiều cao hs = ");
		handler.AppendFormatted(fixedBaseDesignInput_0.WebStiffenerHeightMm, "0");
		handler.AppendLiteral(" mm, Rộng bs = ");
		handler.AppendFormatted(fixedBaseDesignInput_0.WebStiffenerWidthMm, "0");
		handler.AppendLiteral(" mm");
		stringBuilder17.AppendLine(ref handler);
		stringBuilder4 = stringBuilder;
		StringBuilder stringBuilder18 = stringBuilder4;
		handler = new StringBuilder.AppendInterpolatedStringHandler(56, 2, stringBuilder4);
		handler.AppendLiteral("   - Điều kiện cấu tạo: ts = ");
		handler.AppendFormatted(fixedBaseDesignInput_0.WebStiffenerThicknessMm, "0");
		handler.AppendLiteral(" mm >= 0.5 * tw = ");
		handler.AppendFormatted(0.5 * fixedBaseDesignInput_0.WebThicknessMm, "F1");
		handler.AppendLiteral(" mm → ĐẠT");
		stringBuilder18.AppendLine(ref handler);
		stringBuilder4 = stringBuilder;
		stringBuilder2 = stringBuilder4;
		handler = new StringBuilder.AppendInterpolatedStringHandler(34, 2, stringBuilder4);
		handler.AppendLiteral("   - Kết quả kiểm tra: Tỷ số = ");
		if (fixedBaseCheckItem == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = fixedBaseCheckItem.RatioPercentText;
			if (obj2 != null)
			{
				goto IL_2443;
			}
		}
		obj2 = "—";
		goto IL_2443;
		IL_1fc0:
		object obj16;
		obj11 = "τ_w = " + (string?)obj12 + " ≤ " + (string?)obj16;
		goto IL_1fc5;
		IL_019f:
		string value7 = (string)obj;
		FixedBaseCheckItem? fixedBaseCheckItem5 = fixedBaseDesignResult_0.CheckItems.OrderByDescending((FixedBaseCheckItem x) => x.Ratio).FirstOrDefault();
		object obj17;
		if (fixedBaseCheckItem5 != null)
		{
			obj17 = fixedBaseCheckItem5.Name;
			if (obj17 != null)
			{
				goto IL_01e5;
			}
		}
		else
		{
			obj17 = null;
		}
		obj17 = "Ép mặt bê tông móng ULS";
		goto IL_01e5;
		IL_22ee:
		object obj18;
		handler.AppendFormatted((string?)obj18);
		handler.AppendLiteral(" ≤ [σ] = ");
		if (fixedBaseCheckItem != null)
		{
			obj15 = fixedBaseCheckItem.LimitValue;
			if (obj15 != null)
			{
				goto IL_231a;
			}
		}
		else
		{
			obj15 = null;
		}
		obj15 = "—";
		goto IL_231a;
		IL_20a7:
		handler.AppendFormatted((string?)obj9);
		stringBuilder5.AppendLine(ref handler);
		stringBuilder4 = stringBuilder;
		stringBuilder11 = stringBuilder4;
		handler = new StringBuilder.AppendInterpolatedStringHandler(39, 2, stringBuilder4);
		handler.AppendLiteral("   - Kết quả kiểm tra bụng: Tỷ số = ");
		if (fixedBaseCheckItem3 == null)
		{
			obj6 = null;
		}
		else
		{
			obj6 = fixedBaseCheckItem3.RatioPercentText;
			if (obj6 != null)
			{
				goto IL_20e0;
			}
		}
		obj6 = "—";
		goto IL_20e0;
		IL_29b4:
		handler.AppendFormatted((string?)obj13);
		handler.AppendLiteral(" ≤ [f] = ");
		object obj19;
		if (fixedBaseCheckItem2 == null)
		{
			obj19 = null;
		}
		else
		{
			obj19 = fixedBaseCheckItem2.LimitValue;
			if (obj19 != null)
			{
				goto IL_29d7;
			}
		}
		obj19 = "—";
		goto IL_29d7;
		IL_2ad9:
		handler.AppendFormatted((string?)obj5);
		handler.AppendLiteral(".");
		StringBuilder stringBuilder19;
		stringBuilder19.AppendLine(ref handler);
		goto IL_1d9a;
		IL_29d7:
		handler.AppendFormatted((string?)obj19);
		stringBuilder10.AppendLine(ref handler);
		stringBuilder4 = stringBuilder;
		StringBuilder stringBuilder20 = stringBuilder4;
		handler = new StringBuilder.AppendInterpolatedStringHandler(82, 4, stringBuilder4);
		handler.AppendLiteral("   - Bố trí: ");
		handler.AppendFormatted(fixedBaseDesignInput_0.FlangeStiffenerCount);
		handler.AppendLiteral(" sườn trên mỗi bản cánh cột. Kích thước: ts = ");
		handler.AppendFormatted(fixedBaseDesignInput_0.FlangeStiffenerThicknessMm, "0");
		handler.AppendLiteral(" mm, bs = ");
		handler.AppendFormatted(fixedBaseDesignInput_0.FlangeStiffenerWidthMm, "0");
		handler.AppendLiteral(" mm, hs = ");
		handler.AppendFormatted(fixedBaseDesignInput_0.FlangeStiffenerHeightMm, "0");
		handler.AppendLiteral(" mm");
		stringBuilder20.AppendLine(ref handler);
		stringBuilder4 = stringBuilder;
		stringBuilder19 = stringBuilder4;
		handler = new StringBuilder.AppendInterpolatedStringHandler(35, 2, stringBuilder4);
		handler.AppendLiteral("   - Kết quả kiểm tra: Tỷ số = ");
		if (fixedBaseCheckItem2 == null)
		{
			obj4 = null;
		}
		else
		{
			obj4 = fixedBaseCheckItem2.RatioPercentText;
			if (obj4 != null)
			{
				goto IL_2aad;
			}
		}
		obj4 = "—";
		goto IL_2aad;
		IL_01e5:
		value6 = (string)obj17;
		text = ((fixedBaseDesignResult_0.OverallState != FixedBaseCheckState.Pass) ? "KHÔNG ĐẠT" : "ĐẠT");
		stringBuilder.AppendLine("========================================================================================================");
		stringBuilder4 = stringBuilder;
		StringBuilder stringBuilder21 = stringBuilder4;
		handler = new StringBuilder.AppendInterpolatedStringHandler(86, 1, stringBuilder4);
		handler.AppendLiteral("                 THIẾT KẾ LIÊN KẾT CHÂN CỘT H THEO TCVN 5575:2024 - ");
		handler.AppendFormatted(fixedBaseDesignInput_0.ColumnName);
		handler.AppendLiteral("                  ");
		stringBuilder21.AppendLine(ref handler);
		stringBuilder.AppendLine("========================================================================================================");
		stringBuilder4 = stringBuilder;
		StringBuilder stringBuilder22 = stringBuilder4;
		handler = new StringBuilder.AppendInterpolatedStringHandler(58, 3, stringBuilder4);
		handler.AppendLiteral("Dự án: HtStructural | Cấu kiện: Cột ");
		handler.AppendFormatted(fixedBaseDesignInput_0.ColumnName);
		handler.AppendLiteral(" - Tầng: ");
		handler.AppendFormatted(fixedBaseDesignInput_0.Story);
		handler.AppendLiteral(" | Ngày lập: ");
		handler.AppendFormatted(DateTime.Now, "dd/MM/yyyy");
		stringBuilder22.AppendLine(ref handler);
		stringBuilder4 = stringBuilder;
		StringBuilder stringBuilder23 = stringBuilder4;
		handler = new StringBuilder.AppendInterpolatedStringHandler(77, 4, stringBuilder4);
		handler.AppendLiteral("Tổ hợp kiểm tra tính toán: ");
		handler.AppendFormatted(fixedBaseComboForce_0.ComboName);
		handler.AppendLiteral(" (Lực dọc: N = ");
		handler.AppendFormatted(fixedBaseComboForce_0.AxialKn, "F2");
		handler.AppendLiteral(" kN | Cắt: V = ");
		handler.AppendFormatted(fixedBaseComboForce_0.ResultantShearKn, "F2");
		handler.AppendLiteral(" kN | Uốn: M = ");
		handler.AppendFormatted(fixedBaseComboForce_0.ResultantMomentKnm, "F2");
		handler.AppendLiteral(" kNm)");
		stringBuilder23.AppendLine(ref handler);
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("--------------------------------------------------------------------------------------------------------");
		stringBuilder.AppendLine("A. THÔNG TIN THIẾT KẾ");
		stringBuilder.AppendLine("--------------------------------------------------------------------------------------------------------");
		stringBuilder.AppendLine("1. Vật liệu:");
		stringBuilder.AppendLine("   1.1 Bu lông neo:");
		stringBuilder4 = stringBuilder;
		StringBuilder stringBuilder24 = stringBuilder4;
		handler = new StringBuilder.AppendInterpolatedStringHandler(38, 2, stringBuilder4);
		handler.AppendLiteral("       - Loại bu lông: ");
		handler.AppendFormatted((fixedBaseDesignInput_0.AnchorType != FixedBaseAnchorType.LShaped) ? "Bản neo (Tấm đệm neo)" : "Chữ L (Móc uốn)");
		handler.AppendLiteral(" | Cấp độ bền: ");
		handler.AppendFormatted(fixedBaseDesignInput_0.AnchorSteelName);
		stringBuilder24.AppendLine(ref handler);
		stringBuilder4 = stringBuilder;
		StringBuilder stringBuilder25 = stringBuilder4;
		handler = new StringBuilder.AppendInterpolatedStringHandler(103, 2, stringBuilder4);
		handler.AppendLiteral("       - Giới hạn chảy: fy = ");
		handler.AppendFormatted(fixedBaseDesignInput_0.AnchorFyMpa, "0");
		handler.AppendLiteral(" MPa | Cường độ tính toán: fba = ");
		handler.AppendFormatted(num2, "F1");
		handler.AppendLiteral(" MPa | Hệ số điều kiện làm việc: m = 0.80");
		stringBuilder25.AppendLine(ref handler);
		stringBuilder.AppendLine("   1.2 Thép tấm:");
		stringBuilder4 = stringBuilder;
		StringBuilder stringBuilder26 = stringBuilder4;
		handler = new StringBuilder.AppendInterpolatedStringHandler(73, 5, stringBuilder4);
		handler.AppendLiteral("       - Bản đế, sườn đế: ");
		handler.AppendFormatted(fixedBaseDesignInput_0.MaterialPresetName);
		handler.AppendLiteral(" | fy = ");
		handler.AppendFormatted(fixedBaseDesignInput_0.FyMpa, "0");
		handler.AppendLiteral(" MPa | fu = ");
		handler.AppendFormatted(fixedBaseDesignInput_0.FuMpa, "0");
		handler.AppendLiteral(" MPa | f = ");
		handler.AppendFormatted(num, "F1");
		handler.AppendLiteral(" MPa | fv = ");
		handler.AppendFormatted(value, "F1");
		handler.AppendLiteral(" MPa");
		stringBuilder26.AppendLine(ref handler);
		stringBuilder.AppendLine("   1.3 Đường hàn:");
		stringBuilder4 = stringBuilder;
		StringBuilder stringBuilder27 = stringBuilder4;
		handler = new StringBuilder.AppendInterpolatedStringHandler(91, 4, stringBuilder4);
		handler.AppendLiteral("       - Que hàn: ");
		handler.AppendFormatted(fixedBaseDesignInput_0.WeldRodName);
		handler.AppendLiteral(" | fwun = ");
		handler.AppendFormatted(fixedBaseDesignInput_0.FwunMpa, "0");
		handler.AppendLiteral(" MPa | fwf = ");
		handler.AppendFormatted(value2, "F1");
		handler.AppendLiteral(" MPa | fws = ");
		handler.AppendFormatted(value3, "F1");
		handler.AppendLiteral(" MPa | βf = 0.7 | βs = 1.0 | γc = 1.0");
		stringBuilder27.AppendLine(ref handler);
		stringBuilder.AppendLine("   1.4 Bê tông móng:");
		stringBuilder4 = stringBuilder;
		StringBuilder stringBuilder28 = stringBuilder4;
		handler = new StringBuilder.AppendInterpolatedStringHandler(86, 5, stringBuilder4);
		handler.AppendLiteral("       - Cấp độ bền: ");
		handler.AppendFormatted(fixedBaseDesignInput_0.ConcreteName);
		handler.AppendLiteral(" | Rb = ");
		handler.AppendFormatted(fixedBaseDesignInput_0.RbMpa, "F1");
		handler.AppendLiteral(" MPa | Rbt = ");
		handler.AppendFormatted(fixedBaseDesignInput_0.RbtMpa, "F2");
		handler.AppendLiteral(" MPa | Rb,loc = ");
		handler.AppendFormatted(limitBearingStressMpa, "F2");
		handler.AppendLiteral(" MPa (Hệ số tăng cường ψ = ");
		handler.AppendFormatted(fixedBaseDesignInput_0.PsiBearing, "F2");
		handler.AppendLiteral(")");
		stringBuilder28.AppendLine(ref handler);
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("2. Tiết diện:");
		stringBuilder.AppendLine("   2.1 Chân cột:");
		stringBuilder4 = stringBuilder;
		StringBuilder stringBuilder29 = stringBuilder4;
		handler = new StringBuilder.AppendInterpolatedStringHandler(61, 8, stringBuilder4);
		handler.AppendLiteral("       - Thép H ");
		handler.AppendFormatted(fixedBaseDesignInput_0.HeightMm, "0");
		handler.AppendLiteral("x");
		handler.AppendFormatted(fixedBaseDesignInput_0.FlangeWidthMm, "0");
		handler.AppendLiteral("x");
		handler.AppendFormatted(fixedBaseDesignInput_0.WebThicknessMm, "0");
		handler.AppendLiteral("x");
		handler.AppendFormatted(fixedBaseDesignInput_0.FlangeThicknessMm, "0");
		handler.AppendLiteral(" mm (h = ");
		handler.AppendFormatted(fixedBaseDesignInput_0.HeightMm, "0");
		handler.AppendLiteral(" mm, b = ");
		handler.AppendFormatted(fixedBaseDesignInput_0.FlangeWidthMm, "0");
		handler.AppendLiteral(" mm, tw = ");
		handler.AppendFormatted(fixedBaseDesignInput_0.WebThicknessMm, "0");
		handler.AppendLiteral(" mm, tf = ");
		handler.AppendFormatted(fixedBaseDesignInput_0.FlangeThicknessMm, "0");
		handler.AppendLiteral(" mm)");
		stringBuilder29.AppendLine(ref handler);
		stringBuilder.AppendLine("   2.2 Bản đế & sườn đế:");
		stringBuilder4 = stringBuilder;
		StringBuilder stringBuilder30 = stringBuilder4;
		handler = new StringBuilder.AppendInterpolatedStringHandler(122, 5, stringBuilder4);
		handler.AppendLiteral("       - Bu lông neo: Đường kính d = ");
		handler.AppendFormatted(fixedBaseDesignInput_0.BoltDiameterMm, "0");
		handler.AppendLiteral(" mm | Asa = ");
		handler.AppendFormatted(fixedBaseDesignInput_0.BoltAsaMm2, "0");
		handler.AppendLiteral(" mm² | Số bu lông phương bản cánh: nx = ");
		handler.AppendFormatted(fixedBaseDesignInput_0.BoltCountPerSide);
		handler.AppendLiteral(" | Phương bụng: ny = ");
		handler.AppendFormatted(fixedBaseDesignInput_0.BoltRowCountPerSide);
		handler.AppendLiteral(" | Tổng n = ");
		handler.AppendFormatted(fixedBaseDesignInput_0.TotalBoltCount);
		stringBuilder30.AppendLine(ref handler);
		stringBuilder4 = stringBuilder;
		StringBuilder stringBuilder31 = stringBuilder4;
		handler = new StringBuilder.AppendInterpolatedStringHandler(78, 3, stringBuilder4);
		handler.AppendLiteral("       - Bản đế: Chiều dài L = ");
		handler.AppendFormatted(fixedBaseDesignInput_0.PlateLengthMm, "0");
		handler.AppendLiteral(" mm | Chiều rộng B = ");
		handler.AppendFormatted(fixedBaseDesignInput_0.PlateWidthMm, "0");
		handler.AppendLiteral(" mm | Chiều dày t_pl = ");
		handler.AppendFormatted(fixedBaseDesignInput_0.PlateThicknessMm, "0");
		handler.AppendLiteral(" mm");
		stringBuilder31.AppendLine(ref handler);
		stringBuilder4 = stringBuilder;
		StringBuilder stringBuilder32 = stringBuilder4;
		handler = new StringBuilder.AppendInterpolatedStringHandler(74, 3, stringBuilder4);
		handler.AppendLiteral("       - Bố trí bu lông: Hàng 1 = ");
		handler.AppendFormatted(fixedBaseDesignInput_0.BoltRow1OffsetMm, "0");
		handler.AppendLiteral(" mm | Hàng 2 = ");
		handler.AppendFormatted(fixedBaseDesignInput_0.BoltRow2OffsetMm, "0");
		handler.AppendLiteral(" mm | Bước ngang sx = ");
		handler.AppendFormatted(fixedBaseDesignInput_0.BoltSpacingTransverseMm, "0");
		handler.AppendLiteral(" mm");
		stringBuilder32.AppendLine(ref handler);
		stringBuilder4 = stringBuilder;
		StringBuilder stringBuilder33 = stringBuilder4;
		handler = new StringBuilder.AppendInterpolatedStringHandler(85, 2, stringBuilder4);
		handler.AppendLiteral("       - Chiều cao đường hàn bản đế vào cánh cột: hwf = ");
		handler.AppendFormatted(fixedBaseDesignInput_0.WeldSizeFlangeMm, "0");
		handler.AppendLiteral(" mm | Vào bụng cột: hww = ");
		handler.AppendFormatted(fixedBaseDesignInput_0.WeldSizeWebMm, "0");
		handler.AppendLiteral(" mm");
		stringBuilder33.AppendLine(ref handler);
		stringBuilder4 = stringBuilder;
		StringBuilder stringBuilder34 = stringBuilder4;
		handler = new StringBuilder.AppendInterpolatedStringHandler(24, 1, stringBuilder4);
		handler.AppendLiteral("       - Sườn bản bụng: ");
		handler.AppendFormatted((!fixedBaseDesignInput_0.HasWebStiffener) ? "Không bố trí" : $"Dày {fixedBaseDesignInput_0.WebStiffenerThicknessMm:0} mm, cao {fixedBaseDesignInput_0.WebStiffenerHeightMm:0} mm, rộng {fixedBaseDesignInput_0.WebStiffenerWidthMm:0} mm");
		stringBuilder34.AppendLine(ref handler);
		stringBuilder4 = stringBuilder;
		StringBuilder stringBuilder35 = stringBuilder4;
		handler = new StringBuilder.AppendInterpolatedStringHandler(24, 1, stringBuilder4);
		handler.AppendLiteral("       - Sườn bản cánh: ");
		handler.AppendFormatted((!fixedBaseDesignInput_0.HasFlangeStiffener) ? "Không bố trí" : $"{fixedBaseDesignInput_0.FlangeStiffenerCount} sườn/cánh, dày {fixedBaseDesignInput_0.FlangeStiffenerThicknessMm:0} mm, rộng {fixedBaseDesignInput_0.FlangeStiffenerWidthMm:0} mm, cao {fixedBaseDesignInput_0.FlangeStiffenerHeightMm:0} mm, hw = {fixedBaseDesignInput_0.FlangeStiffenerWeldSizeMm:0} mm");
		stringBuilder35.AppendLine(ref handler);
		stringBuilder4 = stringBuilder;
		StringBuilder stringBuilder36 = stringBuilder4;
		handler = new StringBuilder.AppendInterpolatedStringHandler(25, 1, stringBuilder4);
		handler.AppendLiteral("       - Then chống cắt: ");
		handler.AppendFormatted((!fixedBaseDesignInput_0.HasShearKey) ? "Không sử dụng" : $"Bản thép {fixedBaseDesignInput_0.ShearKeyWidthMm:0}x{fixedBaseDesignInput_0.ShearKeyThicknessMm:0}x{fixedBaseDesignInput_0.ShearKeyDepthMm:0} mm");
		stringBuilder36.AppendLine(ref handler);
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("3. Nội lực ULS:");
		stringBuilder4 = stringBuilder;
		StringBuilder stringBuilder37 = stringBuilder4;
		handler = new StringBuilder.AppendInterpolatedStringHandler(61, 4, stringBuilder4);
		handler.AppendLiteral("   - Lực dọc: N = ");
		handler.AppendFormatted(fixedBaseComboForce_0.AxialKn, "F2");
		handler.AppendLiteral(" kN (");
		handler.AppendFormatted(fixedBaseComboForce_0.IsUplift ? "Nhổ kéo cột" : "Nén dọc trục");
		handler.AppendLiteral(") | Lực cắt: V = ");
		handler.AppendFormatted(fixedBaseComboForce_0.ResultantShearKn, "F2");
		handler.AppendLiteral(" kN | Momen: M = ");
		handler.AppendFormatted(fixedBaseComboForce_0.ResultantMomentKnm, "F2");
		handler.AppendLiteral(" kNm");
		stringBuilder37.AppendLine(ref handler);
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("--------------------------------------------------------------------------------------------------------");
		stringBuilder.AppendLine("----------------------------------------------------------------------------------------------------------------------------------------------------------------");
		stringBuilder.AppendLine("B. BẢNG TỔNG HỢP ĐỐI SOÁT KIỂM TOÁN VÀ CÔNG THỨC TOÁN HỌC (TCVN 5575:2024 / TCVN 2737:2023)");
		stringBuilder.AppendLine("----------------------------------------------------------------------------------------------------------------------------------------------------------------");
		stringBuilder.AppendLine(string.Format("{0,-4} | {1,-34} | {2,-38} | {3,-42} | {4,-10} | {5,-6} | {6,-15}", "STT", "Hạng mục kiểm tra", "Công thức toán học", "Diễn giải thế số", "Tỷ số (%)", "Đ.Giá", "Tiêu chuẩn"));
		stringBuilder.AppendLine("----------------------------------------------------------------------------------------------------------------------------------------------------------------");
		double num5 = 0.3;
		double num6 = Math.Max(0.0, fixedBaseComboForce_0.AxialKn * num5);
		double num7 = ((!fixedBaseDesignInput_0.HasShearKey) ? 0.0 : Math.Round(fixedBaseDesignInput_0.ShearKeyWidthMm * fixedBaseDesignInput_0.ShearKeyDepthMm * limitBearingStressMpa * 0.8 / 1000.0, 2));
		double num8 = Math.Round((double)fixedBaseDesignInput_0.TotalBoltCount * 0.2 * num2 * fixedBaseDesignInput_0.BoltAsaMm2 / 1000.0, 2);
		double num9 = num6 + ((!fixedBaseDesignInput_0.HasShearKey) ? num8 : num7);
		double num10;
		if (fixedBaseDesignResult_0.ContactState == FixedBaseContactState.PartialCompression)
		{
			num10 = fixedBaseDesignResult_0.MaxBoltTensionKn / (double)Math.Max(1, fixedBaseDesignInput_0.BoltCountPerSide);
		}
		else
		{
			num10 = ((fixedBaseDesignResult_0.ContactState != FixedBaseContactState.Uplift) ? 0.0 : (fixedBaseDesignResult_0.MaxBoltTensionKn / (double)Math.Max(1, fixedBaseDesignInput_0.TotalBoltCount)));
		}
		double num11 = FixedBaseCoefficientHelper.hfqxIUBZYCu(fixedBaseDesignInput_0.LoadNature);
		int num12 = 1;
		foreach (FixedBaseCheckItem checkItem in fixedBaseDesignResult_0.CheckItems)
		{
			string text2 = checkItem.Name ?? "";
			if (text2.Length > 34)
			{
				text2 = text2.Substring(0, 31) + "...";
			}
			string text3 = checkItem.Formula ?? "—";
			if (text3.Length > 38)
			{
				text3 = text3.Substring(0, 35) + "...";
			}
			string text4 = checkItem.Substitution ?? "—";
			if (text4.Length > 42)
			{
				text4 = text4.Substring(0, 39) + "...";
			}
			double num13 = checkItem.Ratio * 100.0;
			string text5 = checkItem.StatusText ?? "OK";
			string text6 = checkItem.StandardRef ?? "TCVN 5575:2024";
			if (text6.Length > 15)
			{
				text6 = text6.Substring(0, 13) + "..";
			}
			stringBuilder.AppendLine($"{num12++,-4} | {text2,-34} | {text3,-38} | {text4,-42} | {num13,9:F2}% | {text5,-6} | {text6,-15}");
		}
		stringBuilder.AppendLine("----------------------------------------------------------------------------------------------------------------------------------------------------------------");
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("--------------------------------------------------------------------------------------------------------");
		stringBuilder.AppendLine("C. PHỤ LỤC TÍNH TOÁN CHI TIẾT THEO TCVN 5575:2024");
		stringBuilder.AppendLine("--------------------------------------------------------------------------------------------------------");
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("1. BƯỚC 1: TÍNH TOÁN VÀ KIỂM TRA BU LÔNG NEO (ANCHOR BOLTS)");
		stringBuilder.AppendLine("   - Công thức toán học kiểm toán: k_0 · P_max / (A_sa · f_ba) ≤ 1.0 (TCVN 5575:2024 Điều 6.5 & Mục L.4.2)");
		stringBuilder4 = stringBuilder;
		StringBuilder stringBuilder38 = stringBuilder4;
		handler = new StringBuilder.AppendInterpolatedStringHandler(87, 5, stringBuilder4);
		handler.AppendLiteral("   - Diễn giải thế số: k0·P_max = ");
		handler.AppendFormatted(num11 * num10, "F2");
		handler.AppendLiteral(" kN ≤ [Ptb] = ");
		handler.AppendFormatted(num4, "F2");
		handler.AppendLiteral(" kN (với k0 = ");
		handler.AppendFormatted(num11, "F2");
		handler.AppendLiteral(", ftb = ");
		handler.AppendFormatted(num2, "F1");
		handler.AppendLiteral(" MPa, Asa = ");
		handler.AppendFormatted(fixedBaseDesignInput_0.BoltAsaMm2, "0");
		handler.AppendLiteral(" mm²)");
		stringBuilder38.AppendLine(ref handler);
		stringBuilder4 = stringBuilder;
		StringBuilder stringBuilder39 = stringBuilder4;
		handler = new StringBuilder.AppendInterpolatedStringHandler(61, 3, stringBuilder4);
		handler.AppendLiteral("   - Độ lệch tâm tĩnh học lực dọc: e0 = |M| / |N| = ");
		handler.AppendFormatted(fixedBaseComboForce_0.ResultantMomentKnm, "F2");
		handler.AppendLiteral(" / ");
		handler.AppendFormatted(Math.Abs(fixedBaseComboForce_0.AxialKn), "F2");
		handler.AppendLiteral(" = ");
		handler.AppendFormatted(value4, "F1");
		handler.AppendLiteral(" mm");
		stringBuilder39.AppendLine(ref handler);
		stringBuilder4 = stringBuilder;
		StringBuilder stringBuilder40 = stringBuilder4;
		handler = new StringBuilder.AppendInterpolatedStringHandler(51, 2, stringBuilder4);
		handler.AppendLiteral("   - Khoảng lõi tiết diện móng: Lp / 6 = ");
		handler.AppendFormatted(fixedBaseDesignInput_0.PlateLengthMm, "0");
		handler.AppendLiteral(" / 6 = ");
		handler.AppendFormatted(value5, "F1");
		handler.AppendLiteral(" mm");
		stringBuilder40.AppendLine(ref handler);
		if (fixedBaseDesignResult_0.ContactState != FixedBaseContactState.FullCompression)
		{
			if (fixedBaseDesignResult_0.ContactState != FixedBaseContactState.PartialCompression)
			{
				stringBuilder.AppendLine("   - Nhận xét trạng thái: Cột chịu lực NHỔ KÉO TOÀN PHẦN (Pure Uplift).");
				stringBuilder4 = stringBuilder;
				StringBuilder stringBuilder41 = stringBuilder4;
				handler = new StringBuilder.AppendInterpolatedStringHandler(52, 1, stringBuilder4);
				handler.AppendLiteral("   - Lực kéo tác dụng lên mỗi hàng bu lông: T = ");
				handler.AppendFormatted(fixedBaseDesignResult_0.MaxBoltTensionKn, "F2");
				handler.AppendLiteral(" kN.");
				stringBuilder41.AppendLine(ref handler);
				stringBuilder4 = stringBuilder;
				StringBuilder stringBuilder42 = stringBuilder4;
				handler = new StringBuilder.AppendInterpolatedStringHandler(50, 3, stringBuilder4);
				handler.AppendLiteral("   - Kết quả kiểm tra: Pt = ");
				handler.AppendFormatted(num10, "F2");
				handler.AppendLiteral(" kN <= [Ptb] = ");
				handler.AppendFormatted(num4, "F2");
				handler.AppendLiteral(" kN → ");
				handler.AppendFormatted((num10 > num4) ? "KHÔNG ĐẠT (FAIL)" : "ĐẠT (OK)");
				handler.AppendLiteral(".");
				stringBuilder42.AppendLine(ref handler);
			}
			else
			{
				stringBuilder4 = stringBuilder;
				StringBuilder stringBuilder43 = stringBuilder4;
				handler = new StringBuilder.AppendInterpolatedStringHandler(114, 2, stringBuilder4);
				handler.AppendLiteral("   - Nhận xét trạng thái tiếp xúc: e0 = ");
				handler.AppendFormatted(value4, "F1");
				handler.AppendLiteral(" mm > Lp/6 = ");
				handler.AppendFormatted(value5, "F1");
				handler.AppendLiteral(" mm → Trạng thái NÉN LỆCH TÂM TÁCH BẢN (Partial Compression).");
				stringBuilder43.AppendLine(ref handler);
				stringBuilder4 = stringBuilder;
				StringBuilder stringBuilder44 = stringBuilder4;
				handler = new StringBuilder.AppendInterpolatedStringHandler(59, 1, stringBuilder4);
				handler.AppendLiteral("   - Lực kéo tổng cộng trong chùm bu lông neo: T_max = ");
				handler.AppendFormatted(fixedBaseDesignResult_0.MaxBoltTensionKn, "F2");
				handler.AppendLiteral(" kN.");
				stringBuilder44.AppendLine(ref handler);
				stringBuilder4 = stringBuilder;
				StringBuilder stringBuilder45 = stringBuilder4;
				handler = new StringBuilder.AppendInterpolatedStringHandler(67, 3, stringBuilder4);
				handler.AppendLiteral("   - Lực kéo lớn nhất trên 1 bu lông: Pt = T_max / n_t = ");
				handler.AppendFormatted(fixedBaseDesignResult_0.MaxBoltTensionKn, "F2");
				handler.AppendLiteral(" / ");
				handler.AppendFormatted(fixedBaseDesignInput_0.BoltCountPerSide);
				handler.AppendLiteral(" = ");
				handler.AppendFormatted(num10, "F2");
				handler.AppendLiteral(" kN.");
				stringBuilder45.AppendLine(ref handler);
				stringBuilder4 = stringBuilder;
				StringBuilder stringBuilder46 = stringBuilder4;
				handler = new StringBuilder.AppendInterpolatedStringHandler(86, 3, stringBuilder4);
				handler.AppendLiteral("   - Khả năng chịu kéo tính toán của 1 bu lông: [Ptb] = ftb * Asa = ");
				handler.AppendFormatted(num2, "F1");
				handler.AppendLiteral(" * ");
				handler.AppendFormatted(fixedBaseDesignInput_0.BoltAsaMm2, "0");
				handler.AppendLiteral(" * 10^-3 = ");
				handler.AppendFormatted(num4, "F2");
				handler.AppendLiteral(" kN.");
				stringBuilder46.AppendLine(ref handler);
				stringBuilder4 = stringBuilder;
				StringBuilder stringBuilder47 = stringBuilder4;
				handler = new StringBuilder.AppendInterpolatedStringHandler(47, 4, stringBuilder4);
				handler.AppendLiteral("   - Kết quả kiểm tra: Pt / [Ptb] = ");
				handler.AppendFormatted(num10, "F2");
				handler.AppendLiteral(" / ");
				handler.AppendFormatted(num4, "F2");
				handler.AppendLiteral(" = ");
				handler.AppendFormatted(num10 / Math.Max(0.01, num4) * 100.0, "F2");
				handler.AppendLiteral("% → ");
				handler.AppendFormatted((num10 > num4) ? "KHÔNG ĐẠT (FAIL)" : "ĐẠT (OK)");
				handler.AppendLiteral(".");
				stringBuilder47.AppendLine(ref handler);
				stringBuilder4 = stringBuilder;
				StringBuilder stringBuilder48 = stringBuilder4;
				handler = new StringBuilder.AppendInterpolatedStringHandler(76, 1, stringBuilder4);
				handler.AppendLiteral("   - Lực siết định mức ban đầu khi lắp dựng: F_preload = 0.75 * [Ptb] = ");
				handler.AppendFormatted(0.75 * num4, "F2");
				handler.AppendLiteral(" kN.");
				stringBuilder48.AppendLine(ref handler);
			}
		}
		else
		{
			stringBuilder4 = stringBuilder;
			StringBuilder stringBuilder49 = stringBuilder4;
			handler = new StringBuilder.AppendInterpolatedStringHandler(104, 2, stringBuilder4);
			handler.AppendLiteral("   - Nhận xét trạng thái tiếp xúc: e0 = ");
			handler.AppendFormatted(value4, "F1");
			handler.AppendLiteral(" mm <= Lp/6 = ");
			handler.AppendFormatted(value5, "F1");
			handler.AppendLiteral(" mm → Trạng thái NÉN TOÀN PHẦN (Full Compression).");
			stringBuilder49.AppendLine(ref handler);
			stringBuilder.AppendLine("   - Kết luận bu lông: Toàn bộ mặt bản đế tì nén lên móng bê tông, lực kéo trong bu lông neo T = 0 kN.");
			stringBuilder4 = stringBuilder;
			StringBuilder stringBuilder50 = stringBuilder4;
			handler = new StringBuilder.AppendInterpolatedStringHandler(77, 1, stringBuilder4);
			handler.AppendLiteral("   - Kết quả kiểm tra: Pt = 0.00 kN <= [Ptb] = ");
			handler.AppendFormatted(num4, "F2");
			handler.AppendLiteral(" kN → THỎA MÃN (Tỷ số: 0.00%).");
			stringBuilder50.AppendLine(ref handler);
			stringBuilder4 = stringBuilder;
			StringBuilder stringBuilder51 = stringBuilder4;
			handler = new StringBuilder.AppendInterpolatedStringHandler(86, 2, stringBuilder4);
			handler.AppendLiteral("   - Lực siết định mức ban đầu khi lắp dựng: F_preload = 0.75 * [Ptb] = 0.75 * ");
			handler.AppendFormatted(num4, "F2");
			handler.AppendLiteral(" = ");
			handler.AppendFormatted(0.75 * num4, "F2");
			handler.AppendLiteral(" kN.");
			stringBuilder51.AppendLine(ref handler);
		}
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("2. BƯỚC 2: TÍNH TOÁN CHIỀU SÂU CHÔN NGÀM BU LÔNG NEO VÀO BÊ TÔNG");
		stringBuilder.AppendLine("   - Công thức toán học kiểm toán: H_act ≥ H_0 = 25·d_b (chữ L) hoặc 15·d_b (bản neo) (TCVN 5575:2024 Bảng L.1)");
		double num14 = Math.Round(Math.Max(15.0 * fixedBaseDesignInput_0.BoltDiameterMm, num2 / (2.5 * fixedBaseDesignInput_0.RbtMpa) * fixedBaseDesignInput_0.BoltDiameterMm), 0);
		stringBuilder4 = stringBuilder;
		StringBuilder stringBuilder52 = stringBuilder4;
		handler = new StringBuilder.AppendInterpolatedStringHandler(69, 4, stringBuilder4);
		handler.AppendLiteral("   - Diễn giải thế số: H_act = ");
		handler.AppendFormatted(fixedBaseDesignInput_0.EmbedmentDepthMm, "0");
		handler.AppendLiteral(" mm ≥ H_0 = ");
		handler.AppendFormatted(num14, "0");
		handler.AppendLiteral(" mm (với d_b = ");
		handler.AppendFormatted(fixedBaseDesignInput_0.BoltDiameterMm, "0");
		handler.AppendLiteral(" mm, loại ");
		handler.AppendFormatted(fixedBaseDesignInput_0.AnchorType);
		handler.AppendLiteral(")");
		stringBuilder52.AppendLine(ref handler);
		stringBuilder4 = stringBuilder;
		StringBuilder stringBuilder53 = stringBuilder4;
		handler = new StringBuilder.AppendInterpolatedStringHandler(47, 2, stringBuilder4);
		handler.AppendLiteral("   - Cường độ tính toán: Rbt = ");
		handler.AppendFormatted(fixedBaseDesignInput_0.RbtMpa, "F2");
		handler.AppendLiteral(" MPa, ftb = ");
		handler.AppendFormatted(num2, "F1");
		handler.AppendLiteral(" MPa");
		stringBuilder53.AppendLine(ref handler);
		stringBuilder4 = stringBuilder;
		StringBuilder stringBuilder54 = stringBuilder4;
		handler = new StringBuilder.AppendInterpolatedStringHandler(48, 4, stringBuilder4);
		handler.AppendLiteral("   - Kết quả kiểm tra: H_0 / H_act = ");
		handler.AppendFormatted(num14, "0");
		handler.AppendLiteral(" / ");
		handler.AppendFormatted(fixedBaseDesignInput_0.EmbedmentDepthMm, "0");
		handler.AppendLiteral(" = ");
		handler.AppendFormatted(num14 / Math.Max(1.0, fixedBaseDesignInput_0.EmbedmentDepthMm) * 100.0, "F2");
		handler.AppendLiteral("% → ");
		handler.AppendFormatted((fixedBaseDesignInput_0.EmbedmentDepthMm < num14) ? "KHÔNG ĐẠT (FAIL)" : "ĐẠT (OK)");
		handler.AppendLiteral(".");
		stringBuilder54.AppendLine(ref handler);
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("3. BƯỚC 3: KIỂM TRA ỨNG SUẤT ÉP MẶT BÊ TÔNG MÓNG VÀ CHIỀU CAO VÙNG NÉN");
		stringBuilder.AppendLine("   - Công thức toán học kiểm toán: σ_max ≤ q_d = min(R_b, ψ · R_b,loc) (TCVN 5574:2018 Điều 8.1.5 & TCVN 5575:2024 Phụ lục L)");
		stringBuilder4 = stringBuilder;
		StringBuilder stringBuilder55 = stringBuilder4;
		handler = new StringBuilder.AppendInterpolatedStringHandler(70, 4, stringBuilder4);
		handler.AppendLiteral("   - Diễn giải thế số: σ_max = ");
		handler.AppendFormatted(fixedBaseDesignResult_0.MaxBearingStressMpa, "F3");
		handler.AppendLiteral(" MPa ≤ q_d = ");
		handler.AppendFormatted(limitBearingStressMpa, "F3");
		handler.AppendLiteral(" MPa (với ψ = ");
		handler.AppendFormatted(fixedBaseDesignInput_0.PsiBearing, "F2");
		handler.AppendLiteral(", Rb = ");
		handler.AppendFormatted(fixedBaseDesignInput_0.RbMpa, "F1");
		handler.AppendLiteral(" MPa)");
		stringBuilder55.AppendLine(ref handler);
		stringBuilder4 = stringBuilder;
		StringBuilder stringBuilder56 = stringBuilder4;
		handler = new StringBuilder.AppendInterpolatedStringHandler(48, 4, stringBuilder4);
		handler.AppendLiteral("   - Kết quả kiểm tra: σ_max / q_d = ");
		handler.AppendFormatted(fixedBaseDesignResult_0.MaxBearingStressMpa, "F3");
		handler.AppendLiteral(" / ");
		handler.AppendFormatted(limitBearingStressMpa, "F3");
		handler.AppendLiteral(" = ");
		handler.AppendFormatted(fixedBaseDesignResult_0.MaxBearingStressMpa / Math.Max(0.01, limitBearingStressMpa) * 100.0, "F2");
		handler.AppendLiteral("% → ");
		handler.AppendFormatted((fixedBaseDesignResult_0.MaxBearingStressMpa > limitBearingStressMpa) ? "KHÔNG ĐẠT (FAIL)" : "ĐẠT (OK)");
		handler.AppendLiteral(".");
		stringBuilder56.AppendLine(ref handler);
		double num15 = 0.8 / (1.0 + num2 / 400.0);
		double num16 = num15 * num3;
		stringBuilder.AppendLine("   - Công thức khống chế chiều cao vùng nén: x ≤ [x] = ξ_R · L_a (TCVN 5575:2024 Công thức L.5)");
		stringBuilder4 = stringBuilder;
		StringBuilder stringBuilder57 = stringBuilder4;
		handler = new StringBuilder.AppendInterpolatedStringHandler(65, 4, stringBuilder4);
		handler.AppendLiteral("   - Diễn giải thế số: x = ");
		handler.AppendFormatted(neutralAxisXMm, "F1");
		handler.AppendLiteral(" mm ≤ [x] = ");
		handler.AppendFormatted(num16, "F1");
		handler.AppendLiteral(" mm (với ξ_R = ");
		handler.AppendFormatted(num15, "F3");
		handler.AppendLiteral(", La = ");
		handler.AppendFormatted(num3, "F1");
		handler.AppendLiteral(" mm)");
		stringBuilder57.AppendLine(ref handler);
		if (fixedBaseDesignResult_0.ContactState == FixedBaseContactState.FullCompression)
		{
			stringBuilder.AppendLine("   - Nhận xét: Chân cột NÉN TOÀN PHẦN (q_min >= 0, T = 0), toàn bộ tải trọng truyền qua mặt tì ép.");
			stringBuilder.AppendLine("     Mô hình nén thuần túy được khống chế bởi ứng suất ép mặt σ_max <= q_d (Đã thỏa mãn ở trên). Vùng nén tự động ĐẠT (OK).");
		}
		else
		{
			stringBuilder4 = stringBuilder;
			StringBuilder stringBuilder58 = stringBuilder4;
			handler = new StringBuilder.AppendInterpolatedStringHandler(53, 4, stringBuilder4);
			handler.AppendLiteral("   - Kết quả kiểm tra vùng nén: x / [x] = ");
			handler.AppendFormatted(neutralAxisXMm, "F1");
			handler.AppendLiteral(" / ");
			handler.AppendFormatted(num16, "F1");
			handler.AppendLiteral(" = ");
			handler.AppendFormatted(neutralAxisXMm / Math.Max(0.01, num16) * 100.0, "F2");
			handler.AppendLiteral("% → ");
			handler.AppendFormatted((neutralAxisXMm > num16) ? "KHÔNG ĐẠT (FAIL)" : "ĐẠT (OK)");
			handler.AppendLiteral(".");
			stringBuilder58.AppendLine(ref handler);
		}
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("4. BƯỚC 4: PHÂN TÍCH VÀ TÍNH TOÁN CHIỀU DÀY CÁC Ô BẢN ĐẾ THÉP (BASE PLATE)");
		stringBuilder.AppendLine("   - Công thức toán học kiểm toán: M_max / M_Rd = (t_p,req / t_p)² ≤ 1.0 (với t_p,req = √(6 · M_max / (γc · f))) (TCVN 5575:2024 Mục 13)");
		double value8 = fixedBaseDesignResult_0.Panels.FirstOrDefault((FixedBasePlatePanelResult x) => x.IsGoverning)?.MomentM ?? 0.0;
		stringBuilder4 = stringBuilder;
		StringBuilder stringBuilder59 = stringBuilder4;
		handler = new StringBuilder.AppendInterpolatedStringHandler(97, 5, stringBuilder4);
		handler.AppendLiteral("   - Diễn giải thế số: t_p = ");
		handler.AppendFormatted(fixedBaseDesignInput_0.PlateThicknessMm, "0");
		handler.AppendLiteral(" mm vs t_p,req = ");
		handler.AppendFormatted(maxPlateThicknessReqMm, "F2");
		handler.AppendLiteral(" mm (với M_max = ");
		handler.AppendFormatted(value8, "F1");
		handler.AppendLiteral(" N·mm/mm tại ");
		handler.AppendFormatted(value7);
		handler.AppendLiteral(", f = ");
		handler.AppendFormatted(num, "F1");
		handler.AppendLiteral(" MPa, γc = 1.0)");
		stringBuilder59.AppendLine(ref handler);
		stringBuilder4 = stringBuilder;
		StringBuilder stringBuilder60 = stringBuilder4;
		handler = new StringBuilder.AppendInterpolatedStringHandler(56, 4, stringBuilder4);
		handler.AppendLiteral("   - Kết quả kiểm tra: (t_p,req / t_p)² = (");
		handler.AppendFormatted(maxPlateThicknessReqMm, "F2");
		handler.AppendLiteral(" / ");
		handler.AppendFormatted(fixedBaseDesignInput_0.PlateThicknessMm, "0");
		handler.AppendLiteral(")² = ");
		handler.AppendFormatted(Math.Pow(maxPlateThicknessReqMm / Math.Max(1.0, fixedBaseDesignInput_0.PlateThicknessMm), 2.0) * 100.0, "F2");
		handler.AppendLiteral("% → ");
		handler.AppendFormatted((fixedBaseDesignInput_0.PlateThicknessMm < maxPlateThicknessReqMm) ? "KHÔNG ĐẠT (FAIL)" : "ĐẠT (OK)");
		handler.AppendLiteral(".");
		stringBuilder60.AppendLine(ref handler);
		stringBuilder.AppendLine("   - Phân chia các ô bản đế theo chu vi liên kết:");
		stringBuilder.AppendLine("     + Ô 1 (Công-xôn): Phần bản đế nhô ra ngoài cánh hoặc sườn, chịu uốn như dầm conson tự do.");
		stringBuilder.AppendLine("     + Ô 2 (Bản kê 3 cạnh): Nằm giữa bản cánh cột và 2 sườn liên kết hoặc giữa 2 cánh và sườn bụng.");
		stringBuilder.AppendLine("     + Ô 3 (Bản kê 4 cạnh): Ô bụng cột bao quanh bởi 2 bản cánh cột và 2 sườn bụng.");
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("   - Bảng tổng hợp mô-men uốn và chiều dày yêu cầu từng ô bản đế:");
		stringBuilder.AppendLine("     ------------------------------------------------------------------------------------------------");
		stringBuilder.AppendLine(string.Format("     {0,-6} | {1,-18} | {2,-7} | {3,-7} | {4,-6} | {5,-14} | {6,-11} | {7,-8}", "Mã ô", "Loại liên kết", "a (mm)", "b (mm)", "b/a", "M (Nmm/mm)", "t_req (mm)", "Đánh giá"));
		stringBuilder.AppendLine("     ------------------------------------------------------------------------------------------------");
		foreach (FixedBasePlatePanelResult panel in fixedBaseDesignResult_0.Panels)
		{
			string text7 = ((!panel.IsGoverning) ? "Thỏa" : "★ Khống chế");
			stringBuilder.AppendLine($"     {panel.ShortCode,-6} | {panel.TypeName,-18} | {panel.DimA,7:F0} | {panel.DimD,7:F0} | {panel.Ratio,6:F2} | {panel.MomentM,14:F1} | {panel.ThicknessReq,11:F1} | {text7,-8}");
		}
		stringBuilder.AppendLine("     ------------------------------------------------------------------------------------------------");
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("5. BƯỚC 5: KIỂM TRA KHẢ NĂNG CHỐNG TRƯỢT NGANG CỦA LIÊN KẾT (SHEAR RESISTANCE)");
		stringBuilder.AppendLine("   - Công thức toán học kiểm toán: V ≤ V_Rd = V_friction + V_key (hoặc V_friction + V_bolt) (TCVN 5575:2024 Mục L.4.8)");
		stringBuilder4 = stringBuilder;
		StringBuilder stringBuilder61 = stringBuilder4;
		handler = new StringBuilder.AppendInterpolatedStringHandler(68, 3, stringBuilder4);
		handler.AppendLiteral("   - Diễn giải thế số: V = ");
		handler.AppendFormatted(fixedBaseComboForce_0.ResultantShearKn, "F2");
		handler.AppendLiteral(" kN ≤ V_Rd = ");
		handler.AppendFormatted(num9, "F2");
		handler.AppendLiteral(" kN (với Vf = ");
		handler.AppendFormatted(num6, "F2");
		handler.AppendLiteral(" kN, μ = 0.25)");
		stringBuilder61.AppendLine(ref handler);
		stringBuilder4 = stringBuilder;
		StringBuilder stringBuilder62 = stringBuilder4;
		handler = new StringBuilder.AppendInterpolatedStringHandler(45, 4, stringBuilder4);
		handler.AppendLiteral("   - Kết quả kiểm tra: V / V_Rd = ");
		handler.AppendFormatted(fixedBaseComboForce_0.ResultantShearKn, "F2");
		handler.AppendLiteral(" / ");
		handler.AppendFormatted(num9, "F2");
		handler.AppendLiteral(" = ");
		handler.AppendFormatted(fixedBaseComboForce_0.ResultantShearKn / Math.Max(0.01, num9) * 100.0, "F2");
		handler.AppendLiteral("% → ");
		handler.AppendFormatted((fixedBaseComboForce_0.ResultantShearKn > num9) ? "KHÔNG ĐẠT (FAIL)" : "ĐẠT (OK)");
		handler.AppendLiteral(".");
		stringBuilder62.AppendLine(ref handler);
		if (fixedBaseDesignInput_0.HasShearKey)
		{
			num7 = Math.Round(fixedBaseDesignInput_0.ShearKeyWidthMm * fixedBaseDesignInput_0.ShearKeyDepthMm * limitBearingStressMpa * 0.8 / 1000.0, 2);
			stringBuilder4 = stringBuilder;
			StringBuilder stringBuilder63 = stringBuilder4;
			handler = new StringBuilder.AppendInterpolatedStringHandler(50, 4, stringBuilder4);
			handler.AppendLiteral("   - Then chống cắt (Shear Key) ");
			handler.AppendFormatted(fixedBaseDesignInput_0.ShearKeyWidthMm, "0");
			handler.AppendLiteral("x");
			handler.AppendFormatted(fixedBaseDesignInput_0.ShearKeyThicknessMm, "0");
			handler.AppendLiteral("x");
			handler.AppendFormatted(fixedBaseDesignInput_0.ShearKeyDepthMm, "0");
			handler.AppendLiteral(" mm: V_key = ");
			handler.AppendFormatted(num7, "F2");
			handler.AppendLiteral(" kN");
			stringBuilder63.AppendLine(ref handler);
		}
		else
		{
			num8 = Math.Round((double)fixedBaseDesignInput_0.TotalBoltCount * 0.2 * num2 * fixedBaseDesignInput_0.BoltAsaMm2 / 1000.0, 2);
			stringBuilder4 = stringBuilder;
			StringBuilder stringBuilder64 = stringBuilder4;
			handler = new StringBuilder.AppendInterpolatedStringHandler(39, 1, stringBuilder4);
			handler.AppendLiteral("   - Bu lông neo chịu cắt: V_bolt = ");
			handler.AppendFormatted(num8, "F2");
			handler.AppendLiteral(" kN");
			stringBuilder64.AppendLine(ref handler);
		}
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("6. BƯỚC 6: KIỂM TRA SƯỜN GIA CƯỜNG BẢN BỤNG CỘT (WEB STIFFENER)");
		fixedBaseCheckItem = fixedBaseDesignResult_0.CheckItems.FirstOrDefault((FixedBaseCheckItem x) => x.Name.Contains("sườn") && x.Name.Contains("bụng"));
		if (!fixedBaseDesignInput_0.HasWebStiffener)
		{
			stringBuilder.AppendLine("   - Không bố trí sườn bụng cột. Bản bụng trực tiếp truyền lực vào bản đế qua đường hàn góc.");
			goto IL_1d42;
		}
		stringBuilder.AppendLine("   - Công thức toán học kiểm toán: σ_eq = √(σ² + 3·τ²) ≤ γc · f (TCVN 5575:2024 Điều 8.2)");
		stringBuilder4 = stringBuilder;
		stringBuilder16 = stringBuilder4;
		handler = new StringBuilder.AppendInterpolatedStringHandler(39, 2, stringBuilder4);
		handler.AppendLiteral("   - Diễn giải thế số: σ_eq = ");
		if (fixedBaseCheckItem != null)
		{
			obj18 = fixedBaseCheckItem.CalculatedValue;
			if (obj18 != null)
			{
				goto IL_22ee;
			}
		}
		else
		{
			obj18 = null;
		}
		obj18 = "—";
		goto IL_22ee;
		IL_208d:
		object obj20;
		if (fixedBaseCheckItem3 == null)
		{
			obj20 = null;
		}
		else
		{
			obj20 = fixedBaseCheckItem3.LimitValue;
			if (obj20 != null)
			{
				goto IL_20a2;
			}
		}
		obj20 = "—";
		goto IL_20a2;
		IL_1fa2:
		if (fixedBaseCheckItem4 != null)
		{
			obj16 = fixedBaseCheckItem4.LimitValue;
			if (obj16 != null)
			{
				goto IL_1fc0;
			}
		}
		else
		{
			obj16 = null;
		}
		obj16 = "—";
		goto IL_1fc0;
		IL_20a2:
		obj9 = "τ_ww = " + (string?)obj10 + " ≤ " + (string?)obj20;
		goto IL_20a7;
	}

	internal static bool Kq7abv6jcZ8a4Eyywgli()
	{
		return GXGiny6jNxIHIYRfZRKw == null;
	}
}
