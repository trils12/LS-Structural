using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.Truss.Models;

namespace HtStructural.Addin.Features.Modeling.Truss.UI;

internal sealed class GussetSideViewDrawer
{
	private readonly DraftingCanvas hFKlTrGIn4M;

	private readonly Action<string> bxIlTXZBbYj;

	internal static object oEfPQqQBuA7NPU2IrWTj;

	public GussetSideViewDrawer(DraftingCanvas draftingCanvas_1, Action<string> action_1)
	{
		hFKlTrGIn4M = draftingCanvas_1;
		bxIlTXZBbYj = action_1 ?? ((Action<string>)((string _) =>
		{
		}));
	}

	private double Paper(double mmPaper)
	{
		return hFKlTrGIn4M.EltlcoWfxSA(mmPaper) * 304.8;
	}

	public void OmGlTbyB77V(GussetJointDetail gussetJointDetail_0)
	{
		if (gussetJointDetail_0?.PlatePolygon == null || gussetJointDetail_0.PlatePolygon.Length < 3)
		{
			return;
		}
		TrussDrawingStyles styles = hFKlTrGIn4M.Styles;
		hFKlTrGIn4M.Polygon(gussetJointDetail_0.PlatePolygon, close: true, (GraphicsStyle)styles.J4llcuOwVni);
		foreach (GussetMemberStub stub in gussetJointDetail_0.Stubs)
		{
			H3VlTGSp8jZ(stub, gussetJointDetail_0);
		}
		foreach (GussetMemberStub stub2 in gussetJointDetail_0.Stubs)
		{
			TrussPoint2D trussPoint2D2 = xvslTvb0f8L(stub2);
			double num = vgilTBu9vLV(stub2) + Paper(16.0);
			hFKlTrGIn4M.Line(new TrussPoint2D((0.0 - trussPoint2D2.X) * Paper(4.0), (0.0 - trussPoint2D2.Y) * Paper(4.0)), new TrussPoint2D(trussPoint2D2.X * num, trussPoint2D2.Y * num), (GraphicsStyle)styles.Centerline);
		}
		double num2 = Paper(2.5);
		hFKlTrGIn4M.Line(new TrussPoint2D(0.0 - num2, 0.0), new TrussPoint2D(num2, 0.0), styles.sGdlc1WncNE);
		hFKlTrGIn4M.Line(new TrussPoint2D(0.0, 0.0 - num2), new TrussPoint2D(0.0, num2), styles.sGdlc1WncNE);
		double num3 = gussetJointDetail_0.PlatePolygon.Min((TrussPoint2D p) => p.X);
		double num4 = gussetJointDetail_0.PlatePolygon.Max((TrussPoint2D p) => p.X);
		double num5 = gussetJointDetail_0.PlatePolygon.Min((TrussPoint2D p) => p.Y);
		double num6 = gussetJointDetail_0.PlatePolygon.Max((TrussPoint2D p) => p.Y);
		hFKlTrGIn4M.oCrlTn3Oux0(new List<double> { num3, num4 }, num5 - Paper(12.0), bool_0: false);
		hFKlTrGIn4M.oCrlTn3Oux0(new List<double> { num5, num6 }, num3 - Paper(12.0), bool_0: true);
		foreach (GussetMemberStub stub3 in gussetJointDetail_0.Stubs)
		{
			if (stub3.Type != TrussMemberType.TopChord && stub3.Type != TrussMemberType.BottomChord && !(stub3.LapLengthMm <= 1.0))
			{
				double double_ = Math.Atan2(xvslTvb0f8L(stub3).Y, xvslTvb0f8L(stub3).X);
				double double_2 = stub3.ProfileHeightMm / 2.0 + Paper(7.0);
				hFKlTrGIn4M.HOolctEc8rq(new TrussPoint2D(0.0, 0.0), double_, new List<double>
				{
					0.0,
					stub3.SetbackMm,
					stub3.SetbackMm + stub3.LapLengthMm
				}, double_2);
			}
		}
		foreach (GussetMemberStub stub4 in gussetJointDetail_0.Stubs)
		{
			OJJlThM4Gwj(stub4);
		}
		p9MlTw5vcXT(gussetJointDetail_0, num4, num5, num6);
		l05lTQD013a(gussetJointDetail_0, num3, num5, num6);
		bxIlTXZBbYj($"[Gusset] {gussetJointDetail_0.NodeKey}/{gussetJointDetail_0.PlateMark}: {gussetJointDetail_0.Stubs.Count} thanh (kem Mat canh 1-1)");
	}

