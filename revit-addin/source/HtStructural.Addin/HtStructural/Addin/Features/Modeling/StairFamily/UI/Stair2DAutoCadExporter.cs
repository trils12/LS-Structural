using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

internal static class Stair2DAutoCadExporter
{
	internal static object uEtlghrHY9ZV9DoF9pem;

	[DllImport("ole32.dll", EntryPoint = "CLSIDFromProgID")]
	private static extern int bZHcKRxuFwG([MarshalAs(UnmanagedType.LPWStr)] string string_0, out Guid guid_0);

	[DllImport("oleaut32.dll", PreserveSig = false)]
	private static extern void GetActiveObject(ref Guid rclsid, nint pvReserved, [MarshalAs(UnmanagedType.IUnknown)] out object ppunk);

	private static object GetActiveComObject(string progId)
	{
		if (bZHcKRxuFwG(progId, out var guid_) != 0)
		{
			throw new COMException("ProgID not found: " + progId);
		}
		GetActiveObject(ref guid_, IntPtr.Zero, out var ppunk);
		return ppunk;
	}

	public static string hYmcKJlJ5Gs(Stair2DDrawingResult stair2DDrawingResult_0, string string_0)
	{
		if (stair2DDrawingResult_0 == null || stair2DDrawingResult_0.Scene == null)
		{
			return "Chưa có dữ liệu bản vẽ 2D cầu thang để xuất sang AutoCAD.";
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
			string string_1 = ResolveIsoHtTemplatePath();
			string text2 = Path.Combine(text, "ht_stair_2d_export.lsp");
			string contents = FEpcKDiJ6Ki(stair2DDrawingResult_0, string_0, string_1, out var int_);
			File.WriteAllText(text2, contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			string value = text.Replace("\\", "/");
			string value2 = text2.Replace("\\", "/");
			string text3 = $"(setvar \"SECURELOAD\" 0) (if (not (vl-string-search (strcase \"{value}\") (strcase (getvar \"TRUSTEDPATHS\")))) (setvar \"TRUSTEDPATHS\" (strcat (getvar \"TRUSTEDPATHS\") \";\" \"{value}\"))) (load \"{value2}\")\n";
			val2.SendCommand(text3);
			return $"Đã xuất {int_} đối tượng bản vẽ cầu thang {string_0} sang AutoCAD.";
		}
		return "Không tìm thấy AutoCAD. Vui lòng mở AutoCAD trước khi xuất.";
	}

	private static string FEpcKDiJ6Ki(Stair2DDrawingResult stair2DDrawingResult_0, string string_0, string string_1, out int int_0)
	{
		int_0 = 0;
		double num = Math.Max(1.0, stair2DDrawingResult_0.BaseScale);
		bool flag = !string.IsNullOrEmpty(string_1) && File.Exists(string_1);
		string value = Esc((string_1 ?? string.Empty).Replace("\\", "/"));
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(";; HT STRUCTURAL - STAIR 2D DETAILING EXPORT (ISO_HT.DWG)");
		stringBuilder.AppendLine("(vl-load-com)");
		stringBuilder.AppendLine("(setq *ht_ms* nil)");
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(10142, 5, stringBuilder2);
		handler.AppendLiteral("\n(defun _ht_ensure_template (doc / acad ver dbx col_objs sa nm)\n  (if (and (/= \"");
		handler.AppendFormatted(value);
		handler.AppendLiteral("\" \"\") (findfile \"");
		handler.AppendFormatted(value);
		handler.AppendLiteral("\") (null (tblsearch \"BLOCK\" \"HT_T6\")))\n    (progn\n      (setq acad (vlax-get-acad-object))\n      (setq ver (substr (getvar \"ACADVER\") 1 2))\n      (setq dbx (vl-catch-all-apply 'vla-GetInterfaceObject (list acad (strcat \"ObjectDBX.AxDbDocument.\" ver))))\n      (if (or (vl-catch-all-error-p dbx) (null dbx))\n        (setq dbx (vl-catch-all-apply 'vla-GetInterfaceObject (list acad \"ObjectDBX.AxDbDocument\")))\n      )\n      (if (and dbx (not (vl-catch-all-error-p dbx)))\n        (progn\n          (vl-catch-all-apply 'vla-Open (list dbx \"");
		handler.AppendFormatted(value);
		handler.AppendLiteral("\"))\n          (setq col_objs nil)\n          (vlax-for blk (vla-get-Blocks dbx)\n            (setq nm (strcase (vla-get-Name blk)))\n            (if (and (= (vla-get-IsLayout blk) :vlax-false)\n                     (= (vla-get-IsXRef blk) :vlax-false)\n                     (/= (substr nm 1 1) \"*\"))\n              (setq col_objs (cons blk col_objs))\n            )\n          )\n          (if col_objs\n            (progn\n              (setq sa (vlax-make-safearray vlax-vbObject (cons 0 (1- (length col_objs)))))\n              (vlax-safearray-fill sa (reverse col_objs))\n              (vl-catch-all-apply 'vla-CopyObjects (list dbx sa (vla-get-Blocks doc)))\n            )\n          )\n          (foreach tbl_getter (list 'vla-get-Linetypes 'vla-get-Layers 'vla-get-TextStyles 'vla-get-DimStyles)\n            (setq col_objs nil)\n            (vlax-for item (vl-catch-all-apply tbl_getter (list dbx))\n              (setq nm (strcase (vla-get-Name item)))\n              (if (and (/= nm \"0\") (/= nm \"DEFPOINTS\") (/= nm \"BYLAYER\") (/= nm \"BYBLOCK\")\n                       (/= nm \"CONTINUOUS\") (/= nm \"STANDARD\") (/= nm \"HT_ALL_V1.3\")\n                       (/= (substr nm 1 1) \"*\"))\n                (setq col_objs (cons item col_objs))\n              )\n            )\n            (if col_objs\n              (progn\n                (setq sa (vlax-make-safearray vlax-vbObject (cons 0 (1- (length col_objs)))))\n                (vlax-safearray-fill sa (reverse col_objs))\n                (vl-catch-all-apply 'vla-CopyObjects (list dbx sa (vl-catch-all-apply tbl_getter (list doc))))\n              )\n            )\n          )\n          (vl-catch-all-apply 'vlax-release-object (list dbx))\n        )\n      )\n    )\n  )\n)\n\n(defun _ht_ensure_lyr (doc nm col lt / lyr)\n  (if (vl-catch-all-error-p (setq lyr (vl-catch-all-apply 'vla-Item (list (vla-get-Layers doc) nm))))\n    (progn\n      (setq lyr (vla-Add (vla-get-Layers doc) nm))\n      (vl-catch-all-apply 'vla-put-Color (list lyr col))\n      (if (and lt (/= lt \"\"))\n        (progn\n          (vl-catch-all-apply 'vla-Load (list (vla-get-Linetypes doc) lt \"acadiso.lin\"))\n          (vl-catch-all-apply 'vla-put-Linetype (list lyr lt))\n        )\n      )\n    )\n  )\n  lyr\n)\n\n(defun _ht_l (x1 y1 x2 y2 lyr / o)\n  (setq o (vla-AddLine *ht_ms* (vlax-3d-point x1 y1 0.0) (vlax-3d-point x2 y2 0.0)))\n  (vl-catch-all-apply 'vla-put-Layer (list o lyr))\n  (if (or (= (strcase lyr) \"HT_NET KHUAT\") (= (strcase lyr) \"HT_GRID\"))\n    (vl-catch-all-apply 'vla-put-LinetypeScale (list o ");
		handler.AppendFormatted(aetcKByOGtc(num * 0.8));
		handler.AppendLiteral("))\n  )\n  o\n)\n\n(defun _ht_c (cx cy r lyr solid / o h loopSa)\n  (setq o (vla-AddCircle *ht_ms* (vlax-3d-point cx cy 0.0) r))\n  (vl-catch-all-apply 'vla-put-Layer (list o lyr))\n  (if solid\n    (progn\n      (setq h (vl-catch-all-apply 'vla-AddHatch (list *ht_ms* acHatchPatternTypePreDefined \"SOLID\" :vlax-false)))\n      (if (and h (not (vl-catch-all-error-p h)))\n        (progn\n          (vl-catch-all-apply 'vla-put-Layer (list h lyr))\n          (setq loopSa (vlax-make-safearray vlax-vbObject '(0 . 0)))\n          (vlax-safearray-put-element loopSa 0 o)\n          (vl-catch-all-apply 'vla-AppendOuterLoop (list h loopSa))\n          (vl-catch-all-apply 'vla-Evaluate (list h))\n        )\n      )\n    )\n  )\n  o\n)\n\n(defun _ht_p (coords closed lyr bulges hatchPat hatchScale / sa o pair h loopSa)\n  (setq sa (vlax-make-safearray vlax-vbDouble (cons 0 (1- (length coords)))))\n  (vlax-safearray-fill sa coords)\n  (setq o (vla-AddLightWeightPolyline *ht_ms* sa))\n  (vla-put-Closed o (if closed :vlax-true :vlax-false))\n  (vl-catch-all-apply 'vla-put-Layer (list o lyr))\n  (foreach pair bulges\n    (vl-catch-all-apply 'vla-SetBulge (list o (car pair) (cdr pair)))\n  )\n  (if (and closed hatchPat (/= hatchPat \"\"))\n    (progn\n      (setq h (vl-catch-all-apply 'vla-AddHatch (list *ht_ms* 0 hatchPat :vlax-true)))\n      (if (and h (not (vl-catch-all-error-p h)))\n        (progn\n          (vl-catch-all-apply 'vla-put-Layer (list h lyr))\n          (if (and hatchScale (> hatchScale 0.0))\n            (vl-catch-all-apply 'vla-put-PatternScale (list h hatchScale))\n          )\n          (setq loopSa (vlax-make-safearray vlax-vbObject '(0 . 0)))\n          (vlax-safearray-put-element loopSa 0 o)\n          (vl-catch-all-apply 'vla-AppendOuterLoop (list h loopSa))\n          (vl-catch-all-apply 'vla-Evaluate (list h))\n        )\n      )\n    )\n  )\n  o\n)\n\n(defun _ht_t (txt x y h lyr align angRad / o pt)\n  (setq pt (vlax-3d-point x y 0.0))\n  (setq o (vla-AddText *ht_ms* txt pt h))\n  (if (tblsearch \"STYLE\" \"HT_text\") (vl-catch-all-apply 'vla-put-StyleName (list o \"HT_text\")))\n  (vl-catch-all-apply 'vla-put-Layer (list o lyr))\n  (cond\n    ((= align \"CENTER\") (vl-catch-all-apply 'vla-put-Alignment (list o acAlignmentMiddleCenter)))\n    ((= align \"RIGHT\") (vl-catch-all-apply 'vla-put-Alignment (list o acAlignmentMiddleRight)))\n    (T (vl-catch-all-apply 'vla-put-Alignment (list o acAlignmentMiddleLeft)))\n  )\n  (vl-catch-all-apply 'vla-put-TextAlignmentPoint (list o pt))\n  (vl-catch-all-apply 'vla-put-Rotation (list o angRad))\n  (vl-catch-all-apply 'vla-put-TextAlignmentPoint (list o pt))\n  o\n)\n\n(defun _ht_ld (pts2d lyr dst / n st_nm dxf_lst p ent o)\n  (setq n (length pts2d))\n  (if (>= n 2)\n    (progn\n      (setq st_nm\n        (cond\n          ((and dst (/= dst \"\") (tblsearch \"DIMSTYLE\" dst)) dst)\n          ((tblsearch \"DIMSTYLE\" \"HT_dim_25_R\") \"HT_dim_25_R\")\n          ((tblsearch \"DIMSTYLE\" \"HT_dim_25\") \"HT_dim_25\")\n          ((tblsearch \"DIMSTYLE\" \"HT_dim_20\") \"HT_dim_20\")\n          (T (getvar \"DIMSTYLE\"))\n        )\n      )\n      (setq dxf_lst\n        (list\n          '(0 . \"LEADER\")\n          '(100 . \"AcDbEntity\")\n          (cons 8 lyr)\n          '(100 . \"AcDbLeader\")\n          (cons 3 st_nm)\n          (if (= dst \"NONE\") '(71 . 0) '(71 . 1))\n          '(72 . 0)\n          '(73 . 3)\n          '(74 . 0)\n          '(75 . 0)\n          (cons 76 n)\n        )\n      )\n      (foreach p pts2d\n        (setq dxf_lst (append dxf_lst (list (list 10 (car p) (cadr p) 0.0))))\n      )\n      (setq ent (vl-catch-all-apply 'entmakex (list dxf_lst)))\n      (if (and ent (not (vl-catch-all-error-p ent)))\n        (progn\n          (setq o (vl-catch-all-apply 'vlax-ename->vla-object (list ent)))\n          (if (and o (not (vl-catch-all-error-p o)))\n            (progn\n              (vl-catch-all-apply 'vla-put-ScaleFactor (list o ");
		handler.AppendFormatted(aetcKByOGtc(num));
		handler.AppendLiteral("))\n              (if (/= dst \"NONE\")\n                (progn\n                  (vl-catch-all-apply 'vla-put-ArrowheadType (list o acArrowOblique))\n                  (vl-catch-all-apply 'vla-put-ArrowheadSize (list o 1.2))\n                )\n              )\n            )\n          )\n        )\n      )\n    )\n  )\n)\n\n(defun _ht_ins_blk (bnm x y sc rotDeg lyr attrs / blkRef attList tagVal pair)\n  (if (tblsearch \"BLOCK\" bnm)\n    (progn\n      (setq blkRef (vl-catch-all-apply 'vla-InsertBlock (list *ht_ms* (vlax-3d-point x y 0.0) bnm sc sc sc (* rotDeg (/ pi 180.0)))))\n      (if (and blkRef (not (vl-catch-all-error-p blkRef)))\n        (progn\n          (vl-catch-all-apply 'vla-put-Layer (list blkRef lyr))\n          (if (= (vla-get-HasAttributes blkRef) :vlax-true)\n            (progn\n              (setq attList (vlax-invoke blkRef 'GetAttributes))\n              (foreach att attList\n                (setq tagVal (vla-get-TagString att))\n                (setq pair (assoc tagVal attrs))\n                (if pair\n                  (vl-catch-all-apply 'vla-put-TextString (list att (cdr pair)))\n                )\n              )\n            )\n          )\n        )\n      )\n    )\n  )\n)\n\n(defun _ht_cfg_dim (o txt sf / )\n  (vl-catch-all-apply 'vla-put-Layer (list o \"HT_dim\"))\n  (cond\n    ((tblsearch \"DIMSTYLE\" \"HT_dim_25\")\n      (vl-catch-all-apply 'vla-put-StyleName (list o \"HT_dim_25\"))\n    )\n    ((tblsearch \"DIMSTYLE\" \"HT_dim_20\")\n      (vl-catch-all-apply 'vla-put-StyleName (list o \"HT_dim_20\"))\n    )\n  )\n  (if (tblsearch \"STYLE\" \"HT_text\")\n    (vl-catch-all-apply 'vla-put-TextStyle (list o \"HT_text\"))\n  )\n  (vl-catch-all-apply 'vla-put-ScaleFactor (list o sf))\n  (vl-catch-all-apply 'vla-put-TextHeight (list o 1.8))\n  (vl-catch-all-apply 'vla-put-ArrowheadType (list o acArrowOblique))\n  (vl-catch-all-apply 'vla-put-Arrowhead1Type (list o acArrowOblique))\n  (vl-catch-all-apply 'vla-put-Arrowhead2Type (list o acArrowOblique))\n  (vl-catch-all-apply 'vla-put-ArrowheadSize (list o 1.2))\n  (vl-catch-all-apply 'vla-put-ExtensionLineExtend (list o 1.0))\n  (vl-catch-all-apply 'vla-put-ExtensionLineOffset (list o 0.6))\n  (vl-catch-all-apply 'vla-put-TextGap (list o 0.5))\n  (vl-catch-all-apply 'vla-put-TextInsideAlign (list o :vlax-false))\n  (vl-catch-all-apply 'vla-put-TextOutsideAlign (list o :vlax-false))\n  (vl-catch-all-apply 'vla-put-TextInside (list o :vlax-true))\n  (vl-catch-all-apply 'vla-put-ForceLineInside (list o :vlax-true))\n  (vl-catch-all-apply 'vla-put-VerticalTextPosition (list o acAbove))\n  (vl-catch-all-apply 'vla-put-TextMovement (list o 2))\n  (vl-catch-all-apply 'vla-put-PrimaryUnitsPrecision (list o acDimPrecisionZero))\n  (if (and txt (/= txt \"\"))\n    (vl-catch-all-apply 'vla-put-TextOverride (list o txt))\n    (vl-catch-all-apply 'vla-put-TextOverride (list o \"\"))\n  )\n  o\n)\n\n(defun _ht_d (x1 y1 x2 y2 px py rot txt sf / o)\n  (setq o (vla-AddDimRotated *ht_ms* (vlax-3d-point x1 y1 0.0) (vlax-3d-point x2 y2 0.0) (vlax-3d-point px py 0.0) rot))\n  (_ht_cfg_dim o txt sf)\n)\n\n(defun _ht_da (x1 y1 x2 y2 px py txt sf / o)\n  (setq o (vla-AddDimAligned *ht_ms* (vlax-3d-point x1 y1 0.0) (vlax-3d-point x2 y2 0.0) (vlax-3d-point px py 0.0)))\n  (_ht_cfg_dim o txt sf)\n)\n");
		stringBuilder3.AppendLine(ref handler);
		stringBuilder.AppendLine("(defun c:HT_DRAW_STAIR_2D ( / acad doc)");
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
		DrawingScene scene = stair2DDrawingResult_0.Scene;
		foreach (SceneLine line in scene.Lines)
		{
			if ((!flag || !line.PLesm6YV1ye) && (Math.Abs(line.X1 - line.X2) >= 0.001 || !(Math.Abs(line.Y1 - line.Y2) < 0.001)))
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder4 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(16, 5, stringBuilder2);
				handler.AppendLiteral("  (_ht_l ");
				handler.AppendFormatted(aetcKByOGtc(line.X1));
				handler.AppendLiteral(" ");
				handler.AppendFormatted(aetcKByOGtc(line.Y1));
				handler.AppendLiteral(" ");
				handler.AppendFormatted(aetcKByOGtc(line.X2));
				handler.AppendLiteral(" ");
				handler.AppendFormatted(aetcKByOGtc(line.Y2));
				handler.AppendLiteral(" \"");
				handler.AppendFormatted(Esc(line.Layer));
				handler.AppendLiteral("\")");
				stringBuilder4.AppendLine(ref handler);
				int_0++;
			}
		}
		foreach (SceneCircle circle in scene.Circles)
		{
			if ((!flag || !circle.DcPsm7lB4LY) && !(circle.R < 0.01))
			{
				bool flag2 = !string.IsNullOrEmpty(circle.Fill);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder5 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(16, 5, stringBuilder2);
				handler.AppendLiteral("  (_ht_c ");
				handler.AppendFormatted(aetcKByOGtc(circle.CX));
				handler.AppendLiteral(" ");
				handler.AppendFormatted(aetcKByOGtc(circle.CY));
				handler.AppendLiteral(" ");
				handler.AppendFormatted(aetcKByOGtc(circle.R));
				handler.AppendLiteral(" \"");
				handler.AppendFormatted(Esc(circle.Layer));
				handler.AppendLiteral("\" ");
				handler.AppendFormatted((!flag2) ? "nil" : "T");
				handler.AppendLiteral(")");
				stringBuilder5.AppendLine(ref handler);
				int_0++;
			}
		}
		foreach (ScenePolyline poly in scene.Polys)
		{
			if ((flag && poly.uVismWraRWF) || poly.gl8sm2foyLO == null || poly.gl8sm2foyLO.Count < 2)
			{
				continue;
			}
			string value2 = string.Join(" ", poly.gl8sm2foyLO.Select((Point p) => aetcKByOGtc(p.X) + " " + aetcKByOGtc(p.Y)));
			string value3 = "nil";
			if (poly.PeIsmy7IOYS != null && poly.PeIsmy7IOYS.Count > 0)
			{
				string text = string.Join(" ", poly.PeIsmy7IOYS.Select((KeyValuePair<int, double> kv) => $"(cons {kv.Key} {aetcKByOGtc(kv.Value)})"));
				value3 = "(list " + text + ")";
			}
			string value4 = ((poly.kjdsmf7ri0R && string.Equals(poly.Fill, "HATCH_BRICK", StringComparison.OrdinalIgnoreCase)) ? "ANSI31" : "");
			double double_ = Math.Max(1.0, num * 0.8);
			string value5 = $"(_ht_p (list {value2}) {((!poly.kjdsmf7ri0R) ? "nil" : "T")} \"{Esc(poly.Layer)}\" {value3} \"{value4}\" {aetcKByOGtc(double_)})";
			if (!string.Equals(poly.JSxsmINC5fp, "DASHED", StringComparison.OrdinalIgnoreCase) || string.Equals(poly.Layer, "HT_net khuat", StringComparison.OrdinalIgnoreCase))
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder6 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(2, 1, stringBuilder2);
				handler.AppendLiteral("  ");
				handler.AppendFormatted(value5);
				stringBuilder6.AppendLine(ref handler);
			}
			else
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder7 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(139, 1, stringBuilder2);
				handler.AppendLiteral("  (progn (setq _o ");
				handler.AppendFormatted(value5);
				handler.AppendLiteral(") (vl-catch-all-apply 'vla-put-Linetype (list _o \"HIDDEN\")) (vl-catch-all-apply 'vla-put-LinetypeScale (list _o 8.0)) _o)");
				stringBuilder7.AppendLine(ref handler);
			}
			int_0++;
		}
		foreach (SceneLeader leader in scene.Leaders)
		{
			if (leader.gY6smd5Z7uL != null && leader.gY6smd5Z7uL.Count >= 2)
			{
				string value6 = string.Join(" ", leader.gY6smd5Z7uL.Select((Point p) => $"(list {aetcKByOGtc(p.X)} {aetcKByOGtc(p.Y)})"));
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder8 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(24, 3, stringBuilder2);
				handler.AppendLiteral("  (_ht_ld (list ");
				handler.AppendFormatted(value6);
				handler.AppendLiteral(") \"");
				handler.AppendFormatted(Esc(leader.Layer));
				handler.AppendLiteral("\" \"");
				handler.AppendFormatted(Esc(leader.zvmsmpKLeg6));
				handler.AppendLiteral("\")");
				stringBuilder8.AppendLine(ref handler);
				int_0++;
			}
		}
		foreach (SceneDimension dim in scene.Dims)
		{
			if (string.Equals(dim.Orientation, "A", StringComparison.OrdinalIgnoreCase))
			{
				double num2 = dim.X2 - dim.X1;
				double num3 = dim.Y2 - dim.Y1;
				double num4 = Math.Sqrt(num2 * num2 + num3 * num3);
				if (!(num4 < 0.001))
				{
					double num5 = (0.0 - num3) / num4;
					double num6 = num2 / num4;
					double double_2 = 0.5 * (dim.X1 + dim.X2) + num5 * dim.N0AsmoeEyRh;
					double double_3 = 0.5 * (dim.Y1 + dim.Y2) + num6 * dim.N0AsmoeEyRh;
					string string_2 = ((!string.IsNullOrWhiteSpace(dim.Text)) ? dim.Text : Math.Round(num4 * dim.XYSsmklBOOc).ToString("0", CultureInfo.InvariantCulture));
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder9 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(20, 8, stringBuilder2);
					handler.AppendLiteral("  (_ht_da ");
					handler.AppendFormatted(aetcKByOGtc(dim.X1));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(aetcKByOGtc(dim.Y1));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(aetcKByOGtc(dim.X2));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(aetcKByOGtc(dim.Y2));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(aetcKByOGtc(double_2));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(aetcKByOGtc(double_3));
					handler.AppendLiteral(" \"");
					handler.AppendFormatted(zbZcKvIjwsu(string_2));
					handler.AppendLiteral("\" ");
					handler.AppendFormatted(aetcKByOGtc(num));
					handler.AppendLiteral(")");
					stringBuilder9.AppendLine(ref handler);
					int_0++;
				}
			}
			else
			{
				bool flag3 = dim.Orientation == "V";
				double num7 = ((!flag3) ? Math.Abs(dim.X2 - dim.X1) : Math.Abs(dim.Y2 - dim.Y1));
				string string_3 = (string.IsNullOrWhiteSpace(dim.Text) ? Math.Round(num7 * dim.XYSsmklBOOc).ToString("0", CultureInfo.InvariantCulture) : dim.Text);
				double double_4 = ((!flag3) ? (0.5 * (dim.X1 + dim.X2)) : dim.N0AsmoeEyRh);
				double double_5 = (flag3 ? (0.5 * (dim.Y1 + dim.Y2)) : dim.N0AsmoeEyRh);
				double double_6 = ((!flag3) ? 0.0 : (Math.PI / 2.0));
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder10 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(20, 9, stringBuilder2);
				handler.AppendLiteral("  (_ht_d ");
				handler.AppendFormatted(aetcKByOGtc(dim.X1));
				handler.AppendLiteral(" ");
				handler.AppendFormatted(aetcKByOGtc(dim.Y1));
				handler.AppendLiteral(" ");
				handler.AppendFormatted(aetcKByOGtc(dim.X2));
				handler.AppendLiteral(" ");
				handler.AppendFormatted(aetcKByOGtc(dim.Y2));
				handler.AppendLiteral(" ");
				handler.AppendFormatted(aetcKByOGtc(double_4));
				handler.AppendLiteral(" ");
				handler.AppendFormatted(aetcKByOGtc(double_5));
				handler.AppendLiteral(" ");
				handler.AppendFormatted(aetcKByOGtc(double_6));
				handler.AppendLiteral(" \"");
				handler.AppendFormatted(zbZcKvIjwsu(string_3));
				handler.AppendLiteral("\" ");
				handler.AppendFormatted(aetcKByOGtc(num));
				handler.AppendLiteral(")");
				stringBuilder10.AppendLine(ref handler);
				int_0++;
			}
		}
		foreach (SceneText text3 in scene.Texts)
		{
			if ((!flag || !text3.IbssmKhcXGS) && !string.IsNullOrEmpty(text3.Text))
			{
				string string_4 = (text3.Underline ? "%%U" : "") + text3.Text;
				double double_7 = text3.omusmaMeFcL * Math.PI / 180.0;
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder11 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(22, 7, stringBuilder2);
				handler.AppendLiteral("  (_ht_t \"");
				handler.AppendFormatted(zbZcKvIjwsu(string_4));
				handler.AppendLiteral("\" ");
				handler.AppendFormatted(aetcKByOGtc(text3.X));
				handler.AppendLiteral(" ");
				handler.AppendFormatted(aetcKByOGtc(text3.Y));
				handler.AppendLiteral(" ");
				handler.AppendFormatted(aetcKByOGtc(Math.Max(0.1, text3.Height)));
				handler.AppendLiteral(" \"");
				handler.AppendFormatted(Esc(text3.Layer));
				handler.AppendLiteral("\" \"");
				handler.AppendFormatted(Esc(text3.Align));
				handler.AppendLiteral("\" ");
				handler.AppendFormatted(aetcKByOGtc(double_7));
				handler.AppendLiteral(")");
				stringBuilder11.AppendLine(ref handler);
				int_0++;
			}
		}
		if (flag && stair2DDrawingResult_0.CadBlocks != null)
		{
			foreach (CadBlockInsertData cadBlock in stair2DDrawingResult_0.CadBlocks)
			{
				if (string.IsNullOrWhiteSpace(cadBlock.BlockName))
				{
					continue;
				}
				string value7 = "nil";
				if (cadBlock.Attributes != null && cadBlock.Attributes.Count > 0)
				{
					string text2 = string.Join(" ", cadBlock.Attributes.Select((KeyValuePair<string, string> kv) => $"(cons \"{Esc(kv.Key)}\" \"{zbZcKvIjwsu(kv.Value)}\")"));
					value7 = "(list " + text2 + ")";
				}
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder12 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(26, 7, stringBuilder2);
				handler.AppendLiteral("  (_ht_ins_blk \"");
				handler.AppendFormatted(Esc(cadBlock.BlockName));
				handler.AppendLiteral("\" ");
				handler.AppendFormatted(aetcKByOGtc(cadBlock.X));
				handler.AppendLiteral(" ");
				handler.AppendFormatted(aetcKByOGtc(cadBlock.Y));
				handler.AppendLiteral(" ");
				handler.AppendFormatted(aetcKByOGtc(cadBlock.Scale));
				handler.AppendLiteral(" ");
				handler.AppendFormatted(aetcKByOGtc(cadBlock.RotationDeg));
				handler.AppendLiteral(" \"");
				handler.AppendFormatted(Esc(cadBlock.Layer));
				handler.AppendLiteral("\" ");
				handler.AppendFormatted(value7);
				handler.AppendLiteral(")");
				stringBuilder12.AppendLine(ref handler);
				int_0++;
			}
		}
		stringBuilder.AppendLine("  (vl-catch-all-apply 'vla-ZoomExtents (list acad))");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder13 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(60, 1, stringBuilder2);
		handler.AppendLiteral("  (princ \"\\n[HT Structural] Da xuat ban ve 2D cau thang ");
		handler.AppendFormatted(Esc(BQCcKbv0nWu(string_0)));
		handler.AppendLiteral("\\n\")");
		stringBuilder13.AppendLine(ref handler);
		stringBuilder.AppendLine("  (princ)");
		stringBuilder.AppendLine(")");
		stringBuilder.AppendLine("(c:HT_DRAW_STAIR_2D)");
		return stringBuilder.ToString();
	}

	private static string ResolveIsoHtTemplatePath()
	{
		try
		{
			string text = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? string.Empty;
			string[] array = new string[6]
			{
				Path.Combine(text, "Resources", "Template", "Iso_HT.dwg"),
				Path.Combine(text, "Features", "Rebar", "Beam", "Main", "Template", "Iso_HT.dwg"),
				Path.Combine(text, "Template", "Iso_HT.dwg"),
				Path.Combine(text, "Iso_HT.dwg"),
				"f:\\00_HtCode\\HtStructural\\src\\HtStructural.Addin\\Resources\\Template\\Iso_HT.dwg",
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

	private static string BQCcKbv0nWu(string string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return "STAIR";
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (char c in string_0)
		{
			stringBuilder.Append((c >= '\u0080') ? '_' : c);
		}
		return stringBuilder.ToString();
	}

	private static string zbZcKvIjwsu(string string_0)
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
				else if (c < '\u0080')
				{
					stringBuilder.Append(c);
				}
				else
				{
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\\U+{0:X4}", (int)c);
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

	private static string aetcKByOGtc(double double_0)
	{
		return double_0.ToString("0.###", CultureInfo.InvariantCulture);
	}

	internal static bool dsyEunrHdxoGkuZImyAP()
	{
		return uEtlghrHY9ZV9DoF9pem == null;
	}
}
