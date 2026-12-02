using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Threading;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;

namespace HtStructural.Addin.Features.Modeling.AutocadModel.CadToRevit;

using Floor = Autodesk.Revit.DB.Floor;

using Parameter = Autodesk.Revit.DB.Parameter;
using Wall = Autodesk.Revit.DB.Wall;

public class CadToRevitHandler : IExternalEventHandler
{
	private readonly object URcchbVHgqd;

	private readonly CadToRevitViewModel g08chvrCy6Q;

	[CompilerGenerated]
	private ConcurrentQueue<CadToRevitPayload> KGSchBVOOhB = new ConcurrentQueue<CadToRevitPayload>();

	private static object GMCHYdrVle9qnnpiZ4C3;

	public ConcurrentQueue<CadToRevitPayload> PayloadQueue
	{
		[CompilerGenerated]
		get
		{
			return KGSchBVOOhB;
		}
		[CompilerGenerated]
		set
		{
			KGSchBVOOhB = value;
		}
	}

	public CadToRevitHandler(CadToRevitWindow cadToRevitWindow_0, CadToRevitViewModel cadToRevitViewModel_1)
	{
		URcchbVHgqd = cadToRevitWindow_0;
		g08chvrCy6Q = cadToRevitViewModel_1;
	}

	public void Execute(UIApplication uiapplication_0)
	{
		UIDocument activeUIDocument = uiapplication_0.ActiveUIDocument;
		Document document = activeUIDocument.Document;
		if (PayloadQueue.IsEmpty)
		{
			return;
		}
		CadToRevitPayload result;
		while (PayloadQueue.TryDequeue(out result))
		{
			try
			{
				if (result.Mode != CadToRevitMode.SyncRevitOrigin)
				{
					if (result.Mode != CadToRevitMode.CreateBeamType)
					{
						using (Transaction transaction = new Transaction(document, "Interactive Connect AutoCAD Tracer"))
						{
							FailureHandlingOptions failureHandlingOptions = transaction.GetFailureHandlingOptions();
							failureHandlingOptions.SetFailuresPreprocessor(new CadToRevitFailuresPreprocessor());
							transaction.SetFailureHandlingOptions(failureHandlingOptions);
							transaction.Start();
							switch (result.Mode)
							{
							case CadToRevitMode.Pile:
								k6uchD44Ufc(document, result);
								break;
							case CadToRevitMode.Floor:
								PplchRpgdEM(document, result);
								break;
							case CadToRevitMode.GridSystem:
								atRchJtLO5Y(document, result);
								break;
							case CadToRevitMode.Beam:
								CTMchZB02c1(document, result);
								break;
							case CadToRevitMode.Column:
								goVch3eAINT(document, result);
								break;
							case CadToRevitMode.Wall:
								SkachPevUVq(document, result);
								break;
							}
							transaction.Commit();
						}
						continue;
					}
					FamilySymbol beamType = result.BeamType;
					if (beamType == null)
					{
						continue;
					}
					string vckGFybt0gd = result.NewBeamSize;
					double value = result.NewBeamWidth / 304.8;
					double value2 = result.NewBeamHeight / 304.8;
					using (Transaction transaction2 = new Transaction(document, "Tạo nhanh thiết diện Dầm"))
					{
						transaction2.Start();
						try
						{
							ElementType elementType = beamType.Duplicate(vckGFybt0gd);
							if (elementType != null)
							{
								string[] array = new string[4] { "b", "b1", "B", "Width" };
								string[] array2 = new string[5] { "h", "h1", "H", "Height", "Depth" };
								string[] array3 = array;
								foreach (string name in array3)
								{
									Parameter parameter = elementType.LookupParameter(name);
									if (parameter != null && !parameter.IsReadOnly && parameter.StorageType == StorageType.Double)
									{
										parameter.Set(value);
									}
								}
								array3 = array2;
								foreach (string name2 in array3)
								{
									Parameter parameter2 = elementType.LookupParameter(name2);
									if (parameter2 != null && !parameter2.IsReadOnly && parameter2.StorageType == StorageType.Double)
									{
										parameter2.Set(value2);
									}
								}
							}
							transaction2.Commit();
						}
						catch
						{
							transaction2.RollBack();
						}
					}
					((DispatcherObject)URcchbVHgqd).Dispatcher.Invoke((Action)(() =>
					{
						g08chvrCy6Q.sLjcwUBrmga(vckGFybt0gd);
						((CadToRevitWindow)URcchbVHgqd).we5cw7YgoKY("Đã tạo và chọn tiết diện Dầm mới: " + vckGFybt0gd + ".");
					}));
					continue;
				}
				snwchcT8WVF(activeUIDocument);
			}
			catch (Autodesk.Revit.Exceptions.OperationCanceledException)
			{
				((CadToRevitWindow)URcchbVHgqd).we5cw7YgoKY("Pick Point canceled.");
			}
			catch (Exception ex2)
			{
				((CadToRevitWindow)URcchbVHgqd).we5cw7YgoKY("Error: " + ex2.Message);
			}
		}
		((CadToRevitWindow)URcchbVHgqd).we5cw7YgoKY("Modeling processed.");
	}

