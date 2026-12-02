using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Foundation.Detail.ViewSectionMong;

public class FoundationSectionItem : ObservableObject
{
	[CompilerGenerated]
	private readonly Element onNices9Hl9;

	[CompilerGenerated]
	private readonly string WlbiclaHmqX;

	[CompilerGenerated]
	private readonly string IHBicMCJ2b1;

	[CompilerGenerated]
	private double JhBic9Sjgu2;

	[CompilerGenerated]
	private double KdUicxYR1PO;

	[CompilerGenerated]
	private double sT6icmSVS9h;

	[CompilerGenerated]
	private double wspicjf0TFP;

	[CompilerGenerated]
	private double Ar8icN0nnHk;

	[CompilerGenerated]
	private double I62iccqbGKR;

	[CompilerGenerated]
	private List<FoundationEdgeItem> pcyicTyIrUb = new List<FoundationEdgeItem>();

	[CompilerGenerated]
	private List<FoundationEdgeItem> ScPic3D8Ff4 = new List<FoundationEdgeItem>();

	private bool oFhicZls9CU;

	private FoundationEdgeItem WVZicPixE6y;

	private FoundationEdgeItem d9oicRSkaSh;

	internal static object be3n6QQVDjuAWXhhl0LX;

	public Element Foundation
	{
		[CompilerGenerated]
		get
		{
			return onNices9Hl9;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return WlbiclaHmqX;
		}
	}

	public string LevelName
	{
		[CompilerGenerated]
		get
		{
			return IHBicMCJ2b1;
		}
	}

	public double MinX
	{
		[CompilerGenerated]
		get
		{
			return JhBic9Sjgu2;
		}
		[CompilerGenerated]
		private set
		{
			JhBic9Sjgu2 = value;
		}
	}

	public double MinY
	{
		[CompilerGenerated]
		get
		{
			return KdUicxYR1PO;
		}
		[CompilerGenerated]
		private set
		{
			KdUicxYR1PO = value;
		}
	}

	public double MaxX
	{
		[CompilerGenerated]
		get
		{
			return sT6icmSVS9h;
		}
		[CompilerGenerated]
		private set
		{
			sT6icmSVS9h = value;
		}
	}

	public double MaxY
	{
		[CompilerGenerated]
		get
		{
			return wspicjf0TFP;
		}
		[CompilerGenerated]
		private set
		{
			wspicjf0TFP = value;
		}
	}

	public double CenterX
	{
		[CompilerGenerated]
		get
		{
			return Ar8icN0nnHk;
		}
		[CompilerGenerated]
		private set
		{
			Ar8icN0nnHk = value;
		}
	}

	public double CenterY
	{
		[CompilerGenerated]
		get
		{
			return I62iccqbGKR;
		}
		[CompilerGenerated]
		private set
		{
			I62iccqbGKR = value;
		}
	}

	public List<FoundationEdgeItem> Edges
	{
		[CompilerGenerated]
		get
		{
			return pcyicTyIrUb;
		}
		[CompilerGenerated]
		private set
		{
			pcyicTyIrUb = value;
		}
	}

	public List<FoundationEdgeItem> ColumnEdges
	{
		[CompilerGenerated]
		get
		{
			return ScPic3D8Ff4;
		}
		[CompilerGenerated]
		private set
		{
			ScPic3D8Ff4 = value;
		}
	}

	public bool IsCreateTwoSections
	{
		get
		{
			return oFhicZls9CU;
		}
		set
		{
			oFhicZls9CU = value;
			if (!value && d9oicRSkaSh != null)
			{
				d9oicRSkaSh.IsSelected = false;
				d9oicRSkaSh = null;
			}
			OnPropertyChanged("IsCreateTwoSections");
		}
	}

	public FoundationEdgeItem SelectedEdge
	{
		get
		{
			return WVZicPixE6y;
		}
		set
		{
			if (WVZicPixE6y != null)
			{
				WVZicPixE6y.IsSelected = false;
			}
			WVZicPixE6y = value;
			if (WVZicPixE6y != null)
			{
				WVZicPixE6y.IsSelected = true;
			}
			OnPropertyChanged("SelectedEdge");
		}
	}

	public FoundationEdgeItem SelectedEdge2
	{
		get
		{
			return d9oicRSkaSh;
		}
		set
		{
			if (d9oicRSkaSh != null)
			{
				d9oicRSkaSh.IsSelected = false;
			}
			d9oicRSkaSh = value;
			if (d9oicRSkaSh != null)
			{
				d9oicRSkaSh.IsSelected = true;
			}
			OnPropertyChanged("SelectedEdge2");
		}
	}

	public FoundationSectionItem(Element element_1, string string_1, Document document_0)
	{
		onNices9Hl9 = element_1;
		WlbiclaHmqX = string_1;
		ElementId levelId = element_1.LevelId;
		if (levelId != ElementId.InvalidElementId && document_0.GetElement(levelId) is Level level)
		{
			IHBicMCJ2b1 = level.Name;
		}
		else
		{
			IHBicMCJ2b1 = "MÓNG";
		}
		rbSicCqelaH();
		hxHicihvZ89(document_0);
	}

