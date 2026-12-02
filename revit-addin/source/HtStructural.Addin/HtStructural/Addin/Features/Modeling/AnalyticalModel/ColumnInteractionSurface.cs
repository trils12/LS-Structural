using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.Engine;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTCVN;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

internal sealed class ColumnInteractionSurface
{
	internal sealed class V4V7fVvsIZDXsK6pYsgJ : List<InteractionCurvePoint>
	{
		[CompilerGenerated]
		private readonly ColumnInteractionSurface zM7vsyJaD0E;

		internal ColumnInteractionSurface SurfaceModel
		{
			[CompilerGenerated]
			get
			{
				return zM7vsyJaD0E;
			}
		}

		internal V4V7fVvsIZDXsK6pYsgJ(ColumnInteractionSurface columnInteractionSurface_1, IEnumerable<InteractionCurvePoint> ienumerable_0)
			: base(ienumerable_0)
		{
			zM7vsyJaD0E = columnInteractionSurface_1;
		}
	}

	private readonly InteractionSurface NaOmjgCTfJe;

	private readonly InteractionSurfaceSolver gsVmjacA1hF;

	private readonly List<double[][]> l95mjKo37Oj;

	private static readonly object hRcmjEwYhKX;

	private static readonly Dictionary<string, ColumnInteractionSurface> ki6mj4DJKIC;

	private static readonly Queue<string> XSXmjoBya1M;

	private static object AigLNt6JqFeXHHHKCS6f;

	internal static void Validate(RectColumnSection s)
	{
		if (s != null)
		{
			if (new double[5] { s.Cx, s.Cy, s.Cover, s.BarDiameter, s.GammaB }.Any((double v) => double.IsNaN(v) || double.IsInfinity(v)) || s.Cx <= 0.0 || s.Cy <= 0.0 || s.Cover < 0.0 || s.BarDiameter <= 0.0 || s.GammaB <= 0.0 || s.Nx < 2 || s.Ny < 2 || 2.0 * (s.Cover + s.BarDiameter) >= Math.Min(s.Cx, s.Cy) || s.TotalSteelArea >= s.Cx * s.Cy)
			{
				throw new ArgumentException("Tiết diện, vật liệu hoặc bố trí thép cột không hợp lệ.");
			}
			return;
		}
		throw new ArgumentNullException("s");
	}

	internal static ColumnInteractionSurface Get(RectColumnSection s)
	{
		Validate(s);
		ConcreteProperties concrete = MaterialPropertyTables.GetConcrete(s.ConcreteGrade);
		RebarProperties b05F6bjIu0jYBC0XB7u3 = MaterialPropertyTables.yBfjIkkTI0I(s.RebarGrade);
		if (!(concrete.Rb > 0.0) || !(b05F6bjIu0jYBC0XB7u3.Rs > 0.0))
		{
			throw new InvalidOperationException("Chưa xác thực được cường độ vật liệu (Rb=0, Rs=0). Vui lòng kiểm tra trạng thái đăng nhập License trực tuyến.");
		}
		string text = string.Join("|", new double[11]
		{
			s.Cx,
			s.Cy,
			s.Cover,
			s.BarDiameter,
			s.Nx,
			s.Ny,
			s.GammaB,
			(double)s.ConcreteGrade,
			(double)s.RebarGrade,
			concrete.Rb,
			b05F6bjIu0jYBC0XB7u3.Rs
		}.Select((double v) => v.ToString("R", CultureInfo.InvariantCulture)));
		lock (hRcmjEwYhKX)
		{
			if (ki6mj4DJKIC.TryGetValue(text, out var value))
			{
				return value;
			}
			ColumnInteractionSurface j5kt7Hmj119bCv5eodp3 = new ColumnInteractionSurface(s);
			if (ki6mj4DJKIC.Count >= 8)
			{
				ki6mj4DJKIC.Remove(XSXmjoBya1M.Dequeue());
			}
			ki6mj4DJKIC.Add(text, j5kt7Hmj119bCv5eodp3);
			XSXmjoBya1M.Enqueue(text);
			return j5kt7Hmj119bCv5eodp3;
		}
	}

