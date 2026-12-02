using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using CSiAPIv1;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetMoment;

public static class BeamColumnMomentEtabsReader
{
	internal static object at2juJ6x4cC6AEUjR9V8;

	public static List<string> cYlxrvnNM7r()
	{
		CsiApiAssemblyResolver.Dq7MaVQPbYH();
		return dXFxrhEdEia();
	}

	public static List<MomentForceCombo> NTmxrBkarlj(List<string> list_0, out string string_0, out double double_0, out double double_1, out double double_2, out double double_3, out string string_1, out double double_4, out double double_5, out double double_6, out double double_7)
	{
		CsiApiAssemblyResolver.Dq7MaVQPbYH();
		return cI4xrwIXY69(list_0, out string_0, out double_0, out double_1, out double_2, out double_3, out string_1, out double_4, out double_5, out double_6, out double_7);
	}

	public static List<MomentForceCombo> HAdxrGMgBEU(List<string> list_0, out string string_0)
	{
		double double_;
		double double_2;
		double double_3;
		double double_4;
		string string_1;
		double double_5;
		double double_6;
		double double_7;
		double double_8;
		return NTmxrBkarlj(list_0, out string_0, out double_, out double_2, out double_3, out double_4, out string_1, out double_5, out double_6, out double_7, out double_8);
	}

	private static List<string> dXFxrhEdEia()
	{
		cSapModel cSapModel2 = Connect();
		int NumberNames = 0;
		string[] MyName = null;
		Check(cSapModel2.RespCombo.GetNameList(ref NumberNames, ref MyName), "doc danh sach to hop");
		return (MyName ?? new string[0]).ToList();
	}

