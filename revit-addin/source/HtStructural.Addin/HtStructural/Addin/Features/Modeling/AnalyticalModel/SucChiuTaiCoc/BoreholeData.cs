using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.SucChiuTaiCoc;

public class BoreholeData : PileObservableBase
{
	private string CAJ9acY35uO = "HK1";

	private string VEn9aTPECOT = "HK1 - Sét dẻo cứng 14m";

	private double bNp9a3K6qRe;

	private double qcI9aZbjP5F = 2.5;

	[CompilerGenerated]
	private ObservableCollection<PileSoilLayer> XQF9aPu3UGL = new ObservableCollection<PileSoilLayer>();

	[CompilerGenerated]
	private List<PileCapacityByDepthRow> Bxy9aRpuMhw = new List<PileCapacityByDepthRow>();

	internal static object y9CbnP6sGhFGwvZSopMF;

	public string Id
	{
		get
		{
			return CAJ9acY35uO;
		}
		set
		{
			Jg19gEEACcY(ref CAJ9acY35uO, value, "Id");
		}
	}

	public string Name
	{
		get
		{
			return VEn9aTPECOT;
		}
		set
		{
			Jg19gEEACcY(ref VEn9aTPECOT, value, "Name");
		}
	}

	public double TopZ
	{
		get
		{
			return bNp9a3K6qRe;
		}
		set
		{
			Jg19gEEACcY(ref bNp9a3K6qRe, value, "TopZ");
		}
	}

	public double GWT
	{
		get
		{
			return qcI9aZbjP5F;
		}
		set
		{
			Jg19gEEACcY(ref qcI9aZbjP5F, value, "GWT");
		}
	}

	public ObservableCollection<PileSoilLayer> Layers
	{
		[CompilerGenerated]
		get
		{
			return XQF9aPu3UGL;
		}
		[CompilerGenerated]
		set
		{
			XQF9aPu3UGL = value;
		}
	}

	public List<PileCapacityByDepthRow> SptMeters
	{
		[CompilerGenerated]
		get
		{
			return Bxy9aRpuMhw;
		}
		[CompilerGenerated]
		set
		{
			Bxy9aRpuMhw = value;
		}
	}

	internal static bool MRHqe56shwMW75pNiARj()
	{
		return y9CbnP6sGhFGwvZSopMF == null;
	}
}
