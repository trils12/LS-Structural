using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Unsorted;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Annotation.Dimension.Beam;

public class BeamGeometryInfo
{
	[CompilerGenerated]
	private Transform ag2n0ooOfa7;

	[CompilerGenerated]
	private XYZ P8En0ki5SmB;

	[CompilerGenerated]
	private XYZ Mdin0Ar3ReC;

	[CompilerGenerated]
	private PlanarFace iBXn0FnUwXp;

	[CompilerGenerated]
	private PlanarFace YJen0YGyJao;

	[CompilerGenerated]
	private PlanarFace oQtn0dW9CJj;

	[CompilerGenerated]
	private PlanarFace ikYn0pU96wD;

	[CompilerGenerated]
	private PlanarFace GdFn0taErib;

	[CompilerGenerated]
	private PlanarFace RAen0zY7EFv;

	private Transform tf;

	[CompilerGenerated]
	private XYZ WFvn2VKhIZP;

	[CompilerGenerated]
	private Curve Hhhn2nPdtXk;

	[CompilerGenerated]
	private double Xafn2silwl2;

	[CompilerGenerated]
	private double PtZn2HHOs0O;

	[CompilerGenerated]
	private double Enhn2U4I792;

	[CompilerGenerated]
	private double s6Xn2LTgOOH;

	[CompilerGenerated]
	private bool p60n2CO06IN;

	[CompilerGenerated]
	private PlanarFace fnOn2iTaWRH;

	[CompilerGenerated]
	private PlanarFace eWqn2evJ3sE;

	[CompilerGenerated]
	private XYZ LoMn2lGTalp;

	internal static object i8HesThFXZEioM34snrh;

	public Transform transform
	{
		[CompilerGenerated]
		get
		{
			return ag2n0ooOfa7;
		}
		[CompilerGenerated]
		set
		{
			ag2n0ooOfa7 = value;
		}
	}

	public XYZ XVecInModel
	{
		[CompilerGenerated]
		get
		{
			return P8En0ki5SmB;
		}
		[CompilerGenerated]
		set
		{
			P8En0ki5SmB = value;
		}
	}

	public XYZ YVecInModel
	{
		[CompilerGenerated]
		get
		{
			return Mdin0Ar3ReC;
		}
		[CompilerGenerated]
		set
		{
			Mdin0Ar3ReC = value;
		}
	}

	public PlanarFace TopFace
	{
		[CompilerGenerated]
		get
		{
			return iBXn0FnUwXp;
		}
		[CompilerGenerated]
		set
		{
			iBXn0FnUwXp = value;
		}
	}

	public PlanarFace BotFace
	{
		[CompilerGenerated]
		get
		{
			return YJen0YGyJao;
		}
		[CompilerGenerated]
		set
		{
			YJen0YGyJao = value;
		}
	}

	public PlanarFace LeftFace
	{
		[CompilerGenerated]
		get
		{
			return oQtn0dW9CJj;
		}
		[CompilerGenerated]
		set
		{
			oQtn0dW9CJj = value;
		}
	}

	public PlanarFace RightFace
	{
		[CompilerGenerated]
		get
		{
			return ikYn0pU96wD;
		}
		[CompilerGenerated]
		set
		{
			ikYn0pU96wD = value;
		}
	}

	public PlanarFace MaxZFace
	{
		[CompilerGenerated]
		get
		{
			return GdFn0taErib;
		}
		[CompilerGenerated]
		set
		{
			GdFn0taErib = value;
		}
	}

	public PlanarFace MinZFace
	{
		[CompilerGenerated]
		get
		{
			return RAen0zY7EFv;
		}
		[CompilerGenerated]
		set
		{
			RAen0zY7EFv = value;
		}
	}

	public XYZ LocationPoint
	{
		[CompilerGenerated]
		get
		{
			return WFvn2VKhIZP;
		}
		[CompilerGenerated]
		set
		{
			WFvn2VKhIZP = value;
		}
	}

	public Curve BeamCurve
	{
		[CompilerGenerated]
		get
		{
			return Hhhn2nPdtXk;
		}
		[CompilerGenerated]
		set
		{
			Hhhn2nPdtXk = value;
		}
	}

	public double XMin
	{
		[CompilerGenerated]
		get
		{
			return Xafn2silwl2;
		}
		[CompilerGenerated]
		set
		{
			Xafn2silwl2 = value;
		}
	}

	public double XMax
	{
		[CompilerGenerated]
		get
		{
			return PtZn2HHOs0O;
		}
		[CompilerGenerated]
		set
		{
			PtZn2HHOs0O = value;
		}
	}

	public double YMin
	{
		[CompilerGenerated]
		get
		{
			return Enhn2U4I792;
		}
		[CompilerGenerated]
		set
		{
			Enhn2U4I792 = value;
		}
	}

	public double YMax
	{
		[CompilerGenerated]
		get
		{
			return s6Xn2LTgOOH;
		}
		[CompilerGenerated]
		set
		{
			s6Xn2LTgOOH = value;
		}
	}

	public bool DamCheo
	{
		[CompilerGenerated]
		get
		{
			return p60n2CO06IN;
		}
		[CompilerGenerated]
		set
		{
			p60n2CO06IN = value;
		}
	}

