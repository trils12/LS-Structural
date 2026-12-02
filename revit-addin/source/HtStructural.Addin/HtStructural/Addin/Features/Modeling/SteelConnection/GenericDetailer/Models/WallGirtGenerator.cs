using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.HtSteel.Core;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

internal static class WallGirtGenerator
{
	private sealed class PsIkd4JdArL0XUG8B3D9
	{
		public HtWallOpening CpnJdFX1vCG;

		public int Index;

		public double BPnJdYGs1Lx;

		public double BxPJddcU3ZK;

		public double NFGJdpMtFdm;

		public double Z1;

		public double GOHJdtKWuvM;

		public double xTXJdzq2ZdN;

		public double tDkJpVOPBI7;

		public double Ur0JpnQlQLy;

		public double pLJJpsckgrU;

		public double koxJpHycn7C;

		public double nByJpUrs3lQ;

		public HtISection RFwJpLcP3ex;

		public HtISection Header;

		internal static object GfRx9wfhCKZ4OIvwLlBN;

		internal static bool Yx2uBffhieIaoHIDH0Av()
		{
			return GfRx9wfhCKZ4OIvwLlBN == null;
		}
	}

	private sealed class Layout
	{
		public WallFace Plane;

		public List<double> Rows = new List<double>();

		public List<(double, double, double, int, HtPart?, PsIkd4JdArL0XUG8B3D9?, HtPart?, PsIkd4JdArL0XUG8B3D9?)> FLtJpCx84ke = new List<(double, double, double, int, HtPart, PsIkd4JdArL0XUG8B3D9, HtPart, PsIkd4JdArL0XUG8B3D9)>();

		public List<PsIkd4JdArL0XUG8B3D9> Openings = new List<PsIkd4JdArL0XUG8B3D9>();

		public List<(double, double, double)> Y8pJpi0L9Y4 = new List<(double, double, double)>();

		public List<string> Warnings = new List<string>();

		public HtISection ts2Jpen8v41;

		internal static object Wyr9Ucfhl0JEn1k1N7hT;

