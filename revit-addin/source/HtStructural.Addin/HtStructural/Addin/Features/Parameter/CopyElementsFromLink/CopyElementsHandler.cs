using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Parameter.CopyElementsFromLink;

public class CopyElementsHandler : IExternalEventHandler
{
	[CompilerGenerated]
	private CopyElementsFromLinkViewModel iOYcXGY3Fw;

	internal static object MvjjDUhW2mw3pQY4oanX;

	public CopyElementsFromLinkViewModel ViewModel
	{
		[CompilerGenerated]
		get
		{
			return iOYcXGY3Fw;
		}
		[CompilerGenerated]
		set
		{
			iOYcXGY3Fw = value;
		}
	}

	public void Execute(UIApplication uiapplication_0)
	{
		if (ViewModel == null)
		{
			return;
		}
		Document document = uiapplication_0.ActiveUIDocument.Document;
		if (ViewModel.FoundElements.Count == 0 || ViewModel.SelectedLink == null)
		{
			return;
		}
		try
		{
			using (Transaction transaction = new Transaction(document, "Copy Elements From Link"))
			{
				transaction.Start();
				List<ElementId> elementsToCopy = ViewModel.FoundElements.Select((LinkElementItem e) => e.Element.Id).ToList();
				CopyPasteOptions options = new CopyPasteOptions();
				Transform totalTransform = ViewModel.SelectedLink.GetTotalTransform();
				foreach (ElementId item in ElementTransformUtils.CopyElements(ViewModel.SelectedLink.GetLinkDocument(), elementsToCopy, document, totalTransform, options))
				{
					Element element = document.GetElement(item);
					if (element != null)
					{
						ViewModel.AilH9yhHDwy(element);
					}
				}
				transaction.Commit();
			}
			ViewModel.StatusMessage = "Đã sao chép và map family thành công!";
			ViewModel.FoundElements.Clear();
		}
		catch (Exception ex)
		{
			ViewModel.StatusMessage = "Lỗi: " + ex.Message;
		}
	}

	public string GetName()
	{
		return "CopyElementsHandler";
	}

	internal static bool NIHcauhWfYHU5MG6IP5E()
	{
		return MvjjDUhW2mw3pQY4oanX == null;
	}
}
