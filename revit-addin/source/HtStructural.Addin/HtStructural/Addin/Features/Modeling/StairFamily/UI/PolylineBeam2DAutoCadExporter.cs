using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using HtStructural.Addin.Features.Rebar.Beam.DamGayKhuc2D.Models;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

public static class PolylineBeam2DAutoCadExporter
{
	internal static object bxfDyfQmRQOoMguwvX3N;

	[DllImport("ole32.dll", EntryPoint = "CLSIDFromProgID")]
	private static extern int wHBeRFys02Z([MarshalAs(UnmanagedType.LPWStr)] string string_0, out Guid guid_0);

	[DllImport("oleaut32.dll", PreserveSig = false)]
	private static extern void GetActiveObject(ref Guid rclsid, nint pvReserved, [MarshalAs(UnmanagedType.IUnknown)] out object ppunk);

	private static object GetActiveComObject(string progId)
	{
		if (wHBeRFys02Z(progId, out var guid_) != 0)
		{
			throw new COMException("ProgID not found: " + progId);
		}
		GetActiveObject(ref guid_, IntPtr.Zero, out var ppunk);
		return ppunk;
	}

	public static string YAbeRYmKJw7(IList<PolylineBeamDrawingPage> ilist_0, string string_0)
	{
		if (ilist_0 == null || ilist_0.Count == 0)
		{
			return "Chưa có trang bản vẽ để xuất sang AutoCAD.";
		}
		dynamic val = null;
		try
		{
			val = GetActiveComObject("AutoCAD.Application");
		}
		catch
		{
			Type typeFromProgID = Type.GetTypeFromProgID("AutoCAD.Application");
			if (typeFromProgID != null)
			{
				val = Activator.CreateInstance(typeFromProgID);
			}
		}
		if (!((val == null) ? true : false))
		{
			val.Visible = true;
			dynamic val2 = null;
			try
			{
				val2 = val.ActiveDocument;
			}
			catch
			{
			}
			if (val2 == null)
			{
				val2 = val.Documents.Add();
			}
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HtStructural", "Template");
			Directory.CreateDirectory(text);
			string text2 = Path.Combine(text, "ht_polyline_beam_2d_export.lsp");
			string contents = a3eeRd3as89(ilist_0, string_0, ResolveIsoHtTemplatePath(), out var int_);
			File.WriteAllText(text2, contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			string value = text.Replace("\\", "/");
			string value2 = text2.Replace("\\", "/");
			string text3 = $"(setvar \"SECURELOAD\" 0) (if (not (vl-string-search (strcase \"{value}\") (strcase (getvar \"TRUSTEDPATHS\")))) (setvar \"TRUSTEDPATHS\" (strcat (getvar \"TRUSTEDPATHS\") \";\" \"{value}\"))) (load \"{value2}\")\n";
			val2.SendCommand(text3);
			return $"Đã xuất {int_} đối tượng ({ilist_0.Count} tờ bản vẽ dầm {string_0}) sang AutoCAD.";
		}
		return "Không tìm thấy AutoCAD. Vui lòng mở AutoCAD trước khi xuất.";
	}

	private static string a3eeRd3as89(IList<PolylineBeamDrawingPage> ilist_0, string string_0, string string_1, out int int_0)
	{
		int_0 = 0;
		double num = Math.Max(1.0, ilist_0[0].FrameScale);
		StringBuilder stringBuilder = new StringBuilder();
		string value = Esc((string_1 ?? string.Empty).Replace("\\", "/"));
		stringBuilder.AppendLine(";; HT STRUCTURAL - POLYLINE BEAM 2D SHOP DRAWING EXPORT (ISO_HT.DWG)");
		stringBuilder.AppendLine("(vl-load-com)");
		stringBuilder.AppendLine("(setq *ht_ms* nil)");
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(6714, 4, stringBuilder2);
		handler.AppendLiteral("\n(defun _ht_ensure_template (doc / acad ver dbx col_objs sa nm)\n  (if (and (/= \"");
		handler.AppendFormatted(value);
		handler.AppendLiteral("\" \"\") (findfile \"");
		handler.AppendFormatted(value);
		handler.AppendLiteral("\") (null (tblsearch \"STYLE\" \"HT_text\")))\n    (progn\n      (setq acad (vlax-get-acad-object))\n      (setq ver (substr (getvar \"ACADVER\") 1 2))\n      (setq dbx (vl-catch-all-apply 'vla-GetInterfaceObject (list acad (strcat \"ObjectDBX.AxDbDocument.\" ver))))\n      (if (or (vl-catch-all-error-p dbx) (null dbx))\n        (setq dbx (vl-catch-all-apply 'vla-GetInterfaceObject (list acad \"ObjectDBX.AxDbDocument\")))\n      )\n      (if (and dbx (not (vl-catch-all-error-p dbx)))\n        (progn\n          (vl-catch-all-apply 'vla-Open (list dbx \"");
		handler.AppendFormatted(value);
		handler.AppendLiteral("\"))\n          (foreach tbl_getter (list 'vla-get-Linetypes 'vla-get-Layers 'vla-get-TextStyles 'vla-get-DimStyles)\n            (setq col_objs nil)\n            (vlax-for item (vl-catch-all-apply tbl_getter (list dbx))\n              (setq nm (strcase (vla-get-Name item)))\n              (if (and (/= nm \"0\") (/= nm \"DEFPOINTS\") (/= nm \"BYLAYER\") (/= nm \"BYBLOCK\") (/= nm \"CONTINUOUS\") (/= nm \"STANDARD\"))\n                (setq col_objs (cons item col_objs))\n              )\n            )\n            (if col_objs\n              (progn\n                (setq sa (vlax-make-safearray vlax-vbObject (cons 0 (1- (length col_objs)))))\n                (vlax-safearray-fill sa (reverse col_objs))\n                (vl-catch-all-apply 'vla-CopyObjects (list dbx sa (vl-catch-all-apply tbl_getter (list doc))))\n              )\n            )\n          )\n          (vl-catch-all-apply 'vlax-release-object (list dbx))\n        )\n      )\n    )\n  )\n)\n\n(defun _ht_ensure_lyr (doc nm col lt / lyr)\n  (if (vl-catch-all-error-p (setq lyr (vl-catch-all-apply 'vla-Item (list (vla-get-Layers doc) nm))))\n    (progn\n      (setq lyr (vla-Add (vla-get-Layers doc) nm))\n      (vl-catch-all-apply 'vla-put-Color (list lyr col))\n      (if (and lt (/= lt \"\"))\n        (progn\n          (vl-catch-all-apply 'vla-Load (list (vla-get-Linetypes doc) lt \"acadiso.lin\"))\n          (vl-catch-all-apply 'vla-put-Linetype (list lyr lt))\n        )\n      )\n    )\n  )\n  lyr\n)\n\n(defun _ht_l (x1 y1 x2 y2 lyr / o)\n  (setq o (vla-AddLine *ht_ms* (vlax-3d-point x1 y1 0.0) (vlax-3d-point x2 y2 0.0)))\n  (vl-catch-all-apply 'vla-put-Layer (list o lyr))\n  (if (or (= (strcase lyr) \"HT_NET KHUAT\") (= (strcase lyr) \"HT_GRID\"))\n    (vl-catch-all-apply 'vla-put-LinetypeScale (list o ");
		handler.AppendFormatted(YvOeRz9VRoD(num * 0.8));
		handler.AppendLiteral("))\n  )\n  o\n)\n\n(defun _ht_c (cx cy r lyr solid / o h loopSa)\n  (setq o (vla-AddCircle *ht_ms* (vlax-3d-point cx cy 0.0) r))\n  (vl-catch-all-apply 'vla-put-Layer (list o lyr))\n  (if solid\n    (progn\n      (setq h (vl-catch-all-apply 'vla-AddHatch (list *ht_ms* acHatchPatternTypePreDefined \"SOLID\" :vlax-false)))\n      (if (and h (not (vl-catch-all-error-p h)))\n        (progn\n          (vl-catch-all-apply 'vla-put-Layer (list h lyr))\n          (setq loopSa (vlax-make-safearray vlax-vbObject '(0 . 0)))\n          (vlax-safearray-put-element loopSa 0 o)\n          (vl-catch-all-apply 'vla-AppendOuterLoop (list h loopSa))\n          (vl-catch-all-apply 'vla-Evaluate (list h))\n        )\n      )\n    )\n  )\n  o\n)\n\n(defun _ht_p (coords closed lyr solid / sa o h loopSa)\n  (setq sa (vlax-make-safearray vlax-vbDouble (cons 0 (1- (length coords)))))\n  (vlax-safearray-fill sa coords)\n  (setq o (vla-AddLightWeightPolyline *ht_ms* sa))\n  (vla-put-Closed o (if closed :vlax-true :vlax-false))\n  (vl-catch-all-apply 'vla-put-Layer (list o lyr))\n  (if (and closed solid)\n    (progn\n      (setq h (vl-catch-all-apply 'vla-AddHatch (list *ht_ms* acHatchPatternTypePreDefined \"SOLID\" :vlax-false)))\n      (if (and h (not (vl-catch-all-error-p h)))\n        (progn\n          (vl-catch-all-apply 'vla-put-Layer (list h lyr))\n          (setq loopSa (vlax-make-safearray vlax-vbObject '(0 . 0)))\n          (vlax-safearray-put-element loopSa 0 o)\n          (vl-catch-all-apply 'vla-AppendOuterLoop (list h loopSa))\n          (vl-catch-all-apply 'vla-Evaluate (list h))\n        )\n      )\n    )\n  )\n  o\n)\n\n(defun _ht_t (txt x y h lyr align angRad / o pt)\n  (setq pt (vlax-3d-point x y 0.0))\n  (setq o (vla-AddText *ht_ms* txt pt h))\n  (if (tblsearch \"STYLE\" \"HT_text\") (vl-catch-all-apply 'vla-put-StyleName (list o \"HT_text\")))\n  (vl-catch-all-apply 'vla-put-Layer (list o lyr))\n  (cond\n    ((= align \"CENTER\") (vl-catch-all-apply 'vla-put-Alignment (list o acAlignmentMiddleCenter)))\n    ((= align \"RIGHT\") (vl-catch-all-apply 'vla-put-Alignment (list o acAlignmentMiddleRight)))\n    (T (vl-catch-all-apply 'vla-put-Alignment (list o acAlignmentMiddleLeft)))\n  )\n  (vl-catch-all-apply 'vla-put-TextAlignmentPoint (list o pt))\n  (vl-catch-all-apply 'vla-put-Rotation (list o angRad))\n  (vl-catch-all-apply 'vla-put-TextAlignmentPoint (list o pt))\n  o\n)\n\n(defun _ht_cfg_dim (o txt sf / )\n  (vl-catch-all-apply 'vla-put-Layer (list o \"HT_dim\"))\n  (cond\n    ((tblsearch \"DIMSTYLE\" \"HT_dim_20\")\n      (vl-catch-all-apply 'vla-put-StyleName (list o \"HT_dim_20\"))\n    )\n    ((tblsearch \"DIMSTYLE\" \"HT_dim_10\")\n      (vl-catch-all-apply 'vla-put-StyleName (list o \"HT_dim_10\"))\n    )\n  )\n  (if (tblsearch \"STYLE\" \"HT_text\")\n    (vl-catch-all-apply 'vla-put-TextStyle (list o \"HT_text\"))\n  )\n  (vl-catch-all-apply 'vla-put-ScaleFactor (list o sf))\n  (vl-catch-all-apply 'vla-put-TextHeight (list o 1.8))\n  (vl-catch-all-apply 'vla-put-ArrowheadType (list o acArrowOblique))\n  (vl-catch-all-apply 'vla-put-Arrowhead1Type (list o acArrowOblique))\n  (vl-catch-all-apply 'vla-put-Arrowhead2Type (list o acArrowOblique))\n  (vl-catch-all-apply 'vla-put-ArrowheadSize (list o 1.2))\n  (vl-catch-all-apply 'vla-put-ExtensionLineExtend (list o 1.0))\n  (vl-catch-all-apply 'vla-put-ExtensionLineOffset (list o 0.6))\n  (vl-catch-all-apply 'vla-put-TextGap (list o 0.5))\n  (vl-catch-all-apply 'vla-put-TextInsideAlign (list o :vlax-false))\n  (vl-catch-all-apply 'vla-put-TextOutsideAlign (list o :vlax-false))\n  (vl-catch-all-apply 'vla-put-TextInside (list o :vlax-true))\n  (vl-catch-all-apply 'vla-put-ForceLineInside (list o :vlax-true))\n  (vl-catch-all-apply 'vla-put-VerticalTextPosition (list o acAbove))\n  (vl-catch-all-apply 'vla-put-TextMovement (list o 2))\n  (vl-catch-all-apply 'vla-put-PrimaryUnitsPrecision (list o acDimPrecisionZero))\n  (if (and txt (/= txt \"\"))\n    (vl-catch-all-apply 'vla-put-TextOverride (list o txt))\n    (vl-catch-all-apply 'vla-put-TextOverride (list o \"\"))\n  )\n  o\n)\n\n(defun _ht_d (x1 y1 x2 y2 px py rot txt sf / o)\n  (setq o (vla-AddDimRotated *ht_ms* (vlax-3d-point x1 y1 0.0) (vlax-3d-point x2 y2 0.0) (vlax-3d-point px py 0.0) rot))\n  (_ht_cfg_dim o txt sf)\n)\n\n(defun _ht_da (x1 y1 x2 y2 px py txt sf / o)\n  (setq o (vla-AddDimAligned *ht_ms* (vlax-3d-point x1 y1 0.0) (vlax-3d-point x2 y2 0.0) (vlax-3d-point px py 0.0)))\n  (_ht_cfg_dim o txt sf)\n)\n");
		stringBuilder3.AppendLine(ref handler);
		stringBuilder.AppendLine("(defun c:HT_DRAW_POLYLINE_BEAM_2D ( / acad doc)");
		stringBuilder.AppendLine("  (setq acad (vlax-get-acad-object))");
		stringBuilder.AppendLine("  (setq doc (vla-get-ActiveDocument acad))");
		stringBuilder.AppendLine("  (setq *ht_ms* (vla-get-ModelSpace doc))");
		stringBuilder.AppendLine("  (setvar \"MEASUREMENT\" 1)");
		stringBuilder.AppendLine("  (_ht_ensure_template doc)");
		stringBuilder.AppendLine("  (_ht_ensure_lyr doc \"HT_net thay\" 2 \"\")");
		stringBuilder.AppendLine("  (_ht_ensure_lyr doc \"HT_net khuat\" 8 \"HIDDEN\")");
		stringBuilder.AppendLine("  (_ht_ensure_lyr doc \"HT_thep chu\" 4 \"\")");
		stringBuilder.AppendLine("  (_ht_ensure_lyr doc \"HT_thep dai\" 140 \"\")");
		stringBuilder.AppendLine("  (_ht_ensure_lyr doc \"HT_dim\" 8 \"\")");
		stringBuilder.AppendLine("  (_ht_ensure_lyr doc \"HT_text\" 3 \"\")");
		stringBuilder.AppendLine("  (_ht_ensure_lyr doc \"HT_Name\" 4 \"\")");
		stringBuilder.AppendLine("  (_ht_ensure_lyr doc \"HT_Link\" 8 \"\")");
		stringBuilder.AppendLine("  (_ht_ensure_lyr doc \"HT_net khung\" 3 \"\")");
		stringBuilder.AppendLine("  (_ht_ensure_lyr doc \"HT_manh\" 8 \"\")");
		stringBuilder.AppendLine("  (_ht_ensure_lyr doc \"HT_grid\" 8 \"CENTER\")");
		stringBuilder.AppendLine("  (_ht_ensure_lyr doc \"HT_net manh\" 8 \"\")");
		stringBuilder.AppendLine("  (vl-catch-all-apply 'vla-Load (list (vla-get-Linetypes doc) \"HIDDEN\" \"acadiso.lin\"))");
		double num2 = 0.0;
		foreach (PolylineBeamDrawingPage item in ilist_0)
		{
			double NcaJnymJZ1y = num2;
			double num3 = Math.Max(1.0, item.FrameScale);
			Func<double, double> X = (double x) => x + NcaJnymJZ1y;
			DrawingScene scene = item.Scene;
			foreach (Tuple<double, double, double, double> item2 in item.TitleBlockPreviewLinesScene)
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder4 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(28, 4, stringBuilder2);
				handler.AppendLiteral("  (_ht_l ");
				handler.AppendFormatted(YvOeRz9VRoD(X(item2.Item1)));
				handler.AppendLiteral(" ");
				handler.AppendFormatted(YvOeRz9VRoD(item2.Item2));
				handler.AppendLiteral(" ");
				handler.AppendFormatted(YvOeRz9VRoD(X(item2.Item3)));
				handler.AppendLiteral(" ");
				handler.AppendFormatted(YvOeRz9VRoD(item2.Item4));
				handler.AppendLiteral(" \"HT_net khung\")");
				stringBuilder4.AppendLine(ref handler);
				int_0++;
			}
			foreach (SceneLine line in scene.Lines)
			{
				if (Math.Abs(line.X1 - line.X2) >= 0.001 || !(Math.Abs(line.Y1 - line.Y2) < 0.001))
				{
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder5 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(16, 5, stringBuilder2);
					handler.AppendLiteral("  (_ht_l ");
					handler.AppendFormatted(YvOeRz9VRoD(X(line.X1)));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(YvOeRz9VRoD(line.Y1));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(YvOeRz9VRoD(X(line.X2)));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(YvOeRz9VRoD(line.Y2));
					handler.AppendLiteral(" \"");
					handler.AppendFormatted(Esc(line.Layer));
					handler.AppendLiteral("\")");
					stringBuilder5.AppendLine(ref handler);
					int_0++;
				}
			}
			foreach (SceneCircle circle in scene.Circles)
			{
				if (!(circle.R < 0.01))
				{
					bool flag = !string.IsNullOrEmpty(circle.Fill);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder6 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(16, 5, stringBuilder2);
					handler.AppendLiteral("  (_ht_c ");
					handler.AppendFormatted(YvOeRz9VRoD(X(circle.CX)));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(YvOeRz9VRoD(circle.CY));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(YvOeRz9VRoD(circle.R));
					handler.AppendLiteral(" \"");
					handler.AppendFormatted(Esc(circle.Layer));
					handler.AppendLiteral("\" ");
					handler.AppendFormatted((!flag) ? "nil" : "T");
					handler.AppendLiteral(")");
					stringBuilder6.AppendLine(ref handler);
					int_0++;
				}
			}
			foreach (ScenePolyline poly in scene.Polys)
			{
				if (poly.gl8sm2foyLO != null && poly.gl8sm2foyLO.Count >= 2)
				{
					string value2 = string.Join(" ", poly.gl8sm2foyLO.Select((Point p) => YvOeRz9VRoD(X(p.X)) + " " + YvOeRz9VRoD(p.Y)));
					bool flag2 = poly.kjdsmf7ri0R && poly.Symbol && (poly.Layer ?? "").IndexOf("Name", StringComparison.OrdinalIgnoreCase) >= 0;
					string value3 = $"(_ht_p (list {value2}) {((!poly.kjdsmf7ri0R) ? "nil" : "T")} \"{Esc(poly.Layer)}\" {((!flag2) ? "nil" : "T")})";
					if (!string.Equals(poly.JSxsmINC5fp, "DASHED", StringComparison.OrdinalIgnoreCase) || string.Equals(poly.Layer, "HT_net khuat", StringComparison.OrdinalIgnoreCase))
					{
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder7 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(2, 1, stringBuilder2);
						handler.AppendLiteral("  ");
						handler.AppendFormatted(value3);
						stringBuilder7.AppendLine(ref handler);
					}
					else
					{
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder8 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(139, 1, stringBuilder2);
						handler.AppendLiteral("  (progn (setq _o ");
						handler.AppendFormatted(value3);
						handler.AppendLiteral(") (vl-catch-all-apply 'vla-put-Linetype (list _o \"HIDDEN\")) (vl-catch-all-apply 'vla-put-LinetypeScale (list _o 8.0)) _o)");
						stringBuilder8.AppendLine(ref handler);
					}
					int_0++;
				}
			}
			foreach (SceneDimension dim in scene.Dims)
			{
				if (!string.Equals(dim.Orientation, "A", StringComparison.OrdinalIgnoreCase))
				{
					bool flag3 = dim.Orientation == "V";
					double num4 = ((!flag3) ? Math.Abs(dim.X2 - dim.X1) : Math.Abs(dim.Y2 - dim.Y1));
					string string_2 = (string.IsNullOrWhiteSpace(dim.Text) ? Math.Round(num4 * dim.XYSsmklBOOc).ToString("0", CultureInfo.InvariantCulture) : dim.Text);
					double arg = ((!flag3) ? (0.5 * (dim.X1 + dim.X2)) : dim.N0AsmoeEyRh);
					double double_ = ((!flag3) ? dim.N0AsmoeEyRh : (0.5 * (dim.Y1 + dim.Y2)));
					double double_2 = ((!flag3) ? 0.0 : (Math.PI / 2.0));
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder9 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(20, 9, stringBuilder2);
					handler.AppendLiteral("  (_ht_d ");
					handler.AppendFormatted(YvOeRz9VRoD(X(dim.X1)));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(YvOeRz9VRoD(dim.Y1));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(YvOeRz9VRoD(X(dim.X2)));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(YvOeRz9VRoD(dim.Y2));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(YvOeRz9VRoD(X(arg)));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(YvOeRz9VRoD(double_));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(YvOeRz9VRoD(double_2));
					handler.AppendLiteral(" \"");
					handler.AppendFormatted(PnweRt02w85(string_2));
					handler.AppendLiteral("\" ");
					handler.AppendFormatted(YvOeRz9VRoD(num3));
					handler.AppendLiteral(")");
					stringBuilder9.AppendLine(ref handler);
					int_0++;
					continue;
				}
				double num5 = dim.X2 - dim.X1;
				double num6 = dim.Y2 - dim.Y1;
				double num7 = Math.Sqrt(num5 * num5 + num6 * num6);
				if (!(num7 < 0.001))
				{
					double num8 = (0.0 - num6) / num7;
					double num9 = num5 / num7;
					double arg2 = 0.5 * (dim.X1 + dim.X2) + num8 * dim.N0AsmoeEyRh;
					double double_3 = 0.5 * (dim.Y1 + dim.Y2) + num9 * dim.N0AsmoeEyRh;
					string string_3 = (string.IsNullOrWhiteSpace(dim.Text) ? Math.Round(num7 * dim.XYSsmklBOOc).ToString("0", CultureInfo.InvariantCulture) : dim.Text);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder10 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(20, 8, stringBuilder2);
					handler.AppendLiteral("  (_ht_da ");
					handler.AppendFormatted(YvOeRz9VRoD(X(dim.X1)));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(YvOeRz9VRoD(dim.Y1));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(YvOeRz9VRoD(X(dim.X2)));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(YvOeRz9VRoD(dim.Y2));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(YvOeRz9VRoD(X(arg2)));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(YvOeRz9VRoD(double_3));
					handler.AppendLiteral(" \"");
					handler.AppendFormatted(PnweRt02w85(string_3));
					handler.AppendLiteral("\" ");
					handler.AppendFormatted(YvOeRz9VRoD(num3));
					handler.AppendLiteral(")");
					stringBuilder10.AppendLine(ref handler);
					int_0++;
				}
			}
			foreach (SceneText text in scene.Texts)
			{
				if (!string.IsNullOrEmpty(text.Text))
				{
					string string_4 = ((!text.Underline) ? "" : "%%U") + text.Text;
					double double_4 = text.omusmaMeFcL * Math.PI / 180.0;
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder11 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(22, 7, stringBuilder2);
					handler.AppendLiteral("  (_ht_t \"");
					handler.AppendFormatted(PnweRt02w85(string_4));
					handler.AppendLiteral("\" ");
					handler.AppendFormatted(YvOeRz9VRoD(X(text.X)));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(YvOeRz9VRoD(text.Y));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(YvOeRz9VRoD(Math.Max(0.1, text.Height)));
					handler.AppendLiteral(" \"");
					handler.AppendFormatted(Esc(text.Layer));
					handler.AppendLiteral("\" \"");
					handler.AppendFormatted(Esc(text.Align));
					handler.AppendLiteral("\" ");
					handler.AppendFormatted(YvOeRz9VRoD(double_4));
					handler.AppendLiteral(")");
					stringBuilder11.AppendLine(ref handler);
					int_0++;
				}
			}
			num2 += item.OuterWidthMm * num3 + 45.0 * num3;
		}
		stringBuilder.AppendLine("  (vl-catch-all-apply 'vla-ZoomExtents (list acad))");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder12 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(54, 1, stringBuilder2);
		handler.AppendLiteral("  (princ \"\\n[HT Structural] Da xuat ban ve 2D dam ");
		handler.AppendFormatted(Esc(iLNeRpS4s2l(string_0)));
		handler.AppendLiteral("\\n\")");
		stringBuilder12.AppendLine(ref handler);
		stringBuilder.AppendLine("  (princ)");
		stringBuilder.AppendLine(")");
		stringBuilder.AppendLine("(c:HT_DRAW_POLYLINE_BEAM_2D)");
		return stringBuilder.ToString();
	}

