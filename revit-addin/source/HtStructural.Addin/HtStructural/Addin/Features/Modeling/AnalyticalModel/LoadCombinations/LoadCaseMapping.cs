using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LoadCombinations;

public class LoadCaseMapping : INotifyPropertyChanged
{
	private string umhmF7Lodge;

	private string uuMmFO5CYhu;

	private LoadCategoryDefinition c8kmFqpyQHE;

	internal static object AXjKT36Q4ZVrcwRmd5Dq;

	public string Name
	{
		get
		{
			return umhmF7Lodge;
		}
		set
		{
			umhmF7Lodge = value;
			OnPropertyChanged("Name");
		}
	}

	public string Nature
	{
		get
		{
			return uuMmFO5CYhu;
		}
		set
		{
			uuMmFO5CYhu = value;
			OnPropertyChanged("Nature");
		}
	}

	public LoadCategoryDefinition CategoryDef
	{
		get
		{
			return c8kmFqpyQHE;
		}
		set
		{
			c8kmFqpyQHE = value;
			OnPropertyChanged("CategoryDef");
			OnPropertyChanged("LoadCategory");
			OnPropertyChanged("IsUnmapped");
		}
	}

	public string LoadCategory
	{
		get
		{
			LoadCategoryDefinition loadCategoryDefinition2 = c8kmFqpyQHE;
			object obj;
			if (loadCategoryDefinition2 == null)
			{
				obj = null;
			}
			else
			{
				obj = loadCategoryDefinition2.Key;
				if (obj != null)
				{
					goto IL_001c;
				}
			}
			obj = "NONE";
			goto IL_001c;
			IL_001c:
			return (string)obj;
		}
	}

	public bool IsUnmapped
	{
		get
		{
			if (c8kmFqpyQHE != null)
			{
				return c8kmFqpyQHE.IsNone;
			}
			return true;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool TIZTLO6Qo6aQ7I0r5TX1()
	{
		return AXjKT36Q4ZVrcwRmd5Dq == null;
	}
}
