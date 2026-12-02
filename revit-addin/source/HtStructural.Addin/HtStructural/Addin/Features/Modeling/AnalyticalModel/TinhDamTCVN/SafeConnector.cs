using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using CSiAPIv1;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

internal class SafeConnector
{
	private cOAPI sdRjWbSGpmo;

	private cSapModel OrEjWv5Tr3t;

	internal static object DS6wYp65as4rWRkrv4GC;

	public cSapModel SapModel => OrEjWv5Tr3t;

	public bool IsConnected => OrEjWv5Tr3t != null;

	public SafeConnector(int? nullable_0 = null)
	{
		CsiApiAssemblyResolver.Dq7MaVQPbYH();
		string string_;
		if (!nullable_0.HasValue)
		{
			GB6jW9GiGJl(out sdRjWbSGpmo, out OrEjWv5Tr3t);
		}
		else if (!SeejWxTbdgF(nullable_0.Value, out string_))
		{
			throw new Exception(string_);
		}
	}

	private static void GB6jW9GiGJl(out cOAPI cOAPI_1, out cSapModel cSapModel_1)
	{
		try
		{
			if ((object)Type.GetTypeFromProgID("CSI.SAFE.API.ETABSObject") == null)
			{
				throw new Exception("Khong tim thay COM class cua SAFE trong Registry (CSI.SAFE.API.ETABSObject).");
			}
			object activeObject = GetActiveObject("CSI.SAFE.API.ETABSObject");
			cOAPI_1 = (cOAPI)activeObject;
			cSapModel_1 = cOAPI_1.SapModel;
		}
		catch (Exception ex)
		{
			throw new Exception("Khong the ket noi den thu vien SAFE API dang mo. Hay chac chan rang SAFE dang chay.\nChi tiet: " + ex.Message);
		}
	}

