using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Beam.Main;

using Point = System.Windows.Point;

namespace HtStructural.Addin.Features.Setup.Management;

public class RampSlabDetailingViewModel : ObservableObject
{
	private readonly Document GYGHobCFjVS;

	private readonly UIDocument PdJHovcs1vO;

	private readonly object CacHoB4CguR;

	private readonly RampSlabGeometryAnalyzer LRHHoGQn4lr;

	private readonly RampSlabRebarCreator zRoHohQjDd2;

	private object WrZHowBh8S4;

	private object yAIHoQITxVP;

	private Window uUPHo6JHsa7;

	private RampSlabGeometryInfo KTmHor4GwlB;

	private List<XYZ> EMnHoX0RWv9 = new List<XYZ>();

	[CompilerGenerated]
	private bool sogHo0ZSHs6;

	[CompilerGenerated]
	private bool G6hHo2arhDQ;

	[CompilerGenerated]
	private ObservableCollection<string> UbfHofeKJSe = new ObservableCollection<string>();

	[CompilerGenerated]
	private ObservableCollection<string> sojHoIS029B = new ObservableCollection<string>();

	private bool PnZHoy2n6Fd = true;

	private bool hbbHoSCe8BN = true;

	private bool ojWHoW462MT = true;

	private bool axPHo8ObUUu = true;

	private bool bXqHo5kJWwa = true;

	private bool MKZHou7X9O6 = true;

	private bool hqLHo1wrGXl = true;

	[CompilerGenerated]
	private Action Mp8Ho7DlIlR;

	private int Gq7HoO0IGBo = 1;

	[CompilerGenerated]
	private BeamRelayCommand TSPHoqejTLn;

	[CompilerGenerated]
	private BeamRelayCommand CotHogJRbXB;

	[CompilerGenerated]
	private BeamRelayCommand jMqHoauQfiR;

	[CompilerGenerated]
	private BeamRelayCommand HMmHoKVjBQH;

	private static object sI9RvWwNY3lOcexm71rW;

	public RampSlabDetailingModel Model => (RampSlabDetailingModel)CacHoB4CguR;

	public RampSlabGeometryInfo GeometryInfo => KTmHor4GwlB;

	public List<XYZ> Profile3DPoints => EMnHoX0RWv9;

	public bool ShouldPickFromSection
	{
		[CompilerGenerated]
		get
		{
			return sogHo0ZSHs6;
		}
		[CompilerGenerated]
		set
		{
			sogHo0ZSHs6 = value;
		}
	}

	public bool ShouldCreateRebar
	{
		[CompilerGenerated]
		get
		{
			return G6hHo2arhDQ;
		}
		[CompilerGenerated]
		set
		{
			G6hHo2arhDQ = value;
		}
	}

	public ObservableCollection<string> BarDiameters
	{
		[CompilerGenerated]
		get
		{
			return UbfHofeKJSe;
		}
		[CompilerGenerated]
		set
		{
			UbfHofeKJSe = value;
		}
	}

	public ObservableCollection<string> HookTypes
	{
		[CompilerGenerated]
		get
		{
			return sojHoIS029B;
		}
		[CompilerGenerated]
		set
		{
			sojHoIS029B = value;
		}
	}

	public bool ShowTopRebar
	{
		get
		{
			return PnZHoy2n6Fd;
		}
		set
		{
			PnZHoy2n6Fd = value;
			OnPropertyChanged("ShowTopRebar");
			UpdateCanvas();
			Mp8Ho7DlIlR?.Invoke();
		}
	}

	public bool ShowBotRebar
	{
		get
		{
			return hbbHoSCe8BN;
		}
		set
		{
			hbbHoSCe8BN = value;
			OnPropertyChanged("ShowBotRebar");
			UpdateCanvas();
			Mp8Ho7DlIlR?.Invoke();
		}
	}

	public bool ShowTransRebar
	{
		get
		{
			return ojWHoW462MT;
		}
		set
		{
			ojWHoW462MT = value;
			OnPropertyChanged("ShowTransRebar");
			UpdateCanvas();
			Mp8Ho7DlIlR?.Invoke();
		}
	}

	public bool ShowChairs
	{
		get
		{
			return axPHo8ObUUu;
		}
		set
		{
			axPHo8ObUUu = value;
			OnPropertyChanged("ShowChairs");
			UpdateCanvas();
			Mp8Ho7DlIlR?.Invoke();
		}
	}

	public bool ShowDimensions
	{
		get
		{
			return bXqHo5kJWwa;
		}
		set
		{
			bXqHo5kJWwa = value;
			OnPropertyChanged("ShowDimensions");
			UpdateCanvas();
		}
	}

	public bool ShowConcrete3D
	{
		get
		{
			return MKZHou7X9O6;
		}
		set
		{
			MKZHou7X9O6 = value;
			OnPropertyChanged("ShowConcrete3D");
			Mp8Ho7DlIlR?.Invoke();
		}
	}

	public bool ShowWireframe3D
	{
		get
		{
			return hqLHo1wrGXl;
		}
		set
		{
			hqLHo1wrGXl = value;
			OnPropertyChanged("ShowWireframe3D");
			Mp8Ho7DlIlR?.Invoke();
		}
	}

	public int CurrentCaseMode
	{
		get
		{
			return Gq7HoO0IGBo;
		}
		set
		{
			Gq7HoO0IGBo = value;
			OnPropertyChanged("CurrentCaseMode");
			WXdH4Y20lde();
		}
	}

	public BeamRelayCommand CreateCommand
	{
		[CompilerGenerated]
		get
		{
			return TSPHoqejTLn;
		}
		[CompilerGenerated]
		set
		{
			TSPHoqejTLn = value;
		}
	}

	public BeamRelayCommand PickFromSectionViewCommand
	{
		[CompilerGenerated]
		get
		{
			return CotHogJRbXB;
		}
		[CompilerGenerated]
		set
		{
			CotHogJRbXB = value;
		}
	}

	public BeamRelayCommand SetCaseModeCommand
	{
		[CompilerGenerated]
		get
		{
			return jMqHoauQfiR;
		}
		[CompilerGenerated]
		set
		{
			jMqHoauQfiR = value;
		}
	}

	public BeamRelayCommand ResetCanvasCommand
	{
		[CompilerGenerated]
		get
		{
			return HMmHoKVjBQH;
		}
		[CompilerGenerated]
		set
		{
			HMmHoKVjBQH = value;
		}
	}

