using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSiAPIv1;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepVDon;

public static class SingleAngleTrussEtabsReader
{
	private static object dXB5tJQEpoptbgqJ7T9w;

	public static List<string> pWuMAtbQ6f4(out string string_0)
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

	public static List<SingleAngleTrussItem> toyMAzOxDgg(List<string> list_0, out string string_0)
	{
		List<SingleAngleTrussItem> list = new List<SingleAngleTrussItem>();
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
				double value = 100.0;
				double value2 = 8.0;
				string FileName = string.Empty;
				string MatProp = string.Empty;
				double T = 0.0;
				double T2 = 0.0;
				double Tf = 0.0;
				double Tw = 0.0;
				int Color = 0;
				string Notes = string.Empty;
				string GUID = string.Empty;
				if (cSapModel2.PropFrame.GetAngle(PropName, ref FileName, ref MatProp, ref T, ref T2, ref Tf, ref Tw, ref Color, ref Notes, ref GUID) != 0 || !(T > 0.0))
				{
					SingleAngleTrussRevitReader.h0HMF913I6d(PropName, out var double_, out var double_2);
					if (!(double_ <= 0.0))
					{
						value = double_;
					}
					if (!(double_2 <= 0.0))
					{
						value2 = double_2;
					}
				}
				else
				{
					value = T;
					value2 = ((Tw <= 0.0) ? Tf : Tw);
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
					SingleAngleTrussItem singleAngleTrussItem = new SingleAngleTrussItem();
					singleAngleTrussItem.Input.SectionName = (string.IsNullOrWhiteSpace(PropName) ? $"L {value:F0}x{value:F0}x{value2:F1}" : PropName);
					singleAngleTrussItem.Input.MemberLabel = Label;
					singleAngleTrussItem.Input.StationM = 0.0;
					singleAngleTrussItem.Input.LengthM = Math.Round(num, 2);
					singleAngleTrussItem.Input.LegBMm = Math.Round(value, 1);
					singleAngleTrussItem.Input.ThicknessTMm = Math.Round(value2, 1);
					singleAngleTrussItem.Input.ComboName = "N/A";
					singleAngleTrussItem.Input.AxialForceNKn = 0.0;
					singleAngleTrussItem.Input.Mu = 1.0;
					singleAngleTrussItem.Input.LamLimitComp = 150.0;
					singleAngleTrussItem.Input.LamLimitTens = 400.0;
					list.Add(singleAngleTrussItem);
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
				double value3 = ((Math.Abs(num4) < Math.Abs(num2)) ? num2 : num4);
				string comboName = ((Math.Abs(num4) < Math.Abs(num2)) ? text : text2);
				double value4 = ((Math.Abs(num4) < Math.Abs(num2)) ? num3 : num5);
				SingleAngleTrussItem singleAngleTrussItem2 = new SingleAngleTrussItem();
				singleAngleTrussItem2.Input.SectionName = (string.IsNullOrWhiteSpace(PropName) ? $"L {value:F0}x{value:F0}x{value2:F1}" : PropName);
				singleAngleTrussItem2.Input.MemberLabel = Label;
				singleAngleTrussItem2.Input.StationM = Math.Round(value4, 2);
				singleAngleTrussItem2.Input.LengthM = Math.Round(num, 2);
				singleAngleTrussItem2.Input.LegBMm = Math.Round(value, 1);
				singleAngleTrussItem2.Input.ThicknessTMm = Math.Round(value2, 1);
				singleAngleTrussItem2.Input.ComboName = comboName;
				singleAngleTrussItem2.Input.AxialForceNKn = Math.Round(value3, 2);
				singleAngleTrussItem2.Input.Mu = 1.0;
				singleAngleTrussItem2.Input.LamLimitComp = 150.0;
				singleAngleTrussItem2.Input.LamLimitTens = 400.0;
				list.Add(singleAngleTrussItem2);
			}
			string_0 = $"Da doc thanh cong {list.Count} thanh thep V don tu ETABS.";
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
	private static extern int dLBMFVcQtlV([MarshalAs(UnmanagedType.LPWStr)] string string_0, out Guid guid_0);

	private static object GetActiveObject(string progId)
	{
		int num = dLBMFVcQtlV(progId, out var guid_);
		if (num < 0)
		{
			Marshal.ThrowExceptionForHR(num);
		}
		GetActiveObject(ref guid_, IntPtr.Zero, out var ppunk);
		return ppunk;
	}

	internal static bool x7hB8eQEtbwH7j6lGgqp()
	{
		return dXB5tJQEpoptbgqJ7T9w == null;
	}
}
