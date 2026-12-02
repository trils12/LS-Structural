#define TRACE
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.RevitExportEtabs;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ExportModelEtabs;

using Floor = Autodesk.Revit.DB.Floor;
using Wall = Autodesk.Revit.DB.Wall;

using Parameter = Autodesk.Revit.DB.Parameter;

public class EtabsModelImporter
{
	public class HKUTnCvFfI7gAEgnnvHr
	{
		[CompilerGenerated]
		private bool djXvFIH4j4V;

		[CompilerGenerated]
		private int AJrvFyG3XKd;

		[CompilerGenerated]
		private int natvFStHeM8;

		[CompilerGenerated]
		private int lO6vFWaUHFP;

		[CompilerGenerated]
		private int PF2vF8Vv2Fn;

		[CompilerGenerated]
		private int CMsvF5JCQNa;

		[CompilerGenerated]
		private int EMFvFuUWREA;

		[CompilerGenerated]
		private int k9gvF1ln9ia;

		[CompilerGenerated]
		private List<string> X5rvF7Qy81H = new List<string>();

		[CompilerGenerated]
		private List<string> c1tvFO35JE8 = new List<string>();

		internal static object oTNa0UImPKrIR5K6qEyP;

		public bool Success
		{
			[CompilerGenerated]
			get
			{
				return djXvFIH4j4V;
			}
			[CompilerGenerated]
			set
			{
				djXvFIH4j4V = value;
			}
		}

		public int GridCount
		{
			[CompilerGenerated]
			get
			{
				return AJrvFyG3XKd;
			}
			[CompilerGenerated]
			set
			{
				AJrvFyG3XKd = value;
			}
		}

		public int LevelCount
		{
			[CompilerGenerated]
			get
			{
				return natvFStHeM8;
			}
			[CompilerGenerated]
			set
			{
				natvFStHeM8 = value;
			}
		}

		public int ColumnCount
		{
			[CompilerGenerated]
			get
			{
				return lO6vFWaUHFP;
			}
			[CompilerGenerated]
			set
			{
				lO6vFWaUHFP = value;
			}
		}

		public int WallCount
		{
			[CompilerGenerated]
			get
			{
				return PF2vF8Vv2Fn;
			}
			[CompilerGenerated]
			set
			{
				PF2vF8Vv2Fn = value;
			}
		}

		public int BeamCount
		{
			[CompilerGenerated]
			get
			{
				return CMsvF5JCQNa;
			}
			[CompilerGenerated]
			set
			{
				CMsvF5JCQNa = value;
			}
		}

		public int FloorCount
		{
			[CompilerGenerated]
			get
			{
				return EMFvFuUWREA;
			}
			[CompilerGenerated]
			set
			{
				EMFvFuUWREA = value;
			}
		}

		public int OpeningCount
		{
			[CompilerGenerated]
			get
			{
				return k9gvF1ln9ia;
			}
			[CompilerGenerated]
			set
			{
				k9gvF1ln9ia = value;
			}
		}

		public List<string> Errors
		{
			[CompilerGenerated]
			get
			{
				return X5rvF7Qy81H;
			}
			[CompilerGenerated]
			set
			{
				X5rvF7Qy81H = value;
			}
		}

		public List<string> Warnings
		{
			[CompilerGenerated]
			get
			{
				return c1tvFO35JE8;
			}
			[CompilerGenerated]
			set
			{
				c1tvFO35JE8 = value;
			}
		}

		public string Summary => $"Grid: {GridCount}, Level: {LevelCount}, Cot: {ColumnCount}, Vach: {WallCount}, Dam: {BeamCount}, San: {FloorCount}";

		internal static bool TOhDqGImRqc1LLqdD0iU()
		{
			return oTNa0UImPKrIR5K6qEyP == null;
		}
	}

	public class ahcldcvFqF72slT70SmX
	{
		[CompilerGenerated]
		private string VLnvFgkcOxM;

		[CompilerGenerated]
		private string VaHvFacaSRb;

		[CompilerGenerated]
		private double V9CvFKnCers;

		[CompilerGenerated]
		private double To6vFEXxc5T;

		[CompilerGenerated]
		private double oxSvF4pwKfH;

		[CompilerGenerated]
		private double CjQvFo4cKRQ;

		[CompilerGenerated]
		private ElementId CN6vFkGrp2q;

		[CompilerGenerated]
		private ElementId mqkvFA1SG6c;

		[CompilerGenerated]
		private ElementId DLevFF3SjDJ;

		private static object Bp32xEImDZhwwvZTxTvc;

		public string EtabsSectionName
		{
			[CompilerGenerated]
			get
			{
				return VLnvFgkcOxM;
			}
			[CompilerGenerated]
			set
			{
				VLnvFgkcOxM = value;
			}
		}

		public string FrameType
		{
			[CompilerGenerated]
			get
			{
				return VaHvFacaSRb;
			}
			[CompilerGenerated]
			set
			{
				VaHvFacaSRb = value;
			}
		}

