using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Autodesk.Revit.ApplicationServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;

namespace HtStructural.Addin.Features.Management.FamilyBrowser;

public class GenerateThumbnailsHandler : IExternalEventHandler
{
	private Action JUgLBrGKY1T;

	internal static object jUYuuXwSS1qKJHrDtLDG;

	public void wiGLBGd1SVo(Action action_1)
	{
		JUgLBrGKY1T = action_1;
	}

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			Application application = uiapplication_0.Application;
			List<string> list = new FamilyLibraryScanner().XODLBWfOyDc();
			List<string> list2 = new List<string>();
			foreach (string item in list)
			{
				if (Directory.Exists(item))
				{
					try
					{
						string[] files = Directory.GetFiles(item, "*.rfa", SearchOption.AllDirectories);
						list2.AddRange(files);
					}
					catch
					{
					}
				}
			}
			List<string> list3 = list2.Where((string f) => !File.Exists(Path.ChangeExtension(f, ".png"))).Distinct().ToList();
			if (list3.Count == 0)
			{
				TaskDialog.Show("Generate Thumbnails", "Tất cả family đã có ảnh thumbnail.\nKhông cần tạo thêm.");
				JUgLBrGKY1T?.Invoke();
			}
			else
			{
				if (TaskDialog.Show("Generate Thumbnails", $"Tìm thấy {list3.Count} family chưa có thumbnail.\n\n" + "Quá trình này sẽ mở từng family và xuất ảnh preview.\nCó thể mất vài phút. Tiếp tục?", TaskDialogCommonButtons.Yes | TaskDialogCommonButtons.No) != TaskDialogResult.Yes)
				{
					return;
				}
				int num = 0;
				int num2 = 0;
				foreach (string item2 in list3)
				{
					try
					{
						if (RcKLBhVGY8T(application, item2))
						{
							num++;
						}
						else
						{
							num2++;
						}
					}
					catch
					{
						num2++;
					}
				}
				TaskDialog.Show("Generate Thumbnails", $"Hoàn thành!\n\n✅ Thành công: {num}\n❌ Thất bại: {num2}");
				JUgLBrGKY1T?.Invoke();
			}
		}
		catch (Exception ex)
		{
			TaskDialog.Show("Error", string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
		}
	}

	private bool RcKLBhVGY8T(Application application_0, string string_0)
	{
		string text = Path.ChangeExtension(string_0, ".png");
		if (!File.Exists(text))
		{
			Document document = null;
			try
			{
				document = application_0.OpenDocumentFile(string_0);
				if (document != null)
				{
					View view = jx8LBwd2BBv(document);
					if (view == null)
					{
						view = lxBLBQwXOPL(document);
					}
					if (view != null)
					{
						ImageExportOptions imageExportOptions = new ImageExportOptions
						{
							ExportRange = ExportRange.SetOfViews,
							FilePath = text,
							FitDirection = FitDirectionType.Horizontal,
							HLRandWFViewsFileType = ImageFileType.PNG,
							ImageResolution = ImageResolution.DPI_150,
							ShadowViewsFileType = ImageFileType.PNG,
							PixelSize = 256,
							ZoomType = ZoomFitType.FitToPage
						};
						imageExportOptions.SetViewsAndSheets(new List<ElementId> { view.Id });
						document.ExportImage(imageExportOptions);
						GDeLB6R58Al(text, view.Name);
						return File.Exists(text);
					}
					return false;
				}
				return false;
			}
			finally
			{
				if (document != null && document.IsValidObject)
				{
					document.Close(saveModified: false);
				}
			}
		}
		return true;
	}

	private View jx8LBwd2BBv(Document document_0)
	{
		FilteredElementCollector filteredElementCollector = new FilteredElementCollector(document_0).OfClass(typeof(View));
		View result = null;
		int num = 0;
		foreach (View item in filteredElementCollector)
		{
			if (!item.IsTemplate && item.CanBePrinted)
			{
				int num2 = 0;
				if (item.ViewType == ViewType.ThreeD)
				{
					num2 = 10;
				}
				else
				{
					num2 = ((item.ViewType == ViewType.FloorPlan) ? 5 : ((item.ViewType != ViewType.Elevation) ? 1 : 3));
				}
				if (num2 > num)
				{
					num = num2;
					result = item;
				}
			}
		}
		return result;
	}

	private View lxBLBQwXOPL(Document document_0)
	{
		try
		{
			ViewFamilyType viewFamilyType = new FilteredElementCollector(document_0).OfClass(typeof(ViewFamilyType)).Cast<ViewFamilyType>().FirstOrDefault((ViewFamilyType vft) => vft.ViewFamily == ViewFamily.ThreeDimensional);
			if (viewFamilyType != null)
			{
				using (Transaction transaction = new Transaction(document_0, "Create 3D View"))
				{
					transaction.Start();
					View3D result = View3D.CreateIsometric(document_0, viewFamilyType.Id);
					transaction.Commit();
					return result;
				}
			}
			return null;
		}
		catch
		{
			return null;
		}
	}

	private void GDeLB6R58Al(string string_0, string string_1)
	{
		string? directoryName = Path.GetDirectoryName(string_0);
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(string_0);
		string[] files = Directory.GetFiles(directoryName, fileNameWithoutExtension + "*.png");
		foreach (string text in files)
		{
			if (!(text != string_0) || !File.Exists(text))
			{
				continue;
			}
			try
			{
				if (File.Exists(string_0))
				{
					File.Delete(string_0);
				}
				File.Move(text, string_0);
				break;
			}
			catch
			{
			}
		}
	}

	public string GetName()
	{
		return "GenerateThumbnailsEventHandler";
	}

	internal static bool yVHbujwSWCxrVUWjeYLC()
	{
		return jUYuuXwSS1qKJHrDtLDG == null;
	}
}
