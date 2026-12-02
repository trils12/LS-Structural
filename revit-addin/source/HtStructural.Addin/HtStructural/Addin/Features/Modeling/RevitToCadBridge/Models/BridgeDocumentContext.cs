using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.RevitToCadBridge.Models;

using Parameter = Autodesk.Revit.DB.Parameter;

public sealed class BridgeDocumentContext
{
	private sealed class BGvpbRJsiunibwQUfQpW
	{
		public Grid Grid;

		public string Name;

		public XYZ jOLJseBdVeY;

		public XYZ P1;

		public double Q9bJsl5dnrG;

		public double lF0JsMdotbh;

		public bool qn0Js9X99Vr;

		public double danJsxOlEHp;

		public double J0WJsmk7MZx;

		internal static object QwpRqi2W09iI86EkQ17q;

		internal static bool uYebff2W2OFqs41eWhVK()
		{
			return QwpRqi2W09iI86EkQ17q == null;
		}
	}

	private readonly List<BGvpbRJsiunibwQUfQpW> jfZeGy6QYeO = new List<BGvpbRJsiunibwQUfQpW>();

	private readonly List<BGvpbRJsiunibwQUfQpW> SJ3eGSPfv8k = new List<BGvpbRJsiunibwQUfQpW>();

	private readonly List<BGvpbRJsiunibwQUfQpW> mh1eGW2UgFt = new List<BGvpbRJsiunibwQUfQpW>();

	private readonly Dictionary<long, Level> btteG8mnt4D = new Dictionary<long, Level>();

	[CompilerGenerated]
	private readonly Document zhueG58bpxM;

	[CompilerGenerated]
	private readonly string WhoeGudNe2x;

	[CompilerGenerated]
	private readonly XYZ khneG1Ab0os;

	[CompilerGenerated]
	private readonly IReadOnlyList<Level> EFseG7rWfoj;

	[CompilerGenerated]
	private readonly IReadOnlyList<Grid> ToEeGOPhbtr;

	internal static object vTMEjEQj0Qtnt5PgDs9R;

	public Document Doc
	{
		[CompilerGenerated]
		get
		{
			return zhueG58bpxM;
		}
	}

	public string DocumentKey
	{
		[CompilerGenerated]
		get
		{
			return WhoeGudNe2x;
		}
	}

	public XYZ OriginInternal
	{
		[CompilerGenerated]
		get
		{
			return khneG1Ab0os;
		}
	}

	public IReadOnlyList<Level> SortedLevels
	{
		[CompilerGenerated]
		get
		{
			return EFseG7rWfoj;
		}
	}

	public IReadOnlyList<Grid> Grids
	{
		[CompilerGenerated]
		get
		{
			return ToEeGOPhbtr;
		}
	}

	private BridgeDocumentContext(Document document_1, string string_1, XYZ xyz_1, List<Level> list_3, List<Grid> list_4, List<BGvpbRJsiunibwQUfQpW> list_5)
	{
		zhueG58bpxM = document_1;
		WhoeGudNe2x = string_1;
		khneG1Ab0os = xyz_1;
		EFseG7rWfoj = list_3;
		ToEeGOPhbtr = list_4;
		for (int i = 0; i < list_3.Count; i++)
		{
			Level level = list_3[i];
			if (level != null)
			{
				btteG8mnt4D[level.Id.HRlnAakAwKx()] = level;
			}
		}
		for (int j = 0; j < list_5.Count; j++)
		{
			BGvpbRJsiunibwQUfQpW bGvpbRJsiunibwQUfQpW = list_5[j];
			if (!bGvpbRJsiunibwQUfQpW.qn0Js9X99Vr)
			{
				bGvpbRJsiunibwQUfQpW.J0WJsmk7MZx = SdGeGh20NOl(bGvpbRJsiunibwQUfQpW.danJsxOlEHp);
				mh1eGW2UgFt.Add(bGvpbRJsiunibwQUfQpW);
			}
			else
			{
				bGvpbRJsiunibwQUfQpW.J0WJsmk7MZx = nP1eGGjFaLX(bGvpbRJsiunibwQUfQpW.danJsxOlEHp);
				SJ3eGSPfv8k.Add(bGvpbRJsiunibwQUfQpW);
			}
			jfZeGy6QYeO.Add(bGvpbRJsiunibwQUfQpW);
		}
		SJ3eGSPfv8k.Sort((BGvpbRJsiunibwQUfQpW a, BGvpbRJsiunibwQUfQpW b) => a.J0WJsmk7MZx.CompareTo(b.J0WJsmk7MZx));
		mh1eGW2UgFt.Sort((BGvpbRJsiunibwQUfQpW a, BGvpbRJsiunibwQUfQpW b) => a.J0WJsmk7MZx.CompareTo(b.J0WJsmk7MZx));
	}

