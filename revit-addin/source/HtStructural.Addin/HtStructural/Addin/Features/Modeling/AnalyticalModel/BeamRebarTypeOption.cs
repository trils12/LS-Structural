using System.Runtime.CompilerServices;
using HtStructural.Addin.Models.V2;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class BeamRebarTypeOption : ObservableObject
{
	[CompilerGenerated]
	private BeamRebarType lPgUidZFVRp;

	[CompilerGenerated]
	private string VptUips6BRa;

	private bool Os0UitO2QvI;

	private static object itgYtYwTw0O5QR7akx5j;

	public BeamRebarType Type
	{
		[CompilerGenerated]
		get
		{
			return lPgUidZFVRp;
		}
		[CompilerGenerated]
		set
		{
			lPgUidZFVRp = value;
		}
	}

	public string DisplayName
	{
		[CompilerGenerated]
		get
		{
			return VptUips6BRa;
		}
		[CompilerGenerated]
		set
		{
			VptUips6BRa = value;
		}
	}

	public bool IsChecked
	{
		get
		{
			return Os0UitO2QvI;
		}
		set
		{
			Os0UitO2QvI = value;
			OnPropertyChanged("IsChecked");
		}
	}

	internal static bool FOJxKQwTQ91e8eIfiEiU()
	{
		return itgYtYwTw0O5QR7akx5j == null;
	}
}
