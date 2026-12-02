using System;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Foundation.BoredPile;

public abstract class BoredPilePreviewElement : ObservableObject
{
	private bool h68C7FYiSY6;

	private double FC7C7YcII20 = 1.0;

	[CompilerGenerated]
	private string NefC7dhPE8r = Guid.NewGuid().ToString("N");

	[CompilerGenerated]
	private string xEOC7pyKbjB = "";

	[CompilerGenerated]
	private string leMC7tkM6u3 = "";

	private static object eFxl52wY7cno0NGCYv1E;

	public string Id
	{
		[CompilerGenerated]
		get
		{
			return NefC7dhPE8r;
		}
		[CompilerGenerated]
		set
		{
			NefC7dhPE8r = value;
		}
	}

	public string GroupKey
	{
		[CompilerGenerated]
		get
		{
			return xEOC7pyKbjB;
		}
		[CompilerGenerated]
		set
		{
			xEOC7pyKbjB = value;
		}
	}

	public string Category
	{
		[CompilerGenerated]
		get
		{
			return leMC7tkM6u3;
		}
		[CompilerGenerated]
		set
		{
			leMC7tkM6u3 = value;
		}
	}

	public bool IsSelected
	{
		get
		{
			return h68C7FYiSY6;
		}
		set
		{
			h68C7FYiSY6 = value;
			OnPropertyChanged("IsSelected");
		}
	}

	public double Opacity
	{
		get
		{
			return FC7C7YcII20;
		}
		set
		{
			FC7C7YcII20 = value;
			OnPropertyChanged("Opacity");
		}
	}

	internal static bool v1lh9RwYOOZE9VbL4qN7()
	{
		return eFxl52wY7cno0NGCYv1E == null;
	}
}
