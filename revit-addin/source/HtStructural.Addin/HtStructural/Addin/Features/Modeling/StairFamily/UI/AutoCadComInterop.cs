using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

public static class AutoCadComInterop
{
	private struct I8V4nVh3JtvFr0pFYOra
	{
		public nint D41h3DZXynJ;

		public int w2Uh3bWXhtV;

		public nint EB5h3vFhUUj;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass23_0
	{
		public double HOth3w39OpR;

		public Func<Point, string> XDlh3QfxHNg;

		public Func<Point, string> c2jh36GTHlj;

		private static _003C_003Ec__DisplayClass23_0 jgkOAjyfgU1nFPW1Lbhv;

		internal double RPPh3BcWnXb(double x)
		{
			return x + HOth3w39OpR;
		}

		internal string oq6h3GXURkX(Point p)
		{
			return $"(list {KMZTZotZDGD(RPPh3BcWnXb(p.X))} {KMZTZotZDGD(p.Y)} 0.0)";
		}

		internal string xENh3hL4xlo(Point p)
		{
			return KMZTZotZDGD(RPPh3BcWnXb(p.X)) + " " + KMZTZotZDGD(p.Y);
		}

		internal static bool ewcvSXyfaarruQs5TV7W()
		{
			return jgkOAjyfgU1nFPW1Lbhv == null;
		}
	}

	private static readonly string[] Wm3TZklKH6u;

	internal static object xatTfar9sCc3Bwd4INaj;

	[DllImport("ole32.dll", EntryPoint = "CLSIDFromProgIDEx", PreserveSig = false)]
	private static extern void tApTZIE2G0i([MarshalAs(UnmanagedType.LPWStr)] string string_1, out Guid guid_0);

	[DllImport("ole32.dll", EntryPoint = "CLSIDFromProgID")]
	private static extern int fSXTZyCkeOQ([MarshalAs(UnmanagedType.LPWStr)] string string_1, out Guid guid_0);

	[DllImport("oleaut32.dll", PreserveSig = false)]
	private static extern void GetActiveObject(ref Guid rclsid, nint pvReserved, [MarshalAs(UnmanagedType.IUnknown)] out object ppunk);

	[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "SendMessageW")]
	private static extern nint k5STZS44fQb(nint intptr_0, uint uint_0, nint intptr_1, ref I8V4nVh3JtvFr0pFYOra i8V4nVh3JtvFr0pFYOra_0);

