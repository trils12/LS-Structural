using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Foundation.CocVuong;

public sealed class SquarePileDetailingViewModel : ObservableObject
{
	private readonly Document jmAigFmkOO4;

	private object plyigYnxuh3;

	private SquarePileStirrupZone PExigdvWsNw;

	private SquarePilePreviewScene jDAigpaxEgR;

	private string OioigtAYdKm = "General";

	private string O6digzuvTL8 = "Elevation";

	private string Ga7iaV8XlKx = "ALL";

	private string De0ianqcFTn = "Sẵn sàng tạo cốt thép";

	private string WgNiasGiLVE;

	private bool uPMiaH44L54;

	[CompilerGenerated]
	private readonly ObservableCollection<SquarePileDetailModel> t6GiaUehVjk;

	[CompilerGenerated]
	private readonly ObservableCollection<double> r5SiaLOrF35;

	[CompilerGenerated]
	private readonly ObservableCollection<SquarePileValidationItem> IEsiaCP7xtY;

	[CompilerGenerated]
	private readonly ObservableCollection<string> fXdiai4oY1X;

	[CompilerGenerated]
	private readonly ICommand HvRiaet1J6q;

	[CompilerGenerated]
	private readonly ICommand ikgialBdWAK;

	[CompilerGenerated]
	private readonly ICommand Yw1iaMthCOt;

	[CompilerGenerated]
	private readonly ICommand hIiia9JOebO;

	[CompilerGenerated]
	private readonly ICommand m3HiaxKuQ0i;

	[CompilerGenerated]
	private readonly ICommand rBFiamBjyYn;

	[CompilerGenerated]
	private readonly ICommand GXAiajd6OEA;

	[CompilerGenerated]
	private readonly ICommand c11iaNovaCB;

	[CompilerGenerated]
	private readonly ICommand MjbiacLFkUb;

	internal static object wTn2AmQLZ8bhBKTIR58D;

	public ObservableCollection<SquarePileDetailModel> Piles
	{
		[CompilerGenerated]
		get
		{
			return t6GiaUehVjk;
		}
	}

	public ObservableCollection<double> DiameterOptions
	{
		[CompilerGenerated]
		get
		{
			return r5SiaLOrF35;
		}
	}

	public ObservableCollection<SquarePileValidationItem> ValidationItems
	{
		[CompilerGenerated]
		get
		{
			return IEsiaCP7xtY;
		}
	}

	public ObservableCollection<string> TemplateNames
	{
		[CompilerGenerated]
		get
		{
			return fXdiai4oY1X;
		}
	}

	public SquarePileDetailModel SelectedPile
	{
		get
		{
			return (SquarePileDetailModel)plyigYnxuh3;
		}
		set
		{
			if (plyigYnxuh3 != null)
			{
				((ObservableObject)plyigYnxuh3).PropertyChanged -= HsMigWdNLBr;
			}
			plyigYnxuh3 = value;
			if (plyigYnxuh3 != null)
			{
				((ObservableObject)plyigYnxuh3).PropertyChanged += HsMigWdNLBr;
			}
			OnPropertyChanged("SelectedPile");
			OnPropertyChanged("Model");
			z64ig8c1jLE();
		}
	}

	public SquarePileDetailModel Model => SelectedPile;

	public SquarePileStirrupZone SelectedStirrupZone
	{
		get
		{
			return PExigdvWsNw;
		}
		set
		{
			PExigdvWsNw = value;
			OnPropertyChanged("SelectedStirrupZone");
			if (value != null)
			{
				SelectedGroupKey = value.Id;
			}
		}
	}

	public SquarePilePreviewScene CurrentScene
	{
		get
		{
			return jDAigpaxEgR;
		}
		set
		{
			jDAigpaxEgR = value;
			OnPropertyChanged("CurrentScene");
		}
	}

	public string CurrentMode
	{
		get
		{
			return OioigtAYdKm;
		}
		set
		{
			OioigtAYdKm = value ?? "General";
			OnPropertyChanged("CurrentMode");
			OnPropertyChanged("IsGeneralMode");
			OnPropertyChanged("IsMainBarMode");
			OnPropertyChanged("IsStirrupMode");
			OnPropertyChanged("IsEndMeshMode");
			OnPropertyChanged("IsTipMode");
			OnPropertyChanged("IsLugMode");
			OnPropertyChanged("IsTemplateMode");
		}
	}

	public bool IsGeneralMode => CurrentMode == "General";

	public bool IsMainBarMode => CurrentMode == "Main";

	public bool IsStirrupMode => CurrentMode == "Stirrup";

	public bool IsEndMeshMode => CurrentMode == "EndMesh";

	public bool IsTipMode => CurrentMode == "Tip";

