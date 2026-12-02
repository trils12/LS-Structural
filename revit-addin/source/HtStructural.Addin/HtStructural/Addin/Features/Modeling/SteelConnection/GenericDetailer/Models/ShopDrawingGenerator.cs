using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;
using HtStructural.Addin.Features.Modeling.HtSteel.Core;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Drawing;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

internal static class ShopDrawingGenerator
{
	private sealed class stxEU9J7b3PHg6BrNDgB
	{
		[CompilerGenerated]
		private HtPart bUoJ7vqje94 = new HtPart();

		[CompilerGenerated]
		private PartSolid AGJJ7BiD0EN = new PartSolid();

		[CompilerGenerated]
		private double LG2J7Gx7npd;

		[CompilerGenerated]
		private double Es7J7hk0LW5;

		[CompilerGenerated]
		private double JnFJ7wrwYE6;

		[CompilerGenerated]
		private double cdqJ7QnRki7;

		[CompilerGenerated]
		private double MZKJ76IcftQ;

		[CompilerGenerated]
		private double p8oJ7r9RbWu;

		private static object ftYr66fN22njUumBqjrD;

		public HtPart Part
		{
			[CompilerGenerated]
			get
			{
				return bUoJ7vqje94;
			}
			[CompilerGenerated]
			set
			{
				bUoJ7vqje94 = value;
			}
		}

		public PartSolid LocalSolid
		{
			[CompilerGenerated]
			get
			{
				return AGJJ7BiD0EN;
			}
			[CompilerGenerated]
			set
			{
				AGJJ7BiD0EN = value;
			}
		}

		public double MinU
		{
			[CompilerGenerated]
			get
			{
				return LG2J7Gx7npd;
			}
			[CompilerGenerated]
			set
			{
				LG2J7Gx7npd = value;
			}
		}

		public double MaxU
		{
			[CompilerGenerated]
			get
			{
				return Es7J7hk0LW5;
			}
			[CompilerGenerated]
			set
			{
				Es7J7hk0LW5 = value;
			}
		}

		public double MinW
		{
			[CompilerGenerated]
			get
			{
				return JnFJ7wrwYE6;
			}
			[CompilerGenerated]
			set
			{
				JnFJ7wrwYE6 = value;
			}
		}

		public double MaxW
		{
			[CompilerGenerated]
			get
			{
				return cdqJ7QnRki7;
			}
			[CompilerGenerated]
			set
			{
				cdqJ7QnRki7 = value;
			}
		}

		public double MinD
		{
			[CompilerGenerated]
			get
			{
				return MZKJ76IcftQ;
			}
			[CompilerGenerated]
			set
			{
				MZKJ76IcftQ = value;
			}
		}

		public double MaxD
		{
			[CompilerGenerated]
			get
			{
				return p8oJ7r9RbWu;
			}
			[CompilerGenerated]
			set
			{
				p8oJ7r9RbWu = value;
			}
		}

		public double MidU => 0.5 * (MinU + MaxU);

		public double MidW => 0.5 * (MinW + MaxW);

		public double MidD => 0.5 * (MinD + MaxD);

		internal static bool bssM3YfNfNw6IpKFmotZ()
		{
			return ftYr66fN22njUumBqjrD == null;
		}
	}

	private sealed class nm4UKpJ7XYeGP52WdmTg
	{
		[CompilerGenerated]
		private V3 LO4J70TF7dC;

		[CompilerGenerated]
		private V3 HqtJ72IOkvq;

		[CompilerGenerated]
		private double c2JJ7fJWEGt;

		private static object ABwZWCfNyxX3LDveLJKl;

		public V3 CenterLocal
		{
			[CompilerGenerated]
			get
			{
				return LO4J70TF7dC;
			}
			[CompilerGenerated]
			set
			{
				LO4J70TF7dC = value;
			}
		}

		public V3 AxisLocal
		{
			[CompilerGenerated]
			get
			{
				return HqtJ72IOkvq;
			}
			[CompilerGenerated]
			set
			{
				HqtJ72IOkvq = value;
			}
		}

		public double DiameterMm
		{
			[CompilerGenerated]
			get
			{
				return c2JJ7fJWEGt;
			}
			[CompilerGenerated]
			set
			{
				c2JJ7fJWEGt = value;
			}
		}

		internal static bool xrfTLvfNSCyvFGf3gK0D()
		{
			return ABwZWCfNyxX3LDveLJKl == null;
		}
	}

	private static object cUyIWdQW3AQ4uxQrSBVU;

	public static void RrWMUEd8rC1(HtSteelModel htSteelModel_0, object object_1, List<ShopDrawingSheet> list_0)
	{
		if (htSteelModel_0 == null || list_0 == null || htSteelModel_0.Assemblies.Count == 0)
		{
			return;
		}
		List<HtAssembly> list = quLMUYLCWFR(htSteelModel_0);
		int num = 1;
		foreach (HtAssembly item in list)
		{
			string string_ = string.Format(CultureInfo.InvariantCulture, "KC-ASM-{0:00}", num);
			ShopDrawingSheet shopDrawingSheet2 = TOEMUpFSEwx(htSteelModel_0, item, list_0.Count, string_);
			if (shopDrawingSheet2 != null)
			{
				list_0.Add(shopDrawingSheet2);
				num++;
			}
		}
	}

	public static ShopDrawingSheet? ln0MU4Fcixt(HtSteelModel htSteelModel_0, HtPart htPart_0, int int_0, string? sheetNoOverride = null)
	{
		if (htSteelModel_0 == null || htPart_0 == null)
		{
			return null;
		}
		HtAssembly htAssembly = htSteelModel_0.Assemblies.FirstOrDefault((HtAssembly a) => string.Equals(a.Id, htPart_0.AssemblyId, StringComparison.Ordinal) || string.Equals(a.MainPartId, htPart_0.Id, StringComparison.Ordinal) || a.PartIds.Contains(htPart_0.Id));
		if (htAssembly == null)
		{
			htAssembly = new HtAssembly
			{
				Id = ((!string.IsNullOrWhiteSpace(htPart_0.AssemblyId)) ? htPart_0.AssemblyId : ("A:" + htPart_0.Id)),
				Mark = (string.IsNullOrWhiteSpace(htPart_0.Mark) ? "ASM-1" : htPart_0.Mark),
				MainPartId = htPart_0.Id,
				PartIds = new List<string> { htPart_0.Id }
			};
		}
		string string_ = (string.IsNullOrWhiteSpace(sheetNoOverride) ? ("KC-ASM-" + (htAssembly.Mark ?? "01")) : sheetNoOverride);
		return TOEMUpFSEwx(htSteelModel_0, htAssembly, int_0, string_);
	}

	public static void BQKMUo3afhe(HtSteelModel htSteelModel_0, object object_1, List<ShopDrawingSheet> list_0)
	{
		if (htSteelModel_0 != null && list_0 != null && htSteelModel_0.Parts.Count != 0)
		{
			ShopDrawingSheet shopDrawingSheet2 = dFyMUAAcETe(htSteelModel_0, list_0.Count, "KC-SP-01");
			if (shopDrawingSheet2 != null)
			{
				list_0.Add(shopDrawingSheet2);
			}
		}
	}

	public static ShopDrawingSheet? AxZMUkiQjEX(HtSteelModel htSteelModel_0, HtPart htPart_0, int int_0, string? sheetNoOverride = null)
	{
		if (htSteelModel_0 == null || htPart_0 == null)
		{
			return null;
		}
		string text = (string.IsNullOrWhiteSpace(htPart_0.Mark) ? "PL-1" : htPart_0.Mark);
		string string_ = ((!string.IsNullOrWhiteSpace(sheetNoOverride)) ? sheetNoOverride : ("KC-SP-" + text));
		return dFyMUAAcETe(htSteelModel_0, int_0, string_, htPart_0);
	}

	private static ShopDrawingSheet? dFyMUAAcETe(HtSteelModel htSteelModel_0, int int_0, string string_0, HtPart? focusPart = null)
	{
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		SteelModelConnectionGenerator.EyJMQRKpmo6(htSteelModel_0);
		List<HtPart> list = htSteelModel_0.Parts.Where((HtPart p) => p.Kind == HtPartKind.Plate && !string.Equals(p.Role, "Weld", StringComparison.OrdinalIgnoreCase)).ToList();
		if (list.Count == 0 && focusPart != null)
		{
			list.Add(focusPart);
		}
		List<IGrouping<string, HtPart>> list2;
		CultureInfo invariantCulture;
		string mark;
		object obj;
		string text;
		if (list.Count != 0)
		{
			list2 = (from g in list.GroupBy((HtPart p) =>
				{
					if (!string.IsNullOrWhiteSpace(p.Mark))
					{
						return p.Mark;
					}
					HtISection? section2 = p.Section;
					object obj3;
					if (section2 != null)
					{
						obj3 = section2.Name;
						if (obj3 != null)
						{
							goto IL_001e;
						}
					}
					else
					{
						obj3 = null;
					}
					obj3 = "PL";
					goto IL_001e;
					IL_001e:
					return (string)obj3;
				})
				orderby (focusPart != null && string.Equals(g.Key, focusPart.Mark, StringComparison.OrdinalIgnoreCase)) ? 1 : 0 descending
				select g).ThenBy((IGrouping<string, HtPart> g) => g.Key, StringComparer.OrdinalIgnoreCase).Take(6).ToList();
			if (focusPart != null)
			{
				invariantCulture = CultureInfo.InvariantCulture;
				mark = focusPart.Mark;
				HtISection? section = focusPart.Section;
				if (section != null)
				{
					obj = section.Name;
					if (obj != null)
					{
						goto IL_00ea;
					}
				}
				else
				{
					obj = null;
				}
				obj = "PL";
				goto IL_00ea;
			}
			text = "BẢN VẼ TÁCH PHÔI BẢN MÃ & SƯỜN TĂNG CỨNG ĐIỂN HÌNH [W - SINGLE PART] (TL 1:10)";
			goto IL_00ef;
		}
		return null;
		IL_0516:
		ShopDrawingSheet shopDrawingSheet2;
		object obj2;
		shopDrawingSheet2.Mark = (string)obj2;
		shopDrawingSheet2.Quantity = list.Count;
		shopDrawingSheet2.ScaleText = "1:10";
		shopDrawingSheet2.ViewName = "HT_SP_" + string_0.Replace('-', '_');
		DrawingSheetPage drawingSheetPage;
		shopDrawingSheet2.Page = drawingSheetPage;
		shopDrawingSheet2.RelatedPartIds = list.Select((HtPart p) => p.Id).ToList();
		return shopDrawingSheet2;
		IL_00ea:
		text = string.Format(invariantCulture, "BẢN VẼ TÁCH PHÔI CHI TIẾT [{0}] ({1}) — CNC / KHOAN LỖ", mark, obj);
		goto IL_00ef;
		IL_00ef:
		string text2 = text;
		drawingSheetPage = knoML3MNh8A(int_0, 100.0, string_0, text2, "1:10", htSteelModel_0.Name);
		DrawingScene scene = drawingSheetPage.Scene;
		double num = 2200.0;
		double num2 = 7900.0;
		double num3 = 12200.0;
		double num4 = 350.0;
		for (int num5 = 0; num5 < list2.Count; num5++)
		{
			IGrouping<string, HtPart> source = list2[num5];
			HtPart htPart = source.First();
			int int_1 = source.Count();
			int num6 = num5 % 3;
			int num7 = num5 / 3;
			double num8 = num + (double)num6 * (num2 + num4);
			double num9 = ((num7 != 0) ? 2800.0 : 15800.0);
			RHZMLBkSvZh(scene, num8, num9, num2, num3, "HT_net manh");
			dbfMUFYfymU(drawingSheetPage, scene, 100.0, htPart, int_1, num8, num9, num2, num3);
			drawingSheetPage.Placements.Add(new SheetViewPlacement
			{
				JiVT3QQGQI8 = num5,
				uJWT3XIls78 = new DrawingViewDef
				{
					Name = "PHÔI [" + (htPart.Mark ?? "PL") + "]",
					Kind = DrawingViewKind.Front,
					Scale = 10,
					ShowDims = true,
					ShowTags = true
				},
				SufT30BaJOO = num8,
				ugcT32IDRCI = num9,
				K = 10.0,
				Width = num2,
				Height = num3,
				lfqT36P49bV = "SP_BOX_" + num5,
				x5IT3yhYw7K = new Rect(num8, num9, num2, num3)
			});
		}
		double num10 = 27000.0;
		double[] array = new double[7] { 1000.0, 2400.0, 4200.0, 1600.0, 1600.0, 1200.0, 2000.0 };
		string[] array2 = new string[7] { "STT", "Mã Phôi", "Quy cách Phôi", "Mác", "Số lỗ", "SL", "Tổng KL" };
		double num11 = array.Sum();
		double num12 = 600.0;
		RHZMLBkSvZh(scene, num10, 27310.0, num11, 690.0, "HT_net thay");
		AddText(scene, num10 + num11 * 0.5, 27652.0, "BẢNG THỐNG KÊ TÁCH PHÔI BẢN MÃ & SƯỜN (SINGLE-PART BOM)", 165.0, "HT_Name", "CENTER", bold: true);
		double num13 = 27310.0;
		RHZMLBkSvZh(scene, num10, 26710.0, num11, num12, "HT_net thay");
		double num14 = num10;
		for (int num15 = 0; num15 < array2.Length; num15++)
		{
			if (num15 > 0)
			{
				AddLine(scene, num14, num13, num14, num13 - num12, "HT_net manh");
			}
			AddText(scene, num14 + array[num15] * 0.5, num13 - num12 * 0.5, array2[num15], 142.0, "HT_text", "CENTER", bold: true);
			num14 += array[num15];
		}
		num13 -= num12;
		var list3 = list.GroupBy((HtPart p) =>
		{
			string mark2 = ((!string.IsNullOrWhiteSpace(p.Mark)) ? p.Mark : "PL");
			HtISection? section2 = p.Section;
			object obj3;
			if (section2 != null)
			{
				obj3 = section2.Name;
				if (obj3 != null)
				{
					goto IL_0024;
				}
			}
			else
			{
				obj3 = null;
			}
			obj3 = "PL";
			goto IL_0024;
			IL_0024:
			HtISection? section3 = p.Section;
			object obj4;
			if (section3 != null)
			{
				obj4 = section3.Material;
				if (obj4 != null)
				{
					goto IL_0035;
				}
			}
			else
			{
				obj4 = null;
			}
			obj4 = "Q355B";
			goto IL_0035;
			IL_0035:
			return new
			{
				Mark = mark2,
				Profile = (string)obj3,
				Mat = (string)obj4,
				HoleCount = (p.Holes?.Count ?? 0)
			};
		}).OrderBy(g => g.Key.Mark, StringComparer.OrdinalIgnoreCase).Take(16)
			.ToList();
		int num16 = 0;
		double num17 = 0.0;
		foreach (var item in list3)
		{
			num16++;
			int num18 = item.Count();
			double num19 = item.Sum((HtPart x) => x.WeightKg);
			num17 += num19;
			string[] array3 = new string[7]
			{
				num16.ToString(CultureInfo.InvariantCulture),
				item.Key.Mark,
				item.Key.Profile,
				item.Key.Mat,
				(item.Key.HoleCount <= 0) ? "-" : item.Key.HoleCount.ToString(CultureInfo.InvariantCulture),
				num18.ToString(CultureInfo.InvariantCulture),
				num19.ToString("0.1", CultureInfo.InvariantCulture)
			};
			RHZMLBkSvZh(scene, num10, num13 - num12, num11, num12, "HT_net manh");
			num14 = num10;
			for (int num20 = 0; num20 < array3.Length; num20++)
			{
				if (num20 > 0)
				{
					AddLine(scene, num14, num13, num14, num13 - num12, "HT_net manh");
				}
				AddText(scene, num14 + array[num20] * 0.5, num13 - num12 * 0.5, array3[num20], 135.0, "HT_text");
				num14 += array[num20];
			}
			num13 -= num12;
		}
		RHZMLBkSvZh(scene, num10, num13 - num12 * 1.1, num11, num12 * 1.1, "HT_net thay");
		AddText(scene, num10 + num11 * 0.5, num13 - num12 * 0.55, string.Format(CultureInfo.InvariantCulture, "TỔNG KHỐI LƯỢNG PHÔI BẢN MÃ & SƯỜN: {0:N1} kg", num17), 150.0, "HT_Name", "CENTER", bold: true);
		zwnMLZGYb7s(drawingSheetPage);
		shopDrawingSheet2 = new ShopDrawingSheet
		{
			Index = int_0,
			SheetNumber = string_0,
			SheetTitle = text2,
			DrawingCategory = "W"
		};
		HtPart? htPart2 = focusPart;
		if (htPart2 == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = htPart2.Mark;
			if (obj2 != null)
			{
				goto IL_0516;
			}
		}
		obj2 = "PL-ALL";
		goto IL_0516;
	}

