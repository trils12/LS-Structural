using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Parameter.ParameterManager;

public class SharedParameterGroupItem : INotifyPropertyChanged
{
	private bool QZJUvfx24d6;

	private string y99UvIjR8Qh;

	[CompilerGenerated]
	private List<ProjectParameterItem> L0yUvy4NV1f = new List<ProjectParameterItem>();

	private static object YEsVkRwbXSUCULDvywsa;

	public bool IsSelected
	{
		get
		{
			return QZJUvfx24d6;
		}
		set
		{
			QZJUvfx24d6 = value;
			U7wUv2woodc("IsSelected");
		}
	}

	public string GroupName
	{
		get
		{
			return y99UvIjR8Qh;
		}
		set
		{
			y99UvIjR8Qh = value;
			U7wUv2woodc("GroupName");
		}
	}

	public List<ProjectParameterItem> Definitions
	{
		[CompilerGenerated]
		get
		{
			return L0yUvy4NV1f;
		}
		[CompilerGenerated]
		set
		{
			L0yUvy4NV1f = value;
		}
	}

	public int ParamCount => Definitions.Count;

	public event PropertyChangedEventHandler PropertyChanged;

	protected void U7wUv2woodc([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool v2vAlVwb0GVPHQIQ0Y4Y()
	{
		return YEsVkRwbXSUCULDvywsa == null;
	}
}