	private static TrussPoint2D xvslTvb0f8L(GussetMemberStub haOaxWlRxPIauwbm3RS9_0)
	{
		double num = haOaxWlRxPIauwbm3RS9_0.AxisEnd.X - haOaxWlRxPIauwbm3RS9_0.AxisStart.X;
		double num2 = haOaxWlRxPIauwbm3RS9_0.AxisEnd.Y - haOaxWlRxPIauwbm3RS9_0.AxisStart.Y;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (num3 >= 1E-06)
		{
			return new TrussPoint2D(num / num3, num2 / num3);
		}
		double num4 = haOaxWlRxPIauwbm3RS9_0.AngleDeg * Math.PI / 180.0;
		return new TrussPoint2D(Math.Cos(num4), Math.Sin(num4));
	}

	private static double vgilTBu9vLV(GussetMemberStub haOaxWlRxPIauwbm3RS9_0)
	{
		double num = haOaxWlRxPIauwbm3RS9_0.AxisEnd.X - haOaxWlRxPIauwbm3RS9_0.AxisStart.X;
		double num2 = haOaxWlRxPIauwbm3RS9_0.AxisEnd.Y - haOaxWlRxPIauwbm3RS9_0.AxisStart.Y;
		return Math.Sqrt(num * num + num2 * num2) + haOaxWlRxPIauwbm3RS9_0.SetbackMm;
	}

	private void H3VlTGSp8jZ(GussetMemberStub haOaxWlRxPIauwbm3RS9_0, GussetJointDetail gussetJointDetail_0)
	{
		TrussDrawingStyles styles = hFKlTrGIn4M.Styles;
		TrussPoint2D eFNJBZIBqjf = xvslTvb0f8L(haOaxWlRxPIauwbm3RS9_0);
		TrussPoint2D n = new TrussPoint2D(0.0 - eFNJBZIBqjf.Y, eFNJBZIBqjf.X);
		double num = ((haOaxWlRxPIauwbm3RS9_0.ProfileHeightMm <= 0.0) ? 60.0 : haOaxWlRxPIauwbm3RS9_0.ProfileHeightMm) / 2.0;
		int num2;
		double num3;
		if (haOaxWlRxPIauwbm3RS9_0.Type != TrussMemberType.TopChord)
		{
			num2 = ((haOaxWlRxPIauwbm3RS9_0.Type == TrussMemberType.BottomChord) ? 1 : 0);
			if (num2 == 0)
			{
				num3 = haOaxWlRxPIauwbm3RS9_0.SetbackMm;
				goto IL_0085;
			}
		}
		else
		{
			num2 = 1;
		}
		num3 = 0.0;
		goto IL_0085;
		IL_0085:
		double double_ = num3;
		double double_2 = haOaxWlRxPIauwbm3RS9_0.SetbackMm + Math.Max(haOaxWlRxPIauwbm3RS9_0.LapLengthMm, Paper(4.0)) + Paper(16.0);
		hFKlTrGIn4M.Line(IwYlT6mJ9lW(double_, num), IwYlT6mJ9lW(double_2, num), (GraphicsStyle)styles.J4llcuOwVni);
		hFKlTrGIn4M.Line(IwYlT6mJ9lW(double_, 0.0 - num), IwYlT6mJ9lW(double_2, 0.0 - num), (GraphicsStyle)styles.J4llcuOwVni);
		if (num2 == 0)
		{
			hFKlTrGIn4M.Line(IwYlT6mJ9lW(double_, num), IwYlT6mJ9lW(double_, 0.0 - num), (GraphicsStyle)styles.J4llcuOwVni);
		}
		if (haOaxWlRxPIauwbm3RS9_0.IsDoubleAngle && !(haOaxWlRxPIauwbm3RS9_0.LegThicknessMm <= 0.0))
		{
			double legThicknessMm = haOaxWlRxPIauwbm3RS9_0.LegThicknessMm;
			hFKlTrGIn4M.Line(IwYlT6mJ9lW(double_, num - legThicknessMm), IwYlT6mJ9lW(double_2, num - legThicknessMm), styles.sGdlc1WncNE);
			hFKlTrGIn4M.Line(IwYlT6mJ9lW(double_, 0.0 - num + legThicknessMm), IwYlT6mJ9lW(double_2, 0.0 - num + legThicknessMm), styles.sGdlc1WncNE);
			double num4 = ((!(haOaxWlRxPIauwbm3RS9_0.GapMm <= 0.0)) ? (haOaxWlRxPIauwbm3RS9_0.GapMm / 2.0) : (gussetJointDetail_0.PlateThicknessMm / 2.0));
			hFKlTrGIn4M.Line(IwYlT6mJ9lW(double_, num4), IwYlT6mJ9lW(double_2, num4), (GraphicsStyle)styles.Centerline);
			hFKlTrGIn4M.Line(IwYlT6mJ9lW(double_, 0.0 - num4), IwYlT6mJ9lW(double_2, 0.0 - num4), (GraphicsStyle)styles.Centerline);
		}
		double dirRad = Math.Atan2(eFNJBZIBqjf.Y, eFNJBZIBqjf.X);
		hFKlTrGIn4M.BreakLine(IwYlT6mJ9lW(double_2, 0.0), dirRad, num * 2.2, (GraphicsStyle)styles.J4llcuOwVni);
		double setbackMm = haOaxWlRxPIauwbm3RS9_0.SetbackMm;
		double num5 = haOaxWlRxPIauwbm3RS9_0.SetbackMm + ((haOaxWlRxPIauwbm3RS9_0.WeldContactLengthMm <= 1.0) ? haOaxWlRxPIauwbm3RS9_0.LapLengthMm : haOaxWlRxPIauwbm3RS9_0.WeldContactLengthMm);
		if (num5 > setbackMm + 1.0)
		{
			hFKlTrGIn4M.wrnlcpnQGac(IwYlT6mJ9lW(setbackMm, num), IwYlT6mJ9lW(num5, num), -1, 2.2, 2.0, styles.sGdlc1WncNE);
			hFKlTrGIn4M.wrnlcpnQGac(IwYlT6mJ9lW(setbackMm, 0.0 - num), IwYlT6mJ9lW(num5, 0.0 - num), 1, 2.2, 2.0, styles.sGdlc1WncNE);
		}
		TrussPoint2D IwYlT6mJ9lW(double num6, double num7)
		{
			return new TrussPoint2D(eFNJBZIBqjf.X * num6 + n.X * num7, eFNJBZIBqjf.Y * num6 + n.Y * num7);
		}
	}

