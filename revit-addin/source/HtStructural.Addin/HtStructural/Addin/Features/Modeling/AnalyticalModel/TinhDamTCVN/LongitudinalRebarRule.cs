using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

[XmlType("LongitudinalRebarRule")]
public class LongitudinalRebarRule
{
	[CompilerGenerated]
	private string WMSjSbPyqBK;

	[CompilerGenerated]
	private double ImEjSvYdjtA;

	[CompilerGenerated]
	private double fHNjSB5NJUP;

	[CompilerGenerated]
	private string D5wjSGTFZ39 = "2";

	[CompilerGenerated]
	private int TgIjSh7QMty;

	[CompilerGenerated]
	private int ziMjSwY5WT0;

	[CompilerGenerated]
	private int hJcjSQy8Wbo;

	[CompilerGenerated]
	private string KygjS6J9ucH = "";

	internal static object VZO0QT65IMBwrqxw0Dgw;

	[XmlElement("MinWidthStr")]
	public string MinWidthStr
	{
		[CompilerGenerated]
		get
		{
			return WMSjSbPyqBK;
		}
		[CompilerGenerated]
		set
		{
			WMSjSbPyqBK = value;
		}
	}

	[XmlElement("MinB")]
	public double MinB
	{
		[CompilerGenerated]
		get
		{
			return ImEjSvYdjtA;
		}
		[CompilerGenerated]
		set
		{
			ImEjSvYdjtA = value;
		}
	}

	[XmlElement("MaxB")]
	public double MaxB
	{
		[CompilerGenerated]
		get
		{
			return fHNjSB5NJUP;
		}
		[CompilerGenerated]
		set
		{
			fHNjSB5NJUP = value;
		}
	}

	[XmlElement("AllowedCS")]
	public string AllowedCS
	{
		[CompilerGenerated]
		get
		{
			return D5wjSGTFZ39;
		}
		[CompilerGenerated]
		set
		{
			D5wjSGTFZ39 = value;
		}
	}

	[XmlIgnore]
	public int CS_Count
	{
		get
		{
			List<int> list = KkJjSDUpADn();
			if (list.Count > 0)
			{
				return list[0];
			}
			return 2;
		}
		set
		{
			if (string.IsNullOrWhiteSpace(AllowedCS))
			{
				AllowedCS = value.ToString();
			}
		}
	}

	[XmlElement("L1_Count")]
	public int L1_Count
	{
		[CompilerGenerated]
		get
		{
			return TgIjSh7QMty;
		}
		[CompilerGenerated]
		set
		{
			TgIjSh7QMty = value;
		}
	}

	[XmlElement("L2_Count")]
	public int L2_Count
	{
		[CompilerGenerated]
		get
		{
			return ziMjSwY5WT0;
		}
		[CompilerGenerated]
		set
		{
			ziMjSwY5WT0 = value;
		}
	}

	[XmlElement("L3_Count")]
	public int L3_Count
	{
		[CompilerGenerated]
		get
		{
			return hJcjSQy8Wbo;
		}
		[CompilerGenerated]
		set
		{
			hJcjSQy8Wbo = value;
		}
	}

	[XmlElement("Note")]
	public string Note
	{
		[CompilerGenerated]
		get
		{
			return KygjS6J9ucH;
		}
		[CompilerGenerated]
		set
		{
			KygjS6J9ucH = value;
		}
	}

	public LongitudinalRebarRule()
	{
	}

	public List<int> KkJjSDUpADn()
	{
		if (!string.IsNullOrWhiteSpace(AllowedCS))
		{
			string[] array = AllowedCS.Split(new char[3] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries);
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

	public LongitudinalRebarRule(string string_3, double double_1, double double_2, int int_3, int int_4, int int_5)
	{
		MinWidthStr = string_3;
		MinB = double_1;
		MaxB = double_2;
		AllowedCS = int_3.ToString();
		L1_Count = int_4;
		L2_Count = int_5;
		L3_Count = 0;
		Note = "";
	}

	public LongitudinalRebarRule(string string_3, double double_1, double double_2, int int_3, int int_4, int int_5, int int_6, string string_4 = "")
	{
		MinWidthStr = string_3;
		MinB = double_1;
		MaxB = double_2;
		AllowedCS = int_3.ToString();
		L1_Count = int_4;
		L2_Count = int_5;
		L3_Count = int_6;
		Note = string_4 ?? "";
	}

	public LongitudinalRebarRule(string string_3, double double_1, double double_2, string string_4, int int_3, int int_4, int int_5, string string_5 = "")
	{
		MinWidthStr = string_3;
		MinB = double_1;
		MaxB = double_2;
		AllowedCS = string_4 ?? "2";
		L1_Count = int_3;
		L2_Count = int_4;
		L3_Count = int_5;
		Note = string_5 ?? "";
	}

	internal static bool eZkaZY65y9NAKOiYrmqi()
	{
		return VZO0QT65IMBwrqxw0Dgw == null;
	}
}
