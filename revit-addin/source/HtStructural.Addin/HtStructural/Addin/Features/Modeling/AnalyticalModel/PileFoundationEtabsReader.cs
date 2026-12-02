#define TRACE
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSiAPIv1;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhSan;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.Tinhmongcoc;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

internal class PileFoundationEtabsReader
{
	public class dJ9hoeDFNRnbFPPutFTu
	{
		[CompilerGenerated]
		private string ygxDFcb5M98;

		[CompilerGenerated]
		private double zmiDFTM59DA;

		[CompilerGenerated]
		private double DZTDF3MMW1G;

		[CompilerGenerated]
		private double z5HDFZ038i4;

		[CompilerGenerated]
		private double zsCDFPJBJ9l;

		[CompilerGenerated]
		private double pt4DFRgfOcl;

		internal static object EAIkggf7eVTmqWwJLAP9;

		public string AreaName
		{
			[CompilerGenerated]
			get
			{
				return ygxDFcb5M98;
			}
			[CompilerGenerated]
			set
			{
				ygxDFcb5M98 = value;
			}
		}

		public double X1
		{
			[CompilerGenerated]
			get
			{
				return zmiDFTM59DA;
			}
			[CompilerGenerated]
			set
			{
				zmiDFTM59DA = value;
			}
		}

		public double Y1
		{
			[CompilerGenerated]
			get
			{
				return DZTDF3MMW1G;
			}
			[CompilerGenerated]
			set
			{
				DZTDF3MMW1G = value;
			}
		}

		public double X2
		{
			[CompilerGenerated]
			get
			{
				return z5HDFZ038i4;
			}
			[CompilerGenerated]
			set
			{
				z5HDFZ038i4 = value;
			}
		}

		public double Y2
		{
			[CompilerGenerated]
			get
			{
				return zsCDFPJBJ9l;
			}
			[CompilerGenerated]
			set
			{
				zsCDFPJBJ9l = value;
			}
		}

		public double Thickness
		{
			[CompilerGenerated]
			get
			{
				return pt4DFRgfOcl;
			}
			[CompilerGenerated]
			set
			{
				pt4DFRgfOcl = value;
			}
		}

		internal static bool RMkMW1f7lbwkoDj9js4I()
		{
			return EAIkggf7eVTmqWwJLAP9 == null;
		}
	}

	private cOAPI Huo9kOFKivW;

	private cSapModel mn09kqpMtQT;

	[CompilerGenerated]
	private string s0G9kgLYij5;

	private Dictionary<string, (double, double, double)> SfR9kau06K4 = new Dictionary<string, (double, double, double)>();

	private static object H48kZt6HII2BO0Mp0djn;

	public cSapModel SapModel => mn09kqpMtQT;

	public string LastConnectionError
	{
		[CompilerGenerated]
		get
		{
			return s0G9kgLYij5;
		}
		[CompilerGenerated]
		private set
		{
			s0G9kgLYij5 = value;
		}
	}

	public bool IsConnected => mn09kqpMtQT != null;

	public PileFoundationEtabsReader()
	{
		CsiApiAssemblyResolver.Dq7MaVQPbYH();
		CC59k9UPXrB();
	}

	public bool CC59k9UPXrB()
	{
		try
		{
			object activeObject = GetActiveObject("CSI.ETABS.API.ETABSObject");
			Huo9kOFKivW = (cOAPI)activeObject;
			mn09kqpMtQT = Huo9kOFKivW.SapModel;
			LastConnectionError = null;
			return true;
		}
		catch (Exception ex)
		{
			Huo9kOFKivW = null;
			mn09kqpMtQT = null;
			LastConnectionError = "Khong the ket noi den ETABS. Hay chac chan ETABS dang chay. " + ex.Message;
			return false;
		}
	}

	[DllImport("oleaut32.dll", PreserveSig = false)]
	private static extern void GetActiveObject(ref Guid rclsid, nint pvReserved, [MarshalAs(UnmanagedType.IUnknown)] out object ppunk);

	[DllImport("ole32.dll", EntryPoint = "CLSIDFromProgID", PreserveSig = false)]
	private static extern void yJs9kxE47BV([MarshalAs(UnmanagedType.LPWStr)] string string_1, out Guid guid_0);

	public static object GetActiveObject(string progId)
	{
		yJs9kxE47BV(progId, out var guid_);
		GetActiveObject(ref guid_, IntPtr.Zero, out var ppunk);
		return ppunk;
	}

	public List<string> GLd9kmgjNyi()
	{
		if (IsConnected)
		{
			int NumberNames = 0;
			string[] MyName = null;
			mn09kqpMtQT.SetPresentUnits(eUnits.kN_m_C);
			if (mn09kqpMtQT.RespCombo.GetNameList(ref NumberNames, ref MyName) != 0 || MyName == null)
			{
				return new List<string>();
			}
			return MyName.ToList();
		}
		return new List<string>();
	}

	public List<string> mGg9kj7P9OA()
	{
		if (IsConnected)
		{
			try
			{
				mn09kqpMtQT.SetPresentUnits(eUnits.kN_m_C);
				double BaseElevation = 0.0;
				int NumberStories = 0;
				string[] StoryNames = null;
				double[] StoryElevations = null;
				double[] StoryHeights = null;
				bool[] IsMasterStory = null;
				bool[] SpliceAbove = null;
				string[] SimilarToStory = null;
				double[] SpliceHeight = null;
				int[] color = null;
				if (mn09kqpMtQT.Story.GetStories_2(ref BaseElevation, ref NumberStories, ref StoryNames, ref StoryElevations, ref StoryHeights, ref IsMasterStory, ref SimilarToStory, ref SpliceAbove, ref SpliceHeight, ref color) == 0 && StoryNames != null)
				{
					List<string> list = new List<string>();
					list.Add("Base");
					list.AddRange(StoryNames);
					return list;
				}
			}
			catch
			{
			}
			return new List<string>();
		}
		return new List<string>();
	}

