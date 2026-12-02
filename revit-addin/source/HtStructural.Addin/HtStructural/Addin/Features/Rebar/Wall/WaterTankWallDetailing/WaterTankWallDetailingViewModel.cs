using Panel = System.Windows.Controls.Panel;
using Point = System.Windows.Point;
using Color = System.Windows.Media.Color;
using LineSegment = System.Windows.Media.LineSegment;
using Line = System.Windows.Shapes.Line;
using Ellipse = System.Windows.Shapes.Ellipse;
using Rectangle = System.Windows.Shapes.Rectangle;
using Transform = System.Windows.Media.Transform;
using Group = System.Text.RegularExpressions.Group;
using OperationCanceledException = System.OperationCanceledException;
using ArgumentNullException = System.ArgumentNullException;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Shapes;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Beam.Main;

namespace HtStructural.Addin.Features.Rebar.Wall.WaterTankWallDetailing;

using Geometry = System.Windows.Media.Geometry;

public class WaterTankWallDetailingViewModel : ObservableObject
{
	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<RebarBarType, double> _003C_003E9__102_0;

		public static Func<WaterTankWallItem, System.Collections.Generic.IEnumerable<WaterTankIntersectionNode>> _003C_003E9__111_4;

		private static _003C_003Ec HDmswh2VkEEOMkeKQoGY;

		static _003C_003Ec()
		{
			_003C_003E9 = new _003C_003Ec();
		}

		internal double _003CLoadRebarTypes_003Eb__102_0(RebarBarType t)
		{
			return t.BarNominalDiameter;
		}

		internal System.Collections.Generic.IEnumerable<WaterTankIntersectionNode> _003CDrawPlanCanvas_003Eb__111_4(WaterTankWallItem w)
		{
			return (System.Collections.Generic.IEnumerable<WaterTankIntersectionNode>)w.CornerNodes;
		}

