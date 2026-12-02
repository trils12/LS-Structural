using System;
using System.Collections.Generic;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[Transaction(TransactionMode.Manual)]
public class JoinAnalyticalPanelLinesCommand : IExternalCommand
{
	private class DlijnjBarH5SLFOL3CQJ : ISelectionFilter
	{
		internal static object Lid25pI6KcxgM38XfR9p;

		public bool AllowElement(Element element_0)
		{
			return element_0 is AnalyticalPanel;
		}

		public bool AllowReference(Reference reference_0, XYZ xyz_0)
		{
			return false;
		}

		internal static bool mf50g3I6EE71KmpIxcaK()
		{
			return Lid25pI6KcxgM38XfR9p == null;
		}
	}

	internal static object PQ3V9667Zjvjo9Zo5RvQ;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
		Document document = activeUIDocument.Document;
		try
		{
			IList<Reference> list = activeUIDocument.Selection.PickObjects(ObjectType.Element, new DlijnjBarH5SLFOL3CQJ(), "Chọn các Sàn Phân Tích để nối các đường bao (Join lines)");
			if (list == null || list.Count == 0)
			{
				return Result.Cancelled;
			}
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			using (Transaction transaction = new Transaction(document, "Join Lines (Simplify Analytical Panels)"))
			{
				transaction.Start();
				foreach (Reference item in list)
				{
					if (!(document.GetElement(item) is AnalyticalPanel analyticalPanel))
					{
						continue;
					}
					CurveLoop outerContour = analyticalPanel.GetOuterContour();
					if (outerContour == null)
					{
						num3++;
						continue;
					}
					List<XYZ> list2 = new List<XYZ>();
					foreach (Curve item2 in outerContour)
					{
						list2.Add(item2.GetEndPoint(0));
					}
					if (list2.Count >= 3)
					{
						List<XYZ> list3 = new List<XYZ>();
						int count = list2.Count;
						for (int i = 0; i < count; i++)
						{
							XYZ xYZ = list2[(i - 1 + count) % count];
							XYZ xYZ2 = list2[i];
							XYZ xYZ3 = list2[(i + 1) % count];
							XYZ xYZ4 = (xYZ2 - xYZ).Normalize();
							XYZ source = (xYZ3 - xYZ2).Normalize();
							if (!(Math.Abs(xYZ4.DotProduct(source)) >= 0.999))
							{
								list3.Add(xYZ2);
							}
						}
						if (list3.Count < 3)
						{
							num3++;
						}
						else if (list3.Count != list2.Count)
						{
							CurveLoop curveLoop = new CurveLoop();
							for (int j = 0; j < list3.Count; j++)
							{
								XYZ endpoint = list3[j];
								XYZ endpoint2 = list3[(j + 1) % list3.Count];
								curveLoop.Append(Line.CreateBound(endpoint, endpoint2));
							}
							try
							{
								analyticalPanel.SetOuterContour(curveLoop);
								num++;
							}
							catch
							{
								num3++;
							}
						}
						else
						{
							num2++;
						}
					}
					else
					{
						num3++;
					}
				}
				transaction.Commit();
			}
			TaskDialog.Show("Thành công", $"Đã gộp đường bao xong.\n- Gộp thành công: {num} sàn\n- Đã tối ưu từ trước: {num2} sàn\n- Lỗi không xử lý được: {num3} sàn");
			return Result.Succeeded;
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

	internal static bool YXC1fH67PwAdGeygXQih()
	{
		return PQ3V9667Zjvjo9Zo5RvQ == null;
	}
}
