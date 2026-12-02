using System;
using System.Collections.Generic;

namespace HtStructural.Addin.Features.Management.IFCExport.UI;

public static class IfcTransformMath
{
	internal static object MsOCG1w8PlGVXmgMQFCY;

	public static IfcVector3 Apply(IfcTransformData t, IfcVector3 p)
	{
		return new IfcVector3
		{
			X = t.Origin.X + t.BasisX.X * p.X + t.BasisY.X * p.Y + t.BasisZ.X * p.Z,
			Y = t.Origin.Y + t.BasisX.Y * p.X + t.BasisY.Y * p.Y + t.BasisZ.Y * p.Z,
			Z = t.Origin.Z + t.BasisX.Z * p.X + t.BasisY.Z * p.Y + t.BasisZ.Z * p.Z
		};
	}

	public static double Distance(IfcVector3 a, IfcVector3 b)
	{
		return Math.Sqrt((a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y) + (a.Z - b.Z) * (a.Z - b.Z));
	}

	public static bool hMsLXMWPgT6(IfcTransformData ifcTransformData_0, IfcTransformData ifcTransformData_1, double double_0 = 1E-07)
	{
		if (ifcTransformData_0 != null && ifcTransformData_1 != null)
		{
			IfcVector3[] array = new IfcVector3[4]
			{
				new IfcVector3(),
				new IfcVector3
				{
					X = 2.0
				},
				new IfcVector3
				{
					Y = 3.0
				},
				new IfcVector3
				{
					Z = 5.0
				}
			};
			foreach (IfcVector3 ifcVector32 in array)
			{
				IfcVector3 ifcVector33 = Apply(ifcTransformData_0, ifcVector32);
				IfcVector3 ifcVector34 = Apply(ifcTransformData_1, new IfcVector3
				{
					X = ifcVector32.X,
					Y = 0.0 - ifcVector32.Y,
					Z = ifcVector32.Z
				});
				if (!CuKLXj2uai1(ifcVector33) || !CuKLXj2uai1(ifcVector34) || Distance(ifcVector33, ifcVector34) > double_0)
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}

	public static double zE0LX9WcjCT(double double_0, double double_1)
	{
		double num = (double_0 - double_1) % 360.0;
		if (!(num <= 180.0))
		{
			num -= 360.0;
		}
		if (num < -180.0)
		{
			num += 360.0;
		}
		return Math.Abs(num);
	}

	public static bool hciLXxg1jeG(double double_0, double double_1, double double_2 = 0.01, double double_3 = 0.01)
	{
		if (double_0 > double_2)
		{
			return false;
		}
		return double_1 <= double_3;
	}

	public static bool UD1LXmBTh5k(IfcVector3 ifcVector3_0, double double_0 = 10000.0)
	{
		if (ifcVector3_0 != null)
		{
			return Distance(ifcVector3_0, new IfcVector3()) > double_0;
		}
		return false;
	}

	private static double Dot(IfcVector3 a, IfcVector3 b)
	{
		return a.X * b.X + a.Y * b.Y + a.Z * b.Z;
	}

	private static bool CuKLXj2uai1(IfcVector3 ifcVector3_0)
	{
		if (ifcVector3_0 == null || double.IsNaN(ifcVector3_0.X) || double.IsInfinity(ifcVector3_0.X) || double.IsNaN(ifcVector3_0.Y) || double.IsInfinity(ifcVector3_0.Y) || double.IsNaN(ifcVector3_0.Z))
		{
			return false;
		}
		return !double.IsInfinity(ifcVector3_0.Z);
	}

	public static List<IfcInspectionIssue> F4cLXNBXJ6H(string string_0, IfcTransformData ifcTransformData_0)
	{
		List<IfcInspectionIssue> list = new List<IfcInspectionIssue>();
		if (ifcTransformData_0 == null || !CuKLXj2uai1(ifcTransformData_0.Origin) || !CuKLXj2uai1(ifcTransformData_0.BasisX) || !CuKLXj2uai1(ifcTransformData_0.BasisY) || !CuKLXj2uai1(ifcTransformData_0.BasisZ))
		{
			list.Add(Issue(string_0, "TR001", "Lỗi", "Không đọc được transform hợp lệ."));
			return list;
		}
		double num = ifcTransformData_0.BasisX.X * (ifcTransformData_0.BasisY.Y * ifcTransformData_0.BasisZ.Z - ifcTransformData_0.BasisY.Z * ifcTransformData_0.BasisZ.Y) - ifcTransformData_0.BasisY.X * (ifcTransformData_0.BasisX.Y * ifcTransformData_0.BasisZ.Z - ifcTransformData_0.BasisX.Z * ifcTransformData_0.BasisZ.Y) + ifcTransformData_0.BasisZ.X * (ifcTransformData_0.BasisX.Y * ifcTransformData_0.BasisY.Z - ifcTransformData_0.BasisX.Z * ifcTransformData_0.BasisY.Y);
		if (!(Math.Abs(Dot(ifcTransformData_0.BasisX, ifcTransformData_0.BasisX) - 1.0) <= 1E-06) || Math.Abs(Dot(ifcTransformData_0.BasisY, ifcTransformData_0.BasisY) - 1.0) > 1E-06 || Math.Abs(Dot(ifcTransformData_0.BasisZ, ifcTransformData_0.BasisZ) - 1.0) > 1E-06 || Math.Abs(Dot(ifcTransformData_0.BasisX, ifcTransformData_0.BasisY)) > 1E-06 || Math.Abs(Dot(ifcTransformData_0.BasisX, ifcTransformData_0.BasisZ)) > 1E-06 || Math.Abs(Dot(ifcTransformData_0.BasisY, ifcTransformData_0.BasisZ)) > 1E-06)
		{
			list.Add(Issue(string_0, "TR002", "Lỗi", "Transform có scale khác 1 hoặc các trục không trực chuẩn."));
		}
		if (!(num >= 0.0))
		{
			list.Add(Issue(string_0, "TR003", "Cảnh báo", "Link đối xứng (mirror); cần kiểm tra hình học IFC sau xuất."));
		}
		if (!(Math.Abs(ifcTransformData_0.BasisZ.X) <= 1E-06) || Math.Abs(ifcTransformData_0.BasisZ.Y) > 1E-06 || ifcTransformData_0.BasisZ.Z < 0.0)
		{
			list.Add(Issue(string_0, "TR004", "Cảnh báo", "Link có trục Z nghiêng hoặc đảo; góc trong bảng chỉ là góc chiếu quanh Z."));
		}
		if (Distance(ifcTransformData_0.Origin, new IfcVector3()) > 10000.0)
		{
			list.Add(Issue(string_0, "CV006", "Cảnh báo", "Gốc link cách Host Internal Origin hơn 10 km; kiểm tra tọa độ nội bộ."));
		}
		return list;
	}

	public static IfcInspectionIssue Issue(string model, string code, string severity, string message)
	{
		return new IfcInspectionIssue
		{
			Model = model,
			Code = code,
			Severity = severity,
			Message = message
		};
	}

	internal static bool AqDqtPw8RATl7CUKICcv()
	{
		return MsOCG1w8PlGVXmgMQFCY == null;
	}
}
