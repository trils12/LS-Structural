using System.ComponentModel;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.ViewSheet.ScheduleSplitter;

public class SplitScheduleItem : INotifyPropertyChanged
{
	[CompilerGenerated]
	private ElementId F9sLeZmKGLV;

	[CompilerGenerated]
	private string QKcLePNNt0p;

	private bool wPMLeRxDNCf;

	private static object tvArRXw2esCLG07HmbAu;

	public ElementId Id
	{
		[CompilerGenerated]
		get
		{
			return F9sLeZmKGLV;
		}
		[CompilerGenerated]
		set
		{
			F9sLeZmKGLV = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return QKcLePNNt0p;
		}
		[CompilerGenerated]
		set
		{
			QKcLePNNt0p = value;
		}
	}

	public bool IsSelected
	{
		get
		{
			return wPMLeRxDNCf;
		}
		set
		{
			wPMLeRxDNCf = value;
			DxILe3a6AEG("IsSelected");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public SplitScheduleItem(ViewSchedule viewSchedule_0)
	{
		Id = viewSchedule_0.Id;
		Name = viewSchedule_0.Name;
		IsSelected = false;
	}

	protected void DxILe3a6AEG([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool Kv8InCw2lbBa6Zl3RJ8i()
	{
		return tvArRXw2esCLG07HmbAu == null;
	}
}
