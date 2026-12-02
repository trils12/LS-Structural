using System.ComponentModel;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.ViewSheet.ViewArranger;

public class ViewportTypeItem : INotifyPropertyChanged
{
	[CompilerGenerated]
	private ElementType cY3LntXP9Wj;

	[CompilerGenerated]
	private string jZLLnz3vtRk;

	private static object GKqmr3wXHdniESxRnZWo;

	public ElementType ElementType
	{
		[CompilerGenerated]
		get
		{
			return cY3LntXP9Wj;
		}
		[CompilerGenerated]
		set
		{
			cY3LntXP9Wj = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return jZLLnz3vtRk;
		}
		[CompilerGenerated]
		set
		{
			jZLLnz3vtRk = value;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public ViewportTypeItem(ElementType elementType_1)
	{
		ElementType = elementType_1;
		Name = elementType_1.Name;
	}

	protected void Ad5LnprMoKJ([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool V91acZwXUsB5uStskTot()
	{
		return GKqmr3wXHdniESxRnZWo == null;
	}
}
