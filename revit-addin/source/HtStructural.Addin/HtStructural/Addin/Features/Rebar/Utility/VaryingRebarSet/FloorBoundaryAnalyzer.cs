using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Rebar.Utility.VaryingRebarSet;

internal sealed class FloorBoundaryAnalyzer
{
	internal static object JmL896Qez0bisStdSL0n;

	public VaryingRebarHostGeometry wDjesN4aADq(Floor floor_0)
	{
		if (floor_0 == null)
		{
			throw new ArgumentNullException("floor");
		}
		Options options = new Options
		{
			ComputeReferences = true,
			DetailLevel = ViewDetailLevel.Fine,
			IncludeNonVisibleObjects = false
		};
		GeometryElement geometryElement = ((Element)floor_0).get_Geometry(options);
		if (geometryElement == null)
		{
			throw new InvalidOperationException("Khong doc duoc geometry cua Floor.");
		}
		List<Solid> source = GfPesZWruHX(geometryElement);
		PlanarFace planarFace = (from f in source.SelectMany((Solid s) => s.Faces.Cast<Face>()).OfType<PlanarFace>()
			where f.FaceNormal.DotProduct(XYZ.BasisZ) > 0.98
			orderby f.Area descending
			select f).FirstOrDefault();
		PlanarFace planarFace2 = (from f in source.SelectMany((Solid s) => s.Faces.Cast<Face>()).OfType<PlanarFace>()
			where f.FaceNormal.DotProduct(-XYZ.BasisZ) > 0.98
			orderby f.Area descending
			select f).FirstOrDefault();
		if (planarFace == null || planarFace2 == null)
		{
			throw new InvalidOperationException("Prototype chi ho tro Floor ngang co top face phang.");
		}
		IList<CurveLoop> edgesAsCurveLoops = planarFace.GetEdgesAsCurveLoops();
		if (edgesAsCurveLoops.Count != 1)
		{
			throw new InvalidOperationException("Floor co lo mo; varying set hien chi ho tro mot loop ngoai.");
		}
		List<Curve> list = (edgesAsCurveLoops.OrderByDescending(QMQesJobIBM).FirstOrDefault() ?? throw new InvalidOperationException("Khong tim thay bien ngoai cua Floor.")).Select((Curve c) => c.CreateTransformed(Transform.Identity)).ToList();
		if (list.Count >= 3)
		{
			List<ConstraintFaceInfo> list2 = (from f in source.SelectMany((Solid s) => s.Faces.Cast<Face>()).Where(wR0esPlKXo7)
				where f.Reference != null
				select new ConstraintFaceInfo
				{
					Face = f,
					Transform = Transform.Identity,
					HostElementId = floor_0.Id,
					HostBoundingBox = ((Element)floor_0).get_BoundingBox((View)null),
					IsFloorFace = true,
					Source = "Floor"
				}).ToList();
			List<XYZ> list3 = jEaesDY7GQZ(list).ToList();
			if (list3.Count != 0)
			{
				XYZ planCenter = new XYZ(list3.Average((XYZ p) => p.X), list3.Average((XYZ p) => p.Y), list3.Average((XYZ p) => p.Z));
				int joinedBeamCount = uC1escDQGjE(floor_0, list2);
				if (list2.Count < 2)
				{
					throw new InvalidOperationException("Khong tim duoc du mat constraint co Reference tren Floor hoac dam bao da join.");
				}
				return new VaryingRebarHostGeometry
				{
					TopFace = planarFace,
					OuterBoundary = list,
					ConstraintFaces = list2,
					TopElevation = list3.Average((XYZ p) => p.Z),
					BottomElevation = planarFace2.Origin.Z,
					PlanCenter = planCenter,
					JoinedBeamCount = joinedBeamCount
				};
			}
			throw new InvalidOperationException("Bien Floor khong co diem hinh hoc hop le.");
		}
		throw new InvalidOperationException("Loop ngoai cua Floor khong du de tao mien rai thep.");
	}

