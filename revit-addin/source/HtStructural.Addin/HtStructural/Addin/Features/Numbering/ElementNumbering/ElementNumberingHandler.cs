#define TRACE
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Handlers;
using HtStructural.Addin.Localization;

namespace HtStructural.Addin.Features.Numbering.ElementNumbering;

using Parameter = Autodesk.Revit.DB.Parameter;

public class ElementNumberingHandler : IExternalEventHandler
{
	private ElementNumberingAction lOrcPy69w9;

	private Dictionary<Element, string>? EkucRMX7Ag;

	private ICollection<ElementId>? h62cJtJFsy;

	private string? WgLcDYO2Q4;

	private Document? r3AcbmRVy8;

	[CompilerGenerated]
	private string Xuccv3URFe = string.Empty;

	[CompilerGenerated]
	private int ScCcBdDiRj;

	internal static object Mu7cDbhWwiplQxhkhkXY;

	public string Status
	{
		[CompilerGenerated]
		get
		{
			return Xuccv3URFe;
		}
		[CompilerGenerated]
		private set
		{
			Xuccv3URFe = value;
		}
	}

	public int UpdatedCount
	{
		[CompilerGenerated]
		get
		{
			return ScCcBdDiRj;
		}
		[CompilerGenerated]
		private set
		{
			ScCcBdDiRj = value;
		}
	}

	public void Sf0cNQnvXx(Document document_1, Dictionary<Element, string> dictionary_1, string string_2)
	{
		r3AcbmRVy8 = document_1;
		EkucRMX7Ag = dictionary_1;
		WgLcDYO2Q4 = string_2;
		lOrcPy69w9 = ElementNumberingAction.NumberElements;
		UpdatedCount = 0;
		Status = string.Empty;
	}

	public void OHYccItSiO(Document document_1, Dictionary<Element, string> dictionary_1)
	{
		r3AcbmRVy8 = document_1;
		EkucRMX7Ag = dictionary_1;
		lOrcPy69w9 = ElementNumberingAction.AssignColors;
		Status = string.Empty;
	}

	public void QZkcTjfQ3g(Document document_1, ICollection<ElementId> icollection_1)
	{
		r3AcbmRVy8 = document_1;
		h62cJtJFsy = icollection_1;
		lOrcPy69w9 = ElementNumberingAction.ResetColors;
		Status = string.Empty;
	}

	public void G3Lc3r0gtl(Document document_1, ICollection<ElementId> icollection_1)
	{
		r3AcbmRVy8 = document_1;
		h62cJtJFsy = icollection_1;
		lOrcPy69w9 = ElementNumberingAction.IsolateElements;
		Status = string.Empty;
	}

