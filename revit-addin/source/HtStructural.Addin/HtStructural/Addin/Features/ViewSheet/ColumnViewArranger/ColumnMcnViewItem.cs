using System.ComponentModel;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.ViewSheet.ColumnViewArranger;

public class ColumnMcnViewItem : INotifyPropertyChanged
{
	[CompilerGenerated]
	private ColumnViewSizeInfo N5IUpgnbqoI;

	[CompilerGenerated]
	private string drGUpaTvWBe;

	private string oFXUpKWvHGf;

	private static object ywVMdpwreT4uwCQdGqJo;

	public ColumnViewSizeInfo ViewInfo
	{
		[CompilerGenerated]
		get
		{
			return N5IUpgnbqoI;
		}
		[CompilerGenerated]
		set
		{
			N5IUpgnbqoI = value;
		}
	}

	public ElementId Id => ViewInfo?.Id;

	public string Name
	{
		get
		{
			ColumnViewSizeInfo viewInfo = ViewInfo;
			object obj;
			if (viewInfo != null)
			{
				obj = viewInfo.Name;
				if (obj != null)
				{
					goto IL_001d;
				}
			}
			else
			{
				obj = null;
			}
			obj = string.Empty;
			goto IL_001d;
			IL_001d:
			return (string)obj;
		}
	}

	public string Level
	{
		[CompilerGenerated]
		get
		{
			return drGUpaTvWBe;
		}
		[CompilerGenerated]
		set
		{
			drGUpaTvWBe = value;
		}
	}

	public string Status
	{
		get
		{
			return oFXUpKWvHGf;
		}
		set
		{
			oFXUpKWvHGf = value;
			NQrUpqGhaS4("Status");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void NQrUpqGhaS4([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool hmWCJywrlLKTrhQEL9mq()
	{
		return ywVMdpwreT4uwCQdGqJo == null;
	}
}
