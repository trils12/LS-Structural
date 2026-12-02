using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Modeling.SteelConnection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Numbering.DanhSoToHopDam;

[Transaction(TransactionMode.Manual)]
public class DanhSoToHopDamCommand : IExternalCommand
{
	internal static object XYxjcKwBjGZiDncItfcb;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
		Document fgDPsMk9AQm = activeUIDocument.Document;
		try
		{
			ICollection<ElementId> elementIds = activeUIDocument.Selection.GetElementIds();
			List<FamilyInstance> beams = new List<FamilyInstance>();
			if (elementIds.Count > 0)
			{
				beams = (from x in elementIds.Select((ElementId id) => fgDPsMk9AQm.GetElement(id)).OfType<FamilyInstance>()
					where x.Category != null && x.Category.Id.bqynAg4Pog4() == -2001320
					select x).ToList();
			}
			if (beams.Count == 0)
			{
				SelectionPromptBanner.Show("DANH SO TO HOP DAM", "Keo chuot quet chon cac dam tren mat bang de danh so...");
				try
				{
					IList<Reference> list = activeUIDocument.Selection.PickObjects(ObjectType.Element, new ToHopDamBeamSelectionFilter(), "Quet chon dam tren mat bang de danh so");
					if (list != null && list.Count > 0)
					{
						beams = list.Select((Reference r) => fgDPsMk9AQm.GetElement(r)).OfType<FamilyInstance>().ToList();
					}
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
			if (beams.Count != 0)
			{
				DanhSoToHopDamViewModel H10PsNANKZK = new DanhSoToHopDamViewModel();
				H10PsNANKZK.JslU6fqFMnX(beams);
				H10PsNANKZK.xcRU6yK1lMe(beams, fgDPsMk9AQm);
				H10PsNANKZK.StatusText = $"Dang chon {beams.Count} dam";
				DanhSoToHopDamService IoUPsjN03AJ = new DanhSoToHopDamService(fgDPsMk9AQm, beams, H10PsNANKZK);
				H10PsNANKZK.UpdatePreviewAction = () =>
				{
					List<ToHopDamPreviewItem> list2 = IoUPsjN03AJ.vyYUQah6vu9();
					H10PsNANKZK.PreviewBeams.Clear();
					foreach (ToHopDamPreviewItem item in list2)
					{
						H10PsNANKZK.PreviewBeams.Add(item);
					}
					H10PsNANKZK.StatusText = $"Dang chon {H10PsNANKZK.FilteredBeamCount}/{H10PsNANKZK.TotalBeamCount} dam (tao thanh {list2.Count} to hop dam)";
					if (!H10PsNANKZK.ColorizeBeamsByMark)
					{
						iXwU6lG8BCp(fgDPsMk9AQm, beams);
					}
					else
					{
						Fp5U69EpUVQ(fgDPsMk9AQm, beams, list2);
					}
				};
				H10PsNANKZK.ResetColorsAction = () =>
				{
					iXwU6lG8BCp(fgDPsMk9AQm, beams);
					TaskDialog.Show("Thong bao", "Da reset mau ghi de toan bo dam ve mac dinh!");
				};
				H10PsNANKZK.UpdatePreviewAction();
				new DanhSoToHopDamWindow(H10PsNANKZK).ShowDialog();
				if (H10PsNANKZK.IsApplied)
				{
					IoUPsjN03AJ.Fo7UQK02Twt(H10PsNANKZK.PreviewBeams);
					TaskDialog.Show("Hoan thanh", $"Da danh so to hop thanh cong cho {beams.Count} dam!");
				}
				iXwU6lG8BCp(fgDPsMk9AQm, beams);
				return Result.Succeeded;
			}
			TaskDialog.Show("Thong bao", "Khong tim thay cau kien dam nao trong lua chon!");
			return Result.Cancelled;
		}
		catch (Exception ex2)
		{
			LogHelper.dJPnYzDI6v1("Loi xay ra trong lenh DanhSoToHopDamCommand", ex2);
			string_0 = ex2.Message;
			return Result.Failed;
		}
	}

	private void iXwU6lG8BCp(Document document_0, List<FamilyInstance> list_0)
	{
		View activeView = document_0.ActiveView;
		if (activeView == null)
		{
			return;
		}
		using Transaction transaction = new Transaction(document_0, "Reset mau dam");
		transaction.Start();
		foreach (FamilyInstance item in list_0)
		{
			activeView.SetElementOverrides(item.Id, new OverrideGraphicSettings());
		}
		transaction.Commit();
	}

	private Color PEuU6MU6PVk(string string_0)
	{
		Random random = new Random(string_0.GetHashCode());
		byte red = (byte)random.Next(60, 220);
		byte green = (byte)random.Next(60, 220);
		byte blue = (byte)random.Next(60, 220);
		return new Color(red, green, blue);
	}

	private void Fp5U69EpUVQ(Document document_0, List<FamilyInstance> list_0, List<ToHopDamPreviewItem> list_1)
	{
		View activeView = document_0.ActiveView;
		if (activeView == null)
		{
			return;
		}
		FillPatternElement fillPatternElement = FillPatternElement.GetFillPatternElementByName(document_0, FillPatternTarget.Drafting, "<Solid fill>");
		if (fillPatternElement == null)
		{
			fillPatternElement = new FilteredElementCollector(document_0).OfClass(typeof(FillPatternElement)).Cast<FillPatternElement>().FirstOrDefault((FillPatternElement fp) => fp.Name.IndexOf("solid", StringComparison.OrdinalIgnoreCase) >= 0);
		}
		if (fillPatternElement == null)
		{
			return;
		}
		using Transaction transaction = new Transaction(document_0, "Gan mau truc quan to hop");
		transaction.Start();
		foreach (FamilyInstance item in list_0)
		{
			activeView.SetElementOverrides(item.Id, new OverrideGraphicSettings());
		}
		foreach (IGrouping<string, ToHopDamPreviewItem> item2 in from p in list_1
			group p by p.NewMark)
		{
			string key = item2.Key;
			Color color = PEuU6MU6PVk(key);
			OverrideGraphicSettings overrideGraphicSettings = new OverrideGraphicSettings();
			overrideGraphicSettings.SetSurfaceForegroundPatternColor(color);
			overrideGraphicSettings.SetSurfaceForegroundPatternId(fillPatternElement.Id);
			overrideGraphicSettings.SetCutForegroundPatternColor(color);
			overrideGraphicSettings.SetCutForegroundPatternId(fillPatternElement.Id);
			foreach (ToHopDamPreviewItem item3 in item2)
			{
				foreach (ElementId memberId in item3.MemberIds)
				{
					activeView.SetElementOverrides(memberId, overrideGraphicSettings);
				}
			}
		}
		transaction.Commit();
	}

	internal static bool AjYojFwBNAxj4T8AZHUm()
	{
		return XYxjcKwBjGZiDncItfcb == null;
	}
}