	public void uoacZHhIXj(Document document_1)
	{
		r3AcbmRVy8 = document_1;
		lOrcPy69w9 = ElementNumberingAction.ResetView;
		Status = string.Empty;
	}

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			if (r3AcbmRVy8 == null)
			{
				Status = "Lỗi: Document bị null";
				return;
			}
			if (lOrcPy69w9 == ElementNumberingAction.NumberElements)
			{
				if (EkucRMX7Ag == null || string.IsNullOrEmpty(WgLcDYO2Q4))
				{
					Status = "Lỗi: Dữ liệu đánh số không hợp lệ";
					return;
				}
				using Transaction transaction = new Transaction(r3AcbmRVy8, Strings.Common_Msg_NumberElements);
				transaction.Start();
				UpdatedCount = 0;
				foreach (KeyValuePair<Element, string> item in EkucRMX7Ag)
				{
					try
					{
						Element key = item.Key;
						string value = item.Value;
						Parameter parameter = key.LookupParameter(WgLcDYO2Q4);
						if (parameter != null && !parameter.IsReadOnly)
						{
							parameter.Set(value);
							UpdatedCount++;
						}
					}
					catch (Exception ex)
					{
						Trace.WriteLine($"Error updating element {item.Key.Id}: {ex.Message}");
					}
				}
				transaction.Commit();
				Status = "Success";
				return;
			}
			if (lOrcPy69w9 == ElementNumberingAction.IsolateElements)
			{
				if (h62cJtJFsy != null && h62cJtJFsy.Any())
				{
					View activeGraphicalView = uiapplication_0.ActiveUIDocument.ActiveGraphicalView;
					if (activeGraphicalView != null)
					{
						using (Transaction transaction2 = new Transaction(r3AcbmRVy8, "Cô lập cấu kiện"))
						{
							transaction2.Start();
							activeGraphicalView.IsolateElementsTemporary(h62cJtJFsy);
							transaction2.Commit();
							Status = "Success_Isolate";
							return;
						}
					}
				}
				else
				{
					Status = "Lỗi: Không có cấu kiện để cô lập";
				}
				return;
			}
			if (lOrcPy69w9 != ElementNumberingAction.ResetView)
			{
				if (lOrcPy69w9 != ElementNumberingAction.AssignColors)
				{
					if (lOrcPy69w9 != ElementNumberingAction.ResetColors)
					{
						return;
					}
					if (h62cJtJFsy == null || !h62cJtJFsy.Any())
					{
						Status = "Lỗi: Không có cấu kiện để xóa màu";
						return;
					}
					View activeGraphicalView2 = uiapplication_0.ActiveUIDocument.ActiveGraphicalView;
					if (activeGraphicalView2 == null)
					{
						return;
					}
					using Transaction transaction3 = new Transaction(r3AcbmRVy8, "Xóa màu cấu kiện");
					transaction3.Start();
					OverrideGraphicSettings overrideGraphicSettings = new OverrideGraphicSettings();
					foreach (ElementId item2 in h62cJtJFsy)
					{
						try
						{
							activeGraphicalView2.SetElementOverrides(item2, overrideGraphicSettings);
						}
						catch
						{
						}
					}
					transaction3.Commit();
					Status = "Success_ResetColor";
					return;
				}
				if (EkucRMX7Ag == null || !EkucRMX7Ag.Any())
				{
					Status = "Lỗi: Không có cấu kiện để gán màu";
					return;
				}
				View activeGraphicalView3 = uiapplication_0.ActiveUIDocument.ActiveGraphicalView;
				if (activeGraphicalView3 == null)
				{
					return;
				}
				using Transaction transaction4 = new Transaction(r3AcbmRVy8, "Gán màu cấu kiện");
				transaction4.Start();
				List<string> list = EkucRMX7Ag.Values.Distinct().ToList();
				Dictionary<string, Color> dictionary = new Dictionary<string, Color>();
				Random random = new Random();
				foreach (string item3 in list)
				{
					dictionary[item3] = new Color((byte)random.Next(50, 255), (byte)random.Next(50, 255), (byte)random.Next(50, 255));
				}
				FillPatternElement? fillPatternElement = new FilteredElementCollector(r3AcbmRVy8).OfClass(typeof(FillPatternElement)).Cast<FillPatternElement>().FirstOrDefault((FillPatternElement p) => p.GetFillPattern().IsSolidFill);
				object obj2;
				if (fillPatternElement == null)
				{
					obj2 = null;
				}
				else
				{
					obj2 = fillPatternElement.Id;
					if (obj2 != null)
					{
						goto IL_03c7;
					}
				}
				obj2 = ElementId.InvalidElementId;
				goto IL_03c7;
				IL_03c7:
				ElementId elementId = (ElementId)obj2;
				if (elementId != ElementId.InvalidElementId)
				{
					foreach (KeyValuePair<Element, string> item4 in EkucRMX7Ag)
					{
						try
						{
							Element key2 = item4.Key;
							string value2 = item4.Value;
							Color color = dictionary[value2];
							OverrideGraphicSettings overrideGraphicSettings2 = new OverrideGraphicSettings();
							overrideGraphicSettings2.SetSurfaceForegroundPatternId(elementId);
							overrideGraphicSettings2.SetSurfaceForegroundPatternColor(color);
							overrideGraphicSettings2.SetCutForegroundPatternId(elementId);
							overrideGraphicSettings2.SetCutForegroundPatternColor(color);
							activeGraphicalView3.SetElementOverrides(key2.Id, overrideGraphicSettings2);
						}
						catch (Exception ex2)
						{
							Trace.WriteLine($"Error coloring element {item4.Key.Id}: {ex2.Message}");
						}
					}
				}
				transaction4.Commit();
				Status = "Success_Color";
				return;
			}
			View activeGraphicalView4 = uiapplication_0.ActiveUIDocument.ActiveGraphicalView;
			if (activeGraphicalView4 == null || !activeGraphicalView4.IsTemporaryHideIsolateActive())
			{
				return;
			}
			using Transaction transaction5 = new Transaction(r3AcbmRVy8, "Khôi phục View");
			transaction5.Start();
			activeGraphicalView4.DisableTemporaryViewMode(TemporaryViewMode.TemporaryHideIsolate);
			transaction5.Commit();
			Status = "Success_Reset";
		}
		catch (Exception ex3)
		{
			Status = string.Format(Strings.Common_Msg_ErrorPrefix, ex3.Message);
			Trace.WriteLine($"ElementNumberingHandler error: {ex3}");
		}
	}

	public string GetName()
	{
		return "ElementNumberingHandler";
	}

	internal static bool v8GQYWhWQvFD9hHaQTO0()
	{
		return Mu7cDbhWwiplQxhkhkXY == null;
	}
}
