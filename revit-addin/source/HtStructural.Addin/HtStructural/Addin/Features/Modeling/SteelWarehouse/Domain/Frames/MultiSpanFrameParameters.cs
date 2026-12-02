using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal sealed class MultiSpanFrameParameters
{
	[CompilerGenerated]
	private readonly IReadOnlyList<double> ufuM79xPFw7;

	[CompilerGenerated]
	private readonly double h1JM7xuaM55;

	[CompilerGenerated]
	private readonly double JwjM7m1jipP;

	[CompilerGenerated]
	private readonly SectionId C72M7j9xUiE;

	[CompilerGenerated]
	private readonly SectionId iiwM7NCWHjb;

	[CompilerGenerated]
	private readonly SectionId ePbM7cPrmEg;

	public IReadOnlyList<double> SpanWidthsMm
	{
		[CompilerGenerated]
		get
		{
			return ufuM79xPFw7;
		}
	}

	public double EaveHeightMm
	{
		[CompilerGenerated]
		get
		{
			return h1JM7xuaM55;
		}
	}

	public double RoofPitchPercent
	{
		[CompilerGenerated]
		get
		{
			return JwjM7m1jipP;
		}
	}

	public SectionId ExteriorColumnSectionId
	{
		[CompilerGenerated]
		get
		{
			return C72M7j9xUiE;
		}
	}

	public SectionId InteriorColumnSectionId
	{
		[CompilerGenerated]
		get
		{
			return iiwM7NCWHjb;
		}
	}

	public SectionId RafterSectionId
	{
		[CompilerGenerated]
		get
		{
			return ePbM7cPrmEg;
		}
	}

	public MultiSpanFrameParameters(IEnumerable<double> ienumerable_0, double double_2, double double_3, SectionId sectionId_3, SectionId sectionId_4, SectionId sectionId_5)
	{
		if (ienumerable_0 != null)
		{
			List<double> list = ienumerable_0.ToList();
			if (list.Count >= 2)
			{
				for (int i = 0; i < list.Count; i++)
				{
					list[i] = PortalFrameParameters.pTaM1Kho8fF(list[i], "spanWidthsMm");
				}
				ufuM79xPFw7 = new ReadOnlyCollection<double>(list);
				h1JM7xuaM55 = PortalFrameParameters.pTaM1Kho8fF(double_2, "eaveHeightMm");
				JwjM7m1jipP = PortalFrameParameters.pTaM1Kho8fF(double_3, "roofPitchPercent");
				C72M7j9xUiE = sectionId_3;
				iiwM7NCWHjb = sectionId_4;
				ePbM7cPrmEg = sectionId_5;
				return;
			}
			throw new ArgumentException("Khung nhieu nhip phai co it nhat hai nhip.", "spanWidthsMm");
		}
		throw new ArgumentNullException("spanWidthsMm");
	}
}
