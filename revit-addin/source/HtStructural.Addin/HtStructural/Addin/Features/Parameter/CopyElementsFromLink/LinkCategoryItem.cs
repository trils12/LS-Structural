using System.ComponentModel;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Parameter.CopyElementsFromLink;

public class LinkCategoryItem : INotifyPropertyChanged
{
	[CompilerGenerated]
	private readonly Category caKHxjh76Ml;

	private bool a4sHxNnuRJC;

	internal static object fdJDmPwm0bTaTU5y9Fix;

	public Category Category
	{
		[CompilerGenerated]
		get
		{
			return caKHxjh76Ml;
		}
	}

	public string Name => Category.Name;

	public ElementId Id => Category.Id;

	public bool IsSelected
	{
		get
		{
			return a4sHxNnuRJC;
		}
		set
		{
			a4sHxNnuRJC = value;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("IsSelected"));
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public LinkCategoryItem(Category category_1)
	{
		caKHxjh76Ml = category_1;
	}

	internal static bool EXRyECwm2I0IPYajOpXG()
	{
		return fdJDmPwm0bTaTU5y9Fix == null;
	}
}
