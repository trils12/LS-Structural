using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.RevitExportEtabs;
using Newtonsoft.Json;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.AnalyticalCauThang;

public class AnalyticalCauThangViewModel : ObservableObject
{
	[CompilerGenerated]
	private Action bkejZ4PRdUs;

	private UIDocument KfQjZoA2g5G;

	private Document S8kjZk4DYdF;

	private readonly AnalyticalCauThangHandler YMgjZA5CIoA;

	private readonly ExternalEvent JeLjZFYNH02;

	private readonly Dispatcher JVsjZYpvp7X;

	private bool WW5jZdU13sL;

	private List<ElementId> EDEjZpFG8fh = new List<ElementId>();

	[CompilerGenerated]
	private Action mYBjZtkR3JM;

	[CompilerGenerated]
	private Action zMfjZzCcriS;

	[CompilerGenerated]
	private Action JZJjPV86A1w;

	private string fo6jPnFHI9A;

	private XYZ lkwjPsoT0P7;

	private bool O9ajPHWdRot;

	private bool hB5jPU50oO8;

	private bool IAujPLLWIDw;

	private bool HSYjPCKHN04;

	private bool I29jPiVTWeC;

	private bool LFPjPeAkdWu;

	private bool cmGjPlvZL3T;

	private bool MvljPM4b0DX;

	private bool kPAjP9ehwvM;

	private bool S5yjPxBhXHI;

	private bool CO9jPmOkpvj;

	private double N7hjPjvmchm;

	private double FD2jPNFoEE6;

	private double c8pjPc76p63;

	private double Xp1jPTFCAFB;

	private double AKbjP3heHVF;

	private double KNFjPZI1ncI;

	private double rBdjPP04W36;

	private double Mp9jPRa4vby;

	private double mP9jPJfmZgg;

	private double EQEjPDQUSCT;

	private double rH5jPb1KIDD;

	private double rZgjPv1W9xI;

	private double GlVjPBxq9mQ;

	private double tJsjPG8VEV2;

	private double Do8jPhTDtuR;

	private double bb6jPwt5pvl;

	private double lEsjPQLvJoI;

	private bool TnajP6LYIiw = true;

	private bool CLjjPrbYBEv = true;

	private bool S7djPXwR8xt;

	[CompilerGenerated]
	private readonly ObservableCollection<StairLoadPreset> PlbjP0XklSE;

	[CompilerGenerated]
	private readonly ObservableCollection<StairLoadCaseItem> rLEjP28cIor;

	private StairLoadPreset OTvjPf8MTqK;

	private double iuOjPISsTao;

	private double UUTjPyh9udP;

	private double P6YjPSNijrU;

	private bool dJUjPWg1hMF;

	private double iaAjP8AHHXV;

	private double emvjP5ZlygB;

	private StairLoadCaseItem lp2jPueQL5x;

	private StairLoadCaseItem TwojP1bmPmp;

	private bool UcUjP77Kfh7;

	[CompilerGenerated]
	private readonly ObservableCollection<StairMaterialItem> vwNjPO3EHv8;

	[CompilerGenerated]
	private readonly ObservableCollection<StairSectionItem> kPrjPqqMQ44;

	[CompilerGenerated]
	private readonly ObservableCollection<StairSectionItem> GN6jPgnYf3c;

	private StairMaterialItem P4PjPaaacO4;

	private StairSectionItem mh4jPKp0Usn;

	private StairSectionItem zO4jPEWrc3H;

	[CompilerGenerated]
	private readonly ICommand gaFjP4sXuVs;

	[CompilerGenerated]
	private readonly ICommand SOujPoUW2dI;

	[CompilerGenerated]
	private readonly ICommand zxjjPkKCQQB;

	[CompilerGenerated]
	private readonly ICommand BqUjPAkTCwN;

	[CompilerGenerated]
	private readonly ICommand wJJjPFp3Wgg;

	[CompilerGenerated]
	private readonly ICommand DQfjPYw9hWG;

	[CompilerGenerated]
	private readonly ICommand xXqjPdivsO9;

	[CompilerGenerated]
	private readonly ICommand HJ4jPp0UTJg;

	[CompilerGenerated]
	private readonly ICommand tgDjPtVBwoD;

	[CompilerGenerated]
	private readonly ICommand E02jPzAxE13;

	[CompilerGenerated]
	private readonly ICommand rcSjRV8BP3f;

	[CompilerGenerated]
	private readonly ICommand vyFjRnh8AVy;

	[CompilerGenerated]
	private readonly ICommand KsKjRs48AoO;

	[CompilerGenerated]
	private readonly ICommand AlAjRHHlwN4;

	[CompilerGenerated]
	private readonly ICommand taojRU0fxyg;

	[CompilerGenerated]
	private readonly ICommand Sc1jRLtyM7D;

	[CompilerGenerated]
	private readonly ICommand PDSjRCXcBIT;

	[CompilerGenerated]
	private readonly ICommand IoOjRiv2hhq;

	[CompilerGenerated]
	private readonly ICommand SZdjReWl41E;

	[CompilerGenerated]
	private readonly ICommand k0cjRl4EMba;

	internal static object Q5Whf96fcdFtgCpnQikU;

	public Action CloseAction
	{
		[CompilerGenerated]
		get
		{
			return mYBjZtkR3JM;
		}
		[CompilerGenerated]
		set
		{
			mYBjZtkR3JM = value;
		}
	}

	public Action HideAction
	{
		[CompilerGenerated]
		get
		{
			return zMfjZzCcriS;
		}
		[CompilerGenerated]
		set
		{
			zMfjZzCcriS = value;
		}
	}

	public Action ShowAction
	{
		[CompilerGenerated]
		get
		{
			return JZJjPV86A1w;
		}
		[CompilerGenerated]
		set
		{
			JZJjPV86A1w = value;
		}
	}

	public string StatusText
	{
		get
		{
			return fo6jPnFHI9A;
		}
		set
		{
			fo6jPnFHI9A = value;
			OnPropertyChanged("StatusText");
		}
	}

	public XYZ Markpoint
	{
		get
		{
			return lkwjPsoT0P7;
		}
		set
		{
			lkwjPsoT0P7 = value;
			ys2j3td2IIY();
			OnPropertyChanged("Markpoint");
			OnPropertyChanged("MarkpointText");
		}
	}

	public string MarkpointText
	{
		get
		{
			if (lkwjPsoT0P7 == null)
			{
				return "Chưa chọn tọa độ";
			}
			return $"X:{Math.Round(lkwjPsoT0P7.X * 304.8, 1)}, Y:{Math.Round(lkwjPsoT0P7.Y * 304.8, 1)}";
		}
	}

	public bool IsTwoFlightMode
	{
		get
		{
			return O9ajPHWdRot;
		}
		set
		{
			O9ajPHWdRot = value;
			if (value)
			{
				hB5jPU50oO8 = false;
				IAujPLLWIDw = false;
				OnPropertyChanged("IsThreeFlightMode");
				OnPropertyChanged("IsFourFlightMode");
				if (!WW5jZdU13sL)
				{
					WW5jZdU13sL = true;
					GlVjPBxq9mQ = ((tJsjPG8VEV2 <= 0.0) ? Math.Max(100.0, Math.Round((FD2jPNFoEE6 - EQEjPDQUSCT) / 2.0, 0)) : tJsjPG8VEV2);
					OnPropertyChanged("Flight2Width");
					WQxj3k8DngR();
					WW5jZdU13sL = false;
				}
			}
			ys2j3td2IIY();
			OnPropertyChanged("IsTwoFlightMode");
			OnPropertyChanged("DistanceA2Visibility");
			OnPropertyChanged("FourFlightVisibility");
			OnPropertyChanged("PickBoundaryButtonText");
			NYbj3oHP0MY();
		}
	}

	public bool IsThreeFlightMode
	{
		get
		{
			return hB5jPU50oO8;
		}
		set
		{
			hB5jPU50oO8 = value;
			if (value)
			{
				O9ajPHWdRot = false;
				IAujPLLWIDw = false;
				OnPropertyChanged("IsTwoFlightMode");
				OnPropertyChanged("IsFourFlightMode");
				if (!WW5jZdU13sL)
				{
					WW5jZdU13sL = true;
					GlVjPBxq9mQ = Math.Max(100.0, Math.Round(Xp1jPTFCAFB - rH5jPb1KIDD, 0));
					tJsjPG8VEV2 = Math.Max(100.0, Math.Round(FD2jPNFoEE6 - EQEjPDQUSCT - rZgjPv1W9xI, 0));
					OnPropertyChanged("Flight2Width");
					OnPropertyChanged("Flight3Width");
					WQxj3k8DngR();
					WW5jZdU13sL = false;
				}
			}
			ys2j3td2IIY();
			OnPropertyChanged("IsThreeFlightMode");
			OnPropertyChanged("DistanceA2Visibility");
			OnPropertyChanged("FourFlightVisibility");
			OnPropertyChanged("PickBoundaryButtonText");
			NYbj3oHP0MY();
		}
	}

	public bool IsFourFlightMode
	{
		get
		{
			return IAujPLLWIDw;
		}
		set
		{
			IAujPLLWIDw = value;
			if (value)
			{
				O9ajPHWdRot = false;
				hB5jPU50oO8 = false;
				OnPropertyChanged("IsTwoFlightMode");
				OnPropertyChanged("IsThreeFlightMode");
				if (!WW5jZdU13sL)
				{
					WW5jZdU13sL = true;
					GlVjPBxq9mQ = Math.Max(100.0, Math.Round(Xp1jPTFCAFB - rH5jPb1KIDD, 0));
					if (!(tJsjPG8VEV2 > 0.0))
					{
						tJsjPG8VEV2 = rZgjPv1W9xI;
					}
					if (!(Do8jPhTDtuR > 0.0))
					{
						Do8jPhTDtuR = rZgjPv1W9xI;
					}
					if (!(FD2jPNFoEE6 >= rZgjPv1W9xI + tJsjPG8VEV2 + 800.0))
					{
						FD2jPNFoEE6 = rZgjPv1W9xI + tJsjPG8VEV2 + 1000.0;
						OnPropertyChanged("Width");
					}
					if (!(Mp9jPRa4vby > 500.0))
					{
						Mp9jPRa4vby = Math.Max(1000.0, Math.Round(N7hjPjvmchm - Xp1jPTFCAFB, 0));
						OnPropertyChanged("Flight1Length");
					}
					if (!(mP9jPJfmZgg > 500.0))
					{
						mP9jPJfmZgg = Math.Max(1000.0, Math.Round(FD2jPNFoEE6 - tJsjPG8VEV2, 0));
						OnPropertyChanged("Flight4Length");
					}
					OnPropertyChanged("Flight2Width");
					OnPropertyChanged("Flight3Width");
					OnPropertyChanged("Flight4Width");
					WQxj3k8DngR();
					WW5jZdU13sL = false;
				}
			}
			ys2j3td2IIY();
			OnPropertyChanged("IsFourFlightMode");
			OnPropertyChanged("DistanceA2Visibility");
			OnPropertyChanged("FourFlightVisibility");
			OnPropertyChanged("PickBoundaryButtonText");
			NYbj3oHP0MY();
		}
	}

	public System.Windows.Visibility DistanceA2Visibility
	{
		get
		{
			if (hB5jPU50oO8 || IAujPLLWIDw)
			{
				return System.Windows.Visibility.Visible;
			}
			return System.Windows.Visibility.Collapsed;
		}
	}

	public System.Windows.Visibility FourFlightVisibility
	{
		get
		{
			if (IAujPLLWIDw)
			{
				return System.Windows.Visibility.Visible;
			}
			return System.Windows.Visibility.Collapsed;
		}
	}

	public string PickBoundaryButtonText
	{
		get
		{
			if (!IAujPLLWIDw)
			{
				if (O9ajPHWdRot)
				{
					return "Pick Biên Mép Thang (1➔2➔3)";
				}
				return "Pick Biên Mép Thang (1➔2➔3➔4)";
			}
			return "Pick Biên Mép Thang (1➔2➔3➔4➔5)";
		}
	}

	public bool Cas1Selected
	{
		get
		{
			return HSYjPCKHN04;
		}
		set
		{
			HSYjPCKHN04 = value;
			ys2j3td2IIY();
			OnPropertyChanged("Cas1Selected");
			NYbj3oHP0MY();
		}
	}

	public bool Cas2Selected
	{
		get
		{
			return I29jPiVTWeC;
		}
		set
		{
			I29jPiVTWeC = value;
			ys2j3td2IIY();
			OnPropertyChanged("Cas2Selected");
			NYbj3oHP0MY();
		}
	}

	public bool Cas3Selected
	{
		get
		{
			return LFPjPeAkdWu;
		}
		set
		{
			LFPjPeAkdWu = value;
			ys2j3td2IIY();
			OnPropertyChanged("Cas3Selected");
			NYbj3oHP0MY();
		}
	}

	public bool Cas4Selected
	{
		get
		{
			return cmGjPlvZL3T;
		}
		set
		{
			cmGjPlvZL3T = value;
			ys2j3td2IIY();
			OnPropertyChanged("Cas4Selected");
			NYbj3oHP0MY();
		}
	}

	public bool Cas5Selected
	{
		get
		{
			return MvljPM4b0DX;
		}
		set
		{
			MvljPM4b0DX = value;
			ys2j3td2IIY();
			OnPropertyChanged("Cas5Selected");
			NYbj3oHP0MY();
		}
	}

	public bool Cas6Selected
	{
		get
		{
			return kPAjP9ehwvM;
		}
		set
		{
			kPAjP9ehwvM = value;
			ys2j3td2IIY();
			OnPropertyChanged("Cas6Selected");
			NYbj3oHP0MY();
		}
	}

	public bool Cas7Selected
	{
		get
		{
			return S5yjPxBhXHI;
		}
		set
		{
			S5yjPxBhXHI = value;
			ys2j3td2IIY();
			OnPropertyChanged("Cas7Selected");
			NYbj3oHP0MY();
		}
	}

	public bool Cas8Selected
	{
		get
		{
			return CO9jPmOkpvj;
		}
		set
		{
			CO9jPmOkpvj = value;
			ys2j3td2IIY();
			OnPropertyChanged("Cas8Selected");
			NYbj3oHP0MY();
		}
	}

	public double Length
	{
		get
		{
			return N7hjPjvmchm;
		}
		set
		{
			N7hjPjvmchm = value;
			ys2j3td2IIY();
			OnPropertyChanged("Length");
			NYbj3oHP0MY();
		}
	}

