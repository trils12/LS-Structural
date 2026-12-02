using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Annotation.Dimension.Beam.Longitudinal;

public class BeamGroupItem : ObservableObject
{
	[CompilerGenerated]
	private List<ElementId> uduU8j9S18o = new List<ElementId>();

	[CompilerGenerated]
	private Action SclU8NttuZU;

	private string lu6U8cqdUm8;

	[CompilerGenerated]
	private string MRsU8TA02K6;

	[CompilerGenerated]
	private bool DacU83ou7Qh;

	[CompilerGenerated]
	private string w9hU8ZNang2;

	[CompilerGenerated]
	private BeamDirection oSdU8PiBK9l;

	[CompilerGenerated]
	private string ecKU8RQbUYV;

	[CompilerGenerated]
	private int llGU8J9vPnQ;

	private string Vv6U8DRtSUx;

	private double Y3OU8bxklko;

	private bool AUjU8vhw4UX;

	private bool QwoU8BwUZKt;

	internal static object WfDEjDwhisSFbED6C48G;

	public List<ElementId> BeamIds
	{
		[CompilerGenerated]
		get
		{
			return uduU8j9S18o;
		}
		[CompilerGenerated]
		set
		{
			uduU8j9S18o = value;
		}
	}

	public Action OnCheckStateChanged
	{
		[CompilerGenerated]
		get
		{
			return SclU8NttuZU;
		}
		[CompilerGenerated]
		set
		{
			SclU8NttuZU = value;
		}
	}

	public string GroupName
	{
		get
		{
			return lu6U8cqdUm8;
		}
		set
		{
			lu6U8cqdUm8 = value;
			OnPropertyChanged("GroupName");
		}
	}

	public string EffectiveMarkForNaming
	{
		[CompilerGenerated]
		get
		{
			return MRsU8TA02K6;
		}
		[CompilerGenerated]
		set
		{
			MRsU8TA02K6 = value;
		}
	}

	public bool HasMissingMark
	{
		[CompilerGenerated]
		get
		{
			return DacU83ou7Qh;
		}
		[CompilerGenerated]
		set
		{
			DacU83ou7Qh = value;
		}
	}

	public string LevelName
	{
		[CompilerGenerated]
		get
		{
			return w9hU8ZNang2;
		}
		[CompilerGenerated]
		set
		{
			w9hU8ZNang2 = value;
		}
	}

	public BeamDirection Direction
	{
		[CompilerGenerated]
		get
		{
			return oSdU8PiBK9l;
		}
		[CompilerGenerated]
		set
		{
			oSdU8PiBK9l = value;
		}
	}

	public string DirectionLabel
	{
		[CompilerGenerated]
		get
		{
			return ecKU8RQbUYV;
		}
		[CompilerGenerated]
		set
		{
			ecKU8RQbUYV = value;
		}
	}

	public int BeamCount
	{
		[CompilerGenerated]
		get
		{
			return llGU8J9vPnQ;
		}
		[CompilerGenerated]
		set
		{
			llGU8J9vPnQ = value;
		}
	}

	public string SectionSize
	{
		get
		{
			return Vv6U8DRtSUx;
		}
		set
		{
			Vv6U8DRtSUx = value;
			OnPropertyChanged("SectionSize");
		}
	}

	public double SpanLength
	{
		get
		{
			return Y3OU8bxklko;
		}
		set
		{
			Y3OU8bxklko = value;
			OnPropertyChanged("SpanLength");
		}
	}

	public bool IsCreateLongitudinal
	{
		get
		{
			return AUjU8vhw4UX;
		}
		set
		{
			if (AUjU8vhw4UX != value)
			{
				AUjU8vhw4UX = value;
				OnPropertyChanged("IsCreateLongitudinal");
				OnCheckStateChanged?.Invoke();
			}
		}
	}

	public bool IsCreateCrossSection
	{
		get
		{
			return QwoU8BwUZKt;
		}
		set
		{
			if (QwoU8BwUZKt != value)
			{
				QwoU8BwUZKt = value;
				OnPropertyChanged("IsCreateCrossSection");
				OnCheckStateChanged?.Invoke();
			}
		}
	}

	internal static bool NnesNiwheiLUVPFBq3Sf()
	{
		return WfDEjDwhisSFbED6C48G == null;
	}
}
