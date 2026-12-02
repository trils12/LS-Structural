using System.ComponentModel;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.ViewSheet.ColumnViewArranger;

using View = Autodesk.Revit.DB.View;

public class ColumnViewItem : INotifyPropertyChanged
{
	[CompilerGenerated]
	private ElementId AtyUp5vacSV;

	[CompilerGenerated]
	private string YnqUpuur08s;

	private bool YVsUp1fEsR6;

	internal static object PBYMSdwrLBfhNoMjgXwi;

	public ElementId Id
	{
		[CompilerGenerated]
		get
		{
			return AtyUp5vacSV;
		}
		[CompilerGenerated]
		set
		{
			AtyUp5vacSV = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return YnqUpuur08s;
		}
		[CompilerGenerated]
		set
		{
			YnqUpuur08s = value;
		}
	}

	public bool IsSelected
	{
		get
		{
			return YVsUp1fEsR6;
		}
		set
		{
			YVsUp1fEsR6 = value;
			pZ4Up83MFsv("IsSelected");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public ColumnViewItem(View view_0)
	{
		Id = view_0.Id;
		Name = view_0.Name;
		IsSelected = false;
	}

	protected void pZ4Up83MFsv([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool WG9C9swrCsDJa9m7qnWb()
	{
		return PBYMSdwrLBfhNoMjgXwi == null;
	}
}
