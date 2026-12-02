using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AutocadModel.CadToEtabs;

public class CadElementItem : INotifyPropertyChanged
{
	[CompilerGenerated]
	private CadElementType Uh0c6sRCI21;

	[CompilerGenerated]
	private string WBCc6HC9T9j;

	[CompilerGenerated]
	private string vdPc6UaW8iF;

	[CompilerGenerated]
	private double Xysc6LrZdkb;

	[CompilerGenerated]
	private double zQic6CpkxUx;

	[CompilerGenerated]
	private double Pv5c6ifEosc;

	[CompilerGenerated]
	private double TyVc6e1xFlX;

	[CompilerGenerated]
	private double Jjqc6lfcKIP;

	[CompilerGenerated]
	private double Gyuc6MqCPKd;

	[CompilerGenerated]
	private double[] oFbc69sjsdH;

	[CompilerGenerated]
	private double[] vAic6xgbEJW;

	internal static object cLFtxUrnUwxxbbAgBxfQ;

	public CadElementType Type
	{
		[CompilerGenerated]
		get
		{
			return Uh0c6sRCI21;
		}
		[CompilerGenerated]
		set
		{
			Uh0c6sRCI21 = value;
		}
	}

	public string Layer
	{
		[CompilerGenerated]
		get
		{
			return WBCc6HC9T9j;
		}
		[CompilerGenerated]
		set
		{
			WBCc6HC9T9j = value;
		}
	}

	public string FloorStory
	{
		[CompilerGenerated]
		get
		{
			return vdPc6UaW8iF;
		}
		[CompilerGenerated]
		set
		{
			vdPc6UaW8iF = value;
		}
	}

	public double SectionWidth
	{
		[CompilerGenerated]
		get
		{
			return Xysc6LrZdkb;
		}
		[CompilerGenerated]
		set
		{
			Xysc6LrZdkb = value;
		}
	}

	public double SectionHeight
	{
		[CompilerGenerated]
		get
		{
			return zQic6CpkxUx;
		}
		[CompilerGenerated]
		set
		{
			zQic6CpkxUx = value;
		}
	}

	public double X1
	{
		[CompilerGenerated]
		get
		{
			return Pv5c6ifEosc;
		}
		[CompilerGenerated]
		set
		{
			Pv5c6ifEosc = value;
		}
	}

	public double Y1
	{
		[CompilerGenerated]
		get
		{
			return TyVc6e1xFlX;
		}
		[CompilerGenerated]
		set
		{
			TyVc6e1xFlX = value;
		}
	}

	public double X2
	{
		[CompilerGenerated]
		get
		{
			return Jjqc6lfcKIP;
		}
		[CompilerGenerated]
		set
		{
			Jjqc6lfcKIP = value;
		}
	}

	public double Y2
	{
		[CompilerGenerated]
		get
		{
			return Gyuc6MqCPKd;
		}
		[CompilerGenerated]
		set
		{
			Gyuc6MqCPKd = value;
		}
	}

	public double[] PolyX
	{
		[CompilerGenerated]
		get
		{
			return oFbc69sjsdH;
		}
		[CompilerGenerated]
		set
		{
			oFbc69sjsdH = value;
		}
	}

	public double[] PolyY
	{
		[CompilerGenerated]
		get
		{
			return vAic6xgbEJW;
		}
		[CompilerGenerated]
		set
		{
			vAic6xgbEJW = value;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void kvUc6nXExap([CallerMemberName] string prop = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
	}

	internal static bool fWqd7trnLMmwUfXQN5GS()
	{
		return cLFtxUrnUwxxbbAgBxfQ == null;
	}
}