		internal static bool Y11FnbfhMD3tLmQ2g7pd()
		{
			return Wyr9Ucfhl0JEn1k1N7hT == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass12_0
	{
		public RoofFrameSlope s7RJp3tfxF2;

		public double cpoJpZUjYKa;

		public double xR;

		public RoofFrameSlope eDqJpPcfMHL;

		internal static _003C_003Ec__DisplayClass12_0 IlO9OefhRBYL3hcfZiaI;

		internal bool I4pJpmg7LUB(RoofFrameSlope f)
		{
			return Math.Abs(f.Y - s7RJp3tfxF2.Y) < 50.0;
		}

		internal bool e1LJpjrwyxl(HtPart p)
		{
			if (p.Kind != HtPartKind.Column || !string.Equals(p.Role, "GableColumn", StringComparison.OrdinalIgnoreCase))
			{
				return false;
			}
			return Math.Abs(p.Start.Y - cpoJpZUjYKa) < 400.0;
		}

		internal bool i7hJpN477lf(HtPart c)
		{
			return Math.Abs(c.Start.Y - cpoJpZUjYKa) < 300.0;
		}

		internal bool qEUJpcGhaGS(HtPart c)
		{
			return Math.Abs(c.Start.Y - cpoJpZUjYKa) < 300.0;
		}

		internal double WFIJpTACLBb(double u)
		{
			RoofFrameSlope roofFrameSlope = ((u > xR) ? eDqJpPcfMHL : s7RJp3tfxF2);
			return roofFrameSlope.jn4M60wkK9N(u) - tn6MXQ9WE8H((List<HtPart>)(object)roofFrameSlope, u);
		}

		internal static bool DDGWdBfhJTYF6cQWp0Kf()
		{
			return IlO9OefhRBYL3hcfZiaI == null;
		}
	}

	[CompilerGenerated]
	private static string W6KMXIt8iTL;

	public static readonly string[] i61MXyQKrKa;

	internal static object qNmX2tQuQ9HgsiRDrDvW;

	public static string LastReport
	{
		[CompilerGenerated]
		get
		{
			return W6KMXIt8iTL;
		}
		[CompilerGenerated]
		private set
		{
			W6KMXIt8iTL = value;
		}
	}

	private static V3 V(HtPoint3 p)
	{
		return new V3(p.X, p.Y, p.Z);
	}

	public static string BDqMXvX3X0L(string string_2)
	{
		return string_2 switch
		{
			"G1" => "Đầu hồi đầu", 
			"A" => "Tường dọc trái (trục A)", 
			"B" => "Tường dọc phải", 
			_ => "Đầu hồi cuối", 
		};
	}

	private static (double, double, double, double) amrMXBjSsqS(HtPart htPart_0)
	{
		IEnumerable<V3> source = HtPartSolidBuilder.RUOMwCVryiR(htPart_0, bool_0: false).Faces.SelectMany((SolidFace f) => f.Vertices);
		return (0.0, 0.0, source.Max((V3 v) => v.Z), source.Min((V3 v) => v.Z));
	}

	private static string hb0MXGvDhrl(HtSteelModel htSteelModel_0, double double_0)
	{
		HtGridLine htGridLine = (from gl in htSteelModel_0.Grids
			where !(Math.Abs(gl.End.X - gl.Start.X) >= 10.0) && Math.Abs(gl.End.Y - gl.Start.Y) > 100.0
			orderby Math.Abs(gl.Start.X - double_0)
			select gl).FirstOrDefault();
		if (htGridLine != null && !(Math.Abs(htGridLine.Start.X - double_0) >= 500.0))
		{
			return htGridLine.Name;
		}
		return string.Empty;
	}

	internal static bool xCdMXhemnYN(HtSteelModel htSteelModel_0, object object_1, string? name, out double double_0)
	{
		double_0 = 0.0;
		if (string.IsNullOrWhiteSpace(name))
		{
			return false;
		}
		string n = name.Trim();
		if (((WallFace)object_1).v1FMrIaymyh)
		{
			HtGridLine htGridLine = htSteelModel_0.Grids.FirstOrDefault((HtGridLine gl) => !(Math.Abs(gl.End.X - gl.Start.X) >= 10.0) && Math.Abs(gl.End.Y - gl.Start.Y) > 100.0 && string.Equals(gl.Name?.Trim(), n, StringComparison.Ordinal));
			if (htGridLine != null)
			{
				double_0 = htGridLine.Start.X;
				return true;
			}
			return false;
		}
		return RoofPurlinGenerator.CiOMrjDn0Q2(htSteelModel_0, n, out double_0);
	}

	internal static List<string> HdiMXwisrbf(HtSteelModel htSteelModel_0, string string_2)
	{
		bool IRRJp9C5Vbb = string_2 == "G1" || string_2 == "G2";
		return (from gl in htSteelModel_0.Grids.Where((HtGridLine gl) =>
			{
				if (IRRJp9C5Vbb)
				{
					if (Math.Abs(gl.End.X - gl.Start.X) >= 10.0)
					{
						return false;
					}
					return Math.Abs(gl.End.Y - gl.Start.Y) > 100.0;
				}
				return !(Math.Abs(gl.End.Y - gl.Start.Y) >= 10.0) && Math.Abs(gl.End.X - gl.Start.X) > 100.0;
			})
			orderby IRRJp9C5Vbb ? gl.Start.X : gl.Start.Y
			select gl.Name).Distinct().ToList();
	}

	private static double tn6MXQ9WE8H(List<HtPart> list_0, double double_0)
	{
		foreach (HtPart wLmM6u8wfy in ((RoofFrameSlope)(object)list_0).WLmM6u8wfyS)
		{
			double num = Math.Min(wLmM6u8wfy.Start.X, wLmM6u8wfy.End.X);
			double num2 = Math.Max(wLmM6u8wfy.Start.X, wLmM6u8wfy.End.X);
			if (!(double_0 < num - 1.0) && double_0 <= num2 + 1.0 && wLmM6u8wfy.Section != null)
			{
				double val = ((Math.Abs(wLmM6u8wfy.End.X - wLmM6u8wfy.Start.X) >= 1.0) ? ((double_0 - wLmM6u8wfy.Start.X) / (wLmM6u8wfy.End.X - wLmM6u8wfy.Start.X)) : 0.0);
				return wLmM6u8wfy.Section.DepthStart + (wLmM6u8wfy.Section.DepthEnd - wLmM6u8wfy.Section.DepthStart) * Math.Max(0.0, Math.Min(1.0, val));
			}
		}
		HtPart htPart = ((RoofFrameSlope)(object)list_0).WLmM6u8wfyS.OrderBy((HtPart r) => Math.Min(Math.Abs(r.Start.X - double_0), Math.Abs(r.End.X - double_0))).FirstOrDefault();
		if (htPart?.Section == null)
		{
			return 600.0;
		}
		return Math.Max(htPart.Section.DepthStart, htPart.Section.DepthEnd);
	}

	internal static WallFace? NIsMX62HBvS(HtSteelModel htSteelModel_0, string string_2)
	{
		_003C_003Ec__DisplayClass12_0 CS_0024_003C_003E8__locals25 = new _003C_003Ec__DisplayClass12_0();
		List<RoofFrameSlope> list = RoofPurlinGenerator.ai5MrxqZAUY(htSteelModel_0, "L");
		List<RoofFrameSlope> list2 = RoofPurlinGenerator.ai5MrxqZAUY(htSteelModel_0, "R");
		List<HtPart> source = htSteelModel_0.Parts.Where((HtPart p) => p.Kind == HtPartKind.Column && string.Equals(p.Role, "Column", StringComparison.OrdinalIgnoreCase)).ToList();
		WallFace wallFace = new WallFace
		{
			Code = string_2,
			Title = BDqMXvX3X0L(string_2)
		};
		if (!(string_2 == "A") && !(string_2 == "B"))
		{
			if (list.Count != 0 && list2.Count != 0)
			{
				bool flag = string_2 == "G1";
				CS_0024_003C_003E8__locals25.s7RJp3tfxF2 = ((!flag) ? list.Last() : list.First());
				CS_0024_003C_003E8__locals25.eDqJpPcfMHL = list2.FirstOrDefault((RoofFrameSlope f) => Math.Abs(f.Y - CS_0024_003C_003E8__locals25.s7RJp3tfxF2.Y) < 50.0);
				if (CS_0024_003C_003E8__locals25.eDqJpPcfMHL != null)
				{
					wallFace.v1FMrIaymyh = true;
					wallFace.KUbMryfLZB0 = ((!flag) ? 1 : (-1));
					CS_0024_003C_003E8__locals25.cpoJpZUjYKa = CS_0024_003C_003E8__locals25.s7RJp3tfxF2.Y;
					List<HtPart> list3 = htSteelModel_0.Parts.Where((HtPart p) => p.Kind == HtPartKind.Column && string.Equals(p.Role, "GableColumn", StringComparison.OrdinalIgnoreCase) && Math.Abs(p.Start.Y - CS_0024_003C_003E8__locals25.cpoJpZUjYKa) < 400.0).ToList();
					HtPart htPart = (from c in source
						where Math.Abs(c.Start.Y - CS_0024_003C_003E8__locals25.cpoJpZUjYKa) < 300.0
						orderby c.Start.X
						select c).FirstOrDefault();
					HtPart htPart2 = (from c in source
						where Math.Abs(c.Start.Y - CS_0024_003C_003E8__locals25.cpoJpZUjYKa) < 300.0
						orderby c.Start.X descending
						select c).FirstOrDefault();
					List<HtPart> source2 = ((list3.Count <= 0) ? new List<HtPart> { htPart, htPart2 }.Where((HtPart p) => p != null).Cast<HtPart>().ToList() : list3);
					double hU2MrSZCr = CS_0024_003C_003E8__locals25.cpoJpZUjYKa;
					try
					{
						IEnumerable<double> source3 = from v in source2.SelectMany((HtPart p) => HtPartSolidBuilder.RUOMwCVryiR(p, bool_0: false).Faces.SelectMany((SolidFace f) => f.Vertices))
							select v.Y;
						hU2MrSZCr = (flag ? source3.Min() : source3.Max());
					}
					catch
					{
					}
					wallFace.hU2MrSZCr64 = hU2MrSZCr;
					double r3hMrWwPfMk = 0.0;
					try
					{
						if (htPart != null)
						{
							r3hMrWwPfMk = Math.Max(0.0, amrMXBjSsqS(htPart).Item4);
						}
					}
					catch
					{
					}
					wallFace.R3hMrWwPfMk = r3hMrWwPfMk;
					CS_0024_003C_003E8__locals25.xR = CS_0024_003C_003E8__locals25.s7RJp3tfxF2.xSfM6S0F7B1;
					wallFace.TopZ = (double u) =>
					{
						RoofFrameSlope roofFrameSlope = ((u > CS_0024_003C_003E8__locals25.xR) ? CS_0024_003C_003E8__locals25.eDqJpPcfMHL : CS_0024_003C_003E8__locals25.s7RJp3tfxF2);
						return roofFrameSlope.jn4M60wkK9N(u) - tn6MXQ9WE8H((List<HtPart>)(object)roofFrameSlope, u);
					};
					wallFace.kYsMr8OSCcG.Add(new WallFaceStation
					{
						U = CS_0024_003C_003E8__locals25.s7RJp3tfxF2.xBxM68V4NZP,
						Name = hb0MXGvDhrl(htSteelModel_0, CS_0024_003C_003E8__locals25.s7RJp3tfxF2.xBxM68V4NZP),
						Host = htPart,
						TopZ = CS_0024_003C_003E8__locals25.WFIJpTACLBb(CS_0024_003C_003E8__locals25.s7RJp3tfxF2.xBxM68V4NZP)
					});
					foreach (HtPart item in list3.OrderBy((HtPart c) => c.Start.X))
					{
						double topZ = CS_0024_003C_003E8__locals25.WFIJpTACLBb(item.Start.X);
						try
						{
							topZ = amrMXBjSsqS(item).Item3;
						}
						catch
						{
						}
						wallFace.kYsMr8OSCcG.Add(new WallFaceStation
						{
							U = item.Start.X,
							Name = hb0MXGvDhrl(htSteelModel_0, item.Start.X),
							Host = item,
							TopZ = topZ
						});
					}
					wallFace.kYsMr8OSCcG.Add(new WallFaceStation
					{
						U = CS_0024_003C_003E8__locals25.eDqJpPcfMHL.xBxM68V4NZP,
						Name = hb0MXGvDhrl(htSteelModel_0, CS_0024_003C_003E8__locals25.eDqJpPcfMHL.xBxM68V4NZP),
						Host = htPart2,
						TopZ = CS_0024_003C_003E8__locals25.WFIJpTACLBb(CS_0024_003C_003E8__locals25.eDqJpPcfMHL.xBxM68V4NZP)
					});
					wallFace.kYsMr8OSCcG = wallFace.kYsMr8OSCcG.OrderBy((WallFaceStation s) => s.U).ToList();
					wallFace.Title = (flag ? "Đầu hồi đầu" : "Đầu hồi cuối") + " (trục " + CS_0024_003C_003E8__locals25.s7RJp3tfxF2.Name + ")";
					return wallFace;
				}
				return null;
			}
			return null;
		}
		List<RoofFrameSlope> list4 = ((!(string_2 == "A")) ? list2 : list);
		if (list4.Count >= 2)
		{
			wallFace.hU2MrSZCr64 = (((wallFace.KUbMryfLZB0 = ((!(string_2 == "A")) ? 1 : (-1))) >= 0) ? list4.Max((RoofFrameSlope f) => f.xBxM68V4NZP) : list4.Min((RoofFrameSlope f) => f.xBxM68V4NZP));
			double num = double.MaxValue;
			foreach (RoofFrameSlope pOkJpvPwfR2 in list4)
			{
				HtPart htPart3 = (from c in source
					where Math.Abs(c.Start.Y - pOkJpvPwfR2.Y) < 300.0
					orderby Math.Abs(c.Start.X - pOkJpvPwfR2.xBxM68V4NZP)
					select c).FirstOrDefault();
				double topZ2 = pOkJpvPwfR2.jn4M60wkK9N(pOkJpvPwfR2.xBxM68V4NZP) - 300.0;
				if (htPart3 != null)
				{
					try
					{
						(double, double, double, double) tuple = amrMXBjSsqS(htPart3);
						topZ2 = tuple.Item3;
						num = Math.Min(num, tuple.Item4);
					}
					catch
					{
					}
				}
				wallFace.kYsMr8OSCcG.Add(new WallFaceStation
				{
					U = pOkJpvPwfR2.Y,
					Name = pOkJpvPwfR2.Name,
					Host = htPart3,
					TopZ = topZ2
				});
			}
			wallFace.R3hMrWwPfMk = ((num != double.MaxValue) ? Math.Max(0.0, num) : 0.0);
			wallFace.Title = ((!(string_2 == "A")) ? ("Tường dọc phải (X = " + wallFace.hU2MrSZCr64.ToString("0", CultureInfo.InvariantCulture) + ")") : ("Tường dọc trái (X = " + wallFace.hU2MrSZCr64.ToString("0", CultureInfo.InvariantCulture) + ")"));
			List<WallFaceStation> RZZJpJvkPBY = wallFace.kYsMr8OSCcG.OrderBy((WallFaceStation s) => s.U).ToList();
			wallFace.kYsMr8OSCcG = RZZJpJvkPBY;
			wallFace.TopZ = (double u) => RZZJpJvkPBY.OrderBy((WallFaceStation s) => Math.Abs(s.U - u)).First().TopZ;
			return wallFace;
		}
		return null;
	}

	private static HtISection PTPMXr9gRQ7()
	{
		return PartEditOperations.BroMh78v835("XG-C200x65x20x2.0", "Q355", 200.0, 200.0, 65.0, 2.0, 2.5);
	}

	private static Layout? nJ7MXXs9FPL(HtSteelModel htSteelModel_0, HtRoofSystem htRoofSystem_0)
	{
		WallFace H2mJpw6ZylP = NIsMX62HBvS(htSteelModel_0, htRoofSystem_0.Wall);
		if (H2mJpw6ZylP == null || H2mJpw6ZylP.kYsMr8OSCcG.Count < 2)
		{
			return null;
		}
		Layout layout = new Layout
		{
			Plane = H2mJpw6ZylP,
			ts2Jpen8v41 = (htRoofSystem_0.Section ?? PTPMXr9gRQ7())
		};
		double pw2JpQFEUO1 = Math.Max(30.0, layout.ts2Jpen8v41.TopFlangeWidthStart);
		double baseElevationMm = htRoofSystem_0.BaseElevationMm;
		double num = (H2mJpw6ZylP.v1FMrIaymyh ? (from i in Enumerable.Range(0, 101)
			select H2mJpw6ZylP.TopZ(H2mJpw6ZylP.UMin + (H2mJpw6ZylP.UMax - H2mJpw6ZylP.UMin) * (double)i / 100.0)).Max() : H2mJpw6ZylP.kYsMr8OSCcG.Min((WallFaceStation s) => s.TopZ));
		layout.Rows = RoofPurlinGenerator.cGGMrTFHTco(htRoofSystem_0, Math.Max(100.0, num - baseElevationMm), 1200.0, out var string_);
		for (int num2 = 0; num2 < layout.Rows.Count; num2++)
		{
			layout.Rows[num2] += baseElevationMm;
		}
		if (string_.Length > 0)
		{
			layout.Warnings.Add(string_);
		}
		for (int num3 = 0; num3 < htRoofSystem_0.Openings.Count; num3++)
		{
			HtWallOpening htWallOpening = htRoofSystem_0.Openings[num3];
			if (!xCdMXhemnYN(htSteelModel_0, H2mJpw6ZylP, htWallOpening.GridRef, out var double_))
			{
				double_ = H2mJpw6ZylP.UMin;
				if (!string.IsNullOrWhiteSpace(htWallOpening.GridRef))
				{
					layout.Warnings.Add("cửa " + (num3 + 1) + ": không thấy trục " + htWallOpening.GridRef);
				}
			}
			PsIkd4JdArL0XUG8B3D9 K4wJp0ian7X = new PsIkd4JdArL0XUG8B3D9
			{
				CpnJdFX1vCG = htWallOpening,
				Index = num3
			};
			K4wJp0ian7X.BPnJdYGs1Lx = double_ + htWallOpening.OffsetMm;
			K4wJp0ian7X.BxPJddcU3ZK = K4wJp0ian7X.BPnJdYGs1Lx + Math.Max(300.0, htWallOpening.WidthMm);
			K4wJp0ian7X.NFGJdpMtFdm = H2mJpw6ZylP.R3hMrWwPfMk + Math.Max(0.0, htWallOpening.SillMm);
			K4wJp0ian7X.Z1 = K4wJp0ian7X.NFGJdpMtFdm + Math.Max(300.0, htWallOpening.HeightMm);
			K4wJp0ian7X.RFwJpLcP3ex = htWallOpening.JambSection ?? layout.ts2Jpen8v41;
			K4wJp0ian7X.Header = htWallOpening.HeaderSection ?? layout.ts2Jpen8v41;
			K4wJp0ian7X.tDkJpVOPBI7 = Math.Max(30.0, K4wJp0ian7X.RFwJpLcP3ex.TopFlangeWidthStart);
			K4wJp0ian7X.Ur0JpnQlQLy = Math.Max(50.0, K4wJp0ian7X.RFwJpLcP3ex.DepthStart);
			K4wJp0ian7X.nByJpUrs3lQ = Math.Max(30.0, K4wJp0ian7X.Header.TopFlangeWidthStart);
			K4wJp0ian7X.GOHJdtKWuvM = K4wJp0ian7X.Z1 + Math.Max(0.0, htWallOpening.HoodMm) + K4wJp0ian7X.nByJpUrs3lQ * 0.5;
			K4wJp0ian7X.xTXJdzq2ZdN = ((htWallOpening.SillMm <= 1.0) ? double.NaN : (K4wJp0ian7X.NFGJdpMtFdm - K4wJp0ian7X.nByJpUrs3lQ * 0.5));
			double va1JpXijZuW = K4wJp0ian7X.GOHJdtKWuvM + K4wJp0ian7X.nByJpUrs3lQ * 0.5;
			double num4 = layout.Rows.Where((double z) => z - pw2JpQFEUO1 * 0.5 > va1JpXijZuW + 20.0).DefaultIfEmpty(double.NaN).Min();
			double num5 = Math.Min(H2mJpw6ZylP.TopZ(K4wJp0ian7X.BPnJdYGs1Lx - K4wJp0ian7X.tDkJpVOPBI7), H2mJpw6ZylP.TopZ(K4wJp0ian7X.BxPJddcU3ZK + K4wJp0ian7X.tDkJpVOPBI7));
			K4wJp0ian7X.koxJpHycn7C = ((double.IsNaN(num4) || num4 + pw2JpQFEUO1 * 0.5 >= num5) ? (num5 - 50.0) : (num4 - pw2JpQFEUO1 * 0.5));
			double num6 = ((htWallOpening.SillMm <= 1.0) ? double.NaN : layout.Rows.Where((double z) => z + pw2JpQFEUO1 * 0.5 < K4wJp0ian7X.xTXJdzq2ZdN - K4wJp0ian7X.nByJpUrs3lQ * 0.5 - 20.0).DefaultIfEmpty(double.NaN).Max());
			K4wJp0ian7X.pLJJpsckgrU = (double.IsNaN(num6) ? H2mJpw6ZylP.R3hMrWwPfMk : (num6 + pw2JpQFEUO1 * 0.5));
			if (!(va1JpXijZuW <= K4wJp0ian7X.koxJpHycn7C))
			{
				layout.Warnings.Add("cửa " + (num3 + 1) + ": dầm đầu cửa vượt đỉnh tường");
			}
			if (!(K4wJp0ian7X.BPnJdYGs1Lx - K4wJp0ian7X.tDkJpVOPBI7 >= H2mJpw6ZylP.UMin - 1.0) || K4wJp0ian7X.BxPJddcU3ZK + K4wJp0ian7X.tDkJpVOPBI7 > H2mJpw6ZylP.UMax + 1.0)
			{
				layout.Warnings.Add("cửa " + (num3 + 1) + ": nằm ngoài mặt tường");
			}
			foreach (WallFaceStation item3 in H2mJpw6ZylP.kYsMr8OSCcG)
			{
				if (item3.U > K4wJp0ian7X.BPnJdYGs1Lx - K4wJp0ian7X.tDkJpVOPBI7 - 100.0 && item3.U < K4wJp0ian7X.BxPJddcU3ZK + K4wJp0ian7X.tDkJpVOPBI7 + 100.0)
				{
					layout.Warnings.Add("cửa " + (num3 + 1) + " cắt qua cột tại trục " + item3.Name);
				}
			}
			layout.Openings.Add(K4wJp0ian7X);
		}
		for (int num7 = 0; num7 < layout.Rows.Count; num7++)
		{
			double num8 = layout.Rows[num7];
			for (int num9 = 0; num9 + 1 < H2mJpw6ZylP.kYsMr8OSCcG.Count; num9++)
			{
				WallFaceStation wallFaceStation = H2mJpw6ZylP.kYsMr8OSCcG[num9];
				WallFaceStation wallFaceStation2 = H2mJpw6ZylP.kYsMr8OSCcG[num9 + 1];
				double num10 = wallFaceStation.U;
				double num11 = wallFaceStation2.U;
				HtPart item = wallFaceStation.Host;
				HtPart item2 = wallFaceStation2.Host;
				if (!(num8 + pw2JpQFEUO1 * 0.5 + 50.0 <= Math.Min(wallFaceStation.TopZ, H2mJpw6ZylP.TopZ(num10))) && !H2mJpw6ZylP.v1FMrIaymyh)
				{
					continue;
				}
				if (H2mJpw6ZylP.v1FMrIaymyh)
				{
					bool flag = !(num8 + pw2JpQFEUO1 * 0.5 + 50.0 > H2mJpw6ZylP.TopZ(num10)) && num8 <= wallFaceStation.TopZ;
					bool flag2 = !(num8 + pw2JpQFEUO1 * 0.5 + 50.0 > H2mJpw6ZylP.TopZ(num11)) && num8 <= wallFaceStation2.TopZ;
					int num12 = 60;
					double? num13 = null;
					double? num14 = null;
					for (int num15 = 0; num15 <= num12; num15++)
					{
						double num16 = num10 + (num11 - num10) * (double)num15 / (double)num12;
						if (num8 + pw2JpQFEUO1 * 0.5 + 50.0 <= H2mJpw6ZylP.TopZ(num16))
						{
							if (!num13.HasValue)
							{
								num13 = num16;
							}
							num14 = num16;
						}
					}
					if (!num13.HasValue)
					{
						continue;
					}
					if (!flag)
					{
						num10 = num13.Value;
						item = null;
					}
					if (!flag2)
					{
						num11 = num14.Value;
						item2 = null;
					}
				}
				List<(double, double, HtPart, PsIkd4JdArL0XUG8B3D9, HtPart, PsIkd4JdArL0XUG8B3D9)> list = new List<(double, double, HtPart, PsIkd4JdArL0XUG8B3D9, HtPart, PsIkd4JdArL0XUG8B3D9)> { (num10, num11, item, null, item2, null) };
				foreach (PsIkd4JdArL0XUG8B3D9 opening in layout.Openings)
				{
					if (num8 + pw2JpQFEUO1 * 0.5 < opening.pLJJpsckgrU || num8 - pw2JpQFEUO1 * 0.5 > opening.koxJpHycn7C)
					{
						continue;
					}
					double num17 = opening.BPnJdYGs1Lx - opening.tDkJpVOPBI7;
					double num18 = opening.BxPJddcU3ZK + opening.tDkJpVOPBI7;
					List<(double, double, HtPart, PsIkd4JdArL0XUG8B3D9, HtPart, PsIkd4JdArL0XUG8B3D9)> list2 = new List<(double, double, HtPart, PsIkd4JdArL0XUG8B3D9, HtPart, PsIkd4JdArL0XUG8B3D9)>();
					foreach (var item4 in list)
					{
						if (!(num18 > item4.Item1) || num17 >= item4.Item2)
						{
							list2.Add(item4);
							continue;
						}
						if (!(num17 <= item4.Item1))
						{
							list2.Add((item4.Item1, num17, item4.Item3, item4.Item4, null, opening));
						}
						if (num18 < item4.Item2)
						{
							list2.Add((num18, item4.Item2, null, opening, item4.Item5, item4.Item6));
						}
					}
					list = list2;
				}
				foreach (var item5 in list)
				{
					if (!(item5.Item2 - item5.Item1 < 300.0) && (item5.Item3 != null || item5.Item4 != null || item5.Item5 != null || item5.Item6 != null))
					{
						layout.FLtJpCx84ke.Add((item5.Item1, item5.Item2, num8, num7, item5.Item3, item5.Item4, item5.Item5, item5.Item6));
					}
				}
			}
		}
		if (!H2mJpw6ZylP.v1FMrIaymyh)
		{
			for (int num19 = 0; num19 + 1 < H2mJpw6ZylP.kYsMr8OSCcG.Count; num19++)
			{
				double u = H2mJpw6ZylP.kYsMr8OSCcG[num19].U;
				double u2 = H2mJpw6ZylP.kYsMr8OSCcG[num19 + 1].U;
				int num20 = ((htRoofSystem_0.SagRodLines >= 0) ? Math.Min(4, htRoofSystem_0.SagRodLines) : ((!(u2 - u > 6000.0)) ? 1 : 2));
				for (int num21 = 1; num21 <= num20; num21++)
				{
					double eDRJpIQiq6c = u + (u2 - u) * (double)num21 / (double)(num20 + 1);
					List<double> list3 = (from z in layout.FLtJpCx84ke.Where(((double u0, double u1, double z, int row, HtPart h0, PsIkd4JdArL0XUG8B3D9 o0, HtPart h1, PsIkd4JdArL0XUG8B3D9 o1) p) => !(p.u0 > eDRJpIQiq6c) && p.u1 >= eDRJpIQiq6c).Select(((double u0, double u1, double z, int row, HtPart h0, PsIkd4JdArL0XUG8B3D9 o0, HtPart h1, PsIkd4JdArL0XUG8B3D9 o1) p) => p.z)
						orderby z
						select z).ToList();
					for (int num22 = 0; num22 + 1 < list3.Count; num22++)
					{
						double a8ZJpWe7L28 = list3[num22];
						double xVHJpSkg1eE = list3[num22 + 1];
						if (!layout.Openings.Any((PsIkd4JdArL0XUG8B3D9 o) => !(eDRJpIQiq6c <= o.BPnJdYGs1Lx - o.tDkJpVOPBI7) && eDRJpIQiq6c < o.BxPJddcU3ZK + o.tDkJpVOPBI7 && xVHJpSkg1eE > o.pLJJpsckgrU && a8ZJpWe7L28 < o.koxJpHycn7C) && !(xVHJpSkg1eE - a8ZJpWe7L28 <= 150.0))
						{
							layout.Y8pJpi0L9Y4.Add((eDRJpIQiq6c, a8ZJpWe7L28, xVHJpSkg1eE));
						}
					}
				}
			}
		}
		return layout;
	}

	public static WallGirtPreviewData? Preview(HtSteelModel model, HtRoofSystem sys)
	{
		Layout layout = nJ7MXXs9FPL(model, sys);
		if (layout == null)
		{
			return null;
		}
		WallFace plane = layout.Plane;
		WallGirtPreviewData wallGirtPreviewData = new WallGirtPreviewData
		{
			Title = plane.Title,
			IsGable = plane.v1FMrIaymyh,
			FloorZ = plane.R3hMrWwPfMk,
			BaseZ = sys.BaseElevationMm,
			RowZ = layout.Rows,
			GirtWidth = Math.Max(30.0, layout.ts2Jpen8v41.TopFlangeWidthStart),
			Warning = ((layout.Warnings.Count <= 0) ? string.Empty : ("⚠ " + string.Join(" · ", layout.Warnings.Distinct())))
		};
		foreach (HtRowOverride rowOverride in sys.RowOverrides)
		{
			wallGirtPreviewData.OverriddenRows.Add(rowOverride.Index);
		}
		foreach (WallFaceStation item in plane.kYsMr8OSCcG)
		{
			wallGirtPreviewData.StationU.Add(item.U);
			wallGirtPreviewData.StationNames.Add(item.Name);
		}
		for (int i = 0; i <= 60; i++)
		{
			double qEhJputNfR6 = plane.UMin + (plane.UMax - plane.UMin) * (double)i / 60.0;
			double double_ = (plane.v1FMrIaymyh ? plane.TopZ(qEhJputNfR6) : plane.kYsMr8OSCcG.OrderBy((WallFaceStation s) => Math.Abs(s.U - qEhJputNfR6)).First().TopZ);
			wallGirtPreviewData.TopProfile.Add(new UzPoint(qEhJputNfR6, double_));
		}
		foreach (var item2 in layout.FLtJpCx84ke)
		{
			List<WallGirtPiece> pieces = wallGirtPreviewData.Pieces;
			WallGirtPiece qoosMEMrOq0HUftGfoP3 = new WallGirtPiece();
			(qoosMEMrOq0HUftGfoP3.U0, qoosMEMrOq0HUftGfoP3.U1, qoosMEMrOq0HUftGfoP3.Z, qoosMEMrOq0HUftGfoP3.Row, _, _, _, _) = item2;
			pieces.Add(qoosMEMrOq0HUftGfoP3);
		}
		foreach (PsIkd4JdArL0XUG8B3D9 opening in layout.Openings)
		{
			wallGirtPreviewData.Openings.Add(new WallOpening
			{
				Index = opening.Index,
				Kind = opening.CpnJdFX1vCG.Kind,
				U0 = opening.BPnJdYGs1Lx,
				U1 = opening.BxPJddcU3ZK,
				Z0 = opening.NFGJdpMtFdm,
				Z1 = opening.Z1,
				HeaderZ0 = opening.GOHJdtKWuvM - opening.nByJpUrs3lQ * 0.5,
				HeaderZ1 = opening.GOHJdtKWuvM + opening.nByJpUrs3lQ * 0.5,
				SillZ0 = (double.IsNaN(opening.xTXJdzq2ZdN) ? double.NaN : (opening.xTXJdzq2ZdN - opening.nByJpUrs3lQ * 0.5)),
				SillZ1 = (double.IsNaN(opening.xTXJdzq2ZdN) ? double.NaN : (opening.xTXJdzq2ZdN + opening.nByJpUrs3lQ * 0.5)),
				JambWidth = opening.tDkJpVOPBI7,
				JambBottom = opening.pLJJpsckgrU,
				JambTop = opening.koxJpHycn7C
			});
		}
		foreach (var item3 in layout.Y8pJpi0L9Y4)
		{
			wallGirtPreviewData.SagRods.Add(new UzPoint(item3.Item1, item3.Item2));
			wallGirtPreviewData.SagRods.Add(new UzPoint(item3.Item1, item3.Item3));
		}
		return wallGirtPreviewData;
	}

	internal static double gDKMX0y6o42(HtPoint3 htPoint3_0, HtPoint3 htPoint3_1, V3 v3_0, V3 v3_1, out bool bool_0)
	{
		double num = RoofPurlinGenerator.UBfMrvK8Rob(htPoint3_0, htPoint3_1, v3_0);
		V3 v = (V(htPoint3_1) - V(htPoint3_0)).Normalize();
		V3 v2 = V3.Cross((Math.Abs(V3.Dot(v, V3.UnitZ)) >= 0.98) ? new V3(0.0, 1.0, 0.0) : V3.UnitZ, v).Normalize();
		V3 v3 = V3.Cross(v, v2).Normalize();
		double num2 = num * Math.PI / 180.0;
		V3 a = v2 * Math.Cos(num2) + v3 * Math.Sin(num2);
		bool_0 = V3.Dot(a, v3_1) < 0.0;
		return num;
	}

	private static void AuwMX2tEYsc(HtSteelModel htSteelModel_0, WallFace wallFace_0, double double_0)
	{
		HashSet<string> hashSet = new HashSet<string>(htSteelModel_0.RoofSystems.SelectMany((HtRoofSystem s) => s.PartIds), StringComparer.Ordinal);
		List<string> list = new List<string>();
		double num = wallFace_0.hU2MrSZCr64 + (double)wallFace_0.KUbMryfLZB0 * double_0 * 0.5;
		foreach (HtPart part in htSteelModel_0.Parts)
		{
			if (hashSet.Contains(part.Id))
			{
				continue;
			}
			bool flag = string.Equals(part.Role, "Girt", StringComparison.OrdinalIgnoreCase);
			bool flag2 = string.Equals(part.Role, "SagRod", StringComparison.OrdinalIgnoreCase) && Math.Abs(part.End.Z - part.Start.Z) > 100.0;
			if (flag || flag2)
			{
				double num2 = ((!wallFace_0.v1FMrIaymyh) ? ((part.Start.X + part.End.X) * 0.5) : ((part.Start.Y + part.End.Y) * 0.5));
				double num3 = ((!wallFace_0.v1FMrIaymyh) ? ((part.Start.Y + part.End.Y) * 0.5) : ((part.Start.X + part.End.X) * 0.5));
				if (!(Math.Abs(num2 - num) > 450.0) && !(num3 < wallFace_0.UMin - 200.0) && !(num3 > wallFace_0.UMax + 200.0) && (!flag || !wallFace_0.v1FMrIaymyh || !(Math.Abs(part.End.X - part.Start.X) < Math.Abs(part.End.Y - part.Start.Y))) && (!flag || wallFace_0.v1FMrIaymyh || !(Math.Abs(part.End.Y - part.Start.Y) < Math.Abs(part.End.X - part.Start.X))))
				{
					list.Add(part.Id);
				}
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		HashSet<string> iMdJp7IXUKO = new HashSet<string>(list, StringComparer.Ordinal);
		foreach (HtConnectionComponent item in htSteelModel_0.Components.Where((HtConnectionComponent c) => iMdJp7IXUKO.Contains(c.PrimaryPartId) || iMdJp7IXUKO.Contains(c.SecondaryPartId)).ToList())
		{
			SteelModelConnectionGenerator.BDUMQ3vEMBd(htSteelModel_0, item);
		}
		PartEditOperations.Delete(htSteelModel_0, list);
	}

	public static int loiMXfxSNqK(HtSteelModel htSteelModel_0, HtRoofSystem htRoofSystem_0, bool bool_0)
	{
		htRoofSystem_0.Kind = "WallGirt";
		if (!htSteelModel_0.RoofSystems.Contains(htRoofSystem_0))
		{
			htSteelModel_0.RoofSystems.Add(htRoofSystem_0);
		}
		if (string.IsNullOrEmpty(htRoofSystem_0.Id))
		{
			htRoofSystem_0.Id = "WALL-" + htRoofSystem_0.Wall + "-" + Guid.NewGuid().ToString("N").Substring(0, 6);
		}
		RoofPurlinGenerator.PTsMrPdXArE(htSteelModel_0, htRoofSystem_0);
		Layout layout = nJ7MXXs9FPL(htSteelModel_0, htRoofSystem_0);
		if (layout != null)
		{
			WallFace plane = layout.Plane;
			if (bool_0)
			{
				AuwMX2tEYsc(htSteelModel_0, plane, layout.ts2Jpen8v41.DepthStart);
			}
			double depthStart = layout.ts2Jpen8v41.DepthStart;
			V3 n = plane.N;
			V3 u = plane.U;
			V3 v3_ = new V3(0.0, 0.0, -1.0);
			HashSet<string> hashSet_ = new HashSet<string>(StringComparer.Ordinal);
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			Dictionary<PsIkd4JdArL0XUG8B3D9, (HtPart, HtPart)> dictionary = new Dictionary<PsIkd4JdArL0XUG8B3D9, (HtPart, HtPart)>();
			foreach (PsIkd4JdArL0XUG8B3D9 opening in layout.Openings)
			{
				HtPoint3 htPoint3_ = plane.Point(opening.BPnJdYGs1Lx - opening.tDkJpVOPBI7 * 0.5, opening.pLJJpsckgrU, opening.Ur0JpnQlQLy * 0.5);
				HtPoint3 htPoint3_2 = plane.Point(opening.BPnJdYGs1Lx - opening.tDkJpVOPBI7 * 0.5, opening.koxJpHycn7C, opening.Ur0JpnQlQLy * 0.5);
				HtPoint3 htPoint3_3 = plane.Point(opening.BxPJddcU3ZK + opening.tDkJpVOPBI7 * 0.5, opening.pLJJpsckgrU, opening.Ur0JpnQlQLy * 0.5);
				HtPoint3 htPoint3_4 = plane.Point(opening.BxPJddcU3ZK + opening.tDkJpVOPBI7 * 0.5, opening.koxJpHycn7C, opening.Ur0JpnQlQLy * 0.5);
				double double_ = gDKMX0y6o42(htPoint3_, htPoint3_2, n, -u, out var bool_1);
				double double_2 = gDKMX0y6o42(htPoint3_3, htPoint3_4, n, u, out var bool_2);
				string text = "D" + (opening.Index + 1).ToString(CultureInfo.InvariantCulture);
				HtPart htPart = RoofPurlinGenerator.XPPMrBOfYYy(htSteelModel_0, htRoofSystem_0, text + ":JL", HtPartKind.Column, "DoorJamb", "CBC" + (opening.Index + 1), htPoint3_, htPoint3_2, opening.RFwJpLcP3ex, HtSectionAnchor.Center, double_, bool_1);
				HtPart item = RoofPurlinGenerator.XPPMrBOfYYy(htSteelModel_0, htRoofSystem_0, text + ":JR", HtPartKind.Column, "DoorJamb", "CBC" + (opening.Index + 1), htPoint3_3, htPoint3_4, opening.RFwJpLcP3ex, HtSectionAnchor.Center, double_2, bool_2);
				dictionary[opening] = (htPart, item);
				num2 += 2;
				double depthStart2 = opening.Header.DepthStart;
				(double, string)[] array = new (double, string)[2]
				{
					(opening.GOHJdtKWuvM, "DDC"),
					(opening.xTXJdzq2ZdN, "DBC")
				};
				for (int i = 0; i < array.Length; i++)
				{
					var (num6, text2) = array[i];
					if (double.IsNaN(num6))
					{
						continue;
					}
					HtPoint3 htPoint = plane.Point(opening.BPnJdYGs1Lx, num6, depthStart2 * 0.5);
					HtPoint3 htPoint2 = plane.Point(opening.BxPJddcU3ZK, num6, depthStart2 * 0.5);
					double double_3 = gDKMX0y6o42(htPoint, htPoint2, n, v3_, out var bool_3);
					HtPart htPart_ = RoofPurlinGenerator.XPPMrBOfYYy(htSteelModel_0, htRoofSystem_0, text + ":" + text2, HtPartKind.Beam, "Girt", text2 + (opening.Index + 1), htPoint, htPoint2, opening.Header, HtSectionAnchor.Center, double_3, bool_3 ^ htRoofSystem_0.FlipLip);
					num3++;
					if (!htRoofSystem_0.Cleats)
					{
						continue;
					}
					(HtPoint3, HtPart)[] array2 = new (HtPoint3, HtPart)[2]
					{
						(htPoint, htPart),
						(htPoint2, item)
					};
					for (int j = 0; j < array2.Length; j++)
					{
						(HtPoint3, HtPart) tuple2 = array2[j];
						HtPoint3 item2 = tuple2.Item1;
						HtPart item3 = tuple2.Item2;
						string text3 = SteelModelConnectionGenerator.HklM6HD495l(htSteelModel_0, htPart_, item2, item3, htRoofSystem_0.Id, hashSet_);
						if (text3 != null)
						{
							htRoofSystem_0.ComponentIds.Add(text3);
							num5++;
						}
					}
				}
			}
			foreach (var item6 in layout.FLtJpCx84ke)
			{
				HtPoint3 htPoint3 = plane.Point(item6.Item1, item6.Item3, depthStart * 0.5);
				HtPoint3 htPoint4 = plane.Point(item6.Item2, item6.Item3, depthStart * 0.5);
				double double_4 = gDKMX0y6o42(htPoint3, htPoint4, n, v3_, out var bool_4);
				HtPart htPart_2 = RoofPurlinGenerator.XPPMrBOfYYy(htSteelModel_0, htRoofSystem_0, string.Format(CultureInfo.InvariantCulture, "G{0:00}:{1:0}", item6.Item4 + 1, item6.Item1), HtPartKind.Beam, "Girt", ((!plane.v1FMrIaymyh) ? "XG-V" : "XG-DH") + (item6.Item4 + 1).ToString(CultureInfo.InvariantCulture), htPoint3, htPoint4, layout.ts2Jpen8v41, HtSectionAnchor.Center, double_4, bool_4 ^ htRoofSystem_0.FlipLip);
				num++;
				if (!htRoofSystem_0.Cleats)
				{
					continue;
				}
				HtPart item4 = item6.Item5 ?? ((item6.Item6 != null && dictionary.ContainsKey(item6.Item6)) ? dictionary[item6.Item6].Item2 : null);
				HtPart item5 = item6.Item7 ?? ((item6.Item8 != null && dictionary.ContainsKey(item6.Item8)) ? dictionary[item6.Item8].Item1 : null);
				(HtPoint3, HtPart)[] array2 = new (HtPoint3, HtPart)[2]
				{
					(htPoint3, item4),
					(htPoint4, item5)
				};
				for (int i = 0; i < array2.Length; i++)
				{
					var (htPoint3_5, htPart2) = array2[i];
					if (htPart2 != null)
					{
						string text4 = SteelModelConnectionGenerator.HklM6HD495l(htSteelModel_0, htPart_2, htPoint3_5, htPart2, htRoofSystem_0.Id, hashSet_);
						if (text4 != null)
						{
							htRoofSystem_0.ComponentIds.Add(text4);
							num5++;
						}
					}
				}
			}
			if (layout.Y8pJpi0L9Y4.Count > 0)
			{
				double num7 = Math.Max(8.0, htRoofSystem_0.SagRodDiameterMm);
				HtISection htISection_ = PartEditOperations.BroMh78v835("TG-D" + num7.ToString("0", CultureInfo.InvariantCulture), layout.ts2Jpen8v41.Material ?? "Q355", num7, num7, num7, num7, num7 * 0.5);
				int num8 = 0;
				foreach (var item7 in layout.Y8pJpi0L9Y4)
				{
					RoofPurlinGenerator.XPPMrBOfYYy(htSteelModel_0, htRoofSystem_0, "TGV" + (++num8).ToString(CultureInfo.InvariantCulture), HtPartKind.Beam, "SagRod", "TG-V", plane.Point(item7.Item1, item7.Item2, depthStart * 0.5), plane.Point(item7.Item1, item7.Item3, depthStart * 0.5), htISection_, HtSectionAnchor.Center, 0.0, bool_0: false);
					num4++;
				}
			}
			htSteelModel_0.ModifiedUtc = DateTime.UtcNow;
			LastReport = string.Format(CultureInfo.InvariantCulture, "{0}: {1} xà gồ tường, {2} cửa ({3} cột biên, {4} dầm đầu/bậu), {5} ty giằng, {6} con bọ{7}.", plane.Title, num, layout.Openings.Count, num2, num3, num4, num5, (layout.Warnings.Count <= 0) ? string.Empty : (" · ⚠ " + string.Join("; ", layout.Warnings.Distinct())));
			return num + num2 + num3 + num4;
		}
		LastReport = "Không nhận ra mặt tường " + BDqMXvX3X0L(htRoofSystem_0.Wall) + " (cần ít nhất 2 cột / khung).";
		return 0;
	}

	static WallGirtGenerator()
	{
		W6KMXIt8iTL = string.Empty;
		i61MXyQKrKa = new string[4] { "A", "B", "G1", "G2" };
	}

	internal static bool jh86CgQu6pyUk6DZoIet()
	{
		return qNmX2tQuQ9HgsiRDrDvW == null;
	}
}