	private static int uC1escDQGjE(Element element_0, ICollection<ConstraintFaceInfo> icollection_0)
	{
		Document document = element_0.Document;
		ICollection<ElementId> joinedElements = JoinGeometryUtils.GetJoinedElements(document, element_0);
		int num = 0;
		foreach (ElementId item in joinedElements)
		{
			Element element = document.GetElement(item);
			if (!iHXes3lT05h(element))
			{
				continue;
			}
			Options options = new Options
			{
				ComputeReferences = true,
				DetailLevel = ViewDetailLevel.Fine,
				IncludeNonVisibleObjects = false
			};
			GeometryElement geometryElement = element.get_Geometry(options);
			if (!(geometryElement == null))
			{
				int count = icollection_0.Count;
				qffesTIiK2c(geometryElement, Transform.Identity, element, icollection_0);
				if (icollection_0.Count > count)
				{
					num++;
				}
			}
		}
		return num;
	}

	private static void qffesTIiK2c(GeometryElement geometryElement_0, Transform transform_0, Element element_0, ICollection<ConstraintFaceInfo> icollection_0)
	{
		foreach (GeometryObject item in geometryElement_0)
		{
			if (!(item is Solid { Volume: >1E-09 } solid))
			{
				if (item is GeometryInstance geometryInstance)
				{
					GeometryElement symbolGeometry = geometryInstance.GetSymbolGeometry();
					if (!(symbolGeometry == null))
					{
						Transform transform_1 = transform_0.Multiply(geometryInstance.Transform);
						qffesTIiK2c(symbolGeometry, transform_1, element_0, icollection_0);
					}
				}
				continue;
			}
			foreach (Face face in solid.Faces)
			{
				if (face.Reference != null && cwmesRWfoXH(face, transform_0))
				{
					icollection_0.Add(new ConstraintFaceInfo
					{
						Face = face,
						Transform = transform_0,
						HostElementId = element_0.Id,
						HostBoundingBox = element_0.get_BoundingBox((View)null),
						IsFloorFace = false,
						Source = "JoinedBeam"
					});
				}
			}
		}
	}

	private static bool iHXes3lT05h(Element element_0)
	{
		if (element_0?.Category == null)
		{
			return false;
		}
		return element_0.Category.Id.bqynAg4Pog4() == -2001320;
	}

	private static List<Solid> GfPesZWruHX(GeometryElement geometryElement_0)
	{
		List<Solid> list = new List<Solid>();
		foreach (GeometryObject item in geometryElement_0)
		{
			if (!(item is Solid { Volume: >1E-09 } solid))
			{
				if (!(item is GeometryInstance geometryInstance))
				{
					continue;
				}
				foreach (GeometryObject item2 in geometryInstance.GetInstanceGeometry())
				{
					if (item2 is Solid { Volume: >1E-09 } solid2)
					{
						list.Add(solid2);
					}
				}
			}
			else
			{
				list.Add(solid);
			}
		}
		return list;
	}

	private static bool wR0esPlKXo7(Face face_0)
	{
		return cwmesRWfoXH(face_0, Transform.Identity);
	}

	private static bool cwmesRWfoXH(Face face_0, Transform transform_0)
	{
		try
		{
			BoundingBoxUV boundingBox = face_0.GetBoundingBox();
			UV point = new UV((boundingBox.Min.U + boundingBox.Max.U) * 0.5, (boundingBox.Min.V + boundingBox.Max.V) * 0.5);
			return Math.Abs(transform_0.OfVector(face_0.ComputeNormal(point)).DotProduct(XYZ.BasisZ)) < 0.02;
		}
		catch
		{
			return false;
		}
	}

	private static double QMQesJobIBM(IEnumerable<Curve> ienumerable_0)
	{
		List<XYZ> list = jEaesDY7GQZ(ienumerable_0).ToList();
		if (list.Count >= 3)
		{
			double num = 0.0;
			for (int i = 0; i < list.Count; i++)
			{
				XYZ xYZ = list[i];
				XYZ xYZ2 = list[(i + 1) % list.Count];
				num += xYZ.X * xYZ2.Y - xYZ2.X * xYZ.Y;
			}
			return Math.Abs(num) * 0.5;
		}
		return 0.0;
	}

	internal static IEnumerable<XYZ> jEaesDY7GQZ(IEnumerable<Curve> ienumerable_0)
	{
		foreach (Curve item in ienumerable_0)
		{
			foreach (XYZ item2 in item.Tessellate())
			{
				yield return item2;
			}
		}
	}

	internal static bool BwsGs2QlVaAKtg4fDiiH()
	{
		return JmL896Qez0bisStdSL0n == null;
	}
}
