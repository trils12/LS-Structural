using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSiAPIv1;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepOng;

public static class SteelPipeTrussEtabsReader
{
	internal static object aDRRnVQoOybwVQoyYjMi;

	public static List<string> OH79V47CsPe(out string string_0)
	{
		CsiApiAssemblyResolver.Dq7MaVQPbYH();
		return LCY9VoHAgDN(out string_0);
	}

	private static List<string> LCY9VoHAgDN(out string string_0)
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
			string_0 = "Loi doc to hop ETABS: " + ex.Message;
		}
		return list;
	}

	public static List<string> qbQ9VkMMrUO(out string string_0)
	{
		return OH79V47CsPe(out string_0);
	}

	public static List<SteelPipeTrussItem> d1S9VADoHVL(List<string> list_0, out string string_0)
	{
		return sAF9VFDodUZ(list_0, out string_0);
	}

	public static List<SteelPipeTrussItem> sAF9VFDodUZ(List<string> list_0, out string string_0)
	{
		CsiApiAssemblyResolver.Dq7MaVQPbYH();
		return uN49VYUoD0w(list_0, out string_0);
	}

	private static List<SteelPipeTrussItem> uN49VYUoD0w(List<string> list_0, out string string_0)
	{
		List<SteelPipeTrussItem> list = new List<SteelPipeTrussItem>();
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
				string_0 = "Khong tim thay phan tu Frame nao trong mo hinh ETABS.";
				return list;
			}
			cSapModel2.Results.Setup.DeselectAllCasesAndCombosForOutput();
			bool flag = false;
			if (list_0 != null && list_0.Count > 0)
			{
				foreach (string item in list_0)
				{
					if (cSapModel2.Results.Setup.SetComboSelectedForOutput(item) == 0)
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
				double num4 = Math.Sqrt(num * num + num2 * num2 + num3 * num3) / 1000.0;
				if (!(num4 >= 0.1))
				{
					num4 = 2.0;
				}
				double value = 60.0;
				double value2 = 3.0;
				string FileName = string.Empty;
				string MatProp = string.Empty;
				double T = 0.0;
				double TW = 0.0;
				int Color = 0;
				string Notes = string.Empty;
				string GUID = string.Empty;
				if (cSapModel2.PropFrame.GetPipe(PropName, ref FileName, ref MatProp, ref T, ref TW, ref Color, ref Notes, ref GUID) != 0 || !(T > 0.0) || !(TW > 0.0))
				{
					SteelPipeTrussRevitReader.GZ59niXYsnC(PropName, out var double_, out var double_2);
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
					value2 = TW;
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
				cSapModel2.Results.FrameForce(item2, eItemTypeElm.Element, ref NumberResults, ref Obj, ref ObjSta, ref Elm, ref ElmSta, ref LoadCase, ref StepType, ref StepNum, ref P, ref V, ref V2, ref T2, ref M, ref M2);
				if (NumberResults <= 0 || P == null)
				{
					SteelPipeTrussItem steelPipeTrussItem = new SteelPipeTrussItem();
					steelPipeTrussItem.Input.SectionName = (string.IsNullOrWhiteSpace(PropName) ? $"Pipe {value:F0}x{value2:F1}" : PropName);
					steelPipeTrussItem.Input.MemberLabel = Label;
					steelPipeTrussItem.Input.StationM = 0.0;
					steelPipeTrussItem.Input.LengthM = Math.Round(num4, 2);
					steelPipeTrussItem.Input.OuterDiameterDMm = Math.Round(value, 1);
					steelPipeTrussItem.Input.ThicknessTMm = Math.Round(value2, 1);
					steelPipeTrussItem.Input.ComboName = "N/A";
					steelPipeTrussItem.Input.AxialForceNKn = 0.0;
					steelPipeTrussItem.Input.MuX = 0.8;
					steelPipeTrussItem.Input.MuY = 0.9;
					steelPipeTrussItem.Input.LamLimitComp = 200.0;
					steelPipeTrussItem.Input.LamLimitTens = 400.0;
					steelPipeTrussItem.Input.GammaCt = 1.0;
					list.Add(steelPipeTrussItem);
					continue;
				}
				double num5 = 0.0;
				string text = string.Empty;
				double num6 = 0.0;
				double num7 = 0.0;
				string text2 = string.Empty;
				double num8 = 0.0;
				for (int k = 0; k < NumberResults; k++)
				{
					double num9 = P[k] / 1000.0;
					double num10 = ((ObjSta == null) ? 0.0 : (ObjSta[k] / 1000.0));
					string text3 = ((LoadCase == null) ? "COMBO" : LoadCase[k]);
					if (!(num9 <= num5))
					{
						num5 = num9;
						text = text3;
						num6 = num10;
					}
					if (!(num9 >= num7))
					{
						num7 = num9;
						text2 = text3;
						num8 = num10;
					}
				}
				double value3 = ((Math.Abs(num7) < Math.Abs(num5)) ? num5 : num7);
				string comboName = ((Math.Abs(num7) < Math.Abs(num5)) ? text : text2);
				double value4 = ((Math.Abs(num7) < Math.Abs(num5)) ? num6 : num8);
				SteelPipeTrussItem steelPipeTrussItem2 = new SteelPipeTrussItem();
				steelPipeTrussItem2.Input.SectionName = (string.IsNullOrWhiteSpace(PropName) ? $"Pipe {value:F0}x{value2:F1}" : PropName);
				steelPipeTrussItem2.Input.MemberLabel = Label;
				steelPipeTrussItem2.Input.StationM = Math.Round(value4, 2);
				steelPipeTrussItem2.Input.LengthM = Math.Round(num4, 2);
				steelPipeTrussItem2.Input.OuterDiameterDMm = Math.Round(value, 1);
				steelPipeTrussItem2.Input.ThicknessTMm = Math.Round(value2, 1);
				steelPipeTrussItem2.Input.ComboName = comboName;
				steelPipeTrussItem2.Input.AxialForceNKn = Math.Round(value3, 2);
				steelPipeTrussItem2.Input.MuX = 0.8;
				steelPipeTrussItem2.Input.MuY = 0.9;
				steelPipeTrussItem2.Input.LamLimitComp = 200.0;
				steelPipeTrussItem2.Input.LamLimitTens = 400.0;
				steelPipeTrussItem2.Input.GammaCt = 1.0;
				list.Add(steelPipeTrussItem2);
			}
			string_0 = $"Da doc thanh cong {list.Count} thanh thep ong tron tu ETABS.";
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
	private static extern int zG19VdIrqU6([MarshalAs(UnmanagedType.LPWStr)] string string_0, out Guid guid_0);

	private static object GetActiveObject(string progId)
	{
		int num = zG19VdIrqU6(progId, out var guid_);
		if (num < 0)
		{
			Marshal.ThrowExceptionForHR(num);
		}
		GetActiveObject(ref guid_, IntPtr.Zero, out var ppunk);
		return ppunk;
	}

	internal static bool mb29CkQoqcm2o0WwCxcx()
	{
		return aDRRnVQoOybwVQoyYjMi == null;
	}
}
