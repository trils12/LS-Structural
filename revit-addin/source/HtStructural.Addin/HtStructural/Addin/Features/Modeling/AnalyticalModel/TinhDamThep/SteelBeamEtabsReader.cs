using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSiAPIv1;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamThep;

public static class SteelBeamEtabsReader
{
	private static List<string> uQhxpVIFC1Z;

	internal static object qTXHKD6PljT8Q7iw8Yk4;

	public static List<string> l9yxdY6yKuV(out string string_0)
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

	public static List<SteelBeamItem> rFAxddP3HL5(out string string_0)
	{
		return SXLxdpqFags(null, out string_0);
	}

	public static List<SteelBeamItem> SXLxdpqFags(List<string> list_1, out string string_0)
	{
		CsiApiAssemblyResolver.Dq7MaVQPbYH();
		return NTUxdtKKrYo(list_1, out string_0);
	}

	private static List<SteelBeamItem> NTUxdtKKrYo(List<string> list_1, out string string_0)
	{
		List<SteelBeamItem> list = new List<SteelBeamItem>();
		List<string> list2 = new List<string>();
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
					string_0 = "Khong the ket noi ETABS hoac SAP2000. Hay chac chan phan mem dang mo file mo hinh.";
					return list;
				}
			}
			cSapModel cSapModel2 = ((!(obj is cOAPI cOAPI2)) ? (obj as cSapModel) : cOAPI2.SapModel);
			if (cSapModel2 != null)
			{
				eUnits presentUnits = cSapModel2.GetPresentUnits();
				if (cSapModel2.SetPresentUnits(eUnits.kN_m_C) == 0)
				{
					try
					{
						int NumberItems = 0;
						int[] ObjectType = null;
						string[] ObjectName = null;
						cSapModel2.SelectObj.GetSelected(ref NumberItems, ref ObjectType, ref ObjectName);
						List<string> list3 = new List<string>();
						if (NumberItems > 0 && ObjectType != null && ObjectName != null)
						{
							for (int i = 0; i < NumberItems; i++)
							{
								if (ObjectType[i] == 2)
								{
									list3.Add(ObjectName[i]);
								}
							}
						}
						if (list3.Count != 0)
						{
							int NumberNames = 0;
							string[] MyName = null;
							cSapModel2.RespCombo.GetNameList(ref NumberNames, ref MyName);
							List<string> list4 = new List<string>();
							if (list_1 == null || list_1.Count <= 0)
							{
								if (MyName != null && NumberNames > 0)
								{
									SteelBeamSelectCombosWindow steelBeamSelectCombosWindow2 = new SteelBeamSelectCombosWindow(MyName, uQhxpVIFC1Z);
									if (steelBeamSelectCombosWindow2.ShowDialog() != true || steelBeamSelectCombosWindow2.SelectedCombos.Count == 0)
									{
										string_0 = "Đã hủy thao tác chọn tổ hợp tải trọng.";
										return list;
									}
									list4 = steelBeamSelectCombosWindow2.SelectedCombos;
									uQhxpVIFC1Z = new List<string>(list4);
								}
							}
							else
							{
								list4 = new List<string>(list_1);
								uQhxpVIFC1Z = new List<string>(list4);
							}
							cSapModel2.Results.Setup.DeselectAllCasesAndCombosForOutput();
							if (list4.Count <= 0)
							{
								if (MyName != null)
								{
									string[] array = MyName;
									foreach (string name in array)
									{
										cSapModel2.Results.Setup.SetComboSelectedForOutput(name);
									}
								}
							}
							else
							{
								foreach (string item in list4)
								{
									cSapModel2.Results.Setup.SetComboSelectedForOutput(item);
								}
							}
							foreach (string item2 in list3)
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
								if (!(num4 >= 0.1) || double.IsNaN(num4) || double.IsInfinity(num4))
								{
									list2.Add(item2 + ": không đọc được chiều dài hợp lệ");
								}
								else
								{
									SteelBeamSectionKind sectionKind = SteelBeamSectionKind.Welded;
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
									if (cSapModel2.PropFrame.GetISection(PropName, ref FileName, ref MatProp, ref T, ref T2, ref Tf, ref Tw, ref T2b, ref Tfb, ref Color, ref Notes, ref GUID) != 0 || !SteelBeamCalculator.aWlxAIx3yeH(T, T2, Tf, Tw, T2b, Tfb))
									{
										list2.Add(item2 + " (" + PropName + "): chỉ hỗ trợ I/H đối xứng, tiết diện không đổi; không đọc được tiết diện hoặc tiết diện ngoài phạm vi");
									}
									else
									{
										double heightMm = T * 1000.0;
										double flangeWidthMm = T2 * 1000.0;
										double flangeThicknessMm = Tf * 1000.0;
										double webThicknessMm = Tw * 1000.0;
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
										if (cSapModel2.Results.FrameForce(item2, eItemTypeElm.ObjectElm, ref NumberResults, ref Obj, ref ObjSta, ref Elm, ref ElmSta, ref LoadCase, ref StepType, ref StepNum, ref P, ref V, ref V2, ref T3, ref M, ref M2) != 0 || NumberResults <= 0 || M2 == null || M2.Length < NumberResults || M == null || M.Length < NumberResults || P == null || P.Length < NumberResults || V == null || V.Length < NumberResults || ObjSta == null || ObjSta.Length < NumberResults || LoadCase == null || LoadCase.Length < NumberResults)
										{
											list2.Add(item2 + ": thiếu kết quả nội lực/trạm; cần phân tích lại mô hình");
										}
										else
										{
											string text = ((!string.IsNullOrEmpty(Story)) ? $"[{Story}] {Label} ({PropName})" : $"[ETABS] {Label} ({PropName})");
											foreach (SteelBeamComboForce item3 in SteelBeamComboForce.CvoxFD8hBnv(NumberResults, LoadCase, ObjSta, P, V, M2, M))
											{
												SteelBeamInput swytZ4xA18xBKOrHK8jd_ = new SteelBeamInput
												{
													BeamName = text + $" — trạm {item3.StationM:G6} m, dòng {item3.ResultIndex + 1}" + ((StepType != null && StepType.Length > item3.ResultIndex) ? (" (" + StepType[item3.ResultIndex] + ")") : ""),
													FrameLabel = Label,
													StationM = item3.StationM,
													ComboName = item3.ComboName,
													SourceKind = "ETABS",
													HeightMm = heightMm,
													FlangeWidthMm = flangeWidthMm,
													WebThicknessMm = webThicknessMm,
													FlangeThicknessMm = flangeThicknessMm,
													SectionKind = sectionKind,
													SpanM = num4,
													EffectiveLengthM = num4,
													MajorMomentKnm = item3.MajorMomentKnm,
													ShearForceKn = item3.ShearForceKn,
													AxialForceKn = item3.AxialForceKn,
													MinorMomentKnm = item3.MinorMomentKnm,
													MaterialPresetName = "SS400",
													FyMpa = 235.0,
													ElasticModulusMpa = 206000.0,
													GammaM = 1.05,
													GammaC = 1.0
												};
												list.Add(new SteelBeamItem(swytZ4xA18xBKOrHK8jd_));
											}
										}
									}
								}
							}
							string_0 = $"Đã lấy {list.Count} bộ nội lực tại các trạm/tổ hợp ETABS/SAP2000." + ((list2.Count <= 0) ? "" : (" Đã bỏ qua: " + string.Join("; ", list2)));
							return list;
						}
						string_0 = "Vui long chon it nhat 1 dam thep (Frame) trong ETABS truoc khi lay noi luc.";
						return list;
					}
					finally
					{
						cSapModel2.SetPresentUnits(presentUnits);
					}
				}
				throw new InvalidOperationException("Không đặt được đơn vị kN-m; đã dừng nhập.");
			}
			string_0 = "Khong lay duoc mo hinh SapModel tu phan mem ket cau.";
			return list;
		}
		catch (Exception ex)
		{
			string_0 = "Loi khi doc du lieu tu ETABS: " + ex.Message;
			return list;
		}
	}

	[DllImport("oleaut32.dll", PreserveSig = false)]
	private static extern void GetActiveObject(ref Guid rclsid, nint pvReserved, [MarshalAs(UnmanagedType.IUnknown)] out object ppunk);

	[DllImport("ole32.dll", EntryPoint = "CLSIDFromProgID", PreserveSig = false)]
	private static extern void fcuxdzgdyVC([MarshalAs(UnmanagedType.LPWStr)] string string_0, out Guid guid_0);

	private static object GetActiveObject(string progId)
	{
		fcuxdzgdyVC(progId, out var guid_);
		GetActiveObject(ref guid_, IntPtr.Zero, out var ppunk);
		return ppunk;
	}

	static SteelBeamEtabsReader()
	{
		uQhxpVIFC1Z = new List<string>();
	}

	internal static bool doVMtg6PMN5Jas3LdCDS()
	{
		return qTXHKD6PljT8Q7iw8Yk4 == null;
	}
}