	public List<(string, double)> Vie9kNfjqEa()
	{
		List<(string, double)> list = new List<(string, double)>();
		if (IsConnected)
		{
			try
			{
				mn09kqpMtQT.SetPresentUnits(eUnits.kN_m_C);
				double BaseElevation = 0.0;
				int NumberStories = 0;
				string[] StoryNames = null;
				double[] StoryElevations = null;
				double[] StoryHeights = null;
				bool[] IsMasterStory = null;
				bool[] SpliceAbove = null;
				string[] SimilarToStory = null;
				double[] SpliceHeight = null;
				int[] color = null;
				if (mn09kqpMtQT.Story.GetStories_2(ref BaseElevation, ref NumberStories, ref StoryNames, ref StoryElevations, ref StoryHeights, ref IsMasterStory, ref SimilarToStory, ref SpliceAbove, ref SpliceHeight, ref color) == 0 && StoryNames != null && StoryElevations != null)
				{
					list.Add(("Base", BaseElevation));
					for (int i = 0; i < StoryNames.Length; i++)
					{
						list.Add((StoryNames[i], StoryElevations[i]));
					}
					list = list.OrderBy(((string Name, double Elevation) x) => x.Elevation).ToList();
				}
			}
			catch
			{
			}
			return list;
		}
		return list;
	}

