using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSiAPIv1;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamHopThep;

public static class SteelBoxBeamEtabsReader
{
	private static List<string> y0vxENUrN4c;

	private static object E02r0D6TthMokjc0rfXm;

	public static List<string> wWbxEC9cOVv(out string string_0)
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
				string_0 = "Không thể kết nối với ETABS đang chạy qua COM ROT.";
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

	public static List<SteelBoxBeamInput> lAGxEinLYxk(out string string_0)
	{
		return kqixEeWvNm1(null, out string_0);
	}

	public static List<SteelBoxBeamInput> kqixEeWvNm1(List<string> list_1, out string string_0)
	{
		List<SteelBoxBeamInput> list = new List<SteelBoxBeamInput>();
		cOAPI cOAPI2 = null;
		try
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
			if (cOAPI2 == null)
			{
				string_0 = "Đối tượng ETABS OAPI là null.";
				return list;
			}
			cSapModel sapModel = cOAPI2.SapModel;
			if (sapModel == null)
			{
				string_0 = "Không thể truy cập SapModel từ ETABS.";
				return list;
			}
			int NumberItems = 0;
			int[] ObjectType = null;
			string[] ObjectName = null;
			if (sapModel.SelectObj.GetSelected(ref NumberItems, ref ObjectType, ref ObjectName) != 0 || NumberItems == 0 || ObjectName == null)
			{
				string_0 = "Vui lòng chọn ít nhất một dầm thép hộp trong ETABS trước khi bấm lấy dữ liệu.";
				return list;
			}
			List<string> list2 = new List<string>();
			for (int i = 0; i < NumberItems; i++)
			{
				if (ObjectType[i] == 2)
				{
					list2.Add(ObjectName[i]);
				}
			}
			if (list2.Count == 0)
			{
				string_0 = "Các đối tượng đang chọn không có phần tử Frame (Dầm/Cột).";
				return list;
			}
			int NumberNames = 0;
			string[] MyName = null;
			sapModel.RespCombo.GetNameList(ref NumberNames, ref MyName);
			List<string> list3 = new List<string>();
			if (list_1 == null || list_1.Count <= 0)
			{
				if (MyName != null && NumberNames > 0)
				{
					list3 = new List<string>(MyName);
				}
			}
			else
			{
				list3 = new List<string>(list_1);
				y0vxENUrN4c = new List<string>(list3);
			}
			sapModel.Results.Setup.DeselectAllCasesAndCombosForOutput();
			if (list3.Count <= 0)
			{
				if (MyName != null)
				{
					string[] array = MyName;
					foreach (string name in array)
					{
						sapModel.Results.Setup.SetComboSelectedForOutput(name);
					}
				}
			}
			else
			{
				foreach (string item3 in list3)
				{
					sapModel.Results.Setup.SetComboSelectedForOutput(item3);
				}
			}
			int num = 0;
			foreach (string item4 in list2)
			{
				try
				{
					string PropName = string.Empty;
					string SAuto = string.Empty;
					sapModel.FrameObj.GetSection(item4, ref PropName, ref SAuto);
					double double_ = 100.0;
					double double_2 = 100.0;
					double double_3 = 6.0;
					double double_4 = 6.0;
					try
					{
						string FileName = string.Empty;
						string MatProp = string.Empty;
						double T = 0.0;
						double T2 = 0.0;
						double Tf = 0.0;
						double Tw = 0.0;
						int Color = 0;
						string Notes = string.Empty;
						string GUID = string.Empty;
						if (sapModel.PropFrame.GetTube(PropName, ref FileName, ref MatProp, ref T, ref T2, ref Tf, ref Tw, ref Color, ref Notes, ref GUID) != 0 || !(T > 0.0) || !(T2 > 0.0))
						{
							IfCxEl4EaqK(PropName, ref double_, ref double_2, ref double_3, ref double_4);
						}
						else
						{
							double num2 = EZxxEMlMxYX(sapModel.GetPresentUnits());
							double_ = T * num2;
							double_2 = T2 * num2;
							double_4 = Tf * num2;
							double_3 = Tw * num2;
						}
					}
					catch
					{
						IfCxEl4EaqK(PropName, ref double_, ref double_2, ref double_3, ref double_4);
					}
					double num3 = 3.0;
					try
					{
						string Point = string.Empty;
						string Point2 = string.Empty;
						sapModel.FrameObj.GetPoints(item4, ref Point, ref Point2);
						double X = 0.0;
						double Y = 0.0;
						double Z = 0.0;
						double X2 = 0.0;
						double Y2 = 0.0;
						double Z2 = 0.0;
						sapModel.PointObj.GetCoordCartesian(Point, ref X, ref Y, ref Z);
						sapModel.PointObj.GetCoordCartesian(Point2, ref X2, ref Y2, ref Z2);
						double num4 = X2 - X;
						double num5 = Y2 - Y;
						double num6 = Z2 - Z;
						double num7 = Math.Sqrt(num4 * num4 + num5 * num5 + num6 * num6);
						eUnits presentUnits = sapModel.GetPresentUnits();
						num3 = num7 * v4HxE9PVINQ(presentUnits);
						if (num3 <= 0.05)
						{
							num3 = 3.0;
						}
					}
					catch
					{
						num3 = 3.0;
					}
					string story = "---";
					try
					{
						string Label = string.Empty;
						string Story = string.Empty;
						sapModel.FrameObj.GetLabelFromName(item4, ref Label, ref Story);
						if (!string.IsNullOrEmpty(Story))
						{
							story = Story;
						}
					}
					catch
					{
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
					int num8 = sapModel.Results.FrameForce(item4, eItemTypeElm.Element, ref NumberResults, ref Obj, ref ObjSta, ref Elm, ref ElmSta, ref LoadCase, ref StepType, ref StepNum, ref P, ref V, ref V2, ref T3, ref M, ref M2);
					eUnits presentUnits2 = sapModel.GetPresentUnits();
					double num9 = w1vxExnASMm(presentUnits2);
					double num10 = twdxEmseIPO(presentUnits2);
					if (num8 != 0 || NumberResults <= 0 || LoadCase == null)
					{
						SteelBoxBeamInput item = new SteelBoxBeamInput
						{
							BeamName = item4 + " (" + PropName + ")",
							Story = story,
							ComboName = ((list3.Count <= 0) ? "ULS_01" : list3[0]),
							SpanM = num3,
							EffectiveLengthM = num3,
							HeightMm = double_,
							WidthMm = double_2,
							WebThicknessMm = double_3,
							FlangeThicknessMm = double_4,
							AxialForceKn = -5.0,
							ShearForceKn = 7.0,
							MajorMomentKnm = 20.0,
							MinorMomentKnm = 3.0,
							MaterialPresetName = "CCT38",
							FyMpa = 240.0,
							GammaM = 1.05,
							GammaC = 0.95
						};
						list.Add(item);
						num++;
						continue;
					}
					Dictionary<string, List<int>> dictionary = new Dictionary<string, List<int>>(StringComparer.OrdinalIgnoreCase);
					for (int k = 0; k < NumberResults; k++)
					{
						string key = LoadCase[k] ?? "ULS";
						if (!dictionary.ContainsKey(key))
						{
							dictionary[key] = new List<int>();
						}
						dictionary[key].Add(k);
					}
					foreach (KeyValuePair<string, List<int>> item5 in dictionary)
					{
						string key2 = item5.Key;
						List<int> value = item5.Value;
						int num11 = value[0];
						double num12 = 0.0;
						foreach (int item6 in value)
						{
							double num13 = Math.Abs((M2 == null) ? 0.0 : M2[item6]);
							if (num13 >= num12)
							{
								num12 = num13;
								num11 = item6;
							}
						}
						double axialForceKn = ((P == null) ? 0.0 : P[num11]) * num9;
						double shearForceKn = ((V == null) ? 0.0 : V[num11]) * num9;
						double minorMomentKnm = ((M == null) ? 0.0 : M[num11]) * num10;
						double majorMomentKnm = ((M2 == null) ? 0.0 : M2[num11]) * num10;
						double stationM = ((ObjSta == null) ? 0.0 : (ObjSta[num11] * v4HxE9PVINQ(presentUnits2)));
						SteelBoxBeamInput item2 = new SteelBoxBeamInput
						{
							BeamName = item4 + " (" + PropName + ")",
							Story = story,
							ComboName = key2,
							StationM = stationM,
							SpanM = num3,
							EffectiveLengthM = num3,
							HeightMm = double_,
							WidthMm = double_2,
							WebThicknessMm = double_3,
							FlangeThicknessMm = double_4,
							AxialForceKn = axialForceKn,
							ShearForceKn = shearForceKn,
							MajorMomentKnm = majorMomentKnm,
							MinorMomentKnm = minorMomentKnm,
							MaterialPresetName = "CCT38",
							FyMpa = 240.0,
							GammaM = 1.05,
							GammaC = 0.95
						};
						list.Add(item2);
					}
					num++;
				}
				catch
				{
				}
			}
			if (list.Count <= 0)
			{
				string_0 = "Không đọc được dữ liệu dầm thép hộp nào từ ETABS.";
			}
			else
			{
				string_0 = $"Đã tải thành công {list.Count} cấu kiện dầm hộp từ ETABS ({num} dầm).";
			}
		}
		catch (Exception ex)
		{
			string_0 = "Lỗi khi đọc OAPI ETABS: " + ex.Message;
		}
		return list;
	}

