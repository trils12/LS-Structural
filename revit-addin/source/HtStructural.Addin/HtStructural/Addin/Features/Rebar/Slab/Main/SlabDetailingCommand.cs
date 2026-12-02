using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Models;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Modeling.SteelConnection;
using HtStructural.Addin.Features.Rebar.Slab;
using HtStructural.Addin.Features.Setup.Management;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Rebar.Slab.Main;

using Parameter = Autodesk.Revit.DB.Parameter;

using Wall = Autodesk.Revit.DB.Wall;

[RibbonCommandAttribute(Name = "SlabDetailing", Text = "Thép Sàn", Tooltip = "Bố trí thép sàn tự động (Lớp dưới full, lớp trên L/4)", Panel = "Rebar", Order = 60)]
[Transaction(TransactionMode.Manual)]
public class SlabDetailingCommand : IExternalCommand
{
	private class g6tFZSZpuX4hUKM1jSP8 : ISelectionFilter
	{
		private static object dVSOfxXk8H73oWMYRGrf;

		public bool AllowElement(Element element_0)
		{
			if (!(element_0 is Floor))
			{
				Category category = element_0.Category;
				if (category == null || category.Id.bqynAg4Pog4() != -2001320)
				{
					Category category2 = element_0.Category;
					if (category2 == null || category2.Id.bqynAg4Pog4() != -2001330)
					{
						Category category3 = element_0.Category;
						if (category3 == null || category3.Id.bqynAg4Pog4() != -2000011)
						{
							Category category4 = element_0.Category;
							if (category4 != null)
							{
								return category4.Id.bqynAg4Pog4() == -2001300;
							}
							return false;
						}
					}
				}
			}
			return true;
		}

		public bool AllowReference(Reference reference_0, XYZ xyz_0)
		{
			return false;
		}

