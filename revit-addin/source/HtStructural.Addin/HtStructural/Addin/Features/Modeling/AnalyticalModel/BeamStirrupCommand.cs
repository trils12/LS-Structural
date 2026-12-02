using System;
using System.Collections.Generic;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Utility;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Rebar.Beam.Stirrup;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

using Parameter = Autodesk.Revit.DB.Parameter;
using Rebar = Autodesk.Revit.DB.Structure.Rebar;

[RibbonCommandAttribute(Name = "BeamStirrup", Text = "Hiệu chỉnh Đai Dầm", Tooltip = "Hiệu chỉnh thép đai dầm theo mẫu thép có sẵn", Panel = "Rebar", Order = 10)]
[Transaction(TransactionMode.Manual)]
public class BeamStirrupCommand : IExternalCommand
{
	private class A8mqXeZdvfSpcMa3Ag8y : ISelectionFilter
	{
		internal static object MyepMLX4tXbEpWY3RlDG;

		public bool AllowElement(Element element_0)
		{
			return element_0 is Rebar;
		}

		public bool AllowReference(Reference reference_0, XYZ xyz_0)
		{
			return false;
		}

		internal static bool rIhcSdX4zVDx55NTfQdq()
		{
			return MyepMLX4tXbEpWY3RlDG == null;
		}
	}

	private class Cc1wseZdBXA5lrElVa4k : ISelectionFilter
	{
		private static object dRX3QUXonQ5vp0P3X4Ni;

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

		internal static bool Qpn37JXos73Z1wTARuyd()
		{
			return dRX3QUXonQ5vp0P3X4Ni == null;
		}
	}

