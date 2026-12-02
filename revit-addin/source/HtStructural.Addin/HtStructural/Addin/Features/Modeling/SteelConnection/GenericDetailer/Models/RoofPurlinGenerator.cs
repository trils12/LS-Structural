using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.HtSteel.Core;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

internal static class RoofPurlinGenerator
{
	[CompilerGenerated]
	private static string b62MrrrP3ZX;

	private static object p97SAcQulTaepsTtBdQk;

	public static string LastReport
	{
		[CompilerGenerated]
		get
		{
			return b62MrrrP3ZX;
		}
		[CompilerGenerated]
		private set
		{
			b62MrrrP3ZX = value;
		}
	}

	private static V3 V(HtPoint3 p)
	{
		return new V3(p.X, p.Y, p.Z);
	}

	private static bool R2MMrMUpEGN(object object_1, HtPart htPart_0)
	{
		return htPart_0.SourceId.StartsWith("SYS:ROOF:", StringComparison.Ordinal);
	}

	private static HtPoint3 L8pMr9LGEh3(HtPart htPart_0, bool bool_0)
	{
		HtPoint3 htPoint = ((!bool_0) ? htPart_0.End : htPart_0.Start);
		if (htPart_0.Anchor == HtSectionAnchor.TopCenter || htPart_0.Section == null)
		{
			return htPoint;
		}
		double num = ((!bool_0) ? htPart_0.Section.DepthEnd : htPart_0.Section.DepthStart);
		PartAxisFrame partAxisFrame = PartAxisFrame.Create(htPart_0);
		double num2 = ((htPart_0.Anchor == HtSectionAnchor.BottomCenter) ? (num * 0.5) : 0.0);
		V3 v = V(htPoint) + partAxisFrame.Depth * num2;
		V3 v2 = ((partAxisFrame.Depth.Z < 0.0) ? (-partAxisFrame.Depth) : partAxisFrame.Depth);
		V3 v3 = v + v2 * (num * 0.5);
		return new HtPoint3(v3.X, v3.Y, v3.Z);
	}

	internal static List<RoofFrameSlope> ai5MrxqZAUY(HtSteelModel htSteelModel_0, string string_1)
	{
		List<RoofFrameSlope> list = new List<RoofFrameSlope>();
		List<HtPart> source = htSteelModel_0.Parts.Where((HtPart p) => p.Kind == HtPartKind.Beam && string.Equals(p.Role, "Rafter", StringComparison.OrdinalIgnoreCase) && !R2MMrMUpEGN(htSteelModel_0, p) && Math.Abs(p.Start.Y - p.End.Y) < 50.0).ToList();
		List<HtPart> source2 = htSteelModel_0.Parts.Where((HtPart p) => p.Kind == HtPartKind.Column && string.Equals(p.Role, "Column", StringComparison.OrdinalIgnoreCase)).ToList();
		int MLVJduj4GQl = ((!string.Equals(string_1, "R", StringComparison.OrdinalIgnoreCase)) ? 1 : (-1));
		foreach (IGrouping<long, HtPart> item in from r in source
			group r by (long)Math.Round(r.Start.Y / 50.0))
		{
			List<(HtPart, HtPoint3, HtPoint3)> list2 = item.Select((HtPart r) => (r: r, L8pMr9LGEh3(r, bool_0: true), L8pMr9LGEh3(r, bool_0: false))).ToList();
			HtPoint3 htPoint = (from p in list2.SelectMany(((HtPart r, HtPoint3 a, HtPoint3 b) t) => new HtPoint3[2] { t.a, t.b })
				orderby p.Z descending
				select p).First();
			double xR = htPoint.X;
			double z = htPoint.Z;
			(HtPart, HtPoint3, HtPoint3)? tuple = null;
			foreach (var item2 in list2)
			{
				HtPoint3 htPoint2 = ((Math.Abs(item2.Item2.X - xR) >= Math.Abs(item2.Item3.X - xR)) ? item2.Item3 : item2.Item2);
				HtPoint3 htPoint3 = ((htPoint2 != item2.Item2) ? item2.Item2 : item2.Item3);
				if (!(Math.Abs(htPoint2.X - xR) > 400.0) && (htPoint3.X - xR) * (double)MLVJduj4GQl < -50.0)
				{
					tuple = item2;
					break;
				}
			}
			if (!tuple.HasValue)
			{
				continue;
			}
			(HtPart, HtPoint3, HtPoint3) value = tuple.Value;
			double num = Math.Abs(value.Item3.X - value.Item2.X);
			if (num < 100.0)
			{
				continue;
			}
			double d = Math.Abs(value.Item3.Z - value.Item2.Z) / num;
			RoofFrameSlope II6JdOeICoT = new RoofFrameSlope
			{
				Y = value.Item1.Start.Y,
				l28M6IQamCv = MLVJduj4GQl,
				U3OM6yklkIa = Math.Atan(d),
				xSfM6S0F7B1 = xR,
				W2MM6W2cWIJ = z
			};
			double emsJdqJXk32 = xR;
			foreach (var item3 in list2)
			{
				if (!((item3.Item2.X - xR) * (double)MLVJduj4GQl > 5.0) && (item3.Item3.X - xR) * (double)MLVJduj4GQl <= 5.0 && !(Math.Abs(item3.Item2.Z - II6JdOeICoT.jn4M60wkK9N(item3.Item2.X)) > 40.0) && !(Math.Abs(item3.Item3.Z - II6JdOeICoT.jn4M60wkK9N(item3.Item3.X)) > 40.0))
				{
					II6JdOeICoT.WLmM6u8wfyS.Add(item3.Item1);
					emsJdqJXk32 = ((MLVJduj4GQl <= 0) ? Math.Max(emsJdqJXk32, Math.Max(item3.Item2.X, item3.Item3.X)) : Math.Min(emsJdqJXk32, Math.Min(item3.Item2.X, item3.Item3.X)));
				}
			}
			if (II6JdOeICoT.WLmM6u8wfyS.Count == 0)
			{
				continue;
			}
			II6JdOeICoT.xBxM68V4NZP = emsJdqJXk32;
			II6JdOeICoT.jwDM65sfMDn = emsJdqJXk32;
			HtPart htPart = (from c in source2
				where !(Math.Abs(c.Start.Y - II6JdOeICoT.Y) >= 300.0) && (c.Start.X - xR) * (double)MLVJduj4GQl < 0.0
				orderby Math.Abs(c.Start.X - emsJdqJXk32)
				select c).FirstOrDefault();
			if (htPart != null && Math.Abs(htPart.Start.X - emsJdqJXk32) < 1500.0)
			{
				try
				{
					PartSolid partSolid = HtPartSolidBuilder.RUOMwCVryiR(htPart, bool_0: false);
					double NkIJdKbQBUy = partSolid.Faces.SelectMany((SolidFace f) => f.Vertices).Max((V3 v) => v.Z);
					IEnumerable<double> source3 = from v in partSolid.Faces.SelectMany((SolidFace f) => f.Vertices)
						where v.Z > NkIJdKbQBUy - 300.0
						select v.X;
					II6JdOeICoT.xBxM68V4NZP = ((MLVJduj4GQl <= 0) ? source3.Max() : source3.Min());
					II6JdOeICoT.jwDM65sfMDn = ((MLVJduj4GQl <= 0) ? source3.Min() : source3.Max());
				}
				catch
				{
				}
			}
			II6JdOeICoT.Name = JsdMrmRiQk7(htSteelModel_0, II6JdOeICoT.Y);
			list.Add(II6JdOeICoT);
		}
		return list.OrderBy((RoofFrameSlope l) => l.Y).ToList();
	}

