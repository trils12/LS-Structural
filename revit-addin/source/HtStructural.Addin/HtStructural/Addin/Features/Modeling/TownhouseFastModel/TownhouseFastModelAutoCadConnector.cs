#define TRACE
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Application.Import;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class TownhouseFastModelAutoCadConnector : IDisposable
{
	private dynamic? c44lFftcYk0;

	private dynamic? FUrlFIVNLC4;

	private bool G9IlFyTFJUb;

	[CompilerGenerated]
	private double yt4lFSln2XI = 1.0;

	internal static object cYP5OFQfj70hwbT5idpd;

	public bool IsConnected => c44lFftcYk0 != null && FUrlFIVNLC4 != null;

	public string ActiveDocumentName
	{
		get
		{
			if (!((FUrlFIVNLC4 == null) ? true : false))
			{
				try
				{
					return (string)FUrlFIVNLC4.Name;
				}
				catch
				{
					return "AutoCAD Document";
				}
			}
			return "Chưa kết nối";
		}
	}

	public double UnitScale
	{
		[CompilerGenerated]
		get
		{
			return yt4lFSln2XI;
		}
		[CompilerGenerated]
		set
		{
			yt4lFSln2XI = value;
		}
	}

	[DllImport("oleaut32.dll", PreserveSig = false)]
	private static extern void GetActiveObject(ref Guid rclsid, nint pvReserved, [MarshalAs(UnmanagedType.IUnknown)] out object ppunk);

	[DllImport("user32.dll", EntryPoint = "SetForegroundWindow")]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool uBllFZ96XAG(nint intptr_0);

	public static object? snUlFPagnRi(string string_0)
	{
		try
		{
			Type typeFromProgID = Type.GetTypeFromProgID(string_0);
			if (!(typeFromProgID == null))
			{
				Guid rclsid = typeFromProgID.GUID;
				GetActiveObject(ref rclsid, IntPtr.Zero, out object ppunk);
				return ppunk;
			}
			return null;
		}
		catch
		{
			return null;
		}
	}

	public bool fWTlFRE3oiG()
	{
		try
		{
			c44lFftcYk0 = snUlFPagnRi("AutoCAD.Application");
			if (!((c44lFftcYk0 != null) ? true : false))
			{
				return false;
			}
			FUrlFIVNLC4 = c44lFftcYk0.ActiveDocument;
			srIlFJ02ohg();
			return true;
		}
		catch
		{
			c44lFftcYk0 = null;
			FUrlFIVNLC4 = null;
			return false;
		}
	}

	public void srIlFJ02ohg()
	{
		if (c44lFftcYk0 == null)
		{
			return;
		}
		try
		{
			uBllFZ96XAG(new IntPtr((int)c44lFftcYk0.HWND));
		}
		catch
		{
		}
	}

	public List<string> zdplFDTZ18H()
	{
		List<string> list = new List<string>();
		if (!((FUrlFIVNLC4 == null && !fWTlFRE3oiG()) ? true : false))
		{
			try
			{
				dynamic val = FUrlFIVNLC4.Layers;
				int num = val.Count;
				for (int i = 0; i < num; i++)
				{
					dynamic val2 = val.Item(i);
					string text = (string)val2.Name;
					if (!string.IsNullOrWhiteSpace(text))
					{
						list.Add(text);
					}
				}
			}
			catch
			{
			}
			return list.OrderBy((string n) => n).ToList();
		}
		return list;
	}

	public bool GetPoint(string prompt, out double[]? pt)
	{
		pt = null;
		if (!((FUrlFIVNLC4 == null && !fWTlFRE3oiG()) ? true : false))
		{
			try
			{
				srIlFJ02ohg();
				dynamic point = FUrlFIVNLC4.Utility.GetPoint(Type.Missing, "\n" + prompt);
				if (point == null)
				{
					return false;
				}
				pt = new double[3]
				{
					(double)point[0] * UnitScale,
					(double)point[1] * UnitScale,
					(double)point[2] * UnitScale
				};
				return true;
			}
			catch
			{
				return false;
			}
		}
		return false;
	}

	public bool ldclFbysXOY(out double[]? p1, out double[]? p2, string string_0 = "Pick góc thứ nhất: ", string string_1 = "Pick góc đối diện: ")
	{
		p1 = null;
		p2 = null;
		if (!((FUrlFIVNLC4 == null && !fWTlFRE3oiG()) ? true : false))
		{
			try
			{
				srIlFJ02ohg();
				dynamic point = FUrlFIVNLC4.Utility.GetPoint(Type.Missing, "\n" + string_0);
				if (point == null)
				{
					return false;
				}
				dynamic corner = FUrlFIVNLC4.Utility.GetCorner(point, "\n" + string_1);
				if (!((corner == null) ? true : false))
				{
					p1 = new double[3]
					{
						(double)point[0] * UnitScale,
						(double)point[1] * UnitScale,
						0.0
					};
					p2 = new double[3]
					{
						(double)corner[0] * UnitScale,
						(double)corner[1] * UnitScale,
						0.0
					};
					return true;
				}
				return false;
			}
			catch
			{
				return false;
			}
		}
		return false;
	}

	private List<dynamic> XMLlFvcBMhe(string? string_0, double[]? double_1, double[]? double_2, string? string_1 = null)
	{
		List<object> list = new List<object>();
		if (!((FUrlFIVNLC4 == null) ? true : false))
		{
			string text = "HT_SS_" + Guid.NewGuid().ToString("N").Substring(0, 8);
			dynamic val = null;
			try
			{
				try
				{
					val = FUrlFIVNLC4.SelectionSets.Add(text);
				}
				catch
				{
					try
					{
						FUrlFIVNLC4.SelectionSets.Item(text).Delete();
					}
					catch
					{
					}
					val = FUrlFIVNLC4.SelectionSets.Add(text);
				}
				List<short> list2 = new List<short>();
				List<object> list3 = new List<object>();
				if (!string.IsNullOrWhiteSpace(string_0) && string_0 != "-- Không chọn --")
				{
					list2.Add(8);
					list3.Add(string_0);
				}
				if (!string.IsNullOrWhiteSpace(string_1))
				{
					list2.Add(0);
					list3.Add(string_1);
				}
				short[] array = ((list2.Count <= 0) ? null : list2.ToArray());
				object[] array2 = ((list3.Count <= 0) ? null : list3.ToArray());
				if (double_1 == null || double_2 == null)
				{
					if (array != null)
					{
						val.Select(5, Type.Missing, Type.Missing, array, array2);
					}
					else
					{
						val.Select(5);
					}
				}
				else
				{
					double num = ((UnitScale <= 0.0) ? 1.0 : (1.0 / UnitScale));
					double num2 = Math.Min(double_1[0], double_2[0]) * num;
					double num3 = Math.Max(double_1[0], double_2[0]) * num;
					double num4 = Math.Min(double_1[1], double_2[1]) * num;
					double num5 = Math.Max(double_1[1], double_2[1]) * num;
					double[] array3 = new double[3] { num2, num4, 0.0 };
					double[] array4 = new double[3] { num3, num5, 0.0 };
					if (array == null)
					{
						val.Select(1, array3, array4);
					}
					else
					{
						val.Select(1, array3, array4, array, array2);
					}
				}
				int num6 = val.Count;
				for (int i = 0; i < num6; i++)
				{
					try
					{
						list.Add(val.Item(i));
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
			}
			catch (Exception value)
			{
				Trace.WriteLine($"[TownhouseAutoCadService] GetEntities error: {value}");
				try
				{
					if (val != null)
					{
						val.Delete();
					}
				}
				catch
				{
				}
			}
			return list;
		}
		return list;
	}

	public List<CadGridLine> CTDlFBCa3EG(string? string_0, double[]? double_1, double[]? double_2, double[]? double_3)
	{
		List<CadGridLine> list = new List<CadGridLine>();
		if (!((FUrlFIVNLC4 == null && !fWTlFRE3oiG()) ? true : false))
		{
			try
			{
				double num = ((double_1 != null && double_1.Length >= 2) ? double_1[0] : 0.0);
				double num2 = ((double_1 != null && double_1.Length >= 2) ? double_1[1] : 0.0);
				List<(DraftPoint, DraftPoint)> list2 = new List<(DraftPoint, DraftPoint)>();
				List<(DraftPoint, string)> list3 = new List<(DraftPoint, string)>();
				foreach (dynamic item in XMLlFvcBMhe(string_0, double_2, double_3, "LINE,LWPOLYLINE,POLYLINE"))
				{
					try
					{
						string text = (string)item.ObjectName;
						if (text.IndexOf("Line", StringComparison.OrdinalIgnoreCase) < 0 || text.IndexOf("Polyline", StringComparison.OrdinalIgnoreCase) >= 0)
						{
							if (text.IndexOf("Polyline", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("LWPolyline", StringComparison.OrdinalIgnoreCase) >= 0)
							{
								double[] array = (double[])item.Coordinates;
								if (array != null && array.Length >= 4)
								{
									double num3 = array[0] * UnitScale;
									double num4 = array[1] * UnitScale;
									double num5 = array[^2] * UnitScale;
									double num6 = array[^1] * UnitScale;
									list2.Add((new DraftPoint(num3 - num, num4 - num2), new DraftPoint(num5 - num, num6 - num2)));
								}
							}
						}
						else
						{
							dynamic val = item.StartPoint;
							dynamic val2 = item.EndPoint;
							double num7 = (double)val[0] * UnitScale;
							double num8 = (double)val[1] * UnitScale;
							double num9 = (double)val2[0] * UnitScale;
							double num10 = (double)val2[1] * UnitScale;
							list2.Add((new DraftPoint(num7 - num, num8 - num2), new DraftPoint(num9 - num, num10 - num2)));
						}
					}
					catch
					{
					}
				}
				foreach (dynamic item2 in XMLlFvcBMhe(null, double_2, double_3, "TEXT,MTEXT,INSERT"))
				{
					try
					{
						string text2 = (string)item2.ObjectName;
						if (text2.IndexOf("Text", StringComparison.OrdinalIgnoreCase) < 0)
						{
							bool flag;
							if (!(((flag = text2.IndexOf("BlockReference", StringComparison.OrdinalIgnoreCase) >= 0) ? (flag & item2.HasAttributes) : ((object)flag)) ? true : false))
							{
								continue;
							}
							dynamic attributes = item2.GetAttributes();
							foreach (dynamic item3 in attributes)
							{
								string text3 = (string)item3.TextString;
								if (!string.IsNullOrWhiteSpace(text3))
								{
									dynamic val3 = item2.InsertionPoint;
									double num11 = (double)val3[0] * UnitScale;
									double num12 = (double)val3[1] * UnitScale;
									list3.Add((new DraftPoint(num11 - num, num12 - num2), text3.Trim()));
									break;
								}
							}
							continue;
						}
						string text4 = (string)item2.TextString;
						if (!string.IsNullOrWhiteSpace(text4))
						{
							dynamic val4 = item2.InsertionPoint;
							double num13 = (double)val4[0] * UnitScale;
							double num14 = (double)val4[1] * UnitScale;
							list3.Add((new DraftPoint(num13 - num, num14 - num2), text4.Trim()));
						}
					}
					catch
					{
					}
				}
				int num15 = 1;
				foreach (var item4 in list2)
				{
					double num16 = Math.Abs(item4.Item2.X - item4.Item1.X);
					double num17 = Math.Abs(item4.Item2.Y - item4.Item1.Y);
					if (!(num16 >= 100.0) && num17 < 100.0)
					{
						continue;
					}
					bool flag2;
					double num18 = ((!(flag2 = num16 <= num17 * 0.3)) ? ((item4.Item1.Y + item4.Item2.Y) * 0.5) : ((item4.Item1.X + item4.Item2.X) * 0.5));
					string name = ((!flag2) ? ((char)(65 + num15 - 1)).ToString() : num15.ToString());
					double num19 = 2500.0;
					foreach (var item5 in list3)
					{
						double val5 = item5.Item1.ED3lgIV0hQa(item4.Item1);
						double val6 = item5.Item1.ED3lgIV0hQa(item4.Item2);
						double num20 = Math.Min(val5, val6);
						if (num20 < num19)
						{
							num19 = num20;
							name = item5.Item2;
						}
					}
					list.Add(new CadGridLine
					{
						Name = name,
						Start = item4.Item1,
						End = item4.Item2,
						IsXAxis = flag2,
						PositionMm = Math.Round(num18 / 10.0) * 10.0
					});
					num15++;
				}
			}
			catch
			{
			}
			return list;
		}
		return list;
	}

	public List<CadColumnRect> FQMlFGAkdeL(string? string_0, double[]? double_1, double[]? double_2, double[]? double_3)
	{
		List<CadColumnRect> list = new List<CadColumnRect>();
		if (!((FUrlFIVNLC4 == null && !fWTlFRE3oiG()) ? true : false))
		{
			try
			{
				double num = ((double_1 != null && double_1.Length >= 2) ? double_1[0] : 0.0);
				double num2 = ((double_1 != null && double_1.Length >= 2) ? double_1[1] : 0.0);
				object obj = default;
				object obj2 = default;
				object obj3 = default;
				object obj4 = default;
				foreach (dynamic item in XMLlFvcBMhe(string_0, double_2, double_3, "LWPOLYLINE,POLYLINE,HATCH,INSERT"))
				{
					try
					{
						string text = (string)item.ObjectName;
						if (text.IndexOf("Polyline", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("LWPolyline", StringComparison.OrdinalIgnoreCase) >= 0)
						{
							bool flag = (bool)item.Closed;
							double[] array = (double[])item.Coordinates;
							if (flag && array != null && array.Length >= 6)
							{
								List<DraftPoint> list2 = new List<DraftPoint>();
								int num3 = ((array.Length % 2 != 0) ? 3 : 2);
								for (int i = 0; i < array.Length; i += num3)
								{
									list2.Add(new DraftPoint(array[i] * UnitScale, array[i + 1] * UnitScale));
								}
								double num4 = list2.Min((DraftPoint p) => p.X);
								double num5 = list2.Max((DraftPoint p) => p.X);
								double num6 = list2.Min((DraftPoint p) => p.Y);
								double num7 = list2.Max((DraftPoint p) => p.Y);
								double num8 = Math.Round(Math.Abs(num5 - num4) / 10.0) * 10.0;
								double num9 = Math.Round(Math.Abs(num7 - num6) / 10.0) * 10.0;
								if (num8 >= 100.0 && num8 <= 2000.0 && num9 >= 100.0 && num9 <= 2000.0)
								{
									double num10 = (num4 + num5) * 0.5;
									double num11 = (num6 + num7) * 0.5;
									list.Add(new CadColumnRect
									{
										Location = new DraftPoint(num10 - num, num11 - num2),
										WidthMm = num8,
										DepthMm = num9,
										RotationDegrees = 0.0
									});
								}
							}
						}
						else if (text.IndexOf("Hatch", StringComparison.OrdinalIgnoreCase) < 0)
						{
							if (text.IndexOf("BlockReference", StringComparison.OrdinalIgnoreCase) >= 0)
							{
								item.GetBoundingBox(out obj, out obj2);
								double[] array2 = (double[])obj;
								double[] array3 = (double[])obj2;
								double num12 = array2[0] * UnitScale;
								double num13 = array2[1] * UnitScale;
								double num14 = array3[0] * UnitScale;
								double num15 = array3[1] * UnitScale;
								double num16 = Math.Round(Math.Abs(num14 - num12) / 10.0) * 10.0;
								double num17 = Math.Round(Math.Abs(num15 - num13) / 10.0) * 10.0;
								if (num16 >= 100.0 && num16 <= 2000.0 && num17 >= 100.0 && num17 <= 2000.0)
								{
									double num18 = (num12 + num14) * 0.5;
									double num19 = (num13 + num15) * 0.5;
									double value = (double)item.Rotation * 180.0 / Math.PI;
									list.Add(new CadColumnRect
									{
										Location = new DraftPoint(num18 - num, num19 - num2),
										WidthMm = num16,
										DepthMm = num17,
										RotationDegrees = Math.Round(value, 1)
									});
								}
							}
						}
						else
						{
							item.GetBoundingBox(out obj3, out obj4);
							double[] array4 = (double[])obj3;
							double[] array5 = (double[])obj4;
							double num20 = array4[0] * UnitScale;
							double num21 = array4[1] * UnitScale;
							double num22 = array5[0] * UnitScale;
							double num23 = array5[1] * UnitScale;
							double num24 = Math.Round(Math.Abs(num22 - num20) / 10.0) * 10.0;
							double num25 = Math.Round(Math.Abs(num23 - num21) / 10.0) * 10.0;
							if (num24 >= 100.0 && num24 <= 2000.0 && num25 >= 100.0 && num25 <= 2000.0)
							{
								double num26 = (num20 + num22) * 0.5;
								double num27 = (num21 + num23) * 0.5;
								list.Add(new CadColumnRect
								{
									Location = new DraftPoint(num26 - num, num27 - num2),
									WidthMm = num24,
									DepthMm = num25,
									RotationDegrees = 0.0
								});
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
			List<CadColumnRect> list3 = new List<CadColumnRect>();
			{
				foreach (CadColumnRect rHkJ2MfIBVA in list)
				{
					if (!list3.Any((CadColumnRect m) => m.Location.ED3lgIV0hQa(rHkJ2MfIBVA.Location) <= 150.0))
					{
						list3.Add(rHkJ2MfIBVA);
					}
				}
				return list3;
			}
		}
		return list;
	}

	public List<CadWallLine> tl7lFh2nFPW(string? string_0, double[]? double_1, double[]? double_2, double[]? double_3)
	{
		List<CadWallLine> list = new List<CadWallLine>();
		if (!((FUrlFIVNLC4 == null && !fWTlFRE3oiG()) ? true : false))
		{
			try
			{
				double num = ((double_1 != null && double_1.Length >= 2) ? double_1[0] : 0.0);
				double num2 = ((double_1 != null && double_1.Length >= 2) ? double_1[1] : 0.0);
				foreach (dynamic item in XMLlFvcBMhe(string_0, double_2, double_3, "LINE,LWPOLYLINE,POLYLINE"))
				{
					try
					{
						string text = (string)item.ObjectName;
						if (text.IndexOf("Line", StringComparison.OrdinalIgnoreCase) < 0 || text.IndexOf("Polyline", StringComparison.OrdinalIgnoreCase) >= 0)
						{
							if (text.IndexOf("Polyline", StringComparison.OrdinalIgnoreCase) < 0 && text.IndexOf("LWPolyline", StringComparison.OrdinalIgnoreCase) < 0)
							{
								continue;
							}
							double[] array = (double[])item.Coordinates;
							if (array != null && array.Length >= 4)
							{
								int num3 = ((array.Length % 2 != 0) ? 3 : 2);
								int num4 = array.Length / num3;
								for (int i = 0; i < num4 - 1; i++)
								{
									double num5 = array[i * num3] * UnitScale;
									double num6 = array[i * num3 + 1] * UnitScale;
									double num7 = array[(i + 1) * num3] * UnitScale;
									double num8 = array[(i + 1) * num3 + 1] * UnitScale;
									list.Add(new CadWallLine
									{
										Start = new DraftPoint(num5 - num, num6 - num2),
										End = new DraftPoint(num7 - num, num8 - num2),
										ThicknessMm = 220.0
									});
								}
							}
							continue;
						}
						dynamic val = item.StartPoint;
						dynamic val2 = item.EndPoint;
						double num9 = (double)val[0] * UnitScale;
						double num10 = (double)val[1] * UnitScale;
						double num11 = (double)val2[0] * UnitScale;
						double num12 = (double)val2[1] * UnitScale;
						list.Add(new CadWallLine
						{
							Start = new DraftPoint(num9 - num, num10 - num2),
							End = new DraftPoint(num11 - num, num12 - num2),
							ThicknessMm = 220.0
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
			return list;
		}
		return list;
	}

	public List<DraftPoint> WXAlFwOhiV4(string? string_0, double[]? double_1, double[]? double_2, double[]? double_3)
	{
		List<DraftPoint> result = new List<DraftPoint>();
		if (!((FUrlFIVNLC4 == null && !fWTlFRE3oiG()) ? true : false))
		{
			try
			{
				double num = ((double_1 != null && double_1.Length >= 2) ? double_1[0] : 0.0);
				double num2 = ((double_1 != null && double_1.Length >= 2) ? double_1[1] : 0.0);
				foreach (dynamic item in XMLlFvcBMhe(string_0, double_2, double_3, "LWPOLYLINE,POLYLINE"))
				{
					try
					{
						double[] array = (double[])item.Coordinates;
						if (array != null && array.Length >= 6)
						{
							int num3 = ((array.Length % 2 != 0) ? 3 : 2);
							int num4 = array.Length / num3;
							List<DraftPoint> list = new List<DraftPoint>();
							for (int i = 0; i < num4; i++)
							{
								double num5 = array[i * num3] * UnitScale;
								double num6 = array[i * num3 + 1] * UnitScale;
								list.Add(new DraftPoint(num5 - num, num6 - num2));
							}
							if (list.Count >= 3)
							{
								result = list;
								break;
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
			return result;
		}
		return result;
	}

	public List<CadLevelInfo> WyMlFQN66A3(double[]? double_1, double[]? double_2)
	{
		List<CadLevelInfo> list = new List<CadLevelInfo>();
		if (!((FUrlFIVNLC4 == null && !fWTlFRE3oiG()) ? true : false))
		{
			try
			{
				Regex regex = new Regex("([+-]?\\d+[\\.,]\\d{2,3})", RegexOptions.Compiled);
				Regex regex2 = new Regex("(TẦNG\\s*\\d+|TẦNG\\s*LỬNG|TẦNG\\s*TRỆT|TẦNG\\s*HẦM|TẦNG\\s*TUM|MÁI|SÂN\\s*THƯỢNG|ĐỈNH\\s*MÁI|LEVEL\\s*\\d+|FL\\d+|STORY\\s*\\d+)", RegexOptions.IgnoreCase | RegexOptions.Compiled);
				List<(string, double, double)> list2 = new List<(string, double, double)>();
				foreach (dynamic item4 in XMLlFvcBMhe(null, double_1, double_2, "TEXT,MTEXT"))
				{
					try
					{
						string text = (string)item4.TextString;
						if (string.IsNullOrWhiteSpace(text))
						{
							continue;
						}
						dynamic val = item4.InsertionPoint;
						double item = (double)val[1] * UnitScale;
						Match match = regex.Match(text);
						if (match.Success && double.TryParse(match.Groups[1].Value.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
						{
							double item2 = Math.Round(result * 1000.0);
							if (!(Math.Abs(result) <= 50.0))
							{
								item2 = result;
							}
							string item3 = "";
							Match match2 = regex2.Match(text);
							if (match2.Success)
							{
								item3 = match2.Groups[1].Value.Trim();
							}
							list2.Add((item3, item2, item));
						}
					}
					catch
					{
					}
				}
				List<(string name, double elevMm, double cadY)> list3 = list2.OrderBy(((string name, double elevMm, double cadY) e) => e.elevMm).GroupBy(((string name, double elevMm, double cadY) e) => e.elevMm).Select((IGrouping<double, (string name, double elevMm, double cadY)> g) => g.First())
					.ToList();
				int num = 1;
				foreach (var item5 in list3)
				{
					string text2;
					if (!string.IsNullOrEmpty(item5.name))
					{
						(text2, _, _) = item5;
					}
					else
					{
						text2 = $"Tầng {num}";
					}
					string name = text2;
					list.Add(new CadLevelInfo
					{
						Name = name,
						ElevationMm = item5.elevMm
					});
					num++;
				}
			}
			catch
			{
			}
			return list;
		}
		return list;
	}

	public static (byte, byte, byte) VIhlF6NTL0C(int int_0)
	{
		switch (int_0)
		{
		case 170:
			return (0, 0, byte.MaxValue);
		case 50:
			return (byte.MaxValue, byte.MaxValue, 0);
		case 11:
			return (byte.MaxValue, 127, 127);
		case 30:
			return (byte.MaxValue, 127, 0);
		case 70:
			return (127, byte.MaxValue, 0);
		case 90:
			return (0, byte.MaxValue, 0);
		case 130:
			return (0, byte.MaxValue, byte.MaxValue);
		case 150:
			return (0, 127, byte.MaxValue);
		case 210:
			return (byte.MaxValue, 0, byte.MaxValue);
		case 255:
			return (byte.MaxValue, byte.MaxValue, byte.MaxValue);
		case 1:
			return (byte.MaxValue, 68, 68);
		case 2:
			return (byte.MaxValue, 235, 59);
		case 3:
			return (76, 175, 80);
		case 4:
			return (0, 229, byte.MaxValue);
		case 5:
			return (41, 121, byte.MaxValue);
		case 6:
			return (byte.MaxValue, 64, 129);
		case 7:
			return (220, 225, 230);
		case 8:
			return (120, 144, 156);
		case 9:
			return (176, 190, 197);
		case 10:
			return (byte.MaxValue, 0, 0);
		case 250:
			return (51, 51, 51);
		case 251:
			return (91, 91, 91);
		case 252:
			return (132, 132, 132);
		case 253:
			return (173, 173, 173);
		case 254:
			return (214, 214, 214);
		default:
			if (int_0 < 10 || int_0 > 249)
			{
				return (148, 163, 184);
			}
			return MCvlFrXb3J1((double)((int_0 - 10) / 10) * 15.0, 0.85, 0.95);
		}
	}

	private static (byte, byte, byte) MCvlFrXb3J1(double double_1, double double_2, double double_3)
	{
		int num = (int)Math.Floor(double_1 / 60.0) % 6;
		double num2 = double_1 / 60.0 - Math.Floor(double_1 / 60.0);
		double_3 *= 255.0;
		byte b = (byte)double_3;
		byte b2 = (byte)(double_3 * (1.0 - double_2));
		byte b3 = (byte)(double_3 * (1.0 - num2 * double_2));
		byte b4 = (byte)(double_3 * (1.0 - (1.0 - num2) * double_2));
		return num switch
		{
			4 => (b4, b2, b), 
			0 => (b, b4, b2), 
			1 => (b3, b, b2), 
			2 => (b2, b, b4), 
			3 => (b2, b3, b), 
			_ => (b, b2, b3), 
		};
	}

	public CadUnderlayData? dh5lFX63FcN(string levelName, double[]? double_1, double[]? double_2, double[]? double_3)
	{
		if (!((FUrlFIVNLC4 == null && !fWTlFRE3oiG()) ? true : false))
		{
			List<CadEntity> list = new List<CadEntity>();
			Dictionary<string, TownhouseFastModelCadLayerItem> dictionary = new Dictionary<string, TownhouseFastModelCadLayerItem>(StringComparer.OrdinalIgnoreCase);
			try
			{
				double num = ((double_1 == null || double_1.Length == 0) ? 0.0 : double_1[0]);
				double num2 = ((double_1 != null && double_1.Length > 1) ? double_1[1] : 0.0);
				Dictionary<string, (byte, byte, byte)> dictionary2 = new Dictionary<string, (byte, byte, byte)>(StringComparer.OrdinalIgnoreCase);
				try
				{
					dynamic val = FUrlFIVNLC4.Layers;
					int num3 = val.Count;
					for (int i = 0; i < num3; i++)
					{
						dynamic val2 = val.Item(i);
						string key = (string)val2.Name;
						int int_ = 7;
						try
						{
							int_ = (int)val2.Color;
						}
						catch
						{
						}
						dictionary2[key] = VIhlF6NTL0C(int_);
					}
				}
				catch
				{
				}
				List<dynamic> list2 = XMLlFvcBMhe(null, double_2, double_3);
				int num4 = 1;
				object obj13 = default;
				object obj14 = default;
				foreach (dynamic item in list2)
				{
					try
					{
						string text = "";
						try
						{
							text = (string)item.ObjectName;
						}
						catch
						{
						}
						string text2 = "0";
						try
						{
							text2 = (string)item.Layer;
						}
						catch
						{
						}
						int num5 = 256;
						try
						{
							num5 = (int)item.Color;
						}
						catch
						{
						}
						(byte, byte, byte) tuple;
						if (num5 != 256 && num5 != 0)
						{
							tuple = VIhlF6NTL0C(num5);
						}
						else
						{
							tuple = ((byte, byte, byte))((!dictionary2.TryGetValue(text2, out var value)) ? (148, 163, 184) : (((int, int, int))value));
						}
						if (text.IndexOf("BlockReference", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Insert", StringComparison.OrdinalIgnoreCase) >= 0)
						{
							ExtractBlockReferenceEntities(item, num, num2, dictionary2, list, dictionary, ref num4, 0);
							continue;
						}
						CadEntity cadEntity = null;
						if (text.IndexOf("Line", StringComparison.OrdinalIgnoreCase) < 0 || text.IndexOf("Polyline", StringComparison.OrdinalIgnoreCase) >= 0)
						{
							if (text.IndexOf("Polyline", StringComparison.OrdinalIgnoreCase) < 0)
							{
								if (text.IndexOf("Circle", StringComparison.OrdinalIgnoreCase) < 0)
								{
									if (text.IndexOf("Arc", StringComparison.OrdinalIgnoreCase) < 0)
									{
										if (text.IndexOf("Ellipse", StringComparison.OrdinalIgnoreCase) < 0)
										{
											if (text.IndexOf("Solid", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Trace", StringComparison.OrdinalIgnoreCase) >= 0)
											{
												try
												{
													dynamic val3 = item.Coordinate(0);
													dynamic val4 = item.Coordinate(1);
													dynamic val5 = item.Coordinate(2);
													dynamic val6 = item.Coordinate(3);
													DraftPoint draftPoint2 = new DraftPoint((double)val3[0] * UnitScale - num, (double)val3[1] * UnitScale - num2);
													DraftPoint draftPoint3 = new DraftPoint((double)val4[0] * UnitScale - num, (double)val4[1] * UnitScale - num2);
													DraftPoint draftPoint4 = new DraftPoint((double)val5[0] * UnitScale - num, (double)val5[1] * UnitScale - num2);
													DraftPoint draftPoint5 = new DraftPoint((double)val6[0] * UnitScale - num, (double)val6[1] * UnitScale - num2);
													cadEntity = new CadEntity($"CAD_{num4++}", CadEntityType.Hatch, text2, tuple.Item1, tuple.Item2, tuple.Item3, num5, new DraftPoint[4] { draftPoint2, draftPoint3, draftPoint5, draftPoint4 }, bool_2: true);
												}
												catch
												{
												}
											}
											else if (text.IndexOf("Hatch", StringComparison.OrdinalIgnoreCase) < 0)
											{
												if (text.IndexOf("Dimension", StringComparison.OrdinalIgnoreCase) < 0)
												{
													if (text.IndexOf("Text", StringComparison.OrdinalIgnoreCase) >= 0)
													{
														string textContent = "";
														try
														{
															textContent = (string)item.TextString;
														}
														catch
														{
														}
														dynamic val7 = item.InsertionPoint;
														double double_4 = (double)val7[0] * UnitScale - num;
														double double_5 = (double)val7[1] * UnitScale - num2;
														double double_6 = (double)item.Height * UnitScale;
														double double_7 = 0.0;
														try
														{
															double_7 = (double)item.Rotation * (180.0 / Math.PI);
														}
														catch
														{
														}
														cadEntity = new CadEntity($"CAD_{num4++}", (text.IndexOf("MText", StringComparison.OrdinalIgnoreCase) < 0) ? CadEntityType.Text : CadEntityType.MText, text2, tuple.Item1, tuple.Item2, tuple.Item3, num5, new DraftPoint[1]
														{
															new DraftPoint(double_4, double_5)
														}, bool_2: false, textContent, double_6, double_7);
													}
												}
												else
												{
													try
													{
														string text3 = "";
														try
														{
															text3 = (string)item.TextOverride;
														}
														catch
														{
														}
														if (string.IsNullOrWhiteSpace(text3))
														{
															try
															{
																text3 = ((double)item.Measurement * UnitScale).ToString("F0");
															}
															catch
															{
															}
														}
														dynamic val8 = item.TextPosition;
														double double_8 = (double)val8[0] * UnitScale - num;
														double double_9 = (double)val8[1] * UnitScale - num2;
														double double_10 = 150.0;
														try
														{
															double_10 = (double)item.TextHeight * UnitScale;
														}
														catch
														{
														}
														cadEntity = new CadEntity($"CAD_{num4++}", CadEntityType.Text, text2, tuple.Item1, tuple.Item2, tuple.Item3, num5, new DraftPoint[1]
														{
															new DraftPoint(double_8, double_9)
														}, bool_2: false, text3, double_10);
													}
													catch
													{
													}
												}
											}
											else
											{
												try
												{
													item.GetBoundingBox(out obj13, out obj14);
													double[] array = (double[])obj13;
													double[] array2 = (double[])obj14;
													double double_11 = array[0] * UnitScale - num;
													double double_12 = array[1] * UnitScale - num2;
													double double_13 = array2[0] * UnitScale - num;
													double double_14 = array2[1] * UnitScale - num2;
													cadEntity = new CadEntity($"CAD_{num4++}", CadEntityType.Hatch, text2, tuple.Item1, tuple.Item2, tuple.Item3, num5, new DraftPoint[4]
													{
														new DraftPoint(double_11, double_12),
														new DraftPoint(double_13, double_12),
														new DraftPoint(double_13, double_14),
														new DraftPoint(double_11, double_14)
													}, bool_2: true);
												}
												catch
												{
												}
											}
										}
										else
										{
											dynamic val9 = item.Center;
											double num6 = (double)val9[0] * UnitScale - num;
											double num7 = (double)val9[1] * UnitScale - num2;
											dynamic val10 = item.MajorAxis;
											double num8 = Math.Sqrt((double)val10[0] * (double)val10[0] + (double)val10[1] * (double)val10[1]) * UnitScale;
											double num9 = (double)item.RadiusRatio;
											double num10 = num8 * num9;
											double num11 = Math.Atan2((double)val10[1], (double)val10[0]);
											List<DraftPoint> list3 = new List<DraftPoint>(16);
											for (int j = 0; j < 16; j++)
											{
												double num12 = (double)j * 2.0 * Math.PI / 16.0;
												double num13 = num8 * Math.Cos(num12);
												double num14 = num10 * Math.Sin(num12);
												double double_15 = num6 + (num13 * Math.Cos(num11) - num14 * Math.Sin(num11));
												double double_16 = num7 + (num13 * Math.Sin(num11) + num14 * Math.Cos(num11));
												list3.Add(new DraftPoint(double_15, double_16));
											}
											cadEntity = new CadEntity($"CAD_{num4++}", CadEntityType.Circle, text2, tuple.Item1, tuple.Item2, tuple.Item3, num5, list3, bool_2: true);
										}
									}
									else
									{
										dynamic val11 = item.Center;
										double num15 = (double)val11[0] * UnitScale - num;
										double num16 = (double)val11[1] * UnitScale - num2;
										double num17 = (double)item.Radius * UnitScale;
										double num18 = (double)item.StartAngle;
										double num19 = (double)item.EndAngle - num18;
										if (!(num19 >= 0.0))
										{
											num19 += Math.PI * 2.0;
										}
										List<DraftPoint> list4 = new List<DraftPoint>(13);
										for (int k = 0; k <= 12; k++)
										{
											double num20 = num18 + num19 * (double)k / 12.0;
											list4.Add(new DraftPoint(num15 + num17 * Math.Cos(num20), num16 + num17 * Math.Sin(num20)));
										}
										cadEntity = new CadEntity($"CAD_{num4++}", CadEntityType.Arc, text2, tuple.Item1, tuple.Item2, tuple.Item3, num5, list4);
									}
								}
								else
								{
									dynamic val12 = item.Center;
									double num21 = (double)val12[0] * UnitScale - num;
									double num22 = (double)val12[1] * UnitScale - num2;
									double num23 = (double)item.Radius * UnitScale;
									List<DraftPoint> list5 = new List<DraftPoint>(16);
									for (int l = 0; l < 16; l++)
									{
										double num24 = (double)l * 2.0 * Math.PI / 16.0;
										list5.Add(new DraftPoint(num21 + num23 * Math.Cos(num24), num22 + num23 * Math.Sin(num24)));
									}
									cadEntity = new CadEntity($"CAD_{num4++}", CadEntityType.Circle, text2, tuple.Item1, tuple.Item2, tuple.Item3, num5, list5, bool_2: true);
								}
							}
							else
							{
								dynamic val13 = item.Coordinates;
								bool bool_ = false;
								try
								{
									bool_ = (bool)item.Closed;
								}
								catch
								{
								}
								int num25 = val13.Length;
								List<DraftPoint> list6 = new List<DraftPoint>();
								int num26 = ((text.IndexOf("2d", StringComparison.OrdinalIgnoreCase) < 0 && text.IndexOf("3d", StringComparison.OrdinalIgnoreCase) < 0) ? 2 : 3);
								for (int m = 0; m < num25; m += num26)
								{
									double double_17 = (double)val13[m] * UnitScale - num;
									double double_18 = (double)val13[m + 1] * UnitScale - num2;
									list6.Add(new DraftPoint(double_17, double_18));
								}
								if (list6.Count >= 2)
								{
									cadEntity = new CadEntity($"CAD_{num4++}", CadEntityType.Polyline, text2, tuple.Item1, tuple.Item2, tuple.Item3, num5, list6, bool_);
								}
							}
						}
						else
						{
							dynamic val14 = item.StartPoint;
							dynamic val15 = item.EndPoint;
							double double_19 = (double)val14[0] * UnitScale - num;
							double double_20 = (double)val14[1] * UnitScale - num2;
							double double_21 = (double)val15[0] * UnitScale - num;
							double double_22 = (double)val15[1] * UnitScale - num2;
							cadEntity = new CadEntity($"CAD_{num4++}", CadEntityType.Line, text2, tuple.Item1, tuple.Item2, tuple.Item3, num5, new DraftPoint[2]
							{
								new DraftPoint(double_19, double_20),
								new DraftPoint(double_21, double_22)
							});
						}
						if (cadEntity != null)
						{
							jc4lF0aJyQr(cadEntity, list, dictionary);
						}
					}
					catch
					{
					}
				}
				List<TownhouseFastModelCadLayerItem> ireadOnlyList_ = (from townhouseFastModelCadLayerItem2 in dictionary.Values
					orderby (townhouseFastModelCadLayerItem2.RectangleCount > 0) ? 1 : 0 descending, townhouseFastModelCadLayerItem2.TotalCount descending
					select townhouseFastModelCadLayerItem2).ToList();
				return new CadUnderlayData(levelName, double_1, double_2, double_3, list, ireadOnlyList_);
			}
			catch
			{
				return null;
			}
		}
		return null;
	}

	private void ExtractBlockReferenceEntities(dynamic blockRef, double bpX, double bpY, Dictionary<string, (byte R, byte G, byte B)> docLayerColors, List<CadEntity> entities, Dictionary<string, TownhouseFastModelCadLayerItem> layerMap, ref int entityCounter, int depth)
	{
		if (depth > 4)
		{
			return;
		}
		try
		{
			string text = "";
			try
			{
				text = (string)blockRef.Name;
			}
			catch
			{
			}
			if (string.IsNullOrWhiteSpace(text))
			{
				return;
			}
			dynamic val = blockRef.InsertionPoint;
			double G7PJ2c4Ye51 = (double)val[0] * UnitScale;
			double AVBJ2TC5GAb = (double)val[1] * UnitScale;
			double wCaJ2NSbxFd = 0.0;
			try
			{
				wCaJ2NSbxFd = (double)blockRef.Rotation;
			}
			catch
			{
			}
			double jxJJ2mHb0oH = 1.0;
			double b6xJ2jKNKP0 = 1.0;
			try
			{
				jxJJ2mHb0oH = (double)blockRef.XScaleFactor;
			}
			catch
			{
			}
			try
			{
				b6xJ2jKNKP0 = (double)blockRef.YScaleFactor;
			}
			catch
			{
			}
			string text2 = "0";
			try
			{
				text2 = (string)blockRef.Layer;
			}
			catch
			{
			}
			int num = 256;
			try
			{
				num = (int)blockRef.Color;
			}
			catch
			{
			}
			(byte, byte, byte) tuple;
			if (num != 256 && num != 0)
			{
				tuple = VIhlF6NTL0C(num);
			}
			else
			{
				tuple = ((byte, byte, byte))(docLayerColors.TryGetValue(text2, out (byte, byte, byte) value) ? (((int, int, int))value) : (148, 163, 184));
			}
			dynamic val2 = FUrlFIVNLC4.Blocks;
			dynamic val3 = null;
			try
			{
				val3 = val2.Item(text);
			}
			catch
			{
			}
			if (!((val3 == null) ? true : false))
			{
				int num2 = 0;
				try
				{
					num2 = val3.Count;
				}
				catch
				{
				}
				object obj13 = default;
				object obj14 = default;
				for (int i = 0; i < num2; i++)
				{
					try
					{
						dynamic val4 = val3.Item(i);
						string text3 = "";
						try
						{
							text3 = (string)val4.ObjectName;
						}
						catch
						{
						}
						string text4 = text2;
						try
						{
							string text5 = (string)val4.Layer;
							if (!string.Equals(text5, "0", StringComparison.OrdinalIgnoreCase))
							{
								text4 = text5;
							}
						}
						catch
						{
						}
						int num3 = 256;
						try
						{
							num3 = (int)val4.Color;
						}
						catch
						{
						}
						(byte, byte, byte) tuple2;
						if (num3 != 0)
						{
							if (num3 != 256)
							{
								tuple2 = VIhlF6NTL0C(num3);
							}
							else
							{
								tuple2 = (docLayerColors.TryGetValue(text4, out (byte, byte, byte) value2) ? value2 : tuple);
							}
						}
						else
						{
							tuple2 = tuple;
						}
						CadEntity cadEntity = null;
						if (text3.IndexOf("Line", StringComparison.OrdinalIgnoreCase) < 0 || text3.IndexOf("Polyline", StringComparison.OrdinalIgnoreCase) >= 0)
						{
							if (text3.IndexOf("Polyline", StringComparison.OrdinalIgnoreCase) < 0)
							{
								if (text3.IndexOf("Circle", StringComparison.OrdinalIgnoreCase) < 0)
								{
									if (text3.IndexOf("Arc", StringComparison.OrdinalIgnoreCase) < 0)
									{
										if (text3.IndexOf("Solid", StringComparison.OrdinalIgnoreCase) >= 0 || text3.IndexOf("Trace", StringComparison.OrdinalIgnoreCase) >= 0)
										{
											try
											{
												dynamic val5 = val4.Coordinate(0);
												dynamic val6 = val4.Coordinate(1);
												dynamic val7 = val4.Coordinate(2);
												dynamic val8 = val4.Coordinate(3);
												DraftPoint draftPoint2 = TQ7lF2PZIH8((double)val5[0] * UnitScale, (double)val5[1] * UnitScale);
												DraftPoint draftPoint3 = TQ7lF2PZIH8((double)val6[0] * UnitScale, (double)val6[1] * UnitScale);
												DraftPoint draftPoint4 = TQ7lF2PZIH8((double)val7[0] * UnitScale, (double)val7[1] * UnitScale);
												DraftPoint draftPoint5 = TQ7lF2PZIH8((double)val8[0] * UnitScale, (double)val8[1] * UnitScale);
												cadEntity = new CadEntity($"CAD_{entityCounter++}", CadEntityType.Hatch, text4, tuple2.Item1, tuple2.Item2, tuple2.Item3, num3, new DraftPoint[4] { draftPoint2, draftPoint3, draftPoint5, draftPoint4 }, bool_2: true);
											}
											catch
											{
											}
										}
										else if (text3.IndexOf("Hatch", StringComparison.OrdinalIgnoreCase) < 0)
										{
											if (text3.IndexOf("BlockReference", StringComparison.OrdinalIgnoreCase) >= 0 || text3.IndexOf("Insert", StringComparison.OrdinalIgnoreCase) >= 0)
											{
												ExtractBlockReferenceEntities(val4, bpX, bpY, docLayerColors, entities, layerMap, ref entityCounter, depth + 1);
											}
										}
										else
										{
											try
											{
												val4.GetBoundingBox(out obj13, out obj14);
												double[] array = (double[])obj13;
												double[] array2 = (double[])obj14;
												DraftPoint draftPoint6 = TQ7lF2PZIH8(array[0] * UnitScale, array[1] * UnitScale);
												DraftPoint draftPoint7 = TQ7lF2PZIH8(array2[0] * UnitScale, array[1] * UnitScale);
												DraftPoint draftPoint8 = TQ7lF2PZIH8(array2[0] * UnitScale, array2[1] * UnitScale);
												DraftPoint draftPoint9 = TQ7lF2PZIH8(array[0] * UnitScale, array2[1] * UnitScale);
												cadEntity = new CadEntity($"CAD_{entityCounter++}", CadEntityType.Hatch, text4, tuple2.Item1, tuple2.Item2, tuple2.Item3, num3, new DraftPoint[4] { draftPoint6, draftPoint7, draftPoint8, draftPoint9 }, bool_2: true);
											}
											catch
											{
											}
										}
									}
									else
									{
										dynamic val9 = val4.Center;
										double num4 = (double)val4.Radius * UnitScale * ((Math.Abs(jxJJ2mHb0oH) + Math.Abs(b6xJ2jKNKP0)) * 0.5);
										double num5 = (double)val4.StartAngle + wCaJ2NSbxFd;
										double num6 = (double)val4.EndAngle + wCaJ2NSbxFd;
										DraftPoint draftPoint10 = TQ7lF2PZIH8((double)val9[0] * UnitScale, (double)val9[1] * UnitScale);
										double num7 = num6 - num5;
										if (!(num7 >= 0.0))
										{
											num7 += Math.PI * 2.0;
										}
										List<DraftPoint> list = new List<DraftPoint>(13);
										for (int j = 0; j <= 12; j++)
										{
											double num8 = num5 + num7 * (double)j / 12.0;
											list.Add(new DraftPoint(draftPoint10.X + num4 * Math.Cos(num8), draftPoint10.Y + num4 * Math.Sin(num8)));
										}
										cadEntity = new CadEntity($"CAD_{entityCounter++}", CadEntityType.Arc, text4, tuple2.Item1, tuple2.Item2, tuple2.Item3, num3, list);
									}
								}
								else
								{
									dynamic val10 = val4.Center;
									double num9 = (double)val4.Radius * UnitScale * ((Math.Abs(jxJJ2mHb0oH) + Math.Abs(b6xJ2jKNKP0)) * 0.5);
									DraftPoint draftPoint11 = TQ7lF2PZIH8((double)val10[0] * UnitScale, (double)val10[1] * UnitScale);
									List<DraftPoint> list2 = new List<DraftPoint>(16);
									for (int k = 0; k < 16; k++)
									{
										double num10 = (double)k * 2.0 * Math.PI / 16.0;
										list2.Add(new DraftPoint(draftPoint11.X + num9 * Math.Cos(num10), draftPoint11.Y + num9 * Math.Sin(num10)));
									}
									cadEntity = new CadEntity($"CAD_{entityCounter++}", CadEntityType.Circle, text4, tuple2.Item1, tuple2.Item2, tuple2.Item3, num3, list2, bool_2: true);
								}
							}
							else
							{
								dynamic val11 = val4.Coordinates;
								bool bool_ = false;
								try
								{
									bool_ = (bool)val4.Closed;
								}
								catch
								{
								}
								int num11 = ((text3.IndexOf("2d", StringComparison.OrdinalIgnoreCase) < 0 && text3.IndexOf("3d", StringComparison.OrdinalIgnoreCase) < 0) ? 2 : 3);
								int num12 = val11.Length;
								List<DraftPoint> list3 = new List<DraftPoint>();
								for (int l = 0; l < num12; l += num11)
								{
									list3.Add(TQ7lF2PZIH8((double)val11[l] * UnitScale, (double)val11[l + 1] * UnitScale));
								}
								if (list3.Count >= 2)
								{
									cadEntity = new CadEntity($"CAD_{entityCounter++}", CadEntityType.Polyline, text4, tuple2.Item1, tuple2.Item2, tuple2.Item3, num3, list3, bool_);
								}
							}
						}
						else
						{
							dynamic val12 = val4.StartPoint;
							dynamic val13 = val4.EndPoint;
							DraftPoint draftPoint12 = TQ7lF2PZIH8((double)val12[0] * UnitScale, (double)val12[1] * UnitScale);
							DraftPoint draftPoint13 = TQ7lF2PZIH8((double)val13[0] * UnitScale, (double)val13[1] * UnitScale);
							cadEntity = new CadEntity($"CAD_{entityCounter++}", CadEntityType.Line, text4, tuple2.Item1, tuple2.Item2, tuple2.Item3, num3, new DraftPoint[2] { draftPoint12, draftPoint13 });
						}
						if (cadEntity != null)
						{
							jc4lF0aJyQr(cadEntity, entities, layerMap);
						}
					}
					catch
					{
					}
				}
				return;
			}
			try
			{
				object obj18 = default;
				object obj19 = default;
				blockRef.GetBoundingBox(out obj18, out obj19);
				double[] array3 = (double[])obj18;
				double[] array4 = (double[])obj19;
				double double_ = array3[0] * UnitScale - bpX;
				double double_2 = array3[1] * UnitScale - bpY;
				double double_3 = array4[0] * UnitScale - bpX;
				double double_4 = array4[1] * UnitScale - bpY;
				jc4lF0aJyQr(new CadEntity($"CAD_{entityCounter++}", CadEntityType.Insert, text2, tuple.Item1, tuple.Item2, tuple.Item3, num, new DraftPoint[4]
				{
					new DraftPoint(double_, double_2),
					new DraftPoint(double_3, double_2),
					new DraftPoint(double_3, double_4),
					new DraftPoint(double_, double_4)
				}, bool_2: true), entities, layerMap);
			}
			catch
			{
			}
			DraftPoint TQ7lF2PZIH8(double num14, double num16)
			{
				double num13 = num14 * jxJJ2mHb0oH;
				double num15 = num16 * b6xJ2jKNKP0;
				double num17 = Math.Cos(wCaJ2NSbxFd);
				double num18 = Math.Sin(wCaJ2NSbxFd);
				double double_5 = G7PJ2c4Ye51 + (num13 * num17 - num15 * num18) - bpX;
				double double_6 = AVBJ2TC5GAb + (num13 * num18 + num15 * num17) - bpY;
				return new DraftPoint(double_5, double_6);
			}
		}
		catch
		{
		}
	}

	private static void jc4lF0aJyQr(CadEntity cadEntity_0, List<CadEntity> list_0, Dictionary<string, TownhouseFastModelCadLayerItem> dictionary_0)
	{
		list_0.Add(cadEntity_0);
		if (!dictionary_0.TryGetValue(cadEntity_0.LayerName, out TownhouseFastModelCadLayerItem value))
		{
			value = new TownhouseFastModelCadLayerItem(cadEntity_0.LayerName, cadEntity_0.R, cadEntity_0.G, cadEntity_0.B, 0);
			dictionary_0[cadEntity_0.LayerName] = value;
		}
		value.TotalCount++;
		if (!cadEntity_0.IsRectangle)
		{
			if (cadEntity_0.EntityType != CadEntityType.Line)
			{
				if (cadEntity_0.EntityType != CadEntityType.Polyline)
				{
					if (cadEntity_0.EntityType == CadEntityType.Text || cadEntity_0.EntityType == CadEntityType.MText)
					{
						value.TextCount++;
					}
				}
				else
				{
					value.PolylineCount++;
				}
			}
			else
			{
				value.LineCount++;
			}
		}
		else
		{
			value.RectangleCount++;
		}
	}

	public void Dispose()
	{
		if (!G9IlFyTFJUb)
		{
			c44lFftcYk0 = null;
			FUrlFIVNLC4 = null;
			G9IlFyTFJUb = true;
		}
	}

	internal static bool vi8AkfQfN7IVdkwDQbW1()
	{
		return cYP5OFQfj70hwbT5idpd == null;
	}
}
