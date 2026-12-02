using System;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Beam.MainV2;

public class BeamQuickLayoutLevelItemV2 : ObservableObject
{
	[CompilerGenerated]
	private string JWrnkeL7YYX;

	[CompilerGenerated]
	private ObservableCollection<BeamQuickLayoutGroupItemV2> iuynkleJDSy = new ObservableCollection<BeamQuickLayoutGroupItemV2>();

	[CompilerGenerated]
	private Action rpTnkMd51rn;

	private bool fQqnk9kaoo4;

	private bool uAmnkxY40fv = true;

	internal static object nCKEtshz8NxvxPH0UsYm;

	public string LevelName
	{
		[CompilerGenerated]
		get
		{
			return JWrnkeL7YYX;
		}
		[CompilerGenerated]
		set
		{
			JWrnkeL7YYX = value;
		}
	}

	public ObservableCollection<BeamQuickLayoutGroupItemV2> Groups
	{
		[CompilerGenerated]
		get
		{
			return iuynkleJDSy;
		}
		[CompilerGenerated]
		set
		{
			iuynkleJDSy = value;
		}
	}

	internal Action SelectionChangedCallback
	{
		[CompilerGenerated]
		get
		{
			return rpTnkMd51rn;
		}
		[CompilerGenerated]
		set
		{
			rpTnkMd51rn = value;
		}
	}

	public bool IsSelected
	{
		get
		{
			return fQqnk9kaoo4;
		}
		set
		{
			if (fQqnk9kaoo4 == value)
			{
				return;
			}
			fQqnk9kaoo4 = value;
			foreach (BeamQuickLayoutGroupItemV2 group in Groups)
			{
				group.IsSelected = value;
			}
			OnPropertyChanged("IsSelected");
			SelectionChangedCallback?.Invoke();
		}
	}

	public bool IsExpanded
	{
		get
		{
			return uAmnkxY40fv;
		}
		set
		{
			uAmnkxY40fv = value;
			OnPropertyChanged("IsExpanded");
		}
	}

	internal static bool cikb3Ahz5rZLi0PEJqHD()
	{
		return nCKEtshz8NxvxPH0UsYm == null;
	}
}
