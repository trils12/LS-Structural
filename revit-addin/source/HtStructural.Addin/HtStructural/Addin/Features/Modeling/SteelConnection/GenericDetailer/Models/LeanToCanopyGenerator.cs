using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.HtSteel.Core;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

internal static class LeanToCanopyGenerator
{
	private sealed class CimAUmJpaYx659jjDS1O
	{
		public WallFace Plane;

		public bool r2dJpkp6kjo;

		public List<WallFaceStation> JbmJpAajJWo = new List<WallFaceStation>();

		public double A;

		public double xVEJpFvXKJV;

		public double Tip;

		public double gZYJpYKlaRM;

		public double WXrJpdoUrD1;

		public double MainTop;

		public HtISection Member;

		public HtISection Column;

		public HtISection TdEJppTEnoO;

		public double fH6JptCkm5f = double.NaN;

		public double ItCJpzHF6yY;

		public double vNoJtVXdBTW;

		public double OXUJtn02uwg;

		public double t40JtsLkDoY;

		public List<double> Rows = new List<double>();

		public List<string> Warn = new List<string>();

		public List<double> VPFJtHwpe6L = new List<double>();

		internal static object BSDQCCfhYxloeAk4d5ng;

		public double SlopeLen => xVEJpFvXKJV / Math.Cos(A);

		public V3 Normal => Plane.N * Math.Sin(A) + V3.UnitZ * Math.Cos(A);

		public double enqJpK0Obw6(double double_8)
		{
			return gZYJpYKlaRM - double_8 * Math.Tan(A);
		}

		public double csIJpEJxSnZ(double double_8)
		{
			return xVEJpFvXKJV - double_8 * Math.Cos(A);
		}

		public double brMJp48Xsu0(double double_8)
		{
			return WXrJpdoUrD1 + double_8 * Math.Sin(A);
		}

		public double pieJpo12YZG(double double_8)
		{
			if (!(Tip > 1.0))
			{
				return vNoJtVXdBTW;
			}
			return vNoJtVXdBTW + (OXUJtn02uwg - vNoJtVXdBTW) * Math.Max(0.0, Math.Min(1.0, double_8 / Tip));
		}

		public HtPoint3 Pt(double u, double h, double z)
		{
			return Plane.Point(u, z, h);
		}

		internal static bool XEvsm1fhdJ2NJeopp5k2()
		{
			return BSDQCCfhYxloeAk4d5ng == null;
		}
	}

	[CompilerGenerated]
	private static string inuM0B33yVv;

	internal static object vqxsa6Quf51Cff7HCZvO;

	public static string LastReport
	{
		[CompilerGenerated]
		get
		{
			return inuM0B33yVv;
		}
		[CompilerGenerated]
		private set
		{
			inuM0B33yVv = value;
		}
	}

	private static V3 V(HtPoint3 p)
	{
		return new V3(p.X, p.Y, p.Z);
	}

	public static string Title(HtRoofSystem sys)
	{
		bool flag = sys.Kind == "LeanTo";
		string text = sys.Wall switch
		{
			"A" => flag ? "trái (trục A)" : "tường dọc trái", 
			"B" => (!flag) ? "tường dọc phải" : "phải", 
			"G1" => "đầu hồi đầu", 
			_ => "đầu hồi cuối", 
		};
		return (flag ? "Mái phụ " : "Canopy ") + text;
	}

	private static double OJdM0jbafaD(double double_0)
	{
		return Math.Round(double_0 / 50.0) * 50.0;
	}

	private static HtISection IGNM0NhddcG(double double_0)
	{
		if (!(double_0 > 6500.0))
		{
			return PartEditOperations.BroMh78v835("CMP-H300x150x6.5x9", "Q355", 300.0, 300.0, 150.0, 6.5, 9.0);
		}
		return PartEditOperations.BroMh78v835("CMP-H350x175x7x11", "Q355", 350.0, 350.0, 175.0, 7.0, 11.0);
	}

	private static HtISection iDHM0cCoLHt(double double_0)
	{
		double num = Math.Max(300.0, Math.Min(550.0, OJdM0jbafaD(double_0 * 0.06)));
		double num2 = Math.Max(250.0, num - 150.0);
		double num3 = ((double_0 <= 8000.0) ? 180.0 : 200.0);
		return PartEditOperations.BroMh78v835(string.Format(CultureInfo.InvariantCulture, "KMP-I-({0:0}-{1:0})x{2:0}x6x10", num2, num, num3), "Q355", num2, num, num3, 6.0, 10.0);
	}

	private static HtISection pnsM0TrblYg(double double_0)
	{
		double num = Math.Max(250.0, Math.Min(450.0, OJdM0jbafaD(double_0 * 0.15)));
		return PartEditOperations.BroMh78v835(string.Format(CultureInfo.InvariantCulture, "CS-I-({0:0}-150)x150x6x8", num), "Q355", num, 150.0, 150.0, 6.0, 8.0);
	}

	private static HtISection hdeM03EygeY()
	{
		return PartEditOperations.BroMh78v835("XG-Z200x68x20x2.2", "Q355", 200.0, 200.0, 68.0, 2.2, 2.5);
	}