	public event Action Update3DPreviewRequested
	{
		[CompilerGenerated]
		add
		{
			Action action = Mp8Ho7DlIlR;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref Mp8Ho7DlIlR, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = Mp8Ho7DlIlR;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref Mp8Ho7DlIlR, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public RampSlabDetailingViewModel(UIDocument uidocument_1, RampSlabDetailingModel rampSlabDetailingModel_0)
	{
		PdJHovcs1vO = uidocument_1;
		GYGHobCFjVS = uidocument_1.Document;
		CacHoB4CguR = rampSlabDetailingModel_0;
		LRHHoGQn4lr = new RampSlabGeometryAnalyzer(GYGHobCFjVS);
		zRoHohQjDd2 = new RampSlabRebarCreator(GYGHobCFjVS);
		rioH4zx25qN();
		uttHoVENJSR();
		CreateCommand = new BeamRelayCommand((object object_5) =>
		{
			xK8H4t6QgTr();
		});
		PickFromSectionViewCommand = new BeamRelayCommand((object object_5) =>
		{
			gIiH4pa1sIo();
		});
		SetCaseModeCommand = new BeamRelayCommand((object object_5) =>
		{
			eshH4FMtFnK(object_5);
		});
		ResetCanvasCommand = new BeamRelayCommand((object object_5) =>
		{
			LtoH4dob2mk();
		});
		((ObservableObject)CacHoB4CguR).PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
		{
			if (e.PropertyName == "SpacerType" || e.PropertyName == "TopCover" || e.PropertyName == "BottomCover" || e.PropertyName == "AutoCalcChairHeight")
			{
				((RampSlabDetailingModel)CacHoB4CguR).E46nuYYgcmN();
			}
			UpdateCanvas();
			Mp8Ho7DlIlR?.Invoke();
		};
		if (((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab != null)
		{
			((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
			{
				if (e.PropertyName == "Thickness" || e.PropertyName == "TopMainBarDiameter" || e.PropertyName == "DistBarDiameter")
				{
					((RampSlabDetailingModel)CacHoB4CguR).E46nuYYgcmN();
				}
				UpdateCanvas();
				Mp8Ho7DlIlR?.Invoke();
			};
		}
		((RampSlabDetailingModel)CacHoB4CguR).E46nuYYgcmN();
		sTbHospMLON();
		ntgH4Aa1WbC();
	}

	private void ntgH4Aa1WbC()
	{
		if (((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab == null)
		{
			return;
		}
		ObservableCollection<RampSlabSegment> segments = ((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab.Segments;
		segments.Clear();
		if (Gq7HoO0IGBo != 1)
		{
			if (Gq7HoO0IGBo != 2)
			{
				if (Gq7HoO0IGBo == 3)
				{
					segments.Add(new RampSlabSegment
					{
						Index = 1,
						Name = "Vế bằng trên",
						Length = 2300.0,
						SlopeDegree = 0.0,
						Thickness = ((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab.Thickness,
						IsLanding = true
					});
					segments.Add(new RampSlabSegment
					{
						Index = 2,
						Name = "Đoạn dốc",
						Length = 4800.0,
						SlopeDegree = 6.8,
						Thickness = ((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab.Thickness,
						IsLanding = false
					});
					segments.Add(new RampSlabSegment
					{
						Index = 3,
						Name = "Vế bằng dưới",
						Length = 1900.0,
						SlopeDegree = 0.0,
						Thickness = ((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab.Thickness,
						IsLanding = true
					});
				}
			}
			else
			{
				segments.Add(new RampSlabSegment
				{
					Index = 1,
					Name = "Vế bằng trên",
					Length = 2500.0,
					SlopeDegree = 0.0,
					Thickness = ((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab.Thickness,
					IsLanding = true
				});
				segments.Add(new RampSlabSegment
				{
					Index = 2,
					Name = "Đoạn dốc",
					Length = 5900.0,
					SlopeDegree = 8.1,
					Thickness = ((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab.Thickness,
					IsLanding = false
				});
			}
		}
		else
		{
			segments.Add(new RampSlabSegment
			{
				Index = 1,
				Name = "Đoạn dốc",
				Length = 8400.0,
				SlopeDegree = 7.1,
				Thickness = ((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab.Thickness,
				IsLanding = false
			});
		}
	}

	private void eshH4FMtFnK(object object_5)
	{
		if (!(object_5 is int currentCaseMode))
		{
			if (int.TryParse(object_5?.ToString(), out var result))
			{
				CurrentCaseMode = result;
			}
		}
		else
		{
			CurrentCaseMode = currentCaseMode;
		}
	}

	private void WXdH4Y20lde()
	{
		ntgH4Aa1WbC();
		if (KTmHor4GwlB == null || KTmHor4GwlB.Profile3DPoints == null || KTmHor4GwlB.Profile3DPoints.Count < 2)
		{
			A4DHoHRleIm();
		}
		UpdateCanvas();
	}

	private void LtoH4dob2mk()
	{
		UpdateCanvas();
	}

	private void gIiH4pa1sIo()
	{
		ShouldPickFromSection = true;
		if (uUPHo6JHsa7 != null)
		{
			uUPHo6JHsa7.Close();
		}
	}

	private void xK8H4t6QgTr()
	{
		ShouldCreateRebar = true;
		if (uUPHo6JHsa7 != null)
		{
			uUPHo6JHsa7.Close();
		}
	}

	private void rioH4zx25qN()
	{
		List<RebarBarType> source = new FilteredElementCollector(GYGHobCFjVS).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().ToList();
		BarDiameters.Clear();
		foreach (RebarBarType item in source.OrderBy((RebarBarType t) => t.Name))
		{
			BarDiameters.Add(item.Name);
		}
		if (BarDiameters.Count <= 0)
		{
			return;
		}
		if (!BarDiameters.Contains(((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab.TopMainBarDiameter))
		{
			((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab.TopMainBarDiameter = BarDiameters.FirstOrDefault((string n) => n.Contains("14") || n.Contains("16")) ?? BarDiameters[0];
		}
		if (!BarDiameters.Contains(((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab.BotMainBarDiameter))
		{
			((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab.BotMainBarDiameter = BarDiameters.FirstOrDefault((string n) => n.Contains("14") || n.Contains("16")) ?? BarDiameters[0];
		}
		if (!BarDiameters.Contains(((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab.DistBarDiameter))
		{
			((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab.DistBarDiameter = BarDiameters.FirstOrDefault((string n) => n.Contains("10") || n.Contains("12")) ?? BarDiameters[0];
		}
		if (!BarDiameters.Contains(((RampSlabDetailingModel)CacHoB4CguR).UBarDiameter))
		{
			((RampSlabDetailingModel)CacHoB4CguR).UBarDiameter = BarDiameters.FirstOrDefault((string n) => n.Contains("10") || n.Contains("12")) ?? BarDiameters[0];
		}
	}

	private void uttHoVENJSR()
	{
		List<RebarHookType> source = new FilteredElementCollector(GYGHobCFjVS).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().ToList();
		HookTypes.Clear();
		foreach (RebarHookType item in source.OrderBy((RebarHookType t) => t.Name))
		{
			HookTypes.Add(item.Name);
		}
	}

	public void D9aHonLKhqM(Canvas canvas_0, Canvas canvas_1, Window window_1)
	{
		WrZHowBh8S4 = canvas_0;
		yAIHoQITxVP = canvas_1;
		uUPHo6JHsa7 = window_1;
		sTbHospMLON();
	}

	private void sTbHospMLON()
	{
		RampSlabInfo currentSlab = ((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab;
		if (currentSlab != null && currentSlab.SlabElement != null)
		{
			KTmHor4GwlB = LRHHoGQn4lr.CVhiY3Mv1KR(currentSlab.SlabElement);
			if (KTmHor4GwlB.Profile3DPoints == null || KTmHor4GwlB.Profile3DPoints.Count < 2)
			{
				A4DHoHRleIm();
				return;
			}
			EMnHoX0RWv9 = new List<XYZ>(KTmHor4GwlB.Profile3DPoints);
			Gq7HoO0IGBo = Math.Min(3, Math.Max(1, EMnHoX0RWv9.Count - 1));
			OnPropertyChanged("CurrentCaseMode");
		}
	}

	private void A4DHoHRleIm()
	{
		if (KTmHor4GwlB == null || KTmHor4GwlB.Profile3DPoints == null || KTmHor4GwlB.Profile3DPoints.Count < 2)
		{
			EMnHoX0RWv9.Clear();
			if (KTmHor4GwlB == null)
			{
				KTmHor4GwlB = new RampSlabGeometryInfo();
			}
			KTmHor4GwlB.LongDir = XYZ.BasisX;
			KTmHor4GwlB.TransDir = XYZ.BasisY;
			double num = 0.0032808398950131233;
			double num2 = ((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab.Length * num;
			_ = ((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab.Thickness;
			if (Gq7HoO0IGBo != 1)
			{
				if (Gq7HoO0IGBo != 2)
				{
					if (Gq7HoO0IGBo == 3)
					{
						double num3 = 2300.0 * num;
						double num4 = 4800.0 * num;
						double num5 = 1900.0 * num;
						double z = (0.0 - num4) * 0.12;
						EMnHoX0RWv9.Add(new XYZ(0.0, 0.0, 0.0));
						EMnHoX0RWv9.Add(new XYZ(num3, 0.0, 0.0));
						EMnHoX0RWv9.Add(new XYZ(num3 + num4, 0.0, z));
						EMnHoX0RWv9.Add(new XYZ(num3 + num4 + num5, 0.0, z));
					}
				}
				else
				{
					double num6 = 2500.0 * num;
					double num7 = 5900.0 * num;
					EMnHoX0RWv9.Add(new XYZ(0.0, 0.0, 0.0));
					EMnHoX0RWv9.Add(new XYZ(num6, 0.0, 0.0));
					EMnHoX0RWv9.Add(new XYZ(num6 + num7, 0.0, (0.0 - num7) * 0.143));
				}
			}
			else
			{
				EMnHoX0RWv9.Add(new XYZ(0.0, 0.0, 0.0));
				EMnHoX0RWv9.Add(new XYZ(num2, 0.0, (0.0 - num2) * 0.125));
			}
		}
		else
		{
			EMnHoX0RWv9 = new List<XYZ>(KTmHor4GwlB.Profile3DPoints);
		}
	}

	public void JdGHoUQnhd6(XYZ xyz_0, XYZ xyz_1, View view_0)
	{
		if (xyz_0 != null && xyz_1 != null)
		{
			KTmHor4GwlB.HasPickedSection = true;
			KTmHor4GwlB.PickedStartPoint = xyz_0;
			KTmHor4GwlB.PickedEndPoint = xyz_1;
			KTmHor4GwlB.ActiveSectionView = view_0;
			XYZ longDir = (xyz_1 - xyz_0).Normalize();
			KTmHor4GwlB.LongDir = longDir;
			KTmHor4GwlB.TransDir = view_0.ViewDirection.Normalize();
			EMnHoX0RWv9.Clear();
			EMnHoX0RWv9.Add(xyz_0);
			EMnHoX0RWv9.Add(xyz_1);
			((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab.Length = xyz_0.DistanceTo(xyz_1).swCnd3aqcXu();
			UpdateCanvas();
		}
	}

	public void UpdateCanvas()
	{
		y1yHoLQuaun();
		D3UHoClbcdw();
	}

	public void y1yHoLQuaun()
	{
		if (WrZHowBh8S4 != null)
		{
			((System.Windows.Controls.Panel)WrZHowBh8S4).Children.Clear();
			EDBHoi7pGyG();
		}
	}

	public void D3UHoClbcdw()
	{
		if (yAIHoQITxVP != null)
		{
			((System.Windows.Controls.Panel)yAIHoQITxVP).Children.Clear();
			YNPHomXX0Vp();
		}
	}

	private void EDBHoi7pGyG()
	{
		//IL_18ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_198d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1992: Unknown result type (might be due to invalid IL or missing references)
		//IL_199d: Unknown result type (might be due to invalid IL or missing references)
		//IL_19a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_19b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_19b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_19c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_19c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_19fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a15: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e39: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e49: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e61: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e71: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e7d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0352: Unknown result type (might be due to invalid IL or missing references)
		//IL_035e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0371: Unknown result type (might be due to invalid IL or missing references)
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2000: Unknown result type (might be due to invalid IL or missing references)
		//IL_2005: Unknown result type (might be due to invalid IL or missing references)
		//IL_2013: Unknown result type (might be due to invalid IL or missing references)
		//IL_2018: Unknown result type (might be due to invalid IL or missing references)
		//IL_2027: Unknown result type (might be due to invalid IL or missing references)
		//IL_202c: Unknown result type (might be due to invalid IL or missing references)
		//IL_203a: Unknown result type (might be due to invalid IL or missing references)
		//IL_203f: Unknown result type (might be due to invalid IL or missing references)
		//IL_204b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2085: Unknown result type (might be due to invalid IL or missing references)
		//IL_208a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2095: Unknown result type (might be due to invalid IL or missing references)
		//IL_209a: Unknown result type (might be due to invalid IL or missing references)
		//IL_20a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_20ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_20b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_20bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_20c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bde: Unknown result type (might be due to invalid IL or missing references)
		//IL_1be3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bef: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bf4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c03: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c08: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c14: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c19: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c25: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c31: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c36: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c44: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c49: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c5f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c72: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c86: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c91: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c99: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cbe: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cc3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cd1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cd6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ce5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cea: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cf8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cfd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d09: Unknown result type (might be due to invalid IL or missing references)
		//IL_1abd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ac2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ad1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ad6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b2f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b34: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b41: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b46: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b56: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b64: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b72: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b7f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bac: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bb4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bb9: Unknown result type (might be due to invalid IL or missing references)
		//IL_13b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_13b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_13c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_13c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_13d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_13d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03de: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_040c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0411: Unknown result type (might be due to invalid IL or missing references)
		//IL_041d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0422: Unknown result type (might be due to invalid IL or missing references)
		//IL_0431: Unknown result type (might be due to invalid IL or missing references)
		//IL_0436: Unknown result type (might be due to invalid IL or missing references)
		//IL_0446: Unknown result type (might be due to invalid IL or missing references)
		//IL_044b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0457: Unknown result type (might be due to invalid IL or missing references)
		//IL_045c: Unknown result type (might be due to invalid IL or missing references)
		//IL_046c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0471: Unknown result type (might be due to invalid IL or missing references)
		//IL_047b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0486: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b03: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b17: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b2b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b50: Unknown result type (might be due to invalid IL or missing references)
		//IL_20e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_20f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_210a: Unknown result type (might be due to invalid IL or missing references)
		//IL_15b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_15be: Unknown result type (might be due to invalid IL or missing references)
		//IL_15db: Unknown result type (might be due to invalid IL or missing references)
		//IL_15e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_15eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_15f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_15fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1601: Unknown result type (might be due to invalid IL or missing references)
		//IL_1610: Unknown result type (might be due to invalid IL or missing references)
		//IL_1615: Unknown result type (might be due to invalid IL or missing references)
		//IL_1620: Unknown result type (might be due to invalid IL or missing references)
		//IL_1625: Unknown result type (might be due to invalid IL or missing references)
		//IL_1632: Unknown result type (might be due to invalid IL or missing references)
		//IL_1637: Unknown result type (might be due to invalid IL or missing references)
		//IL_1641: Unknown result type (might be due to invalid IL or missing references)
		//IL_164c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1651: Unknown result type (might be due to invalid IL or missing references)
		//IL_166f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1674: Unknown result type (might be due to invalid IL or missing references)
		//IL_167e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1683: Unknown result type (might be due to invalid IL or missing references)
		//IL_1692: Unknown result type (might be due to invalid IL or missing references)
		//IL_1697: Unknown result type (might be due to invalid IL or missing references)
		//IL_16a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_16ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_16b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_16bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_16cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_16d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_16da: Unknown result type (might be due to invalid IL or missing references)
		//IL_10da: Unknown result type (might be due to invalid IL or missing references)
		//IL_10df: Unknown result type (might be due to invalid IL or missing references)
		//IL_04eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0500: Unknown result type (might be due to invalid IL or missing references)
		//IL_051c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0521: Unknown result type (might be due to invalid IL or missing references)
		//IL_052c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0531: Unknown result type (might be due to invalid IL or missing references)
		//IL_10fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1101: Unknown result type (might be due to invalid IL or missing references)
		//IL_110c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1111: Unknown result type (might be due to invalid IL or missing references)
		//IL_111d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1122: Unknown result type (might be due to invalid IL or missing references)
		//IL_13f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_13fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_1407: Unknown result type (might be due to invalid IL or missing references)
		//IL_140c: Unknown result type (might be due to invalid IL or missing references)
		//IL_141b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1420: Unknown result type (might be due to invalid IL or missing references)
		//IL_142f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1434: Unknown result type (might be due to invalid IL or missing references)
		//IL_17ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_1804: Unknown result type (might be due to invalid IL or missing references)
		//IL_1816: Unknown result type (might be due to invalid IL or missing references)
		//IL_16fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1701: Unknown result type (might be due to invalid IL or missing references)
		//IL_1713: Unknown result type (might be due to invalid IL or missing references)
		//IL_1131: Unknown result type (might be due to invalid IL or missing references)
		//IL_1136: Unknown result type (might be due to invalid IL or missing references)
		//IL_1141: Unknown result type (might be due to invalid IL or missing references)
		//IL_1146: Unknown result type (might be due to invalid IL or missing references)
		//IL_1153: Unknown result type (might be due to invalid IL or missing references)
		//IL_1158: Unknown result type (might be due to invalid IL or missing references)
		//IL_1162: Unknown result type (might be due to invalid IL or missing references)
		//IL_116d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1172: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05df: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f70: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f75: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f82: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f87: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f9d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fa2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0faf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fb4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fc7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fd9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fde: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ff5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ffa: Unknown result type (might be due to invalid IL or missing references)
		//IL_1006: Unknown result type (might be due to invalid IL or missing references)
		//IL_100c: Unknown result type (might be due to invalid IL or missing references)
		//IL_100e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1014: Unknown result type (might be due to invalid IL or missing references)
		//IL_1718: Unknown result type (might be due to invalid IL or missing references)
		//IL_172d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1190: Unknown result type (might be due to invalid IL or missing references)
		//IL_1195: Unknown result type (might be due to invalid IL or missing references)
		//IL_119f: Unknown result type (might be due to invalid IL or missing references)
		//IL_11a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_11b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_11b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ed4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ed9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ee6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eeb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ef7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0efc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f07: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_11c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_11cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_11d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_11dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_11ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_11f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_11fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06de: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_070c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0711: Unknown result type (might be due to invalid IL or missing references)
		//IL_071d: Unknown result type (might be due to invalid IL or missing references)
		//IL_073a: Unknown result type (might be due to invalid IL or missing references)
		//IL_073f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0759: Unknown result type (might be due to invalid IL or missing references)
		//IL_075e: Unknown result type (might be due to invalid IL or missing references)
		//IL_076d: Unknown result type (might be due to invalid IL or missing references)
		//IL_077f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0784: Unknown result type (might be due to invalid IL or missing references)
		//IL_079b: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_07be: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07da: Unknown result type (might be due to invalid IL or missing references)
		//IL_07df: Unknown result type (might be due to invalid IL or missing references)
		//IL_07eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0802: Unknown result type (might be due to invalid IL or missing references)
		//IL_0819: Unknown result type (might be due to invalid IL or missing references)
		//IL_081e: Unknown result type (might be due to invalid IL or missing references)
		//IL_082a: Unknown result type (might be due to invalid IL or missing references)
		//IL_083c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0841: Unknown result type (might be due to invalid IL or missing references)
		//IL_0858: Unknown result type (might be due to invalid IL or missing references)
		//IL_085d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0869: Unknown result type (might be due to invalid IL or missing references)
		//IL_087b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0880: Unknown result type (might be due to invalid IL or missing references)
		//IL_089a: Unknown result type (might be due to invalid IL or missing references)
		//IL_089f: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0975: Unknown result type (might be due to invalid IL or missing references)
		//IL_097a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0991: Unknown result type (might be due to invalid IL or missing references)
		//IL_0996: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a16: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a40: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a45: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a63: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a68: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a82: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a98: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1823: Unknown result type (might be due to invalid IL or missing references)
		//IL_1828: Unknown result type (might be due to invalid IL or missing references)
		//IL_183a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1750: Unknown result type (might be due to invalid IL or missing references)
		//IL_1755: Unknown result type (might be due to invalid IL or missing references)
		//IL_1767: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d11: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d16: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d21: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d26: Unknown result type (might be due to invalid IL or missing references)
		//IL_176c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1781: Unknown result type (might be due to invalid IL or missing references)
		//IL_1788: Unknown result type (might be due to invalid IL or missing references)
		//IL_1793: Unknown result type (might be due to invalid IL or missing references)
		//IL_179e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1301: Unknown result type (might be due to invalid IL or missing references)
		//IL_1306: Unknown result type (might be due to invalid IL or missing references)
		//IL_1318: Unknown result type (might be due to invalid IL or missing references)
		//IL_121d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1222: Unknown result type (might be due to invalid IL or missing references)
		//IL_1234: Unknown result type (might be due to invalid IL or missing references)
		//IL_1239: Unknown result type (might be due to invalid IL or missing references)
		//IL_1251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d9a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dbf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dc4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dd0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dd5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0df3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0df8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e14: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e20: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e32: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e37: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e53: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e5f: Unknown result type (might be due to invalid IL or missing references)
		//IL_17b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1846: Unknown result type (might be due to invalid IL or missing references)
		//IL_1851: Unknown result type (might be due to invalid IL or missing references)
		//IL_185c: Unknown result type (might be due to invalid IL or missing references)
		//IL_132f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1334: Unknown result type (might be due to invalid IL or missing references)
		//IL_1346: Unknown result type (might be due to invalid IL or missing references)
		//IL_1271: Unknown result type (might be due to invalid IL or missing references)
		//IL_1276: Unknown result type (might be due to invalid IL or missing references)
		//IL_1288: Unknown result type (might be due to invalid IL or missing references)
		//IL_128d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1291: Unknown result type (might be due to invalid IL or missing references)
		//IL_129c: Unknown result type (might be due to invalid IL or missing references)
		//IL_12a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_12bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1352: Unknown result type (might be due to invalid IL or missing references)
		//IL_135d: Unknown result type (might be due to invalid IL or missing references)
		if (EMnHoX0RWv9 == null || EMnHoX0RWv9.Count < 2)
		{
			return;
		}
		double num = ((((FrameworkElement)WrZHowBh8S4).ActualWidth <= 0.0) ? 880.0 : ((FrameworkElement)WrZHowBh8S4).ActualWidth);
		double num2 = ((((FrameworkElement)WrZHowBh8S4).ActualHeight <= 0.0) ? 420.0 : ((FrameworkElement)WrZHowBh8S4).ActualHeight);
		for (double num3 = 0.0; num3 < num; num3 += 40.0)
		{
			System.Windows.Shapes.Line element = new System.Windows.Shapes.Line
			{
				X1 = num3,
				Y1 = 0.0,
				X2 = num3,
				Y2 = num2,
				Stroke = new SolidColorBrush(System.Windows.Media.Color.FromRgb(24, 28, 38)),
				StrokeThickness = 0.8
			};
			((System.Windows.Controls.Panel)WrZHowBh8S4).Children.Add(element);
		}
		for (double num4 = 0.0; num4 < num2; num4 += 40.0)
		{
			System.Windows.Shapes.Line element2 = new System.Windows.Shapes.Line
			{
				X1 = 0.0,
				Y1 = num4,
				X2 = num,
				Y2 = num4,
				Stroke = new SolidColorBrush(System.Windows.Media.Color.FromRgb(24, 28, 38)),
				StrokeThickness = 0.8
			};
			((System.Windows.Controls.Panel)WrZHowBh8S4).Children.Add(element2);
		}
		double num5 = 80.0;
		double num6 = 90.0;
		double num7 = num - 160.0;
		double num8 = num2 - 180.0;
		List<(double, double)> list = new List<(double, double)>();
		double num9 = 0.0;
		list.Add((0.0, EMnHoX0RWv9[0].Z));
		for (int i = 1; i < EMnHoX0RWv9.Count; i++)
		{
			double num10 = EMnHoX0RWv9[i].X - EMnHoX0RWv9[i - 1].X;
			double num11 = EMnHoX0RWv9[i].Y - EMnHoX0RWv9[i - 1].Y;
			double num12 = Math.Sqrt(num10 * num10 + num11 * num11);
			num9 += num12;
			list.Add((num9, EMnHoX0RWv9[i].Z));
		}
		double num13 = Math.Max(1.0, num9);
		double num14 = list.Min(((double S, double Z) p) => p.Z);
		double num15 = list.Max(((double S, double Z) p) => p.Z);
		double num16 = num13;
		double num17 = Math.Max(0.2, num15 - num14);
		double val = num7 / num16;
		double val2 = num8 * 0.6 / num17;
		double num18 = Math.Min(val, val2);
		List<Point> list2 = new List<Point>();
		foreach (var item in list)
		{
			double num19 = num5 + item.Item1 * num18;
			double num20 = num6 + (num15 - item.Item2) * num18;
			list2.Add(new Point(num19, num20));
		}
		RampSlabInfo currentSlab = ((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab;
		double num21 = ((currentSlab == null || !(currentSlab.Thickness > 0.0)) ? 200.0 : ((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab.Thickness);
		double num22 = Math.Max(44.0, num21 / 200.0 * 46.0);
		double num23 = 4.5;
		double num24 = 4.5;
		List<Point> list3 = list2;
		int num25 = list3.Count - 1;
		List<Point> list4 = new List<Point>();
		List<Point> list5 = new List<Point>();
		Point val3;
		for (int num26 = 0; num26 < num25; num26++)
		{
			val3 = list3[num26 + 1];
			double x = val3.X;
			val3 = list3[num26];
			double num27 = x - val3.X;
			val3 = list3[num26 + 1];
			double y = val3.Y;
			val3 = list3[num26];
			double num28 = y - val3.Y;
			double num29 = Math.Max(0.0001, Math.Sqrt(num27 * num27 + num28 * num28));
			list4.Add(new Point(num27 / num29, num28 / num29));
			list5.Add(new Point((0.0 - num28) / num29, num27 / num29));
		}
		List<Point> list6 = new List<Point>();
		val3 = list3[0];
		double x2 = val3.X;
		val3 = list5[0];
		double num30 = x2 + val3.X * num22;
		val3 = list3[0];
		double y2 = val3.Y;
		val3 = list5[0];
		list6.Add(new Point(num30, y2 + val3.Y * num22));
		for (int num31 = 0; num31 < num25 - 1; num31++)
		{
			val3 = list3[num31];
			double x3 = val3.X;
			val3 = list5[num31];
			double num32 = x3 + val3.X * num22;
			val3 = list3[num31];
			double y3 = val3.Y;
			val3 = list5[num31];
			Point point_ = new Point(num32, y3 + val3.Y * num22);
			val3 = list3[num31 + 1];
			double x4 = val3.X;
			val3 = list5[num31 + 1];
			double num33 = x4 + val3.X * num22;
			val3 = list3[num31 + 1];
			double y4 = val3.Y;
			val3 = list5[num31 + 1];
			Point point_2 = new Point(num33, y4 + val3.Y * num22);
			list6.Add(Gg8HoetvrFV(point_, list4[num31], point_2, list4[num31 + 1]));
		}
		val3 = list3[num25];
		double x5 = val3.X;
		val3 = list5[num25 - 1];
		double num34 = x5 + val3.X * num22;
		val3 = list3[num25];
		double y5 = val3.Y;
		val3 = list5[num25 - 1];
		list6.Add(new Point(num34, y5 + val3.Y * num22));
		double num35 = 1.3;
		double num36 = 2.4;
		RampSlabInfo currentSlab2 = ((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab;
		double num37 = ((currentSlab2 != null && currentSlab2.IsTopLongInside) ? (num23 + num36 * 2.0 + num35 + 0.6) : (num23 + num35));
		List<Point> list7 = new List<Point>();
		val3 = list3[0];
		double x6 = val3.X;
		val3 = list5[0];
		double num38 = x6 + val3.X * num37;
		val3 = list3[0];
		double y6 = val3.Y;
		val3 = list5[0];
		list7.Add(new Point(num38, y6 + val3.Y * num37));
		for (int num39 = 0; num39 < num25 - 1; num39++)
		{
			val3 = list3[num39];
			double x7 = val3.X;
			val3 = list5[num39];
			double num40 = x7 + val3.X * num37;
			val3 = list3[num39];
			double y7 = val3.Y;
			val3 = list5[num39];
			Point point_3 = new Point(num40, y7 + val3.Y * num37);
			val3 = list3[num39 + 1];
			double x8 = val3.X;
			val3 = list5[num39 + 1];
			double num41 = x8 + val3.X * num37;
			val3 = list3[num39 + 1];
			double y8 = val3.Y;
			val3 = list5[num39 + 1];
			Point point_4 = new Point(num41, y8 + val3.Y * num37);
			list7.Add(Gg8HoetvrFV(point_3, list4[num39], point_4, list4[num39 + 1]));
		}
		val3 = list3[num25];
		double x9 = val3.X;
		val3 = list5[num25 - 1];
		double num42 = x9 + val3.X * num37;
		val3 = list3[num25];
		double y9 = val3.Y;
		val3 = list5[num25 - 1];
		list7.Add(new Point(num42, y9 + val3.Y * num37));
		RampSlabInfo currentSlab3 = ((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab;
		double num43 = ((currentSlab3 != null && currentSlab3.IsBotLongInside) ? (num22 - num24 - num36 * 2.0 - num35 - 0.6) : (num22 - num24 - num35));
		List<Point> list8 = new List<Point>();
		val3 = list3[0];
		double x10 = val3.X;
		val3 = list5[0];
		double num44 = x10 + val3.X * num43;
		val3 = list3[0];
		double y10 = val3.Y;
		val3 = list5[0];
		list8.Add(new Point(num44, y10 + val3.Y * num43));
		for (int num45 = 0; num45 < num25 - 1; num45++)
		{
			val3 = list3[num45];
			double x11 = val3.X;
			val3 = list5[num45];
			double num46 = x11 + val3.X * num43;
			val3 = list3[num45];
			double y11 = val3.Y;
			val3 = list5[num45];
			Point point_5 = new Point(num46, y11 + val3.Y * num43);
			val3 = list3[num45 + 1];
			double x12 = val3.X;
			val3 = list5[num45 + 1];
			double num47 = x12 + val3.X * num43;
			val3 = list3[num45 + 1];
			double y12 = val3.Y;
			val3 = list5[num45 + 1];
			Point point_6 = new Point(num47, y12 + val3.Y * num43);
			list8.Add(Gg8HoetvrFV(point_5, list4[num45], point_6, list4[num45 + 1]));
		}
		val3 = list3[num25];
		double x13 = val3.X;
		val3 = list5[num25 - 1];
		double num48 = x13 + val3.X * num43;
		val3 = list3[num25];
		double y13 = val3.Y;
		val3 = list5[num25 - 1];
		list8.Add(new Point(num48, y13 + val3.Y * num43));
		RampSlabInfo currentSlab4 = ((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab;
		double num49 = ((currentSlab4 == null || !(currentSlab4.TopBeamWidth > 0.0)) ? 300.0 : ((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab.TopBeamWidth);
		RampSlabInfo currentSlab5 = ((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab;
		double num50 = ((currentSlab5 == null || !(currentSlab5.TopBeamHeight > 0.0)) ? 600.0 : ((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab.TopBeamHeight);
		RampSlabInfo currentSlab6 = ((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab;
		double num51 = ((currentSlab6 != null && currentSlab6.BotFootingWidth > 0.0) ? ((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab.BotFootingWidth : 400.0);
		RampSlabInfo currentSlab7 = ((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab;
		double num52 = ((currentSlab7 == null || !(currentSlab7.BotFootingHeight > 0.0)) ? 500.0 : ((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab.BotFootingHeight);
		double num53 = Math.Max(42.0, num49 / 200.0 * 32.0);
		double num54 = Math.Max(80.0, num50 / 200.0 * 32.0);
		val3 = list3[0];
		double num55 = val3.X - num53;
		val3 = list3[0];
		double y14 = val3.Y;
		double num56 = Math.Max(48.0, num51 / 200.0 * 32.0);
		double num57 = Math.Max(70.0, num52 / 200.0 * 32.0);
		val3 = list3[num25];
		double x14 = val3.X;
		val3 = list3[num25];
		double y15 = val3.Y;
		Point startPoint = new Point(num55, y14);
		Point point = new Point(num55, y14 + num54);
		val3 = list3[0];
		Point point2 = new Point(val3.X, y14 + num54);
		Point point3 = new Point(x14 + num56, y15);
		Point point4 = new Point(x14 + num56, y15 + num57);
		Point point5 = new Point(x14, y15 + num57);
		val3 = list4[0];
		double num58;
		if (!(Math.Abs(val3.X) > 0.0001))
		{
			num58 = 0.0;
		}
		else
		{
			val3 = list3[0];
			double x15 = val3.X;
			val3 = list6[0];
			double num59 = x15 - val3.X;
			val3 = list4[0];
			num58 = num59 / val3.X;
		}
		double num60 = num58;
		val3 = list3[0];
		double x16 = val3.X;
		val3 = list6[0];
		double y16 = val3.Y;
		val3 = list4[0];
		Point point6 = new Point(x16, y16 + num60 * val3.Y);
		val3 = list4[num25 - 1];
		double num62;
		if (!(Math.Abs(val3.X) <= 0.0001))
		{
			val3 = list3[num25];
			double x17 = val3.X;
			val3 = list6[num25];
			double num61 = x17 - val3.X;
			val3 = list4[num25 - 1];
			num62 = num61 / val3.X;
		}
		else
		{
			num62 = 0.0;
		}
		double num63 = num62;
		val3 = list3[num25];
		double x18 = val3.X;
		val3 = list6[num25];
		double y17 = val3.Y;
		val3 = list4[num25 - 1];
		Point point7 = new Point(x18, y17 + num63 * val3.Y);
		PathFigure pathFigure = new PathFigure
		{
			StartPoint = startPoint,
			IsClosed = true,
			IsFilled = true
		};
		pathFigure.Segments.Add(new System.Windows.Media.LineSegment(list3[0], isStroked: true));
		for (int num64 = 1; num64 <= num25; num64++)
		{
			pathFigure.Segments.Add(new System.Windows.Media.LineSegment(list3[num64], isStroked: true));
		}
		pathFigure.Segments.Add(new System.Windows.Media.LineSegment(point3, isStroked: true));
		pathFigure.Segments.Add(new System.Windows.Media.LineSegment(point4, isStroked: true));
		pathFigure.Segments.Add(new System.Windows.Media.LineSegment(point5, isStroked: true));
		pathFigure.Segments.Add(new System.Windows.Media.LineSegment(point7, isStroked: true));
		for (int num65 = list6.Count - 2; num65 >= 1; num65--)
		{
			pathFigure.Segments.Add(new System.Windows.Media.LineSegment(list6[num65], isStroked: true));
		}
		pathFigure.Segments.Add(new System.Windows.Media.LineSegment(point6, isStroked: true));
		pathFigure.Segments.Add(new System.Windows.Media.LineSegment(point2, isStroked: true));
		pathFigure.Segments.Add(new System.Windows.Media.LineSegment(point, isStroked: true));
		PathGeometry pathGeometry = new PathGeometry();
		pathGeometry.Figures.Add(pathFigure);
		Path element3 = new Path
		{
			Data = pathGeometry,
			Fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(160, 30, 41, 59)),
			Stroke = new SolidColorBrush(System.Windows.Media.Color.FromRgb(100, 116, 139)),
			StrokeThickness = 1.8,
			StrokeLineJoin = PenLineJoin.Round
		};
		((System.Windows.Controls.Panel)WrZHowBh8S4).Children.Add(element3);
		TextBlock element4 = new TextBlock
		{
			Text = $"DẦM ĐỈNH\nB = {(int)num49}",
			Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(148, 163, 184)),
			FontSize = 9.5,
			FontWeight = FontWeights.Bold,
			TextAlignment = TextAlignment.Center
		};
		Canvas.SetLeft(element4, num55 + num53 / 2.0 - 30.0);
		Canvas.SetTop(element4, y14 - 28.0);
		((System.Windows.Controls.Panel)WrZHowBh8S4).Children.Add(element4);
		TextBlock element5 = new TextBlock
		{
			Text = $"SÀN MÓNG\nB = {(int)num51}",
			Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(148, 163, 184)),
			FontSize = 9.5,
			FontWeight = FontWeights.Bold,
			TextAlignment = TextAlignment.Center
		};
		Canvas.SetLeft(element5, x14 + num56 / 2.0 - 30.0);
		Canvas.SetTop(element5, y15 + num57 + 8.0);
		((System.Windows.Controls.Panel)WrZHowBh8S4).Children.Add(element5);
		RampSlabInfo currentSlab8 = ((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab;
		double num66 = ((currentSlab8 != null && currentSlab8.AutoCalcLongAnchorage) ? Math.Max(16.0, (num49 - ((RampSlabDetailingModel)CacHoB4CguR).SideCover) / 304.8 * num18) : 0.0);
		RampSlabInfo currentSlab9 = ((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab;
		double num67 = ((currentSlab9 == null || !currentSlab9.AutoCalcLongAnchorage) ? 0.0 : Math.Max(16.0, (num51 - ((RampSlabDetailingModel)CacHoB4CguR).SideCover) / 304.8 * num18));
		double num68 = Math.Max(12.0, (((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab?.TopHookLength ?? 250.0) / 304.8 * num18);
		double num69 = Math.Max(12.0, (((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab?.BotHookLength ?? 250.0) / 304.8 * num18);
		if (PnZHoy2n6Fd)
		{
			Path path = new Path
			{
				Stroke = new SolidColorBrush(System.Windows.Media.Color.FromRgb(byte.MaxValue, 110, 74)),
				StrokeThickness = 3.2,
				StrokeStartLineCap = PenLineCap.Round,
				StrokeEndLineCap = PenLineCap.Round,
				StrokeLineJoin = PenLineJoin.Round
			};
			StreamGeometry streamGeometry = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
			{
				val3 = list4[0];
				double num71;
				if (!(Math.Abs(val3.X) <= 0.0001))
				{
					val3 = list3[0];
					double x19 = val3.X;
					val3 = list7[0];
					double num70 = x19 - val3.X;
					val3 = list4[0];
					num71 = num70 / val3.X;
				}
				else
				{
					num71 = 0.0;
				}
				double num72 = num71;
				val3 = list3[0];
				double x20 = val3.X;
				val3 = list7[0];
				double y18 = val3.Y;
				val3 = list4[0];
				Point point8 = new Point(x20, y18 + num72 * val3.Y);
				val3 = list4[num25 - 1];
				double num74;
				if (!(Math.Abs(val3.X) <= 0.0001))
				{
					val3 = list3[num25];
					double x21 = val3.X;
					val3 = list7.Last();
					double num73 = x21 - val3.X;
					val3 = list4[num25 - 1];
					num74 = num73 / val3.X;
				}
				else
				{
					num74 = 0.0;
				}
				double num75 = num74;
				val3 = list3[num25];
				double x22 = val3.X;
				val3 = list7.Last();
				double y19 = val3.Y;
				val3 = list4[num25 - 1];
				Point point9 = new Point(x22, y19 + num75 * val3.Y);
				RampSlabInfo currentSlab10 = ((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab;
				Point val4;
				if (currentSlab10 != null && currentSlab10.AutoCalcLongAnchorage)
				{
					val3 = list3[0];
					val4 = new Point(val3.X - num66, point8.Y);
				}
				else
				{
					val3 = list3[0];
					val4 = new Point(val3.X + num23, point8.Y);
				}
				Point point10 = val4;
				Point startPoint2 = new Point(point10.X, point10.Y + num68);
				RampSlabInfo currentSlab11 = ((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab;
				Point val5;
				if (currentSlab11 != null && currentSlab11.AutoCalcLongAnchorage)
				{
					val3 = list3[num25];
					val5 = new Point(val3.X + num67, point9.Y);
				}
				else
				{
					val3 = list3[num25];
					val5 = new Point(val3.X - num24, point9.Y);
				}
				Point point11 = val5;
				Point point12 = new Point(point11.X, point11.Y + num68);
				streamGeometryContext.BeginFigure(startPoint2, isFilled: false, isClosed: false);
				streamGeometryContext.LineTo(point10, isStroked: true, isSmoothJoin: false);
				streamGeometryContext.LineTo(point8, isStroked: true, isSmoothJoin: false);
				for (int num76 = 1; num76 < list7.Count - 1; num76++)
				{
					streamGeometryContext.LineTo(list7[num76], isStroked: true, isSmoothJoin: false);
				}
				streamGeometryContext.LineTo(point9, isStroked: true, isSmoothJoin: false);
				streamGeometryContext.LineTo(point11, isStroked: true, isSmoothJoin: false);
				streamGeometryContext.LineTo(point12, isStroked: true, isSmoothJoin: false);
			}
			((Freezable)streamGeometry).Freeze();
			path.Data = streamGeometry;
			((System.Windows.Controls.Panel)WrZHowBh8S4).Children.Add(path);
		}
		if (hbbHoSCe8BN)
		{
			Path path2 = new Path
			{
				Stroke = new SolidColorBrush(System.Windows.Media.Color.FromRgb(56, 189, 248)),
				StrokeThickness = 3.2,
				StrokeStartLineCap = PenLineCap.Round,
				StrokeEndLineCap = PenLineCap.Round,
				StrokeLineJoin = PenLineJoin.Round
			};
			RampSlabInfo currentSlab12 = ((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab;
			double num77 = ((currentSlab12 == null || !currentSlab12.InvertBotHookDirection) ? (-1.0) : 1.0);
			StreamGeometry streamGeometry2 = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext2 = streamGeometry2.Open())
			{
				val3 = list4[0];
				double num79;
				if (!(Math.Abs(val3.X) <= 0.0001))
				{
					val3 = list3[0];
					double x23 = val3.X;
					val3 = list8[0];
					double num78 = x23 - val3.X;
					val3 = list4[0];
					num79 = num78 / val3.X;
				}
				else
				{
					num79 = 0.0;
				}
				double num80 = num79;
				val3 = list3[0];
				double x24 = val3.X;
				val3 = list8[0];
				double y20 = val3.Y;
				val3 = list4[0];
				Point point13 = new Point(x24, y20 + num80 * val3.Y);
				val3 = list4[num25 - 1];
				double num82;
				if (!(Math.Abs(val3.X) <= 0.0001))
				{
					val3 = list3[num25];
					double x25 = val3.X;
					val3 = list8.Last();
					double num81 = x25 - val3.X;
					val3 = list4[num25 - 1];
					num82 = num81 / val3.X;
				}
				else
				{
					num82 = 0.0;
				}
				double num83 = num82;
				val3 = list3[num25];
				double x26 = val3.X;
				val3 = list8.Last();
				double y21 = val3.Y;
				val3 = list4[num25 - 1];
				Point point14 = new Point(x26, y21 + num83 * val3.Y);
				RampSlabInfo currentSlab13 = ((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab;
				Point val6;
				if (currentSlab13 != null && currentSlab13.AutoCalcLongAnchorage)
				{
					val3 = list3[0];
					val6 = new Point(val3.X - num66, point13.Y);
				}
				else
				{
					val3 = list3[0];
					val6 = new Point(val3.X + num23, point13.Y);
				}
				Point point15 = val6;
				Point startPoint3 = new Point(point15.X, point15.Y + num77 * num69);
				RampSlabInfo currentSlab14 = ((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab;
				Point val7;
				if (currentSlab14 == null || !currentSlab14.AutoCalcLongAnchorage)
				{
					val3 = list3[num25];
					val7 = new Point(val3.X - num24, point14.Y);
				}
				else
				{
					val3 = list3[num25];
					val7 = new Point(val3.X + num67, point14.Y);
				}
				Point point16 = val7;
				streamGeometryContext2.BeginFigure(startPoint3, isFilled: false, isClosed: false);
				streamGeometryContext2.LineTo(point15, isStroked: true, isSmoothJoin: false);
				streamGeometryContext2.LineTo(point13, isStroked: true, isSmoothJoin: false);
				for (int num84 = 1; num84 < list8.Count - 1; num84++)
				{
					streamGeometryContext2.LineTo(list8[num84], isStroked: true, isSmoothJoin: false);
				}
				streamGeometryContext2.LineTo(point14, isStroked: true, isSmoothJoin: false);
				streamGeometryContext2.LineTo(point16, isStroked: true, isSmoothJoin: false);
			}
			((Freezable)streamGeometry2).Freeze();
			path2.Data = streamGeometry2;
			((System.Windows.Controls.Panel)WrZHowBh8S4).Children.Add(path2);
		}
		if (ojWHoW462MT)
		{
			RampSlabInfo currentSlab15 = ((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab;
			double num85 = ((currentSlab15 != null && currentSlab15.IsTopLongInside) ? (num23 + num36) : (num23 + num35 * 2.0 + num36 + 1.0));
			RampSlabInfo currentSlab16 = ((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab;
			double num86 = ((currentSlab16 == null || !currentSlab16.IsBotLongInside) ? (num22 - num24 - num35 * 2.0 - num36 - 1.0) : (num22 - num24 - num36));
			for (int num87 = 0; num87 < num25; num87++)
			{
				val3 = list3[num87 + 1];
				double x27 = val3.X;
				val3 = list3[num87];
				double num88 = Math.Pow(x27 - val3.X, 2.0);
				val3 = list3[num87 + 1];
				double y22 = val3.Y;
				val3 = list3[num87];
				double num89 = Math.Sqrt(num88 + Math.Pow(y22 - val3.Y, 2.0));
				double num90 = 52.0;
				int num91 = Math.Max(2, (int)Math.Floor((num89 - 30.0) / num90));
				double num92 = (num89 - (double)num91 * num90) / 2.0;
				for (int num93 = 0; num93 <= num91; num93++)
				{
					double num94 = num92 + (double)num93 * num90;
					val3 = list3[num87];
					double x28 = val3.X;
					val3 = list4[num87];
					double num95 = x28 + val3.X * num94;
					val3 = list3[num87];
					double y23 = val3.Y;
					val3 = list4[num87];
					Point val8 = new Point(num95, y23 + val3.Y * num94);
					double x29 = val8.X;
					val3 = list5[num87];
					double num96 = x29 + val3.X * num85;
					double y24 = val8.Y;
					val3 = list5[num87];
					Point val9 = new Point(num96, y24 + val3.Y * num85);
					double x30 = val8.X;
					val3 = list5[num87];
					double num97 = x30 + val3.X * num86;
					double y25 = val8.Y;
					val3 = list5[num87];
					Point val10 = new Point(num97, y25 + val3.Y * num86);
					GrgHoM6Qw6Z(val9.X, val9.Y, num36, System.Windows.Media.Color.FromRgb(251, 191, 36));
					GrgHoM6Qw6Z(val10.X, val10.Y, num36, System.Windows.Media.Color.FromRgb(251, 191, 36));
				}
			}
		}
		if (axPHo8ObUUu && ((RampSlabDetailingModel)CacHoB4CguR).IsCreateUBar)
		{
			for (int num98 = 0; num98 < num25; num98++)
			{
				val3 = list3[num98 + 1];
				double x31 = val3.X;
				val3 = list3[num98];
				double num99 = Math.Pow(x31 - val3.X, 2.0);
				val3 = list3[num98 + 1];
				double y26 = val3.Y;
				val3 = list3[num98];
				double num100 = Math.Sqrt(num99 + Math.Pow(y26 - val3.Y, 2.0));
				double num101 = 140.0;
				int num102 = Math.Max(1, (int)Math.Floor((num100 - 80.0) / num101));
				double num103 = (num100 - (double)num102 * num101) / 2.0;
				for (int num104 = 0; num104 <= num102; num104++)
				{
					double num105 = num103 + (double)num104 * num101;
					val3 = list3[num98];
					double x32 = val3.X;
					val3 = list4[num98];
					double num106 = x32 + val3.X * num105;
					val3 = list3[num98];
					double y27 = val3.Y;
					val3 = list4[num98];
					Point val11 = new Point(num106, y27 + val3.Y * num105);
					Path path3 = new Path
					{
						Stroke = new SolidColorBrush(System.Windows.Media.Color.FromRgb(192, 132, 252)),
						StrokeThickness = 2.0,
						StrokeLineJoin = PenLineJoin.Round
					};
					StreamGeometry streamGeometry3 = new StreamGeometry();
					using (StreamGeometryContext streamGeometryContext3 = streamGeometry3.Open())
					{
						if (((RampSlabDetailingModel)CacHoB4CguR).SpacerType == null || !((RampSlabDetailingModel)CacHoB4CguR).SpacerType.Contains("C"))
						{
							double num107 = num23 + num35 * 2.0 + num36 * 2.0 + 1.0;
							double num108 = num22 - num24 - num35 * 2.0 - num36 * 2.0 - 1.0;
							double x33 = val11.X;
							val3 = list5[num98];
							double num109 = x33 + val3.X * num107;
							double y28 = val11.Y;
							val3 = list5[num98];
							Point val12 = new Point(num109, y28 + val3.Y * num107);
							double x34 = val11.X;
							val3 = list5[num98];
							double num110 = x34 + val3.X * num108;
							double y29 = val11.Y;
							val3 = list5[num98];
							Point val13 = new Point(num110, y29 + val3.Y * num108);
							double num111 = 8.0;
							double x35 = val13.X;
							val3 = list4[num98];
							double num112 = x35 - val3.X * 20.0;
							double y30 = val13.Y;
							val3 = list4[num98];
							Point startPoint4 = new Point(num112, y30 - val3.Y * 20.0);
							double x36 = val13.X;
							val3 = list4[num98];
							double num113 = x36 - val3.X * num111;
							double y31 = val13.Y;
							val3 = list4[num98];
							Point point17 = new Point(num113, y31 - val3.Y * num111);
							double x37 = val12.X;
							val3 = list4[num98];
							double num114 = x37 - val3.X * num111;
							double y32 = val12.Y;
							val3 = list4[num98];
							Point point18 = new Point(num114, y32 - val3.Y * num111);
							double x38 = val12.X;
							val3 = list4[num98];
							double num115 = x38 + val3.X * num111;
							double y33 = val12.Y;
							val3 = list4[num98];
							Point point19 = new Point(num115, y33 + val3.Y * num111);
							double x39 = val13.X;
							val3 = list4[num98];
							double num116 = x39 + val3.X * num111;
							double y34 = val13.Y;
							val3 = list4[num98];
							Point point20 = new Point(num116, y34 + val3.Y * num111);
							double x40 = val13.X;
							val3 = list4[num98];
							double num117 = x40 + val3.X * 20.0;
							double y35 = val13.Y;
							val3 = list4[num98];
							Point point21 = new Point(num117, y35 + val3.Y * 20.0);
							streamGeometryContext3.BeginFigure(startPoint4, isFilled: false, isClosed: false);
							streamGeometryContext3.LineTo(point17, isStroked: true, isSmoothJoin: false);
							streamGeometryContext3.LineTo(point18, isStroked: true, isSmoothJoin: false);
							streamGeometryContext3.LineTo(point19, isStroked: true, isSmoothJoin: false);
							streamGeometryContext3.LineTo(point20, isStroked: true, isSmoothJoin: false);
							streamGeometryContext3.LineTo(point21, isStroked: true, isSmoothJoin: false);
						}
						else
						{
							double num118 = num23 + num35 * 2.0 + num36 * 2.0 + 1.0;
							double num119 = num22 - num24 - num35 * 2.0 - num36 * 2.0 - 1.0;
							double x41 = val11.X;
							val3 = list5[num98];
							double num120 = x41 + val3.X * num118;
							double y36 = val11.Y;
							val3 = list5[num98];
							Point point22 = new Point(num120, y36 + val3.Y * num118);
							double x42 = val11.X;
							val3 = list5[num98];
							double num121 = x42 + val3.X * num119;
							double y37 = val11.Y;
							val3 = list5[num98];
							Point point23 = new Point(num121, y37 + val3.Y * num119);
							double x43 = point22.X;
							val3 = list4[num98];
							double num122 = x43 + val3.X * 14.0;
							double y38 = point22.Y;
							val3 = list4[num98];
							Point startPoint5 = new Point(num122, y38 + val3.Y * 14.0);
							double x44 = point23.X;
							val3 = list4[num98];
							double num123 = x44 + val3.X * 14.0;
							double y39 = point23.Y;
							val3 = list4[num98];
							Point point24 = new Point(num123, y39 + val3.Y * 14.0);
							streamGeometryContext3.BeginFigure(startPoint5, isFilled: false, isClosed: false);
							streamGeometryContext3.LineTo(point22, isStroked: true, isSmoothJoin: false);
							streamGeometryContext3.LineTo(point23, isStroked: true, isSmoothJoin: false);
							streamGeometryContext3.LineTo(point24, isStroked: true, isSmoothJoin: false);
						}
					}
					((Freezable)streamGeometry3).Freeze();
					path3.Data = streamGeometry3;
					((System.Windows.Controls.Panel)WrZHowBh8S4).Children.Add(path3);
				}
			}
		}
		if (!bXqHo5kJWwa)
		{
			return;
		}
		double num124 = 52.0;
		string value;
		object obj;
		double value2;
		string string_;
		double x45;
		double x46;
		double y40;
		double y41;
		for (int num125 = 0; num125 < num25; value = (string)obj, value2 = ((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab.Segments.ElementAtOrDefault(num125)?.Length ?? 5000.0, string_ = $"{value} = {value2:F0} mm", LxSHo9NHBlR(x45, num124, x46, num124, y40, y41, string_), num125++)
		{
			val3 = list3[num125];
			x45 = val3.X;
			val3 = list3[num125];
			y40 = val3.Y;
			val3 = list3[num125 + 1];
			x46 = val3.X;
			val3 = list3[num125 + 1];
			y41 = val3.Y;
			RampSlabSegment? tLw8mhnuxxh4g2JOfnC7 = ((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab.Segments.ElementAtOrDefault(num125);
			if (tLw8mhnuxxh4g2JOfnC7 == null)
			{
				obj = null;
			}
			else
			{
				obj = tLw8mhnuxxh4g2JOfnC7.Name;
				if (obj != null)
				{
					continue;
				}
			}
			obj = $"L{num125 + 1}";
		}
		if (num25 > 1)
		{
			double num126 = num124 - 28.0;
			if (num126 < 12.0)
			{
				num126 = 12.0;
			}
			val3 = list3[0];
			double x47 = val3.X;
			double double_ = num126;
			val3 = list3[num25];
			double x48 = val3.X;
			double double_2 = num126;
			val3 = list3[0];
			double y42 = val3.Y;
			val3 = list3[num25];
			LxSHo9NHBlR(x47, double_, x48, double_2, y42, val3.Y, $"Tổng chiều dài L = {((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab.Length:F0} mm");
		}
		int num127 = ((num25 != 1) ? 1 : 0);
		val3 = list3[num127];
		double x49 = val3.X;
		val3 = list3[num127 + 1];
		double num128 = (x49 + val3.X) / 2.0;
		val3 = list3[num127];
		double y43 = val3.Y;
		val3 = list3[num127 + 1];
		Point point_7 = new Point(num128, (y43 + val3.Y) / 2.0);
		double x50 = point_7.X;
		val3 = list5[num127];
		double num129 = x50 + val3.X * num22;
		double y44 = point_7.Y;
		val3 = list5[num127];
		Point point_8 = new Point(num129, y44 + val3.Y * num22);
		bSGHoxCj3ot(point_7, point_8, list4[num127], $"H = {((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab.Thickness:F0}");
	}

	private Point Gg8HoetvrFV(Point point_0, Point point_1, Point point_2, Point point_3)
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		double num = point_1.X * (0.0 - point_3.Y) - point_1.Y * (0.0 - point_3.X);
		if (Math.Abs(num) >= 1E-06)
		{
			double num2 = point_2.X - point_0.X;
			double num3 = point_2.Y - point_0.Y;
			double num4 = (num2 * (0.0 - point_3.Y) - num3 * (0.0 - point_3.X)) / num;
			return new Point(point_0.X + num4 * point_1.X, point_0.Y + num4 * point_1.Y);
		}
		return point_2;
	}

	private void KLKHol1NjMP(double double_0, double double_1, double double_2, double double_3, System.Windows.Media.Color color_0, System.Windows.Media.Color color_1, string string_0)
	{
		System.Windows.Shapes.Rectangle element = new System.Windows.Shapes.Rectangle
		{
			Width = double_2,
			Height = double_3,
			Fill = new SolidColorBrush(color_0),
			Stroke = new SolidColorBrush(color_1),
			StrokeThickness = 1.4
		};
		Canvas.SetLeft(element, double_0);
		Canvas.SetTop(element, double_1);
		((System.Windows.Controls.Panel)WrZHowBh8S4).Children.Add(element);
		TextBlock element2 = new TextBlock
		{
			Text = string_0,
			Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(148, 163, 184)),
			FontSize = 9.5,
			FontWeight = FontWeights.Bold,
			TextAlignment = TextAlignment.Center,
			Width = double_2
		};
		Canvas.SetLeft(element2, double_0);
		Canvas.SetTop(element2, double_1 + double_3 / 2.0 - 12.0);
		((System.Windows.Controls.Panel)WrZHowBh8S4).Children.Add(element2);
	}

	private void GrgHoM6Qw6Z(double double_0, double double_1, double double_2, System.Windows.Media.Color color_0)
	{
		System.Windows.Shapes.Ellipse element = new System.Windows.Shapes.Ellipse
		{
			Width = double_2 * 2.0,
			Height = double_2 * 2.0,
			Fill = new SolidColorBrush(color_0),
			Stroke = new SolidColorBrush(System.Windows.Media.Color.FromRgb(14, 16, 21)),
			StrokeThickness = 0.8
		};
		Canvas.SetLeft(element, double_0 - double_2);
		Canvas.SetTop(element, double_1 - double_2);
		((System.Windows.Controls.Panel)WrZHowBh8S4).Children.Add(element);
	}

	private void LxSHo9NHBlR(double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, string string_0)
	{
		SolidColorBrush solidColorBrush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(148, 163, 184));
		SolidColorBrush stroke = new SolidColorBrush(System.Windows.Media.Color.FromArgb(160, 100, 116, 139));
		System.Windows.Shapes.Line element = new System.Windows.Shapes.Line
		{
			X1 = double_0,
			Y1 = double_1,
			X2 = double_2,
			Y2 = double_3,
			Stroke = solidColorBrush,
			StrokeThickness = 1.1
		};
		((System.Windows.Controls.Panel)WrZHowBh8S4).Children.Add(element);
		double num = 6.0;
		System.Windows.Shapes.Line element2 = new System.Windows.Shapes.Line
		{
			X1 = double_0,
			Y1 = double_4 - 3.0,
			X2 = double_0,
			Y2 = double_1 - num,
			Stroke = stroke,
			StrokeThickness = 0.9,
			StrokeDashArray = new DoubleCollection { 3.0, 2.0 }
		};
		((System.Windows.Controls.Panel)WrZHowBh8S4).Children.Add(element2);
		System.Windows.Shapes.Line element3 = new System.Windows.Shapes.Line
		{
			X1 = double_2,
			Y1 = double_5 - 3.0,
			X2 = double_2,
			Y2 = double_3 - num,
			Stroke = stroke,
			StrokeThickness = 0.9,
			StrokeDashArray = new DoubleCollection { 3.0, 2.0 }
		};
		((System.Windows.Controls.Panel)WrZHowBh8S4).Children.Add(element3);
		double num2 = 4.0;
		System.Windows.Shapes.Line element4 = new System.Windows.Shapes.Line
		{
			X1 = double_0 - num2,
			Y1 = double_1 + num2,
			X2 = double_0 + num2,
			Y2 = double_1 - num2,
			Stroke = solidColorBrush,
			StrokeThickness = 1.5
		};
		((System.Windows.Controls.Panel)WrZHowBh8S4).Children.Add(element4);
		System.Windows.Shapes.Line element5 = new System.Windows.Shapes.Line
		{
			X1 = double_2 - num2,
			Y1 = double_3 + num2,
			X2 = double_2 + num2,
			Y2 = double_3 - num2,
			Stroke = solidColorBrush,
			StrokeThickness = 1.5
		};
		((System.Windows.Controls.Panel)WrZHowBh8S4).Children.Add(element5);
		TextBlock textBlock = new TextBlock
		{
			Text = string_0,
			Foreground = solidColorBrush,
			FontSize = 10.0,
			FontWeight = FontWeights.SemiBold,
			TextAlignment = TextAlignment.Center,
			Width = Math.Max(120.0, Math.Abs(double_2 - double_0))
		};
		Canvas.SetLeft(textBlock, (double_0 + double_2) / 2.0 - textBlock.Width / 2.0);
		Canvas.SetTop(textBlock, (double_1 + double_3) / 2.0 - 16.0);
		((System.Windows.Controls.Panel)WrZHowBh8S4).Children.Add(textBlock);
	}

	private void bSGHoxCj3ot(Point point_0, Point point_1, Point point_2, string string_0)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		SolidColorBrush solidColorBrush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(148, 163, 184));
		SolidColorBrush stroke = new SolidColorBrush(System.Windows.Media.Color.FromArgb(160, 100, 116, 139));
		double num = 38.0;
		Point val = new Point(point_0.X + point_2.X * num, point_0.Y + point_2.Y * num);
		Point val2 = new Point(point_1.X + point_2.X * num, point_1.Y + point_2.Y * num);
		((System.Windows.Controls.Panel)WrZHowBh8S4).Children.Add(new System.Windows.Shapes.Line
		{
			X1 = point_0.X + point_2.X * 2.0,
			Y1 = point_0.Y + point_2.Y * 2.0,
			X2 = point_0.X + point_2.X * 44.0,
			Y2 = point_0.Y + point_2.Y * 44.0,
			Stroke = stroke,
			StrokeThickness = 0.9,
			StrokeDashArray = new DoubleCollection { 3.0, 2.0 }
		});
		((System.Windows.Controls.Panel)WrZHowBh8S4).Children.Add(new System.Windows.Shapes.Line
		{
			X1 = point_1.X + point_2.X * 2.0,
			Y1 = point_1.Y + point_2.Y * 2.0,
			X2 = point_1.X + point_2.X * 44.0,
			Y2 = point_1.Y + point_2.Y * 44.0,
			Stroke = stroke,
			StrokeThickness = 0.9,
			StrokeDashArray = new DoubleCollection { 3.0, 2.0 }
		});
		System.Windows.Shapes.Line element = new System.Windows.Shapes.Line
		{
			X1 = val.X,
			Y1 = val.Y,
			X2 = val2.X,
			Y2 = val2.Y,
			Stroke = solidColorBrush,
			StrokeThickness = 1.1
		};
		((System.Windows.Controls.Panel)WrZHowBh8S4).Children.Add(element);
		double num2 = 3.5;
		((System.Windows.Controls.Panel)WrZHowBh8S4).Children.Add(new System.Windows.Shapes.Line
		{
			X1 = val.X - num2,
			Y1 = val.Y - num2,
			X2 = val.X + num2,
			Y2 = val.Y + num2,
			Stroke = solidColorBrush,
			StrokeThickness = 1.4
		});
		((System.Windows.Controls.Panel)WrZHowBh8S4).Children.Add(new System.Windows.Shapes.Line
		{
			X1 = val2.X - num2,
			Y1 = val2.Y - num2,
			X2 = val2.X + num2,
			Y2 = val2.Y + num2,
			Stroke = solidColorBrush,
			StrokeThickness = 1.4
		});
		TextBlock element2 = new TextBlock
		{
			Text = string_0,
			Foreground = solidColorBrush,
			FontSize = 9.5,
			FontWeight = FontWeights.Bold
		};
		Canvas.SetLeft(element2, (val.X + val2.X) / 2.0 + point_2.X * 10.0);
		Canvas.SetTop(element2, (val.Y + val2.Y) / 2.0 + point_2.Y * 10.0 - 7.0);
		((System.Windows.Controls.Panel)WrZHowBh8S4).Children.Add(element2);
	}

	private void YNPHomXX0Vp()
	{
		//IL_04f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0507: Unknown result type (might be due to invalid IL or missing references)
		//IL_051b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a36: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a51: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b04: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b36: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b54: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d28: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d47: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d66: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d85: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dc3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c84: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c99: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb8: Unknown result type (might be due to invalid IL or missing references)
		if (yAIHoQITxVP == null)
		{
			return;
		}
		double num = ((((FrameworkElement)yAIHoQITxVP).ActualWidth <= 0.0) ? 880.0 : ((FrameworkElement)yAIHoQITxVP).ActualWidth);
		double num2 = ((((FrameworkElement)yAIHoQITxVP).ActualHeight <= 0.0) ? 420.0 : ((FrameworkElement)yAIHoQITxVP).ActualHeight);
		for (double num3 = 0.0; num3 < num; num3 += 40.0)
		{
			System.Windows.Shapes.Line element = new System.Windows.Shapes.Line
			{
				X1 = num3,
				Y1 = 0.0,
				X2 = num3,
				Y2 = num2,
				Stroke = new SolidColorBrush(System.Windows.Media.Color.FromRgb(24, 28, 38)),
				StrokeThickness = 0.8
			};
			((System.Windows.Controls.Panel)yAIHoQITxVP).Children.Add(element);
		}
		for (double num4 = 0.0; num4 < num2; num4 += 40.0)
		{
			System.Windows.Shapes.Line element2 = new System.Windows.Shapes.Line
			{
				X1 = 0.0,
				Y1 = num4,
				X2 = num,
				Y2 = num4,
				Stroke = new SolidColorBrush(System.Windows.Media.Color.FromRgb(24, 28, 38)),
				StrokeThickness = 0.8
			};
			((System.Windows.Controls.Panel)yAIHoQITxVP).Children.Add(element2);
		}
		RampSlabInfo currentSlab = ((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab;
		double num5 = ((currentSlab == null || !(currentSlab.Width > 0.0)) ? 4700.0 : ((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab.Width);
		RampSlabInfo currentSlab2 = ((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab;
		double num6 = ((currentSlab2 != null && currentSlab2.Thickness > 0.0) ? ((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab.Thickness : 200.0);
		RampSlabInfo currentSlab3 = ((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab;
		double num7 = ((currentSlab3 == null || !(currentSlab3.LeftBeamWidth > 0.0)) ? 300.0 : ((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab.LeftBeamWidth);
		RampSlabInfo currentSlab4 = ((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab;
		double num8 = ((currentSlab4 != null && currentSlab4.LeftBeamHeight > 0.0) ? ((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab.LeftBeamHeight : 300.0);
		RampSlabInfo currentSlab5 = ((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab;
		double num9 = ((currentSlab5 != null && currentSlab5.RightBeamWidth > 0.0) ? ((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab.RightBeamWidth : 300.0);
		RampSlabInfo currentSlab6 = ((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab;
		double num10 = ((currentSlab6 == null || !(currentSlab6.RightBeamHeight > 0.0)) ? 300.0 : ((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab.RightBeamHeight);
		double num11 = num7 + num5 + num9;
		double num12 = 90.0;
		double num13 = (num - 180.0) / Math.Max(1000.0, num11);
		double num14 = num5 * num13;
		double num15 = Math.Max(32.0, num6 * num13 * 2.2);
		double num16 = Math.Max(36.0, num7 * num13);
		double num17 = Math.Max(num15, num8 * num13 * 2.2);
		double num18 = Math.Max(36.0, num9 * num13);
		double num19 = Math.Max(num15, num10 * num13 * 2.2);
		double num20 = num2 / 2.0 - 15.0;
		double num21 = num20 - num15 / 2.0;
		double num22 = num20 + num15 / 2.0;
		double num23 = num12;
		double num24 = num23 + num16;
		double num25 = num24;
		double num26 = num25 + num14;
		double num27 = num26;
		double num28 = num27 + num18;
		double num29 = num21 - (num17 - num15) / 2.0;
		double num30 = num21 - (num19 - num15) / 2.0;
		RectangleGeometry geometry = new RectangleGeometry(new Rect(num23, num29, num16, num17));
		RectangleGeometry geometry2 = new RectangleGeometry(new Rect(num25, num21, num14, num15));
		RectangleGeometry geometry3 = new RectangleGeometry(new Rect(num27, num30, num18, num19));
		CombinedGeometry geometry4 = new CombinedGeometry(GeometryCombineMode.Union, geometry, geometry2);
		CombinedGeometry data = new CombinedGeometry(GeometryCombineMode.Union, geometry4, geometry3);
		Path element3 = new Path
		{
			Data = data,
			Fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(160, 30, 41, 59)),
			Stroke = new SolidColorBrush(System.Windows.Media.Color.FromRgb(100, 116, 139)),
			StrokeThickness = 1.8,
			StrokeLineJoin = PenLineJoin.Round
		};
		((System.Windows.Controls.Panel)yAIHoQITxVP).Children.Add(element3);
		TextBlock element4 = new TextBlock
		{
			Text = $"WB-1\n{(int)num7}x{(int)num8}",
			Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(148, 163, 184)),
			FontSize = 9.5,
			FontWeight = FontWeights.Bold,
			TextAlignment = TextAlignment.Center
		};
		Canvas.SetLeft(element4, num23 + num16 / 2.0 - 30.0);
		Canvas.SetTop(element4, num29 - 26.0);
		((System.Windows.Controls.Panel)yAIHoQITxVP).Children.Add(element4);
		TextBlock element5 = new TextBlock
		{
			Text = $"WB-14\n{(int)num9}x{(int)num10}",
			Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(148, 163, 184)),
			FontSize = 9.5,
			FontWeight = FontWeights.Bold,
			TextAlignment = TextAlignment.Center
		};
		Canvas.SetLeft(element5, num27 + num18 / 2.0 - 30.0);
		Canvas.SetTop(element5, num30 - 26.0);
		((System.Windows.Controls.Panel)yAIHoQITxVP).Children.Add(element5);
		double num31 = 7.0;
		double num32 = 1.4;
		double num33 = 3.5;
		RampSlabInfo currentSlab7 = ((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab;
		double num34 = ((currentSlab7 == null || !currentSlab7.IsTopLongInside) ? (num21 + num31 + num33 * 2.0 + num32 + 1.0) : (num21 + num31 + num32));
		RampSlabInfo currentSlab8 = ((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab;
		double num35 = ((currentSlab8 == null || !currentSlab8.IsTopLongInside) ? (num21 + num31 + num33) : (num21 + num31 + num32 * 2.0 + num33 + 1.0));
		RampSlabInfo currentSlab9 = ((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab;
		double num36 = ((currentSlab9 == null || !currentSlab9.IsBotLongInside) ? (num22 - num31 - num33 * 2.0 - num32 - 1.0) : (num22 - num31 - num32));
		RampSlabInfo currentSlab10 = ((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab;
		double num37 = ((currentSlab10 == null || !currentSlab10.IsBotLongInside) ? (num22 - num31 - num33) : (num22 - num31 - num32 * 2.0 - num33 - 1.0));
		RampSlabInfo currentSlab11 = ((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab;
		double num38 = ((currentSlab11 == null || !currentSlab11.AutoCalcSideAnchorage) ? 0.0 : Math.Max(16.0, (num7 - ((RampSlabDetailingModel)CacHoB4CguR).SideCover) * num13));
		RampSlabInfo currentSlab12 = ((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab;
		double num39 = ((currentSlab12 != null && currentSlab12.AutoCalcSideAnchorage) ? Math.Max(16.0, (num9 - ((RampSlabDetailingModel)CacHoB4CguR).SideCover) * num13) : 0.0);
		double num40 = Math.Max(12.0, (((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab?.SideHookTopLength ?? 200.0) * num13 * 2.0);
		double num41 = Math.Max(12.0, (((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab?.SideHookBotLength ?? 200.0) * num13 * 2.0);
		if (ojWHoW462MT)
		{
			RampSlabInfo currentSlab13 = ((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab;
			double num42 = ((currentSlab13 == null || !currentSlab13.AutoCalcSideAnchorage) ? (num25 + num31) : (num25 - num38));
			RampSlabInfo currentSlab14 = ((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab;
			double num43 = ((currentSlab14 == null || !currentSlab14.AutoCalcSideAnchorage) ? (num26 - num31) : (num26 + num39));
			Path path = new Path
			{
				Stroke = new SolidColorBrush(System.Windows.Media.Color.FromRgb(251, 191, 36)),
				StrokeThickness = 2.8,
				StrokeStartLineCap = PenLineCap.Round,
				StrokeEndLineCap = PenLineCap.Round,
				StrokeLineJoin = PenLineJoin.Round
			};
			PathGeometry pathGeometry = new PathGeometry();
			PathFigure pathFigure = new PathFigure
			{
				StartPoint = new Point(num42, num34 + num40)
			};
			pathFigure.Segments.Add(new System.Windows.Media.LineSegment(new Point(num42, num34), isStroked: true));
			pathFigure.Segments.Add(new System.Windows.Media.LineSegment(new Point(num43, num34), isStroked: true));
			pathFigure.Segments.Add(new System.Windows.Media.LineSegment(new Point(num43, num34 + num40), isStroked: true));
			pathGeometry.Figures.Add(pathFigure);
			path.Data = pathGeometry;
			((System.Windows.Controls.Panel)yAIHoQITxVP).Children.Add(path);
			Path path2 = new Path
			{
				Stroke = new SolidColorBrush(System.Windows.Media.Color.FromRgb(251, 191, 36)),
				StrokeThickness = 2.8,
				StrokeStartLineCap = PenLineCap.Round,
				StrokeEndLineCap = PenLineCap.Round,
				StrokeLineJoin = PenLineJoin.Round
			};
			PathGeometry pathGeometry2 = new PathGeometry();
			PathFigure pathFigure2 = new PathFigure
			{
				StartPoint = new Point(num42, num36 - num41)
			};
			pathFigure2.Segments.Add(new System.Windows.Media.LineSegment(new Point(num42, num36), isStroked: true));
			pathFigure2.Segments.Add(new System.Windows.Media.LineSegment(new Point(num43, num36), isStroked: true));
			pathFigure2.Segments.Add(new System.Windows.Media.LineSegment(new Point(num43, num36 - num41), isStroked: true));
			pathGeometry2.Figures.Add(pathFigure2);
			path2.Data = pathGeometry2;
			((System.Windows.Controls.Panel)yAIHoQITxVP).Children.Add(path2);
		}
		RampSlabInfo currentSlab15 = ((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab;
		double num44 = ((currentSlab15 != null && currentSlab15.TopMainBarSpacing > 0.0) ? ((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab.TopMainBarSpacing : 150.0);
		int num45 = Math.Max(4, Math.Min(18, (int)Math.Floor((num14 - 2.0 * num31) / 32.0) + 1));
		double num46 = (num14 - 2.0 * num31) / (double)Math.Max(1, num45 - 1);
		if (PnZHoy2n6Fd)
		{
			for (int i = 0; i < num45; i++)
			{
				double num47 = num25 + num31 + (double)i * num46;
				System.Windows.Shapes.Ellipse element6 = new System.Windows.Shapes.Ellipse
				{
					Width = 6.0,
					Height = 6.0,
					Fill = new SolidColorBrush(System.Windows.Media.Color.FromRgb(byte.MaxValue, 110, 74)),
					Stroke = new SolidColorBrush(System.Windows.Media.Color.FromRgb(byte.MaxValue, byte.MaxValue, byte.MaxValue)),
					StrokeThickness = 0.5
				};
				Canvas.SetLeft(element6, num47 - 3.0);
				Canvas.SetTop(element6, num35 - 3.0);
				((System.Windows.Controls.Panel)yAIHoQITxVP).Children.Add(element6);
			}
		}
		RampSlabInfo currentSlab16 = ((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab;
		double num48 = ((currentSlab16 != null && currentSlab16.BotMainBarSpacing > 0.0) ? ((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab.BotMainBarSpacing : 150.0);
		int num49 = Math.Max(4, Math.Min(18, (int)Math.Floor((num14 - 2.0 * num31) / 32.0) + 1));
		double num50 = (num14 - 2.0 * num31) / (double)Math.Max(1, num49 - 1);
		if (hbbHoSCe8BN)
		{
			for (int j = 0; j < num49; j++)
			{
				double num51 = num25 + num31 + (double)j * num50;
				System.Windows.Shapes.Ellipse element7 = new System.Windows.Shapes.Ellipse
				{
					Width = 6.0,
					Height = 6.0,
					Fill = new SolidColorBrush(System.Windows.Media.Color.FromRgb(56, 189, 248)),
					Stroke = new SolidColorBrush(System.Windows.Media.Color.FromRgb(byte.MaxValue, byte.MaxValue, byte.MaxValue)),
					StrokeThickness = 0.5
				};
				Canvas.SetLeft(element7, num51 - 3.0);
				Canvas.SetTop(element7, num37 - 3.0);
				((System.Windows.Controls.Panel)yAIHoQITxVP).Children.Add(element7);
			}
		}
		if (axPHo8ObUUu && ((RampSlabDetailingModel)CacHoB4CguR).IsCreateUBar)
		{
			int num52 = Math.Max(2, (int)Math.Floor(num14 / 90.0));
			double num53 = num14 / (double)(num52 + 1);
			for (int k = 1; k <= num52; k++)
			{
				double num54 = num25 + (double)k * num53;
				Polyline polyline = new Polyline
				{
					Stroke = new SolidColorBrush(System.Windows.Media.Color.FromRgb(192, 132, 252)),
					StrokeThickness = 2.0,
					StrokeLineJoin = PenLineJoin.Round
				};
				if (((RampSlabDetailingModel)CacHoB4CguR).SpacerType != null && ((RampSlabDetailingModel)CacHoB4CguR).SpacerType.Contains("C"))
				{
					double num55 = Math.Max(num34, num35) + 2.5;
					double num56 = Math.Min(num36, num37) - 2.5;
					polyline.Points.Add(new Point(num54 + 10.0, num55));
					polyline.Points.Add(new Point(num54, num55));
					polyline.Points.Add(new Point(num54, num56));
					polyline.Points.Add(new Point(num54 + 10.0, num56));
				}
				else
				{
					double num57 = Math.Max(num34, num35) + 2.5;
					double num58 = Math.Min(num36, num37) - 2.5;
					polyline.Points.Add(new Point(num54 - 12.0, num58));
					polyline.Points.Add(new Point(num54 - 6.0, num58));
					polyline.Points.Add(new Point(num54 - 6.0, num57));
					polyline.Points.Add(new Point(num54 + 6.0, num57));
					polyline.Points.Add(new Point(num54 + 6.0, num58));
					polyline.Points.Add(new Point(num54 + 12.0, num58));
				}
				((System.Windows.Controls.Panel)yAIHoQITxVP).Children.Add(polyline);
			}
		}
		if (bXqHo5kJWwa)
		{
			double num59 = Math.Max(num17, num19);
			double num60 = num22 + (num59 - num15) / 2.0 + 35.0;
			double num61 = num60 + 30.0;
			LPTHoNeVgXw(num23, num24, num60, num22, $"{(int)num7}");
			LPTHoNeVgXw(num25, num26, num60, num22, $"{(int)num5}");
			LPTHoNeVgXw(num27, num28, num60, num22, $"{(int)num9}");
			LPTHoNeVgXw(num23, num28, num61, num60, $"{(int)num11}");
			Ux1HocHtZ5i(num28 + 28.0, num21, num22, $"H = {(int)num6}");
			string string_ = $"{((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab.TopMainBarDiameter} a{(int)num44} (4)";
			string string_2 = $"{((RampSlabDetailingModel)CacHoB4CguR).CurrentSlab.BotMainBarDiameter} a{(int)num48} (2)";
			OVkHoT9lSAs(num25 + num14 * 0.35, num35 - 25.0, string_, new SolidColorBrush(System.Windows.Media.Color.FromRgb(byte.MaxValue, 110, 74)));
			OVkHoT9lSAs(num25 + num14 * 0.65, num37 + 25.0, string_2, new SolidColorBrush(System.Windows.Media.Color.FromRgb(56, 189, 248)));
			TextBlock element8 = new TextBlock
			{
				Text = "MC: 2-2\nTL (1 : 30)",
				Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(226, 232, 240)),
				FontSize = 12.0,
				FontWeight = FontWeights.Bold,
				TextAlignment = TextAlignment.Center
			};
			Canvas.SetLeft(element8, (num23 + num28) / 2.0 - 50.0);
			Canvas.SetTop(element8, num61 + 25.0);
			((System.Windows.Controls.Panel)yAIHoQITxVP).Children.Add(element8);
		}
	}

	private void ySxHojNotCg(double double_0, double double_1, double double_2, double double_3, System.Windows.Media.Color color_0, System.Windows.Media.Color color_1, string string_0)
	{
		if (yAIHoQITxVP != null)
		{
			System.Windows.Shapes.Rectangle element = new System.Windows.Shapes.Rectangle
			{
				Width = double_2,
				Height = double_3,
				Fill = new SolidColorBrush(color_0),
				Stroke = new SolidColorBrush(color_1),
				StrokeThickness = 1.6
			};
			Canvas.SetLeft(element, double_0);
			Canvas.SetTop(element, double_1);
			((System.Windows.Controls.Panel)yAIHoQITxVP).Children.Add(element);
			if (!string.IsNullOrEmpty(string_0))
			{
				TextBlock element2 = new TextBlock
				{
					Text = string_0,
					Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(148, 163, 184)),
					FontSize = 9.5,
					FontWeight = FontWeights.Bold,
					TextAlignment = TextAlignment.Center
				};
				Canvas.SetLeft(element2, double_0 + double_2 / 2.0 - 30.0);
				Canvas.SetTop(element2, double_1 + double_3 / 2.0 - 14.0);
				((System.Windows.Controls.Panel)yAIHoQITxVP).Children.Add(element2);
			}
		}
	}

	private void LPTHoNeVgXw(double double_0, double double_1, double double_2, double double_3, string string_0)
	{
		if (yAIHoQITxVP != null)
		{
			SolidColorBrush solidColorBrush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(148, 163, 184));
			SolidColorBrush stroke = new SolidColorBrush(System.Windows.Media.Color.FromArgb(160, 100, 116, 139));
			System.Windows.Shapes.Line element = new System.Windows.Shapes.Line
			{
				X1 = double_0,
				Y1 = double_2,
				X2 = double_1,
				Y2 = double_2,
				Stroke = solidColorBrush,
				StrokeThickness = 1.1
			};
			((System.Windows.Controls.Panel)yAIHoQITxVP).Children.Add(element);
			System.Windows.Shapes.Line element2 = new System.Windows.Shapes.Line
			{
				X1 = double_0,
				Y1 = double_3 + 3.0,
				X2 = double_0,
				Y2 = double_2 + 5.0,
				Stroke = stroke,
				StrokeThickness = 0.9,
				StrokeDashArray = new DoubleCollection { 3.0, 2.0 }
			};
			((System.Windows.Controls.Panel)yAIHoQITxVP).Children.Add(element2);
			System.Windows.Shapes.Line element3 = new System.Windows.Shapes.Line
			{
				X1 = double_1,
				Y1 = double_3 + 3.0,
				X2 = double_1,
				Y2 = double_2 + 5.0,
				Stroke = stroke,
				StrokeThickness = 0.9,
				StrokeDashArray = new DoubleCollection { 3.0, 2.0 }
			};
			((System.Windows.Controls.Panel)yAIHoQITxVP).Children.Add(element3);
			double num = 3.5;
			((System.Windows.Controls.Panel)yAIHoQITxVP).Children.Add(new System.Windows.Shapes.Line
			{
				X1 = double_0 - num,
				Y1 = double_2 + num,
				X2 = double_0 + num,
				Y2 = double_2 - num,
				Stroke = solidColorBrush,
				StrokeThickness = 1.5
			});
			((System.Windows.Controls.Panel)yAIHoQITxVP).Children.Add(new System.Windows.Shapes.Line
			{
				X1 = double_1 - num,
				Y1 = double_2 + num,
				X2 = double_1 + num,
				Y2 = double_2 - num,
				Stroke = solidColorBrush,
				StrokeThickness = 1.5
			});
			TextBlock element4 = new TextBlock
			{
				Text = string_0,
				Foreground = solidColorBrush,
				FontSize = 10.0,
				FontWeight = FontWeights.SemiBold,
				HorizontalAlignment = HorizontalAlignment.Center
			};
			Canvas.SetLeft(element4, (double_0 + double_1) / 2.0 - 20.0);
			Canvas.SetTop(element4, double_2 - 15.0);
			((System.Windows.Controls.Panel)yAIHoQITxVP).Children.Add(element4);
		}
	}

	private void Ux1HocHtZ5i(double double_0, double double_1, double double_2, string string_0)
	{
		if (yAIHoQITxVP != null)
		{
			SolidColorBrush solidColorBrush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(148, 163, 184));
			SolidColorBrush stroke = new SolidColorBrush(System.Windows.Media.Color.FromArgb(160, 100, 116, 139));
			((System.Windows.Controls.Panel)yAIHoQITxVP).Children.Add(new System.Windows.Shapes.Line
			{
				X1 = double_0 - 22.0,
				Y1 = double_1,
				X2 = double_0 + 6.0,
				Y2 = double_1,
				Stroke = stroke,
				StrokeThickness = 0.9,
				StrokeDashArray = new DoubleCollection { 3.0, 2.0 }
			});
			((System.Windows.Controls.Panel)yAIHoQITxVP).Children.Add(new System.Windows.Shapes.Line
			{
				X1 = double_0 - 22.0,
				Y1 = double_2,
				X2 = double_0 + 6.0,
				Y2 = double_2,
				Stroke = stroke,
				StrokeThickness = 0.9,
				StrokeDashArray = new DoubleCollection { 3.0, 2.0 }
			});
			System.Windows.Shapes.Line element = new System.Windows.Shapes.Line
			{
				X1 = double_0,
				Y1 = double_1,
				X2 = double_0,
				Y2 = double_2,
				Stroke = solidColorBrush,
				StrokeThickness = 1.1
			};
			((System.Windows.Controls.Panel)yAIHoQITxVP).Children.Add(element);
			double num = 3.5;
			((System.Windows.Controls.Panel)yAIHoQITxVP).Children.Add(new System.Windows.Shapes.Line
			{
				X1 = double_0 - num,
				Y1 = double_1 + num,
				X2 = double_0 + num,
				Y2 = double_1 - num,
				Stroke = solidColorBrush,
				StrokeThickness = 1.4
			});
			((System.Windows.Controls.Panel)yAIHoQITxVP).Children.Add(new System.Windows.Shapes.Line
			{
				X1 = double_0 - num,
				Y1 = double_2 + num,
				X2 = double_0 + num,
				Y2 = double_2 - num,
				Stroke = solidColorBrush,
				StrokeThickness = 1.4
			});
			TextBlock element2 = new TextBlock
			{
				Text = string_0,
				Foreground = solidColorBrush,
				FontSize = 9.5,
				FontWeight = FontWeights.Bold
			};
			Canvas.SetLeft(element2, double_0 + 8.0);
			Canvas.SetTop(element2, (double_1 + double_2) / 2.0 - 8.0);
			((System.Windows.Controls.Panel)yAIHoQITxVP).Children.Add(element2);
		}
	}

	private void OVkHoT9lSAs(double double_0, double double_1, string string_0, Brush brush_0)
	{
		if (yAIHoQITxVP != null)
		{
			TextBlock element = new TextBlock
			{
				Text = string_0,
				Foreground = brush_0,
				FontSize = 10.0,
				FontWeight = FontWeights.Bold
			};
			Canvas.SetLeft(element, double_0);
			Canvas.SetTop(element, double_1);
			((System.Windows.Controls.Panel)yAIHoQITxVP).Children.Add(element);
		}
	}

	[CompilerGenerated]
	private void ndBHo3NPgWp(object object_5)
	{
		xK8H4t6QgTr();
	}

	[CompilerGenerated]
	private void q4eHoZ4kpAk(object object_5)
	{
		gIiH4pa1sIo();
	}

	[CompilerGenerated]
	private void ACAHoPhLIoh(object object_5)
	{
		eshH4FMtFnK(object_5);
	}

	[CompilerGenerated]
	private void LBuHoR2dwjh(object object_5)
	{
		LtoH4dob2mk();
	}

	[CompilerGenerated]
	private void hZMHoJcetju(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "SpacerType" || e.PropertyName == "TopCover" || e.PropertyName == "BottomCover" || e.PropertyName == "AutoCalcChairHeight")
		{
			((RampSlabDetailingModel)CacHoB4CguR).E46nuYYgcmN();
		}
		UpdateCanvas();
		Mp8Ho7DlIlR?.Invoke();
	}

	[CompilerGenerated]
	private void LB9HoDZ8sTM(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "Thickness" || e.PropertyName == "TopMainBarDiameter" || e.PropertyName == "DistBarDiameter")
		{
			((RampSlabDetailingModel)CacHoB4CguR).E46nuYYgcmN();
		}
		UpdateCanvas();
		Mp8Ho7DlIlR?.Invoke();
	}

	internal static bool m3SPPkwNdSBtlF3xAQG0()
	{
		return sI9RvWwNY3lOcexm71rW == null;
	}
}
