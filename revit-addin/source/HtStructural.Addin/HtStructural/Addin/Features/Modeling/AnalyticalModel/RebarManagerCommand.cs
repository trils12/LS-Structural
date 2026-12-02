using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Estimation.Quantity;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[RibbonCommandAttribute(Name = "RebarManager", Text = "Quản lý Thép", Tooltip = "Quét chọn dầm, cột, vách, sàn, generic model để quản lý thông tin thép", Panel = "Du Toan", Order = 25)]
[Transaction(TransactionMode.Manual)]
public class RebarManagerCommand : IExternalCommand
{
	private sealed class MN9pj5Zk1a1YdPv91nY8 : ISelectionFilter
	{
		internal static object cfJp2uXaCTRQNBgHhZhW;

		public bool AllowElement(Element element_0)
		{
			if (element_0?.Category == null)
			{
				return false;
			}
			return element_0.Category.Id.bqynAg4Pog4() switch
			{
				-2001330 => true, 
				-2000011 => true, 
				-2000151 => true, 
				-2001320 => true, 
				-2000032 => true, 
				_ => false, 
			};
		}

		public bool AllowReference(Reference reference_0, XYZ xyz_0)
		{
			return false;
		}

		internal static bool WqGNt4XaiDN8sZI0eaot()
		{
			return cfJp2uXaCTRQNBgHhZhW == null;
		}
	}

	internal static object fo7ZMBw35tPjJdDRslHl;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (LicenseGuard.tOJnY6IkaNh())
		{
			UIApplication application = externalCommandData_0.Application;
			try
			{
				UIDocument uIDocument = application.ActiveUIDocument ?? throw new System.InvalidOperationException("No active document.");
				IList<Reference> source;
				try
				{
					source = uIDocument.Selection.PickObjects(ObjectType.Element, new MN9pj5Zk1a1YdPv91nY8(), "Vui lòng chọn các đối tượng (dầm, cột, vách, sàn, generic model) để quét thép");
				}
				catch (Autodesk.Revit.Exceptions.OperationCanceledException)
				{
					return Result.Cancelled;
				}
				List<ElementId> list = source.Select((Reference r) => r.ElementId).Distinct().ToList();
				if (list.Count == 0)
				{
					TaskDialog.Show("HT-Structural", Strings.Common_Msg_NoObjectSelected);
					return Result.Cancelled;
				}
				RebarManagerWindow rebarManagerWindow = new RebarManagerWindow(application, list);
				WindowOwnerHelper.SetRevitOwner(rebarManagerWindow, application);
				rebarManagerWindow.ShowDialog();
				return Result.Succeeded;
			}
			catch (Exception ex2)
			{
				string_0 = ex2.Message;
				return Result.Failed;
			}
		}
		return Result.Cancelled;
	}

	internal static bool oELH3fw3usYNCdar3ABv()
	{
		return fo7ZMBw35tPjJdDRslHl == null;
	}
}