	internal static string JsdMrmRiQk7(HtSteelModel htSteelModel_0, double double_0)
	{
		HtGridLine htGridLine = (from x in htSteelModel_0.Grids
			where !(Math.Abs(x.End.Y - x.Start.Y) >= 10.0) && Math.Abs(x.End.X - x.Start.X) > 100.0
			orderby Math.Abs(x.Start.Y - double_0)
			select x).FirstOrDefault();
		if (htGridLine != null && !(Math.Abs(htGridLine.Start.Y - double_0) >= 300.0))
		{
			return htGridLine.Name;
		}
		return string.Empty;
	}

	internal static bool CiOMrjDn0Q2(HtSteelModel htSteelModel_0, string? name, out double double_0)
	{
		double_0 = 0.0;
		if (!string.IsNullOrWhiteSpace(name))
		{
			HtGridLine htGridLine = htSteelModel_0.Grids.FirstOrDefault((HtGridLine x) => !(Math.Abs(x.End.Y - x.Start.Y) >= 10.0) && Math.Abs(x.End.X - x.Start.X) > 100.0 && string.Equals(x.Name?.Trim(), name.Trim(), StringComparison.Ordinal));
			if (htGridLine != null)
			{
				double_0 = htGridLine.Start.Y;
				return true;
			}
			return false;
		}
		return false;
	}

	private static void Range(HtSteelModel model, HtRoofSystem sys, List<RoofFrameSlope> frames, out double y0, out double y1)
	{
		y0 = ((frames.Count <= 0) ? 0.0 : frames.Min((RoofFrameSlope f) => f.Y));
		y1 = ((frames.Count <= 0) ? 0.0 : frames.Max((RoofFrameSlope f) => f.Y));
		if (CiOMrjDn0Q2(model, sys.GridFrom, out var double_))
		{
			y0 = double_;
		}
		if (CiOMrjDn0Q2(model, sys.GridTo, out var double_2))
		{
			y1 = double_2;
		}
		if (y1 < y0)
		{
			double num = y0;
			y0 = y1;
			y1 = num;
		}
	}

	private static bool fSUMrNJXoMw(HtSteelModel htSteelModel_0, List<RoofFrameSlope> list_0, double double_0, double double_1, out HtRoofSystem? monitor)
	{
		monitor = null;
		foreach (HtRoofSystem item in htSteelModel_0.RoofSystems.Where((HtRoofSystem s) => s.Kind == "Monitor"))
		{
			Range(htSteelModel_0, item, list_0, out var y, out var y2);
			if (Math.Min(double_0, double_1) >= y - 10.0 && !(Math.Max(double_0, double_1) > y2 + 10.0))
			{
				monitor = item;
				return true;
			}
		}
		return false;
	}

	internal static double yquMrcUFiWf(RoofFrameSlope roofFrameSlope_0)
	{
		return roofFrameSlope_0.B06M6flcOBQ(roofFrameSlope_0.jwDM65sfMDn) + 150.0;
	}