		internal static bool NIKX6K2VAopvO6oaWLxC()
		{
			return HDmswh2VkEEOMkeKQoGY == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass104_0
	{
		public WaterTankWallDetailModel Lq4Rm2x8sj3;

		internal static _003C_003Ec__DisplayClass104_0 djdJQk2VYbHUfo0sR2dr;

		internal bool BmYRm0MplCA(WaterTankWallDetailModel p)
		{
			return p.Name == Lq4Rm2x8sj3.Name;
		}

		internal static bool bqr0cP2VdVgOMiCvVMZb()
		{
			return djdJQk2VYbHUfo0sR2dr == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass107_0
	{
		public string f3KRmIJ9Pn0;

		internal static _003C_003Ec__DisplayClass107_0 txGFkj2Vt0VNgtXd0Y3k;

		internal bool vmFRmfeP09V(WaterTankWallDetailModel p)
		{
			return p.Name == f3KRmIJ9Pn0;
		}

		internal static bool PPufmJ2VzrImoJcgjMQc()
		{
			return txGFkj2Vt0VNgtXd0Y3k == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass111_0
	{
		public double X7YRmSkhNcR;

		public double ULLRmWQtF6N;

		public double YlkRm8hmEHP;

		public double hjQRm5Q9d9i;

		public double X4mRmusCJDJ;

		public double bfGRm1eNDuv;

		public WaterTankWallDetailingViewModel JvkRm7dGeFb;

		internal static _003C_003Ec__DisplayClass111_0 O9p1jW2nnI2pRa1Syeos;

		internal Point XF1RmyipGJx(XYZ pt)
		{
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			double num = X7YRmSkhNcR + (pt.X - ULLRmWQtF6N) * YlkRm8hmEHP;
			double num2 = hjQRm5Q9d9i - (X4mRmusCJDJ + (pt.Y - bfGRm1eNDuv) * YlkRm8hmEHP);
			return new Point(num, num2);
		}

		internal static bool IFbTkN2nsRTib8Qxvc9d()
		{
			return O9p1jW2nnI2pRa1Syeos == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass111_1
	{
		public WaterTankWallItem nUhRmqb5pmg;

		public _003C_003Ec__DisplayClass111_0 E8IRmgvIHY3;

		internal static _003C_003Ec__DisplayClass111_1 StZBpv2nUlKBpQvZZA2m;

		internal void BgGRmOlWUdS(object sender, MouseButtonEventArgs e)
		{
			E8IRmgvIHY3.JvkRm7dGeFb.dyeC12wSiav = nUhRmqb5pmg;
			E8IRmgvIHY3.JvkRm7dGeFb.OnPropertyChanged("SelectedWallItem");
			E8IRmgvIHY3.JvkRm7dGeFb.oHvC1jnQydb();
			E8IRmgvIHY3.JvkRm7dGeFb.Fj0C1NNQwcK();
			E8IRmgvIHY3.JvkRm7dGeFb.t3tC1Xmb7yE = true;
			((RoutedEventArgs)e).Handled = true;
		}

		internal static bool XgYvtk2nLQH4PlerQewJ()
		{
			return StZBpv2nUlKBpQvZZA2m == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass111_2
	{
		public WaterTankWallItem bsgRmENS9EN;

		public WaterTankWallItem TXYRm4Hwg0r;

		public _003C_003Ec__DisplayClass111_1 BBtRmoCWNGr;

		private static _003C_003Ec__DisplayClass111_2 RC8PWc2niJe4kEnfaP8K;

		internal void LOxRmawu78T(object sender, MouseButtonEventArgs e)
		{
			BBtRmoCWNGr.E8IRmgvIHY3.JvkRm7dGeFb.dyeC12wSiav = bsgRmENS9EN;
			BBtRmoCWNGr.E8IRmgvIHY3.JvkRm7dGeFb.OnPropertyChanged("SelectedWallItem");
			bsgRmENS9EN.HasHaunchSide1 = !bsgRmENS9EN.HasHaunchSide1;
			BBtRmoCWNGr.E8IRmgvIHY3.JvkRm7dGeFb.oHvC1jnQydb();
			BBtRmoCWNGr.E8IRmgvIHY3.JvkRm7dGeFb.Fj0C1NNQwcK();
			BBtRmoCWNGr.E8IRmgvIHY3.JvkRm7dGeFb.t3tC1Xmb7yE = true;
			((RoutedEventArgs)e).Handled = true;
		}

		internal void pjfRmK2mjdp(object sender, MouseButtonEventArgs e)
		{
			BBtRmoCWNGr.E8IRmgvIHY3.JvkRm7dGeFb.dyeC12wSiav = TXYRm4Hwg0r;
			BBtRmoCWNGr.E8IRmgvIHY3.JvkRm7dGeFb.OnPropertyChanged("SelectedWallItem");
			TXYRm4Hwg0r.HasHaunchSide2 = !TXYRm4Hwg0r.HasHaunchSide2;
			BBtRmoCWNGr.E8IRmgvIHY3.JvkRm7dGeFb.oHvC1jnQydb();
			BBtRmoCWNGr.E8IRmgvIHY3.JvkRm7dGeFb.Fj0C1NNQwcK();
			BBtRmoCWNGr.E8IRmgvIHY3.JvkRm7dGeFb.t3tC1Xmb7yE = true;
			((RoutedEventArgs)e).Handled = true;
		}

		internal static bool IKj03R2neoNaf2ip3uYH()
		{
			return RC8PWc2niJe4kEnfaP8K == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass111_3
	{
		public WaterTankIntersectionNode NNdRmAwPeuG;

		public _003C_003Ec__DisplayClass111_0 tPCRmFFmlyg;

		internal static _003C_003Ec__DisplayClass111_3 BkDueR2nMEstnYEvamQk;

		internal void p7KRmkstomj(object sender, MouseButtonEventArgs e)
		{
			NNdRmAwPeuG.IsEnabled = !NNdRmAwPeuG.IsEnabled;
			tPCRmFFmlyg.JvkRm7dGeFb.oHvC1jnQydb();
			tPCRmFFmlyg.JvkRm7dGeFb.t3tC1Xmb7yE = true;
			((RoutedEventArgs)e).Handled = true;
		}

		internal static bool Q6EQh62n953VekYyg6Py()
		{
			return BkDueR2nMEstnYEvamQk == null;
		}
	}

	private readonly Document VURC1GpjS2J;

	private object sKeC1hT2ynu;

	private List<Element> oMbC1wJdj4D;

	private object zYtC1Q8Zj8y;

	private object tqiC16rDxMo;

	private bool Ak8C1rWHrXm = true;

	private bool t3tC1Xmb7yE = true;

	[CompilerGenerated]
	private ObservableCollection<WaterTankWallItem> KDsC10hZUbZ = new ObservableCollection<WaterTankWallItem>();

	private object dyeC12wSiav;

	private bool EYnC1fEa5Rg;

	[CompilerGenerated]
	private ObservableCollection<string> b9iC1IxrJh1 = new ObservableCollection<string>();

	[CompilerGenerated]
	private ObservableCollection<string> eRPC1yxymgU = new ObservableCollection<string>();

	[CompilerGenerated]
	private ObservableCollection<string> TH2C1SLRi03 = new ObservableCollection<string>();

	[CompilerGenerated]
	private ObservableCollection<WaterTankWallDetailModel> I7QC1WIlnKt = new ObservableCollection<WaterTankWallDetailModel>();

	private WaterTankWallDetailModel Yi8C18VRlDC;

	private Model3DGroup FViC15fmvFQ = new Model3DGroup();

	private double NPoC1uI5QUf = 0.25;

	private bool pHxC11b02lY = true;

	private bool K1XC178MFdn = true;

	private bool MO1C1O3SBYI = true;

	[CompilerGenerated]
	private readonly ICommand aogC1q7I2PA;

	[CompilerGenerated]
	private readonly ICommand k6ZC1gbhK4Z;

	[CompilerGenerated]
	private readonly ICommand AyRC1ayTGDg;

	[CompilerGenerated]
	private readonly ICommand YDdC1KY3Vqn;

	[CompilerGenerated]
	private readonly ICommand QljC1EmD8AB;

	[CompilerGenerated]
	private Action ajlC14Z3AmR;

	private static object gdepMRwYXh78SlUUAkM7;

	public bool ShowFullTank3D
	{
		get
		{
			return Ak8C1rWHrXm;
		}
		set
		{
			Ak8C1rWHrXm = value;
			OnPropertyChanged("ShowFullTank3D");
			ky4C1mn0n8T();
		}
	}

	public bool Is3DDirty
	{
		get
		{
			return t3tC1Xmb7yE;
		}
		set
		{
			t3tC1Xmb7yE = value;
		}
	}

	public WaterTankWallDetailModel Model
	{
		get
		{
			return (WaterTankWallDetailModel)sKeC1hT2ynu;
		}
		set
		{
			sKeC1hT2ynu = value;
			OnPropertyChanged("Model");
		}
	}

	public ObservableCollection<WaterTankWallItem> WallItems
	{
		[CompilerGenerated]
		get
		{
			return KDsC10hZUbZ;
		}
		[CompilerGenerated]
		set
		{
			KDsC10hZUbZ = value;
		}
	}

	public WaterTankWallItem SelectedWallItem
	{
		get
		{
			return (WaterTankWallItem)dyeC12wSiav;
		}
		set
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected O, but got Unknown
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Expected O, but got Unknown
			if (dyeC12wSiav != null)
			{
				((ObservableObject)dyeC12wSiav).PropertyChanged -= new PropertyChangedEventHandler(iyjC1H16gct);
			}
			dyeC12wSiav = value;
			if (dyeC12wSiav != null)
			{
				((ObservableObject)dyeC12wSiav).PropertyChanged += new PropertyChangedEventHandler(iyjC1H16gct);
				((WaterTankWallDetailModel)sKeC1hT2ynu).CurrentWall = (WaterTankWallItem)dyeC12wSiav;
			}
			OnPropertyChanged("SelectedWallItem");
			UpdateCanvas();
			oHvC1jnQydb();
		}
	}

	public ObservableCollection<string> BarDiameters
	{
		[CompilerGenerated]
		get
		{
			return b9iC1IxrJh1;
		}
		[CompilerGenerated]
		set
		{
			b9iC1IxrJh1 = value;
		}
	}

	public ObservableCollection<string> StandardHookTypes
	{
		[CompilerGenerated]
		get
		{
			return eRPC1yxymgU;
		}
		[CompilerGenerated]
		set
		{
			eRPC1yxymgU = value;
		}
	}

	public ObservableCollection<string> StirrupHookTypes
	{
		[CompilerGenerated]
		get
		{
			return TH2C1SLRi03;
		}
		[CompilerGenerated]
		set
		{
			TH2C1SLRi03 = value;
		}
	}

	public ObservableCollection<WaterTankWallDetailModel> PresetList
	{
		[CompilerGenerated]
		get
		{
			return I7QC1WIlnKt;
		}
		[CompilerGenerated]
		set
		{
			I7QC1WIlnKt = value;
		}
	}

	public WaterTankWallDetailModel SelectedPreset
	{
		get
		{
			return Yi8C18VRlDC;
		}
		set
		{
			if (Yi8C18VRlDC == value)
			{
				return;
			}
			Yi8C18VRlDC = value;
			OnPropertyChanged("SelectedPreset");
			if (value == null || EYnC1fEa5Rg)
			{
				return;
			}
			EYnC1fEa5Rg = true;
			try
			{
				WaterTankConfigStorage.qVACuwQXuAh((WaterTankWallDetailModel)sKeC1hT2ynu, value);
				if (dyeC12wSiav != null)
				{
					((WaterTankWallItem)dyeC12wSiav).CopySettingsFrom((WaterTankWallDetailModel)sKeC1hT2ynu);
				}
				System.Collections.Generic.IEnumerator<WaterTankWallItem> enumerator = ((Collection<WaterTankWallItem>)(object)WallItems).GetEnumerator();
				try
				{
					while (((System.Collections.IEnumerator)enumerator).MoveNext())
					{
						enumerator.Current.CopySettingsFrom((WaterTankWallDetailModel)sKeC1hT2ynu);
					}
				}
				finally
				{
					((System.IDisposable)enumerator)?.Dispose();
				}
			}
			finally
			{
				EYnC1fEa5Rg = false;
			}
			UpdateCanvas();
			oHvC1jnQydb();
		}
	}

	public Model3DGroup Scene3D
	{
		get
		{
			return FViC15fmvFQ;
		}
		set
		{
			FViC15fmvFQ = value;
			OnPropertyChanged("Scene3D");
		}
	}

	public double ConcreteOpacity
	{
		get
		{
			return NPoC1uI5QUf;
		}
		set
		{
			NPoC1uI5QUf = value;
			OnPropertyChanged("ConcreteOpacity");
			ky4C1mn0n8T();
		}
	}

	public bool ShowVerticalRebar3D
	{
		get
		{
			return ((WaterTankWallDetailModel)sKeC1hT2ynu).ShowVerticalRebar3D;
		}
		set
		{
			((WaterTankWallDetailModel)sKeC1hT2ynu).ShowVerticalRebar3D = value;
			OnPropertyChanged("ShowVerticalRebar3D");
			ky4C1mn0n8T();
		}
	}

	public bool ShowHorizontalRebar3D
	{
		get
		{
			return ((WaterTankWallDetailModel)sKeC1hT2ynu).ShowHorizontalRebar3D;
		}
		set
		{
			((WaterTankWallDetailModel)sKeC1hT2ynu).ShowHorizontalRebar3D = value;
			OnPropertyChanged("ShowHorizontalRebar3D");
			ky4C1mn0n8T();
		}
	}

	public bool ShowCLinks3D
	{
		get
		{
			return ((WaterTankWallDetailModel)sKeC1hT2ynu).ShowCLinks3D;
		}
		set
		{
			((WaterTankWallDetailModel)sKeC1hT2ynu).ShowCLinks3D = value;
			OnPropertyChanged("ShowCLinks3D");
			ky4C1mn0n8T();
		}
	}

	public bool ShowHaunch3D
	{
		get
		{
			return ((WaterTankWallDetailModel)sKeC1hT2ynu).ShowHaunch3D;
		}
		set
		{
			((WaterTankWallDetailModel)sKeC1hT2ynu).ShowHaunch3D = value;
			OnPropertyChanged("ShowHaunch3D");
			ky4C1mn0n8T();
		}
	}

	public bool ShowConcrete3D
	{
		get
		{
			return ((WaterTankWallDetailModel)sKeC1hT2ynu).ShowConcrete3D;
		}
		set
		{
			((WaterTankWallDetailModel)sKeC1hT2ynu).ShowConcrete3D = value;
			OnPropertyChanged("ShowConcrete3D");
			ky4C1mn0n8T();
		}
	}

	public bool ShowBottomHaunchPlan
	{
		get
		{
			return pHxC11b02lY;
		}
		set
		{
			pHxC11b02lY = value;
			OnPropertyChanged("ShowBottomHaunchPlan");
			oHvC1jnQydb();
		}
	}

	public bool ShowCornerHaunchPlan
	{
		get
		{
			return K1XC178MFdn;
		}
		set
		{
			K1XC178MFdn = value;
			OnPropertyChanged("ShowCornerHaunchPlan");
			oHvC1jnQydb();
		}
	}

	public bool ShowDimensionsPlan
	{
		get
		{
			return MO1C1O3SBYI;
		}
		set
		{
			MO1C1O3SBYI = value;
			OnPropertyChanged("ShowDimensionsPlan");
			oHvC1jnQydb();
		}
	}

	public ICommand SavePresetCommand
	{
		[CompilerGenerated]
		get
		{
			return aogC1q7I2PA;
		}
	}

	public ICommand DeletePresetCommand
	{
		[CompilerGenerated]
		get
		{
			return k6ZC1gbhK4Z;
		}
	}

	public ICommand CreateRebarCommand
	{
		[CompilerGenerated]
		get
		{
			return AyRC1ayTGDg;
		}
	}

	public ICommand ResetViewCommand
	{
		[CompilerGenerated]
		get
		{
			return YDdC1KY3Vqn;
		}
	}

	public ICommand CopyConfigToSameSizeCommand
	{
		[CompilerGenerated]
		get
		{
			return QljC1EmD8AB;
		}
	}

	public event Action RequestClose
	{
		[CompilerGenerated]
		add
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			Action val = ajlC14Z3AmR;
			Action val2;
			do
			{
				val2 = val;
				Action val3 = (Action)System.Delegate.Combine((System.Delegate)(object)val2, (System.Delegate)(object)value);
				val = Interlocked.CompareExchange<Action>(ref ajlC14Z3AmR, val3, val2);
			}
			while (val != val2);
		}
		[CompilerGenerated]
		remove
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			Action val = ajlC14Z3AmR;
			Action val2;
			do
			{
				val2 = val;
				Action val3 = (Action)System.Delegate.Remove((System.Delegate)(object)val2, (System.Delegate)(object)value);
				val = Interlocked.CompareExchange<Action>(ref ajlC14Z3AmR, val3, val2);
			}
			while (val != val2);
		}
	}

	private void iyjC1H16gct(object sender, PropertyChangedEventArgs e)
	{
		if (EYnC1fEa5Rg)
		{
			return;
		}
		if (sender is WaterTankWallItem waterTankWallItem)
		{
			EYnC1fEa5Rg = true;
			try
			{
				System.Collections.Generic.IEnumerator<WaterTankWallItem> enumerator = ((Collection<WaterTankWallItem>)(object)WallItems).GetEnumerator();
				try
				{
					while (((System.Collections.IEnumerator)enumerator).MoveNext())
					{
						WaterTankWallItem current = enumerator.Current;
						if (current != waterTankWallItem)
						{
							current.CopySettingsFrom(waterTankWallItem);
						}
					}
				}
				finally
				{
					((System.IDisposable)enumerator)?.Dispose();
				}
				((WaterTankWallDetailModel)sKeC1hT2ynu).VerticalDiameter = waterTankWallItem.VerticalDiameter;
				((WaterTankWallDetailModel)sKeC1hT2ynu).VerticalSpacing = waterTankWallItem.VerticalSpacing;
				((WaterTankWallDetailModel)sKeC1hT2ynu).HorizontalDiameter = waterTankWallItem.HorizontalDiameter;
				((WaterTankWallDetailModel)sKeC1hT2ynu).HorizontalSpacing = waterTankWallItem.HorizontalSpacing;
				((WaterTankWallDetailModel)sKeC1hT2ynu).HasTopHookInner = waterTankWallItem.HasTopHookInner;
				((WaterTankWallDetailModel)sKeC1hT2ynu).TopHookLengthInner = waterTankWallItem.TopHookLengthInner;
				((WaterTankWallDetailModel)sKeC1hT2ynu).FlipTopHookInner = waterTankWallItem.FlipTopHookInner;
				((WaterTankWallDetailModel)sKeC1hT2ynu).HasTopHookOuter = waterTankWallItem.HasTopHookOuter;
				((WaterTankWallDetailModel)sKeC1hT2ynu).TopHookLengthOuter = waterTankWallItem.TopHookLengthOuter;
				((WaterTankWallDetailModel)sKeC1hT2ynu).FlipTopHookOuter = waterTankWallItem.FlipTopHookOuter;
				((WaterTankWallDetailModel)sKeC1hT2ynu).HasBottomHookInner = waterTankWallItem.HasBottomHookInner;
				((WaterTankWallDetailModel)sKeC1hT2ynu).BottomHookLengthInner = waterTankWallItem.BottomHookLengthInner;
				((WaterTankWallDetailModel)sKeC1hT2ynu).FlipBottomHookInner = waterTankWallItem.FlipBottomHookInner;
				((WaterTankWallDetailModel)sKeC1hT2ynu).HasBottomHookOuter = waterTankWallItem.HasBottomHookOuter;
				((WaterTankWallDetailModel)sKeC1hT2ynu).BottomHookLengthOuter = waterTankWallItem.BottomHookLengthOuter;
				((WaterTankWallDetailModel)sKeC1hT2ynu).FlipBottomHookOuter = waterTankWallItem.FlipBottomHookOuter;
				((WaterTankWallDetailModel)sKeC1hT2ynu).TopOffset = waterTankWallItem.TopOffset;
				((WaterTankWallDetailModel)sKeC1hT2ynu).BottomOffset = waterTankWallItem.BottomOffset;
				((WaterTankWallDetailModel)sKeC1hT2ynu).HasHorizontalHook = waterTankWallItem.HasHorizontalHook;
				((WaterTankWallDetailModel)sKeC1hT2ynu).HorizontalHookType = waterTankWallItem.HorizontalHookType;
				((WaterTankWallDetailModel)sKeC1hT2ynu).FlipHorizontalLayer = waterTankWallItem.FlipHorizontalLayer;
				((WaterTankWallDetailModel)sKeC1hT2ynu).HasCLink = waterTankWallItem.HasCLink;
				((WaterTankWallDetailModel)sKeC1hT2ynu).CLinkDiameter = waterTankWallItem.CLinkDiameter;
				((WaterTankWallDetailModel)sKeC1hT2ynu).CLinkVerticalSpacing = waterTankWallItem.CLinkVerticalSpacing;
				((WaterTankWallDetailModel)sKeC1hT2ynu).CLinkHorizontalSpacing = waterTankWallItem.CLinkHorizontalSpacing;
				((WaterTankWallDetailModel)sKeC1hT2ynu).FlipCLinkHook = waterTankWallItem.FlipCLinkHook;
				((WaterTankWallDetailModel)sKeC1hT2ynu).CLinkHookType = waterTankWallItem.CLinkHookType;
				((WaterTankWallDetailModel)sKeC1hT2ynu).CLinkStartRow = waterTankWallItem.CLinkStartRow;
				((WaterTankWallDetailModel)sKeC1hT2ynu).CLinkSkipTopRow = waterTankWallItem.CLinkSkipTopRow;
			}
			finally
			{
				EYnC1fEa5Rg = false;
			}
		}
		UpdateCanvas();
		oHvC1jnQydb();
	}

	public WaterTankWallDetailingViewModel(Document document_1, WaterTankWallDetailModel waterTankWallDetailModel_1, List<WaterTankWallItem> list_1, List<Element> list_2)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Expected O, but got Unknown
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected O, but got Unknown
		VURC1GpjS2J = document_1;
		sKeC1hT2ynu = waterTankWallDetailModel_1;
		oMbC1wJdj4D = list_2 ?? new List<Element>();
		if (list_1 != null)
		{
			var enumerator = list_1.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					WaterTankWallItem current = enumerator.Current;
					current.CopySettingsFrom((WaterTankWallDetailModel)sKeC1hT2ynu);
					current.PropertyChanged += new PropertyChangedEventHandler(iyjC1H16gct);
					((Collection<WaterTankWallItem>)(object)WallItems).Add(current);
					((Collection<WaterTankWallItem>)(object)((WaterTankWallDetailModel)sKeC1hT2ynu).SelectedWalls).Add(current);
				}
			}
			finally
			{
				((System.IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
			}
		}
		dnnC1Clmfl9();
		C0iC1ilIIgW();
		P2yC1eQFH2L();
		dyeC12wSiav = Enumerable.FirstOrDefault<WaterTankWallItem>((System.Collections.Generic.IEnumerable<WaterTankWallItem>)WallItems);
		if (dyeC12wSiav != null)
		{
			((WaterTankWallDetailModel)sKeC1hT2ynu).CurrentWall = (WaterTankWallItem)dyeC12wSiav;
		}
		((ObservableObject)sKeC1hT2ynu).PropertyChanged += new PropertyChangedEventHandler(xFHC1R57ZYF);
		aogC1q7I2PA = (ICommand)(object)new BeamRelayCommand(dxLC1JalO0G);
		k6ZC1gbhK4Z = (ICommand)(object)new BeamRelayCommand(etNC1DluQOJ);
		AyRC1ayTGDg = (ICommand)(object)new BeamRelayCommand(f8dC1b2rZdk);
		YDdC1KY3Vqn = (ICommand)(object)new BeamRelayCommand(GvFC1vkhUcC);
		QljC1EmD8AB = (ICommand)(object)new BeamRelayCommand(raEC1B0FJhh);
	}

	public void VwlC1Ugymhd(Canvas canvas_0)
	{
		zYtC1Q8Zj8y = canvas_0;
		UpdateCanvas();
	}

	public void LqDC1L0GScp(Canvas canvas_0)
	{
		tqiC16rDxMo = canvas_0;
		oHvC1jnQydb();
	}

	private void dnnC1Clmfl9()
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		((Collection<string>)(object)BarDiameters).Clear();
		if (VURC1GpjS2J == null)
		{
			return;
		}
		var enumerator = Enumerable.ToList<RebarBarType>((System.Collections.Generic.IEnumerable<RebarBarType>)Enumerable.OrderBy<RebarBarType, double>(Enumerable.Cast<RebarBarType>((System.Collections.IEnumerable)new FilteredElementCollector(VURC1GpjS2J).OfClass(typeof(RebarBarType))), _003C_003Ec._003C_003E9__102_0 ?? (_003C_003Ec._003C_003E9__102_0 = _003C_003Ec._003C_003E9._003CLoadRebarTypes_003Eb__102_0))).GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string name = enumerator.Current.Name;
				if (!((Collection<string>)(object)BarDiameters).Contains(name))
				{
					((Collection<string>)(object)BarDiameters).Add(name);
				}
			}
		}
		finally
		{
			((System.IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
		}
		if (!Enumerable.Any<string>((System.Collections.Generic.IEnumerable<string>)BarDiameters))
		{
			string[] array = new string[12]
			{
				"D6", "D8", "D10", "D12", "D14", "D16", "D18", "D20", "D22", "D25",
				"D28", "D32"
			};
			foreach (string text in array)
			{
				((Collection<string>)(object)BarDiameters).Add(text);
			}
		}
	}

	private void C0iC1ilIIgW()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		((Collection<string>)(object)StandardHookTypes).Clear();
		((Collection<string>)(object)StirrupHookTypes).Clear();
		if (VURC1GpjS2J != null)
		{
			var enumerator = Enumerable.ToList<RebarHookType>(Enumerable.Cast<RebarHookType>((System.Collections.IEnumerable)new FilteredElementCollector(VURC1GpjS2J).OfClass(typeof(RebarHookType)))).GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					RebarHookType current = enumerator.Current;
					string name = current.Name;
					if (current.Style == RebarStyle.Standard && !((Collection<string>)(object)StandardHookTypes).Contains(name))
					{
						((Collection<string>)(object)StandardHookTypes).Add(name);
					}
					else if (current.Style == RebarStyle.StirrupTie && !((Collection<string>)(object)StirrupHookTypes).Contains(name))
					{
						((Collection<string>)(object)StirrupHookTypes).Add(name);
					}
				}
			}
			finally
			{
				((System.IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
			}
		}
		if (!Enumerable.Any<string>((System.Collections.Generic.IEnumerable<string>)StandardHookTypes))
		{
			((Collection<string>)(object)StandardHookTypes).Add("Standard - 90 deg.");
			((Collection<string>)(object)StandardHookTypes).Add("Standard - 180 deg.");
		}
		if (!Enumerable.Any<string>((System.Collections.Generic.IEnumerable<string>)StirrupHookTypes))
		{
			((Collection<string>)(object)StirrupHookTypes).Add("Stirrup/Tie - 135 deg.");
			((Collection<string>)(object)StirrupHookTypes).Add("Stirrup/Tie - 90 deg.");
			((Collection<string>)(object)StirrupHookTypes).Add("Stirrup/Tie - 180 deg.");
		}
	}

	private void P2yC1eQFH2L()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		EYnC1fEa5Rg = true;
		try
		{
			_003C_003Ec__DisplayClass104_0 _003C_003Ec__DisplayClass104_ = new _003C_003Ec__DisplayClass104_0();
			((Collection<WaterTankWallDetailModel>)(object)PresetList).Clear();
			var enumerator = WaterTankConfigStorage.spPCuG0vJBS().GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					WaterTankWallDetailModel current = enumerator.Current;
					((Collection<WaterTankWallDetailModel>)(object)PresetList).Add(current);
				}
			}
			finally
			{
				((System.IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
			}
			_003C_003Ec__DisplayClass104_.Lq4Rm2x8sj3 = WaterTankConfigStorage.fNxCubi9LuN();
			if (_003C_003Ec__DisplayClass104_.Lq4Rm2x8sj3 != null)
			{
				Yi8C18VRlDC = Enumerable.FirstOrDefault<WaterTankWallDetailModel>((System.Collections.Generic.IEnumerable<WaterTankWallDetailModel>)PresetList, (Func<WaterTankWallDetailModel, bool>)_003C_003Ec__DisplayClass104_.BmYRm0MplCA);
				OnPropertyChanged("SelectedPreset");
			}
		}
		finally
		{
			EYnC1fEa5Rg = false;
		}
	}

	public void UpdateCanvas()
	{
		Fj0C1NNQwcK();
		ky4C1mn0n8T();
	}

	private void sH5C1lpZpbE()
	{
		if (dyeC12wSiav == null)
		{
			return;
		}
		double thickness = ((WaterTankWallItem)dyeC12wSiav).Thickness;
		double height = ((WaterTankWallItem)dyeC12wSiav).Height;
		_ = ((WaterTankWallItem)dyeC12wSiav).Length;
		EYnC1fEa5Rg = true;
		try
		{
			System.Collections.Generic.IEnumerator<WaterTankWallItem> enumerator = ((Collection<WaterTankWallItem>)(object)WallItems).GetEnumerator();
			try
			{
				while (((System.Collections.IEnumerator)enumerator).MoveNext())
				{
					WaterTankWallItem current = enumerator.Current;
					if (current != dyeC12wSiav && Math.Abs(current.Thickness - thickness) < 5.0 && Math.Abs(current.Height - height) < 5.0)
					{
						current.CopySettingsFrom((WaterTankWallItem)dyeC12wSiav);
					}
				}
			}
			finally
			{
				((System.IDisposable)enumerator)?.Dispose();
			}
		}
		finally
		{
			EYnC1fEa5Rg = false;
		}
		UpdateCanvas();
		oHvC1jnQydb();
	}

	private void KEwC1MIWicf()
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass107_0 _003C_003Ec__DisplayClass107_ = new _003C_003Ec__DisplayClass107_0();
		_003C_003Ec__DisplayClass107_.f3KRmIJ9Pn0 = (string.IsNullOrWhiteSpace(((WaterTankWallDetailModel)sKeC1hT2ynu).Name) ? "CauHinhBeNuoc_1" : ((WaterTankWallDetailModel)sKeC1hT2ynu).Name.Trim());
		((WaterTankWallDetailModel)sKeC1hT2ynu).Name = _003C_003Ec__DisplayClass107_.f3KRmIJ9Pn0;
		WaterTankConfigStorage.Q1uCuBXmR0f((WaterTankWallDetailModel)sKeC1hT2ynu);
		EYnC1fEa5Rg = true;
		try
		{
			((Collection<WaterTankWallDetailModel>)(object)PresetList).Clear();
			var enumerator = WaterTankConfigStorage.spPCuG0vJBS().GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					WaterTankWallDetailModel current = enumerator.Current;
					((Collection<WaterTankWallDetailModel>)(object)PresetList).Add(current);
				}
			}
			finally
			{
				((System.IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
			}
			Yi8C18VRlDC = Enumerable.FirstOrDefault<WaterTankWallDetailModel>((System.Collections.Generic.IEnumerable<WaterTankWallDetailModel>)PresetList, (Func<WaterTankWallDetailModel, bool>)_003C_003Ec__DisplayClass107_.vmFRmfeP09V);
			OnPropertyChanged("SelectedPreset");
		}
		finally
		{
			EYnC1fEa5Rg = false;
		}
		TaskDialog.Show("HT Structural", "Đã lưu cấu hình '" + _003C_003Ec__DisplayClass107_.f3KRmIJ9Pn0 + "' thành công!");
	}

	private void z5SC19FVF8p()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (Yi8C18VRlDC == null)
		{
			return;
		}
		WaterTankConfigStorage.qXCCuh0imba(Yi8C18VRlDC.Name);
		EYnC1fEa5Rg = true;
		try
		{
			((Collection<WaterTankWallDetailModel>)(object)PresetList).Clear();
			var enumerator = WaterTankConfigStorage.spPCuG0vJBS().GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					WaterTankWallDetailModel current = enumerator.Current;
					((Collection<WaterTankWallDetailModel>)(object)PresetList).Add(current);
				}
			}
			finally
			{
				((System.IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
			}
			Yi8C18VRlDC = Enumerable.FirstOrDefault<WaterTankWallDetailModel>((System.Collections.Generic.IEnumerable<WaterTankWallDetailModel>)PresetList);
			OnPropertyChanged("SelectedPreset");
			if (Yi8C18VRlDC != null)
			{
				WaterTankConfigStorage.qVACuwQXuAh((WaterTankWallDetailModel)sKeC1hT2ynu, Yi8C18VRlDC);
				System.Collections.Generic.IEnumerator<WaterTankWallItem> enumerator2 = ((Collection<WaterTankWallItem>)(object)WallItems).GetEnumerator();
				try
				{
					while (((System.Collections.IEnumerator)enumerator2).MoveNext())
					{
						enumerator2.Current.CopySettingsFrom((WaterTankWallDetailModel)sKeC1hT2ynu);
					}
				}
				finally
				{
					((System.IDisposable)enumerator2)?.Dispose();
				}
			}
		}
		finally
		{
			EYnC1fEa5Rg = false;
		}
		UpdateCanvas();
		oHvC1jnQydb();
	}

	private void zZIC1xCrBBm()
	{
		if (VURC1GpjS2J != null && Enumerable.Any<WaterTankWallItem>((System.Collections.Generic.IEnumerable<WaterTankWallItem>)WallItems))
		{
			int num = 0;
			using (TransactionGroup transactionGroup = new TransactionGroup(VURC1GpjS2J, "Bố Trí Cốt Thép Vách Bể Nước"))
			{
				transactionGroup.Start();
				num = WaterTankWallRebarCreator.dwrCutqIJiP(VURC1GpjS2J, (WaterTankWallDetailModel)sKeC1hT2ynu, Enumerable.ToList<WaterTankWallItem>((System.Collections.Generic.IEnumerable<WaterTankWallItem>)WallItems));
				transactionGroup.Assimilate();
			}
			WaterTankConfigStorage.oYNCuD3677M(sKeC1hT2ynu);
			TaskDialog.Show("HT Structural", $"Đã hoàn thành bố trí {num} thanh cốt thép cho các vách bể nước!");
			Action obj = ajlC14Z3AmR;
			if (obj != null)
			{
				obj.Invoke();
			}
		}
	}

	public void ky4C1mn0n8T()
	{
		if (dyeC12wSiav != null || Enumerable.Any<WaterTankWallItem>((System.Collections.Generic.IEnumerable<WaterTankWallItem>)WallItems))
		{
			Scene3D = WaterTank3DPreviewBuilder.jjDCugfO1xX((WaterTankWallDetailModel)sKeC1hT2ynu, Enumerable.ToList<WaterTankWallItem>((System.Collections.Generic.IEnumerable<WaterTankWallItem>)WallItems), oMbC1wJdj4D, (WaterTankWallItem)dyeC12wSiav, NPoC1uI5QUf, Ak8C1rWHrXm, ((WaterTankWallDetailModel)sKeC1hT2ynu).ShowConcrete3D, ((WaterTankWallDetailModel)sKeC1hT2ynu).ShowWireframe3D, ((WaterTankWallDetailModel)sKeC1hT2ynu).ShowVerticalRebar3D, ((WaterTankWallDetailModel)sKeC1hT2ynu).ShowHorizontalRebar3D, ((WaterTankWallDetailModel)sKeC1hT2ynu).ShowCLinks3D, ((WaterTankWallDetailModel)sKeC1hT2ynu).ShowHaunch3D);
		}
	}

	public void oHvC1jnQydb()
	{
		//IL_13fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_1403: Unknown result type (might be due to invalid IL or missing references)
		//IL_141c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1435: Unknown result type (might be due to invalid IL or missing references)
		//IL_143e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1443: Unknown result type (might be due to invalid IL or missing references)
		//IL_144d: Expected O, but got Unknown
		//IL_144d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1454: Unknown result type (might be due to invalid IL or missing references)
		//IL_1459: Unknown result type (might be due to invalid IL or missing references)
		//IL_1463: Expected O, but got Unknown
		//IL_1463: Unknown result type (might be due to invalid IL or missing references)
		//IL_1472: Unknown result type (might be due to invalid IL or missing references)
		//IL_1473: Unknown result type (might be due to invalid IL or missing references)
		//IL_1478: Unknown result type (might be due to invalid IL or missing references)
		//IL_1487: Unknown result type (might be due to invalid IL or missing references)
		//IL_149b: Expected O, but got Unknown
		//IL_149d: Expected O, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Expected O, but got Unknown
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_112f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1134: Unknown result type (might be due to invalid IL or missing references)
		//IL_1140: Unknown result type (might be due to invalid IL or missing references)
		//IL_114f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1150: Unknown result type (might be due to invalid IL or missing references)
		//IL_115a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1167: Unknown result type (might be due to invalid IL or missing references)
		//IL_116c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1176: Expected O, but got Unknown
		//IL_1178: Expected O, but got Unknown
		//IL_1019: Unknown result type (might be due to invalid IL or missing references)
		//IL_101e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Expected O, but got Unknown
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_1031: Unknown result type (might be due to invalid IL or missing references)
		//IL_1036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Expected O, but got Unknown
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Expected O, but got Unknown
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Expected O, but got Unknown
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cbf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc1: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_0351: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		//IL_0363: Unknown result type (might be due to invalid IL or missing references)
		//IL_0365: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_036e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0373: Unknown result type (might be due to invalid IL or missing references)
		//IL_0380: Unknown result type (might be due to invalid IL or missing references)
		//IL_0385: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Unknown result type (might be due to invalid IL or missing references)
		//IL_039f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d5: Expected O, but got Unknown
		//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fe: Expected O, but got Unknown
		//IL_0431: Unknown result type (might be due to invalid IL or missing references)
		//IL_0436: Unknown result type (might be due to invalid IL or missing references)
		//IL_0441: Unknown result type (might be due to invalid IL or missing references)
		//IL_0446: Unknown result type (might be due to invalid IL or missing references)
		//IL_044b: Unknown result type (might be due to invalid IL or missing references)
		//IL_044d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0452: Unknown result type (might be due to invalid IL or missing references)
		//IL_045e: Unknown result type (might be due to invalid IL or missing references)
		//IL_046d: Unknown result type (might be due to invalid IL or missing references)
		//IL_046e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0478: Unknown result type (might be due to invalid IL or missing references)
		//IL_0485: Unknown result type (might be due to invalid IL or missing references)
		//IL_048a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0494: Expected O, but got Unknown
		//IL_0494: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04af: Expected O, but got Unknown
		//IL_04af: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e0: Expected O, but got Unknown
		//IL_04f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0509: Unknown result type (might be due to invalid IL or missing references)
		//IL_050e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0532: Unknown result type (might be due to invalid IL or missing references)
		//IL_0537: Unknown result type (might be due to invalid IL or missing references)
		//IL_0563: Unknown result type (might be due to invalid IL or missing references)
		//IL_0565: Unknown result type (might be due to invalid IL or missing references)
		//IL_0569: Unknown result type (might be due to invalid IL or missing references)
		//IL_056e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0573: Unknown result type (might be due to invalid IL or missing references)
		//IL_0575: Unknown result type (might be due to invalid IL or missing references)
		//IL_0577: Unknown result type (might be due to invalid IL or missing references)
		//IL_057b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0580: Unknown result type (might be due to invalid IL or missing references)
		//IL_0585: Unknown result type (might be due to invalid IL or missing references)
		//IL_0592: Unknown result type (might be due to invalid IL or missing references)
		//IL_0597: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05be: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e7: Expected O, but got Unknown
		//IL_05e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0604: Unknown result type (might be due to invalid IL or missing references)
		//IL_0610: Expected O, but got Unknown
		//IL_0643: Unknown result type (might be due to invalid IL or missing references)
		//IL_0648: Unknown result type (might be due to invalid IL or missing references)
		//IL_0653: Unknown result type (might be due to invalid IL or missing references)
		//IL_0658: Unknown result type (might be due to invalid IL or missing references)
		//IL_065d: Unknown result type (might be due to invalid IL or missing references)
		//IL_065f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0664: Unknown result type (might be due to invalid IL or missing references)
		//IL_0670: Unknown result type (might be due to invalid IL or missing references)
		//IL_067f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0680: Unknown result type (might be due to invalid IL or missing references)
		//IL_068a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0697: Unknown result type (might be due to invalid IL or missing references)
		//IL_069c: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a6: Expected O, but got Unknown
		//IL_06a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c1: Expected O, but got Unknown
		//IL_06c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f2: Expected O, but got Unknown
		//IL_0706: Unknown result type (might be due to invalid IL or missing references)
		//IL_071b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0720: Unknown result type (might be due to invalid IL or missing references)
		//IL_0744: Unknown result type (might be due to invalid IL or missing references)
		//IL_0749: Unknown result type (might be due to invalid IL or missing references)
		//IL_209c: Unknown result type (might be due to invalid IL or missing references)
		//IL_20a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0919: Unknown result type (might be due to invalid IL or missing references)
		//IL_091e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0997: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_10f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_152c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1531: Unknown result type (might be due to invalid IL or missing references)
		//IL_1558: Unknown result type (might be due to invalid IL or missing references)
		//IL_155d: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1107: Unknown result type (might be due to invalid IL or missing references)
		//IL_110c: Unknown result type (might be due to invalid IL or missing references)
		//IL_09cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_09dc: Expected O, but got Unknown
		//IL_09dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ec: Expected O, but got Unknown
		//IL_0a00: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a15: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a43: Unknown result type (might be due to invalid IL or missing references)
		//IL_1583: Unknown result type (might be due to invalid IL or missing references)
		//IL_1588: Unknown result type (might be due to invalid IL or missing references)
		//IL_1598: Unknown result type (might be due to invalid IL or missing references)
		//IL_159d: Unknown result type (might be due to invalid IL or missing references)
		//IL_15ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_15b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_15c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_15c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_15d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_15dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_15de: Unknown result type (might be due to invalid IL or missing references)
		//IL_15e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_15e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_15e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_15ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_15f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_15f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_15f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_15fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_1606: Expected O, but got Unknown
		//IL_1606: Unknown result type (might be due to invalid IL or missing references)
		//IL_1614: Unknown result type (might be due to invalid IL or missing references)
		//IL_1619: Unknown result type (might be due to invalid IL or missing references)
		//IL_1623: Expected O, but got Unknown
		//IL_1623: Unknown result type (might be due to invalid IL or missing references)
		//IL_1634: Unknown result type (might be due to invalid IL or missing references)
		//IL_1639: Unknown result type (might be due to invalid IL or missing references)
		//IL_1643: Expected O, but got Unknown
		//IL_1643: Unknown result type (might be due to invalid IL or missing references)
		//IL_1652: Unknown result type (might be due to invalid IL or missing references)
		//IL_1653: Unknown result type (might be due to invalid IL or missing references)
		//IL_1658: Unknown result type (might be due to invalid IL or missing references)
		//IL_1667: Unknown result type (might be due to invalid IL or missing references)
		//IL_167b: Expected O, but got Unknown
		//IL_167b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1684: Expected O, but got Unknown
		//IL_1d11: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d16: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d25: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d34: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d48: Unknown result type (might be due to invalid IL or missing references)
		//IL_16a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_16a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_16a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_16ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_16af: Unknown result type (might be due to invalid IL or missing references)
		//IL_16b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_16b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_16be: Unknown result type (might be due to invalid IL or missing references)
		//IL_16bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_16c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_16c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_16d3: Expected O, but got Unknown
		//IL_16d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_16dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_16e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_16ec: Expected O, but got Unknown
		//IL_16ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_16fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1702: Unknown result type (might be due to invalid IL or missing references)
		//IL_1709: Unknown result type (might be due to invalid IL or missing references)
		//IL_1710: Unknown result type (might be due to invalid IL or missing references)
		//IL_1719: Expected O, but got Unknown
		//IL_1734: Unknown result type (might be due to invalid IL or missing references)
		//IL_1736: Unknown result type (might be due to invalid IL or missing references)
		//IL_173d: Unknown result type (might be due to invalid IL or missing references)
		//IL_173f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1746: Unknown result type (might be due to invalid IL or missing references)
		//IL_1748: Unknown result type (might be due to invalid IL or missing references)
		//IL_174f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1751: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f4f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f54: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d60: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d65: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d6f: Expected O, but got Unknown
		//IL_1d6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d7f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d84: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d8e: Expected O, but got Unknown
		//IL_1d8e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d98: Unknown result type (might be due to invalid IL or missing references)
		//IL_1da2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dad: Unknown result type (might be due to invalid IL or missing references)
		//IL_1764: Unknown result type (might be due to invalid IL or missing references)
		//IL_1769: Unknown result type (might be due to invalid IL or missing references)
		//IL_176b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1770: Unknown result type (might be due to invalid IL or missing references)
		//IL_177f: Unknown result type (might be due to invalid IL or missing references)
		//IL_178e: Unknown result type (might be due to invalid IL or missing references)
		//IL_179e: Unknown result type (might be due to invalid IL or missing references)
		//IL_17a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_17ad: Expected O, but got Unknown
		//IL_17ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_17b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_17bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_17c6: Expected O, but got Unknown
		//IL_17c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_17d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_17de: Expected O, but got Unknown
		//IL_1e14: Expected O, but got Unknown
		//IL_188f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1894: Unknown result type (might be due to invalid IL or missing references)
		//IL_18c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_18d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_18d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_18e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_18ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_18f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_18fc: Expected O, but got Unknown
		//IL_18fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1908: Unknown result type (might be due to invalid IL or missing references)
		//IL_190d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1917: Expected O, but got Unknown
		//IL_1917: Unknown result type (might be due to invalid IL or missing references)
		//IL_193c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1946: Unknown result type (might be due to invalid IL or missing references)
		//IL_194f: Expected O, but got Unknown
		//IL_1963: Unknown result type (might be due to invalid IL or missing references)
		//IL_1978: Unknown result type (might be due to invalid IL or missing references)
		//IL_197d: Unknown result type (might be due to invalid IL or missing references)
		//IL_19a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_19a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a15: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a55: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a64: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a65: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a7f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a84: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a8e: Expected O, but got Unknown
		//IL_1a8e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a9a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1aa9: Expected O, but got Unknown
		//IL_1aa9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ace: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ad8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ae1: Expected O, but got Unknown
		//IL_1af5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b33: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b38: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b9d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ba2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bdd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bec: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bed: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bf7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c07: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c16: Expected O, but got Unknown
		//IL_1c16: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c22: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c27: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c31: Expected O, but got Unknown
		//IL_1c31: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c56: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c60: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c69: Expected O, but got Unknown
		//IL_1c7d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c92: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c97: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cbb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cc0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b28: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b2a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b35: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b52: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b57: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b60: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b67: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b71: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b83: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b90: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b9d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0baa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd3: Expected O, but got Unknown
		//IL_0bd3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bee: Expected O, but got Unknown
		//IL_0cd9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cdb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cdf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ced: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cfb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d02: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d07: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d10: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d15: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d22: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d27: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d2c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d30: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d34: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d39: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d40: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d45: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d46: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d53: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d54: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d5b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d63: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d64: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d70: Expected O, but got Unknown
		//IL_0d70: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e47: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e54: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e63: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e64: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e83: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e8d: Expected O, but got Unknown
		//IL_1e8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e94: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e9d: Expected O, but got Unknown
		//IL_1eb9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ec3: Expected O, but got Unknown
		//IL_0a80: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a82: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a86: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a90: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a92: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a94: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ade: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aeb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0afd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b07: Expected O, but got Unknown
		//IL_0b07: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b16: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b22: Expected O, but got Unknown
		//IL_105f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d99: Expected O, but got Unknown
		//IL_0d99: Unknown result type (might be due to invalid IL or missing references)
		//IL_107c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dbb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dc5: Expected O, but got Unknown
		//IL_0dc5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dd4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0df4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e08: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e13: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e43: Expected O, but got Unknown
		//IL_0e55: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e5f: Expected O, but got Unknown
		//IL_0e72: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e74: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e78: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e7d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e82: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e86: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e8b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e90: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e92: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e94: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eb3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eb5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eb7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ebb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ec0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ec5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ec7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ec9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ecd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ed2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ed7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ed9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ede: Unknown result type (might be due to invalid IL or missing references)
		//IL_0edf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ee4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ee5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ef4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ef5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0efc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0efd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f09: Expected O, but got Unknown
		//IL_0f09: Unknown result type (might be due to invalid IL or missing references)
		//IL_10aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_10af: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f26: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f2b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f35: Expected O, but got Unknown
		//IL_0f35: Unknown result type (might be due to invalid IL or missing references)
		//IL_10c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_10cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f52: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f57: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f61: Expected O, but got Unknown
		//IL_0f61: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f70: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f81: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f90: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fa4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0faf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fdf: Expected O, but got Unknown
		//IL_0ff1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ffb: Expected O, but got Unknown
		_003C_003Ec__DisplayClass111_0 _003C_003Ec__DisplayClass111_ = new _003C_003Ec__DisplayClass111_0();
		_003C_003Ec__DisplayClass111_.JvkRm7dGeFb = this;
		if (tqiC16rDxMo == null)
		{
			return;
		}
		((Panel)tqiC16rDxMo).Children.Clear();
		if (!Enumerable.Any<WaterTankWallItem>((System.Collections.Generic.IEnumerable<WaterTankWallItem>)WallItems))
		{
			return;
		}
		double num = ((((FrameworkElement)tqiC16rDxMo).ActualWidth <= 0.0) ? 850.0 : ((FrameworkElement)tqiC16rDxMo).ActualWidth);
		_003C_003Ec__DisplayClass111_.hjQRm5Q9d9i = ((((FrameworkElement)tqiC16rDxMo).ActualHeight <= 0.0) ? 550.0 : ((FrameworkElement)tqiC16rDxMo).ActualHeight);
		_003C_003Ec__DisplayClass111_.ULLRmWQtF6N = 1.7976931348623157E+308;
		double num2 = -1.7976931348623157E+308;
		_003C_003Ec__DisplayClass111_.bfGRm1eNDuv = 1.7976931348623157E+308;
		double num3 = -1.7976931348623157E+308;
		System.Collections.Generic.IEnumerator<WaterTankWallItem> enumerator = ((Collection<WaterTankWallItem>)(object)WallItems).GetEnumerator();
		try
		{
			while (((System.Collections.IEnumerator)enumerator).MoveNext())
			{
				WaterTankWallItem current = enumerator.Current;
				if (current.StartPoint != null && current.EndPoint != null)
				{
					_003C_003Ec__DisplayClass111_.ULLRmWQtF6N = Math.Min(_003C_003Ec__DisplayClass111_.ULLRmWQtF6N, Math.Min(current.StartPoint.X, current.EndPoint.X));
					num2 = Math.Max(num2, Math.Max(current.StartPoint.X, current.EndPoint.X));
					_003C_003Ec__DisplayClass111_.bfGRm1eNDuv = Math.Min(_003C_003Ec__DisplayClass111_.bfGRm1eNDuv, Math.Min(current.StartPoint.Y, current.EndPoint.Y));
					num3 = Math.Max(num3, Math.Max(current.StartPoint.Y, current.EndPoint.Y));
				}
			}
		}
		finally
		{
			((System.IDisposable)enumerator)?.Dispose();
		}
		double num4 = Math.Max(1.0, num2 - _003C_003Ec__DisplayClass111_.ULLRmWQtF6N);
		double num5 = Math.Max(1.0, num3 - _003C_003Ec__DisplayClass111_.bfGRm1eNDuv);
		double num6 = 60.0;
		double num7 = (num - 120.0) / num4;
		double num8 = (_003C_003Ec__DisplayClass111_.hjQRm5Q9d9i - 120.0) / num5;
		_003C_003Ec__DisplayClass111_.YlkRm8hmEHP = Math.Min(num7, num8);
		_003C_003Ec__DisplayClass111_.X7YRmSkhNcR = num6 + (num - 120.0 - num4 * _003C_003Ec__DisplayClass111_.YlkRm8hmEHP) * 0.5;
		_003C_003Ec__DisplayClass111_.X4mRmusCJDJ = num6 + (_003C_003Ec__DisplayClass111_.hjQRm5Q9d9i - 120.0 - num5 * _003C_003Ec__DisplayClass111_.YlkRm8hmEHP) * 0.5;
		Rectangle val = new Rectangle
		{
			Width = num4 * _003C_003Ec__DisplayClass111_.YlkRm8hmEHP + 40.0,
			Height = num5 * _003C_003Ec__DisplayClass111_.YlkRm8hmEHP + 40.0,
			Fill = (Brush)new SolidColorBrush(Color.FromArgb((byte)30, (byte)30, (byte)41, (byte)59)),
			Stroke = (Brush)new SolidColorBrush(Color.FromRgb((byte)51, (byte)65, (byte)85)),
			StrokeThickness = 1.0
		};
		DoubleCollection val2 = new DoubleCollection();
		val2.Add(4.0);
		val2.Add(4.0);
		((Shape)val).StrokeDashArray = val2;
		Rectangle val3 = val;
		Canvas.SetLeft((UIElement)(object)val3, _003C_003Ec__DisplayClass111_.X7YRmSkhNcR - 20.0);
		Canvas.SetTop((UIElement)(object)val3, _003C_003Ec__DisplayClass111_.X4mRmusCJDJ - 20.0);
		((Panel)tqiC16rDxMo).Children.Add((UIElement)(object)val3);
		enumerator = ((Collection<WaterTankWallItem>)(object)WallItems).GetEnumerator();
		Size desiredSize;
		try
		{
			Vector val7 = default(Vector);
			Point val16 = default(Point);
			Point val49 = default(Point);
			while (((System.Collections.IEnumerator)enumerator).MoveNext())
			{
				WaterTankWallItem current2 = enumerator.Current;
				_003C_003Ec__DisplayClass111_1 _003C_003Ec__DisplayClass111_2 = new _003C_003Ec__DisplayClass111_1();
				_003C_003Ec__DisplayClass111_2.E8IRmgvIHY3 = _003C_003Ec__DisplayClass111_;
				if (current2.StartPoint == null || current2.EndPoint == null)
				{
					continue;
				}
				bool flag = current2 == dyeC12wSiav;
				Point val4 = _003C_003Ec__DisplayClass111_2.E8IRmgvIHY3.XF1RmyipGJx(current2.StartPoint);
				Point val5 = _003C_003Ec__DisplayClass111_2.E8IRmgvIHY3.XF1RmyipGJx(current2.EndPoint);
				Vector val6 = val5 - val4;
				if (val6.Length < 0.001)
				{
					continue;
				}
				val6.Normalize();
				val7 = new Vector(0.0 - val6.Y, val6.X);
				double num9 = Math.Max(4.0, current2.Thickness.UkxndTOb2wG() * _003C_003Ec__DisplayClass111_2.E8IRmgvIHY3.YlkRm8hmEHP * 0.5);
				Point val8 = val4 + val7 * num9;
				Point val9 = val5 + val7 * num9;
				Point val10 = val5 - val7 * num9;
				Point val11 = val4 - val7 * num9;
				Polygon val12 = new Polygon();
				PointCollection val13 = new PointCollection();
				val13.Add(val8);
				val13.Add(val9);
				val13.Add(val10);
				val13.Add(val11);
				val12.Points = val13;
				((Shape)val12).Fill = (Brush)((!flag) ? new SolidColorBrush(Color.FromRgb((byte)30, (byte)41, (byte)59)) : new SolidColorBrush(Color.FromArgb((byte)90, (byte)56, (byte)189, (byte)248)));
				((Shape)val12).Stroke = (Brush)((!flag) ? new SolidColorBrush(Color.FromRgb((byte)100, (byte)116, (byte)139)) : new SolidColorBrush(Color.FromRgb((byte)56, (byte)189, (byte)248)));
				((Shape)val12).StrokeThickness = ((!flag) ? 1.2 : 2.5);
				((FrameworkElement)val12).Cursor = Cursors.Hand;
				((FrameworkElement)val12).ToolTip = $"{current2.Mark}: {current2.Length:0} x {current2.Thickness:0} x {current2.Height:0} mm";
				Polygon val14 = val12;
				_003C_003Ec__DisplayClass111_2.nUhRmqb5pmg = current2;
				((UIElement)val14).MouseLeftButtonDown += new MouseButtonEventHandler(_003C_003Ec__DisplayClass111_2.BgGRmOlWUdS);
				((Panel)tqiC16rDxMo).Children.Add((UIElement)(object)val14);
				Point val15 = _003C_003Ec__DisplayClass111_2.E8IRmgvIHY3.XF1RmyipGJx(new XYZ((_003C_003Ec__DisplayClass111_2.E8IRmgvIHY3.ULLRmWQtF6N + num2) * 0.5, (_003C_003Ec__DisplayClass111_2.E8IRmgvIHY3.bfGRm1eNDuv + num3) * 0.5, 0.0));
				val16 = new Point((val4.X + val5.X) * 0.5, (val4.Y + val5.Y) * 0.5);
				Vector val17 = val15 - val16;
				Vector val18 = ((val7.X * val17.X + val7.Y * val17.Y < 0.0) ? (-val7) : val7);
				Vector val19 = -val18;
				if (flag)
				{
					Point val20 = val4 + val18 * num9;
					Point val21 = val5 + val18 * num9;
					((Panel)tqiC16rDxMo).Children.Add((UIElement)new Line
					{
						X1 = val20.X,
						Y1 = val20.Y,
						X2 = val21.X,
						Y2 = val21.Y,
						Stroke = (Brush)new SolidColorBrush(Color.FromRgb((byte)16, (byte)185, (byte)129)),
						StrokeThickness = 3.5,
						StrokeStartLineCap = (PenLineCap)2,
						StrokeEndLineCap = (PenLineCap)2,
						IsHitTestVisible = false
					});
					Point val22 = new Point((val20.X + val21.X) * 0.5, (val20.Y + val21.Y) * 0.5) + val18 * 8.0;
					TextBlock val23 = new TextBlock
					{
						Text = "C1 (Trong)",
						FontSize = 9.0,
						FontWeight = FontWeights.Bold,
						Foreground = (Brush)new SolidColorBrush(Color.FromRgb((byte)16, (byte)185, (byte)129)),
						Background = (Brush)new SolidColorBrush(Color.FromArgb((byte)220, (byte)15, (byte)23, (byte)42)),
						Padding = new Thickness(3.0, 1.0, 3.0, 1.0)
					};
					((UIElement)val23).Measure(new Size(1.0 / 0.0, 1.0 / 0.0));
					double x = val22.X;
					desiredSize = ((UIElement)val23).DesiredSize;
					Canvas.SetLeft((UIElement)(object)val23, x - desiredSize.Width * 0.5);
					double y = val22.Y;
					desiredSize = ((UIElement)val23).DesiredSize;
					Canvas.SetTop((UIElement)(object)val23, y - desiredSize.Height * 0.5);
					((Panel)tqiC16rDxMo).Children.Add((UIElement)(object)val23);
					Point val24 = val4 + val19 * num9;
					Point val25 = val5 + val19 * num9;
					((Panel)tqiC16rDxMo).Children.Add((UIElement)new Line
					{
						X1 = val24.X,
						Y1 = val24.Y,
						X2 = val25.X,
						Y2 = val25.Y,
						Stroke = (Brush)new SolidColorBrush(Color.FromRgb((byte)245, (byte)158, (byte)11)),
						StrokeThickness = 3.5,
						StrokeStartLineCap = (PenLineCap)2,
						StrokeEndLineCap = (PenLineCap)2,
						IsHitTestVisible = false
					});
					Point val26 = new Point((val24.X + val25.X) * 0.5, (val24.Y + val25.Y) * 0.5) + val19 * 8.0;
					TextBlock val27 = new TextBlock
					{
						Text = "C2 (Ngoài)",
						FontSize = 9.0,
						FontWeight = FontWeights.Bold,
						Foreground = (Brush)new SolidColorBrush(Color.FromRgb((byte)245, (byte)158, (byte)11)),
						Background = (Brush)new SolidColorBrush(Color.FromArgb((byte)220, (byte)15, (byte)23, (byte)42)),
						Padding = new Thickness(3.0, 1.0, 3.0, 1.0)
					};
					((UIElement)val27).Measure(new Size(1.0 / 0.0, 1.0 / 0.0));
					double x2 = val26.X;
					desiredSize = ((UIElement)val27).DesiredSize;
					Canvas.SetLeft((UIElement)(object)val27, x2 - desiredSize.Width * 0.5);
					double y2 = val26.Y;
					desiredSize = ((UIElement)val27).DesiredSize;
					Canvas.SetTop((UIElement)(object)val27, y2 - desiredSize.Height * 0.5);
					((Panel)tqiC16rDxMo).Children.Add((UIElement)(object)val27);
				}
				if (pHxC11b02lY && ((WaterTankWallDetailModel)sKeC1hT2ynu).EnableBottomHaunch)
				{
					double num10 = ((((WaterTankWallDetailModel)sKeC1hT2ynu).BottomHaunchSpacing <= 0.0) ? 200.0 : ((WaterTankWallDetailModel)sKeC1hT2ynu).BottomHaunchSpacing);
					double num11 = ((((WaterTankWallDetailModel)sKeC1hT2ynu).CoverStartEnd <= 0.0) ? 25.0 : ((WaterTankWallDetailModel)sKeC1hT2ynu).CoverStartEnd);
					double num12 = num11;
					double num13 = num11;
					System.Collections.Generic.IEnumerator<WaterTankWallItem> enumerator2 = ((Collection<WaterTankWallItem>)(object)WallItems).GetEnumerator();
					try
					{
						while (((System.Collections.IEnumerator)enumerator2).MoveNext())
						{
							WaterTankWallItem current3 = enumerator2.Current;
							if (current3 != current2 && current3.StartPoint != null && current3.EndPoint != null)
							{
								if (!(eEYC1PlUKBq(current2.StartPoint, current3.StartPoint, current3.EndPoint) >= 1.0))
								{
									num12 = Math.Max(num12, current3.Thickness * 0.5 + num11);
								}
								if (eEYC1PlUKBq(current2.EndPoint, current3.StartPoint, current3.EndPoint) < 1.0)
								{
									num13 = Math.Max(num13, current3.Thickness * 0.5 + num11);
								}
							}
						}
					}
					finally
					{
						((System.IDisposable)enumerator2)?.Dispose();
					}
					double num14 = current2.Length - num12 - num13;
					if (!(num14 <= 100.0))
					{
						_003C_003Ec__DisplayClass111_2 _003C_003Ec__DisplayClass111_3 = new _003C_003Ec__DisplayClass111_2();
						_003C_003Ec__DisplayClass111_3.BBtRmoCWNGr = _003C_003Ec__DisplayClass111_2;
						int num15 = Math.Max(2, (int)(num14 / num10) + 1);
						double num16 = num12.UkxndTOb2wG() * _003C_003Ec__DisplayClass111_3.BBtRmoCWNGr.E8IRmgvIHY3.YlkRm8hmEHP;
						double num17 = num14.UkxndTOb2wG() * _003C_003Ec__DisplayClass111_3.BBtRmoCWNGr.E8IRmgvIHY3.YlkRm8hmEHP;
						double num18 = num17 / (double)(num15 - 1);
						double num19 = Math.Max(16.0, (((WaterTankWallDetailModel)sKeC1hT2ynu).BottomHaunchL3 + 200.0).UkxndTOb2wG() * _003C_003Ec__DisplayClass111_3.BBtRmoCWNGr.E8IRmgvIHY3.YlkRm8hmEHP);
						for (int i = 0; i < num15; i++)
						{
							Point val28 = val4 + val6 * (num16 + (double)i * num18);
							if (current2.HasHaunchSide1)
							{
								Point val29 = val28 + val18 * num9;
								Point val30 = val28 + val18 * (num9 + num19);
								((Panel)tqiC16rDxMo).Children.Add((UIElement)new Line
								{
									X1 = val29.X,
									Y1 = val29.Y,
									X2 = val30.X,
									Y2 = val30.Y,
									Stroke = (Brush)new SolidColorBrush(Color.FromRgb((byte)16, (byte)185, (byte)129)),
									StrokeThickness = 1.4,
									IsHitTestVisible = false
								});
							}
							if (current2.HasHaunchSide2)
							{
								Point val31 = val28 + val19 * num9;
								Point val32 = val28 + val19 * (num9 + num19);
								((Panel)tqiC16rDxMo).Children.Add((UIElement)new Line
								{
									X1 = val31.X,
									Y1 = val31.Y,
									X2 = val32.X,
									Y2 = val32.Y,
									Stroke = (Brush)new SolidColorBrush(Color.FromRgb((byte)16, (byte)185, (byte)129)),
									StrokeThickness = 1.4,
									IsHitTestVisible = false
								});
							}
						}
						Point val33 = val4 + val6 * num16 + val18 * num9;
						Point val34 = val4 + val6 * (num16 + num17) + val18 * num9;
						Point val35 = val34 + val18 * num19;
						Point val36 = val33 + val18 * num19;
						Polygon val37 = new Polygon();
						PointCollection val38 = new PointCollection();
						val38.Add(val33);
						val38.Add(val34);
						val38.Add(val35);
						val38.Add(val36);
						val37.Points = val38;
						((Shape)val37).Fill = (Brush)((!current2.HasHaunchSide1) ? new SolidColorBrush(Color.FromArgb((byte)12, (byte)148, (byte)163, (byte)184)) : new SolidColorBrush(Color.FromArgb((byte)20, (byte)16, (byte)185, (byte)129)));
						((Shape)val37).Stroke = (Brush)(current2.HasHaunchSide1 ? new SolidColorBrush(Color.FromArgb((byte)90, (byte)16, (byte)185, (byte)129)) : new SolidColorBrush(Color.FromArgb((byte)60, (byte)148, (byte)163, (byte)184)));
						((Shape)val37).StrokeThickness = 1.2;
						object strokeDashArray;
						if (!current2.HasHaunchSide1)
						{
							DoubleCollection val39 = new DoubleCollection();
							val39.Add(3.0);
							val39.Add(3.0);
							strokeDashArray = (object)val39;
						}
						else
						{
							strokeDashArray = null;
						}
						((Shape)val37).StrokeDashArray = (DoubleCollection)strokeDashArray;
						((FrameworkElement)val37).Cursor = Cursors.Hand;
						((FrameworkElement)val37).ToolTip = current2.Mark + " - CẠNH 1 (MẶT TRONG BỂ): Click để " + (current2.HasHaunchSide1 ? "TẮT" : "BẬT") + " Thép Nách Trong";
						Polygon val40 = val37;
						_003C_003Ec__DisplayClass111_3.bsgRmENS9EN = current2;
						((UIElement)val40).MouseLeftButtonDown += new MouseButtonEventHandler(_003C_003Ec__DisplayClass111_3.LOxRmawu78T);
						((Panel)tqiC16rDxMo).Children.Add((UIElement)(object)val40);
						Point val41 = val4 + val6 * num16 + val19 * num9;
						Point val42 = val4 + val6 * (num16 + num17) + val19 * num9;
						Point val43 = val42 + val19 * num19;
						Point val44 = val41 + val19 * num19;
						Polygon val45 = new Polygon();
						PointCollection val46 = new PointCollection();
						val46.Add(val41);
						val46.Add(val42);
						val46.Add(val43);
						val46.Add(val44);
						val45.Points = val46;
						((Shape)val45).Fill = (Brush)(current2.HasHaunchSide2 ? new SolidColorBrush(Color.FromArgb((byte)20, (byte)16, (byte)185, (byte)129)) : new SolidColorBrush(Color.FromArgb((byte)12, (byte)148, (byte)163, (byte)184)));
						((Shape)val45).Stroke = (Brush)(current2.HasHaunchSide2 ? new SolidColorBrush(Color.FromArgb((byte)90, (byte)16, (byte)185, (byte)129)) : new SolidColorBrush(Color.FromArgb((byte)60, (byte)148, (byte)163, (byte)184)));
						((Shape)val45).StrokeThickness = 1.2;
						object strokeDashArray2;
						if (!current2.HasHaunchSide2)
						{
							DoubleCollection val47 = new DoubleCollection();
							val47.Add(3.0);
							val47.Add(3.0);
							strokeDashArray2 = (object)val47;
						}
						else
						{
							strokeDashArray2 = null;
						}
						((Shape)val45).StrokeDashArray = (DoubleCollection)strokeDashArray2;
						((FrameworkElement)val45).Cursor = Cursors.Hand;
						((FrameworkElement)val45).ToolTip = current2.Mark + " - CẠNH 2 (MẶT NGOÀI BỂ): Click để " + ((!current2.HasHaunchSide2) ? "BẬT" : "TẮT") + " Thép Nách Ngoài";
						Polygon val48 = val45;
						_003C_003Ec__DisplayClass111_3.TXYRm4Hwg0r = current2;
						((UIElement)val48).MouseLeftButtonDown += new MouseButtonEventHandler(_003C_003Ec__DisplayClass111_3.pjfRmK2mjdp);
						((Panel)tqiC16rDxMo).Children.Add((UIElement)(object)val48);
					}
				}
				if (MO1C1O3SBYI)
				{
					val49 = new Point((val4.X + val5.X) * 0.5, (val4.Y + val5.Y) * 0.5);
					TextBlock val50 = new TextBlock
					{
						Text = $"{current2.Mark}\n{current2.Length:0}x{current2.Thickness:0}" + ((!current2.IsDoubleSideHaunch) ? "" : "\n(Nách 2 bên)"),
						FontSize = 9.5,
						FontWeight = ((!flag) ? FontWeights.Normal : FontWeights.Bold),
						Foreground = (Brush)(flag ? new SolidColorBrush(Color.FromRgb((byte)56, (byte)189, (byte)248)) : new SolidColorBrush(Color.FromRgb((byte)226, (byte)232, (byte)240))),
						TextAlignment = (TextAlignment)2,
						IsHitTestVisible = false
					};
					((UIElement)val50).Measure(new Size(1.0 / 0.0, 1.0 / 0.0));
					double x3 = val49.X;
					desiredSize = ((UIElement)val50).DesiredSize;
					Canvas.SetLeft((UIElement)(object)val50, x3 - desiredSize.Width * 0.5);
					double y3 = val49.Y;
					desiredSize = ((UIElement)val50).DesiredSize;
					Canvas.SetTop((UIElement)(object)val50, y3 - desiredSize.Height * 0.5);
					((Panel)tqiC16rDxMo).Children.Add((UIElement)(object)val50);
				}
			}
		}
		finally
		{
			((System.IDisposable)enumerator)?.Dispose();
		}
		if (K1XC178MFdn && ((WaterTankWallDetailModel)sKeC1hT2ynu).EnableCornerHaunch)
		{
			List<WaterTankIntersectionNode> obj = Enumerable.ToList<WaterTankIntersectionNode>(Enumerable.Distinct<WaterTankIntersectionNode>(Enumerable.SelectMany<WaterTankWallItem, WaterTankIntersectionNode>((System.Collections.Generic.IEnumerable<WaterTankWallItem>)WallItems, _003C_003Ec._003C_003E9__111_4 ?? (_003C_003Ec._003C_003E9__111_4 = _003C_003Ec._003C_003E9._003CDrawPlanCanvas_003Eb__111_4))));
			XYZ xyz_ = new XYZ((_003C_003Ec__DisplayClass111_.ULLRmWQtF6N + num2) * 0.5, (_003C_003Ec__DisplayClass111_.bfGRm1eNDuv + num3) * 0.5, 0.0);
			double double_ = ((((WaterTankWallDetailModel)sKeC1hT2ynu).CornerChamferX <= 0.0) ? 200.0 : ((WaterTankWallDetailModel)sKeC1hT2ynu).CornerChamferX).UkxndTOb2wG();
			double double_2 = ((((WaterTankWallDetailModel)sKeC1hT2ynu).CornerChamferY <= 0.0) ? 200.0 : ((WaterTankWallDetailModel)sKeC1hT2ynu).CornerChamferY).UkxndTOb2wG();
			double double_3 = ((((WaterTankWallDetailModel)sKeC1hT2ynu).CornerHaunchL1 <= 0.0) ? 500.0 : ((WaterTankWallDetailModel)sKeC1hT2ynu).CornerHaunchL1).UkxndTOb2wG();
			double double_4 = ((((WaterTankWallDetailModel)sKeC1hT2ynu).CornerHaunchL3 <= 0.0) ? 500.0 : ((WaterTankWallDetailModel)sKeC1hT2ynu).CornerHaunchL3).UkxndTOb2wG();
			var enumerator3 = obj.GetEnumerator();
			try
			{
				Point val66 = default(Point);
				Point val68 = default(Point);
				Point val70 = default(Point);
				while (enumerator3.MoveNext())
				{
					WaterTankIntersectionNode current4 = enumerator3.Current;
					_003C_003Ec__DisplayClass111_3 _003C_003Ec__DisplayClass111_4 = new _003C_003Ec__DisplayClass111_3();
					_003C_003Ec__DisplayClass111_4.tPCRmFFmlyg = _003C_003Ec__DisplayClass111_;
					if (current4.IntersectionPoint == null)
					{
						continue;
					}
					Point val51 = _003C_003Ec__DisplayClass111_4.tPCRmFFmlyg.XF1RmyipGJx(current4.IntersectionPoint);
					var enumerator4 = WaterTankHaunchCalculator.XuBCuZ7s6aT(current4, (System.Collections.Generic.IEnumerable<WaterTankWallItem>)Enumerable.ToList<WaterTankWallItem>((System.Collections.Generic.IEnumerable<WaterTankWallItem>)WallItems), double_, double_2, double_3, double_4, xyz_).GetEnumerator();
					try
					{
						while (enumerator4.MoveNext())
						{
							WaterTankHaunchCorner current5 = enumerator4.Current;
							Point val52 = _003C_003Ec__DisplayClass111_4.tPCRmFFmlyg.XF1RmyipGJx(current5.CornerVertex);
							Point val53 = _003C_003Ec__DisplayClass111_4.tPCRmFFmlyg.XF1RmyipGJx(current5.PtA);
							Point val54 = _003C_003Ec__DisplayClass111_4.tPCRmFFmlyg.XF1RmyipGJx(current5.PtB);
							Point val55 = _003C_003Ec__DisplayClass111_4.tPCRmFFmlyg.XF1RmyipGJx(current5.PtA_Ext);
							Point val56 = _003C_003Ec__DisplayClass111_4.tPCRmFFmlyg.XF1RmyipGJx(current5.PtB_Ext);
							Polygon val57 = new Polygon();
							PointCollection val58 = new PointCollection();
							val58.Add(val52);
							val58.Add(val53);
							val58.Add(val54);
							val57.Points = val58;
							((Shape)val57).Fill = (Brush)new SolidColorBrush(Color.FromArgb((byte)45, (byte)6, (byte)182, (byte)212));
							((Shape)val57).Stroke = (Brush)new SolidColorBrush(Color.FromArgb((byte)140, (byte)6, (byte)182, (byte)212));
							((Shape)val57).StrokeThickness = 1.2;
							DoubleCollection val59 = new DoubleCollection();
							val59.Add(3.0);
							val59.Add(2.0);
							((Shape)val57).StrokeDashArray = val59;
							((UIElement)val57).IsHitTestVisible = false;
							Polygon val60 = val57;
							((Panel)tqiC16rDxMo).Children.Add((UIElement)(object)val60);
							if (current4.IsEnabled)
							{
								Polyline val61 = new Polyline();
								PointCollection val62 = new PointCollection();
								val62.Add(val55);
								val62.Add(val53);
								val62.Add(val54);
								val62.Add(val56);
								val61.Points = val62;
								((Shape)val61).Stroke = (Brush)new SolidColorBrush(Color.FromRgb((byte)239, (byte)68, (byte)68));
								((Shape)val61).StrokeThickness = 3.2;
								((Shape)val61).StrokeStartLineCap = (PenLineCap)2;
								((Shape)val61).StrokeEndLineCap = (PenLineCap)2;
								((Shape)val61).StrokeLineJoin = (PenLineJoin)2;
								((UIElement)val61).IsHitTestVisible = false;
								Polyline val63 = val61;
								((Panel)tqiC16rDxMo).Children.Add((UIElement)(object)val63);
								Point[] array = (Point[])(object)new Point[4] { val55, val53, val54, val56 };
								for (int j = 0; j < array.Length; j++)
								{
									Point val64 = array[j];
									Ellipse val65 = new Ellipse
									{
										Width = 6.0,
										Height = 6.0,
										Fill = (Brush)new SolidColorBrush(Color.FromRgb((byte)255, (byte)255, (byte)255)),
										Stroke = (Brush)new SolidColorBrush(Color.FromRgb((byte)239, (byte)68, (byte)68)),
										StrokeThickness = 1.5,
										IsHitTestVisible = false
									};
									Canvas.SetLeft((UIElement)(object)val65, val64.X - 3.0);
									Canvas.SetTop((UIElement)(object)val65, val64.Y - 3.0);
									((Panel)tqiC16rDxMo).Children.Add((UIElement)(object)val65);
								}
								if (MO1C1O3SBYI)
								{
									val66 = new Point((val53.X + val54.X) * 0.5, (val53.Y + val54.Y) * 0.5);
									double num20 = current5.PtA.DistanceTo(current5.PtB) * 304.8;
									TextBlock val67 = new TextBlock
									{
										Text = $"B={num20:0}",
										FontSize = 8.5,
										FontWeight = FontWeights.Bold,
										Foreground = (Brush)new SolidColorBrush(Color.FromRgb((byte)251, (byte)146, (byte)60)),
										Background = (Brush)new SolidColorBrush(Color.FromArgb((byte)200, (byte)15, (byte)23, (byte)42)),
										Padding = new Thickness(2.0, 0.0, 2.0, 0.0),
										IsHitTestVisible = false
									};
									((UIElement)val67).Measure(new Size(1.0 / 0.0, 1.0 / 0.0));
									double x4 = val66.X;
									desiredSize = ((UIElement)val67).DesiredSize;
									Canvas.SetLeft((UIElement)(object)val67, x4 - desiredSize.Width * 0.5);
									double y4 = val66.Y;
									desiredSize = ((UIElement)val67).DesiredSize;
									Canvas.SetTop((UIElement)(object)val67, y4 - desiredSize.Height * 0.5 - 6.0);
									((Panel)tqiC16rDxMo).Children.Add((UIElement)(object)val67);
									val68 = new Point((val55.X + val53.X) * 0.5, (val55.Y + val53.Y) * 0.5);
									TextBlock val69 = new TextBlock
									{
										Text = $"A={((WaterTankWallDetailModel)sKeC1hT2ynu).CornerHaunchL1:0}",
										FontSize = 8.0,
										FontWeight = FontWeights.SemiBold,
										Foreground = (Brush)new SolidColorBrush(Color.FromRgb((byte)226, (byte)232, (byte)240)),
										Background = (Brush)new SolidColorBrush(Color.FromArgb((byte)180, (byte)15, (byte)23, (byte)42)),
										Padding = new Thickness(2.0, 0.0, 2.0, 0.0),
										IsHitTestVisible = false
									};
									((UIElement)val69).Measure(new Size(1.0 / 0.0, 1.0 / 0.0));
									double x5 = val68.X;
									desiredSize = ((UIElement)val69).DesiredSize;
									Canvas.SetLeft((UIElement)(object)val69, x5 - desiredSize.Width * 0.5);
									double y5 = val68.Y;
									desiredSize = ((UIElement)val69).DesiredSize;
									Canvas.SetTop((UIElement)(object)val69, y5 - desiredSize.Height * 0.5);
									((Panel)tqiC16rDxMo).Children.Add((UIElement)(object)val69);
									val70 = new Point((val56.X + val54.X) * 0.5, (val56.Y + val54.Y) * 0.5);
									TextBlock val71 = new TextBlock
									{
										Text = $"C={((WaterTankWallDetailModel)sKeC1hT2ynu).CornerHaunchL3:0}",
										FontSize = 8.0,
										FontWeight = FontWeights.SemiBold,
										Foreground = (Brush)new SolidColorBrush(Color.FromRgb((byte)226, (byte)232, (byte)240)),
										Background = (Brush)new SolidColorBrush(Color.FromArgb((byte)180, (byte)15, (byte)23, (byte)42)),
										Padding = new Thickness(2.0, 0.0, 2.0, 0.0),
										IsHitTestVisible = false
									};
									((UIElement)val71).Measure(new Size(1.0 / 0.0, 1.0 / 0.0));
									double x6 = val70.X;
									desiredSize = ((UIElement)val71).DesiredSize;
									Canvas.SetLeft((UIElement)(object)val71, x6 - desiredSize.Width * 0.5);
									double y6 = val70.Y;
									desiredSize = ((UIElement)val71).DesiredSize;
									Canvas.SetTop((UIElement)(object)val71, y6 - desiredSize.Height * 0.5);
									((Panel)tqiC16rDxMo).Children.Add((UIElement)(object)val71);
								}
							}
						}
					}
					finally
					{
						((System.IDisposable)enumerator4/*cast due to .constrained prefix*/).Dispose();
					}
					Border val72 = new Border
					{
						Width = 26.0,
						Height = 26.0,
						CornerRadius = new CornerRadius(13.0),
						Background = (Brush)(current4.IsEnabled ? new SolidColorBrush(Color.FromArgb((byte)230, (byte)6, (byte)182, (byte)212)) : new SolidColorBrush(Color.FromArgb((byte)180, (byte)71, (byte)85, (byte)105))),
						BorderBrush = (Brush)new SolidColorBrush(Color.FromRgb((byte)255, (byte)255, (byte)255)),
						BorderThickness = new Thickness(1.5),
						Cursor = Cursors.Hand,
						ToolTip = $"NÚT GIAO {current4.CornerType}: Click để {((!current4.IsEnabled) ? "BẬT" : "TẮT")} Thép Nách Góc tại đây"
					};
					string text = current4.CornerType switch
					{
						WaterTankCornerType.VG4_Cross => "VG4", 
						WaterTankCornerType.VG3_TeeOffset => "VG3", 
						WaterTankCornerType.VG1_CornerL => "VG1", 
						WaterTankCornerType.VG2_Tee => "VG2", 
						_ => "VG", 
					};
					TextBlock child = new TextBlock
					{
						Text = text,
						FontSize = 8.5,
						FontWeight = FontWeights.Bold,
						Foreground = (Brush)new SolidColorBrush(Color.FromRgb((byte)255, (byte)255, (byte)255)),
						HorizontalAlignment = (HorizontalAlignment)1,
						VerticalAlignment = (VerticalAlignment)1
					};
					((Decorator)val72).Child = (UIElement)(object)child;
					_003C_003Ec__DisplayClass111_4.NNdRmAwPeuG = current4;
					((UIElement)val72).MouseLeftButtonDown += new MouseButtonEventHandler(_003C_003Ec__DisplayClass111_4.p7KRmkstomj);
					Canvas.SetLeft((UIElement)(object)val72, val51.X - 13.0);
					Canvas.SetTop((UIElement)(object)val72, val51.Y - 13.0);
					((Panel)tqiC16rDxMo).Children.Add((UIElement)(object)val72);
				}
			}
			finally
			{
				((System.IDisposable)enumerator3/*cast due to .constrained prefix*/).Dispose();
			}
		}
		TextBlock val73 = new TextBlock
		{
			Text = "MẶT BẰNG BỂ NƯỚC (Xanh lá = Thép nách móng vươn 2 bên & 1 bên)",
			FontSize = 11.0,
			FontWeight = FontWeights.Bold,
			Foreground = (Brush)new SolidColorBrush(Color.FromRgb((byte)56, (byte)189, (byte)248))
		};
		Canvas.SetLeft((UIElement)(object)val73, 15.0);
		Canvas.SetTop((UIElement)(object)val73, 15.0);
		((Panel)tqiC16rDxMo).Children.Add((UIElement)(object)val73);
	}

	public void Fj0C1NNQwcK()
	{
		//IL_1203: Unknown result type (might be due to invalid IL or missing references)
		//IL_1208: Unknown result type (might be due to invalid IL or missing references)
		//IL_120f: Expected O, but got Unknown
		//IL_121b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1220: Unknown result type (might be due to invalid IL or missing references)
		//IL_1227: Expected O, but got Unknown
		//IL_1233: Unknown result type (might be due to invalid IL or missing references)
		//IL_1238: Unknown result type (might be due to invalid IL or missing references)
		//IL_123f: Expected O, but got Unknown
		//IL_124a: Unknown result type (might be due to invalid IL or missing references)
		//IL_124f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1256: Expected O, but got Unknown
		//IL_1265: Unknown result type (might be due to invalid IL or missing references)
		//IL_126a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1271: Expected O, but got Unknown
		//IL_127d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1282: Unknown result type (might be due to invalid IL or missing references)
		//IL_1289: Expected O, but got Unknown
		//IL_1298: Unknown result type (might be due to invalid IL or missing references)
		//IL_129d: Unknown result type (might be due to invalid IL or missing references)
		//IL_12a4: Expected O, but got Unknown
		//IL_139a: Unknown result type (might be due to invalid IL or missing references)
		//IL_13ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_13d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_13d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_13e4: Expected O, but got Unknown
		//IL_13f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_13f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1402: Expected O, but got Unknown
		//IL_1419: Unknown result type (might be due to invalid IL or missing references)
		//IL_141f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1429: Expected O, but got Unknown
		//IL_1440: Unknown result type (might be due to invalid IL or missing references)
		//IL_1446: Unknown result type (might be due to invalid IL or missing references)
		//IL_1450: Expected O, but got Unknown
		//IL_1471: Unknown result type (might be due to invalid IL or missing references)
		//IL_1477: Unknown result type (might be due to invalid IL or missing references)
		//IL_1481: Expected O, but got Unknown
		//IL_14a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_14ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_14b8: Expected O, but got Unknown
		//IL_14cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_14d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_14dc: Expected O, but got Unknown
		//IL_14e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_14eb: Expected O, but got Unknown
		//IL_14f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_14fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_1506: Unknown result type (might be due to invalid IL or missing references)
		//IL_1518: Unknown result type (might be due to invalid IL or missing references)
		//IL_151d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1527: Expected O, but got Unknown
		//IL_1527: Unknown result type (might be due to invalid IL or missing references)
		//IL_1532: Unknown result type (might be due to invalid IL or missing references)
		//IL_1543: Expected O, but got Unknown
		//IL_15b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_15ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_15c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_15ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_15d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_15da: Unknown result type (might be due to invalid IL or missing references)
		//IL_15e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_15ef: Expected O, but got Unknown
		//IL_0c47: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c54: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c64: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c74: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c81: Expected O, but got Unknown
		//IL_0bdf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c02: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c12: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c1f: Expected O, but got Unknown
		//IL_24ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_24b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_24ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_24c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_24d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_24d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_24e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_24ed: Expected O, but got Unknown
		//IL_1c8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c92: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c9a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ca2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cb0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cb8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cc0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ccd: Expected O, but got Unknown
		//IL_25ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_25f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_25f9: Expected O, but got Unknown
		//IL_2609: Unknown result type (might be due to invalid IL or missing references)
		//IL_260e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2619: Unknown result type (might be due to invalid IL or missing references)
		//IL_2625: Expected O, but got Unknown
		//IL_2633: Unknown result type (might be due to invalid IL or missing references)
		//IL_2639: Unknown result type (might be due to invalid IL or missing references)
		//IL_2643: Expected O, but got Unknown
		//IL_2658: Unknown result type (might be due to invalid IL or missing references)
		//IL_265e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2668: Expected O, but got Unknown
		//IL_2668: Unknown result type (might be due to invalid IL or missing references)
		//IL_266f: Expected O, but got Unknown
		//IL_2688: Unknown result type (might be due to invalid IL or missing references)
		//IL_268d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2695: Unknown result type (might be due to invalid IL or missing references)
		//IL_269d: Unknown result type (might be due to invalid IL or missing references)
		//IL_26ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_26b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_26bf: Expected O, but got Unknown
		//IL_0fb9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fbe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fc6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fd6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fde: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fe5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ff4: Expected O, but got Unknown
		//IL_0ff4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1003: Unknown result type (might be due to invalid IL or missing references)
		//IL_1004: Unknown result type (might be due to invalid IL or missing references)
		//IL_1009: Unknown result type (might be due to invalid IL or missing references)
		//IL_1018: Unknown result type (might be due to invalid IL or missing references)
		//IL_102c: Expected O, but got Unknown
		//IL_1031: Expected O, but got Unknown
		//IL_1062: Unknown result type (might be due to invalid IL or missing references)
		//IL_231e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2323: Unknown result type (might be due to invalid IL or missing references)
		//IL_232b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2333: Unknown result type (might be due to invalid IL or missing references)
		//IL_2341: Unknown result type (might be due to invalid IL or missing references)
		//IL_2349: Unknown result type (might be due to invalid IL or missing references)
		//IL_2351: Unknown result type (might be due to invalid IL or missing references)
		//IL_235e: Expected O, but got Unknown
		//IL_0ab8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0abd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0acf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aeb: Expected O, but got Unknown
		//IL_0b16: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b49: Expected O, but got Unknown
		//IL_17fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1801: Unknown result type (might be due to invalid IL or missing references)
		//IL_1810: Unknown result type (might be due to invalid IL or missing references)
		//IL_181f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1829: Expected O, but got Unknown
		//IL_18a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_18ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_18b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_18c2: Expected O, but got Unknown
		//IL_18d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_18d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_18e0: Expected O, but got Unknown
		//IL_18f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_18fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1905: Expected O, but got Unknown
		//IL_1905: Unknown result type (might be due to invalid IL or missing references)
		//IL_190c: Expected O, but got Unknown
		//IL_1925: Unknown result type (might be due to invalid IL or missing references)
		//IL_192a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1932: Unknown result type (might be due to invalid IL or missing references)
		//IL_193a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1949: Unknown result type (might be due to invalid IL or missing references)
		//IL_1950: Unknown result type (might be due to invalid IL or missing references)
		//IL_195c: Expected O, but got Unknown
		//IL_198e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1993: Unknown result type (might be due to invalid IL or missing references)
		//IL_19a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_19b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_19bb: Expected O, but got Unknown
		//IL_0dd4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ddb: Expected O, but got Unknown
		//IL_1a5b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a60: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a68: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a74: Expected O, but got Unknown
		//IL_1a7f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a85: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a8f: Expected O, but got Unknown
		//IL_1a9a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1aa0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1aaa: Expected O, but got Unknown
		//IL_1ab8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1abe: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ac8: Expected O, but got Unknown
		//IL_17b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_17b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_17bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_17c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_17d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_17db: Unknown result type (might be due to invalid IL or missing references)
		//IL_17e4: Expected O, but got Unknown
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Expected O, but got Unknown
		//IL_0e2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e33: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e47: Expected O, but got Unknown
		//IL_0e52: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e58: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e62: Expected O, but got Unknown
		//IL_0e6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e73: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e7d: Expected O, but got Unknown
		//IL_0e8b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e91: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e9b: Expected O, but got Unknown
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2256: Unknown result type (might be due to invalid IL or missing references)
		//IL_225b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2263: Unknown result type (might be due to invalid IL or missing references)
		//IL_226b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2279: Unknown result type (might be due to invalid IL or missing references)
		//IL_2281: Unknown result type (might be due to invalid IL or missing references)
		//IL_2289: Unknown result type (might be due to invalid IL or missing references)
		//IL_229d: Expected O, but got Unknown
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Expected O, but got Unknown
		//IL_216c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2171: Unknown result type (might be due to invalid IL or missing references)
		//IL_2179: Unknown result type (might be due to invalid IL or missing references)
		//IL_2181: Unknown result type (might be due to invalid IL or missing references)
		//IL_2190: Unknown result type (might be due to invalid IL or missing references)
		//IL_2197: Unknown result type (might be due to invalid IL or missing references)
		//IL_219e: Unknown result type (might be due to invalid IL or missing references)
		//IL_21a7: Expected O, but got Unknown
		//IL_16f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_16f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1701: Unknown result type (might be due to invalid IL or missing references)
		//IL_1709: Unknown result type (might be due to invalid IL or missing references)
		//IL_1717: Unknown result type (might be due to invalid IL or missing references)
		//IL_171f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1727: Unknown result type (might be due to invalid IL or missing references)
		//IL_173b: Expected O, but got Unknown
		//IL_0397: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bc5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bca: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bd2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bda: Unknown result type (might be due to invalid IL or missing references)
		//IL_1be8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bf0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bf8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c0c: Expected O, but got Unknown
		//IL_1afd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b02: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b12: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b20: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b28: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b30: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b44: Expected O, but got Unknown
		//IL_0449: Unknown result type (might be due to invalid IL or missing references)
		//IL_056a: Unknown result type (might be due to invalid IL or missing references)
		//IL_056f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0577: Unknown result type (might be due to invalid IL or missing references)
		//IL_057f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0587: Unknown result type (might be due to invalid IL or missing references)
		//IL_058f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0597: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ab: Expected O, but got Unknown
		//IL_06a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_238d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2392: Unknown result type (might be due to invalid IL or missing references)
		//IL_239a: Unknown result type (might be due to invalid IL or missing references)
		//IL_23a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_23aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_23b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_23bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_23d1: Expected O, but got Unknown
		//IL_23dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_23e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_23ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_23f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_23fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_2405: Unknown result type (might be due to invalid IL or missing references)
		//IL_240d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2421: Expected O, but got Unknown
		//IL_1d96: Unknown result type (might be due to invalid IL or missing references)
		//IL_1eeb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ef0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ef5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f01: Expected O, but got Unknown
		//IL_1f0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f15: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f1f: Expected O, but got Unknown
		//IL_1f33: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f39: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f43: Expected O, but got Unknown
		//IL_1f5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f60: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f6a: Expected O, but got Unknown
		//IL_1f6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f71: Expected O, but got Unknown
		//IL_1f8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f97: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fae: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fb5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fc1: Expected O, but got Unknown
		//IL_208a: Unknown result type (might be due to invalid IL or missing references)
		//IL_083c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0841: Unknown result type (might be due to invalid IL or missing references)
		//IL_0849: Unknown result type (might be due to invalid IL or missing references)
		//IL_0851: Unknown result type (might be due to invalid IL or missing references)
		//IL_0860: Unknown result type (might be due to invalid IL or missing references)
		//IL_0867: Unknown result type (might be due to invalid IL or missing references)
		//IL_0873: Expected O, but got Unknown
		//IL_0878: Unknown result type (might be due to invalid IL or missing references)
		//IL_087d: Unknown result type (might be due to invalid IL or missing references)
		//IL_088c: Unknown result type (might be due to invalid IL or missing references)
		//IL_089b: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a5: Expected O, but got Unknown
		//IL_08de: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0901: Unknown result type (might be due to invalid IL or missing references)
		//IL_090b: Expected O, but got Unknown
		if (zYtC1Q8Zj8y == null)
		{
			return;
		}
		((Panel)zYtC1Q8Zj8y).Children.Clear();
		WaterTankWallItem waterTankWallItem = (WaterTankWallItem)(dyeC12wSiav ?? Enumerable.FirstOrDefault<WaterTankWallItem>((System.Collections.Generic.IEnumerable<WaterTankWallItem>)WallItems));
		if (waterTankWallItem == null)
		{
			return;
		}
		if (((FrameworkElement)zYtC1Q8Zj8y).ActualWidth > 0.0)
		{
			_ = ((FrameworkElement)zYtC1Q8Zj8y).ActualWidth;
		}
		double num = ((((FrameworkElement)zYtC1Q8Zj8y).ActualHeight <= 0.0) ? 550.0 : ((FrameworkElement)zYtC1Q8Zj8y).ActualHeight);
		double thickness = waterTankWallItem.Thickness;
		double height = waterTankWallItem.Height;
		double length = waterTankWallItem.Length;
		double coverLeftRight = ((WaterTankWallDetailModel)sKeC1hT2ynu).CoverLeftRight;
		double coverTopBottom = ((WaterTankWallDetailModel)sKeC1hT2ynu).CoverTopBottom;
		double coverStartEnd = ((WaterTankWallDetailModel)sKeC1hT2ynu).CoverStartEnd;
		double topOffset = waterTankWallItem.TopOffset;
		double bottomOffset = waterTankWallItem.BottomOffset;
		SolidColorBrush stroke = new SolidColorBrush(Color.FromRgb((byte)239, (byte)68, (byte)68));
		SolidColorBrush val = new SolidColorBrush(Color.FromRgb((byte)245, (byte)158, (byte)11));
		SolidColorBrush val2 = new SolidColorBrush(Color.FromRgb((byte)217, (byte)70, (byte)239));
		SolidColorBrush val3 = new SolidColorBrush(Color.FromRgb((byte)6, (byte)182, (byte)212));
		SolidColorBrush brush_ = new SolidColorBrush(Color.FromRgb((byte)248, (byte)250, (byte)252));
		SolidColorBrush brush_2 = new SolidColorBrush(Color.FromRgb((byte)56, (byte)189, (byte)248));
		SolidColorBrush brush_3 = new SolidColorBrush(Color.FromRgb((byte)148, (byte)163, (byte)184));
		double num2 = Math.Max(0.0, topOffset);
		double num3 = Math.Max(0.0, bottomOffset);
		double num4 = height - 2.0 * coverTopBottom + topOffset + bottomOffset;
		double num5 = Math.Max(height + num2 + num3, num4);
		double num6 = Math.Max(350.0, num - 110.0) / num5 * 0.95;
		double num7 = num6 * 1.5;
		double num8 = thickness * num7;
		double num9 = height * num6;
		double num10 = topOffset * num6;
		double num11 = bottomOffset * num6;
		double num12 = 70.0;
		double num13 = 60.0;
		double num14 = num13 - num10;
		double num15 = num13 + num9 + num11;
		double num16 = 16.0;
		uCkC132Zpru((Panel)zYtC1Q8Zj8y, 45.0, num16, "MẶT CẮT " + waterTankWallItem.Mark, 12.5, (Brush)(object)brush_2, FontWeights.Bold);
		double bottomChamferX = ((WaterTankWallDetailModel)sKeC1hT2ynu).BottomChamferX;
		double bottomChamferY = ((WaterTankWallDetailModel)sKeC1hT2ynu).BottomChamferY;
		double num17 = 350.0;
		PathFigure val4 = new PathFigure
		{
			StartPoint = new Point(num12, num13)
		};
		val4.Segments.Add((PathSegment)new LineSegment(new Point(num12 + num8, num13), true));
		val4.Segments.Add((PathSegment)new LineSegment(new Point(num12 + num8, num13 + num9 - bottomChamferY * num6), true));
		val4.Segments.Add((PathSegment)new LineSegment(new Point(num12 + num8 + bottomChamferX * num7, num13 + num9), true));
		val4.Segments.Add((PathSegment)new LineSegment(new Point(num12 + num8 + (bottomChamferX + 300.0) * num7, num13 + num9), true));
		val4.Segments.Add((PathSegment)new LineSegment(new Point(num12 + num8 + (bottomChamferX + 300.0) * num7, num13 + num9 + num17 * num6), true));
		val4.Segments.Add((PathSegment)new LineSegment(new Point(num12, num13 + num9 + num17 * num6), true));
		val4.IsClosed = true;
		PathGeometry val5 = new PathGeometry();
		val5.Figures.Add(val4);
		Path val6 = new Path
		{
			Data = (Geometry)(object)val5,
			Fill = (Brush)new SolidColorBrush(Color.FromArgb((byte)40, (byte)255, (byte)255, (byte)255)),
			Stroke = (Brush)(object)Brushes.Gray,
			StrokeThickness = 2.0
		};
		((Panel)zYtC1Q8Zj8y).Children.Add((UIElement)(object)val6);
		double strokeThickness = 2.0;
		double num18 = 3.5;
		double num19 = coverLeftRight * num7;
		double num20 = num12 + num19 + 1.0;
		double num21 = num12 + num8 - num19 - 1.0;
		double num22 = num20 + 1.0 + num18;
		double num23 = num21 - 1.0 - num18;
		((Panel)zYtC1Q8Zj8y).Children.Add((UIElement)new Line
		{
			X1 = num20,
			Y1 = num14,
			X2 = num20,
			Y2 = num15,
			Stroke = (Brush)(object)stroke,
			StrokeThickness = strokeThickness
		});
		double num24 = ((height <= 0.0) ? 3000.0 : height);
		double num25 = Math.Max(18.0, waterTankWallItem.TopHookLengthInner / num24 * num9 * 1.5);
		double num26 = Math.Max(18.0, waterTankWallItem.BottomHookLengthInner / num24 * num9 * 1.5);
		double num27 = Math.Max(18.0, waterTankWallItem.TopHookLengthOuter / num24 * num9 * 1.5);
		double num28 = Math.Max(18.0, waterTankWallItem.BottomHookLengthOuter / num24 * num9 * 1.5);
		if (waterTankWallItem.HasTopHookInner && waterTankWallItem.TopHookLengthInner > 1.0)
		{
			double num29 = ((!waterTankWallItem.FlipTopHookInner) ? 1 : (-1));
			((Panel)zYtC1Q8Zj8y).Children.Add((UIElement)new Line
			{
				X1 = num20,
				Y1 = num14,
				X2 = num20 + num25 * num29,
				Y2 = num14,
				Stroke = (Brush)(object)stroke,
				StrokeThickness = strokeThickness
			});
		}
		if (waterTankWallItem.HasBottomHookInner && !(waterTankWallItem.BottomHookLengthInner <= 1.0))
		{
			double num30 = ((!waterTankWallItem.FlipBottomHookInner) ? 1 : (-1));
			((Panel)zYtC1Q8Zj8y).Children.Add((UIElement)new Line
			{
				X1 = num20,
				Y1 = num15,
				X2 = num20 + num26 * num30,
				Y2 = num15,
				Stroke = (Brush)(object)stroke,
				StrokeThickness = strokeThickness
			});
		}
		((Panel)zYtC1Q8Zj8y).Children.Add((UIElement)new Line
		{
			X1 = num21,
			Y1 = num14,
			X2 = num21,
			Y2 = num15,
			Stroke = (Brush)(object)stroke,
			StrokeThickness = strokeThickness
		});
		if (waterTankWallItem.HasTopHookOuter && waterTankWallItem.TopHookLengthOuter > 1.0)
		{
			double num31 = (waterTankWallItem.FlipTopHookOuter ? 1 : (-1));
			((Panel)zYtC1Q8Zj8y).Children.Add((UIElement)new Line
			{
				X1 = num21,
				Y1 = num14,
				X2 = num21 + num27 * num31,
				Y2 = num14,
				Stroke = (Brush)(object)stroke,
				StrokeThickness = strokeThickness
			});
		}
		if (waterTankWallItem.HasBottomHookOuter && !(waterTankWallItem.BottomHookLengthOuter <= 1.0))
		{
			double num32 = (waterTankWallItem.FlipBottomHookOuter ? 1 : (-1));
			((Panel)zYtC1Q8Zj8y).Children.Add((UIElement)new Line
			{
				X1 = num21,
				Y1 = num15,
				X2 = num21 + num28 * num32,
				Y2 = num15,
				Stroke = (Brush)(object)stroke,
				StrokeThickness = strokeThickness
			});
		}
		double horizontalSpacing = waterTankWallItem.HorizontalSpacing;
		if (!(horizontalSpacing <= 50.0))
		{
			double num33 = 50.0;
			double coverTopBottom2 = ((WaterTankWallDetailModel)sKeC1hT2ynu).CoverTopBottom;
			double num34 = Math.Max(100.0, height - num33 - coverTopBottom2);
			int num36;
			double num37;
			if (!waterTankWallItem.UseNumberWithSpacing)
			{
				int num35 = Math.Max(1, (int)Math.Ceiling(num34 / horizontalSpacing));
				num36 = num35 + 1;
				num37 = num34 / (double)num35;
			}
			else
			{
				int num35 = Math.Max(1, (int)Math.Floor(num34 / horizontalSpacing));
				num36 = num35 + 1;
				num37 = horizontalSpacing;
			}
			for (int i = 0; i < num36; i++)
			{
				double num38 = num33 + (double)i * num37;
				double num39 = num13 + num9 - num38 / num24 * num9;
				Ellipse val7 = new Ellipse
				{
					Width = num18 * 2.0,
					Height = num18 * 2.0,
					Fill = (Brush)(object)val
				};
				Canvas.SetLeft((UIElement)(object)val7, num22 - num18);
				Canvas.SetTop((UIElement)(object)val7, num39 - num18);
				((Panel)zYtC1Q8Zj8y).Children.Add((UIElement)(object)val7);
				Ellipse val8 = new Ellipse
				{
					Width = num18 * 2.0,
					Height = num18 * 2.0,
					Fill = (Brush)(object)val
				};
				Canvas.SetLeft((UIElement)(object)val8, num23 - num18);
				Canvas.SetTop((UIElement)(object)val8, num39 - num18);
				((Panel)zYtC1Q8Zj8y).Children.Add((UIElement)(object)val8);
				if (waterTankWallItem.HasCLink)
				{
					int num40 = Math.Max(0, waterTankWallItem.CLinkStartRow - 1);
					int num41 = Math.Max(1, (int)Math.Round(waterTankWallItem.CLinkVerticalSpacing / num37));
					bool flag = i >= num40 && (i - num40) % num41 == 0;
					if (waterTankWallItem.CLinkSkipTopRow && i == num36 - 1)
					{
						flag = false;
					}
					if (flag)
					{
						double double_ = (waterTankWallItem.FlipCLinkHook ? (num39 - num18 - 2.0) : (num39 + num18 + 2.0));
						double double_2 = num22 - num18;
						double double_3 = num23 + num18;
						double double_4 = ((!waterTankWallItem.FlipCLinkHook) ? 1 : (-1));
						string string_ = waterTankWallItem.CLinkHookType ?? "";
						PathGeometry data = APqC1cdKD6y(double_2, double_3, double_, num18, 6.0, string_, double_4);
						Path val9 = new Path
						{
							Data = (Geometry)(object)data,
							Stroke = (Brush)(object)val2,
							StrokeThickness = 1.75,
							StrokeStartLineCap = (PenLineCap)2,
							StrokeEndLineCap = (PenLineCap)2,
							StrokeLineJoin = (PenLineJoin)2
						};
						((Panel)zYtC1Q8Zj8y).Children.Add((UIElement)(object)val9);
					}
				}
			}
		}
		if (((WaterTankWallDetailModel)sKeC1hT2ynu).EnableBottomHaunch && (waterTankWallItem.HasHaunchSide1 || waterTankWallItem.HasHaunchSide2))
		{
			double num42 = ((((WaterTankWallDetailModel)sKeC1hT2ynu).BottomHaunchL1 <= 0.0) ? 510.0 : ((WaterTankWallDetailModel)sKeC1hT2ynu).BottomHaunchL1) * num6;
			double num43 = ((((WaterTankWallDetailModel)sKeC1hT2ynu).BottomHaunchL3 <= 0.0) ? 500.0 : ((WaterTankWallDetailModel)sKeC1hT2ynu).BottomHaunchL3) * num6;
			double num44 = num13 + num9;
			double num45 = 12.0 * num6 * 0.5;
			double num46 = 10.0 * num6 * 0.5;
			double num47 = num8 - num19 - 2.0 * num45 - 2.0 * num46;
			double num48 = num17 * num6 - num19 - 2.0 * num45 - 2.0 * num46;
			double num49 = num12 + num8;
			double num50 = ((!(bottomChamferX <= 0.0) && !(num7 <= 0.0)) ? (bottomChamferY * num6 / (bottomChamferX * num7)) : 1.0);
			PathGeometry val10 = new PathGeometry();
			if (waterTankWallItem.HasHaunchSide1)
			{
				double num51 = num49 - num47;
				double num52 = num44 - (bottomChamferY * num6 + num47 * num50);
				double num53 = num49 + bottomChamferX * num7 + ((num50 <= 0.0) ? num48 : (num48 / num50));
				double num54 = num44 + num48;
				PathFigure val11 = new PathFigure
				{
					StartPoint = new Point(num51, num52 - num42)
				};
				val11.Segments.Add((PathSegment)new LineSegment(new Point(num51, num52), true));
				val11.Segments.Add((PathSegment)new LineSegment(new Point(num53, num54), true));
				val11.Segments.Add((PathSegment)new LineSegment(new Point(num53 + num43, num54), true));
				val10.Figures.Add(val11);
			}
			if (waterTankWallItem.HasHaunchSide2)
			{
				double num55 = num12 + num47;
				double num56 = num44 - (bottomChamferY * num6 + num47 * num50);
				double num57 = num12 - bottomChamferX * num7 - ((num50 <= 0.0) ? num48 : (num48 / num50));
				double num58 = num44 + num48;
				PathFigure val12 = new PathFigure
				{
					StartPoint = new Point(num55, num56 - num42)
				};
				val12.Segments.Add((PathSegment)new LineSegment(new Point(num55, num56), true));
				val12.Segments.Add((PathSegment)new LineSegment(new Point(num57, num58), true));
				val12.Segments.Add((PathSegment)new LineSegment(new Point(num57 - num43, num58), true));
				val10.Figures.Add(val12);
			}
			if (Enumerable.Any<PathFigure>((System.Collections.Generic.IEnumerable<PathFigure>)val10.Figures))
			{
				Path val13 = new Path
				{
					Data = (Geometry)(object)val10,
					Stroke = (Brush)(object)val3,
					StrokeThickness = 3.5,
					StrokeStartLineCap = (PenLineCap)2,
					StrokeEndLineCap = (PenLineCap)2
				};
				((Panel)zYtC1Q8Zj8y).Children.Add((UIElement)(object)val13);
			}
		}
		if (((WaterTankWallDetailModel)sKeC1hT2ynu).EnableBottomSlabRebar)
		{
			double num59 = num12 + num8 + (bottomChamferX + 300.0) * num7;
			double num60 = num13 + num9 + num17 * num6;
			double num61 = ((WaterTankWallDetailModel)sKeC1hT2ynu).BottomSlabCoverBottom * num6;
			double num62 = ((WaterTankWallDetailModel)sKeC1hT2ynu).BottomSlabCoverTop * num6;
			double num63 = num60 - num61 - 4.0;
			double num64 = num13 + num9 + num62 + 4.0;
			SolidColorBrush val14 = new SolidColorBrush(Color.FromRgb((byte)249, (byte)115, (byte)22));
			double num65 = ((WaterTankWallDetailModel)sKeC1hT2ynu).BottomSlabBottomHookX * num6;
			PathFigure val15 = new PathFigure
			{
				StartPoint = new Point(num12 + num19, num63 - num65)
			};
			val15.Segments.Add((PathSegment)new LineSegment(new Point(num12 + num19, num63), true));
			val15.Segments.Add((PathSegment)new LineSegment(new Point(num59 - 10.0, num63), true));
			PathGeometry val16 = new PathGeometry();
			val16.Figures.Add(val15);
			((Panel)zYtC1Q8Zj8y).Children.Add((UIElement)new Path
			{
				Data = (Geometry)(object)val16,
				Stroke = (Brush)(object)val14,
				StrokeThickness = 2.5,
				StrokeStartLineCap = (PenLineCap)2,
				StrokeEndLineCap = (PenLineCap)2
			});
			double num66 = Math.Max(20.0, ((WaterTankWallDetailModel)sKeC1hT2ynu).BottomSlabBottomSpacingX * num7);
			for (double num67 = num12 + num19 + 15.0; num67 < num59 - 15.0; num67 += num66)
			{
				Ellipse val17 = new Ellipse
				{
					Width = 7.0,
					Height = 7.0,
					Fill = (Brush)(object)val14
				};
				Canvas.SetLeft((UIElement)(object)val17, num67 - 3.5);
				Canvas.SetTop((UIElement)(object)val17, num63 - 7.0 - 1.5);
				((Panel)zYtC1Q8Zj8y).Children.Add((UIElement)(object)val17);
			}
			if (((WaterTankWallDetailModel)sKeC1hT2ynu).EnableBottomSlabTopMesh)
			{
				double num68 = ((WaterTankWallDetailModel)sKeC1hT2ynu).BottomSlabTopHookX * num6;
				PathFigure val18 = new PathFigure
				{
					StartPoint = new Point(num12 + num19, num64 + num68)
				};
				val18.Segments.Add((PathSegment)new LineSegment(new Point(num12 + num19, num64), true));
				val18.Segments.Add((PathSegment)new LineSegment(new Point(num59 - 10.0, num64), true));
				PathGeometry val19 = new PathGeometry();
				val19.Figures.Add(val18);
				((Panel)zYtC1Q8Zj8y).Children.Add((UIElement)new Path
				{
					Data = (Geometry)(object)val19,
					Stroke = (Brush)(object)val14,
					StrokeThickness = 2.5,
					StrokeStartLineCap = (PenLineCap)2,
					StrokeEndLineCap = (PenLineCap)2
				});
				double num69 = Math.Max(20.0, ((WaterTankWallDetailModel)sKeC1hT2ynu).BottomSlabTopSpacingX * num7);
				for (double num70 = num12 + num19 + 15.0; num70 < num59 - 15.0; num70 += num69)
				{
					Ellipse val20 = new Ellipse
					{
						Width = 7.0,
						Height = 7.0,
						Fill = (Brush)(object)val14
					};
					Canvas.SetLeft((UIElement)(object)val20, num70 - 3.5);
					Canvas.SetTop((UIElement)(object)val20, num64 + 2.5 + 1.5);
					((Panel)zYtC1Q8Zj8y).Children.Add((UIElement)(object)val20);
				}
			}
		}
		double num71 = num12 - 45.0;
		WYlC1TsqEAL((Panel)zYtC1Q8Zj8y, num71, num13, num71, num13 + num9, $"{height:F0}", bool_6: false);
		WYlC1TsqEAL((Panel)zYtC1Q8Zj8y, num12, Math.Min(num13, num14) - 18.0, num12 + num8, Math.Min(num13, num14) - 18.0, $"{thickness:F0}", bool_6: true);
		double num72 = Math.Max(180.0, num12 + num8 + bottomChamferX * num7 + 60.0);
		double y = num16;
		double y2 = Math.Max(num - 15.0, num15 + 40.0);
		UIElementCollection children = ((Panel)zYtC1Q8Zj8y).Children;
		Line val21 = new Line
		{
			X1 = num72,
			Y1 = y,
			X2 = num72,
			Y2 = y2,
			Stroke = (Brush)new SolidColorBrush(Color.FromRgb((byte)51, (byte)65, (byte)85)),
			StrokeThickness = 1.0
		};
		DoubleCollection val22 = new DoubleCollection();
		val22.Add(4.0);
		val22.Add(4.0);
		((Shape)val21).StrokeDashArray = val22;
		children.Add((UIElement)val21);
		uCkC132Zpru((Panel)zYtC1Q8Zj8y, num72 + 25.0, num16, "SHOP BẢN VẼ HÌNH DẠNG THÉP - VÁCH " + waterTankWallItem.Mark, 12.5, (Brush)(object)brush_2, FontWeights.Bold);
		uCkC132Zpru((Panel)zYtC1Q8Zj8y, num72 + 25.0, num16 + 18.0, $"Kích thước: T={thickness:0} x H={height:0} x L={length:0} mm · Lớp bảo vệ c={((WaterTankWallDetailModel)sKeC1hT2ynu).CommonCover:0}mm", 10.0, (Brush)(object)brush_3);
		int num73 = (int)((length - 2.0 * coverStartEnd) / waterTankWallItem.VerticalSpacing) + 1;
		if (num73 < 1)
		{
			num73 = 1;
		}
		double num74 = ((!waterTankWallItem.HasTopHookInner || waterTankWallItem.TopHookLengthInner <= 1.0) ? 0.0 : waterTankWallItem.TopHookLengthInner);
		double num75 = ((!waterTankWallItem.HasBottomHookInner || waterTankWallItem.BottomHookLengthInner <= 1.0) ? 0.0 : waterTankWallItem.BottomHookLengthInner);
		double num76 = num4 + num74 + num75;
		double num77 = ((waterTankWallItem.HasTopHookOuter && !(waterTankWallItem.TopHookLengthOuter <= 1.0)) ? waterTankWallItem.TopHookLengthOuter : 0.0);
		double num78 = ((waterTankWallItem.HasBottomHookOuter && !(waterTankWallItem.BottomHookLengthOuter <= 1.0)) ? waterTankWallItem.BottomHookLengthOuter : 0.0);
		double num79 = num4 + num77 + num78;
		double num80 = Math.Max(24.0, num74 * num6 * 1.5);
		double num81 = Math.Max(24.0, num77 * num6 * 1.5);
		double num82 = num72 + 45.0;
		if (!(num74 <= 0.0))
		{
			double num83 = ((!waterTankWallItem.FlipTopHookInner) ? 1 : (-1));
			((Panel)zYtC1Q8Zj8y).Children.Add((UIElement)new Line
			{
				X1 = num82,
				Y1 = num14,
				X2 = num82 + num80 * num83,
				Y2 = num14,
				Stroke = (Brush)(object)stroke,
				StrokeThickness = 2.5
			});
			WYlC1TsqEAL((Panel)zYtC1Q8Zj8y, Math.Min(num82, num82 + num80 * num83), num14 - 8.0, Math.Max(num82, num82 + num80 * num83), num14 - 8.0, $"{num74:0}", bool_6: true);
		}
		((Panel)zYtC1Q8Zj8y).Children.Add((UIElement)new Line
		{
			X1 = num82,
			Y1 = num14,
			X2 = num82,
			Y2 = num15,
			Stroke = (Brush)(object)stroke,
			StrokeThickness = 2.5
		});
		WYlC1TsqEAL((Panel)zYtC1Q8Zj8y, num82 - 20.0, num14, num82 - 20.0, num15, $"{num4:0}", bool_6: false);
		if (!(num75 <= 0.0))
		{
			double num84 = ((!waterTankWallItem.FlipBottomHookInner) ? 1 : (-1));
			((Panel)zYtC1Q8Zj8y).Children.Add((UIElement)new Line
			{
				X1 = num82,
				Y1 = num15,
				X2 = num82 + num80 * num84,
				Y2 = num15,
				Stroke = (Brush)(object)stroke,
				StrokeThickness = 2.5
			});
			WYlC1TsqEAL((Panel)zYtC1Q8Zj8y, Math.Min(num82, num82 + num80 * num84), num15 + 10.0, Math.Max(num82, num82 + num80 * num84), num15 + 10.0, $"{num75:0}", bool_6: true);
		}
		string string_2 = $"[1a] Lớp trong: {num73} thanh {waterTankWallItem.VerticalDiameter} a{waterTankWallItem.VerticalSpacing:0} · L_cắt = {num76:0} mm";
		CRXC1ZZymUp((Panel)zYtC1Q8Zj8y, num82 + 12.0, num15 - 15.0, string_2, 10.0, (Brush)(object)brush_, -90.0, FontWeights.Normal);
		double num85 = num82 + 75.0;
		if (!(num77 <= 0.0))
		{
			double num86 = (waterTankWallItem.FlipTopHookOuter ? 1 : (-1));
			((Panel)zYtC1Q8Zj8y).Children.Add((UIElement)new Line
			{
				X1 = num85,
				Y1 = num14,
				X2 = num85 + num81 * num86,
				Y2 = num14,
				Stroke = (Brush)(object)stroke,
				StrokeThickness = 2.5
			});
			WYlC1TsqEAL((Panel)zYtC1Q8Zj8y, Math.Min(num85, num85 + num81 * num86), num14 - 8.0, Math.Max(num85, num85 + num81 * num86), num14 - 8.0, $"{num77:0}", bool_6: true);
		}
		((Panel)zYtC1Q8Zj8y).Children.Add((UIElement)new Line
		{
			X1 = num85,
			Y1 = num14,
			X2 = num85,
			Y2 = num15,
			Stroke = (Brush)(object)stroke,
			StrokeThickness = 2.5
		});
		if (!(num78 <= 0.0))
		{
			double num87 = (waterTankWallItem.FlipBottomHookOuter ? 1 : (-1));
			((Panel)zYtC1Q8Zj8y).Children.Add((UIElement)new Line
			{
				X1 = num85,
				Y1 = num15,
				X2 = num85 + num81 * num87,
				Y2 = num15,
				Stroke = (Brush)(object)stroke,
				StrokeThickness = 2.5
			});
			WYlC1TsqEAL((Panel)zYtC1Q8Zj8y, Math.Min(num85, num85 + num81 * num87), num15 + 10.0, Math.Max(num85, num85 + num81 * num87), num15 + 10.0, $"{num78:0}", bool_6: true);
		}
		string string_3 = $"[1b] Lớp ngoài: {num73} thanh {waterTankWallItem.VerticalDiameter} a{waterTankWallItem.VerticalSpacing:0} · L_cắt = {num79:0} mm";
		CRXC1ZZymUp((Panel)zYtC1Q8Zj8y, num85 + 12.0, num15 - 15.0, string_3, 10.0, (Brush)(object)brush_, -90.0, FontWeights.Normal);
		double num88 = num85 + 65.0;
		double num89 = num13 + 15.0;
		int num90 = (int)((height - 2.0 * coverTopBottom) / waterTankWallItem.HorizontalSpacing) + 1;
		if (num90 < 1)
		{
			num90 = 1;
		}
		int num91 = num90 * 2;
		double num92 = length - 2.0 * coverStartEnd;
		double num93 = (waterTankWallItem.HasHorizontalHook ? waterTankWallItem.HorizontalHookLength : 0.0);
		double num94 = num92 + ((!waterTankWallItem.HasHorizontalHook) ? 0.0 : (2.0 * num93));
		uCkC132Zpru((Panel)zYtC1Q8Zj8y, num88, num89, "[2] THÉP NGANG (2 LỚP)", 11.5, (Brush)(object)val, FontWeights.Bold);
		uCkC132Zpru((Panel)zYtC1Q8Zj8y, num88, num89 + 18.0, $"2 x {num90} = {num91} thanh {waterTankWallItem.HorizontalDiameter} a{waterTankWallItem.HorizontalSpacing:0} · L_cắt = {num94:0} mm", 10.0, (Brush)(object)brush_);
		double num95 = num88 + 45.0;
		double num96 = 240.0;
		double num97 = num95 + num96;
		double num98 = num89 + 45.0;
		double num99 = 18.0;
		((Panel)zYtC1Q8Zj8y).Children.Add((UIElement)new Line
		{
			X1 = num95,
			Y1 = num98,
			X2 = num97,
			Y2 = num98,
			Stroke = (Brush)(object)val,
			StrokeThickness = 2.5
		});
		WYlC1TsqEAL((Panel)zYtC1Q8Zj8y, num95, num98 + 15.0, num97, num98 + 15.0, $"{num92:0}", bool_6: true);
		if (waterTankWallItem.HasHorizontalHook && !(num93 <= 0.0))
		{
			((Panel)zYtC1Q8Zj8y).Children.Add((UIElement)new Line
			{
				X1 = num95,
				Y1 = num98,
				X2 = num95,
				Y2 = num98 + num99,
				Stroke = (Brush)(object)val,
				StrokeThickness = 2.5
			});
			((Panel)zYtC1Q8Zj8y).Children.Add((UIElement)new Line
			{
				X1 = num97,
				Y1 = num98,
				X2 = num97,
				Y2 = num98 + num99,
				Stroke = (Brush)(object)val,
				StrokeThickness = 2.5
			});
			WYlC1TsqEAL((Panel)zYtC1Q8Zj8y, num95 - 18.0, num98, num95 - 18.0, num98 + num99, $"{num93:0}", bool_6: false);
		}
		double num100 = num89 + 105.0;
		if (waterTankWallItem.HasCLink)
		{
			int num101 = (int)((length - 2.0 * coverStartEnd) / waterTankWallItem.CLinkHorizontalSpacing) + 1;
			int num102 = Math.Max(1, (int)((double)num90 / (waterTankWallItem.CLinkVerticalSpacing / waterTankWallItem.HorizontalSpacing)));
			int num103 = Math.Max(1, num102 * num101);
			double num104 = thickness - 2.0 * coverLeftRight;
			double num105 = 80.0;
			double num106 = num104 + 160.0;
			uCkC132Zpru((Panel)zYtC1Q8Zj8y, num88, num100, "[3] ĐAI C CHỐNG PHÌNH (135° - CHUẨN VÁCH HẦM)", 11.5, (Brush)(object)val2, FontWeights.Bold);
			uCkC132Zpru((Panel)zYtC1Q8Zj8y, num88, num100 + 18.0, $"{num103} thanh Đai C {waterTankWallItem.CLinkDiameter} a{waterTankWallItem.CLinkVerticalSpacing:0}x{waterTankWallItem.CLinkHorizontalSpacing:0} · L_cắt = {num106:0} mm (Thân={num104:0}, 2 Móc={160.0:0})", 10.0, (Brush)(object)brush_);
			double num107 = num88 + 45.0;
			double num108 = 130.0;
			double num109 = num107 + num108;
			double num110 = ((!waterTankWallItem.FlipCLinkHook) ? 1 : (-1));
			double num111 = (waterTankWallItem.FlipCLinkHook ? (num100 + 68.0) : (num100 + 48.0));
			PathGeometry data2 = APqC1cdKD6y(num107, num109, num111, 8.0, 16.0, waterTankWallItem.CLinkHookType ?? "135", num110);
			((Panel)zYtC1Q8Zj8y).Children.Add((UIElement)new Path
			{
				Data = (Geometry)(object)data2,
				Stroke = (Brush)(object)val2,
				StrokeThickness = 2.5,
				StrokeStartLineCap = (PenLineCap)2,
				StrokeEndLineCap = (PenLineCap)2
			});
			double num112 = num111;
			Ellipse val23 = new Ellipse
			{
				Width = 10.0,
				Height = 10.0,
				Fill = (Brush)(object)val
			};
			Canvas.SetLeft((UIElement)(object)val23, num107 - 5.0);
			Canvas.SetTop((UIElement)(object)val23, num112 - 5.0);
			((Panel)zYtC1Q8Zj8y).Children.Add((UIElement)(object)val23);
			Ellipse val24 = new Ellipse
			{
				Width = 10.0,
				Height = 10.0,
				Fill = (Brush)(object)val
			};
			Canvas.SetLeft((UIElement)(object)val24, num109 - 5.0);
			Canvas.SetTop((UIElement)(object)val24, num112 - 5.0);
			((Panel)zYtC1Q8Zj8y).Children.Add((UIElement)(object)val24);
			WYlC1TsqEAL((Panel)zYtC1Q8Zj8y, num107, num111 - 15.0 * num110, num109, num111 - 15.0 * num110, $"{num104:0}", bool_6: true);
			WYlC1TsqEAL((Panel)zYtC1Q8Zj8y, num107 - 22.0, Math.Min(num111, num111 + 24.0 * num110), num107 - 22.0, Math.Max(num111, num111 + 24.0 * num110), $"{num105:0}", bool_6: false);
			num100 += 105.0;
		}
		if (((WaterTankWallDetailModel)sKeC1hT2ynu).EnableBottomHaunch)
		{
			double num113 = ((((WaterTankWallDetailModel)sKeC1hT2ynu).BottomHaunchL1 <= 0.0) ? 510.0 : ((WaterTankWallDetailModel)sKeC1hT2ynu).BottomHaunchL1);
			double num114 = ((((WaterTankWallDetailModel)sKeC1hT2ynu).BottomHaunchL3 <= 0.0) ? 500.0 : ((WaterTankWallDetailModel)sKeC1hT2ynu).BottomHaunchL3);
			double num115 = bottomChamferY + (num17 - coverLeftRight) + (thickness - 2.0 * coverLeftRight);
			double num116 = Math.Round(Math.Sqrt(2.0) * num115);
			double num117 = num113 + num116 + num114;
			int num118 = (int)((length - 2.0 * coverStartEnd) / ((WaterTankWallDetailModel)sKeC1hT2ynu).BottomHaunchSpacing) + 1;
			uCkC132Zpru((Panel)zYtC1Q8Zj8y, num88, num100, "[4] THÉP NÁCH CHÂN MÓNG (3 ĐOẠN UỐN 135° - VÁT 45°)", 11.5, (Brush)(object)val3, FontWeights.Bold);
			uCkC132Zpru((Panel)zYtC1Q8Zj8y, num88, num100 + 18.0, $"{num118} thanh {((WaterTankWallDetailModel)sKeC1hT2ynu).BottomHaunchDiameter} a{((WaterTankWallDetailModel)sKeC1hT2ynu).BottomHaunchSpacing:0} · L_cắt = {num117:0} mm (C={num113:0}, B={num116:0}, A={num114:0})", 10.0, (Brush)(object)brush_);
			double num119 = num88 + 45.0;
			double num120 = num100 + 40.0;
			double num121 = 40.0;
			double num122 = 60.0;
			double num123 = 60.0;
			PathFigure val25 = new PathFigure
			{
				StartPoint = new Point(num119, num120)
			};
			val25.Segments.Add((PathSegment)new LineSegment(new Point(num119, num120 + num121), true));
			val25.Segments.Add((PathSegment)new LineSegment(new Point(num119 + num122, num120 + num121 + num122), true));
			val25.Segments.Add((PathSegment)new LineSegment(new Point(num119 + num122 + num123, num120 + num121 + num122), true));
			PathGeometry val26 = new PathGeometry();
			val26.Figures.Add(val25);
			((Panel)zYtC1Q8Zj8y).Children.Add((UIElement)new Path
			{
				Data = (Geometry)(object)val26,
				Stroke = (Brush)(object)val3,
				StrokeThickness = 2.5,
				StrokeStartLineCap = (PenLineCap)2,
				StrokeEndLineCap = (PenLineCap)2
			});
			WYlC1TsqEAL((Panel)zYtC1Q8Zj8y, num119 - 15.0, num120, num119 - 15.0, num120 + num121, $"C={num113:0}", bool_6: false);
			uCkC132Zpru((Panel)zYtC1Q8Zj8y, num119 + 30.0 + 5.0, num120 + num121 + 30.0 - 10.0, $"B={num116:0} (45°)", 9.5, (Brush)(object)val3, FontWeights.SemiBold);
			WYlC1TsqEAL((Panel)zYtC1Q8Zj8y, num119 + num122, num120 + num121 + num122 + 15.0, num119 + num122 + num123, num120 + num121 + num122 + 15.0, $"A={num114:0}", bool_6: true);
		}
	}

	private static PathGeometry APqC1cdKD6y(double double_1, double double_2, double double_3, double double_4, double double_5, string string_0, double double_6)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Expected O, but got Unknown
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Expected O, but got Unknown
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0326: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Expected O, but got Unknown
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Expected O, but got Unknown
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_036f: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Unknown result type (might be due to invalid IL or missing references)
		//IL_038b: Expected O, but got Unknown
		//IL_0396: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a6: Expected O, but got Unknown
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Expected O, but got Unknown
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Expected O, but got Unknown
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Expected O, but got Unknown
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Expected O, but got Unknown
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Expected O, but got Unknown
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Expected O, but got Unknown
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Expected O, but got Unknown
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Expected O, but got Unknown
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Expected O, but got Unknown
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Expected O, but got Unknown
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Expected O, but got Unknown
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Expected O, but got Unknown
		PathGeometry val = new PathGeometry();
		bool num = (string_0 ?? "").Contains("180");
		bool flag = (string_0 ?? "").Contains("90");
		bool num2 = !num && !flag;
		double num3 = Math.Sqrt(2.0) / 2.0;
		if (!num2)
		{
			if (!flag)
			{
				double num4 = double_1 + double_4 + double_5;
				double num5 = double_3 + 2.0 * double_4 * double_6;
				double num6 = double_1 + double_4;
				double num7 = double_3 + 2.0 * double_4 * double_6;
				double num8 = double_2 - double_4;
				double num9 = double_3 + 2.0 * double_4 * double_6;
				double num10 = double_2 - double_4 - double_5;
				double num11 = double_3 + 2.0 * double_4 * double_6;
				SweepDirection val2 = (SweepDirection)((!(double_6 <= 0.0)) ? 1 : 0);
				PathFigure val3 = new PathFigure
				{
					StartPoint = new Point(num4, num5),
					IsFilled = false
				};
				val3.Segments.Add((PathSegment)new LineSegment(new Point(num6, num7), true));
				val3.Segments.Add((PathSegment)new ArcSegment(new Point(double_1 + double_4, double_3), new Size(double_4, double_4), 0.0, false, val2, true));
				val3.Segments.Add((PathSegment)new LineSegment(new Point(double_2 - double_4, double_3), true));
				val3.Segments.Add((PathSegment)new ArcSegment(new Point(num8, num9), new Size(double_4, double_4), 0.0, false, val2, true));
				val3.Segments.Add((PathSegment)new LineSegment(new Point(num10, num11), true));
				val.Figures.Add(val3);
			}
			else
			{
				double num12 = double_3 + (double_4 + double_5) * double_6;
				double num13 = double_3 + double_4 * double_6;
				double num14 = double_3 + double_4 * double_6;
				double num15 = double_3 + (double_4 + double_5) * double_6;
				SweepDirection val4 = (SweepDirection)((!(double_6 <= 0.0)) ? 1 : 0);
				PathFigure val5 = new PathFigure
				{
					StartPoint = new Point(double_1, num12),
					IsFilled = false
				};
				val5.Segments.Add((PathSegment)new LineSegment(new Point(double_1, num13), true));
				val5.Segments.Add((PathSegment)new ArcSegment(new Point(double_1 + double_4, double_3), new Size(double_4, double_4), 0.0, false, val4, true));
				val5.Segments.Add((PathSegment)new LineSegment(new Point(double_2 - double_4, double_3), true));
				val5.Segments.Add((PathSegment)new ArcSegment(new Point(double_2, num14), new Size(double_4, double_4), 0.0, false, val4, true));
				val5.Segments.Add((PathSegment)new LineSegment(new Point(double_2, num15), true));
				val.Figures.Add(val5);
			}
		}
		else
		{
			double num16 = double_1 + double_4;
			double num17 = double_3 + double_4 * double_6;
			double num18 = num16 - double_4 * num3;
			double num19 = num17 + double_4 * num3 * double_6;
			double num20 = num18 + double_5 * num3;
			double num21 = num19 + double_5 * num3 * double_6;
			double num22 = double_2 - double_4;
			double num23 = double_3 + double_4 * double_6;
			double num24 = num22 + double_4 * num3;
			double num25 = num23 + double_4 * num3 * double_6;
			double num26 = num24 - double_5 * num3;
			double num27 = num25 + double_5 * num3 * double_6;
			SweepDirection val6 = (SweepDirection)((!(double_6 <= 0.0)) ? 1 : 0);
			PathFigure val7 = new PathFigure
			{
				StartPoint = new Point(num20, num21),
				IsFilled = false
			};
			val7.Segments.Add((PathSegment)new LineSegment(new Point(num18, num19), true));
			val7.Segments.Add((PathSegment)new ArcSegment(new Point(double_1 + double_4, double_3), new Size(double_4, double_4), 0.0, false, val6, true));
			val7.Segments.Add((PathSegment)new LineSegment(new Point(double_2 - double_4, double_3), true));
			val7.Segments.Add((PathSegment)new ArcSegment(new Point(num24, num25), new Size(double_4, double_4), 0.0, false, val6, true));
			val7.Segments.Add((PathSegment)new LineSegment(new Point(num26, num27), true));
			val.Figures.Add(val7);
		}
		return val;
	}

	private static void WYlC1TsqEAL(Panel panel_0, double double_1, double double_2, double double_3, double double_4, string string_0, bool bool_6)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected O, but got Unknown
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Expected O, but got Unknown
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Expected O, but got Unknown
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Expected O, but got Unknown
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Expected O, but got Unknown
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Expected O, but got Unknown
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Expected O, but got Unknown
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		SolidColorBrush val = new SolidColorBrush(Color.FromRgb((byte)148, (byte)163, (byte)184));
		panel_0.Children.Add((UIElement)new Line
		{
			X1 = double_1,
			Y1 = double_2,
			X2 = double_3,
			Y2 = double_4,
			Stroke = (Brush)(object)val,
			StrokeThickness = 1.0
		});
		double num = 4.0;
		Size desiredSize;
		if (bool_6)
		{
			panel_0.Children.Add((UIElement)new Line
			{
				X1 = double_1 - num,
				Y1 = double_2 - num,
				X2 = double_1 + num,
				Y2 = double_2 + num,
				Stroke = (Brush)(object)val,
				StrokeThickness = 1.25
			});
			panel_0.Children.Add((UIElement)new Line
			{
				X1 = double_3 - num,
				Y1 = double_4 - num,
				X2 = double_3 + num,
				Y2 = double_4 + num,
				Stroke = (Brush)(object)val,
				StrokeThickness = 1.25
			});
			TextBlock val2 = new TextBlock
			{
				Text = string_0,
				FontSize = 9.0,
				Foreground = (Brush)(object)val
			};
			((UIElement)val2).Measure(new Size(1.0 / 0.0, 1.0 / 0.0));
			double num2 = (double_1 + double_3) / 2.0;
			desiredSize = ((UIElement)val2).DesiredSize;
			Canvas.SetLeft((UIElement)(object)val2, num2 - desiredSize.Width / 2.0);
			desiredSize = ((UIElement)val2).DesiredSize;
			Canvas.SetTop((UIElement)(object)val2, double_2 - desiredSize.Height - 1.0);
			panel_0.Children.Add((UIElement)(object)val2);
		}
		else
		{
			panel_0.Children.Add((UIElement)new Line
			{
				X1 = double_1 - num,
				Y1 = double_2 - num,
				X2 = double_1 + num,
				Y2 = double_2 + num,
				Stroke = (Brush)(object)val,
				StrokeThickness = 1.25
			});
			panel_0.Children.Add((UIElement)new Line
			{
				X1 = double_3 - num,
				Y1 = double_4 - num,
				X2 = double_3 + num,
				Y2 = double_4 + num,
				Stroke = (Brush)(object)val,
				StrokeThickness = 1.25
			});
			TextBlock val3 = new TextBlock
			{
				Text = string_0,
				FontSize = 9.0,
				Foreground = (Brush)(object)val
			};
			((UIElement)val3).Measure(new Size(1.0 / 0.0, 1.0 / 0.0));
			desiredSize = ((UIElement)val3).DesiredSize;
			Canvas.SetLeft((UIElement)(object)val3, double_1 - desiredSize.Width - 3.0);
			double num3 = (double_2 + double_4) / 2.0;
			desiredSize = ((UIElement)val3).DesiredSize;
			Canvas.SetTop((UIElement)(object)val3, num3 - desiredSize.Height / 2.0);
			panel_0.Children.Add((UIElement)(object)val3);
		}
	}

