#define TRACE
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using CSiAPIv1;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.RevitExportEtabs;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTCVN;

public class EtabsImportReader
{
	private cOAPI jgRmt0waCoX;

	private cSapModel XuRmt2x6oeb;

	[CompilerGenerated]
	private string mgUmtfRIbM1;

	internal static object xEOr0Z6rHQ3GWgec659N;

	public bool IsConnected => XuRmt2x6oeb != null;

	public string ModelFileName
	{
		[CompilerGenerated]
		get
		{
			return mgUmtfRIbM1;
		}
		[CompilerGenerated]
		private set
		{
			mgUmtfRIbM1 = value;
		}
	}

	public bool OLymtc8aEYe()
	{
		try
		{
			object activeComObject = GetActiveComObject("CSI.ETABS.API.ETABSObject");
			if (activeComObject == null)
			{
				return false;
			}
			jgRmt0waCoX = activeComObject as cOAPI;
			if (jgRmt0waCoX != null)
			{
				XuRmt2x6oeb = jgRmt0waCoX.SapModel;
				if (XuRmt2x6oeb != null)
				{
					XuRmt2x6oeb.SetPresentUnits(eUnits.kN_m_C);
					try
					{
						string modelFilename = XuRmt2x6oeb.GetModelFilename();
						if (!string.IsNullOrEmpty(modelFilename))
						{
							ModelFileName = Path.GetFileName(modelFilename);
						}
					}
					catch
					{
						ModelFileName = "ETABS Model";
					}
					return true;
				}
				return false;
			}
			return false;
		}
		catch (Exception ex)
		{
			Trace.WriteLine("[EtabsImportReader] ConnectToRunningEtabs failed: " + ex.Message);
			return false;
		}
	}

	public EtabsExportData gfTmtTbhwcZ()
	{
		if (XuRmt2x6oeb == null)
		{
			throw new InvalidOperationException("Chua ket noi ETABS. Goi ConnectToRunningEtabs() truoc.");
		}
		XuRmt2x6oeb.SetPresentUnits(eUnits.kN_m_C);
		return new EtabsExportData
		{
			Grids = hF6mt3CZijD(),
			Stories = siamtRoirGQ(),
			Materials = ktXmtJisKwG(),
			FrameSections = vn6mtDCu0wc(),
			AreaSections = ubCmtbFu0TJ(),
			Frames = GiDmtvK4EDE(),
			Areas = mVTmtGZ5CCc()
		};
	}

	public List<EtabsGridInfo> hF6mt3CZijD()
	{
		List<EtabsGridInfo> list = new List<EtabsGridInfo>();
		if (XuRmt2x6oeb != null)
		{
			try
			{
				list = b1imtZDDJOb();
				if (list.Count > 0)
				{
					return list;
				}
				list = zdQmtPnokDQ();
			}
			catch (Exception ex)
			{
				Log("ReadGrids error: " + ex.Message);
			}
			return list;
		}
		return list;
	}

	private List<EtabsGridInfo> b1imtZDDJOb()
	{
		List<EtabsGridInfo> list = new List<EtabsGridInfo>();
		string text = dgtmthrYZ6h("Grid", "Line");
		if (text == null)
		{
			text = dgtmthrYZ6h("Grid", "Defin");
		}
		if (text != null)
		{
			string[] string_ = null;
			int int_ = 0;
			string[] string_2 = null;
			int int_2 = 0;
			if (sgemtwJpjMY(text, ref string_, ref int_, ref int_2, ref string_2) != 0 || string_ == null || string_2 == null)
			{
				return list;
			}
			int num = string_.Length;
			int num2 = ae0mtQlNSB5(string_, "ID");
			int num3 = ae0mtQlNSB5(string_, "Grid Line Type", "LineType", "Type");
			int num4 = ae0mtQlNSB5(string_, "Ordinate");
			if (num2 < 0 || num4 < 0)
			{
				return list;
			}
			for (int i = 0; i < int_2; i++)
			{
				int num5 = i * num;
				string text2 = TZdmt6862qd(string_2, num5 + num2);
				string text3 = ((num3 < 0) ? "" : TZdmt6862qd(string_2, num5 + num3));
				string text4 = TZdmt6862qd(string_2, num5 + num4);
				if (!string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(text4) && double.TryParse(text4, out var result))
				{
					string direction = "X";
					if (text3.StartsWith("Y", StringComparison.OrdinalIgnoreCase))
					{
						direction = "Y";
					}
					list.Add(new EtabsGridInfo
					{
						Name = text2,
						Direction = direction,
						Coordinate = Math.Round(result, 4)
					});
				}
			}
			return list;
		}
		return list;
	}