	internal static List<double> cGGMrTFHTco(HtRoofSystem htRoofSystem_0, double double_0, double double_1, out string string_1)
	{
		string_1 = string.Empty;
		double num = ((htRoofSystem_0.EdgeStartMm <= 0.5) ? double_1 : htRoofSystem_0.EdgeStartMm);
		double num2 = Math.Max(0.0, htRoofSystem_0.EdgeEndMm);
		double num3 = Math.Max(300.0, htRoofSystem_0.MaxSpacingMm);
		List<double> list = SteelModelConnectionGenerator.ybFMQyWSEND(htRoofSystem_0.SpacingList);
		List<double> list2 = new List<double>();
		if (list.Count <= 0)
		{
			double num4 = double_0 - num - num2;
			if (num4 > 1.0)
			{
				int num5 = Math.Max(1, (int)Math.Ceiling(num4 / num3 - 1E-06));
				for (int i = 0; i <= num5; i++)
				{
					list2.Add(num + num4 * (double)i / (double)num5);
				}
			}
			else
			{
				list2.Add(Math.Min(num, double_0));
			}
		}
		else
		{
			double num6 = num;
			list2.Add(num6);
			foreach (double item in list)
			{
				num6 += item;
				list2.Add(num6);
			}
		}
		foreach (HtRowOverride rowOverride in htRoofSystem_0.RowOverrides)
		{
			if (rowOverride.Index >= 0 && rowOverride.Index < list2.Count)
			{
				list2[rowOverride.Index] += rowOverride.ShiftMm;
			}
		}
		list2.Sort();
		List<string> list3 = new List<string>();
		if (list2.Count > 0 && (!(list2[0] >= 0.0) || list2[list2.Count - 1] > double_0 + 1.0))
		{
			list3.Add(string.Format(CultureInfo.InvariantCulture, "có hàng nằm ngoài mặt mái (L = {0:0} mm)", double_0));
		}
		for (int j = 1; j < list2.Count; j++)
		{
			if (list2[j] - list2[j - 1] <= num3 + 1.0)
			{
				if (!(list2[j] - list2[j - 1] >= 150.0))
				{
					list3.Add("có 2 hàng sát nhau < 150 mm");
					break;
				}
				continue;
			}
			list3.Add(string.Format(CultureInfo.InvariantCulture, "bước {0:0} > bước tối đa {1:0}", list2[j] - list2[j - 1], num3));
			break;
		}
		if (list3.Count > 0)
		{
			string_1 = string.Join("; ", list3);
		}
		return list2;
	}

	internal static List<double> XeQMr3sns8P(HtRoofSystem htRoofSystem_0, RoofFrameSlope roofFrameSlope_0, double double_0, out double double_1, out string string_1)
	{
		double num = roofFrameSlope_0.B06M6flcOBQ(roofFrameSlope_0.xSfM6S0F7B1);
		List<double> list = cGGMrTFHTco(htRoofSystem_0, num, yquMrcUFiWf(roofFrameSlope_0), out string_1);
		double_1 = num;
		if (double_0 > 0.0)
		{
			double_1 = roofFrameSlope_0.B06M6flcOBQ(roofFrameSlope_0.xSfM6S0F7B1 - (double)roofFrameSlope_0.l28M6IQamCv * double_0);
			double zH9Jdcq8aR6 = double_1 - Math.Max(0.0, htRoofSystem_0.EdgeEndMm);
			List<double> list2 = list.Where((double r) => r <= zH9Jdcq8aR6 + 1.0).ToList();
			double num2 = Math.Max(300.0, htRoofSystem_0.MaxSpacingMm);
			if (list2.Count != 0)
			{
				if (zH9Jdcq8aR6 - list2[list2.Count - 1] > 0.35 * num2)
				{
					list2.Add(zH9Jdcq8aR6);
				}
				else
				{
					list2[list2.Count - 1] = zH9Jdcq8aR6;
				}
			}
			else
			{
				list2.Add(zH9Jdcq8aR6);
			}
			return list2;
		}
		return list;
	}

	private static int lHpMrZvEQF6(HtRoofSystem htRoofSystem_0, double double_0)
	{
		if (htRoofSystem_0.SagRodLines < 0)
		{
			if (!(double_0 > 6000.0))
			{
				return 1;
			}
			return 2;
		}
		return Math.Min(4, htRoofSystem_0.SagRodLines);
	}

	public static RoofPurlinPreviewData? Preview(HtSteelModel model, HtRoofSystem sys)
	{
		List<RoofFrameSlope> list = ai5MrxqZAUY(model, sys.Side);
		if (list.Count >= 2)
		{
			Range(model, sys, list, out var LvrJd3ppYMb, out var Da0JdZMd8pp);
			RoofPurlinPreviewData roofPurlinPreviewData2 = new RoofPurlinPreviewData
			{
				Side = sys.Side,
				SlopeDeg = list[0].U3OM6yklkIa * 180.0 / Math.PI,
				RangeY0 = LvrJd3ppYMb,
				RangeY1 = Da0JdZMd8pp,
				OverhangStart = sys.OverhangStartMm,
				OverhangEnd = sys.OverhangEndMm,
				EdgeStart = ((sys.EdgeStartMm <= 0.5) ? yquMrcUFiWf(list[0]) : sys.EdgeStartMm),
				EdgeEnd = sys.EdgeEndMm,
				MaxSpacing = sys.MaxSpacingMm
			};
			foreach (HtRowOverride rowOverride in sys.RowOverrides)
			{
				roofPurlinPreviewData2.OverriddenRows.Add(rowOverride.Index);
			}
			foreach (RoofFrameSlope item in list)
			{
				roofPurlinPreviewData2.FrameY.Add(item.Y);
				roofPurlinPreviewData2.FrameNames.Add(item.Name);
			}
			List<string> list2 = new List<string>();
			List<RoofFrameSlope> list3 = list.Where((RoofFrameSlope f) => !(f.Y < LvrJd3ppYMb - 10.0) && f.Y <= Da0JdZMd8pp + 10.0).ToList();
			for (int num = 0; num + 1 < list3.Count; num++)
			{
				RoofFrameSlope roofFrameSlope = list3[num];
				double fullLength = roofFrameSlope.B06M6flcOBQ(roofFrameSlope.xSfM6S0F7B1);
				bool flag = fSUMrNJXoMw(model, list, roofFrameSlope.Y, list3[num + 1].Y, out HtRoofSystem monitor);
				List<double> rows = XeQMr3sns8P(sys, roofFrameSlope, (flag && monitor != null) ? (monitor.ThroatWidthMm * 0.5) : 0.0, out var double_, out var string_);
				if (string_.Length > 0 && !list2.Contains(string_))
				{
					list2.Add(string_);
				}
				roofPurlinPreviewData2.Bays.Add(new PurlinBay
				{
					Y0 = roofFrameSlope.Y,
					Y1 = list3[num + 1].Y,
					Length = double_,
					FullLength = fullLength,
					HasThroat = flag,
					Rows = rows,
					SagLines = lHpMrZvEQF6(sys, list3[num + 1].Y - roofFrameSlope.Y)
				});
			}
			if (roofPurlinPreviewData2.Bays.Count == 0)
			{
				list2.Add("khoảng trục đã chọn không chứa nhịp khung nào");
			}
			roofPurlinPreviewData2.Warning = ((list2.Count <= 0) ? string.Empty : ("⚠ " + string.Join(" · ", list2)));
			return roofPurlinPreviewData2;
		}
		return null;
	}

