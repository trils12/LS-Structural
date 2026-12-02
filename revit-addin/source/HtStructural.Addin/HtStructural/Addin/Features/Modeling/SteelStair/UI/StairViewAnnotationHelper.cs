using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;
using HtStructural.Addin.Features.Modeling.SteelStair.Drawing;
using HtStructural.Addin.Features.Modeling.SteelStair.SolidModel;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

namespace HtStructural.Addin.Features.Modeling.SteelStair.UI;

public static class StairViewAnnotationHelper
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static Func<SceneText, Rect> DkmJl4cjYyj;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<StairAnnotation, bool> _003C_003E9__7_0;

		public static Func<StairAnnotation, Rect> _003C_003E9__7_1;

		public static Func<Rect, bool> _003C_003E9__7_2;

		private static _003C_003Ec TooDW52OhbsioAucc125;

		static _003C_003Ec()
		{
			_003C_003E9 = new _003C_003Ec();
		}

		internal bool _003CJointBubbles_003Eb__7_0(StairAnnotation a)
		{
			if (a.Kind == StairAnnotationKind.Level)
			{
				return true;
			}
			return a.Kind == StairAnnotationKind.Axis;
		}

		internal Rect _003CJointBubbles_003Eb__7_1(StairAnnotation a)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return a.Bounds;
		}

		internal bool _003CJointBubbles_003Eb__7_2(Rect b)
		{
			return !b.IsEmpty;
		}

		internal static bool RajfhM2OwosMuw7egkae()
		{
			return TooDW52OhbsioAucc125 == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass7_0
	{
		public double oBdJlkGIEDZ;

		public List<Rect> QSHJlAJccdo;

		public StairViewDrawer uUyJlFBJpDx;

		public double tUKJlYDgPNU;

		internal static _003C_003Ec__DisplayClass7_0 II59B72O6RDehH4N1jaA;

		internal bool nWNJlosZCOV(double bx, double by)
		{
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass7_1 _003C_003Ec__DisplayClass7_ = new _003C_003Ec__DisplayClass7_1
			{
				hJlJlpYhS0e = new Rect(bx - oBdJlkGIEDZ, by - oBdJlkGIEDZ, 2.0 * oBdJlkGIEDZ, 2.0 * oBdJlkGIEDZ)
			};
			return !Enumerable.Any<Rect>((System.Collections.Generic.IEnumerable<Rect>)QSHJlAJccdo, (Func<Rect, bool>)_003C_003Ec__DisplayClass7_.CZWJldZvo16);
		}

		internal static bool BA7hMt2OrovoOKPiMnnq()
		{
			return II59B72O6RDehH4N1jaA == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass7_1
	{
		public Rect hJlJlpYhS0e;

		private static _003C_003Ec__DisplayClass7_1 D1Pf9L2O0r6mZcmnGyLh;

		internal bool CZWJldZvo16(Rect b)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			return b.IntersectsWith(hJlJlpYhS0e);
		}

		internal static bool zFKnpp2O2FPaC58ZMUVo()
		{
			return D1Pf9L2O0r6mZcmnGyLh == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass7_2
	{
		public double N6tJlz7UOMN;

		public double GAPJMVa1aaj;

		public _003C_003Ec__DisplayClass7_0 XOoJMnAbQje;

		private static _003C_003Ec__DisplayClass7_2 alIbQy2OI7vYBCp2CZlN;

		internal bool TeCJltwxJ2h(Point q)
		{
			if (Math.Abs(q.X - N6tJlz7UOMN) >= XOoJMnAbQje.uUyJlFBJpDx.P(XOoJMnAbQje.tUKJlYDgPNU))
			{
				return false;
			}
			return Math.Abs(q.Y - GAPJMVa1aaj) < XOoJMnAbQje.uUyJlFBJpDx.P(XOoJMnAbQje.tUKJlYDgPNU);
		}

		internal static bool iwfIFq2Oyb4Qp5J7sSsw()
		{
			return alIbQy2OI7vYBCp2CZlN == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass7_3
	{
		public double qqNJMHxGIaA;

		public double OGqJMUp9srr;

		public _003C_003Ec__DisplayClass7_0 F6CJMLu8Oug;

		private static _003C_003Ec__DisplayClass7_3 dcXiiH2OWoIopHd9nkcm;

		internal bool ByfJMs556rN(Point q)
		{
			if (Math.Abs(q.X - qqNJMHxGIaA) >= F6CJMLu8Oug.uUyJlFBJpDx.P(F6CJMLu8Oug.tUKJlYDgPNU))
			{
				return false;
			}
			return Math.Abs(q.Y - OGqJMUp9srr) < F6CJMLu8Oug.uUyJlFBJpDx.P(F6CJMLu8Oug.tUKJlYDgPNU);
		}

		internal static bool LvXRI12O8rahE9PAoh2F()
		{
			return dcXiiH2OWoIopHd9nkcm == null;
		}
	}

	public static readonly HashSet<StairPartRole> vvMe13pdoOn;

	public static readonly HashSet<StairPartRole> Jkoe1ZTgxTb;

	internal static object Jw910dQZlRZN7Gv8HYMS;

	public static bool j1He1MpMxrJ(StairPart stairPart_0, double double_0, double double_1)
	{
		stairPart_0.DOre4CeuLsG(out var v3_, out var v3_2);
		if (v3_2.Z < double_0)
		{
			return false;
		}
		return v3_.Z <= double_1;
	}

	public static bool e97e19H0VII(StairPart stairPart_0, V3 v3_0, V3 v3_1)
	{
		stairPart_0.DOre4CeuLsG(out var v3_2, out var v3_3);
		if (v3_3.X < v3_0.X || !(v3_2.X <= v3_1.X) || !(v3_3.Y >= v3_0.Y) || !(v3_2.Y <= v3_1.Y) || !(v3_3.Z >= v3_0.Z))
		{
			return false;
		}
		return v3_2.Z <= v3_1.Z;
	}

	public static void TVwe1xah5rv(StairViewDrawer stairViewDrawer_0, ViewProjectionFrame viewProjectionFrame_0, System.Collections.Generic.IEnumerable<StairPart> ienumerable_0, Func<StairPart, V3> func_0 = null)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		HashSet<string> val = new HashSet<string>((IEqualityComparer<string>)(object)StringComparer.Ordinal);
		System.Collections.Generic.IEnumerator<StairPart> enumerator = ienumerable_0.GetEnumerator();
		try
		{
			while (((System.Collections.IEnumerator)enumerator).MoveNext())
			{
				StairPart current = enumerator.Current;
				if (stairViewDrawer_0.Ma1e5s9gFxf(current) && !string.IsNullOrEmpty(current.Mark) && val.Add(current.Mark))
				{
					V3 p = func_0?.Invoke(current) ?? StairSolidProjector.Anchor(current);
					Point val2 = StairSolidProjector.Project(viewProjectionFrame_0, p);
					stairViewDrawer_0.MUse59RYEHx("TAG|" + current.Mark, val2.X, val2.Y, StairSolidProjector.PWle1Cke2YS(current));
				}
			}
		}
		finally
		{
			((System.IDisposable)enumerator)?.Dispose();
		}
	}

	public static bool ande1mqMnmi(StairJointType stairJointType_0)
	{
		if ((uint)(stairJointType_0 - 1) <= 2u || stairJointType_0 == StairJointType.BeamToWall || stairJointType_0 == StairJointType.SlabEdgeSeat)
		{
			return true;
		}
		return false;
	}

	public static List<StairJoint> tmCe1joTZj0(StairDrawingContext stairDrawingContext_0, System.Collections.Generic.IEnumerable<StairJoint> ienumerable_0, bool bool_0, string string_0)
	{
		List<StairJoint> val = new List<StairJoint>();
		System.Collections.Generic.IEnumerator<StairJoint> enumerator = ienumerable_0.GetEnumerator();
		try
		{
			string text = default(string);
			while (((System.Collections.IEnumerator)enumerator).MoveNext())
			{
				StairJoint current = enumerator.Current;
				if (!string.IsNullOrEmpty(current.Mark) && ande1mqMnmi(current.Type) == bool_0 && (!stairDrawingContext_0.JointMarkOwner.TryGetValue(current.Mark, out text) || !(text != string_0)))
				{
					stairDrawingContext_0.JointMarkOwner[current.Mark] = string_0;
					val.Add(current);
				}
			}
			return val;
		}
		finally
		{
			((System.IDisposable)enumerator)?.Dispose();
		}
	}

	public static void USLe1NjEZWV(StairViewDrawer stairViewDrawer_0, ViewProjectionFrame viewProjectionFrame_0, System.Collections.Generic.IEnumerable<StairJoint> ienumerable_0, double double_0, double double_1)
	{
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass7_0 _003C_003Ec__DisplayClass7_ = new _003C_003Ec__DisplayClass7_0();
		_003C_003Ec__DisplayClass7_.uUyJlFBJpDx = stairViewDrawer_0;
		HashSet<string> val = new HashSet<string>((IEqualityComparer<string>)(object)StringComparer.Ordinal);
		List<Point> val2 = new List<Point>();
		_003C_003Ec__DisplayClass7_.tUKJlYDgPNU = 7.5;
		double num = ((Math.Abs(double_0) >= 1E-06) ? ((double)Math.Sign(double_0)) : 1.0);
		_003C_003Ec__DisplayClass7_.QSHJlAJccdo = Enumerable.ToList<Rect>(Enumerable.Select<SceneText, Rect>((System.Collections.Generic.IEnumerable<SceneText>)_003C_003Ec__DisplayClass7_.uUyJlFBJpDx.Scene.Texts, _003C_003EO.DkmJl4cjYyj ?? (_003C_003EO.DkmJl4cjYyj = (Func<SceneText, Rect>)((SceneText t) => SceneBoundsHelper.mYSe849Owv7((string)(object)t)))));
		_003C_003Ec__DisplayClass7_.QSHJlAJccdo.AddRange(Enumerable.Where<Rect>(Enumerable.Select<StairAnnotation, Rect>(Enumerable.Where<StairAnnotation>((System.Collections.Generic.IEnumerable<StairAnnotation>)_003C_003Ec__DisplayClass7_.uUyJlFBJpDx.View.Annotations, _003C_003Ec._003C_003E9__7_0 ?? (_003C_003Ec._003C_003E9__7_0 = _003C_003Ec._003C_003E9._003CJointBubbles_003Eb__7_0)), _003C_003Ec._003C_003E9__7_1 ?? (_003C_003Ec._003C_003E9__7_1 = _003C_003Ec._003C_003E9._003CJointBubbles_003Eb__7_1)), _003C_003Ec._003C_003E9__7_2 ?? (_003C_003Ec._003C_003E9__7_2 = _003C_003Ec._003C_003E9._003CJointBubbles_003Eb__7_2)));
		_003C_003Ec__DisplayClass7_.oBdJlkGIEDZ = _003C_003Ec__DisplayClass7_.uUyJlFBJpDx.P(4.0);
		System.Collections.Generic.IEnumerator<StairJoint> enumerator = ienumerable_0.GetEnumerator();
		try
		{
			while (((System.Collections.IEnumerator)enumerator).MoveNext())
			{
				StairJoint current = enumerator.Current;
				if (string.IsNullOrEmpty(current.Mark) || !val.Add(current.Mark))
				{
					continue;
				}
				Point val3 = StairSolidProjector.Project(viewProjectionFrame_0, current.Location);
				double num2 = double_0;
				double num3 = num2;
				bool flag = false;
				for (int i = 0; i < 20; i++)
				{
					_003C_003Ec__DisplayClass7_2 _003C_003Ec__DisplayClass7_2 = new _003C_003Ec__DisplayClass7_2();
					_003C_003Ec__DisplayClass7_2.XOoJMnAbQje = _003C_003Ec__DisplayClass7_;
					_003C_003Ec__DisplayClass7_2.N6tJlz7UOMN = val3.X + _003C_003Ec__DisplayClass7_2.XOoJMnAbQje.uUyJlFBJpDx.P(num2);
					_003C_003Ec__DisplayClass7_2.GAPJMVa1aaj = val3.Y + _003C_003Ec__DisplayClass7_2.XOoJMnAbQje.uUyJlFBJpDx.P(double_1);
					if (Enumerable.Any<Point>((System.Collections.Generic.IEnumerable<Point>)val2, (Func<Point, bool>)_003C_003Ec__DisplayClass7_2.TeCJltwxJ2h) || !_003C_003Ec__DisplayClass7_2.XOoJMnAbQje.nWNJlosZCOV(_003C_003Ec__DisplayClass7_2.N6tJlz7UOMN, _003C_003Ec__DisplayClass7_2.GAPJMVa1aaj))
					{
						num2 += num * _003C_003Ec__DisplayClass7_2.XOoJMnAbQje.tUKJlYDgPNU * 0.5;
						continue;
					}
					flag = true;
					break;
				}
				if (!flag)
				{
					num2 = num3;
					for (int j = 0; j < 20; j++)
					{
						_003C_003Ec__DisplayClass7_3 _003C_003Ec__DisplayClass7_3 = new _003C_003Ec__DisplayClass7_3();
						_003C_003Ec__DisplayClass7_3.F6CJMLu8Oug = _003C_003Ec__DisplayClass7_;
						_003C_003Ec__DisplayClass7_3.qqNJMHxGIaA = val3.X + _003C_003Ec__DisplayClass7_3.F6CJMLu8Oug.uUyJlFBJpDx.P(num2);
						_003C_003Ec__DisplayClass7_3.OGqJMUp9srr = val3.Y + _003C_003Ec__DisplayClass7_3.F6CJMLu8Oug.uUyJlFBJpDx.P(double_1);
						if (!Enumerable.Any<Point>((System.Collections.Generic.IEnumerable<Point>)val2, (Func<Point, bool>)_003C_003Ec__DisplayClass7_3.ByfJMs556rN))
						{
							break;
						}
						num2 += num * _003C_003Ec__DisplayClass7_3.F6CJMLu8Oug.tUKJlYDgPNU;
					}
				}
				val2.Add(new Point(val3.X + _003C_003Ec__DisplayClass7_.uUyJlFBJpDx.P(num2), val3.Y + _003C_003Ec__DisplayClass7_.uUyJlFBJpDx.P(double_1)));
				_003C_003Ec__DisplayClass7_.uUyJlFBJpDx.X2Ie5mMWNOS("LK|" + current.Mark, val3.X, val3.Y, current.Mark, num2, double_1);
			}
		}
		finally
		{
			((System.IDisposable)enumerator)?.Dispose();
		}
	}

	public static void ioMe1cAepj6(StairViewDrawer stairViewDrawer_0, double double_0, double double_1, double double_2, double double_3, string string_0)
	{
		if (stairViewDrawer_0.m1we5n3dhX8("P:Concrete"))
		{
			return;
		}
		double num = Math.Min(double_0, double_2);
		double num2 = Math.Max(double_0, double_2);
		double num3 = Math.Min(double_1, double_3);
		double num4 = Math.Max(double_1, double_3);
		stairViewDrawer_0.Rect(num, num3, num2, num4);
		double num5 = stairViewDrawer_0.P(2.5);
		for (double num6 = num - num4 + num5; num6 < num2 - num3; num6 += num5)
		{
			double num7 = Math.Max(num, num6 + num3);
			double num8 = Math.Min(num2, num6 + num4);
			if (num8 - num7 >= 1E-06)
			{
				stairViewDrawer_0.Line(num7, num7 - num6, num8, num8 - num6, "HT_Hatch");
			}
		}
		if (!string.IsNullOrEmpty(string_0))
		{
			if (!(num2 - num >= num4 - num3))
			{
				stairViewDrawer_0.Text("WALL|" + Math.Round(num) + "|" + Math.Round(num3), (num + num2) / 2.0, (num3 + num4) / 2.0, string_0, 0.0, "CENTER", 90.0);
			}
			else
			{
				stairViewDrawer_0.Text("WALL|" + Math.Round(num) + "|" + Math.Round(num3), (num + num2) / 2.0, num3 - stairViewDrawer_0.P(3.0), string_0);
			}
		}
	}

	public static Rect iUMe1T141hN(ViewProjectionFrame viewProjectionFrame_0, System.Collections.Generic.IEnumerable<StairPart> ienumerable_0)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		Rect empty = Rect.Empty;
		System.Collections.Generic.IEnumerator<StairPart> enumerator = ienumerable_0.GetEnumerator();
		try
		{
			while (((System.Collections.IEnumerator)enumerator).MoveNext())
			{
				enumerator.Current.DOre4CeuLsG(out var v3_, out var v3_2);
				double[] array = new double[2] { v3_.X, v3_2.X };
				foreach (double x in array)
				{
					double[] array2 = new double[2] { v3_.Y, v3_2.Y };
					foreach (double y in array2)
					{
						double[] array3 = new double[2] { v3_.Z, v3_2.Z };
						foreach (double z in array3)
						{
							empty.Union(StairSolidProjector.Project(viewProjectionFrame_0, new V3(x, y, z)));
						}
					}
				}
			}
			return empty;
		}
		finally
		{
			((System.IDisposable)enumerator)?.Dispose();
		}
	}

	static StairViewAnnotationHelper()
	{
		HashSet<StairPartRole> obj = new HashSet<StairPartRole>();
		obj.Add(StairPartRole.Column);
		obj.Add(StairPartRole.EdgeBeam);
		obj.Add(StairPartRole.OuterBeam);
		obj.Add(StairPartRole.InnerBeam);
		obj.Add(StairPartRole.MidBeam);
		obj.Add(StairPartRole.Stringer);
		obj.Add(StairPartRole.Tread);
		obj.Add(StairPartRole.LandingPlate);
		vvMe13pdoOn = obj;
		HashSet<StairPartRole> obj2 = new HashSet<StairPartRole>();
		obj2.Add(StairPartRole.RailingPost);
		obj2.Add(StairPartRole.Handrail);
		obj2.Add(StairPartRole.PostBasePlate);
		obj2.Add(StairPartRole.RailingInfill);
		obj2.Add(StairPartRole.ToePlate);
		Jkoe1ZTgxTb = obj2;
	}

	internal static bool NEA3EtQZMSCd9G9NCau3()
	{
		return Jw910dQZlRZN7Gv8HYMS == null;
	}
}