	private List<EtabsGridInfo> zdQmtPnokDQ()
	{
		return new List<EtabsGridInfo>();
	}

	public List<EtabsStoryInfo> siamtRoirGQ()
	{
		List<EtabsStoryInfo> list = new List<EtabsStoryInfo>();
		if (XuRmt2x6oeb != null)
		{
			try
			{
				int NumberStories = 0;
				string[] StoryNames = null;
				double[] StoryElevations = null;
				double[] StoryHeights = null;
				bool[] IsMasterStory = null;
				string[] SimilarToStory = null;
				bool[] SpliceAbove = null;
				double[] SpliceHeight = null;
				int[] color = null;
				double BaseElevation = 0.0;
				XuRmt2x6oeb.Story.GetStories_2(ref BaseElevation, ref NumberStories, ref StoryNames, ref StoryElevations, ref StoryHeights, ref IsMasterStory, ref SimilarToStory, ref SpliceAbove, ref SpliceHeight, ref color);
				if (StoryNames == null)
				{
					return list;
				}
				list.Add(new EtabsStoryInfo
				{
					Name = "Base",
					Elevation = Math.Round(BaseElevation, 4),
					Height = 0.0,
					IsBase = true
				});
				for (int i = 0; i < NumberStories; i++)
				{
					list.Add(new EtabsStoryInfo
					{
						Name = StoryNames[i],
						Elevation = Math.Round(StoryElevations[i], 4),
						Height = Math.Round(StoryHeights[i], 4),
						IsBase = false
					});
				}
			}
			catch (Exception ex)
			{
				Log("ReadStories error: " + ex.Message);
			}
			return list;
		}
		return list;
	}

	public List<EtabsMaterialInfo> ktXmtJisKwG()
	{
		List<EtabsMaterialInfo> list = new List<EtabsMaterialInfo>();
		if (XuRmt2x6oeb != null)
		{
			try
			{
				int NumberNames = 0;
				string[] MyName = null;
				XuRmt2x6oeb.PropMaterial.GetNameList(ref NumberNames, ref MyName);
				if (MyName == null)
				{
					return list;
				}
				string[] array = MyName;
				foreach (string text in array)
				{
					try
					{
						eMatType MatType = eMatType.NoDesign;
						int Color = 0;
						string Notes = null;
						string GUID = null;
						XuRmt2x6oeb.PropMaterial.GetMaterial(text, ref MatType, ref Color, ref Notes, ref GUID);
						string type = "Other";
						if (MatType != eMatType.Concrete)
						{
							if (MatType == eMatType.Steel)
							{
								type = "Steel";
							}
						}
						else
						{
							type = "Concrete";
						}
						double E = 0.0;
						double U = 0.0;
						double A = 0.0;
						double G = 0.0;
						try
						{
							XuRmt2x6oeb.PropMaterial.GetMPIsotropic(text, ref E, ref U, ref A, ref G);
						}
						catch
						{
						}
						double value = 0.0;
						double W = 0.0;
						double M = 0.0;
						try
						{
							XuRmt2x6oeb.PropMaterial.GetWeightAndMass(text, ref W, ref M);
							if (W > 0.0)
							{
								value = M;
							}
						}
						catch
						{
						}
						list.Add(new EtabsMaterialInfo
						{
							Name = text,
							Type = type,
							E = Math.Round(E, 2),
							Poisson = Math.Round(U, 4),
							UnitWeight = Math.Round(value, 2)
						});
					}
					catch (Exception ex)
					{
						Log("ReadMaterials - " + text + ": " + ex.Message);
					}
				}
			}
			catch (Exception ex2)
			{
				Log("ReadMaterials error: " + ex2.Message);
			}
			return list;
		}
		return list;
	}

