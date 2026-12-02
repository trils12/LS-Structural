using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamThep;

public class SteelBeamComboForce
{
	[CompilerGenerated]
	private int iB0xFbVkilu;

	[CompilerGenerated]
	private string Y3pxFvmCD0m = string.Empty;

	[CompilerGenerated]
	private double LC4xFB04tha;

	[CompilerGenerated]
	private double iZJxFGJmOMI;

	[CompilerGenerated]
	private double PL7xFhRuqY2;

	[CompilerGenerated]
	private double h2ixFwde9Oo;

	[CompilerGenerated]
	private double nrjxFQwQVHD;

	[CompilerGenerated]
	private double w3RxF6sPKVg;

	private static object G8Ftgx6ZwkPqY0sMqFTM;

	public int ResultIndex
	{
		[CompilerGenerated]
		get
		{
			return iB0xFbVkilu;
		}
		[CompilerGenerated]
		set
		{
			iB0xFbVkilu = value;
		}
	}

	public string ComboName
	{
		[CompilerGenerated]
		get
		{
			return Y3pxFvmCD0m;
		}
		[CompilerGenerated]
		set
		{
			Y3pxFvmCD0m = value;
		}
	}

	public double StationM
	{
		[CompilerGenerated]
		get
		{
			return LC4xFB04tha;
		}
		[CompilerGenerated]
		set
		{
			LC4xFB04tha = value;
		}
	}

	public double AxialForceKn
	{
		[CompilerGenerated]
		get
		{
			return iZJxFGJmOMI;
		}
		[CompilerGenerated]
		set
		{
			iZJxFGJmOMI = value;
		}
	}

	public double ShearForceKn
	{
		[CompilerGenerated]
		get
		{
			return PL7xFhRuqY2;
		}
		[CompilerGenerated]
		set
		{
			PL7xFhRuqY2 = value;
		}
	}

	public double MajorMomentKnm
	{
		[CompilerGenerated]
		get
		{
			return h2ixFwde9Oo;
		}
		[CompilerGenerated]
		set
		{
			h2ixFwde9Oo = value;
		}
	}

	public double MinorMomentKnm
	{
		[CompilerGenerated]
		get
		{
			return nrjxFQwQVHD;
		}
		[CompilerGenerated]
		set
		{
			nrjxFQwQVHD = value;
		}
	}

	public double BimomentKnm2
	{
		[CompilerGenerated]
		get
		{
			return w3RxF6sPKVg;
		}
		[CompilerGenerated]
		set
		{
			w3RxF6sPKVg = value;
		}
	}

	public static List<SteelBeamComboForce> CvoxFD8hBnv(int int_1, object object_1, object object_2, object object_3, object object_4, object object_5, object object_6)
	{
		if (int_1 <= 0 || object_1 == null || ((Array)object_1).Length < int_1 || object_2 == null || ((Array)object_2).Length < int_1 || object_3 == null || ((Array)object_3).Length < int_1 || object_4 == null || ((Array)object_4).Length < int_1 || object_5 == null || ((Array)object_5).Length < int_1 || object_6 == null || ((Array)object_6).Length < int_1)
		{
			throw new ArgumentException("Thiếu bộ nội lực đồng thời hoặc vị trí trạm ETABS.");
		}
		List<SteelBeamComboForce> list = new List<SteelBeamComboForce>();
		for (int i = 0; i < int_1; i++)
		{
			if (string.IsNullOrWhiteSpace((string?)((object[])object_1)[i]) || new double[5]
			{
				((double[])object_2)[i],
				((double[])object_3)[i],
				((double[])object_4)[i],
				((double[])object_5)[i],
				((double[])object_6)[i]
			}.Any((double x) => double.IsNaN(x) || double.IsInfinity(x)))
			{
				throw new ArgumentException($"Dòng nội lực ETABS {i + 1} không hợp lệ.");
			}
			list.Add(new SteelBeamComboForce
			{
				ResultIndex = i,
				ComboName = (string)((object[])object_1)[i],
				StationM = ((double[])object_2)[i],
				AxialForceKn = ((double[])object_3)[i],
				ShearForceKn = ((double[])object_4)[i],
				MajorMomentKnm = ((double[])object_5)[i],
				MinorMomentKnm = ((double[])object_6)[i]
			});
		}
		return list;
	}

	internal static bool zMIZQO6ZQ30uBsCfXX0U()
	{
		return G8Ftgx6ZwkPqY0sMqFTM == null;
	}
}