	private static void dbfMUFYfymU(DrawingSheetPage x5AtIPT3SQekUNVf6eF3_0, DrawingScene drawingScene_0, double double_0, HtPart htPart_0, int int_0, double double_1, double double_2, double double_3, double double_4)
	{
		//IL_07ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0800: Unknown result type (might be due to invalid IL or missing references)
		//IL_0805: Unknown result type (might be due to invalid IL or missing references)
		//IL_082d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0832: Unknown result type (might be due to invalid IL or missing references)
		//IL_085a: Unknown result type (might be due to invalid IL or missing references)
		//IL_085f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0887: Unknown result type (might be due to invalid IL or missing references)
		//IL_088c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		double num = Math.Max(80.0, htPart_0.Section?.TopFlangeWidthStart ?? 200.0);
		double num2 = Math.Max(100.0, (!(htPart_0.LengthMm <= 20.0)) ? htPart_0.LengthMm : (htPart_0.Section?.DepthStart ?? 300.0));
		double num3 = Math.Max(6.0, htPart_0.Section?.WebThickness ?? 12.0);
		bool flag = htPart_0.Mark != null && htPart_0.Mark.StartsWith("ST", StringComparison.OrdinalIgnoreCase);
		double num4 = Math.Min((double_3 - 28.0 * double_0) / num, (double_4 - 38.0 * double_0) / num2);
		double num5 = double_1 + double_3 * 0.52;
		double num6 = double_2 + double_4 * 0.54;
		double num7 = num * num4;
		double num8 = num2 * num4;
		if (!flag)
		{
			RHZMLBkSvZh(drawingScene_0, num5 - num7 * 0.5, num6 - num8 * 0.5, num7, num8, "HT_net thay");
			ov7MLPpBBqx(x5AtIPT3SQekUNVf6eF3_0, 0, htPart_0, new Point[4]
			{
				new Point(num5 - num7 * 0.5, num6 - num8 * 0.5),
				new Point(num5 + num7 * 0.5, num6 - num8 * 0.5),
				new Point(num5 + num7 * 0.5, num6 + num8 * 0.5),
				new Point(num5 - num7 * 0.5, num6 + num8 * 0.5)
			});
		}
		else
		{
			double num9 = Math.Min(num7, num8) * 0.18;
			Point[] ilist_ = new Point[6]
			{
				new Point(num5 - num7 * 0.5 + num9, num6 - num8 * 0.5),
				new Point(num5 + num7 * 0.5, num6 - num8 * 0.5),
				new Point(num5 + num7 * 0.5, num6 + num8 * 0.5),
				new Point(num5 - num7 * 0.5 + num9, num6 + num8 * 0.5),
				new Point(num5 - num7 * 0.5, num6 + num8 * 0.5 - num9),
				new Point(num5 - num7 * 0.5, num6 - num8 * 0.5 + num9)
			};
			HNvMLGQMZDs(drawingScene_0, ilist_, bool_0: true, "HT_net thay");
			ov7MLPpBBqx(x5AtIPT3SQekUNVf6eF3_0, 0, htPart_0, ilist_);
		}
		AddLine(drawingScene_0, num5 - num7 * 0.58, num6, num5 + num7 * 0.58, num6, "HT_grid", "CENTER");
		AddLine(drawingScene_0, num5, num6 - num8 * 0.58, num5, num6 + num8 * 0.58, "HT_grid", "CENTER");
		if (flag)
		{
			GJAMLh7khoS(drawingScene_0, num5 - num7 * 0.5, num6 + num8 * 0.5, num5 + num7 * 0.5, num6 + num8 * 0.5, num6 + num8 * 0.5 + 4.2 * double_0, num.ToString("0", CultureInfo.InvariantCulture), "H", 1.0 / num4);
			GJAMLh7khoS(drawingScene_0, num5 - num7 * 0.5, num6 - num8 * 0.5, num5 - num7 * 0.5, num6 + num8 * 0.5, num5 - num7 * 0.5 - 5.5 * double_0, num2.ToString("0", CultureInfo.InvariantCulture), "V", 1.0 / num4);
		}
		else
		{
			double num10 = 22.0;
			if (htPart_0.Holes == null || htPart_0.Holes.Count <= 0)
			{
				if (!(num > 150.0))
				{
					num10 = 14.0;
				}
			}
			else
			{
				num10 = htPart_0.Holes[0].DiameterMm;
			}
			double num11 = Math.Max(1.1 * double_0, num10 * 0.5 * num4);
			double num12 = Math.Max(30.0, Math.Round(num * 0.22 / 5.0) * 5.0);
			double num13 = Math.Max(40.0, num - 2.0 * num12);
			int num14 = ((!(num2 < 380.0)) ? 3 : 2);
			double num15 = Math.Max(35.0, Math.Round(num2 * 0.18 / 5.0) * 5.0);
			double num16 = ((num14 <= 1) ? 0.0 : (Math.Round((num2 - 2.0 * num15) / (double)(num14 - 1) / 5.0) * 5.0));
			double[] array = new double[2]
			{
				(0.0 - num13) * 0.5,
				num13 * 0.5
			};
			List<double> list = new List<double>();
			for (int i = 0; i < num14; i++)
			{
				list.Add(-0.5 * (double)(num14 - 1) * num16 + (double)i * num16);
			}
			double[] array2 = array;
			foreach (double num17 in array2)
			{
				foreach (double item in list)
				{
					double num18 = num5 + num17 * num4;
					double num19 = num6 + item * num4;
					AddCircle(drawingScene_0, num18, num19, num11, "HT_net thay", "", "SOLID", symbol: true);
					AddLine(drawingScene_0, num18 - num11 * 1.45, num19, num18 + num11 * 1.45, num19, "HT_grid", "CENTER");
					AddLine(drawingScene_0, num18, num19 - num11 * 1.45, num18, num19 + num11 * 1.45, "HT_grid", "CENTER");
				}
			}
			double num20 = num5 - num7 * 0.5;
			double double_5 = num5 + num7 * 0.5;
			double num21 = num5 - num13 * 0.5 * num4;
			double num22 = num5 + num13 * 0.5 * num4;
			double num23 = num6 - num8 * 0.5;
			double double_6 = num6 + num8 * 0.5;
			GJAMLh7khoS(drawingScene_0, num20, num23, num21, num23, num23 - 4.2 * double_0, num12.ToString("0", CultureInfo.InvariantCulture), "H", 1.0 / num4);
			GJAMLh7khoS(drawingScene_0, num21, num23, num22, num23, num23 - 4.2 * double_0, num13.ToString("0", CultureInfo.InvariantCulture), "H", 1.0 / num4);
			GJAMLh7khoS(drawingScene_0, num22, num23, double_5, num23, num23 - 4.2 * double_0, num12.ToString("0", CultureInfo.InvariantCulture), "H", 1.0 / num4);
			GJAMLh7khoS(drawingScene_0, num20, num23, double_5, num23, num23 - 9.4 * double_0, num.ToString("0", CultureInfo.InvariantCulture), "H", 1.0 / num4);
			double num24 = num6 + list[0] * num4;
			double num25 = num6 + list[list.Count - 1] * num4;
			GJAMLh7khoS(drawingScene_0, num20, num23, num20, num24, num20 - 4.2 * double_0, num15.ToString("0", CultureInfo.InvariantCulture), "V", 1.0 / num4);
			if (list.Count > 1 && !(Math.Abs(num25 - num24) <= 1.0))
			{
				GJAMLh7khoS(drawingScene_0, num20, num24, num20, num25, num20 - 4.2 * double_0, (num2 - 2.0 * num15).ToString("0", CultureInfo.InvariantCulture), "V", 1.0 / num4);
			}
			GJAMLh7khoS(drawingScene_0, num20, num25, num20, double_6, num20 - 4.2 * double_0, num15.ToString("0", CultureInfo.InvariantCulture), "V", 1.0 / num4);
			GJAMLh7khoS(drawingScene_0, num20, num23, num20, double_6, num20 - 9.4 * double_0, num2.ToString("0", CultureInfo.InvariantCulture), "V", 1.0 / num4);
		}
		AddText(drawingScene_0, double_1 + double_3 * 0.5, double_2 + double_4 - 4.5 * double_0, string.Format(CultureInfo.InvariantCulture, "PHÔI [{0}] — PL{1:0}x{2:0}x{3:0} ({4} CÁI)", htPart_0.Mark ?? "PL", num3, num, num2, int_0), 1.48 * double_0, "HT_Name", "CENTER", bold: true);
		double x = double_1 + double_3 * 0.5;
		double y = double_2 + 3.2 * double_0;
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		HtISection? section = htPart_0.Section;
		object obj;
		if (section != null)
		{
			obj = section.Material;
			if (obj != null)
			{
				goto IL_0b3f;
			}
		}
		else
		{
			obj = null;
		}
		obj = "Q355B";
		goto IL_0b3f;
		IL_0b3f:
		AddText(drawingScene_0, x, y, string.Format(invariantCulture, "Vật liệu: {0} · KL: {1:0.1} kg/cái", obj, htPart_0.WeightKg), 1.28 * double_0, "HT_text");
	}

	private static List<HtAssembly> quLMUYLCWFR(HtSteelModel htSteelModel_0)
	{
		List<HtAssembly> list = new List<HtAssembly>();
		HashSet<string> nrHJ7SDNv92 = new HashSet<string>(StringComparer.Ordinal);
		Func<HtPart, bool>[] array = new Func<HtPart, bool>[4]
		{
			(HtPart mp) => (mp.Mark != null && (mp.Mark.StartsWith("CT", StringComparison.OrdinalIgnoreCase) || mp.Mark.StartsWith("C-", StringComparison.OrdinalIgnoreCase))) || string.Equals(mp.Role, "Column", StringComparison.OrdinalIgnoreCase),
			(HtPart mp) =>
			{
				if (mp.Mark == null)
				{
					return false;
				}
				return mp.Mark.StartsWith("K1", StringComparison.OrdinalIgnoreCase) || mp.Mark.StartsWith("R1", StringComparison.OrdinalIgnoreCase);
			},
			(HtPart mp) =>
			{
				if (mp.Mark == null)
				{
					return false;
				}
				return mp.Mark.StartsWith("K2", StringComparison.OrdinalIgnoreCase) || mp.Mark.StartsWith("R2", StringComparison.OrdinalIgnoreCase);
			},
			(HtPart mp) => (mp.Mark != null && (mp.Mark.StartsWith("CDH", StringComparison.OrdinalIgnoreCase) || mp.Mark.StartsWith("GC", StringComparison.OrdinalIgnoreCase))) || string.Equals(mp.Role, "GableColumn", StringComparison.OrdinalIgnoreCase)
		};
		foreach (Func<HtPart, bool> d4jJ7uVji87 in array)
		{
			HtAssembly htAssembly = (from a in htSteelModel_0.Assemblies.Where((HtAssembly a) => !nrHJ7SDNv92.Contains(a.Id)).Where((HtAssembly a) =>
				{
					HtPart htPart = htSteelModel_0.FindPart(a.MainPartId);
					return htPart != null && d4jJ7uVji87(htPart);
				})
				orderby SEKMUdlqaUy(htSteelModel_0, a) descending
				select a).FirstOrDefault();
			if (htAssembly != null && nrHJ7SDNv92.Add(htAssembly.Id))
			{
				list.Add(htAssembly);
			}
		}
		if (list.Count == 0 && htSteelModel_0.Assemblies.Count > 0)
		{
			list.Add(htSteelModel_0.Assemblies[0]);
		}
		return list;
	}

	private static int SEKMUdlqaUy(HtSteelModel htSteelModel_0, HtAssembly htAssembly_0)
	{
		return Enumerable.Count(htSteelModel_0.Parts, (HtPart p) =>
		{
			if (p.Kind == HtPartKind.BoltGroup)
			{
				return false;
			}
			return string.Equals(p.AssemblyId, htAssembly_0.Id, StringComparison.Ordinal) || htAssembly_0.PartIds.Contains(p.Id);
		});
	}

	public static ShopDrawingSheet? TOEMUpFSEwx(HtSteelModel htSteelModel_0, HtAssembly htAssembly_0, int int_0, string string_0)
	{
		HtPart p2bJ7oIqBRL = htSteelModel_0.FindPart(htAssembly_0.MainPartId);
		if (p2bJ7oIqBRL == null)
		{
			p2bJ7oIqBRL = htSteelModel_0.Parts.FirstOrDefault((HtPart p) =>
			{
				if (p.Kind != HtPartKind.Column && p.Kind != HtPartKind.Beam)
				{
					return false;
				}
				return string.Equals(p.AssemblyId, htAssembly_0.Id, StringComparison.Ordinal) || htAssembly_0.PartIds.Contains(p.Id);
			});
		}
		if (p2bJ7oIqBRL == null)
		{
			return null;
		}
		SteelModelConnectionGenerator.EyJMQRKpmo6(htSteelModel_0);
		HashSet<string> oBUJ74nS15h = new HashSet<string>(htAssembly_0.PartIds, StringComparer.Ordinal);
		oBUJ74nS15h.Add(p2bJ7oIqBRL.Id);
		foreach (HtPart part in htSteelModel_0.Parts)
		{
			if (part.Kind != HtPartKind.BoltGroup && string.Equals(part.AssemblyId, htAssembly_0.Id, StringComparison.Ordinal))
			{
				oBUJ74nS15h.Add(part.Id);
			}
		}
		List<HtPart> list = htSteelModel_0.Parts.Where((HtPart p) => oBUJ74nS15h.Contains(p.Id) && p.Kind != HtPartKind.BoltGroup).ToList();
		GZeMUtt4O1a(p2bJ7oIqBRL, out var v3_, out var v3_2, out var v3_3, out var v3_4);
		PartSolid partSolid;
		try
		{
			partSolid = HtPartSolidBuilder.RUOMwCVryiR(p2bJ7oIqBRL, bool_0: false);
		}
		catch
		{
			return null;
		}
		if (partSolid.Faces.Count == 0)
		{
			return null;
		}
		PartSolid localSolid = DchMUzqJZfH(partSolid, v3_, v3_2, v3_3, v3_4, p2bJ7oIqBRL.Id, p2bJ7oIqBRL.Mark, out var double_, out var double_2, out var double_3, out var double_4, out var double_5, out var double_6);
		List<stxEU9J7b3PHg6BrNDgB> list2 = new List<stxEU9J7b3PHg6BrNDgB>
		{
			new stxEU9J7b3PHg6BrNDgB
			{
				Part = p2bJ7oIqBRL,
				LocalSolid = localSolid,
				MinU = double_,
				MaxU = double_2,
				MinW = double_3,
				MaxW = double_4,
				MinD = double_5,
				MaxD = double_6
			}
		};
		double num = double_;
		double num2 = double_2;
		double num3 = double_3;
		double num4 = double_4;
		double num5 = double_5;
		double num6 = double_6;
		foreach (HtPart item in list)
		{
			if (string.Equals(item.Id, p2bJ7oIqBRL.Id, StringComparison.Ordinal))
			{
				continue;
			}
			PartSolid partSolid2;
			try
			{
				partSolid2 = HtPartSolidBuilder.RUOMwCVryiR(item, bool_0: false);
			}
			catch
			{
				continue;
			}
			if (partSolid2.Faces.Count == 0)
			{
				continue;
			}
			PartSolid localSolid2 = DchMUzqJZfH(partSolid2, v3_, v3_2, v3_3, v3_4, item.Id, item.Mark, out var double_7, out var double_8, out var double_9, out var double_10, out var double_11, out var double_12);
			double num7 = 0.5 * (double_7 + double_8);
			if (!(double_7 < double_ - 45.0) && !(double_8 > double_2 + 45.0) && (!WQHMLmoLsQP(item) || (!(num7 < double_ + 140.0) && !(num7 > double_2 - 140.0))))
			{
				list2.Add(new stxEU9J7b3PHg6BrNDgB
				{
					Part = item,
					LocalSolid = localSolid2,
					MinU = double_7,
					MaxU = double_8,
					MinW = double_9,
					MaxW = double_10,
					MinD = double_11,
					MaxD = double_12
				});
				if (!(double_7 >= num))
				{
					num = double_7;
				}
				if (!(double_8 <= num2))
				{
					num2 = double_8;
				}
				if (!(double_9 >= num3))
				{
					num3 = double_9;
				}
				if (!(double_10 <= num4))
				{
					num4 = double_10;
				}
				if (!(double_11 >= num5))
				{
					num5 = double_11;
				}
				if (double_12 > num6)
				{
					num6 = double_12;
				}
			}
		}
		if (list2.Count == 0)
		{
			return null;
		}
		double num8 = 0.0 - num;
		double num9 = Math.Max(200.0, num2 - num);
		double double_13 = Math.Max(100.0, num4 - num3);
		double double_14 = Math.Max(120.0, num6 - num5);
		List<stxEU9J7b3PHg6BrNDgB> list3 = new List<stxEU9J7b3PHg6BrNDgB>(list2.Count);
		foreach (stxEU9J7b3PHg6BrNDgB item2 in list2)
		{
			PartSolid localSolid3 = G44MLVInl62(item2.LocalSolid, num8);
			list3.Add(new stxEU9J7b3PHg6BrNDgB
			{
				Part = item2.Part,
				LocalSolid = localSolid3,
				MinU = item2.MinU + num8,
				MaxU = item2.MaxU + num8,
				MinW = item2.MinW,
				MaxW = item2.MaxW,
				MinD = item2.MinD,
				MaxD = item2.MaxD
			});
		}
		List<HtPart> list4 = list3.Select((stxEU9J7b3PHg6BrNDgB x) => x.Part).ToList();
		List<nm4UKpJ7XYeGP52WdmTg> list_ = oNMMLndJkDD(list4, v3_, v3_2, v3_3, v3_4, num8);
		stxEU9J7b3PHg6BrNDgB stxEU9J7b3PHg6BrNDgB2 = list3.FirstOrDefault((stxEU9J7b3PHg6BrNDgB x) => string.Equals(x.Part.Id, p2bJ7oIqBRL.Id, StringComparison.Ordinal)) ?? list3[0];
		string H65J7kmjQGB = HBhMLcDyf73(p2bJ7oIqBRL.Mark);
		int num10 = Math.Max(1, Enumerable.Count(htSteelModel_0.Assemblies, (HtAssembly a) =>
		{
			HtPart htPart = htSteelModel_0.FindPart(a.MainPartId);
			return htPart != null && string.Equals(HBhMLcDyf73(htPart.Mark), H65J7kmjQGB, StringComparison.OrdinalIgnoreCase) && Math.Abs(htPart.LengthMm - p2bJ7oIqBRL.LengthMm) <= 50.0;
		}));
		string text = qMhMLTMpMoe(p2bJ7oIqBRL);
		string text2 = string.Format(CultureInfo.InvariantCulture, "BẢN VẼ CHẾ TẠO TỔ HỢP {0} [{1}] ({2} BỘ) — L={3:0}mm", text, p2bJ7oIqBRL.Mark, num10, num9);
		DrawingSheetPage drawingSheetPage = knoML3MNh8A(int_0, 100.0, string_0, text2, "1:25 / 1:15", htSteelModel_0.Name);
		DrawingScene scene = drawingSheetPage.Scene;
		hEkMLsqq9Ry(drawingSheetPage, scene, 100.0, p2bJ7oIqBRL, stxEU9J7b3PHg6BrNDgB2, list3, list_, num9, double_13, double_14, num3, num4, num5, num6, out var double_15);
		I0mMLHy3Gss(drawingSheetPage, scene, 100.0, p2bJ7oIqBRL, stxEU9J7b3PHg6BrNDgB2, list3, list_, num9, double_15);
		QZuMLCaAiFf(drawingSheetPage, scene, 100.0, p2bJ7oIqBRL, stxEU9J7b3PHg6BrNDgB2, list3, list_, num9, double_15);
		upVMLiWYmLs(scene, 100.0, list3, list_, num9, double_13, double_14, num3, num4, num5, num6);
		leAMLe6klyg(scene, 100.0, p2bJ7oIqBRL, list4, num10, num9);
		zwnMLZGYb7s(drawingSheetPage);
		return new ShopDrawingSheet
		{
			Index = int_0,
			SheetNumber = string_0,
			SheetTitle = text2,
			DrawingCategory = "A",
			Mark = (p2bJ7oIqBRL.Mark ?? "ASM"),
			Quantity = num10,
			ScaleText = "1:25 / 1:15",
			ViewName = "HT_ASM_" + string_0.Replace('-', '_') + "_" + (p2bJ7oIqBRL.Mark ?? "ASM"),
			Page = drawingSheetPage,
			RelatedPartIds = list4.Select((HtPart p) => p.Id).ToList()
		};
	}

