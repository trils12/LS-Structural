using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Threading;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.SteelConnection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.SplitByLevel;

using Parameter = Autodesk.Revit.DB.Parameter;
using Wall = Autodesk.Revit.DB.Wall;

internal static class SplitByLevelEngine
{
	private readonly struct mai5taJBgq4guQn0Kkdc(ElementId elementId_0, SplitElementPlan splitElementPlan_0, int int_1)
	{
		public readonly ElementId ElementId = elementId_0;

		public readonly SplitElementPlan Plan = splitElementPlan_0;

		public readonly int xBaJBa9nB2G = int_1;

		internal static object guB1Qmfn5ank1R2jOnCB;

		internal static bool Jjk7YGfnuCfjE3ykh4ka()
		{
			return guB1Qmfn5ank1R2jOnCB == null;
		}
	}

	private sealed class zaXl1kJBKPAi0cNwA0XI : IFailuresPreprocessor
	{
		private readonly Document? sLuJBovkwRg;

		private static readonly FailureResolutionType[] KdhJBkU2AOT;

		[CompilerGenerated]
		private readonly List<string> ArpJBARClJw = new List<string>();

		[CompilerGenerated]
		private int cxIJBF2TvqD;

		[CompilerGenerated]
		private int i2nJBYdd6nU;

		[CompilerGenerated]
		private bool eoiJBdLYLrW;

		[CompilerGenerated]
		private bool Uw1JBpoRsYX;

		[CompilerGenerated]
		private int gQuJBtumQVW;

		private static object blbya7fn7CSPmga4XISN;

		public List<string> Blocked
		{
			[CompilerGenerated]
			get
			{
				return ArpJBARClJw;
			}
		}

		public int WouldBeDeleted
		{
			[CompilerGenerated]
			get
			{
				return cxIJBF2TvqD;
			}
			[CompilerGenerated]
			private set
			{
				cxIJBF2TvqD = value;
			}
		}

		public int BlockedCount
		{
			[CompilerGenerated]
			get
			{
				return i2nJBYdd6nU;
			}
			[CompilerGenerated]
			private set
			{
				i2nJBYdd6nU = value;
			}
		}

		public bool InvolvedDeletion
		{
			[CompilerGenerated]
			get
			{
				return eoiJBdLYLrW;
			}
			[CompilerGenerated]
			private set
			{
				eoiJBdLYLrW = value;
			}
		}

		public bool MustRollBack
		{
			[CompilerGenerated]
			get
			{
				return Uw1JBpoRsYX;
			}
			[CompilerGenerated]
			private set
			{
				Uw1JBpoRsYX = value;
			}
		}

		public int DeletedAnnotationsCount
		{
			[CompilerGenerated]
			get
			{
				return gQuJBtumQVW;
			}
			[CompilerGenerated]
			private set
			{
				gQuJBtumQVW = value;
			}
		}

		public zaXl1kJBKPAi0cNwA0XI(Document? document_1 = null)
		{
			sLuJBovkwRg = document_1;
		}

		public FailureProcessingResult PreprocessFailures(FailuresAccessor failuresAccessor_0)
		{
			bool flag = false;
			Document doc = sLuJBovkwRg ?? failuresAccessor_0.GetDocument();
			foreach (FailureMessageAccessor failureMessage in failuresAccessor_0.GetFailureMessages())
			{
				if (failureMessage.GetSeverity() != FailureSeverity.Warning)
				{
					FailureResolutionType failureResolutionType = FailureResolutionType.Invalid;
					FailureResolutionType[] kdhJBkU2AOT = KdhJBkU2AOT;
					foreach (FailureResolutionType failureResolutionType2 in kdhJBkU2AOT)
					{
						if (failureMessage.HasResolutionOfType(failureResolutionType2))
						{
							failureResolutionType = failureResolutionType2;
							break;
						}
					}
					if (failureResolutionType != FailureResolutionType.Invalid)
					{
						failureMessage.SetCurrentResolutionType(failureResolutionType);
						failuresAccessor_0.ResolveFailure(failureMessage);
						flag = true;
					}
					else if (!failureMessage.HasResolutionOfType(FailureResolutionType.DeleteElements) || !uIoJBEX3RpB(doc, failureMessage))
					{
						SplitByLevelDiagnosticLogger.sIflD3Pcyx1("REVIT TU CHOI", FW2JB4lSRvt(failureMessage));
						bool flag2 = false;
						try
						{
							flag2 = failureMessage.HasResolutionOfType(FailureResolutionType.DeleteElements);
						}
						catch
						{
						}
						if (flag2)
						{
							int num = 0;
							try
							{
								num = failureMessage.GetFailingElementIds()?.Count ?? 0;
							}
							catch
							{
							}
							WouldBeDeleted += num;
							InvolvedDeletion = true;
						}
						BlockedCount++;
						MustRollBack = true;
						Blocked.Add(FW2JB4lSRvt(failureMessage));
					}
					else
					{
						failureMessage.SetCurrentResolutionType(FailureResolutionType.DeleteElements);
						failuresAccessor_0.ResolveFailure(failureMessage);
						flag = true;
						ICollection<ElementId> failingElementIds = failureMessage.GetFailingElementIds();
						DeletedAnnotationsCount += ((failingElementIds == null || failingElementIds.Count <= 0) ? 1 : failingElementIds.Count);
						SplitByLevelDiagnosticLogger.sIflD3Pcyx1("DA DON DEP DIM/TAG", FW2JB4lSRvt(failureMessage));
					}
				}
				else
				{
					failuresAccessor_0.DeleteWarning(failureMessage);
					flag = true;
				}
			}
			if (MustRollBack)
			{
				return FailureProcessingResult.ProceedWithRollBack;
			}
			if (!flag)
			{
				return FailureProcessingResult.Continue;
			}
			return FailureProcessingResult.ProceedWithCommit;
		}