	private static void IfCxEl4EaqK(string string_0, ref double double_0, ref double double_1, ref double double_2, ref double double_3)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return;
		}
		string[] array = string_0.ToUpperInvariant().Replace("BOX", "").Replace("HSS", "")
			.Replace("TUBE", "")
			.Trim()
			.Split(new char[4] { 'X', '*', '-', '_' }, StringSplitOptions.RemoveEmptyEntries);
		if (array.Length < 4)
		{
			if (array.Length != 3)
			{
				if (array.Length == 2)
				{
					double.TryParse(array[0], out double_0);
					double.TryParse(array[1], out double_2);
					double_1 = double_0;
					double_3 = double_2;
				}
			}
			else
			{
				double.TryParse(array[0], out double_0);
				double.TryParse(array[1], out double_1);
				double.TryParse(array[2], out double_2);
				double_3 = double_2;
			}
		}
		else
		{
			double.TryParse(array[0], out double_0);
			double.TryParse(array[1], out double_1);
			double.TryParse(array[2], out double_2);
			double.TryParse(array[3], out double_3);
		}
		if (!(double_0 > 0.0))
		{
			double_0 = 100.0;
		}
		if (!(double_1 > 0.0))
		{
			double_1 = 100.0;
		}
		if (!(double_2 > 0.0))
		{
			double_2 = 6.0;
		}
		if (!(double_3 > 0.0))
		{
			double_3 = double_2;
		}
	}

	private static double EZxxEMlMxYX(eUnits eUnits_0)
	{
		switch (eUnits_0)
		{
		case eUnits.kN_cm_C:
		case eUnits.kgf_cm_C:
		case eUnits.N_cm_C:
		case eUnits.Ton_cm_C:
			return 10.0;
		case eUnits.kN_mm_C:
		case eUnits.N_mm_C:
		case eUnits.Ton_mm_C:
			return 1.0;
		case eUnits.kN_m_C:
		case eUnits.kgf_m_C:
		case eUnits.N_m_C:
		case eUnits.Ton_m_C:
			return 1000.0;
		case eUnits.lb_in_F:
		case eUnits.kip_in_F:
			return 25.4;
		case eUnits.lb_ft_F:
		case eUnits.kip_ft_F:
			return 304.8;
		default:
			return 1000.0;
		}
	}

	private static double v4HxE9PVINQ(eUnits eUnits_0)
	{
		return EZxxEMlMxYX(eUnits_0) / 1000.0;
	}

	private static double w1vxExnASMm(eUnits eUnits_0)
	{
		switch (eUnits_0)
		{
		case eUnits.Ton_mm_C:
		case eUnits.Ton_m_C:
		case eUnits.Ton_cm_C:
			return 9.80665;
		case eUnits.kN_mm_C:
		case eUnits.kN_m_C:
		case eUnits.kN_cm_C:
			return 1.0;
		case eUnits.N_mm_C:
		case eUnits.N_m_C:
		case eUnits.N_cm_C:
			return 0.001;
		case eUnits.kip_in_F:
		case eUnits.kip_ft_F:
			return 4.44822;
		case eUnits.lb_in_F:
		case eUnits.lb_ft_F:
			return 0.00444822;
		default:
			return 1.0;
		}
	}

	private static double twdxEmseIPO(eUnits eUnits_0)
	{
		return w1vxExnASMm(eUnits_0) * v4HxE9PVINQ(eUnits_0);
	}

	private static object GetActiveComObject(string progId)
	{
		if (s0HxEjqp3BV(progId, out var guid_) < 0)
		{
			return null;
		}
		if (GetActiveObject(ref guid_, IntPtr.Zero, out var ppunk) < 0)
		{
			return null;
		}
		return ppunk;
	}

	[DllImport("ole32.dll", EntryPoint = "CLSIDFromProgIDEx")]
	private static extern int s0HxEjqp3BV([MarshalAs(UnmanagedType.LPWStr)] string string_0, out Guid guid_0);

	[DllImport("oleaut32.dll")]
	private static extern int GetActiveObject(ref Guid rclsid, nint pvReserved, [MarshalAs(UnmanagedType.IUnknown)] out object ppunk);

	static SteelBoxBeamEtabsReader()
	{
		y0vxENUrN4c = new List<string>();
	}

	internal static bool RyrJIW6TzSP6EfYycjZo()
	{
		return E02r0D6TthMokjc0rfXm == null;
	}
}