	public bool IsLugMode => CurrentMode == "Lug";

	public bool IsTemplateMode => CurrentMode == "Template";

	public string ActiveViewMode
	{
		get
		{
			return O6digzuvTL8;
		}
		set
		{
			O6digzuvTL8 = value ?? "Elevation";
			OnPropertyChanged("ActiveViewMode");
			OnPropertyChanged("IsElevationView");
			OnPropertyChanged("IsSectionView");
			OnPropertyChanged("IsTopDetailView");
			OnPropertyChanged("IsTipDetailView");
		}
	}

	public bool IsElevationView => ActiveViewMode == "Elevation";

	public bool IsSectionView => ActiveViewMode == "Section";

	public bool IsTopDetailView => ActiveViewMode == "TopDetail";

	public bool IsTipDetailView => ActiveViewMode == "TipDetail";

	public string SelectedGroupKey
	{
		get
		{
			return Ga7iaV8XlKx;
		}
		set
		{
			Ga7iaV8XlKx = value ?? "ALL";
			OnPropertyChanged("SelectedGroupKey");
			CurrentScene?.YpQiqpAidAC(Ga7iaV8XlKx);
		}
	}

	public string StatusMessage
	{
		get
		{
			return De0ianqcFTn;
		}
		set
		{
			De0ianqcFTn = value ?? "";
			OnPropertyChanged("StatusMessage");
		}
	}

	public string SelectedTemplateName
	{
		get
		{
			return WgNiasGiLVE;
		}
		set
		{
			WgNiasGiLVE = value;
			OnPropertyChanged("SelectedTemplateName");
		}
	}

	public ICommand SelectModeCommand
	{
		[CompilerGenerated]
		get
		{
			return HvRiaet1J6q;
		}
	}

	public ICommand SelectViewModeCommand
	{
		[CompilerGenerated]
		get
		{
			return ikgialBdWAK;
		}
	}

	public ICommand AddStirrupZoneCommand
	{
		[CompilerGenerated]
		get
		{
			return Yw1iaMthCOt;
		}
	}

	public ICommand RemoveStirrupZoneCommand
	{
		[CompilerGenerated]
		get
		{
			return hIiia9JOebO;
		}
	}

	public ICommand ResetStirrupZonesCommand
	{
		[CompilerGenerated]
		get
		{
			return m3HiaxKuQ0i;
		}
	}

	public ICommand ApplyTemplateCommand
	{
		[CompilerGenerated]
		get
		{
			return rBFiamBjyYn;
		}
	}

	public ICommand SaveTemplateCommand
	{
		[CompilerGenerated]
		get
		{
			return GXAiajd6OEA;
		}
	}

	public ICommand CreateRebarCommand
	{
		[CompilerGenerated]
		get
		{
			return c11iaNovaCB;
		}
	}

	public ICommand CloseWindowCommand
	{
		[CompilerGenerated]
		get
		{
			return MjbiacLFkUb;
		}
	}

	public SquarePileDetailingViewModel(IEnumerable<SquarePileDetailModel> ienumerable_0, IEnumerable<double> ienumerable_1 = null, Document document_1 = null)
	{
		jmAigFmkOO4 = document_1;
		t6GiaUehVjk = new ObservableCollection<SquarePileDetailModel>(ienumerable_0 ?? Enumerable.Empty<SquarePileDetailModel>());
		if (Piles.Count == 0)
		{
			Piles.Add(SquarePileDetailModel.CreateDefault());
		}
		IEsiaCP7xtY = new ObservableCollection<SquarePileValidationItem>();
		fXdiai4oY1X = new ObservableCollection<string>(SquarePileConfigStorage.PhGigDQ1wZb());
		double[] source = new double[14]
		{
			6.0, 8.0, 10.0, 12.0, 14.0, 16.0, 18.0, 20.0, 22.0, 25.0,
			28.0, 32.0, 36.0, 40.0
		};
		r5SiaLOrF35 = new ObservableCollection<double>((ienumerable_1 != null && ienumerable_1.Any()) ? ienumerable_1.OrderBy((double d) => d).ToList() : source.ToList());
		HvRiaet1J6q = new RelayCommand((object object_2) =>
		{
			CurrentMode = Convert.ToString(object_2) ?? "General";
		});
		ikgialBdWAK = new RelayCommand((object object_2) =>
		{
			ActiveViewMode = Convert.ToString(object_2) ?? "Elevation";
			z64ig8c1jLE();
		});
		Yw1iaMthCOt = new RelayCommand((object object_2) =>
		{
			zT8ig54DnJa();
		});
		hIiia9JOebO = new RelayCommand((object object_2) =>
		{
			RAFiguQgkwS();
		}, (object object_2) => SelectedStirrupZone != null);
		m3HiaxKuQ0i = new RelayCommand((object object_2) =>
		{
			if (Model != null)
			{
				SquarePileValidator.nP0iOEroWtH(Model);
				z64ig8c1jLE();
			}
		});
		rBFiamBjyYn = new RelayCommand((object object_2) =>
		{
			lL5ig1ktdsq(Convert.ToString(object_2));
		});
		GXAiajd6OEA = new RelayCommand((object object_2) =>
		{
			Xrdig7cLf2u(Convert.ToString(object_2));
		});
		c11iaNovaCB = new RelayCommand((object object_2) =>
		{
			hsGigOmatAO(object_2 as Window);
		});
		MjbiacLFkUb = new RelayCommand((object w) =>
		{
			(w as Window)?.Close();
		});
		SelectedPile = Piles.FirstOrDefault();
	}

