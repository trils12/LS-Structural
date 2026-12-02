using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Unsorted;

public static class GeometryIntersectionExtensions
{
	private static class t9tXsD3ntpngnTsWEfiy
	{
		internal static readonly Type yTN3sHeJkbC;

		internal static readonly MethodInfo gc13sUZx5WL;

		internal static readonly MethodInfo XlO3sL7sR3A;

		internal static readonly MethodInfo OUe3sCBWmif;

		internal static readonly MethodInfo om33siKLiao;

		private static object nYhkulr8jInOchiEp1VM;

		private static MethodInfo DMw3nzLvhIM()
		{
			if (yTN3sHeJkbC == null)
			{
				return null;
			}
			return typeof(Curve).GetMethods(BindingFlags.Instance | BindingFlags.Public).FirstOrDefault((MethodInfo method) =>
			{
				if (method.Name != "Intersect")
				{
					return false;
				}
				ParameterInfo[] parameters = method.GetParameters();
				return parameters.Length == 2 && parameters[0].ParameterType == typeof(Curve) && parameters[1].ParameterType == yTN3sHeJkbC && !parameters[1].ParameterType.IsByRef;
			});
		}

		private static MethodInfo uL03sV5sgbp()
		{
			if (!(yTN3sHeJkbC == null))
			{
				return typeof(Curve).GetMethods(BindingFlags.Instance | BindingFlags.Public).FirstOrDefault((MethodInfo method) =>
				{
					if (method.Name != "Intersect")
					{
						return false;
					}
					ParameterInfo[] parameters = method.GetParameters();
					return parameters.Length == 3 && parameters[0].ParameterType == typeof(Curve) && parameters[1].ParameterType == yTN3sHeJkbC && parameters[2].ParameterType.IsByRef;
				});
			}
			return null;
		}

		private static MethodInfo io83sn7padK()
		{
			return typeof(Curve).GetMethods(BindingFlags.Instance | BindingFlags.Public).FirstOrDefault((MethodInfo method) =>
			{
				if (method.Name != "Intersect")
				{
					return false;
				}
				ParameterInfo[] parameters = method.GetParameters();
				return parameters.Length == 2 && parameters[0].ParameterType == typeof(Curve) && parameters[1].ParameterType.IsByRef;
			});
		}

		private static MethodInfo fk33ssnfL80()
		{
			return typeof(Curve).GetMethods(BindingFlags.Instance | BindingFlags.Public).FirstOrDefault((MethodInfo method) =>
			{
				if (method.Name != "Intersect")
				{
					return false;
				}
				ParameterInfo[] parameters = method.GetParameters();
				return parameters.Length == 1 && parameters[0].ParameterType == typeof(Curve);
			});
		}

		static t9tXsD3ntpngnTsWEfiy()
		{
			yTN3sHeJkbC = typeof(Curve).Assembly.GetType("Autodesk.Revit.DB.CurveIntersectResultOption");
			gc13sUZx5WL = DMw3nzLvhIM();
			XlO3sL7sR3A = uL03sV5sgbp();
			OUe3sCBWmif = io83sn7padK();
			om33siKLiao = fk33ssnfL80();
		}

		internal static bool bPHXmJr8NWE4IxNc37Cx()
		{
			return nYhkulr8jInOchiEp1VM == null;
		}
	}

	internal static object hCXSlFwnzQoinl92g1QL;

	public static SetComparisonResult qO1np1TCxXM(this GeometryObject geometryObject_0, GeometryObject geometryObject_1)
	{
		return TnFnpOoKeAI(geometryObject_0, geometryObject_1, bool_0: false, null);
	}

	public static List<XYZ> nHrnp71Eh1Q(this GeometryObject geometryObject_0, GeometryObject geometryObject_1)
	{
		List<XYZ> list = new List<XYZ>();
		TnFnpOoKeAI(geometryObject_0, geometryObject_1, bool_0: true, list);
		return list;
	}

