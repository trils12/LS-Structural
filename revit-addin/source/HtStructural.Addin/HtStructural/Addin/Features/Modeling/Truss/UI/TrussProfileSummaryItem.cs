using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.Truss.UI;

public class TrussProfileSummaryItem : INotifyPropertyChanged
{
	private string fEllLbymroF;

	private string T8UlLvZj3ee;

	private int oKLlLBXmYbC;

	private double KGnlLGUyogL;

	private double mTClLh4Dphq;

	private static object DF3EJuQbpiHOTpDh8Sy9;

	public string Code
	{
		get
		{
			return fEllLbymroF;
		}
		set
		{
			fEllLbymroF = value;
			jFrlLD490Ja("Code");
		}
	}

	public string ProfileName
	{
		get
		{
			return T8UlLvZj3ee;
		}
		set
		{
			T8UlLvZj3ee = value;
			jFrlLD490Ja("ProfileName");
		}
	}

	public int MemberCount
	{
		get
		{
			return oKLlLBXmYbC;
		}
		set
		{
			oKLlLBXmYbC = value;
			jFrlLD490Ja("MemberCount");
		}
	}

	public double TotalLengthM
	{
		get
		{
			return KGnlLGUyogL;
		}
		set
		{
			KGnlLGUyogL = value;
			jFrlLD490Ja("TotalLengthM");
		}
	}

	public double TotalWeightKg
	{
		get
		{
			return mTClLh4Dphq;
		}
		set
		{
			mTClLh4Dphq = value;
			jFrlLD490Ja("TotalWeightKg");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	private void jFrlLD490Ja([CallerMemberName] string propName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	internal static bool Y3QSaYQbt6Ja4tcmXvoH()
	{
		return DF3EJuQbpiHOTpDh8Sy9 == null;
	}
}
