using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;

namespace HtStructural.Addin.Features.Modeling.HtTank.Core;

public sealed class HtTankWorkspaceViewModel : INotifyPropertyChanged
{
	private TankModel uh2e2ZX1y4W;

	private TankRebarConfig n67e2Pmacsa;

	private TankDesignContext oPUe2R0f7Jj;

	private string b56e2JxPuIW;

	private bool kske2DsRWGI;

	[CompilerGenerated]
	private DrawingScene uF5e2bQrHdv;

	[CompilerGenerated]
	private DrawingScene h5Ke2vhoRYK;

	[CompilerGenerated]
	private DrawingScene BUKe2BxaFUU;

	[CompilerGenerated]
	private DrawingScene orPe2GPSeXQ;

	[CompilerGenerated]
	private DrawingScene RF3e2h1beNO;

	[CompilerGenerated]
	private DrawingScene Q5le2wvYqtG;

	[CompilerGenerated]
	private double XICe2Q5C4e2;

	[CompilerGenerated]
	private string GH5e26REPOC;

	[CompilerGenerated]
	private string MxNe2rJFWIl;

	internal static object GLucFRQNp4vSgbNXHEpw;

	public TankModel Model => uh2e2ZX1y4W;

	public TankRebarConfig Config => n67e2Pmacsa;

	public TankDesignContext Context => oPUe2R0f7Jj;

	public IList<string> PresetCodes => TankPresetLibrary.Codes;

	public IList<string> PresetDisplayItems
	{
		get
		{
			List<string> list = new List<string>();
			foreach (string code in TankPresetLibrary.Codes)
			{
				list.Add(TankPresetLibrary.VVNeSjcIf7u(code));
			}
			return list;
		}
	}

	public int PresetIndex
	{
		get
		{
			int num = 0;
			while (true)
			{
				if (num < TankPresetLibrary.Codes.Count)
				{
					if (TankPresetLibrary.Codes[num] == b56e2JxPuIW)
					{
						break;
					}
					num++;
					continue;
				}
				return 0;
			}
			return num;
		}
		set
		{
			if (value >= 0 && value < TankPresetLibrary.Codes.Count)
			{
				string text = TankPresetLibrary.Codes[value];
				if (text != b56e2JxPuIW)
				{
					bxGe2mSmitK(text);
				}
			}
		}
	}

	public string PresetCode
	{
		get
		{
			return b56e2JxPuIW;
		}
		set
		{
			if (value != null && !(value == b56e2JxPuIW))
			{
				bxGe2mSmitK(value);
			}
		}
	}

	public IList<string> TankKindNames => new string[2] { "Bể nước ngầm", "Bể tự hoại" };