	private static List<MomentForceCombo> cI4xrwIXY69(List<string> list_0, out string string_0, out double double_0, out double double_1, out double double_2, out double double_3, out string string_1, out double double_4, out double double_5, out double double_6, out double double_7)
	{
		string_0 = "";
		double_0 = 0.0;
		double_1 = 0.0;
		double_2 = 0.0;
		double_3 = 0.0;
		string_1 = "";
		double_4 = 0.0;
		double_5 = 0.0;
		double_6 = 0.0;
		double_7 = 0.0;
		cSapModel cSapModel2 = Connect();
		int NumberItems = 0;
		int[] ObjectType = null;
		string[] ObjectName = null;
		cSapModel2.SelectObj.GetSelected(ref NumberItems, ref ObjectType, ref ObjectName);
		List<string> list = new List<string>();
		if (NumberItems > 0 && ObjectName != null)
		{
			for (int i = 0; i < NumberItems; i++)
			{
				if (ObjectType[i] == 2)
				{
					list.Add(ObjectName[i]);
				}
			}
		}
		if (list.Count != 0)
		{
			string text = list[0];
			string text2 = null;
			if (list.Count > 1)
			{
				double num = double.MaxValue;
				double num2 = double.MinValue;
				foreach (string item3 in list)
				{
					string Point = "";
					string Point2 = "";
					if (cSapModel2.FrameObj.GetPoints(item3, ref Point, ref Point2) == 0)
					{
						double X = 0.0;
						double Y = 0.0;
						double Z = 0.0;
						double X2 = 0.0;
						double Y2 = 0.0;
						double Z2 = 0.0;
						cSapModel2.PointObj.GetCoordCartesian(Point, ref X, ref Y, ref Z);
						cSapModel2.PointObj.GetCoordCartesian(Point2, ref X2, ref Y2, ref Z2);
						double num3 = X2 - X;
						double num4 = Y2 - Y;
						double num5 = Math.Abs(Z2 - Z);
						double num6 = Math.Sqrt(num3 * num3 + num4 * num4);
						double num7 = ((num6 <= 0.0001) ? 9999.0 : (num5 / num6));
						if (!(num7 >= num))
						{
							num = num7;
							text = item3;
						}
						if (num7 > num2)
						{
							num2 = num7;
							text2 = item3;
						}
					}
				}
				if (text == text2)
				{
					text2 = null;
				}
			}
			eUnits presentUnits = cSapModel2.GetPresentUnits();
			try
			{
				cSapModel2.SetPresentUnits(eUnits.kN_m_C);
				string PropName = "";
				string SAuto = "";
				cSapModel2.FrameObj.GetSection(text, ref PropName, ref SAuto);
				string_0 = PropName;
				if (!string.IsNullOrEmpty(PropName))
				{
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
					if (cSapModel2.PropFrame.GetISection(PropName, ref FileName, ref MatProp, ref T, ref T2, ref Tf, ref Tw, ref T2b, ref Tfb, ref Color, ref Notes, ref GUID) == 0)
					{
						double_0 = Math.Round(T * 1000.0, 1);
						double_1 = Math.Round(T2 * 1000.0, 1);
						double_2 = Math.Round(Tw * 1000.0, 1);
						double_3 = Math.Round(Tf * 1000.0, 1);
					}
				}
				if (!string.IsNullOrEmpty(text2))
				{
					string PropName2 = "";
					string SAuto2 = "";
					if (cSapModel2.FrameObj.GetSection(text2, ref PropName2, ref SAuto2) == 0 && !string.IsNullOrEmpty(PropName2))
					{
						string_1 = PropName2;
						string FileName2 = "";
						string MatProp2 = "";
						string Notes2 = "";
						string GUID2 = "";
						int Color2 = 0;
						double T3 = 0.0;
						double T4 = 0.0;
						double Tf2 = 0.0;
						double Tw2 = 0.0;
						double T2b2 = 0.0;
						double Tfb2 = 0.0;
						if (cSapModel2.PropFrame.GetISection(PropName2, ref FileName2, ref MatProp2, ref T3, ref T4, ref Tf2, ref Tw2, ref T2b2, ref Tfb2, ref Color2, ref Notes2, ref GUID2) == 0)
						{
							double_4 = Math.Round(T3 * 1000.0, 1);
							double_5 = Math.Round(T4 * 1000.0, 1);
							double_6 = Math.Round(Tw2 * 1000.0, 1);
							double_7 = Math.Round(Tf2 * 1000.0, 1);
						}
					}
				}
				cSapModel2.Results.Setup.DeselectAllCasesAndCombosForOutput();
				foreach (string item4 in list_0)
				{
					cSapModel2.Results.Setup.SetComboSelectedForOutput(item4);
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
				double[] T5 = null;
				double[] M = null;
				double[] M2 = null;
				int num8 = cSapModel2.Results.FrameForce(text, eItemTypeElm.ObjectElm, ref NumberResults, ref Obj, ref ObjSta, ref Elm, ref ElmSta, ref LoadCase, ref StepType, ref StepNum, ref P, ref V, ref V2, ref T5, ref M, ref M2);
				List<MomentForceCombo> list2 = new List<MomentForceCombo>();
				if (num8 != 0 || NumberResults == 0 || LoadCase == null)
				{
					return list2;
				}
				Dictionary<string, (double, double, double, double)> dictionary = new Dictionary<string, (double, double, double, double)>();
				for (int j = 0; j < NumberResults; j++)
				{
					string text3 = LoadCase[j];
					if (!string.IsNullOrEmpty(text3))
					{
						double num9 = M2[j];
						double item = P[j];
						double item2 = Math.Abs(V[j]);
						if (!dictionary.ContainsKey(text3) || Math.Abs(num9) > dictionary[text3].Item1)
						{
							dictionary[text3] = (Math.Abs(num9), num9, item, item2);
						}
					}
				}
				foreach (KeyValuePair<string, (double, double, double, double)> item5 in dictionary)
				{
					list2.Add(new MomentForceCombo
					{
						Name = item5.Key,
						MomentKnm = Math.Round(item5.Value.Item2, 2),
						AxialKn = Math.Round(item5.Value.Item3, 2),
						ShearKn = Math.Round(item5.Value.Item4, 2),
						IsSelected = true
					});
				}
				return list2;
			}
			finally
			{
				try
				{
					cSapModel2.SetPresentUnits(presentUnits);
				}
				catch
				{
				}
			}
		}
		throw new InvalidOperationException("Chua chon phan tu Frame (Dam) nao tren giao dien ETABS.");
	}

	[DllImport("oleaut32.dll", PreserveSig = false)]
	private static extern void GetActiveObject(ref Guid rclsid, nint pvReserved, [MarshalAs(UnmanagedType.IUnknown)] out object ppunk);

	[DllImport("ole32.dll", EntryPoint = "CLSIDFromProgID", PreserveSig = false)]
	private static extern void iUJxrQhn2qq([MarshalAs(UnmanagedType.LPWStr)] string string_0, out Guid guid_0);

	private static object GetActiveObject(string progId)
	{
		iUJxrQhn2qq(progId, out var guid_);
		GetActiveObject(ref guid_, IntPtr.Zero, out var ppunk);
		return ppunk;
	}

	private static cSapModel Connect()
	{
		cOAPI cOAPI2 = null;
		try
		{
			cOAPI2 = (cOAPI)GetActiveObject("CSI.ETABS.API.ETABSObject");
		}
		catch (Exception innerException)
		{
			throw new InvalidOperationException("Khong the ket noi den tien trinh ETABS dang mo. Hay khoi dong ETABS va mo file mo hinh.", innerException);
		}
		object obj;
		if (cOAPI2 != null)
		{
			obj = cOAPI2.SapModel;
			if (obj != null)
			{
				return (cSapModel)obj;
			}
		}
		else
		{
			obj = null;
		}
		throw new InvalidOperationException("Khong lay duoc du lieu SapModel tu ETABS.");
	}

	private static void Check(int ret, string op)
	{
		if (ret != 0)
		{
			throw new InvalidOperationException($"Loi ETABS khi thuc hien: {op} (ma loi: {ret}).");
		}
	}

	internal static bool Miw7i46xo5GaF7YBQ4Ny()
	{
		return at2juJ6x4cC6AEUjR9V8 == null;
	}
}
