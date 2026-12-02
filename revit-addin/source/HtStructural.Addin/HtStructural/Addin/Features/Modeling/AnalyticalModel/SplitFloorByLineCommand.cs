using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Unsorted;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

using Parameter = Autodesk.Revit.DB.Parameter;

using Floor = Autodesk.Revit.DB.Floor;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "SplitFloorByLine", Text = "Chia Sàn", Tooltip = "Chia sàn theo đường Detail Line (Line, Arc, Spline) đã vẽ trước", Panel = "Mô Hình", Order = 100)]
public class SplitFloorByLineCommand : IExternalCommand
{
	private class cihAWlZkoMKQuj5cCxR4
	{
		[CompilerGenerated]
		private XYZ RGUZkkxnwD5;

		[CompilerGenerated]
		private int SVgZkA5Lq7u;

		[CompilerGenerated]
		private Curve fAEZkFYmacK;

		[CompilerGenerated]
		private double jPPZkYTKyfV;

		internal static object BcfKPaXagknBwduCkhAg;

		public XYZ Point
		{
			[CompilerGenerated]
			get
			{
				return RGUZkkxnwD5;
			}
			[CompilerGenerated]
			set
			{
				RGUZkkxnwD5 = value;
			}
		}

		public int BoundaryIndex
		{
			[CompilerGenerated]
			get
			{
				return SVgZkA5Lq7u;
			}
			[CompilerGenerated]
			set
			{
				SVgZkA5Lq7u = value;
			}
		}

		public Curve SplitCurve
		{
			[CompilerGenerated]
			get
			{
				return fAEZkFYmacK;
			}
			[CompilerGenerated]
			set
			{
				fAEZkFYmacK = value;
			}
		}

		public double ParameterOnBoundary
		{
			[CompilerGenerated]
			get
			{
				return jPPZkYTKyfV;
			}
			[CompilerGenerated]
			set
			{
				jPPZkYTKyfV = value;
			}
		}

		internal static bool L0wqo1XaafAQlgHt0p1A()
		{
			return BcfKPaXagknBwduCkhAg == null;
		}
	}

	private class pIalTXZkd8bmK70rR0Uu : ISelectionFilter
	{
		internal static object IX1cuAXaEWHJEaSBQeBE;

		public bool AllowElement(Element element_0)
		{
			return element_0 is Floor;
		}

		public bool AllowReference(Reference reference_0, XYZ xyz_0)
		{
			return false;
		}

		internal static bool coVNw6Xa42ucFp6LdtVo()
		{
			return IX1cuAXaEWHJEaSBQeBE == null;
		}
	}

	private class GjMtCtZkpRn180HRAvU6 : ISelectionFilter
	{
		private static object VbFnYNXakOmkGx7tn4As;

		public bool AllowElement(Element element_0)
		{
			return element_0 is DetailCurve;
		}

		public bool AllowReference(Reference reference_0, XYZ xyz_0)
		{
			return false;
		}

		internal static bool D1qKfeXaAUmQVEk2xy12()
		{
			return VbFnYNXakOmkGx7tn4As == null;
		}
	}

	private const double Tolerance = 0.001;