	private static HtISection eu1M0ZJMuYl()
	{
		return PartEditOperations.BroMh78v835("XG-C150x50x20x2.0", "Q355", 150.0, 150.0, 50.0, 2.0, 2.0);
	}

	private static bool cgAM0PBUwPd(double double_0, double double_1, double double_2)
	{
		if (double_0 < double_1 - 10.0)
		{
			return false;
		}
		return double_0 <= double_2 + 10.0;
	}

	private static double LsKM0RiKcLF(HtSteelModel htSteelModel_0, object object_1, string string_1, double double_0, double double_1, double double_2)
	{
		double num = double.NaN;
		HtRoofSystem htRoofSystem = htSteelModel_0.RoofSystems.FirstOrDefault((HtRoofSystem s) => s.Kind == "WallGirt" && s.Wall == string_1);
		if (htRoofSystem != null)
		{
			foreach (HtWallOpening opening in htRoofSystem.Openings)
			{
				if (!WallGirtGenerator.xCdMXhemnYN(htSteelModel_0, object_1, opening.GridRef, out var double_3))
				{
					continue;
				}
				double num2 = double_3 + opening.OffsetMm;
				if (num2 + opening.WidthMm < double_0 || num2 > double_1)
				{
					continue;
				}
				HtISection? htISection = opening.HeaderSection;
				if (htISection == null)
				{
					htISection = htRoofSystem.Section;
					if (htISection == null)
					{
						goto IL_00a4;
					}
				}
				else if (htISection == null)
				{
					goto IL_00a4;
				}
				double num3 = htISection.TopFlangeWidthStart;
				goto IL_00ae;
				IL_00a4:
				num3 = 65.0;
				goto IL_00ae;
				IL_00ae:
				double num4 = num3;
				double num5 = ((WallFace)object_1).R3hMrWwPfMk + Math.Max(0.0, opening.SillMm) + opening.HeightMm + Math.Max(0.0, opening.HoodMm) + num4;
				num = (double.IsNaN(num) ? (num5 + 300.0) : Math.Max(num, num5 + 300.0));
			}
		}
		if (double.IsNaN(num))
		{
			num = ((WallFace)object_1).R3hMrWwPfMk + 0.6 * (double_2 - ((WallFace)object_1).R3hMrWwPfMk);
		}
		return Math.Ceiling(num / 50.0) * 50.0;
	}

