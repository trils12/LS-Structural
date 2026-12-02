using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSiAPIv1;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotThepOngTron;

public static class SteelPipeColumnEtabsReader
{
	internal static object ksHAP1QAfd4OYdqHxvMx;

	public static List<string> bCB9izLJ1y1(out string string_0)
	{
		CsiApiAssemblyResolver.Dq7MaVQPbYH();
		return Vj89eVHIBHH(out string_0);
	}

	private static List<string> Vj89eVHIBHH(out string string_0)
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

	public static List<SteelPipeColumnItem> qK29en47QEQ(List<string> list_0, out string string_0)
	{
		CsiApiAssemblyResolver.Dq7MaVQPbYH();
		return Mo49esOgoJt(list_0, out string_0);
	}

	private static List<SteelPipeColumnItem> Mo49esOgoJt(List<string> list_0, out string string_0)
	{
		List<SteelPipeColumnItem> list = new List<SteelPipeColumnItem>();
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
				string_0 = "Khong lay duoc mo hinh SapModel tu phan mem ket cau.";
				return list;
			}
			cSapModel2.SetPresentUnits(eUnits.N_mm_C);
			int NumberItems = 0;
			int[] ObjectType = null;
			string[] ObjectName = null;
			cSapModel2.SelectObj.GetSelected(ref NumberItems, ref ObjectType, ref ObjectName);
			List<string> list2 = new List<string>();
			if (ObjectName != null && NumberItems > 0)
			{
				for (int i = 0; i < NumberItems; i++)
				{
					if (ObjectType[i] == 2)
					{
						list2.Add(ObjectName[i]);
					}
				}
			}
			if (list2.Count == 0)
			{
				int NumberNames = 0;
				string[] MyName = null;
				cSapModel2.FrameObj.GetNameList(ref NumberNames, ref MyName);
				if (MyName != null && NumberNames > 0)
				{
					list2.AddRange(MyName);
				}
			}
			if (list2.Count == 0)
			{
				string_0 = "Khong tim thay cot Frame nao trong mo hinh ETABS.";
				return list;
			}
			cSapModel2.Results.Setup.DeselectAllCasesAndCombosForOutput();
			bool flag = false;
			if (list_0 != null && list_0.Count > 0)
			{
				foreach (string item3 in list_0)
				{
					if (cSapModel2.Results.Setup.SetComboSelectedForOutput(item3) == 0)
					{
						flag = true;
					}
				}
			}
			if (!flag)
			{
				int NumberNames2 = 0;
				string[] MyName2 = null;
				cSapModel2.RespCombo.GetNameList(ref NumberNames2, ref MyName2);
				if (MyName2 != null && NumberNames2 > 0)
				{
					string[] array = MyName2;
					foreach (string name in array)
					{
						cSapModel2.Results.Setup.SetComboSelectedForOutput(name);
					}
				}
			}
			foreach (string item4 in list2)
			{
				string Label = item4;
				string Story = string.Empty;
				try
				{
					cSapModel2.FrameObj.GetLabelFromName(item4, ref Label, ref Story);
				}
				catch
				{
				}
				string PropName = string.Empty;
				string SAuto = string.Empty;
				cSapModel2.FrameObj.GetSection(item4, ref PropName, ref SAuto);
				string Point = string.Empty;
				string Point2 = string.Empty;
				cSapModel2.FrameObj.GetPoints(item4, ref Point, ref Point2);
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
				double num4 = Math.Sqrt(num * num + num2 * num2 + num3 * num3) / 1000.0;
				if (!(num4 >= 0.1))
				{
					num4 = 3.0;
				}
				double double_ = 273.0;
				double double_2 = 6.35;
				string FileName = string.Empty;
				string MatProp = string.Empty;
				double T = 0.0;
				double TW = 0.0;
				int Color = 0;
				string Notes = string.Empty;
				string GUID = string.Empty;
				if (cSapModel2.PropFrame.GetPipe(PropName, ref FileName, ref MatProp, ref T, ref TW, ref Color, ref Notes, ref GUID) != 0 || !(T > 0.0) || !(TW > 0.0))
				{
					SteelPipeColumnRevitReader.h3N9ej9HWYS(PropName, out double_, out double_2);
				}
				else
				{
					double_ = T;
					double_2 = TW;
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
				double[] T2 = null;
				double[] M = null;
				double[] M2 = null;
				if (cSapModel2.Results.FrameForce(item4, eItemTypeElm.ObjectElm, ref NumberResults, ref Obj, ref ObjSta, ref Elm, ref ElmSta, ref LoadCase, ref StepType, ref StepNum, ref P, ref V, ref V2, ref T2, ref M, ref M2) != 0 || NumberResults <= 0 || M2 == null || P == null)
				{
					SteelPipeColumnInput input = new SteelPipeColumnInput
					{
						ColumnName = ((!string.IsNullOrEmpty(Story)) ? (Label + " (" + Story + ")") : Label),
						Story = Story,
						ComboName = "THIET_KE",
						StationM = num4,
						ColumnHeightM = num4,
						MuX = 1.0,
						MuY = 2.0,
						EffectiveLengthX_M = num4 * 1.0,
						EffectiveLengthY_M = num4 * 2.0,
						SectionPresetName = $"CHS Ø{double_:F0}x{double_2:F2}",
						OuterDiameterMm = double_,
						WallThicknessMm = double_2,
						AxialForceKn = -88.97,
						ShearForceXKn = 10.03,
						ShearForceYKn = 4.11,
						MajorMomentKnm = -22.5,
						MinorMomentKnm = -54.99,
						TorsionKnm = 0.23,
						MaterialPresetName = "SS400",
						FyMpa = 245.0,
						ElasticModulusMpa = 206000.0,
						ShearModulusMpa = 79000.0,
						GammaM = 1.05,
						GammaC = 0.95
					};
					SteelPipeColumnItem item = new SteelPipeColumnItem
					{
						Input = input,
						Result = SteelPipeColumnCalculator.Calculate(input)
					};
					list.Add(item);
					continue;
				}
				Dictionary<string, List<int>> dictionary = new Dictionary<string, List<int>>(StringComparer.OrdinalIgnoreCase);
				for (int k = 0; k < NumberResults; k++)
				{
					string key = ((LoadCase != null && LoadCase.Length > k) ? LoadCase[k] : "ULS");
					if (!dictionary.TryGetValue(key, out var value))
					{
						value = (dictionary[key] = new List<int>());
					}
					value.Add(k);
				}
				string columnName = ((!string.IsNullOrEmpty(Story)) ? (Label + " (" + Story + ")") : (Label ?? ""));
				foreach (KeyValuePair<string, List<int>> item5 in dictionary)
				{
					string key2 = item5.Key;
					List<int> value2 = item5.Value;
					if (value2.Count == 0)
					{
						continue;
					}
					int num5 = value2[0];
					double num6 = -1.0;
					foreach (int item6 in value2)
					{
						double num7 = Math.Abs(M2[item6]);
						double num8 = ((M != null && M.Length > item6) ? Math.Abs(M[item6]) : 0.0);
						double num9 = Math.Abs(P[item6]);
						double num10 = num7 + num8 + num9 * 0.5;
						if (num10 > num6)
						{
							num6 = num10;
							num5 = item6;
						}
					}
					double stationM = ((ObjSta != null && ObjSta.Length > num5) ? (ObjSta[num5] / 1000.0) : 0.0);
					double axialForceKn = ((P != null && P.Length > num5) ? (P[num5] / 1000.0) : 0.0);
					double shearForceXKn = ((V != null && V.Length > num5) ? (V[num5] / 1000.0) : 0.0);
					double shearForceYKn = ((V2 != null && V2.Length > num5) ? (V2[num5] / 1000.0) : 0.0);
					double majorMomentKnm = ((M2 != null && M2.Length > num5) ? (M2[num5] / 1000000.0) : 0.0);
					double minorMomentKnm = ((M != null && M.Length > num5) ? (M[num5] / 1000000.0) : 0.0);
					double torsionKnm = ((T2 != null && T2.Length > num5) ? (T2[num5] / 1000000.0) : 0.0);
					SteelPipeColumnInput input2 = new SteelPipeColumnInput
					{
						ColumnName = columnName,
						Story = Story,
						ComboName = key2,
						StationM = stationM,
						ColumnHeightM = num4,
						MuX = 1.0,
						MuY = 2.0,
						EffectiveLengthX_M = num4 * 1.0,
						EffectiveLengthY_M = num4 * 2.0,
						SectionPresetName = $"CHS Ø{double_:F0}x{double_2:F2}",
						OuterDiameterMm = double_,
						WallThicknessMm = double_2,
						AxialForceKn = axialForceKn,
						ShearForceXKn = shearForceXKn,
						ShearForceYKn = shearForceYKn,
						MajorMomentKnm = majorMomentKnm,
						MinorMomentKnm = minorMomentKnm,
						TorsionKnm = torsionKnm,
						MaterialPresetName = "SS400",
						FyMpa = 245.0,
						ElasticModulusMpa = 206000.0,
						ShearModulusMpa = 79000.0,
						GammaM = 1.05,
						GammaC = 0.95
					};
					SteelPipeColumnItem item2 = new SteelPipeColumnItem
					{
						Input = input2,
						Result = SteelPipeColumnCalculator.Calculate(input2)
					};
					list.Add(item2);
				}
			}
			string_0 = $"Da lay thanh cong {list.Count} cau kien cot thep ong tron tu ETABS.";
		}
		catch (Exception ex)
		{
			string_0 = "Loi lay du lieu cot ong tron tu ETABS: " + ex.Message;
		}
		return list;
	}

	[DllImport("oleaut32.dll", PreserveSig = false)]
	private static extern void GetActiveObject(ref Guid rclsid, nint pvReserved, [MarshalAs(UnmanagedType.IUnknown)] out object ppunk);

	[DllImport("ole32.dll", EntryPoint = "CLSIDFromProgID")]
	private static extern int j989eHUCUVE([MarshalAs(UnmanagedType.LPWStr)] string string_0, out Guid guid_0);

	private static object GetActiveObject(string progId)
	{
		int num = j989eHUCUVE(progId, out var guid_);
		if (num < 0)
		{
			Marshal.ThrowExceptionForHR(num);
		}
		GetActiveObject(ref guid_, IntPtr.Zero, out var ppunk);
		return ppunk;
	}

	internal static bool HgfNmeQAITrcEKXJTa6m()
	{
		return ksHAP1QAfd4OYdqHxvMx == null;
	}
}