	private static void GZeMUtt4O1a(HtPart htPart_0, out V3 v3_0, out V3 v3_1, out V3 v3_2, out V3 v3_3)
	{
		PartAxisFrame partAxisFrame = PartAxisFrame.Create(htPart_0);
		V3 v = new V3(htPart_0.Start.X, htPart_0.Start.Y, htPart_0.Start.Z);
		V3 v2 = new V3(htPart_0.End.X, htPart_0.End.Y, htPart_0.End.Z);
		if (htPart_0.Kind != HtPartKind.Column)
		{
			v3_0 = v;
			v3_1 = partAxisFrame.Axis;
			v3_2 = partAxisFrame.Width;
			v3_3 = partAxisFrame.Depth;
			if (!(v3_3.Z >= 0.0))
			{
				v3_3 = -v3_3;
				v3_2 = -v3_2;
			}
			return;
		}
		bool flag = v.Z <= v2.Z;
		v3_0 = ((!flag) ? v2 : v);
		V3 v3 = ((!flag) ? v : v2);
		v3_1 = (((v3 - v3_0).Length <= 1.0) ? V3.UnitZ : (v3 - v3_0).Normalize());
		v3_3 = partAxisFrame.Depth;
		if (!(htPart_0.Start.X >= 10000.0) && v3_3.X > 0.0)
		{
			v3_3 = -v3_3;
		}
		else if (htPart_0.Start.X > 10000.0 && v3_3.X < 0.0)
		{
			v3_3 = -v3_3;
		}
		v3_2 = V3.Cross(v3_3, v3_1).Normalize();
		if (v3_2.Length < 0.5)
		{
			v3_2 = partAxisFrame.Width;
		}
		v3_3 = V3.Cross(v3_1, v3_2).Normalize();
	}

	private static PartSolid DchMUzqJZfH(PartSolid partSolid_0, V3 v3_0, V3 v3_1, V3 v3_2, V3 v3_3, string string_0, string? mark, out double double_0, out double double_1, out double double_2, out double double_3, out double double_4, out double double_5)
	{
		double num = double.MaxValue;
		double_4 = double.MaxValue;
		double num2 = num;
		num = double.MaxValue;
		double_2 = num2;
		double_0 = num;
		num = double.MinValue;
		double_5 = double.MinValue;
		double num3 = num;
		num = double.MinValue;
		double_3 = num3;
		double_1 = num;
		PartSolid partSolid = new PartSolid
		{
			PartId = string_0,
			Kind = PartKind.Plate,
			Tag = (mark ?? string.Empty)
		};
		for (int i = 0; i < partSolid_0.Faces.Count; i++)
		{
			SolidFace solidFace2 = partSolid_0.Faces[i];
			int int_ = ((i < partSolid_0.SmoothGroups.Count) ? partSolid_0.SmoothGroups[i] : 0);
			List<V3> list = new List<V3>(solidFace2.Vertices.Count);
			for (int j = 0; j < solidFace2.Vertices.Count; j++)
			{
				V3 a = solidFace2.Vertices[j] - v3_0;
				double num4 = V3.Dot(a, v3_1);
				double num5 = V3.Dot(a, v3_2);
				double num6 = V3.Dot(a, v3_3);
				if (!(num4 >= double_0))
				{
					double_0 = num4;
				}
				if (!(num4 <= double_1))
				{
					double_1 = num4;
				}
				if (!(num5 >= double_2))
				{
					double_2 = num5;
				}
				if (!(num5 <= double_3))
				{
					double_3 = num5;
				}
				if (!(num6 >= double_4))
				{
					double_4 = num6;
				}
				if (!(num6 <= double_5))
				{
					double_5 = num6;
				}
				list.Add(new V3(num4, num5, num6));
			}
			partSolid.vMZTJ2S4Chp(list, int_);
		}
		return partSolid;
	}

	private static PartSolid G44MLVInl62(PartSolid partSolid_0, double double_0)
	{
		PartSolid partSolid = new PartSolid
		{
			PartId = partSolid_0.PartId,
			Kind = partSolid_0.Kind,
			Tag = partSolid_0.Tag
		};
		for (int i = 0; i < partSolid_0.Faces.Count; i++)
		{
			SolidFace solidFace2 = partSolid_0.Faces[i];
			int int_ = ((i < partSolid_0.SmoothGroups.Count) ? partSolid_0.SmoothGroups[i] : 0);
			List<V3> list = new List<V3>(solidFace2.Vertices.Count);
			for (int j = 0; j < solidFace2.Vertices.Count; j++)
			{
				V3 v = solidFace2.Vertices[j];
				list.Add(new V3(v.X + double_0, v.Y, v.Z));
			}
			partSolid.vMZTJ2S4Chp(list, int_);
		}
		return partSolid;
	}

	private static List<nm4UKpJ7XYeGP52WdmTg> oNMMLndJkDD(List<HtPart> list_0, V3 v3_0, V3 v3_1, V3 v3_2, V3 v3_3, double double_0)
	{
		List<nm4UKpJ7XYeGP52WdmTg> list = new List<nm4UKpJ7XYeGP52WdmTg>();
		List<HtPart> list2 = list_0.Where((HtPart p) => p.Kind == HtPartKind.Plate).ToList();
		foreach (HtPart item in (IEnumerable<HtPart>)((list2.Count <= 0) ? list_0 : list2))
		{
			if (item.Holes == null || item.Holes.Count == 0)
			{
				continue;
			}
			foreach (HtHole3D hole in item.Holes)
			{
				V3 a = new V3(hole.Center.X, hole.Center.Y, hole.Center.Z) - v3_0;
				V3 v = new V3(hole.Axis.X, hole.Axis.Y, hole.Axis.Z);
				if (!(v.Length < 0.0001))
				{
					v = v.Normalize();
					V3 yItJ7FkFSVt = new V3(V3.Dot(a, v3_1) + double_0, V3.Dot(a, v3_2), V3.Dot(a, v3_3));
					V3 axisLocal = new V3(V3.Dot(v, v3_1), V3.Dot(v, v3_2), V3.Dot(v, v3_3)).Normalize();
					if (!list.Any((nm4UKpJ7XYeGP52WdmTg ex) => (ex.CenterLocal - yItJ7FkFSVt).Length < 8.0))
					{
						list.Add(new nm4UKpJ7XYeGP52WdmTg
						{
							CenterLocal = yItJ7FkFSVt,
							AxisLocal = axisLocal,
							DiameterMm = Math.Max(12.0, hole.DiameterMm)
						});
					}
				}
			}
		}
		return list;
	}

