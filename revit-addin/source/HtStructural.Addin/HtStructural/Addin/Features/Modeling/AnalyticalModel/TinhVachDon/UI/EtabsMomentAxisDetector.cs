using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.UI;

public static class EtabsMomentAxisDetector
{
	public class AOo5sJBEecyTOGHJ3dnu
	{
		[CompilerGenerated]
		private double j6xBElbOwEk;

		[CompilerGenerated]
		private double x1MBEMRdPke;

		[CompilerGenerated]
		private int aV8BE9wSgrH;

		internal static object ApqWyoIXaYnfnrimxubs;

		public double Angle
		{
			[CompilerGenerated]
			get
			{
				return j6xBElbOwEk;
			}
			[CompilerGenerated]
			set
			{
				j6xBElbOwEk = value;
			}
		}

		public double Length
		{
			[CompilerGenerated]
			get
			{
				return x1MBEMRdPke;
			}
			[CompilerGenerated]
			set
			{
				x1MBEMRdPke = value;
			}
		}

		public int NArea
		{
			[CompilerGenerated]
			get
			{
				return aV8BE9wSgrH;
			}
			[CompilerGenerated]
			set
			{
				aV8BE9wSgrH = value;
			}
		}

		internal static bool IsSTYZIXKBZBfbnQhAWl()
		{
			return ApqWyoIXaYnfnrimxubs == null;
		}
	}

	public class cPIma3BExoZUlYAxjZEg
	{
		[CompilerGenerated]
		private int uapBEmmKbrK;

		[CompilerGenerated]
		private Dictionary<string, int> C9cBEjexQNv = new Dictionary<string, int>
		{
			{ "M2", 0 },
			{ "M3", 0 }
		};

		[CompilerGenerated]
		private double? mvgBENBI6Kl;

		[CompilerGenerated]
		private double? W6yBEcxhL8t;

		[CompilerGenerated]
		private string e41BETiQDRl = "khong ket luan";

		[CompilerGenerated]
		private string cMnBE3g6BRu = "";

		internal static object Ey0xNEIX46SFmJJJEw3b;

		public int NPier
		{
			[CompilerGenerated]
			get
			{
				return uapBEmmKbrK;
			}
			[CompilerGenerated]
			set
			{
				uapBEmmKbrK = value;
			}
		}

		public Dictionary<string, int> Votes
		{
			[CompilerGenerated]
			get
			{
				return C9cBEjexQNv;
			}
			[CompilerGenerated]
			set
			{
				C9cBEjexQNv = value;
			}
		}

		public double? R2Median
		{
			[CompilerGenerated]
			get
			{
				return mvgBENBI6Kl;
			}
			[CompilerGenerated]
			set
			{
				mvgBENBI6Kl = value;
			}
		}

		public double? R3Median
		{
			[CompilerGenerated]
			get
			{
				return W6yBEcxhL8t;
			}
			[CompilerGenerated]
			set
			{
				W6yBEcxhL8t = value;
			}
		}

		public string Verdict
		{
			[CompilerGenerated]
			get
			{
				return e41BETiQDRl;
			}
			[CompilerGenerated]
			set
			{
				e41BETiQDRl = value;
			}
		}

		public string Detail
		{
			[CompilerGenerated]
			get
			{
				return cMnBE3g6BRu;
			}
			[CompilerGenerated]
			set
			{
				cMnBE3g6BRu = value;
			}
		}

		internal static bool TF0aflIXoYkfVc07WW2B()
		{
			return Ey0xNEIX46SFmJJJEw3b == null;
		}
	}

	public static List<(string, double[])> JxZNCr7II6n(List<EtabsPierForceRow> list_0, string string_0 = null, string string_1 = null, EtabsMomentAxisMapping etabsMomentAxisMapping_0 = null, string string_2 = null)
	{
		etabsMomentAxisMapping_0 = etabsMomentAxisMapping_0 ?? new EtabsMomentAxisMapping();
		List<(string, double[])> list = new List<(string, double[])>();
		foreach (EtabsPierForceRow item in list_0)
		{
			if ((string_0 == null || !(item.Pier != string_0)) && (string_1 == null || !(item.Story != string_1)) && (string_2 == null || item.Loc.Equals(string_2, StringComparison.OrdinalIgnoreCase)))
			{
				list.Add(($"{item.Combo}@{item.Story}-{item.Loc}", etabsMomentAxisMapping_0.Apply(item)));
			}
		}
		return list;
	}