	public static BridgeDocumentContext Create(Document doc)
	{
		if (doc == null)
		{
			throw new ArgumentNullException("doc");
		}
		string string_ = gJQeGDekshO(doc);
		List<Level> list_ = (from Level l in new FilteredElementCollector(doc).OfClass(typeof(Level))
			where l?.IsValidObject ?? false
			orderby l.Elevation
			select l).ToList();
		List<Grid> list = (from Grid g in new FilteredElementCollector(doc).OfClass(typeof(Grid))
			where g?.IsValidObject ?? false
			select g).ToList();
		List<BGvpbRJsiunibwQUfQpW> list2 = new List<BGvpbRJsiunibwQUfQpW>();
		List<double> list3 = new List<double>();
		List<double> list4 = new List<double>();
		double num = double.MaxValue;
		double num2 = double.MaxValue;
		bool flag = false;
		for (int num3 = 0; num3 < list.Count; num3++)
		{
			Grid grid = list[num3];
			if (grid.IsCurved)
			{
				continue;
			}
			Line line = grid.Curve as Line;
			if (line == null)
			{
				continue;
			}
			XYZ endPoint = line.GetEndPoint(0);
			XYZ endPoint2 = line.GetEndPoint(1);
			double num4 = endPoint2.X - endPoint.X;
			double num5 = endPoint2.Y - endPoint.Y;
			double num6 = Math.Sqrt(num4 * num4 + num5 * num5);
			if (!(num6 < 1E-06))
			{
				double num7 = num4 / num6;
				double num8 = num5 / num6;
				bool flag2 = Math.Abs(num8) >= Math.Abs(num7);
				double num9 = 0.5 * (endPoint.X + endPoint2.X);
				double num10 = 0.5 * (endPoint.Y + endPoint2.Y);
				num = Math.Min(num, Math.Min(endPoint.X, endPoint2.X));
				num2 = Math.Min(num2, Math.Min(endPoint.Y, endPoint2.Y));
				flag = true;
				if (!flag2)
				{
					list4.Add(num10);
				}
				else
				{
					list3.Add(num9);
				}
				list2.Add(new BGvpbRJsiunibwQUfQpW
				{
					Grid = grid,
					Name = (grid.Name ?? string.Empty).Trim(),
					jOLJseBdVeY = endPoint,
					P1 = endPoint2,
					Q9bJsl5dnrG = num7,
					lF0JsMdotbh = num8,
					qn0Js9X99Vr = flag2,
					danJsxOlEHp = (flag2 ? num9 : num10)
				});
			}
		}
		XYZ xYZ = rkHeGbCXAe3(doc);
		double x;
		if (list3.Count > 0)
		{
			x = list3.Min();
		}
		else
		{
			x = ((!flag) ? xYZ.X : num);
		}
		double y;
		if (list4.Count > 0)
		{
			y = list4.Min();
		}
		else
		{
			y = ((!flag) ? xYZ.Y : num2);
		}
		XYZ xyz_ = new XYZ(x, y, 0.0);
		return new BridgeDocumentContext(doc, string_, xyz_, list_, list, list2);
	}

	private static string gJQeGDekshO(Document document_1)
	{
		try
		{
			ProjectInfo projectInformation = document_1.ProjectInformation;
			if (projectInformation != null && !string.IsNullOrWhiteSpace(projectInformation.UniqueId))
			{
				return projectInformation.UniqueId;
			}
		}
		catch
		{
		}
		if (string.IsNullOrWhiteSpace(document_1.PathName))
		{
			if (!string.IsNullOrWhiteSpace(document_1.Title))
			{
				return document_1.Title.Trim().ToUpperInvariant();
			}
			return "REVIT_DOC";
		}
		return document_1.PathName.Trim().ToUpperInvariant();
	}

