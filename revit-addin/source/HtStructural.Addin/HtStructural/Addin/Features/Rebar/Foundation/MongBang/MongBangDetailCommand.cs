using System;
using System.Collections.Generic;
using System.Windows;
using HtStructural.Addin.Features.Rebar.Beam.DamGayKhuc2D.Models;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Modeling.SteelConnection;
using HtStructural.Addin.Features.Setup.Management;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;

namespace HtStructural.Addin.Features.Rebar.Foundation.MongBang;

[Transaction(TransactionMode.Manual)]
public class MongBangDetailCommand : IExternalCommand
{
	private static object QDOUP7swtKc;

	private static object rFdZdlwPrOLXvCKONAuZ;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (LicenseGuard.BjWnYDo19to(bool_1: true, bool_2: false, out var string_1))
		{
			try
			{
				if (QDOUP7swtKc != null)
				{
					try
					{
						if (((FrameworkElement)QDOUP7swtKc).IsLoaded)
						{
							if (((Window)QDOUP7swtKc).WindowState == WindowState.Minimized)
							{
								((Window)QDOUP7swtKc).WindowState = WindowState.Normal;
							}
							((Window)QDOUP7swtKc).Show();
							((Window)QDOUP7swtKc).Activate();
							return Result.Succeeded;
						}
					}
					catch
					{
						QDOUP7swtKc = null;
					}
				}
				UIApplication application = externalCommandData_0.Application;
				UIDocument uIDocument = application?.ActiveUIDocument;
				Document document = uIDocument?.Document;
				if (document != null)
				{
					List<ElementId> list = new List<ElementId>();
					ICollection<ElementId> collection = uIDocument.Selection?.GetElementIds();
					if (collection != null && collection.Count > 0)
					{
						foreach (ElementId item in collection)
						{
							if (!(item == null) && !(item == ElementId.InvalidElementId))
							{
								Element element = document.GetElement(item);
								if (element != null && element.IsValidObject && (MongBangRevitHelper.fpAiHeu2pfN(document, element) || MongBangRevitHelper.pFriHlEbXYT(document, element)))
								{
									list.Add(item);
								}
							}
						}
					}
					MongBangExternalHandler mongBangExternalHandler2 = new MongBangExternalHandler();
					ExternalEvent externalEvent_ = ExternalEvent.Create(mongBangExternalHandler2);
					MongBangDetailViewModel mongBangDetailViewModel = new MongBangDetailViewModel(externalCommandData_0, mongBangExternalHandler2, externalEvent_);
					List<MongBangLevelItem> list_ = MongBangRevitHelper.anWiHHIuoru(document);
					MongBangPlanData ypw9JtisasCmlbkXtc8V_ = ((list.Count > 0) ? MongBangRevitHelper.NHSiHMZlOgG(document, list) : new MongBangPlanData());
					List<TitleBlockOption> list_2 = PolylineBeam2DExternalHandler.s8IeTrxlEmC(document);
					List<MongBangViewTemplateOption> list_3 = MongBangExternalHandler.eIfiVxkiBUG(document);
					mongBangDetailViewModel.ed9CAsxYLvQ(list_, ypw9JtisasCmlbkXtc8V_, list_2, list_3);
					Mongbangdetailwindow qVgZpI6Z9P9 = new Mongbangdetailwindow(mongBangDetailViewModel);
					mongBangExternalHandler2.ParentWindow = qVgZpI6Z9P9;
					WindowOwnerHelper.SetRevitOwner(qVgZpI6Z9P9, application);
					qVgZpI6Z9P9.Closed += (object? sender, EventArgs e) =>
					{
						if (QDOUP7swtKc == qVgZpI6Z9P9)
						{
							QDOUP7swtKc = null;
						}
					};
					QDOUP7swtKc = qVgZpI6Z9P9;
					qVgZpI6Z9P9.Show();
					return Result.Succeeded;
				}
				string_0 = "Vui long mo mot du an Revit truoc khi chay lenh.";
				return Result.Failed;
			}
			catch (Exception ex)
			{
				try
				{
					LogHelper.Log("Loi MongBangDetailCommand: " + ex);
				}
				catch
				{
				}
				string_0 = ex.Message;
				return Result.Failed;
			}
		}
		LicenseWarningWindow licenseWarningWindow = new LicenseWarningWindow(string_1);
		WindowOwnerHelper.SetRevitOwner(licenseWarningWindow, externalCommandData_0.Application);
		licenseWarningWindow.ShowDialog();
		if (licenseWarningWindow.OpenLicenseManagerRequested)
		{
			new LicenseManagerCommand().Execute(externalCommandData_0, ref string_0, elementSet_0);
		}
		return Result.Cancelled;
	}

	internal static bool ScxFEawPXctSmfqCR3FT()
	{
		return rFdZdlwPrOLXvCKONAuZ == null;
	}
}