	private static void hEkMLsqq9Ry(DrawingSheetPage x5AtIPT3SQekUNVf6eF3_0, DrawingScene drawingScene_0, double double_0, HtPart htPart_0, stxEU9J7b3PHg6BrNDgB stxEU9J7b3PHg6BrNDgB_0, List<stxEU9J7b3PHg6BrNDgB> list_0, List<nm4UKpJ7XYeGP52WdmTg> list_1, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, double double_7, out double double_8)
	{
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f79: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_105c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1061: Unknown result type (might be due to invalid IL or missing references)
		//IL_113f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1144: Unknown result type (might be due to invalid IL or missing references)
		//IL_1222: Unknown result type (might be due to invalid IL or missing references)
		//IL_1227: Unknown result type (might be due to invalid IL or missing references)
		//IL_12f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_12fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1350: Unknown result type (might be due to invalid IL or missing references)
		//IL_13a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_141e: Unknown result type (might be due to invalid IL or missing references)
		//IL_199e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a53: Unknown result type (might be due to invalid IL or missing references)
		//IL_1aff: Unknown result type (might be due to invalid IL or missing references)
		double num = 36.0 * double_0;
		double num2 = 216.0 * double_0;
		double k = Math.Min(num2 / Math.Max(800.0, double_1), 30.0 * double_0 / Math.Max(300.0, double_3));
		double hSkJOnaIi8t = num + (num2 - double_1 * k) * 0.5;
		double RihJOsSDAXt = 232.0 * double_0 - (double_6 + double_7) * 0.5 * k;
		double yvAJOHKiKCU = 175.0 * double_0 - (double_4 + double_5) * 0.5 * k;
		Func<double, double> func = (double u) => hSkJOnaIi8t + u * k;
		Func<double, double> func2 = (double d) => RihJOsSDAXt + d * k;
		Func<double, double> func3 = (double w) => yvAJOHKiKCU + w * k;
		List<PartSolid> ilist_ = list_0.Select((stxEU9J7b3PHg6BrNDgB lp) => lp.LocalSolid).ToList();
		ViewProjectionFrame dtZql0TDrji3ljh9Mvi5_ = new ViewProjectionFrame(V3.UnitX, V3.UnitZ, V3.UnitY);
		foreach (DrawingSegment item in SolidEdgeProjector.NIOTDqZc1Xj(ilist_, dtZql0TDrji3ljh9Mvi5_, (PartKind _) => true))
		{
			AddLine(drawingScene_0, func(item.A.X), func2(item.A.Y), func(item.B.X), func2(item.B.Y), (!item.Hidden) ? "HT_net thay" : "HT_net khuat", (!item.Hidden) ? "SOLID" : "HIDDEN");
		}
		foreach (stxEU9J7b3PHg6BrNDgB item2 in list_0)
		{
			foreach (SolidFace item3 in item2.LocalSolid.Faces.Where((SolidFace f) => f.Vertices.Count >= 3 && f.Normal.Y < -0.15))
			{
				List<Point> list = new List<Point>(item3.Vertices.Count);
				for (int num3 = 0; num3 < item3.Vertices.Count; num3++)
				{
					V3 v = item3.Vertices[num3];
					list.Add(new Point(func(v.X), func2(v.Z)));
				}
				if (UtcMLRPyh5I(list) >= 1.5)
				{
					ov7MLPpBBqx(x5AtIPT3SQekUNVf6eF3_0, 0, item2.Part, list);
				}
			}
		}
		foreach (nm4UKpJ7XYeGP52WdmTg h in list_1)
		{
			double num4 = func(h.CenterLocal.X);
			double num5 = func2(h.CenterLocal.Z);
			double num6 = Math.Max(0.45 * double_0, h.DiameterMm * 0.5 * k);
			if (Math.Abs(h.AxisLocal.Y) <= 0.7)
			{
				if (Math.Abs(h.AxisLocal.X) <= 0.65)
				{
					AddLine(drawingScene_0, num4, num5 - 1.2 * double_0, num4, num5 + 1.2 * double_0, "HT_grid", "CENTER");
					continue;
				}
				stxEU9J7b3PHg6BrNDgB stxEU9J7b3PHg6BrNDgB2 = list_0.FirstOrDefault((stxEU9J7b3PHg6BrNDgB lp) => lp.Part.Kind == HtPartKind.Plate && h.CenterLocal.X >= lp.MinU - 18.0 && h.CenterLocal.X <= lp.MaxU + 18.0 && h.CenterLocal.Z >= lp.MinD - 10.0 && h.CenterLocal.Z <= lp.MaxD + 10.0);
				double arg = stxEU9J7b3PHg6BrNDgB2?.MinU ?? (h.CenterLocal.X - 10.0);
				double arg2 = stxEU9J7b3PHg6BrNDgB2?.MaxU ?? (h.CenterLocal.X + 10.0);
				AddLine(drawingScene_0, func(arg) - 0.9 * double_0, num5, func(arg2) + 0.9 * double_0, num5, "HT_grid", "CENTER");
				AddLine(drawingScene_0, func(arg), num5 - num6, func(arg2), num5 - num6, "HT_net khuat", "HIDDEN");
				AddLine(drawingScene_0, func(arg), num5 + num6, func(arg2), num5 + num6, "HT_net khuat", "HIDDEN");
			}
			else
			{
				AddCircle(drawingScene_0, num4, num5, num6, "HT_net thay");
				AddLine(drawingScene_0, num4 - num6 * 1.4, num5, num4 + num6 * 1.4, num5, "HT_grid", "CENTER");
				AddLine(drawingScene_0, num4, num5 - num6 * 1.4, num4, num5 + num6 * 1.4, "HT_grid", "CENTER");
			}
		}
		ViewProjectionFrame viewProjectionFrame_2 = new ViewProjectionFrame(V3.UnitX, V3.UnitY, -V3.UnitZ);
		foreach (DrawingSegment item4 in SolidEdgeProjector.NIOTDqZc1Xj(ilist_, viewProjectionFrame_2, (PartKind _) => true))
		{
			AddLine(drawingScene_0, func(item4.A.X), func3(item4.A.Y), func(item4.B.X), func3(item4.B.Y), (!item4.Hidden) ? "HT_net thay" : "HT_net khuat", (!item4.Hidden) ? "SOLID" : "HIDDEN");
		}
		AddLine(drawingScene_0, func(-120.0), func3(0.0), func(double_1 + 120.0), func3(0.0), "HT_grid", "CENTER");
		foreach (nm4UKpJ7XYeGP52WdmTg h2 in list_1)
		{
			double num7 = func(h2.CenterLocal.X);
			double num8 = func3(h2.CenterLocal.Y);
			double num9 = Math.Max(0.42 * double_0, h2.DiameterMm * 0.5 * k);
			if (Math.Abs(h2.AxisLocal.Z) <= 0.65)
			{
				if (Math.Abs(h2.AxisLocal.X) > 0.65)
				{
					stxEU9J7b3PHg6BrNDgB stxEU9J7b3PHg6BrNDgB3 = list_0.FirstOrDefault((stxEU9J7b3PHg6BrNDgB lp) => lp.Part.Kind == HtPartKind.Plate && h2.CenterLocal.X >= lp.MinU - 18.0 && h2.CenterLocal.X <= lp.MaxU + 18.0 && h2.CenterLocal.Y >= lp.MinW - 10.0 && h2.CenterLocal.Y <= lp.MaxW + 10.0);
					double arg3 = stxEU9J7b3PHg6BrNDgB3?.MinU ?? (h2.CenterLocal.X - 10.0);
					double arg4 = stxEU9J7b3PHg6BrNDgB3?.MaxU ?? (h2.CenterLocal.X + 10.0);
					AddLine(drawingScene_0, func(arg3) - 0.9 * double_0, num8, func(arg4) + 0.9 * double_0, num8, "HT_grid", "CENTER");
					AddLine(drawingScene_0, func(arg3), num8 - num9, func(arg4), num8 - num9, "HT_net khuat", "HIDDEN");
					AddLine(drawingScene_0, func(arg3), num8 + num9, func(arg4), num8 + num9, "HT_net khuat", "HIDDEN");
				}
			}
			else
			{
				AddCircle(drawingScene_0, num7, num8, num9, "HT_net thay");
				AddLine(drawingScene_0, num7 - num9 * 1.4, num8, num7 + num9 * 1.4, num8, "HT_grid", "CENTER");
				AddLine(drawingScene_0, num7, num8 - num9 * 1.4, num7, num8 + num9 * 1.4, "HT_grid", "CENTER");
			}
		}
		double num10 = func2(double_7);
		double num11 = func2(double_6);
		List<double> list2 = (from u in (from lp in list_0
				where lp.Part.Kind == HtPartKind.Plate && !string.Equals(lp.Part.Role, "Weld", StringComparison.OrdinalIgnoreCase) && (lp.Part.Mark.Contains("BXG") || lp.Part.Mark.Contains("BV") || lp.MaxD >= double_7 - 45.0) && lp.MidU > 120.0 && lp.MidU < double_1 - 120.0
				select Math.Round(lp.MidU, 0)).Distinct()
			orderby u
			select u).ToList();
		double double_9 = num10 + 6.5 * double_0;
		double double_10 = num10 + 12.0 * double_0;
		double double_11 = num10 + 17.5 * double_0;
		if (list2.Count <= 0)
		{
			double_10 = num10 + 6.8 * double_0;
			double_11 = num10 + 12.5 * double_0;
		}
		else
		{
			List<double> list3 = new List<double> { 0.0 };
			foreach (double item5 in list2)
			{
				if (item5 - list3[list3.Count - 1] >= 80.0 && double_1 - item5 >= 80.0)
				{
					list3.Add(item5);
				}
			}
			list3.Add(double_1);
			for (int num12 = 0; num12 + 1 < list3.Count; num12++)
			{
				double num13 = list3[num12];
				double num14 = list3[num12 + 1];
				GJAMLh7khoS(drawingScene_0, func(num13), num10, func(num14), num10, double_9, Math.Round(num14 - num13).ToString("0", CultureInfo.InvariantCulture), "H", k);
			}
		}
		double num15 = Math.Max(0.0, Math.Round(stxEU9J7b3PHg6BrNDgB_0.MinU, 0));
		double num16 = Math.Min(double_1, Math.Round(stxEU9J7b3PHg6BrNDgB_0.MaxU, 0));
		if (!(num15 < 6.0) && num15 <= 60.0)
		{
			GJAMLh7khoS(drawingScene_0, func(0.0), num10, func(num15), num10, double_10, num15.ToString("0", CultureInfo.InvariantCulture), "H", k);
		}
		if (!(num16 - num15 <= 100.0))
		{
			GJAMLh7khoS(drawingScene_0, func(num15), num10, func(num16), num10, double_10, Math.Round(num16 - num15).ToString("0", CultureInfo.InvariantCulture), "H", k);
		}
		if (!(double_1 - num16 < 6.0) && double_1 - num16 <= 60.0)
		{
			GJAMLh7khoS(drawingScene_0, func(num16), num10, func(double_1), num10, double_10, Math.Round(double_1 - num16).ToString("0", CultureInfo.InvariantCulture), "H", k);
		}
		GJAMLh7khoS(drawingScene_0, func(0.0), num10, func(double_1), num10, double_11, Math.Round(double_1).ToString("0", CultureInfo.InvariantCulture), "H", k);
		List<double> list4 = (from u in (from lp in list_0
				where lp.Part.Kind == HtPartKind.Plate && lp.Part.Mark != null && lp.Part.Mark.StartsWith("ST-", StringComparison.OrdinalIgnoreCase) && lp.MidU > 80.0 && lp.MidU < double_1 - 80.0
				select Math.Round(lp.MidU, 0)).Distinct()
			orderby u
			select u).ToList();
		double double_12 = num11 - 6.8 * double_0;
		if (list4.Count > 0)
		{
			List<double> list5 = new List<double> { 0.0 };
			foreach (double item6 in list4)
			{
				if (item6 - list5[list5.Count - 1] >= 75.0 && double_1 - item6 >= 75.0)
				{
					list5.Add(item6);
				}
			}
			list5.Add(double_1);
			for (int num17 = 0; num17 + 1 < list5.Count; num17++)
			{
				double num18 = list5[num17];
				double num19 = list5[num17 + 1];
				GJAMLh7khoS(drawingScene_0, func(num18), num11, func(num19), num11, double_12, Math.Round(num19 - num18).ToString("0", CultureInfo.InvariantCulture), "H", k);
			}
		}
		double num20 = htPart_0.Section?.DepthStart ?? 450.0;
		double num21 = htPart_0.Section?.DepthEnd ?? num20;
		double double_13 = func(0.0) - 6.5 * double_0;
		double double_14 = func(0.0) - 12.0 * double_0;
		GJAMLh7khoS(drawingScene_0, func(0.0), func2(stxEU9J7b3PHg6BrNDgB_0.MinD), func(0.0), func2(stxEU9J7b3PHg6BrNDgB_0.MinD + num20), double_13, Math.Round(num20).ToString("0", CultureInfo.InvariantCulture), "V", k);
		GJAMLh7khoS(drawingScene_0, func(0.0), func2(double_6), func(0.0), func2(double_7), double_14, Math.Round(double_3).ToString("0", CultureInfo.InvariantCulture), "V", k);
		double double_15 = func(double_1) + 6.5 * double_0;
		GJAMLh7khoS(drawingScene_0, func(double_1), func2(double_7 - num21), func(double_1), func2(double_7), double_15, Math.Round(num21).ToString("0", CultureInfo.InvariantCulture), "V", k);
		double num22 = htPart_0.Section?.TopFlangeWidthStart ?? 240.0;
		GJAMLh7khoS(drawingScene_0, func(0.0), func3((0.0 - num22) * 0.5), func(0.0), func3(num22 * 0.5), func(0.0) - 6.5 * double_0, Math.Round(num22).ToString("0", CultureInfo.InvariantCulture), "V", k);
		double_8 = default;
		double_8 = default;
		ref double reference = ref double_8;
		double num23;
		if (list2.Count > 0)
		{
			num23 = list2[list2.Count / 2];
		}
		else
		{
			num23 = ((list4.Count <= 0) ? (double_1 * 0.5) : list4[list4.Count / 2]);
		}
		reference = num23;
		GKUMLluCOnA(drawingScene_0, func(30.0), num11 - 1.6 * double_0, num10 + 2.0 * double_0, "A", bool_0: true, double_0);
		GKUMLluCOnA(drawingScene_0, func(double_8), num11 - 1.6 * double_0, num10 + 2.0 * double_0, "B", bool_0: true, double_0);
		GKUMLluCOnA(drawingScene_0, func(double_1 - 30.0), num11 - 1.6 * double_0, num10 + 2.0 * double_0, "C", bool_0: false, double_0);
		x5AtIPT3SQekUNVf6eF3_0.Placements.Add(new SheetViewPlacement
		{
			JiVT3QQGQI8 = 0,
			uJWT3XIls78 = new DrawingViewDef
			{
				Name = "HÌNH CHIẾU ĐỨNG & CÁNH TRÊN",
				Kind = DrawingViewKind.Front,
				Scale = (int)Math.Max(1.0, Math.Round(double_0 / Math.Max(k, 1E-06))),
				ShowDims = true,
				ShowTags = true
			},
			SufT30BaJOO = hSkJOnaIi8t,
			ugcT32IDRCI = RihJOsSDAXt,
			K = k,
			Width = double_1,
			Height = double_3,
			lfqT36P49bV = "ASM_MAIN_VIEW",
			x5IT3yhYw7K = new Rect(22.0 * double_0, 156.0 * double_0, 244.0 * double_0, 128.0 * double_0)
		});
		x5AtIPT3SQekUNVf6eF3_0.Placements.Add(new SheetViewPlacement
		{
			JiVT3QQGQI8 = 1,
			uJWT3XIls78 = new DrawingViewDef
			{
				Name = "MẶT CẮT NGANG A-A, B-B, C-C",
				Kind = DrawingViewKind.Right,
				Scale = 15,
				ShowDims = true,
				ShowTags = true
			},
			SufT30BaJOO = 56.0 * double_0,
			ugcT32IDRCI = 118.0 * double_0,
			K = double_0 / 15.0,
			Width = 244.0 * double_0,
			Height = 72.0 * double_0,
			lfqT36P49bV = "ASM_SECTIONS_VIEW",
			x5IT3yhYw7K = new Rect(22.0 * double_0, 82.0 * double_0, 244.0 * double_0, 72.0 * double_0)
		});
		x5AtIPT3SQekUNVf6eF3_0.Placements.Add(new SheetViewPlacement
		{
			JiVT3QQGQI8 = 2,
			uJWT3XIls78 = new DrawingViewDef
			{
				Name = "CHI TIẾT D1",
				Kind = DrawingViewKind.Front,
				Scale = 10,
				ShowDims = true,
				ShowTags = true
			},
			SufT30BaJOO = 22.0 * double_0,
			ugcT32IDRCI = 12.0 * double_0,
			K = double_0 / 10.0,
			Width = 118.0 * double_0,
			Height = 66.0 * double_0,
			lfqT36P49bV = "ASM_D1_VIEW",
			x5IT3yhYw7K = new Rect(22.0 * double_0, 12.0 * double_0, 118.0 * double_0, 66.0 * double_0)
		});
		x5AtIPT3SQekUNVf6eF3_0.Placements.Add(new SheetViewPlacement
		{
			JiVT3QQGQI8 = 3,
			uJWT3XIls78 = new DrawingViewDef
			{
				Name = "CHI TIẾT D2 & TÁCH PHÔI",
				Kind = DrawingViewKind.Front,
				Scale = 10,
				ShowDims = true,
				ShowTags = true
			},
			SufT30BaJOO = 144.0 * double_0,
			ugcT32IDRCI = 12.0 * double_0,
			K = double_0 / 10.0,
			Width = 122.0 * double_0,
			Height = 66.0 * double_0,
			lfqT36P49bV = "ASM_D2_VIEW",
			x5IT3yhYw7K = new Rect(144.0 * double_0, 12.0 * double_0, 122.0 * double_0, 66.0 * double_0)
		});
		x5AtIPT3SQekUNVf6eF3_0.Placements.Add(new SheetViewPlacement
		{
			JiVT3QQGQI8 = 4,
			uJWT3XIls78 = new DrawingViewDef
			{
				Name = "PHỐI CẢNH 3D TỔ HỢP",
				Kind = DrawingViewKind.Iso,
				Scale = 35
			},
			SufT30BaJOO = 270.0 * double_0,
			ugcT32IDRCI = 204.0 * double_0,
			K = double_0 / 35.0,
			Width = 140.0 * double_0,
			Height = 82.0 * double_0,
			lfqT36P49bV = "ASM_ISO_VIEW",
			x5IT3yhYw7K = new Rect(270.0 * double_0, 204.0 * double_0, 140.0 * double_0, 82.0 * double_0)
		});
		double arg5 = ((htPart_0.Kind != HtPartKind.Column) ? 180.0 : (double_1 - 180.0));
		DrawingSheetLayoutEngine.sP0TZPHmu6S(x5AtIPT3SQekUNVf6eF3_0, 0, "CALLOUT_D1", new Point(func(arg5), func2((double_6 + double_7) * 0.5)), 9.2, "D1 (1:10)", 11.5, 9.5, 13.0);
		DrawingSheetLayoutEngine.sP0TZPHmu6S(x5AtIPT3SQekUNVf6eF3_0, 0, "CALLOUT_D2", new Point(func(double_8), func2(double_7)), 5.6, "D2 (1:10)", 8.5, -7.2, 13.0);
		double arg6 = double_1 * 0.45;
		double arg7 = (stxEU9J7b3PHg6BrNDgB_0.MinD + stxEU9J7b3PHg6BrNDgB_0.MaxD) * 0.5;
		Point point_ = new Point(func(arg6), func2(arg7));
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		string mark = htPart_0.Mark;
		HtISection? section = htPart_0.Section;
		object obj;
		if (section != null)
		{
			obj = section.Name;
			if (obj != null)
			{
				goto IL_144b;
			}
		}
		else
		{
			obj = null;
		}
		obj = "I-PEB";
		goto IL_144b;
		IL_1b69:
		AddText(drawingScene_0, hSkJOnaIi8t + double_1 * k * 0.5, num11 - 16.0 * double_0, string.Format(CultureInfo.InvariantCulture, "HÌNH CHIẾU ĐỨNG TỔ HỢP [{0}] — TL 1:{1:0}", htPart_0.Mark, Math.Round(double_0 / k)), 2.05 * double_0, "HT_Name", "CENTER", bold: true);
		AddText(drawingScene_0, hSkJOnaIi8t + double_1 * k * 0.5, func3(double_4) - 6.5 * double_0, string.Format(CultureInfo.InvariantCulture, "HÌNH CHIẾU CÁNH TRÊN (TOP VIEW) [{0}] — TL 1:{1:0}", htPart_0.Mark, Math.Round(double_0 / k)), 1.85 * double_0, "HT_Name", "CENTER", bold: true);
		return;
		IL_144b:
		DrawingSheetLayoutEngine.QauTZTwewKa(x5AtIPT3SQekUNVf6eF3_0, 0, "ASM_TAG_MAIN", point_, string.Format(invariantCulture, "{0} ({1})", mark, obj), 8.0, -11.8, bool_0: false, htPart_0.Id);
		stxEU9J7b3PHg6BrNDgB stxEU9J7b3PHg6BrNDgB4 = (from lp in list_0
			where lp.Part.Kind == HtPartKind.Plate && !string.Equals(lp.Part.Role, "Weld", StringComparison.OrdinalIgnoreCase) && lp.MinU <= 45.0
			orderby lp.MaxD - lp.MinD descending
			select lp).FirstOrDefault();
		if (stxEU9J7b3PHg6BrNDgB4 == null)
		{
			goto IL_149f;
		}
		Point point_2 = new Point(func(stxEU9J7b3PHg6BrNDgB4.MidU), func2(stxEU9J7b3PHg6BrNDgB4.MaxD));
		CultureInfo invariantCulture2 = CultureInfo.InvariantCulture;
		string mark2 = stxEU9J7b3PHg6BrNDgB4.Part.Mark;
		HtISection? section2 = stxEU9J7b3PHg6BrNDgB4.Part.Section;
		object obj2;
		if (section2 != null)
		{
			obj2 = section2.Name;
			if (obj2 != null)
			{
				goto IL_19d1;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = "PL";
		goto IL_19d1;
		IL_1a86:
		Point point_3;
		CultureInfo invariantCulture3;
		string mark3;
		object obj3;
		stxEU9J7b3PHg6BrNDgB stxEU9J7b3PHg6BrNDgB5;
		DrawingSheetLayoutEngine.QauTZTwewKa(x5AtIPT3SQekUNVf6eF3_0, 0, "ASM_TAG_RIGHT_PL", point_3, string.Format(invariantCulture3, "{0} ({1})", mark3, obj3), -18.0, 18.0, bool_0: false, stxEU9J7b3PHg6BrNDgB5.Part.Id);
		goto IL_14d0;
		IL_19d1:
		DrawingSheetLayoutEngine.QauTZTwewKa(x5AtIPT3SQekUNVf6eF3_0, 0, "ASM_TAG_LEFT_PL", point_2, string.Format(invariantCulture2, "{0} ({1})", mark2, obj2), -16.0, 18.0, bool_0: false, stxEU9J7b3PHg6BrNDgB4.Part.Id);
		goto IL_149f;
		IL_149f:
		stxEU9J7b3PHg6BrNDgB5 = (from lp in list_0
			where lp.Part.Kind == HtPartKind.Plate && !string.Equals(lp.Part.Role, "Weld", StringComparison.OrdinalIgnoreCase) && lp.MaxU >= double_1 - 45.0
			orderby lp.MaxD - lp.MinD descending
			select lp).FirstOrDefault();
		if (stxEU9J7b3PHg6BrNDgB5 == null || stxEU9J7b3PHg6BrNDgB5 == stxEU9J7b3PHg6BrNDgB4)
		{
			goto IL_14d0;
		}
		point_3 = new Point(func(stxEU9J7b3PHg6BrNDgB5.MidU), func2(stxEU9J7b3PHg6BrNDgB5.MaxD));
		invariantCulture3 = CultureInfo.InvariantCulture;
		mark3 = stxEU9J7b3PHg6BrNDgB5.Part.Mark;
		HtISection? section3 = stxEU9J7b3PHg6BrNDgB5.Part.Section;
		if (section3 != null)
		{
			obj3 = section3.Name;
			if (obj3 != null)
			{
				goto IL_1a86;
			}
		}
		else
		{
			obj3 = null;
		}
		obj3 = "PL";
		goto IL_1a86;
		IL_1b32:
		Point point_4;
		CultureInfo invariantCulture4;
		string mark4;
		object obj4;
		stxEU9J7b3PHg6BrNDgB stxEU9J7b3PHg6BrNDgB6;
		DrawingSheetLayoutEngine.QauTZTwewKa(x5AtIPT3SQekUNVf6eF3_0, 0, "ASM_TAG_CLEAT", point_4, string.Format(invariantCulture4, "{0} ({1}) · Hàn z6", mark4, obj4), 6.0, 18.0, bool_0: false, stxEU9J7b3PHg6BrNDgB6.Part.Id);
		goto IL_1b69;
		IL_14d0:
		stxEU9J7b3PHg6BrNDgB6 = list_0.FirstOrDefault((stxEU9J7b3PHg6BrNDgB lp) =>
		{
			if (lp.Part.Kind != HtPartKind.Plate)
			{
				return false;
			}
			return lp.Part.Mark.Contains("BXG") || lp.Part.Mark.Contains("BV");
		});
		if (stxEU9J7b3PHg6BrNDgB6 != null)
		{
			point_4 = new Point(func(stxEU9J7b3PHg6BrNDgB6.MidU), func2(stxEU9J7b3PHg6BrNDgB6.MaxD));
			invariantCulture4 = CultureInfo.InvariantCulture;
			mark4 = stxEU9J7b3PHg6BrNDgB6.Part.Mark;
			HtISection? section4 = stxEU9J7b3PHg6BrNDgB6.Part.Section;
			if (section4 != null)
			{
				obj4 = section4.Name;
				if (obj4 != null)
				{
					goto IL_1b32;
				}
			}
			else
			{
				obj4 = null;
			}
			obj4 = "PL6";
			goto IL_1b32;
		}
		goto IL_1b69;
	}

	private static void I0mMLHy3Gss(object object_1, DrawingScene drawingScene_0, double double_0, HtPart htPart_0, object object_2, List<stxEU9J7b3PHg6BrNDgB> list_0, List<nm4UKpJ7XYeGP52WdmTg> list_1, double double_1, double double_2)
	{
		double double_3 = 118.0 * double_0;
		double double_4 = 56.0 * double_0;
		double double_5 = 138.0 * double_0;
		double double_6 = 222.0 * double_0;
		O8EMLUgUPuP(drawingScene_0, double_0, double_4, double_3, htPart_0, list_0, list_1, bool_0: true, double_1, "MẶT CẮT A-A (ĐẦU TRÁI - TL 1:15)");
		Bj0MLLHSQQf(drawingScene_0, double_0, double_5, double_3, htPart_0, list_0, list_1, double_2, double_1, "MẶT CẮT B-B (THÂN & CON BỌ - TL 1:15)");
		O8EMLUgUPuP(drawingScene_0, double_0, double_6, double_3, htPart_0, list_0, list_1, bool_0: false, double_1, "MẶT CẮT C-C (ĐẦU PHẢI - TL 1:15)");
	}

	private static void O8EMLUgUPuP(DrawingScene drawingScene_0, double double_0, double double_1, double double_2, HtPart htPart_0, List<stxEU9J7b3PHg6BrNDgB> list_0, List<nm4UKpJ7XYeGP52WdmTg> list_1, bool bool_0, double double_3, string string_0)
	{
		double JkEJOj1TYps = ((!bool_0) ? (double_3 - 240.0) : (-40.0));
		double PXbJONaPK6L = ((!bool_0) ? (double_3 + 40.0) : 240.0);
		stxEU9J7b3PHg6BrNDgB stxEU9J7b3PHg6BrNDgB2 = (from lp in list_0
			where lp.Part.Kind == HtPartKind.Plate && !string.Equals(lp.Part.Role, "Weld", StringComparison.OrdinalIgnoreCase) && !lp.Part.Mark.StartsWith("ST-", StringComparison.OrdinalIgnoreCase) && lp.MaxU >= JkEJOj1TYps && lp.MinU <= PXbJONaPK6L
			orderby (lp.MaxW - lp.MinW) * (lp.MaxD - lp.MinD) descending
			select lp).FirstOrDefault();
		double num = htPart_0.Section?.TopFlangeWidthStart ?? 240.0;
		double num2 = (bool_0 ? (htPart_0.Section?.DepthStart ?? 450.0) : (htPart_0.Section?.DepthEnd ?? 600.0));
		double num3 = Math.Max(6.0, htPart_0.Section?.WebThickness ?? 8.0);
		double tf = Math.Max(8.0, htPart_0.Section?.TopFlangeThickness ?? 12.0);
		double naEJObdONn3 = ((stxEU9J7b3PHg6BrNDgB2 == null) ? (num + 20.0) : Math.Max(num, Math.Round(stxEU9J7b3PHg6BrNDgB2.MaxW - stxEU9J7b3PHg6BrNDgB2.MinW)));
		double OyfJOG9wNMH = ((stxEU9J7b3PHg6BrNDgB2 == null) ? (num2 + 40.0) : Math.Max(num2, Math.Round(stxEU9J7b3PHg6BrNDgB2.MaxD - stxEU9J7b3PHg6BrNDgB2.MinD)));
		double num4 = stxEU9J7b3PHg6BrNDgB2?.Part.Section?.DepthStart ?? 20.0;
		object obj;
		if (stxEU9J7b3PHg6BrNDgB2 != null)
		{
			obj = stxEU9J7b3PHg6BrNDgB2.Part.Mark;
			if (obj != null)
			{
				goto IL_0164;
			}
		}
		else
		{
			obj = null;
		}
		obj = ((!bool_0) ? "EP-1" : "BP-1");
		goto IL_0164;
		IL_0164:
		string text = (string)obj;
		double num5 = Math.Min(34.0 * double_0 / Math.Max(220.0, naEJObdONn3), 40.0 * double_0 / Math.Max(350.0, OyfJOG9wNMH));
		double num6 = naEJObdONn3 * num5;
		double num7 = OyfJOG9wNMH * num5;
		RHZMLBkSvZh(drawingScene_0, double_1 - num6 * 0.5, double_2 - num7 * 0.5, num6, num7, "HT_net thay");
		double num8 = Math.Min(num6 * 0.92, num * num5);
		double num9 = Math.Min(num7 * 0.86, num2 * num5);
		double num10 = Math.Max(0.8 * double_0, tf * num5);
		double num11 = Math.Max(0.55 * double_0, num3 * num5);
		RHZMLBkSvZh(drawingScene_0, double_1 - num8 * 0.5, double_2 + num9 * 0.5 - num10, num8, num10, "HT_net thay");
		RHZMLBkSvZh(drawingScene_0, double_1 - num8 * 0.5, double_2 - num9 * 0.5, num8, num10, "HT_net thay");
		RHZMLBkSvZh(drawingScene_0, double_1 - num11 * 0.5, double_2 - num9 * 0.5 + num10, num11, num9 - 2.0 * num10, "HT_net thay");
		AddLine(drawingScene_0, double_1, double_2 - num7 * 0.5 - 3.0 * double_0, double_1, double_2 + num7 * 0.5 + 3.0 * double_0, "HT_grid", "CENTER");
		AddLine(drawingScene_0, double_1 - num6 * 0.5 - 3.0 * double_0, double_2, double_1 + num6 * 0.5 + 3.0 * double_0, double_2, "HT_grid", "CENTER");
		double rGWJOJemWj8 = stxEU9J7b3PHg6BrNDgB2?.MidW ?? 0.0;
		double fLhJOBXNlLC = stxEU9J7b3PHg6BrNDgB2?.MidD ?? 0.0;
		double mMWJO3pXtcr = ((stxEU9J7b3PHg6BrNDgB2 == null) ? ((0.0 - naEJObdONn3) * 0.5 + 18.0) : (stxEU9J7b3PHg6BrNDgB2.MinW + 18.0));
		double kFOJOZ4ZZti = ((stxEU9J7b3PHg6BrNDgB2 == null) ? (naEJObdONn3 * 0.5 - 18.0) : (stxEU9J7b3PHg6BrNDgB2.MaxW - 18.0));
		double J3aJOPMw5UL = ((stxEU9J7b3PHg6BrNDgB2 == null) ? ((0.0 - OyfJOG9wNMH) * 0.5 + 18.0) : (stxEU9J7b3PHg6BrNDgB2.MinD + 18.0));
		double soQJORCDA3F = ((stxEU9J7b3PHg6BrNDgB2 == null) ? (OyfJOG9wNMH * 0.5 - 18.0) : (stxEU9J7b3PHg6BrNDgB2.MaxD - 18.0));
		double wS5JOcaY62V = ((stxEU9J7b3PHg6BrNDgB2 == null) ? JkEJOj1TYps : (stxEU9J7b3PHg6BrNDgB2.MinU - 30.0));
		double qt2JOT0sLll = ((stxEU9J7b3PHg6BrNDgB2 == null) ? PXbJONaPK6L : (stxEU9J7b3PHg6BrNDgB2.MaxU + 30.0));
		List<nm4UKpJ7XYeGP52WdmTg> list = list_1.Where((nm4UKpJ7XYeGP52WdmTg h) => !(h.CenterLocal.X < wS5JOcaY62V) && h.CenterLocal.X <= qt2JOT0sLll && h.CenterLocal.Y >= mMWJO3pXtcr && h.CenterLocal.Y <= kFOJOZ4ZZti && h.CenterLocal.Z >= J3aJOPMw5UL && h.CenterLocal.Z <= soQJORCDA3F && Math.Abs(h.AxisLocal.X) > 0.5).ToList();
		double VAlJOwisC8D = ((list.Count <= 0) ? 24.0 : list[0].DiameterMm);
		double num12 = (num9 - 2.0 * num10) / num5;
		double RBlJOhA7BKu = num9 * 0.5 / num5;
		double mWPJOvEHLDo = Math.Max(24.0, VAlJOwisC8D * 1.1);
		double kviJODyUcxJ = num3 * 0.5 + VAlJOwisC8D * 0.75;
		List<double> list2 = new List<double>();
		List<double> list3 = new List<double>();
		if (list.Count >= 2)
		{
			List<double> list4 = (from v in (from h in list
					select Math.Round((h.CenterLocal.Y - rGWJOJemWj8) / 2.0) * 2.0 into w
					where !(Math.Abs(w) < kviJODyUcxJ) && Math.Abs(w) <= naEJObdONn3 * 0.5 - mWPJOvEHLDo
					select w).Distinct()
				orderby v
				select v).ToList();
			if (list4.Count >= 2)
			{
				double num13 = Math.Round(Math.Max(Math.Abs(list4[0]), Math.Abs(list4[list4.Count - 1])));
				list2 = new List<double>
				{
					0.0 - num13,
					num13
				};
			}
			list3 = (from v in (from h in list
					select Math.Round((h.CenterLocal.Z - fLhJOBXNlLC) / 2.0) * 2.0 into d
					where !(Math.Abs(d) > OyfJOG9wNMH * 0.5 - mWPJOvEHLDo) && Math.Abs(Math.Abs(d) - RBlJOhA7BKu) >= tf + VAlJOwisC8D * 0.55
					select d).Distinct()
				orderby v
				select v).ToList();
		}
		if (list2.Count < 2)
		{
			double num14 = Math.Round(Math.Max(90.0, Math.Min(naEJObdONn3 - 2.0 * mWPJOvEHLDo, num * 0.52)) / 4.0) * 4.0;
			list2 = new List<double>
			{
				(0.0 - num14) * 0.5,
				num14 * 0.5
			};
		}
		if (list3.Count < 2)
		{
			double num15 = Math.Min(OyfJOG9wNMH * 0.5 - mWPJOvEHLDo, Math.Max(45.0, num12 * 0.5 - VAlJOwisC8D * 0.85));
			if (OyfJOG9wNMH < 460.0 || !(num15 >= 110.0))
			{
				double num16 = Math.Round(Math.Max(40.0, num15 * 0.78) / 2.0) * 2.0;
				list3 = new List<double>
				{
					0.0 - num16,
					num16
				};
			}
			else
			{
				double num17 = Math.Round(num15 / 2.0) * 2.0;
				list3 = new List<double>
				{
					0.0 - num17,
					0.0,
					num17
				};
			}
		}
		double num18 = Math.Max(0.85 * double_0, VAlJOwisC8D * 0.5 * num5);
		foreach (double item in list2)
		{
			foreach (double item2 in list3)
			{
				double num19 = double_1 + item * num5;
				double num20 = double_2 + item2 * num5;
				AddCircle(drawingScene_0, num19, num20, num18, "HT_net thay");
				AddLine(drawingScene_0, num19 - num18 * 1.45, num20, num19 + num18 * 1.45, num20, "HT_grid", "CENTER");
				AddLine(drawingScene_0, num19, num20 - num18 * 1.45, num19, num20 + num18 * 1.45, "HT_grid", "CENTER");
			}
		}
		double num21 = double_1 - num6 * 0.5;
		double double_4 = double_1 + num6 * 0.5;
		double num22 = double_2 - num7 * 0.5;
		double num23 = double_2 + num7 * 0.5;
		double num24 = ((list2.Count < 2) ? 130.0 : Math.Round(list2[list2.Count - 1] - list2[0]));
		double num25 = Math.Max(25.0, Math.Round((naEJObdONn3 - num24) * 0.5));
		double num26 = double_1 + list2[0] * num5;
		double num27 = double_1 + list2[list2.Count - 1] * num5;
		GJAMLh7khoS(drawingScene_0, num21, num22, num26, num22, num22 - 5.2 * double_0, num25.ToString("0", CultureInfo.InvariantCulture), "H", num5);
		GJAMLh7khoS(drawingScene_0, num26, num22, num27, num22, num22 - 5.2 * double_0, num24.ToString("0", CultureInfo.InvariantCulture), "H", num5);
		GJAMLh7khoS(drawingScene_0, num27, num22, double_4, num22, num22 - 5.2 * double_0, num25.ToString("0", CultureInfo.InvariantCulture), "H", num5);
		GJAMLh7khoS(drawingScene_0, num21, num22, double_4, num22, num22 - 10.2 * double_0, naEJObdONn3.ToString("0", CultureInfo.InvariantCulture), "H", num5);
		double double_5 = double_2 + list3[0] * num5;
		double double_6 = double_2 + list3[list3.Count - 1] * num5;
		double num28 = Math.Round(list3[list3.Count - 1] - list3[0]);
		string string_1 = ((list3.Count <= 2) ? num28.ToString("0", CultureInfo.InvariantCulture) : string.Format(CultureInfo.InvariantCulture, "{0}x{1:0}", list3.Count - 1, num28 / (double)(list3.Count - 1)));
		GJAMLh7khoS(drawingScene_0, num21, double_5, num21, double_6, num21 - 5.2 * double_0, string_1, "V", num5);
		GJAMLh7khoS(drawingScene_0, num21, num22, num21, num23, num21 - 10.2 * double_0, OyfJOG9wNMH.ToString("0", CultureInfo.InvariantCulture), "V", num5);
		int num29 = list2.Count * list3.Count;
		AddText(drawingScene_0, double_1, num23 + 4.8 * double_0, string.Format(CultureInfo.InvariantCulture, "{0} (PL{1:0}x{2:0}x{3:0}) · {4} LỖ Ø{5:0}", text, num4, naEJObdONn3, OyfJOG9wNMH, num29, VAlJOwisC8D), 1.45 * double_0, "HT_text", "CENTER", bold: true);
		AddText(drawingScene_0, double_1, num22 - 15.2 * double_0, string_0, 1.65 * double_0, "HT_Name", "CENTER", bold: true);
	}

	private static void Bj0MLLHSQQf(DrawingScene drawingScene_0, double double_0, double double_1, double double_2, HtPart htPart_0, List<stxEU9J7b3PHg6BrNDgB> list_0, List<nm4UKpJ7XYeGP52WdmTg> list_1, double double_3, double double_4, string string_0)
	{
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0439: Unknown result type (might be due to invalid IL or missing references)
		//IL_043e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0458: Unknown result type (might be due to invalid IL or missing references)
		//IL_045d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0481: Unknown result type (might be due to invalid IL or missing references)
		//IL_0486: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_050c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0511: Unknown result type (might be due to invalid IL or missing references)
		//IL_052e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0533: Unknown result type (might be due to invalid IL or missing references)
		//IL_0565: Unknown result type (might be due to invalid IL or missing references)
		//IL_056a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0587: Unknown result type (might be due to invalid IL or missing references)
		//IL_058c: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_05dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0601: Unknown result type (might be due to invalid IL or missing references)
		//IL_061b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0620: Unknown result type (might be due to invalid IL or missing references)
		double num = Math.Max(0.0, Math.Min(1.0, double_3 / Math.Max(1.0, double_4)));
		double num2 = htPart_0.Section?.DepthStart ?? 450.0;
		double num3 = htPart_0.Section?.DepthEnd ?? num2;
		double num4 = Math.Round(num2 + (num3 - num2) * num);
		double num5 = Math.Round(htPart_0.Section?.TopFlangeWidthStart ?? 240.0);
		double num6 = Math.Max(6.0, htPart_0.Section?.WebThickness ?? 8.0);
		double num7 = Math.Max(8.0, htPart_0.Section?.TopFlangeThickness ?? 12.0);
		double num8 = 155.0;
		double num9 = Math.Min(32.0 * double_0 / Math.Max(220.0, num5), 38.0 * double_0 / Math.Max(380.0, num4 + num8));
		double num10 = num5 * num9;
		double num11 = num4 * num9;
		double num12 = Math.Max(0.85 * double_0, num7 * num9);
		double num13 = Math.Max(0.6 * double_0, num6 * num9);
		double num14 = double_2 - num8 * num9 * 0.35;
		double num15 = (num10 - num13) * 0.46;
		double num16 = num11 - 2.0 * num12;
		double num17 = Math.Min(num15 * 0.25, 2.2 * double_0);
		double num18 = Math.Min(num15 * 0.28, 2.5 * double_0);
		for (int i = -1; i <= 1; i += 2)
		{
			double num19 = double_1 + (double)i * (num13 * 0.5);
			double num20 = double_1 + (double)i * (num13 * 0.5 + num15);
			double num21 = double_1 + (double)i * (num13 * 0.5 + num17);
			double num22 = double_1 + (double)i * (num13 * 0.5 + num15 - num18);
			double num23 = num14 - num16 * 0.5;
			double num24 = num14 + num16 * 0.5;
			HNvMLGQMZDs(drawingScene_0, new Point[7]
			{
				new Point(num21, num23),
				new Point(num20, num23),
				new Point(num20, num24 - num18),
				new Point(num22, num24),
				new Point(num21, num24),
				new Point(num19, num24 - num17),
				new Point(num19, num23 + num17)
			}, bool_0: true, "HT_net thay");
		}
		RHZMLBkSvZh(drawingScene_0, double_1 - num10 * 0.5, num14 + num11 * 0.5 - num12, num10, num12, "HT_net thay");
		RHZMLBkSvZh(drawingScene_0, double_1 - num10 * 0.5, num14 - num11 * 0.5, num10, num12, "HT_net thay");
		RHZMLBkSvZh(drawingScene_0, double_1 - num13 * 0.5, num14 - num11 * 0.5 + num12, num13, num11 - 2.0 * num12, "HT_net thay");
		double num25 = num14 + num11 * 0.5;
		double num26 = num8 * num9;
		double num27 = Math.Max(0.65 * double_0, 6.0 * num9);
		double num28 = Math.Min(num10 * 0.36, 75.0 * num9);
		HNvMLGQMZDs(drawingScene_0, new Point[3]
		{
			new Point(double_1 + num27 * 0.5, num25),
			new Point(double_1 + num27 * 0.5 + num28, num25),
			new Point(double_1 + num27 * 0.5, num25 + num26 * 0.82)
		}, bool_0: true, "HT_net thay");
		RHZMLBkSvZh(drawingScene_0, double_1 - num27 * 0.5, num25, num27, num26, "HT_net thay");
		double num29 = 1.15 * double_0;
		HNvMLGQMZDs(drawingScene_0, new Point[3]
		{
			new Point(double_1 - num13 * 0.5, num25 - num12),
			new Point(double_1 - num13 * 0.5 - num29, num25 - num12),
			new Point(double_1 - num13 * 0.5, num25 - num12 - num29)
		}, bool_0: true, "HT_net thay");
		HNvMLGQMZDs(drawingScene_0, new Point[3]
		{
			new Point(double_1 + num13 * 0.5, num25 - num12),
			new Point(double_1 + num13 * 0.5 + num29, num25 - num12),
			new Point(double_1 + num13 * 0.5, num25 - num12 - num29)
		}, bool_0: true, "HT_net thay");
		HNvMLGQMZDs(drawingScene_0, new Point[3]
		{
			new Point(double_1 - num27 * 0.5, num25),
			new Point(double_1 - num27 * 0.5 - num29, num25),
			new Point(double_1 - num27 * 0.5, num25 + num29)
		}, bool_0: true, "HT_net thay");
		AddLine(drawingScene_0, double_1, num14 - num11 * 0.5 - 3.0 * double_0, double_1, num25 + num26 + 3.0 * double_0, "HT_grid", "CENTER");
		double num30 = num14 - num11 * 0.5;
		GJAMLh7khoS(drawingScene_0, double_1 - num10 * 0.5, num30, double_1 + num10 * 0.5, num30, num30 - 6.0 * double_0, num5.ToString("0", CultureInfo.InvariantCulture), "H", num9);
		GJAMLh7khoS(drawingScene_0, double_1 - num10 * 0.5, num30, double_1 - num10 * 0.5, num25, double_1 - num10 * 0.5 - 6.5 * double_0, num4.ToString("0", CultureInfo.InvariantCulture), "V", num9);
		GJAMLh7khoS(drawingScene_0, double_1 + num10 * 0.5, num25, double_1 + num10 * 0.5, num25 + num26, double_1 + num10 * 0.5 + 5.5 * double_0, num8.ToString("0", CultureInfo.InvariantCulture), "V", num9);
		string arg = ((htPart_0.Kind != HtPartKind.Column) ? "PL-BXG (PL6x130x160)" : "PL-BV (PL6x130x160)");
		AddText(drawingScene_0, double_1, num25 + num26 + 4.2 * double_0, string.Format(CultureInfo.InvariantCulture, "{0} · SƯỜN ST ({1:0}x{2:0}) · HÀN GÓC z6", arg, num6, Math.Round((num5 - num6) * 0.48)), 1.42 * double_0, "HT_text", "CENTER", bold: true);
		AddText(drawingScene_0, double_1, double_2 - 29.2 * double_0, string_0, 1.65 * double_0, "HT_Name", "CENTER", bold: true);
	}

	private static void QZuMLCaAiFf(object object_1, DrawingScene drawingScene_0, double double_0, HtPart htPart_0, stxEU9J7b3PHg6BrNDgB stxEU9J7b3PHg6BrNDgB_0, List<stxEU9J7b3PHg6BrNDgB> list_0, List<nm4UKpJ7XYeGP52WdmTg> list_1, double double_1, double double_2)
	{
		//IL_101d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1022: Unknown result type (might be due to invalid IL or missing references)
		//IL_104a: Unknown result type (might be due to invalid IL or missing references)
		//IL_104f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1077: Unknown result type (might be due to invalid IL or missing references)
		//IL_107c: Unknown result type (might be due to invalid IL or missing references)
		//IL_10a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_10a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_10d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_10d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_10fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_1103: Unknown result type (might be due to invalid IL or missing references)
		//IL_112b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1130: Unknown result type (might be due to invalid IL or missing references)
		//IL_1158: Unknown result type (might be due to invalid IL or missing references)
		//IL_115d: Unknown result type (might be due to invalid IL or missing references)
		RHZMLBkSvZh(drawingScene_0, 22.0 * double_0, 12.0 * double_0, 118.0 * double_0, 66.0 * double_0, "HT_net manh");
		RHZMLBkSvZh(drawingScene_0, 144.0 * double_0, 12.0 * double_0, 122.0 * double_0, 66.0 * double_0, "HT_net manh");
		bool flag = htPart_0.Kind == HtPartKind.Column;
		double EaCJO0FaX2e = ((!flag) ? 0.0 : Math.Max(0.0, double_1 - 950.0));
		double GtaJOyUGNA5 = ((!flag) ? Math.Min(double_1, 950.0) : double_1);
		double N5BJOIPh2kh = stxEU9J7b3PHg6BrNDgB_0.MinD - 140.0;
		double AhKJOSJeVvq = stxEU9J7b3PHg6BrNDgB_0.MaxD + 140.0;
		double num = Math.Max(450.0, GtaJOyUGNA5 - EaCJO0FaX2e);
		double num2 = Math.Max(450.0, AhKJOSJeVvq - N5BJOIPh2kh);
		double hsiJO26r7YQ = Math.Min(82.0 * double_0 / num, 42.0 * double_0 / num2);
		double TE8JOXTNLLT = 36.0 * double_0 + (82.0 * double_0 - num * hsiJO26r7YQ) * 0.5;
		double dR7JOfCaQ7p = 26.0 * double_0 + (42.0 * double_0 - num2 * hsiJO26r7YQ) * 0.5;
		Func<double, double> func = (double u) => TE8JOXTNLLT + (u - EaCJO0FaX2e) * hsiJO26r7YQ;
		Func<double, double> func2 = (double d) => dR7JOfCaQ7p + (d - N5BJOIPh2kh) * hsiJO26r7YQ;
		List<PartSolid> list = new List<PartSolid>();
		foreach (stxEU9J7b3PHg6BrNDgB item3 in list_0.OrderBy((stxEU9J7b3PHg6BrNDgB stxEU9J7b3PHg6BrNDgB3) => fIQMLjmMGDP(stxEU9J7b3PHg6BrNDgB3.Part)))
		{
			if (!(item3.MaxU < EaCJO0FaX2e) && !(item3.MinU > GtaJOyUGNA5))
			{
				PartSolid partSolid = SolidPlaneCutter.zEyTD8wlV04(item3.LocalSolid, V3.UnitX, EaCJO0FaX2e, new List<List<V3>>());
				if (partSolid != null)
				{
					partSolid = SolidPlaneCutter.zEyTD8wlV04(partSolid, -V3.UnitX, 0.0 - GtaJOyUGNA5, new List<List<V3>>());
				}
				if (partSolid != null && partSolid.Faces.Count > 0)
				{
					list.Add(partSolid);
				}
			}
		}
		if (list.Count > 0)
		{
			ViewProjectionFrame dtZql0TDrji3ljh9Mvi5_ = new ViewProjectionFrame(V3.UnitX, V3.UnitZ, V3.UnitY);
			foreach (DrawingSegment item4 in SolidEdgeProjector.NIOTDqZc1Xj(list, dtZql0TDrji3ljh9Mvi5_, (PartKind k) => true))
			{
				double x = func(item4.A.X);
				double y = func2(item4.A.Y);
				double x2 = func(item4.B.X);
				double y2 = func2(item4.B.Y);
				AddLine(drawingScene_0, x, y, x2, y2, (!item4.Hidden) ? "HT_net thay" : "HT_net khuat", (!item4.Hidden) ? "SOLID" : "HIDDEN");
			}
		}
		List<nm4UKpJ7XYeGP52WdmTg> list2 = list_1.Where((nm4UKpJ7XYeGP52WdmTg nm4UKpJ7XYeGP52WdmTg2) => !(nm4UKpJ7XYeGP52WdmTg2.CenterLocal.X < EaCJO0FaX2e - 24.0) && nm4UKpJ7XYeGP52WdmTg2.CenterLocal.X <= GtaJOyUGNA5 + 24.0 && nm4UKpJ7XYeGP52WdmTg2.CenterLocal.Z >= N5BJOIPh2kh && nm4UKpJ7XYeGP52WdmTg2.CenterLocal.Z <= AhKJOSJeVvq).ToList();
		HashSet<string> hashSet = new HashSet<string>();
		foreach (nm4UKpJ7XYeGP52WdmTg h in list2)
		{
			double num3 = func(h.CenterLocal.X);
			double num4 = func2(h.CenterLocal.Z);
			double num5 = Math.Max(0.75 * double_0, h.DiameterMm * 0.5 * hsiJO26r7YQ);
			if (Math.Abs(h.AxisLocal.Y) <= 0.7)
			{
				if (!(Math.Abs(h.AxisLocal.X) > 0.65))
				{
					continue;
				}
				string item = "X_" + Math.Round(h.CenterLocal.Z / 2.0);
				if (hashSet.Add(item))
				{
					stxEU9J7b3PHg6BrNDgB stxEU9J7b3PHg6BrNDgB2 = (from lp in list_0
						where lp.Part.Kind == HtPartKind.Plate && !lp.Part.Mark.StartsWith("ST-", StringComparison.OrdinalIgnoreCase) && h.CenterLocal.X >= lp.MinU - 24.0 && h.CenterLocal.X <= lp.MaxU + 24.0 && h.CenterLocal.Z >= lp.MinD - 12.0 && h.CenterLocal.Z <= lp.MaxD + 12.0
						orderby lp.MaxU - lp.MinU
						select lp).FirstOrDefault();
					double arg = stxEU9J7b3PHg6BrNDgB2?.MinU ?? (h.CenterLocal.X - 10.0);
					double arg2 = stxEU9J7b3PHg6BrNDgB2?.MaxU ?? (h.CenterLocal.X + 10.0);
					double num6 = func(arg);
					double num7 = func(arg2);
					AddLine(drawingScene_0, num6, num4 - num5, num7, num4 - num5, "HT_net khuat", "HIDDEN");
					AddLine(drawingScene_0, num6, num4 + num5, num7, num4 + num5, "HT_net khuat", "HIDDEN");
					double num8 = Math.Max(0.75 * double_0, h.DiameterMm * 0.65 * hsiJO26r7YQ);
					double num9 = num5 * 1.65;
					RHZMLBkSvZh(drawingScene_0, num6 - num8, num4 - num9, num8, num9 * 2.0, "HT_net thay");
					RHZMLBkSvZh(drawingScene_0, num7, num4 - num9, num8, num9 * 2.0, "HT_net thay");
					AddLine(drawingScene_0, num6 - num8 - 1.2 * double_0, num4, num7 + num8 + 1.2 * double_0, num4, "HT_grid", "CENTER");
				}
			}
			else
			{
				string item2 = Math.Round(h.CenterLocal.X / 2.0) + "_" + Math.Round(h.CenterLocal.Z / 2.0);
				if (hashSet.Add(item2))
				{
					AddCircle(drawingScene_0, num3, num4, num5, "HT_net thay");
					AddLine(drawingScene_0, num3 - num5 * 1.45, num4, num3 + num5 * 1.45, num4, "HT_grid", "CENTER");
					AddLine(drawingScene_0, num3, num4 - num5 * 1.45, num3, num4 + num5 * 1.45, "HT_grid", "CENTER");
				}
			}
		}
		double arg3 = ((!flag) ? GtaJOyUGNA5 : EaCJO0FaX2e);
		D3mML9yAsa2(drawingScene_0, func(arg3), func2(stxEU9J7b3PHg6BrNDgB_0.MinD - 30.0), func2(stxEU9J7b3PHg6BrNDgB_0.MaxD + 30.0), double_0);
		double a = (flag ? (htPart_0.Section?.DepthEnd ?? 650.0) : (htPart_0.Section?.DepthStart ?? 650.0));
		double arg4 = ((!flag) ? EaCJO0FaX2e : GtaJOyUGNA5);
		double double_3 = ((!flag) ? (func(arg4) - 6.5 * double_0) : (func(arg4) + 6.5 * double_0));
		GJAMLh7khoS(drawingScene_0, func(arg4), func2(stxEU9J7b3PHg6BrNDgB_0.MinD), func(arg4), func2(stxEU9J7b3PHg6BrNDgB_0.MaxD), double_3, Math.Round(a).ToString("0", CultureInfo.InvariantCulture), "V", hsiJO26r7YQ);
		double num10 = ((!flag) ? EaCJO0FaX2e : Math.Max(EaCJO0FaX2e + 80.0, GtaJOyUGNA5 - 586.0));
		double num11 = ((!flag) ? Math.Min(GtaJOyUGNA5 - 80.0, EaCJO0FaX2e + 586.0) : GtaJOyUGNA5);
		GJAMLh7khoS(drawingScene_0, func(num10), func2(stxEU9J7b3PHg6BrNDgB_0.MinD), func(num11), func2(stxEU9J7b3PHg6BrNDgB_0.MinD), func2(stxEU9J7b3PHg6BrNDgB_0.MinD) - 4.8 * double_0, Math.Round(num11 - num10).ToString("0", CultureInfo.InvariantCulture), "H", hsiJO26r7YQ);
		QWIMLxahLwq(drawingScene_0, func((EaCJO0FaX2e + GtaJOyUGNA5) * 0.5), func2((stxEU9J7b3PHg6BrNDgB_0.MinD + stxEU9J7b3PHg6BrNDgB_0.MaxD) * 0.5), TE8JOXTNLLT + 32.0 * double_0, 72.0 * double_0, "Hàn góc 2 phía z8 (Bản bích) / z6 (Sườn ST)", double_0);
		AddText(drawingScene_0, 81.0 * double_0, 15.5 * double_0, string.Format(CultureInfo.InvariantCulture, "CHI TIẾT D1: CỤM ĐẦU THANH & SƯỜN TĂNG CỨNG [{0}] — TL 1:10", htPart_0.Mark), 1.65 * double_0, "HT_Name", "CENTER", bold: true);
		double num12 = 172.0 * double_0;
		double num13 = 44.0 * double_0;
		double num14 = 160.0;
		double num15 = 0.16 * double_0;
		double num16 = 130.0 * num15;
		double num17 = num14 * num15;
		RHZMLBkSvZh(drawingScene_0, num12 - num16 * 0.72, num13 - num17 * 0.5 - 2.2 * double_0, num16 * 1.44, 2.2 * double_0, "HT_net thay");
		RHZMLBkSvZh(drawingScene_0, num12 - num16 * 0.5, num13 - num17 * 0.5, num16, num17, "HT_net thay");
		RHZMLBkSvZh(drawingScene_0, num12 - 0.5 * double_0, num13 - num17 * 0.5, 1.0 * double_0, num17 * 0.78, "HT_net thay");
		AddLine(drawingScene_0, num12, num13 - num17 * 0.5 - 3.0 * double_0, num12, num13 + num17 * 0.5 + 2.5 * double_0, "HT_grid", "CENTER");
		double num18 = num12 - 28.0 * num15;
		double num19 = num12 + 28.0 * num15;
		double double_4 = num13 - 22.0 * num15;
		double double_5 = num13 + 42.0 * num15;
		double[] array = new double[2]
		{
			-28.0 * num15,
			28.0 * num15
		};
		foreach (double num21 in array)
		{
			double[] array2 = new double[2]
			{
				-22.0 * num15,
				42.0 * num15
			};
			foreach (double num23 in array2)
			{
				AddCircle(drawingScene_0, num12 + num21, num13 + num23, 1.15 * double_0, "HT_net thay");
				AddLine(drawingScene_0, num12 + num21 - 1.8 * double_0, num13 + num23, num12 + num21 + 1.8 * double_0, num13 + num23, "HT_grid", "CENTER");
				AddLine(drawingScene_0, num12 + num21, num13 + num23 - 1.8 * double_0, num12 + num21, num13 + num23 + 1.8 * double_0, "HT_grid", "CENTER");
			}
		}
		double num24 = num12 - num16 * 0.5;
		double double_6 = num12 + num16 * 0.5;
		double num25 = num13 - num17 * 0.5;
		double num26 = num13 + num17 * 0.5;
		GJAMLh7khoS(drawingScene_0, num24, num26, num18, num26, num26 + 3.8 * double_0, "37", "H", num15);
		GJAMLh7khoS(drawingScene_0, num18, num26, num19, num26, num26 + 3.8 * double_0, "56", "H", num15);
		GJAMLh7khoS(drawingScene_0, num19, num26, double_6, num26, num26 + 3.8 * double_0, "37", "H", num15);
		GJAMLh7khoS(drawingScene_0, num24, num26, double_6, num26, num26 + 8.0 * double_0, "130", "H", num15);
		GJAMLh7khoS(drawingScene_0, num24, double_4, num24, double_5, num24 - 3.8 * double_0, "64", "V", num15);
		GJAMLh7khoS(drawingScene_0, num24, num25, num24, num26, num24 - 8.0 * double_0, "160", "V", num15);
		AddText(drawingScene_0, num12, num25 - 5.8 * double_0, "PL-BXG (PL6x130x160 · 4 LỖ Ø14)", 1.35 * double_0, "HT_text", "CENTER", bold: true);
		double num27 = 232.0 * double_0;
		double num28 = 45.0 * double_0;
		double num29 = Math.Max(95.0, Math.Round(((htPart_0.Section?.TopFlangeWidthStart ?? 240.0) - 8.0) * 0.48));
		double num30 = Math.Max(360.0, Math.Round((htPart_0.Section?.DepthStart ?? 450.0) - 24.0));
		double num31 = 16.0 * double_0;
		double num32 = 26.0 * double_0;
		double num33 = 3.2 * double_0;
		double num34 = 3.6 * double_0;
		HNvMLGQMZDs(drawingScene_0, new Point[8]
		{
			new Point(num27 - num31 * 0.5 + num33, num28 - num32 * 0.5),
			new Point(num27 + num31 * 0.5 - num34, num28 - num32 * 0.5),
			new Point(num27 + num31 * 0.5, num28 - num32 * 0.5 + num34),
			new Point(num27 + num31 * 0.5, num28 + num32 * 0.5 - num34),
			new Point(num27 + num31 * 0.5 - num34, num28 + num32 * 0.5),
			new Point(num27 - num31 * 0.5 + num33, num28 + num32 * 0.5),
			new Point(num27 - num31 * 0.5, num28 + num32 * 0.5 - num33),
			new Point(num27 - num31 * 0.5, num28 - num32 * 0.5 + num33)
		}, bool_0: true, "HT_net thay");
		GJAMLh7khoS(drawingScene_0, num27 - num31 * 0.5, num28 + num32 * 0.5, num27 + num31 * 0.5, num28 + num32 * 0.5, num28 + num32 * 0.5 + 4.8 * double_0, num29.ToString("0", CultureInfo.InvariantCulture), "H", 1.0);
		GJAMLh7khoS(drawingScene_0, num27 + num31 * 0.5, num28 - num32 * 0.5, num27 + num31 * 0.5, num28 + num32 * 0.5, num27 + num31 * 0.5 + 5.2 * double_0, num30.ToString("0", CultureInfo.InvariantCulture), "V", 1.0);
		AddText(drawingScene_0, num27, num28 - num32 * 0.5 - 5.8 * double_0, string.Format(CultureInfo.InvariantCulture, "PHÔI SƯỜN ST (PL10x{0:0}x{1:0} · VÁT 15/25)", num29, num30), 1.35 * double_0, "HT_text", "CENTER", bold: true);
		AddText(drawingScene_0, 205.0 * double_0, 15.5 * double_0, "CHI TIẾT D2: CỤM CON BỌ XÀ GỒ & TÁCH PHÔI BẢN MÃ / SƯỜN — TL 1:10", 1.65 * double_0, "HT_Name", "CENTER", bold: true);
	}

	private static void upVMLiWYmLs(DrawingScene drawingScene_0, double double_0, List<stxEU9J7b3PHg6BrNDgB> list_0, List<nm4UKpJ7XYeGP52WdmTg> list_1, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, double double_7)
	{
		double num = 270.0 * double_0;
		double num2 = 204.0 * double_0;
		double num3 = 140.0 * double_0;
		double num4 = 82.0 * double_0;
		RHZMLBkSvZh(drawingScene_0, num, num2, num3, num4, "HT_net manh");
		double u35JO5k9Iar = double_1 * 0.5;
		double PX6JOuaOjVT = (double_4 + double_5) * 0.5;
		double mkqJO7A3jVS = (double_6 + double_7) * 0.5;
		double D2lJO1ZE345 = ((double_1 <= 3500.0) ? 1.15 : 1.45);
		Func<V3, V3> func = (V3 v) => new V3(v.X - u35JO5k9Iar, (v.Y - PX6JOuaOjVT) * D2lJO1ZE345, (v.Z - mkqJO7A3jVS) * D2lJO1ZE345);
		List<PartSolid> list = new List<PartSolid>(list_0.Count + list_1.Count);
		foreach (stxEU9J7b3PHg6BrNDgB item in list_0)
		{
			PartSolid partSolid = new PartSolid
			{
				PartId = item.LocalSolid.PartId,
				Kind = item.LocalSolid.Kind,
				Tag = item.LocalSolid.Tag
			};
			for (int num5 = 0; num5 < item.LocalSolid.Faces.Count; num5++)
			{
				SolidFace solidFace2 = item.LocalSolid.Faces[num5];
				int int_ = ((num5 < item.LocalSolid.SmoothGroups.Count) ? item.LocalSolid.SmoothGroups[num5] : 0);
				List<V3> list2 = new List<V3>(solidFace2.Vertices.Count);
				for (int num6 = 0; num6 < solidFace2.Vertices.Count; num6++)
				{
					list2.Add(func(solidFace2.Vertices[num6]));
				}
				partSolid.vMZTJ2S4Chp(list2, int_);
			}
			list.Add(partSolid);
		}
		foreach (nm4UKpJ7XYeGP52WdmTg h in list_1)
		{
			if (list_0.Any((stxEU9J7b3PHg6BrNDgB lp) => lp.Part.Kind == HtPartKind.Plate && h.CenterLocal.X >= lp.MinU - 24.0 && h.CenterLocal.X <= lp.MaxU + 24.0 && h.CenterLocal.Y >= lp.MinW - 10.0 && h.CenterLocal.Y <= lp.MaxW + 10.0 && h.CenterLocal.Z >= lp.MinD - 10.0 && h.CenterLocal.Z <= lp.MaxD + 10.0))
			{
				V3 v3_ = func(h.CenterLocal);
				V3 v3_2 = new V3(h.AxisLocal.X, h.AxisLocal.Y * D2lJO1ZE345, h.AxisLocal.Z * D2lJO1ZE345).Normalize();
				if (!(v3_2.Length >= 0.1))
				{
					v3_2 = V3.UnitX;
				}
				PlaneFrame gLyLilTJsDWwSNMTopQU_ = SolidPrimitiveBuilder.T5rTDspXVuv(v3_, v3_2);
				double radius = Math.Max(8.0, h.DiameterMm * 0.5 * D2lJO1ZE345);
				PartSolid partSolid2 = SolidPrimitiveBuilder.seOTDVidMBm(gLyLilTJsDWwSNMTopQU_, SolidPrimitiveBuilder.Circle(radius, 12), -14.0, 14.0, 1);
				partSolid2.Kind = PartKind.Bolt;
				partSolid2.PartId = "HOLE";
				list.Add(partSolid2);
			}
		}
		ViewProjectionFrame dtZql0TDrji3ljh9Mvi5_ = ViewProjectionFrame.RI3TD0Xx5id(-38.0, 26.0);
		List<DrawingSegment> list3 = SolidEdgeProjector.NIOTDqZc1Xj(list, dtZql0TDrji3ljh9Mvi5_, null);
		double num7 = double.MaxValue;
		double num8 = double.MinValue;
		double num9 = double.MaxValue;
		double num10 = double.MinValue;
		foreach (DrawingSegment item2 in list3)
		{
			if (!(item2.A.X >= num7))
			{
				num7 = item2.A.X;
			}
			if (!(item2.A.X <= num8))
			{
				num8 = item2.A.X;
			}
			if (!(item2.A.Y >= num9))
			{
				num9 = item2.A.Y;
			}
			if (!(item2.A.Y <= num10))
			{
				num10 = item2.A.Y;
			}
			if (!(item2.B.X >= num7))
			{
				num7 = item2.B.X;
			}
			if (!(item2.B.X <= num8))
			{
				num8 = item2.B.X;
			}
			if (!(item2.B.Y >= num9))
			{
				num9 = item2.B.Y;
			}
			if (item2.B.Y > num10)
			{
				num10 = item2.B.Y;
			}
		}
		if (num7 < num8 && num9 < num10)
		{
			double num11 = Math.Max(400.0, num8 - num7);
			double num12 = Math.Max(260.0, num10 - num9);
			double num13 = Math.Min((num3 - 14.0 * double_0) / num11, (num4 - 18.0 * double_0) / num12);
			double num14 = num + num3 * 0.5 - (num7 + num8) * 0.5 * num13;
			double num15 = num2 + num4 * 0.54 - (num9 + num10) * 0.5 * num13;
			foreach (DrawingSegment item3 in list3)
			{
				double x = num14 + item3.A.X * num13;
				double y = num15 + item3.A.Y * num13;
				double x2 = num14 + item3.B.X * num13;
				double y2 = num15 + item3.B.Y * num13;
				AddLine(drawingScene_0, x, y, x2, y2, "HT_net thay");
			}
		}
		AddText(drawingScene_0, num + num3 * 0.5, num2 + 4.0 * double_0, "PHỐI CẢNH 3D TỔ HỢP HÀN XƯỞNG (ISOMETRIC 3D)", 1.65 * double_0, "HT_Name", "CENTER", bold: true);
	}

	private static void leAMLe6klyg(DrawingScene drawingScene_0, double double_0, HtPart htPart_0, List<HtPart> list_0, int int_0, double double_1)
	{
		double num = 270.0 * double_0;
		double num2 = 198.0 * double_0;
		double[] array = new double[7]
		{
			10.0 * double_0,
			22.0 * double_0,
			44.0 * double_0,
			15.0 * double_0,
			17.0 * double_0,
			12.0 * double_0,
			20.0 * double_0
		};
		string[] array2 = new string[7] { "STT", "Mark", "Tiết diện / Quy cách", "Mác", "Dài", "SL", "KL (kg)" };
		double num3 = array.Sum();
		double num4 = 5.6 * double_0;
		RHZMLBkSvZh(drawingScene_0, num, num2 - num4 * 1.15, num3, num4 * 1.15, "HT_net thay");
		AddText(drawingScene_0, num + num3 * 0.5, num2 - num4 * 0.58, string.Format(CultureInfo.InvariantCulture, "BẢNG THỐNG KÊ CHI TIẾT TRONG 1 TỔ HỢP [{0}]", htPart_0.Mark), 1.75 * double_0, "HT_Name", "CENTER", bold: true);
		double num5 = num2 - num4 * 1.15;
		RHZMLBkSvZh(drawingScene_0, num, num5 - num4, num3, num4, "HT_net thay");
		double num6 = num;
		for (int i = 0; i < array2.Length; i++)
		{
			if (i > 0)
			{
				AddLine(drawingScene_0, num6, num5, num6, num5 - num4, "HT_net manh");
			}
			AddText(drawingScene_0, num6 + array[i] * 0.5, num5 - num4 * 0.5, array2[i], 1.45 * double_0, "HT_text", "CENTER", bold: true);
			num6 += array[i];
		}
		num5 -= num4;
		var list = (from g in list_0.Where((HtPart p) => !string.Equals(p.Role, "Weld", StringComparison.OrdinalIgnoreCase)).GroupBy((HtPart p) =>
			{
				bool isMain = !string.Equals(p.Id, htPart_0.Id, StringComparison.Ordinal);
				string mark = ((!string.IsNullOrWhiteSpace(p.Mark)) ? p.Mark : "PL");
				HtISection? section = p.Section;
				object obj;
				if (section != null)
				{
					obj = section.Name;
					if (obj != null)
					{
						goto IL_003e;
					}
				}
				else
				{
					obj = null;
				}
				obj = "-";
				goto IL_003e;
				IL_003e:
				HtISection? section2 = p.Section;
				object obj2;
				if (section2 != null)
				{
					obj2 = section2.Material;
					if (obj2 != null)
					{
						goto IL_006d;
					}
				}
				else
				{
					obj2 = null;
				}
				obj2 = "Q355";
				goto IL_006d;
				IL_006d:
				return new
				{
					IsMain = (isMain ? 1 : 0),
					Mark = mark,
					Profile = (string)obj,
					Material = (string)obj2,
					Len = Math.Round(p.LengthMm, 0)
				};
			})
			orderby g.Key.IsMain
			select g).ThenBy(g => g.Key.Mark, StringComparer.Ordinal).Take(14).ToList();
		int num7 = 0;
		double num8 = 0.0;
		foreach (var item in list)
		{
			num7++;
			int num9 = item.Count();
			double num10 = item.Sum((HtPart p) => p.WeightKg);
			num8 += num10;
			string[] array3 = new string[7]
			{
				num7.ToString(CultureInfo.InvariantCulture),
				item.Key.Mark,
				item.Key.Profile,
				item.Key.Material,
				item.Key.Len.ToString("0", CultureInfo.InvariantCulture),
				num9.ToString(CultureInfo.InvariantCulture),
				num10.ToString("0.1", CultureInfo.InvariantCulture)
			};
			RHZMLBkSvZh(drawingScene_0, num, num5 - num4, num3, num4, "HT_net manh");
			num6 = num;
			for (int num11 = 0; num11 < array3.Length; num11++)
			{
				if (num11 > 0)
				{
					AddLine(drawingScene_0, num6, num5, num6, num5 - num4, "HT_net manh");
				}
				AddText(drawingScene_0, num6 + array[num11] * 0.5, num5 - num4 * 0.5, array3[num11], 1.38 * double_0, "HT_text");
				num6 += array[num11];
			}
			num5 -= num4;
		}
		RHZMLBkSvZh(drawingScene_0, num, num5 - num4 * 1.1, num3, num4 * 1.1, "HT_net thay");
		AddText(drawingScene_0, num + num3 * 0.5, num5 - num4 * 0.55, string.Format(CultureInfo.InvariantCulture, "KL 1 TỔ HỢP: {0:N1} kg  ·  TỔNG ({1} BỘ): {2:N1} kg", num8, int_0, num8 * (double)int_0), 1.55 * double_0, "HT_Name", "CENTER", bold: true);
		num5 -= num4 * 1.35;
		if (num5 > 46.0 * double_0)
		{
			double double_2 = num5 - 38.0 * double_0;
			RHZMLBkSvZh(drawingScene_0, num, 38.0 * double_0, num3, double_2, "HT_net manh");
			AddText(drawingScene_0, num + 4.0 * double_0, num5 - 4.0 * double_0, "GHI CHÚ GIA CÔNG TỔ HỢP TẠI XƯỞNG:", 1.5 * double_0, "HT_Name", "LEFT", bold: true);
			AddText(drawingScene_0, num + 4.0 * double_0, num5 - 8.2 * double_0, "1. Thép tấm tổ hợp Q355B (fy = 355 MPa), que hàn E70XX / dây hàn CO2 ER70S-6.", 1.32 * double_0, "HT_text", "LEFT");
			AddText(drawingScene_0, num + 4.0 * double_0, num5 - 12.0 * double_0, "2. Đường hàn cổ cánh - bụng hàn tự động dưới lớp thuốc bảo vệ 2 phía liên tục.", 1.32 * double_0, "HT_text", "LEFT");
			AddText(drawingScene_0, num + 4.0 * double_0, num5 - 15.8 * double_0, "3. Bản đế, bản bích hàn góc z=8mm; sườn tăng cứng và con bọ xà gồ hàn góc z=6mm.", 1.32 * double_0, "HT_text", "LEFT");
			AddText(drawingScene_0, num + 4.0 * double_0, num5 - 19.6 * double_0, "4. Phun bi làm sạch đạt chuẩn Sa 2.5, sơn 1 lớp chống rỉ Alkyd/Epoxy dày 80 µm.", 1.32 * double_0, "HT_text", "LEFT");
		}
	}

	private static void GKUMLluCOnA(DrawingScene drawingScene_0, double double_0, double double_1, double double_2, string string_0, bool bool_0, double double_3)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		AddLine(drawingScene_0, double_0, double_1, double_0, double_2, "HT_grid", "CENTER");
		double num = (bool_0 ? (-1.0) : 1.0);
		double num2 = 4.2 * double_3;
		double[] array = new double[2] { double_1, double_2 };
		foreach (double num3 in array)
		{
			AddLine(drawingScene_0, double_0, num3, double_0 + num * num2, num3, "HT_Name", "SOLID", symbol: true);
			HNvMLGQMZDs(drawingScene_0, new Point[3]
			{
				new Point(double_0 + num * num2, num3),
				new Point(double_0 + num * (num2 - 1.8 * double_3), num3 - 0.9 * double_3),
				new Point(double_0 + num * (num2 - 1.8 * double_3), num3 + 0.9 * double_3)
			}, bool_0: true, "HT_Name");
		}
		AddText(drawingScene_0, double_0 + num * (num2 + 1.8 * double_3), double_2 + 0.5 * double_3, string_0, 1.85 * double_3, "HT_Name", "CENTER", bold: true);
		AddText(drawingScene_0, double_0 + num * (num2 + 1.8 * double_3), double_1 - 0.5 * double_3, string_0, 1.85 * double_3, "HT_Name", "CENTER", bold: true);
	}

	private static void o6LMLMTkQ0h(DrawingScene drawingScene_0, double double_0, double double_1, double double_2, string string_0, double double_3, bool bool_0 = false)
	{
		AddCircle(drawingScene_0, double_0, double_1, double_2, "HT_Name", "", "DASHED", symbol: true);
		if (!bool_0)
		{
			AddLine(drawingScene_0, double_0 + double_2 * 0.707, double_1 + double_2 * 0.707, double_0 + double_2 + 3.2 * double_3, double_1 + double_2 + 2.5 * double_3, "HT_Name", "SOLID", symbol: true);
			AddText(drawingScene_0, double_0 + double_2 + 3.8 * double_3, double_1 + double_2 + 2.8 * double_3, string_0, 1.55 * double_3, "HT_Name", "LEFT", bold: true);
		}
		else
		{
			AddLine(drawingScene_0, double_0 + double_2 * 0.707, double_1 - double_2 * 0.707, double_0 + double_2 + 2.8 * double_3, double_1 - double_2 - 1.6 * double_3, "HT_Name", "SOLID", symbol: true);
			AddText(drawingScene_0, double_0 + double_2 + 3.3 * double_3, double_1 - double_2 - 1.8 * double_3, string_0, 1.45 * double_3, "HT_Name", "LEFT", bold: true);
		}
	}

	private static void D3mML9yAsa2(DrawingScene drawingScene_0, double double_0, double double_1, double double_2, double double_3)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		double num = (double_1 + double_2) * 0.5;
		double num2 = 1.6 * double_3;
		HNvMLGQMZDs(drawingScene_0, new Point[6]
		{
			new Point(double_0, double_1),
			new Point(double_0, num - num2),
			new Point(double_0 - num2, num - num2 * 0.4),
			new Point(double_0 + num2, num + num2 * 0.4),
			new Point(double_0, num + num2),
			new Point(double_0, double_2)
		}, bool_0: false, "HT_net manh");
	}