		public double WidthMm
		{
			[CompilerGenerated]
			get
			{
				return V9CvFKnCers;
			}
			[CompilerGenerated]
			set
			{
				V9CvFKnCers = value;
			}
		}

		public double HeightMm
		{
			[CompilerGenerated]
			get
			{
				return To6vFEXxc5T;
			}
			[CompilerGenerated]
			set
			{
				To6vFEXxc5T = value;
			}
		}

		public double DiameterMm
		{
			[CompilerGenerated]
			get
			{
				return oxSvF4pwKfH;
			}
			[CompilerGenerated]
			set
			{
				oxSvF4pwKfH = value;
			}
		}

		public double ThicknessMm
		{
			[CompilerGenerated]
			get
			{
				return CjQvFo4cKRQ;
			}
			[CompilerGenerated]
			set
			{
				CjQvFo4cKRQ = value;
			}
		}

		public ElementId RevitFamilySymbolId
		{
			[CompilerGenerated]
			get
			{
				return CN6vFkGrp2q;
			}
			[CompilerGenerated]
			set
			{
				CN6vFkGrp2q = value;
			}
		}

		public ElementId RevitWallTypeId
		{
			[CompilerGenerated]
			get
			{
				return mqkvFA1SG6c;
			}
			[CompilerGenerated]
			set
			{
				mqkvFA1SG6c = value;
			}
		}

		public ElementId RevitFloorTypeId
		{
			[CompilerGenerated]
			get
			{
				return DLevFF3SjDJ;
			}
			[CompilerGenerated]
			set
			{
				DLevFF3SjDJ = value;
			}
		}

		internal static bool hsAB6qImbFPoLSdej8st()
		{
			return Bp32xEImDZhwwvZTxTvc == null;
		}
	}

	private Dictionary<double, Level> USmjVDHw7nm = new Dictionary<double, Level>();

	private Dictionary<string, FamilySymbol> V7cjVbUY7D8 = new Dictionary<string, FamilySymbol>();

	internal static object ddJx696r3fhSut6FBm6X;

	public HKUTnCvFfI7gAEgnnvHr sD4jVV1NBL6(Document document_0, EtabsExportData etabsExportData_0, EtabsImportOptions etabsImportOptions_0)
	{
		HKUTnCvFfI7gAEgnnvHr hKUTnCvFfI7gAEgnnvHr = new HKUTnCvFfI7gAEgnnvHr();
		using (TransactionGroup transactionGroup = new TransactionGroup(document_0, "Import Model ETABS"))
		{
			transactionGroup.Start();
			try
			{
				if (etabsImportOptions_0.ImportGrids)
				{
					List<EtabsGridInfo> grids = etabsExportData_0.Grids;
					if (grids != null && grids.Count > 0)
					{
						hKUTnCvFfI7gAEgnnvHr.GridCount = PXmjVsWTTPx(document_0, etabsExportData_0.Grids);
					}
				}
				if (etabsImportOptions_0.ImportLevels)
				{
					List<EtabsStoryInfo> stories = etabsExportData_0.Stories;
					if (stories != null && stories.Count > 0)
					{
						hKUTnCvFfI7gAEgnnvHr.LevelCount = MENjVHNcM42(document_0, etabsExportData_0.Stories);
					}
				}
				if (etabsImportOptions_0.ImportColumns)
				{
					List<EtabsFrameInfo> list = etabsExportData_0.Frames?.Where((EtabsFrameInfo f) => f.FrameType == "Column").ToList();
					if (list != null && list.Count > 0)
					{
						hKUTnCvFfI7gAEgnnvHr.ColumnCount = paSjVUp7lPR(document_0, list, etabsExportData_0.FrameSections, etabsImportOptions_0.SelectedColumnFamily);
					}
				}
				if (etabsImportOptions_0.ImportWalls)
				{
					List<EtabsAreaInfo> list2 = etabsExportData_0.Areas?.Where((EtabsAreaInfo a) => a.AreaType == "Wall").ToList();
					if (list2 != null && list2.Count > 0)
					{
						hKUTnCvFfI7gAEgnnvHr.WallCount = pUejVLXXhG7(document_0, list2, etabsExportData_0.AreaSections, etabsImportOptions_0.SelectedWallType);
					}
				}
				if (etabsImportOptions_0.ImportBeams)
				{
					List<EtabsFrameInfo> list3 = etabsExportData_0.Frames?.Where((EtabsFrameInfo f) => f.FrameType == "Beam").ToList();
					if (list3 != null && list3.Count > 0)
					{
						hKUTnCvFfI7gAEgnnvHr.BeamCount = cN0jVCWoZCd(document_0, list3, etabsExportData_0.FrameSections, etabsImportOptions_0.SelectedBeamFamily);
					}
				}
				if (etabsImportOptions_0.ImportFloors)
				{
					List<EtabsAreaInfo> list4 = etabsExportData_0.Areas?.Where((EtabsAreaInfo a) => a.AreaType == "Floor").ToList();
					if (list4 != null && list4.Count > 0)
					{
						hKUTnCvFfI7gAEgnnvHr.FloorCount = MJHjViXL56C(document_0, list4, etabsExportData_0.AreaSections, etabsImportOptions_0.SelectedFloorType);
					}
				}
				hKUTnCvFfI7gAEgnnvHr.Success = true;
				transactionGroup.Assimilate();
			}
			catch (Exception ex)
			{
				hKUTnCvFfI7gAEgnnvHr.Success = false;
				hKUTnCvFfI7gAEgnnvHr.Errors.Add("Import failed: " + ex.Message);
				transactionGroup.RollBack();
			}
		}
		return hKUTnCvFfI7gAEgnnvHr;
	}

