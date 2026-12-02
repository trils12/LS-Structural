using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using HtStructural.Addin.Features.Modeling.SteelStair.UI;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

public static class SteelStairAutoCadExporter
{
	private static object RrNepoQ3pVMQcvWMo7Ne;

	[DllImport("ole32.dll", EntryPoint = "CLSIDFromProgID")]
	private static extern int tpfeuury19E([MarshalAs(UnmanagedType.LPWStr)] string string_0, out Guid guid_0);

	[DllImport("oleaut32.dll", PreserveSig = false)]
	private static extern void GetActiveObject(ref Guid rclsid, nint pvReserved, [MarshalAs(UnmanagedType.IUnknown)] out object ppunk);

	private static object GetActiveComObject(string progId)
	{
		if (tpfeuury19E(progId, out var guid_) != 0)
		{
			throw new COMException("ProgID not found: " + progId);
		}
		GetActiveObject(ref guid_, IntPtr.Zero, out var ppunk);
		return ppunk;
	}

	public static string DmUeu1Aws32(IList<StairSheetPage> ilist_0, string string_0)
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
			string text2 = Path.Combine(text, "ht_steel_stair_export.lsp");
			string contents = BXneu7ZiSEa(ilist_0, string_0, ResolveIsoHtTemplatePath(), out var int_);
			File.WriteAllText(text2, contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			string value = text.Replace("\\", "/");
			string value2 = text2.Replace("\\", "/");
			string text3 = $"(setvar \"SECURELOAD\" 0) (if (not (vl-string-search (strcase \"{value}\") (strcase (getvar \"TRUSTEDPATHS\")))) (setvar \"TRUSTEDPATHS\" (strcat (getvar \"TRUSTEDPATHS\") \";\" \"{value}\"))) (load \"{value2}\")\n";
			val2.SendCommand(text3);
			return $"Đã xuất {int_} đối tượng ({ilist_0.Count} tờ bản vẽ cầu thang {string_0}) sang AutoCAD.";
		}
		return "Không tìm thấy AutoCAD. Vui lòng mở AutoCAD trước khi xuất.";
	}

	private static string BXneu7ZiSEa(IList<StairSheetPage> ilist_0, string string_0, string string_1, out int int_0)
	{
		int_0 = 0;
		double num = Math.Max(1.0, ilist_0[0].FrameScale);
		StringBuilder stringBuilder = new StringBuilder();
		string value = Esc((string_1 ?? string.Empty).Replace("\\", "/"));
		stringBuilder.AppendLine(";; HT STRUCTURAL - STEEL STAIR DRAWING EXPORT (ISO_HT.DWG)");
		stringBuilder.AppendLine("(vl-load-com)");
		stringBuilder.AppendLine("(setq *ht_ms* nil)");
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(6879, 4, stringBuilder2);
		handler.AppendLiteral("\r\n(defun _ht_ensure_template (doc / acad ver dbx col_objs sa nm)\r\n  (if (and (/= \"");
		handler.AppendFormatted(value);
		handler.AppendLiteral("\" \"\") (findfile \"");
		handler.AppendFormatted(value);
		handler.AppendLiteral("\") (null (tblsearch \"STYLE\" \"HT_text\")))\r\n    (progn\r\n      (setq acad (vlax-get-acad-object))\r\n      (setq ver (substr (getvar \"ACADVER\") 1 2))\r\n      (setq dbx (vl-catch-all-apply 'vla-GetInterfaceObject (list acad (strcat \"ObjectDBX.AxDbDocument.\" ver))))\r\n      (if (or (vl-catch-all-error-p dbx) (null dbx))\r\n        (setq dbx (vl-catch-all-apply 'vla-GetInterfaceObject (list acad \"ObjectDBX.AxDbDocument\")))\r\n      )\r\n      (if (and dbx (not (vl-catch-all-error-p dbx)))\r\n        (progn\r\n          (vl-catch-all-apply 'vla-Open (list dbx \"");
		handler.AppendFormatted(value);
		handler.AppendLiteral("\"))\r\n          (foreach tbl_getter (list 'vla-get-Linetypes 'vla-get-Layers 'vla-get-TextStyles 'vla-get-DimStyles)\r\n            (setq col_objs nil)\r\n            (vlax-for item (vl-catch-all-apply tbl_getter (list dbx))\r\n              (setq nm (strcase (vla-get-Name item)))\r\n              (if (and (/= nm \"0\") (/= nm \"DEFPOINTS\") (/= nm \"BYLAYER\") (/= nm \"BYBLOCK\") (/= nm \"CONTINUOUS\") (/= nm \"STANDARD\"))\r\n                (setq col_objs (cons item col_objs))\r\n              )\r\n            )\r\n            (if col_objs\r\n              (progn\r\n                (setq sa (vlax-make-safearray vlax-vbObject (cons 0 (1- (length col_objs)))))\r\n                (vlax-safearray-fill sa (reverse col_objs))\r\n                (vl-catch-all-apply 'vla-CopyObjects (list dbx sa (vl-catch-all-apply tbl_getter (list doc))))\r\n              )\r\n            )\r\n          )\r\n          (vl-catch-all-apply 'vlax-release-object (list dbx))\r\n        )\r\n      )\r\n    )\r\n  )\r\n)\r\n\r\n(defun _ht_ensure_lyr (doc nm col lt / lyr)\r\n  (if (vl-catch-all-error-p (setq lyr (vl-catch-all-apply 'vla-Item (list (vla-get-Layers doc) nm))))\r\n    (progn\r\n      (setq lyr (vla-Add (vla-get-Layers doc) nm))\r\n      (vl-catch-all-apply 'vla-put-Color (list lyr col))\r\n      (if (and lt (/= lt \"\"))\r\n        (progn\r\n          (vl-catch-all-apply 'vla-Load (list (vla-get-Linetypes doc) lt \"acadiso.lin\"))\r\n          (vl-catch-all-apply 'vla-put-Linetype (list lyr lt))\r\n        )\r\n      )\r\n    )\r\n  )\r\n  lyr\r\n)\r\n\r\n(defun _ht_l (x1 y1 x2 y2 lyr / o)\r\n  (setq o (vla-AddLine *ht_ms* (vlax-3d-point x1 y1 0.0) (vlax-3d-point x2 y2 0.0)))\r\n  (vl-catch-all-apply 'vla-put-Layer (list o lyr))\r\n  (if (or (= (strcase lyr) \"HT_NET KHUAT\") (= (strcase lyr) \"HT_GRID\"))\r\n    (vl-catch-all-apply 'vla-put-LinetypeScale (list o ");
		handler.AppendFormatted(qLAeuaVetni(num * 0.8));
		handler.AppendLiteral("))\r\n  )\r\n  o\r\n)\r\n\r\n(defun _ht_c (cx cy r lyr solid / o h loopSa)\r\n  (setq o (vla-AddCircle *ht_ms* (vlax-3d-point cx cy 0.0) r))\r\n  (vl-catch-all-apply 'vla-put-Layer (list o lyr))\r\n  (if solid\r\n    (progn\r\n      (setq h (vl-catch-all-apply 'vla-AddHatch (list *ht_ms* acHatchPatternTypePreDefined \"SOLID\" :vlax-false)))\r\n      (if (and h (not (vl-catch-all-error-p h)))\r\n        (progn\r\n          (vl-catch-all-apply 'vla-put-Layer (list h lyr))\r\n          (setq loopSa (vlax-make-safearray vlax-vbObject '(0 . 0)))\r\n          (vlax-safearray-put-element loopSa 0 o)\r\n          (vl-catch-all-apply 'vla-AppendOuterLoop (list h loopSa))\r\n          (vl-catch-all-apply 'vla-Evaluate (list h))\r\n        )\r\n      )\r\n    )\r\n  )\r\n  o\r\n)\r\n\r\n(defun _ht_p (coords closed lyr solid / sa o h loopSa)\r\n  (setq sa (vlax-make-safearray vlax-vbDouble (cons 0 (1- (length coords)))))\r\n  (vlax-safearray-fill sa coords)\r\n  (setq o (vla-AddLightWeightPolyline *ht_ms* sa))\r\n  (vla-put-Closed o (if closed :vlax-true :vlax-false))\r\n  (vl-catch-all-apply 'vla-put-Layer (list o lyr))\r\n  (if (and closed solid)\r\n    (progn\r\n      (setq h (vl-catch-all-apply 'vla-AddHatch (list *ht_ms* acHatchPatternTypePreDefined \"SOLID\" :vlax-false)))\r\n      (if (and h (not (vl-catch-all-error-p h)))\r\n        (progn\r\n          (vl-catch-all-apply 'vla-put-Layer (list h lyr))\r\n          (setq loopSa (vlax-make-safearray vlax-vbObject '(0 . 0)))\r\n          (vlax-safearray-put-element loopSa 0 o)\r\n          (vl-catch-all-apply 'vla-AppendOuterLoop (list h loopSa))\r\n          (vl-catch-all-apply 'vla-Evaluate (list h))\r\n        )\r\n      )\r\n    )\r\n  )\r\n  o\r\n)\r\n\r\n(defun _ht_t (txt x y h lyr align angRad / o pt)\r\n  (setq pt (vlax-3d-point x y 0.0))\r\n  (setq o (vla-AddText *ht_ms* txt pt h))\r\n  (if (tblsearch \"STYLE\" \"HT_text\") (vl-catch-all-apply 'vla-put-StyleName (list o \"HT_text\")))\r\n  (vl-catch-all-apply 'vla-put-Layer (list o lyr))\r\n  (cond\r\n    ((= align \"CENTER\") (vl-catch-all-apply 'vla-put-Alignment (list o acAlignmentMiddleCenter)))\r\n    ((= align \"RIGHT\") (vl-catch-all-apply 'vla-put-Alignment (list o acAlignmentMiddleRight)))\r\n    (T (vl-catch-all-apply 'vla-put-Alignment (list o acAlignmentMiddleLeft)))\r\n  )\r\n  (vl-catch-all-apply 'vla-put-TextAlignmentPoint (list o pt))\r\n  (vl-catch-all-apply 'vla-put-Rotation (list o angRad))\r\n  (vl-catch-all-apply 'vla-put-TextAlignmentPoint (list o pt))\r\n  o\r\n)\r\n\r\n(defun _ht_cfg_dim (o txt sf / )\r\n  (vl-catch-all-apply 'vla-put-Layer (list o \"HT_dim\"))\r\n  (cond\r\n    ((tblsearch \"DIMSTYLE\" \"HT_dim_20\")\r\n      (vl-catch-all-apply 'vla-put-StyleName (list o \"HT_dim_20\"))\r\n    )\r\n    ((tblsearch \"DIMSTYLE\" \"HT_dim_10\")\r\n      (vl-catch-all-apply 'vla-put-StyleName (list o \"HT_dim_10\"))\r\n    )\r\n  )\r\n  (if (tblsearch \"STYLE\" \"HT_text\")\r\n    (vl-catch-all-apply 'vla-put-TextStyle (list o \"HT_text\"))\r\n  )\r\n  (vl-catch-all-apply 'vla-put-ScaleFactor (list o sf))\r\n  (vl-catch-all-apply 'vla-put-TextHeight (list o 1.8))\r\n  (vl-catch-all-apply 'vla-put-ArrowheadType (list o acArrowOblique))\r\n  (vl-catch-all-apply 'vla-put-Arrowhead1Type (list o acArrowOblique))\r\n  (vl-catch-all-apply 'vla-put-Arrowhead2Type (list o acArrowOblique))\r\n  (vl-catch-all-apply 'vla-put-ArrowheadSize (list o 1.2))\r\n  (vl-catch-all-apply 'vla-put-ExtensionLineExtend (list o 1.0))\r\n  (vl-catch-all-apply 'vla-put-ExtensionLineOffset (list o 0.6))\r\n  (vl-catch-all-apply 'vla-put-TextGap (list o 0.5))\r\n  (vl-catch-all-apply 'vla-put-TextInsideAlign (list o :vlax-false))\r\n  (vl-catch-all-apply 'vla-put-TextOutsideAlign (list o :vlax-false))\r\n  (vl-catch-all-apply 'vla-put-TextInside (list o :vlax-true))\r\n  (vl-catch-all-apply 'vla-put-ForceLineInside (list o :vlax-true))\r\n  (vl-catch-all-apply 'vla-put-VerticalTextPosition (list o acAbove))\r\n  (vl-catch-all-apply 'vla-put-TextMovement (list o 2))\r\n  (vl-catch-all-apply 'vla-put-PrimaryUnitsPrecision (list o acDimPrecisionZero))\r\n  (if (and txt (/= txt \"\"))\r\n    (vl-catch-all-apply 'vla-put-TextOverride (list o txt))\r\n    (vl-catch-all-apply 'vla-put-TextOverride (list o \"\"))\r\n  )\r\n  o\r\n)\r\n\r\n(defun _ht_d (x1 y1 x2 y2 px py rot txt sf / o)\r\n  (setq o (vla-AddDimRotated *ht_ms* (vlax-3d-point x1 y1 0.0) (vlax-3d-point x2 y2 0.0) (vlax-3d-point px py 0.0) rot))\r\n  (_ht_cfg_dim o txt sf)\r\n)\r\n\r\n(defun _ht_da (x1 y1 x2 y2 px py txt sf / o)\r\n  (setq o (vla-AddDimAligned *ht_ms* (vlax-3d-point x1 y1 0.0) (vlax-3d-point x2 y2 0.0) (vlax-3d-point px py 0.0)))\r\n  (_ht_cfg_dim o txt sf)\r\n)\r\n");
		stringBuilder3.AppendLine(ref handler);
		stringBuilder.AppendLine("(defun c:HT_DRAW_STEEL_STAIR ( / acad doc)");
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
		stringBuilder.AppendLine("  (_ht_ensure_lyr doc \"HT_net manh\" 8 \"\")");
		stringBuilder.AppendLine("  (_ht_ensure_lyr doc \"HT_Hatch\" 8 \"\")");
		stringBuilder.AppendLine("  (_ht_ensure_lyr doc \"HT_grid\" 8 \"CENTER\")");
		double num2 = 0.0;
		foreach (StairSheetPage item in ilist_0)
		{
			double Ob9Jl2R0PWw = num2;
			double num3 = Math.Max(1.0, item.FrameScale);
			Func<double, double> X = (double x) => x + Ob9Jl2R0PWw;
			DrawingScene scene = item.Scene;
			foreach (Tuple<double, double, double, double> item2 in QdBeuORQKH8(item))
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder4 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(28, 4, stringBuilder2);
				handler.AppendLiteral("  (_ht_l ");
				handler.AppendFormatted(qLAeuaVetni(X(item2.Item1)));
				handler.AppendLiteral(" ");
				handler.AppendFormatted(qLAeuaVetni(item2.Item2));
				handler.AppendLiteral(" ");
				handler.AppendFormatted(qLAeuaVetni(X(item2.Item3)));
				handler.AppendLiteral(" ");
				handler.AppendFormatted(qLAeuaVetni(item2.Item4));
				handler.AppendLiteral(" \"HT_net khung\")");
				stringBuilder4.AppendLine(ref handler);
				int_0++;
			}
			double double_ = 3.0 * num3;
			string string_2 = "CẦU THANG THÉP - " + (string_0 ?? string.Empty) + "   TỜ " + item.Index + "/" + item.Count;
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder5 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(35, 4, stringBuilder2);
			handler.AppendLiteral("  (_ht_t \"");
			handler.AppendFormatted(FMseugjPhey(string_2));
			handler.AppendLiteral("\" ");
			handler.AppendFormatted(qLAeuaVetni(X(item.FrameWidth - 12.0 * num3)));
			handler.AppendLiteral(" ");
			handler.AppendFormatted(qLAeuaVetni(24.0 * num3));
			handler.AppendLiteral(" ");
			handler.AppendFormatted(qLAeuaVetni(double_));
			handler.AppendLiteral(" \"HT_Name\" \"RIGHT\" 0)");
			stringBuilder5.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder6 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(35, 4, stringBuilder2);
			handler.AppendLiteral("  (_ht_t \"");
			handler.AppendFormatted(FMseugjPhey("TỶ LỆ KHUNG 1:" + item.FrameScale));
			handler.AppendLiteral("\" ");
			handler.AppendFormatted(qLAeuaVetni(X(item.FrameWidth - 12.0 * num3)));
			handler.AppendLiteral(" ");
			handler.AppendFormatted(qLAeuaVetni(16.0 * num3));
			handler.AppendLiteral(" ");
			handler.AppendFormatted(qLAeuaVetni(2.0 * num3));
			handler.AppendLiteral(" \"HT_text\" \"RIGHT\" 0)");
			stringBuilder6.AppendLine(ref handler);
			int_0 += 2;
			foreach (SceneLine line in scene.Lines)
			{
				if (Math.Abs(line.X1 - line.X2) >= 0.001 || !(Math.Abs(line.Y1 - line.Y2) < 0.001))
				{
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder7 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(16, 5, stringBuilder2);
					handler.AppendLiteral("  (_ht_l ");
					handler.AppendFormatted(qLAeuaVetni(X(line.X1)));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(qLAeuaVetni(line.Y1));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(qLAeuaVetni(X(line.X2)));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(qLAeuaVetni(line.Y2));
					handler.AppendLiteral(" \"");
					handler.AppendFormatted(Esc(line.Layer));
					handler.AppendLiteral("\")");
					stringBuilder7.AppendLine(ref handler);
					int_0++;
				}
			}
			foreach (SceneCircle circle in scene.Circles)
			{
				if (!(circle.R < 0.01))
				{
					bool flag = !string.IsNullOrEmpty(circle.Fill);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder8 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(16, 5, stringBuilder2);
					handler.AppendLiteral("  (_ht_c ");
					handler.AppendFormatted(qLAeuaVetni(X(circle.CX)));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(qLAeuaVetni(circle.CY));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(qLAeuaVetni(circle.R));
					handler.AppendLiteral(" \"");
					handler.AppendFormatted(Esc(circle.Layer));
					handler.AppendLiteral("\" ");
					handler.AppendFormatted((!flag) ? "nil" : "T");
					handler.AppendLiteral(")");
					stringBuilder8.AppendLine(ref handler);
					int_0++;
				}
			}
			foreach (ScenePolyline poly in scene.Polys)
			{
				if (poly.gl8sm2foyLO != null && poly.gl8sm2foyLO.Count >= 2)
				{
					string value2 = string.Join(" ", poly.gl8sm2foyLO.Select((Point p) => qLAeuaVetni(X(p.X)) + " " + qLAeuaVetni(p.Y)));
					bool flag2 = poly.kjdsmf7ri0R && !string.IsNullOrWhiteSpace(poly.Fill);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder9 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(22, 4, stringBuilder2);
					handler.AppendLiteral("  (_ht_p (list ");
					handler.AppendFormatted(value2);
					handler.AppendLiteral(") ");
					handler.AppendFormatted((!poly.kjdsmf7ri0R) ? "nil" : "T");
					handler.AppendLiteral(" \"");
					handler.AppendFormatted(Esc(poly.Layer));
					handler.AppendLiteral("\" ");
					handler.AppendFormatted((!flag2) ? "nil" : "T");
					handler.AppendLiteral(")");
					stringBuilder9.AppendLine(ref handler);
					int_0++;
				}
			}
			foreach (SceneLeader leader in scene.Leaders)
			{
				if (leader.gY6smd5Z7uL != null && leader.gY6smd5Z7uL.Count >= 2)
				{
					string value3 = string.Join(" ", leader.gY6smd5Z7uL.Select((Point p) => qLAeuaVetni(X(p.X)) + " " + qLAeuaVetni(p.Y)));
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder10 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(28, 2, stringBuilder2);
					handler.AppendLiteral("  (_ht_p (list ");
					handler.AppendFormatted(value3);
					handler.AppendLiteral(") nil \"");
					handler.AppendFormatted(Esc(leader.Layer));
					handler.AppendLiteral("\" nil)");
					stringBuilder10.AppendLine(ref handler);
					int_0++;
				}
			}
			foreach (SceneDimension dim in scene.Dims)
			{
				if (!string.Equals(dim.Orientation, "A", StringComparison.OrdinalIgnoreCase))
				{
					bool flag3 = dim.Orientation == "V";
					double num4 = ((!flag3) ? Math.Abs(dim.X2 - dim.X1) : Math.Abs(dim.Y2 - dim.Y1));
					string string_3 = (string.IsNullOrWhiteSpace(dim.Text) ? Math.Round(num4 * dim.XYSsmklBOOc).ToString("0", CultureInfo.InvariantCulture) : dim.Text);
					double arg = ((!flag3) ? (0.5 * (dim.X1 + dim.X2)) : dim.N0AsmoeEyRh);
					double double_2 = ((!flag3) ? dim.N0AsmoeEyRh : (0.5 * (dim.Y1 + dim.Y2)));
					double double_3 = ((!flag3) ? 0.0 : (Math.PI / 2.0));
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder11 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(20, 9, stringBuilder2);
					handler.AppendLiteral("  (_ht_d ");
					handler.AppendFormatted(qLAeuaVetni(X(dim.X1)));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(qLAeuaVetni(dim.Y1));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(qLAeuaVetni(X(dim.X2)));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(qLAeuaVetni(dim.Y2));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(qLAeuaVetni(X(arg)));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(qLAeuaVetni(double_2));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(qLAeuaVetni(double_3));
					handler.AppendLiteral(" \"");
					handler.AppendFormatted(FMseugjPhey(string_3));
					handler.AppendLiteral("\" ");
					handler.AppendFormatted(qLAeuaVetni(num3));
					handler.AppendLiteral(")");
					stringBuilder11.AppendLine(ref handler);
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
					double double_4 = 0.5 * (dim.Y1 + dim.Y2) + num9 * dim.N0AsmoeEyRh;
					string string_4 = (string.IsNullOrWhiteSpace(dim.Text) ? Math.Round(num7 * dim.XYSsmklBOOc).ToString("0", CultureInfo.InvariantCulture) : dim.Text);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder12 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(20, 8, stringBuilder2);
					handler.AppendLiteral("  (_ht_da ");
					handler.AppendFormatted(qLAeuaVetni(X(dim.X1)));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(qLAeuaVetni(dim.Y1));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(qLAeuaVetni(X(dim.X2)));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(qLAeuaVetni(dim.Y2));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(qLAeuaVetni(X(arg2)));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(qLAeuaVetni(double_4));
					handler.AppendLiteral(" \"");
					handler.AppendFormatted(FMseugjPhey(string_4));
					handler.AppendLiteral("\" ");
					handler.AppendFormatted(qLAeuaVetni(num3));
					handler.AppendLiteral(")");
					stringBuilder12.AppendLine(ref handler);
					int_0++;
				}
			}
			foreach (SceneText text in scene.Texts)
			{
				if (!string.IsNullOrEmpty(text.Text))
				{
					string string_5 = ((!text.Underline) ? "" : "%%U") + text.Text;
					double double_5 = text.omusmaMeFcL * Math.PI / 180.0;
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder13 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(22, 7, stringBuilder2);
					handler.AppendLiteral("  (_ht_t \"");
					handler.AppendFormatted(FMseugjPhey(string_5));
					handler.AppendLiteral("\" ");
					handler.AppendFormatted(qLAeuaVetni(X(text.X)));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(qLAeuaVetni(text.Y));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(qLAeuaVetni(Math.Max(0.1, text.Height)));
					handler.AppendLiteral(" \"");
					handler.AppendFormatted(Esc(text.Layer));
					handler.AppendLiteral("\" \"");
					handler.AppendFormatted(Esc(text.Align));
					handler.AppendLiteral("\" ");
					handler.AppendFormatted(qLAeuaVetni(double_5));
					handler.AppendLiteral(")");
					stringBuilder13.AppendLine(ref handler);
					int_0++;
				}
			}
			num2 += item.FrameWidth + 45.0 * num3;
		}
		stringBuilder.AppendLine("  (vl-catch-all-apply 'vla-ZoomExtents (list acad))");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder14 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(62, 1, stringBuilder2);
		handler.AppendLiteral("  (princ \"\\n[HT Structural] Da xuat ban ve cau thang thep ");
		handler.AppendFormatted(Esc(P0neuqnfxNE(string_0)));
		handler.AppendLiteral("\\n\")");
		stringBuilder14.AppendLine(ref handler);
		stringBuilder.AppendLine("  (princ)");
		stringBuilder.AppendLine(")");
		stringBuilder.AppendLine("(c:HT_DRAW_STEEL_STAIR)");
		return stringBuilder.ToString();
	}

	private static List<Tuple<double, double, double, double>> QdBeuORQKH8(StairSheetPage stairSheetPage_0)
	{
		double F = Math.Max(1.0, stairSheetPage_0.FrameScale);
		double paperWidthMm = stairSheetPage_0.PaperWidthMm;
		double paperHeightMm = stairSheetPage_0.PaperHeightMm;
		List<Tuple<double, double, double, double>> lnEJlyHGQWr = new List<Tuple<double, double, double, double>>();
		double num = 10.0;
		UoleuK6da1L(0.0, 0.0, paperWidthMm, paperHeightMm);
		UoleuK6da1L(25.0, num, paperWidthMm - num, paperHeightMm - 10.0);
		UoleuK6da1L(paperWidthMm - num - 180.0, num, paperWidthMm - num, 36.0);
		return lnEJlyHGQWr;
		void UoleuK6da1L(double double_0, double double_1, double double_2, double double_3)
		{
			lnEJlyHGQWr.Add(Tuple.Create(double_0 * F, double_1 * F, double_2 * F, double_1 * F));
			lnEJlyHGQWr.Add(Tuple.Create(double_2 * F, double_1 * F, double_2 * F, double_3 * F));
			lnEJlyHGQWr.Add(Tuple.Create(double_2 * F, double_3 * F, double_0 * F, double_3 * F));
			lnEJlyHGQWr.Add(Tuple.Create(double_0 * F, double_3 * F, double_0 * F, double_1 * F));
		}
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

	private static string P0neuqnfxNE(string string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return "CAU THANG";
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (char c in string_0)
		{
			stringBuilder.Append((c >= '\u0080') ? '_' : c);
		}
		return stringBuilder.ToString();
	}

	private static string FMseugjPhey(string string_0)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			string_0 = string_0.Replace("Ø", "%%c").Replace("ø", "%%c").Replace("±", "%%p");
			StringBuilder stringBuilder = new StringBuilder();
			string text = string_0;
			foreach (char c in text)
			{
				if (c != '\\')
				{
					if (c != '"')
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
				else
				{
					stringBuilder.Append("\\\\");
				}
			}
			return stringBuilder.ToString();
		}
		return string.Empty;
	}

	private static string Esc(object s)
	{
		return ((string)(s ?? string.Empty)).Replace("\\", "\\\\").Replace("\"", "\\\"");
	}

	private static string qLAeuaVetni(double double_0)
	{
		return double_0.ToString("0.###", CultureInfo.InvariantCulture);
	}

	internal static bool v7yYcPQ3t1Y71WHBfMOC()
	{
		return RrNepoQ3pVMQcvWMo7Ne == null;
	}
}
