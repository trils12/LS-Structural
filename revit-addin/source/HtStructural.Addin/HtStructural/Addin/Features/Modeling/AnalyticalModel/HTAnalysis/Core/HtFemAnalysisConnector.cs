using System;
using System.Collections.Generic;
using System.Linq;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public class HtFemAnalysisConnector : IAnalysisConnector
{
	private readonly HtFemEngine UM8NZjWNyo3;

	internal static object jT39pT6EM2VKKeAjtria;

	public bool IsConnected
	{
		get
		{
			if (UM8NZjWNyo3 == null)
			{
				return false;
			}
			return UM8NZjWNyo3.Levels.Count > 0;
		}
	}

	public HtFemAnalysisConnector(HtFemEngine? yju4XAN5B8vaWQyoLta7_1 = null)
	{
		UM8NZjWNyo3 = yju4XAN5B8vaWQyoLta7_1 ?? HtAnalysisSession.IowN12jq6hx();
	}

	public string CrthhRp9b5u()
	{
		if (IsConnected)
		{
			if (!HtAnalysisSession.IsVisualActive)
			{
				return "HT-Analysis FEM Model";
			}
			return "HT-Analysis FEM (Active Window)";
		}
		return "Khong co du lieu FEM";
	}

	public List<WindStoryItem> TOyhhJZZlB8()
	{
		List<WindStoryItem> list = new List<WindStoryItem>();
		if (IsConnected)
		{
			List<HtStoryMass> list2 = ((UM8NZjWNyo3.StoryMasses != null && UM8NZjWNyo3.StoryMasses.Count > 0) ? UM8NZjWNyo3.StoryMasses : ModalAnalysisCalculator.vy7NuWTQ0GL(UM8NZjWNyo3));
			UM8NZjWNyo3.StoryMasses = list2;
			foreach (HtStoryMass item in list2)
			{
				list.Add(new WindStoryItem
				{
					StoryName = item.StoryName,
					Elevation = Math.Round(item.Elevation, 3),
					StoryHeight = Math.Round(item.StoryHeight, 3),
					Bx = Math.Round(item.Bx, 2),
					By = Math.Round(item.By, 2),
					CenterX = Math.Round(item.Xcm, 2),
					CenterY = Math.Round(item.Ycm, 2),
					IsIncluded = (item.Elevation > 0.01)
				});
			}
			list.Sort((WindStoryItem a, WindStoryItem b) => a.Elevation.CompareTo(b.Elevation));
			return list;
		}
		return list;
	}

	public List<ModalModeItem> ELrhhbZ2d4B()
	{
		List<ModalModeItem> list = new List<ModalModeItem>();
		if (IsConnected)
		{
			if (UM8NZjWNyo3.ModalResult == null || UM8NZjWNyo3.ModalResult.Modes == null || UM8NZjWNyo3.ModalResult.Modes.Count == 0)
			{
				List<HtStoryMass> list2 = ((UM8NZjWNyo3.StoryMasses != null && UM8NZjWNyo3.StoryMasses.Count > 0) ? UM8NZjWNyo3.StoryMasses : ModalAnalysisCalculator.vy7NuWTQ0GL(UM8NZjWNyo3));
				UM8NZjWNyo3.StoryMasses = list2;
				ModalAnalysisResult modalResult = ModalAnalysisCalculator.WStNu8M1nbE(list2, UM8NZjWNyo3);
				UM8NZjWNyo3.ModalResult = modalResult;
			}
			if (UM8NZjWNyo3.ModalResult?.Modes != null)
			{
				foreach (ModalModeItem mode in UM8NZjWNyo3.ModalResult.Modes)
				{
					list.Add(new ModalModeItem
					{
						ModeId = mode.ModeId,
						Period = mode.Period,
						Frequency = mode.Frequency,
						MassRatioX = mode.MassRatioX,
						MassRatioY = mode.MassRatioY,
						IsSelectedX = mode.IsSelectedX,
						IsSelectedY = mode.IsSelectedY
					});
				}
			}
			return list;
		}
		return list;
	}

	public (double, double) L25hhBy9eu3(string string_0)
	{
		if (!IsConnected || UM8NZjWNyo3.StoryMasses == null)
		{
			return (10.0, 6.0);
		}
		HtStoryMass htStoryMass = UM8NZjWNyo3.StoryMasses.FirstOrDefault((HtStoryMass s) => string.Equals(s.StoryName, string_0, StringComparison.OrdinalIgnoreCase));
		if (htStoryMass == null)
		{
			return (10.0, 6.0);
		}
		return (htStoryMass.Bx, htStoryMass.By);
	}

	public bool VtLhhQ1sZwT()
	{
		return true;
	}

	public List<(string, int)> I1Rhhho3W6F()
	{
		List<(string, int)> list = new List<(string, int)>();
		if (!IsConnected || UM8NZjWNyo3.RevitLoadCases == null || UM8NZjWNyo3.RevitLoadCases.Count <= 0)
		{
			list.Add(("DEAD", 1));
			list.Add(("LIVE", 2));
			list.Add(("WALL", 1));
			list.Add(("W_X", 3));
			list.Add(("W_Y", 3));
		}
		else
		{
			foreach (HtRevitLoadCase revitLoadCase in UM8NZjWNyo3.RevitLoadCases)
			{
				int item = 1;
				if (revitLoadCase.Nature == null || revitLoadCase.Nature.IndexOf("Live", StringComparison.OrdinalIgnoreCase) < 0)
				{
					if (revitLoadCase.Nature != null && (revitLoadCase.Nature.IndexOf("Wind", StringComparison.OrdinalIgnoreCase) >= 0 || revitLoadCase.Nature.IndexOf("Gio", StringComparison.OrdinalIgnoreCase) >= 0))
					{
						item = 3;
					}
				}
				else
				{
					item = 2;
				}
				list.Add((revitLoadCase.Name, item));
			}
		}
		return list;
	}

	public List<(string, string, double, double)> IN5hhGSLrEm()
	{
		List<(string, string, double, double)> list = new List<(string, string, double, double)>();
		if (IsConnected)
		{
			foreach (HtStoryMass item in UM8NZjWNyo3.StoryMasses ?? ModalAnalysisCalculator.vy7NuWTQ0GL(UM8NZjWNyo3))
			{
				list.Add((item.StoryName, "D1", item.Xcm, item.Ycm));
			}
			return list;
		}
		return list;
	}

	public List<string> MGFhwjNjj8e()
	{
		List<string> list = new List<string> { "BEAM_X_WINDWARD", "BEAM_X_LEEWARD", "BEAM_Y_WINDWARD", "BEAM_Y_LEEWARD" };
		if (UM8NZjWNyo3?.Beams != null)
		{
			foreach (string item in (from b in UM8NZjWNyo3.Beams
				where !string.IsNullOrEmpty(b.GroupName)
				select b.GroupName).Distinct().ToList())
			{
				if (!list.Contains(item))
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	public (bool, string) IeXhwN2sgqc(string string_0, List<(string, string, double, double, double, double)> list_0)
	{
		if (!IsConnected || UM8NZjWNyo3.StoryMasses == null)
		{
			return (false, "Mo hinh FEM chua duoc nap.");
		}
		foreach (var load in list_0)
		{
			HtStoryMass htStoryMass = UM8NZjWNyo3.StoryMasses.FirstOrDefault((HtStoryMass s) => string.Equals(s.StoryName, load.Item1, StringComparison.OrdinalIgnoreCase));
			if (htStoryMass != null)
			{
				if (!(Math.Abs(load.Item3) <= 0.001))
				{
					htStoryMass.Fx = Math.Abs(load.Item3);
				}
				if (Math.Abs(load.Item4) > 0.001)
				{
					htStoryMass.Fy = Math.Abs(load.Item4);
				}
			}
		}
		if (HTAnalysisViewModel.ActiveInstance != null)
		{
			HTAnalysisViewModel.ActiveInstance.F1XNpMQx4CC();
		}
		return (true, "Da gan thanh cong tai gio vao mo hinh FEM HT-Analysis.");
	}

	public (bool, string) omQhwcMivli(string string_0, List<(string, string, double, double, double, double)> list_0, string string_1, List<(string, string, double, double, double, double)> list_1)
	{
		if (!IsConnected || UM8NZjWNyo3.StoryMasses == null)
		{
			return (false, "Mo hinh FEM chua duoc nap.");
		}
		foreach (var lv3GL63uNf3 in list_0)
		{
			HtStoryMass htStoryMass = UM8NZjWNyo3.StoryMasses.FirstOrDefault((HtStoryMass s) => string.Equals(s.StoryName, lv3GL63uNf3.Item1, StringComparison.OrdinalIgnoreCase));
			if (htStoryMass != null && Math.Abs(lv3GL63uNf3.Item3) > 0.001)
			{
				htStoryMass.Fx = Math.Abs(lv3GL63uNf3.Item3);
			}
		}
		foreach (var S5vGLXOFpX3 in list_1)
		{
			HtStoryMass htStoryMass2 = UM8NZjWNyo3.StoryMasses.FirstOrDefault((HtStoryMass s) => string.Equals(s.StoryName, S5vGLXOFpX3.Item1, StringComparison.OrdinalIgnoreCase));
			if (htStoryMass2 != null && Math.Abs(S5vGLXOFpX3.Item4) > 0.001)
			{
				htStoryMass2.Fy = Math.Abs(S5vGLXOFpX3.Item4);
			}
		}
		if (HTAnalysisViewModel.ActiveInstance != null)
		{
			HTAnalysisViewModel.ActiveInstance.F1XNpMQx4CC();
		}
		return (true, "Da gan thanh cong tai gio User Wind vao mo hinh FEM HT-Analysis.");
	}

	public (int, int, List<string>) coAhwTvbZDu(string string_0, string string_1, int int_0, Dictionary<string, double> dictionary_0)
	{
		List<string> list = new List<string>();
		if (!IsConnected || UM8NZjWNyo3?.Beams == null)
		{
			list.Add("Mo hinh FEM chua duoc nap.");
			return (0, 0, list);
		}
		string B0vGL2rIbvc = "";
		if (string_0.IndexOf("X_WINDWARD", StringComparison.OrdinalIgnoreCase) >= 0 || string_0.IndexOf("X_DON", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			B0vGL2rIbvc = "X_Windward";
		}
		else if (string_0.IndexOf("X_LEEWARD", StringComparison.OrdinalIgnoreCase) >= 0 || string_0.IndexOf("X_HUT", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			B0vGL2rIbvc = "X_Leeward";
		}
		else if (string_0.IndexOf("Y_WINDWARD", StringComparison.OrdinalIgnoreCase) >= 0 || string_0.IndexOf("Y_DON", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			B0vGL2rIbvc = "Y_Windward";
		}
		else if (string_0.IndexOf("Y_LEEWARD", StringComparison.OrdinalIgnoreCase) >= 0 || string_0.IndexOf("Y_HUT", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			B0vGL2rIbvc = "Y_Leeward";
		}
		List<HtBeam> list2 = UM8NZjWNyo3.Beams.Where((HtBeam htBeam) =>
		{
			if ((!string.IsNullOrEmpty(B0vGL2rIbvc) && htBeam.WindBoundaryGroup.Equals(B0vGL2rIbvc, StringComparison.OrdinalIgnoreCase)) || (!string.IsNullOrEmpty(htBeam.GroupName) && htBeam.GroupName.Equals(string_0, StringComparison.OrdinalIgnoreCase)))
			{
				return true;
			}
			return !string.IsNullOrEmpty(htBeam.WindBoundaryGroup) && htBeam.WindBoundaryGroup.Equals(string_0, StringComparison.OrdinalIgnoreCase);
		}).ToList();
		if (list2.Count != 0)
		{
			int num = 0;
			List<HtStoryMass> source = UM8NZjWNyo3.StoryMasses ?? ModalAnalysisCalculator.vy7NuWTQ0GL(UM8NZjWNyo3);
			foreach (HtBeam b in list2)
			{
				HtStoryMass? htStoryMass = source.FirstOrDefault((HtStoryMass s) =>
				{
					if (s.StoryName.Equals(b.Story.ToString()))
					{
						return true;
					}
					return b.N1 != null && Math.Abs(b.N1.Z - s.Elevation) < 0.8;
				});
				object obj;
				if (htStoryMass != null)
				{
					obj = htStoryMass.StoryName;
					if (obj != null)
					{
						goto IL_00f6;
					}
				}
				else
				{
					obj = null;
				}
				obj = b.Story.ToString();
				goto IL_00f6;
				IL_00f6:
				string key = (string)obj;
				if (dictionary_0.TryGetValue(key, out var value))
				{
					b.CaseLineLoads[string_1] = Math.Round(value, 3);
					b.QTotal = b.QSelfWeight + b.QWall + b.QSlab;
					num++;
				}
			}
			HtFemAnalysisRunner.AwFN5nfovyq(UM8NZjWNyo3);
			if (HTAnalysisViewModel.ActiveInstance != null)
			{
				HTAnalysisViewModel.ActiveInstance.CkThwIcNTNH();
				HTAnalysisViewModel.ActiveInstance.zfYNFI1M0Ok();
			}
			return (num, list2.Count, list);
		}
		list.Add("Khong tim thay dam nao thuoc nhom '" + string_0 + "'.");
		return (0, 0, list);
	}

	public (int, int, string) hQlhw3L57pw(string string_0, string string_1)
	{
		if (!IsConnected || UM8NZjWNyo3?.Beams == null)
		{
			return (0, 0, "Mo hinh FEM chua duoc nap.");
		}
		string XQbGLS4U7Aj = "";
		if (string_0.IndexOf("X_WINDWARD", StringComparison.OrdinalIgnoreCase) < 0)
		{
			if (string_0.IndexOf("X_LEEWARD", StringComparison.OrdinalIgnoreCase) < 0)
			{
				if (string_0.IndexOf("Y_WINDWARD", StringComparison.OrdinalIgnoreCase) < 0)
				{
					if (string_0.IndexOf("Y_LEEWARD", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						XQbGLS4U7Aj = "Y_Leeward";
					}
				}
				else
				{
					XQbGLS4U7Aj = "Y_Windward";
				}
			}
			else
			{
				XQbGLS4U7Aj = "X_Leeward";
			}
		}
		else
		{
			XQbGLS4U7Aj = "X_Windward";
		}
		List<HtBeam> list = UM8NZjWNyo3.Beams.Where((HtBeam b) => (!string.IsNullOrEmpty(XQbGLS4U7Aj) && b.WindBoundaryGroup.Equals(XQbGLS4U7Aj, StringComparison.OrdinalIgnoreCase)) || (!string.IsNullOrEmpty(b.GroupName) && b.GroupName.Equals(string_0, StringComparison.OrdinalIgnoreCase)) || (!string.IsNullOrEmpty(b.WindBoundaryGroup) && b.WindBoundaryGroup.Equals(string_0, StringComparison.OrdinalIgnoreCase))).ToList();
		int num = 0;
		foreach (HtBeam item in list)
		{
			if (item.CaseLineLoads.Remove(string_1))
			{
				num++;
			}
		}
		HtFemAnalysisRunner.AwFN5nfovyq(UM8NZjWNyo3);
		if (HTAnalysisViewModel.ActiveInstance != null)
		{
			HTAnalysisViewModel.ActiveInstance.CkThwIcNTNH();
			HTAnalysisViewModel.ActiveInstance.zfYNFI1M0Ok();
		}
		return (num, list.Count, $"Da xoa tai {string_1} khoi {num} dam.");
	}

	public void Close()
	{
	}

	internal static bool LMxKvE6E9xA039uTafNu()
	{
		return jT39pT6EM2VKKeAjtria == null;
	}
}
