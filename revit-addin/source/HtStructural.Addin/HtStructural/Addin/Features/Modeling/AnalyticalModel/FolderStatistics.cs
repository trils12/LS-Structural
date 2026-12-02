
namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class FolderStatistics : ObservableObject
{
	private int s1TLNxtaqAZ;

	private int pg3LNm5PdWa;

	private int k10LNjNNBCv;

	private int VKfLNNQ2Cfn;

	private static object jWrww7wftkoVGyKuWLS8;

	public int TotalStandardFolders
	{
		get
		{
			return s1TLNxtaqAZ;
		}
		set
		{
			s1TLNxtaqAZ = value;
			OnPropertyChanged("TotalStandardFolders");
		}
	}

	public int CreatedFoldersCount
	{
		get
		{
			return pg3LNm5PdWa;
		}
		set
		{
			pg3LNm5PdWa = value;
			OnPropertyChanged("CreatedFoldersCount");
		}
	}

	public int MissingFoldersCount
	{
		get
		{
			return k10LNjNNBCv;
		}
		set
		{
			k10LNjNNBCv = value;
			OnPropertyChanged("MissingFoldersCount");
		}
	}

	public int EmptyFoldersCount
	{
		get
		{
			return VKfLNNQ2Cfn;
		}
		set
		{
			VKfLNNQ2Cfn = value;
			OnPropertyChanged("EmptyFoldersCount");
		}
	}

	internal static bool qmTBFEwfz7bDspafeF7a()
	{
		return jWrww7wftkoVGyKuWLS8 == null;
	}
}