	public static void PTsMrPdXArE(HtSteelModel htSteelModel_0, HtRoofSystem htRoofSystem_0)
	{
		foreach (string Gf4JdBZHdTB in htRoofSystem_0.ComponentIds.ToList())
		{
			HtConnectionComponent htConnectionComponent = htSteelModel_0.Components.FirstOrDefault((HtConnectionComponent x) => x.Id == Gf4JdBZHdTB);
			if (htConnectionComponent != null)
			{
				SteelModelConnectionGenerator.BDUMQ3vEMBd(htSteelModel_0, htConnectionComponent);
			}
		}
		HashSet<string> SAUJdDRcrkw = new HashSet<string>(htRoofSystem_0.PartIds, StringComparer.Ordinal);
		foreach (HtConnectionComponent item in htSteelModel_0.Components.Where((HtConnectionComponent c) => SAUJdDRcrkw.Contains(c.PrimaryPartId) || SAUJdDRcrkw.Contains(c.SecondaryPartId)).ToList())
		{
			SteelModelConnectionGenerator.BDUMQ3vEMBd(htSteelModel_0, item);
		}
		htSteelModel_0.Parts.RemoveAll((HtPart p) => SAUJdDRcrkw.Contains(p.Id));
		foreach (HtAssembly assembly in htSteelModel_0.Assemblies)
		{
			assembly.PartIds.RemoveAll(SAUJdDRcrkw.Contains);
		}
		htSteelModel_0.Assemblies.RemoveAll((HtAssembly a) => SAUJdDRcrkw.Contains(a.MainPartId) || a.PartIds.Count == 0);
		htRoofSystem_0.PartIds.Clear();
		htRoofSystem_0.ComponentIds.Clear();
	}

	public static void pMHMrR3wfCi(HtSteelModel htSteelModel_0, HtRoofSystem htRoofSystem_0)
	{
		PTsMrPdXArE(htSteelModel_0, htRoofSystem_0);
		htSteelModel_0.RoofSystems.Remove(htRoofSystem_0);
		if (htRoofSystem_0.Kind == "Monitor")
		{
			foreach (HtRoofSystem item in htSteelModel_0.RoofSystems.Where((HtRoofSystem s) => s.Kind == "RoofPurlin").ToList())
			{
				fuiMrJmeWyc(htSteelModel_0, item, bool_0: false);
			}
		}
		htSteelModel_0.ModifiedUtc = DateTime.UtcNow;
	}

	public static int fuiMrJmeWyc(HtSteelModel htSteelModel_0, HtRoofSystem htRoofSystem_0, bool bool_0)
	{
		if (!htSteelModel_0.RoofSystems.Contains(htRoofSystem_0))
		{
			htSteelModel_0.RoofSystems.Add(htRoofSystem_0);
		}
		if (string.IsNullOrEmpty(htRoofSystem_0.Id))
		{
			htRoofSystem_0.Id = ((!(htRoofSystem_0.Kind == "Monitor")) ? ("ROOF-" + htRoofSystem_0.Side + "-") : "MON-") + Guid.NewGuid().ToString("N").Substring(0, 6);
		}
		PTsMrPdXArE(htSteelModel_0, htRoofSystem_0);
		int result = ((htRoofSystem_0.Kind == "Monitor") ? rk4Mr63JYGA(htSteelModel_0, htRoofSystem_0) : JaPMrQXeo5w(htSteelModel_0, htRoofSystem_0, bool_0));
		if (htRoofSystem_0.Kind == "Monitor")
		{
			string lastReport = b62MrrrP3ZX;
			foreach (HtRoofSystem item in htSteelModel_0.RoofSystems.Where((HtRoofSystem s) => s.Kind == "RoofPurlin").ToList())
			{
				fuiMrJmeWyc(htSteelModel_0, item, bool_0: false);
			}
			LastReport = lastReport;
		}
		htSteelModel_0.ModifiedUtc = DateTime.UtcNow;
		return result;
	}

	private static HtISection mbMMrDaex9B()
	{
		return PartEditOperations.BroMh78v835("XG-Z200x68x20x2.2", "Q355", 200.0, 200.0, 68.0, 2.2, 2.5);
	}

	internal static HtISection eKbMrblIk3d(HtISection htISection_0)
	{
		return HtSteelModel.FromJson(new HtSteelModel
		{
			Parts = 
			{
				new HtPart
				{
					Id = "x",
					Section = htISection_0
				}
			}
		}.ToJson()).Parts[0].Section;
	}

	internal static double UBfMrvK8Rob(HtPoint3 htPoint3_0, HtPoint3 htPoint3_1, V3 v3_0)
	{
		V3 v = (V(htPoint3_1) - V(htPoint3_0)).Normalize();
		V3 b = V3.Cross((Math.Abs(V3.Dot(v, V3.UnitZ)) >= 0.98) ? new V3(0.0, 1.0, 0.0) : V3.UnitZ, v).Normalize();
		V3 b2 = V3.Cross(v, b).Normalize();
		return Math.Atan2(0.0 - V3.Dot(v3_0, b), V3.Dot(v3_0, b2)) * 180.0 / Math.PI;
	}

