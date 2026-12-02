using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSiAPIv1;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotThep;

public static class SteelColumnEtabsReader
{
	private static object flqa106egTp7CexXGB4d;

	public static List<string> StQx3SP7yWT(out string string_0)
	{
		CsiApiAssemblyResolver.Dq7MaVQPbYH();
		return kEux3W7YiQN(out string_0);
	}

	private static List<string> kEux3W7YiQN(out string string_0)
	{
		List<string> list = new List<string>();
		string_0 = string.Empty;
		try
		{
			object obj = null;
			try
			{
				obj = GetActiveObject("CSI.ETABS.API.ETABSObject");
			}
			catch
			{
				try
				{
					obj = GetActiveObject("CSI.SAP2000.API.SapObject");
				}
				catch
				{
					string_0 = "Khong the ket noi ETABS hoac SAP2000. Hay chac chan phan mem dang mo mo hinh.";
					return list;
				}
			}
			cSapModel cSapModel2 = ((!(obj is cOAPI cOAPI2)) ? (obj as cSapModel) : cOAPI2.SapModel);
			if (cSapModel2 == null)
			{
				string_0 = "Khong lay duoc SapModel tu phan mem ket cau.";
				return list;
			}
			int NumberNames = 0;
			string[] MyName = null;
			cSapModel2.RespCombo.GetNameList(ref NumberNames, ref MyName);
			if (MyName == null || NumberNames <= 0)
			{
				string_0 = "Khong tim thay to hop tai trong nao trong file ETABS.";
			}
			else
			{
				list.AddRange(MyName);
				string_0 = $"Da tai thanh cong {list.Count} to hop tu ETABS.";
			}
		}
		catch (Exception ex)
		{
			string_0 = "Loi doc to hop ETABS: " + ex.Message;
		}
		return list;
	}

	public static List<SteelColumnItem> bQRx382UHOq(List<string> list_0, out string string_0)
	{
		CsiApiAssemblyResolver.Dq7MaVQPbYH();
		return oxsx35ZRokd(list_0, out string_0);
	}

