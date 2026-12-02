using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Autodesk.Revit.ApplicationServices;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Management.FamilyBrowser;

namespace HtStructural.Addin;

[Transaction(TransactionMode.Manual)]
public class GenerateFamilyThumbnailsCommand : IExternalCommand
{
	private static object FhguQLwSfW3dhGsFGt8m;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			Application application = externalCommandData_0.Application.Application;
			List<string> list = new FamilyLibraryScanner().XODLBWfOyDc();
			List<string> list2 = new List<string>();
			foreach (string item in list)
			{
				if (Directory.Exists(item))
				{
					string[] files = Directory.GetFiles(item, "*.rfa", SearchOption.AllDirectories);
					list2.AddRange(files);
				}
			}
			List<string> list3 = list2.Where((string f) => !File.Exists(Path.ChangeExtension(f, ".png"))).Distinct().ToList();
			if (list3.Count == 0)
			{
				TaskDialog.Show("Generate Thumbnails", "Tất cả family đã có ảnh thumbnail.\nKhông cần tạo thêm.");
				return Result.Succeeded;
			}
			if (TaskDialog.Show("Generate Thumbnails", $"Tìm thấy {list3.Count} family chưa có thumbnail.\n\n" + "Quá trình này sẽ mở từng family và xuất ảnh preview.\nCó thể mất vài phút. Tiếp tục?", TaskDialogCommonButtons.Yes | TaskDialogCommonButtons.No) == TaskDialogResult.Yes)
			{
				int num = 0;
				int num2 = 0;
				List<string> list4 = new List<string>();
				foreach (string item2 in list3)
				{
					try
					{
						if (!G7GLBRlye8G(application, item2))
						{
							num2++;
						}
						else
						{
							num++;
						}
					}
					catch (Exception ex)
					{
						num2++;
						list4.Add(Path.GetFileName(item2) + ": " + ex.Message);
					}
				}
				string text = $"Hoàn thành!\n\n✅ Thành công: {num}\n❌ Thất bại: {num2}";
				if (list4.Count > 0 && list4.Count <= 5)
				{
					text = text + "\n\nLỗi:\n" + string.Join("\n", list4);
				}
				TaskDialog.Show("Generate Thumbnails", text);
				return Result.Succeeded;
			}
			return Result.Cancelled;
		}
		catch (Exception ex2)
		{
			string_0 = ex2.Message;
			return Result.Failed;
		}
	}

	private bool G7GLBRlye8G(Application application_0, string string_0)
	{
		string text = Path.ChangeExtension(string_0, ".png");
		if (File.Exists(text))
		{
			return true;
		}
		Document document = null;
		try
		{
			document = application_0.OpenDocumentFile(string_0);
			if (document != null)
			{
				View view = uWLLBJDFiWR(document);
				if (view == null)
				{
					view = kuYLBDVf4du(document);
				}
				if (view == null)
				{
					return false;
				}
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
				ilyLBbKCDOC(text, view.Name);
				return File.Exists(text);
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

	private View uWLLBJDFiWR(Document document_0)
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
				else if (item.ViewType == ViewType.FloorPlan)
				{
					num2 = 5;
				}
				else
				{
					num2 = ((item.ViewType == ViewType.Elevation) ? 3 : ((item.ViewType != ViewType.Section) ? 1 : 2));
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

	private View kuYLBDVf4du(Document document_0)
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

	private void ilyLBbKCDOC(string string_0, string string_1)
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

	internal static bool pMBgjowSIRnHBawuZMyM()
	{
		return FhguQLwSfW3dhGsFGt8m == null;
	}
}
