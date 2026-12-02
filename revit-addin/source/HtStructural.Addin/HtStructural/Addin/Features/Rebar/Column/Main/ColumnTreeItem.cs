using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Models;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Column.Main;

public class ColumnTreeItem : ObservableObject
{
	private string KfPnXN7ZyC3;

	[CompilerGenerated]
	private string LM6nXcDgfyF = "";

	[CompilerGenerated]
	private string l6QnXTsKa6m = "";

	[CompilerGenerated]
	private string pcrnX3kThKp = "";

	[CompilerGenerated]
	private string CSpnXZAxBnY = "";

	private string cVQnXPA6nXh;

	[CompilerGenerated]
	private object PXsnXRYEOhf;

	[CompilerGenerated]
	private ColumnTreeItemType fCfnXJsOonB;

	private bool unwnXDcg3xU = true;

	private bool trwnXbQDwAl;

	[CompilerGenerated]
	private ObservableCollection<ColumnTreeItem> V8xnXvmTv9B = new ObservableCollection<ColumnTreeItem>();

	internal static object bH2siWhFxhr5PkyQDS4C;

	public string Header
	{
		get
		{
			return KfPnXN7ZyC3;
		}
		set
		{
			KfPnXN7ZyC3 = value;
			OnPropertyChanged("Header");
		}
	}

	public string Col1
	{
		[CompilerGenerated]
		get
		{
			return LM6nXcDgfyF;
		}
		[CompilerGenerated]
		set
		{
			LM6nXcDgfyF = value;
		}
	}

	public string Col2
	{
		[CompilerGenerated]
		get
		{
			return l6QnXTsKa6m;
		}
		[CompilerGenerated]
		set
		{
			l6QnXTsKa6m = value;
		}
	}

	public string Col3
	{
		[CompilerGenerated]
		get
		{
			return pcrnX3kThKp;
		}
		[CompilerGenerated]
		set
		{
			pcrnX3kThKp = value;
		}
	}

	public string Col4
	{
		[CompilerGenerated]
		get
		{
			return CSpnXZAxBnY;
		}
		[CompilerGenerated]
		set
		{
			CSpnXZAxBnY = value;
		}
	}

	public string Description
	{
		get
		{
			return cVQnXPA6nXh;
		}
		set
		{
			cVQnXPA6nXh = value;
			OnPropertyChanged("Description");
		}
	}

	public object Tag
	{
		[CompilerGenerated]
		get
		{
			return PXsnXRYEOhf;
		}
		[CompilerGenerated]
		set
		{
			PXsnXRYEOhf = value;
		}
	}

	public ColumnTreeItemType ItemType
	{
		[CompilerGenerated]
		get
		{
			return fCfnXJsOonB;
		}
		[CompilerGenerated]
		set
		{
			fCfnXJsOonB = value;
		}
	}

	public bool IsExpanded
	{
		get
		{
			return unwnXDcg3xU;
		}
		set
		{
			unwnXDcg3xU = value;
			OnPropertyChanged("IsExpanded");
		}
	}

	public bool IsSelected
	{
		get
		{
			return trwnXbQDwAl;
		}
		set
		{
			trwnXbQDwAl = value;
			OnPropertyChanged("IsSelected");
		}
	}

	public ObservableCollection<ColumnTreeItem> Children
	{
		[CompilerGenerated]
		get
		{
			return V8xnXvmTv9B;
		}
		[CompilerGenerated]
		set
		{
			V8xnXvmTv9B = value;
		}
	}

	internal static bool TOKuathFmLktQWsN8CPI()
	{
		return bH2siWhFxhr5PkyQDS4C == null;
	}
}
