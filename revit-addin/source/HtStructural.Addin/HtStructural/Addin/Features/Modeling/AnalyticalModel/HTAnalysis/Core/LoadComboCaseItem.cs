using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public class LoadComboCaseItem : ObservableObject
{
	private bool zp0cBbvEZmY;

	private double EBucBvWV3S7 = 1.0;

	[CompilerGenerated]
	private string pt3cBBB2tSs = string.Empty;

	[CompilerGenerated]
	private string jHEcBGc21Rj = string.Empty;

	internal static object zNFrUA6zyFfOmiNu7dE2;

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return pt3cBBB2tSs;
		}
		[CompilerGenerated]
		set
		{
			pt3cBBB2tSs = value;
		}
	}

	public string Kind
	{
		[CompilerGenerated]
		get
		{
			return jHEcBGc21Rj;
		}
		[CompilerGenerated]
		set
		{
			jHEcBGc21Rj = value;
		}
	}

	public bool Include
	{
		get
		{
			return zp0cBbvEZmY;
		}
		set
		{
			if (zp0cBbvEZmY != value)
			{
				zp0cBbvEZmY = value;
				OnPropertyChanged("Include");
			}
		}
	}

	public double Factor
	{
		get
		{
			return EBucBvWV3S7;
		}
		set
		{
			if (EBucBvWV3S7 != value)
			{
				EBucBvWV3S7 = value;
				OnPropertyChanged("Factor");
			}
		}
	}

	internal static bool tXYmmu6zSi0wtT5xbVu3()
	{
		return zNFrUA6zyFfOmiNu7dE2 == null;
	}
}
