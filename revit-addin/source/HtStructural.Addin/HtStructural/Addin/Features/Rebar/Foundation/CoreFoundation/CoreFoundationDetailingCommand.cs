using ArgumentNullException = System.ArgumentNullException;
using OperationCanceledException = System.OperationCanceledException;
using Group = System.Text.RegularExpressions.Group;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Rebar.Foundation.Main;
using HtStructural.Addin.Models;
using HtStructural.Addin.Features.Rebar.Slab.StairDetailing;
using HtStructural.Addin.Features.Modeling.SteelConnection;
using HtStructural.Addin.Features.Setup.Management;

namespace HtStructural.Addin.Features.Rebar.Foundation.CoreFoundation;

using Parameter = Autodesk.Revit.DB.Parameter;
using Rebar = Autodesk.Revit.DB.Structure.Rebar;
using Wall = Autodesk.Revit.DB.Wall;

[RibbonCommandAttribute(Name = "CoreFoundationDetailing", Text = "Móng Đài Cọc", Tooltip = "Bố trí thép móng đài cọc, móng bè và móng lõi thang giật cấp với preview 2D và 3D", Panel = "Rebar", Order = 50)]
[Transaction(TransactionMode.Manual)]
public class CoreFoundationDetailingCommand : IExternalCommand
{
	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static EventHandler _003C_003E9__0_0;

		public static Func<FoundationItemModel, string> _003C_003E9__3_0;

		public static Func<List<ValueTuple<double, double>>, double> _003C_003E9__5_0;

		public static Func<FoundationSolidInfo, double> _003C_003E9__9_5;

		public static Func<FoundationSolidInfo, double> _003C_003E9__9_11;

		public static Func<ValueTuple<double, double>, ValueTuple<double, double>> _003C_003E9__9_13;

		public static Func<ValueTuple<double, double>, double> _003C_003E9__9_7;

		public static Func<ValueTuple<double, double>, double> _003C_003E9__9_8;

		public static Func<ValueTuple<double, double>, double> _003C_003E9__9_9;

		public static Func<ValueTuple<double, double>, double> _003C_003E9__9_10;

		public static Func<FoundationPileInfo, double> _003C_003E9__9_1;

		public static Func<FoundationPileInfo, double> _003C_003E9__9_2;

		public static Func<FoundationColumnNeck, bool> _003C_003E9__9_3;

		public static Func<ValueTuple<double, double>, bool> _003C_003E9__13_3;

		public static Func<Line, bool> _003C_003E9__14_6;

		public static Func<Curve, bool> _003C_003E9__14_7;

		public static Func<Line, bool> _003C_003E9__14_8;

		public static Func<Line, double> _003C_003E9__14_9;

		public static Func<ValueTuple<double, double>, double> _003C_003E9__14_0;

		public static Func<ValueTuple<double, double>, double> _003C_003E9__14_1;

		public static Func<double, double> _003C_003E9__14_4;

		public static Func<IGrouping<double, double>, int> _003C_003E9__14_5;

		private static _003C_003Ec Ip8dwKXoWJALmxP7XYiq;

		static _003C_003Ec()
		{
			_003C_003E9 = new _003C_003Ec();
		}

		internal void _003CExecute_003Eb__0_0(object? sender, EventArgs e)
		{
			FoundationPerfLogger.Mark("Window ContentRendered (hien thi xong)");
		}

		internal string _003CGroupFoundations_003Eb__3_0(FoundationItemModel f)
		{
			return f.Mark;
		}

		internal double _003CExtractBoundaryVertices_003Eb__5_0(List<ValueTuple<double, double>> x)
		{
			return Math.Abs(FoundationSolidAutoDetector.hdjimXXrvZc((System.Collections.Generic.IList<ValueTuple<double, double>>)x));
		}

		internal double _003CPopulateSingleFoundationShopContext_003Eb__9_5(FoundationSolidInfo c)
		{
			return c.LengthMm * c.WidthMm;
		}

		internal double _003CPopulateSingleFoundationShopContext_003Eb__9_11(FoundationSolidInfo c)
		{
			return c.VolumeFt3;
		}

