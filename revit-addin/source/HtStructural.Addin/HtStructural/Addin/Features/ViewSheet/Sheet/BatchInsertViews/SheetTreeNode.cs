using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Windows;

namespace HtStructural.Addin.Features.ViewSheet.Sheet.BatchInsertViews;

using View = Autodesk.Revit.DB.View;
using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public class SheetTreeNode : INotifyPropertyChanged
{
	[CompilerGenerated]
	private string YeVnV0tCiei;

	[CompilerGenerated]
	private string NHKnV2uN96t;

	[CompilerGenerated]
	private NodeType Xr7nVfQbpaS;

	[CompilerGenerated]
	private ViewSheet vSMnVI21LUX;

	[CompilerGenerated]
	private View XYDnVyFpHAL;

	[CompilerGenerated]
	private ElementId RsynVS0lWoW;

	[CompilerGenerated]
	private ElementId feQnVWYLlgy;

	private string CJ9nV8Z4WWU;

	private string GLMnV5sUMGQ;

	private ObservableCollection<SheetTreeNode> w5XnVuaxUAk = new ObservableCollection<SheetTreeNode>();

	private bool XA8nV1PZicR = true;

	private bool f7wnV7QX5dS;

	internal static object wc5JPOhgaXZFmkrnjfrs;

	public string Id
	{
		[CompilerGenerated]
		get
		{
			return YeVnV0tCiei;
		}
		[CompilerGenerated]
		set
		{
			YeVnV0tCiei = value;
		}
	}

	public string DisplayName
	{
		[CompilerGenerated]
		get
		{
			return NHKnV2uN96t;
		}
		[CompilerGenerated]
		set
		{
			NHKnV2uN96t = value;
		}
	}

	public NodeType Type
	{
		[CompilerGenerated]
		get
		{
			return Xr7nVfQbpaS;
		}
		[CompilerGenerated]
		set
		{
			Xr7nVfQbpaS = value;
		}
	}

	public ViewSheet Sheet
	{
		[CompilerGenerated]
		get
		{
			return vSMnVI21LUX;
		}
		[CompilerGenerated]
		set
		{
			vSMnVI21LUX = value;
		}
	}

	public View View
	{
		[CompilerGenerated]
		get
		{
			return XYDnVyFpHAL;
		}
		[CompilerGenerated]
		set
		{
			XYDnVyFpHAL = value;
		}
	}

	public ElementId TemplateSheetId
	{
		[CompilerGenerated]
		get
		{
			return RsynVS0lWoW;
		}
		[CompilerGenerated]
		set
		{
			RsynVS0lWoW = value;
		}
	}

	public ElementId ParentSheetId
	{
		[CompilerGenerated]
		get
		{
			return feQnVWYLlgy;
		}
		[CompilerGenerated]
		set
		{
			feQnVWYLlgy = value;
		}
	}

	public string SheetNumber
	{
		get
		{
			return CJ9nV8Z4WWU;
		}
		set
		{
			CJ9nV8Z4WWU = value;
			NcqnVXCv7rp("SheetNumber");
		}
	}

	public string SheetName
	{
		get
		{
			return GLMnV5sUMGQ;
		}
		set
		{
			GLMnV5sUMGQ = value;
			NcqnVXCv7rp("SheetName");
		}
	}

	public ObservableCollection<SheetTreeNode> Children
	{
		get
		{
			return w5XnVuaxUAk;
		}
		set
		{
			w5XnVuaxUAk = value;
			NcqnVXCv7rp("Children");
		}
	}

	public bool IsExpanded
	{
		get
		{
			return XA8nV1PZicR;
		}
		set
		{
			XA8nV1PZicR = value;
			NcqnVXCv7rp("IsExpanded");
		}
	}

	public bool HasExistingViews
	{
		get
		{
			return f7wnV7QX5dS;
		}
		set
		{
			f7wnV7QX5dS = value;
			NcqnVXCv7rp("HasExistingViews");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void NcqnVXCv7rp(string string_4)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string_4));
	}

	internal static bool Ha2y7dhgKQ1NpplYZSUx()
	{
		return wc5JPOhgaXZFmkrnjfrs == null;
	}
}
