using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Management.Downgrade;

public class FamilyMappingItem : INotifyPropertyChanged
{
	[CompilerGenerated]
	private string vB5LcBY4HpL;

	private string C8OLcGj809J;

	[CompilerGenerated]
	private List<string> ahcLchqCZYi;

	private static object JD8JOXwIJRYKdiXF5OiD;

	public string SourceFamily
	{
		[CompilerGenerated]
		get
		{
			return vB5LcBY4HpL;
		}
		[CompilerGenerated]
		set
		{
			vB5LcBY4HpL = value;
		}
	}

	public string DestFamily
	{
		get
		{
			return C8OLcGj809J;
		}
		set
		{
			C8OLcGj809J = value;
			hlcLcvt8EwR("DestFamily");
		}
	}

	public List<string> AvailableFamilies
	{
		[CompilerGenerated]
		get
		{
			return ahcLchqCZYi;
		}
		[CompilerGenerated]
		set
		{
			ahcLchqCZYi = value;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void hlcLcvt8EwR([CallerMemberName] string name = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}

	internal static bool JJxF8RwIDeXKTyXMurYW()
	{
		return JD8JOXwIJRYKdiXF5OiD == null;
	}
}
