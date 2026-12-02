using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSiAPIv1;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotHopThep;

public static class SteelBoxColumnEtabsReader
{
	internal static object hgnHHJQF6BE9xIyWOZ8I;

	public static List<string> ema99rEB3s8(out string string_0)
	{
		CsiApiAssemblyResolver.Dq7MaVQPbYH();
		return Erj99X7XG3A(out string_0);
	}

	private static List<string> Erj99X7XG3A(out string string_0)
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

	public static List<SteelBoxColumnItem> auX990sKYEP(List<string> list_0, out string string_0)
	{
		CsiApiAssemblyResolver.Dq7MaVQPbYH();
		return EEi992pWEMg(list_0, out string_0);
	}

	private static List<SteelBoxColumnItem> EEi992pWEMg(List<string> list_0, out string string_0)
	{
		List<SteelBoxColumnItem> list = new List<SteelBoxColumnItem>();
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
							foreach (string item2 in list3)
							{
								cSapModel2.Results.Setup.SetComboSelectedForOutput(item2);
							}
						}
						foreach (string item3 in list2)
						{
							string Label = item3;
							string Story = string.Empty;
							try
							{
								cSapModel2.FrameObj.GetLabelFromName(item3, ref Label, ref Story);
							}
							catch
							{
							}
							string PropName = string.Empty;
							string SAuto = string.Empty;
							cSapModel2.FrameObj.GetSection(item3, ref PropName, ref SAuto);
							string Point = string.Empty;
							string Point2 = string.Empty;
							cSapModel2.FrameObj.GetPoints(item3, ref Point, ref Point2);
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
								num4 = 3.0;
							}
							double double_ = 200.0;
							double double_2 = 200.0;
							double double_3 = 8.0;
							double double_4 = 7.0;
							string FileName = string.Empty;
							string MatProp = string.Empty;
							double T = 0.0;
							double T2 = 0.0;
							double Tf = 0.0;
							double Tw = 0.0;
							int Color = 0;
							string Notes = string.Empty;
							string GUID = string.Empty;
							if (cSapModel2.PropFrame.GetTube(PropName, ref FileName, ref MatProp, ref T, ref T2, ref Tf, ref Tw, ref Color, ref Notes, ref GUID) != 0 || !(T > 0.0) || !(T2 > 0.0))
							{
								rQn99ffLUjP(PropName, out double_, out double_2, out double_3, out double_4);
							}
							else
							{
								double_ = T * 1000.0;
								double_2 = T2 * 1000.0;
								double_4 = Tf * 1000.0;
								double_3 = Tw * 1000.0;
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
							double[] T3 = null;
							double[] M = null;
							double[] M2 = null;
							if (cSapModel2.Results.FrameForce(item3, eItemTypeElm.ObjectElm, ref NumberResults, ref Obj, ref ObjSta, ref Elm, ref ElmSta, ref LoadCase, ref StepType, ref StepNum, ref P, ref V, ref V2, ref T3, ref M, ref M2) != 0 || NumberResults <= 0 || M2 == null || P == null)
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
							foreach (KeyValuePair<string, List<int>> item4 in dictionary)
							{
								string key2 = item4.Key;
								List<int> value2 = item4.Value;
								if (value2.Count == 0)
								{
									continue;
								}
								int num5 = value2[0];
								double num6 = -1.0;
								foreach (int item5 in value2)
								{
									double num7 = Math.Abs(M2[item5]);
									double num8 = ((M != null && M.Length > item5) ? Math.Abs(M[item5]) : 0.0);
									double num9 = Math.Abs(P[item5]);
									double num10 = num7 + num8 + num9 * 0.5;
									if (num10 > num6)
									{
										num6 = num10;
										num5 = item5;
									}
								}
								double value3 = ((ObjSta != null && ObjSta.Length > num5) ? ObjSta[num5] : 0.0);
								double value4 = ((P != null && P.Length > num5) ? Math.Abs(P[num5]) : 0.0);
								double value5 = ((V != null && V.Length > num5) ? Math.Abs(V[num5]) : 0.0);
								double value6 = ((V2 != null && V2.Length > num5) ? Math.Abs(V2[num5]) : 0.0);
								double value7 = ((M2 != null && M2.Length > num5) ? Math.Abs(M2[num5]) : 0.0);
								double value8 = ((M != null && M.Length > num5) ? Math.Abs(M[num5]) : 0.0);
								SteelBoxColumnInput steelBoxColumnInput2 = new SteelBoxColumnInput
								{
									ColumnName = columnName,
									Story = Story,
									ComboName = key2,
									StationM = Math.Round(value3, 2),
									ColumnHeightM = Math.Round(num4, 2),
									MuX = 1.0,
									MuY = 2.0,
									EffectiveLengthX_M = Math.Round(num4 * 1.0, 2),
									EffectiveLengthY_M = Math.Round(num4 * 2.0, 2),
									SectionPresetName = $"Box {double_:F0}x{double_2:F0}x{double_3:F1}x{double_4:F1}",
									HeightMm = Math.Round(double_, 1),
									WidthMm = Math.Round(double_2, 1),
									WebThicknessMm = Math.Round(double_3, 1),
									FlangeThicknessMm = Math.Round(double_4, 1),
									AxialForceKn = 0.0 - Math.Round(value4, 2),
									ShearForceXKn = Math.Round(value5, 2),
									ShearForceYKn = Math.Round(value6, 2),
									MajorMomentKnm = Math.Round(value7, 2),
									MinorMomentKnm = Math.Round(value8, 2),
									MaterialPresetName = "CCT38",
									FyMpa = 240.0,
									ElasticModulusMpa = 206000.0,
									ShearModulusMpa = 79000.0,
									GammaM = 1.05,
									GammaC = 0.9
								};
								SteelBoxColumnItem item = new SteelBoxColumnItem(steelBoxColumnInput2)
								{
									Result = SteelBoxColumnCalculator.Calculate(steelBoxColumnInput2)
								};
								list.Add(item);
							}
						}
						if (list.Count <= 0)
						{
							string_0 = "Khong trich xuat duoc du lieu noi luc nao tu cac cot da chon trong ETABS.";
						}
						else
						{
							string_0 = $"Da lay thanh cong {list.Count} truong hop noi luc cot thep hop tu ETABS.";
						}
						return list;
					}
					string_0 = "Vui long chon it nhat 1 cot thep hop (Frame) trong ETABS truoc khi lay noi luc.";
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

	private static void rQn99ffLUjP(string string_0, out double double_0, out double double_1, out double double_2, out double double_3)
	{
		double_0 = 200.0;
		double_1 = 200.0;
		double_2 = 8.0;
		double_3 = 7.0;
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return;
		}
		try
		{
			string[] array = string_0.ToUpper().Replace("BOX", "").Replace("SHS", "")
				.Replace("RHS", "")
				.Replace("HHS", "")
				.Trim()
				.Split(new char[3] { 'X', '*', ' ' }, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length != 4)
			{
				if (array.Length != 3)
				{
					if (array.Length == 2)
					{
						if (double.TryParse(array[0], out var result))
						{
							double_0 = result;
							double_1 = result;
						}
						if (double.TryParse(array[1], out var result2))
						{
							double_2 = result2;
							double_3 = result2;
						}
					}
				}
				else
				{
					if (double.TryParse(array[0], out var result3))
					{
						double_0 = result3;
					}
					if (double.TryParse(array[1], out var result4))
					{
						double_1 = result4;
					}
					if (double.TryParse(array[2], out var result5))
					{
						double_2 = result5;
						double_3 = result5;
					}
				}
			}
			else
			{
				if (double.TryParse(array[0], out var result6))
				{
					double_0 = result6;
				}
				if (double.TryParse(array[1], out var result7))
				{
					double_1 = result7;
				}
				if (double.TryParse(array[2], out var result8))
				{
					double_2 = result8;
				}
				if (double.TryParse(array[3], out var result9))
				{
					double_3 = result9;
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
	private static extern void h3l99IKAhA1([MarshalAs(UnmanagedType.LPWStr)] string string_0, out Guid guid_0);

	private static object GetActiveObject(string progId)
	{
		h3l99IKAhA1(progId, out var guid_);
		GetActiveObject(ref guid_, IntPtr.Zero, out var ppunk);
		return ppunk;
	}

	internal static bool EPmOxXQFrM4sun09B6IS()
	{
		return hgnHHJQF6BE9xIyWOZ8I == null;
	}
}