	public double Width
	{
		get
		{
			return FD2jPNFoEE6;
		}
		set
		{
			FD2jPNFoEE6 = value;
			if (!WW5jZdU13sL && !IAujPLLWIDw)
			{
				WW5jZdU13sL = true;
				double glVjPBxq9mQ = (rZgjPv1W9xI = Math.Max(100.0, Math.Round((FD2jPNFoEE6 - EQEjPDQUSCT) / 2.0, 0)));
				if (!O9ajPHWdRot)
				{
					tJsjPG8VEV2 = glVjPBxq9mQ;
				}
				else
				{
					GlVjPBxq9mQ = glVjPBxq9mQ;
				}
				OnPropertyChanged("Flight1Width");
				OnPropertyChanged("Flight2Width");
				OnPropertyChanged("Flight3Width");
				WW5jZdU13sL = false;
			}
			ys2j3td2IIY();
			OnPropertyChanged("Width");
			NYbj3oHP0MY();
		}
	}

	public double Height
	{
		get
		{
			return c8pjPc76p63;
		}
		set
		{
			c8pjPc76p63 = value;
			if (!WW5jZdU13sL)
			{
				WQxj3k8DngR();
			}
			ys2j3td2IIY();
			OnPropertyChanged("Height");
			NYbj3oHP0MY();
		}
	}

	public double LandingWidth
	{
		get
		{
			return Xp1jPTFCAFB;
		}
		set
		{
			Xp1jPTFCAFB = value;
			if (!WW5jZdU13sL && (hB5jPU50oO8 || IAujPLLWIDw))
			{
				WW5jZdU13sL = true;
				GlVjPBxq9mQ = Math.Max(100.0, Math.Round(Xp1jPTFCAFB - rH5jPb1KIDD, 0));
				OnPropertyChanged("Flight2Width");
				WW5jZdU13sL = false;
			}
			ys2j3td2IIY();
			OnPropertyChanged("LandingWidth");
			NYbj3oHP0MY();
		}
	}

	public double Landing1Height
	{
		get
		{
			return AKbjP3heHVF;
		}
		set
		{
			AKbjP3heHVF = value;
			ys2j3td2IIY();
			OnPropertyChanged("Landing1Height");
			NYbj3oHP0MY();
		}
	}

	public double Landing2Height
	{
		get
		{
			return KNFjPZI1ncI;
		}
		set
		{
			KNFjPZI1ncI = value;
			ys2j3td2IIY();
			OnPropertyChanged("Landing2Height");
			NYbj3oHP0MY();
		}
	}

	public double Landing3Height
	{
		get
		{
			return rBdjPP04W36;
		}
		set
		{
			rBdjPP04W36 = value;
			ys2j3td2IIY();
			OnPropertyChanged("Landing3Height");
			NYbj3oHP0MY();
		}
	}

	public double Flight1Length
	{
		get
		{
			return Mp9jPRa4vby;
		}
		set
		{
			Mp9jPRa4vby = value;
			ys2j3td2IIY();
			OnPropertyChanged("Flight1Length");
			NYbj3oHP0MY();
		}
	}

	public double Flight4Length
	{
		get
		{
			return mP9jPJfmZgg;
		}
		set
		{
			mP9jPJfmZgg = value;
			ys2j3td2IIY();
			OnPropertyChanged("Flight4Length");
			NYbj3oHP0MY();
		}
	}

	public double DistanceA1
	{
		get
		{
			return EQEjPDQUSCT;
		}
		set
		{
			EQEjPDQUSCT = value;
			if (!WW5jZdU13sL && !IAujPLLWIDw)
			{
				WW5jZdU13sL = true;
				double glVjPBxq9mQ = (rZgjPv1W9xI = Math.Max(100.0, Math.Round((FD2jPNFoEE6 - EQEjPDQUSCT) / 2.0, 0)));
				if (!O9ajPHWdRot)
				{
					tJsjPG8VEV2 = glVjPBxq9mQ;
				}
				else
				{
					GlVjPBxq9mQ = glVjPBxq9mQ;
				}
				OnPropertyChanged("Flight1Width");
				OnPropertyChanged("Flight2Width");
				OnPropertyChanged("Flight3Width");
				WW5jZdU13sL = false;
			}
			ys2j3td2IIY();
			OnPropertyChanged("DistanceA1");
			NYbj3oHP0MY();
		}
	}

	public double DistanceA2
	{
		get
		{
			return rH5jPb1KIDD;
		}
		set
		{
			rH5jPb1KIDD = value;
			if (!WW5jZdU13sL && (hB5jPU50oO8 || IAujPLLWIDw))
			{
				WW5jZdU13sL = true;
				GlVjPBxq9mQ = Math.Max(100.0, Math.Round(Xp1jPTFCAFB - rH5jPb1KIDD, 0));
				OnPropertyChanged("Flight2Width");
				WW5jZdU13sL = false;
			}
			ys2j3td2IIY();
			OnPropertyChanged("DistanceA2");
			NYbj3oHP0MY();
		}
	}

	public double Flight1Width
	{
		get
		{
			return rZgjPv1W9xI;
		}
		set
		{
			rZgjPv1W9xI = value;
			if (!WW5jZdU13sL && !IAujPLLWIDw)
			{
				WW5jZdU13sL = true;
				double num = (O9ajPHWdRot ? GlVjPBxq9mQ : tJsjPG8VEV2);
				EQEjPDQUSCT = Math.Max(0.0, Math.Round(FD2jPNFoEE6 - rZgjPv1W9xI - num, 0));
				OnPropertyChanged("DistanceA1");
				WW5jZdU13sL = false;
			}
			ys2j3td2IIY();
			OnPropertyChanged("Flight1Width");
			NYbj3oHP0MY();
		}
	}

	public double Flight2Width
	{
		get
		{
			return GlVjPBxq9mQ;
		}
		set
		{
			GlVjPBxq9mQ = value;
			if (!WW5jZdU13sL)
			{
				WW5jZdU13sL = true;
				if (O9ajPHWdRot)
				{
					EQEjPDQUSCT = Math.Max(0.0, Math.Round(FD2jPNFoEE6 - rZgjPv1W9xI - GlVjPBxq9mQ, 0));
					OnPropertyChanged("DistanceA1");
				}
				else
				{
					rH5jPb1KIDD = Math.Round(Xp1jPTFCAFB - GlVjPBxq9mQ, 0);
					OnPropertyChanged("DistanceA2");
				}
				WW5jZdU13sL = false;
			}
			ys2j3td2IIY();
			OnPropertyChanged("Flight2Width");
			NYbj3oHP0MY();
		}
	}

	public double Flight3Width
	{
		get
		{
			return tJsjPG8VEV2;
		}
		set
		{
			tJsjPG8VEV2 = value;
			if (!WW5jZdU13sL && !IAujPLLWIDw)
			{
				WW5jZdU13sL = true;
				EQEjPDQUSCT = Math.Max(0.0, Math.Round(FD2jPNFoEE6 - rZgjPv1W9xI - tJsjPG8VEV2, 0));
				OnPropertyChanged("DistanceA1");
				WW5jZdU13sL = false;
			}
			ys2j3td2IIY();
			OnPropertyChanged("Flight3Width");
			NYbj3oHP0MY();
		}
	}

	public double Flight4Width
	{
		get
		{
			return Do8jPhTDtuR;
		}
		set
		{
			Do8jPhTDtuR = value;
			ys2j3td2IIY();
			OnPropertyChanged("Flight4Width");
			NYbj3oHP0MY();
		}
	}

	public double SlabThickness
	{
		get
		{
			return bb6jPwt5pvl;
		}
		set
		{
			bb6jPwt5pvl = value;
			ys2j3td2IIY();
			OnPropertyChanged("SlabThickness");
			NYbj3oHP0MY();
		}
	}

	public double LandingThickness
	{
		get
		{
			return lEsjPQLvJoI;
		}
		set
		{
			lEsjPQLvJoI = value;
			ys2j3td2IIY();
			OnPropertyChanged("LandingThickness");
			NYbj3oHP0MY();
		}
	}

	public bool IsDrawColumns
	{
		get
		{
			return TnajP6LYIiw;
		}
		set
		{
			TnajP6LYIiw = value;
			ys2j3td2IIY();
			OnPropertyChanged("IsDrawColumns");
			NYbj3oHP0MY();
		}
	}

	public bool IsDrawBeams
	{
		get
		{
			return CLjjPrbYBEv;
		}
		set
		{
			CLjjPrbYBEv = value;
			ys2j3td2IIY();
			OnPropertyChanged("IsDrawBeams");
			NYbj3oHP0MY();
		}
	}

	public bool IsDrawFlightBeams
	{
		get
		{
			return S7djPXwR8xt;
		}
		set
		{
			S7djPXwR8xt = value;
			ys2j3td2IIY();
			OnPropertyChanged("IsDrawFlightBeams");
			NYbj3oHP0MY();
		}
	}

	public ObservableCollection<StairLoadPreset> LoadPresets
	{
		[CompilerGenerated]
		get
		{
			return PlbjP0XklSE;
		}
	}

	public ObservableCollection<StairLoadCaseItem> LoadCases
	{
		[CompilerGenerated]
		get
		{
			return rLEjP28cIor;
		}
	}

	public StairLoadPreset SelectedLoadPreset
	{
		get
		{
			return OTvjPf8MTqK;
		}
		set
		{
			OTvjPf8MTqK = value;
			OnPropertyChanged("SelectedLoadPreset");
			if (value != null)
			{
				DeadLoadFlight = value.DeadLoadFlight;
				DeadLoadLanding = value.DeadLoadLanding;
				LiveLoad = value.LiveLoad;
			}
		}
	}

	public double DeadLoadFlight
	{
		get
		{
			return iuOjPISsTao;
		}
		set
		{
			iuOjPISsTao = value;
			ys2j3td2IIY();
			OnPropertyChanged("DeadLoadFlight");
			OnPropertyChanged("LoadSummaryText");
			NYbj3oHP0MY();
		}
	}

	public double DeadLoadLanding
	{
		get
		{
			return UUTjPyh9udP;
		}
		set
		{
			UUTjPyh9udP = value;
			ys2j3td2IIY();
			OnPropertyChanged("DeadLoadLanding");
			OnPropertyChanged("LoadSummaryText");
			NYbj3oHP0MY();
		}
	}

	public double LiveLoad
	{
		get
		{
			return P6YjPSNijrU;
		}
		set
		{
			P6YjPSNijrU = value;
			ys2j3td2IIY();
			OnPropertyChanged("LiveLoad");
			OnPropertyChanged("LoadSummaryText");
			NYbj3oHP0MY();
		}
	}

	public bool UseFactoredLoad
	{
		get
		{
			return dJUjPWg1hMF;
		}
		set
		{
			dJUjPWg1hMF = value;
			ys2j3td2IIY();
			OnPropertyChanged("UseFactoredLoad");
			OnPropertyChanged("LoadSummaryText");
			NYbj3oHP0MY();
		}
	}

	public double DeadLoadFactor
	{
		get
		{
			return iaAjP8AHHXV;
		}
		set
		{
			iaAjP8AHHXV = value;
			ys2j3td2IIY();
			OnPropertyChanged("DeadLoadFactor");
			OnPropertyChanged("LoadSummaryText");
			NYbj3oHP0MY();
		}
	}

	public double LiveLoadFactor
	{
		get
		{
			return emvjP5ZlygB;
		}
		set
		{
			emvjP5ZlygB = value;
			ys2j3td2IIY();
			OnPropertyChanged("LiveLoadFactor");
			OnPropertyChanged("LoadSummaryText");
			NYbj3oHP0MY();
		}
	}

	public StairLoadCaseItem SelectedDeadLoadCase
	{
		get
		{
			return lp2jPueQL5x;
		}
		set
		{
			lp2jPueQL5x = value;
			ys2j3td2IIY();
			OnPropertyChanged("SelectedDeadLoadCase");
		}
	}

	public StairLoadCaseItem SelectedLiveLoadCase
	{
		get
		{
			return TwojP1bmPmp;
		}
		set
		{
			TwojP1bmPmp = value;
			ys2j3td2IIY();
			OnPropertyChanged("SelectedLiveLoadCase");
		}
	}

	public bool IsExportAppendMode
	{
		get
		{
			return UcUjP77Kfh7;
		}
		set
		{
			UcUjP77Kfh7 = value;
			OnPropertyChanged("IsExportAppendMode");
		}
	}

	public double EffectiveDeadLoadFlight => Math.Round(iuOjPISsTao * (dJUjPWg1hMF ? iaAjP8AHHXV : 1.0), 2);

	public double EffectiveDeadLoadLanding => Math.Round(UUTjPyh9udP * (dJUjPWg1hMF ? iaAjP8AHHXV : 1.0), 2);

	public double EffectiveLiveLoad => Math.Round(P6YjPSNijrU * ((!dJUjPWg1hMF) ? 1.0 : emvjP5ZlygB), 2);

	public string LoadSummaryText => $"Vế: DL={EffectiveDeadLoadFlight:F2}, LL={EffectiveLiveLoad:F2} kN/m² | Chiếu nghỉ: DL={EffectiveDeadLoadLanding:F2}, LL={EffectiveLiveLoad:F2} kN/m²";

	public ObservableCollection<StairMaterialItem> Materials
	{
		[CompilerGenerated]
		get
		{
			return vwNjPO3EHv8;
		}
	}

	public ObservableCollection<StairSectionItem> BeamSections
	{
		[CompilerGenerated]
		get
		{
			return kPrjPqqMQ44;
		}
	}

	public ObservableCollection<StairSectionItem> ColumnSections
	{
		[CompilerGenerated]
		get
		{
			return GN6jPgnYf3c;
		}
	}

	public StairMaterialItem SelectedMaterial
	{
		get
		{
			return P4PjPaaacO4;
		}
		set
		{
			P4PjPaaacO4 = value;
			ys2j3td2IIY();
			OnPropertyChanged("SelectedMaterial");
		}
	}

	public StairSectionItem SelectedBeamSection
	{
		get
		{
			return mh4jPKp0Usn;
		}
		set
		{
			mh4jPKp0Usn = value;
			ys2j3td2IIY();
			OnPropertyChanged("SelectedBeamSection");
		}
	}

	public StairSectionItem SelectedColumnSection
	{
		get
		{
			return zO4jPEWrc3H;
		}
		set
		{
			zO4jPEWrc3H = value;
			ys2j3td2IIY();
			OnPropertyChanged("SelectedColumnSection");
		}
	}

	public ICommand ApplyCommand
	{
		[CompilerGenerated]
		get
		{
			return gaFjP4sXuVs;
		}
	}

	public ICommand ExportEtabsCommand
	{
		[CompilerGenerated]
		get
		{
			return SOujPoUW2dI;
		}
	}

	public ICommand ExportRobotCommand
	{
		[CompilerGenerated]
		get
		{
			return zxjjPkKCQQB;
		}
	}

