using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Views;

namespace HtStructural.Addin.Features.Rebar.Beam.Main;

public partial class BeamRebarClearWindow : BaseWindow, INotifyPropertyChanged, IComponentConnector
{
	private readonly BeamGroupModel ha1sGomedCn;

	private readonly List<BeamGroupModel> uFQsGkOf3OC;

	private readonly List<BeamGroupModel> dUasGAstYhS;

	private readonly string WWUsGFqGRW0;

	private bool y4AsGYMUCkn;

	private bool kbssGdc1Ohh;

	private bool zvJsGp7jGfO;

	private bool slnsGtpjWxd;

	private bool XDQsGzcGjlx = true;

	private bool CrjshV63DcJ;

	private bool weIshnifDwI = true;

	private bool KhishsUIaMd = true;

	[CompilerGenerated]
	private readonly string wO8shH5Tbh9;

	[CompilerGenerated]
	private readonly string Q0ushUiCyQD;

	[CompilerGenerated]
	private readonly string VOishL0FAB2;

	[CompilerGenerated]
	private readonly string rngshCm67oY;

	[CompilerGenerated]
	private BeamRebarClearOptions ckTshidO03A;

	private bool gEPsheDuyht;

	private static object QtRWDgwl5W345nQGYcqj;

	public bool HasSelectedBeam => ha1sGomedCn != null;

	public bool HasCheckedBeams
	{
		get
		{
			if (dUasGAstYhS != null)
			{
				return dUasGAstYhS.Count > 0;
			}
			return false;
		}
	}

	public string CurrentBeamText
	{
		[CompilerGenerated]
		get
		{
			return wO8shH5Tbh9;
		}
	}

	public string CheckedBeamsText
	{
		[CompilerGenerated]
		get
		{
			return Q0ushUiCyQD;
		}
	}

	public string StoryBeamsText
	{
		[CompilerGenerated]
		get
		{
			return VOishL0FAB2;
		}
	}

	public string AllBeamsText
	{
		[CompilerGenerated]
		get
		{
			return rngshCm67oY;
		}
	}

	public bool IsScopeCurrent
	{
		get
		{
			return y4AsGYMUCkn;
		}
		set
		{
			y4AsGYMUCkn = value;
			OnPropertyChanged("IsScopeCurrent");
		}
	}

	public bool IsScopeChecked
	{
		get
		{
			return kbssGdc1Ohh;
		}
		set
		{
			kbssGdc1Ohh = value;
			OnPropertyChanged("IsScopeChecked");
		}
	}

	public bool IsScopeStory
	{
		get
		{
			return zvJsGp7jGfO;
		}
		set
		{
			zvJsGp7jGfO = value;
			OnPropertyChanged("IsScopeStory");
		}
	}

	public bool IsScopeAll
	{
		get
		{
			return slnsGtpjWxd;
		}
		set
		{
			slnsGtpjWxd = value;
			OnPropertyChanged("IsScopeAll");
		}
	}

	public bool IsClearRebar
	{
		get
		{
			return XDQsGzcGjlx;
		}
		set
		{
			XDQsGzcGjlx = value;
			OnPropertyChanged("IsClearRebar");
		}
	}

	public bool IsResetGeometry
	{
		get
		{
			return CrjshV63DcJ;
		}
		set
		{
			CrjshV63DcJ = value;
			OnPropertyChanged("IsResetGeometry");
		}
	}

	public bool IsClearExtensibleStorage
	{
		get
		{
			return weIshnifDwI;
		}
		set
		{
			weIshnifDwI = value;
			OnPropertyChanged("IsClearExtensibleStorage");
		}
	}

	public bool IsClearDiskFiles
	{
		get
		{
			return KhishsUIaMd;
		}
		set
		{
			KhishsUIaMd = value;
			OnPropertyChanged("IsClearDiskFiles");
		}
	}

