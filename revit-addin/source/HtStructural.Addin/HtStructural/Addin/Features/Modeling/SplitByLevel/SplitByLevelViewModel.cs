using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Windows.Threading;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Modeling.SteelConnection;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.SplitByLevel;

public sealed class SplitByLevelViewModel : ObservableObject
{
	private readonly UIApplication NpdlBVkHvNn;

	private readonly SplitByLevelHandler HDZlBnDLom2;

	private readonly ExternalEvent w7QlBsq1nyb;

	private readonly DispatcherTimer YsclBHPOFLj;

	private readonly ISplitByLevelStrategy NV0lBUMKl3N;

	private List<ElementId> J38lBLbBT5y = new List<ElementId>();

	private List<SplitElementPlan> vUolBCQP87P = new List<SplitElementPlan>();

	[CompilerGenerated]
	private Action? LOulBifmOfS;

	[CompilerGenerated]
	private Action? XKPlBe9O8AB;

	[CompilerGenerated]
	private Action? nEolBlevF0C;

	[CompilerGenerated]
	private readonly ObservableCollection<SplitLevelItem> gxRlBMCUY1P = new ObservableCollection<SplitLevelItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<SplitPlanRow> IqqlB9j7Xac = new ObservableCollection<SplitPlanRow>();

	[CompilerGenerated]
	private readonly ICommand amOlBxWCj5N;

	[CompilerGenerated]
	private readonly ICommand zjTlBmjU1k9;

	[CompilerGenerated]
	private readonly ICommand Dn0lBjg1tPr;

	[CompilerGenerated]
	private readonly ICommand LlmlBN5cDHa;

	[CompilerGenerated]
	private readonly ICommand iDalBch4Nor;

	[CompilerGenerated]
	private readonly ICommand Tu7lBTdlHfH;

	[CompilerGenerated]
	private readonly ICommand hP3lB3ExyiM;

	[CompilerGenerated]
	private readonly ICommand HfdlBZMxWTt;

	[CompilerGenerated]
	private readonly ICommand wkrlBP4g4vv;

	private int qMtlBR8imWD;

	private bool W8UlBJCW9mt;

	private bool UNclBD9bKmJ;

	private string T7IlBbAQk6J = string.Empty;

	private int AMwlBvRWE3i;

	private int tjqlBBxyhD2 = 1;

	private bool BQ7lBGNUtkv = true;

	private string SJmlBh8ylJD = string.Empty;

	private bool NJalBwRMgGp;

	private int qJPlBQGkOpy;

	internal static object nPwUW1QwWGgyKUW9WoA9;

	public Action? HideWindow
	{
		[CompilerGenerated]
		get
		{
			return LOulBifmOfS;
		}
		[CompilerGenerated]
		set
		{
			LOulBifmOfS = value;
		}
	}

	public Action? ShowWindow
	{
		[CompilerGenerated]
		get
		{
			return XKPlBe9O8AB;
		}
		[CompilerGenerated]
		set
		{
			XKPlBe9O8AB = value;
		}
	}

	public Action? CloseWindow
	{
		[CompilerGenerated]
		get
		{
			return nEolBlevF0C;
		}
		[CompilerGenerated]
		set
		{
			nEolBlevF0C = value;
		}
	}

	public string TabHeader => NV0lBUMKl3N.TabHeader;

	public string PickButtonText => NV0lBUMKl3N.PickButtonText;

	public string AllInViewButtonText => NV0lBUMKl3N.AllInViewButtonText;

	public string SelectedCountLabel => string.Format(NV0lBUMKl3N.SelectedCountFormat, J38lBLbBT5y.Count);

	public string SelectedLevelsLabel => string.Format(ModelingStrings.SplitColumnByLevel_LblSelectedLevels, Enumerable.Count(Levels, (SplitLevelItem l) => l.IsSelected), Levels.Count);

	public ObservableCollection<SplitLevelItem> Levels
	{
		[CompilerGenerated]
		get
		{
			return gxRlBMCUY1P;
		}
	}

	public ObservableCollection<SplitPlanRow> PlanRows
	{
		[CompilerGenerated]
		get
		{
			return IqqlB9j7Xac;
		}
	}

	public ICommand PickCommand
	{
		[CompilerGenerated]
		get
		{
			return amOlBxWCj5N;
		}
	}

	public ICommand UseSelectionCommand
	{
		[CompilerGenerated]
		get
		{
			return zjTlBmjU1k9;
		}
	}

	public ICommand AllInViewCommand
	{
		[CompilerGenerated]
		get
		{
			return Dn0lBjg1tPr;
		}
	}

	public ICommand SelectAllLevelsCommand
	{
		[CompilerGenerated]
		get
		{
			return LlmlBN5cDHa;
		}
	}

