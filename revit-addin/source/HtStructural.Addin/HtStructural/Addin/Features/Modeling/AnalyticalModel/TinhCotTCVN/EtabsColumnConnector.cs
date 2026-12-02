using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSiAPIv1;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTCVN;

internal class EtabsColumnConnector
{
	private readonly object CqNm3OvDxAL;

	private readonly cSapModel duim3qWYQN6;

	private Dictionary<string, (double, double, double, double)> rMAm3g056SA = new Dictionary<string, (double, double, double, double)>();

	internal static object YpSKRG6D7hYcOKlJ4ive;

	public bool IsConnected => duim3qWYQN6 != null;

	public EtabsColumnConnector()
	{
		CsiApiAssemblyResolver.Dq7MaVQPbYH();
		p05m3rlEJ4i(out Unsafe.As<object, cOAPI>(ref CqNm3OvDxAL), out duim3qWYQN6);
	}

	private static void p05m3rlEJ4i(out cOAPI cOAPI_0, out cSapModel cSapModel_1)
	{
		try
		{
			object activeObject = GetActiveObject("CSI.ETABS.API.ETABSObject");
			cOAPI_0 = (cOAPI)activeObject;
			cSapModel_1 = cOAPI_0.SapModel;
		}
		catch (Exception ex)
		{
			throw new Exception("Khong the ket noi den ETABS. Hay chac chan rang ETABS dang chay.\n" + ex.Message);
		}
	}

	[DllImport("oleaut32.dll", PreserveSig = false)]
	private static extern void GetActiveObject(ref Guid rclsid, nint pvReserved, [MarshalAs(UnmanagedType.IUnknown)] out object ppunk);

	[DllImport("ole32.dll", EntryPoint = "CLSIDFromProgID", PreserveSig = false)]
	private static extern void N3Vm3Xf6ABB([MarshalAs(UnmanagedType.LPWStr)] string string_0, out Guid guid_0);

	public static object GetActiveObject(string progId)
	{
		N3Vm3Xf6ABB(progId, out var guid_);
		GetActiveObject(ref guid_, IntPtr.Zero, out var ppunk);
		return ppunk;
	}

	public List<string> imAm30WMBqZ()
	{
		if (IsConnected)
		{
			int NumberNames = 0;
			string[] MyName = null;
			if (duim3qWYQN6.RespCombo.GetNameList(ref NumberNames, ref MyName) != 0 || MyName == null)
			{
				return new List<string>();
			}
			return MyName.ToList();
		}
		return new List<string>();
	}

	public List<string> rAWm32OfB8W()
	{
		if (IsConnected)
		{
			try
			{
				double BaseElevation = 0.0;
				int NumberStories = 0;
				string[] StoryNames = null;
				double[] StoryElevations = null;
				double[] StoryHeights = null;
				bool[] IsMasterStory = null;
				string[] SimilarToStory = null;
				bool[] SpliceAbove = null;
				double[] SpliceHeight = null;
				int[] color = null;
				if (duim3qWYQN6.Story.GetStories_2(ref BaseElevation, ref NumberStories, ref StoryNames, ref StoryElevations, ref StoryHeights, ref IsMasterStory, ref SimilarToStory, ref SpliceAbove, ref SpliceHeight, ref color) == 0 && StoryNames != null)
				{
					return StoryNames.Where((string s) => s != "Base").ToList();
				}
			}
			catch
			{
			}
			return new List<string>();
		}
		return new List<string>();
	}

