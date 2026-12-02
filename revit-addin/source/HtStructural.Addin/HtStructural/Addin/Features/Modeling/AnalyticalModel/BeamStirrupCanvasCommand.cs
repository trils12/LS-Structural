using System;
using System.Collections.Generic;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Rebar.Beam.Stirrup;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Rebar.Utility;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

using Parameter = Autodesk.Revit.DB.Parameter;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "BeamStirrupCanvas", Text = "Vẽ Đai Dầm Móng", Tooltip = "Bố trí thép đai dầm/móng vớ giao diện vẽ Canvas", Panel = "Rebar", Order = 12)]
public class BeamStirrupCanvasCommand : IExternalCommand
{
	private class WQSCQlZdbs6m2ckwabCM : ISelectionFilter
	{
		internal static object dni9KkX4YSumCdATpp41;

		public bool AllowElement(Element element_0)
		{
			if (element_0.Category == null)
			{
				return false;
			}
			return element_0.Category.Id.bqynAg4Pog4() == -2001320;
		}

		public bool AllowReference(Reference reference_0, XYZ xyz_0)
		{
			return false;
		}

		internal static bool ow8wbAX4dY8f7vjtF4N1()
		{
			return dni9KkX4YSumCdATpp41 == null;
		}
	}

	private static object ohX6YcwPLf96AqaH3CDW;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (!LicenseGuard.tOJnY6IkaNh())
		{
			return Result.Cancelled;
		}
		UIApplication application = externalCommandData_0.Application;
		UIDocument activeUIDocument = application.ActiveUIDocument;
		Document document = activeUIDocument.Document;
		try
		{
			Reference reference;
			try
			{
				reference = activeUIDocument.Selection.PickObject(ObjectType.Element, new WQSCQlZdbs6m2ckwabCM(), "Bước 1: Chọn Dầm chủ thể (Host)");
			}
			catch (Autodesk.Revit.Exceptions.OperationCanceledException)
			{
				return Result.Cancelled;
			}
			Element element = document.GetElement(reference);
			if (element == null || !(element is FamilyInstance))
			{
				return Result.Failed;
			}
			FamilyInstance familyInstance = element as FamilyInstance;
			List<BeamStirrupSpan> list;
			double double_;
			double double_2;
			double double_3;
			object obj;
			if (element.Location is LocationCurve { Curve: var curve })
			{
				list = new List<BeamStirrupSpan>();
				List<XYZ> list2 = new List<XYZ>();
				if (activeUIDocument.ActiveView.SketchPlane == null)
				{
					using Transaction transaction = new Transaction(document, "Set Work Plane");
					transaction.Start();
					Plane plane = Plane.CreateByNormalAndOrigin(activeUIDocument.ActiveView.ViewDirection, activeUIDocument.ActiveView.Origin);
					activeUIDocument.ActiveView.SketchPlane = SketchPlane.Create(document, plane);
					transaction.Commit();
				}
				while (true)
				{
					try
					{
						XYZ xyz_ = activeUIDocument.Selection.PickPoint($"Pick điểm thứ {list2.Count + 1} (ESC để dừng)");
						XYZ item = uWxUZpeaiH5(xyz_, curve);
						list2.Add(item);
					}
					catch (Autodesk.Revit.Exceptions.OperationCanceledException)
					{
						break;
					}
				}
				if (list2.Count >= 2)
				{
					list = J8SUZdm4BPO(list2);
					if (list.Count != 0)
					{
						double_ = 0.0;
						double_2 = 0.0;
						double_3 = 25.0;
						if (document.GetElement(familyInstance.GetTypeId()) is ElementType elementType)
						{
							Parameter parameter = elementType.LookupParameter("b") ?? elementType.LookupParameter("Width");
							Parameter parameter2 = elementType.LookupParameter("h") ?? elementType.LookupParameter("Height");
							if (parameter != null)
							{
								double_ = parameter.AsDouble().swCnd3aqcXu();
							}
							if (parameter2 != null)
							{
								double_2 = parameter2.AsDouble().swCnd3aqcXu();
							}
						}
						_ = ((Element)familyInstance).get_Parameter(BuiltInParameter.CLEAR_COVER_OTHER)?.HasValue;
						Parameter parameter3 = ((Element)familyInstance).get_Parameter(BuiltInParameter.DOOR_NUMBER);
						if (parameter3 != null)
						{
							obj = parameter3.AsString();
							if (obj != null)
							{
								goto IL_00b9;
							}
						}
						else
						{
							obj = null;
						}
						obj = "Unmarked";
						goto IL_00b9;
					}
					TaskDialog.Show(Strings.Common_Dialog_Error, "Không tạo được nhịp nào hợp lệ.");
					return Result.Cancelled;
				}
				return Result.Cancelled;
			}
			TaskDialog.Show(Strings.Common_Dialog_Error, Strings.Common_Msg_BeamNoValidPath);
			return Result.Failed;
			IL_00b9:
			string string_1 = (string)obj;
			StirrupCanvasViewModel dataContext = new StirrupCanvasViewModel(document, familyInstance, list, double_, double_2, double_3, string_1);
			BeamStirrupCanvasWindow beamStirrupCanvasWindow2 = new BeamStirrupCanvasWindow
			{
				DataContext = dataContext
			};
			WindowOwnerHelper.SetRevitOwner(beamStirrupCanvasWindow2, application);
			beamStirrupCanvasWindow2.ShowDialog();
			return Result.Succeeded;
		}
		catch (Exception ex3)
		{
			string_0 = ex3.Message;
			return Result.Failed;
		}
	}

	private List<BeamStirrupSpan> J8SUZdm4BPO(List<XYZ> list_0)
	{
		List<BeamStirrupSpan> list = new List<BeamStirrupSpan>();
		for (int i = 0; i < list_0.Count - 1 && i + 1 < list_0.Count; i += 2)
		{
			XYZ xYZ = list_0[i];
			XYZ xYZ2 = list_0[i + 1];
			double num = xYZ.DistanceTo(xYZ2);
			if (num >= 0.01)
			{
				list.Add(new BeamStirrupSpan
				{
					Index = list.Count + 1,
					Length = num.swCnd3aqcXu(),
					StartPoint = xYZ,
					EndPoint = xYZ2,
					SpacingSupport = 100.0,
					SpacingCenter = 200.0,
					SpacingUniform = 150.0
				});
			}
		}
		return list;
	}

	private XYZ uWxUZpeaiH5(XYZ xyz_0, Curve curve_0)
	{
		IntersectionResult intersectionResult = curve_0.Project(xyz_0);
		if (intersectionResult != null)
		{
			return intersectionResult.XYZPoint;
		}
		return xyz_0;
	}

	internal static bool kRZxtXwPCwjgYSdYqrhM()
	{
		return ohX6YcwPLf96AqaH3CDW == null;
	}
}