	private void OJJlThM4Gwj(GussetMemberStub haOaxWlRxPIauwbm3RS9_0)
	{
		TrussPoint2D trussPoint2D2 = xvslTvb0f8L(haOaxWlRxPIauwbm3RS9_0);
		double num = haOaxWlRxPIauwbm3RS9_0.SetbackMm + Math.Max(haOaxWlRxPIauwbm3RS9_0.LapLengthMm * 0.65, Paper(5.0));
		TrussPoint2D a = new TrussPoint2D(trussPoint2D2.X * num, trussPoint2D2.Y * num);
		double num2 = haOaxWlRxPIauwbm3RS9_0.SetbackMm + Math.Max(haOaxWlRxPIauwbm3RS9_0.LapLengthMm, Paper(4.0)) + Paper(20.5);
		TrussPoint2D trussPoint2D3 = new TrussPoint2D(trussPoint2D2.X * num2, trussPoint2D2.Y * num2);
		double num3 = ((trussPoint2D2.X < 0.0) ? (-1.0) : 1.0) * Paper(14.0);
		TrussPoint2D b = new TrussPoint2D(trussPoint2D3.X + num3, trussPoint2D3.Y);
		hFKlTrGIn4M.Line(a, trussPoint2D3, hFKlTrGIn4M.Styles.sGdlc1WncNE);
		hFKlTrGIn4M.Line(trussPoint2D3, b, hFKlTrGIn4M.Styles.sGdlc1WncNE);
		XYZ at = hFKlTrGIn4M.V7MlckuFoTi(trussPoint2D3.X + num3 * 0.5, trussPoint2D3.Y + Paper(1.2));
		hFKlTrGIn4M.Text(at, haOaxWlRxPIauwbm3RS9_0.Mark + " (" + haOaxWlRxPIauwbm3RS9_0.ProfileName + ")", HorizontalTextAlignment.Center);
	}