	private static CimAUmJpaYx659jjDS1O? OiLM0JJ9vVj(HtSteelModel htSteelModel_0, HtRoofSystem htRoofSystem_0, out string string_1)
	{
		string_1 = string.Empty;
		bool flag = htRoofSystem_0.Kind == "LeanTo";
		string hK8JtM4wlML = (string.IsNullOrEmpty(htRoofSystem_0.Wall) ? "A" : htRoofSystem_0.Wall);
		if (!flag || !(hK8JtM4wlML != "A") || !(hK8JtM4wlML != "B"))
		{
			WallFace wallFace = WallGirtGenerator.NIsMX62HBvS(htSteelModel_0, hK8JtM4wlML);
			if (wallFace == null || wallFace.kYsMr8OSCcG.Count < 2)
			{
				string_1 = "Không nhận ra mặt " + Title(htRoofSystem_0) + " (cần ít nhất 2 cột / khung).";
				return null;
			}
			double f33Jte49DCx = wallFace.UMin;
			double c6lJtlNftjm = wallFace.UMax;
			if (WallGirtGenerator.xCdMXhemnYN(htSteelModel_0, wallFace, htRoofSystem_0.GridFrom, out var double_))
			{
				f33Jte49DCx = double_;
			}
			if (WallGirtGenerator.xCdMXhemnYN(htSteelModel_0, wallFace, htRoofSystem_0.GridTo, out var double_2))
			{
				c6lJtlNftjm = double_2;
			}
			if (!(c6lJtlNftjm >= f33Jte49DCx))
			{
				double num = f33Jte49DCx;
				f33Jte49DCx = c6lJtlNftjm;
				c6lJtlNftjm = num;
			}
			CimAUmJpaYx659jjDS1O cimAUmJpaYx659jjDS1O = new CimAUmJpaYx659jjDS1O
			{
				Plane = wallFace,
				r2dJpkp6kjo = flag
			};
			cimAUmJpaYx659jjDS1O.JbmJpAajJWo = wallFace.kYsMr8OSCcG.Where((WallFaceStation s) => cgAM0PBUwPd(s.U, f33Jte49DCx, c6lJtlNftjm)).ToList();
			if (cimAUmJpaYx659jjDS1O.JbmJpAajJWo.Count >= 2)
			{
				cimAUmJpaYx659jjDS1O.MainTop = cimAUmJpaYx659jjDS1O.JbmJpAajJWo.Min((WallFaceStation s) => s.TopZ);
				if (flag)
				{
					cimAUmJpaYx659jjDS1O.A = Math.Atan(Math.Max(1.0, htRoofSystem_0.LeanSlopePercent) / 100.0);
					double num2 = (cimAUmJpaYx659jjDS1O.xVEJpFvXKJV = Math.Max(1500.0, htRoofSystem_0.LeanWidthMm));
					cimAUmJpaYx659jjDS1O.Tip = num2 + Math.Max(0.0, htRoofSystem_0.LeanOverhangMm);
					cimAUmJpaYx659jjDS1O.WXrJpdoUrD1 = Math.Max(wallFace.R3hMrWwPfMk + 2000.0, htRoofSystem_0.LeanEaveHeightMm);
					cimAUmJpaYx659jjDS1O.gZYJpYKlaRM = cimAUmJpaYx659jjDS1O.WXrJpdoUrD1 + num2 * Math.Tan(cimAUmJpaYx659jjDS1O.A);
					cimAUmJpaYx659jjDS1O.Column = htRoofSystem_0.LeanColumnSection ?? IGNM0NhddcG(num2);
					cimAUmJpaYx659jjDS1O.Member = htRoofSystem_0.LeanRafterSection ?? iDHM0cCoLHt(num2);
					cimAUmJpaYx659jjDS1O.OXUJtn02uwg = cimAUmJpaYx659jjDS1O.Member.DepthStart;
					cimAUmJpaYx659jjDS1O.vNoJtVXdBTW = cimAUmJpaYx659jjDS1O.Member.DepthEnd;
					cimAUmJpaYx659jjDS1O.ItCJpzHF6yY = Math.Max(100.0, cimAUmJpaYx659jjDS1O.Column.DepthStart);
					cimAUmJpaYx659jjDS1O.fH6JptCkm5f = num2 - cimAUmJpaYx659jjDS1O.ItCJpzHF6yY * 0.5;
					cimAUmJpaYx659jjDS1O.TdEJppTEnoO = htRoofSystem_0.Section ?? hdeM03EygeY();
					cimAUmJpaYx659jjDS1O.t40JtsLkDoY = cimAUmJpaYx659jjDS1O.ItCJpzHF6yY / Math.Cos(cimAUmJpaYx659jjDS1O.A) + 150.0;
					if (cimAUmJpaYx659jjDS1O.gZYJpYKlaRM > cimAUmJpaYx659jjDS1O.MainTop - 50.0)
					{
						cimAUmJpaYx659jjDS1O.Warn.Add(string.Format(CultureInfo.InvariantCulture, "đầu kèo mái phụ tại cột chính cao {0:0} > đỉnh cột chính {1:0} - giảm cao diềm hoặc độ dốc", cimAUmJpaYx659jjDS1O.gZYJpYKlaRM, cimAUmJpaYx659jjDS1O.MainTop));
					}
				}
				else
				{
					cimAUmJpaYx659jjDS1O.A = Math.Atan(Math.Max(0.0, htRoofSystem_0.CanopySlopePercent) / 100.0);
					double num3 = Math.Max(500.0, htRoofSystem_0.CanopyProjectionMm);
					cimAUmJpaYx659jjDS1O.xVEJpFvXKJV = (cimAUmJpaYx659jjDS1O.Tip = num3);
					cimAUmJpaYx659jjDS1O.gZYJpYKlaRM = ((htRoofSystem_0.CanopyHeightMm <= 0.5) ? LsKM0RiKcLF(htSteelModel_0, wallFace, hK8JtM4wlML, f33Jte49DCx, c6lJtlNftjm, cimAUmJpaYx659jjDS1O.MainTop) : htRoofSystem_0.CanopyHeightMm);
					cimAUmJpaYx659jjDS1O.WXrJpdoUrD1 = cimAUmJpaYx659jjDS1O.gZYJpYKlaRM - num3 * Math.Tan(cimAUmJpaYx659jjDS1O.A);
					cimAUmJpaYx659jjDS1O.Member = htRoofSystem_0.CanopyBracketSection ?? pnsM0TrblYg(num3);
					cimAUmJpaYx659jjDS1O.vNoJtVXdBTW = cimAUmJpaYx659jjDS1O.Member.DepthStart;
					cimAUmJpaYx659jjDS1O.OXUJtn02uwg = cimAUmJpaYx659jjDS1O.Member.DepthEnd;
					cimAUmJpaYx659jjDS1O.TdEJppTEnoO = htRoofSystem_0.Section ?? eu1M0ZJMuYl();
					cimAUmJpaYx659jjDS1O.t40JtsLkDoY = Math.Max(30.0, cimAUmJpaYx659jjDS1O.TdEJppTEnoO.TopFlangeWidthStart) * 0.5 + 50.0;
					if (cimAUmJpaYx659jjDS1O.gZYJpYKlaRM > cimAUmJpaYx659jjDS1O.MainTop - 100.0)
					{
						cimAUmJpaYx659jjDS1O.Warn.Add(string.Format(CultureInfo.InvariantCulture, "console cao {0:0} sát / vượt đỉnh cột {1:0}", cimAUmJpaYx659jjDS1O.gZYJpYKlaRM, cimAUmJpaYx659jjDS1O.MainTop));
					}
					if (!(cimAUmJpaYx659jjDS1O.gZYJpYKlaRM - cimAUmJpaYx659jjDS1O.vNoJtVXdBTW >= wallFace.R3hMrWwPfMk + 2000.0))
					{
						cimAUmJpaYx659jjDS1O.Warn.Add("console thấp hơn 2 m so với nền");
					}
					if (htRoofSystem_0.CanopyTieRod && cimAUmJpaYx659jjDS1O.gZYJpYKlaRM + htRoofSystem_0.CanopyTieHeightMm > cimAUmJpaYx659jjDS1O.MainTop)
					{
						cimAUmJpaYx659jjDS1O.Warn.Add("điểm treo ty cao hơn đỉnh cột");
					}
					if (wallFace.v1FMrIaymyh && htRoofSystem_0.Cleats)
					{
						cimAUmJpaYx659jjDS1O.Warn.Add("đầu hồi: con bọ xà gồ canopy chưa tự gắn");
					}
				}
				cimAUmJpaYx659jjDS1O.Rows = RoofPurlinGenerator.cGGMrTFHTco(htRoofSystem_0, cimAUmJpaYx659jjDS1O.SlopeLen, cimAUmJpaYx659jjDS1O.t40JtsLkDoY, out var string_2);
				if (string_2.Length > 0)
				{
					cimAUmJpaYx659jjDS1O.Warn.Add(string_2);
				}
				HtRoofSystem htRoofSystem = htSteelModel_0.RoofSystems.FirstOrDefault((HtRoofSystem s) => s.Kind == "WallGirt" && s.Wall == hK8JtM4wlML);
				if (htRoofSystem != null)
				{
					try
					{
						WallGirtPreviewData wallGirtPreviewData = WallGirtGenerator.Preview(htSteelModel_0, htRoofSystem);
						if (wallGirtPreviewData != null)
						{
							cimAUmJpaYx659jjDS1O.VPFJtHwpe6L = wallGirtPreviewData.RowZ.ToList();
							double num4 = wallGirtPreviewData.GirtWidth * 0.5;
							for (int num5 = 0; num5 < wallGirtPreviewData.RowZ.Count; num5++)
							{
								double num6 = wallGirtPreviewData.RowZ[num5];
								if (num6 + num4 > cimAUmJpaYx659jjDS1O.gZYJpYKlaRM - cimAUmJpaYx659jjDS1O.vNoJtVXdBTW - 20.0 && !(num6 - num4 >= cimAUmJpaYx659jjDS1O.gZYJpYKlaRM + 20.0))
								{
									cimAUmJpaYx659jjDS1O.Warn.Add(string.Format(CultureInfo.InvariantCulture, "xà gồ tường hàng {0} (z = {1:0}) vướng {2} tại mặt cột - dịch hàng đó", num5 + 1, num6, flag ? "kèo mái phụ" : "console"));
								}
							}
						}
					}
					catch
					{
					}
				}
				return cimAUmJpaYx659jjDS1O;
			}
			string_1 = "Khoảng trục đã chọn phải chứa ít nhất 2 cột của mặt " + Title(htRoofSystem_0) + ".";
			return null;
		}
		string_1 = "Mái phụ chỉ dựng ở tường dọc trái hoặc phải.";
		return null;
	}