	internal static HtPart XPPMrBOfYYy(HtSteelModel htSteelModel_0, HtRoofSystem htRoofSystem_0, string string_1, HtPartKind htPartKind_0, string string_2, string string_3, HtPoint3 htPoint3_0, HtPoint3 htPoint3_1, HtISection htISection_0, HtSectionAnchor htSectionAnchor_0, double double_0, bool bool_0)
	{
		HtPart htPart = new HtPart
		{
			Id = "SYS:ROOF:" + htRoofSystem_0.Id + ":" + string_1,
			Kind = htPartKind_0,
			Role = string_2,
			Mark = string_3,
			SourceId = "SYS:ROOF:" + htRoofSystem_0.Id,
			Start = htPoint3_0,
			End = htPoint3_1,
			Anchor = htSectionAnchor_0,
			RotationDegrees = Math.Round(double_0, 4),
			MirrorSection = bool_0,
			Section = eKbMrblIk3d(htISection_0)
		};
		htPart.AssemblyId = "A:" + htPart.Id;
		htSteelModel_0.Parts.Add(htPart);
		htSteelModel_0.Assemblies.Add(new HtAssembly
		{
			Id = htPart.AssemblyId,
			Mark = string_3,
			MainPartId = htPart.Id,
			PartIds = new List<string> { htPart.Id }
		});
		htRoofSystem_0.PartIds.Add(htPart.Id);
		return htPart;
	}

	private static HtPoint3 wN7MrG03554(HtPoint3 htPoint3_0, HtPoint3 htPoint3_1, double double_0)
	{
		return new HtPoint3(htPoint3_0.X + (htPoint3_1.X - htPoint3_0.X) * double_0, htPoint3_0.Y + (htPoint3_1.Y - htPoint3_0.Y) * double_0, htPoint3_0.Z + (htPoint3_1.Z - htPoint3_0.Z) * double_0);
	}

	private static HtPoint3 VZLMrhgQVhm(HtPoint3 htPoint3_0, V3 v3_0, double double_0)
	{
		return new HtPoint3(htPoint3_0.X + v3_0.X * double_0, htPoint3_0.Y + v3_0.Y * double_0, htPoint3_0.Z + v3_0.Z * double_0);
	}

