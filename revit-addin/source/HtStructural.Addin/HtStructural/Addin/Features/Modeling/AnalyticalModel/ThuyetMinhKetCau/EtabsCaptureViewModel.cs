using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ThuyetMinhKetCau;

public class EtabsCaptureViewModel : INotifyPropertyChanged
{
	[CompilerGenerated]
	private readonly ObservableCollection<CapturedImageItem> YyDmXfxgVqj = new ObservableCollection<CapturedImageItem>();

	private static object WoeaJf6vFERr7YkmxA77;

	public ObservableCollection<CapturedImageItem> DanhSachAnhDaChup
	{
		[CompilerGenerated]
		get
		{
			return YyDmXfxgVqj;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public void RTkmXX3AhTd(string string_0, string string_1)
	{
		DanhSachAnhDaChup.Add(new CapturedImageItem
		{
			TenHienThi = string_0,
			ImagePath = string_1
		});
	}

	public void W6kmX0DMyh1(EtabsReportConnector etabsReportConnector_0)
	{
	}

	protected void Uj2mX267f7p([CallerMemberName] string p = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(p));
	}

	internal static bool KDN9ZV6vYXgaw44yUOe2()
	{
		return WoeaJf6vFERr7YkmxA77 == null;
	}
}
