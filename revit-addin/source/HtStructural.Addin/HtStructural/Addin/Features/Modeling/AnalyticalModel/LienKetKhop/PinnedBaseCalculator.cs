using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetKhop;

public static class PinnedBaseCalculator
{
	private sealed class FoQy9pbbj4danuu0nqLg
	{
		public PinnedBaseComboForce Force;

		public double N;

		public double Vx;

		public double Vy;

		public double V;

		public double Mx;

		public double My;

		public double eXFbbNAi1Wo;

		public double QMax;

		public double gHybbcDIs28;

		public bool ptpbbT3Bmxv;

		public double CK2bb3fwU8w;

		public double nG4bbZMdaNi;

		public double fyYbbPQB5dO;

		public double njfbbRsx7ux;

		public string nA8bbJPElO9;

		public double EKZbbD4DuVx;

		public double U8sbbbEfYxh;

		public double wYObbv4wgr0;

		public double VOrbbB37qX2;

		public double qWYbbGhth0V;

		public double vuLbbhKv9bu;

		public double gYCbbw5alWn;

		public double h6xbbQhSENr;

		public double JqQbb6u8Ulb;

		public double wZrbbrQW7l9;

		public double R8cbbX2v4ej;

		public double hxdbb0teQ80;

		public double UpDbb2lO6uE;

		public double fKhbbf5tDmy;

		public double LafbbIZGMGl;

		public double iJjbbyTLLUU;

		public double vxfbbSRQ0wd;

		public double zV6bbW1phIq;

		public double jmXbb8B5efX;

		public double kgDbb5mMhKs;

		public double lPCbbubRTog;

		public double cgUbb14MJ1B;

		public double h6Mbb72owVe;

		public double I5EbbO0qKvc;

		public double DYAbbq5QsRC;

		public double ajSbbgSYKb9;

		public double b1Abbag2vwQ;

		public double eWJbbKTkDc2;

		public double m7WbbEVWIeB;

		public double kG9bb4gOLR3;

		public double hKXbboyZnUI;

		public double iDdbbkTYBrf;

		public double LsHbbAiSQQ0;

		public double E4abbFqmbm2;

		public double LfVbbYaZoKH;

		public double xyCbbdDfmsM;

		public double F1;

		public double F0;

		public double hksbbp3Bbx2;

		public double qYebbtiALxe;

		public double cwJbbzWplXK;

		public double UIEbvV3pSkl;

		public double axmbvn2VTFm;

		public double rwgbvsAeQpb;

		public double YKqbvHW33ep;

		public double mMfbvUGxrSK;

		public double QbNbvLILn6Z;

		public double q4VbvCQiD8t;

		public double v0Obvimfm6n;

		public double PU0bveT2k4U;

		public double uPxbvlgS9Jy;

		public double QIgbvMLLNVN;

		public double x0hbv9RthZL;

		public string VQfbvxyFX27;

		public double P;

		public double OVnbvmhm5Rb;

		public double lyYbvj3wB3g;

		public double HKIbvNg6Aru;

		public double HvObvcfIsvF;

		public double Eb;

		public double CTGbvT6ybDW;

		public double FaAbv3PAiTw;

		public double RURbvZp6QBJ;

		public double gFRbvPd6XiK;

		public double i2MbvR7CVpv;

		private static object Ki0BXxfkqmTRqtKtm2JL;

		internal static bool x9x8q4fkgCcOJo2FJmsF()
		{
			return Ki0BXxfkqmTRqtKtm2JL == null;
		}
	}

	private sealed class vf6tEsbvJn2cVB0CiRgv
	{
		public PinnedBasePlatePanelResult Panel;

		public double twrbvDSq2Do;

		internal static object fnd9ftfkKPni4EUHyTUR;