	public List<EtabsSectionInfo> vn6mtDCu0wc()
	{
		List<EtabsSectionInfo> list = new List<EtabsSectionInfo>();
		if (XuRmt2x6oeb != null)
		{
			try
			{
				int NumberNames = 0;
				string[] MyName = null;
				XuRmt2x6oeb.PropFrame.GetNameList(ref NumberNames, ref MyName);
				if (MyName == null)
				{
					return list;
				}
				string[] array = MyName;
				foreach (string text in array)
				{
					try
					{
						string MatProp = null;
						string FileName = null;
						double T = 0.0;
						double T2 = 0.0;
						int Color = 0;
						string Notes = null;
						string GUID = null;
						if (XuRmt2x6oeb.PropFrame.GetRectangle(text, ref FileName, ref MatProp, ref T, ref T2, ref Color, ref Notes, ref GUID) != 0 || !(T > 0.0) || !(T2 > 0.0))
						{
							double T3 = 0.0;
							string MatProp2 = null;
							string FileName2 = null;
							int Color2 = 0;
							string Notes2 = null;
							string GUID2 = null;
							if (XuRmt2x6oeb.PropFrame.GetCircle(text, ref FileName2, ref MatProp2, ref T3, ref Color2, ref Notes2, ref GUID2) != 0 || !(T3 > 0.0))
							{
								double double_ = 0.0;
								double double_2 = 0.0;
								double double_3 = 0.0;
								L4RmtrbN9vf(text, out double_, out double_2, out double_3);
								string shapeType = "General";
								string dimensionDisplay = text;
								if (double_3 <= 0.0)
								{
									if (!(double_ <= 0.0) && double_2 > 0.0)
									{
										shapeType = "Rectangular";
										dimensionDisplay = $"{double_:0}x{double_2:0}";
									}
								}
								else
								{
									shapeType = "Circular";
									dimensionDisplay = $"D{double_3:0}";
								}
								list.Add(new EtabsSectionInfo
								{
									Name = text,
									ShapeType = shapeType,
									MaterialName = "C30",
									Width = Math.Round(double_ / 1000.0, 4),
									Height = Math.Round(double_2 / 1000.0, 4),
									Diameter = Math.Round(double_3 / 1000.0, 4),
									DimensionDisplay = dimensionDisplay
								});
							}
							else
							{
								list.Add(new EtabsSectionInfo
								{
									Name = text,
									ShapeType = "Circular",
									MaterialName = (MatProp2 ?? "C30"),
									Diameter = Math.Round(T3, 4),
									DimensionDisplay = $"D{Math.Round(T3 * 1000.0, 0)}"
								});
							}
						}
						else
						{
							list.Add(new EtabsSectionInfo
							{
								Name = text,
								ShapeType = "Rectangular",
								MaterialName = (MatProp ?? "C30"),
								Height = Math.Round(T, 4),
								Width = Math.Round(T2, 4),
								DimensionDisplay = $"{Math.Round(T2 * 1000.0, 0)}x{Math.Round(T * 1000.0, 0)}"
							});
						}
					}
					catch (Exception ex)
					{
						Log("ReadFrameSections - " + text + ": " + ex.Message);
					}
				}
			}
			catch (Exception ex2)
			{
				Log("ReadFrameSections error: " + ex2.Message);
			}
			return list;
		}
		return list;
	}

	public List<EtabsAreaSectionInfo> ubCmtbFu0TJ()
	{
		List<EtabsAreaSectionInfo> list = new List<EtabsAreaSectionInfo>();
		if (XuRmt2x6oeb != null)
		{
			try
			{
				int NumberNames = 0;
				string[] MyName = null;
				XuRmt2x6oeb.PropArea.GetNameList(ref NumberNames, ref MyName);
				if (MyName == null)
				{
					return list;
				}
				string[] array = MyName;
				foreach (string text in array)
				{
					try
					{
						eSlabType SlabType = eSlabType.Slab;
						eShellType ShellType = eShellType.ShellThin;
						string MatProp = null;
						double Thickness = 0.0;
						int color = 0;
						string notes = null;
						string GUID = null;
						if (XuRmt2x6oeb.PropArea.GetSlab(text, ref SlabType, ref ShellType, ref MatProp, ref Thickness, ref color, ref notes, ref GUID) != 0 || Thickness == 0.0)
						{
							eWallPropType WallPropType = eWallPropType.Specified;
							XuRmt2x6oeb.PropArea.GetWall(text, ref WallPropType, ref ShellType, ref MatProp, ref Thickness, ref color, ref notes, ref GUID);
						}
						string shellType = "Shell-Thin";
						if (ShellType != eShellType.ShellThin)
						{
							if (ShellType != eShellType.ShellThick)
							{
								if (ShellType == eShellType.Membrane)
								{
									shellType = "Membrane";
								}
							}
							else
							{
								shellType = "Shell-Thick";
							}
						}
						else
						{
							shellType = "Shell-Thin";
						}
						list.Add(new EtabsAreaSectionInfo
						{
							Name = text,
							ShellType = shellType,
							MaterialName = (MatProp ?? "C30"),
							Thickness = Math.Round(Thickness, 4)
						});
					}
					catch (Exception ex)
					{
						Log("ReadAreaSections - " + text + ": " + ex.Message);
					}
				}
			}
			catch (Exception ex2)
			{
				Log("ReadAreaSections error: " + ex2.Message);
			}
			return list;
		}
		return list;
	}

