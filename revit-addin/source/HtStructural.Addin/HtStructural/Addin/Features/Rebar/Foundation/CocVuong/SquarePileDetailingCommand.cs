using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Rebar.Foundation.CocVuong;

[Transaction(TransactionMode.Manual)]
public sealed class SquarePileDetailingCommand : IExternalCommand
{
	private sealed class E1N9x3ZklevZe98bubct : ISelectionFilter
	{
		private static object RgVu79Xg2UffWhDiOvvL;

		public bool AllowElement(Element element_0)
		{
			return uNZUcJdLXak(element_0);
		}

		public bool AllowReference(Reference reference_0, XYZ xyz_0)
		{
			return false;
		}

		internal static bool GDbPOcXgfkxefVS3DkZp()
		{
			return RgVu79Xg2UffWhDiOvvL == null;
		}
	}

	internal static object s64n0TwT8JZd7QpjoAkS;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		UIApplication application = externalCommandData_0.Application;
		UIDocument activeUIDocument = application.ActiveUIDocument;
		Document UTiZkxNq4MF = activeUIDocument.Document;
		try
		{
			if (LicenseGuard.BjWnYDo19to(bool_1: true, bool_2: false, out var string_1))
			{
				activeUIDocument.RefreshActiveView();
				List<Element> list = activeUIDocument.Selection.GetElementIds().Select(UTiZkxNq4MF.GetElement).Where(uNZUcJdLXak)
					.ToList();
				if (list.Count == 0)
				{
					try
					{
						SelectionPromptBanner.Show("CHỌN CỌC VUÔNG", "Chọn một hoặc nhiều cọc vuông trong mô hình để nhận diện kích thước thực.", "Nhấn ESC để hủy hoặc mở chế độ thiết kế độc lập");
						list = (from x in activeUIDocument.Selection.PickObjects(ObjectType.Element, new E1N9x3ZklevZe98bubct(), "Chọn cọc vuông cần bố trí thép")
							select UTiZkxNq4MF.GetElement(x)).Where(uNZUcJdLXak).ToList();
					}
					catch (Autodesk.Revit.Exceptions.OperationCanceledException)
					{
					}
					finally
					{
						SelectionPromptBanner.kgo9bEPQU1();
					}
				}
				List<SquarePileDetailModel> list2 = new List<SquarePileDetailModel>();
				if (list.Count <= 0)
				{
					list2.Add(SquarePileDetailModel.CreateDefault());
				}
				else
				{
					for (int num = 0; num < list.Count; num++)
					{
						list2.Add(bSBUcDSr6ej(UTiZkxNq4MF, list[num], num + 1));
					}
				}
				List<double> list3 = (from d in (from RebarBarType x in new FilteredElementCollector(UTiZkxNq4MF).OfClass(typeof(RebarBarType))
						select Math.Round(UnitUtils.ConvertFromInternalUnits(x.BarNominalDiameter, UnitTypeId.Millimeters)) into d
						where !(d < 6.0) && d <= 50.0
						select d).Distinct()
					orderby d
					select d).ToList();
				if (list3.Count == 0)
				{
					list3 = new List<double>
					{
						6.0, 8.0, 10.0, 12.0, 14.0, 16.0, 18.0, 20.0, 22.0, 25.0,
						28.0, 32.0, 36.0, 40.0
					};
				}
				SquarePileDetailingWindow squarePileDetailingWindow2 = new SquarePileDetailingWindow(new SquarePileDetailingViewModel(list2, list3, UTiZkxNq4MF));
				WindowOwnerHelper.SetRevitOwner(squarePileDetailingWindow2, application);
				squarePileDetailingWindow2.ShowDialog();
				return Result.Succeeded;
			}
			TaskDialog.Show("License", string_1);
			return Result.Cancelled;
		}
		catch (Exception ex2)
		{
			string_0 = ex2.Message;
			return Result.Failed;
		}
	}

	private static bool uNZUcJdLXak(Element element_0)
	{
		if (element_0?.Category == null)
		{
			return false;
		}
		long num = element_0.Category.Id.bqynAg4Pog4();
		if (num != -2001300L)
		{
			return num == -2000151L;
		}
		return true;
	}

	private static SquarePileDetailModel bSBUcDSr6ej(object object_1, Element element_0, int int_0)
	{
		string text = element_0.get_Parameter(BuiltInParameter.DOOR_NUMBER)?.AsString();
		if (string.IsNullOrWhiteSpace(text))
		{
			text = $"CV-{int_0:00}";
		}
		(XYZ, XYZ, XYZ, double, double, double, double, double, double, double, bool) tuple = SquarePileRebarHelper.igZigrEqmWN(object_1, element_0);
		SquarePileSegmentKind segmentKind = (tuple.Item11 ? SquarePileSegmentKind.TipP2 : SquarePileSegmentKind.BodyP1);
		SquarePileDetailModel squarePileDetailModel = SquarePileConfigStorage.Load(text) ?? SquarePileDetailModel.CreateDefault(text, segmentKind);
		squarePileDetailModel.HostMark = text;
		squarePileDetailModel.HostElementId = element_0.Id.bqynAg4Pog4();
		if (!(tuple.Item6 < 100.0))
		{
			squarePileDetailModel.WidthMm = tuple.Item6;
		}
		if (!(tuple.Item7 < 100.0))
		{
			squarePileDetailModel.HeightMm = tuple.Item7;
		}
		if (!(tuple.Item8 < 1000.0))
		{
			squarePileDetailModel.LengthMm = tuple.Item8;
		}
		if (!(tuple.Item9 < 10.0))
		{
			squarePileDetailModel.CoverMm = tuple.Item9;
		}
		if (!(tuple.Item10 < 100.0))
		{
			squarePileDetailModel.TipLengthMm = tuple.Item10;
		}
		squarePileDetailModel.SegmentKind = (tuple.Item11 ? SquarePileSegmentKind.TipP2 : SquarePileSegmentKind.BodyP1);
		SquarePileValidator.nP0iOEroWtH(squarePileDetailModel);
		return squarePileDetailModel;
	}

	internal static bool QyhmqqwT5X9Ml9dat3LD()
	{
		return s64n0TwT8JZd7QpjoAkS == null;
	}
}