		internal static bool IGCZKXfkETrRccsJeXfW()
		{
			return fnd9ftfkKPni4EUHyTUR == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass15_0
	{
		public PinnedBaseDesignResult RA4bvBnpvyw;

		internal static _003C_003Ec__DisplayClass15_0 T7DeDNfkFTtO5AYi8r0Y;

		internal PinnedBaseCheckItem WUcbvbPmrUu(string key)
		{
			return RA4bvBnpvyw.Checks.FirstOrDefault((PinnedBaseCheckItem c) => c.Key == key);
		}

		internal bool NQSbvv13xc9(FoQy9pbbj4danuu0nqLg c)
		{
			return c.Force.ComboName == RA4bvBnpvyw.GoverningComboName;
		}

		internal static bool vudhxSfkYc6OYImViZ5W()
		{
			return T7DeDNfkFTtO5AYi8r0Y == null;
		}
	}

	internal static object LQgMFN6N43BWxsRXsa79;

	public static PinnedBaseDesignResult Calculate(PinnedBaseDesignInput input)
	{
		PinnedBaseDesignResult pinnedBaseDesignResult2;
		double num2;
		double num3;
		double num4;
		double num5;
		double num6;
		double num7;
		string string_;
		double num10;
		string text;
		double num21;
		List<vf6tEsbvJn2cVB0CiRgv> list;
		double num24;
		double num25;
		double num43;
		double num45;
		double num46;
		List<FoQy9pbbj4danuu0nqLg> list2;
		FoQy9pbbj4danuu0nqLg foQy9pbbj4danuu0nqLg3;
		List<PinnedBaseCheckItem> source;
		object obj;
		if (input != null)
		{
			Id0x56wUO3l(input);
			pinnedBaseDesignResult2 = new PinnedBaseDesignResult();
			double num = ((input.GammaM <= 0.0) ? 1.05 : input.GammaM);
			num2 = input.FyMpa / num;
			num3 = 0.58 * num2;
			num4 = 0.8 * input.AnchorFyMpa;
			num5 = PinnedBaseCoefficientHelper.G14x5jJPeW1(input.FwunMpa);
			num6 = 0.55 * input.FwunMpa / num5;
			num7 = 0.45 * input.FuMpa;
			double num8 = PinnedBaseCoefficientHelper.fFjx59SUd9r(input.PlateThicknessMm, input.FyMpa, out string_);
			if (input.LoadNature == PinnedBaseLoadNature.Dynamic)
			{
				num8 = 1.0;
				string_ = "Tải động: không áp dụng hệ số tăng Bảng 1 mục 9; γc = 1.0.";
			}
			double num9 = ((input.GammaCColumn <= 0.0) ? 1.0 : input.GammaCColumn);
			num10 = num8 * num9;
			double num11 = num9;
			PinnedBaseCoefficientHelper.Beta(input.WeldMethod, input.WeldSizeFlangeMm, out var betaF, out var betaS);
			PinnedBaseCoefficientHelper.Beta(input.WeldMethod, input.WeldSizeWebMm, out var betaF2, out var betaS2);
			PinnedBaseCoefficientHelper.Beta(input.WeldMethod, input.WeldSizeStiffenerMm, out var betaF3, out var betaS3);
			PinnedBaseCoefficientHelper.Beta(input.WeldMethod, input.ShearKeyWeldSizeMm, out var betaF4, out var betaS4);
			pinnedBaseDesignResult2.FydMpa = num2;
			pinnedBaseDesignResult2.FvMpa = num3;
			pinnedBaseDesignResult2.FbaMpa = num4;
			pinnedBaseDesignResult2.FwfMpa = num6;
			pinnedBaseDesignResult2.FwsMpa = num7;
			pinnedBaseDesignResult2.BetaF = betaF;
			pinnedBaseDesignResult2.BetaS = betaS;
			pinnedBaseDesignResult2.GammaCPlate = num10;
			double heightMm = input.HeightMm;
			double flangeWidthMm = input.FlangeWidthMm;
			double webThicknessMm = input.WebThicknessMm;
			double flangeThicknessMm = input.FlangeThicknessMm;
			double plateLengthMm = input.PlateLengthMm;
			double plateWidthMm = input.PlateWidthMm;
			double plateThicknessMm = input.PlateThicknessMm;
			double num12 = (plateWidthMm - flangeWidthMm) / 2.0;
			double num13 = (plateLengthMm - heightMm) / 2.0;
			double num14 = (pinnedBaseDesignResult2.PlateAreaMm2 = plateWidthMm * plateLengthMm);
			if (!(num12 >= 0.0))
			{
				pinnedBaseDesignResult2.Warnings.Add($"Bề rộng bản đế Bp = {plateWidthMm:0} < bề rộng cánh B = {flangeWidthMm:0} mm — bản đế không phủ hết tiết diện cột.");
			}
			if (!(num13 >= 0.0))
			{
				pinnedBaseDesignResult2.Warnings.Add($"Chiều dài bản đế Lp = {plateLengthMm:0} < chiều cao cột H = {heightMm:0} mm — bản đế không phủ hết tiết diện cột.");
			}
			if (input.IsTapered)
			{
				pinnedBaseDesignResult2.Warnings.Add("Cột vát (NonPrismatic): tiết diện dùng tính toán lấy tại chân cột (đầu I trong ETABS).");
			}
			List<Tuple<double, double>> boltCoordinates = input.GetBoltCoordinates();
			int count = boltCoordinates.Count;
			List<double> webStiffenerPositionsY = input.GetWebStiffenerPositionsY();
			List<double> flangeStiffenerPositionsX = input.GetFlangeStiffenerPositionsX();
			double num16 = 1.0;
			text = "Ab,max = Ab,loc (bảo thủ) → φb = 1.0";
			if (!(input.FoundationWidthMm <= plateWidthMm) && input.FoundationLengthMm > plateLengthMm)
			{
				double num17 = Math.Min((input.FoundationWidthMm - plateWidthMm) / 2.0, plateWidthMm);
				double num18 = Math.Min((input.FoundationLengthMm - plateLengthMm) / 2.0, plateLengthMm);
				double num19 = (plateWidthMm + 2.0 * num17) * (plateLengthMm + 2.0 * num18);
				num16 = Math.Min(2.5, Math.Pow(num19 / num14, 1.0 / 3.0));
				text = $"Ab,max = ({plateWidthMm:0}+2×{num17:0})×({plateLengthMm:0}+2×{num18:0}) = {num19:0} mm² → φb = ∛({num19:0}/{num14:0}) = {num16:F3} ≤ 2.5";
			}
			double num20 = num16 * input.RbMpa;
			num21 = ((input.PsiBearing <= 0.0) ? 1.0 : input.PsiBearing) * num20;
			pinnedBaseDesignResult2.RbLocMpa = num20;
			list = rpfx5rZiVJA(input, webStiffenerPositionsY, flangeStiffenerPositionsX, num12, num13, pinnedBaseDesignResult2.Warnings);
			foreach (vf6tEsbvJn2cVB0CiRgv item in list)
			{
				pinnedBaseDesignResult2.Panels.Add(item.Panel);
			}
			double num22 = Math.Max(0.0, flangeWidthMm - 10.0);
			double num23 = Math.Max(0.0, (flangeWidthMm - webThicknessMm) / 2.0 - 10.0);
			num24 = num22 + 2.0 * num23;
			num25 = 2.0 * Math.Max(0.0, heightMm - 2.0 * flangeThicknessMm - 10.0);
			pinnedBaseDesignResult2.WeldLengthFlangeMm = num24;
			pinnedBaseDesignResult2.WeldLengthWebMm = num25;
			double weldSizeFlangeMm = input.WeldSizeFlangeMm;
			double weldSizeWebMm = input.WeldSizeWebMm;
			double weldSizeStiffenerMm = input.WeldSizeStiffenerMm;
			double num26 = betaF * weldSizeFlangeMm * 2.0 * num24 + betaF2 * weldSizeWebMm * num25;
			double num27 = betaS * weldSizeFlangeMm * 2.0 * num24 + betaS2 * weldSizeWebMm * num25;
			double num28 = heightMm / 2.0;
			double num29 = heightMm / 2.0 - flangeThicknessMm;
			double num30 = betaF * weldSizeFlangeMm * (2.0 * num22 * num28 * num28 + 4.0 * num23 * num29 * num29) + betaF2 * weldSizeWebMm * 2.0 * Math.Pow(num25 / 2.0, 3.0) / 12.0;
			double num31 = betaS * weldSizeFlangeMm * (2.0 * num22 * num28 * num28 + 4.0 * num23 * num29 * num29) + betaS2 * weldSizeWebMm * 2.0 * Math.Pow(num25 / 2.0, 3.0) / 12.0;
			double num32 = (webThicknessMm / 2.0 + flangeWidthMm / 2.0) / 2.0;
			double num33 = betaF * weldSizeFlangeMm * (2.0 * Math.Pow(num22, 3.0) / 12.0 + 4.0 * (Math.Pow(num23, 3.0) / 12.0 + num23 * num32 * num32));
			double num34 = betaS * weldSizeFlangeMm * (2.0 * Math.Pow(num22, 3.0) / 12.0 + 4.0 * (Math.Pow(num23, 3.0) / 12.0 + num23 * num32 * num32));
			double num35 = ((boltCoordinates.Count <= 0) ? 0.0 : boltCoordinates.Max((Tuple<double, double> b) => Math.Abs(b.Item2)));
			double num36 = ((boltCoordinates.Count <= 0) ? 0.0 : boltCoordinates.Max((Tuple<double, double> b) => Math.Abs(b.Item1)));
			double num37 = boltCoordinates.Sum((Tuple<double, double> b) => b.Item2 * b.Item2);
			double num38 = boltCoordinates.Sum((Tuple<double, double> b) => b.Item1 * b.Item1);
			double num39 = soox5IBstoh(input, boltCoordinates, webStiffenerPositionsY, flangeStiffenerPositionsX);
			double num40 = double.MaxValue;
			if (input.BoltCountX > 1)
			{
				num40 = Math.Min(num40, input.BoltSpacingXMm);
			}
			if (input.BoltCountY > 1)
			{
				num40 = Math.Min(num40, input.BoltSpacingYMm);
			}
			double num41 = ((num39 <= 0.0) ? 0.0 : Math.Min(2.0 * num39 + input.BoltHoleDiameterMm, num40));
			double num42 = Math.Sqrt(plateThicknessMm * plateThicknessMm + ((!input.HasWasherPlate) ? 0.0 : (input.WasherPlateThicknessMm * input.WasherPlateThicknessMm)));
			num43 = PinnedBaseCoefficientHelper.K0(input.LoadNature, input.AnchorType);
			double num44 = PinnedBaseCoefficientHelper.jNkx5Nr8eCM(input.LoadNature);
			num45 = PinnedBaseCoefficientHelper.fp9x5c0OYAB(input.AnchorType, input.LoadNature);
			num46 = ((input.FrictionCoefficient <= 0.0) ? 0.25 : input.FrictionCoefficient);
			double num47 = ((input.GammaB <= 0.0) ? 1.0 : input.GammaB);
			double boltAsaMm = input.BoltAsaMm2;
			if (input.Combos.Count != 0)
			{
				list2 = new List<FoQy9pbbj4danuu0nqLg>();
				double num48 = input.ForceOffsetZMm / 1000.0;
				foreach (PinnedBaseComboForce combo in input.Combos)
				{
					FoQy9pbbj4danuu0nqLg foQy9pbbj4danuu0nqLg = new FoQy9pbbj4danuu0nqLg
					{
						Force = combo
					};
					foQy9pbbj4danuu0nqLg.N = combo.AxialKn;
					foQy9pbbj4danuu0nqLg.Vx = Math.Abs(combo.ShearXKn);
					foQy9pbbj4danuu0nqLg.Vy = Math.Abs(combo.ShearYKn);
					foQy9pbbj4danuu0nqLg.V = Math.Sqrt(foQy9pbbj4danuu0nqLg.Vx * foQy9pbbj4danuu0nqLg.Vx + foQy9pbbj4danuu0nqLg.Vy * foQy9pbbj4danuu0nqLg.Vy);
					foQy9pbbj4danuu0nqLg.Mx = Math.Abs(combo.MomentXKnm + combo.ShearYKn * num48);
					foQy9pbbj4danuu0nqLg.My = Math.Abs(combo.MomentYKnm + combo.ShearXKn * num48);
					double num49 = Math.Max(0.0, foQy9pbbj4danuu0nqLg.N);
					foQy9pbbj4danuu0nqLg.eXFbbNAi1Wo = num49 * 1000.0 / num14;
					double num50 = 6.0 * foQy9pbbj4danuu0nqLg.Mx * 1000000.0 / (plateWidthMm * plateLengthMm * plateLengthMm);
					double num51 = 6.0 * foQy9pbbj4danuu0nqLg.My * 1000000.0 / (plateLengthMm * plateWidthMm * plateWidthMm);
					foQy9pbbj4danuu0nqLg.QMax = foQy9pbbj4danuu0nqLg.eXFbbNAi1Wo + num50 + num51;
					foQy9pbbj4danuu0nqLg.gHybbcDIs28 = foQy9pbbj4danuu0nqLg.eXFbbNAi1Wo - num50 - num51;
					foQy9pbbj4danuu0nqLg.ptpbbT3Bmxv = !(num49 <= 0.0) && foQy9pbbj4danuu0nqLg.gHybbcDIs28 < -1E-09;
					foQy9pbbj4danuu0nqLg.CK2bb3fwU8w = ((num49 <= 0.0) ? 0.0 : Kkxx5SFXI6y(foQy9pbbj4danuu0nqLg.QMax, num21));
					double num52 = Math.Max(0.0, foQy9pbbj4danuu0nqLg.QMax);
					foQy9pbbj4danuu0nqLg.nG4bbZMdaNi = 0.0;
					foQy9pbbj4danuu0nqLg.nA8bbJPElO9 = "—";
					foreach (vf6tEsbvJn2cVB0CiRgv item2 in list)
					{
						double num53 = num52 * item2.twrbvDSq2Do;
						if (num53 > foQy9pbbj4danuu0nqLg.nG4bbZMdaNi)
						{
							foQy9pbbj4danuu0nqLg.nG4bbZMdaNi = num53;
							foQy9pbbj4danuu0nqLg.nA8bbJPElO9 = item2.Panel.Name;
						}
					}
					foQy9pbbj4danuu0nqLg.fyYbbPQB5dO = ((foQy9pbbj4danuu0nqLg.nG4bbZMdaNi <= 0.0) ? 0.0 : Math.Sqrt(6.0 * foQy9pbbj4danuu0nqLg.nG4bbZMdaNi / (num2 * num10)));
					foQy9pbbj4danuu0nqLg.njfbbRsx7ux = Kkxx5SFXI6y(foQy9pbbj4danuu0nqLg.fyYbbPQB5dO, plateThicknessMm);
					if (input.HasWebStiffener && webStiffenerPositionsY.Count > 0)
					{
						double num54 = v65x50qOYpg(webStiffenerPositionsY, (0.0 - heightMm) / 2.0, heightMm / 2.0);
						double webStiffenerWidthMm = input.WebStiffenerWidthMm;
						double webStiffenerThicknessMm = input.WebStiffenerThicknessMm;
						double webStiffenerHeightMm = input.WebStiffenerHeightMm;
						foQy9pbbj4danuu0nqLg.EKZbbD4DuVx = num52 * num54;
						foQy9pbbj4danuu0nqLg.U8sbbbEfYxh = foQy9pbbj4danuu0nqLg.EKZbbD4DuVx * webStiffenerWidthMm * webStiffenerWidthMm / 2.0;
						foQy9pbbj4danuu0nqLg.wYObbv4wgr0 = foQy9pbbj4danuu0nqLg.EKZbbD4DuVx * webStiffenerWidthMm;
						double num55 = webStiffenerThicknessMm * webStiffenerHeightMm * webStiffenerHeightMm / 6.0;
						double num56 = webStiffenerThicknessMm * webStiffenerHeightMm;
						foQy9pbbj4danuu0nqLg.VOrbbB37qX2 = ((num55 <= 0.0) ? 0.0 : (foQy9pbbj4danuu0nqLg.U8sbbbEfYxh / num55));
						foQy9pbbj4danuu0nqLg.qWYbbGhth0V = ((num56 <= 0.0) ? 0.0 : (foQy9pbbj4danuu0nqLg.wYObbv4wgr0 / num56));
						foQy9pbbj4danuu0nqLg.vuLbbhKv9bu = 0.87 * Math.Sqrt(foQy9pbbj4danuu0nqLg.VOrbbB37qX2 * foQy9pbbj4danuu0nqLg.VOrbbB37qX2 + 3.0 * foQy9pbbj4danuu0nqLg.qWYbbGhth0V * foQy9pbbj4danuu0nqLg.qWYbbGhth0V);
						foQy9pbbj4danuu0nqLg.gYCbbw5alWn = Math.Max(Kkxx5SFXI6y(foQy9pbbj4danuu0nqLg.vuLbbhKv9bu, num2 * num11), Kkxx5SFXI6y(foQy9pbbj4danuu0nqLg.qWYbbGhth0V, num3 * num11));
						Vc1x52WVMda(foQy9pbbj4danuu0nqLg.U8sbbbEfYxh, foQy9pbbj4danuu0nqLg.wYObbv4wgr0, foQy9pbbj4danuu0nqLg.EKZbbD4DuVx, webStiffenerHeightMm, weldSizeStiffenerMm, betaF3, betaS3, num6, num7, num11, out foQy9pbbj4danuu0nqLg.h6xbbQhSENr, out foQy9pbbj4danuu0nqLg.JqQbb6u8Ulb, out foQy9pbbj4danuu0nqLg.jmXbb8B5efX, out foQy9pbbj4danuu0nqLg.kgDbb5mMhKs);
					}
					if (input.HasFlangeStiffener && flangeStiffenerPositionsX.Count > 0)
					{
						double num57 = v65x50qOYpg(flangeStiffenerPositionsX, (0.0 - plateWidthMm) / 2.0, plateWidthMm / 2.0);
						double flangeStiffenerWidthMm = input.FlangeStiffenerWidthMm;
						double flangeStiffenerThicknessMm = input.FlangeStiffenerThicknessMm;
						double flangeStiffenerHeightMm = input.FlangeStiffenerHeightMm;
						foQy9pbbj4danuu0nqLg.wZrbbrQW7l9 = num52 * num57;
						foQy9pbbj4danuu0nqLg.R8cbbX2v4ej = foQy9pbbj4danuu0nqLg.wZrbbrQW7l9 * flangeStiffenerWidthMm * flangeStiffenerWidthMm / 2.0;
						foQy9pbbj4danuu0nqLg.hxdbb0teQ80 = foQy9pbbj4danuu0nqLg.wZrbbrQW7l9 * flangeStiffenerWidthMm;
						double num58 = flangeStiffenerThicknessMm * flangeStiffenerHeightMm * flangeStiffenerHeightMm / 6.0;
						double num59 = flangeStiffenerThicknessMm * flangeStiffenerHeightMm;
						foQy9pbbj4danuu0nqLg.UpDbb2lO6uE = ((num58 <= 0.0) ? 0.0 : (foQy9pbbj4danuu0nqLg.R8cbbX2v4ej / num58));
						foQy9pbbj4danuu0nqLg.fKhbbf5tDmy = ((num59 <= 0.0) ? 0.0 : (foQy9pbbj4danuu0nqLg.hxdbb0teQ80 / num59));
						foQy9pbbj4danuu0nqLg.LafbbIZGMGl = 0.87 * Math.Sqrt(foQy9pbbj4danuu0nqLg.UpDbb2lO6uE * foQy9pbbj4danuu0nqLg.UpDbb2lO6uE + 3.0 * foQy9pbbj4danuu0nqLg.fKhbbf5tDmy * foQy9pbbj4danuu0nqLg.fKhbbf5tDmy);
						foQy9pbbj4danuu0nqLg.iJjbbyTLLUU = Math.Max(Kkxx5SFXI6y(foQy9pbbj4danuu0nqLg.LafbbIZGMGl, num2 * num11), Kkxx5SFXI6y(foQy9pbbj4danuu0nqLg.fKhbbf5tDmy, num3 * num11));
						Vc1x52WVMda(foQy9pbbj4danuu0nqLg.R8cbbX2v4ej, foQy9pbbj4danuu0nqLg.hxdbb0teQ80, foQy9pbbj4danuu0nqLg.wZrbbrQW7l9, flangeStiffenerHeightMm, weldSizeStiffenerMm, betaF3, betaS3, num6, num7, num11, out foQy9pbbj4danuu0nqLg.vxfbbSRQ0wd, out foQy9pbbj4danuu0nqLg.zV6bbW1phIq, out var _, out var _);
					}
					foQy9pbbj4danuu0nqLg.lPCbbubRTog = ((!input.IsEndMilled) ? Math.Abs(foQy9pbbj4danuu0nqLg.N) : Math.Max(0.0, 0.0 - foQy9pbbj4danuu0nqLg.N));
					foQy9pbbj4danuu0nqLg.cgUbb14MJ1B = foQy9pbbj4danuu0nqLg.lPCbbubRTog / 2.0;
					double num60 = foQy9pbbj4danuu0nqLg.cgUbb14MJ1B * 1000.0;
					double num61 = foQy9pbbj4danuu0nqLg.V * 1000.0;
					foQy9pbbj4danuu0nqLg.h6Mbb72owVe = ((num24 <= 0.0) ? 0.0 : (num60 / (betaF * weldSizeFlangeMm * num24)));
					foQy9pbbj4danuu0nqLg.I5EbbO0qKvc = ((num24 <= 0.0) ? 0.0 : (num60 / (betaS * weldSizeFlangeMm * num24)));
					foQy9pbbj4danuu0nqLg.DYAbbq5QsRC = ((num25 <= 0.0) ? 0.0 : (num61 / (betaF2 * weldSizeWebMm * num25)));
					foQy9pbbj4danuu0nqLg.ajSbbgSYKb9 = ((num25 <= 0.0) ? 0.0 : (num61 / (betaS2 * weldSizeWebMm * num25)));
					foQy9pbbj4danuu0nqLg.m7WbbEVWIeB = ((num26 <= 0.0) ? 0.0 : (foQy9pbbj4danuu0nqLg.lPCbbubRTog * 1000.0 / num26));
					foQy9pbbj4danuu0nqLg.kG9bb4gOLR3 = ((num26 <= 0.0) ? 0.0 : (num61 / num26));
					foQy9pbbj4danuu0nqLg.hKXbboyZnUI = ((num30 <= 0.0) ? 0.0 : (foQy9pbbj4danuu0nqLg.Mx * 1000000.0 * num28 / num30));
					foQy9pbbj4danuu0nqLg.iDdbbkTYBrf = ((num33 <= 0.0) ? 0.0 : (foQy9pbbj4danuu0nqLg.My * 1000000.0 * (flangeWidthMm / 2.0) / num33));
					foQy9pbbj4danuu0nqLg.b1Abbag2vwQ = Math.Sqrt(Math.Pow(foQy9pbbj4danuu0nqLg.m7WbbEVWIeB + foQy9pbbj4danuu0nqLg.hKXbboyZnUI, 2.0) + Math.Pow(foQy9pbbj4danuu0nqLg.kG9bb4gOLR3 + foQy9pbbj4danuu0nqLg.iDdbbkTYBrf, 2.0));
					double num62 = ((num27 <= 0.0) ? 0.0 : (foQy9pbbj4danuu0nqLg.lPCbbubRTog * 1000.0 / num27));
					double num63 = ((num27 <= 0.0) ? 0.0 : (num61 / num27));
					double num64 = ((num31 <= 0.0) ? 0.0 : (foQy9pbbj4danuu0nqLg.Mx * 1000000.0 * num28 / num31));
					double num65 = ((num34 <= 0.0) ? 0.0 : (foQy9pbbj4danuu0nqLg.My * 1000000.0 * (flangeWidthMm / 2.0) / num34));
					foQy9pbbj4danuu0nqLg.eWJbbKTkDc2 = Math.Sqrt(Math.Pow(num62 + num64, 2.0) + Math.Pow(num63 + num65, 2.0));
					foQy9pbbj4danuu0nqLg.LsHbbAiSQQ0 = Math.Max(Math.Max(Kkxx5SFXI6y(foQy9pbbj4danuu0nqLg.h6Mbb72owVe, num6 * num11), Kkxx5SFXI6y(foQy9pbbj4danuu0nqLg.DYAbbq5QsRC, num6 * num11)), Kkxx5SFXI6y(foQy9pbbj4danuu0nqLg.b1Abbag2vwQ, num6 * num11));
					foQy9pbbj4danuu0nqLg.E4abbFqmbm2 = Math.Max(Math.Max(Kkxx5SFXI6y(foQy9pbbj4danuu0nqLg.I5EbbO0qKvc, num7 * num11), Kkxx5SFXI6y(foQy9pbbj4danuu0nqLg.ajSbbgSYKb9, num7 * num11)), Kkxx5SFXI6y(foQy9pbbj4danuu0nqLg.eWJbbKTkDc2, num7 * num11));
					double num66 = (0.0 - foQy9pbbj4danuu0nqLg.N) / (double)Math.Max(1, count);
					double num67 = 0.0;
					if (!(num37 <= 1E-09))
					{
						num67 += foQy9pbbj4danuu0nqLg.Mx * 1000.0 * num35 / num37;
					}
					if (!(num38 <= 1E-09))
					{
						num67 += foQy9pbbj4danuu0nqLg.My * 1000.0 * num36 / num38;
					}
					foQy9pbbj4danuu0nqLg.P = Math.Max(0.0, num66 + num67);
					foQy9pbbj4danuu0nqLg.HKIbvNg6Aru = ((num4 <= 0.0) ? 0.0 : (num43 * foQy9pbbj4danuu0nqLg.P * 1000.0 / (num4 * num47)));
					foQy9pbbj4danuu0nqLg.OVnbvmhm5Rb = Kkxx5SFXI6y(foQy9pbbj4danuu0nqLg.HKIbvNg6Aru, boltAsaMm);
					if (input.LoadNature == PinnedBaseLoadNature.Dynamic && foQy9pbbj4danuu0nqLg.P > 0.0)
					{
						double num68 = PinnedBaseCoefficientHelper.jEPx5TBvVQ2(input.AnchorType);
						double num69 = PinnedBaseCoefficientHelper.Zeta(input.BoltDiameterMm);
						double num70 = PinnedBaseCoefficientHelper.Xsix53AlaGs(input.LoadCyclesMillions);
						foQy9pbbj4danuu0nqLg.HvObvcfIsvF = num68 * num69 * num70 * foQy9pbbj4danuu0nqLg.P * 1000.0 / (1.8 * num4);
						foQy9pbbj4danuu0nqLg.lyYbvj3wB3g = Kkxx5SFXI6y(foQy9pbbj4danuu0nqLg.HvObvcfIsvF, boltAsaMm);
					}
					foQy9pbbj4danuu0nqLg.hksbbp3Bbx2 = num44 * foQy9pbbj4danuu0nqLg.P;
					foQy9pbbj4danuu0nqLg.Eb = num39;
					foQy9pbbj4danuu0nqLg.CTGbvT6ybDW = num41;
					foQy9pbbj4danuu0nqLg.gFRbvPd6XiK = num42;
					if (!(foQy9pbbj4danuu0nqLg.P <= 0.0) && num39 > 0.0 && num41 > 0.0)
					{
						foQy9pbbj4danuu0nqLg.FaAbv3PAiTw = foQy9pbbj4danuu0nqLg.P * 1000.0 * num39;
						foQy9pbbj4danuu0nqLg.RURbvZp6QBJ = Math.Sqrt(6.0 * foQy9pbbj4danuu0nqLg.FaAbv3PAiTw / (num41 * num2 * num10));
						foQy9pbbj4danuu0nqLg.i2MbvR7CVpv = Kkxx5SFXI6y(foQy9pbbj4danuu0nqLg.RURbvZp6QBJ, num42);
					}
					foQy9pbbj4danuu0nqLg.LfVbbYaZoKH = num46 * num49;
					foQy9pbbj4danuu0nqLg.xyCbbdDfmsM = ((foQy9pbbj4danuu0nqLg.V <= 1E-09) ? 0.0 : Kkxx5SFXI6y(foQy9pbbj4danuu0nqLg.V, foQy9pbbj4danuu0nqLg.LfVbbYaZoKH));
					foQy9pbbj4danuu0nqLg.F1 = ((foQy9pbbj4danuu0nqLg.V <= foQy9pbbj4danuu0nqLg.LfVbbYaZoKH) ? 0.0 : (num45 * (foQy9pbbj4danuu0nqLg.V - num49 * num46) / ((double)Math.Max(1, count) * num46)));
					foQy9pbbj4danuu0nqLg.F0 = foQy9pbbj4danuu0nqLg.hksbbp3Bbx2 + foQy9pbbj4danuu0nqLg.F1 / num45;
					foQy9pbbj4danuu0nqLg.qYebbtiALxe = num46 * ((double)input.BoltsCompressionSideCount * boltAsaMm * num4 / 4.0 / 1000.0 + num49);
					foQy9pbbj4danuu0nqLg.cwJbbzWplXK = ((foQy9pbbj4danuu0nqLg.V <= 1E-09) ? 0.0 : Kkxx5SFXI6y(foQy9pbbj4danuu0nqLg.V, foQy9pbbj4danuu0nqLg.qYebbtiALxe));
					if (input.HasShearKey)
					{
						double num71 = ((!(foQy9pbbj4danuu0nqLg.V <= 1E-09) && !input.ShearKeyIgnoreFriction) ? Math.Min(1.0, foQy9pbbj4danuu0nqLg.LfVbbYaZoKH / foQy9pbbj4danuu0nqLg.V) : 0.0);
						PinnedBaseShearKeyDirection shearKeyDirection = input.ShearKeyDirection;
						if (shearKeyDirection == PinnedBaseShearKeyDirection.ResistX)
						{
							foQy9pbbj4danuu0nqLg.UIEbvV3pSkl = foQy9pbbj4danuu0nqLg.V * (1.0 - num71);
							foQy9pbbj4danuu0nqLg.axmbvn2VTFm = 0.0;
						}
						else if (shearKeyDirection == PinnedBaseShearKeyDirection.ResistY)
						{
							foQy9pbbj4danuu0nqLg.axmbvn2VTFm = foQy9pbbj4danuu0nqLg.V * (1.0 - num71);
							foQy9pbbj4danuu0nqLg.UIEbvV3pSkl = 0.0;
						}
						else
						{
							foQy9pbbj4danuu0nqLg.UIEbvV3pSkl = foQy9pbbj4danuu0nqLg.Vx * (1.0 - num71);
							foQy9pbbj4danuu0nqLg.axmbvn2VTFm = foQy9pbbj4danuu0nqLg.Vy * (1.0 - num71);
						}
						double double_3 = Math.Max(foQy9pbbj4danuu0nqLg.UIEbvV3pSkl, foQy9pbbj4danuu0nqLg.axmbvn2VTFm);
						qZdx5fcwp5k(input, double_3, num2, num3, num6, num7, betaF4, betaS4, num11, num21, out foQy9pbbj4danuu0nqLg.rwgbvsAeQpb, out foQy9pbbj4danuu0nqLg.YKqbvHW33ep, out foQy9pbbj4danuu0nqLg.mMfbvUGxrSK, out foQy9pbbj4danuu0nqLg.PU0bveT2k4U, out foQy9pbbj4danuu0nqLg.QbNbvLILn6Z, out foQy9pbbj4danuu0nqLg.q4VbvCQiD8t, out foQy9pbbj4danuu0nqLg.v0Obvimfm6n);
					}
					if (input.UseSp43ShearCheck)
					{
						foQy9pbbj4danuu0nqLg.uPxbvlgS9Jy = 0.6 * boltAsaMm * num4 * (double)count / 1000.0;
						foQy9pbbj4danuu0nqLg.QIgbvMLLNVN = ((foQy9pbbj4danuu0nqLg.V <= 1E-09) ? 0.0 : Kkxx5SFXI6y(foQy9pbbj4danuu0nqLg.V, foQy9pbbj4danuu0nqLg.uPxbvlgS9Jy));
					}
					if (foQy9pbbj4danuu0nqLg.V > 1E-09)
					{
						if (foQy9pbbj4danuu0nqLg.xyCbbdDfmsM > 1.0)
						{
							double num72 = foQy9pbbj4danuu0nqLg.cwJbbzWplXK;
							string vQfbvxyFX = "Ma sát + lực siết (L.4.10)";
							if (input.HasShearKey)
							{
								double num73 = Math.Max(foQy9pbbj4danuu0nqLg.rwgbvsAeQpb, Math.Max(foQy9pbbj4danuu0nqLg.YKqbvHW33ep, foQy9pbbj4danuu0nqLg.mMfbvUGxrSK));
								if (!(num73 >= num72))
								{
									num72 = num73;
									vQfbvxyFX = "Then chống cắt";
								}
							}
							if (input.UseSp43ShearCheck && !(foQy9pbbj4danuu0nqLg.QIgbvMLLNVN >= num72))
							{
								num72 = foQy9pbbj4danuu0nqLg.QIgbvMLLNVN;
								vQfbvxyFX = "Bu lông neo chịu cắt (SP43 sđ.4)";
							}
							foQy9pbbj4danuu0nqLg.x0hbv9RthZL = num72;
							foQy9pbbj4danuu0nqLg.VQfbvxyFX27 = vQfbvxyFX;
						}
						else
						{
							foQy9pbbj4danuu0nqLg.x0hbv9RthZL = foQy9pbbj4danuu0nqLg.xyCbbdDfmsM;
							foQy9pbbj4danuu0nqLg.VQfbvxyFX27 = "Ma sát μN";
						}
					}
					else
					{
						foQy9pbbj4danuu0nqLg.x0hbv9RthZL = 0.0;
						foQy9pbbj4danuu0nqLg.VQfbvxyFX27 = "Không có lực cắt";
					}
					list2.Add(foQy9pbbj4danuu0nqLg);
				}
				foreach (FoQy9pbbj4danuu0nqLg item3 in list2)
				{
					PinnedBaseComboResult pinnedBaseComboResult = new PinnedBaseComboResult
					{
						ComboName = item3.Force.ComboName,
						ColumnName = input.ColumnName,
						Story = input.Story,
						Location = "0.00",
						SectionText = $"{input.HeightMm:0}x{input.WebThicknessMm:0.##}+{input.FlangeWidthMm:0}x{input.FlangeThicknessMm:0.##}",
						PlateText = $"{input.PlateLengthMm:0}x{input.PlateWidthMm:0}x{input.PlateThicknessMm:0}-{input.BoltCountTotal}{input.BoltSizeName}",
						AxialKn = item3.N,
						ShearXKn = item3.Vx,
						ShearYKn = item3.Vy,
						ShearKn = item3.V,
						MomentXKnm = item3.Mx,
						MomentYKnm = item3.My,
						QMaxMpa = item3.QMax,
						QMinMpa = item3.gHybbcDIs28,
						IsPartialContact = item3.ptpbbT3Bmxv,
						BoltTensionKn = item3.P,
						BoltRatio = item3.OVnbvmhm5Rb,
						BearingRatio = item3.CK2bb3fwU8w,
						MaxMomentNmm = item3.nG4bbZMdaNi,
						TReqMm = item3.fyYbbPQB5dO,
						PlateRatio = item3.njfbbRsx7ux,
						ShearTransferRatio = item3.x0hbv9RthZL,
						FlangeWeldRatio = item3.LsHbbAiSQQ0,
						WebWeldRatio = item3.E4abbFqmbm2
					};
					pinnedBaseComboResult.Ratios["Bearing"] = item3.CK2bb3fwU8w;
					pinnedBaseComboResult.Ratios["PlateThickness"] = item3.njfbbRsx7ux;
					if (input.HasWebStiffener)
					{
						pinnedBaseComboResult.Ratios["WebStiffener"] = item3.gYCbbw5alWn;
					}
					if (input.HasFlangeStiffener)
					{
						pinnedBaseComboResult.Ratios["FlangeStiffener"] = item3.iJjbbyTLLUU;
					}
					if (input.HasWebStiffener || input.HasFlangeStiffener)
					{
						pinnedBaseComboResult.Ratios["StiffenerWeldColumn"] = Math.Max(item3.h6xbbQhSENr, item3.vxfbbSRQ0wd);
						pinnedBaseComboResult.Ratios["StiffenerWeldPlate"] = Math.Max(item3.JqQbb6u8Ulb, item3.zV6bbW1phIq);
					}
					pinnedBaseComboResult.Ratios["ColumnWeldMetal"] = item3.LsHbbAiSQQ0;
					pinnedBaseComboResult.Ratios["ColumnWeldFusion"] = item3.E4abbFqmbm2;
					pinnedBaseComboResult.Ratios["ShearTransfer"] = item3.x0hbv9RthZL;
					pinnedBaseComboResult.Ratios["BoltTension"] = item3.OVnbvmhm5Rb;
					if (!(item3.P <= 0.0) && item3.Eb > 0.0)
					{
						pinnedBaseComboResult.Ratios["PlateBendingBolt"] = item3.i2MbvR7CVpv;
					}
					pinnedBaseDesignResult2.ComboResults.Add(pinnedBaseComboResult);
				}
				int num74 = 1;
				FoQy9pbbj4danuu0nqLg foQy9pbbj4danuu0nqLg2 = bcmx5yAGIAL(list2, (FoQy9pbbj4danuu0nqLg x) => x.CK2bb3fwU8w);
				pinnedBaseDesignResult2.QMaxMpa = foQy9pbbj4danuu0nqLg2.QMax;
				pinnedBaseDesignResult2.Checks.Add(VK4x5WmuonF(num74++, "Bearing", "Ép mặt bê tông móng dưới bản đế", "qmax ≤ ψ·Rb,loc", "q = N/Ap ± 6Mx/(Bp·Lp²) ± 6My/(Lp·Bp²)", $"N = {foQy9pbbj4danuu0nqLg2.N:F2} kN; Ap = {plateWidthMm:0}×{plateLengthMm:0} = {num14:0} mm²; q = {foQy9pbbj4danuu0nqLg2.eXFbbNAi1Wo:F4}; qmax = {foQy9pbbj4danuu0nqLg2.QMax:F4}; qmin = {foQy9pbbj4danuu0nqLg2.gHybbcDIs28:F4} MPa; {text}", $"{foQy9pbbj4danuu0nqLg2.QMax:F4}", $"{num21:F3}", "MPa", foQy9pbbj4danuu0nqLg2.CK2bb3fwU8w, "TCVN 5574:2018, 8.1.5", foQy9pbbj4danuu0nqLg2.Force.ComboName, foQy9pbbj4danuu0nqLg2.ptpbbT3Bmxv ? "qmin < 0 → tiếp xúc một phần, xem lại giả thiết khớp" : null));
				foQy9pbbj4danuu0nqLg2 = bcmx5yAGIAL(list2, (FoQy9pbbj4danuu0nqLg x) => x.njfbbRsx7ux);
				pinnedBaseDesignResult2.MaxPanelMomentNmm = foQy9pbbj4danuu0nqLg2.nG4bbZMdaNi;
				pinnedBaseDesignResult2.PlateThicknessRequiredMm = foQy9pbbj4danuu0nqLg2.fyYbbPQB5dO;
				foreach (PinnedBasePlatePanelResult panel in pinnedBaseDesignResult2.Panels)
				{
					panel.IsGoverning = panel.Name == foQy9pbbj4danuu0nqLg2.nA8bbJPElO9;
				}
				foreach (vf6tEsbvJn2cVB0CiRgv item4 in list)
				{
					item4.Panel.MomentNmmPerMm = Math.Max(0.0, foQy9pbbj4danuu0nqLg2.QMax) * item4.twrbvDSq2Do;
					item4.Panel.RequiredThicknessMm = Math.Sqrt(6.0 * Math.Max(0.0, item4.Panel.MomentNmmPerMm) / Math.Max(1.0, num2 * num10));
				}
				pinnedBaseDesignResult2.Checks.Add(VK4x5WmuonF(num74++, "PlateThickness", "Bề dày bản đế thép chịu uốn theo ô", "tp,req ≤ tp", "tp,req = √(6·Mmax/(fyd·γc))", $"Ô quyết định: {foQy9pbbj4danuu0nqLg2.nA8bbJPElO9}; q = {foQy9pbbj4danuu0nqLg2.QMax:F4} MPa; Mmax = {foQy9pbbj4danuu0nqLg2.nG4bbZMdaNi:F1} N·mm/mm; fyd = {num2:F1} MPa; γc = {num10:F2} ({string_}); tp,req = √(6×{foQy9pbbj4danuu0nqLg2.nG4bbZMdaNi:F1}/({num2:F1}×{num10:F2})) = {foQy9pbbj4danuu0nqLg2.fyYbbPQB5dO:F2} mm", $"{foQy9pbbj4danuu0nqLg2.fyYbbPQB5dO:F2}", $"{plateThicknessMm:F1}", "mm", foQy9pbbj4danuu0nqLg2.njfbbRsx7ux, "8.6.2, CT (100)–(103); Bảng E.2; Bảng 1 mục 9", foQy9pbbj4danuu0nqLg2.Force.ComboName, null));
				if (input.HasWebStiffener)
				{
					foQy9pbbj4danuu0nqLg2 = bcmx5yAGIAL(list2, (FoQy9pbbj4danuu0nqLg x) => x.gYCbbw5alWn);
					pinnedBaseDesignResult2.Checks.Add(VK4x5WmuonF(num74++, "WebStiffener", "Sườn tăng cứng bụng — ứng suất tương đương", "0.87√(σ²+3τ²) ≤ fyd·γc", "qs = q·as; Ms = qs·ls²/2; Vs = qs·ls; σ = Ms/Ws; τ = Vs/Avs", $"as = {v65x50qOYpg(webStiffenerPositionsY, (0.0 - heightMm) / 2.0, heightMm / 2.0):F1} mm; qs = {foQy9pbbj4danuu0nqLg2.EKZbbD4DuVx:F2} N/mm; ls = {input.WebStiffenerWidthMm:F1}; Ms = {foQy9pbbj4danuu0nqLg2.U8sbbbEfYxh / 1000000.0:F3} kNm; Vs = {foQy9pbbj4danuu0nqLg2.wYObbv4wgr0 / 1000.0:F2} kN; σ = {foQy9pbbj4danuu0nqLg2.VOrbbB37qX2:F2}; τ = {foQy9pbbj4danuu0nqLg2.qWYbbGhth0V:F2} MPa; σeq = {foQy9pbbj4danuu0nqLg2.vuLbbhKv9bu:F2} MPa", $"{foQy9pbbj4danuu0nqLg2.vuLbbhKv9bu:F2}", $"{num2 * num11:F1}", "MPa", foQy9pbbj4danuu0nqLg2.gYCbbw5alWn, "8.2.1, CT (43a), (43b)", foQy9pbbj4danuu0nqLg2.Force.ComboName, null));
				}
				if (input.HasFlangeStiffener)
				{
					foQy9pbbj4danuu0nqLg2 = bcmx5yAGIAL(list2, (FoQy9pbbj4danuu0nqLg x) => x.iJjbbyTLLUU);
					pinnedBaseDesignResult2.Checks.Add(VK4x5WmuonF(num74++, "FlangeStiffener", "Sườn tăng cứng cánh — ứng suất tương đương", "0.87√(σ²+3τ²) ≤ fyd·γc", "qs = q·as; Ms = qs·ls²/2; Vs = qs·ls; σ = Ms/Ws; τ = Vs/Avs", $"as = {v65x50qOYpg(flangeStiffenerPositionsX, (0.0 - plateWidthMm) / 2.0, plateWidthMm / 2.0):F1} mm; qs = {foQy9pbbj4danuu0nqLg2.wZrbbrQW7l9:F2} N/mm; ls = {input.FlangeStiffenerWidthMm:F1}; Ms = {foQy9pbbj4danuu0nqLg2.R8cbbX2v4ej / 1000000.0:F3} kNm; Vs = {foQy9pbbj4danuu0nqLg2.hxdbb0teQ80 / 1000.0:F2} kN; σ = {foQy9pbbj4danuu0nqLg2.UpDbb2lO6uE:F2}; τ = {foQy9pbbj4danuu0nqLg2.fKhbbf5tDmy:F2} MPa; σeq = {foQy9pbbj4danuu0nqLg2.LafbbIZGMGl:F2} MPa", $"{foQy9pbbj4danuu0nqLg2.LafbbIZGMGl:F2}", $"{num2 * num11:F1}", "MPa", foQy9pbbj4danuu0nqLg2.iJjbbyTLLUU, "8.2.1, CT (43a), (43b)", foQy9pbbj4danuu0nqLg2.Force.ComboName, null));
				}
				if (input.HasWebStiffener || input.HasFlangeStiffener)
				{
					foQy9pbbj4danuu0nqLg2 = bcmx5yAGIAL(list2, (FoQy9pbbj4danuu0nqLg x) => Math.Max(x.h6xbbQhSENr, x.vxfbbSRQ0wd));
					double num75 = Math.Max(foQy9pbbj4danuu0nqLg2.h6xbbQhSENr, foQy9pbbj4danuu0nqLg2.vxfbbSRQ0wd);
					pinnedBaseDesignResult2.Checks.Add(VK4x5WmuonF(num74++, "StiffenerWeldColumn", "Đường hàn sườn tăng cứng liên kết cột (M + V)", "τ = √(τM² + τV²) ≤ fw·γc", "Wf = βf·Iw/(hs/2); τM = Ms/Wf; τV = Vs/(2βf·hf·lw)", $"hf = {weldSizeStiffenerMm:F1} mm; lw = hs − 10 = {input.WebStiffenerHeightMm - 10.0:F0} mm; βf = {betaF3:F2}, βs = {betaS3:F2}; τM = {foQy9pbbj4danuu0nqLg2.jmXbb8B5efX:F2}; τV = {foQy9pbbj4danuu0nqLg2.kgDbb5mMhKs:F2} MPa; fwf = {num6:F1}, fws = {num7:F1} MPa", $"{num75:F3}", "1.000", "—", num75, "14.1.17 (178)(179); 14.1.19 (182)(183)", foQy9pbbj4danuu0nqLg2.Force.ComboName, null));
					foQy9pbbj4danuu0nqLg2 = bcmx5yAGIAL(list2, (FoQy9pbbj4danuu0nqLg x) => Math.Max(x.JqQbb6u8Ulb, x.zV6bbW1phIq));
					double num76 = Math.Max(foQy9pbbj4danuu0nqLg2.JqQbb6u8Ulb, foQy9pbbj4danuu0nqLg2.zV6bbW1phIq);
					pinnedBaseDesignResult2.Checks.Add(VK4x5WmuonF(num74++, "StiffenerWeldPlate", "Đường hàn sườn tăng cứng liên kết bản đế", "qs/(2β·hf) ≤ fw·γc", "τ = qs/(2·β·hf)", $"qs = {Math.Max(foQy9pbbj4danuu0nqLg2.EKZbbD4DuVx, foQy9pbbj4danuu0nqLg2.wZrbbrQW7l9):F2} N/mm; hf = {weldSizeStiffenerMm:F1} mm; βf = {betaF3:F2}; βs = {betaS3:F2}", $"{num76:F3}", "1.000", "—", num76, "14.1.16 (176)(177)", foQy9pbbj4danuu0nqLg2.Force.ComboName, null));
				}
				foQy9pbbj4danuu0nqLg2 = bcmx5yAGIAL(list2, (FoQy9pbbj4danuu0nqLg x) => x.LsHbbAiSQQ0);
				pinnedBaseDesignResult2.Checks.Add(VK4x5WmuonF(num74++, "ColumnWeldMetal", "Đường hàn liên kết cột – bản đế (kim loại hàn)", "τf ≤ fwf·γc", "τf = N/(βf·hf·ΣLw); nhóm: τ = √((τN+τMx)²+(τV+τMy)²)", $"Nhàn = {foQy9pbbj4danuu0nqLg2.lPCbbubRTog:F2} kN ({(input.IsEndMilled ? "phay tì: chỉ kéo" : "không phay: |N|")}); cánh: Nf = {foQy9pbbj4danuu0nqLg2.cgUbb14MJ1B:F2} kN, ΣLw = {num24:F0} mm, hf = {weldSizeFlangeMm:F0} → τ = {foQy9pbbj4danuu0nqLg2.h6Mbb72owVe:F2}; bụng: V = {foQy9pbbj4danuu0nqLg2.V:F2} kN, ΣLw = {num25:F0}, hf = {weldSizeWebMm:F0} → τ = {foQy9pbbj4danuu0nqLg2.DYAbbq5QsRC:F2}; nhóm 14.1.19: τN = {foQy9pbbj4danuu0nqLg2.m7WbbEVWIeB:F2}, τV = {foQy9pbbj4danuu0nqLg2.kG9bb4gOLR3:F2}, τMx = {foQy9pbbj4danuu0nqLg2.hKXbboyZnUI:F2}, τMy = {foQy9pbbj4danuu0nqLg2.iDdbbkTYBrf:F2} → τ = {foQy9pbbj4danuu0nqLg2.b1Abbag2vwQ:F2} MPa", $"{Math.Max(Math.Max(foQy9pbbj4danuu0nqLg2.h6Mbb72owVe, foQy9pbbj4danuu0nqLg2.DYAbbq5QsRC), foQy9pbbj4danuu0nqLg2.b1Abbag2vwQ):F2}", $"{num6 * num11:F1}", "MPa", foQy9pbbj4danuu0nqLg2.LsHbbAiSQQ0, "14.1.16 (176); 14.1.19 (182a)(183); Bảng 4, 42", foQy9pbbj4danuu0nqLg2.Force.ComboName, null));
				foQy9pbbj4danuu0nqLg2 = bcmx5yAGIAL(list2, (FoQy9pbbj4danuu0nqLg x) => x.E4abbFqmbm2);
				pinnedBaseDesignResult2.Checks.Add(VK4x5WmuonF(num74++, "ColumnWeldFusion", "Đường hàn liên kết cột – bản đế (biên nóng chảy)", "τs ≤ fws·γc", "τs = N/(βs·hf·ΣLw)", $"βs = {betaS:F2}; cánh τ = {foQy9pbbj4danuu0nqLg2.I5EbbO0qKvc:F2}; bụng τ = {foQy9pbbj4danuu0nqLg2.ajSbbgSYKb9:F2}; nhóm τ = {foQy9pbbj4danuu0nqLg2.eWJbbKTkDc2:F2} MPa; fws = 0.45·fu = {num7:F1} MPa", $"{Math.Max(Math.Max(foQy9pbbj4danuu0nqLg2.I5EbbO0qKvc, foQy9pbbj4danuu0nqLg2.ajSbbgSYKb9), foQy9pbbj4danuu0nqLg2.eWJbbKTkDc2):F2}", $"{num7 * num11:F1}", "MPa", foQy9pbbj4danuu0nqLg2.E4abbFqmbm2, "14.1.16 (177); 14.1.19 (182b)", foQy9pbbj4danuu0nqLg2.Force.ComboName, null));
				double num77 = Math.Min(flangeThicknessMm, plateThicknessMm);
				double num78 = Math.Max(flangeThicknessMm, plateThicknessMm);
				double num79 = Math.Min(webThicknessMm, plateThicknessMm);
				double num80 = Math.Max(webThicknessMm, plateThicknessMm);
				double num81 = PinnedBaseCoefficientHelper.isWx5xyEVxK(num78, num77, input.WeldMethod, bool_0: true);
				double num82 = PinnedBaseCoefficientHelper.isWx5xyEVxK(num80, num79, input.WeldMethod, bool_0: true);
				double num83 = 1.2 * num77;
				double num84 = 1.2 * num79;
				double val = 0.0;
				StringBuilder stringBuilder = new StringBuilder();
				val = Math.Max(val, Kkxx5SFXI6y(num81, weldSizeFlangeMm));
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder3 = stringBuilder2;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(33, 5, stringBuilder2);
				handler.AppendLiteral("Cánh: hf = ");
				handler.AppendFormatted(weldSizeFlangeMm, "F0");
				handler.AppendLiteral(" ∈ [");
				handler.AppendFormatted(num81, "F0");
				handler.AppendLiteral("; ");
				handler.AppendFormatted(num83, "F1");
				handler.AppendLiteral("] (T = ");
				handler.AppendFormatted(num78, "F0");
				handler.AppendLiteral(", t = ");
				handler.AppendFormatted(num77, "F0");
				handler.AppendLiteral("); ");
				stringBuilder3.Append(ref handler);
				val = Math.Max(val, Kkxx5SFXI6y(weldSizeFlangeMm, num83));
				val = Math.Max(val, Kkxx5SFXI6y(num82, weldSizeWebMm));
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder4 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(33, 5, stringBuilder2);
				handler.AppendLiteral("Bụng: hf = ");
				handler.AppendFormatted(weldSizeWebMm, "F0");
				handler.AppendLiteral(" ∈ [");
				handler.AppendFormatted(num82, "F0");
				handler.AppendLiteral("; ");
				handler.AppendFormatted(num84, "F1");
				handler.AppendLiteral("] (T = ");
				handler.AppendFormatted(num80, "F0");
				handler.AppendLiteral(", t = ");
				handler.AppendFormatted(num79, "F0");
				handler.AppendLiteral("); ");
				stringBuilder4.Append(ref handler);
				val = Math.Max(val, Kkxx5SFXI6y(weldSizeWebMm, num84));
				double num85 = Math.Max(40.0, 4.0 * Math.Max(weldSizeFlangeMm, weldSizeWebMm));
				double num86 = Math.Min(num23, Math.Min(num22, num25 / 2.0));
				val = Math.Max(val, Kkxx5SFXI6y(num85, num86));
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder5 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(30, 2, stringBuilder2);
				handler.AppendLiteral("Lw,min = ");
				handler.AppendFormatted(num86, "F0");
				handler.AppendLiteral(" ≥ max(4hf; 40) = ");
				handler.AppendFormatted(num85, "F0");
				handler.AppendLiteral(" mm");
				stringBuilder5.Append(ref handler);
				if (input.HasWebStiffener || input.HasFlangeStiffener)
				{
					double val2 = Math.Max(input.HasWebStiffener ? input.WebStiffenerThicknessMm : 0.0, (!input.HasFlangeStiffener) ? 0.0 : input.FlangeStiffenerThicknessMm);
					double val3 = Math.Min(input.HasWebStiffener ? input.WebStiffenerThicknessMm : 999.0, input.HasFlangeStiffener ? input.FlangeStiffenerThicknessMm : 999.0);
					double double_4 = Math.Max(val2, plateThicknessMm);
					double num87 = Math.Min(val3, plateThicknessMm);
					double num88 = PinnedBaseCoefficientHelper.isWx5xyEVxK(double_4, num87, input.WeldMethod, bool_0: true);
					double num89 = 1.2 * num87;
					val = Math.Max(val, Kkxx5SFXI6y(num88, weldSizeStiffenerMm));
					val = Math.Max(val, Kkxx5SFXI6y(weldSizeStiffenerMm, num89));
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder6 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(20, 3, stringBuilder2);
					handler.AppendLiteral("; Sườn: hf = ");
					handler.AppendFormatted(weldSizeStiffenerMm, "F0");
					handler.AppendLiteral(" ∈ [");
					handler.AppendFormatted(num88, "F0");
					handler.AppendLiteral("; ");
					handler.AppendFormatted(num89, "F1");
					handler.AppendLiteral("]");
					stringBuilder6.Append(ref handler);
				}
				pinnedBaseDesignResult2.Checks.Add(VK4x5WmuonF(num74++, "WeldDetailing", "Cấu tạo kích thước đường hàn góc", "hf,min ≤ hf ≤ 1.2·tmin; Lw ≥ 4hf, ≥ 40", "Bảng 41 (hf,min theo T); 14.1.7 a), c)", stringBuilder.ToString(), $"{val:F3}", "1.000", "—", val, "14.1.7; Bảng 41", "—", null));
				foQy9pbbj4danuu0nqLg2 = bcmx5yAGIAL(list2, (FoQy9pbbj4danuu0nqLg x) => x.xyCbbdDfmsM);
				pinnedBaseDesignResult2.FrictionCapacityKn = foQy9pbbj4danuu0nqLg2.LfVbbYaZoKH;
				foQy9pbbj4danuu0nqLg3 = bcmx5yAGIAL(list2, (FoQy9pbbj4danuu0nqLg x) => x.x0hbv9RthZL);
				pinnedBaseDesignResult2.ShearCapacityKn = ((foQy9pbbj4danuu0nqLg3.x0hbv9RthZL <= 0.0) ? foQy9pbbj4danuu0nqLg2.LfVbbYaZoKH : (foQy9pbbj4danuu0nqLg3.V / foQy9pbbj4danuu0nqLg3.x0hbv9RthZL));
				bool flag = foQy9pbbj4danuu0nqLg3.x0hbv9RthZL <= 1.0;
				pinnedBaseDesignResult2.Checks.Add(VK4x5WmuonF(num74++, "Friction", "Chống trượt ngang — ma sát tiếp xúc μ·Nmin", "V ≤ μ·N", "V = √(Vx²+Vy²); Vfr = μ·N (N nén cùng tổ hợp)", $"Vx = {foQy9pbbj4danuu0nqLg2.Vx:F2}, Vy = {foQy9pbbj4danuu0nqLg2.Vy:F2} → V = {foQy9pbbj4danuu0nqLg2.V:F3} kN; N = {foQy9pbbj4danuu0nqLg2.N:F2} kN; μ = {num46:F2}; μN = {foQy9pbbj4danuu0nqLg2.LfVbbYaZoKH:F3} kN", $"{foQy9pbbj4danuu0nqLg2.V:F3}", $"{foQy9pbbj4danuu0nqLg2.LfVbbYaZoKH:F3}", "kN", foQy9pbbj4danuu0nqLg2.xyCbbdDfmsM, "Phụ lục L, L.4.8 (μ = 0.25)", foQy9pbbj4danuu0nqLg2.Force.ComboName, ((foQy9pbbj4danuu0nqLg2.xyCbbdDfmsM > 1.0) & flag) ? "Ma sát không đủ, lực cắt do cơ chế khác chịu" : null, (!((foQy9pbbj4danuu0nqLg2.xyCbbdDfmsM > 1.0) & flag)) ? ((PinnedBaseCheckState?)null) : new PinnedBaseCheckState?(PinnedBaseCheckState.Review)));
				foQy9pbbj4danuu0nqLg2 = bcmx5yAGIAL(list2, (FoQy9pbbj4danuu0nqLg x) => x.F0);
				pinnedBaseDesignResult2.PretensionF0Kn = foQy9pbbj4danuu0nqLg2.F0;
				pinnedBaseDesignResult2.Checks.Add(VK4x5WmuonF(num74++, "Pretension", "Lực siết ban đầu bu lông neo yêu cầu", "F0 = F + F1/k", "F = " + ((num44 != 1.1) ? "0.75P" : "1.10P") + "; F1 = k(V − Nμ)/(nμ); F0 = F + F1/k", $"P = {foQy9pbbj4danuu0nqLg2.P:F2} kN → F = {foQy9pbbj4danuu0nqLg2.hksbbp3Bbx2:F2} kN; k = {num45:F1} (Bảng L.1); F1 = {foQy9pbbj4danuu0nqLg2.F1:F2} kN; F0 = {foQy9pbbj4danuu0nqLg2.F0:F2} kN/bu lông", $"{foQy9pbbj4danuu0nqLg2.F0:F2}", "—", "kN", 0.0, "L.4.1; L.4.8 (L.6); L.4.9 (L.7)", foQy9pbbj4danuu0nqLg2.Force.ComboName, "Giá trị xuất lên bản vẽ", PinnedBaseCheckState.NotRequired));
				foQy9pbbj4danuu0nqLg2 = bcmx5yAGIAL(list2, (FoQy9pbbj4danuu0nqLg x) => x.cwJbbzWplXK);
				pinnedBaseDesignResult2.Checks.Add(VK4x5WmuonF(num74++, "FrictionL410", "Chống trượt ngang — ma sát kết hợp lực siết (L.4.10)", "V ≤ μ(n·Asa·fba/4 + N)", "CT (L.9); n = số bu lông phía chịu nén", $"n = {input.BoltsCompressionSideCount}; Asa = {boltAsaMm:F0} mm²; fba = {num4:F0} MPa; N = {foQy9pbbj4danuu0nqLg2.N:F2} kN → μ(n·Asa·fba/4 + N) = {foQy9pbbj4danuu0nqLg2.qYebbtiALxe:F2} kN", $"{foQy9pbbj4danuu0nqLg2.V:F3}", $"{foQy9pbbj4danuu0nqLg2.qYebbtiALxe:F2}", "kN", foQy9pbbj4danuu0nqLg2.cwJbbzWplXK, "L.4.10, CT (L.9)", foQy9pbbj4danuu0nqLg2.Force.ComboName, (!((foQy9pbbj4danuu0nqLg2.cwJbbzWplXK > 1.0) & flag)) ? null : "Không đạt riêng lẻ, cơ chế khác chịu", (!((foQy9pbbj4danuu0nqLg2.cwJbbzWplXK > 1.0) & flag)) ? ((PinnedBaseCheckState?)null) : new PinnedBaseCheckState?(PinnedBaseCheckState.Review)));
				if (input.HasShearKey)
				{
					foQy9pbbj4danuu0nqLg2 = bcmx5yAGIAL(list2, (FoQy9pbbj4danuu0nqLg x) => x.rwgbvsAeQpb);
					double num90 = input.ShearKeyDepthMm - input.GroutThicknessMm;
					pinnedBaseDesignResult2.Checks.Add(VK4x5WmuonF(num74++, "KeyBearing", "Then chống cắt — ép mặt lên bê tông móng", "Vkey/(bkey·heff) ≤ ψ·Rb,loc", "heff = hkey − tgrout", $"Vkey = {Math.Max(foQy9pbbj4danuu0nqLg2.UIEbvV3pSkl, foQy9pbbj4danuu0nqLg2.axmbvn2VTFm):F2} kN; bkey = {input.ShearKeyWidthMm:F0}; heff = {input.ShearKeyDepthMm:F0} − {input.GroutThicknessMm:F0} = {num90:F0} mm; σ = {foQy9pbbj4danuu0nqLg2.PU0bveT2k4U:F3} MPa", $"{foQy9pbbj4danuu0nqLg2.PU0bveT2k4U:F3}", $"{num21:F3}", "MPa", foQy9pbbj4danuu0nqLg2.rwgbvsAeQpb, "TCVN 5574:2018, 8.1.5", foQy9pbbj4danuu0nqLg2.Force.ComboName, (num90 > 0.0) ? null : "Then chưa ngập vào bê tông (heff ≤ 0)"));
					foQy9pbbj4danuu0nqLg2 = bcmx5yAGIAL(list2, (FoQy9pbbj4danuu0nqLg x) => x.YKqbvHW33ep);
					pinnedBaseDesignResult2.Checks.Add(VK4x5WmuonF(num74++, "KeyBendShear", "Then chống cắt — uốn và cắt bản then", "0.87√(σ²+3τ²) ≤ fyd·γc; τ ≤ fv·γc", "Mkey = Vkey·(tgrout + heff/2); W = bkey·tkey²/6; Av = bkey·tkey", $"Mkey = {foQy9pbbj4danuu0nqLg2.v0Obvimfm6n / 1000000.0:F3} kNm; σ = {foQy9pbbj4danuu0nqLg2.QbNbvLILn6Z:F2}; τ = {foQy9pbbj4danuu0nqLg2.q4VbvCQiD8t:F2} MPa; tkey = {input.ShearKeyThicknessMm:F0} mm", $"{foQy9pbbj4danuu0nqLg2.YKqbvHW33ep:F3}", "1.000", "—", foQy9pbbj4danuu0nqLg2.YKqbvHW33ep, "8.2.1 (43a)(43b)", foQy9pbbj4danuu0nqLg2.Force.ComboName, null));
					foQy9pbbj4danuu0nqLg2 = bcmx5yAGIAL(list2, (FoQy9pbbj4danuu0nqLg x) => x.mMfbvUGxrSK);
					pinnedBaseDesignResult2.Checks.Add(VK4x5WmuonF(num74++, "KeyWeld", "Đường hàn liên kết then chống cắt với bản đế", "√(τM²+τV²) ≤ fw·γc", "2 đường hàn dọc bkey; τV = Vkey/(2β·hf·lw); τM = Mkey/((tkey+hf)·β·hf·lw)", $"hf = {input.ShearKeyWeldSizeMm:F0} mm; lw = {input.ShearKeyWidthMm - 10.0:F0} mm; βf = {betaF4:F2}, βs = {betaS4:F2}", $"{foQy9pbbj4danuu0nqLg2.mMfbvUGxrSK:F3}", "1.000", "—", foQy9pbbj4danuu0nqLg2.mMfbvUGxrSK, "14.1.17; 14.1.19", foQy9pbbj4danuu0nqLg2.Force.ComboName, null));
				}
				if (input.UseSp43ShearCheck)
				{
					foQy9pbbj4danuu0nqLg2 = bcmx5yAGIAL(list2, (FoQy9pbbj4danuu0nqLg x) => x.QIgbvMLLNVN);
					pinnedBaseDesignResult2.Checks.Add(VK4x5WmuonF(num74++, "Sp43Shear", "Bu lông neo chịu cắt (SP 43.13330.2012 sđ.4)", "V ≤ 0.6·Asa·fba·n", "Vmax = 0.6·Asa·fba·n", $"Asa = {boltAsaMm:F0}; fba = {num4:F0}; n = {count} → Vmax = {foQy9pbbj4danuu0nqLg2.uPxbvlgS9Jy:F2} kN", $"{foQy9pbbj4danuu0nqLg2.V:F3}", $"{foQy9pbbj4danuu0nqLg2.uPxbvlgS9Jy:F2}", "kN", foQy9pbbj4danuu0nqLg2.QIgbvMLLNVN, "SP 43.13330.2012 sđ.4 (TIÊU CHUẨN BỔ SUNG — không phải TCVN 5575)", foQy9pbbj4danuu0nqLg2.Force.ComboName, "Chỉ dùng khi hồ sơ viện dẫn rõ tiêu chuẩn bổ sung"));
				}
				pinnedBaseDesignResult2.Checks.Add(VK4x5WmuonF(num74++, "ShearTransfer", "Chống trượt ngang liên kết chân cột (cơ chế quyết định)", "ratio ≤ 1", "Ma sát → (L.4.10 | then | SP43): chọn cơ chế đạt tốt nhất", $"Tổ hợp {foQy9pbbj4danuu0nqLg3.Force.ComboName}: V = {foQy9pbbj4danuu0nqLg3.V:F3} kN; cơ chế: {foQy9pbbj4danuu0nqLg3.VQfbvxyFX27}", $"{foQy9pbbj4danuu0nqLg3.x0hbv9RthZL:F3}", "1.000", "—", foQy9pbbj4danuu0nqLg3.x0hbv9RthZL, "L.4.8–L.4.10", foQy9pbbj4danuu0nqLg3.Force.ComboName, (!flag) ? "Bổ sung then chống cắt hoặc tăng lực siết/bu lông" : null));
				foQy9pbbj4danuu0nqLg2 = bcmx5yAGIAL(list2, (FoQy9pbbj4danuu0nqLg x) => x.OVnbvmhm5Rb);
				pinnedBaseDesignResult2.MaxBoltTensionKn = list2.Max((FoQy9pbbj4danuu0nqLg x) => x.P);
				bool flag2 = pinnedBaseDesignResult2.MaxBoltTensionKn > 1E-06;
				pinnedBaseDesignResult2.Checks.Add(VK4x5WmuonF(num74++, "BoltTension", "Khả năng chịu kéo bu lông neo", "Asa ≥ k0·P/fba", "P = −N/n + Mx·y1/Σyi² + My·x1/Σxi² (L.3); Asa,req = k0·P/(fba·γb)", $"n = {count}; N = {foQy9pbbj4danuu0nqLg2.N:F2} kN; Mx = {foQy9pbbj4danuu0nqLg2.Mx:F2}, My = {foQy9pbbj4danuu0nqLg2.My:F2} kNm; y1 = {num35:F0}, x1 = {num36:F0} mm → P = {foQy9pbbj4danuu0nqLg2.P:F2} kN; k0 = {num43:F2}; fba = 0.8×{input.AnchorFyMpa:F0} = {num4:F0} MPa; γb = {num47:F2}; Asa,req = {foQy9pbbj4danuu0nqLg2.HKIbvNg6Aru:F1} mm²", $"{foQy9pbbj4danuu0nqLg2.HKIbvNg6Aru:F1}", $"{boltAsaMm:F0}", "mm²", foQy9pbbj4danuu0nqLg2.OVnbvmhm5Rb, "6.5 CT (1); L.4.2 CT (L.1); L.4.5 CT (L.3)", foQy9pbbj4danuu0nqLg2.Force.ComboName, flag2 ? null : "Không có tổ hợp gây kéo → bu lông cấu tạo (L.2.3)", flag2 ? ((PinnedBaseCheckState?)null) : new PinnedBaseCheckState?(PinnedBaseCheckState.NotRequired)));
				if (input.LoadNature == PinnedBaseLoadNature.Dynamic)
				{
					foQy9pbbj4danuu0nqLg2 = bcmx5yAGIAL(list2, (FoQy9pbbj4danuu0nqLg x) => x.lyYbvj3wB3g);
					pinnedBaseDesignResult2.Checks.Add(VK4x5WmuonF(num74++, "BoltFatigue", "Bu lông neo — kiểm tra mỏi (tải động)", "Asa ≥ χ·ζ·α·P/(1.8·fba)", "CT (L.2); χ Bảng L.1; ζ Bảng L.2; α Bảng L.3", $"χ = {PinnedBaseCoefficientHelper.jEPx5TBvVQ2(input.AnchorType):F2}; ζ = {PinnedBaseCoefficientHelper.Zeta(input.BoltDiameterMm):F2}; α = {PinnedBaseCoefficientHelper.Xsix53AlaGs(input.LoadCyclesMillions):F2} ({input.LoadCyclesMillions:F2}×10⁶ chu kỳ); P = {foQy9pbbj4danuu0nqLg2.P:F2} kN → Asa,req = {foQy9pbbj4danuu0nqLg2.HvObvcfIsvF:F1} mm²", $"{foQy9pbbj4danuu0nqLg2.HvObvcfIsvF:F1}", $"{boltAsaMm:F0}", "mm²", foQy9pbbj4danuu0nqLg2.lyYbvj3wB3g, "L.4.3, CT (L.2)", foQy9pbbj4danuu0nqLg2.Force.ComboName, null, flag2 ? ((PinnedBaseCheckState?)null) : new PinnedBaseCheckState?(PinnedBaseCheckState.NotRequired)));
				}
				foQy9pbbj4danuu0nqLg2 = bcmx5yAGIAL(list2, (FoQy9pbbj4danuu0nqLg x) => x.i2MbvR7CVpv);
				List<PinnedBaseCheckItem> checks = pinnedBaseDesignResult2.Checks;
				int int_ = num74++;
				string string_2 = $"eb = {num39:F1} mm; beff = {num41:F1} mm; P = {foQy9pbbj4danuu0nqLg2.P:F2} kN → Mb = {foQy9pbbj4danuu0nqLg2.FaAbv3PAiTw / 1000.0:F1} kN·mm; tp,req = {foQy9pbbj4danuu0nqLg2.RURbvZp6QBJ:F2} mm; teff = {num42:F2} mm{((!input.HasWasherPlate) ? "" : $" (bản đệm {input.WasherPlateThicknessMm:F0} mm)")}";
				string string_3 = $"{foQy9pbbj4danuu0nqLg2.RURbvZp6QBJ:F2}";
				string string_4 = $"{num42:F2}";
				double i2MbvR7CVpv = foQy9pbbj4danuu0nqLg2.i2MbvR7CVpv;
				string comboName = foQy9pbbj4danuu0nqLg2.Force.ComboName;
				string string_5;
				if (flag2)
				{
					string_5 = ((num39 > 0.0) ? null : "Bu lông nằm trên đường gối, không uốn bản");
				}
				else
				{
					string_5 = "Không có lực kéo bu lông";
				}
				checks.Add(VK4x5WmuonF(int_, "PlateBendingBolt", "Bề dày bản đế thép chịu uốn do lực kéo bu lông", "tp,req ≤ teff", "Mb = P·eb; beff = min(2eb + d0; s); tp,req = √(6Mb/(beff·fyd·γc)); teff = √(tp² + twp²)", string_2, string_3, string_4, "mm", i2MbvR7CVpv, "8.6.2 (100) áp dụng dải bản", comboName, string_5, (!flag2 || num39 <= 0.0) ? new PinnedBaseCheckState?(PinnedBaseCheckState.NotRequired) : ((PinnedBaseCheckState?)null)));
				double num91 = PinnedBaseCoefficientHelper.PA7x5Zg2YuK(input.AnchorType, input.BoltDiameterMm, flag2, out var string_6);
				double num92 = num91 * input.BoltDiameterMm;
				double num93;
				if ((input.AnchorType == PinnedBaseAnchorType.Straight || input.AnchorType == PinnedBaseAnchorType.Cone) && !(input.BoltDiameterMm < 24.0))
				{
					num93 = 1.0;
				}
				else
				{
					num93 = ((!(input.RbtMpa > 0.0)) ? 1.0 : (0.66 / input.RbtMpa));
				}
				double num94 = num4 / 188.0;
				double num95 = (pinnedBaseDesignResult2.EmbedmentRequiredMm = num92 * num93 * num94);
				double double_5 = Kkxx5SFXI6y(num95, input.EmbedmentDepthMm);
				pinnedBaseDesignResult2.Checks.Add(VK4x5WmuonF(num74++, "Embedment", "Chiều sâu chôn ngàm bu lông neo trong bê tông", "H0 ≤ Hthiết kế", "H0 = H·m1·m2; m1 = Rbt(B12.5)/Rbt; m2 = fba/fba(S235C)", $"{string_6}: H = {num91:F0}×{input.BoltDiameterMm:F0} = {num92:F0} mm; m1 = {0.66:F2}/{input.RbtMpa:F3} = {num93:F3}; m2 = {num4:F0}/{188.0:F0} = {num94:F3}; H0 = {num95:F0} mm", $"{num95:F0}", $"{input.EmbedmentDepthMm:F0}", "mm", double_5, "L.5.1 CT (L.10); Bảng L.1; L.5.2", "—", null));
				double num97 = PinnedBaseCoefficientHelper.AHhx5PSedQb(input.AnchorType) * input.BoltDiameterMm;
				double num98 = Math.Max(PinnedBaseCoefficientHelper.gD6x5RfSF8t(input.AnchorType) * input.BoltDiameterMm, PinnedBaseCoefficientHelper.gKRx5JmQPLr(input.BoltDiameterMm));
				double val4 = 0.0;
				StringBuilder stringBuilder7 = new StringBuilder();
				if (!(num40 >= double.MaxValue))
				{
					val4 = Math.Max(val4, Kkxx5SFXI6y(num97, num40));
					stringBuilder2 = stringBuilder7;
					StringBuilder stringBuilder8 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(12, 2, stringBuilder2);
					handler.AppendLiteral("s = ");
					handler.AppendFormatted(num40, "F0");
					handler.AppendLiteral(" ≥ ");
					handler.AppendFormatted(num97, "F0");
					handler.AppendLiteral(" mm; ");
					stringBuilder8.Append(ref handler);
				}
				val4 = Math.Max(val4, Kkxx5SFXI6y(num98, input.FoundationEdgeDistanceMm));
				stringBuilder2 = stringBuilder7;
				StringBuilder stringBuilder9 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(26, 4, stringBuilder2);
				handler.AppendLiteral("cedge = ");
				handler.AppendFormatted(input.FoundationEdgeDistanceMm, "F0");
				handler.AppendLiteral(" ≥ max(");
				handler.AppendFormatted(PinnedBaseCoefficientHelper.gD6x5RfSF8t(input.AnchorType), "F0");
				handler.AppendLiteral("db; ");
				handler.AppendFormatted(PinnedBaseCoefficientHelper.gKRx5JmQPLr(input.BoltDiameterMm), "F0");
				handler.AppendLiteral(") = ");
				handler.AppendFormatted(num98, "F0");
				handler.AppendLiteral(" mm");
				stringBuilder9.Append(ref handler);
				pinnedBaseDesignResult2.Checks.Add(VK4x5WmuonF(num74++, "BoltSpacing", "Cấu tạo khoảng cách bu lông neo và mép móng", "s ≥ s,min; cedge ≥ c,min", "Bảng L.1 mục 4, 5; L.5.3", stringBuilder7.ToString(), $"{val4:F3}", "1.000", "—", val4, "Bảng L.1; L.5.3", "—", null));
				double val5 = 0.0;
				List<string> list3 = new List<string>();
				double num99 = Math.Max(input.MinPlateThicknessMm, flangeThicknessMm);
				val5 = Math.Max(val5, Kkxx5SFXI6y(num99, plateThicknessMm));
				list3.Add($"tp = {plateThicknessMm:F0} ≥ max(tp,min = {input.MinPlateThicknessMm:F0}; tf = {flangeThicknessMm:F0}) = {num99:F0} mm");
				foreach (Tuple<double, double> item5 in boltCoordinates)
				{
					if (!(Math.Abs(item5.Item1) + input.BoltHoleDiameterMm / 2.0 <= plateWidthMm / 2.0) || Math.Abs(item5.Item2) + input.BoltHoleDiameterMm / 2.0 > plateLengthMm / 2.0)
					{
						val5 = Math.Max(val5, 1.5);
						list3.Add("Lỗ bu lông vượt ra ngoài mép bản đế");
						break;
					}
				}
				double val6 = plateWidthMm / 2.0 - num36;
				double val7 = plateLengthMm / 2.0 - num35;
				double num100 = 1.5 * input.BoltDiameterMm;
				if (!(Math.Min(val6, val7) >= num100))
				{
					val5 = Math.Max(val5, Kkxx5SFXI6y(num100, Math.Max(1E-06, Math.Min(val6, val7))));
					list3.Add($"Khoảng cách bu lông – mép bản đế {Math.Min(val6, val7):F0} < 1.5db = {num100:F0} mm");
				}
				if (!(num35 <= heightMm / 4.0))
				{
					pinnedBaseDesignResult2.Warnings.Add($"Bu lông đặt xa trục bụng (y1 = {num35:F0} > H/4 = {heightMm / 4.0:F0} mm) → liên kết có xu hướng truyền mô-men, xem lại giả thiết khớp.");
				}
				if (list2.Any((FoQy9pbbj4danuu0nqLg x) => x.ptpbbT3Bmxv))
				{
					pinnedBaseDesignResult2.Warnings.Add("Có tổ hợp gây tiếp xúc một phần (qmin < 0): mô-men dư đáng kể, cân nhắc bài toán chân cột chịu mô-men (L.4.7).");
				}
				if (list2.All((FoQy9pbbj4danuu0nqLg x) => !(Math.Abs(x.Force.MomentXKnm) >= 1E-06) && Math.Abs(x.Force.MomentYKnm) < 1E-06) && !(input.ForceOffsetZMm <= 0.0))
				{
					pinnedBaseDesignResult2.Warnings.Add("Mx = My = 0 ở mọi tổ hợp nhưng có offset z → mô-men do V·z đã được cộng vào.");
				}
				double num101 = list2.Max((FoQy9pbbj4danuu0nqLg x) => Math.Abs(x.N));
				double val8 = 2.0 * flangeWidthMm * flangeThicknessMm + (heightMm - 2.0 * flangeThicknessMm) * webThicknessMm;
				if (!(num101 * 1000.0 / Math.Max(1.0, val8) >= 0.5))
				{
					pinnedBaseDesignResult2.Warnings.Add($"Lực dọc rất nhỏ so với tiết diện cột (σ ≈ {num101 * 1000.0 / Math.Max(1.0, val8):F2} MPa) — kiểm tra đơn vị kN/N hoặc tổ hợp đầu vào.");
				}
				if (input.AnchorType == PinnedBaseAnchorType.Straight)
				{
					pinnedBaseDesignResult2.Warnings.Add("Bu lông thẳng lắp vào lỗ khoan: không dùng cho cột nhà có cầu trục, nhà cao tầng, công trình cao chịu gió (L.2.3).");
				}
				if (!(num12 >= 1.5 * input.BoltDiameterMm) || num13 < 1.5 * input.BoltDiameterMm)
				{
					pinnedBaseDesignResult2.Warnings.Add($"Vươn bản đế nhỏ (cx = {num12:F0}, cy = {num13:F0} mm) — kiểm tra khoảng quay đai ốc/bản đệm và đường hàn.");
				}
				if (num9 != 1.0)
				{
					list3.Add($"γc cột (Bảng 1 mục 2/3) = {num9:F2} nhân đồng thời với γc bản đế (Chú thích 3)");
				}
				pinnedBaseDesignResult2.Checks.Add(VK4x5WmuonF(num74++, "Detailing", "Cấu tạo chung liên kết chân cột khớp", "tp ≥ tp,min; bu lông trong bản; mép ≥ 1.5db", "Kiểm tra cấu tạo", string.Join("; ", list3), $"{val5:F3}", "1.000", "—", val5, "Cấu tạo (8.6.1; Phụ lục L)", "—", null));
				source = pinnedBaseDesignResult2.Checks.Where((PinnedBaseCheckItem c) => c.State != PinnedBaseCheckState.NotRequired && c.State != PinnedBaseCheckState.Review).ToList();
				PinnedBaseCheckItem pinnedBaseCheckItem2 = source.OrderByDescending((PinnedBaseCheckItem c) => c.Ratio).FirstOrDefault();
				pinnedBaseDesignResult2.MaxRatio = pinnedBaseCheckItem2?.Ratio ?? 0.0;
				pinnedBaseDesignResult2.MaxRatioCheckName = ((pinnedBaseCheckItem2 != null) ? $"{pinnedBaseCheckItem2.Name} ({pinnedBaseCheckItem2.Ratio:P1})" : "—");
				if (pinnedBaseCheckItem2 != null)
				{
					obj = pinnedBaseCheckItem2.ComboName;
					if (obj != null)
					{
						goto IL_42bc;
					}
				}
				else
				{
					obj = null;
				}
				obj = "—";
				goto IL_42bc;
			}
			pinnedBaseDesignResult2.OverallText = "THIẾU NỘI LỰC";
			pinnedBaseDesignResult2.Warnings.Add("Chưa có tổ hợp nội lực. Hãy lấy từ ETABS hoặc nhập tay ít nhất một tổ hợp.");
			return pinnedBaseDesignResult2;
		}
		throw new ArgumentNullException("input");
		IL_42bc:
		pinnedBaseDesignResult2.GoverningComboName = (string)obj;
		pinnedBaseDesignResult2.IsPass = source.All((PinnedBaseCheckItem c) => c.Ratio <= 1.000000001);
		pinnedBaseDesignResult2.OverallText = ((!pinnedBaseDesignResult2.IsPass) ? "KHÔNG ĐẠT" : "ĐẠT");
		if (list2.Any((FoQy9pbbj4danuu0nqLg c) => c.ptpbbT3Bmxv || Math.Abs(c.Force.TorsionKnm) > 1E-06))
		{
			pinnedBaseDesignResult2.IsPass = false;
			pinnedBaseDesignResult2.OverallText = "CẦN KIỂM TRA MÔ HÌNH";
			pinnedBaseDesignResult2.Warnings.Add("Tiếp xúc một phần hoặc xoắn: kết quả sơ bộ không đủ để kết luận chân cột khớp đạt.");
		}
		L4Sx58tJemr(input, pinnedBaseDesignResult2, list2, list, num2, num3, num4, num6, num7, num5, num10, string_, text, num21, num24, num25, num43, num45, num46, (string)(object)foQy9pbbj4danuu0nqLg3);
		return pinnedBaseDesignResult2;
	}

	public static void Id0x56wUO3l(PinnedBaseDesignInput pinnedBaseDesignInput_0)
	{
		foreach (PropertyInfo item in from p in typeof(PinnedBaseDesignInput).GetProperties()
			where p.PropertyType == typeof(double)
			select p)
		{
			double d = (double)item.GetValue(pinnedBaseDesignInput_0, null);
			if (double.IsNaN(d) || double.IsInfinity(d))
			{
				throw new ArgumentException("Giá trị không hữu hạn: " + item.Name);
			}
		}
		if (!(pinnedBaseDesignInput_0.HeightMm > 2.0 * pinnedBaseDesignInput_0.FlangeThicknessMm) || pinnedBaseDesignInput_0.FlangeWidthMm <= pinnedBaseDesignInput_0.WebThicknessMm || pinnedBaseDesignInput_0.FlangeThicknessMm <= 0.0 || pinnedBaseDesignInput_0.WebThicknessMm <= 0.0 || pinnedBaseDesignInput_0.PlateThicknessMm <= 0.0 || pinnedBaseDesignInput_0.PlateLengthMm < pinnedBaseDesignInput_0.HeightMm || !(pinnedBaseDesignInput_0.PlateWidthMm >= pinnedBaseDesignInput_0.FlangeWidthMm))
		{
			throw new ArgumentException("Tiết diện H hoặc kích thước bản đế không hợp lệ; bản đế phải phủ tiết diện cột.");
		}
		if (!(pinnedBaseDesignInput_0.FyMpa > 0.0) || pinnedBaseDesignInput_0.FuMpa < pinnedBaseDesignInput_0.FyMpa || pinnedBaseDesignInput_0.GammaM <= 0.0 || pinnedBaseDesignInput_0.RbMpa <= 0.0 || pinnedBaseDesignInput_0.RbtMpa <= 0.0 || pinnedBaseDesignInput_0.AnchorFyMpa <= 0.0 || pinnedBaseDesignInput_0.BoltAsaMm2 <= 0.0 || pinnedBaseDesignInput_0.BoltDiameterMm <= 0.0 || pinnedBaseDesignInput_0.EmbedmentDepthMm <= 0.0 || pinnedBaseDesignInput_0.WeldSizeFlangeMm <= 0.0 || pinnedBaseDesignInput_0.WeldSizeWebMm <= 0.0 || !(pinnedBaseDesignInput_0.FwunMpa > 0.0))
		{
			throw new ArgumentException("Cường độ, hệ số, đường kính, diện tích ren, chiều sâu neo và kích thước hàn phải dương.");
		}
		if (pinnedBaseDesignInput_0.BoltCountX > 20 || pinnedBaseDesignInput_0.BoltCountY > 20 || pinnedBaseDesignInput_0.WebStiffenerCount > 20 || pinnedBaseDesignInput_0.FlangeStiffenerCount > 20 || (pinnedBaseDesignInput_0.BoltCountX > 1 && pinnedBaseDesignInput_0.BoltSpacingXMm <= 0.0) || (pinnedBaseDesignInput_0.BoltCountY > 1 && pinnedBaseDesignInput_0.BoltSpacingYMm <= 0.0))
		{
			throw new ArgumentException("Số lượng vượt phạm vi 1–20 hoặc khoảng cách bu lông không hợp lệ.");
		}
		if (!pinnedBaseDesignInput_0.HasShearKey || (pinnedBaseDesignInput_0.ShearKeyDepthMm > pinnedBaseDesignInput_0.GroutThicknessMm && !(pinnedBaseDesignInput_0.ShearKeyWidthMm <= 0.0) && !(pinnedBaseDesignInput_0.ShearKeyThicknessMm <= 0.0) && !(pinnedBaseDesignInput_0.ShearKeyWeldSizeMm <= 0.0)))
		{
			if ((!pinnedBaseDesignInput_0.HasWebStiffener || (!(pinnedBaseDesignInput_0.WebStiffenerThicknessMm <= 0.0) && !(pinnedBaseDesignInput_0.WebStiffenerHeightMm <= 10.0) && !(pinnedBaseDesignInput_0.WebStiffenerWidthMm <= 0.0))) && (!pinnedBaseDesignInput_0.HasFlangeStiffener || (!(pinnedBaseDesignInput_0.FlangeStiffenerThicknessMm <= 0.0) && !(pinnedBaseDesignInput_0.FlangeStiffenerHeightMm <= 10.0) && !(pinnedBaseDesignInput_0.FlangeStiffenerWidthMm <= 0.0))))
			{
				if (pinnedBaseDesignInput_0.Combos.Any((PinnedBaseComboForce f) => f == null || string.IsNullOrWhiteSpace(f.ComboName)))
				{
					throw new ArgumentException("Mỗi dòng nội lực phải có tên tổ hợp.");
				}
				if ((from f in pinnedBaseDesignInput_0.Combos
					group f by f.ComboName).Any((IGrouping<string, PinnedBaseComboForce> g) => g.Count() > 1))
				{
					throw new ArgumentException("Tên dòng nội lực phải duy nhất (thêm bước tải nếu cần).");
				}
				{
					foreach (PinnedBaseComboForce combo in pinnedBaseDesignInput_0.Combos)
					{
						foreach (PropertyInfo item2 in from p in typeof(PinnedBaseComboForce).GetProperties()
							where p.PropertyType == typeof(double)
							select p)
						{
							double d2 = (double)item2.GetValue(combo, null);
							if (double.IsNaN(d2) || double.IsInfinity(d2))
							{
								throw new ArgumentException("Nội lực không hữu hạn: " + combo.ComboName);
							}
						}
					}
					return;
				}
			}
			throw new ArgumentException("Kích thước sườn không hợp lệ.");
		}
		throw new ArgumentException("Then phải có kích thước dương và chiều sâu lớn hơn lớp vữa.");
	}

	private static List<vf6tEsbvJn2cVB0CiRgv> rpfx5rZiVJA(PinnedBaseDesignInput pinnedBaseDesignInput_0, List<double> list_0, List<double> list_1, double double_0, double double_1, List<string> list_2)
	{
		List<vf6tEsbvJn2cVB0CiRgv> list = new List<vf6tEsbvJn2cVB0CiRgv>();
		double H = pinnedBaseDesignInput_0.HeightMm;
		double flangeWidthMm = pinnedBaseDesignInput_0.FlangeWidthMm;
		double webThicknessMm = pinnedBaseDesignInput_0.WebThicknessMm;
		double tf = pinnedBaseDesignInput_0.FlangeThicknessMm;
		double plateLengthMm = pinnedBaseDesignInput_0.PlateLengthMm;
		double plateWidthMm = pinnedBaseDesignInput_0.PlateWidthMm;
		double double_2 = (flangeWidthMm - webThicknessMm) / 2.0;
		int value = 1;
		List<double> list2 = new List<double>
		{
			0.0 - (H / 2.0 - tf),
			H / 2.0 - tf
		};
		double webStiffenerThicknessMm = pinnedBaseDesignInput_0.WebStiffenerThicknessMm;
		foreach (double item2 in list_0)
		{
			list2.Add(item2 - webStiffenerThicknessMm / 2.0);
			list2.Add(item2 + webStiffenerThicknessMm / 2.0);
		}
		list2 = (from y in list2
			where !(y < 0.0 - (H / 2.0 - tf) - 1E-06) && y <= H / 2.0 - tf + 1E-06
			orderby y
			select y).ToList();
		for (int num = 0; num < list2.Count - 1; num += 2)
		{
			double num2 = list2[num + 1] - list2[num];
			if (num2 > 1E-06)
			{
				string string_ = $"A{value}";
				vf6tEsbvJn2cVB0CiRgv item = pvex5Xwe80s($"A{value++} — ô trong lòng cánh (y = {list2[num]:0}…{list2[num + 1]:0})", string_, num2, double_2, webThicknessMm / 2.0, flangeWidthMm / 2.0, list2[num], list2[num + 1]);
				list.Add(item);
			}
		}
		if (!(double_0 <= 1E-06))
		{
			list.Add(new vf6tEsbvJn2cVB0CiRgv
			{
				twrbvDSq2Do = 0.5 * double_0 * double_0,
				Panel = new PinnedBasePlatePanelResult
				{
					Name = "B — công-sôn ngoài mép cánh (cx)",
					ShortCode = "B",
					TypeName = "Công-sôn mép cánh",
					DimensionsText = $"c = {double_0:F1} mm",
					Type = PinnedBasePanelType.Cantilever,
					Dim1Mm = double_0,
					Alpha = 0.5,
					FormulaText = "M1 = 0.5·q·c²",
					XMin = flangeWidthMm / 2.0,
					XMax = plateWidthMm / 2.0,
					YMin = (0.0 - H) / 2.0,
					YMax = H / 2.0
				}
			});
		}
		if (!(double_1 <= 1E-06))
		{
			if (list_1.Count != 0)
			{
				double flangeStiffenerThicknessMm = pinnedBaseDesignInput_0.FlangeStiffenerThicknessMm;
				List<double> list3 = list_1.OrderBy((double x) => x).ToList();
				int value2 = 1;
				for (int num3 = 0; num3 < list3.Count - 1; num3++)
				{
					double num4 = list3[num3 + 1] - list3[num3] - flangeStiffenerThicknessMm;
					if (num4 > 1E-06)
					{
						list.Add(pvex5Xwe80s($"C{value2} — giữa sườn cánh (x = {list3[num3]:0}…{list3[num3 + 1]:0})", $"C{value2++}", num4, double_1, list3[num3] + flangeStiffenerThicknessMm / 2.0, list3[num3 + 1] - flangeStiffenerThicknessMm / 2.0, H / 2.0, plateLengthMm / 2.0));
					}
				}
				double num5 = plateWidthMm / 2.0 - (list3[list3.Count - 1] + flangeStiffenerThicknessMm / 2.0);
				if (num5 > 1E-06)
				{
					double num6 = Math.Sqrt(num5 * num5 + double_1 * double_1);
					double num7 = num5 * double_1 / num6;
					double num8 = PinnedBaseCoefficientHelper.DlQx5lbNSJ7(num7 / num6, out var string_2);
					list.Add(new vf6tEsbvJn2cVB0CiRgv
					{
						twrbvDSq2Do = num8 * num6 * num6,
						Panel = new PinnedBasePlatePanelResult
						{
							Name = $"C{value2} — góc ngoài sườn cánh (kê 2 cạnh, p = {num5:0}, cy = {double_1:0})",
							ShortCode = $"C{value2}",
							TypeName = "Góc ngoài sườn (kê 2 cạnh)",
							DimensionsText = $"d1 = {num6:F1}, a = {num7:F1} mm",
							Type = PinnedBasePanelType.TwoAdjacentSides,
							Dim1Mm = num6,
							Dim2Mm = num7,
							Ratio = num7 / num6,
							Alpha = num8,
							FormulaText = "M3 = α3·q·d1² (d1 = đường chéo; " + string_2 + ")",
							XMin = list3[list3.Count - 1] + flangeStiffenerThicknessMm / 2.0,
							XMax = plateWidthMm / 2.0,
							YMin = H / 2.0,
							YMax = plateLengthMm / 2.0
						}
					});
				}
			}
			else
			{
				list.Add(new vf6tEsbvJn2cVB0CiRgv
				{
					twrbvDSq2Do = 0.5 * double_1 * double_1,
					Panel = new PinnedBasePlatePanelResult
					{
						Name = "C — công-sôn ngoài mặt cánh (cy)",
						ShortCode = "C",
						TypeName = "Công-sôn ngoài mặt cánh",
						DimensionsText = $"c = {double_1:F1} mm",
						Type = PinnedBasePanelType.Cantilever,
						Dim1Mm = double_1,
						Alpha = 0.5,
						FormulaText = "M1 = 0.5·q·c²",
						XMin = (0.0 - flangeWidthMm) / 2.0,
						XMax = flangeWidthMm / 2.0,
						YMin = H / 2.0,
						YMax = plateLengthMm / 2.0
					}
				});
			}
		}
		if (!(double_0 <= 1E-06) && double_1 > 1E-06 && list_1.Count == 0)
		{
			double num9 = Math.Max(double_0, double_1);
			list.Add(new vf6tEsbvJn2cVB0CiRgv
			{
				twrbvDSq2Do = 0.5 * num9 * num9,
				Panel = new PinnedBasePlatePanelResult
				{
					Name = "D — góc bản đế (công-sôn max(cx, cy))",
					ShortCode = "D",
					TypeName = "Góc bản đế (công-sôn)",
					DimensionsText = $"c = {num9:F1} mm",
					Type = PinnedBasePanelType.Cantilever,
					Dim1Mm = num9,
					Alpha = 0.5,
					FormulaText = "M1 = 0.5·q·c² (quy ước công-sôn góc)",
					XMin = flangeWidthMm / 2.0,
					XMax = plateWidthMm / 2.0,
					YMin = H / 2.0,
					YMax = plateLengthMm / 2.0
				}
			});
		}
		if (list.Count == 0)
		{
			list_2.Add("Không phân được ô bản đế — kiểm tra kích thước bản đế/cột.");
		}
		return list;
	}

	private static vf6tEsbvJn2cVB0CiRgv pvex5Xwe80s(string string_0, string string_1, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5)
	{
		double num = ((double_0 <= 1E-09) ? 99.0 : (double_1 / double_0));
		if (num >= 0.5)
		{
			double num2 = PinnedBaseCoefficientHelper.DlQx5lbNSJ7(num, out var string_2);
			return new vf6tEsbvJn2cVB0CiRgv
			{
				twrbvDSq2Do = num2 * double_0 * double_0,
				Panel = new PinnedBasePlatePanelResult
				{
					Name = string_0,
					ShortCode = string_1,
					TypeName = "Kê 3 cạnh (Bảng E.2)",
					DimensionsText = $"a1 = {double_1:F1}, d1 = {double_0:F1} mm",
					Type = PinnedBasePanelType.ThreeSides,
					Dim1Mm = double_0,
					Dim2Mm = double_1,
					Ratio = num,
					Alpha = num2,
					FormulaText = "M3 = α3·q·d1² (" + string_2 + ")",
					XMin = double_2,
					XMax = double_3,
					YMin = double_4,
					YMax = double_5
				}
			};
		}
		return new vf6tEsbvJn2cVB0CiRgv
		{
			twrbvDSq2Do = 0.5 * double_1 * double_1,
			Panel = new PinnedBasePlatePanelResult
			{
				Name = string_0 + " [a1/d1 < 0.5 → công-sôn a1]",
				ShortCode = string_1,
				TypeName = "Công-sôn (a1/d1 < 0.5)",
				DimensionsText = $"a1 = {double_1:F1}, d1 = {double_0:F1} mm",
				Type = PinnedBasePanelType.Cantilever,
				Dim1Mm = double_1,
				Dim2Mm = double_0,
				Ratio = num,
				Alpha = 0.5,
				FormulaText = "M = 0.5·q·a1²",
				XMin = double_2,
				XMax = double_3,
				YMin = double_4,
				YMax = double_5
			}
		};
	}

	private static double v65x50qOYpg(List<double> list_0, double double_0, double double_1)
	{
		List<double> list = list_0.OrderBy((double p) => p).ToList();
		double num = 0.0;
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			if (num2 != 0)
			{
				_ = (list[num2 - 1] + list[num2]) / 2.0;
			}
			if (num2 != list.Count - 1)
			{
				_ = (list[num2] + list[num2 + 1]) / 2.0;
			}
			if (num2 != 0)
			{
				_ = (list[num2 - 1] + list[num2]) / 2.0;
			}
			if (num2 == 0)
			{
				_ = list[num2];
			}
			else
			{
				_ = (list[num2] - list[num2 - 1]) / 2.0;
			}
			if (num2 == list.Count - 1)
			{
				_ = list[num2];
			}
			else
			{
				_ = (list[num2 + 1] - list[num2]) / 2.0;
			}
			double val = (((num2 != 0) ? (list[num2] - list[num2 - 1]) : (list[num2] - double_0)) + ((num2 != list.Count - 1) ? (list[num2 + 1] - list[num2]) : (double_1 - list[num2]))) / 2.0;
			num = Math.Max(num, val);
		}
		return num;
	}

