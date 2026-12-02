using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.Truss.UI;

internal sealed class TrussElevationDrawer
{
	private readonly DraftingCanvas bJSlTPr4eyg;

	private readonly Action<string> qXblTRIBqTB;

	internal static object zP9EAyQBWw6A52qc0gx8;

	public TrussElevationDrawer(DraftingCanvas draftingCanvas_1, Action<string> action_1)
	{
		bJSlTPr4eyg = draftingCanvas_1;
		qXblTRIBqTB = action_1 ?? ((Action<string>)((string _) =>
		{
		}));
	}

	public void VNflTT9AAPo(TrussShopDrawingData trussShopDrawingData_0)
	{
		if (trussShopDrawingData_0 == null || trussShopDrawingData_0.Bodies.Count == 0)
		{
			return;
		}
		TrussDrawingStyles styles = bJSlTPr4eyg.Styles;
		double double_ = trussShopDrawingData_0.Bodies.Average((TrussMemberBody b) => (b.CenterStart.X + b.CenterEnd.X) / 2.0);
		double num = trussShopDrawingData_0.Bodies.Average((TrussMemberBody b) => (b.CenterStart.Y + b.CenterEnd.Y) / 2.0);
		foreach (GussetJointDetail wJRJB3hXmB2 in trussShopDrawingData_0.AllJoints)
		{
			if (wJRJB3hXmB2.PlatePolygon != null && wJRJB3hXmB2.PlatePolygon.Length >= 3)
			{
				List<TrussPoint2D> pts = wJRJB3hXmB2.PlatePolygon.Select((TrussPoint2D p) => new TrussPoint2D(p.X + wJRJB3hXmB2.NodeGlobal.X, p.Y + wJRJB3hXmB2.NodeGlobal.Y)).ToList();
				bJSlTPr4eyg.Polygon(pts, close: true, styles.sGdlc1WncNE);
			}
		}
		foreach (TrussMemberBody body in trussShopDrawingData_0.Bodies)
		{
			if (body.Corners != null && body.Corners.Length == 4)
			{
				bJSlTPr4eyg.Polygon(body.Corners, close: true, (GraphicsStyle)styles.J4llcuOwVni);
			}
			bJSlTPr4eyg.Line(body.CenterStart, body.CenterEnd, (GraphicsStyle)styles.Centerline);
		}
		foreach (TrussMemberBody body2 in trussShopDrawingData_0.Bodies)
		{
			eMrlT369P1G(body2, double_, num);
		}
		foreach (GussetJointDetail allJoint in trussShopDrawingData_0.AllJoints)
		{
			if (!string.IsNullOrEmpty(allJoint.PlateMark) && !(allJoint.PlateMark == "-"))
			{
				ko3lTZXL19l(allJoint, num);
			}
		}
		double double_2 = trussShopDrawingData_0.MinY - Paper(14.0);
		double double_3 = trussShopDrawingData_0.MinY - Paper(26.0);
		double double_4 = trussShopDrawingData_0.MaxY + Paper(14.0);
		double double_5 = trussShopDrawingData_0.MinX - Paper(14.0);
		bJSlTPr4eyg.oCrlTn3Oux0(trussShopDrawingData_0.BottomChordStationsMm, double_2, bool_0: false);
		bJSlTPr4eyg.oCrlTn3Oux0(new List<double> { trussShopDrawingData_0.MinX, trussShopDrawingData_0.MaxX }, double_3, bool_0: false);
		bJSlTPr4eyg.oCrlTn3Oux0(trussShopDrawingData_0.TopChordStationsMm, double_4, bool_0: false);
		bJSlTPr4eyg.oCrlTn3Oux0(trussShopDrawingData_0.HeightStationsMm, double_5, bool_0: true);
		bJSlTPr4eyg.Text(bJSlTPr4eyg.V7MlckuFoTi(trussShopDrawingData_0.MinX, trussShopDrawingData_0.MaxY + Paper(26.0)), $"SƠ ĐỒ DÀN {trussShopDrawingData_0.TrussName} — TL 1:{bJSlTPr4eyg.View.Scale}");
		bJSlTPr4eyg.Text(bJSlTPr4eyg.V7MlckuFoTi(trussShopDrawingData_0.MinX, trussShopDrawingData_0.MaxY + Paper(26.0) - Paper(5.0)), $"Khẩu độ {trussShopDrawingData_0.SpanMm / 1000.0:F2} m · {trussShopDrawingData_0.Bodies.Count} thanh · Thép thanh {trussShopDrawingData_0.TotalSteelWeightKg:F0} kg · Bản mã {trussShopDrawingData_0.TotalPlateWeightKg:F0} kg");
	}

	private double Paper(double mmPaper)
	{
		return bJSlTPr4eyg.EltlcoWfxSA(mmPaper) * 304.8;
	}

	private void eMrlT369P1G(TrussMemberBody trussMemberBody_0, double double_0, double double_1)
	{
		if (string.IsNullOrEmpty(trussMemberBody_0.Mark))
		{
			return;
		}
		TrussPoint2D midPoint = trussMemberBody_0.MidPoint;
		double num = trussMemberBody_0.CutEnd.X - trussMemberBody_0.CutStart.X;
		double num2 = trussMemberBody_0.CutEnd.Y - trussMemberBody_0.CutStart.Y;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (num3 >= 1E-06)
		{
			double num4 = num / num3;
			double num5 = num2 / num3;
			double num6 = 0.0 - num5;
			double num7 = num4;
			double num8 = midPoint.X - double_0;
			double num9 = midPoint.Y - double_1;
			if (!(num6 * num8 + num7 * num9 >= 0.0))
			{
				num6 = 0.0 - num6;
				num7 = 0.0 - num7;
			}
			double num10 = Paper(3.2) + trussMemberBody_0.ProfileDepthMm / 2.0;
			XYZ at = bJSlTPr4eyg.V7MlckuFoTi(midPoint.X + num6 * num10, midPoint.Y + num7 * num10);
			double num11 = Math.Atan2(num5, num4);
			if (!(num11 <= Math.PI / 2.0))
			{
				num11 -= Math.PI;
			}
			if (!(num11 >= -Math.PI / 2.0))
			{
				num11 += Math.PI;
			}
			bJSlTPr4eyg.Text(at, trussMemberBody_0.Mark, HorizontalTextAlignment.Center, VerticalTextAlignment.Middle, num11);
		}
	}

	private void ko3lTZXL19l(GussetJointDetail gussetJointDetail_0, double double_0)
	{
		double num = ((gussetJointDetail_0.NodeGlobal.Y < double_0) ? (-1.0) : 1.0);
		double num2 = Paper(7.0);
		TrussPoint2D a = new TrussPoint2D(gussetJointDetail_0.NodeGlobal.X, gussetJointDetail_0.NodeGlobal.Y);
		TrussPoint2D b = new TrussPoint2D(gussetJointDetail_0.NodeGlobal.X, gussetJointDetail_0.NodeGlobal.Y + num * num2);
		bJSlTPr4eyg.Line(a, b, bJSlTPr4eyg.Styles.sGdlc1WncNE);
		bJSlTPr4eyg.Text(bJSlTPr4eyg.V7MlckuFoTi(b.X, b.Y + num * Paper(0.8)), gussetJointDetail_0.PlateMark + "/" + gussetJointDetail_0.NodeKey, HorizontalTextAlignment.Center, (!(num <= 0.0)) ? VerticalTextAlignment.Bottom : VerticalTextAlignment.Top);
	}

	internal static bool mNd5YuQB8fnk2HFnS0Ui()
	{
		return zP9EAyQBWw6A52qc0gx8 == null;
	}
}