	public HKUTnCvFfI7gAEgnnvHr PreviewSections(Document doc, EtabsExportData data, EtabsImportOptions options)
	{
		HKUTnCvFfI7gAEgnnvHr hKUTnCvFfI7gAEgnnvHr = new HKUTnCvFfI7gAEgnnvHr();
		using (TransactionGroup transactionGroup = new TransactionGroup(doc, "Preview Sections"))
		{
			transactionGroup.Start();
			try
			{
				using (Transaction transaction = new Transaction(doc, "Create Preview Sections"))
				{
					transaction.Start();
					if (data.FrameSections != null)
					{
						foreach (EtabsSectionInfo frameSection in data.FrameSections)
						{
							bool flag;
							BuiltInCategory builtInCategory_ = ((flag = AhWjVnt3fXw(frameSection.Name)) ? BuiltInCategory.OST_StructuralColumns : BuiltInCategory.OST_StructuralFraming);
							FamilySymbol familySymbol = tWkjVMqenV6(doc, frameSection.Name, data.FrameSections, builtInCategory_, (!flag) ? options?.SelectedBeamFamily : options?.SelectedColumnFamily);
							if (familySymbol != null)
							{
								if (!familySymbol.IsActive)
								{
									familySymbol.Activate();
								}
								if (flag)
								{
									hKUTnCvFfI7gAEgnnvHr.ColumnCount++;
								}
								else
								{
									hKUTnCvFfI7gAEgnnvHr.BeamCount++;
								}
							}
						}
					}
					if (data.AreaSections != null)
					{
						WallType wallType = smfjVjCngG6(doc, options?.SelectedWallType);
						FloorType floorType = sKPjVcOi7nQ(doc, options?.SelectedFloorType);
						foreach (EtabsAreaSectionInfo mO5vY9LEYIM in data.AreaSections)
						{
							bool num = data.Areas?.Exists((EtabsAreaInfo a) => a.SectionName == mO5vY9LEYIM.Name && a.AreaType == "Wall") ?? false;
							bool flag2 = data.Areas?.Exists((EtabsAreaInfo a) => a.SectionName == mO5vY9LEYIM.Name && a.AreaType == "Floor") ?? false;
							if (num && wallType != null && mO5vY9LEYIM.Thickness > 0.0)
							{
								Y3DjVNuxivM(doc, mO5vY9LEYIM.Thickness, wallType);
								hKUTnCvFfI7gAEgnnvHr.WallCount++;
							}
							if (flag2 && floorType != null && mO5vY9LEYIM.Thickness > 0.0)
							{
								Md4jVTPvwI4(doc, mO5vY9LEYIM.Thickness, floorType);
								hKUTnCvFfI7gAEgnnvHr.FloorCount++;
							}
						}
					}
					transaction.Commit();
				}
				hKUTnCvFfI7gAEgnnvHr.Success = true;
				transactionGroup.Assimilate();
			}
			catch (Exception ex)
			{
				hKUTnCvFfI7gAEgnnvHr.Success = false;
				hKUTnCvFfI7gAEgnnvHr.Errors.Add("PreviewSections failed: " + ex.Message);
				transactionGroup.RollBack();
			}
		}
		return hKUTnCvFfI7gAEgnnvHr;
	}

