using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Rebar.Slab.SectionDetailing;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public class SlabSectionDimensioner
{
	private readonly Document PF8iKTAmFK9;

	private readonly object lrAiK3PnwEm;

	private readonly SlabSectionAnalyzer RfoiKZ3pNk9;

	internal static object xtyiW1QLIBaVPVPnJbAB;

	public SlabSectionDimensioner(Document document_1, ViewSection viewSection_0)
	{
		PF8iKTAmFK9 = document_1;
		lrAiK3PnwEm = viewSection_0;
		RfoiKZ3pNk9 = new SlabSectionAnalyzer(document_1, viewSection_0);
	}

	public void dSJiKeZlLD9(List<SlabSectionSupport> list_0, List<SlabSectionGridRef> list_1, SlabSectionSettings slabSectionSettings_0)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return;
		}
		try
		{
			DimensionType dimensionType = ovSiKcdsFrY(slabSectionSettings_0.SelectedDimTypeName);
			if (dimensionType == null)
			{
				return;
			}
			double double_ = list_0.Min((SlabSectionSupport s) => s.BottomV) - slabSectionSettings_0.BottomDimOffsetMM / 304.8;
			List<Tuple<double, Reference>> list = new List<Tuple<double, Reference>>();
			foreach (SlabSectionSupport item in list_0)
			{
				Reference reference = EfgiK9b2PoX(item, bool_0: true);
				if (reference != null)
				{
					list.Add(Tuple.Create(item.MinU, reference));
				}
				Reference reference2 = EfgiK9b2PoX(item, bool_0: false);
				if (reference2 != null)
				{
					list.Add(Tuple.Create(item.MaxU, reference2));
				}
			}
			foreach (SlabSectionGridRef item2 in list_1)
			{
				if (item2.Reference != null)
				{
					list.Add(Tuple.Create(item2.U, item2.Reference));
				}
			}
			list = list.OrderBy((Tuple<double, Reference> item) => item.Item1).ToList();
			List<Tuple<double, Reference>> list2 = new List<Tuple<double, Reference>>();
			foreach (Tuple<double, Reference> item3 in list)
			{
				if (list2.Count == 0 || Math.Abs(item3.Item1 - list2.Last().Item1) > 125.0 / 762.0)
				{
					list2.Add(item3);
				}
			}
			ReferenceArray referenceArray = new ReferenceArray();
			foreach (Tuple<double, Reference> item4 in list2)
			{
				referenceArray.Append(item4.Item2);
			}
			if (referenceArray.Size >= 2)
			{
				XYZ endpoint = RfoiKZ3pNk9.tCRiKyttpUl(list2.First().Item1, double_);
				XYZ endpoint2 = RfoiKZ3pNk9.tCRiKyttpUl(list2.Last().Item1, double_);
				PF8iKTAmFK9.Create.NewDimension((View)lrAiK3PnwEm, Line.CreateBound(endpoint, endpoint2), referenceArray, dimensionType);
				LogHelper.Log($"[Dimensioner] Da tao chuoi Dim duoi voi {referenceArray.Size} references thuc");
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("[Dimensioner] Loi khi tao chuoi Dim duoi: " + ex.Message);
		}
	}

	public void NuViKlc8jW8(List<SlabSectionSupport> list_0, SlabSectionRebarGroups slabSectionRebarGroups_0, SlabSectionSettings slabSectionSettings_0)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return;
		}
		try
		{
			DimensionType dimensionType = ovSiKcdsFrY(slabSectionSettings_0.SelectedDimTypeName);
			if (dimensionType == null)
			{
				return;
			}
			double double_ = list_0.Max((SlabSectionSupport s) => s.TopV) + slabSectionSettings_0.TopDimOffsetMM / 304.8;
			Dictionary<SlabSectionSupport, List<Rebar>> dictionary = new Dictionary<SlabSectionSupport, List<Rebar>>();
			foreach (Rebar topHatRebar in slabSectionRebarGroups_0.TopHatRebars)
			{
				BoundingBoxXYZ boundingBoxXYZ = ((Element)topHatRebar).get_BoundingBox((View)lrAiK3PnwEm);
				if (boundingBoxXYZ == null)
				{
					continue;
				}
				double val = RfoiKZ3pNk9.oW0iKfxnDC9(boundingBoxXYZ.Min);
				double val2 = RfoiKZ3pNk9.oW0iKfxnDC9(boundingBoxXYZ.Max);
				double num = Math.Min(val, val2);
				double num2 = Math.Max(val, val2);
				double dj6RO3k3wbA = (num + num2) / 2.0;
				SlabSectionSupport slabSectionSupport2 = list_0.OrderBy((SlabSectionSupport s) => Math.Abs(s.CenterU - dj6RO3k3wbA)).FirstOrDefault();
				if (slabSectionSupport2 != null)
				{
					if (!dictionary.ContainsKey(slabSectionSupport2))
					{
						dictionary[slabSectionSupport2] = new List<Rebar>();
					}
					dictionary[slabSectionSupport2].Add(topHatRebar);
				}
			}
			foreach (KeyValuePair<SlabSectionSupport, List<Rebar>> item in dictionary)
			{
				SlabSectionSupport key = item.Key;
				List<Rebar> value = item.Value;
				List<Tuple<double, Reference>> list = new List<Tuple<double, Reference>>();
				Reference reference = EfgiK9b2PoX(key, bool_0: true);
				if (reference != null)
				{
					list.Add(Tuple.Create(key.MinU, reference));
				}
				Reference reference2 = EfgiK9b2PoX(key, bool_0: false);
				if (reference2 != null)
				{
					list.Add(Tuple.Create(key.MaxU, reference2));
				}
				foreach (Rebar item2 in value)
				{
					BoundingBoxXYZ boundingBoxXYZ2 = ((Element)item2).get_BoundingBox((View)lrAiK3PnwEm);
					if (boundingBoxXYZ2 == null)
					{
						continue;
					}
					double val3 = RfoiKZ3pNk9.oW0iKfxnDC9(boundingBoxXYZ2.Min);
					double val4 = RfoiKZ3pNk9.oW0iKfxnDC9(boundingBoxXYZ2.Max);
					double num3 = Math.Min(val3, val4);
					double num4 = Math.Max(val3, val4);
					if (key.MinU - num3 > 125.0 / 381.0)
					{
						Reference reference3 = tdciKmarTac(item2, num3);
						if (reference3 != null)
						{
							list.Add(Tuple.Create(num3, reference3));
						}
					}
					if (num4 - key.MaxU > 125.0 / 381.0)
					{
						Reference reference4 = tdciKmarTac(item2, num4);
						if (reference4 != null)
						{
							list.Add(Tuple.Create(num4, reference4));
						}
					}
				}
				list = list.OrderBy((Tuple<double, Reference> item) => item.Item1).ToList();
				List<Tuple<double, Reference>> list2 = new List<Tuple<double, Reference>>();
				foreach (Tuple<double, Reference> item3 in list)
				{
					if (list2.Count == 0 || Math.Abs(item3.Item1 - list2.Last().Item1) > 125.0 / 762.0)
					{
						list2.Add(item3);
					}
				}
				ReferenceArray referenceArray = new ReferenceArray();
				foreach (Tuple<double, Reference> item4 in list2)
				{
					referenceArray.Append(item4.Item2);
				}
				if (referenceArray.Size >= 2)
				{
					XYZ endpoint = RfoiKZ3pNk9.tCRiKyttpUl(list2.First().Item1, double_);
					XYZ endpoint2 = RfoiKZ3pNk9.tCRiKyttpUl(list2.Last().Item1, double_);
					PF8iKTAmFK9.Create.NewDimension((View)lrAiK3PnwEm, Line.CreateBound(endpoint, endpoint2), referenceArray, dimensionType);
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("[Dimensioner] Loi khi tao chuoi Dim tren: " + ex.Message);
		}
	}

	public void EfViKM0owMD(SlabSectionSettings slabSectionSettings_0)
	{
		List<SlabSectionSupport> list = RfoiKZ3pNk9.dZpiKS61gDr();
		if (list == null || list.Count == 0)
		{
			return;
		}
		try
		{
			DimensionType dimensionType = ovSiKcdsFrY(slabSectionSettings_0.SelectedDimTypeName);
			if (dimensionType == null)
			{
				return;
			}
			SlabSectionSupport slabSectionSupport2 = list[0];
			double double_ = slabSectionSupport2.MinU - 0.8 * (double)((View)lrAiK3PnwEm).Scale / 30.48;
			double topV = slabSectionSupport2.TopV;
			double num = topV - 0.39370078740157477;
			double bottomV = slabSectionSupport2.BottomV;
			FamilyInstance familyInstance = PF8iKTAmFK9.GetElement(slabSectionSupport2.ElementId) as FamilyInstance;
			Floor floor = new FilteredElementCollector(PF8iKTAmFK9, ((Element)lrAiK3PnwEm).Id).OfCategory(BuiltInCategory.OST_Floors).WhereElementIsNotElementType().Cast<Floor>()
				.FirstOrDefault();
			if (familyInstance == null || floor == null)
			{
				return;
			}
			Reference reference = lmViKNMVwvW(floor, topV);
			Reference reference2 = lmViKNMVwvW(floor, num);
			Reference reference3 = lmViKNMVwvW(familyInstance, bottomV);
			List<Tuple<double, Reference>> list2 = new List<Tuple<double, Reference>>();
			if (reference != null)
			{
				list2.Add(Tuple.Create(topV, reference));
			}
			if (reference2 != null)
			{
				list2.Add(Tuple.Create(num, reference2));
			}
			if (reference3 != null)
			{
				list2.Add(Tuple.Create(bottomV, reference3));
			}
			list2 = list2.OrderBy((Tuple<double, Reference> item) => item.Item1).ToList();
			ReferenceArray referenceArray = new ReferenceArray();
			foreach (Tuple<double, Reference> item in list2)
			{
				referenceArray.Append(item.Item2);
			}
			if (referenceArray.Size >= 2)
			{
				XYZ endpoint = RfoiKZ3pNk9.tCRiKyttpUl(double_, list2.First().Item1);
				XYZ endpoint2 = RfoiKZ3pNk9.tCRiKyttpUl(double_, list2.Last().Item1);
				PF8iKTAmFK9.Create.NewDimension((View)lrAiK3PnwEm, Line.CreateBound(endpoint, endpoint2), referenceArray, dimensionType);
				LogHelper.Log("[Dimensioner] Da tao chuoi Dim dung chieu cao san/dam");
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("[Dimensioner] Loi khi tao Dim dung: " + ex.Message);
		}
	}

	private Reference EfgiK9b2PoX(SlabSectionSupport slabSectionSupport_0, bool bool_0, List<string> list_0 = null)
	{
		if (!(PF8iKTAmFK9.GetElement(slabSectionSupport_0.ElementId) is FamilyInstance familyInstance_))
		{
			return null;
		}
		double double_ = ((!bool_0) ? slabSectionSupport_0.MaxU : slabSectionSupport_0.MinU);
		return j1xiKxcfJj5(familyInstance_, bool_0, double_, list_0);
	}

	private Reference j1xiKxcfJj5(FamilyInstance familyInstance_0, bool bool_0, double double_0, List<string> list_0 = null)
	{
		Options options = new Options();
		options.View = (View)lrAiK3PnwEm;
		options.ComputeReferences = true;
		options.IncludeNonVisibleObjects = false;
		GeometryElement geometryElement = ((Element)familyInstance_0).get_Geometry(options);
		if (!(geometryElement == null))
		{
			foreach (GeometryObject item in geometryElement)
			{
				if (!(item is Solid { Volume: >0.0 } solid))
				{
					if (!(item is GeometryInstance geometryInstance))
					{
						continue;
					}
					GeometryElement symbolGeometry = geometryInstance.GetSymbolGeometry();
					if (symbolGeometry == null)
					{
						continue;
					}
					foreach (GeometryObject item2 in symbolGeometry)
					{
						if (!(item2 is Solid { Volume: >0.0 } solid2))
						{
							continue;
						}
						foreach (Face face in solid2.Faces)
						{
							if (!(face is PlanarFace planarFace))
							{
								continue;
							}
							XYZ xYZ = geometryInstance.Transform.OfVector(planarFace.FaceNormal).Normalize();
							if (Math.Abs(xYZ.DotProduct(((View)lrAiK3PnwEm).UpDirection)) < 0.1 && Math.Abs(xYZ.DotProduct(((View)lrAiK3PnwEm).RightDirection)) > 0.9)
							{
								XYZ xyz_ = geometryInstance.Transform.OfPoint(planarFace.Origin);
								if (Math.Abs(RfoiKZ3pNk9.oW0iKfxnDC9(xyz_) - double_0) < 125.0 / 381.0 && planarFace.Reference != null)
								{
									return planarFace.Reference;
								}
							}
						}
					}
					continue;
				}
				foreach (Face face2 in solid.Faces)
				{
					if (face2 is PlanarFace { FaceNormal: var faceNormal } planarFace2 && Math.Abs(faceNormal.DotProduct(((View)lrAiK3PnwEm).UpDirection)) < 0.1 && Math.Abs(faceNormal.DotProduct(((View)lrAiK3PnwEm).RightDirection)) > 0.9 && Math.Abs(RfoiKZ3pNk9.oW0iKfxnDC9(planarFace2.Origin) - double_0) < 125.0 / 381.0 && planarFace2.Reference != null)
					{
						return planarFace2.Reference;
					}
				}
			}
			return null;
		}
		return null;
	}

	private Reference tdciKmarTac(Rebar rebar_0, double double_0, List<string> list_0 = null)
	{
		Reference reference = null;
		double double_1 = double.MaxValue;
		try
		{
			Options options = new Options
			{
				ComputeReferences = true,
				View = (View)lrAiK3PnwEm
			};
			GeometryElement geometryElement = ((Element)rebar_0).get_Geometry(options);
			if (geometryElement != null)
			{
				foreach (GeometryObject item in geometryElement)
				{
					Reference reference2 = zBZiKjXVBMq(item, double_0, ref double_1, list_0);
					if (reference2 != null)
					{
						reference = reference2;
					}
				}
			}
		}
		catch (Exception ex)
		{
			list_0?.Add("Error scanning vertical lines: " + ex.Message);
		}
		if (reference == null)
		{
			try
			{
				Options options2 = new Options
				{
					ComputeReferences = true,
					DetailLevel = ViewDetailLevel.Fine,
					IncludeNonVisibleObjects = true
				};
				GeometryElement geometryElement2 = ((Element)rebar_0).get_Geometry(options2);
				if (geometryElement2 != null)
				{
					foreach (GeometryObject item2 in geometryElement2)
					{
						if (!(item2 is Solid { Volume: >0.0 } solid))
						{
							continue;
						}
						foreach (Face face in solid.Faces)
						{
							if (face is PlanarFace planarFace && Math.Abs(planarFace.FaceNormal.DotProduct(((View)lrAiK3PnwEm).RightDirection)) > 0.7)
							{
								double num = Math.Abs(RfoiKZ3pNk9.oW0iKfxnDC9(planarFace.Origin) - double_0);
								if (num < double_1 && num < 0.49212598425196846)
								{
									double_1 = num;
									reference = planarFace.Reference;
								}
							}
						}
					}
				}
			}
			catch (Exception ex2)
			{
				list_0?.Add("Error scanning fine geometry end caps: " + ex2.Message);
			}
		}
		return reference;
	}

	private Reference zBZiKjXVBMq(GeometryObject geometryObject_0, double double_0, ref double double_1, List<string> list_0)
	{
		Reference result = null;
		if (!(geometryObject_0 is Line line))
		{
			if (geometryObject_0 is GeometryInstance geometryInstance)
			{
				foreach (GeometryObject item in geometryInstance.GetInstanceGeometry())
				{
					Reference reference = zBZiKjXVBMq(item, double_0, ref double_1, list_0);
					if (reference != null)
					{
						result = reference;
					}
				}
			}
		}
		else
		{
			XYZ xYZ = line.Direction.Normalize();
			if (!(Math.Abs(xYZ.DotProduct(((View)lrAiK3PnwEm).UpDirection)) <= 0.8) || Math.Abs(xYZ.DotProduct(XYZ.BasisZ)) > 0.8)
			{
				Reference reference2 = line.Reference;
				if (reference2 != null)
				{
					double num = Math.Abs(RfoiKZ3pNk9.oW0iKfxnDC9(line.Evaluate(0.5, normalized: true)) - double_0);
					if (num < double_1 && num < 0.49212598425196846)
					{
						double_1 = num;
						result = reference2;
					}
				}
			}
		}
		return result;
	}

	private Reference lmViKNMVwvW(Element element_0, double double_0)
	{
		Options options = new Options();
		options.View = (View)lrAiK3PnwEm;
		options.ComputeReferences = true;
		GeometryElement geometryElement = element_0.get_Geometry(options);
		if (!(geometryElement == null))
		{
			foreach (GeometryObject item in geometryElement)
			{
				if (!(item is Solid { Volume: >0.0 } solid))
				{
					if (!(item is GeometryInstance geometryInstance))
					{
						continue;
					}
					foreach (GeometryObject item2 in geometryInstance.GetSymbolGeometry())
					{
						if (!(item2 is Solid { Volume: >0.0 } solid2))
						{
							continue;
						}
						foreach (Face face in solid2.Faces)
						{
							if (face is PlanarFace planarFace && Math.Abs(geometryInstance.Transform.OfVector(planarFace.FaceNormal).Normalize().DotProduct(((View)lrAiK3PnwEm).UpDirection)) > 0.9)
							{
								XYZ xyz_ = geometryInstance.Transform.OfPoint(planarFace.Origin);
								if (!(Math.Abs(RfoiKZ3pNk9.EXCiKIXlZcw(xyz_) - double_0) >= 125.0 / 381.0))
								{
									return planarFace.Reference;
								}
							}
						}
					}
					continue;
				}
				foreach (Face face2 in solid.Faces)
				{
					if (face2 is PlanarFace planarFace2 && Math.Abs(planarFace2.FaceNormal.DotProduct(((View)lrAiK3PnwEm).UpDirection)) > 0.9 && !(Math.Abs(RfoiKZ3pNk9.EXCiKIXlZcw(planarFace2.Origin) - double_0) >= 125.0 / 381.0))
					{
						return planarFace2.Reference;
					}
				}
			}
			return null;
		}
		return null;
	}

	private DimensionType ovSiKcdsFrY(string string_0)
	{
		return new FilteredElementCollector(PF8iKTAmFK9).OfClass(typeof(DimensionType)).Cast<DimensionType>().FirstOrDefault((DimensionType x) => x.Name == string_0);
	}

	internal static bool G8QtEtQLy3vXWJ2b7Y3J()
	{
		return xtyiW1QLIBaVPVPnJbAB == null;
	}
}
