using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Application.Import;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Project;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

using Floor = Autodesk.Revit.DB.Floor;
using Parameter = Autodesk.Revit.DB.Parameter;
using Wall = Autodesk.Revit.DB.Wall;

public sealed class RevitLinkUnderlayReader
{
	private sealed class p5fJ2CJrCu5ulUXbOUhZ
	{
		private readonly Transform KK0Jre7nVAX;

		[CompilerGenerated]
		private double IuQJrl7yVFI = double.MaxValue;

		[CompilerGenerated]
		private double bg2JrMtJT3x = double.MaxValue;

		[CompilerGenerated]
		private double w8bJr9kPXxF = double.MinValue;

		[CompilerGenerated]
		private double yRVJrxh48Eh = double.MinValue;

		[CompilerGenerated]
		private bool HexJrmljPJN;

		private static object MF7bYTfeU2m9tK8l5Ntc;

		public double MinX
		{
			[CompilerGenerated]
			get
			{
				return IuQJrl7yVFI;
			}
			[CompilerGenerated]
			private set
			{
				IuQJrl7yVFI = value;
			}
		}

		public double MinY
		{
			[CompilerGenerated]
			get
			{
				return bg2JrMtJT3x;
			}
			[CompilerGenerated]
			private set
			{
				bg2JrMtJT3x = value;
			}
		}

		public double MaxX
		{
			[CompilerGenerated]
			get
			{
				return w8bJr9kPXxF;
			}
			[CompilerGenerated]
			private set
			{
				w8bJr9kPXxF = value;
			}
		}

		public double MaxY
		{
			[CompilerGenerated]
			get
			{
				return yRVJrxh48Eh;
			}
			[CompilerGenerated]
			private set
			{
				yRVJrxh48Eh = value;
			}
		}

		public bool HasGeometry
		{
			[CompilerGenerated]
			get
			{
				return HexJrmljPJN;
			}
			[CompilerGenerated]
			private set
			{
				HexJrmljPJN = value;
			}
		}

		public p5fJ2CJrCu5ulUXbOUhZ(Transform transform_1)
		{
			KK0Jre7nVAX = transform_1;
		}

		public void mpcJri3CjRO(XYZ xyz_0)
		{
			XYZ xYZ = KK0Jre7nVAX.OfPoint(xyz_0);
			MinX = Math.Min(MinX, xYZ.X);
			MinY = Math.Min(MinY, xYZ.Y);
			MaxX = Math.Max(MaxX, xYZ.X);
			MaxY = Math.Max(MaxY, xYZ.Y);
			HasGeometry = true;
		}

		public void Add(GeometryElement geometry, int depth)
		{
			if (geometry == null || depth > 4)
			{
				return;
			}
			foreach (GeometryObject item in geometry)
			{
				try
				{
					if (item is Solid solid && solid.Faces.Size > 0)
					{
						foreach (Edge edge in solid.Edges)
						{
							foreach (XYZ item2 in edge.Tessellate())
							{
								mpcJri3CjRO(item2);
							}
						}
						continue;
					}
					if (!(item is Curve { IsBound: not false } curve))
					{
						if (item is Mesh mesh)
						{
							for (int i = 0; i < mesh.Vertices.Count; i++)
							{
								mpcJri3CjRO(mesh.Vertices[i]);
							}
						}
						else if (item is GeometryInstance geometryInstance)
						{
							Add(geometryInstance.GetInstanceGeometry(), depth + 1);
						}
						continue;
					}
					foreach (XYZ item3 in curve.Tessellate())
					{
						mpcJri3CjRO(item3);
					}
				}
				catch
				{
				}
			}
		}

		internal static bool VC6BjsfeLRqZydEkKght()
		{
			return MF7bYTfeU2m9tK8l5Ntc == null;
		}
	}

	private static readonly BuiltInParameter[] pjNlOSXP5fy;

	private static readonly Dictionary<BuiltInCategory, UnderlayOutlineKind> LWKlOWiXjP8;

	internal static object wj0KH9QrupDEDqnogHCt;