	public int TankKindIndex
	{
		get
		{
			return (uh2e2ZX1y4W.Kind == TankKind.Septic) ? 1 : 0;
		}
		set
		{
			TankKind tankKind = ((value == 1) ? TankKind.Septic : TankKind.UndergroundWater);
			if (uh2e2ZX1y4W.Kind == tankKind)
			{
				return;
			}
			uh2e2ZX1y4W.Kind = tankKind;
			if (tankKind != TankKind.Septic)
			{
				uh2e2ZX1y4W.Name = "Bể nước ngầm BTCT";
				if (!(uh2e2ZX1y4W.SumpSize > 0.0))
				{
					uh2e2ZX1y4W.SumpSize = 300.0;
				}
				if (!(uh2e2ZX1y4W.SumpDepth > 0.0))
				{
					uh2e2ZX1y4W.SumpDepth = 300.0;
				}
				if (!(uh2e2ZX1y4W.HaunchSize > 0.0) && !uh2e2ZX1y4W.IsBrick())
				{
					uh2e2ZX1y4W.HaunchSize = 150.0;
				}
				if (uh2e2ZX1y4W.CompartmentRatios != null && uh2e2ZX1y4W.CompartmentRatios.Length == 3)
				{
					uh2e2ZX1y4W.CompartmentRatios = new double[1] { 1.0 };
				}
				int val = ((uh2e2ZX1y4W.CompartmentRatios == null) ? 1 : uh2e2ZX1y4W.CompartmentRatios.Length);
				uh2e2ZX1y4W.ManholeCount = Math.Max(1, val);
				if (!(uh2e2ZX1y4W.HaunchSize <= 0.0) && !n67e2Pmacsa.Haunch.IsEnabled)
				{
					n67e2Pmacsa.Haunch = new TankRebarSpec(10, 150.0);
				}
			}
			else
			{
				uh2e2ZX1y4W.Name = "Bể tự hoại BTCT";
				uh2e2ZX1y4W.SumpSize = 0.0;
				uh2e2ZX1y4W.SumpDepth = 0.0;
				uh2e2ZX1y4W.HaunchSize = 0.0;
				if (uh2e2ZX1y4W.CompartmentRatios == null || uh2e2ZX1y4W.CompartmentRatios.Length < 2)
				{
					uh2e2ZX1y4W.CompartmentRatios = new double[3] { 0.5, 0.25, 0.25 };
				}
				if (uh2e2ZX1y4W.DividerThk <= 0.0)
				{
					uh2e2ZX1y4W.DividerThk = 150.0;
				}
				uh2e2ZX1y4W.ManholeCount = uh2e2ZX1y4W.CompartmentRatios.Length;
				if (n67e2Pmacsa.DividerVertical.Dia <= 0)
				{
					n67e2Pmacsa.DividerVertical = new TankRebarSpec(10, 150.0);
					n67e2Pmacsa.DividerHorizontal = new TankRebarSpec(10, 150.0);
				}
				n67e2Pmacsa.Haunch = new TankRebarSpec(0, 0.0);
			}
			UTXe2NkwDiV();
		}
	}

	public IList<string> CompartmentCountNames => new string[3] { "1 ngăn", "2 ngăn", "3 ngăn" };

	public int CompartmentCountIndex
	{
		get
		{
			int num = ((uh2e2ZX1y4W.CompartmentRatios == null) ? 1 : uh2e2ZX1y4W.CompartmentRatios.Length);
			return Math.Max(0, Math.Min(2, num - 1));
		}
		set
		{
			int num = Math.Max(1, Math.Min(3, value + 1));
			int num2 = ((uh2e2ZX1y4W.CompartmentRatios == null) ? 1 : uh2e2ZX1y4W.CompartmentRatios.Length);
			if (num == num2)
			{
				return;
			}
			if (num != 1)
			{
				if (num != 2)
				{
					uh2e2ZX1y4W.CompartmentRatios = new double[3] { 0.5, 0.25, 0.25 };
					if (!(uh2e2ZX1y4W.DividerThk > 0.0))
					{
						uh2e2ZX1y4W.DividerThk = 150.0;
					}
					if (n67e2Pmacsa.DividerVertical.Dia <= 0)
					{
						n67e2Pmacsa.DividerVertical = new TankRebarSpec(10, 150.0);
						n67e2Pmacsa.DividerHorizontal = new TankRebarSpec(10, 150.0);
					}
				}
				else
				{
					uh2e2ZX1y4W.CompartmentRatios = ((!IsSeptic) ? new double[2] { 0.5, 0.5 } : new double[2]
					{
						2.0 / 3.0,
						1.0 / 3.0
					});
					if (uh2e2ZX1y4W.DividerThk <= 0.0)
					{
						uh2e2ZX1y4W.DividerThk = 200.0;
					}
					if (n67e2Pmacsa.DividerVertical.Dia <= 0)
					{
						n67e2Pmacsa.DividerVertical = new TankRebarSpec(10, 150.0);
						n67e2Pmacsa.DividerHorizontal = new TankRebarSpec(10, 150.0);
					}
				}
			}
			else
			{
				uh2e2ZX1y4W.CompartmentRatios = new double[1] { 1.0 };
			}
			uh2e2ZX1y4W.ManholeCount = num;
			UTXe2NkwDiV();
		}
	}

	public DrawingScene PlanScene
	{
		[CompilerGenerated]
		get
		{
			return uF5e2bQrHdv;
		}
		[CompilerGenerated]
		private set
		{
			uF5e2bQrHdv = value;
		}
	}