	public static LeanToPreviewData? Preview(HtSteelModel model, HtRoofSystem sys, out string error)
	{
		CimAUmJpaYx659jjDS1O cimAUmJpaYx659jjDS1O = OiLM0JJ9vVj(model, sys, out error);
		if (cimAUmJpaYx659jjDS1O == null)
		{
			return null;
		}
		LeanToPreviewData leanToPreviewData = new LeanToPreviewData
		{
			Kind = sys.Kind,
			Title = Title(sys),
			FloorZ = cimAUmJpaYx659jjDS1O.Plane.R3hMrWwPfMk,
			MainTopZ = cimAUmJpaYx659jjDS1O.MainTop,
			ZHigh = cimAUmJpaYx659jjDS1O.gZYJpYKlaRM,
			ZLow = cimAUmJpaYx659jjDS1O.WXrJpdoUrD1,
			Reach = cimAUmJpaYx659jjDS1O.xVEJpFvXKJV,
			Tip = cimAUmJpaYx659jjDS1O.Tip,
			SlopePercent = Math.Tan(cimAUmJpaYx659jjDS1O.A) * 100.0,
			RootDepth = cimAUmJpaYx659jjDS1O.vNoJtVXdBTW,
			TipDepth = cimAUmJpaYx659jjDS1O.OXUJtn02uwg,
			PurlinDepth = cimAUmJpaYx659jjDS1O.TdEJppTEnoO.DepthStart,
			PurlinWidth = Math.Max(30.0, cimAUmJpaYx659jjDS1O.TdEJppTEnoO.TopFlangeWidthStart),
			E1 = ((sys.EdgeStartMm <= 0.5) ? cimAUmJpaYx659jjDS1O.t40JtsLkDoY : sys.EdgeStartMm),
			E2 = sys.EdgeEndMm,
			StationNames = cimAUmJpaYx659jjDS1O.JbmJpAajJWo.Select((WallFaceStation s) => s.Name).ToList(),
			BayCount = cimAUmJpaYx659jjDS1O.JbmJpAajJWo.Count - 1,
			WallGirtZ = cimAUmJpaYx659jjDS1O.VPFJtHwpe6L,
			Warning = ((cimAUmJpaYx659jjDS1O.Warn.Count <= 0) ? string.Empty : ("⚠ " + string.Join(" · ", cimAUmJpaYx659jjDS1O.Warn.Distinct())))
		};
		foreach (HtRowOverride rowOverride in sys.RowOverrides)
		{
			leanToPreviewData.OverriddenRows.Add(rowOverride.Index);
		}
		if (!cimAUmJpaYx659jjDS1O.r2dJpkp6kjo)
		{
			leanToPreviewData.EdgeBeam = sys.CanopyEdgeBeam;
			leanToPreviewData.EdgeDepth = cimAUmJpaYx659jjDS1O.TdEJppTEnoO.DepthStart;
			leanToPreviewData.EdgeWidth = Math.Max(30.0, cimAUmJpaYx659jjDS1O.TdEJppTEnoO.TopFlangeWidthStart);
			if (sys.CanopyTieRod)
			{
				leanToPreviewData.TieFromZ = cimAUmJpaYx659jjDS1O.gZYJpYKlaRM + Math.Max(300.0, sys.CanopyTieHeightMm);
				leanToPreviewData.TieToH = Math.Max(0.0, cimAUmJpaYx659jjDS1O.Tip - 150.0);
				leanToPreviewData.TieToZ = cimAUmJpaYx659jjDS1O.enqJpK0Obw6(leanToPreviewData.TieToH);
			}
		}
		else
		{
			leanToPreviewData.ColumnH = cimAUmJpaYx659jjDS1O.fH6JptCkm5f;
			leanToPreviewData.ColumnDepth = cimAUmJpaYx659jjDS1O.ItCJpzHF6yY;
			leanToPreviewData.ColumnTopZ = cimAUmJpaYx659jjDS1O.enqJpK0Obw6(cimAUmJpaYx659jjDS1O.fH6JptCkm5f) - cimAUmJpaYx659jjDS1O.pieJpo12YZG(cimAUmJpaYx659jjDS1O.fH6JptCkm5f) / Math.Cos(cimAUmJpaYx659jjDS1O.A);
		}
		foreach (double row in cimAUmJpaYx659jjDS1O.Rows)
		{
			leanToPreviewData.RowS.Add(row);
			leanToPreviewData.RowH.Add(cimAUmJpaYx659jjDS1O.csIJpEJxSnZ(row));
			leanToPreviewData.RowZ.Add(cimAUmJpaYx659jjDS1O.brMJp48Xsu0(row));
		}
		return leanToPreviewData;
	}

