using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ThuyetMinhKetCau;

public class ReportModuleItem : INotifyPropertyChanged
{
	private bool BJfmrIgZsad;

	private ModuleStatus S86mryCJufK;

	[CompilerGenerated]
	private string kJ1mrSCMemt;

	[CompilerGenerated]
	private string zjQmrWaLBEX;

	[CompilerGenerated]
	private string QXtmr8cyvk5;

	internal static object AlFnOq6vr7KVQqlDKSPB;

	public string Id
	{
		[CompilerGenerated]
		get
		{
			return kJ1mrSCMemt;
		}
		[CompilerGenerated]
		set
		{
			kJ1mrSCMemt = value;
		}
	}

	public string TenHienThi
	{
		[CompilerGenerated]
		get
		{
			return zjQmrWaLBEX;
		}
		[CompilerGenerated]
		set
		{
			zjQmrWaLBEX = value;
		}
	}

	public string MoTa
	{
		[CompilerGenerated]
		get
		{
			return QXtmr8cyvk5;
		}
		[CompilerGenerated]
		set
		{
			QXtmr8cyvk5 = value;
		}
	}

	public bool IsEnabled
	{
		get
		{
			return BJfmrIgZsad;
		}
		set
		{
			BJfmrIgZsad = value;
			jr3mrfvjASb("IsEnabled");
		}
	}

	public ModuleStatus Status
	{
		get
		{
			return S86mryCJufK;
		}
		set
		{
			S86mryCJufK = value;
			jr3mrfvjASb("Status");
			jr3mrfvjASb("StatusText");
		}
	}

	public string StatusText => S86mryCJufK switch
	{
		ModuleStatus.Error => "Lỗi", 
		ModuleStatus.NotReady => "Chưa sẵn sàng", 
		ModuleStatus.Ready => "Sẵn sàng", 
		ModuleStatus.Exporting => "Đang xuất...", 
		ModuleStatus.Done => "Hoàn tất", 
		_ => "", 
	};

	public event PropertyChangedEventHandler PropertyChanged;

	protected void jr3mrfvjASb([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool zsaBru6vXau5DfhwomEV()
	{
		return AlFnOq6vr7KVQqlDKSPB == null;
	}
}