	public string GetName()
	{
		return "CadToRevitHandler";
	}

	private void snwchcT8WVF(UIDocument uidocument_0)
	{
		XYZ xYZ = uidocument_0.Selection.PickPoint(ObjectSnapTypes.Endpoints | ObjectSnapTypes.Intersections, "Bắt điểm làm mốc Base Point trên Revit (Bấm ESC để hủy)");
		g08chvrCy6Q.RevitBasePointValue = new double[3] { xYZ.X, xYZ.Y, xYZ.Z };
		g08chvrCy6Q.RevitBasePointStr = $"X: {xYZ.X:F2}, Y: {xYZ.Y:F2} (feet)";
		((CadToRevitWindow)URcchbVHgqd).we5cw7YgoKY("Đã lấy thành công gốc tọa độ Revit.");
	}

	private XYZ V71chTSGm5J(double double_0, double double_1, double double_2)
	{
		double value = double_0 - g08chvrCy6Q.CadBasePointValue[0];
		double value2 = double_1 - g08chvrCy6Q.CadBasePointValue[1];
		double num = UnitUtils.ConvertToInternalUnits(value, UnitTypeId.Millimeters);
		double num2 = UnitUtils.ConvertToInternalUnits(value2, UnitTypeId.Millimeters);
		double x = g08chvrCy6Q.RevitBasePointValue[0] + num;
		double y = g08chvrCy6Q.RevitBasePointValue[1] + num2;
		return new XYZ(x, y, double_2);
	}

