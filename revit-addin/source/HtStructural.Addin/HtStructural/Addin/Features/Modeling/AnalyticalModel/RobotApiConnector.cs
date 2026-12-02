#define TRACE
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.Tinhmongbang;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class RobotApiConnector
{
	private RobotApplicationConnector oeLxsjOZKjB;

	internal static object PRLMpP6LgQ5CBNRVwnd1;

	public bool Connect()
	{
		oeLxsjOZKjB = new RobotApplicationConnector();
		bool flag = oeLxsjOZKjB.Connect();
		if (flag && string.IsNullOrEmpty(HRnxsHabOd6()))
		{
			MessageBox.Show("Cảnh báo: Bạn có thể đang kết nối nhầm vào tiến trình ngầm (Zombie Process) của Robot. Vui lòng bật Task Manager, tắt toàn bộ các ứng dụng Robot.exe chạy ngầm và mở lại phần mềm Robot.", "Cảnh báo Zombie Process", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
		return flag;
	}

	public string HRnxsHabOd6()
	{
		if (oeLxsjOZKjB == null || !oeLxsjOZKjB.IsConnected)
		{
			return "";
		}
		try
		{
			object object_ = oeLxsjOZKjB.JqKmsn4Fmp7(oeLxsjOZKjB.RobotApplication, "Project");
			return (string)oeLxsjOZKjB.JqKmsn4Fmp7(object_, "Name");
		}
		catch
		{
			return "";
		}
	}

	public List<string> hKVxsU1qxPf()
	{
		List<string> list = new List<string> { "Base" };
		if (oeLxsjOZKjB == null || !oeLxsjOZKjB.IsConnected)
		{
			return list;
		}
		try
		{
			object object_ = oeLxsjOZKjB.JqKmsn4Fmp7(oeLxsjOZKjB.RobotApplication, "Project");
			object object_2 = oeLxsjOZKjB.JqKmsn4Fmp7(object_, "Structure");
			object object_3 = oeLxsjOZKjB.JqKmsn4Fmp7(object_2, "Storeys");
			int num = (int)oeLxsjOZKjB.JqKmsn4Fmp7(object_3, "Count");
			for (int i = 1; i <= num; i++)
			{
				object object_4 = oeLxsjOZKjB.m11msHmsXiX(object_3, "Get", new object[1] { i });
				list.Add((string)oeLxsjOZKjB.JqKmsn4Fmp7(object_4, "Name"));
			}
		}
		catch
		{
		}
		return list;
	}

	public List<string> s0txsLATLDj()
	{
		List<string> list = new List<string>();
		if (oeLxsjOZKjB == null || !oeLxsjOZKjB.IsConnected)
		{
			return list;
		}
		try
		{
			object object_ = oeLxsjOZKjB.JqKmsn4Fmp7(oeLxsjOZKjB.RobotApplication, "Project");
			object object_2 = oeLxsjOZKjB.JqKmsn4Fmp7(object_, "Preferences");
			object object_3 = oeLxsjOZKjB.JqKmsn4Fmp7(object_2, "Materials");
			string text = (string)oeLxsjOZKjB.m11msHmsXiX(object_3, "GetConcrete", null);
			if (!string.IsNullOrEmpty(text))
			{
				list.Add(text);
			}
			list.Add("B20");
			list.Add("B25");
			list.Add("B30");
		}
		catch
		{
		}
		return list;
	}

	public void bYDxsC1xXJw(string string_0, out List<dynamic> gridX, out List<dynamic> gridY, out List<dynamic> columns, out List<dynamic> beams, out List<dynamic> slabs, out List<dynamic> refColumns)
	{
		gridX = new List<object>();
		gridY = new List<object>();
		columns = new List<object>();
		beams = new List<object>();
		slabs = new List<object>();
		refColumns = new List<object>();
		if (oeLxsjOZKjB == null || !oeLxsjOZKjB.IsConnected)
		{
			return;
		}
		try
		{
			object object_ = oeLxsjOZKjB.JqKmsn4Fmp7(oeLxsjOZKjB.RobotApplication, "Project");
			object object_2 = oeLxsjOZKjB.JqKmsn4Fmp7(object_, "Structure");
			Dictionary<string, double> dictionary = new Dictionary<string, double>();
			try
			{
				object object_3 = oeLxsjOZKjB.JqKmsn4Fmp7(object_2, "Storeys");
				int num = (int)oeLxsjOZKjB.JqKmsn4Fmp7(object_3, "Count");
				for (int i = 1; i <= num; i++)
				{
					object object_4 = oeLxsjOZKjB.m11msHmsXiX(object_3, "Get", new object[1] { i });
					string key = (string)oeLxsjOZKjB.JqKmsn4Fmp7(object_4, "Name");
					double value = (double)oeLxsjOZKjB.JqKmsn4Fmp7(object_4, "Level");
					dictionary[key] = value;
				}
			}
			catch
			{
			}
			double num2 = double.MinValue;
			if (string_0 != "Base" && dictionary.ContainsKey(string_0))
			{
				num2 = dictionary[string_0];
			}
			object object_5 = oeLxsjOZKjB.JqKmsn4Fmp7(object_2, "Bars");
			object object_6 = oeLxsjOZKjB.JqKmsn4Fmp7(object_2, "Selections");
			object object_7 = oeLxsjOZKjB.m11msHmsXiX(object_6, "Create", new object[1] { 1 });
			oeLxsjOZKjB.m11msHmsXiX(object_7, "FromText", new object[1] { "all" });
			int num3 = (int)oeLxsjOZKjB.JqKmsn4Fmp7(object_7, "Count");
			List<object> list = new List<object>();
			double num4 = double.MaxValue;
			for (int j = 1; j <= num3; j++)
			{
				int num5 = (int)oeLxsjOZKjB.m11msHmsXiX(object_7, "Get", new object[1] { j });
				object obj2 = oeLxsjOZKjB.m11msHmsXiX(object_5, "Get", new object[1] { num5 });
				if (obj2 == null)
				{
					continue;
				}
				int num6 = (int)oeLxsjOZKjB.JqKmsn4Fmp7(obj2, "Number");
				int num7 = (int)oeLxsjOZKjB.JqKmsn4Fmp7(obj2, "StartNode");
				int num8 = (int)oeLxsjOZKjB.JqKmsn4Fmp7(obj2, "EndNode");
				object object_8 = oeLxsjOZKjB.JqKmsn4Fmp7(object_2, "Nodes");
				object obj3 = oeLxsjOZKjB.m11msHmsXiX(object_8, "Get", new object[1] { num7 });
				object obj4 = oeLxsjOZKjB.m11msHmsXiX(object_8, "Get", new object[1] { num8 });
				if (obj3 == null || obj4 == null)
				{
					continue;
				}
				double num9 = (double)oeLxsjOZKjB.JqKmsn4Fmp7(obj3, "X");
				double num10 = (double)oeLxsjOZKjB.JqKmsn4Fmp7(obj3, "Y");
				double num11 = (double)oeLxsjOZKjB.JqKmsn4Fmp7(obj3, "Z");
				double num12 = (double)oeLxsjOZKjB.JqKmsn4Fmp7(obj4, "X");
				double num13 = (double)oeLxsjOZKjB.JqKmsn4Fmp7(obj4, "Y");
				double num14 = (double)oeLxsjOZKjB.JqKmsn4Fmp7(obj4, "Z");
				double num15 = Math.Abs(num9 - num12);
				double num16 = Math.Abs(num10 - num13);
				double num17 = Math.Abs(num11 - num14);
				if (!(num15 < 0.01) || !(num16 < 0.01) || !(num17 > 0.1))
				{
					continue;
				}
				double num18 = Math.Min(num11, num14);
				if (!(num18 >= num4))
				{
					num4 = num18;
				}
				double num19 = 0.3;
				double num20 = 0.3;
				try
				{
					object obj5 = oeLxsjOZKjB.m11msHmsXiX(obj2, "GetLabel", new object[1] { 3 });
					if (obj5 != null)
					{
						object obj6 = oeLxsjOZKjB.JqKmsn4Fmp7(obj5, "Data");
						if (obj6 != null)
						{
							num19 = (double)oeLxsjOZKjB.m11msHmsXiX(obj6, "GetValue", new object[1] { (short)13 });
							num20 = (double)oeLxsjOZKjB.m11msHmsXiX(obj6, "GetValue", new object[1] { (short)12 });
						}
					}
				}
				catch
				{
				}
				list.Add(new
				{
					Name = "C" + num6,
					X = num9,
					Y = num10,
					Width = num19 * 1000.0,
					Height = num20 * 1000.0,
					Angle = 0,
					BotZ = num18
				});
			}
			foreach (dynamic item in list)
			{
				double num21 = item.BotZ;
				bool flag = false;
				if (!(string_0 == "Base") || !(Math.Abs(num21 - num4) < 0.5))
				{
					if (string_0 != "Base" && Math.Abs(num21 - num2) < 1.0)
					{
						flag = true;
					}
				}
				else
				{
					flag = true;
				}
				if (flag)
				{
					columns.Add(new
					{
						Name = (object)item.Name,
						X = (object)item.X,
						Y = (object)item.Y,
						Width = (object)item.Width,
						Height = (object)item.Height,
						Angle = (object)item.Angle,
						Story = string_0
					});
				}
			}
			List<double> list2 = (from x in columns.Select((dynamic c) => Math.Round((double)c.X, 3)).Distinct()
				orderby x
				select x).ToList();
			for (int num22 = 0; num22 < list2.Count; num22++)
			{
				gridX.Add(new
				{
					Name = "X" + (num22 + 1),
					Value = list2[num22]
				});
			}
			List<double> list3 = (from y in columns.Select((dynamic c) => Math.Round((double)c.Y, 3)).Distinct()
				orderby y
				select y).ToList();
			for (int num23 = 0; num23 < list3.Count; num23++)
			{
				gridY.Add(new
				{
					Name = "Y" + (num23 + 1),
					Value = list3[num23]
				});
			}
		}
		catch (Exception ex)
		{
			Trace.WriteLine("Lỗi GetData Robot: " + ex.Message);
		}
	}

	public int w8uxsignL6Q(string string_0, List<StripFootingOnCanvas> list_0, double double_0, string string_1, double double_1, double double_2, double double_3, double double_4 = 0.0)
	{
		if (oeLxsjOZKjB == null || !oeLxsjOZKjB.IsConnected)
		{
			throw new Exception("Không có kết nối Robot.");
		}
		int num = 0;
		try
		{
			object object_ = oeLxsjOZKjB.JqKmsn4Fmp7(oeLxsjOZKjB.RobotApplication, "Project");
			object object_2 = oeLxsjOZKjB.JqKmsn4Fmp7(object_, "Structure");
			object object_3 = oeLxsjOZKjB.JqKmsn4Fmp7(object_2, "Labels");
			object obj = oeLxsjOZKjB.JqKmsn4Fmp7(object_2, "Objects");
			object obj2 = oeLxsjOZKjB.JqKmsn4Fmp7(object_2, "Bars");
			string text = $"GM_{double_2:F0}x{double_3:F0}";
			fpxxs9hcw4T(object_3, text, string_1, double_2, double_3);
			string text2 = $"MB_{double_0:F0}";
			gvlxsxy3ph1(object_3, text2, string_1, double_0, double_1);
			double num2 = 0.0;
			object object_4 = oeLxsjOZKjB.JqKmsn4Fmp7(object_2, "Selections");
			object object_5 = oeLxsjOZKjB.m11msHmsXiX(object_4, "Create", new object[1] { 1 });
			oeLxsjOZKjB.m11msHmsXiX(object_5, "FromText", new object[1] { "all" });
			int num3 = (int)oeLxsjOZKjB.JqKmsn4Fmp7(object_5, "Count");
			double num4 = double.MaxValue;
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			for (int i = 1; i <= num3; i++)
			{
				int num5 = (int)oeLxsjOZKjB.m11msHmsXiX(object_5, "Get", new object[1] { i });
				object obj3 = oeLxsjOZKjB.m11msHmsXiX(obj2, "Get", new object[1] { num5 });
				if (obj3 == null)
				{
					continue;
				}
				int num6 = (int)oeLxsjOZKjB.JqKmsn4Fmp7(obj3, "StartNode");
				int num7 = (int)oeLxsjOZKjB.JqKmsn4Fmp7(obj3, "EndNode");
				object object_6 = oeLxsjOZKjB.JqKmsn4Fmp7(object_2, "Nodes");
				object obj4 = oeLxsjOZKjB.m11msHmsXiX(object_6, "Get", new object[1] { num6 });
				object obj5 = oeLxsjOZKjB.m11msHmsXiX(object_6, "Get", new object[1] { num7 });
				if (obj4 == null || obj5 == null)
				{
					continue;
				}
				double num8 = (double)oeLxsjOZKjB.JqKmsn4Fmp7(obj4, "X");
				double num9 = (double)oeLxsjOZKjB.JqKmsn4Fmp7(obj5, "X");
				double num10 = (double)oeLxsjOZKjB.JqKmsn4Fmp7(obj4, "Y");
				double num11 = (double)oeLxsjOZKjB.JqKmsn4Fmp7(obj5, "Y");
				if (Math.Abs(num8 - num9) < 0.01 && Math.Abs(num10 - num11) < 0.01)
				{
					double num12 = (double)oeLxsjOZKjB.JqKmsn4Fmp7(obj4, "Z");
					double num13 = (double)oeLxsjOZKjB.JqKmsn4Fmp7(obj5, "Z");
					double num14 = Math.Min(num12, num13);
					if (!(num14 >= num4))
					{
						num4 = num14;
					}
					string key = $"{Math.Round(num8, 3)}_{Math.Round(num10, 3)}_{Math.Round(num12, 3)}";
					dictionary[key] = num6;
					string key2 = $"{Math.Round(num9, 3)}_{Math.Round(num11, 3)}_{Math.Round(num13, 3)}";
					dictionary[key2] = num7;
				}
			}
			if (string_0 == "Base" || string.IsNullOrEmpty(string_0))
			{
				num2 = ((num4 == double.MaxValue) ? 0.0 : num4);
			}
			else
			{
				try
				{
					object object_7 = oeLxsjOZKjB.JqKmsn4Fmp7(object_2, "Stories");
					object obj6 = oeLxsjOZKjB.m11msHmsXiX(object_7, "Get", new object[1] { string_0 });
					if (obj6 != null)
					{
						num2 = (double)oeLxsjOZKjB.JqKmsn4Fmp7(obj6, "Level");
					}
				}
				catch
				{
					num2 = ((num4 == double.MaxValue) ? 0.0 : num4);
				}
			}
			num2 += double_4 / 1000.0;
			object object_8 = oeLxsjOZKjB.JqKmsn4Fmp7(oeLxsjOZKjB.RobotApplication, "CmpntFactory");
			foreach (StripFootingOnCanvas item in list_0)
			{
				foreach (List<StripCoordinate> slabProfile in item.SlabProfiles)
				{
					if (slabProfile == null || slabProfile.Count <= 2)
					{
						continue;
					}
					object obj8 = oeLxsjOZKjB.m11msHmsXiX(object_8, "Create", new object[1] { 41 });
					oeLxsjOZKjB.m11msHmsXiX(obj8, "SetSize", new object[1] { slabProfile.Count });
					int num15 = 1;
					foreach (StripCoordinate item2 in slabProfile)
					{
						oeLxsjOZKjB.m11msHmsXiX(obj8, "Set", new object[4]
						{
							num15++,
							item2.X,
							item2.Y,
							num2
						});
					}
					int num16 = Mtbxse9qCau(obj);
					oeLxsjOZKjB.m11msHmsXiX(obj, "CreateContour", new object[2] { num16, obj8 });
					object object_9 = oeLxsjOZKjB.m11msHmsXiX(obj, "Get", new object[1] { num16 });
					object object_10 = oeLxsjOZKjB.JqKmsn4Fmp7(object_9, "Main");
					oeLxsjOZKjB.H6UmssOJ9vK(object_9, "StructuralType", 4);
					object obj9 = oeLxsjOZKjB.JqKmsn4Fmp7(object_10, "Attribs");
					if (obj9 != null)
					{
						oeLxsjOZKjB.H6UmssOJ9vK(obj9, "Meshed", 1);
					}
					oeLxsjOZKjB.m11msHmsXiX(object_9, "Initialize", null);
					oeLxsjOZKjB.m11msHmsXiX(object_9, "Update", null);
					oeLxsjOZKjB.m11msHmsXiX(object_9, "SetLabel", new object[2] { 11, text2 });
					oeLxsjOZKjB.m11msHmsXiX(object_9, "Update", null);
					object obj10 = oeLxsjOZKjB.JqKmsn4Fmp7(object_9, "Mesh");
					if (obj10 != null)
					{
						oeLxsjOZKjB.m11msHmsXiX(obj10, "Generate", null);
						oeLxsjOZKjB.m11msHmsXiX(object_9, "Update", null);
					}
				}
				if (item.FrameLine != null && item.FrameLine.Count >= 2)
				{
					object obj11 = oeLxsjOZKjB.JqKmsn4Fmp7(object_2, "Nodes");
					double x = item.FrameLine[0].X;
					double y = item.FrameLine[0].Y;
					string key3 = $"{Math.Round(x, 3)}_{Math.Round(y, 3)}";
					int num17;
					if (!dictionary.ContainsKey(key3))
					{
						num17 = StYxslov9Np(obj11);
						oeLxsjOZKjB.m11msHmsXiX(obj11, "Create", new object[4] { num17, x, y, num2 });
						dictionary[key3] = num17;
					}
					else
					{
						num17 = dictionary[key3];
					}
					double x2 = item.FrameLine[1].X;
					double y2 = item.FrameLine[1].Y;
					string key4 = $"{Math.Round(x2, 3)}_{Math.Round(y2, 3)}";
					int num18;
					if (!dictionary.ContainsKey(key4))
					{
						num18 = StYxslov9Np(obj11);
						oeLxsjOZKjB.m11msHmsXiX(obj11, "Create", new object[4] { num18, x2, y2, num2 });
						dictionary[key4] = num18;
					}
					else
					{
						num18 = dictionary[key4];
					}
					if (num17 != num18)
					{
						int num19 = piDxsM9Mnfx(obj2);
						oeLxsjOZKjB.m11msHmsXiX(obj2, "Create", new object[3] { num19, num17, num18 });
						object object_11 = oeLxsjOZKjB.m11msHmsXiX(obj2, "Get", new object[1] { num19 });
						oeLxsjOZKjB.m11msHmsXiX(object_11, "SetLabel", new object[2] { 3, text });
						oeLxsjOZKjB.m11msHmsXiX(object_11, "Update", null);
						num++;
					}
				}
			}
		}
		catch (Exception ex)
		{
			Trace.WriteLine("Lỗi xuất Robot: " + ex.Message);
		}
		return num;
	}

	private int Mtbxse9qCau(object object_1)
	{
		try
		{
			return (int)oeLxsjOZKjB.JqKmsn4Fmp7(object_1, "FreeNumber");
		}
		catch
		{
			return 1;
		}
	}

	private int StYxslov9Np(object object_1)
	{
		try
		{
			return (int)oeLxsjOZKjB.JqKmsn4Fmp7(object_1, "FreeNumber");
		}
		catch
		{
			return 1;
		}
	}

	private int piDxsM9Mnfx(object object_1)
	{
		try
		{
			return (int)oeLxsjOZKjB.JqKmsn4Fmp7(object_1, "FreeNumber");
		}
		catch
		{
			return 1;
		}
	}

	private void fpxxs9hcw4T(object object_1, string string_0, string string_1, double double_0, double double_1)
	{
		try
		{
			object obj = oeLxsjOZKjB.m11msHmsXiX(object_1, "Create", new object[2] { 3, string_0 });
			object object_2 = oeLxsjOZKjB.JqKmsn4Fmp7(obj, "Data");
			double num = double_0 / 1000.0;
			double num2 = double_1 / 1000.0;
			oeLxsjOZKjB.H6UmssOJ9vK(object_2, "Type", (short)0);
			oeLxsjOZKjB.H6UmssOJ9vK(object_2, "ShapeType", (short)(-3));
			object object_3 = oeLxsjOZKjB.JqKmsn4Fmp7(object_2, "Concrete");
			oeLxsjOZKjB.m11msHmsXiX(object_3, "SetValue", new object[2]
			{
				(short)0,
				num2
			});
			oeLxsjOZKjB.m11msHmsXiX(object_3, "SetValue", new object[2]
			{
				(short)1,
				num
			});
			oeLxsjOZKjB.H6UmssOJ9vK(object_2, "MaterialName", string_1);
			oeLxsjOZKjB.m11msHmsXiX(object_2, "CalcNonstdGeometry", null);
			oeLxsjOZKjB.m11msHmsXiX(object_1, "Store", new object[1] { obj });
		}
		catch
		{
		}
	}

	private void gvlxsxy3ph1(object object_1, string string_0, string string_1, double double_0, double double_1)
	{
		try
		{
			object obj = oeLxsjOZKjB.m11msHmsXiX(object_1, "Create", new object[2] { 11, string_0 });
			object object_2 = oeLxsjOZKjB.JqKmsn4Fmp7(obj, "Data");
			double num = double_0 / 1000.0;
			object object_3 = oeLxsjOZKjB.JqKmsn4Fmp7(object_2, "Data");
			oeLxsjOZKjB.H6UmssOJ9vK(object_2, "ThicknessType", (short)0);
			oeLxsjOZKjB.H6UmssOJ9vK(object_2, "MaterialName", string_1);
			oeLxsjOZKjB.H6UmssOJ9vK(object_3, "Type", (short)0);
			oeLxsjOZKjB.H6UmssOJ9vK(object_3, "ThickConst", num);
			if (double_1 > 0.0)
			{
				double num2 = double_1 * 1000.0;
				oeLxsjOZKjB.H6UmssOJ9vK(object_2, "ElasticFoundation", num2);
			}
			oeLxsjOZKjB.m11msHmsXiX(object_1, "Store", new object[1] { obj });
		}
		catch
		{
		}
	}

	public int vNDxsm9MkKK()
	{
		return 0;
	}

	internal static bool vtVcAt6LaMlKPHFV4TUS()
	{
		return PRLMpP6LgQ5CBNRVwnd1 == null;
	}
}
