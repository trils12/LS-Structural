using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Modeling.SteelConnection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Rebar.Column.McnCot;

using Parameter = Autodesk.Revit.DB.Parameter;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public class AutoDimMcnColumnProcessor
{
	private readonly UIDocument nt9CwegfEYo;

	private readonly Document EfoCwl90opX;

	private readonly AutoDimRebarMcnColumnSettings o4ZCwMuRUPu;

	private Type mMRCw9LvAOF;

	private Type QVDCwxs7Ysy;

	private object bjjCwmqgcDF;

	private bool iabCwjV59Gm;

	private Element HdRCwN9jiiU;

	internal static object qqjIc7wk36luHP8fFVOT;

	public AutoDimMcnColumnProcessor(UIDocument uidocument_1, AutoDimRebarMcnColumnSettings autoDimRebarMcnColumnSettings_1)
	{
		nt9CwegfEYo = uidocument_1;
		EfoCwl90opX = uidocument_1.Document;
		o4ZCwMuRUPu = autoDimRebarMcnColumnSettings_1;
		od7ChXsYiBD();
	}

	private void od7ChXsYiBD()
	{
		try
		{
			QVDCwxs7Ysy = GZuCwnjtt24("Autodesk.Revit.DB.Structure.RebarBendingDetailType");
			mMRCw9LvAOF = GZuCwnjtt24("Autodesk.Revit.DB.Structure.RebarBendingDetail");
			if (mMRCw9LvAOF != null)
			{
				bjjCwmqgcDF = mMRCw9LvAOF.GetMethods(BindingFlags.Static | BindingFlags.Public).FirstOrDefault((MethodInfo m) => m.Name == "Create" && m.GetParameters().Length >= 6);
			}
			if (!(QVDCwxs7Ysy != null) || !((MethodInfo?)bjjCwmqgcDF != null))
			{
				iabCwjV59Gm = false;
				return;
			}
			iabCwjV59Gm = true;
			List<Element> source = new FilteredElementCollector(EfoCwl90opX).OfClass(QVDCwxs7Ysy).ToElements().ToList();
			source = (from x in source
				group x by x.Id into g
				select g.First()).ToList();
			if (!string.IsNullOrEmpty(o4ZCwMuRUPu.SelectedBendingDetailTypeName))
			{
				HdRCwN9jiiU = source.FirstOrDefault((Element element_1) => element_1.Name == o4ZCwMuRUPu.SelectedBendingDetailTypeName);
			}
			if (HdRCwN9jiiU == null)
			{
				foreach (Element item in source)
				{
					try
					{
						PropertyInfo property = item.GetType().GetProperty("DisplayMode");
						if (!(property != null) || (int)property.GetValue(item) != 1)
						{
							continue;
						}
						HdRCwN9jiiU = item;
						break;
					}
					catch
					{
					}
				}
				if (HdRCwN9jiiU == null)
				{
					HdRCwN9jiiU = source.FirstOrDefault();
				}
			}
			if (HdRCwN9jiiU != null)
			{
				return;
			}
			try
			{
				MethodInfo method = QVDCwxs7Ysy.GetMethod("CreateSchematic", BindingFlags.Static | BindingFlags.Public);
				if (method != null)
				{
					using (Transaction transaction = new Transaction(EfoCwl90opX, "Init BD Type"))
					{
						transaction.Start();
						HdRCwN9jiiU = method.Invoke(null, new object[1] { EfoCwl90opX }) as Element;
						transaction.Commit();
						return;
					}
				}
			}
			catch
			{
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Error initializing Bending Detail support", ex);
			iabCwjV59Gm = false;
		}
	}

	public void A89Ch0s0gG1()
	{
		try
		{
			LogHelper.Initialize(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs"), $"AutoDimMcnCot_{DateTime.Now:yyyyMMdd_HHmmss}.log");
			LogHelper.Log("Started AutoDimMcnCot Tool");
			List<ElementId> list = (from elementId_0 in nt9CwegfEYo.Selection.GetElementIds()
				where EfoCwl90opX.GetElement(elementId_0) is Viewport || EfoCwl90opX.GetElement(elementId_0) is ViewSection
				select elementId_0).ToList();
			if (list.Count != 0)
			{
				using (Transaction transaction = new Transaction(EfoCwl90opX, "Auto Dim/Tag MCN Cột"))
				{
					transaction.Start();
					foreach (ElementId item in list)
					{
						Element element = EfoCwl90opX.GetElement(item);
						if (element is Viewport viewport)
						{
							if (EfoCwl90opX.GetElement(viewport.ViewId) as View is ViewSection view)
							{
								ProcessView(view);
							}
						}
						else if (element is ViewSection view2)
						{
							ProcessView(view2);
						}
					}
					transaction.Commit();
					return;
				}
			}
			if (EfoCwl90opX.ActiveView.ViewType != ViewType.Section && EfoCwl90opX.ActiveView.ViewType != ViewType.Detail)
			{
				TaskDialog.Show(Strings.Common_Dialog_Notice, "Vui lòng chọn Viewport hoặc vào View Mặt cắt để chạy tool.");
				return;
			}
			using Transaction transaction2 = new Transaction(EfoCwl90opX, "Auto Dim/Tag MCN Cột");
			transaction2.Start();
			ProcessView(EfoCwl90opX.ActiveView as ViewSection);
			transaction2.Commit();
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Fatal Error in Run", ex);
			TaskDialog.Show("Error", ex.Message);
		}
	}

	private void ProcessView(ViewSection view)
	{
		LogHelper.Log("--- Processing View: " + view.Name + " ---");
		FamilyInstance familyInstance = DP7ChdsjAIU(view);
		if (familyInstance != null)
		{
			GA1ChzHRaEG(view);
			List<Rebar> list = new List<Rebar>();
			List<Rebar> list2 = new List<Rebar>();
			RebarHostData rebarHostData = RebarHostData.GetRebarHostData(familyInstance);
			List<Rebar> list3 = ((rebarHostData != null) ? (from r in rebarHostData.GetRebarsInHost()
				where r != null
				select r).ToList() : new List<Rebar>());
			QqZChk7RQwX(familyInstance, list3);
			XYZ viewDirection = view.ViewDirection;
			foreach (Rebar item in list3)
			{
				string text = "";
				try
				{
					Parameter parameter = ((Element)item).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
					object obj;
					if (parameter != null)
					{
						obj = parameter.AsString();
						if (obj != null)
						{
							goto IL_00d0;
						}
					}
					else
					{
						obj = null;
					}
					obj = "";
					goto IL_00d0;
					IL_00d0:
					text = (string)obj;
				}
				catch
				{
				}
				if (text.IndexOf("ThepChu", StringComparison.OrdinalIgnoreCase) < 0)
				{
					if (text.IndexOf("DaiChinh", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("DaiCauTao", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("DaiMoc", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						list2.Add(item);
						continue;
					}
					IList<Curve> list4 = new List<Curve>();
					try
					{
						list4 = item.GetShapeDrivenAccessor()?.ComputeDrivingCurves();
					}
					catch
					{
					}
					if (list4 == null || list4.Count == 0)
					{
						try
						{
							list4 = item.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeOnlyPlanarCurves, 0);
						}
						catch
						{
						}
					}
					if (list4 == null || list4.Count == 0)
					{
						continue;
					}
					bool flag = false;
					foreach (Curve item2 in list4)
					{
						if (!(item2.Length < 0.49212598425196846) && !(Math.Abs(item2.ComputeDerivatives(0.5, normalized: true).BasisX.Normalize().DotProduct(viewDirection)) <= 0.8))
						{
							flag = true;
							break;
						}
					}
					if (flag)
					{
						list.Add(item);
					}
					else if (item.LayoutRule != RebarLayoutRule.Single)
					{
						list2.Add(item);
					}
				}
				else
				{
					list.Add(item);
				}
			}
			LogHelper.Log($"Classified: {list.Count} Main Bars, {list2.Count} Stirrups.");
			try
			{
				if (view.DetailLevel != ViewDetailLevel.Fine)
				{
					LogHelper.Log($"Switching View Detail Level from {view.DetailLevel} to Fine to ensure Rebar Solids.");
					view.DetailLevel = ViewDetailLevel.Fine;
				}
			}
			catch (Exception ex)
			{
				LogHelper.WjZndVAcK3k("Cannot set DetailLevel to Fine: " + ex.Message);
			}
			foreach (Rebar item3 in list)
			{
				try
				{
					item3.SetUnobscuredInView(view, unobscured: true);
				}
				catch
				{
				}
				try
				{
					item3.SetPresentationMode(view, RebarPresentationMode.All);
				}
				catch
				{
				}
			}
			foreach (Rebar item4 in list2)
			{
				try
				{
					item4.SetUnobscuredInView(view, unobscured: true);
				}
				catch
				{
				}
			}
			EfoCwl90opX.Regenerate();
			try
			{
				uoTChpVoW0e(view, familyInstance);
			}
			catch (Exception ex2)
			{
				LogHelper.dJPnYzDI6v1("Error creating dimensions", ex2);
			}
			if (o4ZCwMuRUPu.IsTagMainBar)
			{
				try
				{
					h5gChOsrWia(view, familyInstance, list);
				}
				catch (Exception ex3)
				{
					LogHelper.dJPnYzDI6v1("Error tagging main bars", ex3);
				}
			}
			if ((o4ZCwMuRUPu.IsTagStirrup || o4ZCwMuRUPu.IsTagHook) && list2.Any())
			{
				HashSet<ElementId> bxVRCS2bg7j = new HashSet<ElementId>(new FilteredElementCollector(EfoCwl90opX, view.Id).OfClass(typeof(Rebar)).ToElementIds());
				ElementId viewTemplateId = view.ViewTemplateId;
				bool flag2 = false;
				try
				{
					if (viewTemplateId != null && viewTemplateId != ElementId.InvalidElementId)
					{
						view.ViewTemplateId = ElementId.InvalidElementId;
						flag2 = true;
					}
					if (view.DetailLevel != ViewDetailLevel.Fine)
					{
						view.DetailLevel = ViewDetailLevel.Fine;
						EfoCwl90opX.Regenerate();
					}
				}
				catch
				{
				}
				try
				{
					var source = list2.Select((Rebar s) =>
					{
						string text3 = sFgCh2O70lI(s);
						string text4 = "";
						try
						{
							Parameter parameter3 = ((Element)s).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
							object obj12;
							if (parameter3 != null)
							{
								obj12 = parameter3.AsString();
								if (obj12 != null)
								{
									goto IL_003c;
								}
							}
							else
							{
								obj12 = null;
							}
							obj12 = "";
							goto IL_003c;
							IL_003c:
							text4 = (string)obj12;
						}
						catch
						{
						}
						bool isVisible = bxVRCS2bg7j.Contains(s.Id);
						bool atPlane = KYPChIgNLG1(s, view, out var double_);
						bool isHook;
						bool isMain = !(isHook = gquChWhI1wp(s, text3, text4)) && XNxChSBExnJ(s, text3, text4);
						lkBChyBUnfF(s, view, out var double_2, out var double_3);
						return new
						{
							Rebar = s,
							ShapeName = text3,
							Comment = text4,
							IsVisible = isVisible,
							AtPlane = atPlane,
							DistToPlane = double_,
							IsHook = isHook,
							IsMain = isMain,
							U = double_2,
							V = double_3
						};
					}).ToList();
					Rebar F7LRCuAchUY = (from x in source
						where x.IsMain
						orderby (!x.IsVisible) ? 1 : 0, (!x.AtPlane) ? 1 : 0, x.DistToPlane
						select x).FirstOrDefault()?.Rebar;
					var list5 = source.Where(x => (F7LRCuAchUY == null || x.Rebar.Id != F7LRCuAchUY.Id) && x.IsHook).ToList();
					if (!list5.Any())
					{
						list5 = source.Where(x =>
						{
							if (F7LRCuAchUY == null || !(x.Rebar.Id != F7LRCuAchUY.Id))
							{
								return false;
							}
							return x.Comment.IndexOf("DaiCauTao", StringComparison.OrdinalIgnoreCase) >= 0 || x.Comment.IndexOf("CauTao", StringComparison.OrdinalIgnoreCase) >= 0;
						}).ToList();
					}
					List<Rebar> list6 = new List<Rebar>();
					if (list5.Any())
					{
						var list7 = list5.Where(x => x.IsVisible).ToList();
						var source2 = ((!list7.Any()) ? list5 : list7);
						var source3 = source2.Where(x => x.AtPlane).ToList();
						if (!source3.Any())
						{
							double YjdRCOlSPsT = source2.Min(x => x.DistToPlane);
							source3 = source2.Where(x => x.DistToPlane <= YjdRCOlSPsT + 125.0 / 381.0).ToList();
						}
						double RQGRC13pJKD = 0.08202099737532809;
						List<Rebar> list8 = new List<Rebar>();
						List<(double, double)> list9 = new List<(double, double)>();
						foreach (var YltRCghQ8OJ in from x in source3
							orderby x.DistToPlane, x.U
							select x)
						{
							if (!list9.Any(((double U, double V) c) => !(Math.Abs(c.U - YltRCghQ8OJ.U) >= RQGRC13pJKD) && Math.Abs(c.V - YltRCghQ8OJ.V) < RQGRC13pJKD))
							{
								list9.Add((YltRCghQ8OJ.U, YltRCghQ8OJ.V));
								list8.Add(YltRCghQ8OJ.Rebar);
							}
						}
						list6 = list8;
					}
					if (o4ZCwMuRUPu.IsTagStirrup && F7LRCuAchUY != null)
					{
						try
						{
							tlBCh79cEdf(view, familyInstance, F7LRCuAchUY, o4ZCwMuRUPu.SelectedStirrupTagTypeName, o4ZCwMuRUPu.StirrupTagOffsetX, o4ZCwMuRUPu.StirrupTagOffsetY, "DaiChinh", bool_1: true, o4ZCwMuRUPu.StirrupLeaderOffsetX);
						}
						catch (Exception ex4)
						{
							LogHelper.dJPnYzDI6v1("Error tagging stirrup", ex4);
						}
					}
					if (o4ZCwMuRUPu.IsTagHook && list6.Any())
					{
						try
						{
							vxMCh8yF6IV(view, familyInstance, list6, o4ZCwMuRUPu.SelectedHookTagTypeName, o4ZCwMuRUPu.HookTagOffsetX, o4ZCwMuRUPu.HookTagOffsetY);
						}
						catch (Exception ex5)
						{
							LogHelper.dJPnYzDI6v1("Error tagging hook", ex5);
						}
					}
				}
				finally
				{
					if (flag2 && viewTemplateId != null && viewTemplateId != ElementId.InvalidElementId)
					{
						try
						{
							view.ViewTemplateId = viewTemplateId;
						}
						catch
						{
						}
					}
				}
			}
			if (o4ZCwMuRUPu.IsCreateBendingDetail && list2.Any())
			{
				HashSet<ElementId> hashSet = new HashSet<ElementId>(new FilteredElementCollector(EfoCwl90opX, view.Id).OfClass(typeof(Rebar)).ToElementIds());
				LogHelper.Log($"[BD] === Stirrup Candidates ({list2.Count} total, {hashSet.Count} visible) ===");
				Rebar rebar = null;
				Rebar rebar2 = null;
				Rebar rebar3 = null;
				foreach (Rebar item5 in list2)
				{
					try
					{
						string string_ = sFgCh2O70lI(item5);
						string text2 = "";
						try
						{
							Parameter parameter2 = ((Element)item5).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
							object obj10;
							if (parameter2 == null)
							{
								obj10 = null;
							}
							else
							{
								obj10 = parameter2.AsString();
								if (obj10 != null)
								{
									goto IL_048c;
								}
							}
							obj10 = "";
							goto IL_048c;
							IL_048c:
							text2 = (string)obj10;
						}
						catch
						{
						}
						bool flag3 = hashSet.Contains(item5.Id);
						bool flag4 = gquChWhI1wp(item5, string_, text2);
						bool flag5 = !flag4 && (text2.IndexOf("DaiCauTao", StringComparison.OrdinalIgnoreCase) >= 0 || text2.IndexOf("C.Tao", StringComparison.OrdinalIgnoreCase) >= 0 || text2.IndexOf("CauTao", StringComparison.OrdinalIgnoreCase) >= 0);
						if (flag4)
						{
							if (rebar2 == null || (!hashSet.Contains(rebar2.Id) & flag3))
							{
								rebar2 = item5;
							}
						}
						else if (flag5)
						{
							if (rebar3 == null || (!hashSet.Contains(rebar3.Id) & flag3))
							{
								rebar3 = item5;
							}
						}
						else if (!XNxChSBExnJ(item5, string_, text2))
						{
							if (rebar == null)
							{
								rebar = item5;
							}
						}
						else if (rebar == null || (!hashSet.Contains(rebar.Id) & flag3))
						{
							rebar = item5;
						}
					}
					catch (Exception ex6)
					{
						LogHelper.Log($"[BD] Rebar Id={item5.Id} Log Error: {ex6.Message}");
					}
				}
				LogHelper.Log($"[BD] Selected: Main={rebar?.Id}, Hook={rebar2?.Id}, Struct={rebar3?.Id}");
				double num = ((o4ZCwMuRUPu.BendingDetailOffsetY <= 0.0) ? 250.0 : o4ZCwMuRUPu.BendingDetailOffsetY);
				double num2 = 0.0;
				if (rebar != null)
				{
					try
					{
						sQZChg6BeKs(view, familyInstance, rebar, 0.0, num2);
					}
					catch (Exception ex7)
					{
						LogHelper.dJPnYzDI6v1("Error creating BD for DaiChinh", ex7);
					}
					num2 += num;
				}
				if (rebar2 != null)
				{
					try
					{
						sQZChg6BeKs(view, familyInstance, rebar2, 0.0, num2);
					}
					catch (Exception ex8)
					{
						LogHelper.dJPnYzDI6v1("Error creating BD for DaiMoc", ex8);
					}
					num2 += num;
				}
				if (rebar3 != null)
				{
					try
					{
						sQZChg6BeKs(view, familyInstance, rebar3, 0.0, num2);
					}
					catch (Exception ex9)
					{
						LogHelper.dJPnYzDI6v1("Error creating BD for DaiCauTao", ex9);
					}
				}
			}
			if (o4ZCwMuRUPu.IsCreateAnnotationTable)
			{
				try
				{
					HashSet<ElementId> UbKRCE9dmFp = new HashSet<ElementId>(new FilteredElementCollector(EfoCwl90opX, view.Id).OfClass(typeof(Rebar)).ToElementIds());
					List<Rebar> list10 = list.Where((Rebar r) => H8qCwV6UXYr(r, view)).ToList();
					List<Rebar> list11 = list10.Where((Rebar r) => UbKRCE9dmFp.Contains(r.Id)).ToList();
					if (list11.Count < list10.Count && list10.Count > 0)
					{
						list11 = list10;
					}
					if (list11.Any() || !list.Any())
					{
						LogHelper.Log($"[TABLE] Filtered Main Bars: {list.Count} total -> {list11.Count} visible.");
					}
					else
					{
						LogHelper.WjZndVAcK3k("[TABLE] No visible main bars found, using all host bars.");
						list11 = list;
					}
					CTPChKQi3tg(view, familyInstance, list11, list2);
				}
				catch (Exception ex10)
				{
					LogHelper.dJPnYzDI6v1("Error creating annotation table", ex10);
				}
			}
			if (!o4ZCwMuRUPu.IsShowDiameterLabels)
			{
				return;
			}
			try
			{
				HashSet<ElementId> dOdRCo55rUT = new HashSet<ElementId>(new FilteredElementCollector(EfoCwl90opX, view.Id).OfClass(typeof(Rebar)).ToElementIds());
				List<Rebar> list12 = list.Where((Rebar r) => dOdRCo55rUT.Contains(r.Id) && H8qCwV6UXYr(r, view)).ToList();
				if (!list12.Any() && list.Any())
				{
					list12 = list;
				}
				INfChEJqH0x(view, familyInstance, list12);
				return;
			}
			catch (Exception ex11)
			{
				LogHelper.dJPnYzDI6v1("Error creating diameter labels", ex11);
				return;
			}
		}
		LogHelper.WjZndVAcK3k("No Structural Column found intersecting this view.");
	}

	private string sFgCh2O70lI(Rebar rebar_0)
	{
		if (rebar_0 == null)
		{
			return "";
		}
		try
		{
			ElementId shapeId = rebar_0.GetShapeId();
			if (shapeId != null && shapeId != ElementId.InvalidElementId && EfoCwl90opX.GetElement(shapeId) is RebarShape rebarShape && !string.IsNullOrEmpty(rebarShape.Name))
			{
				return rebarShape.Name;
			}
		}
		catch
		{
		}
		try
		{
			Parameter parameter = ((Element)rebar_0).get_Parameter(BuiltInParameter.REBAR_SHAPE);
			if (parameter != null)
			{
				Element element = EfoCwl90opX.GetElement(parameter.AsElementId());
				if (element != null && !string.IsNullOrEmpty(element.Name))
				{
					return element.Name;
				}
			}
		}
		catch
		{
		}
		return "";
	}

	private bool zRvChfPVokr(Rebar rebar_0)
	{
		if (rebar_0 == null)
		{
			return false;
		}
		try
		{
			if (rebar_0.LayoutRule == RebarLayoutRule.Single)
			{
				string text = "";
				try
				{
					Parameter parameter = ((Element)rebar_0).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
					object obj;
					if (parameter != null)
					{
						obj = parameter.AsString();
						if (obj != null)
						{
							goto IL_003a;
						}
					}
					else
					{
						obj = null;
					}
					obj = "";
					goto IL_003a;
					IL_003a:
					text = (string)obj;
				}
				catch
				{
				}
				if (text.IndexOf("DaiMoc", StringComparison.OrdinalIgnoreCase) < 0 && text.IndexOf("DaiCauTao", StringComparison.OrdinalIgnoreCase) < 0 && text.IndexOf("Dai C", StringComparison.OrdinalIgnoreCase) < 0 && text.IndexOf("C.Tao", StringComparison.OrdinalIgnoreCase) < 0)
				{
					return false;
				}
			}
		}
		catch
		{
		}
		try
		{
			IList<Curve> centerlineCurves = rebar_0.GetCenterlineCurves(false, true, true, MultiplanarOption.IncludeOnlyPlanarCurves, 0);
			if (centerlineCurves != null && centerlineCurves.Count > 0)
			{
				foreach (Curve item in centerlineCurves)
				{
					if (item != null && item.Length > 0.49212598425196846 && !(Math.Abs((item.GetEndPoint(1) - item.GetEndPoint(0)).Normalize().Z) <= 0.5))
					{
						return false;
					}
				}
				if (centerlineCurves.Count <= 2)
				{
					return true;
				}
				if (centerlineCurves.Count == 3)
				{
					XYZ endPoint = centerlineCurves.First().GetEndPoint(0);
					XYZ endPoint2 = centerlineCurves.Last().GetEndPoint(1);
					if (!(endPoint.DistanceTo(endPoint2) <= 25.0 / 381.0))
					{
						return true;
					}
					double qlyRCFjjkho = centerlineCurves.Max((Curve c) => c.Length);
					if (Enumerable.Count(centerlineCurves, (Curve c) => c.Length > qlyRCFjjkho * 0.45) <= 2)
					{
						return true;
					}
				}
				if (Enumerable.Count(centerlineCurves, (Curve c) => c is Line && c.Length > 0.24606299212598423) <= 1)
				{
					return true;
				}
			}
		}
		catch
		{
		}
		try
		{
			IList<Curve> list = rebar_0.GetShapeDrivenAccessor()?.ComputeDrivingCurves();
			if (list != null && list.Count > 0)
			{
				if (list.Count <= 2)
				{
					return true;
				}
				if (list.Count == 3)
				{
					XYZ endPoint3 = list.First().GetEndPoint(0);
					XYZ endPoint4 = list.Last().GetEndPoint(1);
					if (endPoint3.DistanceTo(endPoint4) > 25.0 / 381.0)
					{
						return true;
					}
				}
			}
		}
		catch
		{
		}
		return false;
	}

	private bool KYPChIgNLG1(Rebar rebar_0, View view_0, out double double_0)
	{
		double_0 = double.MaxValue;
		if (rebar_0 == null || view_0 == null)
		{
			return false;
		}
		try
		{
			BoundingBoxXYZ boundingBoxXYZ = ((Element)rebar_0).get_BoundingBox((View)null);
			if (boundingBoxXYZ != null)
			{
				XYZ viewDirection = view_0.ViewDirection;
				XYZ origin = view_0.Origin;
				double num = double.MaxValue;
				double num2 = double.MinValue;
				for (int i = 0; i < 8; i++)
				{
					double x = (((i & 1) == 0) ? boundingBoxXYZ.Min.X : boundingBoxXYZ.Max.X);
					double y = (((i & 2) == 0) ? boundingBoxXYZ.Min.Y : boundingBoxXYZ.Max.Y);
					double z = (((i & 4) == 0) ? boundingBoxXYZ.Min.Z : boundingBoxXYZ.Max.Z);
					double num3 = (new XYZ(x, y, z) - origin).DotProduct(viewDirection);
					if (!(num3 >= num))
					{
						num = num3;
					}
					if (!(num3 <= num2))
					{
						num2 = num3;
					}
				}
				double num4 = 125.0 / 762.0;
				if (!(num - num4 > 0.0) && num2 + num4 >= 0.0)
				{
					double_0 = 0.0;
					return true;
				}
				double_0 = Math.Min(Math.Abs(num), Math.Abs(num2));
				return false;
			}
		}
		catch
		{
		}
		return false;
	}

	private void lkBChyBUnfF(Rebar rebar_0, View view_0, out double double_0, out double double_1)
	{
		double_0 = 0.0;
		double_1 = 0.0;
		if (rebar_0 == null || view_0 == null)
		{
			return;
		}
		try
		{
			IList<Curve> centerlineCurves = rebar_0.GetCenterlineCurves(false, true, true, MultiplanarOption.IncludeOnlyPlanarCurves, 0);
			if (centerlineCurves != null && centerlineCurves.Count > 0)
			{
				double num = 0.0;
				double num2 = 0.0;
				double num3 = 0.0;
				int num4 = 0;
				foreach (Curve item in centerlineCurves)
				{
					XYZ xYZ = item.Evaluate(0.5, normalized: true);
					num += xYZ.X;
					num2 += xYZ.Y;
					num3 += xYZ.Z;
					num4++;
				}
				if (num4 > 0)
				{
					XYZ xYZ2 = new XYZ(num / (double)num4, num2 / (double)num4, num3 / (double)num4);
					double_0 = (xYZ2 - view_0.Origin).DotProduct(view_0.RightDirection);
					double_1 = (xYZ2 - view_0.Origin).DotProduct(view_0.UpDirection);
					return;
				}
			}
		}
		catch
		{
		}
		try
		{
			BoundingBoxXYZ boundingBoxXYZ = ((Element)rebar_0).get_BoundingBox(view_0) ?? ((Element)rebar_0).get_BoundingBox((View)null);
			if (boundingBoxXYZ != null)
			{
				XYZ xYZ3 = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) * 0.5;
				double_0 = (xYZ3 - view_0.Origin).DotProduct(view_0.RightDirection);
				double_1 = (xYZ3 - view_0.Origin).DotProduct(view_0.UpDirection);
			}
		}
		catch
		{
		}
	}

	private bool XNxChSBExnJ(Rebar rebar_0, string string_0, string string_1)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			string_0 = "";
		}
		if (string.IsNullOrEmpty(string_1))
		{
			string_1 = "";
		}
		string text = string_0.ToLower();
		string text2 = string_1.ToLower();
		if (text2.Contains("daimoc") || text2.Contains("đai móc") || text2.Contains("daicautao") || text2.Contains("đai cấu tạo") || text2.Contains("cangcua") || text2.Contains("càng cua") || text2.Contains("đai c") || text2.Contains("dai c") || text2.Contains("dai_c") || text2.Contains("dai-c") || text2.Equals("daic"))
		{
			return false;
		}
		if (rebar_0 == null || !zRvChfPVokr(rebar_0))
		{
			if (!text2.Contains("daichinh") && !text2.Contains("đai chính"))
			{
				if (text.Contains("m_t1") || text.Contains("mt1") || text.Contains("t1") || text.Contains("rect") || text.Contains("stirrup") || text.Contains("hoop"))
				{
					return true;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	private bool gquChWhI1wp(Rebar rebar_0, string string_0, string string_1)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			string_0 = "";
		}
		if (string.IsNullOrEmpty(string_1))
		{
			string_1 = "";
		}
		string text = string_0.ToLower();
		string text2 = string_1.ToLower();
		if (text2.Contains("daichinh") || text2.Contains("đai chính"))
		{
			return false;
		}
		if (rebar_0 == null || !zRvChfPVokr(rebar_0))
		{
			if (text2.Contains("daimoc") || text2.Contains("đai móc") || text2.Contains("cangcua") || text2.Contains("càng cua") || text2.Contains("đai c") || text2.Contains("dai c") || text2.Contains("dai_c") || text2.Contains("dai-c") || text2.Equals("daic"))
			{
				return true;
			}
			if (text2.Contains("daicautao") || text2.Contains("đai cấu tạo"))
			{
				return false;
			}
			if (XNxChSBExnJ(rebar_0, string_0, string_1))
			{
				return false;
			}
			if (text.Contains("m_t1") || text.Contains("mt1"))
			{
				return false;
			}
			if (!text.Contains("m_01") && !text.Contains("m01") && !text.Contains("c-hook") && !text.Contains("chook") && !text.Contains("c_hook") && !text.Contains("móc") && !text.Contains("moc"))
			{
				return false;
			}
			return true;
		}
		return true;
	}

	private void vxMCh8yF6IV(View view_0, FamilyInstance familyInstance_0, List<Rebar> list_0, string string_0, double double_0, double double_1)
	{
		if (list_0 == null || !list_0.Any() || string.IsNullOrEmpty(string_0))
		{
			return;
		}
		FamilySymbol familySymbol = new FilteredElementCollector(EfoCwl90opX).OfClass(typeof(FamilySymbol)).Cast<FamilySymbol>().FirstOrDefault((FamilySymbol x) => x.Name == string_0);
		if (familySymbol != null)
		{
			BoundingBoxXYZ boundingBoxXYZ = ((Element)familyInstance_0).get_BoundingBox(view_0);
			if (boundingBoxXYZ == null)
			{
				return;
			}
			XYZ xYZ = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) * 0.5;
			double num = Math.Abs(view_0.RightDirection.DotProduct(boundingBoxXYZ.Max - boundingBoxXYZ.Min)) * 0.5;
			XYZ xYZ2 = xYZ + view_0.RightDirection * num + view_0.RightDirection * (double_0 / 304.8) + view_0.UpDirection * (double_1 / 304.8);
			double num2 = Math.Min(60.0, Math.Max(20.0, double_0 * 0.25));
			XYZ xYZ3 = xYZ + view_0.RightDirection * num + view_0.RightDirection * (num2 / 304.8) + view_0.UpDirection * (double_1 / 304.8);
			List<Rebar> list = (from x in list_0.Select((Rebar hb) =>
				{
					lkBChyBUnfF(hb, view_0, out var double_2, out var double_3);
					return new
					{
						Bar = hb,
						U = double_2,
						V = double_3
					};
				})
				orderby x.U, x.V descending
				select x.Bar).ToList();
			List<(Reference, XYZ, ElementId)> list2 = new List<(Reference, XYZ, ElementId)>();
			for (int num3 = 0; num3 < list.Count; num3++)
			{
				Rebar rebar = list[num3];
				Reference item = hlSCh1heJDI(view_0, rebar) ?? new Reference(rebar);
				XYZ item2 = u4ECh5kgrJ4(view_0, rebar, xYZ, xYZ3, num3, list.Count);
				list2.Add((item, item2, rebar.Id));
			}
			if (!list2.Any())
			{
				return;
			}
			try
			{
				IndependentTag independentTag = null;
				try
				{
					independentTag = IndependentTag.Create(EfoCwl90opX, view_0.Id, list2[0].Item1, addLeader: true, TagMode.TM_ADDBY_CATEGORY, TagOrientation.Horizontal, xYZ2);
				}
				catch
				{
					Reference reference = new Reference(list[0]);
					independentTag = IndependentTag.Create(EfoCwl90opX, view_0.Id, reference, addLeader: true, TagMode.TM_ADDBY_CATEGORY, TagOrientation.Horizontal, xYZ2);
					list2[0] = (reference, list2[0].Item2, list2[0].Item3);
				}
				if (independentTag == null)
				{
					return;
				}
				try
				{
					independentTag.ChangeTypeId(familySymbol.Id);
				}
				catch
				{
				}
				try
				{
					independentTag.LeaderEndCondition = LeaderEndCondition.Free;
				}
				catch
				{
				}
				if (list2.Count > 1)
				{
					List<Reference> referencesToTag = list2.Skip(1).Select(((Reference Ref, XYZ LeaderEnd, ElementId BarId) x) => x.Ref).ToList();
					try
					{
						independentTag.AddReferences(referencesToTag);
					}
					catch (Exception ex)
					{
						LogHelper.WjZndVAcK3k("[TAG-DaiMoc] AddReferences failed: " + ex.Message);
					}
				}
				try
				{
					independentTag.TagHeadPosition = xYZ2;
				}
				catch
				{
				}
				IList<Reference> list3 = null;
				try
				{
					list3 = independentTag.GetTaggedReferences();
				}
				catch
				{
				}
				foreach (var pCoRin7KagV in list2)
				{
					Reference referenceTagged = pCoRin7KagV.Item1;
					if (list3 != null)
					{
						Reference reference2 = list3.FirstOrDefault((Reference tr) => tr != null && tr.ElementId == pCoRin7KagV.Item3);
						if (reference2 != null)
						{
							referenceTagged = reference2;
						}
					}
					if (pCoRin7KagV.Item2 != null)
					{
						try
						{
							independentTag.SetLeaderEnd(referenceTagged, pCoRin7KagV.Item2);
						}
						catch
						{
							try
							{
								independentTag.SetLeaderEnd(pCoRin7KagV.Item1, pCoRin7KagV.Item2);
							}
							catch
							{
							}
						}
					}
					try
					{
						independentTag.SetLeaderElbow(referenceTagged, xYZ3);
					}
					catch
					{
						try
						{
							independentTag.SetLeaderElbow(pCoRin7KagV.Item1, xYZ3);
						}
						catch
						{
						}
					}
				}
				LogHelper.Log($"[TAG-DaiMoc] Created tag for {list2.Count} hook stirrups at offset ({double_0}, {double_1})mm");
				return;
			}
			catch (Exception ex2)
			{
				LogHelper.dJPnYzDI6v1("[TAG-DaiMoc] Multi-tag failed: " + ex2.Message, ex2);
				return;
			}
		}
		LogHelper.WjZndVAcK3k("[TAG-DaiMoc] Tag type '" + string_0 + "' not found");
	}

	private XYZ u4ECh5kgrJ4(View view_0, Rebar rebar_0, XYZ xyz_0, XYZ xyz_1, int int_0, int int_1)
	{
		if (view_0 != null && rebar_0 != null)
		{
			XYZ rightDirection = view_0.RightDirection;
			XYZ upDirection = view_0.UpDirection;
			try
			{
				IList<Curve> list = null;
				try
				{
					list = rebar_0.GetCenterlineCurves(false, true, true, MultiplanarOption.IncludeOnlyPlanarCurves, 0);
				}
				catch
				{
				}
				if (list == null || list.Count == 0)
				{
					try
					{
						list = rebar_0.GetShapeDrivenAccessor()?.ComputeDrivingCurves();
					}
					catch
					{
					}
				}
				if (list == null || list.Count == 0)
				{
					try
					{
						list = rebar_0.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeOnlyPlanarCurves, 0);
					}
					catch
					{
					}
				}
				if (list != null && list.Count > 0)
				{
					Curve curve = (from l in list.OfType<Line>()
						orderby l.Length descending
						select l).FirstOrDefault() ?? list.OrderByDescending((Curve c) => c.Length).FirstOrDefault();
					if (curve != null)
					{
						XYZ endPoint = curve.GetEndPoint(0);
						XYZ endPoint2 = curve.GetEndPoint(1);
						double num = rightDirection.DotProduct(endPoint - xyz_0);
						double num2 = upDirection.DotProduct(endPoint - xyz_0);
						double num3 = rightDirection.DotProduct(endPoint2 - xyz_0);
						double num4 = upDirection.DotProduct(endPoint2 - xyz_0);
						double num5 = Math.Abs(num3 - num);
						if (Math.Abs(num4 - num2) >= num5)
						{
							double num6 = ((num2 > num4) ? num3 : num);
							double num7 = ((num2 > num4) ? num4 : num2);
							double num8 = ((num2 > num4) ? num : num3);
							double num9 = ((num2 > num4) ? num2 : num4);
							double num10 = 0.5;
							if (int_0 != 0)
							{
								if (int_0 == 1)
								{
									num10 = 0.28;
								}
								else if (int_0 == 2)
								{
									num10 = 0.72;
								}
								else
								{
									num10 = ((int_0 % 2 != 1) ? 0.65 : 0.35);
								}
							}
							else
							{
								double num11 = upDirection.DotProduct(xyz_1 - xyz_0);
								if (!(num9 - num7 <= 1E-06))
								{
									double val = (num11 - num7) / (num9 - num7);
									num10 = Math.Max(0.25, Math.Min(0.75, val));
								}
							}
							double num12 = num6 + num10 * (num8 - num6);
							double num13 = num7 + num10 * (num9 - num7);
							return xyz_0 + rightDirection * num12 + upDirection * num13;
						}
						double num14 = ((num > num3) ? num3 : num);
						double num15 = ((num > num3) ? num4 : num2);
						double num16 = ((!(num > num3)) ? num3 : num);
						double num17 = ((!(num > num3)) ? num4 : num2);
						double num18 = 0.5;
						if (int_0 != 1)
						{
							if (int_0 != 2)
							{
								if (int_0 >= 3)
								{
									num18 = ((int_0 % 2 == 1) ? 0.38 : 0.62);
								}
							}
							else
							{
								num18 = 0.7;
							}
						}
						else
						{
							num18 = 0.3;
						}
						double num19 = num14 + num18 * (num16 - num14);
						double num20 = num15 + num18 * (num17 - num15);
						return xyz_0 + rightDirection * num19 + upDirection * num20;
					}
				}
			}
			catch
			{
			}
			try
			{
				BoundingBoxXYZ boundingBoxXYZ = ((Element)rebar_0).get_BoundingBox(view_0);
				if (boundingBoxXYZ != null)
				{
					XYZ xYZ = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) * 0.5;
					double num21 = rightDirection.DotProduct(xYZ - xyz_0);
					double num22 = upDirection.DotProduct(xYZ - xyz_0);
					return xyz_0 + rightDirection * num21 + upDirection * num22;
				}
			}
			catch
			{
			}
			return null;
		}
		return null;
	}

	private XYZ DcfChuj0Thc(View view_0, Rebar rebar_0, XYZ xyz_0)
	{
		if (view_0 == null || rebar_0 == null)
		{
			return null;
		}
		XYZ origin = view_0.Origin;
		XYZ viewDirection = view_0.ViewDirection;
		XYZ rightDirection = view_0.RightDirection;
		XYZ upDirection = view_0.UpDirection;
		try
		{
			IList<Curve> list = null;
			try
			{
				list = rebar_0.GetCenterlineCurves(false, true, true, MultiplanarOption.IncludeOnlyPlanarCurves, 0);
			}
			catch
			{
			}
			if (list == null || list.Count == 0)
			{
				try
				{
					list = rebar_0.GetShapeDrivenAccessor()?.ComputeDrivingCurves();
				}
				catch
				{
				}
			}
			if (list == null || list.Count == 0)
			{
				try
				{
					list = rebar_0.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeOnlyPlanarCurves, 0);
				}
				catch
				{
				}
			}
			if (list != null && list.Count > 0)
			{
				double num = 0.016404199475065617;
				XYZ xYZ = null;
				double num2 = -1.0;
				foreach (Curve item in list)
				{
					if (item == null)
					{
						continue;
					}
					XYZ endPoint = item.GetEndPoint(0);
					XYZ endPoint2 = item.GetEndPoint(1);
					XYZ xYZ2 = endPoint2 - endPoint;
					double length = xYZ2.GetLength();
					if (length < 1E-06)
					{
						continue;
					}
					double num3 = Math.Abs((xYZ2 / length).DotProduct(viewDirection));
					if (!(num3 < 0.35))
					{
						double num4 = (endPoint - origin).DotProduct(viewDirection);
						double num5 = (endPoint2 - origin).DotProduct(viewDirection);
						if (((!(num4 > num) && !(num5 < 0.0 - num)) || (!(num5 > num) && num4 >= 0.0 - num)) && num3 > num2)
						{
							double num6 = num5 - num4;
							double val = ((Math.Abs(num6) <= 1E-09) ? 0.5 : ((0.0 - num4) / num6));
							val = Math.Max(0.0, Math.Min(1.0, val));
							xYZ = ((!(item is Line)) ? item.Evaluate(val, normalized: true) : (endPoint + (endPoint2 - endPoint) * val));
							num2 = num3;
						}
					}
				}
				if (xYZ == null)
				{
					double num7 = double.MaxValue;
					foreach (Curve item2 in list)
					{
						if (item2 == null)
						{
							continue;
						}
						XYZ endPoint3 = item2.GetEndPoint(0);
						XYZ endPoint4 = item2.GetEndPoint(1);
						XYZ xYZ3 = endPoint4 - endPoint3;
						double length2 = xYZ3.GetLength();
						if (!(length2 < 1E-06) && !(Math.Abs((xYZ3 / length2).DotProduct(viewDirection)) < 0.35))
						{
							double num8 = (endPoint3 - origin).DotProduct(viewDirection);
							double num9 = (endPoint4 - origin).DotProduct(viewDirection);
							double num10 = Math.Min(Math.Abs(num8), Math.Abs(num9));
							if (num10 < num7)
							{
								num7 = num10;
								double num11 = num9 - num8;
								double val2 = ((Math.Abs(num11) <= 1E-09) ? 0.5 : ((0.0 - num8) / num11));
								val2 = Math.Max(0.0, Math.Min(1.0, val2));
								xYZ = ((item2 is Line) ? (endPoint3 + (endPoint4 - endPoint3) * val2) : item2.Evaluate(val2, normalized: true));
							}
						}
					}
				}
				if (xYZ != null)
				{
					double num12 = rightDirection.DotProduct(xYZ - xyz_0);
					double num13 = upDirection.DotProduct(xYZ - xyz_0);
					return xyz_0 + rightDirection * num12 + upDirection * num13;
				}
			}
		}
		catch
		{
		}
		try
		{
			BoundingBoxXYZ boundingBoxXYZ = ((Element)rebar_0).get_BoundingBox(view_0);
			if (boundingBoxXYZ != null)
			{
				XYZ xYZ4 = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) * 0.5;
				double num14 = rightDirection.DotProduct(xYZ4 - xyz_0);
				double num15 = upDirection.DotProduct(xYZ4 - xyz_0);
				return xyz_0 + rightDirection * num14 + upDirection * num15;
			}
		}
		catch
		{
		}
		return null;
	}

	private Reference hlSCh1heJDI(View view_0, Rebar rebar_0)
	{
		if (rebar_0 != null)
		{
			try
			{
				IList<Subelement> subelements = rebar_0.GetSubelements();
				if (subelements != null && subelements.Count > 0)
				{
					XYZ origin = view_0.Origin;
					XYZ viewDirection = view_0.ViewDirection;
					int num = 0;
					double num2 = double.MaxValue;
					int num3 = Math.Min(subelements.Count, rebar_0.NumberOfBarPositions);
					for (int i = 0; i < num3; i++)
					{
						try
						{
							IList<Curve> centerlineCurves = rebar_0.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeOnlyPlanarCurves, i);
							if (centerlineCurves != null && centerlineCurves.Count > 0)
							{
								double num4 = Math.Abs((centerlineCurves[0].Evaluate(0.5, normalized: true) - origin).DotProduct(viewDirection));
								if (num4 < num2)
								{
									num2 = num4;
									num = i;
								}
							}
						}
						catch
						{
						}
					}
					if (num >= 0 && num < subelements.Count)
					{
						Reference reference = subelements[num].GetReference();
						if (reference != null)
						{
							return reference;
						}
					}
					Reference reference2 = subelements[0].GetReference();
					if (reference2 != null)
					{
						return reference2;
					}
				}
			}
			catch
			{
			}
			return new Reference(rebar_0);
		}
		return null;
	}

	private void tlBCh79cEdf(View view_0, FamilyInstance familyInstance_0, Rebar rebar_0, string string_0, double double_0, double double_1, string string_1, bool bool_1 = false, double double_2 = 0.0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return;
		}
		FamilySymbol familySymbol = new FilteredElementCollector(EfoCwl90opX).OfClass(typeof(FamilySymbol)).Cast<FamilySymbol>().FirstOrDefault((FamilySymbol familySymbol2) => familySymbol2.Name == string_0);
		if (familySymbol != null)
		{
			Reference reference = hlSCh1heJDI(view_0, rebar_0);
			if (reference == null)
			{
				reference = new Reference(rebar_0);
			}
			BoundingBoxXYZ boundingBoxXYZ = ((Element)familyInstance_0).get_BoundingBox(view_0);
			if (boundingBoxXYZ == null)
			{
				return;
			}
			double x = (boundingBoxXYZ.Min.X + boundingBoxXYZ.Max.X) / 2.0;
			double y = (boundingBoxXYZ.Min.Y + boundingBoxXYZ.Max.Y) / 2.0;
			double z = (boundingBoxXYZ.Min.Z + boundingBoxXYZ.Max.Z) / 2.0;
			XYZ xYZ = new XYZ(x, y, z);
			double num = Math.Abs(view_0.RightDirection.DotProduct(boundingBoxXYZ.Max - boundingBoxXYZ.Min)) / 2.0;
			XYZ xYZ2 = xYZ + view_0.RightDirection * num + view_0.RightDirection * (double_0 / 304.8) + view_0.UpDirection * (double_1 / 304.8);
			try
			{
				IndependentTag independentTag = null;
				try
				{
					independentTag = IndependentTag.Create(EfoCwl90opX, view_0.Id, reference, addLeader: true, TagMode.TM_ADDBY_CATEGORY, TagOrientation.Horizontal, xYZ2);
				}
				catch (Exception ex)
				{
					LogHelper.WjZndVAcK3k($"[TAG-{string_1}] Create tag with subelement ref failed: {ex.Message}. Retrying with new Reference(rebar)...");
					try
					{
						Reference reference2 = new Reference(rebar_0);
						independentTag = IndependentTag.Create(EfoCwl90opX, view_0.Id, reference2, addLeader: true, TagMode.TM_ADDBY_CATEGORY, TagOrientation.Horizontal, xYZ2);
						reference = reference2;
					}
					catch (Exception ex2)
					{
						LogHelper.dJPnYzDI6v1("[TAG-" + string_1 + "] Fallback tag creation failed: " + ex2.Message, ex2);
						return;
					}
				}
				if (independentTag == null)
				{
					return;
				}
				try
				{
					independentTag.ChangeTypeId(familySymbol.Id);
				}
				catch
				{
				}
				try
				{
					independentTag.LeaderEndCondition = LeaderEndCondition.Free;
				}
				catch
				{
				}
				try
				{
					independentTag.TagHeadPosition = xYZ2;
				}
				catch
				{
				}
				if (bool_1)
				{
					XYZ xYZ3 = null;
					try
					{
						BoundingBoxXYZ boundingBoxXYZ2 = ((Element)rebar_0).get_BoundingBox(view_0);
						if (boundingBoxXYZ2 != null)
						{
							double x2 = (boundingBoxXYZ2.Min.X + boundingBoxXYZ2.Max.X) / 2.0;
							double y2 = (boundingBoxXYZ2.Min.Y + boundingBoxXYZ2.Max.Y) / 2.0;
							double z2 = (boundingBoxXYZ2.Min.Z + boundingBoxXYZ2.Max.Z) / 2.0;
							XYZ xYZ4 = new XYZ(x2, y2, z2);
							double num2 = Math.Abs(view_0.UpDirection.DotProduct(boundingBoxXYZ2.Max - boundingBoxXYZ2.Min)) / 2.0;
							xYZ3 = xYZ4 - view_0.UpDirection * num2;
						}
					}
					catch
					{
					}
					if (xYZ3 != null)
					{
						if (!(Math.Abs(double_2) <= 0.0001))
						{
							XYZ xYZ5 = view_0.RightDirection * (double_2 / 304.8);
							xYZ3 += xYZ5;
						}
						double num3 = view_0.UpDirection.DotProduct(xYZ2 - xYZ3);
						XYZ elbowPosition = xYZ3 + view_0.UpDirection * num3;
						try
						{
							independentTag.SetLeaderEnd(reference, xYZ3);
						}
						catch
						{
						}
						try
						{
							independentTag.SetLeaderElbow(reference, elbowPosition);
						}
						catch
						{
						}
					}
				}
				LogHelper.Log($"[TAG-{string_1}] Created tag (L={bool_1}, shift={double_2}mm) at offset ({double_0}, {double_1})mm, rebar Id={rebar_0.Id}");
				return;
			}
			catch (Exception ex3)
			{
				LogHelper.dJPnYzDI6v1("[TAG-" + string_1 + "] Failed: " + ex3.Message, ex3);
				return;
			}
		}
		LogHelper.WjZndVAcK3k($"[TAG-{string_1}] Tag type '{string_0}' not found");
	}

	private void h5gChOsrWia(View view_0, FamilyInstance familyInstance_0, List<Rebar> list_0)
	{
		FamilySymbol familySymbol = null;
		if (!string.IsNullOrEmpty(o4ZCwMuRUPu.SelectedTagTypeName))
		{
			familySymbol = new FilteredElementCollector(EfoCwl90opX).OfClass(typeof(FamilySymbol)).Cast<FamilySymbol>().FirstOrDefault((FamilySymbol familySymbol_0) => familySymbol_0.Name == o4ZCwMuRUPu.SelectedTagTypeName);
		}
		if (familySymbol == null)
		{
			return;
		}
		ElementId viewTemplateId = view_0.ViewTemplateId;
		bool flag = false;
		try
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
			object obj;
			if (viewTemplateId != null && viewTemplateId != ElementId.InvalidElementId)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(31, 2);
				defaultInterpolatedStringHandler.AppendLiteral("[TAG] View has template: ");
				Element element = EfoCwl90opX.GetElement(viewTemplateId);
				if (element != null)
				{
					obj = element.Name;
					if (obj != null)
					{
						goto IL_0071;
					}
				}
				else
				{
					obj = null;
				}
				obj = "?";
				goto IL_0071;
			}
			goto end_IL_0026;
			IL_0071:
			defaultInterpolatedStringHandler.AppendFormatted((string?)obj);
			defaultInterpolatedStringHandler.AppendLiteral(" (Id=");
			defaultInterpolatedStringHandler.AppendFormatted(viewTemplateId);
			defaultInterpolatedStringHandler.AppendLiteral(")");
			LogHelper.Log(defaultInterpolatedStringHandler.ToStringAndClear());
			view_0.ViewTemplateId = ElementId.InvalidElementId;
			flag = true;
			LogHelper.Log("[TAG] Template temporarily removed");
			end_IL_0026:;
		}
		catch (Exception ex)
		{
			LogHelper.WjZndVAcK3k("[TAG] Cannot remove template: " + ex.Message);
		}
		try
		{
			HashSet<ElementId> hashSet = new HashSet<ElementId>(new FilteredElementCollector(EfoCwl90opX, view_0.Id).OfClass(typeof(Rebar)).ToElementIds());
			LogHelper.Log($"[TAG] === Main Bar Candidates ({list_0.Count} total, {hashSet.Count} rebars visible in view) ===");
			List<Rebar> list = new List<Rebar>();
			foreach (Rebar item2 in list_0)
			{
				string value = "?";
				string value2 = "";
				try
				{
					Parameter parameter = ((Element)item2).get_Parameter(BuiltInParameter.REBAR_SHAPE);
					object obj2;
					if (parameter != null)
					{
						Element element2 = EfoCwl90opX.GetElement(parameter.AsElementId());
						if (element2 != null)
						{
							obj2 = element2.Name;
							if (obj2 != null)
							{
								goto IL_01d2;
							}
						}
						else
						{
							obj2 = null;
						}
						obj2 = "?";
						goto IL_01d2;
					}
					continue;
					IL_01d2:
					value = (string)obj2;
				}
				catch
				{
				}
				try
				{
					Parameter parameter2 = ((Element)item2).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
					object obj4;
					if (parameter2 != null)
					{
						obj4 = parameter2.AsString();
						if (obj4 != null)
						{
							goto IL_0211;
						}
					}
					else
					{
						obj4 = null;
					}
					obj4 = "";
					goto IL_0211;
					IL_0211:
					value2 = (string)obj4;
				}
				catch
				{
				}
				bool flag2 = hashSet.Contains(item2.Id);
				LogHelper.Log($"[TAG]   Rebar Id={item2.Id}, Shape={value}, Comment=\"{value2}\", Visible={flag2}, Qty={item2.Quantity}");
				if (flag2 && H8qCwV6UXYr(item2, view_0))
				{
					list.Add(item2);
				}
			}
			if (list.Any())
			{
				LogHelper.Log($"[TAG] Filtered to {list.Count} visible main bars");
			}
			else
			{
				LogHelper.WjZndVAcK3k("[TAG] No visible main bars found in view! Using all mainBars as fallback.");
				list = list_0;
			}
			try
			{
				List<IndependentTag> list2 = new FilteredElementCollector(EfoCwl90opX, view_0.Id).OfClass(typeof(IndependentTag)).Cast<IndependentTag>().ToList();
				HashSet<ElementId> hashSet2 = new HashSet<ElementId>(list.Select((Rebar b) => b.Id));
				List<ElementId> list3 = new List<ElementId>();
				foreach (IndependentTag item3 in list2)
				{
					ElementId elementId = ElementId.InvalidElementId;
					try
					{
						MethodInfo method = item3.GetType().GetMethod("GetTaggedLocalElementIds", Type.EmptyTypes);
						if (!(method != null))
						{
							PropertyInfo property = item3.GetType().GetProperty("TaggedLocalElementId");
							if (property != null)
							{
								elementId = property.GetValue(item3) as ElementId;
							}
						}
						else if (method.Invoke(item3, null) is IList<ElementId> source && source.Any())
						{
							elementId = source.First();
						}
					}
					catch
					{
					}
					if (elementId != null && hashSet2.Contains(elementId))
					{
						list3.Add(item3.Id);
					}
				}
				if (list3.Any())
				{
					EfoCwl90opX.Delete(list3);
					LogHelper.Log($"[TAG] Deleted {list3.Count} old tags");
				}
			}
			catch
			{
			}
			BoundingBoxXYZ boundingBoxXYZ = ((Element)familyInstance_0).get_BoundingBox(view_0);
			double x = ((boundingBoxXYZ == null) ? 0.0 : ((boundingBoxXYZ.Min.X + boundingBoxXYZ.Max.X) / 2.0));
			double y = ((boundingBoxXYZ == null) ? 0.0 : ((boundingBoxXYZ.Min.Y + boundingBoxXYZ.Max.Y) / 2.0));
			double z = ((boundingBoxXYZ == null) ? 0.0 : ((boundingBoxXYZ.Min.Z + boundingBoxXYZ.Max.Z) / 2.0));
			XYZ xYZ = new XYZ(x, y, z);
			List<(Reference, XYZ, ElementId)> list4 = new List<(Reference, XYZ, ElementId)>();
			foreach (Rebar item4 in list)
			{
				Reference reference = null;
				try
				{
					IList<Subelement> subelements = item4.GetSubelements();
					if (subelements != null && subelements.Count > 0)
					{
						reference = subelements[0].GetReference();
					}
				}
				catch
				{
				}
				if (reference == null)
				{
					reference = new Reference(item4);
				}
				XYZ item = DcfChuj0Thc(view_0, item4, xYZ);
				list4.Add((reference, item, item4.Id));
				LogHelper.Log($"[TAG] Got ref for {item4.Id} ({item4.Name})");
			}
			if (list4.Any())
			{
				double num = ((boundingBoxXYZ == null) ? 0.0 : (Math.Abs(view_0.UpDirection.DotProduct(boundingBoxXYZ.Max - boundingBoxXYZ.Min)) / 2.0));
				double num2 = ((boundingBoxXYZ == null) ? 0.0 : (Math.Abs(view_0.RightDirection.DotProduct(boundingBoxXYZ.Max - boundingBoxXYZ.Min)) / 2.0));
				XYZ xYZ2 = xYZ + view_0.RightDirection * num2 + view_0.RightDirection * (o4ZCwMuRUPu.TagOffsetX / 304.8) + view_0.UpDirection * num + view_0.UpDirection * (o4ZCwMuRUPu.TagOffsetY / 304.8);
				XYZ elbowPosition = xYZ + view_0.UpDirection * num + view_0.UpDirection * (o4ZCwMuRUPu.TagOffsetY / 304.8);
				try
				{
					IndependentTag independentTag = IndependentTag.Create(EfoCwl90opX, view_0.Id, list4[0].Item1, addLeader: true, TagMode.TM_ADDBY_CATEGORY, TagOrientation.Horizontal, xYZ2);
					try
					{
						independentTag.ChangeTypeId(familySymbol.Id);
					}
					catch
					{
					}
					try
					{
						independentTag.LeaderEndCondition = LeaderEndCondition.Free;
					}
					catch
					{
					}
					LogHelper.Log($"[TAG] Created multi-tag, elbow=center+{o4ZCwMuRUPu.TagOffsetY}mm, tag=elbow+{o4ZCwMuRUPu.TagOffsetX}mm right");
					if (list4.Count > 1)
					{
						List<Reference> list5 = list4.Skip(1).Select(((Reference Ref, XYZ LeaderEnd, ElementId BarId) tuple) => tuple.Ref).ToList();
						try
						{
							independentTag.AddReferences(list5);
							LogHelper.Log($"[TAG] Added {list5.Count} additional refs to multi-tag");
						}
						catch (Exception ex2)
						{
							LogHelper.WjZndVAcK3k("[TAG] AddReferences failed: " + ex2.Message + ". Creating individual tags as fallback.");
							int num3 = 0;
							double num4 = 0.9842519685039369;
							foreach (Reference item5 in list5)
							{
								try
								{
									XYZ pnt = xYZ2 + view_0.UpDirection * ((double)(num3 + 1) * num4);
									IndependentTag independentTag2 = IndependentTag.Create(EfoCwl90opX, view_0.Id, item5, addLeader: true, TagMode.TM_ADDBY_CATEGORY, TagOrientation.Horizontal, pnt);
									try
									{
										independentTag2.ChangeTypeId(familySymbol.Id);
									}
									catch
									{
									}
									num3++;
								}
								catch
								{
								}
							}
							LogHelper.Log($"[TAG] Fallback: created {num3} individual tags");
						}
					}
					try
					{
						independentTag.TagHeadPosition = xYZ2;
						LogHelper.Log($"[TAG] TagHeadPosition set to tagPos (same Y as elbow, +{o4ZCwMuRUPu.TagOffsetX}mm right)");
					}
					catch (Exception ex3)
					{
						LogHelper.WjZndVAcK3k("[TAG] Set TagHeadPosition failed: " + ex3.Message);
					}
					try
					{
						IList<Reference> list6 = null;
						try
						{
							list6 = independentTag.GetTaggedReferences();
						}
						catch
						{
						}
						foreach (var xfVRiLyFcJ9 in list4)
						{
							Reference referenceTagged = xfVRiLyFcJ9.Item1;
							if (list6 != null)
							{
								Reference reference2 = list6.FirstOrDefault((Reference tr) => tr != null && tr.ElementId == xfVRiLyFcJ9.Item3);
								if (reference2 != null)
								{
									referenceTagged = reference2;
								}
							}
							if (xfVRiLyFcJ9.Item2 != null)
							{
								try
								{
									independentTag.SetLeaderEnd(referenceTagged, xfVRiLyFcJ9.Item2);
								}
								catch
								{
									try
									{
										independentTag.SetLeaderEnd(xfVRiLyFcJ9.Item1, xfVRiLyFcJ9.Item2);
									}
									catch
									{
									}
								}
							}
							try
							{
								independentTag.SetLeaderElbow(referenceTagged, elbowPosition);
							}
							catch
							{
								try
								{
									independentTag.SetLeaderElbow(xfVRiLyFcJ9.Item1, elbowPosition);
								}
								catch
								{
								}
							}
						}
						LogHelper.Log($"[TAG] Set all {list4.Count} leader ends to cut centers and elbows to elbowPos");
					}
					catch (Exception ex4)
					{
						LogHelper.WjZndVAcK3k("[TAG] SetLeaderEnd/SetLeaderElbow failed: " + ex4.Message);
					}
					LogHelper.Log($"[TAG-OK] Multi-tag created for {list4.Count} rebars");
					return;
				}
				catch (Exception ex5)
				{
					LogHelper.dJPnYzDI6v1("[TAG-FAIL] Multi-tag creation failed: " + ex5.Message, ex5);
					return;
				}
			}
			LogHelper.WjZndVAcK3k("[TAG] No references collected, skipping tag");
		}
		finally
		{
			if (flag && viewTemplateId != null && viewTemplateId != ElementId.InvalidElementId)
			{
				try
				{
					view_0.ViewTemplateId = viewTemplateId;
					LogHelper.Log("[TAG] View template restored");
				}
				catch
				{
				}
			}
		}
	}

	private Reference EbCChqniX1M(View view_0, Element element_1)
	{
		LogHelper.Log($"--- Debugging Geometry for Rebar {element_1.Id} ---");
		XYZ viewDirection = view_0.ViewDirection;
		LogHelper.Log($"View Direction: {viewDirection}");
		Options options = new Options
		{
			View = view_0,
			ComputeReferences = true,
			IncludeNonVisibleObjects = true
		};
		GeometryElement geometryElement = element_1.get_Geometry(options);
		if (!(geometryElement == null))
		{
			foreach (GeometryObject item in geometryElement)
			{
				if (!(item is Solid solid))
				{
					continue;
				}
				LogHelper.Log($"Found SOLID. Volume: {solid.Volume}. Faces: {solid.Faces.Size}");
				if (solid.Faces.Size <= 0)
				{
					continue;
				}
				foreach (Face face in solid.Faces)
				{
					if (face is PlanarFace planarFace && !(Math.Abs(planarFace.FaceNormal.DotProduct(viewDirection)) <= 0.99) && face.Reference != null)
					{
						LogHelper.Log("  => MATCHED Cut Face! Ref: " + face.Reference.ConvertToStableRepresentation(EfoCwl90opX));
						return face.Reference;
					}
				}
			}
			foreach (GeometryObject item2 in geometryElement)
			{
				if (item2 is Curve { Reference: not null, Reference: var reference })
				{
					return reference;
				}
			}
			LogHelper.Log("Fallback: Returning Generic Element Reference.");
			return new Reference(element_1);
		}
		LogHelper.Log("GeometryElement is NULL.");
		return null;
	}

	private void sQZChg6BeKs(View view_0, FamilyInstance familyInstance_0, Rebar rebar_0, double double_0 = 0.0, double double_1 = 0.0)
	{
		if (rebar_0 == null)
		{
			return;
		}
		if (HdRCwN9jiiU != null && (MethodInfo?)bjjCwmqgcDF != null)
		{
			try
			{
				if (HdRCwN9jiiU == null || !HdRCwN9jiiU.IsValidObject)
				{
					IList<Element> source = new FilteredElementCollector(EfoCwl90opX).OfClass(QVDCwxs7Ysy).ToElements();
					HdRCwN9jiiU = source.FirstOrDefault((Element t) => t.Name.IndexOf("Realistic", StringComparison.OrdinalIgnoreCase) >= 0) ?? source.FirstOrDefault();
				}
				XYZ xYZ2;
				Element element;
				object obj;
				if (HdRCwN9jiiU != null)
				{
					LogHelper.Log($"[BD] View Info: Name={view_0.Name}, ViewType={view_0.ViewType}, Id={view_0.Id}");
					LogHelper.Log("[BD] View Class: " + view_0.GetType().FullName);
					LogHelper.Log($"[BD] View.ViewDirection: {view_0.ViewDirection}");
					LogHelper.Log($"[BD] View.DetailLevel: {view_0.DetailLevel}");
					BoundingBoxXYZ boundingBoxXYZ = ((Element)familyInstance_0).get_BoundingBox(view_0);
					XYZ xYZ = ((boundingBoxXYZ == null) ? XYZ.Zero : ((boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0));
					XYZ rightDirection = view_0.RightDirection;
					XYZ upDirection = view_0.UpDirection;
					if (!o4ZCwMuRUPu.IsBendingDetailAbove)
					{
						xYZ2 = xYZ + rightDirection * (o4ZCwMuRUPu.BendingDetailOffsetX / 304.8) + rightDirection * (double_1 / 304.8) + upDirection * (double_0 / 304.8);
					}
					else
					{
						double num = ((boundingBoxXYZ == null) ? 0.0 : (Math.Abs(upDirection.DotProduct(boundingBoxXYZ.Max - boundingBoxXYZ.Min)) / 2.0));
						xYZ2 = xYZ + upDirection * num + upDirection * (o4ZCwMuRUPu.BendingDetailOffsetX / 304.8) + rightDirection * (double_1 / 304.8);
					}
					LogHelper.Log($"[BD] Position: offsetX={o4ZCwMuRUPu.BendingDetailOffsetX}mm, extraX={double_1}mm, Above={o4ZCwMuRUPu.IsBendingDetailAbove}");
					element = HdRCwN9jiiU;
					if (element.GetType() != QVDCwxs7Ysy)
					{
						element = EfoCwl90opX.GetElement(element.Id);
						if (element != null)
						{
							obj = element.GetType().FullName;
							if (obj != null)
							{
								goto IL_02c2;
							}
						}
						else
						{
							obj = null;
						}
						obj = "NULL";
						goto IL_02c2;
					}
					goto IL_02cc;
				}
				LogHelper.WjZndVAcK3k("Cannot find any RebarBendingDetailType in the project.");
				goto end_IL_001b;
				IL_02cc:
				LogHelper.Log($"[BD] bdType: {element?.Name} (Id: {element?.Id}, Class: {element?.GetType().FullName})");
				LogHelper.Log($"[BD] stirrup: Id={rebar_0.Id}, Positions={rebar_0.NumberOfBarPositions}");
				LogHelper.Log($"[BD] position: {xYZ2}");
				try
				{
					ElementId hostId = rebar_0.GetHostId();
					Element element2 = EfoCwl90opX.GetElement(hostId);
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(46, 4);
					defaultInterpolatedStringHandler.AppendLiteral("[BD] Rebar Host: Id=");
					defaultInterpolatedStringHandler.AppendFormatted(hostId);
					defaultInterpolatedStringHandler.AppendLiteral(", Name=");
					object obj2;
					if (element2 == null)
					{
						obj2 = null;
					}
					else
					{
						obj2 = element2.Name;
						if (obj2 != null)
						{
							goto IL_0424;
						}
					}
					obj2 = "NULL";
					goto IL_0424;
					IL_05b3:
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2;
					object obj3;
					defaultInterpolatedStringHandler2.AppendFormatted((string?)obj3);
					defaultInterpolatedStringHandler2.AppendLiteral(" (Id=");
					Parameter parameter;
					defaultInterpolatedStringHandler2.AppendFormatted(parameter.AsElementId());
					defaultInterpolatedStringHandler2.AppendLiteral(")");
					LogHelper.Log(defaultInterpolatedStringHandler2.ToStringAndClear());
					goto end_IL_03cf;
					IL_046a:
					object obj4;
					defaultInterpolatedStringHandler.AppendFormatted((string?)obj4);
					LogHelper.Log(defaultInterpolatedStringHandler.ToStringAndClear());
					LogHelper.Log($"[BD] Column param: Id={familyInstance_0.Id}, Name={familyInstance_0.Name}");
					LogHelper.Log($"[BD] Host matches Column: {hostId == familyInstance_0.Id}");
					if (element2 != null)
					{
						BoundingBoxXYZ boundingBoxXYZ2 = element2.get_BoundingBox(view_0);
						LogHelper.Log($"[BD] Host visible in view: {boundingBoxXYZ2 != null}");
					}
					try
					{
						bool value = rebar_0.IsUnobscuredInView(view_0);
						LogHelper.Log($"[BD] Stirrup IsUnobscured: {value}");
					}
					catch (Exception ex)
					{
						LogHelper.Log("[BD] Cannot check unobscured: " + ex.Message);
					}
					parameter = ((Element)rebar_0).get_Parameter(BuiltInParameter.REBAR_SHAPE);
					if (parameter != null)
					{
						Element element3 = EfoCwl90opX.GetElement(parameter.AsElementId());
						defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(24, 2);
						defaultInterpolatedStringHandler2.AppendLiteral("[BD] Rebar Shape: ");
						if (element3 != null)
						{
							obj3 = element3.Name;
							if (obj3 != null)
							{
								goto IL_05b3;
							}
						}
						else
						{
							obj3 = null;
						}
						obj3 = "NULL";
						goto IL_05b3;
					}
					goto end_IL_03cf;
					IL_0447:
					object obj5;
					defaultInterpolatedStringHandler.AppendFormatted((string?)obj5);
					defaultInterpolatedStringHandler.AppendLiteral(", Class=");
					if (element2 == null)
					{
						obj4 = null;
					}
					else
					{
						obj4 = element2.GetType().Name;
						if (obj4 != null)
						{
							goto IL_046a;
						}
					}
					obj4 = "N/A";
					goto IL_046a;
					IL_0424:
					defaultInterpolatedStringHandler.AppendFormatted((string?)obj2);
					defaultInterpolatedStringHandler.AppendLiteral(", Category=");
					if (element2 == null)
					{
						obj5 = null;
					}
					else
					{
						Category category = element2.Category;
						if (category == null)
						{
							obj5 = null;
						}
						else
						{
							obj5 = category.Name;
							if (obj5 != null)
							{
								goto IL_0447;
							}
						}
					}
					obj5 = "N/A";
					goto IL_0447;
					end_IL_03cf:;
				}
				catch (Exception ex2)
				{
					LogHelper.WjZndVAcK3k("[BD] Host diagnostic failed: " + ex2.Message);
				}
				ElementId viewTemplateId = view_0.ViewTemplateId;
				bool flag = false;
				try
				{
					if (!(viewTemplateId != null) || !(viewTemplateId != ElementId.InvalidElementId))
					{
						goto IL_06bf;
					}
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(30, 2);
					defaultInterpolatedStringHandler3.AppendLiteral("[BD] View has template: ");
					Element element4 = EfoCwl90opX.GetElement(viewTemplateId);
					object obj6;
					if (element4 == null)
					{
						obj6 = null;
					}
					else
					{
						obj6 = element4.Name;
						if (obj6 != null)
						{
							goto IL_0712;
						}
					}
					obj6 = "?";
					goto IL_0712;
					IL_06bf:
					if (view_0.DetailLevel == ViewDetailLevel.Fine)
					{
						LogHelper.Log("[BD] DetailLevel already Fine");
					}
					else
					{
						view_0.DetailLevel = ViewDetailLevel.Fine;
						LogHelper.Log("[BD] DetailLevel set to Fine (after template removal)");
					}
					EfoCwl90opX.Regenerate();
					LogHelper.Log($"[BD] Regenerated. DetailLevel confirmed: {view_0.DetailLevel}");
					goto end_IL_06a7;
					IL_0712:
					defaultInterpolatedStringHandler3.AppendFormatted((string?)obj6);
					defaultInterpolatedStringHandler3.AppendLiteral(" (Id=");
					defaultInterpolatedStringHandler3.AppendFormatted(viewTemplateId);
					defaultInterpolatedStringHandler3.AppendLiteral(")");
					LogHelper.Log(defaultInterpolatedStringHandler3.ToStringAndClear());
					view_0.ViewTemplateId = ElementId.InvalidElementId;
					flag = true;
					LogHelper.Log("[BD] Template temporarily removed");
					goto IL_06bf;
					end_IL_06a7:;
				}
				catch (Exception ex3)
				{
					LogHelper.WjZndVAcK3k("[BD] Template/DetailLevel setup failed: " + ex3.Message);
				}
				View view = null;
				try
				{
					view = nt9CwegfEYo.ActiveView;
					if (view?.Id != view_0.Id)
					{
						nt9CwegfEYo.ActiveView = view_0;
						LogHelper.Log($"[BD] Switched active view to: {view_0.Name} (Id={view_0.Id})");
					}
				}
				catch (Exception ex4)
				{
					LogHelper.WjZndVAcK3k("[BD] Cannot switch active view: " + ex4.Message);
				}
				bool flag2 = false;
				try
				{
					if (element != null)
					{
						bool flag3 = false;
						ViewSection viewSection = view_0 as ViewSection;
						try
						{
							if (viewSection != null)
							{
								Parameter parameter2 = ((Element)viewSection).get_Parameter(BuiltInParameter.VIEWER_BOUND_FAR_CLIPPING);
								if (parameter2 != null)
								{
									int num2 = parameter2.AsInteger();
									LogHelper.Log($"[BD] FarClipParam value={num2} (0=NoClip, 1=ClipWithLine, 2=ClipWithoutLine)");
									if (num2 != 0)
									{
										flag3 = true;
										parameter2.Set(0);
										EfoCwl90opX.Regenerate();
										LogHelper.Log("[BD] Far Clipping DISABLED temporarily");
									}
								}
							}
						}
						catch (Exception ex5)
						{
							LogHelper.WjZndVAcK3k("[BD] Could not modify FarClip: " + ex5.Message);
						}
						int[] array = new int[2] { 0, 1 };
						foreach (int num4 in array)
						{
							if (flag2)
							{
								break;
							}
							try
							{
								LogHelper.Log($"[BD] Reflection Create: ViewId={view_0.Id} ({view_0.Name}), ViewType={view_0.ViewType}, SubKey={num4}");
								object[] parameters = new object[7] { EfoCwl90opX, view_0.Id, rebar_0.Id, num4, element, xYZ2, 0.0 };
								if (((MethodBase)bjjCwmqgcDF).Invoke((object?)null, parameters) is Element element5)
								{
									LogHelper.Log($"[SUCCESS] Created Native BD (SubKey={num4}) for Stirrup {rebar_0.Id}, BD Element: {element5.Id}");
									flag2 = true;
								}
							}
							catch (Exception ex6)
							{
								LogHelper.WjZndVAcK3k($"[BD] FAILED SubKey={num4}: [{ex6.GetType().Name}] {ex6.Message.Replace("\r\n", " ")}");
							}
						}
						if (flag3 && viewSection != null)
						{
							try
							{
								((Element)viewSection).get_Parameter(BuiltInParameter.VIEWER_BOUND_FAR_CLIPPING)?.Set(2);
								LogHelper.Log("[BD] Far Clipping RESTORED");
							}
							catch
							{
							}
						}
					}
					else
					{
						LogHelper.WjZndVAcK3k("[BD] bdType is null, cannot create BD");
					}
				}
				catch (Exception ex7)
				{
					LogHelper.dJPnYzDI6v1("[BD] BD creation outer error", ex7);
				}
				finally
				{
					if (flag && viewTemplateId != null && viewTemplateId != ElementId.InvalidElementId)
					{
						try
						{
							view_0.ViewTemplateId = viewTemplateId;
							LogHelper.Log("[BD] View template restored");
						}
						catch (Exception ex8)
						{
							LogHelper.WjZndVAcK3k("[BD] Failed to restore template: " + ex8.Message);
						}
					}
					if (view != null && view.IsValidObject && view.Id != view_0.Id)
					{
						try
						{
							nt9CwegfEYo.ActiveView = view;
							LogHelper.Log("[BD] Original active view restored");
						}
						catch
						{
						}
					}
				}
				if (flag2)
				{
					return;
				}
				LogHelper.WjZndVAcK3k($"[BD] All strategies failed for Stirrup {rebar_0.Id}. Falling back to detail lines.");
				goto end_IL_001b;
				IL_02c2:
				LogHelper.Log("[BD] Re-fetched BD Type: " + (string?)obj);
				goto IL_02cc;
				end_IL_001b:;
			}
			catch (Exception ex9)
			{
				LogHelper.WjZndVAcK3k($"Bending Detail Create failed: {ex9.GetType().Name} - {ex9.Message}. Falling back to lines.");
			}
		}
		yJ3Chaman2C(view_0, rebar_0, familyInstance_0);
	}

	private void yJ3Chaman2C(View view_0, Rebar rebar_0, FamilyInstance familyInstance_0)
	{
		IList<Curve> list = rebar_0.GetShapeDrivenAccessor().ComputeDrivingCurves();
		if (((Element)familyInstance_0).get_BoundingBox(view_0) == null)
		{
			return;
		}
		Transform transform = Transform.CreateTranslation(view_0.RightDirection * (o4ZCwMuRUPu.BendingDetailOffsetX / 304.8));
		foreach (Curve item in list)
		{
			Curve geometryCurve = item.CreateTransformed(transform);
			try
			{
				EfoCwl90opX.Create.NewDetailCurve(view_0, geometryCurve);
			}
			catch
			{
			}
		}
	}

	private void CTPChKQi3tg(View view_0, FamilyInstance familyInstance_0, List<Rebar> list_0, List<Rebar> list_1)
	{
		BoundingBoxXYZ boundingBoxXYZ = ((Element)familyInstance_0).get_BoundingBox(view_0);
		if (boundingBoxXYZ == null)
		{
			return;
		}
		XYZ rightDirection = view_0.RightDirection;
		XYZ upDirection = view_0.UpDirection;
		XYZ xYZ = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
		double num = Math.Abs(upDirection.DotProduct(boundingBoxXYZ.Max - boundingBoxXYZ.Min)) / 2.0;
		TextNoteType textNoteType = null;
		if (!string.IsNullOrEmpty(o4ZCwMuRUPu.SelectedTextTypeName))
		{
			textNoteType = new FilteredElementCollector(EfoCwl90opX).OfClass(typeof(TextNoteType)).Cast<TextNoteType>().FirstOrDefault((TextNoteType textNoteType2) => textNoteType2.Name == o4ZCwMuRUPu.SelectedTextTypeName);
		}
		if (textNoteType == null)
		{
			textNoteType = new FilteredElementCollector(EfoCwl90opX).OfClass(typeof(TextNoteType)).Cast<TextNoteType>().FirstOrDefault();
		}
		if (textNoteType == null)
		{
			return;
		}
		GraphicsStyle graphicsStyle = null;
		if (!string.IsNullOrEmpty(o4ZCwMuRUPu.SelectedDetailLineStyleName))
		{
			Category category = EfoCwl90opX.Settings.Categories.get_Item(BuiltInCategory.OST_Lines);
			if (category != null)
			{
				graphicsStyle = (from Category c in category.SubCategories
					select c.GetGraphicsStyle(GraphicsStyleType.Projection)).FirstOrDefault((GraphicsStyle gs) => gs != null && gs.Name == o4ZCwMuRUPu.SelectedDetailLineStyleName);
			}
		}
		HashSet<ElementId> OLoRixQKGLS = new HashSet<ElementId>(new FilteredElementCollector(EfoCwl90opX, view_0.Id).OfClass(typeof(Rebar)).ToElementIds());
		List<Rebar> list = list_0.Where((Rebar r) => H8qCwV6UXYr(r, view_0)).ToList();
		List<Rebar> list2 = list.Where((Rebar r) => OLoRixQKGLS.Contains(r.Id)).ToList();
		if (list2.Count < list.Count && list.Count > 0)
		{
			list2 = list;
		}
		if (!list2.Any() && list_0.Any())
		{
			list2 = list_0;
		}
		string text = "?";
		if (list2.Any())
		{
			Dictionary<double, int> dictionary = new Dictionary<double, int>();
			foreach (Rebar item4 in list2)
			{
				double key = 0.0;
				try
				{
					Parameter parameter = ((Element)item4).get_Parameter(BuiltInParameter.REBAR_BAR_DIAMETER);
					if (parameter != null)
					{
						key = Math.Round(parameter.AsDouble() * 304.8, 0);
					}
				}
				catch
				{
				}
				if (!dictionary.ContainsKey(key))
				{
					dictionary[key] = 0;
				}
				dictionary[key] += item4.Quantity;
			}
			IEnumerable<string> values = from kv in dictionary
				orderby kv.Key descending
				select $"{kv.Value}Ø{kv.Key:0}";
			text = string.Join(" + ", values);
		}
		string text2 = "?";
		string text3 = "?";
		string item = "";
		string item2 = "";
		string item3 = "";
		List<Rebar> list_2 = new List<Rebar>();
		List<Rebar> list_3 = new List<Rebar>();
		List<Rebar> list_4 = new List<Rebar>();
		List<Rebar> list_5 = new List<Rebar>();
		bool isSeparateStructuralStirrup;
		if (isSeparateStructuralStirrup = o4ZCwMuRUPu.IsSeparateStructuralStirrup)
		{
			item3 = o4ZCwMuRUPu.TableLabelStructural ?? "C.TẠO";
		}
		foreach (Rebar item5 in list_1)
		{
			string text4 = "";
			try
			{
				Parameter parameter2 = ((Element)item5).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
				object obj2;
				if (parameter2 != null)
				{
					obj2 = parameter2.AsString();
					if (obj2 != null)
					{
						goto IL_01f9;
					}
				}
				else
				{
					obj2 = null;
				}
				obj2 = "";
				goto IL_01f9;
				IL_01f9:
				text4 = (string)obj2;
			}
			catch
			{
			}
			string string_ = sFgCh2O70lI(item5);
			bool num2 = gquChWhI1wp(item5, string_, text4) || text4.IndexOf("DaiCauTao", StringComparison.OrdinalIgnoreCase) >= 0 || text4.IndexOf("DaiMoc", StringComparison.OrdinalIgnoreCase) >= 0 || text4.IndexOf("C.Tao", StringComparison.OrdinalIgnoreCase) >= 0 || text4.IndexOf("CauTao", StringComparison.OrdinalIgnoreCase) >= 0;
			bool flag = false;
			if (text4.IndexOf("_Nhip", StringComparison.OrdinalIgnoreCase) >= 0 || text4.IndexOf("MID", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				flag = true;
			}
			if (!num2)
			{
				if (!flag)
				{
					list_2.Add(item5);
				}
				else
				{
					list_3.Add(item5);
				}
			}
			else if (!flag)
			{
				list_4.Add(item5);
			}
			else
			{
				list_5.Add(item5);
			}
		}
		if (!list_2.Any() && list_4.Any())
		{
			list_2 = list_4;
		}
		LODChAqNuDL(list_1, view_0, familyInstance_0, out list_2, out list_3, out list_4, out list_5);
		text2 = HTPCh4nk9c8(list_2);
		text3 = HTPCh4nk9c8(list_3);
		if (isSeparateStructuralStirrup)
		{
			item = ((!list_4.Any()) ? "" : HTPCh4nk9c8(list_4));
			item2 = ((!list_5.Any()) ? "" : HTPCh4nk9c8(list_5));
		}
		LogHelper.Log($"[TABLE] Main: {text}, Top: {text2}, Mid: {text3}, SepStruct: {isSeparateStructuralStirrup}");
		double num3 = o4ZCwMuRUPu.TableRowHeight / 304.8;
		double num4 = o4ZCwMuRUPu.TableColWidth1 / 304.8;
		double num5 = o4ZCwMuRUPu.TableColWidth2 / 304.8;
		double num6 = ((!isSeparateStructuralStirrup) ? 0.0 : (o4ZCwMuRUPu.TableColWidth3 / 304.8));
		double num7 = num4 + num5 + num6;
		double num8 = 3.0 * num3;
		XYZ xYZ2 = xYZ + upDirection * (num + o4ZCwMuRUPu.TableOffsetY / 304.8) + rightDirection * (o4ZCwMuRUPu.TableOffsetX / 304.8) - rightDirection * (num7 / 2.0);
		for (int num9 = 0; num9 <= 3; num9++)
		{
			XYZ xYZ3 = xYZ2 + upDirection * ((double)num9 * num3);
			XYZ endpoint = xYZ3 + rightDirection * num7;
			Line geometryCurve = Line.CreateBound(xYZ3, endpoint);
			try
			{
				DetailCurve detailCurve = EfoCwl90opX.Create.NewDetailCurve(view_0, geometryCurve);
				if (graphicsStyle != null && detailCurve != null)
				{
					detailCurve.LineStyle = graphicsStyle;
				}
			}
			catch
			{
			}
		}
		List<double> list3 = new List<double>
		{
			0.0,
			num4,
			num4 + num5
		};
		if (isSeparateStructuralStirrup)
		{
			list3.Add(num7);
		}
		foreach (double item6 in list3)
		{
			XYZ xYZ4 = xYZ2 + rightDirection * item6;
			XYZ endpoint2 = xYZ4 + upDirection * num8;
			Line geometryCurve2 = Line.CreateBound(xYZ4, endpoint2);
			try
			{
				DetailCurve detailCurve2 = EfoCwl90opX.Create.NewDetailCurve(view_0, geometryCurve2);
				if (graphicsStyle != null && detailCurve2 != null)
				{
					detailCurve2.LineStyle = graphicsStyle;
				}
			}
			catch
			{
			}
		}
		(string, string, string)[] array = new (string, string, string)[3]
		{
			(o4ZCwMuRUPu.TableLabel1 ?? "THÉP CHỦ", text, item3),
			(o4ZCwMuRUPu.TableLabel2 ?? "ĐAI TRÊN & DƯỚI", text2, item),
			(o4ZCwMuRUPu.TableLabel3 ?? "ĐAI GIỮA", text3, item2)
		};
		double num10 = 0.09842519685039369;
		double num11 = (((Element)textNoteType).get_Parameter(BuiltInParameter.TEXT_SIZE)?.AsDouble() ?? (5.0 / 762.0)) * (double)view_0.Scale;
		for (int num12 = 0; num12 < 3; num12++)
		{
			int num13 = num12;
			double num14 = (double)(2 - num13) * num3 + num3 / 2.0 + num11 / 2.0;
			XYZ position = xYZ2 + upDirection * num14 + rightDirection * num10;
			try
			{
				TextNote.Create(EfoCwl90opX, view_0.Id, position, array[num12].Item1, textNoteType.Id);
			}
			catch
			{
			}
			XYZ position2 = xYZ2 + upDirection * num14 + rightDirection * (num4 + num10);
			try
			{
				TextNote.Create(EfoCwl90opX, view_0.Id, position2, array[num12].Item2, textNoteType.Id);
			}
			catch
			{
			}
			if (isSeparateStructuralStirrup)
			{
				XYZ position3 = xYZ2 + upDirection * num14 + rightDirection * (num4 + num5 + num10);
				try
				{
					TextNote.Create(EfoCwl90opX, view_0.Id, position3, array[num12].Item3, textNoteType.Id);
				}
				catch
				{
				}
			}
		}
		try
		{
			if (view_0.CropBoxActive)
			{
				XYZ point = xYZ2;
				XYZ point2 = xYZ2 + upDirection * num8 + rightDirection * num7;
				BoundingBoxXYZ cropBox = view_0.CropBox;
				Transform transform = cropBox.Transform;
				XYZ xYZ5 = transform.Inverse.OfPoint(point);
				XYZ xYZ6 = transform.Inverse.OfPoint(point2);
				double num15 = 125.0 / 762.0;
				double num16 = Math.Min(xYZ5.X, xYZ6.X) - num15;
				double num17 = Math.Max(xYZ5.X, xYZ6.X) + num15;
				double num18 = Math.Max(xYZ5.Y, xYZ6.Y) + num15;
				bool flag2 = false;
				double x = cropBox.Min.X;
				double x2 = cropBox.Max.X;
				double y = cropBox.Max.Y;
				if (!(num16 >= cropBox.Min.X))
				{
					x = num16;
					flag2 = true;
				}
				if (!(num17 <= cropBox.Max.X))
				{
					x2 = num17;
					flag2 = true;
				}
				if (!(num18 <= cropBox.Max.Y))
				{
					y = num18;
					flag2 = true;
				}
				if (flag2)
				{
					cropBox.Min = new XYZ(x, cropBox.Min.Y, cropBox.Min.Z);
					cropBox.Max = new XYZ(x2, y, cropBox.Max.Z);
					view_0.CropBox = cropBox;
					LogHelper.Log("[TABLE] Extended crop view to cover annotation table");
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.WjZndVAcK3k("Extend crop view failed: " + ex.Message);
		}
		LogHelper.Log("[TABLE] Annotation table created with 3 rows");
	}

	private void INfChEJqH0x(View view_0, FamilyInstance familyInstance_0, List<Rebar> list_0)
	{
		BoundingBoxXYZ boundingBoxXYZ = ((Element)familyInstance_0).get_BoundingBox(view_0);
		if (boundingBoxXYZ == null || !list_0.Any())
		{
			return;
		}
		TextNoteType textNoteType = null;
		if (!string.IsNullOrEmpty(o4ZCwMuRUPu.SelectedDiameterLabelTextTypeName))
		{
			textNoteType = new FilteredElementCollector(EfoCwl90opX).OfClass(typeof(TextNoteType)).Cast<TextNoteType>().FirstOrDefault((TextNoteType textNoteType_0) => textNoteType_0.Name == o4ZCwMuRUPu.SelectedDiameterLabelTextTypeName);
		}
		if (textNoteType == null && !string.IsNullOrEmpty(o4ZCwMuRUPu.SelectedTextTypeName))
		{
			textNoteType = new FilteredElementCollector(EfoCwl90opX).OfClass(typeof(TextNoteType)).Cast<TextNoteType>().FirstOrDefault((TextNoteType textNoteType_0) => textNoteType_0.Name == o4ZCwMuRUPu.SelectedTextTypeName);
		}
		if (textNoteType == null)
		{
			textNoteType = new FilteredElementCollector(EfoCwl90opX).OfClass(typeof(TextNoteType)).Cast<TextNoteType>().FirstOrDefault();
		}
		if (textNoteType == null)
		{
			return;
		}
		XYZ rightDirection = view_0.RightDirection;
		XYZ upDirection = view_0.UpDirection;
		XYZ viewDirection = view_0.ViewDirection;
		XYZ xYZ = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
		double num = Math.Abs(rightDirection.DotProduct(boundingBoxXYZ.Max - boundingBoxXYZ.Min)) / 2.0;
		double num2 = Math.Abs(upDirection.DotProduct(boundingBoxXYZ.Max - boundingBoxXYZ.Min)) / 2.0;
		double num3 = o4ZCwMuRUPu.DiameterLabelOffset / 304.8;
		double num4 = (((Element)textNoteType).get_Parameter(BuiltInParameter.TEXT_SIZE)?.AsDouble() ?? (5.0 / 762.0)) * (double)view_0.Scale;
		foreach (Rebar item in list_0)
		{
			try
			{
				double value = 0.0;
				Parameter parameter = ((Element)item).get_Parameter(BuiltInParameter.REBAR_BAR_DIAMETER);
				if (parameter != null)
				{
					value = Math.Round(parameter.AsDouble() * 304.8, 0);
				}
				string text = $"Ø{value:0}";
				XYZ xYZ2;
				try
				{
					IList<Curve> centerlineCurves = item.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeOnlyPlanarCurves, 0);
					if (centerlineCurves == null || centerlineCurves.Count <= 0)
					{
						BoundingBoxXYZ boundingBoxXYZ2 = ((Element)item).get_BoundingBox(view_0);
						if (boundingBoxXYZ2 != null)
						{
							xYZ2 = (boundingBoxXYZ2.Min + boundingBoxXYZ2.Max) / 2.0;
							goto end_IL_0168;
						}
						continue;
					}
					xYZ2 = centerlineCurves[0].Evaluate(0.5, normalized: true);
					end_IL_0168:;
				}
				catch
				{
					BoundingBoxXYZ boundingBoxXYZ3 = ((Element)item).get_BoundingBox(view_0);
					if (boundingBoxXYZ3 != null)
					{
						xYZ2 = (boundingBoxXYZ3.Min + boundingBoxXYZ3.Max) / 2.0;
						goto end_IL_01d7;
					}
					continue;
					end_IL_01d7:;
				}
				double num5 = rightDirection.DotProduct(xYZ2 - xYZ);
				double num6 = upDirection.DotProduct(xYZ2 - xYZ);
				double num7 = ((num <= 0.0) ? 0.0 : (Math.Abs(num5) / num));
				double num8 = ((num2 <= 0.0) ? 0.0 : (Math.Abs(num6) / num2));
				bool flag = false;
				XYZ xYZ3;
				if (num7 < num8)
				{
					flag = true;
					double num9 = ((!(num6 < 0.0)) ? 1 : (-1));
					xYZ3 = xYZ + upDirection * (num9 * (num2 + num3)) + rightDirection * num5;
				}
				else
				{
					double num10 = ((!(num5 < 0.0)) ? 1 : (-1));
					xYZ3 = xYZ + rightDirection * (num10 * (num + num3)) + upDirection * num6 + upDirection * (num4 / 2.0);
				}
				TextNote textNote = TextNote.Create(EfoCwl90opX, view_0.Id, xYZ3, text, textNoteType.Id);
				if (textNote != null)
				{
					textNote.HorizontalAlignment = HorizontalTextAlignment.Center;
					if (flag)
					{
						Line axis = Line.CreateUnbound(xYZ3, viewDirection);
						ElementTransformUtils.RotateElement(EfoCwl90opX, textNote.Id, axis, Math.PI / 2.0);
						ElementTransformUtils.MoveElement(EfoCwl90opX, textNote.Id, -rightDirection * (num4 / 2.0));
					}
				}
			}
			catch (Exception ex)
			{
				LogHelper.WjZndVAcK3k($"[DIAM-LABEL] Failed for rebar {item.Id}: {ex.Message}");
			}
		}
		LogHelper.Log($"[DIAM-LABEL] Created diameter labels for {list_0.Count} main bars");
	}

	private string HTPCh4nk9c8(List<Rebar> list_0)
	{
		if (list_0.Any())
		{
			try
			{
				Rebar rebar = list_0[0];
				double value = 0.0;
				double num = 0.0;
				Parameter parameter = ((Element)rebar).get_Parameter(BuiltInParameter.REBAR_BAR_DIAMETER);
				if (parameter != null)
				{
					value = Math.Round(parameter.AsDouble() * 304.8, 0);
				}
				try
				{
					if (rebar.LayoutRule != RebarLayoutRule.Single)
					{
						num = Math.Round(rebar.MaxSpacing * 304.8, 0);
					}
				}
				catch
				{
					try
					{
						Parameter parameter2 = rebar.LookupParameter("Spacing");
						if (parameter2 != null)
						{
							num = Math.Round(parameter2.AsDouble() * 304.8, 0);
						}
					}
					catch
					{
					}
				}
				if (!(num <= 0.0))
				{
					return $"Ø{value:0}a{num:0}";
				}
				return $"Ø{value:0}";
			}
			catch
			{
				return "?";
			}
		}
		return "-";
	}

	private FamilyInstance xxfChoDl5ZK(View view_0, List<FamilyInstance> list_0)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return null;
		}
		if (list_0.Count == 1 || view_0 == null)
		{
			return list_0.FirstOrDefault();
		}
		XYZ OkbRij5nnrX = view_0.Origin;
		double num = 125.0 / 762.0;
		foreach (FamilyInstance item in list_0)
		{
			try
			{
				BoundingBoxXYZ boundingBoxXYZ = ((Element)item).get_BoundingBox((View)null);
				if (boundingBoxXYZ == null || !(OkbRij5nnrX.Z >= boundingBoxXYZ.Min.Z - num) || !(OkbRij5nnrX.Z <= boundingBoxXYZ.Max.Z + num))
				{
					continue;
				}
				return item;
			}
			catch
			{
			}
		}
		return list_0.OrderBy((FamilyInstance c) =>
		{
			try
			{
				BoundingBoxXYZ boundingBoxXYZ2 = ((Element)c).get_BoundingBox((View)null);
				if (boundingBoxXYZ2 != null)
				{
					return Math.Abs((boundingBoxXYZ2.Min.Z + boundingBoxXYZ2.Max.Z) * 0.5 - OkbRij5nnrX.Z);
				}
			}
			catch
			{
			}
			return double.MaxValue;
		}).FirstOrDefault();
	}

	private void QqZChk7RQwX(FamilyInstance familyInstance_0, List<Rebar> list_0)
	{
		if (familyInstance_0 == null || list_0 == null)
		{
			return;
		}
		try
		{
			BoundingBoxXYZ boundingBoxXYZ = ((Element)familyInstance_0).get_BoundingBox((View)null);
			if (boundingBoxXYZ == null)
			{
				return;
			}
			double num = 0.19685039370078738;
			double num2 = 125.0 / 381.0;
			double num3 = boundingBoxXYZ.Min.X - num;
			double num4 = boundingBoxXYZ.Max.X + num;
			double num5 = boundingBoxXYZ.Min.Y - num;
			double num6 = boundingBoxXYZ.Max.Y + num;
			Outline outline = new Outline(new XYZ(num3, num5, boundingBoxXYZ.Min.Z - num2), new XYZ(num4, num6, boundingBoxXYZ.Max.Z + num2));
			HashSet<ElementId> T73RicXoSqW = new HashSet<ElementId>(list_0.Select((Rebar r) => r.Id));
			foreach (Rebar item in from Rebar r in new FilteredElementCollector(EfoCwl90opX).OfClass(typeof(Rebar)).WherePasses(new BoundingBoxIntersectsFilter(outline))
				where r != null && !T73RicXoSqW.Contains(r.Id)
				select r)
			{
				try
				{
					ElementId hostId = item.GetHostId();
					if (hostId != null && hostId != ElementId.InvalidElementId && hostId != familyInstance_0.Id)
					{
						Element element = EfoCwl90opX.GetElement(hostId);
						if (element?.Category != null)
						{
							long num7 = element.Category.Id.bqynAg4Pog4();
							if (num7 != -2001330L && num7 != -2001300L)
							{
								continue;
							}
						}
					}
				}
				catch
				{
				}
				BoundingBoxXYZ boundingBoxXYZ2 = ((Element)item).get_BoundingBox((View)null);
				if (boundingBoxXYZ2 == null || boundingBoxXYZ2.Max.Z < boundingBoxXYZ.Min.Z - num2 || boundingBoxXYZ2.Min.Z > boundingBoxXYZ.Max.Z + num2)
				{
					continue;
				}
				XYZ xYZ = (boundingBoxXYZ2.Min + boundingBoxXYZ2.Max) * 0.5;
				bool flag;
				if (!(flag = !(xYZ.X < num3) && xYZ.X <= num4 && xYZ.Y >= num5 && xYZ.Y <= num6))
				{
					try
					{
						IList<Curve> list = item.GetShapeDrivenAccessor()?.ComputeDrivingCurves();
						if (list == null || list.Count == 0)
						{
							list = item.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeOnlyPlanarCurves, 0);
						}
						if (list != null)
						{
							foreach (Curve item2 in list)
							{
								if (item2 == null || item2.Length < 0.49212598425196846)
								{
									continue;
								}
								XYZ endPoint = item2.GetEndPoint(0);
								XYZ endPoint2 = item2.GetEndPoint(1);
								if (Math.Abs((endPoint2 - endPoint).Normalize().Z) > 0.75)
								{
									double num8 = 0.5 * (endPoint.X + endPoint2.X);
									double num9 = 0.5 * (endPoint.Y + endPoint2.Y);
									double num10 = Math.Min(endPoint.Z, endPoint2.Z);
									double num11 = Math.Max(endPoint.Z, endPoint2.Z);
									if (num8 >= num3 && num8 <= num4 && num9 >= num5 && num9 <= num6 && num11 >= boundingBoxXYZ.Min.Z - num2 && !(num10 > boundingBoxXYZ.Max.Z + num2))
									{
										flag = true;
										break;
									}
								}
							}
						}
					}
					catch
					{
					}
				}
				if (flag)
				{
					list_0.Add(item);
					T73RicXoSqW.Add(item.Id);
				}
			}
		}
		catch
		{
		}
	}

	private void LODChAqNuDL(List<Rebar> list_0, View view_0, FamilyInstance familyInstance_0, out List<Rebar> list_1, out List<Rebar> list_2, out List<Rebar> list_3, out List<Rebar> list_4)
	{
		List<Rebar> list = new List<Rebar>();
		List<Rebar> list2 = new List<Rebar>();
		if (list_0 != null)
		{
			foreach (Rebar item in list_0)
			{
				if (item == null)
				{
					continue;
				}
				string text = "";
				try
				{
					Parameter parameter = ((Element)item).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
					object obj;
					if (parameter != null)
					{
						obj = parameter.AsString();
						if (obj != null)
						{
							goto IL_0069;
						}
					}
					else
					{
						obj = null;
					}
					obj = "";
					goto IL_0069;
					IL_0069:
					text = (string)obj;
				}
				catch
				{
				}
				string string_ = sFgCh2O70lI(item);
				if (!gquChWhI1wp(item, string_, text) && text.IndexOf("DaiCauTao", StringComparison.OrdinalIgnoreCase) < 0 && text.IndexOf("DaiMoc", StringComparison.OrdinalIgnoreCase) < 0 && text.IndexOf("C.Tao", StringComparison.OrdinalIgnoreCase) < 0 && text.IndexOf("CauTao", StringComparison.OrdinalIgnoreCase) < 0)
				{
					list.Add(item);
				}
				else
				{
					list2.Add(item);
				}
			}
		}
		if (!list.Any() && list2.Any())
		{
			list = new List<Rebar>(list2);
		}
		FZeChF9SaFj(list, view_0, familyInstance_0, out list_1, out list_2);
		FZeChF9SaFj(list2, view_0, familyInstance_0, out list_3, out list_4);
	}

	private void FZeChF9SaFj(List<Rebar> list_0, View view_0, FamilyInstance familyInstance_0, out List<Rebar> list_1, out List<Rebar> list_2)
	{
		list_1 = new List<Rebar>();
		list_2 = new List<Rebar>();
		if (list_0 == null || !list_0.Any())
		{
			return;
		}
		List<Rebar> list = list_0.Where((Rebar s) =>
		{
			string text = "";
			try
			{
				Parameter parameter2 = ((Element)s).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
				object obj5;
				if (parameter2 == null)
				{
					obj5 = null;
				}
				else
				{
					obj5 = parameter2.AsString();
					if (obj5 != null)
					{
						goto IL_002a;
					}
				}
				obj5 = "";
				goto IL_002a;
				IL_002a:
				text = (string)obj5;
			}
			catch
			{
			}
			if (text.IndexOf("DaiChoMong", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return false;
			}
			return text.IndexOf("DamGiao", StringComparison.OrdinalIgnoreCase) < 0;
		}).ToList();
		List<Rebar> list2 = ((!list.Any()) ? list_0 : list);
		double cVaRi34c3EH = (view_0?.Origin?.Z).GetValueOrDefault();
		List<(Rebar, string, double, double, double, double)> list3 = new List<(Rebar, string, double, double, double, double)>();
		foreach (Rebar item4 in list2)
		{
			string item = "";
			try
			{
				Parameter parameter = ((Element)item4).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
				object obj;
				if (parameter != null)
				{
					obj = parameter.AsString();
					if (obj != null)
					{
						goto IL_00bf;
					}
				}
				else
				{
					obj = null;
				}
				obj = "";
				goto IL_00bf;
				IL_00bf:
				item = (string)obj;
			}
			catch
			{
			}
			double num = 0.0;
			double num2 = 0.0;
			double item2 = 0.0;
			try
			{
				BoundingBoxXYZ boundingBoxXYZ = ((Element)item4).get_BoundingBox((View)null);
				if (boundingBoxXYZ != null)
				{
					num = boundingBoxXYZ.Min.Z;
					num2 = boundingBoxXYZ.Max.Z;
					item2 = (num + num2) * 0.5;
				}
			}
			catch
			{
			}
			double item3 = VSwChYtFsLy(item4);
			list3.Add((item4, item, num, num2, item2, item3));
		}
		List<(Rebar, string, double, double, double, double)> list4 = list3.Where(((Rebar Rebar, string Comment, double ZMin, double ZMax, double ZCenter, double SpacingMm) x) => x.SpacingMm > 0.0).ToList();
		if (!list4.Any())
		{
			return;
		}
		list3 = list4;
		if (list3.Count > 1)
		{
			double num3 = list3.Min(((Rebar Rebar, string Comment, double ZMin, double ZMax, double ZCenter, double SpacingMm) x) => x.ZMin);
			if ((list3.Max(((Rebar Rebar, string Comment, double ZMin, double ZMax, double ZCenter, double SpacingMm) x) => x.ZMax) - num3) * 304.8 > 4800.0 && view_0 != null)
			{
				double uJ6RiZo9Bsh = double.MinValue;
				double goSRiPhaFRD = double.MaxValue;
				try
				{
					List<double> source = (from Level l in new FilteredElementCollector(EfoCwl90opX).OfClass(typeof(Level))
						select l.Elevation into e
						orderby e
						select e).ToList();
					double J8rRiDZlX7w = 0.49212598425196846;
					List<double> source2 = source.Where((double e) => e <= cVaRi34c3EH + J8rRiDZlX7w).ToList();
					List<double> list5 = source.Where((double e) => e >= cVaRi34c3EH - J8rRiDZlX7w).ToList();
					if (source2.Any() && list5.Any())
					{
						uJ6RiZo9Bsh = source2.Last() - J8rRiDZlX7w;
						goSRiPhaFRD = list5.First() + J8rRiDZlX7w;
						if (goSRiPhaFRD - uJ6RiZo9Bsh < 3.2808398950131235 && list5.Count > 1)
						{
							goSRiPhaFRD = list5[1] + J8rRiDZlX7w;
						}
					}
				}
				catch
				{
				}
				List<(Rebar, string, double, double, double, double)> list6 = list3.Where(((Rebar Rebar, string Comment, double ZMin, double ZMax, double ZCenter, double SpacingMm) x) => !(x.ZCenter < uJ6RiZo9Bsh) && x.ZCenter <= goSRiPhaFRD).ToList();
				if (!list6.Any())
				{
					double nwTRiBdkTOI = 8.202099737532809;
					list6 = list3.Where(((Rebar Rebar, string Comment, double ZMin, double ZMax, double ZCenter, double SpacingMm) x) => Math.Abs(x.ZCenter - cVaRi34c3EH) <= nwTRiBdkTOI).ToList();
				}
				if (list6.Any())
				{
					list3 = list6;
				}
			}
		}
		foreach (var item5 in list3)
		{
			if (item5.Item2.IndexOf("_Nhip", StringComparison.OrdinalIgnoreCase) < 0 && item5.Item2.IndexOf("MID", StringComparison.OrdinalIgnoreCase) < 0 && item5.Item2.IndexOf("Giua", StringComparison.OrdinalIgnoreCase) < 0)
			{
				list_1.Add(item5.Item1);
			}
			else
			{
				list_2.Add(item5.Item1);
			}
		}
		if (list_1.Any() && list_2.Any())
		{
			return;
		}
		double num4 = 0.39370078740157477;
		List<(Rebar, string, double, double, double, double)> list7 = list3.OrderBy(((Rebar Rebar, string Comment, double ZMin, double ZMax, double ZCenter, double SpacingMm) x) => x.ZCenter).ToList();
		List<List<(Rebar, string, double, double, double, double)>> list8 = new List<List<(Rebar, string, double, double, double, double)>>();
		foreach (var item6 in list7)
		{
			if (list8.Count == 0 || !(Math.Abs(item6.Item5 - list8.Last().Average(((Rebar Rebar, string Comment, double ZMin, double ZMax, double ZCenter, double SpacingMm) x) => x.ZCenter)) <= num4))
			{
				list8.Add(new List<(Rebar, string, double, double, double, double)> { item6 });
			}
			else
			{
				list8.Last().Add(item6);
			}
		}
		if (list8.Count < 3)
		{
			List<double> list9 = (from s in list3.Where(((Rebar Rebar, string Comment, double ZMin, double ZMax, double ZCenter, double SpacingMm) x) => x.SpacingMm > 0.0).Select(((Rebar Rebar, string Comment, double ZMin, double ZMax, double ZCenter, double SpacingMm) x) => x.SpacingMm).Distinct()
				orderby s
				select s).ToList();
			if (list9.Count >= 2)
			{
				double IWRRiQRXuGc = list9.First();
				double uv4Ri6LrNQl = list9.Last();
				if (uv4Ri6LrNQl - IWRRiQRXuGc >= 15.0)
				{
					list_1 = list3.Where(((Rebar Rebar, string Comment, double ZMin, double ZMax, double ZCenter, double SpacingMm) x) => Math.Abs(x.SpacingMm - IWRRiQRXuGc) < 15.0).Select(((Rebar Rebar, string Comment, double ZMin, double ZMax, double ZCenter, double SpacingMm) x) => x.Rebar).ToList();
					list_2 = list3.Where(((Rebar Rebar, string Comment, double ZMin, double ZMax, double ZCenter, double SpacingMm) x) => Math.Abs(x.SpacingMm - uv4Ri6LrNQl) < 15.0).Select(((Rebar Rebar, string Comment, double ZMin, double ZMax, double ZCenter, double SpacingMm) x) => x.Rebar).ToList();
					if (list_1.Any() && list_2.Any())
					{
						return;
					}
				}
			}
			if (list8.Count == 2)
			{
				double num5 = list8[0].Where(((Rebar Rebar, string Comment, double ZMin, double ZMax, double ZCenter, double SpacingMm) x) => x.SpacingMm > 0.0).Select(((Rebar Rebar, string Comment, double ZMin, double ZMax, double ZCenter, double SpacingMm) x) => x.SpacingMm).DefaultIfEmpty(0.0)
					.Min();
				double num6 = list8[1].Where(((Rebar Rebar, string Comment, double ZMin, double ZMax, double ZCenter, double SpacingMm) x) => x.SpacingMm > 0.0).Select(((Rebar Rebar, string Comment, double ZMin, double ZMax, double ZCenter, double SpacingMm) x) => x.SpacingMm).DefaultIfEmpty(0.0)
					.Min();
				if (num5 > 0.0 && num6 > 0.0 && Math.Abs(num5 - num6) >= 15.0)
				{
					if (num5 > num6)
					{
						list_1 = list8[1].Select(((Rebar Rebar, string Comment, double ZMin, double ZMax, double ZCenter, double SpacingMm) x) => x.Rebar).ToList();
						list_2 = list8[0].Select(((Rebar Rebar, string Comment, double ZMin, double ZMax, double ZCenter, double SpacingMm) x) => x.Rebar).ToList();
					}
					else
					{
						list_1 = list8[0].Select(((Rebar Rebar, string Comment, double ZMin, double ZMax, double ZCenter, double SpacingMm) x) => x.Rebar).ToList();
						list_2 = list8[1].Select(((Rebar Rebar, string Comment, double ZMin, double ZMax, double ZCenter, double SpacingMm) x) => x.Rebar).ToList();
					}
					return;
				}
			}
			List<Rebar> collection = list3.Select(((Rebar Rebar, string Comment, double ZMin, double ZMax, double ZCenter, double SpacingMm) x) => x.Rebar).ToList();
			if (!list_1.Any())
			{
				list_1 = new List<Rebar>(collection);
			}
			if (!list_2.Any())
			{
				list_2 = new List<Rebar>(list_1);
			}
			return;
		}
		list_1.Clear();
		list_2.Clear();
		list_1.AddRange(list8.First().Select(((Rebar Rebar, string Comment, double ZMin, double ZMax, double ZCenter, double SpacingMm) x) => x.Rebar));
		list_1.AddRange(list8.Last().Select(((Rebar Rebar, string Comment, double ZMin, double ZMax, double ZCenter, double SpacingMm) x) => x.Rebar));
		for (int num7 = 1; num7 < list8.Count - 1; num7++)
		{
			list_2.AddRange(list8[num7].Select(((Rebar Rebar, string Comment, double ZMin, double ZMax, double ZCenter, double SpacingMm) x) => x.Rebar));
		}
	}

	private double VSwChYtFsLy(Rebar rebar_0)
	{
		if (rebar_0 != null)
		{
			try
			{
				if (rebar_0.LayoutRule != RebarLayoutRule.Single)
				{
					double num = Math.Round(rebar_0.MaxSpacing * 304.8, 0);
					if (!(num <= 0.0))
					{
						return num;
					}
				}
			}
			catch
			{
			}
			try
			{
				Parameter parameter = rebar_0.LookupParameter("Spacing");
				if (parameter != null)
				{
					double num2 = Math.Round(parameter.AsDouble() * 304.8, 0);
					if (num2 > 0.0)
					{
						return num2;
					}
				}
			}
			catch
			{
			}
			return 0.0;
		}
		return 0.0;
	}

	private FamilyInstance DP7ChdsjAIU(View view_0)
	{
		FilteredElementCollector source = new FilteredElementCollector(EfoCwl90opX, view_0.Id).OfCategory(BuiltInCategory.OST_StructuralColumns).WhereElementIsNotElementType();
		return xxfChoDl5ZK(view_0, source.Cast<FamilyInstance>().ToList());
	}

	private void uoTChpVoW0e(View view_0, FamilyInstance familyInstance_0)
	{
		BoundingBoxXYZ boundingBoxXYZ = ((Element)familyInstance_0).get_BoundingBox(view_0);
		if (boundingBoxXYZ == null)
		{
			return;
		}
		DimensionType dimensionType = null;
		if (!string.IsNullOrEmpty(o4ZCwMuRUPu.SelectedDimensionTypeName))
		{
			dimensionType = new FilteredElementCollector(EfoCwl90opX).OfClass(typeof(DimensionType)).Cast<DimensionType>().FirstOrDefault((DimensionType dimensionType_0) => dimensionType_0.Name == o4ZCwMuRUPu.SelectedDimensionTypeName);
		}
		if (dimensionType == null)
		{
			dimensionType = new FilteredElementCollector(EfoCwl90opX).OfClass(typeof(DimensionType)).Cast<DimensionType>().FirstOrDefault((DimensionType x) => x.StyleType == DimensionStyleType.Linear);
		}
		if (dimensionType == null)
		{
			return;
		}
		XYZ rightDirection = view_0.RightDirection;
		XYZ upDirection = view_0.UpDirection;
		double num = o4ZCwMuRUPu.DimOffsetX / 304.8;
		double num2 = o4ZCwMuRUPu.DimOffsetY / 304.8;
		XYZ xYZ = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
		double num3 = Math.Abs(upDirection.DotProduct(boundingBoxXYZ.Max - boundingBoxXYZ.Min)) / 2.0;
		double num4 = Math.Abs(rightDirection.DotProduct(boundingBoxXYZ.Max - boundingBoxXYZ.Min)) / 2.0;
		sntChtg95sj(familyInstance_0, view_0, out var reference_, out var reference_2, out var reference_3, out var reference_4);
		if (reference_ != null && reference_2 != null)
		{
			Line line = Line.CreateUnbound(xYZ - upDirection * (num3 + num2), rightDirection);
			ReferenceArray referenceArray = new ReferenceArray();
			referenceArray.Append(reference_);
			referenceArray.Append(reference_2);
			try
			{
				EfoCwl90opX.Create.NewDimension(view_0, line, referenceArray, dimensionType);
			}
			catch
			{
			}
		}
		if (reference_3 == null || reference_4 == null)
		{
			return;
		}
		Line line2 = Line.CreateUnbound(xYZ - rightDirection * (num4 + num), upDirection);
		ReferenceArray referenceArray2 = new ReferenceArray();
		referenceArray2.Append(reference_4);
		referenceArray2.Append(reference_3);
		try
		{
			EfoCwl90opX.Create.NewDimension(view_0, line2, referenceArray2, dimensionType);
		}
		catch
		{
		}
	}

	private void sntChtg95sj(Element element_1, View view_0, out Reference reference_0, out Reference reference_1, out Reference reference_2, out Reference reference_3)
	{
		reference_0 = (reference_1 = (reference_2 = (reference_3 = null)));
		Options options = new Options
		{
			View = view_0,
			ComputeReferences = true,
			IncludeNonVisibleObjects = true
		};
		GeometryElement geometryElement = element_1.get_Geometry(options);
		if (geometryElement == null)
		{
			return;
		}
		XYZ rightDirection = view_0.RightDirection;
		XYZ upDirection = view_0.UpDirection;
		List<Tuple<Reference, double>> list = new List<Tuple<Reference, double>>();
		List<Tuple<Reference, double>> list2 = new List<Tuple<Reference, double>>();
		foreach (GeometryObject item3 in geometryElement)
		{
			if (!(item3 is Solid solid))
			{
				continue;
			}
			foreach (Face face in solid.Faces)
			{
				PlanarFace planarFace = face as PlanarFace;
				if (planarFace == null)
				{
					continue;
				}
				XYZ faceNormal = planarFace.FaceNormal;
				XYZ xYZ = planarFace.Evaluate(planarFace.GetBoundingBox().Min);
				if (Math.Abs(faceNormal.DotProduct(rightDirection)) <= 0.9)
				{
					if (Math.Abs(faceNormal.DotProduct(upDirection)) > 0.9)
					{
						double item = xYZ.DotProduct(upDirection);
						list2.Add(new Tuple<Reference, double>(face.Reference, item));
					}
				}
				else
				{
					double item2 = xYZ.DotProduct(rightDirection);
					list.Add(new Tuple<Reference, double>(face.Reference, item2));
				}
			}
		}
		if (list.Count >= 2)
		{
			list = list.OrderBy((Tuple<Reference, double> x) => x.Item2).ToList();
			reference_0 = list.First().Item1;
			reference_1 = list.Last().Item1;
		}
		if (list2.Count >= 2)
		{
			list2 = list2.OrderBy((Tuple<Reference, double> x) => x.Item2).ToList();
			reference_3 = list2.First().Item1;
			reference_2 = list2.Last().Item1;
		}
	}

	private void GA1ChzHRaEG(View view_0)
	{
		List<ElementId> list = new List<ElementId>();
		if (o4ZCwMuRUPu.CleanupTags)
		{
			ICollection<ElementId> collection = new FilteredElementCollector(EfoCwl90opX, view_0.Id).OfClass(typeof(IndependentTag)).ToElementIds();
			list.AddRange(collection);
			LogHelper.Log($"[CLEANUP] Found {collection.Count} tags to delete");
		}
		if (o4ZCwMuRUPu.CleanupDimensions)
		{
			ICollection<ElementId> collection2 = new FilteredElementCollector(EfoCwl90opX, view_0.Id).OfClass(typeof(Dimension)).ToElementIds();
			list.AddRange(collection2);
			LogHelper.Log($"[CLEANUP] Found {collection2.Count} dimensions to delete");
		}
		if (o4ZCwMuRUPu.CleanupBendingDetails)
		{
			try
			{
				ICollection<ElementId> collection3 = new FilteredElementCollector(EfoCwl90opX, view_0.Id).OfCategory(BuiltInCategory.OST_MultiSurface).WhereElementIsNotElementType().ToElementIds();
				list.AddRange(collection3);
				LogHelper.Log($"[CLEANUP] Found {collection3.Count} bending details to delete");
			}
			catch (Exception ex)
			{
				LogHelper.WjZndVAcK3k("[CLEANUP] Cannot collect BD: " + ex.Message);
			}
		}
		if (o4ZCwMuRUPu.CleanupTextNotes)
		{
			ICollection<ElementId> collection4 = new FilteredElementCollector(EfoCwl90opX, view_0.Id).OfClass(typeof(TextNote)).ToElementIds();
			list.AddRange(collection4);
			LogHelper.Log($"[CLEANUP] Found {collection4.Count} text notes to delete");
		}
		if (o4ZCwMuRUPu.CleanupDetailLines)
		{
			ICollection<ElementId> collection5 = new FilteredElementCollector(EfoCwl90opX, view_0.Id).OfCategory(BuiltInCategory.OST_Lines).WhereElementIsNotElementType().ToElementIds();
			list.AddRange(collection5);
			LogHelper.Log($"[CLEANUP] Found {collection5.Count} detail lines to delete");
		}
		if (!list.Any())
		{
			return;
		}
		int num = 0;
		foreach (ElementId item in list)
		{
			try
			{
				EfoCwl90opX.Delete(item);
				num++;
			}
			catch
			{
			}
		}
		LogHelper.Log($"[CLEANUP] Deleted {num}/{list.Count} elements");
	}

	private bool H8qCwV6UXYr(Rebar rebar_0, View view_0)
	{
		try
		{
			IList<Curve> list = null;
			try
			{
				list = rebar_0.GetShapeDrivenAccessor()?.ComputeDrivingCurves();
			}
			catch
			{
			}
			if (list == null || list.Count == 0)
			{
				try
				{
					list = rebar_0.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeOnlyPlanarCurves, 0);
				}
				catch
				{
				}
			}
			if (list == null || list.Count == 0)
			{
				return false;
			}
			XYZ viewDirection = view_0.ViewDirection;
			XYZ origin = view_0.Origin;
			double num = double.MaxValue;
			double num2 = double.MinValue;
			foreach (Curve item in list)
			{
				XYZ endPoint = item.GetEndPoint(0);
				XYZ endPoint2 = item.GetEndPoint(1);
				double val = (endPoint - origin).DotProduct(viewDirection);
				double val2 = (endPoint2 - origin).DotProduct(viewDirection);
				num = Math.Min(num, Math.Min(val, val2));
				num2 = Math.Max(num2, Math.Max(val, val2));
			}
			double num3 = 0.0032808398950131233;
			return !(num - num3 > 0.0) && num2 + num3 >= 0.0;
		}
		catch
		{
			try
			{
				BoundingBoxXYZ boundingBoxXYZ = ((Element)rebar_0).get_BoundingBox((View)null);
				if (boundingBoxXYZ != null)
				{
					XYZ viewDirection2 = view_0.ViewDirection;
					XYZ origin2 = view_0.Origin;
					double num4 = double.MaxValue;
					double num5 = double.MinValue;
					for (int i = 0; i < 8; i++)
					{
						double x = (((i & 1) == 0) ? boundingBoxXYZ.Min.X : boundingBoxXYZ.Max.X);
						double y = (((i & 2) != 0) ? boundingBoxXYZ.Max.Y : boundingBoxXYZ.Min.Y);
						double z = (((i & 4) != 0) ? boundingBoxXYZ.Max.Z : boundingBoxXYZ.Min.Z);
						double val3 = (new XYZ(x, y, z) - origin2).DotProduct(viewDirection2);
						num4 = Math.Min(num4, val3);
						num5 = Math.Max(num5, val3);
					}
					double num6 = 0.0032808398950131233;
					return !(num4 - num6 > 0.0) && num5 + num6 >= 0.0;
				}
			}
			catch
			{
			}
			return true;
		}
	}

	private Type GZuCwnjtt24(string string_0)
	{
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		foreach (Assembly assembly in assemblies)
		{
			try
			{
				string name = assembly.GetName().Name;
				if (!name.Equals("RevitAPI", StringComparison.OrdinalIgnoreCase) && !name.Equals("RevitAPIUI", StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
				string location = assembly.Location;
				if (!string.IsNullOrEmpty(location) && location.IndexOf("Autodesk", StringComparison.OrdinalIgnoreCase) >= 0 && location.IndexOf("Proxy", StringComparison.OrdinalIgnoreCase) < 0 && location.IndexOf("TestRunner", StringComparison.OrdinalIgnoreCase) < 0)
				{
					Type type = assembly.GetType(string_0);
					if (type != null && type.FullName == string_0 && !type.FullName.Contains("Proxy") && !type.Namespace.Contains("Proxy"))
					{
						return type;
					}
				}
			}
			catch
			{
			}
		}
		return null;
	}

	[CompilerGenerated]
	private bool taPCwsYomSq(Element element_1)
	{
		return element_1.Name == o4ZCwMuRUPu.SelectedBendingDetailTypeName;
	}

	[CompilerGenerated]
	private bool yNACwHP3EuG(ElementId elementId_0)
	{
		if (EfoCwl90opX.GetElement(elementId_0) is Viewport)
		{
			return true;
		}
		return EfoCwl90opX.GetElement(elementId_0) is ViewSection;
	}

	[CompilerGenerated]
	private bool xPkCwUmVKkr(FamilySymbol familySymbol_0)
	{
		return familySymbol_0.Name == o4ZCwMuRUPu.SelectedTagTypeName;
	}

	[CompilerGenerated]
	private bool MAvCwLau1nH(TextNoteType textNoteType_0)
	{
		return textNoteType_0.Name == o4ZCwMuRUPu.SelectedDiameterLabelTextTypeName;
	}

	[CompilerGenerated]
	private bool mZ3CwCfm4qC(TextNoteType textNoteType_0)
	{
		return textNoteType_0.Name == o4ZCwMuRUPu.SelectedTextTypeName;
	}

	[CompilerGenerated]
	private bool TTBCwiKbkyG(DimensionType dimensionType_0)
	{
		return dimensionType_0.Name == o4ZCwMuRUPu.SelectedDimensionTypeName;
	}

	internal static bool HJE8EhwkZvD4xpZ3jZLx()
	{
		return qqjIc7wk36luHP8fFVOT == null;
	}
}