	public ICommand ClearLevelsCommand
	{
		[CompilerGenerated]
		get
		{
			return iDalBch4Nor;
		}
	}

	public ICommand ExecuteCommand
	{
		[CompilerGenerated]
		get
		{
			return Tu7lBTdlHfH;
		}
	}

	public ICommand CancelCommand
	{
		[CompilerGenerated]
		get
		{
			return hP3lB3ExyiM;
		}
	}

	public ICommand CloseCommand
	{
		[CompilerGenerated]
		get
		{
			return HfdlBZMxWTt;
		}
	}

	public ICommand SelectAttachedCommand
	{
		[CompilerGenerated]
		get
		{
			return wkrlBP4g4vv;
		}
	}

	public int AttachedCount
	{
		get
		{
			return qMtlBR8imWD;
		}
		private set
		{
			qMtlBR8imWD = value;
			OnPropertyChanged("AttachedCount");
			OnPropertyChanged("HasAttached");
			OnPropertyChanged("AttachedLabel");
			CommandManager.InvalidateRequerySuggested();
		}
	}

	public bool HasAttached => qMtlBR8imWD > 0;

	public string AttachedLabel => string.Format(ModelingStrings.SplitColumnByLevel_BtnSelectAttached, qMtlBR8imWD);

	public bool IsRunning
	{
		get
		{
			return W8UlBJCW9mt;
		}
		private set
		{
			W8UlBJCW9mt = value;
			OnPropertyChanged("IsRunning");
			OnPropertyChanged("IsIdle");
			CommandManager.InvalidateRequerySuggested();
		}
	}

	public bool IsIdle => !W8UlBJCW9mt;

	public bool CancelRequested
	{
		get
		{
			return UNclBD9bKmJ;
		}
		private set
		{
			UNclBD9bKmJ = value;
			OnPropertyChanged("CancelRequested");
			CommandManager.InvalidateRequerySuggested();
		}
	}

	public string StatusMessage
	{
		get
		{
			return T7IlBbAQk6J;
		}
		private set
		{
			T7IlBbAQk6J = value;
			OnPropertyChanged("StatusMessage");
		}
	}

	public int ProgressCurrent
	{
		get
		{
			return AMwlBvRWE3i;
		}
		private set
		{
			AMwlBvRWE3i = value;
			OnPropertyChanged("ProgressCurrent");
		}
	}

	public int ProgressTotal
	{
		get
		{
			return tjqlBBxyhD2;
		}
		private set
		{
			tjqlBBxyhD2 = ((value <= 0) ? 1 : value);
			OnPropertyChanged("ProgressTotal");
		}
	}

	public bool CountDependents
	{
		get
		{
			return BQ7lBGNUtkv;
		}
		set
		{
			BQ7lBGNUtkv = value;
			OnPropertyChanged("CountDependents");
			tyGlvbLESuH();
		}
	}

	public string CutOffsetText
	{
		get
		{
			return SJmlBh8ylJD;
		}
		set
		{
			SJmlBh8ylJD = value;
			OnPropertyChanged("CutOffsetText");
			tyGlvbLESuH();
		}
	}

