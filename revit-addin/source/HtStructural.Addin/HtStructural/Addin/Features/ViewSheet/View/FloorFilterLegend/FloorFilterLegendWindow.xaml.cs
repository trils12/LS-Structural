using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Windows;
using Microsoft.Win32;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Column.Main;

using Point = System.Windows.Point;

using Size = System.Windows.Size;

namespace HtStructural.Addin.Features.ViewSheet.View.FloorFilterLegend;

using Parameter = Autodesk.Revit.DB.Parameter;

using View = Autodesk.Revit.DB.View;

public partial class FloorFilterLegendWindow : BaseWindow, IComponentConnector, IStyleConnector
{
	private struct qqih7iTKt56wPH2nETS0
	{
		[CompilerGenerated]
		private ParameterFilterElement UayTKzBAqmI;

		[CompilerGenerated]
		private OverrideGraphicSettings ND9TEVMRJTc;

		[CompilerGenerated]
		private bool a3iTEnBnn8t;

		[CompilerGenerated]
		private MQ3wrZTE1fd93OCPJBKo iuQTEsLnmvB;

		[CompilerGenerated]
		private FilledRegionType? jdVTEHEuLcm;

		internal static object NfDAlYrhaAKBs7cnSOSw;

		public ParameterFilterElement Filter
		{
			[CompilerGenerated]
			readonly get
			{
				return UayTKzBAqmI;
			}
			[CompilerGenerated]
			set
			{
				UayTKzBAqmI = value;
			}
		}

		public OverrideGraphicSettings Overrides
		{
			[CompilerGenerated]
			readonly get
			{
				return ND9TEVMRJTc;
			}
			[CompilerGenerated]
			set
			{
				ND9TEVMRJTc = value;
			}
		}

		public bool IsNew
		{
			[CompilerGenerated]
			readonly get
			{
				return a3iTEnBnn8t;
			}
			[CompilerGenerated]
			set
			{
				a3iTEnBnn8t = value;
			}
		}

		public MQ3wrZTE1fd93OCPJBKo Source
		{
			[CompilerGenerated]
			readonly get
			{
				return iuQTEsLnmvB;
			}
			[CompilerGenerated]
			set
			{
				iuQTEsLnmvB = value;
			}
		}

		public FilledRegionType? FilledRegionType
		{
			[CompilerGenerated]
			readonly get
			{
				return jdVTEHEuLcm;
			}
			[CompilerGenerated]
			set
			{
				jdVTEHEuLcm = value;
			}
		}

		internal static bool O9Ryp7rhK5RForF5UkTM()
		{
			return NfDAlYrhaAKBs7cnSOSw == null;
		}
	}

	private static class TyLLMwTEUx4dqxVcfDTg
	{
		private static readonly PropertyInfo? DSxTER2WJbr;

		private static readonly PropertyInfo? q5mTEJvpFw3;

		private static readonly Lazy<MethodInfo?> UxwTEDEiCbV;

		private static readonly Dictionary<int, BitmapSource?> PrjTEb7UrSC;

		internal static object Cei0pFrh4c6eGkHCxCGc;

		public static System.Windows.Media.Brush x47TELqT1Pa(lcT4YeTEhHnG8ESoREv6? lcT4YeTEhHnG8ESoREv6_0, ELJRIATEIgyucx7j6Vco? eljriateigyucx7j6Vco_0)
		{
			if (eljriateigyucx7j6Vco_0 == null)
			{
				return System.Windows.Media.Brushes.Transparent;
			}
			System.Windows.Media.Color mediaColor = eljriateigyucx7j6Vco_0.MediaColor;
			FillPattern fillPattern = lcT4YeTEhHnG8ESoREv6_0?.FillPattern;
			if (fillPattern == null || fillPattern.IsSolidFill)
			{
				return goCTEi1X2Bo(mediaColor);
			}
			IList<FillGrid> fillGrids = fillPattern.GetFillGrids();
			if (fillGrids != null && fillGrids.Count != 0)
			{
				return e1cTECebWiO(fillGrids, mediaColor);
			}
			return goCTEi1X2Bo(mediaColor);
		}

		private static System.Windows.Media.Brush e1cTECebWiO(IList<FillGrid> ilist_0, System.Windows.Media.Color color_0)
		{
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			DrawingGroup drawingGroup = new DrawingGroup();
			using (DrawingContext drawingContext = drawingGroup.Open())
			{
				drawingContext.DrawRectangle(System.Windows.Media.Brushes.White, null, new Rect(0.0, 0.0, 48.0, 48.0));
				System.Windows.Media.Pen pen = new System.Windows.Media.Pen(new SolidColorBrush(color_0), 0.5);
				((Freezable)pen).Freeze();
				foreach (FillGrid item in ilist_0)
				{
					aY5TEmI7R7e(drawingContext, item, pen);
				}
			}
			DrawingBrush drawingBrush = new DrawingBrush(drawingGroup)
			{
				Stretch = Stretch.UniformToFill,
				AlignmentX = AlignmentX.Left,
				AlignmentY = AlignmentY.Top,
				TileMode = TileMode.None
			};
			((Freezable)drawingBrush).Freeze();
			return drawingBrush;
		}

		private static System.Windows.Media.Brush goCTEi1X2Bo(System.Windows.Media.Color color_0)
		{
			SolidColorBrush solidColorBrush = new SolidColorBrush(color_0);
			((Freezable)solidColorBrush).Freeze();
			return solidColorBrush;
		}

		private static System.Windows.Media.Brush NqOTEeQRskf(ImageSource imageSource_0)
		{
			ImageBrush imageBrush = new ImageBrush(imageSource_0)
			{
				Stretch = Stretch.Fill,
				AlignmentX = AlignmentX.Left,
				AlignmentY = AlignmentY.Top
			};
			((Freezable)imageBrush).Freeze();
			return imageBrush;
		}

		private static BitmapSource? yXxTElMCkkB(lcT4YeTEhHnG8ESoREv6 lcT4YeTEhHnG8ESoREv6_0)
		{
			int key = lcT4YeTEhHnG8ESoREv6_0.PatternId.bqynAg4Pog4();
			lock (PrjTEb7UrSC)
			{
				if (PrjTEb7UrSC.TryGetValue(key, out BitmapSource value))
				{
					return value;
				}
				BitmapSource bitmapSource = OXpTEMOahLM(lcT4YeTEhHnG8ESoREv6_0.Element);
				PrjTEb7UrSC[key] = bitmapSource;
				return bitmapSource;
			}
		}

		private static BitmapSource? OXpTEMOahLM(object object_1)
		{
			MethodInfo value = UxwTEDEiCbV.Value;
			if (value == null)
			{
				return null;
			}
			try
			{
				Size size = new Size(96, 96);
				if (value.Invoke(object_1, new object[1] { size }) is Bitmap bitmap)
				{
					using (bitmap)
					{
						return tqpTE9lTmoX(bitmap);
					}
				}
				return null;
			}
			catch
			{
				return null;
			}
		}

		private static BitmapSource? tqpTE9lTmoX(Bitmap bitmap_0)
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			nint hbitmap = bitmap_0.GetHbitmap();
			try
			{
				BitmapSource bitmapSource = Imaging.CreateBitmapSourceFromHBitmap(hbitmap, IntPtr.Zero, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
				((Freezable)bitmapSource).Freeze();
				return bitmapSource;
			}
			finally
			{
				qpO2d2TE2MtdhtosgJTJ.bWpTEfBJlyh(hbitmap);
			}
		}

		private static BitmapSource? SShTExDk7q9(BitmapSource bitmapSource_0, System.Windows.Media.Color color_0)
		{
			BitmapSource bitmapSource;
			if (!(bitmapSource_0.Format == PixelFormats.Pbgra32))
			{
				FormatConvertedBitmap formatConvertedBitmap = new FormatConvertedBitmap(bitmapSource_0, PixelFormats.Pbgra32, null, 0.0);
				((Freezable)formatConvertedBitmap).Freeze();
				bitmapSource = formatConvertedBitmap;
			}
			else
			{
				bitmapSource = bitmapSource_0;
			}
			int pixelWidth = bitmapSource.PixelWidth;
			int pixelHeight = bitmapSource.PixelHeight;
			if (pixelWidth == 0 || pixelHeight == 0)
			{
				return null;
			}
			int num = pixelWidth * 4;
			byte[] array = new byte[num * pixelHeight];
			bitmapSource.CopyPixels(array, num, 0);
			for (int i = 0; i < array.Length; i += 4)
			{
				if (array[i + 3] != 0)
				{
					array[i] = color_0.B;
					array[i + 1] = color_0.G;
					array[i + 2] = color_0.R;
				}
			}
			BitmapSource bitmapSource2 = BitmapSource.Create(pixelWidth, pixelHeight, bitmapSource.DpiX, bitmapSource.DpiY, PixelFormats.Pbgra32, null, array, num);
			((Freezable)bitmapSource2).Freeze();
			return bitmapSource2;
		}

		private static void aY5TEmI7R7e(DrawingContext drawingContext_0, FillGrid fillGrid_0, System.Windows.Media.Pen pen_0)
		{
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
			double num = Math.Abs(uB8TENwoLQ4(fillGrid_0));
			if (!(num >= 1E-09))
			{
				num = UnitUtils.ConvertToInternalUnits(150.0, UnitTypeId.Millimeters);
			}
			double num2 = K2aTEPIdesx(ihLTEZdan8i(num), 2.0, 48.0);
			double num3 = ihLTEZdan8i(fillGrid_0.Offset);
			double num4 = ihLTEZdan8i(dWbTEcDQawu(fillGrid_0));
			double double_ = ihLTEZdan8i(fillGrid_0.Shift);
			double angle = fillGrid_0.Angle;
			Vector val = new Vector(Math.Cos(angle), 0.0 - Math.Sin(angle));
			if (val.LengthSquared >= 1E-06)
			{
				val.Normalize();
			}
			else
			{
				val = new Vector(1.0, 0.0);
			}
			Vector val2 = new Vector(0.0 - val.Y, val.X);
			UV origin = fillGrid_0.Origin;
			Vector val3 = new Vector(ihLTEZdan8i(origin.U), ihLTEZdan8i(0.0 - origin.V));
			double num5 = Vector.Multiply(val2, val3);
			double double_2 = Vector.Multiply(val, val3);
			Rect rect_ = new Rect(0.0, 0.0, 48.0, 48.0);
			double num6 = Math.Sqrt(4608.0);
			int int_ = (int)Math.Min(200.0, Math.Ceiling(num6 / num2) + 2.0);
			Point point_ = new Point(24.0, 24.0);
			I1ZTEjKLKiN(drawingContext_0, pen_0, rect_, point_, val, val2, num2, num3 + num5, double_, double_2, int_);
			if (Math.Abs(num4) > 1E-06)
			{
				I1ZTEjKLKiN(drawingContext_0, pen_0, rect_, point_, val, val2, num2, num4 + num5, double_, double_2, int_);
			}
		}

		private static void I1ZTEjKLKiN(DrawingContext drawingContext_0, System.Windows.Media.Pen pen_0, Rect rect_0, Point point_0, Vector vector_0, Vector vector_1, double double_0, double double_1, double double_2, double double_3, int int_0)
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			for (int i = -int_0; i <= int_0; i++)
			{
				double num = double_1 + (double)i * double_0;
				double num2 = double_3 + (double)i * double_2;
				Point point_1 = point_0 + vector_1 * num + vector_0 * num2;
				if (KXNTET7wTYt(rect_0, point_1, vector_0, out var point_2, out var point_3))
				{
					drawingContext_0.DrawLine(pen_0, point_2, point_3);
				}
			}
		}

		private static double uB8TENwoLQ4(FillGrid fillGrid_0)
		{
			if (!(DSxTER2WJbr != null) || !(DSxTER2WJbr.GetValue(fillGrid_0) is double num) || !(Math.Abs(num) > 1E-09))
			{
				try
				{
					double num2 = fillGrid_0.CalculateLinesPerLength();
					if (!(num2 <= 1E-09))
					{
						return 1.0 / num2;
					}
				}
				catch
				{
				}
				double num3 = Math.Abs(fillGrid_0.Shift);
				if (!(num3 > 1E-09))
				{
					return UnitUtils.ConvertToInternalUnits(150.0, UnitTypeId.Millimeters);
				}
				return num3;
			}
			return num;
		}

		private static double dWbTEcDQawu(object object_1)
		{
			if (q5mTEJvpFw3 != null)
			{
				object value = q5mTEJvpFw3.GetValue(object_1);
				if (value is double)
				{
					return (double)value;
				}
			}
			return 0.0;
		}

