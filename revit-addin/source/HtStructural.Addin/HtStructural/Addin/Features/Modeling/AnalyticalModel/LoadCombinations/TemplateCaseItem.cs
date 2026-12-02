using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LoadCombinations;

public class TemplateCaseItem : INotifyPropertyChanged
{
	[CompilerGenerated]
	private string h6dmpVFGmoA;

	[CompilerGenerated]
	private string ayfmpnegIDG;

	[CompilerGenerated]
	private string iqWmpsRNpx8;

	private bool prpmpHEk5st = true;

	[CompilerGenerated]
	private bool G4umpUH5MZs;

	internal static object MMhAQj66wgQd9V2qpNnc;

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return h6dmpVFGmoA;
		}
		[CompilerGenerated]
		set
		{
			h6dmpVFGmoA = value;
		}
	}

	public string Nature
	{
		[CompilerGenerated]
		get
		{
			return ayfmpnegIDG;
		}
		[CompilerGenerated]
		set
		{
			ayfmpnegIDG = value;
		}
	}

	public string CategoryDisplay
	{
		[CompilerGenerated]
		get
		{
			return iqWmpsRNpx8;
		}
		[CompilerGenerated]
		set
		{
			iqWmpsRNpx8 = value;
		}
	}

	public bool IsSelected
	{
		get
		{
			return prpmpHEk5st;
		}
		set
		{
			prpmpHEk5st = value;
			Jn5mdzBufgN("IsSelected");
		}
	}

	public bool AlreadyExists
	{
		[CompilerGenerated]
		get
		{
			return G4umpUH5MZs;
		}
		[CompilerGenerated]
		set
		{
			G4umpUH5MZs = value;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void Jn5mdzBufgN([CallerMemberName] string p = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(p));
	}

	internal static bool pOXSHF66QFgxS9G4Xifu()
	{
		return MMhAQj66wgQd9V2qpNnc == null;
	}
}
