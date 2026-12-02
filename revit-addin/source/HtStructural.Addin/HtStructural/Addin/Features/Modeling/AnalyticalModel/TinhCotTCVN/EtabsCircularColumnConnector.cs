using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSiAPIv1;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTCVN;

internal class EtabsCircularColumnConnector
{
	private readonly object G9dmCyEOaFt;

	private readonly cSapModel gm2mCSMx4gx;

	private Dictionary<string, (double, double, double)> gQUmCWXwmXC = new Dictionary<string, (double, double, double)>();

	private static object RcO03A6R6xd1pgVPEJsJ;

	public bool IsConnected => gm2mCSMx4gx != null;

	public EtabsCircularColumnConnector()
	{
		CsiApiAssemblyResolver.Dq7MaVQPbYH();
		l9TmCvGtTGa(out Unsafe.As<object, cOAPI>(ref G9dmCyEOaFt), out gm2mCSMx4gx);
	}

	private static void l9TmCvGtTGa(out cOAPI cOAPI_0, out cSapModel cSapModel_1)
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
	private static extern void RKYmCB2bx60([MarshalAs(UnmanagedType.LPWStr)] string string_0, out Guid guid_0);

	public static object GetActiveObject(string progId)
	{
		RKYmCB2bx60(progId, out var guid_);
		GetActiveObject(ref guid_, IntPtr.Zero, out var ppunk);
		return ppunk;
	}

	public List<string> O1BmCGtxPKx()
	{
		if (IsConnected)
		{
			int NumberNames = 0;
			string[] MyName = null;
			if (gm2mCSMx4gx.RespCombo.GetNameList(ref NumberNames, ref MyName) != 0 || MyName == null)
			{
				return new List<string>();
			}
			return MyName.ToList();
		}
		return new List<string>();
	}

	public List<string> yhmmChgJFsU()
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
				if (gm2mCSMx4gx.Story.GetStories_2(ref BaseElevation, ref NumberStories, ref StoryNames, ref StoryElevations, ref StoryHeights, ref IsMasterStory, ref SimilarToStory, ref SpliceAbove, ref SpliceHeight, ref color) == 0 && StoryNames != null)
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