	private static XYZ rkHeGbCXAe3(Document document_1)
	{
		try
		{
			BasePoint projectBasePoint = BasePoint.GetProjectBasePoint(document_1);
			if (projectBasePoint != null && projectBasePoint.Position != null)
			{
				return projectBasePoint.Position;
			}
		}
		catch
		{
		}
		try
		{
			BasePoint basePoint = new FilteredElementCollector(document_1).OfCategory(BuiltInCategory.OST_ProjectBasePoint).OfClass(typeof(BasePoint)).Cast<BasePoint>()
				.FirstOrDefault();
			if (basePoint != null && basePoint.Position != null)
			{
				return basePoint.Position;
			}
		}
		catch
		{
		}
		return XYZ.Zero;
	}

	public static double QGVeGvTfyTK(double double_0)
	{
		return double_0 * 304.8;
	}

	public static double A9CeGB6unEF(double double_0)
	{
		return double_0 / 304.8;
	}

	public double nP1eGGjFaLX(double double_0)
	{
		return (double_0 - OriginInternal.X) * 304.8;
	}

	public double SdGeGh20NOl(double double_0)
	{
		return (double_0 - OriginInternal.Y) * 304.8;
	}

	public double Bh7eGwltOY6(double double_0)
	{
		return (double_0 - OriginInternal.Z) * 304.8;
	}

	public void qmmeGQHG1aI(XYZ xyz_1, out double double_0, out double double_1)
	{
		if (xyz_1 != null)
		{
			double_0 = nP1eGGjFaLX(xyz_1.X);
			double_1 = SdGeGh20NOl(xyz_1.Y);
		}
		else
		{
			double_0 = 0.0;
			double_1 = 0.0;
		}
	}

	public static Guid j6QeG6XvvT7(object object_1)
	{
		using MD5 mD = MD5.Create();
		byte[] bytes = Encoding.UTF8.GetBytes("HTCAD:" + (string?)(object_1 ?? string.Empty));
		byte[] array = mD.ComputeHash(bytes);
		array[6] = (byte)((array[6] & 0xF) | 0x30);
		array[8] = (byte)((array[8] & 0x3F) | 0x80);
		return new Guid(array);
	}

	public Level TsSeGrC5QYt(Element element_0)
	{
		if (element_0 != null && element_0.IsValidObject)
		{
			ElementId levelId = element_0.LevelId;
			if (!(levelId != null) || !(levelId != ElementId.InvalidElementId) || !btteG8mnt4D.TryGetValue(levelId.HRlnAakAwKx(), out var value))
			{
				BuiltInParameter[] array = new BuiltInParameter[6]
				{
					BuiltInParameter.INSTANCE_REFERENCE_LEVEL_PARAM,
					BuiltInParameter.FAMILY_LEVEL_PARAM,
					BuiltInParameter.SCHEDULE_LEVEL_PARAM,
					BuiltInParameter.FAMILY_BASE_LEVEL_PARAM,
					BuiltInParameter.WALL_BASE_CONSTRAINT,
					BuiltInParameter.LEVEL_PARAM
				};
				for (int i = 0; i < array.Length; i++)
				{
					Parameter parameter = element_0.get_Parameter(array[i]);
					if (parameter != null && parameter.StorageType == StorageType.ElementId)
					{
						ElementId elementId = parameter.AsElementId();
						if (elementId != null && elementId != ElementId.InvalidElementId && btteG8mnt4D.TryGetValue(elementId.HRlnAakAwKx(), out var value2))
						{
							return value2;
						}
					}
				}
				if (SortedLevels.Count != 0)
				{
					double num = 0.0;
					bool flag = false;
					if (element_0.Location is LocationPoint { Point: not null } locationPoint)
					{
						num = locationPoint.Point.Z;
						flag = true;
					}
					else if (element_0.Location is LocationCurve locationCurve && locationCurve.Curve != null)
					{
						XYZ endPoint = locationCurve.Curve.GetEndPoint(0);
						XYZ endPoint2 = locationCurve.Curve.GetEndPoint(1);
						num = 0.5 * (endPoint.Z + endPoint2.Z);
						flag = true;
					}
					else
					{
						BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
						if (boundingBoxXYZ != null)
						{
							num = boundingBoxXYZ.Max.Z;
							flag = true;
						}
					}
					if (flag)
					{
						Level level = SortedLevels[0];
						double num2 = Math.Abs(num - level.Elevation);
						for (int j = 1; j < SortedLevels.Count; j++)
						{
							double num3 = Math.Abs(num - SortedLevels[j].Elevation);
							if (!(num3 >= num2))
							{
								num2 = num3;
								level = SortedLevels[j];
							}
						}
						return level;
					}
					return SortedLevels[0];
				}
				return null;
			}
			return value;
		}
		return null;
	}

