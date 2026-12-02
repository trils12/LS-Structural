using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

[XmlType("StirrupRebarRule")]
public class StirrupRebarRule
{
	[CompilerGenerated]
	private string xuSjSyOfRHU;

	[CompilerGenerated]
	private double vA6jSSVP5eU;

	[CompilerGenerated]
	private double vU2jSW7TiYZ;

	[CompilerGenerated]
	private string vlXjS8f6IS0 = "2";

	[CompilerGenerated]
	private string Lo2jS5Eks5d = "d6, d8";

	[CompilerGenerated]
	private string dvPjSuKlQuF = "100, 120, 150";

	[CompilerGenerated]
	private string RSWjS1CQwso = "150, 200";

	[CompilerGenerated]
	private string qo5jS7OePy6 = "";

	private static object j7xU7l65WqJ5seZ0lMqE;

	[XmlElement("MinWidthStr")]
	public string MinWidthStr
	{
		[CompilerGenerated]
		get
		{
			return xuSjSyOfRHU;
		}
		[CompilerGenerated]
		set
		{
			xuSjSyOfRHU = value;
		}
	}

	[XmlElement("MinB")]
	public double MinB
	{
		[CompilerGenerated]
		get
		{
			return vA6jSSVP5eU;
		}
		[CompilerGenerated]
		set
		{
			vA6jSSVP5eU = value;
		}
	}

	[XmlElement("MaxB")]
	public double MaxB
	{
		[CompilerGenerated]
		get
		{
			return vU2jSW7TiYZ;
		}
		[CompilerGenerated]
		set
		{
			vU2jSW7TiYZ = value;
		}
	}

	[XmlElement("AllowedLegs")]
	public string AllowedLegs
	{
		[CompilerGenerated]
		get
		{
			return vlXjS8f6IS0;
		}
		[CompilerGenerated]
		set
		{
			vlXjS8f6IS0 = value;
		}
	}

	[XmlElement("AllowedDiameters")]
	public string AllowedDiameters
	{
		[CompilerGenerated]
		get
		{
			return Lo2jS5Eks5d;
		}
		[CompilerGenerated]
		set
		{
			Lo2jS5Eks5d = value;
		}
	}

	[XmlElement("SupportSpacings")]
	public string SupportSpacings
	{
		[CompilerGenerated]
		get
		{
			return dvPjSuKlQuF;
		}
		[CompilerGenerated]
		set
		{
			dvPjSuKlQuF = value;
		}
	}

	[XmlElement("MidSpacings")]
	public string MidSpacings
	{
		[CompilerGenerated]
		get
		{
			return RSWjS1CQwso;
		}
		[CompilerGenerated]
		set
		{
			RSWjS1CQwso = value;
		}
	}

	[XmlElement("RuleLogic")]
	public string RuleLogic
	{
		[CompilerGenerated]
		get
		{
			return qo5jS7OePy6;
		}
		[CompilerGenerated]
		set
		{
			qo5jS7OePy6 = value;
		}
	}

	[XmlIgnore]
	public int LegsCount
	{
		get
		{
			List<int> list = QCsjS0illHf();
			if (list.Count <= 0)
			{
				return 2;
			}
			return list[0];
		}
		set
		{
			if (string.IsNullOrWhiteSpace(AllowedLegs))
			{
				AllowedLegs = value.ToString();
			}
		}
	}

	public StirrupRebarRule()
	{
	}

	public StirrupRebarRule(string string_6, double double_2, double double_3, int int_0)
	{
		MinWidthStr = string_6;
		MinB = double_2;
		MaxB = double_3;
		AllowedLegs = int_0.ToString();
		AllowedDiameters = ((int_0 < 4) ? "d6, d8" : "d8, d10");
		SupportSpacings = "100, 120, 150";
		MidSpacings = "150, 200";
		RuleLogic = ((int_0 < 4) ? "Dai 2 nhanh d6/d8" : "Bat buoc 4 nhanh dai theo TCVN");
	}

	public StirrupRebarRule(string string_6, double double_2, double double_3, string string_7, string string_8, string string_9, string string_10, string string_11 = "")
	{
		MinWidthStr = string_6;
		MinB = double_2;
		MaxB = double_3;
		AllowedLegs = string_7 ?? "2";
		AllowedDiameters = string_8 ?? "d6, d8";
		SupportSpacings = string_9 ?? "100, 120, 150";
		MidSpacings = string_10 ?? "150, 200";
		RuleLogic = string_11 ?? "";
	}

	public List<int> QCsjS0illHf()
	{
		if (!string.IsNullOrWhiteSpace(AllowedLegs))
		{
			string[] array = AllowedLegs.Split(new char[3] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries);
			List<int> list = new List<int>();
			string[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				if (int.TryParse(array2[i].Trim(), out var result) && result > 0)
				{
					list.Add(result);
				}
			}
			if (list.Count > 0)
			{
				return (from x in list.Distinct()
					orderby x
					select x).ToList();
			}
			return new List<int> { 2 };
		}
		return new List<int> { 2 };
	}

	public List<int> yZ8jS2ve78D()
	{
		if (!string.IsNullOrWhiteSpace(AllowedDiameters))
		{
			string[] array = AllowedDiameters.Replace("d", "").Replace("D", "").Replace("Φ", "")
				.Replace("φ", "")
				.Split(new char[3] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries);
			List<int> list = new List<int>();
			string[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				if (int.TryParse(array2[i].Trim(), out var result) && result > 0)
				{
					list.Add(result);
				}
			}
			if (list.Count > 0)
			{
				return (from x in list.Distinct()
					orderby x
					select x).ToList();
			}
			return new List<int> { 6, 8 };
		}
		return new List<int> { 6, 8 };
	}

	public List<int> Xq9jSfwXiGF()
	{
		if (!string.IsNullOrWhiteSpace(SupportSpacings))
		{
			string[] array = SupportSpacings.Replace("a", "").Replace("A", "").Split(new char[3] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries);
			List<int> list = new List<int>();
			string[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				if (int.TryParse(array2[i].Trim(), out var result) && result > 0)
				{
					list.Add(result);
				}
			}
			if (list.Count > 0)
			{
				return (from x in list.Distinct()
					orderby x descending
					select x).ToList();
			}
			return new List<int> { 100, 120, 150 };
		}
		return new List<int> { 100, 120, 150 };
	}

	public List<int> PxnjSIy92iC()
	{
		if (!string.IsNullOrWhiteSpace(MidSpacings))
		{
			string[] array = MidSpacings.Replace("a", "").Replace("A", "").Split(new char[3] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries);
			List<int> list = new List<int>();
			string[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				if (int.TryParse(array2[i].Trim(), out var result) && result > 0)
				{
					list.Add(result);
				}
			}
			if (list.Count > 0)
			{
				return (from x in list.Distinct()
					orderby x descending
					select x).ToList();
			}
			return new List<int> { 150, 200 };
		}
		return new List<int> { 150, 200 };
	}

	internal static bool XXV63R658imPgfjLV0tm()
	{
		return j7xU7l65WqJ5seZ0lMqE == null;
	}
}
