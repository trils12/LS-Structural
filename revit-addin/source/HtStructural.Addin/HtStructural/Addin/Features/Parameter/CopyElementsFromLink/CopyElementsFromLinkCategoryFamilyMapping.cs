using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Parameter.CopyElementsFromLink;

public class CopyElementsFromLinkCategoryFamilyMapping : INotifyPropertyChanged
{
	[CompilerGenerated]
	private readonly string p9tHxvBcXbI;

	[CompilerGenerated]
	private readonly ElementId OpAHxBRjTTL;

	[CompilerGenerated]
	private readonly ObservableCollection<HostFamilyOption> KWKHxG1oOEM;

	private HostFamilyOption BhdHxh0sONY;

	internal static object zmVu0AwmWN1DJoqtK4SN;

	public string CategoryName
	{
		[CompilerGenerated]
		get
		{
			return p9tHxvBcXbI;
		}
	}

	public ElementId CategoryId
	{
		[CompilerGenerated]
		get
		{
			return OpAHxBRjTTL;
		}
	}

	public ObservableCollection<HostFamilyOption> HostFamilies
	{
		[CompilerGenerated]
		get
		{
			return KWKHxG1oOEM;
		}
	}

	public HostFamilyOption SelectedFamily
	{
		get
		{
			return BhdHxh0sONY;
		}
		set
		{
			BhdHxh0sONY = value;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("SelectedFamily"));
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public CopyElementsFromLinkCategoryFamilyMapping(string string_1, ElementId elementId_1, List<HostFamilyOption> list_0)
	{
		p9tHxvBcXbI = string_1;
		OpAHxBRjTTL = elementId_1;
		KWKHxG1oOEM = new ObservableCollection<HostFamilyOption>(list_0);
		if (HostFamilies.Count > 0)
		{
			SelectedFamily = HostFamilies[0];
		}
	}

	internal static bool oXgQU9wm8WJ1WZDMBCZN()
	{
		return zmVu0AwmWN1DJoqtK4SN == null;
	}
}
