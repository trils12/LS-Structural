using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetKhop;

public sealed class PinnedBaseLoadConnectionHandler : IExternalEventHandler
{
	[CompilerGenerated]
	private PinnedBaseConnectionItem KqLxumEsOLH;

	[CompilerGenerated]
	private Action<string> dgMxujc3FgQ;

	private static object KrNXP66csG8UEZC5Nr9o;

	public PinnedBaseConnectionItem PendingItem
	{
		[CompilerGenerated]
		get
		{
			return KqLxumEsOLH;
		}
		[CompilerGenerated]
		set
		{
			KqLxumEsOLH = value;
		}
	}

	public Action<string> Report
	{
		[CompilerGenerated]
		get
		{
			return dgMxujc3FgQ;
		}
		[CompilerGenerated]
		set
		{
			dgMxujc3FgQ = value;
		}
	}

	public void Execute(UIApplication uiapplication_0)
	{
		PinnedBaseConnectionItem pendingItem = PendingItem;
		PendingItem = null;
		if (pendingItem == null)
		{
			return;
		}
		try
		{
			UIDocument activeUIDocument = uiapplication_0.ActiveUIDocument;
			ICollection<ElementId> elementIds = activeUIDocument.Selection.GetElementIds();
			if (elementIds.Count == 1)
			{
				foreach (ElementId item in elementIds)
				{
					PinnedBaseRevitConnectionLoader.Load(activeUIDocument.Document.GetElement(item), pendingItem.Input);
				}
				Report?.Invoke("Đã nạp hình học đã lưu. Kiểm tra tiết diện, cấp bền neo, chiều sâu ngàm, lỗ và hàn sườn bằng tay.");
				return;
			}
			throw new InvalidOperationException("Chọn sẵn đúng một cột Revit rồi bấm Nạp liên kết.");
		}
		catch (Exception ex)
		{
			Report?.Invoke(ex.Message);
		}
	}

	public string GetName()
	{
		return "PinnedBase - doc lien ket chan cot";
	}

	internal static bool cV8nOJ6cHguDofLct7Dx()
	{
		return KrNXP66csG8UEZC5Nr9o == null;
	}
}