	public static cPIma3BExoZUlYAxjZEg jItNCXYg5MD(Dictionary<string, AOo5sJBEecyTOGHJ3dnu> dictionary_0, Dictionary<string, double[]> dictionary_1, Dictionary<string, double[]> dictionary_2, double double_0 = 20.0, int int_0 = 2)
	{
		cPIma3BExoZUlYAxjZEg cPIma3BExoZUlYAxjZEg2 = new cPIma3BExoZUlYAxjZEg();
		List<double> list = new List<double>();
		List<double> list2 = new List<double>();
		int num = 0;
		foreach (string item in dictionary_1.Keys.Intersect(dictionary_2.Keys).ToList())
		{
			if (!dictionary_0.TryGetValue(item, out var value))
			{
				continue;
			}
			double num2 = value.Angle % 180.0;
			double[] array;
			double[] array2;
			if (Math.Min(num2, 180.0 - num2) > double_0)
			{
				if (!(Math.Abs(num2 - 90.0) <= double_0))
				{
					continue;
				}
				array = dictionary_2[item];
				array2 = dictionary_1[item];
			}
			else
			{
				array = dictionary_1[item];
				array2 = dictionary_2[item];
			}
			if (!(array2[0] <= 0.0) && !(array2[1] <= 0.0))
			{
				double num3 = array[0] / array2[0];
				double num4 = array[1] / array2[1];
				list.Add(num3);
				list2.Add(num4);
				cPIma3BExoZUlYAxjZEg2.Votes[(num4 <= num3) ? "M2" : "M3"]++;
				num++;
			}
		}
		cPIma3BExoZUlYAxjZEg2.NPier = num;
		if (list.Count > 0)
		{
			list.Sort();
			cPIma3BExoZUlYAxjZEg2.R2Median = list[list.Count / 2];
		}
		if (list2.Count > 0)
		{
			list2.Sort();
			cPIma3BExoZUlYAxjZEg2.R3Median = list2[list2.Count / 2];
		}
		if (num >= int_0)
		{
			string text = ((cPIma3BExoZUlYAxjZEg2.Votes["M3"] <= cPIma3BExoZUlYAxjZEg2.Votes["M2"]) ? "M2" : "M3");
			double num5 = (double)cPIma3BExoZUlYAxjZEg2.Votes[text] / (double)num;
			double? num6 = ((!(text == "M3")) ? cPIma3BExoZUlYAxjZEg2.R2Median : cPIma3BExoZUlYAxjZEg2.R3Median);
			double? num7 = ((!(text == "M3")) ? cPIma3BExoZUlYAxjZEg2.R3Median : cPIma3BExoZUlYAxjZEg2.R2Median);
			bool flag = num6.HasValue && num7.HasValue && num6.Value > 1.0 && num6.Value >= 1.5 * num7.Value;
			if (!((num5 >= 0.8) & flag))
			{
				cPIma3BExoZUlYAxjZEg2.Detail = $"Không tách bạch: {cPIma3BExoZUlYAxjZEg2.Votes["M2"]} M2 vs {cPIma3BExoZUlYAxjZEg2.Votes["M3"]} M3 trên {num} vách, tỉ số trung vị M2={cPIma3BExoZUlYAxjZEg2.R2Median}, M3={cPIma3BExoZUlYAxjZEg2.R3Median}. Hai trường hợp tải có thể không thuần một phương ngang.";
			}
			else
			{
				cPIma3BExoZUlYAxjZEg2.Verdict = text;
				cPIma3BExoZUlYAxjZEg2.Detail = $"{cPIma3BExoZUlYAxjZEg2.Votes[text]}/{num} vách cho thấy {text} tăng mạnh khi tải tác dụng dọc trục dài (tỉ số trung vị {num6.Value:F1}) trong khi thành phần còn lại chỉ {num7.Value:F1} -> {text} là momen TRONG mặt phẳng. Dùng AxisMap(mx_from='{text}').";
			}
			return cPIma3BExoZUlYAxjZEg2;
		}
		cPIma3BExoZUlYAxjZEg2.Detail = $"Chỉ có {num} vách dùng được (cần >= {int_0}). Kiểm tra hai trường hợp tải có đúng là tải ngang theo hai phương không.";
		return cPIma3BExoZUlYAxjZEg2;
	}
}
