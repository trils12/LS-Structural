using System;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LucDocQuyDoi;

public class ProjectInfo : SeismicObservableBase
{
	private string kD9NcgGpMDZ = "Dự án công trình";

	private string EduNcaWblR1 = "Kết cấu thân";

	private string NGMNcK9c3kZ = "Hà Nội";

	private string v6HNcE8H3WK = "Kỹ sư thiết kế";

	private string YdMNc4hGa93 = "Chủ trì kết cấu";

	private string wpANco7RW22 = DateTime.Now.ToString("yyyy-MM-dd");

	private static object RGiuuE6KSmujUxrnxcB7;

	public string ProjectName
	{
		get
		{
			return kD9NcgGpMDZ;
		}
		set
		{
			Set(ref kD9NcgGpMDZ, value, "ProjectName");
		}
	}

	public string ItemName
	{
		get
		{
			return EduNcaWblR1;
		}
		set
		{
			Set(ref EduNcaWblR1, value, "ItemName");
		}
	}

	public string Address
	{
		get
		{
			return NGMNcK9c3kZ;
		}
		set
		{
			Set(ref NGMNcK9c3kZ, value, "Address");
		}
	}

	public string Designer
	{
		get
		{
			return v6HNcE8H3WK;
		}
		set
		{
			Set(ref v6HNcE8H3WK, value, "Designer");
		}
	}

	public string Checker
	{
		get
		{
			return YdMNc4hGa93;
		}
		set
		{
			Set(ref YdMNc4hGa93, value, "Checker");
		}
	}

	public string Date
	{
		get
		{
			return wpANco7RW22;
		}
		set
		{
			Set(ref wpANco7RW22, value, "Date");
		}
	}

	internal static bool xgKQCn6KWubsB9bPQokh()
	{
		return RGiuuE6KSmujUxrnxcB7 == null;
	}
}
