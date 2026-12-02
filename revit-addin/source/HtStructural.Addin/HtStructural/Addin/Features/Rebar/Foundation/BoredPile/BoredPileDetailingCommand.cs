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

namespace HtStructural.Addin.Features.Rebar.Foundation.BoredPile;

[Transaction(TransactionMode.Manual)]
public sealed class BoredPileDetailingCommand : IExternalCommand
{
	private sealed class Gvf57LZpS3yllxYw0hro : ISelectionFilter
	{
		internal static object G7vhiNXkwXv3raMY0cia;

		public bool AllowElement(Element element_0)
		{
			return xX6UP4nM6iq(element_0);
		}

		public bool AllowReference(Reference reference_0, XYZ xyz_0)
		{
			return false;
		}

		internal static bool JMiiHAXkQrG2I8tLRKCm()
		{
			return G7vhiNXkwXv3raMY0cia == null;
		}
	}

	private static object h3okpbwP85fplE6GyDbu;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		UIApplication application = externalCommandData_0.Application;
		UIDocument activeUIDocument = application.ActiveUIDocument;
		Document KBDZp5nF0Vy = activeUIDocument.Document;
		try
		{
			if (!LicenseGuard.BjWnYDo19to(bool_1: true, bool_2: false, out var string_1))
			{
				TaskDialog.Show("License", string_1);
				return Result.Cancelled;
			}
			activeUIDocument.RefreshActiveView();
			List<Element> list = activeUIDocument.Selection.GetElementIds().Select(KBDZp5nF0Vy.GetElement).Where(xX6UP4nM6iq)
				.ToList();
			if (list.Count == 0)
			{
				try
				{
					SelectionPromptBanner.Show("CHỌN CỌC KHOAN NHỒI", "Chọn một hoặc nhiều cọc trong mô hình để dựng Canvas theo kích thước thực.", "Nhấn ESC để hủy");
					list = (from x in activeUIDocument.Selection.PickObjects(ObjectType.Element, new Gvf57LZpS3yllxYw0hro(), "Chọn cọc khoan nhồi cần bố trí thép")
						select KBDZp5nF0Vy.GetElement(x)).Where(xX6UP4nM6iq).ToList();
				}
				catch (Autodesk.Revit.Exceptions.OperationCanceledException)
				{
					return Result.Cancelled;
				}
				finally
				{
					SelectionPromptBanner.kgo9bEPQU1();
				}
			}
			if (list.Count != 0)
			{
				List<BoredPileDetailModel> list2 = new List<BoredPileDetailModel>();
				for (int num = 0; num < list.Count; num++)
				{
					list2.Add(EbeUPoFv9ih(KBDZp5nF0Vy, list[num], num + 1));
				}
				List<double> list3 = (from d in (from RebarBarType x in new FilteredElementCollector(KBDZp5nF0Vy).OfClass(typeof(RebarBarType))
						select Math.Round(UnitUtils.ConvertFromInternalUnits(x.BarNominalDiameter, UnitTypeId.Millimeters)) into d
						where !(d < 6.0) && d <= 50.0
						select d).Distinct()
					orderby d
					select d).ToList();
				if (list3.Count == 0)
				{
					list3 = new List<double>
					{
						10.0, 12.0, 14.0, 16.0, 18.0, 20.0, 22.0, 25.0, 28.0, 32.0,
						36.0, 40.0
					};
				}
				BoredPileDetailingWindow boredPileDetailingWindow = new BoredPileDetailingWindow(new BoredPileDetailingViewModel(list2, list3, KBDZp5nF0Vy));
				WindowOwnerHelper.SetRevitOwner(boredPileDetailingWindow, application);
				boredPileDetailingWindow.ShowDialog();
				return Result.Succeeded;
			}
			TaskDialog.Show("HT Structural", "Chưa chọn được cọc khoan nhồi hợp lệ.");
			return Result.Cancelled;
		}
		catch (Exception ex2)
		{
			string_0 = ex2.Message;
			return Result.Failed;
		}
	}

	private static bool xX6UP4nM6iq(Element element_0)
	{
		if (element_0?.Category == null)
		{
			return false;
		}
		long num = element_0.Category.Id.bqynAg4Pog4();
		if (num == -2001300L)
		{
			return true;
		}
		return num == -2000151L;
	}

	private static BoredPileDetailModel EbeUPoFv9ih(Document document_0, Element element_0, int int_0)
	{
		string text = element_0.get_Parameter(BuiltInParameter.DOOR_NUMBER)?.AsString();
		if (string.IsNullOrWhiteSpace(text))
		{
			text = $"CN-{int_0:00}";
		}
		(XYZ, double, double, double, double, double) tuple = BoredPileRebarCreator.lNpCghnDdr3(document_0, element_0);
		BoredPileDetailModel boredPileDetailModel = BoredPileConfigStorage.Load(text) ?? BoredPileDetailModel.CreateDefault(text);
		boredPileDetailModel.HostMark = text;
		boredPileDetailModel.HostElementId = element_0.Id.bqynAg4Pog4();
		if (!(tuple.Item4 < 300.0))
		{
			boredPileDetailModel.DiameterMm = tuple.Item4;
		}
		if (!(tuple.Item5 < 1000.0))
		{
			boredPileDetailModel.LengthMm = tuple.Item5;
		}
		if (!(tuple.Item6 <= 0.0))
		{
			boredPileDetailModel.CoverMm = tuple.Item6;
		}
		BoredPileMainBarLayer boredPileMainBarLayer = boredPileDetailModel.MainBarLayers.FirstOrDefault((BoredPileMainBarLayer x) => x.IsBase);
		if (boredPileMainBarLayer != null)
		{
			boredPileMainBarLayer.EndMm = boredPileDetailModel.LengthMm;
		}
		boredPileDetailModel.SectionStationMm = Math.Min(boredPileDetailModel.SectionStationMm, boredPileDetailModel.LengthMm);
		BoredPileCageCalculator.eAXC7y2ipSL(boredPileDetailModel);
		return boredPileDetailModel;
	}

	internal static bool dJewcKwP5G9kU4aHJeb9()
	{
		return h3okpbwP85fplE6GyDbu == null;
	}
}
