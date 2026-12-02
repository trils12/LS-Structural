using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Foundation.CoreFoundation;

public class FoundationSlabModel : ObservableObject
{
	private string PgTnIJbSXcd = "General";

	[CompilerGenerated]
	private ObservableCollection<FoundationItemModel> UPknIDWgfhk = new ObservableCollection<FoundationItemModel>();

	private FoundationItemModel DhBnIbGXCgc;

	private double jU2nIvDtQEh = 50.0;

	private double opJnIB2pG73 = 100.0;

	private double WZvnIGlw4F4 = 50.0;

	private string dT7nIhZMjSS = "";

	private string UbanIwBa6cW = "";

	private string xPBnIQHadJo = "Thép lớp trên";

	private string e86nI6wR8LZ = "Thép lớp dưới";

	private string inXnIrWELRm = "Thép gia cường";

	private string qDsnIXQ4phY = "Thép hông đứng";

	private string PQBnI0uqEFe = "Thép hông ngang";

	private string uQCnI2TPYeg = "Thép cấu tạo";

	[CompilerGenerated]
	private ObservableCollection<FoundationRebarSetting> HW2nIfU5xNt = new ObservableCollection<FoundationRebarSetting>();

	[CompilerGenerated]
	private ObservableCollection<FoundationRebarSetting> GdKnIIYswgW = new ObservableCollection<FoundationRebarSetting>();

	[CompilerGenerated]
	private ObservableCollection<FoundationReinforceZone> ln2nIyJdw6o = new ObservableCollection<FoundationReinforceZone>();

	[CompilerGenerated]
	private ObservableCollection<FoundationRebarSetting> a0GnISyLiYc = new ObservableCollection<FoundationRebarSetting>();

	[CompilerGenerated]
	private ObservableCollection<FoundationRebarSetting> iZfnIWsgIPR = new ObservableCollection<FoundationRebarSetting>
	{
		new FoundationRebarSetting
		{
			Diameter = "D12",
			Spacing = 200.0,
			BendLength = 200.0,
			BendEnabled = true,
			IsEnabled = true,
			Direction = "X"
		},
		new FoundationRebarSetting
		{
			Diameter = "D12",
			Spacing = 200.0,
			BendLength = 200.0,
			BendEnabled = true,
			IsEnabled = true,
			Direction = "Y"
		}
	};

	[CompilerGenerated]
	private ObservableCollection<FoundationChairSetting> slmnI8124Yl = new ObservableCollection<FoundationChairSetting>();

	[CompilerGenerated]
	private ObservableCollection<FoundationMeshLayerSetting> GHwnI5haHcm = new ObservableCollection<FoundationMeshLayerSetting>
	{
		new FoundationMeshLayerSetting
		{
			IsEnabled = false,
			LayerQuantity = 1,
			WingLayerQuantity = 2,
			DeepLayerQuantity = 3,
			DiameterX = "D12",
			DiameterY = "D12",
			Spacing = 200.0
		}
	};

	[CompilerGenerated]
	private ObservableCollection<FoundationGroupModel> awLnIuyOKKy = new ObservableCollection<FoundationGroupModel>();

	private static object L0aM8FhFtKfpf5hc1gKw;

	public string CurrentMode
	{
		get
		{
			return PgTnIJbSXcd;
		}
		set
		{
			PgTnIJbSXcd = value;
			OnPropertyChanged("CurrentMode");
		}
	}

	public ObservableCollection<FoundationItemModel> FoundationList
	{
		[CompilerGenerated]
		get
		{
			return UPknIDWgfhk;
		}
		[CompilerGenerated]
		set
		{
			UPknIDWgfhk = value;
		}
	}

	public FoundationItemModel SelectedFoundation
	{
		get
		{
			return DhBnIbGXCgc;
		}
		set
		{
			DhBnIbGXCgc = value;
			OnPropertyChanged("SelectedFoundation");
		}
	}

	public double CoverTop
	{
		get
		{
			return jU2nIvDtQEh;
		}
		set
		{
			jU2nIvDtQEh = value;
			OnPropertyChanged("CoverTop");
		}
	}

	public double CoverBottom
	{
		get
		{
			return opJnIB2pG73;
		}
		set
		{
			opJnIB2pG73 = value;
			OnPropertyChanged("CoverBottom");
		}
	}