	private static void uCkC132Zpru(Panel panel_0, double double_1, double double_2, string string_0, double double_3, Brush brush_0, FontWeight? nullable_0 = null)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		TextBlock val = new TextBlock
		{
			Text = string_0,
			FontSize = double_3,
			Foreground = brush_0,
			FontWeight = (FontWeight)(nullable_0 ?? FontWeights.Normal)
		};
		Canvas.SetLeft((UIElement)(object)val, double_1);
		Canvas.SetTop((UIElement)(object)val, double_2);
		panel_0.Children.Add((UIElement)(object)val);
	}

	private static void CRXC1ZZymUp(Panel panel_0, double double_1, double double_2, string string_0, double double_3, Brush brush_0, double double_4, FontWeight? nullable_0 = null)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		//IL_004a: Expected O, but got Unknown
		TextBlock val = new TextBlock
		{
			Text = string_0,
			FontSize = double_3,
			Foreground = brush_0,
			FontWeight = (FontWeight)(nullable_0 ?? FontWeights.Normal),
			RenderTransform = (Transform)new RotateTransform(double_4)
		};
		Canvas.SetLeft((UIElement)(object)val, double_1);
		Canvas.SetTop((UIElement)(object)val, double_2);
		panel_0.Children.Add((UIElement)(object)val);
	}

	private static double eEYC1PlUKBq(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2)
	{
		if (xyz_0 == null || xyz_1 == null || xyz_2 == null)
		{
			return 1.7976931348623157E+308;
		}
		XYZ xYZ = new XYZ(xyz_0.X, xyz_0.Y, 0.0);
		XYZ xYZ2 = new XYZ(xyz_1.X, xyz_1.Y, 0.0);
		XYZ xYZ3 = new XYZ(xyz_2.X, xyz_2.Y, 0.0) - xYZ2;
		double num = xYZ3.DotProduct(xYZ3);
		if (num >= 1E-06)
		{
			double num2 = Math.Max(0.0, Math.Min(1.0, (xYZ - xYZ2).DotProduct(xYZ3) / num));
			XYZ source = xYZ2 + num2 * xYZ3;
			return xYZ.DistanceTo(source);
		}
		return xYZ.DistanceTo(xYZ2);
	}

	[CompilerGenerated]
	private void xFHC1R57ZYF(object? sender, PropertyChangedEventArgs e)
	{
		UpdateCanvas();
		oHvC1jnQydb();
	}

	[CompilerGenerated]
	private void dxLC1JalO0G(object object_6)
	{
		KEwC1MIWicf();
	}

	[CompilerGenerated]
	private void etNC1DluQOJ(object object_6)
	{
		z5SC19FVF8p();
	}

	[CompilerGenerated]
	private void f8dC1b2rZdk(object object_6)
	{
		zZIC1xCrBBm();
	}

	[CompilerGenerated]
	private void GvFC1vkhUcC(object object_6)
	{
		ky4C1mn0n8T();
	}

	[CompilerGenerated]
	private void raEC1B0FJhh(object object_6)
	{
		sH5C1lpZpbE();
	}

	internal static bool NaAAbxwY0uoCxaCCkLN7()
	{
		return gdepMRwYXh78SlUUAkM7 == null;
	}
}