	private static void Log(string msg)
	{
		try
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs");
			Directory.CreateDirectory(text);
			File.AppendAllText(Path.Combine(text, "Townhouse_Link.log"), $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] {msg}\r\n");
		}
		catch
		{
		}
	}

	public IReadOnlyList<RevitLinkInfo> C7glOMZl8b0(Document document_0)
	{
		List<RevitLinkInfo> list = new List<RevitLinkInfo>();
		try
		{
			List<RevitLinkInstance> list2;
			using (FilteredElementCollector filteredElementCollector = new FilteredElementCollector(document_0))
			{
				list2 = filteredElementCollector.OfClass(typeof(RevitLinkInstance)).WhereElementIsNotElementType().Cast<RevitLinkInstance>()
					.ToList();
			}
			Log($"GetAvailableLinks found {list2.Count} link instances in main document.");
			foreach (RevitLinkInstance item in list2)
			{
				try
				{
					Document linkDocument = item.GetLinkDocument();
					if (linkDocument == null)
					{
						continue;
					}
					int int_ = 0;
					int int_2 = 0;
					int int_3 = 0;
					try
					{
						using FilteredElementCollector filteredElementCollector2 = new FilteredElementCollector(linkDocument);
						int_ = filteredElementCollector2.OfClass(typeof(Grid)).GetElementCount();
					}
					catch
					{
					}
					try
					{
						using FilteredElementCollector filteredElementCollector3 = new FilteredElementCollector(linkDocument);
						int_2 = filteredElementCollector3.OfClass(typeof(Level)).GetElementCount();
					}
					catch
					{
					}
					try
					{
						using FilteredElementCollector filteredElementCollector4 = new FilteredElementCollector(linkDocument);
						int_3 = filteredElementCollector4.OfClass(typeof(Wall)).WhereElementIsNotElementType().Cast<Wall>()
							.Count((Wall w) => w.Width * 304.8 >= 50.0);
					}
					catch
					{
					}
					long value = item.Id.Value;
					list.Add(new RevitLinkInfo(value, item.Name, linkDocument.Title, int_, int_2, int_3));
				}
				catch (Exception ex)
				{
					Log($"Error reading link instance {item.Id}: {ex.Message}");
				}
			}
		}
		catch (Exception value2)
		{
			Log($"GetAvailableLinks fatal error: {value2}");
		}
		return list;
	}

	public IReadOnlyList<CadLinkInfo> xBalO98b0Zx(Document document_0)
	{
		List<CadLinkInfo> list = new List<CadLinkInfo>();
		try
		{
			List<ImportInstance> list2;
			using (FilteredElementCollector filteredElementCollector = new FilteredElementCollector(document_0))
			{
				list2 = filteredElementCollector.OfClass(typeof(ImportInstance)).WhereElementIsNotElementType().Cast<ImportInstance>()
					.ToList();
			}
			Log($"GetAvailableCadLinks found {list2.Count} ImportInstances in document.");
			foreach (ImportInstance item in list2)
			{
				try
				{
					string text = "";
					try
					{
						if (item.Category != null)
						{
							text = item.Category.Name;
						}
					}
					catch
					{
					}
					if (!string.IsNullOrWhiteSpace(text))
					{
						goto IL_00b8;
					}
					ElementType obj2 = document_0.GetElement(item.GetTypeId()) as ElementType;
					object obj3;
					if (obj2 != null)
					{
						obj3 = obj2.Name;
						if (obj3 != null)
						{
							goto IL_0148;
						}
					}
					else
					{
						obj3 = null;
					}
					obj3 = item.Name;
					goto IL_0148;
					IL_00b8:
					int int_ = 0;
					try
					{
						if (item.Category?.SubCategories != null)
						{
							int_ = item.Category.SubCategories.Size;
						}
					}
					catch
					{
					}
					string string_ = "Toàn bộ";
					try
					{
						if (item.OwnerViewId != ElementId.InvalidElementId && document_0.GetElement(item.OwnerViewId) is View view)
						{
							string_ = view.Name;
						}
					}
					catch
					{
					}
					long value = item.Id.Value;
					list.Add(new CadLinkInfo(value, text, item.IsLinked, int_, string_));
					continue;
					IL_0148:
					text = (string)obj3;
					goto IL_00b8;
				}
				catch (Exception ex)
				{
					Log($"Error reading CAD ImportInstance {item.Id}: {ex.Message}");
				}
			}
		}
		catch (Exception value2)
		{
			Log($"GetAvailableCadLinks fatal error: {value2}");
		}
		return list;
	}

	public CadUnderlayData XIQlOxkZVOc(Document document_0, long long_0, string string_0)
	{
		List<CadEntity> list = new List<CadEntity>();
		Dictionary<string, TownhouseFastModelCadLayerItem> dictionary = new Dictionary<string, TownhouseFastModelCadLayerItem>(StringComparer.OrdinalIgnoreCase);
		try
		{
			Log($"ExtractCadLinkUnderlay starting for cadInstanceId={long_0}");
			ImportInstance importInstance = null;
			using (FilteredElementCollector filteredElementCollector = new FilteredElementCollector(document_0))
			{
				importInstance = filteredElementCollector.OfClass(typeof(ImportInstance)).WhereElementIsNotElementType().Cast<ImportInstance>()
					.FirstOrDefault((ImportInstance i) => h9KlOy9NmtQ(i.Id) == long_0);
			}
			if (importInstance == null)
			{
				Log($"ImportInstance {long_0} not found in document.");
				return new CadUnderlayData(string_0, null, null, null, list, new List<TownhouseFastModelCadLayerItem>());
			}
			Options options = new Options
			{
				ComputeReferences = false,
				IncludeNonVisibleObjects = false
			};
			GeometryElement geometryElement = ((Element)importInstance).get_Geometry(options);
			if (geometryElement == null)
			{
				Log($"GeometryElement is null for CAD instance {long_0}.");
				return new CadUnderlayData(string_0, null, null, null, list, new List<TownhouseFastModelCadLayerItem>());
			}
			Transform totalTransform = importInstance.GetTotalTransform();
			int int_ = 1;
			FlulOmYtkhU(document_0, geometryElement, totalTransform, list, dictionary, ref int_, 0);
			Log($"Extracted {list.Count} CAD entities across {dictionary.Count} layers from ImportInstance {long_0}.");
		}
		catch (Exception value)
		{
			Log($"ExtractCadLinkUnderlay fatal error: {value}");
		}
		List<TownhouseFastModelCadLayerItem> ireadOnlyList_ = (from l in dictionary.Values
			orderby (l.RectangleCount > 0) ? 1 : 0 descending, l.TotalCount descending
			select l).ToList();
		return new CadUnderlayData(string_0, null, null, null, list, ireadOnlyList_);
	}

	private void FlulOmYtkhU(Document document_0, GeometryElement geometryElement_0, Transform transform_0, List<CadEntity> list_0, Dictionary<string, TownhouseFastModelCadLayerItem> dictionary_1, ref int int_0, int int_1)
	{
		if (int_1 > 6)
		{
			return;
		}
		foreach (GeometryObject item in geometryElement_0)
		{
			try
			{
				if (!(item is GeometryInstance geometryInstance))
				{
					string string_ = "0";
					byte byte_ = 148;
					byte byte_2 = 163;
					byte byte_3 = 184;
					if (item.GraphicsStyleId != ElementId.InvalidElementId && document_0.GetElement(item.GraphicsStyleId) is GraphicsStyle { GraphicsStyleCategory: not null } graphicsStyle)
					{
						string_ = graphicsStyle.GraphicsStyleCategory.Name;
						Color lineColor = graphicsStyle.GraphicsStyleCategory.LineColor;
						if (lineColor.IsValid)
						{
							byte_ = lineColor.Red;
							byte_2 = lineColor.Green;
							byte_3 = lineColor.Blue;
						}
					}
					CadEntity cadEntity = null;
					if (!(item is Line line))
					{
						if (!(item is Arc arc))
						{
							if (!(item is PolyLine polyLine))
							{
								if (!(item is Curve { IsBound: not false } curve))
								{
									if (item is Solid solid && solid.Faces.Size > 0)
									{
										foreach (Edge edge in solid.Edges)
										{
											Curve curve2 = edge.AsCurve();
											XYZ xYZ = transform_0.OfPoint(curve2.GetEndPoint(0));
											XYZ xYZ2 = transform_0.OfPoint(curve2.GetEndPoint(1));
											DraftPoint draftPoint2 = new DraftPoint(xYZ.X * 304.8, xYZ.Y * 304.8);
											DraftPoint draftPoint3 = new DraftPoint(xYZ2.X * 304.8, xYZ2.Y * 304.8);
											IP1lOjAobPA(new CadEntity($"REVIT_CAD_{int_0++}", CadEntityType.Line, string_, byte_, byte_2, byte_3, 256, new DraftPoint[2] { draftPoint2, draftPoint3 }), list_0, dictionary_1);
										}
									}
								}
								else
								{
									XYZ xYZ3 = transform_0.OfPoint(curve.GetEndPoint(0));
									XYZ xYZ4 = transform_0.OfPoint(curve.GetEndPoint(1));
									IList<XYZ> list = l4OlODW4X4v(curve);
									if (list.Count < 2)
									{
										cadEntity = new CadEntity($"REVIT_CAD_{int_0++}", CadEntityType.Line, string_, byte_, byte_2, byte_3, 256, new DraftPoint[2]
										{
											new DraftPoint(xYZ3.X * 304.8, xYZ3.Y * 304.8),
											new DraftPoint(xYZ4.X * 304.8, xYZ4.Y * 304.8)
										});
									}
									else
									{
										List<DraftPoint> list2 = new List<DraftPoint>(list.Count);
										foreach (XYZ item2 in list)
										{
											XYZ xYZ5 = transform_0.OfPoint(item2);
											list2.Add(new DraftPoint(xYZ5.X * 304.8, xYZ5.Y * 304.8));
										}
										cadEntity = new CadEntity($"REVIT_CAD_{int_0++}", CadEntityType.Polyline, string_, byte_, byte_2, byte_3, 256, list2);
									}
								}
							}
							else
							{
								IList<XYZ> coordinates = polyLine.GetCoordinates();
								if (coordinates.Count >= 2)
								{
									List<DraftPoint> list3 = new List<DraftPoint>(coordinates.Count);
									foreach (XYZ item3 in coordinates)
									{
										XYZ xYZ6 = transform_0.OfPoint(item3);
										list3.Add(new DraftPoint(xYZ6.X * 304.8, xYZ6.Y * 304.8));
									}
									bool bool_ = list3[0].ED3lgIV0hQa(list3[list3.Count - 1]) < 1.0;
									cadEntity = new CadEntity($"REVIT_CAD_{int_0++}", CadEntityType.Polyline, string_, byte_, byte_2, byte_3, 256, list3, bool_);
								}
							}
						}
						else
						{
							_ = arc.Radius;
							XYZ xYZ7 = transform_0.OfPoint(arc.Center);
							new DraftPoint(xYZ7.X * 304.8, xYZ7.Y * 304.8);
							int num = ((!arc.IsClosed) ? 12 : 16);
							List<DraftPoint> list4 = new List<DraftPoint>(num + 1);
							double endParameter = arc.GetEndParameter(0);
							double num2 = arc.GetEndParameter(1) - endParameter;
							for (int i = 0; i <= num; i++)
							{
								double parameter = endParameter + num2 * ((double)i / (double)num);
								XYZ xYZ8 = transform_0.OfPoint(arc.Evaluate(parameter, normalized: false));
								list4.Add(new DraftPoint(xYZ8.X * 304.8, xYZ8.Y * 304.8));
							}
							cadEntity = new CadEntity($"REVIT_CAD_{int_0++}", (!arc.IsClosed) ? CadEntityType.Arc : CadEntityType.Circle, string_, byte_, byte_2, byte_3, 256, list4, arc.IsClosed);
						}
					}
					else
					{
						XYZ xYZ9 = transform_0.OfPoint(line.GetEndPoint(0));
						XYZ xYZ10 = transform_0.OfPoint(line.GetEndPoint(1));
						DraftPoint draftPoint4 = new DraftPoint(xYZ9.X * 304.8, xYZ9.Y * 304.8);
						DraftPoint draftPoint5 = new DraftPoint(xYZ10.X * 304.8, xYZ10.Y * 304.8);
						cadEntity = new CadEntity($"REVIT_CAD_{int_0++}", CadEntityType.Line, string_, byte_, byte_2, byte_3, 256, new DraftPoint[2] { draftPoint4, draftPoint5 });
					}
					if (cadEntity != null)
					{
						IP1lOjAobPA(cadEntity, list_0, dictionary_1);
					}
					continue;
				}
				Transform transform_1 = transform_0.Multiply(geometryInstance.Transform);
				GeometryElement symbolGeometry = geometryInstance.GetSymbolGeometry();
				if (!(symbolGeometry != null))
				{
					GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
					if (instanceGeometry != null)
					{
						FlulOmYtkhU(document_0, instanceGeometry, transform_0, list_0, dictionary_1, ref int_0, int_1 + 1);
					}
				}
				else
				{
					FlulOmYtkhU(document_0, symbolGeometry, transform_1, list_0, dictionary_1, ref int_0, int_1 + 1);
				}
			}
			catch
			{
			}
		}
	}

	private static void IP1lOjAobPA(CadEntity cadEntity_0, List<CadEntity> list_0, Dictionary<string, TownhouseFastModelCadLayerItem> dictionary_1)
	{
		list_0.Add(cadEntity_0);
		if (!dictionary_1.TryGetValue(cadEntity_0.LayerName, out TownhouseFastModelCadLayerItem value))
		{
			value = new TownhouseFastModelCadLayerItem(cadEntity_0.LayerName, cadEntity_0.R, cadEntity_0.G, cadEntity_0.B, 0);
			dictionary_1[cadEntity_0.LayerName] = value;
		}
		value.TotalCount++;
		if (!cadEntity_0.IsRectangle)
		{
			if (cadEntity_0.EntityType != CadEntityType.Line)
			{
				if (cadEntity_0.EntityType != CadEntityType.Polyline)
				{
					if (cadEntity_0.EntityType == CadEntityType.Text || cadEntity_0.EntityType == CadEntityType.MText)
					{
						value.TextCount++;
					}
				}
				else
				{
					value.PolylineCount++;
				}
			}
			else
			{
				value.LineCount++;
			}
		}
		else
		{
			value.RectangleCount++;
		}
	}

	public (List<DraftGrid>, List<DraftLevel>) pUqlONhHl4c(Document document_0, long long_0)
	{
		List<DraftGrid> list = new List<DraftGrid>();
		List<DraftLevel> list2 = new List<DraftLevel>();
		try
		{
			Log($"ExtractGridsAndLevels starting for linkId={long_0}");
			RevitLinkInstance revitLinkInstance = iHQlOTQLBqf(document_0, long_0);
			if (revitLinkInstance == null)
			{
				Log($"Link instance {long_0} not found in document.");
				return (list, list2);
			}
			Document linkDocument = revitLinkInstance.GetLinkDocument();
			if (linkDocument == null)
			{
				Log($"Link document is null for instance {long_0}.");
				return (list, list2);
			}
			Transform totalTransform = revitLinkInstance.GetTotalTransform();
			try
			{
				using FilteredElementCollector filteredElementCollector = new FilteredElementCollector(linkDocument);
				List<Grid> list3 = filteredElementCollector.OfClass(typeof(Grid)).WhereElementIsNotElementType().Cast<Grid>()
					.ToList();
				Log($"Found {list3.Count} grids in link document.");
				foreach (Grid item in list3)
				{
					try
					{
						Curve curve = null;
						try
						{
							curve = item.Curve;
						}
						catch
						{
						}
						if (!(curve == null) && curve.IsBound)
						{
							XYZ xYZ = totalTransform.OfPoint(curve.GetEndPoint(0));
							XYZ xYZ2 = totalTransform.OfPoint(curve.GetEndPoint(1));
							double num = Math.Abs(xYZ2.X - xYZ.X);
							GridAxis gridAxis = ((Math.Abs(xYZ2.Y - xYZ.Y) < num) ? GridAxis.Y : GridAxis.X);
							double value = ((gridAxis != GridAxis.X) ? ((xYZ.Y + xYZ2.Y) * 0.5) : ((xYZ.X + xYZ2.X) * 0.5)) * 304.8;
							list.Add(new DraftGrid(DraftEntityId.tUjlq3yy5Z6(), item.Name, gridAxis, Math.Round(value, 1)));
						}
					}
					catch (Exception ex)
					{
						Log("Grid extract item error: " + ex.Message);
					}
				}
			}
			catch (Exception ex2)
			{
				Log("Grids collection error: " + ex2.Message);
			}
			try
			{
				using FilteredElementCollector filteredElementCollector2 = new FilteredElementCollector(linkDocument);
				List<Level> list4 = (from Level l in filteredElementCollector2.OfClass(typeof(Level)).WhereElementIsNotElementType()
					orderby l.Elevation
					select l).ToList();
				Log($"Found {list4.Count} levels in link document.");
				foreach (Level item2 in list4)
				{
					try
					{
						double value2 = totalTransform.OfPoint(new XYZ(0.0, 0.0, item2.Elevation)).Z * 304.8;
						list2.Add(new DraftLevel(DraftLevelId.tkClqDctpf7(), item2.Name, Math.Round(value2, 1)));
					}
					catch (Exception ex3)
					{
						Log("Level extract item error: " + ex3.Message);
					}
				}
			}
			catch (Exception ex4)
			{
				Log("Levels collection error: " + ex4.Message);
			}
		}
		catch (Exception value3)
		{
			Log($"ExtractGridsAndLevels fatal error: {value3}");
		}
		Log($"ExtractGridsAndLevels finished: Grids={list.Count}, Levels={list2.Count}");
		return (list, list2);
	}

	public Dictionary<string, LinkUnderlayData> ptylOcfOZcH(Document document_0, long long_0, double double_0 = 1200.0)
	{
		Dictionary<string, LinkUnderlayData> dictionary = new Dictionary<string, LinkUnderlayData>(StringComparer.OrdinalIgnoreCase);
		try
		{
			Log($"ExtractArchitecturalUnderlay starting for linkId={long_0}, cao do mat cat={double_0:0}mm");
			RevitLinkInstance revitLinkInstance = iHQlOTQLBqf(document_0, long_0);
			if (revitLinkInstance == null)
			{
				return dictionary;
			}
			Document linkDocument = revitLinkInstance.GetLinkDocument();
			if (linkDocument == null)
			{
				return dictionary;
			}
			Transform totalTransform = revitLinkInstance.GetTotalTransform();
			List<Level> list = new List<Level>();
			try
			{
				using FilteredElementCollector filteredElementCollector = new FilteredElementCollector(linkDocument);
				list = (from Level l in filteredElementCollector.OfClass(typeof(Level)).WhereElementIsNotElementType()
					orderby l.Elevation
					select l).ToList();
			}
			catch (Exception ex)
			{
				Log("Error collecting levels for underlay: " + ex.Message);
			}
			Dictionary<ElementId, (string, double)> dictionary2 = new Dictionary<ElementId, (string, double)>();
			Dictionary<string, List<UnderlayWall>> dictionary3 = new Dictionary<string, List<UnderlayWall>>(StringComparer.OrdinalIgnoreCase);
			Dictionary<string, List<UnderlayDoor>> dictionary4 = new Dictionary<string, List<UnderlayDoor>>(StringComparer.OrdinalIgnoreCase);
			Dictionary<string, List<UnderlayWindow>> dictionary5 = new Dictionary<string, List<UnderlayWindow>>(StringComparer.OrdinalIgnoreCase);
			Dictionary<string, List<UnderlayColumn>> dictionary6 = new Dictionary<string, List<UnderlayColumn>>(StringComparer.OrdinalIgnoreCase);
			Dictionary<string, List<UnderlayStair>> dictionary7 = new Dictionary<string, List<UnderlayStair>>(StringComparer.OrdinalIgnoreCase);
			Dictionary<string, List<UnderlayFloor>> dictionary8 = new Dictionary<string, List<UnderlayFloor>>(StringComparer.OrdinalIgnoreCase);
			Dictionary<string, List<UnderlayFraming>> dictionary9 = new Dictionary<string, List<UnderlayFraming>>(StringComparer.OrdinalIgnoreCase);
			foreach (Level item2 in list)
			{
				double item = totalTransform.OfPoint(new XYZ(0.0, 0.0, item2.Elevation)).Z * 304.8;
				dictionary2[item2.Id] = (item2.Name, item);
				if (!dictionary3.ContainsKey(item2.Name))
				{
					dictionary3[item2.Name] = new List<UnderlayWall>();
				}
				if (!dictionary4.ContainsKey(item2.Name))
				{
					dictionary4[item2.Name] = new List<UnderlayDoor>();
				}
				if (!dictionary5.ContainsKey(item2.Name))
				{
					dictionary5[item2.Name] = new List<UnderlayWindow>();
				}
				if (!dictionary6.ContainsKey(item2.Name))
				{
					dictionary6[item2.Name] = new List<UnderlayColumn>();
				}
				if (!dictionary7.ContainsKey(item2.Name))
				{
					dictionary7[item2.Name] = new List<UnderlayStair>();
				}
				if (!dictionary8.ContainsKey(item2.Name))
				{
					dictionary8[item2.Name] = new List<UnderlayFloor>();
				}
				if (!dictionary9.ContainsKey(item2.Name))
				{
					dictionary9[item2.Name] = new List<UnderlayFraming>();
				}
			}
			List<(string, double)> list2 = (from l in list
				orderby l.Elevation
				select (Name: l.Name, ElevFeet: l.Elevation)).ToList();
			string text = ((list.Count <= 0) ? "Tầng trệt" : list[0].Name);
			if (!dictionary3.ContainsKey(text))
			{
				dictionary3[text] = new List<UnderlayWall>();
				dictionary4[text] = new List<UnderlayDoor>();
				dictionary5[text] = new List<UnderlayWindow>();
				dictionary6[text] = new List<UnderlayColumn>();
				dictionary7[text] = new List<UnderlayStair>();
				dictionary8[text] = new List<UnderlayFloor>();
				dictionary9[text] = new List<UnderlayFraming>();
			}
			try
			{
				List<Wall> list3;
				using (FilteredElementCollector filteredElementCollector2 = new FilteredElementCollector(linkDocument))
				{
					list3 = filteredElementCollector2.OfClass(typeof(Wall)).WhereElementIsNotElementType().Cast<Wall>()
						.ToList();
				}
				Log($"Found {list3.Count} walls in link document.");
				foreach (Wall item3 in list3)
				{
					try
					{
						double num = item3.Width * 304.8;
						if (!(num >= 50.0))
						{
							continue;
						}
						string text2 = aErlO3DdImO(linkDocument, item3, dictionary2, list2);
						if (string.IsNullOrEmpty(text2) || !dictionary3.ContainsKey(text2))
						{
							Log($"Wall {item3.Id} khong xac dinh duoc tang -> dua ve '{text}'.");
							text2 = text;
						}
						if (!(item3.Location is LocationCurve locationCurve) || !(locationCurve.Curve != null) || !locationCurve.Curve.IsBound)
						{
							continue;
						}
						Curve curve = locationCurve.Curve;
						XYZ xyz_ = totalTransform.OfPoint(curve.GetEndPoint(0));
						XYZ xyz_2 = totalTransform.OfPoint(curve.GetEndPoint(1));
						DraftPoint loI0k5lg2Z3RJo5lEPGj_ = OXKlOXmfEt3(xyz_);
						DraftPoint draftPoint_2 = OXKlOXmfEt3(xyz_2);
						DraftSegment noge7elgqlsPUyYRUQcm_ = new DraftSegment(loI0k5lg2Z3RJo5lEPGj_, draftPoint_2);
						if (!(noge7elgqlsPUyYRUQcm_.Length >= 50.0))
						{
							continue;
						}
						double double_1 = num;
						DraftSegment draftSegment_2 = noge7elgqlsPUyYRUQcm_;
						DraftSegment? nullable_ = null;
						DraftSegment? nullable_2 = null;
						huXlOQC2MM9(item3, totalTransform, curve, out noge7elgqlsPUyYRUQcm_, out draftSegment_2, out nullable_, out nullable_2, out double_1);
						if (!(double_1 >= 50.0) && num < 50.0)
						{
							continue;
						}
						List<DraftPoint> list4 = new List<DraftPoint>();
						if (!(curve is Line))
						{
							if (!(curve is Arc arc))
							{
								double num2 = num * 0.5;
								int num3 = 24;
								List<DraftPoint> list5 = new List<DraftPoint>(25);
								List<DraftPoint> list6 = new List<DraftPoint>(25);
								for (int num4 = 0; num4 <= num3; num4++)
								{
									double parameter = (double)num4 / (double)num3;
									XYZ xyz_3 = totalTransform.OfPoint(curve.Evaluate(parameter, normalized: true));
									XYZ xYZ = totalTransform.OfVector(curve.ComputeDerivatives(parameter, normalized: true).BasisX);
									DraftVector2 draftVector2 = new DraftVector2(xYZ.X, xYZ.Y).Mt9lgurumdG();
									DraftVector2 draftVector22 = new DraftVector2(0.0 - draftVector2.Y, draftVector2.X);
									DraftPoint draftPoint2 = OXKlOXmfEt3(xyz_3);
									list5.Add(draftPoint2 + draftVector22 * num2);
									list6.Add(draftPoint2 - draftVector22 * num2);
								}
								list4.AddRange(list5);
								list6.Reverse();
								list4.AddRange(list6);
							}
							else
							{
								double num5 = num * 0.5;
								double num6 = arc.Length * 304.8;
								int val = Math.Max(16, (int)Math.Ceiling(num6 / 40.0));
								val = Math.Min(val, 48);
								double endParameter = arc.GetEndParameter(0);
								double endParameter2 = arc.GetEndParameter(1);
								List<DraftPoint> list7 = new List<DraftPoint>(val + 1);
								List<DraftPoint> list8 = new List<DraftPoint>(val + 1);
								DraftPoint draftPoint3 = OXKlOXmfEt3(totalTransform.OfPoint(arc.Center));
								for (int num7 = 0; num7 <= val; num7++)
								{
									double parameter2 = endParameter + (endParameter2 - endParameter) * ((double)num7 / (double)val);
									DraftPoint draftPoint4 = OXKlOXmfEt3(totalTransform.OfPoint(arc.Evaluate(parameter2, normalized: false)));
									DraftVector2 draftVector23 = (draftPoint4 - draftPoint3).Mt9lgurumdG();
									list7.Add(draftPoint4 + draftVector23 * num5);
									list8.Add(draftPoint4 - draftVector23 * num5);
								}
								list4.AddRange(list7);
								list8.Reverse();
								list4.AddRange(list8);
							}
						}
						else
						{
							DraftVector2 draftVector24 = noge7elgqlsPUyYRUQcm_.Direction.Mt9lgurumdG();
							DraftVector2 draftVector25 = new DraftVector2(0.0 - draftVector24.Y, draftVector24.X) * (num * 0.5);
							list4.Add(noge7elgqlsPUyYRUQcm_.Start - draftVector25);
							list4.Add(noge7elgqlsPUyYRUQcm_.End - draftVector25);
							list4.Add(noge7elgqlsPUyYRUQcm_.End + draftVector25);
							list4.Add(noge7elgqlsPUyYRUQcm_.Start + draftVector25);
						}
						string string_ = "Tường kiến trúc";
						try
						{
							WallType wallType = item3.WallType;
							object obj;
							if (wallType != null)
							{
								obj = wallType.Name;
								if (obj != null)
								{
									goto IL_0726;
								}
							}
							else
							{
								obj = null;
							}
							obj = "Tường kiến trúc";
							goto IL_0726;
							IL_0726:
							string_ = (string)obj;
						}
						catch
						{
						}
						dictionary3[text2].Add(new UnderlayWall(list4, noge7elgqlsPUyYRUQcm_, num, text2, string_, double_1, draftSegment_2, nullable_, nullable_2));
					}
					catch (Exception ex2)
					{
						Log("Wall extract single item error: " + ex2.Message);
					}
				}
			}
			catch (Exception ex3)
			{
				Log("Walls collection error: " + ex3.Message);
			}
			try
			{
				List<FamilyInstance> list9;
				using (FilteredElementCollector filteredElementCollector3 = new FilteredElementCollector(linkDocument))
				{
					list9 = filteredElementCollector3.OfClass(typeof(FamilyInstance)).WhereElementIsNotElementType().Cast<FamilyInstance>()
						.ToList();
				}
				Log($"Found {list9.Count} family instances in link document.");
				Dictionary<string, int> dictionary10 = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
				foreach (FamilyInstance item4 in list9)
				{
					try
					{
						if (item4.Category == null)
						{
							continue;
						}
						long value = item4.Category.Id.Value;
						bool flag = value == -2000023L;
						bool flag2 = value == -2000014L;
						bool flag3 = value == -2000100L || value == -2001330L;
						bool flag4 = value == -2001320L;
						if (flag || flag2 || flag3 || flag4)
						{
							string text3 = aErlO3DdImO(linkDocument, item4, dictionary2, list2);
							if (string.IsNullOrEmpty(text3) || !dictionary4.ContainsKey(text3))
							{
								Log($"FamilyInstance {item4.Id} ({item4.Category?.Name}) khong xac dinh duoc tang -> dua ve '{text}'.");
								text3 = text;
							}
							if (!flag4)
							{
								if (!(item4.Location is LocationPoint { Point: not null } locationPoint))
								{
									continue;
								}
								XYZ xyz_4 = totalTransform.OfPoint(locationPoint.Point);
								DraftPoint hxiJrGeXFBw = OXKlOXmfEt3(xyz_4);
								DraftVector2 gn3RsClg81XuXEWYix6y_ = new DraftVector2(1.0, 0.0);
								try
								{
									XYZ xYZ2 = totalTransform.OfVector(item4.FacingOrientation);
									if (!double.IsNaN(xYZ2.X) && !double.IsNaN(xYZ2.Y))
									{
										DraftVector2 draftVector26 = new DraftVector2(xYZ2.X, xYZ2.Y);
										if (draftVector26.Length > 0.001)
										{
											gn3RsClg81XuXEWYix6y_ = draftVector26.Mt9lgurumdG();
										}
									}
								}
								catch
								{
								}
								if (!(flag | flag2))
								{
									if (!flag3)
									{
										continue;
									}
									double num8 = EjxlOrlG4eH(item4, bool_0: true);
									double num9 = EjxlOrlG4eH(item4, bool_0: false);
									bool flag5 = false;
									if (!(num8 > 10.0) || num9 <= 10.0)
									{
										(double, double)? tuple = Ed5lOBDCbyU(item4);
										if (tuple.HasValue)
										{
											if (!(num8 > 10.0))
											{
												num8 = tuple.Value.Item1;
											}
											if (!(num9 > 10.0))
											{
												num9 = tuple.Value.Item2;
											}
											flag5 = true;
										}
									}
									if (!(num9 > 10.0))
									{
										num9 = num8;
									}
									if (!(num8 > 10.0))
									{
										num8 = 220.0;
									}
									if (!(num9 > 10.0))
									{
										num9 = 220.0;
									}
									double num10 = 0.0;
									if (!flag5)
									{
										try
										{
											XYZ handOrientation = item4.HandOrientation;
											XYZ xYZ3 = totalTransform.OfVector(handOrientation);
											if (!double.IsNaN(xYZ3.X) && !double.IsNaN(xYZ3.Y) && xYZ3.X * xYZ3.X + xYZ3.Y * xYZ3.Y > 0.0001)
											{
												num10 = Math.Atan2(xYZ3.Y, xYZ3.X) * 180.0 / Math.PI;
											}
										}
										catch
										{
										}
									}
									for (; num10 < 0.0; num10 += 360.0)
									{
									}
									while (num10 >= 360.0)
									{
										num10 -= 360.0;
									}
									if (Math.Abs(num10 - 0.0) >= 0.2 && !(Math.Abs(num10 - 180.0) < 0.2) && Math.Abs(num10 - 360.0) >= 0.2)
									{
										num10 = ((Math.Abs(num10 - 90.0) >= 0.2 && Math.Abs(num10 - 270.0) >= 0.2) ? Math.Round(num10, 1) : 90.0);
									}
									else
									{
										num10 = 0.0;
									}
									double num11 = num10 * Math.PI / 180.0;
									double fLBJrhagNuH = Math.Cos(num11);
									double zseJrw1UdLY = Math.Sin(num11);
									double num12 = num8 * 0.5;
									double num13 = num9 * 0.5;
									List<DraftPoint> ireadOnlyList_ = new DraftPoint[4]
									{
										new DraftPoint(0.0 - num12, 0.0 - num13),
										new DraftPoint(num12, 0.0 - num13),
										new DraftPoint(num12, num13),
										new DraftPoint(0.0 - num12, num13)
									}.Select((DraftPoint p) => new DraftPoint(hxiJrGeXFBw.X + p.X * fLBJrhagNuH - p.Y * zseJrw1UdLY, hxiJrGeXFBw.Y + p.X * zseJrw1UdLY + p.Y * fLBJrhagNuH)).ToList();
									string text4 = "Cột kiến trúc";
									try
									{
										FamilySymbol symbol = item4.Symbol;
										object obj5;
										if (symbol != null)
										{
											obj5 = symbol.Name;
											if (obj5 != null)
											{
												goto IL_12ec;
											}
										}
										else
										{
											obj5 = null;
										}
										obj5 = text4;
										goto IL_12ec;
										IL_12ec:
										text4 = (string)obj5;
									}
									catch
									{
									}
									double num14 = double.MaxValue;
									double num15 = double.MinValue;
									bool flag6 = false;
									try
									{
										BoundingBoxXYZ boundingBoxXYZ = ((Element)item4).get_BoundingBox((View)null);
										if (boundingBoxXYZ != null)
										{
											num14 = boundingBoxXYZ.Min.Z;
											num15 = boundingBoxXYZ.Max.Z;
											flag6 = true;
										}
									}
									catch
									{
									}
									if (!flag6)
									{
										try
										{
											double num16 = (linkDocument.GetElement(item4.LevelId) as Level)?.Elevation ?? 0.0;
											Parameter parameter3 = ((Element)item4).get_Parameter(BuiltInParameter.FAMILY_BASE_LEVEL_OFFSET_PARAM) ?? ((Element)item4).get_Parameter(BuiltInParameter.SCHEDULE_BASE_LEVEL_OFFSET_PARAM);
											if (parameter3 != null)
											{
												num16 += parameter3.AsDouble();
											}
											num14 = num16;
											Parameter parameter4 = ((Element)item4).get_Parameter(BuiltInParameter.FAMILY_TOP_LEVEL_PARAM) ?? ((Element)item4).get_Parameter(BuiltInParameter.SCHEDULE_TOP_LEVEL_PARAM);
											if (parameter4 != null && parameter4.StorageType == StorageType.ElementId && linkDocument.GetElement(parameter4.AsElementId()) is Level { Elevation: var num17 })
											{
												Parameter parameter5 = ((Element)item4).get_Parameter(BuiltInParameter.FAMILY_TOP_LEVEL_OFFSET_PARAM) ?? ((Element)item4).get_Parameter(BuiltInParameter.SCHEDULE_TOP_LEVEL_OFFSET_PARAM);
												if (parameter5 != null)
												{
													num17 += parameter5.AsDouble();
												}
												num15 = num17;
												flag6 = true;
											}
										}
										catch
										{
										}
									}
									List<string> list10 = new List<string>();
									if (flag6 && num15 > num14 + 1.0 && list2.Count > 0)
									{
										foreach (var item5 in list2)
										{
											if (item5.Item2 >= num14 - 1.0 && item5.Item2 < num15 - 0.5)
											{
												list10.Add(item5.Item1);
											}
										}
									}
									if (list10.Count == 0)
									{
										list10.Add(text3);
									}
									foreach (string item6 in list10)
									{
										if (dictionary6.ContainsKey(item6))
										{
											dictionary6[item6].Add(new UnderlayColumn(hxiJrGeXFBw, ireadOnlyList_, num8, num9, item6, text4, num10));
										}
									}
									continue;
								}
								double num18 = llClOwiU1nd(item4, BuiltInParameter.FAMILY_WIDTH_PARAM);
								if (!(num18 > 10.0))
								{
									num18 = llClOwiU1nd(item4, BuiltInParameter.FAMILY_WIDTH_PARAM);
								}
								if (!(num18 > 10.0))
								{
									num18 = llClOwiU1nd(item4, BuiltInParameter.FAMILY_WIDTH_PARAM);
								}
								if (!(num18 > 10.0))
								{
									num18 = 900.0;
								}
								string text5 = ((!flag) ? "Cửa sổ" : "Cửa đi");
								try
								{
									FamilySymbol symbol2 = item4.Symbol;
									object obj9;
									if (symbol2 != null)
									{
										obj9 = symbol2.Name;
										if (obj9 != null)
										{
											goto IL_0fdf;
										}
									}
									else
									{
										obj9 = null;
									}
									obj9 = text5;
									goto IL_0fdf;
									IL_0fdf:
									text5 = (string)obj9;
								}
								catch
								{
								}
								if (!flag)
								{
									double double_2 = 150.0;
									dictionary5[text3].Add(new UnderlayWindow(hxiJrGeXFBw, gn3RsClg81XuXEWYix6y_, num18, double_2, text3, text5));
								}
								else
								{
									DraftVector2 draftVector27 = gn3RsClg81XuXEWYix6y_.SV0lg1UGYiP();
									DraftPoint draftPoint_3 = hxiJrGeXFBw - draftVector27 * (num18 * 0.5);
									dictionary4[text3].Add(new UnderlayDoor(hxiJrGeXFBw, gn3RsClg81XuXEWYix6y_, num18, draftPoint_3, 90.0, text3, text5));
								}
								continue;
							}
							if (!(item4.Location is LocationCurve locationCurve2) || !(locationCurve2.Curve != null))
							{
								continue;
							}
							Curve curve2 = locationCurve2.Curve;
							bool bool_ = false;
							DraftPoint? nullable_3 = null;
							DraftPoint draftPoint_4;
							DraftPoint draftPoint_5;
							if (!(curve2 is Arc arc2))
							{
								XYZ xyz_5 = totalTransform.OfPoint(curve2.GetEndPoint(0));
								XYZ xyz_6 = totalTransform.OfPoint(curve2.GetEndPoint(1));
								draftPoint_4 = OXKlOXmfEt3(xyz_5);
								draftPoint_5 = OXKlOXmfEt3(xyz_6);
							}
							else
							{
								XYZ xyz_7 = totalTransform.OfPoint(arc2.GetEndPoint(0));
								XYZ xyz_8 = totalTransform.OfPoint(arc2.GetEndPoint(1));
								XYZ xyz_9 = totalTransform.OfPoint(arc2.Evaluate(0.5, normalized: true));
								draftPoint_4 = OXKlOXmfEt3(xyz_7);
								draftPoint_5 = OXKlOXmfEt3(xyz_8);
								bool_ = true;
								nullable_3 = OXKlOXmfEt3(xyz_9);
							}
							double num19 = llClOwiU1nd(item4, BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH);
							if (!(num19 > 10.0))
							{
								num19 = llClOwiU1nd(item4, BuiltInParameter.FAMILY_WIDTH_PARAM);
							}
							if (!(num19 > 10.0))
							{
								num19 = EjxlOrlG4eH(item4, bool_0: true);
							}
							double num20 = llClOwiU1nd(item4, BuiltInParameter.STRUCTURAL_SECTION_COMMON_HEIGHT);
							if (!(num20 > 10.0))
							{
								num20 = llClOwiU1nd(item4, BuiltInParameter.FAMILY_HEIGHT_PARAM);
							}
							if (!(num20 > 10.0))
							{
								num20 = EjxlOrlG4eH(item4, bool_0: false);
							}
							if (!(num19 > 10.0) || num20 <= 10.0)
							{
								(double, double)? tuple2 = Ed5lOBDCbyU(item4);
								if (tuple2.HasValue)
								{
									if (!(num19 > 10.0))
									{
										num19 = Math.Min(tuple2.Value.Item1, tuple2.Value.Item2);
									}
									if (num20 <= 10.0)
									{
										num20 = Math.Max(tuple2.Value.Item1, tuple2.Value.Item2);
									}
								}
							}
							if (!(num19 > 10.0))
							{
								num19 = 200.0;
							}
							if (!(num20 > 10.0))
							{
								num20 = 350.0;
							}
							string text6 = "Dầm kết cấu";
							try
							{
								FamilySymbol symbol3 = item4.Symbol;
								object obj11;
								if (symbol3 != null)
								{
									obj11 = symbol3.Name;
									if (obj11 != null)
									{
										goto IL_0c71;
									}
								}
								else
								{
									obj11 = null;
								}
								obj11 = text6;
								goto IL_0c71;
								IL_0c71:
								text6 = (string)obj11;
							}
							catch
							{
							}
							double double_3 = 0.0;
							try
							{
								Parameter parameter6 = ((Element)item4).get_Parameter(BuiltInParameter.STRUCTURAL_BEAM_END0_ELEVATION);
								if (parameter6 != null)
								{
									double_3 = parameter6.AsDouble() * 304.8;
								}
							}
							catch
							{
							}
							dictionary9[text3].Add(new UnderlayFraming(draftPoint_4, draftPoint_5, bool_, nullable_3, num19, num20, text3, text6, double_3));
							continue;
						}
						string key = item4.Category.Name ?? "?";
						dictionary10.TryGetValue(key, out var value2);
						dictionary10[key] = value2 + 1;
					}
					catch (Exception ex4)
					{
						Log("FamilyInstance extract item error: " + ex4.Message);
					}
				}
				foreach (KeyValuePair<string, int> item7 in dictionary10.OrderByDescending((KeyValuePair<string, int> k) => k.Value).Take(15))
				{
					Log($"  Bo qua category '{item7.Key}': {item7.Value} instance.");
				}
			}
			catch (Exception ex5)
			{
				Log("FamilyInstances collection error: " + ex5.Message);
			}
			try
			{
				List<Element> list11;
				using (FilteredElementCollector filteredElementCollector4 = new FilteredElementCollector(linkDocument))
				{
					list11 = filteredElementCollector4.OfCategory(BuiltInCategory.OST_Stairs).WhereElementIsNotElementType().ToList();
				}
				Log($"Found {list11.Count} stairs in link document.");
				foreach (Element item8 in list11)
				{
					try
					{
						string text7 = aErlO3DdImO(linkDocument, item8, dictionary2, list2);
						if (string.IsNullOrEmpty(text7) || !dictionary7.ContainsKey(text7))
						{
							Log($"Stair {item8.Id} khong xac dinh duoc tang -> dua ve '{text}'.");
							text7 = text;
						}
						p5fJ2CJrCu5ulUXbOUhZ p5fJ2CJrCu5ulUXbOUhZ2 = new p5fJ2CJrCu5ulUXbOUhZ(totalTransform);
						try
						{
							Options options = new Options
							{
								DetailLevel = ViewDetailLevel.Coarse
							};
							GeometryElement geometryElement = item8.get_Geometry(options);
							if (geometryElement != null)
							{
								p5fJ2CJrCu5ulUXbOUhZ2.Add(geometryElement, 0);
							}
						}
						catch (Exception ex6)
						{
							Log($"Stair {item8.Id} geometry error: {ex6.Message}");
						}
						if (!p5fJ2CJrCu5ulUXbOUhZ2.HasGeometry)
						{
							try
							{
								BoundingBoxXYZ boundingBoxXYZ2 = item8.get_BoundingBox((View)null);
								if (boundingBoxXYZ2 != null)
								{
									p5fJ2CJrCu5ulUXbOUhZ2.mpcJri3CjRO(boundingBoxXYZ2.Min);
									p5fJ2CJrCu5ulUXbOUhZ2.mpcJri3CjRO(new XYZ(boundingBoxXYZ2.Max.X, boundingBoxXYZ2.Max.Y, boundingBoxXYZ2.Min.Z));
								}
							}
							catch
							{
							}
						}
						double minX = p5fJ2CJrCu5ulUXbOUhZ2.MinX;
						double minY = p5fJ2CJrCu5ulUXbOUhZ2.MinY;
						double maxX = p5fJ2CJrCu5ulUXbOUhZ2.MaxX;
						double maxY = p5fJ2CJrCu5ulUXbOUhZ2.MaxY;
						bool hasGeometry = p5fJ2CJrCu5ulUXbOUhZ2.HasGeometry;
						if (!hasGeometry)
						{
							Log($"Stair {item8.Id} khong lay duoc hinh hoc -> bo qua.");
						}
						if (hasGeometry && maxX > minX && maxY > minY)
						{
							double double_4 = minX * 304.8;
							double num21 = minY * 304.8;
							double double_5 = maxX * 304.8;
							double num22 = maxY * 304.8;
							List<DraftPoint> ireadOnlyList_2 = new List<DraftPoint>
							{
								new DraftPoint(double_4, num21),
								new DraftPoint(double_5, num21),
								new DraftPoint(double_5, num22),
								new DraftPoint(double_4, num22)
							};
							List<DraftSegment> list12 = new List<DraftSegment>();
							double num23 = (num22 - num21) / 10.0;
							for (int num24 = 1; num24 < 10; num24++)
							{
								double double_6 = num21 + (double)num24 * num23;
								list12.Add(new DraftSegment(new DraftPoint(double_4, double_6), new DraftPoint(double_5, double_6)));
							}
							dictionary7[text7].Add(new UnderlayStair(ireadOnlyList_2, list12, text7));
						}
					}
					catch (Exception ex7)
					{
						Log("Stair extract single item error: " + ex7.Message);
					}
				}
			}
			catch (Exception ex8)
			{
				Log("Stairs collection error: " + ex8.Message);
			}
			try
			{
				List<Floor> list13;
				using (FilteredElementCollector filteredElementCollector5 = new FilteredElementCollector(linkDocument))
				{
					list13 = filteredElementCollector5.OfClass(typeof(Floor)).WhereElementIsNotElementType().Cast<Floor>()
						.ToList();
				}
				Log($"Found {list13.Count} floors in link document.");
				foreach (Floor item9 in list13)
				{
					try
					{
						string text8 = aErlO3DdImO(linkDocument, item9, dictionary2, list2);
						if (string.IsNullOrEmpty(text8) || !dictionary8.ContainsKey(text8))
						{
							text8 = text;
						}
						string string_2 = "Sàn kiến trúc";
						try
						{
							FloorType floorType = item9.FloorType;
							object obj15;
							if (floorType != null)
							{
								obj15 = floorType.Name;
								if (obj15 != null)
								{
									goto IL_1b9b;
								}
							}
							else
							{
								obj15 = null;
							}
							obj15 = "Sàn kiến trúc";
							goto IL_1b9b;
							IL_1b9b:
							string_2 = (string)obj15;
						}
						catch
						{
						}
						Options options2 = new Options
						{
							DetailLevel = ViewDetailLevel.Medium,
							ComputeReferences = false
						};
						GeometryElement geometryElement2 = ((Element)item9).get_Geometry(options2);
						if (geometryElement2 == null)
						{
							continue;
						}
						List<PlanarFace> list14 = new List<PlanarFace>();
						IpIlO0HKrO8(geometryElement2, list14);
						foreach (PlanarFace item10 in list14)
						{
							IList<CurveLoop> edgesAsCurveLoops = item10.GetEdgesAsCurveLoops();
							if (edgesAsCurveLoops == null || edgesAsCurveLoops.Count == 0)
							{
								continue;
							}
							List<DraftPoint> list15 = KvFlO20tT6R(edgesAsCurveLoops[0], totalTransform);
							if (list15.Count < 3)
							{
								continue;
							}
							List<IReadOnlyList<DraftPoint>> list16 = new List<IReadOnlyList<DraftPoint>>();
							for (int num25 = 1; num25 < edgesAsCurveLoops.Count; num25++)
							{
								List<DraftPoint> list17 = KvFlO20tT6R(edgesAsCurveLoops[num25], totalTransform);
								if (list17.Count >= 3)
								{
									list16.Add(list17);
								}
							}
							double double_7 = 0.0;
							try
							{
								Parameter parameter7 = ((Element)item9).get_Parameter(BuiltInParameter.FLOOR_HEIGHTABOVELEVEL_PARAM);
								if (parameter7 != null)
								{
									double_7 = parameter7.AsDouble() * 304.8;
								}
							}
							catch
							{
							}
							double double_8 = 100.0;
							try
							{
								FloorType floorType2 = item9.FloorType;
								object obj18;
								if (floorType2 != null)
								{
									obj18 = ((Element)floorType2).get_Parameter(BuiltInParameter.STRUCTURAL_FLOOR_CORE_THICKNESS);
									if (obj18 != null)
									{
										goto IL_1cd2;
									}
								}
								else
								{
									obj18 = null;
								}
								obj18 = ((Element)item9.FloorType)?.get_Parameter(BuiltInParameter.FLOOR_ATTR_DEFAULT_THICKNESS_PARAM);
								goto IL_1cd2;
								IL_1cd2:
								Parameter parameter8 = (Parameter)obj18;
								if (parameter8 != null && parameter8.AsDouble() > 0.001)
								{
									double_8 = Math.Round(parameter8.AsDouble() * 304.8);
								}
							}
							catch
							{
							}
							dictionary8[text8].Add(new UnderlayFloor(list15, list16, double_7, text8, string_2, double_8));
						}
					}
					catch (Exception ex9)
					{
						Log("Floor extract single item error: " + ex9.Message);
					}
				}
			}
			catch (Exception ex10)
			{
				Log("Floors collection error: " + ex10.Message);
			}
			foreach (KeyValuePair<string, List<UnderlayWall>> item11 in dictionary3)
			{
				string wySJr6xcmRh = item11.Key;
				double num26 = 0.0;
				double double_9 = 0.0;
				Level level2 = list.FirstOrDefault((Level l) => string.Equals(l.Name, wySJr6xcmRh, StringComparison.OrdinalIgnoreCase));
				if (level2 != null)
				{
					double_9 = level2.Elevation;
					if (dictionary2.TryGetValue(level2.Id, out var value3))
					{
						num26 = value3.Item2;
					}
				}
				Stopwatch stopwatch = Stopwatch.StartNew();
				List<UnderlayOutline> list18 = VMolORpr7Sw(linkDocument, totalTransform, double_9, double_0);
				stopwatch.Stop();
				Log($"  Tang '{wySJr6xcmRh}': cat duoc {list18.Count} duong bao trong {stopwatch.ElapsedMilliseconds}ms (cao do tuyet doi {num26 + double_0:0}mm).");
				List<UnderlayWall> ireadOnlyList_3 = AutoStructureGenerator.HyIMs87KKdv(C9UlO6bEnyJ((!dictionary3.TryGetValue(wySJr6xcmRh, out var value4)) ? new List<UnderlayWall>() : value4, list18));
				List<UnderlayColumn> ireadOnlyList_4 = AutoStructureGenerator.YqGMs5QICc6((!dictionary6.TryGetValue(wySJr6xcmRh, out var value5)) ? new List<UnderlayColumn>() : value5);
				dictionary[wySJr6xcmRh] = new LinkUnderlayData(wySJr6xcmRh, num26, ireadOnlyList_3, (!dictionary4.TryGetValue(wySJr6xcmRh, out var value6)) ? new List<UnderlayDoor>() : value6, (!dictionary5.TryGetValue(wySJr6xcmRh, out var value7)) ? new List<UnderlayWindow>() : value7, ireadOnlyList_4, (!dictionary7.TryGetValue(wySJr6xcmRh, out var value8)) ? new List<UnderlayStair>() : value8, list18, (!dictionary8.TryGetValue(wySJr6xcmRh, out var value9)) ? new List<UnderlayFloor>() : value9, (!dictionary9.TryGetValue(wySJr6xcmRh, out var value10)) ? new List<UnderlayFraming>() : value10);
			}
			foreach (KeyValuePair<string, LinkUnderlayData> item12 in dictionary)
			{
				LinkUnderlayData value11 = item12.Value;
				Log($"  Tang '{item12.Key}' (cao do {value11.ElevationMm:0}mm): tuong={value11.Walls.Count}, cua di={value11.Doors.Count}, cua so={value11.Windows.Count}, cot={value11.Columns.Count}, dam={value11.Framings.Count}, san={value11.Floors.Count}, thang={value11.Stairs.Count}, duong bao cat={value11.Outlines.Count}");
			}
		}
		catch (Exception value12)
		{
			Log($"ExtractArchitecturalUnderlay fatal error: {value12}");
		}
		Log($"ExtractArchitecturalUnderlay finished with {dictionary.Count} level underlays.");
		return dictionary;
	}

	private static RevitLinkInstance? iHQlOTQLBqf(Document document_0, long long_0)
	{
		try
		{
			using FilteredElementCollector filteredElementCollector = new FilteredElementCollector(document_0);
			return filteredElementCollector.OfClass(typeof(RevitLinkInstance)).WhereElementIsNotElementType().Cast<RevitLinkInstance>()
				.FirstOrDefault((RevitLinkInstance l) => h9KlOy9NmtQ(l.Id) == long_0);
		}
		catch
		{
			return null;
		}
	}

	private static string GetLevelName(Document doc, ElementId levelId, Dictionary<ElementId, (string Name, double ElevMm)> levelMap)
	{
		try
		{
			if (levelId != ElementId.InvalidElementId && levelMap.TryGetValue(levelId, out (string, double) value))
			{
				return value.Item1;
			}
			if (levelId != ElementId.InvalidElementId && doc.GetElement(levelId) is Level { Name: var name })
			{
				return name;
			}
		}
		catch
		{
		}
		return string.Empty;
	}

	private static string aErlO3DdImO(Document document_0, Element element_0, Dictionary<ElementId, (string, double)> levelMap, List<(string, double)> levelsByElevation)
	{
		try
		{
			string levelName = GetLevelName(document_0, element_0.LevelId, levelMap);
			if (!string.IsNullOrEmpty(levelName))
			{
				return levelName;
			}
			BuiltInParameter[] array = pjNlOSXP5fy;
			foreach (BuiltInParameter parameterId in array)
			{
				try
				{
					Parameter parameter = element_0.get_Parameter(parameterId);
					if (parameter != null && parameter.StorageType == StorageType.ElementId)
					{
						string levelName2 = GetLevelName(document_0, parameter.AsElementId(), levelMap);
						if (!string.IsNullOrEmpty(levelName2))
						{
							return levelName2;
						}
					}
				}
				catch
				{
				}
			}
			if (element_0 is FamilyInstance { Host: not null } familyInstance)
			{
				string levelName3 = GetLevelName(document_0, familyInstance.Host.LevelId, levelMap);
				if (!string.IsNullOrEmpty(levelName3))
				{
					return levelName3;
				}
				array = pjNlOSXP5fy;
				foreach (BuiltInParameter parameterId2 in array)
				{
					try
					{
						Parameter parameter2 = familyInstance.Host.get_Parameter(parameterId2);
						if (parameter2 != null && parameter2.StorageType == StorageType.ElementId)
						{
							string levelName4 = GetLevelName(document_0, parameter2.AsElementId(), levelMap);
							if (!string.IsNullOrEmpty(levelName4))
							{
								return levelName4;
							}
						}
					}
					catch
					{
					}
				}
			}
			double? num = hGalOG0l5LD(element_0);
			if (num.HasValue)
			{
				return oAmlOhBOQ3x(num.Value, levelsByElevation);
			}
		}
		catch
		{
		}
		return string.Empty;
	}

	private static UnderlayOutlineKind qbtlOZ5angB(Element element_0, BuiltInCategory builtInCategory_0, UnderlayOutlineKind underlayOutlineKind_0)
	{
		if (builtInCategory_0 == BuiltInCategory.OST_GenericModel || builtInCategory_0 == BuiltInCategory.OST_SpecialityEquipment)
		{
			string text = (element_0.Name + " " + element_0.Category?.Name).ToLowerInvariant();
			if (text.Contains("tường") || text.Contains("tuong") || text.Contains("wall") || text.Contains("vách") || text.Contains("vach"))
			{
				return UnderlayOutlineKind.Wall;
			}
			if (!text.Contains("cột") && !text.Contains("cot") && !text.Contains("column") && !text.Contains("pillar"))
			{
				if (text.Contains("cửa") || text.Contains("cua") || text.Contains("door") || text.Contains("window"))
				{
					return UnderlayOutlineKind.DoorWindow;
				}
				if (text.Contains("thang") || text.Contains("stair") || text.Contains("railing") || text.Contains("lan can") || text.Contains("tay vịn"))
				{
					return UnderlayOutlineKind.Stair;
				}
				if (text.Contains("wc") || text.Contains("toilet") || text.Contains("lavabo") || text.Contains("bồn") || text.Contains("bon") || text.Contains("chậu") || text.Contains("vòi") || text.Contains("tắm") || text.Contains("plumb"))
				{
					return UnderlayOutlineKind.Plumbing;
				}
				if (text.Contains("sàn") || text.Contains("san") || text.Contains("floor") || text.Contains("slab") || text.Contains("trần") || text.Contains("mái") || text.Contains("roof") || text.Contains("ceiling"))
				{
					return UnderlayOutlineKind.Floor;
				}
				return UnderlayOutlineKind.Furniture;
			}
			return UnderlayOutlineKind.Column;
		}
		return underlayOutlineKind_0;
	}

	private static UnderlayOutlineKind OSClOPk9QF7(string string_0)
	{
		string text = (string_0 ?? string.Empty).ToLowerInvariant();
		if (text.Contains("tường") || text.Contains("tuong") || text.Contains("wall") || text.Contains("vách"))
		{
			return UnderlayOutlineKind.Wall;
		}
		if (text.Contains("cột") || text.Contains("cot") || text.Contains("column"))
		{
			return UnderlayOutlineKind.Column;
		}
		if (!text.Contains("cửa") && !text.Contains("cua") && !text.Contains("door") && !text.Contains("window"))
		{
			if (text.Contains("thang") || text.Contains("stair") || text.Contains("railing") || text.Contains("lan can"))
			{
				return UnderlayOutlineKind.Stair;
			}
			if (!text.Contains("sàn") && !text.Contains("san") && !text.Contains("floor") && !text.Contains("mái") && !text.Contains("trần"))
			{
				if (!text.Contains("wc") && !text.Contains("toilet") && !text.Contains("lavabo") && !text.Contains("bồn") && !text.Contains("chậu") && !text.Contains("tắm"))
				{
					if (text.Contains("nội thất") || text.Contains("noi that") || text.Contains("furniture") || text.Contains("bàn") || text.Contains("ghế") || text.Contains("giường") || text.Contains("tủ") || text.Contains("kệ") || text.Contains("bếp"))
					{
						return UnderlayOutlineKind.Furniture;
					}
					return UnderlayOutlineKind.Other;
				}
				return UnderlayOutlineKind.Plumbing;
			}
			return UnderlayOutlineKind.Floor;
		}
		return UnderlayOutlineKind.DoorWindow;
	}

	private List<UnderlayOutline> VMolORpr7Sw(Document document_0, Transform transform_0, double double_0, double double_1)
	{
		List<UnderlayOutline> list = new List<UnderlayOutline>();
		double num = double_0 + double_1 * 0.0032808398950131233;
		Solid solid = wqElOJOB7h4(document_0, num);
		if (!(solid == null))
		{
			Options options = new Options
			{
				DetailLevel = ViewDetailLevel.Fine,
				ComputeReferences = false,
				IncludeNonVisibleObjects = false
			};
			foreach (KeyValuePair<BuiltInCategory, UnderlayOutlineKind> item in LWKlOWiXjP8)
			{
				List<Element> list2;
				try
				{
					using FilteredElementCollector filteredElementCollector = new FilteredElementCollector(document_0);
					list2 = filteredElementCollector.OfCategory(item.Key).WhereElementIsNotElementType().ToList();
				}
				catch (Exception ex)
				{
					Log($"  Cat category {item.Key} loi khi thu thap: {ex.Message}");
					continue;
				}
				foreach (Element item2 in list2)
				{
					try
					{
						if (item2 is Wall wall && wall.Width * 304.8 < 50.0)
						{
							continue;
						}
						BoundingBoxXYZ boundingBoxXYZ = item2.get_BoundingBox((View)null);
						if (boundingBoxXYZ == null)
						{
							continue;
						}
						UnderlayOutlineKind underlayOutlineKind = qbtlOZ5angB(item2, item.Key, item.Value);
						bool num2 = underlayOutlineKind == UnderlayOutlineKind.Furniture || underlayOutlineKind == UnderlayOutlineKind.Plumbing;
						bool flag = underlayOutlineKind == UnderlayOutlineKind.Framing || underlayOutlineKind == UnderlayOutlineKind.Foundation || underlayOutlineKind == UnderlayOutlineKind.Floor || underlayOutlineKind == UnderlayOutlineKind.Roof || underlayOutlineKind == UnderlayOutlineKind.Ceiling || underlayOutlineKind == UnderlayOutlineKind.Other;
						object obj;
						if (!num2)
						{
							Category category = item2.Category;
							if (category != null)
							{
								obj = category.Name;
								if (obj != null)
								{
									goto IL_0160;
								}
							}
							else
							{
								obj = null;
							}
							obj = item.Key.ToString();
							goto IL_0160;
						}
						if (boundingBoxXYZ.Max.Z < double_0 - 0.5 || !(boundingBoxXYZ.Min.Z <= double_0 + 11.0))
						{
							continue;
						}
						Category category2 = item2.Category;
						object obj2;
						if (category2 != null)
						{
							obj2 = category2.Name;
							if (obj2 != null)
							{
								goto IL_021e;
							}
						}
						else
						{
							obj2 = null;
						}
						obj2 = item.Key.ToString();
						goto IL_021e;
						IL_021e:
						string string_ = (string)obj2;
						w3vlOf1q77h(item2, transform_0, underlayOutlineKind, string_, list);
						continue;
						IL_0160:
						string text = (string)obj;
						if (boundingBoxXYZ.Max.Z < num || !(boundingBoxXYZ.Min.Z <= num))
						{
							if (flag && boundingBoxXYZ.Max.Z >= double_0 - 2.0 && boundingBoxXYZ.Min.Z <= double_0 + 14.0)
							{
								w3vlOf1q77h(item2, transform_0, underlayOutlineKind, text, list);
							}
							continue;
						}
						GeometryElement geometryElement = item2.get_Geometry(options);
						if (!(geometryElement != null))
						{
							continue;
						}
						List<Solid> list3 = new List<Solid>();
						wIqlOvUFB1m(geometryElement, list3, 0);
						foreach (Solid item3 in list3)
						{
							foreach (List<DraftPoint> item4 in FEglObcGhst(item3, solid, transform_0))
							{
								list.Add(new UnderlayOutline(item4, underlayOutlineKind, text));
							}
						}
					}
					catch (Exception ex2)
					{
						Log($"  Cat cau kien {item2.Id} loi: {ex2.Message}");
					}
				}
			}
			try
			{
				using FilteredElementCollector filteredElementCollector2 = new FilteredElementCollector(document_0);
				foreach (CurveElement item5 in filteredElementCollector2.OfClass(typeof(CurveElement)).WhereElementIsNotElementType().Cast<CurveElement>()
					.ToList())
				{
					try
					{
						Curve geometryCurve = item5.GeometryCurve;
						if (geometryCurve == null || !geometryCurve.IsBound)
						{
							continue;
						}
						XYZ xYZ = transform_0.OfPoint(geometryCurve.GetEndPoint(0));
						XYZ xYZ2 = transform_0.OfPoint(geometryCurve.GetEndPoint(1));
						double num3 = (xYZ.Z + xYZ2.Z) * 0.5;
						if (!(num3 >= double_0 - 1.5) || !(num3 <= double_0 + 14.0))
						{
							continue;
						}
						List<DraftPoint> ireadOnlyList_ = new List<DraftPoint>
						{
							new DraftPoint(xYZ.X * 304.8, xYZ.Y * 304.8),
							new DraftPoint(xYZ2.X * 304.8, xYZ2.Y * 304.8)
						};
						Category category3 = item5.Category;
						object obj3;
						if (category3 != null)
						{
							obj3 = category3.Name;
							if (obj3 != null)
							{
								goto IL_0528;
							}
						}
						else
						{
							obj3 = null;
						}
						obj3 = "Đường nét link";
						goto IL_0528;
						IL_0528:
						string text2 = (string)obj3;
						UnderlayOutlineKind underlayOutlineKind_ = OSClOPk9QF7(text2);
						list.Add(new UnderlayOutline(ireadOnlyList_, underlayOutlineKind_, text2));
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
		Log($"  Khong tao duoc lat cat tai Z={num:0.00}ft -> bo qua duong bao that.");
		return list;
	}

	private static Solid? wqElOJOB7h4(Document document_0, double double_0)
	{
		try
		{
			double num = double.MaxValue;
			double num2 = double.MaxValue;
			double num3 = double.MinValue;
			double num4 = double.MinValue;
			using (FilteredElementCollector filteredElementCollector = new FilteredElementCollector(document_0))
			{
				foreach (Element item2 in filteredElementCollector.WhereElementIsNotElementType())
				{
					if (!(item2 is View) && !(item2 is Level) && !(item2 is Grid) && !(item2 is Material) && !(item2 is SketchPlane))
					{
						BoundingBoxXYZ boundingBoxXYZ = null;
						try
						{
							boundingBoxXYZ = item2.get_BoundingBox((View)null);
						}
						catch
						{
						}
						if (boundingBoxXYZ != null && !(Math.Abs(boundingBoxXYZ.Min.X) > 50000.0) && !(Math.Abs(boundingBoxXYZ.Max.X) > 50000.0))
						{
							num = Math.Min(num, boundingBoxXYZ.Min.X);
							num2 = Math.Min(num2, boundingBoxXYZ.Min.Y);
							num3 = Math.Max(num3, boundingBoxXYZ.Max.X);
							num4 = Math.Max(num4, boundingBoxXYZ.Max.Y);
						}
					}
				}
			}
			if (!(num <= num3) || !(num2 <= num4))
			{
				return null;
			}
			num -= 50.0;
			num2 -= 50.0;
			num3 += 50.0;
			num4 += 50.0;
			double z = double_0 - 0.01;
			XYZ[] array = new XYZ[4]
			{
				new XYZ(num, num2, z),
				new XYZ(num3, num2, z),
				new XYZ(num3, num4, z),
				new XYZ(num, num4, z)
			};
			CurveLoop item = CurveLoop.Create(new List<Curve>
			{
				Line.CreateBound(array[0], array[1]),
				Line.CreateBound(array[1], array[2]),
				Line.CreateBound(array[2], array[3]),
				Line.CreateBound(array[3], array[0])
			});
			return GeometryCreationUtilities.CreateExtrusionGeometry(new List<CurveLoop> { item }, XYZ.BasisZ, 0.02);
		}
		catch (Exception ex)
		{
			Log("  CreateCutSlab loi: " + ex.Message);
			return null;
		}
	}

	private static IList<XYZ> l4OlODW4X4v(Curve curve_0)
	{
		if (!(curve_0 is Line))
		{
			if (!(curve_0 is Arc arc))
			{
				if (!(curve_0 is Ellipse { IsBound: not false } ellipse))
				{
					if (curve_0 is NurbSpline || curve_0 is HermiteSpline || !curve_0.IsBound)
					{
						int num = 32;
						List<XYZ> list = new List<XYZ>(33);
						for (int i = 0; i <= num; i++)
						{
							double parameter = (double)i / (double)num;
							list.Add(curve_0.Evaluate(parameter, normalized: true));
						}
						return list;
					}
					return curve_0.Tessellate();
				}
				int num2 = 32;
				List<XYZ> list2 = new List<XYZ>(33);
				double endParameter = ellipse.GetEndParameter(0);
				double endParameter2 = ellipse.GetEndParameter(1);
				for (int j = 0; j <= num2; j++)
				{
					double parameter2 = endParameter + (endParameter2 - endParameter) * ((double)j / (double)num2);
					list2.Add(ellipse.Evaluate(parameter2, normalized: false));
				}
				return list2;
			}
			double num3 = arc.Length * 304.8;
			int val = Math.Max(16, (int)Math.Ceiling(num3 / 35.0));
			val = Math.Min(val, 64);
			List<XYZ> list3 = new List<XYZ>(val + 1);
			double endParameter3 = arc.GetEndParameter(0);
			double endParameter4 = arc.GetEndParameter(1);
			for (int k = 0; k <= val; k++)
			{
				double parameter3 = endParameter3 + (endParameter4 - endParameter3) * ((double)k / (double)val);
				list3.Add(arc.Evaluate(parameter3, normalized: false));
			}
			return list3;
		}
		return new List<XYZ>
		{
			curve_0.GetEndPoint(0),
			curve_0.GetEndPoint(1)
		};
	}

	private static List<List<DraftPoint>> FEglObcGhst(Solid solid_0, Solid solid_1, Transform transform_0)
	{
		List<List<DraftPoint>> list = new List<List<DraftPoint>>();
		try
		{
			if (solid_0.Faces.Size == 0 || !(solid_0.Volume > 0.0))
			{
				return list;
			}
			Solid solid = null;
			try
			{
				solid = BooleanOperationsUtils.ExecuteBooleanOperation(solid_0, solid_1, BooleanOperationsType.Intersect);
			}
			catch
			{
			}
			if (solid == null || !(solid.Volume > 1E-09))
			{
				return list;
			}
			foreach (Face face in solid.Faces)
			{
				if (!(face is PlanarFace planarFace) || planarFace.FaceNormal.Z < 0.99)
				{
					continue;
				}
				foreach (CurveLoop edgesAsCurveLoop in planarFace.GetEdgesAsCurveLoops())
				{
					List<DraftPoint> list2 = new List<DraftPoint>();
					foreach (Curve item in edgesAsCurveLoop)
					{
						IList<XYZ> list3 = l4OlODW4X4v(item);
						for (int i = 0; i < list3.Count - 1; i++)
						{
							XYZ xYZ = transform_0.OfPoint(list3[i]);
							list2.Add(new DraftPoint(xYZ.X * 304.8, xYZ.Y * 304.8));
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

	private static void wIqlOvUFB1m(object object_1, List<Solid> list_0, int int_0)
	{
		if ((GeometryObject)object_1 == null || int_0 > 4)
		{
			return;
		}
		foreach (GeometryObject item in (GeometryElement)object_1)
		{
			try
			{
				if (!(item is Solid solid))
				{
					if (item is GeometryInstance geometryInstance)
					{
						wIqlOvUFB1m(geometryInstance.GetInstanceGeometry(), list_0, int_0 + 1);
					}
				}
				else if (solid.Faces.Size > 0 && solid.Volume > 1E-09)
				{
					list_0.Add(solid);
				}
			}
			catch
			{
			}
		}
	}

	private static (double, double)? Ed5lOBDCbyU(Element element)
	{
		try
		{
			BoundingBoxXYZ boundingBoxXYZ = element.get_BoundingBox((View)null);
			if (boundingBoxXYZ != null)
			{
				double num = Math.Abs(boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X) * 304.8;
				double num2 = Math.Abs(boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y) * 304.8;
				if (!(num > 10.0) || !(num2 > 10.0))
				{
					return null;
				}
				return (Math.Round(num, 1), Math.Round(num2, 1));
			}
			return null;
		}
		catch
		{
		}
		return null;
	}

	private static double? hGalOG0l5LD(Element element_0)
	{
		try
		{
			if (element_0.Location is LocationPoint { Point: not null } locationPoint)
			{
				return locationPoint.Point.Z;
			}
			if (element_0.Location is LocationCurve locationCurve && locationCurve.Curve != null)
			{
				return locationCurve.Curve.GetEndPoint(0).Z;
			}
		}
		catch
		{
		}
		try
		{
			BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
			if (boundingBoxXYZ != null)
			{
				return boundingBoxXYZ.Min.Z;
			}
		}
		catch
		{
		}
		return null;
	}

	private static string oAmlOhBOQ3x(double double_0, List<(string, double)> levelsByElevation)
	{
		if (levelsByElevation.Count != 0)
		{
			string result = levelsByElevation[0].Item1;
			foreach (var item in levelsByElevation)
			{
				if (!(double_0 >= item.Item2 - 1.0))
				{
					break;
				}
				(result, _) = item;
			}
			return result;
		}
		return string.Empty;
	}

	private static double llClOwiU1nd(object object_1, BuiltInParameter builtInParameter_1)
	{
		try
		{
			Parameter parameter = ((Element)object_1).get_Parameter(builtInParameter_1);
			if (parameter == null || !parameter.HasValue)
			{
				parameter = ((Element)((FamilyInstance)object_1).Symbol)?.get_Parameter(builtInParameter_1);
			}
			if (parameter != null && parameter.HasValue)
			{
				return parameter.AsDouble() * 304.8;
			}
		}
		catch
		{
		}
		return 0.0;
	}

	private static bool huXlOQC2MM9(object object_1, Transform transform_0, Curve curve_0, out DraftSegment draftSegment_0, out DraftSegment draftSegment_1, out DraftSegment? nullable_0, out DraftSegment? nullable_1, out double double_0)
	{
		XYZ xYZ = transform_0.OfPoint(curve_0.GetEndPoint(0));
		XYZ xYZ2 = transform_0.OfPoint(curve_0.GetEndPoint(1));
		draftSegment_0 = new DraftSegment(OXKlOXmfEt3(xYZ), OXKlOXmfEt3(xYZ2));
		draftSegment_1 = draftSegment_0;
		nullable_0 = null;
		nullable_1 = null;
		double_0 = ((Wall)object_1).Width * 304.8;
		if (curve_0 is Line)
		{
			try
			{
				CompoundStructure compoundStructure = ((Wall)object_1).WallType?.GetCompoundStructure();
				if (compoundStructure != null)
				{
					IList<CompoundStructureLayer> HdfJrZbmDGu = compoundStructure.GetLayers();
					if (HdfJrZbmDGu == null || HdfJrZbmDGu.Count == 0)
					{
						return false;
					}
					int num = compoundStructure.GetFirstCoreLayerIndex();
					int num2 = compoundStructure.GetLastCoreLayerIndex();
					if (num < 0 || num2 < num || num2 >= HdfJrZbmDGu.Count)
					{
						List<int> list = (from index in Enumerable.Range(0, HdfJrZbmDGu.Count)
							where HdfJrZbmDGu[index].Function == MaterialFunctionAssignment.Structure
							select index).ToList();
						if (list.Count <= 0)
						{
							int num3 = (from index in Enumerable.Range(0, HdfJrZbmDGu.Count)
								where HdfJrZbmDGu[index].Function != MaterialFunctionAssignment.Finish1 && HdfJrZbmDGu[index].Function != MaterialFunctionAssignment.Finish2 && HdfJrZbmDGu[index].Function != MaterialFunctionAssignment.Membrane
								orderby HdfJrZbmDGu[index].Width descending
								select index).DefaultIfEmpty(-1).First();
							if (num3 < 0)
							{
								return false;
							}
							num = num3;
							num2 = num3;
						}
						else
						{
							num = list.Min();
							num2 = list.Max();
						}
					}
					double num4 = HdfJrZbmDGu.Sum((CompoundStructureLayer layer) => layer.Width);
					double num5 = HdfJrZbmDGu.Take(num).Sum((CompoundStructureLayer layer) => layer.Width);
					double num6 = HdfJrZbmDGu.Skip(num).Take(num2 - num + 1).Sum((CompoundStructureLayer layer) => layer.Width);
					if (HdfJrZbmDGu.Count <= 1 || num6 >= num4 - 0.001)
					{
						double num7 = num4 * 304.8;
						if (!(num7 < 225.0) && num7 <= 265.0)
						{
							double num8 = 220.0;
							num5 = Math.Max(0.0, (num7 - num8) * 0.5) / 304.8;
							num6 = 275.0 / 381.0;
						}
						else if (num7 >= 115.0 && num7 <= 165.0)
						{
							double num9 = ((num7 < 135.0) ? 100.0 : 110.0);
							num5 = Math.Max(0.0, (num7 - num9) * 0.5) / 304.8;
							num6 = num9 / 304.8;
						}
					}
					if (!(num4 > 1E-08) || !(num6 > 1E-08))
					{
						return false;
					}
					XYZ xYZ3 = transform_0.OfVector(((Wall)object_1).Orientation);
					xYZ3 = new XYZ(xYZ3.X, xYZ3.Y, 0.0);
					if (xYZ3.GetLength() > 1E-08)
					{
						xYZ3 = xYZ3.Normalize();
						int num10 = 0;
						Parameter parameter = ((Element)object_1).get_Parameter(BuiltInParameter.WALL_KEY_REF_PARAM);
						if (parameter != null && parameter.HasValue)
						{
							num10 = parameter.AsInteger();
						}
						double num11 = num4 * 0.5 - num5 - num6 * 0.5;
						double num12 = num10 switch
						{
							3 => (0.0 - num4) * 0.5, 
							5 => num4 * 0.5 - num5 - num6, 
							1 => num11, 
							2 => num4 * 0.5, 
							4 => num4 * 0.5 - num5, 
							_ => 0.0, 
						};
						XYZ xYZ4 = xYZ - xYZ3 * num12;
						XYZ xYZ5 = xYZ2 - xYZ3 * num12;
						XYZ xYZ6 = xYZ4 + xYZ3 * num11;
						XYZ xYZ7 = xYZ5 + xYZ3 * num11;
						XYZ xyz_ = xYZ6 + xYZ3 * (num6 * 0.5);
						XYZ xyz_2 = xYZ7 + xYZ3 * (num6 * 0.5);
						XYZ xyz_3 = xYZ6 - xYZ3 * (num6 * 0.5);
						XYZ xyz_4 = xYZ7 - xYZ3 * (num6 * 0.5);
						draftSegment_0 = new DraftSegment(OXKlOXmfEt3(xYZ4), OXKlOXmfEt3(xYZ5));
						draftSegment_1 = new DraftSegment(OXKlOXmfEt3(xYZ6), OXKlOXmfEt3(xYZ7));
						nullable_0 = new DraftSegment(OXKlOXmfEt3(xyz_), OXKlOXmfEt3(xyz_2));
						nullable_1 = new DraftSegment(OXKlOXmfEt3(xyz_3), OXKlOXmfEt3(xyz_4));
						double_0 = num6 * 304.8;
						return true;
					}
					return false;
				}
				return false;
			}
			catch (Exception ex)
			{
				Log($"Wall {((Element)object_1).Id} layer geometry fallback: {ex.Message}");
				return false;
			}
		}
		return false;
	}

	private static List<UnderlayWall> C9UlO6bEnyJ(List<UnderlayWall> list_0, List<UnderlayOutline> list_1)
	{
		if (list_0 == null || list_0.Count == 0 || list_1 == null || list_1.Count == 0)
		{
			return list_0 ?? new List<UnderlayWall>();
		}
		List<UnderlayOutline> list = list_1.Where((UnderlayOutline o) => o.Kind == UnderlayOutlineKind.Wall && o.Points.Count >= 3).ToList();
		if (list.Count != 0)
		{
			List<UnderlayWall> list2 = new List<UnderlayWall>(list_0.Count);
			{
				foreach (UnderlayWall item in list_0)
				{
					if (item.Polygon.Count <= 4)
					{
						DraftSegment centerLine = item.CenterLine;
						DraftVector2 other = centerLine.Direction.Mt9lgurumdG();
						DraftVector2 gMwJrDORQVM = new DraftVector2(0.0 - other.Y, other.X);
						double length = centerLine.Length;
						DraftPoint N7AJrJnVOoY = centerLine.Start;
						List<DraftPoint> list3 = new List<DraftPoint>();
						foreach (UnderlayOutline item2 in list)
						{
							for (int num = 0; num < item2.Points.Count; num++)
							{
								DraftPoint draftPoint2 = item2.Points[num];
								double num2 = (draftPoint2 - N7AJrJnVOoY).Dot(other);
								if (!(num2 < -100.0) && num2 <= length + 100.0 && Math.Abs((draftPoint2 - N7AJrJnVOoY).Dot(gMwJrDORQVM)) <= Math.Max(item.ThicknessMm, 250.0) + 100.0)
								{
									list3.Add(draftPoint2);
								}
							}
						}
						if (list3.Count >= 4)
						{
							double num3 = list3.Min((DraftPoint pt) => (pt - N7AJrJnVOoY).Dot(gMwJrDORQVM));
							double num4 = list3.Max((DraftPoint pt) => (pt - N7AJrJnVOoY).Dot(gMwJrDORQVM));
							double num5 = num4 - num3;
							if (num5 >= 70.0 && num5 <= 450.0)
							{
								double num6 = (num3 + num4) * 0.5;
								DraftPoint draftPoint3 = N7AJrJnVOoY + gMwJrDORQVM * num6;
								DraftPoint draftPoint4 = centerLine.End + gMwJrDORQVM * num6;
								DraftSegment draftSegment = new DraftSegment(draftPoint3, draftPoint4);
								new DraftSegment(draftPoint3 + gMwJrDORQVM * (num5 * 0.5), draftPoint4 + gMwJrDORQVM * (num5 * 0.5));
								new DraftSegment(draftPoint3 - gMwJrDORQVM * (num5 * 0.5), draftPoint4 - gMwJrDORQVM * (num5 * 0.5));
								List<DraftPoint> ireadOnlyList_ = new List<DraftPoint>
								{
									draftPoint3 - gMwJrDORQVM * (num5 * 0.5),
									draftPoint4 - gMwJrDORQVM * (num5 * 0.5),
									draftPoint4 + gMwJrDORQVM * (num5 * 0.5),
									draftPoint3 + gMwJrDORQVM * (num5 * 0.5)
								};
								double num7;
								if (!(item.RawThicknessMm <= 0.0) && !(item.RawThicknessMm >= num5 - 5.0))
								{
									num7 = item.RawThicknessMm;
								}
								else if (!(num5 < 225.0) && !(num5 > 265.0))
								{
									num7 = 220.0;
								}
								else
								{
									num7 = ((!(num5 < 115.0) && !(num5 > 165.0)) ? 100.0 : num5);
								}
								double num8 = Math.Max(0.0, (num5 - num7) * 0.5);
								DraftSegment value = draftSegment;
								list2.Add(new UnderlayWall(nullable_4: new DraftSegment(draftPoint3 + gMwJrDORQVM * (num5 * 0.5 - num8), draftPoint4 + gMwJrDORQVM * (num5 * 0.5 - num8)), nullable_5: new DraftSegment(draftPoint3 - gMwJrDORQVM * (num5 * 0.5 - num8), draftPoint4 - gMwJrDORQVM * (num5 * 0.5 - num8)), ireadOnlyList_2: ireadOnlyList_, draftSegment_2: draftSegment, double_2: num5, string_2: item.LevelName, string_3: item.WallTypeName, nullable_2: num7, nullable_3: value));
								continue;
							}
						}
						list2.Add(item);
					}
					else
					{
						list2.Add(item);
					}
				}
				return list2;
			}
		}
		return list_0;
	}

	private static double EjxlOrlG4eH(object object_1, bool bool_0)
	{
		string[] array = new string[12]
		{
			"b", "B", "Width", "Rộng", "b_cot", "b_cột", "b_col", "w", "W", "b1",
			"Width_col", "Chiều rộng"
		};
		string[] array2 = new string[15]
		{
			"h", "H", "Depth", "Dài", "Height", "Cao", "h_cot", "h_cột", "h_col", "d",
			"D", "h1", "Depth_col", "Chiều dài", "Chiều cao"
		};
		string[] array3 = (bool_0 ? array : array2);
		string[] array4 = array3;
		foreach (string name in array4)
		{
			try
			{
				Parameter parameter = ((Element)object_1).LookupParameter(name);
				if (parameter != null && parameter.HasValue && parameter.StorageType == StorageType.Double)
				{
					double num = parameter.AsDouble() * 304.8;
					if (num > 10.0)
					{
						return num;
					}
				}
			}
			catch
			{
			}
		}
		if (((FamilyInstance)object_1).Symbol != null)
		{
			array4 = array3;
			foreach (string name2 in array4)
			{
				try
				{
					Parameter parameter2 = ((FamilyInstance)object_1).Symbol.LookupParameter(name2);
					if (parameter2 != null && parameter2.HasValue && parameter2.StorageType == StorageType.Double)
					{
						double num2 = parameter2.AsDouble() * 304.8;
						if (num2 > 10.0)
						{
							return num2;
						}
					}
				}
				catch
				{
				}
			}
		}
		if (!bool_0)
		{
			double num3 = llClOwiU1nd(object_1, BuiltInParameter.GENERIC_DEPTH);
			if (num3 > 10.0)
			{
				return num3;
			}
			num3 = llClOwiU1nd(object_1, BuiltInParameter.FAMILY_HEIGHT_PARAM);
			if (num3 > 10.0)
			{
				return num3;
			}
			num3 = llClOwiU1nd(object_1, BuiltInParameter.STRUCTURAL_SECTION_COMMON_HEIGHT);
			if (num3 > 10.0)
			{
				return num3;
			}
		}
		else
		{
			double num4 = llClOwiU1nd(object_1, BuiltInParameter.FAMILY_WIDTH_PARAM);
			if (num4 > 10.0)
			{
				return num4;
			}
			num4 = llClOwiU1nd(object_1, BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH);
			if (num4 > 10.0)
			{
				return num4;
			}
		}
		try
		{
			FamilySymbol symbol = ((FamilyInstance)object_1).Symbol;
			object obj3;
			if (symbol == null)
			{
				obj3 = null;
			}
			else
			{
				obj3 = symbol.Name;
				if (obj3 != null)
				{
					goto IL_0196;
				}
			}
			obj3 = string.Empty;
			goto IL_0196;
			IL_0196:
			Match match = Regex.Match((string)obj3, "(\\d+)\\s*[xX*xX]\\s*(\\d+)");
			if (match.Success && double.TryParse(match.Groups[1].Value, out var result) && double.TryParse(match.Groups[2].Value, out var result2))
			{
				return bool_0 ? result : result2;
			}
		}
		catch
		{
		}
		return 0.0;
	}

	private static DraftPoint OXKlOXmfEt3(XYZ xyz_0)
	{
		return new DraftPoint(xyz_0.X * 304.8, xyz_0.Y * 304.8);
	}

	private static void IpIlO0HKrO8(GeometryElement geometryElement_0, List<PlanarFace> list_0)
	{
		foreach (GeometryObject item in geometryElement_0)
		{
			if (!(item is Solid { Volume: >0.0001 } solid))
			{
				if (item is GeometryInstance geometryInstance)
				{
					GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
					if (instanceGeometry != null)
					{
						IpIlO0HKrO8(instanceGeometry, list_0);
					}
				}
				continue;
			}
			foreach (Face face in solid.Faces)
			{
				if (face is PlanarFace planarFace && planarFace.FaceNormal.Z > 0.5)
				{
					list_0.Add(planarFace);
				}
			}
		}
	}

	private static List<DraftPoint> KvFlO20tT6R(CurveLoop curveLoop_0, Transform transform_0)
	{
		List<DraftPoint> list = new List<DraftPoint>();
		foreach (Curve item in curveLoop_0)
		{
			if (!(item is Line))
			{
				IList<XYZ> list2 = l4OlODW4X4v(item);
				for (int i = 0; i < list2.Count - 1; i++)
				{
					XYZ xYZ = transform_0.OfPoint(list2[i]);
					list.Add(new DraftPoint(xYZ.X * 304.8, xYZ.Y * 304.8));
				}
			}
			else
			{
				XYZ xYZ2 = transform_0.OfPoint(item.GetEndPoint(0));
				list.Add(new DraftPoint(xYZ2.X * 304.8, xYZ2.Y * 304.8));
			}
		}
		return list;
	}

	private static void w3vlOf1q77h(Element element_0, Transform transform_0, UnderlayOutlineKind underlayOutlineKind_0, string string_0, List<UnderlayOutline> list_0)
	{
		try
		{
			Options options = new Options
			{
				DetailLevel = ViewDetailLevel.Medium,
				ComputeReferences = false,
				IncludeNonVisibleObjects = false
			};
			GeometryElement geometryElement = element_0.get_Geometry(options);
			if (geometryElement == null)
			{
				return;
			}
			List<List<DraftPoint>> list = new List<List<DraftPoint>>();
			DkKlOIFSMvP(geometryElement, transform_0, list, 0);
			foreach (List<DraftPoint> item in list)
			{
				if (item.Count >= 2)
				{
					list_0.Add(new UnderlayOutline(item, underlayOutlineKind_0, string_0));
				}
			}
		}
		catch
		{
		}
	}

	private static void DkKlOIFSMvP(object object_1, Transform transform_0, List<List<DraftPoint>> list_0, int int_0)
	{
		if ((GeometryObject)object_1 == null || int_0 > 3)
		{
			return;
		}
		foreach (GeometryObject item in (GeometryElement)object_1)
		{
			if (!(item is Solid solid) || solid.Faces.Size <= 0 || !(solid.Volume > 1E-06))
			{
				if (!(item is GeometryInstance geometryInstance))
				{
					if (item is Curve { IsBound: not false } curve)
					{
						XYZ xYZ = transform_0.OfPoint(curve.GetEndPoint(0));
						XYZ xYZ2 = transform_0.OfPoint(curve.GetEndPoint(1));
						list_0.Add(new List<DraftPoint>
						{
							new DraftPoint(xYZ.X * 304.8, xYZ.Y * 304.8),
							new DraftPoint(xYZ2.X * 304.8, xYZ2.Y * 304.8)
						});
					}
					continue;
				}
				GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
				if (!(instanceGeometry != null))
				{
					GeometryElement symbolGeometry = geometryInstance.GetSymbolGeometry();
					if (symbolGeometry != null)
					{
						Transform transform_1 = transform_0.Multiply(geometryInstance.Transform);
						DkKlOIFSMvP(symbolGeometry, transform_1, list_0, int_0 + 1);
					}
				}
				else
				{
					DkKlOIFSMvP(instanceGeometry, transform_0, list_0, int_0 + 1);
				}
				continue;
			}
			foreach (Face face in solid.Faces)
			{
				if (!(face is PlanarFace planarFace) || !(planarFace.FaceNormal.Z > 0.4))
				{
					continue;
				}
				foreach (CurveLoop edgesAsCurveLoop in planarFace.GetEdgesAsCurveLoops())
				{
					List<DraftPoint> list = new List<DraftPoint>();
					foreach (Curve item2 in edgesAsCurveLoop)
					{
						IList<XYZ> list2 = l4OlODW4X4v(item2);
						for (int i = 0; i < list2.Count - 1; i++)
						{
							XYZ xYZ3 = transform_0.OfPoint(list2[i]);
							list.Add(new DraftPoint(xYZ3.X * 304.8, xYZ3.Y * 304.8));
						}
					}
					if (list.Count >= 3)
					{
						list_0.Add(list);
					}
				}
			}
		}
	}

	private static long h9KlOy9NmtQ(ElementId elementId_0)
	{
		return elementId_0.Value;
	}

	static RevitLinkUnderlayReader()
	{
		pjNlOSXP5fy = new BuiltInParameter[8]
		{
			BuiltInParameter.FAMILY_LEVEL_PARAM,
			BuiltInParameter.FAMILY_BASE_LEVEL_PARAM,
			BuiltInParameter.SCHEDULE_LEVEL_PARAM,
			BuiltInParameter.INSTANCE_SCHEDULE_ONLY_LEVEL_PARAM,
			BuiltInParameter.INSTANCE_REFERENCE_LEVEL_PARAM,
			BuiltInParameter.WALL_BASE_CONSTRAINT,
			BuiltInParameter.STAIRS_BASE_LEVEL_PARAM,
			BuiltInParameter.MULTISTORY_STAIRS_REF_LEVEL
		};
		LWKlOWiXjP8 = new Dictionary<BuiltInCategory, UnderlayOutlineKind>
		{
			{
				BuiltInCategory.OST_Walls,
				UnderlayOutlineKind.Wall
			},
			{
				BuiltInCategory.OST_CurtainWallPanels,
				UnderlayOutlineKind.Wall
			},
			{
				BuiltInCategory.OST_CurtainWallMullions,
				UnderlayOutlineKind.Wall
			},
			{
				BuiltInCategory.OST_Columns,
				UnderlayOutlineKind.Column
			},
			{
				BuiltInCategory.OST_StructuralColumns,
				UnderlayOutlineKind.Column
			},
			{
				BuiltInCategory.OST_StructuralFraming,
				UnderlayOutlineKind.Framing
			},
			{
				BuiltInCategory.OST_StructuralFoundation,
				UnderlayOutlineKind.Foundation
			},
			{
				BuiltInCategory.OST_Floors,
				UnderlayOutlineKind.Floor
			},
			{
				BuiltInCategory.OST_Roofs,
				UnderlayOutlineKind.Roof
			},
			{
				BuiltInCategory.OST_Ceilings,
				UnderlayOutlineKind.Ceiling
			},
			{
				BuiltInCategory.OST_Ramps,
				UnderlayOutlineKind.Stair
			},
			{
				BuiltInCategory.OST_Stairs,
				UnderlayOutlineKind.Stair
			},
			{
				BuiltInCategory.OST_StairsRailing,
				UnderlayOutlineKind.Stair
			},
			{
				BuiltInCategory.OST_Railings,
				UnderlayOutlineKind.Stair
			},
			{
				BuiltInCategory.OST_Doors,
				UnderlayOutlineKind.DoorWindow
			},
			{
				BuiltInCategory.OST_Windows,
				UnderlayOutlineKind.DoorWindow
			},
			{
				BuiltInCategory.OST_Furniture,
				UnderlayOutlineKind.Furniture
			},
			{
				BuiltInCategory.OST_FurnitureSystems,
				UnderlayOutlineKind.Furniture
			},
			{
				BuiltInCategory.OST_Casework,
				UnderlayOutlineKind.Furniture
			},
			{
				BuiltInCategory.OST_SpecialityEquipment,
				UnderlayOutlineKind.Furniture
			},
			{
				BuiltInCategory.OST_GenericModel,
				UnderlayOutlineKind.Furniture
			},
			{
				BuiltInCategory.OST_Planting,
				UnderlayOutlineKind.Furniture
			},
			{
				BuiltInCategory.OST_Entourage,
				UnderlayOutlineKind.Furniture
			},
			{
				BuiltInCategory.OST_LightingFixtures,
				UnderlayOutlineKind.Furniture
			},
			{
				BuiltInCategory.OST_DetailComponents,
				UnderlayOutlineKind.Furniture
			},
			{
				BuiltInCategory.OST_PlumbingFixtures,
				UnderlayOutlineKind.Plumbing
			},
			{
				BuiltInCategory.OST_PlumbingEquipment,
				UnderlayOutlineKind.Plumbing
			},
			{
				BuiltInCategory.OST_ElectricalFixtures,
				UnderlayOutlineKind.Other
			},
			{
				BuiltInCategory.OST_ElectricalEquipment,
				UnderlayOutlineKind.Other
			},
			{
				BuiltInCategory.OST_MechanicalEquipment,
				UnderlayOutlineKind.Other
			},
			{
				BuiltInCategory.OST_Site,
				UnderlayOutlineKind.Other
			},
			{
				BuiltInCategory.OST_Parking,
				UnderlayOutlineKind.Other
			},
			{
				BuiltInCategory.OST_ShaftOpening,
				UnderlayOutlineKind.Floor
			}
		};
	}

	internal static bool Nd64ZrQr1EQWEwo5IeXd()
	{
		return wj0KH9QrupDEDqnogHCt == null;
	}
}