	internal static object DyRZOrwZJXNXcoAuf43k;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (!LicenseGuard.tOJnY6IkaNh())
		{
			return Result.Cancelled;
		}
		try
		{
			UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
			Document document = activeUIDocument.Document;
			Floor floor;
			try
			{
				SelectionPromptBanner.Show("CHỌN SÀN CẦN CHIA", "Chọn sàn cần chia", "Nhấn ESC để hủy");
				Reference reference = activeUIDocument.Selection.PickObject(ObjectType.Element, new pIalTXZkd8bmK70rR0Uu(), "Chọn sàn cần chia");
				floor = document.GetElement(reference) as Floor;
				if (floor == null)
				{
					TaskDialog.Show(Strings.Common_Dialog_Error, Strings.Common_Msg_CannotGetFloorInfo);
					return Result.Cancelled;
				}
			}
			catch (Autodesk.Revit.Exceptions.OperationCanceledException)
			{
				return Result.Cancelled;
			}
			finally
			{
				SelectionPromptBanner.kgo9bEPQU1();
			}
			IList<Reference> list;
			try
			{
				SelectionPromptBanner.Show("CHỌN ĐƯỜNG CHIA SÀN", "Chọn các Detail Line dùng để cắt sàn", "Nhấn ESC hoặc Finish để hoàn tất");
				list = activeUIDocument.Selection.PickObjects(ObjectType.Element, new GjMtCtZkpRn180HRAvU6(), "Chọn các Detail Line để chia sàn (nhấn Finish khi xong)");
			}
			catch (Autodesk.Revit.Exceptions.OperationCanceledException)
			{
				return Result.Cancelled;
			}
			finally
			{
				SelectionPromptBanner.kgo9bEPQU1();
			}
			if (list != null && list.Count != 0)
			{
				List<Curve> list2 = new List<Curve>();
				foreach (Reference item in list)
				{
					if (document.GetElement(item) is DetailCurve { GeometryCurve: var geometryCurve } && geometryCurve != null)
					{
						list2.Add(geometryCurve);
					}
				}
				if (list2.Count == 0)
				{
					TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_NoValidCurveFromLines);
					return Result.Cancelled;
				}
				FloorType floorType = floor.FloorType;
				ElementId levelId = floor.LevelId;
				if (!(document.GetElement(levelId) is Level))
				{
					TaskDialog.Show(Strings.Common_Dialog_Error, Strings.Common_Msg_CannotDetermineFloorLevel);
					return Result.Cancelled;
				}
				List<Curve> list3 = rk4UT44jcBk(document, floor);
				if (list3 == null || list3.Count == 0)
				{
					TaskDialog.Show(Strings.Common_Dialog_Error, Strings.Common_Msg_CannotGetFloorBoundary);
					return Result.Cancelled;
				}
				double double_ = hVUUTo7s6uR(floor);
				List<List<Curve>> list4 = mwdUTAOEBPK(list3, list2, double_);
				if (list4 != null && list4.Count >= 2)
				{
					int num = 0;
					using (Transaction transaction = new Transaction(document, "Chia sàn theo Detail Line"))
					{
						transaction.Start();
						try
						{
							Dictionary<string, object> dictionary_ = p10U3HlAMyh(floor);
							foreach (List<Curve> item2 in list4)
							{
								try
								{
									CurveLoop curveLoop = Q8IU3nOvhgY(item2);
									if (curveLoop != null && curveLoop.GetExactLength() >= 1.0)
									{
										List<CurveLoop> profile = new List<CurveLoop> { curveLoop };
										Floor floor2 = Floor.Create(document, profile, floorType.Id, levelId);
										if (floor2 != null)
										{
											ikUU3UKG7nX(dictionary_, floor2);
											num++;
										}
									}
								}
								catch (Exception)
								{
								}
							}
							if (num >= 2)
							{
								document.Delete(floor.Id);
							}
							transaction.Commit();
						}
						catch (Exception ex4)
						{
							transaction.RollBack();
							string_0 = string.Format(Strings.Common_Msg_ErrorPrefix, ex4.Message);
							return Result.Failed;
						}
					}
					if (num < 2)
					{
						TaskDialog.Show(Strings.Common_Dialog_Notice, "Không thể chia sàn với các đường đã chọn.\n\nCó thể do:\n- Đường chia không cắt qua biên sàn đúng cách\n- Vùng tạo ra quá nhỏ hoặc không hợp lệ");
					}
					else
					{
						TaskDialog.Show(Strings.Common_Dialog_Result, string.Format(Strings.Common_Msg_SplitFloorResult, num));
					}
					return Result.Succeeded;
				}
				TaskDialog.Show(Strings.Common_Dialog_Notice, "Không thể chia sàn với các đường đã chọn.\n\nLưu ý:\n- Đường chia phải cắt qua biên sàn tại 2 điểm trở lên\n- Đường chia phải nằm trong hoặc giao với phạm vi sàn");
				return Result.Cancelled;
			}
			TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_SelectDetailLine);
			return Result.Cancelled;
		}
		catch (Exception ex5)
		{
			string_0 = ex5.Message;
			return Result.Failed;
		}
	}

	private List<Curve> rk4UT44jcBk(Document document_0, Floor floor_0)
	{
		List<Curve> list = new List<Curve>();
		try
		{
			if (floor_0.SketchId != null && floor_0.SketchId != ElementId.InvalidElementId && document_0.GetElement(floor_0.SketchId) is Sketch { Profile: not null } sketch)
			{
				foreach (CurveArray item2 in sketch.Profile)
				{
					foreach (Curve item3 in item2)
					{
						list.Add(item3);
					}
				}
				if (list.Count > 0)
				{
					return list;
				}
			}
			Options options = new Options
			{
				ComputeReferences = true,
				DetailLevel = ViewDetailLevel.Fine
			};
			GeometryElement geometryElement = ((Element)floor_0).get_Geometry(options);
			if (geometryElement != null)
			{
				foreach (GeometryObject item4 in geometryElement)
				{
					if (!(item4 is Solid solid))
					{
						continue;
					}
					Face face = null;
					double num = double.MinValue;
					foreach (Face face2 in solid.Faces)
					{
						if (face2 is PlanarFace planarFace && planarFace.FaceNormal.Z > 0.9 && planarFace.Origin.Z > num)
						{
							num = planarFace.Origin.Z;
							face = face2;
						}
					}
					if (!(face != null))
					{
						continue;
					}
					{
						IEnumerator enumerator = face.EdgeLoops.GetEnumerator();
						try
						{
							if (!enumerator.MoveNext())
							{
								continue;
							}
							foreach (Edge item5 in (EdgeArray)enumerator.Current)
							{
								list.Add(item5.AsCurve());
							}
						}
						finally
						{
							IDisposable disposable = enumerator as IDisposable;
							if (disposable != null)
							{
								disposable.Dispose();
							}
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

	private double hVUUTo7s6uR(Floor floor_0)
	{
		try
		{
			BoundingBoxXYZ boundingBoxXYZ = ((Element)floor_0).get_BoundingBox((View)null);
			if (boundingBoxXYZ != null)
			{
				return boundingBoxXYZ.Max.Z;
			}
			Parameter parameter = ((Element)floor_0).get_Parameter(BuiltInParameter.LEVEL_PARAM);
			if (parameter != null && floor_0.Document.GetElement(parameter.AsElementId()) is Level { Elevation: var elevation })
			{
				return elevation;
			}
		}
		catch
		{
		}
		return 0.0;
	}

	private List<Curve> Rk7UTkYgJ68(List<Curve> list_0)
	{
		List<Curve> list = new List<Curve>();
		foreach (Curve item in list_0)
		{
			if (!(item is Line line))
			{
				if (!(item is Arc arc))
				{
					IList<XYZ> list2 = item.Tessellate();
					for (int i = 0; i < list2.Count - 1; i++)
					{
						XYZ xYZ = new XYZ(list2[i].X, list2[i].Y, 0.0);
						XYZ xYZ2 = new XYZ(list2[i + 1].X, list2[i + 1].Y, 0.0);
						if (!(xYZ.DistanceTo(xYZ2) <= 0.001))
						{
							list.Add(Line.CreateBound(xYZ, xYZ2));
						}
					}
				}
				else
				{
					list.Add(Arc.Create(new XYZ(arc.GetEndPoint(0).X, arc.GetEndPoint(0).Y, 0.0), new XYZ(arc.GetEndPoint(1).X, arc.GetEndPoint(1).Y, 0.0), new XYZ(arc.Evaluate(0.5, normalized: true).X, arc.Evaluate(0.5, normalized: true).Y, 0.0)));
				}
			}
			else
			{
				list.Add(Line.CreateBound(new XYZ(line.GetEndPoint(0).X, line.GetEndPoint(0).Y, 0.0), new XYZ(line.GetEndPoint(1).X, line.GetEndPoint(1).Y, 0.0)));
			}
		}
		return list;
	}

	private List<List<Curve>> mwdUTAOEBPK(List<Curve> list_0, List<Curve> list_1, double double_0)
	{
		List<List<Curve>> list = new List<List<Curve>> { list_0 };
		foreach (Curve item in Rk7UTkYgJ68(list_1))
		{
			List<List<Curve>> list2 = new List<List<Curve>>();
			foreach (List<Curve> item2 in list)
			{
				List<List<Curve>> list3 = fZtUTFDpqqd(item2, item, double_0);
				if (list3 == null || list3.Count < 2)
				{
					list2.Add(item2);
				}
				else
				{
					list2.AddRange(list3);
				}
			}
			list = list2;
		}
		if (list.Count > 1)
		{
			return list;
		}
		return null;
	}

	private List<List<Curve>> fZtUTFDpqqd(List<Curve> list_0, Curve curve_0, double double_0)
	{
		List<List<Curve>> list = new List<List<Curve>>();
		List<XYZ> list2 = new List<XYZ>();
		List<int> list3 = new List<int>();
		for (int i = 0; i < list_0.Count; i++)
		{
			List<XYZ> list4 = curve_0.nHrnp71Eh1Q(list_0[i]);
			if (list4.Count == 0)
			{
				SetComparisonResult setComparisonResult = curve_0.qO1np1TCxXM(list_0[i]);
				if (setComparisonResult != SetComparisonResult.Overlap && setComparisonResult != SetComparisonResult.Subset)
				{
					continue;
				}
			}
			if (list4.Count <= 0)
			{
				continue;
			}
			foreach (XYZ RnpZkzT2sBp in list4)
			{
				if (!list2.Any((XYZ p) => p.DistanceTo(RnpZkzT2sBp) < 0.001))
				{
					list2.Add(RnpZkzT2sBp);
					list3.Add(i);
				}
			}
		}
		if (list2.Count >= 2)
		{
			if (curve_0 is Line line)
			{
				XYZ SL8ZAnlhSjS = line.GetEndPoint(0);
				list2 = list2.OrderBy((XYZ p) => p.DistanceTo(SL8ZAnlhSjS)).ToList();
			}
			XYZ xYZ = list2.First();
			XYZ xYZ2 = list2.Last();
			List<Curve> list5 = QaMUTY7sNuD(list_0, xYZ, xYZ2, bool_0: true);
			list5.Add(Line.CreateBound(xYZ2, xYZ));
			List<Curve> list6 = QaMUTY7sNuD(list_0, xYZ, xYZ2, bool_0: false);
			list6.Add(Line.CreateBound(xYZ2, xYZ));
			if (list5.Count > 0)
			{
				list.Add(ivTU3VtI2vN(list5, double_0));
			}
			if (list6.Count > 0)
			{
				list.Add(ivTU3VtI2vN(list6, double_0));
			}
			return list;
		}
		return null;
	}

	private List<Curve> QaMUTY7sNuD(List<Curve> list_0, XYZ xyz_0, XYZ xyz_1, bool bool_0)
	{
		new List<Curve>();
		int num = -1;
		for (int i = 0; i < list_0.Count; i++)
		{
			if (!(list_0[i].Distance(xyz_0) >= 0.001))
			{
				num = i;
				break;
			}
		}
		if (num != -1)
		{
			List<XYZ> list = new List<XYZ>();
			foreach (Curve item in list_0)
			{
				list.Add(item.GetEndPoint(0));
			}
			List<XYZ> list_1 = wplUTdxiQKt(list, xyz_0, xyz_1);
			List<XYZ> list_2 = Sx9UTtrWfle(list_1, xyz_0, xyz_1);
			List<XYZ> list_3 = Sx9UTtrWfle(list_1, xyz_1, xyz_0);
			if (!bool_0)
			{
				return J9rUTzYwvRP(list_3);
			}
			return J9rUTzYwvRP(list_2);
		}
		return new List<Curve>();
	}

	private List<XYZ> wplUTdxiQKt(List<XYZ> list_0, XYZ xyz_0, XYZ xyz_1)
	{
		List<XYZ> list = new List<XYZ>();
		for (int i = 0; i < list_0.Count; i++)
		{
			XYZ xYZ = list_0[i];
			XYZ xyz_2 = list_0[(i + 1) % list_0.Count];
			list.Add(xYZ);
			if (xUjUTprcHT7(xyz_0, xYZ, xyz_2))
			{
				list.Add(xyz_0);
			}
			if (xUjUTprcHT7(xyz_1, xYZ, xyz_2))
			{
				list.Add(xyz_1);
			}
		}
		return list;
	}

	private bool xUjUTprcHT7(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2)
	{
		double num = xyz_0.DistanceTo(xyz_1) + xyz_0.DistanceTo(xyz_2);
		double num2 = xyz_1.DistanceTo(xyz_2);
		if (Math.Abs(num - num2) >= 0.001 || !(xyz_0.DistanceTo(xyz_1) > 0.001))
		{
			return false;
		}
		return xyz_0.DistanceTo(xyz_2) > 0.001;
	}

	private List<XYZ> Sx9UTtrWfle(List<XYZ> list_0, XYZ xyz_0, XYZ xyz_1)
	{
		List<XYZ> list = new List<XYZ>();
		int num = -1;
		for (int i = 0; i < list_0.Count; i++)
		{
			if (!(list_0[i].DistanceTo(xyz_0) >= 0.001))
			{
				num = i;
				break;
			}
		}
		if (num != -1)
		{
			for (int j = 0; j < list_0.Count * 2; j++)
			{
				int index = (num + j) % list_0.Count;
				XYZ xYZ = list_0[index];
				list.Add(xYZ);
				if (!(xYZ.DistanceTo(xyz_1) >= 0.001))
				{
					break;
				}
			}
			return list;
		}
		return list;
	}

	private List<Curve> J9rUTzYwvRP(List<XYZ> list_0)
	{
		List<Curve> list = new List<Curve>();
		if (list_0.Count >= 2)
		{
			for (int i = 0; i < list_0.Count - 1; i++)
			{
				if (!(list_0[i].DistanceTo(list_0[i + 1]) <= 0.001))
				{
					list.Add(Line.CreateBound(list_0[i], list_0[i + 1]));
				}
			}
			return list;
		}
		return list;
	}

	private List<Curve> ivTU3VtI2vN(List<Curve> list_0, double double_0)
	{
		List<Curve> list = new List<Curve>();
		foreach (Curve item in list_0)
		{
			XYZ endPoint = item.GetEndPoint(0);
			XYZ endPoint2 = item.GetEndPoint(1);
			list.Add(Line.CreateBound(new XYZ(endPoint.X, endPoint.Y, double_0), new XYZ(endPoint2.X, endPoint2.Y, double_0)));
		}
		return list;
	}

	private CurveLoop Q8IU3nOvhgY(List<Curve> list_0)
	{
		try
		{
			if (list_0 == null || list_0.Count < 3)
			{
				return null;
			}
			List<Curve> list = m9GU3sUwiZx(list_0);
			if (list == null || list.Count < 3)
			{
				return null;
			}
			CurveLoop curveLoop = new CurveLoop();
			foreach (Curve item in list)
			{
				curveLoop.Append(item);
			}
			return curveLoop;
		}
		catch
		{
			return null;
		}
	}

	private List<Curve> m9GU3sUwiZx(List<Curve> list_0)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return null;
		}
		List<Curve> list = new List<Curve>();
		List<Curve> list2 = new List<Curve>(list_0);
		list.Add(list2[0]);
		list2.RemoveAt(0);
		while (list2.Count > 0)
		{
			XYZ endPoint = list.Last().GetEndPoint(1);
			bool flag = false;
			for (int i = 0; i < list2.Count; i++)
			{
				Curve curve = list2[i];
				XYZ endPoint2 = curve.GetEndPoint(0);
				XYZ endPoint3 = curve.GetEndPoint(1);
				if (endPoint.DistanceTo(endPoint2) >= 0.001)
				{
					if (!(endPoint.DistanceTo(endPoint3) >= 0.001))
					{
						list.Add(curve.CreateReversed());
						list2.RemoveAt(i);
						flag = true;
						break;
					}
					continue;
				}
				list.Add(curve);
				list2.RemoveAt(i);
				flag = true;
				break;
			}
			if (!flag)
			{
				break;
			}
		}
		return list;
	}

	private Dictionary<string, object> p10U3HlAMyh(Floor floor_0)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		try
		{
			Parameter parameter = ((Element)floor_0).get_Parameter(BuiltInParameter.FLOOR_HEIGHTABOVELEVEL_PARAM);
			if (parameter != null && parameter.HasValue)
			{
				dictionary["HeightOffset"] = parameter.AsDouble();
			}
			Parameter parameter2 = ((Element)floor_0).get_Parameter(BuiltInParameter.FLOOR_PARAM_IS_STRUCTURAL);
			if (parameter2 != null && parameter2.HasValue)
			{
				dictionary["Structural"] = parameter2.AsInteger();
			}
			Parameter parameter3 = ((Element)floor_0).get_Parameter(BuiltInParameter.DOOR_NUMBER);
			if (parameter3 != null && !string.IsNullOrEmpty(parameter3.AsString()))
			{
				dictionary["Mark"] = parameter3.AsString();
			}
			Parameter parameter4 = ((Element)floor_0).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
			if (parameter4 != null && !string.IsNullOrEmpty(parameter4.AsString()))
			{
				dictionary["Comments"] = parameter4.AsString();
			}
		}
		catch
		{
		}
		return dictionary;
	}

	private void ikUU3UKG7nX(Dictionary<string, object> dictionary_0, Floor floor_0)
	{
		try
		{
			if (dictionary_0.ContainsKey("HeightOffset"))
			{
				Parameter parameter = ((Element)floor_0).get_Parameter(BuiltInParameter.FLOOR_HEIGHTABOVELEVEL_PARAM);
				if (parameter != null && !parameter.IsReadOnly)
				{
					parameter.Set((double)dictionary_0["HeightOffset"]);
				}
			}
			if (dictionary_0.ContainsKey("Structural"))
			{
				Parameter parameter2 = ((Element)floor_0).get_Parameter(BuiltInParameter.FLOOR_PARAM_IS_STRUCTURAL);
				if (parameter2 != null && !parameter2.IsReadOnly)
				{
					parameter2.Set((int)dictionary_0["Structural"]);
				}
			}
			if (dictionary_0.ContainsKey("Mark"))
			{
				Parameter parameter3 = ((Element)floor_0).get_Parameter(BuiltInParameter.DOOR_NUMBER);
				if (parameter3 != null && !parameter3.IsReadOnly)
				{
					parameter3.Set((string)dictionary_0["Mark"]);
				}
			}
			if (dictionary_0.ContainsKey("Comments"))
			{
				Parameter parameter4 = ((Element)floor_0).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
				if (parameter4 != null && !parameter4.IsReadOnly)
				{
					parameter4.Set((string)dictionary_0["Comments"]);
				}
			}
		}
		catch
		{
		}
	}

	internal static bool guRrpPwZDvNdjj33Owk3()
	{
		return DyRZOrwZJXNXcoAuf43k == null;
	}
}