	private bool AhWjVnt3fXw(string string_0)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			char c = string_0.TrimStart()[0];
			if (c == 'C')
			{
				return true;
			}
			return c == 'c';
		}
		return false;
	}

	public int PXmjVsWTTPx(Document document_0, List<EtabsGridInfo> list_0)
	{
		int num = 0;
		double num2 = double.MaxValue;
		double num3 = double.MinValue;
		double num4 = double.MaxValue;
		double num5 = double.MinValue;
		foreach (EtabsGridInfo item in list_0)
		{
			double val = kW9jVZ4JUKI(item.Coordinate);
			if (!(item.Direction == "X"))
			{
				num4 = Math.Min(num4, val);
				num5 = Math.Max(num5, val);
			}
			else
			{
				num2 = Math.Min(num2, val);
				num3 = Math.Max(num3, val);
			}
		}
		double num6 = kW9jVZ4JUKI(2.0);
		if (num2 == double.MaxValue)
		{
			num2 = 0.0;
			num3 = kW9jVZ4JUKI(10.0);
		}
		if (num4 == double.MaxValue)
		{
			num4 = 0.0;
			num5 = kW9jVZ4JUKI(10.0);
		}
		num2 -= num6;
		num3 += num6;
		num4 -= num6;
		num5 += num6;
		using Transaction transaction = new Transaction(document_0, "Import Grids");
		transaction.Start();
		HashSet<string> hashSet = (from Grid g in new FilteredElementCollector(document_0).OfClass(typeof(Grid))
			select g.Name).ToHashSet();
		foreach (EtabsGridInfo item2 in list_0)
		{
			try
			{
				if (!hashSet.Contains(item2.Name))
				{
					double num7 = kW9jVZ4JUKI(item2.Coordinate);
					Line line = ((item2.Direction == "X") ? Line.CreateBound(new XYZ(num7, num4, 0.0), new XYZ(num7, num5, 0.0)) : Line.CreateBound(new XYZ(num2, num7, 0.0), new XYZ(num3, num7, 0.0)));
					Grid grid = Grid.Create(document_0, line);
					if (grid != null)
					{
						grid.Name = item2.Name;
						num++;
					}
				}
				else
				{
					Log("Grid '" + item2.Name + "' da ton tai, bo qua.");
				}
			}
			catch (Exception ex)
			{
				Log("BuildGrids - " + item2.Name + ": " + ex.Message);
			}
		}
		transaction.Commit();
		return num;
	}

	public int MENjVHNcM42(Document document_0, List<EtabsStoryInfo> list_0)
	{
		int num = 0;
		USmjVDHw7nm.Clear();
		foreach (Level item in new FilteredElementCollector(document_0).OfClass(typeof(Level)).Cast<Level>().ToList())
		{
			double key = Math.Round(item.Elevation, 3);
			if (!USmjVDHw7nm.ContainsKey(key))
			{
				USmjVDHw7nm[key] = item;
			}
		}
		using Transaction transaction = new Transaction(document_0, "Import Levels");
		transaction.Start();
		foreach (EtabsStoryInfo item2 in list_0)
		{
			try
			{
				double num2 = kW9jVZ4JUKI(item2.Elevation);
				double key2 = Math.Round(num2, 3);
				if (!USmjVDHw7nm.ContainsKey(key2))
				{
					Level level = Level.Create(document_0, num2);
					if (level != null)
					{
						try
						{
							level.Name = item2.Name;
						}
						catch
						{
						}
						USmjVDHw7nm[key2] = level;
						num++;
					}
				}
				else
				{
					Log($"Level tai cao do {item2.Elevation}m da ton tai, bo qua.");
				}
			}
			catch (Exception ex)
			{
				Log("BuildLevels - " + item2.Name + ": " + ex.Message);
			}
		}
		transaction.Commit();
		return num;
	}

	public int paSjVUp7lPR(Document document_0, List<EtabsFrameInfo> list_0, List<EtabsSectionInfo> list_1, string string_0 = null)
	{
		int num = 0;
		using Transaction transaction = new Transaction(document_0, "Import Columns");
		transaction.Start();
		foreach (EtabsFrameInfo item in list_0)
		{
			try
			{
				FamilySymbol familySymbol = AaIjVe0is1B(document_0, item.SectionName, list_1, string_0);
				if (familySymbol != null)
				{
					if (!familySymbol.IsActive)
					{
						familySymbol.Activate();
					}
					double num2 = kW9jVZ4JUKI(Math.Min(item.Z1, item.Z2));
					double num3 = kW9jVZ4JUKI(Math.Max(item.Z1, item.Z2));
					Level level = PR8jV3Hd84a(num2);
					Level level2 = PR8jV3Hd84a(num3);
					if (level == null || level2 == null)
					{
						Log("Column " + item.Name + ": khong tim thay Level phu hop.");
						continue;
					}
					double x = kW9jVZ4JUKI(item.X1);
					double y = kW9jVZ4JUKI(item.Y1);
					XYZ location = new XYZ(x, y, num2);
					FamilyInstance familyInstance = document_0.Create.NewFamilyInstance(location, familySymbol, level, StructuralType.Column);
					if (familyInstance != null)
					{
						((Element)familyInstance).get_Parameter(BuiltInParameter.FAMILY_TOP_LEVEL_PARAM)?.Set(level2.Id);
						((Element)familyInstance).get_Parameter(BuiltInParameter.FAMILY_BASE_LEVEL_OFFSET_PARAM)?.Set(num2 - level.Elevation);
						((Element)familyInstance).get_Parameter(BuiltInParameter.FAMILY_TOP_LEVEL_OFFSET_PARAM)?.Set(num3 - level2.Elevation);
						num++;
					}
				}
				else
				{
					Log($"Column {item.Name}: khong tim thay FamilySymbol cho '{item.SectionName}'");
				}
			}
			catch (Exception ex)
			{
				Log("BuildColumns - " + item.Name + ": " + ex.Message);
			}
		}
		transaction.Commit();
		return num;
	}

	public int pUejVLXXhG7(Document document_0, List<EtabsAreaInfo> list_0, List<EtabsAreaSectionInfo> list_1, string string_0 = null)
	{
		int num = 0;
		using Transaction transaction = new Transaction(document_0, "Import Walls");
		transaction.Start();
		WallType wallType = smfjVjCngG6(document_0, string_0);
		foreach (EtabsAreaInfo iV3vFd0Uu5q in list_0)
		{
			try
			{
				if (iV3vFd0Uu5q.NumPoints < 2)
				{
					continue;
				}
				double num2 = iV3vFd0Uu5q.Z.Min();
				double num3 = iV3vFd0Uu5q.Z.Max() - num2;
				if (!(num3 >= 0.1))
				{
					continue;
				}
				double height = kW9jVZ4JUKI(num3);
				double num4 = kW9jVZ4JUKI(num2);
				Level level = PR8jV3Hd84a(num4);
				if (level == null)
				{
					continue;
				}
				WallType wallType2 = wallType;
				EtabsAreaSectionInfo etabsAreaSectionInfo = list_1?.FirstOrDefault((EtabsAreaSectionInfo s) => s.Name == iV3vFd0Uu5q.SectionName);
				if (etabsAreaSectionInfo != null && etabsAreaSectionInfo.Thickness > 0.0)
				{
					wallType2 = Y3DjVNuxivM(document_0, etabsAreaSectionInfo.Thickness, wallType);
				}
				if (wallType2 == null)
				{
					continue;
				}
				List<XYZ> list = new List<XYZ>();
				for (int num5 = 0; num5 < iV3vFd0Uu5q.NumPoints; num5++)
				{
					if (!(Math.Abs(iV3vFd0Uu5q.Z[num5] - num2) >= 0.01))
					{
						list.Add(new XYZ(kW9jVZ4JUKI(iV3vFd0Uu5q.X[num5]), kW9jVZ4JUKI(iV3vFd0Uu5q.Y[num5]), num4));
					}
				}
				if (list.Count < 2)
				{
					list.Clear();
					list.Add(new XYZ(kW9jVZ4JUKI(iV3vFd0Uu5q.X[0]), kW9jVZ4JUKI(iV3vFd0Uu5q.Y[0]), num4));
					list.Add(new XYZ(kW9jVZ4JUKI(iV3vFd0Uu5q.X[1]), kW9jVZ4JUKI(iV3vFd0Uu5q.Y[1]), num4));
				}
				for (int num6 = 0; num6 < list.Count - 1; num6++)
				{
					XYZ xYZ = list[num6];
					XYZ xYZ2 = list[num6 + 1];
					if (xYZ.DistanceTo(xYZ2) >= 0.01)
					{
						Line curve = Line.CreateBound(xYZ, xYZ2);
						if (Wall.Create(document_0, curve, wallType2.Id, level.Id, height, 0.0, flip: false, structural: true) != null)
						{
							num++;
						}
					}
				}
			}
			catch (Exception ex)
			{
				Log("BuildWalls - " + iV3vFd0Uu5q.Name + ": " + ex.Message);
			}
		}
		transaction.Commit();
		return num;
	}

	public int cN0jVCWoZCd(Document document_0, List<EtabsFrameInfo> list_0, List<EtabsSectionInfo> list_1, string string_0 = null)
	{
		int num = 0;
		using Transaction transaction = new Transaction(document_0, "Import Beams");
		transaction.Start();
		foreach (EtabsFrameInfo item in list_0)
		{
			try
			{
				FamilySymbol familySymbol = CdkjVlL4hTe(document_0, item.SectionName, list_1, string_0);
				if (familySymbol != null)
				{
					if (!familySymbol.IsActive)
					{
						familySymbol.Activate();
					}
					double double_ = kW9jVZ4JUKI(item.Z1);
					Level level = PR8jV3Hd84a(double_);
					if (level == null)
					{
						continue;
					}
					XYZ xYZ = new XYZ(kW9jVZ4JUKI(item.X1), kW9jVZ4JUKI(item.Y1), kW9jVZ4JUKI(item.Z1));
					XYZ xYZ2 = new XYZ(kW9jVZ4JUKI(item.X2), kW9jVZ4JUKI(item.Y2), kW9jVZ4JUKI(item.Z2));
					if (xYZ.DistanceTo(xYZ2) >= 0.01)
					{
						Line curve = Line.CreateBound(xYZ, xYZ2);
						if (document_0.Create.NewFamilyInstance(curve, familySymbol, level, StructuralType.Beam) != null)
						{
							num++;
						}
					}
					continue;
				}
				Log($"Beam {item.Name}: khong tim thay FamilySymbol cho '{item.SectionName}'");
			}
			catch (Exception ex)
			{
				Log("BuildBeams - " + item.Name + ": " + ex.Message);
			}
		}
		transaction.Commit();
		return num;
	}

	public int MJHjViXL56C(Document document_0, List<EtabsAreaInfo> list_0, List<EtabsAreaSectionInfo> list_1, string string_0 = null)
	{
		int num = 0;
		using Transaction transaction = new Transaction(document_0, "Import Floors");
		transaction.Start();
		FloorType floorType = sKPjVcOi7nQ(document_0, string_0);
		foreach (EtabsAreaInfo HqOvFtk3Xng in list_0)
		{
			try
			{
				if (HqOvFtk3Xng.NumPoints < 3)
				{
					continue;
				}
				double num2 = kW9jVZ4JUKI(HqOvFtk3Xng.Z[0]);
				Level level = PR8jV3Hd84a(num2);
				if (level == null)
				{
					continue;
				}
				FloorType floorType2 = floorType;
				EtabsAreaSectionInfo etabsAreaSectionInfo = list_1?.FirstOrDefault((EtabsAreaSectionInfo s) => s.Name == HqOvFtk3Xng.SectionName);
				if (etabsAreaSectionInfo != null && etabsAreaSectionInfo.Thickness > 0.0)
				{
					floorType2 = Md4jVTPvwI4(document_0, etabsAreaSectionInfo.Thickness, floorType);
				}
				if (floorType2 == null)
				{
					continue;
				}
				CurveLoop curveLoop = new CurveLoop();
				for (int num3 = 0; num3 < HqOvFtk3Xng.NumPoints; num3++)
				{
					int num4 = (num3 + 1) % HqOvFtk3Xng.NumPoints;
					XYZ xYZ = new XYZ(kW9jVZ4JUKI(HqOvFtk3Xng.X[num3]), kW9jVZ4JUKI(HqOvFtk3Xng.Y[num3]), num2);
					XYZ xYZ2 = new XYZ(kW9jVZ4JUKI(HqOvFtk3Xng.X[num4]), kW9jVZ4JUKI(HqOvFtk3Xng.Y[num4]), num2);
					if (xYZ.DistanceTo(xYZ2) >= 0.001)
					{
						curveLoop.Append(Line.CreateBound(xYZ, xYZ2));
					}
				}
				if (Floor.Create(document_0, new List<CurveLoop> { curveLoop }, floorType2.Id, level.Id) != null)
				{
					num++;
				}
			}
			catch (Exception ex)
			{
				Log("BuildFloors - " + HqOvFtk3Xng.Name + ": " + ex.Message);
			}
		}
		transaction.Commit();
		return num;
	}

	private FamilySymbol AaIjVe0is1B(Document document_0, string string_0, List<EtabsSectionInfo> list_0, string string_1 = null)
	{
		if (!V7cjVbUY7D8.TryGetValue("COL_" + string_0, out var value))
		{
			FamilySymbol familySymbol = tWkjVMqenV6(document_0, string_0, list_0, BuiltInCategory.OST_StructuralColumns, string_1);
			if (familySymbol != null)
			{
				V7cjVbUY7D8["COL_" + string_0] = familySymbol;
			}
			return familySymbol;
		}
		return value;
	}

	private FamilySymbol CdkjVlL4hTe(Document document_0, string string_0, List<EtabsSectionInfo> list_0, string string_1 = null)
	{
		if (!V7cjVbUY7D8.TryGetValue("BM_" + string_0, out var value))
		{
			FamilySymbol familySymbol = tWkjVMqenV6(document_0, string_0, list_0, BuiltInCategory.OST_StructuralFraming, string_1);
			if (familySymbol != null)
			{
				V7cjVbUY7D8["BM_" + string_0] = familySymbol;
			}
			return familySymbol;
		}
		return value;
	}

	private FamilySymbol tWkjVMqenV6(Document document_0, string string_0, List<EtabsSectionInfo> list_0, BuiltInCategory builtInCategory_0, string string_1 = null)
	{
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 0.0;
		EtabsSectionInfo etabsSectionInfo = list_0?.FirstOrDefault((EtabsSectionInfo s) => s.Name == string_0);
		if (etabsSectionInfo != null)
		{
			double_ = etabsSectionInfo.Width * 1000.0;
			double_2 = etabsSectionInfo.Height * 1000.0;
			double_3 = etabsSectionInfo.Diameter * 1000.0;
		}
		if (!(double_ > 0.0) && double_2 <= 0.0 && double_3 <= 0.0)
		{
			kPfjVREUURf(string_0, out double_, out double_2, out double_3);
		}
		if (double_ > 0.0 || !(double_2 <= 0.0) || !(double_3 <= 0.0))
		{
			double num = Mb6jVPDEv0I(double_);
			double num2 = Mb6jVPDEv0I(double_2);
			double num3 = Mb6jVPDEv0I(double_3);
			double num4 = Mb6jVPDEv0I(5.0);
			foreach (FamilySymbol item in new FilteredElementCollector(document_0).OfClass(typeof(FamilySymbol)).OfCategory(builtInCategory_0).Cast<FamilySymbol>()
				.ToList())
			{
				try
				{
					if (double_3 <= 0.0)
					{
						double num5 = d8HjVJMcW16(item, BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH);
						double num6 = d8HjVJMcW16(item, BuiltInParameter.STRUCTURAL_SECTION_COMMON_HEIGHT);
						if (!(num5 > 0.0))
						{
							Parameter parameter = item.LookupParameter("b");
							if (parameter != null && parameter.HasValue)
							{
								num5 = parameter.AsDouble();
							}
						}
						if (!(num6 > 0.0))
						{
							Parameter parameter2 = item.LookupParameter("h");
							if (parameter2 != null && parameter2.HasValue)
							{
								num6 = parameter2.AsDouble();
							}
						}
						if (!(Math.Abs(num5 - num) >= num4) && Math.Abs(num6 - num2) < num4)
						{
							return item;
						}
					}
					else if (Math.Abs(d8HjVJMcW16(item, BuiltInParameter.STRUCTURAL_SECTION_COMMON_DIAMETER) - num3) < num4)
					{
						return item;
					}
				}
				catch
				{
				}
			}
			return xCYjV9XZcvS(document_0, builtInCategory_0, double_, double_2, double_3, string_1);
		}
		return qlXjVmhqPvC(document_0, builtInCategory_0, string_1);
	}

	private FamilySymbol xCYjV9XZcvS(Document document_0, BuiltInCategory builtInCategory_0, double double_0, double double_1, double double_2, string string_0 = null)
	{
		try
		{
			FamilySymbol familySymbol = qlXjVmhqPvC(document_0, builtInCategory_0, string_0);
			if (familySymbol == null)
			{
				return null;
			}
			string bbCvYs159qn;
			if (!(double_2 > 0.0))
			{
				bbCvYs159qn = $"{double_0:0}x{double_1:0}";
			}
			else
			{
				bbCvYs159qn = $"D{double_2:0}";
			}
			FamilySymbol familySymbol2 = new FilteredElementCollector(document_0).OfClass(typeof(FamilySymbol)).OfCategory(builtInCategory_0).Cast<FamilySymbol>()
				.FirstOrDefault((FamilySymbol s) => s.Name == bbCvYs159qn);
			if (familySymbol2 == null)
			{
				if (familySymbol.Duplicate(bbCvYs159qn) is FamilySymbol familySymbol3)
				{
					if (double_2 <= 0.0)
					{
						double num = Mb6jVPDEv0I(double_0);
						double num2 = Mb6jVPDEv0I(double_1);
						bool flag = KqMjVxqRvLE(familySymbol3, BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH, num);
						bool flag2 = KqMjVxqRvLE(familySymbol3, BuiltInParameter.STRUCTURAL_SECTION_COMMON_HEIGHT, num2);
						if (!flag)
						{
							Parameter parameter = familySymbol3.LookupParameter("b");
							if (parameter != null && !parameter.IsReadOnly)
							{
								parameter.Set(num);
							}
						}
						if (!flag2)
						{
							Parameter parameter2 = familySymbol3.LookupParameter("h");
							if (parameter2 != null && !parameter2.IsReadOnly)
							{
								parameter2.Set(num2);
							}
						}
					}
					else
					{
						double double_3 = Mb6jVPDEv0I(double_2);
						KqMjVxqRvLE(familySymbol3, BuiltInParameter.STRUCTURAL_SECTION_COMMON_DIAMETER, double_3);
					}
					V7cjVbUY7D8[builtInCategory_0.ToString() + "_" + bbCvYs159qn] = familySymbol3;
					Log($"DuplicateAndSetDimensions: Tao type '{bbCvYs159qn}' tu '{familySymbol.Name}'");
					return familySymbol3;
				}
				return familySymbol;
			}
			V7cjVbUY7D8[builtInCategory_0.ToString() + "_" + bbCvYs159qn] = familySymbol2;
			return familySymbol2;
		}
		catch (Exception ex)
		{
			Log("DuplicateAndSetDimensions failed: " + ex.Message);
			return qlXjVmhqPvC(document_0, builtInCategory_0, string_0);
		}
	}

	private bool KqMjVxqRvLE(Element element_0, BuiltInParameter builtInParameter_0, double double_0)
	{
		Parameter parameter = element_0.get_Parameter(builtInParameter_0);
		if (parameter != null && !parameter.IsReadOnly)
		{
			parameter.Set(double_0);
			return true;
		}
		return false;
	}

	private FamilySymbol qlXjVmhqPvC(Document document_0, BuiltInCategory builtInCategory_0, string string_0 = null)
	{
		IEnumerable<FamilySymbol> source = new FilteredElementCollector(document_0).OfClass(typeof(FamilySymbol)).OfCategory(builtInCategory_0).Cast<FamilySymbol>();
		if (!string.IsNullOrEmpty(string_0))
		{
			FamilySymbol familySymbol = source.FirstOrDefault((FamilySymbol s) => s.FamilyName == string_0);
			if (familySymbol != null)
			{
				return familySymbol;
			}
		}
		return source.FirstOrDefault();
	}

	private WallType smfjVjCngG6(Document document_0, string string_0 = null)
	{
		IEnumerable<WallType> source = from WallType wt in new FilteredElementCollector(document_0).OfClass(typeof(WallType))
			where wt.Kind == WallKind.Basic
			select wt;
		if (!string.IsNullOrEmpty(string_0))
		{
			WallType wallType = source.FirstOrDefault((WallType wt) => wt.Name == string_0);
			if (wallType != null)
			{
				return wallType;
			}
		}
		return source.FirstOrDefault();
	}

	private WallType Y3DjVNuxivM(Document document_0, double double_0, WallType wallType_0)
	{
		double num = kW9jVZ4JUKI(double_0);
		double num2 = kW9jVZ4JUKI(0.005);
		foreach (WallType item in new FilteredElementCollector(document_0).OfClass(typeof(WallType)).Cast<WallType>().ToList())
		{
			try
			{
				if (Math.Abs(d8HjVJMcW16(item, BuiltInParameter.WALL_ATTR_WIDTH_PARAM) - num) >= num2)
				{
					continue;
				}
				return item;
			}
			catch
			{
			}
		}
		return wallType_0;
	}

	private FloorType sKPjVcOi7nQ(Document document_0, string string_0 = null)
	{
		IEnumerable<FloorType> source = new FilteredElementCollector(document_0).OfClass(typeof(FloorType)).Cast<FloorType>();
		if (!string.IsNullOrEmpty(string_0))
		{
			FloorType floorType = source.FirstOrDefault((FloorType ft) => ft.Name == string_0);
			if (floorType != null)
			{
				return floorType;
			}
		}
		return source.FirstOrDefault();
	}

	private FloorType Md4jVTPvwI4(Document document_0, double double_0, FloorType floorType_0)
	{
		double num = kW9jVZ4JUKI(double_0);
		double num2 = kW9jVZ4JUKI(0.005);
		foreach (FloorType item in new FilteredElementCollector(document_0).OfClass(typeof(FloorType)).Cast<FloorType>().ToList())
		{
			try
			{
				if (Math.Abs(d8HjVJMcW16(item, BuiltInParameter.FLOOR_ATTR_DEFAULT_THICKNESS_PARAM) - num) >= num2)
				{
					continue;
				}
				return item;
			}
			catch
			{
			}
		}
		return floorType_0;
	}

	private Level PR8jV3Hd84a(double double_0)
	{
		if (USmjVDHw7nm.Count == 0)
		{
			return null;
		}
		Level result = null;
		double num = double.MaxValue;
		foreach (KeyValuePair<double, Level> item in USmjVDHw7nm)
		{
			double num2 = Math.Abs(item.Key - double_0);
			if (num2 < num)
			{
				num = num2;
				result = item.Value;
			}
		}
		return result;
	}

	private double kW9jVZ4JUKI(double double_0)
	{
		return UnitUtils.ConvertToInternalUnits(double_0, UnitTypeId.Meters);
	}

	private double Mb6jVPDEv0I(double double_0)
	{
		return UnitUtils.ConvertToInternalUnits(double_0, UnitTypeId.Millimeters);
	}

	private void kPfjVREUURf(string string_0, out double double_0, out double double_1, out double double_2)
	{
		double_0 = 0.0;
		double_1 = 0.0;
		double_2 = 0.0;
		if (string.IsNullOrEmpty(string_0))
		{
			return;
		}
		Match match = Regex.Match(Regex.Replace(string_0, "^[A-Za-z]+", ""), "(\\d+)[xX](\\d+)");
		if (!match.Success)
		{
			Match match2 = Regex.Match(string_0, "[Dd](\\d+)");
			if (match2.Success)
			{
				double.TryParse(match2.Groups[1].Value, out double_2);
			}
		}
		else
		{
			double.TryParse(match.Groups[1].Value, out double_0);
			double.TryParse(match.Groups[2].Value, out double_1);
		}
	}

	private double d8HjVJMcW16(Element element_0, BuiltInParameter builtInParameter_0)
	{
		Parameter parameter = element_0.get_Parameter(builtInParameter_0);
		if (parameter == null || !parameter.HasValue)
		{
			return 0.0;
		}
		return parameter.AsDouble();
	}

	private static void Log(string message)
	{
		Trace.WriteLine("[RevitModelBuilder] " + message);
	}

	internal static bool K5VRpd6rZTpe7SUl0Gix()
	{
		return ddJx696r3fhSut6FBm6X == null;
	}
}
