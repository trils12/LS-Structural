using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using CSiAPIv1;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDonRobot;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDonRobot.Core.Models;

public class EtabsMongDonConnector
{
	private cOAPI soo9fh9Z7TW;

	private cSapModel fR29fwcHqXd;

	private static object nloGVlQzx7gASYhIJjmE;

	public bool IsConnected
	{
		get
		{
			if (soo9fh9Z7TW == null)
			{
				return false;
			}
			return fR29fwcHqXd != null;
		}
	}

	public List<TinhMongDonRobotEtabsProcessInfo> f849fcoOtO7()
	{
		return (from p in Process.GetProcessesByName("ETABS")
			select new TinhMongDonRobotEtabsProcessInfo
			{
				Id = p.Id,
				MainWindowTitle = p.MainWindowTitle,
				ProcessName = p.ProcessName
			}).ToList();
	}

	public bool Jak9fT5gaXq(int int_0)
	{
		try
		{
			Assembly assembly = AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault((Assembly a) => a.GetName().Name == "CSiAPIv1");
			if (assembly == null)
			{
				assembly = Assembly.Load("CSiAPIv1");
			}
			if (!(assembly == null))
			{
				Type type = assembly.GetType("CSiAPIv1.Helper");
				if (!(type == null))
				{
					object obj = Activator.CreateInstance(type);
					if (obj != null)
					{
						MethodInfo method = type.GetMethod("GetObjectProcess", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
						if (method != null)
						{
							soo9fh9Z7TW = method.Invoke(obj, new object[2] { "CSI.ETABS.API.ETABSObject", int_0 }) as cOAPI;
						}
						if (soo9fh9Z7TW == null)
						{
							soo9fh9Z7TW = GetActiveObject("CSI.ETABS.API.ETABSObject") as cOAPI;
						}
						if (soo9fh9Z7TW == null)
						{
							return false;
						}
						fR29fwcHqXd = soo9fh9Z7TW.SapModel;
						return true;
					}
					return false;
				}
				return false;
			}
			return false;
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("ConnectToProcess ETABS Mong Don", ex);
			return false;
		}
	}

	public void uFn9f3GT6Ki()
	{
		fR29fwcHqXd = null;
		soo9fh9Z7TW = null;
		GC.Collect();
	}

	public string AvT9fZVrQ0B()
	{
		if (!IsConnected)
		{
			return string.Empty;
		}
		return fR29fwcHqXd.GetModelFilename(IncludePath: false);
	}

	public string R6N9fPUCNUn()
	{
		if (IsConnected)
		{
			int NumberItems = 0;
			int[] ObjectType = null;
			string[] ObjectName = null;
			if (fR29fwcHqXd.SelectObj.GetSelected(ref NumberItems, ref ObjectType, ref ObjectName) == 0 && NumberItems > 0)
			{
				for (int i = 0; i < NumberItems; i++)
				{
					if (ObjectType[i] == 1)
					{
						return ObjectName[i];
					}
				}
			}
			return string.Empty;
		}
		return string.Empty;
	}

	public List<string> GetAllRestrainedPoints()
	{
		List<string> list = new List<string>();
		if (IsConnected)
		{
			soo9fh9Z7TW.SapModel.SetPresentUnits(eUnits.kN_m_C);
			try
			{
				int NumberNames = 0;
				string[] MyName = null;
				if (fR29fwcHqXd.PointObj.GetNameList(ref NumberNames, ref MyName) != 0 || NumberNames == 0 || MyName == null)
				{
					return list;
				}
				string[] array = MyName;
				foreach (string text in array)
				{
					try
					{
						bool[] Value = new bool[6];
						if (fR29fwcHqXd.PointObj.GetRestraint(text, ref Value) != 0 || Value == null)
						{
							continue;
						}
						bool flag = false;
						for (int j = 0; j < Value.Length; j++)
						{
							if (Value[j])
							{
								flag = true;
								break;
							}
						}
						if (flag)
						{
							list.Add(text);
						}
					}
					catch
					{
					}
				}
			}
			catch (Exception ex)
			{
				LogHelper.dJPnYzDI6v1("GetAllRestrainedPoints", ex);
			}
			return list;
		}
		return list;
	}

	public bool Yog9fR1Bt4B(string string_0, out double double_0, out double double_1)
	{
		double_0 = 0.0;
		double_1 = 0.0;
		if (IsConnected && !string.IsNullOrEmpty(string_0))
		{
			int NumberItems = 0;
			int[] ObjectType = null;
			string[] ObjectName = null;
			int[] PointNumber = null;
			if (fR29fwcHqXd.PointObj.GetConnectivity(string_0, ref NumberItems, ref ObjectType, ref ObjectName, ref PointNumber) != 0 || NumberItems == 0)
			{
				return false;
			}
			for (int i = 0; i < NumberItems; i++)
			{
				if (ObjectType[i] != 2)
				{
					continue;
				}
				string name = ObjectName[i];
				string Point = "";
				string Point2 = "";
				fR29fwcHqXd.FrameObj.GetPoints(name, ref Point, ref Point2);
				double X = 0.0;
				double Y = 0.0;
				double Z = 0.0;
				double X2 = 0.0;
				double Y2 = 0.0;
				double Z2 = 0.0;
				fR29fwcHqXd.PointObj.GetCoordCartesian(Point, ref X, ref Y, ref Z);
				fR29fwcHqXd.PointObj.GetCoordCartesian(Point2, ref X2, ref Y2, ref Z2);
				if (!(Math.Abs(X - X2) < 0.1) || !(Math.Abs(Y - Y2) < 0.1) || !(Math.Abs(Z - Z2) > 0.1))
				{
					continue;
				}
				string PropName = "";
				string SAuto = "";
				fR29fwcHqXd.FrameObj.GetSection(name, ref PropName, ref SAuto);
				soo9fh9Z7TW.SapModel.SetPresentUnits(eUnits.kN_m_C);
				string FileName = "";
				string MatProp = "";
				string Notes = "";
				string GUID = "";
				int Color = 0;
				double T = 0.0;
				double T2 = 0.0;
				if (fR29fwcHqXd.PropFrame.GetRectangle(PropName, ref FileName, ref MatProp, ref T, ref T2, ref Color, ref Notes, ref GUID) != 0)
				{
					if (fR29fwcHqXd.PropFrame.GetCircle(PropName, ref FileName, ref MatProp, ref T, ref Color, ref Notes, ref GUID) == 0)
					{
						double_0 = T * 1000.0;
						double_1 = T * 1000.0;
						return true;
					}
					continue;
				}
				double Ang = 0.0;
				bool Advanced = false;
				fR29fwcHqXd.FrameObj.GetLocalAxes(name, ref Ang, ref Advanced);
				if ((Math.Abs(Ang) <= 45.0 || !(Math.Abs(Ang) < 135.0)) && (Math.Abs(Ang) <= 225.0 || !(Math.Abs(Ang) < 315.0)))
				{
					double_0 = T2 * 1000.0;
					double_1 = T * 1000.0;
				}
				else
				{
					double_0 = T * 1000.0;
					double_1 = T2 * 1000.0;
				}
				return true;
			}
			return false;
		}
		return false;
	}

	public bool ovE9fJ8WQ2o(string string_0, out double double_0, out double double_1, out double double_2)
	{
		double_0 = 0.0;
		double_1 = 0.0;
		double_2 = 0.0;
		if (IsConnected && !string.IsNullOrEmpty(string_0))
		{
			soo9fh9Z7TW.SapModel.SetPresentUnits(eUnits.kN_m_C);
			return fR29fwcHqXd.PointObj.GetCoordCartesian(string_0, ref double_0, ref double_1, ref double_2) == 0;
		}
		return false;
	}

	public (List<double>, List<string>, List<double>, List<string>) uJu9fDljpU1()
	{
		List<double> list = new List<double>();
		List<string> list2 = new List<string>();
		List<double> list3 = new List<double>();
		List<string> list4 = new List<string>();
		if (IsConnected)
		{
			soo9fh9Z7TW.SapModel.SetPresentUnits(eUnits.kN_m_C);
			try
			{
				(List<double>, List<string>, List<double>, List<string>) tuple = TnC9fbIG27w(fR29fwcHqXd);
				if (tuple.Item1.Count > 0 || tuple.Item3.Count > 0)
				{
					return (tuple.Item1, tuple.Item2, tuple.Item3, tuple.Item4);
				}
			}
			catch
			{
			}
			try
			{
				int NumberNames = 0;
				string[] MyName = null;
				fR29fwcHqXd.GridSys.GetNameList(ref NumberNames, ref MyName);
				if (NumberNames == 0 || MyName == null)
				{
					return (list, list2, list3, list4);
				}
				string name = MyName[0];
				double Xo = 0.0;
				double Yo = 0.0;
				double RZ = 0.0;
				string GridSysType = "";
				int NumXLines = 0;
				int NumYLines = 0;
				string[] GridLineIDX = null;
				string[] BubbleLocX = null;
				double[] OrdinateX = null;
				double[] OrdinateY = null;
				bool[] VisibleX = null;
				bool[] VisibleY = null;
				string[] GridLineIDY = null;
				string[] BubbleLocY = null;
				if (fR29fwcHqXd.GridSys.GetGridSys_2(name, ref Xo, ref Yo, ref RZ, ref GridSysType, ref NumXLines, ref NumYLines, ref GridLineIDX, ref GridLineIDY, ref OrdinateX, ref OrdinateY, ref VisibleX, ref VisibleY, ref BubbleLocX, ref BubbleLocY) != 0)
				{
					return (list, list2, list3, list4);
				}
				double num = Math.Cos(RZ * Math.PI / 180.0);
				List<(double, string)> list5 = new List<(double, string)>();
				if (NumXLines > 0 && OrdinateX != null)
				{
					for (int i = 0; i < NumXLines; i++)
					{
						bool num2 = VisibleX == null || i >= VisibleX.Length || VisibleX[i];
						bool flag = GridLineIDY == null || i >= GridLineIDY.Length || (!string.IsNullOrEmpty(GridLineIDY[i]) && !string.Equals(GridLineIDY[i], "None", StringComparison.OrdinalIgnoreCase));
						if (num2 && flag)
						{
							list5.Add((Xo + OrdinateX[i] * num, (GridLineIDX != null && i < GridLineIDX.Length) ? GridLineIDX[i] : (i + 1).ToString()));
						}
					}
				}
				List<(double, string)> list6 = new List<(double, string)>();
				if (NumYLines > 0 && OrdinateY != null)
				{
					for (int j = 0; j < NumYLines; j++)
					{
						bool num3 = VisibleY == null || j >= VisibleY.Length || VisibleY[j];
						bool flag2 = BubbleLocY == null || j >= BubbleLocY.Length || (!string.IsNullOrEmpty(BubbleLocY[j]) && !string.Equals(BubbleLocY[j], "None", StringComparison.OrdinalIgnoreCase));
						if (num3 && flag2)
						{
							list6.Add((Yo + OrdinateY[j] * num, (BubbleLocX != null && j < BubbleLocX.Length) ? BubbleLocX[j] : ((char)(65 + j)).ToString()));
						}
					}
				}
				foreach (var item in from p in list5.GroupBy(((double Pos, string Name) p) => Math.Round(p.Pos, 3)).Select((IGrouping<double, (double Pos, string Name)> g) => g.First())
					orderby p.Pos
					select p)
				{
					list.Add(item.Pos);
					list2.Add(item.Name);
				}
				foreach (var item2 in from p in list6.GroupBy(((double Pos, string Name) p) => Math.Round(p.Pos, 3)).Select((IGrouping<double, (double Pos, string Name)> g) => g.First())
					orderby p.Pos
					select p)
				{
					list3.Add(item2.Pos);
					list4.Add(item2.Name);
				}
			}
			catch
			{
			}
			return (list, list2, list3, list4);
		}
		return (list, list2, list3, list4);
	}

	private static (List<double>, List<string>, List<double>, List<string>) TnC9fbIG27w(cSapModel cSapModel_1)
	{
		List<double> list = new List<double>();
		List<string> list2 = new List<string>();
		List<double> list3 = new List<double>();
		List<string> list4 = new List<string>();
		int NumberTables = 0;
		string[] TableKey = null;
		string[] TableName = null;
		int[] ImportType = null;
		cSapModel_1.DatabaseTables.GetAvailableTables(ref NumberTables, ref TableKey, ref TableName, ref ImportType);
		if (TableKey == null || NumberTables == 0)
		{
			return (list, list2, list3, list4);
		}
		string text = TableKey.FirstOrDefault((string t) => t.IndexOf("Grid", StringComparison.OrdinalIgnoreCase) >= 0 && t.IndexOf("Line", StringComparison.OrdinalIgnoreCase) >= 0);
		if (text == null)
		{
			text = TableKey.FirstOrDefault((string t) => t.IndexOf("Grid", StringComparison.OrdinalIgnoreCase) >= 0 && t.IndexOf("Defin", StringComparison.OrdinalIgnoreCase) >= 0);
		}
		if (text == null)
		{
			text = TableKey.FirstOrDefault((string t) => t.IndexOf("Grid", StringComparison.OrdinalIgnoreCase) >= 0);
		}
		if (text != null)
		{
			string[] FieldKeyList = new string[0];
			int TableVersion = 0;
			int NumberRecords = 0;
			string[] FieldsKeysIncluded = null;
			string[] TableData = null;
			if (cSapModel_1.DatabaseTables.GetTableForDisplayArray(text, ref FieldKeyList, "All", ref TableVersion, ref FieldsKeysIncluded, ref NumberRecords, ref TableData) != 0 || NumberRecords == 0 || FieldsKeysIncluded == null || TableData == null)
			{
				return (list, list2, list3, list4);
			}
			int num = FieldsKeysIncluded.Length;
			int num2 = -1;
			int num3 = -1;
			int num4 = -1;
			int num5 = -1;
			for (int num6 = 0; num6 < FieldsKeysIncluded.Length; num6++)
			{
				string text2 = FieldsKeysIncluded[num6];
				if (num2 < 0 && (text2.Equals("ID", StringComparison.OrdinalIgnoreCase) || text2.Equals("Grid ID", StringComparison.OrdinalIgnoreCase) || text2.Equals("Line ID", StringComparison.OrdinalIgnoreCase)))
				{
					num2 = num6;
				}
				if (num3 < 0 && (text2.IndexOf("Type", StringComparison.OrdinalIgnoreCase) >= 0 || text2.Equals("Direction", StringComparison.OrdinalIgnoreCase) || text2.Equals("Axis", StringComparison.OrdinalIgnoreCase)))
				{
					num3 = num6;
				}
				if (num4 < 0 && text2.IndexOf("Ordinate", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					num4 = num6;
				}
				if (num5 < 0 && (text2.IndexOf("Visible", StringComparison.OrdinalIgnoreCase) >= 0 || text2.IndexOf("Show", StringComparison.OrdinalIgnoreCase) >= 0))
				{
					num5 = num6;
				}
			}
			if (num2 < 0 || num3 < 0 || num4 < 0)
			{
				return (list, list2, list3, list4);
			}
			List<(double, string)> list5 = new List<(double, string)>();
			List<(double, string)> list6 = new List<(double, string)>();
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			for (int num7 = 0; num7 < NumberRecords; num7++)
			{
				string item = TableData[num7 * num + num2] ?? "";
				string text3 = TableData[num7 * num + num3] ?? "";
				string s = TableData[num7 * num + num4] ?? "0";
				string text4 = ((num5 < 0) ? "Yes" : (TableData[num7 * num + num5] ?? "Yes"));
				if (text4.Equals("No", StringComparison.OrdinalIgnoreCase) || text4.Equals("None", StringComparison.OrdinalIgnoreCase) || text4.Equals("False", StringComparison.OrdinalIgnoreCase) || !double.TryParse(s, NumberStyles.Any, invariantCulture, out var result))
				{
					continue;
				}
				if (!text3.StartsWith("X", StringComparison.OrdinalIgnoreCase))
				{
					if (text3.StartsWith("Y", StringComparison.OrdinalIgnoreCase))
					{
						list6.Add((result, item));
					}
				}
				else
				{
					list5.Add((result, item));
				}
			}
			foreach (var item2 in from p in list5.GroupBy(((double Pos, string Name) p) => Math.Round(p.Pos, 3)).Select((IGrouping<double, (double Pos, string Name)> g) => g.First())
				orderby p.Pos
				select p)
			{
				list.Add(item2.Pos);
				list2.Add(item2.Name);
			}
			foreach (var item3 in from p in list6.GroupBy(((double Pos, string Name) p) => Math.Round(p.Pos, 3)).Select((IGrouping<double, (double Pos, string Name)> g) => g.First())
				orderby p.Pos
				select p)
			{
				list3.Add(item3.Pos);
				list4.Add(item3.Name);
			}
			return (list, list2, list3, list4);
		}
		return (list, list2, list3, list4);
	}

	public List<string> enK9fvt20GC()
	{
		List<string> list = new List<string>();
		if (IsConnected)
		{
			int NumberNames = 0;
			string[] MyName = null;
			if (fR29fwcHqXd.RespCombo.GetNameList(ref NumberNames, ref MyName) == 0 && NumberNames > 0 && MyName != null)
			{
				list.AddRange(MyName);
			}
			return list;
		}
		return list;
	}

	public RobotPadForceSet agq9fBxo3yI(string string_0, string string_1, LoadCaseType loadCaseType_0)
	{
		if (!IsConnected || string.IsNullOrEmpty(string_0) || string.IsNullOrEmpty(string_1))
		{
			return null;
		}
		fR29fwcHqXd.Results.Setup.DeselectAllCasesAndCombosForOutput();
		fR29fwcHqXd.Results.Setup.SetComboSelectedForOutput(string_1);
		soo9fh9Z7TW.SapModel.SetPresentUnits(eUnits.kN_m_C);
		int NumberResults = 0;
		string[] Obj = null;
		string[] Elm = null;
		string[] LoadCase = null;
		string[] StepType = null;
		double[] StepNum = null;
		double[] F = null;
		double[] F2 = null;
		double[] F3 = null;
		double[] M = null;
		double[] M2 = null;
		double[] M3 = null;
		if (fR29fwcHqXd.Results.JointReact(string_0, eItemTypeElm.ObjectElm, ref NumberResults, ref Obj, ref Elm, ref LoadCase, ref StepType, ref StepNum, ref F, ref F2, ref F3, ref M, ref M2, ref M3) != 0 || NumberResults <= 0)
		{
			return null;
		}
		return new RobotPadForceSet
		{
			NodeId = string_0,
			LoadCase = string_1,
			Nz = F3[0],
			Mx = M[0],
			My = M2[0],
			Qx = F[0],
			Qy = F2[0],
			Type = loadCaseType_0
		};
	}

	[DllImport("oleaut32.dll", PreserveSig = false)]
	private static extern void GetActiveObject(ref Guid rclsid, nint pvReserved, [MarshalAs(UnmanagedType.IUnknown)] out object ppunk);

	[DllImport("ole32.dll", EntryPoint = "CLSIDFromProgID", PreserveSig = false)]
	private static extern void bpK9fGM4NgK([MarshalAs(UnmanagedType.LPWStr)] string string_0, out Guid guid_0);

	public static object GetActiveObject(string progId)
	{
		try
		{
			bpK9fGM4NgK(progId, out var guid_);
			GetActiveObject(ref guid_, IntPtr.Zero, out var ppunk);
			return ppunk;
		}
		catch
		{
			return null;
		}
	}

	internal static bool WnsLmgQzmDuSwaF13Yfy()
	{
		return nloGVlQzx7gASYhIJjmE == null;
	}
}
