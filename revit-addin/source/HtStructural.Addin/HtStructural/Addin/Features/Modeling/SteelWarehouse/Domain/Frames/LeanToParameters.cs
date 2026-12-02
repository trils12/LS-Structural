using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames.Topology;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal sealed class LeanToParameters
{
	[CompilerGenerated]
	private readonly LeanToSide y7gM7ZxndrO;

	[CompilerGenerated]
	private readonly double gUQM7PLBInE;

	[CompilerGenerated]
	private readonly double EgSM7RaZrwQ;

	[CompilerGenerated]
	private readonly SectionId nCxM7JUeSXC;

	[CompilerGenerated]
	private readonly SectionId n3hM7DorhpU;

	internal static object iWbiDyQgrJWukl5qW5kG;

	public LeanToSide Side
	{
		[CompilerGenerated]
		get
		{
			return y7gM7ZxndrO;
		}
	}

	public double ProjectionMm
	{
		[CompilerGenerated]
		get
		{
			return gUQM7PLBInE;
		}
	}

	public double OuterEaveHeightMm
	{
		[CompilerGenerated]
		get
		{
			return EgSM7RaZrwQ;
		}
	}

	public SectionId ColumnSectionId
	{
		[CompilerGenerated]
		get
		{
			return nCxM7JUeSXC;
		}
	}

	public SectionId RafterSectionId
	{
		[CompilerGenerated]
		get
		{
			return n3hM7DorhpU;
		}
	}

	public LeanToParameters(LeanToSide leanToSide_1, double double_2, double double_3, SectionId sectionId_2, SectionId sectionId_3)
	{
		y7gM7ZxndrO = leanToSide_1;
		gUQM7PLBInE = PortalFrameParameters.pTaM1Kho8fF(double_2, "projectionMm");
		EgSM7RaZrwQ = PortalFrameParameters.pTaM1Kho8fF(double_3, "outerEaveHeightMm");
		nCxM7JUeSXC = sectionId_2;
		n3hM7DorhpU = sectionId_3;
	}

	internal static bool OLk3FlQgXcy5WYm8sK66()
	{
		return iWbiDyQgrJWukl5qW5kG == null;
	}
}