	private static void QWIMLxahLwq(DrawingScene drawingScene_0, double double_0, double double_1, double double_2, double double_3, string string_0, double double_4)
	{
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		double num = Math.Max(14.0 * double_4, (double)string_0.Length * 0.95 * double_4);
		double num2 = ((double_2 < double_0) ? (-1.0) : 1.0);
		if (!(num2 >= 0.0) && double_2 - num < 24.0 * double_4)
		{
			num2 = 1.0;
		}
		AddLine(drawingScene_0, double_0, double_1, double_2, double_3, "HT_net manh", "SOLID", symbol: true);
		AddLine(drawingScene_0, double_2, double_3, double_2 + num2 * num, double_3, "HT_net manh", "SOLID", symbol: true);
		double num3 = double_2 - double_0;
		double num4 = double_3 - double_1;
		double num5 = Math.Sqrt(num3 * num3 + num4 * num4);
		if (!(num5 <= 0.001))
		{
			double num6 = num3 / num5;
			double num7 = num4 / num5;
			double num8 = 0.0 - num7;
			double num9 = num6;
			double num10 = 1.8 * double_4;
			double num11 = 0.65 * double_4;
			HNvMLGQMZDs(drawingScene_0, new Point[3]
			{
				new Point(double_0, double_1),
				new Point(double_0 + num6 * num10 + num8 * num11, double_1 + num7 * num10 + num9 * num11),
				new Point(double_0 + num6 * num10 - num8 * num11, double_1 + num7 * num10 - num9 * num11)
			}, bool_0: true, "HT_net thay");
		}
		AddText(drawingScene_0, double_2 + num2 * 1.2 * double_4, double_3 + 1.45 * double_4, string_0, 1.45 * double_4, "HT_text", (num2 <= 0.0) ? "RIGHT" : "LEFT", bold: true);
	}

