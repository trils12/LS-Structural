using System;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.ViewSheet.Sheet.BatchInsertViews;

public class BatchInsertViewsHandler : IExternalEventHandler
{
	private Action<UIApplication> HglnVa1W2Aw;

	private static object wvb5xAhgA73eiVdVo12y;

	public void glanVgFW1RT(Action<UIApplication> action_1)
	{
		HglnVa1W2Aw = action_1;
	}

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			HglnVa1W2Aw?.Invoke(uiapplication_0);
		}
		catch (Exception ex)
		{
			TaskDialog.Show("Lỗi", "Lỗi thực thi Modeless Event: " + ex.Message);
		}
		finally
		{
			HglnVa1W2Aw = null;
		}
	}

	public string GetName()
	{
		return "BatchInsertViewsHandler";
	}

	internal static bool tYRHa7hgFy7QTJSWbfCB()
	{
		return wvb5xAhgA73eiVdVo12y == null;
	}
}