	private void rbSicCqelaH()
	{
		Options options = new Options
		{
			ComputeReferences = false,
			DetailLevel = ViewDetailLevel.Fine
		};
		GeometryElement geometryElement = Foundation.get_Geometry(options);
		if (geometryElement == null)
		{
			return;
		}
		Solid solid = null;
		foreach (GeometryObject item in geometryElement)
		{
			if (!(item is Solid solid2) || solid2.Faces.Size <= 0 || !(solid2.Volume > 1E-06))
			{
				if (!(item is GeometryInstance geometryInstance))
				{
					continue;
				}
				foreach (GeometryObject item2 in geometryInstance.GetInstanceGeometry())
				{
					if (item2 is Solid solid3 && solid3.Faces.Size > 0 && !(solid3.Volume <= 1E-06))
					{
						solid = solid3;
						break;
					}
				}
				continue;
			}
			solid = solid2;
			break;
		}
		if (solid == null)
		{
			return;
		}
		PlanarFace planarFace = null;
		foreach (Face face in solid.Faces)
		{
			if (face is PlanarFace planarFace2 && planarFace2.FaceNormal.IsAlmostEqualTo(XYZ.BasisZ) && (planarFace == null || planarFace2.Origin.Z > planarFace.Origin.Z))
			{
				planarFace = planarFace2;
			}
		}
		if (planarFace == null)
		{
			return;
		}
		MinX = double.MaxValue;
		MinY = double.MaxValue;
		MaxX = double.MinValue;
		MaxY = double.MinValue;
		foreach (EdgeArray edgeLoop in planarFace.EdgeLoops)
		{
			foreach (Edge item3 in edgeLoop)
			{
				if (item3.AsCurve() is Line line)
				{
					XYZ endPoint = line.GetEndPoint(0);
					XYZ endPoint2 = line.GetEndPoint(1);
					MinX = Math.Min(MinX, Math.Min(endPoint.X, endPoint2.X));
					MinY = Math.Min(MinY, Math.Min(endPoint.Y, endPoint2.Y));
					MaxX = Math.Max(MaxX, Math.Max(endPoint.X, endPoint2.X));
					MaxY = Math.Max(MaxY, Math.Max(endPoint.Y, endPoint2.Y));
					Edges.Add(new FoundationEdgeItem(endPoint, endPoint2));
				}
			}
		}
		CenterX = (MinX + MaxX) / 2.0;
		CenterY = (MinY + MaxY) / 2.0;
	}

	private void hxHicihvZ89(Document document_0)
	{
		BoundingBoxXYZ boundingBoxXYZ = Foundation.get_BoundingBox((View)null);
		if (boundingBoxXYZ == null)
		{
			return;
		}
		BoundingBoxIntersectsFilter filter = new BoundingBoxIntersectsFilter(new Outline(boundingBoxXYZ.Min, boundingBoxXYZ.Max));
		foreach (Element item in new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_StructuralColumns).WhereElementIsNotElementType().WherePasses(filter)
			.ToList())
		{
			Options options = new Options
			{
				ComputeReferences = false,
				DetailLevel = ViewDetailLevel.Fine
			};
			GeometryElement geometryElement = item.get_Geometry(options);
			if (geometryElement == null)
			{
				continue;
			}
			Solid solid = null;
			foreach (GeometryObject item2 in geometryElement)
			{
				if (!(item2 is Solid solid2) || solid2.Faces.Size <= 0 || !(solid2.Volume > 1E-06))
				{
					if (!(item2 is GeometryInstance geometryInstance))
					{
						continue;
					}
					foreach (GeometryObject item3 in geometryInstance.GetInstanceGeometry())
					{
						if (item3 is Solid solid3 && solid3.Faces.Size > 0 && !(solid3.Volume <= 1E-06))
						{
							solid = solid3;
							break;
						}
					}
					continue;
				}
				solid = solid2;
				break;
			}
			if (solid == null)
			{
				continue;
			}
			PlanarFace planarFace = null;
			foreach (Face face in solid.Faces)
			{
				if (face is PlanarFace planarFace2 && planarFace2.FaceNormal.IsAlmostEqualTo(-XYZ.BasisZ) && (planarFace == null || planarFace2.Origin.Z < planarFace.Origin.Z))
				{
					planarFace = planarFace2;
				}
			}
			if (!(planarFace != null))
			{
				continue;
			}
			foreach (EdgeArray edgeLoop in planarFace.EdgeLoops)
			{
				foreach (Edge item4 in edgeLoop)
				{
					if (item4.AsCurve() is Line line)
					{
						XYZ endPoint = line.GetEndPoint(0);
						XYZ endPoint2 = line.GetEndPoint(1);
						ColumnEdges.Add(new FoundationEdgeItem(endPoint, endPoint2));
					}
				}
			}
		}
	}

	internal static bool ReZL2qQVbh6gbkZ5I6jC()
	{
		return be3n6QQVDjuAWXhhl0LX == null;
	}
}
