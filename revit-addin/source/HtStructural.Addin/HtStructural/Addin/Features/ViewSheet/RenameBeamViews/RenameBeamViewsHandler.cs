using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.ViewSheet.RenameBeamViews;

public class RenameBeamViewsHandler : IExternalEventHandler
{
	[CompilerGenerated]
	private RenameBeamViewsViewModel uMuLlHJq58B;

	[CompilerGenerated]
	private RenameBeamViewsWindow oFYLlUjGLai;

	[CompilerGenerated]
	private Document D0FLlLqf3hm;

	[CompilerGenerated]
	private RenameBeamViewsAction B3eLlCHyAQ4;

	private static object yEmIcxw2BkX9UgG2mKkn;

	public RenameBeamViewsViewModel ViewModel
	{
		[CompilerGenerated]
		get
		{
			return uMuLlHJq58B;
		}
		[CompilerGenerated]
		set
		{
			uMuLlHJq58B = value;
		}
	}

	public RenameBeamViewsWindow Window
	{
		[CompilerGenerated]
		get
		{
			return oFYLlUjGLai;
		}
		[CompilerGenerated]
		set
		{
			oFYLlUjGLai = value;
		}
	}

	public Document SourceDocument
	{
		[CompilerGenerated]
		get
		{
			return D0FLlLqf3hm;
		}
		[CompilerGenerated]
		set
		{
			D0FLlLqf3hm = value;
		}
	}

	public RenameBeamViewsAction Action
	{
		[CompilerGenerated]
		get
		{
			return B3eLlCHyAQ4;
		}
		[CompilerGenerated]
		set
		{
			B3eLlCHyAQ4 = value;
		}
	}

	public void Execute(UIApplication uiapplication_0)
	{
		if (ViewModel == null)
		{
			return;
		}
		UIDocument activeUIDocument = uiapplication_0.ActiveUIDocument;
		if (activeUIDocument == null)
		{
			return;
		}
		Document document = activeUIDocument.Document;
		if (SourceDocument == null || !SourceDocument.IsValidObject || !document.Equals(SourceDocument))
		{
			TaskDialog.Show("Đổi Tên View", "Hãy trở lại tài liệu đã mở công cụ, hoặc đóng cửa sổ và mở lại trong tài liệu hiện tại.");
			return;
		}
		RenameBeamViewsService renameBeamViewsService2 = new RenameBeamViewsService(document);
		try
		{
			if (Action == RenameBeamViewsAction.Scan)
			{
				renameBeamViewsService2.gOuLllLTdiV(ViewModel, activeUIDocument);
			}
			else if (Action == RenameBeamViewsAction.Execute)
			{
				int num = renameBeamViewsService2.mD7Llj0sXE7(ViewModel);
				if (num > 0)
				{
					TaskDialog.Show("Thành công", $"Đã hoàn tất đổi tên {num} view!");
				}
			}
		}
		catch (Exception ex)
		{
			TaskDialog.Show("Lỗi", "Đã xảy ra lỗi trong quá trình xử lý: " + ex.Message);
		}
	}

	public string GetName()
	{
		return "RenameBeamViewsHandler";
	}

	internal static bool EPbGWpw2GHsxCpArjKGK()
	{
		return yEmIcxw2BkX9UgG2mKkn == null;
	}
}
