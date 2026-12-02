using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public static class VirtualBeamBuilder
{
	public readonly struct zhd7liGblMDnc8ECOgGq(int int_1, bool bool_1, HtVec htVec_2, HtVec htVec_3)
	{
		[CompilerGenerated]
		private readonly int dmJGbMcEwTq = int_1;

		[CompilerGenerated]
		private readonly bool EKKGb9n824J = bool_1;

		[CompilerGenerated]
		private readonly HtVec RpvGbxex1El = htVec_2;

		[CompilerGenerated]
		private readonly HtVec YGrGbmGXhgv = htVec_3;

		internal static object Dr32eRIaeeEOxcdtTf4T;

		public int Id
		{
			[CompilerGenerated]
			get
			{
				return dmJGbMcEwTq;
			}
		}

		public bool IsVirtual
		{
			[CompilerGenerated]
			get
			{
				return EKKGb9n824J;
			}
		}

		public HtVec A
		{
			[CompilerGenerated]
			get
			{
				return RpvGbxex1El;
			}
		}

		public HtVec B
		{
			[CompilerGenerated]
			get
			{
				return YGrGbmGXhgv;
			}
		}

		public double Length => (B - A).Length;

		internal static bool I8IbrNIale7MEEsBGYrE()
		{
			return Dr32eRIaeeEOxcdtTf4T == null;
		}
	}

	public sealed class Result
	{
		[CompilerGenerated]
		private readonly Dictionary<int, int> ytAGbjGtOtW = new Dictionary<int, int>();

		[CompilerGenerated]
		private readonly List<string> I2aGbNhavKh = new List<string>();

		internal static object BpNymWIa9C5Kyks7TWmn;

		public Dictionary<int, int> Redirect
		{
			[CompilerGenerated]
			get
			{
				return ytAGbjGtOtW;
			}
		}

		public List<string> Notes
		{
			[CompilerGenerated]
			get
			{
				return I2aGbNhavKh;
			}
		}

		internal static bool ygSL1SIaxxOKXJX5cvtp()
		{
			return BpNymWIa9C5Kyks7TWmn == null;
		}
	}

	private static object Fs6RGi6YuPKLpwAgkq0s;

	public static Result Fu2N7s30YPV(IReadOnlyList<zhd7liGblMDnc8ECOgGq> ireadOnlyList_0, double double_0 = 0.05, double double_1 = 0.05)
	{
		Result result = new Result();
		if (ireadOnlyList_0 == null || ireadOnlyList_0.Count == 0)
		{
			return result;
		}
		List<zhd7liGblMDnc8ECOgGq> list = ireadOnlyList_0.Where((zhd7liGblMDnc8ECOgGq s) => !s.IsVirtual && s.Length > 1E-06).ToList();
		List<zhd7liGblMDnc8ECOgGq> list2 = (from s in ireadOnlyList_0
			where s.IsVirtual && s.Length > 1E-06
			orderby s.Length descending, s.Id
			select s).ToList();
		List<zhd7liGblMDnc8ECOgGq> list3 = new List<zhd7liGblMDnc8ECOgGq>();
		foreach (zhd7liGblMDnc8ECOgGq wsUGbZ8Nk0q in list2)
		{
			zhd7liGblMDnc8ECOgGq? zhd7liGblMDnc8ECOgGq2 = DvXN7H47nla(wsUGbZ8Nk0q, list, double_0, double_1);
			if (!zhd7liGblMDnc8ECOgGq2.HasValue)
			{
				zhd7liGblMDnc8ECOgGq? zhd7liGblMDnc8ECOgGq3 = DvXN7H47nla(wsUGbZ8Nk0q, list3, double_0, double_1);
				if (!zhd7liGblMDnc8ECOgGq3.HasValue)
				{
					zhd7liGblMDnc8ECOgGq zhd7liGblMDnc8ECOgGq4 = list.Concat(list3).FirstOrDefault((zhd7liGblMDnc8ECOgGq o) => xi1N7LbhZHP(wsUGbZ8Nk0q, o, double_0) > double_1);
					if (!(zhd7liGblMDnc8ECOgGq4.Length <= 0.0))
					{
						result.Notes.Add($"Dầm ảo {"HT_NoneBeam"} {wsUGbZ8Nk0q.Id} chồng một phần lên thanh {zhd7liGblMDnc8ECOgGq4.Id}: cần sửa trong Revit (chạy lại Gán tải tường).");
					}
					list3.Add(wsUGbZ8Nk0q);
				}
				else
				{
					result.Redirect[wsUGbZ8Nk0q.Id] = zhd7liGblMDnc8ECOgGq3.Value.Id;
					result.Notes.Add($"Dầm ảo {"HT_NoneBeam"} {wsUGbZ8Nk0q.Id} trùng dầm ảo {zhd7liGblMDnc8ECOgGq3.Value.Id}: bỏ thanh trùng, tải trùng lặp được lọc.");
				}
			}
			else
			{
				result.Redirect[wsUGbZ8Nk0q.Id] = zhd7liGblMDnc8ECOgGq2.Value.Id;
				result.Notes.Add($"Dầm ảo {"HT_NoneBeam"} {wsUGbZ8Nk0q.Id} nằm trùng dầm {zhd7liGblMDnc8ECOgGq2.Value.Id}: bỏ thanh ảo, chuyển tải tường sang dầm {zhd7liGblMDnc8ECOgGq2.Value.Id}.");
			}
		}
		return result;
	}

	private static zhd7liGblMDnc8ECOgGq? DvXN7H47nla(zhd7liGblMDnc8ECOgGq zhd7liGblMDnc8ECOgGq_0, List<zhd7liGblMDnc8ECOgGq> list_0, double double_0, double double_1)
	{
		zhd7liGblMDnc8ECOgGq? result = null;
		double num = double.MaxValue;
		foreach (zhd7liGblMDnc8ECOgGq item in list_0)
		{
			if (item.Id != zhd7liGblMDnc8ECOgGq_0.Id && vCaN7Uugl5h(item, zhd7liGblMDnc8ECOgGq_0, double_0, double_1, out var double_2) && double_2 < num)
			{
				num = double_2;
				result = item;
			}
		}
		return result;
	}

	public static bool vCaN7Uugl5h(zhd7liGblMDnc8ECOgGq zhd7liGblMDnc8ECOgGq_0, zhd7liGblMDnc8ECOgGq zhd7liGblMDnc8ECOgGq_1, double double_0, double double_1, out double double_2)
	{
		double_2 = double.MaxValue;
		double length = zhd7liGblMDnc8ECOgGq_0.Length;
		double length2 = zhd7liGblMDnc8ECOgGq_1.Length;
		if (!(length >= 1E-06) || length2 < 1E-06)
		{
			return false;
		}
		HtVec htVec = (zhd7liGblMDnc8ECOgGq_0.B - zhd7liGblMDnc8ECOgGq_0.A) / length;
		HtVec b = (zhd7liGblMDnc8ECOgGq_1.B - zhd7liGblMDnc8ECOgGq_1.A) / length2;
		if (!(Math.Abs(htVec.Dot(b)) >= 0.999))
		{
			return false;
		}
		double num = (zhd7liGblMDnc8ECOgGq_1.A - zhd7liGblMDnc8ECOgGq_0.A).Dot(htVec);
		double num2 = (zhd7liGblMDnc8ECOgGq_1.B - zhd7liGblMDnc8ECOgGq_0.A).Dot(htVec);
		double length3 = (zhd7liGblMDnc8ECOgGq_1.A - zhd7liGblMDnc8ECOgGq_0.A - htVec * num).Length;
		double length4 = (zhd7liGblMDnc8ECOgGq_1.B - zhd7liGblMDnc8ECOgGq_0.A - htVec * num2).Length;
		double_2 = Math.Max(length3, length4);
		if (!(double_2 > double_0))
		{
			double num3 = Math.Min(num, num2);
			double num4 = Math.Max(num, num2);
			if (num3 < 0.0 - double_1)
			{
				return false;
			}
			return num4 <= length + double_1;
		}
		return false;
	}

	public static double xi1N7LbhZHP(zhd7liGblMDnc8ECOgGq zhd7liGblMDnc8ECOgGq_0, zhd7liGblMDnc8ECOgGq zhd7liGblMDnc8ECOgGq_1, double double_0)
	{
		double length = zhd7liGblMDnc8ECOgGq_0.Length;
		double length2 = zhd7liGblMDnc8ECOgGq_1.Length;
		if (!(length >= 1E-06) || length2 < 1E-06)
		{
			return 0.0;
		}
		HtVec htVec = (zhd7liGblMDnc8ECOgGq_0.B - zhd7liGblMDnc8ECOgGq_0.A) / length;
		HtVec b = (zhd7liGblMDnc8ECOgGq_1.B - zhd7liGblMDnc8ECOgGq_1.A) / length2;
		if (Math.Abs(htVec.Dot(b)) >= 0.999)
		{
			double num = (zhd7liGblMDnc8ECOgGq_1.A - zhd7liGblMDnc8ECOgGq_0.A).Dot(htVec);
			double num2 = (zhd7liGblMDnc8ECOgGq_1.B - zhd7liGblMDnc8ECOgGq_0.A).Dot(htVec);
			double length3 = (zhd7liGblMDnc8ECOgGq_1.A - zhd7liGblMDnc8ECOgGq_0.A - htVec * num).Length;
			double length4 = (zhd7liGblMDnc8ECOgGq_1.B - zhd7liGblMDnc8ECOgGq_0.A - htVec * num2).Length;
			if (Math.Max(length3, length4) <= double_0)
			{
				double num3 = Math.Max(0.0, Math.Min(num, num2));
				double num4 = Math.Min(length, Math.Max(num, num2));
				return Math.Max(0.0, num4 - num3);
			}
			return 0.0;
		}
		return 0.0;
	}

	internal static bool ffMXtW6Y1xsCuVysXWKm()
	{
		return Fs6RGi6YuPKLpwAgkq0s == null;
	}
}
