using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Modeling.Beam.FromCad;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

using Parameter = Autodesk.Revit.DB.Parameter;

[RibbonCommandAttribute(Name = "JoinCollinearBeams", Text = "Nối Dầm", Tooltip = "Nối các đoạn dầm cùng phương nối tiếp thành một dầm liên tục", Panel = "Mô Hình", Order = 95)]
[Transaction(TransactionMode.Manual)]
public class JoinCollinearBeamsCommand : IExternalCommand
{
	private class h9We3lZzh2JhUf2bywfc : ISelectionFilter
	{
		internal static object iTk16xXYeHMDIlSjE1im;

		public bool AllowElement(Element element_0)
		{
			if (!(element_0 is FamilyInstance familyInstance))
			{
				return false;
			}
			if (familyInstance.Category == null)
			{
				return false;
			}
			return familyInstance.Category.Id.bqynAg4Pog4() == -2001320;
		}

		public bool AllowReference(Reference reference_0, XYZ xyz_0)
		{
			return false;
		}

		internal static bool SJ0AGbXYlsS56tA00g8w()
		{
			return iTk16xXYeHMDIlSjE1im == null;
		}
	}

	private bool hcvUbed2pPu = true;

	private static object PpdvMhwDTybMlh8etFe8;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (!LicenseGuard.tOJnY6IkaNh())
		{
			return Result.Cancelled;
		}
		try
		{
			UIApplication application = externalCommandData_0.Application;
			UIDocument activeUIDocument = application.ActiveUIDocument;
			Document LBkZzQyHZsd = activeUIDocument.Document;
			JoinCollinearBeamsWindow vvPu20F64JygV5DVk32 = new JoinCollinearBeamsWindow();
			WindowOwnerHelper.SetRevitOwner(vvPu20F64JygV5DVk32, application);
			vvPu20F64JygV5DVk32.ShowDialog();
			if (!vvPu20F64JygV5DVk32.IsConfirmed)
			{
				return Result.Cancelled;
			}
			hcvUbed2pPu = vvPu20F64JygV5DVk32.JoinSameSectionOnly;
			IList<Reference> list;
			try
			{
				SelectionPromptBanner.Show("NỐI DẦM", "Quét chọn các dầm thẳng hàng cần nối", "Nhấn ESC hoặc Finish để hoàn tất");
				list = activeUIDocument.Selection.PickObjects(ObjectType.Element, new h9We3lZzh2JhUf2bywfc(), "Chọn các dầm cần nối (nhấn Finish để hoàn tất)");
			}
			catch (Autodesk.Revit.Exceptions.OperationCanceledException)
			{
				return Result.Cancelled;
			}
			finally
			{
				SelectionPromptBanner.kgo9bEPQU1();
			}
			if (list == null || list.Count < 2)
			{
				TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_SelectMin2Beams);
				return Result.Cancelled;
			}
			List<FamilyInstance> list2 = (from r in list
				select LBkZzQyHZsd.GetElement(r) as FamilyInstance into b
				where b != null && b.Location is LocationCurve locationCurve && locationCurve.Curve is Line
				select b).ToList();
			if (list2.Count >= 2)
			{
				List<List<FamilyInstance>> list3 = U0nUbHWJDfW(list2);
				if (list3.Count == 0)
				{
					TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_NoCollinearBeams);
					return Result.Cancelled;
				}
				int num = 0;
				int num2 = 0;
				using (Transaction transaction = new Transaction(LBkZzQyHZsd, Strings.Common_Msg_JoinCollinearBeams))
				{
					transaction.Start();
					foreach (List<FamilyInstance> item3 in list3)
					{
						if (item3.Count < 2)
						{
							continue;
						}
						List<FamilyInstance> list4 = T24UbLHeFUt(item3);
						Tuple<XYZ, XYZ> tuple = ARYUbCh8HE0(list4);
						XYZ item = tuple.Item1;
						XYZ item2 = tuple.Item2;
						Line curve = Line.CreateBound(item, item2);
						FamilyInstance familyInstance;
						FamilySymbol symbol;
						if (hcvUbed2pPu)
						{
							familyInstance = list4.First();
							symbol = familyInstance.Symbol;
						}
						else
						{
							familyInstance = AwnUbsJYKpB(LBkZzQyHZsd, list4);
							symbol = familyInstance.Symbol;
						}
						ElementId levelId = familyInstance.LevelId;
						Level level = LBkZzQyHZsd.GetElement(levelId) as Level;
						if (level == null)
						{
							Parameter parameter = ((Element)familyInstance).get_Parameter(BuiltInParameter.INSTANCE_REFERENCE_LEVEL_PARAM);
							if (parameter != null)
							{
								level = LBkZzQyHZsd.GetElement(parameter.AsElementId()) as Level;
							}
						}
						if (level == null)
						{
							continue;
						}
						FamilyInstance familyInstance2 = LBkZzQyHZsd.Create.NewFamilyInstance(curve, symbol, level, StructuralType.Beam);
						if (familyInstance2 == null)
						{
							continue;
						}
						ijhUbiFBp35(familyInstance, familyInstance2);
						num++;
						foreach (FamilyInstance item4 in list4)
						{
							LBkZzQyHZsd.Delete(item4.Id);
							num2++;
						}
					}
					transaction.Commit();
				}
				string value = (hcvUbed2pPu ? "cùng tiết diện" : "khác tiết diện (h lớn nhất)");
				string mainInstruction = $"Hoàn thành! (Chế độ: {value})\n- Đã tạo {num} dầm liên tục\n- Đã xóa {num2} dầm cũ";
				TaskDialog.Show(Strings.Common_Msg_JoinBeamResult, mainInstruction);
				return Result.Succeeded;
			}
			TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_NotEnoughValidBeams);
			return Result.Cancelled;
		}
		catch (Exception ex2)
		{
			string_0 = ex2.Message;
			return Result.Failed;
		}
	}

	private FamilyInstance AwnUbsJYKpB(Document document_0, List<FamilyInstance> list_0)
	{
		FamilyInstance result = list_0.First();
		double num = 0.0;
		foreach (FamilyInstance item in list_0)
		{
			double beamHeight = GetBeamHeight(document_0, item);
			if (beamHeight > num)
			{
				num = beamHeight;
				result = item;
			}
		}
		return result;
	}

	private double GetBeamHeight(Document doc, FamilyInstance beam)
	{
		FamilySymbol symbol = beam.Symbol;
		if (symbol == null)
		{
			return 0.0;
		}
		string[] array = new string[7] { "h", "H", "Height", "Chiều cao", "d", "D", "Depth" };
		int num = 0;
		Parameter parameter2;
		while (true)
		{
			if (num >= array.Length)
			{
				Parameter parameter = ((Element)symbol).get_Parameter(BuiltInParameter.FAMILY_HEIGHT_PARAM);
				if (parameter != null && parameter.HasValue)
				{
					return parameter.AsDouble();
				}
				try
				{
					Options options = new Options
					{
						ComputeReferences = false,
						DetailLevel = ViewDetailLevel.Coarse
					};
					GeometryElement geometryElement = ((Element)beam).get_Geometry(options);
					if (geometryElement != null)
					{
						BoundingBoxXYZ boundingBox = geometryElement.GetBoundingBox();
						if (boundingBox != null)
						{
							return boundingBox.Max.Z - boundingBox.Min.Z;
						}
					}
				}
				catch
				{
				}
				return 0.0;
			}
			string name = array[num];
			parameter2 = symbol.LookupParameter(name);
			if (parameter2 != null && parameter2.StorageType == StorageType.Double)
			{
				break;
			}
			num++;
		}
		return parameter2.AsDouble();
	}

	private List<List<FamilyInstance>> U0nUbHWJDfW(List<FamilyInstance> list_0)
	{
		List<List<FamilyInstance>> list = new List<List<FamilyInstance>>();
		HashSet<ElementId> hashSet = new HashSet<ElementId>();
		foreach (FamilyInstance item in list_0)
		{
			if (hashSet.Contains(item.Id))
			{
				continue;
			}
			List<FamilyInstance> list2 = new List<FamilyInstance> { item };
			hashSet.Add(item.Id);
			bool flag = true;
			while (flag)
			{
				flag = false;
				foreach (FamilyInstance item2 in list_0)
				{
					if (hashSet.Contains(item2.Id))
					{
						continue;
					}
					foreach (FamilyInstance item3 in list2.ToList())
					{
						if (tO0UbUfXAQr(item3, item2))
						{
							list2.Add(item2);
							hashSet.Add(item2.Id);
							flag = true;
							break;
						}
					}
				}
			}
			if (list2.Count >= 2)
			{
				list.Add(list2);
			}
		}
		return list;
	}

	private bool tO0UbUfXAQr(FamilyInstance familyInstance_0, FamilyInstance familyInstance_1)
	{
		if (!hcvUbed2pPu || !(familyInstance_0.Symbol.Id != familyInstance_1.Symbol.Id))
		{
			if (familyInstance_0.LevelId != familyInstance_1.LevelId)
			{
				return false;
			}
			Line line = (familyInstance_0.Location as LocationCurve)?.Curve as Line;
			Line line2 = (familyInstance_1.Location as LocationCurve)?.Curve as Line;
			if (line == null || line2 == null)
			{
				return false;
			}
			XYZ xYZ = line.Direction.Normalize();
			XYZ source = line2.Direction.Normalize();
			if (Math.Abs(xYZ.DotProduct(source)) >= 0.999)
			{
				XYZ endPoint = line.GetEndPoint(0);
				XYZ endPoint2 = line2.GetEndPoint(0);
				XYZ source2 = endPoint2 - endPoint;
				if (!(xYZ.CrossProduct(source2).GetLength() > 125.0 / 762.0))
				{
					XYZ endPoint3 = line.GetEndPoint(1);
					XYZ endPoint4 = line2.GetEndPoint(1);
					if (!(endPoint.DistanceTo(endPoint2) >= 125.0 / 762.0) || endPoint.DistanceTo(endPoint4) < 125.0 / 762.0 || endPoint3.DistanceTo(endPoint2) < 125.0 / 762.0 || endPoint3.DistanceTo(endPoint4) < 125.0 / 762.0)
					{
						return true;
					}
					return false;
				}
				return false;
			}
			return false;
		}
		return false;
	}

	private List<FamilyInstance> T24UbLHeFUt(List<FamilyInstance> list_0)
	{
		if (list_0.Count > 1)
		{
			List<FamilyInstance> list = new List<FamilyInstance>();
			List<FamilyInstance> list2 = new List<FamilyInstance>(list_0);
			FamilyInstance familyInstance = null;
			foreach (FamilyInstance item in list2)
			{
				Line line = (item.Location as LocationCurve)?.Curve as Line;
				if (line == null)
				{
					continue;
				}
				XYZ endPoint = line.GetEndPoint(0);
				XYZ endPoint2 = line.GetEndPoint(1);
				bool flag = false;
				bool flag2 = false;
				foreach (FamilyInstance item2 in list2)
				{
					if (item2.Id == item.Id)
					{
						continue;
					}
					Line line2 = (item2.Location as LocationCurve)?.Curve as Line;
					if (!(line2 == null))
					{
						XYZ endPoint3 = line2.GetEndPoint(0);
						XYZ endPoint4 = line2.GetEndPoint(1);
						if (!(endPoint.DistanceTo(endPoint3) >= 125.0 / 762.0) || endPoint.DistanceTo(endPoint4) < 125.0 / 762.0)
						{
							flag = true;
						}
						if (!(endPoint2.DistanceTo(endPoint3) >= 125.0 / 762.0) || endPoint2.DistanceTo(endPoint4) < 125.0 / 762.0)
						{
							flag2 = true;
						}
					}
				}
				if (!flag || !flag2)
				{
					familyInstance = item;
					break;
				}
			}
			if (familyInstance == null)
			{
				familyInstance = list2[0];
			}
			list.Add(familyInstance);
			list2.Remove(familyInstance);
			while (list2.Count > 0)
			{
				Line line3 = (list.Last().Location as LocationCurve)?.Curve as Line;
				if (line3 == null)
				{
					break;
				}
				XYZ endPoint5 = line3.GetEndPoint(1);
				XYZ endPoint6 = line3.GetEndPoint(0);
				FamilyInstance familyInstance2 = null;
				foreach (FamilyInstance item3 in list2)
				{
					Line line4 = (item3.Location as LocationCurve)?.Curve as Line;
					if (!(line4 == null))
					{
						XYZ endPoint7 = line4.GetEndPoint(0);
						XYZ endPoint8 = line4.GetEndPoint(1);
						if (!(endPoint5.DistanceTo(endPoint7) >= 125.0 / 762.0) || endPoint5.DistanceTo(endPoint8) < 125.0 / 762.0 || endPoint6.DistanceTo(endPoint7) < 125.0 / 762.0 || endPoint6.DistanceTo(endPoint8) < 125.0 / 762.0)
						{
							familyInstance2 = item3;
							break;
						}
					}
				}
				if (familyInstance2 == null)
				{
					break;
				}
				list.Add(familyInstance2);
				list2.Remove(familyInstance2);
			}
			return list;
		}
		return list_0;
	}

	private Tuple<XYZ, XYZ> ARYUbCh8HE0(List<FamilyInstance> list_0)
	{
		List<XYZ> list = new List<XYZ>();
		foreach (FamilyInstance item3 in list_0)
		{
			Line line = (item3.Location as LocationCurve)?.Curve as Line;
			if (!(line == null))
			{
				list.Add(line.GetEndPoint(0));
				list.Add(line.GetEndPoint(1));
			}
		}
		XYZ item = list[0];
		XYZ item2 = list[0];
		double num = 0.0;
		for (int i = 0; i < list.Count; i++)
		{
			for (int j = i + 1; j < list.Count; j++)
			{
				double num2 = list[i].DistanceTo(list[j]);
				if (!(num2 <= num))
				{
					num = num2;
					item = list[i];
					item2 = list[j];
				}
			}
		}
		return Tuple.Create(item, item2);
	}

	private void ijhUbiFBp35(FamilyInstance familyInstance_0, FamilyInstance familyInstance_1)
	{
		BuiltInParameter[] array = new BuiltInParameter[7]
		{
			BuiltInParameter.STRUCTURAL_BEAM_END0_ELEVATION,
			BuiltInParameter.STRUCTURAL_BEAM_END1_ELEVATION,
			BuiltInParameter.Y_OFFSET_VALUE,
			BuiltInParameter.Z_OFFSET_VALUE,
			BuiltInParameter.STRUCTURAL_BEND_DIR_ANGLE,
			BuiltInParameter.START_EXTENSION,
			BuiltInParameter.END_EXTENSION
		};
		foreach (BuiltInParameter parameterId in array)
		{
			try
			{
				Parameter parameter = ((Element)familyInstance_0).get_Parameter(parameterId);
				if (parameter != null && parameter.HasValue)
				{
					Parameter parameter2 = ((Element)familyInstance_1).get_Parameter(parameterId);
					if (parameter2 != null && !parameter2.IsReadOnly)
					{
						parameter2.Set(parameter.AsDouble());
					}
				}
			}
			catch
			{
			}
		}
		array = new BuiltInParameter[4]
		{
			BuiltInParameter.STRUCTURAL_BEAM_ORIENTATION,
			BuiltInParameter.Z_JUSTIFICATION,
			BuiltInParameter.Y_JUSTIFICATION,
			BuiltInParameter.STRUCTURAL_MATERIAL_PARAM
		};
		foreach (BuiltInParameter parameterId2 in array)
		{
			try
			{
				Parameter parameter3 = ((Element)familyInstance_0).get_Parameter(parameterId2);
				if (parameter3 == null || !parameter3.HasValue)
				{
					continue;
				}
				Parameter parameter4 = ((Element)familyInstance_1).get_Parameter(parameterId2);
				if (parameter4 == null || parameter4.IsReadOnly)
				{
					continue;
				}
				if (parameter3.StorageType != StorageType.Integer)
				{
					if (parameter3.StorageType == StorageType.ElementId)
					{
						parameter4.Set(parameter3.AsElementId());
					}
				}
				else
				{
					parameter4.Set(parameter3.AsInteger());
				}
			}
			catch
			{
			}
		}
		array = new BuiltInParameter[3]
		{
			BuiltInParameter.DOOR_NUMBER,
			BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS,
			BuiltInParameter.STRUCTURAL_REFERENCE_LEVEL_ELEVATION
		};
		foreach (BuiltInParameter parameterId3 in array)
		{
			try
			{
				Parameter parameter5 = ((Element)familyInstance_0).get_Parameter(parameterId3);
				if (parameter5 == null || !parameter5.HasValue || parameter5.StorageType != StorageType.String)
				{
					continue;
				}
				string value = parameter5.AsString();
				if (!string.IsNullOrEmpty(value))
				{
					Parameter parameter6 = ((Element)familyInstance_1).get_Parameter(parameterId3);
					if (parameter6 != null && !parameter6.IsReadOnly)
					{
						parameter6.Set(value);
					}
				}
			}
			catch
			{
			}
		}
		try
		{
			foreach (Parameter parameter9 in familyInstance_0.Parameters)
			{
				if (parameter9 == null || parameter9.IsReadOnly || !parameter9.HasValue || parameter9.Definition is InternalDefinition)
				{
					continue;
				}
				try
				{
					Parameter parameter8 = familyInstance_1.LookupParameter(parameter9.Definition.Name);
					if (parameter8 == null || parameter8.IsReadOnly || parameter8.StorageType != parameter9.StorageType)
					{
						continue;
					}
					switch (parameter9.StorageType)
					{
					case StorageType.String:
					{
						string value2 = parameter9.AsString();
						if (!string.IsNullOrEmpty(value2))
						{
							parameter8.Set(value2);
						}
						break;
					}
					case StorageType.Integer:
						parameter8.Set(parameter9.AsInteger());
						break;
					case StorageType.ElementId:
						parameter8.Set(parameter9.AsElementId());
						break;
					case StorageType.Double:
						parameter8.Set(parameter9.AsDouble());
						break;
					}
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
	}

	internal static bool uDdniLwD3iKVCxyWVvAR()
	{
		return PpdvMhwDTybMlh8etFe8 == null;
	}
}
