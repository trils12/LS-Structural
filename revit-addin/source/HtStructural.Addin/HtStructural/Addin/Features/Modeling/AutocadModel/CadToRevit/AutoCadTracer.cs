using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;

namespace HtStructural.Addin.Features.Modeling.AutocadModel.CadToRevit;

public class AutoCadTracer : IDisposable
{
	private dynamic SAuchCrmNoc;

	private dynamic aPechiZ3KV6;

	private bool ONVchecKFpd;

	private static object KX8TKArVVYslTWYy2pJY;

	[DllImport("oleaut32.dll", PreserveSig = false)]
	private static extern void GetActiveObject(ref Guid rclsid, nint pvReserved, [MarshalAs(UnmanagedType.IUnknown)] out object ppunk);

	[DllImport("user32.dll", EntryPoint = "SetForegroundWindow")]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool Bs0cG4NvKqu(nint intptr_0);

	public static object GetActiveObject(string progId)
	{
		Guid rclsid = Type.GetTypeFromProgID(progId).GUID;
		GetActiveObject(ref rclsid, IntPtr.Zero, out var ppunk);
		return ppunk;
	}

	public bool UtOcGoZT7Gn()
	{
		try
		{
			SAuchCrmNoc = GetActiveObject("AutoCAD.Application");
			if (!((SAuchCrmNoc != null) ? true : false))
			{
				return false;
			}
			aPechiZ3KV6 = SAuchCrmNoc.ActiveDocument;
			try
			{
				Bs0cG4NvKqu(new IntPtr((int)SAuchCrmNoc.HWND));
			}
			catch
			{
			}
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	public bool D5FcGkPM87I(out double[] double_0)
	{
		double_0 = null;
		if (aPechiZ3KV6 == null)
		{
			return false;
		}
		try
		{
			dynamic point = aPechiZ3KV6.Utility.GetPoint(Type.Missing, "\n[Revit] Chọn 1 điểm để làm Mốc Tọa độ (Base Point) cho AutoCAD (Nhấn ESC để huỷ): ");
			if (point == null)
			{
				return false;
			}
			double_0 = new double[3]
			{
				point[0],
				point[1],
				point[2]
			};
			return true;
		}
		catch
		{
			return false;
		}
	}

	public bool j29cGAVhNf4(out double[] double_0, out double[] double_1, int int_0 = 4, double double_2 = 25.0, string string_0 = "", double double_3 = 0.0)
	{
		double_0 = null;
		double_1 = null;
		if (!((aPechiZ3KV6 == null) ? true : false))
		{
			try
			{
				double[] array = (double[])aPechiZ3KV6.Utility.GetPoint(Type.Missing, "\nPick first corner: ");
				double[] array2 = (double[])aPechiZ3KV6.Utility.GetCorner(array, "\nPick opposite corner: ");
				double_0 = new double[3]
				{
					array[0],
					array[1],
					0.0
				};
				double_1 = new double[3]
				{
					array2[0],
					array2[1],
					0.0
				};
				List<double[]> list = new List<double[]>();
				list.Add(new double[3]
				{
					double_0[0],
					double_0[1],
					0.0
				});
				list.Add(new double[3]
				{
					double_1[0],
					double_0[1],
					0.0
				});
				list.Add(new double[3]
				{
					double_1[0],
					double_1[1],
					0.0
				});
				list.Add(new double[3]
				{
					double_0[0],
					double_1[1],
					0.0
				});
				List<double[]> list_ = list;
				double value = Math.Round(Math.Abs(double_1[0] - double_0[0]));
				double value2 = Math.Round(Math.Abs(double_1[1] - double_0[1]));
				string string_1 = $"{value}x{value2}";
				Y3ecGtCP6wY(list_, int_0, double_2, string_1, double_3);
				return true;
			}
			catch
			{
				return false;
			}
		}
		return false;
	}

	public bool lyicGFgONLP(out double[] double_0, out double[] double_1, int int_0 = 4, double double_2 = 25.0, string string_0 = "", double double_3 = 0.0)
	{
		double_0 = null;
		double_1 = null;
		if (!((aPechiZ3KV6 == null) ? true : false))
		{
			try
			{
				dynamic point = aPechiZ3KV6.Utility.GetPoint(Type.Missing, "\n[Revit] Chon diem bat dau Dam/Vach (Nhan ESC de huy): ");
				if (point == null)
				{
					return false;
				}
				dynamic point2 = aPechiZ3KV6.Utility.GetPoint(point, "\n[Revit] Chon diem ket thuc: ");
				if (point2 == null)
				{
					return false;
				}
				double_0 = new double[3]
				{
					point[0],
					point[1],
					point[2]
				};
				double_1 = new double[3]
				{
					point2[0],
					point2[1],
					point2[2]
				};
				wlfcGpMxljg(double_0, double_1, int_0, double_2, string_0, double_3);
				return true;
			}
			catch
			{
				return false;
			}
		}
		return false;
	}

	public List<double[][]> sqfcGYmDawe(string string_0, int int_0 = 4, double double_0 = 25.0, string string_1 = "", double double_1 = 0.0)
	{
		List<double[][]> list = new List<double[][]>();
		if (!((aPechiZ3KV6 == null) ? true : false))
		{
			try
			{
				aPechiZ3KV6.Utility.Prompt("\nChon doi tuong LINE/POLYLINE roi Enter: ");
				List<object> list2 = JefchLk39H0(string_0);
				if (list2 == null || list2.Count == 0)
				{
					return list;
				}
				foreach (dynamic item in list2)
				{
					try
					{
						string text = (((string)item.ObjectName) ?? "").ToLower();
						if (!text.Contains("line") || text.Contains("polyline"))
						{
							if (!text.Contains("polyline"))
							{
								continue;
							}
							double[] array = (double[])item.Coordinates;
							if (array != null && array.Length >= 4)
							{
								int num = array.Length / 2;
								for (int i = 0; i < num - 1; i++)
								{
									double[] array2 = new double[3]
									{
										array[i * 2],
										array[i * 2 + 1],
										0.0
									};
									double[] array3 = new double[3]
									{
										array[(i + 1) * 2],
										array[(i + 1) * 2 + 1],
										0.0
									};
									list.Add(new double[2][] { array2, array3 });
									wlfcGpMxljg(array2, array3, int_0, double_0, string_1, double_1);
								}
							}
							continue;
						}
						dynamic val = item.StartPoint;
						dynamic val2 = item.EndPoint;
						double[] array4 = new double[3]
						{
							(double)val[0],
							(double)val[1],
							0.0
						};
						double[] array5 = new double[3]
						{
							(double)val2[0],
							(double)val2[1],
							0.0
						};
						list.Add(new double[2][] { array4, array5 });
						wlfcGpMxljg(array4, array5, int_0, double_0, string_1, double_1);
					}
					catch
					{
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

	private string PhUcGd2WDjp(int int_0)
	{
		return int_0 switch
		{
			6 => "HT_REVIT_COLUMN", 
			4 => "HT_REVIT_BEAM", 
			2 => "HT_REVIT_WALL", 
			3 => "HT_REVIT_FLOOR", 
			_ => "HT_REVIT_TRACER", 
		};
	}

	private void wlfcGpMxljg(double[] double_0, double[] double_1, int int_0, double double_2, string string_0 = "", double double_3 = 0.0)
	{
		try
		{
			dynamic val = aPechiZ3KV6.ModelSpace;
			double[] array = new double[4]
			{
				double_0[0],
				double_0[1],
				double_1[0],
				double_1[1]
			};
			dynamic val2 = val.AddLightWeightPolyline(array);
			string text = PhUcGd2WDjp(int_0);
			try
			{
				aPechiZ3KV6.Layers.Add(text);
			}
			catch
			{
			}
			val2.Layer = text;
			val2.ConstantWidth = double_2;
			val2.Color = int_0;
			val2.Update();
			double x = double_1[0] - double_0[0];
			double num = Math.Atan2(double_1[1] - double_0[1], x);
			if (!(num <= 1.5717963267948964) || num < -1.5697963267948967)
			{
				num += Math.PI;
			}
			double num2 = (double_0[0] + double_1[0]) / 2.0;
			double num3 = (double_0[1] + double_1[1]) / 2.0;
			double num4 = double_2 / 2.0 + double_3 * 0.15;
			double num5 = num + Math.PI / 2.0;
			double num6 = num2 + num4 * Math.Cos(num5);
			double num7 = num3 + num4 * Math.Sin(num5);
			AttachMetadataAndTag(val2, string_0, double_3, new double[3] { num6, num7, 0.0 }, num, 8, text + "_TAG");
		}
		catch
		{
		}
	}

	private void Y3ecGtCP6wY(List<double[]> list_0, int int_0, double double_0, string string_0 = "", double double_1 = 0.0)
	{
		try
		{
			if (list_0 != null && list_0.Count >= 2)
			{
				dynamic val = aPechiZ3KV6.ModelSpace;
				double[] array = new double[list_0.Count * 2];
				for (int i = 0; i < list_0.Count; i++)
				{
					array[i * 2] = list_0[i][0];
					array[i * 2 + 1] = list_0[i][1];
				}
				dynamic val2 = val.AddLightWeightPolyline(array);
				string text = PhUcGd2WDjp(int_0);
				try
				{
					aPechiZ3KV6.Layers.Add(text);
				}
				catch
				{
				}
				val2.Layer = text;
				val2.ConstantWidth = double_0;
				val2.Color = int_0;
				if (list_0.Count >= 3)
				{
					val2.Closed = true;
				}
				val2.Update();
				double num = list_0.Average((double[] p) => p[0]);
				double num2 = list_0.Average((double[] p) => p[1]);
				AttachMetadataAndTag(val2, string_0, double_1, new double[3] { num, num2, 0.0 }, 0.0, 5, text + "_TAG");
			}
		}
		catch
		{
		}
	}

	private void OOgcGzRCHGh(double[] double_0, double double_1, int int_0, string string_0 = "", double double_2 = 0.0)
	{
		try
		{
			dynamic val = aPechiZ3KV6.ModelSpace;
			dynamic val2 = val.AddCircle(double_0, double_1);
			string text = PhUcGd2WDjp(int_0);
			try
			{
				aPechiZ3KV6.Layers.Add(text);
			}
			catch
			{
			}
			val2.Layer = text;
			val2.Color = int_0;
			val2.Update();
			AttachMetadataAndTag(val2, string_0, double_2, double_0, 0.0, 5, text + "_TAG");
		}
		catch
		{
		}
	}

	private void AttachMetadataAndTag(dynamic entity, string tagData, double textHeight, double[] pos, double angle = 0.0, int attachmentPoint = 5, string tagLayer = "HT_REVIT_TAGS")
	{
		if (string.IsNullOrEmpty(tagData))
		{
			return;
		}
		try
		{
			dynamic val = entity.Hyperlinks;
			val.Add("HT_Data");
			val.Item(0).URL = tagData;
			val.Item(0).Description = "Revit Addin Tracing Data";
		}
		catch
		{
		}
		try
		{
			try
			{
				aPechiZ3KV6.RegisteredApplications.Add("HT_STR_TRACER");
			}
			catch
			{
			}
			short[] array = new short[2] { 1001, 1000 };
			object[] array2 = new object[2] { "HT_STR_TRACER", tagData };
			entity.SetXData(array, array2);
		}
		catch
		{
		}
		try
		{
			if (textHeight > 0.0)
			{
				try
				{
					aPechiZ3KV6.Layers.Add(tagLayer);
				}
				catch
				{
				}
				dynamic val2 = aPechiZ3KV6.ModelSpace;
				dynamic val3 = val2.AddMText(pos, 0.0, tagData);
				val3.Height = textHeight;
				val3.AttachmentPoint = attachmentPoint;
				val3.InsertionPoint = pos;
				try
				{
					val3.Rotation = angle;
				}
				catch
				{
				}
				try
				{
					val3.Layer = tagLayer;
				}
				catch
				{
				}
				try
				{
					val3.Color = entity.Color;
					return;
				}
				catch
				{
					return;
				}
			}
		}
		catch
		{
		}
	}

	public bool YGschVpTW7O(out List<double[]> list_0, int int_0 = 3, double double_0 = 25.0, string string_0 = "", double double_1 = 0.0)
	{
		list_0 = new List<double[]>();
		if (aPechiZ3KV6 == null)
		{
			return false;
		}
		try
		{
			double[] array = (double[])aPechiZ3KV6.Utility.GetPoint(Type.Missing, "\nPick first point of polygon: ");
			list_0.Add(new double[3]
			{
				array[0],
				array[1],
				0.0
			});
			while (true)
			{
				try
				{
					double[] array2 = (double[])aPechiZ3KV6.Utility.GetPoint(list_0.Last(), "\nPick next point (or press ESC to close polygon): ");
					list_0.Add(new double[3]
					{
						array2[0],
						array2[1],
						0.0
					});
				}
				catch
				{
					break;
				}
			}
			if (list_0.Count <= 2)
			{
				return false;
			}
			Y3ecGtCP6wY(list_0, int_0, double_0, string_0, double_1);
			return true;
		}
		catch
		{
			return false;
		}
	}

	public List<double[][]> S00chn0eyr8(ColumnTraceMode columnTraceMode_0, int int_0 = 6, double double_0 = 25.0, string string_0 = "", double double_1 = 0.0)
	{
		List<double[][]> list = new List<double[][]>();
		if (!((aPechiZ3KV6 == null) ? true : false))
		{
			try
			{
				string string_1 = null;
				string text = "doi tuong";
				if (columnTraceMode_0 != ColumnTraceMode.PickBlock)
				{
					if (columnTraceMode_0 != ColumnTraceMode.PickHatch)
					{
						if (columnTraceMode_0 == ColumnTraceMode.PickPolyline)
						{
							string_1 = "LWPOLYLINE,POLYLINE";
							text = "Polyline";
						}
					}
					else
					{
						string_1 = "HATCH";
						text = "Hatch";
					}
				}
				else
				{
					string_1 = "INSERT";
					text = "Block";
				}
				aPechiZ3KV6.Utility.Prompt("\nChon " + text + " cot - quet chon nhieu doi tuong roi Enter: ");
				List<object> list2 = JefchLk39H0(string_1);
				if (list2 == null || list2.Count == 0)
				{
					return list;
				}
				object obj = default;
				object obj2 = default;
				foreach (dynamic item in list2)
				{
					try
					{
						double[] array = null;
						double[] array2 = null;
						try
						{
							item.GetBoundingBox(out obj, out obj2);
							array = (double[])obj;
							array2 = (double[])obj2;
						}
						catch
						{
							string text2 = "";
							try
							{
								text2 = item.ObjectName;
							}
							catch
							{
							}
							if (text2 == "AcDbPolyline" || text2 == "AcDb2dPolyline")
							{
								double[] array3 = (double[])item.Coordinates;
								if (array3 != null && array3.Length >= 4)
								{
									double num = array3[0];
									double num2 = array3[1];
									double num3 = array3[0];
									double num4 = array3[1];
									for (int i = 1; i < array3.Length / 2; i++)
									{
										double num5 = array3[i * 2];
										double num6 = array3[i * 2 + 1];
										if (!(num5 >= num))
										{
											num = num5;
										}
										if (!(num5 <= num3))
										{
											num3 = num5;
										}
										if (!(num6 >= num2))
										{
											num2 = num6;
										}
										if (!(num6 <= num4))
										{
											num4 = num6;
										}
									}
									array = new double[3] { num, num2, 0.0 };
									array2 = new double[3] { num3, num4, 0.0 };
								}
							}
						}
						if (array != null && array2 != null)
						{
							double[] array4 = new double[3]
							{
								array[0],
								array[1],
								0.0
							};
							double[] array5 = new double[3]
							{
								array2[0],
								array2[1],
								0.0
							};
							list.Add(new double[2][] { array4, array5 });
							double value = Math.Round(Math.Abs(array2[0] - array[0]));
							double value2 = Math.Round(Math.Abs(array2[1] - array[1]));
							string string_2 = ((!string_0.StartsWith("Floor") && !string_0.Contains("San")) ? $"{value}x{value2}" : (string_0 ?? ""));
							List<double[]> list3 = new List<double[]>();
							list3.Add(new double[3]
							{
								array[0],
								array[1],
								0.0
							});
							list3.Add(new double[3]
							{
								array2[0],
								array[1],
								0.0
							});
							list3.Add(new double[3]
							{
								array2[0],
								array2[1],
								0.0
							});
							list3.Add(new double[3]
							{
								array[0],
								array2[1],
								0.0
							});
							List<double[]> list_ = list3;
							Y3ecGtCP6wY(list_, int_0, double_0, string_2, double_1);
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
			return list;
		}
		return list;
	}

	public List<CadPileData> s2Kchs2r3ip(PileTraceMode pileTraceMode_0, int int_0 = 3, double double_0 = 25.0, string string_0 = "", double double_1 = 0.0)
	{
		List<CadPileData> list = new List<CadPileData>();
		if (!((aPechiZ3KV6 == null) ? true : false))
		{
			try
			{
				string string_1 = null;
				string text = "doi tuong";
				if (pileTraceMode_0 != PileTraceMode.PickBlock)
				{
					if (pileTraceMode_0 != PileTraceMode.PickCircle)
					{
						if (pileTraceMode_0 != PileTraceMode.PickHatch)
						{
							if (pileTraceMode_0 == PileTraceMode.PickPolyline)
							{
								string_1 = "LWPOLYLINE,POLYLINE";
								text = "Polyline";
							}
						}
						else
						{
							string_1 = "HATCH";
							text = "Hatch";
						}
					}
					else
					{
						string_1 = "CIRCLE";
						text = "Duong tron (Circle)";
					}
				}
				else
				{
					string_1 = "INSERT";
					text = "Block";
				}
				aPechiZ3KV6.Utility.Prompt("\nChon " + text + " coc - quet chon nhieu doi tuong roi Enter: ");
				List<object> list2 = JefchLk39H0(string_1);
				if (list2 == null || list2.Count == 0)
				{
					return list;
				}
				object obj = default;
				object obj2 = default;
				foreach (dynamic item in list2)
				{
					try
					{
						if (pileTraceMode_0 != PileTraceMode.PickCircle)
						{
							double[] array = null;
							double[] array2 = null;
							try
							{
								item.GetBoundingBox(out obj, out obj2);
								array = (double[])obj;
								array2 = (double[])obj2;
							}
							catch
							{
								string text2 = "";
								try
								{
									text2 = item.ObjectName;
								}
								catch
								{
								}
								if (text2 == "AcDbPolyline" || text2 == "AcDb2dPolyline")
								{
									double[] array3 = (double[])item.Coordinates;
									if (array3 != null && array3.Length >= 4)
									{
										double num = array3[0];
										double num2 = array3[1];
										double num3 = array3[0];
										double num4 = array3[1];
										for (int i = 1; i < array3.Length / 2; i++)
										{
											double num5 = array3[i * 2];
											double num6 = array3[i * 2 + 1];
											if (!(num5 >= num))
											{
												num = num5;
											}
											if (!(num5 <= num3))
											{
												num3 = num5;
											}
											if (!(num6 >= num2))
											{
												num2 = num6;
											}
											if (!(num6 <= num4))
											{
												num4 = num6;
											}
										}
										array = new double[3] { num, num2, 0.0 };
										array2 = new double[3] { num3, num4, 0.0 };
									}
								}
							}
							if (array != null && array2 != null)
							{
								double num7 = Math.Abs(array2[0] - array[0]);
								double num8 = Math.Abs(array2[1] - array[1]);
								double num9 = (array[0] + array2[0]) / 2.0;
								double num10 = (array[1] + array2[1]) / 2.0;
								list.Add(new CadPileData
								{
									Center = new double[3] { num9, num10, 0.0 },
									IsRoundPile = false,
									Width = num7,
									Depth = num8
								});
								double value = Math.Round(num7);
								double value2 = Math.Round(num8);
								string string_2 = $"{value}x{value2}";
								List<double[]> list3 = new List<double[]>();
								list3.Add(new double[3]
								{
									array[0],
									array[1],
									0.0
								});
								list3.Add(new double[3]
								{
									array2[0],
									array[1],
									0.0
								});
								list3.Add(new double[3]
								{
									array2[0],
									array2[1],
									0.0
								});
								list3.Add(new double[3]
								{
									array[0],
									array2[1],
									0.0
								});
								List<double[]> list_ = list3;
								Y3ecGtCP6wY(list_, int_0, double_0, string_2, double_1);
							}
						}
						else
						{
							double[] array4 = (double[])item.Center;
							double num11 = (double)item.Radius;
							list.Add(new CadPileData
							{
								Center = new double[3]
								{
									array4[0],
									array4[1],
									0.0
								},
								IsRoundPile = true,
								Diameter = num11 * 2.0
							});
							OOgcGzRCHGh(new double[3]
							{
								array4[0],
								array4[1],
								0.0
							}, num11, int_0, string_0, double_1);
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
			return list;
		}
		return list;
	}

	public List<List<double[]>> Q6lchHjRKJW(int int_0 = 3, double double_0 = 25.0, string string_0 = "", double double_1 = 0.0)
	{
		List<List<double[]>> list = new List<List<double[]>>();
		if (!((aPechiZ3KV6 == null) ? true : false))
		{
			try
			{
				aPechiZ3KV6.Utility.Prompt("\nChon danh sach Polyline khep kin de ve San (quet chon nhieu doi tuong roi Enter): ");
				List<object> list2 = JefchLk39H0("LWPOLYLINE,POLYLINE");
				if (list2 == null || list2.Count == 0)
				{
					return list;
				}
				foreach (dynamic item in list2)
				{
					try
					{
						double[] array = (double[])item.Coordinates;
						if (array != null && array.Length >= 6)
						{
							List<double[]> list3 = new List<double[]>();
							for (int i = 0; i < array.Length / 2; i++)
							{
								list3.Add(new double[3]
								{
									array[i * 2],
									array[i * 2 + 1],
									0.0
								});
							}
							Y3ecGtCP6wY(list3, int_0, double_0, string_0, double_1);
							list.Add(list3);
						}
					}
					catch
					{
					}
				}
				return list;
			}
			catch
			{
				return list;
			}
		}
		return list;
	}

	public bool Pp9chUqRo4n(out List<CadGridLineData> list_0)
	{
		list_0 = new List<CadGridLineData>();
		if (aPechiZ3KV6 == null)
		{
			return false;
		}
		try
		{
			aPechiZ3KV6.Utility.Prompt("\n[Revit] Quét vùng chọn hệ Lưới Trục trên AutoCAD, ấn Enter/Space sau khi chọn xong: ");
			dynamic val = null;
			string text = "HTGridSelect_" + Guid.NewGuid().ToString("N");
			try
			{
				val = aPechiZ3KV6.SelectionSets.Add(text);
				val.SelectOnScreen();
			}
			catch
			{
				return false;
			}
			if (!((val == null || val.Count == 0) ? true : false))
			{
				List<(double[], double[])> list = new List<(double[], double[])>();
				List<(double[], string)> list2 = new List<(double[], string)>();
				int num = val.Count;
				for (int i = 0; i < num; i++)
				{
					try
					{
						dynamic val2 = val.Item(i);
						string text2 = val2.ObjectName;
						if (text2.IndexOf("Line", StringComparison.OrdinalIgnoreCase) < 0 || text2.IndexOf("Polyline", StringComparison.OrdinalIgnoreCase) >= 0)
						{
							if (text2.IndexOf("Polyline", StringComparison.OrdinalIgnoreCase) >= 0 || text2.IndexOf("LWPolyline", StringComparison.OrdinalIgnoreCase) >= 0)
							{
								double[] array = val2.Coordinates;
								if (array != null && array.Length >= 4)
								{
									double[] item = new double[3]
									{
										array[0],
										array[1],
										0.0
									};
									double[] item2 = new double[3]
									{
										array[^2],
										array[^1],
										0.0
									};
									list.Add((item, item2));
								}
							}
							else if (text2.IndexOf("BlockReference", StringComparison.OrdinalIgnoreCase) < 0)
							{
								if (text2.IndexOf("Text", StringComparison.OrdinalIgnoreCase) >= 0)
								{
									string text3 = val2.TextString;
									if (!string.IsNullOrWhiteSpace(text3))
									{
										double[] item3 = val2.InsertionPoint;
										list2.Add((item3, text3.Trim()));
									}
								}
							}
							else
							{
								if (!(val2.HasAttributes ? true : false))
								{
									continue;
								}
								dynamic attributes = val2.GetAttributes();
								string text4 = null;
								foreach (dynamic item5 in attributes)
								{
									string text5 = item5.TextString;
									if (string.IsNullOrWhiteSpace(text5))
									{
										continue;
									}
									string text6 = "";
									try
									{
										text6 = item5.TagString;
									}
									catch
									{
									}
									if (text4 == null)
									{
										text4 = text5.Trim();
									}
									if (!string.IsNullOrEmpty(text6))
									{
										string text7 = text6.ToUpper();
										if (text7.Contains("TEN") || text7.Contains("TRUC") || text7.Contains("NAME") || text7.Contains("GRID") || text7.Contains("AXIS") || text7.Contains("ID"))
										{
											text4 = text5.Trim();
											break;
										}
									}
								}
								if (!string.IsNullOrEmpty(text4))
								{
									double[] item4 = val2.InsertionPoint;
									list2.Add((item4, text4));
								}
								continue;
							}
						}
						else
						{
							list.Add(((double[])(object)val2.StartPoint, (double[])(object)val2.EndPoint));
						}
					}
					catch
					{
					}
				}
				try
				{
					val.Delete();
				}
				catch
				{
				}
				foreach (var item6 in list)
				{
					string name = "TracerGrid";
					double num2 = 2000.0;
					foreach (var item7 in list2)
					{
						double num3 = item6.Item1[0] - item7.Item1[0];
						double num4 = item6.Item1[1] - item7.Item1[1];
						double val3 = Math.Sqrt(num3 * num3 + num4 * num4);
						double num5 = item6.Item2[0] - item7.Item1[0];
						double num6 = item6.Item2[1] - item7.Item1[1];
						double val4 = Math.Sqrt(num5 * num5 + num6 * num6);
						double num7 = Math.Min(val3, val4);
						if (num7 < num2)
						{
							num2 = num7;
							name = item7.Item2;
						}
					}
					list_0.Add(new CadGridLineData
					{
						StartPoint = item6.Item1,
						EndPoint = item6.Item2,
						Name = name
					});
				}
				return list_0.Count > 0;
			}
			return false;
		}
		catch
		{
			return false;
		}
	}

	public void Dispose()
	{
		if (!ONVchecKFpd)
		{
			if (aPechiZ3KV6 != null)
			{
				Marshal.ReleaseComObject(aPechiZ3KV6);
				aPechiZ3KV6 = null;
			}
			if (SAuchCrmNoc != null)
			{
				Marshal.ReleaseComObject(SAuchCrmNoc);
				SAuchCrmNoc = null;
			}
			ONVchecKFpd = true;
		}
	}

	private List<dynamic> JefchLk39H0(string string_0)
	{
		List<object> list = new List<object>();
		string text = "HT_Sel_" + Guid.NewGuid().ToString("N").Substring(0, 8);
		dynamic val = null;
		try
		{
			val = aPechiZ3KV6.SelectionSets.Add(text);
		}
		catch
		{
			try
			{
				aPechiZ3KV6.SelectionSets.Item(text).Delete();
				val = aPechiZ3KV6.SelectionSets.Add(text);
			}
			catch
			{
				return list;
			}
		}
		try
		{
			if (string.IsNullOrEmpty(string_0))
			{
				val.SelectOnScreen(Type.Missing, Type.Missing);
			}
			else
			{
				short[] array = new short[1];
				object[] array2 = new object[1] { string_0 };
				val.SelectOnScreen(array, array2);
			}
			for (int i = 0; i < val.Count; i++)
			{
				list.Add(val.Item(i));
			}
			val.Delete();
		}
		catch
		{
			try
			{
				val.Delete();
			}
			catch
			{
			}
		}
		return list;
	}

	internal static bool NymCmlrVne3NLEfubSNH()
	{
		return KX8TKArVVYslTWYy2pJY == null;
	}
}