	private static string ResolveIsoHtTemplatePath()
	{
		try
		{
			string text = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? string.Empty;
			string[] array = new string[4]
			{
				Path.Combine(text, "Features", "Rebar", "Beam", "Main", "Template", "Iso_HT.dwg"),
				Path.Combine(text, "Template", "Iso_HT.dwg"),
				Path.Combine(text, "Iso_HT.dwg"),
				"f:\\00_HtCode\\HtStructural\\src\\HtStructural.Addin\\Features\\Rebar\\Beam\\Main\\Template\\Iso_HT.dwg"
			};
			foreach (string text2 in array)
			{
				if (File.Exists(text2))
				{
					return text2;
				}
			}
		}
		catch
		{
		}
		return string.Empty;
	}

	private static string iLNeRpS4s2l(string string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return "DAM";
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (char c in string_0)
		{
			stringBuilder.Append((c < '\u0080') ? c : '_');
		}
		return stringBuilder.ToString();
	}

	private static string PnweRt02w85(string string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return string.Empty;
		}
		string_0 = string_0.Replace("Ø", "%%c").Replace("ø", "%%c").Replace("±", "%%p");
		StringBuilder stringBuilder = new StringBuilder();
		string text = string_0;
		foreach (char c in text)
		{
			if (c == '\\')
			{
				stringBuilder.Append("\\\\");
			}
			else if (c != '"')
			{
				if (c == '\r' || c == '\n')
				{
					stringBuilder.Append(' ');
				}
				else if (c >= '\u0080')
				{
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\\U+{0:X4}", (int)c);
				}
				else
				{
					stringBuilder.Append(c);
				}
			}
			else
			{
				stringBuilder.Append("\\\"");
			}
		}
		return stringBuilder.ToString();
	}

	private static string Esc(object s)
	{
		return ((string)(s ?? string.Empty)).Replace("\\", "\\\\").Replace("\"", "\\\"");
	}

	private static string YvOeRz9VRoD(double double_0)
	{
		return double_0.ToString("0.###", CultureInfo.InvariantCulture);
	}

	internal static bool TV2tDYQmJUOmHFBIlRl2()
	{
		return bxfDyfQmRQOoMguwvX3N == null;
	}
}