	private static bool WQHMLmoLsQP(HtPart htPart_0)
	{
		string text = htPart_0.Mark ?? string.Empty;
		string text2 = htPart_0.Role ?? string.Empty;
		if (text.StartsWith("PL-BXG", StringComparison.OrdinalIgnoreCase) || text.StartsWith("PL-BV", StringComparison.OrdinalIgnoreCase) || text.IndexOf("CLEAT", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return true;
		}
		return text2.IndexOf("Cleat", StringComparison.OrdinalIgnoreCase) >= 0;
	}

	private static int fIQMLjmMGDP(HtPart htPart_0)
	{
		if (htPart_0.Kind == HtPartKind.Column || htPart_0.Kind == HtPartKind.Beam)
		{
			return 10;
		}
		if (!string.Equals(htPart_0.Role, "Weld", StringComparison.OrdinalIgnoreCase))
		{
			if (htPart_0.Mark == null || !htPart_0.Mark.StartsWith("ST-", StringComparison.OrdinalIgnoreCase))
			{
				return 20;
			}
			return 30;
		}
		return 40;
	}

	private static string HBhMLcDyf73(string? mark)
	{
		if (string.IsNullOrWhiteSpace(mark))
		{
			return "ASM";
		}
		int num = mark.IndexOf('-');
		if (num <= 0)
		{
			return mark;
		}
		return mark.Substring(0, num);
	}

	private static string qMhMLTMpMoe(HtPart htPart_0)
	{
		string text = htPart_0.Mark ?? string.Empty;
		if (text.StartsWith("CT", StringComparison.OrdinalIgnoreCase) || text.StartsWith("C-", StringComparison.OrdinalIgnoreCase) || string.Equals(htPart_0.Role, "Column", StringComparison.OrdinalIgnoreCase))
		{
			return "CỘT CHÍNH";
		}
		if (!text.StartsWith("K1", StringComparison.OrdinalIgnoreCase) && !text.StartsWith("R1", StringComparison.OrdinalIgnoreCase))
		{
			if (text.StartsWith("K2", StringComparison.OrdinalIgnoreCase) || text.StartsWith("R2", StringComparison.OrdinalIgnoreCase))
			{
				return "KÈO MÁI ĐỈNH";
			}
			if (text.StartsWith("CDH", StringComparison.OrdinalIgnoreCase) || text.StartsWith("GC", StringComparison.OrdinalIgnoreCase) || string.Equals(htPart_0.Role, "GableColumn", StringComparison.OrdinalIgnoreCase))
			{
				return "CỘT ĐẦU HỒI";
			}
			if (!text.StartsWith("TC", StringComparison.OrdinalIgnoreCase) && !text.StartsWith("ES", StringComparison.OrdinalIgnoreCase) && !string.Equals(htPart_0.Role, "EaveStrut", StringComparison.OrdinalIgnoreCase))
			{
				if (htPart_0.Kind == HtPartKind.Column)
				{
					return "CỘT THÉP";
				}
				return "DẦM / KÈO THÉP";
			}
			return "THANH CHỐNG DỌC";
		}
		return "KÈO MÁI BIÊN";
	}

	private static DrawingSheetPage knoML3MNh8A(int int_0, double double_0, string string_0, string string_1, string string_2, string string_3)
	{
		double num = 420.0 * double_0;
		double num2 = 297.0 * double_0;
		DrawingSheetPage drawingSheetPage = new DrawingSheetPage
		{
			Index = int_0,
			FrameWidth = num,
			FrameHeight = num2,
			FrameScale = double_0,
			ViewNames = { string_0 + " - " + string_1 }
		};
		DrawingScene scene = drawingSheetPage.Scene;
		RHZMLBkSvZh(scene, 0.0, 0.0, num, num2, "HT_net manh");
		double num3 = 18.0 * double_0;
		double num4 = 8.0 * double_0;
		double num5 = 394.0 * double_0;
		double double_1 = 281.0 * double_0;
		RHZMLBkSvZh(scene, num3, num4, num5, double_1, "HT_net thay");
		double num6 = 142.0 * double_0;
		double num7 = 26.0 * double_0;
		double num8 = num3 + num5 - num6;
		double num9 = num4;
		RHZMLBkSvZh(scene, num8, num9, num6, num7, "HT_net thay");
		AddLine(scene, num8, num9 + num7 * 0.52, num8 + num6, num9 + num7 * 0.52, "HT_net manh");
		AddLine(scene, num8 + num6 * 0.72, num9, num8 + num6 * 0.72, num9 + num7, "HT_net manh");
		AddText(scene, num8 + num6 * 0.36, num9 + num7 * 0.76, "DỰ ÁN: " + (string.IsNullOrWhiteSpace(string_3) ? "NHÀ XƯỞNG 2 MÁI DỐC K01" : string_3.ToUpperInvariant()), 2.0 * double_0, "HT_Name", "CENTER", bold: true);
		AddText(scene, num8 + num6 * 0.36, num9 + num7 * 0.26, string_1, 1.55 * double_0, "HT_text", "CENTER", bold: true);
		AddText(scene, num8 + num6 * 0.86, num9 + num7 * 0.76, "TL " + string_2, 1.8 * double_0, "HT_text");
		AddText(scene, num8 + num6 * 0.86, num9 + num7 * 0.26, string_0, 2.2 * double_0, "HT_Name", "CENTER", bold: true);
		drawingSheetPage.wNsT38S6K5E();
		return drawingSheetPage;
	}

	private static void zwnMLZGYb7s(DrawingSheetPage x5AtIPT3SQekUNVf6eF3_0)
	{
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		double num = Math.Max(1.0, x5AtIPT3SQekUNVf6eF3_0.FrameScale);
		int num2 = 0;
		foreach (SceneDimension soyJOKuBIci in x5AtIPT3SQekUNVf6eF3_0.Scene.Dims)
		{
			num2++;
			if (!x5AtIPT3SQekUNVf6eF3_0.Annotations.Any((SheetAnnotationLayer a) => a.Dim == soyJOKuBIci))
			{
				Rect box = ((soyJOKuBIci.Orientation == "V") ? new Rect(soyJOKuBIci.N0AsmoeEyRh - 2.5 * num, Math.Min(soyJOKuBIci.Y1, soyJOKuBIci.Y2), 5.0 * num, Math.Max(1.0, Math.Abs(soyJOKuBIci.Y2 - soyJOKuBIci.Y1))) : new Rect(Math.Min(soyJOKuBIci.X1, soyJOKuBIci.X2), soyJOKuBIci.N0AsmoeEyRh - 2.5 * num, Math.Max(1.0, Math.Abs(soyJOKuBIci.X2 - soyJOKuBIci.X1)), 5.0 * num));
				x5AtIPT3SQekUNVf6eF3_0.Annotations.Add(new SheetAnnotationLayer
				{
					Kind = AnnItemKind.Dim,
					hwDT3L0Xrdm = 0,
					Key = "ASM_DIM_" + num2.ToString(CultureInfo.InvariantCulture),
					Box = box,
					Horizontal = (soyJOKuBIci.Orientation == "H"),
					mI5T3xeVVPP = (soyJOKuBIci.Orientation == "A"),
					jHJT3ifqYgH = true,
					Dim = soyJOKuBIci
				});
			}
		}
	}

	private static void ov7MLPpBBqx(DrawingSheetPage x5AtIPT3SQekUNVf6eF3_0, int int_0, HtPart htPart_0, IList<Point> ilist_0)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < ilist_0.Count; i++)
		{
			Point val = ilist_0[i];
			Point val2 = ilist_0[(i + 1) % ilist_0.Count];
			double num = val2.X - val.X;
			double num2 = val2.Y - val.Y;
			if (!(num * num + num2 * num2 >= 0.0001))
			{
				continue;
			}
			List<PartHitRegion> partHits = x5AtIPT3SQekUNVf6eF3_0.PartHits;
			PartHitRegion partHitRegion2 = new PartHitRegion
			{
				ntmT3RguCcw = int_0,
				mKbT3Jxyt5U = (htPart_0.Id ?? string.Empty),
				Mark = (htPart_0.Mark ?? string.Empty)
			};
			HtISection? section = htPart_0.Section;
			object obj;
			if (section != null)
			{
				obj = section.Name;
				if (obj != null)
				{
					goto IL_00a1;
				}
			}
			else
			{
				obj = null;
			}
			obj = string.Empty;
			goto IL_00a1;
			IL_00a1:
			partHitRegion2.Section = (string)obj;
			partHitRegion2.Role = PartRoleDisplay.Display(htPart_0.Role);
			partHitRegion2.X1 = val.X;
			partHitRegion2.Y1 = val.Y;
			partHitRegion2.X2 = val2.X;
			partHitRegion2.Y2 = val2.Y;
			partHits.Add(partHitRegion2);
		}
	}

	private static double UtcMLRPyh5I(IList<Point> ilist_0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		double num = 0.0;
		for (int i = 0; i < ilist_0.Count; i++)
		{
			Point val = ilist_0[i];
			Point val2 = ilist_0[(i + 1) % ilist_0.Count];
			num += val.X * val2.Y - val2.X * val.Y;
		}
		return Math.Abs(num) * 0.5;
	}

	private static List<Point> vJZMLJPm2ll(List<Point> list_0, double double_0, double double_1, double double_2, double double_3)
	{
		List<Point> list_1 = list_0;
		list_1 = vhcMLDaUKGu(list_1, (Point p) => p.X >= double_0, (Point a, Point b) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return JDbMLbXe5NS(a, b, double_0);
		});
		if (list_1.Count != 0)
		{
			list_1 = vhcMLDaUKGu(list_1, (Point p) => p.X <= double_2, (Point a, Point b) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return JDbMLbXe5NS(a, b, double_2);
			});
			if (list_1.Count != 0)
			{
				list_1 = vhcMLDaUKGu(list_1, (Point p) => p.Y >= double_1, (Point a, Point b) =>
				{
					//IL_0000: Unknown result type (might be due to invalid IL or missing references)
					//IL_0001: Unknown result type (might be due to invalid IL or missing references)
					//IL_0008: Unknown result type (might be due to invalid IL or missing references)
					return oj5MLvjWfcL(a, b, double_1);
				});
				if (list_1.Count != 0)
				{
					return vhcMLDaUKGu(list_1, (Point p) => p.Y <= double_3, (Point a, Point b) =>
					{
						//IL_0000: Unknown result type (might be due to invalid IL or missing references)
						//IL_0001: Unknown result type (might be due to invalid IL or missing references)
						//IL_0008: Unknown result type (might be due to invalid IL or missing references)
						return oj5MLvjWfcL(a, b, double_3);
					});
				}
				return list_1;
			}
			return list_1;
		}
		return list_1;
	}

	private static List<Point> vhcMLDaUKGu(List<Point> list_0, Func<Point, bool> func_0, Func<Point, Point, Point> func_1)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		List<Point> list = new List<Point>();
		if (list_0.Count != 0)
		{
			Point val = list_0[list_0.Count - 1];
			bool flag = func_0(val);
			for (int i = 0; i < list_0.Count; i++)
			{
				Point val2 = list_0[i];
				bool flag2 = func_0(val2);
				if (!flag2)
				{
					if (flag)
					{
						list.Add(func_1(val, val2));
					}
				}
				else
				{
					if (!flag)
					{
						list.Add(func_1(val, val2));
					}
					list.Add(val2);
				}
				val = val2;
				flag = flag2;
			}
			return list;
		}
		return list;
	}

	private static Point JDbMLbXe5NS(Point point_0, Point point_1, double double_0)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		double num = point_1.X - point_0.X;
		double num2 = ((Math.Abs(num) >= 1E-09) ? ((double_0 - point_0.X) / num) : 0.0);
		return new Point(double_0, point_0.Y + num2 * (point_1.Y - point_0.Y));
	}

	private static Point oj5MLvjWfcL(Point point_0, Point point_1, double double_0)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		double num = point_1.Y - point_0.Y;
		double num2 = ((Math.Abs(num) >= 1E-09) ? ((double_0 - point_0.Y) / num) : 0.0);
		return new Point(point_0.X + num2 * (point_1.X - point_0.X), double_0);
	}

	private static void AddLine(DrawingScene s, double x1, double y1, double x2, double y2, string layer, string style = "SOLID", bool symbol = false)
	{
		s.Lines.Add(new SceneLine
		{
			X1 = x1,
			Y1 = y1,
			X2 = x2,
			Y2 = y2,
			Layer = layer,
			fswsmQdDQEI = style,
			Symbol = symbol
		});
	}

	private static void RHZMLBkSvZh(DrawingScene drawingScene_0, double double_0, double double_1, double double_2, double double_3, string string_0, string string_1 = "")
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		HNvMLGQMZDs(drawingScene_0, new Point[4]
		{
			new Point(double_0, double_1),
			new Point(double_0 + double_2, double_1),
			new Point(double_0 + double_2, double_1 + double_3),
			new Point(double_0, double_1 + double_3)
		}, bool_0: true, string_0, string_1);
	}

	private static void HNvMLGQMZDs(DrawingScene drawingScene_0, IList<Point> ilist_0, bool bool_0, string string_0, string string_1 = "")
	{
		ScenePolyline scenePolyline = new ScenePolyline
		{
			kjdsmf7ri0R = bool_0,
			Layer = string_0,
			Fill = string_1
		};
		scenePolyline.gl8sm2foyLO.AddRange(ilist_0);
		drawingScene_0.Polys.Add(scenePolyline);
	}

	private static void AddCircle(DrawingScene s, double cx, double cy, double r, string layer, string fill = "", string style = "SOLID", bool symbol = false)
	{
		s.Circles.Add(new SceneCircle
		{
			CX = cx,
			CY = cy,
			R = r,
			Layer = layer,
			Fill = fill,
			FYQsm1I9AK3 = style,
			Symbol = symbol
		});
	}

	private static void AddText(DrawingScene s, double x, double y, string text, double height, string layer, string align = "CENTER", bool bold = false)
	{
		s.Texts.Add(new SceneText
		{
			X = x,
			Y = y,
			Text = text,
			Height = height,
			Layer = ((!bold) ? layer : "HT_Name"),
			Align = align
		});
	}

	private static void GJAMLh7khoS(DrawingScene drawingScene_0, double double_0, double double_1, double double_2, double double_3, double double_4, string string_0, string string_1, double double_5)
	{
		drawingScene_0.Dims.Add(new SceneDimension
		{
			X1 = double_0,
			Y1 = double_1,
			X2 = double_2,
			Y2 = double_3,
			N0AsmoeEyRh = double_4,
			Text = string_0,
			Orientation = string_1,
			Layer = "HT_dim",
			XYSsmklBOOc = ((!(double_5 <= 1E-06) && !(double_5 >= 1.0)) ? (1.0 / double_5) : double_5)
		});
	}

	internal static bool BppHoiQWZYFelMqwrhCx()
	{
		return cUyIWdQW3AQ4uxQrSBVU == null;
	}
}
