using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class RobotSectionMapping : INotifyPropertyChanged
{
	private string Nqkm5FkIkBd;

	private bool cwom5Y5XZBD = true;

	private string KV7m5dYEu3J;

	[CompilerGenerated]
	private string tCSm5pee7Kb;

	[CompilerGenerated]
	private string r01m5tANRG5;

	[CompilerGenerated]
	private double S3Em5zIWxov;

	[CompilerGenerated]
	private double dItmuV04gbB;

	[CompilerGenerated]
	private int DgZmunlP9nI;

	internal static object o9ssB16G6Uv9mJl7aHgy;

	public string RevitSectionName
	{
		[CompilerGenerated]
		get
		{
			return tCSm5pee7Kb;
		}
		[CompilerGenerated]
		set
		{
			tCSm5pee7Kb = value;
		}
	}

	public string ShapeType
	{
		[CompilerGenerated]
		get
		{
			return r01m5tANRG5;
		}
		[CompilerGenerated]
		set
		{
			r01m5tANRG5 = value;
		}
	}

	public double WidthM
	{
		[CompilerGenerated]
		get
		{
			return S3Em5zIWxov;
		}
		[CompilerGenerated]
		set
		{
			S3Em5zIWxov = value;
		}
	}

	public double HeightM
	{
		[CompilerGenerated]
		get
		{
			return dItmuV04gbB;
		}
		[CompilerGenerated]
		set
		{
			dItmuV04gbB = value;
		}
	}

	public int UsageCount
	{
		[CompilerGenerated]
		get
		{
			return DgZmunlP9nI;
		}
		[CompilerGenerated]
		set
		{
			DgZmunlP9nI = value;
		}
	}

	public string RobotSectionName
	{
		get
		{
			return Nqkm5FkIkBd;
		}
		set
		{
			Nqkm5FkIkBd = value;
			L8Cm5ATXX9g("RobotSectionName");
		}
	}

	public bool IsSupported
	{
		get
		{
			return cwom5Y5XZBD;
		}
		set
		{
			cwom5Y5XZBD = value;
			L8Cm5ATXX9g("IsSupported");
		}
	}

	public string Status
	{
		get
		{
			return KV7m5dYEu3J;
		}
		set
		{
			KV7m5dYEu3J = value;
			L8Cm5ATXX9g("Status");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void L8Cm5ATXX9g([CallerMemberName] string propertyName = "")
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool FfNJNJ6Grd170wpJQNha()
	{
		return o9ssB16G6Uv9mJl7aHgy == null;
	}
}