	private void HsMigWdNLBr(object sender, PropertyChangedEventArgs e)
	{
		if (!uPMiaH44L54)
		{
			if (e.PropertyName == "LengthMm" || e.PropertyName == "SegmentKind" || e.PropertyName == "WidthMm")
			{
				SquarePileValidator.nP0iOEroWtH(Model);
			}
			z64ig8c1jLE();
		}
	}

	public void z64ig8c1jLE()
	{
		if (Model == null)
		{
			return;
		}
		uPMiaH44L54 = true;
		try
		{
			switch (ActiveViewMode)
			{
			case "TipDetail":
				CurrentScene = SquarePilePreviewBuilder.uPfig9q7oL5(Model, SelectedGroupKey);
				break;
			case "Section":
				CurrentScene = SquarePilePreviewBuilder.FUKigljPgFs(Model, SelectedGroupKey);
				break;
			default:
				CurrentScene = SquarePilePreviewBuilder.IYWigek1Q4b(Model, SelectedGroupKey);
				break;
			case "TopDetail":
				CurrentScene = SquarePilePreviewBuilder.nYAigMrxi9i(Model, SelectedGroupKey);
				break;
			}
			ValidationItems.Clear();
			foreach (SquarePileValidationItem item in SquarePileValidator.Validate(Model))
			{
				ValidationItems.Add(item);
			}
		}
		finally
		{
			uPMiaH44L54 = false;
		}
	}

	private void zT8ig54DnJa()
	{
		if (Model != null)
		{
			double num = Model.StirrupZones.LastOrDefault()?.EndMm ?? 0.0;
			double endMm = Math.Min(Model.LengthMm, num + 1000.0);
			Model.StirrupZones.Add(new SquarePileStirrupZone
			{
				Name = $"Vùng đai {Model.StirrupZones.Count + 1}",
				StartMm = num,
				EndMm = endMm,
				DiameterMm = 6.0,
				SpacingMm = 150.0
			});
			z64ig8c1jLE();
		}
	}

	private void RAFiguQgkwS()
	{
		if (Model != null && SelectedStirrupZone != null)
		{
			Model.StirrupZones.Remove(SelectedStirrupZone);
			SelectedStirrupZone = null;
			z64ig8c1jLE();
		}
	}

	private void lL5ig1ktdsq(string string_5)
	{
		string text = ((!string.IsNullOrWhiteSpace(string_5)) ? string_5 : SelectedTemplateName);
		if (!string.IsNullOrWhiteSpace(text))
		{
			SquarePileDetailModel squarePileDetailModel = SquarePileConfigStorage.LhaigJVk61R(text);
			if (squarePileDetailModel != null && Model != null)
			{
				Model.SegmentKind = squarePileDetailModel.SegmentKind;
				Model.WidthMm = squarePileDetailModel.WidthMm;
				Model.HeightMm = squarePileDetailModel.HeightMm;
				Model.LengthMm = squarePileDetailModel.LengthMm;
				Model.CoverMm = squarePileDetailModel.CoverMm;
				Model.MainBarDiameterMm = squarePileDetailModel.MainBarDiameterMm;
				Model.MainCornerBarCount = squarePileDetailModel.MainCornerBarCount;
				Model.MainSideBarCount = squarePileDetailModel.MainSideBarCount;
				Model.HasTopHook90 = squarePileDetailModel.HasTopHook90;
				Model.TopHookLengthMm = squarePileDetailModel.TopHookLengthMm;
				Model.TipLengthMm = squarePileDetailModel.TipLengthMm;
				Model.CenterTipBarDiameterMm = squarePileDetailModel.CenterTipBarDiameterMm;
				Model.CenterTipBarLengthMm = squarePileDetailModel.CenterTipBarLengthMm;
				Model.HasCenterTipBar = squarePileDetailModel.HasCenterTipBar;
				Model.HasTipSpiral = squarePileDetailModel.HasTipSpiral;
				Model.EndMeshLayerCount = squarePileDetailModel.EndMeshLayerCount;
				Model.EndMeshBarDiameterMm = squarePileDetailModel.EndMeshBarDiameterMm;
				Model.HasTopEndMesh = squarePileDetailModel.HasTopEndMesh;
				Model.HasBottomEndMesh = squarePileDetailModel.HasBottomEndMesh;
				Model.HasLiftingLugs = squarePileDetailModel.HasLiftingLugs;
				Model.LiftingLugDiameterMm = squarePileDetailModel.LiftingLugDiameterMm;
				SquarePileValidator.nP0iOEroWtH(Model);
				z64ig8c1jLE();
				StatusMessage = "Đã nạp template: " + text;
			}
		}
	}