	public void T4heGXEjl4o(XYZ xyz_1, out string string_1, out double double_0, out string string_2, out double double_1)
	{
		qmmeGQHG1aI(xyz_1, out var double_2, out var double_3);
		if (SJ3eGSPfv8k.Count <= 0)
		{
			string_1 = "1";
			double_0 = 0.0;
		}
		else
		{
			BGvpbRJsiunibwQUfQpW bGvpbRJsiunibwQUfQpW = SJ3eGSPfv8k[0];
			double num = Math.Abs(double_2 - bGvpbRJsiunibwQUfQpW.J0WJsmk7MZx);
			for (int i = 1; i < SJ3eGSPfv8k.Count; i++)
			{
				double num2 = Math.Abs(double_2 - SJ3eGSPfv8k[i].J0WJsmk7MZx);
				if (num2 < num)
				{
					num = num2;
					bGvpbRJsiunibwQUfQpW = SJ3eGSPfv8k[i];
				}
			}
			string_1 = (string.IsNullOrWhiteSpace(bGvpbRJsiunibwQUfQpW.Name) ? "1" : bGvpbRJsiunibwQUfQpW.Name);
			double_0 = Math.Round(double_2 - bGvpbRJsiunibwQUfQpW.J0WJsmk7MZx, 1);
		}
		if (mh1eGW2UgFt.Count <= 0)
		{
			string_2 = "A";
			double_1 = 0.0;
			return;
		}
		BGvpbRJsiunibwQUfQpW bGvpbRJsiunibwQUfQpW2 = mh1eGW2UgFt[0];
		double num3 = Math.Abs(double_3 - bGvpbRJsiunibwQUfQpW2.J0WJsmk7MZx);
		for (int j = 1; j < mh1eGW2UgFt.Count; j++)
		{
			double num4 = Math.Abs(double_3 - mh1eGW2UgFt[j].J0WJsmk7MZx);
			if (num4 < num3)
			{
				num3 = num4;
				bGvpbRJsiunibwQUfQpW2 = mh1eGW2UgFt[j];
			}
		}
		string_2 = ((!string.IsNullOrWhiteSpace(bGvpbRJsiunibwQUfQpW2.Name)) ? bGvpbRJsiunibwQUfQpW2.Name : "A");
		double_1 = Math.Round(double_3 - bGvpbRJsiunibwQUfQpW2.J0WJsmk7MZx, 1);
	}

