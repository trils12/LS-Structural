using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Rebar.Beam.DamCong;

using Parameter = Autodesk.Revit.DB.Parameter;

[Regeneration(RegenerationOption.Manual)]
[Transaction(TransactionMode.Manual)]
public class CurvedBeamDetailingCommand : IExternalCommand
{
	private class IdKmt9ZFJ5SCHa7wr4PH : ISelectionFilter
	{
		internal static object DJR1HpXETLAaFqRZjTZe;

		public bool AllowElement(Element element_0)
		{
			if (element_0 != null)
			{
				if (element_0.Category != null)
				{
					return element_0.Category.Id.bqynAg4Pog4() == -2001320;
				}
				return false;
			}
			return false;
		}

		public bool AllowReference(Reference reference_0, XYZ xyz_0)
		{
			return false;
		}

		internal static bool Gg98CfXE38MgsUlYkWAm()
		{
			return DJR1HpXETLAaFqRZjTZe == null;
		}
	}

	private static object I9cBeOwZAlblFscbE33x;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
		Document JJyZFb9E7Zy = activeUIDocument.Document;
		try
		{
			SelectionPromptBanner.Show("VE THEP DAM CONG / THANG", "Chon cac doan dam lien tiep, sau do nhan Finish", "Nhan ESC de thoat");
			List<Element> list = null;
			List<Curve> list_ = null;
			try
			{
				IdKmt9ZFJ5SCHa7wr4PH selectionFilter = new IdKmt9ZFJ5SCHa7wr4PH();
				IList<Reference> list2 = activeUIDocument.Selection.PickObjects(ObjectType.Element, selectionFilter, "Chon cac doan dam lien tiep cua dam chu U/dam cong, sau do nhan Finish");
				if (list2 != null && list2.Count > 0)
				{
					list = FpaUZeBfeeq((from r in list2
						select JJyZFb9E7Zy.GetElement(r) into e
						where e != null
						select e).ToList(), out list_, JJyZFb9E7Zy);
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
			if (list == null || list.Count == 0)
			{
				return Result.Cancelled;
			}
			CurvedBeamModel curvedBeamModel = PmHUZiKsicL(JJyZFb9E7Zy, list, list_);
			if (curvedBeamModel != null)
			{
				if (new TaskDialog("LSTool-Rebar")
				{
					Title = "TUY CHON GIOI HAN BE RONG DAM",
					MainInstruction = "Ban co muon chon thu cong 2 canh bien doc de gioi han be rong dam?",
					MainContent = "Nhan 'Yes' de chon thu cong tung canh, hoac 'No' de chuong trinh tu dong nhan dien.",
					CommonButtons = (TaskDialogCommonButtons.Yes | TaskDialogCommonButtons.No),
					DefaultButton = TaskDialogResult.No
				}.Show() == TaskDialogResult.Yes)
				{
					try
					{
						SelectionPromptBanner.Show("TUY CHON GIOI HAN BE RONG DAM", "Hay chon canh bien doc thu nhat cua dam tren model (Pick Edge)", "Nhan ESC de thoat");
						Reference reference = activeUIDocument.Selection.PickObject(ObjectType.Edge, "Chon canh bien doc thu nhat cua dam");
						SelectionPromptBanner.Show("TUY CHON GIOI HAN BE RONG DAM", "Hay chon canh bien doc thu hai cua dam tren model (Pick Edge)", "Nhan ESC de thoat");
						Reference reference2 = activeUIDocument.Selection.PickObject(ObjectType.Edge, "Chon canh bien doc thu hai cua dam");
						if (reference != null && reference2 != null)
						{
							curvedBeamModel.UseCustomEdges = true;
							curvedBeamModel.CustomEdgeRef1 = reference;
							curvedBeamModel.CustomEdgeRef2 = reference2;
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
				CurvedBeamDetailingViewModel curvedBeamDetailingViewModel = new CurvedBeamDetailingViewModel(JJyZFb9E7Zy, curvedBeamModel);
				new CurvedBeamDetailingWindow(curvedBeamDetailingViewModel).ShowDialog();
				if (curvedBeamDetailingViewModel.ShouldCreateRebar)
				{
					using Transaction transaction = new Transaction(JJyZFb9E7Zy, "Ve cot thep dam cong");
					transaction.Start();
					try
					{
						new CurvedBeamRebarCreator(JJyZFb9E7Zy).eiuexzyRvMN(curvedBeamModel);
						transaction.Commit();
					}
					catch (Exception ex3)
					{
						transaction.RollBack();
						TaskDialog.Show("HT-Rebar Error", "Loi trong qua trinh ve thep: " + ex3.Message);
						return Result.Failed;
					}
				}
				return Result.Succeeded;
			}
			TaskDialog.Show("LSTool-Rebar", "Khong the phan tich hinh hoc dam.");
			return Result.Failed;
		}
		catch (Exception ex4)
		{
			string_0 = ex4.Message;
			return Result.Failed;
		}
		finally
		{
			SelectionPromptBanner.kgo9bEPQU1();
		}
	}

	private CurvedBeamModel PmHUZiKsicL(Document document_0, List<Element> list_0, List<Curve> list_1)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return null;
		}
		Element element = list_0.OrderByDescending((Element b) => (b.Location is LocationCurve locationCurve) ? locationCurve.Curve.Length : 0.0).FirstOrDefault() ?? list_0[0];
		CurvedBeamModel curvedBeamModel = new CurvedBeamModel
		{
			BeamElement = element,
			BeamElements = list_0,
			OrientedCurves = list_1
		};
		double width = 300.0;
		double height = 600.0;
		if (element is FamilyInstance { Symbol: not null } familyInstance)
		{
			width = (familyInstance.Symbol.LookupParameter("c")?.AsDouble() ?? familyInstance.Symbol.LookupParameter("b")?.AsDouble() ?? 1.0) * 304.8;
			height = (familyInstance.Symbol.LookupParameter("h")?.AsDouble() ?? 2.0) * 304.8;
		}
		curvedBeamModel.Width = width;
		curvedBeamModel.Height = height;
		Parameter parameter = element.get_Parameter(BuiltInParameter.DOOR_NUMBER);
		object obj;
		if (parameter != null)
		{
			obj = parameter.AsString();
			if (obj != null)
			{
				goto IL_0097;
			}
		}
		else
		{
			obj = null;
		}
		Parameter parameter2 = element.get_Parameter(BuiltInParameter.DOOR_NUMBER);
		if (parameter2 != null)
		{
			obj = parameter2.AsString();
			if (obj != null)
			{
				goto IL_0097;
			}
		}
		else
		{
			obj = null;
		}
		obj = element.Name;
		goto IL_0097;
		IL_0097:
		curvedBeamModel.BeamMark = (string)obj;
		curvedBeamModel.Partition = curvedBeamModel.BeamMark;
		ElementId elementId = element.get_Parameter(BuiltInParameter.INSTANCE_REFERENCE_LEVEL_PARAM)?.AsElementId();
		if (elementId != null && elementId != ElementId.InvalidElementId)
		{
			curvedBeamModel.Level = document_0.GetElement(elementId) as Level;
		}
		curvedBeamModel.Length = list_1.Sum((Curve c) => c.Length) * 304.8;
		Arc arc = list_1.OfType<Arc>().FirstOrDefault();
		if (!(arc != null))
		{
			curvedBeamModel.Radius = 0.0;
		}
		else
		{
			curvedBeamModel.Radius = arc.Radius * 304.8;
		}
		return curvedBeamModel;
	}

	private static List<Element> FpaUZeBfeeq(List<Element> list_0, out List<Curve> list_1, object object_1)
	{
		list_1 = new List<Curve>();
		if (list_0.Count != 0)
		{
			if (list_0.Count != 1)
			{
				double num = 0.49212598425196846;
				List<Element> list = new List<Element>();
				List<Curve> list2 = new List<Curve>();
				foreach (Element item2 in list_0)
				{
					if (item2.Location is LocationCurve locationCurve && locationCurve.Curve != null)
					{
						list.Add(item2);
						list2.Add(locationCurve.Curve);
					}
				}
				if (list.Count != 0)
				{
					int index = 0;
					bool flag = true;
					for (int i = 0; i < list.Count; i++)
					{
						XYZ endPoint = list2[i].GetEndPoint(0);
						XYZ endPoint2 = list2[i].GetEndPoint(1);
						bool flag2 = false;
						bool flag3 = false;
						for (int j = 0; j < list.Count; j++)
						{
							if (i != j)
							{
								XYZ endPoint3 = list2[j].GetEndPoint(0);
								XYZ endPoint4 = list2[j].GetEndPoint(1);
								if (!(endPoint.DistanceTo(endPoint3) >= num) || endPoint.DistanceTo(endPoint4) < num)
								{
									flag2 = true;
								}
								if (!(endPoint2.DistanceTo(endPoint3) >= num) || endPoint2.DistanceTo(endPoint4) < num)
								{
									flag3 = true;
								}
							}
						}
						if (!flag2 || !flag3)
						{
							index = i;
							flag = !flag2;
							break;
						}
					}
					List<Element> list3 = new List<Element>();
					List<Element> list4 = new List<Element>(list);
					List<Curve> list5 = new List<Curve>(list2);
					Element item = list[index];
					Curve curve = list2[index];
					list3.Add(item);
					int index2 = list4.IndexOf(item);
					list4.RemoveAt(index2);
					list5.RemoveAt(index2);
					if (!flag)
					{
						list_1.Add(curve.CreateReversed());
					}
					else
					{
						list_1.Add(curve.Clone());
					}
					XYZ xYZ = ((!flag) ? curve.GetEndPoint(0) : curve.GetEndPoint(1));
					while (list4.Count > 0)
					{
						Element element = null;
						Curve curve2 = null;
						bool flag4 = false;
						double num2 = double.MaxValue;
						int index3 = -1;
						for (int k = 0; k < list4.Count; k++)
						{
							Curve curve3 = list5[k];
							XYZ endPoint5 = curve3.GetEndPoint(0);
							XYZ endPoint6 = curve3.GetEndPoint(1);
							double num3 = xYZ.DistanceTo(endPoint5);
							double num4 = xYZ.DistanceTo(endPoint6);
							if (num3 >= num2 || !(num3 < num))
							{
								if (!(num4 >= num2) && num4 < num)
								{
									num2 = num4;
									element = list4[k];
									curve2 = curve3;
									flag4 = true;
									index3 = k;
								}
							}
							else
							{
								num2 = num3;
								element = list4[k];
								curve2 = curve3;
								flag4 = false;
								index3 = k;
							}
						}
						if (element == null)
						{
							for (int l = 0; l < list4.Count; l++)
							{
								list3.Add(list4[l]);
								list_1.Add(list5[l].Clone());
							}
							break;
						}
						list3.Add(element);
						list4.RemoveAt(index3);
						list5.RemoveAt(index3);
						if (!flag4)
						{
							list_1.Add(curve2.Clone());
							xYZ = curve2.GetEndPoint(1);
						}
						else
						{
							list_1.Add(curve2.CreateReversed());
							xYZ = curve2.GetEndPoint(0);
						}
					}
					return list3;
				}
				return list_0;
			}
			if (list_0[0].Location is LocationCurve locationCurve2 && locationCurve2.Curve != null)
			{
				list_1.Add(locationCurve2.Curve);
			}
			return list_0;
		}
		return list_0;
	}

	internal static bool OG8cIowZF8GH7UXLgp60()
	{
		return I9cBeOwZAlblFscbE33x == null;
	}
}
