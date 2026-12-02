using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Models;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Wall.ShearWallDetailing;

public class ShearWallStory : ObservableObject
{
	[CompilerGenerated]
	private int TlwnOFe2OQL;

	[CompilerGenerated]
	private string NdynOYQHmBf;

	[CompilerGenerated]
	private List<ShearWallSegment> n4UnOdqUEJi = new List<ShearWallSegment>();

	[CompilerGenerated]
	private List<ShearWallTopologySegment> cEpnOp8qKfe = new List<ShearWallTopologySegment>();

	[CompilerGenerated]
	private double LFEnOtn7h6B;

	[CompilerGenerated]
	private double hBBnOz6w33x;

	[CompilerGenerated]
	private double CHwnqV8blGB;

	private RebarBarTypeItem u3pnqnpeVD1;

	private RebarBarTypeItem A3Mnqsn6jyO;

	private double hPpnqH36M5k = 100.0;

	private RebarHookTypeItem SvnnqUm6C9w;

	private RebarBarTypeItem IlKnqLNmiyf;

	private RebarBarTypeItem iqVnqCUk72s;

	private double WNknqiYiMgA = 200.0;

	private RebarHookTypeItem S1QnqeEV1GU;

	private RebarBarTypeItem aTDnqlG3BVQ;

	private double AkmnqMhn7sG = 600.0;

	private bool seYnq9OMqiI;

	private CouplingBeamDiagonalType Inmnqx9Mtdx;

	private RebarBarTypeItem xDGnqmd5tRU;

	private RebarBarTypeItem pD8nqj1XLjU;

	private double FqunqNv6pcj = 100.0;

	private RebarHookTypeItem TT7nqc8OTiM;

	private static object m5Znf4hpxhrbLQ8X0wAM;

	public int Index
	{
		[CompilerGenerated]
		get
		{
			return TlwnOFe2OQL;
		}
		[CompilerGenerated]
		set
		{
			TlwnOFe2OQL = value;
		}
	}

	public string LevelName
	{
		[CompilerGenerated]
		get
		{
			return NdynOYQHmBf;
		}
		[CompilerGenerated]
		set
		{
			NdynOYQHmBf = value;
		}
	}

	public List<ShearWallSegment> Segments
	{
		[CompilerGenerated]
		get
		{
			return n4UnOdqUEJi;
		}
		[CompilerGenerated]
		set
		{
			n4UnOdqUEJi = value;
		}
	}

	[Bindable(false)]
	internal List<ShearWallTopologySegment> CachedTopology
	{
		[CompilerGenerated]
		get
		{
			return cEpnOp8qKfe;
		}
		[CompilerGenerated]
		set
		{
			cEpnOp8qKfe = value;
		}
	}

	public double Height
	{
		[CompilerGenerated]
		get
		{
			return LFEnOtn7h6B;
		}
		[CompilerGenerated]
		set
		{
			LFEnOtn7h6B = value;
		}
	}

	public double BeamDepthTop
	{
		[CompilerGenerated]
		get
		{
			return hBBnOz6w33x;
		}
		[CompilerGenerated]
		set
		{
			hBBnOz6w33x = value;
		}
	}

	public double BeamDepthBottom
	{
		[CompilerGenerated]
		get
		{
			return CHwnqV8blGB;
		}
		[CompilerGenerated]
		set
		{
			CHwnqV8blGB = value;
		}
	}

	public double ClearHeight => Height - BeamDepthTop - BeamDepthBottom;

	public RebarBarTypeItem BdVertBar
	{
		get
		{
			return u3pnqnpeVD1;
		}
		set
		{
			u3pnqnpeVD1 = value;
			OnPropertyChanged("BdVertBar");
		}
	}

	public RebarBarTypeItem BdTieBar
	{
		get
		{
			return A3Mnqsn6jyO;
		}
		set
		{
			A3Mnqsn6jyO = value;
			OnPropertyChanged("BdTieBar");
		}
	}

	public double BdTieSpacing
	{
		get
		{
			return hPpnqH36M5k;
		}
		set
		{
			hPpnqH36M5k = value;
			OnPropertyChanged("BdTieSpacing");
		}
	}

	public RebarHookTypeItem BdTieHook
	{
		get
		{
			return SvnnqUm6C9w;
		}
		set
		{
			SvnnqUm6C9w = value;
			OnPropertyChanged("BdTieHook");
		}
	}

	public RebarBarTypeItem WebVertBar
	{
		get
		{
			return IlKnqLNmiyf;
		}
		set
		{
			IlKnqLNmiyf = value;
			OnPropertyChanged("WebVertBar");
		}
	}