	private static void Vc1x52WVMda(double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, double double_7, double double_8, double double_9, out double double_10, out double double_11, out double double_12, out double double_13)
	{
		double num = Math.Max(0.0, double_3 - 10.0);
		double num2 = 2.0 * double_4 * Math.Pow(num, 3.0) / 12.0;
		double num3 = ((num <= 0.0) ? 0.0 : (double_5 * num2 / (num / 2.0)));
		double num4 = ((num <= 0.0) ? 0.0 : (double_6 * num2 / (num / 2.0)));
		double num5 = ((num3 <= 0.0) ? 0.0 : (double_0 / num3));
		double num6 = ((num4 <= 0.0) ? 0.0 : (double_0 / num4));
		double num7 = ((num <= 0.0) ? 0.0 : (double_1 / (2.0 * double_5 * double_4 * num)));
		double num8 = ((num <= 0.0) ? 0.0 : (double_1 / (2.0 * double_6 * double_4 * num)));
		double_12 = num5;
		double_13 = num7;
		double double_14 = Math.Sqrt(num5 * num5 + num7 * num7);
		double double_15 = Math.Sqrt(num6 * num6 + num8 * num8);
		double_10 = Math.Max(Kkxx5SFXI6y(double_14, double_7 * double_9), Kkxx5SFXI6y(double_15, double_8 * double_9));
		double double_16 = double_2 / (2.0 * double_5 * double_4);
		double double_17 = double_2 / (2.0 * double_6 * double_4);
		double_11 = Math.Max(Kkxx5SFXI6y(double_16, double_7 * double_9), Kkxx5SFXI6y(double_17, double_8 * double_9));
	}