	public Dictionary<string, double> b5WmCwVx0Bi()
	{
		Dictionary<string, double> dictionary = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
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
				gm2mCSMx4gx.SetPresentUnits(eUnits.N_mm_C);
				if (gm2mCSMx4gx.Story.GetStories_2(ref BaseElevation, ref NumberStories, ref StoryNames, ref StoryElevations, ref StoryHeights, ref IsMasterStory, ref SimilarToStory, ref SpliceAbove, ref SpliceHeight, ref color) == 0 && StoryNames != null && StoryHeights != null)
				{
					for (int i = 0; i < StoryNames.Length; i++)
					{
						if (StoryNames[i] != "Base" && StoryHeights[i] > 0.0)
						{
							dictionary[StoryNames[i]] = StoryHeights[i];
						}
					}
				}
			}
			catch
			{
			}
			return dictionary;
		}
		return dictionary;
	}

	public List<string> uPMmCQyrbYc()
	{
		List<string> list = new List<string>();
		if (IsConnected)
		{
			try
			{
				int NumberItems = 0;
				int[] ObjectType = null;
				string[] ObjectName = null;
				if (gm2mCSMx4gx.SelectObj.GetSelected(ref NumberItems, ref ObjectType, ref ObjectName) == 0 && NumberItems > 0)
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

	public List<string> nxlmC62cXBQ()
	{
		List<string> list = new List<string>();
		if (IsConnected)
		{
			try
			{
				int NumberNames = 0;
				string[] MyName = null;
				if (gm2mCSMx4gx.FrameObj.GetNameList(ref NumberNames, ref MyName) == 0 && NumberNames > 0)
				{
					for (int i = 0; i < NumberNames; i++)
					{
						string text = MyName[i];
						string Label = "";
						string Story = "";
						if (gm2mCSMx4gx.FrameObj.GetLabelFromName(text, ref Label, ref Story) == 0 && !string.IsNullOrEmpty(Label) && Label.IndexOf("C", StringComparison.OrdinalIgnoreCase) >= 0)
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

	public List<FrameSectionAssignment> bxdmCr4MIJI(List<string> list_0)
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
				if (gm2mCSMx4gx.FrameObj.GetSection(item, ref PropName, ref SAuto) == 0)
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

	public List<CircularFrameSection> X9ZmCXQ1ZiG(List<string> list_0)
	{
		List<CircularFrameSection> list = new List<CircularFrameSection>();
		if (!IsConnected || list_0 == null)
		{
			return list;
		}
		gm2mCSMx4gx.SetPresentUnits(eUnits.N_mm_C);
		foreach (string item in list_0.Distinct().ToList())
		{
			try
			{
				string FileName = "";
				string MatProp = "";
				double T = 0.0;
				int Color = 0;
				string Notes = "";
				string GUID = "";
				if (gm2mCSMx4gx.PropFrame.GetCircle(item, ref FileName, ref MatProp, ref T, ref Color, ref Notes, ref GUID) == 0 && T > 0.0)
				{
					list.Add(new CircularFrameSection
					{
						Name = item,
						Diameter = T,
						RebarConfig = "Circular"
					});
				}
			}
			catch
			{
			}
		}
		return list;
	}

	private void XwcmC0WeP9q(string string_0, out double double_0, out double double_1, out double double_2)
	{
		double_0 = 0.0;
		double_1 = 0.0;
		double_2 = 0.0;
		if (gQUmCWXwmXC.TryGetValue(string_0, out var value))
		{
			(double_0, double_1, double_2) = value;
			return;
		}
		try
		{
			string Point = "";
			string Point2 = "";
			if (gm2mCSMx4gx.FrameObj.GetPoints(string_0, ref Point, ref Point2) == 0)
			{
				double Z = 0.0;
				if (gm2mCSMx4gx.PointObj.GetCoordCartesian(Point, ref double_0, ref double_1, ref Z) == 0)
				{
					double_2 = Z;
					gQUmCWXwmXC[string_0] = (double_0, double_1, double_2);
				}
			}
		}
		catch
		{
		}
	}

	public List<EtabsColumnForce> TclmC2Uemgl(List<string> list_0, List<string> list_1)
	{
		List<EtabsColumnForce> list = new List<EtabsColumnForce>();
		if (!IsConnected || list_0 == null || list_1 == null)
		{
			return list;
		}
		gQUmCWXwmXC.Clear();
		gm2mCSMx4gx.SetPresentUnits(eUnits.kN_m_C);
		foreach (string combo in list_1)
		{
			gm2mCSMx4gx.Results.Setup.DeselectAllCasesAndCombosForOutput();
			if (gm2mCSMx4gx.Results.Setup.SetComboSelectedForOutput(combo) != 0)
			{
				continue;
			}
			foreach (string i8Ub1pMDlcy in list_0)
			{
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
					if (gm2mCSMx4gx.Results.FrameForce(i8Ub1pMDlcy, eItemTypeElm.ObjectElm, ref NumberResults, ref Obj, ref ObjSta, ref Elm, ref ElmSta, ref LoadCase, ref StepType, ref StepNum, ref P, ref V, ref V2, ref T, ref M, ref M2) != 0 || NumberResults == 0)
					{
						continue;
					}
					string Label = i8Ub1pMDlcy;
					string Story = "";
					try
					{
						gm2mCSMx4gx.FrameObj.GetLabelFromName(i8Ub1pMDlcy, ref Label, ref Story);
					}
					catch
					{
					}
					double double_ = 0.0;
					double double_2 = 0.0;
					double double_3 = 0.0;
					XwcmC0WeP9q(i8Ub1pMDlcy, out double_, out double_2, out double_3);
					for (int i = 0; i < NumberResults; i++)
					{
						list.Add(new EtabsColumnForce
						{
							Group = "",
							Story = Story,
							Label = Label,
							UniqueName = i8Ub1pMDlcy,
							Combo = combo,
							Station = Math.Round(ObjSta[i], 3),
							P = Math.Round(P[i], 2),
							V2 = Math.Round(V[i], 2),
							V3 = Math.Round(V2[i], 2),
							M2 = Math.Round(M[i], 3),
							M3 = Math.Round(M2[i], 3),
							X = double_,
							Y = double_2,
							ZBase = Math.Round(double_3, 3)
						});
					}
					if (NumberResults > 2)
					{
						double JI3b1tv3ar3 = ObjSta.Min();
						double uC8b1zVLNwN = ObjSta.Max();
						list.RemoveAll((EtabsColumnForce r) => r.UniqueName == i8Ub1pMDlcy && r.Combo == combo && Math.Abs(r.Station - JI3b1tv3ar3) > 0.001 && Math.Abs(r.Station - uC8b1zVLNwN) > 0.001);
					}
				}
				catch
				{
				}
			}
		}
		return list;
	}

	public double TBqmCfccBHZ(string string_0)
	{
		if (!IsConnected)
		{
			return 0.0;
		}
		try
		{
			gm2mCSMx4gx.SetPresentUnits(eUnits.N_mm_C);
			string Point = "";
			string Point2 = "";
			gm2mCSMx4gx.FrameObj.GetPoints(string_0, ref Point, ref Point2);
			double X = 0.0;
			double Y = 0.0;
			double Z = 0.0;
			double X2 = 0.0;
			double Y2 = 0.0;
			double Z2 = 0.0;
			gm2mCSMx4gx.PointObj.GetCoordCartesian(Point, ref X, ref Y, ref Z);
			gm2mCSMx4gx.PointObj.GetCoordCartesian(Point2, ref X2, ref Y2, ref Z2);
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

	public (List<double>, List<string>, List<double>, List<string>) BYFmCIV5uWd()
	{
		List<double> list = new List<double>();
		List<string> list2 = new List<string>();
		List<double> list3 = new List<double>();
		List<string> list4 = new List<string>();
		if (gm2mCSMx4gx != null)
		{
			try
			{
				int NumberTables = 0;
				string[] TableKey = null;
				string[] TableName = null;
				int[] ImportType = null;
				gm2mCSMx4gx.DatabaseTables.GetAvailableTables(ref NumberTables, ref TableKey, ref TableName, ref ImportType);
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
				if (text == null)
				{
					return (list, list2, list3, list4);
				}
				string[] FieldKeyList = new string[0];
				int TableVersion = 0;
				int NumberRecords = 0;
				string[] FieldsKeysIncluded = null;
				string[] TableData = null;
				if (gm2mCSMx4gx.DatabaseTables.GetTableForDisplayArray(text, ref FieldKeyList, "All", ref TableVersion, ref FieldsKeysIncluded, ref NumberRecords, ref TableData) != 0 || NumberRecords == 0 || FieldsKeysIncluded == null || TableData == null)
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
			}
			catch
			{
			}
			return (list, list2, list3, list4);
		}
		return (list, list2, list3, list4);
	}

	internal static bool NoavYS6RroPPQd1ohNpW()
	{
		return RcO03A6R6xd1pgVPEJsJ == null;
	}
}
