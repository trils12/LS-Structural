using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDon.Core.Models;

public class BatchFootingRow
{
	private static object wOBO026ns2DFsOZpBDfM;

	public string TenMong { get; set; } = "M1";

	public string Point { get; set; } = "";

	public double Bx_m { get; set; }

	public double By_m { get; set; }

	public double Cx_m { get; set; }

	public double Cy_m { get; set; }

	public double ex_m { get; set; }

	public double ey_m { get; set; }

	public double Hr_m { get; set; }

	public double a_m { get; set; }

	public double Df_m { get; set; }

	public double GammaTb { get; set; }

	public double Htn { get; set; }

	public double pq { get; set; }

	public double Rtc { get; set; }

	public double Phi { get; set; }

	public double cII { get; set; }

	public string MacBT { get; set; } = "";

	public double Rb { get; set; }

	public double Rbt { get; set; }

	public string MacThep { get; set; } = "";

	public double Rs { get; set; }

	public bool KTraDatNen { get; set; }

	public bool KTraXThung { get; set; }

	public bool KTraTruot { get; set; }

	public bool KTraLat { get; set; }

	public string ComboSLS { get; set; } = "";

	public string ComboULS { get; set; } = "";

	public double Nz_ULS { get; set; }

	public double Mx_ULS { get; set; }

	public double My_ULS { get; set; }

	public double Qx_ULS { get; set; }

	public double Qy_ULS { get; set; }

	public double Mx { get; set; }

	public double As_req_x { get; set; }

	public double Dia_x { get; set; }

	public double Spacing_x { get; set; }

	public double As_chon_x { get; set; }

	public double FS_x { get; set; }

	public double My { get; set; }

	public double As_req_y { get; set; }

	public double Dia_y { get; set; }

	public double Spacing_y { get; set; }

	public double As_chon_y { get; set; }

	public double FS_y { get; set; }

	public bool IsPass { get; set; } = true;

	public string FailedNotes { get; set; } = "";

	public double CriticalScore { get; set; }

	[JsonIgnore]
	public FootingResult FullResult { get; set; }

	internal static bool qJdsjo6nHvY1cPaenUYo()
	{
		return wOBO026ns2DFsOZpBDfM == null;
	}
}