	public List<string> NLSm3fOD7vU()
	{
		List<string> list = new List<string>();
		if (IsConnected)
		{
			try
			{
				int NumberItems = 0;
				int[] ObjectType = null;
				string[] ObjectName = null;
				if (duim3qWYQN6.SelectObj.GetSelected(ref NumberItems, ref ObjectType, ref ObjectName) == 0 && NumberItems > 0)
				{
					for (int i = 0; i < NumberItems; i++)
					{
						if (ObjectType[i] == 2)
						{
							string text = ObjectName[i];
							eFrameDesignOrientation DesignOrientation = eFrameDesignOrientation.Null;
							if (duim3qWYQN6.FrameObj.GetDesignOrientation(text, ref DesignOrientation) == 0 && DesignOrientation == eFrameDesignOrientation.Column)
							{
								list.Add(text);
							}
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

	public List<string> Gsgm3InomR8()
	{
		List<string> list = new List<string>();
		if (IsConnected)
		{
			try
			{
				int NumberNames = 0;
				string[] MyName = null;
				if (duim3qWYQN6.FrameObj.GetNameList(ref NumberNames, ref MyName) == 0 && NumberNames > 0)
				{
					for (int i = 0; i < NumberNames; i++)
					{
						string text = MyName[i];
						eFrameDesignOrientation DesignOrientation = eFrameDesignOrientation.Null;
						if (duim3qWYQN6.FrameObj.GetDesignOrientation(text, ref DesignOrientation) == 0 && DesignOrientation == eFrameDesignOrientation.Column)
						{
							list.Add(text);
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

	public List<FrameSectionAssignment> Lg6m3yPTylw(List<string> list_0)
	{
		List<FrameSectionAssignment> list = new List<FrameSectionAssignment>();
		if (!IsConnected || list_0 == null)
		{
			return list;
		}
		foreach (string item in list_0)
		{
			try
			{
				string PropName = "";
				string SAuto = "";
				if (duim3qWYQN6.FrameObj.GetSection(item, ref PropName, ref SAuto) == 0)
				{
					list.Add(new FrameSectionAssignment
					{
						UniqueName = item,
						AnalysisSect = PropName
					});
				}
			}
			catch
			{
			}
		}
		return list;
	}

	public List<RectFrameSection> Y0Tm3S6RCq6(List<string> list_0)
	{
		List<RectFrameSection> list = new List<RectFrameSection>();
		if (!IsConnected || list_0 == null)
		{
			return list;
		}
		duim3qWYQN6.SetPresentUnits(eUnits.N_mm_C);
		foreach (string item in list_0.Distinct().ToList())
		{
			try
			{
				string FileName = "";
				string MatProp = "";
				double T = 0.0;
				double T2 = 0.0;
				int Color = 0;
				string Notes = "";
				string GUID = "";
				if (duim3qWYQN6.PropFrame.GetRectangle(item, ref FileName, ref MatProp, ref T, ref T2, ref Color, ref Notes, ref GUID) == 0)
				{
					list.Add(new RectFrameSection
					{
						Name = item,
						Depth_t3 = T,
						Width_t2 = T2,
						RebarConfig = "R/C"
					});
				}
			}
			catch
			{
			}
		}
		return list;
	}

	private void URUm3WlQ7mE(string string_0, out double double_0, out double double_1, out double double_2, out double double_3)
	{
		double_0 = 0.0;
		double_1 = 0.0;
		double_2 = 0.0;
		double_3 = 0.0;
		if (!rMAm3g056SA.TryGetValue(string_0, out var value))
		{
			try
			{
				string Point = "";
				string Point2 = "";
				if (duim3qWYQN6.FrameObj.GetPoints(string_0, ref Point, ref Point2) == 0)
				{
					double Z = 0.0;
					if (duim3qWYQN6.PointObj.GetCoordCartesian(Point, ref double_0, ref double_1, ref Z) == 0)
					{
						double_2 = Z;
						bool Advanced = false;
						duim3qWYQN6.FrameObj.GetLocalAxes(string_0, ref double_3, ref Advanced);
						rMAm3g056SA[string_0] = (double_0, double_1, double_2, double_3);
					}
				}
				return;
			}
			catch
			{
				return;
			}
		}
		(double_0, double_1, double_2, double_3) = value;
	}

	public List<EtabsColumnForce> UDTm38FNYmX(List<string> list_0, List<string> list_1)
	{
		List<EtabsColumnForce> list = new List<EtabsColumnForce>();
		if (!IsConnected || list_0 == null || list_1 == null)
		{
			return list;
		}
		rMAm3g056SA.Clear();
		duim3qWYQN6.SetPresentUnits(eUnits.kN_m_C);
		try
		{
			duim3qWYQN6.SelectObj.ClearSelection();
			foreach (string item in list_0)
			{
				duim3qWYQN6.FrameObj.SetSelected(item, Selected: true);
			}
		}
		catch
		{
		}
		Dictionary<string, (string, string)> dictionary = new Dictionary<string, (string, string)>();
		foreach (string item2 in list_0)
		{
			string Label = item2;
			string Story = "";
			try
			{
				duim3qWYQN6.FrameObj.GetLabelFromName(item2, ref Label, ref Story);
			}
			catch
			{
			}
			dictionary[item2] = (Label, Story);
		}
		foreach (string item3 in list_1)
		{
			duim3qWYQN6.Results.Setup.DeselectAllCasesAndCombosForOutput();
			if (duim3qWYQN6.Results.Setup.SetComboSelectedForOutput(item3) != 0)
			{
				continue;
			}
			try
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
				if (duim3qWYQN6.Results.FrameForce("", eItemTypeElm.SelectionElm, ref NumberResults, ref Obj, ref ObjSta, ref Elm, ref ElmSta, ref LoadCase, ref StepType, ref StepNum, ref P, ref V, ref V2, ref T, ref M, ref M2) != 0 || NumberResults == 0 || Obj == null)
				{
					continue;
				}
				List<EtabsColumnForce> list2 = new List<EtabsColumnForce>();
				for (int i = 0; i < NumberResults; i++)
				{
					string text = Obj[i];
					if (!string.IsNullOrEmpty(text) && dictionary.TryGetValue(text, out var value))
					{
						double double_ = 0.0;
						double double_2 = 0.0;
						double double_3 = 0.0;
						double double_4 = 0.0;
						URUm3WlQ7mE(text, out double_, out double_2, out double_3, out double_4);
						list2.Add(new EtabsColumnForce
						{
							Group = "",
							Story = value.Item2,
							Label = value.Item1,
							UniqueName = text,
							Combo = item3,
							Station = Math.Round(ObjSta[i], 3),
							P = Math.Round(P[i], 2),
							V2 = Math.Round(V[i], 2),
							V3 = Math.Round(V2[i], 2),
							M2 = Math.Round(M[i], 3),
							M3 = Math.Round(M2[i], 3),
							X = double_,
							Y = double_2,
							ZBase = Math.Round(double_3, 3),
							Angle = double_4
						});
					}
				}
				foreach (IGrouping<string, EtabsColumnForce> item4 in from r in list2
					group r by r.UniqueName)
				{
					List<EtabsColumnForce> list3 = item4.ToList();
					if (list3.Count > 2)
					{
						double uJWvsANmx9Y = list3.Min((EtabsColumnForce r) => r.Station);
						double Lu2vsF4jF99 = list3.Max((EtabsColumnForce r) => r.Station);
						List<EtabsColumnForce> list4 = list3.Where((EtabsColumnForce r) => Math.Abs(r.Station - uJWvsANmx9Y) <= 0.001).ToList();
						List<EtabsColumnForce> list5 = list3.Where((EtabsColumnForce r) => Math.Abs(r.Station - Lu2vsF4jF99) <= 0.001).ToList();
						if (list4.Count > 0)
						{
							list.Add(list4.First());
						}
						if (list5.Count > 0 && Math.Abs(uJWvsANmx9Y - Lu2vsF4jF99) > 0.001)
						{
							list.Add(list5.First());
						}
					}
					else
					{
						list.AddRange(list3);
					}
				}
			}
			catch
			{
			}
		}
		return list;
	}

	public double oOum35lAYPI(string string_0)
	{
		if (!IsConnected)
		{
			return 0.0;
		}
		try
		{
			duim3qWYQN6.SetPresentUnits(eUnits.N_mm_C);
			string Point = "";
			string Point2 = "";
			duim3qWYQN6.FrameObj.GetPoints(string_0, ref Point, ref Point2);
			double X = 0.0;
			double Y = 0.0;
			double Z = 0.0;
			double X2 = 0.0;
			double Y2 = 0.0;
			double Z2 = 0.0;
			duim3qWYQN6.PointObj.GetCoordCartesian(Point, ref X, ref Y, ref Z);
			duim3qWYQN6.PointObj.GetCoordCartesian(Point2, ref X2, ref Y2, ref Z2);
			double num = X2 - X;
			double num2 = Y2 - Y;
			double num3 = Z2 - Z;
			return Math.Sqrt(num * num + num2 * num2 + num3 * num3);
		}
		catch
		{
			return 0.0;
		}
	}

	public bool L3cm3uLdxfX(string string_0, string string_1)
	{
		if (IsConnected)
		{
			try
			{
				return duim3qWYQN6.FrameObj.ChangeName(string_0, string_1) == 0;
			}
			catch
			{
				return false;
			}
		}
		return false;
	}

	public void RefreshView()
	{
		if (IsConnected)
		{
			try
			{
				duim3qWYQN6.View.RefreshView(0, Zoom: false);
			}
			catch
			{
			}
		}
	}

	public (List<double>, List<string>, List<double>, List<string>) qWKm31lW4nQ()
	{
		List<double> list = new List<double>();
		List<string> list2 = new List<string>();
		List<double> list3 = new List<double>();
		List<string> list4 = new List<string>();
		if (duim3qWYQN6 != null)
		{
			try
			{
				(List<double>, List<string>, List<double>, List<string>) tuple = jium37YbYO7(duim3qWYQN6);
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
				duim3qWYQN6.GridSys.GetNameList(ref NumberNames, ref MyName);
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
				if (duim3qWYQN6.GridSys.GetGridSys_2(name, ref Xo, ref Yo, ref RZ, ref GridSysType, ref NumXLines, ref NumYLines, ref GridLineIDX, ref GridLineIDY, ref OrdinateX, ref OrdinateY, ref VisibleX, ref VisibleY, ref BubbleLocX, ref BubbleLocY) != 0)
				{
					return (list, list2, list3, list4);
				}
				double num = Math.Cos(RZ * Math.PI / 180.0);
				double num2 = Math.Sin(RZ * Math.PI / 180.0);
				bool flag = Math.Abs(num2) > Math.Abs(num);
				List<(double, string)> list5 = new List<(double, string)>();
				List<(double, string)> list6 = new List<(double, string)>();
				if (NumXLines > 0 && OrdinateX != null)
				{
					for (int i = 0; i < NumXLines; i++)
					{
						bool num3 = VisibleX == null || i >= VisibleX.Length || VisibleX[i];
						bool flag2 = GridLineIDY == null || i >= GridLineIDY.Length || (!string.IsNullOrEmpty(GridLineIDY[i]) && !string.Equals(GridLineIDY[i], "None", StringComparison.OrdinalIgnoreCase));
						if (num3 && flag2)
						{
							string item = ((GridLineIDX != null && i < GridLineIDX.Length) ? GridLineIDX[i] : (i + 1).ToString());
							if (!flag)
							{
								list5.Add((Xo + OrdinateX[i] * num, item));
							}
							else
							{
								list6.Add((Yo + OrdinateX[i] * num2, item));
							}
						}
					}
				}
				if (NumYLines > 0 && OrdinateY != null)
				{
					for (int j = 0; j < NumYLines; j++)
					{
						bool num4 = VisibleY == null || j >= VisibleY.Length || VisibleY[j];
						bool flag3 = BubbleLocY == null || j >= BubbleLocY.Length || (!string.IsNullOrEmpty(BubbleLocY[j]) && !string.Equals(BubbleLocY[j], "None", StringComparison.OrdinalIgnoreCase));
						if (num4 && flag3)
						{
							string item2 = ((BubbleLocX != null && j < BubbleLocX.Length) ? BubbleLocX[j] : ((char)(65 + j)).ToString());
							if (!flag)
							{
								list6.Add((Yo + OrdinateY[j] * num, item2));
							}
							else
							{
								list5.Add((Xo - OrdinateY[j] * num2, item2));
							}
						}
					}
				}
				foreach (var item3 in from p in list5.GroupBy(((double Pos, string Name) p) => Math.Round(p.Pos, 3)).Select((IGrouping<double, (double Pos, string Name)> g) => g.First())
					orderby p.Pos
					select p)
				{
					list.Add(item3.Pos);
					list2.Add(item3.Name);
				}
				foreach (var item4 in from p in list6.GroupBy(((double Pos, string Name) p) => Math.Round(p.Pos, 3)).Select((IGrouping<double, (double Pos, string Name)> g) => g.First())
					orderby p.Pos
					select p)
				{
					list3.Add(item4.Pos);
					list4.Add(item4.Name);
				}
			}
			catch
			{
			}
			return (list, list2, list3, list4);
		}
		return (list, list2, list3, list4);
	}

	private static (List<double>, List<string>, List<double>, List<string>) jium37YbYO7(cSapModel cSapModel_1)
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
				if (text5.Equals("No", StringComparison.OrdinalIgnoreCase) || text5.Equals("False", StringComparison.OrdinalIgnoreCase) || text5.Equals("None", StringComparison.OrdinalIgnoreCase) || !double.TryParse(s, NumberStyles.Any, invariantCulture, out var result))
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

	internal static bool w9wvZ26DO9sUMGsOF4Zh()
	{
		return YpSKRG6D7hYcOKlJ4ive == null;
	}
}
