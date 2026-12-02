using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Foundation.CoreFoundation;

public class FoundationGroupModel : ObservableObject
{
	[CompilerGenerated]
	private int s7MnIOwYuXP;

	[CompilerGenerated]
	private string UN3nIq8hgBA;

	[CompilerGenerated]
	private string n6JnIgswq7N;

	[CompilerGenerated]
	private double cD0nIacL2dv;

	[CompilerGenerated]
	private double EsnnIKcixbA;

	[CompilerGenerated]
	private double vUWnIEXQvSq;

	[CompilerGenerated]
	private ObservableCollection<FoundationItemModel> focnI4ub27U = new ObservableCollection<FoundationItemModel>();

	[CompilerGenerated]
	private ObservableCollection<FoundationRebarSetting> IMMnIoUTH6A = new ObservableCollection<FoundationRebarSetting>();

	[CompilerGenerated]
	private ObservableCollection<FoundationRebarSetting> V6inIkxJVaU = new ObservableCollection<FoundationRebarSetting>();

	[CompilerGenerated]
	private ObservableCollection<FoundationReinforceZone> lNKnIAbANiI = new ObservableCollection<FoundationReinforceZone>();

	[CompilerGenerated]
	private ObservableCollection<FoundationRebarSetting> RWbnIFYyEn8 = new ObservableCollection<FoundationRebarSetting>();

	[CompilerGenerated]
	private ObservableCollection<FoundationRebarSetting> GaonIYHNjSJ = new ObservableCollection<FoundationRebarSetting>();

	[CompilerGenerated]
	private ObservableCollection<FoundationChairSetting> bt1nIdnhXUS = new ObservableCollection<FoundationChairSetting>();

	[CompilerGenerated]
	private ObservableCollection<FoundationMeshLayerSetting> A7HnIpVMaf0 = new ObservableCollection<FoundationMeshLayerSetting>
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
	private FoundationStepAnchorSettings WZMnItaDtA8 = new FoundationStepAnchorSettings();

	internal static object Jg7DOuhYn6VNkuFglvTy;

	public int Index
	{
		[CompilerGenerated]
		get
		{
			return s7MnIOwYuXP;
		}
		[CompilerGenerated]
		set
		{
			s7MnIOwYuXP = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return UN3nIq8hgBA;
		}
		[CompilerGenerated]
		set
		{
			UN3nIq8hgBA = value;
		}
	}

	public string TypeName
	{
		[CompilerGenerated]
		get
		{
			return n6JnIgswq7N;
		}
		[CompilerGenerated]
		set
		{
			n6JnIgswq7N = value;
		}
	}

	public double Length
	{
		[CompilerGenerated]
		get
		{
			return cD0nIacL2dv;
		}
		[CompilerGenerated]
		set
		{
			cD0nIacL2dv = value;
		}
	}

	public double Width
	{
		[CompilerGenerated]
		get
		{
			return EsnnIKcixbA;
		}
		[CompilerGenerated]
		set
		{
			EsnnIKcixbA = value;
		}
	}

	public double Thickness
	{
		[CompilerGenerated]
		get
		{
			return vUWnIEXQvSq;
		}
		[CompilerGenerated]
		set
		{
			vUWnIEXQvSq = value;
		}
	}

	public ObservableCollection<FoundationItemModel> Foundations
	{
		[CompilerGenerated]
		get
		{
			return focnI4ub27U;
		}
		[CompilerGenerated]
		set
		{
			focnI4ub27U = value;
		}
	}

	public ObservableCollection<FoundationRebarSetting> TopRebarList
	{
		[CompilerGenerated]
		get
		{
			return IMMnIoUTH6A;
		}
		[CompilerGenerated]
		set
		{
			IMMnIoUTH6A = value;
		}
	}

	public ObservableCollection<FoundationRebarSetting> BottomRebarList
	{
		[CompilerGenerated]
		get
		{
			return V6inIkxJVaU;
		}
		[CompilerGenerated]
		set
		{
			V6inIkxJVaU = value;
		}
	}

	public ObservableCollection<FoundationReinforceZone> BottomReinforceList
	{
		[CompilerGenerated]
		get
		{
			return lNKnIAbANiI;
		}
		[CompilerGenerated]
		set
		{
			lNKnIAbANiI = value;
		}
	}

	public ObservableCollection<FoundationRebarSetting> SideHorizontalRebarList
	{
		[CompilerGenerated]
		get
		{
			return RWbnIFYyEn8;
		}
		[CompilerGenerated]
		set
		{
			RWbnIFYyEn8 = value;
		}
	}

	public ObservableCollection<FoundationRebarSetting> SideVerticalRebarList
	{
		[CompilerGenerated]
		get
		{
			return GaonIYHNjSJ;
		}
		[CompilerGenerated]
		set
		{
			GaonIYHNjSJ = value;
		}
	}

	public ObservableCollection<FoundationChairSetting> ConstructionRebarList
	{
		[CompilerGenerated]
		get
		{
			return bt1nIdnhXUS;
		}
		[CompilerGenerated]
		set
		{
			bt1nIdnhXUS = value;
		}
	}

	public ObservableCollection<FoundationMeshLayerSetting> OtherConstructionRebarList
	{
		[CompilerGenerated]
		get
		{
			return A7HnIpVMaf0;
		}
		[CompilerGenerated]
		set
		{
			A7HnIpVMaf0 = value;
		}
	}

	public FoundationStepAnchorSettings CoreRebarSettings
	{
		[CompilerGenerated]
		get
		{
			return WZMnItaDtA8;
		}
		[CompilerGenerated]
		set
		{
			WZMnItaDtA8 = value;
		}
	}

	internal static bool Y1icxhhYsaMPPntT7g2m()
	{
		return Jg7DOuhYn6VNkuFglvTy == null;
	}
}
