using System.ComponentModel;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.ViewSheet.FoundationViewArranger;

using View = Autodesk.Revit.DB.View;

public class FoundationViewItem : INotifyPropertyChanged
{
	[CompilerGenerated]
	private ElementId s2LUAg7hloV;

	[CompilerGenerated]
	private string xBrUAaASMER;

	private bool lJLUAKdpUM7;

	internal static object q8pdgEw6nS1gKMIqEntq;

	public ElementId Id
	{
		[CompilerGenerated]
		get
		{
			return s2LUAg7hloV;
		}
		[CompilerGenerated]
		set
		{
			s2LUAg7hloV = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return xBrUAaASMER;
		}
		[CompilerGenerated]
		set
		{
			xBrUAaASMER = value;
		}
	}

	public bool IsSelected
	{
		get
		{
			return lJLUAKdpUM7;
		}
		set
		{
			lJLUAKdpUM7 = value;
			DhjUAqj8nX4("IsSelected");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public FoundationViewItem(View view_0)
	{
		Id = view_0.Id;
		Name = view_0.Name;
		IsSelected = false;
	}

	protected void DhjUAqj8nX4([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool ryc6syw6sB5UYsSq18cY()
	{
		return q8pdgEw6nS1gKMIqEntq == null;
	}
}
