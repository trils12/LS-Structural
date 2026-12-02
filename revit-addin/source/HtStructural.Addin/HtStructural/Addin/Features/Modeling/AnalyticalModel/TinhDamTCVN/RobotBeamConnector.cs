using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public class RobotBeamConnector
{
	private RobotApplicationConnector IDcms3sRyrU;

	internal static object ROhkUG6PEdEaZ3EDG3Wb;

	public RobotBeamConnector(RobotApplicationConnector robotApplicationConnector_1)
	{
		IDcms3sRyrU = robotApplicationConnector_1;
	}

	public string TZnms9RwnfF()
	{
		if (IDcms3sRyrU.IsConnected)
		{
			try
			{
				object object_ = IDcms3sRyrU.JqKmsn4Fmp7(IDcms3sRyrU.RobotApplication, "Project");
				return (string)IDcms3sRyrU.JqKmsn4Fmp7(object_, "Name");
			}
			catch
			{
				return null;
			}
		}
		return null;
	}

	public List<string> VQwmsxAxuJd()
	{
		List<string> list = new List<string>();
		if (IDcms3sRyrU.IsConnected)
		{
			try
			{
				object object_ = IDcms3sRyrU.JqKmsn4Fmp7(IDcms3sRyrU.RobotApplication, "Project");
				object object_2 = IDcms3sRyrU.JqKmsn4Fmp7(object_, "Structure");
				object object_3 = IDcms3sRyrU.JqKmsn4Fmp7(object_2, "Cases");
				object object_4 = IDcms3sRyrU.m11msHmsXiX(object_3, "GetAll", null);
				int num = (int)IDcms3sRyrU.JqKmsn4Fmp7(object_4, "Count");
				for (int i = 1; i <= num; i++)
				{
					object object_5 = IDcms3sRyrU.m11msHmsXiX(object_4, "Get", new object[1] { i });
					int value = (int)IDcms3sRyrU.JqKmsn4Fmp7(object_5, "Number");
					string value2 = (string)IDcms3sRyrU.JqKmsn4Fmp7(object_5, "Name");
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

	public List<string> QtKmsmBW449()
	{
		List<string> list = new List<string>();
		list.Add("Base");
		if (IDcms3sRyrU.IsConnected)
		{
			try
			{
				object object_ = IDcms3sRyrU.JqKmsn4Fmp7(IDcms3sRyrU.RobotApplication, "Project");
				object object_2 = IDcms3sRyrU.JqKmsn4Fmp7(object_, "Structure");
				object object_3 = IDcms3sRyrU.JqKmsn4Fmp7(object_2, "Storeys");
				int num = (int)IDcms3sRyrU.JqKmsn4Fmp7(object_3, "Count");
				for (int i = 1; i <= num; i++)
				{
					object object_4 = IDcms3sRyrU.m11msHmsXiX(object_3, "Get", new object[1] { i });
					string item = (string)IDcms3sRyrU.JqKmsn4Fmp7(object_4, "Name");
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

	public List<BeamBatchItem> gHWmsjRunu7(string string_0, List<string> list_0, string string_1, string string_2, out List<PlanColumnItem> list_1, out List<PlanSlabItem> list_2)
	{
		List<BeamBatchItem> list = new List<BeamBatchItem>();
		list_1 = new List<PlanColumnItem>();
		list_2 = new List<PlanSlabItem>();
		if (IDcms3sRyrU.IsConnected)
		{
			try
			{
				List<int> list2 = new List<int>();
				if (list_0 != null)
				{
					foreach (string item in list_0)
					{
						int num = Ec8msN2VVcv(item);
						if (num > 0)
						{
							list2.Add(num);
						}
					}
				}
				object object_ = IDcms3sRyrU.JqKmsn4Fmp7(IDcms3sRyrU.RobotApplication, "Project");
				object object_2 = IDcms3sRyrU.JqKmsn4Fmp7(object_, "Structure");
				object object_3 = IDcms3sRyrU.JqKmsn4Fmp7(object_2, "Bars");
				Dictionary<int, string> dictionary = new Dictionary<int, string>();
				Dictionary<string, double> dictionary2 = new Dictionary<string, double>();
				double num2 = double.MaxValue;
				string text = "";
				try
				{
					object object_4 = IDcms3sRyrU.JqKmsn4Fmp7(object_2, "Selections");
					object object_5 = IDcms3sRyrU.m11msHmsXiX(object_4, "Get", new object[1] { 1 });
					text = (string)IDcms3sRyrU.m11msHmsXiX(object_5, "ToText", null);
				}
				catch
				{
				}
				try
				{
					object object_6 = IDcms3sRyrU.JqKmsn4Fmp7(object_2, "Storeys");
					int num3 = (int)IDcms3sRyrU.JqKmsn4Fmp7(object_6, "Count");
					object object_7 = IDcms3sRyrU.JqKmsn4Fmp7(object_2, "Selections");
					for (int i = 1; i <= num3; i++)
					{
						object object_8 = IDcms3sRyrU.m11msHmsXiX(object_6, "Get", new object[1] { i });
						string text2 = (string)IDcms3sRyrU.JqKmsn4Fmp7(object_8, "Name");
						try
						{
							double num4 = (double)IDcms3sRyrU.JqKmsn4Fmp7(object_8, "Level");
							double num5 = (double)IDcms3sRyrU.JqKmsn4Fmp7(object_8, "Height");
							dictionary2[text2] = num4 + num5;
							if (num4 < num2)
							{
								num2 = num4;
							}
						}
						catch
						{
							try
							{
								dictionary2[text2] = (double)IDcms3sRyrU.JqKmsn4Fmp7(object_8, "Elevation");
							}
							catch
							{
							}
						}
						string text3 = "";
						try
						{
							object obj4 = IDcms3sRyrU.JqKmsn4Fmp7(object_8, "Objects");
							if (obj4 != null)
							{
								if (!(obj4 is string text4))
								{
									try
									{
										text3 = (string)IDcms3sRyrU.m11msHmsXiX(obj4, "ToText", null);
									}
									catch
									{
										text3 = obj4.ToString();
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
							object obj7 = IDcms3sRyrU.m11msHmsXiX(object_7, "Create", new object[1] { 1 });
							IDcms3sRyrU.m11msHmsXiX(obj7, "FromText", new object[1] { text3 });
							object object_9 = IDcms3sRyrU.m11msHmsXiX(object_3, "GetMany", new object[1] { obj7 });
							int num6 = (int)IDcms3sRyrU.JqKmsn4Fmp7(object_9, "Count");
							for (int j = 1; j <= num6; j++)
							{
								object object_10 = IDcms3sRyrU.m11msHmsXiX(object_9, "Get", new object[1] { j });
								int key = (int)IDcms3sRyrU.JqKmsn4Fmp7(object_10, "Number");
								dictionary[key] = text2;
							}
						}
					}
					if (dictionary2.Any() && num2 != double.MaxValue)
					{
						dictionary2["Base"] = num2;
					}
				}
				catch
				{
				}
				if (!string.IsNullOrEmpty(text))
				{
					try
					{
						object object_11 = IDcms3sRyrU.JqKmsn4Fmp7(object_2, "Selections");
						object object_12 = IDcms3sRyrU.m11msHmsXiX(object_11, "Get", new object[1] { 1 });
						IDcms3sRyrU.m11msHmsXiX(object_12, "FromText", new object[1] { text });
					}
					catch
					{
					}
				}
				object object_13;
				if (!(string_0 == "Cấu kiện đang chọn"))
				{
					object_13 = IDcms3sRyrU.m11msHmsXiX(object_3, "GetAll", null);
				}
				else
				{
					try
					{
						if (string.IsNullOrEmpty(text))
						{
							object_13 = IDcms3sRyrU.m11msHmsXiX(object_3, "GetAll", null);
						}
						else
						{
							object object_14 = IDcms3sRyrU.JqKmsn4Fmp7(object_2, "Selections");
							object obj10 = IDcms3sRyrU.m11msHmsXiX(object_14, "Create", new object[1] { 1 });
							IDcms3sRyrU.m11msHmsXiX(obj10, "FromText", new object[1] { text });
							object_13 = IDcms3sRyrU.m11msHmsXiX(object_3, "GetMany", new object[1] { obj10 });
						}
					}
					catch
					{
						object_13 = IDcms3sRyrU.m11msHmsXiX(object_3, "GetAll", null);
					}
				}
				object object_15 = IDcms3sRyrU.JqKmsn4Fmp7(object_2, "Results");
				object object_16 = IDcms3sRyrU.JqKmsn4Fmp7(object_15, "Bars");
				object obj12 = IDcms3sRyrU.JqKmsn4Fmp7(object_16, "Forces");
				object object_17 = IDcms3sRyrU.JqKmsn4Fmp7(object_2, "Nodes");
				object obj13 = null;
				object obj14 = null;
				object obj15 = null;
				object obj16 = null;
				try
				{
					object object_18 = IDcms3sRyrU.JqKmsn4Fmp7(IDcms3sRyrU.RobotApplication, "CmpntFactory");
					obj13 = IDcms3sRyrU.m11msHmsXiX(object_18, "Create", new object[1] { 42 });
					IDcms3sRyrU.H6UmssOJ9vK(obj13, "ValueType", 169);
					object object_19 = IDcms3sRyrU.JqKmsn4Fmp7(obj13, "Selection");
					object object_20 = IDcms3sRyrU.JqKmsn4Fmp7(object_2, "Selections");
					obj14 = IDcms3sRyrU.m11msHmsXiX(object_20, "Create", new object[1] { 1 });
					obj15 = IDcms3sRyrU.m11msHmsXiX(object_20, "Create", new object[1] { 2 });
					IDcms3sRyrU.m11msHmsXiX(object_19, "Set", new object[2] { 1, obj14 });
					IDcms3sRyrU.m11msHmsXiX(object_19, "Set", new object[2] { 2, obj15 });
					obj16 = IDcms3sRyrU.JqKmsn4Fmp7(object_15, "Extremes");
				}
				catch (Exception ex)
				{
					Console.WriteLine("Fail Extreme Init: " + ex.Message);
				}
				int num7 = (int)IDcms3sRyrU.JqKmsn4Fmp7(object_13, "Count");
				for (int k = 1; k <= num7; k++)
				{
					try
					{
						object object_21 = IDcms3sRyrU.m11msHmsXiX(object_13, "Get", new object[1] { k });
						int num8 = (int)IDcms3sRyrU.JqKmsn4Fmp7(object_21, "Number");
						double num9 = 0.0;
						try
						{
							num9 = Convert.ToDouble(IDcms3sRyrU.JqKmsn4Fmp7(object_21, "Length"));
						}
						catch
						{
						}
						string text5 = (string)IDcms3sRyrU.JqKmsn4Fmp7(object_21, "Name");
						if (text5 == null)
						{
							text5 = "";
						}
						_ = new double[3] { 0.0, 0.5, 1.0 };
						_ = new string[3] { "Start", "Mid", "End" };
						double num10 = 0.0;
						double num11 = 0.0;
						double num12 = 0.0;
						double num13 = 0.0;
						double num14 = 0.0;
						double num15 = 0.0;
						bool flag = false;
						try
						{
							int num16 = (int)IDcms3sRyrU.JqKmsn4Fmp7(object_21, "StartNode");
							int num17 = (int)IDcms3sRyrU.JqKmsn4Fmp7(object_21, "EndNode");
							object obj18 = IDcms3sRyrU.m11msHmsXiX(object_17, "Get", new object[1] { num16 });
							object obj19 = IDcms3sRyrU.m11msHmsXiX(object_17, "Get", new object[1] { num17 });
							if (obj18 != null && obj19 != null)
							{
								num10 = Convert.ToDouble(IDcms3sRyrU.JqKmsn4Fmp7(obj18, "X"));
								num11 = Convert.ToDouble(IDcms3sRyrU.JqKmsn4Fmp7(obj18, "Y"));
								num12 = Convert.ToDouble(IDcms3sRyrU.JqKmsn4Fmp7(obj18, "Z"));
								num13 = Convert.ToDouble(IDcms3sRyrU.JqKmsn4Fmp7(obj19, "X"));
								num14 = Convert.ToDouble(IDcms3sRyrU.JqKmsn4Fmp7(obj19, "Y"));
								num15 = Convert.ToDouble(IDcms3sRyrU.JqKmsn4Fmp7(obj19, "Z"));
								if (Math.Abs(num10 - num13) < 0.01 && Math.Abs(num11 - num14) < 0.01 && Math.Abs(num12 - num15) > 0.1)
								{
									flag = true;
								}
							}
						}
						catch
						{
						}
						string text6 = ((!dictionary.ContainsKey(num8)) ? "NA" : dictionary[num8]);
						double num18 = (num12 + num15) / 2.0;
						if (text6 == "NA" && dictionary2.Any())
						{
							string text7 = "NA";
							double num19 = double.MaxValue;
							foreach (KeyValuePair<string, double> item2 in dictionary2)
							{
								double num20 = Math.Abs(item2.Value - num18);
								if (num20 < num19)
								{
									num19 = num20;
									text7 = item2.Key;
								}
							}
							text6 = text7;
						}
						if (!string.IsNullOrEmpty(string_0) && string_0 != "Tất cả" && string_0 != "Cấu kiện đang chọn" && text6 != string_0)
						{
							continue;
						}
						double num21 = 0.0;
						double num22 = 0.0;
						try
						{
							object obj21 = IDcms3sRyrU.m11msHmsXiX(object_21, "GetLabel", new object[1] { 3 });
							if (obj21 != null)
							{
								object obj22 = IDcms3sRyrU.m11msHmsXiX(obj21, "Data", null);
								if (obj22 != null)
								{
									try
									{
										double num23 = 0.0;
										double num24 = 0.0;
										try
										{
											num23 = Convert.ToDouble(IDcms3sRyrU.m11msHmsXiX(obj22, "GetValue", new object[1] { (short)12 }));
										}
										catch
										{
										}
										try
										{
											num24 = Convert.ToDouble(IDcms3sRyrU.m11msHmsXiX(obj22, "GetValue", new object[1] { (short)14 }));
										}
										catch
										{
										}
										if (!(num24 > 0.0))
										{
											try
											{
												num24 = Convert.ToDouble(IDcms3sRyrU.m11msHmsXiX(obj22, "GetValue", new object[1] { (short)13 }));
											}
											catch
											{
											}
										}
										if (!(num24 <= 0.0))
										{
											num21 = Math.Round(num24 * 1000.0, 0);
										}
										if (num23 > 0.0)
										{
											num22 = Math.Round(num23 * 1000.0, 0);
										}
									}
									catch
									{
									}
								}
								if (!(num21 > 0.0) || num22 <= 0.0)
								{
									string text8 = (string)IDcms3sRyrU.JqKmsn4Fmp7(obj21, "Name");
									if (!string.IsNullOrEmpty(text8))
									{
										string[] array = text8.ToLower().Split(new char[2] { 'x', '*' }, StringSplitOptions.RemoveEmptyEntries);
										if (array.Length >= 2)
										{
											string value = Regex.Match(array[0], "\\d+(\\.\\d+)?").Value;
											string value2 = Regex.Match(array[1], "\\d+(\\.\\d+)?").Value;
											if (double.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out var result) && double.TryParse(value2, NumberStyles.Any, CultureInfo.InvariantCulture, out var result2))
											{
												if (!(result >= 100.0))
												{
													result *= 10.0;
												}
												if (!(result2 >= 100.0))
												{
													result2 *= 10.0;
												}
												num21 = result;
												num22 = result2;
											}
										}
									}
								}
							}
						}
						catch
						{
						}
						if (flag || (!string.IsNullOrEmpty(text5) && (text5.ToLower().Contains("column") || text5.ToLower().Contains("cột"))))
						{
							list_1.Add(new PlanColumnItem
							{
								Name = num8.ToString(),
								Label = text5,
								StoryName = text6,
								CenterX = (num10 + num13) / 2.0,
								CenterY = (num11 + num14) / 2.0,
								Width = ((num21 <= 0.0) ? 300.0 : num21),
								Depth = ((num22 <= 0.0) ? 300.0 : num22)
							});
							continue;
						}
						string comboName = "NA";
						if (list2.Count != 1 || list_0 == null || list_0.Count <= 0)
						{
							if (list2.Count > 1)
							{
								comboName = $"Bao ({list2.Count} TH)";
							}
						}
						else
						{
							comboName = list_0[0];
						}
						BeamBatchItem beamBatchItem = new BeamBatchItem
						{
							StoryName = text6,
							EtabsName = num8.ToString(),
							RevitBeamName = text5,
							ComboName = comboName,
							Location = "Start",
							SpanLength = num9 * 1000.0,
							X1 = num10,
							Y1 = num11,
							X2 = num13,
							Y2 = num14,
							b = num21,
							h = num22
						};
						BeamBatchItem beamBatchItem2 = new BeamBatchItem
						{
							StoryName = text6,
							EtabsName = num8.ToString(),
							RevitBeamName = text5,
							ComboName = comboName,
							Location = "Mid",
							SpanLength = num9 * 1000.0,
							X1 = num10,
							Y1 = num11,
							X2 = num13,
							Y2 = num14,
							b = num21,
							h = num22
						};
						BeamBatchItem beamBatchItem3 = new BeamBatchItem
						{
							StoryName = text6,
							EtabsName = num8.ToString(),
							RevitBeamName = text5,
							ComboName = comboName,
							Location = "End",
							SpanLength = num9 * 1000.0,
							X1 = num10,
							Y1 = num11,
							X2 = num13,
							Y2 = num14,
							b = num21,
							h = num22
						};
						if (list2.Count > 0 && obj12 != null)
						{
							double num25 = double.MaxValue;
							double num26 = double.MinValue;
							double num27 = 0.0;
							double num28 = double.MaxValue;
							double num29 = double.MinValue;
							double num30 = 0.0;
							double num31 = double.MaxValue;
							double num32 = double.MinValue;
							double num33 = 0.0;
							foreach (int item3 in list2)
							{
								List<double> list3 = new List<double> { 0.0, 0.5, 1.0 };
								if (obj16 != null && obj13 != null)
								{
									try
									{
										IDcms3sRyrU.m11msHmsXiX(obj14, "FromText", new object[1] { num8.ToString() });
										IDcms3sRyrU.m11msHmsXiX(obj15, "FromText", new object[1] { item3.ToString() });
										object obj28 = IDcms3sRyrU.m11msHmsXiX(obj16, "MaxValue", new object[1] { obj13 });
										object obj29 = IDcms3sRyrU.m11msHmsXiX(obj16, "MinValue", new object[1] { obj13 });
										if (obj28 != null)
										{
											double val = Convert.ToDouble(IDcms3sRyrU.JqKmsn4Fmp7(obj28, "Value")) / 1000.0;
											double num34 = Convert.ToDouble(IDcms3sRyrU.JqKmsn4Fmp7(obj28, "Position"));
											if (num34 > 0.25)
											{
												if (num34 < 0.75)
												{
													num29 = Math.Max(num29, val);
												}
												else
												{
													num32 = Math.Max(num32, val);
												}
											}
											else
											{
												num26 = Math.Max(num26, val);
											}
											try
											{
												object object_22 = IDcms3sRyrU.m11msHmsXiX(obj12, "Value", new object[3] { num8, item3, num34 });
												double value3 = Convert.ToDouble(IDcms3sRyrU.JqKmsn4Fmp7(object_22, "FZ")) / 1000.0;
												if (num34 > 0.25)
												{
													if (num34 < 0.75)
													{
														num30 = Math.Max(num30, Math.Abs(value3));
													}
													else
													{
														num33 = Math.Max(num33, Math.Abs(value3));
													}
												}
												else
												{
													num27 = Math.Max(num27, Math.Abs(value3));
												}
											}
											catch
											{
											}
										}
										if (obj29 != null)
										{
											double val2 = Convert.ToDouble(IDcms3sRyrU.JqKmsn4Fmp7(obj29, "Value")) / 1000.0;
											double num35 = Convert.ToDouble(IDcms3sRyrU.JqKmsn4Fmp7(obj29, "Position"));
											if (num35 > 0.25)
											{
												if (num35 < 0.75)
												{
													num28 = Math.Min(num28, val2);
												}
												else
												{
													num31 = Math.Min(num31, val2);
												}
											}
											else
											{
												num25 = Math.Min(num25, val2);
											}
											try
											{
												object object_23 = IDcms3sRyrU.m11msHmsXiX(obj12, "Value", new object[3] { num8, item3, num35 });
												double value4 = Convert.ToDouble(IDcms3sRyrU.JqKmsn4Fmp7(object_23, "FZ")) / 1000.0;
												if (num35 > 0.25)
												{
													if (num35 < 0.75)
													{
														num30 = Math.Max(num30, Math.Abs(value4));
													}
													else
													{
														num33 = Math.Max(num33, Math.Abs(value4));
													}
												}
												else
												{
													num27 = Math.Max(num27, Math.Abs(value4));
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
								foreach (double item4 in list3)
								{
									object obj33 = IDcms3sRyrU.m11msHmsXiX(obj12, "Value", new object[3] { num8, item3, item4 });
									if (obj33 == null)
									{
										continue;
									}
									double val3 = Convert.ToDouble(IDcms3sRyrU.JqKmsn4Fmp7(obj33, "MY")) / 1000.0;
									double val4 = Math.Abs(Convert.ToDouble(IDcms3sRyrU.JqKmsn4Fmp7(obj33, "FZ")) / 1000.0);
									if (item4 > 0.25)
									{
										if (item4 < 0.75)
										{
											num28 = Math.Min(num28, val3);
											num29 = Math.Max(num29, val3);
											num30 = Math.Max(num30, val4);
										}
										else
										{
											num31 = Math.Min(num31, val3);
											num32 = Math.Max(num32, val3);
											num33 = Math.Max(num33, val4);
										}
									}
									else
									{
										num25 = Math.Min(num25, val3);
										num26 = Math.Max(num26, val3);
										num27 = Math.Max(num27, val4);
									}
								}
							}
							beamBatchItem.MomentTop = Math.Round(Math.Abs(Math.Min(0.0, num25)), 2);
							beamBatchItem.MomentBot = Math.Round(Math.Max(0.0, num26), 2);
							beamBatchItem.ShearQ = Math.Round(num27, 2);
							beamBatchItem2.MomentTop = Math.Round(Math.Abs(Math.Min(0.0, num28)), 2);
							beamBatchItem2.MomentBot = Math.Round(Math.Max(0.0, num29), 2);
							beamBatchItem2.ShearQ = Math.Round(num30, 2);
							beamBatchItem3.MomentTop = Math.Round(Math.Abs(Math.Min(0.0, num31)), 2);
							beamBatchItem3.MomentBot = Math.Round(Math.Max(0.0, num32), 2);
							beamBatchItem3.ShearQ = Math.Round(num33, 2);
						}
						int num36 = Ec8msN2VVcv(string_1);
						if (num36 > 0 && obj12 != null)
						{
							double num37 = double.MaxValue;
							double num38 = double.MinValue;
							double num39 = double.MaxValue;
							double num40 = double.MinValue;
							double num41 = double.MaxValue;
							double num42 = double.MinValue;
							List<double> list4 = new List<double> { 0.0, 0.5, 1.0 };
							if (obj16 != null && obj13 != null)
							{
								try
								{
									IDcms3sRyrU.m11msHmsXiX(obj14, "FromText", new object[1] { num8.ToString() });
									IDcms3sRyrU.m11msHmsXiX(obj15, "FromText", new object[1] { num36.ToString() });
									object obj34 = IDcms3sRyrU.m11msHmsXiX(obj16, "MaxValue", new object[1] { obj13 });
									object obj35 = IDcms3sRyrU.m11msHmsXiX(obj16, "MinValue", new object[1] { obj13 });
									if (obj34 != null)
									{
										double val5 = Convert.ToDouble(IDcms3sRyrU.JqKmsn4Fmp7(obj34, "Value")) / 1000.0;
										double num43 = Convert.ToDouble(IDcms3sRyrU.JqKmsn4Fmp7(obj34, "Position"));
										if (num43 > 0.25)
										{
											if (num43 < 0.75)
											{
												num40 = Math.Max(num40, val5);
											}
											else
											{
												num42 = Math.Max(num42, val5);
											}
										}
										else
										{
											num38 = Math.Max(num38, val5);
										}
									}
									if (obj35 != null)
									{
										double val6 = Convert.ToDouble(IDcms3sRyrU.JqKmsn4Fmp7(obj35, "Value")) / 1000.0;
										double num44 = Convert.ToDouble(IDcms3sRyrU.JqKmsn4Fmp7(obj35, "Position"));
										if (num44 > 0.25)
										{
											if (num44 < 0.75)
											{
												num39 = Math.Min(num39, val6);
											}
											else
											{
												num41 = Math.Min(num41, val6);
											}
										}
										else
										{
											num37 = Math.Min(num37, val6);
										}
									}
								}
								catch
								{
								}
							}
							foreach (double item5 in list4)
							{
								object obj37 = IDcms3sRyrU.m11msHmsXiX(obj12, "Value", new object[3] { num8, num36, item5 });
								if (obj37 == null)
								{
									continue;
								}
								double val7 = Convert.ToDouble(IDcms3sRyrU.JqKmsn4Fmp7(obj37, "MY")) / 1000.0;
								if (item5 > 0.25)
								{
									if (item5 < 0.75)
									{
										num39 = Math.Min(num39, val7);
										num40 = Math.Max(num40, val7);
									}
									else
									{
										num41 = Math.Min(num41, val7);
										num42 = Math.Max(num42, val7);
									}
								}
								else
								{
									num37 = Math.Min(num37, val7);
									num38 = Math.Max(num38, val7);
								}
							}
							beamBatchItem.MomentServiceSTop = Math.Round(Math.Abs(Math.Min(0.0, num37)), 2);
							beamBatchItem.MomentServiceSBot = Math.Round(Math.Max(0.0, num38), 2);
							beamBatchItem2.MomentServiceSTop = Math.Round(Math.Abs(Math.Min(0.0, num39)), 2);
							beamBatchItem2.MomentServiceSBot = Math.Round(Math.Max(0.0, num40), 2);
							beamBatchItem3.MomentServiceSTop = Math.Round(Math.Abs(Math.Min(0.0, num41)), 2);
							beamBatchItem3.MomentServiceSBot = Math.Round(Math.Max(0.0, num42), 2);
						}
						int num45 = Ec8msN2VVcv(string_2);
						if (num45 > 0 && obj12 != null)
						{
							double num46 = double.MaxValue;
							double num47 = double.MinValue;
							double num48 = double.MaxValue;
							double num49 = double.MinValue;
							double num50 = double.MaxValue;
							double num51 = double.MinValue;
							List<double> list5 = new List<double> { 0.0, 0.5, 1.0 };
							if (obj16 != null && obj13 != null)
							{
								try
								{
									IDcms3sRyrU.m11msHmsXiX(obj14, "FromText", new object[1] { num8.ToString() });
									IDcms3sRyrU.m11msHmsXiX(obj15, "FromText", new object[1] { num45.ToString() });
									object obj38 = IDcms3sRyrU.m11msHmsXiX(obj16, "MaxValue", new object[1] { obj13 });
									object obj39 = IDcms3sRyrU.m11msHmsXiX(obj16, "MinValue", new object[1] { obj13 });
									if (obj38 != null)
									{
										double val8 = Convert.ToDouble(IDcms3sRyrU.JqKmsn4Fmp7(obj38, "Value")) / 1000.0;
										double num52 = Convert.ToDouble(IDcms3sRyrU.JqKmsn4Fmp7(obj38, "Position"));
										if (num52 > 0.25)
										{
											if (num52 < 0.75)
											{
												num49 = Math.Max(num49, val8);
											}
											else
											{
												num51 = Math.Max(num51, val8);
											}
										}
										else
										{
											num47 = Math.Max(num47, val8);
										}
									}
									if (obj39 != null)
									{
										double val9 = Convert.ToDouble(IDcms3sRyrU.JqKmsn4Fmp7(obj39, "Value")) / 1000.0;
										double num53 = Convert.ToDouble(IDcms3sRyrU.JqKmsn4Fmp7(obj39, "Position"));
										if (num53 > 0.25)
										{
											if (num53 < 0.75)
											{
												num48 = Math.Min(num48, val9);
											}
											else
											{
												num50 = Math.Min(num50, val9);
											}
										}
										else
										{
											num46 = Math.Min(num46, val9);
										}
									}
								}
								catch
								{
								}
							}
							foreach (double item6 in list5)
							{
								object obj41 = IDcms3sRyrU.m11msHmsXiX(obj12, "Value", new object[3] { num8, num45, item6 });
								if (obj41 == null)
								{
									continue;
								}
								double val10 = Convert.ToDouble(IDcms3sRyrU.JqKmsn4Fmp7(obj41, "MY")) / 1000.0;
								if (item6 > 0.25)
								{
									if (item6 < 0.75)
									{
										num48 = Math.Min(num48, val10);
										num49 = Math.Max(num49, val10);
									}
									else
									{
										num50 = Math.Min(num50, val10);
										num51 = Math.Max(num51, val10);
									}
								}
								else
								{
									num46 = Math.Min(num46, val10);
									num47 = Math.Max(num47, val10);
								}
							}
							beamBatchItem.MomentServiceLTop = Math.Round(Math.Abs(Math.Min(0.0, num46)), 2);
							beamBatchItem.MomentServiceLBot = Math.Round(Math.Max(0.0, num47), 2);
							beamBatchItem2.MomentServiceLTop = Math.Round(Math.Abs(Math.Min(0.0, num48)), 2);
							beamBatchItem2.MomentServiceLBot = Math.Round(Math.Max(0.0, num49), 2);
							beamBatchItem3.MomentServiceLTop = Math.Round(Math.Abs(Math.Min(0.0, num50)), 2);
							beamBatchItem3.MomentServiceLBot = Math.Round(Math.Max(0.0, num51), 2);
						}
						list.Add(beamBatchItem);
						list.Add(beamBatchItem2);
						list.Add(beamBatchItem3);
					}
					catch (Exception)
					{
					}
				}
			}
			catch (Exception ex3)
			{
				Console.WriteLine(ex3.Message);
			}
			return list;
		}
		return list;
	}

	private int Ec8msN2VVcv(string string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return -1;
		}
		string[] array = string_0.Split('-');
		if (array.Length == 0 || !int.TryParse(array[0].Trim(), out var result))
		{
			return -1;
		}
		return result;
	}

	public void nLpmscZn8GG(out List<double> list_0, out List<string> list_1, out List<double> list_2, out List<string> list_3)
	{
		list_0 = new List<double>();
		list_1 = new List<string>();
		list_2 = new List<double>();
		list_3 = new List<string>();
		if (!IDcms3sRyrU.IsConnected)
		{
			return;
		}
		try
		{
			object robotApplication = IDcms3sRyrU.RobotApplication;
			object object_ = IDcms3sRyrU.JqKmsn4Fmp7(robotApplication, "Project");
			object object_2 = IDcms3sRyrU.JqKmsn4Fmp7(object_, "AxisMngr");
			object obj = IDcms3sRyrU.m11msHmsXiX(object_2, "Get", new object[1] { 1 });
			if (obj != null)
			{
				object object_3 = IDcms3sRyrU.JqKmsn4Fmp7(obj, "X");
				object object_4 = IDcms3sRyrU.JqKmsn4Fmp7(obj, "Y");
				TaOmsT6oi1v(object_3, list_0, list_1);
				TaOmsT6oi1v(object_4, list_2, list_3);
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine("Lỗi đọc Axis: " + ex.Message);
		}
	}

	private void TaOmsT6oi1v(object object_1, List<double> list_0, List<string> list_1)
	{
		if (object_1 == null)
		{
			return;
		}
		try
		{
			int num = Convert.ToInt32(IDcms3sRyrU.JqKmsn4Fmp7(object_1, "AxisCount"));
			for (int i = 1; i <= num; i++)
			{
				object[] array = new object[4] { i, "", 0.0, false };
				ParameterModifier[] array2 = new ParameterModifier[1]
				{
					new ParameterModifier(4)
				};
				array2[0][1] = true;
				array2[0][2] = true;
				if (!(bool)IDcms3sRyrU.fmymsUNgwSW(object_1, "GetAxis", array, array2))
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
				double faCb1DA6ade = Convert.ToDouble(array[2]);
				if (!list_0.Any((double p) => Math.Abs(p - faCb1DA6ade) < 0.001))
				{
					list_0.Add(faCb1DA6ade);
					list_1.Add(item);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	internal static bool QMY2PO6P4RrKpMF5VSXH()
	{
		return ROhkUG6PEdEaZ3EDG3Wb == null;
	}
}