	private void Xrdig7cLf2u(string string_5)
	{
		if (Model == null)
		{
			return;
		}
		string text = (string.IsNullOrWhiteSpace(string_5) ? ("Template_" + Model.HostMark) : string_5.Trim());
		SquarePileConfigStorage.lX2igRwbWGs(text, Model);
		TemplateNames.Clear();
		foreach (string item in SquarePileConfigStorage.PhGigDQ1wZb())
		{
			TemplateNames.Add(item);
		}
		SelectedTemplateName = text;
		StatusMessage = "Đã lưu template: " + text;
	}

	private void hsGigOmatAO(Window window_0)
	{
		if (jmAigFmkOO4 != null)
		{
			if (Model == null)
			{
				return;
			}
			Element element = jmAigFmkOO4.GetElement(new ElementId(Model.HostElementId));
			if (element != null)
			{
				using (Transaction transaction = new Transaction(jmAigFmkOO4, "Bố trí thép cọc vuông " + Model.HostMark))
				{
					transaction.Start();
					try
					{
						(int, int, int, int, int) tuple = SquarePileRebarHelper.B9AigQeUkBT(jmAigFmkOO4, Model, element);
						transaction.Commit();
						SquarePileConfigStorage.Save(Model.HostMark, Model);
						MessageBox.Show($"Đã bố trí cốt thép thành công cho cọc {Model.HostMark}:\n• {tuple.Item1} thanh thép chủ dọc\n• {tuple.Item2} đai hộp vuông\n• {tuple.Item3} thanh lưới thép đầu cọc\n• {tuple.Item4} thanh thép mũi dẫn hướng\n• {tuple.Item5} móc cẩu cọc (0.207L)", "HT Structural - Hoàn Tất", MessageBoxButton.OK, MessageBoxImage.Asterisk);
						window_0?.Close();
						return;
					}
					catch (Exception ex)
					{
						transaction.RollBack();
						MessageBox.Show("Lỗi khi tạo cốt thép: " + ex.Message, "HT Structural - Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
						return;
					}
				}
			}
			MessageBox.Show($"Không tìm thấy đối tượng cọc host ID={Model.HostElementId} trong mô hình.", "HT Structural", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
		else
		{
			MessageBox.Show("Không tìm thấy kết nối Revit Document hợp lệ.", "HT Structural", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	[CompilerGenerated]
	private void KPnigqnAcOM(object object_2)
	{
		CurrentMode = Convert.ToString(object_2) ?? "General";
	}

	[CompilerGenerated]
	private void GKYiggVX3CK(object object_2)
	{
		ActiveViewMode = Convert.ToString(object_2) ?? "Elevation";
		z64ig8c1jLE();
	}

	[CompilerGenerated]
	private void ehQigaqEc2g(object object_2)
	{
		zT8ig54DnJa();
	}

	[CompilerGenerated]
	private void JpIigKDiYlw(object object_2)
	{
		RAFiguQgkwS();
	}

	[CompilerGenerated]
	private bool IK2igEmwqxX(object object_2)
	{
		return SelectedStirrupZone != null;
	}

	[CompilerGenerated]
	private void kCLig4WqEXR(object object_2)
	{
		if (Model != null)
		{
			SquarePileValidator.nP0iOEroWtH(Model);
			z64ig8c1jLE();
		}
	}

	[CompilerGenerated]
	private void peoigo6luJq(object object_2)
	{
		lL5ig1ktdsq(Convert.ToString(object_2));
	}

	[CompilerGenerated]
	private void ocpigkRToh0(object object_2)
	{
		Xrdig7cLf2u(Convert.ToString(object_2));
	}

	[CompilerGenerated]
	private void sOZigAXuhGK(object object_2)
	{
		hsGigOmatAO(object_2 as Window);
	}

	internal static bool OX3uxqQLP3ZoTXRRchsF()
	{
		return wTn2AmQLZ8bhBKTIR58D == null;
	}
}
