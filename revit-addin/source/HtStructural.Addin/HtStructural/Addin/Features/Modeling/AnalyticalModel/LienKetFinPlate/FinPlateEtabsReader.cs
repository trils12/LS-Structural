using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using CSiAPIv1;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetFinPlate;

public static class FinPlateEtabsReader
{
	internal static object ERvlKP69QNQPrN3aNXZF;

	[DllImport("ole32.dll", EntryPoint = "CLSIDFromProgID", PreserveSig = false)]
	private static extern void eYhxGCXpwoA([MarshalAs(UnmanagedType.LPWStr)] string string_0, out Guid guid_0);

	[DllImport("oleaut32.dll", PreserveSig = false)]
	private static extern void GetActiveObject(ref Guid id, nint reserved, [MarshalAs(UnmanagedType.IUnknown)] out object value);

	private static cSapModel Connect()
	{
		eYhxGCXpwoA("CSI.ETABS.API.ETABSObject", out var guid_);
		GetActiveObject(ref guid_, IntPtr.Zero, out var value);
		return ((cOAPI)value).SapModel;
	}

	private static void Ok(int code, object action)
	{
		if (code != 0)
		{
			throw new InvalidOperationException("ETABS: " + (string)action + " (" + code + ")");
		}
	}

	public static List<string> mpWxGiNaKgY()
	{
		CsiApiAssemblyResolver.Dq7MaVQPbYH();
		return yWFxGe9QBh1();
	}

	private static List<string> yWFxGe9QBh1()
	{
		cSapModel cSapModel2 = Connect();
		int NumberNames = 0;
		string[] MyName = null;
		Ok(cSapModel2.RespCombo.GetNameList(ref NumberNames, ref MyName), "đọc tổ hợp");
		return (MyName ?? new string[0]).ToList();
	}

	public static List<FinPlateSavedItem> VnSxGlcsmU5(List<string> list_0, FinPlateInput finPlateInput_0)
	{
		CsiApiAssemblyResolver.Dq7MaVQPbYH();
		return HcYxGMC2q61(list_0, finPlateInput_0);
	}

	private static List<FinPlateSavedItem> HcYxGMC2q61(List<string> list_0, FinPlateInput finPlateInput_0)
	{
		if (list_0.Count != 0)
		{
			cSapModel cSapModel2 = Connect();
			eUnits presentUnits = cSapModel2.GetPresentUnits();
			int NumberItems = 0;
			int[] YkfbJRuiMpG = null;
			string[] TSBbJJQ3A55 = null;
			Ok(cSapModel2.SelectObj.GetSelected(ref NumberItems, ref YkfbJRuiMpG, ref TSBbJJQ3A55), "đọc lựa chọn");
			if (NumberItems == 0 || YkfbJRuiMpG == null || TSBbJJQ3A55 == null || YkfbJRuiMpG.Length < NumberItems || TSBbJJQ3A55.Length < NumberItems)
			{
				throw new InvalidOperationException("Chọn frame dầm phụ trong ETABS.");
			}
			List<string> list = (from i in Enumerable.Range(0, NumberItems)
				where YkfbJRuiMpG[i] == 2
				select TSBbJJQ3A55[i]).Distinct().ToList();
			if (list.Count == 0 || list.Count > 200)
			{
				throw new InvalidOperationException("Chọn từ 1 đến 200 frame dầm phụ.");
			}
			Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
			Dictionary<string, bool> dictionary2 = new Dictionary<string, bool>();
			int NumberNames = 0;
			string[] MyName = null;
			Ok(cSapModel2.RespCombo.GetNameList(ref NumberNames, ref MyName), "đọc trạng thái tổ hợp");
			string[] array = MyName ?? new string[0];
			foreach (string text in array)
			{
				bool Selected = false;
				Ok(cSapModel2.Results.Setup.GetComboSelectedForOutput(text, ref Selected), "đọc lựa chọn " + text);
				dictionary[text] = Selected;
			}
			NumberNames = 0;
			MyName = null;
			Ok(cSapModel2.LoadCases.GetNameList(ref NumberNames, ref MyName), "đọc load cases");
			array = MyName ?? new string[0];
			foreach (string text2 in array)
			{
				bool Selected2 = false;
				Ok(cSapModel2.Results.Setup.GetCaseSelectedForOutput(text2, ref Selected2), "đọc lựa chọn " + text2);
				dictionary2[text2] = Selected2;
			}
			List<FinPlateSavedItem> list2 = new List<FinPlateSavedItem>();
			try
			{
				Ok(cSapModel2.SetPresentUnits(eUnits.kN_m_C), "đổi đơn vị");
				Ok(cSapModel2.Results.Setup.DeselectAllCasesAndCombosForOutput(), "chuẩn bị xuất kết quả");
				foreach (string item in list_0)
				{
					Ok(cSapModel2.Results.Setup.SetComboSelectedForOutput(item), "chọn tổ hợp " + item);
				}
				foreach (string item2 in list)
				{
					list2.AddRange(qgXxG93x72B(cSapModel2, item2, finPlateInput_0));
				}
				return list2;
			}
			finally
			{
				List<string> list3 = new List<string>();
				foreach (KeyValuePair<string, bool> item3 in dictionary)
				{
					try
					{
						Ok(cSapModel2.Results.Setup.SetComboSelectedForOutput(item3.Key, item3.Value), item3.Key);
					}
					catch (Exception ex)
					{
						list3.Add(ex.Message);
					}
				}
				foreach (KeyValuePair<string, bool> item4 in dictionary2)
				{
					try
					{
						Ok(cSapModel2.Results.Setup.SetCaseSelectedForOutput(item4.Key, item4.Value), item4.Key);
					}
					catch (Exception ex2)
					{
						list3.Add(ex2.Message);
					}
				}
				try
				{
					Ok(cSapModel2.SetPresentUnits(presentUnits), "khôi phục đơn vị");
				}
				catch (Exception ex3)
				{
					list3.Add(ex3.Message);
				}
				if (list3.Count > 0)
				{
					throw new InvalidOperationException("Không khôi phục đủ trạng thái ETABS: " + string.Join("; ", list3));
				}
			}
		}
		throw new InvalidOperationException("Tick các tổ hợp cần nạp.");
	}