	private static List<SteelColumnItem> oxsx35ZRokd(List<string> list_0, out string string_0)
	{
		List<SteelColumnItem> list = new List<SteelColumnItem>();
		string_0 = string.Empty;
		try
		{
			object obj = null;
			try
			{
				obj = GetActiveObject("CSI.ETABS.API.ETABSObject");
			}
			catch
			{
				try
				{
					obj = GetActiveObject("CSI.SAP2000.API.SapObject");
				}
				catch
				{
					string_0 = "Khong the ket noi ETABS hoac SAP2000. Hay chac chan phan mem dang mo mo hinh.";
					return list;
				}
			}
			cSapModel cSapModel2 = ((!(obj is cOAPI cOAPI2)) ? (obj as cSapModel) : cOAPI2.SapModel);
			if (cSapModel2 != null)
			{
				eUnits presentUnits = cSapModel2.GetPresentUnits();
				cSapModel2.SetPresentUnits(eUnits.kN_m_C);
				try
				{
					int NumberItems = 0;
					int[] ObjectType = null;
					string[] ObjectName = null;
					cSapModel2.SelectObj.GetSelected(ref NumberItems, ref ObjectType, ref ObjectName);
					List<string> list2 = new List<string>();
					if (NumberItems > 0 && ObjectType != null && ObjectName != null)
					{
						for (int i = 0; i < NumberItems; i++)
						{
							if (ObjectType[i] == 2)
							{
								list2.Add(ObjectName[i]);
							}
						}
					}
					if (list2.Count != 0)
					{
						int NumberNames = 0;
						string[] MyName = null;
						cSapModel2.RespCombo.GetNameList(ref NumberNames, ref MyName);
						List<string> list3;
						if (list_0 != null && list_0.Count > 0)
						{
							list3 = new List<string>(list_0);
						}
						else
						{
							list3 = ((MyName == null) ? new List<string>() : new List<string>(MyName));
						}
						cSapModel2.Results.Setup.DeselectAllCasesAndCombosForOutput();
						if (list3.Count > 0)
						{
							foreach (string item in list3)
							{
								cSapModel2.Results.Setup.SetComboSelectedForOutput(item);
							}
						}
						foreach (string item2 in list2)
						{
							string Label = item2;
							string Story = string.Empty;
							try
							{
								cSapModel2.FrameObj.GetLabelFromName(item2, ref Label, ref Story);
							}
							catch
							{
							}
							string PropName = string.Empty;
							string SAuto = string.Empty;
							cSapModel2.FrameObj.GetSection(item2, ref PropName, ref SAuto);
							string Point = string.Empty;
							string Point2 = string.Empty;
							cSapModel2.FrameObj.GetPoints(item2, ref Point, ref Point2);
							double X = 0.0;
							double Y = 0.0;
							double Z = 0.0;
							double X2 = 0.0;
							double Y2 = 0.0;
							double Z2 = 0.0;
							cSapModel2.PointObj.GetCoordCartesian(Point, ref X, ref Y, ref Z);
							cSapModel2.PointObj.GetCoordCartesian(Point2, ref X2, ref Y2, ref Z2);
							double num = X2 - X;
							double num2 = Y2 - Y;
							double num3 = Z2 - Z;
							double num4 = Math.Sqrt(num * num + num2 * num2 + num3 * num3);
							if (!(num4 >= 0.1))
							{
								num4 = 4.0;
							}
							SteelColumnShapeType steelColumnShapeType_ = SteelColumnShapeType.IShape;
							double double_ = 400.0;
							double double_2 = 400.0;
							double double_3 = 400.0;
							double double_4 = 250.0;
							double double_5 = 8.0;
							double double_6 = 12.0;
							bool bool_ = false;
							string FileName = string.Empty;
							string MatProp = string.Empty;
							double T = 0.0;
							double T2 = 0.0;
							double Tf = 0.0;
							double Tw = 0.0;
							double T2b = 0.0;
							double Tfb = 0.0;
							int Color = 0;
							string Notes = string.Empty;
							string GUID = string.Empty;
							if (cSapModel2.PropFrame.GetISection(PropName, ref FileName, ref MatProp, ref T, ref T2, ref Tf, ref Tw, ref T2b, ref Tfb, ref Color, ref Notes, ref GUID) != 0 || !(T > 0.0) || !(T2 > 0.0))
							{
								int NumberItems2 = 0;
								string[] StartSec = null;
								string[] EndSec = null;
								double[] MyLength = null;
								int[] MyType = null;
								int[] EI = null;
								int[] EI2 = null;
								if (cSapModel2.PropFrame.GetNonPrismatic(PropName, ref NumberItems2, ref StartSec, ref EndSec, ref MyLength, ref MyType, ref EI, ref EI2, ref Color, ref Notes, ref GUID) != 0 || NumberItems2 <= 0 || StartSec == null || EndSec == null)
								{
									if (cSapModel2.PropFrame.GetTube(PropName, ref FileName, ref MatProp, ref T, ref T2, ref Tf, ref Tw, ref Color, ref Notes, ref GUID) != 0 || !(T > 0.0) || !(T2 > 0.0))
									{
										if (cSapModel2.PropFrame.GetPipe(PropName, ref FileName, ref MatProp, ref T, ref Tw, ref Color, ref Notes, ref GUID) != 0 || !(T > 0.0))
										{
											sCXx3uKQsON(PropName, out steelColumnShapeType_, out double_, out double_2, out double_3, out double_4, out double_5, out double_6, out bool_);
										}
										else
										{
											steelColumnShapeType_ = SteelColumnShapeType.PipeShape;
											double_ = (double_2 = (double_3 = (double_4 = T * 1000.0)));
											double_5 = (double_6 = Tw * 1000.0);
										}
									}
									else
									{
										steelColumnShapeType_ = SteelColumnShapeType.BoxShape;
										double_ = (double_2 = (double_3 = T * 1000.0));
										double_4 = T2 * 1000.0;
										double_6 = Tf * 1000.0;
										double_5 = Tw * 1000.0;
									}
								}
								else
								{
									steelColumnShapeType_ = SteelColumnShapeType.IShape;
									bool_ = true;
									double T3 = 0.0;
									double T4 = 0.0;
									double Tf2 = 0.0;
									double Tw2 = 0.0;
									double T2b2 = 0.0;
									double Tfb2 = 0.0;
									double T5 = 0.0;
									double T6 = 0.0;
									double Tf3 = 0.0;
									double Tw3 = 0.0;
									double T2b3 = 0.0;
									double Tfb3 = 0.0;
									cSapModel2.PropFrame.GetISection(StartSec[0], ref FileName, ref MatProp, ref T3, ref T4, ref Tf2, ref Tw2, ref T2b2, ref Tfb2, ref Color, ref Notes, ref GUID);
									cSapModel2.PropFrame.GetISection(EndSec[NumberItems2 - 1], ref FileName, ref MatProp, ref T5, ref T6, ref Tf3, ref Tw3, ref T2b3, ref Tfb3, ref Color, ref Notes, ref GUID);
									if (!(T3 <= 0.0))
									{
										double_ = T3 * 1000.0;
										double_4 = T4 * 1000.0;
										double_5 = Tw2 * 1000.0;
										double_6 = Tf2 * 1000.0;
									}
									if (!(T5 <= 0.0))
									{
										double_2 = T5 * 1000.0;
										if (!(double_4 > 0.0))
										{
											double_4 = T6 * 1000.0;
										}
										if (!(double_5 > 0.0))
										{
											double_5 = Tw3 * 1000.0;
										}
										if (double_6 <= 0.0)
										{
											double_6 = Tf3 * 1000.0;
										}
									}
									double_3 = Math.Max(double_, double_2);
								}
							}
							else
							{
								steelColumnShapeType_ = SteelColumnShapeType.IShape;
								double_ = (double_2 = (double_3 = T * 1000.0));
								double_4 = T2 * 1000.0;
								double_6 = Tf * 1000.0;
								double_5 = Tw * 1000.0;
							}
							int NumberResults = 0;
							string[] Obj = null;
							string[] Elm = null;
							string[] LoadCase = null;
							string[] StepType = null;
							double[] ObjSta = null;
							double[] ElmSta = null;
							double[] StepNum = null;
							double[] P = null;
							double[] V = null;
							double[] V2 = null;
							double[] T7 = null;
							double[] M = null;
							double[] M2 = null;
							if (cSapModel2.Results.FrameForce(item2, eItemTypeElm.ObjectElm, ref NumberResults, ref Obj, ref ObjSta, ref Elm, ref ElmSta, ref LoadCase, ref StepType, ref StepNum, ref P, ref V, ref V2, ref T7, ref M, ref M2) != 0 || NumberResults <= 0 || M2 == null || P == null)
							{
								continue;
							}
							Dictionary<string, List<int>> dictionary = new Dictionary<string, List<int>>(StringComparer.OrdinalIgnoreCase);
							for (int j = 0; j < NumberResults; j++)
							{
								string key = ((LoadCase != null && LoadCase.Length > j) ? LoadCase[j] : "ULS");
								if (!dictionary.TryGetValue(key, out var value))
								{
									value = (dictionary[key] = new List<int>());
								}
								value.Add(j);
							}
							string columnName = ((!string.IsNullOrEmpty(Story)) ? (Label + " (" + Story + ")") : (Label ?? ""));
							foreach (KeyValuePair<string, List<int>> item3 in dictionary)
							{
								string key2 = item3.Key;
								List<int> value2 = item3.Value;
								if (value2.Count == 0)
								{
									continue;
								}
								int num5 = value2[0];
								double num6 = -1.0;
								foreach (int item4 in value2)
								{
									double num7 = ((ObjSta != null && ObjSta.Length > item4) ? ObjSta[item4] : 0.0);
									double num8 = double_;
									if (bool_ && num4 > 0.01)
									{
										double num9 = Math.Max(0.0, Math.Min(1.0, num7 / num4));
										num8 = double_ + (double_2 - double_) * num9;
									}
									double num10 = Math.Abs(M2[item4]);
									double num11 = ((M != null && M.Length > item4) ? Math.Abs(M[item4]) : 0.0);
									double num12 = Math.Abs(P[item4]);
									if (V != null && V.Length > item4)
									{
										Math.Abs(V[item4]);
									}
									double num13 = double_4 * Math.Pow(num8, 2.0) / 6.0;
									double num14 = 2.0 * double_4 * double_6 + (num8 - 2.0 * double_6) * double_5;
									if (!(num13 > 0.0))
									{
										num13 = 1.0;
									}
									if (!(num14 > 0.0))
									{
										num14 = 1.0;
									}
									double num15 = num12 * 1000.0 / num14 + num10 * 1000000.0 / num13 + num11 * 1000000.0 / (num13 * 0.5);
									if (num15 > num6)
									{
										num6 = num15;
										num5 = item4;
									}
								}
								double num16 = ((ObjSta != null && ObjSta.Length > num5) ? ObjSta[num5] : 0.0);
								double value3 = ((P != null && P.Length > num5) ? Math.Abs(P[num5]) : 0.0);
								double value4 = ((V != null && V.Length > num5) ? Math.Abs(V[num5]) : 0.0);
								double value5 = ((V2 != null && V2.Length > num5) ? Math.Abs(V2[num5]) : 0.0);
								double value6 = ((T7 != null && T7.Length > num5) ? Math.Abs(T7[num5]) : 0.0);
								double value7 = ((M2 != null && M2.Length > num5) ? Math.Abs(M2[num5]) : 0.0);
								double value8 = ((M != null && M.Length > num5) ? Math.Abs(M[num5]) : 0.0);
								double value9 = double_;
								if (bool_ && num4 > 0.01)
								{
									double num17 = Math.Max(0.0, Math.Min(1.0, num16 / num4));
									value9 = double_ + (double_2 - double_) * num17;
								}
								SteelColumnInput riey5ixNGhe67hhPi7S8_ = new SteelColumnInput
								{
									ColumnName = columnName,
									Story = Story,
									ComboName = key2,
									StationM = Math.Round(num16, 2),
									ColumnHeightM = Math.Round(num4, 2),
									EffectiveLengthInPlaneM = Math.Round(num4, 2),
									EffectiveLengthOutOfPlaneM = 2.0,
									ShapeType = steelColumnShapeType_,
									IsTapered = bool_,
									HeightBaseMm = Math.Round(double_, 1),
									HeightTopMm = Math.Round(double_2, 1),
									HeightCheckMm = Math.Round(value9, 1),
									FlangeWidthMm = Math.Round(double_4, 1),
									WebThicknessMm = Math.Round(double_5, 1),
									FlangeThicknessMm = Math.Round(double_6, 1),
									AxialForceKn = Math.Round(value3, 2),
									ShearForceKn = Math.Round(value4, 2),
									MinorShearForceKn = Math.Round(value5, 2),
									TorsionKnm = Math.Round(value6, 2),
									MajorMomentKnm = Math.Round(value7, 2),
									MinorMomentKnm = Math.Round(value8, 2),
									BimomentKnm2 = 0.0,
									MaterialPresetName = "CCT38",
									FyMpa = 240.0,
									ElasticModulusMpa = 206000.0,
									GammaM = 1.05,
									GammaC = 0.95
								};
								list.Add(new SteelColumnItem(riey5ixNGhe67hhPi7S8_));
							}
						}
						string_0 = $"Da trich xuat thanh cong {list.Count} cot thep tu ETABS/SAP2000.";
						return list;
					}
					string_0 = "Vui long chon it nhat 1 cot thep (Frame) trong ETABS truoc khi lay noi luc.";
					return list;
				}
				finally
				{
					cSapModel2.SetPresentUnits(presentUnits);
				}
			}
			string_0 = "Khong lay duoc mo hinh SapModel tu phan mem ket cau.";
			return list;
		}
		catch (Exception ex)
		{
			string_0 = "Loi khi trich xuat du lieu ETABS: " + ex.Message;
			return list;
		}
	}