	private static void AvqMrw5QEkB(HtSteelModel htSteelModel_0, object object_1, List<RoofFrameSlope> list_0, double double_0, double double_1)
	{
		HashSet<string> hashSet = new HashSet<string>(htSteelModel_0.RoofSystems.SelectMany((HtRoofSystem s) => s.PartIds), StringComparer.Ordinal);
		RoofFrameSlope roofFrameSlope = list_0[0];
		List<string> list = new List<string>();
		foreach (HtPart part in htSteelModel_0.Parts)
		{
			if (!hashSet.Contains(part.Id) && (string.Equals(part.Role, "Purlin", StringComparison.OrdinalIgnoreCase) || string.Equals(part.Role, "SagRod", StringComparison.OrdinalIgnoreCase)))
			{
				double num = (part.Start.X + part.End.X) * 0.5;
				double num2 = (part.Start.Y + part.End.Y) * 0.5;
				double num3 = (part.Start.Z + part.End.Z) * 0.5;
				if (!(num2 < double_0 - 10.0) && !(num2 > double_1 + 10.0) && !((num - roofFrameSlope.xSfM6S0F7B1) * (double)roofFrameSlope.l28M6IQamCv > 5.0) && !((num - roofFrameSlope.xBxM68V4NZP) * (double)roofFrameSlope.l28M6IQamCv < -600.0) && !(Math.Abs(num3 - roofFrameSlope.jn4M60wkK9N(num)) > 700.0))
				{
					list.Add(part.Id);
				}
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		HashSet<string> EsbJdhmCBOL = new HashSet<string>(list, StringComparer.Ordinal);
		foreach (HtConnectionComponent item in htSteelModel_0.Components.Where((HtConnectionComponent c) => EsbJdhmCBOL.Contains(c.PrimaryPartId) || EsbJdhmCBOL.Contains(c.SecondaryPartId)).ToList())
		{
			SteelModelConnectionGenerator.BDUMQ3vEMBd(htSteelModel_0, item);
		}
		PartEditOperations.Delete(htSteelModel_0, list);
	}

	private static int JaPMrQXeo5w(HtSteelModel htSteelModel_0, HtRoofSystem htRoofSystem_0, bool bool_0)
	{
		List<RoofFrameSlope> list = ai5MrxqZAUY(htSteelModel_0, htRoofSystem_0.Side);
		if (list.Count >= 2)
		{
			Range(htSteelModel_0, htRoofSystem_0, list, out var MuuJd63Rroj, out var yq1JdrJYDN5);
			List<RoofFrameSlope> list2 = list.Where((RoofFrameSlope f) => !(f.Y < MuuJd63Rroj - 10.0) && f.Y <= yq1JdrJYDN5 + 10.0).ToList();
			if (list2.Count >= 2)
			{
				if (bool_0)
				{
					AvqMrw5QEkB(htSteelModel_0, htRoofSystem_0, list, MuuJd63Rroj, yq1JdrJYDN5);
				}
				HtISection htISection = htRoofSystem_0.Section ?? mbMMrDaex9B();
				double num = Math.Max(50.0, htISection.DepthStart);
				bool bool_1 = (htRoofSystem_0.Side == "R") ^ htRoofSystem_0.FlipLip;
				List<HtPart> list_ = list2.SelectMany((RoofFrameSlope f) => f.WLmM6u8wfyS).ToList();
				HashSet<string> hashSet_ = new HashSet<string>(StringComparer.Ordinal);
				List<string> list3 = new List<string>();
				int num2 = 0;
				int num3 = 0;
				int num4 = 0;
				for (int num5 = 0; num5 + 1 < list2.Count; num5++)
				{
					RoofFrameSlope roofFrameSlope = list2[num5];
					RoofFrameSlope roofFrameSlope2 = list2[num5 + 1];
					double num6 = roofFrameSlope2.Y - roofFrameSlope.Y;
					double double_ = ((fSUMrNJXoMw(htSteelModel_0, list, roofFrameSlope.Y, roofFrameSlope2.Y, out HtRoofSystem monitor) && monitor != null) ? (monitor.ThroatWidthMm * 0.5) : 0.0);
					List<double> list4 = XeQMr3sns8P(htRoofSystem_0, roofFrameSlope, double_, out var double_2, out var string_);
					List<double> list5 = XeQMr3sns8P(htRoofSystem_0, roofFrameSlope2, double_, out double_2, out var _);
					if (string_.Length > 0 && !list3.Contains(string_))
					{
						list3.Add(string_);
					}
					if (list4.Count == list5.Count)
					{
						double num7;
						if (num5 != 0)
						{
							num7 = ((!htRoofSystem_0.Lapped) ? 0.0 : (num6 * htRoofSystem_0.LapPercent / 100.0));
						}
						else
						{
							num7 = Math.Max(0.0, htRoofSystem_0.OverhangStartMm);
						}
						double double_3;
						if (num5 + 2 == list2.Count)
						{
							double_3 = Math.Max(0.0, htRoofSystem_0.OverhangEndMm);
						}
						else
						{
							double_3 = ((!htRoofSystem_0.Lapped) ? 0.0 : (num6 * htRoofSystem_0.LapPercent / 100.0));
						}
						List<HtPart> list6 = new List<HtPart>();
						for (int num8 = 0; num8 < list4.Count; num8++)
						{
							HtPoint3 htPoint = roofFrameSlope.AH7M62Hh0iZ(list4[num8]);
							HtPoint3 htPoint2 = roofFrameSlope2.AH7M62Hh0iZ(list5[num8]);
							V3 v3_ = (V(htPoint2) - V(htPoint)).Normalize();
							HtPoint3 htPoint3_ = VZLMrhgQVhm(htPoint, v3_, 0.0 - num7);
							HtPoint3 htPoint3_2 = VZLMrhgQVhm(htPoint2, v3_, double_3);
							double double_4 = UBfMrvK8Rob(htPoint3_, htPoint3_2, roofFrameSlope.Normal);
							HtPart htPart = XPPMrBOfYYy(htSteelModel_0, htRoofSystem_0, string.Format(CultureInfo.InvariantCulture, "P{0:00}:R{1:00}", num5 + 1, num8 + 1), HtPartKind.Beam, "Purlin", "XG-M" + (num8 + 1).ToString(CultureInfo.InvariantCulture), htPoint3_, htPoint3_2, htISection, HtSectionAnchor.BottomCenter, double_4, bool_1);
							list6.Add(htPart);
							num2++;
							if (htRoofSystem_0.Cleats)
							{
								List<string> list7 = SteelModelConnectionGenerator.tHcM6sE15ZD(htSteelModel_0, htPart, new HtPoint3[2] { htPoint, htPoint2 }, list_, htRoofSystem_0.Id, hashSet_);
								htRoofSystem_0.ComponentIds.AddRange(list7);
								num4 += list7.Count;
								if (list7.Count == 0 && num8 == 0 && !list3.Contains("hàng 1 nằm ngoài kèo (trên đỉnh cột) nên chưa gắn con bọ"))
								{
									list3.Add("hàng 1 nằm ngoài kèo (trên đỉnh cột) nên chưa gắn con bọ");
								}
							}
						}
						int num9 = lHpMrZvEQF6(htRoofSystem_0, num6);
						if (num9 <= 0 || list6.Count < 2)
						{
							continue;
						}
						double num10 = Math.Max(8.0, htRoofSystem_0.SagRodDiameterMm);
						HtISection htISection_ = PartEditOperations.BroMh78v835("TG-D" + num10.ToString("0", CultureInfo.InvariantCulture), htISection.Material ?? "Q355", num10, num10, num10, num10, num10 * 0.5);
						V3 normal = roofFrameSlope.Normal;
						for (int num11 = 1; num11 <= num9; num11++)
						{
							double double_5 = (double)num11 / (double)(num9 + 1);
							for (int num12 = 0; num12 + 1 < list4.Count; num12++)
							{
								HtPoint3 htPoint3 = VZLMrhgQVhm(wN7MrG03554(roofFrameSlope.AH7M62Hh0iZ(list4[num12]), roofFrameSlope2.AH7M62Hh0iZ(list5[num12]), double_5), normal, num * 0.5);
								HtPoint3 htPoint4 = VZLMrhgQVhm(wN7MrG03554(roofFrameSlope.AH7M62Hh0iZ(list4[num12 + 1]), roofFrameSlope2.AH7M62Hh0iZ(list5[num12 + 1]), double_5), normal, num * 0.5);
								if (htPoint3.DistanceTo(htPoint4) >= 120.0)
								{
									XPPMrBOfYYy(htSteelModel_0, htRoofSystem_0, string.Format(CultureInfo.InvariantCulture, "S{0:00}:{1}:R{2:00}", num5 + 1, num11, num12 + 1), HtPartKind.Beam, "SagRod", "TG1", htPoint3, htPoint4, htISection_, HtSectionAnchor.Center, 0.0, bool_0: false);
									num3++;
								}
							}
						}
					}
					else
					{
						list3.Add("nhịp " + roofFrameSlope.Name + "-" + roofFrameSlope2.Name + " khác số hàng, bỏ qua");
					}
				}
				LastReport = string.Format(CultureInfo.InvariantCulture, "Hệ xà gồ mái {0}: {1} thanh xà gồ, {2} ty giằng, {3} con bọ{4}.", (!(htRoofSystem_0.Side == "R")) ? "trái" : "phải", num2, num3, num4, (list3.Count <= 0) ? string.Empty : (" · ⚠ " + string.Join("; ", list3)));
				return num2 + num3;
			}
			LastReport = "Khoảng trục đã chọn không chứa nhịp khung nào.";
			return 0;
		}
		LastReport = "Không tìm thấy ít nhất 2 khung kèo ở mái " + ((htRoofSystem_0.Side == "R") ? "phải" : "trái") + ".";
		return 0;
	}

	private static int rk4Mr63JYGA(HtSteelModel htSteelModel_0, HtRoofSystem htRoofSystem_0)
	{
		List<RoofFrameSlope> list = ai5MrxqZAUY(htSteelModel_0, "L");
		List<RoofFrameSlope> source = ai5MrxqZAUY(htSteelModel_0, "R");
		if (list.Count >= 2)
		{
			Range(htSteelModel_0, htRoofSystem_0, list, out var WQBJd2PT0Bb, out var cfkJdf80VPT);
			List<RoofFrameSlope> list2 = list.Where((RoofFrameSlope f) => !(f.Y < WQBJd2PT0Bb - 10.0) && f.Y <= cfkJdf80VPT + 10.0).ToList();
			if (list2.Count >= 2)
			{
				double N35JdIE7ma8 = Math.Max(300.0, htRoofSystem_0.ThroatWidthMm * 0.5);
				double num = Math.Max(200.0, htRoofSystem_0.NeckHeightMm);
				double bgIJdy3MXoe = Math.Max(0.0, htRoofSystem_0.MonitorOverhangMm);
				HtISection htISection = htRoofSystem_0.PostSection ?? PartEditOperations.BroMh78v835("CN-H150x100x5x7", "Q355", 150.0, 150.0, 100.0, 5.0, 7.0);
				HtISection htISection2 = htRoofSystem_0.MonitorRafterSection ?? PartEditOperations.BroMh78v835("KN-H150x100x5x7", "Q355", 150.0, 150.0, 100.0, 5.0, 7.0);
				HtISection htISection3 = htRoofSystem_0.Section ?? PartEditOperations.BroMh78v835("XG-C150x50x20x2.0", "Q355", 150.0, 150.0, 50.0, 2.0, 2.0);
				HtISection htISection4 = PartEditOperations.BroMh78v835("XG-C150x50x20x2.0", "Q355", 150.0, 150.0, 50.0, 2.0, 2.0);
				int num2 = 0;
				List<(double, string, double, double, double, double, double, double, double)> list3 = new List<(double, string, double, double, double, double, double, double, double)>();
				foreach (RoofFrameSlope kSRJdW4LTtO in list2)
				{
					RoofFrameSlope roofFrameSlope = source.FirstOrDefault((RoofFrameSlope x) => Math.Abs(x.Y - kSRJdW4LTtO.Y) < 50.0);
					double xSfM6S0F7B = kSRJdW4LTtO.xSfM6S0F7B1;
					double num3 = kSRJdW4LTtO.jn4M60wkK9N(xSfM6S0F7B - N35JdIE7ma8);
					double num4 = roofFrameSlope?.jn4M60wkK9N(xSfM6S0F7B + N35JdIE7ma8) ?? num3;
					double num5 = ((htRoofSystem_0.MonitorSlopePercent < 0.0) ? kSRJdW4LTtO.U3OM6yklkIa : Math.Atan(htRoofSystem_0.MonitorSlopePercent / 100.0));
					double num6 = num3 + num;
					double num7 = num4 + num;
					double item = Math.Max(num6, num7) + Math.Tan(num5) * N35JdIE7ma8;
					list3.Add((kSRJdW4LTtO.Y, kSRJdW4LTtO.Name, xSfM6S0F7B, num3, num4, num6, num7, item, num5));
				}
				List<HtPart> list4 = new List<HtPart>();
				foreach (var item2 in list3)
				{
					string text = "F" + Math.Round(item2.Item1).ToString(CultureInfo.InvariantCulture);
					double num8 = htISection2.DepthStart / Math.Cos(item2.Item9);
					XPPMrBOfYYy(htSteelModel_0, htRoofSystem_0, text + ":CL", HtPartKind.Column, "MonitorPost", "CN1", new HtPoint3(item2.Item3 - N35JdIE7ma8, item2.Item1, item2.Item4), new HtPoint3(item2.Item3 - N35JdIE7ma8, item2.Item1, item2.Item6 - num8), htISection, HtSectionAnchor.Center, 90.0, bool_0: false);
					XPPMrBOfYYy(htSteelModel_0, htRoofSystem_0, text + ":CR", HtPartKind.Column, "MonitorPost", "CN1", new HtPoint3(item2.Item3 + N35JdIE7ma8, item2.Item1, item2.Item5), new HtPoint3(item2.Item3 + N35JdIE7ma8, item2.Item1, item2.Item7 - num8), htISection, HtSectionAnchor.Center, 90.0, bool_0: false);
					num2 += 2;
					double num9 = Math.Tan(item2.Item9);
					list4.Add(XPPMrBOfYYy(htSteelModel_0, htRoofSystem_0, text + ":KL", HtPartKind.Beam, "MonitorRafter", "KN1", new HtPoint3(item2.Item3 - N35JdIE7ma8 - bgIJdy3MXoe, item2.Item1, item2.Item6 - num9 * bgIJdy3MXoe), new HtPoint3(item2.Item3, item2.Item1, item2.Item8), htISection2, HtSectionAnchor.TopCenter, 0.0, bool_0: false));
					list4.Add(XPPMrBOfYYy(htSteelModel_0, htRoofSystem_0, text + ":KR", HtPartKind.Beam, "MonitorRafter", "KN1", new HtPoint3(item2.Item3, item2.Item1, item2.Item8), new HtPoint3(item2.Item3 + N35JdIE7ma8 + bgIJdy3MXoe, item2.Item1, item2.Item7 - num9 * bgIJdy3MXoe), htISection2, HtSectionAnchor.TopCenter, 0.0, bool_0: false));
					num2 += 2;
				}
				HashSet<string> hashSet_ = new HashSet<string>(StringComparer.Ordinal);
				int num10 = Math.Max(1, Math.Min(6, htRoofSystem_0.MonitorPurlinRows));
				int num11 = Math.Max(0, Math.Min(4, htRoofSystem_0.NeckGirtRows));
				_ = htISection3.DepthStart;
				for (int num12 = 0; num12 + 1 < list3.Count; num12++)
				{
					(double, string, double, double, double, double, double, double, double) g = list3[num12];
					(double, string, double, double, double, double, double, double, double) g2 = list3[num12 + 1];
					int side;
					for (side = -1; side <= 1; side += 2)
					{
						int kdmJd8CISIv = -side;
						double num13 = (N35JdIE7ma8 + bgIJdy3MXoe) / Math.Cos(g.Item9);
						for (int num14 = 0; num14 < num10; num14++)
						{
							double ss = ((num10 != 1) ? (100.0 + (num13 - 250.0) * (double)num14 / (double)(num10 - 1)) : (num13 * 0.5));
							HtPoint3 htPoint = MqrJd0s3gFi(g, ss);
							HtPoint3 htPoint2 = MqrJd0s3gFi(g2, ss);
							HtPart htPart_ = XPPMrBOfYYy(double_0: UBfMrvK8Rob(htPoint, htPoint2, new V3((double)(-kdmJd8CISIv) * Math.Sin(g.Item9), 0.0, Math.Cos(g.Item9))), htSteelModel_0: htSteelModel_0, htRoofSystem_0: htRoofSystem_0, string_1: string.Format(CultureInfo.InvariantCulture, "XN{0:00}:{1}{2}", num12 + 1, (side >= 0) ? "R" : "L", num14 + 1), htPartKind_0: HtPartKind.Beam, string_2: "Purlin", string_3: "XG-N" + (num14 + 1).ToString(CultureInfo.InvariantCulture), htPoint3_0: htPoint, htPoint3_1: htPoint2, htISection_0: htISection3, htSectionAnchor_0: HtSectionAnchor.BottomCenter, bool_0: (side > 0) ^ htRoofSystem_0.FlipLip);
							num2++;
							if (htRoofSystem_0.Cleats)
							{
								htRoofSystem_0.ComponentIds.AddRange(SteelModelConnectionGenerator.tHcM6sE15ZD(htSteelModel_0, htPart_, new HtPoint3[2] { htPoint, htPoint2 }, list4, htRoofSystem_0.Id, hashSet_));
							}
						}
						double num15 = g.Item3 + (double)side * N35JdIE7ma8;
						double num16 = (double)side * (htISection.DepthStart * 0.5 + htISection4.DepthStart * 0.5);
						for (int num17 = 1; num17 <= num11; num17++)
						{
							double z = ((side >= 0) ? g.Item5 : g.Item4) + num * (double)num17 / (double)(num11 + 1);
							double z2 = ((side >= 0) ? g2.Item5 : g2.Item4) + num * (double)num17 / (double)(num11 + 1);
							XPPMrBOfYYy(htSteelModel_0, htRoofSystem_0, string.Format(CultureInfo.InvariantCulture, "DC{0:00}:{1}{2}", num12 + 1, (side >= 0) ? "R" : "L", num17), HtPartKind.Beam, "Girt", "DC" + num17.ToString(CultureInfo.InvariantCulture), new HtPoint3(num15 + num16, g.Item1, z), new HtPoint3(num15 + num16, g2.Item1, z2), htISection4, HtSectionAnchor.Center, 90.0, side < 0);
							num2++;
						}
						HtPoint3 MqrJd0s3gFi((double y, string name, double xR, double zbL, double zbR, double zTopL, double zTopR, double zApex, double am) tuple, double num19)
						{
							double num18 = tuple.xR + (double)side * (N35JdIE7ma8 + bgIJdy3MXoe);
							return new HtPoint3(z: ((side >= 0) ? tuple.zTopR : tuple.zTopL) - Math.Tan(tuple.am) * bgIJdy3MXoe + num19 * Math.Sin(tuple.am), x: num18 + (double)kdmJd8CISIv * num19 * Math.Cos(tuple.am), y: tuple.y);
						}
					}
				}
				LastReport = string.Format(CultureInfo.InvariantCulture, "Nóc gió: {0} khung × (2 cột + 2 kèo), họng {1:0} mm, cao cổ {2:0} mm · {3} chi tiết. Xà gồ mái chính trong {4} nhịp đã dừng ở mép họng.", list3.Count, N35JdIE7ma8 * 2.0, num, num2, list3.Count - 1);
				return num2;
			}
			LastReport = "Khoảng trục nóc gió phải chứa ít nhất 1 nhịp khung.";
			return 0;
		}
		LastReport = "Không tìm thấy khung kèo 2 mái để dựng nóc gió.";
		return 0;
	}

	static RoofPurlinGenerator()
	{
		b62MrrrP3ZX = string.Empty;
	}

	internal static bool BVfyphQuMFubM0oamudu()
	{
		return p97SAcQulTaepsTtBdQk == null;
	}
}