	public ICommand PickMarkpointCommand
	{
		[CompilerGenerated]
		get
		{
			return BqUjPAkTCwN;
		}
	}

	public ICommand PickBoundaryCommand
	{
		[CompilerGenerated]
		get
		{
			return wJJjPFp3Wgg;
		}
	}

	public ICommand PickLengthCommand
	{
		[CompilerGenerated]
		get
		{
			return DQfjPYw9hWG;
		}
	}

	public ICommand PickWidthCommand
	{
		[CompilerGenerated]
		get
		{
			return xXqjPdivsO9;
		}
	}

	public ICommand PickHeightCommand
	{
		[CompilerGenerated]
		get
		{
			return HJ4jPp0UTJg;
		}
	}

	public ICommand PickLandingWidthCommand
	{
		[CompilerGenerated]
		get
		{
			return tgDjPtVBwoD;
		}
	}

	public ICommand PickLanding1HeightCommand
	{
		[CompilerGenerated]
		get
		{
			return E02jPzAxE13;
		}
	}

	public ICommand PickLanding2HeightCommand
	{
		[CompilerGenerated]
		get
		{
			return rcSjRV8BP3f;
		}
	}

	public ICommand PickLanding3HeightCommand
	{
		[CompilerGenerated]
		get
		{
			return vyFjRnh8AVy;
		}
	}

	public ICommand PickFlight1LengthCommand
	{
		[CompilerGenerated]
		get
		{
			return KsKjRs48AoO;
		}
	}

	public ICommand PickFlight4LengthCommand
	{
		[CompilerGenerated]
		get
		{
			return AlAjRHHlwN4;
		}
	}

	public ICommand PickA1Command
	{
		[CompilerGenerated]
		get
		{
			return taojRU0fxyg;
		}
	}

	public ICommand PickA2Command
	{
		[CompilerGenerated]
		get
		{
			return Sc1jRLtyM7D;
		}
	}

	public ICommand PickFlight1WidthCommand
	{
		[CompilerGenerated]
		get
		{
			return PDSjRCXcBIT;
		}
	}

	public ICommand PickFlight2WidthCommand
	{
		[CompilerGenerated]
		get
		{
			return IoOjRiv2hhq;
		}
	}

	public ICommand PickFlight3WidthCommand
	{
		[CompilerGenerated]
		get
		{
			return SZdjReWl41E;
		}
	}

	public ICommand PickFlight4WidthCommand
	{
		[CompilerGenerated]
		get
		{
			return k0cjRl4EMba;
		}
	}