	private static void sCXx3uKQsON(string string_0, out SteelColumnShapeType steelColumnShapeType_0, out double double_0, out double double_1, out double double_2, out double double_3, out double double_4, out double double_5, out bool bool_0)
	{
		steelColumnShapeType_0 = SteelColumnShapeType.IShape;
		double_0 = 400.0;
		double_1 = 400.0;
		double_2 = 400.0;
		double_3 = 250.0;
		double_4 = 8.0;
		double_5 = 12.0;
		bool_0 = false;
		try
		{
			string text = string_0.ToUpperInvariant();
			if (text.Contains("PIPE") || text.Contains("CHS") || text.Contains("TRON") || text.Contains("ỐNG") || text.Contains("ONG") || text.Contains("Ø"))
			{
				steelColumnShapeType_0 = SteelColumnShapeType.PipeShape;
				string[] array = text.Replace("PIPE", "").Replace("CHS", "").Replace("Ø", "")
					.Replace("D", "")
					.Trim()
					.Split(new char[2] { 'X', '*' }, StringSplitOptions.RemoveEmptyEntries);
				if (array.Length >= 2)
				{
					if (double.TryParse(array[0], out var result))
					{
						double_0 = (double_1 = (double_2 = (double_3 = result)));
					}
					if (double.TryParse(array[1], out var result2))
					{
						double_4 = (double_5 = result2);
					}
				}
				return;
			}
			if (!text.Contains("BOX") && !text.Contains("RHS") && !text.Contains("SHS") && !text.Contains("HỘP") && !text.Contains("HOP") && !text.Contains("TUBE"))
			{
				string[] array2 = string_0.Replace("H", "").Replace("I", "").Replace("PEB", "")
					.Trim()
					.Split(new char[3] { 'x', 'X', '*' }, StringSplitOptions.RemoveEmptyEntries);
				if (array2.Length < 4)
				{
					return;
				}
				string text2 = array2[0].Trim();
				double result5;
				if (text2.Contains("~") || text2.Contains("-"))
				{
					string[] array3 = text2.Split(new char[2] { '~', '-' }, StringSplitOptions.RemoveEmptyEntries);
					if (array3.Length >= 2 && double.TryParse(array3[0], out var result3) && double.TryParse(array3[1], out var result4))
					{
						double_0 = result3;
						double_1 = result4;
						double_2 = Math.Max(result3, result4);
						bool_0 = true;
					}
				}
				else if (double.TryParse(text2, out result5))
				{
					double_0 = result5;
					double_1 = result5;
					double_2 = result5;
				}
				if (double.TryParse(array2[1], out var result6))
				{
					double_3 = result6;
				}
				if (double.TryParse(array2[2], out var result7))
				{
					double_4 = result7;
				}
				if (double.TryParse(array2[3], out var result8))
				{
					double_5 = result8;
				}
				return;
			}
			steelColumnShapeType_0 = SteelColumnShapeType.BoxShape;
			string[] array4 = text.Replace("BOX", "").Replace("RHS", "").Replace("SHS", "")
				.Trim()
				.Split(new char[2] { 'X', '*' }, StringSplitOptions.RemoveEmptyEntries);
			if (array4.Length != 3)
			{
				if (array4.Length >= 4)
				{
					if (double.TryParse(array4[0], out var result9))
					{
						double_0 = (double_1 = (double_2 = result9));
					}
					if (double.TryParse(array4[1], out var result10))
					{
						double_3 = result10;
					}
					if (double.TryParse(array4[2], out var result11))
					{
						double_4 = result11;
					}
					if (double.TryParse(array4[3], out var result12))
					{
						double_5 = result12;
					}
				}
			}
			else
			{
				if (double.TryParse(array4[0], out var result13))
				{
					double_0 = (double_1 = (double_2 = result13));
				}
				if (double.TryParse(array4[1], out var result14))
				{
					double_3 = result14;
				}
				if (double.TryParse(array4[2], out var result15))
				{
					double_4 = (double_5 = result15);
				}
			}
		}
		catch
		{
		}
	}

	[DllImport("oleaut32.dll", PreserveSig = false)]
	private static extern void GetActiveObject(ref Guid rclsid, nint pvReserved, [MarshalAs(UnmanagedType.IUnknown)] out object ppunk);

	[DllImport("ole32.dll", EntryPoint = "CLSIDFromProgID", PreserveSig = false)]
	private static extern void fkEx31Grbgp([MarshalAs(UnmanagedType.LPWStr)] string string_0, out Guid guid_0);

	private static object GetActiveObject(string progId)
	{
		fkEx31Grbgp(progId, out var guid_);
		GetActiveObject(ref guid_, IntPtr.Zero, out var ppunk);
		return ppunk;
	}

	internal static bool SkwXBK6ea8NSKSefOk3J()
	{
		return flqa106egTp7CexXGB4d == null;
	}
}