	private static List<FinPlateSavedItem> qgXxG93x72B(cSapModel cSapModel_0, string string_0, FinPlateInput finPlateInput_0)
	{
		string PropName = "";
		string SAuto = "";
		Ok(cSapModel_0.FrameObj.GetSection(string_0, ref PropName, ref SAuto), "đọc tiết diện " + string_0);
		string FileName = "";
		string MatProp = "";
		string Notes = "";
		string GUID = "";
		int Color = 0;
		double T = 0.0;
		double T2 = 0.0;
		double Tf = 0.0;
		double Tw = 0.0;
		double T2b = 0.0;
		double Tfb = 0.0;
		Ok(cSapModel_0.PropFrame.GetISection(PropName, ref FileName, ref MatProp, ref T, ref T2, ref Tf, ref Tw, ref T2b, ref Tfb, ref Color, ref Notes, ref GUID), "chỉ nhận I/H lăng trụ: " + string_0);
		if (!(T > 0.0) || T2 <= 0.0 || Tw <= 0.0 || Tf <= 0.0 || Math.Abs(T2b - T2) > 1E-06 || !(Math.Abs(Tfb - Tf) <= 1E-06))
		{
			throw new InvalidOperationException("Tiết diện không phải I/H đối xứng hợp lệ: " + string_0);
		}
		double Ang = 0.0;
		bool Advanced = false;
		Ok(cSapModel_0.FrameObj.GetLocalAxes(string_0, ref Ang, ref Advanced), "trục cục bộ " + string_0);
		if (Advanced || !(Math.Abs(Ang) <= 1E-06))
		{
			throw new InvalidOperationException("V1 cần trục 2 hướng lên, không quay/advanced axes: " + string_0);
		}
		string Point = "";
		string Point2 = "";
		Ok(cSapModel_0.FrameObj.GetPoints(string_0, ref Point, ref Point2), "điểm đầu cuối");
		double X = 0.0;
		double Y = 0.0;
		double Z = 0.0;
		double X2 = 0.0;
		double Y2 = 0.0;
		double Z2 = 0.0;
		Ok(cSapModel_0.PointObj.GetCoordCartesian(Point, ref X, ref Y, ref Z), "điểm I");
		Ok(cSapModel_0.PointObj.GetCoordCartesian(Point2, ref X2, ref Y2, ref Z2), "điểm J");
		double cmvbJvJ2cOO = Math.Sqrt((X2 - X) * (X2 - X) + (Y2 - Y) * (Y2 - Y) + (Z2 - Z) * (Z2 - Z));
		if (!(cmvbJvJ2cOO >= 0.01) || !(Math.Abs(Z2 - Z) <= 1E-05))
		{
			throw new InvalidOperationException("Chỉ nhận dầm ngang: " + string_0);
		}
		bool AutoOffset = false;
		double Length = 0.0;
		double Length2 = 0.0;
		double RZ = 0.0;
		Ok(cSapModel_0.FrameObj.GetEndLengthOffset(string_0, ref AutoOffset, ref Length, ref Length2, ref RZ), "end offsets");
		int n = 0;
		string[] Obj = null;
		string[] Elm = null;
		string[] LoadCase = null;
		string[] StepType = null;
		double[] VG4bJbSwvtw = null;
		double[] ElmSta = null;
		double[] StepNum = null;
		double[] P = null;
		double[] V = null;
		double[] V2 = null;
		double[] T3 = null;
		double[] M = null;
		double[] M2 = null;
		Ok(cSapModel_0.Results.FrameForce(string_0, eItemTypeElm.ObjectElm, ref n, ref Obj, ref VG4bJbSwvtw, ref Elm, ref ElmSta, ref LoadCase, ref StepType, ref StepNum, ref P, ref V, ref V2, ref T3, ref M, ref M2), "nội lực " + string_0);
		if (n <= 0 || new Array[13]
		{
			Obj, VG4bJbSwvtw, Elm, ElmSta, LoadCase, StepType, StepNum, P, V, V2,
			T3, M, M2
		}.Any((Array a) => a == null || a.Length < n))
		{
			throw new InvalidOperationException("Thiếu kết quả phân tích: " + string_0);
		}
		List<FinPlateSavedItem> list = new List<FinPlateSavedItem>();
		bool[] array = new bool[2] { true, false };
		foreach (bool flag in array)
		{
			double cGLbJGQgNgi = ((!flag) ? (cmvbJvJ2cOO - Length2) : Length);
			List<int> list2 = (from i in Enumerable.Range(0, n)
				where Math.Abs(VG4bJbSwvtw[i] - cGLbJGQgNgi) < Math.Max(1E-05, cmvbJvJ2cOO * 1E-06)
				select i).ToList();
			if (list2.Count != 0)
			{
				FinPlateInput finPlateInput = finPlateInput_0.Copy();
				finPlateInput.ConnectionId = string_0 + "-" + ((!flag) ? "J" : "I");
				finPlateInput.SecondaryName = string_0 + " / " + PropName;
				finPlateInput.SecondaryUniqueId = "";
				finPlateInput.PrimaryUniqueId = "";
				finPlateInput.SecondaryH = T * 1000.0;
				finPlateInput.SecondaryB = T2 * 1000.0;
				finPlateInput.SecondaryTf = Tf * 1000.0;
				finPlateInput.SecondaryTw = Tw * 1000.0;
				finPlateInput.LoadX = finPlateInput.BeamStart;
				finPlateInput.LoadY = finPlateInput.SecondaryZ;
				finPlateInput.Source = $"ETABS {string_0}, đầu {((!flag) ? "J" : "I")}, station {cGLbJGQgNgi:0.######} m; offset I/J={Length:0.###}/{Length2:0.###} m. Local 2 lên trên. N=P; V={((!flag) ? "−V2" : "V2")}; M=M3. X tải tại mặt đầu dầm; xác nhận vị trí mặt hàn và vật liệu riêng.";
				List<FinPlateCombo> list3 = new List<FinPlateCombo>();
				foreach (int item in list2)
				{
					string unsupportedReason = "";
					if (string.Equals(StepType[item], "Max", StringComparison.OrdinalIgnoreCase) || string.Equals(StepType[item], "Min", StringComparison.OrdinalIgnoreCase))
					{
						unsupportedReason = "Ket qua bao Max/Min khong dam bao N,V,M dong thoi. Chon to hop tuyen tinh hoac buoc ket qua dong thoi.";
					}
					list3.Add(new FinPlateCombo
					{
						Name = LoadCase[item] + " / " + StepType[item] + " " + StepNum[item].ToString("0.###"),
						N = P[item],
						V = ((!flag) ? (0.0 - V[item]) : V[item]),
						M = M2[item],
						Source = finPlateInput.Source,
						UnsupportedReason = unsupportedReason
					});
				}
				list.Add(new FinPlateSavedItem
				{
					Input = finPlateInput,
					Combos = list3
				});
				continue;
			}
			throw new InvalidOperationException("Không có output station tại đầu " + ((!flag) ? "J" : "I") + " của " + string_0 + "; không thay bằng station giữa nhịp.");
		}
		return list;
	}

	internal static bool yKaqmn696r5SjWK3wbxh()
	{
		return ERvlKP69QNQPrN3aNXZF == null;
	}
}
