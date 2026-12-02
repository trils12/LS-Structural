using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Numbering.DanhSoTenMongGroup;

public class MongMarkPreviewItem : ObservableObject
{
	[CompilerGenerated]
	private ElementId DZqUQX96DSy;

	[CompilerGenerated]
	private string mnHUQ0TLfPC;

	[CompilerGenerated]
	private string yO8UQ2hK0Xp;

	[CompilerGenerated]
	private int T6HUQfAntCW;

	[CompilerGenerated]
	private string sKoUQIjruya;

	private string b5AUQyRTUMS;

	[CompilerGenerated]
	private double uy1UQSEyCpS;

	[CompilerGenerated]
	private double Nt3UQWCBbDC;

	[CompilerGenerated]
	private double ERVUQ8S8HFx;

	[CompilerGenerated]
	private string jnxUQ5aytio;

	private static object yqj00qwBLhs10MDZEDZP;

	public ElementId FoundationId
	{
		[CompilerGenerated]
		get
		{
			return DZqUQX96DSy;
		}
		[CompilerGenerated]
		set
		{
			DZqUQX96DSy = value;
		}
	}

	public string ElementName
	{
		[CompilerGenerated]
		get
		{
			return mnHUQ0TLfPC;
		}
		[CompilerGenerated]
		set
		{
			mnHUQ0TLfPC = value;
		}
	}

	public string GroupName
	{
		[CompilerGenerated]
		get
		{
			return yO8UQ2hK0Xp;
		}
		[CompilerGenerated]
		set
		{
			yO8UQ2hK0Xp = value;
		}
	}

	public int GroupIndex
	{
		[CompilerGenerated]
		get
		{
			return T6HUQfAntCW;
		}
		[CompilerGenerated]
		set
		{
			T6HUQfAntCW = value;
		}
	}

	public string OldMark
	{
		[CompilerGenerated]
		get
		{
			return sKoUQIjruya;
		}
		[CompilerGenerated]
		set
		{
			sKoUQIjruya = value;
		}
	}

	public string NewMark
	{
		get
		{
			return b5AUQyRTUMS;
		}
		set
		{
			if (b5AUQyRTUMS != value)
			{
				b5AUQyRTUMS = value;
				OnPropertyChanged("NewMark");
			}
		}
	}

	public double Volume
	{
		[CompilerGenerated]
		get
		{
			return uy1UQSEyCpS;
		}
		[CompilerGenerated]
		set
		{
			uy1UQSEyCpS = value;
		}
	}

	public double TopArea
	{
		[CompilerGenerated]
		get
		{
			return Nt3UQWCBbDC;
		}
		[CompilerGenerated]
		set
		{
			Nt3UQWCBbDC = value;
		}
	}

	public double Thickness
	{
		[CompilerGenerated]
		get
		{
			return ERVUQ8S8HFx;
		}
		[CompilerGenerated]
		set
		{
			ERVUQ8S8HFx = value;
		}
	}

	public string TypeName
	{
		[CompilerGenerated]
		get
		{
			return jnxUQ5aytio;
		}
		[CompilerGenerated]
		set
		{
			jnxUQ5aytio = value;
		}
	}

	internal static bool LaqAAZwBCnpl1oibc07U()
	{
		return yqj00qwBLhs10MDZEDZP == null;
	}
}