	private static object UxRVbJwPe7NLm151qsxg;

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
				reference = activeUIDocument.Selection.PickObject(ObjectType.Element, new Cc1wseZdBXA5lrElVa4k(), "Bước 1: Chọn Dầm chủ thể (Host)");
			}
			catch (Autodesk.Revit.Exceptions.OperationCanceledException)
			{
				return Result.Cancelled;
			}
			Element element = document.GetElement(reference);
			if (element == null)
			{
				return Result.Failed;
			}
			IList<Reference> list;
			try
			{
				list = activeUIDocument.Selection.PickObjects(ObjectType.Element, new A8mqXeZdvfSpcMa3Ag8y(), "Bước 2: Quét chọn các thanh thép đai mẫu (có thể chọn nhiều)");
			}
			catch (Autodesk.Revit.Exceptions.OperationCanceledException)
			{
				return Result.Cancelled;
			}
			List<Rebar> list2 = new List<Rebar>();
			foreach (Reference item2 in list)
			{
				if (document.GetElement(item2) is Rebar rebar)
				{
					list2.Add(rebar);
					_ = rebar.GetHostId() != element.Id;
				}
			}
			if (list2.Count != 0)
			{
				if (!(element.Location is LocationCurve { Curve: var curve }))
				{
					TaskDialog.Show(Strings.Common_Dialog_Error, Strings.Common_Msg_BeamNoValidPath);
					return Result.Failed;
				}
				List<BeamStirrupSpan> list3 = new List<BeamStirrupSpan>();
				bool flag = BeamStirrupSchemaStorage.aYUsLlaOoOw(element);
				bool flag2 = false;
				if (flag)
				{
					TaskDialog taskDialog = new TaskDialog("HT Structural");
					taskDialog.MainInstruction = "Dầm đã có dữ liệu thép đai.";
					taskDialog.MainContent = "Bạn muốn Cập nhật theo dữ liệu cũ hay Tạo mới?";
					taskDialog.CommonButtons = TaskDialogCommonButtons.Close;
					taskDialog.AddCommandLink(TaskDialogCommandLinkId.CommandLink1, "Cập nhật (Update)", "Sử dụng lại vị trí các nhịp cũ");
					taskDialog.AddCommandLink(TaskDialogCommandLinkId.CommandLink2, "Tạo mới (Create New)", "Pick lại điểm chia nhịp mới");
					taskDialog.DefaultButton = TaskDialogResult.CommandLink1;
					TaskDialogResult taskDialogResult = taskDialog.Show();
					if (taskDialogResult != TaskDialogResult.CommandLink1)
					{
						if (taskDialogResult != TaskDialogResult.CommandLink2)
						{
							return Result.Cancelled;
						}
						list3 = new List<BeamStirrupSpan>();
						flag2 = false;
					}
					else
					{
						list3 = BeamStirrupSchemaStorage.wuhsLe2uOKv(element);
						flag2 = true;
					}
				}
				while (true)
				{
					if (!flag2 || list3 == null || list3.Count == 0)
					{
						list3 = new List<BeamStirrupSpan>();
						List<XYZ> list4 = new List<XYZ>();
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
								XYZ xyz_ = activeUIDocument.Selection.PickPoint($"Pick điểm thứ {list4.Count + 1} (ESC để dừng)");
								XYZ item = FqaUPVdmoZU(xyz_, curve);
								list4.Add(item);
							}
							catch (Autodesk.Revit.Exceptions.OperationCanceledException)
							{
								break;
							}
						}
						if (list4.Count < 2)
						{
							return Result.Cancelled;
						}
						for (int i = 0; i < list4.Count - 1 && i + 1 < list4.Count; i += 2)
						{
							XYZ xYZ = list4[i];
							XYZ xYZ2 = list4[i + 1];
							double num = xYZ.DistanceTo(xYZ2);
							if (!(num < 0.01))
							{
								list3.Add(new BeamStirrupSpan
								{
									Index = list3.Count + 1,
									Length = num.swCnd3aqcXu(),
									StartPoint = xYZ,
									EndPoint = xYZ2,
									SpacingSupport = 100.0,
									SpacingCenter = 200.0,
									SpacingUniform = 150.0
								});
							}
						}
					}
					if (list3.Count == 0)
					{
						TaskDialog.Show(Strings.Common_Dialog_Error, "Không tạo được nhịp nào hợp lệ. Vui lòng thử lại.");
						return Result.Cancelled;
					}
					string text = "Default";
					Parameter parameter = element.get_Parameter(BuiltInParameter.DOOR_NUMBER);
					if (parameter != null && parameter.HasValue)
					{
						text = parameter.AsString();
					}
					if (string.IsNullOrEmpty(text))
					{
						text = "Unitialized";
					}
					BeamStirrupViewModel beamStirrupViewModel2 = new BeamStirrupViewModel(document, list2, element as FamilyInstance, list3, text);
					BeamStirrupWindow beamStirrupWindow = new BeamStirrupWindow
					{
						DataContext = beamStirrupViewModel2
					};
					WindowOwnerHelper.SetRevitOwner(beamStirrupWindow, application);
					beamStirrupWindow.ShowDialog();
					if (!beamStirrupViewModel2.ShouldRePick)
					{
						break;
					}
					flag2 = false;
					list3 = null;
				}
				return Result.Succeeded;
			}
			return Result.Failed;
		}
		catch (Exception ex4)
		{
			string_0 = ex4.Message;
			return Result.Failed;
		}
	}

	private XYZ FqaUPVdmoZU(XYZ xyz_0, Curve curve_0)
	{
		if (curve_0 is Line line)
		{
			XYZ endPoint = line.GetEndPoint(0);
			XYZ xYZ = (line.GetEndPoint(1) - endPoint).Normalize();
			double num = (xyz_0 - endPoint).DotProduct(xYZ);
			return endPoint + xYZ * num;
		}
		IntersectionResult intersectionResult = curve_0.Project(xyz_0);
		if (intersectionResult == null)
		{
			return xyz_0;
		}
		return intersectionResult.XYZPoint;
	}

	internal static bool Kgq8pRwPlfMU8VEgQePm()
	{
		return UxRVbJwPe7NLm151qsxg == null;
	}
}
