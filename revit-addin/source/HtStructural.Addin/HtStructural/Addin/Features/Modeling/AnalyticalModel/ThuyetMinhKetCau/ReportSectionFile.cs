using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ThuyetMinhKetCau;

public class ReportSectionFile : INotifyPropertyChanged
{
	private bool PJPm28Zk66F;

	private string C3Pm25eLcnH;

	[CompilerGenerated]
	private string gjhm2uGl9iX;

	[CompilerGenerated]
	private string jvRm21Lswop;

	internal static object ssStHV6BGY0ZO47EIb00;

	public string SectionId
	{
		[CompilerGenerated]
		get
		{
			return gjhm2uGl9iX;
		}
		[CompilerGenerated]
		set
		{
			gjhm2uGl9iX = value;
		}
	}

	public string SectionName
	{
		[CompilerGenerated]
		get
		{
			return jvRm21Lswop;
		}
		[CompilerGenerated]
		set
		{
			jvRm21Lswop = value;
		}
	}

	public string FilePath
	{
		get
		{
			return C3Pm25eLcnH;
		}
		set
		{
			C3Pm25eLcnH = value;
			pVUm2W34POO("FilePath");
		}
	}

	public bool IsLandscape
	{
		get
		{
			return PJPm28Zk66F;
		}
		set
		{
			PJPm28Zk66F = value;
			pVUm2W34POO("IsLandscape");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void pVUm2W34POO([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool XRHxNh6BhboRFof01g6P()
	{
		return ssStHV6BGY0ZO47EIb00 == null;
	}
}