	[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "PostMessageW")]
	private static extern bool YpLTZWDER6D(nint intptr_0, uint uint_0, nint intptr_1, nint intptr_2);

	[DllImport("user32.dll", EntryPoint = "SetForegroundWindow")]
	private static extern bool wG0TZ8b2Ggl(nint intptr_0);

	[DllImport("user32.dll", EntryPoint = "ShowWindow")]
	private static extern bool uKOTZ52Cgl4(nint intptr_0, int int_0);

	[DllImport("user32.dll", EntryPoint = "IsIconic")]
	private static extern bool KAQTZu0NO9L(nint intptr_0);

	private static object? tGTTZ12vbUk()
	{
		string[] wm3TZklKH6u = Wm3TZklKH6u;
		foreach (string string_ in wm3TZklKH6u)
		{
			try
			{
				Guid guid_;
				try
				{
					tApTZIE2G0i(string_, out guid_);
				}
				catch
				{
					if (fSXTZyCkeOQ(string_, out guid_) == 0)
					{
						goto end_IL_001e;
					}
					continue;
					end_IL_001e:;
				}
				GetActiveObject(ref guid_, IntPtr.Zero, out var ppunk);
				if (ppunk == null)
				{
					continue;
				}
				return ppunk;
			}
			catch
			{
			}
		}
		return null;
	}

	private static dynamic? D2ITZ7RtFN5()
	{
		dynamic val = tGTTZ12vbUk();
		if (val != null)
		{
			return val;
		}
		string[] wm3TZklKH6u = Wm3TZklKH6u;
		foreach (string progID in wm3TZklKH6u)
		{
			try
			{
				Type typeFromProgID = Type.GetTypeFromProgID(progID);
				if (typeFromProgID != null)
				{
					val = Activator.CreateInstance(typeFromProgID);
					if (val != null)
					{
						return val;
					}
				}
			}
			catch
			{
			}
		}
		return null;
	}

	public static string Export(IList<DrawingSheetPage> pages, int frameScale, string connectionName)
	{
		if (pages == null || pages.Count == 0)
		{
			return "Chưa có trang bản vẽ để xuất.";
		}
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HtStructural", "Template");
		Directory.CreateDirectory(text);
		string text2 = Path.Combine(text, "ht_generic_connection_export.lsp");
		string contents = LbrTZKYqy3X(pages, frameScale, connectionName, ResolveIsoHtTemplatePath(), out var int_);
		File.WriteAllText(text2, contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		string text3 = text.Replace("\\", "/");
		string text4 = text2.Replace("\\", "/");
		string text5 = "(load \"" + text4 + "\")";
		dynamic val = D2ITZ7RtFN5();
		if (!((val == null) ? true : false))
		{
			dynamic val2 = null;
			Exception ex = null;
			for (int i = 0; i < 8; i++)
			{
				try
				{
					val.Visible = true;
					try
					{
						val2 = ((val.Documents.Count > 0) ? val.ActiveDocument : val.Documents.Add());
					}
					catch
					{
						val2 = val.Documents.Add();
					}
					if (!((val2 != null) ? true : false))
					{
						continue;
					}
				}
				catch (Exception ex2)
				{
					ex = ex2;
					Thread.Sleep(250);
					continue;
				}
				break;
			}
			if (!((val2 == null) ? true : false))
			{
				nint num = (nint)AutoCadComInterop.GetAutoCadMainWindowHandle(val);
				try
				{
					val2.SetVariable("SECURELOAD", 0);
				}
				catch
				{
				}
				try
				{
					string text6 = Convert.ToString(val2.GetVariable("TRUSTEDPATHS")) ?? string.Empty;
					if (text6.IndexOf(text3, StringComparison.OrdinalIgnoreCase) < 0)
					{
						string text7 = ((!string.IsNullOrWhiteSpace(text6)) ? (text6 + ";" + text3) : text3);
						val2.SetVariable("TRUSTEDPATHS", text7);
					}
				}
				catch
				{
				}
				try
				{
					if (!string.IsNullOrWhiteSpace(Convert.ToString(val2.GetVariable("CMDNAMES")) ?? string.Empty) && num != IntPtr.Zero)
					{
						BskTZOnCbtP(num);
						Thread.Sleep(100);
					}
				}
				catch
				{
				}
				string text8 = "(load \"" + text4 + "\")\n";
				bool flag = false;
				for (int j = 0; j < 4; j++)
				{
					try
					{
						val2.SendCommand(text8);
						flag = true;
					}
					catch (Exception ex3)
					{
						ex = ex3;
						if (num != IntPtr.Zero)
						{
							BskTZOnCbtP(num);
						}
						Thread.Sleep(150);
						continue;
					}
					break;
				}
				if (!flag && num != IntPtr.Zero)
				{
					flag = tcwTZqcm2Ah(num, text8);
				}
				O4CTZa4hf9c(text5);
				if (flag)
				{
					jYgTZgJ0PVp(num);
					return $"Đã xuất thành công {int_} đối tượng ({pages.Count} tờ bản vẽ) sang AutoCAD.";
				}
				return $"Không gửi được lệnh tự động sang AutoCAD ({ex?.Message}). Đã copy sẵn lệnh {text5} vào Clipboard — hãy dán (Ctrl+V) vào dòng Command của AutoCAD.";
			}
			O4CTZa4hf9c(text5);
			return $"AutoCAD đang bận ({ex?.Message}). Đã lưu file LISP và copy sẵn lệnh {text5} vào Clipboard — hãy dán (Ctrl+V) vào AutoCAD.";
		}
		O4CTZa4hf9c(text5);
		return $"Không kết nối trực tiếp được AutoCAD (có thể chưa mở hoặc khác quyền Admin). Đã xuất sẵn file LISP ({int_} đối tượng) và copy lệnh {text5} vào Clipboard — hãy dán (Ctrl+V) vào Command Line của AutoCAD.";
	}

	private static nint GetAutoCadMainWindowHandle(dynamic acadApp)
	{
		try
		{
			long num = Convert.ToInt64(acadApp.HWND);
			if (num != 0L)
			{
				return new IntPtr(num);
			}
		}
		catch
		{
		}
		try
		{
			Process[] processesByName = Process.GetProcessesByName("acad");
			foreach (Process process in processesByName)
			{
				if (process.MainWindowHandle != IntPtr.Zero)
				{
					return process.MainWindowHandle;
				}
			}
		}
		catch
		{
		}
		return IntPtr.Zero;
	}

	private static void BskTZOnCbtP(nint intptr_0)
	{
		if (intptr_0 == IntPtr.Zero)
		{
			return;
		}
		try
		{
			YpLTZWDER6D(intptr_0, 256u, new IntPtr(27), IntPtr.Zero);
			YpLTZWDER6D(intptr_0, 257u, new IntPtr(27), IntPtr.Zero);
			YpLTZWDER6D(intptr_0, 256u, new IntPtr(27), IntPtr.Zero);
			YpLTZWDER6D(intptr_0, 257u, new IntPtr(27), IntPtr.Zero);
		}
		catch
		{
		}
	}

	private static bool tcwTZqcm2Ah(nint intptr_0, string string_1)
	{
		if (intptr_0 == IntPtr.Zero || string.IsNullOrEmpty(string_1))
		{
			return false;
		}
		nint num = IntPtr.Zero;
		try
		{
			BskTZOnCbtP(intptr_0);
			Thread.Sleep(60);
			string text = (string_1.EndsWith("\n", StringComparison.Ordinal) ? string_1 : (string_1 + "\n"));
			byte[] bytes = Encoding.Unicode.GetBytes(text + "\0");
			num = Marshal.AllocHGlobal(bytes.Length);
			Marshal.Copy(bytes, 0, num, bytes.Length);
			I8V4nVh3JtvFr0pFYOra i8V4nVh3JtvFr0pFYOra_ = new I8V4nVh3JtvFr0pFYOra
			{
				D41h3DZXynJ = new IntPtr(1),
				w2Uh3bWXhtV = bytes.Length,
				EB5h3vFhUUj = num
			};
			k5STZS44fQb(intptr_0, 74u, IntPtr.Zero, ref i8V4nVh3JtvFr0pFYOra_);
			return true;
		}
		catch
		{
			return false;
		}
		finally
		{
			if (num != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(num);
			}
		}
	}

	private static void jYgTZgJ0PVp(nint intptr_0)
	{
		if (intptr_0 == IntPtr.Zero)
		{
			return;
		}
		try
		{
			if (KAQTZu0NO9L(intptr_0))
			{
				uKOTZ52Cgl4(intptr_0, 9);
			}
			wG0TZ8b2Ggl(intptr_0);
		}
		catch
		{
		}
	}

	private static void O4CTZa4hf9c(string string_1)
	{
		try
		{
			Clipboard.SetText(string_1);
		}
		catch
		{
		}
	}

	private static string LbrTZKYqy3X(IList<DrawingSheetPage> ilist_0, int int_0, string string_1, string string_2, out int int_1)
	{
		//IL_0a0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a14: Unknown result type (might be due to invalid IL or missing references)
		int_1 = 0;
		double num = Math.Max(1, int_0);
		StringBuilder stringBuilder = new StringBuilder();
		string value = Esc((string_2 ?? string.Empty).Replace("\\", "/"));
		stringBuilder.AppendLine(";; HT STRUCTURAL - GENERIC STEEL CONNECTION DRAWING EXPORT (ISO_HT.DWG)");
		stringBuilder.AppendLine("(vl-load-com)");
		stringBuilder.AppendLine("(setq *ht_ms* nil)");
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(7703, 4, stringBuilder2);
		handler.AppendLiteral("\n(defun _ht_ensure_template (doc / acad ver dbx col_objs sa nm blk)\n  (if (and (/= \"");
		handler.AppendFormatted(value);
		handler.AppendLiteral("\" \"\") (findfile \"");
		handler.AppendFormatted(value);
		handler.AppendLiteral("\") (or (null (tblsearch \"STYLE\" \"HT_text\")) (null (tblsearch \"DIMSTYLE\" \"HT_dim_10\")) (null (tblsearch \"DIMSTYLE\" \"HT_dim_10_T\"))))\n    (progn\n      (setq acad (vlax-get-acad-object))\n      (setq ver (substr (getvar \"ACADVER\") 1 2))\n      (setq dbx (vl-catch-all-apply 'vla-GetInterfaceObject (list acad (strcat \"ObjectDBX.AxDbDocument.\" ver))))\n      (if (or (vl-catch-all-error-p dbx) (null dbx))\n        (setq dbx (vl-catch-all-apply 'vla-GetInterfaceObject (list acad \"ObjectDBX.AxDbDocument\")))\n      )\n      (if (and dbx (not (vl-catch-all-error-p dbx)))\n        (progn\n          (vl-catch-all-apply 'vla-Open (list dbx \"");
		handler.AppendFormatted(value);
		handler.AppendLiteral("\"))\n          (setq col_objs nil)\n          (vlax-for blk (vla-get-Blocks dbx)\n            (setq nm (vla-get-Name blk))\n            (if (and (/= (substr nm 1 1) \"*\")\n                     (= (vla-get-IsLayout blk) :vlax-false)\n                     (= (vla-get-IsXRef blk) :vlax-false)\n                     (/= (strcase nm) \"HT_ALL_V1.3\"))\n              (setq col_objs (cons blk col_objs))\n            )\n          )\n          (if col_objs\n            (progn\n              (setq sa (vlax-make-safearray vlax-vbObject (cons 0 (1- (length col_objs)))))\n              (vlax-safearray-fill sa (reverse col_objs))\n              (vl-catch-all-apply 'vla-CopyObjects (list dbx sa (vla-get-Blocks doc)))\n            )\n          )\n          (foreach tbl_getter (list 'vla-get-Linetypes 'vla-get-Layers 'vla-get-TextStyles 'vla-get-DimStyles)\n            (setq col_objs nil)\n            (vlax-for item (vl-catch-all-apply tbl_getter (list dbx))\n              (setq nm (strcase (vla-get-Name item)))\n              (if (and (/= nm \"0\") (/= nm \"DEFPOINTS\") (/= nm \"BYLAYER\") (/= nm \"BYBLOCK\") (/= nm \"CONTINUOUS\") (/= nm \"STANDARD\"))\n                (setq col_objs (cons item col_objs))\n              )\n            )\n            (if col_objs\n              (progn\n                (setq sa (vlax-make-safearray vlax-vbObject (cons 0 (1- (length col_objs)))))\n                (vlax-safearray-fill sa (reverse col_objs))\n                (vl-catch-all-apply 'vla-CopyObjects (list dbx sa (vl-catch-all-apply tbl_getter (list doc))))\n              )\n            )\n          )\n          (vl-catch-all-apply 'vlax-release-object (list dbx))\n        )\n      )\n    )\n  )\n  (if (tblsearch \"STYLE\" \"HT_text\")\n    (setvar \"TEXTSTYLE\" \"HT_text\")\n  )\n)\n\n(defun _ht_ensure_lyr (doc nm col lt / lyr)\n  (if (vl-catch-all-error-p (setq lyr (vl-catch-all-apply 'vla-Item (list (vla-get-Layers doc) nm))))\n    (progn\n      (setq lyr (vla-Add (vla-get-Layers doc) nm))\n      (vl-catch-all-apply 'vla-put-Color (list lyr col))\n      (if (and lt (/= lt \"\"))\n        (progn\n          (vl-catch-all-apply 'vla-Load (list (vla-get-Linetypes doc) lt \"acadiso.lin\"))\n          (vl-catch-all-apply 'vla-put-Linetype (list lyr lt))\n        )\n      )\n    )\n  )\n  lyr\n)\n\n(defun _ht_l (x1 y1 x2 y2 lyr / o)\n  (setq o (vla-AddLine *ht_ms* (vlax-3d-point x1 y1 0.0) (vlax-3d-point x2 y2 0.0)))\n  (vl-catch-all-apply 'vla-put-Layer (list o lyr))\n  (if (or (= (strcase lyr) \"HT_NET KHUAT\") (= (strcase lyr) \"HT_GRID\"))\n    (vl-catch-all-apply 'vla-put-LinetypeScale (list o (if *ht_cur_ltscale* *ht_cur_ltscale* ");
		handler.AppendFormatted(KMZTZotZDGD(num * 0.8));
		handler.AppendLiteral(")))\n  )\n  o\n)\n\n(defun _ht_c (cx cy r lyr / o)\n  (setq o (vla-AddCircle *ht_ms* (vlax-3d-point cx cy 0.0) r))\n  (vl-catch-all-apply 'vla-put-Layer (list o lyr))\n  o\n)\n\n(defun _ht_p (coords closed lyr solid / sa o h loopSa)\n  (setq sa (vlax-make-safearray vlax-vbDouble (cons 0 (1- (length coords)))))\n  (vlax-safearray-fill sa coords)\n  (setq o (vla-AddLightWeightPolyline *ht_ms* sa))\n  (vla-put-Closed o (if closed :vlax-true :vlax-false))\n  (vl-catch-all-apply 'vla-put-Layer (list o lyr))\n  (if solid\n    (progn\n      (setq h (vl-catch-all-apply 'vla-AddHatch (list *ht_ms* 0 \"SOLID\" :vlax-false)))\n      (if (and h (not (vl-catch-all-error-p h)))\n        (progn\n          (vl-catch-all-apply 'vla-put-Layer (list h lyr))\n          (setq loopSa (vlax-make-safearray vlax-vbObject '(0 . 0)))\n          (vlax-safearray-put-element loopSa 0 o)\n          (vl-catch-all-apply 'vla-AppendOuterLoop (list h loopSa))\n          (vl-catch-all-apply 'vla-Evaluate (list h))\n        )\n      )\n    )\n  )\n  o\n)\n\n(defun _ht_t (txt x y h lyr align / o pt)\n  (setq pt (vlax-3d-point x y 0.0))\n  (setq o (vla-AddText *ht_ms* txt pt h))\n  (if (tblsearch \"STYLE\" \"HT_text\") (vl-catch-all-apply 'vla-put-StyleName (list o \"HT_text\")))\n  (vl-catch-all-apply 'vla-put-ScaleFactor (list o 0.8))\n  (vl-catch-all-apply 'vla-put-Layer (list o lyr))\n  (cond\n    ((= align \"CENTER\") (vl-catch-all-apply 'vla-put-Alignment (list o 10)))\n    ((= align \"RIGHT\") (vl-catch-all-apply 'vla-put-Alignment (list o 11)))\n    (T (vl-catch-all-apply 'vla-put-Alignment (list o 9)))\n  )\n  (vl-catch-all-apply 'vla-put-TextAlignmentPoint (list o pt))\n  o\n)\n\n(defun _ht_d (x1 y1 x2 y2 px py rot txt sf lscale dst / o)\n  (setq o (vla-AddDimRotated *ht_ms* (vlax-3d-point x1 y1 0.0) (vlax-3d-point x2 y2 0.0) (vlax-3d-point px py 0.0) rot))\n  (vl-catch-all-apply 'vla-put-Layer (list o \"HT_dim\"))\n  (cond\n    ((and dst (/= dst \"\") (tblsearch \"DIMSTYLE\" dst))\n      (vl-catch-all-apply 'vla-put-StyleName (list o dst))\n    )\n    ((tblsearch \"DIMSTYLE\" \"HT_dim_10\")\n      (vl-catch-all-apply 'vla-put-StyleName (list o \"HT_dim_10\"))\n    )\n    ((tblsearch \"DIMSTYLE\" \"HT_dim_20\")\n      (vl-catch-all-apply 'vla-put-StyleName (list o \"HT_dim_20\"))\n    )\n  )\n  (if (tblsearch \"STYLE\" \"HT_text\")\n    (vl-catch-all-apply 'vla-put-TextStyle (list o \"HT_text\"))\n  )\n  (vl-catch-all-apply 'vla-put-ScaleFactor (list o sf))\n  (vl-catch-all-apply 'vla-put-TextHeight (list o 2.0))\n  (vl-catch-all-apply 'vla-put-ArrowheadType (list o 5))\n  (vl-catch-all-apply 'vla-put-ArrowheadSize (list o 1.4))\n  (vl-catch-all-apply 'vla-put-ExtensionLineExtend (list o 1.2))\n  (vl-catch-all-apply 'vla-put-ExtensionLineOffset (list o 0.8))\n  (vl-catch-all-apply 'vla-put-TextGap (list o 0.6))\n  (vl-catch-all-apply 'vla-put-TextInsideAlign (list o :vlax-false))\n  (vl-catch-all-apply 'vla-put-TextOutsideAlign (list o :vlax-false))\n  (vl-catch-all-apply 'vla-put-TextInside (list o :vlax-true))\n  (vl-catch-all-apply 'vla-put-ForceLineInside (list o :vlax-true))\n  (vl-catch-all-apply 'vla-put-VerticalTextPosition (list o 1))\n  (vl-catch-all-apply 'vla-put-TextMovement (list o 2))\n  (vl-catch-all-apply 'vla-put-PrimaryUnitsPrecision (list o 0))\n  (if (and lscale (> lscale 0.0))\n    (vl-catch-all-apply 'vla-put-LinearScaleFactor (list o lscale))\n  )\n  (if (and txt (/= txt \"\"))\n    (vl-catch-all-apply 'vla-put-TextOverride (list o txt))\n    (vl-catch-all-apply 'vla-put-TextOverride (list o \"\"))\n  )\n  o\n)\n\n(defun _ht_ldr (pts_list lyr dst fallback_dst sf / st_nm dxf_lst en o)\n  (setq st_nm\n    (cond\n      ((and dst (/= dst \"\") (tblsearch \"DIMSTYLE\" dst)) dst)\n      ((and fallback_dst (/= fallback_dst \"\") (tblsearch \"DIMSTYLE\" fallback_dst)) fallback_dst)\n      ((tblsearch \"DIMSTYLE\" \"HT_dim_10_T\") \"HT_dim_10_T\")\n      ((tblsearch \"DIMSTYLE\" \"HT_dim_20_T\") \"HT_dim_20_T\")\n      (T \"Standard\")\n    )\n  )\n  (setq dxf_lst\n    (list\n      '(0 . \"LEADER\")\n      '(100 . \"AcDbEntity\")\n      (cons 8 lyr)\n      '(100 . \"AcDbLeader\")\n      (cons 3 st_nm)\n      '(71 . 1)\n      '(72 . 0)\n      '(73 . 3)\n      '(74 . 0)\n      '(75 . 0)\n      (cons 76 (length pts_list))\n    )\n  )\n  (setq dxf_lst (append dxf_lst (mapcar '(lambda (pt) (cons 10 pt)) pts_list)))\n  (setq en (entmakex dxf_lst))\n  (if en\n    (progn\n      (setq o (vlax-ename->vla-object en))\n      (if (and sf (> sf 0.0))\n        (vl-catch-all-apply 'vla-put-ScaleFactor (list o sf))\n      )\n      o\n    )\n    nil\n  )\n)\n");
		stringBuilder3.AppendLine(ref handler);
		List<string> list = new List<string>();
		double num2 = 0.0;
		foreach (DrawingSheetPage item4 in ilist_0)
		{
			_003C_003Ec__DisplayClass23_0 CS_0024_003C_003E8__locals18 = new _003C_003Ec__DisplayClass23_0();
			CS_0024_003C_003E8__locals18.HOth3w39OpR = num2;
			DrawingScene scene = item4.Scene;
			double num3 = ((item4.FrameScale <= 0.5) ? num : item4.FrameScale);
			int value2 = Math.Max(1, (int)Math.Round(num3));
			HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
			list.Add("  (setq *ht_cur_ltscale* " + KMZTZotZDGD(num3 * 0.8) + ")");
			double frameWidth = item4.FrameWidth;
			double frameHeight = item4.FrameHeight;
			list.Add($"  (_ht_l {KMZTZotZDGD(CS_0024_003C_003E8__locals18.RPPh3BcWnXb(0.0))} 0 {KMZTZotZDGD(CS_0024_003C_003E8__locals18.RPPh3BcWnXb(frameWidth))} 0 \"HT_net khung\")");
			list.Add($"  (_ht_l {KMZTZotZDGD(CS_0024_003C_003E8__locals18.RPPh3BcWnXb(frameWidth))} 0 {KMZTZotZDGD(CS_0024_003C_003E8__locals18.RPPh3BcWnXb(frameWidth))} {KMZTZotZDGD(frameHeight)} \"HT_net khung\")");
			list.Add($"  (_ht_l {KMZTZotZDGD(CS_0024_003C_003E8__locals18.RPPh3BcWnXb(frameWidth))} {KMZTZotZDGD(frameHeight)} {KMZTZotZDGD(CS_0024_003C_003E8__locals18.RPPh3BcWnXb(0.0))} {KMZTZotZDGD(frameHeight)} \"HT_net khung\")");
			list.Add($"  (_ht_l {KMZTZotZDGD(CS_0024_003C_003E8__locals18.RPPh3BcWnXb(0.0))} {KMZTZotZDGD(frameHeight)} {KMZTZotZDGD(CS_0024_003C_003E8__locals18.RPPh3BcWnXb(0.0))} 0 \"HT_net khung\")");
			foreach (SceneLine line in scene.Lines)
			{
				if (line.PLesm6YV1ye)
				{
					continue;
				}
				double num4 = line.X2 - line.X1;
				double num5 = line.Y2 - line.Y1;
				double num6 = Math.Sqrt(num4 * num4 + num5 * num5);
				if (!(num6 < 0.001) && (num3 < 50.0 || !(num6 < 0.08 * num3)))
				{
					string item = $"  (_ht_l {KMZTZotZDGD(CS_0024_003C_003E8__locals18.RPPh3BcWnXb(line.X1))} {KMZTZotZDGD(line.Y1)} {KMZTZotZDGD(CS_0024_003C_003E8__locals18.RPPh3BcWnXb(line.X2))} {KMZTZotZDGD(line.Y2)} \"{Esc(line.Layer)}\")";
					if (hashSet.Add(item))
					{
						list.Add(item);
						int_1++;
					}
				}
			}
			foreach (SceneLeader leader in scene.Leaders)
			{
				if (leader.gY6smd5Z7uL != null && leader.gY6smd5Z7uL.Count >= 2)
				{
					string text = ((!string.IsNullOrWhiteSpace(leader.zvmsmpKLeg6)) ? leader.zvmsmpKLeg6.Trim() : "_T");
					string s = ((!text.StartsWith("HT_dim_", StringComparison.OrdinalIgnoreCase)) ? $"HT_dim_{value2}{text}" : text);
					string s2;
					if (text.EndsWith("_MT", StringComparison.OrdinalIgnoreCase))
					{
						s2 = "HT_dim_10_MT";
					}
					else
					{
						s2 = ((!text.EndsWith("_R", StringComparison.OrdinalIgnoreCase)) ? "HT_dim_10_T" : "HT_dim_10_R");
					}
					string value3 = string.Join(" ", leader.gY6smd5Z7uL.Select((Point p) => $"(list {KMZTZotZDGD(CS_0024_003C_003E8__locals18.RPPh3BcWnXb(p.X))} {KMZTZotZDGD(p.Y)} 0.0)"));
					list.Add($"  (_ht_ldr (list {value3}) \"{Esc(leader.Layer)}\" \"{Esc(s)}\" \"{Esc(s2)}\" {KMZTZotZDGD(num3)})");
					int_1++;
				}
			}
			foreach (SceneCircle circle in scene.Circles)
			{
				if (!circle.DcPsm7lB4LY && !(circle.R < 0.01))
				{
					string item2 = $"  (_ht_c {KMZTZotZDGD(CS_0024_003C_003E8__locals18.RPPh3BcWnXb(circle.CX))} {KMZTZotZDGD(circle.CY)} {KMZTZotZDGD(circle.R)} \"{Esc(circle.Layer)}\")";
					if (hashSet.Add(item2))
					{
						list.Add(item2);
						int_1++;
					}
				}
			}
			foreach (ScenePolyline poly in scene.Polys)
			{
				if (poly.uVismWraRWF || poly.gl8sm2foyLO == null || poly.gl8sm2foyLO.Count < 2)
				{
					continue;
				}
				bool flag = poly.kjdsmf7ri0R && !string.IsNullOrWhiteSpace(poly.Fill);
				if (!(num3 < 45.0) && !flag)
				{
					double num7 = double.MaxValue;
					double num8 = double.MinValue;
					double num9 = double.MaxValue;
					double num10 = double.MinValue;
					for (int num11 = 0; num11 < poly.gl8sm2foyLO.Count; num11++)
					{
						Point val = poly.gl8sm2foyLO[num11];
						if (!(val.X >= num7))
						{
							num7 = val.X;
						}
						if (!(val.X <= num8))
						{
							num8 = val.X;
						}
						if (!(val.Y >= num9))
						{
							num9 = val.Y;
						}
						if (!(val.Y <= num10))
						{
							num10 = val.Y;
						}
					}
					if (num8 - num7 < 0.22 * num3 && num10 - num9 < 0.22 * num3)
					{
						continue;
					}
				}
				string value4 = string.Join(" ", poly.gl8sm2foyLO.Select((Point p) => KMZTZotZDGD(CS_0024_003C_003E8__locals18.RPPh3BcWnXb(p.X)) + " " + KMZTZotZDGD(p.Y)));
				string item3 = $"  (_ht_p (list {value4}) {((!poly.kjdsmf7ri0R) ? "nil" : "T")} \"{Esc(poly.Layer)}\" {((!flag) ? "nil" : "T")})";
				if (hashSet.Add(item3))
				{
					list.Add(item3);
					int_1++;
				}
			}
			string s3 = $"HT_dim_{value2}";
			foreach (SceneDimension dim in scene.Dims)
			{
				bool flag2 = dim.Orientation == "V";
				bool flag3 = dim.Orientation == "A";
				string text2 = (dim.Text ?? string.Empty).Trim();
				bool flag4 = double.TryParse(text2, NumberStyles.Any, CultureInfo.InvariantCulture, out var _);
				string string_3 = ((!(string.IsNullOrEmpty(text2) | flag4)) ? text2 : string.Empty);
				double double_ = ((dim.XYSsmklBOOc <= 1E-06) ? 1.0 : dim.XYSsmklBOOc);
				double x;
				double double_2;
				double double_3;
				if (!flag3)
				{
					x = ((!flag2) ? (0.5 * (dim.X1 + dim.X2)) : dim.N0AsmoeEyRh);
					double_2 = ((!flag2) ? dim.N0AsmoeEyRh : (0.5 * (dim.Y1 + dim.Y2)));
					double_3 = ((!flag2) ? 0.0 : (Math.PI / 2.0));
				}
				else
				{
					double num12 = dim.X2 - dim.X1;
					double num13 = dim.Y2 - dim.Y1;
					double num14 = Math.Max(1E-06, Math.Sqrt(num12 * num12 + num13 * num13));
					double num15 = (0.0 - num13) / num14;
					double num16 = num12 / num14;
					x = 0.5 * (dim.X1 + dim.X2) + num15 * dim.N0AsmoeEyRh;
					double_2 = 0.5 * (dim.Y1 + dim.Y2) + num16 * dim.N0AsmoeEyRh;
					double_3 = Math.Atan2(num13, num12);
				}
				list.Add($"  (_ht_d {KMZTZotZDGD(CS_0024_003C_003E8__locals18.RPPh3BcWnXb(dim.X1))} {KMZTZotZDGD(dim.Y1)} {KMZTZotZDGD(CS_0024_003C_003E8__locals18.RPPh3BcWnXb(dim.X2))} {KMZTZotZDGD(dim.Y2)} {KMZTZotZDGD(CS_0024_003C_003E8__locals18.RPPh3BcWnXb(x))} {KMZTZotZDGD(double_2)} {KMZTZotZDGD(double_3)} \"{t9LTZ4E793Q(string_3)}\" {KMZTZotZDGD(num3)} {KMZTZotZDGD(double_)} \"{Esc(s3)}\")");
				int_1++;
			}
			foreach (SceneText text3 in scene.Texts)
			{
				if (!string.IsNullOrEmpty(text3.Text))
				{
					string string_4 = ((!text3.Underline) ? "" : "%%U") + text3.Text;
					list.Add($"  (_ht_t \"{t9LTZ4E793Q(string_4)}\" {KMZTZotZDGD(CS_0024_003C_003E8__locals18.RPPh3BcWnXb(text3.X))} {KMZTZotZDGD(text3.Y)} {KMZTZotZDGD(Math.Max(0.1, text3.Height))} \"{Esc(text3.Layer)}\" \"{Esc(text3.Align)}\")");
					int_1++;
				}
			}
			num2 += frameWidth + 50.0 * num3;
		}
		int num17 = 0;
		for (int num18 = 0; num18 < list.Count; num18 += 300)
		{
			num17++;
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder4 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(20, 1, stringBuilder2);
			handler.AppendLiteral("(defun _ht_batch_");
			handler.AppendFormatted(num17);
			handler.AppendLiteral(" ()");
			stringBuilder4.AppendLine(ref handler);
			int num19 = Math.Min(list.Count, num18 + 300);
			for (int num20 = num18; num20 < num19; num20++)
			{
				stringBuilder.AppendLine(list[num20]);
			}
			stringBuilder.AppendLine("  (princ)");
			stringBuilder.AppendLine(")");
		}
		stringBuilder.AppendLine("(defun c:HT_DRAW_GENERIC_CONNECTION ( / acad doc old_cmd old_regen)");
		stringBuilder.AppendLine("  (setq acad (vlax-get-acad-object))");
		stringBuilder.AppendLine("  (setq doc (vla-get-ActiveDocument acad))");
		stringBuilder.AppendLine("  (setq *ht_ms* (vla-get-ModelSpace doc))");
		stringBuilder.AppendLine("  (setq old_cmd (getvar \"CMDECHO\"))");
		stringBuilder.AppendLine("  (setq old_regen (getvar \"REGENMODE\"))");
		stringBuilder.AppendLine("  (vl-catch-all-apply 'setvar (list \"CMDECHO\" 0))");
		stringBuilder.AppendLine("  (vl-catch-all-apply 'setvar (list \"REGENMODE\" 0))");
		stringBuilder.AppendLine("  (vl-catch-all-apply 'setvar (list \"MEASUREMENT\" 1))");
		stringBuilder.AppendLine("  (_ht_ensure_template doc)");
		stringBuilder.AppendLine("  (_ht_ensure_lyr doc \"HT_net thay\" 4 \"\")");
		stringBuilder.AppendLine("  (_ht_ensure_lyr doc \"HT_net khuat\" 9 \"HIDDEN\")");
		stringBuilder.AppendLine("  (_ht_ensure_lyr doc \"HT_Hatch\" 8 \"\")");
		stringBuilder.AppendLine("  (_ht_ensure_lyr doc \"HT_dim\" 8 \"\")");
		stringBuilder.AppendLine("  (_ht_ensure_lyr doc \"HT_text\" 7 \"\")");
		stringBuilder.AppendLine("  (_ht_ensure_lyr doc \"HT_Name\" 3 \"\")");
		stringBuilder.AppendLine("  (_ht_ensure_lyr doc \"HT_Link\" 94 \"\")");
		stringBuilder.AppendLine("  (_ht_ensure_lyr doc \"HT_net khung\" 3 \"\")");
		stringBuilder.AppendLine("  (_ht_ensure_lyr doc \"HT_net manh\" 8 \"\")");
		stringBuilder.AppendLine("  (_ht_ensure_lyr doc \"HT_grid\" 8 \"CENTER\")");
		for (int num21 = 1; num21 <= num17; num21++)
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder5 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(14, 1, stringBuilder2);
			handler.AppendLiteral("  (_ht_batch_");
			handler.AppendFormatted(num21);
			handler.AppendLiteral(")");
			stringBuilder5.AppendLine(ref handler);
		}
		stringBuilder.AppendLine("  (if old_regen (vl-catch-all-apply 'setvar (list \"REGENMODE\" old_regen)))");
		stringBuilder.AppendLine("  (if old_cmd (vl-catch-all-apply 'setvar (list \"CMDECHO\" old_cmd)))");
		stringBuilder.AppendLine("  (vl-catch-all-apply 'vla-Regen (list doc 1))");
		stringBuilder.AppendLine("  (vl-catch-all-apply 'vla-ZoomExtents (list acad))");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder6 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(74, 2, stringBuilder2);
		handler.AppendLiteral("  (princ \"\\n[HT Structural] Da xuat ban ve ");
		handler.AppendFormatted(Esc(mkwTZEXhUCW(string_1)));
		handler.AppendLiteral(" (");
		handler.AppendFormatted(int_1);
		handler.AppendLiteral(" doi tuong) sang AutoCAD!\\n\")");
		stringBuilder6.AppendLine(ref handler);
		stringBuilder.AppendLine("  (princ)");
		stringBuilder.AppendLine(")");
		stringBuilder.AppendLine("(c:HT_DRAW_GENERIC_CONNECTION)");
		return stringBuilder.ToString();
	}

	private static string mkwTZEXhUCW(string string_1)
	{
		if (string.IsNullOrEmpty(string_1))
		{
			return "LK";
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (char c in string_1)
		{
			stringBuilder.Append((c >= '\u0080') ? '_' : c);
		}
		return stringBuilder.ToString();
	}

	private static string t9LTZ4E793Q(string string_1)
	{
		if (!string.IsNullOrEmpty(string_1))
		{
			string_1 = string_1.Replace("Ø", "%%c").Replace("ø", "%%c").Replace("±", "%%p");
			StringBuilder stringBuilder = new StringBuilder();
			string text = string_1;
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
							StringBuilder stringBuilder2 = stringBuilder.Append("\\\\U+");
							int num = c;
							stringBuilder2.Append(num.ToString("X4", CultureInfo.InvariantCulture));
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

	private static string KMZTZotZDGD(double double_0)
	{
		if (double.IsNaN(double_0) || double.IsInfinity(double_0))
		{
			return "0.0";
		}
		return double_0.ToString("0.000", CultureInfo.InvariantCulture);
	}

	private static string Esc(string? s)
	{
		if (!string.IsNullOrEmpty(s))
		{
			return s.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\r", " ")
				.Replace("\n", " ");
		}
		return string.Empty;
	}

	private static string ResolveIsoHtTemplatePath()
	{
		try
		{
			List<string> list = new List<string>();
			string text = Path.GetDirectoryName(typeof(AutoCadComInterop).Assembly.Location) ?? string.Empty;
			object obj;
			for (int i = 0; i <= 6 && !string.IsNullOrEmpty(text); text = (string)obj, i++)
			{
				list.Add(Path.Combine(text, "Template"));
				list.Add(Path.Combine(text, "Resources", "Template"));
				DirectoryInfo? parent = Directory.GetParent(text);
				if (parent != null)
				{
					obj = parent.FullName;
					if (obj != null)
					{
						continue;
					}
				}
				else
				{
					obj = null;
				}
				obj = string.Empty;
			}
			list.Add(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Template"));
			list.Add(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HtStructural", "Template"));
			foreach (string item in list.Distinct(StringComparer.OrdinalIgnoreCase))
			{
				string text2 = Path.Combine(item, "Iso_HT.dwg");
				if (File.Exists(text2))
				{
					return text2;
				}
			}
			Assembly assembly = typeof(AutoCadComInterop).Assembly;
			string text3 = assembly.GetManifestResourceNames().FirstOrDefault((string n) => n.EndsWith("Iso_HT.dwg", StringComparison.OrdinalIgnoreCase));
			if (text3 != null)
			{
				string text4 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HtStructural", "Template");
				Directory.CreateDirectory(text4);
				string text5 = Path.Combine(text4, "Iso_HT.dwg");
				using Stream stream = assembly.GetManifestResourceStream(text3);
				if (stream != null)
				{
					using (FileStream destination = new FileStream(text5, FileMode.Create, FileAccess.Write, FileShare.Read))
					{
						stream.CopyTo(destination);
					}
					return text5;
				}
			}
		}
		catch
		{
		}
		return string.Empty;
	}

	static AutoCadComInterop()
	{
		Wm3TZklKH6u = new string[6] { "AutoCAD.Application", "AutoCAD.Application.25", "AutoCAD.Application.24", "AutoCAD.Application.23", "AutoCAD.Application.22", "AutoCAD.Application.21" };
	}

	internal static bool j1Dlkfr9Hj7xLnlUFBDc()
	{
		return xatTfar9sCc3Bwd4INaj == null;
	}
}