	private bool SeejWxTbdgF(int int_0, out string string_0)
	{
		string_0 = string.Empty;
		try
		{
			CsiApiAssemblyResolver.Dq7MaVQPbYH();
			object obj = null;
			try
			{
				Helper obj2 = new Helper();
				MethodInfo method = typeof(Helper).GetMethod("GetObjectProcess", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if (method != null)
				{
					obj = method.Invoke(obj2, new object[2] { "CSI.SAFE.API.ETABSObject", int_0 });
				}
			}
			catch
			{
			}
			if (obj == null)
			{
				obj = GetActiveObject("CSI.SAFE.API.ETABSObject");
			}
			if (obj != null)
			{
				sdRjWbSGpmo = (cOAPI)obj;
				OrEjWv5Tr3t = sdRjWbSGpmo.SapModel;
				return true;
			}
			string_0 = $"Khong the ket noi den SAFE (PID={int_0}).";
			return false;
		}
		catch (Exception ex)
		{
			string_0 = "Loi COM: " + ex.Message;
			return false;
		}
	}

	public static List<SafeProcessInfo> dLAjWmoBfZc()
	{
		List<SafeProcessInfo> list = new List<SafeProcessInfo>();
		try
		{
			Process[] processesByName = Process.GetProcessesByName("SAFE");
			foreach (Process process in processesByName)
			{
				try
				{
					string text = process.MainWindowTitle;
					if (string.IsNullOrWhiteSpace(text))
					{
						text = "SAFE";
					}
					list.Add(new SafeProcessInfo
					{
						Pid = process.Id,
						Title = text
					});
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
		return list;
	}

	[DllImport("oleaut32.dll", PreserveSig = false)]
	private static extern void GetActiveObject(ref Guid rclsid, nint pvReserved, [MarshalAs(UnmanagedType.IUnknown)] out object ppunk);

	[DllImport("ole32.dll", EntryPoint = "CLSIDFromProgID", PreserveSig = false)]
	private static extern void xgmjWj0GBVw([MarshalAs(UnmanagedType.LPWStr)] string string_0, out Guid guid_0);

	public static object GetActiveObject(string progId)
	{
		try
		{
			xgmjWj0GBVw(progId, out var guid_);
			GetActiveObject(ref guid_, IntPtr.Zero, out var ppunk);
			return ppunk;
		}
		catch
		{
			throw new Exception("Cannot find active object for " + progId);
		}
	}

	public List<string> kpejWN53ERY()
	{
		if (IsConnected)
		{
			int NumberNames = 0;
			string[] MyName = null;
			if (OrEjWv5Tr3t.RespCombo.GetNameList(ref NumberNames, ref MyName) != 0 || MyName == null)
			{
				return new List<string>();
			}
			return MyName.ToList();
		}
		return new List<string>();
	}

	public List<string> wM4jWclPL8v()
	{
		List<string> list = new List<string>();
		if (IsConnected)
		{
			try
			{
				int NumberItems = 0;
				int[] ObjectType = null;
				string[] ObjectName = null;
				if (OrEjWv5Tr3t.SelectObj.GetSelected(ref NumberItems, ref ObjectType, ref ObjectName) == 0 && NumberItems > 0)
				{
					for (int i = 0; i < NumberItems; i++)
					{
						if (ObjectType[i] == 2)
						{
							list.Add(ObjectName[i]);
						}
					}
				}
			}
			catch
			{
			}
			return list;
		}
		return list;
	}

	public string L1ajWTiMuxY(string string_0)
	{
		if (!IsConnected)
		{
			return string_0;
		}
		try
		{
			string Label = "";
			string Story = "";
			if (OrEjWv5Tr3t.FrameObj.GetLabelFromName(string_0, ref Label, ref Story) == 0 && !string.IsNullOrEmpty(Label))
			{
				return Label;
			}
		}
		catch
		{
		}
		return string_0;
	}

	public EtabsBeamForceItem PDejW3CoKtG(string string_0, string string_1)
	{
		if (!IsConnected)
		{
			return null;
		}
		OrEjWv5Tr3t.SetPresentUnits(eUnits.kN_m_C);
		OrEjWv5Tr3t.Results.Setup.DeselectAllCasesAndCombosForOutput();
		int num = OrEjWv5Tr3t.Results.Setup.SetComboSelectedForOutput(string_1);
		if (num == 0)
		{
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
			double[] T = null;
			double[] M = null;
			double[] M2 = null;
			int num2 = OrEjWv5Tr3t.Results.FrameForce(string_0, eItemTypeElm.ObjectElm, ref NumberResults, ref Obj, ref ObjSta, ref Elm, ref ElmSta, ref LoadCase, ref StepType, ref StepNum, ref P, ref V, ref V2, ref T, ref M, ref M2);
			if (num2 == 0)
			{
				if (NumberResults != 0)
				{
					EtabsBeamForceItem etabsBeamForceItem = new EtabsBeamForceItem(string_0, string_1);
					double Ang = 0.0;
					bool Advanced = false;
					int localAxes = OrEjWv5Tr3t.FrameObj.GetLocalAxes(string_0, ref Ang, ref Advanced);
					if (localAxes == 0)
					{
						EtabsForceComponentMapping etabsForceComponentMapping2 = EtabsForceComponentMapping.iZkj0XDWRcb(Ang, Advanced);
						etabsBeamForceItem.LocalAxisAngle = Ang;
						etabsBeamForceItem.MomentComponent = etabsForceComponentMapping2.MomentComponent;
						etabsBeamForceItem.ShearComponent = etabsForceComponentMapping2.ShearComponent;
						List<double> list = new List<double>();
						List<double> list2 = new List<double>();
						List<double> list3 = new List<double>();
						for (int i = 0; i < NumberResults; i++)
						{
							list.Add(ObjSta[i]);
							double num3 = (etabsForceComponentMapping2.UseV2M3 ? M2[i] : M[i]);
							double item = ((!etabsForceComponentMapping2.UseV2M3) ? V2[i] : V[i]);
							list2.Add(num3 * etabsForceComponentMapping2.MomentSignFactor);
							list3.Add(item);
						}
						etabsBeamForceItem.CalculateEnvelope(list, list2, list3);
						return etabsBeamForceItem;
					}
					throw new Exception($"Khong doc duoc local axis cua dam SAFE '{string_0}'. Ma loi: {localAxes}.");
				}
				throw new Exception("Không lấy được nội lực cho dầm '" + string_0 + "'.\n\nLƯU Ý QUAN TRỌNG: SAFE API nhận diện 'Name' (Unique Name) thay vì nhãn (Label). Ví dụ dầm bạn đang nhìn là 'B29' nhưng Name hệ thống có thể là '29', '105' v.v.\n-> Hãy quay lại SAFE, Right-Click vào dầm -> tab Geometry -> copy thông số 'Name' và dán vào đây.");
			}
			throw new Exception($"SAFE API FrameForce trả về mã lỗi {num2} cho dầm '{string_0}'. (0=Thành công, khác 0=Lỗi API/Tên sai).");
		}
		throw new Exception($"Không thể thiết lập Output cho Load Combo '{string_1}'. Mã lỗi: {num}");
	}

	public bool r3PjWZdYxL1(string string_0, out double[] double_0, out double[] double_1)
	{
		double_0 = new double[3];
		double_1 = new double[3];
		if (IsConnected)
		{
			try
			{
				OrEjWv5Tr3t.SetPresentUnits(eUnits.kN_m_C);
				string Point = "";
				string Point2 = "";
				if (OrEjWv5Tr3t.FrameObj.GetPoints(string_0, ref Point, ref Point2) == 0)
				{
					double X = 0.0;
					double Y = 0.0;
					double Z = 0.0;
					OrEjWv5Tr3t.PointObj.GetCoordCartesian(Point, ref X, ref Y, ref Z);
					double_0[0] = X;
					double_0[1] = Y;
					double_0[2] = Z;
					double X2 = 0.0;
					double Y2 = 0.0;
					double Z2 = 0.0;
					OrEjWv5Tr3t.PointObj.GetCoordCartesian(Point2, ref X2, ref Y2, ref Z2);
					double_1[0] = X2;
					double_1[1] = Y2;
					double_1[2] = Z2;
					return true;
				}
			}
			catch
			{
			}
			return false;
		}
		return false;
	}

	public bool Y8mjWPETiZP(string string_0, out double double_0, out double double_1, out double double_2)
	{
		double_0 = 0.0;
		double_1 = 0.0;
		double_2 = 0.0;
		if (IsConnected)
		{
			try
			{
				OrEjWv5Tr3t.SetPresentUnits(eUnits.kN_m_C);
				double_2 = 6000.0;
				string PropName = "";
				string SAuto = "";
				if (OrEjWv5Tr3t.FrameObj.GetSection(string_0, ref PropName, ref SAuto) == 0 && !string.IsNullOrEmpty(PropName))
				{
					string FileName = "";
					string MatProp = "";
					string Notes = "";
					string GUID = "";
					double T = 0.0;
					double T2 = 0.0;
					int Color = 0;
					if (OrEjWv5Tr3t.PropFrame.GetRectangle(PropName, ref FileName, ref MatProp, ref T, ref T2, ref Color, ref Notes, ref GUID) == 0)
					{
						double_1 = Math.Round(T * 1000.0, 0);
						double_0 = Math.Round(T2 * 1000.0, 0);
					}
				}
				return !(double_0 <= 0.0) && double_1 > 0.0 && double_2 > 0.0;
			}
			catch
			{
				return false;
			}
		}
		return false;
	}

	public void Close()
	{
		if (sdRjWbSGpmo != null && Marshal.IsComObject(sdRjWbSGpmo))
		{
			Marshal.ReleaseComObject(sdRjWbSGpmo);
		}
	}

	public (List<double>, List<string>, List<double>, List<string>) cJfjWRQdjMG()
	{
		List<double> list = new List<double>();
		List<string> list2 = new List<string>();
		List<double> list3 = new List<double>();
		List<string> list4 = new List<string>();
		if (OrEjWv5Tr3t != null)
		{
			try
			{
				OrEjWv5Tr3t.SetPresentUnits(eUnits.kN_m_C);
			}
			catch
			{
			}
			try
			{
				(List<double>, List<string>, List<double>, List<string>) tuple = Jr4jWJtTTnS(OrEjWv5Tr3t);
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
				OrEjWv5Tr3t.GridSys.GetNameList(ref NumberNames, ref MyName);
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
				if (OrEjWv5Tr3t.GridSys.GetGridSys_2(name, ref Xo, ref Yo, ref RZ, ref GridSysType, ref NumXLines, ref NumYLines, ref GridLineIDX, ref GridLineIDY, ref OrdinateX, ref OrdinateY, ref VisibleX, ref VisibleY, ref BubbleLocX, ref BubbleLocY) != 0)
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

	private static (List<double>, List<string>, List<double>, List<string>) Jr4jWJtTTnS(cSapModel cSapModel_1)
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
		string text = null;
		string[] array = TableKey;
		foreach (string text2 in array)
		{
			if (text2.IndexOf("Grid", StringComparison.OrdinalIgnoreCase) >= 0 && text2.IndexOf("Line", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				text = text2;
				break;
			}
		}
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
				string text3 = FieldsKeysIncluded[num6];
				if (num2 < 0 && (text3.Equals("ID", StringComparison.OrdinalIgnoreCase) || text3.Equals("Grid ID", StringComparison.OrdinalIgnoreCase) || text3.Equals("Line ID", StringComparison.OrdinalIgnoreCase)))
				{
					num2 = num6;
				}
				if (num3 < 0 && (text3.IndexOf("Type", StringComparison.OrdinalIgnoreCase) >= 0 || text3.Equals("Direction", StringComparison.OrdinalIgnoreCase) || text3.Equals("Axis", StringComparison.OrdinalIgnoreCase)))
				{
					num3 = num6;
				}
				if (num4 < 0 && text3.IndexOf("Ordinate", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					num4 = num6;
				}
				if (num5 < 0 && (text3.IndexOf("Visible", StringComparison.OrdinalIgnoreCase) >= 0 || text3.IndexOf("Show", StringComparison.OrdinalIgnoreCase) >= 0))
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
				string text4 = TableData[num7 * num + num3] ?? "";
				string s = TableData[num7 * num + num4] ?? "0";
				string text5 = ((num5 < 0) ? "Yes" : (TableData[num7 * num + num5] ?? "Yes"));
				if (text5.Equals("No", StringComparison.OrdinalIgnoreCase) || text5.Equals("None", StringComparison.OrdinalIgnoreCase) || text5.Equals("False", StringComparison.OrdinalIgnoreCase) || !double.TryParse(s, NumberStyles.Any, invariantCulture, out var result))
				{
					continue;
				}
				if (!text4.StartsWith("X", StringComparison.OrdinalIgnoreCase))
				{
					if (text4.StartsWith("Y", StringComparison.OrdinalIgnoreCase))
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

	public List<PlanSlabItem> dncjWDCOlo7()
	{
		List<PlanSlabItem> list = new List<PlanSlabItem>();
		if (IsConnected)
		{
			try
			{
				OrEjWv5Tr3t.SetPresentUnits(eUnits.kN_m_C);
				int NumberNames = 0;
				string[] MyName = null;
				if (OrEjWv5Tr3t.AreaObj.GetNameList(ref NumberNames, ref MyName) == 0 && MyName != null)
				{
					string[] array = MyName;
					foreach (string name in array)
					{
						string Label = "";
						string Story = "";
						OrEjWv5Tr3t.AreaObj.GetLabelFromName(name, ref Label, ref Story);
						int NumberPoints = 0;
						string[] Point = null;
						if (OrEjWv5Tr3t.AreaObj.GetPoints(name, ref NumberPoints, ref Point) != 0 || Point == null)
						{
							continue;
						}
						List<double> list2 = new List<double>();
						List<double> list3 = new List<double>();
						bool flag = true;
						string[] array2 = Point;
						foreach (string name2 in array2)
						{
							double X = 0.0;
							double Y = 0.0;
							double Z = 0.0;
							if (OrEjWv5Tr3t.PointObj.GetCoordCartesian(name2, ref X, ref Y, ref Z) != 0)
							{
								flag = false;
								break;
							}
							list2.Add(X);
							list3.Add(Y);
						}
						if (flag && list2.Count >= 3)
						{
							list.Add(new PlanSlabItem
							{
								Name = name,
								Label = Label,
								StoryName = Story,
								XPoints = list2,
								YPoints = list3
							});
						}
					}
				}
			}
			catch
			{
			}
			return list;
		}
		return list;
	}

	internal static bool yMc0yv65KXQSCrAxneKG()
	{
		return DS6wYp65as4rWRkrv4GC == null;
	}
}
