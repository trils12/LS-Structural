using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSiAPIv1;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepI;

public static class SteelITrussEtabsReader
{
	private static object WW50vWQEsiEBxPqY6sY2;

	public static List<string> jq5M42c8X29(out string string_0)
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

	public static List<SteelITrussItem> sJ4M4fwtYWx(List<string> list_0, out string string_0)
	{
		List<SteelITrussItem> list = new List<SteelITrussItem>();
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
				double value = 268.0;
				double value2 = 212.0;
				double value3 = 5.0;
				double value4 = 10.0;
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
				if (cSapModel2.PropFrame.GetISection(PropName, ref FileName, ref MatProp, ref T, ref T2, ref Tf, ref Tw, ref T2b, ref Tfb, ref Color, ref Notes, ref GUID) != 0 || !(T > 0.0))
				{
					SteelITrussRevitReader.tf7M4gHrn8N(PropName, out var double_, out var double_2, out var double_3, out var double_4);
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
					if (!(double_4 <= 0.0))
					{
						value4 = double_4;
					}
				}
				else
				{
					value = T;
					value2 = T2;
					value4 = ((Tf <= 0.0) ? 10.0 : Tf);
					value3 = ((Tw <= 0.0) ? 5.0 : Tw);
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
					SteelITrussItem steelITrussItem2 = new SteelITrussItem();
					steelITrussItem2.Input.MemberLabel = Label;
					steelITrussItem2.Input.SectionName = PropName;
					steelITrussItem2.Input.StationM = 0.0;
					steelITrussItem2.Input.LengthM = Math.Round(num, 2);
					steelITrussItem2.Input.HeightHMm = Math.Round(value, 1);
					steelITrussItem2.Input.FlangeWidthBMm = Math.Round(value2, 1);
					steelITrussItem2.Input.WebThicknessTwMm = Math.Round(value3, 1);
					steelITrussItem2.Input.FlangeThicknessTfMm = Math.Round(value4, 1);
					steelITrussItem2.Input.ComboName = "N/A";
					steelITrussItem2.Input.AxialForceNKn = -114.0;
					steelITrussItem2.Input.MuX = 0.9;
					steelITrussItem2.Input.MuY = 0.9;
					steelITrussItem2.Result = SteelITrussCalculator.Calculate(steelITrussItem2.Input);
					list.Add(steelITrussItem2);
					continue;
				}
				double num2 = double.MinValue;
				string comboName = string.Empty;
				double value5 = 0.0;
				double num3 = double.MaxValue;
				string comboName2 = string.Empty;
				double value6 = 0.0;
				for (int k = 0; k < NumberResults; k++)
				{
					double num4 = P[k];
					string text = ((LoadCase == null) ? string.Empty : LoadCase[k]);
					double num5 = ((ObjSta == null) ? 0.0 : (ObjSta[k] / 1000.0));
					if (!(num4 <= num2))
					{
						num2 = num4;
						comboName = text;
						value5 = num5;
					}
					if (!(num4 >= num3))
					{
						num3 = num4;
						comboName2 = text;
						value6 = num5;
					}
				}
				if (!(num3 >= 0.0))
				{
					SteelITrussItem steelITrussItem3 = new SteelITrussItem();
					steelITrussItem3.Input.MemberLabel = Label;
					steelITrussItem3.Input.SectionName = PropName;
					steelITrussItem3.Input.StationM = Math.Round(value6, 2);
					steelITrussItem3.Input.LengthM = Math.Round(num, 2);
					steelITrussItem3.Input.HeightHMm = Math.Round(value, 1);
					steelITrussItem3.Input.FlangeWidthBMm = Math.Round(value2, 1);
					steelITrussItem3.Input.WebThicknessTwMm = Math.Round(value3, 1);
					steelITrussItem3.Input.FlangeThicknessTfMm = Math.Round(value4, 1);
					steelITrussItem3.Input.ComboName = comboName2;
					steelITrussItem3.Input.AxialForceNKn = Math.Round(num3 / 1000.0, 2);
					steelITrussItem3.Input.MuX = 0.9;
					steelITrussItem3.Input.MuY = 0.9;
					steelITrussItem3.Result = SteelITrussCalculator.Calculate(steelITrussItem3.Input);
					list.Add(steelITrussItem3);
				}
				if (num2 > 0.0)
				{
					SteelITrussItem steelITrussItem4 = new SteelITrussItem();
					steelITrussItem4.Input.MemberLabel = Label;
					steelITrussItem4.Input.SectionName = PropName;
					steelITrussItem4.Input.StationM = Math.Round(value5, 2);
					steelITrussItem4.Input.LengthM = Math.Round(num, 2);
					steelITrussItem4.Input.HeightHMm = Math.Round(value, 1);
					steelITrussItem4.Input.FlangeWidthBMm = Math.Round(value2, 1);
					steelITrussItem4.Input.WebThicknessTwMm = Math.Round(value3, 1);
					steelITrussItem4.Input.FlangeThicknessTfMm = Math.Round(value4, 1);
					steelITrussItem4.Input.ComboName = comboName;
					steelITrussItem4.Input.AxialForceNKn = Math.Round(num2 / 1000.0, 2);
					steelITrussItem4.Input.MuX = 0.9;
					steelITrussItem4.Input.MuY = 0.9;
					steelITrussItem4.Result = SteelITrussCalculator.Calculate(steelITrussItem4.Input);
					list.Add(steelITrussItem4);
				}
			}
			string_0 = $"Da trich xuat thanh cong {list.Count} phan tu Frame thep chu I tu ETABS.";
		}
		catch (Exception ex)
		{
			string_0 = "Loi khi doc noi luc Frame tu ETABS: " + ex.Message;
		}
		return list;
	}

	[DllImport("oleaut32.dll", PreserveSig = false)]
	private static extern void GetActiveObject(ref Guid rclsid, nint pvReserved, [MarshalAs(UnmanagedType.IUnknown)] out object ppunk);

	[DllImport("ole32.dll", EntryPoint = "CLSIDFromProgID")]
	private static extern int cDQM4IFJJ7A([MarshalAs(UnmanagedType.LPWStr)] string string_0, out Guid guid_0);

	private static object GetActiveObject(string progId)
	{
		try
		{
			if (cDQM4IFJJ7A(progId, out var guid_) < 0)
			{
				return null;
			}
			GetActiveObject(ref guid_, IntPtr.Zero, out var ppunk);
			return ppunk;
		}
		catch
		{
			return null;
		}
	}

	internal static bool FkRRC4QEHLpVIwLh5sdr()
	{
		return WW50vWQEsiEBxPqY6sY2 == null;
	}
}
