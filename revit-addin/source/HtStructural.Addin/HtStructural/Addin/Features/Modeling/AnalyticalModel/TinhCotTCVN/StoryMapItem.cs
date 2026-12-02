using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTCVN;

public class StoryMapItem : INotifyPropertyChanged
{
	private string _revitLevelName;

	private double _revitElevation;

	private string _beamConfigFolderPath;

	private static object WVVm5D6DCaopTQwkP1f7;

	public string EtabsStory { get; set; }

	public double EtabsElevation { get; set; }

	public string RevitLevelName
	{
		get
		{
			return _revitLevelName;
		}
		set
		{
			_revitLevelName = value;
			OnPropertyChanged("RevitLevelName");
		}
	}

	public double RevitElevation
	{
		get
		{
			return _revitElevation;
		}
		set
		{
			_revitElevation = value;
			OnPropertyChanged("RevitElevation");
		}
	}

	public string BeamConfigFolderPath
	{
		get
		{
			return _beamConfigFolderPath;
		}
		set
		{
			_beamConfigFolderPath = value;
			OnPropertyChanged("BeamConfigFolderPath");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool D57XBK6DieMXJXl3OE2H()
	{
		return WVVm5D6DCaopTQwkP1f7 == null;
	}
}