	private static void qZdx5fcwp5k(PinnedBaseDesignInput pinnedBaseDesignInput_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, double double_7, double double_8, out double double_9, out double double_10, out double double_11, out double double_12, out double double_13, out double double_14, out double double_15)
	{
		double shearKeyWidthMm = pinnedBaseDesignInput_0.ShearKeyWidthMm;
		double shearKeyThicknessMm = pinnedBaseDesignInput_0.ShearKeyThicknessMm;
		double num = pinnedBaseDesignInput_0.ShearKeyDepthMm - pinnedBaseDesignInput_0.GroutThicknessMm;
		double num2 = double_0 * 1000.0;
		double_12 = ((!(num <= 0.0) && !(shearKeyWidthMm <= 0.0)) ? (num2 / (shearKeyWidthMm * num)) : ((double)((!(num2 <= 0.0)) ? 999 : 0)));
		double_9 = ((num2 <= 0.0) ? 0.0 : Kkxx5SFXI6y(double_12, double_8));
		double_15 = num2 * (pinnedBaseDesignInput_0.GroutThicknessMm + Math.Max(0.0, num) / 2.0);
		double num3 = shearKeyWidthMm * shearKeyThicknessMm * shearKeyThicknessMm / 6.0;
		double num4 = shearKeyWidthMm * shearKeyThicknessMm;
		double_13 = ((num3 <= 0.0) ? 0.0 : (double_15 / num3));
		double_14 = ((num4 <= 0.0) ? 0.0 : (num2 / num4));
		double double_16 = 0.87 * Math.Sqrt(double_13 * double_13 + 3.0 * double_14 * double_14);
		double_10 = ((num2 <= 0.0) ? 0.0 : Math.Max(Kkxx5SFXI6y(double_16, double_1 * double_7), Kkxx5SFXI6y(double_14, double_2 * double_7)));
		double shearKeyWeldSizeMm = pinnedBaseDesignInput_0.ShearKeyWeldSizeMm;
		double num5 = Math.Max(0.0, shearKeyWidthMm - 10.0);
		double num6 = ((num5 <= 0.0) ? 0.0 : (num2 / (2.0 * double_5 * shearKeyWeldSizeMm * num5)));
		double num7 = ((num5 <= 0.0) ? 0.0 : (double_15 / ((shearKeyThicknessMm + shearKeyWeldSizeMm) * double_5 * shearKeyWeldSizeMm * num5)));
		double num8 = ((num5 <= 0.0) ? 0.0 : (num2 / (2.0 * double_6 * shearKeyWeldSizeMm * num5)));
		double num9 = ((num5 <= 0.0) ? 0.0 : (double_15 / ((shearKeyThicknessMm + shearKeyWeldSizeMm) * double_6 * shearKeyWeldSizeMm * num5)));
		double_11 = ((num2 <= 0.0) ? 0.0 : Math.Max(Kkxx5SFXI6y(Math.Sqrt(num6 * num6 + num7 * num7), double_3 * double_7), Kkxx5SFXI6y(Math.Sqrt(num8 * num8 + num9 * num9), double_4 * double_7)));
	}