	private static void VatM0Danwm7(HtSteelModel htSteelModel_0)
	{
		List<string> list = (from p in htSteelModel_0.Parts
			where p.Id.IndexOf("LEANTO:", StringComparison.Ordinal) >= 0 && !p.SourceId.StartsWith("SYS:ROOF:", StringComparison.Ordinal)
			select p.Id).ToList();
		if (list.Count == 0)
		{
			return;
		}
		HashSet<string> tbBJtx8EfZm = new HashSet<string>(list, StringComparer.Ordinal);
		foreach (HtConnectionComponent item in htSteelModel_0.Components.Where((HtConnectionComponent c) => tbBJtx8EfZm.Contains(c.PrimaryPartId) || tbBJtx8EfZm.Contains(c.SecondaryPartId)).ToList())
		{
			SteelModelConnectionGenerator.BDUMQ3vEMBd(htSteelModel_0, item);
		}
		PartEditOperations.Delete(htSteelModel_0, list);
		foreach (string item2 in list)
		{
			if (!htSteelModel_0.DetachedPartIds.Contains(item2))
			{
				htSteelModel_0.DetachedPartIds.Add(item2);
			}
		}
	}

	private static HtPoint3 il3M0bmmX3M(HtPoint3 htPoint3_0, V3 v3_0, double double_0)
	{
		return new HtPoint3(htPoint3_0.X + v3_0.X * double_0, htPoint3_0.Y + v3_0.Y * double_0, htPoint3_0.Z + v3_0.Z * double_0);
	}