	private double? CutOffsetOverrideFt
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(SJmlBh8ylJD))
			{
				if (!double.TryParse(SJmlBh8ylJD.Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
				{
					return null;
				}
				return result / 304.8;
			}
			return null;
		}
	}

	public bool CountDimensions
	{
		get
		{
			return NJalBwRMgGp;
		}
		set
		{
			NJalBwRMgGp = value;
			OnPropertyChanged("CountDimensions");
			tyGlvbLESuH();
		}
	}

	public int SplittableCount
	{
		get
		{
			return qJPlBQGkOpy;
		}
		private set
		{
			qJPlBQGkOpy = value;
			OnPropertyChanged("SplittableCount");
			CommandManager.InvalidateRequerySuggested();
		}
	}

	internal SplitByLevelViewModel(UIApplication uiapplication_1, ISplitByLevelStrategy iSplitByLevelStrategy_1, SplitByLevelHandler splitByLevelHandler_1, ExternalEvent externalEvent_1)
	{
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Expected Obj, but got Unknown
		NpdlBVkHvNn = uiapplication_1;
		NV0lBUMKl3N = iSplitByLevelStrategy_1;
		HDZlBnDLom2 = splitByLevelHandler_1;
		w7QlBsq1nyb = externalEvent_1;
		amOlBxWCj5N = new RelayCommand((object object_2) =>
		{
			YwHlvPAowiS();
		}, (object object_2) => !IsRunning);
		zjTlBmjU1k9 = new RelayCommand((object object_2) =>
		{
			BcAlvRk2wwK();
		}, (object object_2) => !IsRunning);
		Dn0lBjg1tPr = new RelayCommand((object object_2) =>
		{
			fABlvJT3W8r();
		}, (object object_2) => !IsRunning);
		LlmlBN5cDHa = new RelayCommand((object object_2) =>
		{
			rgXlvZJManE(bool_4: true);
		}, (object object_2) => !IsRunning);
		iDalBch4Nor = new RelayCommand((object object_2) =>
		{
			rgXlvZJManE(bool_4: false);
		}, (object object_2) => !IsRunning);
		Tu7lBTdlHfH = new RelayCommand((object object_2) =>
		{
			yLqlvXqtii7();
		}, (object object_2) => !IsRunning && SplittableCount > 0);
		hP3lB3ExyiM = new RelayCommand((object object_2) =>
		{
			CancelRequested = true;
		}, (object object_2) => IsRunning && !CancelRequested);
		HfdlBZMxWTt = new RelayCommand((object object_2) =>
		{
			CloseWindow?.Invoke();
		}, (object object_2) => !IsRunning);
		wkrlBP4g4vv = new RelayCommand((object object_2) =>
		{
			lnklvNR8pJd();
		}, (object object_2) => !IsRunning && AttachedCount > 0);
		YsclBHPOFLj = new DispatcherTimer
		{
			Interval = TimeSpan.FromMilliseconds(150.0)
		};
		YsclBHPOFLj.Tick += (object? sender, EventArgs e) =>
		{
			YsclBHPOFLj.Stop();
			uptlvvPTyNi();
		};
		BvYlvTRqKGH();
		StatusMessage = ModelingStrings.SplitColumnByLevel_MsgPickFirst;
	}

	private void lnklvNR8pJd()
	{
		JOdlvcHB4Au((UIApplication uiapplication_1) =>
		{
			UIDocument activeUIDocument = uiapplication_1.ActiveUIDocument;
			if (activeUIDocument != null)
			{
				List<ElementId> list = (from p in vUolBCQP87P
					where p.Skip == SplitSkipReason.Attached
					select p.ElementId).ToList();
				if (list.Count != 0)
				{
					activeUIDocument.Selection.SetElementIds(list);
					activeUIDocument.ShowElements(list);
					StatusMessage = string.Format(ModelingStrings.SplitColumnByLevel_MsgDetachHint, list.Count);
				}
			}
		});
	}

	private void JOdlvcHB4Au(Action<UIApplication> action_3)
	{
		HDZlBnDLom2.r9jlDvDL9H3(action_3);
		w7QlBsq1nyb.Raise();
	}

	private void BvYlvTRqKGH()
	{
		Document document = NpdlBVkHvNn?.ActiveUIDocument?.Document;
		if (document != null)
		{
			List<Level> list = (from Level l in new FilteredElementCollector(document).OfClass(typeof(Level))
				orderby l.Elevation
				select l).ToList();
			Levels.Clear();
			for (int num = 0; num < list.Count; num++)
			{
				Level level = list[num];
				bool isDuplicateElevation = (num > 0 && !(Math.Abs(level.Elevation - list[num - 1].Elevation) >= 0.0032808398950131233)) || (num < list.Count - 1 && Math.Abs(level.Elevation - list[num + 1].Elevation) < 0.0032808398950131233);
				Levels.Add(new SplitLevelItem
				{
					LevelId = level.Id,
					LevelName = level.Name,
					Elevation = level.Elevation,
					IsDuplicateElevation = isDuplicateElevation,
					SelectionChanged = VNnlv3dtyhj
				});
			}
			OnPropertyChanged("SelectedLevelsLabel");
		}
	}

	private void VNnlv3dtyhj()
	{
		OnPropertyChanged("SelectedLevelsLabel");
		tyGlvbLESuH();
	}

	private void rgXlvZJManE(bool bool_4)
	{
		foreach (SplitLevelItem level in Levels)
		{
			level.IsSelected = bool_4;
		}
		OnPropertyChanged("SelectedLevelsLabel");
		tyGlvbLESuH();
	}

	private void YwHlvPAowiS()
	{
		JOdlvcHB4Au((UIApplication uiapplication_1) =>
		{
			UIDocument activeUIDocument = uiapplication_1.ActiveUIDocument;
			if (activeUIDocument != null)
			{
				try
				{
					HideWindow?.Invoke();
					SelectionPromptBanner.Show(NV0lBUMKl3N.GuideTitle, NV0lBUMKl3N.GuideInstruction);
					IList<Reference> source = activeUIDocument.Selection.PickObjects(ObjectType.Element, NV0lBUMKl3N.Ho7hG6ZPRAX(), NV0lBUMKl3N.GuideInstruction);
					J38lBLbBT5y = source.Select((Reference r) => r.ElementId).ToList();
				}
				catch (Autodesk.Revit.Exceptions.OperationCanceledException)
				{
				}
				catch (Exception ex2)
				{
					LogHelper.dJPnYzDI6v1("SplitByLevel: loi khi PickObjects", ex2);
				}
				finally
				{
					SelectionPromptBanner.kgo9bEPQU1();
					ShowWindow?.Invoke();
				}
				OnPropertyChanged("SelectedCountLabel");
				y90lvBt0HBQ(activeUIDocument.Document);
			}
		});
	}

	private void BcAlvRk2wwK()
	{
		JOdlvcHB4Au((UIApplication uiapplication_1) =>
		{
			UIDocument activeUIDocument = uiapplication_1.ActiveUIDocument;
			if (activeUIDocument != null)
			{
				Document GFWJGLwKj23 = activeUIDocument.Document;
				J38lBLbBT5y = (from id in activeUIDocument.Selection.GetElementIds()
					where WXklvDpxd0P(GFWJGLwKj23, id)
					select id).ToList();
				OnPropertyChanged("SelectedCountLabel");
				y90lvBt0HBQ(GFWJGLwKj23);
			}
		});
	}

	private void fABlvJT3W8r()
	{
		JOdlvcHB4Au((UIApplication uiapplication_1) =>
		{
			UIDocument activeUIDocument = uiapplication_1.ActiveUIDocument;
			if (activeUIDocument != null)
			{
				Document document = activeUIDocument.Document;
				J38lBLbBT5y = new FilteredElementCollector(document, document.ActiveView.Id).OfCategory(NV0lBUMKl3N.Category).WhereElementIsNotElementType().ToElementIds()
					.ToList();
				OnPropertyChanged("SelectedCountLabel");
				y90lvBt0HBQ(document);
			}
		});
	}

	private bool WXklvDpxd0P(Document document_0, ElementId elementId_0)
	{
		Element element = document_0.GetElement(elementId_0);
		if (element?.Category != null)
		{
			return element.Category.Id.bqynAg4Pog4() == (int)NV0lBUMKl3N.Category;
		}
		return false;
	}

	private void tyGlvbLESuH()
	{
		if (!IsRunning)
		{
			YsclBHPOFLj.Stop();
			YsclBHPOFLj.Start();
		}
	}

	private void uptlvvPTyNi()
	{
		if (J38lBLbBT5y.Count != 0)
		{
			JOdlvcHB4Au((UIApplication uiapplication_1) =>
			{
				Document document = uiapplication_1.ActiveUIDocument?.Document;
				if (document != null)
				{
					y90lvBt0HBQ(document);
				}
			});
		}
		else
		{
			PlanRows.Clear();
			vUolBCQP87P = new List<SplitElementPlan>();
			SplittableCount = 0;
			StatusMessage = ModelingStrings.SplitColumnByLevel_MsgPickFirst;
		}
	}

	private void y90lvBt0HBQ(Document document_0)
	{
		List<ElementId> ilist_ = (from l in Levels
			where l.IsSelected
			select l.LevelId).ToList();
		DependentElementSnapshot dependents = ((!CountDependents && !CountDimensions) ? DependentElementSnapshot.KlmlbP8kXyB : DependentElementSnapshot.rOvlbc3Khap(document_0, CountDependents, CountDimensions));
		vUolBCQP87P = SplitByLevelEngine.as5lb7oBUG4(document_0, NV0lBUMKl3N, J38lBLbBT5y, ilist_, dependents, CountDependents, CutOffsetOverrideFt);
		PlanRows.Clear();
		foreach (SplitElementPlan item in vUolBCQP87P)
		{
			PlanRows.Add(DJtlvh7HtH2(item));
		}
		SplittableCount = Enumerable.Count(vUolBCQP87P, (SplitElementPlan p) => p.CanSplit);
		AttachedCount = Enumerable.Count(vUolBCQP87P, (SplitElementPlan p) => p.Skip == SplitSkipReason.Attached);
		int num = vUolBCQP87P.Count - SplittableCount;
		int num2 = ((vUolBCQP87P.Count > 0) ? vUolBCQP87P.Max((SplitElementPlan p) => p.MergedDuplicateLevels) : 0);
		bool flag = vUolBCQP87P.Any((SplitElementPlan p) =>
		{
			if (!p.CanSplit)
			{
				return false;
			}
			return p.RebarCount > 0 || p.TagCount > 0 || p.DimensionCount > 0;
		});
		int num3 = Enumerable.Count(vUolBCQP87P, (SplitElementPlan p) => p.CanSplit && GLAlvGjhWwb(p));
		List<string> list = new List<string> { string.Format(ModelingStrings.SplitColumnByLevel_MsgPreview, SplittableCount, num) };
		if (flag)
		{
			list.Add(ModelingStrings.SplitColumnByLevel_MsgDependentsKept);
		}
		if (num3 > 0)
		{
			list.Add(string.Format(ModelingStrings.SplitColumnByLevel_MsgInsertsWarning, num3));
		}
		if (num2 > 0)
		{
			list.Add(string.Format(ModelingStrings.SplitColumnByLevel_MsgDuplicateElev, num2));
		}
		StatusMessage = string.Join("  •  ", list);
		SplitByLevelDiagnosticLogger.sIflD3Pcyx1("PREVIEW ids", string.Join(", ", J38lBLbBT5y.Select((ElementId id) => id.ToString())));
		LogHelper.Log($"SplitByLevel.BuildPreview [{NV0lBUMKl3N.Category}]: {vUolBCQP87P.Count} cau kien, {SplittableCount} chia duoc, bo qua xien={Enumerable.Count(vUolBCQP87P, (SplitElementPlan p) => p.Skip == SplitSkipReason.Slanted)}, gon1tang={Enumerable.Count(vUolBCQP87P, (SplitElementPlan p) => p.Skip == SplitSkipReason.NoCutLevel)}, caodo={Enumerable.Count(vUolBCQP87P, (SplitElementPlan p) => p.Skip == SplitSkipReason.InvalidElevation)}, khoa={Enumerable.Count(vUolBCQP87P, (SplitElementPlan p) => p.Skip == SplitSkipReason.ReadOnlyParameters)}, curtain={Enumerable.Count(vUolBCQP87P, (SplitElementPlan p) => p.Skip == SplitSkipReason.CurtainWall)}, stacked={Enumerable.Count(vUolBCQP87P, (SplitElementPlan p) => p.Skip == SplitSkipReason.StackedWall)}");
	}

	private static bool GLAlvGjhWwb(SplitElementPlan splitElementPlan_0)
	{
		if (splitElementPlan_0.InsertCount <= 0)
		{
			return false;
		}
		return splitElementPlan_0.CutElevations.Count > 0;
	}

	private SplitPlanRow DJtlvh7HtH2(SplitElementPlan splitElementPlan_0)
	{
		return new SplitPlanRow
		{
			ElementIdValue = splitElementPlan_0.ElementIdValue,
			Mark = (string.IsNullOrEmpty(splitElementPlan_0.Mark) ? "—" : splitElementPlan_0.Mark),
			TypeName = splitElementPlan_0.TypeName,
			CurrentRange = KfslvwbINbo(splitElementPlan_0),
			SegmentCountText = ((!splitElementPlan_0.CanSplit) ? "—" : splitElementPlan_0.SegmentCount.ToString()),
			DependentSummary = ixUlv6WZmfA(splitElementPlan_0),
			StatusText = TXtlvrJbgYG(splitElementPlan_0),
			IsSkipped = !splitElementPlan_0.CanSplit
		};
	}

	private static string KfslvwbINbo(SplitElementPlan splitElementPlan_0)
	{
		if (string.IsNullOrEmpty(splitElementPlan_0.BaseLevelName))
		{
			return "—";
		}
		string text = $"{splitElementPlan_0.BaseLevelName} ({vQVlvQWh8GK(splitElementPlan_0.BaseOffset)}) → {splitElementPlan_0.TopLevelName} ({vQVlvQWh8GK(splitElementPlan_0.TopOffset)})";
		if (splitElementPlan_0.CanSplit && Math.Abs(splitElementPlan_0.CutOffset) > 1E-09)
		{
			text = text + "   [cắt " + vQVlvQWh8GK(splitElementPlan_0.CutOffset) + "]";
		}
		return text;
	}

	private static string vQVlvQWh8GK(double double_0)
	{
		double num = double_0 * 304.8;
		return ((num < 0.0) ? "" : "+") + num.ToString("F0");
	}

	private static string ixUlv6WZmfA(SplitElementPlan splitElementPlan_0)
	{
		List<string> list = new List<string>();
		if (splitElementPlan_0.RebarCount > 0)
		{
			list.Add($"{splitElementPlan_0.RebarCount} thép");
		}
		if (splitElementPlan_0.TagCount > 0)
		{
			list.Add($"{splitElementPlan_0.TagCount} tag");
		}
		if (splitElementPlan_0.DimensionCount > 0)
		{
			list.Add($"{splitElementPlan_0.DimensionCount} dim");
		}
		if (splitElementPlan_0.InsertCount > 0)
		{
			list.Add($"{splitElementPlan_0.InsertCount} cửa/lỗ");
		}
		if (list.Count == 0)
		{
			return "—";
		}
		return string.Join(", ", list);
	}

	private static string TXtlvrJbgYG(SplitElementPlan splitElementPlan_0)
	{
		switch (splitElementPlan_0.Skip)
		{
		case SplitSkipReason.Attached:
			return ModelingStrings.SplitColumnByLevel_StatusSkipAttached;
		default:
			return string.Format(ModelingStrings.SplitColumnByLevel_StatusWillSplit, splitElementPlan_0.SegmentCount);
		case SplitSkipReason.Slanted:
			return ModelingStrings.SplitColumnByLevel_StatusSkipSlanted;
		case SplitSkipReason.NoBaseLevel:
		case SplitSkipReason.NoTopConstraint:
			return ModelingStrings.SplitColumnByLevel_StatusSkipNoConstraint;
		case SplitSkipReason.InvalidElevation:
			return ModelingStrings.SplitColumnByLevel_StatusSkipBadElev;
		case SplitSkipReason.NoCutLevel:
			return ModelingStrings.SplitColumnByLevel_StatusSkipSingle;
		case SplitSkipReason.ReadOnlyParameters:
			return ModelingStrings.SplitColumnByLevel_StatusSkipReadOnly;
		case SplitSkipReason.CurtainWall:
			return ModelingStrings.SplitColumnByLevel_StatusSkipCurtain;
		case SplitSkipReason.StackedWall:
			return ModelingStrings.SplitColumnByLevel_StatusSkipStacked;
		case SplitSkipReason.ProfileEdited:
			return ModelingStrings.SplitColumnByLevel_StatusSkipProfile;
		}
	}

	private void yLqlvXqtii7()
	{
		if (IsRunning)
		{
			return;
		}
		IsRunning = true;
		CancelRequested = false;
		ProgressCurrent = 0;
		ProgressTotal = 1;
		StatusMessage = ModelingStrings.SplitColumnByLevel_MsgStarting;
		JOdlvcHB4Au((UIApplication uiapplication_1) =>
		{
			SplitByLevelResult splitByLevelResult2 = null;
			try
			{
				Document document = uiapplication_1.ActiveUIDocument?.Document;
				if (document != null)
				{
					y90lvBt0HBQ(document);
					splitByLevelResult2 = SplitByLevelEngine.oRElbgkNZy7(document, NV0lBUMKl3N, vUolBCQP87P, (int int_4, int int_5, string string_2) =>
					{
						ProgressCurrent = int_4;
						ProgressTotal = int_5;
						StatusMessage = string_2;
						SplitByLevelEngine.DFSlbFIFY0A();
					}, () => CancelRequested);
				}
			}
			catch (Exception ex)
			{
				LogHelper.dJPnYzDI6v1("SplitByLevel: loi khi thuc hien chia", ex);
				SplitByLevelDiagnosticLogger.BrBlDTbJ0pK("CAUGHT trong ExecuteSplit", ex);
				StatusMessage = string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message);
			}
			finally
			{
				IsRunning = false;
				CancelRequested = false;
				ProgressCurrent = 0;
				if (splitByLevelResult2 != null)
				{
					skSlv0C3hKM(splitByLevelResult2);
				}
				Document document2 = uiapplication_1.ActiveUIDocument?.Document;
				if (document2 != null && splitByLevelResult2 != null && !splitByLevelResult2.Cancelled && splitByLevelResult2.ElementsProcessed > 0)
				{
					string statusMessage = StatusMessage;
					y90lvBt0HBQ(document2);
					StatusMessage = statusMessage;
				}
			}
		});
	}

	private void skSlv0C3hKM(SplitByLevelResult splitByLevelResult_0)
	{
		if (!splitByLevelResult_0.Cancelled)
		{
			if (!splitByLevelResult_0.AbortedToPreventDeletion)
			{
				foreach (SplitPlanRow planRow in PlanRows)
				{
					if (!splitByLevelResult_0.FailureReasons.TryGetValue(planRow.ElementIdValue, out var value))
					{
						if (splitByLevelResult_0.SegmentsPerElement.TryGetValue(planRow.ElementIdValue, out var value2))
						{
							planRow.StatusText = string.Format(ModelingStrings.SplitColumnByLevel_StatusDone, value2);
						}
					}
					else
					{
						planRow.StatusText = string.Format(Strings.Common_Msg_ErrorPrefix, value);
						planRow.IsSkipped = true;
					}
				}
				StatusMessage = string.Format(ModelingStrings.SplitColumnByLevel_MsgSummary, splitByLevelResult_0.ElementsProcessed, splitByLevelResult_0.SegmentsCreated, splitByLevelResult_0.ElementsSkipped, splitByLevelResult_0.ElementsFailed, splitByLevelResult_0.ElapsedMs);
				if (splitByLevelResult_0.DeletedAnnotationsCount > 0)
				{
					StatusMessage += $" (đã tự động dọn dẹp {splitByLevelResult_0.DeletedAnnotationsCount} dim mất tham chiếu)";
				}
				if (splitByLevelResult_0.Errors.Count > 0)
				{
					LogHelper.WjZndVAcK3k("SplitByLevel: " + string.Join(" | ", splitByLevelResult_0.Errors.Take(20)));
				}
				return;
			}
			string text = ((splitByLevelResult_0.Errors.Count > 0) ? splitByLevelResult_0.Errors[0] : string.Empty);
			string text2 = (splitByLevelResult_0.InvolvedDeletion ? string.Format(ModelingStrings.SplitColumnByLevel_MsgAbortedDeletion, splitByLevelResult_0.WouldBeDeletedCount) : string.Format(ModelingStrings.SplitColumnByLevel_MsgAbortedBlocked, splitByLevelResult_0.BlockedFailureCount));
			StatusMessage = text2 + (string.IsNullOrEmpty(text) ? string.Empty : ("  →  " + text));
			foreach (string error in splitByLevelResult_0.Errors)
			{
				SplitByLevelDiagnosticLogger.sIflD3Pcyx1("LY DO HUY", error);
			}
			LogHelper.fNHndsZyglE();
		}
		else
		{
			StatusMessage = ModelingStrings.SplitColumnByLevel_MsgCancelled;
		}
	}

	[CompilerGenerated]
	private void gOilv2YibYB(object object_2)
	{
		YwHlvPAowiS();
	}

	[CompilerGenerated]
	private bool f2ulvfpBFZL(object object_2)
	{
		return !IsRunning;
	}

	[CompilerGenerated]
	private void yn8lvI2njrO(object object_2)
	{
		BcAlvRk2wwK();
	}

	[CompilerGenerated]
	private bool TGglvyRBWxy(object object_2)
	{
		return !IsRunning;
	}

	[CompilerGenerated]
	private void KLtlvSP3eLO(object object_2)
	{
		fABlvJT3W8r();
	}

	[CompilerGenerated]
	private bool BpIlvW0XOGO(object object_2)
	{
		return !IsRunning;
	}

	[CompilerGenerated]
	private void aL8lv8yMUOB(object object_2)
	{
		rgXlvZJManE(bool_4: true);
	}

	[CompilerGenerated]
	private bool V8Slv5tHn4T(object object_2)
	{
		return !IsRunning;
	}

	[CompilerGenerated]
	private void FFrlvuq6YRW(object object_2)
	{
		rgXlvZJManE(bool_4: false);
	}

	[CompilerGenerated]
	private bool sQslv1GDYhP(object object_2)
	{
		return !IsRunning;
	}

	[CompilerGenerated]
	private void gIIlv75rSA0(object object_2)
	{
		yLqlvXqtii7();
	}

	[CompilerGenerated]
	private bool IGilvOk6nmI(object object_2)
	{
		if (!IsRunning)
		{
			return SplittableCount > 0;
		}
		return false;
	}

	[CompilerGenerated]
	private void RjZlvqlUtTI(object object_2)
	{
		CancelRequested = true;
	}

	[CompilerGenerated]
	private bool sYGlvgHiVMZ(object object_2)
	{
		if (IsRunning)
		{
			return !CancelRequested;
		}
		return false;
	}

	[CompilerGenerated]
	private void KurlvaAHW43(object object_2)
	{
		CloseWindow?.Invoke();
	}

	[CompilerGenerated]
	private bool U9slvKUA4Xi(object object_2)
	{
		return !IsRunning;
	}

	[CompilerGenerated]
	private void TNKlvE6eYt7(object object_2)
	{
		lnklvNR8pJd();
	}

	[CompilerGenerated]
	private bool amllv4sh5B8(object object_2)
	{
		if (IsRunning)
		{
			return false;
		}
		return AttachedCount > 0;
	}

	[CompilerGenerated]
	private void wpdlvo5KWkJ(object? sender, EventArgs e)
	{
		YsclBHPOFLj.Stop();
		uptlvvPTyNi();
	}

	[CompilerGenerated]
	private void H3glvkVttRH(UIApplication uiapplication_1)
	{
		UIDocument activeUIDocument = uiapplication_1.ActiveUIDocument;
		if (activeUIDocument != null)
		{
			List<ElementId> list = (from p in vUolBCQP87P
				where p.Skip == SplitSkipReason.Attached
				select p.ElementId).ToList();
			if (list.Count != 0)
			{
				activeUIDocument.Selection.SetElementIds(list);
				activeUIDocument.ShowElements(list);
				StatusMessage = string.Format(ModelingStrings.SplitColumnByLevel_MsgDetachHint, list.Count);
			}
		}
	}

	[CompilerGenerated]
	private void NuQlvALc4wB(UIApplication uiapplication_1)
	{
		UIDocument activeUIDocument = uiapplication_1.ActiveUIDocument;
		if (activeUIDocument == null)
		{
			return;
		}
		try
		{
			HideWindow?.Invoke();
			SelectionPromptBanner.Show(NV0lBUMKl3N.GuideTitle, NV0lBUMKl3N.GuideInstruction);
			IList<Reference> source = activeUIDocument.Selection.PickObjects(ObjectType.Element, NV0lBUMKl3N.Ho7hG6ZPRAX(), NV0lBUMKl3N.GuideInstruction);
			J38lBLbBT5y = source.Select((Reference r) => r.ElementId).ToList();
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
		}
		catch (Exception ex2)
		{
			LogHelper.dJPnYzDI6v1("SplitByLevel: loi khi PickObjects", ex2);
		}
		finally
		{
			SelectionPromptBanner.kgo9bEPQU1();
			ShowWindow?.Invoke();
		}
		OnPropertyChanged("SelectedCountLabel");
		y90lvBt0HBQ(activeUIDocument.Document);
	}

	[CompilerGenerated]
	private void uBWlvF2LZAI(UIApplication uiapplication_1)
	{
		UIDocument activeUIDocument = uiapplication_1.ActiveUIDocument;
		if (activeUIDocument != null)
		{
			Document GFWJGLwKj23 = activeUIDocument.Document;
			J38lBLbBT5y = (from id in activeUIDocument.Selection.GetElementIds()
				where WXklvDpxd0P(GFWJGLwKj23, id)
				select id).ToList();
			OnPropertyChanged("SelectedCountLabel");
			y90lvBt0HBQ(GFWJGLwKj23);
		}
	}

	[CompilerGenerated]
	private void NfElvYGHbqU(UIApplication uiapplication_1)
	{
		UIDocument activeUIDocument = uiapplication_1.ActiveUIDocument;
		if (activeUIDocument != null)
		{
			Document document = activeUIDocument.Document;
			J38lBLbBT5y = new FilteredElementCollector(document, document.ActiveView.Id).OfCategory(NV0lBUMKl3N.Category).WhereElementIsNotElementType().ToElementIds()
				.ToList();
			OnPropertyChanged("SelectedCountLabel");
			y90lvBt0HBQ(document);
		}
	}

	[CompilerGenerated]
	private void gwclvdnxiMv(UIApplication uiapplication_1)
	{
		Document document = uiapplication_1.ActiveUIDocument?.Document;
		if (document != null)
		{
			y90lvBt0HBQ(document);
		}
	}

	[CompilerGenerated]
	private void W81lvpNWbMW(UIApplication uiapplication_1)
	{
		SplitByLevelResult splitByLevelResult2 = null;
		try
		{
			Document document = uiapplication_1.ActiveUIDocument?.Document;
			if (document != null)
			{
				y90lvBt0HBQ(document);
				splitByLevelResult2 = SplitByLevelEngine.oRElbgkNZy7(document, NV0lBUMKl3N, vUolBCQP87P, (int int_4, int int_5, string string_2) =>
				{
					ProgressCurrent = int_4;
					ProgressTotal = int_5;
					StatusMessage = string_2;
					SplitByLevelEngine.DFSlbFIFY0A();
				}, () => CancelRequested);
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("SplitByLevel: loi khi thuc hien chia", ex);
			SplitByLevelDiagnosticLogger.BrBlDTbJ0pK("CAUGHT trong ExecuteSplit", ex);
			StatusMessage = string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message);
		}
		finally
		{
			IsRunning = false;
			CancelRequested = false;
			ProgressCurrent = 0;
			if (splitByLevelResult2 != null)
			{
				skSlv0C3hKM(splitByLevelResult2);
			}
			Document document2 = uiapplication_1.ActiveUIDocument?.Document;
			if (document2 != null && splitByLevelResult2 != null && !splitByLevelResult2.Cancelled && splitByLevelResult2.ElementsProcessed > 0)
			{
				string statusMessage = StatusMessage;
				y90lvBt0HBQ(document2);
				StatusMessage = statusMessage;
			}
		}
	}

	[CompilerGenerated]
	private void pjZlvtZvZGI(int int_4, int int_5, string string_2)
	{
		ProgressCurrent = int_4;
		ProgressTotal = int_5;
		StatusMessage = string_2;
		SplitByLevelEngine.DFSlbFIFY0A();
	}

	[CompilerGenerated]
	private bool rqxlvzfHeQX()
	{
		return CancelRequested;
	}

	internal static bool EJbOgZQw8LCj3faq6hoC()
	{
		return nPwUW1QwWGgyKUW9WoA9 == null;
	}
}
