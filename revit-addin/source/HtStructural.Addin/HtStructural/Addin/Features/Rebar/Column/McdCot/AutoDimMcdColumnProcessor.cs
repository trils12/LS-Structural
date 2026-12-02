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

namespace HtStructural.Addin.Features.Rebar.Column.McdCot;

using Parameter = Autodesk.Revit.DB.Parameter;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public class AutoDimMcdColumnProcessor
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass25_0
	{
		public double MbVRiy8bQur;

		public AutoDimMcdColumnProcessor pidRiSnvC5m;

		internal static _003C_003Ec__DisplayClass25_0 y0Dh1N0YIPomiB81hp34;

		internal double FgwRiffYVhx(double zFt)
		{
			double num = (zFt - MbVRiy8bQur) * 304.8;
			double num2 = Math.Round(num / 5.0) * 5.0;
			double num3 = ((Math.Abs(num - num2) > 2.0) ? Math.Round(num) : num2);
			return MbVRiy8bQur + num3 / 304.8;
		}

		internal bool Bi5RiIQE5cp(DimensionType d)
		{
			return d.Name == pidRiSnvC5m.JiEC6iRurPN.SelectedDimensionTypeName;
		}

		internal static bool rXImjE0Yy3wctD5E3gTs()
		{
			return y0Dh1N0YIPomiB81hp34 == null;
		}
	}

	private readonly UIDocument lSMC6L316Zi;

	private readonly Document TZlC6CeterX;

	private readonly AutoDimRebarMcdColumnSettings JiEC6iRurPN;

	private Element AnQC6e0Xeaj;

	private Type aKwC6lurw9r;

	private Type lr1C6MmefX2;

	private object OsBC699IM88;

	private bool oSDC6x4w2TM;

	private object jQNC6mtpbjg;

	private string QtEC6jZDYsC;

	private object RFgC6NpBAKV;

	private string Sf6C6caaNeW;

	private object yg8C6TRJnnt;

	private string bg8C63N0YKw;

	private static object Odd1nfwk5sjcNj0UeVVy;

	public AutoDimMcdColumnProcessor(UIDocument uidocument_1, AutoDimRebarMcdColumnSettings autoDimRebarMcdColumnSettings_1)
	{
		lSMC6L316Zi = uidocument_1;
		TZlC6CeterX = uidocument_1.Document;
		JiEC6iRurPN = autoDimRebarMcdColumnSettings_1;
		InitializeBendingDetailReflection();
	}

	public void rEBCQ2LbqTP()
	{
		try
		{
			LogHelper.Initialize(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs"), $"AutoDimMcdCot_{DateTime.Now:yyyyMMdd_HHmmss}.log");
			LogHelper.Log("Started AutoDimMcdCot Tool");
			InitializeBendingDetailReflection();
			ICollection<ElementId> elementIds = lSMC6L316Zi.Selection.GetElementIds();
			if (elementIds.Count != 0)
			{
				using (Transaction transaction = new Transaction(TZlC6CeterX, "Auto Dim/Tag MCD Cột (Batch)"))
				{
					transaction.Start();
					foreach (ElementId item in elementIds)
					{
						Element element = TZlC6CeterX.GetElement(item);
						if (element is Viewport viewport)
						{
							if (TZlC6CeterX.GetElement(viewport.ViewId) as View is ViewSection view)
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
			if (TZlC6CeterX.ActiveView.ViewType != ViewType.Section && TZlC6CeterX.ActiveView.ViewType != ViewType.Detail)
			{
				TaskDialog.Show(Strings.Common_Dialog_Notice, "Vui lòng chọn Viewport hoặc vào View Mặt cắt dọc cột để chạy.");
				return;
			}
			using Transaction transaction2 = new Transaction(TZlC6CeterX, "Auto Dim/Tag MCD Cột");
			transaction2.Start();
			ProcessView(TZlC6CeterX.ActiveView as ViewSection);
			transaction2.Commit();
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Fatal Error in Run", ex);
			TaskDialog.Show("Error", ex.Message);
		}
		finally
		{
			LogHelper.Close();
		}
	}

	private void ProcessView(ViewSection view)
	{
		if (view == null)
		{
			return;
		}
		LogHelper.Log("--- Processing View: " + view.Name + " ---");
		List<FamilyInstance> list = nKLCQfQciiN(view);
		if (list.Any())
		{
			LogHelper.Log($"Found {list.Count} columns in view.");
			FamilyInstance familyInstance_ = list.First();
			r5HCQyxlsWC(view);
			if (JiEC6iRurPN.IsDrawBeamSlabLines)
			{
				try
				{
					gGDCQ4OwL87(view, list);
				}
				catch (Exception ex)
				{
					LogHelper.dJPnYzDI6v1("Error drawing beam/slab break lines", ex);
				}
			}
			List<Rebar> list2 = new List<Rebar>();
			List<Rebar> list3 = new List<Rebar>();
			foreach (FamilyInstance item in list)
			{
				int count = list2.Count;
				int count2 = list3.Count;
				O4bCQItpocQ(view, item, list2, list3);
				LogHelper.Log($"  Col {item.Id.Value}: +{list2.Count - count} main, +{list3.Count - count2} stirrups");
			}
			LogHelper.Log($"Classified from {list.Count} columns: {list2.Count} Main Bars, {list3.Count} Stirrups.");
			try
			{
				if (view.DetailLevel != ViewDetailLevel.Fine)
				{
					view.DetailLevel = ViewDetailLevel.Fine;
				}
			}
			catch
			{
			}
			TZlC6CeterX.Regenerate();
			LogHelper.Log($"[CHECK] IsDimStirrupZone={JiEC6iRurPN.IsDimStirrupZone}, stirrups.Count={list3.Count}");
			if (!JiEC6iRurPN.IsDimStirrupZone || !list3.Any())
			{
				LogHelper.WjZndVAcK3k($"[DIM-ZONE] SKIPPED! IsDimStirrupZone={JiEC6iRurPN.IsDimStirrupZone}, stirrups={list3.Count}");
			}
			else
			{
				LogHelper.Log("[DIM-ZONE] Entering CreateStirrupZoneDims...");
				try
				{
					qmlCQ8uJEKQ(view, list, list3);
				}
				catch (Exception ex2)
				{
					LogHelper.dJPnYzDI6v1("Error creating stirrup zone dims", ex2);
				}
			}
			if (JiEC6iRurPN.IsDimLevelToLevel)
			{
				try
				{
					uJCCQqM4lZJ(view, list, list3);
				}
				catch (Exception ex3)
				{
					LogHelper.dJPnYzDI6v1("Error creating level-to-level dims", ex3);
				}
			}
			if (JiEC6iRurPN.IsDimContinuousHeight && list2.Any())
			{
				try
				{
					quLCQg4FqT6(view, list, list2);
				}
				catch (Exception ex4)
				{
					LogHelper.dJPnYzDI6v1("Error creating continuous height dims", ex4);
				}
			}
			if (JiEC6iRurPN.IsTagStirrupZone && list3.Any())
			{
				try
				{
					MkOCQatjTky(view, familyInstance_, list3);
				}
				catch (Exception ex5)
				{
					LogHelper.dJPnYzDI6v1("Error tagging stirrup zones", ex5);
				}
			}
			if (JiEC6iRurPN.IsCreateBendingDetail)
			{
				try
				{
					mo6CQKpvYwi(view, list);
				}
				catch (Exception ex6)
				{
					LogHelper.dJPnYzDI6v1("Error creating BD+Tag main bars", ex6);
				}
			}
			if (JiEC6iRurPN.IsDrawRebarEndSymbol && list2.Any())
			{
				try
				{
					caMCQocRcR6(view, list2);
				}
				catch (Exception ex7)
				{
					LogHelper.dJPnYzDI6v1("Error drawing rebar end symbols", ex7);
				}
			}
		}
		else
		{
			LogHelper.WjZndVAcK3k("No Structural Column found in this view.");
		}
	}

	private List<FamilyInstance> nKLCQfQciiN(View view_0)
	{
		List<FamilyInstance> list = new FilteredElementCollector(TZlC6CeterX, view_0.Id).OfCategory(BuiltInCategory.OST_StructuralColumns).OfClass(typeof(FamilyInstance)).Cast<FamilyInstance>()
			.ToList();
		list.Sort((FamilyInstance a, FamilyInstance b) =>
		{
			BoundingBoxXYZ boundingBoxXYZ = ((Element)a).get_BoundingBox(view_0);
			BoundingBoxXYZ boundingBoxXYZ2 = ((Element)b).get_BoundingBox(view_0);
			double num = boundingBoxXYZ?.Min.Y ?? 0.0;
			double value = boundingBoxXYZ2?.Min.Y ?? 0.0;
			return num.CompareTo(value);
		});
		return list;
	}

	private void O4bCQItpocQ(View view_0, FamilyInstance familyInstance_0, List<Rebar> list_0, List<Rebar> list_1)
	{
		RebarHostData rebarHostData = RebarHostData.GetRebarHostData(familyInstance_0);
		object obj;
		if (rebarHostData != null)
		{
			IList<Rebar> list = null;
			try
			{
				list = rebarHostData.GetRebarsInHost();
			}
			catch (Exception ex)
			{
				LogHelper.dJPnYzDI6v1($"[Classify] Col {familyInstance_0.Id.Value}: GetRebarsInHost failed", ex);
				return;
			}
			if (list != null)
			{
				obj = list.Where((Rebar r) => r != null).ToList();
				if (obj != null)
				{
					goto IL_0085;
				}
			}
			else
			{
				obj = null;
			}
			obj = new List<Rebar>();
			goto IL_0085;
		}
		LogHelper.WjZndVAcK3k($"[Classify] Col {familyInstance_0.Id.Value}: RebarHostData is NULL");
		return;
		IL_0085:
		List<Rebar> list2 = (List<Rebar>)obj;
		LogHelper.Log($"[Classify] Col {familyInstance_0.Id.Value}: {list2.Count} rebars in host");
		XYZ viewDirection = view_0.ViewDirection;
		foreach (Rebar item in list2)
		{
			ElementId shapeId = item.GetShapeId();
			if (!(shapeId != ElementId.InvalidElementId) || !(TZlC6CeterX.GetElement(shapeId) is RebarShape { RebarStyle: RebarStyle.StirrupTie }))
			{
				IList<Curve> list3 = new List<Curve>();
				try
				{
					list3 = item.GetShapeDrivenAccessor()?.ComputeDrivingCurves();
				}
				catch
				{
				}
				if (list3 == null || list3.Count == 0)
				{
					try
					{
						list3 = item.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeOnlyPlanarCurves, 0);
					}
					catch
					{
					}
				}
				if (list3 == null || list3.Count == 0)
				{
					LogHelper.Log($"  Rebar {item.Id.Value}: 0 curves, skipped");
					continue;
				}
				bool flag = false;
				foreach (Curve item2 in list3)
				{
					if (!(item2.Length < 0.49212598425196846))
					{
						XYZ xYZ = item2.ComputeDerivatives(0.5, normalized: true).BasisX.Normalize();
						double num = Math.Abs(xYZ.DotProduct(XYZ.BasisZ));
						double num2 = Math.Abs(xYZ.DotProduct(viewDirection));
						if (num > 0.65 && !(num2 >= 0.4))
						{
							flag = true;
							break;
						}
					}
				}
				if (!flag)
				{
					list_1.Add(item);
				}
				else
				{
					list_0.Add(item);
				}
			}
			else
			{
				list_1.Add(item);
			}
		}
	}

	private void r5HCQyxlsWC(View view_0)
	{
		List<ElementId> list = new List<ElementId>();
		if (JiEC6iRurPN.CleanupTags)
		{
			list.AddRange(new FilteredElementCollector(TZlC6CeterX, view_0.Id).OfClass(typeof(IndependentTag)).ToElementIds());
		}
		if (JiEC6iRurPN.CleanupDimensions)
		{
			list.AddRange(new FilteredElementCollector(TZlC6CeterX, view_0.Id).OfClass(typeof(Dimension)).ToElementIds());
			list.AddRange(from e in new FilteredElementCollector(TZlC6CeterX, view_0.Id).OfClass(typeof(CurveElement))
				where e is DetailLine
				select e.Id);
		}
		if (JiEC6iRurPN.CleanupTextNotes)
		{
			list.AddRange(new FilteredElementCollector(TZlC6CeterX, view_0.Id).OfClass(typeof(TextNote)).ToElementIds());
		}
		if (JiEC6iRurPN.CleanupBendingDetails)
		{
			try
			{
				IEnumerable<ElementId> collection = from e in new FilteredElementCollector(TZlC6CeterX, view_0.Id).OfCategory(BuiltInCategory.OST_MultiSurface).WhereElementIsNotElementType()
					select e.Id;
				list.AddRange(collection);
			}
			catch
			{
			}
		}
		if (JiEC6iRurPN.CleanupBreakLines && !string.IsNullOrEmpty(JiEC6iRurPN.SelectedBreakLineFamilyName))
		{
			try
			{
				IEnumerable<ElementId> collection2 = from FamilyInstance fi in new FilteredElementCollector(TZlC6CeterX, view_0.Id).OfClass(typeof(FamilyInstance))
					where fi.Symbol.FamilyName + ": " + fi.Symbol.Name == JiEC6iRurPN.SelectedBreakLineFamilyName || fi.Symbol.Name == JiEC6iRurPN.SelectedBreakLineFamilyName
					select fi.Id;
				list.AddRange(collection2);
			}
			catch
			{
			}
		}
		if (list.Any())
		{
			try
			{
				TZlC6CeterX.Delete(list);
			}
			catch
			{
			}
			LogHelper.Log($"Cleanup: deleted {list.Count} elements");
		}
	}

	private bool atrCQS5hYOx(Rebar rebar_0)
	{
		if (rebar_0 == null)
		{
			return false;
		}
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
		if (list != null && list.Count > 0)
		{
			foreach (Curve item in list)
			{
				if (!(item.Length < 0.49212598425196846) && !(Math.Abs(item.ComputeDerivatives(0.5, normalized: true).BasisX.Normalize().DotProduct(XYZ.BasisZ)) <= 0.65))
				{
					return false;
				}
			}
		}
		string text = "";
		try
		{
			ElementId shapeId = rebar_0.GetShapeId();
			if (shapeId != ElementId.InvalidElementId && TZlC6CeterX.GetElement(shapeId) is RebarShape { Name: var text2 })
			{
				if (text2 == null)
				{
					text2 = "";
				}
				text = text2;
			}
		}
		catch
		{
		}
		if (string.IsNullOrEmpty(text))
		{
			try
			{
				Parameter parameter = ((Element)rebar_0).get_Parameter(BuiltInParameter.REBAR_SHAPE);
				object obj4;
				if (parameter != null)
				{
					Element element = TZlC6CeterX.GetElement(parameter.AsElementId());
					if (element != null)
					{
						obj4 = element.Name;
						if (obj4 != null)
						{
							goto IL_0178;
						}
					}
					else
					{
						obj4 = null;
					}
					obj4 = "";
					goto IL_0178;
				}
				goto end_IL_0140;
				IL_0178:
				text = (string)obj4;
				end_IL_0140:;
			}
			catch
			{
			}
		}
		string text3 = text.ToLower();
		string text4 = "";
		try
		{
			Parameter parameter2 = ((Element)rebar_0).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
			object obj6;
			if (parameter2 == null)
			{
				obj6 = null;
			}
			else
			{
				obj6 = parameter2.AsString();
				if (obj6 != null)
				{
					goto IL_0065;
				}
			}
			obj6 = "";
			goto IL_0065;
			IL_0065:
			text4 = ((string)obj6).ToLower();
		}
		catch
		{
		}
		if (!text4.Contains("daichinh") && !text4.Contains("đai chính"))
		{
			if (text4.Contains("daimoc") || text4.Contains("đai móc") || text4.Contains("daicautao") || text4.Contains("đai cấu tạo") || text4.Contains("cangcua") || text4.Contains("càng cua") || text4.Contains("đai c") || text4.Contains("dai c") || text4.Equals("daic"))
			{
				return true;
			}
			if (text3.Contains("m_01") || text3.Contains("c-hook") || text3.Contains("chook") || text3.Contains("c_hook") || text3.Contains("đai c") || text3.Contains("daic") || text3.Contains("móc") || text3.Contains("moc") || text3.Contains("c hook"))
			{
				return true;
			}
			if (list == null || list.Count <= 0 || list.Count > 2)
			{
				if (text3.Contains("m_t1") || text3.Contains("đai chính") || text3.Contains("daichinh") || text3.Contains("stirrup") || text3.Contains("rect") || text3.Contains("hoop"))
				{
					return false;
				}
				if (list != null)
				{
					_ = list.Count;
					return false;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	private double EmNCQWU9Vtv(View view_0, List<Rebar> list_0)
	{
		int num = 1;
		if (list_0 != null && list_0.Any())
		{
			HashSet<ElementId> hashSet = new HashSet<ElementId>(new FilteredElementCollector(TZlC6CeterX, view_0.Id).OfClass(typeof(Rebar)).ToElementIds());
			List<double> list = new List<double>();
			foreach (Rebar item in list_0)
			{
				if (hashSet.Contains(item.Id) && !atrCQS5hYOx(item))
				{
					BoundingBoxXYZ boundingBoxXYZ = ((Element)item).get_BoundingBox((View)null);
					if (boundingBoxXYZ != null)
					{
						list.Add(((boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0 - view_0.Origin).DotProduct(view_0.UpDirection));
					}
				}
			}
			if (list.Any())
			{
				list.Sort();
				List<List<double>> list2 = new List<List<double>>();
				foreach (double NxHRi2gqX1Y in list)
				{
					List<double> list3 = list2.FirstOrDefault((List<double> g) => Math.Abs(g.First() - NxHRi2gqX1Y) < 1.5);
					if (list3 == null)
					{
						list2.Add(new List<double> { NxHRi2gqX1Y });
					}
					else
					{
						list3.Add(NxHRi2gqX1Y);
					}
				}
				if (list2.Any())
				{
					num = list2.Max((List<double> g) => g.Count);
				}
			}
		}
		double num2 = JiEC6iRurPN.StirrupTagOffsetX / 304.8;
		double num3 = 4.0 * (double)view_0.Scale / 304.8;
		double num4 = ((JiEC6iRurPN.DimStirrupZoneOffsetX <= 0.0) ? 150.0 : JiEC6iRurPN.DimStirrupZoneOffsetX) / 304.8;
		if (!JiEC6iRurPN.IsTagStirrupZone)
		{
			return num4;
		}
		return num2 + (double)(num - 1) * num3 + num4;
	}

	private void qmlCQ8uJEKQ(View view_0, List<FamilyInstance> list_0, List<Rebar> list_1)
	{
		DimensionType dimensionType = q6hCQAkOqZD();
		if (dimensionType != null)
		{
			XYZ origin = view_0.Origin;
			XYZ upDirection = view_0.UpDirection;
			XYZ rightDirection = view_0.RightDirection;
			Options options = new Options();
			options.View = view_0;
			options.ComputeReferences = true;
			List<(double, Reference)> list = new List<(double, Reference)>();
			foreach (Rebar item6 in list_1)
			{
				if (atrCQS5hYOx(item6))
				{
					continue;
				}
				GeometryElement geometryElement = null;
				try
				{
					geometryElement = ((Element)item6).get_Geometry(options);
				}
				catch
				{
				}
				if (!(geometryElement == null))
				{
					List<(double, Reference)> list2 = new List<(double, Reference)>();
					GMSCQ5NpW7E(geometryElement, origin, upDirection, list2);
					if (list2.Count != 0)
					{
						list2.Sort(((double V, Reference Ref) a, (double V, Reference Ref) b) => a.V.CompareTo(b.V));
						(double, Reference) item = list2.First();
						(double, Reference) item2 = list2.Last();
						double num = 0.049212598425196846;
						List<List<(double, Reference)>> list3 = new List<List<(double, Reference)>>();
						foreach (var item7 in list2)
						{
							if (list3.Count == 0 || !(Math.Abs(item7.Item1 - list3[list3.Count - 1][0].Item1) <= num))
							{
								list3.Add(new List<(double, Reference)> { item7 });
							}
							else
							{
								list3[list3.Count - 1].Add(item7);
							}
						}
						if (list3.Count > 0)
						{
							item = ptlC6nibx5E(list3[0]);
							item2 = ptlC6nibx5E(list3[list3.Count - 1]);
						}
						LogHelper.Log($"  Rebar {item6.Id.Value}: {list2.Count} refs, V_min={item.Item1:F4}, V_max={item2.Item1:F4}");
						list.Add(item);
						if (Math.Abs(item2.Item1 - item.Item1) > 25.0 / 762.0)
						{
							list.Add(item2);
						}
					}
					else
					{
						LogHelper.Log($"  Rebar {item6.Id.Value}: 0 refs from geometry");
					}
				}
				else
				{
					LogHelper.Log($"  Rebar {item6.Id.Value}: geometry null");
				}
			}
			LogHelper.Log($"[DIM-ZONE] Adding column top/bottom face refs from {list_0.Count} columns...");
			foreach (FamilyInstance item8 in list_0)
			{
				try
				{
					Options options2 = new Options
					{
						ComputeReferences = true,
						View = view_0
					};
					GeometryElement geometryElement2 = ((Element)item8).get_Geometry(options2);
					if (geometryElement2 == null)
					{
						continue;
					}
					List<(double, Reference)> list4 = new List<(double, Reference)>();
					foreach (GeometryObject item9 in geometryElement2)
					{
						Solid solid = null;
						if (!(item9 is Solid { Volume: >0.0 } solid2))
						{
							if (item9 is GeometryInstance geometryInstance)
							{
								foreach (GeometryObject item10 in geometryInstance.GetInstanceGeometry())
								{
									if (item10 is Solid { Volume: not (<=0.0) } solid3)
									{
										solid = solid3;
										break;
									}
								}
							}
						}
						else
						{
							solid = solid2;
						}
						if (solid == null)
						{
							continue;
						}
						foreach (Face face in solid.Faces)
						{
							if (face is PlanarFace planarFace && Math.Abs(planarFace.FaceNormal.DotProduct(upDirection)) > 0.9 && planarFace.Reference != null)
							{
								double item3 = (planarFace.Origin - origin).DotProduct(upDirection);
								list4.Add((item3, planarFace.Reference));
							}
						}
					}
					if (list4.Count < 2)
					{
						LogHelper.Log($"  Col {item8.Id.Value}: found {list4.Count} horiz faces (need >=2)");
						continue;
					}
					list4.Sort(((double V, Reference Ref) a, (double V, Reference Ref) b) => a.V.CompareTo(b.V));
					(double, Reference) item4 = list4.First();
					(double, Reference) item5 = list4.Last();
					list.Add(item4);
					list.Add(item5);
					LogHelper.Log($"  Col {item8.Id.Value}: bot V={item4.Item1:F4}, top V={item5.Item1:F4}");
				}
				catch (Exception ex)
				{
					LogHelper.dJPnYzDI6v1($"  Col {item8.Id.Value}: failed to get face refs", ex);
				}
			}
			double num2 = double.MaxValue;
			foreach (FamilyInstance item11 in list_0)
			{
				BoundingBoxXYZ boundingBoxXYZ = ((Element)item11).get_BoundingBox((View)null);
				if (boundingBoxXYZ == null)
				{
					continue;
				}
				for (int num3 = 0; num3 < 2; num3++)
				{
					for (int num4 = 0; num4 < 2; num4++)
					{
						for (int num5 = 0; num5 < 2; num5++)
						{
							double num6 = (new XYZ((num3 != 0) ? boundingBoxXYZ.Max.X : boundingBoxXYZ.Min.X, (num4 != 0) ? boundingBoxXYZ.Max.Y : boundingBoxXYZ.Min.Y, (num5 != 0) ? boundingBoxXYZ.Max.Z : boundingBoxXYZ.Min.Z) - origin).DotProduct(rightDirection);
							if (!(num6 >= num2))
							{
								num2 = num6;
							}
						}
					}
				}
			}
			if (num2 == double.MaxValue)
			{
				return;
			}
			double num7 = EmNCQWU9Vtv(view_0, list_1);
			double num8 = num2 - num7;
			LogHelper.Log($"[DIM-ZONE] colLeftU={num2:F4}, dimU={num8:F4}");
			if (JiEC6iRurPN.IsDimFoundationHeight && list_0.Any())
			{
				KfYCQuun38D(view_0, list_0.First(), origin, upDirection, rightDirection, num8, list);
			}
			LogHelper.Log($"[DIM-ZONE] Total boundary refs: {list.Count}");
			if (list.Count >= 2)
			{
				list.Sort(((double V, Reference Ref) a, (double V, Reference Ref) b) => a.V.CompareTo(b.V));
				List<(double, Reference)> list5 = new List<(double, Reference)> { list[0] };
				for (int num9 = 1; num9 < list.Count; num9++)
				{
					if (!(Math.Abs(list[num9].Item1 - list5.Last().Item1) <= 25.0 / 762.0))
					{
						list5.Add(list[num9]);
					}
				}
				LogHelper.Log($"[DIM-ZONE] Unique boundary refs after dedup: {list5.Count}");
				if (list5.Count < 2)
				{
					return;
				}
				try
				{
					ReferenceArray referenceArray = new ReferenceArray();
					foreach (var item12 in list5)
					{
						referenceArray.Append(item12.Item2);
					}
					XYZ xYZ = yqfCQdBJfrd(view_0, new XYZ(num8, list5.First().Item1, 0.0));
					XYZ xYZ2 = yqfCQdBJfrd(view_0, new XYZ(num8, list5.Last().Item1, 0.0));
					if (xYZ.DistanceTo(xYZ2) >= 0.01)
					{
						Line line = Line.CreateBound(xYZ, xYZ2);
						if (TZlC6CeterX.Create.NewDimension(view_0, line, referenceArray, dimensionType) != null)
						{
							LogHelper.Log($"[DIM-ZONE] ✓ Created stirrup zone dim chain with {referenceArray.Size} refs");
						}
					}
					else
					{
						LogHelper.WjZndVAcK3k("[DIM-ZONE] Dim line too short");
					}
					return;
				}
				catch (Exception ex2)
				{
					LogHelper.dJPnYzDI6v1("[DIM-ZONE] Failed to create dimension", ex2);
					return;
				}
			}
			LogHelper.WjZndVAcK3k("[DIM-ZONE] Not enough boundary refs");
		}
		else
		{
			LogHelper.WjZndVAcK3k("[DIM-ZONE] No linear DimensionType found");
		}
	}

	private void GMSCQ5NpW7E(GeometryElement geometryElement_0, XYZ xyz_0, XYZ xyz_1, List<(double, Reference)> list_0)
	{
		foreach (GeometryObject item4 in geometryElement_0)
		{
			if (!(item4 is Line line))
			{
				if (!(item4 is Curve curve))
				{
					if (!(item4 is Solid { Volume: >0.0 } solid))
					{
						if (item4 is GeometryInstance geometryInstance)
						{
							GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
							if (instanceGeometry != null)
							{
								GMSCQ5NpW7E(instanceGeometry, xyz_0, xyz_1, list_0);
							}
						}
						continue;
					}
					foreach (Edge edge in solid.Edges)
					{
						try
						{
							Curve curve2 = edge.AsCurve();
							if (!(curve2 == null) && curve2.Length >= 0.001 && Math.Abs((curve2.GetEndPoint(1) - curve2.GetEndPoint(0)).Normalize().DotProduct(xyz_1)) < 0.3 && edge.Reference != null)
							{
								double item = ((curve2.GetEndPoint(0) + curve2.GetEndPoint(1)) / 2.0 - xyz_0).DotProduct(xyz_1);
								list_0.Add((item, edge.Reference));
							}
						}
						catch
						{
						}
					}
				}
				else if (curve.Reference != null)
				{
					double item2 = (curve.Evaluate(0.5, normalized: true) - xyz_0).DotProduct(xyz_1);
					list_0.Add((item2, curve.Reference));
				}
			}
			else if (line.Reference != null)
			{
				double item3 = ((line.GetEndPoint(0) + line.GetEndPoint(1)) / 2.0 - xyz_0).DotProduct(xyz_1);
				list_0.Add((item3, line.Reference));
			}
		}
	}

	private void KfYCQuun38D(View view_0, FamilyInstance familyInstance_0, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, double double_0, List<(double, Reference)> list_0)
	{
		if (familyInstance_0 == null)
		{
			return;
		}
		try
		{
			double num = double.MaxValue;
			double num2 = double.MinValue;
			double num3 = double.MaxValue;
			double num4 = double.MinValue;
			BoundingBoxXYZ boundingBoxXYZ = ((Element)familyInstance_0).get_BoundingBox((View)null);
			if (boundingBoxXYZ != null)
			{
				for (int i = 0; i < 2; i++)
				{
					for (int j = 0; j < 2; j++)
					{
						for (int k = 0; k < 2; k++)
						{
							XYZ xYZ = new XYZ((i != 0) ? boundingBoxXYZ.Max.X : boundingBoxXYZ.Min.X, (j != 0) ? boundingBoxXYZ.Max.Y : boundingBoxXYZ.Min.Y, (k != 0) ? boundingBoxXYZ.Max.Z : boundingBoxXYZ.Min.Z);
							double num5 = (xYZ - xyz_0).DotProduct(xyz_2);
							double num6 = (xYZ - xyz_0).DotProduct(xyz_1);
							if (!(num5 >= num))
							{
								num = num5;
							}
							if (!(num5 <= num2))
							{
								num2 = num5;
							}
							if (!(num6 >= num3))
							{
								num3 = num6;
							}
							if (!(num6 <= num4))
							{
								num4 = num6;
							}
						}
					}
				}
			}
			if (num == double.MaxValue)
			{
				return;
			}
			LogHelper.Log($"[DIM-FOUNDATION] Bottom Col {familyInstance_0.Id.Value}: U=[{num * 304.8:F0},{num2 * 304.8:F0}], V_min={num3 * 304.8:F0}");
			List<Element> list = new FilteredElementCollector(TZlC6CeterX, view_0.Id).OfCategory(BuiltInCategory.OST_StructuralFoundation).WhereElementIsNotElementType().ToList();
			if (list.Count == 0)
			{
				list = new FilteredElementCollector(TZlC6CeterX, view_0.Id).OfCategory(BuiltInCategory.OST_Floors).WhereElementIsNotElementType().ToList();
			}
			if (list.Any())
			{
				Element element = null;
				double num7 = double.MaxValue;
				double num8 = 0.0;
				foreach (Element item3 in list)
				{
					if (WXkCQOZNeH6(item3))
					{
						continue;
					}
					BoundingBoxXYZ boundingBoxXYZ2 = item3.get_BoundingBox((View)null);
					if (boundingBoxXYZ2 == null)
					{
						continue;
					}
					double num9 = double.MaxValue;
					double num10 = double.MinValue;
					double num11 = double.MaxValue;
					double num12 = double.MinValue;
					for (int l = 0; l < 2; l++)
					{
						for (int m = 0; m < 2; m++)
						{
							for (int n = 0; n < 2; n++)
							{
								XYZ xYZ2 = new XYZ((l != 0) ? boundingBoxXYZ2.Max.X : boundingBoxXYZ2.Min.X, (m != 0) ? boundingBoxXYZ2.Max.Y : boundingBoxXYZ2.Min.Y, (n != 0) ? boundingBoxXYZ2.Max.Z : boundingBoxXYZ2.Min.Z);
								double num13 = (xYZ2 - xyz_0).DotProduct(xyz_2);
								double num14 = (xYZ2 - xyz_0).DotProduct(xyz_1);
								if (!(num13 >= num9))
								{
									num9 = num13;
								}
								if (!(num13 <= num10))
								{
									num10 = num13;
								}
								if (!(num14 >= num11))
								{
									num11 = num14;
								}
								if (!(num14 <= num12))
								{
									num12 = num14;
								}
							}
						}
					}
					if (num10 <= num - 125.0 / 381.0 || !(num9 < num2 + 125.0 / 381.0))
					{
						continue;
					}
					double num15 = Math.Abs(num12 - num3);
					if (!(num15 >= 1.9685039370078738) && num11 < num3 - 125.0 / 381.0)
					{
						double num16 = num12 - num11;
						if (num16 > 0.49212598425196846 && num15 < num7)
						{
							num7 = num15;
							num8 = num16;
							element = item3;
						}
					}
				}
				if (element != null)
				{
					LogHelper.Log($"[DIM-FOUNDATION] Found target foundation: '{element.Name}' (Id: {element.Id.Value}), H={num8 * 304.8:F0}mm");
					List<(double, Reference)> list2 = new List<(double, Reference)>();
					if (element is FamilyInstance familyInstance)
					{
						try
						{
							Reference reference = familyInstance.GetReferences(FamilyInstanceReferenceType.Top).FirstOrDefault();
							Reference reference2 = familyInstance.GetReferences(FamilyInstanceReferenceType.Bottom).FirstOrDefault();
							if (reference != null && reference2 != null)
							{
								BoundingBoxXYZ boundingBoxXYZ3 = element.get_BoundingBox(view_0);
								if (boundingBoxXYZ3 != null)
								{
									double item = (new XYZ(0.0, 0.0, boundingBoxXYZ3.Max.Z) - xyz_0).DotProduct(xyz_1);
									double item2 = (new XYZ(0.0, 0.0, boundingBoxXYZ3.Min.Z) - xyz_0).DotProduct(xyz_1);
									list2.Add((item, reference));
									list2.Add((item2, reference2));
									LogHelper.Log("[DIM-FOUNDATION] Used FamilyInstance Top/Bottom references");
								}
							}
						}
						catch
						{
						}
					}
					if (list2.Count < 2)
					{
						NXvCQ1mHZl2(element, view_0, xyz_0, xyz_1, list2);
					}
					if (list2.Count < 2)
					{
						BoundingBoxXYZ boundingBoxXYZ4 = element.get_BoundingBox(view_0);
						if (boundingBoxXYZ4 == null)
						{
							return;
						}
						double num17 = (new XYZ(0.0, 0.0, boundingBoxXYZ4.Max.Z) - xyz_0).DotProduct(xyz_1);
						double num18 = (new XYZ(0.0, 0.0, boundingBoxXYZ4.Min.Z) - xyz_0).DotProduct(xyz_1);
						if (!(num17 >= num18))
						{
							double num19 = num17;
							num17 = num18;
							num18 = num19;
						}
						GraphicsStyle graphicsStyle = ehICQpBJZ54();
						XYZ endpoint = yqfCQdBJfrd(view_0, new XYZ(double_0 - 0.016404199475065617, num18, 0.0));
						XYZ endpoint2 = yqfCQdBJfrd(view_0, new XYZ(double_0 + 0.016404199475065617, num18, 0.0));
						if (TZlC6CeterX.Create.NewDetailCurve(view_0, Line.CreateBound(endpoint, endpoint2)) is DetailLine detailLine)
						{
							if (graphicsStyle != null)
							{
								detailLine.LineStyle = graphicsStyle;
							}
							list_0.Add((num18, new Reference(detailLine)));
						}
						XYZ endpoint3 = yqfCQdBJfrd(view_0, new XYZ(double_0 - 0.016404199475065617, num17, 0.0));
						XYZ endpoint4 = yqfCQdBJfrd(view_0, new XYZ(double_0 + 0.016404199475065617, num17, 0.0));
						if (TZlC6CeterX.Create.NewDetailCurve(view_0, Line.CreateBound(endpoint3, endpoint4)) is DetailLine detailLine2)
						{
							if (graphicsStyle != null)
							{
								detailLine2.LineStyle = graphicsStyle;
							}
							list_0.Add((num17, new Reference(detailLine2)));
						}
						LogHelper.Log($"[DIM-FOUNDATION] Fallback invisible lines: botV={num18 * 304.8:F0}mm, topV={num17 * 304.8:F0}mm");
						return;
					}
					list2.Sort(((double V, Reference Ref) a, (double V, Reference Ref) b) => a.V.CompareTo(b.V));
					List<(double, Reference)> list3 = new List<(double, Reference)> { list2[0] };
					for (int num20 = 1; num20 < list2.Count; num20++)
					{
						if (!(Math.Abs(list2[num20].Item1 - list3.Last().Item1) <= 25.0 / 762.0))
						{
							list3.Add(list2[num20]);
						}
					}
					foreach (var item4 in list3)
					{
						list_0.Add(item4);
					}
					LogHelper.Log($"[DIM-FOUNDATION] Added {list3.Count} foundation face refs: botV={list3.First().Item1 * 304.8:F0}mm, topV={list3.Last().Item1 * 304.8:F0}mm, H={(list3.Last().Item1 - list3.First().Item1) * 304.8:F0}mm");
				}
				else
				{
					LogHelper.Log("[DIM-FOUNDATION] No matching foundation supporting bottom column");
				}
			}
			else
			{
				LogHelper.Log("[DIM-FOUNDATION] No foundation elements found in view");
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("[DIM-FOUNDATION] Failed to extract foundation refs", ex);
		}
	}

	private void NXvCQ1mHZl2(Element element_1, View view_0, XYZ xyz_0, XYZ xyz_1, List<(double, Reference)> list_0)
	{
		Options options = new Options
		{
			ComputeReferences = true,
			View = view_0
		};
		GeometryElement geometryElement = null;
		try
		{
			geometryElement = element_1.get_Geometry(options);
		}
		catch
		{
		}
		if (!(geometryElement == null))
		{
			YqKCQ7LsXj7(geometryElement, xyz_0, xyz_1, list_0);
		}
	}

	private void YqKCQ7LsXj7(GeometryElement geometryElement_0, XYZ xyz_0, XYZ xyz_1, List<(double, Reference)> list_0)
	{
		foreach (GeometryObject item2 in geometryElement_0)
		{
			if (!(item2 is Solid { Volume: >0.0 } solid))
			{
				if (item2 is GeometryInstance geometryInstance)
				{
					GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
					if (instanceGeometry != null)
					{
						YqKCQ7LsXj7(instanceGeometry, xyz_0, xyz_1, list_0);
					}
				}
				continue;
			}
			foreach (Face face in solid.Faces)
			{
				if (face is PlanarFace planarFace && Math.Abs(planarFace.FaceNormal.DotProduct(xyz_1)) > 0.9 && planarFace.Reference != null)
				{
					double item = (planarFace.Origin - xyz_0).DotProduct(xyz_1);
					list_0.Add((item, planarFace.Reference));
				}
			}
		}
	}

	private bool WXkCQOZNeH6(Element element_1)
	{
		string text = element_1.Name ?? "";
		string text2 = "";
		if (element_1 is FamilyInstance { Symbol: not null } familyInstance)
		{
			text2 = familyInstance.Symbol.FamilyName ?? "";
			text = text + " " + familyInstance.Symbol.Name;
		}
		string text3 = (text + " " + text2).ToLower();
		if (!text3.Contains("coc") && !text3.Contains("cọc") && !text3.Contains("pile"))
		{
			return false;
		}
		string[] array = new string[9] { "đài", "dai", "bệ", "be", "móng", "mong", "cap", "footing", "slab" };
		foreach (string value in array)
		{
			if (text3.Contains(value))
			{
				return false;
			}
		}
		return true;
	}

	private void uJCCQqM4lZJ(View view_0, List<FamilyInstance> list_0, List<Rebar> list_1)
	{
		LogHelper.Log("[DIM-LEVEL] Starting level-to-level dims...");
		DimensionType dimensionType = q6hCQAkOqZD();
		if (dimensionType != null)
		{
			XYZ origin = view_0.Origin;
			XYZ upDirection = view_0.UpDirection;
			XYZ rightDirection = view_0.RightDirection;
			List<Level> list = (from Level l in new FilteredElementCollector(TZlC6CeterX, view_0.Id).OfClass(typeof(Level))
				orderby l.ProjectElevation
				select l).ToList();
			LogHelper.Log($"[DIM-LEVEL] Found {list.Count} levels in view");
			if (list.Count >= 2)
			{
				List<(double, Reference, string)> list2 = new List<(double, Reference, string)>();
				foreach (Level item2 in list)
				{
					try
					{
						Reference item = new Reference(item2);
						double num = (new XYZ(0.0, 0.0, item2.ProjectElevation) - origin).DotProduct(upDirection);
						list2.Add((num, item, item2.Name));
						LogHelper.Log($"  Level '{item2.Name}': elev={item2.ProjectElevation * 304.8:F0}mm, V={num:F4}");
					}
					catch (Exception ex)
					{
						LogHelper.dJPnYzDI6v1("  Level '" + item2.Name + "': failed to get ref", ex);
					}
				}
				if (list2.Count >= 2)
				{
					list2.Sort(((double V, Reference Ref, string Name) a, (double V, Reference Ref, string Name) b) => a.V.CompareTo(b.V));
					double num2 = double.MaxValue;
					foreach (FamilyInstance item3 in list_0)
					{
						BoundingBoxXYZ boundingBoxXYZ = ((Element)item3).get_BoundingBox((View)null);
						if (boundingBoxXYZ == null)
						{
							continue;
						}
						for (int num3 = 0; num3 < 2; num3++)
						{
							for (int num4 = 0; num4 < 2; num4++)
							{
								for (int num5 = 0; num5 < 2; num5++)
								{
									double num6 = (new XYZ((num3 != 0) ? boundingBoxXYZ.Max.X : boundingBoxXYZ.Min.X, (num4 != 0) ? boundingBoxXYZ.Max.Y : boundingBoxXYZ.Min.Y, (num5 != 0) ? boundingBoxXYZ.Max.Z : boundingBoxXYZ.Min.Z) - origin).DotProduct(rightDirection);
									if (!(num6 >= num2))
									{
										num2 = num6;
									}
								}
							}
						}
					}
					if (num2 == double.MaxValue)
					{
						return;
					}
					double num7 = EmNCQWU9Vtv(view_0, list_1);
					double num8 = 0.0;
					try
					{
						Parameter parameter = dimensionType.LookupParameter("Dimension Line Snap Distance");
						if (parameter == null)
						{
							parameter = dimensionType.LookupParameter("Khoảng cách bắt đường kích thước");
						}
						if (parameter != null && parameter.HasValue)
						{
							num8 = parameter.AsDouble();
						}
					}
					catch
					{
					}
					if (!(num8 > 0.0))
					{
						num8 = 0.0213254593175853;
					}
					int scale = view_0.Scale;
					double num9 = num7 + (double)scale * num8;
					double num10 = num2 - num9;
					LogHelper.Log($"[DIM-LEVEL] colLeftU={num2:F4}, stirrupOffset={num7:F4}, snapDist={num8:F6}, scale={scale}, levelOffset={num9:F4}, dimU={num10:F4}");
					try
					{
						ReferenceArray referenceArray = new ReferenceArray();
						foreach (var item4 in list2)
						{
							referenceArray.Append(item4.Item2);
						}
						XYZ xYZ = yqfCQdBJfrd(view_0, new XYZ(num10, list2.First().Item1, 0.0));
						XYZ xYZ2 = yqfCQdBJfrd(view_0, new XYZ(num10, list2.Last().Item1, 0.0));
						if (xYZ.DistanceTo(xYZ2) >= 0.01)
						{
							Line line = Line.CreateBound(xYZ, xYZ2);
							if (TZlC6CeterX.Create.NewDimension(view_0, line, referenceArray, dimensionType) != null)
							{
								LogHelper.Log($"[DIM-LEVEL] ✓ Created level dim chain with {referenceArray.Size} levels");
							}
						}
						else
						{
							LogHelper.WjZndVAcK3k("[DIM-LEVEL] Dim points too close");
						}
						return;
					}
					catch (Exception ex2)
					{
						LogHelper.dJPnYzDI6v1("[DIM-LEVEL] Failed to create dimension", ex2);
						return;
					}
				}
				LogHelper.WjZndVAcK3k("[DIM-LEVEL] Not enough level refs");
			}
			else
			{
				LogHelper.WjZndVAcK3k("[DIM-LEVEL] Need at least 2 levels for dim");
			}
		}
		else
		{
			LogHelper.WjZndVAcK3k("[DIM-LEVEL] No linear DimensionType found");
		}
	}

	private void quLCQg4FqT6(View view_0, List<FamilyInstance> list_0, List<Rebar> list_1)
	{
		_003C_003Ec__DisplayClass25_0 CS_0024_003C_003E8__locals6 = new _003C_003Ec__DisplayClass25_0();
		CS_0024_003C_003E8__locals6.pidRiSnvC5m = this;
		if (list_1 == null || !list_1.Any())
		{
			return;
		}
		SortedSet<double> sortedSet = new SortedSet<double>();
		CS_0024_003C_003E8__locals6.MbVRiy8bQur = 0.0;
		if (list_0 != null && list_0.Count > 0)
		{
			double num = double.MaxValue;
			foreach (FamilyInstance item in list_0)
			{
				BoundingBoxXYZ boundingBoxXYZ = ((Element)item).get_BoundingBox((View)null);
				if (boundingBoxXYZ != null && boundingBoxXYZ.Min.Z < num)
				{
					num = boundingBoxXYZ.Min.Z;
				}
			}
			if (num < double.MaxValue)
			{
				CS_0024_003C_003E8__locals6.MbVRiy8bQur = num;
			}
		}
		List<(double, double, Rebar)> list = new List<(double, double, Rebar)>();
		foreach (Rebar item2 in list_1)
		{
			try
			{
				IList<Curve> centerlineCurves = item2.GetCenterlineCurves(false, true, true, MultiplanarOption.IncludeOnlyPlanarCurves, 0);
				if (centerlineCurves == null || centerlineCurves.Count <= 0)
				{
					continue;
				}
				double num2 = double.MaxValue;
				double num3 = double.MinValue;
				foreach (Curve item3 in centerlineCurves)
				{
					double z = item3.GetEndPoint(0).Z;
					double z2 = item3.GetEndPoint(1).Z;
					if (!(z >= num2))
					{
						num2 = z;
					}
					if (!(z2 >= num2))
					{
						num2 = z2;
					}
					if (!(z <= num3))
					{
						num3 = z;
					}
					if (z2 > num3)
					{
						num3 = z2;
					}
				}
				if (!(num2 >= double.MaxValue))
				{
					num2 = CS_0024_003C_003E8__locals6.FgwRiffYVhx(num2);
					num3 = CS_0024_003C_003E8__locals6.FgwRiffYVhx(num3);
				}
				if (num2 < double.MaxValue)
				{
					sortedSet.Add(num2);
					sortedSet.Add(num3);
					list.Add((num2, num3, item2));
				}
			}
			catch
			{
			}
		}
		list = list.OrderBy(((double minZ, double maxZ, Rebar bar) r) => r.minZ).ToList();
		for (int num4 = 0; num4 < list.Count - 1; num4++)
		{
			for (int num5 = num4 + 1; num5 < list.Count; num5++)
			{
				double num6 = Math.Max(list[num4].Item1, list[num5].Item1);
				double num7 = Math.Min(list[num4].Item2, list[num5].Item2);
				if (!(num7 <= num6 + 25.0 / 762.0))
				{
					sortedSet.Add(num6);
					sortedSet.Add(num7);
				}
			}
		}
		if (sortedSet.Count < 2)
		{
			return;
		}
		List<double> list2 = new List<double>();
		foreach (double item4 in sortedSet)
		{
			if (list2.Count == 0 || Math.Abs(item4 - list2.Last()) > 25.0 / 762.0)
			{
				list2.Add(item4);
			}
		}
		if (list2.Count < 2)
		{
			return;
		}
		XYZ origin = view_0.Origin;
		XYZ upDirection = view_0.UpDirection;
		XYZ rightDirection = view_0.RightDirection;
		double num8 = double.MinValue;
		foreach (FamilyInstance item5 in list_0)
		{
			BoundingBoxXYZ boundingBoxXYZ2 = ((Element)item5).get_BoundingBox((View)null);
			if (boundingBoxXYZ2 == null)
			{
				continue;
			}
			for (int num9 = 0; num9 < 2; num9++)
			{
				for (int num10 = 0; num10 < 2; num10++)
				{
					for (int num11 = 0; num11 < 2; num11++)
					{
						double num12 = (new XYZ((num9 != 0) ? boundingBoxXYZ2.Max.X : boundingBoxXYZ2.Min.X, (num10 != 0) ? boundingBoxXYZ2.Max.Y : boundingBoxXYZ2.Min.Y, (num11 != 0) ? boundingBoxXYZ2.Max.Z : boundingBoxXYZ2.Min.Z) - origin).DotProduct(rightDirection);
						if (!(num12 <= num8))
						{
							num8 = num12;
						}
					}
				}
			}
		}
		if (num8 == double.MinValue)
		{
			return;
		}
		double num13 = JiEC6iRurPN.DimContinuousOffsetX / 304.8;
		double num14 = num8 + num13;
		ReferenceArray referenceArray = new ReferenceArray();
		List<ElementId> list3 = new List<ElementId>();
		foreach (double item6 in list2)
		{
			double y = (new XYZ(0.0, 0.0, item6) - origin).DotProduct(upDirection);
			XYZ endpoint = yqfCQdBJfrd(view_0, new XYZ(num14 - 0.016404199475065617, y, 0.0));
			XYZ endpoint2 = yqfCQdBJfrd(view_0, new XYZ(num14 + 0.016404199475065617, y, 0.0));
			try
			{
				if (TZlC6CeterX.Create.NewDetailCurve(view_0, Line.CreateBound(endpoint, endpoint2)) is DetailLine detailLine)
				{
					referenceArray.Append(new Reference(detailLine));
					list3.Add(detailLine.Id);
				}
			}
			catch
			{
			}
		}
		try
		{
			GraphicsStyle graphicsStyle = ehICQpBJZ54();
			LogHelper.Log("[DIM-HEIGHT] Invisible line style: " + ((graphicsStyle == null) ? "NOT FOUND" : graphicsStyle.Name));
			if (graphicsStyle != null)
			{
				foreach (ElementId item7 in list3)
				{
					try
					{
						if (TZlC6CeterX.GetElement(item7) is CurveElement curveElement)
						{
							curveElement.LineStyle = graphicsStyle;
						}
					}
					catch
					{
					}
				}
			}
		}
		catch
		{
		}
		if (referenceArray.Size < 2)
		{
			return;
		}
		try
		{
			double y2 = (new XYZ(0.0, 0.0, list2.First()) - origin).DotProduct(upDirection);
			double y3 = (new XYZ(0.0, 0.0, list2.Last()) - origin).DotProduct(upDirection);
			XYZ xYZ = yqfCQdBJfrd(view_0, new XYZ(num14, y2, 0.0));
			XYZ xYZ2 = yqfCQdBJfrd(view_0, new XYZ(num14, y3, 0.0));
			if (xYZ.DistanceTo(xYZ2) >= 0.01)
			{
				Line line = Line.CreateBound(xYZ, xYZ2);
				Dimension dimension = TZlC6CeterX.Create.NewDimension(view_0, line, referenceArray);
				if (!string.IsNullOrEmpty(JiEC6iRurPN.SelectedDimensionTypeName))
				{
					DimensionType dimensionType = new FilteredElementCollector(TZlC6CeterX).OfClass(typeof(DimensionType)).Cast<DimensionType>().FirstOrDefault((DimensionType d) => d.Name == CS_0024_003C_003E8__locals6.pidRiSnvC5m.JiEC6iRurPN.SelectedDimensionTypeName);
					if (dimensionType != null)
					{
						dimension.DimensionType = dimensionType;
					}
				}
				LogHelper.Log($"[DIM-HEIGHT] Created continuous height dim with {referenceArray.Size} refs");
			}
			else
			{
				LogHelper.WjZndVAcK3k("[DIM-HEIGHT] Dim line too short");
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("[DIM-HEIGHT] Failed", ex);
		}
	}

	private void MkOCQatjTky(View view_0, FamilyInstance familyInstance_0, List<Rebar> list_0)
	{
		if (string.IsNullOrEmpty(JiEC6iRurPN.SelectedStirrupTagTypeName))
		{
			return;
		}
		FamilySymbol familySymbol = AK1CQYMJX31();
		if (familySymbol == null)
		{
			return;
		}
		XYZ origin = view_0.Origin;
		XYZ upDirection = view_0.UpDirection;
		XYZ rightDirection = view_0.RightDirection;
		HashSet<ElementId> hashSet = new HashSet<ElementId>(new FilteredElementCollector(TZlC6CeterX, view_0.Id).OfClass(typeof(Rebar)).ToElementIds());
		double num = JiEC6iRurPN.StirrupTagOffsetX / 304.8;
		double num2 = double.MaxValue;
		BoundingBoxXYZ boundingBoxXYZ = ((Element)familyInstance_0).get_BoundingBox((View)null);
		if (boundingBoxXYZ != null)
		{
			for (int i = 0; i < 2; i++)
			{
				for (int j = 0; j < 2; j++)
				{
					for (int k = 0; k < 2; k++)
					{
						double num3 = (new XYZ((i != 0) ? boundingBoxXYZ.Max.X : boundingBoxXYZ.Min.X, (j != 0) ? boundingBoxXYZ.Max.Y : boundingBoxXYZ.Min.Y, (k != 0) ? boundingBoxXYZ.Max.Z : boundingBoxXYZ.Min.Z) - origin).DotProduct(rightDirection);
						if (!(num3 >= num2))
						{
							num2 = num3;
						}
					}
				}
			}
		}
		if (num2 == double.MaxValue)
		{
			return;
		}
		double num4 = num2 - num;
		int num5 = 0;
		List<double> list = new List<double>();
		foreach (Rebar item in list_0)
		{
			if (!hashSet.Contains(item.Id) || atrCQS5hYOx(item))
			{
				continue;
			}
			BoundingBoxXYZ boundingBoxXYZ2 = ((Element)item).get_BoundingBox((View)null);
			if (boundingBoxXYZ2 == null)
			{
				continue;
			}
			double num6 = ((boundingBoxXYZ2.Min + boundingBoxXYZ2.Max) / 2.0 - origin).DotProduct(upDirection);
			double num7 = JiEC6iRurPN.StirrupTagOffsetY / 304.8;
			double fvyRi8q0q5b = num6 + num7;
			double num8 = num4;
			double num9 = 4.0 * (double)view_0.Scale / 304.8;
			int num10 = Enumerable.Count(list, (double v) => Math.Abs(v - fvyRi8q0q5b) < 0.49212598425196846);
			if (num10 > 0)
			{
				num8 -= (double)num10 * num9;
			}
			list.Add(fvyRi8q0q5b);
			XYZ xYZ = yqfCQdBJfrd(view_0, new XYZ(num8, fvyRi8q0q5b, 0.0));
			try
			{
				Reference reference = null;
				try
				{
					IList<Subelement> subelements = item.GetSubelements();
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
					reference = new Reference(item);
				}
				IndependentTag independentTag = IndependentTag.Create(TZlC6CeterX, view_0.Id, reference, addLeader: false, TagMode.TM_ADDBY_CATEGORY, TagOrientation.Vertical, xYZ);
				try
				{
					independentTag.ChangeTypeId(familySymbol.Id);
				}
				catch
				{
				}
				try
				{
					independentTag.TagHeadPosition = xYZ;
				}
				catch
				{
				}
				num5++;
			}
			catch (Exception ex)
			{
				LogHelper.dJPnYzDI6v1($"[TAG-STIRRUP] Failed rebar={item.Id.Value}", ex);
			}
		}
		LogHelper.Log($"[TAG-STIRRUP] Tagged {num5} individual M_T1 rebars");
	}

	private void mo6CQKpvYwi(View view_0, List<FamilyInstance> list_0)
	{
		HashSet<ElementId> hashSet = new HashSet<ElementId>(new FilteredElementCollector(TZlC6CeterX, view_0.Id).OfClass(typeof(Rebar)).ToElementIds());
		List<(FamilyInstance, string, double, List<(string, string, int, Rebar)>)> list = new List<(FamilyInstance, string, double, List<(string, string, int, Rebar)>)>();
		foreach (FamilyInstance item8 in list_0)
		{
			string text = "?";
			double num = 0.0;
			try
			{
				Parameter parameter = ((Element)item8).get_Parameter(BuiltInParameter.FAMILY_BASE_LEVEL_PARAM);
				if (parameter != null && TZlC6CeterX.GetElement(parameter.AsElementId()) is Level level)
				{
					text = level.Name;
					num = level.Elevation;
				}
			}
			catch
			{
			}
			RebarHostData rebarHostData = RebarHostData.GetRebarHostData(item8);
			if (rebarHostData == null)
			{
				continue;
			}
			IList<Rebar> list2 = null;
			try
			{
				list2 = rebarHostData.GetRebarsInHost();
			}
			catch
			{
				continue;
			}
			List<(string, string, int, Rebar)> list3 = new List<(string, string, int, Rebar)>();
			foreach (Rebar item9 in list2)
			{
				if (item9 == null || !hashSet.Contains(item9.Id))
				{
					continue;
				}
				string item = "";
				try
				{
					Parameter parameter2 = ((Element)item9).get_Parameter(BuiltInParameter.REBAR_SHAPE);
					object obj3;
					if (parameter2 != null)
					{
						Element element = TZlC6CeterX.GetElement(parameter2.AsElementId());
						if (element != null)
						{
							obj3 = element.Name;
							if (obj3 != null)
							{
								goto IL_013b;
							}
						}
						else
						{
							obj3 = null;
						}
						obj3 = "";
						goto IL_013b;
					}
					continue;
					IL_013b:
					item = (string)obj3;
				}
				catch
				{
				}
				if (atrCQS5hYOx(item9))
				{
					continue;
				}
				ElementId shapeId = item9.GetShapeId();
				if (shapeId != ElementId.InvalidElementId && TZlC6CeterX.GetElement(shapeId) is RebarShape { RebarStyle: RebarStyle.StirrupTie })
				{
					continue;
				}
				string item2 = "";
				try
				{
					Parameter parameter3 = ((Element)item9).get_Parameter(BuiltInParameter.REBAR_NUMBER);
					if (parameter3 != null)
					{
						item2 = parameter3.AsString() ?? parameter3.AsValueString() ?? "";
					}
				}
				catch
				{
				}
				int item3 = 0;
				try
				{
					BoundingBoxXYZ boundingBoxXYZ = ((Element)item9).get_BoundingBox((View)null);
					if (boundingBoxXYZ != null)
					{
						item3 = (int)Math.Round((boundingBoxXYZ.Min.Z + boundingBoxXYZ.Max.Z) / 2.0 * 304.8);
					}
				}
				catch
				{
				}
				list3.Add((item, item2, item3, item9));
			}
			if (list3.Any())
			{
				list.Add((item8, text, num, list3));
				LogHelper.Log($"[BD] Col {item8.Id.Value}: BaseLevel='{text}', elev={num * 304.8:F0}mm, bars={list3.Count}");
			}
		}
		if (!list.Any())
		{
			return;
		}
		foreach (var item10 in list)
		{
			foreach (var item11 in item10.Item4)
			{
				try
				{
					item11.Item4.SetUnobscuredInView(view_0, unobscured: true);
				}
				catch
				{
				}
			}
		}
		TZlC6CeterX.Regenerate();
		List<(FamilyInstance, string, double, string, string, Rebar, List<Rebar>)> list4 = new List<(FamilyInstance, string, double, string, string, Rebar, List<Rebar>)>();
		foreach (var item12 in list)
		{
			foreach (var item13 in item12.Item4.GroupBy(((string shapeName, string rebarNumber, int bboxZmm, Rebar bar) b) => new { b.shapeName, b.rebarNumber, b.bboxZmm }).OrderBy(g => g.Key.shapeName).ThenBy(g => g.Key.rebarNumber)
				.ThenBy(g => g.Key.bboxZmm))
			{
				list4.Add((item12.Item1, item12.Item2, item12.Item3, item13.Key.shapeName, item13.Key.rebarNumber, item13.First().Item4, item13.Select(((string shapeName, string rebarNumber, int bboxZmm, Rebar bar) b) => b.bar).ToList()));
				LogHelper.Log($"[BD-GROUP] Col {item12.Item1.Id.Value}, level='{item12.Item2}', shape={item13.Key.shapeName}, rebarNo={item13.Key.rebarNumber}, bboxZ={item13.Key.bboxZmm}mm, count={item13.Count()}");
			}
		}
		list4 = list4.OrderBy(((FamilyInstance col, string levelName, double elevation, string shapeName, string rebarNumber, Rebar representative, List<Rebar> allBars) g) => g.elevation).ThenBy(((FamilyInstance col, string levelName, double elevation, string shapeName, string rebarNumber, Rebar representative, List<Rebar> allBars) g) => g.shapeName).ThenBy(((FamilyInstance col, string levelName, double elevation, string shapeName, string rebarNumber, Rebar representative, List<Rebar> allBars) g) => g.rebarNumber)
			.ToList();
		LogHelper.Log($"[BD] Total groups: {list4.Count}");
		XYZ rightDirection = view_0.RightDirection;
		XYZ upDirection = view_0.UpDirection;
		List<(int, string, double, string, string, double, double, double, bool)> list5 = new List<(int, string, double, string, string, double, double, double, bool)>();
		double num2 = list4.Min(((FamilyInstance col, string levelName, double elevation, string shapeName, string rebarNumber, Rebar representative, List<Rebar> allBars) bg) => bg.elevation);
		double num3 = list4.Max(((FamilyInstance col, string levelName, double elevation, string shapeName, string rebarNumber, Rebar representative, List<Rebar> allBars) bg) => bg.elevation);
		LogHelper.Log($"[CHAIN] Elevation range: min={num2 * 304.8:F0}mm (mong), max={num3 * 304.8:F0}mm (mai)");
		for (int num4 = 0; num4 < list4.Count; num4++)
		{
			(FamilyInstance, string, double, string, string, Rebar, List<Rebar>) tuple = list4[num4];
			double num5 = 0.0;
			double num6 = 0.0;
			double num7 = 0.0;
			bool flag = false;
			try
			{
				BoundingBoxXYZ boundingBoxXYZ2 = ((Element)tuple.Item6).get_BoundingBox((View)null);
				if (boundingBoxXYZ2 != null)
				{
					num5 = boundingBoxXYZ2.Min.Z;
					num6 = boundingBoxXYZ2.Max.Z;
					XYZ source = (boundingBoxXYZ2.Min + boundingBoxXYZ2.Max) / 2.0;
					num7 = rightDirection.DotProduct(source);
				}
			}
			catch
			{
			}
			try
			{
				IList<Curve> centerlineCurves = tuple.Item6.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeOnlyPlanarCurves, 0);
				if (centerlineCurves != null)
				{
					Line line = null;
					double num8 = 0.0;
					foreach (Curve item14 in centerlineCurves)
					{
						if (item14 is Line line2 && Math.Abs((line2.GetEndPoint(1) - line2.GetEndPoint(0)).Normalize().DotProduct(upDirection)) > 0.7 && line2.Length > num8)
						{
							num8 = line2.Length;
							line = line2;
						}
					}
					if (line != null)
					{
						XYZ source2 = (line.GetEndPoint(0) + line.GetEndPoint(1)) / 2.0;
						num7 = rightDirection.DotProduct(source2);
					}
				}
			}
			catch
			{
			}
			if (!(tuple.Item3 <= num2 + 0.01) && tuple.Item3 < num3 - 0.01)
			{
				try
				{
					IList<Curve> centerlineCurves2 = tuple.Item6.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeOnlyPlanarCurves, 0);
					if (centerlineCurves2 != null)
					{
						foreach (Curve item15 in centerlineCurves2)
						{
							if (item15 is Line line3 && Math.Abs((line3.GetEndPoint(1) - line3.GetEndPoint(0)).Normalize().DotProduct(upDirection)) < 0.5 && !(line3.Length <= 125.0 / 762.0))
							{
								flag = true;
								break;
							}
						}
					}
				}
				catch
				{
				}
			}
			list5.Add((num4, tuple.Item2, tuple.Item3, tuple.Item4, tuple.Item5, num5, num6, num7, flag));
			LogHelper.Log($"[CHAIN] group[{num4}] level='{tuple.Item2}', shape={tuple.Item4}, rebarNo={tuple.Item5}, zMin={num5 * 304.8:F0}mm, zMax={num6 * 304.8:F0}mm, uPos={num7 * 304.8:F0}mm, bent={flag}");
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		int value = 0;
		double num9 = 6.561679790026247;
		List<IGrouping<double, (int, string, double, string, string, double, double, double, bool)>> list6 = list5.GroupBy(((int idx, string levelName, double elevation, string shapeName, string rebarNumber, double zMin, double zMax, double uPos, bool isHorizontalBent) g) => g.elevation).OrderBy((IGrouping<double, (int idx, string levelName, double elevation, string shapeName, string rebarNumber, double zMin, double zMax, double uPos, bool isHorizontalBent)> lg) => lg.Key).ToList();
		List<(int, double, string, double)> list7 = new List<(int, double, string, double)>();
		foreach (IGrouping<double, (int, string, double, string, string, double, double, double, bool)> item16 in list6)
		{
			List<(int, string, double, string, string, double, double, double, bool)> list8 = item16.OrderBy(((int idx, string levelName, double elevation, string shapeName, string rebarNumber, double zMin, double zMax, double uPos, bool isHorizontalBent) g) => g.uPos).ToList();
			List<(int, double, string, double)> list9 = new List<(int, double, string, double)>();
			HashSet<int> hashSet2 = new HashSet<int>();
			foreach (var item17 in list8)
			{
				int num10 = -1;
				if (!item17.Item9)
				{
					if (list7.Count > 0)
					{
						foreach (var item18 in list7.OrderBy(((int chainId, double zMax, string shapeName, double uPos) p) => p.uPos).ToList())
						{
							if (!hashSet2.Contains(item18.Item1))
							{
								double num11 = Math.Abs(item18.Item2 - item17.Item6);
								if (!(num11 >= num9))
								{
									(num10, _, _, _) = item18;
									hashSet2.Add(item18.Item1);
									LogHelper.Log($"[CHAIN] group[{item17.Item1}] matched prev chain {item18.Item1} (zDist={num11 * 304.8:F0}mm, prevU={item18.Item4 * 304.8:F0}mm)");
									break;
								}
							}
						}
					}
					if (num10 < 0)
					{
						num10 = value++;
					}
					dictionary[item17.Item1] = num10;
					list9.Add((num10, item17.Item7, item17.Item4, item17.Item8));
					LogHelper.Log($"[CHAIN] group[{item17.Item1}] => chain {num10} (level={item17.Item2}, shape={item17.Item4}, uPos={item17.Item8 * 304.8:F0}mm)");
				}
				else
				{
					num10 = value++;
					dictionary[item17.Item1] = num10;
					LogHelper.Log($"[CHAIN] group[{item17.Item1}] => chain {num10} (BENT BAR, isolated)");
				}
			}
			list7 = list9;
		}
		LogHelper.Log($"[CHAIN] Total chains: {value}");
		double num12 = JiEC6iRurPN.BendingDetailOffsetX / 304.8;
		double num13 = JiEC6iRurPN.BendingDetailSpacingX / 304.8;
		LogHelper.Log($"[BD-POS] baseOffsetX={JiEC6iRurPN.BendingDetailOffsetX}mm ({num12:F4}ft), spacingGap={JiEC6iRurPN.BendingDetailSpacingX}mm ({num13:F4}ft)");
		XYZ rightDirection2 = view_0.RightDirection;
		XYZ upDirection2 = view_0.UpDirection;
		Dictionary<int, XYZ> dictionary2 = new Dictionary<int, XYZ>();
		Dictionary<int, XYZ> dictionary3 = new Dictionary<int, XYZ>();
		XYZ xYZ = null;
		double num14 = double.MinValue;
		foreach (FamilyInstance item19 in list_0)
		{
			BoundingBoxXYZ boundingBoxXYZ3 = ((Element)item19).get_BoundingBox(view_0);
			if (boundingBoxXYZ3 != null)
			{
				XYZ xYZ2 = (boundingBoxXYZ3.Min + boundingBoxXYZ3.Max) / 2.0;
				double num15 = Math.Abs(rightDirection2.DotProduct(boundingBoxXYZ3.Max - boundingBoxXYZ3.Min)) / 2.0;
				XYZ xYZ3 = xYZ2 + rightDirection2 * num15;
				dictionary2[(int)item19.Id.Value] = xYZ3;
				dictionary3[(int)item19.Id.Value] = xYZ2;
				double num16 = rightDirection2.DotProduct(xYZ3 - XYZ.Zero);
				if (!(num16 <= num14))
				{
					num14 = num16;
					xYZ = xYZ3;
				}
				LogHelper.Log($"[COL-EDGE] Col {item19.Id.Value}: rightEdge U={num16 * 304.8:F0}mm, halfW={num15 * 304.8:F0}mm");
			}
		}
		if (xYZ == null)
		{
			return;
		}
		ElementId viewTemplateId = view_0.ViewTemplateId;
		bool flag2 = false;
		try
		{
			if (viewTemplateId != null && viewTemplateId != ElementId.InvalidElementId)
			{
				view_0.ViewTemplateId = ElementId.InvalidElementId;
				flag2 = true;
			}
			if (view_0.DetailLevel != ViewDetailLevel.Fine)
			{
				view_0.DetailLevel = ViewDetailLevel.Fine;
			}
			TZlC6CeterX.Regenerate();
		}
		catch
		{
		}
		List<(Element, string, double, string, int, IndependentTag, XYZ, Rebar)> list10 = new List<(Element, string, double, string, int, IndependentTag, XYZ, Rebar)>();
		bool flag3 = false;
		ViewSection viewSection = view_0 as ViewSection;
		try
		{
			if (viewSection != null)
			{
				Parameter parameter4 = ((Element)viewSection).get_Parameter(BuiltInParameter.VIEWER_BOUND_FAR_CLIPPING);
				if (parameter4 != null && parameter4.AsInteger() != 0)
				{
					flag3 = true;
					parameter4.Set(0);
					TZlC6CeterX.Regenerate();
				}
			}
		}
		catch
		{
		}
		try
		{
			for (int num17 = 0; num17 < list4.Count; num17++)
			{
				(FamilyInstance, string, double, string, string, Rebar, List<Rebar>) tuple3 = list4[num17];
				Rebar item4 = tuple3.Item6;
				string item5 = tuple3.Item4;
				string item6 = tuple3.Item2;
				int key = (int)tuple3.Item1.Id.Value;
				double num18 = ((!dictionary3.ContainsKey(key)) ? xYZ : dictionary3[key]).Z;
				try
				{
					BoundingBoxXYZ boundingBoxXYZ4 = ((Element)item4).get_BoundingBox((View)null);
					if (boundingBoxXYZ4 != null)
					{
						num18 = (boundingBoxXYZ4.Min.Z + boundingBoxXYZ4.Max.Z) / 2.0;
					}
				}
				catch
				{
				}
				double num19 = num18 - xYZ.Z;
				XYZ xYZ4 = xYZ + rightDirection2 * num12 + upDirection2 * num19;
				int num20 = (dictionary.ContainsKey(num17) ? dictionary[num17] : 0);
				LogHelper.Log($"[BD] Creating: shape={item5}, rebarNo={tuple3.Item5}, level={item6}, chain={num20}, barMidZ={num18 * 304.8:F0}mm, deltaZ={num19 * 304.8:F0}mm");
				if (AnQC6e0Xeaj != null && (MethodInfo?)OsBC699IM88 != null)
				{
					Element element2 = AnQC6e0Xeaj;
					if (!string.IsNullOrEmpty(JiEC6iRurPN.SelectedBendingDetailTypeName))
					{
						Element element3 = new FilteredElementCollector(TZlC6CeterX).OfClass(lr1C6MmefX2).FirstOrDefault((Element element_1) => element_1.Name == JiEC6iRurPN.SelectedBendingDetailTypeName);
						if (element3 != null)
						{
							element2 = element3;
						}
					}
					if (element2 != null)
					{
						bool flag4 = false;
						int[] array = new int[2] { 0, 1 };
						foreach (int num22 in array)
						{
							if (flag4)
							{
								break;
							}
							try
							{
								object[] parameters = new object[7] { TZlC6CeterX, view_0.Id, item4.Id, num22, element2, xYZ4, 0.0 };
								if (((MethodBase)OsBC699IM88).Invoke((object?)null, parameters) is Element element4)
								{
									LogHelper.Log($"[BD] ✓ Created BD id={element4.Id.Value} for level={item6}, shape={item5}");
									list10.Add((element4, item6, tuple3.Item3, item5, num20, null, xYZ4, item4));
									flag4 = true;
								}
							}
							catch (Exception ex)
							{
								LogHelper.WjZndVAcK3k($"[BD] FAILED SubKey={num22}: {ex.Message.Replace("\r\n", " ")}");
							}
						}
					}
				}
				try
				{
					IndependentTag independentTag = RQFCQEorZaw(view_0, tuple3.Item7, xYZ4);
					if (independentTag != null && list10.Count > 0)
					{
						(Element, string, double, string, int, IndependentTag, XYZ, Rebar) tuple4 = list10[list10.Count - 1];
						list10[list10.Count - 1] = (tuple4.Item1, tuple4.Item2, tuple4.Item3, tuple4.Item4, tuple4.Item5, independentTag, tuple4.Item7, tuple4.Item8);
					}
				}
				catch (Exception ex2)
				{
					LogHelper.dJPnYzDI6v1("[TAG-MAIN] Failed for shape=" + item5, ex2);
				}
			}
			TZlC6CeterX.Regenerate();
			LogHelper.Log($"[BD-ARRANGE] Arranging {list10.Count} BDs by chain (left-edge)...");
			List<IGrouping<int, (Element, string, double, string, int, IndependentTag, XYZ, Rebar)>> list11 = list10.GroupBy(((Element bd, string levelName, double elevation, string shapeName, int shapeCol, IndependentTag tag, XYZ targetOrigin, Rebar representative) b) => b.shapeCol).OrderBy((IGrouping<int, (Element bd, string levelName, double elevation, string shapeName, int shapeCol, IndependentTag tag, XYZ targetOrigin, Rebar representative)> g) => g.Key).ToList();
			Dictionary<int, double> dictionary4 = new Dictionary<int, double>();
			foreach (IGrouping<int, (Element, string, double, string, int, IndependentTag, XYZ, Rebar)> item20 in list11)
			{
				double num23 = 0.0;
				foreach (var item21 in item20)
				{
					Element item7 = item21.Item1;
					if (item7 == null || !item7.IsValidObject)
					{
						continue;
					}
					BoundingBoxXYZ boundingBoxXYZ5 = item7.get_BoundingBox(view_0);
					if (boundingBoxXYZ5 != null)
					{
						double num24 = Math.Abs(rightDirection2.DotProduct(boundingBoxXYZ5.Max - boundingBoxXYZ5.Min));
						if (num24 > num23)
						{
							num23 = num24;
						}
					}
				}
				dictionary4[item20.Key] = num23;
			}
			Dictionary<int, double> dictionary5 = new Dictionary<int, double>();
			double num25 = num12;
			double num26 = 125.0 / 762.0;
			foreach (IGrouping<int, (Element, string, double, string, int, IndependentTag, XYZ, Rebar)> item22 in list11)
			{
				double num27 = ((!dictionary4.ContainsKey(item22.Key)) ? 0.0 : dictionary4[item22.Key]);
				dictionary5[item22.Key] = num25;
				LogHelper.Log($"[BD-ARRANGE] Chain {item22.Key}: leftEdge={num25 * 304.8:F0}mm, maxW={num27 * 304.8:F0}mm");
				num25 += num27 + num26 + num13;
			}
			foreach (IGrouping<int, (Element, string, double, string, int, IndependentTag, XYZ, Rebar)> item23 in list11)
			{
				double num28 = dictionary5[item23.Key];
				List<(Element, string, double, string, int, IndependentTag, XYZ, Rebar)> list12 = item23.OrderBy(((Element bd, string levelName, double elevation, string shapeName, int shapeCol, IndependentTag tag, XYZ targetOrigin, Rebar representative) b) => b.elevation).ToList();
				for (int num29 = 0; num29 < list12.Count; num29++)
				{
					(Element, string, double, string, int, IndependentTag, XYZ, Rebar) tuple5 = list12[num29];
					var (element5, _, _, _, _, _, _, _) = tuple5;
					if (element5 == null || !element5.IsValidObject)
					{
						continue;
					}
					BoundingBoxXYZ boundingBoxXYZ6 = element5.get_BoundingBox(view_0);
					if (boundingBoxXYZ6 == null)
					{
						continue;
					}
					double num30 = Math.Min(rightDirection2.DotProduct(boundingBoxXYZ6.Min - xYZ), rightDirection2.DotProduct(boundingBoxXYZ6.Max - xYZ));
					double num31 = ((num29 % 2 != 1) ? 0.0 : num26);
					double num32 = num28 + num31 - num30;
					if (!(Math.Abs(num32) > 0.001))
					{
						continue;
					}
					XYZ translation = rightDirection2 * num32;
					ElementTransformUtils.MoveElement(TZlC6CeterX, element5.Id, translation);
					if (tuple5.Item6 != null && tuple5.Item6.IsValidObject)
					{
						try
						{
							ElementTransformUtils.MoveElement(TZlC6CeterX, tuple5.Item6.Id, translation);
						}
						catch
						{
						}
					}
					LogHelper.Log($"[BD-ARRANGE] BD id={element5.Id.Value}, chain={item23.Key}, shape={tuple5.Item4}, sole={num29 % 2 == 1}, move={num32 * 304.8:F0}mm");
				}
			}
		}
		finally
		{
			if (flag3 && viewSection != null)
			{
				try
				{
					((Element)viewSection).get_Parameter(BuiltInParameter.VIEWER_BOUND_FAR_CLIPPING)?.Set(1);
				}
				catch
				{
				}
			}
			if (flag2 && viewTemplateId != null && viewTemplateId != ElementId.InvalidElementId)
			{
				try
				{
					view_0.ViewTemplateId = viewTemplateId;
				}
				catch
				{
				}
			}
		}
	}

	private IndependentTag RQFCQEorZaw(View view_0, List<Rebar> list_0, XYZ xyz_0)
	{
		if (!string.IsNullOrEmpty(JiEC6iRurPN.SelectedMainBarTagTypeName))
		{
			if (list_0 == null || list_0.Count == 0)
			{
				return null;
			}
			FamilySymbol familySymbol = jGvCQFQva86();
			if (familySymbol != null)
			{
				List<Reference> list = new List<Reference>();
				foreach (Rebar item in list_0)
				{
					try
					{
						Reference reference = null;
						IList<Subelement> subelements = item.GetSubelements();
						if (subelements != null && subelements.Count > 0)
						{
							reference = subelements[0].GetReference();
						}
						if (reference == null)
						{
							reference = new Reference(item);
						}
						list.Add(reference);
					}
					catch
					{
					}
				}
				if (list.Count != 0)
				{
					XYZ xYZ = xyz_0 + view_0.RightDirection * (JiEC6iRurPN.MainBarTagOffsetX / 304.8) + view_0.UpDirection * (JiEC6iRurPN.MainBarTagOffsetY / 304.8);
					IndependentTag independentTag = IndependentTag.Create(TZlC6CeterX, view_0.Id, list[0], addLeader: false, TagMode.TM_ADDBY_CATEGORY, TagOrientation.Vertical, xYZ);
					try
					{
						independentTag.ChangeTypeId(familySymbol.Id);
					}
					catch
					{
					}
					try
					{
						independentTag.TagHeadPosition = xYZ;
					}
					catch
					{
					}
					if (list.Count > 1)
					{
						for (int i = 1; i < list.Count; i++)
						{
							try
							{
								independentTag.AddReferences(new List<Reference> { list[i] });
							}
							catch (Exception ex)
							{
								LogHelper.WjZndVAcK3k($"[TAG-MULTIREF] Failed adding ref #{i}: {ex.Message}");
							}
						}
						LogHelper.Log($"[TAG-MULTIREF] Created multi-ref tag id={independentTag.Id.Value} with {list.Count} references");
					}
					return independentTag;
				}
				return null;
			}
			return null;
		}
		return null;
	}

	private void gGDCQ4OwL87(ViewSection viewSection_0, List<FamilyInstance> list_0)
	{
		LogHelper.Log("[BREAK-LINE] Starting beam/slab break lines...");
		XYZ rightDirection = viewSection_0.RightDirection;
		XYZ upDirection = viewSection_0.UpDirection;
		XYZ viewDirection = viewSection_0.ViewDirection;
		List<Element> list = new FilteredElementCollector(TZlC6CeterX, viewSection_0.Id).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsNotElementType().ToList();
		LogHelper.Log($"[BREAK-LINE] Found {list.Count} beams in view (floors excluded)");
		LogHelper.Log($"[BREAK-LINE] viewRight=({rightDirection.X:F3},{rightDirection.Y:F3},{rightDirection.Z:F3})");
		LogHelper.Log($"[BREAK-LINE] viewUp=({upDirection.X:F3},{upDirection.Y:F3},{upDirection.Z:F3})");
		if (!list.Any())
		{
			return;
		}
		FamilySymbol familySymbol = null;
		if (!string.IsNullOrEmpty(JiEC6iRurPN.SelectedBreakLineFamilyName))
		{
			familySymbol = new FilteredElementCollector(TZlC6CeterX).OfClass(typeof(FamilySymbol)).Cast<FamilySymbol>().FirstOrDefault((FamilySymbol familySymbol_0) => familySymbol_0.FamilyName + ": " + familySymbol_0.Name == JiEC6iRurPN.SelectedBreakLineFamilyName || familySymbol_0.Name == JiEC6iRurPN.SelectedBreakLineFamilyName);
			if (familySymbol != null && !familySymbol.IsActive)
			{
				try
				{
					familySymbol.Activate();
					TZlC6CeterX.Regenerate();
				}
				catch
				{
				}
			}
		}
		if (familySymbol == null)
		{
			LogHelper.WjZndVAcK3k("[BREAK-LINE] No break line family selected, skipping");
		}
		else
		{
			LogHelper.Log($"[BREAK-LINE] Using family: '{familySymbol.FamilyName}: {familySymbol.Name}'");
		}
		if (familySymbol == null)
		{
			return;
		}
		XYZ zero = XYZ.Zero;
		double num = 0.0;
		int num2 = 0;
		foreach (FamilyInstance item in list_0)
		{
			BoundingBoxXYZ boundingBoxXYZ = ((Element)item).get_BoundingBox((View)viewSection_0);
			if (boundingBoxXYZ != null)
			{
				XYZ xYZ = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
				zero += xYZ;
				double num3 = Math.Abs(rightDirection.DotProduct(boundingBoxXYZ.Max - boundingBoxXYZ.Min));
				if (!(num3 / 2.0 <= num))
				{
					num = num3 / 2.0;
				}
				num2++;
			}
		}
		if (num2 == 0)
		{
			return;
		}
		zero /= (double)num2;
		double num4 = viewDirection.DotProduct(zero - viewSection_0.Origin);
		XYZ xYZ2 = zero - num4 * viewDirection;
		double num5 = rightDirection.DotProduct(xYZ2 - viewSection_0.Origin);
		LogHelper.Log($"[BREAK-LINE] colU={num5 * 304.8:F0}mm, colHalfW={num * 304.8:F0}mm");
		double num6 = 125.0 / 762.0;
		List<(double, double, bool, bool)> list2 = new List<(double, double, bool, bool)>();
		foreach (Element item2 in list)
		{
			BoundingBoxXYZ boundingBoxXYZ2 = item2.get_BoundingBox((View)viewSection_0);
			if (boundingBoxXYZ2 == null)
			{
				continue;
			}
			try
			{
				if (item2.Location is LocationCurve { Curve: Line curve })
				{
					double num7 = Math.Abs((curve.GetEndPoint(1) - curve.GetEndPoint(0)).Normalize().DotProduct(rightDirection));
					if (num7 < 0.3)
					{
						LogHelper.Log($"[BREAK-LINE] Beam {item2.Id.Value}: SKIP (perpendicular, dotRight={num7:F2})");
						continue;
					}
				}
			}
			catch
			{
			}
			double num8 = rightDirection.DotProduct(boundingBoxXYZ2.Min - viewSection_0.Origin);
			double num9 = rightDirection.DotProduct(boundingBoxXYZ2.Max - viewSection_0.Origin);
			if (!(num8 <= num9))
			{
				double num10 = num8;
				num8 = num9;
				num9 = num10;
			}
			double num11 = num5 - num;
			double num12 = num5 + num;
			if (num9 > num11 && num8 < num12)
			{
				double num13 = upDirection.DotProduct(boundingBoxXYZ2.Min - viewSection_0.Origin);
				double num14 = upDirection.DotProduct(boundingBoxXYZ2.Max - viewSection_0.Origin);
				if (!(num13 <= num14))
				{
					double num15 = num13;
					num13 = num14;
					num14 = num15;
				}
				bool flag = num8 < num11;
				bool flag2 = num9 > num12;
				list2.Add((num13, num14, flag, flag2));
				LogHelper.Log($"[BREAK-LINE] Beam {item2.Id.Value}: V=[{num13 * 304.8:F0},{num14 * 304.8:F0}]mm, left={flag}, right={flag2}");
			}
		}
		list2 = list2.OrderBy(((double minV, double maxV, bool hasLeft, bool hasRight) r) => r.minV).ToList();
		List<(double, double, bool, bool)> list3 = new List<(double, double, bool, bool)>();
		foreach (var item3 in list2)
		{
			if (list3.Count <= 0 || !(item3.Item1 <= list3.Last().Item2 + num6))
			{
				list3.Add(item3);
				continue;
			}
			(double, double, bool, bool) tuple = list3.Last();
			list3[list3.Count - 1] = (Math.Min(tuple.Item1, item3.Item1), Math.Max(tuple.Item2, item3.Item2), tuple.Item3 || item3.Item3, tuple.Item4 || item3.Item4);
		}
		LogHelper.Log($"[BREAK-LINE] {list2.Count} beam ranges -> {list3.Count} merged ranges");
		double num16 = JiEC6iRurPN.BreakLineOffset / 304.8;
		double x = num5 - num - num16;
		double x2 = num5 + num + num16;
		int num17 = 0;
		foreach (var (num18, num19, flag3, flag4) in list3)
		{
			try
			{
				if (flag3)
				{
					XYZ endpoint = yqfCQdBJfrd(viewSection_0, new XYZ(x, num19, 0.0));
					XYZ endpoint2 = yqfCQdBJfrd(viewSection_0, new XYZ(x, num18, 0.0));
					Line line = Line.CreateBound(endpoint, endpoint2);
					TZlC6CeterX.Create.NewFamilyInstance(line, familySymbol, viewSection_0);
					num17++;
				}
				if (flag4)
				{
					XYZ endpoint3 = yqfCQdBJfrd(viewSection_0, new XYZ(x2, num18, 0.0));
					XYZ endpoint4 = yqfCQdBJfrd(viewSection_0, new XYZ(x2, num19, 0.0));
					Line line2 = Line.CreateBound(endpoint3, endpoint4);
					TZlC6CeterX.Create.NewFamilyInstance(line2, familySymbol, viewSection_0);
					num17++;
				}
				LogHelper.Log($"[BREAK-LINE] Placed: V=[{num18 * 304.8:F0},{num19 * 304.8:F0}]mm, left={flag3}, right={flag4}");
			}
			catch (Exception ex)
			{
				LogHelper.dJPnYzDI6v1("[BREAK-LINE] Failed placing break lines", ex);
			}
		}
		LogHelper.Log($"[BREAK-LINE] Created {num17} break lines total ({list3.Count} levels)");
	}

	private void caMCQocRcR6(View view_0, List<Rebar> list_0)
	{
		double num = JiEC6iRurPN.RebarEndSymbolSize / 304.8;
		XYZ rightDirection = view_0.RightDirection;
		XYZ upDirection = view_0.UpDirection;
		List<(XYZ, bool)> list = new List<(XYZ, bool)>();
		LogHelper.Log($"[END-SYMBOL] === START === mainBars.Count={list_0.Count}, lineLen={JiEC6iRurPN.RebarEndSymbolSize}mm");
		foreach (Rebar item in list_0)
		{
			try
			{
				IList<Curve> list2 = null;
				try
				{
					list2 = item.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeOnlyPlanarCurves, 0);
				}
				catch (Exception ex)
				{
					LogHelper.Log($"[END-SYMBOL] Bar {item.Id.Value}: GetCenterlineCurves(0) EXCEPTION: {ex.Message}");
				}
				if (list2 == null || list2.Count == 0)
				{
					LogHelper.Log($"[END-SYMBOL] Bar {item.Id.Value}: curves0 is NULL/EMPTY — SKIPPED");
					continue;
				}
				LogHelper.Log($"[END-SYMBOL] Bar {item.Id.Value}: curves0.Count={list2.Count}");
				double num2 = double.MinValue;
				double num3 = double.MaxValue;
				XYZ xYZ = null;
				XYZ xYZ2 = null;
				foreach (Curve item2 in list2)
				{
					XYZ endPoint = item2.GetEndPoint(0);
					XYZ endPoint2 = item2.GetEndPoint(1);
					if (!(endPoint.Z <= num2))
					{
						num2 = endPoint.Z;
						xYZ = endPoint;
					}
					if (!(endPoint2.Z <= num2))
					{
						num2 = endPoint2.Z;
						xYZ = endPoint2;
					}
					if (!(endPoint.Z >= num3))
					{
						num3 = endPoint.Z;
						xYZ2 = endPoint;
					}
					if (endPoint2.Z < num3)
					{
						num3 = endPoint2.Z;
						xYZ2 = endPoint2;
					}
				}
				int count = list.Count;
				if (xYZ != null)
				{
					list.Add((xYZ, true));
				}
				if (xYZ2 != null)
				{
					list.Add((xYZ2, false));
				}
				LogHelper.Log($"[END-SYMBOL] Bar {item.Id.Value} pos0: topZ={num2 * 304.8:F0}mm, botZ={num3 * 304.8:F0}mm, added={list.Count - count}");
				int numberOfBarPositions = item.NumberOfBarPositions;
				if (numberOfBarPositions <= 1)
				{
					continue;
				}
				RebarShapeDrivenAccessor shapeDrivenAccessor = item.GetShapeDrivenAccessor();
				if (shapeDrivenAccessor == null)
				{
					continue;
				}
				Transform barPositionTransform = shapeDrivenAccessor.GetBarPositionTransform(0);
				for (int i = 1; i < numberOfBarPositions; i++)
				{
					try
					{
						XYZ xYZ3 = shapeDrivenAccessor.GetBarPositionTransform(i).Origin - barPositionTransform.Origin;
						if (xYZ != null)
						{
							list.Add((xYZ + xYZ3, true));
						}
						if (xYZ2 != null)
						{
							list.Add((xYZ2 + xYZ3, false));
						}
					}
					catch
					{
					}
				}
			}
			catch (Exception ex2)
			{
				LogHelper.Log("[END-SYMBOL] Bar EXCEPTION: " + ex2.Message);
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		List<(XYZ, bool)> list3 = new List<(XYZ, bool)>();
		foreach (var Sn4RiumVuD9 in list)
		{
			if (!list3.Any(((XYZ pt, bool isTop) u) => u.isTop == Sn4RiumVuD9.Item2 && u.pt.DistanceTo(Sn4RiumVuD9.Item1) < 0.049212598425196846))
			{
				list3.Add(Sn4RiumVuD9);
			}
		}
		LogHelper.Log($"[END-SYMBOL] Drawing {list3.Count} unique end symbols (from {list.Count} raw)");
		int num4 = 0;
		foreach (var item3 in list3)
		{
			try
			{
				Line geometryCurve = Line.CreateBound(endpoint2: item3.Item2 ? (item3.Item1 + rightDirection * num * 0.707 + upDirection * ((0.0 - num) * 0.707)) : (item3.Item1 + rightDirection * num * 0.707 + upDirection * num * 0.707), endpoint1: item3.Item1);
				TZlC6CeterX.Create.NewDetailCurve(view_0, geometryCurve);
				num4++;
			}
			catch (Exception ex3)
			{
				LogHelper.WjZndVAcK3k($"[END-SYMBOL] Failed at ({item3.Item1.X:F3},{item3.Item1.Y:F3},{item3.Item1.Z:F3}): {ex3.Message}");
			}
		}
		LogHelper.Log($"[END-SYMBOL] Created {num4} end symbols");
	}

	private void wDsCQkKdiES(IList<Curve> ilist_0, List<(XYZ, bool)> list_0)
	{
		double num = double.MinValue;
		double num2 = double.MaxValue;
		XYZ xYZ = null;
		XYZ xYZ2 = null;
		foreach (Curve item in ilist_0)
		{
			XYZ endPoint = item.GetEndPoint(0);
			XYZ endPoint2 = item.GetEndPoint(1);
			if (!(endPoint.Z <= num))
			{
				num = endPoint.Z;
				xYZ = endPoint;
			}
			if (!(endPoint2.Z <= num))
			{
				num = endPoint2.Z;
				xYZ = endPoint2;
			}
			if (!(endPoint.Z >= num2))
			{
				num2 = endPoint.Z;
				xYZ2 = endPoint;
			}
			if (endPoint2.Z < num2)
			{
				num2 = endPoint2.Z;
				xYZ2 = endPoint2;
			}
		}
		if (xYZ != null)
		{
			list_0.Add((xYZ, true));
		}
		if (xYZ2 != null)
		{
			list_0.Add((xYZ2, false));
		}
	}

	private DimensionType q6hCQAkOqZD()
	{
		string HiNRi7q8PNh = JiEC6iRurPN.SelectedDimensionTypeName ?? "";
		if (jQNC6mtpbjg == null || !(QtEC6jZDYsC == HiNRi7q8PNh))
		{
			QtEC6jZDYsC = HiNRi7q8PNh;
			if (!string.IsNullOrEmpty(HiNRi7q8PNh))
			{
				jQNC6mtpbjg = new FilteredElementCollector(TZlC6CeterX).OfClass(typeof(DimensionType)).Cast<DimensionType>().FirstOrDefault((DimensionType x) => x.Name == HiNRi7q8PNh);
			}
			if (jQNC6mtpbjg == null)
			{
				jQNC6mtpbjg = new FilteredElementCollector(TZlC6CeterX).OfClass(typeof(DimensionType)).Cast<DimensionType>().FirstOrDefault((DimensionType x) => x.StyleType == DimensionStyleType.Linear);
			}
			return (DimensionType)jQNC6mtpbjg;
		}
		return (DimensionType)jQNC6mtpbjg;
	}

	private FamilySymbol jGvCQFQva86()
	{
		string vbpRiqy70gF = JiEC6iRurPN.SelectedMainBarTagTypeName ?? "";
		if (RFgC6NpBAKV == null || !(Sf6C6caaNeW == vbpRiqy70gF))
		{
			Sf6C6caaNeW = vbpRiqy70gF;
			if (!string.IsNullOrEmpty(vbpRiqy70gF))
			{
				RFgC6NpBAKV = new FilteredElementCollector(TZlC6CeterX).OfClass(typeof(FamilySymbol)).Cast<FamilySymbol>().FirstOrDefault((FamilySymbol x) => x.Name == vbpRiqy70gF);
			}
			return (FamilySymbol)RFgC6NpBAKV;
		}
		return (FamilySymbol)RFgC6NpBAKV;
	}

	private FamilySymbol AK1CQYMJX31()
	{
		string Jo1RiaX9gSh = JiEC6iRurPN.SelectedStirrupTagTypeName ?? "";
		if (yg8C6TRJnnt == null || !(bg8C63N0YKw == Jo1RiaX9gSh))
		{
			bg8C63N0YKw = Jo1RiaX9gSh;
			if (!string.IsNullOrEmpty(Jo1RiaX9gSh))
			{
				yg8C6TRJnnt = new FilteredElementCollector(TZlC6CeterX).OfClass(typeof(FamilySymbol)).Cast<FamilySymbol>().FirstOrDefault((FamilySymbol x) => x.Name == Jo1RiaX9gSh);
			}
			return (FamilySymbol)yg8C6TRJnnt;
		}
		return (FamilySymbol)yg8C6TRJnnt;
	}

	private XYZ yqfCQdBJfrd(View view_0, XYZ xyz_0)
	{
		return view_0.Origin + xyz_0.X * view_0.RightDirection + xyz_0.Y * view_0.UpDirection + xyz_0.Z * view_0.ViewDirection;
	}

	private GraphicsStyle ehICQpBJZ54()
	{
		GraphicsStyle graphicsStyle = null;
		try
		{
			Category category = TZlC6CeterX.Settings.Categories.get_Item(BuiltInCategory.OST_InvisibleLines);
			if (category != null)
			{
				graphicsStyle = category.GetGraphicsStyle(GraphicsStyleType.Projection);
			}
		}
		catch
		{
		}
		if (graphicsStyle == null)
		{
			graphicsStyle = new FilteredElementCollector(TZlC6CeterX).OfClass(typeof(GraphicsStyle)).Cast<GraphicsStyle>().FirstOrDefault((GraphicsStyle gs) =>
			{
				if (gs.GraphicsStyleCategory == null || gs.GraphicsStyleType != GraphicsStyleType.Projection)
				{
					return false;
				}
				return gs.Name.Contains("Invisible") || gs.Name.Contains("invisible") || gs.GraphicsStyleCategory.Name.Contains("Invisible");
			});
		}
		return graphicsStyle;
	}

	private double SCxCQtvplwO(Rebar rebar_0, Element element_1, View view_0)
	{
		XYZ rightDirection = view_0.RightDirection;
		XYZ upDirection = view_0.UpDirection;
		BoundingBoxXYZ boundingBoxXYZ = element_1.get_BoundingBox(view_0);
		if (boundingBoxXYZ == null)
		{
			return 0.0;
		}
		double num = Math.Min(rightDirection.DotProduct(boundingBoxXYZ.Min), rightDirection.DotProduct(boundingBoxXYZ.Max));
		double num2 = Math.Max(rightDirection.DotProduct(boundingBoxXYZ.Min), rightDirection.DotProduct(boundingBoxXYZ.Max));
		double num3 = num2 - num;
		double result = num3 / 2.0;
		try
		{
			IList<Curve> centerlineCurves = rebar_0.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeOnlyPlanarCurves, 0);
			if (centerlineCurves == null || centerlineCurves.Count == 0)
			{
				return result;
			}
			double num4 = 0.0;
			double num5 = (num + num2) / 2.0;
			foreach (Curve item in centerlineCurves)
			{
				if (item is Line line && !(Math.Abs((line.GetEndPoint(1) - line.GetEndPoint(0)).Normalize().DotProduct(upDirection)) < 0.85))
				{
					double length = line.Length;
					if (length > num4)
					{
						num4 = length;
						XYZ source = (line.GetEndPoint(0) + line.GetEndPoint(1)) / 2.0;
						num5 = rightDirection.DotProduct(source);
					}
				}
			}
			if (!(num4 <= 0.001))
			{
				BoundingBoxXYZ boundingBoxXYZ2 = ((Element)rebar_0).get_BoundingBox((View)null);
				if (boundingBoxXYZ2 != null)
				{
					double num6 = Math.Min(rightDirection.DotProduct(boundingBoxXYZ2.Min), rightDirection.DotProduct(boundingBoxXYZ2.Max));
					double num7 = Math.Max(rightDirection.DotProduct(boundingBoxXYZ2.Min), rightDirection.DotProduct(boundingBoxXYZ2.Max)) - num6;
					if (num7 > 0.001)
					{
						double num8 = (num5 - num6) / num7;
						double num9 = num8 * num3;
						LogHelper.Log($"[BD-STEM] Rebar id={rebar_0.Id.Value}: stemRatio={num8:F2}, bdW={num3 * 304.8:F0}mm, stemOffset={num9 * 304.8:F0}mm");
						return num9;
					}
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.WjZndVAcK3k($"[BD-STEM] Failed rebar={rebar_0.Id.Value}: {ex.Message}");
		}
		return result;
	}

	private void InitializeBendingDetailReflection()
	{
		try
		{
			LogHelper.Log("[BD-INIT] Starting BD type init...");
			lr1C6MmefX2 = Ce7CQz14NF0("Autodesk.Revit.DB.Structure.RebarBendingDetailType");
			aKwC6lurw9r = Ce7CQz14NF0("Autodesk.Revit.DB.Structure.RebarBendingDetail");
			if (aKwC6lurw9r != null)
			{
				OsBC699IM88 = aKwC6lurw9r.GetMethods(BindingFlags.Static | BindingFlags.Public).FirstOrDefault((MethodInfo m) => m.Name == "Create" && m.GetParameters().Length >= 6);
			}
			if (lr1C6MmefX2 != null && (MethodInfo?)OsBC699IM88 != null)
			{
				oSDC6x4w2TM = true;
			}
			List<Element> list = new FilteredElementCollector(TZlC6CeterX).OfClass(lr1C6MmefX2).ToList();
			LogHelper.Log($"[BD-INIT] Found {list.Count} BD types in document");
			foreach (Element item in list)
			{
				LogHelper.Log($"[BD-INIT]   BD type: '{item.Name}' id={item.Id.Value}");
			}
			if (!string.IsNullOrEmpty(JiEC6iRurPN.SelectedBendingDetailTypeName))
			{
				AnQC6e0Xeaj = list.FirstOrDefault((Element element_1) => element_1.Name == JiEC6iRurPN.SelectedBendingDetailTypeName);
				LogHelper.Log("[BD-INIT] Selected type '" + JiEC6iRurPN.SelectedBendingDetailTypeName + "': " + ((AnQC6e0Xeaj == null) ? "NOT FOUND" : "FOUND"));
			}
			if (AnQC6e0Xeaj == null)
			{
				AnQC6e0Xeaj = list.FirstOrDefault();
			}
			LogHelper.Log("[BD-INIT] Final BD type: " + ((AnQC6e0Xeaj == null) ? "NULL" : AnQC6e0Xeaj.Name));
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("[BD-INIT] Exception", ex);
		}
	}

	private Type Ce7CQz14NF0(string string_3)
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
					Type type = assembly.GetType(string_3);
					if (type != null && type.FullName == string_3 && !type.FullName.Contains("Proxy") && !type.Namespace.Contains("Proxy"))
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
	private bool y5PC6VCiB3R(FamilyInstance familyInstance_0)
	{
		if (!(familyInstance_0.Symbol.FamilyName + ": " + familyInstance_0.Symbol.Name == JiEC6iRurPN.SelectedBreakLineFamilyName))
		{
			return familyInstance_0.Symbol.Name == JiEC6iRurPN.SelectedBreakLineFamilyName;
		}
		return true;
	}

	[CompilerGenerated]
	internal static (double, Reference) ptlC6nibx5E(List<(double, Reference)> list_0)
	{
		double num = 0.5 * (list_0[0].Item1 + list_0[list_0.Count - 1].Item1);
		(double, Reference) result = list_0[0];
		double num2 = Math.Abs(result.Item1 - num);
		for (int i = 1; i < list_0.Count; i++)
		{
			double num3 = Math.Abs(list_0[i].Item1 - num);
			if (!(num3 >= num2 - 1E-06))
			{
				num2 = num3;
				result = list_0[i];
			}
		}
		return result;
	}

	[CompilerGenerated]
	private bool wsMC6sg7K7Y(Element element_1)
	{
		return element_1.Name == JiEC6iRurPN.SelectedBendingDetailTypeName;
	}

	[CompilerGenerated]
	private bool vKgC6H5BBxh(FamilySymbol familySymbol_0)
	{
		if (!(familySymbol_0.FamilyName + ": " + familySymbol_0.Name == JiEC6iRurPN.SelectedBreakLineFamilyName))
		{
			return familySymbol_0.Name == JiEC6iRurPN.SelectedBreakLineFamilyName;
		}
		return true;
	}

	[CompilerGenerated]
	private bool z7oC6UUakab(Element element_1)
	{
		return element_1.Name == JiEC6iRurPN.SelectedBendingDetailTypeName;
	}

	internal static bool IaEuncwkufvr3Vh4yJkk()
	{
		return Odd1nfwk5sjcNj0UeVVy == null;
	}
}
