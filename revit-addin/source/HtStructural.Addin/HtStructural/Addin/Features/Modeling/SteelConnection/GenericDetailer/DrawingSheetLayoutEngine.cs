using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Drawing;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer;

public static class DrawingSheetLayoutEngine
{
	private class AN3bjrhTDkyOfmNeemof
	{
		public ProjectedDrawingView V;

		public DrawingScene Scene = new DrawingScene();

		public List<SheetAnnotationLayer> hEUhTbQppQ4 = new List<SheetAnnotationLayer>();

		public List<PartHitRegion> Nu6hTvRSj78 = new List<PartHitRegion>();

		public SheetViewPlacement Jc1hTB1aHGB = new SheetViewPlacement();

		public Rect OdvhTGrTmTB = Rect.Empty;

		private static object vfuyMQyfVcHDfn70Y7YJ;

		public AN3bjrhTDkyOfmNeemof()
		{
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		}

		internal static bool XUA0eqyfnobpF2KtQW2B()
		{
			return vfuyMQyfVcHDfn70Y7YJ == null;
		}
	}

	private class Group
	{
		public List<AN3bjrhTDkyOfmNeemof> XvphTh6UOUv = new List<AN3bjrhTDkyOfmNeemof>();

		public List<Vector> oVxhTwYhaLn = new List<Vector>();

		public Rect fnVhTQL2lgX = Rect.Empty;

		internal static object vuTJYbyfHUXaT1EfOJKo;

		public Group()
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		}