	public event Action OnPreviewUpdated
	{
		[CompilerGenerated]
		add
		{
			Action action = bkejZ4PRdUs;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref bkejZ4PRdUs, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = bkejZ4PRdUs;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref bkejZ4PRdUs, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public void NYbj3oHP0MY()
	{
		bkejZ4PRdUs?.Invoke();
	}

	public AnalyticalCauThangViewModel(UIDocument uidocument_1)
	{
		KfQjZoA2g5G = uidocument_1 ?? throw new System.ArgumentNullException("uiDoc");
		S8kjZk4DYdF = uidocument_1.Document;
		YMgjZA5CIoA = new AnalyticalCauThangHandler();
		JeLjZFYNH02 = ExternalEvent.Create(YMgjZA5CIoA);
		JVsjZYpvp7X = Dispatcher.CurrentDispatcher;
		fo6jPnFHI9A = "Sẵn sàng";
		hB5jPU50oO8 = true;
		O9ajPHWdRot = false;
		IAujPLLWIDw = false;
		Cas1Selected = true;
		N7hjPjvmchm = 3200.0;
		FD2jPNFoEE6 = 2400.0;
		c8pjPc76p63 = 3600.0;
		Xp1jPTFCAFB = 1000.0;
		AKbjP3heHVF = 1200.0;
		KNFjPZI1ncI = 2400.0;
		rBdjPP04W36 = 2700.0;
		Mp9jPRa4vby = 1800.0;
		mP9jPJfmZgg = 1500.0;
		EQEjPDQUSCT = 200.0;
		rH5jPb1KIDD = 100.0;
		rZgjPv1W9xI = 1100.0;
		GlVjPBxq9mQ = 900.0;
		tJsjPG8VEV2 = 1100.0;
		Do8jPhTDtuR = 1100.0;
		bb6jPwt5pvl = 120.0;
		lEsjPQLvJoI = 120.0;
		iuOjPISsTao = 2.2;
		UUTjPyh9udP = 1.5;
		P6YjPSNijrU = 3.0;
		dJUjPWg1hMF = false;
		iaAjP8AHHXV = 1.15;
		emvjP5ZlygB = 1.3;
		UcUjP77Kfh7 = true;
		gaFjP4sXuVs = new RelayCommand(ExecuteApply, td4jZUNM6Yg);
		SOujPoUW2dI = new RelayCommand(ExecuteExportEtabs);
		zxjjPkKCQQB = new RelayCommand(ExecuteExportRobot);
		BqUjPAkTCwN = new RelayCommand(W2hjZHhybi8);
		wJJjPFp3Wgg = new RelayCommand(jxZjZsulm6w);
		DQfjPYw9hWG = new RelayCommand((object object_2) =>
		{
			aN4j3djZNaU("Chọn 2 điểm đo Chiều dài (L)", (double double_22) =>
			{
				Length = double_22;
			});
		});
		xXqjPdivsO9 = new RelayCommand((object object_2) =>
		{
			aN4j3djZNaU("Chọn 2 điểm đo Chiều rộng (W)", (double double_22) =>
			{
				Width = double_22;
			});
		});
		HJ4jPp0UTJg = new RelayCommand((object object_2) =>
		{
			aN4j3djZNaU("Chọn 2 điểm đo Chiều cao (H)", (double double_22) =>
			{
				Height = double_22;
			});
		});
		tgDjPtVBwoD = new RelayCommand((object object_2) =>
		{
			aN4j3djZNaU("Chọn 2 điểm đo Bề rộng chiếu nghỉ", (double double_22) =>
			{
				LandingWidth = double_22;
			});
		});
		E02jPzAxE13 = new RelayCommand((object object_2) =>
		{
			VCrj3pe9ZRl("Chọn 2 điểm đo Cao độ Chiếu nghỉ 1", (double double_22) =>
			{
				Landing1Height = double_22;
			});
		});
		rcSjRV8BP3f = new RelayCommand((object object_2) =>
		{
			VCrj3pe9ZRl("Chọn 2 điểm đo Cao độ Chiếu nghỉ 2", (double double_22) =>
			{
				Landing2Height = double_22;
			});
		});
		vyFjRnh8AVy = new RelayCommand((object object_2) =>
		{
			VCrj3pe9ZRl("Chọn 2 điểm đo Cao độ Chiếu nghỉ 3", (double double_22) =>
			{
				Landing3Height = double_22;
			});
		});
		KsKjRs48AoO = new RelayCommand((object object_2) =>
		{
			aN4j3djZNaU("Chọn 2 điểm đo Chiều dài vế 1 (Lv1)", (double double_22) =>
			{
				Flight1Length = double_22;
			});
		});
		AlAjRHHlwN4 = new RelayCommand((object object_2) =>
		{
			aN4j3djZNaU("Chọn 2 điểm đo Chiều dài vế 4 (Lv4)", (double double_22) =>
			{
				Flight4Length = double_22;
			});
		});
		taojRU0fxyg = new RelayCommand((object object_2) =>
		{
			aN4j3djZNaU("Chọn 2 điểm đo Khoảng cách a1", (double double_22) =>
			{
				DistanceA1 = double_22;
			});
		});
		Sc1jRLtyM7D = new RelayCommand((object object_2) =>
		{
			aN4j3djZNaU("Chọn 2 điểm đo Khoảng cách a2", (double double_22) =>
			{
				DistanceA2 = double_22;
			});
		});
		PDSjRCXcBIT = new RelayCommand((object object_2) =>
		{
			aN4j3djZNaU("Chọn 2 điểm đo Bề rộng vế 1 (bw1)", (double double_22) =>
			{
				Flight1Width = double_22;
			});
		});
		IoOjRiv2hhq = new RelayCommand((object object_2) =>
		{
			aN4j3djZNaU("Chọn 2 điểm đo Bề rộng vế 2 (bw2)", (double double_22) =>
			{
				Flight2Width = double_22;
			});
		});
		SZdjReWl41E = new RelayCommand((object object_2) =>
		{
			aN4j3djZNaU("Chọn 2 điểm đo Bề rộng vế 3 (bw3)", (double double_22) =>
			{
				Flight3Width = double_22;
			});
		});
		k0cjRl4EMba = new RelayCommand((object object_2) =>
		{
			aN4j3djZNaU("Chọn 2 điểm đo Bề rộng vế 4 (bw4)", (double double_22) =>
			{
				Flight4Width = double_22;
			});
		});
		vwNjPO3EHv8 = new ObservableCollection<StairMaterialItem>();
		kPrjPqqMQ44 = new ObservableCollection<StairSectionItem>();
		GN6jPgnYf3c = new ObservableCollection<StairSectionItem>();
		rLEjP28cIor = new ObservableCollection<StairLoadCaseItem>();
		PlbjP0XklSE = new ObservableCollection<StairLoadPreset>();
		wNHjZipB6Gk();
		eqyjZlyrIRT();
		Qp6jZMNHLER();
		z91jZelidQn();
		pBojZmx1rRa();
		WQxj3k8DngR();
	}

	private void WQxj3k8DngR()
	{
		double num = ((c8pjPc76p63 <= 0.0) ? 3600.0 : c8pjPc76p63);
		if (O9ajPHWdRot)
		{
			AKbjP3heHVF = Math.Round(num / 2.0, 0);
		}
		else if (IAujPLLWIDw)
		{
			AKbjP3heHVF = Math.Round(num / 4.0, 0);
			KNFjPZI1ncI = Math.Round(num * 2.0 / 4.0, 0);
			rBdjPP04W36 = Math.Round(num * 3.0 / 4.0, 0);
		}
		else
		{
			AKbjP3heHVF = Math.Round(num / 3.0, 0);
			KNFjPZI1ncI = Math.Round(num * 2.0 / 3.0, 0);
		}
		OnPropertyChanged("Landing1Height");
		OnPropertyChanged("Landing2Height");
		OnPropertyChanged("Landing3Height");
	}

	[DllImport("user32.dll", EntryPoint = "SetForegroundWindow")]
	private static extern bool HEHj3AWIJus(nint intptr_0);

	private void eqLj3FVOBXT()
	{
		try
		{
			nint mainWindowHandle = Process.GetCurrentProcess().MainWindowHandle;
			if (mainWindowHandle != IntPtr.Zero)
			{
				HEHj3AWIJus(mainWindowHandle);
			}
		}
		catch
		{
		}
	}

	private XYZ VEvj3YfGQL8(UIDocument uidocument_1, string string_1)
	{
		try
		{
			View activeView = uidocument_1.ActiveView;
			if (activeView is View3D)
			{
				try
				{
					Reference reference = uidocument_1.Selection.PickObject(ObjectType.PointOnElement, string_1 + " (Bắt điểm trên Node/Cấu kiện)");
					if (reference != null)
					{
						return reference.GlobalPoint;
					}
				}
				catch (Autodesk.Revit.Exceptions.OperationCanceledException)
				{
					throw;
				}
				catch (Exception)
				{
				}
			}
			if (activeView is View3D && activeView.SketchPlane == null)
			{
				using Transaction transaction = new Transaction(uidocument_1.Document, "Set SketchPlane");
				transaction.Start();
				Plane plane = Plane.CreateByNormalAndOrigin(XYZ.BasisZ, XYZ.Zero);
				activeView.SketchPlane = SketchPlane.Create(uidocument_1.Document, plane);
				transaction.Commit();
			}
			return uidocument_1.Selection.PickPoint(ObjectSnapTypes.Endpoints | ObjectSnapTypes.Nearest | ObjectSnapTypes.Intersections | ObjectSnapTypes.Points, string_1);
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
			throw;
		}
		catch (Exception ex4)
		{
			AnalyticalStairsLogger.VZ8jR5rb52S("SafePickPoint fallback: " + ex4.Message);
			Reference reference2 = uidocument_1.Selection.PickObject(ObjectType.Element, string_1);
			if (reference2 != null)
			{
				Element element = uidocument_1.Document.GetElement(reference2);
				if (element != null)
				{
					if (element.Location is LocationPoint { Point: var point })
					{
						return point;
					}
					if (element.Location is LocationCurve locationCurve)
					{
						return locationCurve.Curve.GetEndPoint(0);
					}
					BoundingBoxXYZ boundingBoxXYZ = element.get_BoundingBox((View)null);
					if (boundingBoxXYZ != null)
					{
						return (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
					}
				}
			}
			return null;
		}
	}

	private void aN4j3djZNaU(string string_1, Action<double> action_4)
	{
		HideAction?.Invoke();
		YMgjZA5CIoA.xcIjTaNWRCj((UIApplication app) =>
		{
			UIDocument activeUIDocument = app.ActiveUIDocument;
			eqLj3FVOBXT();
			try
			{
				XYZ xYZ = VEvj3YfGQL8(activeUIDocument, string_1 + " (Điểm 1)");
				if (xYZ != null)
				{
					XYZ xYZ2 = VEvj3YfGQL8(activeUIDocument, string_1 + " (Điểm 2)");
					if (xYZ2 != null)
					{
						double value = UnitUtils.ConvertFromInternalUnits(xYZ.DistanceTo(xYZ2), UnitTypeId.Millimeters);
						double HjHBNxsfUsR = Math.Round(value, 0);
						JVsjZYpvp7X.BeginInvoke((Delegate)(Action)(() =>
						{
							action_4(HjHBNxsfUsR);
							ShowAction?.Invoke();
						}), Array.Empty<object>());
						return;
					}
				}
			}
			catch (Autodesk.Revit.Exceptions.OperationCanceledException)
			{
			}
			JVsjZYpvp7X.BeginInvoke((Delegate)(Action)(() =>
			{
				StatusText = "Hủy thao tác đo khoảng cách";
				ShowAction?.Invoke();
			}), Array.Empty<object>());
		});
		JeLjZFYNH02.Raise();
	}

	private void VCrj3pe9ZRl(string string_1, Action<double> action_4)
	{
		HideAction?.Invoke();
		YMgjZA5CIoA.xcIjTaNWRCj((UIApplication app) =>
		{
			UIDocument activeUIDocument = app.ActiveUIDocument;
			eqLj3FVOBXT();
			try
			{
				XYZ xYZ = VEvj3YfGQL8(activeUIDocument, string_1 + " (Điểm 1)");
				if (xYZ != null)
				{
					XYZ xYZ2 = VEvj3YfGQL8(activeUIDocument, string_1 + " (Điểm 2)");
					if (xYZ2 != null)
					{
						double value = UnitUtils.ConvertFromInternalUnits(Math.Abs(xYZ.Z - xYZ2.Z), UnitTypeId.Millimeters);
						double TKMBNRqe03E = Math.Round(value, 0);
						JVsjZYpvp7X.BeginInvoke((Delegate)(Action)(() =>
						{
							action_4(TKMBNRqe03E);
							ShowAction?.Invoke();
						}), Array.Empty<object>());
						return;
					}
				}
			}
			catch (Autodesk.Revit.Exceptions.OperationCanceledException)
			{
			}
			JVsjZYpvp7X.BeginInvoke((Delegate)(Action)(() =>
			{
				StatusText = "Hủy thao tác đo cao độ";
				ShowAction?.Invoke();
			}), Array.Empty<object>());
		});
		JeLjZFYNH02.Raise();
	}

	private void ys2j3td2IIY()
	{
		EDEjZpFG8fh.Clear();
	}

	private void q8Fj3zWrSro(int int_0)
	{
		HSYjPCKHN04 = int_0 == 1;
		I29jPiVTWeC = int_0 == 2;
		LFPjPeAkdWu = int_0 == 3;
		cmGjPlvZL3T = int_0 == 4;
		MvljPM4b0DX = int_0 == 5;
		kPAjP9ehwvM = int_0 == 6;
		S5yjPxBhXHI = int_0 == 7;
		CO9jPmOkpvj = int_0 == 8;
		OnPropertyChanged("Cas1Selected");
		OnPropertyChanged("Cas2Selected");
		OnPropertyChanged("Cas3Selected");
		OnPropertyChanged("Cas4Selected");
		OnPropertyChanged("Cas5Selected");
		OnPropertyChanged("Cas6Selected");
		OnPropertyChanged("Cas7Selected");
		OnPropertyChanged("Cas8Selected");
	}

	private static int db5jZVmV7nk(XYZ xyz_1, XYZ xyz_2, XYZ xyz_3)
	{
		double num = xyz_2.X - xyz_1.X;
		double num2 = xyz_2.Y - xyz_1.Y;
		double num3 = xyz_3.X - xyz_2.X;
		double num4 = xyz_3.Y - xyz_2.Y;
		if (Math.Abs(num2) < Math.Abs(num))
		{
			if (num < 0.0)
			{
				if (!(num4 >= 0.0))
				{
					return 7;
				}
				return 8;
			}
			if (!(num4 >= 0.0))
			{
				return 5;
			}
			return 6;
		}
		if (num2 >= 0.0)
		{
			if (!(num3 >= 0.0))
			{
				return 2;
			}
			return 1;
		}
		if (num3 >= 0.0)
		{
			return 3;
		}
		return 4;
	}

	private static double lftjZnySJfd(XYZ xyz_1, XYZ xyz_2)
	{
		double num = xyz_2.X - xyz_1.X;
		double num2 = xyz_2.Y - xyz_1.Y;
		return Math.Round(UnitUtils.ConvertFromInternalUnits(Math.Sqrt(num * num + num2 * num2), UnitTypeId.Millimeters), 0);
	}

	private void jxZjZsulm6w(object object_2)
	{
		HideAction?.Invoke();
		bool LBOBNhaor01 = IsFourFlightMode;
		bool kD2BNGZ23If = IsTwoFlightMode;
		int ep6BNBNYYhy;
		if (LBOBNhaor01)
		{
			ep6BNBNYYhy = 5;
		}
		else
		{
			ep6BNBNYYhy = ((!kD2BNGZ23If) ? 4 : 3);
		}
		YMgjZA5CIoA.xcIjTaNWRCj((UIApplication app) =>
		{
			UIDocument activeUIDocument = app.ActiveUIDocument;
			eqLj3FVOBXT();
			try
			{
				XYZ d1LBN6tRlR5 = VEvj3YfGQL8(activeUIDocument, $"Bước 1/{ep6BNBNYYhy}: Chọn Điểm 1 (Góc ngoài chân Vế 1 - Điểm bắt đầu)");
				if (d1LBN6tRlR5 == null)
				{
					throw new System.OperationCanceledException();
				}
				XYZ xYZ = VEvj3YfGQL8(activeUIDocument, $"Bước 2/{ep6BNBNYYhy}: Chọn Điểm 2 (Góc ngoài Chiếu nghỉ 1 - Hết cạnh 1➔2)");
				if (xYZ == null)
				{
					throw new System.OperationCanceledException();
				}
				XYZ xYZ2 = VEvj3YfGQL8(activeUIDocument, $"Bước 3/{ep6BNBNYYhy}: Chọn Điểm 3 (Góc ngoài hết cạnh 2➔3)");
				if (xYZ2 == null)
				{
					throw new System.OperationCanceledException();
				}
				XYZ xYZ3 = null;
				XYZ xYZ4 = null;
				if (!kD2BNGZ23If)
				{
					xYZ3 = VEvj3YfGQL8(activeUIDocument, (!LBOBNhaor01) ? $"Bước 4/{ep6BNBNYYhy}: Chọn Điểm 4 (Góc ngoài đỉnh Vế 3 - Hết cạnh 3➔4)" : $"Bước 4/{ep6BNBNYYhy}: Chọn Điểm 4 (Góc ngoài Chiếu nghỉ 3 - Hết cạnh 3➔4)");
					if (xYZ3 == null)
					{
						throw new System.OperationCanceledException();
					}
				}
				if (LBOBNhaor01)
				{
					xYZ4 = VEvj3YfGQL8(activeUIDocument, $"Bước 5/{ep6BNBNYYhy}: Chọn Điểm 5 (Góc ngoài đỉnh Vế 4 - Hết cạnh 4➔5)");
					if (xYZ4 == null)
					{
						throw new System.OperationCanceledException();
					}
				}
				double d12 = lftjZnySJfd(d1LBN6tRlR5, xYZ);
				double wUoBNXYPxGF = lftjZnySJfd(xYZ, xYZ2);
				double oHABN0KkKlf = ((xYZ3 == null) ? d12 : lftjZnySJfd(xYZ2, xYZ3));
				double zvkBN2Pf1wR = ((xYZ4 != null) ? lftjZnySJfd(xYZ3, xYZ4) : wUoBNXYPxGF);
				int ToNBNrkJZ8Z = db5jZVmV7nk(d1LBN6tRlR5, xYZ, xYZ2);
				JVsjZYpvp7X.BeginInvoke((Delegate)(Action)(() =>
				{
					WW5jZdU13sL = true;
					Markpoint = d1LBN6tRlR5;
					q8Fj3zWrSro(ToNBNrkJZ8Z);
					if (LBOBNhaor01)
					{
						FD2jPNFoEE6 = Math.Max(800.0, wUoBNXYPxGF);
						N7hjPjvmchm = Math.Max(800.0, oHABN0KkKlf);
						Mp9jPRa4vby = Math.Max(100.0, Math.Round(d12 - Xp1jPTFCAFB, 0));
						mP9jPJfmZgg = Math.Max(100.0, Math.Round(zvkBN2Pf1wR - tJsjPG8VEV2, 0));
						OnPropertyChanged("Width");
						OnPropertyChanged("Length");
						OnPropertyChanged("Flight1Length");
						OnPropertyChanged("Flight4Length");
					}
					else if (!kD2BNGZ23If)
					{
						N7hjPjvmchm = Math.Max(800.0, Math.Max(d12, oHABN0KkKlf));
						FD2jPNFoEE6 = Math.Max(800.0, wUoBNXYPxGF);
						OnPropertyChanged("Length");
						OnPropertyChanged("Width");
					}
					else
					{
						N7hjPjvmchm = Math.Max(800.0, d12);
						FD2jPNFoEE6 = Math.Max(800.0, wUoBNXYPxGF);
						OnPropertyChanged("Length");
						OnPropertyChanged("Width");
					}
					WW5jZdU13sL = false;
					ys2j3td2IIY();
					NYbj3oHP0MY();
					StatusText = $"Đã nhận diện biên thang {ep6BNBNYYhy} điểm (Cas {ToNBNrkJZ8Z} | L={Length}, W={Width})";
					ShowAction?.Invoke();
				}), Array.Empty<object>());
				return;
			}
			catch (Autodesk.Revit.Exceptions.OperationCanceledException)
			{
			}
			catch (System.OperationCanceledException)
			{
			}
			JVsjZYpvp7X.BeginInvoke((Delegate)(Action)(() =>
			{
				StatusText = "Hủy chọn đường bao biên cầu thang";
				ShowAction?.Invoke();
			}), Array.Empty<object>());
		});
		JeLjZFYNH02.Raise();
	}

	private void W2hjZHhybi8(object object_2)
	{
		HideAction?.Invoke();
		YMgjZA5CIoA.xcIjTaNWRCj((UIApplication uiapplication_0) =>
		{
			UIDocument activeUIDocument = uiapplication_0.ActiveUIDocument;
			eqLj3FVOBXT();
			try
			{
				XYZ VS2BNy4HEYK = VEvj3YfGQL8(activeUIDocument, "Chọn một nút/điểm trên mô hình Sơ đồ tính (Analytical Model) để làm điểm chèn (Markpoint)");
				if (VS2BNy4HEYK != null)
				{
					JVsjZYpvp7X.BeginInvoke((Delegate)(Action)(() =>
					{
						Markpoint = VS2BNy4HEYK;
						StatusText = "Đã chọn điểm chèn từ Analytical Model";
						ShowAction?.Invoke();
					}), Array.Empty<object>());
					return;
				}
			}
			catch (Autodesk.Revit.Exceptions.OperationCanceledException)
			{
			}
			JVsjZYpvp7X.BeginInvoke((Delegate)(Action)(() =>
			{
				StatusText = "Hủy chọn điểm chèn";
				ShowAction?.Invoke();
			}), Array.Empty<object>());
		});
		JeLjZFYNH02.Raise();
	}

	private bool td4jZUNM6Yg(object object_2)
	{
		return true;
	}

	private List<ElementId> sU7jZLb9Aqx(Document document_1)
	{
		int int_ = KFjjZjUZMs4();
		StairMaterialItem selectedMaterial = SelectedMaterial;
		object obj;
		if (selectedMaterial != null)
		{
			obj = selectedMaterial.MaterialId;
			if (obj != null)
			{
				goto IL_001e;
			}
		}
		else
		{
			obj = null;
		}
		obj = ElementId.InvalidElementId;
		goto IL_001e;
		IL_0036:
		object obj2;
		ElementId elementId_ = (ElementId)obj2;
		StairSectionItem selectedColumnSection = SelectedColumnSection;
		object obj3;
		if (selectedColumnSection != null)
		{
			obj3 = selectedColumnSection.SectionId;
			if (obj3 != null)
			{
				goto IL_004e;
			}
		}
		else
		{
			obj3 = null;
		}
		obj3 = ElementId.InvalidElementId;
		goto IL_004e;
		IL_0066:
		object obj4;
		ElementId elementId_2 = (ElementId)obj4;
		StairLoadCaseItem selectedLiveLoadCase = SelectedLiveLoadCase;
		object obj5;
		if (selectedLiveLoadCase != null)
		{
			obj5 = selectedLiveLoadCase.LoadCaseId;
			if (obj5 != null)
			{
				goto IL_007f;
			}
		}
		else
		{
			obj5 = null;
		}
		obj5 = ElementId.InvalidElementId;
		goto IL_007f;
		IL_007f:
		ElementId elementId_3 = (ElementId)obj5;
		double double_ = ((!UseFactoredLoad) ? 1.0 : DeadLoadFactor);
		double double_2 = ((!UseFactoredLoad) ? 1.0 : LiveLoadFactor);
		XYZ xyz_ = Markpoint ?? XYZ.Zero;
		ElementId elementId_4;
		ElementId elementId_5;
		List<ElementId> list = new AnalyticalExportService(document_1).eddjToJcnY9(xyz_, int_, IsTwoFlightMode, Length, Width, Height, LandingWidth, Landing1Height, Landing2Height, DistanceA1, DistanceA2, SlabThickness, LandingThickness, IsDrawColumns, IsDrawBeams, IsDrawFlightBeams, elementId_4, elementId_, elementId_5, Flight1Width, Flight2Width, Flight3Width, DeadLoadFlight, DeadLoadLanding, LiveLoad, double_, double_2, elementId_2, elementId_3, IsFourFlightMode, Landing3Height, Flight1Length, Flight4Width, Flight4Length);
		EDEjZpFG8fh = list ?? new List<ElementId>();
		moJjZxXv9IP();
		return EDEjZpFG8fh;
		IL_001e:
		elementId_4 = (ElementId)obj;
		StairSectionItem selectedBeamSection = SelectedBeamSection;
		if (selectedBeamSection != null)
		{
			obj2 = selectedBeamSection.SectionId;
			if (obj2 != null)
			{
				goto IL_0036;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = ElementId.InvalidElementId;
		goto IL_0036;
		IL_004e:
		elementId_5 = (ElementId)obj3;
		StairLoadCaseItem selectedDeadLoadCase = SelectedDeadLoadCase;
		if (selectedDeadLoadCase != null)
		{
			obj4 = selectedDeadLoadCase.LoadCaseId;
			if (obj4 != null)
			{
				goto IL_0066;
			}
		}
		else
		{
			obj4 = null;
		}
		obj4 = ElementId.InvalidElementId;
		goto IL_0066;
	}

	private List<ElementId> WTwjZCXDb8S(Document document_1)
	{
		if (EDEjZpFG8fh == null || EDEjZpFG8fh.Count <= 0 || !EDEjZpFG8fh.Any((ElementId id) => document_1.GetElement(id) != null))
		{
			return sU7jZLb9Aqx(document_1);
		}
		return EDEjZpFG8fh;
	}

	private void ExecuteApply(object param)
	{
		if (Markpoint != null)
		{
			StatusText = "Đang yêu cầu dựng cầu thang và gán tải trọng...";
			YMgjZA5CIoA.xcIjTaNWRCj((UIApplication uiapplication_0) =>
			{
				UIDocument activeUIDocument = uiapplication_0.ActiveUIDocument;
				Document document = activeUIDocument.Document;
				KfQjZoA2g5G = activeUIDocument;
				S8kjZk4DYdF = document;
				try
				{
					AnalyticalStairsLogger.VZ8jR5rb52S("ExecuteApply: Started handler action");
					StatusText = "Đang dựng sơ đồ tính cầu thang và gán tải trọng...";
					List<ElementId> list = sU7jZLb9Aqx(document);
					StatusText = $"Hoàn thành dựng cầu thang và gán tải ({list.Count} phần tử)!";
					MessageBox.Show($"Khởi tạo Sơ đồ tính Cầu thang và gán tải trọng vào Revit hoàn tất!\n\n- Tải vế thang: DL = {EffectiveDeadLoadFlight:F2} kN/m², LL = {EffectiveLiveLoad:F2} kN/m²\n- Tải chiếu nghỉ: DL = {EffectiveDeadLoadLanding:F2} kN/m², LL = {EffectiveLiveLoad:F2} kN/m²", "Thành công", MessageBoxButton.OK, MessageBoxImage.Asterisk);
					AnalyticalStairsLogger.VZ8jR5rb52S("ExecuteApply: Finished successfully");
				}
				catch (Exception ex)
				{
					AnalyticalStairsLogger.vTpjRue2sOg("ExecuteApply", ex);
					try
					{
						StatusText = "Lỗi: " + ex.Message;
					}
					catch
					{
					}
					try
					{
						MessageBox.Show("Lỗi trong quá trình tạo phần tử: " + ex.Message + "\n" + ex.StackTrace, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
					}
					catch
					{
					}
				}
			});
			JeLjZFYNH02.Raise();
		}
		else
		{
			MessageBox.Show("Vui lòng chọn điểm chèn (Markpoint) trước.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private void ExecuteExportEtabs(object param)
	{
		if (Markpoint == null && (EDEjZpFG8fh == null || EDEjZpFG8fh.Count == 0) && MessageBox.Show("Bạn chưa chọn điểm chèn (Markpoint) trên Revit.\nHệ thống sẽ dựng cầu thang (kèm tải trọng) tại gốc (0, 0, 0) trong Revit rồi xuất sang ETABS.\n\nBạn có muốn tiếp tục không?", "Xác nhận Xuất ETABS", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
		{
			return;
		}
		StatusText = "Đang dựng mô hình Revit (kèm tải) và xuất sang ETABS...";
		YMgjZA5CIoA.xcIjTaNWRCj((UIApplication uiapplication_0) =>
		{
			UIDocument activeUIDocument = uiapplication_0.ActiveUIDocument;
			Document document = activeUIDocument.Document;
			KfQjZoA2g5G = activeUIDocument;
			S8kjZk4DYdF = document;
			try
			{
				List<ElementId> icollection_ = WTwjZCXDb8S(document);
				AnalyticalExportService rVhMkIjTE5TjYS9Aqbg3 = new AnalyticalExportService(document);
				double double_ = (UseFactoredLoad ? DeadLoadFactor : 1.0);
				double double_2 = ((!UseFactoredLoad) ? 1.0 : LiveLoadFactor);
				double height = Height;
				StairMaterialItem selectedMaterial = SelectedMaterial;
				object obj;
				if (selectedMaterial == null)
				{
					obj = null;
				}
				else
				{
					obj = selectedMaterial.MaterialName;
					if (obj != null)
					{
						goto IL_0070;
					}
				}
				obj = "B25";
				goto IL_0070;
				IL_00a1:
				StairLoadCaseItem selectedLiveLoadCase = SelectedLiveLoadCase;
				object obj2;
				if (selectedLiveLoadCase == null)
				{
					obj2 = null;
				}
				else
				{
					obj2 = selectedLiveLoadCase.LoadCaseName;
					if (obj2 != null)
					{
						goto IL_00b6;
					}
				}
				obj2 = "LL1";
				goto IL_00b6;
				IL_00b6:
				double deadLoadFlight;
				double deadLoadLanding;
				double liveLoad;
				object obj3;
				EtabsExportData etabsExportData_ = rVhMkIjTE5TjYS9Aqbg3.Nv0jTADU9ok(icollection_, height, (string)obj, deadLoadFlight, deadLoadLanding, liveLoad, double_, double_2, (string)obj3, (string)obj2);
				EtabsExportResult etabsExportResult = rVhMkIjTE5TjYS9Aqbg3.lCrjTFE5Cma(etabsExportData_, IsExportAppendMode);
				if (!etabsExportResult.Success)
				{
					string text = ((etabsExportResult.Errors.Count <= 0) ? "Không rõ nguyên nhân." : string.Join("\n", etabsExportResult.Errors));
					StatusText = "Xuất ETABS thất bại: " + text;
					MessageBox.Show("Xuất ETABS thất bại:\n" + text, "Lỗi Xuất ETABS", MessageBoxButton.OK, MessageBoxImage.Hand);
				}
				else
				{
					StatusText = $"Xuất ETABS thành công ({etabsExportResult.AreaCount} bản, {etabsExportResult.FrameCount} thanh, {etabsExportResult.LoadAssignCount} tải)!";
					MessageBox.Show($"Xuất Sơ đồ tính Cầu thang sang ETABS thành công!\n\n- Chế độ: {((!IsExportAppendMode) ? "Tạo mô hình mới" : "Ghép vào mô hình đang mở")}\n- Bản thang & Chiếu nghỉ (Shell): {etabsExportResult.AreaCount}\n- Dầm & Cột (Frame): {etabsExportResult.FrameCount}\n- Bản ghi tải trọng phân bố (AreaLoad): {etabsExportResult.LoadAssignCount}", "Xuất ETABS Thành Công", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				}
				return;
				IL_0070:
				deadLoadFlight = DeadLoadFlight;
				deadLoadLanding = DeadLoadLanding;
				liveLoad = LiveLoad;
				StairLoadCaseItem selectedDeadLoadCase = SelectedDeadLoadCase;
				if (selectedDeadLoadCase != null)
				{
					obj3 = selectedDeadLoadCase.LoadCaseName;
					if (obj3 != null)
					{
						goto IL_00a1;
					}
				}
				else
				{
					obj3 = null;
				}
				obj3 = "DL1";
				goto IL_00a1;
			}
			catch (Exception ex)
			{
				AnalyticalStairsLogger.vTpjRue2sOg("ExecuteExportEtabs", ex);
				try
				{
					StatusText = "Lỗi xuất ETABS: " + ex.Message;
				}
				catch
				{
				}
				try
				{
					MessageBox.Show("Lỗi khi xuất sang ETABS: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
				}
				catch
				{
				}
			}
		});
		JeLjZFYNH02.Raise();
	}

	private void ExecuteExportRobot(object param)
	{
		if (Markpoint == null && (EDEjZpFG8fh == null || EDEjZpFG8fh.Count == 0) && MessageBox.Show("Bạn chưa chọn điểm chèn (Markpoint) trên Revit.\nHệ thống sẽ dựng cầu thang (kèm tải trọng) tại gốc (0, 0, 0) trong Revit rồi xuất sang Robot.\n\nBạn có muốn tiếp tục không?", "Xác nhận Xuất Robot", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
		{
			return;
		}
		StatusText = "Đang dựng mô hình Revit (kèm tải) và xuất sang Robot...";
		YMgjZA5CIoA.xcIjTaNWRCj((UIApplication uiapplication_0) =>
		{
			UIDocument activeUIDocument = uiapplication_0.ActiveUIDocument;
			Document document = activeUIDocument.Document;
			KfQjZoA2g5G = activeUIDocument;
			S8kjZk4DYdF = document;
			try
			{
				List<ElementId> icollection_ = WTwjZCXDb8S(document);
				AnalyticalExportService rVhMkIjTE5TjYS9Aqbg3 = new AnalyticalExportService(document);
				double double_ = ((!UseFactoredLoad) ? 1.0 : DeadLoadFactor);
				double double_2 = ((!UseFactoredLoad) ? 1.0 : LiveLoadFactor);
				double height = Height;
				StairMaterialItem selectedMaterial = SelectedMaterial;
				object obj;
				if (selectedMaterial == null)
				{
					obj = null;
				}
				else
				{
					obj = selectedMaterial.MaterialName;
					if (obj != null)
					{
						goto IL_006d;
					}
				}
				obj = "B25";
				goto IL_006d;
				IL_0098:
				StairLoadCaseItem selectedLiveLoadCase = SelectedLiveLoadCase;
				object obj2;
				if (selectedLiveLoadCase != null)
				{
					obj2 = selectedLiveLoadCase.LoadCaseName;
					if (obj2 != null)
					{
						goto IL_00af;
					}
				}
				else
				{
					obj2 = null;
				}
				obj2 = "LL1";
				goto IL_00af;
				IL_00af:
				double deadLoadFlight;
				double deadLoadLanding;
				double liveLoad;
				object obj3;
				EtabsExportData etabsExportData_ = rVhMkIjTE5TjYS9Aqbg3.Nv0jTADU9ok(icollection_, height, (string)obj, deadLoadFlight, deadLoadLanding, liveLoad, double_, double_2, (string)obj3, (string)obj2);
				RobotExportResult ltCFZqm5lkxwREvoOm11 = rVhMkIjTE5TjYS9Aqbg3.WBbjTYlkJV0(etabsExportData_, IsExportAppendMode, icollection_);
				if (ltCFZqm5lkxwREvoOm11.Success)
				{
					StatusText = $"Xuất Robot thành công ({ltCFZqm5lkxwREvoOm11.PanelCount} tấm, {ltCFZqm5lkxwREvoOm11.BarCount} thanh, {ltCFZqm5lkxwREvoOm11.LoadRecordCount} tải)!";
					MessageBox.Show(ltCFZqm5lkxwREvoOm11.JdYm59LCSL0(), "Xuất Robot Thành Công", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				}
				else
				{
					StatusText = "Xuất Robot có lỗi. Xem chi tiết thông báo.";
					MessageBox.Show(ltCFZqm5lkxwREvoOm11.JdYm59LCSL0(), "Kết Quả Xuất Robot", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				}
				return;
				IL_006d:
				deadLoadFlight = DeadLoadFlight;
				deadLoadLanding = DeadLoadLanding;
				liveLoad = LiveLoad;
				StairLoadCaseItem selectedDeadLoadCase = SelectedDeadLoadCase;
				if (selectedDeadLoadCase == null)
				{
					obj3 = null;
				}
				else
				{
					obj3 = selectedDeadLoadCase.LoadCaseName;
					if (obj3 != null)
					{
						goto IL_0098;
					}
				}
				obj3 = "DL1";
				goto IL_0098;
			}
			catch (Exception ex)
			{
				AnalyticalStairsLogger.vTpjRue2sOg("ExecuteExportRobot", ex);
				try
				{
					StatusText = "Lỗi xuất Robot: " + ex.Message;
				}
				catch
				{
				}
				try
				{
					MessageBox.Show("Lỗi khi xuất sang Robot Structural Analysis: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
				}
				catch
				{
				}
			}
		});
		JeLjZFYNH02.Raise();
	}

	private void wNHjZipB6Gk()
	{
		LoadPresets.Add(new StairLoadPreset
		{
			Name = "TCVN 2737:2023 - Nhà ở, Căn hộ (p = 2.0 kN/m²)",
			DeadLoadFlight = 2.2,
			DeadLoadLanding = 1.5,
			LiveLoad = 2.0
		});
		LoadPresets.Add(new StairLoadPreset
		{
			Name = "TCVN 2737:2023 - Văn phòng, Trường học, Bệnh viện (p = 3.0 kN/m²)",
			DeadLoadFlight = 2.2,
			DeadLoadLanding = 1.5,
			LiveLoad = 3.0
		});
		LoadPresets.Add(new StairLoadPreset
		{
			Name = "TCVN 2737:2023 - Hành lang công cộng, Thoát hiểm (p = 4.0 kN/m²)",
			DeadLoadFlight = 2.4,
			DeadLoadLanding = 1.6,
			LiveLoad = 4.0
		});
		LoadPresets.Add(new StairLoadPreset
		{
			Name = "TCVN 2737:2023 - Nhà ga, Khán đài, Đông người (p = 5.0 kN/m²)",
			DeadLoadFlight = 2.5,
			DeadLoadLanding = 1.8,
			LiveLoad = 5.0
		});
		OTvjPf8MTqK = LoadPresets[1];
	}

	private void z91jZelidQn()
	{
		try
		{
			foreach (LoadCase item in (from LoadCase x in new FilteredElementCollector(S8kjZk4DYdF).OfClass(typeof(LoadCase))
				orderby x.Name
				select x).ToList())
			{
				LoadCases.Add(new StairLoadCaseItem
				{
					LoadCaseId = item.Id,
					LoadCaseName = item.Name
				});
			}
			if (LoadCases.Any())
			{
				SelectedDeadLoadCase = LoadCases.FirstOrDefault((StairLoadCaseItem x) => x.LoadCaseName.IndexOf("DL", StringComparison.OrdinalIgnoreCase) >= 0 || x.LoadCaseName.IndexOf("Dead", StringComparison.OrdinalIgnoreCase) >= 0 || x.LoadCaseName.IndexOf("Tĩnh", StringComparison.OrdinalIgnoreCase) >= 0 || x.LoadCaseName.IndexOf("SDL", StringComparison.OrdinalIgnoreCase) >= 0) ?? LoadCases.First();
				SelectedLiveLoadCase = LoadCases.FirstOrDefault((StairLoadCaseItem x) => x.LoadCaseName.IndexOf("LL", StringComparison.OrdinalIgnoreCase) >= 0 || x.LoadCaseName.IndexOf("Live", StringComparison.OrdinalIgnoreCase) >= 0 || x.LoadCaseName.IndexOf("Hoạt", StringComparison.OrdinalIgnoreCase) >= 0) ?? ((LoadCases.Count > 1) ? LoadCases[1] : LoadCases.First());
			}
		}
		catch (Exception ex)
		{
			AnalyticalStairsLogger.VZ8jR5rb52S("Loi nap danh sach LoadCase: " + ex.Message);
		}
	}

	private void eqyjZlyrIRT()
	{
		try
		{
			foreach (Material item in (from Material m in new FilteredElementCollector(S8kjZk4DYdF).OfClass(typeof(Material))
				where m.StructuralAssetId != ElementId.InvalidElementId
				orderby m.Name
				select m).ToList())
			{
				Materials.Add(new StairMaterialItem
				{
					MaterialId = item.Id,
					MaterialName = item.Name
				});
			}
			if (Materials.Any())
			{
				SelectedMaterial = Materials.FirstOrDefault((StairMaterialItem m) => m.MaterialName.IndexOf("Concrete", StringComparison.OrdinalIgnoreCase) >= 0 || m.MaterialName.IndexOf("Bê tông", StringComparison.OrdinalIgnoreCase) >= 0) ?? Materials.First();
			}
		}
		catch (Exception ex)
		{
			AnalyticalStairsLogger.VZ8jR5rb52S("Loi nap danh sach Vat lieu: " + ex.Message);
		}
	}

	private void Qp6jZMNHLER()
	{
		try
		{
			foreach (FamilySymbol item in (from FamilySymbol x in new FilteredElementCollector(S8kjZk4DYdF).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_StructuralFraming)
				orderby x.FamilyName, x.Name
				select x).ToList())
			{
				BeamSections.Add(new StairSectionItem
				{
					SectionId = item.Id,
					SectionName = item.FamilyName + " - " + item.Name
				});
			}
			if (BeamSections.Any())
			{
				SelectedBeamSection = BeamSections.First();
			}
			foreach (FamilySymbol item2 in (from FamilySymbol x in new FilteredElementCollector(S8kjZk4DYdF).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_StructuralColumns)
				orderby x.FamilyName, x.Name
				select x).ToList())
			{
				ColumnSections.Add(new StairSectionItem
				{
					SectionId = item2.Id,
					SectionName = item2.FamilyName + " - " + item2.Name
				});
			}
			if (ColumnSections.Any())
			{
				SelectedColumnSection = ColumnSections.First();
			}
		}
		catch (Exception ex)
		{
			AnalyticalStairsLogger.VZ8jR5rb52S("Loi nap danh sach Tiet dien: " + ex.Message);
		}
	}

	private string YsZjZ9PKOQW()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT_Structural", "Configs");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return Path.Combine(text, "AnalyticalCauThangSettings.json");
	}

	private void moJjZxXv9IP()
	{
		try
		{
			string contents = JsonConvert.SerializeObject(new
			{
				IsTwoFlightMode = IsTwoFlightMode,
				IsThreeFlightMode = IsThreeFlightMode,
				IsFourFlightMode = IsFourFlightMode,
				Cas1Selected = Cas1Selected,
				Cas2Selected = Cas2Selected,
				Cas3Selected = Cas3Selected,
				Cas4Selected = Cas4Selected,
				Cas5Selected = Cas5Selected,
				Cas6Selected = Cas6Selected,
				Cas7Selected = Cas7Selected,
				Cas8Selected = Cas8Selected,
				Length = Length,
				Width = Width,
				Height = Height,
				LandingWidth = LandingWidth,
				Landing1Height = Landing1Height,
				Landing2Height = Landing2Height,
				Landing3Height = Landing3Height,
				Flight1Length = Flight1Length,
				Flight4Length = Flight4Length,
				gparam_37 = DistanceA1,
				gparam_38 = DistanceA2,
				Flight1Width = Flight1Width,
				Flight2Width = Flight2Width,
				Flight3Width = Flight3Width,
				Flight4Width = Flight4Width,
				SlabThickness = SlabThickness,
				LandingThickness = LandingThickness,
				IsDrawColumns = IsDrawColumns,
				IsDrawBeams = IsDrawBeams,
				IsDrawFlightBeams = IsDrawFlightBeams,
				DeadLoadFlight = DeadLoadFlight,
				DeadLoadLanding = DeadLoadLanding,
				LiveLoad = LiveLoad,
				UseFactoredLoad = UseFactoredLoad,
				DeadLoadFactor = DeadLoadFactor,
				LiveLoadFactor = LiveLoadFactor,
				IsExportAppendMode = IsExportAppendMode
			}, Formatting.Indented);
			File.WriteAllText(YsZjZ9PKOQW(), contents, Encoding.UTF8);
		}
		catch
		{
		}
	}

	private void pBojZmx1rRa()
	{
		try
		{
			string path = YsZjZ9PKOQW();
			if (!File.Exists(path))
			{
				return;
			}
			string value = File.ReadAllText(path, Encoding.UTF8);
			var anonymousTypeObject = new
			{
				IsTwoFlightMode = false,
				IsThreeFlightMode = true,
				IsFourFlightMode = false,
				Cas1Selected = true,
				Cas2Selected = false,
				Cas3Selected = false,
				Cas4Selected = false,
				Cas5Selected = false,
				Cas6Selected = false,
				Cas7Selected = false,
				Cas8Selected = false,
				Length = 3200.0,
				Width = 2400.0,
				Height = 3600.0,
				LandingWidth = 1000.0,
				Landing1Height = 1200.0,
				Landing2Height = 2400.0,
				Landing3Height = 2700.0,
				Flight1Length = 1800.0,
				Flight4Length = 1500.0,
				gparam_37 = 200.0,
				gparam_38 = 100.0,
				Flight1Width = 1100.0,
				Flight2Width = 900.0,
				Flight3Width = 1100.0,
				Flight4Width = 1100.0,
				SlabThickness = 120.0,
				LandingThickness = 120.0,
				IsDrawColumns = true,
				IsDrawBeams = true,
				IsDrawFlightBeams = false,
				DeadLoadFlight = 2.2,
				DeadLoadLanding = 1.5,
				LiveLoad = 3.0,
				UseFactoredLoad = false,
				DeadLoadFactor = 1.15,
				LiveLoadFactor = 1.3,
				IsExportAppendMode = true
			};
			dynamic anon = JsonConvert.DeserializeAnonymousType(value, anonymousTypeObject);
			if (anon != null)
			{
				WW5jZdU13sL = true;
				IsTwoFlightMode = anon.IsTwoFlightMode;
				IsThreeFlightMode = anon.IsThreeFlightMode;
				IsFourFlightMode = anon.IsFourFlightMode;
				if (!IsTwoFlightMode && !IsThreeFlightMode && !IsFourFlightMode)
				{
					IsThreeFlightMode = true;
				}
				Cas1Selected = anon.Cas1Selected;
				Cas2Selected = anon.Cas2Selected;
				Cas3Selected = anon.Cas3Selected;
				Cas4Selected = anon.Cas4Selected;
				Cas5Selected = anon.Cas5Selected;
				Cas6Selected = anon.Cas6Selected;
				Cas7Selected = anon.Cas7Selected;
				Cas8Selected = anon.Cas8Selected;
				Length = anon.Length;
				Width = anon.Width;
				Height = anon.Height;
				LandingWidth = anon.LandingWidth;
				Landing1Height = anon.Landing1Height;
				Landing2Height = anon.Landing2Height;
				Landing3Height = ((anon.Landing3Height <= 0.0) ? 2700.0 : anon.Landing3Height);
				Flight1Length = ((anon.Flight1Length <= 500.0) ? Math.Max(1000.0, anon.Length - anon.LandingWidth) : anon.Flight1Length);
				Flight4Length = ((anon.Flight4Length <= 500.0) ? Math.Max(1000.0, anon.Width - anon.LandingWidth) : anon.Flight4Length);
				DistanceA1 = anon.DistanceA1;
				DistanceA2 = anon.DistanceA2;
				double num = Math.Max(100.0, Math.Round((anon.Width - anon.DistanceA1) / 2.0, 0));
				Flight1Width = ((anon.Flight1Width <= 0.0) ? num : anon.Flight1Width);
				Flight3Width = ((anon.Flight3Width <= 0.0) ? num : anon.Flight3Width);
				Flight4Width = ((anon.Flight4Width <= 0.0) ? num : anon.Flight4Width);
				AnalyticalCauThangViewModel analyticalCauThangViewModel = this;
				double flight2Width;
				if (anon.Flight2Width <= 0.0)
				{
					flight2Width = ((!anon.IsTwoFlightMode) ? Math.Max(100.0, anon.LandingWidth - anon.DistanceA2) : num);
				}
				else
				{
					flight2Width = anon.Flight2Width;
				}
				analyticalCauThangViewModel.Flight2Width = flight2Width;
				SlabThickness = anon.SlabThickness;
				LandingThickness = anon.LandingThickness;
				IsDrawColumns = anon.IsDrawColumns;
				IsDrawBeams = anon.IsDrawBeams;
				IsDrawFlightBeams = anon.IsDrawFlightBeams;
				if (anon.DeadLoadFlight > 0.0)
				{
					DeadLoadFlight = anon.DeadLoadFlight;
				}
				if (!(anon.DeadLoadLanding <= 0.0))
				{
					DeadLoadLanding = anon.DeadLoadLanding;
				}
				if (!(anon.LiveLoad <= 0.0))
				{
					LiveLoad = anon.LiveLoad;
				}
				UseFactoredLoad = anon.UseFactoredLoad;
				if (!(anon.DeadLoadFactor <= 0.0))
				{
					DeadLoadFactor = anon.DeadLoadFactor;
				}
				if (!(anon.LiveLoadFactor <= 0.0))
				{
					LiveLoadFactor = anon.LiveLoadFactor;
				}
				IsExportAppendMode = anon.IsExportAppendMode;
				WW5jZdU13sL = false;
			}
		}
		catch
		{
			WW5jZdU13sL = false;
		}
	}

	public int KFjjZjUZMs4()
	{
		int num = 1;
		if (Cas2Selected)
		{
			num = 2;
		}
		else
		{
			if (Cas3Selected)
			{
				num = 3;
				goto IL_006e;
			}
			if (Cas4Selected)
			{
				num = 4;
				goto IL_0010;
			}
			if (Cas5Selected)
			{
				num = 5;
				goto IL_0028;
			}
			if (Cas6Selected)
			{
				num = 6;
				goto IL_0024;
			}
			if (Cas7Selected)
			{
				num = 7;
				goto IL_002c;
			}
			if (Cas8Selected)
			{
				num = 8;
				goto IL_0042;
			}
			switch (num)
			{
			case 2:
				break;
			case 4:
				goto IL_0010;
			case 6:
				goto IL_0024;
			case 5:
				goto IL_0028;
			case 7:
				goto IL_002c;
			case 8:
				goto IL_0042;
			case 3:
				goto IL_006e;
			case 1:
				return 5;
			default:
				return 5;
			}
		}
		return 6;
		IL_006e:
		return 7;
		IL_0010:
		return 8;
		IL_0042:
		return 3;
		IL_002c:
		return 4;
		IL_0028:
		return 2;
		IL_0024:
		return 1;
	}

	public StairAnalyticalLayout KejjZNegJ2G()
	{
		double length = Length;
		double width = Width;
		double height = Height;
		double landingWidth = LandingWidth;
		double landing1Height = Landing1Height;
		double landing2Height = Landing2Height;
		double num = ((Landing3Height <= 0.0) ? Landing2Height : Landing3Height);
		double distanceA = DistanceA1;
		double distanceA2 = DistanceA2;
		double num2 = Math.Max(100.0, (width - distanceA) / 2.0);
		if (!(num2 > 0.0))
		{
			num2 = width / 2.0;
		}
		double num3 = ((Flight1Width <= 0.0) ? num2 : Flight1Width);
		double num4;
		if (Flight2Width <= 0.0)
		{
			num4 = (IsTwoFlightMode ? num2 : Math.Max(100.0, landingWidth - distanceA2));
		}
		else
		{
			num4 = Flight2Width;
		}
		double num5 = ((Flight3Width <= 0.0) ? num2 : Flight3Width);
		double num6 = ((Flight4Width <= 0.0) ? num3 : Flight4Width);
		double num7 = ((Flight1Length <= 0.0) ? Math.Max(200.0, length - landingWidth) : Flight1Length);
		double num8 = ((Flight4Length <= 0.0) ? Math.Max(200.0, width - num5) : Flight4Length);
		StairAnalyticalLayout stairAnalyticalLayout = new StairAnalyticalLayout
		{
			ActiveCase = KFjjZjUZMs4(),
			Length = length,
			Width = width,
			Height = height,
			Flight1Length = num7,
			Flight4Length = num8,
			Flight1Width = num3,
			Flight2Width = num4,
			Flight3Width = num5,
			Flight4Width = num6,
			EffectiveDeadLoadFlight = EffectiveDeadLoadFlight,
			EffectiveDeadLoadLanding = EffectiveDeadLoadLanding,
			EffectiveLiveLoad = EffectiveLiveLoad
		};
		double num9 = 0.0;
		List<(List<StairPoint3D>, StairPanelType)> list = new List<(List<StairPoint3D>, StairPanelType)>();
		List<(StairPoint3D, string)> list2 = new List<(StairPoint3D, string)>();
		if (!IsTwoFlightMode)
		{
			if (!IsFourFlightMode)
			{
				double double_ = num9 + landing1Height;
				double double_2 = num9 + landing2Height;
				double double_3 = num9 + height;
				double double_4 = length - num4;
				list.Add((new List<StairPoint3D>
				{
					new StairPoint3D(0.0, 0.0, num9),
					new StairPoint3D(length - landingWidth, 0.0, double_),
					new StairPoint3D(length - landingWidth, num3, double_),
					new StairPoint3D(0.0, num3, num9)
				}, StairPanelType.Flight));
				list.Add((new List<StairPoint3D>
				{
					new StairPoint3D(length - landingWidth, 0.0, double_),
					new StairPoint3D(length, 0.0, double_),
					new StairPoint3D(length, num3, double_),
					new StairPoint3D(length - landingWidth, num3, double_)
				}, StairPanelType.Landing));
				list.Add((new List<StairPoint3D>
				{
					new StairPoint3D(double_4, num3, double_),
					new StairPoint3D(length, num3, double_),
					new StairPoint3D(length, width - num5, double_2),
					new StairPoint3D(double_4, width - num5, double_2)
				}, StairPanelType.Flight));
				list.Add((new List<StairPoint3D>
				{
					new StairPoint3D(length - landingWidth, width - num5, double_2),
					new StairPoint3D(length, width - num5, double_2),
					new StairPoint3D(length, width, double_2),
					new StairPoint3D(length - landingWidth, width, double_2)
				}, StairPanelType.Landing));
				list.Add((new List<StairPoint3D>
				{
					new StairPoint3D(length - landingWidth, width - num5, double_2),
					new StairPoint3D(0.0, width - num5, double_3),
					new StairPoint3D(0.0, width, double_3),
					new StairPoint3D(length - landingWidth, width, double_2)
				}, StairPanelType.Flight));
				list2.Add((new StairPoint3D(0.0, 0.0, num9), "1"));
				list2.Add((new StairPoint3D(length, 0.0, double_), "2"));
				list2.Add((new StairPoint3D(length, width, double_2), "3"));
				list2.Add((new StairPoint3D(0.0, width, double_3), "4"));
			}
			else
			{
				double double_5 = num9 + landing1Height;
				double double_6 = num9 + landing2Height;
				double double_7 = num9 + num;
				double double_8 = num9 + height;
				double num10 = num7 + landingWidth;
				double num11 = Math.Max(num3 + 100.0, width - num5);
				double double_9 = num11 + num5;
				double num12 = Math.Max(length, landingWidth + num6 + 100.0);
				double num13 = num10 - num12;
				double double_10 = num11 - num8;
				list.Add((new List<StairPoint3D>
				{
					new StairPoint3D(0.0, 0.0, num9),
					new StairPoint3D(num7, 0.0, double_5),
					new StairPoint3D(num7, num3, double_5),
					new StairPoint3D(0.0, num3, num9)
				}, StairPanelType.Flight));
				list.Add((new List<StairPoint3D>
				{
					new StairPoint3D(num7, 0.0, double_5),
					new StairPoint3D(num10, 0.0, double_5),
					new StairPoint3D(num10, num3, double_5),
					new StairPoint3D(num7, num3, double_5)
				}, StairPanelType.Landing));
				list.Add((new List<StairPoint3D>
				{
					new StairPoint3D(num10 - num4, num3, double_5),
					new StairPoint3D(num10, num3, double_5),
					new StairPoint3D(num10, num11, double_6),
					new StairPoint3D(num10 - num4, num11, double_6)
				}, StairPanelType.Flight));
				list.Add((new List<StairPoint3D>
				{
					new StairPoint3D(num10 - landingWidth, num11, double_6),
					new StairPoint3D(num10, num11, double_6),
					new StairPoint3D(num10, double_9, double_6),
					new StairPoint3D(num10 - landingWidth, double_9, double_6)
				}, StairPanelType.Landing));
				list.Add((new List<StairPoint3D>
				{
					new StairPoint3D(num10 - landingWidth, num11, double_6),
					new StairPoint3D(num10 - landingWidth, double_9, double_6),
					new StairPoint3D(num13 + num6, double_9, double_7),
					new StairPoint3D(num13 + num6, num11, double_7)
				}, StairPanelType.Flight));
				list.Add((new List<StairPoint3D>
				{
					new StairPoint3D(num13, num11, double_7),
					new StairPoint3D(num13 + num6, num11, double_7),
					new StairPoint3D(num13 + num6, double_9, double_7),
					new StairPoint3D(num13, double_9, double_7)
				}, StairPanelType.Landing));
				list.Add((new List<StairPoint3D>
				{
					new StairPoint3D(num13, num11, double_7),
					new StairPoint3D(num13 + num6, num11, double_7),
					new StairPoint3D(num13 + num6, double_10, double_8),
					new StairPoint3D(num13, double_10, double_8)
				}, StairPanelType.Flight));
				list2.Add((new StairPoint3D(0.0, 0.0, num9), "1"));
				list2.Add((new StairPoint3D(num10, 0.0, double_5), "2"));
				list2.Add((new StairPoint3D(num10, double_9, double_6), "3"));
				list2.Add((new StairPoint3D(num13, double_9, double_7), "4"));
				list2.Add((new StairPoint3D(num13, double_10, double_8), "5"));
			}
		}
		else
		{
			double double_11 = num9 + landing1Height;
			double double_12 = num9 + height;
			list.Add((new List<StairPoint3D>
			{
				new StairPoint3D(0.0, 0.0, num9),
				new StairPoint3D(length - landingWidth, 0.0, double_11),
				new StairPoint3D(length - landingWidth, num3, double_11),
				new StairPoint3D(0.0, num3, num9)
			}, StairPanelType.Flight));
			list.Add((new List<StairPoint3D>
			{
				new StairPoint3D(length - landingWidth, 0.0, double_11),
				new StairPoint3D(length, 0.0, double_11),
				new StairPoint3D(length, width, double_11),
				new StairPoint3D(length - landingWidth, width, double_11)
			}, StairPanelType.Landing));
			list.Add((new List<StairPoint3D>
			{
				new StairPoint3D(length - landingWidth, width - num4, double_11),
				new StairPoint3D(0.0, width - num4, double_12),
				new StairPoint3D(0.0, width, double_12),
				new StairPoint3D(length - landingWidth, width, double_11)
			}, StairPanelType.Flight));
			list2.Add((new StairPoint3D(0.0, 0.0, num9), "1"));
			list2.Add((new StairPoint3D(length, 0.0, double_11), "2"));
			list2.Add((new StairPoint3D(length, width, double_11), "3"));
		}
		int activeCase = stairAnalyticalLayout.ActiveCase;
		foreach (var item2 in list)
		{
			StairPanel stairPanel = new StairPanel
			{
				Type = item2.Item2
			};
			foreach (StairPoint3D item3 in item2.Item1)
			{
				stairPanel.Points.Add(TNejZc4jWrF(item3, activeCase, length, width));
			}
			stairAnalyticalLayout.Panels.Add(stairPanel);
		}
		foreach (var item4 in list2)
		{
			stairAnalyticalLayout.BoundaryMarkers.Add((TNejZc4jWrF(item4.Item1, activeCase, length, width), item4.Item2));
		}
		List<(StairPoint3D, StairPoint3D, StairLineType)> list3 = new List<(StairPoint3D, StairPoint3D, StairLineType)>();
		if (!IsTwoFlightMode)
		{
			if (!IsFourFlightMode)
			{
				double double_13 = num9 + landing1Height;
				double double_14 = num9 + landing2Height;
				StairPoint3D bBsKMWj3VEBtMJS8gHa6 = new StairPoint3D(length, 0.0, double_13);
				StairPoint3D bBsKMWj3VEBtMJS8gHa7 = new StairPoint3D(length, num3, double_13);
				StairPoint3D bBsKMWj3VEBtMJS8gHa8 = new StairPoint3D(length, width - num5, double_14);
				StairPoint3D bBsKMWj3VEBtMJS8gHa9 = new StairPoint3D(length, width, double_14);
				if (IsDrawBeams)
				{
					list3.Add((bBsKMWj3VEBtMJS8gHa6, bBsKMWj3VEBtMJS8gHa7, StairLineType.Beam));
					list3.Add((bBsKMWj3VEBtMJS8gHa8, bBsKMWj3VEBtMJS8gHa9, StairLineType.Beam));
				}
				if (IsDrawColumns)
				{
					list3.Add((new StairPoint3D(bBsKMWj3VEBtMJS8gHa6.X, bBsKMWj3VEBtMJS8gHa6.Y, num9), bBsKMWj3VEBtMJS8gHa6, StairLineType.Column));
					list3.Add((new StairPoint3D(bBsKMWj3VEBtMJS8gHa9.X, bBsKMWj3VEBtMJS8gHa9.Y, num9), bBsKMWj3VEBtMJS8gHa9, StairLineType.Column));
				}
				if (IsDrawFlightBeams)
				{
					list3.Add((bBsKMWj3VEBtMJS8gHa7, bBsKMWj3VEBtMJS8gHa8, StairLineType.FlightBeam));
				}
			}
			else
			{
				double double_15 = num9 + landing1Height;
				double double_16 = num9 + landing2Height;
				double double_17 = num9 + num;
				double num14 = num7 + landingWidth;
				double num15 = Math.Max(num3 + 100.0, width - num5);
				double double_18 = num15 + num5;
				double num16 = Math.Max(length, landingWidth + num6 + 100.0);
				double num17 = num14 - num16;
				StairPoint3D bBsKMWj3VEBtMJS8gHa10 = new StairPoint3D(num14, 0.0, double_15);
				StairPoint3D bBsKMWj3VEBtMJS8gHa11 = new StairPoint3D(num14, num3, double_15);
				StairPoint3D bBsKMWj3VEBtMJS8gHa12 = new StairPoint3D(num14, num15, double_16);
				StairPoint3D bBsKMWj3VEBtMJS8gHa13 = new StairPoint3D(num14, double_18, double_16);
				StairPoint3D bBsKMWj3VEBtMJS8gHa14 = new StairPoint3D(num17 + num6, double_18, double_17);
				StairPoint3D bBsKMWj3VEBtMJS8gHa15 = new StairPoint3D(num17, double_18, double_17);
				if (IsDrawBeams)
				{
					list3.Add((bBsKMWj3VEBtMJS8gHa10, bBsKMWj3VEBtMJS8gHa11, StairLineType.Beam));
					list3.Add((bBsKMWj3VEBtMJS8gHa12, bBsKMWj3VEBtMJS8gHa13, StairLineType.Beam));
					list3.Add((bBsKMWj3VEBtMJS8gHa14, bBsKMWj3VEBtMJS8gHa15, StairLineType.Beam));
				}
				if (IsDrawColumns)
				{
					list3.Add((new StairPoint3D(bBsKMWj3VEBtMJS8gHa10.X, bBsKMWj3VEBtMJS8gHa10.Y, num9), bBsKMWj3VEBtMJS8gHa10, StairLineType.Column));
					list3.Add((new StairPoint3D(bBsKMWj3VEBtMJS8gHa13.X, bBsKMWj3VEBtMJS8gHa13.Y, num9), bBsKMWj3VEBtMJS8gHa13, StairLineType.Column));
					list3.Add((new StairPoint3D(bBsKMWj3VEBtMJS8gHa15.X, bBsKMWj3VEBtMJS8gHa15.Y, num9), bBsKMWj3VEBtMJS8gHa15, StairLineType.Column));
				}
				if (IsDrawFlightBeams)
				{
					list3.Add((bBsKMWj3VEBtMJS8gHa11, bBsKMWj3VEBtMJS8gHa12, StairLineType.FlightBeam));
					list3.Add((new StairPoint3D(num14 - landingWidth, double_18, double_16), bBsKMWj3VEBtMJS8gHa14, StairLineType.FlightBeam));
				}
			}
		}
		else
		{
			double double_19 = num9 + landing1Height;
			StairPoint3D bBsKMWj3VEBtMJS8gHa16 = new StairPoint3D(length, 0.0, double_19);
			StairPoint3D bBsKMWj3VEBtMJS8gHa17 = new StairPoint3D(length, width, double_19);
			if (IsDrawBeams)
			{
				list3.Add((bBsKMWj3VEBtMJS8gHa16, bBsKMWj3VEBtMJS8gHa17, StairLineType.Beam));
			}
			if (IsDrawColumns)
			{
				list3.Add((new StairPoint3D(bBsKMWj3VEBtMJS8gHa16.X, bBsKMWj3VEBtMJS8gHa16.Y, num9), bBsKMWj3VEBtMJS8gHa16, StairLineType.Column));
				list3.Add((new StairPoint3D(bBsKMWj3VEBtMJS8gHa17.X, bBsKMWj3VEBtMJS8gHa17.Y, num9), bBsKMWj3VEBtMJS8gHa17, StairLineType.Column));
			}
			if (IsDrawFlightBeams)
			{
				list3.Add((new StairPoint3D(0.0, 0.0, num9), new StairPoint3D(length - landingWidth, 0.0, double_19), StairLineType.FlightBeam));
				list3.Add((new StairPoint3D(length - landingWidth, width, double_19), new StairPoint3D(0.0, width, num9 + height), StairLineType.FlightBeam));
			}
		}
		foreach (var item5 in list3)
		{
			StairLine item = new StairLine
			{
				P1 = TNejZc4jWrF(item5.Item1, activeCase, length, width),
				P2 = TNejZc4jWrF(item5.Item2, activeCase, length, width),
				Type = item5.Item3
			};
			stairAnalyticalLayout.Lines.Add(item);
		}
		return stairAnalyticalLayout;
	}

	public StairPoint3D TNejZc4jWrF(StairPoint3D stairPoint3D_0, int int_0, double double_22, double double_23)
	{
		double x = stairPoint3D_0.X;
		double y = stairPoint3D_0.Y;
		double num = x;
		double num2 = y;
		switch (int_0)
		{
		case 8:
			num = double_23 - y;
			num2 = double_22 - x;
			break;
		case 7:
			num = y;
			num2 = double_22 - x;
			break;
		case 5:
			num = y;
			num2 = x;
			break;
		case 4:
			num = double_22 - x;
			num2 = double_23 - y;
			break;
		case 3:
			num = double_22 - x;
			num2 = y;
			break;
		case 6:
			num = double_23 - y;
			num2 = x;
			break;
		case 1:
			num = x;
			num2 = y;
			break;
		default:
			num = x;
			num2 = y;
			break;
		case 2:
			num = x;
			num2 = double_23 - y;
			break;
		}
		double num3 = 0.0;
		double num4 = 0.0;
		switch (int_0)
		{
		case 8:
			num3 = double_23;
			num4 = double_22;
			break;
		default:
			num3 = 0.0;
			num4 = 0.0;
			break;
		case 2:
			num3 = 0.0;
			num4 = double_23;
			break;
		case 5:
			num3 = 0.0;
			num4 = 0.0;
			break;
		case 1:
			num3 = 0.0;
			num4 = 0.0;
			break;
		case 7:
			num3 = 0.0;
			num4 = double_22;
			break;
		case 4:
			num3 = double_22;
			num4 = double_23;
			break;
		case 3:
			num3 = double_22;
			num4 = 0.0;
			break;
		case 6:
			num3 = double_23;
			num4 = 0.0;
			break;
		}
		return new StairPoint3D(num - num3, num2 - num4, stairPoint3D_0.Z);
	}

	[CompilerGenerated]
	private void F0HjZTDSrvE(object object_2)
	{
		aN4j3djZNaU("Chọn 2 điểm đo Chiều dài (L)", (double double_22) =>
		{
			Length = double_22;
		});
	}

	[CompilerGenerated]
	private void N4MjZ3a1xDu(double double_22)
	{
		Length = double_22;
	}

	[CompilerGenerated]
	private void BDUjZZy0kr4(object object_2)
	{
		aN4j3djZNaU("Chọn 2 điểm đo Chiều rộng (W)", (double double_22) =>
		{
			Width = double_22;
		});
	}

	[CompilerGenerated]
	private void CYYjZPg6PvE(double double_22)
	{
		Width = double_22;
	}

	[CompilerGenerated]
	private void is9jZRPTLYp(object object_2)
	{
		aN4j3djZNaU("Chọn 2 điểm đo Chiều cao (H)", (double double_22) =>
		{
			Height = double_22;
		});
	}

	[CompilerGenerated]
	private void ddXjZJsHeCI(double double_22)
	{
		Height = double_22;
	}

	[CompilerGenerated]
	private void xsZjZDrBP20(object object_2)
	{
		aN4j3djZNaU("Chọn 2 điểm đo Bề rộng chiếu nghỉ", (double double_22) =>
		{
			LandingWidth = double_22;
		});
	}

	[CompilerGenerated]
	private void BhajZbFVr3T(double double_22)
	{
		LandingWidth = double_22;
	}

	[CompilerGenerated]
	private void QexjZvkuQvQ(object object_2)
	{
		VCrj3pe9ZRl("Chọn 2 điểm đo Cao độ Chiếu nghỉ 1", (double double_22) =>
		{
			Landing1Height = double_22;
		});
	}

	[CompilerGenerated]
	private void HSajZB1epBC(double double_22)
	{
		Landing1Height = double_22;
	}

	[CompilerGenerated]
	private void CVnjZG8cnY5(object object_2)
	{
		VCrj3pe9ZRl("Chọn 2 điểm đo Cao độ Chiếu nghỉ 2", (double double_22) =>
		{
			Landing2Height = double_22;
		});
	}

	[CompilerGenerated]
	private void NCjjZhdidoe(double double_22)
	{
		Landing2Height = double_22;
	}

	[CompilerGenerated]
	private void IDSjZwoHO3V(object object_2)
	{
		VCrj3pe9ZRl("Chọn 2 điểm đo Cao độ Chiếu nghỉ 3", (double double_22) =>
		{
			Landing3Height = double_22;
		});
	}

	[CompilerGenerated]
	private void gkmjZQEcnXF(double double_22)
	{
		Landing3Height = double_22;
	}

	[CompilerGenerated]
	private void DGqjZ69f2Kw(object object_2)
	{
		aN4j3djZNaU("Chọn 2 điểm đo Chiều dài vế 1 (Lv1)", (double double_22) =>
		{
			Flight1Length = double_22;
		});
	}

	[CompilerGenerated]
	private void WrdjZruhPKu(double double_22)
	{
		Flight1Length = double_22;
	}

	[CompilerGenerated]
	private void ypcjZXKV90S(object object_2)
	{
		aN4j3djZNaU("Chọn 2 điểm đo Chiều dài vế 4 (Lv4)", (double double_22) =>
		{
			Flight4Length = double_22;
		});
	}

	[CompilerGenerated]
	private void eocjZ0L8NHo(double double_22)
	{
		Flight4Length = double_22;
	}

	[CompilerGenerated]
	private void RbJjZ2BRt7M(object object_2)
	{
		aN4j3djZNaU("Chọn 2 điểm đo Khoảng cách a1", (double double_22) =>
		{
			DistanceA1 = double_22;
		});
	}

	[CompilerGenerated]
	private void dGSjZf1IBR5(double double_22)
	{
		DistanceA1 = double_22;
	}

	[CompilerGenerated]
	private void tY4jZIJau0b(object object_2)
	{
		aN4j3djZNaU("Chọn 2 điểm đo Khoảng cách a2", (double double_22) =>
		{
			DistanceA2 = double_22;
		});
	}

	[CompilerGenerated]
	private void YeJjZy9s1GM(double double_22)
	{
		DistanceA2 = double_22;
	}

	[CompilerGenerated]
	private void SAsjZS1OstR(object object_2)
	{
		aN4j3djZNaU("Chọn 2 điểm đo Bề rộng vế 1 (bw1)", (double double_22) =>
		{
			Flight1Width = double_22;
		});
	}

	[CompilerGenerated]
	private void vZkjZWRH0B8(double double_22)
	{
		Flight1Width = double_22;
	}

	[CompilerGenerated]
	private void B1HjZ8DhyaF(object object_2)
	{
		aN4j3djZNaU("Chọn 2 điểm đo Bề rộng vế 2 (bw2)", (double double_22) =>
		{
			Flight2Width = double_22;
		});
	}

	[CompilerGenerated]
	private void lT0jZ5v1kIh(double double_22)
	{
		Flight2Width = double_22;
	}

	[CompilerGenerated]
	private void NM5jZuseJ2u(object object_2)
	{
		aN4j3djZNaU("Chọn 2 điểm đo Bề rộng vế 3 (bw3)", (double double_22) =>
		{
			Flight3Width = double_22;
		});
	}

	[CompilerGenerated]
	private void zZrjZ1mlhpr(double double_22)
	{
		Flight3Width = double_22;
	}

	[CompilerGenerated]
	private void ssnjZ7IOurF(object object_2)
	{
		aN4j3djZNaU("Chọn 2 điểm đo Bề rộng vế 4 (bw4)", (double double_22) =>
		{
			Flight4Width = double_22;
		});
	}

	[CompilerGenerated]
	private void Mg9jZO0mF4H(double double_22)
	{
		Flight4Width = double_22;
	}

	[CompilerGenerated]
	private void qnfjZqkdIaj(UIApplication uiapplication_0)
	{
		UIDocument activeUIDocument = uiapplication_0.ActiveUIDocument;
		eqLj3FVOBXT();
		try
		{
			XYZ VS2BNy4HEYK = VEvj3YfGQL8(activeUIDocument, "Chọn một nút/điểm trên mô hình Sơ đồ tính (Analytical Model) để làm điểm chèn (Markpoint)");
			if (VS2BNy4HEYK != null)
			{
				JVsjZYpvp7X.BeginInvoke((Delegate)(Action)(() =>
				{
					Markpoint = VS2BNy4HEYK;
					StatusText = "Đã chọn điểm chèn từ Analytical Model";
					ShowAction?.Invoke();
				}), Array.Empty<object>());
				return;
			}
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
		}
		JVsjZYpvp7X.BeginInvoke((Delegate)(Action)(() =>
		{
			StatusText = "Hủy chọn điểm chèn";
			ShowAction?.Invoke();
		}), Array.Empty<object>());
	}

	[CompilerGenerated]
	private void XoBjZg4v0YH()
	{
		StatusText = "Hủy chọn điểm chèn";
		ShowAction?.Invoke();
	}

	[CompilerGenerated]
	private void RHYjZawSQNg(UIApplication uiapplication_0)
	{
		UIDocument activeUIDocument = uiapplication_0.ActiveUIDocument;
		Document document = activeUIDocument.Document;
		KfQjZoA2g5G = activeUIDocument;
		S8kjZk4DYdF = document;
		try
		{
			AnalyticalStairsLogger.VZ8jR5rb52S("ExecuteApply: Started handler action");
			StatusText = "Đang dựng sơ đồ tính cầu thang và gán tải trọng...";
			List<ElementId> list = sU7jZLb9Aqx(document);
			StatusText = $"Hoàn thành dựng cầu thang và gán tải ({list.Count} phần tử)!";
			MessageBox.Show($"Khởi tạo Sơ đồ tính Cầu thang và gán tải trọng vào Revit hoàn tất!\n\n- Tải vế thang: DL = {EffectiveDeadLoadFlight:F2} kN/m², LL = {EffectiveLiveLoad:F2} kN/m²\n- Tải chiếu nghỉ: DL = {EffectiveDeadLoadLanding:F2} kN/m², LL = {EffectiveLiveLoad:F2} kN/m²", "Thành công", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			AnalyticalStairsLogger.VZ8jR5rb52S("ExecuteApply: Finished successfully");
		}
		catch (Exception ex)
		{
			AnalyticalStairsLogger.vTpjRue2sOg("ExecuteApply", ex);
			try
			{
				StatusText = "Lỗi: " + ex.Message;
			}
			catch
			{
			}
			try
			{
				MessageBox.Show("Lỗi trong quá trình tạo phần tử: " + ex.Message + "\n" + ex.StackTrace, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
			}
			catch
			{
			}
		}
	}

	[CompilerGenerated]
	private void xG0jZKTwPml(UIApplication uiapplication_0)
	{
		UIDocument activeUIDocument = uiapplication_0.ActiveUIDocument;
		Document document = activeUIDocument.Document;
		KfQjZoA2g5G = activeUIDocument;
		S8kjZk4DYdF = document;
		try
		{
			List<ElementId> icollection_ = WTwjZCXDb8S(document);
			AnalyticalExportService rVhMkIjTE5TjYS9Aqbg3 = new AnalyticalExportService(document);
			double double_ = (UseFactoredLoad ? DeadLoadFactor : 1.0);
			double double_2 = ((!UseFactoredLoad) ? 1.0 : LiveLoadFactor);
			double height = Height;
			StairMaterialItem selectedMaterial = SelectedMaterial;
			object obj;
			if (selectedMaterial == null)
			{
				obj = null;
			}
			else
			{
				obj = selectedMaterial.MaterialName;
				if (obj != null)
				{
					goto IL_0070;
				}
			}
			obj = "B25";
			goto IL_0070;
			IL_00a1:
			StairLoadCaseItem selectedLiveLoadCase = SelectedLiveLoadCase;
			object obj2;
			if (selectedLiveLoadCase == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = selectedLiveLoadCase.LoadCaseName;
				if (obj2 != null)
				{
					goto IL_00b6;
				}
			}
			obj2 = "LL1";
			goto IL_00b6;
			IL_00b6:
			double deadLoadFlight;
			double deadLoadLanding;
			double liveLoad;
			object obj3;
			EtabsExportData etabsExportData_ = rVhMkIjTE5TjYS9Aqbg3.Nv0jTADU9ok(icollection_, height, (string)obj, deadLoadFlight, deadLoadLanding, liveLoad, double_, double_2, (string)obj3, (string)obj2);
			EtabsExportResult etabsExportResult = rVhMkIjTE5TjYS9Aqbg3.lCrjTFE5Cma(etabsExportData_, IsExportAppendMode);
			if (!etabsExportResult.Success)
			{
				string text = ((etabsExportResult.Errors.Count <= 0) ? "Không rõ nguyên nhân." : string.Join("\n", etabsExportResult.Errors));
				StatusText = "Xuất ETABS thất bại: " + text;
				MessageBox.Show("Xuất ETABS thất bại:\n" + text, "Lỗi Xuất ETABS", MessageBoxButton.OK, MessageBoxImage.Hand);
				return;
			}
			StatusText = $"Xuất ETABS thành công ({etabsExportResult.AreaCount} bản, {etabsExportResult.FrameCount} thanh, {etabsExportResult.LoadAssignCount} tải)!";
			MessageBox.Show($"Xuất Sơ đồ tính Cầu thang sang ETABS thành công!\n\n- Chế độ: {((!IsExportAppendMode) ? "Tạo mô hình mới" : "Ghép vào mô hình đang mở")}\n- Bản thang & Chiếu nghỉ (Shell): {etabsExportResult.AreaCount}\n- Dầm & Cột (Frame): {etabsExportResult.FrameCount}\n- Bản ghi tải trọng phân bố (AreaLoad): {etabsExportResult.LoadAssignCount}", "Xuất ETABS Thành Công", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			return;
			IL_0070:
			deadLoadFlight = DeadLoadFlight;
			deadLoadLanding = DeadLoadLanding;
			liveLoad = LiveLoad;
			StairLoadCaseItem selectedDeadLoadCase = SelectedDeadLoadCase;
			if (selectedDeadLoadCase != null)
			{
				obj3 = selectedDeadLoadCase.LoadCaseName;
				if (obj3 != null)
				{
					goto IL_00a1;
				}
			}
			else
			{
				obj3 = null;
			}
			obj3 = "DL1";
			goto IL_00a1;
		}
		catch (Exception ex)
		{
			AnalyticalStairsLogger.vTpjRue2sOg("ExecuteExportEtabs", ex);
			try
			{
				StatusText = "Lỗi xuất ETABS: " + ex.Message;
			}
			catch
			{
			}
			try
			{
				MessageBox.Show("Lỗi khi xuất sang ETABS: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
			}
			catch
			{
			}
		}
	}

	[CompilerGenerated]
	private void gynjZEoh0eB(UIApplication uiapplication_0)
	{
		UIDocument activeUIDocument = uiapplication_0.ActiveUIDocument;
		Document document = activeUIDocument.Document;
		KfQjZoA2g5G = activeUIDocument;
		S8kjZk4DYdF = document;
		try
		{
			List<ElementId> icollection_ = WTwjZCXDb8S(document);
			AnalyticalExportService rVhMkIjTE5TjYS9Aqbg3 = new AnalyticalExportService(document);
			double double_ = ((!UseFactoredLoad) ? 1.0 : DeadLoadFactor);
			double double_2 = ((!UseFactoredLoad) ? 1.0 : LiveLoadFactor);
			double height = Height;
			StairMaterialItem selectedMaterial = SelectedMaterial;
			object obj;
			if (selectedMaterial == null)
			{
				obj = null;
			}
			else
			{
				obj = selectedMaterial.MaterialName;
				if (obj != null)
				{
					goto IL_006d;
				}
			}
			obj = "B25";
			goto IL_006d;
			IL_0098:
			StairLoadCaseItem selectedLiveLoadCase = SelectedLiveLoadCase;
			object obj2;
			if (selectedLiveLoadCase != null)
			{
				obj2 = selectedLiveLoadCase.LoadCaseName;
				if (obj2 != null)
				{
					goto IL_00af;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = "LL1";
			goto IL_00af;
			IL_00af:
			double deadLoadFlight;
			double deadLoadLanding;
			double liveLoad;
			object obj3;
			EtabsExportData etabsExportData_ = rVhMkIjTE5TjYS9Aqbg3.Nv0jTADU9ok(icollection_, height, (string)obj, deadLoadFlight, deadLoadLanding, liveLoad, double_, double_2, (string)obj3, (string)obj2);
			RobotExportResult ltCFZqm5lkxwREvoOm11 = rVhMkIjTE5TjYS9Aqbg3.WBbjTYlkJV0(etabsExportData_, IsExportAppendMode, icollection_);
			if (ltCFZqm5lkxwREvoOm11.Success)
			{
				StatusText = $"Xuất Robot thành công ({ltCFZqm5lkxwREvoOm11.PanelCount} tấm, {ltCFZqm5lkxwREvoOm11.BarCount} thanh, {ltCFZqm5lkxwREvoOm11.LoadRecordCount} tải)!";
				MessageBox.Show(ltCFZqm5lkxwREvoOm11.JdYm59LCSL0(), "Xuất Robot Thành Công", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
			else
			{
				StatusText = "Xuất Robot có lỗi. Xem chi tiết thông báo.";
				MessageBox.Show(ltCFZqm5lkxwREvoOm11.JdYm59LCSL0(), "Kết Quả Xuất Robot", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
			return;
			IL_006d:
			deadLoadFlight = DeadLoadFlight;
			deadLoadLanding = DeadLoadLanding;
			liveLoad = LiveLoad;
			StairLoadCaseItem selectedDeadLoadCase = SelectedDeadLoadCase;
			if (selectedDeadLoadCase == null)
			{
				obj3 = null;
			}
			else
			{
				obj3 = selectedDeadLoadCase.LoadCaseName;
				if (obj3 != null)
				{
					goto IL_0098;
				}
			}
			obj3 = "DL1";
			goto IL_0098;
		}
		catch (Exception ex)
		{
			AnalyticalStairsLogger.vTpjRue2sOg("ExecuteExportRobot", ex);
			try
			{
				StatusText = "Lỗi xuất Robot: " + ex.Message;
			}
			catch
			{
			}
			try
			{
				MessageBox.Show("Lỗi khi xuất sang Robot Structural Analysis: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
			}
			catch
			{
			}
		}
	}

	internal static bool Arilsx6fTTg6QZyoKTdn()
	{
		return Q5Whf96fcdFtgCpnQikU == null;
	}
}
