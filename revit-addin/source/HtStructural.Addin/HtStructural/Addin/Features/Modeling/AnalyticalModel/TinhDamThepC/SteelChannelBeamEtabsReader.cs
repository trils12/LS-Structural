using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using CSiAPIv1;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamThepC;

public static class SteelChannelBeamEtabsReader
{
	internal static object K2F7HB6Tl1BkZcuWUwuh;

	public static List<string> ejQxgHY7n2k(out string string_0)
	{
		List<string> list = new List<string>();
		string_0 = string.Empty;
		try
		{
			CsiApiAssemblyResolver.Dq7MaVQPbYH();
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
					string_0 = "Không thể kết nối ETABS hoặc SAP2000.";
					return list;
				}
			}
			cSapModel cSapModel2 = ((!(obj is cOAPI cOAPI2)) ? (obj as cSapModel) : cOAPI2.SapModel);
			if (cSapModel2 == null)
			{
				string_0 = "Không lấy được SapModel từ phần mềm kết cấu.";
				return list;
			}
			int NumberNames = 0;
			string[] MyName = null;
			cSapModel2.RespCombo.GetNameList(ref NumberNames, ref MyName);
			if (MyName == null || NumberNames <= 0)
			{
				string_0 = "Không tìm thấy tổ hợp tải trọng nào trong file ETABS.";
			}
			else
			{
				list.AddRange(MyName);
				string_0 = $"Đã tải thành công {list.Count} tổ hợp từ ETABS.";
			}
		}
		catch (Exception ex)
		{
			string_0 = "Lỗi đọc tổ hợp ETABS: " + ex.Message;
		}
		return list;
	}

	public static List<SteelChannelBeamItem> hiVxgU5DOD5(List<string> list_0, out string string_0)
	{
		CsiApiAssemblyResolver.Dq7MaVQPbYH();
		return DfixgL78iun(list_0, out string_0);
	}

	private static List<SteelChannelBeamItem> DfixgL78iun(List<string> list_0, out string string_0)
	{
		List<SteelChannelBeamItem> list = new List<SteelChannelBeamItem>();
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
					string_0 = "Không thể kết nối ETABS hoặc SAP2000. Hãy chắc chắn phần mềm đang mở file mô hình.";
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
							string i41bBPPAyPg = string.Empty;
							string SAuto = string.Empty;
							cSapModel2.FrameObj.GetSection(item2, ref i41bBPPAyPg, ref SAuto);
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
							double ggDbBRb8oON = 200.0;
							double q1obBJxij6E = 80.0;
							double W0LbBD0AYiJ = 7.5;
							double result = 11.0;
							string FileName = string.Empty;
							string MatProp = string.Empty;
							double T = 0.0;
							double T2 = 0.0;
							double Tf = 0.0;
							double Tw = 0.0;
							int Color = 0;
							string Notes = string.Empty;
							string GUID = string.Empty;
							if (cSapModel2.PropFrame.GetChannel(i41bBPPAyPg, ref FileName, ref MatProp, ref T, ref T2, ref Tf, ref Tw, ref Color, ref Notes, ref GUID) != 0 || !(T > 0.0) || !(T2 > 0.0))
							{
								Match match = Regex.Match(i41bBPPAyPg, "[Cc](\\d+)[xX*](\\d+)[xX*]([\\d.]+)[xX*]([\\d.]+)");
								if (match.Success)
								{
									double.TryParse(match.Groups[1].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out ggDbBRb8oON);
									double.TryParse(match.Groups[2].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out q1obBJxij6E);
									double.TryParse(match.Groups[3].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out W0LbBD0AYiJ);
									double.TryParse(match.Groups[4].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out result);
								}
							}
							else
							{
								ggDbBRb8oON = T * 1000.0;
								q1obBJxij6E = T2 * 1000.0;
								result = Tf * 1000.0;
								W0LbBD0AYiJ = Tw * 1000.0;
							}
							string sectionPresetName = "-- Tùy chỉnh (nhập tay) --";
							ChannelSectionPreset channelSectionPreset = SteelChannelPresetCatalog.Sections.FirstOrDefault((ChannelSectionPreset s) =>
							{
								if (s.Name.StartsWith("--"))
								{
									return false;
								}
								if (i41bBPPAyPg.IndexOf(s.Name, StringComparison.OrdinalIgnoreCase) >= 0)
								{
									return true;
								}
								return !(Math.Abs(s.HeightMm - ggDbBRb8oON) >= 1.0) && Math.Abs(s.FlangeWidthMm - q1obBJxij6E) < 1.0 && Math.Abs(s.WebThicknessMm - W0LbBD0AYiJ) < 0.5;
							});
							if (channelSectionPreset != null)
							{
								sectionPresetName = channelSectionPreset.Name;
							}
							int NumberResults = 0;
							string[] Obj = null;
							double[] ObjSta = null;
							string[] Elm = null;
							double[] ElmSta = null;
							string[] LoadCase = null;
							string[] StepType = null;
							double[] StepNum = null;
							double[] P = null;
							double[] V = null;
							double[] V2 = null;
							double[] T3 = null;
							double[] M = null;
							double[] M2 = null;
							cSapModel2.Results.FrameForce(item2, eItemTypeElm.Element, ref NumberResults, ref Obj, ref ObjSta, ref Elm, ref ElmSta, ref LoadCase, ref StepType, ref StepNum, ref P, ref V, ref V2, ref T3, ref M, ref M2);
							if (NumberResults <= 0 || ObjSta == null || M2 == null)
							{
								continue;
							}
							double num5 = 0.0;
							double value = 0.0;
							double value2 = 0.0;
							double value3 = 0.0;
							string comboName = list3.FirstOrDefault() ?? "ULS";
							double value4 = 0.0;
							Dictionary<string, SteelChannelBeamComboForce> dictionary = new Dictionary<string, SteelChannelBeamComboForce>(StringComparer.OrdinalIgnoreCase);
							for (int num6 = 0; num6 < NumberResults; num6++)
							{
								string text = LoadCase[num6];
								double num7 = ObjSta[num6];
								double num8 = P[num6];
								double value5 = V[num6];
								double num9 = M[num6];
								double value6 = M2[num6];
								if (!dictionary.ContainsKey(text) || Math.Abs(value6) > Math.Abs(dictionary[text].MajorMomentKnm))
								{
									dictionary[text] = new SteelChannelBeamComboForce
									{
										ComboName = text,
										StationM = num7,
										AxialForceKn = Math.Round(num8, 2),
										ShearForceKn = Math.Round(value5, 2),
										MajorMomentKnm = Math.Round(value6, 2),
										MinorMomentKnm = Math.Round(num9, 2)
									};
								}
								if (!(Math.Abs(value6) <= num5))
								{
									num5 = Math.Abs(value6);
									value = Math.Abs(value5);
									value2 = num8;
									value3 = num9;
									comboName = text;
									value4 = num7;
								}
							}
							SteelChannelBeamInput steelChannelBeamInput = new SteelChannelBeamInput
							{
								BeamName = ((!string.IsNullOrEmpty(Story)) ? (Story + " - Frame " + Label) : ("Frame " + Label)),
								FrameLabel = Label,
								StationM = Math.Round(value4, 2),
								ComboName = comboName,
								SourceKind = "ETABS",
								SectionPresetName = sectionPresetName,
								HeightMm = ggDbBRb8oON,
								FlangeWidthMm = q1obBJxij6E,
								WebThicknessMm = W0LbBD0AYiJ,
								FlangeThicknessMm = result,
								SpanM = Math.Round(num4, 2),
								EffectiveLengthM = Math.Round(Math.Min(num4, 1.0), 2),
								MajorMomentKnm = Math.Round(num5, 2),
								ShearForceKn = Math.Round(value, 2),
								AxialForceKn = Math.Round(value2, 2),
								MinorMomentKnm = Math.Round(value3, 2),
								MaterialPresetName = "CCT38",
								FyMpa = 240.0,
								ElasticModulusMpa = 206000.0,
								GammaM = 1.05,
								GammaC = 0.9
							};
							foreach (KeyValuePair<string, SteelChannelBeamComboForce> item3 in dictionary)
							{
								steelChannelBeamInput.AvailableCombos.Add(item3.Key);
								steelChannelBeamInput.ComboForcesDict[item3.Key] = item3.Value;
							}
							list.Add(new SteelChannelBeamItem(steelChannelBeamInput));
						}
						string_0 = $"Đã lấy thành công {list.Count} dầm thép chữ C từ ETABS/SAP2000.";
						return list;
					}
					string_0 = "Vui lòng chọn ít nhất 1 dầm thép (Frame) trong ETABS trước khi lấy nội lực.";
					return list;
				}
				finally
				{
					cSapModel2.SetPresentUnits(presentUnits);
				}
			}
			string_0 = "Không lấy được mô hình SapModel từ phần mềm kết cấu.";
			return list;
		}
		catch (Exception ex)
		{
			string_0 = "Lỗi khi đọc dữ liệu từ ETABS: " + ex.Message;
			return list;
		}
	}

	[DllImport("oleaut32.dll", PreserveSig = false)]
	private static extern void GetActiveObject(ref Guid rclsid, nint pvReserved, [MarshalAs(UnmanagedType.IUnknown)] out object ppunk);

	[DllImport("ole32.dll", EntryPoint = "CLSIDFromProgID", PreserveSig = false)]
	private static extern void Oe5xgC5VCSt([MarshalAs(UnmanagedType.LPWStr)] string string_0, out Guid guid_0);

	private static object GetActiveObject(string progId)
	{
		Oe5xgC5VCSt(progId, out var guid_);
		GetActiveObject(ref guid_, IntPtr.Zero, out var ppunk);
		return ppunk;
	}

	internal static bool c97O6F6TMFkqDhBkdXdW()
	{
		return K2F7HB6Tl1BkZcuWUwuh == null;
	}
}
