using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTCVN;

public class RobotColumnConnector
{
	private RobotApplicationConnector JE3mBEZuicG;

	internal static object vFFntN6b0ROtPuLtprMd;

	public bool IsConnected
	{
		get
		{
			if (JE3mBEZuicG == null)
			{
				return false;
			}
			return JE3mBEZuicG.IsConnected;
		}
	}

	public RobotColumnConnector(RobotApplicationConnector robotApplicationConnector_1)
	{
		JE3mBEZuicG = robotApplicationConnector_1;
	}

	public string eHPmBu50tRW()
	{
		if (IsConnected)
		{
			try
			{
				object object_ = JE3mBEZuicG.JqKmsn4Fmp7(JE3mBEZuicG.RobotApplication, "Project");
				return (string)JE3mBEZuicG.JqKmsn4Fmp7(object_, "Name");
			}
			catch
			{
				return null;
			}
		}
		return null;
	}

	public List<string> TcEmB1puBjf()
	{
		List<string> list = new List<string>();
		if (JE3mBEZuicG.IsConnected)
		{
			try
			{
				object object_ = JE3mBEZuicG.JqKmsn4Fmp7(JE3mBEZuicG.RobotApplication, "Project");
				object object_2 = JE3mBEZuicG.JqKmsn4Fmp7(object_, "Structure");
				object object_3 = JE3mBEZuicG.JqKmsn4Fmp7(object_2, "Cases");
				object object_4 = JE3mBEZuicG.m11msHmsXiX(object_3, "GetAll", null);
				int num = (int)JE3mBEZuicG.JqKmsn4Fmp7(object_4, "Count");
				for (int i = 1; i <= num; i++)
				{
					object object_5 = JE3mBEZuicG.m11msHmsXiX(object_4, "Get", new object[1] { i });
					int value = (int)JE3mBEZuicG.JqKmsn4Fmp7(object_5, "Number");
					string value2 = (string)JE3mBEZuicG.JqKmsn4Fmp7(object_5, "Name");
					list.Add($"{value} - {value2}");
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.Message);
			}
			return list;
		}
		return list;
	}

	public List<string> MMNmB7Ipd3v()
	{
		List<string> list = new List<string>();
		if (JE3mBEZuicG.IsConnected)
		{
			try
			{
				object object_ = JE3mBEZuicG.JqKmsn4Fmp7(JE3mBEZuicG.RobotApplication, "Project");
				object object_2 = JE3mBEZuicG.JqKmsn4Fmp7(object_, "Structure");
				object object_3 = JE3mBEZuicG.JqKmsn4Fmp7(object_2, "Storeys");
				int num = (int)JE3mBEZuicG.JqKmsn4Fmp7(object_3, "Count");
				for (int i = 1; i <= num; i++)
				{
					object object_4 = JE3mBEZuicG.m11msHmsXiX(object_3, "Get", new object[1] { i });
					string item = (string)JE3mBEZuicG.JqKmsn4Fmp7(object_4, "Name");
					list.Add(item);
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.Message);
			}
			return list;
		}
		return list;
	}