	public BeamRebarClearOptions Result
	{
		[CompilerGenerated]
		get
		{
			return ckTshidO03A;
		}
		[CompilerGenerated]
		private set
		{
			ckTshidO03A = value;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public void nJLsGgxcA9F()
	{
		IsClearExtensibleStorage = false;
		if (ExtensibleStorageOption != null)
		{
			((UIElement)ExtensibleStorageOption).Visibility = Visibility.Collapsed;
		}
	}

	public BeamRebarClearWindow(BeamGroupModel beamGroupModel_1, List<BeamGroupModel> list_2, List<BeamGroupModel> list_3, string string_5)
	{
		InitializeComponent();
		ha1sGomedCn = beamGroupModel_1;
		uFQsGkOf3OC = list_2 ?? new List<BeamGroupModel>();
		dUasGAstYhS = list_3 ?? new List<BeamGroupModel>();
		WWUsGFqGRW0 = ((!string.IsNullOrWhiteSpace(string_5)) ? string_5 : "Unknown");
		if (ha1sGomedCn == null)
		{
			wO8shH5Tbh9 = "(Chua chon dam nao)";
		}
		else
		{
			wO8shH5Tbh9 = $": {ha1sGomedCn.Name} ({(int)Math.Round(ha1sGomedCn.BeamWidth)}x{(int)Math.Round(ha1sGomedCn.BeamHeight)})";
		}
		Q0ushUiCyQD = $"({dUasGAstYhS.Count} dam duoc tich)";
		int value = Enumerable.Count(uFQsGkOf3OC, (BeamGroupModel beamGroupModel) => string.Equals(beamGroupModel.LevelName, WWUsGFqGRW0, StringComparison.OrdinalIgnoreCase));
		VOishL0FAB2 = $": {WWUsGFqGRW0} ({value} dam)";
		rngshCm67oY = $"({uFQsGkOf3OC.Count} dam trong mo hinh)";
		if (!HasSelectedBeam)
		{
			if (!HasCheckedBeams)
			{
				zvJsGp7jGfO = true;
			}
			else
			{
				kbssGdc1Ohh = true;
			}
		}
		else
		{
			y4AsGYMUCkn = true;
		}
		DataContext = this;
	}

	private void vT2sGa92ZOf(object sender, RoutedEventArgs e)
	{
		if (!IsClearRebar && !IsResetGeometry && !IsClearExtensibleStorage && !IsClearDiskFiles)
		{
			MessageBox.Show("Vui long chon it nhat mot noi dung du lieu can xoa.", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			return;
		}
		int num = 0;
		ClearScope scope;
		if (IsScopeCurrent)
		{
			if (ha1sGomedCn == null)
			{
				MessageBox.Show("Chua co dam nao duoc chon trong danh sach.", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				return;
			}
			scope = ClearScope.CurrentBeam;
			num = 1;
		}
		else if (!IsScopeChecked)
		{
			if (!IsScopeStory)
			{
				scope = ClearScope.AllBeams;
				num = uFQsGkOf3OC.Count;
			}
			else
			{
				scope = ClearScope.CurrentStory;
				num = Enumerable.Count(uFQsGkOf3OC, (BeamGroupModel beamGroupModel_1) => string.Equals(beamGroupModel_1.LevelName, WWUsGFqGRW0, StringComparison.OrdinalIgnoreCase));
			}
		}
		else
		{
			if (dUasGAstYhS.Count == 0)
			{
				MessageBox.Show("Khong co dam nao dang duoc tich chon tren cay danh sach.", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				return;
			}
			scope = ClearScope.CheckedInTree;
			num = dUasGAstYhS.Count;
		}
		if (num != 0)
		{
			if (MessageBox.Show($"Ban co chac chan muon thuc hien xoa cho {num} dam theo cac tuy chon da danh dau?\n(Luu y: Thao tac khong the hoan tac)", "Xac nhan xoa", MessageBoxButton.YesNo, MessageBoxImage.Exclamation) == MessageBoxResult.Yes)
			{
				Result = new BeamRebarClearOptions
				{
					Scope = scope,
					ClearRebar = IsClearRebar,
					ResetGeometry = IsResetGeometry,
					ClearExtensibleStorage = IsClearExtensibleStorage,
					ClearDiskFiles = IsClearDiskFiles
				};
				DialogResult = true;
				Close();
			}
		}
		else
		{
			MessageBox.Show("Khong tim thay dam nao trong pham vi da chon de thuc hien xoa.", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
	}

	private void zPDsGK5WCVs(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
		Close();
	}

	protected virtual void OnPropertyChanged(string string_5)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string_5));
	}


	[CompilerGenerated]
	private bool kZCsGEvd38X(BeamGroupModel beamGroupModel_1)
	{
		return string.Equals(beamGroupModel_1.LevelName, WWUsGFqGRW0, StringComparison.OrdinalIgnoreCase);
	}

	[CompilerGenerated]
	private bool mYgsG4imXCN(BeamGroupModel beamGroupModel_1)
	{
		return string.Equals(beamGroupModel_1.LevelName, WWUsGFqGRW0, StringComparison.OrdinalIgnoreCase);
	}

	internal static bool YtyxJawluwTEgZYYZmRc()
	{
		return QtRWDgwl5W345nQGYcqj == null;
	}
}
