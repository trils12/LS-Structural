using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Management.Downgrade;

public class CategoryFamilyMapping : INotifyPropertyChanged
{
	[CompilerGenerated]
	private string zLILcrrgLET;

	[CompilerGenerated]
	private string jSULcXbpuse;

	private ObservableCollection<FamilyMappingItem> OIwLc01pvSA = new ObservableCollection<FamilyMappingItem>();

	private static object aX72xJwIvYc80U5jbFps;

	public string CategoryName
	{
		[CompilerGenerated]
		get
		{
			return zLILcrrgLET;
		}
		[CompilerGenerated]
		set
		{
			zLILcrrgLET = value;
		}
	}

	public string DisplayName
	{
		[CompilerGenerated]
		get
		{
			return jSULcXbpuse;
		}
		[CompilerGenerated]
		set
		{
			jSULcXbpuse = value;
		}
	}

	public ObservableCollection<FamilyMappingItem> MappingItems
	{
		get
		{
			return OIwLc01pvSA;
		}
		set
		{
			OIwLc01pvSA = value;
			MjHLc6KefXC("MappingItems");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void MjHLc6KefXC([CallerMemberName] string name = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}

	internal static bool CNqyrhwIBevO1mP0phMK()
	{
		return aX72xJwIvYc80U5jbFps == null;
	}
}