		private static bool uIoJBEX3RpB(Document? doc, FailureMessageAccessor failureMessageAccessor_0)
		{
			ICollection<ElementId> failingElementIds = failureMessageAccessor_0.GetFailingElementIds();
			string obj = failureMessageAccessor_0.GetDefaultResolutionCaption() ?? string.Empty;
			string text = failureMessageAccessor_0.GetDescriptionText() ?? string.Empty;
			bool flag = obj.IndexOf("Dimension", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("dimension", StringComparison.OrdinalIgnoreCase) >= 0;
			if (failingElementIds == null || failingElementIds.Count == 0)
			{
				return flag;
			}
			if (doc != null)
			{
				foreach (ElementId item in failingElementIds)
				{
					if (item == null || item == ElementId.InvalidElementId)
					{
						continue;
					}
					Element element = doc.GetElement(item);
					if (element == null)
					{
						if (!flag)
						{
							return false;
						}
					}
					else if (!(element is Dimension) && !(element is SpotDimension) && !(element is IndependentTag) && !(element is SpatialElementTag) && (element.Category == null || element.Category.CategoryType != CategoryType.Annotation))
					{
						return false;
					}
				}
				return true;
			}
			return flag;
		}

		private static string FW2JB4lSRvt(FailureMessageAccessor failureMessageAccessor_0)
		{
			string value = "<khong doc duoc mo ta>";
			string value2 = "?";
			int value3 = 0;
			List<string> list = new List<string>();
			try
			{
				value = failureMessageAccessor_0.GetDescriptionText();
			}
			catch
			{
			}
			try
			{
				value2 = failureMessageAccessor_0.GetDefaultResolutionCaption() ?? "?";
			}
			catch
			{
			}
			try
			{
				value3 = failureMessageAccessor_0.GetFailingElementIds()?.Count ?? 0;
			}
			catch
			{
			}
			foreach (FailureResolutionType value4 in Enum.GetValues(typeof(FailureResolutionType)))
			{
				try
				{
					if (value4 != FailureResolutionType.Invalid && failureMessageAccessor_0.HasResolutionOfType(value4))
					{
						list.Add(value4.ToString());
					}
				}
				catch
				{
				}
			}
			return $"\"{value}\" | {value3} phan tu | Revit chi cho: [{string.Join(", ", list)}] | mac dinh: \"{value2}\"";
		}

		static zaXl1kJBKPAi0cNwA0XI()
		{
			KdhJBkU2AOT = new FailureResolutionType[6]
			{
				FailureResolutionType.UnlockConstraints,
				FailureResolutionType.FixElements,
				FailureResolutionType.DetachElements,
				FailureResolutionType.SetValue,
				FailureResolutionType.MoveElements,
				FailureResolutionType.SkipElements
			};
		}

		internal static bool anrvJPfnO1kaIPbYJIOm()
		{
			return blbya7fn7CSPmga4XISN == null;
		}
	}

	private static object k4UAPXQw6jRFY8PMw5vH;

	internal static List<SplitElementPlan> as5lb7oBUG4(Document document_0, ISplitByLevelStrategy iSplitByLevelStrategy_0, IList<ElementId> ilist_0, IList<ElementId> ilist_1, DependentElementSnapshot? dependents = null, bool bool_0 = false, double? nullable_0 = null)
	{
		List<SplitElementPlan> list = new List<SplitElementPlan>();
		if (document_0 == null || iSplitByLevelStrategy_0 == null || ilist_0 == null)
		{
			return list;
		}
		List<Level> list_ = (from id in ilist_1 ?? new List<ElementId>()
			select document_0.GetElement(id) as Level into l
			where l != null
			orderby l.Elevation
			select l).ToList();
		foreach (ElementId item in ilist_0)
		{
			Element element = document_0.GetElement(item);
			if (element != null)
			{
				SplitElementPlan splitElementPlan2 = neWlbO6G79x(document_0, iSplitByLevelStrategy_0, element, list_, dependents, bool_0, nullable_0);
				if (splitElementPlan2 != null)
				{
					list.Add(splitElementPlan2);
				}
			}
		}
		return list;
	}

