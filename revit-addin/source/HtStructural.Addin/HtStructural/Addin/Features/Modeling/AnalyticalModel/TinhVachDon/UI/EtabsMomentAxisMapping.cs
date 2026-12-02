using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.UI;

public class EtabsMomentAxisMapping
{
	[CompilerGenerated]
	private string TABNCvnmwQd = "M3";

	[CompilerGenerated]
	private string TYuNCBVx9B6 = "M2";

	[CompilerGenerated]
	private double aOvNCG9HD6n = 1.0;

	[CompilerGenerated]
	private double yODNChxBVQp = 1.0;

	[CompilerGenerated]
	private double F4qNCw5wGCZ = 1.0;

	internal static object qT1D456qRwBIQTe4ihTC;

	public string MxFrom
	{
		[CompilerGenerated]
		get
		{
			return TABNCvnmwQd;
		}
		[CompilerGenerated]
		set
		{
			TABNCvnmwQd = value;
		}
	}

	public string MyFrom
	{
		[CompilerGenerated]
		get
		{
			return TYuNCBVx9B6;
		}
		[CompilerGenerated]
		set
		{
			TYuNCBVx9B6 = value;
		}
	}

	public double MxSign
	{
		[CompilerGenerated]
		get
		{
			return aOvNCG9HD6n;
		}
		[CompilerGenerated]
		set
		{
			aOvNCG9HD6n = value;
		}
	}

	public double MySign
	{
		[CompilerGenerated]
		get
		{
			return yODNChxBVQp;
		}
		[CompilerGenerated]
		set
		{
			yODNChxBVQp = value;
		}
	}

	public double AxialSign
	{
		[CompilerGenerated]
		get
		{
			return F4qNCw5wGCZ;
		}
		[CompilerGenerated]
		set
		{
			F4qNCw5wGCZ = value;
		}
	}

	public EtabsMomentAxisMapping(string string_2 = "M3", string string_3 = "M2", double double_3 = 1.0, double double_4 = 1.0, double double_5 = 1.0)
	{
		if (!(string_2 != "M2") || !(string_2 != "M3"))
		{
			if (!(string_3 != "M2") || !(string_3 != "M3"))
			{
				if (string_2 == string_3)
				{
					throw new ArgumentException("Mx và My không thể cùng lấy từ một thành phần");
				}
				MxFrom = string_2;
				MyFrom = string_3;
				MxSign = double_3;
				MySign = double_4;
				AxialSign = double_5;
				return;
			}
			throw new ArgumentException("Nguồn momen phải là M2 hoặc M3");
		}
		throw new ArgumentException("Nguồn momen phải là M2 hoặc M3");
	}

	public double[] Apply(EtabsPierForceRow row)
	{
		if (row != null)
		{
			if ((MxFrom != "M2" && MxFrom != "M3") || (MyFrom != "M2" && MyFrom != "M3") || MxFrom == MyFrom)
			{
				throw new InvalidOperationException("Ánh xạ Mx/My phải dùng hai trục M2/M3 khác nhau.");
			}
			double[] array = new double[3] { MxSign, MySign, AxialSign };
			int num = 0;
			double num2;
			double num3;
			while (true)
			{
				if (num >= array.Length)
				{
					array = new double[6] { row.P, row.M2, row.M3, row.V2, row.V3, row.T };
					foreach (double d in array)
					{
						if (double.IsNaN(d) || double.IsInfinity(d))
						{
							throw new InvalidOperationException("ETABS trả về nội lực không hữu hạn.");
						}
					}
					num2 = ((!(MxFrom == "M2")) ? row.M3 : row.M2);
					num3 = ((!(MyFrom == "M2")) ? row.M3 : row.M2);
					break;
				}
				double num4 = array[num];
				if (num4 == 1.0 || num4 == -1.0)
				{
					num++;
					continue;
				}
				throw new InvalidOperationException("Hệ số dấu ETABS chỉ nhận +1 hoặc −1.");
			}
			double num5 = num3;
			return new double[3]
			{
				AxialSign * row.P,
				MxSign * num2,
				MySign * num5
			};
		}
		throw new ArgumentNullException("row");
	}

	internal static bool rVQF7t6qJihgBefrp1LA()
	{
		return qT1D456qRwBIQTe4ihTC == null;
	}
}