	public RebarBarTypeItem WebHorizBar
	{
		get
		{
			return iqVnqCUk72s;
		}
		set
		{
			iqVnqCUk72s = value;
			OnPropertyChanged("WebHorizBar");
		}
	}

	public double WebHorizSpacing
	{
		get
		{
			return WNknqiYiMgA;
		}
		set
		{
			WNknqiYiMgA = value;
			OnPropertyChanged("WebHorizSpacing");
		}
	}

	public RebarHookTypeItem WebHorizHook
	{
		get
		{
			return S1QnqeEV1GU;
		}
		set
		{
			S1QnqeEV1GU = value;
			OnPropertyChanged("WebHorizHook");
		}
	}

	public RebarBarTypeItem WebCrossTieBar
	{
		get
		{
			return aTDnqlG3BVQ;
		}
		set
		{
			aTDnqlG3BVQ = value;
			OnPropertyChanged("WebCrossTieBar");
		}
	}

	public double WebCrossTieSpacing
	{
		get
		{
			return AkmnqMhn7sG;
		}
		set
		{
			AkmnqMhn7sG = value;
			OnPropertyChanged("WebCrossTieSpacing");
		}
	}

	public bool HasBottomCornerRebar
	{
		get
		{
			return seYnq9OMqiI;
		}
		set
		{
			seYnq9OMqiI = value;
			OnPropertyChanged("HasBottomCornerRebar");
		}
	}

	public CouplingBeamDiagonalType CouplingBeamType
	{
		get
		{
			return Inmnqx9Mtdx;
		}
		set
		{
			Inmnqx9Mtdx = value;
			OnPropertyChanged("CouplingBeamType");
		}
	}

	public RebarBarTypeItem DiagonalMainBar
	{
		get
		{
			return xDGnqmd5tRU;
		}
		set
		{
			xDGnqmd5tRU = value;
			OnPropertyChanged("DiagonalMainBar");
		}
	}

	public RebarBarTypeItem DiagonalTieBar
	{
		get
		{
			return pD8nqj1XLjU;
		}
		set
		{
			pD8nqj1XLjU = value;
			OnPropertyChanged("DiagonalTieBar");
		}
	}

	public double DiagonalTieSpacing
	{
		get
		{
			return FqunqNv6pcj;
		}
		set
		{
			FqunqNv6pcj = value;
			OnPropertyChanged("DiagonalTieSpacing");
		}
	}

	public RebarHookTypeItem DiagonalTieHook
	{
		get
		{
			return TT7nqc8OTiM;
		}
		set
		{
			TT7nqc8OTiM = value;
			OnPropertyChanged("DiagonalTieHook");
		}
	}

	public ShearWallBoundingBox rMMnOEl0pai()
	{
		if (Segments.Count != 0)
		{
			XYZ xYZ = Segments[0].StartPoint;
			XYZ xYZ2 = Segments[0].StartPoint;
			foreach (ShearWallSegment segment in Segments)
			{
				xYZ = new XYZ(Math.Min(xYZ.X, Math.Min(segment.StartPoint.X, segment.EndPoint.X)), Math.Min(xYZ.Y, Math.Min(segment.StartPoint.Y, segment.EndPoint.Y)), 0.0);
				xYZ2 = new XYZ(Math.Max(xYZ2.X, Math.Max(segment.StartPoint.X, segment.EndPoint.X)), Math.Max(xYZ2.Y, Math.Max(segment.StartPoint.Y, segment.EndPoint.Y)), 0.0);
			}
			return new ShearWallBoundingBox(xYZ, xYZ2);
		}
		return null;
	}

	public List<List<XYZ>> sI8nO4ChkTs()
	{
		List<List<XYZ>> list = new List<List<XYZ>>();
		if (Segments.Count != 0)
		{
			foreach (ShearWallSegment segment in Segments)
			{
				XYZ xYZ = (segment.EndPoint - segment.StartPoint).Normalize();
				XYZ xYZ2 = new XYZ(0.0 - xYZ.Y, xYZ.X, 0.0);
				double num = segment.Thickness / 2.0;
				List<XYZ> item = new List<XYZ>
				{
					new XYZ(segment.StartPoint.X + xYZ2.X * num, segment.StartPoint.Y + xYZ2.Y * num, 0.0),
					new XYZ(segment.EndPoint.X + xYZ2.X * num, segment.EndPoint.Y + xYZ2.Y * num, 0.0),
					new XYZ(segment.EndPoint.X - xYZ2.X * num, segment.EndPoint.Y - xYZ2.Y * num, 0.0),
					new XYZ(segment.StartPoint.X - xYZ2.X * num, segment.StartPoint.Y - xYZ2.Y * num, 0.0)
				};
				list.Add(item);
			}
			return list;
		}
		return list;
	}