	public DrawingScene SectionScene
	{
		[CompilerGenerated]
		get
		{
			return h5Ke2vhoRYK;
		}
		[CompilerGenerated]
		private set
		{
			h5Ke2vhoRYK = value;
		}
	}

	public DrawingScene RebarPlanScene
	{
		[CompilerGenerated]
		get
		{
			return BUKe2BxaFUU;
		}
		[CompilerGenerated]
		private set
		{
			BUKe2BxaFUU = value;
		}
	}

	public DrawingScene RebarSectionScene
	{
		[CompilerGenerated]
		get
		{
			return orPe2GPSeXQ;
		}
		[CompilerGenerated]
		private set
		{
			orPe2GPSeXQ = value;
		}
	}

	public DrawingScene RoofPlanScene
	{
		[CompilerGenerated]
		get
		{
			return RF3e2h1beNO;
		}
		[CompilerGenerated]
		private set
		{
			RF3e2h1beNO = value;
		}
	}

	public DrawingScene DetailScene
	{
		[CompilerGenerated]
		get
		{
			return Q5le2wvYqtG;
		}
		[CompilerGenerated]
		private set
		{
			Q5le2wvYqtG = value;
		}
	}

	public string RoofTabHeader
	{
		get
		{
			if (!uh2e2ZX1y4W.IsPrecast())
			{
				return "Thép nắp";
			}
			return "Bố trí tấm đan";
		}
	}

	public double PreviewScale
	{
		[CompilerGenerated]
		get
		{
			return XICe2Q5C4e2;
		}
		[CompilerGenerated]
		private set
		{
			XICe2Q5C4e2 = value;
		}
	}

	public IList<TankRebarItem> RebarItems => oPUe2R0f7Jj.Items;

	public IList<TankQuantityLine> QuantityLines => oPUe2R0f7Jj.Quantity.Lines;

	public string SummaryText
	{
		[CompilerGenerated]
		get
		{
			return GH5e26REPOC;
		}
		[CompilerGenerated]
		private set
		{
			GH5e26REPOC = value;
		}
	}

	public string WarningsText
	{
		[CompilerGenerated]
		get
		{
			return MxNe2rJFWIl;
		}
		[CompilerGenerated]
		private set
		{
			MxNe2rJFWIl = value;
		}
	}

	public bool IsSeptic => uh2e2ZX1y4W.Kind == TankKind.Septic;