	private static SplitElementPlan neWlbO6G79x(Document document_0, ISplitByLevelStrategy iSplitByLevelStrategy_0, Element element_0, List<Level> list_0, DependentElementSnapshot? dependents, bool bool_0, double? nullable_0)
	{
		SplitElementPlan splitElementPlan2 = new SplitElementPlan
		{
			ElementId = element_0.Id,
			ElementIdValue = element_0.Id.bqynAg4Pog4()
		};
		Parameter parameter = element_0.get_Parameter(BuiltInParameter.DOOR_NUMBER);
		object obj;
		if (parameter != null)
		{
			obj = parameter.AsString();
			if (obj != null)
			{
				goto IL_003d;
			}
		}
		else
		{
			obj = null;
		}
		obj = string.Empty;
		goto IL_003d;
		IL_005a:
		object obj2;
		splitElementPlan2.TypeName = (string)obj2;
		SplitElementPlan splitElementPlan3 = splitElementPlan2;
		if (dependents != null)
		{
			splitElementPlan3.RebarCount = dependents.TN5lbmKd1AH(splitElementPlan3.ElementIdValue);
			splitElementPlan3.TagCount = dependents.wnKlbjX4qIq(splitElementPlan3.ElementIdValue);
			splitElementPlan3.DimensionCount = dependents.zPmlbNvHohH(splitElementPlan3.ElementIdValue);
		}
		SplitEligibility splitEligibility = iSplitByLevelStrategy_0.AhlhGy9B6Kd(document_0, element_0);
		if (splitEligibility.R5wlbBcJyMU != SplitSkipReason.None || splitEligibility.OxjlbbxX5cf == null || splitEligibility.CN1lbvdL1LQ == null)
		{
			splitElementPlan3.Skip = ((splitEligibility.R5wlbBcJyMU != SplitSkipReason.None) ? splitEligibility.R5wlbBcJyMU : SplitSkipReason.NoBaseLevel);
			return splitElementPlan3;
		}
		double num = splitEligibility.OxjlbbxX5cf.Elevation + splitEligibility.BaseOffset;
		double num2 = splitEligibility.CN1lbvdL1LQ.Elevation + splitEligibility.TopOffset;
		splitElementPlan3.BaseLevelName = splitEligibility.OxjlbbxX5cf.Name;
		splitElementPlan3.TopLevelName = splitEligibility.CN1lbvdL1LQ.Name;
		splitElementPlan3.BaseOffset = splitEligibility.BaseOffset;
		splitElementPlan3.TopOffset = splitEligibility.TopOffset;
		splitElementPlan3.BaseElevation = num;
		splitElementPlan3.TopElevation = num2;
		if (num2 > num + 0.0032808398950131233)
		{
			List<Level> list = new List<Level>();
			double num3 = double.NegativeInfinity;
			int num4 = 0;
			foreach (Level item in list_0)
			{
				if (!(item.Elevation <= num + 0.0032808398950131233) && !(item.Elevation >= num2 - 0.0032808398950131233))
				{
					if (list.Count <= 0 || !(Math.Abs(item.Elevation - num3) < 0.0032808398950131233))
					{
						list.Add(item);
						num3 = item.Elevation;
					}
					else
					{
						num4++;
					}
				}
			}
			splitElementPlan3.MergedDuplicateLevels = num4;
			if (list.Count != 0)
			{
				double num5 = nullable_0 ?? ((Math.Abs(splitEligibility.TopOffset) > 250.0 / 381.0) ? 0.0 : splitEligibility.TopOffset);
				if (!KyplbqbBkIi(num, num2, list, splitEligibility.BaseOffset, splitEligibility.TopOffset, num5))
				{
					num5 = 0.0;
				}
				splitElementPlan3.CutOffset = num5;
				foreach (Level item2 in list)
				{
					splitElementPlan3.CutElevations.Add(item2.Elevation + num5);
				}
				if (bool_0)
				{
					splitElementPlan3.InsertCount = iSplitByLevelStrategy_0.HwOhGWMZLq2(element_0);
				}
				splitElementPlan3.Segments.Add(new LevelSegment
				{
					BaseLevelId = splitEligibility.OxjlbbxX5cf.Id,
					BaseOffset = splitEligibility.BaseOffset,
					TopLevelId = list[0].Id,
					TopOffset = num5
				});
				for (int i = 1; i < list.Count; i++)
				{
					splitElementPlan3.Segments.Add(new LevelSegment
					{
						BaseLevelId = list[i - 1].Id,
						BaseOffset = num5,
						TopLevelId = list[i].Id,
						TopOffset = num5
					});
				}
				splitElementPlan3.Segments.Add(new LevelSegment
				{
					BaseLevelId = list[list.Count - 1].Id,
					BaseOffset = num5,
					TopLevelId = splitEligibility.CN1lbvdL1LQ.Id,
					TopOffset = splitEligibility.TopOffset
				});
				splitElementPlan3.CorrelationKey = string.Format(CultureInfo.InvariantCulture, "{0}|{1}|{2}|{3:F6}|{4}|{5:F6}", element_0.GetTypeId().bqynAg4Pog4(), iSplitByLevelStrategy_0.nRRhGS1fNVT(element_0), splitEligibility.OxjlbbxX5cf.Id.bqynAg4Pog4(), splitEligibility.BaseOffset, splitEligibility.CN1lbvdL1LQ.Id.bqynAg4Pog4(), splitEligibility.TopOffset);
				return splitElementPlan3;
			}
			splitElementPlan3.Skip = SplitSkipReason.NoCutLevel;
			return splitElementPlan3;
		}
		splitElementPlan3.Skip = SplitSkipReason.InvalidElevation;
		return splitElementPlan3;
		IL_003d:
		splitElementPlan2.Mark = (string)obj;
		Element element = document_0.GetElement(element_0.GetTypeId());
		if (element != null)
		{
			obj2 = element.Name;
			if (obj2 != null)
			{
				goto IL_005a;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = string.Empty;
		goto IL_005a;
	}

	private static bool KyplbqbBkIi(double double_0, double double_1, List<Level> list_0, double double_2, double double_3, double double_4)
	{
		double num = double_0;
		foreach (Level item in list_0)
		{
			double num2 = item.Elevation + double_4;
			if (num2 - num >= 25.0 / 762.0)
			{
				num = num2;
				continue;
			}
			return false;
		}
		return double_1 - num >= 25.0 / 762.0;
	}

	internal static SplitByLevelResult oRElbgkNZy7(Document document_0, ISplitByLevelStrategy iSplitByLevelStrategy_0, IList<SplitElementPlan> ilist_0, Action<int, int, string>? onProgress = null, Func<bool>? isCancelRequested = null)
	{
		SplitByLevelResult splitByLevelResult2 = new SplitByLevelResult();
		Stopwatch stopwatch = Stopwatch.StartNew();
		object obj;
		if (ilist_0 != null)
		{
			obj = ilist_0.Where((SplitElementPlan p) => p.CanSplit).ToList();
			if (obj != null)
			{
				goto IL_003b;
			}
		}
		else
		{
			obj = null;
		}
		obj = new List<SplitElementPlan>();
		goto IL_003b;
		IL_003b:
		List<SplitElementPlan> list = (List<SplitElementPlan>)obj;
		splitByLevelResult2.ElementsSkipped = (ilist_0?.Count ?? 0) - list.Count;
		if (list.Count != 0)
		{
			int num = list.Max((SplitElementPlan p) => p.SegmentCount);
			int num2 = list.Sum((SplitElementPlan p) => p.SegmentCount);
			int num3 = 0;
			List<mai5taJBgq4guQn0Kkdc> list2 = new List<mai5taJBgq4guQn0Kkdc>();
			LogHelper.Log($"SplitByLevel.Execute [{iSplitByLevelStrategy_0.Category}]: {list.Count} cau kien chia duoc, {splitByLevelResult2.ElementsSkipped} bo qua, maxSeg={num}");
			using (TransactionGroup transactionGroup = new TransactionGroup(document_0, "Chia cau kien theo tang"))
			{
				transactionGroup.Start();
				using (Transaction transaction = new Transaction(document_0, "Split elements by level"))
				{
					transaction.Start();
					zaXl1kJBKPAi0cNwA0XI zaXl1kJBKPAi0cNwA0XI2 = new zaXl1kJBKPAi0cNwA0XI(document_0);
					FailureHandlingOptions failureHandlingOptions = transaction.GetFailureHandlingOptions();
					failureHandlingOptions.SetFailuresPreprocessor(zaXl1kJBKPAi0cNwA0XI2);
					failureHandlingOptions.SetForcedModalHandling(bFlag: false);
					failureHandlingOptions.SetClearAfterRollback(bFlag: true);
					transaction.SetFailureHandlingOptions(failureHandlingOptions);
					try
					{
						int k;
						for (k = 1; k < num; k++)
						{
							List<SplitElementPlan> list3;
							List<ElementId> list4;
							object obj2;
							if (!BDalb4dCLXK(isCancelRequested))
							{
								list3 = list.Where((SplitElementPlan p) => p.SegmentCount > k).ToList();
								if (list3.Count == 0)
								{
									continue;
								}
								list4 = list3.Select((SplitElementPlan p) => p.ElementId).ToList();
								LogHelper.Log($"SplitByLevel: round {k}, copy {list4.Count} cau kien");
								ICollection<ElementId> collection = ElementTransformUtils.CopyElements(document_0, list4, XYZ.Zero);
								if (collection != null)
								{
									obj2 = collection.ToList();
									if (obj2 != null)
									{
										goto IL_0283;
									}
								}
								else
								{
									obj2 = null;
								}
								obj2 = new List<ElementId>();
								goto IL_0283;
							}
							return VaulboHqRvP(transaction, transactionGroup, splitByLevelResult2, stopwatch);
							IL_0283:
							List<ElementId> list5 = (List<ElementId>)obj2;
							List<KeyValuePair<SplitElementPlan, ElementId>> list6 = KWClbkQ0M4s(document_0, iSplitByLevelStrategy_0, list4, list3, list5, k);
							if (list6 != null)
							{
								int num4 = 0;
								foreach (KeyValuePair<SplitElementPlan, ElementId> item in list6)
								{
									SplitElementPlan key = item.Key;
									Element element = document_0.GetElement(item.Value);
									string error = "Ban sao khong con hop le";
									bool flag;
									if (element == null || !iSplitByLevelStrategy_0.LLBhG8j7Dx1(element))
									{
										flag = element != null && iSplitByLevelStrategy_0.Apply(document_0, element, key.Segments[k], out error);
									}
									else
									{
										list2.Add(new mai5taJBgq4guQn0Kkdc(item.Value, key, k));
										flag = true;
										error = null;
									}
									if (!flag)
									{
										splitByLevelResult2.FailureReasons[key.ElementIdValue] = error ?? "Khong dat duoc rang buoc";
										splitByLevelResult2.Errors.Add($"Cau kien {key.ElementIdValue} doan {k}: {error}");
									}
									else
									{
										splitByLevelResult2.SegmentsCreated++;
										gi8lbEt9whE(splitByLevelResult2.SegmentsPerElement, key.ElementIdValue);
									}
									num3++;
									if (++num4 >= 25)
									{
										num4 = 0;
										Report(onProgress, num3, num2, $"Dang tao doan {k + 1}...");
										if (BDalb4dCLXK(isCancelRequested))
										{
											return VaulboHqRvP(transaction, transactionGroup, splitByLevelResult2, stopwatch);
										}
									}
								}
								Report(onProgress, num3, num2, $"Da tao xong doan {k + 1}");
								continue;
							}
							string text = $"Round {k}: khong doi chieu duoc ban sao ve cau kien nguon ({list4.Count} nguon, {list5.Count} ban sao). Da huy toan bo.";
							LogHelper.dJPnYzDI6v1(text);
							splitByLevelResult2.Errors.Add(text);
							transaction.RollBack();
							transactionGroup.RollBack();
							stopwatch.Stop();
							splitByLevelResult2.ElapsedMs = stopwatch.ElapsedMilliseconds;
							splitByLevelResult2.SegmentsCreated = 0;
							splitByLevelResult2.ElementsProcessed = 0;
							return splitByLevelResult2;
						}
						int num5 = 0;
						foreach (SplitElementPlan item2 in list)
						{
							Element element2 = document_0.GetElement(item2.ElementId);
							string error2 = "Cau kien goc khong con hop le";
							bool flag2;
							if (element2 == null || !iSplitByLevelStrategy_0.LLBhG8j7Dx1(element2))
							{
								flag2 = element2 != null && iSplitByLevelStrategy_0.Apply(document_0, element2, item2.Segments[0], out error2);
							}
							else
							{
								list2.Add(new mai5taJBgq4guQn0Kkdc(item2.ElementId, item2, 0));
								flag2 = true;
								error2 = null;
							}
							if (!flag2)
							{
								splitByLevelResult2.ElementsFailed++;
								splitByLevelResult2.FailureReasons[item2.ElementIdValue] = error2 ?? "Khong dat duoc rang buoc";
								splitByLevelResult2.Errors.Add($"Cau kien goc {item2.ElementIdValue}: {error2}");
							}
							else
							{
								splitByLevelResult2.SegmentsCreated++;
								gi8lbEt9whE(splitByLevelResult2.SegmentsPerElement, item2.ElementIdValue);
								splitByLevelResult2.ElementsProcessed++;
							}
							num3++;
							if (++num5 >= 25)
							{
								num5 = 0;
								Report(onProgress, num3, num2, "Dang cap nhat cau kien goc...");
								if (BDalb4dCLXK(isCancelRequested))
								{
									return VaulboHqRvP(transaction, transactionGroup, splitByLevelResult2, stopwatch);
								}
							}
						}
						List<SplitElementPlan> list7 = list.Where((SplitElementPlan p) =>
						{
							Element element3 = document_0.GetElement(p.ElementId);
							return element3 == null || !element3.IsValidObject;
						}).ToList();
						if (list7.Count > 0 || zaXl1kJBKPAi0cNwA0XI2.MustRollBack)
						{
							foreach (string item3 in zaXl1kJBKPAi0cNwA0XI2.Blocked)
							{
								splitByLevelResult2.Errors.Add(item3);
							}
							foreach (SplitElementPlan item4 in list7)
							{
								splitByLevelResult2.Errors.Add($"Cau kien goc {item4.ElementIdValue} da bien mat trong qua trinh chia");
							}
							splitByLevelResult2.AbortedToPreventDeletion = true;
							splitByLevelResult2.WouldBeDeletedCount = Math.Max(list7.Count, zaXl1kJBKPAi0cNwA0XI2.WouldBeDeleted);
							splitByLevelResult2.InvolvedDeletion = list7.Count > 0 || zaXl1kJBKPAi0cNwA0XI2.InvolvedDeletion;
							splitByLevelResult2.BlockedFailureCount = zaXl1kJBKPAi0cNwA0XI2.BlockedCount;
							LogHelper.dJPnYzDI6v1($"SplitByLevel: HUY CA LO de tranh xoa cau kien. bien mat={list7.Count}, guard chan={zaXl1kJBKPAi0cNwA0XI2.WouldBeDeleted}");
							transaction.RollBack();
							transactionGroup.RollBack();
							stopwatch.Stop();
							splitByLevelResult2.ElapsedMs = stopwatch.ElapsedMilliseconds;
							splitByLevelResult2.SegmentsCreated = 0;
							splitByLevelResult2.ElementsProcessed = 0;
							return splitByLevelResult2;
						}
						Report(onProgress, num2, num2, "Dang ghi thay doi...");
						TransactionStatus transactionStatus = transaction.Commit();
						if (transactionStatus != TransactionStatus.Committed)
						{
							foreach (string item5 in zaXl1kJBKPAi0cNwA0XI2.Blocked)
							{
								splitByLevelResult2.Errors.Add(item5);
							}
							splitByLevelResult2.Errors.Add($"Revit da hoan tac transaction (trang thai: {transactionStatus}). " + "Khong co thay doi nao duoc ghi.");
							splitByLevelResult2.AbortedToPreventDeletion = true;
							splitByLevelResult2.WouldBeDeletedCount = zaXl1kJBKPAi0cNwA0XI2.WouldBeDeleted;
							splitByLevelResult2.InvolvedDeletion = zaXl1kJBKPAi0cNwA0XI2.InvolvedDeletion;
							splitByLevelResult2.BlockedFailureCount = zaXl1kJBKPAi0cNwA0XI2.BlockedCount;
							LogHelper.dJPnYzDI6v1($"SplitByLevel: Commit tra ve {transactionStatus}, guard chan {zaXl1kJBKPAi0cNwA0XI2.Blocked.Count} loi: {string.Join(" | ", zaXl1kJBKPAi0cNwA0XI2.Blocked)}");
							try
							{
								if (transactionGroup.HasStarted())
								{
									transactionGroup.RollBack();
								}
							}
							catch
							{
							}
							stopwatch.Stop();
							splitByLevelResult2.ElapsedMs = stopwatch.ElapsedMilliseconds;
							splitByLevelResult2.SegmentsCreated = 0;
							splitByLevelResult2.ElementsProcessed = 0;
							return splitByLevelResult2;
						}
						splitByLevelResult2.DeletedAnnotationsCount = zaXl1kJBKPAi0cNwA0XI2.DeletedAnnotationsCount;
					}
					catch (Exception ex)
					{
						LogHelper.dJPnYzDI6v1("SplitByLevel.Execute: loi trong transaction", ex);
						splitByLevelResult2.Errors.Add(ex.Message);
						try
						{
							if (transaction.HasStarted())
							{
								transaction.RollBack();
							}
						}
						catch
						{
						}
						try
						{
							if (transactionGroup.HasStarted())
							{
								transactionGroup.RollBack();
							}
						}
						catch
						{
						}
						stopwatch.Stop();
						splitByLevelResult2.ElapsedMs = stopwatch.ElapsedMilliseconds;
						splitByLevelResult2.SegmentsCreated = 0;
						splitByLevelResult2.ElementsProcessed = 0;
						return splitByLevelResult2;
					}
				}
				if (list2.Count > 0)
				{
					LogHelper.Log($"SplitByLevel: cat bien dang cho {list2.Count} vach");
					zaXl1kJBKPAi0cNwA0XI zaXl1kJBKPAi0cNwA0XI3 = new zaXl1kJBKPAi0cNwA0XI(document_0);
					int num6 = 0;
					foreach (mai5taJBgq4guQn0Kkdc item6 in list2)
					{
						if (!BDalb4dCLXK(isCancelRequested))
						{
							Wall wall = document_0.GetElement(item6.ElementId) as Wall;
							LevelSegment mSRN1GlDhvAgsNktIheC_ = item6.Plan.Segments[item6.xBaJBa9nB2G];
							string error3 = "Vach khong con hop le";
							if (wall != null && WallProfileSplitter.rd4lbSnLZlT(document_0, wall, D8vlbaWSTki(document_0, mSRN1GlDhvAgsNktIheC_), zVrlbKYJdc4(document_0, mSRN1GlDhvAgsNktIheC_), zaXl1kJBKPAi0cNwA0XI3, out error3))
							{
								num6++;
								if (num6 % 25 == 0)
								{
									Report(onProgress, num2, num2, $"Dang cat bien dang vach {num6}/{list2.Count}...");
								}
								continue;
							}
							string text2 = $"Vach {item6.Plan.ElementIdValue} doan {item6.xBaJBa9nB2G + 1}: {error3}";
							LogHelper.dJPnYzDI6v1("SplitByLevel: " + text2);
							splitByLevelResult2.Errors.Add(text2);
							transactionGroup.RollBack();
							stopwatch.Stop();
							splitByLevelResult2.ElapsedMs = stopwatch.ElapsedMilliseconds;
							splitByLevelResult2.SegmentsCreated = 0;
							splitByLevelResult2.ElementsProcessed = 0;
							splitByLevelResult2.ElementsFailed = list2.Count - num6;
							return splitByLevelResult2;
						}
						transactionGroup.RollBack();
						splitByLevelResult2.Cancelled = true;
						splitByLevelResult2.SegmentsCreated = 0;
						splitByLevelResult2.ElementsProcessed = 0;
						stopwatch.Stop();
						splitByLevelResult2.ElapsedMs = stopwatch.ElapsedMilliseconds;
						return splitByLevelResult2;
					}
					splitByLevelResult2.DeletedAnnotationsCount += zaXl1kJBKPAi0cNwA0XI3.DeletedAnnotationsCount;
				}
				TransactionStatus transactionStatus2 = transactionGroup.Assimilate();
				if (transactionStatus2 != TransactionStatus.Committed)
				{
					splitByLevelResult2.Errors.Add($"TransactionGroup khong ghi duoc (trang thai: {transactionStatus2})");
					LogHelper.dJPnYzDI6v1($"SplitByLevel: Assimilate tra ve {transactionStatus2}");
					splitByLevelResult2.AbortedToPreventDeletion = true;
					splitByLevelResult2.SegmentsCreated = 0;
					splitByLevelResult2.ElementsProcessed = 0;
					stopwatch.Stop();
					splitByLevelResult2.ElapsedMs = stopwatch.ElapsedMilliseconds;
					return splitByLevelResult2;
				}
			}
			stopwatch.Stop();
			splitByLevelResult2.ElapsedMs = stopwatch.ElapsedMilliseconds;
			LogHelper.Log($"SplitByLevel.Execute: committed, cau kien={splitByLevelResult2.ElementsProcessed}, doan={splitByLevelResult2.SegmentsCreated}, loi={splitByLevelResult2.ElementsFailed}, elapsed={splitByLevelResult2.ElapsedMs}ms");
			return splitByLevelResult2;
		}
		stopwatch.Stop();
		splitByLevelResult2.ElapsedMs = stopwatch.ElapsedMilliseconds;
		return splitByLevelResult2;
	}

	private static double D8vlbaWSTki(Document document_0, LevelSegment levelSegment_0)
	{
		return ((document_0.GetElement(levelSegment_0.BaseLevelId) as Level)?.Elevation ?? 0.0) + levelSegment_0.BaseOffset;
	}

	private static double zVrlbKYJdc4(Document document_0, LevelSegment levelSegment_0)
	{
		return ((document_0.GetElement(levelSegment_0.TopLevelId) as Level)?.Elevation ?? 0.0) + levelSegment_0.TopOffset;
	}

	private static void gi8lbEt9whE(Dictionary<int, int> dictionary_0, int int_0)
	{
		dictionary_0.TryGetValue(int_0, out var value);
		dictionary_0[int_0] = value + 1;
	}

	private static bool BDalb4dCLXK(Func<bool>? func_0)
	{
		return func_0?.Invoke() ?? false;
	}

	private static void Report(Action<int, int, string>? onProgress, int current, int total, object message)
	{
		if (onProgress != null)
		{
			try
			{
				onProgress(current, total, (string)message);
			}
			catch
			{
			}
		}
	}

	private static SplitByLevelResult VaulboHqRvP(Transaction transaction_0, TransactionGroup transactionGroup_0, SplitByLevelResult splitByLevelResult_0, Stopwatch stopwatch_0)
	{
		try
		{
			if (transaction_0.HasStarted())
			{
				transaction_0.RollBack();
			}
		}
		catch
		{
		}
		try
		{
			if (transactionGroup_0.HasStarted())
			{
				transactionGroup_0.RollBack();
			}
		}
		catch
		{
		}
		splitByLevelResult_0.Cancelled = true;
		splitByLevelResult_0.SegmentsCreated = 0;
		splitByLevelResult_0.ElementsProcessed = 0;
		stopwatch_0.Stop();
		splitByLevelResult_0.ElapsedMs = stopwatch_0.ElapsedMilliseconds;
		LogHelper.Log("SplitByLevel.Execute: nguoi dung huy, da rollback toan bo");
		return splitByLevelResult_0;
	}

	private static List<KeyValuePair<SplitElementPlan, ElementId>>? KWClbkQ0M4s(Document document_0, ISplitByLevelStrategy iSplitByLevelStrategy_0, List<ElementId> list_0, List<SplitElementPlan> list_1, List<ElementId> list_2, int int_0)
	{
		if (list_2.Count == list_0.Count)
		{
			bool flag = true;
			for (int i = 0; i < list_2.Count; i++)
			{
				Element element = document_0.GetElement(list_0[i]);
				Element element2 = document_0.GetElement(list_2[i]);
				if (element == null || element2 == null || element2.GetTypeId() != element.GetTypeId())
				{
					flag = false;
					break;
				}
			}
			LogHelper.Log($"SplitByLevel: round {int_0}, CopyElements tra ve {list_2.Count} id, orderOk={flag}");
			List<KeyValuePair<SplitElementPlan, ElementId>> list = new List<KeyValuePair<SplitElementPlan, ElementId>>(list_2.Count);
			if (!flag)
			{
				Dictionary<string, Queue<SplitElementPlan>> dictionary = new Dictionary<string, Queue<SplitElementPlan>>();
				foreach (SplitElementPlan item in list_1)
				{
					if (!dictionary.TryGetValue(item.CorrelationKey, out var value))
					{
						value = new Queue<SplitElementPlan>();
						dictionary[item.CorrelationKey] = value;
					}
					value.Enqueue(item);
				}
				foreach (ElementId item2 in list_2)
				{
					Element element3 = document_0.GetElement(item2);
					if (element3 != null)
					{
						SplitEligibility splitEligibility = iSplitByLevelStrategy_0.AhlhGy9B6Kd(document_0, element3);
						if (splitEligibility.OxjlbbxX5cf == null || splitEligibility.CN1lbvdL1LQ == null)
						{
							return null;
						}
						string key = string.Format(CultureInfo.InvariantCulture, "{0}|{1}|{2}|{3:F6}|{4}|{5:F6}", element3.GetTypeId().bqynAg4Pog4(), iSplitByLevelStrategy_0.nRRhGS1fNVT(element3), splitEligibility.OxjlbbxX5cf.Id.bqynAg4Pog4(), splitEligibility.BaseOffset, splitEligibility.CN1lbvdL1LQ.Id.bqynAg4Pog4(), splitEligibility.TopOffset);
						if (!dictionary.TryGetValue(key, out var value2) || value2.Count == 0)
						{
							return null;
						}
						list.Add(new KeyValuePair<SplitElementPlan, ElementId>(value2.Dequeue(), item2));
						continue;
					}
					return null;
				}
				if (dictionary.Values.Any((Queue<SplitElementPlan> q) => q.Count > 0))
				{
					return null;
				}
				return list;
			}
			for (int num = 0; num < list_2.Count; num++)
			{
				list.Add(new KeyValuePair<SplitElementPlan, ElementId>(list_1[num], list_2[num]));
			}
			return list;
		}
		return null;
	}

	internal static bool wXSlbAGHs5a(Element element_0, LevelSegment levelSegment_0, BuiltInParameter builtInParameter_0, BuiltInParameter builtInParameter_1, BuiltInParameter builtInParameter_2, BuiltInParameter builtInParameter_3, out string? error)
	{
		error = null;
		if (element_0 == null || !element_0.IsValidObject)
		{
			error = "Phan tu khong con hop le";
			return false;
		}
		Parameter parameter = element_0.get_Parameter(builtInParameter_0);
		Parameter parameter2 = element_0.get_Parameter(builtInParameter_1);
		Parameter parameter3 = element_0.get_Parameter(builtInParameter_2);
		Parameter parameter4 = element_0.get_Parameter(builtInParameter_3);
		if (parameter != null && parameter3 != null)
		{
			if (!parameter.IsReadOnly && !parameter3.IsReadOnly)
			{
				try
				{
					if (parameter2 != null && !parameter2.IsReadOnly)
					{
						parameter2.Set(0.0);
					}
					if (parameter4 != null && !parameter4.IsReadOnly)
					{
						parameter4.Set(0.0);
					}
					if (!(parameter.AsElementId() != levelSegment_0.BaseLevelId) || parameter.Set(levelSegment_0.BaseLevelId))
					{
						if (!(parameter3.AsElementId() != levelSegment_0.TopLevelId) || parameter3.Set(levelSegment_0.TopLevelId))
						{
							if (parameter2 != null && !parameter2.IsReadOnly && levelSegment_0.BaseOffset != 0.0)
							{
								parameter2.Set(levelSegment_0.BaseOffset);
							}
							if (parameter4 != null && !parameter4.IsReadOnly && levelSegment_0.TopOffset != 0.0)
							{
								parameter4.Set(levelSegment_0.TopOffset);
							}
							return true;
						}
						error = "Khong dat duoc Top Level";
						return false;
					}
					error = "Khong dat duoc Base Level";
					return false;
				}
				catch (Exception ex)
				{
					error = ex.Message;
					return false;
				}
			}
			error = "Tham so Base/Top bi khoa";
			return false;
		}
		error = "Thieu tham so Base/Top";
		return false;
	}

	internal static void DFSlbFIFY0A()
	{
		try
		{
			Dispatcher.CurrentDispatcher.Invoke((DispatcherPriority)4, (Delegate)(Action)(() =>
			{
			}));
		}
		catch
		{
		}
	}

	internal static bool nnDPPgQwr2leTuVEEwhe()
	{
		return k4UAPXQw6jRFY8PMw5vH == null;
	}
}