	private static double soox5IBstoh(PinnedBaseDesignInput pinnedBaseDesignInput_0, List<Tuple<double, double>> list_0, List<double> list_1, List<double> list_2)
	{
		double heightMm = pinnedBaseDesignInput_0.HeightMm;
		double flangeWidthMm = pinnedBaseDesignInput_0.FlangeWidthMm;
		double webThicknessMm = pinnedBaseDesignInput_0.WebThicknessMm;
		double flangeThicknessMm = pinnedBaseDesignInput_0.FlangeThicknessMm;
		double num = double.MaxValue;
		foreach (Tuple<double, double> item in list_0)
		{
			double num2 = Math.Abs(item.Item1);
			double num3 = Math.Abs(item.Item2);
			List<double> list = new List<double>();
			if (!(num3 <= heightMm / 2.0 - flangeThicknessMm))
			{
				if (num3 < heightMm / 2.0)
				{
					list.Add(0.0);
				}
				else
				{
					list.Add(num3 - heightMm / 2.0);
					foreach (double item2 in list_2)
					{
						list.Add(Math.Abs(item.Item1 - item2) - pinnedBaseDesignInput_0.FlangeStiffenerThicknessMm / 2.0);
					}
				}
			}
			else
			{
				if (num2 > flangeWidthMm / 2.0)
				{
					list.Add(num2 - flangeWidthMm / 2.0);
				}
				else
				{
					list.Add(num2 - webThicknessMm / 2.0);
					list.Add(heightMm / 2.0 - flangeThicknessMm - num3);
				}
				foreach (double item3 in list_1)
				{
					if (num2 <= webThicknessMm / 2.0 + pinnedBaseDesignInput_0.WebStiffenerWidthMm)
					{
						list.Add(Math.Abs(item.Item2 - item3) - pinnedBaseDesignInput_0.WebStiffenerThicknessMm / 2.0);
					}
				}
			}
			double val = ((list.Count <= 0) ? 0.0 : list.Min());
			num = Math.Min(num, Math.Max(0.0, val));
		}
		if (num == double.MaxValue)
		{
			return 0.0;
		}
		return num;
	}

	private static FoQy9pbbj4danuu0nqLg bcmx5yAGIAL(List<FoQy9pbbj4danuu0nqLg> list_0, Func<FoQy9pbbj4danuu0nqLg, double> func_0)
	{
		FoQy9pbbj4danuu0nqLg foQy9pbbj4danuu0nqLg = list_0[0];
		double num = func_0(foQy9pbbj4danuu0nqLg);
		foreach (FoQy9pbbj4danuu0nqLg item in list_0)
		{
			double num2 = func_0(item);
			if (num2 > num)
			{
				num = num2;
				foQy9pbbj4danuu0nqLg = item;
			}
		}
		return foQy9pbbj4danuu0nqLg;
	}

	private static double Kkxx5SFXI6y(double double_0, double double_1)
	{
		if (double_1 > 1E-12)
		{
			return double_0 / double_1;
		}
		if (!(double_0 <= 1E-12))
		{
			return 9.99;
		}
		return 0.0;
	}

	private static PinnedBaseCheckItem VK4x5WmuonF(int int_0, string string_0, string string_1, string string_2, string string_3, string string_4, string string_5, string string_6, string string_7, double double_0, string string_8, string string_9, string string_10, PinnedBaseCheckState? nullable_0 = null)
	{
		PinnedBaseCheckState? pinnedBaseCheckState = nullable_0;
		PinnedBaseCheckState valueOrDefault = default;
		string statusText;
		if (pinnedBaseCheckState.HasValue)
		{
			valueOrDefault = pinnedBaseCheckState.GetValueOrDefault();
			switch (valueOrDefault)
			{
			case PinnedBaseCheckState.Review:
				break;
			case PinnedBaseCheckState.Pass:
				goto IL_00b0;
			default:
				goto IL_00bc;
			case PinnedBaseCheckState.Fail:
				goto IL_00c8;
			}
			statusText = "XEM XÉT";
			goto IL_0035;
		}
		if (!(double_0 > 1.000000001))
		{
			goto IL_00b0;
		}
		goto IL_00c8;
		IL_00bc:
		statusText = "THÔNG TIN";
		goto IL_0035;
		IL_0035:
		return new PinnedBaseCheckItem
		{
			Index = int_0,
			Key = string_0,
			Name = string_1,
			Symbol = string_2,
			Formula = string_3,
			Substitution = string_4,
			Demand = string_5,
			Capacity = string_6,
			Unit = string_7,
			Ratio = double_0,
			State = valueOrDefault,
			StatusText = statusText,
			RatioPercentText = ((valueOrDefault != PinnedBaseCheckState.NotRequired) ? $"{double_0:P1}" : "—"),
			Clause = string_8,
			ComboName = string_9,
			Note = string_10
		};
		IL_00b0:
		statusText = "ĐẠT";
		goto IL_0035;
		IL_00c8:
		statusText = "KHÔNG ĐẠT";
		goto IL_0035;
	}

