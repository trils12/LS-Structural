using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSiAPIv1;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.Tinhmongcoc;

public class CsiApiConnector : IDisposable
{
	private cOAPI M529kiVA7Y6;

	[CompilerGenerated]
	private cSapModel D5n9ke0BRFC;

	internal static object kRoEmt6H0KhhYSmZvwHE;

	public cSapModel Model
	{
		[CompilerGenerated]
		get
		{
			return D5n9ke0BRFC;
		}
		[CompilerGenerated]
		private set
		{
			D5n9ke0BRFC = value;
		}
	}

	public static List<CsiProcessInfo> E3s9ogCjemj()
	{
		List<CsiProcessInfo> list = new List<CsiProcessInfo>();
		try
		{
			Process[] processesByName = Process.GetProcessesByName("ETABS");
			foreach (Process process in processesByName)
			{
				try
				{
					string text = process.MainWindowTitle;
					if (string.IsNullOrWhiteSpace(text))
					{
						text = "ETABS";
					}
					list.Add(new CsiProcessInfo
					{
						TargetType = CsiSoftwareTarget.Etabs,
						Pid = process.Id,
						Title = text
					});
				}
				catch
				{
				}
			}
			processesByName = Process.GetProcessesByName("SAFE");
			foreach (Process process2 in processesByName)
			{
				try
				{
					string text2 = process2.MainWindowTitle;
					if (string.IsNullOrWhiteSpace(text2))
					{
						text2 = "SAFE";
					}
					list.Add(new CsiProcessInfo
					{
						TargetType = CsiSoftwareTarget.Safe,
						Pid = process2.Id,
						Title = text2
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

	public bool i1s9oaihkBY(CsiSoftwareTarget csiSoftwareTarget_0, int? nullable_0, out string string_0)
	{
		string_0 = string.Empty;
		try
		{
			CsiApiAssemblyResolver.Dq7MaVQPbYH();
			object obj = null;
			string text = ((csiSoftwareTarget_0 != CsiSoftwareTarget.Etabs) ? "CSI.SAFE.API.ETABSObject" : "CSI.ETABS.API.ETABSObject");
			if (nullable_0.HasValue)
			{
				try
				{
					Helper obj2 = new Helper();
					MethodInfo method = typeof(Helper).GetMethod("GetObjectProcess", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
					if (method != null)
					{
						obj = method.Invoke(obj2, new object[2] { text, nullable_0.Value });
					}
				}
				catch
				{
				}
			}
			if (obj == null)
			{
				obj = GetActiveObject(text);
			}
			if (obj != null)
			{
				M529kiVA7Y6 = (cOAPI)obj;
				Model = M529kiVA7Y6.SapModel;
				return true;
			}
			string_0 = $"Không thể kết nối đến {csiSoftwareTarget_0}.";
			return false;
		}
		catch (Exception ex)
		{
			string_0 = "Lỗi COM: " + ex.Message;
			return false;
		}
	}

	[DllImport("oleaut32.dll", PreserveSig = false)]
	private static extern void GetActiveObject(ref Guid rclsid, nint pvReserved, [MarshalAs(UnmanagedType.IUnknown)] out object ppunk);

	[DllImport("ole32.dll", EntryPoint = "CLSIDFromProgID", PreserveSig = false)]
	private static extern void vKp9oKMLy0b([MarshalAs(UnmanagedType.LPWStr)] string string_0, out Guid guid_0);

	public static object GetActiveObject(string progId)
	{
		try
		{
			vKp9oKMLy0b(progId, out var guid_);
			GetActiveObject(ref guid_, IntPtr.Zero, out var ppunk);
			return ppunk;
		}
		catch
		{
			return null;
		}
	}

	public void Dispose()
	{
		Model = null;
		M529kiVA7Y6 = null;
	}

	public bool P6h9oEZdLH8()
	{
		if (Model != null)
		{
			try
			{
				return Model.SetModelIsLocked(Lockit: false) == 0;
			}
			catch
			{
				return false;
			}
		}
		return false;
	}

	public string Php9o4E5rhr(string string_0, double double_0, string string_1)
	{
		if (Model == null || string.IsNullOrEmpty(string_0) || string.IsNullOrEmpty(string_1))
		{
			return string.Empty;
		}
		try
		{
			Model.SetPresentUnits(eUnits.kN_m_C);
			return (Model.PropArea.SetSlab(string_0, eSlabType.Slab, eShellType.ShellThick, string_1, double_0) == 0) ? string_0 : string.Empty;
		}
		catch
		{
			return string.Empty;
		}
	}

	public string cdF9ooClZOe(double double_0, double double_1, double double_2, List<(double, double)> list_0, string string_0 = "")
	{
		if (Model == null || list_0 == null || list_0.Count < 3)
		{
			return string.Empty;
		}
		Model.SetPresentUnits(eUnits.kN_m_C);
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
			Model.AreaObj.AddByCoord(count, ref X, ref Y, ref Z, ref Name);
			if (!string.IsNullOrEmpty(string_0) && !string.IsNullOrEmpty(Name))
			{
				Model.AreaObj.SetProperty(Name, string_0);
			}
			return Name;
		}
		catch
		{
			return string.Empty;
		}
	}

	public string B9x9ok1uL75(double double_0, double double_1, double double_2, string string_0)
	{
		if (Model == null || string.IsNullOrEmpty(string_0))
		{
			return string.Empty;
		}
		Model.SetPresentUnits(eUnits.kN_m_C);
		try
		{
			string Name = "";
			Model.PointObj.AddCartesian(double_0, double_1, double_2, ref Name);
			Model.PointObj.SetSpringAssignment(Name, string_0);
			return Name;
		}
		catch
		{
			return string.Empty;
		}
	}

	public string SoH9oACKG0r(double double_0, double double_1, double double_2, double double_3, double double_4, string string_0 = "")
	{
		if (Model != null)
		{
			Model.SetPresentUnits(eUnits.kN_m_C);
			try
			{
				double num = double_0 - double_3 / 2.0;
				double num2 = double_0 + double_3 / 2.0;
				double num3 = double_1 - double_4 / 2.0;
				double num4 = double_1 + double_4 / 2.0;
				double[] X = new double[4] { num, num2, num2, num };
				double[] Y = new double[4] { num3, num3, num4, num4 };
				double[] Z = new double[4] { double_2, double_2, double_2, double_2 };
				string Name = "";
				Model.AreaObj.AddByCoord(4, ref X, ref Y, ref Z, ref Name);
				if (!string.IsNullOrEmpty(string_0) && !string.IsNullOrEmpty(Name))
				{
					Model.AreaObj.SetProperty(Name, string_0);
				}
				return Name;
			}
			catch
			{
				return string.Empty;
			}
		}
		return string.Empty;
	}

	public string Knj9oFYNRpD(double double_0, double double_1, double double_2, double double_3, double double_4, string string_0)
	{
		if (Model == null)
		{
			return string.Empty;
		}
		Model.SetPresentUnits(eUnits.kN_m_C);
		try
		{
			string Name = "";
			Model.FrameObj.AddByCoord(double_0, double_1, double_4, double_2, double_3, double_4, ref Name, string_0);
			return Name;
		}
		catch
		{
			return string.Empty;
		}
	}

	public List<(string, double)> B6g9oYVxvsj()
	{
		List<(string, double)> list = new List<(string, double)>();
		if (Model != null)
		{
			try
			{
				Model.SetPresentUnits(eUnits.kN_m_C);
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
				if (Model.Story.GetStories_2(ref BaseElevation, ref NumberStories, ref StoryNames, ref StoryElevations, ref StoryHeights, ref IsMasterStory, ref SimilarToStory, ref SpliceAbove, ref SpliceHeight, ref color) == 0 && StoryNames != null && StoryElevations != null)
				{
					list.Add(($"Base (Z={BaseElevation:F2}m)", BaseElevation));
					for (int i = 0; i < StoryNames.Length; i++)
					{
						list.Add(($"{StoryNames[i]} (Z={StoryElevations[i]:F2}m)", StoryElevations[i]));
					}
					list.Sort(((string Display, double Elevation) a, (string Display, double Elevation) b) => a.Elevation.CompareTo(b.Elevation));
				}
			}
			catch
			{
			}
			return list;
		}
		return list;
	}

	public void RefreshView()
	{
		if (Model == null)
		{
			return;
		}
		try
		{
			Model.View.RefreshView(0, Zoom: false);
		}
		catch
		{
		}
	}

	public string E479odWS435(double double_0, double double_1, double double_2, string string_0, double double_3, double double_4, double double_5)
	{
		if (Model == null)
		{
			return string.Empty;
		}
		try
		{
			Model.SetPresentUnits(eUnits.kN_m_C);
			string Name = "";
			Model.PointObj.AddCartesian(double_0, double_1, double_2, ref Name);
			Model.LoadPatterns.Add(string_0, eLoadPatternType.Other);
			double[] Value = new double[6] { 0.0, 0.0, double_3, double_4, double_5, 0.0 };
			Model.PointObj.SetLoadForce(Name, string_0, ref Value, Replace: true);
			return Name;
		}
		catch
		{
			return string.Empty;
		}
	}

	public string wPr9opiw3MW(string string_0)
	{
		if (Model == null || string.IsNullOrEmpty(string_0))
		{
			return string.Empty;
		}
		try
		{
			int NumberNames = 0;
			string[] MyName = null;
			if (Model.PropMaterial.GetNameList(ref NumberNames, ref MyName) != 0 || MyName == null || !MyName.Contains(string_0, StringComparer.OrdinalIgnoreCase))
			{
				Model.PropMaterial.SetMaterial(string_0, eMatType.Concrete);
				double e = MbU9otp9x5Y(string_0);
				double u = 0.2;
				Model.PropMaterial.SetMPIsotropic(string_0, e, u, 1E-05);
				Model.PropMaterial.SetWeightAndMass(string_0, 1, 0.0);
				return string_0;
			}
			return string_0;
		}
		catch
		{
			return string.Empty;
		}
	}

	private double MbU9otp9x5Y(string string_0)
	{
		string text = string_0.ToUpper();
		if (text != null)
		{
			int length = text.Length;
			if (length == 3)
			{
				switch (text[1])
				{
				case '6':
					if (text == "B60")
					{
						return 39000000.0;
					}
					break;
				case '5':
					if (text == "B50")
					{
						return 38000000.0;
					}
					if (text == "B55")
					{
						return 38500000.0;
					}
					break;
				case '1':
					if (text == "B15")
					{
						return 23000000.0;
					}
					break;
				case '2':
					if (text == "B20")
					{
						return 27000000.0;
					}
					if (text == "B25")
					{
						return 30000000.0;
					}
					break;
				case '4':
					if (!(text == "B40"))
					{
						if (text == "B45")
						{
							return 37500000.0;
						}
						break;
					}
					return 36000000.0;
				case '3':
					if (!(text == "B30"))
					{
						if (text == "B35")
						{
							return 34500000.0;
						}
						break;
					}
					return 32500000.0;
				}
			}
			else if (length == 5 && text == "B22.5")
			{
				return 28500000.0;
			}
		}
		return 30000000.0;
	}

	public string FSI9ozVbc0O(string string_0, double double_0, double double_1, string string_1)
	{
		if (Model == null)
		{
			return string.Empty;
		}
		try
		{
			Model.SetPresentUnits(eUnits.kN_m_C);
			Model.PropFrame.SetRectangle(string_0, string_1, double_0, double_1);
			string text = "Rebar_Foundation";
			Model.PropMaterial.SetMaterial(text, eMatType.Rebar);
			Model.PropFrame.SetRebarBeam(string_0, text, text, 0.05, 0.05, 0.0, 0.0, 0.0, 0.0);
			return string_0;
		}
		catch
		{
			return string.Empty;
		}
	}

	public string lYc9kV8fO1R(string string_0, int int_0, double[] double_0)
	{
		if (Model != null && !string.IsNullOrEmpty(string_0))
		{
			try
			{
				Model.SetPresentUnits(eUnits.kN_m_C);
				double[] k = ((double_0 != null) ? ((double[])double_0.Clone()) : new double[6]);
				return (Model.PropPointSpring.SetPointSpringProp(string_0, int_0, ref k, "Global", "", "", 0.0, -1) != 0) ? string.Empty : string_0;
			}
			catch
			{
				return string.Empty;
			}
		}
		return string.Empty;
	}

	public void RunAnalysis()
	{
		if (Model != null)
		{
			try
			{
				Model.Analyze.RunAnalysis();
			}
			catch
			{
			}
		}
	}

	public void lE49knyFTZx(out List<dynamic> gridX, out List<dynamic> gridY)
	{
		gridX = new List<object>();
		gridY = new List<object>();
		if (Model == null)
		{
			return;
		}
		try
		{
			Model.SetPresentUnits(eUnits.kN_m_C);
			int NumberNames = 0;
			string[] MyName = null;
			if (Model.GridSys.GetNameList(ref NumberNames, ref MyName) != 0 || MyName == null)
			{
				return;
			}
			string[] array = MyName;
			int num = 0;
			if (0 >= array.Length)
			{
				return;
			}
			string name = array[num];
			double Xo = 0.0;
			double Yo = 0.0;
			double RZ = 0.0;
			double BubbleSize = 0.0;
			bool StoryRangeIsDefault = true;
			string TopStory = "";
			string BottomStory = "";
			int GridColor = 0;
			int NumXLines = 0;
			int NumYLines = 0;
			int NumGenLines = 0;
			string[] GridLineIDX = null;
			string[] GridLineIDY = null;
			string[] BubbleLocX = null;
			string[] BubbleLocY = null;
			string[] GridLineIDGen = null;
			string[] BubbleLocGen = null;
			double[] OrdinateX = null;
			double[] OrdinateY = null;
			double[] GenOrdX = null;
			double[] GenOrdY = null;
			double[] GenOrdX2 = null;
			double[] GenOrdY2 = null;
			bool[] VisibleX = null;
			bool[] VisibleY = null;
			bool[] VisibleGen = null;
			if (Model.GridSys.GetGridSysCartesian(name, ref Xo, ref Yo, ref RZ, ref StoryRangeIsDefault, ref TopStory, ref BottomStory, ref BubbleSize, ref GridColor, ref NumXLines, ref GridLineIDX, ref OrdinateX, ref VisibleX, ref BubbleLocX, ref NumYLines, ref GridLineIDY, ref OrdinateY, ref VisibleY, ref BubbleLocY, ref NumGenLines, ref GridLineIDGen, ref GenOrdX, ref GenOrdY, ref GenOrdX2, ref GenOrdY2, ref VisibleGen, ref BubbleLocGen) != 0)
			{
				return;
			}
			if (GridLineIDX != null && OrdinateX != null)
			{
				for (int i = 0; i < GridLineIDX.Length; i++)
				{
					gridX.Add(new AutoCadGridLineDto
					{
						Name = GridLineIDX[i],
						Value = Xo + OrdinateX[i]
					});
				}
			}
			if (GridLineIDY != null && OrdinateY != null)
			{
				for (int j = 0; j < GridLineIDY.Length; j++)
				{
					gridY.Add(new AutoCadGridLineDto
					{
						Name = GridLineIDY[j],
						Value = Yo + OrdinateY[j]
					});
				}
			}
		}
		catch
		{
		}
	}

	public void wl99ks3sgWO(out List<dynamic> slabs, out List<dynamic> beams)
	{
		slabs = new List<object>();
		beams = new List<object>();
		if (Model == null)
		{
			return;
		}
		try
		{
			Model.SetPresentUnits(eUnits.kN_m_C);
			int NumberNames = 0;
			string[] MyName = null;
			string[] array;
			if (Model.AreaObj.GetNameList(ref NumberNames, ref MyName) == 0 && MyName != null)
			{
				array = MyName;
				foreach (string name in array)
				{
					int NumberPoints = 0;
					string[] Point = null;
					if (Model.AreaObj.GetPoints(name, ref NumberPoints, ref Point) != 0 || Point == null)
					{
						continue;
					}
					List<(double, double)> list = new List<(double, double)>();
					string[] array2 = Point;
					foreach (string name2 in array2)
					{
						double X = 0.0;
						double Y = 0.0;
						double Z = 0.0;
						if (Model.PointObj.GetCoordCartesian(name2, ref X, ref Y, ref Z) == 0)
						{
							list.Add((X, Y));
						}
					}
					if (list.Count >= 3)
					{
						string PropName = "";
						Model.AreaObj.GetProperty(name, ref PropName);
						double centerX = list.Average(((double X, double Y) p) => p.X);
						double centerY = list.Average(((double X, double Y) p) => p.Y);
						slabs.Add(new CsiColumnLocation
						{
							Name = name,
							PropName = PropName,
							CenterX = centerX,
							CenterY = centerY,
							BoundaryPoints = list
						});
					}
				}
			}
			int NumberNames2 = 0;
			string[] MyName2 = null;
			if (Model.FrameObj.GetNameList(ref NumberNames2, ref MyName2) != 0 || MyName2 == null)
			{
				return;
			}
			array = MyName2;
			foreach (string name3 in array)
			{
				string Point2 = "";
				string Point3 = "";
				if (Model.FrameObj.GetPoints(name3, ref Point2, ref Point3) != 0)
				{
					continue;
				}
				double X2 = 0.0;
				double Y2 = 0.0;
				double Z2 = 0.0;
				double X3 = 0.0;
				double Y3 = 0.0;
				double Z3 = 0.0;
				Model.PointObj.GetCoordCartesian(Point2, ref X2, ref Y2, ref Z2);
				Model.PointObj.GetCoordCartesian(Point3, ref X3, ref Y3, ref Z3);
				double width = 0.3;
				double depth = 0.6;
				try
				{
					string PropName2 = "";
					string SAuto = "";
					if (Model.FrameObj.GetSection(name3, ref PropName2, ref SAuto) == 0)
					{
						string FileName = "";
						string MatProp = "";
						string Notes = "";
						string GUID = "";
						double T = 0.0;
						double T2 = 0.0;
						int Color = 0;
						if (Model.PropFrame.GetRectangle(PropName2, ref FileName, ref MatProp, ref T, ref T2, ref Color, ref Notes, ref GUID) == 0)
						{
							width = T2;
							depth = T;
						}
					}
				}
				catch
				{
				}
				beams.Add(new CsiBeamGeometry
				{
					Name = name3,
					StartX = X2,
					StartY = Y2,
					EndX = X3,
					EndY = Y3,
					Width = width,
					Depth = depth
				});
			}
		}
		catch
		{
		}
	}

	public List<string> Vd29kHbda1L()
	{
		List<string> list = new List<string>();
		if (Model != null)
		{
			try
			{
				int NumberNames = 0;
				string[] MyName = null;
				if (Model.PropMaterial.GetNameList(ref NumberNames, ref MyName, eMatType.Concrete) == 0 && MyName != null)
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

	public List<string> y5H9kUlnFWg()
	{
		if (Model != null)
		{
			try
			{
				Model.SetPresentUnits(eUnits.kN_m_C);
				int NumberNames = 0;
				string[] MyName = null;
				if (Model.RespCombo.GetNameList(ref NumberNames, ref MyName) == 0 && MyName != null)
				{
					return MyName.ToList();
				}
			}
			catch
			{
			}
			return new List<string>();
		}
		return new List<string>();
	}

	public List<string> Ort9kLYb4ms()
	{
		List<string> list = new List<string>();
		if (Model != null)
		{
			try
			{
				int NumberNames = 0;
				string[] MyName = null;
				if (Model.PointObj.GetNameList(ref NumberNames, ref MyName) == 0 && MyName != null)
				{
					string[] array = MyName;
					foreach (string text in array)
					{
						string SpringProp = "";
						if (Model.PointObj.GetSpringAssignment(text, ref SpringProp) == 0 && !string.IsNullOrEmpty(SpringProp))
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

	public List<PileFootingPointResult> vJR9kCXnkis(List<string> list_0, List<string> list_1)
	{
		List<PileFootingPointResult> list = new List<PileFootingPointResult>();
		if (Model == null || list_0 == null || list_1 == null)
		{
			return list;
		}
		try
		{
			Model.SetPresentUnits(eUnits.kN_m_C);
			foreach (string item in list_0)
			{
				double X = 0.0;
				double Y = 0.0;
				double Z = 0.0;
				Model.PointObj.GetCoordCartesian(item, ref X, ref Y, ref Z);
				PileFootingPointResult pileFootingPointResult = new PileFootingPointResult
				{
					PointName = item,
					X = X,
					Y = Y,
					Z = Z,
					ColWidth = 300.0,
					ColHeight = 300.0,
					NdMax = double.MinValue,
					NdMin = double.MaxValue,
					QMax = double.MinValue
				};
				foreach (string item2 in list_1)
				{
					Model.Results.Setup.DeselectAllCasesAndCombosForOutput();
					if (Model.Results.Setup.SetComboSelectedForOutput(item2) != 0)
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
					if (Model.Results.JointReact(item, eItemTypeElm.ObjectElm, ref NumberResults, ref Obj, ref Elm, ref LoadCase, ref StepType, ref StepNum, ref F, ref F2, ref F3, ref M, ref M2, ref M3) != 0 || NumberResults == 0)
					{
						continue;
					}
					for (int i = 0; i < NumberResults; i++)
					{
						double num = Math.Round(F3[i], 2);
						double num2 = Math.Round(Math.Sqrt(F[i] * F[i] + F2[i] * F2[i]), 2);
						if (!(num <= pileFootingPointResult.NdMax))
						{
							pileFootingPointResult.NdMax = num;
							pileFootingPointResult.NdMaxCombo = item2;
						}
						if (!(num >= pileFootingPointResult.NdMin))
						{
							pileFootingPointResult.NdMin = num;
							pileFootingPointResult.NdMinCombo = item2;
						}
						if (!(num2 <= pileFootingPointResult.QMax))
						{
							pileFootingPointResult.QMax = num2;
							pileFootingPointResult.QMaxCombo = item2;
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
		}
		catch
		{
		}
		return list;
	}

	internal static bool B57qXm6H2OnmTFTuO055()
	{
		return kRoEmt6H0KhhYSmZvwHE == null;
	}
}
