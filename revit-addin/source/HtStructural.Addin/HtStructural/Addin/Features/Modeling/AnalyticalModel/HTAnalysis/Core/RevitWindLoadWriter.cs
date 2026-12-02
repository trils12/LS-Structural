using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

using Parameter = Autodesk.Revit.DB.Parameter;

public static class RevitWindLoadWriter
{
	internal static object CnwHVN6dow2Vt5G8kyrB;

	public static bool AVVNEb7TtnB(Document document_0, HtFemEngine yju4XAN5B8vaWQyoLta7_0, HTAnalysisViewModel hTAnalysisViewModel_0, out string string_0)
	{
		string_0 = string.Empty;
		if (document_0 == null || yju4XAN5B8vaWQyoLta7_0?.Beams == null || hTAnalysisViewModel_0 == null)
		{
			string_0 = "Du lieu mo hinh hoac Document khong hop le.";
			return false;
		}
		string value = ((!string.IsNullOrWhiteSpace(hTAnalysisViewModel_0.SelectedWindCaseXPlus)) ? hTAnalysisViewModel_0.SelectedWindCaseXPlus.Trim() : "WindX+");
		string value2 = (string.IsNullOrWhiteSpace(hTAnalysisViewModel_0.SelectedWindCaseXMinus) ? "WindX-" : hTAnalysisViewModel_0.SelectedWindCaseXMinus.Trim());
		string value3 = ((!string.IsNullOrWhiteSpace(hTAnalysisViewModel_0.SelectedWindCaseYPlus)) ? hTAnalysisViewModel_0.SelectedWindCaseYPlus.Trim() : "WindY+");
		string value4 = ((!string.IsNullOrWhiteSpace(hTAnalysisViewModel_0.SelectedWindCaseYMinus)) ? hTAnalysisViewModel_0.SelectedWindCaseYMinus.Trim() : "WindY-");
		Dictionary<string, string> dictionary = new Dictionary<string, string>
		{
			{ "X+", value },
			{ "X-", value2 },
			{ "Y+", value3 },
			{ "Y-", value4 }
		};
		List<LoadNature> source = new FilteredElementCollector(document_0).OfClass(typeof(LoadNature)).Cast<LoadNature>().ToList();
		LoadNature loadNature = source.FirstOrDefault((LoadNature n) => n.Name.Equals("Wind", StringComparison.OrdinalIgnoreCase) || n.Name.Equals("Gió", StringComparison.OrdinalIgnoreCase) || n.Name.Equals("Gio", StringComparison.OrdinalIgnoreCase));
		if (loadNature == null)
		{
			try
			{
				loadNature = LoadNature.Create(document_0, "Wind");
			}
			catch
			{
				loadNature = source.FirstOrDefault();
			}
		}
		if (loadNature == null)
		{
			string_0 = "Khong tim thay hoac khong the tao LoadNature 'Wind' trong Revit.";
			return false;
		}
		List<LoadCase> list = new FilteredElementCollector(document_0).OfClass(typeof(LoadCase)).Cast<LoadCase>().ToList();
		Dictionary<string, LoadCase> dictionary2 = new Dictionary<string, LoadCase>(StringComparer.OrdinalIgnoreCase);
		foreach (KeyValuePair<string, string> item in dictionary)
		{
			string key = item.Key;
			string YFyG2lm5m1f = item.Value;
			LoadCase loadCase = list.FirstOrDefault((LoadCase c) => c.Name.Equals(YFyG2lm5m1f, StringComparison.OrdinalIgnoreCase));
			if (loadCase == null)
			{
				try
				{
					loadCase = LoadCase.Create(document_0, YFyG2lm5m1f, loadNature.Id, LoadCaseCategory.Wind);
					list.Add(loadCase);
				}
				catch (Exception ex)
				{
					string_0 = "Khong the tao LoadCase '" + YFyG2lm5m1f + "' trong Revit: " + ex.Message;
					return false;
				}
			}
			dictionary2[key] = loadCase;
		}
		LineLoadType symbol = new FilteredElementCollector(document_0).OfClass(typeof(LineLoadType)).Cast<LineLoadType>().FirstOrDefault();
		HashSet<ElementId> hashSet = new HashSet<ElementId>(dictionary2.Values.Select((LoadCase c) => c.Id));
		foreach (LoadCase item2 in list)
		{
			if (item2.Name.StartsWith("Wind", StringComparison.OrdinalIgnoreCase) || item2.Name.StartsWith("W_", StringComparison.OrdinalIgnoreCase) || item2.Name.StartsWith("Gio", StringComparison.OrdinalIgnoreCase))
			{
				hashSet.Add(item2.Id);
			}
		}
		List<LineLoad> list2 = new FilteredElementCollector(document_0).OfClass(typeof(LineLoad)).Cast<LineLoad>().ToList();
		List<ElementId> list3 = new List<ElementId>();
		foreach (LineLoad item3 in list2)
		{
			ElementId elementId = item3.LoadCaseId;
			if (elementId == null || elementId == ElementId.InvalidElementId)
			{
				Parameter parameter = ((Element)item3).get_Parameter(BuiltInParameter.LOAD_CASE_ID);
				if (parameter != null && parameter.HasValue)
				{
					elementId = parameter.AsElementId();
				}
			}
			if (elementId != null && hashSet.Contains(elementId))
			{
				list3.Add(item3.Id);
			}
		}
		if (list3.Count > 0)
		{
			try
			{
				document_0.Delete(list3);
			}
			catch (Exception)
			{
			}
		}
		int num = 0;
		int num2 = 0;
		foreach (HtBeam beam in yju4XAN5B8vaWQyoLta7_0.Beams)
		{
			if (beam.RevitId <= 0 || beam.CaseLineLoads == null || beam.CaseLineLoads.Count == 0)
			{
				continue;
			}
			ElementId id = ElementIdCompat.KSInAEUoaV8(beam.RevitId);
			if (!(document_0.GetElement(id) is AnalyticalMember analyticalMember))
			{
				num2++;
				continue;
			}
			foreach (KeyValuePair<string, string> item4 in dictionary)
			{
				string key2 = item4.Key;
				string value5 = item4.Value;
				double value6 = 0.0;
				if ((!beam.CaseLineLoads.TryGetValue(value5, out value6) || !(Math.Abs(value6) >= 0.0001)) && (!beam.CaseLineLoads.TryGetValue(key2 switch
				{
					"X+" => "WindX+", 
					"X-" => "WindX-", 
					"Y+" => "WindY+", 
					_ => "WindY-", 
				}, out value6) || Math.Abs(value6) < 0.0001))
				{
					continue;
				}
				double num3 = UnitUtils.ConvertToInternalUnits(Math.Abs(value6), UnitTypeId.KilonewtonsPerMeter);
				XYZ forceVector = key2 switch
				{
					"X+" => new XYZ(num3, 0.0, 0.0), 
					"Y+" => new XYZ(0.0, num3, 0.0), 
					"X-" => new XYZ(0.0 - num3, 0.0, 0.0), 
					_ => new XYZ(0.0, 0.0 - num3, 0.0), 
				};
				try
				{
					LineLoad lineLoad = LineLoad.Create(document_0, analyticalMember.Id, forceVector, XYZ.Zero, symbol);
					if (lineLoad != null)
					{
						LoadCase loadCase2 = dictionary2[key2];
						lineLoad.LoadCaseId = loadCase2.Id;
						((Element)lineLoad).get_Parameter(BuiltInParameter.LOAD_CASE_ID)?.Set(loadCase2.Id);
						num++;
					}
				}
				catch (Exception)
				{
				}
			}
		}
		foreach (KeyValuePair<string, LoadCase> QyNG29AXwPX in dictionary2)
		{
			HtRevitLoadCase htRevitLoadCase = yju4XAN5B8vaWQyoLta7_0.RevitLoadCases.FirstOrDefault((HtRevitLoadCase c) => c.Name.Equals(QyNG29AXwPX.Value.Name, StringComparison.OrdinalIgnoreCase));
			if (htRevitLoadCase != null)
			{
				htRevitLoadCase.Id = QyNG29AXwPX.Value.Id.bqynAg4Pog4();
			}
		}
		string_0 = $"Da gan thanh cong {num} LineLoads tai gio vao So do tinh Revit (4 Cases).";
		if (num2 > 0)
		{
			string_0 += $" (Bo qua {num2} dam khong tim thay AnalyticalMember tuong ung).";
		}
		return true;
	}

	internal static bool c3bYhu6dkNkSO4Iun7wN()
	{
		return CnwHVN6dow2Vt5G8kyrB == null;
	}
}
