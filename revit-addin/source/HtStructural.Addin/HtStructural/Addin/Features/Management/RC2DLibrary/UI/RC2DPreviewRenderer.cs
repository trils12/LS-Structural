using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;

namespace HtStructural.Addin.Features.Management.RC2DLibrary.UI;

internal static class RC2DPreviewRenderer
{
	private static object x5Cwktw5ViIV2vaBoWyn;

	public static ImageSource IExL29Jjq5I(string string_0, RC2DBeamSectionModel rC2DBeamSectionModel_0)
	{
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		DrawingGroup drawingGroup = new DrawingGroup();
		using (DrawingContext drawingContext = drawingGroup.Open())
		{
			drawingContext.PushTransform(new ScaleTransform(1.0, -1.0));
			Pen pen = new Pen(Brushes.LightGray, (string_0 == "BAR_SINGLE") ? 0.6 : 3.0);
			double mm = rC2DBeamSectionModel_0.B - 2.0 * rC2DBeamSectionModel_0.Cover - rC2DBeamSectionModel_0.TieDia;
			double mm2 = rC2DBeamSectionModel_0.H - 2.0 * rC2DBeamSectionModel_0.Cover - rC2DBeamSectionModel_0.TieDia;
			switch (string_0)
			{
			case "BAR_SINGLE":
				drawingContext.DrawEllipse(null, pen, new Point(0.0, 0.0), 12.5, 12.5);
				break;
			case "ST_CROSSTIE":
				UQhL2xxOXvm(drawingContext, RC2DGeometryHelper.oumLyLOm1BO(RC2DLengthExpr.Length(mm2), RC2DLengthExpr.Length(rC2DBeamSectionModel_0.Radius), RC2DLengthExpr.Length(rC2DBeamSectionModel_0.HookLength), RC2DLengthExpr.Length(rC2DBeamSectionModel_0.HookLength)), 0.0, 0.0, pen, (rC2DBeamSectionModel_0.CrossTies.Count <= 0) ? rC2DBeamSectionModel_0.Tie : rC2DBeamSectionModel_0.CrossTies[0]);
				break;
			case "ST_RECT":
				UQhL2xxOXvm(drawingContext, RC2DGeometryHelper.Stirrup(RC2DLengthExpr.Length(mm), RC2DLengthExpr.Length(mm2), RC2DLengthExpr.Length(rC2DBeamSectionModel_0.Radius), RC2DLengthExpr.Length(rC2DBeamSectionModel_0.HookLength), RC2DLengthExpr.Length(rC2DBeamSectionModel_0.Tie.Number("HT_Hook_End_Length", rC2DBeamSectionModel_0.HookLength))), 0.0, 0.0, pen, rC2DBeamSectionModel_0.Tie);
				break;
			case "BAR_ROW":
			{
				for (int i = 0; i < 7; i++)
				{
					drawingContext.DrawEllipse(Brushes.LightGray, null, new Point((double)(100 * i), 0.0), 12.5, 12.5);
				}
				break;
			}
			case "SEC_RECT":
				drawingContext.DrawRectangle(null, pen, new Rect(0.0, 0.0, rC2DBeamSectionModel_0.B, rC2DBeamSectionModel_0.H));
				break;
			default:
				throw new InvalidOperationException("Chưa hỗ trợ xem trước Family này.");
			}
			drawingContext.Pop();
		}
		((Freezable)drawingGroup).Freeze();
		return new DrawingImage(drawingGroup);
	}

