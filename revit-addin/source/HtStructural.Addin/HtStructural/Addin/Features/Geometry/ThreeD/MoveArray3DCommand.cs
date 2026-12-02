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
using HtStructural.Addin.Windows;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Slab.FloorRebar;

namespace HtStructural.Addin.Features.Geometry.ThreeD;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "MoveArray3D", Text = "Move / Array 3D", Tooltip = "Di chuy?n, sao chép ho?c array các ph?n t? theo tr?c ho?c du?ng d?n.", Panel = "Ti?n Ích", Order = 80)]
public class MoveArray3DCommand : IExternalCommand
{
	private struct CjxOvFZkgLsMDrkSePvt(XYZ xyz_0, XYZ xyz_1)
	{
		public XYZ Point = xyz_0;

		public XYZ wosZkawDbeZ = xyz_1;

		internal static object iMq8YSXaQic7XRI2H2hm;

		internal static bool TqrVoQXa6bjLbpPFIIDF()
		{
			return iMq8YSXaQic7XRI2H2hm == null;
		}
	}

	internal static object LK53YMw3kyBT8hxLHomU;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (LicenseGuard.tOJnY6IkaNh())
		{
			try
			{
				UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
				if (activeUIDocument != null)
				{
					MoveArray3DWindow moveArray3DWindow = new MoveArray3DWindow();
					if (moveArray3DWindow.ShowDialog() == true && !moveArray3DWindow.WasCancelled && moveArray3DWindow.ResultSettings != null)
					{
						Document document = activeUIDocument.Document;
						MoveArray3DOptions resultSettings = moveArray3DWindow.ResultSettings;
						switch (resultSettings.Mode)
						{
						case OperationMode.ArrayAlongPath:
							if (resultSettings.ArraySettings == null)
							{
								string_0 = Strings.Common_Msg_MissingArrayConfig;
								return Result.Failed;
							}
							return oThUTPNnyCc(document, activeUIDocument, resultSettings.ArraySettings);
						case OperationMode.AxisMoveCopy:
							if (resultSettings.AxisSettings != null)
							{
								return HQwUTZ5N2oe(document, activeUIDocument, resultSettings.AxisSettings);
							}
							string_0 = Strings.Common_Msg_MissingMoveCopyConfig;
							return Result.Failed;
						default:
							string_0 = Strings.Common_Msg_InvalidExecutionMode;
							return Result.Failed;
						}
					}
					return Result.Cancelled;
				}
				string_0 = "No active document.";
				return Result.Cancelled;
			}
			catch (Autodesk.Revit.Exceptions.OperationCanceledException)
			{
				return Result.Cancelled;
			}
			catch (Exception ex2)
			{
				string_0 = ex2.Message;
				return Result.Failed;
			}
		}
		return Result.Cancelled;
	}

	private Result HQwUTZ5N2oe(Document document_0, UIDocument uidocument_0, AxisMoveSettings axisMoveSettings_0)
	{
		IList<Reference> list = uidocument_0.Selection.PickObjects(ObjectType.Element, Strings.Common_Msg_SelectElementsToMove);
		if (list != null && list.Count != 0)
		{
			List<ElementId> list2 = list.Select((Reference r) => r.ElementId).Distinct().ToList();
			double num = UnitUtils.ConvertToInternalUnits(axisMoveSettings_0.DistanceMillimeters, UnitTypeId.Millimeters);
			if (num > 0.0)
			{
				XYZ xYZ = TDKUTh3IZ0g(axisMoveSettings_0.Direction).Normalize().Multiply(num);
				using Transaction transaction = new Transaction(document_0, (axisMoveSettings_0.Mode == AxisMode.Move) ? "Move Elements" : "Copy Elements");
				transaction.Start();
				if (axisMoveSettings_0.Mode != AxisMode.Move)
				{
					int num2 = Math.Max(1, axisMoveSettings_0.Copies);
					for (int num3 = 1; num3 <= num2; num3++)
					{
						XYZ translation = xYZ.Multiply(num3);
						ElementTransformUtils.CopyElements(document_0, list2, translation);
					}
					transaction.Commit();
					uidocument_0.RefreshActiveView();
					TaskDialog.Show(Strings.Common_Dialog_Completed, $"Ðã t?o {num2} b?n sao.");
				}
				else
				{
					ElementTransformUtils.MoveElements(document_0, list2, xYZ);
					transaction.Commit();
					uidocument_0.RefreshActiveView();
					TaskDialog.Show(Strings.Common_Dialog_Completed, $"Ðã di chuy?n {list2.Count} ph?n t?.");
				}
				return Result.Succeeded;
			}
			TaskDialog.Show("L?i", Strings.Common_Msg_DistanceMustBePositive);
			return Result.Failed;
		}
		TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_NoElementSelected3);
		return Result.Cancelled;
	}

	private Result oThUTPNnyCc(Document document_0, UIDocument uidocument_0, ArrayMoveSettings arrayMoveSettings_0)
	{
		IList<Reference> list = uidocument_0.Selection.PickObjects(ObjectType.Element, Strings.Common_Msg_SelectElementsToArray);
		if (list != null && list.Count != 0)
		{
			List<ElementId> list2 = list.Select((Reference r) => r.ElementId).Distinct().ToList();
			IList<Reference> list3;
			try
			{
				list3 = ((arrayMoveSettings_0.PathSelectionMode == PathSelectionMode.Edges) ? uidocument_0.Selection.PickObjects(ObjectType.Edge, Strings.Common_Msg_SelectEdges3D) : uidocument_0.Selection.PickObjects(ObjectType.Element, Strings.Common_Msg_SelectPathLines));
			}
			catch (Autodesk.Revit.Exceptions.OperationCanceledException)
			{
				return Result.Cancelled;
			}
			if (list3 == null || list3.Count == 0)
			{
				return Result.Cancelled;
			}
			List<Curve> list4 = new List<Curve>();
			if (arrayMoveSettings_0.PathSelectionMode != PathSelectionMode.Edges)
			{
				foreach (ElementId item in list3.Select((Reference r) => r.ElementId).Distinct().ToList())
				{
					Curve curve = DS3UTwCYthZ(document_0.GetElement(item));
					if (curve != null)
					{
						list4.Add(curve);
					}
				}
			}
			else
			{
				foreach (Reference item2 in list3)
				{
					Element element = document_0.GetElement(item2);
					if (element != null && element.GetGeometryObjectFromReference(item2) is Edge edge)
					{
						list4.Add(edge.AsCurve());
					}
				}
			}
			if (list4.Count != 0)
			{
				List<Curve> list5 = RcEUTJsmF8e(list4);
				List<Curve> list6 = qDgUTDcAva7(list5, out var string_);
				if (list6.Count < list5.Count)
				{
					TaskDialog.Show(Strings.Common_Dialog_Warning, $"Chỉ nối được {list6.Count}/{list5.Count} đoạn đường dẫn. Có thể các đoạn không liên tục hoặc khoảng hở > 100mm.");
				}
				if (list6.Count != 0)
				{
					double num = list6.Sum((Curve c) => c.Length);
					int num2 = arrayMoveSettings_0.Count;
					double num3 = 0.0;
					if (arrayMoveSettings_0.Mode == ArrayMode.ByDistance)
					{
						num3 = UnitUtils.ConvertToInternalUnits(arrayMoveSettings_0.SpacingMillimeters, UnitTypeId.Millimeters);
						if (num3 <= 0.0)
						{
							TaskDialog.Show(Strings.Common_Dialog_Error, Strings.Common_Msg_DistanceMustBePositive);
							return Result.Failed;
						}
						num2 = (int)Math.Floor(num / num3) + 1;
					}
					else
					{
						if (num2 < 2)
						{
							TaskDialog.Show(Strings.Common_Dialog_Error, Strings.Common_Msg_QuantityMustBeMin2);
							return Result.Failed;
						}
						num3 = num / (double)(num2 - 1);
					}
					if (num2 >= 2)
					{
						List<CjxOvFZkgLsMDrkSePvt> list7 = BKsUTRDplLi(list6, num2, num3, num);
						if (list7.Count == 0)
						{
							return Result.Failed;
						}
						XYZ source = XRMUTGPxsbq(document_0, list2);
						CjxOvFZkgLsMDrkSePvt cjxOvFZkgLsMDrkSePvt = list7.First();
						CjxOvFZkgLsMDrkSePvt cjxOvFZkgLsMDrkSePvt2 = list7.Last();
						if (cjxOvFZkgLsMDrkSePvt.Point.DistanceTo(source) > cjxOvFZkgLsMDrkSePvt2.Point.DistanceTo(source))
						{
							list7.Reverse();
							for (int num4 = 0; num4 < list7.Count; num4++)
							{
								list7[num4] = new CjxOvFZkgLsMDrkSePvt(list7[num4].Point, -list7[num4].wosZkawDbeZ);
							}
						}
						bool flag = false;
						if (TaskDialog.Show(Strings.Common_Dialog_Confirm, Strings.Common_Msg_ConfirmDeleteOriginalAfterArray, TaskDialogCommonButtons.Yes | TaskDialogCommonButtons.No) == TaskDialogResult.Yes)
						{
							flag = true;
						}
						using Transaction transaction = new Transaction(document_0, "Array Elements Along Path");
						FailureHandlingOptions failureHandlingOptions = transaction.GetFailureHandlingOptions();
						failureHandlingOptions.SetFailuresPreprocessor(new FloorRebarFailuresPreprocessor());
						transaction.SetFailureHandlingOptions(failureHandlingOptions);
						transaction.Start();
						XYZ wosZkawDbeZ = list7[0].wosZkawDbeZ;
						XYZ point = list7[0].Point;
						XYZ xYZ = XRMUTGPxsbq(document_0, list2);
						_ = point - xYZ;
						int num5 = 0;
						for (int num6 = ((!flag) ? 1 : 0); num6 < list7.Count; num6++)
						{
							CjxOvFZkgLsMDrkSePvt cjxOvFZkgLsMDrkSePvt3 = list7[num6];
							XYZ point2 = cjxOvFZkgLsMDrkSePvt3.Point;
							XYZ wosZkawDbeZ2 = cjxOvFZkgLsMDrkSePvt3.wosZkawDbeZ;
							XYZ xYZ2 = point2 - point;
							if (xYZ2.IsZeroLength() && !flag)
							{
								continue;
							}
							ICollection<ElementId> collection = ElementTransformUtils.CopyElements(document_0, list2, xYZ2);
							if (!wosZkawDbeZ.IsAlmostEqualTo(wosZkawDbeZ2))
							{
								XYZ xYZ3 = wosZkawDbeZ.CrossProduct(wosZkawDbeZ2);
								if (!xYZ3.IsZeroLength())
								{
									double angle = wosZkawDbeZ.AngleTo(wosZkawDbeZ2);
									Line axis = Line.CreateBound(point2, point2 + xYZ3);
									ElementTransformUtils.RotateElements(document_0, collection, axis, angle);
								}
							}
							num5 += collection.Count;
							if (collection.Count <= 0)
							{
								continue;
							}
							ElementId id = list2.First();
							if (!(document_0.GetElement(id) is Rebar rebar))
							{
								continue;
							}
							ElementId hostId = rebar.GetHostId();
							if (!(hostId != ElementId.InvalidElementId))
							{
								continue;
							}
							foreach (ElementId item3 in collection)
							{
								if (document_0.GetElement(item3) is Rebar rebar2)
								{
									try
									{
										rebar2.SetHostId(document_0, hostId);
									}
									catch
									{
									}
								}
							}
						}
						if (flag)
						{
							document_0.Delete(list2);
						}
						transaction.Commit();
						uidocument_0.RefreshActiveView();
						TaskDialog.Show(Strings.Common_Dialog_Completed, string.Format(Strings.Common_Msg_CreatedArrayGroups3D, num5 / list2.Count));
						return Result.Succeeded;
					}
					TaskDialog.Show(Strings.Common_Dialog_Error, Strings.Common_Msg_NotEnoughLengthArray);
					return Result.Failed;
				}
				TaskDialog.Show(Strings.Common_Msg_ErrorSortPath, string_);
				return Result.Failed;
			}
			return Result.Failed;
		}
		TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_NoElementSelected);
		return Result.Cancelled;
	}

	private static List<CjxOvFZkgLsMDrkSePvt> BKsUTRDplLi(List<Curve> list_0, int int_0, double double_0, double double_1)
	{
		List<CjxOvFZkgLsMDrkSePvt> list = new List<CjxOvFZkgLsMDrkSePvt>();
		int i = 0;
		double num = 0.0;
		for (int j = 0; j < int_0; j++)
		{
			double num2 = (double)j * double_0;
			if (num2 > double_1 + 1E-09)
			{
				break;
			}
			for (; i < list_0.Count; i++)
			{
				Curve curve = list_0[i];
				double length = curve.Length;
				if (num2 > num + length + 1E-09)
				{
					num += length;
					continue;
				}
				double num3 = num2 - num;
				if (!(num3 >= 0.0))
				{
					num3 = 0.0;
				}
				if (!(num3 <= length))
				{
					num3 = length;
				}
				double num4 = num3 / length;
				if (!(num4 >= 0.0))
				{
					num4 = 0.0;
				}
				if (!(num4 <= 1.0))
				{
					num4 = 1.0;
				}
				XYZ xyz_ = curve.Evaluate(num4, normalized: true);
				XYZ xyz_2 = curve.ComputeDerivatives(num4, normalized: true).BasisX.Normalize();
				list.Add(new CjxOvFZkgLsMDrkSePvt(xyz_, xyz_2));
				break;
			}
		}
		return list;
	}

	private static List<Curve> RcEUTJsmF8e(List<Curve> list_0)
	{
		List<Curve> list = new List<Curve>();
		foreach (Curve item in list_0)
		{
			bool flag = false;
			foreach (Curve item2 in list)
			{
				XYZ endPoint = item2.GetEndPoint(0);
				XYZ endPoint2 = item2.GetEndPoint(1);
				XYZ endPoint3 = item.GetEndPoint(0);
				XYZ endPoint4 = item.GetEndPoint(1);
				if ((endPoint.IsAlmostEqualTo(endPoint3) && endPoint2.IsAlmostEqualTo(endPoint4)) || (endPoint.IsAlmostEqualTo(endPoint4) && endPoint2.IsAlmostEqualTo(endPoint3)))
				{
					XYZ xYZ = item2.Evaluate(0.5, normalized: true);
					XYZ source = item.Evaluate(0.5, normalized: true);
					if (xYZ.IsAlmostEqualTo(source))
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				list.Add(item);
			}
		}
		return list;
	}

	private static List<Curve> qDgUTDcAva7(List<Curve> list_0, out string string_0)
	{
		string_0 = string.Empty;
		if (list_0.Count != 0)
		{
			if (list_0.Count != 1)
			{
				double double_ = UnitUtils.ConvertToInternalUnits(1.0, UnitTypeId.Millimeters);
				Dictionary<int, List<int>> dictionary = new Dictionary<int, List<int>>();
				for (int i = 0; i < list_0.Count; i++)
				{
					dictionary[i] = new List<int>();
				}
				for (int j = 0; j < list_0.Count; j++)
				{
					for (int k = j + 1; k < list_0.Count; k++)
					{
						if (RNqUTbaphtS(list_0[j], list_0[k], double_))
						{
							dictionary[j].Add(k);
							dictionary[k].Add(j);
						}
					}
				}
				int num = -1;
				foreach (KeyValuePair<int, List<int>> item in dictionary)
				{
					if (item.Value.Count == 1)
					{
						num = item.Key;
						break;
					}
				}
				if (num == -1)
				{
					num = 0;
				}
				HashSet<int> hashSet = new HashSet<int>();
				List<int> list = new List<int>();
				Stack<int> stack = new Stack<int>();
				stack.Push(num);
				while (stack.Count > 0)
				{
					int num2 = stack.Pop();
					if (hashSet.Contains(num2))
					{
						continue;
					}
					hashSet.Add(num2);
					list.Add(num2);
					if (!dictionary.ContainsKey(num2))
					{
						continue;
					}
					foreach (int item2 in dictionary[num2])
					{
						if (!hashSet.Contains(item2))
						{
							stack.Push(item2);
						}
					}
				}
				if (list.Count == list_0.Count)
				{
					List<Curve> list2 = new List<Curve>();
					Curve curve = null;
					{
						foreach (int item3 in list)
						{
							Curve curve2 = list_0[item3];
							if (!(curve == null))
							{
								XYZ endPoint = curve.GetEndPoint(1);
								if (!NlAUTBWE86b(curve2.GetEndPoint(0), endPoint, double_) && NlAUTBWE86b(curve2.GetEndPoint(1), endPoint, double_))
								{
									curve2 = curve2.CreateReversed();
								}
							}
							else if (list.Count > 1)
							{
								int index = list[1];
								Curve curve_ = list_0[index];
								if (!JqMUTvLA1ZM(curve2.GetEndPoint(1), curve_, double_) && JqMUTvLA1ZM(curve2.GetEndPoint(0), curve_, double_))
								{
									curve2 = curve2.CreateReversed();
								}
							}
							list2.Add(curve2);
							curve = curve2;
						}
						return list2;
					}
				}
				string_0 = Strings.Common_Msg_CannotJoinAllPaths;
				return new List<Curve>();
			}
			return new List<Curve>(list_0);
		}
		return new List<Curve>();
	}

	private static bool RNqUTbaphtS(Curve curve_0, Curve curve_1, double double_0)
	{
		if (NlAUTBWE86b(curve_0.GetEndPoint(0), curve_1.GetEndPoint(0), double_0) || NlAUTBWE86b(curve_0.GetEndPoint(0), curve_1.GetEndPoint(1), double_0) || NlAUTBWE86b(curve_0.GetEndPoint(1), curve_1.GetEndPoint(0), double_0))
		{
			return true;
		}
		return NlAUTBWE86b(curve_0.GetEndPoint(1), curve_1.GetEndPoint(1), double_0);
	}

	private static bool JqMUTvLA1ZM(XYZ xyz_0, Curve curve_0, double double_0)
	{
		if (!NlAUTBWE86b(xyz_0, curve_0.GetEndPoint(0), double_0))
		{
			return NlAUTBWE86b(xyz_0, curve_0.GetEndPoint(1), double_0);
		}
		return true;
	}

	private static bool NlAUTBWE86b(XYZ xyz_0, XYZ xyz_1, double double_0)
	{
		return xyz_0.DistanceTo(xyz_1) <= double_0;
	}

	private static XYZ XRMUTGPxsbq(Document document_0, List<ElementId> list_0)
	{
		BoundingBoxXYZ boundingBoxXYZ = null;
		foreach (ElementId item in list_0)
		{
			BoundingBoxXYZ boundingBoxXYZ2 = document_0.GetElement(item).get_BoundingBox((View)null);
			if (boundingBoxXYZ2 != null)
			{
				if (boundingBoxXYZ != null)
				{
					boundingBoxXYZ.Min = new XYZ(Math.Min(boundingBoxXYZ.Min.X, boundingBoxXYZ2.Min.X), Math.Min(boundingBoxXYZ.Min.Y, boundingBoxXYZ2.Min.Y), Math.Min(boundingBoxXYZ.Min.Z, boundingBoxXYZ2.Min.Z));
					boundingBoxXYZ.Max = new XYZ(Math.Max(boundingBoxXYZ.Max.X, boundingBoxXYZ2.Max.X), Math.Max(boundingBoxXYZ.Max.Y, boundingBoxXYZ2.Max.Y), Math.Max(boundingBoxXYZ.Max.Z, boundingBoxXYZ2.Max.Z));
				}
				else
				{
					boundingBoxXYZ = new BoundingBoxXYZ
					{
						Min = boundingBoxXYZ2.Min,
						Max = boundingBoxXYZ2.Max
					};
				}
			}
		}
		if (boundingBoxXYZ != null)
		{
			return (boundingBoxXYZ.Min + boundingBoxXYZ.Max) * 0.5;
		}
		return XYZ.Zero;
	}

	private static XYZ TDKUTh3IZ0g(AxisDirection axisDirection_0)
	{
		return axisDirection_0 switch
		{
			AxisDirection.ZNegative => -XYZ.BasisZ, 
			AxisDirection.XPositive => XYZ.BasisX, 
			AxisDirection.XNegative => -XYZ.BasisX, 
			AxisDirection.YPositive => XYZ.BasisY, 
			AxisDirection.YNegative => -XYZ.BasisY, 
			AxisDirection.ZPositive => XYZ.BasisZ, 
			_ => throw new System.InvalidOperationException("Direction not specified."), 
		};
	}

	private static Curve? DS3UTwCYthZ(Element element_0, Reference reference_0 = null)
	{
		if (reference_0 != null && element_0 != null && element_0.GetGeometryObjectFromReference(reference_0) is Edge edge)
		{
			Curve curve = edge.AsCurve();
			XYZ globalPoint = reference_0.GlobalPoint;
			IntersectionResult intersectionResult = curve.Project(globalPoint);
			if ((intersectionResult == null || intersectionResult.Distance > 1.0) && element_0 is FamilyInstance familyInstance)
			{
				Transform totalTransform = familyInstance.GetTotalTransform();
				curve = curve.CreateTransformed(totalTransform);
			}
			return curve;
		}
		if (!(element_0 is CurveElement curveElement))
		{
			if (element_0.Location is LocationCurve locationCurve)
			{
				return locationCurve.Curve;
			}
			return null;
		}
		return curveElement.GeometryCurve;
	}

	internal static bool DkUKYLw3AocIqxocJPUA()
	{
		return LK53YMw3kyBT8hxLHomU == null;
	}
}