	internal ColumnInteractionSurface(RectColumnSection rectColumnSection_0, int int_0 = 32, int int_1 = 72, int int_2 = 121)
	{
		Validate(rectColumnSection_0);
		ConcreteProperties concrete = MaterialPropertyTables.GetConcrete(rectColumnSection_0.ConcreteGrade);
		RebarProperties b05F6bjIu0jYBC0XB7u3 = MaterialPropertyTables.yBfjIkkTI0I(rectColumnSection_0.RebarGrade);
		if (!(concrete.Rb > 0.0) || !(b05F6bjIu0jYBC0XB7u3.Rs > 0.0))
		{
			throw new InvalidOperationException("Chưa xác thực được cường độ vật liệu (Rb=0, Rs=0). Vui lòng kiểm tra trạng thái đăng nhập License trực tuyến.");
		}
		ConcreteMaterial concreteMaterial = new ConcreteMaterial(rectColumnSection_0.ConcreteGrade.ToString(), concrete.Rbn, concrete.RbtSer, concrete.Rb * rectColumnSection_0.GammaB, concrete.Rbt, concrete.Eb, 0.0035);
		WallSteelMaterial wallSteelMaterial2 = new WallSteelMaterial(rectColumnSection_0.RebarGrade.ToString(), b05F6bjIu0jYBC0XB7u3.Rs, b05F6bjIu0jYBC0XB7u3.Rsc, b05F6bjIu0jYBC0XB7u3.Rsw, bool_1: true, b05F6bjIu0jYBC0XB7u3.Es);
		WallSectionModelInput wallSectionModelInput2 = new WallSectionModelInput
		{
			Concrete = concreteMaterial,
			Steel = wallSteelMaterial2,
			MeshDx = rectColumnSection_0.Cx / (double)int_0,
			MeshDy = rectColumnSection_0.Cy / (double)int_0
		};
		wallSectionModelInput2.Regions.Add(new RectangularRegion(rectColumnSection_0.Cy, rectColumnSection_0.Cx, (0.0 - rectColumnSection_0.Cx) / 2.0, (0.0 - rectColumnSection_0.Cy) / 2.0));
		foreach (RebarBarPoint item in ColumnCapacityCalculator.ImUmj0XqUO0(rectColumnSection_0, bool_0: true))
		{
			wallSectionModelInput2.Bars.Add(new SectionBar(item.Xi, item.Yi, rectColumnSection_0.BarDiameter));
		}
		NaOmjgCTfJe = SectionNormalizationReporter.UgqNLh1g0U6(SectionDiscretizer.oP8NLHGeyi6(wallSectionModelInput2), concreteMaterial, wallSteelMaterial2, int_1, int_2);
		gsVmjacA1hF = new InteractionSurfaceSolver(NaOmjgCTfJe);
		l95mjKo37Oj = NaOmjgCTfJe.b6kNLjcc7sk();
	}

	internal double Factor(double nCompression, double mx, double my)
	{
		if (Math.Abs(nCompression) >= 1E-09 || !(Math.Abs(mx) < 1E-09) || !(Math.Abs(my) < 1E-09))
		{
			double t = gsVmjacA1hF.G8fNLKLIKJ1(new double[3]
			{
				(0.0 - nCompression) * 1000.0,
				mx * 1000000.0,
				my * 1000000.0
			}).T;
			if (double.IsNaN(t) || double.IsInfinity(t))
			{
				return 0.0;
			}
			return Math.Min(99.0, t);
		}
		return 99.0;
	}

	internal List<InteractionCurvePoint> FJ9mjO970vf(double double_0, double double_1)
	{
		double num = Math.Sqrt(double_0 * double_0 + double_1 * double_1);
		double num2 = ((num <= 1E-12) ? 1.0 : (Math.Abs(double_0) / num));
		double num3 = ((num <= 1E-12) ? 0.0 : (Math.Abs(double_1) / num));
		List<InteractionCurvePoint> list = new List<InteractionCurvePoint>();
		foreach (double[][] item in l95mjKo37Oj)
		{
			for (int i = 0; i < 3; i++)
			{
				double[] array = item[i];
				double[] array2 = item[(i + 1) % 3];
				double num4 = array[1] * num3 - array[2] * num2;
				double num5 = array2[1] * num3 - array2[2] * num2;
				if (!(Math.Abs(num4) >= 1E-06))
				{
					FpCmjqq3kiD(list, array, num2, num3);
				}
				if ((!(num4 >= 0.0) && !(num5 <= 0.0)) || (!(num4 <= 0.0) && num5 < 0.0))
				{
					double num6 = num4 / (num4 - num5);
					FpCmjqq3kiD(list, new double[3]
					{
						array[0] + num6 * (array2[0] - array[0]),
						array[1] + num6 * (array2[1] - array[1]),
						array[2] + num6 * (array2[2] - array[2])
					}, num2, num3);
				}
			}
		}
		double KZqvsWIJKKP = NaOmjgCTfJe.Rb * NaOmjgCTfJe.Ag / 1000.0;
		double d9Lvs8Xi43v = KZqvsWIJKKP * NaOmjgCTfJe.URef / 1000.0;
		IOrderedEnumerable<InteractionCurvePoint> orderedEnumerable = list.OrderByDescending((InteractionCurvePoint p) => Math.Atan2(p.N_kN / KZqvsWIJKKP, p.M_kNm / d9Lvs8Xi43v));
		List<InteractionCurvePoint> list2 = new List<InteractionCurvePoint>();
		foreach (InteractionCurvePoint item2 in orderedEnumerable)
		{
			if (list2.Count == 0 || Math.Abs(item2.N_kN - list2[list2.Count - 1].N_kN) > 1E-07 || Math.Abs(item2.M_kNm - list2[list2.Count - 1].M_kNm) > 1E-07)
			{
				list2.Add(item2);
			}
		}
		return new V4V7fVvsIZDXsK6pYsgJ(this, list2);
	}

	private static void FpCmjqq3kiD(List<InteractionCurvePoint> list_1, object object_2, double double_0, double double_1)
	{
		double num = (((double[])object_2)[1] * double_0 + ((double[])object_2)[2] * double_1) / 1000000.0;
		if (num >= -1E-08)
		{
			list_1.Add(new InteractionCurvePoint
			{
				N_kN = (0.0 - ((double[])object_2)[0]) / 1000.0,
				M_kNm = Math.Max(0.0, num)
			});
		}
	}

	static ColumnInteractionSurface()
	{
		hRcmjEwYhKX = new object();
		ki6mj4DJKIC = new Dictionary<string, ColumnInteractionSurface>();
		XSXmjoBya1M = new Queue<string>();
	}

	internal static bool sQU06k6JgxP6om6yN2JX()
	{
		return AigLNt6JqFeXHHHKCS6f == null;
	}
}
