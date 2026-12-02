using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Slab.RampSlabDetailing;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Setup.Management;

using Parameter = Autodesk.Revit.DB.Parameter;
using Rebar = Autodesk.Revit.DB.Structure.Rebar;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "RampSlabDetailing", Text = "Thép Sàn Ram Dốc", Tooltip = "Bố trí thép cho sàn nghiêng / ram dốc đa phân đoạn", Panel = "Rebar", Order = 17)]
public class RampSlabDetailingCommand : IExternalCommand
{
	private static object NjOJa8wPqnUg7UHeoTyZ;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		UIApplication application = externalCommandData_0.Application;
		UIDocument activeUIDocument = application.ActiveUIDocument;
		Document document = activeUIDocument.Document;
		try
		{
			if (!LicenseGuard.BjWnYDo19to(bool_1: true, bool_2: false, out var string_1))
			{
				LicenseWarningWindow licenseWarningWindow = new LicenseWarningWindow(string_1);
				WindowOwnerHelper.SetRevitOwner(licenseWarningWindow, application);
				licenseWarningWindow.ShowDialog();
				if (licenseWarningWindow.OpenLicenseManagerRequested)
				{
					new LicenseManagerCommand().Execute(externalCommandData_0, ref string_0, elementSet_0);
				}
				return Result.Cancelled;
			}
			activeUIDocument.RefreshActiveView();
			Reference reference;
			try
			{
				SelectionPromptBanner.Show("CHỌN SÀN RAM DỐC", "Click chọn sàn ram dốc cần vẽ thép");
				reference = activeUIDocument.Selection.PickObject(ObjectType.Element, new RampSlabSelectionFilter(), "Chọn Sàn Ram Dốc cần vẽ thép");
			}
			catch (Autodesk.Revit.Exceptions.OperationCanceledException)
			{
				return Result.Cancelled;
			}
			finally
			{
				SelectionPromptBanner.kgo9bEPQU1();
			}
			if (reference != null)
			{
				Element element = document.GetElement(reference);
				RampSlabDetailingModel rampSlabDetailingModel2 = new RampSlabDetailingModel();
				RampSlabInfo rampSlabInfo = VUcURTlpv6m(document, element);
				if (rampSlabInfo == null)
				{
					TaskDialog.Show("HT Structural", "Phần tử được chọn không hợp lệ hoặc không trích xuất được hình học.");
					return Result.Failed;
				}
				rampSlabDetailingModel2.SelectedSlabs.Add(rampSlabInfo);
				rampSlabDetailingModel2.CurrentSlab = rampSlabInfo;
				RampSlabDetailingViewModel ysmdEeH4oC1CUZlewOb3 = new RampSlabDetailingViewModel(activeUIDocument, rampSlabDetailingModel2);
				while (true)
				{
					RampSlabDetailingWindow rampSlabDetailingWindow2 = new RampSlabDetailingWindow
					{
						DataContext = ysmdEeH4oC1CUZlewOb3
					};
					WindowOwnerHelper.SetRevitOwner(rampSlabDetailingWindow2, application);
					rampSlabDetailingWindow2.ShowDialog();
					if (!ysmdEeH4oC1CUZlewOb3.ShouldPickFromSection)
					{
						break;
					}
					ysmdEeH4oC1CUZlewOb3.ShouldPickFromSection = false;
					try
					{
						View activeView = activeUIDocument.ActiveView;
						if (activeView.ViewType == ViewType.Section || activeView.ViewType == ViewType.Elevation || activeView.ViewType == ViewType.Detail)
						{
							using (Transaction transaction = new Transaction(document, "HT - Dat mat phang lam viec"))
							{
								transaction.Start();
								Plane plane = Plane.CreateByNormalAndOrigin(activeView.ViewDirection, activeView.Origin);
								SketchPlane sketchPlane = SketchPlane.Create(document, plane);
								activeView.SketchPlane = sketchPlane;
								transaction.Commit();
							}
							SelectionPromptBanner.Show("CHỌN ĐOẠN SÀN RAM DỐC", "Click 2 điểm xác định đoạn sàn trên mặt cắt");
							XYZ xyz_ = activeUIDocument.Selection.PickPoint("Chọn điểm bắt đầu của đoạn sàn trên mặt cắt");
							XYZ xyz_2 = activeUIDocument.Selection.PickPoint("Chọn điểm kết thúc của đoạn sàn trên mặt cắt");
							SelectionPromptBanner.kgo9bEPQU1();
							ysmdEeH4oC1CUZlewOb3.JdGHoUQnhd6(xyz_, xyz_2, activeView);
						}
						else
						{
							TaskDialog.Show("HT Structural", "Vui lòng mở một View Mặt cắt (Section) hoặc Mặt đứng (Elevation) trước khi lấy điểm.");
						}
					}
					catch (Autodesk.Revit.Exceptions.OperationCanceledException)
					{
					}
					catch (Exception ex3)
					{
						TaskDialog.Show("HT Error", Strings.Common_Msg_ErrorSelectPoint + ex3.Message);
					}
					finally
					{
						SelectionPromptBanner.kgo9bEPQU1();
					}
				}
				if (ysmdEeH4oC1CUZlewOb3.ShouldCreateRebar)
				{
					bNGURcVTYZm(document, element, rampSlabDetailingModel2, ysmdEeH4oC1CUZlewOb3);
				}
				return Result.Succeeded;
			}
			return Result.Cancelled;
		}
		catch (Exception ex4)
		{
			TaskDialog.Show("HT Error", Strings.Common_Msg_ErrorPrefix + ": " + ex4.Message);
			return Result.Failed;
		}
	}

	private void bNGURcVTYZm(Document document_0, Element element_0, RampSlabDetailingModel rampSlabDetailingModel_0, RampSlabDetailingViewModel rampSlabDetailingViewModel_0)
	{
		try
		{
			if (!RebarHostData.IsValidHost(element_0))
			{
				TaskDialog.Show("HT Structural", "Cấu kiện đã chọn không hỗ trợ đặt cốt thép.");
				return;
			}
			RampSlabRebarCreator rampSlabRebarCreator2 = new RampSlabRebarCreator(document_0);
			using Transaction transaction = new Transaction(document_0, "HT Structural - Tạo Thép Ram Dốc");
			transaction.Start();
			List<Rebar> list = rampSlabRebarCreator2.GiSiYX1nbq5(element_0, rampSlabDetailingModel_0, rampSlabDetailingViewModel_0.GeometryInfo, rampSlabDetailingViewModel_0.Profile3DPoints);
			transaction.Commit();
			if (list.Count > 0)
			{
				TaskDialog.Show("HT Structural", $"Đã tạo thành công {list.Count} thanh cốt thép cho Sàn Ram Dốc!");
			}
			else
			{
				TaskDialog.Show("HT Structural", "Không tạo được cốt thép. Vui lòng kiểm tra lại hình học và đường kính thép.");
			}
		}
		catch (Exception ex)
		{
			TaskDialog.Show("HT Structural", "Lỗi tạo cốt thép: " + ex.Message);
		}
	}

	private RampSlabInfo VUcURTlpv6m(Document document_0, Element element_0)
	{
		RampSlabInfo rampSlabInfo = new RampSlabInfo
		{
			SlabElement = element_0
		};
		Parameter parameter = element_0.get_Parameter(BuiltInParameter.DOOR_NUMBER);
		object obj;
		if (parameter != null)
		{
			obj = parameter.AsString();
			if (obj != null)
			{
				goto IL_0031;
			}
		}
		else
		{
			obj = null;
		}
		obj = "RS1";
		goto IL_0031;
		IL_0031:
		rampSlabInfo.Mark = (string)obj;
		RampSlabInfo rampSlabInfo2 = rampSlabInfo;
		Element element = document_0.GetElement(element_0.GetTypeId());
		if (element != null)
		{
			Parameter parameter2 = element.get_Parameter(BuiltInParameter.FLOOR_ATTR_DEFAULT_THICKNESS_PARAM);
			if (parameter2 != null && parameter2.HasValue)
			{
				rampSlabInfo2.Thickness = parameter2.AsDouble().swCnd3aqcXu();
			}
		}
		RampSlabGeometryInfo rampSlabGeometryInfo = new RampSlabGeometryAnalyzer(document_0).CVhiY3Mv1KR(element_0);
		if (rampSlabGeometryInfo.Profile3DPoints != null && rampSlabGeometryInfo.Profile3DPoints.Count >= 2)
		{
			List<XYZ> profile3DPoints = rampSlabGeometryInfo.Profile3DPoints;
			int num = profile3DPoints.Count - 1;
			rampSlabInfo2.Segments.Clear();
			double num2 = 0.0;
			for (int i = 0; i < num; i++)
			{
				double num3 = profile3DPoints[i].DistanceTo(profile3DPoints[i + 1]).swCnd3aqcXu();
				num2 += num3;
				XYZ xYZ = (profile3DPoints[i + 1] - profile3DPoints[i]).Normalize();
				double num4 = Math.Asin(Math.Min(1.0, Math.Abs(xYZ.Z))) * (180.0 / Math.PI);
				bool flag = num4 < 1.0;
				string name = num switch
				{
					1 => "Đoạn Dốc", 
					2 => (i != 0) ? (flag ? "Vế Bằng Dưới" : "Đoạn Dốc") : (flag ? "Vế Bằng Trên" : "Đoạn Dốc"), 
					_ => (i == 0) ? "Vế Bằng Trên" : ((i != num - 1) ? "Đoạn Dốc" : "Vế Bằng Dưới"), 
				};
				rampSlabInfo2.Segments.Add(new RampSlabSegment
				{
					Index = i + 1,
					Name = name,
					Length = num3,
					SlopeDegree = num4,
					Thickness = rampSlabInfo2.Thickness,
					IsLanding = flag
				});
			}
			rampSlabInfo2.Length = num2;
			rampSlabInfo2.SlopeAngle = rampSlabInfo2.Segments.FirstOrDefault((RampSlabSegment s) => !s.IsLanding)?.SlopeDegree ?? 7.1;
			rampSlabInfo2.Width = ((rampSlabGeometryInfo.Width <= 0.5) ? 3000.0 : rampSlabGeometryInfo.Width.swCnd3aqcXu());
		}
		return rampSlabInfo2;
	}

	internal static bool SLTkWkwPgHB3BwYSOH9D()
	{
		return NjOJa8wPqnUg7UHeoTyZ == null;
	}
}