	public List<EtabsFrameInfo> GiDmtvK4EDE()
	{
		List<EtabsFrameInfo> list = new List<EtabsFrameInfo>();
		if (XuRmt2x6oeb != null)
		{
			try
			{
				int NumberNames = 0;
				string[] MyName = null;
				XuRmt2x6oeb.FrameObj.GetNameList(ref NumberNames, ref MyName);
				if (MyName == null || MyName.Length == 0)
				{
					return list;
				}
				string[] array = MyName;
				foreach (string text in array)
				{
					try
					{
						string Point = null;
						string Point2 = null;
						XuRmt2x6oeb.FrameObj.GetPoints(text, ref Point, ref Point2);
						double X = 0.0;
						double Y = 0.0;
						double Z = 0.0;
						double X2 = 0.0;
						double Y2 = 0.0;
						double Z2 = 0.0;
						XuRmt2x6oeb.PointObj.GetCoordCartesian(Point, ref X, ref Y, ref Z);
						XuRmt2x6oeb.PointObj.GetCoordCartesian(Point2, ref X2, ref Y2, ref Z2);
						string PropName = null;
						string SAuto = null;
						XuRmt2x6oeb.FrameObj.GetSection(text, ref PropName, ref SAuto);
						double Ang = 0.0;
						bool Advanced = false;
						XuRmt2x6oeb.FrameObj.GetLocalAxes(text, ref Ang, ref Advanced);
						string frameType = OS1mtBUabOo(PropName, X, Y, Z, X2, Y2, Z2);
						list.Add(new EtabsFrameInfo
						{
							Name = text,
							FrameType = frameType,
							SectionName = (PropName ?? "Default"),
							X1 = Math.Round(X, 4),
							Y1 = Math.Round(Y, 4),
							Z1 = Math.Round(Z, 4),
							X2 = Math.Round(X2, 4),
							Y2 = Math.Round(Y2, 4),
							Z2 = Math.Round(Z2, 4),
							Rotation = Math.Round(Ang, 2)
						});
					}
					catch (Exception ex)
					{
						Log("ReadFrames - " + text + ": " + ex.Message);
					}
				}
			}
			catch (Exception ex2)
			{
				Log("ReadFrames error: " + ex2.Message);
			}
			return list;
		}
		return list;
	}

	private string OS1mtBUabOo(string string_1, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5)
	{
		if (!string.IsNullOrEmpty(string_1) && string_1.Length > 0)
		{
			switch (string_1.Substring(0, 1).ToUpper())
			{
			case "C":
				return "Column";
			case "D":
			case "B":
				return "Beam";
			}
		}
		if (!(Math.Abs(double_3 - double_0) >= 0.01) && Math.Abs(double_4 - double_1) < 0.01 && Math.Abs(double_5 - double_2) > 0.1)
		{
			return "Column";
		}
		return "Beam";
	}

	public List<EtabsAreaInfo> mVTmtGZ5CCc()
	{
		List<EtabsAreaInfo> list = new List<EtabsAreaInfo>();
		if (XuRmt2x6oeb != null)
		{
			try
			{
				int NumberNames = 0;
				string[] MyName = null;
				XuRmt2x6oeb.AreaObj.GetNameList(ref NumberNames, ref MyName);
				if (MyName == null || MyName.Length == 0)
				{
					return list;
				}
				int num = 1;
				string[] array = MyName;
				foreach (string text in array)
				{
					try
					{
						int NumberPoints = 0;
						string[] Point = null;
						XuRmt2x6oeb.AreaObj.GetPoints(text, ref NumberPoints, ref Point);
						if (Point != null && NumberPoints >= 3)
						{
							double[] array2 = new double[NumberPoints];
							double[] array3 = new double[NumberPoints];
							double[] array4 = new double[NumberPoints];
							for (int j = 0; j < NumberPoints; j++)
							{
								double X = 0.0;
								double Y = 0.0;
								double Z = 0.0;
								XuRmt2x6oeb.PointObj.GetCoordCartesian(Point[j], ref X, ref Y, ref Z);
								array2[j] = Math.Round(X, 4);
								array3[j] = Math.Round(Y, 4);
								array4[j] = Math.Round(Z, 4);
							}
							string PropName = null;
							XuRmt2x6oeb.AreaObj.GetProperty(text, ref PropName);
							double num2 = array4.Min();
							string areaType = ((array4.Max() - num2 >= 0.01) ? "Wall" : "Floor");
							list.Add(new EtabsAreaInfo
							{
								Name = text,
								AreaType = areaType,
								SectionName = (PropName ?? "Default"),
								NumPoints = NumberPoints,
								X = array2,
								Y = array3,
								Z = array4
							});
							num++;
						}
					}
					catch (Exception ex)
					{
						Log("ReadAreas - " + text + ": " + ex.Message);
					}
				}
			}
			catch (Exception ex2)
			{
				Log("ReadAreas error: " + ex2.Message);
			}
			return list;
		}
		return list;
	}

