using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.CreateAnalyticalModel;

public class AnalyticalCreationOptions
{
	[CompilerGenerated]
	private bool hYPjVWIJLAa;

	[CompilerGenerated]
	private bool xZxjV8K2Ka3;

	[CompilerGenerated]
	private bool X7NjV5wdfnY;

	[CompilerGenerated]
	private bool Um9jVuYj2kB;

	[CompilerGenerated]
	private bool iR5jV17kTlI;

	[CompilerGenerated]
	private bool pTdjV79Z4OJ;

	[CompilerGenerated]
	private ScopeMode Wo3jVO6uKwo;

	[CompilerGenerated]
	private List<ElementId> XGtjVqNJgum;

	[CompilerGenerated]
	private IList<ElementId> txYjVgIYbrD;

	[CompilerGenerated]
	private bool mipjVafRQ7R;

	[CompilerGenerated]
	private bool Uf1jVKqeoaW;

	[CompilerGenerated]
	private bool xGUjVEqEbIZ = true;

	[CompilerGenerated]
	private bool wlGjV4oDRYH;

	[CompilerGenerated]
	private ElementId TsXjVokllEL;

	[CompilerGenerated]
	private HashSet<ElementId> tvYjVkmInEx;

	[CompilerGenerated]
	private double rQYjVAAxtn3 = 250.0 / 381.0;

	[CompilerGenerated]
	private double v02jVFLDLJx = 0.9842519685039369;

	[CompilerGenerated]
	private double hdljVYXAfDv = 250.0 / 381.0;

	[CompilerGenerated]
	private double dPGjVdmFASH = 125.0 / 762.0;

	[CompilerGenerated]
	private double tchjVpLTe3a = 125.0 / 762.0;

	[CompilerGenerated]
	private double PL7jVtRqHl5 = 1.6404199475065617;

	[CompilerGenerated]
	private double pgRjVz8sQal = 0.9842519685039369;

	[CompilerGenerated]
	private double JlrjnVyGPCu = 0.9842519685039369;

	[CompilerGenerated]
	private double AyyjnnP2FKH = 250.0 / 381.0;

	[CompilerGenerated]
	private double sfbjnsTeceS = 250.0 / 381.0;

	[CompilerGenerated]
	private double vgMjnHH9xGy = 250.0 / 381.0;

	[CompilerGenerated]
	private double FvGjnUPKyIw = 1.6404199475065617;

	[CompilerGenerated]
	private double m2RjnLawD7P = 250.0 / 381.0;

	[CompilerGenerated]
	private double weNjnCIPslZ = 1.6404199475065617;

	[CompilerGenerated]
	private bool yvSjniSdyyh = true;

	[CompilerGenerated]
	private double rebjneEN25q = 4.921259842519685;

	[CompilerGenerated]
	private double iEfjnl0gKkm = 9.84251968503937;

	[CompilerGenerated]
	private int VsqjnMAFuKe = 8;

	internal static object bAiVqW6rbKmYD0GJgG6P;

	public bool IncludeColumns
	{
		[CompilerGenerated]
		get
		{
			return hYPjVWIJLAa;
		}
		[CompilerGenerated]
		set
		{
			hYPjVWIJLAa = value;
		}
	}

	public bool IncludeWalls
	{
		[CompilerGenerated]
		get
		{
			return xZxjV8K2Ka3;
		}
		[CompilerGenerated]
		set
		{
			xZxjV8K2Ka3 = value;
		}
	}

	public bool IncludeBeams
	{
		[CompilerGenerated]
		get
		{
			return X7NjV5wdfnY;
		}
		[CompilerGenerated]
		set
		{
			X7NjV5wdfnY = value;
		}
	}

	public bool IncludeFloors
	{
		[CompilerGenerated]
		get
		{
			return Um9jVuYj2kB;
		}
		[CompilerGenerated]
		set
		{
			Um9jVuYj2kB = value;
		}
	}

	public bool IncludeFoundations
	{
		[CompilerGenerated]
		get
		{
			return iR5jV17kTlI;
		}
		[CompilerGenerated]
		set
		{
			iR5jV17kTlI = value;
		}
	}

	public bool IncludePiles
	{
		[CompilerGenerated]
		get
		{
			return pTdjV79Z4OJ;
		}
		[CompilerGenerated]
		set
		{
			pTdjV79Z4OJ = value;
		}
	}

	public ScopeMode ScopeMode
	{
		[CompilerGenerated]
		get
		{
			return Wo3jVO6uKwo;
		}
		[CompilerGenerated]
		set
		{
			Wo3jVO6uKwo = value;
		}
	}

	public List<ElementId> SelectedLevelIds
	{
		[CompilerGenerated]
		get
		{
			return XGtjVqNJgum;
		}
		[CompilerGenerated]
		set
		{
			XGtjVqNJgum = value;
		}
	}

	public IList<ElementId> PickedElementIds
	{
		[CompilerGenerated]
		get
		{
			return txYjVgIYbrD;
		}
		[CompilerGenerated]
		set
		{
			txYjVgIYbrD = value;
		}
	}

	public bool DeleteExisting
	{
		[CompilerGenerated]
		get
		{
			return mipjVafRQ7R;
		}
		[CompilerGenerated]
		set
		{
			mipjVafRQ7R = value;
		}
	}

