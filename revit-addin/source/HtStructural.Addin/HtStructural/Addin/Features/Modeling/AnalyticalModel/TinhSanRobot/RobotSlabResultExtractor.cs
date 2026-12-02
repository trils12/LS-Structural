using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhSanRobot;

internal class RobotSlabResultExtractor
{
	private RobotApplicationConnector wUq9v8BxBJ5;

	internal static object BQJt11QdQJsxiJJigIdP;

	public RobotSlabResultExtractor(RobotApplicationConnector robotApplicationConnector_1)
	{
		wUq9v8BxBJ5 = robotApplicationConnector_1;
	}

	private int gNb9vy13mP8(string string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return -1;
		}
		string[] array = string_0.Split('-');
		if (array.Length != 0 && int.TryParse(array[0].Trim(), out var result))
		{
			return result;
		}
		return -1;
	}

	public List<RobotSlabPanelResult> hce9vS7ji27(string string_0, List<string> list_0, RobotSlabMaterialConfig robotSlabMaterialConfig_0, RobotSlabDetailingConfig robotSlabDetailingConfig_0)
	{
		//IL_06c9: Unknown result type (might be due to invalid IL or missing references)
		List<RobotSlabPanelResult> list = new List<RobotSlabPanelResult>();
		if (wUq9v8BxBJ5.IsConnected)
		{
			List<int> list2 = new List<int>();
			if (list_0 != null)
			{
				foreach (string item in list_0)
				{
					int num = gNb9vy13mP8(item);
					if (num > 0)
					{
						list2.Add(num);
					}
				}
			}
			if (list2.Count != 0)
			{
				try
				{
					object object_ = wUq9v8BxBJ5.JqKmsn4Fmp7(wUq9v8BxBJ5.RobotApplication, "Project");
					object object_2 = wUq9v8BxBJ5.JqKmsn4Fmp7(object_, "Structure");
					object object_3 = wUq9v8BxBJ5.JqKmsn4Fmp7(object_2, "Selections");
					object object_4 = wUq9v8BxBJ5.m11msHmsXiX(object_3, "Get", new object[1] { 4 });
					if (string_0 != "Cấu kiện đang chọn")
					{
						wUq9v8BxBJ5.m11msHmsXiX(object_4, "FromText", new object[1] { "all" });
					}
					int num2 = (int)wUq9v8BxBJ5.JqKmsn4Fmp7(object_4, "Count");
					object object_5 = wUq9v8BxBJ5.JqKmsn4Fmp7(object_2, "Results");
					object object_6 = wUq9v8BxBJ5.JqKmsn4Fmp7(object_5, "FiniteElems");
					object object_7 = wUq9v8BxBJ5.JqKmsn4Fmp7(object_2, "Nodes");
					object object_8 = wUq9v8BxBJ5.JqKmsn4Fmp7(object_2, "Storeys");
					object object_9 = wUq9v8BxBJ5.JqKmsn4Fmp7(object_2, "FiniteElems");
					object object_10 = wUq9v8BxBJ5.JqKmsn4Fmp7(object_2, "Objects");
					Dictionary<string, double> dictionary = new Dictionary<string, double>();
					try
					{
						int num3 = (int)wUq9v8BxBJ5.JqKmsn4Fmp7(object_8, "Count");
						for (int i = 1; i <= num3; i++)
						{
							object object_11 = wUq9v8BxBJ5.m11msHmsXiX(object_8, "Get", new object[1] { i });
							string key = (string)wUq9v8BxBJ5.JqKmsn4Fmp7(object_11, "Name");
							try
							{
								double num4 = (double)wUq9v8BxBJ5.JqKmsn4Fmp7(object_11, "Level");
								double num5 = (double)wUq9v8BxBJ5.JqKmsn4Fmp7(object_11, "Height");
								dictionary[key] = num4 + num5;
							}
							catch
							{
							}
						}
					}
					catch
					{
					}
					Dictionary<int, string> dictionary2 = new Dictionary<int, string>();
					try
					{
						int num6 = (int)wUq9v8BxBJ5.JqKmsn4Fmp7(object_8, "Count");
						for (int j = 1; j <= num6; j++)
						{
							object object_12 = wUq9v8BxBJ5.m11msHmsXiX(object_8, "Get", new object[1] { j });
							string value = (string)wUq9v8BxBJ5.JqKmsn4Fmp7(object_12, "Name");
							try
							{
								string text = (string)wUq9v8BxBJ5.JqKmsn4Fmp7(object_12, "Objects");
								if (!string.IsNullOrEmpty(text))
								{
									object object_13 = wUq9v8BxBJ5.m11msHmsXiX(object_3, "Create", new object[1] { 4 });
									wUq9v8BxBJ5.m11msHmsXiX(object_13, "FromText", new object[1] { text });
									int num7 = (int)wUq9v8BxBJ5.JqKmsn4Fmp7(object_13, "Count");
									for (int k = 1; k <= num7; k++)
									{
										int key2 = (int)wUq9v8BxBJ5.m11msHmsXiX(object_13, "Get", new object[1] { k });
										dictionary2[key2] = value;
									}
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
					Dictionary<int, List<int>> dictionary3 = new Dictionary<int, List<int>>();
					try
					{
						object object_14 = wUq9v8BxBJ5.m11msHmsXiX(object_3, "Get", new object[1] { 5 });
						wUq9v8BxBJ5.m11msHmsXiX(object_14, "FromText", new object[1] { "all" });
						int num8 = (int)wUq9v8BxBJ5.JqKmsn4Fmp7(object_14, "Count");
						for (int l = 1; l <= num8; l++)
						{
							int num9 = (int)wUq9v8BxBJ5.m11msHmsXiX(object_14, "Get", new object[1] { l });
							object obj5 = wUq9v8BxBJ5.m11msHmsXiX(object_9, "Get", new object[1] { num9 });
							if (obj5 == null)
							{
								continue;
							}
							try
							{
								int key3 = (int)wUq9v8BxBJ5.JqKmsn4Fmp7(obj5, "ObjectNumber");
								if (!dictionary3.ContainsKey(key3))
								{
									dictionary3[key3] = new List<int>();
								}
								dictionary3[key3].Add(num9);
							}
							catch
							{
							}
							finally
							{
								Marshal.ReleaseComObject(obj5);
							}
						}
					}
					catch
					{
					}
					new RobotSlabRebarCalculator();
					object object_15 = wUq9v8BxBJ5.JqKmsn4Fmp7(wUq9v8BxBJ5.RobotApplication, "CmpntFactory");
					object obj8 = null;
					try
					{
						obj8 = wUq9v8BxBJ5.m11msHmsXiX(object_15, "Create", new object[1] { 39 });
					}
					catch
					{
					}
					for (int m = 1; m <= num2; m++)
					{
						int num10 = (int)wUq9v8BxBJ5.m11msHmsXiX(object_4, "Get", new object[1] { m });
						object object_16 = wUq9v8BxBJ5.m11msHmsXiX(object_10, "Get", new object[1] { num10 });
						int num11 = (int)wUq9v8BxBJ5.JqKmsn4Fmp7(object_16, "Number");
						double thickness = 200.0;
						try
						{
							object obj10 = wUq9v8BxBJ5.m11msHmsXiX(object_16, "GetLabel", new object[1] { 11 });
							if (obj10 != null)
							{
								object obj11 = wUq9v8BxBJ5.JqKmsn4Fmp7(obj10, "Data");
								if (obj11 != null)
								{
									object obj12 = wUq9v8BxBJ5.JqKmsn4Fmp7(obj11, "Data");
									if (obj12 != null)
									{
										thickness = Math.Round((double)wUq9v8BxBJ5.JqKmsn4Fmp7(obj12, "ThickConst") * 1000.0, 1);
									}
								}
							}
						}
						catch
						{
						}
						string text2 = "NA";
						bool flag;
						if (flag = dictionary2.ContainsKey(num11))
						{
							text2 = dictionary2[num11];
							if (string_0 != "Tất cả" && string_0 != "Cấu kiện đang chọn" && text2 != string_0)
							{
								continue;
							}
						}
						RobotSlabPanelResult robotSlabPanelResult = new RobotSlabPanelResult
						{
							PanelId = num11,
							PanelName = $"Sàn {num11}",
							StoryName = text2,
							Thickness = thickness,
							LoadCase = "Bao"
						};
						try
						{
							object object_17 = wUq9v8BxBJ5.JqKmsn4Fmp7(object_16, "Main");
							object object_18 = wUq9v8BxBJ5.JqKmsn4Fmp7(object_17, "Geometry");
							object object_19 = wUq9v8BxBJ5.JqKmsn4Fmp7(object_18, "Segments");
							int num12 = (int)wUq9v8BxBJ5.JqKmsn4Fmp7(object_19, "Count");
							for (int n = 1; n <= num12; n++)
							{
								object object_20 = wUq9v8BxBJ5.m11msHmsXiX(object_19, "Get", new object[1] { n });
								object object_21 = wUq9v8BxBJ5.JqKmsn4Fmp7(object_20, "P1");
								double num13 = (double)wUq9v8BxBJ5.JqKmsn4Fmp7(object_21, "X");
								double num14 = (double)wUq9v8BxBJ5.JqKmsn4Fmp7(object_21, "Y");
								robotSlabPanelResult.BoundaryPoints.Add(new Point(num13, num14));
							}
						}
						catch
						{
						}
						if (dictionary3.ContainsKey(num11))
						{
							foreach (int item2 in dictionary3[num11])
							{
								object obj15 = wUq9v8BxBJ5.m11msHmsXiX(object_9, "Get", new object[1] { item2 });
								if (obj15 == null)
								{
									continue;
								}
								List<int> list3 = new List<int>();
								try
								{
									object obj16 = wUq9v8BxBJ5.JqKmsn4Fmp7(obj15, "Nodes");
									int num15 = (int)wUq9v8BxBJ5.JqKmsn4Fmp7(obj16, "Count");
									for (int num16 = 1; num16 <= num15; num16++)
									{
										int num17 = (int)wUq9v8BxBJ5.m11msHmsXiX(obj16, "Get", new object[1] { num16 });
										if (num17 > 0)
										{
											list3.Add(num17);
										}
									}
									Marshal.ReleaseComObject(obj16);
								}
								catch
								{
								}
								Marshal.ReleaseComObject(obj15);
								foreach (int item3 in list3)
								{
									if (item3 <= 0)
									{
										continue;
									}
									object obj18 = wUq9v8BxBJ5.m11msHmsXiX(object_7, "Get", new object[1] { item3 });
									if (obj18 == null)
									{
										continue;
									}
									double x = Convert.ToDouble(wUq9v8BxBJ5.JqKmsn4Fmp7(obj18, "X"));
									double y = Convert.ToDouble(wUq9v8BxBJ5.JqKmsn4Fmp7(obj18, "Y"));
									double z = Convert.ToDouble(wUq9v8BxBJ5.JqKmsn4Fmp7(obj18, "Z"));
									Marshal.ReleaseComObject(obj18);
									foreach (int item4 in list2)
									{
										try
										{
											if (obj8 != null)
											{
												wUq9v8BxBJ5.H6UmssOJ9vK(obj8, "Element", item2);
												wUq9v8BxBJ5.H6UmssOJ9vK(obj8, "Node", item3);
												wUq9v8BxBJ5.H6UmssOJ9vK(obj8, "Case", item4);
												object obj19 = wUq9v8BxBJ5.m11msHmsXiX(object_6, "Detailed", new object[1] { obj8 });
												if (obj19 != null)
												{
													double mx = Convert.ToDouble(wUq9v8BxBJ5.JqKmsn4Fmp7(obj19, "MXX")) / 1000.0;
													double my = Convert.ToDouble(wUq9v8BxBJ5.JqKmsn4Fmp7(obj19, "MYY")) / 1000.0;
													double mxy = Convert.ToDouble(wUq9v8BxBJ5.JqKmsn4Fmp7(obj19, "MXY")) / 1000.0;
													Marshal.ReleaseComObject(obj19);
													robotSlabPanelResult.Nodes.Add(new RobotSlabNodeResult
													{
														NodeId = item3,
														X = x,
														Y = y,
														Z = z,
														Mx = mx,
														My = my,
														Mxy = mxy,
														ComboId = item4,
														FeId = item2
													});
												}
											}
										}
										catch
										{
										}
									}
								}
							}
						}
						if (robotSlabPanelResult.Nodes.Count <= 0)
						{
							continue;
						}
						if (!flag)
						{
							double HAyDcCJAyEG = robotSlabPanelResult.Nodes[0].Z;
							if (dictionary.Count > 0)
							{
								text2 = dictionary.OrderBy((KeyValuePair<string, double> kv) => Math.Abs(kv.Value - HAyDcCJAyEG)).First().Key;
							}
							if (string_0 != "Tất cả" && string_0 != "Cấu kiện đang chọn" && text2 != string_0)
							{
								continue;
							}
						}
						robotSlabPanelResult.StoryName = text2;
						list.Add(robotSlabPanelResult);
					}
					if (obj8 != null)
					{
						Marshal.ReleaseComObject(obj8);
					}
				}
				catch (Exception)
				{
				}
				return list;
			}
			return list;
		}
		return list;
	}

	public void byV9vWU1ZQi(string string_0, out List<double> list_0, out List<double> list_1, out List<RobotColumnGeometry> list_2, out List<RobotBeamGeometry> list_3)
	{
		list_0 = new List<double>();
		list_1 = new List<double>();
		list_2 = new List<RobotColumnGeometry>();
		list_3 = new List<RobotBeamGeometry>();
		if (!wUq9v8BxBJ5.IsConnected)
		{
			return;
		}
		try
		{
			object object_ = wUq9v8BxBJ5.JqKmsn4Fmp7(wUq9v8BxBJ5.RobotApplication, "Project");
			object object_2 = wUq9v8BxBJ5.JqKmsn4Fmp7(object_, "Structure");
			try
			{
				object object_3 = wUq9v8BxBJ5.JqKmsn4Fmp7(object_, "AxisMngr");
				object obj = wUq9v8BxBJ5.m11msHmsXiX(object_3, "Get", new object[1] { 1 });
				if (obj != null)
				{
					object object_4 = wUq9v8BxBJ5.JqKmsn4Fmp7(obj, "X");
					int num = Convert.ToInt32(wUq9v8BxBJ5.JqKmsn4Fmp7(object_4, "AxisCount"));
					for (int i = 1; i <= num; i++)
					{
						object[] array = new object[4] { i, "", 0.0, false };
						ParameterModifier[] array2 = new ParameterModifier[1]
						{
							new ParameterModifier(4)
						};
						array2[0][1] = true;
						array2[0][2] = true;
						if ((bool)wUq9v8BxBJ5.fmymsUNgwSW(object_4, "GetAxis", array, array2))
						{
							list_0.Add(Convert.ToDouble(array[2]));
						}
					}
					object object_5 = wUq9v8BxBJ5.JqKmsn4Fmp7(obj, "Y");
					int num2 = Convert.ToInt32(wUq9v8BxBJ5.JqKmsn4Fmp7(object_5, "AxisCount"));
					for (int j = 1; j <= num2; j++)
					{
						object[] array3 = new object[4] { j, "", 0.0, false };
						ParameterModifier[] array4 = new ParameterModifier[1]
						{
							new ParameterModifier(4)
						};
						array4[0][1] = true;
						array4[0][2] = true;
						if ((bool)wUq9v8BxBJ5.fmymsUNgwSW(object_5, "GetAxis", array3, array4))
						{
							list_1.Add(Convert.ToDouble(array3[2]));
						}
					}
				}
			}
			catch
			{
			}
			object object_6 = wUq9v8BxBJ5.JqKmsn4Fmp7(object_2, "Bars");
			wUq9v8BxBJ5.JqKmsn4Fmp7(object_2, "Selections");
			object object_7 = wUq9v8BxBJ5.JqKmsn4Fmp7(object_2, "Storeys");
			int num3 = (int)wUq9v8BxBJ5.JqKmsn4Fmp7(object_7, "Count");
			double num4 = 0.0;
			double num5 = -999.0;
			bool flag;
			if (flag = string_0 != "Tất cả" && string_0 != "Cấu kiện đang chọn")
			{
				for (int k = 1; k <= num3; k++)
				{
					object object_8 = wUq9v8BxBJ5.m11msHmsXiX(object_7, "Get", new object[1] { k });
					if ((string)wUq9v8BxBJ5.JqKmsn4Fmp7(object_8, "Name") == string_0)
					{
						try
						{
							num4 = (double)wUq9v8BxBJ5.JqKmsn4Fmp7(object_8, "Elevation");
						}
						catch
						{
						}
						try
						{
							num5 = (double)wUq9v8BxBJ5.JqKmsn4Fmp7(object_8, "Base");
						}
						catch
						{
						}
						break;
					}
				}
			}
			object object_9 = wUq9v8BxBJ5.m11msHmsXiX(object_6, "GetAll", null);
			int num6 = (int)wUq9v8BxBJ5.JqKmsn4Fmp7(object_9, "Count");
			object object_10 = wUq9v8BxBJ5.JqKmsn4Fmp7(object_2, "Nodes");
			for (int l = 1; l <= num6; l++)
			{
				object obj5 = wUq9v8BxBJ5.m11msHmsXiX(object_9, "Get", new object[1] { l });
				if (obj5 == null)
				{
					continue;
				}
				int num7 = (int)wUq9v8BxBJ5.JqKmsn4Fmp7(obj5, "StartNode");
				int num8 = (int)wUq9v8BxBJ5.JqKmsn4Fmp7(obj5, "EndNode");
				object obj6 = wUq9v8BxBJ5.m11msHmsXiX(object_10, "Get", new object[1] { num7 });
				object obj7 = wUq9v8BxBJ5.m11msHmsXiX(object_10, "Get", new object[1] { num8 });
				if (obj6 == null || obj7 == null)
				{
					continue;
				}
				double num9 = (double)wUq9v8BxBJ5.JqKmsn4Fmp7(obj6, "X");
				double num10 = (double)wUq9v8BxBJ5.JqKmsn4Fmp7(obj6, "Y");
				double num11 = (double)wUq9v8BxBJ5.JqKmsn4Fmp7(obj6, "Z");
				double num12 = (double)wUq9v8BxBJ5.JqKmsn4Fmp7(obj7, "X");
				double num13 = (double)wUq9v8BxBJ5.JqKmsn4Fmp7(obj7, "Y");
				double num14 = (double)wUq9v8BxBJ5.JqKmsn4Fmp7(obj7, "Z");
				if (flag)
				{
					double num15 = Math.Max(num11, num14);
					if (!(Math.Abs(num15 - num4) <= 0.5) && Math.Abs(num15 - num5) > 0.5 && Math.Abs(num11 - num4) > 0.5 && Math.Abs(num14 - num4) > 0.5)
					{
						continue;
					}
				}
				double num16 = 0.0;
				double num17 = 0.0;
				try
				{
					object object_11 = wUq9v8BxBJ5.m11msHmsXiX(obj5, "GetLabel", new object[1] { 3 });
					object object_12 = wUq9v8BxBJ5.JqKmsn4Fmp7(object_11, "Data");
					num17 = (double)wUq9v8BxBJ5.m11msHmsXiX(object_12, "GetValue", new object[1] { (short)12 });
					num16 = (double)wUq9v8BxBJ5.m11msHmsXiX(object_12, "GetValue", new object[1] { (short)13 });
				}
				catch
				{
				}
				if (Math.Abs(num11 - num14) <= 0.1 || !(Math.Abs(num9 - num12) < 0.1) || !(Math.Abs(num10 - num13) < 0.1))
				{
					if (Math.Abs(num11 - num14) < 0.5)
					{
						list_3.Add(new RobotBeamGeometry
						{
							Story = string_0,
							StartX = num9,
							StartY = num10,
							EndX = num12,
							EndY = num13,
							Width = ((num16 <= 0.0) ? 200.0 : (num16 * 1000.0)),
							Depth = ((num17 <= 0.0) ? 200.0 : (num17 * 1000.0))
						});
					}
				}
				else
				{
					list_2.Add(new RobotColumnGeometry
					{
						Story = string_0,
						CenterX = num9,
						CenterY = num10,
						Width = ((num16 <= 0.0) ? 200.0 : (num16 * 1000.0)),
						Depth = ((num17 <= 0.0) ? 200.0 : (num17 * 1000.0))
					});
				}
			}
		}
		catch (Exception)
		{
		}
	}

	internal static bool QwlnhmQd6kFSqOPDLUhC()
	{
		return BQJt11QdQJsxiJJigIdP == null;
	}
}