	public string IG5eG0J5Eln(XYZ xyz_1, XYZ xyz_2, out double double_0)
	{
		double_0 = 0.0;
		if (xyz_1 == null || xyz_2 == null || jfZeGy6QYeO.Count == 0)
		{
			return string.Empty;
		}
		double x = xyz_2.X;
		double y = xyz_2.Y;
		double num = Math.Sqrt(x * x + y * y);
		if (num >= 1E-09)
		{
			x /= num;
			y /= num;
			BGvpbRJsiunibwQUfQpW bGvpbRJsiunibwQUfQpW = null;
			double num2 = double.MaxValue;
			double double_1 = 0.0;
			for (int i = 0; i < jfZeGy6QYeO.Count; i++)
			{
				BGvpbRJsiunibwQUfQpW bGvpbRJsiunibwQUfQpW2 = jfZeGy6QYeO[i];
				double num3 = x * bGvpbRJsiunibwQUfQpW2.lF0JsMdotbh - y * bGvpbRJsiunibwQUfQpW2.Q9bJsl5dnrG;
				if (!(Math.Abs(num3) < 0.5))
				{
					double num4 = bGvpbRJsiunibwQUfQpW2.jOLJseBdVeY.X - xyz_1.X;
					double num5 = bGvpbRJsiunibwQUfQpW2.jOLJseBdVeY.Y - xyz_1.Y;
					double num6 = 0.0 - (num4 * bGvpbRJsiunibwQUfQpW2.lF0JsMdotbh - num5 * bGvpbRJsiunibwQUfQpW2.Q9bJsl5dnrG) / num3;
					double num7 = Math.Abs(num6);
					if (!(num7 >= num2))
					{
						num2 = num7;
						double_1 = num6;
						bGvpbRJsiunibwQUfQpW = bGvpbRJsiunibwQUfQpW2;
					}
				}
			}
			if (bGvpbRJsiunibwQUfQpW == null)
			{
				return string.Empty;
			}
			double_0 = Math.Round(QGVeGvTfyTK(double_1), 1);
			return bGvpbRJsiunibwQUfQpW.Name ?? string.Empty;
		}
		return string.Empty;
	}

	public Dictionary<string, object> u4YeG2jm050()
	{
		List<object> list = new List<object>(SJ3eGSPfv8k.Count);
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		for (int i = 0; i < SJ3eGSPfv8k.Count; i++)
		{
			BGvpbRJsiunibwQUfQpW bGvpbRJsiunibwQUfQpW = SJ3eGSPfv8k[i];
			string text = (string.IsNullOrWhiteSpace(bGvpbRJsiunibwQUfQpW.Name) ? (i + 1).ToString(CultureInfo.InvariantCulture) : bGvpbRJsiunibwQUfQpW.Name);
			if (hashSet.Add(text))
			{
				list.Add(new Dictionary<string, object>
				{
					["name"] = text,
					["coord"] = Math.Round(bGvpbRJsiunibwQUfQpW.J0WJsmk7MZx, 1)
				});
			}
		}
		List<object> list2 = new List<object>(mh1eGW2UgFt.Count);
		HashSet<string> hashSet2 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		for (int j = 0; j < mh1eGW2UgFt.Count; j++)
		{
			BGvpbRJsiunibwQUfQpW bGvpbRJsiunibwQUfQpW2 = mh1eGW2UgFt[j];
			string text2 = (string.IsNullOrWhiteSpace(bGvpbRJsiunibwQUfQpW2.Name) ? Dn6eGICDjc0(j) : bGvpbRJsiunibwQUfQpW2.Name);
			if (hashSet2.Add(text2))
			{
				list2.Add(new Dictionary<string, object>
				{
					["name"] = text2,
					["coord"] = Math.Round(bGvpbRJsiunibwQUfQpW2.J0WJsmk7MZx, 1)
				});
			}
		}
		return new Dictionary<string, object>
		{
			["x"] = list,
			["y"] = list2
		};
	}

	public List<object> zhCeGfqoBAx()
	{
		List<object> list = new List<object>(SortedLevels.Count);
		for (int i = 0; i < SortedLevels.Count; i++)
		{
			Level level = SortedLevels[i];
			if (level != null && level.IsValidObject)
			{
				list.Add(new Dictionary<string, object>
				{
					["name"] = level.Name ?? string.Empty,
					["elevationMm"] = Math.Round(Bh7eGwltOY6(level.Elevation), 1)
				});
			}
		}
		return list;
	}

	private static string Dn6eGICDjc0(int int_0)
	{
		if (int_0 < 0 || int_0 >= "ABCDEFGHKLMNPQRSTUVWXYZ".Length)
		{
			return "Y" + (int_0 + 1).ToString(CultureInfo.InvariantCulture);
		}
		return "ABCDEFGHKLMNPQRSTUVWXYZ"[int_0].ToString();
	}

	internal static bool KqVJvXQj2iMnhQg5bAvY()
	{
		return vTMEjEQj0Qtnt5PgDs9R == null;
	}
}
