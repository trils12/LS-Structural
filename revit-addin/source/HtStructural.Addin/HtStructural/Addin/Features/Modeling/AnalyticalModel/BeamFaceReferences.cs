using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Unsorted;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class BeamFaceReferences
{
	[CompilerGenerated]
	private PlanarFace eRsnZzdOBsM;

	[CompilerGenerated]
	private PlanarFace KKHnPVICnfy;

	[CompilerGenerated]
	private PlanarFace TcNnPnE2bED;

	[CompilerGenerated]
	private PlanarFace uiInPsKJtSJ;

	[CompilerGenerated]
	private Reference DfinPHoBw5a;

	[CompilerGenerated]
	private Reference DWWnPUl5IwM;

	[CompilerGenerated]
	private Reference ebfnPLdXGj3;

	[CompilerGenerated]
	private Reference EHtnPCvPowN;

	[CompilerGenerated]
	private SimplePlane IPjnPigwFbA;

	[CompilerGenerated]
	private SimplePlane Q9QnPeDZ1vS;

	[CompilerGenerated]
	private SimplePlane GxYnPl6wyvo;

	[CompilerGenerated]
	private SimplePlane t5OnPMXpD11;

	[CompilerGenerated]
	private Element vuinP9tAYoL;

	[CompilerGenerated]
	private List<Grid> KulnPx3oVyZ = new List<Grid>();

	private Transform jgmnPm5GN7w = Transform.Identity;

	private Transform tf;

	[CompilerGenerated]
	private Line DL1nPj6y4EM;

	[CompilerGenerated]
	private XYZ lG7nPNoNAuV;

	[CompilerGenerated]
	private XYZ Oh8nPcXrREW;

	internal static object sM1SNXh4PYh0OPGM3vUL;

	public PlanarFace TopFace
	{
		[CompilerGenerated]
		get
		{
			return eRsnZzdOBsM;
		}
		[CompilerGenerated]
		set
		{
			eRsnZzdOBsM = value;
		}
	}

	public PlanarFace BotFace
	{
		[CompilerGenerated]
		get
		{
			return KKHnPVICnfy;
		}
		[CompilerGenerated]
		set
		{
			KKHnPVICnfy = value;
		}
	}

	public PlanarFace LeftFace
	{
		[CompilerGenerated]
		get
		{
			return TcNnPnE2bED;
		}
		[CompilerGenerated]
		set
		{
			TcNnPnE2bED = value;
		}
	}

	public PlanarFace RightFace
	{
		[CompilerGenerated]
		get
		{
			return uiInPsKJtSJ;
		}
		[CompilerGenerated]
		set
		{
			uiInPsKJtSJ = value;
		}
	}

	public Reference LeftReference
	{
		[CompilerGenerated]
		get
		{
			return DfinPHoBw5a;
		}
		[CompilerGenerated]
		set
		{
			DfinPHoBw5a = value;
		}
	}

	public Reference RightReference
	{
		[CompilerGenerated]
		get
		{
			return DWWnPUl5IwM;
		}
		[CompilerGenerated]
		set
		{
			DWWnPUl5IwM = value;
		}
	}

	public Reference TopReference
	{
		[CompilerGenerated]
		get
		{
			return ebfnPLdXGj3;
		}
		[CompilerGenerated]
		set
		{
			ebfnPLdXGj3 = value;
		}
	}

	public Reference BotReference
	{
		[CompilerGenerated]
		get
		{
			return EHtnPCvPowN;
		}
		[CompilerGenerated]
		set
		{
			EHtnPCvPowN = value;
		}
	}

	public SimplePlane TopPlane
	{
		[CompilerGenerated]
		get
		{
			return IPjnPigwFbA;
		}
		[CompilerGenerated]
		set
		{
			IPjnPigwFbA = value;
		}
	}

	public SimplePlane BotPlane
	{
		[CompilerGenerated]
		get
		{
			return Q9QnPeDZ1vS;
		}
		[CompilerGenerated]
		set
		{
			Q9QnPeDZ1vS = value;
		}
	}

	public SimplePlane LeftPlane
	{
		[CompilerGenerated]
		get
		{
			return GxYnPl6wyvo;
		}
		[CompilerGenerated]
		set
		{
			GxYnPl6wyvo = value;
		}
	}

	public SimplePlane RightPlane
	{
		[CompilerGenerated]
		get
		{
			return t5OnPMXpD11;
		}
		[CompilerGenerated]
		set
		{
			t5OnPMXpD11 = value;
		}
	}

	public Element Element
	{
		[CompilerGenerated]
		get
		{
			return vuinP9tAYoL;
		}
		[CompilerGenerated]
		set
		{
			vuinP9tAYoL = value;
		}
	}

	public List<Grid> ListgGrids
	{
		[CompilerGenerated]
		get
		{
			return KulnPx3oVyZ;
		}
		[CompilerGenerated]
		set
		{
			KulnPx3oVyZ = value;
		}
	}

	public Line LineBeam
	{
		[CompilerGenerated]
		get
		{
			return DL1nPj6y4EM;
		}
		[CompilerGenerated]
		set
		{
			DL1nPj6y4EM = value;
		}
	}

	public XYZ XVecInModel
	{
		[CompilerGenerated]
		get
		{
			return lG7nPNoNAuV;
		}
		[CompilerGenerated]
		set
		{
			lG7nPNoNAuV = value;
		}
	}

	private XYZ YVecInModel
	{
		[CompilerGenerated]
		get
		{
			return Oh8nPcXrREW;
		}
		[CompilerGenerated]
		set
		{
			Oh8nPcXrREW = value;
		}
	}

	public BeamFaceReferences(Element element_1)
	{
		Element = element_1;
		fsInZpjE6vC();
	}

	private void fsInZpjE6vC()
	{
		if (Element is FamilyInstance familyInstance)
		{
			jgmnPm5GN7w = familyInstance.GetTransform();
			XVecInModel = jgmnPm5GN7w.OfVector(XYZ.BasisX);
			YVecInModel = jgmnPm5GN7w.OfVector(XYZ.BasisY);
			nAsnZtrmjOr();
			tf = familyInstance.GetTransform();
			List<PlanarFace> list_ = (from x in familyInstance.QrunAwrpIby(out var _)
				where x is PlanarFace
				select x).Cast<PlanarFace>().ToList();
			TopFace = list_.myunPZmSeWs(YVecInModel, tf);
			if (TopFace != null)
			{
				TopReference = TopFace.Reference;
			}
			BotFace = list_.myunPZmSeWs(-YVecInModel, tf);
			if (BotFace != null)
			{
				BotReference = BotFace.Reference;
			}
			LeftFace = list_.myunPZmSeWs(-XVecInModel, tf);
			if (LeftFace != null)
			{
				LeftReference = LeftFace.Reference;
			}
			RightFace = list_.myunPZmSeWs(XVecInModel, tf);
			if (RightFace != null)
			{
				RightReference = RightFace.Reference;
			}
			LineBeam = (familyInstance.Location as LocationCurve)?.Curve as Line;
		}
	}

	private void nAsnZtrmjOr()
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

	internal static bool IgFNy9h4R6v23WC102H1()
	{
		return sM1SNXh4PYh0OPGM3vUL == null;
	}
}
