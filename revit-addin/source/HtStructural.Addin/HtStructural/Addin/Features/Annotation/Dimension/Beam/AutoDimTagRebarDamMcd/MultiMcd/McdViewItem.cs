using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Annotation.Dimension.Beam.AutoDimTagRebarDamMcd.MultiMcd;

public class McdViewItem : ObservableObject
{
	[CompilerGenerated]
	private View moCUKBTcADv;

	private bool s8EUKGhuCGT = true;

	[CompilerGenerated]
	private bool FYYUKhO3h30;

	[CompilerGenerated]
	private string x4gUKwP1IIn;

	[CompilerGenerated]
	private string t1BUKQyK9vV;

	internal static object CFxSrLwwFTMFmjRJYAu7;

	public View View
	{
		[CompilerGenerated]
		get
		{
			return moCUKBTcADv;
		}
		[CompilerGenerated]
		set
		{
			moCUKBTcADv = value;
		}
	}

	public string Name => View?.Name;

	public bool IsSelected
	{
		get
		{
			return s8EUKGhuCGT;
		}
		set
		{
			s8EUKGhuCGT = value;
			OnPropertyChanged("IsSelected");
		}
	}

	public bool IsOnSheet
	{
		[CompilerGenerated]
		get
		{
			return FYYUKhO3h30;
		}
		[CompilerGenerated]
		set
		{
			FYYUKhO3h30 = value;
		}
	}

	public string SheetNumber
	{
		[CompilerGenerated]
		get
		{
			return x4gUKwP1IIn;
		}
		[CompilerGenerated]
		set
		{
			x4gUKwP1IIn = value;
		}
	}

	public string SelectedConfigName
	{
		[CompilerGenerated]
		get
		{
			return t1BUKQyK9vV;
		}
		[CompilerGenerated]
		set
		{
			t1BUKQyK9vV = value;
		}
	}

	public string GroupName
	{
		get
		{
			if (View?.ViewTemplateId != null && View.ViewTemplateId != ElementId.InvalidElementId)
			{
				Element element = View.Document.GetElement(View.ViewTemplateId);
				if (element != null)
				{
					return element.Name;
				}
			}
			return "Không có Template";
		}
	}

	internal static bool FuWaKqwwYOh4oQyJ9wwf()
	{
		return CFxSrLwwFTMFmjRJYAu7 == null;
	}
}
