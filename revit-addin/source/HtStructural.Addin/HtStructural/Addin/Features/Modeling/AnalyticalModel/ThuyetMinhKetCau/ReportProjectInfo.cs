using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ThuyetMinhKetCau;

public class ReportProjectInfo : INotifyPropertyChanged
{
	private string nnYm2PA9Ft2 = "";

	private string w93m2RIB0LZ = "";

	private string m5mm2Jr8xFE = "";

	private string wSPm2DjSlfM = "";

	private string nhkm2bA0e2y = "";

	private string PuLm2vsSQ40 = "";

	private DateTime F4pm2Bo21yd = DateTime.Today;

	private string cOom2GyhjHe = "";

	private string BPcm2hJc211 = "";

	private double N0Lm2wvmE98 = 20.0;

	private double OKpm2QQakRF = 20.0;

	private double LrOm26POINn = 20.0;

	private double yQIm2rfUiXU;

	private bool jIcm2X93SCm = true;

	private string dXEm20oj73T = "";

	[CompilerGenerated]
	private ObservableCollection<ReportSectionFile> M3wm22VYcN2 = new ObservableCollection<ReportSectionFile>();

	private bool wpkm2fp3Sgu;

	[CompilerGenerated]
	private ObservableCollection<TableOfContentsEntry> hXpm2Ithtj5 = new ObservableCollection<TableOfContentsEntry>();

	internal static object LwZBNQ6BbODgMQvH4PcH;

	public string TenCongTrinh
	{
		get
		{
			return nnYm2PA9Ft2;
		}
		set
		{
			nnYm2PA9Ft2 = value ?? "";
			nQIm2ZHZxNb("TenCongTrinh");
		}
	}

	public string DiaDiem
	{
		get
		{
			return w93m2RIB0LZ;
		}
		set
		{
			w93m2RIB0LZ = value ?? "";
			nQIm2ZHZxNb("DiaDiem");
		}
	}

	public string ChuDauTu
	{
		get
		{
			return m5mm2Jr8xFE;
		}
		set
		{
			m5mm2Jr8xFE = value ?? "";
			nQIm2ZHZxNb("ChuDauTu");
		}
	}

	public string DonViThietKe
	{
		get
		{
			return wSPm2DjSlfM;
		}
		set
		{
			wSPm2DjSlfM = value ?? "";
			nQIm2ZHZxNb("DonViThietKe");
		}
	}

	public string NguoiLap
	{
		get
		{
			return nhkm2bA0e2y;
		}
		set
		{
			nhkm2bA0e2y = value ?? "";
			nQIm2ZHZxNb("NguoiLap");
		}
	}

	public string NguoiKiemTra
	{
		get
		{
			return PuLm2vsSQ40;
		}
		set
		{
			PuLm2vsSQ40 = value ?? "";
			nQIm2ZHZxNb("NguoiKiemTra");
		}
	}

	public DateTime NgayThang
	{
		get
		{
			return F4pm2Bo21yd;
		}
		set
		{
			F4pm2Bo21yd = value;
			nQIm2ZHZxNb("NgayThang");
		}
	}

	public string LogoPath
	{
		get
		{
			return cOom2GyhjHe;
		}
		set
		{
			cOom2GyhjHe = value ?? "";
			nQIm2ZHZxNb("LogoPath");
		}
	}

	public string OutputFolder
	{
		get
		{
			return BPcm2hJc211;
		}
		set
		{
			BPcm2hJc211 = value ?? "";
			nQIm2ZHZxNb("OutputFolder");
		}
	}

	public string ImageFolder
	{
		get
		{
			return dXEm20oj73T;
		}
		set
		{
			dXEm20oj73T = value ?? "";
			nQIm2ZHZxNb("ImageFolder");
		}
	}

	public double MarginTop
	{
		get
		{
			return N0Lm2wvmE98;
		}
		set
		{
			N0Lm2wvmE98 = Math.Max(0.0, value);
			nQIm2ZHZxNb("MarginTop");
		}
	}

	public double MarginBottom
	{
		get
		{
			return OKpm2QQakRF;
		}
		set
		{
			OKpm2QQakRF = Math.Max(0.0, value);
			nQIm2ZHZxNb("MarginBottom");
		}
	}

	public double MarginLeft
	{
		get
		{
			return LrOm26POINn;
		}
		set
		{
			LrOm26POINn = Math.Max(0.0, value);
			nQIm2ZHZxNb("MarginLeft");
		}
	}

	public double MarginRight
	{
		get
		{
			return yQIm2rfUiXU;
		}
		set
		{
			yQIm2rfUiXU = Math.Max(0.0, value);
			nQIm2ZHZxNb("MarginRight");
		}
	}

	public ObservableCollection<ReportSectionFile> HtmlMappings
	{
		[CompilerGenerated]
		get
		{
			return M3wm22VYcN2;
		}
		[CompilerGenerated]
		set
		{
			M3wm22VYcN2 = value;
		}
	}

	public bool UseCustomTOC
	{
		get
		{
			return wpkm2fp3Sgu;
		}
		set
		{
			wpkm2fp3Sgu = value;
			nQIm2ZHZxNb("UseCustomTOC");
		}
	}

	public ObservableCollection<TableOfContentsEntry> CustomTOC
	{
		[CompilerGenerated]
		get
		{
			return hXpm2Ithtj5;
		}
		[CompilerGenerated]
		set
		{
			hXpm2Ithtj5 = value;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void nQIm2ZHZxNb([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool dFcgmT6Bv5rSnGhod1P2()
	{
		return LwZBNQ6BbODgMQvH4PcH == null;
	}
}