	public List<string> UMb9kcLlbKE()
	{
		List<string> list = new List<string>();
		if (IsConnected)
		{
			try
			{
				mn09kqpMtQT.SetPresentUnits(eUnits.kN_m_C);
				int NumberItems = 0;
				int[] ObjectType = null;
				string[] ObjectName = null;
				if (mn09kqpMtQT.SelectObj.GetSelected(ref NumberItems, ref ObjectType, ref ObjectName) == 0 && NumberItems > 0)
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

	public List<string> dr79kT1nmkC()
	{
		List<string> list = new List<string>();
		if (IsConnected)
		{
			try
			{
				mn09kqpMtQT.SetPresentUnits(eUnits.kN_m_C);
				int NumberItems = 0;
				int[] ObjectType = null;
				string[] ObjectName = null;
				if (mn09kqpMtQT.SelectObj.GetSelected(ref NumberItems, ref ObjectType, ref ObjectName) == 0 && NumberItems > 0)
				{
					for (int i = 0; i < NumberItems; i++)
					{
						if (ObjectType[i] == 1)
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

	public void QLI9k39Z1B8(string string_1, out double double_0, out double double_1, out double double_2)
	{
		double_0 = 0.0;
		double_1 = 0.0;
		double_2 = 0.0;
		if (!SfR9kau06K4.TryGetValue(string_1, out var value))
		{
			try
			{
				mn09kqpMtQT.SetPresentUnits(eUnits.kN_m_C);
				string Point = "";
				string Point2 = "";
				if (mn09kqpMtQT.FrameObj.GetPoints(string_1, ref Point, ref Point2) == 0 && mn09kqpMtQT.PointObj.GetCoordCartesian(Point, ref double_0, ref double_1, ref double_2) == 0)
				{
					SfR9kau06K4[string_1] = (double_0, double_1, double_2);
				}
				return;
			}
			catch
			{
				return;
			}
		}
		(double_0, double_1, double_2) = value;
	}

	public List<EtabsColumnReaction> AKC9kZx6YDH(List<string> list_0, List<string> list_1)
	{
		List<EtabsColumnReaction> list = new List<EtabsColumnReaction>();
		if (!IsConnected || list_0 == null || list_1 == null)
		{
			return list;
		}
		SfR9kau06K4.Clear();
		mn09kqpMtQT.SetPresentUnits(eUnits.kN_m_C);
		foreach (string item in list_1)
		{
			mn09kqpMtQT.Results.Setup.DeselectAllCasesAndCombosForOutput();
			if (mn09kqpMtQT.Results.Setup.SetComboSelectedForOutput(item) != 0)
			{
				continue;
			}
			foreach (string item2 in list_0)
			{
				try
				{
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
					double[] T = null;
					double[] M = null;
					double[] M2 = null;
					if (mn09kqpMtQT.Results.FrameForce(item2, eItemTypeElm.ObjectElm, ref NumberResults, ref Obj, ref ObjSta, ref Elm, ref ElmSta, ref LoadCase, ref StepType, ref StepNum, ref P, ref V, ref V2, ref T, ref M, ref M2) != 0 || NumberResults == 0)
					{
						continue;
					}
					string Label = item2;
					string Story = "";
					try
					{
						mn09kqpMtQT.FrameObj.GetLabelFromName(item2, ref Label, ref Story);
					}
					catch
					{
					}
					double x = 0.0;
					double y = 0.0;
					double z = 0.0;
					try
					{
						string Point = "";
						string Point2 = "";
						mn09kqpMtQT.FrameObj.GetPoints(item2, ref Point, ref Point2);
						double X = 0.0;
						double Y = 0.0;
						double Z = 0.0;
						double X2 = 0.0;
						double Y2 = 0.0;
						double Z2 = 0.0;
						mn09kqpMtQT.PointObj.GetCoordCartesian(Point, ref X, ref Y, ref Z);
						mn09kqpMtQT.PointObj.GetCoordCartesian(Point2, ref X2, ref Y2, ref Z2);
						if (Z >= Z2)
						{
							x = X2;
							y = Y2;
							z = Z2;
						}
						else
						{
							x = X;
							y = Y;
							z = Z;
						}
					}
					catch
					{
					}
					double colWidth = 300.0;
					double colHeight = 300.0;
					try
					{
						string PropName = "";
						string SAuto = "";
						if (mn09kqpMtQT.FrameObj.GetSection(item2, ref PropName, ref SAuto) == 0)
						{
							string FileName = "";
							string MatProp = "";
							string Notes = "";
							string GUID = "";
							double T2 = 0.0;
							double T3 = 0.0;
							int Color = 0;
							if (mn09kqpMtQT.PropFrame.GetRectangle(PropName, ref FileName, ref MatProp, ref T2, ref T3, ref Color, ref Notes, ref GUID) != 0)
							{
								if (mn09kqpMtQT.PropFrame.GetCircle(PropName, ref FileName, ref MatProp, ref T2, ref Color, ref Notes, ref GUID) == 0)
								{
									colWidth = T2 * 1000.0;
									colHeight = T2 * 1000.0;
								}
							}
							else
							{
								colWidth = T3 * 1000.0;
								colHeight = T2 * 1000.0;
							}
						}
					}
					catch
					{
					}
					for (int i = 0; i < NumberResults; i++)
					{
						double num = ObjSta.Min();
						if (Math.Abs(ObjSta[i] - num) <= 0.001)
						{
							list.Add(new EtabsColumnReaction
							{
								Story = Story,
								Label = Label,
								UniqueName = item2,
								Combo = item,
								P = Math.Round(P[i], 2),
								V2 = Math.Round(V[i], 2),
								V3 = Math.Round(V2[i], 2),
								M2 = Math.Round(M[i], 3),
								M3 = Math.Round(M2[i], 3),
								X = x,
								Y = y,
								Z = z,
								ColWidth = colWidth,
								ColHeight = colHeight
							});
						}
					}
				}
				catch
				{
				}
			}
		}
		List<EtabsColumnReaction> list2 = new List<EtabsColumnReaction>();
		foreach (EtabsColumnReaction ELvDFDUHMv7 in list)
		{
			if (!list2.Any((EtabsColumnReaction dr) => dr.UniqueName == ELvDFDUHMv7.UniqueName && dr.Combo == ELvDFDUHMv7.Combo))
			{
				list2.Add(ELvDFDUHMv7);
			}
		}
		return list2;
	}

	public List<EtabsColumnReaction> x6j9kPBwWiL(List<string> list_0, List<string> list_1)
	{
		List<EtabsColumnReaction> list = new List<EtabsColumnReaction>();
		if (!IsConnected || list_0 == null || list_1 == null)
		{
			return list;
		}
		mn09kqpMtQT.SetPresentUnits(eUnits.kN_m_C);
		foreach (string item in list_0)
		{
			try
			{
				string Label = item;
				string Story = "";
				try
				{
					mn09kqpMtQT.FrameObj.GetLabelFromName(item, ref Label, ref Story);
				}
				catch
				{
				}
				string Point = "";
				string Point2 = "";
				mn09kqpMtQT.FrameObj.GetPoints(item, ref Point, ref Point2);
				double X = 0.0;
				double Y = 0.0;
				double Z = 0.0;
				double X2 = 0.0;
				double Y2 = 0.0;
				double Z2 = 0.0;
				mn09kqpMtQT.PointObj.GetCoordCartesian(Point, ref X, ref Y, ref Z);
				mn09kqpMtQT.PointObj.GetCoordCartesian(Point2, ref X2, ref Y2, ref Z2);
				string name;
				double x;
				double y;
				double z;
				if (Z >= Z2)
				{
					name = Point2;
					x = X2;
					y = Y2;
					z = Z2;
				}
				else
				{
					name = Point;
					x = X;
					y = Y;
					z = Z;
				}
				double colWidth = 300.0;
				double colHeight = 300.0;
				try
				{
					string PropName = "";
					string SAuto = "";
					if (mn09kqpMtQT.FrameObj.GetSection(item, ref PropName, ref SAuto) == 0)
					{
						string FileName = "";
						string MatProp = "";
						string Notes = "";
						string GUID = "";
						double T = 0.0;
						double T2 = 0.0;
						int Color = 0;
						if (mn09kqpMtQT.PropFrame.GetRectangle(PropName, ref FileName, ref MatProp, ref T, ref T2, ref Color, ref Notes, ref GUID) != 0)
						{
							if (mn09kqpMtQT.PropFrame.GetCircle(PropName, ref FileName, ref MatProp, ref T, ref Color, ref Notes, ref GUID) == 0)
							{
								colWidth = T * 1000.0;
								colHeight = T * 1000.0;
							}
						}
						else
						{
							colWidth = T2 * 1000.0;
							colHeight = T * 1000.0;
						}
					}
				}
				catch
				{
				}
				double Ang = 0.0;
				bool Advanced = false;
				try
				{
					mn09kqpMtQT.FrameObj.GetLocalAxes(item, ref Ang, ref Advanced);
				}
				catch
				{
				}
				foreach (string item2 in list_1)
				{
					mn09kqpMtQT.Results.Setup.DeselectAllCasesAndCombosForOutput();
					if (mn09kqpMtQT.Results.Setup.SetComboSelectedForOutput(item2) != 0)
					{
						continue;
					}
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
					if (mn09kqpMtQT.Results.JointReact(name, eItemTypeElm.ObjectElm, ref NumberResults, ref Obj, ref Elm, ref LoadCase, ref StepType, ref StepNum, ref F, ref F2, ref F3, ref M, ref M2, ref M3) == 0 && NumberResults != 0)
					{
						for (int i = 0; i < NumberResults; i++)
						{
							list.Add(new EtabsColumnReaction
							{
								Story = Story,
								Label = Label,
								UniqueName = item,
								Combo = item2,
								P = Math.Round(0.0 - F3[i], 2),
								V2 = Math.Round(F[i], 2),
								V3 = Math.Round(F2[i], 2),
								M2 = Math.Round(M2[i], 3),
								M3 = Math.Round(M[i], 3),
								X = x,
								Y = y,
								Z = z,
								ColWidth = colWidth,
								ColHeight = colHeight,
								Angle = Ang
							});
						}
					}
				}
			}
			catch
			{
			}
		}
		List<EtabsColumnReaction> list2 = new List<EtabsColumnReaction>();
		foreach (EtabsColumnReaction GD1DFvJS6um in list)
		{
			if (!list2.Any((EtabsColumnReaction dr) => dr.UniqueName == GD1DFvJS6um.UniqueName && dr.Combo == GD1DFvJS6um.Combo))
			{
				list2.Add(GD1DFvJS6um);
			}
		}
		return list2;
	}

	public List<dJ9hoeDFNRnbFPPutFTu> mnN9kRhEHqB()
	{
		List<dJ9hoeDFNRnbFPPutFTu> list = new List<dJ9hoeDFNRnbFPPutFTu>();
		if (IsConnected)
		{
			try
			{
				mn09kqpMtQT.SetPresentUnits(eUnits.kN_m_C);
				int NumberNames = 0;
				string[] MyName = null;
				if (mn09kqpMtQT.AreaObj.GetNameList(ref NumberNames, ref MyName) == 0 && MyName != null)
				{
					string[] array = MyName;
					foreach (string text in array)
					{
						int NumberPoints = 0;
						string[] Point = null;
						if (mn09kqpMtQT.AreaObj.GetPoints(text, ref NumberPoints, ref Point) != 0 || Point == null)
						{
							continue;
						}
						double num = double.MaxValue;
						double num2 = double.MinValue;
						List<(string, double, double, double)> list2 = new List<(string, double, double, double)>();
						string[] array2 = Point;
						foreach (string text2 in array2)
						{
							double X = 0.0;
							double Y = 0.0;
							double Z = 0.0;
							if (mn09kqpMtQT.PointObj.GetCoordCartesian(text2, ref X, ref Y, ref Z) == 0)
							{
								list2.Add((text2, X, Y, Z));
								if (!(Z >= num))
								{
									num = Z;
								}
								if (Z > num2)
								{
									num2 = Z;
								}
							}
						}
						if (!(num2 - num > 0.1) || list2.Count < 3)
						{
							continue;
						}
						double num3 = -1.0;
						(double, double) tuple = (list2[0].Item2, list2[0].Item3);
						(double, double) tuple2 = (list2[0].Item2, list2[0].Item3);
						for (int k = 0; k < list2.Count; k++)
						{
							for (int l = k + 1; l < list2.Count; l++)
							{
								double num4 = Math.Pow(list2[k].Item2 - list2[l].Item2, 2.0) + Math.Pow(list2[k].Item3 - list2[l].Item3, 2.0);
								if (!(num4 <= num3))
								{
									num3 = num4;
									tuple = (list2[k].Item2, list2[k].Item3);
									tuple2 = (list2[l].Item2, list2[l].Item3);
								}
							}
						}
						double num5 = Math.Sqrt(num3);
						bool flag = false;
						if (!(num5 <= 0.001))
						{
							foreach (var item in list2)
							{
								if (!(Math.Abs((tuple2.Item2 - tuple.Item2) * item.Item2 - (tuple2.Item1 - tuple.Item1) * item.Item3 + tuple2.Item1 * tuple.Item2 - tuple2.Item2 * tuple.Item1) / num5 <= 0.4))
								{
									flag = true;
									break;
								}
							}
						}
						if (flag)
						{
							continue;
						}
						bool flag2 = false;
						foreach (var item2 in list2)
						{
							if (Math.Abs(item2.Item4 - num) < 0.05)
							{
								bool[] Value = null;
								string SpringProp = "";
								if ((mn09kqpMtQT.PointObj.GetRestraint(item2.Item1, ref Value) == 0 && Value != null && Value[2]) | (mn09kqpMtQT.PointObj.GetSpringAssignment(item2.Item1, ref SpringProp) == 0 && !string.IsNullOrEmpty(SpringProp)))
								{
									flag2 = true;
									break;
								}
							}
						}
						if (!flag2)
						{
							continue;
						}
						double thickness = 300.0;
						string PropName = "";
						if (mn09kqpMtQT.AreaObj.GetProperty(text, ref PropName) == 0)
						{
							eWallPropType WallPropType = (eWallPropType)0;
							eShellType ShellType = (eShellType)0;
							int color = 0;
							double Thickness = 0.0;
							string notes = "";
							string GUID = "";
							string MatProp = "";
							try
							{
								if (mn09kqpMtQT.PropArea.GetWall(PropName, ref WallPropType, ref ShellType, ref MatProp, ref Thickness, ref color, ref notes, ref GUID) == 0)
								{
									thickness = Thickness * 1000.0;
								}
							}
							catch
							{
							}
						}
						list.Add(new dJ9hoeDFNRnbFPPutFTu
						{
							AreaName = text,
							X1 = tuple.Item1,
							Y1 = tuple.Item2,
							X2 = tuple2.Item1,
							Y2 = tuple2.Item2,
							Thickness = thickness
						});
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

	public List<EtabsColumnReaction> yCv9kJgMPJ7(List<string> list_0, List<string> list_1)
	{
		List<EtabsColumnReaction> list = new List<EtabsColumnReaction>();
		if (!IsConnected || list_0 == null || list_0.Count == 0 || list_1 == null || list_1.Count == 0)
		{
			return list;
		}
		mn09kqpMtQT.SetPresentUnits(eUnits.kN_m_C);
		mn09kqpMtQT.Results.Setup.DeselectAllCasesAndCombosForOutput();
		foreach (string item in list_1)
		{
			mn09kqpMtQT.Results.Setup.SetComboSelectedForOutput(item);
		}
		foreach (string item2 in list_0)
		{
			try
			{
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
				if (mn09kqpMtQT.Results.JointReact(item2, eItemTypeElm.ObjectElm, ref NumberResults, ref Obj, ref Elm, ref LoadCase, ref StepType, ref StepNum, ref F, ref F2, ref F3, ref M, ref M2, ref M3) != 0 || NumberResults <= 0)
				{
					continue;
				}
				double X = 0.0;
				double Y = 0.0;
				double Z = 0.0;
				mn09kqpMtQT.PointObj.GetCoordCartesian(item2, ref X, ref Y, ref Z);
				for (int i = 0; i < NumberResults; i++)
				{
					string text = LoadCase[i];
					if (list_1.Contains(text, StringComparer.OrdinalIgnoreCase))
					{
						list.Add(new EtabsColumnReaction
						{
							Story = "Base",
							Label = item2,
							UniqueName = item2,
							Combo = text,
							P = Math.Round(0.0 - F3[i], 2),
							V2 = Math.Round(F[i], 2),
							V3 = Math.Round(F2[i], 2),
							M2 = Math.Round(M2[i], 3),
							M3 = Math.Round(M[i], 3),
							X = X,
							Y = Y,
							Z = Z,
							ColWidth = 300.0,
							ColHeight = 300.0
						});
					}
				}
			}
			catch
			{
			}
		}
		List<EtabsColumnReaction> list2 = new List<EtabsColumnReaction>();
		foreach (EtabsColumnReaction PI8DFG3Tta5 in list)
		{
			if (!list2.Any((EtabsColumnReaction dr) => dr.UniqueName == PI8DFG3Tta5.UniqueName && dr.Combo == PI8DFG3Tta5.Combo))
			{
				list2.Add(PI8DFG3Tta5);
			}
		}
		return list2;
	}

	public bool RNY9kDdNLOT()
	{
		if (!IsConnected)
		{
			return false;
		}
		try
		{
			return mn09kqpMtQT.SetModelIsLocked(Lockit: false) == 0;
		}
		catch
		{
			return false;
		}
	}

	public List<string> joS9kbcLbd8()
	{
		List<string> list = new List<string>();
		if (IsConnected)
		{
			try
			{
				int NumberNames = 0;
				string[] MyName = null;
				if (mn09kqpMtQT.PropArea.GetNameList(ref NumberNames, ref MyName) == 0 && MyName != null)
				{
					list.AddRange(MyName);
				}
			}
			catch
			{
			}
			return list;
		}
		return list;
	}

	public List<string> IJP9kvWhhIu()
	{
		List<string> list = new List<string>();
		if (IsConnected)
		{
			try
			{
				int NumberNames = 0;
				string[] MyName = null;
				if (mn09kqpMtQT.PropMaterial.GetNameList(ref NumberNames, ref MyName, eMatType.Concrete) == 0 && MyName != null)
				{
					list.AddRange(MyName);
				}
			}
			catch
			{
			}
			return list;
		}
		return list;
	}

	public string Lgn9kBS0eaP(string string_1, double double_0, string string_2)
	{
		if (!IsConnected || string.IsNullOrEmpty(string_1) || string.IsNullOrEmpty(string_2))
		{
			return string.Empty;
		}
		try
		{
			mn09kqpMtQT.SetPresentUnits(eUnits.kN_m_C);
			return (mn09kqpMtQT.PropArea.SetSlab(string_1, eSlabType.Drop, eShellType.ShellThick, string_2, double_0) == 0) ? string_1 : string.Empty;
		}
		catch
		{
			return string.Empty;
		}
	}

	public string rNT9kG4Fn0c(double double_0, double double_1, double double_2, double double_3, double double_4, string string_1 = "")
	{
		if (!IsConnected)
		{
			return string.Empty;
		}
		try
		{
			mn09kqpMtQT.SetPresentUnits(eUnits.kN_m_C);
			double[] X = new double[4]
			{
				double_0 - double_3 / 2.0,
				double_0 + double_3 / 2.0,
				double_0 + double_3 / 2.0,
				double_0 - double_3 / 2.0
			};
			double[] Y = new double[4]
			{
				double_1 - double_4 / 2.0,
				double_1 - double_4 / 2.0,
				double_1 + double_4 / 2.0,
				double_1 + double_4 / 2.0
			};
			double[] Z = new double[4] { double_2, double_2, double_2, double_2 };
			string Name = "";
			mn09kqpMtQT.AreaObj.AddByCoord(4, ref X, ref Y, ref Z, ref Name);
			if (!string.IsNullOrEmpty(string_1) && !string.IsNullOrEmpty(Name))
			{
				mn09kqpMtQT.AreaObj.SetProperty(Name, string_1);
			}
			return Name;
		}
		catch
		{
			return string.Empty;
		}
	}

	public string oXc9kh5g8LG(double double_0, double double_1, double double_2, List<(double, double)> list_0, string string_1 = "")
	{
		if (!IsConnected || list_0 == null || list_0.Count < 3)
		{
			return string.Empty;
		}
		mn09kqpMtQT.SetPresentUnits(eUnits.kN_m_C);
		try
		{
			int count = list_0.Count;
			double[] X = new double[count];
			double[] Y = new double[count];
			double[] Z = new double[count];
			for (int i = 0; i < count; i++)
			{
				X[i] = double_0 + list_0[i].Item1;
				Y[i] = double_1 + list_0[i].Item2;
				Z[i] = double_2;
			}
			string Name = "";
			mn09kqpMtQT.AreaObj.AddByCoord(count, ref X, ref Y, ref Z, ref Name);
			if (!string.IsNullOrEmpty(string_1) && !string.IsNullOrEmpty(Name))
			{
				mn09kqpMtQT.AreaObj.SetProperty(Name, string_1);
			}
			return Name;
		}
		catch
		{
			return string.Empty;
		}
	}

	public string H159kwV4PLE(double double_0, double double_1, double double_2, double double_3)
	{
		if (!IsConnected)
		{
			return string.Empty;
		}
		try
		{
			string Name = "";
			mn09kqpMtQT.PointObj.AddCartesian(double_0, double_1, double_2, ref Name);
			double[] K = new double[6] { 1000.0, 1000.0, double_3, 0.0, 0.0, 0.0 };
			mn09kqpMtQT.PointObj.SetSpring(Name, ref K);
			return Name;
		}
		catch
		{
			return string.Empty;
		}
	}

	public List<string> D7W9kQIAM2n()
	{
		List<string> list = new List<string>();
		if (IsConnected)
		{
			try
			{
				int NumberNames = 0;
				string[] MyName = null;
				if (mn09kqpMtQT.PropPointSpring.GetNameList(ref NumberNames, ref MyName) == 0 && MyName != null)
				{
					list.AddRange(MyName);
				}
			}
			catch
			{
			}
			return list;
		}
		return list;
	}

	public (int, double[]) vFU9k6B3em4(string string_1)
	{
		if (!IsConnected || string.IsNullOrEmpty(string_1))
		{
			return (1, new double[6]);
		}
		try
		{
			int SpringOption = 0;
			double[] k = null;
			string CSys = "";
			string SoilProfile = "";
			string Footing = "";
			string notes = "";
			string iGUID = "";
			int color = 0;
			double Period = 0.0;
			if (mn09kqpMtQT.PropPointSpring.GetPointSpringProp(string_1, ref SpringOption, ref k, ref CSys, ref SoilProfile, ref Footing, ref Period, ref color, ref notes, ref iGUID) == 0 && k != null)
			{
				return (SpringOption, k);
			}
		}
		catch
		{
		}
		return (1, new double[6]);
	}

	public string fZp9kr7l6aU(double double_0, double double_1, double double_2, string string_1)
	{
		if (!IsConnected || string.IsNullOrEmpty(string_1))
		{
			return string.Empty;
		}
		mn09kqpMtQT.SetPresentUnits(eUnits.kN_m_C);
		try
		{
			string Name = "";
			mn09kqpMtQT.PointObj.AddCartesian(double_0, double_1, double_2, ref Name);
			mn09kqpMtQT.PointObj.SetSpringAssignment(Name, string_1);
			return Name;
		}
		catch
		{
			return string.Empty;
		}
	}

	public bool RunAnalysis()
	{
		if (IsConnected)
		{
			try
			{
				return mn09kqpMtQT.Analyze.RunAnalysis() == 0;
			}
			catch
			{
				return false;
			}
		}
		return false;
	}

	public string r3g9kXcJdwQ(double double_0, double double_1, double double_2, double double_3, double double_4, string string_1 = "")
	{
		if (!IsConnected)
		{
			return string.Empty;
		}
		mn09kqpMtQT.SetPresentUnits(eUnits.kN_m_C);
		try
		{
			string Name = "";
			mn09kqpMtQT.FrameObj.AddByCoord(double_0, double_1, double_4, double_2, double_3, double_4, ref Name, "");
			if (!string.IsNullOrEmpty(string_1))
			{
				mn09kqpMtQT.FrameObj.SetSection(Name, string_1);
			}
			return Name;
		}
		catch
		{
			return string.Empty;
		}
	}

	public List<string> S459k01Mu2e()
	{
		List<string> list = new List<string>();
		if (IsConnected)
		{
			try
			{
				int NumberNames = 0;
				string[] MyName = null;
				if (mn09kqpMtQT.PropFrame.GetNameList(ref NumberNames, ref MyName) == 0 && MyName != null)
				{
					list.AddRange(MyName);
				}
			}
			catch
			{
			}
			return list;
		}
		return list;
	}

	public string CK29k2PyrYg(string string_1, double double_0, double double_1, string string_2)
	{
		if (!IsConnected || string.IsNullOrEmpty(string_1) || string.IsNullOrEmpty(string_2))
		{
			return string.Empty;
		}
		mn09kqpMtQT.SetPresentUnits(eUnits.kN_m_C);
		try
		{
			int num = mn09kqpMtQT.PropFrame.SetRectangle(string_1, string_2, double_0, double_1);
			string text = "Rebar_Foundation";
			mn09kqpMtQT.PropMaterial.SetMaterial(text, eMatType.Rebar);
			mn09kqpMtQT.PropFrame.SetRebarBeam(string_1, text, text, 0.05, 0.05, 0.0, 0.0, 0.0, 0.0);
			return (num != 0) ? string.Empty : string_1;
		}
		catch
		{
			return string.Empty;
		}
	}

	public List<string> rh69kfNf8gs()
	{
		List<string> list = new List<string>();
		if (IsConnected)
		{
			try
			{
				int NumberNames = 0;
				string[] MyName = null;
				if (mn09kqpMtQT.PointObj.GetNameList(ref NumberNames, ref MyName) == 0 && MyName != null)
				{
					string[] array = MyName;
					foreach (string text in array)
					{
						string SpringProp = "";
						if (mn09kqpMtQT.PointObj.GetSpringAssignment(text, ref SpringProp) != 0 || string.IsNullOrEmpty(SpringProp))
						{
							bool[] Value = new bool[6];
							if (mn09kqpMtQT.PointObj.GetRestraint(text, ref Value) == 0 && Value != null && Value.Length >= 3 && Value[2])
							{
								list.Add(text);
							}
						}
						else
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

	public List<string> zBe9kIXKPJa()
	{
		List<string> list = new List<string>();
		if (IsConnected)
		{
			try
			{
				int NumberNames = 0;
				string[] MyName = null;
				if (mn09kqpMtQT.FrameObj.GetNameList(ref NumberNames, ref MyName) == 0 && NumberNames > 0)
				{
					List<(string, double)> list2 = new List<(string, double)>();
					for (int i = 0; i < NumberNames; i++)
					{
						string text = MyName[i];
						string Label = "";
						string Story = "";
						if (mn09kqpMtQT.FrameObj.GetLabelFromName(text, ref Label, ref Story) == 0 && !string.IsNullOrEmpty(Label) && Label.IndexOf("C", StringComparison.OrdinalIgnoreCase) >= 0)
						{
							string Point = "";
							string Point2 = "";
							mn09kqpMtQT.FrameObj.GetPoints(text, ref Point, ref Point2);
							double X = 0.0;
							double Y = 0.0;
							double Z = 0.0;
							double X2 = 0.0;
							double Y2 = 0.0;
							double Z2 = 0.0;
							mn09kqpMtQT.PointObj.GetCoordCartesian(Point, ref X, ref Y, ref Z);
							mn09kqpMtQT.PointObj.GetCoordCartesian(Point2, ref X2, ref Y2, ref Z2);
							double item = Math.Min(Z, Z2);
							list2.Add((text, item));
						}
					}
					if (list2.Count > 0)
					{
						double PqwDFwX3QKc = list2.Min(((string Name, double Z) c) => c.Z);
						list = list2.Where(((string Name, double Z) c) => Math.Abs(c.Z - PqwDFwX3QKc) < 0.1).Select(((string Name, double Z) c) => c.Name).ToList();
					}
				}
			}
			catch
			{
			}
			return list.Distinct().ToList();
		}
		return list;
	}

	public List<string> zIi9kylrKjk()
	{
		List<string> list = new List<string>();
		if (IsConnected)
		{
			try
			{
				int NumberNames = 0;
				string[] MyName = null;
				if (mn09kqpMtQT.AreaObj.GetNameList(ref NumberNames, ref MyName) == 0 && MyName != null)
				{
					string[] array = MyName;
					foreach (string name in array)
					{
						int NumberPoints = 0;
						string[] Point = null;
						if (mn09kqpMtQT.AreaObj.GetPoints(name, ref NumberPoints, ref Point) != 0 || Point == null)
						{
							continue;
						}
						double num = double.MaxValue;
						double num2 = double.MinValue;
						List<(string, double, double, double)> list2 = new List<(string, double, double, double)>();
						string[] array2 = Point;
						foreach (string text in array2)
						{
							double X = 0.0;
							double Y = 0.0;
							double Z = 0.0;
							if (mn09kqpMtQT.PointObj.GetCoordCartesian(text, ref X, ref Y, ref Z) == 0)
							{
								list2.Add((text, X, Y, Z));
								if (!(Z >= num))
								{
									num = Z;
								}
								if (Z > num2)
								{
									num2 = Z;
								}
							}
						}
						if (!(num2 - num > 0.1) || list2.Count < 3)
						{
							continue;
						}
						double num3 = -1.0;
						(double, double) tuple = (list2[0].Item2, list2[0].Item3);
						(double, double) tuple2 = (list2[0].Item2, list2[0].Item3);
						for (int k = 0; k < list2.Count; k++)
						{
							for (int l = k + 1; l < list2.Count; l++)
							{
								double num4 = Math.Pow(list2[k].Item2 - list2[l].Item2, 2.0) + Math.Pow(list2[k].Item3 - list2[l].Item3, 2.0);
								if (!(num4 <= num3))
								{
									num3 = num4;
									tuple = (list2[k].Item2, list2[k].Item3);
									tuple2 = (list2[l].Item2, list2[l].Item3);
								}
							}
						}
						double num5 = Math.Sqrt(num3);
						bool flag = false;
						if (!(num5 <= 0.001))
						{
							foreach (var item in list2)
							{
								if (!(Math.Abs((tuple2.Item2 - tuple.Item2) * item.Item2 - (tuple2.Item1 - tuple.Item1) * item.Item3 + tuple2.Item1 * tuple.Item2 - tuple2.Item2 * tuple.Item1) / num5 <= 0.4))
								{
									flag = true;
									break;
								}
							}
						}
						if (flag)
						{
							continue;
						}
						bool flag2 = false;
						foreach (var item2 in list2)
						{
							if (Math.Abs(item2.Item4 - num) < 0.05)
							{
								bool[] Value = null;
								string SpringProp = "";
								if ((mn09kqpMtQT.PointObj.GetRestraint(item2.Item1, ref Value) == 0 && Value != null && Value[2]) | (mn09kqpMtQT.PointObj.GetSpringAssignment(item2.Item1, ref SpringProp) == 0 && !string.IsNullOrEmpty(SpringProp)))
								{
									flag2 = true;
									break;
								}
							}
						}
						if (!flag2)
						{
							continue;
						}
						foreach (var item3 in list2)
						{
							if (Math.Abs(item3.Item4 - num) < 0.05)
							{
								list.Add(item3.Item1);
							}
						}
					}
				}
			}
			catch
			{
			}
			return list.Distinct().ToList();
		}
		return list;
	}

	public List<List<(double, double)>> HWY9kSblNHG(string string_1)
	{
		List<List<(double, double)>> list = new List<List<(double, double)>>();
		if (!IsConnected || string.IsNullOrEmpty(string_1))
		{
			return list;
		}
		try
		{
			int NumberNames = 0;
			string[] MyName = null;
			if (mn09kqpMtQT.AreaObj.GetNameListOnStory(string_1, ref NumberNames, ref MyName) == 0 && MyName != null)
			{
				string[] array = MyName;
				foreach (string name in array)
				{
					int NumberPoints = 0;
					string[] Point = null;
					if (mn09kqpMtQT.AreaObj.GetPoints(name, ref NumberPoints, ref Point) != 0 || Point == null)
					{
						continue;
					}
					List<(double, double)> list2 = new List<(double, double)>();
					string[] array2 = Point;
					foreach (string name2 in array2)
					{
						double X = 0.0;
						double Y = 0.0;
						double Z = 0.0;
						if (mn09kqpMtQT.PointObj.GetCoordCartesian(name2, ref X, ref Y, ref Z) == 0)
						{
							list2.Add((X, Y));
						}
					}
					if (list2.Count >= 3)
					{
						list.Add(list2);
					}
				}
			}
		}
		catch
		{
		}
		return list;
	}

	public (List<(double, double, double, double)>, List<(double, double)>) xbo9kWdjSQG(string string_1)
	{
		List<(double, double, double, double)> list = new List<(double, double, double, double)>();
		List<(double, double)> list2 = new List<(double, double)>();
		if (!IsConnected || string.IsNullOrEmpty(string_1))
		{
			return (list, list2);
		}
		try
		{
			int NumberNames = 0;
			string[] MyName = null;
			if (mn09kqpMtQT.FrameObj.GetNameListOnStory(string_1, ref NumberNames, ref MyName) == 0 && MyName != null)
			{
				string[] array = MyName;
				foreach (string name in array)
				{
					string Point = "";
					string Point2 = "";
					if (mn09kqpMtQT.FrameObj.GetPoints(name, ref Point, ref Point2) == 0)
					{
						double X = 0.0;
						double Y = 0.0;
						double Z = 0.0;
						double X2 = 0.0;
						double Y2 = 0.0;
						double Z2 = 0.0;
						mn09kqpMtQT.PointObj.GetCoordCartesian(Point, ref X, ref Y, ref Z);
						mn09kqpMtQT.PointObj.GetCoordCartesian(Point2, ref X2, ref Y2, ref Z2);
						if (Math.Abs(X - X2) >= 0.001 || !(Math.Abs(Y - Y2) < 0.001) || !(Math.Abs(Z - Z2) > 0.001))
						{
							list.Add((X, Y, X2, Y2));
						}
						else
						{
							list2.Add((X, Y));
						}
					}
				}
			}
		}
		catch
		{
		}
		return (list, list2);
	}

	public List<PileFootingPointResult> zBW9k8ZJl7e(List<string> list_0, List<string> list_1)
	{
		List<PileFootingPointResult> list = new List<PileFootingPointResult>();
		if (!IsConnected || list_0 == null || list_0.Count == 0 || list_1 == null || list_1.Count == 0)
		{
			return list;
		}
		mn09kqpMtQT.SetPresentUnits(eUnits.kN_m_C);
		foreach (string item in list_0)
		{
			double X = 0.0;
			double Y = 0.0;
			double Z = 0.0;
			mn09kqpMtQT.PointObj.GetCoordCartesian(item, ref X, ref Y, ref Z);
			double colWidth = 300.0;
			double colHeight = 300.0;
			try
			{
				int NumberItems = 0;
				int[] ObjectType = null;
				string[] ObjectName = null;
				int[] PointNumber = null;
				if (mn09kqpMtQT.PointObj.GetConnectivity(item, ref NumberItems, ref ObjectType, ref ObjectName, ref PointNumber) == 0)
				{
					for (int i = 0; i < NumberItems; i++)
					{
						if (ObjectType[i] != 2)
						{
							continue;
						}
						string name = ObjectName[i];
						string Point = "";
						string Point2 = "";
						if (mn09kqpMtQT.FrameObj.GetPoints(name, ref Point, ref Point2) != 0)
						{
							continue;
						}
						double X2 = 0.0;
						double Y2 = 0.0;
						double Z2 = 0.0;
						double X3 = 0.0;
						double Y3 = 0.0;
						double Z3 = 0.0;
						mn09kqpMtQT.PointObj.GetCoordCartesian(Point, ref X2, ref Y2, ref Z2);
						mn09kqpMtQT.PointObj.GetCoordCartesian(Point2, ref X3, ref Y3, ref Z3);
						if (!(Math.Abs(Z2 - Z3) > 0.001))
						{
							continue;
						}
						string PropName = "";
						string SAuto = "";
						if (mn09kqpMtQT.FrameObj.GetSection(name, ref PropName, ref SAuto) == 0)
						{
							string FileName = "";
							string MatProp = "";
							string Notes = "";
							string GUID = "";
							double T = 0.0;
							double T2 = 0.0;
							int Color = 0;
							if (mn09kqpMtQT.PropFrame.GetRectangle(PropName, ref FileName, ref MatProp, ref T, ref T2, ref Color, ref Notes, ref GUID) == 0)
							{
								colWidth = T2 * 1000.0;
								colHeight = T * 1000.0;
								break;
							}
							if (mn09kqpMtQT.PropFrame.GetCircle(PropName, ref FileName, ref MatProp, ref T, ref Color, ref Notes, ref GUID) == 0)
							{
								colWidth = T * 1000.0;
								colHeight = T * 1000.0;
								break;
							}
						}
					}
				}
			}
			catch
			{
			}
			PileFootingPointResult pileFootingPointResult = new PileFootingPointResult
			{
				PointName = item,
				X = X,
				Y = Y,
				Z = Z,
				ColWidth = colWidth,
				ColHeight = colHeight,
				NdMax = double.MinValue,
				NdMin = double.MaxValue,
				QMax = double.MinValue
			};
			foreach (string item2 in list_1)
			{
				mn09kqpMtQT.Results.Setup.DeselectAllCasesAndCombosForOutput();
				if (mn09kqpMtQT.Results.Setup.SetComboSelectedForOutput(item2) != 0)
				{
					continue;
				}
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
				if (mn09kqpMtQT.Results.JointReact(item, eItemTypeElm.ObjectElm, ref NumberResults, ref Obj, ref Elm, ref LoadCase, ref StepType, ref StepNum, ref F, ref F2, ref F3, ref M, ref M2, ref M3) != 0 || NumberResults <= 0)
				{
					continue;
				}
				for (int j = 0; j < NumberResults; j++)
				{
					double num = Math.Round(F3[j], 2);
					if (!(num <= pileFootingPointResult.NdMax))
					{
						pileFootingPointResult.NdMax = num;
						pileFootingPointResult.NdMaxCombo = LoadCase[j];
					}
					if (!(num >= pileFootingPointResult.NdMin))
					{
						pileFootingPointResult.NdMin = num;
						pileFootingPointResult.NdMinCombo = LoadCase[j];
					}
					double num2 = Math.Round(Math.Sqrt(F[j] * F[j] + F2[j] * F2[j]), 2);
					if (!(num2 <= pileFootingPointResult.QMax))
					{
						pileFootingPointResult.QMax = num2;
						pileFootingPointResult.QMaxCombo = LoadCase[j];
					}
				}
			}
			if (pileFootingPointResult.NdMax == double.MinValue)
			{
				pileFootingPointResult.NdMax = 0.0;
			}
			if (pileFootingPointResult.NdMin == double.MaxValue)
			{
				pileFootingPointResult.NdMin = 0.0;
			}
			if (pileFootingPointResult.QMax == double.MinValue)
			{
				pileFootingPointResult.QMax = 0.0;
			}
			list.Add(pileFootingPointResult);
		}
		return list;
	}

	public void yM89k51EYg2(out List<dynamic> gridX, out List<dynamic> gridY)
	{
		gridX = new List<object>();
		gridY = new List<object>();
		if (mn09kqpMtQT == null)
		{
			return;
		}
		try
		{
			EtabsDataReader etabsDataReader2 = new EtabsDataReader();
			etabsDataReader2.IfL9hlmCh7P(mn09kqpMtQT);
			(List<double>, List<string>, List<double>, List<string>) tuple = etabsDataReader2.bhO9hmlEqu9();
			for (int i = 0; i < tuple.Item1.Count; i++)
			{
				gridX.Add(new AutoCadGridLineDto
				{
					Name = tuple.Item2[i],
					Value = tuple.Item1[i]
				});
			}
			for (int j = 0; j < tuple.Item3.Count; j++)
			{
				gridY.Add(new AutoCadGridLineDto
				{
					Name = tuple.Item4[j],
					Value = tuple.Item3[j]
				});
			}
		}
		catch (Exception ex)
		{
			Trace.WriteLine("GetGridData error: " + ex.Message);
		}
	}

	public void SGK9kurcgFB(string string_1, out List<dynamic> columns, out List<dynamic> beams, out List<dynamic> slabs)
	{
		columns = new List<object>();
		beams = new List<object>();
		slabs = new List<object>();
		if (mn09kqpMtQT == null || string.IsNullOrEmpty(string_1))
		{
			return;
		}
		try
		{
			EtabsDataReader etabsDataReader2 = new EtabsDataReader();
			etabsDataReader2.IfL9hlmCh7P(mn09kqpMtQT);
			(List<EtabsBeamGeometry>, List<EtabsColumnGeometry>, List<EtabsSlabGeometry>) tuple = etabsDataReader2.lk79h6XaXSf();
			foreach (EtabsColumnGeometry item in tuple.Item2)
			{
				if (item.Story == string_1)
				{
					columns.Add(new FoundationColumnItem
					{
						Name = (string.IsNullOrEmpty(item.Label) ? item.Name : item.Label),
						X = item.CenterX,
						Y = item.CenterY,
						Width = item.Width,
						Height = item.Depth,
						Angle = item.Rotation
					});
				}
			}
			foreach (EtabsBeamGeometry item2 in tuple.Item1)
			{
				if (item2.Story == string_1)
				{
					beams.Add(item2);
				}
			}
			foreach (EtabsSlabGeometry item3 in tuple.Item3)
			{
				if (item3.Story == string_1)
				{
					slabs.Add(item3);
				}
			}
		}
		catch (Exception ex)
		{
			Trace.WriteLine("GetStoryGeometry error: " + ex.Message);
		}
	}

	public List<string> nPC9k11ycYQ()
	{
		List<string> list = new List<string>();
		if (IsConnected)
		{
			try
			{
				mn09kqpMtQT.SetPresentUnits(eUnits.kN_m_C);
				int NumberItems = 0;
				int[] ObjectType = null;
				string[] ObjectName = null;
				if (mn09kqpMtQT.SelectObj.GetSelected(ref NumberItems, ref ObjectType, ref ObjectName) == 0 && NumberItems > 0)
				{
					for (int i = 0; i < NumberItems; i++)
					{
						if (ObjectType[i] == 5)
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

	public List<string> zZC9k7BMYCs(List<string> list_0)
	{
		List<string> list = new List<string>();
		if (!IsConnected || list_0 == null || list_0.Count == 0)
		{
			return list;
		}
		try
		{
			foreach (string item in list_0)
			{
				int NumberPoints = 0;
				string[] Point = null;
				if (mn09kqpMtQT.AreaObj.GetPoints(item, ref NumberPoints, ref Point) != 0 || Point == null)
				{
					continue;
				}
				double num = double.MaxValue;
				List<(string, double)> list2 = new List<(string, double)>();
				string[] array = Point;
				foreach (string text in array)
				{
					double X = 0.0;
					double Y = 0.0;
					double Z = 0.0;
					if (mn09kqpMtQT.PointObj.GetCoordCartesian(text, ref X, ref Y, ref Z) == 0)
					{
						list2.Add((text, Z));
						if (Z < num)
						{
							num = Z;
						}
					}
				}
				foreach (var item2 in list2)
				{
					if (Math.Abs(item2.Item2 - num) < 0.05)
					{
						list.Add(item2.Item1);
					}
				}
			}
		}
		catch
		{
		}
		return list.Distinct().ToList();
	}

	internal static bool vY2sJf6HyUTqMDqbfFeN()
	{
		return H48kZt6HII2BO0Mp0djn == null;
	}
}
