using System.ComponentModel;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.ViewSheet.FoundationViewArranger;

public class FoundationArrangerTypeItem : INotifyPropertyChanged
{
	[CompilerGenerated]
	private ElementType E16UAzTsO59;

	[CompilerGenerated]
	private string PJHUFV9YBtG;

	internal static object w0YjPww6iDfPHxBLVuQs;

	public ElementType ElementType
	{
		[CompilerGenerated]
		get
		{
			return E16UAzTsO59;
		}
		[CompilerGenerated]
		set
		{
			E16UAzTsO59 = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return PJHUFV9YBtG;
		}
		[CompilerGenerated]
		set
		{
			PJHUFV9YBtG = value;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public FoundationArrangerTypeItem(ElementType elementType_1)
	{
		ElementType = elementType_1;
		Name = elementType_1.Name;
	}

	protected void pIrUAtCSQVG([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool kEYNoXw6eZWCoHOSNyCi()
	{
		return w0YjPww6iDfPHxBLVuQs == null;
	}
}