	public static ImageSource Render(RC2DBeamSectionModel beam)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		DrawingGroup drawingGroup = new DrawingGroup();
		using (DrawingContext drawingContext = drawingGroup.Open())
		{
			drawingContext.PushTransform(new ScaleTransform(1.0, -1.0));
			Pen pen = new Pen(Brushes.LightGray, 3.0);
			Pen pen_ = new Pen(Brushes.SteelBlue, 3.0);
			drawingContext.DrawRectangle(null, pen, new Rect(0.0, 0.0, beam.B, beam.H));
			double num = beam.Cover + beam.TieDia / 2.0;
			UQhL2xxOXvm(drawingContext, RC2DGeometryHelper.Stirrup(RC2DLengthExpr.Length(beam.B - 2.0 * num), RC2DLengthExpr.Length(beam.H - 2.0 * num), RC2DLengthExpr.Length(beam.Radius), RC2DLengthExpr.Length(beam.HookLength), RC2DLengthExpr.Length(beam.Tie.Number("HT_Hook_End_Length", beam.HookLength))), num, num, pen_, beam.Tie);
			foreach (RC2DComponent crossTy in beam.CrossTies)
			{
				double num2 = crossTy.Number("HT_Bar_Dia", beam.TieDia);
				UQhL2xxOXvm(drawingContext, RC2DGeometryHelper.oumLyLOm1BO(RC2DLengthExpr.Length(beam.H - 2.0 * num), RC2DLengthExpr.Length(crossTy.Number("HT_Bend_Radius", 3.0 * num2)), RC2DLengthExpr.Length(crossTy.Number("HT_Hook_Start_Length", 10.0 * num2)), RC2DLengthExpr.Length(crossTy.Number("HT_Hook_End_Length", 10.0 * num2))), beam.B / 2.0 + crossTy.Number("HT_Offset_X", 0.0), num, pen_, crossTy);
			}
			foreach (RC2DBarRow row in beam.Rows)
			{
				double num3 = (beam.B - row.Width) / 2.0;
				for (int i = 0; i < row.Count; i++)
				{
					double num4 = ((row.Count != 1) ? (num3 + row.Width * (double)i / (double)(row.Count - 1)) : (beam.B / 2.0));
					drawingContext.DrawEllipse(Brushes.LightGray, null, new Point(num4, row.Y), row.Dia / 2.0, row.Dia / 2.0);
				}
			}
			drawingContext.Pop();
		}
		((Freezable)drawingGroup).Freeze();
		return new DrawingImage(drawingGroup);
	}

	private static void UQhL2xxOXvm(DrawingContext drawingContext_0, IEnumerable<RC2DCurveSpec> ienumerable_0, double double_0, double double_1, Pen pen_0, RC2DComponent rC2DComponent_0)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		foreach (RC2DCurveSpec item in ienumerable_0)
		{
			if (item.Visibility != "HT_Show_Component")
			{
				string text = ((!item.Visibility.Contains("Start")) ? "End" : "Start");
				if (item.Visibility != "HT_Show_" + text + "Hook" + RC2DParameterValidator.Hook(rC2DComponent_0, text))
				{
					continue;
				}
			}
			Point val = new Point(double_0 + item.Start.X.Value, double_1 + item.Start.Y.Value);
			Point val2 = new Point(double_0 + item.End.X.Value, double_1 + item.End.Y.Value);
			if (item.Middle != null)
			{
				StreamGeometry streamGeometry = new StreamGeometry();
				using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
				{
					streamGeometryContext.BeginFigure(val, isFilled: false, isClosed: false);
					RC2DPointExpr middle = item.Middle;
					double num = (middle.X.Value - item.Start.X.Value) * (item.End.Y.Value - middle.Y.Value) - (middle.Y.Value - item.Start.Y.Value) * (item.End.X.Value - middle.X.Value);
					streamGeometryContext.ArcTo(val2, new Size(item.Radius.Value, item.Radius.Value), 0.0, isLargeArc: false, (!(num <= 0.0)) ? SweepDirection.Clockwise : SweepDirection.Counterclockwise, isStroked: true, isSmoothJoin: false);
				}
				drawingContext_0.DrawGeometry(null, pen_0, streamGeometry);
			}
			else
			{
				drawingContext_0.DrawLine(pen_0, val, val2);
			}
		}
	}

	internal static bool hptAjCw5n55Si6eqsJrE()
	{
		return x5Cwktw5ViIV2vaBoWyn == null;
	}
}
