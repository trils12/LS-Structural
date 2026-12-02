using System.ComponentModel;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LoadCombinations;

public class ExistingComboItem : INotifyPropertyChanged
{
	private bool l28mFTjqleq;

	[CompilerGenerated]
	private string YUimF3Y4H95;

	[CompilerGenerated]
	private ElementId tVpmFZbNemi;

	[CompilerGenerated]
	private int jfsmFPqvILi;

	internal static object fJ341N6QuxcLPsFGCSaQ;

	public bool IsSelected
	{
		get
		{
			return l28mFTjqleq;
		}
		set
		{
			l28mFTjqleq = value;
			OnPropertyChanged("IsSelected");
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return YUimF3Y4H95;
		}
		[CompilerGenerated]
		set
		{
			YUimF3Y4H95 = value;
		}
	}

	public ElementId Id
	{
		[CompilerGenerated]
		get
		{
			return tVpmFZbNemi;
		}
		[CompilerGenerated]
		set
		{
			tVpmFZbNemi = value;
		}
	}

	public int RobotId
	{
		[CompilerGenerated]
		get
		{
			return jfsmFPqvILi;
		}
		[CompilerGenerated]
		set
		{
			jfsmFPqvILi = value;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool kbf5186Q1HRMIkT0xL91()
	{
		return fJ341N6QuxcLPsFGCSaQ == null;
	}
}
