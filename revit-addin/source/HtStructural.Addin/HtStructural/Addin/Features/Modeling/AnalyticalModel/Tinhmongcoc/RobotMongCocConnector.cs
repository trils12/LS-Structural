using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.Tinhmongcoc;

public class RobotMongCocConnector
{
	private RobotApplicationConnector tfJ917KwM8O;

	private Dictionary<string, (double, double, double)> H4Z91OG9WOP = new Dictionary<string, (double, double, double)>();

	private Dictionary<string, int> SAS91q8TIHW = new Dictionary<string, int>();

	internal static object jwM4VU6npLsdyecdfHRV;

	public bool IsConnected => tfJ917KwM8O.IsConnected;

	public RobotMongCocConnector()
	{
		tfJ917KwM8O = new RobotApplicationConnector();
		tfJ917KwM8O.Connect();
	}

	public void qen91lyOpYf()
	{
		if (!tfJ917KwM8O.IsConnected)
		{
			tfJ917KwM8O.Connect();
		}
	}

	public string EtE91MrxHQK()
	{
		if (!IsConnected)
		{
			return null;
		}
		try
		{
			object object_ = tfJ917KwM8O.JqKmsn4Fmp7(tfJ917KwM8O.RobotApplication, "Project");
			return (string)tfJ917KwM8O.JqKmsn4Fmp7(object_, "Name");
		}
		catch
		{
			return null;
		}
	}

	public List<string> fpt919dixY9()
	{
		List<string> list = new List<string>();
		if (IsConnected)
		{
			try
			{
				object object_ = tfJ917KwM8O.JqKmsn4Fmp7(tfJ917KwM8O.RobotApplication, "Project");
				object object_2 = tfJ917KwM8O.JqKmsn4Fmp7(object_, "Structure");
				object object_3 = tfJ917KwM8O.JqKmsn4Fmp7(object_2, "Cases");
				object object_4 = tfJ917KwM8O.m11msHmsXiX(object_3, "GetAll", null);
				int num = (int)tfJ917KwM8O.JqKmsn4Fmp7(object_4, "Count");
				for (int i = 1; i <= num; i++)
				{
					object obj = tfJ917KwM8O.m11msHmsXiX(object_4, "Get", new object[1] { i });
					if (obj != null)
					{
						int value = (int)tfJ917KwM8O.JqKmsn4Fmp7(obj, "Number");
						string value2 = (string)tfJ917KwM8O.JqKmsn4Fmp7(obj, "Name");
						list.Add($"{value} - {value2}");
					}
				}
			}
			catch
			{
			}
			return list;
		}
		return list;
	}

	public List<string> WKU91xnlQSR()
	{
		List<string> list = new List<string> { "Base" };
		if (IsConnected)
		{
			try
			{
				object object_ = tfJ917KwM8O.JqKmsn4Fmp7(tfJ917KwM8O.RobotApplication, "Project");
				object object_2 = tfJ917KwM8O.JqKmsn4Fmp7(object_, "Structure");
				object object_3 = tfJ917KwM8O.JqKmsn4Fmp7(object_2, "Storeys");
				int num = (int)tfJ917KwM8O.JqKmsn4Fmp7(object_3, "Count");
				for (int i = 1; i <= num; i++)
				{
					object object_4 = tfJ917KwM8O.m11msHmsXiX(object_3, "Get", new object[1] { i });
					list.Add((string)tfJ917KwM8O.JqKmsn4Fmp7(object_4, "Name"));
				}
			}
			catch
			{
			}
			return list;
		}
		return list;
	}

	public List<(string, double)> nVY91myNQl4()
	{
		List<(string, double)> list = new List<(string, double)>();
		if (IsConnected)
		{
			try
			{
				object object_ = tfJ917KwM8O.JqKmsn4Fmp7(tfJ917KwM8O.RobotApplication, "Project");
				object object_2 = tfJ917KwM8O.JqKmsn4Fmp7(object_, "Structure");
				object object_3 = tfJ917KwM8O.JqKmsn4Fmp7(object_2, "Storeys");
				int num = (int)tfJ917KwM8O.JqKmsn4Fmp7(object_3, "Count");
				double num2 = double.MaxValue;
				for (int i = 1; i <= num; i++)
				{
					object object_4 = tfJ917KwM8O.m11msHmsXiX(object_3, "Get", new object[1] { i });
					string item = (string)tfJ917KwM8O.JqKmsn4Fmp7(object_4, "Name");
					double item2 = 0.0;
					try
					{
						double num3 = (double)tfJ917KwM8O.JqKmsn4Fmp7(object_4, "Level");
						double num4 = (double)tfJ917KwM8O.JqKmsn4Fmp7(object_4, "Height");
						item2 = num3 + num4;
						if (num3 < num2)
						{
							num2 = num3;
						}
					}
					catch
					{
					}
					list.Add((item, item2));
				}
				if (list.Count <= 0 || num2 == double.MaxValue)
				{
					list.Add(("Base", 0.0));
				}
				else
				{
					list.Add(("Base", num2));
				}
				list = list.OrderBy(((string Name, double Elevation) x) => x.Elevation).ToList();
			}
			catch
			{
				list.Add(("Base", 0.0));
			}
			return list;
		}
		return list;
	}

	public List<string> GPX91jcixbp()
	{
		List<string> list = new List<string>();
		if (IsConnected)
		{
			try
			{
				object object_ = tfJ917KwM8O.JqKmsn4Fmp7(tfJ917KwM8O.RobotApplication, "Project");
				object object_2 = tfJ917KwM8O.JqKmsn4Fmp7(object_, "Structure");
				object object_3 = tfJ917KwM8O.JqKmsn4Fmp7(object_2, "Selections");
				object object_4 = tfJ917KwM8O.m11msHmsXiX(object_3, "Get", new object[1] { 1 });
				int num = (int)tfJ917KwM8O.JqKmsn4Fmp7(object_4, "Count");
				for (int i = 1; i <= num; i++)
				{
					list.Add(((int)tfJ917KwM8O.m11msHmsXiX(object_4, "Get", new object[1] { i })).ToString());
				}
			}
			catch
			{
			}
			return list;
		}
		return list;
	}

	public void qMP91NOVKDm(string string_0, out double double_0, out double double_1, out double double_2)
	{
		double_0 = 0.0;
		double_1 = 0.0;
		double_2 = 0.0;
		if (H4Z91OG9WOP.TryGetValue(string_0, out var value))
		{
			(double_0, double_1, double_2) = value;
		}
		else
		{
			if (!IsConnected || !int.TryParse(string_0, out var result))
			{
				return;
			}
			try
			{
				object object_ = tfJ917KwM8O.JqKmsn4Fmp7(tfJ917KwM8O.RobotApplication, "Project");
				object object_2 = tfJ917KwM8O.JqKmsn4Fmp7(object_, "Structure");
				object object_3 = tfJ917KwM8O.JqKmsn4Fmp7(object_2, "Bars");
				object obj = tfJ917KwM8O.m11msHmsXiX(object_3, "Get", new object[1] { result });
				if (obj != null)
				{
					int num = (int)tfJ917KwM8O.JqKmsn4Fmp7(obj, "StartNode");
					int num2 = (int)tfJ917KwM8O.JqKmsn4Fmp7(obj, "EndNode");
					object object_4 = tfJ917KwM8O.JqKmsn4Fmp7(object_2, "Nodes");
					object obj2 = tfJ917KwM8O.m11msHmsXiX(object_4, "Get", new object[1] { num });
					object obj3 = tfJ917KwM8O.m11msHmsXiX(object_4, "Get", new object[1] { num2 });
					double num3 = (double)tfJ917KwM8O.JqKmsn4Fmp7(obj2, "Z");
					double num4 = (double)tfJ917KwM8O.JqKmsn4Fmp7(obj3, "Z");
					object object_5 = ((num3 >= num4) ? obj3 : obj2);
					double_0 = (double)tfJ917KwM8O.JqKmsn4Fmp7(object_5, "X");
					double_1 = (double)tfJ917KwM8O.JqKmsn4Fmp7(object_5, "Y");
					double_2 = (double)tfJ917KwM8O.JqKmsn4Fmp7(object_5, "Z");
					H4Z91OG9WOP[string_0] = (double_0, double_1, double_2);
				}
			}
			catch
			{
			}
		}
	}

