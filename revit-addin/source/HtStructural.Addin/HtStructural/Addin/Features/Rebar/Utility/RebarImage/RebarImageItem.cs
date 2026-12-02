using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Media;
using Autodesk.Revit.DB.Structure;

namespace HtStructural.Addin.Features.Rebar.Utility.RebarImage;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public class RebarImageItem : INotifyPropertyChanged
{
	private bool W7BeVOo4rnp = true;

	private ImageSource FbveVqo3RMK;

	[CompilerGenerated]
	private string wd8eVgbx6qR = "0";

	[CompilerGenerated]
	private string IaheVa1DaIv = "d10";

	[CompilerGenerated]
	private string M2meVKIDFth = "";

	[CompilerGenerated]
	private int d36eVES1pTM;

	[CompilerGenerated]
	private string kBYeV4kU1dk = "Cần cập nhật";

	[CompilerGenerated]
	private string DQieVoDq2te = "Transparent";

	[CompilerGenerated]
	private string YmIeVkecgg9 = "";

	[CompilerGenerated]
	private string JYYeVASFYX7 = "";

	[CompilerGenerated]
	private List<Rebar> dcFeVFTI26Y = new List<Rebar>();

	[CompilerGenerated]
	private Rebar uAleVY4WrEc;

	[CompilerGenerated]
	private string DJfeVd93nek = "";

	internal static object zWSgfBQe06WfHj2Gp7Qi;

	public bool IsSelected
	{
		get
		{
			return W7BeVOo4rnp;
		}
		set
		{
			W7BeVOo4rnp = value;
			qrDeV7bZdZk("IsSelected");
		}
	}

	public ImageSource ShapeImage
	{
		get
		{
			return FbveVqo3RMK;
		}
		set
		{
			FbveVqo3RMK = value;
			qrDeV7bZdZk("ShapeImage");
		}
	}

	public string RebarNumber
	{
		[CompilerGenerated]
		get
		{
			return wd8eVgbx6qR;
		}
		[CompilerGenerated]
		set
		{
			wd8eVgbx6qR = value;
		}
	}

	public string Diameter
	{
		[CompilerGenerated]
		get
		{
			return IaheVa1DaIv;
		}
		[CompilerGenerated]
		set
		{
			IaheVa1DaIv = value;
		}
	}

	public string KichThuoc
	{
		[CompilerGenerated]
		get
		{
			return M2meVKIDFth;
		}
		[CompilerGenerated]
		set
		{
			M2meVKIDFth = value;
		}
	}

	public int Quantity
	{
		[CompilerGenerated]
		get
		{
			return d36eVES1pTM;
		}
		[CompilerGenerated]
		set
		{
			d36eVES1pTM = value;
		}
	}

	public string Status
	{
		[CompilerGenerated]
		get
		{
			return kBYeV4kU1dk;
		}
		[CompilerGenerated]
		set
		{
			kBYeV4kU1dk = value;
		}
	}

	public string RowColor
	{
		[CompilerGenerated]
		get
		{
			return DQieVoDq2te;
		}
		[CompilerGenerated]
		set
		{
			DQieVoDq2te = value;
		}
	}

	public string PartitionName
	{
		[CompilerGenerated]
		get
		{
			return YmIeVkecgg9;
		}
		[CompilerGenerated]
		set
		{
			YmIeVkecgg9 = value;
		}
	}

	public string HostMark
	{
		[CompilerGenerated]
		get
		{
			return JYYeVASFYX7;
		}
		[CompilerGenerated]
		set
		{
			JYYeVASFYX7 = value;
		}
	}

	public List<Rebar> Rebars
	{
		[CompilerGenerated]
		get
		{
			return dcFeVFTI26Y;
		}
		[CompilerGenerated]
		set
		{
			dcFeVFTI26Y = value;
		}
	}

	public Rebar RepresentativeRebar
	{
		[CompilerGenerated]
		get
		{
			return uAleVY4WrEc;
		}
		[CompilerGenerated]
		set
		{
			uAleVY4WrEc = value;
		}
	}

	public string Signature
	{
		[CompilerGenerated]
		get
		{
			return DJfeVd93nek;
		}
		[CompilerGenerated]
		set
		{
			DJfeVd93nek = value;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void qrDeV7bZdZk([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool jHuHEGQe2TDgrfqIE0Hk()
	{
		return zWSgfBQe06WfHj2Gp7Qi == null;
	}
}