	public List<RobotColumnForce> ScdmBOmWwNe(string string_0, List<string> list_0, bool bool_0 = true, bool bool_1 = false)
	{
		List<RobotColumnForce> list = new List<RobotColumnForce>();
		if (JE3mBEZuicG.IsConnected)
		{
			try
			{
				List<int> list2 = new List<int>();
				if (list_0 != null)
				{
					foreach (string item2 in list_0)
					{
						int num = C5SmBqZf80O(item2);
						if (num > 0)
						{
							list2.Add(num);
						}
					}
				}
				object object_ = JE3mBEZuicG.JqKmsn4Fmp7(JE3mBEZuicG.RobotApplication, "Project");
				object object_2 = JE3mBEZuicG.JqKmsn4Fmp7(object_, "Structure");
				object object_3 = JE3mBEZuicG.JqKmsn4Fmp7(object_2, "Bars");
				string text = "";
				if (bool_1)
				{
					object object_4 = JE3mBEZuicG.JqKmsn4Fmp7(object_2, "Selections");
					object object_5 = JE3mBEZuicG.m11msHmsXiX(object_4, "Get", new object[1] { 1 });
					text = (string)JE3mBEZuicG.m11msHmsXiX(object_5, "ToText", null);
				}
				Dictionary<int, string> dictionary = new Dictionary<int, string>();
				Dictionary<string, double> dictionary2 = new Dictionary<string, double>();
				try
				{
					object object_6 = JE3mBEZuicG.JqKmsn4Fmp7(object_2, "Storeys");
					int num2 = (int)JE3mBEZuicG.JqKmsn4Fmp7(object_6, "Count");
					object object_7 = JE3mBEZuicG.JqKmsn4Fmp7(object_2, "Selections");
					for (int i = 1; i <= num2; i++)
					{
						object object_8 = JE3mBEZuicG.m11msHmsXiX(object_6, "Get", new object[1] { i });
						string text2 = (string)JE3mBEZuicG.JqKmsn4Fmp7(object_8, "Name");
						try
						{
							dictionary2[text2] = (double)JE3mBEZuicG.JqKmsn4Fmp7(object_8, "Level");
						}
						catch
						{
							try
							{
								dictionary2[text2] = (double)JE3mBEZuicG.JqKmsn4Fmp7(object_8, "Elevation");
							}
							catch
							{
							}
						}
						string text3 = "";
						try
						{
							object obj3 = JE3mBEZuicG.JqKmsn4Fmp7(object_8, "Objects");
							if (obj3 != null)
							{
								if (!(obj3 is string text4))
								{
									try
									{
										text3 = (string)JE3mBEZuicG.m11msHmsXiX(obj3, "ToText", null);
									}
									catch
									{
										text3 = obj3.ToString();
									}
								}
								else
								{
									text3 = text4;
								}
							}
						}
						catch
						{
						}
						if (!string.IsNullOrEmpty(text3))
						{
							object obj6 = JE3mBEZuicG.m11msHmsXiX(object_7, "Create", new object[1] { 1 });
							JE3mBEZuicG.m11msHmsXiX(obj6, "FromText", new object[1] { text3 });
							object object_9 = JE3mBEZuicG.m11msHmsXiX(object_3, "GetMany", new object[1] { obj6 });
							int num3 = (int)JE3mBEZuicG.JqKmsn4Fmp7(object_9, "Count");
							for (int j = 1; j <= num3; j++)
							{
								object object_10 = JE3mBEZuicG.m11msHmsXiX(object_9, "Get", new object[1] { j });
								int key = (int)JE3mBEZuicG.JqKmsn4Fmp7(object_10, "Number");
								dictionary[key] = text2;
							}
						}
					}
				}
				catch
				{
				}
				object object_11;
				if (!bool_1)
				{
					object_11 = JE3mBEZuicG.m11msHmsXiX(object_3, "GetAll", null);
				}
				else
				{
					object object_12 = JE3mBEZuicG.JqKmsn4Fmp7(object_2, "Selections");
					object obj8 = JE3mBEZuicG.m11msHmsXiX(object_12, "Create", new object[1] { 1 });
					JE3mBEZuicG.m11msHmsXiX(obj8, "FromText", new object[1] { text });
					object_11 = JE3mBEZuicG.m11msHmsXiX(object_3, "GetMany", new object[1] { obj8 });
				}
				object object_13 = JE3mBEZuicG.JqKmsn4Fmp7(object_2, "Results");
				object object_14 = JE3mBEZuicG.JqKmsn4Fmp7(object_13, "Bars");
				object obj9 = JE3mBEZuicG.JqKmsn4Fmp7(object_14, "Forces");
				object object_15 = JE3mBEZuicG.JqKmsn4Fmp7(object_2, "Nodes");
				int num4 = (int)JE3mBEZuicG.JqKmsn4Fmp7(object_11, "Count");
				for (int k = 1; k <= num4; k++)
				{
					object object_16 = JE3mBEZuicG.m11msHmsXiX(object_11, "Get", new object[1] { k });
					int num5 = (int)JE3mBEZuicG.JqKmsn4Fmp7(object_16, "Number");
					double num6 = (double)JE3mBEZuicG.JqKmsn4Fmp7(object_16, "Length");
					string text5 = (string)JE3mBEZuicG.JqKmsn4Fmp7(object_16, "Name");
					double num7 = 0.0;
					double num8 = 0.0;
					double num9 = 0.0;
					double num10 = 0.0;
					double num11 = 0.0;
					double num12 = 0.0;
					bool flag = false;
					try
					{
						int num13 = (int)JE3mBEZuicG.JqKmsn4Fmp7(object_16, "StartNode");
						int num14 = (int)JE3mBEZuicG.JqKmsn4Fmp7(object_16, "EndNode");
						object obj10 = JE3mBEZuicG.m11msHmsXiX(object_15, "Get", new object[1] { num13 });
						object obj11 = JE3mBEZuicG.m11msHmsXiX(object_15, "Get", new object[1] { num14 });
						if (obj10 != null && obj11 != null)
						{
							num7 = (double)JE3mBEZuicG.JqKmsn4Fmp7(obj10, "X");
							num8 = (double)JE3mBEZuicG.JqKmsn4Fmp7(obj10, "Y");
							num9 = (double)JE3mBEZuicG.JqKmsn4Fmp7(obj10, "Z");
							num10 = (double)JE3mBEZuicG.JqKmsn4Fmp7(obj11, "X");
							num11 = (double)JE3mBEZuicG.JqKmsn4Fmp7(obj11, "Y");
							num12 = (double)JE3mBEZuicG.JqKmsn4Fmp7(obj11, "Z");
							if (Math.Abs(num7 - num10) < 0.01 && Math.Abs(num8 - num11) < 0.01 && Math.Abs(num9 - num12) > 0.1)
							{
								flag = true;
							}
						}
					}
					catch
					{
					}
					if (!flag && (string.IsNullOrEmpty(text5) || (!text5.ToLower().Contains("column") && !text5.ToLower().Contains("cột"))))
					{
						continue;
					}
					string text6 = ((!dictionary.ContainsKey(num5)) ? "NA" : dictionary[num5]);
					if (text6 == "NA" && dictionary2.Any())
					{
						string text7 = "NA";
						double num15 = double.MaxValue;
						foreach (KeyValuePair<string, double> item3 in dictionary2)
						{
							double num16 = Math.Abs(item3.Value - num9);
							if (num16 < num15)
							{
								num15 = num16;
								text7 = item3.Key;
							}
						}
						text6 = text7;
					}
					if (!string.IsNullOrEmpty(string_0) && string_0 != "Tất cả" && text6 != string_0 && !bool_1)
					{
						continue;
					}
					double num17 = 0.0;
					double num18 = 0.0;
					try
					{
						object obj13 = JE3mBEZuicG.m11msHmsXiX(object_16, "GetLabel", new object[1] { 3 });
						if (obj13 != null)
						{
							object obj14 = JE3mBEZuicG.m11msHmsXiX(obj13, "Data", null);
							if (obj14 != null)
							{
								try
								{
									double num19 = (double)JE3mBEZuicG.m11msHmsXiX(obj14, "GetValue", new object[1] { (short)12 });
									double num20 = (double)JE3mBEZuicG.m11msHmsXiX(obj14, "GetValue", new object[1] { (short)13 });
									if (!(num20 <= 0.0))
									{
										num17 = Math.Round(num20 * 1000.0, 0);
									}
									if (num19 > 0.0)
									{
										num18 = Math.Round(num19 * 1000.0, 0);
									}
								}
								catch
								{
								}
							}
							if (!(num17 > 0.0) || num18 <= 0.0)
							{
								string text8 = (string)JE3mBEZuicG.JqKmsn4Fmp7(obj13, "Name");
								if (!string.IsNullOrEmpty(text8))
								{
									string[] array = text8.ToLower().Split(new char[2] { 'x', '*' }, StringSplitOptions.RemoveEmptyEntries);
									if (array.Length >= 2)
									{
										string s = new string(array[0].Where((char c) => char.IsDigit(c) || c == '.').ToArray());
										string s2 = new string(array[1].Where((char c) => char.IsDigit(c) || c == '.').ToArray());
										if (double.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out var result) && double.TryParse(s2, NumberStyles.Any, CultureInfo.InvariantCulture, out var result2))
										{
											if (!(result >= 100.0))
											{
												result *= 10.0;
											}
											if (!(result2 >= 100.0))
											{
												result2 *= 10.0;
											}
											num17 = result;
											num18 = result2;
										}
									}
								}
							}
						}
					}
					catch
					{
					}
					if (!(num17 > 0.0))
					{
						num17 = 300.0;
					}
					if (!(num18 > 0.0))
					{
						num18 = 300.0;
					}
					double[] array2 = new double[2] { 0.0, 1.0 };
					if (list2.Count <= 0 || obj9 == null)
					{
						continue;
					}
					foreach (int rxyvgJpf71B in list2)
					{
						string combo = list_0.FirstOrDefault((string c) => C5SmBqZf80O(c) == rxyvgJpf71B) ?? rxyvgJpf71B.ToString();
						double[] array3 = array2;
						foreach (double num22 in array3)
						{
							object obj17 = JE3mBEZuicG.m11msHmsXiX(obj9, "Value", new object[3] { num5, rxyvgJpf71B, num22 });
							if (obj17 != null)
							{
								double p = (double)JE3mBEZuicG.JqKmsn4Fmp7(obj17, "FX") / 1000.0;
								double v = (double)JE3mBEZuicG.JqKmsn4Fmp7(obj17, "FY") / 1000.0;
								double v2 = (double)JE3mBEZuicG.JqKmsn4Fmp7(obj17, "FZ") / 1000.0;
								double m = (double)JE3mBEZuicG.JqKmsn4Fmp7(obj17, "MY") / 1000.0;
								double m2 = (double)JE3mBEZuicG.JqKmsn4Fmp7(obj17, "MZ") / 1000.0;
								RobotColumnForce item = new RobotColumnForce
								{
									Group = "",
									Story = text6,
									Label = text5,
									OriginalName = num5.ToString(),
									UniqueName = num5.ToString(),
									Combo = combo,
									Station = num22,
									P = p,
									V2 = v,
									V3 = v2,
									M2 = m,
									M3 = m2,
									Cx = num17,
									Cy = num18,
									Height = num6 * 1000.0,
									X = num7,
									Y = num8,
									ZBase = num9
								};
								list.Add(item);
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.Message);
			}
			if (bool_0)
			{
				try
				{
					List<List<RobotColumnForce>> list3 = new List<List<RobotColumnForce>>();
					double num23 = 0.05;
					foreach (RobotColumnForce item4 in list)
					{
						bool flag2 = false;
						foreach (List<RobotColumnForce> item5 in list3)
						{
							RobotColumnForce robotColumnForce = item5.First();
							if (Math.Abs(item4.X - robotColumnForce.X) <= num23 && !(Math.Abs(item4.Y - robotColumnForce.Y) > num23))
							{
								item5.Add(item4);
								flag2 = true;
								break;
							}
						}
						if (!flag2)
						{
							list3.Add(new List<RobotColumnForce> { item4 });
						}
					}
					List<List<RobotColumnForce>> list4 = (from g in list3
						orderby Math.Round(g.First().X, 1), Math.Round(g.First().Y, 1)
						select g).ToList();
					int num24 = 1;
					foreach (List<RobotColumnForce> item6 in list4)
					{
						string text9 = "C" + num24;
						RobotColumnForce robotColumnForce2 = item6.OrderBy((RobotColumnForce c) => c.ZBase).FirstOrDefault();
						if (robotColumnForce2 != null && !string.IsNullOrEmpty(robotColumnForce2.Label) && robotColumnForce2.Label.StartsWith("C", StringComparison.OrdinalIgnoreCase) && robotColumnForce2.Label.Length <= 4)
						{
							text9 = robotColumnForce2.Label;
						}
						foreach (RobotColumnForce item7 in item6)
						{
							item7.Group = text9;
							item7.Label = text9;
							item7.UniqueName = $"{item7.Story}-{text9} ({item7.UniqueName})";
						}
						num24++;
					}
				}
				catch (Exception ex2)
				{
					Console.WriteLine("Error grouping columns: " + ex2.Message);
				}
			}
			return list;
		}
		return list;
	}

	private int C5SmBqZf80O(string string_0)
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

	public bool YiEmBgayAor(string string_0, string string_1)
	{
		if (!JE3mBEZuicG.IsConnected)
		{
			return false;
		}
		try
		{
			if (int.TryParse(string_0, out var result))
			{
				object object_ = JE3mBEZuicG.JqKmsn4Fmp7(JE3mBEZuicG.RobotApplication, "Project");
				object object_2 = JE3mBEZuicG.JqKmsn4Fmp7(object_, "Structure");
				object object_3 = JE3mBEZuicG.JqKmsn4Fmp7(object_2, "Bars");
				object obj = JE3mBEZuicG.m11msHmsXiX(object_3, "Get", new object[1] { result });
				if (obj != null)
				{
					obj.GetType().InvokeMember("Name", BindingFlags.SetProperty, null, obj, new object[1] { string_1 });
					return true;
				}
			}
		}
		catch
		{
		}
		return false;
	}

	public void RefreshView()
	{
	}

	public void RO5mBaB2F1y(out List<double> list_0, out List<string> list_1, out List<double> list_2, out List<string> list_3)
	{
		list_0 = new List<double>();
		list_1 = new List<string>();
		list_2 = new List<double>();
		list_3 = new List<string>();
		if (!JE3mBEZuicG.IsConnected)
		{
			return;
		}
		try
		{
			object robotApplication = JE3mBEZuicG.RobotApplication;
			object object_ = JE3mBEZuicG.JqKmsn4Fmp7(robotApplication, "Project");
			object object_2 = JE3mBEZuicG.JqKmsn4Fmp7(object_, "AxisMngr");
			object obj = JE3mBEZuicG.m11msHmsXiX(object_2, "Get", new object[1] { 1 });
			if (obj != null)
			{
				object object_3 = JE3mBEZuicG.JqKmsn4Fmp7(obj, "X");
				object object_4 = JE3mBEZuicG.JqKmsn4Fmp7(obj, "Y");
				E4emBKn0dj5(object_3, list_0, list_1);
				E4emBKn0dj5(object_4, list_2, list_3);
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine("Lỗi đọc Axis: " + ex.Message);
		}
	}

	private void E4emBKn0dj5(object object_1, List<double> list_0, List<string> list_1)
	{
		if (object_1 == null)
		{
			return;
		}
		try
		{
			int num = Convert.ToInt32(JE3mBEZuicG.JqKmsn4Fmp7(object_1, "AxisCount"));
			for (int i = 1; i <= num; i++)
			{
				object[] array = new object[4] { i, "", 0.0, false };
				ParameterModifier[] array2 = new ParameterModifier[1]
				{
					new ParameterModifier(4)
				};
				array2[0][1] = true;
				array2[0][2] = true;
				if (!(bool)JE3mBEZuicG.fmymsUNgwSW(object_1, "GetAxis", array, array2))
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
				string item = (string)obj2;
				double FO4vgPNjuY9 = Convert.ToDouble(array[2]);
				if (!list_0.Any((double p) => Math.Abs(p - FO4vgPNjuY9) < 0.001))
				{
					list_0.Add(FO4vgPNjuY9);
					list_1.Add(item);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	internal static bool Qbw8RO6b2kNhbTUsWoZb()
	{
		return vFFntN6b0ROtPuLtprMd == null;
	}
}
