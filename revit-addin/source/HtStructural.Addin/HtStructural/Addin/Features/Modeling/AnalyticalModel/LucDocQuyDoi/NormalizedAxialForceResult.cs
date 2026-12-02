using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LucDocQuyDoi;

public class NormalizedAxialForceResult
{
	[CompilerGenerated]
	private string mDeNNSIBbCv;

	[CompilerGenerated]
	private string qr3NNWcIBor;

	[CompilerGenerated]
	private string gAZNN8rt0Fq;

	[CompilerGenerated]
	private string EbnNN5EUufl;

	[CompilerGenerated]
	private string GICNNuug0uO;

	[CompilerGenerated]
	private string wprNN1yJ7fE;

	[CompilerGenerated]
	private string q0INN77ecJH;

	[CompilerGenerated]
	private string lWjNNOcpqU0;

	[CompilerGenerated]
	private double? A2fNNq6crL6;

	[CompilerGenerated]
	private double? eOCNNgdP5LV;

	[CompilerGenerated]
	private double? Aq2NNamSe2C;

	[CompilerGenerated]
	private double? AOtNNKrZxcZ;

	[CompilerGenerated]
	private double? mxyNNEaZ7bq;

	[CompilerGenerated]
	private double? DGLNN4spG2J;

	[CompilerGenerated]
	private double? DGMNNoEpShs;

	[CompilerGenerated]
	private string AkQNNkLWcxS;

	[CompilerGenerated]
	private string MGcNNA9B1FD;

	internal static object H0bXEn6KRWv75AIPNT0p;

	public string Story
	{
		[CompilerGenerated]
		get
		{
			return mDeNNSIBbCv;
		}
		[CompilerGenerated]
		set
		{
			mDeNNSIBbCv = value;
		}
	}

	public string Id
	{
		[CompilerGenerated]
		get
		{
			return qr3NNWcIBor;
		}
		[CompilerGenerated]
		set
		{
			qr3NNWcIBor = value;
		}
	}

	public string Label
	{
		[CompilerGenerated]
		get
		{
			return gAZNN8rt0Fq;
		}
		[CompilerGenerated]
		set
		{
			gAZNN8rt0Fq = value;
		}
	}

	public string Section
	{
		[CompilerGenerated]
		get
		{
			return EbnNN5EUufl;
		}
		[CompilerGenerated]
		set
		{
			EbnNN5EUufl = value;
		}
	}

	public string Material
	{
		[CompilerGenerated]
		get
		{
			return GICNNuug0uO;
		}
		[CompilerGenerated]
		set
		{
			GICNNuug0uO = value;
		}
	}

	public string Case
	{
		[CompilerGenerated]
		get
		{
			return wprNN1yJ7fE;
		}
		[CompilerGenerated]
		set
		{
			wprNN1yJ7fE = value;
		}
	}

	public string Position
	{
		[CompilerGenerated]
		get
		{
			return q0INN77ecJH;
		}
		[CompilerGenerated]
		set
		{
			q0INN77ecJH = value;
		}
	}

	public string Step
	{
		[CompilerGenerated]
		get
		{
			return lWjNNOcpqU0;
		}
		[CompilerGenerated]
		set
		{
			lWjNNOcpqU0 = value;
		}
	}

	public double? RawKn
	{
		[CompilerGenerated]
		get
		{
			return A2fNNq6crL6;
		}
		[CompilerGenerated]
		set
		{
			A2fNNq6crL6 = value;
		}
	}

	public double? Compression
	{
		[CompilerGenerated]
		get
		{
			return eOCNNgdP5LV;
		}
		[CompilerGenerated]
		set
		{
			eOCNNgdP5LV = value;
		}
	}

	public double? Area
	{
		[CompilerGenerated]
		get
		{
			return Aq2NNamSe2C;
		}
		[CompilerGenerated]
		set
		{
			Aq2NNamSe2C = value;
		}
	}

	public double? Strength
	{
		[CompilerGenerated]
		get
		{
			return AOtNNKrZxcZ;
		}
		[CompilerGenerated]
		set
		{
			AOtNNKrZxcZ = value;
		}
	}

	public double? Nu
	{
		[CompilerGenerated]
		get
		{
			return mxyNNEaZ7bq;
		}
		[CompilerGenerated]
		set
		{
			mxyNNEaZ7bq = value;
		}
	}

	public double? Limit
	{
		[CompilerGenerated]
		get
		{
			return DGLNN4spG2J;
		}
		[CompilerGenerated]
		set
		{
			DGLNN4spG2J = value;
		}
	}

	public double? Utilization
	{
		[CompilerGenerated]
		get
		{
			return DGMNNoEpShs;
		}
		[CompilerGenerated]
		set
		{
			DGMNNoEpShs = value;
		}
	}

	public string Status
	{
		[CompilerGenerated]
		get
		{
			return AkQNNkLWcxS;
		}
		[CompilerGenerated]
		set
		{
			AkQNNkLWcxS = value;
		}
	}

	public string Detail
	{
		[CompilerGenerated]
		get
		{
			return MGcNNA9B1FD;
		}
		[CompilerGenerated]
		set
		{
			MGcNNA9B1FD = value;
		}
	}

	public override string ToString()
	{
		if (!string.IsNullOrEmpty(Label) || !string.IsNullOrEmpty(Story))
		{
			return $"{Story} / {Label} [ID: {Id}] • Tổ hợp: {Case} • NEd = {Compression:0.###} kN (νd = {Nu:0.000} / {Limit:0.000})";
		}
		return "Chưa có dữ liệu";
	}

	internal static bool LbymLu6KJEsZeTLyJPrC()
	{
		return H0bXEn6KRWv75AIPNT0p == null;
	}
}