	public (List<XYZ>, List<XYZ>) I7WnOomMX7f()
	{
		List<XYZ> item = new List<XYZ>();
		List<XYZ> item2 = new List<XYZ>();
		if (Segments.Count != 0)
		{
			try
			{
				List<Solid> list = new List<Solid>();
				foreach (ShearWallSegment segment in Segments)
				{
					if (segment.WallElement == null)
					{
						continue;
					}
					Options options = new Options
					{
						ComputeReferences = false,
						DetailLevel = ViewDetailLevel.Coarse
					};
					GeometryElement geometryElement = segment.WallElement.get_Geometry(options);
					if (geometryElement == null)
					{
						continue;
					}
					foreach (GeometryObject item3 in geometryElement)
					{
						Solid solid = item3 as Solid;
						if (!(solid != null) || !(solid.Volume > 0.0))
						{
							if (!(item3 is GeometryInstance geometryInstance))
							{
								continue;
							}
							foreach (GeometryObject item4 in geometryInstance.GetSymbolGeometry())
							{
								if (item4 is Solid { Volume: >0.0 } solid2)
								{
									list.Add(SolidUtils.CreateTransformed(solid2, geometryInstance.Transform));
								}
							}
						}
						else
						{
							list.Add(solid);
						}
					}
				}
				if (list.Count == 0)
				{
					return (item, item2);
				}
				Solid solid3 = list[0];
				for (int i = 1; i < list.Count; i++)
				{
					try
					{
						Solid solid4 = BooleanOperationsUtils.ExecuteBooleanOperation(solid3, list[i], BooleanOperationsType.Union);
						if (solid4 != null && solid4.Volume > 0.0)
						{
							solid3 = solid4;
						}
					}
					catch
					{
					}
				}
				double num = double.MinValue;
				Face face = null;
				foreach (Face face2 in solid3.Faces)
				{
					if (face2 is PlanarFace planarFace && Math.Abs(planarFace.FaceNormal.Z - 1.0) < 0.01)
					{
						BoundingBoxUV boundingBox = face2.GetBoundingBox();
						XYZ xYZ = face2.Evaluate((boundingBox.Min + boundingBox.Max) / 2.0);
						if (xYZ.Z > num)
						{
							num = xYZ.Z;
							face = face2;
						}
					}
				}
				if (face != null)
				{
					int num2 = 0;
					foreach (EdgeArray edgeLoop in face.EdgeLoops)
					{
						List<XYZ> list2 = new List<XYZ>();
						foreach (Edge item5 in edgeLoop)
						{
							XYZ endPoint = item5.AsCurve().GetEndPoint(0);
							list2.Add(new XYZ(endPoint.X, endPoint.Y, 0.0));
						}
						if (list2.Count >= 3)
						{
							if (num2 != 0)
							{
								item2 = list2;
							}
							else
							{
								item = list2;
							}
							num2++;
						}
					}
				}
			}
			catch
			{
			}
			return (item, item2);
		}
		return (item, item2);
	}

	public List<List<XYZ>> p9enOkjJpML()
	{
		return sI8nO4ChkTs();
	}

	public (List<XYZ>, List<XYZ>) GZOnOANgOsv()
	{
		if (Segments.Count != 0)
		{
			List<XYZ> list = new List<XYZ>();
			List<XYZ> list2 = new List<XYZ>();
			foreach (ShearWallSegment segment in Segments)
			{
				XYZ xYZ = (segment.EndPoint - segment.StartPoint).Normalize();
				XYZ xYZ2 = new XYZ(0.0 - xYZ.Y, xYZ.X, 0.0);
				double num = segment.Thickness / 2.0;
				list.Add(segment.StartPoint + xYZ2 * num);
				list.Add(segment.EndPoint + xYZ2 * num);
				list2.Add(segment.StartPoint - xYZ2 * num);
				list2.Add(segment.EndPoint - xYZ2 * num);
			}
			return (list, list2);
		}
		return (new List<XYZ>(), new List<XYZ>());
	}

	internal static bool RvlxFbhpmikTsQAMAmWH()
	{
		return m5Znf4hpxhrbLQ8X0wAM == null;
	}
}