	private static void L4Sx58tJemr(PinnedBaseDesignInput pinnedBaseDesignInput_0, PinnedBaseDesignResult pinnedBaseDesignResult_0, List<FoQy9pbbj4danuu0nqLg> list_0, List<vf6tEsbvJn2cVB0CiRgv> list_1, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, string string_0, object object_1, double double_7, double double_8, double double_9, double double_10, double double_11, double double_12, string string_1)
	{
		_003C_003Ec__DisplayClass15_0 CS_0024_003C_003E8__locals34 = new _003C_003Ec__DisplayClass15_0();
		CS_0024_003C_003E8__locals34.RA4bvBnpvyw = pinnedBaseDesignResult_0;
		List<PinnedBaseExplanationStep> explanationSteps = CS_0024_003C_003E8__locals34.RA4bvBnpvyw.ExplanationSteps;
		int num = 1;
		num = 2;
		explanationSteps.Add(Step(1, "Vật liệu & hệ số tính toán", "6.1; 6.5; Bảng 1, 3, 4, 42", "fyd = fy/γm; fv = 0.58fyd; fba = 0.8fy,neo; fwf = 0.55fwun/γwm; fws = 0.45fu", $"fyd = {pinnedBaseDesignInput_0.FyMpa:F0}/{pinnedBaseDesignInput_0.GammaM:F2} = {double_0:F1} MPa; fv = {double_1:F1} MPa; fba = 0.8×{pinnedBaseDesignInput_0.AnchorFyMpa:F0} = {double_2:F0} MPa; γwm = {double_5:F2} → fwf = {double_3:F1} MPa; fws = 0.45×{pinnedBaseDesignInput_0.FuMpa:F0} = {double_4:F1} MPa; βf = {CS_0024_003C_003E8__locals34.RA4bvBnpvyw.BetaF:F2}, βs = {CS_0024_003C_003E8__locals34.RA4bvBnpvyw.BetaS:F2}; γc bản đế = {double_6:F2} ({string_0})", "Đã xác lập cường độ tính toán", PinnedBaseCheckState.NotRequired, "Bê tông " + pinnedBaseDesignInput_0.ConcreteName + $": Rb = {pinnedBaseDesignInput_0.RbMpa:F1}, Rbt = {pinnedBaseDesignInput_0.RbtMpa:F3} MPa"));
		PinnedBaseCheckItem pinnedBaseCheckItem2 = CS_0024_003C_003E8__locals34.WUcbvbPmrUu("Bearing");
		num = 3;
		explanationSteps.Add(Step(2, "Bước 2 — Áp lực dưới bản đế & ép mặt bê tông", "TCVN 5574:2018 8.1.5", pinnedBaseCheckItem2.Formula, pinnedBaseCheckItem2.Substitution, $"qmax = {pinnedBaseCheckItem2.Demand} MPa ≤ ψ·Rb,loc = {pinnedBaseCheckItem2.Capacity} MPa → {pinnedBaseCheckItem2.StatusText} ({pinnedBaseCheckItem2.RatioPercentText}) — tổ hợp {pinnedBaseCheckItem2.ComboName}", pinnedBaseCheckItem2.State, pinnedBaseCheckItem2.Note));
		PinnedBaseCheckItem pinnedBaseCheckItem3 = CS_0024_003C_003E8__locals34.WUcbvbPmrUu("PlateThickness");
		StringBuilder stringBuilder = new StringBuilder();
		foreach (vf6tEsbvJn2cVB0CiRgv item in list_1)
		{
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(30, 6, stringBuilder2);
			handler.AppendLiteral("• ");
			handler.AppendFormatted(item.Panel.Name);
			handler.AppendLiteral(": ");
			handler.AppendFormatted(item.Panel.FormulaText);
			handler.AppendLiteral("; d/c = ");
			handler.AppendFormatted(item.Panel.Dim1Mm, "F1");
			handler.AppendLiteral(" mm");
			handler.AppendFormatted((item.Panel.Dim2Mm <= 0.0) ? "" : $", a1 = {item.Panel.Dim2Mm:F1} mm");
			handler.AppendLiteral(" → M = ");
			handler.AppendFormatted(item.Panel.MomentNmmPerMm, "F1");
			handler.AppendLiteral(" N·mm/mm");
			handler.AppendFormatted((!item.Panel.IsGoverning) ? "" : "  ← QUYẾT ĐỊNH");
			stringBuilder2.AppendLine(ref handler);
		}
		explanationSteps.Add(Step(num++, "Bước 3 — Chia ô bản đế & chiều dày yêu cầu", "8.6.2 CT (100)–(103); Bảng E.2", pinnedBaseCheckItem3.Formula, stringBuilder.ToString().TrimEnd() + Environment.NewLine + pinnedBaseCheckItem3.Substitution, $"tp,req = {pinnedBaseCheckItem3.Demand} mm ≤ tp = {pinnedBaseCheckItem3.Capacity} mm → {pinnedBaseCheckItem3.StatusText} ({pinnedBaseCheckItem3.RatioPercentText})", pinnedBaseCheckItem3.State, "Sau khi đổi tp phải tra lại γc theo Bảng 1 mục 9"));
		PinnedBaseCheckItem pinnedBaseCheckItem4 = CS_0024_003C_003E8__locals34.WUcbvbPmrUu("WebStiffener");
		PinnedBaseCheckItem pinnedBaseCheckItem5 = CS_0024_003C_003E8__locals34.WUcbvbPmrUu("FlangeStiffener");
		if (pinnedBaseCheckItem4 != null || pinnedBaseCheckItem5 != null)
		{
			PinnedBaseCheckItem pinnedBaseCheckItem6 = pinnedBaseCheckItem4 ?? pinnedBaseCheckItem5;
			PinnedBaseCheckItem pinnedBaseCheckItem7 = CS_0024_003C_003E8__locals34.WUcbvbPmrUu("StiffenerWeldColumn");
			PinnedBaseCheckItem pinnedBaseCheckItem8 = CS_0024_003C_003E8__locals34.WUcbvbPmrUu("StiffenerWeldPlate");
			explanationSteps.Add(Step(num++, "Bước 4 — Sườn tăng cứng & đường hàn sườn", "8.2.1 (43a)(43b); 14.1.17; 14.1.19", pinnedBaseCheckItem6.Formula, ((pinnedBaseCheckItem4 == null) ? "" : ("Sườn bụng: " + pinnedBaseCheckItem4.Substitution + Environment.NewLine)) + ((pinnedBaseCheckItem5 == null) ? "" : ("Sườn cánh: " + pinnedBaseCheckItem5.Substitution + Environment.NewLine)) + "Hàn sườn–cột: " + pinnedBaseCheckItem7.Substitution + Environment.NewLine + "Hàn sườn–bản đế: " + pinnedBaseCheckItem8.Substitution, $"σeq/(fyd·γc) = {pinnedBaseCheckItem6.RatioPercentText}; hàn sườn–cột {pinnedBaseCheckItem7.RatioPercentText}; hàn sườn–bản đế {pinnedBaseCheckItem8.RatioPercentText} → {((Math.Max(pinnedBaseCheckItem6.Ratio, Math.Max(pinnedBaseCheckItem7.Ratio, pinnedBaseCheckItem8.Ratio)) > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT")}", (Math.Max(pinnedBaseCheckItem6.Ratio, Math.Max(pinnedBaseCheckItem7.Ratio, pinnedBaseCheckItem8.Ratio)) > 1.0) ? PinnedBaseCheckState.Fail : PinnedBaseCheckState.Pass, "Sườn làm chân cột cứng hơn; chỉ bố trí khi bản đế cần gia cường"));
		}
		PinnedBaseCheckItem pinnedBaseCheckItem9 = CS_0024_003C_003E8__locals34.WUcbvbPmrUu("ColumnWeldMetal");
		PinnedBaseCheckItem pinnedBaseCheckItem10 = CS_0024_003C_003E8__locals34.WUcbvbPmrUu("ColumnWeldFusion");
		PinnedBaseCheckItem pinnedBaseCheckItem11 = CS_0024_003C_003E8__locals34.WUcbvbPmrUu("WeldDetailing");
		explanationSteps.Add(Step(num++, "Bước 5 — Đường hàn cột vào bản đế", "14.1.7; 14.1.16–14.1.19; Bảng 41, 42", pinnedBaseCheckItem9.Formula, pinnedBaseCheckItem9.Substitution + Environment.NewLine + "Biên chảy: " + pinnedBaseCheckItem10.Substitution + Environment.NewLine + "Cấu tạo: " + pinnedBaseCheckItem11.Substitution, $"Kim loại hàn {pinnedBaseCheckItem9.RatioPercentText}; biên chảy {pinnedBaseCheckItem10.RatioPercentText}; cấu tạo {pinnedBaseCheckItem11.RatioPercentText} → {((Math.Max(pinnedBaseCheckItem9.Ratio, Math.Max(pinnedBaseCheckItem10.Ratio, pinnedBaseCheckItem11.Ratio)) > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT")}", (Math.Max(pinnedBaseCheckItem9.Ratio, Math.Max(pinnedBaseCheckItem10.Ratio, pinnedBaseCheckItem11.Ratio)) > 1.0) ? PinnedBaseCheckState.Fail : PinnedBaseCheckState.Pass, $"ΣLw cánh (mỗi cánh, 3 đoạn −10 mm) = {double_8:F0} mm; ΣLw bụng = {double_9:F0} mm. Cách 'cánh chịu N, bụng chịu V' là giản lược; đã kiểm tra thêm nhóm hàn theo 14.1.19."));
		PinnedBaseCheckItem pinnedBaseCheckItem12 = CS_0024_003C_003E8__locals34.WUcbvbPmrUu("Friction");
		PinnedBaseCheckItem pinnedBaseCheckItem13 = CS_0024_003C_003E8__locals34.WUcbvbPmrUu("FrictionL410");
		PinnedBaseCheckItem pinnedBaseCheckItem14 = CS_0024_003C_003E8__locals34.WUcbvbPmrUu("Pretension");
		PinnedBaseCheckItem pinnedBaseCheckItem15 = CS_0024_003C_003E8__locals34.WUcbvbPmrUu("ShearTransfer");
		StringBuilder stringBuilder3 = new StringBuilder();
		stringBuilder3.AppendLine("Ma sát: " + pinnedBaseCheckItem12.Substitution);
		stringBuilder3.AppendLine("L.4.10: " + pinnedBaseCheckItem13.Substitution);
		stringBuilder3.AppendLine("Lực siết: " + pinnedBaseCheckItem14.Substitution);
		PinnedBaseCheckItem pinnedBaseCheckItem16 = CS_0024_003C_003E8__locals34.WUcbvbPmrUu("KeyBearing");
		if (pinnedBaseCheckItem16 != null)
		{
			stringBuilder3.AppendLine("Then — ép mặt: " + pinnedBaseCheckItem16.Substitution);
			stringBuilder3.AppendLine("Then — uốn/cắt: " + CS_0024_003C_003E8__locals34.WUcbvbPmrUu("KeyBendShear").Substitution);
			stringBuilder3.AppendLine("Then — hàn: " + CS_0024_003C_003E8__locals34.WUcbvbPmrUu("KeyWeld").Substitution);
		}
		PinnedBaseCheckItem pinnedBaseCheckItem17 = CS_0024_003C_003E8__locals34.WUcbvbPmrUu("Sp43Shear");
		if (pinnedBaseCheckItem17 != null)
		{
			stringBuilder3.AppendLine("SP43 sđ.4 (bổ sung): " + pinnedBaseCheckItem17.Substitution);
		}
		explanationSteps.Add(Step(num++, "Bước 6 — Truyền lực cắt tại chân cột", "L.4.8–L.4.10; then: 5574 8.1.5, 8.2.1, 14.1.19", "V ≤ μN → F1, F0 → L.9 → then chống cắt", stringBuilder3.ToString().TrimEnd(), $"Cơ chế quyết định: {((FoQy9pbbj4danuu0nqLg)(object)string_1).VQfbvxyFX27} — ratio {pinnedBaseCheckItem15.RatioPercentText} → {pinnedBaseCheckItem15.StatusText} (tổ hợp {pinnedBaseCheckItem15.ComboName})", pinnedBaseCheckItem15.State, pinnedBaseCheckItem15.Note ?? "Ma sát phải dùng Nmin cùng tổ hợp với V; không dùng ma sát khi N ≤ 0"));
		PinnedBaseCheckItem pinnedBaseCheckItem18 = CS_0024_003C_003E8__locals34.WUcbvbPmrUu("BoltTension");
		PinnedBaseCheckItem pinnedBaseCheckItem19 = CS_0024_003C_003E8__locals34.WUcbvbPmrUu("PlateBendingBolt");
		PinnedBaseCheckItem pinnedBaseCheckItem20 = CS_0024_003C_003E8__locals34.WUcbvbPmrUu("Embedment");
		PinnedBaseCheckItem pinnedBaseCheckItem21 = CS_0024_003C_003E8__locals34.WUcbvbPmrUu("BoltSpacing");
		PinnedBaseCheckItem pinnedBaseCheckItem22 = CS_0024_003C_003E8__locals34.WUcbvbPmrUu("BoltFatigue");
		StringBuilder stringBuilder4 = new StringBuilder();
		stringBuilder4.AppendLine("Kéo: " + pinnedBaseCheckItem18.Substitution);
		if (pinnedBaseCheckItem22 != null)
		{
			stringBuilder4.AppendLine("Mỏi: " + pinnedBaseCheckItem22.Substitution);
		}
		stringBuilder4.AppendLine("Uốn bản đế do bu lông: " + pinnedBaseCheckItem19.Substitution);
		stringBuilder4.AppendLine("Ngàm: " + pinnedBaseCheckItem20.Substitution);
		stringBuilder4.AppendLine("Khoảng cách: " + pinnedBaseCheckItem21.Substitution);
		double num2 = Math.Max(Math.Max(pinnedBaseCheckItem18.Ratio, (pinnedBaseCheckItem19.State != PinnedBaseCheckState.NotRequired) ? pinnedBaseCheckItem19.Ratio : 0.0), Math.Max(pinnedBaseCheckItem20.Ratio, pinnedBaseCheckItem21.Ratio));
		explanationSteps.Add(Step(num++, "Bước 7 — Bu lông neo: kéo, uốn bản, ngàm, cấu tạo", "6.5; L.4.1–L.4.5; L.5; Bảng L.1–L.3", pinnedBaseCheckItem18.Formula, stringBuilder4.ToString().TrimEnd(), $"Kéo {pinnedBaseCheckItem18.RatioPercentText}; ngàm {pinnedBaseCheckItem20.RatioPercentText}; khoảng cách {pinnedBaseCheckItem21.RatioPercentText} → {((num2 > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT")}", (num2 > 1.0) ? PinnedBaseCheckState.Fail : PinnedBaseCheckState.Pass, (pinnedBaseCheckItem18.State != PinnedBaseCheckState.NotRequired) ? "Bệ móng còn phải kiểm tra bật nón, tách cạnh, cốt thép neo giữ theo TCVN 5574:2018" : "Không có tổ hợp gây nhổ → bu lông cấu tạo theo L.2.3, ngàm theo L.5.2"));
		PinnedBaseCheckItem pinnedBaseCheckItem23 = CS_0024_003C_003E8__locals34.WUcbvbPmrUu("Detailing");
		explanationSteps.Add(Step(num++, "Bước 8 — Cấu tạo chung & tính nhất quán giả thiết khớp", "8.6.1; Phụ lục L; Bảng 1", pinnedBaseCheckItem23.Formula, pinnedBaseCheckItem23.Substitution + ((CS_0024_003C_003E8__locals34.RA4bvBnpvyw.Warnings.Count <= 0) ? "" : (Environment.NewLine + "Cảnh báo: " + string.Join(" | ", CS_0024_003C_003E8__locals34.RA4bvBnpvyw.Warnings))), $"{pinnedBaseCheckItem23.StatusText} ({pinnedBaseCheckItem23.RatioPercentText}) — Kết luận chung: {CS_0024_003C_003E8__locals34.RA4bvBnpvyw.OverallText}, tỷ số lớn nhất {CS_0024_003C_003E8__locals34.RA4bvBnpvyw.MaxRatioCheckName}", pinnedBaseCheckItem23.State, "Giả thiết khớp trong ETABS ↔ cấu tạo mềm về quay ↔ nội lực dùng thiết kế"));
		FoQy9pbbj4danuu0nqLg? foQy9pbbj4danuu0nqLg = list_0.FirstOrDefault((FoQy9pbbj4danuu0nqLg c) => c.Force.ComboName == CS_0024_003C_003E8__locals34.RA4bvBnpvyw.GoverningComboName);
		if (foQy9pbbj4danuu0nqLg != null)
		{
			if (foQy9pbbj4danuu0nqLg != null)
			{
				goto IL_0dbb;
			}
		}
		else
		{
			foQy9pbbj4danuu0nqLg = list_0.FirstOrDefault();
			if (foQy9pbbj4danuu0nqLg != null)
			{
				goto IL_0dbb;
			}
		}
		object obj = null;
		goto IL_0f07;
		IL_0f13:
		PinnedBaseComboForce pinnedBaseComboForce_ = (PinnedBaseComboForce)obj;
		CS_0024_003C_003E8__locals34.RA4bvBnpvyw.FullExplanationText = h7nx55Ug6DH(pinnedBaseDesignInput_0, CS_0024_003C_003E8__locals34.RA4bvBnpvyw, pinnedBaseComboForce_);
		return;
		IL_0dbb:
		obj = foQy9pbbj4danuu0nqLg.Force;
		if (obj == null)
		{
			goto IL_0f07;
		}
		goto IL_0f13;
		IL_0f07:
		obj = pinnedBaseDesignInput_0.Combos.FirstOrDefault();
		goto IL_0f13;
	}

