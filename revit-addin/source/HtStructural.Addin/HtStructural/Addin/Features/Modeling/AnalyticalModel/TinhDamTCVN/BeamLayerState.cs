using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public sealed class BeamLayerState
{
	[CompilerGenerated]
	private string zfosJX07XQL;

	[CompilerGenerated]
	private string OR2sJ0PdaaP;

	[CompilerGenerated]
	private BeamLayerHeader SAIsJ2klOOg;

	[CompilerGenerated]
	private BeamLayerHeader lHqsJfYOILR;

	private static object ahkjISwe1R49ADyp4f5Z;

	public string GroupGuid
	{
		[CompilerGenerated]
		get
		{
			return zfosJX07XQL;
		}
		[CompilerGenerated]
		set
		{
			zfosJX07XQL = value;
		}
	}

	public string Mark
	{
		[CompilerGenerated]
		get
		{
			return OR2sJ0PdaaP;
		}
		[CompilerGenerated]
		set
		{
			OR2sJ0PdaaP = value;
		}
	}

	public BeamLayerHeader Design
	{
		[CompilerGenerated]
		get
		{
			return SAIsJ2klOOg;
		}
		[CompilerGenerated]
		set
		{
			SAIsJ2klOOg = value;
		}
	}

	public BeamLayerHeader Detailing
	{
		[CompilerGenerated]
		get
		{
			return lHqsJfYOILR;
		}
		[CompilerGenerated]
		set
		{
			lHqsJfYOILR = value;
		}
	}

	public bool HasAnyLayer
	{
		get
		{
			if (Design == null)
			{
				return Detailing != null;
			}
			return true;
		}
	}

	public bool IsDesignStale
	{
		get
		{
			if (Design == null || Detailing == null)
			{
				return false;
			}
			return Design.Rev > Detailing.BasedOnDesignRev;
		}
	}

	internal static bool F7FUKHwe7J1LcndLujX7()
	{
		return ahkjISwe1R49ADyp4f5Z == null;
	}
}