	private void p9MlTw5vcXT(GussetJointDetail gussetJointDetail_0, double double_0, double double_1, double double_2)
	{
		TrussDrawingStyles styles = hFKlTrGIn4M.Styles;
		double num = ((gussetJointDetail_0.PlateThicknessMm <= 0.0) ? 10.0 : gussetJointDetail_0.PlateThicknessMm);
		double num2 = double_0 + Paper(38.0);
		double num3 = num * 0.5;
		TrussPoint2D[] pts = new TrussPoint2D[4]
		{
			new TrussPoint2D(num2 - num3, double_1),
			new TrussPoint2D(num2 + num3, double_1),
			new TrussPoint2D(num2 + num3, double_2),
			new TrussPoint2D(num2 - num3, double_2)
		};
		hFKlTrGIn4M.Polygon(pts, close: true, (GraphicsStyle)styles.J4llcuOwVni);
		hFKlTrGIn4M.Line(new TrussPoint2D(num2, double_1 - Paper(4.0)), new TrussPoint2D(num2, double_2 + Paper(4.0)), (GraphicsStyle)styles.Centerline);
		GussetMemberStub gussetMemberStub = gussetJointDetail_0.Stubs.FirstOrDefault((GussetMemberStub s) => s.Type == TrussMemberType.TopChord || s.Type == TrussMemberType.BottomChord) ?? gussetJointDetail_0.Stubs.FirstOrDefault();
		if (gussetMemberStub != null)
		{
			double num4 = ((gussetMemberStub.ProfileHeightMm <= 0.0) ? 80.0 : gussetMemberStub.ProfileHeightMm);
			double num5 = ((gussetMemberStub.LegThicknessMm <= 0.0) ? 8.0 : gussetMemberStub.LegThicknessMm);
			double num6 = ((gussetMemberStub.Type != TrussMemberType.TopChord) ? double_1 : (double_2 - num4));
			TrussPoint2D[] pts2 = new TrussPoint2D[6]
			{
				new TrussPoint2D(num2 - num3, num6),
				new TrussPoint2D(num2 - num3 - num4, num6),
				new TrussPoint2D(num2 - num3 - num4, num6 + num5),
				new TrussPoint2D(num2 - num3 - num5, num6 + num5),
				new TrussPoint2D(num2 - num3 - num5, num6 + num4),
				new TrussPoint2D(num2 - num3, num6 + num4)
			};
			hFKlTrGIn4M.Polygon(pts2, close: true, (GraphicsStyle)styles.J4llcuOwVni);
			TrussPoint2D[] pts3 = new TrussPoint2D[6]
			{
				new TrussPoint2D(num2 + num3, num6),
				new TrussPoint2D(num2 + num3 + num4, num6),
				new TrussPoint2D(num2 + num3 + num4, num6 + num5),
				new TrussPoint2D(num2 + num3 + num5, num6 + num5),
				new TrussPoint2D(num2 + num3 + num5, num6 + num4),
				new TrussPoint2D(num2 + num3, num6 + num4)
			};
			hFKlTrGIn4M.Polygon(pts3, close: true, (GraphicsStyle)styles.J4llcuOwVni);
			hFKlTrGIn4M.oCrlTn3Oux0(new List<double>
			{
				num2 - num3 - num4,
				num2 - num3,
				num2 + num3,
				num2 + num3 + num4
			}, double_1 - Paper(12.0), bool_0: false);
		}
		hFKlTrGIn4M.Text(hFKlTrGIn4M.V7MlckuFoTi(num2, double_2 + Paper(10.0)), $"MẶT CẠNH 1-1 — TL 1:{hFKlTrGIn4M.View.Scale}", HorizontalTextAlignment.Center);
	}

	private void l05lTQD013a(GussetJointDetail gussetJointDetail_0, double double_0, double double_1, double double_2)
	{
		hFKlTrGIn4M.Text(hFKlTrGIn4M.V7MlckuFoTi(double_0, double_2 + Paper(10.0)), $"{gussetJointDetail_0.TitleText} — TL 1:{hFKlTrGIn4M.View.Scale}");
		List<string> list = new List<string>
		{
			$"Bản mã {gussetJointDetail_0.PlateMark}: {gussetJointDetail_0.PlateWidthMm:F0} x {gussetJointDetail_0.PlateHeightMm:F0} x t{gussetJointDetail_0.PlateThicknessMm:F0} — {gussetJointDetail_0.PlateWeightKg:F2} kg",
			gussetJointDetail_0.NodeType ?? string.Empty,
			"Liên kết hàn. Đường hàn thể hiện bằng răng lược dọc mép tiếp xúc."
		};
		foreach (GussetMemberStub item in gussetJointDetail_0.Stubs.OrderBy((GussetMemberStub x) => x.Mark, StringComparer.Ordinal))
		{
			bool flag = item.Type == TrussMemberType.TopChord || item.Type == TrussMemberType.BottomChord;
			double num = ((item.WeldContactLengthMm <= 1.0) ? item.LapLengthMm : item.WeldContactLengthMm);
			list.Add((!flag) ? string.Format(CultureInfo.InvariantCulture, "{0} {1}: lùi đầu a={2:F0}, chồng L={3:F0}, đường hàn Lw={4:F0}", item.Mark, item.ProfileName, item.SetbackMm, item.LapLengthMm, num) : string.Format(CultureInfo.InvariantCulture, "{0} {1} (chạy liên tục qua nút) — đường hàn Lw={2:F0}", item.Mark, item.ProfileName, num));
		}
		double num2 = double_1 - Paper(21.0);
		foreach (string item2 in list.Where((string x) => !string.IsNullOrWhiteSpace(x)))
		{
			hFKlTrGIn4M.Text(hFKlTrGIn4M.V7MlckuFoTi(double_0, num2), item2, HorizontalTextAlignment.Left, VerticalTextAlignment.Top);
			num2 -= Paper(4.2);
		}
	}

	internal static bool nxTK9EQB1mOI6OsdAsu3()
	{
		return oEfPQqQBuA7NPU2IrWTj == null;
	}
}