		internal static bool gsNrpYyfUj53S4nVY0Kp()
		{
			return vuTJYbyfHUXaT1EfOJKo == null;
		}
	}

	private sealed class UxjrkfhT6NHReIMGuNeK
	{
		public DrawingTag srLhTrD4neg = new DrawingTag();

		public string Text = string.Empty;

		public bool Weld;

		public Point A0;

		public Point A;

		public Point j2dhTXOKwDm;

		public double W;

		public double H;

		public bool I8ihT0t5Yf7;

		public Rect bE4hT23mE0D;

		public Rect l0fhTfHXHdq;

		public Rect Box;

		private static object rRwVMqyfC51XRqdrHBvx;

		internal static bool i35QgqyfiTSiPd8MO8bf()
		{
			return rRwVMqyfC51XRqdrHBvx == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass18_0
	{
		public HashSet<AN3bjrhTDkyOfmNeemof> M0phTWhxEnK;

		public List<DrawingSheetPage> y65hT8Fw6C0;

		public double qVOhT59MCsD;

		public double F;

		public double d5shTuDWYSy;

		public DrawingSheetSettings YblhT1tBgRb;

		public DrawingSheetPage jh2hT7frgub;

		public double SNshTOKT9fB;

		public double WbKhTqYBUOQ;

		public double F5AhTg3nG3p;

		public Rect fkKhTaRc9EK;

		public double CgrhTKG7vSL;

		internal static _003C_003Ec__DisplayClass18_0 qjWg6xyfx0SofNmtcInZ;

		internal DrawingSheetPage z3ZhTIEkCZ5()
		{
			DrawingSheetPage drawingSheetPage = new DrawingSheetPage
			{
				Index = y65hT8Fw6C0.Count + 1,
				FrameWidth = qVOhT59MCsD * F,
				FrameHeight = d5shTuDWYSy * F,
				FrameScale = F
			};
			y65hT8Fw6C0.Add(drawingSheetPage);
			return drawingSheetPage;
		}

		internal void HQAhTyhiFWk(DrawingSheetPage targetPage, Group g, double targetX, double targetTop)
		{
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			double num = targetX - g.fnVhTQL2lgX.Left;
			double num2 = targetTop - g.fnVhTQL2lgX.Bottom;
			for (int i = 0; i < g.XvphTh6UOUv.Count; i++)
			{
				AN3bjrhTDkyOfmNeemof aN3bjrhTDkyOfmNeemof = g.XvphTh6UOUv[i];
				string text = "V|" + aN3bjrhTDkyOfmNeemof.V.Def.Name;
				aN3bjrhTDkyOfmNeemof.Jc1hTB1aHGB.lfqT36P49bV = text;
				Vector val = g.oVxhTwYhaLn[i];
				double num3 = num + val.X;
				val = g.oVxhTwYhaLn[i];
				double num4 = num2 + val.Y;
				if (YblhT1tBgRb.BlockOffsets != null && YblhT1tBgRb.BlockOffsets.TryGetValue(text, out var value))
				{
					num3 += value.X * F;
					num4 += value.Y * F;
				}
				WuvTZh3NO0S(targetPage, aN3bjrhTDkyOfmNeemof, num3, num4);
			}
		}

		internal void uC6hTSQYZ5r(List<Group> targetGroups, bool startOnFreshPage, bool avoidBomOnPage1, bool allowNewPage)
		{
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			if (targetGroups.Count == 0)
			{
				return;
			}
			if (startOnFreshPage && jh2hT7frgub.Placements.Count > 0)
			{
				jh2hT7frgub = z3ZhTIEkCZ5();
			}
			double num = SNshTOKT9fB;
			double num2 = WbKhTqYBUOQ;
			double num3 = 0.0;
			foreach (Group targetGroup in targetGroups)
			{
				double width = targetGroup.fnVhTQL2lgX.Width;
				double height = targetGroup.fnVhTQL2lgX.Height;
				if (!(num + width <= F5AhTg3nG3p) && num > SNshTOKT9fB)
				{
					num = SNshTOKT9fB;
					num2 -= num3 + 10.0 * F;
					num3 = 0.0;
				}
				if (avoidBomOnPage1 && jh2hT7frgub.Index == 1 && !fkKhTaRc9EK.IsEmpty)
				{
					Rect val = new Rect(num, num2 - height, width, height);
					if (val.IntersectsWith(fkKhTaRc9EK) && num > SNshTOKT9fB)
					{
						num = SNshTOKT9fB;
						num2 -= num3 + 10.0 * F;
						num3 = 0.0;
					}
					val = new Rect(num, num2 - height, width, height);
					if ((val.IntersectsWith(fkKhTaRc9EK) && num2 < WbKhTqYBUOQ) & allowNewPage)
					{
						jh2hT7frgub = z3ZhTIEkCZ5();
						num = SNshTOKT9fB;
						num2 = WbKhTqYBUOQ;
						num3 = 0.0;
					}
				}
				if ((num2 - height < CgrhTKG7vSL && num2 < WbKhTqYBUOQ) & allowNewPage)
				{
					jh2hT7frgub = z3ZhTIEkCZ5();
					num = SNshTOKT9fB;
					num2 = WbKhTqYBUOQ;
					num3 = 0.0;
				}
				HQAhTyhiFWk(jh2hT7frgub, targetGroup, num, num2);
				num += width + 10.0 * F;
				num3 = Math.Max(num3, height);
			}
		}

		internal static bool dgtEnRyfmseEMtNA3btX()
		{
			return qjWg6xyfx0SofNmtcInZ == null;
		}
	}

	private const double MarginLeft = 25.0;

	private const double MarginRight = 10.0;

	private const double MarginTop = 10.0;

	private const double MarginBottom = 40.0;

	public const string LayerName = "HT_Name";

	internal static object E6ZZ7qrMzj8mh8je8hs6;

	public static List<DrawingSheetPage> OCST3prSsYo(IList<ProjectedDrawingView> ilist_0, DrawingSheetSettings drawingSheetSettings_0, object object_1, ConnectionBomResult? bom = null)
	{
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_0354: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_058c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0591: Unknown result type (might be due to invalid IL or missing references)
		//IL_0599: Unknown result type (might be due to invalid IL or missing references)
		//IL_059e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0628: Unknown result type (might be due to invalid IL or missing references)
		//IL_062d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0674: Unknown result type (might be due to invalid IL or missing references)
		//IL_0679: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass18_0 obj = new _003C_003Ec__DisplayClass18_0();
		obj.YblhT1tBgRb = drawingSheetSettings_0;
		obj.YblhT1tBgRb.GetPaperSize(out obj.qVOhT59MCsD, out obj.d5shTuDWYSy);
		obj.F = Math.Max(1, obj.YblhT1tBgRb.FrameScale);
		double num = RlJT3tIWRG9();
		double num2 = aGeT3zZjYvx();
		List<AN3bjrhTDkyOfmNeemof> list = new List<AN3bjrhTDkyOfmNeemof>();
		foreach (ProjectedDrawingView item in ilist_0)
		{
			if (!item.IsEmpty)
			{
				list.Add(DQOTZVY4tkY(item, obj.YblhT1tBgRb, obj.F, num, num2));
			}
		}
		List<Group> list2 = new List<Group>();
		List<Group> list3 = new List<Group>();
		obj.M0phTWhxEnK = new HashSet<AN3bjrhTDkyOfmNeemof>();
		AN3bjrhTDkyOfmNeemof aN3bjrhTDkyOfmNeemof = list.FirstOrDefault((AN3bjrhTDkyOfmNeemof b) => b.V.Def.Kind == DrawingViewKind.Front && !b.V.Def.IsSection && !VNHTZwprALR((ProjectedDrawingView)(object)b));
		if (aN3bjrhTDkyOfmNeemof != null)
		{
			_003C_003Ec__DisplayClass18_0 Mx2hToB8CJW = obj;
			Group obj2 = new Group();
			obj2.XvphTh6UOUv.Add(aN3bjrhTDkyOfmNeemof);
			obj2.oVxhTwYhaLn.Add(new Vector(0.0, 0.0));
			Mx2hToB8CJW.M0phTWhxEnK.Add(aN3bjrhTDkyOfmNeemof);
			double s = aN3bjrhTDkyOfmNeemof.V.Def.Scale;
			bool flag = Mx2hToB8CJW.YblhT1tBgRb.Projection != "A";
			AN3bjrhTDkyOfmNeemof aN3bjrhTDkyOfmNeemof2 = list.FirstOrDefault((AN3bjrhTDkyOfmNeemof b) => !Mx2hToB8CJW.M0phTWhxEnK.Contains(b) && b.V.Def.Kind == DrawingViewKind.Right && !b.V.Def.IsSection && (double)b.V.Def.Scale == s && !VNHTZwprALR((ProjectedDrawingView)(object)b));
			if (aN3bjrhTDkyOfmNeemof2 != null)
			{
				double num3 = (aN3bjrhTDkyOfmNeemof2.V.c36TcwtgaPv - aN3bjrhTDkyOfmNeemof.V.c36TcwtgaPv) * aN3bjrhTDkyOfmNeemof.Jc1hTB1aHGB.K;
				double num4 = ((!flag) ? (aN3bjrhTDkyOfmNeemof.OdvhTGrTmTB.Right + 10.0 * Mx2hToB8CJW.F - aN3bjrhTDkyOfmNeemof2.OdvhTGrTmTB.Left) : (aN3bjrhTDkyOfmNeemof.OdvhTGrTmTB.Left - 10.0 * Mx2hToB8CJW.F - aN3bjrhTDkyOfmNeemof2.OdvhTGrTmTB.Right));
				obj2.XvphTh6UOUv.Add(aN3bjrhTDkyOfmNeemof2);
				obj2.oVxhTwYhaLn.Add(new Vector(num4, num3));
				Mx2hToB8CJW.M0phTWhxEnK.Add(aN3bjrhTDkyOfmNeemof2);
			}
			AN3bjrhTDkyOfmNeemof aN3bjrhTDkyOfmNeemof3 = list.FirstOrDefault((AN3bjrhTDkyOfmNeemof b) => !Mx2hToB8CJW.M0phTWhxEnK.Contains(b) && b.V.Def.Kind == DrawingViewKind.Top && !b.V.Def.IsSection && (double)b.V.Def.Scale == s && !VNHTZwprALR((ProjectedDrawingView)(object)b));
			if (aN3bjrhTDkyOfmNeemof3 != null)
			{
				double num5 = (aN3bjrhTDkyOfmNeemof3.V.nZdTchQkt5i - aN3bjrhTDkyOfmNeemof.V.nZdTchQkt5i) * aN3bjrhTDkyOfmNeemof.Jc1hTB1aHGB.K;
				double num6 = ((!flag) ? (aN3bjrhTDkyOfmNeemof.OdvhTGrTmTB.Bottom + 10.0 * Mx2hToB8CJW.F - aN3bjrhTDkyOfmNeemof3.OdvhTGrTmTB.Top) : (aN3bjrhTDkyOfmNeemof.OdvhTGrTmTB.Top - 10.0 * Mx2hToB8CJW.F - aN3bjrhTDkyOfmNeemof3.OdvhTGrTmTB.Bottom));
				obj2.XvphTh6UOUv.Add(aN3bjrhTDkyOfmNeemof3);
				obj2.oVxhTwYhaLn.Add(new Vector(num5, num6));
				Mx2hToB8CJW.M0phTWhxEnK.Add(aN3bjrhTDkyOfmNeemof3);
			}
			for (int num7 = 0; num7 < obj2.XvphTh6UOUv.Count; num7++)
			{
				Rect odvhTGrTmTB = obj2.XvphTh6UOUv[num7].OdvhTGrTmTB;
				odvhTGrTmTB.Offset(obj2.oVxhTwYhaLn[num7]);
				obj2.fnVhTQL2lgX.Union(odvhTGrTmTB);
			}
			list2.Add(obj2);
		}
		foreach (AN3bjrhTDkyOfmNeemof item2 in list)
		{
			if (!obj.M0phTWhxEnK.Contains(item2))
			{
				Group obj3 = new Group();
				obj3.XvphTh6UOUv.Add(item2);
				obj3.oVxhTwYhaLn.Add(new Vector(0.0, 0.0));
				obj3.fnVhTQL2lgX = item2.OdvhTGrTmTB;
				if (!VNHTZwprALR((ProjectedDrawingView)(object)item2))
				{
					list2.Add(obj3);
				}
				else
				{
					list3.Add(obj3);
				}
			}
		}
		obj.y65hT8Fw6C0 = new List<DrawingSheetPage>();
		obj.SNshTOKT9fB = 25.0 * obj.F;
		obj.F5AhTg3nG3p = (obj.qVOhT59MCsD - 10.0) * obj.F;
		obj.WbKhTqYBUOQ = (obj.d5shTuDWYSy - 10.0) * obj.F;
		obj.CgrhTKG7vSL = 40.0 * obj.F;
		obj.jh2hT7frgub = obj.z3ZhTIEkCZ5();
		obj.fkKhTaRc9EK = Rect.Empty;
		if (obj.YblhT1tBgRb.ShowBomTable && bom != null && bom.Rows.Count > 0)
		{
			AN3bjrhTDkyOfmNeemof aN3bjrhTDkyOfmNeemof4 = new AN3bjrhTDkyOfmNeemof
			{
				V = new ProjectedDrawingView
				{
					Def = new DrawingViewDef
					{
						Name = "BẢNG THỐNG KÊ VẬT TƯ"
					},
					ViewIndex = -100
				}
			};
			obj.fkKhTaRc9EK = ConnectionBomBuilder.nI0TT8vNCde(aN3bjrhTDkyOfmNeemof4.Scene, bom, obj.F5AhTg3nG3p, obj.CgrhTKG7vSL, obj.F, num, num2);
			aN3bjrhTDkyOfmNeemof4.OdvhTGrTmTB = obj.fkKhTaRc9EK;
			aN3bjrhTDkyOfmNeemof4.Jc1hTB1aHGB = new SheetViewPlacement
			{
				JiVT3QQGQI8 = -100,
				lfqT36P49bV = "__BOM__",
				lBET3rWG4Ne = true,
				uJWT3XIls78 = aN3bjrhTDkyOfmNeemof4.V.Def,
				SufT30BaJOO = 0.0,
				ugcT32IDRCI = 0.0,
				K = 1.0,
				Width = obj.fkKhTaRc9EK.Width,
				Height = obj.fkKhTaRc9EK.Height,
				x5IT3yhYw7K = obj.fkKhTaRc9EK
			};
			double double_ = 0.0;
			double double_2 = 0.0;
			if (obj.YblhT1tBgRb.BlockOffsets != null && obj.YblhT1tBgRb.BlockOffsets.TryGetValue("__BOM__", out var value))
			{
				double_ = value.X * obj.F;
				double_2 = value.Y * obj.F;
			}
			WuvTZh3NO0S(obj.jh2hT7frgub, aN3bjrhTDkyOfmNeemof4, double_, double_2, bool_0: false);
			obj.fkKhTaRc9EK = aN3bjrhTDkyOfmNeemof4.Jc1hTB1aHGB.x5IT3yhYw7K;
		}
		obj.uC6hTSQYZ5r(list2, startOnFreshPage: false, avoidBomOnPage1: true, obj.YblhT1tBgRb.SeparatePlateShopSheet);
		if (list3.Count > 0)
		{
			if (!obj.YblhT1tBgRb.SeparatePlateShopSheet)
			{
				DrawingSheetPage drawingSheetPage = obj.y65hT8Fw6C0[0];
				double num8 = obj.SNshTOKT9fB;
				double num9 = obj.WbKhTqYBUOQ;
				foreach (SheetViewPlacement placement in drawingSheetPage.Placements)
				{
					if (!placement.lBET3rWG4Ne)
					{
						if (!(placement.x5IT3yhYw7K.Right <= num8))
						{
							num8 = placement.x5IT3yhYw7K.Right;
						}
						if (placement.x5IT3yhYw7K.Top < num9)
						{
							num9 = placement.x5IT3yhYw7K.Top;
						}
					}
				}
				double num10 = num8 + 8.0 * obj.F;
				double num11 = (obj.fkKhTaRc9EK.IsEmpty ? obj.CgrhTKG7vSL : (obj.fkKhTaRc9EK.Bottom + 6.0 * obj.F));
				double num12 = num10;
				double num13 = obj.WbKhTqYBUOQ;
				double num14 = 0.0;
				bool flag2 = false;
				foreach (Group item3 in list3)
				{
					double width = item3.fnVhTQL2lgX.Width;
					double height = item3.fnVhTQL2lgX.Height;
					if (flag2)
					{
						double num15 = (obj.fkKhTaRc9EK.IsEmpty ? obj.F5AhTg3nG3p : (obj.fkKhTaRc9EK.Left - 6.0 * obj.F));
						if (!(num12 + width <= num15) && num12 > obj.SNshTOKT9fB)
						{
							num12 = obj.SNshTOKT9fB;
							num13 = Math.Max(obj.CgrhTKG7vSL + height, num13 - (num14 + 5.0 * obj.F));
							num14 = 0.0;
						}
					}
					else
					{
						if (!(num12 + width <= obj.F5AhTg3nG3p + 12.0 * obj.F) && num12 > num10)
						{
							num12 = num10;
							num13 -= num14 + 6.0 * obj.F;
							num14 = 0.0;
						}
						if (!(num12 + width <= obj.F5AhTg3nG3p + 12.0 * obj.F) || (num13 - height < num11 && num13 < obj.WbKhTqYBUOQ))
						{
							flag2 = true;
							num12 = obj.SNshTOKT9fB;
							num13 = Math.Max(obj.CgrhTKG7vSL + height, num9 - 6.0 * obj.F);
							num14 = 0.0;
						}
					}
					obj.HQAhTyhiFWk(drawingSheetPage, item3, num12, num13);
					num12 += width + 6.0 * obj.F;
					num14 = Math.Max(num14, height);
				}
			}
			else
			{
				obj.uC6hTSQYZ5r(list3, list2.Count > 0, avoidBomOnPage1: false, allowNewPage: true);
			}
		}
		if (list.Count == 0)
		{
			obj.y65hT8Fw6C0[0].ViewNames.Add("(trống)");
		}
		return obj.y65hT8Fw6C0;
	}

	private static double RlJT3tIWRG9()
	{
		try
		{
			return RevitDraftingRenderer.BaseTextMm;
		}
		catch
		{
			return 2.0;
		}
	}

	private static double aGeT3zZjYvx()
	{
		try
		{
			return RevitDraftingRenderer.TitleTextMm;
		}
		catch
		{
			return 3.0;
		}
	}

	private static AN3bjrhTDkyOfmNeemof DQOTZVY4tkY(ProjectedDrawingView projectedDrawingView_0, DrawingSheetSettings drawingSheetSettings_0, double double_0, double double_1, double double_2)
	{
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0572: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_062d: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0701: Unknown result type (might be due to invalid IL or missing references)
		//IL_071e: Unknown result type (might be due to invalid IL or missing references)
		//IL_078a: Unknown result type (might be due to invalid IL or missing references)
		//IL_078c: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07db: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1797: Unknown result type (might be due to invalid IL or missing references)
		//IL_179c: Unknown result type (might be due to invalid IL or missing references)
		//IL_17b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_17b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_17c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bdb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c24: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c45: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c50: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a5f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a61: Unknown result type (might be due to invalid IL or missing references)
		//IL_0942: Unknown result type (might be due to invalid IL or missing references)
		//IL_0989: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e01: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e48: Unknown result type (might be due to invalid IL or missing references)
		//IL_1953: Unknown result type (might be due to invalid IL or missing references)
		//IL_17f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a16: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a2c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a31: Unknown result type (might be due to invalid IL or missing references)
		//IL_1aa3: Unknown result type (might be due to invalid IL or missing references)
		//IL_17fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1801: Unknown result type (might be due to invalid IL or missing references)
		//IL_1803: Unknown result type (might be due to invalid IL or missing references)
		//IL_180a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c43: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c50: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c5b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1364: Unknown result type (might be due to invalid IL or missing references)
		//IL_09fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a03: Unknown result type (might be due to invalid IL or missing references)
		//IL_18cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_18ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_1965: Unknown result type (might be due to invalid IL or missing references)
		//IL_196a: Unknown result type (might be due to invalid IL or missing references)
		//IL_18e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_18eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_14b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_14b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_14d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_150b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1939: Unknown result type (might be due to invalid IL or missing references)
		//IL_1759: Unknown result type (might be due to invalid IL or missing references)
		//IL_1510: Unknown result type (might be due to invalid IL or missing references)
		//IL_192b: Unknown result type (might be due to invalid IL or missing references)
		//IL_15ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_15af: Unknown result type (might be due to invalid IL or missing references)
		//IL_15b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_15b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_15bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_15bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_1760: Unknown result type (might be due to invalid IL or missing references)
		//IL_1600: Unknown result type (might be due to invalid IL or missing references)
		//IL_1605: Unknown result type (might be due to invalid IL or missing references)
		double num = Math.Max(1, projectedDrawingView_0.Def.Scale);
		double k = double_0 / num;
		AN3bjrhTDkyOfmNeemof aN3bjrhTDkyOfmNeemof = new AN3bjrhTDkyOfmNeemof
		{
			V = projectedDrawingView_0
		};
		aN3bjrhTDkyOfmNeemof.Jc1hTB1aHGB = new SheetViewPlacement
		{
			JiVT3QQGQI8 = projectedDrawingView_0.ViewIndex,
			uJWT3XIls78 = projectedDrawingView_0.Def,
			SufT30BaJOO = 0.0,
			ugcT32IDRCI = 0.0,
			K = k,
			XBKT3fr89jI = projectedDrawingView_0.nZdTchQkt5i,
			hwsT3ID7vAx = projectedDrawingView_0.c36TcwtgaPv,
			Width = projectedDrawingView_0.Width,
			Height = projectedDrawingView_0.Height
		};
		DrawingScene LCAhTA5tE4A = aN3bjrhTDkyOfmNeemof.Scene;
		List<Point[]> FhnhTFUx5jm = new List<Point[]>();
		foreach (DrawingSegment segment in projectedDrawingView_0.Segments)
		{
			zB6TZ6EeQXN(segment.A, segment.B, (!segment.Hidden) ? "HT_net thay" : "HT_net khuat");
			if (!string.IsNullOrEmpty(segment.gcTTDyMJ6cp) && !segment.Hidden)
			{
				Point val = lPYTZQXInFn(segment.A);
				Point val2 = lPYTZQXInFn(segment.B);
				Vector val3 = val - val2;
				if (val3.Length >= 0.001)
				{
					aN3bjrhTDkyOfmNeemof.Nu6hTvRSj78.Add(new PartHitRegion
					{
						ntmT3RguCcw = projectedDrawingView_0.ViewIndex,
						mKbT3Jxyt5U = segment.gcTTDyMJ6cp,
						Mark = segment.gcTTDyMJ6cp,
						X1 = val.X,
						Y1 = val.Y,
						X2 = val2.X,
						Y2 = val2.Y,
						T4IT3DasnWY = new Rect(Math.Min(val.X, val2.X) - 1.5, Math.Min(val.Y, val2.Y) - 1.5, Math.Abs(val2.X - val.X) + 3.0, Math.Abs(val2.Y - val.Y) + 3.0)
					});
				}
			}
		}
		foreach (V2[] hatchLine in projectedDrawingView_0.HatchLines)
		{
			zB6TZ6EeQXN(hatchLine[0], hatchLine[1], "HT_Hatch", bool_0: false, "SOLID", bool_1: false);
		}
		foreach (V2[] centerLine in projectedDrawingView_0.CenterLines)
		{
			zB6TZ6EeQXN(centerLine[0], centerLine[1], "HT_grid", bool_0: true, "CENTER", bool_1: false);
		}
		foreach (V2[] symbolLine in projectedDrawingView_0.SymbolLines)
		{
			zB6TZ6EeQXN(symbolLine[0], symbolLine[1], "HT_net thay");
		}
		foreach (V2[] symbolThinLine in projectedDrawingView_0.SymbolThinLines)
		{
			zB6TZ6EeQXN(symbolThinLine[0], symbolThinLine[1], "HT_net manh", bool_0: true);
		}
		foreach (V2[] weldLine in projectedDrawingView_0.WeldLines)
		{
			zB6TZ6EeQXN(weldLine[0], weldLine[1], "HT_net manh", bool_0: true);
		}
		foreach (DrawingCircle symbolCircle in projectedDrawingView_0.SymbolCircles)
		{
			Point val4 = lPYTZQXInFn(symbolCircle.C);
			LCAhTA5tE4A.Circles.Add(new SceneCircle
			{
				CX = val4.X,
				CY = val4.Y,
				R = symbolCircle.R * k,
				Layer = "HT_net thay"
			});
		}
		foreach (List<V2> breakLine in projectedDrawingView_0.BreakLines)
		{
			ScenePolyline scenePolyline = new ScenePolyline
			{
				kjdsmf7ri0R = false,
				Layer = "HT_net manh",
				Symbol = true
			};
			foreach (V2 item in breakLine)
			{
				scenePolyline.gl8sm2foyLO.Add(lPYTZQXInFn(item));
			}
			LCAhTA5tE4A.Polys.Add(scenePolyline);
		}
		foreach (List<V2> weldFill in projectedDrawingView_0.WeldFills)
		{
			ScenePolyline scenePolyline2 = new ScenePolyline
			{
				kjdsmf7ri0R = true,
				Layer = "HT_Hatch",
				Fill = "#9AA0B0",
				Symbol = true
			};
			foreach (V2 item2 in weldFill)
			{
				scenePolyline2.gl8sm2foyLO.Add(lPYTZQXInFn(item2));
			}
			LCAhTA5tE4A.Polys.Add(scenePolyline2);
		}
		Rect val5 = new Rect(0.0, 0.0, projectedDrawingView_0.Width * k, projectedDrawingView_0.Height * k);
		Rect rect_ = val5;
		List<Rect> list = new List<Rect>();
		foreach (SectionCallout sectionCallout in projectedDrawingView_0.SectionCallouts)
		{
			FgBTZvnLxrK(LCAhTA5tE4A, lPYTZQXInFn(sectionCallout.t7XTcLCUgcn), lPYTZQXInFn(sectionCallout.P1), new Vector(sectionCallout.XboTcC0Q9CI.X, sectionCallout.XboTcC0Q9CI.Y), sectionCallout.Code, double_2 * double_0, double_0, ref rect_);
		}
		bool flag;
		double num2 = ((!(flag = projectedDrawingView_0.Def.Name != null && projectedDrawingView_0.Def.Name.StartsWith("BẢN MÃ", StringComparison.OrdinalIgnoreCase))) ? 8.0 : 4.2);
		double num3 = ((!flag) ? 7.0 : 3.8);
		Rect rect_2 = val5;
		List<SceneDimension> list2 = new List<SceneDimension>();
		foreach (DrawingDimension dim in projectedDrawingView_0.Dims)
		{
			Point val6 = lPYTZQXInFn(dim.A);
			Point val7 = lPYTZQXInFn(dim.B);
			SceneDimension iwGfUosmEKvn1UoNYvB9 = new SceneDimension
			{
				X1 = val6.X,
				Y1 = val6.Y,
				X2 = val7.X,
				Y2 = val7.Y,
				Layer = "HT_dim",
				XYSsmklBOOc = 1.0 / k
			};
			if (!string.IsNullOrWhiteSpace(dim.Text))
			{
				iwGfUosmEKvn1UoNYvB9.Text = dim.Text;
			}
			double num4 = (num2 + num3 * (double)dim.Level) * double_0;
			Rect val8;
			Rect val9;
			if (!dim.dFVTNkxrAsc)
			{
				if (!dim.Horizontal)
				{
					if (Math.Abs(val7.Y - val6.Y) < 0.001)
					{
						continue;
					}
					iwGfUosmEKvn1UoNYvB9.Orientation = "V";
					double num5 = ((dim.Side <= 0) ? (val5.Left - num4) : (val5.Right + num4));
					iwGfUosmEKvn1UoNYvB9.N0AsmoeEyRh = (dim.dBNTNFJ4PV8.HasValue ? ((dim.dBNTNFJ4PV8.Value - projectedDrawingView_0.nZdTchQkt5i) * k) : num5);
					double x = val6.X;
					double x2 = val7.X;
					if (!flag)
					{
						if (drawingSheetSettings_0.TrimDimExtensions)
						{
							double num6 = Math.Max(1.0, drawingSheetSettings_0.DimTailMm) * double_0;
							double num7 = 0.5 * (val6.X + val7.X);
							iwGfUosmEKvn1UoNYvB9.X2 = (iwGfUosmEKvn1UoNYvB9.X1 = ((!(iwGfUosmEKvn1UoNYvB9.N0AsmoeEyRh < num7)) ? (iwGfUosmEKvn1UoNYvB9.N0AsmoeEyRh - num6) : (iwGfUosmEKvn1UoNYvB9.N0AsmoeEyRh + num6)));
							x2 = (x = ((!(num5 < num7)) ? (num5 - num6) : (num5 + num6)));
						}
					}
					else
					{
						double num8 = 0.8 * double_0;
						double num9 = (num2 + num3 * (double)dim.Level + 3.2) * double_0;
						double num10 = ((!(iwGfUosmEKvn1UoNYvB9.N0AsmoeEyRh < val6.X)) ? 1.0 : (-1.0));
						double num11 = ((iwGfUosmEKvn1UoNYvB9.N0AsmoeEyRh < val7.X) ? (-1.0) : 1.0);
						iwGfUosmEKvn1UoNYvB9.X1 = ((Math.Abs(iwGfUosmEKvn1UoNYvB9.N0AsmoeEyRh - val6.X) <= num9) ? (val6.X + num10 * num8) : (iwGfUosmEKvn1UoNYvB9.N0AsmoeEyRh - num10 * num9));
						iwGfUosmEKvn1UoNYvB9.X2 = ((Math.Abs(iwGfUosmEKvn1UoNYvB9.N0AsmoeEyRh - val7.X) <= num9) ? (val7.X + num11 * num8) : (iwGfUosmEKvn1UoNYvB9.N0AsmoeEyRh - num11 * num9));
						x = iwGfUosmEKvn1UoNYvB9.X1;
						x2 = iwGfUosmEKvn1UoNYvB9.X2;
					}
					val8 = new Rect(iwGfUosmEKvn1UoNYvB9.N0AsmoeEyRh - 3.0 * double_0, Math.Min(val6.Y, val7.Y), 4.5 * double_0, Math.Abs(val7.Y - val6.Y));
					val9 = new Rect(num5 - 3.0 * double_0, Math.Min(val6.Y, val7.Y), 4.5 * double_0, Math.Abs(val7.Y - val6.Y));
					if (!dim.G67TNAmbY69)
					{
						list2.Add(new SceneDimension
						{
							X1 = x,
							Y1 = val6.Y,
							X2 = x2,
							Y2 = val7.Y,
							N0AsmoeEyRh = num5,
							Orientation = "V"
						});
					}
				}
				else
				{
					if (Math.Abs(val7.X - val6.X) < 0.001)
					{
						continue;
					}
					iwGfUosmEKvn1UoNYvB9.Orientation = "H";
					double num12 = ((dim.Side <= 0) ? (val5.Top - num4) : (val5.Bottom + num4));
					iwGfUosmEKvn1UoNYvB9.N0AsmoeEyRh = ((!dim.dBNTNFJ4PV8.HasValue) ? num12 : ((dim.dBNTNFJ4PV8.Value - projectedDrawingView_0.c36TcwtgaPv) * k));
					double y = val6.Y;
					double y2 = val7.Y;
					if (flag)
					{
						double num13 = 0.8 * double_0;
						double num14 = (num2 + num3 * (double)dim.Level + 3.2) * double_0;
						double num15 = ((!(iwGfUosmEKvn1UoNYvB9.N0AsmoeEyRh < val6.Y)) ? 1.0 : (-1.0));
						double num16 = ((iwGfUosmEKvn1UoNYvB9.N0AsmoeEyRh < val7.Y) ? (-1.0) : 1.0);
						iwGfUosmEKvn1UoNYvB9.Y1 = ((Math.Abs(iwGfUosmEKvn1UoNYvB9.N0AsmoeEyRh - val6.Y) <= num14) ? (val6.Y + num15 * num13) : (iwGfUosmEKvn1UoNYvB9.N0AsmoeEyRh - num15 * num14));
						iwGfUosmEKvn1UoNYvB9.Y2 = ((Math.Abs(iwGfUosmEKvn1UoNYvB9.N0AsmoeEyRh - val7.Y) <= num14) ? (val7.Y + num16 * num13) : (iwGfUosmEKvn1UoNYvB9.N0AsmoeEyRh - num16 * num14));
						y = iwGfUosmEKvn1UoNYvB9.Y1;
						y2 = iwGfUosmEKvn1UoNYvB9.Y2;
					}
					else if (drawingSheetSettings_0.TrimDimExtensions)
					{
						double num17 = Math.Max(1.0, drawingSheetSettings_0.DimTailMm) * double_0;
						double num18 = 0.5 * (val6.Y + val7.Y);
						iwGfUosmEKvn1UoNYvB9.Y2 = (iwGfUosmEKvn1UoNYvB9.Y1 = ((iwGfUosmEKvn1UoNYvB9.N0AsmoeEyRh < num18) ? (iwGfUosmEKvn1UoNYvB9.N0AsmoeEyRh + num17) : (iwGfUosmEKvn1UoNYvB9.N0AsmoeEyRh - num17)));
						y2 = (y = ((num12 < num18) ? (num12 + num17) : (num12 - num17)));
					}
					val8 = new Rect(Math.Min(val6.X, val7.X), iwGfUosmEKvn1UoNYvB9.N0AsmoeEyRh - 1.5 * double_0, Math.Abs(val7.X - val6.X), 4.5 * double_0);
					val9 = new Rect(Math.Min(val6.X, val7.X), num12 - 1.5 * double_0, Math.Abs(val7.X - val6.X), 4.5 * double_0);
					if (!dim.G67TNAmbY69)
					{
						list2.Add(new SceneDimension
						{
							X1 = val6.X,
							Y1 = y,
							X2 = val7.X,
							Y2 = y2,
							N0AsmoeEyRh = num12,
							Orientation = "H"
						});
					}
				}
			}
			else
			{
				double num19 = val7.X - val6.X;
				double num20 = val7.Y - val6.Y;
				double num21 = Math.Sqrt(num19 * num19 + num20 * num20);
				if (num21 < 0.001)
				{
					continue;
				}
				iwGfUosmEKvn1UoNYvB9.Orientation = "A";
				double num22 = num19 / num21;
				double num23 = 0.0 - num20 / num21;
				double num24 = num22;
				double num25 = ((dim.Side < 0) ? (-1.0) : 1.0) * num4;
				iwGfUosmEKvn1UoNYvB9.N0AsmoeEyRh = (dim.dBNTNFJ4PV8.HasValue ? (dim.dBNTNFJ4PV8.Value * k) : num25);
				double x3 = val6.X;
				double y3 = val6.Y;
				double x4 = val7.X;
				double y4 = val7.Y;
				if (drawingSheetSettings_0.TrimDimExtensions && !flag)
				{
					double num26 = Math.Max(1.0, drawingSheetSettings_0.DimTailMm) * double_0;
					double num27 = ((!(iwGfUosmEKvn1UoNYvB9.N0AsmoeEyRh < 0.0)) ? 1.0 : (-1.0));
					double num28 = ((Math.Abs(iwGfUosmEKvn1UoNYvB9.N0AsmoeEyRh) <= num26) ? 0.0 : (iwGfUosmEKvn1UoNYvB9.N0AsmoeEyRh - num27 * num26));
					iwGfUosmEKvn1UoNYvB9.X1 = val6.X + num23 * num28;
					iwGfUosmEKvn1UoNYvB9.Y1 = val6.Y + num24 * num28;
					iwGfUosmEKvn1UoNYvB9.X2 = val7.X + num23 * num28;
					iwGfUosmEKvn1UoNYvB9.Y2 = val7.Y + num24 * num28;
					double num29 = ((num25 < 0.0) ? (-1.0) : 1.0);
					double num30 = ((Math.Abs(num25) <= num26) ? 0.0 : (num25 - num29 * num26));
					x3 = val6.X + num23 * num30;
					y3 = val6.Y + num24 * num30;
					x4 = val7.X + num23 * num30;
					y4 = val7.Y + num24 * num30;
				}
				Point val10 = new Point(val6.X + num23 * iwGfUosmEKvn1UoNYvB9.N0AsmoeEyRh, val6.Y + num24 * iwGfUosmEKvn1UoNYvB9.N0AsmoeEyRh);
				Point val11 = new Point(val7.X + num23 * iwGfUosmEKvn1UoNYvB9.N0AsmoeEyRh, val7.Y + num24 * iwGfUosmEKvn1UoNYvB9.N0AsmoeEyRh);
				val8 = new Rect(val10, val11);
				val8.Inflate(2.2 * double_0, 2.2 * double_0);
				Point val12 = new Point(val6.X + num23 * num25, val6.Y + num24 * num25);
				Point val13 = new Point(val7.X + num23 * num25, val7.Y + num24 * num25);
				val9 = new Rect(val12, val13);
				val9.Inflate(2.2 * double_0, 2.2 * double_0);
				if (!dim.G67TNAmbY69)
				{
					list2.Add(new SceneDimension
					{
						X1 = x3,
						Y1 = y3,
						X2 = x4,
						Y2 = y4,
						N0AsmoeEyRh = num25,
						Orientation = "A"
					});
				}
			}
			LCAhTA5tE4A.Dims.Add(iwGfUosmEKvn1UoNYvB9);
			aN3bjrhTDkyOfmNeemof.hEUhTbQppQ4.Add(new SheetAnnotationLayer
			{
				Kind = AnnItemKind.Dim,
				hwDT3L0Xrdm = projectedDrawingView_0.ViewIndex,
				Key = dim.Key,
				jHJT3ifqYgH = dim.G67TNAmbY69,
				Box = val8,
				Dim = iwGfUosmEKvn1UoNYvB9,
				Horizontal = dim.Horizontal,
				mI5T3xeVVPP = dim.dFVTNkxrAsc
			});
			if (!dim.G67TNAmbY69)
			{
				rect_2.Union(val9);
			}
			rect_.Union(dim.G67TNAmbY69 ? val8 : val9);
			list.Add(val8);
		}
		double num31 = double_1 * double_0;
		double num32 = 0.8 * double_0;
		List<UxjrkfhT6NHReIMGuNeK> list3 = new List<UxjrkfhT6NHReIMGuNeK>();
		foreach (DrawingTag aqMhTdZBl2s in projectedDrawingView_0.Tags)
		{
			TagOverride tagOverride = projectedDrawingView_0.Def.FindTag(aqMhTdZBl2s.Key);
			if (tagOverride != null && tagOverride.Hidden)
			{
				continue;
			}
			ManualTag manualTag = null;
			if (aqMhTdZBl2s.Fv7TNpP9AmZ && projectedDrawingView_0.Def.ManualTags != null)
			{
				manualTag = projectedDrawingView_0.Def.ManualTags.FirstOrDefault((ManualTag manualTag2) => "MT|" + manualTag2.Id == aqMhTdZBl2s.Key);
			}
			string text = aqMhTdZBl2s.Text;
			if (manualTag != null && !string.IsNullOrWhiteSpace(manualTag.Text))
			{
				text = manualTag.Text;
			}
			if (tagOverride != null && !string.IsNullOrWhiteSpace(tagOverride.Text))
			{
				text = tagOverride.Text;
			}
			double num33 = manualTag?.AnchorDx ?? tagOverride?.AnchorDx ?? 0.0;
			double num34 = manualTag?.AnchorDy ?? tagOverride?.AnchorDy ?? 0.0;
			double num35 = manualTag?.Dx ?? tagOverride?.Dx ?? 0.0;
			double num36 = manualTag?.Dy ?? tagOverride?.Dy ?? 0.0;
			Point val14 = lPYTZQXInFn(aqMhTdZBl2s.Anchor);
			Point a = new Point(val14.X + num33 * double_0, val14.Y + num34 * double_0);
			Point j2dhTXOKwDm = ((Math.Abs(aqMhTdZBl2s.dFLTNzpxhQ9.X) <= 1E-06 && !(Math.Abs(aqMhTdZBl2s.dFLTNzpxhQ9.Y) > 1E-06)) ? val14 : lPYTZQXInFn(aqMhTdZBl2s.dFLTNzpxhQ9));
			bool flag2;
			double num37 = ((!(flag2 = aqMhTdZBl2s.Kind == AnnKind.Weld)) ? (Math.Max(num31 * 2.0, (double)text.Length * num31 * 0.62) + 2.0 * num32) : Math.Max(13.5 * double_0, (double)text.Length * num31 * 0.6 + 4.8 * double_0));
			double num38 = ((!flag2) ? (num31 + 2.0 * num32) : (5.6 * double_0));
			bool flag3 = !(Math.Abs(num35) <= 1E-06) || Math.Abs(num36) > 0.0;
			list3.Add(new UxjrkfhT6NHReIMGuNeK
			{
				srLhTrD4neg = aqMhTdZBl2s,
				Text = text,
				Weld = flag2,
				A0 = val14,
				A = a,
				j2dhTXOKwDm = j2dhTXOKwDm,
				W = num37,
				H = num38,
				I8ihT0t5Yf7 = flag3,
				bE4hT23mE0D = (Rect)((!flag3) ? Rect.Empty : new Rect(val14.X + num35 * double_0, val14.Y + num36 * double_0, num37, num38))
			});
		}
		Point point_ = (Point)((!projectedDrawingView_0.HasJointCenter) ? new Point(val5.Left + 0.5 * val5.Width, val5.Top + 0.5 * val5.Height) : lPYTZQXInFn(projectedDrawingView_0.JointCenter));
		List<Rect> list4 = new List<Rect>();
		if (projectedDrawingView_0.AssemblyObstacleBoxes != null)
		{
			foreach (double[] assemblyObstacleBox in projectedDrawingView_0.AssemblyObstacleBoxes)
			{
				if (assemblyObstacleBox != null && assemblyObstacleBox.Length >= 4)
				{
					Point val15 = lPYTZQXInFn(new V2(assemblyObstacleBox[0], assemblyObstacleBox[1]));
					Point val16 = lPYTZQXInFn(new V2(assemblyObstacleBox[2], assemblyObstacleBox[3]));
					list4.Add(new Rect(Math.Min(val15.X, val16.X), Math.Min(val15.Y, val16.Y), Math.Max(1.0 * double_0, Math.Abs(val16.X - val15.X)), Math.Max(1.0 * double_0, Math.Abs(val16.Y - val15.Y))));
				}
			}
		}
		XDtTZnBbssR(list3, val5, rect_2, list2, LCAhTA5tE4A.Lines, point_, list4, double_0);
		foreach (UxjrkfhT6NHReIMGuNeK item3 in list3)
		{
			Rect val17 = (item3.Box = (item3.I8ihT0t5Yf7 ? item3.bE4hT23mE0D : item3.l0fhTfHXHdq));
			list.Add(val17);
			SheetAnnotationLayer sheetAnnotationLayer2 = new SheetAnnotationLayer
			{
				Kind = (item3.Weld ? AnnItemKind.Weld : AnnItemKind.Tag),
				hwDT3L0Xrdm = projectedDrawingView_0.ViewIndex,
				Key = item3.srLhTrD4neg.Key,
				Text = item3.Text,
				EydT3CBATNP = (item3.srLhTrD4neg.MScTcVWdXJ8 ?? string.Empty),
				jHJT3ifqYgH = item3.srLhTrD4neg.Fv7TNpP9AmZ,
				wwwT3eEkH4L = item3.A0.X,
				i9pT3lnsOQE = item3.A0.Y,
				funT3Mrd7wt = item3.A.X,
				jSgT39QiJI4 = item3.A.Y,
				Box = val17
			};
			if (item3.Weld)
			{
				D8OTZjNO85Y(LCAhTA5tE4A, item3.A, val17, item3.Text, num31, double_0, sheetAnnotationLayer2);
			}
			else
			{
				FxXTZmiYuFW(LCAhTA5tE4A, item3.A, val17, item3.Text, num31, double_0, sheetAnnotationLayer2);
			}
			aN3bjrhTDkyOfmNeemof.hEUhTbQppQ4.Add(sheetAnnotationLayer2);
			if (!item3.srLhTrD4neg.Fv7TNpP9AmZ && !item3.l0fhTfHXHdq.IsEmpty)
			{
				rect_.Union(item3.l0fhTfHXHdq);
			}
			rect_.Union(item3.A0);
		}
		double num39 = rect_.Top - 2.5 * double_0 - 0.5 * double_2 * double_0;
		LCAhTA5tE4A.Texts.Add(new SceneText
		{
			X = val5.Left + val5.Width / 2.0,
			Y = num39,
			Text = string.Format(CultureInfo.InvariantCulture, "{0}  TL 1:{1}", projectedDrawingView_0.Def.Name, projectedDrawingView_0.Def.Scale),
			Height = double_2 * double_0,
			Layer = "HT_Name",
			Align = "CENTER",
			Underline = true
		});
		double num40 = (double)(projectedDrawingView_0.Def.Name.Length + 10) * double_2 * double_0 * 0.62;
		rect_.Union(new Rect(val5.Left + val5.Width / 2.0 - num40 / 2.0, num39 - double_2 * double_0, num40, double_2 * double_0 * 1.6));
		aN3bjrhTDkyOfmNeemof.OdvhTGrTmTB = rect_;
		aN3bjrhTDkyOfmNeemof.Jc1hTB1aHGB.x5IT3yhYw7K = rect_;
		return aN3bjrhTDkyOfmNeemof;
		Point lPYTZQXInFn(V2 v2_0)
		{
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			return new Point((v2_0.X - projectedDrawingView_0.nZdTchQkt5i) * k, (v2_0.Y - projectedDrawingView_0.c36TcwtgaPv) * k);
		}
		void zB6TZ6EeQXN(V2 v2_0, V2 v2_1, string string_0, bool bool_0 = false, string string_1 = "SOLID", bool bool_1 = true)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			Point val18 = lPYTZQXInFn(v2_0);
			Point val19 = lPYTZQXInFn(v2_1);
			Vector val20 = val18 - val19;
			if (val20.Length >= 1E-06)
			{
				LCAhTA5tE4A.Lines.Add(new SceneLine
				{
					X1 = val18.X,
					Y1 = val18.Y,
					X2 = val19.X,
					Y2 = val19.Y,
					Layer = string_0,
					Symbol = bool_0,
					fswsmQdDQEI = string_1
				});
				if (bool_1)
				{
					FhnhTFUx5jm.Add(new Point[2] { val18, val19 });
				}
			}
		}
	}

	private static void XDtTZnBbssR(List<UxjrkfhT6NHReIMGuNeK> list_0, Rect rect_0, Rect rect_1, IList<SceneDimension> ilist_0, IList<SceneLine> ilist_1, Point point_0, IList<Rect> ilist_2, double double_0)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0406: Unknown result type (might be due to invalid IL or missing references)
		//IL_040b: Unknown result type (might be due to invalid IL or missing references)
		//IL_040d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0412: Unknown result type (might be due to invalid IL or missing references)
		//IL_043a: Unknown result type (might be due to invalid IL or missing references)
		//IL_043f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0441: Unknown result type (might be due to invalid IL or missing references)
		//IL_0446: Unknown result type (might be due to invalid IL or missing references)
		//IL_048f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0494: Unknown result type (might be due to invalid IL or missing references)
		//IL_0496: Unknown result type (might be due to invalid IL or missing references)
		//IL_049b: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0747: Unknown result type (might be due to invalid IL or missing references)
		List<UxjrkfhT6NHReIMGuNeK> list = list_0.Where((UxjrkfhT6NHReIMGuNeK e) => !e.srLhTrD4neg.Fv7TNpP9AmZ).ToList();
		if (list.Count == 0)
		{
			return;
		}
		List<SceneDimension> list2 = ilist_0.Where((SceneDimension d) => d.Orientation == "V" && d.N0AsmoeEyRh >= rect_0.Left + 0.5 * rect_0.Width).ToList();
		List<SceneDimension> list3 = ilist_0.Where((SceneDimension d) => d.Orientation == "H" && d.N0AsmoeEyRh >= rect_0.Top + 0.5 * rect_0.Height).ToList();
		_ = list2.Count;
		QGQTZeWZZwh(ilist_0, double_0, out var list_1, out var list_2);
		Rect rect_2 = Rect.Empty;
		if (ilist_2 == null || ilist_2.Count <= 0)
		{
			rect_2 = new Rect(point_0.X - 4.0 * double_0, point_0.Y - 4.0 * double_0, 8.0 * double_0, 8.0 * double_0);
		}
		else
		{
			foreach (Rect item5 in ilist_2)
			{
				rect_2.Union(item5);
			}
		}
		List<UxjrkfhT6NHReIMGuNeK> list4 = new List<UxjrkfhT6NHReIMGuNeK>();
		List<UxjrkfhT6NHReIMGuNeK> list5 = new List<UxjrkfhT6NHReIMGuNeK>();
		List<UxjrkfhT6NHReIMGuNeK> list6 = new List<UxjrkfhT6NHReIMGuNeK>();
		List<UxjrkfhT6NHReIMGuNeK> list7 = new List<UxjrkfhT6NHReIMGuNeK>();
		foreach (UxjrkfhT6NHReIMGuNeK item6 in list)
		{
			double num = 0.55 * item6.j2dhTXOKwDm.X + 0.45 * item6.A0.X;
			double num2 = 0.55 * item6.j2dhTXOKwDm.Y + 0.45 * item6.A0.Y;
			bool flag = num >= point_0.X;
			bool flag2 = num2 >= point_0.Y;
			if (!flag)
			{
				if (!flag2)
				{
					list6.Add(item6);
				}
				else
				{
					list5.Add(item6);
				}
			}
			else if (!flag2)
			{
				list7.Add(item6);
			}
			else
			{
				list4.Add(item6);
			}
		}
		while (list5.Count - list6.Count >= 2)
		{
			UxjrkfhT6NHReIMGuNeK item = list5.OrderBy((UxjrkfhT6NHReIMGuNeK x) => x.A0.Y).First();
			list5.Remove(item);
			list6.Add(item);
		}
		while (list6.Count - list5.Count >= 3)
		{
			UxjrkfhT6NHReIMGuNeK item2 = list6.OrderByDescending((UxjrkfhT6NHReIMGuNeK x) => x.A0.Y).First();
			list6.Remove(item2);
			list5.Add(item2);
		}
		while (list4.Count - list7.Count >= 2)
		{
			UxjrkfhT6NHReIMGuNeK item3 = list4.OrderBy((UxjrkfhT6NHReIMGuNeK x) => x.A0.Y).First();
			list4.Remove(item3);
			list7.Add(item3);
		}
		while (list7.Count - list4.Count >= 3)
		{
			UxjrkfhT6NHReIMGuNeK item4 = list7.OrderByDescending((UxjrkfhT6NHReIMGuNeK x) => x.A0.Y).First();
			list7.Remove(item4);
			list4.Add(item4);
		}
		int num3 = list5.Count + list6.Count;
		int num4 = list4.Count + list7.Count;
		if (num3 - num4 < 3)
		{
			if (num4 - num3 >= 3)
			{
				UxjrkfhT6NHReIMGuNeK uxjrkfhT6NHReIMGuNeK = (from x in list4.Concat(list7)
					where Math.Abs(x.A0.X - point_0.X) <= 5.5 * double_0
					orderby x.A0.X
					select x).FirstOrDefault();
				if (uxjrkfhT6NHReIMGuNeK != null)
				{
					if (!list4.Remove(uxjrkfhT6NHReIMGuNeK))
					{
						if (list7.Remove(uxjrkfhT6NHReIMGuNeK))
						{
							list6.Add(uxjrkfhT6NHReIMGuNeK);
						}
					}
					else
					{
						list5.Add(uxjrkfhT6NHReIMGuNeK);
					}
				}
			}
		}
		else
		{
			UxjrkfhT6NHReIMGuNeK uxjrkfhT6NHReIMGuNeK2 = (from x in list5.Concat(list6)
				where Math.Abs(x.A0.X - point_0.X) <= 5.5 * double_0
				orderby x.A0.X descending
				select x).FirstOrDefault();
			if (uxjrkfhT6NHReIMGuNeK2 != null)
			{
				if (!list5.Remove(uxjrkfhT6NHReIMGuNeK2))
				{
					if (list6.Remove(uxjrkfhT6NHReIMGuNeK2))
					{
						list7.Add(uxjrkfhT6NHReIMGuNeK2);
					}
				}
				else
				{
					list4.Add(uxjrkfhT6NHReIMGuNeK2);
				}
			}
		}
		List<Rect> list_3 = new List<Rect>();
		List<Point[]> list_4 = new List<Point[]>();
		List<UxjrkfhT6NHReIMGuNeK> list8 = new List<UxjrkfhT6NHReIMGuNeK>();
		List<UxjrkfhT6NHReIMGuNeK> list9 = new List<UxjrkfhT6NHReIMGuNeK>();
		kcOTZHYIGst(list4, bool_0: true, bool_1: true, rect_0, rect_1, point_0, rect_2, ilist_2 ?? Array.Empty<Rect>(), list3, list2, list_1, list_2, ilist_1, list_3, list_4, list8, double_0);
		kcOTZHYIGst(list7, bool_0: true, bool_1: false, rect_0, rect_1, point_0, rect_2, ilist_2 ?? Array.Empty<Rect>(), list3, list2, list_1, list_2, ilist_1, list_3, list_4, list9, double_0);
		if (list8.Count > 0)
		{
			list5.AddRange(list8);
		}
		if (list9.Count > 0)
		{
			list6.AddRange(list9);
		}
		List<UxjrkfhT6NHReIMGuNeK> list10 = new List<UxjrkfhT6NHReIMGuNeK>();
		kcOTZHYIGst(list5, bool_0: false, bool_1: true, rect_0, rect_1, point_0, rect_2, ilist_2 ?? Array.Empty<Rect>(), list3, list2, list_1, list_2, ilist_1, list_3, list_4, list10, double_0);
		kcOTZHYIGst(list6, bool_0: false, bool_1: false, rect_0, rect_1, point_0, rect_2, ilist_2 ?? Array.Empty<Rect>(), list3, list2, list_1, list_2, ilist_1, list_3, list_4, list10, double_0);
		if (list10.Count <= 0)
		{
			return;
		}
		double double_1 = Math.Min(rect_0.Left, rect_1.Left) - 6.0 * double_0;
		double num5 = rect_0.Bottom - 1.5 * double_0;
		foreach (SceneDimension item7 in list3)
		{
			if (Math.Min(item7.X1, item7.X2) <= rect_0.Left + 4.0 * double_0)
			{
				num5 = Math.Min(num5, Math.Min(item7.Y1, item7.Y2) - 1.5 * double_0);
			}
		}
		vwnTZMov9TC(list10, double_1, bool_0: true, rect_0, num5, double_0);
	}

	private static void PgmTZsryn1f(IList<SceneLine> ilist_0, bool bool_0, Rect rect_0, Rect rect_1, double double_0, out double double_1, out double double_2)
	{
		double_1 = double.MaxValue;
		double_2 = double.MinValue;
		double num = ((!bool_0) ? (rect_0.Left - 2.0 * double_0) : (rect_0.Right + 2.0 * double_0));
		foreach (SceneLine item in ilist_0)
		{
			if (!item.Symbol && ((!bool_0) ? (Math.Min(item.X1, item.X2) <= num) : (Math.Max(item.X1, item.X2) >= num)))
			{
				double_1 = Math.Min(double_1, Math.Min(item.Y1, item.Y2));
				double_2 = Math.Max(double_2, Math.Max(item.Y1, item.Y2));
			}
		}
		if (double_1 > double_2)
		{
			double_1 = rect_0.Top;
			double_2 = rect_0.Bottom;
		}
	}

	private static void kcOTZHYIGst(List<UxjrkfhT6NHReIMGuNeK> list_0, bool bool_0, bool bool_1, Rect rect_0, Rect rect_1, Point point_0, Rect rect_2, IList<Rect> ilist_0, IList<SceneDimension> ilist_1, IList<SceneDimension> ilist_2, List<Rect> list_1, List<Point[]> list_2, IList<SceneLine> ilist_3, List<Rect> list_3, List<Point[]> list_4, List<UxjrkfhT6NHReIMGuNeK> list_5, double double_0)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		if (list_0.Count == 0)
		{
			return;
		}
		list_0.Sort((UxjrkfhT6NHReIMGuNeK a, UxjrkfhT6NHReIMGuNeK b) =>
		{
			if (!(Math.Abs(a.A0.Y - b.A0.Y) <= 1.2 * double_0))
			{
				return a.A0.Y.CompareTo(b.A0.Y);
			}
			if (bool_1)
			{
				if (bool_0)
				{
					return b.A0.X.CompareTo(a.A0.X);
				}
				return a.A0.X.CompareTo(b.A0.X);
			}
			return (!bool_0) ? b.A0.X.CompareTo(a.A0.X) : a.A0.X.CompareTo(b.A0.X);
		});
		PgmTZsryn1f(ilist_3, bool_0, rect_2, rect_0, double_0, out var double_1, out var double_2);
		double num = list_0.Min((UxjrkfhT6NHReIMGuNeK t) => t.A0.X);
		double num2 = list_0.Max((UxjrkfhT6NHReIMGuNeK t) => t.A0.X);
		if ((list_0.Count != 1 && !(num2 - num <= 18.0 * double_0)) || !VJFTZLMUvH6(list_0, bool_0, bool_1, rect_0, rect_1, point_0, rect_2, ilist_0, double_1, double_2, ilist_1, ilist_2, list_1, list_2, ilist_3, list_3, list_4, double_0, out var rect_3, out var double_3) || (!(double_3 / (double)list_0.Count < 4500.0) && list_0.Count != 1))
		{
			foreach (UxjrkfhT6NHReIMGuNeK item in list_0)
			{
				List<UxjrkfhT6NHReIMGuNeK> list_6 = new List<UxjrkfhT6NHReIMGuNeK> { item };
				if (!VJFTZLMUvH6(list_6, bool_0, bool_1, rect_0, rect_1, point_0, rect_2, ilist_0, double_1, double_2, ilist_1, ilist_2, list_1, list_2, ilist_3, list_3, list_4, double_0, out var rect_4, out var _))
				{
					list_5.Add(item);
				}
				else
				{
					MMyTZU1hOQe(list_6, rect_4, double_0, list_3, list_4);
				}
			}
			return;
		}
		MMyTZU1hOQe(list_0, rect_3, double_0, list_3, list_4);
	}

	private static void MMyTZU1hOQe(List<UxjrkfhT6NHReIMGuNeK> list_0, object object_1, double double_0, List<Rect> list_1, List<Point[]> list_2)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < list_0.Count; i++)
		{
			list_0[i].l0fhTfHXHdq = ((Rect[])object_1)[i];
			list_1.Add(((Rect[])object_1)[i]);
			N4hTZi1jman(list_0[i], ((Rect[])object_1)[i], double_0, out var point_, out var point_2, out var point_3);
			list_2.Add(new Point[2] { point_, point_2 });
			list_2.Add(new Point[2] { point_2, point_3 });
		}
	}

	private static bool VJFTZLMUvH6(List<UxjrkfhT6NHReIMGuNeK> list_0, bool bool_0, bool bool_1, Rect rect_0, Rect rect_1, Point point_0, Rect rect_2, IList<Rect> ilist_0, double double_0, double double_1, IList<SceneDimension> ilist_1, IList<SceneDimension> ilist_2, List<Rect> list_1, List<Point[]> list_2, IList<SceneLine> ilist_3, List<Rect> list_3, List<Point[]> list_4, double double_2, out Rect[] rect_3, out double double_3)
	{
		//IL_07d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07da: Unknown result type (might be due to invalid IL or missing references)
		//IL_07dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0797: Unknown result type (might be due to invalid IL or missing references)
		//IL_079c: Unknown result type (might be due to invalid IL or missing references)
		int count = list_0.Count;
		rect_3 = new Rect[count];
		double_3 = double.MaxValue;
		double num = 2.0 * double_2;
		double num2 = list_0.Sum((UxjrkfhT6NHReIMGuNeK t) => t.H) + num * (double)(count - 1);
		double num3 = list_0.Max((UxjrkfhT6NHReIMGuNeK t) => t.W);
		double num4 = list_0.Min((UxjrkfhT6NHReIMGuNeK t) => t.A0.X);
		double num5 = list_0.Max((UxjrkfhT6NHReIMGuNeK t) => t.A0.X);
		double num6 = list_0.Average((UxjrkfhT6NHReIMGuNeK t) => t.A0.Y);
		double num7 = ((ilist_1.Count <= 0) ? rect_0.Right : ilist_1.Min((SceneDimension d) => Math.Min(d.X1, d.X2)));
		double num8 = ((ilist_1.Count <= 0) ? rect_0.Left : ilist_1.Max((SceneDimension d) => Math.Max(d.X1, d.X2)));
		bool flag;
		double num9 = ((!(flag = ilist_2.Count > 0)) ? (rect_0.Right + 20.0 * double_2) : ilist_2.Min((SceneDimension d) => Math.Min(Math.Min(d.X1, d.X2), d.N0AsmoeEyRh - 3.2 * double_2)));
		List<double> list = new List<double>();
		if (!bool_0)
		{
			double num10 = Math.Min(point_0.X - 3.5 * double_2, Math.Min(rect_2.Left - 3.0 * double_2, num4 - 5.0 * double_2));
			double num11 = Math.Min(point_0.X - 3.5 * double_2, rect_2.Left - 3.2 * double_2);
			double num12 = num7 - 3.0 * double_2;
			double num13 = Math.Min(rect_0.Left, rect_1.Left) - 5.5 * double_2;
			list.Add(num10);
			list.Add(num11);
			if (ilist_1.Count > 0 && num12 <= point_0.X)
			{
				list.Add(num12);
			}
			list.Add(num13);
			for (double num14 = Math.Max(num11, num10); num14 >= num13 - 0.5 * double_2; num14 -= 3.5 * double_2)
			{
				list.Add(num14);
			}
		}
		else
		{
			double num15 = Math.Max(point_0.X + 3.5 * double_2, Math.Max(rect_2.Right + 3.0 * double_2, num5 + 5.0 * double_2));
			double num16 = Math.Max(point_0.X + 3.5 * double_2, rect_2.Right + 3.2 * double_2);
			double num17 = num8 + 3.0 * double_2;
			double num18 = ((!flag) ? (Math.Max(rect_0.Right, rect_1.Right) + 5.5 * double_2) : Math.Max(num16, num9 - 1.8 * double_2 - num3));
			list.Add(num15);
			list.Add(num16);
			if (ilist_1.Count > 0 && num17 >= point_0.X)
			{
				list.Add(num17);
			}
			if (flag && num9 - 2.0 * double_2 - num3 >= point_0.X + 2.0 * double_2)
			{
				list.Add(num9 - 2.0 * double_2 - num3);
			}
			for (double num19 = Math.Min(num16, num15); num19 <= num18 + 0.5 * double_2; num19 += 3.5 * double_2)
			{
				list.Add(num19);
			}
			if (!flag)
			{
				list.Add(Math.Max(rect_0.Right, rect_1.Right) + 5.0 * double_2);
			}
		}
		List<double> list2 = new List<double>
		{
			double_1 + 2.8 * double_2,
			double_0 - 2.8 * double_2 - num2,
			rect_2.Bottom + 2.8 * double_2,
			rect_2.Top - 2.8 * double_2 - num2,
			list_0[0].A0.Y - 0.5 * list_0[0].H,
			num6 - 0.5 * num2,
			0.5 * (point_0.Y + double_1) - 0.5 * num2,
			0.5 * (double_0 + point_0.Y) - 0.5 * num2,
			rect_0.Bottom - num2 - 1.5 * double_2,
			rect_0.Top + 1.5 * double_2
		};
		double num20 = Math.Min(rect_0.Top - 9.0 * double_2, double_0 - 8.0 * double_2 - num2);
		double num21 = Math.Max(rect_0.Bottom + 6.0 * double_2, double_1 + 6.0 * double_2);
		for (double num22 = num20; num22 <= num21; num22 += 2.5 * double_2)
		{
			list2.Add(num22);
		}
		Rect[] array = new Rect[count];
		foreach (double item in list)
		{
			foreach (double item2 in list2)
			{
				double num23 = item2;
				for (int num24 = 0; num24 < count; num24++)
				{
					double num25 = ((!bool_0) ? (item - list_0[num24].W) : item);
					array[num24] = new Rect(num25, num23, list_0[num24].W, list_0[num24].H);
					num23 += list_0[num24].H + num;
				}
				double num26 = fExTZC5MN97(list_0, array, bool_0, bool_1, rect_0, point_0, rect_2, ilist_0, double_0, double_1, flag, num9, list_1, list_2, ilist_3, list_3, list_4, double_2);
				if (num26 < double_3)
				{
					double_3 = num26;
					Array.Copy(array, rect_3, count);
				}
			}
		}
		return double_3 < 8.988465674311579E+307;
	}

	private static double fExTZC5MN97(List<UxjrkfhT6NHReIMGuNeK> list_0, object object_1, bool bool_0, bool bool_1, Rect rect_0, Point point_0, Rect rect_1, IList<Rect> ilist_0, double double_0, double double_1, bool bool_2, double double_2, List<Rect> list_1, List<Point[]> list_2, IList<SceneLine> ilist_1, List<Rect> list_3, List<Point[]> list_4, double double_3)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0339: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_0359: Unknown result type (might be due to invalid IL or missing references)
		//IL_0360: Unknown result type (might be due to invalid IL or missing references)
		//IL_0362: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_036e: Unknown result type (might be due to invalid IL or missing references)
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03af: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03df: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_042e: Unknown result type (might be due to invalid IL or missing references)
		//IL_040f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0411: Unknown result type (might be due to invalid IL or missing references)
		//IL_0413: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_050b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0520: Unknown result type (might be due to invalid IL or missing references)
		//IL_0566: Unknown result type (might be due to invalid IL or missing references)
		//IL_0568: Unknown result type (might be due to invalid IL or missing references)
		//IL_056a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0573: Unknown result type (might be due to invalid IL or missing references)
		//IL_0575: Unknown result type (might be due to invalid IL or missing references)
		//IL_0577: Unknown result type (might be due to invalid IL or missing references)
		//IL_0579: Unknown result type (might be due to invalid IL or missing references)
		//IL_0542: Unknown result type (might be due to invalid IL or missing references)
		//IL_0544: Unknown result type (might be due to invalid IL or missing references)
		//IL_0546: Unknown result type (might be due to invalid IL or missing references)
		//IL_059e: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a4: Unknown result type (might be due to invalid IL or missing references)
		int count = list_0.Count;
		double num = 0.0;
		List<Point[]> list = new List<Point[]>(count * 2);
		for (int i = 0; i < count; i++)
		{
			UxjrkfhT6NHReIMGuNeK object_2 = list_0[i];
			Rect val = ((Rect[])object_1)[i];
			if (!e6ITZlRMiXg(object_2, val, double_3, list_1, list_2))
			{
				if (!(bool_0 & bool_2) || !(val.Right > double_2 - 1.0 * double_3))
				{
					Rect val2 = val;
					val2.Inflate(1.0 * double_3, 0.9 * double_3);
					foreach (Rect item in list_3)
					{
						if (val2.IntersectsWith(item))
						{
							return double.MaxValue;
						}
					}
					N4hTZi1jman(object_2, val, double_3, out var point_1, out var point_2, out var point_3);
					foreach (Rect item2 in list_3)
					{
						Rect current2 = item2;
						current2.Inflate(0.4 * double_3, 0.4 * double_3);
						if (XdwTZGZv8UI(point_1, point_2, current2) || XdwTZGZv8UI(point_2, point_3, current2))
						{
							return double.MaxValue;
						}
					}
					for (int j = 0; j < count; j++)
					{
						if (j != i)
						{
							Rect rect_2 = ((Rect[])object_1)[j];
							rect_2.Inflate(0.4 * double_3, 0.4 * double_3);
							if (XdwTZGZv8UI(point_1, point_2, rect_2) || XdwTZGZv8UI(point_2, point_3, rect_2))
							{
								return double.MaxValue;
							}
						}
					}
					Vector val3;
					foreach (Point[] item3 in list_4)
					{
						val3 = item3[0] - point_1;
						if (!(val3.Length <= 0.5 * double_3) && YMKTZBd1CGF(point_1, point_2, item3[0], item3[1]))
						{
							return double.MaxValue;
						}
						if (YMKTZBd1CGF(point_2, point_3, item3[0], item3[1]))
						{
							return double.MaxValue;
						}
					}
					foreach (Point[] item4 in list)
					{
						val3 = item4[0] - point_1;
						if (!(val3.Length <= 0.5 * double_3) && YMKTZBd1CGF(point_1, point_2, item4[0], item4[1]))
						{
							return double.MaxValue;
						}
						if (YMKTZBd1CGF(point_2, point_3, item4[0], item4[1]))
						{
							return double.MaxValue;
						}
					}
					list.Add(new Point[2] { point_1, point_2 });
					list.Add(new Point[2] { point_2, point_3 });
					Rect val4 = val;
					val4.Inflate(0.8 * double_3, 0.8 * double_3);
					foreach (Rect item5 in ilist_0)
					{
						if (val4.IntersectsWith(item5))
						{
							num += 60000.0;
						}
						Rect val5 = item5;
						val5.Inflate(1.2 * double_3, 1.2 * double_3);
						if (!val5.Contains(point_1) && (XdwTZGZv8UI(point_1, point_2, item5) || XdwTZGZv8UI(point_2, point_3, item5)))
						{
							num += 9500.0;
						}
					}
					if (val4.IntersectsWith(rect_1))
					{
						num += 15000.0;
					}
					_ = val.Left;
					_ = val.Width;
					double num2 = val.Top + 0.5 * val.Height;
					if (!bool_0)
					{
						if (!(val.Right <= point_0.X - 1.0 * double_3))
						{
							num += 25000.0;
						}
						if (!(val.Right <= point_1.X - 3.8 * double_3))
						{
							num += 3200.0 + (val.Right - (point_1.X - 3.8 * double_3)) / double_3 * 240.0;
						}
					}
					else
					{
						if (!(val.Left >= point_0.X + 1.0 * double_3))
						{
							num += 25000.0;
						}
						if (val.Left < point_1.X + 3.8 * double_3)
						{
							num += 3200.0 + (point_1.X + 3.8 * double_3 - val.Left) / double_3 * 240.0;
						}
					}
					if (bool_1 && num2 < point_0.Y - 1.0 * double_3)
					{
						num += 3800.0 + (point_0.Y - num2) / double_3 * 120.0;
					}
					if (!bool_1 && num2 > point_0.Y + 1.0 * double_3)
					{
						num += 3800.0 + (num2 - point_0.Y) / double_3 * 120.0;
					}
					if (bool_1 && num2 < point_1.Y - 2.5 * double_3)
					{
						num += 420.0 + (point_1.Y - num2) / double_3 * 35.0;
					}
					if (!bool_1 && num2 > point_1.Y + 2.5 * double_3)
					{
						num += 420.0 + (num2 - point_1.Y) / double_3 * 35.0;
					}
					Rect rect_3 = val;
					rect_3.Inflate(0.35 * double_3, 0.35 * double_3);
					foreach (SceneLine item6 in ilist_1)
					{
						Point val6 = new Point(item6.X1, item6.Y1);
						Point val7 = new Point(item6.X2, item6.Y2);
						if (item6.Symbol)
						{
							if (item6.fswsmQdDQEI == "CENTER" && XdwTZGZv8UI(val6, val7, rect_3))
							{
								num += 260.0;
							}
							continue;
						}
						if (XdwTZGZv8UI(val6, val7, rect_3))
						{
							num += 950.0;
						}
						if (YMKTZBd1CGF(point_1, point_2, val6, val7) || YMKTZBd1CGF(point_2, point_3, val6, val7))
						{
							num += 42.0;
						}
					}
					if ((!(val.Bottom <= double_0 + 0.5 * double_3) && val.Top < double_1 - 0.5 * double_3) & (!(val.Right <= rect_0.Left + 1.0 * double_3) && val.Left < rect_0.Right - 1.0 * double_3))
					{
						num += 115.0;
					}
					double num3 = Math.Abs(point_3.X - point_1.X) / double_3;
					double num4 = Math.Abs(point_3.Y - point_1.Y) / double_3;
					num += num3 * 2.1 + num4 * 1.8;
					if (!(val.Left >= rect_0.Left))
					{
						num += (rect_0.Left - val.Left) / double_3 * 2.5;
					}
					if (!(val.Right <= rect_0.Right))
					{
						num += (val.Right - rect_0.Right) / double_3 * 2.5;
					}
					if (!(val.Top >= rect_0.Top - 2.0 * double_3))
					{
						num += (rect_0.Top - 2.0 * double_3 - val.Top) / double_3 * 5.0;
					}
					if (!(val.Bottom <= rect_0.Bottom + 2.0 * double_3))
					{
						num += (val.Bottom - (rect_0.Bottom + 2.0 * double_3)) / double_3 * 4.0;
					}
					continue;
				}
				return double.MaxValue;
			}
			return double.MaxValue;
		}
		return num;
	}

	private static void N4hTZi1jman(object object_1, Rect rect_0, double double_0, out Point point_0, out Point point_1, out Point point_2)
	{
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		if (((UxjrkfhT6NHReIMGuNeK)object_1).Weld)
		{
			double num = rect_0.Top + 3.5 * double_0;
			Point val = new Point(rect_0.Left, num);
			Point val2 = new Point(rect_0.Right, num);
			Vector val3 = ((UxjrkfhT6NHReIMGuNeK)object_1).A0 - val;
			double length = val3.Length;
			val3 = ((UxjrkfhT6NHReIMGuNeK)object_1).A0 - val2;
			bool flag = length <= val3.Length;
			point_0 = ((UxjrkfhT6NHReIMGuNeK)object_1).A0;
			point_1 = (flag ? val : val2);
			point_2 = (flag ? val2 : val);
		}
		else
		{
			vh5TZxxcl7y(((UxjrkfhT6NHReIMGuNeK)object_1).A0, rect_0, double_0, out var point_3, out var point_4);
			point_0 = ((UxjrkfhT6NHReIMGuNeK)object_1).A0;
			point_1 = point_3;
			point_2 = point_4;
		}
	}

	private static void QGQTZeWZZwh(IList<SceneDimension> ilist_0, double double_0, out List<Rect> list_0, out List<Point[]> list_1)
	{
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_0352: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_037c: Unknown result type (might be due to invalid IL or missing references)
		//IL_038f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		list_0 = new List<Rect>();
		list_1 = new List<Point[]>();
		foreach (SceneDimension item2 in ilist_0)
		{
			if (!(item2.Orientation == "A"))
			{
				if (!(item2.Orientation == "H"))
				{
					double num = Math.Min(item2.Y1, item2.Y2);
					double num2 = Math.Max(item2.Y1, item2.Y2);
					list_0.Add(new Rect(item2.N0AsmoeEyRh - 3.2 * double_0, num - 0.8 * double_0, 4.8 * double_0, num2 - num + 1.6 * double_0));
					list_1.Add(new Point[2]
					{
						new Point(item2.N0AsmoeEyRh, num),
						new Point(item2.N0AsmoeEyRh, num2)
					});
					list_1.Add(new Point[2]
					{
						new Point(item2.X1, item2.Y1),
						new Point(item2.N0AsmoeEyRh, item2.Y1)
					});
					list_1.Add(new Point[2]
					{
						new Point(item2.X2, item2.Y2),
						new Point(item2.N0AsmoeEyRh, item2.Y2)
					});
				}
				else
				{
					double num3 = Math.Min(item2.X1, item2.X2);
					double num4 = Math.Max(item2.X1, item2.X2);
					list_0.Add(new Rect(num3 - 0.8 * double_0, item2.N0AsmoeEyRh - 1.6 * double_0, num4 - num3 + 1.6 * double_0, 4.6 * double_0));
					list_1.Add(new Point[2]
					{
						new Point(num3, item2.N0AsmoeEyRh),
						new Point(num4, item2.N0AsmoeEyRh)
					});
					list_1.Add(new Point[2]
					{
						new Point(item2.X1, item2.Y1),
						new Point(item2.X1, item2.N0AsmoeEyRh)
					});
					list_1.Add(new Point[2]
					{
						new Point(item2.X2, item2.Y2),
						new Point(item2.X2, item2.N0AsmoeEyRh)
					});
				}
			}
			else
			{
				double num5 = item2.X2 - item2.X1;
				double num6 = item2.Y2 - item2.Y1;
				double num7 = Math.Sqrt(num5 * num5 + num6 * num6);
				if (!(num7 < 0.001))
				{
					double num8 = (0.0 - num6) / num7;
					double num9 = num5 / num7;
					Point val = new Point(item2.X1 + num8 * item2.N0AsmoeEyRh, item2.Y1 + num9 * item2.N0AsmoeEyRh);
					Point val2 = new Point(item2.X2 + num8 * item2.N0AsmoeEyRh, item2.Y2 + num9 * item2.N0AsmoeEyRh);
					Rect item = new Rect(val, val2);
					item.Inflate(2.0 * double_0, 2.0 * double_0);
					list_0.Add(item);
					list_1.Add(new Point[2] { val, val2 });
					list_1.Add(new Point[2]
					{
						new Point(item2.X1, item2.Y1),
						val
					});
					list_1.Add(new Point[2]
					{
						new Point(item2.X2, item2.Y2),
						val2
					});
				}
			}
		}
	}

	private static bool e6ITZlRMiXg(object object_1, Rect rect_0, double double_0, List<Rect> list_0, List<Point[]> list_1)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		Rect val = rect_0;
		val.Inflate(0.6 * double_0, 0.6 * double_0);
		foreach (Rect item in list_0)
		{
			if (val.IntersectsWith(item))
			{
				return true;
			}
		}
		Point a;
		Point val2;
		Point point_3;
		if (!((UxjrkfhT6NHReIMGuNeK)object_1).Weld)
		{
			vh5TZxxcl7y(((UxjrkfhT6NHReIMGuNeK)object_1).A0, rect_0, double_0, out var point_, out var point_2);
			a = ((UxjrkfhT6NHReIMGuNeK)object_1).A0;
			val2 = point_;
			point_3 = point_2;
		}
		else
		{
			double num = rect_0.Top + 3.5 * double_0;
			Point val3 = new Point(rect_0.Left, num);
			Point val4 = new Point(rect_0.Right, num);
			Vector val5 = ((UxjrkfhT6NHReIMGuNeK)object_1).A0 - val3;
			double length = val5.Length;
			val5 = ((UxjrkfhT6NHReIMGuNeK)object_1).A0 - val4;
			bool flag = length <= val5.Length;
			a = ((UxjrkfhT6NHReIMGuNeK)object_1).A0;
			val2 = ((!flag) ? val4 : val3);
			point_3 = ((!flag) ? val3 : val4);
		}
		foreach (Rect item2 in list_0)
		{
			if (XdwTZGZv8UI(a, val2, item2) || XdwTZGZv8UI(val2, point_3, item2))
			{
				return true;
			}
		}
		foreach (Point[] item3 in list_1)
		{
			if (YMKTZBd1CGF(a, val2, item3[0], item3[1]) || YMKTZBd1CGF(val2, point_3, item3[0], item3[1]))
			{
				return true;
			}
		}
		return false;
	}

	private static void vwnTZMov9TC(List<UxjrkfhT6NHReIMGuNeK> list_0, double double_0, bool bool_0, Rect rect_0, double double_1, double double_2)
	{
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		if (list_0.Count == 0)
		{
			return;
		}
		list_0.Sort((UxjrkfhT6NHReIMGuNeK a, UxjrkfhT6NHReIMGuNeK b) =>
		{
			int num11 = a.A0.Y.CompareTo(b.A0.Y);
			if (num11 != 0)
			{
				return num11;
			}
			return (!bool_0) ? b.A0.X.CompareTo(a.A0.X) : a.A0.X.CompareTo(b.A0.X);
		});
		double num = 2.0 * double_2;
		double[] array = new double[list_0.Count];
		double num2 = rect_0.Top - 3.0 * double_2;
		double num3 = Math.Max(num2 + 10.0 * double_2, double_1);
		for (int num4 = 0; num4 < list_0.Count; num4++)
		{
			double num5 = Math.Max(num2, Math.Min(num3 - list_0[num4].H, list_0[num4].A0.Y - 0.5 * list_0[num4].H));
			if (num4 != 0)
			{
				double val = array[num4 - 1] + list_0[num4 - 1].H + num;
				array[num4] = Math.Max(num5, val);
			}
			else
			{
				array[num4] = num5;
			}
		}
		double num6 = array[list_0.Count - 1] + list_0[list_0.Count - 1].H - num3;
		if (!(num6 <= 0.0))
		{
			array[list_0.Count - 1] -= num6;
			for (int num7 = list_0.Count - 2; num7 >= 0; num7--)
			{
				double num8 = array[num7 + 1] - list_0[num7].H - num;
				if (!(array[num7] <= num8))
				{
					array[num7] = num8;
				}
			}
		}
		for (int num9 = 0; num9 < list_0.Count; num9++)
		{
			UxjrkfhT6NHReIMGuNeK uxjrkfhT6NHReIMGuNeK = list_0[num9];
			double num10 = ((!bool_0) ? double_0 : (double_0 - uxjrkfhT6NHReIMGuNeK.W));
			uxjrkfhT6NHReIMGuNeK.l0fhTfHXHdq = new Rect(num10, array[num9], uxjrkfhT6NHReIMGuNeK.W, uxjrkfhT6NHReIMGuNeK.H);
		}
	}

	public static Point a3CTZ9n6BmM(Point point_0, Rect rect_0)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		vh5TZxxcl7y(point_0, rect_0, 1.0, out var _, out var point_2);
		return point_2;
	}

	public static void vh5TZxxcl7y(Point point_0, Rect rect_0, double double_0, out Point point_1, out Point point_2)
	{
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		double num = rect_0.Top + 0.5 * rect_0.Height;
		double num2 = rect_0.Left + 0.5 * rect_0.Width;
		double num3 = 3.5 * double_0;
		if (point_0.X > num2)
		{
			point_2 = new Point(rect_0.Right, num);
			double num4 = ((point_0.X <= rect_0.Right + num3) ? Math.Max(rect_0.Right + 1.5 * double_0, 0.5 * (point_0.X + rect_0.Right)) : (rect_0.Right + num3));
			point_1 = new Point(num4, num);
		}
		else
		{
			point_2 = new Point(rect_0.Left, num);
			double num5 = ((!(point_0.X >= rect_0.Left - num3)) ? (rect_0.Left - num3) : Math.Min(rect_0.Left - 1.5 * double_0, 0.5 * (point_0.X + rect_0.Left)));
			point_1 = new Point(num5, num);
		}
	}

	private static void FxXTZmiYuFW(DrawingScene drawingScene_0, Point point_0, Rect rect_0, string string_0, double double_0, double double_1, SheetAnnotationLayer? ann = null)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		vh5TZxxcl7y(point_0, rect_0, double_1, out var point_1, out var point_2);
		SceneLeader sceneLeader = new SceneLeader
		{
			gY6smd5Z7uL = new List<Point> { point_0, point_1, point_2 },
			Layer = "HT_Link",
			zvmsmpKLeg6 = "_T"
		};
		SceneCircle sceneCircle = new SceneCircle
		{
			CX = point_0.X,
			CY = point_0.Y,
			R = 0.5 * double_1,
			Layer = "HT_Link",
			Symbol = true,
			DcPsm7lB4LY = true
		};
		ScenePolyline scenePolyline = new ScenePolyline
		{
			kjdsmf7ri0R = true,
			Layer = "HT_Link",
			Symbol = true
		};
		scenePolyline.gl8sm2foyLO.Add(new Point(rect_0.Left, rect_0.Top));
		scenePolyline.gl8sm2foyLO.Add(new Point(rect_0.Right, rect_0.Top));
		scenePolyline.gl8sm2foyLO.Add(new Point(rect_0.Right, rect_0.Bottom));
		scenePolyline.gl8sm2foyLO.Add(new Point(rect_0.Left, rect_0.Bottom));
		SceneText sceneText = new SceneText
		{
			X = rect_0.Left + rect_0.Width / 2.0,
			Y = rect_0.Top + rect_0.Height / 2.0,
			Text = string_0,
			Height = double_0,
			Layer = "HT_text",
			Align = "CENTER"
		};
		drawingScene_0.Leaders.Add(sceneLeader);
		drawingScene_0.Circles.Add(sceneCircle);
		drawingScene_0.Polys.Add(scenePolyline);
		drawingScene_0.Texts.Add(sceneText);
		if (ann != null)
		{
			ann.iqmT3mtmJ3b = sceneLeader;
			ann.Oo3T3jnWQX6 = sceneCircle;
			ann.K8PT3NoDEmF = sceneText;
			ann.TagPolys.Add(scenePolyline);
		}
	}

	private static void D8OTZjNO85Y(DrawingScene drawingScene_0, Point point_0, Rect rect_0, string string_0, double double_0, double double_1, SheetAnnotationLayer? ann = null)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		double num = rect_0.Top + 2.2 * double_1;
		Point val = new Point(rect_0.Left, num);
		Point val2 = new Point(rect_0.Right, num);
		Vector val3 = point_0 - val;
		double length = val3.Length;
		val3 = point_0 - val2;
		bool flag = length <= val3.Length;
		Point val4 = ((!flag) ? val2 : val);
		Point item = (flag ? val2 : val);
		SceneLeader sceneLeader = new SceneLeader
		{
			gY6smd5Z7uL = new List<Point> { point_0, val4, item },
			Layer = "HT_Link",
			zvmsmpKLeg6 = "_MT"
		};
		drawingScene_0.Leaders.Add(sceneLeader);
		if (ann != null)
		{
			ann.iqmT3mtmJ3b = sceneLeader;
		}
		Vector v = val4 - point_0;
		if (!(v.Length <= 1E-06))
		{
			v.Normalize();
			double num2 = 2.0 * double_1;
			double a = Math.PI / 10.0;
			Vector val5 = Rotate(v, a) * num2;
			Vector val6 = Rotate(v, -Math.PI / 10.0) * num2;
			ScenePolyline scenePolyline = new ScenePolyline
			{
				kjdsmf7ri0R = true,
				Layer = "HT_Link",
				Fill = "#C0C4D0",
				Symbol = true,
				uVismWraRWF = true
			};
			scenePolyline.gl8sm2foyLO.Add(point_0);
			scenePolyline.gl8sm2foyLO.Add(point_0 + val5);
			scenePolyline.gl8sm2foyLO.Add(point_0 + val6);
			drawingScene_0.Polys.Add(scenePolyline);
			ann?.TagPolys.Add(scenePolyline);
		}
		double num3 = 2.2 * double_1;
		double num4 = rect_0.Left + 1.8 * double_1;
		ScenePolyline scenePolyline2 = new ScenePolyline
		{
			kjdsmf7ri0R = true,
			Layer = "HT_Link",
			Symbol = true
		};
		scenePolyline2.gl8sm2foyLO.Add(new Point(num4, num));
		scenePolyline2.gl8sm2foyLO.Add(new Point(num4 + num3, num));
		scenePolyline2.gl8sm2foyLO.Add(new Point(num4, num + num3));
		drawingScene_0.Polys.Add(scenePolyline2);
		ann?.TagPolys.Add(scenePolyline2);
		SceneText sceneText = new SceneText
		{
			X = num4 + num3 + 0.8 * double_1,
			Y = num + 0.52 * num3,
			Text = string_0,
			Height = double_0 * 0.92,
			Layer = "HT_text",
			Align = "LEFT"
		};
		drawingScene_0.Texts.Add(sceneText);
		if (ann != null)
		{
			ann.K8PT3NoDEmF = sceneText;
		}
	}

	private static Size BG9TZNyflas(object object_1, double double_0, double double_1)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		double num = 0.7 * double_1;
		double num2 = Math.Max(double_0 * 2.0, (double)((string)(object_1 ?? string.Empty)).Length * double_0 * 0.62) + 2.0 * num;
		double num3 = double_0 + 2.0 * num;
		return new Size(num2, num3);
	}

	public static SheetAnnotationLayer qf6TZchCjg1(DrawingSheetPage x5AtIPT3SQekUNVf6eF3_0, int int_0, string string_0, Point point_0, string string_1, double double_0, double double_1, bool bool_0, bool bool_1 = true, string string_2 = "")
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		double num = Math.Max(1.0, x5AtIPT3SQekUNVf6eF3_0.FrameScale);
		double num2 = 1.9 * num;
		Size val = (Size)(bool_0 ? new Size(Math.Max(13.5 * num, (double)(string_1 ?? string.Empty).Length * num2 * 0.6 + 4.8 * num), 5.6 * num) : BG9TZNyflas(string_1, num2, num));
		double num3 = point_0.X + double_0 * num - ((double_0 >= 0.0) ? 0.0 : val.Width);
		double num4 = point_0.Y + double_1 * num - val.Height * 0.5;
		return D60TZ3wvsaV(x5AtIPT3SQekUNVf6eF3_0, int_0, string_0, point_0, new Rect(num3, num4, val.Width, val.Height), string_1, bool_0, bool_1, string_2);
	}

	public static SheetAnnotationLayer QauTZTwewKa(DrawingSheetPage x5AtIPT3SQekUNVf6eF3_0, int int_0, string string_0, Point point_0, string string_1, double double_0, double double_1, bool bool_0, string string_2)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		return qf6TZchCjg1(x5AtIPT3SQekUNVf6eF3_0, int_0, string_0, point_0, string_1, double_0, double_1, bool_0, bool_1: false, string_2);
	}

	public static SheetAnnotationLayer D60TZ3wvsaV(DrawingSheetPage x5AtIPT3SQekUNVf6eF3_0, int int_0, string string_0, Point point_0, Rect rect_0, string string_1, bool bool_0, bool bool_1 = false, string string_2 = "")
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		double num = Math.Max(1.0, x5AtIPT3SQekUNVf6eF3_0.FrameScale);
		double double_ = 1.9 * num;
		SheetAnnotationLayer sheetAnnotationLayer2 = new SheetAnnotationLayer
		{
			Kind = (bool_0 ? AnnItemKind.Weld : AnnItemKind.Tag),
			hwDT3L0Xrdm = int_0,
			Key = string_0,
			Text = string_1,
			EydT3CBATNP = (string_2 ?? string.Empty),
			jHJT3ifqYgH = bool_1,
			wwwT3eEkH4L = point_0.X,
			i9pT3lnsOQE = point_0.Y,
			funT3Mrd7wt = point_0.X,
			jSgT39QiJI4 = point_0.Y,
			Box = rect_0
		};
		if (bool_0)
		{
			D8OTZjNO85Y(x5AtIPT3SQekUNVf6eF3_0.Scene, point_0, rect_0, string_1, double_, num, sheetAnnotationLayer2);
		}
		else
		{
			FxXTZmiYuFW(x5AtIPT3SQekUNVf6eF3_0.Scene, point_0, rect_0, string_1, double_, num, sheetAnnotationLayer2);
		}
		x5AtIPT3SQekUNVf6eF3_0.Annotations.Add(sheetAnnotationLayer2);
		return sheetAnnotationLayer2;
	}

	public static SheetAnnotationLayer hrpTZZtnSmR(DrawingSheetPage x5AtIPT3SQekUNVf6eF3_0, int int_0, string string_0, Point point_0, double double_0, Point point_1, string string_1, string string_2 = "")
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		double num = Math.Max(1.0, x5AtIPT3SQekUNVf6eF3_0.FrameScale);
		double double_1 = 2.0 * num;
		string text = ((!string.IsNullOrWhiteSpace(string_2)) ? (string_1 + " (" + string_2 + ")") : string_1);
		Size val = BG9TZNyflas(text, double_1, num);
		bool flag = point_1.X >= point_0.X;
		Rect val2 = new Rect((!flag) ? (point_1.X - val.Width) : point_1.X, point_1.Y - val.Height * 0.5, val.Width, val.Height);
		Vector val3 = point_1 - point_0;
		double length = val3.Length;
		Point point_2 = ((length <= Math.Max(1.0, double_0)) ? point_0 : (point_0 + val3 * (double_0 / length)));
		SheetAnnotationLayer sheetAnnotationLayer2 = new SheetAnnotationLayer
		{
			Kind = AnnItemKind.Tag,
			hwDT3L0Xrdm = int_0,
			Key = string_0,
			Text = text,
			jHJT3ifqYgH = false,
			wwwT3eEkH4L = point_2.X,
			i9pT3lnsOQE = point_2.Y,
			funT3Mrd7wt = point_2.X,
			jSgT39QiJI4 = point_2.Y,
			Box = val2
		};
		FxXTZmiYuFW(x5AtIPT3SQekUNVf6eF3_0.Scene, point_2, val2, text, double_1, num, sheetAnnotationLayer2);
		if (double_0 > 0.5)
		{
			SceneCircle sceneCircle = new SceneCircle
			{
				CX = point_0.X,
				CY = point_0.Y,
				R = double_0,
				Layer = "HT_net khuat",
				Symbol = true
			};
			x5AtIPT3SQekUNVf6eF3_0.Scene.Circles.Add(sceneCircle);
			if (sheetAnnotationLayer2.Oo3T3jnWQX6 != null)
			{
				x5AtIPT3SQekUNVf6eF3_0.Scene.Circles.Remove(sheetAnnotationLayer2.Oo3T3jnWQX6);
			}
			sheetAnnotationLayer2.Oo3T3jnWQX6 = sceneCircle;
		}
		x5AtIPT3SQekUNVf6eF3_0.Annotations.Add(sheetAnnotationLayer2);
		return sheetAnnotationLayer2;
	}

	public static SheetAnnotationLayer sP0TZPHmu6S(DrawingSheetPage x5AtIPT3SQekUNVf6eF3_0, int int_0, string string_0, Point point_0, double double_0, string string_1, double double_1, double double_2, double double_3 = 16.0)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		double num = Math.Max(1.0, x5AtIPT3SQekUNVf6eF3_0.FrameScale);
		double double_4 = Math.Max(2.0 * num, double_0 * num);
		return hrpTZZtnSmR(point_1: new Point(point_0.X + double_1 * num, point_0.Y + double_2 * num), x5AtIPT3SQekUNVf6eF3_0: x5AtIPT3SQekUNVf6eF3_0, int_0: int_0, string_0: string_0, point_0: point_0, double_0: double_4, string_1: string_1);
	}

	public static void SFlTZRbZO0M(DrawingSheetPage x5AtIPT3SQekUNVf6eF3_0, string string_0, Point point_0, double double_0, double double_1, string? newText = null)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		double num = Math.Max(1.0, x5AtIPT3SQekUNVf6eF3_0.FrameScale);
		double num2 = 1.9 * num;
		string text = newText ?? ((SheetAnnotationLayer)(object)string_0).Text ?? string.Empty;
		Size val = (Size)((((SheetAnnotationLayer)(object)string_0).Kind != AnnItemKind.Weld) ? BG9TZNyflas(text, num2, num) : new Size(Math.Max(13.5 * num, (double)text.Length * num2 * 0.6 + 4.8 * num), Math.Max(5.2 * num, ((SheetAnnotationLayer)(object)string_0).Box.Height)));
		LwdTZJ166wU(x5AtIPT3SQekUNVf6eF3_0, string_0, point_0, new Rect(double_0, double_1, val.Width, val.Height), text);
	}

	public static void LwdTZJ166wU(DrawingSheetPage x5AtIPT3SQekUNVf6eF3_0, object object_1, Point point_0, Rect rect_0, string? newText = null)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		double num = Math.Max(1.0, x5AtIPT3SQekUNVf6eF3_0.FrameScale);
		if (newText != null)
		{
			((SheetAnnotationLayer)object_1).Text = newText;
		}
		((SheetAnnotationLayer)object_1).funT3Mrd7wt = point_0.X;
		((SheetAnnotationLayer)object_1).jSgT39QiJI4 = point_0.Y;
		((SheetAnnotationLayer)object_1).Box = rect_0;
		if (((SheetAnnotationLayer)object_1).Kind != AnnItemKind.Weld)
		{
			vh5TZxxcl7y(point_0, rect_0, num, out var point_1, out var point_2);
			if (((SheetAnnotationLayer)object_1).iqmT3mtmJ3b != null)
			{
				((SheetAnnotationLayer)object_1).iqmT3mtmJ3b.gY6smd5Z7uL.Clear();
				((SheetAnnotationLayer)object_1).iqmT3mtmJ3b.gY6smd5Z7uL.Add(point_0);
				((SheetAnnotationLayer)object_1).iqmT3mtmJ3b.gY6smd5Z7uL.Add(point_1);
				((SheetAnnotationLayer)object_1).iqmT3mtmJ3b.gY6smd5Z7uL.Add(point_2);
			}
			if (((SheetAnnotationLayer)object_1).Oo3T3jnWQX6 != null && !(((SheetAnnotationLayer)object_1).Oo3T3jnWQX6.R > 1.2 * num))
			{
				((SheetAnnotationLayer)object_1).Oo3T3jnWQX6.CX = point_0.X;
				((SheetAnnotationLayer)object_1).Oo3T3jnWQX6.CY = point_0.Y;
			}
			if (((SheetAnnotationLayer)object_1).TagPolys.Count > 0)
			{
				ScenePolyline scenePolyline = ((SheetAnnotationLayer)object_1).TagPolys[0];
				scenePolyline.gl8sm2foyLO.Clear();
				scenePolyline.gl8sm2foyLO.Add(new Point(rect_0.Left, rect_0.Top));
				scenePolyline.gl8sm2foyLO.Add(new Point(rect_0.Right, rect_0.Top));
				scenePolyline.gl8sm2foyLO.Add(new Point(rect_0.Right, rect_0.Bottom));
				scenePolyline.gl8sm2foyLO.Add(new Point(rect_0.Left, rect_0.Bottom));
			}
			if (((SheetAnnotationLayer)object_1).K8PT3NoDEmF != null)
			{
				((SheetAnnotationLayer)object_1).K8PT3NoDEmF.X = rect_0.Left + rect_0.Width * 0.5;
				((SheetAnnotationLayer)object_1).K8PT3NoDEmF.Y = rect_0.Top + rect_0.Height * 0.5;
				((SheetAnnotationLayer)object_1).K8PT3NoDEmF.Text = ((SheetAnnotationLayer)object_1).Text;
			}
			return;
		}
		if (((SheetAnnotationLayer)object_1).iqmT3mtmJ3b != null)
		{
			x5AtIPT3SQekUNVf6eF3_0.Scene.Leaders.Remove(((SheetAnnotationLayer)object_1).iqmT3mtmJ3b);
		}
		if (((SheetAnnotationLayer)object_1).Oo3T3jnWQX6 != null)
		{
			x5AtIPT3SQekUNVf6eF3_0.Scene.Circles.Remove(((SheetAnnotationLayer)object_1).Oo3T3jnWQX6);
		}
		if (((SheetAnnotationLayer)object_1).K8PT3NoDEmF != null)
		{
			x5AtIPT3SQekUNVf6eF3_0.Scene.Texts.Remove(((SheetAnnotationLayer)object_1).K8PT3NoDEmF);
		}
		foreach (ScenePolyline tagPoly in ((SheetAnnotationLayer)object_1).TagPolys)
		{
			x5AtIPT3SQekUNVf6eF3_0.Scene.Polys.Remove(tagPoly);
		}
		((SheetAnnotationLayer)object_1).TagPolys.Clear();
		D8OTZjNO85Y(x5AtIPT3SQekUNVf6eF3_0.Scene, point_0, rect_0, ((SheetAnnotationLayer)object_1).Text, 1.9 * num, num, (SheetAnnotationLayer?)object_1);
	}

	public static void anxTZDbhJop(DrawingSheetPage x5AtIPT3SQekUNVf6eF3_0, object object_1)
	{
		if (((SheetAnnotationLayer)object_1).Kind != AnnItemKind.Dim || ((SheetAnnotationLayer)object_1).Dim == null)
		{
			if (((SheetAnnotationLayer)object_1).iqmT3mtmJ3b != null)
			{
				x5AtIPT3SQekUNVf6eF3_0.Scene.Leaders.Remove(((SheetAnnotationLayer)object_1).iqmT3mtmJ3b);
			}
			if (((SheetAnnotationLayer)object_1).Oo3T3jnWQX6 != null)
			{
				x5AtIPT3SQekUNVf6eF3_0.Scene.Circles.Remove(((SheetAnnotationLayer)object_1).Oo3T3jnWQX6);
			}
			if (((SheetAnnotationLayer)object_1).K8PT3NoDEmF != null)
			{
				x5AtIPT3SQekUNVf6eF3_0.Scene.Texts.Remove(((SheetAnnotationLayer)object_1).K8PT3NoDEmF);
			}
			foreach (ScenePolyline tagPoly in ((SheetAnnotationLayer)object_1).TagPolys)
			{
				x5AtIPT3SQekUNVf6eF3_0.Scene.Polys.Remove(tagPoly);
			}
			foreach (SceneLine extraLine in ((SheetAnnotationLayer)object_1).ExtraLines)
			{
				x5AtIPT3SQekUNVf6eF3_0.Scene.Lines.Remove(extraLine);
			}
		}
		else
		{
			x5AtIPT3SQekUNVf6eF3_0.Scene.Dims.Remove(((SheetAnnotationLayer)object_1).Dim);
		}
		x5AtIPT3SQekUNVf6eF3_0.Annotations.Remove((SheetAnnotationLayer)object_1);
	}

	public static void rSlTZbTnYV0(DrawingSheetPage x5AtIPT3SQekUNVf6eF3_0, int int_0, double double_0, double double_1)
	{
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0391: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_0561: Unknown result type (might be due to invalid IL or missing references)
		//IL_057d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0757: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0517: Unknown result type (might be due to invalid IL or missing references)
		//IL_051c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0527: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a41: Unknown result type (might be due to invalid IL or missing references)
		//IL_0704: Unknown result type (might be due to invalid IL or missing references)
		//IL_0709: Unknown result type (might be due to invalid IL or missing references)
		//IL_071d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0722: Unknown result type (might be due to invalid IL or missing references)
		//IL_072d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_046e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0473: Unknown result type (might be due to invalid IL or missing references)
		//IL_0487: Unknown result type (might be due to invalid IL or missing references)
		//IL_048c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0497: Unknown result type (might be due to invalid IL or missing references)
		//IL_0998: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0858: Unknown result type (might be due to invalid IL or missing references)
		//IL_085d: Unknown result type (might be due to invalid IL or missing references)
		//IL_086a: Unknown result type (might be due to invalid IL or missing references)
		//IL_086c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0888: Unknown result type (might be due to invalid IL or missing references)
		//IL_088d: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b1: Unknown result type (might be due to invalid IL or missing references)
		if (x5AtIPT3SQekUNVf6eF3_0 == null || int_0 < 0 || int_0 >= x5AtIPT3SQekUNVf6eF3_0.Placements.Count || (Math.Abs(double_0) < 1E-06 && Math.Abs(double_1) < 1E-06))
		{
			return;
		}
		SheetViewPlacement eR0h3973i1d = x5AtIPT3SQekUNVf6eF3_0.Placements[int_0];
		double num = Math.Max(1.0, x5AtIPT3SQekUNVf6eF3_0.FrameScale);
		Rect kTDh3xQrl4V = eR0h3973i1d.x5IT3yhYw7K;
		kTDh3xQrl4V.Inflate(3.5 * num, 3.5 * num);
		HashSet<ScenePolyline> hashSet = new HashSet<ScenePolyline>();
		HashSet<SceneLeader> hashSet2 = new HashSet<SceneLeader>();
		HashSet<SceneCircle> hashSet3 = new HashSet<SceneCircle>();
		HashSet<SceneText> hashSet4 = new HashSet<SceneText>();
		HashSet<SceneDimension> hashSet5 = new HashSet<SceneDimension>();
		Point val;
		foreach (SheetAnnotationLayer annotation in x5AtIPT3SQekUNVf6eF3_0.Annotations)
		{
			Point point_ = new Point(annotation.Box.Left + annotation.Box.Width * 0.5, annotation.Box.Top + annotation.Box.Height * 0.5);
			if (x5AtIPT3SQekUNVf6eF3_0.Placements.Count != 1 && (annotation.hwDT3L0Xrdm != eR0h3973i1d.JiVT3QQGQI8 || eR0h3973i1d.JiVT3QQGQI8 == 0) && !qoMTZX99cby(point_) && !qoMTZX99cby(new Point(annotation.funT3Mrd7wt, annotation.jSgT39QiJI4)))
			{
				continue;
			}
			annotation.P7FT3U6AnGI(double_0, double_1);
			if (annotation.Dim != null && hashSet5.Add(annotation.Dim))
			{
				annotation.Dim.X1 += double_0;
				annotation.Dim.X2 += double_0;
				annotation.Dim.Y1 += double_1;
				annotation.Dim.Y2 += double_1;
				if (!(annotation.Dim.Orientation == "V"))
				{
					if (annotation.Dim.Orientation == "H")
					{
						annotation.Dim.N0AsmoeEyRh += double_1;
					}
				}
				else
				{
					annotation.Dim.N0AsmoeEyRh += double_0;
				}
			}
			if (annotation.iqmT3mtmJ3b != null && hashSet2.Add(annotation.iqmT3mtmJ3b))
			{
				for (int i = 0; i < annotation.iqmT3mtmJ3b.gY6smd5Z7uL.Count; i++)
				{
					List<Point> gY6smd5Z7uL = annotation.iqmT3mtmJ3b.gY6smd5Z7uL;
					int index = i;
					val = annotation.iqmT3mtmJ3b.gY6smd5Z7uL[i];
					double num2 = val.X + double_0;
					val = annotation.iqmT3mtmJ3b.gY6smd5Z7uL[i];
					gY6smd5Z7uL[index] = new Point(num2, val.Y + double_1);
				}
			}
			if (annotation.Oo3T3jnWQX6 != null && hashSet3.Add(annotation.Oo3T3jnWQX6))
			{
				annotation.Oo3T3jnWQX6.CX += double_0;
				annotation.Oo3T3jnWQX6.CY += double_1;
			}
			if (annotation.K8PT3NoDEmF != null && hashSet4.Add(annotation.K8PT3NoDEmF))
			{
				annotation.K8PT3NoDEmF.X += double_0;
				annotation.K8PT3NoDEmF.Y += double_1;
			}
			foreach (ScenePolyline tagPoly in annotation.TagPolys)
			{
				if (hashSet.Add(tagPoly))
				{
					for (int j = 0; j < tagPoly.gl8sm2foyLO.Count; j++)
					{
						List<Point> gl8sm2foyLO = tagPoly.gl8sm2foyLO;
						int index2 = j;
						val = tagPoly.gl8sm2foyLO[j];
						double num3 = val.X + double_0;
						val = tagPoly.gl8sm2foyLO[j];
						gl8sm2foyLO[index2] = new Point(num3, val.Y + double_1);
					}
				}
			}
		}
		DrawingScene scene = x5AtIPT3SQekUNVf6eF3_0.Scene;
		for (int k = x5AtIPT3SQekUNVf6eF3_0.ProtectedLineCount; k < scene.Lines.Count; k++)
		{
			SceneLine sceneLine = scene.Lines[k];
			if (qoMTZX99cby(new Point(0.5 * (sceneLine.X1 + sceneLine.X2), 0.5 * (sceneLine.Y1 + sceneLine.Y2))))
			{
				sceneLine.X1 += double_0;
				sceneLine.X2 += double_0;
				sceneLine.Y1 += double_1;
				sceneLine.Y2 += double_1;
			}
		}
		for (int l = x5AtIPT3SQekUNVf6eF3_0.ProtectedPolyCount; l < scene.Polys.Count; l++)
		{
			ScenePolyline scenePolyline = scene.Polys[l];
			if (!hashSet.Contains(scenePolyline) && scenePolyline.gl8sm2foyLO.Count != 0 && qoMTZX99cby(scenePolyline.gl8sm2foyLO[0]))
			{
				for (int m = 0; m < scenePolyline.gl8sm2foyLO.Count; m++)
				{
					List<Point> gl8sm2foyLO2 = scenePolyline.gl8sm2foyLO;
					int index3 = m;
					val = scenePolyline.gl8sm2foyLO[m];
					double num4 = val.X + double_0;
					val = scenePolyline.gl8sm2foyLO[m];
					gl8sm2foyLO2[index3] = new Point(num4, val.Y + double_1);
				}
			}
		}
		for (int n = x5AtIPT3SQekUNVf6eF3_0.ProtectedCircleCount; n < scene.Circles.Count; n++)
		{
			SceneCircle sceneCircle = scene.Circles[n];
			if (!hashSet3.Contains(sceneCircle) && qoMTZX99cby(new Point(sceneCircle.CX, sceneCircle.CY)))
			{
				sceneCircle.CX += double_0;
				sceneCircle.CY += double_1;
			}
		}
		for (int num5 = x5AtIPT3SQekUNVf6eF3_0.ProtectedTextCount; num5 < scene.Texts.Count; num5++)
		{
			SceneText sceneText = scene.Texts[num5];
			if (!hashSet4.Contains(sceneText) && qoMTZX99cby(new Point(sceneText.X, sceneText.Y)))
			{
				sceneText.X += double_0;
				sceneText.Y += double_1;
			}
		}
		for (int num6 = x5AtIPT3SQekUNVf6eF3_0.ProtectedLeaderCount; num6 < scene.Leaders.Count; num6++)
		{
			SceneLeader sceneLeader = scene.Leaders[num6];
			if (!hashSet2.Contains(sceneLeader) && sceneLeader.gY6smd5Z7uL.Count != 0 && qoMTZX99cby(sceneLeader.gY6smd5Z7uL[0]))
			{
				for (int num7 = 0; num7 < sceneLeader.gY6smd5Z7uL.Count; num7++)
				{
					List<Point> gY6smd5Z7uL2 = sceneLeader.gY6smd5Z7uL;
					int index4 = num7;
					val = sceneLeader.gY6smd5Z7uL[num7];
					double num8 = val.X + double_0;
					val = sceneLeader.gY6smd5Z7uL[num7];
					gY6smd5Z7uL2[index4] = new Point(num8, val.Y + double_1);
				}
			}
		}
		for (int num9 = x5AtIPT3SQekUNVf6eF3_0.ProtectedDimCount; num9 < scene.Dims.Count; num9++)
		{
			SceneDimension iwGfUosmEKvn1UoNYvB9 = scene.Dims[num9];
			if (hashSet5.Contains(iwGfUosmEKvn1UoNYvB9) || !qoMTZX99cby(new Point(0.5 * (iwGfUosmEKvn1UoNYvB9.X1 + iwGfUosmEKvn1UoNYvB9.X2), 0.5 * (iwGfUosmEKvn1UoNYvB9.Y1 + iwGfUosmEKvn1UoNYvB9.Y2))))
			{
				continue;
			}
			iwGfUosmEKvn1UoNYvB9.X1 += double_0;
			iwGfUosmEKvn1UoNYvB9.X2 += double_0;
			iwGfUosmEKvn1UoNYvB9.Y1 += double_1;
			iwGfUosmEKvn1UoNYvB9.Y2 += double_1;
			if (!(iwGfUosmEKvn1UoNYvB9.Orientation == "V"))
			{
				if (iwGfUosmEKvn1UoNYvB9.Orientation == "H")
				{
					iwGfUosmEKvn1UoNYvB9.N0AsmoeEyRh += double_1;
				}
			}
			else
			{
				iwGfUosmEKvn1UoNYvB9.N0AsmoeEyRh += double_0;
			}
		}
		foreach (PartHitRegion partHit in x5AtIPT3SQekUNVf6eF3_0.PartHits)
		{
			if (qoMTZX99cby(new Point(0.5 * (partHit.X1 + partHit.X2), 0.5 * (partHit.Y1 + partHit.Y2))))
			{
				partHit.X1 += double_0;
				partHit.X2 += double_0;
				partHit.Y1 += double_1;
				partHit.Y2 += double_1;
				Rect t4IT3DasnWY = partHit.T4IT3DasnWY;
				t4IT3DasnWY.Offset(double_0, double_1);
				partHit.T4IT3DasnWY = t4IT3DasnWY;
				for (int num10 = 0; num10 < partHit.Poly.Count; num10++)
				{
					List<Point> poly = partHit.Poly;
					int index5 = num10;
					val = partHit.Poly[num10];
					double num11 = val.X + double_0;
					val = partHit.Poly[num10];
					poly[index5] = new Point(num11, val.Y + double_1);
				}
			}
		}
		eR0h3973i1d.SufT30BaJOO += double_0;
		eR0h3973i1d.ugcT32IDRCI += double_1;
		Rect x5IT3yhYw7K = eR0h3973i1d.x5IT3yhYw7K;
		x5IT3yhYw7K.Offset(double_0, double_1);
		eR0h3973i1d.x5IT3yhYw7K = x5IT3yhYw7K;
		bool okFTZrFP8p2(Point val2)
		{
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int num12 = 0;
			while (true)
			{
				if (num12 >= x5AtIPT3SQekUNVf6eF3_0.Placements.Count)
				{
					return false;
				}
				if (num12 != int_0 && x5AtIPT3SQekUNVf6eF3_0.Placements[num12].x5IT3yhYw7K.Contains(val2) && !eR0h3973i1d.x5IT3yhYw7K.Contains(val2))
				{
					break;
				}
				num12++;
			}
			return true;
		}
		bool qoMTZX99cby(Point val2)
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			if (x5AtIPT3SQekUNVf6eF3_0.Placements.Count == 1)
			{
				return true;
			}
			if (kTDh3xQrl4V.Contains(val2))
			{
				return !okFTZrFP8p2(val2);
			}
			return false;
		}
	}

	private static void FgBTZvnLxrK(DrawingScene drawingScene_0, Point point_0, Point point_1, Vector vector_0, string string_0, double double_0, double double_1, ref Rect rect_0)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		Vector val = point_1 - point_0;
		double SFph3mGaI24;
		double eugh3c1joA3;
		double IOnh33fwufa;
		double PpSh3TsOlnA;
		Rect q9Gh3RgbUgv;
		if (val.Length >= 1E-06)
		{
			Vector val2 = val;
			val2.Normalize();
			if (vector_0.Length >= 1E-06)
			{
				vector_0.Normalize();
			}
			else
			{
				vector_0 = new Vector(0.0 - val2.Y, val2.X);
			}
			drawingScene_0.Lines.Add(new SceneLine
			{
				X1 = point_0.X,
				Y1 = point_0.Y,
				X2 = point_1.X,
				Y2 = point_1.Y,
				Layer = "HT_grid",
				Symbol = true,
				fswsmQdDQEI = "CENTER"
			});
			SFph3mGaI24 = 3.5 * double_1;
			eugh3c1joA3 = 5.5 * double_1;
			IOnh33fwufa = 2.2 * double_1;
			PpSh3TsOlnA = Math.PI / 10.0;
			q9Gh3RgbUgv = rect_0;
			kwLTZ0ASlIq(point_0, val2);
			kwLTZ0ASlIq(point_1, -val2);
			rect_0 = q9Gh3RgbUgv;
		}
		void kwLTZ0ASlIq(Point val4, Vector val5)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01be: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0201: Unknown result type (might be due to invalid IL or missing references)
			//IL_0202: Unknown result type (might be due to invalid IL or missing references)
			//IL_0204: Unknown result type (might be due to invalid IL or missing references)
			//IL_0215: Unknown result type (might be due to invalid IL or missing references)
			//IL_0216: Unknown result type (might be due to invalid IL or missing references)
			//IL_0218: Unknown result type (might be due to invalid IL or missing references)
			//IL_0234: Unknown result type (might be due to invalid IL or missing references)
			//IL_0236: Unknown result type (might be due to invalid IL or missing references)
			//IL_024b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0250: Unknown result type (might be due to invalid IL or missing references)
			//IL_0255: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0310: Unknown result type (might be due to invalid IL or missing references)
			Point val3 = val4 + val5 * SFph3mGaI24;
			drawingScene_0.Lines.Add(new SceneLine
			{
				X1 = val4.X,
				Y1 = val4.Y,
				X2 = val3.X,
				Y2 = val3.Y,
				Layer = "HT_net thay",
				Symbol = true
			});
			Point val6 = val4 + vector_0 * (0.28 * double_1);
			Point val7 = val3 + vector_0 * (0.28 * double_1);
			drawingScene_0.Lines.Add(new SceneLine
			{
				X1 = val6.X,
				Y1 = val6.Y,
				X2 = val7.X,
				Y2 = val7.Y,
				Layer = "HT_net thay",
				Symbol = true
			});
			Point val8 = val4 + vector_0 * eugh3c1joA3;
			drawingScene_0.Lines.Add(new SceneLine
			{
				X1 = val4.X,
				Y1 = val4.Y,
				X2 = val8.X,
				Y2 = val8.Y,
				Layer = "HT_net thay",
				Symbol = true
			});
			Vector v = -vector_0;
			Vector val9 = Rotate(v, PpSh3TsOlnA) * IOnh33fwufa;
			Vector val10 = Rotate(v, 0.0 - PpSh3TsOlnA) * IOnh33fwufa;
			ScenePolyline scenePolyline = new ScenePolyline
			{
				kjdsmf7ri0R = true,
				Layer = "HT_net thay",
				Fill = "#C0C4D0",
				Symbol = true
			};
			scenePolyline.gl8sm2foyLO.Add(val8);
			scenePolyline.gl8sm2foyLO.Add(val8 + val9);
			scenePolyline.gl8sm2foyLO.Add(val8 + val10);
			drawingScene_0.Polys.Add(scenePolyline);
			Point val11 = val8 + vector_0 * (1.8 * double_1);
			drawingScene_0.Texts.Add(new SceneText
			{
				X = val11.X,
				Y = val11.Y,
				Text = string_0,
				Height = double_0,
				Layer = "HT_Name",
				Align = "CENTER"
			});
			q9Gh3RgbUgv.Union(val4);
			q9Gh3RgbUgv.Union(val8);
			q9Gh3RgbUgv.Union(new Rect(val11.X - double_0, val11.Y - double_0, 2.0 * double_0, 2.0 * double_0));
		}
	}

	private static Vector Rotate(Vector v, double a)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector(v.X * Math.Cos(a) - v.Y * Math.Sin(a), v.X * Math.Sin(a) + v.Y * Math.Cos(a));
	}

	private static bool YMKTZBd1CGF(Point point_0, Point point_1, Point point_2, Point point_3)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		double num = Cross(point_3 - point_2, point_0 - point_2);
		double num2 = Cross(point_3 - point_2, point_1 - point_2);
		double num3 = Cross(point_1 - point_0, point_2 - point_0);
		double num4 = Cross(point_1 - point_0, point_3 - point_0);
		if (num > 0.0 == num2 > 0.0)
		{
			return false;
		}
		return num3 > 0.0 != num4 > 0.0;
	}

	private static double Cross(Vector a, Vector b)
	{
		return a.X * b.Y - a.Y * b.X;
	}

	private static bool XdwTZGZv8UI(Point point_0, Point point_1, Rect rect_0)
	{
		double num = 0.0;
		double num2 = 1.0;
		double num3 = point_1.X - point_0.X;
		double num4 = point_1.Y - point_0.Y;
		double[] array = new double[4]
		{
			0.0 - num3,
			num3,
			0.0 - num4,
			num4
		};
		double[] array2 = new double[4]
		{
			point_0.X - rect_0.Left,
			rect_0.Right - point_0.X,
			point_0.Y - rect_0.Top,
			rect_0.Bottom - point_0.Y
		};
		int num5 = 0;
		while (true)
		{
			if (num5 < 4)
			{
				if (Math.Abs(array[num5]) >= 1E-12)
				{
					double num6 = array2[num5] / array[num5];
					if (array[num5] >= 0.0)
					{
						if (!(num6 >= num))
						{
							return false;
						}
						if (!(num6 >= num2))
						{
							num2 = num6;
						}
					}
					else
					{
						if (!(num6 <= num2))
						{
							break;
						}
						if (num6 > num)
						{
							num = num6;
						}
					}
				}
				else if (array2[num5] < 0.0)
				{
					return false;
				}
				num5++;
				continue;
			}
			return true;
		}
		return false;
	}

	private static void WuvTZh3NO0S(DrawingSheetPage x5AtIPT3SQekUNVf6eF3_0, object object_1, double double_0, double double_1, bool bool_0 = true)
	{
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0401: Unknown result type (might be due to invalid IL or missing references)
		//IL_0458: Unknown result type (might be due to invalid IL or missing references)
		//IL_045d: Unknown result type (might be due to invalid IL or missing references)
		//IL_046e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0470: Unknown result type (might be due to invalid IL or missing references)
		DrawingScene scene = ((AN3bjrhTDkyOfmNeemof)object_1).Scene;
		DrawingScene scene2 = x5AtIPT3SQekUNVf6eF3_0.Scene;
		foreach (SceneLine line in scene.Lines)
		{
			line.X1 += double_0;
			line.X2 += double_0;
			line.Y1 += double_1;
			line.Y2 += double_1;
			scene2.Lines.Add(line);
		}
		Point val;
		foreach (ScenePolyline poly in scene.Polys)
		{
			for (int i = 0; i < poly.gl8sm2foyLO.Count; i++)
			{
				List<Point> gl8sm2foyLO = poly.gl8sm2foyLO;
				int index = i;
				val = poly.gl8sm2foyLO[i];
				double num = val.X + double_0;
				val = poly.gl8sm2foyLO[i];
				gl8sm2foyLO[index] = new Point(num, val.Y + double_1);
			}
			scene2.Polys.Add(poly);
		}
		foreach (SceneCircle circle in scene.Circles)
		{
			circle.CX += double_0;
			circle.CY += double_1;
			scene2.Circles.Add(circle);
		}
		foreach (SceneText text in scene.Texts)
		{
			text.X += double_0;
			text.Y += double_1;
			scene2.Texts.Add(text);
		}
		foreach (SceneLeader leader in scene.Leaders)
		{
			for (int j = 0; j < leader.gY6smd5Z7uL.Count; j++)
			{
				List<Point> gY6smd5Z7uL = leader.gY6smd5Z7uL;
				int index2 = j;
				val = leader.gY6smd5Z7uL[j];
				double num2 = val.X + double_0;
				val = leader.gY6smd5Z7uL[j];
				gY6smd5Z7uL[index2] = new Point(num2, val.Y + double_1);
			}
			scene2.Leaders.Add(leader);
		}
		foreach (SceneDimension dim in scene.Dims)
		{
			dim.X1 += double_0;
			dim.X2 += double_0;
			dim.Y1 += double_1;
			dim.Y2 += double_1;
			if (dim.Orientation == "V")
			{
				dim.N0AsmoeEyRh += double_0;
			}
			else if (dim.Orientation == "H")
			{
				dim.N0AsmoeEyRh += double_1;
			}
			scene2.Dims.Add(dim);
		}
		foreach (SheetAnnotationLayer item in ((AN3bjrhTDkyOfmNeemof)object_1).hEUhTbQppQ4)
		{
			item.P7FT3U6AnGI(double_0, double_1);
			x5AtIPT3SQekUNVf6eF3_0.Annotations.Add(item);
		}
		foreach (PartHitRegion item2 in ((AN3bjrhTDkyOfmNeemof)object_1).Nu6hTvRSj78)
		{
			item2.X1 += double_0;
			item2.X2 += double_0;
			item2.Y1 += double_1;
			item2.Y2 += double_1;
			Rect t4IT3DasnWY = item2.T4IT3DasnWY;
			t4IT3DasnWY.Offset(double_0, double_1);
			item2.T4IT3DasnWY = t4IT3DasnWY;
			x5AtIPT3SQekUNVf6eF3_0.PartHits.Add(item2);
		}
		((AN3bjrhTDkyOfmNeemof)object_1).Jc1hTB1aHGB.SufT30BaJOO += double_0;
		((AN3bjrhTDkyOfmNeemof)object_1).Jc1hTB1aHGB.ugcT32IDRCI += double_1;
		Rect x5IT3yhYw7K = ((AN3bjrhTDkyOfmNeemof)object_1).Jc1hTB1aHGB.x5IT3yhYw7K;
		x5IT3yhYw7K.Offset(double_0, double_1);
		((AN3bjrhTDkyOfmNeemof)object_1).Jc1hTB1aHGB.x5IT3yhYw7K = x5IT3yhYw7K;
		x5AtIPT3SQekUNVf6eF3_0.Placements.Add(((AN3bjrhTDkyOfmNeemof)object_1).Jc1hTB1aHGB);
		if (bool_0)
		{
			x5AtIPT3SQekUNVf6eF3_0.ViewNames.Add(((AN3bjrhTDkyOfmNeemof)object_1).V.Def.Name);
		}
	}

	[CompilerGenerated]
	internal static bool VNHTZwprALR(ProjectedDrawingView projectedDrawingView_0)
	{
		if (((AN3bjrhTDkyOfmNeemof)(object)projectedDrawingView_0).V.Def.Name != null)
		{
			return ((AN3bjrhTDkyOfmNeemof)(object)projectedDrawingView_0).V.Def.Name.StartsWith("BẢN MÃ", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	internal static bool cGx2gfr9VRa144fV5SUC()
	{
		return E6ZZ7qrMzj8mh8je8hs6 == null;
	}
}