	private int hbh91cEjm9h(string string_0)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			string[] array = string_0.Split('-');
			if (array.Length == 0 || !int.TryParse(array[0].Trim(), out var result))
			{
				return -1;
			}
			return result;
		}
		return -1;
	}

	public List<EtabsColumnReaction> FaA91TtOP5N(List<string> list_0, List<string> list_1)
	{
		List<EtabsColumnReaction> list = new List<EtabsColumnReaction>();
		if (!IsConnected || list_0 == null || list_1 == null)
		{
			return list;
		}
		try
		{
			object object_ = tfJ917KwM8O.JqKmsn4Fmp7(tfJ917KwM8O.RobotApplication, "Project");
			object object_2 = tfJ917KwM8O.JqKmsn4Fmp7(object_, "Structure");
			object object_3 = tfJ917KwM8O.JqKmsn4Fmp7(object_2, "Results");
			object object_4 = tfJ917KwM8O.JqKmsn4Fmp7(object_3, "Bars");
			object object_5 = tfJ917KwM8O.JqKmsn4Fmp7(object_2, "Bars");
			object object_6 = tfJ917KwM8O.JqKmsn4Fmp7(object_2, "Nodes");
			object object_7 = tfJ917KwM8O.JqKmsn4Fmp7(object_2, "Storeys");
			object object_8 = tfJ917KwM8O.JqKmsn4Fmp7(object_2, "Selections");
			Dictionary<int, string> dictionary = new Dictionary<int, string>();
			try
			{
				int num = (int)tfJ917KwM8O.JqKmsn4Fmp7(object_7, "Count");
				for (int i = 1; i <= num; i++)
				{
					object object_9 = tfJ917KwM8O.m11msHmsXiX(object_7, "Get", new object[1] { i });
					string value = (string)tfJ917KwM8O.JqKmsn4Fmp7(object_9, "Name");
					string text = (string)tfJ917KwM8O.JqKmsn4Fmp7(object_9, "Objects");
					if (!string.IsNullOrEmpty(text))
					{
						object object_10 = tfJ917KwM8O.m11msHmsXiX(object_8, "Create", new object[1] { 1 });
						tfJ917KwM8O.m11msHmsXiX(object_10, "FromText", new object[1] { text });
						int num2 = (int)tfJ917KwM8O.JqKmsn4Fmp7(object_10, "Count");
						for (int j = 1; j <= num2; j++)
						{
							int key = (int)tfJ917KwM8O.m11msHmsXiX(object_10, "Get", new object[1] { j });
							dictionary[key] = value;
						}
					}
				}
			}
			catch
			{
			}
			foreach (string item in list_0)
			{
				if (!int.TryParse(item, out var result))
				{
					continue;
				}
				try
				{
					object obj2 = tfJ917KwM8O.m11msHmsXiX(object_5, "Get", new object[1] { result });
					if (obj2 == null)
					{
						continue;
					}
					int num3 = (int)tfJ917KwM8O.JqKmsn4Fmp7(obj2, "StartNode");
					int num4 = (int)tfJ917KwM8O.JqKmsn4Fmp7(obj2, "EndNode");
					object obj3 = tfJ917KwM8O.m11msHmsXiX(object_6, "Get", new object[1] { num3 });
					object obj4 = tfJ917KwM8O.m11msHmsXiX(object_6, "Get", new object[1] { num4 });
					if (obj3 == null || obj4 == null)
					{
						continue;
					}
					double num5 = (double)tfJ917KwM8O.JqKmsn4Fmp7(obj3, "Z");
					double num6 = (double)tfJ917KwM8O.JqKmsn4Fmp7(obj4, "Z");
					double x;
					double y;
					double z;
					double num7;
					if (num5 >= num6)
					{
						x = (double)tfJ917KwM8O.JqKmsn4Fmp7(obj4, "X");
						y = (double)tfJ917KwM8O.JqKmsn4Fmp7(obj4, "Y");
						z = num6;
						num7 = 1.0;
					}
					else
					{
						x = (double)tfJ917KwM8O.JqKmsn4Fmp7(obj3, "X");
						y = (double)tfJ917KwM8O.JqKmsn4Fmp7(obj3, "Y");
						z = num5;
						num7 = 0.0;
					}
					string story = ((!dictionary.ContainsKey(result)) ? "NA" : dictionary[result]);
					string label = $"C{result}";
					double colWidth = 300.0;
					double colHeight = 300.0;
					try
					{
						object object_11 = tfJ917KwM8O.m11msHmsXiX(obj2, "GetLabel", new object[1] { 3 });
						object object_12 = tfJ917KwM8O.JqKmsn4Fmp7(object_11, "Data");
						double num8 = (double)tfJ917KwM8O.m11msHmsXiX(object_12, "GetValue", new object[1] { (short)12 });
						double num9 = (double)tfJ917KwM8O.m11msHmsXiX(object_12, "GetValue", new object[1] { (short)13 });
						if (num8 > 0.0 && num9 > 0.0)
						{
							colWidth = num9 * 1000.0;
							colHeight = num8 * 1000.0;
						}
					}
					catch
					{
					}
					foreach (string item2 in list_1)
					{
						int num10 = hbh91cEjm9h(item2);
						if (num10 > 0)
						{
							object object_13 = tfJ917KwM8O.JqKmsn4Fmp7(object_4, "Forces");
							object obj6 = tfJ917KwM8O.m11msHmsXiX(object_13, "Value", new object[3] { result, num10, num7 });
							if (obj6 != null)
							{
								double value2 = (double)tfJ917KwM8O.JqKmsn4Fmp7(obj6, "FX") / 1000.0;
								double value3 = (double)tfJ917KwM8O.JqKmsn4Fmp7(obj6, "FY") / 1000.0;
								double value4 = (double)tfJ917KwM8O.JqKmsn4Fmp7(obj6, "FZ") / 1000.0;
								double value5 = (double)tfJ917KwM8O.JqKmsn4Fmp7(obj6, "MY") / 1000.0;
								double value6 = (double)tfJ917KwM8O.JqKmsn4Fmp7(obj6, "MZ") / 1000.0;
								double value7 = Math.Abs(value2);
								list.Add(new EtabsColumnReaction
								{
									Story = story,
									Label = label,
									UniqueName = item,
									Combo = item2,
									P = Math.Round(value7, 2),
									V2 = Math.Round(value3, 2),
									V3 = Math.Round(value4, 2),
									M2 = Math.Round(value5, 3),
									M3 = Math.Round(value6, 3),
									X = x,
									Y = y,
									Z = z,
									ColWidth = colWidth,
									ColHeight = colHeight
								});
							}
						}
					}
				}
				catch
				{
				}
			}
		}
		catch (Exception)
		{
		}
		List<EtabsColumnReaction> list2 = new List<EtabsColumnReaction>();
		foreach (EtabsColumnReaction jkfDEAIHmV0 in list)
		{
			if (!list2.Any((EtabsColumnReaction dr) => dr.UniqueName == jkfDEAIHmV0.UniqueName && dr.Combo == jkfDEAIHmV0.Combo))
			{
				list2.Add(jkfDEAIHmV0);
			}
		}
		return list2;
	}

	public List<EtabsColumnReaction> k0J9132m86y(List<string> list_0, List<string> list_1)
	{
		return FaA91TtOP5N(list_0, list_1);
	}

	public bool yoL91ZrLCUO()
	{
		return true;
	}

	public List<string> Eif91PNAvPp()
	{
		List<string> list = new List<string>();
		if (IsConnected)
		{
			try
			{
				object object_ = tfJ917KwM8O.JqKmsn4Fmp7(tfJ917KwM8O.RobotApplication, "Project");
				object object_2 = tfJ917KwM8O.JqKmsn4Fmp7(object_, "Structure");
				object object_3 = tfJ917KwM8O.JqKmsn4Fmp7(object_2, "Labels");
				object object_4 = tfJ917KwM8O.m11msHmsXiX(object_3, "GetMany", new object[1] { 11 });
				int num = (int)tfJ917KwM8O.JqKmsn4Fmp7(object_4, "Count");
				for (int i = 1; i <= num; i++)
				{
					object object_5 = tfJ917KwM8O.m11msHmsXiX(object_4, "Get", new object[1] { i });
					list.Add((string)tfJ917KwM8O.JqKmsn4Fmp7(object_5, "Name"));
				}
			}
			catch
			{
			}
			return list;
		}
		return list;
	}

	public List<string> PXh91RX0ZZX()
	{
		HashSet<string> hashSet = new HashSet<string>();
		if (IsConnected)
		{
			try
			{
				object object_ = tfJ917KwM8O.JqKmsn4Fmp7(tfJ917KwM8O.RobotApplication, "Project");
				object object_2 = tfJ917KwM8O.JqKmsn4Fmp7(object_, "Structure");
				object object_3 = tfJ917KwM8O.JqKmsn4Fmp7(object_2, "Labels");
				try
				{
					object object_4 = tfJ917KwM8O.m11msHmsXiX(object_3, "GetMany", new object[1] { 4 });
					int num = Convert.ToInt32(tfJ917KwM8O.JqKmsn4Fmp7(object_4, "Count"));
					for (int i = 1; i <= num; i++)
					{
						object obj = tfJ917KwM8O.m11msHmsXiX(object_4, "Get", new object[1] { i });
						if (obj != null)
						{
							object obj2 = tfJ917KwM8O.JqKmsn4Fmp7(obj, "Data");
							if (obj2 != null && Convert.ToInt32(tfJ917KwM8O.JqKmsn4Fmp7(obj2, "Type")) == 2)
							{
								hashSet.Add(Convert.ToString(tfJ917KwM8O.JqKmsn4Fmp7(obj, "Name")));
							}
						}
					}
				}
				catch
				{
				}
				try
				{
					object object_5 = tfJ917KwM8O.m11msHmsXiX(object_3, "GetMany", new object[1] { 3 });
					int num2 = Convert.ToInt32(tfJ917KwM8O.JqKmsn4Fmp7(object_5, "Count"));
					for (int j = 1; j <= num2; j++)
					{
						object obj4 = tfJ917KwM8O.m11msHmsXiX(object_5, "Get", new object[1] { j });
						if (obj4 == null)
						{
							continue;
						}
						object obj5 = tfJ917KwM8O.JqKmsn4Fmp7(obj4, "Data");
						if (obj5 != null)
						{
							string text = Convert.ToString(tfJ917KwM8O.JqKmsn4Fmp7(obj5, "MaterialName"));
							if (!string.IsNullOrEmpty(text))
							{
								hashSet.Add(text);
							}
						}
					}
				}
				catch
				{
				}
				try
				{
					object object_6 = tfJ917KwM8O.m11msHmsXiX(object_3, "GetMany", new object[1] { 11 });
					int num3 = Convert.ToInt32(tfJ917KwM8O.JqKmsn4Fmp7(object_6, "Count"));
					for (int k = 1; k <= num3; k++)
					{
						object obj7 = tfJ917KwM8O.m11msHmsXiX(object_6, "Get", new object[1] { k });
						if (obj7 == null)
						{
							continue;
						}
						object obj8 = tfJ917KwM8O.JqKmsn4Fmp7(obj7, "Data");
						if (obj8 != null)
						{
							string text2 = Convert.ToString(tfJ917KwM8O.JqKmsn4Fmp7(obj8, "MaterialName"));
							if (!string.IsNullOrEmpty(text2))
							{
								hashSet.Add(text2);
							}
						}
					}
				}
				catch
				{
				}
			}
			catch
			{
			}
			return hashSet.ToList();
		}
		return hashSet.ToList();
	}

	public string z0g91JO3RjI(string string_0, double double_0, string string_1)
	{
		if (!IsConnected || string.IsNullOrEmpty(string_0))
		{
			return string.Empty;
		}
		try
		{
			object object_ = tfJ917KwM8O.JqKmsn4Fmp7(tfJ917KwM8O.RobotApplication, "Project");
			object object_2 = tfJ917KwM8O.JqKmsn4Fmp7(object_, "Structure");
			object object_3 = tfJ917KwM8O.JqKmsn4Fmp7(object_2, "Labels");
			object obj = tfJ917KwM8O.m11msHmsXiX(object_3, "Create", new object[2] { 11, string_0 });
			object object_4 = tfJ917KwM8O.JqKmsn4Fmp7(obj, "Data");
			object object_5 = tfJ917KwM8O.JqKmsn4Fmp7(object_4, "Data");
			tfJ917KwM8O.H6UmssOJ9vK(object_4, "ThicknessType", (short)0);
			tfJ917KwM8O.H6UmssOJ9vK(object_4, "MaterialName", string_1);
			tfJ917KwM8O.H6UmssOJ9vK(object_5, "Type", (short)0);
			tfJ917KwM8O.H6UmssOJ9vK(object_5, "ThickConst", double_0);
			tfJ917KwM8O.m11msHmsXiX(object_3, "Store", new object[1] { obj });
			return string_0;
		}
		catch
		{
			return string.Empty;
		}
	}

	private int D3H91DXqpQo()
	{
		try
		{
			object object_ = tfJ917KwM8O.JqKmsn4Fmp7(tfJ917KwM8O.RobotApplication, "Project");
			object object_2 = tfJ917KwM8O.JqKmsn4Fmp7(object_, "Structure");
			object object_3 = tfJ917KwM8O.JqKmsn4Fmp7(object_2, "Objects");
			return (int)tfJ917KwM8O.JqKmsn4Fmp7(object_3, "FreeNumber");
		}
		catch
		{
			return 1;
		}
	}

	private int Q6891bDwWN2()
	{
		try
		{
			object object_ = tfJ917KwM8O.JqKmsn4Fmp7(tfJ917KwM8O.RobotApplication, "Project");
			object object_2 = tfJ917KwM8O.JqKmsn4Fmp7(object_, "Structure");
			object object_3 = tfJ917KwM8O.JqKmsn4Fmp7(object_2, "Nodes");
			return (int)tfJ917KwM8O.JqKmsn4Fmp7(object_3, "FreeNumber");
		}
		catch
		{
			return 1;
		}
	}

	private int EKI91vdOJrn()
	{
		try
		{
			object object_ = tfJ917KwM8O.JqKmsn4Fmp7(tfJ917KwM8O.RobotApplication, "Project");
			object object_2 = tfJ917KwM8O.JqKmsn4Fmp7(object_, "Structure");
			object object_3 = tfJ917KwM8O.JqKmsn4Fmp7(object_2, "Bars");
			return (int)tfJ917KwM8O.JqKmsn4Fmp7(object_3, "FreeNumber");
		}
		catch
		{
			return 1;
		}
	}

	public string mqV91Bm5GJ8(double double_0, double double_1, double double_2, double double_3, double double_4, string string_0 = "")
	{
		List<(double, double)> list_ = new List<(double, double)>
		{
			((0.0 - double_3) / 2.0, (0.0 - double_4) / 2.0),
			(double_3 / 2.0, (0.0 - double_4) / 2.0),
			(double_3 / 2.0, double_4 / 2.0),
			((0.0 - double_3) / 2.0, double_4 / 2.0)
		};
		return GQ591G3gM2X(double_0, double_1, double_2, list_, string_0);
	}

	public string GQ591G3gM2X(double double_0, double double_1, double double_2, List<(double, double)> list_0, string string_0 = "")
	{
		if (!IsConnected || list_0.Count < 3)
		{
			return string.Empty;
		}
		try
		{
			object object_ = tfJ917KwM8O.JqKmsn4Fmp7(tfJ917KwM8O.RobotApplication, "Project");
			object object_2 = tfJ917KwM8O.JqKmsn4Fmp7(object_, "Structure");
			tfJ917KwM8O.JqKmsn4Fmp7(object_2, "Nodes");
			object object_3 = tfJ917KwM8O.JqKmsn4Fmp7(object_2, "Objects");
			int num = D3H91DXqpQo();
			object robotApplication = tfJ917KwM8O.RobotApplication;
			object object_4 = tfJ917KwM8O.JqKmsn4Fmp7(robotApplication, "CmpntFactory");
			object obj = tfJ917KwM8O.m11msHmsXiX(object_4, "Create", new object[1] { 41 });
			if (obj != null && list_0 != null && list_0.Count > 0)
			{
				tfJ917KwM8O.m11msHmsXiX(obj, "SetSize", new object[1] { list_0.Count });
				for (int i = 0; i < list_0.Count; i++)
				{
					(double, double) tuple = list_0[i];
					tfJ917KwM8O.m11msHmsXiX(obj, "Set", new object[4]
					{
						i + 1,
						double_0 + tuple.Item1,
						double_1 + tuple.Item2,
						double_2
					});
				}
			}
			tfJ917KwM8O.m11msHmsXiX(object_3, "CreateContour", new object[2] { num, obj });
			object object_5 = tfJ917KwM8O.m11msHmsXiX(object_3, "Get", new object[1] { num });
			object object_6 = tfJ917KwM8O.JqKmsn4Fmp7(object_5, "Main");
			try
			{
				tfJ917KwM8O.H6UmssOJ9vK(object_5, "StructuralType", 4);
				object obj2 = tfJ917KwM8O.JqKmsn4Fmp7(object_6, "Attribs");
				if (obj2 != null)
				{
					tfJ917KwM8O.H6UmssOJ9vK(obj2, "Meshed", 1);
				}
			}
			catch
			{
			}
			tfJ917KwM8O.m11msHmsXiX(object_5, "Initialize", null);
			tfJ917KwM8O.m11msHmsXiX(object_5, "Update", null);
			if (!string.IsNullOrEmpty(string_0))
			{
				tfJ917KwM8O.m11msHmsXiX(object_5, "SetLabel", new object[2] { 11, string_0 });
				tfJ917KwM8O.m11msHmsXiX(object_5, "Update", null);
			}
			try
			{
				object obj4 = tfJ917KwM8O.JqKmsn4Fmp7(object_5, "Mesh");
				if (obj4 != null)
				{
					tfJ917KwM8O.m11msHmsXiX(obj4, "Generate", null);
					tfJ917KwM8O.m11msHmsXiX(object_5, "Update", null);
				}
			}
			catch
			{
			}
			return num.ToString();
		}
		catch
		{
			return string.Empty;
		}
	}

	public string fCl91hJLTHU(double double_0, double double_1, double double_2, double double_3)
	{
		if (IsConnected)
		{
			try
			{
				string string_ = $"Cọc_Kz_{double_3:F0}";
				lt591wKMdmd(string_, double_3);
				return Cwe916VfFg6(double_0, double_1, double_2, string_);
			}
			catch
			{
				return string.Empty;
			}
		}
		return string.Empty;
	}

	private void lt591wKMdmd(string string_0, double double_0)
	{
		try
		{
			object object_ = tfJ917KwM8O.JqKmsn4Fmp7(tfJ917KwM8O.RobotApplication, "Project");
			object object_2 = tfJ917KwM8O.JqKmsn4Fmp7(object_, "Structure");
			object object_3 = tfJ917KwM8O.JqKmsn4Fmp7(object_2, "Labels");
			if (tfJ917KwM8O.m11msHmsXiX(object_3, "Get", new object[2] { 0, string_0 }) == null)
			{
				object obj = tfJ917KwM8O.m11msHmsXiX(object_3, "Create", new object[2] { 0, string_0 });
				object object_4 = tfJ917KwM8O.JqKmsn4Fmp7(obj, "Data");
				double num = double_0 * 1000.0;
				double num2 = num * 0.15;
				tfJ917KwM8O.H6UmssOJ9vK(object_4, "UX", 2);
				tfJ917KwM8O.H6UmssOJ9vK(object_4, "UY", 2);
				tfJ917KwM8O.H6UmssOJ9vK(object_4, "UZ", 2);
				tfJ917KwM8O.H6UmssOJ9vK(object_4, "KX", num2);
				tfJ917KwM8O.H6UmssOJ9vK(object_4, "KY", num2);
				tfJ917KwM8O.H6UmssOJ9vK(object_4, "KZ", num);
				tfJ917KwM8O.H6UmssOJ9vK(object_4, "RX", 1);
				tfJ917KwM8O.H6UmssOJ9vK(object_4, "RY", 1);
				tfJ917KwM8O.H6UmssOJ9vK(object_4, "RZ", 0);
				tfJ917KwM8O.m11msHmsXiX(object_3, "Store", new object[1] { obj });
			}
		}
		catch
		{
		}
	}

	public List<string> ulv91Qkuh9W()
	{
		List<string> list = new List<string>();
		if (IsConnected)
		{
			try
			{
				object object_ = tfJ917KwM8O.JqKmsn4Fmp7(tfJ917KwM8O.RobotApplication, "Project");
				object object_2 = tfJ917KwM8O.JqKmsn4Fmp7(object_, "Structure");
				object object_3 = tfJ917KwM8O.JqKmsn4Fmp7(object_2, "Labels");
				object object_4 = tfJ917KwM8O.m11msHmsXiX(object_3, "GetAvailableNames", new object[1] { 10 });
				int num = Convert.ToInt32(tfJ917KwM8O.JqKmsn4Fmp7(object_4, "Count"));
				for (int i = 1; i <= num; i++)
				{
					string text = Convert.ToString(tfJ917KwM8O.m11msHmsXiX(object_4, "Get", new object[1] { i }));
					if (!string.IsNullOrEmpty(text))
					{
						list.Add(text);
					}
				}
			}
			catch
			{
			}
			if (list.Count == 0)
			{
				list.Add("HT_PileSpring");
			}
			return list;
		}
		return list;
	}

	public string Cwe916VfFg6(double double_0, double double_1, double double_2, string string_0, double double_3 = 1.0, string string_1 = "")
	{
		if (!IsConnected)
		{
			return string.Empty;
		}
		try
		{
			object object_ = tfJ917KwM8O.JqKmsn4Fmp7(tfJ917KwM8O.RobotApplication, "Project");
			object object_2 = tfJ917KwM8O.JqKmsn4Fmp7(object_, "Structure");
			object object_3 = tfJ917KwM8O.JqKmsn4Fmp7(object_2, "Nodes");
			object object_4 = tfJ917KwM8O.JqKmsn4Fmp7(object_2, "Bars");
			int num = Q6891bDwWN2();
			tfJ917KwM8O.m11msHmsXiX(object_3, "Create", new object[4] { num, double_0, double_1, double_2 });
			int num2 = Q6891bDwWN2();
			tfJ917KwM8O.m11msHmsXiX(object_3, "Create", new object[4]
			{
				num2,
				double_0,
				double_1,
				double_2 - double_3
			});
			int num3 = EKI91vdOJrn();
			tfJ917KwM8O.m11msHmsXiX(object_4, "Create", new object[3] { num3, num, num2 });
			object object_5 = tfJ917KwM8O.m11msHmsXiX(object_4, "Get", new object[1] { num3 });
			if (!string.IsNullOrEmpty(string_1))
			{
				tfJ917KwM8O.m11msHmsXiX(object_5, "SetLabel", new object[2] { 3, string_1 });
			}
			object object_6 = tfJ917KwM8O.m11msHmsXiX(object_3, "Get", new object[1] { num2 });
			if (!string.IsNullOrEmpty(string_0))
			{
				tfJ917KwM8O.m11msHmsXiX(object_6, "SetLabel", new object[2] { 0, string_0 });
				object object_7 = tfJ917KwM8O.JqKmsn4Fmp7(object_2, "Labels");
				tfJ917KwM8O.m11msHmsXiX(object_7, "Set", new object[3]
				{
					0,
					string_0,
					num2.ToString()
				});
			}
			return num3.ToString();
		}
		catch
		{
			return string.Empty;
		}
	}

	public bool RunAnalysis()
	{
		if (IsConnected)
		{
			try
			{
				object object_ = tfJ917KwM8O.JqKmsn4Fmp7(tfJ917KwM8O.RobotApplication, "Project");
				object object_2 = tfJ917KwM8O.JqKmsn4Fmp7(object_, "CalcEngine");
				tfJ917KwM8O.m11msHmsXiX(object_2, "Calculate", null);
				return true;
			}
			catch
			{
				return false;
			}
		}
		return false;
	}

	public void RyD91rvqNK7(double double_0)
	{
		SAS91q8TIHW.Clear();
		if (!IsConnected)
		{
			return;
		}
		try
		{
			object object_ = tfJ917KwM8O.JqKmsn4Fmp7(tfJ917KwM8O.RobotApplication, "Project");
			object object_2 = tfJ917KwM8O.JqKmsn4Fmp7(object_, "Structure");
			object object_3 = tfJ917KwM8O.JqKmsn4Fmp7(object_2, "Nodes");
			object object_4 = tfJ917KwM8O.JqKmsn4Fmp7(object_2, "Bars");
			object object_5 = tfJ917KwM8O.JqKmsn4Fmp7(object_2, "Selections");
			object object_6 = tfJ917KwM8O.m11msHmsXiX(object_5, "Create", new object[1] { 1 });
			tfJ917KwM8O.m11msHmsXiX(object_6, "FromText", new object[1] { "all" });
			int num = (int)tfJ917KwM8O.JqKmsn4Fmp7(object_6, "Count");
			for (int i = 1; i <= num; i++)
			{
				int num2 = (int)tfJ917KwM8O.m11msHmsXiX(object_6, "Get", new object[1] { i });
				object obj = tfJ917KwM8O.m11msHmsXiX(object_4, "Get", new object[1] { num2 });
				if (obj == null)
				{
					continue;
				}
				int num3 = (int)tfJ917KwM8O.JqKmsn4Fmp7(obj, "StartNode");
				int num4 = (int)tfJ917KwM8O.JqKmsn4Fmp7(obj, "EndNode");
				object obj2 = tfJ917KwM8O.m11msHmsXiX(object_3, "Get", new object[1] { num3 });
				object obj3 = tfJ917KwM8O.m11msHmsXiX(object_3, "Get", new object[1] { num4 });
				if (obj2 != null)
				{
					double value = (double)tfJ917KwM8O.JqKmsn4Fmp7(obj2, "X");
					double value2 = (double)tfJ917KwM8O.JqKmsn4Fmp7(obj2, "Y");
					double num5 = (double)tfJ917KwM8O.JqKmsn4Fmp7(obj2, "Z");
					if (Math.Abs(num5 - double_0) < 0.1)
					{
						string key = $"{Math.Round(value, 3)}_{Math.Round(value2, 3)}_{Math.Round(num5, 3)}";
						if (!SAS91q8TIHW.ContainsKey(key))
						{
							SAS91q8TIHW[key] = num3;
						}
					}
				}
				if (obj3 == null)
				{
					continue;
				}
				double value3 = (double)tfJ917KwM8O.JqKmsn4Fmp7(obj3, "X");
				double value4 = (double)tfJ917KwM8O.JqKmsn4Fmp7(obj3, "Y");
				double num6 = (double)tfJ917KwM8O.JqKmsn4Fmp7(obj3, "Z");
				if (Math.Abs(num6 - double_0) < 0.1)
				{
					string key2 = $"{Math.Round(value3, 3)}_{Math.Round(value4, 3)}_{Math.Round(num6, 3)}";
					if (!SAS91q8TIHW.ContainsKey(key2))
					{
						SAS91q8TIHW[key2] = num4;
					}
				}
			}
		}
		catch
		{
		}
	}

	public string Rl091XQUX5P(double double_0, double double_1, double double_2, double double_3, double double_4, string string_0 = "")
	{
		if (IsConnected)
		{
			try
			{
				object object_ = tfJ917KwM8O.JqKmsn4Fmp7(tfJ917KwM8O.RobotApplication, "Project");
				object object_2 = tfJ917KwM8O.JqKmsn4Fmp7(object_, "Structure");
				object object_3 = tfJ917KwM8O.JqKmsn4Fmp7(object_2, "Nodes");
				object object_4 = tfJ917KwM8O.JqKmsn4Fmp7(object_2, "Bars");
				string key = $"{Math.Round(double_0, 3)}_{Math.Round(double_1, 3)}_{Math.Round(double_4, 3)}";
				int num;
				if (SAS91q8TIHW.ContainsKey(key))
				{
					num = SAS91q8TIHW[key];
				}
				else
				{
					num = Q6891bDwWN2();
					tfJ917KwM8O.m11msHmsXiX(object_3, "Create", new object[4] { num, double_0, double_1, double_4 });
					SAS91q8TIHW[key] = num;
				}
				string key2 = $"{Math.Round(double_2, 3)}_{Math.Round(double_3, 3)}_{Math.Round(double_4, 3)}";
				int num2;
				if (SAS91q8TIHW.ContainsKey(key2))
				{
					num2 = SAS91q8TIHW[key2];
				}
				else
				{
					num2 = Q6891bDwWN2();
					tfJ917KwM8O.m11msHmsXiX(object_3, "Create", new object[4] { num2, double_2, double_3, double_4 });
					SAS91q8TIHW[key2] = num2;
				}
				int num3 = EKI91vdOJrn();
				tfJ917KwM8O.m11msHmsXiX(object_4, "Create", new object[3] { num3, num, num2 });
				object object_5 = tfJ917KwM8O.m11msHmsXiX(object_4, "Get", new object[1] { num3 });
				if (!string.IsNullOrEmpty(string_0))
				{
					tfJ917KwM8O.m11msHmsXiX(object_5, "SetLabel", new object[2] { 3, string_0 });
				}
				return num3.ToString();
			}
			catch
			{
				return string.Empty;
			}
		}
		return string.Empty;
	}

	public List<string> URZ910Jb8D9()
	{
		List<string> list = new List<string>();
		if (IsConnected)
		{
			try
			{
				object object_ = tfJ917KwM8O.JqKmsn4Fmp7(tfJ917KwM8O.RobotApplication, "Project");
				object object_2 = tfJ917KwM8O.JqKmsn4Fmp7(object_, "Structure");
				object object_3 = tfJ917KwM8O.JqKmsn4Fmp7(object_2, "Labels");
				object object_4 = tfJ917KwM8O.m11msHmsXiX(object_3, "GetMany", new object[1] { 3 });
				int num = (int)tfJ917KwM8O.JqKmsn4Fmp7(object_4, "Count");
				for (int i = 1; i <= num; i++)
				{
					object object_5 = tfJ917KwM8O.m11msHmsXiX(object_4, "Get", new object[1] { i });
					list.Add((string)tfJ917KwM8O.JqKmsn4Fmp7(object_5, "Name"));
				}
			}
			catch
			{
			}
			return list;
		}
		return list;
	}

	public string SZa912H7KW6(string string_0, double double_0, double double_1, string string_1)
	{
		if (!IsConnected || string.IsNullOrEmpty(string_0))
		{
			return string.Empty;
		}
		try
		{
			object object_ = tfJ917KwM8O.JqKmsn4Fmp7(tfJ917KwM8O.RobotApplication, "Project");
			object object_2 = tfJ917KwM8O.JqKmsn4Fmp7(object_, "Structure");
			object object_3 = tfJ917KwM8O.JqKmsn4Fmp7(object_2, "Labels");
			object obj = tfJ917KwM8O.m11msHmsXiX(object_3, "Create", new object[2] { 3, string_0 });
			object object_4 = tfJ917KwM8O.JqKmsn4Fmp7(obj, "Data");
			tfJ917KwM8O.H6UmssOJ9vK(object_4, "Type", (short)0);
			tfJ917KwM8O.H6UmssOJ9vK(object_4, "ShapeType", (short)(-3));
			tfJ917KwM8O.H6UmssOJ9vK(object_4, "MaterialName", string_1);
			object object_5 = tfJ917KwM8O.JqKmsn4Fmp7(object_4, "Concrete");
			tfJ917KwM8O.m11msHmsXiX(object_5, "SetValue", new object[2]
			{
				(short)0,
				double_0
			});
			tfJ917KwM8O.m11msHmsXiX(object_5, "SetValue", new object[2]
			{
				(short)1,
				double_1
			});
			tfJ917KwM8O.m11msHmsXiX(object_4, "CalcNonstdGeometry", null);
			tfJ917KwM8O.m11msHmsXiX(object_3, "Store", new object[1] { obj });
			return string_0;
		}
		catch
		{
			return string.Empty;
		}
	}

	public List<string> t5q91fClmvw()
	{
		List<string> list = new List<string>();
		if (IsConnected)
		{
			try
			{
				object object_ = tfJ917KwM8O.JqKmsn4Fmp7(tfJ917KwM8O.RobotApplication, "Project");
				object object_2 = tfJ917KwM8O.JqKmsn4Fmp7(object_, "Structure");
				object object_3 = tfJ917KwM8O.JqKmsn4Fmp7(object_2, "Selections");
				object object_4 = tfJ917KwM8O.m11msHmsXiX(object_3, "Get", new object[1] { 2 });
				int num = (int)tfJ917KwM8O.JqKmsn4Fmp7(object_4, "Count");
				for (int i = 1; i <= num; i++)
				{
					list.Add(((int)tfJ917KwM8O.m11msHmsXiX(object_4, "Get", new object[1] { i })).ToString());
				}
			}
			catch
			{
			}
			return list;
		}
		return list;
	}

	public List<string> MdO91I3XHAN()
	{
		List<string> list = new List<string>();
		if (IsConnected)
		{
			try
			{
				object object_ = tfJ917KwM8O.JqKmsn4Fmp7(tfJ917KwM8O.RobotApplication, "Project");
				object object_2 = tfJ917KwM8O.JqKmsn4Fmp7(object_, "Structure");
				object object_3 = tfJ917KwM8O.JqKmsn4Fmp7(object_2, "Nodes");
				object object_4 = tfJ917KwM8O.m11msHmsXiX(object_3, "GetAll", null);
				int num = (int)tfJ917KwM8O.JqKmsn4Fmp7(object_4, "Count");
				for (int i = 1; i <= num; i++)
				{
					object object_5 = tfJ917KwM8O.m11msHmsXiX(object_4, "Get", new object[1] { i });
					if ((int)tfJ917KwM8O.m11msHmsXiX(object_5, "HasLabel", new object[1] { 0 }) != 0)
					{
						list.Add(((int)tfJ917KwM8O.JqKmsn4Fmp7(object_5, "Number")).ToString());
					}
				}
			}
			catch
			{
			}
			return list;
		}
		return list;
	}

	public List<string> yos91ymMs4T()
	{
		List<string> list = new List<string>();
		if (IsConnected)
		{
			try
			{
				object object_ = tfJ917KwM8O.JqKmsn4Fmp7(tfJ917KwM8O.RobotApplication, "Project");
				object object_2 = tfJ917KwM8O.JqKmsn4Fmp7(object_, "Structure");
				object object_3 = tfJ917KwM8O.JqKmsn4Fmp7(object_2, "Bars");
				object object_4 = tfJ917KwM8O.JqKmsn4Fmp7(object_2, "Nodes");
				object object_5 = tfJ917KwM8O.m11msHmsXiX(object_3, "GetAll", null);
				int num = (int)tfJ917KwM8O.JqKmsn4Fmp7(object_5, "Count");
				List<(int, double)> list2 = new List<(int, double)>();
				for (int i = 1; i <= num; i++)
				{
					object obj = tfJ917KwM8O.m11msHmsXiX(object_5, "Get", new object[1] { i });
					if (obj == null)
					{
						continue;
					}
					int num2 = (int)tfJ917KwM8O.JqKmsn4Fmp7(obj, "StartNode");
					int num3 = (int)tfJ917KwM8O.JqKmsn4Fmp7(obj, "EndNode");
					object obj2 = tfJ917KwM8O.m11msHmsXiX(object_4, "Get", new object[1] { num2 });
					object obj3 = tfJ917KwM8O.m11msHmsXiX(object_4, "Get", new object[1] { num3 });
					if (obj2 != null && obj3 != null)
					{
						double num4 = (double)tfJ917KwM8O.JqKmsn4Fmp7(obj2, "X");
						double num5 = (double)tfJ917KwM8O.JqKmsn4Fmp7(obj2, "Y");
						double num6 = (double)tfJ917KwM8O.JqKmsn4Fmp7(obj2, "Z");
						double num7 = (double)tfJ917KwM8O.JqKmsn4Fmp7(obj3, "X");
						double num8 = (double)tfJ917KwM8O.JqKmsn4Fmp7(obj3, "Y");
						double num9 = (double)tfJ917KwM8O.JqKmsn4Fmp7(obj3, "Z");
						if (Math.Abs(num6 - num9) > 0.1 && Math.Abs(num4 - num7) < 0.1 && Math.Abs(num5 - num8) < 0.1)
						{
							double item = Math.Min(num6, num9);
							list2.Add(((int)tfJ917KwM8O.JqKmsn4Fmp7(obj, "Number"), item));
						}
					}
				}
				if (list2.Count > 0)
				{
					double yUBDEYR7kXC = list2.Min(((int Id, double Z) c) => c.Z);
					list = list2.Where(((int Id, double Z) c) => Math.Abs(c.Z - yUBDEYR7kXC) < 0.1).Select(((int Id, double Z) c) => c.Id.ToString()).ToList();
				}
			}
			catch
			{
			}
			return list.Distinct().ToList();
		}
		return list;
	}

	public List<List<(double, double)>> YXH91S9gE6S(string string_0)
	{
		return new List<List<(double, double)>>();
	}

	public (List<(double, double, double, double)>, List<(double, double)>) tAs91WTZKWH(string string_0)
	{
		List<(double, double, double, double)> list = new List<(double, double, double, double)>();
		List<(double, double)> list2 = new List<(double, double)>();
		if (IsConnected)
		{
			try
			{
				object object_ = tfJ917KwM8O.JqKmsn4Fmp7(tfJ917KwM8O.RobotApplication, "Project");
				object object_2 = tfJ917KwM8O.JqKmsn4Fmp7(object_, "Structure");
				object object_3 = tfJ917KwM8O.JqKmsn4Fmp7(object_2, "Storeys");
				object object_4 = tfJ917KwM8O.JqKmsn4Fmp7(object_2, "Selections");
				object object_5 = tfJ917KwM8O.JqKmsn4Fmp7(object_2, "Bars");
				object object_6 = tfJ917KwM8O.JqKmsn4Fmp7(object_2, "Nodes");
				int num = (int)tfJ917KwM8O.JqKmsn4Fmp7(object_3, "Count");
				string text = "";
				for (int i = 1; i <= num; i++)
				{
					object object_7 = tfJ917KwM8O.m11msHmsXiX(object_3, "Get", new object[1] { i });
					if ((string)tfJ917KwM8O.JqKmsn4Fmp7(object_7, "Name") == string_0)
					{
						text = (string)tfJ917KwM8O.JqKmsn4Fmp7(object_7, "Objects");
						break;
					}
				}
				if (!string.IsNullOrEmpty(text))
				{
					object object_8 = tfJ917KwM8O.m11msHmsXiX(object_4, "Create", new object[1] { 1 });
					tfJ917KwM8O.m11msHmsXiX(object_8, "FromText", new object[1] { text });
					int num2 = (int)tfJ917KwM8O.JqKmsn4Fmp7(object_8, "Count");
					for (int j = 1; j <= num2; j++)
					{
						int num3 = (int)tfJ917KwM8O.m11msHmsXiX(object_8, "Get", new object[1] { j });
						object obj = tfJ917KwM8O.m11msHmsXiX(object_5, "Get", new object[1] { num3 });
						if (obj == null)
						{
							continue;
						}
						int num4 = (int)tfJ917KwM8O.JqKmsn4Fmp7(obj, "StartNode");
						int num5 = (int)tfJ917KwM8O.JqKmsn4Fmp7(obj, "EndNode");
						object object_9 = tfJ917KwM8O.m11msHmsXiX(object_6, "Get", new object[1] { num4 });
						object object_10 = tfJ917KwM8O.m11msHmsXiX(object_6, "Get", new object[1] { num5 });
						double num6 = (double)tfJ917KwM8O.JqKmsn4Fmp7(object_9, "X");
						double num7 = (double)tfJ917KwM8O.JqKmsn4Fmp7(object_9, "Y");
						double num8 = (double)tfJ917KwM8O.JqKmsn4Fmp7(object_9, "Z");
						double num9 = (double)tfJ917KwM8O.JqKmsn4Fmp7(object_10, "X");
						double num10 = (double)tfJ917KwM8O.JqKmsn4Fmp7(object_10, "Y");
						double num11 = (double)tfJ917KwM8O.JqKmsn4Fmp7(object_10, "Z");
						if (Math.Abs(num8 - num11) <= 0.1 || !(Math.Abs(num6 - num9) < 0.1) || !(Math.Abs(num7 - num10) < 0.1))
						{
							if (Math.Abs(num8 - num11) < 0.1)
							{
								list.Add((num6, num7, num9, num10));
							}
						}
						else
						{
							list2.Add((num6, num7));
						}
					}
				}
			}
			catch
			{
			}
			return (list, list2);
		}
		return (list, list2);
	}

	public void kFB918j9Gnk(out List<dynamic> gridX, out List<dynamic> gridY)
	{
		gridX = new List<object>();
		gridY = new List<object>();
		if (!tfJ917KwM8O.IsConnected)
		{
			return;
		}
		try
		{
			object robotApplication = tfJ917KwM8O.RobotApplication;
			object object_ = tfJ917KwM8O.JqKmsn4Fmp7(robotApplication, "Project");
			object object_2 = tfJ917KwM8O.JqKmsn4Fmp7(object_, "AxisMngr");
			object obj = tfJ917KwM8O.m11msHmsXiX(object_2, "Get", new object[1] { 1 });
			if (obj != null)
			{
				object object_3 = tfJ917KwM8O.JqKmsn4Fmp7(obj, "X");
				object object_4 = tfJ917KwM8O.JqKmsn4Fmp7(obj, "Y");
				L0g915F5t6Q(object_3, gridX);
				L0g915F5t6Q(object_4, gridY);
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine("Lỗi đọc Axis: " + ex.Message);
		}
	}

	private void L0g915F5t6Q(object object_1, List<dynamic> gridOutput)
	{
		if (object_1 == null)
		{
			return;
		}
		try
		{
			int num = Convert.ToInt32(tfJ917KwM8O.JqKmsn4Fmp7(object_1, "AxisCount"));
			for (int i = 1; i <= num; i++)
			{
				object[] array = new object[4] { i, "", 0.0, false };
				ParameterModifier[] array2 = new ParameterModifier[1]
				{
					new ParameterModifier(4)
				};
				array2[0][1] = true;
				array2[0][2] = true;
				if (!(bool)tfJ917KwM8O.fmymsUNgwSW(object_1, "GetAxis", array, array2))
				{
					continue;
				}
				object obj = array[1];
				object obj2;
				if (obj != null)
				{
					obj2 = obj.ToString();
					if (obj2 != null)
					{
						goto IL_00c3;
					}
				}
				else
				{
					obj2 = null;
				}
				obj2 = "";
				goto IL_00c3;
				IL_00c3:
				string name = (string)obj2;
				double CO0DEpg0dtp = Convert.ToDouble(array[2]);
				if (!gridOutput.Any((dynamic g) => Math.Abs((double)g.Value - CO0DEpg0dtp) < 0.001))
				{
					gridOutput.Add(new AutoCadGridLineDto
					{
						Name = name,
						Value = CO0DEpg0dtp
					});
				}
			}
		}
		catch (Exception)
		{
		}
	}

	public void cDU91u04enf(string string_0, out List<dynamic> cols, out List<dynamic> bms, out List<dynamic> slbs)
	{
		cols = new List<object>();
		bms = new List<object>();
		slbs = new List<object>();
		if (!IsConnected || string.IsNullOrEmpty(string_0))
		{
			return;
		}
		try
		{
			object object_ = tfJ917KwM8O.JqKmsn4Fmp7(tfJ917KwM8O.RobotApplication, "Project");
			object object_2 = tfJ917KwM8O.JqKmsn4Fmp7(object_, "Structure");
			object object_3 = tfJ917KwM8O.JqKmsn4Fmp7(object_2, "Storeys");
			object object_4 = tfJ917KwM8O.JqKmsn4Fmp7(object_2, "Selections");
			object object_5 = tfJ917KwM8O.JqKmsn4Fmp7(object_2, "Bars");
			object object_6 = tfJ917KwM8O.JqKmsn4Fmp7(object_2, "Nodes");
			object object_7 = tfJ917KwM8O.JqKmsn4Fmp7(object_2, "Objects");
			int num = (int)tfJ917KwM8O.JqKmsn4Fmp7(object_3, "Count");
			string text = "";
			for (int i = 1; i <= num; i++)
			{
				object object_8 = tfJ917KwM8O.m11msHmsXiX(object_3, "Get", new object[1] { i });
				if (string.Equals((string)tfJ917KwM8O.JqKmsn4Fmp7(object_8, "Name"), string_0, StringComparison.OrdinalIgnoreCase))
				{
					text = (string)tfJ917KwM8O.JqKmsn4Fmp7(object_8, "Objects");
					break;
				}
			}
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			try
			{
				object object_9 = tfJ917KwM8O.m11msHmsXiX(object_4, "Create", new object[1] { 1 });
				tfJ917KwM8O.m11msHmsXiX(object_9, "FromText", new object[1] { text });
				int num2 = (int)tfJ917KwM8O.JqKmsn4Fmp7(object_9, "Count");
				for (int j = 1; j <= num2; j++)
				{
					try
					{
						int num3 = (int)tfJ917KwM8O.m11msHmsXiX(object_9, "Get", new object[1] { j });
						object obj = tfJ917KwM8O.m11msHmsXiX(object_5, "Get", new object[1] { num3 });
						if (obj == null)
						{
							continue;
						}
						int num4 = (int)tfJ917KwM8O.JqKmsn4Fmp7(obj, "StartNode");
						int num5 = (int)tfJ917KwM8O.JqKmsn4Fmp7(obj, "EndNode");
						object obj2 = tfJ917KwM8O.m11msHmsXiX(object_6, "Get", new object[1] { num4 });
						object obj3 = tfJ917KwM8O.m11msHmsXiX(object_6, "Get", new object[1] { num5 });
						if (obj2 == null || obj3 == null)
						{
							continue;
						}
						double num6 = (double)tfJ917KwM8O.JqKmsn4Fmp7(obj2, "X");
						double num7 = (double)tfJ917KwM8O.JqKmsn4Fmp7(obj2, "Y");
						double num8 = (double)tfJ917KwM8O.JqKmsn4Fmp7(obj2, "Z");
						double num9 = (double)tfJ917KwM8O.JqKmsn4Fmp7(obj3, "X");
						double num10 = (double)tfJ917KwM8O.JqKmsn4Fmp7(obj3, "Y");
						double num11 = (double)tfJ917KwM8O.JqKmsn4Fmp7(obj3, "Z");
						if (Math.Abs(num8 - num11) <= 0.1 || !(Math.Abs(num6 - num9) < 0.1) || !(Math.Abs(num7 - num10) < 0.1))
						{
							if (!(Math.Abs(num8 - num11) >= 0.1))
							{
								bms.Add(new CsiBeamGeometry
								{
									StartX = num6,
									StartY = num7,
									EndX = num9,
									EndY = num10
								});
							}
							continue;
						}
						double num12 = 0.3;
						double num13 = 0.3;
						double angle = 0.0;
						try
						{
							object obj4 = tfJ917KwM8O.m11msHmsXiX(obj, "GetLabel", new object[1] { 3 });
							if (obj4 != null)
							{
								object obj5 = tfJ917KwM8O.JqKmsn4Fmp7(obj4, "Data");
								if (obj5 != null)
								{
									num12 = Convert.ToDouble(tfJ917KwM8O.m11msHmsXiX(obj5, "GetValue", new object[1] { (short)13 }));
									num13 = Convert.ToDouble(tfJ917KwM8O.m11msHmsXiX(obj5, "GetValue", new object[1] { (short)12 }));
									if (num12 < 0.01)
									{
										num12 = 0.3;
									}
									if (num13 < 0.01)
									{
										num13 = 0.3;
									}
								}
							}
						}
						catch
						{
						}
						try
						{
							angle = Convert.ToDouble(tfJ917KwM8O.JqKmsn4Fmp7(obj, "Gamma"));
						}
						catch
						{
						}
						cols.Add(new FoundationColumnItem
						{
							X = num6,
							Y = num7,
							Width = num12,
							Height = num13,
							Angle = angle,
							Name = ""
						});
					}
					catch
					{
					}
				}
			}
			catch
			{
			}
			try
			{
				double num14 = double.NaN;
				for (int k = 1; k <= num; k++)
				{
					object object_10 = tfJ917KwM8O.m11msHmsXiX(object_3, "Get", new object[1] { k });
					if (string.Equals((string)tfJ917KwM8O.JqKmsn4Fmp7(object_10, "Name"), string_0, StringComparison.OrdinalIgnoreCase))
					{
						num14 = Convert.ToDouble(tfJ917KwM8O.JqKmsn4Fmp7(object_10, "Level"));
						break;
					}
				}
				object object_11 = tfJ917KwM8O.m11msHmsXiX(object_4, "Create", new object[1] { 4 });
				tfJ917KwM8O.m11msHmsXiX(object_11, "FromText", new object[1] { "all" });
				int num15 = (int)tfJ917KwM8O.JqKmsn4Fmp7(object_11, "Count");
				for (int l = 1; l <= num15; l++)
				{
					try
					{
						int num16 = (int)tfJ917KwM8O.m11msHmsXiX(object_11, "Get", new object[1] { l });
						object obj10 = tfJ917KwM8O.m11msHmsXiX(object_7, "Get", new object[1] { num16 });
						if (obj10 == null)
						{
							continue;
						}
						object obj11 = tfJ917KwM8O.JqKmsn4Fmp7(obj10, "Main");
						if (obj11 == null)
						{
							continue;
						}
						List<(double, double)> list = new List<(double, double)>();
						double num17 = 0.0;
						int num18 = 0;
						try
						{
							object obj12 = tfJ917KwM8O.JqKmsn4Fmp7(obj11, "Geometry");
							if (obj12 != null)
							{
								object obj13 = tfJ917KwM8O.JqKmsn4Fmp7(obj12, "Segments");
								if (obj13 != null)
								{
									int num19 = (int)tfJ917KwM8O.JqKmsn4Fmp7(obj13, "Count");
									for (int m = 1; m <= num19; m++)
									{
										try
										{
											object object_12 = tfJ917KwM8O.m11msHmsXiX(obj13, "Get", new object[1] { m });
											object object_13 = tfJ917KwM8O.JqKmsn4Fmp7(object_12, "P1");
											double item = (double)tfJ917KwM8O.JqKmsn4Fmp7(object_13, "X");
											double item2 = (double)tfJ917KwM8O.JqKmsn4Fmp7(object_13, "Y");
											double num20 = (double)tfJ917KwM8O.JqKmsn4Fmp7(object_13, "Z");
											list.Add((item, item2));
											num17 += num20;
											num18++;
										}
										catch
										{
										}
									}
								}
							}
						}
						catch
						{
						}
						if (list.Count >= 3 && (double.IsNaN(num14) || num18 <= 0 || !(Math.Abs(num17 / (double)num18 - num14) > 1.5)))
						{
							slbs.Add(new PolygonPoints
							{
								Points = list
							});
						}
					}
					catch
					{
					}
				}
			}
			catch
			{
			}
		}
		catch
		{
		}
	}

	public List<PileFootingPointResult> WPx911CEvIv(List<string> list_0, List<string> list_1)
	{
		List<PileFootingPointResult> list = new List<PileFootingPointResult>();
		if (!IsConnected || list_0 == null || list_0.Count == 0 || list_1 == null || list_1.Count == 0)
		{
			return list;
		}
		try
		{
			object object_ = tfJ917KwM8O.JqKmsn4Fmp7(tfJ917KwM8O.RobotApplication, "Project");
			object object_2 = tfJ917KwM8O.JqKmsn4Fmp7(object_, "Structure");
			object object_3 = tfJ917KwM8O.JqKmsn4Fmp7(object_2, "Results");
			object object_4 = tfJ917KwM8O.JqKmsn4Fmp7(object_3, "Nodes");
			object object_5 = tfJ917KwM8O.JqKmsn4Fmp7(object_4, "Reactions");
			object object_6 = tfJ917KwM8O.JqKmsn4Fmp7(object_2, "Nodes");
			foreach (string item in list_0)
			{
				if (!int.TryParse(item, out var result))
				{
					continue;
				}
				object obj = tfJ917KwM8O.m11msHmsXiX(object_6, "Get", new object[1] { result });
				if (obj == null)
				{
					continue;
				}
				double value = (double)tfJ917KwM8O.JqKmsn4Fmp7(obj, "X");
				double value2 = (double)tfJ917KwM8O.JqKmsn4Fmp7(obj, "Y");
				double value3 = (double)tfJ917KwM8O.JqKmsn4Fmp7(obj, "Z");
				double num = double.MinValue;
				double num2 = double.MaxValue;
				string ndMaxCombo = "";
				string ndMinCombo = "";
				double num3 = 0.0;
				string qMaxCombo = "";
				foreach (string item2 in list_1)
				{
					int num4 = hbh91cEjm9h(item2);
					if (num4 <= 0)
					{
						continue;
					}
					object obj2 = tfJ917KwM8O.m11msHmsXiX(object_5, "Value", new object[2] { result, num4 });
					if (obj2 != null)
					{
						double num5 = (double)tfJ917KwM8O.JqKmsn4Fmp7(obj2, "FZ") / 1000.0;
						double num6 = (double)tfJ917KwM8O.JqKmsn4Fmp7(obj2, "FX") / 1000.0;
						double num7 = (double)tfJ917KwM8O.JqKmsn4Fmp7(obj2, "FY") / 1000.0;
						double num8 = num5;
						double num9 = Math.Sqrt(num6 * num6 + num7 * num7);
						if (!(num8 <= num))
						{
							num = num8;
							ndMaxCombo = item2;
						}
						if (!(num8 >= num2))
						{
							num2 = num8;
							ndMinCombo = item2;
						}
						if (num9 > num3)
						{
							num3 = num9;
							qMaxCombo = item2;
						}
					}
				}
				if (num != double.MinValue)
				{
					list.Add(new PileFootingPointResult
					{
						PointName = "Spring " + result,
						X = Math.Round(value, 3),
						Y = Math.Round(value2, 3),
						Z = Math.Round(value3, 3),
						NdMax = Math.Round(num, 2),
						NdMaxCombo = ndMaxCombo,
						NdMin = Math.Round(num2, 2),
						NdMinCombo = ndMinCombo,
						QMax = Math.Round(num3, 2),
						QMaxCombo = qMaxCombo,
						ColWidth = 300.0,
						ColHeight = 300.0
					});
				}
			}
		}
		catch
		{
		}
		return list;
	}

	internal static bool isqLbm6ntvhrEh6LTMLc()
	{
		return jwM4VU6npLsdyecdfHRV == null;
	}
}