	private string dgtmthrYZ6h(params string[] keywords)
	{
		try
		{
			int NumberTables = 0;
			string[] TableKey = null;
			string[] TableName = null;
			int[] ImportType = null;
			XuRmt2x6oeb.DatabaseTables.GetAvailableTables(ref NumberTables, ref TableKey, ref TableName, ref ImportType);
			return TableKey?.FirstOrDefault((string t) => keywords.All((string kw) => t.IndexOf(kw, StringComparison.OrdinalIgnoreCase) >= 0));
		}
		catch
		{
			return null;
		}
	}

	private int sgemtwJpjMY(string string_1, ref string[] string_2, ref int int_0, ref int int_1, ref string[] string_3)
	{
		try
		{
			int NumberFields = 0;
			string[] FieldName = null;
			string[] Description = null;
			string[] UnitsString = null;
			bool[] IsImportable = null;
			XuRmt2x6oeb.DatabaseTables.GetAllFieldsInTable(string_1, ref int_0, ref NumberFields, ref string_2, ref FieldName, ref Description, ref UnitsString, ref IsImportable);
			if (string_2 == null || NumberFields == 0)
			{
				return -1;
			}
			string[] FieldKeyList = Array.Empty<string>();
			XuRmt2x6oeb.DatabaseTables.GetTableForDisplayArray(string_1, ref FieldKeyList, "", ref int_0, ref string_2, ref int_1, ref string_3);
			return 0;
		}
		catch (Exception ex)
		{
			Log("GetTableData(" + string_1 + "): " + ex.Message);
			return -1;
		}
	}

	private int ae0mtQlNSB5(string[] string_1, params string[] aliases)
	{
		for (int i = 0; i < string_1.Length; i++)
		{
			foreach (string value in aliases)
			{
				if (string_1[i].IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return i;
				}
			}
		}
		return -1;
	}

	private string TZdmt6862qd(string[] string_1, int int_0)
	{
		if (string_1 != null && int_0 >= 0 && int_0 < string_1.Length)
		{
			return string_1[int_0] ?? "";
		}
		return "";
	}

	private void L4RmtrbN9vf(string string_1, out double double_0, out double double_1, out double double_2)
	{
		double_0 = 0.0;
		double_1 = 0.0;
		double_2 = 0.0;
		if (string.IsNullOrEmpty(string_1))
		{
			return;
		}
		Match match = Regex.Match(Regex.Replace(string_1, "^[A-Za-z]+", ""), "(\\d+)[xX](\\d+)");
		if (match.Success)
		{
			double.TryParse(match.Groups[1].Value, out double_0);
			double.TryParse(match.Groups[2].Value, out double_1);
			return;
		}
		Match match2 = Regex.Match(string_1, "[Dd](\\d+)");
		if (match2.Success)
		{
			double.TryParse(match2.Groups[1].Value, out double_2);
		}
	}

	private static void Log(string message)
	{
		Trace.WriteLine("[EtabsImportReader] " + message);
	}

	private static object GetActiveComObject(string progId)
	{
		if (Nj3mtXZOJpR(progId, out var guid_) < 0)
		{
			return null;
		}
		if (GetActiveObject(ref guid_, IntPtr.Zero, out var ppunk) >= 0)
		{
			return ppunk;
		}
		return null;
	}

	[DllImport("ole32.dll", EntryPoint = "CLSIDFromProgIDEx")]
	private static extern int Nj3mtXZOJpR([MarshalAs(UnmanagedType.LPWStr)] string string_1, out Guid guid_0);

	[DllImport("oleaut32.dll")]
	private static extern int GetActiveObject(ref Guid rclsid, nint pvReserved, [MarshalAs(UnmanagedType.IUnknown)] out object ppunk);

	internal static bool Aj6XlL6rUIM71y7unpFg()
	{
		return xEOr0Z6rHQ3GWgec659N == null;
	}
}