	private static SetComparisonResult TnFnpOoKeAI(GeometryObject geometryObject_0, GeometryObject geometryObject_1, bool bool_0, List<XYZ> list_0)
	{
		if (!(geometryObject_0 == null))
		{
			if (!(geometryObject_1 == null))
			{
				MethodInfo gc13sUZx5WL = t9tXsD3ntpngnTsWEfiy.gc13sUZx5WL;
				if (!(gc13sUZx5WL != null))
				{
					MethodInfo xlO3sL7sR3A = t9tXsD3ntpngnTsWEfiy.XlO3sL7sR3A;
					if (!(xlO3sL7sR3A != null))
					{
						MethodInfo oUe3sCBWmif = t9tXsD3ntpngnTsWEfiy.OUe3sCBWmif;
						if (!(oUe3sCBWmif != null))
						{
							MethodInfo om33siKLiao = t9tXsD3ntpngnTsWEfiy.om33siKLiao;
							if (bool_0 || !(om33siKLiao != null))
							{
								throw new MissingMethodException("Khong tim thay Curve.Intersect phu hop trong Revit API dang chay.");
							}
							return (SetComparisonResult)om33siKLiao.Invoke(geometryObject_0, new object[1] { geometryObject_1 });
						}
						object[] array = new object[2] { geometryObject_1, null };
						SetComparisonResult setComparisonResult = (SetComparisonResult)oUe3sCBWmif.Invoke(geometryObject_0, array);
						zw3npgKp89N(array[1] as IntersectionResultArray, setComparisonResult, list_0);
						return setComparisonResult;
					}
					object obj = Enum.Parse(t9tXsD3ntpngnTsWEfiy.yTN3sHeJkbC, (!bool_0) ? "Simple" : "Detailed");
					object[] array2 = new object[3] { geometryObject_1, obj, null };
					SetComparisonResult setComparisonResult2 = (SetComparisonResult)xlO3sL7sR3A.Invoke(geometryObject_0, array2);
					zw3npgKp89N(array2[2] as IntersectionResultArray, setComparisonResult2, list_0);
					return setComparisonResult2;
				}
				object obj2 = Enum.Parse(t9tXsD3ntpngnTsWEfiy.yTN3sHeJkbC, (!bool_0) ? "Simple" : "Detailed");
				return rtXnpqN9txD(gc13sUZx5WL.Invoke(geometryObject_0, new object[2] { geometryObject_1, obj2 }), (!bool_0) ? null : list_0);
			}
			throw new ArgumentNullException("c2");
		}
		throw new ArgumentNullException("c1");
	}

	private static SetComparisonResult rtXnpqN9txD(object object_1, List<XYZ> list_0)
	{
		if (object_1 != null)
		{
			try
			{
				PropertyInfo property = object_1.GetType().GetProperty("Result");
				SetComparisonResult setComparisonResult = ((!(property != null)) ? SetComparisonResult.Disjoint : ((SetComparisonResult)property.GetValue(object_1)));
				if (setComparisonResult != SetComparisonResult.Overlap || list_0 == null)
				{
					return setComparisonResult;
				}
				if (object_1.GetType().GetMethod("GetOverlaps", BindingFlags.Instance | BindingFlags.Public, null, Type.EmptyTypes, null)?.Invoke(object_1, null) is IEnumerable enumerable)
				{
					foreach (object item2 in enumerable)
					{
						object obj;
						object? obj2;
						if (item2 != null)
						{
							obj = item2.GetType().GetProperty("Point");
							if (obj != null)
							{
								obj2 = ((PropertyInfo)obj).GetValue(item2);
								goto IL_00a6;
							}
						}
						else
						{
							obj = null;
						}
						obj2 = null;
						goto IL_00a6;
						IL_00a6:
						if (obj2 is XYZ item)
						{
							list_0.Add(item);
						}
					}
					return setComparisonResult;
				}
				return setComparisonResult;
			}
			finally
			{
				(object_1 as IDisposable)?.Dispose();
			}
		}
		return SetComparisonResult.Disjoint;
	}

	private static void zw3npgKp89N(IntersectionResultArray intersectionResultArray_0, SetComparisonResult setComparisonResult_0, List<XYZ> list_0)
	{
		if (setComparisonResult_0 != SetComparisonResult.Overlap || intersectionResultArray_0 == null || list_0 == null)
		{
			return;
		}
		foreach (IntersectionResult item in intersectionResultArray_0)
		{
			if (item?.XYZPoint != null)
			{
				list_0.Add(item.XYZPoint);
			}
		}
	}

	internal static bool lvanyVwsVEgG1Dk4PtXO()
	{
		return hCXSlFwnzQoinl92g1QL == null;
	}
}
