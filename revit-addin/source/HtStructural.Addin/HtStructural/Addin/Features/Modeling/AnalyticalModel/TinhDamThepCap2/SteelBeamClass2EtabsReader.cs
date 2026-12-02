using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using CSiAPIv1;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamThepCap2;

public static class SteelBeamClass2EtabsReader
{
	private static List<string> u3Cxkp6tF07;

	internal static object XhZuOs63AZkdY1ItiSB2;

	public static List<string> B9Axk414liT(out string string_0)
	{
		List<string> list = new List<string>();
		string_0 = string.Empty;
		try
		{
			cOAPI cOAPI2 = null;
			try
			{
				cOAPI2 = (cOAPI)GetActiveComObject("CSI.ETABS.API.ETABSObject");
			}
			catch
			{
				string_0 = "Không thể kết nối với ETABS đang chạy.";
				return list;
			}
			if (cOAPI2 == null || cOAPI2.SapModel == null)
			{
				string_0 = "Không thể truy cập SapModel từ ETABS.";
				return list;
			}
			int NumberNames = 0;
			string[] MyName = null;
			cOAPI2.SapModel.RespCombo.GetNameList(ref NumberNames, ref MyName);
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

	public static List<SteelBeamClass2Input> GtLxkoqLEtA(out string string_0)
	{
		return I6Dxkk4XJto(null, out string_0);
	}

	public static List<SteelBeamClass2Input> I6Dxkk4XJto(List<string> list_1, out string string_0)
	{
		List<SteelBeamClass2Input> list = new List<SteelBeamClass2Input>();
		string_0 = string.Empty;
		cOAPI cOAPI2 = null;
		cSapModel cSapModel2 = null;
		eUnits presentUnits = eUnits.kN_m_C;
		List<string> list2 = new List<string>();
		Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
		Dictionary<string, bool> dictionary2 = new Dictionary<string, bool>();
		bool flag = false;
		try
		{
			if (Process.GetProcessesByName("ETABS").Length != 0)
			{
				try
				{
					cOAPI2 = (cOAPI)GetActiveComObject("CSI.ETABS.API.ETABSObject");
				}
				catch
				{
					string_0 = "Không thể kết nối OAPI với ETABS đang chạy qua COM ROT.";
					return list;
				}
				if (cOAPI2 != null)
				{
					cSapModel sapModel = cOAPI2.SapModel;
					if (sapModel != null)
					{
						presentUnits = sapModel.GetPresentUnits();
						if (sapModel.SetPresentUnits(eUnits.kN_m_C) == 0)
						{
							cSapModel2 = sapModel;
							int NumberItems = 0;
							int[] ObjectType = null;
							string[] ObjectName = null;
							if (sapModel.SelectObj.GetSelected(ref NumberItems, ref ObjectType, ref ObjectName) != 0 || NumberItems == 0 || ObjectName == null)
							{
								string_0 = "Vui lòng chọn ít nhất một dầm thép trong ETABS trước khi bấm lấy dữ liệu.";
								return list;
							}
							List<string> list3 = new List<string>();
							for (int i = 0; i < NumberItems; i++)
							{
								if (ObjectType[i] == 2)
								{
									list3.Add(ObjectName[i]);
								}
							}
							if (list3.Count != 0)
							{
								int NumberNames = 0;
								string[] MyName = null;
								sapModel.RespCombo.GetNameList(ref NumberNames, ref MyName);
								List<string> list4 = new List<string>();
								if (list_1 == null || list_1.Count <= 0)
								{
									if (MyName != null && NumberNames > 0)
									{
										SteelBeamClass2SelectCombosWindow steelBeamClass2SelectCombosWindow2 = new SteelBeamClass2SelectCombosWindow(MyName, u3Cxkp6tF07);
										if (steelBeamClass2SelectCombosWindow2.ShowDialog() != true || steelBeamClass2SelectCombosWindow2.SelectedCombos.Count == 0)
										{
											string_0 = "Đã hủy thao tác chọn tổ hợp tải trọng.";
											return list;
										}
										list4 = steelBeamClass2SelectCombosWindow2.SelectedCombos;
										u3Cxkp6tF07 = new List<string>(list4);
									}
								}
								else
								{
									list4 = new List<string>(list_1);
									u3Cxkp6tF07 = new List<string>(list4);
								}
								string[] array = MyName ?? new string[0];
								foreach (string text in array)
								{
									bool Selected = false;
									hqNxkYiKTR4(sapModel.Results.Setup.GetComboSelectedForOutput(text, ref Selected), "đọc lựa chọn tổ hợp");
									dictionary[text] = Selected;
								}
								int NumberNames2 = 0;
								string[] MyName2 = null;
								hqNxkYiKTR4(sapModel.LoadCases.GetNameList(ref NumberNames2, ref MyName2), "đọc danh sách tải");
								array = MyName2 ?? new string[0];
								foreach (string text2 in array)
								{
									bool Selected2 = false;
									hqNxkYiKTR4(sapModel.Results.Setup.GetCaseSelectedForOutput(text2, ref Selected2), "đọc lựa chọn tải");
									dictionary2[text2] = Selected2;
								}
								flag = true;
								hqNxkYiKTR4(sapModel.Results.Setup.DeselectAllCasesAndCombosForOutput(), "bỏ chọn kết quả");
								if (list4.Count <= 0)
								{
									if (MyName != null)
									{
										array = MyName;
										foreach (string text3 in array)
										{
											hqNxkYiKTR4(sapModel.Results.Setup.SetComboSelectedForOutput(text3), "chọn tổ hợp " + text3);
										}
									}
								}
								else
								{
									foreach (string item in list4)
									{
										hqNxkYiKTR4(sapModel.Results.Setup.SetComboSelectedForOutput(item), "chọn tổ hợp " + item);
									}
								}
								int num = 0;
								foreach (string item2 in list3)
								{
									try
									{
										string PropName = string.Empty;
										string SAuto = string.Empty;
										if (sapModel.FrameObj.GetSection(item2, ref PropName, ref SAuto) != 0 || string.IsNullOrWhiteSpace(PropName))
										{
											throw new InvalidOperationException("Không đọc được tiết diện.");
										}
										string Story = string.Empty;
										string Label = string.Empty;
										try
										{
											sapModel.FrameObj.GetLabelFromName(item2, ref Label, ref Story);
										}
										catch
										{
											Label = item2;
										}
										double num2 = 0.0;
										string Point = string.Empty;
										string Point2 = string.Empty;
										if (sapModel.FrameObj.GetPoints(item2, ref Point, ref Point2) == 0)
										{
											double X = 0.0;
											double Y = 0.0;
											double Z = 0.0;
											double X2 = 0.0;
											double Y2 = 0.0;
											double Z2 = 0.0;
											if (sapModel.PointObj.GetCoordCartesian(Point, ref X, ref Y, ref Z) != 0 || sapModel.PointObj.GetCoordCartesian(Point2, ref X2, ref Y2, ref Z2) != 0)
											{
												throw new InvalidOperationException("Không đọc được tọa độ.");
											}
											num2 = Math.Sqrt(Math.Pow(X2 - X, 2.0) + Math.Pow(Y2 - Y, 2.0) + Math.Pow(Z2 - Z, 2.0));
											if (double.IsNaN(num2) || double.IsInfinity(num2) || !(num2 > 0.0))
											{
												throw new InvalidOperationException("Chiều dài không hợp lệ.");
											}
											eFramePropType PropType = eFramePropType.I;
											if (sapModel.PropFrame.GetTypeOAPI(PropName, ref PropType) != 0 || PropType != eFramePropType.I)
											{
												throw new InvalidOperationException("Chỉ hỗ trợ I/H đối xứng không đổi; không nội suy tiết diện biến đổi.");
											}
											MqKxkAXTgZ7(sapModel, PropName, out var double_, out var double_2, out var double_3, out var double_4);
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
											double[] T = null;
											double[] M = null;
											double[] M2 = null;
											if (sapModel.Results.FrameForce(item2, eItemTypeElm.ObjectElm, ref NumberResults, ref Obj, ref ObjSta, ref Elm, ref ElmSta, ref LoadCase, ref StepType, ref StepNum, ref P, ref V, ref V2, ref T, ref M, ref M2) != 0 || NumberResults <= 0)
											{
												throw new InvalidOperationException("Không đọc được nội lực; cần kiểm tra phân tích/tổ hợp.");
											}
											List<SteelBeamClass2ComboForce> list5 = kNlxkFlRYgY(NumberResults, LoadCase, ObjSta, P, V, V2, M2, M, T);
											for (int k = 0; k < list5.Count; k++)
											{
												SteelBeamClass2ComboForce steelBeamClass2ComboForce = list5[k];
												list.Add(new SteelBeamClass2Input
												{
													BeamName = ((!string.IsNullOrWhiteSpace(Story)) ? (Story + "_" + item2) : item2),
													FrameLabel = Label,
													StationM = steelBeamClass2ComboForce.StationM,
													ComboName = steelBeamClass2ComboForce.ComboName,
													HeightMm = double_,
													FlangeWidthMm = double_2,
													WebThicknessMm = double_3,
													FlangeThicknessMm = double_4,
													SpanM = num2,
													EffectiveLengthM = num2,
													AxialForceKn = steelBeamClass2ComboForce.AxialForceKn,
													ShearForceKn = steelBeamClass2ComboForce.ShearForceKn,
													MinorShearForceKn = steelBeamClass2ComboForce.MinorShearForceKn,
													MajorMomentKnm = steelBeamClass2ComboForce.MajorMomentKnm,
													MinorMomentKnm = steelBeamClass2ComboForce.MinorMomentKnm,
													TorsionKnm = steelBeamClass2ComboForce.TorsionKnm,
													BimomentKnm2 = 0.0,
													SourceKind = $"ETABS OAPI; dòng {k + 1}; {((StepType != null && StepType.Length > k) ? StepType[k] : "")}; {((StepNum != null && StepNum.Length > k) ? StepNum[k].ToString("G17") : "")}; cần xác nhận vật liệu",
													SectionPresetName = PropName
												});
												num++;
											}
											continue;
										}
										throw new InvalidOperationException("Không đọc được đầu dầm.");
									}
									catch (Exception ex)
									{
										list2.Add(item2 + ": " + ex.Message);
									}
								}
								string_0 = $"Đã đọc {num} dòng nội lực (mọi trạm/tổ hợp)." + ((list2.Count != 0) ? ("\n" + string.Join("\n", list2)) : "");
								return list;
							}
							string_0 = "Các đối tượng đang chọn không có phần tử Frame (Dầm/Cột).";
							return list;
						}
						throw new InvalidOperationException("Không đặt được đơn vị kN-m.");
					}
					string_0 = "Không thể truy cập SapModel từ ETABS.";
					return list;
				}
				string_0 = "Đối tượng ETABS OAPI là null.";
				return list;
			}
			string_0 = "Không tìm thấy phiên làm việc ETABS nào đang chạy.";
			return list;
		}
		catch (Exception ex2)
		{
			string_0 = "Lỗi kết nối ETABS OAPI: " + ex2.Message;
			return list;
		}
		finally
		{
			if (cSapModel2 != null)
			{
				try
				{
					hqNxkYiKTR4(cSapModel2.SetPresentUnits(presentUnits), "khôi phục đơn vị");
				}
				catch (Exception ex3)
				{
					string_0 = string_0 + "\n" + ex3.Message;
				}
				if (flag)
				{
					try
					{
						hqNxkYiKTR4(cSapModel2.Results.Setup.DeselectAllCasesAndCombosForOutput(), "khôi phục lựa chọn kết quả");
						foreach (KeyValuePair<string, bool> item3 in dictionary)
						{
							hqNxkYiKTR4(cSapModel2.Results.Setup.SetComboSelectedForOutput(item3.Key, item3.Value), "khôi phục tổ hợp");
						}
						foreach (KeyValuePair<string, bool> item4 in dictionary2)
						{
							hqNxkYiKTR4(cSapModel2.Results.Setup.SetCaseSelectedForOutput(item4.Key, item4.Value), "khôi phục tải");
						}
					}
					catch (Exception ex4)
					{
						string_0 = string_0 + "\n" + ex4.Message;
					}
				}
			}
		}
	}

	private static void MqKxkAXTgZ7(cSapModel cSapModel_0, string string_0, out double double_0, out double double_1, out double double_2, out double double_3)
	{
		string FileName = "";
		string MatProp = "";
		string Notes = "";
		string GUID = "";
		double T = 0.0;
		double T2 = 0.0;
		double Tf = 0.0;
		double Tw = 0.0;
		double T2b = 0.0;
		double Tfb = 0.0;
		int Color = 0;
		if (cSapModel_0.PropFrame.GetISection(string_0, ref FileName, ref MatProp, ref T, ref T2, ref Tf, ref Tw, ref T2b, ref Tfb, ref Color, ref Notes, ref GUID) != 0 || !SteelBeamClass2Calculator.vjdxEWCUWmd(T, T2, Tw, Tf, T2b, Tfb))
		{
			throw new InvalidOperationException("Không đọc được I/H đối xứng hợp lệ; không dùng tiết diện mặc định.");
		}
		double_0 = T * 1000.0;
		double_1 = T2 * 1000.0;
		double_3 = Tf * 1000.0;
		double_2 = Tw * 1000.0;
	}

	public static List<SteelBeamClass2ComboForce> kNlxkFlRYgY(int int_0, object object_1, object object_2, object object_3, object object_4, object object_5, object object_6, object object_7, object object_8)
	{
		double[][] source = new double[7][]
		{
			(double[])object_2,
			(double[])object_3,
			(double[])object_4,
			(double[])object_5,
			(double[])object_6,
			(double[])object_7,
			(double[])object_8
		};
		if (int_0 < 0 || object_1 == null || ((Array)object_1).Length < int_0 || source.Any((double[] a) => a == null || a.Length < int_0))
		{
			throw new ArgumentException("Mảng FrameForce thiếu dữ liệu; không thay nội lực thiếu bằng 0.");
		}
		List<SteelBeamClass2ComboForce> list = new List<SteelBeamClass2ComboForce>();
		int ElWbB6bbKt7;
		for (ElWbB6bbKt7 = 0; ElWbB6bbKt7 < int_0; ElWbB6bbKt7++)
		{
			if (string.IsNullOrWhiteSpace((string?)((object[])object_1)[ElWbB6bbKt7]) || source.Any((double[] a) => double.IsNaN(a[ElWbB6bbKt7]) || double.IsInfinity(a[ElWbB6bbKt7])))
			{
				throw new ArgumentException("Dòng FrameForce không hợp lệ.");
			}
			list.Add(new SteelBeamClass2ComboForce
			{
				ComboName = (string)((object[])object_1)[ElWbB6bbKt7],
				StationM = ((double[])object_2)[ElWbB6bbKt7],
				AxialForceKn = ((double[])object_3)[ElWbB6bbKt7],
				ShearForceKn = ((double[])object_4)[ElWbB6bbKt7],
				MinorShearForceKn = ((double[])object_5)[ElWbB6bbKt7],
				MajorMomentKnm = ((double[])object_6)[ElWbB6bbKt7],
				MinorMomentKnm = ((double[])object_7)[ElWbB6bbKt7],
				TorsionKnm = ((double[])object_8)[ElWbB6bbKt7],
				BimomentKnm2 = 0.0
			});
		}
		return list;
	}

	private static object GetActiveComObject(string progId)
	{
		if (Du7xkdhhjP8(progId, out var guid_) < 0)
		{
			return null;
		}
		if (GetActiveObject(ref guid_, IntPtr.Zero, out var ppunk) >= 0)
		{
			return ppunk;
		}
		return null;
	}

	private static void hqNxkYiKTR4(int int_0, string string_0)
	{
		if (int_0 != 0)
		{
			throw new InvalidOperationException($"ETABS lỗi {int_0}: {string_0}.");
		}
	}

	[DllImport("ole32.dll", EntryPoint = "CLSIDFromProgIDEx")]
	private static extern int Du7xkdhhjP8([MarshalAs(UnmanagedType.LPWStr)] string string_0, out Guid guid_0);

	[DllImport("oleaut32.dll")]
	private static extern int GetActiveObject(ref Guid rclsid, nint pvReserved, [MarshalAs(UnmanagedType.IUnknown)] out object ppunk);

	static SteelBeamClass2EtabsReader()
	{
		u3Cxkp6tF07 = new List<string>();
	}

	internal static bool fZ7mif63Fc3pXCo8IvD6()
	{
		return XhZuOs63AZkdY1ItiSB2 == null;
	}
}