		internal static bool wiXnT5Xk58mIm379tV4d()
		{
			return dVSOfxXk8H73oWMYRGrf == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass20_0
	{
		public SlabDetailingSlab model;

		public SlabDetailingCommand mjqZtsi7s5b;

		public int E94ZtHgmyxO;

		private static _003C_003Ec__DisplayClass20_0 AHILZIXkFk65ZAHdJLDd;

		internal List<List<(double, double)>> eXwZtneY6Yp(IEnumerable<List<(double X, double Y)>> holes, SlabPanel owner, string source, out int removed)
		{
			removed = 0;
			List<List<(double, double)>> list = new List<List<(double, double)>>();
			if (holes != null)
			{
				foreach (List<(double, double)> d13ZtimrX1X in holes)
				{
					if (d13ZtimrX1X != null && d13ZtimrX1X.Count >= 3)
					{
						SlabPanel slabPanel2 = model.Panels.FirstOrDefault((SlabPanel other) => other != owner && (owner == null || Math.Abs(other.ElevationTop - owner.ElevationTop) <= 1.0) && mjqZtsi7s5b.z2cURxif0Be(other, d13ZtimrX1X));
						if (slabPanel2 != null)
						{
							removed++;
							E94ZtHgmyxO++;
							LogHelper.Log($"[PANEL TOPOLOGY] {source}: bo lo gia duoc {slabPanel2.Mark} lap day.");
						}
						else
						{
							list.Add(d13ZtimrX1X);
						}
					}
				}
				return list;
			}
			return list;
		}

		internal static bool m3KexTXkYLUmHWNpdUl8()
		{
			return AHILZIXkFk65ZAHdJLDd == null;
		}
	}

	private static object PlnURm162Ld;

	private static object TWIH6jwP1lKLrbHgy2lb;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		UIApplication application = externalCommandData_0.Application;
		UIDocument activeUIDocument = application.ActiveUIDocument;
		Document document = activeUIDocument.Document;
		if (PlnURm162Ld == null || !((UIElement)PlnURm162Ld).IsVisible)
		{
			try
			{
				LogHelper.Initialize(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HtStructural", "Logs"), $"SlabDetailing_{DateTime.Now:yyyyMMdd_HHmmss}.log");
				LogHelper.Log("--- Starting Slab Detailing Command ---");
				if (LicenseGuard.BjWnYDo19to(bool_1: true, bool_2: false, out var string_1))
				{
					activeUIDocument.RefreshActiveView();
					IList<Reference> list;
					try
					{
						list = activeUIDocument.Selection.PickObjects(ObjectType.Element, new g6tFZSZpuX4hUKM1jSP8(), "Chọn bản sàn và các dầm biên");
					}
					catch (Autodesk.Revit.Exceptions.OperationCanceledException)
					{
						return Result.Cancelled;
					}
					if (list == null || list.Count == 0)
					{
						return Result.Cancelled;
					}
					SlabDetailingModel slabDetailingModel = elIUPFvewby(document, list);
					if (slabDetailingModel.SlabList.Count == 0)
					{
						TaskDialog.Show(Strings.Common_Dialog_Error, "Không tìm thấy thông tin hình học của bản sàn. Vui lòng kiểm tra lại cấu kiện chọn.");
						return Result.Failed;
					}
					SlabDetailingViewModel gv6ZpzmL3sC = new SlabDetailingViewModel(document, slabDetailingModel);
					Stopwatch stopwatch = Stopwatch.StartNew();
					SlabDetailingWindow yvRZtVrGN0p = new SlabDetailingWindow();
					yvRZtVrGN0p.DataContext = gv6ZpzmL3sC;
					SlabDetailingExternalHandler slabDetailingExternalHandler = new SlabDetailingExternalHandler(gv6ZpzmL3sC);
					ExternalEvent externalEvent_ = ExternalEvent.Create(slabDetailingExternalHandler);
					yvRZtVrGN0p.vpAs0BPmEV7(slabDetailingExternalHandler, externalEvent_);
					LogHelper.Log($"COMMAND: Window Created. Time: {stopwatch.ElapsedMilliseconds}ms");
					yvRZtVrGN0p.Loaded += (object sender, RoutedEventArgs e) =>
					{
						LogHelper.Log("COMMAND: Model Initialized.");
						gv6ZpzmL3sC.PlanetCanvas = yvRZtVrGN0p.SlabCanvas;
						gv6ZpzmL3sC.UpdateCanvas();
					};
					WindowOwnerHelper.SetRevitOwner(yvRZtVrGN0p, application);
					yvRZtVrGN0p.Closed += (object? sender, EventArgs e) =>
					{
						if (PlnURm162Ld == yvRZtVrGN0p)
						{
							PlnURm162Ld = null;
						}
					};
					PlnURm162Ld = yvRZtVrGN0p;
					LogHelper.Log("COMMAND: Showing modeless window...");
					yvRZtVrGN0p.Show();
					return Result.Succeeded;
				}
				LicenseWarningWindow licenseWarningWindow = new LicenseWarningWindow(string_1);
				WindowOwnerHelper.SetRevitOwner(licenseWarningWindow, application);
				licenseWarningWindow.ShowDialog();
				if (licenseWarningWindow.OpenLicenseManagerRequested)
				{
					new LicenseManagerCommand().Execute(externalCommandData_0, ref string_0, elementSet_0);
				}
				return Result.Cancelled;
			}
			catch (Exception ex2)
			{
				LogHelper.Log("COMMAND: Fatal exception: " + ex2.Message);
				TaskDialog.Show("Lỗi Hệ Thống", ex2.ToString());
				string_0 = ex2.Message;
				return Result.Failed;
			}
		}
		((Window)PlnURm162Ld).Activate();
		return Result.Succeeded;
	}

	private SlabDetailingModel elIUPFvewby(Document document_0, IList<Reference> ilist_0)
	{
		SlabDetailingModel slabDetailingModel = new SlabDetailingModel();
		Dictionary<ElementId, List<Element>> dictionary = new Dictionary<ElementId, List<Element>>();
		new Dictionary<ElementId, List<FamilyInstance>>();
		List<FamilyInstance> list = new List<FamilyInstance>();
		List<FamilyInstance> list2 = new List<FamilyInstance>();
		List<Wall> list3 = new List<Wall>();
		foreach (Reference item2 in ilist_0)
		{
			Element element = document_0.GetElement(item2);
			if (element is Floor || element.Category.Id.bqynAg4Pog4() == -2001300)
			{
				ElementId elementId = element.LevelId;
				if (elementId == ElementId.InvalidElementId)
				{
					BoundingBoxXYZ boundingBoxXYZ = element.get_BoundingBox((View)null);
					if (boundingBoxXYZ != null)
					{
						double wtrZtMg5BFd = (boundingBoxXYZ.Min.Z + boundingBoxXYZ.Max.Z) / 2.0;
						Level level = (from Level l in new FilteredElementCollector(document_0).OfClass(typeof(Level))
							orderby Math.Abs(l.Elevation - wtrZtMg5BFd)
							select l).FirstOrDefault();
						if (level != null)
						{
							elementId = level.Id;
						}
					}
				}
				if (elementId != ElementId.InvalidElementId)
				{
					if (!dictionary.ContainsKey(elementId))
					{
						dictionary[elementId] = new List<Element>();
					}
					dictionary[elementId].Add(element);
				}
			}
			else if (!(element is FamilyInstance familyInstance))
			{
				if (element is Wall item)
				{
					list3.Add(item);
				}
			}
			else if (familyInstance.Category.Id.bqynAg4Pog4() != -2001320)
			{
				if (familyInstance.Category.Id.bqynAg4Pog4() == -2001330)
				{
					list2.Add(familyInstance);
				}
			}
			else
			{
				list.Add(familyInstance);
			}
		}
		foreach (KeyValuePair<ElementId, List<Element>> item3 in dictionary)
		{
			ElementId key = item3.Key;
			List<Element> value = item3.Value;
			Level level2 = document_0.GetElement(key) as Level;
			string name = level2.Name;
			BoundingBoxXYZ y2nZtcssk7J = null;
			foreach (Element item4 in value)
			{
				BoundingBoxXYZ boundingBoxXYZ2 = item4.get_BoundingBox((View)null);
				if (boundingBoxXYZ2 != null)
				{
					if (y2nZtcssk7J != null)
					{
						y2nZtcssk7J.Min = new XYZ(Math.Min(y2nZtcssk7J.Min.X, boundingBoxXYZ2.Min.X), Math.Min(y2nZtcssk7J.Min.Y, boundingBoxXYZ2.Min.Y), Math.Min(y2nZtcssk7J.Min.Z, boundingBoxXYZ2.Min.Z));
						y2nZtcssk7J.Max = new XYZ(Math.Max(y2nZtcssk7J.Max.X, boundingBoxXYZ2.Max.X), Math.Max(y2nZtcssk7J.Max.Y, boundingBoxXYZ2.Max.Y), Math.Max(y2nZtcssk7J.Max.Z, boundingBoxXYZ2.Max.Z));
					}
					else
					{
						y2nZtcssk7J = new BoundingBoxXYZ
						{
							Min = boundingBoxXYZ2.Min,
							Max = boundingBoxXYZ2.Max
						};
					}
				}
			}
			if (y2nZtcssk7J != null)
			{
				double num = 1.64;
				double z = 1.0;
				y2nZtcssk7J.Min -= new XYZ(num, num, z);
				y2nZtcssk7J.Max += new XYZ(num, num, z);
			}
			Func<Element, bool> OnyZtTtMRin = (Element e) =>
			{
				BoundingBoxXYZ boundingBoxXYZ4 = e.get_BoundingBox((View)null);
				if (boundingBoxXYZ4 == null || y2nZtcssk7J == null)
				{
					return false;
				}
				return boundingBoxXYZ4.Min.X <= y2nZtcssk7J.Max.X && boundingBoxXYZ4.Max.X >= y2nZtcssk7J.Min.X && boundingBoxXYZ4.Min.Y <= y2nZtcssk7J.Max.Y && !(boundingBoxXYZ4.Max.Y < y2nZtcssk7J.Min.Y) && boundingBoxXYZ4.Min.Z <= y2nZtcssk7J.Max.Z && boundingBoxXYZ4.Max.Z >= y2nZtcssk7J.Min.Z;
			};
			List<FamilyInstance> list4 = list.Where((FamilyInstance b) => OnyZtTtMRin(b)).ToList();
			List<FamilyInstance> ABXZt3mSmoK = list2.Where((FamilyInstance c) => OnyZtTtMRin(c)).ToList();
			List<Wall> list_ = list3.Where((Wall w) => OnyZtTtMRin(w)).ToList();
			if (y2nZtcssk7J != null)
			{
				try
				{
					BoundingBoxIntersectsFilter filter = new BoundingBoxIntersectsFilter(new Outline(y2nZtcssk7J.Min, y2nZtcssk7J.Max));
					List<FamilyInstance> list5 = (from FamilyInstance c in new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_StructuralColumns).OfClass(typeof(FamilyInstance)).WherePasses(filter)
						where !ABXZt3mSmoK.Any((FamilyInstance lc) => lc.Id == c.Id)
						select c).ToList();
					if (list5.Count > 0)
					{
						ABXZt3mSmoK.AddRange(list5);
					}
				}
				catch
				{
				}
			}
			LogHelper.Log($"Level {name}: Slabs={value.Count}");
			if (y2nZtcssk7J == null)
			{
				LogHelper.Log("  SlabUnionBox is NULL!");
			}
			else
			{
				LogHelper.Log($"  SlabUnionBox: {y2nZtcssk7J.Min} to {y2nZtcssk7J.Max}");
			}
			LogHelper.Log($"  Beams: {list4.Count} / {list.Count} (Intersected / Total)");
			LogHelper.Log($"  Columns: {ABXZt3mSmoK.Count} / {list2.Count}");
			foreach (FamilyInstance item5 in list)
			{
				if (!list4.Contains(item5))
				{
					BoundingBoxXYZ boundingBoxXYZ3 = ((Element)item5).get_BoundingBox((View)null);
					string value2 = ((boundingBoxXYZ3 == null) ? "NULL" : $"{boundingBoxXYZ3.Min} to {boundingBoxXYZ3.Max}");
					LogHelper.Log($"    SKIP Beam {item5.Id}: BBox={value2}");
				}
			}
			SlabDetailingSlab slabDetailingSlab2 = new SlabDetailingSlab
			{
				LevelName = name,
				LevelElevation = level2.Elevation,
				SlabElementIds = value.Select((Element e) => e.Id).ToList()
			};
			Parameter parameter = value[0].get_Parameter(BuiltInParameter.DOOR_NUMBER);
			object obj2;
			if (parameter != null)
			{
				obj2 = parameter.AsString();
				if (obj2 != null)
				{
					goto IL_0607;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = "S1";
			goto IL_0607;
			IL_0607:
			slabDetailingSlab2.Mark = (string)obj2;
			SlabDetailingSlab slabDetailingSlab3 = slabDetailingSlab2;
			KyFUPpsq2bg(value, list4, ABXZt3mSmoK, list_, slabDetailingSlab3);
			b43URsnV1cy(slabDetailingSlab3);
			if (slabDetailingSlab3.Panels.Count > 0)
			{
				slabDetailingSlab3.ReferenceElevationTop = slabDetailingSlab3.Panels.Max((SlabPanel p) => p.ElevationTop);
			}
			cBQUPYn79E5(slabDetailingSlab3);
			if (slabDetailingSlab3.Panels.Count > 0)
			{
				slabDetailingModel.SlabList.Add(slabDetailingSlab3);
			}
		}
		if (slabDetailingModel.SlabList.Count > 0)
		{
			slabDetailingModel.SelectedSlab = slabDetailingModel.SlabList[0];
		}
		return slabDetailingModel;
	}

	private void cBQUPYn79E5(SlabDetailingSlab slabDetailingSlab_0)
	{
		slabDetailingSlab_0.RebarSets.Add(new SlabRebarSetItem
		{
			Layer = SlabRebarLayer.Bottom,
			Direction = "X",
			Diameter = "D10",
			Spacing = 150.0
		});
		slabDetailingSlab_0.RebarSets.Add(new SlabRebarSetItem
		{
			Layer = SlabRebarLayer.Bottom,
			Direction = "Y",
			Diameter = "D10",
			Spacing = 150.0
		});
		slabDetailingSlab_0.RebarSets.Add(new SlabRebarSetItem
		{
			Layer = SlabRebarLayer.Top,
			Direction = "X",
			Diameter = "D10",
			Spacing = 150.0
		});
		slabDetailingSlab_0.RebarSets.Add(new SlabRebarSetItem
		{
			Layer = SlabRebarLayer.Top,
			Direction = "Y",
			Diameter = "D10",
			Spacing = 150.0
		});
		slabDetailingSlab_0.RebarSets.Add(new SlabRebarSetItem
		{
			Layer = SlabRebarLayer.TopAdd,
			Direction = "X",
			Diameter = "D10",
			Spacing = 150.0
		});
		slabDetailingSlab_0.RebarSets.Add(new SlabRebarSetItem
		{
			Layer = SlabRebarLayer.TopAdd,
			Direction = "Y",
			Diameter = "D10",
			Spacing = 150.0
		});
	}

	private List<double> dtQUPds7PeN(List<double> list_0, double double_0)
	{
		if (list_0.Count > 1)
		{
			List<double> list = new List<double> { list_0[0] };
			for (int i = 1; i < list_0.Count; i++)
			{
				if (!(list_0[i] - list.Last() <= double_0))
				{
					list.Add(list_0[i]);
				}
			}
			return list;
		}
		return list_0;
	}

	private void KyFUPpsq2bg(List<Element> list_0, List<FamilyInstance> list_1, List<FamilyInstance> list_2, List<Wall> list_3, SlabDetailingSlab slabDetailingSlab_0)
	{
		slabDetailingSlab_0.BoundaryLoops.Clear();
		slabDetailingSlab_0.SlabCoverageRegions.Clear();
		slabDetailingSlab_0.BoundaryVertices.Clear();
		slabDetailingSlab_0.HoleVertices.Clear();
		slabDetailingSlab_0.IgnoredOpeningVertices.Clear();
		slabDetailingSlab_0.Panels.Clear();
		slabDetailingSlab_0.BeamGeometries.Clear();
		if (list_0.Count == 0)
		{
			return;
		}
		LogHelper.Log($"Processing {list_0.Count} slabs/foundations as a unified system.");
		double num = 0.7;
		try
		{
			double num2 = 0.0;
			XYZ xYZ = XYZ.BasisZ;
			foreach (Element item3 in list_0)
			{
				foreach (Solid item4 in SlabGeometryHelper.V9KnF9ORWXd(item3))
				{
					if (item4 == null)
					{
						continue;
					}
					foreach (Face face in item4.Faces)
					{
						if (face is PlanarFace planarFace && planarFace.FaceNormal.Z > 0.7)
						{
							double area = planarFace.Area;
							if (area > num2)
							{
								num2 = area;
								xYZ = planarFace.FaceNormal;
							}
						}
					}
					item4.Dispose();
				}
			}
			if (Math.Abs(xYZ.Z) > 0.999)
			{
				num = 0.99;
			}
			LogHelper.Log($"Slab system normal detection: MainNormal.Z={xYZ.Z:F4}, requiredNormalZ={num}");
		}
		catch (Exception ex)
		{
			LogHelper.Log("Error detecting slab system normal: " + ex.Message);
		}
		double num3 = 0.0;
		bool flag = false;
		double num4 = 0.0;
		List<(Solid, bool, double, double, double)> list = new List<(Solid, bool, double, double, double)>();
		try
		{
			foreach (Element item5 in list_0)
			{
				bool item = false;
				double num5 = 0.0;
				double num6 = 0.0;
				double item2 = 0.0;
				if (!(item5 is Floor { FloorType: var floorType } floor))
				{
					Parameter parameter = item5.get_Parameter(BuiltInParameter.STRUCTURAL_FOUNDATION_THICKNESS);
					if (parameter != null)
					{
						num5 = parameter.AsDouble().swCnd3aqcXu();
						num4 = Math.Max(num4, num5);
					}
					Parameter parameter2 = item5.get_Parameter(BuiltInParameter.STRUCTURAL_ELEVATION_AT_TOP);
					Parameter parameter3 = item5.get_Parameter(BuiltInParameter.STRUCTURAL_ELEVATION_AT_BOTTOM);
					if (parameter2 != null)
					{
						num6 = parameter2.AsDouble().swCnd3aqcXu();
					}
					if (parameter3 != null)
					{
						item2 = parameter3.AsDouble().swCnd3aqcXu();
					}
				}
				else
				{
					if (floorType != null)
					{
						CompoundStructure compoundStructure = floorType.GetCompoundStructure();
						if (compoundStructure != null)
						{
							num5 = compoundStructure.GetWidth().swCnd3aqcXu();
						}
					}
					num4 = Math.Max(num4, num5);
					Parameter parameter4 = ((Element)floor).get_Parameter(BuiltInParameter.FLOOR_HEIGHTABOVELEVEL_PARAM);
					if (parameter4 != null && parameter4.AsDouble() < -0.003)
					{
						item = true;
					}
					Parameter parameter5 = ((Element)floor).get_Parameter(BuiltInParameter.STRUCTURAL_ELEVATION_AT_TOP);
					Parameter parameter6 = ((Element)floor).get_Parameter(BuiltInParameter.STRUCTURAL_ELEVATION_AT_BOTTOM);
					if (parameter5 != null)
					{
						num6 = parameter5.AsDouble().swCnd3aqcXu();
					}
					if (parameter6 != null)
					{
						item2 = parameter6.AsDouble().swCnd3aqcXu();
					}
				}
				foreach (Solid item6 in SlabGeometryHelper.V9KnF9ORWXd(item5))
				{
					if (item6 == null || !(item6.Volume >= 0.001))
					{
						item6?.Dispose();
						continue;
					}
					list.Add((item6, item, num5, num6, item2));
					foreach (Face face2 in item6.Faces)
					{
						if (!(face2 is PlanarFace planarFace2) || !(planarFace2.FaceNormal.Z >= num))
						{
							continue;
						}
						if (!flag || planarFace2.Origin.Z > num3)
						{
							num3 = planarFace2.Origin.Z;
							flag = true;
						}
						List<List<(double, double)>> list2 = new List<List<(double, double)>>();
						foreach (CurveLoop edgesAsCurveLoop in planarFace2.GetEdgesAsCurveLoops())
						{
							List<(double, double)> list3 = new List<(double, double)>();
							foreach (Curve item7 in edgesAsCurveLoop)
							{
								list3.AddRange(ki3URl7x5k5(item7, 0.0, 0.0));
							}
							if (list3.Count >= 3 && sb7URLm4oiO(list3) >= 1000.0)
							{
								list2.Add(list3);
							}
						}
						if (list2.Count == 0)
						{
							continue;
						}
						double[] array = new double[list2.Count];
						for (int i = 0; i < list2.Count; i++)
						{
							array[i] = sb7URLm4oiO(list2[i]);
						}
						for (int j = 0; j < list2.Count; j++)
						{
							List<(double, double)> list4 = list2[j];
							bool flag2 = false;
							for (int k = 0; k < list2.Count; k++)
							{
								if (j != k && !(array[k] <= array[j]) && SlabGeometryHelper.mLLnF6i8R1h(list4[0].Item1, list4[0].Item2, list2[k]))
								{
									flag2 = true;
									break;
								}
							}
							if (!flag2)
							{
								slabDetailingSlab_0.BoundaryLoops.Add(list4);
								SlabCoverageRegion slabCoverageRegion = new SlabCoverageRegion
								{
									ElevationTop = num6,
									BoundaryVertices = list4.ToList()
								};
								for (int l = 0; l < list2.Count; l++)
								{
									if (l != j && !(array[l] >= array[j]))
									{
										List<(double, double)> list5 = list2[l];
										if (SlabGeometryHelper.mLLnF6i8R1h(list5[0].Item1, list5[0].Item2, list4))
										{
											slabCoverageRegion.HoleVertices.Add(list5.ToList());
										}
									}
								}
								slabDetailingSlab_0.SlabCoverageRegions.Add(slabCoverageRegion);
							}
							else
							{
								slabDetailingSlab_0.HoleVertices.Add(list4);
							}
						}
					}
				}
			}
			if (list.Count != 0)
			{
				slabDetailingSlab_0.Thickness = num4;
				LogHelper.Log($"Geometry extraction finished: {slabDetailingSlab_0.BoundaryLoops.Count} boundary loops tracked.");
				if (slabDetailingSlab_0.BoundaryLoops.Count == 0)
				{
					return;
				}
				double num7 = slabDetailingSlab_0.BoundaryLoops.Min((List<(double X, double Y)> source) => source.Min(((double X, double Y) v) => v.X));
				double num8 = slabDetailingSlab_0.BoundaryLoops.Max((List<(double X, double Y)> source) => source.Max(((double X, double Y) v) => v.X));
				double num9 = slabDetailingSlab_0.BoundaryLoops.Min((List<(double X, double Y)> source) => source.Min(((double X, double Y) v) => v.Y));
				double num10 = slabDetailingSlab_0.BoundaryLoops.Max((List<(double X, double Y)> source) => source.Max(((double X, double Y) v) => v.Y));
				slabDetailingSlab_0.Length = num8 - num7;
				slabDetailingSlab_0.Width = num10 - num9;
				slabDetailingSlab_0.BasePoint = new XYZ(num7.UkxndTOb2wG(), num9.UkxndTOb2wG(), num3);
				double gwnZtbSrgoq = num7;
				double aYZZtvHQqfA = num9;
				for (int num11 = 0; num11 < slabDetailingSlab_0.BoundaryLoops.Count; num11++)
				{
					slabDetailingSlab_0.BoundaryLoops[num11] = slabDetailingSlab_0.BoundaryLoops[num11].Select(((double X, double Y) v) => (v.X - gwnZtbSrgoq, v.Y - aYZZtvHQqfA)).ToList();
				}
				for (int num12 = 0; num12 < slabDetailingSlab_0.HoleVertices.Count; num12++)
				{
					slabDetailingSlab_0.HoleVertices[num12] = slabDetailingSlab_0.HoleVertices[num12].Select(((double X, double Y) v) => (v.X - gwnZtbSrgoq, v.Y - aYZZtvHQqfA)).ToList();
				}
				foreach (SlabCoverageRegion slabCoverageRegion in slabDetailingSlab_0.SlabCoverageRegions)
				{
					slabCoverageRegion.BoundaryVertices = slabCoverageRegion.BoundaryVertices.Select(((double X, double Y) v) => (v.X - gwnZtbSrgoq, v.Y - aYZZtvHQqfA)).ToList();
					for (int num13 = 0; num13 < slabCoverageRegion.HoleVertices.Count; num13++)
					{
						slabCoverageRegion.HoleVertices[num13] = slabCoverageRegion.HoleVertices[num13].Select(((double X, double Y) v) => (v.X - gwnZtbSrgoq, v.Y - aYZZtvHQqfA)).ToList();
					}
				}
				slabDetailingSlab_0.BoundaryVertices = new List<(double, double)>
				{
					(0.0, 0.0),
					(slabDetailingSlab_0.Length, 0.0),
					(slabDetailingSlab_0.Length, slabDetailingSlab_0.Width),
					(0.0, slabDetailingSlab_0.Width)
				};
				ed0URn1QoJP(list, list_1, list_2, list_3, slabDetailingSlab_0, num3, num);
				try
				{
					HashSet<int> W6NZt6KPAnb = new HashSet<int> { -2000996, -2000898, -2000897, -2000899 };
					List<Opening> list6 = (from Opening o in new FilteredElementCollector(list_0[0].Document).OfClass(typeof(Opening))
						where o.Category != null && W6NZt6KPAnb.Contains(o.Category.Id.bqynAg4Pog4())
						select o).ToList();
					LogHelper.Log($"Found {list6.Count} horizontal Openings (Shaft/Floor/Roof/Ceiling) in document.");
					double num14 = double.MaxValue;
					double num15 = double.MinValue;
					foreach (Element item8 in list_0)
					{
						BoundingBoxXYZ boundingBoxXYZ = item8.get_BoundingBox((View)null);
						if (boundingBoxXYZ != null)
						{
							if (!(boundingBoxXYZ.Min.Z >= num14))
							{
								num14 = boundingBoxXYZ.Min.Z;
							}
							if (boundingBoxXYZ.Max.Z > num15)
							{
								num15 = boundingBoxXYZ.Max.Z;
							}
						}
					}
					double num16 = Math.Max(num4, 50.0).UkxndTOb2wG();
					foreach (Opening item9 in list6)
					{
						BoundingBoxXYZ boundingBoxXYZ2 = ((Element)item9).get_BoundingBox((View)null);
						if (boundingBoxXYZ2 == null || num14 > num15)
						{
							continue;
						}
						if (!(boundingBoxXYZ2.Min.Z <= num15 + num16) || !(boundingBoxXYZ2.Max.Z >= num14 - num16))
						{
							LogHelper.Log($"  [OPENING SKIP] Id={item9.Id}: khong giao cao do he san.");
							continue;
						}
						foreach (List<(double, double)> GBQZt0MXJnJ in SlabGeometryHelper.RcWnF0txMoQ(item9, gwnZtbSrgoq, aYZZtvHQqfA))
						{
							if (LiPURVCgs7A(GBQZt0MXJnJ, slabDetailingSlab_0.BoundaryLoops))
							{
								slabDetailingSlab_0.IgnoredOpeningVertices.Add(GBQZt0MXJnJ);
								bool value;
								if (!(value = slabDetailingSlab_0.HoleVertices.Any((List<(double X, double Y)> h) => SlabGeometryHelper.niunFX1X3Lb(h, GBQZt0MXJnJ))))
								{
									slabDetailingSlab_0.HoleVertices.Add(GBQZt0MXJnJ);
								}
								foreach (SlabPanel panel in slabDetailingSlab_0.Panels)
								{
									if (SlabGeometryHelper.mLLnF6i8R1h(GBQZt0MXJnJ[0].Item1, GBQZt0MXJnJ[0].Item2, panel.BoundaryVertices) && !panel.HoleVertices.Any((List<(double X, double Y)> h) => SlabGeometryHelper.niunFX1X3Lb(h, GBQZt0MXJnJ)))
									{
										panel.HoleVertices.Add(GBQZt0MXJnJ);
									}
								}
								LogHelper.Log($"  [OPENING ADDED] Id={item9.Id}, Vertices={GBQZt0MXJnJ.Count}, Size={SlabGeometryHelper.duMnFrMNSX2(GBQZt0MXJnJ):F0}mm, DupOfSlabHole={value}");
							}
							else
							{
								LogHelper.Log($"  [OPENING SKIP] Id={item9.Id}: nam ngoai bien san.");
							}
						}
					}
				}
				catch (Exception ex2)
				{
					LogHelper.Log("Error processing openings: " + ex2.Message);
				}
				try
				{
					cJHUPtsEGwS(list_0[0].Document, slabDetailingSlab_0, gwnZtbSrgoq, aYZZtvHQqfA);
				}
				catch (Exception ex3)
				{
					LogHelper.Log("Error processing grids: " + ex3.Message);
				}
				l0UURM1kcV1(slabDetailingSlab_0);
				tDgUR9wrrQo(slabDetailingSlab_0);
			}
			else
			{
				LogHelper.Log("Error: Could not extract any valid solids from selected slabs.");
			}
		}
		finally
		{
			foreach (var item10 in list)
			{
				item10.Item1?.Dispose();
			}
			list.Clear();
		}
	}

	private void cJHUPtsEGwS(Document document_0, SlabDetailingSlab slabDetailingSlab_0, double double_0, double double_1)
	{
		slabDetailingSlab_0.Grids.Clear();
		List<Grid> list = new FilteredElementCollector(document_0).OfClass(typeof(Grid)).Cast<Grid>().ToList();
		if (list.Count != 0)
		{
			double num = 0.0;
			double length = slabDetailingSlab_0.Length;
			double num2 = 0.0;
			double width = slabDetailingSlab_0.Width;
			int num3 = 0;
			foreach (Grid item in list)
			{
				if (item.Curve is Line line)
				{
					XYZ endPoint = line.GetEndPoint(0);
					XYZ endPoint2 = line.GetEndPoint(1);
					double double_2 = endPoint.X.swCnd3aqcXu() - double_0;
					double double_3 = endPoint.Y.swCnd3aqcXu() - double_1;
					double double_4 = endPoint2.X.swCnd3aqcXu() - double_0;
					double double_5 = endPoint2.Y.swCnd3aqcXu() - double_1;
					if (JlnUPzRAelp(ref double_2, ref double_3, ref double_4, ref double_5, num - 2000.0, num2 - 2000.0, length + 2000.0, width + 2000.0))
					{
						slabDetailingSlab_0.Grids.Add(new SlabGridLine
						{
							Name = (item.Name ?? ""),
							X1 = double_2,
							Y1 = double_3,
							X2 = double_4,
							Y2 = double_5
						});
						num3++;
					}
				}
			}
			LogHelper.Log($"Grids: {num3}/{list.Count} truc duoc dua vao canvas.");
		}
		else
		{
			LogHelper.Log("Grids: khong tim thay truc nao trong mo hinh.");
		}
	}

	private static bool JlnUPzRAelp(ref double double_0, ref double double_1, ref double double_2, ref double double_3, double double_4, double double_5, double double_6, double double_7)
	{
		double num = double_2 - double_0;
		double num2 = double_3 - double_1;
		double num3 = 0.0;
		double num4 = 1.0;
		double[] array = new double[4]
		{
			0.0 - num,
			num,
			0.0 - num2,
			num2
		};
		double[] array2 = new double[4]
		{
			double_0 - double_4,
			double_6 - double_0,
			double_1 - double_5,
			double_7 - double_1
		};
		for (int i = 0; i < 4; i++)
		{
			if (Math.Abs(array[i]) >= 1E-09)
			{
				double num5 = array2[i] / array[i];
				if (array[i] >= 0.0)
				{
					if (!(num5 >= num3))
					{
						return false;
					}
					if (!(num5 >= num4))
					{
						num4 = num5;
					}
				}
				else
				{
					if (!(num5 <= num4))
					{
						return false;
					}
					if (num5 > num3)
					{
						num3 = num5;
					}
				}
			}
			else if (array2[i] < 0.0)
			{
				return false;
			}
		}
		double num6 = double_0 + num3 * num;
		double num7 = double_1 + num3 * num2;
		double num8 = double_0 + num4 * num;
		double num9 = double_1 + num4 * num2;
		double_0 = num6;
		double_1 = num7;
		double_2 = num8;
		double_3 = num9;
		return true;
	}

	private static bool LiPURVCgs7A(List<(double, double)> list_0, List<List<(double, double)>> list_1)
	{
		if (list_0 == null || list_0.Count < 3 || list_1 == null)
		{
			return false;
		}
		double double_ = list_0.Average(((double X, double Y) p) => p.X);
		double double_2 = list_0.Average(((double X, double Y) p) => p.Y);
		foreach (List<(double, double)> item in list_1)
		{
			if (item == null || item.Count < 3)
			{
				continue;
			}
			if (!SlabGeometryHelper.mLLnF6i8R1h(double_, double_2, item))
			{
				foreach (var item2 in list_0)
				{
					if (SlabGeometryHelper.mLLnF6i8R1h(item2.Item1, item2.Item2, item))
					{
						return true;
					}
				}
				foreach (var item3 in item)
				{
					if (SlabGeometryHelper.mLLnF6i8R1h(item3.Item1, item3.Item2, list_0))
					{
						return true;
					}
				}
				continue;
			}
			return true;
		}
		return false;
	}

	private void ed0URn1QoJP(List<(Solid, bool, double, double, double)> list_0, List<FamilyInstance> list_1, List<FamilyInstance> list_2, List<Wall> list_3, SlabDetailingSlab slabDetailingSlab_0, double double_0, double double_1)
	{
		double cNaZpq7JoqJ = slabDetailingSlab_0.BasePoint.X.swCnd3aqcXu();
		double xffZpggVfxk = slabDetailingSlab_0.BasePoint.Y.swCnd3aqcXu();
		List<Solid> De8ZpaODrY3 = new List<Solid>();
		slabDetailingSlab_0.BeamGeometries.Clear();
		slabDetailingSlab_0.ColumnGeometries.Clear();
		slabDetailingSlab_0.WallGeometries.Clear();
		try
		{
			Action<Element, List<List<(double, double)>>, string> action = (Element elem, List<List<(double X, double Y)>> targetList, string typeName) =>
			{
				if (elem is FamilyInstance familyInstance && familyInstance.Category.Id.bqynAg4Pog4() == -2001320 && familyInstance.Location is LocationCurve locationCurve && locationCurve.Curve != null)
				{
					XYZ endPoint = locationCurve.Curve.GetEndPoint(0);
					XYZ endPoint2 = locationCurve.Curve.GetEndPoint(1);
					double num11 = Math.Abs(endPoint.Z - endPoint2.Z).swCnd3aqcXu();
					if (num11 > 200.0)
					{
						double num12 = Math.Min(endPoint.Z, endPoint2.Z);
						if (Math.Max(endPoint.Z, endPoint2.Z) > double_0 + 1.0 && num12 < double_0 - 1.0)
						{
							LogHelper.Log($"      -> Ignore Sloped Beam {elem.Id} crossing flat slab: deltaZ={num11:F0}mm, Elev={double_0.swCnd3aqcXu():F0}mm");
							return;
						}
					}
				}
				bool flag = false;
				List<Solid> list4 = SlabGeometryHelper.V9KnF9ORWXd(elem);
				try
				{
					foreach (Solid item2 in list4)
					{
						if (item2 == null || !(item2.Volume >= 0.0001))
						{
							item2?.Dispose();
						}
						else
						{
							try
							{
								foreach (Face face in item2.Faces)
								{
									if (face is PlanarFace planarFace2 && Math.Abs(planarFace2.FaceNormal.Z) > 0.5)
									{
										CurveLoop curveLoop3 = (from l in planarFace2.GetEdgesAsCurveLoops()
											orderby l.GetExactLength() descending
											select l).FirstOrDefault();
										if (curveLoop3 != null)
										{
											List<(double, double)> list5 = new List<(double, double)>();
											foreach (Curve item3 in curveLoop3)
											{
												list5.AddRange(ki3URl7x5k5(item3, cNaZpq7JoqJ, xffZpggVfxk));
											}
											targetList.Add(list5);
											flag = true;
										}
									}
								}
								if (item2.GetBoundingBox() != null)
								{
									foreach (PlanarFace item4 in (from Face f in item2.Faces
										where f is PlanarFace planarFace3 && planarFace3.FaceNormal.Z > 0.9
										select f).Cast<PlanarFace>())
									{
										try
										{
											IList<CurveLoop> edgesAsCurveLoops2 = item4.GetEdgesAsCurveLoops();
											if (edgesAsCurveLoops2.Count > 0)
											{
												Solid solid6 = GeometryCreationUtilities.CreateExtrusionGeometry(edgesAsCurveLoops2, XYZ.BasisZ, 10000.0);
												if (solid6 != null)
												{
													Solid solid7 = SolidUtils.CreateTransformed(solid6, Transform.CreateTranslation(XYZ.BasisZ.Negate() * 5000.0));
													solid6.Dispose();
													if (solid7 != null)
													{
														De8ZpaODrY3.Add(solid7);
													}
												}
											}
										}
										catch
										{
										}
									}
								}
							}
							finally
							{
								item2.Dispose();
							}
						}
					}
					if (!flag && elem is FamilyInstance familyInstance2 && familyInstance2.Category.Id.bqynAg4Pog4() == -2001320 && familyInstance2.Location is LocationCurve locationCurve2 && locationCurve2.Curve != null)
					{
						double num13 = 0.0;
						Parameter parameter = ((Element)familyInstance2).get_Parameter(BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH);
						if (parameter == null || !parameter.HasValue)
						{
							Element element = elem.Document.GetElement(familyInstance2.GetTypeId());
							if (element != null)
							{
								parameter = element.get_Parameter(BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH);
								if (parameter == null || !parameter.HasValue)
								{
									parameter = element.LookupParameter("b");
									if (parameter == null)
									{
										parameter = element.LookupParameter("Width");
									}
									if (parameter == null)
									{
										parameter = element.LookupParameter("Rộng");
									}
									if (parameter != null && parameter.HasValue)
									{
										num13 = parameter.AsDouble().swCnd3aqcXu();
									}
								}
								else
								{
									num13 = parameter.AsDouble().swCnd3aqcXu();
								}
							}
						}
						else
						{
							num13 = parameter.AsDouble().swCnd3aqcXu();
						}
						if (num13 > 0.0)
						{
							try
							{
								double num14 = num13.UkxndTOb2wG() / 2.0;
								Curve curve = locationCurve2.Curve;
								Curve curve_ = curve.CreateOffset(num14, XYZ.BasisZ);
								Curve curve_2 = curve.CreateOffset(0.0 - num14, XYZ.BasisZ);
								List<(double, double)> list6 = new List<(double, double)>();
								list6.AddRange(ki3URl7x5k5(curve_, cNaZpq7JoqJ, xffZpggVfxk));
								List<(double, double)> list7 = ki3URl7x5k5(curve_2, cNaZpq7JoqJ, xffZpggVfxk);
								list7.Reverse();
								list6.AddRange(list7);
								if (sb7URLm4oiO(list6) > 5000.0)
								{
									targetList.Add(list6);
									flag = true;
									LogHelper.Log($"      -> Added CURVED geometry from LocationCurve for Beam {elem.Id} (Width={num13:F0})");
								}
							}
							catch (Exception ex)
							{
								LogHelper.Log($"      -> Failed LocationCurve fallback for Beam {elem.Id}: {ex.Message}");
							}
						}
					}
					if (!flag)
					{
						BoundingBoxXYZ boundingBoxXYZ = elem.get_BoundingBox((View)null);
						if (boundingBoxXYZ != null)
						{
							List<(double, double)> item = new List<(double, double)>
							{
								(boundingBoxXYZ.Min.X.swCnd3aqcXu() - cNaZpq7JoqJ, boundingBoxXYZ.Min.Y.swCnd3aqcXu() - xffZpggVfxk),
								(boundingBoxXYZ.Max.X.swCnd3aqcXu() - cNaZpq7JoqJ, boundingBoxXYZ.Min.Y.swCnd3aqcXu() - xffZpggVfxk),
								(boundingBoxXYZ.Max.X.swCnd3aqcXu() - cNaZpq7JoqJ, boundingBoxXYZ.Max.Y.swCnd3aqcXu() - xffZpggVfxk),
								(boundingBoxXYZ.Min.X.swCnd3aqcXu() - cNaZpq7JoqJ, boundingBoxXYZ.Max.Y.swCnd3aqcXu() - xffZpggVfxk)
							};
							targetList.Add(item);
							LogHelper.Log($"      -> Added FALLBACK geometry from BoundingBox for {typeName} {elem.Id}");
						}
					}
				}
				catch (Exception ex2)
				{
					LogHelper.Log($"    Error processing {typeName} {elem.Id}: {ex2.Message}");
				}
			};
			foreach (FamilyInstance item5 in list_1)
			{
				action(item5, slabDetailingSlab_0.BeamGeometries, "Beam");
			}
			foreach (FamilyInstance item6 in list_2)
			{
				action(item6, slabDetailingSlab_0.ColumnGeometries, "Column");
			}
			foreach (Wall item7 in list_3)
			{
				action(item7, slabDetailingSlab_0.WallGeometries, "Wall");
			}
			foreach (var (solid, isSunken, num, value, value2) in list_0)
			{
				if (solid == null)
				{
					continue;
				}
				Solid solid2 = null;
				try
				{
					Solid solid3 = solid;
					Solid solid4 = null;
					foreach (Solid item8 in De8ZpaODrY3)
					{
						try
						{
							Solid solid5 = BooleanOperationsUtils.ExecuteBooleanOperation(solid3, item8, BooleanOperationsType.Difference);
							if (solid5 != null && solid5.Volume > 0.0001)
							{
								if (solid4 != null)
								{
									solid4.Dispose();
								}
								solid3 = solid5;
								solid4 = solid5;
							}
						}
						catch
						{
						}
					}
					solid2 = solid3;
					if (solid2 == null)
					{
						continue;
					}
					IList<Solid> list;
					try
					{
						list = SolidUtils.SplitVolumes(solid2);
					}
					catch
					{
						list = new List<Solid> { solid2 };
					}
					foreach (Solid item9 in list)
					{
						if (item9 == null || item9.Volume < 0.0001)
						{
							continue;
						}
						BoundingBoxXYZ boundingBox = item9.GetBoundingBox();
						foreach (Face face2 in item9.Faces)
						{
							if (!(face2 is PlanarFace planarFace) || !(planarFace.FaceNormal.Z >= double_1))
							{
								continue;
							}
							IList<CurveLoop> edgesAsCurveLoops = planarFace.GetEdgesAsCurveLoops();
							if (edgesAsCurveLoops.Count == 0)
							{
								continue;
							}
							for (int num2 = 0; num2 < edgesAsCurveLoops.Count; num2++)
							{
								CurveLoop curveLoop = edgesAsCurveLoops[num2];
								List<(double, double)> list2 = new List<(double, double)>();
								foreach (Curve item10 in curveLoop)
								{
									list2.AddRange(ki3URl7x5k5(item10, cNaZpq7JoqJ, xffZpggVfxk));
								}
								if (!(sb7URLm4oiO(list2) >= 5000.0))
								{
									continue;
								}
								double num3 = 0.0;
								for (int num4 = 0; num4 < list2.Count; num4++)
								{
									num3 += list2[num4].Item1 * list2[(num4 + 1) % list2.Count].Item2 - list2[(num4 + 1) % list2.Count].Item1 * list2[num4].Item2;
								}
								if (!(num3 > 0.0))
								{
									continue;
								}
								double z = planarFace.Origin.Z;
								_ = boundingBox.Min.Z;
								double num5 = z.swCnd3aqcXu();
								double elevationBottom = num5 - num;
								double thickness = num;
								SlabPanel slabPanel2 = new SlabPanel
								{
									Mark = $"P{slabDetailingSlab_0.Panels.Count + 1}",
									BoundaryVertices = list2,
									IsSunken = isSunken,
									BaseElevation = z,
									Thickness = thickness,
									ElevationTop = num5,
									ElevationBottom = elevationBottom,
									Elevation = (z - slabDetailingSlab_0.LevelElevation).swCnd3aqcXu(),
									SlopeNormal = planarFace.FaceNormal,
									SlopeOrigin = planarFace.Origin
								};
								LogHelper.Log($"  [PANEL CREATED] {slabPanel2.Mark}: ElevTop={slabPanel2.ElevationTop:F1}mm (Revit={value:F1}), ElevBot={slabPanel2.ElevationBottom:F1}mm (Revit={value2:F1}), Thick={slabPanel2.Thickness:F1}mm");
								for (int num6 = 0; num6 < edgesAsCurveLoops.Count; num6++)
								{
									if (num6 == num2)
									{
										continue;
									}
									CurveLoop curveLoop2 = edgesAsCurveLoops[num6];
									List<(double, double)> list3 = new List<(double, double)>();
									foreach (Curve item11 in curveLoop2)
									{
										list3.AddRange(ki3URl7x5k5(item11, cNaZpq7JoqJ, xffZpggVfxk));
									}
									if (list3.Count >= 3 && sb7URLm4oiO(list3) > 1000.0 && SlabGeometryHelper.mLLnF6i8R1h(list3[0].Item1, list3[0].Item2, list2))
									{
										slabPanel2.HoleVertices.Add(list3);
									}
								}
								double num7 = list2.Min(((double X, double Y) v) => v.X);
								double num8 = list2.Max(((double X, double Y) v) => v.X);
								double num9 = list2.Min(((double X, double Y) v) => v.Y);
								double num10 = list2.Max(((double X, double Y) v) => v.Y);
								slabPanel2.Length = num8 - num7;
								slabPanel2.Width = num10 - num9;
								slabDetailingSlab_0.Panels.Add(slabPanel2);
							}
						}
					}
					if (solid4 != null)
					{
						solid4.Dispose();
					}
				}
				catch
				{
				}
			}
		}
		finally
		{
			foreach (Solid item12 in De8ZpaODrY3)
			{
				item12?.Dispose();
			}
			De8ZpaODrY3.Clear();
		}
	}

	private void b43URsnV1cy(SlabDetailingSlab slabDetailingSlab_0)
	{
		if (slabDetailingSlab_0.Panels == null || slabDetailingSlab_0.Panels.Count == 0)
		{
			return;
		}
		foreach (SlabPanel panel in slabDetailingSlab_0.Panels)
		{
			double num = panel.BoundaryVertices.Min(((double X, double Y) v) => v.X);
			double num2 = panel.BoundaryVertices.Max(((double X, double Y) v) => v.X);
			double num3 = panel.BoundaryVertices.Min(((double X, double Y) v) => v.Y);
			double num4 = panel.BoundaryVertices.Max(((double X, double Y) v) => v.Y);
			foreach (SlabPanel panel2 in slabDetailingSlab_0.Panels)
			{
				if (panel2 != panel)
				{
					double num5 = panel2.BoundaryVertices.Min(((double X, double Y) v) => v.X);
					double num6 = panel2.BoundaryVertices.Max(((double X, double Y) v) => v.X);
					double num7 = panel2.BoundaryVertices.Min(((double X, double Y) v) => v.Y);
					double num8 = panel2.BoundaryVertices.Max(((double X, double Y) v) => v.Y);
					if ((!(Math.Abs(num - num6) >= 100.0) && p6lURHxm34n(num3, num4, num7, num8)) || K0jURC1Hw93(panel.BoundaryVertices, panel2.BoundaryVertices, "Left", 100.0))
					{
						panel.AdjacentPanelMinX = panel2;
					}
					if ((!(Math.Abs(num2 - num5) >= 100.0) && p6lURHxm34n(num3, num4, num7, num8)) || K0jURC1Hw93(panel.BoundaryVertices, panel2.BoundaryVertices, "Right", 100.0))
					{
						panel.AdjacentPanelMaxX = panel2;
					}
					if ((!(Math.Abs(num3 - num8) >= 100.0) && zChURUYYh9X(num, num2, num5, num6)) || K0jURC1Hw93(panel.BoundaryVertices, panel2.BoundaryVertices, "Bottom", 100.0))
					{
						panel.AdjacentPanelMinY = panel2;
					}
					if ((!(Math.Abs(num4 - num7) >= 100.0) && zChURUYYh9X(num, num2, num5, num6)) || K0jURC1Hw93(panel.BoundaryVertices, panel2.BoundaryVertices, "Top", 100.0))
					{
						panel.AdjacentPanelMaxY = panel2;
					}
				}
			}
			foreach (List<(double, double)> beamGeometry in slabDetailingSlab_0.BeamGeometries)
			{
				if (beamGeometry.Count >= 3)
				{
					double num9 = beamGeometry.Min(((double X, double Y) v) => v.X);
					double num10 = beamGeometry.Max(((double X, double Y) v) => v.X);
					double num11 = beamGeometry.Min(((double X, double Y) v) => v.Y);
					double num12 = beamGeometry.Max(((double X, double Y) v) => v.Y);
					bool flag = !(num < num9 - 100.0) && num <= num10 + 100.0;
					bool flag2 = !(num2 < num9 - 100.0) && num2 <= num10 + 100.0;
					bool flag3 = !(num3 < num11 - 100.0) && num3 <= num12 + 100.0;
					bool flag4 = !(num4 < num11 - 100.0) && num4 <= num12 + 100.0;
					if (panel.AdjacentPanelMinX == null && p6lURHxm34n(num3, num4, num11, num12) && ((Math.Abs(num - num10) < 100.0) | (flag && num > num9)))
					{
						panel.HasBeamAtMinX = true;
					}
					if (panel.AdjacentPanelMaxX == null && p6lURHxm34n(num3, num4, num11, num12) && ((Math.Abs(num2 - num9) < 100.0) | (flag2 && num2 < num10)))
					{
						panel.HasBeamAtMaxX = true;
					}
					if (panel.AdjacentPanelMinY == null && zChURUYYh9X(num, num2, num9, num10) && ((Math.Abs(num3 - num12) < 100.0) | (flag3 && num3 > num11)))
					{
						panel.HasBeamAtMinY = true;
					}
					if (panel.AdjacentPanelMaxY == null && zChURUYYh9X(num, num2, num9, num10) && ((Math.Abs(num4 - num11) < 100.0) | (flag4 && num4 < num12)))
					{
						panel.HasBeamAtMaxY = true;
					}
				}
			}
			LogHelper.Log($"  Panel {panel.Mark}: MinX={num:F0}, MaxX={num2:F0}, MinY={num3:F0}, MaxY={num4:F0}");
			LogHelper.Log($"    HasBeam: Left={panel.HasBeamAtMinX}, Right={panel.HasBeamAtMaxX}, Bot={panel.HasBeamAtMinY}, Top={panel.HasBeamAtMaxY}");
			LogHelper.Log($"    Adjacent: Left={panel.AdjacentPanelMinX?.Mark}, Right={panel.AdjacentPanelMaxX?.Mark}, Bot={panel.AdjacentPanelMinY?.Mark}, Top={panel.AdjacentPanelMaxY?.Mark}");
		}
	}

	private bool p6lURHxm34n(double double_0, double double_1, double double_2, double double_3)
	{
		if (double_1 <= double_2)
		{
			return false;
		}
		return double_0 < double_3;
	}

	private bool zChURUYYh9X(double double_0, double double_1, double double_2, double double_3)
	{
		if (double_1 <= double_2)
		{
			return false;
		}
		return double_0 < double_3;
	}

	private double sb7URLm4oiO(List<(double, double)> list_0)
	{
		double num = 0.0;
		for (int i = 0; i < list_0.Count; i++)
		{
			(double, double) tuple = list_0[i];
			(double, double) tuple2 = list_0[(i + 1) % list_0.Count];
			num += tuple.Item1 * tuple2.Item2 - tuple2.Item1 * tuple.Item2;
		}
		return Math.Abs(num) / 2.0;
	}

	private bool K0jURC1Hw93(List<(double, double)> list_0, List<(double, double)> list_1, string string_0, double double_0)
	{
		if (list_0.Count < 3 || list_1.Count < 3)
		{
			return false;
		}
		double XXBZpk76Cgt = list_0.Min(((double X, double Y) v) => v.X);
		double ssMZpF8biRQ = list_0.Max(((double X, double Y) v) => v.X);
		double asZZpYy5Skg = list_0.Min(((double X, double Y) v) => v.Y);
		double ajJZpdvMtmB = list_0.Max(((double X, double Y) v) => v.Y);
		double yj6ZpA3PXvd = 50.0;
		List<(double, double)> list = new List<(double, double)>();
		switch (string_0)
		{
		case "Left":
			list = list_0.Where(((double X, double Y) v) => Math.Abs(v.X - XXBZpk76Cgt) < yj6ZpA3PXvd).ToList();
			break;
		case "Right":
			list = list_0.Where(((double X, double Y) v) => Math.Abs(v.X - ssMZpF8biRQ) < yj6ZpA3PXvd).ToList();
			break;
		case "Bottom":
			list = list_0.Where(((double X, double Y) v) => Math.Abs(v.Y - asZZpYy5Skg) < yj6ZpA3PXvd).ToList();
			break;
		case "Top":
			list = list_0.Where(((double X, double Y) v) => Math.Abs(v.Y - ajJZpdvMtmB) < yj6ZpA3PXvd).ToList();
			break;
		}
		if (list.Count != 0)
		{
			double num = double_0 * double_0;
			foreach (var item in list)
			{
				for (int num2 = 0; num2 < list_1.Count; num2++)
				{
					(double, double) valueTuple_ = list_1[num2];
					(double, double) valueTuple_2 = list_1[(num2 + 1) % list_1.Count];
					if (!(hasURi5Y9U9(item, valueTuple_, valueTuple_2) >= num))
					{
						return true;
					}
				}
			}
			return false;
		}
		return false;
	}

	private double hasURi5Y9U9((double, double) valueTuple_0, (double, double) valueTuple_1, (double, double) valueTuple_2)
	{
		double num = (valueTuple_1.Item1 - valueTuple_2.Item1) * (valueTuple_1.Item1 - valueTuple_2.Item1) + (valueTuple_1.Item2 - valueTuple_2.Item2) * (valueTuple_1.Item2 - valueTuple_2.Item2);
		if (num != 0.0)
		{
			double val = ((valueTuple_0.Item1 - valueTuple_1.Item1) * (valueTuple_2.Item1 - valueTuple_1.Item1) + (valueTuple_0.Item2 - valueTuple_1.Item2) * (valueTuple_2.Item2 - valueTuple_1.Item2)) / num;
			val = Math.Max(0.0, Math.Min(1.0, val));
			double num2 = valueTuple_1.Item1 + val * (valueTuple_2.Item1 - valueTuple_1.Item1);
			double num3 = valueTuple_1.Item2 + val * (valueTuple_2.Item2 - valueTuple_1.Item2);
			return (valueTuple_0.Item1 - num2) * (valueTuple_0.Item1 - num2) + (valueTuple_0.Item2 - num3) * (valueTuple_0.Item2 - num3);
		}
		return (valueTuple_0.Item1 - valueTuple_1.Item1) * (valueTuple_0.Item1 - valueTuple_1.Item1) + (valueTuple_0.Item2 - valueTuple_1.Item2) * (valueTuple_0.Item2 - valueTuple_1.Item2);
	}

	private double iRXUReVedBH(CurveLoop curveLoop_0)
	{
		double num = 0.0;
		List<XYZ> list = curveLoop_0.Select((Curve c) => c.GetEndPoint(0)).ToList();
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			XYZ xYZ = list[num2];
			XYZ xYZ2 = list[(num2 + 1) % list.Count];
			num += xYZ.X * xYZ2.Y - xYZ2.X * xYZ.Y;
		}
		return Math.Abs(num) / 2.0;
	}

	private List<(double, double)> ki3URl7x5k5(Curve curve_0, double double_0, double double_1, double double_2 = 50.0)
	{
		List<(double, double)> list = new List<(double, double)>();
		if (!(curve_0 is Arc) && !(curve_0 is Ellipse) && !(curve_0 is NurbSpline) && !(curve_0 is HermiteSpline))
		{
			XYZ endPoint = curve_0.GetEndPoint(0);
			list.Add((endPoint.X.swCnd3aqcXu() - double_0, endPoint.Y.swCnd3aqcXu() - double_1));
		}
		else
		{
			double num = curve_0.ApproximateLength.swCnd3aqcXu();
			int num2 = Math.Max(2, (int)(num / double_2));
			double endParameter = curve_0.GetEndParameter(0);
			double endParameter2 = curve_0.GetEndParameter(1);
			for (int i = 0; i < num2; i++)
			{
				double parameter = endParameter + (endParameter2 - endParameter) * (double)i / (double)num2;
				XYZ xYZ = curve_0.Evaluate(parameter, normalized: false);
				list.Add((xYZ.X.swCnd3aqcXu() - double_0, xYZ.Y.swCnd3aqcXu() - double_1));
			}
		}
		return list;
	}

	private void l0UURM1kcV1(SlabDetailingSlab slabDetailingSlab_0)
	{
		if (slabDetailingSlab_0.Panels.Count <= 1)
		{
			return;
		}
		List<List<SlabPanel>> list = new List<List<SlabPanel>>();
		foreach (SlabPanel panel in slabDetailingSlab_0.Panels)
		{
			bool flag = false;
			foreach (List<SlabPanel> item in list)
			{
				if (!(Math.Abs(item[0].ElevationTop - panel.ElevationTop) > 100.0))
				{
					item.Add(panel);
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				list.Add(new List<SlabPanel> { panel });
			}
		}
		List<SlabPanel> list2 = list.OrderByDescending((List<SlabPanel> g) => g.Sum((SlabPanel p) => p.Length * p.Width)).FirstOrDefault();
		if (list2 == null)
		{
			return;
		}
		double elevationTop = list2[0].ElevationTop;
		List<SlabPanel> list3 = new List<SlabPanel>();
		foreach (SlabPanel panel2 in slabDetailingSlab_0.Panels)
		{
			if (Math.Abs(panel2.ElevationTop - elevationTop) <= 500.0)
			{
				if (Math.Min(panel2.Length, panel2.Width) < 150.0)
				{
					list3.Add(panel2);
					LogHelper.Log($"[FILTER OUT] Panel {panel2.Mark} removed due to small dimension: {panel2.Length:F0}x{panel2.Width:F0}mm");
				}
			}
			else
			{
				list3.Add(panel2);
				LogHelper.Log($"[FILTER OUT] Panel {panel2.Mark} removed due to elevation offset: ElevTop={panel2.ElevationTop:F1}mm vs Main={elevationTop:F1}mm");
			}
		}
		foreach (SlabPanel item2 in list3)
		{
			slabDetailingSlab_0.Panels.Remove(item2);
		}
		for (int num = 0; num < slabDetailingSlab_0.Panels.Count; num++)
		{
			slabDetailingSlab_0.Panels[num].Mark = $"P{num + 1}";
		}
	}

	private void tDgUR9wrrQo(SlabDetailingSlab slabDetailingSlab_0)
	{
		_003C_003Ec__DisplayClass20_0 obj = new _003C_003Ec__DisplayClass20_0();
		obj.model = slabDetailingSlab_0;
		obj.mjqZtsi7s5b = this;
		if (obj.model?.Panels == null || obj.model.Panels.Count == 0)
		{
			return;
		}
		int num = 0;
		obj.E94ZtHgmyxO = 0;
		obj.model.HoleVertices = obj.eXwZtneY6Yp(obj.model.HoleVertices, null, "Slab", out var removed);
		int num2 = 0;
		IEnumerable<SlabCoverageRegion> slabCoverageRegions = obj.model.SlabCoverageRegions;
		foreach (SlabCoverageRegion item in slabCoverageRegions ?? Enumerable.Empty<SlabCoverageRegion>())
		{
			item.HoleVertices = obj.eXwZtneY6Yp(item.HoleVertices, null, "Coverage", out var removed2);
			num2 += removed2;
		}
		foreach (SlabPanel panel in obj.model.Panels)
		{
			if (panel.HoleVertices != null && panel.HoleVertices.Count != 0)
			{
				panel.HoleVertices = obj.eXwZtneY6Yp(panel.HoleVertices, panel, panel.Mark, out var removed3);
				if (removed3 > 0)
				{
					panel.IsCantileverRegion = true;
					num++;
				}
			}
		}
		int num3 = 1;
		int num4 = 1;
		foreach (SlabPanel panel2 in obj.model.Panels)
		{
			panel2.Mark = ((!panel2.IsCantileverRegion) ? $"P{num3++}" : $"C{num4++}");
		}
		LogHelper.Log($"[PANEL TOPOLOGY] Panels={num3 - 1}, Cantilevers={num}, PseudoHolesRemoved={obj.E94ZtHgmyxO} (Slab={removed}, Coverage={num2}).");
	}

	private bool z2cURxif0Be(SlabPanel slabPanel_0, List<(double, double)> list_0)
	{
		if (slabPanel_0?.BoundaryVertices == null || slabPanel_0.BoundaryVertices.Count < 3 || list_0 == null || list_0.Count < 3)
		{
			return false;
		}
		double double_ = slabPanel_0.BoundaryVertices.Average(((double X, double Y) v) => v.X);
		double double_2 = slabPanel_0.BoundaryVertices.Average(((double X, double Y) v) => v.Y);
		if (SlabGeometryHelper.mLLnF6i8R1h(double_, double_2, list_0))
		{
			double num = sb7URLm4oiO(slabPanel_0.BoundaryVertices);
			double num2 = sb7URLm4oiO(list_0);
			if (!(num >= 1.0) || !(num2 >= 1.0))
			{
				return false;
			}
			return num2 >= num * 0.35;
		}
		return false;
	}

	internal static bool WeQEJkwP7YptUeZmFZWx()
	{
		return TWIH6jwP1lKLrbHgy2lb == null;
	}
}
