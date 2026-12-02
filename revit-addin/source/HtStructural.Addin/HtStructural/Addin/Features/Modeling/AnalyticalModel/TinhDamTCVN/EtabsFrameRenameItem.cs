using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public class EtabsFrameRenameItem : INotifyPropertyChanged
{
	private string ql5jfjCy9Hf;

	private bool xEWjfNwD58q;

	[CompilerGenerated]
	private string FS6jfcTC7Bj;

	[CompilerGenerated]
	private string LPCjfTy4Ra5;

	[CompilerGenerated]
	private string jmujf3HPy6X;

	[CompilerGenerated]
	private int pCBjfZeE6Td;

	[CompilerGenerated]
	private string nScjfPStPbq;

	[CompilerGenerated]
	private string S6ujfRbHTpQ;

	[CompilerGenerated]
	private double HbSjfJtvgM8;

	[CompilerGenerated]
	private double lK4jfD8CcqW;

	[CompilerGenerated]
	private double FhejfbRss14;

	[CompilerGenerated]
	private double jEljfv3bxTh;

	[CompilerGenerated]
	private double iIyjfBbX157;

	[CompilerGenerated]
	private double OwZjfGTmIDI;

	[CompilerGenerated]
	private string FV6jfhbyimu;

	[CompilerGenerated]
	private double MQljfw4jnCU;

	private static object DPghmd68GmshZRr1G5nx;

	public string OriginalName
	{
		[CompilerGenerated]
		get
		{
			return FS6jfcTC7Bj;
		}
		[CompilerGenerated]
		set
		{
			FS6jfcTC7Bj = value;
		}
	}

	public string NewName
	{
		get
		{
			return ql5jfjCy9Hf;
		}
		set
		{
			ql5jfjCy9Hf = value;
			ehrjfmxutDM("NewName");
		}
	}

	public string FrameType
	{
		[CompilerGenerated]
		get
		{
			return LPCjfTy4Ra5;
		}
		[CompilerGenerated]
		set
		{
			LPCjfTy4Ra5 = value;
		}
	}

	public string StoryName
	{
		[CompilerGenerated]
		get
		{
			return jmujf3HPy6X;
		}
		[CompilerGenerated]
		set
		{
			jmujf3HPy6X = value;
		}
	}

	public int StoryNumber
	{
		[CompilerGenerated]
		get
		{
			return pCBjfZeE6Td;
		}
		[CompilerGenerated]
		set
		{
			pCBjfZeE6Td = value;
		}
	}

	public string GroupLabel
	{
		[CompilerGenerated]
		get
		{
			return nScjfPStPbq;
		}
		[CompilerGenerated]
		set
		{
			nScjfPStPbq = value;
		}
	}

	public string SectionName
	{
		[CompilerGenerated]
		get
		{
			return S6ujfRbHTpQ;
		}
		[CompilerGenerated]
		set
		{
			S6ujfRbHTpQ = value;
		}
	}

	public double X1
	{
		[CompilerGenerated]
		get
		{
			return HbSjfJtvgM8;
		}
		[CompilerGenerated]
		set
		{
			HbSjfJtvgM8 = value;
		}
	}

	public double Y1
	{
		[CompilerGenerated]
		get
		{
			return lK4jfD8CcqW;
		}
		[CompilerGenerated]
		set
		{
			lK4jfD8CcqW = value;
		}
	}

	public double Z1
	{
		[CompilerGenerated]
		get
		{
			return FhejfbRss14;
		}
		[CompilerGenerated]
		set
		{
			FhejfbRss14 = value;
		}
	}

	public double X2
	{
		[CompilerGenerated]
		get
		{
			return jEljfv3bxTh;
		}
		[CompilerGenerated]
		set
		{
			jEljfv3bxTh = value;
		}
	}

	public double Y2
	{
		[CompilerGenerated]
		get
		{
			return iIyjfBbX157;
		}
		[CompilerGenerated]
		set
		{
			iIyjfBbX157 = value;
		}
	}

	public double Z2
	{
		[CompilerGenerated]
		get
		{
			return OwZjfGTmIDI;
		}
		[CompilerGenerated]
		set
		{
			OwZjfGTmIDI = value;
		}
	}

	public string Direction
	{
		[CompilerGenerated]
		get
		{
			return FV6jfhbyimu;
		}
		[CompilerGenerated]
		set
		{
			FV6jfhbyimu = value;
		}
	}

	public double CoaxialCoord
	{
		[CompilerGenerated]
		get
		{
			return MQljfw4jnCU;
		}
		[CompilerGenerated]
		set
		{
			MQljfw4jnCU = value;
		}
	}

	public bool IsRenamed
	{
		get
		{
			return xEWjfNwD58q;
		}
		set
		{
			xEWjfNwD58q = value;
			ehrjfmxutDM("IsRenamed");
		}
	}

	public string Status
	{
		get
		{
			if (IsRenamed)
			{
				return "OK";
			}
			return "";
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void ehrjfmxutDM([CallerMemberName] string name = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}

	internal static bool dsDDxb68hAsRIHR5vuZe()
	{
		return DPghmd68GmshZRr1G5nx == null;
	}
}