	public static int qSkM0v3GvM4(HtSteelModel htSteelModel_0, HtRoofSystem htRoofSystem_0, bool bool_0)
	{
		bool flag;
		if (!(flag = htRoofSystem_0.Kind == "LeanTo"))
		{
			htRoofSystem_0.Kind = "Canopy";
		}
		if (string.IsNullOrEmpty(htRoofSystem_0.Wall))
		{
			htRoofSystem_0.Wall = "A";
		}
		if (!htSteelModel_0.RoofSystems.Contains(htRoofSystem_0))
		{
			htSteelModel_0.RoofSystems.Add(htRoofSystem_0);
		}
		if (string.IsNullOrEmpty(htRoofSystem_0.Id))
		{
			htRoofSystem_0.Id = ((!flag) ? "CANOPY-" : "LEAN-") + htRoofSystem_0.Wall + "-" + Guid.NewGuid().ToString("N").Substring(0, 6);
		}
		RoofPurlinGenerator.PTsMrPdXArE(htSteelModel_0, htRoofSystem_0);
		CimAUmJpaYx659jjDS1O cimAUmJpaYx659jjDS1O = OiLM0JJ9vVj(htSteelModel_0, htRoofSystem_0, out var string_);
		if (cimAUmJpaYx659jjDS1O != null)
		{
			if (flag & bool_0)
			{
				VatM0Danwm7(htSteelModel_0);
			}
			V3 n = cimAUmJpaYx659jjDS1O.Plane.N;
			V3 u = cimAUmJpaYx659jjDS1O.Plane.U;
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			int num6 = 0;
			int num7 = 0;
			int num8 = 0;
			List<HtPart> list = new List<HtPart>();
			HtISection htISection_ = PartEditOperations.BroMh78v835("TG-D" + Math.Max(10.0, htRoofSystem_0.CanopyTieDiameterMm).ToString("0", CultureInfo.InvariantCulture), "Q355", Math.Max(10.0, htRoofSystem_0.CanopyTieDiameterMm), Math.Max(10.0, htRoofSystem_0.CanopyTieDiameterMm), Math.Max(10.0, htRoofSystem_0.CanopyTieDiameterMm), Math.Max(10.0, htRoofSystem_0.CanopyTieDiameterMm), Math.Max(10.0, htRoofSystem_0.CanopyTieDiameterMm) * 0.5);
			foreach (WallFaceStation item in cimAUmJpaYx659jjDS1O.JbmJpAajJWo)
			{
				string text = "F" + Math.Round(item.U).ToString(CultureInfo.InvariantCulture);
				if (!flag)
				{
					HtPoint3 htPoint3_ = cimAUmJpaYx659jjDS1O.Pt(item.U, 0.0, cimAUmJpaYx659jjDS1O.gZYJpYKlaRM);
					HtPoint3 htPoint3_2 = cimAUmJpaYx659jjDS1O.Pt(item.U, cimAUmJpaYx659jjDS1O.Tip, cimAUmJpaYx659jjDS1O.WXrJpdoUrD1);
					list.Add(RoofPurlinGenerator.XPPMrBOfYYy(htSteelModel_0, htRoofSystem_0, text + ":CS", HtPartKind.Beam, "CanopyBeam", "CS", htPoint3_, htPoint3_2, cimAUmJpaYx659jjDS1O.Member, HtSectionAnchor.TopCenter, 0.0, bool_0: false));
					num++;
					if (htRoofSystem_0.CanopyTieRod)
					{
						double num9 = Math.Max(0.0, cimAUmJpaYx659jjDS1O.Tip - 150.0);
						RoofPurlinGenerator.XPPMrBOfYYy(htSteelModel_0, htRoofSystem_0, text + ":TT", HtPartKind.Beam, "TieRod", "TT", cimAUmJpaYx659jjDS1O.Pt(item.U, 0.0, cimAUmJpaYx659jjDS1O.gZYJpYKlaRM + Math.Max(300.0, htRoofSystem_0.CanopyTieHeightMm)), cimAUmJpaYx659jjDS1O.Pt(item.U, num9, cimAUmJpaYx659jjDS1O.enqJpK0Obw6(num9)), htISection_, HtSectionAnchor.Center, 0.0, bool_0: false);
						num7++;
					}
					continue;
				}
				HtPoint3 htPoint3_3 = cimAUmJpaYx659jjDS1O.Pt(item.U, cimAUmJpaYx659jjDS1O.Tip, cimAUmJpaYx659jjDS1O.enqJpK0Obw6(cimAUmJpaYx659jjDS1O.Tip));
				HtPoint3 htPoint3_4 = cimAUmJpaYx659jjDS1O.Pt(item.U, 0.0, cimAUmJpaYx659jjDS1O.gZYJpYKlaRM);
				HtPart htPart = RoofPurlinGenerator.XPPMrBOfYYy(htSteelModel_0, htRoofSystem_0, text + ":K", HtPartKind.Beam, "LeanToRafter", "KMP", htPoint3_3, htPoint3_4, cimAUmJpaYx659jjDS1O.Member, HtSectionAnchor.TopCenter, 0.0, bool_0: false);
				list.Add(htPart);
				num++;
				double z = cimAUmJpaYx659jjDS1O.enqJpK0Obw6(cimAUmJpaYx659jjDS1O.fH6JptCkm5f) - cimAUmJpaYx659jjDS1O.pieJpo12YZG(cimAUmJpaYx659jjDS1O.fH6JptCkm5f) / Math.Cos(cimAUmJpaYx659jjDS1O.A);
				HtPoint3 htPoint3_5 = cimAUmJpaYx659jjDS1O.Pt(item.U, cimAUmJpaYx659jjDS1O.fH6JptCkm5f, cimAUmJpaYx659jjDS1O.Plane.R3hMrWwPfMk);
				HtPoint3 htPoint3_6 = cimAUmJpaYx659jjDS1O.Pt(item.U, cimAUmJpaYx659jjDS1O.fH6JptCkm5f, z);
				HtPart htPart2 = RoofPurlinGenerator.XPPMrBOfYYy(htSteelModel_0, htRoofSystem_0, text + ":C", HtPartKind.Column, "LeanToColumn", "CMP", htPoint3_5, htPoint3_6, cimAUmJpaYx659jjDS1O.Column, HtSectionAnchor.Center, RoofPurlinGenerator.UBfMrvK8Rob(htPoint3_5, htPoint3_6, n), bool_0: false);
				num2++;
				if (!htRoofSystem_0.LeanConnections)
				{
					continue;
				}
				try
				{
					if (SteelModelConnectionGenerator.DycM6CWynwX(htSteelModel_0, "PEB_GABLE_PIN", htPart2.Id, htPart.Id, null, null) > 0)
					{
						htRoofSystem_0.ComponentIds.Add("COMP:PEB:GABLE:" + htPart2.Id);
						num6++;
					}
				}
				catch
				{
				}
			}
			HashSet<string> hashSet_ = new HashSet<string>(StringComparer.Ordinal);
			double num10 = Math.Max(50.0, cimAUmJpaYx659jjDS1O.TdEJppTEnoO.DepthStart);
			for (int i = 0; i + 1 < cimAUmJpaYx659jjDS1O.JbmJpAajJWo.Count; i++)
			{
				double u2 = cimAUmJpaYx659jjDS1O.JbmJpAajJWo[i].U;
				double u3 = cimAUmJpaYx659jjDS1O.JbmJpAajJWo[i + 1].U;
				double num11 = u3 - u2;
				double num12;
				if (i != 0)
				{
					num12 = ((!htRoofSystem_0.Lapped) ? 0.0 : (num11 * htRoofSystem_0.LapPercent / 100.0));
				}
				else
				{
					num12 = Math.Max(0.0, htRoofSystem_0.OverhangStartMm);
				}
				double double_;
				if (i + 2 == cimAUmJpaYx659jjDS1O.JbmJpAajJWo.Count)
				{
					double_ = Math.Max(0.0, htRoofSystem_0.OverhangEndMm);
				}
				else
				{
					double_ = (htRoofSystem_0.Lapped ? (num11 * htRoofSystem_0.LapPercent / 100.0) : 0.0);
				}
				for (int j = 0; j < cimAUmJpaYx659jjDS1O.Rows.Count; j++)
				{
					double h = cimAUmJpaYx659jjDS1O.csIJpEJxSnZ(cimAUmJpaYx659jjDS1O.Rows[j]);
					double z2 = cimAUmJpaYx659jjDS1O.brMJp48Xsu0(cimAUmJpaYx659jjDS1O.Rows[j]);
					HtPoint3 htPoint = cimAUmJpaYx659jjDS1O.Pt(u2, h, z2);
					HtPoint3 htPoint2 = cimAUmJpaYx659jjDS1O.Pt(u3, h, z2);
					HtPoint3 htPoint3_7 = il3M0bmmX3M(htPoint, u, 0.0 - num12);
					HtPoint3 htPoint3_8 = il3M0bmmX3M(htPoint2, u, double_);
					double double_2 = WallGirtGenerator.gDKMX0y6o42(htPoint3_7, htPoint3_8, cimAUmJpaYx659jjDS1O.Normal, n, out var bool_1);
					HtPart htPart_ = RoofPurlinGenerator.XPPMrBOfYYy(htSteelModel_0, htRoofSystem_0, string.Format(CultureInfo.InvariantCulture, "P{0:00}:R{1:00}", i + 1, j + 1), HtPartKind.Beam, "Purlin", ((!flag) ? "XG-CS" : "XG-MP") + (j + 1).ToString(CultureInfo.InvariantCulture), htPoint3_7, htPoint3_8, cimAUmJpaYx659jjDS1O.TdEJppTEnoO, HtSectionAnchor.BottomCenter, double_2, bool_1 ^ htRoofSystem_0.FlipLip);
					num3++;
					if (htRoofSystem_0.Cleats && !cimAUmJpaYx659jjDS1O.Plane.v1FMrIaymyh)
					{
						List<string> list2 = SteelModelConnectionGenerator.tHcM6sE15ZD(htSteelModel_0, htPart_, new HtPoint3[2] { htPoint, htPoint2 }, list, htRoofSystem_0.Id, hashSet_);
						htRoofSystem_0.ComponentIds.AddRange(list2);
						num5 += list2.Count;
					}
				}
				int num13 = ((htRoofSystem_0.SagRodLines >= 0) ? Math.Min(4, htRoofSystem_0.SagRodLines) : (flag ? ((!(num11 > 6000.0)) ? 1 : 2) : 0));
				if (num13 > 0 && cimAUmJpaYx659jjDS1O.Rows.Count >= 2)
				{
					double num14 = Math.Max(8.0, htRoofSystem_0.SagRodDiameterMm);
					HtISection htISection_2 = PartEditOperations.BroMh78v835("TG-D" + num14.ToString("0", CultureInfo.InvariantCulture), cimAUmJpaYx659jjDS1O.TdEJppTEnoO.Material ?? "Q355", num14, num14, num14, num14, num14 * 0.5);
					for (int k = 1; k <= num13; k++)
					{
						double u4 = u2 + num11 * (double)k / (double)(num13 + 1);
						for (int l = 0; l + 1 < cimAUmJpaYx659jjDS1O.Rows.Count; l++)
						{
							HtPoint3 htPoint3 = il3M0bmmX3M(cimAUmJpaYx659jjDS1O.Pt(u4, cimAUmJpaYx659jjDS1O.csIJpEJxSnZ(cimAUmJpaYx659jjDS1O.Rows[l]), cimAUmJpaYx659jjDS1O.brMJp48Xsu0(cimAUmJpaYx659jjDS1O.Rows[l])), cimAUmJpaYx659jjDS1O.Normal, num10 * 0.5);
							HtPoint3 htPoint4 = il3M0bmmX3M(cimAUmJpaYx659jjDS1O.Pt(u4, cimAUmJpaYx659jjDS1O.csIJpEJxSnZ(cimAUmJpaYx659jjDS1O.Rows[l + 1]), cimAUmJpaYx659jjDS1O.brMJp48Xsu0(cimAUmJpaYx659jjDS1O.Rows[l + 1])), cimAUmJpaYx659jjDS1O.Normal, num10 * 0.5);
							if (htPoint3.DistanceTo(htPoint4) >= 120.0)
							{
								RoofPurlinGenerator.XPPMrBOfYYy(htSteelModel_0, htRoofSystem_0, string.Format(CultureInfo.InvariantCulture, "S{0:00}:{1}:R{2:00}", i + 1, k, l + 1), HtPartKind.Beam, "SagRod", "TG1", htPoint3, htPoint4, htISection_2, HtSectionAnchor.Center, 0.0, bool_0: false);
								num4++;
							}
						}
					}
				}
				if (!flag && htRoofSystem_0.CanopyEdgeBeam)
				{
					double depthStart = cimAUmJpaYx659jjDS1O.TdEJppTEnoO.DepthStart;
					double num15 = Math.Max(30.0, cimAUmJpaYx659jjDS1O.TdEJppTEnoO.TopFlangeWidthStart);
					double z3 = cimAUmJpaYx659jjDS1O.WXrJpdoUrD1 + num10 - depthStart * 0.5;
					HtPoint3 htPoint3_9 = il3M0bmmX3M(cimAUmJpaYx659jjDS1O.Pt(u2, cimAUmJpaYx659jjDS1O.Tip + num15 * 0.5, z3), u, 0.0 - num12);
					HtPoint3 htPoint3_10 = il3M0bmmX3M(cimAUmJpaYx659jjDS1O.Pt(u3, cimAUmJpaYx659jjDS1O.Tip + num15 * 0.5, z3), u, double_);
					double double_3 = WallGirtGenerator.gDKMX0y6o42(htPoint3_9, htPoint3_10, V3.UnitZ, n, out var bool_2);
					RoofPurlinGenerator.XPPMrBOfYYy(htSteelModel_0, htRoofSystem_0, string.Format(CultureInfo.InvariantCulture, "DB{0:00}", i + 1), HtPartKind.Beam, "Purlin", "DB", htPoint3_9, htPoint3_10, cimAUmJpaYx659jjDS1O.TdEJppTEnoO, HtSectionAnchor.Center, double_3, bool_2);
					num8++;
				}
			}
			htSteelModel_0.ModifiedUtc = DateTime.UtcNow;
			string text2 = ((cimAUmJpaYx659jjDS1O.Warn.Count <= 0) ? string.Empty : (" · ⚠ " + string.Join("; ", cimAUmJpaYx659jjDS1O.Warn.Distinct())));
			if (flag)
			{
				LastReport = string.Format(CultureInfo.InvariantCulture, "{0}: {1} khung (cột + kèo), rộng {2:0}, diềm {3:0}, dốc {4:0.#}% · {5} xà gồ, {6} ty giằng, {7} con bọ, {8} liên kết chân/đầu cột{9}.", Title(htRoofSystem_0), num, cimAUmJpaYx659jjDS1O.xVEJpFvXKJV, cimAUmJpaYx659jjDS1O.WXrJpdoUrD1, Math.Tan(cimAUmJpaYx659jjDS1O.A) * 100.0, num3, num4, num5, num6, text2);
			}
			else
			{
				LastReport = string.Format(CultureInfo.InvariantCulture, "{0}: {1} console vươn {2:0} tại cao độ {3:0}, dốc {4:0.#}% · {5} xà gồ, {6} dầm biên, {7} ty treo, {8} con bọ{9}.", Title(htRoofSystem_0), num, cimAUmJpaYx659jjDS1O.xVEJpFvXKJV, cimAUmJpaYx659jjDS1O.gZYJpYKlaRM, Math.Tan(cimAUmJpaYx659jjDS1O.A) * 100.0, num3, num8, num7, num5, text2);
			}
			return num + num2 + num3 + num4 + num8 + num7;
		}
		LastReport = string_;
		return 0;
	}

	static LeanToCanopyGenerator()
	{
		inuM0B33yVv = string.Empty;
	}

	internal static bool mCnv6sQuIqYgfO3LDfRD()
	{
		return vqxsa6Quf51Cff7HCZvO == null;
	}
}