		internal ValueTuple<double, double> _003CPopulateSingleFoundationShopContext_003Eb__9_13(ValueTuple<double, double> pt)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			return new ValueTuple<double, double>(Math.Round(pt.Item1, 0), Math.Round(pt.Item2, 0));
		}

		internal double _003CPopulateSingleFoundationShopContext_003Eb__9_7(ValueTuple<double, double> pt)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			return pt.Item1;
		}

		internal double _003CPopulateSingleFoundationShopContext_003Eb__9_8(ValueTuple<double, double> pt)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			return pt.Item1;
		}

		internal double _003CPopulateSingleFoundationShopContext_003Eb__9_9(ValueTuple<double, double> pt)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			return pt.Item2;
		}

		internal double _003CPopulateSingleFoundationShopContext_003Eb__9_10(ValueTuple<double, double> pt)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			return pt.Item2;
		}

		internal double _003CPopulateSingleFoundationShopContext_003Eb__9_1(FoundationPileInfo p)
		{
			return Math.Round(p.CenterYMm / 50.0);
		}

		internal double _003CPopulateSingleFoundationShopContext_003Eb__9_2(FoundationPileInfo p)
		{
			return p.CenterXMm;
		}

		internal bool _003CPopulateSingleFoundationShopContext_003Eb__9_3(FoundationColumnNeck c)
		{
			return !c.IsWall;
		}

		internal bool _003CClipOutlineToRect_003Eb__13_3(ValueTuple<double, double> p)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			if (double.IsNaN(p.Item1) || double.IsNaN(p.Item2) || double.IsInfinity(p.Item1))
			{
				return false;
			}
			return !double.IsInfinity(p.Item2);
		}

		internal bool _003CTryReadColumnRebarFromModel_003Eb__14_6(Line l)
		{
			if (Math.Abs(l.Direction.Z) <= 0.95)
			{
				return false;
			}
			return l.Length * 304.8 > 300.0;
		}

		internal bool _003CTryReadColumnRebarFromModel_003Eb__14_7(Curve c)
		{
			return Math.Abs(c.GetEndPoint(0).Z - c.GetEndPoint(1).Z) < 0.01;
		}

		internal bool _003CTryReadColumnRebarFromModel_003Eb__14_8(Line l)
		{
			return Math.Abs(l.Direction.Z) > 0.95;
		}

		internal double _003CTryReadColumnRebarFromModel_003Eb__14_9(Line l)
		{
			return l.Length;
		}

		internal double _003CTryReadColumnRebarFromModel_003Eb__14_0(ValueTuple<double, double> q)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			return q.Item1;
		}

		internal double _003CTryReadColumnRebarFromModel_003Eb__14_1(ValueTuple<double, double> q)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			return q.Item2;
		}

		internal double _003CTryReadColumnRebarFromModel_003Eb__14_4(double v)
		{
			return Math.Round(v);
		}

		internal int _003CTryReadColumnRebarFromModel_003Eb__14_5(IGrouping<double, double> g)
		{
			return Enumerable.Count<double>((System.Collections.Generic.IEnumerable<double>)g);
		}

		internal static bool mk4PTPXo8xPtl2eZ1gOQ()
		{
			return Ip8dwKXoWJALmxP7XYiq == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass10_0
	{
		public double x4QZdujiJI6;

		public double qkQZd1M5Ol6;

		internal static _003C_003Ec__DisplayClass10_0 gIogR3XouUqHanF4VaiY;

		internal ValueTuple<double, double> T0kZd5UxMym(ValueTuple<double, double> p)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			return new ValueTuple<double, double>(Math.Round(p.Item1 + x4QZdujiJI6, 1), Math.Round(p.Item2 + qkQZd1M5Ol6, 1));
		}

		internal static bool uKccHjXo1grBmf4uJPCP()
		{
			return gIogR3XouUqHanF4VaiY == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass11_0
	{
		public string AGxZdqbmiuQ;

		public string Ks9Zdg16Ey7;

		internal static _003C_003Ec__DisplayClass11_0 Noj267XoO7fDukAFBFfA;

		internal bool tvAZd7c9wtS(string k)
		{
			if (AGxZdqbmiuQ.Contains(k))
			{
				return true;
			}
			return Ks9Zdg16Ey7.Contains(k);
		}

		internal bool PmyZdOZoNeg(string k)
		{
			if (!AGxZdqbmiuQ.Contains(k))
			{
				return Ks9Zdg16Ey7.Contains(k);
			}
			return true;
		}

		internal static bool xDS8jaXoqtjWoKmRYXyb()
		{
			return Noj267XoO7fDukAFBFfA == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass12_0
	{
		public double CA9Zd44v05H;

		public double wOTZdoU76Fp;

		public Element zfYZdkud1IP;

		public double TaJZdALGysu;

		public double PrfZdFTmNOS;

		internal static _003C_003Ec__DisplayClass12_0 pCKfEcXoaYNFCgvOeTId;

		internal ValueTuple<double, double> ytbZdahFu7n(ValueTuple<double, double> p)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			return new ValueTuple<double, double>(Math.Round(p.Item1 + CA9Zd44v05H, 1), Math.Round(p.Item2 + wOTZdoU76Fp, 1));
		}

		internal bool zAgZdKIjohr(FoundationColumnNeck c)
		{
			return c.ElementId == zfYZdkud1IP.Id;
		}

		internal bool z81ZdEocJ3f(FoundationColumnNeck c)
		{
			if (Math.Abs(c.CenterXMm - TaJZdALGysu) >= 50.0)
			{
				return false;
			}
			return Math.Abs(c.CenterYMm - PrfZdFTmNOS) < 50.0;
		}

		internal static bool GH0fsyXoKSeV8tig7QEd()
		{
			return pCKfEcXoaYNFCgvOeTId == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass13_0
	{
		public double NAwZpH5yJQ4;

		public double xPEZpUFIUc0;

		public double gUHZpLBfqgI;

		public double JmHZpCYWr2F;

		internal static _003C_003Ec__DisplayClass13_0 KLrmHvXo4WC9kwhKlpNd;

		internal bool yGgZdYrkEgo(ValueTuple<double, double> p)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			return p.Item1 >= NAwZpH5yJQ4 - 1E-06;
		}

		internal ValueTuple<double, double> L1SZddRfqDw(ValueTuple<double, double> a, ValueTuple<double, double> b)
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return zxLUP8d2R9K(NAwZpH5yJQ4, a, b);
		}

		internal bool htmZdpR35Er(ValueTuple<double, double> p)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			return p.Item1 <= xPEZpUFIUc0 + 1E-06;
		}

		internal ValueTuple<double, double> HogZdtT3gUF(ValueTuple<double, double> a, ValueTuple<double, double> b)
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return zxLUP8d2R9K(xPEZpUFIUc0, a, b);
		}

		internal bool rJtZdz0hqFx(ValueTuple<double, double> p)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			return p.Item2 >= gUHZpLBfqgI - 1E-06;
		}

		internal ValueTuple<double, double> hN2ZpV4Jpij(ValueTuple<double, double> a, ValueTuple<double, double> b)
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return XCGUP5QajKj(gUHZpLBfqgI, a, b);
		}

		internal bool LBhZpnMRwLO(ValueTuple<double, double> p)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			return p.Item2 <= JmHZpCYWr2F + 1E-06;
		}

		internal ValueTuple<double, double> z1pZps43SqB(ValueTuple<double, double> a, ValueTuple<double, double> b)
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return XCGUP5QajKj(JmHZpCYWr2F, a, b);
		}

		internal static bool PIXUhCXooJbP5CuWTyZx()
		{
			return KLrmHvXo4WC9kwhKlpNd == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass14_0
	{
		public double K02ZplDw0Qt;

		public double J59ZpMfFnwv;

		private static _003C_003Ec__DisplayClass14_0 NC1B1vXoAlAm2C3BQYCi;

		internal bool GYgZpiAV3UJ(ValueTuple<double, double> q)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			return Math.Abs(q.Item2 - K02ZplDw0Qt) < 15.0;
		}

		internal bool f0WZpeKsP9I(ValueTuple<double, double> q)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			return Math.Abs(q.Item1 - J59ZpMfFnwv) < 15.0;
		}

		internal static bool Yfq33lXoFM0TLq9AhYf2()
		{
			return NC1B1vXoAlAm2C3BQYCi == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass14_1
	{
		public double x94ZpxRb1jj;

		public double wlnZpmviMaL;

		internal static _003C_003Ec__DisplayClass14_1 Y7XahFXodKv5FQTkwxS8;

		internal bool GdtZp9gHmJt(ValueTuple<double, double> q)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			if (Math.Abs(q.Item1 - x94ZpxRb1jj) >= 8.0)
			{
				return false;
			}
			return Math.Abs(q.Item2 - wlnZpmviMaL) < 8.0;
		}

		internal static bool rqhT0XXopDsCau14fgqK()
		{
			return Y7XahFXodKv5FQTkwxS8 == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass17_0
	{
		public bool phsZpNS4QMI;

		public double TZhZpcdNONC;

		internal static _003C_003Ec__DisplayClass17_0 h3o8tpXozVavw7eOTvl6;

		internal bool JyZZpj3p8iw(FoundationBeamCrossing b)
		{
			if (b.IsAlongX != phsZpNS4QMI)
			{
				return false;
			}
			return Math.Abs(b.CenterCoordMm - TZhZpcdNONC) < 60.0;
		}

		internal static bool h3rcUfXkVKiwLfNmnHbM()
		{
			return h3o8tpXozVavw7eOTvl6 == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass9_0
	{
		public FoundationItemModel IrqZp3P0OcK;

		internal static _003C_003Ec__DisplayClass9_0 xdu570XksRr6OS0nwMXk;

		internal void tveZpTItdSf(FoundationPileInfo pile)
		{
			_003C_003Ec__DisplayClass9_4 _003C_003Ec__DisplayClass9_ = new _003C_003Ec__DisplayClass9_4
			{
				aJKZpwDblag = pile
			};
			if (_003C_003Ec__DisplayClass9_.aJKZpwDblag != null && !Enumerable.Any<FoundationPileInfo>((System.Collections.Generic.IEnumerable<FoundationPileInfo>)IrqZp3P0OcK.DetectedPiles, (Func<FoundationPileInfo, bool>)_003C_003Ec__DisplayClass9_.SBDZphvO0QZ))
			{
				IrqZp3P0OcK.DetectedPiles.Add(_003C_003Ec__DisplayClass9_.aJKZpwDblag);
			}
		}

		internal static bool R3XT3TXkH3jKRrYTW3VT()
		{
			return xdu570XksRr6OS0nwMXk == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass9_1
	{
		public double x7iZpPwdqhw;

		public _003C_003Ec__DisplayClass9_0 I0lZpRl3QeN;

		internal static _003C_003Ec__DisplayClass9_1 giVpksXkLTXpoE1e15Du;

		internal bool zaRZpZtKb97(FoundationSolidInfo c)
		{
			if (c.Index == I0lZpRl3QeN.IrqZp3P0OcK.SelectedSolidIndex)
			{
				return false;
			}
			if (c.Role == FoundationSolidRole.LeanConcrete)
			{
				return true;
			}
			if (!(c.ThicknessMm <= 260.0) || !(Math.Abs(c.MaxZ - x7iZpPwdqhw) <= 0.2) || !(c.LengthMm >= I0lZpRl3QeN.IrqZp3P0OcK.Length * 0.85))
			{
				return false;
			}
			return c.WidthMm >= I0lZpRl3QeN.IrqZp3P0OcK.Width * 0.85;
		}

		internal static bool MiiZaUXkC8p81xKhV3xL()
		{
			return giVpksXkLTXpoE1e15Du == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass9_2
	{
		public double tSDZpDftbfw;

		public double LcDZpbXF9QT;

		internal static _003C_003Ec__DisplayClass9_2 QsPhcWXkeL2f9ErWrIoq;

		internal ValueTuple<double, double> W4uZpJ5ZKhE(ValueTuple<double, double> p)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			return new ValueTuple<double, double>(Math.Round(p.Item1 + tSDZpDftbfw, 0), Math.Round(p.Item2 + LcDZpbXF9QT, 0));
		}

		internal static bool PVUdy3XklpmvoeWMuSoC()
		{
			return QsPhcWXkeL2f9ErWrIoq == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass9_3
	{
		public double q01ZpBY1D30;

		public double NHjZpG8YIHD;

		internal static _003C_003Ec__DisplayClass9_3 d1S95CXk91fQITc04rgF;

		internal ValueTuple<double, double> IJ4ZpvVnNGG(ValueTuple<double, double> pt)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			return new ValueTuple<double, double>(Math.Round(pt.Item1 + q01ZpBY1D30, 0), Math.Round(pt.Item2 + NHjZpG8YIHD, 0));
		}

		internal static bool v5yOkmXkxIiMRGU1rQKn()
		{
			return d1S95CXk91fQITc04rgF == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass9_4
	{
		public FoundationPileInfo aJKZpwDblag;

		private static _003C_003Ec__DisplayClass9_4 Xx6XCFXkjsJ37FbtCMR4;

		internal bool SBDZphvO0QZ(FoundationPileInfo p)
		{
			if (Math.Abs(p.CenterXMm - aJKZpwDblag.CenterXMm) >= 60.0)
			{
				return false;
			}
			return Math.Abs(p.CenterYMm - aJKZpwDblag.CenterYMm) < 60.0;
		}

		internal static bool QTvp7qXkNWCUdIke9hVu()
		{
			return Xx6XCFXkjsJ37FbtCMR4 == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass9_5
	{
		public double Sw6Zp60QLck;

		public double BmEZprbb9gj;

		private static _003C_003Ec__DisplayClass9_5 JZbGMrXkTP5Rp7wvvC46;

		internal ValueTuple<double, double> Pf0ZpQiTSpT(ValueTuple<double, double> p)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			return new ValueTuple<double, double>(Math.Round(p.Item1 + Sw6Zp60QLck, 1), Math.Round(p.Item2 + BmEZprbb9gj, 1));
		}

		internal static bool SQAdoHXk36U4KkZdRDAD()
		{
			return JZbGMrXkTP5Rp7wvvC46 == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass9_6
	{
		public double jjTZp0yOYwx;

		public double YVdZp2S9de3;

		private static _003C_003Ec__DisplayClass9_6 ok3UsnXkP7nqMYngEILp;

		internal ValueTuple<double, double> MYxZpXBjDvX(ValueTuple<double, double> p)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			return new ValueTuple<double, double>(Math.Round(p.Item1 + jjTZp0yOYwx, 1), Math.Round(p.Item2 + YVdZp2S9de3, 1));
		}

		internal static bool TdRTTLXkRoLRIfQ2opMZ()
		{
			return ok3UsnXkP7nqMYngEILp == null;
		}
	}

	internal static object U4cXtLwPwCtUtO6uDOS4;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Expected O, but got Unknown
		UIApplication application = externalCommandData_0.Application;
		UIDocument activeUIDocument = application.ActiveUIDocument;
		Document document = activeUIDocument.Document;
		try
		{
			if (LicenseGuard.BjWnYDo19to(bool_1: true, bool_2: false, out var string_1))
			{
				activeUIDocument.RefreshActiveView();
				CoreFoundationFoundationSelectionFilter coreFoundationFoundationSelectionFilter = new CoreFoundationFoundationSelectionFilter();
				List<Reference> val = new List<Reference>();
				System.Collections.Generic.ICollection<ElementId> elementIds = activeUIDocument.Selection.GetElementIds();
				if (elementIds != null && elementIds.Count > 0)
				{
					System.Collections.Generic.IEnumerator<ElementId> enumerator = ((System.Collections.Generic.IEnumerable<ElementId>)elementIds).GetEnumerator();
					try
					{
						while (((System.Collections.IEnumerator)enumerator).MoveNext())
						{
							ElementId current = enumerator.Current;
							Element element = document.GetElement(current);
							if (element != null && coreFoundationFoundationSelectionFilter.AllowElement(element))
							{
								val.Add(new Reference(element));
							}
						}
					}
					finally
					{
						((System.IDisposable)enumerator)?.Dispose();
					}
				}
				List<Reference> val2;
				if (val.Count <= 0)
				{
					try
					{
						SelectionPromptBanner.Show("CHON MONG DAI COC", "Chon cac dai mong be tong cot thep can bo tri thep...", "Nhan Finish hoac ESC de xac nhan");
						val2 = Enumerable.ToList<Reference>((System.Collections.Generic.IEnumerable<Reference>)activeUIDocument.Selection.PickObjects(ObjectType.Element, coreFoundationFoundationSelectionFilter, "Chọn các móng (móng đài cọc, móng bè hoặc móng lõi thang giật cấp)"));
					}
					catch (OperationCanceledException)
					{
						return Result.Cancelled;
					}
					finally
					{
						SelectionPromptBanner.kgo9bEPQU1();
					}
				}
				else
				{
					val2 = val;
				}
				if (val2 != null && val2.Count != 0)
				{
					FoundationPerfLogger.oSssXAIrF8Y($"Mo tool Mong Dai Coc ({val2.Count} mong)");
					FoundationSlabModel ag3VFLnIPKhU7O8c0kjh_;
					using (FoundationPerfLogger.ScxsXYUd3JT("BuildFoundationModel (quet Revit)"))
					{
						ag3VFLnIPKhU7O8c0kjh_ = Q7DUPJitu10(document, val2);
					}
					FoundationSlabDetailingViewModel dataContext;
					using (FoundationPerfLogger.ScxsXYUd3JT("ViewModel ctor"))
					{
						dataContext = new FoundationSlabDetailingViewModel(document, ag3VFLnIPKhU7O8c0kjh_, bool_41: true);
					}
					FoundationSlabDetailingWindow FoundationSlabDetailingWindow;
					using (FoundationPerfLogger.ScxsXYUd3JT("Window InitializeComponent"))
					{
						FoundationSlabDetailingWindow = new FoundationSlabDetailingWindow();
					}
					((Window)FoundationSlabDetailingWindow).Title = "HT Structural - Bố trí thép Móng Đài Cọc";
					object obj = _003C_003Ec._003C_003E9__0_0;
					if (obj == null)
					{
						EventHandler val3 = _003C_003Ec._003C_003E9._003CExecute_003Eb__0_0;
						_003C_003Ec._003C_003E9__0_0 = val3;
						obj = (object)val3;
					}
					((Window)FoundationSlabDetailingWindow).ContentRendered += (EventHandler)obj;
					using (FoundationPerfLogger.ScxsXYUd3JT("Gan DataContext"))
					{
						((FrameworkElement)FoundationSlabDetailingWindow).DataContext = dataContext;
					}
					WindowOwnerHelper.SetRevitOwner((Window)(object)FoundationSlabDetailingWindow, application);
					using (FoundationPerfLogger.ScxsXYUd3JT("window.Show()"))
					{
						((Window)FoundationSlabDetailingWindow).Show();
					}
					return Result.Succeeded;
				}
				return Result.Cancelled;
			}
			LicenseWarningWindow licenseWarningWindow = new LicenseWarningWindow(string_1);
			WindowOwnerHelper.SetRevitOwner((Window)(object)licenseWarningWindow, application);
			((Window)licenseWarningWindow).ShowDialog();
			if (licenseWarningWindow.OpenLicenseManagerRequested)
			{
				new LicenseManagerCommand().Execute(externalCommandData_0, ref string_0, elementSet_0);
			}
			return Result.Cancelled;
		}
		catch (System.Exception ex2)
		{
			string_0 = ex2.Message;
			return Result.Failed;
		}
	}

	private FoundationSlabModel Q7DUPJitu10(Document document_0, List<Reference> list_0)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		List<Element> val = new List<Element>();
		if (document_0 != null && list_0 != null)
		{
			var enumerator = list_0.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					Reference current = enumerator.Current;
					if (current != null)
					{
						Element element = document_0.GetElement(current);
						if (element != null)
						{
							val.Add(element);
						}
					}
				}
			}
			finally
			{
				((System.IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
			}
		}
		return kqnUPD2WWRr(document_0, (System.Collections.Generic.IList<Element>)val);
	}

	internal static FoundationSlabModel kqnUPD2WWRr(Document document_0, System.Collections.Generic.IList<Element> ilist_0)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (document_0 != null)
		{
			FoundationSlabModel foundationSlabModel = new FoundationSlabModel();
			if (ilist_0 == null || ((System.Collections.Generic.ICollection<Element>)ilist_0).Count == 0)
			{
				return foundationSlabModel;
			}
			System.Collections.Generic.IEnumerator<Element> enumerator = ((System.Collections.Generic.IEnumerable<Element>)ilist_0).GetEnumerator();
			try
			{
				while (((System.Collections.IEnumerator)enumerator).MoveNext())
				{
					Element current = enumerator.Current;
					if (current == null || !current.IsValidObject)
					{
						continue;
					}
					FoundationItemModel obj;
					object obj2;
					if (!(current is Floor object_))
					{
						Category category = current.Category;
						if (category == null || category.Id.bqynAg4Pog4() != -2001300)
						{
							continue;
						}
						obj = new FoundationItemModel
						{
							FoundationElement = current
						};
						Parameter parameter = current.get_Parameter(BuiltInParameter.DOOR_NUMBER);
						if (parameter != null)
						{
							obj2 = parameter.AsString();
							if (obj2 != null)
							{
								goto IL_0097;
							}
						}
						else
						{
							obj2 = null;
						}
						obj2 = "M1";
						goto IL_0097;
					}
					FoundationItemModel obj3 = new FoundationItemModel
					{
						FoundationElement = current
					};
					Parameter parameter2 = current.get_Parameter(BuiltInParameter.DOOR_NUMBER);
					object obj4;
					if (parameter2 != null)
					{
						obj4 = parameter2.AsString();
						if (obj4 != null)
						{
							goto IL_00e7;
						}
					}
					else
					{
						obj4 = null;
					}
					obj4 = "M1";
					goto IL_00e7;
					IL_00e7:
					obj3.Mark = (string)obj4;
					FoundationItemModel foundationItemModel = obj3;
					NGoUPvD4FFP(object_, foundationItemModel);
					((Collection<FoundationItemModel>)(object)foundationSlabModel.FoundationList).Add(foundationItemModel);
					continue;
					IL_0097:
					obj.Mark = (string)obj2;
					FoundationItemModel foundationItemModel2 = obj;
					pShUPGOAy5w(current, foundationItemModel2);
					((Collection<FoundationItemModel>)(object)foundationSlabModel.FoundationList).Add(foundationItemModel2);
				}
			}
			finally
			{
				((System.IDisposable)enumerator)?.Dispose();
			}
			if (((Collection<FoundationItemModel>)(object)foundationSlabModel.FoundationList).Count != 0)
			{
				if (((Collection<FoundationItemModel>)(object)foundationSlabModel.FoundationList).Count < 2)
				{
					if (((Collection<FoundationItemModel>)(object)foundationSlabModel.FoundationList).Count == 1)
					{
						FoundationSolidAutoDetector.Yxpim1ssu2U(((Collection<FoundationItemModel>)(object)foundationSlabModel.FoundationList)[0]);
					}
				}
				else
				{
					FoundationSolidAutoDetector.NEJimunZT9t(foundationSlabModel);
				}
				using (FoundationPerfLogger.ScxsXYUd3JT("  PopulateFoundationShopDrawingContext (coc/cot/dam/truc)"))
				{
					NCRUPwLa975(document_0, foundationSlabModel);
				}
				mG5UPbHKprJ(foundationSlabModel);
				if (((Collection<FoundationGroupModel>)(object)foundationSlabModel.FoundationGroups).Count > 0)
				{
					foundationSlabModel.SelectedFoundation = Enumerable.FirstOrDefault<FoundationItemModel>((System.Collections.Generic.IEnumerable<FoundationItemModel>)((Collection<FoundationGroupModel>)(object)foundationSlabModel.FoundationGroups)[0].Foundations);
				}
				PNIUPhafM96(foundationSlabModel);
				return foundationSlabModel;
			}
			return foundationSlabModel;
		}
		throw new ArgumentNullException("doc");
	}

	private static void mG5UPbHKprJ(FoundationSlabModel foundationSlabModel_0)
	{
		List<IGrouping<string, FoundationItemModel>> val = Enumerable.ToList<IGrouping<string, FoundationItemModel>>(Enumerable.GroupBy<FoundationItemModel, string>((System.Collections.Generic.IEnumerable<FoundationItemModel>)foundationSlabModel_0.FoundationList, _003C_003Ec._003C_003E9__3_0 ?? (_003C_003Ec._003C_003E9__3_0 = _003C_003Ec._003C_003E9._003CGroupFoundations_003Eb__3_0)));
		((Collection<FoundationGroupModel>)(object)foundationSlabModel_0.FoundationGroups).Clear();
		int num = 0;
		while (num < val.Count)
		{
			IGrouping<string, FoundationItemModel> val2 = val[num];
			FoundationItemModel foundationItemModel = Enumerable.First<FoundationItemModel>((System.Collections.Generic.IEnumerable<FoundationItemModel>)val2);
			ElementId elementId = foundationItemModel.FoundationElement?.GetTypeId();
			string typeName = "Unknown";
			if (!(elementId != null) || !(elementId != ElementId.InvalidElementId))
			{
				goto IL_00f0;
			}
			ElementType obj = foundationItemModel.FoundationElement.Document.GetElement(elementId) as ElementType;
			object obj2;
			if (obj != null)
			{
				obj2 = obj.Name;
				if (obj2 != null)
				{
					goto IL_0156;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = "Unknown";
			goto IL_0156;
			IL_00f0:
			FoundationGroupModel FoundationGroupModel = new FoundationGroupModel
			{
				Index = num,
				TypeName = typeName,
				Name = val2.Key
			};
			System.Collections.Generic.IEnumerator<FoundationItemModel> enumerator = ((System.Collections.Generic.IEnumerable<FoundationItemModel>)val2).GetEnumerator();
			try
			{
				while (((System.Collections.IEnumerator)enumerator).MoveNext())
				{
					FoundationItemModel current = enumerator.Current;
					((Collection<FoundationItemModel>)(object)FoundationGroupModel.Foundations).Add(current);
				}
			}
			finally
			{
				((System.IDisposable)enumerator)?.Dispose();
			}
			FoundationGroupModel.Length = foundationItemModel.Length;
			FoundationGroupModel.Width = foundationItemModel.Width;
			FoundationGroupModel.Thickness = foundationItemModel.Thickness;
			((Collection<FoundationGroupModel>)(object)foundationSlabModel_0.FoundationGroups).Add(FoundationGroupModel);
			num++;
			continue;
			IL_0156:
			typeName = (string)obj2;
			goto IL_00f0;
		}
	}

	private static void NGoUPvD4FFP(object object_1, FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0)
	{
		BoundingBoxXYZ boundingBoxXYZ = ((Element)object_1).get_BoundingBox((View)null);
		if (boundingBoxXYZ != null)
		{
			efj1Pjn2Mp6NNsuaeNp6_0.Length = (boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X).swCnd3aqcXu();
			efj1Pjn2Mp6NNsuaeNp6_0.Width = (boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y).swCnd3aqcXu();
			efj1Pjn2Mp6NNsuaeNp6_0.BasePoint = new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Min.Z);
			efj1Pjn2Mp6NNsuaeNp6_0.TopPoint = new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Max.Z);
		}
		FloorType floorType = ((Floor)object_1).FloorType;
		if (floorType != null)
		{
			CompoundStructure compoundStructure = floorType.GetCompoundStructure();
			if (compoundStructure != null)
			{
				efj1Pjn2Mp6NNsuaeNp6_0.Thickness = compoundStructure.GetWidth().swCnd3aqcXu();
			}
			else if (boundingBoxXYZ != null)
			{
				efj1Pjn2Mp6NNsuaeNp6_0.Thickness = (boundingBoxXYZ.Max.Z - boundingBoxXYZ.Min.Z).swCnd3aqcXu();
			}
		}
		x4eUPBs9TbK((Element)object_1, efj1Pjn2Mp6NNsuaeNp6_0, boundingBoxXYZ);
	}

	private static void x4eUPBs9TbK(Element element_0, FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0, BoundingBoxXYZ boundingBoxXYZ_0)
	{
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Options options = new Options
			{
				ComputeReferences = false,
				DetailLevel = ViewDetailLevel.Coarse
			};
			GeometryElement geometryElement = element_0.get_Geometry(options);
			if (geometryElement == null)
			{
				return;
			}
			List<List<ValueTuple<double, double>>> val = new List<List<ValueTuple<double, double>>>();
			PlanarFace planarFace = null;
			double num = 0.0;
			System.Collections.Generic.IEnumerator<GeometryObject> enumerator = geometryElement.GetEnumerator();
			try
			{
				while (((System.Collections.IEnumerator)enumerator).MoveNext())
				{
					if (!(enumerator.Current is Solid { Volume: >0.0 } solid))
					{
						continue;
					}
					foreach (Face face in solid.Faces)
					{
						if (face is PlanarFace planarFace2 && Math.Abs(planarFace2.FaceNormal.Z - 1.0) < 0.01 && planarFace2.Area > num)
						{
							num = planarFace2.Area;
							planarFace = planarFace2;
						}
					}
				}
			}
			finally
			{
				((System.IDisposable)enumerator)?.Dispose();
			}
			if (planarFace != null)
			{
				foreach (EdgeArray edgeLoop in planarFace.EdgeLoops)
				{
					List<ValueTuple<double, double>> val2 = new List<ValueTuple<double, double>>();
					foreach (Edge item in edgeLoop)
					{
						XYZ xYZ = item.AsCurve()?.GetEndPoint(0);
						if (xYZ != null)
						{
							double num2 = ((boundingBoxXYZ_0 == null) ? xYZ.X.swCnd3aqcXu() : (xYZ.X - boundingBoxXYZ_0.Min.X).swCnd3aqcXu());
							double num3 = ((boundingBoxXYZ_0 != null) ? (xYZ.Y - boundingBoxXYZ_0.Min.Y).swCnd3aqcXu() : xYZ.Y.swCnd3aqcXu());
							val2.Add(new ValueTuple<double, double>(num2, num3));
						}
					}
					List<ValueTuple<double, double>> val3 = FoundationSolidAutoDetector.pSfim2bfQY9(val2);
					if (val3 != null && val3.Count >= 3)
					{
						val.Add(val3);
					}
				}
			}
			if (val.Count <= 0)
			{
				efj1Pjn2Mp6NNsuaeNp6_0.BoundaryVertices = FoundationSolidAutoDetector.PECim0nnaS5(efj1Pjn2Mp6NNsuaeNp6_0.Length, efj1Pjn2Mp6NNsuaeNp6_0.Width);
				return;
			}
			List<List<ValueTuple<double, double>>> val4 = Enumerable.ToList<List<ValueTuple<double, double>>>((System.Collections.Generic.IEnumerable<List<ValueTuple<double, double>>>)Enumerable.OrderByDescending<List<ValueTuple<double, double>>, double>((System.Collections.Generic.IEnumerable<List<ValueTuple<double, double>>>)val, _003C_003Ec._003C_003E9__5_0 ?? (_003C_003Ec._003C_003E9__5_0 = _003C_003Ec._003C_003E9._003CExtractBoundaryVertices_003Eb__5_0)));
			efj1Pjn2Mp6NNsuaeNp6_0.BoundaryVertices = val4[0];
			efj1Pjn2Mp6NNsuaeNp6_0.BoundaryHoles = Enumerable.ToList<List<ValueTuple<double, double>>>(Enumerable.Skip<List<ValueTuple<double, double>>>((System.Collections.Generic.IEnumerable<List<ValueTuple<double, double>>>)val4, 1));
		}
		catch
		{
			efj1Pjn2Mp6NNsuaeNp6_0.BoundaryVertices = FoundationSolidAutoDetector.PECim0nnaS5(efj1Pjn2Mp6NNsuaeNp6_0.Length, efj1Pjn2Mp6NNsuaeNp6_0.Width);
		}
	}

	private static void pShUPGOAy5w(Element element_0, FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0)
	{
		BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
		if (boundingBoxXYZ != null)
		{
			efj1Pjn2Mp6NNsuaeNp6_0.Length = (boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X).swCnd3aqcXu();
			efj1Pjn2Mp6NNsuaeNp6_0.Width = (boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y).swCnd3aqcXu();
			efj1Pjn2Mp6NNsuaeNp6_0.Thickness = (boundingBoxXYZ.Max.Z - boundingBoxXYZ.Min.Z).swCnd3aqcXu();
			efj1Pjn2Mp6NNsuaeNp6_0.BasePoint = new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Min.Z);
			efj1Pjn2Mp6NNsuaeNp6_0.TopPoint = new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Max.Z);
		}
		try
		{
			FoundationSolidDetectionResult foundationSolidDetectionResult = FoundationSolidDetector.VJNiNvlqLiZ(element_0);
			efj1Pjn2Mp6NNsuaeNp6_0.SolidCandidates = foundationSolidDetectionResult.Candidates;
			efj1Pjn2Mp6NNsuaeNp6_0.DetectionInfo = foundationSolidDetectionResult.Description;
			if (foundationSolidDetectionResult.Selected != null)
			{
				if (foundationSolidDetectionResult.Candidates.Count > 1 || foundationSolidDetectionResult.Method == FoundationDetectionMethod.Subcategory)
				{
					efj1Pjn2Mp6NNsuaeNp6_0.Type = FoundationType.MongCoc;
				}
				efj1Pjn2Mp6NNsuaeNp6_0.Length = foundationSolidDetectionResult.Selected.LengthMm;
				efj1Pjn2Mp6NNsuaeNp6_0.Width = foundationSolidDetectionResult.Selected.WidthMm;
				efj1Pjn2Mp6NNsuaeNp6_0.Thickness = foundationSolidDetectionResult.Selected.ThicknessMm;
				efj1Pjn2Mp6NNsuaeNp6_0.BasePoint = new XYZ(foundationSolidDetectionResult.Selected.MinX, foundationSolidDetectionResult.Selected.MinY, foundationSolidDetectionResult.Selected.MinZ);
				efj1Pjn2Mp6NNsuaeNp6_0.TopPoint = new XYZ(foundationSolidDetectionResult.Selected.MaxX, foundationSolidDetectionResult.Selected.MaxY, foundationSolidDetectionResult.Selected.MaxZ);
				FoundationSolidDetector.Apply(efj1Pjn2Mp6NNsuaeNp6_0, foundationSolidDetectionResult.Selected);
			}
		}
		catch (System.Exception)
		{
		}
		if (efj1Pjn2Mp6NNsuaeNp6_0.BoundaryVertices == null || efj1Pjn2Mp6NNsuaeNp6_0.BoundaryVertices.Count < 3)
		{
			efj1Pjn2Mp6NNsuaeNp6_0.BoundaryVertices = FoundationSolidAutoDetector.PECim0nnaS5(efj1Pjn2Mp6NNsuaeNp6_0.Length, efj1Pjn2Mp6NNsuaeNp6_0.Width);
		}
	}

	private static void PNIUPhafM96(FoundationSlabModel foundationSlabModel_0)
	{
		System.Collections.Generic.IEnumerator<FoundationGroupModel> enumerator = ((Collection<FoundationGroupModel>)(object)foundationSlabModel_0.FoundationGroups).GetEnumerator();
		try
		{
			while (((System.Collections.IEnumerator)enumerator).MoveNext())
			{
				FoundationGroupModel current = enumerator.Current;
				((Collection<FoundationRebarSetting>)(object)current.TopRebarList).Add(new FoundationRebarSetting
				{
					Layer = FoundationRebarLayer.Top,
					Direction = "X",
					Diameter = "D16",
					Spacing = 200.0,
					IsEnabled = true
				});
				((Collection<FoundationRebarSetting>)(object)current.TopRebarList).Add(new FoundationRebarSetting
				{
					Layer = FoundationRebarLayer.Top,
					Direction = "Y",
					Diameter = "D16",
					Spacing = 200.0,
					IsEnabled = true
				});
				((Collection<FoundationRebarSetting>)(object)current.BottomRebarList).Add(new FoundationRebarSetting
				{
					Layer = FoundationRebarLayer.Bottom,
					Direction = "X",
					Diameter = "D20",
					Spacing = 150.0,
					IsEnabled = true
				});
				((Collection<FoundationRebarSetting>)(object)current.BottomRebarList).Add(new FoundationRebarSetting
				{
					Layer = FoundationRebarLayer.Bottom,
					Direction = "Y",
					Diameter = "D20",
					Spacing = 150.0,
					IsEnabled = true
				});
				((Collection<FoundationRebarSetting>)(object)current.SideVerticalRebarList).Add(new FoundationRebarSetting
				{
					Layer = FoundationRebarLayer.SideVertical,
					Direction = "X",
					Diameter = "D12",
					Spacing = 200.0,
					IsEnabled = true
				});
				((Collection<FoundationRebarSetting>)(object)current.SideVerticalRebarList).Add(new FoundationRebarSetting
				{
					Layer = FoundationRebarLayer.SideVertical,
					Direction = "Y",
					Diameter = "D12",
					Spacing = 200.0,
					IsEnabled = true
				});
				((Collection<FoundationRebarSetting>)(object)current.SideHorizontalRebarList).Add(new FoundationRebarSetting
				{
					Layer = FoundationRebarLayer.SideHorizontal,
					Direction = "All",
					Diameter = "D12",
					Spacing = 200.0,
					IsEnabled = true
				});
				((Collection<FoundationChairSetting>)(object)current.ConstructionRebarList).Add(new FoundationChairSetting
				{
					Diameter = "D14",
					SpacingX = 1000.0,
					SpacingY = 1000.0,
					IsEnabled = true
				});
				if (current.CoreRebarSettings != null)
				{
					current.CoreRebarSettings.IsEnabled = true;
					current.CoreRebarSettings.VerticalDiameter = "D16";
					current.CoreRebarSettings.VerticalSpacing = 200.0;
					current.CoreRebarSettings.HorizontalDiameter = "D12";
					current.CoreRebarSettings.HorizontalSpacing = 200.0;
				}
			}
		}
		finally
		{
			((System.IDisposable)enumerator)?.Dispose();
		}
	}

	public static void NCRUPwLa975(Document document_0, FoundationSlabModel foundationSlabModel_0)
	{
		if (document_0 == null || foundationSlabModel_0?.FoundationList == null)
		{
			return;
		}
		List<Grid> val = null;
		List<Element> val2 = null;
		List<Element> val3 = null;
		List<Element> val4 = null;
		List<Element> val5 = null;
		List<Element> val6 = null;
		try
		{
			val = Enumerable.ToList<Grid>(Enumerable.Cast<Grid>((System.Collections.IEnumerable)new FilteredElementCollector(document_0).OfClass(typeof(Grid))));
			val2 = Enumerable.ToList<Element>((System.Collections.Generic.IEnumerable<Element>)new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_StructuralColumns).WhereElementIsNotElementType());
			val3 = Enumerable.ToList<Element>((System.Collections.Generic.IEnumerable<Element>)new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_Walls).WhereElementIsNotElementType());
			val4 = Enumerable.ToList<Element>((System.Collections.Generic.IEnumerable<Element>)new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsNotElementType());
			val5 = Enumerable.ToList<Element>((System.Collections.Generic.IEnumerable<Element>)new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_StructuralFoundation).WhereElementIsNotElementType());
			val6 = Enumerable.ToList<Element>((System.Collections.Generic.IEnumerable<Element>)new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_Floors).WhereElementIsNotElementType());
		}
		catch
		{
			val = new List<Grid>();
			val2 = new List<Element>();
			val3 = new List<Element>();
			val4 = new List<Element>();
			val5 = new List<Element>();
			val6 = new List<Element>();
		}
		System.Collections.Generic.IEnumerator<FoundationItemModel> enumerator = ((Collection<FoundationItemModel>)(object)foundationSlabModel_0.FoundationList).GetEnumerator();
		try
		{
			while (((System.Collections.IEnumerator)enumerator).MoveNext())
			{
				FoundationItemModel current = enumerator.Current;
				Rg2UPQd9OLj(document_0, current, val, val2, val3, val4, val5, val6);
			}
		}
		finally
		{
			((System.IDisposable)enumerator)?.Dispose();
		}
	}

	public static void Rg2UPQd9OLj(Document document_0, FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0, List<Grid> list_0 = null, List<Element> list_1 = null, List<Element> list_2 = null, List<Element> list_3 = null, List<Element> list_4 = null, List<Element> list_5 = null)
	{
		//IL_10b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_10b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_098e: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_09dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a01: Unknown result type (might be due to invalid IL or missing references)
		//IL_12a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_12aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c03: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c12: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c21: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c30: Unknown result type (might be due to invalid IL or missing references)
		//IL_135e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1363: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d48: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d4d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1695: Unknown result type (might be due to invalid IL or missing references)
		//IL_169a: Unknown result type (might be due to invalid IL or missing references)
		//IL_148a: Unknown result type (might be due to invalid IL or missing references)
		//IL_148f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1712: Unknown result type (might be due to invalid IL or missing references)
		//IL_1717: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0540: Unknown result type (might be due to invalid IL or missing references)
		//IL_0554: Unknown result type (might be due to invalid IL or missing references)
		//IL_0563: Unknown result type (might be due to invalid IL or missing references)
		//IL_0577: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass9_0 _003C_003Ec__DisplayClass9_ = new _003C_003Ec__DisplayClass9_0();
		_003C_003Ec__DisplayClass9_.IrqZp3P0OcK = efj1Pjn2Mp6NNsuaeNp6_0;
		if (document_0 == null || _003C_003Ec__DisplayClass9_.IrqZp3P0OcK == null)
		{
			return;
		}
		try
		{
			_003C_003Ec__DisplayClass9_1 _003C_003Ec__DisplayClass9_2 = new _003C_003Ec__DisplayClass9_1();
			_003C_003Ec__DisplayClass9_2.I0lZpRl3QeN = _003C_003Ec__DisplayClass9_;
			if (list_0 == null)
			{
				list_0 = Enumerable.ToList<Grid>(Enumerable.Cast<Grid>((System.Collections.IEnumerable)new FilteredElementCollector(document_0).OfClass(typeof(Grid))));
			}
			if (list_1 == null)
			{
				list_1 = Enumerable.ToList<Element>((System.Collections.Generic.IEnumerable<Element>)new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_StructuralColumns).WhereElementIsNotElementType());
			}
			if (list_2 == null)
			{
				list_2 = Enumerable.ToList<Element>((System.Collections.Generic.IEnumerable<Element>)new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_Walls).WhereElementIsNotElementType());
			}
			if (list_3 == null)
			{
				list_3 = Enumerable.ToList<Element>((System.Collections.Generic.IEnumerable<Element>)new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsNotElementType());
			}
			if (list_4 == null)
			{
				list_4 = Enumerable.ToList<Element>((System.Collections.Generic.IEnumerable<Element>)new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_StructuralFoundation).WhereElementIsNotElementType());
			}
			if (list_5 == null)
			{
				list_5 = Enumerable.ToList<Element>((System.Collections.Generic.IEnumerable<Element>)new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_Floors).WhereElementIsNotElementType());
			}
			_003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.nrin2cslol9();
			if (_003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.TopPoint != null)
			{
				double num = _003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.TopPoint.Z.swCnd3aqcXu();
				_003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.TopElevationMeters = Math.Round(num / 1000.0, 3);
				_003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.GroundElevationMeters = ((_003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.TopElevationMeters >= 0.0) ? Math.Round(_003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.TopElevationMeters + 0.85, 3) : 0.0);
			}
			double num2 = _003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.BasePoint?.X ?? 0.0;
			double num3 = _003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.BasePoint?.Y ?? 0.0;
			_003C_003Ec__DisplayClass9_2.x7iZpPwdqhw = _003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.BasePoint?.Z ?? 0.0;
			XYZ topPoint = _003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.TopPoint;
			if (topPoint != null)
			{
				_ = topPoint.X;
			}
			else
			{
				_003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.Length.UkxndTOb2wG();
			}
			XYZ topPoint2 = _003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.TopPoint;
			if (topPoint2 != null)
			{
				_ = topPoint2.Y;
			}
			else
			{
				_003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.Width.UkxndTOb2wG();
			}
			double num4 = _003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.TopPoint?.Z ?? (_003C_003Ec__DisplayClass9_2.x7iZpPwdqhw + _003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.Thickness.UkxndTOb2wG());
			_003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.DetectedLeanConcrete = null;
			if (_003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.SolidCandidates != null && _003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.SolidCandidates.Count > 1)
			{
				FoundationSolidInfo FoundationSolidInfo = Enumerable.FirstOrDefault<FoundationSolidInfo>((System.Collections.Generic.IEnumerable<FoundationSolidInfo>)Enumerable.OrderByDescending<FoundationSolidInfo, double>(Enumerable.Where<FoundationSolidInfo>((System.Collections.Generic.IEnumerable<FoundationSolidInfo>)_003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.SolidCandidates, (Func<FoundationSolidInfo, bool>)_003C_003Ec__DisplayClass9_2.zaRZpZtKb97), _003C_003Ec._003C_003E9__9_5 ?? (_003C_003Ec._003C_003E9__9_5 = _003C_003Ec._003C_003E9._003CPopulateSingleFoundationShopContext_003Eb__9_5)));
				if (FoundationSolidInfo != null)
				{
					_003C_003Ec__DisplayClass9_2 _003C_003Ec__DisplayClass9_3 = new _003C_003Ec__DisplayClass9_2();
					_003C_003Ec__DisplayClass9_3.tSDZpDftbfw = Math.Round((FoundationSolidInfo.MinX - num2).swCnd3aqcXu(), 0);
					double num5 = Math.Round((FoundationSolidInfo.MaxX - num2).swCnd3aqcXu(), 0);
					_003C_003Ec__DisplayClass9_3.LcDZpbXF9QT = Math.Round((FoundationSolidInfo.MinY - num3).swCnd3aqcXu(), 0);
					double num6 = Math.Round((FoundationSolidInfo.MaxY - num3).swCnd3aqcXu(), 0);
					double num7 = Math.Max(50.0, Math.Round(FoundationSolidInfo.ThicknessMm, 0));
					List<ValueTuple<double, double>> obj;
					if (FoundationSolidInfo.Outline == null || FoundationSolidInfo.Outline.Count < 3)
					{
						obj = new List<ValueTuple<double, double>>();
						obj.Add(new ValueTuple<double, double>(_003C_003Ec__DisplayClass9_3.tSDZpDftbfw, _003C_003Ec__DisplayClass9_3.LcDZpbXF9QT));
						obj.Add(new ValueTuple<double, double>(num5, _003C_003Ec__DisplayClass9_3.LcDZpbXF9QT));
						obj.Add(new ValueTuple<double, double>(num5, num6));
						obj.Add(new ValueTuple<double, double>(_003C_003Ec__DisplayClass9_3.tSDZpDftbfw, num6));
					}
					else
					{
						obj = Enumerable.ToList<ValueTuple<double, double>>(Enumerable.Select<ValueTuple<double, double>, ValueTuple<double, double>>((System.Collections.Generic.IEnumerable<ValueTuple<double, double>>)FoundationSolidInfo.Outline, (Func<ValueTuple<double, double>, ValueTuple<double, double>>)_003C_003Ec__DisplayClass9_3.W4uZpJ5ZKhE));
					}
					List<ValueTuple<double, double>> outlineVertices = obj;
					_003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.DetectedLeanConcrete = new FoundationStepRegion
					{
						MinXMm = _003C_003Ec__DisplayClass9_3.tSDZpDftbfw,
						MaxXMm = num5,
						MinYMm = _003C_003Ec__DisplayClass9_3.LcDZpbXF9QT,
						MaxYMm = num6,
						ThicknessMm = num7,
						OverhangLeftMm = Math.Max(0.0, 0.0 - _003C_003Ec__DisplayClass9_3.tSDZpDftbfw),
						OverhangRightMm = Math.Max(0.0, num5 - _003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.Length),
						OverhangBottomMm = Math.Max(0.0, 0.0 - _003C_003Ec__DisplayClass9_3.LcDZpbXF9QT),
						OverhangTopMm = Math.Max(0.0, num6 - _003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.Width),
						OutlineVertices = outlineVertices
					};
					_003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.LeanConcreteThicknessMm = num7;
				}
			}
			if (_003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.DetectedLeanConcrete == null)
			{
				List<Element> val = new List<Element>();
				if (list_4 != null)
				{
					val.AddRange((System.Collections.Generic.IEnumerable<Element>)list_4);
				}
				if (list_5 != null)
				{
					val.AddRange((System.Collections.Generic.IEnumerable<Element>)list_5);
				}
				var enumerator = val.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						Element current = enumerator.Current;
						if (current.Id == _003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.ElementId)
						{
							continue;
						}
						BoundingBoxXYZ boundingBoxXYZ = current.get_BoundingBox((View)null);
						if (boundingBoxXYZ == null)
						{
							continue;
						}
						double num8 = (boundingBoxXYZ.Max.Z - boundingBoxXYZ.Min.Z).swCnd3aqcXu();
						if (num8 < 30.0 || num8 > 260.0 || Math.Abs(boundingBoxXYZ.Max.Z - _003C_003Ec__DisplayClass9_2.x7iZpPwdqhw) > 0.25)
						{
							continue;
						}
						double num9 = Math.Round((boundingBoxXYZ.Min.X - num2).swCnd3aqcXu(), 0);
						double num10 = Math.Round((boundingBoxXYZ.Max.X - num2).swCnd3aqcXu(), 0);
						double num11 = Math.Round((boundingBoxXYZ.Min.Y - num3).swCnd3aqcXu(), 0);
						double num12 = Math.Round((boundingBoxXYZ.Max.Y - num3).swCnd3aqcXu(), 0);
						if (!(num9 <= 100.0) || !(num10 >= _003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.Length - 100.0) || !(num11 <= 100.0) || num12 < _003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.Width - 100.0)
						{
							continue;
						}
						double num13 = Math.Round(num8, 0);
						List<ValueTuple<double, double>> val2 = new List<ValueTuple<double, double>>();
						try
						{
							FoundationSolidDetectionResult foundationSolidDetectionResult = FoundationSolidDetector.VJNiNvlqLiZ(current);
							object obj2;
							if (foundationSolidDetectionResult != null)
							{
								obj2 = foundationSolidDetectionResult.Selected;
								if (obj2 != null)
								{
									goto IL_0880;
								}
							}
							else
							{
								obj2 = null;
							}
							if (foundationSolidDetectionResult != null)
							{
								List<FoundationSolidInfo> candidates = foundationSolidDetectionResult.Candidates;
								obj2 = ((candidates == null) ? null : Enumerable.FirstOrDefault<FoundationSolidInfo>((System.Collections.Generic.IEnumerable<FoundationSolidInfo>)Enumerable.OrderByDescending<FoundationSolidInfo, double>((System.Collections.Generic.IEnumerable<FoundationSolidInfo>)candidates, _003C_003Ec._003C_003E9__9_11 ?? (_003C_003Ec._003C_003E9__9_11 = _003C_003Ec._003C_003E9._003CPopulateSingleFoundationShopContext_003Eb__9_11))));
							}
							else
							{
								obj2 = null;
							}
							goto IL_0880;
							IL_0880:
							FoundationSolidInfo foundationSolidInfo2 = (FoundationSolidInfo)obj2;
							if (foundationSolidInfo2 != null && foundationSolidInfo2.Outline != null && foundationSolidInfo2.Outline.Count >= 3)
							{
								_003C_003Ec__DisplayClass9_3 _003C_003Ec__DisplayClass9_4 = new _003C_003Ec__DisplayClass9_3();
								_003C_003Ec__DisplayClass9_4.q01ZpBY1D30 = (foundationSolidInfo2.MinX - num2).swCnd3aqcXu();
								_003C_003Ec__DisplayClass9_4.NHjZpG8YIHD = (foundationSolidInfo2.MinY - num3).swCnd3aqcXu();
								val2 = Enumerable.ToList<ValueTuple<double, double>>(Enumerable.Select<ValueTuple<double, double>, ValueTuple<double, double>>((System.Collections.Generic.IEnumerable<ValueTuple<double, double>>)foundationSolidInfo2.Outline, (Func<ValueTuple<double, double>, ValueTuple<double, double>>)_003C_003Ec__DisplayClass9_4.IJ4ZpvVnNGG));
							}
						}
						catch
						{
						}
						bool flag;
						if ((flag = !(num9 >= -600.0) || num11 < -600.0 || num10 > _003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.Length + 600.0 || num12 > _003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.Width + 600.0) || val2.Count < 3)
						{
							double num14 = 100.0;
							List<ValueTuple<double, double>> obj4;
							if (_003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.BoundaryVertices == null || _003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.BoundaryVertices.Count < 3)
							{
								obj4 = new List<ValueTuple<double, double>>();
								obj4.Add(new ValueTuple<double, double>(0.0, 0.0));
								obj4.Add(new ValueTuple<double, double>(_003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.Length, 0.0));
								obj4.Add(new ValueTuple<double, double>(_003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.Length, _003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.Width));
								obj4.Add(new ValueTuple<double, double>(0.0, _003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.Width));
							}
							else
							{
								obj4 = _003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.BoundaryVertices;
							}
							List<ValueTuple<double, double>> val3 = FoundationPreviewBuilder.N5QijRT3XRM((System.Collections.Generic.IList<ValueTuple<double, double>>)obj4, 0.0 - num14);
							if (!flag || val3 == null || val3.Count < 3)
							{
								if (val2.Count < 3)
								{
									List<ValueTuple<double, double>> obj5 = new List<ValueTuple<double, double>>();
									obj5.Add(new ValueTuple<double, double>(num9, num11));
									obj5.Add(new ValueTuple<double, double>(num10, num11));
									obj5.Add(new ValueTuple<double, double>(num10, num12));
									obj5.Add(new ValueTuple<double, double>(num9, num12));
									val2 = obj5;
								}
							}
							else
							{
								val2 = Enumerable.ToList<ValueTuple<double, double>>(Enumerable.Select<ValueTuple<double, double>, ValueTuple<double, double>>((System.Collections.Generic.IEnumerable<ValueTuple<double, double>>)val3, _003C_003Ec._003C_003E9__9_13 ?? (_003C_003Ec._003C_003E9__9_13 = _003C_003Ec._003C_003E9._003CPopulateSingleFoundationShopContext_003Eb__9_13)));
							}
						}
						if (val2.Count >= 3)
						{
							num9 = Enumerable.Min<ValueTuple<double, double>>((System.Collections.Generic.IEnumerable<ValueTuple<double, double>>)val2, _003C_003Ec._003C_003E9__9_7 ?? (_003C_003Ec._003C_003E9__9_7 = _003C_003Ec._003C_003E9._003CPopulateSingleFoundationShopContext_003Eb__9_7));
							num10 = Enumerable.Max<ValueTuple<double, double>>((System.Collections.Generic.IEnumerable<ValueTuple<double, double>>)val2, _003C_003Ec._003C_003E9__9_8 ?? (_003C_003Ec._003C_003E9__9_8 = _003C_003Ec._003C_003E9._003CPopulateSingleFoundationShopContext_003Eb__9_8));
							num11 = Enumerable.Min<ValueTuple<double, double>>((System.Collections.Generic.IEnumerable<ValueTuple<double, double>>)val2, _003C_003Ec._003C_003E9__9_9 ?? (_003C_003Ec._003C_003E9__9_9 = _003C_003Ec._003C_003E9._003CPopulateSingleFoundationShopContext_003Eb__9_9));
							num12 = Enumerable.Max<ValueTuple<double, double>>((System.Collections.Generic.IEnumerable<ValueTuple<double, double>>)val2, _003C_003Ec._003C_003E9__9_10 ?? (_003C_003Ec._003C_003E9__9_10 = _003C_003Ec._003C_003E9._003CPopulateSingleFoundationShopContext_003Eb__9_10));
						}
						_003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.DetectedLeanConcrete = new FoundationStepRegion
						{
							ElementId = current.Id,
							MinXMm = num9,
							MaxXMm = num10,
							MinYMm = num11,
							MaxYMm = num12,
							ThicknessMm = num13,
							OverhangLeftMm = Math.Max(0.0, 0.0 - num9),
							OverhangRightMm = Math.Max(0.0, num10 - _003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.Length),
							OverhangBottomMm = Math.Max(0.0, 0.0 - num11),
							OverhangTopMm = Math.Max(0.0, num12 - _003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.Width),
							OutlineVertices = val2
						};
						_003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.LeanConcreteThicknessMm = num13;
						break;
					}
				}
				finally
				{
					((System.IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
				}
			}
			_003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.DetectedPiles.Clear();
			if (_003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.SolidCandidates != null && _003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.SolidCandidates.Count > 1)
			{
				var enumerator2 = _003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.SolidCandidates.GetEnumerator();
				try
				{
					while (enumerator2.MoveNext())
					{
						FoundationSolidInfo current2 = enumerator2.Current;
						_003C_003Ec__DisplayClass9_5 _003C_003Ec__DisplayClass9_5 = new _003C_003Ec__DisplayClass9_5();
						if (current2.Index == _003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.SelectedSolidIndex || current2.Role == FoundationSolidRole.LeanConcrete)
						{
							continue;
						}
						bool num15 = current2.Role == FoundationSolidRole.Pile;
						bool flag2 = !(current2.LengthMm > 1200.0) && current2.WidthMm <= 1200.0 && current2.MinZ < _003C_003Ec__DisplayClass9_2.x7iZpPwdqhw - 0.15 && current2.MaxZ <= num4 - 0.05;
						if (num15 || flag2)
						{
							double num16 = ((current2.MinX + current2.MaxX) * 0.5 - num2).swCnd3aqcXu();
							double num17 = ((current2.MinY + current2.MaxY) * 0.5 - num3).swCnd3aqcXu();
							double num18 = Math.Max(150.0, Math.Round(current2.LengthMm, 0));
							double num19 = Math.Max(150.0, Math.Round(current2.WidthMm, 0));
							double num20 = Math.Round((current2.MaxZ - _003C_003Ec__DisplayClass9_2.x7iZpPwdqhw).swCnd3aqcXu(), 0);
							if (!(num20 >= 80.0) || num20 > _003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.Thickness * 0.9)
							{
								num20 = 100.0;
							}
							_003C_003Ec__DisplayClass9_5.Sw6Zp60QLck = (current2.MinX - num2).swCnd3aqcXu();
							_003C_003Ec__DisplayClass9_5.BmEZprbb9gj = (current2.MinY - num3).swCnd3aqcXu();
							List<ValueTuple<double, double>> val4 = ((current2.Outline != null && current2.Outline.Count >= 3) ? Enumerable.ToList<ValueTuple<double, double>>(Enumerable.Select<ValueTuple<double, double>, ValueTuple<double, double>>((System.Collections.Generic.IEnumerable<ValueTuple<double, double>>)current2.Outline, (Func<ValueTuple<double, double>, ValueTuple<double, double>>)_003C_003Ec__DisplayClass9_5.Pf0ZpQiTSpT)) : new List<ValueTuple<double, double>>());
							bool isCircular = current2.IsCircular || (val4.Count >= 8 && Math.Abs(num18 - num19) <= 15.0);
							_003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.tveZpTItdSf(new FoundationPileInfo
							{
								CenterXMm = Math.Round(num16, 0),
								CenterYMm = Math.Round(num17, 0),
								WidthXMm = num18,
								WidthYMm = num19,
								EmbedmentMm = num20,
								IsCircular = isCircular,
								OutlineVertices = val4
							});
						}
					}
				}
				finally
				{
					((System.IDisposable)enumerator2/*cast due to .constrained prefix*/).Dispose();
				}
			}
			if (_003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.FoundationElement is FamilyInstance familyInstance)
			{
				try
				{
					System.Collections.Generic.ICollection<ElementId> subComponentIds = familyInstance.GetSubComponentIds();
					if (subComponentIds != null)
					{
						System.Collections.Generic.IEnumerator<ElementId> enumerator3 = ((System.Collections.Generic.IEnumerable<ElementId>)subComponentIds).GetEnumerator();
						try
						{
							while (((System.Collections.IEnumerator)enumerator3).MoveNext())
							{
								ElementId current3 = enumerator3.Current;
								Element element = document_0.GetElement(current3);
								if (element != null)
								{
									K4DUP6VtyN9(element, _003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.Length, _003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.Width, _003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.Thickness, num2, num3, _003C_003Ec__DisplayClass9_2.x7iZpPwdqhw, _003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.tveZpTItdSf);
								}
							}
						}
						finally
						{
							((System.IDisposable)enumerator3)?.Dispose();
						}
					}
				}
				catch
				{
				}
			}
			if (list_4 != null)
			{
				var enumerator = list_4.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						Element current4 = enumerator.Current;
						if (!(current4.Id == _003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.ElementId) && (_003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.DetectedLeanConcrete == null || !(current4.Id == _003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.DetectedLeanConcrete.ElementId)))
						{
							K4DUP6VtyN9(current4, _003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.Length, _003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.Width, _003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.Thickness, num2, num3, _003C_003Ec__DisplayClass9_2.x7iZpPwdqhw, _003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.tveZpTItdSf);
						}
					}
				}
				finally
				{
					((System.IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
				}
			}
			_003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.DetectedPiles = Enumerable.ToList<FoundationPileInfo>((System.Collections.Generic.IEnumerable<FoundationPileInfo>)Enumerable.ThenBy<FoundationPileInfo, double>(Enumerable.OrderByDescending<FoundationPileInfo, double>((System.Collections.Generic.IEnumerable<FoundationPileInfo>)_003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.DetectedPiles, _003C_003Ec._003C_003E9__9_1 ?? (_003C_003Ec._003C_003E9__9_1 = _003C_003Ec._003C_003E9._003CPopulateSingleFoundationShopContext_003Eb__9_1)), _003C_003Ec._003C_003E9__9_2 ?? (_003C_003Ec._003C_003E9__9_2 = _003C_003Ec._003C_003E9._003CPopulateSingleFoundationShopContext_003Eb__9_2)));
			for (int i = 0; i < _003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.DetectedPiles.Count; i++)
			{
				if (string.IsNullOrWhiteSpace(_003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.DetectedPiles[i].Mark))
				{
					_003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.DetectedPiles[i].Mark = $"P{i + 1}";
				}
			}
			_003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.DetectedColumns.Clear();
			if (list_1 != null)
			{
				var enumerator = list_1.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						iTtUPXpfTB4(enumerator.Current, bool_0: false, _003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.Length, _003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.Width, num2, num3, _003C_003Ec__DisplayClass9_2.x7iZpPwdqhw, num4, Math.Max(600.0, Math.Round(Math.Abs(_003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.GroundElevationMeters - _003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.TopElevationMeters) * 1000.0, 0)), _003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.DetectedColumns);
					}
				}
				finally
				{
					((System.IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
				}
			}
			if (list_2 != null)
			{
				var enumerator = list_2.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						Element current5 = enumerator.Current;
						if (QRlUPr1qGEU(document_0, current5, _003C_003Ec__DisplayClass9_2.x7iZpPwdqhw, num4))
						{
							iTtUPXpfTB4(current5, bool_0: true, _003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.Length, _003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.Width, num2, num3, _003C_003Ec__DisplayClass9_2.x7iZpPwdqhw, num4, Math.Max(600.0, Math.Round(Math.Abs(_003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.GroundElevationMeters - _003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.TopElevationMeters) * 1000.0, 0)), _003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.DetectedColumns);
						}
					}
				}
				finally
				{
					((System.IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
				}
			}
			if (!Enumerable.Any<FoundationColumnNeck>((System.Collections.Generic.IEnumerable<FoundationColumnNeck>)_003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.DetectedColumns, _003C_003Ec._003C_003E9__9_3 ?? (_003C_003Ec._003C_003E9__9_3 = _003C_003Ec._003C_003E9._003CPopulateSingleFoundationShopContext_003Eb__9_3)) && _003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.SolidCandidates != null && _003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.SolidCandidates.Count > 1)
			{
				var enumerator2 = _003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.SolidCandidates.GetEnumerator();
				try
				{
					while (enumerator2.MoveNext())
					{
						FoundationSolidInfo current6 = enumerator2.Current;
						if (current6.Index != _003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.SelectedSolidIndex && current6.MaxZ > num4 + 0.08 && current6.MinZ >= _003C_003Ec__DisplayClass9_2.x7iZpPwdqhw - 0.1)
						{
							_003C_003Ec__DisplayClass9_6 _003C_003Ec__DisplayClass9_6 = new _003C_003Ec__DisplayClass9_6();
							double num21 = ((current6.MinX + current6.MaxX) * 0.5 - num2).swCnd3aqcXu();
							double num22 = ((current6.MinY + current6.MaxY) * 0.5 - num3).swCnd3aqcXu();
							double widthXMm = Math.Max(150.0, Math.Round(current6.LengthMm, 0));
							double widthYMm = Math.Max(150.0, Math.Round(current6.WidthMm, 0));
							_003C_003Ec__DisplayClass9_6.jjTZp0yOYwx = (current6.MinX - num2).swCnd3aqcXu();
							_003C_003Ec__DisplayClass9_6.YVdZp2S9de3 = (current6.MinY - num3).swCnd3aqcXu();
							List<ValueTuple<double, double>> outlineVertices2 = ((current6.Outline != null && current6.Outline.Count >= 3) ? Enumerable.ToList<ValueTuple<double, double>>(Enumerable.Select<ValueTuple<double, double>, ValueTuple<double, double>>((System.Collections.Generic.IEnumerable<ValueTuple<double, double>>)current6.Outline, (Func<ValueTuple<double, double>, ValueTuple<double, double>>)_003C_003Ec__DisplayClass9_6.MYxZpXBjDvX)) : new List<ValueTuple<double, double>>());
							_003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.DetectedColumns.Insert(0, new FoundationColumnNeck
							{
								IsWall = false,
								Mark = "C1",
								CenterXMm = Math.Round(num21, 0),
								CenterYMm = Math.Round(num22, 0),
								WidthXMm = widthXMm,
								WidthYMm = widthYMm,
								NeckHeightMm = Math.Max(400.0, Math.Round((current6.MaxZ - num4).swCnd3aqcXu(), 0)),
								OutlineVertices = outlineVertices2
							});
						}
					}
				}
				finally
				{
					((System.IDisposable)enumerator2/*cast due to .constrained prefix*/).Dispose();
				}
			}
			_003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.KZkn2NolGNf();
			_003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.DetectedBeams.Clear();
			if (list_3 != null)
			{
				var enumerator = list_3.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						Qj8UPyg8Avc(enumerator.Current, _003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.Length, _003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.Width, _003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.Thickness, num2, num3, _003C_003Ec__DisplayClass9_2.x7iZpPwdqhw, num4, _003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.DetectedBeams);
					}
				}
				finally
				{
					((System.IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
				}
			}
			_003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.DetectedGrids.Clear();
			if (list_0 != null)
			{
				var enumerator4 = list_0.GetEnumerator();
				try
				{
					while (enumerator4.MoveNext())
					{
						Grid current7 = enumerator4.Current;
						if (!(current7.Curve is Line line))
						{
							continue;
						}
						XYZ endPoint = line.GetEndPoint(0);
						XYZ endPoint2 = line.GetEndPoint(1);
						double num23 = endPoint2.X - endPoint.X;
						double num24 = endPoint2.Y - endPoint.Y;
						if (Math.Abs(num23) < Math.Abs(num24) * 3.0)
						{
							if (Math.Abs(num24) >= Math.Abs(num23) * 3.0)
							{
								double num25 = num3 + (_003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.Width * 0.5).UkxndTOb2wG();
								double num26 = ((Math.Abs(num24) <= 1E-06) ? 0.5 : ((num25 - endPoint.Y) / num24));
								double num27 = (endPoint.X + num26 * num23 - num2).swCnd3aqcXu();
								if (num27 >= -500.0 && num27 <= _003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.Length + 500.0)
								{
									_003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.DetectedGrids.Add(new FoundationGridLine
									{
										Name = (current7.Name ?? "1"),
										IsAlongX = false,
										CoordMm = Math.Round(num27, 0),
										StartXMm = Math.Round(num27, 0),
										StartYMm = -300.0,
										EndXMm = Math.Round(num27, 0),
										EndYMm = _003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.Width + 300.0
									});
								}
							}
						}
						else
						{
							double num28 = num2 + (_003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.Length * 0.5).UkxndTOb2wG();
							double num29 = ((Math.Abs(num23) <= 1E-06) ? 0.5 : ((num28 - endPoint.X) / num23));
							double num30 = (endPoint.Y + num29 * num24 - num3).swCnd3aqcXu();
							if (num30 >= -500.0 && num30 <= _003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.Width + 500.0)
							{
								_003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.DetectedGrids.Add(new FoundationGridLine
								{
									Name = (current7.Name ?? "A"),
									IsAlongX = true,
									CoordMm = Math.Round(num30, 0),
									StartXMm = -300.0,
									StartYMm = Math.Round(num30, 0),
									EndXMm = _003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.Length + 300.0,
									EndYMm = Math.Round(num30, 0)
								});
							}
						}
					}
				}
				finally
				{
					((System.IDisposable)enumerator4/*cast due to .constrained prefix*/).Dispose();
				}
			}
			_003C_003Ec__DisplayClass9_2.I0lZpRl3QeN.IrqZp3P0OcK.nrin2cslol9();
		}
		catch (System.Exception)
		{
		}
	}

	private static void K4DUP6VtyN9(Element element_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, Action<FoundationPileInfo> action_0)
	{
		BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
		if (boundingBoxXYZ == null)
		{
			return;
		}
		double num = (boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X).swCnd3aqcXu();
		double num2 = (boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y).swCnd3aqcXu();
		double num3 = (boundingBoxXYZ.Max.Z - boundingBoxXYZ.Min.Z).swCnd3aqcXu();
		if (!(num <= 1200.0) || num2 > 1200.0 || !(num3 >= 300.0) || !(boundingBoxXYZ.Min.Z < double_5 - 0.1) || !(boundingBoxXYZ.Max.Z >= double_5 - 2.0))
		{
			return;
		}
		double num4 = ((boundingBoxXYZ.Min.X + boundingBoxXYZ.Max.X) * 0.5 - double_3).swCnd3aqcXu();
		double num5 = ((boundingBoxXYZ.Min.Y + boundingBoxXYZ.Max.Y) * 0.5 - double_4).swCnd3aqcXu();
		if (!(num4 >= -300.0) || num4 > double_0 + 300.0 || num5 < -300.0 || !(num5 <= double_1 + 300.0))
		{
			return;
		}
		bool flag = false;
		List<ValueTuple<double, double>> val = new List<ValueTuple<double, double>>();
		try
		{
			FoundationSolidDetectionResult foundationSolidDetectionResult = FoundationSolidDetector.VJNiNvlqLiZ(element_0);
			FoundationSolidInfo FoundationSolidInfo = foundationSolidDetectionResult.Selected ?? Enumerable.FirstOrDefault<FoundationSolidInfo>((System.Collections.Generic.IEnumerable<FoundationSolidInfo>)foundationSolidDetectionResult.Candidates);
			if (FoundationSolidInfo != null)
			{
				_003C_003Ec__DisplayClass10_0 _003C_003Ec__DisplayClass10_ = new _003C_003Ec__DisplayClass10_0();
				num = FoundationSolidInfo.LengthMm;
				num2 = FoundationSolidInfo.WidthMm;
				num4 = ((FoundationSolidInfo.MinX + FoundationSolidInfo.MaxX) * 0.5 - double_3).swCnd3aqcXu();
				num5 = ((FoundationSolidInfo.MinY + FoundationSolidInfo.MaxY) * 0.5 - double_4).swCnd3aqcXu();
				_003C_003Ec__DisplayClass10_.x4QZdujiJI6 = (FoundationSolidInfo.MinX - double_3).swCnd3aqcXu();
				_003C_003Ec__DisplayClass10_.qkQZd1M5Ol6 = (FoundationSolidInfo.MinY - double_4).swCnd3aqcXu();
				if (FoundationSolidInfo.Outline != null && FoundationSolidInfo.Outline.Count >= 3)
				{
					val = Enumerable.ToList<ValueTuple<double, double>>(Enumerable.Select<ValueTuple<double, double>, ValueTuple<double, double>>((System.Collections.Generic.IEnumerable<ValueTuple<double, double>>)FoundationSolidInfo.Outline, (Func<ValueTuple<double, double>, ValueTuple<double, double>>)_003C_003Ec__DisplayClass10_.T0kZd5UxMym));
				}
				flag = FoundationSolidInfo.IsCircular || (val.Count >= 8 && Math.Abs(num - num2) <= 15.0);
			}
		}
		catch
		{
		}
		if (flag)
		{
			goto IL_027f;
		}
		FamilyInstance obj2 = element_0 as FamilyInstance;
		object obj3;
		if (obj2 != null)
		{
			FamilySymbol symbol = obj2.Symbol;
			if (symbol != null)
			{
				obj3 = symbol.FamilyName;
				if (obj3 != null)
				{
					goto IL_02f3;
				}
			}
			else
			{
				obj3 = null;
			}
		}
		else
		{
			obj3 = null;
		}
		obj3 = element_0.Name ?? "";
		goto IL_02f3;
		IL_027f:
		double num6 = Math.Round((boundingBoxXYZ.Max.Z - double_5).swCnd3aqcXu(), 0);
		if (!(num6 >= 80.0) || num6 > double_2 * 0.9)
		{
			num6 = 100.0;
		}
		Parameter parameter = element_0.get_Parameter(BuiltInParameter.DOOR_NUMBER);
		object obj4;
		if (parameter != null)
		{
			obj4 = parameter.AsString();
			if (obj4 != null)
			{
				goto IL_038e;
			}
		}
		else
		{
			obj4 = null;
		}
		obj4 = "";
		goto IL_038e;
		IL_02f3:
		string text = (string)obj3;
		if (text.IndexOf("TRON", (StringComparison)5) >= 0 || text.IndexOf("ROUND", (StringComparison)5) >= 0 || text.IndexOf("CIRC", (StringComparison)5) >= 0 || text.IndexOf("BTLT", (StringComparison)5) >= 0 || text.IndexOf("LY TAM", (StringComparison)5) >= 0)
		{
			flag = true;
		}
		goto IL_027f;
		IL_038e:
		string mark = (string)obj4;
		action_0.Invoke(new FoundationPileInfo
		{
			ElementId = element_0.Id,
			Mark = mark,
			CenterXMm = Math.Round(num4, 0),
			CenterYMm = Math.Round(num5, 0),
			WidthXMm = Math.Max(150.0, Math.Round(num, 0)),
			WidthYMm = Math.Max(150.0, Math.Round(num2, 0)),
			EmbedmentMm = num6,
			IsCircular = flag,
			OutlineVertices = val
		});
	}

	private static bool QRlUPr1qGEU(Document document_0, object object_1, double double_0, double double_1)
	{
		_003C_003Ec__DisplayClass11_0 _003C_003Ec__DisplayClass11_ = new _003C_003Ec__DisplayClass11_0();
		if (!(object_1 is Wall wall))
		{
			return false;
		}
		if ((((Element)wall).get_Parameter(BuiltInParameter.WALL_STRUCTURAL_SIGNIFICANT)?.AsInteger() ?? 0) == 1)
		{
			try
			{
				if (wall.StructuralUsage == StructuralWallUsage.NonBearing)
				{
					return false;
				}
			}
			catch
			{
			}
			_003C_003Ec__DisplayClass11_.AGxZdqbmiuQ = FBVUPS4X347(string.Concat(new string[5]
			{
				wall.WallType?.FamilyName,
				" ",
				wall.WallType?.Name,
				" ",
				wall.Name
			}));
			Autodesk.Revit.DB.Material material = null;
			try
			{
				CompoundStructure compoundStructure = wall.WallType?.GetCompoundStructure();
				if (compoundStructure != null)
				{
					int structuralMaterialIndex = compoundStructure.StructuralMaterialIndex;
					if (structuralMaterialIndex >= 0 && structuralMaterialIndex < compoundStructure.LayerCount)
					{
						material = document_0.GetElement(compoundStructure.GetMaterialId(structuralMaterialIndex)) as Autodesk.Revit.DB.Material;
					}
				}
				if (material == null)
				{
					Parameter parameter = ((Element)wall.WallType)?.get_Parameter(BuiltInParameter.STRUCTURAL_MATERIAL_PARAM);
					if (parameter != null && parameter.StorageType == StorageType.ElementId)
					{
						material = document_0.GetElement(parameter.AsElementId()) as Autodesk.Revit.DB.Material;
					}
				}
			}
			catch
			{
			}
			_003C_003Ec__DisplayClass11_.Ks9Zdg16Ey7 = FBVUPS4X347(material?.Name + " " + material?.MaterialClass);
			string[] array = new string[9] { "BTCT", "BE TONG", "BETONG", "CONCRETE", "BETON", "VACH", "SHEAR", "RC ", "CORE" };
			string[] obj3 = new string[16]
			{
				"GACH", "BRICK", "XAY", "BLOCK", "AAC", "KIEN TRUC", "KIENTRUC", "ARCH", "THACH CAO", "GYPSUM",
				"KINH", "GLASS", "CURTAIN", "MASONRY", "PANEL", "TOLE"
			};
			bool flag = Enumerable.Any<string>((System.Collections.Generic.IEnumerable<string>)array, (Func<string, bool>)_003C_003Ec__DisplayClass11_.tvAZd7c9wtS);
			if (Enumerable.Any<string>((System.Collections.Generic.IEnumerable<string>)obj3, (Func<string, bool>)_003C_003Ec__DisplayClass11_.PmyZdOZoNeg) && !flag)
			{
				return false;
			}
			try
			{
				if (wall.WallType != null && wall.WallType.Kind != WallKind.Basic)
				{
					return false;
				}
			}
			catch
			{
			}
			try
			{
				if (material != null && material.StructuralAssetId != ElementId.InvalidElementId)
				{
					StructuralAsset structuralAsset = (document_0.GetElement(material.StructuralAssetId) as PropertySetElement)?.GetStructuralAsset();
					if (structuralAsset != null)
					{
						StructuralAssetClass structuralAssetClass = structuralAsset.StructuralAssetClass;
						if (structuralAssetClass != StructuralAssetClass.Concrete && structuralAssetClass != StructuralAssetClass.Generic && !flag)
						{
							return false;
						}
					}
				}
			}
			catch
			{
			}
			BoundingBoxXYZ boundingBoxXYZ = ((Element)wall).get_BoundingBox((View)null);
			if (boundingBoxXYZ == null)
			{
				return false;
			}
			double num = 0.49212598425196846;
			if (!(boundingBoxXYZ.Min.Z <= double_1 + num))
			{
				return false;
			}
			if (!(boundingBoxXYZ.Max.Z < double_1 + num))
			{
				return true;
			}
			return false;
		}
		return false;
	}

	private static void iTtUPXpfTB4(Element element_0, bool bool_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, List<FoundationColumnNeck> list_0)
	{
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_072c: Unknown result type (might be due to invalid IL or missing references)
		//IL_073b: Unknown result type (might be due to invalid IL or missing references)
		//IL_074a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0759: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass12_0 _003C_003Ec__DisplayClass12_ = new _003C_003Ec__DisplayClass12_0();
		_003C_003Ec__DisplayClass12_.zfYZdkud1IP = element_0;
		BoundingBoxXYZ boundingBoxXYZ = _003C_003Ec__DisplayClass12_.zfYZdkud1IP.get_BoundingBox((View)null);
		if (boundingBoxXYZ == null || !(boundingBoxXYZ.Min.Z <= double_5 + 1.5) || !(boundingBoxXYZ.Max.Z >= double_4 - 0.5))
		{
			return;
		}
		_003C_003Ec__DisplayClass12_.CA9Zd44v05H = (boundingBoxXYZ.Min.X - double_2).swCnd3aqcXu();
		double num = (boundingBoxXYZ.Max.X - double_2).swCnd3aqcXu();
		_003C_003Ec__DisplayClass12_.wOTZdoU76Fp = (boundingBoxXYZ.Min.Y - double_3).swCnd3aqcXu();
		double num2 = (boundingBoxXYZ.Max.Y - double_3).swCnd3aqcXu();
		if (!(num >= -100.0) || _003C_003Ec__DisplayClass12_.CA9Zd44v05H > double_0 + 100.0 || num2 < -100.0 || !(_003C_003Ec__DisplayClass12_.wOTZdoU76Fp <= double_1 + 100.0))
		{
			return;
		}
		List<ValueTuple<double, double>> list_1 = new List<ValueTuple<double, double>>();
		try
		{
			FoundationSolidDetectionResult foundationSolidDetectionResult = FoundationSolidDetector.VJNiNvlqLiZ(_003C_003Ec__DisplayClass12_.zfYZdkud1IP);
			FoundationSolidInfo FoundationSolidInfo = foundationSolidDetectionResult.Selected ?? Enumerable.FirstOrDefault<FoundationSolidInfo>((System.Collections.Generic.IEnumerable<FoundationSolidInfo>)foundationSolidDetectionResult.Candidates);
			if (FoundationSolidInfo != null)
			{
				_003C_003Ec__DisplayClass12_.CA9Zd44v05H = (FoundationSolidInfo.MinX - double_2).swCnd3aqcXu();
				num = (FoundationSolidInfo.MaxX - double_2).swCnd3aqcXu();
				_003C_003Ec__DisplayClass12_.wOTZdoU76Fp = (FoundationSolidInfo.MinY - double_3).swCnd3aqcXu();
				num2 = (FoundationSolidInfo.MaxY - double_3).swCnd3aqcXu();
				if (FoundationSolidInfo.Outline != null && FoundationSolidInfo.Outline.Count >= 3)
				{
					list_1 = Enumerable.ToList<ValueTuple<double, double>>(Enumerable.Select<ValueTuple<double, double>, ValueTuple<double, double>>((System.Collections.Generic.IEnumerable<ValueTuple<double, double>>)FoundationSolidInfo.Outline, (Func<ValueTuple<double, double>, ValueTuple<double, double>>)_003C_003Ec__DisplayClass12_.ytbZdahFu7n));
				}
			}
		}
		catch
		{
		}
		double num3 = Math.Max(0.0, _003C_003Ec__DisplayClass12_.CA9Zd44v05H);
		double num4 = Math.Min(double_0, num);
		double num5 = Math.Max(0.0, _003C_003Ec__DisplayClass12_.wOTZdoU76Fp);
		double num6 = Math.Min(double_1, num2);
		if (!(num4 > num3 + 80.0) || !(num6 > num5 + 80.0))
		{
			return;
		}
		double num7 = (_003C_003Ec__DisplayClass12_.CA9Zd44v05H + num) * 0.5;
		double num8 = (_003C_003Ec__DisplayClass12_.wOTZdoU76Fp + num2) * 0.5;
		if (!bool_0 && (!(num7 >= -20.0) || num7 > double_0 + 20.0 || num8 < -20.0 || num8 > double_1 + 20.0))
		{
			return;
		}
		_003C_003Ec__DisplayClass12_.TaJZdALGysu = (num3 + num4) * 0.5;
		_003C_003Ec__DisplayClass12_.PrfZdFTmNOS = (num5 + num6) * 0.5;
		double num9 = Math.Max(100.0, Math.Round(num4 - num3, 0));
		double num10 = Math.Max(100.0, Math.Round(num6 - num5, 0));
		if (Enumerable.Any<FoundationColumnNeck>((System.Collections.Generic.IEnumerable<FoundationColumnNeck>)list_0, (Func<FoundationColumnNeck, bool>)_003C_003Ec__DisplayClass12_.zAgZdKIjohr) || Enumerable.Any<FoundationColumnNeck>((System.Collections.Generic.IEnumerable<FoundationColumnNeck>)list_0, (Func<FoundationColumnNeck, bool>)_003C_003Ec__DisplayClass12_.z81ZdEocJ3f))
		{
			return;
		}
		var enumerator = list_0.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				FoundationColumnNeck current = enumerator.Current;
				double num11 = current.CenterXMm - current.WidthXMm * 0.5;
				double num12 = current.CenterXMm + current.WidthXMm * 0.5;
				double num13 = current.CenterYMm - current.WidthYMm * 0.5;
				double num14 = current.CenterYMm + current.WidthYMm * 0.5;
				double num15 = Math.Min(num12, num4) - Math.Max(num11, num3);
				double num16 = Math.Min(num14, num6) - Math.Max(num13, num5);
				if (!(num15 <= 0.0) && !(num16 <= 0.0))
				{
					double num17 = num15 * num16;
					double num18 = Math.Max(1.0, num9 * num10);
					double num19 = Math.Max(1.0, current.WidthXMm * current.WidthYMm);
					if (!(num17 < 0.6 * Math.Min(num18, num19)))
					{
						return;
					}
				}
			}
		}
		finally
		{
			((System.IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
		}
		list_1 = UnjUP0Z1Ok6(list_1, num3, num5, num4, num6);
		if (list_1.Count < 3)
		{
			List<ValueTuple<double, double>> obj2 = new List<ValueTuple<double, double>>();
			obj2.Add(new ValueTuple<double, double>(num3, num5));
			obj2.Add(new ValueTuple<double, double>(num4, num5));
			obj2.Add(new ValueTuple<double, double>(num4, num6));
			obj2.Add(new ValueTuple<double, double>(num3, num6));
			list_1 = obj2;
		}
		string text = _003C_003Ec__DisplayClass12_.zfYZdkud1IP.get_Parameter(BuiltInParameter.DOOR_NUMBER)?.AsString();
		if (string.IsNullOrWhiteSpace(text))
		{
			text = ((!bool_0) ? "C1" : "V1");
		}
		double neckHeightMm = double_6;
		double num20 = Math.Round((boundingBoxXYZ.Max.Z - double_5).swCnd3aqcXu(), 0);
		if (num20 < 200.0 || !(num20 <= 2400.0))
		{
			double num21 = Math.Round((_003C_003Ec__DisplayClass12_.zfYZdkud1IP.get_Parameter(BuiltInParameter.INSTANCE_LENGTH_PARAM)?.AsDouble() ?? 0.0).swCnd3aqcXu(), 0);
			if (!(num21 < 200.0) && num21 <= 2400.0)
			{
				neckHeightMm = num21;
			}
		}
		else
		{
			neckHeightMm = num20;
		}
		int int_ = 2;
		int int_2 = 3;
		double double_7 = 20.0;
		double double_8 = 6.0;
		double double_9 = 100.0;
		double coverMm = 25.0;
		Parameter parameter = _003C_003Ec__DisplayClass12_.zfYZdkud1IP.LookupParameter("HT_Cot_ThepChu_B");
		object obj3;
		if (parameter != null)
		{
			obj3 = parameter.AsString();
			if (obj3 != null)
			{
				goto IL_0541;
			}
		}
		else
		{
			obj3 = null;
		}
		obj3 = "";
		goto IL_0541;
		IL_0541:
		string text2 = (string)obj3;
		Parameter parameter2 = _003C_003Ec__DisplayClass12_.zfYZdkud1IP.LookupParameter("HT_Cot_ThepChu_H");
		object obj4;
		if (parameter2 != null)
		{
			obj4 = parameter2.AsString();
			if (obj4 != null)
			{
				goto IL_0565;
			}
		}
		else
		{
			obj4 = null;
		}
		obj4 = "";
		goto IL_0565;
		IL_05cf:
		object obj5;
		string text3 = (string)obj5;
		double lapMultiplier = 40.0;
		Parameter parameter3 = _003C_003Ec__DisplayClass12_.zfYZdkud1IP.LookupParameter("HT_Cot_HeSoNoi") ?? _003C_003Ec__DisplayClass12_.zfYZdkud1IP.LookupParameter("LapLengthMultiplier");
		if (parameter3 != null)
		{
			if (parameter3.StorageType != StorageType.Double || !(parameter3.AsDouble() >= 10.0))
			{
				if (parameter3.StorageType != StorageType.Integer || parameter3.AsInteger() < 10)
				{
					double num22 = default(double);
					if (parameter3.StorageType == StorageType.String && double.TryParse(parameter3.AsString(), (NumberStyles)511, (IFormatProvider)(object)CultureInfo.InvariantCulture, out num22) && num22 >= 10.0)
					{
						lapMultiplier = num22;
					}
				}
				else
				{
					lapMultiplier = parameter3.AsInteger();
				}
			}
			else
			{
				lapMultiplier = Math.Round(parameter3.AsDouble(), 0);
			}
		}
		rL7UPfphp8a(text2, ref int_, ref double_7);
		string text4;
		rL7UPfphp8a(text4, ref int_2, ref double_7);
		if (string.IsNullOrWhiteSpace(text2) && string.IsNullOrWhiteSpace(text4) && !string.IsNullOrWhiteSpace(text3))
		{
			Match val = Regex.Match(text3, "(\\d+)\\s*[dDØøΦ]\\s*(\\d+)");
			if (((Group)val).Success)
			{
				int num23 = int.Parse(((Capture)val.Groups[1]).Value);
				double_7 = double.Parse(((Capture)val.Groups[2]).Value);
				int_ = 2;
				int_2 = Math.Max(2, (num23 - 4) / 2 + 2);
			}
		}
		object obj6;
		cxOUPIyf7AQ((string)obj6, ref double_8, ref double_9);
		string text5 = "MacDinh";
		if (!string.IsNullOrWhiteSpace(text2) || !string.IsNullOrWhiteSpace(text4))
		{
			text5 = "HT_Cot";
		}
		else if (!string.IsNullOrWhiteSpace(text3) && Regex.IsMatch(text3, "(\\d+)\\s*[dDØøΦ]\\s*(\\d+)"))
		{
			text5 = "ETABS";
		}
		if (!string.IsNullOrWhiteSpace((string)obj6) && text5 == "MacDinh")
		{
			text5 = "HT_Cot";
		}
		if (!bool_0 && Cm2UP2vn7L6(_003C_003Ec__DisplayClass12_.zfYZdkud1IP, double_5, num9, num10, ref int_, ref int_2, ref double_7, ref double_8, ref double_9))
		{
			text5 = "Revit";
		}
		string text6;
		list_0.Add(new FoundationColumnNeck
		{
			ElementId = _003C_003Ec__DisplayClass12_.zfYZdkud1IP.Id,
			IsWall = bool_0,
			Mark = text,
			CenterXMm = Math.Round(_003C_003Ec__DisplayClass12_.TaJZdALGysu, 0),
			CenterYMm = Math.Round(_003C_003Ec__DisplayClass12_.PrfZdFTmNOS, 0),
			WidthXMm = num9,
			WidthYMm = num10,
			NeckHeightMm = neckHeightMm,
			CoverMm = coverMm,
			BarsCountB = Math.Max(2, int_),
			BarsCountH = Math.Max(2, int_2),
			MainBarDiaMm = double_7,
			StirrupDiaMm = double_8,
			StirrupSpacingMm = double_9,
			LapMultiplier = lapMultiplier,
			SubStirrupSpec = text6.Trim(),
			RebarSource = text5,
			OutlineVertices = list_1
		});
		return;
		IL_05ab:
		object obj7;
		text6 = (string)obj7;
		Parameter parameter4 = _003C_003Ec__DisplayClass12_.zfYZdkud1IP.LookupParameter("HT_Cot_Nhan_Etabs");
		if (parameter4 != null)
		{
			obj5 = parameter4.AsString();
			if (obj5 != null)
			{
				goto IL_05cf;
			}
		}
		else
		{
			obj5 = null;
		}
		obj5 = "";
		goto IL_05cf;
		IL_0565:
		text4 = (string)obj4;
		Parameter parameter5 = _003C_003Ec__DisplayClass12_.zfYZdkud1IP.LookupParameter("HT_Cot_ThepDai_Chinh");
		if (parameter5 != null)
		{
			obj6 = parameter5.AsString();
			if (obj6 != null)
			{
				goto IL_0589;
			}
		}
		else
		{
			obj6 = null;
		}
		obj6 = "";
		goto IL_0589;
		IL_0589:
		Parameter parameter6 = _003C_003Ec__DisplayClass12_.zfYZdkud1IP.LookupParameter("HT_Cot_ThepDai_CT");
		if (parameter6 != null)
		{
			obj7 = parameter6.AsString();
			if (obj7 != null)
			{
				goto IL_05ab;
			}
		}
		else
		{
			obj7 = null;
		}
		obj7 = "";
		goto IL_05ab;
	}

	internal static List<ValueTuple<double, double>> UnjUP0Z1Ok6(List<ValueTuple<double, double>> list_0, double double_0, double double_1, double double_2, double double_3)
	{
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass13_0 _003C_003Ec__DisplayClass13_ = new _003C_003Ec__DisplayClass13_0();
		_003C_003Ec__DisplayClass13_.NAwZpH5yJQ4 = double_0;
		_003C_003Ec__DisplayClass13_.xPEZpUFIUc0 = double_2;
		_003C_003Ec__DisplayClass13_.gUHZpLBfqgI = double_1;
		_003C_003Ec__DisplayClass13_.JmHZpCYWr2F = double_3;
		List<ValueTuple<double, double>> val = new List<ValueTuple<double, double>>();
		if (list_0 == null || list_0.Count < 3 || _003C_003Ec__DisplayClass13_.xPEZpUFIUc0 <= _003C_003Ec__DisplayClass13_.NAwZpH5yJQ4 || !(_003C_003Ec__DisplayClass13_.JmHZpCYWr2F > _003C_003Ec__DisplayClass13_.gUHZpLBfqgI))
		{
			return val;
		}
		var enumerator = gZ6UPWo2ZYp(gZ6UPWo2ZYp(gZ6UPWo2ZYp(gZ6UPWo2ZYp(Enumerable.ToList<ValueTuple<double, double>>(Enumerable.Where<ValueTuple<double, double>>((System.Collections.Generic.IEnumerable<ValueTuple<double, double>>)list_0, _003C_003Ec._003C_003E9__13_3 ?? (_003C_003Ec._003C_003E9__13_3 = _003C_003Ec._003C_003E9._003CClipOutlineToRect_003Eb__13_3))), _003C_003Ec__DisplayClass13_.yGgZdYrkEgo, _003C_003Ec__DisplayClass13_.L1SZddRfqDw), _003C_003Ec__DisplayClass13_.htmZdpR35Er, _003C_003Ec__DisplayClass13_.HogZdtT3gUF), _003C_003Ec__DisplayClass13_.rJtZdz0hqFx, _003C_003Ec__DisplayClass13_.hN2ZpV4Jpij), _003C_003Ec__DisplayClass13_.LBhZpnMRwLO, _003C_003Ec__DisplayClass13_.z1pZps43SqB).GetEnumerator();
		try
		{
			ValueTuple<double, double> val2 = default(ValueTuple<double, double>);
			while (enumerator.MoveNext())
			{
				ValueTuple<double, double> current = enumerator.Current;
				val2 = new ValueTuple<double, double>(Math.Round(current.Item1, 1), Math.Round(current.Item2, 1));
				if (val.Count == 0 || Math.Abs(val[val.Count - 1].Item1 - val2.Item1) > 0.5 || Math.Abs(val[val.Count - 1].Item2 - val2.Item2) > 0.5)
				{
					val.Add(val2);
				}
			}
		}
		finally
		{
			((System.IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
		}
		if (val.Count >= 2 && Math.Abs(val[0].Item1 - val[val.Count - 1].Item1) <= 0.5 && Math.Abs(val[0].Item2 - val[val.Count - 1].Item2) <= 0.5)
		{
			val.RemoveAt(val.Count - 1);
		}
		if (val.Count >= 3)
		{
			return val;
		}
		return new List<ValueTuple<double, double>>();
	}

	private static bool Cm2UP2vn7L6(Element element_0, double double_0, double double_1, double double_2, ref int int_0, ref int int_1, ref double double_3, ref double double_4, ref double double_5)
	{
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			_003C_003Ec__DisplayClass14_0 _003C_003Ec__DisplayClass14_ = new _003C_003Ec__DisplayClass14_0();
			Document document = element_0.Document;
			RebarHostData rebarHostData = RebarHostData.GetRebarHostData(element_0);
			if (rebarHostData == null)
			{
				return false;
			}
			System.Collections.Generic.IList<Rebar> rebarsInHost = rebarHostData.GetRebarsInHost();
			if (rebarsInHost != null && ((System.Collections.Generic.ICollection<Rebar>)rebarsInHost).Count != 0)
			{
				List<ValueTuple<double, double>> val = new List<ValueTuple<double, double>>();
				List<double> val2 = new List<double>();
				double num = 1.7976931348623157E+308;
				double num2 = 0.0;
				double num3 = 1.7976931348623157E+308;
				System.Collections.Generic.IEnumerator<Rebar> enumerator = ((System.Collections.Generic.IEnumerable<Rebar>)rebarsInHost).GetEnumerator();
				try
				{
					while (((System.Collections.IEnumerator)enumerator).MoveNext())
					{
						Rebar current = enumerator.Current;
						try
						{
							double num4 = StairRebarUtils.uegntidW0Fn(document.GetElement(current.GetTypeId()) as RebarBarType);
							int num5 = Math.Max(1, current.NumberOfBarPositions);
							System.Collections.Generic.IList<Curve> centerlineCurves = current.GetCenterlineCurves(false, true, true, MultiplanarOption.IncludeOnlyPlanarCurves, 0);
							if (centerlineCurves == null || ((System.Collections.Generic.ICollection<Curve>)centerlineCurves).Count == 0)
							{
								continue;
							}
							bool num6 = Enumerable.Any<Line>(Enumerable.OfType<Line>((System.Collections.IEnumerable)centerlineCurves), _003C_003Ec._003C_003E9__14_6 ?? (_003C_003Ec._003C_003E9__14_6 = _003C_003Ec._003C_003E9._003CTryReadColumnRebarFromModel_003Eb__14_6));
							bool flag = Enumerable.All<Curve>((System.Collections.Generic.IEnumerable<Curve>)centerlineCurves, _003C_003Ec._003C_003E9__14_7 ?? (_003C_003Ec._003C_003E9__14_7 = _003C_003Ec._003C_003E9._003CTryReadColumnRebarFromModel_003Eb__14_7));
							if (num6)
							{
								for (int i = 0; i < num5; i++)
								{
									_003C_003Ec__DisplayClass14_1 _003C_003Ec__DisplayClass14_2 = new _003C_003Ec__DisplayClass14_1();
									if (!current.DoesBarExistAtPosition(i))
									{
										continue;
									}
									System.Collections.Generic.IList<Curve> centerlineCurves2 = current.GetCenterlineCurves(false, true, true, MultiplanarOption.IncludeOnlyPlanarCurves, i);
									Line line = ((centerlineCurves2 == null) ? null : Enumerable.FirstOrDefault<Line>((System.Collections.Generic.IEnumerable<Line>)Enumerable.OrderByDescending<Line, double>(Enumerable.Where<Line>(Enumerable.OfType<Line>((System.Collections.IEnumerable)centerlineCurves2), _003C_003Ec._003C_003E9__14_8 ?? (_003C_003Ec._003C_003E9__14_8 = _003C_003Ec._003C_003E9._003CTryReadColumnRebarFromModel_003Eb__14_8)), _003C_003Ec._003C_003E9__14_9 ?? (_003C_003Ec._003C_003E9__14_9 = _003C_003Ec._003C_003E9._003CTryReadColumnRebarFromModel_003Eb__14_9))));
									if (line == null)
									{
										continue;
									}
									XYZ xYZ = line.GetEndPoint(0);
									try
									{
										xYZ = current.GetMovedBarTransform(i).OfPoint(xYZ);
									}
									catch
									{
									}
									_003C_003Ec__DisplayClass14_2.x94ZpxRb1jj = Math.Round(xYZ.X * 304.8 / 5.0) * 5.0;
									_003C_003Ec__DisplayClass14_2.wlnZpmviMaL = Math.Round(xYZ.Y * 304.8 / 5.0) * 5.0;
									if (!Enumerable.Any<ValueTuple<double, double>>((System.Collections.Generic.IEnumerable<ValueTuple<double, double>>)val, (Func<ValueTuple<double, double>, bool>)_003C_003Ec__DisplayClass14_2.GdtZp9gHmJt))
									{
										val.Add(new ValueTuple<double, double>(_003C_003Ec__DisplayClass14_2.x94ZpxRb1jj, _003C_003Ec__DisplayClass14_2.wlnZpmviMaL));
										if (num4 > 0.0)
										{
											val2.Add(num4);
										}
									}
								}
							}
							else if (flag)
							{
								double num7 = ((current.LayoutRule != RebarLayoutRule.Single) ? (current.MaxSpacing * 304.8) : 1.7976931348623157E+308);
								double num8 = Math.Abs(centerlineCurves[0].GetEndPoint(0).Z - double_0);
								if (!(num8 >= num3 - 0.5) || (Math.Abs(num8 - num3) <= 0.5 && num7 < num))
								{
									num3 = num8;
									num = num7;
									num2 = num4;
								}
							}
						}
						catch
						{
						}
					}
				}
				finally
				{
					((System.IDisposable)enumerator)?.Dispose();
				}
				if (!(num2 <= 0.0))
				{
					double_4 = Math.Round(num2, 0);
				}
				if (num < 1000000.0 && num > 20.0)
				{
					double_5 = Math.Round(num, 0);
				}
				if (val.Count >= 4)
				{
					_003C_003Ec__DisplayClass14_.J59ZpMfFnwv = Enumerable.Min<ValueTuple<double, double>>((System.Collections.Generic.IEnumerable<ValueTuple<double, double>>)val, _003C_003Ec._003C_003E9__14_0 ?? (_003C_003Ec._003C_003E9__14_0 = _003C_003Ec._003C_003E9._003CTryReadColumnRebarFromModel_003Eb__14_0));
					_003C_003Ec__DisplayClass14_.K02ZplDw0Qt = Enumerable.Min<ValueTuple<double, double>>((System.Collections.Generic.IEnumerable<ValueTuple<double, double>>)val, _003C_003Ec._003C_003E9__14_1 ?? (_003C_003Ec._003C_003E9__14_1 = _003C_003Ec._003C_003E9._003CTryReadColumnRebarFromModel_003Eb__14_1));
					int num9 = Math.Max(2, Enumerable.Count<ValueTuple<double, double>>((System.Collections.Generic.IEnumerable<ValueTuple<double, double>>)val, (Func<ValueTuple<double, double>, bool>)_003C_003Ec__DisplayClass14_.GYgZpiAV3UJ));
					int num10 = Math.Max(2, Enumerable.Count<ValueTuple<double, double>>((System.Collections.Generic.IEnumerable<ValueTuple<double, double>>)val, (Func<ValueTuple<double, double>, bool>)_003C_003Ec__DisplayClass14_.f0WZpeKsP9I));
					if (double_1 > double_2)
					{
						int_0 = num10;
						int_1 = num9;
					}
					else
					{
						int_0 = num9;
						int_1 = num10;
					}
					if (val2.Count > 0)
					{
						double_3 = Enumerable.First<IGrouping<double, double>>((System.Collections.Generic.IEnumerable<IGrouping<double, double>>)Enumerable.OrderByDescending<IGrouping<double, double>, int>(Enumerable.GroupBy<double, double>((System.Collections.Generic.IEnumerable<double>)val2, _003C_003Ec._003C_003E9__14_4 ?? (_003C_003Ec._003C_003E9__14_4 = _003C_003Ec._003C_003E9._003CTryReadColumnRebarFromModel_003Eb__14_4)), _003C_003Ec._003C_003E9__14_5 ?? (_003C_003Ec._003C_003E9__14_5 = _003C_003Ec._003C_003E9._003CTryReadColumnRebarFromModel_003Eb__14_5))).Key;
					}
					return true;
				}
				return false;
			}
			return false;
		}
		catch
		{
			return false;
		}
	}

	private static void rL7UPfphp8a(string string_0, ref int int_0, ref double double_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return;
		}
		Match val = Regex.Match(string_0.Trim(), "(\\d+)\\s*[dDØøΦfF]\\s*(\\d+(\\.\\d+)?)");
		if (((Group)val).Success)
		{
			int num = default(int);
			if (int.TryParse(((Capture)val.Groups[1]).Value, out num) && num >= 2)
			{
				int_0 = num;
			}
			double num2 = default(double);
			if (double.TryParse(((Capture)val.Groups[2]).Value, (NumberStyles)511, (IFormatProvider)(object)CultureInfo.InvariantCulture, out num2) && num2 >= 6.0)
			{
				double_0 = num2;
			}
		}
	}

	private static void cxOUPIyf7AQ(string string_0, ref double double_0, ref double double_1)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return;
		}
		Match val = Regex.Match(string_0.Trim(), "[dDØøΦfF]?\\s*(\\d+(\\.\\d+)?)\\s*[aA@/-]\\s*(\\d+(\\.\\d+)?)");
		if (((Group)val).Success)
		{
			double num = default(double);
			if (double.TryParse(((Capture)val.Groups[1]).Value, (NumberStyles)511, (IFormatProvider)(object)CultureInfo.InvariantCulture, out num) && !(num < 4.0))
			{
				double_0 = num;
			}
			double num2 = default(double);
			if (double.TryParse(((Capture)val.Groups[3]).Value, (NumberStyles)511, (IFormatProvider)(object)CultureInfo.InvariantCulture, out num2) && num2 >= 30.0)
			{
				double_1 = num2;
			}
		}
	}

	private static void Qj8UPyg8Avc(Element element_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, List<FoundationBeamCrossing> list_0)
	{
		_003C_003Ec__DisplayClass17_0 _003C_003Ec__DisplayClass17_ = new _003C_003Ec__DisplayClass17_0();
		BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
		if (boundingBoxXYZ == null || !(boundingBoxXYZ.Min.Z <= double_6 + 1.0) || !(boundingBoxXYZ.Max.Z >= double_5 - 0.5))
		{
			return;
		}
		double num = (boundingBoxXYZ.Min.X - double_3).swCnd3aqcXu();
		double num2 = (boundingBoxXYZ.Max.X - double_3).swCnd3aqcXu();
		double num3 = (boundingBoxXYZ.Min.Y - double_4).swCnd3aqcXu();
		double num4 = (boundingBoxXYZ.Max.Y - double_4).swCnd3aqcXu();
		if (!(num2 >= -250.0) || num > double_0 + 250.0 || num4 < -250.0 || !(num3 <= double_1 + 250.0))
		{
			return;
		}
		double num5 = boundingBoxXYZ.Min.Z;
		double num6 = boundingBoxXYZ.Max.Z;
		_003C_003Ec__DisplayClass17_.phsZpNS4QMI = num2 - num >= num4 - num3;
		if (element_0.Location is LocationCurve locationCurve && locationCurve.Curve != null)
		{
			XYZ endPoint = locationCurve.Curve.GetEndPoint(0);
			XYZ endPoint2 = locationCurve.Curve.GetEndPoint(1);
			_003C_003Ec__DisplayClass17_.phsZpNS4QMI = Math.Abs(endPoint2.X - endPoint.X) >= Math.Abs(endPoint2.Y - endPoint.Y);
		}
		try
		{
			FoundationSolidDetectionResult foundationSolidDetectionResult = FoundationSolidDetector.VJNiNvlqLiZ(element_0);
			FoundationSolidInfo FoundationSolidInfo = foundationSolidDetectionResult.Selected ?? Enumerable.FirstOrDefault<FoundationSolidInfo>((System.Collections.Generic.IEnumerable<FoundationSolidInfo>)foundationSolidDetectionResult.Candidates);
			if (FoundationSolidInfo != null)
			{
				num = (FoundationSolidInfo.MinX - double_3).swCnd3aqcXu();
				num2 = (FoundationSolidInfo.MaxX - double_3).swCnd3aqcXu();
				num3 = (FoundationSolidInfo.MinY - double_4).swCnd3aqcXu();
				num4 = (FoundationSolidInfo.MaxY - double_4).swCnd3aqcXu();
				num5 = FoundationSolidInfo.MinZ;
				num6 = FoundationSolidInfo.MaxZ;
			}
		}
		catch
		{
		}
		double num7 = Math.Max(150.0, Math.Round((num6 - num5).swCnd3aqcXu(), 0));
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		double num8;
		if (!_003C_003Ec__DisplayClass17_.phsZpNS4QMI)
		{
			num8 = Math.Max(150.0, Math.Round(num2 - num, 0));
			_003C_003Ec__DisplayClass17_.TZhZpcdNONC = Math.Round((num + num2) * 0.5, 0);
			if (!(_003C_003Ec__DisplayClass17_.TZhZpcdNONC >= 40.0) || !(_003C_003Ec__DisplayClass17_.TZhZpcdNONC <= double_0 - 40.0))
			{
				return;
			}
			flag3 = !(num3 >= -30.0) && num4 > -150.0;
			flag4 = !(num4 <= double_1 + 30.0) && num3 < double_1 + 150.0;
			if (!flag3 && !flag4)
			{
				return;
			}
		}
		else
		{
			num8 = Math.Max(150.0, Math.Round(num4 - num3, 0));
			_003C_003Ec__DisplayClass17_.TZhZpcdNONC = Math.Round((num3 + num4) * 0.5, 0);
			if (!(_003C_003Ec__DisplayClass17_.TZhZpcdNONC >= 40.0) || !(_003C_003Ec__DisplayClass17_.TZhZpcdNONC <= double_1 - 40.0))
			{
				return;
			}
			flag = !(num >= -30.0) && num2 > -150.0;
			flag2 = !(num2 <= double_0 + 30.0) && num < double_0 + 150.0;
			if (!flag && !flag2)
			{
				return;
			}
		}
		FoundationBeamCrossing FoundationBeamCrossing = Enumerable.FirstOrDefault<FoundationBeamCrossing>((System.Collections.Generic.IEnumerable<FoundationBeamCrossing>)list_0, (Func<FoundationBeamCrossing, bool>)_003C_003Ec__DisplayClass17_.JyZZpj3p8iw);
		if (FoundationBeamCrossing == null)
		{
			string text = element_0.get_Parameter(BuiltInParameter.DOOR_NUMBER)?.AsString();
			if (string.IsNullOrWhiteSpace(text))
			{
				text = element_0.Name ?? "DM1";
			}
			list_0.Add(new FoundationBeamCrossing
			{
				ElementId = element_0.Id,
				Mark = text,
				SectionText = $"{text} ({num8:F0}x{num7:F0})",
				IsAlongX = _003C_003Ec__DisplayClass17_.phsZpNS4QMI,
				CenterCoordMm = _003C_003Ec__DisplayClass17_.TZhZpcdNONC,
				WidthMm = num8,
				HeightMm = num7,
				MinXMm = Math.Round(num, 0),
				MaxXMm = Math.Round(num2, 0),
				MinYMm = Math.Round(num3, 0),
				MaxYMm = Math.Round(num4, 0),
				TopZFromCapBaseMm = Math.Round((num6 - double_5).swCnd3aqcXu(), 0),
				BottomZFromCapBaseMm = Math.Round((num5 - double_5).swCnd3aqcXu(), 0),
				EntersLeft = flag,
				EntersRight = flag2,
				EntersBottom = flag3,
				EntersTop = flag4
			});
		}
		else
		{
			FoundationBeamCrossing.EntersLeft |= flag;
			FoundationBeamCrossing.EntersRight |= flag2;
			FoundationBeamCrossing.EntersBottom |= flag3;
			FoundationBeamCrossing.EntersTop |= flag4;
		}
	}

	[CompilerGenerated]
	internal static string FBVUPS4X347(string string_0)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Invalid comparison between Unknown and I4
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return "";
		}
		string text = string_0.Replace('Đ', 'D').Replace('đ', 'd').Normalize((NormalizationForm)2);
		StringBuilder val = new StringBuilder(text.Length);
		string text2 = text;
		foreach (char c in text2)
		{
			if ((int)CharUnicodeInfo.GetUnicodeCategory(c) != 5)
			{
				val.Append(char.ToUpperInvariant(c));
			}
		}
		return ((object)val).ToString();
	}

	[CompilerGenerated]
	internal static List<ValueTuple<double, double>> gZ6UPWo2ZYp(List<ValueTuple<double, double>> list_0, Func<ValueTuple<double, double>, bool> func_0, Func<ValueTuple<double, double>, ValueTuple<double, double>, ValueTuple<double, double>> func_1)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		List<ValueTuple<double, double>> val = new List<ValueTuple<double, double>>();
		if (list_0.Count != 0)
		{
			ValueTuple<double, double> val2 = list_0[list_0.Count - 1];
			var enumerator = list_0.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					ValueTuple<double, double> current = enumerator.Current;
					bool num = func_0.Invoke(current);
					bool flag = func_0.Invoke(val2);
					if (!num)
					{
						if (flag)
						{
							val.Add(func_1.Invoke(val2, current));
						}
					}
					else
					{
						if (!flag)
						{
							val.Add(func_1.Invoke(val2, current));
						}
						val.Add(current);
					}
					val2 = current;
				}
				return val;
			}
			finally
			{
				((System.IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
			}
		}
		return val;
	}

	[CompilerGenerated]
	internal static ValueTuple<double, double> zxLUP8d2R9K(double double_0, ValueTuple<double, double> valueTuple_0, ValueTuple<double, double> valueTuple_1)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		double num = ((Math.Abs(valueTuple_1.Item1 - valueTuple_0.Item1) >= 1E-09) ? ((double_0 - valueTuple_0.Item1) / (valueTuple_1.Item1 - valueTuple_0.Item1)) : 0.0);
		return new ValueTuple<double, double>(double_0, valueTuple_0.Item2 + num * (valueTuple_1.Item2 - valueTuple_0.Item2));
	}

	[CompilerGenerated]
	internal static ValueTuple<double, double> XCGUP5QajKj(double double_0, ValueTuple<double, double> valueTuple_0, ValueTuple<double, double> valueTuple_1)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		double num = ((Math.Abs(valueTuple_1.Item2 - valueTuple_0.Item2) >= 1E-09) ? ((double_0 - valueTuple_0.Item2) / (valueTuple_1.Item2 - valueTuple_0.Item2)) : 0.0);
		return new ValueTuple<double, double>(valueTuple_0.Item1 + num * (valueTuple_1.Item1 - valueTuple_0.Item1), double_0);
	}

	internal static bool uhurVIwPQH5ube75k9Ax()
	{
		return U4cXtLwPwCtUtO6uDOS4 == null;
	}
}