		private static bool KXNTET7wTYt(Rect rect_0, Point point_0, Vector vector_0, out Point point_1, out Point point_2)
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			List<Point> list = new List<Point>();
			Vector vector_1 = vector_0;
			if (vector_1.LengthSquared >= 1E-06)
			{
				vector_1.Normalize();
				if (!(Math.Abs(vector_1.X) <= 1E-06))
				{
					v55TE3saj1G(rect_0, point_0, vector_1, list, rect_0.Left, bool_0: true);
					v55TE3saj1G(rect_0, point_0, vector_1, list, rect_0.Right, bool_0: true);
				}
				if (!(Math.Abs(vector_1.Y) <= 1E-06))
				{
					v55TE3saj1G(rect_0, point_0, vector_1, list, rect_0.Top, bool_0: false);
					v55TE3saj1G(rect_0, point_0, vector_1, list, rect_0.Bottom, bool_0: false);
				}
				if (list.Count >= 2)
				{
					Point val = list[0];
					Point val2 = list[1];
					Vector val3 = val2 - val;
					double num = val3.LengthSquared;
					for (int i = 0; i < list.Count; i++)
					{
						for (int j = i + 1; j < list.Count; j++)
						{
							Vector val4 = list[i] - list[j];
							double num2 = val4.X * val4.X + val4.Y * val4.Y;
							if (!(num2 <= num))
							{
								num = num2;
								val = list[i];
								val2 = list[j];
							}
						}
					}
					point_1 = val;
					point_2 = val2;
					return true;
				}
				point_1 = (point_2 = default);
				return false;
			}
			point_1 = (point_2 = default);
			return false;
		}

		private static void v55TE3saj1G(Rect rect_0, Point point_0, Vector vector_0, ICollection<Point> icollection_0, double double_0, bool bool_0)
		{
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			if (!bool_0)
			{
				double num = (double_0 - point_0.Y) / vector_0.Y;
				double num2 = point_0.X + vector_0.X * num;
				if (!(num2 < rect_0.Left - 1.0) && num2 <= rect_0.Right + 1.0)
				{
					icollection_0.Add(new Point(K2aTEPIdesx(num2, rect_0.Left, rect_0.Right), double_0));
				}
			}
			else
			{
				double num = (double_0 - point_0.X) / vector_0.X;
				double num3 = point_0.Y + vector_0.Y * num;
				if (num3 >= rect_0.Top - 1.0 && num3 <= rect_0.Bottom + 1.0)
				{
					icollection_0.Add(new Point(double_0, K2aTEPIdesx(num3, rect_0.Top, rect_0.Bottom)));
				}
			}
		}

		private static double ihLTEZdan8i(double double_0)
		{
			return UnitUtils.ConvertFromInternalUnits(double_0, UnitTypeId.Millimeters) * 0.25;
		}

		private static double K2aTEPIdesx(double double_0, double double_1, double double_2)
		{
			return Math.Max(double_1, Math.Min(double_2, double_0));
		}

		static TyLLMwTEUx4dqxVcfDTg()
		{
			DSxTER2WJbr = typeof(FillGrid).GetProperty("Spacing", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			q5mTEJvpFw3 = typeof(FillGrid).GetProperty("Offset2", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			UxwTEDEiCbV = new Lazy<MethodInfo>(() => typeof(FillPatternElement).GetMethod("GetPreviewImage", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[1] { typeof(Size) }, null));
			PrjTEb7UrSC = new Dictionary<int, BitmapSource>();
		}

		internal static bool V8kaaQrhoLIAoT14eVfl()
		{
			return Cei0pFrh4c6eGkHCxCGc == null;
		}
	}

	private sealed class n79npfTEvdm6iqsOKEEi
	{
		[CompilerGenerated]
		private readonly View lQZTEBbkQvp;

		[CompilerGenerated]
		private readonly string eXATEGq8ZVw;

		private static object ytXta6rhAhU5hxHG1PmB;

		public View View
		{
			[CompilerGenerated]
			get
			{
				return lQZTEBbkQvp;
			}
		}

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return eXATEGq8ZVw;
			}
		}

		public n79npfTEvdm6iqsOKEEi(View view_1)
		{
			lQZTEBbkQvp = view_1;
			eXATEGq8ZVw = view_1.Name;
		}

		public override string ToString()
		{
			return Name;
		}

		internal static bool UshederhFjngM0R6GrcI()
		{
			return ytXta6rhAhU5hxHG1PmB == null;
		}
	}

	private sealed class lcT4YeTEhHnG8ESoREv6
	{
		[CompilerGenerated]
		private readonly string kXiTEwjHgUh;

		[CompilerGenerated]
		private readonly FillPatternElement AX1TEQvoGLs;

		[CompilerGenerated]
		private readonly FillPattern? mHiTE6bF6Do;

		internal static object NQ4Z11rhdouguIA2LgAC;

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return kXiTEwjHgUh;
			}
		}

		public FillPatternElement Element
		{
			[CompilerGenerated]
			get
			{
				return AX1TEQvoGLs;
			}
		}

		public ElementId PatternId => Element.Id;

		public FillPattern? FillPattern
		{
			[CompilerGenerated]
			get
			{
				return mHiTE6bF6Do;
			}
		}

		public lcT4YeTEhHnG8ESoREv6(FillPatternElement fillPatternElement_1)
		{
			AX1TEQvoGLs = fillPatternElement_1;
			kXiTEwjHgUh = fillPatternElement_1.Name;
			mHiTE6bF6Do = fillPatternElement_1.GetFillPattern();
		}

		public override string ToString()
		{
			return Name;
		}

		internal static bool yktcbOrhpnClpv0eWi1H()
		{
			return NQ4Z11rhdouguIA2LgAC == null;
		}
	}

	private sealed class k6252mTErj8Pguw28P6x
	{
		[CompilerGenerated]
		private readonly string NGaTEXbndbs;

		[CompilerGenerated]
		private readonly TextNoteType R2dTE0x5QO2;

		private static object q2JSAErhzcpBqxiaFREt;

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return NGaTEXbndbs;
			}
		}

		public TextNoteType Element
		{
			[CompilerGenerated]
			get
			{
				return R2dTE0x5QO2;
			}
		}

		public k6252mTErj8Pguw28P6x(TextNoteType textNoteType_1)
		{
			R2dTE0x5QO2 = textNoteType_1;
			NGaTEXbndbs = textNoteType_1.Name;
		}

		public override string ToString()
		{
			return Name;
		}

		internal static bool h2UUmQrwVGMVnXqFeS5e()
		{
			return q2JSAErhzcpBqxiaFREt == null;
		}
	}

	private static class qpO2d2TE2MtdhtosgJTJ
	{
		[DllImport("gdi32.dll", EntryPoint = "DeleteObject")]
		public static extern bool bWpTEfBJlyh(nint intptr_0);
	}

	private sealed class ELJRIATEIgyucx7j6Vco
	{
		private readonly Autodesk.Revit.DB.Color YpFTEWWAipj;

		private readonly System.Windows.Media.Color L25TE8XUoCB;

		[CompilerGenerated]
		private readonly string iloTE5ktAI5;

		[CompilerGenerated]
		private readonly SolidColorBrush qiqTEugHhFe;

		internal static object sRUs5mrwLclQAP6NaPaO;

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return iloTE5ktAI5;
			}
		}

		public SolidColorBrush Brush
		{
			[CompilerGenerated]
			get
			{
				return qiqTEugHhFe;
			}
		}

		public System.Windows.Media.Color MediaColor => L25TE8XUoCB;

		public ELJRIATEIgyucx7j6Vco(string string_1, Autodesk.Revit.DB.Color color_2)
		{
			iloTE5ktAI5 = string_1;
			L25TE8XUoCB = System.Windows.Media.Color.FromRgb(color_2.Red, color_2.Green, color_2.Blue);
			qiqTEugHhFe = new SolidColorBrush(L25TE8XUoCB);
			((Freezable)Brush).Freeze();
			YpFTEWWAipj = color_2;
		}

		public Autodesk.Revit.DB.Color E1HTEyvUaf3()
		{
			return YpFTEWWAipj;
		}

		public static IEnumerable<ELJRIATEIgyucx7j6Vco> dZJTESM6tbt()
		{
			yield return new ELJRIATEIgyucx7j6Vco("Xam", new Autodesk.Revit.DB.Color(108, 117, 125));
			yield return new ELJRIATEIgyucx7j6Vco("Do", new Autodesk.Revit.DB.Color(220, 53, 69));
			yield return new ELJRIATEIgyucx7j6Vco("Cam", new Autodesk.Revit.DB.Color(byte.MaxValue, 159, 67));
			yield return new ELJRIATEIgyucx7j6Vco("Vang", new Autodesk.Revit.DB.Color(byte.MaxValue, 193, 7));
			yield return new ELJRIATEIgyucx7j6Vco("Luc", new Autodesk.Revit.DB.Color(40, 167, 69));
			yield return new ELJRIATEIgyucx7j6Vco("Lam", new Autodesk.Revit.DB.Color(0, 123, byte.MaxValue));
			yield return new ELJRIATEIgyucx7j6Vco("Tim", new Autodesk.Revit.DB.Color(111, 66, 193));
			yield return new ELJRIATEIgyucx7j6Vco("Den", new Autodesk.Revit.DB.Color(51, 51, 51));
		}

		internal static bool Wb8nmYrwC29BBqgNcVlE()
		{
			return sRUs5mrwLclQAP6NaPaO == null;
		}
	}

	private sealed class MQ3wrZTE1fd93OCPJBKo : ObservableObject
	{
		private lcT4YeTEhHnG8ESoREv6? LkpTEg5d8gH;

		private ELJRIATEIgyucx7j6Vco? S6lTEa0YDIC;

		private bool SReTEKBj35f;

		private string OZSTEE9i9FQ = string.Empty;

		private object jsRTE4IxRTc = System.Windows.Media.Brushes.Transparent;

		[CompilerGenerated]
		private readonly ElementId N1ITEofsboI;

		[CompilerGenerated]
		private readonly string RZgTEkeXGQP;

		[CompilerGenerated]
		private readonly ElementId DkUTEA3ycd4;

		[CompilerGenerated]
		private readonly string lE8TEFZkNbO;

		[CompilerGenerated]
		private readonly double B88TEYhnIYr;

		[CompilerGenerated]
		private readonly double Or3TEdPmn3P;

		[CompilerGenerated]
		private readonly double sbwTEpfUKRp;

		[CompilerGenerated]
		private readonly double cyUTEtMxt2T;

		[CompilerGenerated]
		private readonly string xX7TEzFggLn;

		[CompilerGenerated]
		private readonly ObservableCollection<lcT4YeTEhHnG8ESoREv6> bluT4VR9uUY;

		[CompilerGenerated]
		private readonly ObservableCollection<ELJRIATEIgyucx7j6Vco> qxQT4ndiUm6;

		private static object f6Vi1KrwewSPamN6AI7w;

		public ElementId FloorTypeId
		{
			[CompilerGenerated]
			get
			{
				return N1ITEofsboI;
			}
		}

		public string FloorTypeName
		{
			[CompilerGenerated]
			get
			{
				return RZgTEkeXGQP;
			}
		}

		public ElementId LevelId
		{
			[CompilerGenerated]
			get
			{
				return DkUTEA3ycd4;
			}
		}

		public string LevelName
		{
			[CompilerGenerated]
			get
			{
				return lE8TEFZkNbO;
			}
		}

		public double HeightOffsetFeet
		{
			[CompilerGenerated]
			get
			{
				return B88TEYhnIYr;
			}
		}

		public double HeightOffsetMM
		{
			[CompilerGenerated]
			get
			{
				return Or3TEdPmn3P;
			}
		}

		public double ThicknessFeet
		{
			[CompilerGenerated]
			get
			{
				return sbwTEpfUKRp;
			}
		}

		public double ThicknessMM
		{
			[CompilerGenerated]
			get
			{
				return cyUTEtMxt2T;
			}
		}

		public string Tooltip
		{
			[CompilerGenerated]
			get
			{
				return xX7TEzFggLn;
			}
		}

		public ObservableCollection<lcT4YeTEhHnG8ESoREv6> AvailablePatterns
		{
			[CompilerGenerated]
			get
			{
				return bluT4VR9uUY;
			}
		}

		public ObservableCollection<ELJRIATEIgyucx7j6Vco> AvailableColors
		{
			[CompilerGenerated]
			get
			{
				return qxQT4ndiUm6;
			}
		}

		public lcT4YeTEhHnG8ESoREv6? SelectedPattern
		{
			get
			{
				return LkpTEg5d8gH;
			}
			set
			{
				if (LkpTEg5d8gH != value)
				{
					LkpTEg5d8gH = value;
					CFlTEOUOHrM();
					OnPropertyChanged("SelectedPattern");
				}
			}
		}

		public ELJRIATEIgyucx7j6Vco? SelectedColor
		{
			get
			{
				return S6lTEa0YDIC;
			}
			set
			{
				if (S6lTEa0YDIC != value)
				{
					S6lTEa0YDIC = value;
					CFlTEOUOHrM();
					OnPropertyChanged("SelectedColor");
				}
			}
		}

		public System.Windows.Media.Brush PreviewBrush
		{
			get
			{
				return (System.Windows.Media.Brush)jsRTE4IxRTc;
			}
			private set
			{
				if (jsRTE4IxRTc != value)
				{
					jsRTE4IxRTc = value;
					OnPropertyChanged("PreviewBrush");
				}
			}
		}

		public bool IsFilterEnabled
		{
			get
			{
				return SReTEKBj35f;
			}
			set
			{
				if (SReTEKBj35f != value)
				{
					SReTEKBj35f = value;
					OnPropertyChanged("IsFilterEnabled");
				}
			}
		}

		public string FilterName
		{
			get
			{
				return OZSTEE9i9FQ;
			}
			private set
			{
				if (!(OZSTEE9i9FQ == value))
				{
					OZSTEE9i9FQ = value;
					OnPropertyChanged("FilterName");
				}
			}
		}

		private MQ3wrZTE1fd93OCPJBKo(Floor floor_0, FloorType floorType_0, Level? level, double double_4, double double_5, IEnumerable<lcT4YeTEhHnG8ESoREv6> ienumerable_0, IEnumerable<ELJRIATEIgyucx7j6Vco> ienumerable_1)
		{
			N1ITEofsboI = floorType_0.Id;
			RZgTEkeXGQP = floorType_0.Name;
			object obj;
			if (level != null)
			{
				obj = level.Id;
				if (obj != null)
				{
					goto IL_0041;
				}
			}
			else
			{
				obj = null;
			}
			obj = ElementId.InvalidElementId;
			goto IL_0041;
			IL_0066:
			object obj2;
			lE8TEFZkNbO = (string)obj2;
			B88TEYhnIYr = double_4;
			Or3TEdPmn3P = double_4 * 304.8;
			sbwTEpfUKRp = double_5;
			cyUTEtMxt2T = double_5 * 304.8;
			xX7TEzFggLn = $"Type: {FloorTypeName}\nLevel: {LevelName}\nOffset: {HeightOffsetMM:F0} mm\nThickness: {ThicknessMM:F0} mm";
			bluT4VR9uUY = new ObservableCollection<lcT4YeTEhHnG8ESoREv6>(ienumerable_0);
			qxQT4ndiUm6 = new ObservableCollection<ELJRIATEIgyucx7j6Vco>(ienumerable_1);
			SelectedPattern = AvailablePatterns.FirstOrDefault();
			SelectedColor = AvailableColors.FirstOrDefault();
			CFlTEOUOHrM();
			return;
			IL_0041:
			DkUTEA3ycd4 = (ElementId)obj;
			if (level != null)
			{
				obj2 = level.Name;
				if (obj2 != null)
				{
					goto IL_0066;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = "-";
			goto IL_0066;
		}

		public string yJWTE7dqpKY(bool bool_1 = false)
		{
			if (!bool_1)
			{
				return $"{FloorTypeId.bqynAg4Pog4()}_{LevelId.bqynAg4Pog4()}_{HeightOffsetMM}";
			}
			return $"{FloorTypeId.bqynAg4Pog4()}_{HeightOffsetMM}";
		}

		public void CFlTEOUOHrM()
		{
			PreviewBrush = TyLLMwTEUx4dqxVcfDTg.x47TELqT1Pa(SelectedPattern, SelectedColor);
		}

		public void fxXTEq7cQE8(string string_4, bool bool_1 = false)
		{
			if (!string.IsNullOrWhiteSpace(string_4))
			{
				string text = string_4;
				if (Math.Abs(HeightOffsetMM) >= 0.1)
				{
					text = text.Replace("{Offset}", HeightOffsetMM.ToString("F0", CultureInfo.CurrentCulture));
				}
				else
				{
					text = Regex.Replace(text, "\\s*\\(\\s*\\{Offset\\}\\s*mm\\s*\\)\\s*", " ");
					text = Regex.Replace(text, "\\s*\\(\\s*\\{Offset\\}\\s*\\)\\s*", " ");
					text = Regex.Replace(text, "\\s*\\{Offset\\}\\s*mm\\s*", " ");
					text = text.Replace("{Offset}", "");
				}
				text = text.Replace("{Type}", FloorTypeName).Replace("{Level}", (!bool_1) ? LevelName : "").Replace("{Thickness}", ThicknessMM.ToString("F0", CultureInfo.CurrentCulture));
				text = Regex.Replace(text, "\\s+", " ").Trim();
				text = text.Replace("()", "").Replace("( )", "");
				text = text.Replace(" - - ", " - ").Replace("- -", "-");
				text = text.TrimEnd(' ', '-').TrimStart(' ', '-');
				FilterName = text;
			}
			else
			{
				FilterName = FloorTypeName + " - " + LevelName;
			}
		}

		public static MQ3wrZTE1fd93OCPJBKo? Create(Document doc, object floor, IEnumerable<lcT4YeTEhHnG8ESoREv6> patterns, IEnumerable<ELJRIATEIgyucx7j6Vco> colors)
		{
			try
			{
				Level level;
				double double_;
				Parameter parameter;
				double num;
				if (doc.GetElement(((Element)floor).GetTypeId()) is FloorType floorType)
				{
					level = null;
					if (((Element)floor).LevelId != ElementId.InvalidElementId)
					{
						level = doc.GetElement(((Element)floor).LevelId) as Level;
					}
					double_ = ((Element)floor).get_Parameter(BuiltInParameter.FLOOR_HEIGHTABOVELEVEL_PARAM)?.AsDouble() ?? 0.0;
					parameter = ((Element)floor).get_Parameter(BuiltInParameter.FLOOR_ATTR_THICKNESS_PARAM);
					if (parameter != null)
					{
						if (parameter != null)
						{
							goto IL_0059;
						}
					}
					else
					{
						parameter = ((Element)floorType).get_Parameter(BuiltInParameter.FLOOR_ATTR_THICKNESS_PARAM);
						if (parameter != null)
						{
							goto IL_0059;
						}
					}
					num = 0.0;
					goto IL_005e;
				}
				return null;
				IL_005e:
				double double_2 = num;
				return new MQ3wrZTE1fd93OCPJBKo((Floor)floor, floorType, level, double_, double_2, patterns, colors);
				IL_0059:
				num = parameter.AsDouble();
				goto IL_005e;
			}
			catch (Exception ex)
			{
				TaskDialog.Show("Lỗi Load Floor", string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
				return null;
			}
		}

		internal static bool gQ5Nk2rwlXigaYcylbyh()
		{
			return f6Vi1KrwewSPamN6AI7w == null;
		}
	}

	private readonly UIApplication GqIEdk091m;

	private readonly UIDocument rbTEpnwv0b;

	private readonly Document v67EtUO4E6;

	private readonly ObservableCollection<MQ3wrZTE1fd93OCPJBKo> UtZEzVaX6G = new ObservableCollection<MQ3wrZTE1fd93OCPJBKo>();

	private readonly ObservableCollection<n79npfTEvdm6iqsOKEEi> Cg04VnN853 = new ObservableCollection<n79npfTEvdm6iqsOKEEi>();

	private readonly ObservableCollection<n79npfTEvdm6iqsOKEEi> Ceh4nHeGGE = new ObservableCollection<n79npfTEvdm6iqsOKEEi>();

	private readonly ObservableCollection<n79npfTEvdm6iqsOKEEi> voH4snTBdX = new ObservableCollection<n79npfTEvdm6iqsOKEEi>();

	private readonly ObservableCollection<k6252mTErj8Pguw28P6x> sPN4H5j9c5 = new ObservableCollection<k6252mTErj8Pguw28P6x>();

	private readonly List<lcT4YeTEhHnG8ESoREv6> OiA4UKRbyp = new List<lcT4YeTEhHnG8ESoREv6>();

	private readonly List<lcT4YeTEhHnG8ESoREv6> riX4LxG4wm = new List<lcT4YeTEhHnG8ESoREv6>();

	private readonly List<ELJRIATEIgyucx7j6Vco> Bq04CF9Mhf = new List<ELJRIATEIgyucx7j6Vco>();

	private readonly Random V624iO3w4j = new Random();

	private FilledRegionType? Fpp4e6KtHu;

	private ElementId Hv44lBghwx = ElementId.InvalidElementId;

	[CompilerGenerated]
	private bool IuZ4MKiHYo;

	private bool MUf490nSaj;

	private bool ShB4xiG2Iy;

	private bool NrS4mIbYBK;

	private readonly ExternalEvent ToB4juuJKc;

	private readonly FloorFilterLegendHandler kSs4NGySUt;

	private bool aEJ4c869dF;

	private static object rxsiqkhqGatNbfJludEi;

	public bool GroupIgnoreLevel
	{
		[CompilerGenerated]
		get
		{
			return IuZ4MKiHYo;
		}
		[CompilerGenerated]
		set
		{
			IuZ4MKiHYo = value;
		}
	}

	public FloorFilterLegendWindow(UIApplication uiapplication_1, ExternalEvent externalEvent_1, FloorFilterLegendHandler floorFilterLegendHandler_1)
	{
		GqIEdk091m = uiapplication_1 ?? throw new ArgumentNullException("uiApp");
		rbTEpnwv0b = GqIEdk091m.ActiveUIDocument ?? throw new InvalidOperationException("ActiveUIDocument is null.");
		v67EtUO4E6 = rbTEpnwv0b.Document;
		ToB4juuJKc = externalEvent_1 ?? throw new ArgumentNullException("externalEvent");
		kSs4NGySUt = floorFilterLegendHandler_1 ?? throw new ArgumentNullException("handler");
		InitializeComponent();
		dOSEl51oot();
		CiMEMKGSW5();
		DRpEbmVfci();
		FTPE6ce1SI();
		IWQEvNHLmW();
		CNMEwHjAE6();
		hgUEmo5TdU();
	}

	private void dOSEl51oot()
	{
		((ItemsControl)floorsDataGrid).ItemsSource = UtZEzVaX6G;
		((ItemsControl)cbViews).ItemsSource = Cg04VnN853;
		((ItemsControl)cbViewTemplates).ItemsSource = Ceh4nHeGGE;
		((ItemsControl)cbLegendViews).ItemsSource = voH4snTBdX;
		((ItemsControl)cbSourceLegendViews).ItemsSource = voH4snTBdX;
		((ItemsControl)cbLegendTextTypes).ItemsSource = sPN4H5j9c5;
		sqVExpeqo6();
	}

	private void CiMEMKGSW5()
	{
		((TextBoxBase)txtFilterNameTpl).TextChanged += (object sender, TextChangedEventArgs e) =>
		{
			LXjEQ4SfhQ();
		};
		((TextBoxBase)txtLegendNameTpl).TextChanged += (object sender, TextChangedEventArgs e) =>
		{
			DldErFf122();
		};
		((ButtonBase)btnRefreshPreview).Click += (object sender, RoutedEventArgs e) =>
		{
			UWbEXXjBL7();
		};
		((ButtonBase)btnCreateFilter).Click += (object sender, RoutedEventArgs e) =>
		{
			kSs4NGySUt.Action = (UIApplication uiapplication_1) =>
			{
				DEIE0AYOkY();
			};
			ToB4juuJKc.Raise();
		};
		((ButtonBase)btnCreateLegend).Click += (object sender, RoutedEventArgs e) =>
		{
			kSs4NGySUt.Action = (UIApplication uiapplication_1) =>
			{
				mTEE2xIcIS();
			};
			ToB4juuJKc.Raise();
		};
		((ButtonBase)btnCancel).Click += (object sender, RoutedEventArgs e) =>
		{
			Close();
		};
	}

	private void JwtE9opsiH(object sender, RoutedEventArgs e)
	{
		if (IsLoaded && !NrS4mIbYBK)
		{
			GroupIgnoreLevel = ((System.Windows.Controls.Primitives.ToggleButton)rbGroupTypeOffset).IsChecked == true;
			IWQEvNHLmW();
			string text = ((System.Windows.Controls.ComboBox)cbSavedConfigs).Text;
			if (string.IsNullOrWhiteSpace(text))
			{
				text = (((Selector)cbSavedConfigs).SelectedItem as string) ?? "Default";
			}
			FloorFilterLegendConfig floorFilterLegendConfig_ = FloorFilterLegendConfigStorage.eqfKdHTMFS(text);
			OC9EcQ05Nk(floorFilterLegendConfig_);
		}
	}

	private void sqVExpeqo6()
	{
	}

	private void hgUEmo5TdU()
	{
		k0CEjsjVtA();
		FloorFilterLegendConfig floorFilterLegendConfig_ = FloorFilterLegendConfigStorage.eqfKdHTMFS(FloorFilterLegendConfigStorage.IAJEnpODHE());
		vlBEN7EmUK(floorFilterLegendConfig_);
	}

	private void k0CEjsjVtA(string? string_0 = null)
	{
		ShB4xiG2Iy = true;
		try
		{
			List<string> list = FloorFilterLegendConfigStorage.wRaKYOq6aA();
			((ItemsControl)cbSavedConfigs).ItemsSource = list;
			string GDRT4HNnLpj = string_0 ?? FloorFilterLegendConfigStorage.IAJEnpODHE();
			if (string.IsNullOrWhiteSpace(GDRT4HNnLpj) || !list.Contains(GDRT4HNnLpj, StringComparer.OrdinalIgnoreCase))
			{
				if (list.Count > 0)
				{
					((Selector)cbSavedConfigs).SelectedIndex = 0;
				}
			}
			else
			{
				((Selector)cbSavedConfigs).SelectedItem = list.FirstOrDefault((string x) => string.Equals(x, GDRT4HNnLpj, StringComparison.OrdinalIgnoreCase));
			}
		}
		finally
		{
			ShB4xiG2Iy = false;
		}
	}

	private void vlBEN7EmUK(FloorFilterLegendConfig floorFilterLegendConfig_0)
	{
		if (floorFilterLegendConfig_0 == null)
		{
			return;
		}
		NrS4mIbYBK = true;
		try
		{
			GroupIgnoreLevel = floorFilterLegendConfig_0.GroupIgnoreLevel;
			if (!floorFilterLegendConfig_0.GroupIgnoreLevel)
			{
				if (rbGroupTypeLevelOffset != null)
				{
					((System.Windows.Controls.Primitives.ToggleButton)rbGroupTypeLevelOffset).IsChecked = true;
				}
			}
			else if (rbGroupTypeOffset != null)
			{
				((System.Windows.Controls.Primitives.ToggleButton)rbGroupTypeOffset).IsChecked = true;
			}
		}
		finally
		{
			NrS4mIbYBK = false;
		}
		if (txtFilterNameTpl != null)
		{
			((System.Windows.Controls.TextBox)txtFilterNameTpl).Text = ((!string.IsNullOrWhiteSpace(floorFilterLegendConfig_0.FilterNameTpl)) ? floorFilterLegendConfig_0.FilterNameTpl : "{Type} - {Level} - {Offset}mm");
		}
		if (txtLegendNameTpl != null)
		{
			((System.Windows.Controls.TextBox)txtLegendNameTpl).Text = ((!string.IsNullOrWhiteSpace(floorFilterLegendConfig_0.LegendNameTpl)) ? floorFilterLegendConfig_0.LegendNameTpl : "Legend - Hatch Sàn");
		}
		if (txtLegendBoxWidth != null)
		{
			txtLegendBoxWidth.Text = ((floorFilterLegendConfig_0.LegendBoxWidth <= 0.0) ? "150" : floorFilterLegendConfig_0.LegendBoxWidth.ToString("F0"));
		}
		if (txtLegendBoxHeight != null)
		{
			txtLegendBoxHeight.Text = ((floorFilterLegendConfig_0.LegendBoxHeight <= 0.0) ? "50" : floorFilterLegendConfig_0.LegendBoxHeight.ToString("F0"));
		}
		if (txtLegendBoxSpacing != null)
		{
			txtLegendBoxSpacing.Text = ((floorFilterLegendConfig_0.LegendBoxSpacing <= 0.0) ? "50" : floorFilterLegendConfig_0.LegendBoxSpacing.ToString("F0"));
		}
		if (txtLegendTextOffset != null)
		{
			txtLegendTextOffset.Text = ((floorFilterLegendConfig_0.LegendTextDistance <= 0.0) ? "20" : floorFilterLegendConfig_0.LegendTextDistance.ToString("F0"));
		}
		if (txtLegendScale != null)
		{
			txtLegendScale.Text = ((floorFilterLegendConfig_0.LegendViewScale <= 0) ? "10" : floorFilterLegendConfig_0.LegendViewScale.ToString());
		}
		if (chkActiveView != null)
		{
			((System.Windows.Controls.Primitives.ToggleButton)chkActiveView).IsChecked = floorFilterLegendConfig_0.ApplyActiveView;
		}
		if (chkApplyToView != null)
		{
			((System.Windows.Controls.Primitives.ToggleButton)chkApplyToView).IsChecked = floorFilterLegendConfig_0.ApplyToView;
		}
		if (chkViewTemplate != null)
		{
			((System.Windows.Controls.Primitives.ToggleButton)chkViewTemplate).IsChecked = floorFilterLegendConfig_0.ApplyViewTemplate;
		}
		if (chkCreateLegend != null)
		{
			((System.Windows.Controls.Primitives.ToggleButton)chkCreateLegend).IsChecked = floorFilterLegendConfig_0.CreateLegend;
		}
		if (!string.IsNullOrWhiteSpace(floorFilterLegendConfig_0.SelectedTextStyleName))
		{
			k6252mTErj8Pguw28P6x k6252mTErj8Pguw28P6x2 = sPN4H5j9c5.FirstOrDefault((k6252mTErj8Pguw28P6x t) => string.Equals(t.Name, floorFilterLegendConfig_0.SelectedTextStyleName, StringComparison.OrdinalIgnoreCase));
			if (k6252mTErj8Pguw28P6x2 != null)
			{
				((Selector)cbLegendTextTypes).SelectedItem = k6252mTErj8Pguw28P6x2;
			}
		}
		if (!string.IsNullOrWhiteSpace(floorFilterLegendConfig_0.SelectedTargetViewName))
		{
			n79npfTEvdm6iqsOKEEi n79npfTEvdm6iqsOKEEi2 = Cg04VnN853.FirstOrDefault((n79npfTEvdm6iqsOKEEi v) => string.Equals(v.Name, floorFilterLegendConfig_0.SelectedTargetViewName, StringComparison.OrdinalIgnoreCase));
			if (n79npfTEvdm6iqsOKEEi2 != null)
			{
				((Selector)cbViews).SelectedItem = n79npfTEvdm6iqsOKEEi2;
			}
		}
		if (!string.IsNullOrWhiteSpace(floorFilterLegendConfig_0.SelectedViewTemplateName))
		{
			n79npfTEvdm6iqsOKEEi n79npfTEvdm6iqsOKEEi3 = Ceh4nHeGGE.FirstOrDefault((n79npfTEvdm6iqsOKEEi t) => string.Equals(t.Name, floorFilterLegendConfig_0.SelectedViewTemplateName, StringComparison.OrdinalIgnoreCase));
			if (n79npfTEvdm6iqsOKEEi3 != null)
			{
				((Selector)cbViewTemplates).SelectedItem = n79npfTEvdm6iqsOKEEi3;
			}
		}
		if (!string.IsNullOrWhiteSpace(floorFilterLegendConfig_0.SelectedLegendViewName))
		{
			n79npfTEvdm6iqsOKEEi n79npfTEvdm6iqsOKEEi4 = voH4snTBdX.FirstOrDefault((n79npfTEvdm6iqsOKEEi l) => string.Equals(l.Name, floorFilterLegendConfig_0.SelectedLegendViewName, StringComparison.OrdinalIgnoreCase));
			if (n79npfTEvdm6iqsOKEEi4 != null)
			{
				((Selector)cbLegendViews).SelectedItem = n79npfTEvdm6iqsOKEEi4;
			}
		}
		OC9EcQ05Nk(floorFilterLegendConfig_0);
	}

	private void OC9EcQ05Nk(FloorFilterLegendConfig floorFilterLegendConfig_0)
	{
		if (floorFilterLegendConfig_0 == null || floorFilterLegendConfig_0.Mappings == null || floorFilterLegendConfig_0.Mappings.Count == 0)
		{
			LXjEQ4SfhQ();
			return;
		}
		foreach (MQ3wrZTE1fd93OCPJBKo Q1mT4jrn9ra in UtZEzVaX6G)
		{
			FloorHatchMappingConfig mapping = floorFilterLegendConfig_0.Mappings.FirstOrDefault((FloorHatchMappingConfig m) => string.Equals(m.FloorTypeName?.Trim(), Q1mT4jrn9ra.FloorTypeName?.Trim(), StringComparison.OrdinalIgnoreCase) && string.Equals(m.LevelName?.Trim(), Q1mT4jrn9ra.LevelName?.Trim(), StringComparison.OrdinalIgnoreCase) && Math.Abs(m.HeightOffsetMM - Q1mT4jrn9ra.HeightOffsetMM) < 1.0);
			if (mapping == null)
			{
				mapping = floorFilterLegendConfig_0.Mappings.FirstOrDefault((FloorHatchMappingConfig m) => string.Equals(m.FloorTypeName?.Trim(), Q1mT4jrn9ra.FloorTypeName?.Trim(), StringComparison.OrdinalIgnoreCase) && Math.Abs(m.HeightOffsetMM - Q1mT4jrn9ra.HeightOffsetMM) < 1.0);
			}
			if (mapping == null)
			{
				mapping = floorFilterLegendConfig_0.Mappings.FirstOrDefault((FloorHatchMappingConfig m) => string.Equals(m.FloorTypeName?.Trim(), Q1mT4jrn9ra.FloorTypeName?.Trim(), StringComparison.OrdinalIgnoreCase) && string.Equals(m.LevelName?.Trim(), Q1mT4jrn9ra.LevelName?.Trim(), StringComparison.OrdinalIgnoreCase));
			}
			if (mapping == null)
			{
				List<FloorHatchMappingConfig> list = floorFilterLegendConfig_0.Mappings.Where((FloorHatchMappingConfig m) => string.Equals(m.FloorTypeName?.Trim(), Q1mT4jrn9ra.FloorTypeName?.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();
				int num = UtZEzVaX6G.Where((MQ3wrZTE1fd93OCPJBKo it) => string.Equals(it.FloorTypeName?.Trim(), Q1mT4jrn9ra.FloorTypeName?.Trim(), StringComparison.OrdinalIgnoreCase)).ToList().IndexOf(Q1mT4jrn9ra);
				if (num >= 0 && num < list.Count)
				{
					mapping = list[num];
				}
			}
			if (mapping == null)
			{
				continue;
			}
			if (!string.IsNullOrWhiteSpace(mapping.PatternName))
			{
				lcT4YeTEhHnG8ESoREv6 lcT4YeTEhHnG8ESoREv7 = Q1mT4jrn9ra.AvailablePatterns.FirstOrDefault((lcT4YeTEhHnG8ESoREv6 p) => string.Equals(p.Name?.Trim(), mapping.PatternName.Trim(), StringComparison.OrdinalIgnoreCase));
				if (lcT4YeTEhHnG8ESoREv7 == null)
				{
					lcT4YeTEhHnG8ESoREv7 = Q1mT4jrn9ra.AvailablePatterns.FirstOrDefault((lcT4YeTEhHnG8ESoREv6 p) => p.Name.IndexOf(mapping.PatternName.Trim(), StringComparison.OrdinalIgnoreCase) >= 0 || mapping.PatternName.Trim().IndexOf(p.Name.Trim(), StringComparison.OrdinalIgnoreCase) >= 0);
				}
				if (lcT4YeTEhHnG8ESoREv7 != null)
				{
					Q1mT4jrn9ra.SelectedPattern = lcT4YeTEhHnG8ESoREv7;
				}
			}
			if (!string.IsNullOrWhiteSpace(mapping.ColorName) || mapping.ColorR != 0 || mapping.ColorG != 0 || mapping.ColorB != 0)
			{
				ELJRIATEIgyucx7j6Vco eLJRIATEIgyucx7j6Vco = Q1mT4jrn9ra.AvailableColors.FirstOrDefault((ELJRIATEIgyucx7j6Vco c) => string.Equals(c.Name?.Trim(), mapping.ColorName?.Trim(), StringComparison.OrdinalIgnoreCase) || (c.E1HTEyvUaf3().Red == mapping.ColorR && c.E1HTEyvUaf3().Green == mapping.ColorG && c.E1HTEyvUaf3().Blue == mapping.ColorB));
				if (eLJRIATEIgyucx7j6Vco != null)
				{
					Q1mT4jrn9ra.SelectedColor = eLJRIATEIgyucx7j6Vco;
				}
				else if (mapping.ColorR != 0 || mapping.ColorG != 0 || mapping.ColorB != 0)
				{
					Autodesk.Revit.DB.Color color_ = new Autodesk.Revit.DB.Color(mapping.ColorR, mapping.ColorG, mapping.ColorB);
					ELJRIATEIgyucx7j6Vco eLJRIATEIgyucx7j6Vco2 = new ELJRIATEIgyucx7j6Vco((!string.IsNullOrWhiteSpace(mapping.ColorName)) ? mapping.ColorName : $"Custom ({mapping.ColorR},{mapping.ColorG},{mapping.ColorB})", color_);
					Q1mT4jrn9ra.AvailableColors.Add(eLJRIATEIgyucx7j6Vco2);
					Q1mT4jrn9ra.SelectedColor = eLJRIATEIgyucx7j6Vco2;
				}
			}
			Q1mT4jrn9ra.IsFilterEnabled = mapping.IsFilterEnabled;
			Q1mT4jrn9ra.CFlTEOUOHrM();
		}
		LXjEQ4SfhQ();
	}

	private FloorFilterLegendConfig Q03ET6opW1(string string_0)
	{
		FloorFilterLegendConfig floorFilterLegendConfig = new FloorFilterLegendConfig
		{
			Name = ((!string.IsNullOrWhiteSpace(string_0)) ? string_0.Trim() : "Default"),
			GroupIgnoreLevel = (((System.Windows.Controls.Primitives.ToggleButton)rbGroupTypeOffset).IsChecked == true),
			FilterNameTpl = (((System.Windows.Controls.TextBox)txtFilterNameTpl).Text ?? "{Type} - {Level} - {Offset}mm"),
			LegendNameTpl = (((System.Windows.Controls.TextBox)txtLegendNameTpl).Text ?? "Legend - Hatch Sàn"),
			ApplyActiveView = (((System.Windows.Controls.Primitives.ToggleButton)chkActiveView).IsChecked == true),
			ApplyToView = (((System.Windows.Controls.Primitives.ToggleButton)chkApplyToView).IsChecked == true),
			ApplyViewTemplate = (((System.Windows.Controls.Primitives.ToggleButton)chkViewTemplate).IsChecked == true),
			CreateLegend = (((System.Windows.Controls.Primitives.ToggleButton)chkCreateLegend).IsChecked == true)
		};
		k6252mTErj8Pguw28P6x obj = ((Selector)cbLegendTextTypes).SelectedItem as k6252mTErj8Pguw28P6x;
		object obj2;
		if (obj == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = obj.Name;
			if (obj2 != null)
			{
				goto IL_00eb;
			}
		}
		obj2 = "";
		goto IL_00eb;
		IL_0136:
		object obj3;
		floorFilterLegendConfig.SelectedViewTemplateName = (string)obj3;
		n79npfTEvdm6iqsOKEEi obj4 = ((Selector)cbLegendViews).SelectedItem as n79npfTEvdm6iqsOKEEi;
		object obj5;
		if (obj4 != null)
		{
			obj5 = obj4.Name;
			if (obj5 != null)
			{
				goto IL_0160;
			}
		}
		else
		{
			obj5 = null;
		}
		obj5 = "";
		goto IL_0160;
		IL_00eb:
		floorFilterLegendConfig.SelectedTextStyleName = (string)obj2;
		n79npfTEvdm6iqsOKEEi obj6 = ((Selector)cbViews).SelectedItem as n79npfTEvdm6iqsOKEEi;
		object obj7;
		if (obj6 != null)
		{
			obj7 = obj6.Name;
			if (obj7 != null)
			{
				goto IL_0112;
			}
		}
		else
		{
			obj7 = null;
		}
		obj7 = "";
		goto IL_0112;
		IL_0112:
		floorFilterLegendConfig.SelectedTargetViewName = (string)obj7;
		n79npfTEvdm6iqsOKEEi obj8 = ((Selector)cbViewTemplates).SelectedItem as n79npfTEvdm6iqsOKEEi;
		if (obj8 == null)
		{
			obj3 = null;
		}
		else
		{
			obj3 = obj8.Name;
			if (obj3 != null)
			{
				goto IL_0136;
			}
		}
		obj3 = "";
		goto IL_0136;
		IL_0160:
		floorFilterLegendConfig.SelectedLegendViewName = (string)obj5;
		FloorFilterLegendConfig floorFilterLegendConfig2 = floorFilterLegendConfig;
		double.TryParse(txtLegendBoxWidth.Text, out var result);
		floorFilterLegendConfig2.LegendBoxWidth = ((result <= 0.0) ? 150.0 : result);
		double.TryParse(txtLegendBoxHeight.Text, out var result2);
		floorFilterLegendConfig2.LegendBoxHeight = ((result2 <= 0.0) ? 50.0 : result2);
		double.TryParse(txtLegendBoxSpacing.Text, out var result3);
		floorFilterLegendConfig2.LegendBoxSpacing = ((result3 <= 0.0) ? 50.0 : result3);
		double.TryParse(txtLegendTextOffset.Text, out var result4);
		floorFilterLegendConfig2.LegendTextDistance = ((result4 <= 0.0) ? 20.0 : result4);
		int.TryParse(txtLegendScale.Text, out var result5);
		floorFilterLegendConfig2.LegendViewScale = ((result5 <= 0) ? 10 : result5);
		using IEnumerator<MQ3wrZTE1fd93OCPJBKo> enumerator = UtZEzVaX6G.GetEnumerator();
		FloorHatchMappingConfig floorHatchMappingConfig;
		object obj11;
		Autodesk.Revit.DB.Color color;
		MQ3wrZTE1fd93OCPJBKo current;
		List<FloorHatchMappingConfig> mappings;
		for (; enumerator.MoveNext(); floorHatchMappingConfig.ColorName = (string)obj11, floorHatchMappingConfig.ColorR = color.Red, floorHatchMappingConfig.ColorG = color.Green, floorHatchMappingConfig.ColorB = color.Blue, floorHatchMappingConfig.IsFilterEnabled = current.IsFilterEnabled, floorHatchMappingConfig.FilterName = current.FilterName, mappings.Add(floorHatchMappingConfig))
		{
			current = enumerator.Current;
			ELJRIATEIgyucx7j6Vco? selectedColor = current.SelectedColor;
			object obj9;
			if (selectedColor != null)
			{
				obj9 = selectedColor.E1HTEyvUaf3();
				if (obj9 != null)
				{
					goto IL_026b;
				}
			}
			else
			{
				obj9 = null;
			}
			obj9 = new Autodesk.Revit.DB.Color(0, 0, 0);
			goto IL_026b;
			IL_026b:
			color = (Autodesk.Revit.DB.Color)obj9;
			mappings = floorFilterLegendConfig2.Mappings;
			floorHatchMappingConfig = new FloorHatchMappingConfig
			{
				FloorTypeName = current.FloorTypeName,
				LevelName = current.LevelName,
				HeightOffsetMM = current.HeightOffsetMM
			};
			lcT4YeTEhHnG8ESoREv6? selectedPattern = current.SelectedPattern;
			object obj10;
			if (selectedPattern != null)
			{
				obj10 = selectedPattern.Name;
				if (obj10 != null)
				{
					goto IL_02b6;
				}
			}
			else
			{
				obj10 = null;
			}
			obj10 = "";
			goto IL_02b6;
			IL_02b6:
			floorHatchMappingConfig.PatternName = (string)obj10;
			ELJRIATEIgyucx7j6Vco? selectedColor2 = current.SelectedColor;
			if (selectedColor2 != null)
			{
				obj11 = selectedColor2.Name;
				if (obj11 != null)
				{
					continue;
				}
			}
			else
			{
				obj11 = null;
			}
			obj11 = "";
		}
		return floorFilterLegendConfig2;
	}

	private void NMYE3wL4dG(object sender, SelectionChangedEventArgs e)
	{
		if (!ShB4xiG2Iy)
		{
			string text = ((Selector)cbSavedConfigs).SelectedItem as string;
			if (!string.IsNullOrWhiteSpace(text))
			{
				FloorFilterLegendConfig floorFilterLegendConfig_ = FloorFilterLegendConfigStorage.eqfKdHTMFS(text);
				vlBEN7EmUK(floorFilterLegendConfig_);
			}
		}
	}

	private void MRTEZ9PtnF(object sender, RoutedEventArgs e)
	{
		try
		{
			((DataGrid)floorsDataGrid).CommitEdit(DataGridEditingUnit.Row, true);
			((DataGrid)floorsDataGrid).CommitEdit();
		}
		catch
		{
		}
		string text = ((System.Windows.Controls.ComboBox)cbSavedConfigs).Text;
		if (string.IsNullOrWhiteSpace(text))
		{
			text = (((Selector)cbSavedConfigs).SelectedItem as string) ?? "Default";
		}
		text = text.Trim();
		if (FloorFilterLegendConfigStorage.goWKpYRyhg(Q03ET6opW1(text)))
		{
			k0CEjsjVtA(text);
			TaskDialog.Show(Strings.Common_Dialog_Completed, "Đã lưu cấu hình '" + text + "' thành công.");
		}
		else
		{
			TaskDialog.Show(Strings.Common_Dialog_Error, "Không thể lưu cấu hình.");
		}
	}

	private void tMhEPI4U9B(object sender, RoutedEventArgs e)
	{
		string text = ((System.Windows.Controls.ComboBox)cbSavedConfigs).Text;
		if (string.IsNullOrWhiteSpace(text))
		{
			text = (((Selector)cbSavedConfigs).SelectedItem as string) ?? "Default";
		}
		text = text.Trim();
		FloorFilterLegendConfig floorFilterLegendConfig_ = FloorFilterLegendConfigStorage.eqfKdHTMFS(text);
		vlBEN7EmUK(floorFilterLegendConfig_);
		TaskDialog.Show(Strings.Common_Dialog_Completed, "Đã nạp lại cấu hình '" + text + "'.");
	}

	private void XtuER6nKLy(object sender, RoutedEventArgs e)
	{
		string text = ((System.Windows.Controls.ComboBox)cbSavedConfigs).Text;
		if (string.IsNullOrWhiteSpace(text))
		{
			text = (((Selector)cbSavedConfigs).SelectedItem as string) ?? "";
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			TaskDialog.Show(Strings.Common_Dialog_Notice, "Vui lòng chọn cấu hình muốn xóa.");
		}
		else if (new TaskDialog("Xác nhận xóa")
		{
			MainInstruction = "Bạn có chắc chắn muốn xóa cấu hình '" + text + "' không?",
			CommonButtons = (TaskDialogCommonButtons.Yes | TaskDialogCommonButtons.No),
			DefaultButton = TaskDialogResult.No
		}.Show() == TaskDialogResult.Yes)
		{
			FloorFilterLegendConfigStorage.klZKtc8jt6(text);
			k0CEjsjVtA("Default");
			FloorFilterLegendConfig floorFilterLegendConfig_ = FloorFilterLegendConfigStorage.eqfKdHTMFS("Default");
			vlBEN7EmUK(floorFilterLegendConfig_);
			TaskDialog.Show(Strings.Common_Dialog_Completed, "Đã xóa cấu hình '" + text + "'.");
		}
	}

	private void KIbEJhXeO0(object sender, RoutedEventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Filter = "JSON Files (*.json)|*.json|All Files (*.*)|*.*",
			Title = "Chọn file cấu hình JSON"
		};
		if (openFileDialog.ShowDialog() == true)
		{
			FloorFilterLegendConfig floorFilterLegendConfig = FloorFilterLegendConfigStorage.CgXEVvlkrc(openFileDialog.FileName);
			if (floorFilterLegendConfig == null)
			{
				TaskDialog.Show(Strings.Common_Dialog_Error, "Không thể đọc file cấu hình.");
				return;
			}
			k0CEjsjVtA(floorFilterLegendConfig.Name);
			vlBEN7EmUK(floorFilterLegendConfig);
			TaskDialog.Show(Strings.Common_Dialog_Completed, "Đã nhập cấu hình '" + floorFilterLegendConfig.Name + "' thành công.");
		}
	}

	private void kDgEDQnlw1(object sender, RoutedEventArgs e)
	{
		string text = ((System.Windows.Controls.ComboBox)cbSavedConfigs).Text;
		if (string.IsNullOrWhiteSpace(text))
		{
			text = (((Selector)cbSavedConfigs).SelectedItem as string) ?? "Default";
		}
		text = text.Trim();
		FloorFilterLegendConfig object_ = Q03ET6opW1(text);
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Filter = "JSON Files (*.json)|*.json|All Files (*.*)|*.*",
			FileName = text + ".json",
			Title = "Xuất cấu hình ra file JSON"
		};
		if (saveFileDialog.ShowDialog() == true)
		{
			if (FloorFilterLegendConfigStorage.lAoKzLV1ij(object_, saveFileDialog.FileName))
			{
				TaskDialog.Show(Strings.Common_Dialog_Completed, "Đã xuất cấu hình thành công ra:\n" + saveFileDialog.FileName);
			}
			else
			{
				TaskDialog.Show(Strings.Common_Dialog_Error, "Không thể xuất file cấu hình.");
			}
		}
	}

	private void DRpEbmVfci()
	{
		OiA4UKRbyp.Clear();
		riX4LxG4wm.Clear();
		foreach (FillPatternElement item in new FilteredElementCollector(v67EtUO4E6).OfClass(typeof(FillPatternElement)).Cast<FillPatternElement>().Where((FillPatternElement p) =>
		{
			FillPattern fillPattern = p.GetFillPattern();
			if (fillPattern == null)
			{
				return false;
			}
			return fillPattern.Target == FillPatternTarget.Drafting || fillPattern.Target == FillPatternTarget.Model;
		})
			.OrderBy((FillPatternElement p) => p.Name, StringComparer.CurrentCultureIgnoreCase))
		{
			lcT4YeTEhHnG8ESoREv6 lcT4YeTEhHnG8ESoREv7 = new lcT4YeTEhHnG8ESoREv6(item);
			OiA4UKRbyp.Add(lcT4YeTEhHnG8ESoREv7);
			if (lcT4YeTEhHnG8ESoREv7.Name.IndexOf("BS", StringComparison.CurrentCultureIgnoreCase) >= 0)
			{
				riX4LxG4wm.Add(lcT4YeTEhHnG8ESoREv7);
			}
		}
		if (OiA4UKRbyp.Count == 0)
		{
			TaskDialog.Show(Strings.Common_Dialog_Warning, "Không tìm thấy Fill Pattern nào trong dự án.");
		}
		Bq04CF9Mhf.Clear();
		Bq04CF9Mhf.AddRange(ELJRIATEIgyucx7j6Vco.dZJTESM6tbt());
	}

	private void IWQEvNHLmW()
	{
		UtZEzVaX6G.Clear();
		List<MQ3wrZTE1fd93OCPJBKo> list = (from floor_0 in (from Floor f in new FilteredElementCollector(v67EtUO4E6).OfClass(typeof(Floor)).OfCategory(BuiltInCategory.OST_Floors)
				where f?.IsValidObject ?? false
				select f).ToList()
			select MQ3wrZTE1fd93OCPJBKo.Create(v67EtUO4E6, floor_0, OiA4UKRbyp, Bq04CF9Mhf) into mq3wrZTE1fd93OCPJBKo_0
			where mq3wrZTE1fd93OCPJBKo_0 != null
			group mq3wrZTE1fd93OCPJBKo_0 by mq3wrZTE1fd93OCPJBKo_0.yJWTE7dqpKY(GroupIgnoreLevel) into g
			select g.First()).OrderBy((MQ3wrZTE1fd93OCPJBKo item) => item.FloorTypeName, StringComparer.CurrentCultureIgnoreCase).ThenBy((MQ3wrZTE1fd93OCPJBKo item) => item.LevelName, StringComparer.CurrentCultureIgnoreCase).ThenBy((MQ3wrZTE1fd93OCPJBKo item) => item.HeightOffsetMM)
			.ToList();
		dW0EB1TBXQ(list);
		foreach (MQ3wrZTE1fd93OCPJBKo item in list)
		{
			UtZEzVaX6G.Add(item);
		}
		LXjEQ4SfhQ();
		sqVExpeqo6();
	}

	private void dW0EB1TBXQ(IEnumerable<MQ3wrZTE1fd93OCPJBKo> ienumerable_0)
	{
		List<lcT4YeTEhHnG8ESoREv6> list = ((riX4LxG4wm.Count <= 0) ? OiA4UKRbyp : riX4LxG4wm);
		if (list.Count == 0)
		{
			return;
		}
		List<MQ3wrZTE1fd93OCPJBKo> list2 = ienumerable_0.ToList();
		if (list2.Count == 0)
		{
			return;
		}
		int num = list2.FirstOrDefault()?.AvailableColors.Count ?? 1;
		int num2 = list.Count * ((num == 0) ? 1 : num);
		int num3 = (from x in list2
			group x by x.FloorTypeName).Max((IGrouping<string, MQ3wrZTE1fd93OCPJBKo> g) => g.Count());
		if (num2 < num3)
		{
			TaskDialog.Show(Strings.Common_Dialog_Notice, $"Cảnh báo: Có loại sàn chứa tới {num3} biến thể cao độ, nhưng bạn chỉ cung cấp {num2} tổ hợp mẫu Hatch (Pattern + Color).\n\nMột số biến thể của cùng một loại sàn sẽ bị gán trùng mẫu Hatch. Hãy vẽ thêm mẫu Hatch đa dạng màu sắc/kiểu nét vào View Legend để đồng bộ đủ.");
		}
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		foreach (MQ3wrZTE1fd93OCPJBKo item in list2)
		{
			if (!dictionary.TryGetValue(item.FloorTypeName, out var value))
			{
				value = 0;
			}
			lcT4YeTEhHnG8ESoREv6 lcT4YeTEhHnG8ESoREv7 = list[value % list.Count];
			if (!item.AvailablePatterns.Contains(lcT4YeTEhHnG8ESoREv7))
			{
				if (item.AvailablePatterns.Count > 0)
				{
					item.SelectedPattern = item.AvailablePatterns[0];
				}
			}
			else
			{
				item.SelectedPattern = lcT4YeTEhHnG8ESoREv7;
			}
			if (item.AvailableColors.Count > 0)
			{
				int index = value / list.Count % item.AvailableColors.Count;
				item.SelectedColor = item.AvailableColors[index];
			}
			dictionary[item.FloorTypeName] = value + 1;
		}
	}

	private void zPKEGWP4n5(object sender, RoutedEventArgs e)
	{
		if (!(sender is CheckBox { DataContext: MQ3wrZTE1fd93OCPJBKo dataContext, IsChecked: var isChecked }))
		{
			return;
		}
		bool valueOrDefault = isChecked == true;
		List<MQ3wrZTE1fd93OCPJBKo> list = ((MultiSelector)floorsDataGrid).SelectedItems.Cast<MQ3wrZTE1fd93OCPJBKo>().ToList();
		if (!list.Contains(dataContext))
		{
			return;
		}
		foreach (MQ3wrZTE1fd93OCPJBKo item in list)
		{
			item.IsFilterEnabled = valueOrDefault;
		}
	}

	private void s6tEhOJMT4(object sender, RoutedEventArgs e)
	{
		if (!(((Selector)cbSourceLegendViews).SelectedItem is n79npfTEvdm6iqsOKEEi { View: var view }))
		{
			TaskDialog.Show(Strings.Common_Dialog_Notice, "Vui lòng chọn một View Legend chứa mẫu Hatch.");
			return;
		}
		List<FilledRegion> list = new FilteredElementCollector(v67EtUO4E6, view.Id).OfClass(typeof(FilledRegion)).Cast<FilledRegion>().ToList();
		if (list.Count == 0)
		{
			TaskDialog.Show(Strings.Common_Dialog_Notice, "Không tìm thấy FilledRegion nào trong View đã chọn.");
			return;
		}
		List<(ElementId, Autodesk.Revit.DB.Color)> list2 = new List<(ElementId, Autodesk.Revit.DB.Color)>();
		foreach (FilledRegion item3 in list)
		{
			if (!(v67EtUO4E6.GetElement(item3.GetTypeId()) is FilledRegionType filledRegionType))
			{
				continue;
			}
			Parameter parameter = filledRegionType.LookupParameter("Foreground Fill Pattern") ?? filledRegionType.LookupParameter("Mẫu tô tiền cảnh") ?? filledRegionType.LookupParameter("Fill Pattern");
			Parameter parameter2 = filledRegionType.LookupParameter("Foreground Pattern Color") ?? filledRegionType.LookupParameter("Mẫu tô tiền cảnh (Màu)") ?? filledRegionType.LookupParameter("Color") ?? filledRegionType.LookupParameter("Màu");
			object obj;
			if (parameter != null)
			{
				obj = parameter.AsElementId();
				if (obj != null)
				{
					goto IL_02c2;
				}
			}
			else
			{
				obj = null;
			}
			obj = ElementId.InvalidElementId;
			goto IL_02c2;
			IL_02c2:
			ElementId item = (ElementId)obj;
			Autodesk.Revit.DB.Color item2 = new Autodesk.Revit.DB.Color(0, 0, 0);
			if (parameter2 != null)
			{
				int num = parameter2.AsInteger();
				int num2 = num & 0xFF;
				int num3 = (num >> 8) & 0xFF;
				int num4 = (num >> 16) & 0xFF;
				item2 = new Autodesk.Revit.DB.Color((byte)num2, (byte)num3, (byte)num4);
			}
			list2.Add((item, item2));
		}
		if (list2.Count == 0)
		{
			return;
		}
		List<MQ3wrZTE1fd93OCPJBKo> list3 = UtZEzVaX6G.ToList();
		for (int i = 0; i < list3.Count; i++)
		{
			(ElementId, Autodesk.Revit.DB.Color) npJT4Pl6bdL = list2[i % list2.Count];
			lcT4YeTEhHnG8ESoREv6 lcT4YeTEhHnG8ESoREv7 = list3[i].AvailablePatterns.FirstOrDefault((lcT4YeTEhHnG8ESoREv6 p) => p.PatternId == npJT4Pl6bdL.Item1);
			if (lcT4YeTEhHnG8ESoREv7 != null)
			{
				list3[i].SelectedPattern = lcT4YeTEhHnG8ESoREv7;
			}
			ELJRIATEIgyucx7j6Vco eLJRIATEIgyucx7j6Vco = list3[i].AvailableColors.FirstOrDefault((ELJRIATEIgyucx7j6Vco c) => c.E1HTEyvUaf3().Red == npJT4Pl6bdL.Item2.Red && c.E1HTEyvUaf3().Green == npJT4Pl6bdL.Item2.Green && c.E1HTEyvUaf3().Blue == npJT4Pl6bdL.Item2.Blue);
			if (eLJRIATEIgyucx7j6Vco == null)
			{
				eLJRIATEIgyucx7j6Vco = new ELJRIATEIgyucx7j6Vco($"Tùy chỉnh ({npJT4Pl6bdL.Item2.Red},{npJT4Pl6bdL.Item2.Green},{npJT4Pl6bdL.Item2.Blue})", npJT4Pl6bdL.Item2);
				foreach (MQ3wrZTE1fd93OCPJBKo item4 in UtZEzVaX6G)
				{
					item4.AvailableColors.Add(eLJRIATEIgyucx7j6Vco);
				}
			}
			list3[i].SelectedColor = eLJRIATEIgyucx7j6Vco;
		}
		TaskDialog.Show(Strings.Common_Dialog_Completed, $"Đã đồng bộ {list2.Count} mẫu Hatch.");
	}

	private void CNMEwHjAE6()
	{
		Cg04VnN853.Clear();
		Ceh4nHeGGE.Clear();
		voH4snTBdX.Clear();
		List<View> source = (from View v in new FilteredElementCollector(v67EtUO4E6).OfClass(typeof(View))
			where !v.IsAssemblyView && v.ViewType != ViewType.Internal
			select v).ToList();
		foreach (View item in source.Where((View v) => !v.IsTemplate))
		{
			Cg04VnN853.Add(new n79npfTEvdm6iqsOKEEi(item));
		}
		foreach (View item2 in source.Where((View v) => v.IsTemplate))
		{
			Ceh4nHeGGE.Add(new n79npfTEvdm6iqsOKEEi(item2));
		}
		foreach (View item3 in source.Where((View v) => v.ViewType == ViewType.Legend || v.ViewType == ViewType.DraftingView))
		{
			voH4snTBdX.Add(new n79npfTEvdm6iqsOKEEi(item3));
		}
	}

	private void LXjEQ4SfhQ()
	{
		string string_ = ((System.Windows.Controls.TextBox)txtFilterNameTpl).Text ?? string.Empty;
		foreach (MQ3wrZTE1fd93OCPJBKo item in UtZEzVaX6G)
		{
			item.fxXTEq7cQE8(string_, GroupIgnoreLevel);
		}
		((Selector)cbSourceLegendViews).SelectedIndex = 0;
	}

	private void FTPE6ce1SI()
	{
		sPN4H5j9c5.Clear();
		foreach (TextNoteType item in from TextNoteType t in new FilteredElementCollector(v67EtUO4E6).OfClass(typeof(TextNoteType))
			orderby t.Name
			select t)
		{
			sPN4H5j9c5.Add(new k6252mTErj8Pguw28P6x(item));
		}
		if (sPN4H5j9c5.Any())
		{
			((Selector)cbLegendTextTypes).SelectedIndex = 0;
		}
	}

	private void DldErFf122()
	{
	}

	private void UWbEXXjBL7()
	{
		foreach (MQ3wrZTE1fd93OCPJBKo item in UtZEzVaX6G)
		{
			item.CFlTEOUOHrM();
		}
	}

	private void DEIE0AYOkY()
	{
		List<MQ3wrZTE1fd93OCPJBKo> list = UtZEzVaX6G.Where((MQ3wrZTE1fd93OCPJBKo i) => i.IsFilterEnabled).ToList();
		if (list.Count == 0)
		{
			TaskDialog.Show(Strings.Common_Dialog_Notice, "Vui lòng chọn ít nhất một dòng để tạo filter.");
			return;
		}
		string text = ((System.Windows.Controls.TextBox)txtFilterNameTpl).Text;
		if (!string.IsNullOrWhiteSpace(text))
		{
			List<View> list2 = w1hE5dMsgp();
			if (list2.Count != 0)
			{
				using (TransactionGroup transactionGroup = new TransactionGroup(v67EtUO4E6, "Floor Filters"))
				{
					transactionGroup.Start();
					try
					{
						List<qqih7iTKt56wPH2nETS0> ienumerable_ = qp0EfvRtT2(list, text);
						OKrEuU6R3P(ienumerable_, list2);
						transactionGroup.Assimilate();
						TaskDialog.Show(Strings.Common_Dialog_Completed, "Đã tạo filter và gán vào view thành công.");
						return;
					}
					catch (Exception ex)
					{
						transactionGroup.RollBack();
						TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
						return;
					}
				}
			}
			TaskDialog.Show(Strings.Common_Dialog_Notice, "Vui lòng chọn view hoặc template để áp dụng filter.");
		}
		else
		{
			TaskDialog.Show(Strings.Common_Dialog_Notice, "Quy cách đặt tên filter không được để trống.");
		}
	}

	private void mTEE2xIcIS()
	{
		List<MQ3wrZTE1fd93OCPJBKo> list = UtZEzVaX6G.Where((MQ3wrZTE1fd93OCPJBKo i) => i.IsFilterEnabled).ToList();
		if (list.Count != 0)
		{
			string text = ((System.Windows.Controls.TextBox)txtFilterNameTpl).Text;
			using TransactionGroup transactionGroup = new TransactionGroup(v67EtUO4E6, "Floor Legend");
			transactionGroup.Start();
			try
			{
				List<qqih7iTKt56wPH2nETS0> ienumerable_ = lOfEImn4Np(list, text);
				s6NE1PALNc(list, ienumerable_);
				transactionGroup.Assimilate();
				TaskDialog.Show(Strings.Common_Dialog_Completed, "Đã tạo View Legend thành công.");
				return;
			}
			catch (Exception ex)
			{
				transactionGroup.RollBack();
				TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
				return;
			}
		}
		TaskDialog.Show(Strings.Common_Dialog_Notice, "Vui lòng chọn ít nhất một dòng để tạo legend.");
	}

	private List<qqih7iTKt56wPH2nETS0> qp0EfvRtT2(IEnumerable<MQ3wrZTE1fd93OCPJBKo> ienumerable_0, string string_0)
	{
		List<qqih7iTKt56wPH2nETS0> list = new List<qqih7iTKt56wPH2nETS0>();
		List<ElementId> categories = new List<ElementId>
		{
			new ElementId(BuiltInCategory.OST_Floors)
		};
		Dictionary<string, ParameterFilterElement> dictionary = new FilteredElementCollector(v67EtUO4E6).OfClass(typeof(ParameterFilterElement)).Cast<ParameterFilterElement>().ToDictionary((ParameterFilterElement f) => f.Name, (ParameterFilterElement f) => f, StringComparer.CurrentCultureIgnoreCase);
		using Transaction transaction = new Transaction(v67EtUO4E6, "Create Floor Filters");
		transaction.Start();
		try
		{
			foreach (MQ3wrZTE1fd93OCPJBKo item in ienumerable_0)
			{
				item.fxXTEq7cQE8(string_0);
				string filterName = item.FilterName;
				if (!string.IsNullOrWhiteSpace(filterName))
				{
					IList<FilterRule> filterRules = Uy9EyWPf6p(item);
					bool isNew = false;
					ParameterFilterElement parameterFilterElement;
					if (!dictionary.TryGetValue(filterName, out var value))
					{
						parameterFilterElement = (dictionary[filterName] = ParameterFilterElement.Create(v67EtUO4E6, filterName, categories, new ElementParameterFilter(filterRules)));
						isNew = true;
					}
					else
					{
						parameterFilterElement = value;
						parameterFilterElement.SetElementFilter(new ElementParameterFilter(filterRules));
					}
					OverrideGraphicSettings overrides = yPJESFqeOQ(item);
					FilledRegionType filledRegionType = iZwE8x46nA(item);
					list.Add(new qqih7iTKt56wPH2nETS0
					{
						Filter = parameterFilterElement,
						Overrides = overrides,
						IsNew = isNew,
						Source = item,
						FilledRegionType = filledRegionType
					});
				}
			}
			transaction.Commit();
		}
		catch
		{
			if (transaction.HasStarted())
			{
				transaction.RollBack();
			}
			throw;
		}
		return list;
	}

	private List<qqih7iTKt56wPH2nETS0> lOfEImn4Np(IEnumerable<MQ3wrZTE1fd93OCPJBKo> ienumerable_0, string string_0)
	{
		List<qqih7iTKt56wPH2nETS0> list = new List<qqih7iTKt56wPH2nETS0>();
		using Transaction transaction = new Transaction(v67EtUO4E6, "Khởi tạo Hatch");
		transaction.Start();
		try
		{
			foreach (MQ3wrZTE1fd93OCPJBKo item in ienumerable_0)
			{
				if (!string.IsNullOrWhiteSpace(string_0))
				{
					item.fxXTEq7cQE8(string_0);
				}
				FilledRegionType filledRegionType = iZwE8x46nA(item);
				list.Add(new qqih7iTKt56wPH2nETS0
				{
					Source = item,
					FilledRegionType = filledRegionType,
					Overrides = yPJESFqeOQ(item)
				});
			}
			transaction.Commit();
		}
		catch
		{
			if (transaction.HasStarted())
			{
				transaction.RollBack();
			}
			throw;
		}
		return list;
	}

	private IList<FilterRule> Uy9EyWPf6p(MQ3wrZTE1fd93OCPJBKo mq3wrZTE1fd93OCPJBKo_0)
	{
		List<FilterRule> list = new List<FilterRule>();
		List<ElementId> categories = new List<ElementId>
		{
			new ElementId(BuiltInCategory.OST_Floors)
		};
		ICollection<ElementId> filterableParametersInCommon = ParameterFilterUtilities.GetFilterableParametersInCommon(v67EtUO4E6, categories);
		ElementId elementId = new ElementId(BuiltInParameter.ELEM_TYPE_PARAM);
		if (!filterableParametersInCommon.Contains(elementId))
		{
			ElementId elementId2 = new ElementId(BuiltInParameter.SYMBOL_NAME_PARAM);
			if (filterableParametersInCommon.Contains(elementId2))
			{
				FilterRule item = ParameterFilterRuleFactory.CreateEqualsRule(elementId2, mq3wrZTE1fd93OCPJBKo_0.FloorTypeName);
				list.Add(item);
			}
		}
		else
		{
			FilterElementIdRule item2 = new FilterElementIdRule(new ParameterValueProvider(elementId), new FilterNumericEquals(), mq3wrZTE1fd93OCPJBKo_0.FloorTypeId);
			list.Add(item2);
		}
		ElementId elementId3 = new ElementId(BuiltInParameter.LEVEL_PARAM);
		if (mq3wrZTE1fd93OCPJBKo_0.LevelId != ElementId.InvalidElementId && !GroupIgnoreLevel && filterableParametersInCommon.Contains(elementId3))
		{
			FilterElementIdRule item3 = new FilterElementIdRule(new ParameterValueProvider(elementId3), new FilterNumericEquals(), mq3wrZTE1fd93OCPJBKo_0.LevelId);
			list.Add(item3);
		}
		double heightOffsetFeet = mq3wrZTE1fd93OCPJBKo_0.HeightOffsetFeet;
		ElementId elementId4 = new ElementId(BuiltInParameter.FLOOR_HEIGHTABOVELEVEL_PARAM);
		if (Math.Abs(heightOffsetFeet) > 1E-06 && filterableParametersInCommon.Contains(elementId4))
		{
			FilterDoubleRule item4 = new FilterDoubleRule(new ParameterValueProvider(elementId4), epsilon: UnitUtils.ConvertToInternalUnits(1.0, UnitTypeId.Millimeters), evaluator: new FilterNumericEquals(), ruleValue: heightOffsetFeet);
			list.Add(item4);
		}
		return list;
	}

	private OverrideGraphicSettings yPJESFqeOQ(MQ3wrZTE1fd93OCPJBKo mq3wrZTE1fd93OCPJBKo_0)
	{
		OverrideGraphicSettings overrideGraphicSettings = new OverrideGraphicSettings();
		lcT4YeTEhHnG8ESoREv6? selectedPattern = mq3wrZTE1fd93OCPJBKo_0.SelectedPattern;
		object obj;
		if (selectedPattern != null)
		{
			obj = selectedPattern.PatternId;
			if (obj != null)
			{
				goto IL_001d;
			}
		}
		else
		{
			obj = null;
		}
		obj = ElementId.InvalidElementId;
		goto IL_001d;
		IL_0035:
		object obj2;
		Autodesk.Revit.DB.Color color = (Autodesk.Revit.DB.Color)obj2;
		ElementId elementId = DybEW6ERIr();
		overrideGraphicSettings.SetSurfaceForegroundPatternVisible(fillPatternVisible: true);
		ElementId elementId2;
		if (elementId2 != ElementId.InvalidElementId)
		{
			overrideGraphicSettings.SetSurfaceForegroundPatternId(elementId2);
		}
		overrideGraphicSettings.SetSurfaceForegroundPatternColor(color);
		overrideGraphicSettings.SetSurfaceBackgroundPatternVisible(fillPatternVisible: true);
		overrideGraphicSettings.SetSurfaceBackgroundPatternId(elementId);
		overrideGraphicSettings.SetSurfaceBackgroundPatternColor(new Autodesk.Revit.DB.Color(byte.MaxValue, byte.MaxValue, byte.MaxValue));
		overrideGraphicSettings.SetProjectionLineWeight(1);
		overrideGraphicSettings.SetCutForegroundPatternVisible(fillPatternVisible: true);
		if (elementId2 != ElementId.InvalidElementId)
		{
			overrideGraphicSettings.SetCutForegroundPatternId(elementId2);
		}
		overrideGraphicSettings.SetCutForegroundPatternColor(color);
		overrideGraphicSettings.SetCutBackgroundPatternVisible(fillPatternVisible: true);
		overrideGraphicSettings.SetCutBackgroundPatternId(elementId);
		overrideGraphicSettings.SetCutBackgroundPatternColor(new Autodesk.Revit.DB.Color(byte.MaxValue, byte.MaxValue, byte.MaxValue));
		overrideGraphicSettings.SetCutLineWeight(1);
		return overrideGraphicSettings;
		IL_001d:
		elementId2 = (ElementId)obj;
		ELJRIATEIgyucx7j6Vco? selectedColor = mq3wrZTE1fd93OCPJBKo_0.SelectedColor;
		if (selectedColor == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = selectedColor.E1HTEyvUaf3();
			if (obj2 != null)
			{
				goto IL_0035;
			}
		}
		obj2 = new Autodesk.Revit.DB.Color(0, 0, 0);
		goto IL_0035;
	}

	private ElementId DybEW6ERIr()
	{
		if (Hv44lBghwx != ElementId.InvalidElementId)
		{
			return Hv44lBghwx;
		}
		FillPatternElement fillPatternElement = new FilteredElementCollector(v67EtUO4E6).OfClass(typeof(FillPatternElement)).Cast<FillPatternElement>().FirstOrDefault((FillPatternElement p) => p.GetFillPattern()?.IsSolidFill ?? false);
		Hv44lBghwx = ((fillPatternElement != null) ? fillPatternElement.Id : ElementId.InvalidElementId);
		return Hv44lBghwx;
	}

	private FilledRegionType? iZwE8x46nA(MQ3wrZTE1fd93OCPJBKo mq3wrZTE1fd93OCPJBKo_0)
	{
		FilledRegionType filledRegionType = null;
		string lv2T4JxD1m8 = "FFL_" + mq3wrZTE1fd93OCPJBKo_0.FilterName;
		try
		{
			filledRegionType = new FilteredElementCollector(v67EtUO4E6).OfClass(typeof(FilledRegionType)).Cast<FilledRegionType>().FirstOrDefault((FilledRegionType t) => string.Equals(t.Name, lv2T4JxD1m8, StringComparison.CurrentCultureIgnoreCase));
		}
		catch
		{
			filledRegionType = null;
		}
		if (filledRegionType != null)
		{
			return filledRegionType;
		}
		FilledRegionType filledRegionType2 = Fpp4e6KtHu ?? new FilteredElementCollector(v67EtUO4E6).OfClass(typeof(FilledRegionType)).Cast<FilledRegionType>().FirstOrDefault();
		if (filledRegionType2 != null)
		{
			Fpp4e6KtHu = filledRegionType2;
			FilledRegionType filledRegionType3 = null;
			try
			{
				filledRegionType3 = filledRegionType2.Duplicate(lv2T4JxD1m8) as FilledRegionType;
			}
			catch
			{
				filledRegionType3 = null;
			}
			if (filledRegionType3 == null)
			{
				return filledRegionType2;
			}
			try
			{
				lcT4YeTEhHnG8ESoREv6? selectedPattern = mq3wrZTE1fd93OCPJBKo_0.SelectedPattern;
				object obj3;
				if (selectedPattern != null)
				{
					obj3 = selectedPattern.PatternId;
					if (obj3 != null)
					{
						goto IL_007c;
					}
				}
				else
				{
					obj3 = null;
				}
				obj3 = ElementId.InvalidElementId;
				goto IL_007c;
				IL_013c:
				Parameter parameter = filledRegionType3.LookupParameter("Background Pattern Color");
				if (parameter != null)
				{
					if (parameter != null)
					{
						goto IL_01ab;
					}
				}
				else
				{
					parameter = filledRegionType3.LookupParameter("Mẫu tô hậu cảnh (Màu)");
					if (parameter != null)
					{
						goto IL_01ab;
					}
				}
				goto end_IL_0065;
				IL_0100:
				Parameter parameter2;
				ElementId elementId;
				parameter2.Set(elementId);
				goto IL_0108;
				IL_0108:
				Autodesk.Revit.DB.Color color = mq3wrZTE1fd93OCPJBKo_0.SelectedColor?.E1HTEyvUaf3();
				int value;
				Parameter parameter3;
				if (color != null)
				{
					value = LD3Eq8sFac(color);
					parameter3 = filledRegionType3.LookupParameter("Foreground Pattern Color");
					if (parameter3 == null)
					{
						parameter3 = filledRegionType3.LookupParameter("Mẫu tô tiền cảnh (Màu)");
						if (parameter3 == null)
						{
							parameter3 = filledRegionType3.LookupParameter("Color");
							if (parameter3 == null)
							{
								parameter3 = filledRegionType3.LookupParameter("Màu");
								if (parameter3 == null)
								{
									goto IL_013c;
								}
								goto IL_0191;
							}
						}
					}
					if (parameter3 == null)
					{
						goto IL_013c;
					}
					goto IL_0191;
				}
				goto end_IL_0065;
				IL_007c:
				ElementId elementId2 = (ElementId)obj3;
				if (elementId2 != ElementId.InvalidElementId)
				{
					Parameter parameter4 = filledRegionType3.LookupParameter("Foreground Fill Pattern");
					if (parameter4 == null)
					{
						parameter4 = filledRegionType3.LookupParameter("Mẫu tô tiền cảnh");
						if (parameter4 == null)
						{
							parameter4 = filledRegionType3.LookupParameter("Fill Pattern");
							if (parameter4 == null)
							{
								goto IL_00c5;
							}
						}
						else if (parameter4 == null)
						{
							goto IL_00c5;
						}
					}
					else if (parameter4 == null)
					{
						goto IL_00c5;
					}
					parameter4.Set(elementId2);
				}
				goto IL_00c5;
				IL_00c5:
				elementId = DybEW6ERIr();
				if (elementId != ElementId.InvalidElementId)
				{
					parameter2 = filledRegionType3.LookupParameter("Background Fill Pattern");
					if (parameter2 == null)
					{
						parameter2 = filledRegionType3.LookupParameter("Mẫu tô hậu cảnh");
						if (parameter2 != null)
						{
							goto IL_0100;
						}
					}
					else if (parameter2 != null)
					{
						goto IL_0100;
					}
				}
				goto IL_0108;
				IL_0191:
				parameter3.Set(value);
				goto IL_013c;
				IL_01ab:
				parameter.Set(LD3Eq8sFac(new Autodesk.Revit.DB.Color(byte.MaxValue, byte.MaxValue, byte.MaxValue)));
				end_IL_0065:;
			}
			catch
			{
			}
			return filledRegionType3;
		}
		return null;
	}

	private List<View> w1hE5dMsgp()
	{
		List<View> list = new List<View>();
		if (((System.Windows.Controls.Primitives.ToggleButton)chkActiveView).IsChecked == true)
		{
			list.Add(rbTEpnwv0b.ActiveView);
		}
		if (((System.Windows.Controls.Primitives.ToggleButton)chkApplyToView).IsChecked == true && ((Selector)cbViews).SelectedItem is n79npfTEvdm6iqsOKEEi n79npfTEvdm6iqsOKEEi2)
		{
			list.Add(n79npfTEvdm6iqsOKEEi2.View);
		}
		if (((System.Windows.Controls.Primitives.ToggleButton)chkViewTemplate).IsChecked == true && ((Selector)cbViewTemplates).SelectedItem is n79npfTEvdm6iqsOKEEi n79npfTEvdm6iqsOKEEi3)
		{
			list.Add(n79npfTEvdm6iqsOKEEi3.View);
		}
		return list.Distinct().ToList();
	}

	private void OKrEuU6R3P(IEnumerable<qqih7iTKt56wPH2nETS0> ienumerable_0, IEnumerable<View> ienumerable_1)
	{
		List<qqih7iTKt56wPH2nETS0> list = ienumerable_0.ToList();
		if (list.Count == 0 || !ienumerable_1.Any())
		{
			return;
		}
		using Transaction transaction = new Transaction(v67EtUO4E6, "Áp dụng Filter cho View");
		transaction.Start();
		try
		{
			foreach (View item in ienumerable_1)
			{
				HashSet<ElementId> hashSet = item.GetFilters().ToHashSet();
				foreach (qqih7iTKt56wPH2nETS0 item2 in list)
				{
					ElementId id = item2.Filter.Id;
					if (!hashSet.Contains(id))
					{
						try
						{
							item.AddFilter(id);
						}
						catch
						{
						}
					}
					try
					{
						item.SetFilterOverrides(id, item2.Overrides);
						item.SetFilterVisibility(id, visibility: true);
					}
					catch
					{
					}
				}
			}
			transaction.Commit();
		}
		catch
		{
			if (transaction.HasStarted())
			{
				transaction.RollBack();
			}
			throw;
		}
	}

	private void s6NE1PALNc(IEnumerable<MQ3wrZTE1fd93OCPJBKo> ienumerable_0, IEnumerable<qqih7iTKt56wPH2nETS0> ienumerable_1)
	{
		if (((System.Windows.Controls.Primitives.ToggleButton)chkCreateLegend).IsChecked != true)
		{
			return;
		}
		View view = qHJE7Kw4ck();
		if (view != null)
		{
			using (Transaction transaction = new Transaction(v67EtUO4E6, "Tạo Legend Sàn"))
			{
				transaction.Start();
				try
				{
					List<qqih7iTKt56wPH2nETS0> list = ienumerable_1.Where((qqih7iTKt56wPH2nETS0 r) => r.FilledRegionType != null).OrderBy((qqih7iTKt56wPH2nETS0 r) => r.Source.FloorTypeName, StringComparer.CurrentCultureIgnoreCase).ThenBy((qqih7iTKt56wPH2nETS0 r) => r.Source.LevelName, StringComparer.CurrentCultureIgnoreCase)
						.ToList();
					if (list.Count == 0)
					{
						transaction.RollBack();
						TaskDialog.Show(Strings.Common_Dialog_Warning, "Không có dữ liệu phù hợp để tạo legend.");
						return;
					}
					if (view.Scale != 50)
					{
						double.TryParse(txtLegendScale.Text, out var result);
						if (result > 0.0 && view.Scale != (int)result)
						{
							view.Scale = (int)result;
						}
					}
					double.TryParse(txtLegendBoxWidth.Text, out var result2);
					double.TryParse(txtLegendBoxHeight.Text, out var result3);
					double.TryParse(txtLegendBoxSpacing.Text, out var result4);
					double.TryParse(txtLegendTextOffset.Text, out var result5);
					if (!(result2 > 0.0))
					{
						result2 = 150.0;
					}
					if (!(result3 > 0.0))
					{
						result3 = 50.0;
					}
					if (!(result4 > 0.0))
					{
						result4 = 50.0;
					}
					if (!(result5 > 0.0))
					{
						result5 = 20.0;
					}
					double num = UnitUtils.ConvertToInternalUnits(result2, UnitTypeId.Millimeters);
					double num2 = UnitUtils.ConvertToInternalUnits(result3, UnitTypeId.Millimeters);
					double num3 = UnitUtils.ConvertToInternalUnits(result4, UnitTypeId.Millimeters);
					double num4 = UnitUtils.ConvertToInternalUnits(result5, UnitTypeId.Millimeters);
					double num5 = 0.0;
					k6252mTErj8Pguw28P6x obj = ((Selector)cbLegendTextTypes).SelectedItem as k6252mTErj8Pguw28P6x;
					object obj2;
					if (obj != null)
					{
						obj2 = obj.Element;
						if (obj2 != null)
						{
							goto IL_0189;
						}
					}
					else
					{
						obj2 = null;
					}
					obj2 = new FilteredElementCollector(v67EtUO4E6).OfClass(typeof(TextNoteType)).Cast<TextNoteType>().FirstOrDefault();
					goto IL_0189;
					IL_0189:
					TextNoteType textNoteType = (TextNoteType)obj2;
					foreach (qqih7iTKt56wPH2nETS0 item in list)
					{
						if (item.FilledRegionType != null)
						{
							XYZ xYZ = new XYZ(0.0, 0.0 - num5, 0.0);
							XYZ xYZ2 = xYZ;
							XYZ xYZ3 = xYZ + new XYZ(num, 0.0, 0.0);
							XYZ xYZ4 = xYZ + new XYZ(num, num2, 0.0);
							XYZ xYZ5 = xYZ + new XYZ(0.0, num2, 0.0);
							CurveLoop curveLoop = new CurveLoop();
							curveLoop.Append(Line.CreateBound(xYZ2, xYZ3));
							curveLoop.Append(Line.CreateBound(xYZ3, xYZ4));
							curveLoop.Append(Line.CreateBound(xYZ4, xYZ5));
							curveLoop.Append(Line.CreateBound(xYZ5, xYZ2));
							List<CurveLoop> boundaries = new List<CurveLoop> { curveLoop };
							FilledRegion filledRegion = FilledRegion.Create(v67EtUO4E6, item.FilledRegionType.Id, view.Id, boundaries);
							if (filledRegion != null)
							{
								view.SetElementOverrides(filledRegion.Id, item.Overrides);
							}
							if (textNoteType != null)
							{
								XYZ position = xYZ + new XYZ(num + num4, num2 / 2.0, 0.0);
								string text = item.Source.FilterName ?? "";
								TextNoteOptions options = new TextNoteOptions(textNoteType.Id)
								{
									HorizontalAlignment = HorizontalTextAlignment.Left,
									VerticalAlignment = VerticalTextAlignment.Middle
								};
								TextNote.Create(v67EtUO4E6, view.Id, position, text, options);
							}
							num5 += num2 + num3;
						}
					}
					transaction.Commit();
					TaskDialog.Show(Strings.Common_Dialog_Completed, "Đã tạo legend tại view '" + view.Name + "'.");
					return;
				}
				catch
				{
					if (transaction.HasStarted())
					{
						transaction.RollBack();
					}
					throw;
				}
			}
		}
		TaskDialog.Show(Strings.Common_Dialog_Warning, "Không thể tạo hoặc tìm thấy view legend.");
	}

	private View? qHJE7Kw4ck()
	{
		if (!(((Selector)cbLegendViews).SelectedItem is n79npfTEvdm6iqsOKEEi n79npfTEvdm6iqsOKEEi2))
		{
			string string_ = ((System.Windows.Controls.TextBox)txtLegendNameTpl).Text ?? "Legend";
			string wN4T4bJgltu = kdnEO7yJ1v(string_);
			n79npfTEvdm6iqsOKEEi n79npfTEvdm6iqsOKEEi3 = voH4snTBdX.FirstOrDefault((n79npfTEvdm6iqsOKEEi v) => string.Equals(v.Name, wN4T4bJgltu, StringComparison.CurrentCultureIgnoreCase));
			if (n79npfTEvdm6iqsOKEEi3 != null)
			{
				return n79npfTEvdm6iqsOKEEi3.View;
			}
			ViewFamilyType viewFamilyType = new FilteredElementCollector(v67EtUO4E6).OfClass(typeof(ViewFamilyType)).Cast<ViewFamilyType>().FirstOrDefault((ViewFamilyType t) => t.ViewFamily == ViewFamily.Drafting);
			if (viewFamilyType != null)
			{
				ViewDrafting viewDrafting = null;
				using (Transaction transaction = new Transaction(v67EtUO4E6, "Create Legend View"))
				{
					transaction.Start();
					viewDrafting = ViewDrafting.Create(v67EtUO4E6, viewFamilyType.Id);
					if (viewDrafting != null)
					{
						viewDrafting.Name = wN4T4bJgltu;
						viewDrafting.Scale = 20;
					}
					transaction.Commit();
				}
				if (viewDrafting != null)
				{
					n79npfTEvdm6iqsOKEEi n79npfTEvdm6iqsOKEEi4 = new n79npfTEvdm6iqsOKEEi(viewDrafting);
					voH4snTBdX.Add(n79npfTEvdm6iqsOKEEi4);
					((Selector)cbLegendViews).SelectedItem = n79npfTEvdm6iqsOKEEi4;
				}
				return viewDrafting;
			}
			return null;
		}
		return n79npfTEvdm6iqsOKEEi2.View;
	}

	private string kdnEO7yJ1v(string string_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return "Legend";
		}
		MQ3wrZTE1fd93OCPJBKo mQ3wrZTE1fd93OCPJBKo = UtZEzVaX6G.FirstOrDefault();
		if (mQ3wrZTE1fd93OCPJBKo != null)
		{
			return string_0.Replace("{Type}", mQ3wrZTE1fd93OCPJBKo.FloorTypeName).Replace("{Level}", mQ3wrZTE1fd93OCPJBKo.LevelName).Replace("{Offset}", mQ3wrZTE1fd93OCPJBKo.HeightOffsetMM.ToString("F0", CultureInfo.CurrentCulture));
		}
		return string_0;
	}

	private int LD3Eq8sFac(Autodesk.Revit.DB.Color color_0)
	{
		return color_0.Red + (color_0.Green << 8) + (color_0.Blue << 16);
	}


	[CompilerGenerated]
	private void sO4EgKq3SV(object sender, TextChangedEventArgs e)
	{
		LXjEQ4SfhQ();
	}

	[CompilerGenerated]
	private void SpPEaNl0YT(object sender, TextChangedEventArgs e)
	{
		DldErFf122();
	}

	[CompilerGenerated]
	private void wL0EK9Upkj(object sender, RoutedEventArgs e)
	{
		UWbEXXjBL7();
	}

	[CompilerGenerated]
	private void uYXEE6gcWI(object sender, RoutedEventArgs e)
	{
		kSs4NGySUt.Action = (UIApplication uiapplication_1) =>
		{
			DEIE0AYOkY();
		};
		ToB4juuJKc.Raise();
	}

	[CompilerGenerated]
	private void ogoE4oBJto(UIApplication uiapplication_1)
	{
		DEIE0AYOkY();
	}

	[CompilerGenerated]
	private void o1qEoKlUSc(object sender, RoutedEventArgs e)
	{
		kSs4NGySUt.Action = (UIApplication uiapplication_1) =>
		{
			mTEE2xIcIS();
		};
		ToB4juuJKc.Raise();
	}

	[CompilerGenerated]
	private void aKhEkfPkw5(UIApplication uiapplication_1)
	{
		mTEE2xIcIS();
	}

	[CompilerGenerated]
	private void ThUEAui47n(object sender, RoutedEventArgs e)
	{
		Close();
	}

	[CompilerGenerated]
	private MQ3wrZTE1fd93OCPJBKo enJEF3Pcev(Floor floor_0)
	{
		return MQ3wrZTE1fd93OCPJBKo.Create(v67EtUO4E6, floor_0, OiA4UKRbyp, Bq04CF9Mhf);
	}

	[CompilerGenerated]
	private string EMqEYG2IBO(MQ3wrZTE1fd93OCPJBKo mq3wrZTE1fd93OCPJBKo_0)
	{
		return mq3wrZTE1fd93OCPJBKo_0.yJWTE7dqpKY(GroupIgnoreLevel);
	}

	internal static bool dNLOh5hqhD0iYtN4NqRS()
	{
		return rxsiqkhqGatNbfJludEi == null;
	}
}
