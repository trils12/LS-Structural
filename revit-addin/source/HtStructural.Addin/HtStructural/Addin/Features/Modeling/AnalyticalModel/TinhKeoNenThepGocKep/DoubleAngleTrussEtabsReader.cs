using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSiAPIv1;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepGocKep;

public static class DoubleAngleTrussEtabsReader
{
	internal static object iWRVP6Q4kKurNns2Upce;

	public static List<string> XIOMpQlcANq(out string string_0)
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
					string_0 = "Khong the ket noi ETABS hoac SAP2000. Hay chac chan phan mem dang mo.";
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
			string_0 = "Loi khi tai to hop tu ETABS: " + ex.Message;
		}
		return list;
	}

	public static List<DoubleAngleTrussItem> N94Mp6aSZ7k(List<string> list_0, out string string_0)
	{
		List<DoubleAngleTrussItem> list = new List<DoubleAngleTrussItem>();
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
					string_0 = "Khong the ket noi ETABS hoac SAP2000. Vui long mo file va chay Run Analysis.";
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
				string_0 = "Khong tim thay phan tu Frame nao trong mo hinh ETABS.";
				return list;
			}
			cSapModel2.Results.Setup.DeselectAllCasesAndCombosForOutput();
			if (list_0 == null || list_0.Count <= 0)
			{
				int NumberNames2 = 0;
				string[] MyName2 = null;
				cSapModel2.RespCombo.GetNameList(ref NumberNames2, ref MyName2);
				if (MyName2 != null)
				{
					string[] array = MyName2;
					foreach (string name in array)
					{
						cSapModel2.Results.Setup.SetComboSelectedForOutput(name);
					}
				}
			}
			else
			{
				foreach (string item in list_0)
				{
					cSapModel2.Results.Setup.SetComboSelectedForOutput(item);
				}
			}
			foreach (string item2 in list2)
			{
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
				double num = Math.Sqrt(Math.Pow(X2 - X, 2.0) + Math.Pow(Y2 - Y, 2.0) + Math.Pow(Z2 - Z, 2.0)) / 1000.0;
				if (!(num >= 0.05))
				{
					num = 1.0;
				}
				string Label = string.Empty;
				string Story = string.Empty;
				cSapModel2.FrameObj.GetLabelFromName(item2, ref Label, ref Story);
				if (string.IsNullOrWhiteSpace(Label))
				{
					Label = item2;
				}
				double value = 120.0;
				double value2 = 80.0;
				double value3 = 8.0;
				double value4 = 10.0;
				string FileName = string.Empty;
				string MatProp = string.Empty;
				double T = 0.0;
				double T2 = 0.0;
				double Tf = 0.0;
				double Tw = 0.0;
				double Dis = 0.0;
				int Color = 0;
				string Notes = string.Empty;
				string GUID = string.Empty;
				if (cSapModel2.PropFrame.GetDblAngle(PropName, ref FileName, ref MatProp, ref T, ref T2, ref Tf, ref Tw, ref Dis, ref Color, ref Notes, ref GUID) != 0 || !(T > 0.0))
				{
					DoubleAngleTrussRevitReader.zmsMpuKyuRX(PropName, out var double_, out var double_2, out var double_3, out var double_4);
					if (!(double_ <= 0.0))
					{
						value = double_;
					}
					if (!(double_2 <= 0.0))
					{
						value2 = double_2;
					}
					if (!(double_3 <= 0.0))
					{
						value3 = double_3;
					}
					if (double_4 > 0.0)
					{
						value4 = double_4;
					}
				}
				else
				{
					value2 = T;
					value = T2;
					value3 = ((Tw <= 0.0) ? Tf : Tw);
					if (Dis > 0.0)
					{
						value4 = Dis;
					}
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
				cSapModel2.Results.FrameForce(item2, eItemTypeElm.Element, ref NumberResults, ref Obj, ref ObjSta, ref Elm, ref ElmSta, ref LoadCase, ref StepType, ref StepNum, ref P, ref V, ref V2, ref T3, ref M, ref M2);
				if (NumberResults <= 0 || P == null)
				{
					DoubleAngleTrussItem doubleAngleTrussItem2 = new DoubleAngleTrussItem();
					doubleAngleTrussItem2.Input.SectionName = (string.IsNullOrWhiteSpace(PropName) ? $"2L {value:F0}x{value2:F0}x{value3:F1}x{value4:F0}" : PropName);
					doubleAngleTrussItem2.Input.MemberLabel = Label;
					doubleAngleTrussItem2.Input.StationM = 0.0;
					doubleAngleTrussItem2.Input.LengthM = Math.Round(num, 2);
					doubleAngleTrussItem2.Input.LegBMm = Math.Round(value, 1);
					doubleAngleTrussItem2.Input.LegHMm = Math.Round(value2, 1);
					doubleAngleTrussItem2.Input.ThicknessTMm = Math.Round(value3, 1);
					doubleAngleTrussItem2.Input.GussetDeltaMm = Math.Round(value4, 1);
					doubleAngleTrussItem2.Input.ComboName = "N/A";
					doubleAngleTrussItem2.Input.AxialForceNKn = 0.0;
					doubleAngleTrussItem2.Input.MuX = 1.0;
					doubleAngleTrussItem2.Input.MuY = 0.8636;
					doubleAngleTrussItem2.Input.LamLimitComp = 200.0;
					doubleAngleTrussItem2.Input.LamLimitTens = 400.0;
					list.Add(doubleAngleTrussItem2);
					continue;
				}
				double num2 = 0.0;
				string text = string.Empty;
				double num3 = 0.0;
				double num4 = 0.0;
				string text2 = string.Empty;
				double num5 = 0.0;
				for (int k = 0; k < NumberResults; k++)
				{
					double num6 = P[k] / 1000.0;
					double num7 = ((ObjSta == null) ? 0.0 : (ObjSta[k] / 1000.0));
					string text3 = ((LoadCase == null) ? "COMBO" : LoadCase[k]);
					if (!(num6 <= num2))
					{
						num2 = num6;
						text = text3;
						num3 = num7;
					}
					if (!(num6 >= num4))
					{
						num4 = num6;
						text2 = text3;
						num5 = num7;
					}
				}
				double value5 = ((Math.Abs(num4) < Math.Abs(num2)) ? num2 : num4);
				string comboName = ((Math.Abs(num4) < Math.Abs(num2)) ? text : text2);
				double value6 = ((Math.Abs(num4) < Math.Abs(num2)) ? num3 : num5);
				DoubleAngleTrussItem doubleAngleTrussItem3 = new DoubleAngleTrussItem();
				doubleAngleTrussItem3.Input.SectionName = (string.IsNullOrWhiteSpace(PropName) ? $"2L {value:F0}x{value2:F0}x{value3:F1}x{value4:F0}" : PropName);
				doubleAngleTrussItem3.Input.MemberLabel = Label;
				doubleAngleTrussItem3.Input.StationM = Math.Round(value6, 2);
				doubleAngleTrussItem3.Input.LengthM = Math.Round(num, 2);
				doubleAngleTrussItem3.Input.LegBMm = Math.Round(value, 1);
				doubleAngleTrussItem3.Input.LegHMm = Math.Round(value2, 1);
				doubleAngleTrussItem3.Input.ThicknessTMm = Math.Round(value3, 1);
				doubleAngleTrussItem3.Input.GussetDeltaMm = Math.Round(value4, 1);
				doubleAngleTrussItem3.Input.ComboName = comboName;
				doubleAngleTrussItem3.Input.AxialForceNKn = Math.Round(value5, 2);
				doubleAngleTrussItem3.Input.MuX = 1.0;
				doubleAngleTrussItem3.Input.MuY = 0.8636;
				doubleAngleTrussItem3.Input.LamLimitComp = 200.0;
				doubleAngleTrussItem3.Input.LamLimitTens = 400.0;
				list.Add(doubleAngleTrussItem3);
			}
			string_0 = $"Da doc thanh cong {list.Count} thanh thep goc kep tu ETABS.";
		}
		catch (Exception ex)
		{
			string_0 = "Loi doc mo hinh ETABS: " + ex.Message;
		}
		return list;
	}

	[DllImport("oleaut32.dll", PreserveSig = false)]
	private static extern void GetActiveObject(ref Guid rclsid, nint pvReserved, [MarshalAs(UnmanagedType.IUnknown)] out object ppunk);

	[DllImport("ole32.dll", EntryPoint = "CLSIDFromProgID")]
	private static extern int oT7MprAdPh7([MarshalAs(UnmanagedType.LPWStr)] string string_0, out Guid guid_0);

	private static object GetActiveObject(string progId)
	{
		int num = oT7MprAdPh7(progId, out var guid_);
		if (num < 0)
		{
			Marshal.ThrowExceptionForHR(num);
		}
		GetActiveObject(ref guid_, IntPtr.Zero, out var ppunk);
		return ppunk;
	}

	internal static bool cAtBl2Q4ATjomSdpPAqg()
	{
		return iWRVP6Q4kKurNns2Upce == null;
	}
}