	public Visibility SepticVisibility
	{
		get
		{
			if (!IsSeptic)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility WaterVisibility
	{
		get
		{
			if (IsSeptic)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public bool DimensionsEditable
	{
		get
		{
			if (IsSeptic)
			{
				return uh2e2ZX1y4W.LockDimensions;
			}
			return true;
		}
	}

	public bool HasDividers => oPUe2R0f7Jj.Dividers.Count > 0;

	public Visibility DividerVisibility
	{
		get
		{
			if (HasDividers)
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}

	public double InnerLength
	{
		get
		{
			return uh2e2ZX1y4W.InnerLength;
		}
		set
		{
			uh2e2ZX1y4W.InnerLength = value;
			UTXe2NkwDiV();
		}
	}

	public double InnerWidth
	{
		get
		{
			return uh2e2ZX1y4W.InnerWidth;
		}
		set
		{
			uh2e2ZX1y4W.InnerWidth = value;
			UTXe2NkwDiV();
		}
	}

	public double InnerHeight
	{
		get
		{
			return uh2e2ZX1y4W.InnerHeight;
		}
		set
		{
			uh2e2ZX1y4W.InnerHeight = value;
			UTXe2NkwDiV();
		}
	}

	public double BaseThk
	{
		get
		{
			return uh2e2ZX1y4W.BaseThk;
		}
		set
		{
			uh2e2ZX1y4W.BaseThk = value;
			UTXe2NkwDiV();
		}
	}

	public double WallThk
	{
		get
		{
			return uh2e2ZX1y4W.WallThk;
		}
		set
		{
			uh2e2ZX1y4W.WallThk = value;
			UTXe2NkwDiV();
		}
	}

	public double RoofThk
	{
		get
		{
			return uh2e2ZX1y4W.RoofThk;
		}
		set
		{
			uh2e2ZX1y4W.RoofThk = value;
			UTXe2NkwDiV();
		}
	}

	public double BaseProjection
	{
		get
		{
			return uh2e2ZX1y4W.BaseProjection;
		}
		set
		{
			uh2e2ZX1y4W.BaseProjection = value;
			UTXe2NkwDiV();
		}
	}

	public double CoverSoil
	{
		get
		{
			return uh2e2ZX1y4W.CoverSoil;
		}
		set
		{
			uh2e2ZX1y4W.CoverSoil = value;
			UTXe2NkwDiV();
		}
	}

	public double CoverInner
	{
		get
		{
			return uh2e2ZX1y4W.CoverInner;
		}
		set
		{
			uh2e2ZX1y4W.CoverInner = value;
			UTXe2NkwDiV();
		}
	}

	public double HaunchSize
	{
		get
		{
			return uh2e2ZX1y4W.HaunchSize;
		}
		set
		{
			uh2e2ZX1y4W.HaunchSize = value;
			UTXe2NkwDiV();
		}
	}

	public int ManholeCount
	{
		get
		{
			return uh2e2ZX1y4W.ManholeCount;
		}
		set
		{
			uh2e2ZX1y4W.ManholeCount = Math.Max(0, value);
			UTXe2NkwDiV();
		}
	}

	public double ManholeSize
	{
		get
		{
			return uh2e2ZX1y4W.ManholeSize;
		}
		set
		{
			uh2e2ZX1y4W.ManholeSize = value;
			UTXe2NkwDiV();
		}
	}

	public string ConcreteGrade
	{
		get
		{
			return uh2e2ZX1y4W.ConcreteGrade;
		}
		set
		{
			uh2e2ZX1y4W.ConcreteGrade = value ?? "";
			UTXe2NkwDiV();
		}
	}

	public double GroundToRoof
	{
		get
		{
			return uh2e2ZX1y4W.GroundToRoof;
		}
		set
		{
			uh2e2ZX1y4W.GroundToRoof = value;
			UTXe2NkwDiV();
		}
	}

	public IList<string> RoofTypeNames => new string[2] { "Nắp đổ liền khối", "Tấm đan đúc sẵn" };

	public int RoofTypeIndex
	{
		get
		{
			return (int)uh2e2ZX1y4W.RoofType;
		}
		set
		{
			uh2e2ZX1y4W.RoofType = ((value == 1) ? TankRoofType.PrecastSlabs : TankRoofType.Monolithic);
			if (value == 1 && !n67e2Pmacsa.SlabMain.IsEnabled)
			{
				n67e2Pmacsa.SlabMain = new TankRebarSpec(8, 150.0);
				n67e2Pmacsa.SlabDist = new TankRebarSpec(6, 200.0);
				n67e2Pmacsa.SlabLift = new TankRebarSpec(6, 1.0, 0.0, 2);
				if (uh2e2ZX1y4W.RoofThk > 100.0)
				{
					uh2e2ZX1y4W.RoofThk = 80.0;
				}
			}
			UTXe2NkwDiV();
		}
	}

	public IList<string> WallMaterialNames => new string[2] { "Thành BTCT", "Thành xây gạch" };

	public int WallMaterialIndex
	{
		get
		{
			return (int)uh2e2ZX1y4W.WallMaterial;
		}
		set
		{
			uh2e2ZX1y4W.WallMaterial = ((value == 1) ? TankWallMaterial.Brick : TankWallMaterial.Concrete);
			if (value == 1)
			{
				if (!(uh2e2ZX1y4W.TopBeamHeight > 0.0))
				{
					uh2e2ZX1y4W.TopBeamHeight = 150.0;
				}
				if (!(uh2e2ZX1y4W.BottomBeamHeight > 0.0))
				{
					uh2e2ZX1y4W.BottomBeamHeight = 150.0;
				}
				if (n67e2Pmacsa.BeamMain.Dia <= 0)
				{
					n67e2Pmacsa.BeamMain = new TankRebarSpec(14, 1.0, 0.0, 4);
				}
				if (!n67e2Pmacsa.BeamStirrup.IsEnabled)
				{
					n67e2Pmacsa.BeamStirrup = new TankRebarSpec(6, 200.0);
				}
			}
			UTXe2NkwDiV();
		}
	}

	public double SlabWidth
	{
		get
		{
			return uh2e2ZX1y4W.SlabWidth;
		}
		set
		{
			uh2e2ZX1y4W.SlabWidth = value;
			UTXe2NkwDiV();
		}
	}

	public double TopBeamHeight
	{
		get
		{
			return uh2e2ZX1y4W.TopBeamHeight;
		}
		set
		{
			uh2e2ZX1y4W.TopBeamHeight = value;
			UTXe2NkwDiV();
		}
	}

	public double BottomBeamHeight
	{
		get
		{
			return uh2e2ZX1y4W.BottomBeamHeight;
		}
		set
		{
			uh2e2ZX1y4W.BottomBeamHeight = value;
			UTXe2NkwDiV();
		}
	}

	public Visibility BrickVisibility
	{
		get
		{
			if (!uh2e2ZX1y4W.IsBrick())
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility PrecastVisibility
	{
		get
		{
			if (uh2e2ZX1y4W.IsPrecast())
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}

	public int Persons
	{
		get
		{
			return uh2e2ZX1y4W.Persons;
		}
		set
		{
			uh2e2ZX1y4W.Persons = Math.Max(1, value);
			UTXe2NkwDiV();
		}
	}

	public bool LockDimensions
	{
		get
		{
			return uh2e2ZX1y4W.LockDimensions;
		}
		set
		{
			uh2e2ZX1y4W.LockDimensions = value;
			UTXe2NkwDiV();
		}
	}

	public double WaterDepth
	{
		get
		{
			return uh2e2ZX1y4W.WaterDepth;
		}
		set
		{
			uh2e2ZX1y4W.WaterDepth = value;
			UTXe2NkwDiV();
		}
	}

	public double KDays
	{
		get
		{
			return uh2e2ZX1y4W.KDays;
		}
		set
		{
			uh2e2ZX1y4W.KDays = value;
			UTXe2NkwDiV();
		}
	}

	public double DistanceToHouse
	{
		get
		{
			return uh2e2ZX1y4W.DistanceToHouse;
		}
		set
		{
			uh2e2ZX1y4W.DistanceToHouse = value;
			UTXe2NkwDiV();
		}
	}

	public bool NearWaterSource
	{
		get
		{
			return uh2e2ZX1y4W.NearWaterSource;
		}
		set
		{
			uh2e2ZX1y4W.NearWaterSource = value;
			UTXe2NkwDiV();
		}
	}

	public bool NearSepticTank
	{
		get
		{
			return uh2e2ZX1y4W.NearSepticTank;
		}
		set
		{
			uh2e2ZX1y4W.NearSepticTank = value;
			UTXe2NkwDiV();
		}
	}

	public bool SharedFoundationPit
	{
		get
		{
			return uh2e2ZX1y4W.SharedFoundationPit;
		}
		set
		{
			uh2e2ZX1y4W.SharedFoundationPit = value;
			UTXe2NkwDiV();
		}
	}

	public double SumpSize
	{
		get
		{
			return uh2e2ZX1y4W.SumpSize;
		}
		set
		{
			uh2e2ZX1y4W.SumpSize = value;
			UTXe2NkwDiV();
		}
	}

	public double SumpDepth
	{
		get
		{
			return uh2e2ZX1y4W.SumpDepth;
		}
		set
		{
			uh2e2ZX1y4W.SumpDepth = value;
			UTXe2NkwDiV();
		}
	}

	public int BaseDia
	{
		get
		{
			return n67e2Pmacsa.BaseMain.Dia;
		}
		set
		{
			n67e2Pmacsa.BaseMain.Dia = value;
			UTXe2NkwDiV();
		}
	}

	public double BaseSpacing
	{
		get
		{
			return n67e2Pmacsa.BaseMain.Spacing;
		}
		set
		{
			n67e2Pmacsa.BaseMain.Spacing = value;
			UTXe2NkwDiV();
		}
	}

	public int WallVDia
	{
		get
		{
			return n67e2Pmacsa.WallVertical.Dia;
		}
		set
		{
			n67e2Pmacsa.WallVertical.Dia = value;
			UTXe2NkwDiV();
		}
	}

	public double WallVSpacing
	{
		get
		{
			return n67e2Pmacsa.WallVertical.Spacing;
		}
		set
		{
			n67e2Pmacsa.WallVertical.Spacing = value;
			UTXe2NkwDiV();
		}
	}

	public int WallHDia
	{
		get
		{
			return n67e2Pmacsa.WallHorizontal.Dia;
		}
		set
		{
			n67e2Pmacsa.WallHorizontal.Dia = value;
			UTXe2NkwDiV();
		}
	}

	public double WallHSpacing
	{
		get
		{
			return n67e2Pmacsa.WallHorizontal.Spacing;
		}
		set
		{
			n67e2Pmacsa.WallHorizontal.Spacing = value;
			UTXe2NkwDiV();
		}
	}

	public int RoofDia
	{
		get
		{
			return n67e2Pmacsa.RoofMain.Dia;
		}
		set
		{
			n67e2Pmacsa.RoofMain.Dia = value;
			UTXe2NkwDiV();
		}
	}

	public double RoofSpacing
	{
		get
		{
			return n67e2Pmacsa.RoofMain.Spacing;
		}
		set
		{
			n67e2Pmacsa.RoofMain.Spacing = value;
			UTXe2NkwDiV();
		}
	}

	public int DividerDia
	{
		get
		{
			return n67e2Pmacsa.DividerVertical.Dia;
		}
		set
		{
			n67e2Pmacsa.DividerVertical.Dia = value;
			n67e2Pmacsa.DividerHorizontal.Dia = value;
			UTXe2NkwDiV();
		}
	}

	public double DividerSpacing
	{
		get
		{
			return n67e2Pmacsa.DividerVertical.Spacing;
		}
		set
		{
			n67e2Pmacsa.DividerVertical.Spacing = value;
			n67e2Pmacsa.DividerHorizontal.Spacing = value;
			UTXe2NkwDiV();
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public HtTankWorkspaceViewModel()
	{
		bxGe2mSmitK("BN-01");
	}

	public void bxGe2mSmitK(string string_3)
	{
		b56e2JxPuIW = string_3;
		uh2e2ZX1y4W = TankPresetLibrary.dZZeSNYwTCb(string_3);
		n67e2Pmacsa = TankPresetLibrary.lnveScPxvPu(string_3);
		Ri4e2cN6wpt();
	}

	public void Wy8e2j374gg(TankModel tankModel_1, TankRebarConfig tankRebarConfig_1)
	{
		uh2e2ZX1y4W = tankModel_1;
		n67e2Pmacsa = tankRebarConfig_1;
		b56e2JxPuIW = tankModel_1.Code;
		Ri4e2cN6wpt();
	}

	private void UTXe2NkwDiV()
	{
		Ri4e2cN6wpt();
	}

	public void Ri4e2cN6wpt()
	{
		if (kske2DsRWGI)
		{
			return;
		}
		kske2DsRWGI = true;
		try
		{
			oPUe2R0f7Jj = new TankDesignContext(uh2e2ZX1y4W, n67e2Pmacsa);
			PreviewScale = oPUe2R0f7Jj.hfAeIfVwT1A();
			PlanScene = TankPlanDrawer.UoNeIErKw2u(oPUe2R0f7Jj, PreviewScale);
			SectionScene = TankSectionDrawer.u8ceIYw6dqN(oPUe2R0f7Jj, PreviewScale);
			RebarPlanScene = TankRebarPlanDrawer.gm7eyNw6b2f(oPUe2R0f7Jj, PreviewScale);
			RebarSectionScene = TankRebarPlanDrawer.mL9eyxEGT7V(oPUe2R0f7Jj, PreviewScale);
			RoofPlanScene = TankRebarPlanDrawer.Gjxeycsu587(oPUe2R0f7Jj, PreviewScale);
			List<KeyValuePair<DrawingScene, double>> list = new List<KeyValuePair<DrawingScene, double>>();
			foreach (TankDrawingView item in TankRebarPlanDrawer.qC3eyZHwttG(oPUe2R0f7Jj))
			{
				list.Add(new KeyValuePair<DrawingScene, double>(item.Scene, item.Scale));
			}
			DetailScene = ((list.Count <= 0) ? new DrawingScene() : SceneComposer.itOeIDt3vK0(list, 10.0, 20.0));
			SummaryText = KT2e2T39bUU();
			WarningsText = ((oPUe2R0f7Jj.Geometry.Warnings.Count != 0) ? string.Join(Environment.NewLine, oPUe2R0f7Jj.Geometry.Warnings.Select((string w) => "- " + w)) : "Khong co canh bao.");
		}
		finally
		{
			kske2DsRWGI = false;
		}
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string.Empty));
	}

	private string KT2e2T39bUU()
	{
		TankModel tankModel = uh2e2ZX1y4W;
		TankGeometry geometry = oPUe2R0f7Jj.Geometry;
		TankQuantitySummary quantity = oPUe2R0f7Jj.Quantity;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(tankModel.Code + " - " + tankModel.Name);
		stringBuilder.AppendLine("Long be: " + tankModel.InnerLength.ToString("0") + " x " + tankModel.InnerWidth.ToString("0") + " x " + tankModel.InnerHeight.ToString("0") + " mm");
		stringBuilder.AppendLine("Kich thuoc ngoai: " + geometry.OuterLength.ToString("0") + " x " + geometry.OuterWidth.ToString("0") + " mm");
		stringBuilder.AppendLine("Ban day: " + geometry.BaseLength.ToString("0") + " x " + geometry.BaseWidth.ToString("0") + " mm");
		stringBuilder.AppendLine("Dung tich huu ich: " + geometry.UsefulVolume.ToString("0.00") + " m3");
		if (IsSeptic)
		{
			TankWaterDemand tankWaterDemand2 = TankGeometryCalculator.eUBeWNhKJQI(tankModel);
			stringBuilder.AppendLine("Wn = " + tankWaterDemand2.Wn.ToString("0.00") + " | Wc = " + tankWaterDemand2.Wc.ToString("0.00") + " | W = " + tankWaterDemand2.Total.ToString("0.00") + " m3");
			stringBuilder.AppendLine("Dung tich thiet ke: " + tankWaterDemand2.Design.ToString("0.00") + " m3");
		}
		for (int i = 0; i < geometry.CompartmentLengths.Count; i++)
		{
			stringBuilder.AppendLine("  " + oPUe2R0f7Jj.HGBeI2ivPkx(i) + ": dai " + geometry.CompartmentLengths[i].ToString("0") + " mm, V = " + geometry.CompartmentVolumes[i].ToString("0.00") + " m3");
		}
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("Be tong " + tankModel.ConcreteGrade + ": " + quantity.ConcreteVolume.ToString("0.00") + " m3");
		stringBuilder.AppendLine("Thep: " + quantity.RebarWeight.ToString("0.0") + " kg (" + quantity.SteelRatio.ToString("0.0") + " kg/m3)");
		stringBuilder.AppendLine("Van khuon: " + geometry.FormworkArea.ToString("0.0") + " m2");
		stringBuilder.AppendLine("Ho dao: " + geometry.PitLength.ToString("0") + " x " + geometry.PitWidth.ToString("0") + " x " + geometry.PitDepth.ToString("0") + " mm (" + geometry.ExcavationVolume.ToString("0.0") + " m3)");
		return stringBuilder.ToString();
	}

	public List<TankDrawingPage> IFce23kZQZ0()
	{
		return TankDrawingPageLayout.zw1eyEC9Evy(uh2e2ZX1y4W, n67e2Pmacsa);
	}

	internal static bool GyF5t0QNtTaRRX3RjFKE()
	{
		return GLucFRQNp4vSgbNXHEpw == null;
	}
}
