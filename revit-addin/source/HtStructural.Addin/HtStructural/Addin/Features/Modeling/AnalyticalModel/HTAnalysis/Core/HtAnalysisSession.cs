using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Threading;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public static class HtAnalysisSession
{
	private static HtFemEngine? CWeN15Kh6CC;

	private static object RFSVQt6Y0JtAU2SdNPFB;

	public static bool IsVisualActive
	{
		get
		{
			if (HTAnalysisViewModel.ActiveInstance != null)
			{
				try
				{
					Application current = Application.Current;
					Dispatcher val = ((current == null) ? null : ((DispatcherObject)current).Dispatcher);
					if (val != null)
					{
						if (!val.CheckAccess())
						{
							return val.Invoke<bool>((Func<bool>)(() => Application.Current.Windows.OfType<HTAnalysisWindow>().Any((HTAnalysisWindow w) => w.IsLoaded)));
						}
						return Application.Current.Windows.OfType<HTAnalysisWindow>().Any((HTAnalysisWindow w) => w.IsLoaded);
					}
					return HTAnalysisViewModel.ActiveInstance != null;
				}
				catch
				{
					return HTAnalysisViewModel.ActiveInstance != null;
				}
			}
			return false;
		}
	}

	public static HtFemEngine IowN12jq6hx()
	{
		if (HTAnalysisViewModel.ActiveInstance?.Engine == null)
		{
			return CWeN15Kh6CC ?? (CWeN15Kh6CC = new HtFemEngine());
		}
		return HTAnalysisViewModel.ActiveInstance.Engine;
	}

	public static HtFemEngine? tt3N1fxqAp9()
	{
		if (HTAnalysisViewModel.ActiveInstance?.Engine != null)
		{
			return HTAnalysisViewModel.ActiveInstance.Engine;
		}
		return CWeN15Kh6CC;
	}

	public static void T20N1I8wc0c()
	{
		if (HTAnalysisViewModel.ActiveInstance == null)
		{
			return;
		}
		try
		{
			Application current = Application.Current;
			if (current == null)
			{
				return;
			}
			Dispatcher dispatcher = ((DispatcherObject)current).Dispatcher;
			if (dispatcher != null)
			{
				dispatcher.InvokeAsync((Action)(() =>
				{
					HTAnalysisViewModel.ActiveInstance?.LuQNp6Z308o();
				}));
			}
		}
		catch
		{
		}
	}

	public static void O4PN1yfHtLE(UIApplication uiapplication_0)
	{
		if (!IsVisualActive)
		{
			o34N1Sw9EPX(uiapplication_0);
		}
	}

	public static void o34N1Sw9EPX(UIApplication uiapplication_0)
	{
		try
		{
			Application current = Application.Current;
			Dispatcher val = ((current == null) ? null : ((DispatcherObject)current).Dispatcher);
			Action action = () =>
			{
				Application current2 = Application.Current;
				HTAnalysisWindow hTAnalysisWindow = ((current2 == null) ? null : current2.Windows.OfType<HTAnalysisWindow>().FirstOrDefault());
				if (hTAnalysisWindow != null)
				{
					if (hTAnalysisWindow.WindowState == WindowState.Minimized)
					{
						hTAnalysisWindow.WindowState = WindowState.Normal;
					}
					hTAnalysisWindow.Activate();
				}
				else
				{
					HTAnalysisWindow hTAnalysisWindow2 = new HTAnalysisWindow(uiapplication_0?.ActiveUIDocument)
					{
						WindowStartupLocation = WindowStartupLocation.CenterScreen
					};
					if (CWeN15Kh6CC != null && (CWeN15Kh6CC.Nodes.Count > 0 || CWeN15Kh6CC.Beams.Count > 0 || CWeN15Kh6CC.Columns.Count > 0 || CWeN15Kh6CC.Slabs.Count > 0 || CWeN15Kh6CC.Walls.Count > 0 || CWeN15Kh6CC.NoneAreas.Count > 0 || CWeN15Kh6CC.Diaphragms.Count > 0 || CWeN15Kh6CC.StoryDiaphragmLoads.Count > 0 || CWeN15Kh6CC.Levels.Count > 0 || CWeN15Kh6CC.Grids.Count > 0))
					{
						SSPN1WCtAw9(CWeN15Kh6CC, hTAnalysisWindow2.ViewModel.Engine);
						hTAnalysisWindow2.ViewModel.LuQNp6Z308o();
					}
					nint num = uiapplication_0?.MainWindowHandle ?? IntPtr.Zero;
					if (num != IntPtr.Zero)
					{
						new WindowInteropHelper(hTAnalysisWindow2).Owner = num;
					}
					hTAnalysisWindow2.Show();
				}
			};
			if (val == null || val.CheckAccess())
			{
				action();
			}
			else
			{
				val.Invoke(action);
			}
		}
		catch (Exception ex)
		{
			string text = ((ex.InnerException != null) ? (ex.Message + "\n--> " + ex.InnerException.Message) : ex.Message);
			TaskDialog.Show("HT-Analysis Error", "Khong the mo cua so HT-Analysis:\n" + text);
		}
	}

	public static void SSPN1WCtAw9(HtFemEngine yju4XAN5B8vaWQyoLta7_1, HtFemEngine yju4XAN5B8vaWQyoLta7_2)
	{
		if (yju4XAN5B8vaWQyoLta7_1 == null || yju4XAN5B8vaWQyoLta7_2 == null || yju4XAN5B8vaWQyoLta7_1 == yju4XAN5B8vaWQyoLta7_2)
		{
			return;
		}
		yju4XAN5B8vaWQyoLta7_2.Materials.Clear();
		yju4XAN5B8vaWQyoLta7_2.Materials.AddRange(yju4XAN5B8vaWQyoLta7_1.Materials);
		yju4XAN5B8vaWQyoLta7_2.Sections.Clear();
		yju4XAN5B8vaWQyoLta7_2.Sections.AddRange(yju4XAN5B8vaWQyoLta7_1.Sections);
		yju4XAN5B8vaWQyoLta7_2.Nodes.Clear();
		yju4XAN5B8vaWQyoLta7_2.Nodes.AddRange(yju4XAN5B8vaWQyoLta7_1.Nodes);
		yju4XAN5B8vaWQyoLta7_2.Columns.Clear();
		yju4XAN5B8vaWQyoLta7_2.Columns.AddRange(yju4XAN5B8vaWQyoLta7_1.Columns);
		yju4XAN5B8vaWQyoLta7_2.Beams.Clear();
		yju4XAN5B8vaWQyoLta7_2.Beams.AddRange(yju4XAN5B8vaWQyoLta7_1.Beams);
		yju4XAN5B8vaWQyoLta7_2.Slabs.Clear();
		yju4XAN5B8vaWQyoLta7_2.Slabs.AddRange(yju4XAN5B8vaWQyoLta7_1.Slabs);
		yju4XAN5B8vaWQyoLta7_2.Walls.Clear();
		yju4XAN5B8vaWQyoLta7_2.Walls.AddRange(yju4XAN5B8vaWQyoLta7_1.Walls);
		yju4XAN5B8vaWQyoLta7_2.NoneAreas.Clear();
		yju4XAN5B8vaWQyoLta7_2.NoneAreas.AddRange(yju4XAN5B8vaWQyoLta7_1.NoneAreas);
		yju4XAN5B8vaWQyoLta7_2.Diaphragms.Clear();
		yju4XAN5B8vaWQyoLta7_2.Diaphragms.AddRange(yju4XAN5B8vaWQyoLta7_1.Diaphragms);
		yju4XAN5B8vaWQyoLta7_2.StoryDiaphragmLoads.Clear();
		yju4XAN5B8vaWQyoLta7_2.StoryDiaphragmLoads.AddRange(yju4XAN5B8vaWQyoLta7_1.StoryDiaphragmLoads);
		yju4XAN5B8vaWQyoLta7_2.PortalFrames.Clear();
		yju4XAN5B8vaWQyoLta7_2.PortalFrames.AddRange(yju4XAN5B8vaWQyoLta7_1.PortalFrames);
		yju4XAN5B8vaWQyoLta7_2.DesignStrips.Clear();
		yju4XAN5B8vaWQyoLta7_2.DesignStrips.AddRange(yju4XAN5B8vaWQyoLta7_1.DesignStrips);
		yju4XAN5B8vaWQyoLta7_2.ShellMesh.Clear();
		yju4XAN5B8vaWQyoLta7_2.ShellMesh.AddRange(yju4XAN5B8vaWQyoLta7_1.ShellMesh);
		yju4XAN5B8vaWQyoLta7_2.Levels.Clear();
		yju4XAN5B8vaWQyoLta7_2.Levels.AddRange(yju4XAN5B8vaWQyoLta7_1.Levels);
		yju4XAN5B8vaWQyoLta7_2.Grids.Clear();
		yju4XAN5B8vaWQyoLta7_2.Grids.AddRange(yju4XAN5B8vaWQyoLta7_1.Grids);
		yju4XAN5B8vaWQyoLta7_2.RevitLoadCases.Clear();
		yju4XAN5B8vaWQyoLta7_2.RevitLoadCases.AddRange(yju4XAN5B8vaWQyoLta7_1.RevitLoadCases);
		yju4XAN5B8vaWQyoLta7_2.RevitCombinations.Clear();
		yju4XAN5B8vaWQyoLta7_2.RevitCombinations.AddRange(yju4XAN5B8vaWQyoLta7_1.RevitCombinations);
		yju4XAN5B8vaWQyoLta7_2.PhysicalBeams.Clear();
		yju4XAN5B8vaWQyoLta7_2.PhysicalBeams.AddRange(yju4XAN5B8vaWQyoLta7_1.PhysicalBeams);
		yju4XAN5B8vaWQyoLta7_2.PhysicalColumns.Clear();
		yju4XAN5B8vaWQyoLta7_2.PhysicalColumns.AddRange(yju4XAN5B8vaWQyoLta7_1.PhysicalColumns);
		yju4XAN5B8vaWQyoLta7_2.StoryMasses = new List<HtStoryMass>(yju4XAN5B8vaWQyoLta7_1.StoryMasses ?? new List<HtStoryMass>());
		yju4XAN5B8vaWQyoLta7_2.WindResult = yju4XAN5B8vaWQyoLta7_1.WindResult;
		yju4XAN5B8vaWQyoLta7_2.ModalResult = yju4XAN5B8vaWQyoLta7_1.ModalResult;
		yju4XAN5B8vaWQyoLta7_2.FoundationEngine = yju4XAN5B8vaWQyoLta7_1.FoundationEngine;
		yju4XAN5B8vaWQyoLta7_2.SlabDistributionMode = yju4XAN5B8vaWQyoLta7_1.SlabDistributionMode;
		yju4XAN5B8vaWQyoLta7_2.SlabRebarConfig = yju4XAN5B8vaWQyoLta7_1.SlabRebarConfig;
		yju4XAN5B8vaWQyoLta7_2.MeshSize = yju4XAN5B8vaWQyoLta7_1.MeshSize;
		yju4XAN5B8vaWQyoLta7_2.MeshMethod = yju4XAN5B8vaWQyoLta7_1.MeshMethod;
		yju4XAN5B8vaWQyoLta7_2.MeshOrthogonalBay = yju4XAN5B8vaWQyoLta7_1.MeshOrthogonalBay;
		yju4XAN5B8vaWQyoLta7_2.MeshUseEmitters = yju4XAN5B8vaWQyoLta7_1.MeshUseEmitters;
		yju4XAN5B8vaWQyoLta7_2.MeshEmitterH0 = yju4XAN5B8vaWQyoLta7_1.MeshEmitterH0;
		yju4XAN5B8vaWQyoLta7_2.MeshGrowthQ = yju4XAN5B8vaWQyoLta7_1.MeshGrowthQ;
		yju4XAN5B8vaWQyoLta7_2.MeshPreferQuad = yju4XAN5B8vaWQyoLta7_1.MeshPreferQuad;
		yju4XAN5B8vaWQyoLta7_2.MeshConforming = yju4XAN5B8vaWQyoLta7_1.MeshConforming;
		yju4XAN5B8vaWQyoLta7_2.MeshSmoothing = yju4XAN5B8vaWQyoLta7_1.MeshSmoothing;
		yju4XAN5B8vaWQyoLta7_2.IsBenchmarkModel = yju4XAN5B8vaWQyoLta7_1.IsBenchmarkModel;
		yju4XAN5B8vaWQyoLta7_2.WyaN5hvxMNv();
		foreach (KeyValuePair<string, HtCaseResultSnapshot> item in yju4XAN5B8vaWQyoLta7_1.CaseResultsCache)
		{
			yju4XAN5B8vaWQyoLta7_2.CaseResultsCache[item.Key] = item.Value;
		}
		yju4XAN5B8vaWQyoLta7_2.FemModel = yju4XAN5B8vaWQyoLta7_1.FemModel;
	}

	public static void KN4N18SCBlT()
	{
		CWeN15Kh6CC = new HtFemEngine();
	}

	internal static bool jtuZGJ6Y2HAk7jb3b62w()
	{
		return RFSVQt6Y0JtAU2SdNPFB == null;
	}
}