	public double CoverSide
	{
		get
		{
			return WZvnIGlw4F4;
		}
		set
		{
			WZvnIGlw4F4 = value;
			OnPropertyChanged("CoverSide");
		}
	}

	public string Partition
	{
		get
		{
			return dT7nIhZMjSS;
		}
		set
		{
			dT7nIhZMjSS = value;
			OnPropertyChanged("Partition");
		}
	}

	public string Level
	{
		get
		{
			return UbanIwBa6cW;
		}
		set
		{
			UbanIwBa6cW = value;
			OnPropertyChanged("Level");
		}
	}

	public string TopLayerName
	{
		get
		{
			return xPBnIQHadJo;
		}
		set
		{
			xPBnIQHadJo = value;
			OnPropertyChanged("TopLayerName");
		}
	}

	public string BottomLayerName
	{
		get
		{
			return e86nI6wR8LZ;
		}
		set
		{
			e86nI6wR8LZ = value;
			OnPropertyChanged("BottomLayerName");
		}
	}

	public string ReinforceLayerName
	{
		get
		{
			return inXnIrWELRm;
		}
		set
		{
			inXnIrWELRm = value;
			OnPropertyChanged("ReinforceLayerName");
		}
	}

	public string SideVerticalLayerName
	{
		get
		{
			return qDsnIXQ4phY;
		}
		set
		{
			qDsnIXQ4phY = value;
			OnPropertyChanged("SideVerticalLayerName");
		}
	}

	public string SideHorizontalLayerName
	{
		get
		{
			return PQBnI0uqEFe;
		}
		set
		{
			PQBnI0uqEFe = value;
			OnPropertyChanged("SideHorizontalLayerName");
		}
	}

	public string ConstructionLayerName
	{
		get
		{
			return uQCnI2TPYeg;
		}
		set
		{
			uQCnI2TPYeg = value;
			OnPropertyChanged("ConstructionLayerName");
		}
	}

	public ObservableCollection<FoundationRebarSetting> TopRebarList
	{
		[CompilerGenerated]
		get
		{
			return HW2nIfU5xNt;
		}
		[CompilerGenerated]
		set
		{
			HW2nIfU5xNt = value;
		}
	}

	public ObservableCollection<FoundationRebarSetting> BottomRebarList
	{
		[CompilerGenerated]
		get
		{
			return GdKnIIYswgW;
		}
		[CompilerGenerated]
		set
		{
			GdKnIIYswgW = value;
		}
	}

	public ObservableCollection<FoundationReinforceZone> BottomReinforceList
	{
		[CompilerGenerated]
		get
		{
			return ln2nIyJdw6o;
		}
		[CompilerGenerated]
		set
		{
			ln2nIyJdw6o = value;
		}
	}

	public ObservableCollection<FoundationRebarSetting> SideHorizontalRebarList
	{
		[CompilerGenerated]
		get
		{
			return a0GnISyLiYc;
		}
		[CompilerGenerated]
		set
		{
			a0GnISyLiYc = value;
		}
	}

	public ObservableCollection<FoundationRebarSetting> SideVerticalRebarList
	{
		[CompilerGenerated]
		get
		{
			return iZfnIWsgIPR;
		}
		[CompilerGenerated]
		set
		{
			iZfnIWsgIPR = value;
		}
	}

	public ObservableCollection<FoundationChairSetting> ConstructionRebarList
	{
		[CompilerGenerated]
		get
		{
			return slmnI8124Yl;
		}
		[CompilerGenerated]
		set
		{
			slmnI8124Yl = value;
		}
	}

	public ObservableCollection<FoundationMeshLayerSetting> OtherConstructionRebarList
	{
		[CompilerGenerated]
		get
		{
			return GHwnI5haHcm;
		}
		[CompilerGenerated]
		set
		{
			GHwnI5haHcm = value;
		}
	}

	public ObservableCollection<FoundationGroupModel> FoundationGroups
	{
		[CompilerGenerated]
		get
		{
			return awLnIuyOKKy;
		}
		[CompilerGenerated]
		set
		{
			awLnIuyOKKy = value;
		}
	}

	internal static bool FtQFRPhFzhhm7V39mAF5()
	{
		return L0aM8FhFtKfpf5hc1gKw == null;
	}
}
