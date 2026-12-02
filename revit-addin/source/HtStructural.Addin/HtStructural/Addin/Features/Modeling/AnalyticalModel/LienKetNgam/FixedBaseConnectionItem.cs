using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetNgam;

public sealed class FixedBaseConnectionItem : INotifyPropertyChanged
{
	private string jIKxfEOFw4a;

	private string Rslxf4xaHL9;

	private string G3CxfoWNP4X;

	private bool EkaxfkM3iH7;

	private FixedBaseDesignInput fgyxfA5YdHB;

	private FixedBaseDesignResult hskxfFdghsO;

	private FixedBaseComboForce KEMxfYOVjeD;

	private ObservableCollection<FixedBaseComboForce> EUxxfd7vPik = new ObservableCollection<FixedBaseComboForce>();

	private static object qEuvcs6jlZq1cM7eZuC4;

	public string ConnectionId
	{
		get
		{
			return jIKxfEOFw4a;
		}
		set
		{
			jIKxfEOFw4a = value;
			thvxfKmNqCx("ConnectionId");
		}
	}

	public string ColumnName
	{
		get
		{
			return Rslxf4xaHL9;
		}
		set
		{
			Rslxf4xaHL9 = value;
			thvxfKmNqCx("ColumnName");
		}
	}

	public string Story
	{
		get
		{
			return G3CxfoWNP4X;
		}
		set
		{
			G3CxfoWNP4X = value;
			thvxfKmNqCx("Story");
		}
	}

	public bool IsSelected
	{
		get
		{
			return EkaxfkM3iH7;
		}
		set
		{
			EkaxfkM3iH7 = value;
			thvxfKmNqCx("IsSelected");
		}
	}

	public FixedBaseDesignInput Input
	{
		get
		{
			return fgyxfA5YdHB;
		}
		set
		{
			fgyxfA5YdHB = value;
			thvxfKmNqCx("Input");
		}
	}

	public FixedBaseDesignResult Output
	{
		get
		{
			return hskxfFdghsO;
		}
		set
		{
			hskxfFdghsO = value;
			thvxfKmNqCx("Output");
			thvxfKmNqCx("OverallStatusText");
		}
	}

	public FixedBaseComboForce CurrentForce
	{
		get
		{
			return KEMxfYOVjeD;
		}
		set
		{
			KEMxfYOVjeD = value;
			thvxfKmNqCx("CurrentForce");
		}
	}

	public ObservableCollection<FixedBaseComboForce> AllCombos
	{
		get
		{
			FixedBaseDesignInput input = Input;
			object obj;
			if (input != null)
			{
				obj = input.Combos;
				if (obj != null)
				{
					goto IL_001c;
				}
			}
			else
			{
				obj = null;
			}
			obj = EUxxfd7vPik;
			goto IL_001c;
			IL_001c:
			return (ObservableCollection<FixedBaseComboForce>)obj;
		}
		set
		{
			EUxxfd7vPik = value;
		}
	}

	public string OverallStatusText
	{
		get
		{
			if (Output != null)
			{
				if (Output.OverallState == FixedBaseCheckState.Pass)
				{
					return "ĐẠT";
				}
				if (Output.OverallState != FixedBaseCheckState.Fail)
				{
					return "CẢNH BÁO";
				}
				return "FAIL";
			}
			return "Chưa tính";
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	private void thvxfKmNqCx([CallerMemberName] string propName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	internal static bool EfjI3r6jMKIwhH83IHbt()
	{
		return qEuvcs6jlZq1cM7eZuC4 == null;
	}
}