	public PlanarFace Face1
	{
		[CompilerGenerated]
		get
		{
			return fnOn2iTaWRH;
		}
		[CompilerGenerated]
		set
		{
			fnOn2iTaWRH = value;
		}
	}

	public PlanarFace Face2
	{
		[CompilerGenerated]
		get
		{
			return eWqn2evJ3sE;
		}
		[CompilerGenerated]
		set
		{
			eWqn2evJ3sE = value;
		}
	}

	public XYZ BeamDirection
	{
		[CompilerGenerated]
		get
		{
			return LoMn2lGTalp;
		}
		[CompilerGenerated]
		set
		{
			LoMn2lGTalp = value;
		}
	}

	public BeamGeometryInfo(Element element_0)
	{
		DKBn0KN83Za(element_0);
	}

	public BeamGeometryInfo(Element element_0, bool bool_1, XYZ xyz_4)
	{
		BeamDirection = xyz_4;
		DamCheo = true;
		DKBn0KN83Za(element_0);
	}

	private void DKBn0KN83Za(Element element_0)
	{
		IQ6n0Ebf0JR(element_0);
	}

	private void IQ6n0Ebf0JR(Element element_0)
	{
		if (element_0 is FamilyInstance familyInstance)
		{
			if (element_0.Category != null && element_0.Category.Id.bqynAg4Pog4() == -2001320 && element_0.Location is LocationCurve locationCurve)
			{
				BeamCurve = locationCurve.Curve;
				double x = BeamCurve.GetEndPoint(0).X;
				double x2 = BeamCurve.GetEndPoint(1).X;
				if (x < x2)
				{
					XMin = x;
					XMax = x2;
				}
				else
				{
					XMin = x2;
					XMax = x;
				}
				double y = BeamCurve.GetEndPoint(0).Y;
				double y2 = BeamCurve.GetEndPoint(1).Y;
				if (!(y < y2))
				{
					YMin = y2;
					YMax = y;
				}
				else
				{
					YMin = y;
					YMax = y2;
				}
			}
			if (familyInstance.Location is LocationPoint locationPoint)
			{
				LocationPoint = locationPoint.Point;
			}
			transform = familyInstance.GetTransform();
			XVecInModel = transform.OfVector(XYZ.BasisX);
			YVecInModel = transform.OfVector(XYZ.BasisY);
			pN6n04MP2HW();
			List<PlanarFace> list = (from face in familyInstance.QrunAwrpIby(out tf)
				where face is PlanarFace
				select face).Cast<PlanarFace>().ToList();
			MaxZFace = list.OrderByDescending((PlanarFace planarFace) => planarFace.Origin.Z).FirstOrDefault();
			MinZFace = list.OrderBy((PlanarFace planarFace) => planarFace.Origin.Z).FirstOrDefault();
			TopFace = list.myunPZmSeWs(YVecInModel, tf);
			BotFace = list.myunPZmSeWs(-YVecInModel, tf);
			LeftFace = list.myunPZmSeWs(-XVecInModel, tf);
			RightFace = list.myunPZmSeWs(XVecInModel, tf);
			if (DamCheo)
			{
				Face1 = list.myunPZmSeWs(BeamDirection.CrossProduct(XYZ.BasisZ), tf);
				Face2 = list.myunPZmSeWs(-BeamDirection.CrossProduct(XYZ.BasisZ), tf);
			}
		}
		else if (element_0 is Floor element_1)
		{
			List<PlanarFace> list2 = element_1.aQKnAQeHdeF().OfType<PlanarFace>().ToList();
			MaxZFace = list2.OrderByDescending((PlanarFace planarFace) => planarFace.Origin.Z).FirstOrDefault();
			MinZFace = list2.OrderBy((PlanarFace planarFace) => planarFace.Origin.Z).FirstOrDefault();
			XVecInModel = XYZ.BasisX;
			YVecInModel = XYZ.BasisY;
			transform = Transform.Identity;
			TopFace = list2.myunPZmSeWs(YVecInModel, Transform.Identity);
			BotFace = list2.myunPZmSeWs(-YVecInModel, Transform.Identity);
			LeftFace = list2.myunPZmSeWs(-XVecInModel, Transform.Identity);
			RightFace = list2.myunPZmSeWs(XVecInModel, Transform.Identity);
		}
	}

	private void pN6n04MP2HW()
	{
		double num = XVecInModel.AngleTo(XYZ.BasisX) * 180.0 / Math.PI;
		if ((num < 0.0 || !(num <= 45.0)) && (num > 180.0 || !(num >= 135.0)))
		{
			XYZ xVecInModel = XVecInModel;
			XVecInModel = YVecInModel;
			YVecInModel = xVecInModel;
		}
		if (!(XVecInModel.X >= 0.0))
		{
			XVecInModel = -XVecInModel;
		}
		if (YVecInModel.Y < 0.0)
		{
			YVecInModel = -YVecInModel;
		}
	}

	internal static bool ybnJn6hF0ssBiU3yCyyb()
	{
		return i8HesThFXZEioM34snrh == null;
	}
}