	public bool AssociatePhysical
	{
		[CompilerGenerated]
		get
		{
			return Uf1jVKqeoaW;
		}
		[CompilerGenerated]
		set
		{
			Uf1jVKqeoaW = value;
		}
	}

	public bool PreserveElevation
	{
		[CompilerGenerated]
		get
		{
			return xGUjVEqEbIZ;
		}
		[CompilerGenerated]
		set
		{
			xGUjVEqEbIZ = value;
		}
	}

	public bool OnlyMissing
	{
		[CompilerGenerated]
		get
		{
			return wlGjV4oDRYH;
		}
		[CompilerGenerated]
		set
		{
			wlGjV4oDRYH = value;
		}
	}

	public ElementId OverrideMaterialId
	{
		[CompilerGenerated]
		get
		{
			return TsXjVokllEL;
		}
		[CompilerGenerated]
		set
		{
			TsXjVokllEL = value;
		}
	}

	public HashSet<ElementId> AllowedTypeIds
	{
		[CompilerGenerated]
		get
		{
			return tvYjVkmInEx;
		}
		[CompilerGenerated]
		set
		{
			tvYjVkmInEx = value;
		}
	}

	public double ColumnGridTolerance
	{
		[CompilerGenerated]
		get
		{
			return rQYjVAAxtn3;
		}
		[CompilerGenerated]
		set
		{
			rQYjVAAxtn3 = value;
		}
	}

	public double BeamColumnTolerance
	{
		[CompilerGenerated]
		get
		{
			return v02jVFLDLJx;
		}
		[CompilerGenerated]
		set
		{
			v02jVFLDLJx = value;
		}
	}

	public double FloorBeamTolerance
	{
		[CompilerGenerated]
		get
		{
			return hdljVYXAfDv;
		}
		[CompilerGenerated]
		set
		{
			hdljVYXAfDv = value;
		}
	}

	public double FloorLevelTolerance
	{
		[CompilerGenerated]
		get
		{
			return dPGjVdmFASH;
		}
		[CompilerGenerated]
		set
		{
			dPGjVdmFASH = value;
		}
	}

	public double ColumnLevelTolerance
	{
		[CompilerGenerated]
		get
		{
			return tchjVpLTe3a;
		}
		[CompilerGenerated]
		set
		{
			tchjVpLTe3a = value;
		}
	}

	public double BeamLevelTolerance
	{
		[CompilerGenerated]
		get
		{
			return PL7jVtRqHl5;
		}
		[CompilerGenerated]
		set
		{
			PL7jVtRqHl5 = value;
		}
	}

	public double BeamGridTolerance
	{
		[CompilerGenerated]
		get
		{
			return pgRjVz8sQal;
		}
		[CompilerGenerated]
		set
		{
			pgRjVz8sQal = value;
		}
	}

	public double BeamBeamTolerance
	{
		[CompilerGenerated]
		get
		{
			return JlrjnVyGPCu;
		}
		[CompilerGenerated]
		set
		{
			JlrjnVyGPCu = value;
		}
	}

	public double FloorGridTolerance
	{
		[CompilerGenerated]
		get
		{
			return AyyjnnP2FKH;
		}
		[CompilerGenerated]
		set
		{
			AyyjnnP2FKH = value;
		}
	}

	public double FloorFloorTolerance
	{
		[CompilerGenerated]
		get
		{
			return sfbjnsTeceS;
		}
		[CompilerGenerated]
		set
		{
			sfbjnsTeceS = value;
		}
	}

	public double FoundationGridTolerance
	{
		[CompilerGenerated]
		get
		{
			return vgMjnHH9xGy;
		}
		[CompilerGenerated]
		set
		{
			vgMjnHH9xGy = value;
		}
	}

	public double FoundationLevelTolerance
	{
		[CompilerGenerated]
		get
		{
			return FvGjnUPKyIw;
		}
		[CompilerGenerated]
		set
		{
			FvGjnUPKyIw = value;
		}
	}

	public double WallGridTolerance
	{
		[CompilerGenerated]
		get
		{
			return m2RjnLawD7P;
		}
		[CompilerGenerated]
		set
		{
			m2RjnLawD7P = value;
		}
	}

	public double WallLevelTolerance
	{
		[CompilerGenerated]
		get
		{
			return weNjnCIPslZ;
		}
		[CompilerGenerated]
		set
		{
			weNjnCIPslZ = value;
		}
	}

	public bool ProcessBeamIntersections
	{
		[CompilerGenerated]
		get
		{
			return yvSjniSdyyh;
		}
		[CompilerGenerated]
		set
		{
			yvSjniSdyyh = value;
		}
	}

	public double BeamExtendTolerance
	{
		[CompilerGenerated]
		get
		{
			return rebjneEN25q;
		}
		[CompilerGenerated]
		set
		{
			rebjneEN25q = value;
		}
	}

	public double BeamTrimTolerance
	{
		[CompilerGenerated]
		get
		{
			return iEfjnl0gKkm;
		}
		[CompilerGenerated]
		set
		{
			iEfjnl0gKkm = value;
		}
	}

	public int CurvedBeamSegments
	{
		[CompilerGenerated]
		get
		{
			return VsqjnMAFuKe;
		}
		[CompilerGenerated]
		set
		{
			VsqjnMAFuKe = value;
		}
	}

	internal static bool cHdB0B6rvUxPNNcYKvKr()
	{
		return bAiVqW6rbKmYD0GJgG6P == null;
	}
}