	private static string h7nx55Ug6DH(PinnedBaseDesignInput pinnedBaseDesignInput_0, PinnedBaseDesignResult pinnedBaseDesignResult_0, PinnedBaseComboForce pinnedBaseComboForce_0)
	{
		if (pinnedBaseDesignInput_0 == null || pinnedBaseDesignResult_0 == null)
		{
			return string.Empty;
		}
		if (pinnedBaseComboForce_0 == null)
		{
			pinnedBaseComboForce_0 = pinnedBaseDesignInput_0.Combos.FirstOrDefault() ?? new PinnedBaseComboForce();
		}
		StringBuilder stringBuilder = new StringBuilder();
		double num = pinnedBaseDesignInput_0.FyMpa / pinnedBaseDesignInput_0.GammaM;
		double value = 0.58 * num;
		double num2 = 0.45 * pinnedBaseDesignInput_0.AnchorFyMpa;
		double value2 = 0.55 * pinnedBaseDesignInput_0.FwunMpa / 1.25;
		double value3 = 0.45 * pinnedBaseDesignInput_0.FuMpa / 1.05;
		double value4 = (2.0 * pinnedBaseDesignInput_0.FlangeWidthMm * pinnedBaseDesignInput_0.FlangeThicknessMm + (pinnedBaseDesignInput_0.HeightMm - 2.0 * pinnedBaseDesignInput_0.FlangeThicknessMm) * pinnedBaseDesignInput_0.WebThicknessMm) / 100.0;
		double value5 = pinnedBaseDesignInput_0.PlateLengthMm * pinnedBaseDesignInput_0.PlateWidthMm / 100.0;
		int num3 = pinnedBaseDesignInput_0.BoltCountX * pinnedBaseDesignInput_0.BoltCountY;
		double num4 = num2 * pinnedBaseDesignInput_0.BoltAsaMm2 / 1000.0;
		double num5 = ((pinnedBaseDesignResult_0.RbLocMpa <= 0.0) ? (pinnedBaseDesignInput_0.PsiBearing * pinnedBaseDesignInput_0.RbMpa) : pinnedBaseDesignResult_0.RbLocMpa);
		double plateThicknessRequiredMm = pinnedBaseDesignResult_0.PlateThicknessRequiredMm;
		PinnedBasePlatePanelResult pinnedBasePlatePanelResult = pinnedBaseDesignResult_0.Panels.FirstOrDefault((PinnedBasePlatePanelResult x) => x.IsGoverning) ?? pinnedBaseDesignResult_0.Panels.FirstOrDefault();
		object obj;
		if (pinnedBasePlatePanelResult != null)
		{
			obj = pinnedBasePlatePanelResult.ShortCode;
			if (obj != null)
			{
				goto IL_0bb8;
			}
		}
		else
		{
			obj = null;
		}
		obj = "A1";
		goto IL_0bb8;
		IL_0616:
		object obj2;
		StringBuilder.AppendInterpolatedStringHandler handler;
		handler.AppendFormatted((string?)obj2);
		handler.AppendLiteral(" MPa (hf,b = ");
		handler.AppendFormatted(pinnedBaseDesignInput_0.WeldSizeWebMm, "0");
		handler.AppendLiteral(" mm)");
		StringBuilder stringBuilder2;
		stringBuilder2.AppendLine(ref handler);
		StringBuilder stringBuilder3 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder3;
		handler = new StringBuilder.AppendInterpolatedStringHandler(49, 2, stringBuilder3);
		handler.AppendLiteral("   - Kết quả kiểm tra biên nóng chảy: Tỷ số = ");
		PinnedBaseCheckItem pinnedBaseCheckItem2;
		object obj3;
		if (pinnedBaseCheckItem2 != null)
		{
			obj3 = pinnedBaseCheckItem2.RatioPercentText;
			if (obj3 != null)
			{
				goto IL_0681;
			}
		}
		else
		{
			obj3 = null;
		}
		obj3 = "—";
		goto IL_0681;
		IL_03ce:
		object obj4;
		handler.AppendFormatted((string?)obj4);
		StringBuilder stringBuilder5;
		stringBuilder5.AppendLine(ref handler);
		goto IL_03db;
		IL_03f3:
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("6. BƯỚC 6: KIỂM TRA ĐƯỜNG HÀN LIÊN KẾT CỘT VÀO BẢN ĐẾ");
		PinnedBaseCheckItem pinnedBaseCheckItem3 = pinnedBaseDesignResult_0.Checks.FirstOrDefault((PinnedBaseCheckItem x) => x.Key == "ColumnWeldMetal");
		pinnedBaseCheckItem2 = pinnedBaseDesignResult_0.Checks.FirstOrDefault((PinnedBaseCheckItem x) => x.Key == "ColumnWeldFusion");
		stringBuilder3 = stringBuilder;
		StringBuilder stringBuilder6 = stringBuilder3;
		handler = new StringBuilder.AppendInterpolatedStringHandler(71, 3, stringBuilder3);
		handler.AppendLiteral("   - Mác que hàn sử dụng: ");
		handler.AppendFormatted(pinnedBaseDesignInput_0.WeldRodName);
		handler.AppendLiteral(" (fwf = ");
		handler.AppendFormatted(value2, "F1");
		handler.AppendLiteral(" MPa, fws = ");
		handler.AppendFormatted(value3, "F1");
		handler.AppendLiteral(" MPa, βf = 0.7, βs = 1.0)");
		stringBuilder6.AppendLine(ref handler);
		stringBuilder.AppendLine("   - Công thức toán học kiểm toán kim loại hàn: τ_wf ≤ βf · fwf · γc (TCVN 5575:2024 Điều 14.1.16)");
		stringBuilder3 = stringBuilder;
		StringBuilder stringBuilder7 = stringBuilder3;
		handler = new StringBuilder.AppendInterpolatedStringHandler(67, 3, stringBuilder3);
		handler.AppendLiteral("   - Diễn giải thế số kim loại hàn: τ_wf = ");
		object obj5;
		if (pinnedBaseCheckItem3 == null)
		{
			obj5 = null;
		}
		else
		{
			obj5 = pinnedBaseCheckItem3.Demand;
			if (obj5 != null)
			{
				goto IL_04e5;
			}
		}
		obj5 = "—";
		goto IL_04e5;
		IL_21c5:
		object obj6;
		handler.AppendFormatted((string?)obj6);
		handler.AppendLiteral(" → ");
		PinnedBaseCheckItem pinnedBaseCheckItem4;
		object obj7;
		if (pinnedBaseCheckItem4 == null)
		{
			obj7 = null;
		}
		else
		{
			obj7 = pinnedBaseCheckItem4.StatusText;
			if (obj7 != null)
			{
				goto IL_21e8;
			}
		}
		obj7 = "OK";
		goto IL_21e8;
		IL_20d1:
		object obj8;
		handler.AppendFormatted((string?)obj8);
		handler.AppendLiteral(" MPa ≤ [f] = ");
		object obj9;
		if (pinnedBaseCheckItem4 != null)
		{
			obj9 = pinnedBaseCheckItem4.Capacity;
			if (obj9 != null)
			{
				goto IL_20f9;
			}
		}
		else
		{
			obj9 = null;
		}
		obj9 = "—";
		goto IL_20f9;
		IL_04e5:
		handler.AppendFormatted((string?)obj5);
		handler.AppendLiteral(" MPa ≤ ");
		object obj10;
		if (pinnedBaseCheckItem3 != null)
		{
			obj10 = pinnedBaseCheckItem3.Capacity;
			if (obj10 != null)
			{
				goto IL_0511;
			}
		}
		else
		{
			obj10 = null;
		}
		obj10 = "—";
		goto IL_0511;
		IL_21e8:
		handler.AppendFormatted((string?)obj7);
		StringBuilder stringBuilder8;
		stringBuilder8.AppendLine(ref handler);
		goto IL_03f3;
		IL_240b:
		object obj11;
		handler.AppendFormatted((string?)obj11);
		stringBuilder4.AppendLine(ref handler);
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("7. BƯỚC 7: YÊU CẦU CẤU TẠO VÀ TÍNH NHẤT QUÁN GIẢ THIẾT KHỚP");
		stringBuilder.AppendLine("   - Bản đế có độ dày vừa đủ chịu uốn, không quá dày làm tăng độ cứng chống xoay ngoài ý muốn.");
		stringBuilder3 = stringBuilder;
		StringBuilder stringBuilder9 = stringBuilder3;
		handler = new StringBuilder.AppendInterpolatedStringHandler(79, 2, stringBuilder3);
		handler.AppendLiteral("   - Khoảng cách các bu lông neo (");
		handler.AppendFormatted(pinnedBaseDesignInput_0.BoltSpacingXMm, "0");
		handler.AppendLiteral(" mm x ");
		handler.AppendFormatted(pinnedBaseDesignInput_0.BoltSpacingYMm, "0");
		handler.AppendLiteral(" mm) bố trí gần trục trung hòa của cột.");
		stringBuilder9.AppendLine(ref handler);
		stringBuilder.AppendLine("   - Phù hợp với mô hình giải tích gán liên kết Pinned trong phần mềm kết cấu (ETABS/SAP2000).");
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("--------------------------------------------------------------------------------------------------------");
		stringBuilder.AppendLine("IV. KẾT LUẬN & ĐÁNH GIÁ TỔNG THỂ LIÊN KẾT");
		stringBuilder.AppendLine("--------------------------------------------------------------------------------------------------------");
		stringBuilder3 = stringBuilder;
		StringBuilder stringBuilder10 = stringBuilder3;
		handler = new StringBuilder.AppendInterpolatedStringHandler(68, 1, stringBuilder3);
		handler.AppendLiteral("1. Đánh giá tổng quát: LIÊN KẾT CHÂN CỘT ĐẠT TIÊU CHUẨN THIẾT KẾ (");
		string text;
		handler.AppendFormatted(text.ToUpper());
		handler.AppendLiteral(").");
		stringBuilder10.AppendLine(ref handler);
		stringBuilder3 = stringBuilder;
		StringBuilder stringBuilder11 = stringBuilder3;
		handler = new StringBuilder.AppendInterpolatedStringHandler(90, 2, stringBuilder3);
		handler.AppendLiteral("2. Hệ số an toàn nguy hiểm nhất (Governing Check): Tỷ số ứng suất max = ");
		handler.AppendFormatted(pinnedBaseDesignResult_0.MaxRatio * 100.0, "F2");
		handler.AppendLiteral("% tại hạng mục \"");
		string value6;
		handler.AppendFormatted(value6);
		handler.AppendLiteral("\".");
		stringBuilder11.AppendLine(ref handler);
		stringBuilder.AppendLine("3. Khuyến nghị thi công:");
		stringBuilder.AppendLine("   - Vệ sinh sạch sẽ bề mặt móng bê tông và làm nhám trước khi lắp dựng bản đế.");
		stringBuilder3 = stringBuilder;
		StringBuilder stringBuilder12 = stringBuilder3;
		handler = new StringBuilder.AppendInterpolatedStringHandler(94, 1, stringBuilder3);
		handler.AppendLiteral("   - Đổ vữa không co ngót (Non-shrink grout) mác cao chiều dày ");
		handler.AppendFormatted(pinnedBaseDesignInput_0.GroutThicknessMm, "0");
		handler.AppendLiteral(" mm chèn kín khoang đáy bản đế.");
		stringBuilder12.AppendLine(ref handler);
		stringBuilder3 = stringBuilder;
		StringBuilder stringBuilder13 = stringBuilder3;
		handler = new StringBuilder.AppendInterpolatedStringHandler(70, 1, stringBuilder3);
		handler.AppendLiteral("   - Siết chặt bu lông neo theo lực siết tiêu chuẩn định mức P0 = ");
		handler.AppendFormatted(pinnedBaseDesignResult_0.PretensionF0Kn, "F2");
		handler.AppendLiteral(" kN.");
		stringBuilder13.AppendLine(ref handler);
		stringBuilder.AppendLine("========================================================================================================");
		return stringBuilder.ToString();
		IL_20f9:
		handler.AppendFormatted((string?)obj9);
		handler.AppendLiteral(" MPa");
		StringBuilder stringBuilder14;
		stringBuilder14.AppendLine(ref handler);
		stringBuilder3 = stringBuilder;
		StringBuilder stringBuilder15 = stringBuilder3;
		handler = new StringBuilder.AppendInterpolatedStringHandler(51, 3, stringBuilder3);
		handler.AppendLiteral("   - Bố trí: ");
		handler.AppendFormatted(pinnedBaseDesignInput_0.FlangeStiffenerCount);
		handler.AppendLiteral(" sườn/cánh, dày ts = ");
		handler.AppendFormatted(pinnedBaseDesignInput_0.FlangeStiffenerThicknessMm, "0");
		handler.AppendLiteral(" mm, cao hs = ");
		handler.AppendFormatted(pinnedBaseDesignInput_0.FlangeStiffenerHeightMm, "0");
		handler.AppendLiteral(" mm");
		stringBuilder15.AppendLine(ref handler);
		stringBuilder3 = stringBuilder;
		stringBuilder8 = stringBuilder3;
		handler = new StringBuilder.AppendInterpolatedStringHandler(34, 2, stringBuilder3);
		handler.AppendLiteral("   - Kết quả kiểm tra: Tỷ số = ");
		if (pinnedBaseCheckItem4 != null)
		{
			obj6 = pinnedBaseCheckItem4.RatioPercentText;
			if (obj6 != null)
			{
				goto IL_21c5;
			}
		}
		else
		{
			obj6 = null;
		}
		obj6 = "—";
		goto IL_21c5;
		IL_02bf:
		object obj12;
		handler.AppendFormatted((string?)obj12);
		handler.AppendLiteral(" MPa ≤ [σ] = ");
		PinnedBaseCheckItem pinnedBaseCheckItem5;
		object obj13;
		if (pinnedBaseCheckItem5 == null)
		{
			obj13 = null;
		}
		else
		{
			obj13 = pinnedBaseCheckItem5.Capacity;
			if (obj13 != null)
			{
				goto IL_02e2;
			}
		}
		obj13 = "—";
		goto IL_02e2;
		IL_03ab:
		object obj14;
		handler.AppendFormatted((string?)obj14);
		handler.AppendLiteral(" → ");
		if (pinnedBaseCheckItem5 == null)
		{
			obj4 = null;
		}
		else
		{
			obj4 = pinnedBaseCheckItem5.StatusText;
			if (obj4 != null)
			{
				goto IL_03ce;
			}
		}
		obj4 = "OK";
		goto IL_03ce;
		IL_05a3:
		object obj15;
		handler.AppendFormatted((string?)obj15);
		StringBuilder stringBuilder16;
		stringBuilder16.AppendLine(ref handler);
		stringBuilder.AppendLine("   - Công thức toán học kiểm toán biên nóng chảy: τ_ws ≤ βs · fws · γc (TCVN 5575:2024 Điều 14.1.16)");
		stringBuilder3 = stringBuilder;
		stringBuilder2 = stringBuilder3;
		handler = new StringBuilder.AppendInterpolatedStringHandler(69, 3, stringBuilder3);
		handler.AppendLiteral("   - Diễn giải thế số biên nóng chảy: τ_ws = ");
		object obj16;
		if (pinnedBaseCheckItem2 != null)
		{
			obj16 = pinnedBaseCheckItem2.Demand;
			if (obj16 != null)
			{
				goto IL_05ee;
			}
		}
		else
		{
			obj16 = null;
		}
		obj16 = "—";
		goto IL_05ee;
		IL_0681:
		handler.AppendFormatted((string?)obj3);
		handler.AppendLiteral(" → ");
		if (pinnedBaseCheckItem2 == null)
		{
			obj11 = null;
		}
		else
		{
			obj11 = pinnedBaseCheckItem2.StatusText;
			if (obj11 != null)
			{
				goto IL_240b;
			}
		}
		obj11 = "OK";
		goto IL_240b;
		IL_0577:
		object obj17;
		handler.AppendFormatted((string?)obj17);
		handler.AppendLiteral(" → ");
		if (pinnedBaseCheckItem3 != null)
		{
			obj15 = pinnedBaseCheckItem3.StatusText;
			if (obj15 != null)
			{
				goto IL_05a3;
			}
		}
		else
		{
			obj15 = null;
		}
		obj15 = "OK";
		goto IL_05a3;
		IL_05ee:
		handler.AppendFormatted((string?)obj16);
		handler.AppendLiteral(" MPa ≤ ");
		if (pinnedBaseCheckItem2 != null)
		{
			obj2 = pinnedBaseCheckItem2.Capacity;
			if (obj2 != null)
			{
				goto IL_0616;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = "—";
		goto IL_0616;
		IL_02e2:
		handler.AppendFormatted((string?)obj13);
		handler.AppendLiteral(" MPa");
		StringBuilder stringBuilder17;
		stringBuilder17.AppendLine(ref handler);
		stringBuilder3 = stringBuilder;
		StringBuilder stringBuilder18 = stringBuilder3;
		handler = new StringBuilder.AppendInterpolatedStringHandler(55, 3, stringBuilder3);
		handler.AppendLiteral("   - Kích thước sườn bụng: ts = ");
		handler.AppendFormatted(pinnedBaseDesignInput_0.WebStiffenerThicknessMm, "0");
		handler.AppendLiteral(" mm, hs = ");
		handler.AppendFormatted(pinnedBaseDesignInput_0.WebStiffenerHeightMm, "0");
		handler.AppendLiteral(" mm, bs = ");
		handler.AppendFormatted(pinnedBaseDesignInput_0.WebStiffenerWidthMm, "0");
		handler.AppendLiteral(" mm");
		stringBuilder18.AppendLine(ref handler);
		stringBuilder3 = stringBuilder;
		stringBuilder5 = stringBuilder3;
		handler = new StringBuilder.AppendInterpolatedStringHandler(34, 2, stringBuilder3);
		handler.AppendLiteral("   - Kết quả kiểm tra: Tỷ số = ");
		if (pinnedBaseCheckItem5 == null)
		{
			obj14 = null;
		}
		else
		{
			obj14 = pinnedBaseCheckItem5.RatioPercentText;
			if (obj14 != null)
			{
				goto IL_03ab;
			}
		}
		obj14 = "—";
		goto IL_03ab;
		IL_0bb8:
		string value7 = (string)obj;
		value6 = pinnedBaseDesignResult_0.MaxRatioCheckName ?? "Ép mặt bê tông móng dưới bản đế";
		text = ((!pinnedBaseDesignResult_0.IsPass) ? "KHÔNG ĐẠT" : "ĐẠT");
		stringBuilder.AppendLine("========================================================================================================");
		stringBuilder.AppendLine("                 BÁO CÁO THUYẾT MINH TÍNH TOÁN LIÊN KẾT CHÂN CỘT KHỚP (TCVN 5575:2024)                  ");
		stringBuilder.AppendLine("========================================================================================================");
		stringBuilder3 = stringBuilder;
		StringBuilder stringBuilder19 = stringBuilder3;
		handler = new StringBuilder.AppendInterpolatedStringHandler(58, 3, stringBuilder3);
		handler.AppendLiteral("Dự án: HtStructural | Cấu kiện: Cột ");
		handler.AppendFormatted(pinnedBaseDesignInput_0.ColumnName);
		handler.AppendLiteral(" - Tầng: ");
		handler.AppendFormatted(pinnedBaseDesignInput_0.Story);
		handler.AppendLiteral(" | Ngày lập: ");
		handler.AppendFormatted(DateTime.Now, "dd/MM/yyyy");
		stringBuilder19.AppendLine(ref handler);
		stringBuilder3 = stringBuilder;
		StringBuilder stringBuilder20 = stringBuilder3;
		handler = new StringBuilder.AppendInterpolatedStringHandler(77, 4, stringBuilder3);
		handler.AppendLiteral("Tổ hợp kiểm tra tính toán: ");
		handler.AppendFormatted(pinnedBaseComboForce_0.ComboName);
		handler.AppendLiteral(" (Lực dọc: N = ");
		handler.AppendFormatted(pinnedBaseComboForce_0.AxialKn, "F2");
		handler.AppendLiteral(" kN | Cắt: V = ");
		handler.AppendFormatted(pinnedBaseComboForce_0.ResultantShearKn, "F2");
		handler.AppendLiteral(" kN | Uốn: M = ");
		handler.AppendFormatted(pinnedBaseComboForce_0.ResultantMomentKnm, "F2");
		handler.AppendLiteral(" kNm)");
		stringBuilder20.AppendLine(ref handler);
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("--------------------------------------------------------------------------------------------------------");
		stringBuilder.AppendLine("PHẦN A: THÔNG TIN THIẾT KẾ, VẬT LIỆU VÀ TẢI TRỌNG ĐẦU VÀO");
		stringBuilder.AppendLine("--------------------------------------------------------------------------------------------------------");
		stringBuilder.AppendLine("1. Tiêu chuẩn áp dụng & Giả thiết tính toán:");
		stringBuilder.AppendLine("   - TCVN 5575:2024: Kết cấu thép - Tiêu chuẩn thiết kế (Mục 13 & Phụ lục L - Liên kết chân cột khớp).");
		stringBuilder.AppendLine("   - TCVN 2737:2023: Tải trọng và tác động.");
		stringBuilder.AppendLine("   - TCVN 5574:2018: Thiết kế kết cấu bê tông và bê tông cốt thép.");
		stringBuilder.AppendLine("   - Giả thiết khớp: Bản đế mỏng linh hoạt, bu lông neo bố trí gần trục trung hòa / tim cột, cho phép xoay tự do.");
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("2. Đặc tính vật liệu chế tạo:");
		stringBuilder3 = stringBuilder;
		StringBuilder stringBuilder21 = stringBuilder3;
		handler = new StringBuilder.AppendInterpolatedStringHandler(81, 5, stringBuilder3);
		handler.AppendLiteral("   - Thép hình & bản đế: Mác thép ");
		handler.AppendFormatted(pinnedBaseDesignInput_0.MaterialPresetName);
		handler.AppendLiteral(" | fy = ");
		handler.AppendFormatted(pinnedBaseDesignInput_0.FyMpa, "0");
		handler.AppendLiteral(" MPa | fu = ");
		handler.AppendFormatted(pinnedBaseDesignInput_0.FuMpa, "0");
		handler.AppendLiteral(" MPa | f = ");
		handler.AppendFormatted(num, "F1");
		handler.AppendLiteral(" MPa | fv = ");
		handler.AppendFormatted(value, "F1");
		handler.AppendLiteral(" MPa");
		stringBuilder21.AppendLine(ref handler);
		stringBuilder3 = stringBuilder;
		StringBuilder stringBuilder22 = stringBuilder3;
		handler = new StringBuilder.AppendInterpolatedStringHandler(95, 5, stringBuilder3);
		handler.AppendLiteral("   - Bê tông móng: Cấp độ bền ");
		handler.AppendFormatted(pinnedBaseDesignInput_0.ConcreteName);
		handler.AppendLiteral(" | Rb = ");
		handler.AppendFormatted(pinnedBaseDesignInput_0.RbMpa, "F1");
		handler.AppendLiteral(" MPa | Rbt = ");
		handler.AppendFormatted(pinnedBaseDesignInput_0.RbtMpa, "F2");
		handler.AppendLiteral(" MPa | Rb,loc = ");
		handler.AppendFormatted(num5, "F2");
		handler.AppendLiteral(" MPa (Hệ số tăng cường ψ = ");
		handler.AppendFormatted(pinnedBaseDesignInput_0.PsiBearing, "F2");
		handler.AppendLiteral(")");
		stringBuilder22.AppendLine(ref handler);
		stringBuilder3 = stringBuilder;
		StringBuilder stringBuilder23 = stringBuilder3;
		handler = new StringBuilder.AppendInterpolatedStringHandler(83, 4, stringBuilder3);
		handler.AppendLiteral("   - Bu lông neo: Cấp bền ");
		handler.AppendFormatted(pinnedBaseDesignInput_0.AnchorSteelName);
		handler.AppendLiteral(" | Đường kính d = ");
		handler.AppendFormatted(pinnedBaseDesignInput_0.BoltDiameterMm, "0");
		handler.AppendLiteral(" mm | Diện tích Asa = ");
		handler.AppendFormatted(pinnedBaseDesignInput_0.BoltAsaMm2, "0");
		handler.AppendLiteral(" mm² | ftb = ");
		handler.AppendFormatted(num2, "F1");
		handler.AppendLiteral(" MPa");
		stringBuilder23.AppendLine(ref handler);
		stringBuilder3 = stringBuilder;
		StringBuilder stringBuilder24 = stringBuilder3;
		handler = new StringBuilder.AppendInterpolatedStringHandler(67, 4, stringBuilder3);
		handler.AppendLiteral("   - Que hàn liên kết: Mác ");
		handler.AppendFormatted(pinnedBaseDesignInput_0.WeldRodName);
		handler.AppendLiteral(" | fwun = ");
		handler.AppendFormatted(pinnedBaseDesignInput_0.FwunMpa, "0");
		handler.AppendLiteral(" MPa | fwf = ");
		handler.AppendFormatted(value2, "F1");
		handler.AppendLiteral(" MPa | fws = ");
		handler.AppendFormatted(value3, "F1");
		handler.AppendLiteral(" MPa");
		stringBuilder24.AppendLine(ref handler);
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("3. Kích thước hình học cấu tạo liên kết:");
		stringBuilder3 = stringBuilder;
		StringBuilder stringBuilder25 = stringBuilder3;
		handler = new StringBuilder.AppendInterpolatedStringHandler(55, 5, stringBuilder3);
		handler.AppendLiteral("   - Tiết diện cột: Thép H ");
		handler.AppendFormatted(pinnedBaseDesignInput_0.HeightMm, "0");
		handler.AppendLiteral("x");
		handler.AppendFormatted(pinnedBaseDesignInput_0.FlangeWidthMm, "0");
		handler.AppendLiteral("x");
		handler.AppendFormatted(pinnedBaseDesignInput_0.WebThicknessMm, "0");
		handler.AppendLiteral("x");
		handler.AppendFormatted(pinnedBaseDesignInput_0.FlangeThicknessMm, "0");
		handler.AppendLiteral(" mm | Diện tích Ac = ");
		handler.AppendFormatted(value4, "F1");
		handler.AppendLiteral(" cm²");
		stringBuilder25.AppendLine(ref handler);
		stringBuilder3 = stringBuilder;
		StringBuilder stringBuilder26 = stringBuilder3;
		handler = new StringBuilder.AppendInterpolatedStringHandler(87, 4, stringBuilder3);
		handler.AppendLiteral("   - Bản đế chịu lực: Dài Lp = ");
		handler.AppendFormatted(pinnedBaseDesignInput_0.PlateLengthMm, "0");
		handler.AppendLiteral(" mm | Rộng Bp = ");
		handler.AppendFormatted(pinnedBaseDesignInput_0.PlateWidthMm, "0");
		handler.AppendLiteral(" mm | Dày tp = ");
		handler.AppendFormatted(pinnedBaseDesignInput_0.PlateThicknessMm, "0");
		handler.AppendLiteral(" mm | Diện tích Ap = ");
		handler.AppendFormatted(value5, "F1");
		handler.AppendLiteral(" cm²");
		stringBuilder26.AppendLine(ref handler);
		stringBuilder3 = stringBuilder;
		StringBuilder stringBuilder27 = stringBuilder3;
		handler = new StringBuilder.AppendInterpolatedStringHandler(68, 3, stringBuilder3);
		handler.AppendLiteral("   - Bố trí bu lông neo: Tổng số ");
		handler.AppendFormatted(num3);
		handler.AppendLiteral(" bu lông (");
		handler.AppendFormatted(pinnedBaseDesignInput_0.BoltCountX);
		handler.AppendLiteral(" neo theo X, ");
		handler.AppendFormatted(pinnedBaseDesignInput_0.BoltCountY);
		handler.AppendLiteral(" neo theo Y)");
		stringBuilder27.AppendLine(ref handler);
		stringBuilder3 = stringBuilder;
		StringBuilder stringBuilder28 = stringBuilder3;
		handler = new StringBuilder.AppendInterpolatedStringHandler(69, 3, stringBuilder3);
		handler.AppendLiteral("     + Bước neo X: ");
		handler.AppendFormatted(pinnedBaseDesignInput_0.BoltSpacingXMm, "0");
		handler.AppendLiteral(" mm | Bước neo Y: ");
		handler.AppendFormatted(pinnedBaseDesignInput_0.BoltSpacingYMm, "0");
		handler.AppendLiteral(" mm | Đường kính lỗ bu lông: ");
		handler.AppendFormatted(pinnedBaseDesignInput_0.BoltHoleDiameterMm, "0");
		handler.AppendLiteral(" mm");
		stringBuilder28.AppendLine(ref handler);
		stringBuilder3 = stringBuilder;
		StringBuilder stringBuilder29 = stringBuilder3;
		handler = new StringBuilder.AppendInterpolatedStringHandler(84, 2, stringBuilder3);
		handler.AppendLiteral("     + Chiều sâu chôn ngàm: Lan = ");
		handler.AppendFormatted(pinnedBaseDesignInput_0.EmbedmentDepthMm, "0");
		handler.AppendLiteral(" mm | Khoảng cách tim neo tới mép móng: Cmin = ");
		handler.AppendFormatted(pinnedBaseDesignInput_0.FoundationEdgeDistanceMm, "0");
		handler.AppendLiteral(" mm");
		stringBuilder29.AppendLine(ref handler);
		stringBuilder.AppendLine("   - Hệ sườn gia cường bản đế:");
		stringBuilder3 = stringBuilder;
		StringBuilder stringBuilder30 = stringBuilder3;
		handler = new StringBuilder.AppendInterpolatedStringHandler(22, 1, stringBuilder3);
		handler.AppendLiteral("     + Sườn bản bụng: ");
		handler.AppendFormatted((!pinnedBaseDesignInput_0.HasWebStiffener) ? "Không bố trí" : $"Dày {pinnedBaseDesignInput_0.WebStiffenerThicknessMm:0} mm, cao {pinnedBaseDesignInput_0.WebStiffenerHeightMm:0} mm, rộng {pinnedBaseDesignInput_0.WebStiffenerWidthMm:0} mm");
		stringBuilder30.AppendLine(ref handler);
		stringBuilder3 = stringBuilder;
		StringBuilder stringBuilder31 = stringBuilder3;
		handler = new StringBuilder.AppendInterpolatedStringHandler(22, 1, stringBuilder3);
		handler.AppendLiteral("     + Sườn bản cánh: ");
		handler.AppendFormatted(pinnedBaseDesignInput_0.HasFlangeStiffener ? $"{pinnedBaseDesignInput_0.FlangeStiffenerCount} sườn/cánh, dày {pinnedBaseDesignInput_0.FlangeStiffenerThicknessMm:0} mm, cao {pinnedBaseDesignInput_0.FlangeStiffenerHeightMm:0} mm" : "Không bố trí");
		stringBuilder31.AppendLine(ref handler);
		stringBuilder3 = stringBuilder;
		StringBuilder stringBuilder32 = stringBuilder3;
		handler = new StringBuilder.AppendInterpolatedStringHandler(35, 1, stringBuilder3);
		handler.AppendLiteral("     + Then chống cắt (Shear Key): ");
		handler.AppendFormatted((!pinnedBaseDesignInput_0.HasShearKey) ? "Không sử dụng (Dùng ma sát mặt đế và bu lông)" : $"Bản then {pinnedBaseDesignInput_0.ShearKeyWidthMm:0}x{pinnedBaseDesignInput_0.ShearKeyThicknessMm:0}x{pinnedBaseDesignInput_0.ShearKeyDepthMm:0} mm");
		stringBuilder32.AppendLine(ref handler);
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("4. Nội lực tính toán tổ hợp ULS:");
		stringBuilder3 = stringBuilder;
		StringBuilder stringBuilder33 = stringBuilder3;
		handler = new StringBuilder.AppendInterpolatedStringHandler(34, 2, stringBuilder3);
		handler.AppendLiteral("   - Lực dọc tính toán: N = ");
		handler.AppendFormatted(pinnedBaseComboForce_0.AxialKn, "F2");
		handler.AppendLiteral(" kN (");
		handler.AppendFormatted(pinnedBaseComboForce_0.IsUplift ? "LỰC NHỔ KÉO CỘT" : "LỰC NÉN DỌC TRỤC");
		handler.AppendLiteral(")");
		stringBuilder33.AppendLine(ref handler);
		stringBuilder3 = stringBuilder;
		StringBuilder stringBuilder34 = stringBuilder3;
		handler = new StringBuilder.AppendInterpolatedStringHandler(71, 3, stringBuilder3);
		handler.AppendLiteral("   - Lực cắt tính toán: Vx = ");
		handler.AppendFormatted(pinnedBaseComboForce_0.ShearXKn, "F2");
		handler.AppendLiteral(" kN | Vy = ");
		handler.AppendFormatted(pinnedBaseComboForce_0.ShearYKn, "F2");
		handler.AppendLiteral(" kN → Lực cắt tổng hợp: V = ");
		handler.AppendFormatted(pinnedBaseComboForce_0.ResultantShearKn, "F2");
		handler.AppendLiteral(" kN");
		stringBuilder34.AppendLine(ref handler);
		stringBuilder3 = stringBuilder;
		StringBuilder stringBuilder35 = stringBuilder3;
		handler = new StringBuilder.AppendInterpolatedStringHandler(96, 3, stringBuilder3);
		handler.AppendLiteral("   - Momen uốn tính toán: Mx = ");
		handler.AppendFormatted(pinnedBaseComboForce_0.MomentXKnm, "F2");
		handler.AppendLiteral(" kNm | My = ");
		handler.AppendFormatted(pinnedBaseComboForce_0.MomentYKnm, "F2");
		handler.AppendLiteral(" kNm → Momen tổng hợp: M = ");
		handler.AppendFormatted(pinnedBaseComboForce_0.ResultantMomentKnm, "F2");
		handler.AppendLiteral(" kNm (Khớp chân cột M ≈ 0)");
		stringBuilder35.AppendLine(ref handler);
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("----------------------------------------------------------------------------------------------------------------------------------------------------------------");
		stringBuilder.AppendLine("PHẦN B: BẢNG TỔNG HỢP ĐỐI SOÁT KIỂM TOÁN VÀ CÔNG THỨC TOÁN HỌC (TCVN 5575:2024 / TCVN 2737:2023)");
		stringBuilder.AppendLine("----------------------------------------------------------------------------------------------------------------------------------------------------------------");
		stringBuilder.AppendLine(string.Format("{0,-4} | {1,-34} | {2,-38} | {3,-42} | {4,-10} | {5,-6} | {6,-15}", "STT", "Hạng mục kiểm tra", "Công thức toán học", "Diễn giải thế số", "Tỷ số (%)", "Đ.Giá", "Tiêu chuẩn"));
		stringBuilder.AppendLine("----------------------------------------------------------------------------------------------------------------------------------------------------------------");
		int num6 = 1;
		foreach (PinnedBaseCheckItem check in pinnedBaseDesignResult_0.Checks)
		{
			string text2 = check.Name ?? "";
			if (text2.Length > 34)
			{
				text2 = text2.Substring(0, 31) + "...";
			}
			string text3 = check.Formula ?? "—";
			if (text3.Length > 38)
			{
				text3 = text3.Substring(0, 35) + "...";
			}
			string text4 = check.Substitution ?? "—";
			if (text4.Length > 42)
			{
				text4 = text4.Substring(0, 39) + "...";
			}
			string text5 = check.Clause ?? "TCVN 5575:2024";
			if (text5.Length > 15)
			{
				text5 = text5.Substring(0, 13) + "..";
			}
			stringBuilder.AppendLine($"{num6++,-4} | {text2,-34} | {text3,-38} | {text4,-42} | {check.Ratio * 100.0,9:F2}% | {check.StatusText,-6} | {text5,-15}");
		}
		stringBuilder.AppendLine("----------------------------------------------------------------------------------------------------------------------------------------------------------------");
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("--------------------------------------------------------------------------------------------------------");
		stringBuilder.AppendLine("PHẦN C: PHỤ LỤC TÍNH TOÁN CHI TIẾT THEO TCVN 5575:2024");
		stringBuilder.AppendLine("--------------------------------------------------------------------------------------------------------");
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("1. BƯỚC 1: KIỂM TRA ỨNG SUẤT ÉP MẶT BÊ TÔNG MÓNG DƯỚI BẢN ĐẾ");
		double qMaxMpa = pinnedBaseDesignResult_0.QMaxMpa;
		stringBuilder.AppendLine("   - Công thức toán học kiểm toán: q_max ≤ q_d = min(R_b, ψ·R_b,loc) (TCVN 5574:2018 Điều 8.1.5)");
		stringBuilder3 = stringBuilder;
		StringBuilder stringBuilder36 = stringBuilder3;
		handler = new StringBuilder.AppendInterpolatedStringHandler(70, 4, stringBuilder3);
		handler.AppendLiteral("   - Diễn giải thế số: q_max = ");
		handler.AppendFormatted(qMaxMpa, "F3");
		handler.AppendLiteral(" MPa ≤ q_d = ");
		handler.AppendFormatted(num5, "F3");
		handler.AppendLiteral(" MPa (với ψ = ");
		handler.AppendFormatted(pinnedBaseDesignInput_0.PsiBearing, "F2");
		handler.AppendLiteral(", Rb = ");
		handler.AppendFormatted(pinnedBaseDesignInput_0.RbMpa, "F1");
		handler.AppendLiteral(" MPa)");
		stringBuilder36.AppendLine(ref handler);
		stringBuilder3 = stringBuilder;
		StringBuilder stringBuilder37 = stringBuilder3;
		handler = new StringBuilder.AppendInterpolatedStringHandler(66, 4, stringBuilder3);
		handler.AppendLiteral("   - Diện tích truyền tải bản đế: Ap = Lp * Bp = ");
		handler.AppendFormatted(pinnedBaseDesignInput_0.PlateLengthMm, "0");
		handler.AppendLiteral(" * ");
		handler.AppendFormatted(pinnedBaseDesignInput_0.PlateWidthMm, "0");
		handler.AppendLiteral(" = ");
		handler.AppendFormatted(pinnedBaseDesignInput_0.PlateLengthMm * pinnedBaseDesignInput_0.PlateWidthMm, "0");
		handler.AppendLiteral(" mm² = ");
		handler.AppendFormatted(value5, "F1");
		handler.AppendLiteral(" cm²");
		stringBuilder37.AppendLine(ref handler);
		stringBuilder3 = stringBuilder;
		StringBuilder stringBuilder38 = stringBuilder3;
		handler = new StringBuilder.AppendInterpolatedStringHandler(48, 4, stringBuilder3);
		handler.AppendLiteral("   - Kết quả kiểm tra: q_max / q_d = ");
		handler.AppendFormatted(qMaxMpa, "F3");
		handler.AppendLiteral(" / ");
		handler.AppendFormatted(num5, "F3");
		handler.AppendLiteral(" = ");
		handler.AppendFormatted(qMaxMpa / Math.Max(0.01, num5) * 100.0, "F2");
		handler.AppendLiteral("% → ");
		handler.AppendFormatted((qMaxMpa > num5) ? "KHÔNG ĐẠT (FAIL)" : "ĐẠT (OK)");
		handler.AppendLiteral(".");
		stringBuilder38.AppendLine(ref handler);
		stringBuilder.AppendLine("   - Chú thích: Chân cột khớp truyền lực nén trực tiếp và đều lên bản đế.");
		stringBuilder.AppendLine("     Toàn bộ diện tích tiếp xúc tì ép, không có hiện tượng tách bản do mô-men.");
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("2. BƯỚC 2: PHÂN TÍCH VÀ TÍNH TOÁN CHIỀU DÀY CÁC Ô BẢN ĐẾ THÉP (BASE PLATE)");
		stringBuilder.AppendLine("   - Công thức toán học kiểm toán: M_max / M_Rd = (t_p,req / t_p)² ≤ 1.0 (với t_p,req = √(6 · M_max / (γc · f))) (TCVN 5575:2024 Mục 13)");
		stringBuilder3 = stringBuilder;
		StringBuilder stringBuilder39 = stringBuilder3;
		handler = new StringBuilder.AppendInterpolatedStringHandler(83, 5, stringBuilder3);
		handler.AppendLiteral("   - Diễn giải thế số: t_p = ");
		handler.AppendFormatted(pinnedBaseDesignInput_0.PlateThicknessMm, "F1");
		handler.AppendLiteral(" mm vs t_p,req = ");
		handler.AppendFormatted(plateThicknessRequiredMm, "F2");
		handler.AppendLiteral(" mm (M_max = ");
		handler.AppendFormatted(pinnedBasePlatePanelResult?.MomentNmmPerMm ?? 0.0, "F1");
		handler.AppendLiteral(" N·mm/mm tại ");
		handler.AppendFormatted(value7);
		handler.AppendLiteral(", f = ");
		handler.AppendFormatted(num, "F1");
		handler.AppendLiteral(" MPa)");
		stringBuilder39.AppendLine(ref handler);
		stringBuilder3 = stringBuilder;
		StringBuilder stringBuilder40 = stringBuilder3;
		handler = new StringBuilder.AppendInterpolatedStringHandler(56, 4, stringBuilder3);
		handler.AppendLiteral("   - Kết quả kiểm tra: (t_p,req / t_p)² = (");
		handler.AppendFormatted(plateThicknessRequiredMm, "F2");
		handler.AppendLiteral(" / ");
		handler.AppendFormatted(pinnedBaseDesignInput_0.PlateThicknessMm, "F1");
		handler.AppendLiteral(")² = ");
		handler.AppendFormatted(Math.Pow(plateThicknessRequiredMm / Math.Max(1.0, pinnedBaseDesignInput_0.PlateThicknessMm), 2.0) * 100.0, "F2");
		handler.AppendLiteral("% → ");
		handler.AppendFormatted((pinnedBaseDesignInput_0.PlateThicknessMm < plateThicknessRequiredMm) ? "KHÔNG ĐẠT (FAIL)" : "ĐẠT (OK)");
		handler.AppendLiteral(".");
		stringBuilder40.AppendLine(ref handler);
		stringBuilder.AppendLine("   - Bảng tổng hợp mô-men uốn và chiều dày yêu cầu từng ô bản đế:");
		stringBuilder.AppendLine("     ------------------------------------------------------------------------------------------------");
		stringBuilder.AppendLine(string.Format("     {0,-6} | {1,-26} | {2,-18} | {3,-12} | {4,-14} | {5,-10} | {6,-8}", "Mã ô", "Loại liên kết", "Kích thước (mm)", "Tỷ số & α", "M_max (Nmm/mm)", "tp,req(mm)", "Đánh giá"));
		stringBuilder.AppendLine("     ------------------------------------------------------------------------------------------------");
		foreach (PinnedBasePlatePanelResult panel in pinnedBaseDesignResult_0.Panels)
		{
			string text6 = ((!panel.IsGoverning) ? "Thỏa" : "★ Khống chế");
			string text7 = panel.DimensionsText ?? $"{panel.Dim1Mm:F0}x{panel.Dim2Mm:F0}";
			if (text7.Length > 18)
			{
				text7 = text7.Substring(0, 16) + "..";
			}
			string text8 = $"α={panel.Alpha:F4}";
			stringBuilder.AppendLine($"     {panel.ShortCode,-6} | {panel.TypeName,-26} | {text7,-18} | {text8,-12} | {panel.MomentNmmPerMm,14:F1} | {panel.RequiredThicknessMm,10:F2} | {text6,-8}");
		}
		stringBuilder.AppendLine("     ------------------------------------------------------------------------------------------------");
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("3. BƯỚC 3: KIỂM TRA KHẢ NĂNG CHỐNG TRƯỢT NGANG CỦA LIÊN KẾT (SHEAR RESISTANCE)");
		stringBuilder.AppendLine("   - Công thức toán học kiểm toán: V ≤ V_Rd = V_friction + V_key (hoặc V_friction + V_bolt) (TCVN 5575:2024 Mục L.4.8)");
		double num7 = ((pinnedBaseDesignInput_0.FrictionCoefficient <= 0.0) ? 0.25 : pinnedBaseDesignInput_0.FrictionCoefficient);
		double num8 = ((pinnedBaseDesignResult_0.FrictionCapacityKn <= 0.0) ? Math.Max(0.0, pinnedBaseComboForce_0.AxialKn * num7) : pinnedBaseDesignResult_0.FrictionCapacityKn);
		double num9 = ((pinnedBaseDesignResult_0.ShearCapacityKn <= 0.0) ? num8 : pinnedBaseDesignResult_0.ShearCapacityKn);
		stringBuilder3 = stringBuilder;
		StringBuilder stringBuilder41 = stringBuilder3;
		handler = new StringBuilder.AppendInterpolatedStringHandler(64, 4, stringBuilder3);
		handler.AppendLiteral("   - Diễn giải thế số: V = ");
		handler.AppendFormatted(pinnedBaseComboForce_0.ResultantShearKn, "F2");
		handler.AppendLiteral(" kN ≤ V_Rd = ");
		handler.AppendFormatted(num9, "F2");
		handler.AppendLiteral(" kN (với Vf = ");
		handler.AppendFormatted(num8, "F2");
		handler.AppendLiteral(" kN, μ = ");
		handler.AppendFormatted(num7, "F2");
		handler.AppendLiteral(")");
		stringBuilder41.AppendLine(ref handler);
		stringBuilder3 = stringBuilder;
		StringBuilder stringBuilder42 = stringBuilder3;
		handler = new StringBuilder.AppendInterpolatedStringHandler(45, 4, stringBuilder3);
		handler.AppendLiteral("   - Kết quả kiểm tra: V / V_Rd = ");
		handler.AppendFormatted(pinnedBaseComboForce_0.ResultantShearKn, "F2");
		handler.AppendLiteral(" / ");
		handler.AppendFormatted(num9, "F2");
		handler.AppendLiteral(" = ");
		handler.AppendFormatted(pinnedBaseComboForce_0.ResultantShearKn / Math.Max(0.01, num9) * 100.0, "F2");
		handler.AppendLiteral("% → ");
		handler.AppendFormatted((pinnedBaseComboForce_0.ResultantShearKn > num9) ? "KHÔNG ĐẠT (FAIL)" : "ĐẠT (OK)");
		handler.AppendLiteral(".");
		stringBuilder42.AppendLine(ref handler);
		if (pinnedBaseDesignInput_0.HasShearKey)
		{
			double value8 = Math.Round(pinnedBaseDesignInput_0.ShearKeyWidthMm * pinnedBaseDesignInput_0.ShearKeyDepthMm * num5 * 0.8 / 1000.0, 2);
			stringBuilder3 = stringBuilder;
			StringBuilder stringBuilder43 = stringBuilder3;
			handler = new StringBuilder.AppendInterpolatedStringHandler(50, 4, stringBuilder3);
			handler.AppendLiteral("   - Then chống cắt (Shear Key) ");
			handler.AppendFormatted(pinnedBaseDesignInput_0.ShearKeyWidthMm, "0");
			handler.AppendLiteral("x");
			handler.AppendFormatted(pinnedBaseDesignInput_0.ShearKeyThicknessMm, "0");
			handler.AppendLiteral("x");
			handler.AppendFormatted(pinnedBaseDesignInput_0.ShearKeyDepthMm, "0");
			handler.AppendLiteral(" mm: V_key = ");
			handler.AppendFormatted(value8, "F2");
			handler.AppendLiteral(" kN");
			stringBuilder43.AppendLine(ref handler);
		}
		else
		{
			double value9 = Math.Round((double)num3 * 0.2 * num2 * pinnedBaseDesignInput_0.BoltAsaMm2 / 1000.0, 2);
			stringBuilder3 = stringBuilder;
			StringBuilder stringBuilder44 = stringBuilder3;
			handler = new StringBuilder.AppendInterpolatedStringHandler(48, 1, stringBuilder3);
			handler.AppendLiteral("   - Khả năng bu lông neo chịu cắt: V_bolt = ");
			handler.AppendFormatted(value9, "F2");
			handler.AppendLiteral(" kN");
			stringBuilder44.AppendLine(ref handler);
		}
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("4. BƯỚC 4: TÍNH TOÁN VÀ KIỂM TRA BU LÔNG NEO (ANCHOR BOLTS)");
		stringBuilder.AppendLine("   - Công thức toán học kiểm toán: k_0 · P_max / (A_sa · f_ba) ≤ 1.0 (TCVN 5575:2024 Điều 6.5)");
		if (!pinnedBaseComboForce_0.IsUplift)
		{
			stringBuilder.AppendLine("   - Chân cột chịu lực nén dọc trục (N > 0). Không xuất hiện lực nhổ kéo trong bu lông neo.");
			stringBuilder3 = stringBuilder;
			StringBuilder stringBuilder45 = stringBuilder3;
			handler = new StringBuilder.AppendInterpolatedStringHandler(61, 1, stringBuilder3);
			handler.AppendLiteral("   - Lực siết định mức ban đầu khi lắp dựng: F_preload = ");
			handler.AppendFormatted(pinnedBaseDesignResult_0.PretensionF0Kn, "F2");
			handler.AppendLiteral(" kN.");
			stringBuilder45.AppendLine(ref handler);
		}
		else
		{
			stringBuilder3 = stringBuilder;
			StringBuilder stringBuilder46 = stringBuilder3;
			handler = new StringBuilder.AppendInterpolatedStringHandler(55, 1, stringBuilder3);
			handler.AppendLiteral("   - Chân cột chịu lực nhổ ULS: N = ");
			handler.AppendFormatted(pinnedBaseComboForce_0.AxialKn, "F2");
			handler.AppendLiteral(" kN (Lực kéo N < 0)");
			stringBuilder46.AppendLine(ref handler);
			double num10 = Math.Abs(pinnedBaseComboForce_0.AxialKn) / (double)Math.Max(1, num3);
			stringBuilder3 = stringBuilder;
			StringBuilder stringBuilder47 = stringBuilder3;
			handler = new StringBuilder.AppendInterpolatedStringHandler(61, 4, stringBuilder3);
			handler.AppendLiteral("   - Diễn giải thế số: Pt = |N| / n = ");
			handler.AppendFormatted(Math.Abs(pinnedBaseComboForce_0.AxialKn), "F2");
			handler.AppendLiteral(" / ");
			handler.AppendFormatted(num3);
			handler.AppendLiteral(" = ");
			handler.AppendFormatted(num10, "F2");
			handler.AppendLiteral(" kN ≤ [Ptb] = ");
			handler.AppendFormatted(num4, "F2");
			handler.AppendLiteral(" kN");
			stringBuilder47.AppendLine(ref handler);
			stringBuilder3 = stringBuilder;
			StringBuilder stringBuilder48 = stringBuilder3;
			handler = new StringBuilder.AppendInterpolatedStringHandler(47, 4, stringBuilder3);
			handler.AppendLiteral("   - Kết quả kiểm tra: Pt / [Ptb] = ");
			handler.AppendFormatted(num10, "F2");
			handler.AppendLiteral(" / ");
			handler.AppendFormatted(num4, "F2");
			handler.AppendLiteral(" = ");
			handler.AppendFormatted(num10 / Math.Max(0.01, num4) * 100.0, "F2");
			handler.AppendLiteral("% → ");
			handler.AppendFormatted((num10 > num4) ? "KHÔNG ĐẠT (FAIL)" : "ĐẠT (OK)");
			handler.AppendLiteral(".");
			stringBuilder48.AppendLine(ref handler);
		}
		double num11 = ((pinnedBaseDesignResult_0.EmbedmentRequiredMm <= 0.0) ? Math.Round(Math.Max(15.0 * pinnedBaseDesignInput_0.BoltDiameterMm, num2 / (2.5 * pinnedBaseDesignInput_0.RbtMpa) * pinnedBaseDesignInput_0.BoltDiameterMm), 0) : pinnedBaseDesignResult_0.EmbedmentRequiredMm);
		stringBuilder.AppendLine("   - Công thức chiều sâu chôn ngàm: H_act ≥ H_0 = 25·d_b (chữ L) hoặc 15·d_b (bản neo) (TCVN 5575:2024 Bảng L.1)");
		stringBuilder3 = stringBuilder;
		StringBuilder stringBuilder49 = stringBuilder3;
		handler = new StringBuilder.AppendInterpolatedStringHandler(46, 2, stringBuilder3);
		handler.AppendLiteral("   - Diễn giải thế số: H_act = ");
		handler.AppendFormatted(pinnedBaseDesignInput_0.EmbedmentDepthMm, "0");
		handler.AppendLiteral(" mm ≥ H_0 = ");
		handler.AppendFormatted(num11, "0");
		handler.AppendLiteral(" mm");
		stringBuilder49.AppendLine(ref handler);
		stringBuilder3 = stringBuilder;
		StringBuilder stringBuilder50 = stringBuilder3;
		handler = new StringBuilder.AppendInterpolatedStringHandler(53, 4, stringBuilder3);
		handler.AppendLiteral("   - Kết quả kiểm tra ngàm: H_0 / H_act = ");
		handler.AppendFormatted(num11, "0");
		handler.AppendLiteral(" / ");
		handler.AppendFormatted(pinnedBaseDesignInput_0.EmbedmentDepthMm, "0");
		handler.AppendLiteral(" = ");
		handler.AppendFormatted(num11 / Math.Max(1.0, pinnedBaseDesignInput_0.EmbedmentDepthMm) * 100.0, "F2");
		handler.AppendLiteral("% → ");
		handler.AppendFormatted((pinnedBaseDesignInput_0.EmbedmentDepthMm < num11) ? "KHÔNG ĐẠT (FAIL)" : "ĐẠT (OK)");
		handler.AppendLiteral(".");
		stringBuilder50.AppendLine(ref handler);
		stringBuilder3 = stringBuilder;
		StringBuilder stringBuilder51 = stringBuilder3;
		handler = new StringBuilder.AppendInterpolatedStringHandler(66, 3, stringBuilder3);
		handler.AppendLiteral("   - Khoảng cách tim neo tới mép móng: Cmin = ");
		handler.AppendFormatted(pinnedBaseDesignInput_0.FoundationEdgeDistanceMm, "0");
		handler.AppendLiteral(" mm >= 4*d = ");
		handler.AppendFormatted(4.0 * pinnedBaseDesignInput_0.BoltDiameterMm, "0");
		handler.AppendLiteral(" mm → ");
		handler.AppendFormatted((pinnedBaseDesignInput_0.FoundationEdgeDistanceMm < 4.0 * pinnedBaseDesignInput_0.BoltDiameterMm) ? "KHÔNG ĐẠT (FAIL)" : "ĐẠT (OK)");
		handler.AppendLiteral(".");
		stringBuilder51.AppendLine(ref handler);
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("5. BƯỚC 5: KIỂM TRA SƯỜN GIA CƯỜNG BẢN ĐẾ (NẾU CÓ)");
		if (pinnedBaseDesignInput_0.HasWebStiffener)
		{
			pinnedBaseCheckItem5 = pinnedBaseDesignResult_0.Checks.FirstOrDefault((PinnedBaseCheckItem x) => x.Key == "WebStiffener");
			stringBuilder.AppendLine("   - Công thức toán học kiểm toán sườn bụng: σ_eq = √(σ² + 3·τ²) ≤ γc · f (TCVN 5575:2024 Điều 8.2)");
			stringBuilder3 = stringBuilder;
			stringBuilder17 = stringBuilder3;
			handler = new StringBuilder.AppendInterpolatedStringHandler(47, 2, stringBuilder3);
			handler.AppendLiteral("   - Diễn giải thế số: σ_eq = ");
			if (pinnedBaseCheckItem5 != null)
			{
				obj12 = pinnedBaseCheckItem5.Demand;
				if (obj12 != null)
				{
					goto IL_02bf;
				}
			}
			else
			{
				obj12 = null;
			}
			obj12 = "—";
			goto IL_02bf;
		}
		stringBuilder.AppendLine("   - Không bố trí sườn bản bụng cột.");
		goto IL_03db;
		IL_03db:
		if (!pinnedBaseDesignInput_0.HasFlangeStiffener)
		{
			stringBuilder.AppendLine("   - Không bố trí sườn bản cánh cột.");
			goto IL_03f3;
		}
		pinnedBaseCheckItem4 = pinnedBaseDesignResult_0.Checks.FirstOrDefault((PinnedBaseCheckItem x) => x.Key == "FlangeStiffener");
		stringBuilder.AppendLine("   - Công thức toán học kiểm toán sườn cánh: σ_td ≤ f (TCVN 5575:2024 Điều 8.2)");
		stringBuilder3 = stringBuilder;
		stringBuilder14 = stringBuilder3;
		handler = new StringBuilder.AppendInterpolatedStringHandler(47, 2, stringBuilder3);
		handler.AppendLiteral("   - Diễn giải thế số: σ_td = ");
		if (pinnedBaseCheckItem4 == null)
		{
			obj8 = null;
		}
		else
		{
			obj8 = pinnedBaseCheckItem4.Demand;
			if (obj8 != null)
			{
				goto IL_20d1;
			}
		}
		obj8 = "—";
		goto IL_20d1;
		IL_0511:
		handler.AppendFormatted((string?)obj10);
		handler.AppendLiteral(" MPa (hf,c = ");
		handler.AppendFormatted(pinnedBaseDesignInput_0.WeldSizeFlangeMm, "0");
		handler.AppendLiteral(" mm)");
		stringBuilder7.AppendLine(ref handler);
		stringBuilder3 = stringBuilder;
		stringBuilder16 = stringBuilder3;
		handler = new StringBuilder.AppendInterpolatedStringHandler(47, 2, stringBuilder3);
		handler.AppendLiteral("   - Kết quả kiểm tra kim loại hàn: Tỷ số = ");
		if (pinnedBaseCheckItem3 == null)
		{
			obj17 = null;
		}
		else
		{
			obj17 = pinnedBaseCheckItem3.RatioPercentText;
			if (obj17 != null)
			{
				goto IL_0577;
			}
		}
		obj17 = "—";
		goto IL_0577;
	}

	private static PinnedBaseExplanationStep Step(int index, string title, string clause, string formula, string substitution, string evaluation, PinnedBaseCheckState state, string note)
	{
		string stateBadgeText = state switch
		{
			PinnedBaseCheckState.Review => "XEM XÉT", 
			PinnedBaseCheckState.Pass => "ĐẠT", 
			PinnedBaseCheckState.Fail => "KHÔNG ĐẠT", 
			_ => "THÔNG TIN", 
		};
		return new PinnedBaseExplanationStep
		{
			Index = index,
			Title = title,
			Clause = clause,
			Formula = formula,
			Substitution = substitution,
			Evaluation = evaluation,
			State = state,
			StateBadgeText = stateBadgeText,
			Note = note
		};
	}

	internal static bool z8dT336No5f2acYUfuv3()
	{
		return LQgMFN6N43BWxsRXsa79 == null;
	}
}
