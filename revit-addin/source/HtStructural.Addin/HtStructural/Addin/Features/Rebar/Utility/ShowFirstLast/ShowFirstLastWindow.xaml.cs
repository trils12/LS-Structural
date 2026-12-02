using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Localization;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Rebar.Utility.ShowFirstLast;

using Parameter = Autodesk.Revit.DB.Parameter;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public partial class ShowFirstLastWindow : BaseWindow, IComponentConnector
{
	private readonly UIDocument zkgeUyaXqxA;

	private readonly Document UrEeUSRRLZd;

	private readonly object blqeUWbZvWD;

	private bool wo9eU8djiM0;

	internal static object AL68kiQlKc3unUKgumty;

	public ShowFirstLastWindow(UIDocument uidocument_0)
	{
		InitializeComponent();
		zkgeUyaXqxA = uidocument_0;
		UrEeUSRRLZd = uidocument_0.Document;
		blqeUWbZvWD = UrEeUSRRLZd.ActiveView;
	}

	private void Q3OeUrB5Rb8(object sender, RoutedEventArgs e)
	{
		lRpeU0aYoBe(RebarPresentationMode.FirstLast, "First & Last");
	}

	private void YFdeUXZedPN(object sender, RoutedEventArgs e)
	{
		lRpeU0aYoBe(RebarPresentationMode.All, "Show All");
	}

	private void lRpeU0aYoBe(RebarPresentationMode rebarPresentationMode_0, string string_0)
	{
		try
		{
			Hide();
			IList<Autodesk.Revit.DB.Reference> list;
			try
			{
				SelectionPromptBanner.Show("CHỌN DẦM", "Quét chọn các dầm cần chỉnh chế độ hiển thị thép đai...", "Nhấn Finish trên thanh Option Bar để xác nhận, hoặc Esc để hủy");
				ISelectionFilter selectionFilter = new ShowFirstLastFramingSelectionFilter();
				list = zkgeUyaXqxA.Selection.PickObjects(ObjectType.Element, selectionFilter, "Chọn dầm để áp dụng chế độ hiển thị cho thép đai");
			}
			catch (Autodesk.Revit.Exceptions.OperationCanceledException)
			{
				Show();
				return;
			}
			finally
			{
				SelectionPromptBanner.kgo9bEPQU1();
			}
			if (list == null || list.Count == 0)
			{
				Show();
				return;
			}
			Dictionary<ElementId, Element> dictionary = new Dictionary<ElementId, Element>();
			foreach (Autodesk.Revit.DB.Reference item in list)
			{
				Element element = UrEeUSRRLZd.GetElement(item);
				if (element != null && !dictionary.ContainsKey(element.Id))
				{
					dictionary.Add(element.Id, element);
				}
			}
			if (dictionary.Count != 0)
			{
				IList<Element> list2 = new FilteredElementCollector(UrEeUSRRLZd, ((Element)blqeUWbZvWD).Id).OfCategory(BuiltInCategory.OST_Rebar).WhereElementIsNotElementType().ToElements();
				List<Rebar> list3 = new List<Rebar>();
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				bool valueOrDefault = ((System.Windows.Controls.Primitives.ToggleButton)ExcludeNumberWithSpacingCheckBox).IsChecked == true;
				int num4 = ((Selector)CboDiameterFilter)?.SelectedIndex ?? 0;
				SortedSet<int> sortedSet = new SortedSet<int>();
				foreach (Element item2 in list2)
				{
					if (!(item2 is Rebar rebar))
					{
						continue;
					}
					ElementId hostId = rebar.GetHostId();
					if (!dictionary.TryGetValue(hostId, out var value))
					{
						continue;
					}
					if (!valueOrDefault || rebar.LayoutRule != RebarLayoutRule.NumberWithSpacing)
					{
						if (ssReUfs3YIP(rebar, value))
						{
							int num5 = L5PeU22haPv(rebar);
							if (num4 != 1 || num5 <= 8)
							{
								if (num4 != 2 || num5 >= 10)
								{
									list3.Add(rebar);
									if (num5 > 0)
									{
										sortedSet.Add(num5);
									}
								}
								else
								{
									num3++;
								}
							}
							else
							{
								num3++;
							}
						}
						else
						{
							num2++;
						}
					}
					else
					{
						num++;
					}
				}
				if (list3.Count > 0)
				{
					int num6 = 0;
					int num7 = 0;
					using (Transaction transaction = new Transaction(UrEeUSRRLZd, "Set " + string_0))
					{
						transaction.Start();
						foreach (Rebar item3 in list3)
						{
							try
							{
								item3.SetPresentationMode((View)blqeUWbZvWD, rebarPresentationMode_0);
								num6++;
							}
							catch
							{
								num7++;
							}
						}
						transaction.Commit();
					}
					string value2 = ((sortedSet.Count > 0) ? (" (" + string.Join(", ", sortedSet.Select((int d) => $"D{d}")) + ")") : "");
					string text = $"Đã áp dụng {string_0} cho {num6} đai{value2}.";
					if (num7 > 0)
					{
						text += $"\nBỏ qua {num7} đai (view không phù hợp).";
					}
					if (num > 0)
					{
						text += $"\nBỏ qua {num} đai NumberWithSpacing.";
					}
					if (num3 > 0)
					{
						text += $"\nBỏ qua {num3} đai không khớp bộ lọc đường kính.";
					}
					MessageBox.Show(text, Strings.Common_Dialog_Result, MessageBoxButton.OK, MessageBoxImage.Asterisk);
				}
				else
				{
					MessageBox.Show("Không tìm thấy thép đai phù hợp trong các dầm đã chọn.", Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
				}
				Close();
			}
			else
			{
				MessageBox.Show(Strings.Common_Msg_NoValidBeam, Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Exclamation);
				Show();
			}
		}
		catch (Exception ex2)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex2.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
			Close();
		}
	}

	private int L5PeU22haPv(Rebar rebar_0)
	{
		try
		{
			if (UrEeUSRRLZd.GetElement(rebar_0.GetTypeId()) is RebarBarType rebarBarType)
			{
				if (!(rebarBarType.BarNominalDiameter <= 0.0001))
				{
					return (int)Math.Round(rebarBarType.BarNominalDiameter * 304.8);
				}
				Match match = Regex.Match(rebarBarType.Name ?? "", "\\d+");
				if (match.Success && int.TryParse(match.Value, out var result))
				{
					return result;
				}
			}
		}
		catch
		{
		}
		return 0;
	}

	private bool ssReUfs3YIP(Rebar rebar_0, Element element_0)
	{
		if (rebar_0 != null)
		{
			if (rebar_0.LayoutRule == RebarLayoutRule.Single || rebar_0.NumberOfBarPositions <= 1)
			{
				return false;
			}
			if (rebar_0.IsRebarShapeDriven())
			{
				ElementId shapeId = rebar_0.GetShapeId();
				if (shapeId != ElementId.InvalidElementId && UrEeUSRRLZd.GetElement(shapeId) is RebarShape rebarShape)
				{
					if (rebarShape.RebarStyle == RebarStyle.StirrupTie)
					{
						return true;
					}
					string text = rebarShape.Name ?? "";
					if (text.IndexOf("dai", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("stirrup", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("tie", StringComparison.OrdinalIgnoreCase) >= 0 || text.StartsWith("T", StringComparison.OrdinalIgnoreCase) || text.Contains("_T"))
					{
						return true;
					}
				}
			}
			Parameter parameter = rebar_0.LookupParameter("@HT_RebarTag");
			if (parameter != null && parameter.HasValue)
			{
				string text2 = parameter.AsString();
				if (!string.IsNullOrEmpty(text2) && text2.IndexOf("Dai", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return true;
				}
			}
			Parameter parameter2 = ((Element)rebar_0).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
			if (parameter2 != null && parameter2.HasValue)
			{
				string text3 = parameter2.AsString();
				if (!string.IsNullOrEmpty(text3) && (text3.IndexOf("Dai", StringComparison.OrdinalIgnoreCase) >= 0 || text3.IndexOf("Stirrup", StringComparison.OrdinalIgnoreCase) >= 0 || text3.IndexOf("Tie", StringComparison.OrdinalIgnoreCase) >= 0))
				{
					return true;
				}
			}
			if (element_0 != null && element_0.Location is LocationCurve locationCurve && locationCurve.Curve != null)
			{
				Curve curve = locationCurve.Curve;
				XYZ source = (curve.GetEndPoint(1) - curve.GetEndPoint(0)).Normalize();
				try
				{
					RebarShapeDrivenAccessor shapeDrivenAccessor = rebar_0.GetShapeDrivenAccessor();
					if (shapeDrivenAccessor != null && !(Math.Abs(shapeDrivenAccessor.Normal.DotProduct(source)) <= 0.85))
					{
						return true;
					}
				}
				catch
				{
				}
				try
				{
					IList<Curve> centerlineCurves = rebar_0.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeOnlyPlanarCurves, 0);
					if (centerlineCurves != null && centerlineCurves.Count >= 2)
					{
						XYZ xYZ = null;
						XYZ xYZ2 = null;
						foreach (Curve item in centerlineCurves)
						{
							XYZ xYZ3 = (item.GetEndPoint(1) - item.GetEndPoint(0)).Normalize();
							if (xYZ != null)
							{
								XYZ xYZ4 = xYZ.CrossProduct(xYZ3);
								if (!(xYZ4.GetLength() <= 0.01))
								{
									xYZ2 = xYZ4.Normalize();
									break;
								}
							}
							else
							{
								xYZ = xYZ3;
							}
						}
						if (xYZ2 != null && Math.Abs(xYZ2.DotProduct(source)) > 0.85)
						{
							return true;
						}
					}
				}
				catch
				{
				}
			}
			return false;
		}
		return false;
	}

	private void KgyeUI4njKj(object sender, RoutedEventArgs e)
	{
		Close();
	}


	internal static bool vfMLV3QlERRbWdwughxN()
	{
		return AL68kiQlKc3unUKgumty == null;
	}
}