	private void goVch3eAINT(Document document_0, CadToRevitPayload cadToRevitPayload_0)
	{
		if (cadToRevitPayload_0.LevelBotId == null || cadToRevitPayload_0.LevelTopId == null || cadToRevitPayload_0.ColumnType == null || cadToRevitPayload_0.Points.Count < 2)
		{
			return;
		}
		Level level = document_0.GetElement(cadToRevitPayload_0.LevelBotId) as Level;
		Level level2 = document_0.GetElement(cadToRevitPayload_0.LevelTopId) as Level;
		if (level == null || level2 == null)
		{
			return;
		}
		XYZ xYZ = V71chTSGm5J(cadToRevitPayload_0.Points[0][0], cadToRevitPayload_0.Points[0][1], level.Elevation);
		XYZ xYZ2 = V71chTSGm5J(cadToRevitPayload_0.Points[1][0], cadToRevitPayload_0.Points[1][1], level.Elevation);
		double num = Math.Abs(xYZ2.X - xYZ.X);
		double num2 = Math.Abs(xYZ2.Y - xYZ.Y);
		if (num < 0.03 || !(num2 >= 0.03))
		{
			return;
		}
		XYZ location = new XYZ((xYZ.X + xYZ2.X) / 2.0, (xYZ.Y + xYZ2.Y) / 2.0, level.Elevation);
		FamilySymbol cn3GFrdeomd = cadToRevitPayload_0.ColumnType;
		if (!cn3GFrdeomd.IsActive)
		{
			cn3GFrdeomd.Activate();
		}
		double value = Math.Round(UnitUtils.ConvertFromInternalUnits(num, UnitTypeId.Millimeters));
		double value2 = Math.Round(UnitUtils.ConvertFromInternalUnits(num2, UnitTypeId.Millimeters));
		string EBIGF6UaWqO = $"Cot_{value}x{value2}";
		FamilySymbol familySymbol = cn3GFrdeomd;
		FamilySymbol familySymbol2 = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_StructuralColumns).WhereElementIsElementType().Cast<FamilySymbol>()
			.FirstOrDefault((FamilySymbol x) => x.Name == EBIGF6UaWqO && x.FamilyName == cn3GFrdeomd.FamilyName);
		if (familySymbol2 == null)
		{
			familySymbol = cn3GFrdeomd.Duplicate(EBIGF6UaWqO) as FamilySymbol;
			Parameter parameter = familySymbol.LookupParameter("b") ?? familySymbol.LookupParameter("Rong");
			Parameter parameter2 = familySymbol.LookupParameter("h") ?? familySymbol.LookupParameter("DaiWidth");
			if (parameter != null && !parameter.IsReadOnly)
			{
				parameter.Set(num);
			}
			if (parameter2 != null && !parameter2.IsReadOnly)
			{
				parameter2.Set(num2);
			}
		}
		else
		{
			familySymbol = familySymbol2;
		}
		if (!familySymbol.IsActive)
		{
			familySymbol.Activate();
		}
		FamilyInstance familyInstance = document_0.Create.NewFamilyInstance(location, familySymbol, level, StructuralType.Column);
		((Element)familyInstance).get_Parameter(BuiltInParameter.FAMILY_TOP_LEVEL_PARAM)?.Set(level2.Id);
		((Element)familyInstance).get_Parameter(BuiltInParameter.FAMILY_BASE_LEVEL_OFFSET_PARAM)?.Set(0);
		((Element)familyInstance).get_Parameter(BuiltInParameter.FAMILY_TOP_LEVEL_OFFSET_PARAM)?.Set(0);
		((CadToRevitWindow)URcchbVHgqd).we5cw7YgoKY("Auto-cad Sync: Created column " + EBIGF6UaWqO);
	}

	private void CTMchZB02c1(Document document_0, CadToRevitPayload cadToRevitPayload_0)
	{
		if (cadToRevitPayload_0.LevelId == null || cadToRevitPayload_0.BeamType == null || cadToRevitPayload_0.Points.Count < 2 || !(document_0.GetElement(cadToRevitPayload_0.LevelId) is Level level))
		{
			return;
		}
		XYZ xYZ = V71chTSGm5J(cadToRevitPayload_0.Points[0][0], cadToRevitPayload_0.Points[0][1], level.Elevation);
		XYZ xYZ2 = V71chTSGm5J(cadToRevitPayload_0.Points[1][0], cadToRevitPayload_0.Points[1][1], level.Elevation);
		if (!(xYZ.DistanceTo(xYZ2) >= 0.1))
		{
			return;
		}
		FamilySymbol beamType = cadToRevitPayload_0.BeamType;
		if (!beamType.IsActive)
		{
			beamType.Activate();
		}
		Curve curve = Line.CreateBound(xYZ, xYZ2);
		FamilyInstance familyInstance = document_0.Create.NewFamilyInstance(curve, beamType, level, StructuralType.Beam);
		Parameter parameter = ((Element)familyInstance).get_Parameter(BuiltInParameter.YZ_JUSTIFICATION);
		if (parameter != null && !parameter.IsReadOnly)
		{
			parameter.Set(0);
		}
		Parameter parameter2 = ((Element)familyInstance).get_Parameter(BuiltInParameter.Y_JUSTIFICATION) ?? familyInstance.LookupParameter("y Justification");
		if (parameter2 != null && !parameter2.IsReadOnly)
		{
			if (!(cadToRevitPayload_0.JustificationInput == "Left"))
			{
				if (cadToRevitPayload_0.JustificationInput == "Right")
				{
					parameter2.Set(3);
				}
				else
				{
					parameter2.Set(2);
				}
			}
			else
			{
				parameter2.Set(0);
			}
		}
		((CadToRevitWindow)URcchbVHgqd).we5cw7YgoKY("Auto-cad Sync: Created Beam");
	}

	private void SkachPevUVq(Document document_0, CadToRevitPayload cadToRevitPayload_0)
	{
		if (cadToRevitPayload_0.LevelId == null || cadToRevitPayload_0.WallType == null || cadToRevitPayload_0.Points.Count < 2 || !(document_0.GetElement(cadToRevitPayload_0.LevelId) is Level level))
		{
			return;
		}
		XYZ xYZ = V71chTSGm5J(cadToRevitPayload_0.Points[0][0], cadToRevitPayload_0.Points[0][1], level.Elevation);
		XYZ xYZ2 = V71chTSGm5J(cadToRevitPayload_0.Points[1][0], cadToRevitPayload_0.Points[1][1], level.Elevation);
		if (xYZ.DistanceTo(xYZ2) < 0.1)
		{
			return;
		}
		Level level2 = null;
		if (cadToRevitPayload_0.LevelTopId != null && cadToRevitPayload_0.LevelTopId != ElementId.InvalidElementId)
		{
			level2 = document_0.GetElement(cadToRevitPayload_0.LevelTopId) as Level;
		}
		double height = 10.0;
		if (level2 != null && level2.Elevation > level.Elevation)
		{
			height = level2.Elevation - level.Elevation;
		}
		Curve curve = Line.CreateBound(xYZ, xYZ2);
		Wall wall = Wall.Create(document_0, curve, cadToRevitPayload_0.WallType.Id, cadToRevitPayload_0.LevelId, height, 0.0, flip: false, structural: true);
		if (level2 != null && level2.Id != level.Id && !(level2.Elevation <= level.Elevation))
		{
			Parameter parameter = ((Element)wall).get_Parameter(BuiltInParameter.WALL_HEIGHT_TYPE);
			if (parameter != null && !parameter.IsReadOnly)
			{
				parameter.Set(level2.Id);
			}
			Parameter parameter2 = ((Element)wall).get_Parameter(BuiltInParameter.WALL_TOP_OFFSET);
			if (parameter2 != null && !parameter2.IsReadOnly)
			{
				parameter2.Set(0.0);
			}
		}
		int value = 0;
		if (cadToRevitPayload_0.JustificationInput == "Left")
		{
			value = 2;
		}
		else if (cadToRevitPayload_0.JustificationInput == "Right")
		{
			value = 3;
		}
		((Element)wall).get_Parameter(BuiltInParameter.WALL_KEY_REF_PARAM)?.Set(value);
		((Element)wall).get_Parameter(BuiltInParameter.WALL_BASE_OFFSET)?.Set(0.0);
		((CadToRevitWindow)URcchbVHgqd).we5cw7YgoKY("Auto-cad Sync: Created Wall");
	}

	private void PplchRpgdEM(Document document_0, CadToRevitPayload cadToRevitPayload_0)
	{
		if (cadToRevitPayload_0.LevelId == null || cadToRevitPayload_0.FloorType == null || cadToRevitPayload_0.Points.Count < 3 || !(document_0.GetElement(cadToRevitPayload_0.LevelId) is Level level))
		{
			return;
		}
		CurveLoop curveLoop = new CurveLoop();
		for (int i = 0; i < cadToRevitPayload_0.Points.Count; i++)
		{
			XYZ xYZ = V71chTSGm5J(cadToRevitPayload_0.Points[i][0], cadToRevitPayload_0.Points[i][1], level.Elevation);
			int index = ((i != cadToRevitPayload_0.Points.Count - 1) ? (i + 1) : 0);
			XYZ xYZ2 = V71chTSGm5J(cadToRevitPayload_0.Points[index][0], cadToRevitPayload_0.Points[index][1], level.Elevation);
			if (xYZ.DistanceTo(xYZ2) > 0.01)
			{
				curveLoop.Append(Line.CreateBound(xYZ, xYZ2));
			}
		}
		if (!curveLoop.IsOpen())
		{
			Floor.Create(document_0, new List<CurveLoop> { curveLoop }, cadToRevitPayload_0.FloorType.Id, cadToRevitPayload_0.LevelId);
			((CadToRevitWindow)URcchbVHgqd).we5cw7YgoKY("Auto-cad Sync: Created Floor boundary successfully.");
		}
	}

	private void atRchJtLO5Y(Document document_0, CadToRevitPayload cadToRevitPayload_0)
	{
		if (cadToRevitPayload_0.Grids == null || cadToRevitPayload_0.Grids.Count == 0)
		{
			return;
		}
		int num = 0;
		foreach (CadGridLineData grid2 in cadToRevitPayload_0.Grids)
		{
			XYZ xYZ = V71chTSGm5J(grid2.StartPoint[0], grid2.StartPoint[1], 0.0);
			XYZ xYZ2 = V71chTSGm5J(grid2.EndPoint[0], grid2.EndPoint[1], 0.0);
			if (xYZ.DistanceTo(xYZ2) < 0.1)
			{
				continue;
			}
			Line line = Line.CreateBound(xYZ, xYZ2);
			try
			{
				Grid grid = Grid.Create(document_0, line);
				if (!string.IsNullOrEmpty(grid2.Name) && grid2.Name != "TracerGrid")
				{
					try
					{
						grid.Name = grid2.Name;
					}
					catch
					{
					}
				}
				num++;
			}
			catch
			{
			}
		}
		((CadToRevitWindow)URcchbVHgqd).we5cw7YgoKY($"Auto-cad Sync: Đã tạo {num} đường Lưới trục.");
	}

	private void k6uchD44Ufc(Document document_0, CadToRevitPayload cadToRevitPayload_0)
	{
		if (cadToRevitPayload_0.LevelBotId == null || cadToRevitPayload_0.PileType == null || cadToRevitPayload_0.Piles.Count == 0 || !(document_0.GetElement(cadToRevitPayload_0.LevelBotId) is Level level))
		{
			return;
		}
		FamilySymbol McdGFXSqn5C = cadToRevitPayload_0.PileType;
		if (!McdGFXSqn5C.IsActive)
		{
			McdGFXSqn5C.Activate();
		}
		int num = 0;
		foreach (CadPileData pile in cadToRevitPayload_0.Piles)
		{
			XYZ location = V71chTSGm5J(pile.Center[0], pile.Center[1], level.Elevation);
			string cbUGF2D1fxs = McdGFXSqn5C.Name;
			double value = 0.0;
			double value2 = 0.0;
			double value3 = 0.0;
			if (pile.IsRoundPile)
			{
				double value4 = Math.Round(pile.Diameter);
				cbUGF2D1fxs = $"D{value4}";
				value = UnitUtils.ConvertToInternalUnits(pile.Diameter, UnitTypeId.Millimeters);
			}
			else
			{
				double value5 = Math.Round(pile.Width);
				double value6 = Math.Round(pile.Depth);
				cbUGF2D1fxs = $"{value5}x{value6}";
				value2 = UnitUtils.ConvertToInternalUnits(pile.Width, UnitTypeId.Millimeters);
				value3 = UnitUtils.ConvertToInternalUnits(pile.Depth, UnitTypeId.Millimeters);
			}
			FamilySymbol familySymbol = McdGFXSqn5C;
			FamilySymbol familySymbol2 = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_StructuralFoundation).WhereElementIsElementType().OfType<FamilySymbol>()
				.FirstOrDefault((FamilySymbol x) => x.Name == cbUGF2D1fxs && x.FamilyName == McdGFXSqn5C.FamilyName);
			if (familySymbol2 == null)
			{
				try
				{
					familySymbol = McdGFXSqn5C.Duplicate(cbUGF2D1fxs) as FamilySymbol;
					if (!pile.IsRoundPile)
					{
						Parameter parameter = familySymbol.LookupParameter("Width") ?? familySymbol.LookupParameter("Rong") ?? familySymbol.LookupParameter("b");
						Parameter parameter2 = familySymbol.LookupParameter("Length") ?? familySymbol.LookupParameter("Dai") ?? familySymbol.LookupParameter("h");
						if (parameter != null && !parameter.IsReadOnly)
						{
							parameter.Set(value2);
						}
						if (parameter2 != null && !parameter2.IsReadOnly)
						{
							parameter2.Set(value3);
						}
					}
					else
					{
						Parameter parameter3 = familySymbol.LookupParameter("Diameter") ?? familySymbol.LookupParameter("Duong Kinh") ?? familySymbol.LookupParameter("b");
						if (parameter3 != null && !parameter3.IsReadOnly)
						{
							parameter3.Set(value);
						}
					}
				}
				catch
				{
					familySymbol = McdGFXSqn5C;
				}
			}
			else
			{
				familySymbol = familySymbol2;
			}
			if (!familySymbol.IsActive)
			{
				familySymbol.Activate();
			}
			((Element)document_0.Create.NewFamilyInstance(location, familySymbol, level, StructuralType.Footing)).get_Parameter(BuiltInParameter.FAMILY_BASE_LEVEL_OFFSET_PARAM)?.Set(0);
			num++;
		}
		((CadToRevitWindow)URcchbVHgqd).we5cw7YgoKY($"Auto-cad Sync: Đã tự động vẽ {num} Cọc.");
	}

	internal static bool gsqByyrVMZRQlcVrJWET()
	{
		return GMCHYdrVle9qnnpiZ4C3 == null;
	}
}
