using System.ComponentModel;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.ViewSheet.ColumnViewArranger;

public class ColumnArrangerTypeItem : INotifyPropertyChanged
{
	[CompilerGenerated]
	private ElementType x7qUt91y7G1;

	[CompilerGenerated]
	private string GqDUtxOnMoY;

	private static object Viad2nwrP9OKf7gjwuMc;

	public ElementType ElementType
	{
		[CompilerGenerated]
		get
		{
			return x7qUt91y7G1;
		}
		[CompilerGenerated]
		set
		{
			x7qUt91y7G1 = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return GqDUtxOnMoY;
		}
		[CompilerGenerated]
		set
		{
			GqDUtxOnMoY = value;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public ColumnArrangerTypeItem(ElementType elementType_1)
	{
		ElementType = elementType_1;
		Name = elementType_1.Name;
	}

	protected void CMMUtMUKuBq([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool hrC8iEwrRUMko0w906hX()
	{
		return Viad2nwrP9OKf7gjwuMc == null;
	}
}
