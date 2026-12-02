using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Input;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;
using HtStructural.Addin.Features.Rebar.Beam.DamGayKhuc2D;
using HtStructural.Addin.Features.Rebar.Beam.Main;

namespace HtStructural.Addin.Features.Rebar.Beam.DamGayKhuc2D.Models;

public class PolylineBeam2DViewModel : PolylineBeamObservableBase
{
	private readonly PolylineBeam2DExternalHandler HoheZwFnd8U;

	private readonly ExternalEvent AjreZQIJpKB;

	[CompilerGenerated]
	private Action<PolylineBeamDrawingPage, bool> KgBeZ6rao7u;

	[CompilerGenerated]
	private readonly ObservableCollection<PolylineBeamModel> D8OeZrpyw8w = new ObservableCollection<PolylineBeamModel>();

	[CompilerGenerated]
	private readonly ObservableCollection<TitleBlockOption> CT3eZXkmtfb = new ObservableCollection<TitleBlockOption>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> sR4eZ05w8K1 = new ObservableCollection<string> { "Auto Fit", "TL 1:20", "TL 1:25", "TL 1:30", "TL 1:35", "TL 1:40", "TL 1:50" };

	[CompilerGenerated]
	private readonly ObservableCollection<string> NNAeZ2SOgad = new ObservableCollection<string> { "TL 1:15", "TL 1:20", "TL 1:25" };

	[CompilerGenerated]
	private readonly List<DamGayKhuc2DLabeledOption<PolylineBeamSectionCutMode>> CtqeZfMrAXb = new List<DamGayKhuc2DLabeledOption<PolylineBeamSectionCutMode>>
	{
		new DamGayKhuc2DLabeledOption<PolylineBeamSectionCutMode>
		{
			Value = PolylineBeamSectionCutMode.SupportAndMidPerSegment,
			Label = "Gối + Nhịp (Tự gộp trùng)"
		},
		new DamGayKhuc2DLabeledOption<PolylineBeamSectionCutMode>
		{
			Value = PolylineBeamSectionCutMode.ThreePerSegment,
			Label = "Gối - Nhịp - Gối (Tự gộp)"
		},
		new DamGayKhuc2DLabeledOption<PolylineBeamSectionCutMode>
		{
			Value = PolylineBeamSectionCutMode.OnePerSegment,
			Label = "1 MC/đoạn (Giữa nhịp)"
		}
	};

	[CompilerGenerated]
	private readonly List<int> t4WeZI1cW9v = new List<int>
	{
		6, 8, 10, 12, 14, 16, 18, 20, 22, 25,
		28, 32
	};

	[CompilerGenerated]
	private readonly List<int> qdTeZy2Q90N = new List<int> { 0, 1, 2, 3, 4, 5, 6, 8 };

	[CompilerGenerated]
	private readonly List<int> EhneZS9qifP = new List<int> { 2, 3, 4, 6 };

	[CompilerGenerated]
	private readonly List<DamGayKhuc2DLabeledOption<PolylineBeamStirrupMode>> EOgeZWsC2m7 = new List<DamGayKhuc2DLabeledOption<PolylineBeamStirrupMode>>
	{
		new DamGayKhuc2DLabeledOption<PolylineBeamStirrupMode>
		{
			Value = PolylineBeamStirrupMode.ThreeZone,
			Label = "3 vùng (L/4)"
		},
		new DamGayKhuc2DLabeledOption<PolylineBeamStirrupMode>
		{
			Value = PolylineBeamStirrupMode.Uniform,
			Label = "Rải đều"
		}
	};

	[CompilerGenerated]
	private readonly List<DamGayKhuc2DLabeledOption<PolylineBeamSupportKind>> zrTeZ8HvdL7 = new List<DamGayKhuc2DLabeledOption<PolylineBeamSupportKind>>
	{
		new DamGayKhuc2DLabeledOption<PolylineBeamSupportKind>
		{
			Value = PolylineBeamSupportKind.Column,
			Label = "Gối Cột dưới"
		},
		new DamGayKhuc2DLabeledOption<PolylineBeamSupportKind>
		{
			Value = PolylineBeamSupportKind.ColumnThrough,
			Label = "Cột xuyên tầng"
		},
		new DamGayKhuc2DLabeledOption<PolylineBeamSupportKind>
		{
			Value = PolylineBeamSupportKind.ColumnAbove,
			Label = "Cột / Trụ trên"
		},
		new DamGayKhuc2DLabeledOption<PolylineBeamSupportKind>
		{
			Value = PolylineBeamSupportKind.Beam,
			Label = "Gối Dầm dưới"
		},
		new DamGayKhuc2DLabeledOption<PolylineBeamSupportKind>
		{
			Value = PolylineBeamSupportKind.BeamAbove,
			Label = "Gối Dầm trên"
		},
		new DamGayKhuc2DLabeledOption<PolylineBeamSupportKind>
		{
			Value = PolylineBeamSupportKind.Wall,
			Label = "Gối Vách dưới"
		},
		new DamGayKhuc2DLabeledOption<PolylineBeamSupportKind>
		{
			Value = PolylineBeamSupportKind.WallThrough,
			Label = "Vách xuyên tầng"
		},
		new DamGayKhuc2DLabeledOption<PolylineBeamSupportKind>
		{
			Value = PolylineBeamSupportKind.FreeKnee,
			Label = "Nút gãy tự do"
		}
	};

	[CompilerGenerated]
	private readonly List<DamGayKhuc2DLabeledOption<KinkNodeRule>> w5beZ56DK2E = new List<DamGayKhuc2DLabeledOption<KinkNodeRule>>
	{
		new DamGayKhuc2DLabeledOption<KinkNodeRule>
		{
			Value = KinkNodeRule.AutoTcvn,
			Label = "Tự động TCVN"
		},
		new DamGayKhuc2DLabeledOption<KinkNodeRule>
		{
			Value = KinkNodeRule.ContinuousBend,
			Label = "Uốn liền mạch"
		},
		new DamGayKhuc2DLabeledOption<KinkNodeRule>
		{
			Value = KinkNodeRule.CrossAnchorage,
			Label = "Tách đan chéo Lan"
		},
		new DamGayKhuc2DLabeledOption<KinkNodeRule>
		{
			Value = KinkNodeRule.HookAnchorage,
			Label = "Tách & bẻ móc neo"
		}
	};

	private PolylineBeamModel tnneZulm9Mh;

	private PolylineBeamSegment ysNeZ1U6yL1;

	private PolylineBeamNode uX5eZ7cYVPi;

	private TitleBlockOption QfieZOEnKcO;

	private string aBueZqgiGsU = "Auto Fit";

	private string wabeZgAwQWU = "TL 1:20";

	private string NySeZamYnh1 = "Sẵn sàng. Chọn mẫu dầm hoặc Pick biên dạng 2D / Dầm 3D từ Revit.";

	[CompilerGenerated]
	private PolylineBeamDrawingPage hJieZK7KpCR;

	[CompilerGenerated]
	private readonly RebarScheduleViewModel vP2eZEwkQ6I = new RebarScheduleViewModel("BẢNG THỐNG KÊ CỐT THÉP DẦM GÃY KHÚC / THANG 2D", "TỔNG CỘNG KHỐI LƯỢNG THÉP", "ThongKeThepDamGayKhuc_2D.xlsx");

	private int dvDeZ4QBb0U;

	[CompilerGenerated]
	private readonly ICommand VqqeZoBsgPy;

	[CompilerGenerated]
	private readonly ICommand CcQeZkeM2Un;

	[CompilerGenerated]
	private readonly ICommand msKeZA8kbQN;

	[CompilerGenerated]
	private readonly ICommand kSteZFJCGFv;

	[CompilerGenerated]
	private readonly ICommand qKceZYkk9EI;

	[CompilerGenerated]
	private readonly ICommand k1JeZdvdKSv;

	[CompilerGenerated]
	private readonly ICommand lOFeZpWwIEQ;

	[CompilerGenerated]
	private readonly ICommand uF9eZtI8m6y;

	[CompilerGenerated]
	private readonly ICommand pbveZzcTJBa;

	[CompilerGenerated]
	private readonly ICommand lS6ePVrTGPn;

	[CompilerGenerated]
	private readonly ICommand vvOePnl7fo5;

	[CompilerGenerated]
	private readonly ICommand AnGePs7oxMH;

	[CompilerGenerated]
	private readonly ICommand hgeePHWA8Dc;

	[CompilerGenerated]
	private readonly ICommand nmEePUhmF7J;

	[CompilerGenerated]
	private readonly ICommand mCEePLXFtik;

	[CompilerGenerated]
	private readonly ICommand fmwePCSOC5W;

	[CompilerGenerated]
	private readonly ICommand ISQePi0G5Ie;

	private bool O0HePe4Rahq;

	private bool UdtePlQNMmp;

	internal static object NrYwWUQxKw8Wc0Qm3Ee9;

	public ObservableCollection<PolylineBeamModel> BeamGroups
	{
		[CompilerGenerated]
		get
		{
			return D8OeZrpyw8w;
		}
	}

	public ObservableCollection<TitleBlockOption> AvailableTitleBlocks
	{
		[CompilerGenerated]
		get
		{
			return CT3eZXkmtfb;
		}
	}

	public ObservableCollection<string> ScaleOptions
	{
		[CompilerGenerated]
		get
		{
			return sR4eZ05w8K1;
		}
	}

	public ObservableCollection<string> McnScaleOptions
	{
		[CompilerGenerated]
		get
		{
			return NNAeZ2SOgad;
		}
	}

	public List<DamGayKhuc2DLabeledOption<PolylineBeamSectionCutMode>> SectionCutModeOptions
	{
		[CompilerGenerated]
		get
		{
			return CtqeZfMrAXb;
		}
	}

	public List<int> DiameterOptions
	{
		[CompilerGenerated]
		get
		{
			return t4WeZI1cW9v;
		}
	}

	public List<int> BarCountOptions
	{
		[CompilerGenerated]
		get
		{
			return qdTeZy2Q90N;
		}
	}

	public List<int> StirrupLegsOptions
	{
		[CompilerGenerated]
		get
		{
			return EhneZS9qifP;
		}
	}

	public List<DamGayKhuc2DLabeledOption<PolylineBeamStirrupMode>> StirrupModeOptions
	{
		[CompilerGenerated]
		get
		{
			return EOgeZWsC2m7;
		}
	}

	public List<DamGayKhuc2DLabeledOption<PolylineBeamSupportKind>> SupportKindOptions
	{
		[CompilerGenerated]
		get
		{
			return zrTeZ8HvdL7;
		}
	}

	public List<DamGayKhuc2DLabeledOption<KinkNodeRule>> NodeRuleOptions
	{
		[CompilerGenerated]
		get
		{
			return w5beZ56DK2E;
		}
	}

	public PolylineBeamModel SelectedGroup
	{
		get
		{
			return tnneZulm9Mh;
		}
		set
		{
			if (tnneZulm9Mh != value)
			{
				if (tnneZulm9Mh != null)
				{
					tnneZulm9Mh.Changed -= ddhe3AfVBor;
				}
				tnneZulm9Mh = value;
				if (tnneZulm9Mh != null)
				{
					tnneZulm9Mh.lOWebxjvO6B();
					tnneZulm9Mh.Changed += ddhe3AfVBor;
					SelectedSegment = tnneZulm9Mh.Segments.FirstOrDefault();
					SelectedNode = tnneZulm9Mh.Nodes.FirstOrDefault();
				}
				M7CeJsXiY0d("SelectedGroup");
				XqRe3FUTcFE(bool_2: true);
			}
		}
	}

	public PolylineBeamSegment SelectedSegment
	{
		get
		{
			return ysNeZ1U6yL1;
		}
		set
		{
			if (ysNeZ1U6yL1 != value)
			{
				ysNeZ1U6yL1 = value;
				M7CeJsXiY0d("SelectedSegment");
			}
		}
	}

	public PolylineBeamNode SelectedNode
	{
		get
		{
			return uX5eZ7cYVPi;
		}
		set
		{
			if (uX5eZ7cYVPi != value)
			{
				uX5eZ7cYVPi = value;
				M7CeJsXiY0d("SelectedNode");
			}
		}
	}

	public TitleBlockOption SelectedTitleBlock
	{
		get
		{
			return QfieZOEnKcO;
		}
		set
		{
			if (QfieZOEnKcO != value)
			{
				QfieZOEnKcO = value;
				M7CeJsXiY0d("SelectedTitleBlock");
				XqRe3FUTcFE(bool_2: true);
			}
		}
	}

	public string SelectedScale
	{
		get
		{
			return aBueZqgiGsU;
		}
		set
		{
			if (aBueZqgiGsU != value && !string.IsNullOrEmpty(value))
			{
				aBueZqgiGsU = value;
				M7CeJsXiY0d("SelectedScale");
				XqRe3FUTcFE(bool_2: true);
			}
		}
	}

	public string SelectedMcnScale
	{
		get
		{
			return wabeZgAwQWU;
		}
		set
		{
			if (wabeZgAwQWU != value && !string.IsNullOrEmpty(value))
			{
				wabeZgAwQWU = value;
				M7CeJsXiY0d("SelectedMcnScale");
				XqRe3FUTcFE(bool_2: false);
			}
		}
	}

	public string StatusText
	{
		get
		{
			return NySeZamYnh1;
		}
		set
		{
			if (NySeZamYnh1 != value)
			{
				NySeZamYnh1 = value;
				M7CeJsXiY0d("StatusText");
			}
		}
	}

	public PolylineBeamDrawingPage CurrentPage
	{
		[CompilerGenerated]
		get
		{
			return hJieZK7KpCR;
		}
		[CompilerGenerated]
		private set
		{
			hJieZK7KpCR = value;
		}
	}

	public RebarScheduleViewModel ScheduleManager
	{
		[CompilerGenerated]
		get
		{
			return vP2eZEwkQ6I;
		}
	}

	public int ActiveMainTabIndex
	{
		get
		{
			return dvDeZ4QBb0U;
		}
		set
		{
			if (dvDeZ4QBb0U != value)
			{
				dvDeZ4QBb0U = value;
				M7CeJsXiY0d("ActiveMainTabIndex");
				if (dvDeZ4QBb0U == 1)
				{
					Y2ye3dYobp5();
				}
			}
		}
	}

	public ICommand ApplyPresetCommand
	{
		[CompilerGenerated]
		get
		{
			return VqqeZoBsgPy;
		}
	}

	public ICommand AddBeamGroupCommand
	{
		[CompilerGenerated]
		get
		{
			return CcQeZkeM2Un;
		}
	}

	public ICommand DeleteBeamGroupCommand
	{
		[CompilerGenerated]
		get
		{
			return msKeZA8kbQN;
		}
	}

	public ICommand AddSegmentCommand
	{
		[CompilerGenerated]
		get
		{
			return kSteZFJCGFv;
		}
	}

	public ICommand RemoveSegmentCommand
	{
		[CompilerGenerated]
		get
		{
			return qKceZYkk9EI;
		}
	}

	public ICommand InvertSlopeCommand
	{
		[CompilerGenerated]
		get
		{
			return k1JeZdvdKSv;
		}
	}

	public ICommand Pick2DContourCommand
	{
		[CompilerGenerated]
		get
		{
			return lOFeZpWwIEQ;
		}
	}

	public ICommand Pick2DPathCommand
	{
		[CompilerGenerated]
		get
		{
			return uF9eZtI8m6y;
		}
	}

	public ICommand Pick3DBeamsCommand
	{
		[CompilerGenerated]
		get
		{
			return pbveZzcTJBa;
		}
	}

	public ICommand FitCanvasCommand
	{
		[CompilerGenerated]
		get
		{
			return lS6ePVrTGPn;
		}
	}

	public ICommand ResetLayoutCommand
	{
		[CompilerGenerated]
		get
		{
			return vvOePnl7fo5;
		}
	}

	public ICommand RefreshTitleBlocksCommand
	{
		[CompilerGenerated]
		get
		{
			return AnGePs7oxMH;
		}
	}

	public ICommand ExportCadCurrentCommand
	{
		[CompilerGenerated]
		get
		{
			return hgeePHWA8Dc;
		}
	}

	public ICommand ExportCadAllCommand
	{
		[CompilerGenerated]
		get
		{
			return nmEePUhmF7J;
		}
	}

	public ICommand CreateRevitSheetCommand
	{
		[CompilerGenerated]
		get
		{
			return mCEePLXFtik;
		}
	}

	public ICommand CreateRevitViewOnlyCommand
	{
		[CompilerGenerated]
		get
		{
			return fmwePCSOC5W;
		}
	}

	public ICommand OpenScheduleTabCommand
	{
		[CompilerGenerated]
		get
		{
			return ISQePi0G5Ie;
		}
	}

	public event Action<PolylineBeamDrawingPage, bool> PageUpdated
	{
		[CompilerGenerated]
		add
		{
			Action<PolylineBeamDrawingPage, bool> action = KgBeZ6rao7u;
			Action<PolylineBeamDrawingPage, bool> action2;
			do
			{
				action2 = action;
				Action<PolylineBeamDrawingPage, bool> value2 = (Action<PolylineBeamDrawingPage, bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref KgBeZ6rao7u, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<PolylineBeamDrawingPage, bool> action = KgBeZ6rao7u;
			Action<PolylineBeamDrawingPage, bool> action2;
			do
			{
				action2 = action;
				Action<PolylineBeamDrawingPage, bool> value2 = (Action<PolylineBeamDrawingPage, bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref KgBeZ6rao7u, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public PolylineBeam2DViewModel(PolylineBeam2DExternalHandler cpg5MHeTwc1PXCJ8HSF5_1, ExternalEvent externalEvent_1)
	{
		HoheZwFnd8U = cpg5MHeTwc1PXCJ8HSF5_1;
		AjreZQIJpKB = externalEvent_1;
		if (HoheZwFnd8U != null)
		{
			HoheZwFnd8U.TitleBlocksLoaded = vZYe3oqVGWo;
			HoheZwFnd8U.PickCompleted = Cq7e3kh7Ctc;
			HoheZwFnd8U.ExportCompleted = (string string_1) =>
			{
				StatusText = string_1;
			};
		}
		ScheduleManager.RefreshFromDrawingRequested = Y2ye3dYobp5;
		ScheduleManager.ExportRevitScheduleRequested = (Window window_0, ScheduleExportRequest scheduleExportRequest_0) =>
		{
			UXme3YdAAxg(scheduleExportRequest_0);
		};
		ScheduleManager.UpdateRevitScheduleSheetsRequested = (Window window_0) =>
		{
			ScheduleManager.ExportRevitScheduleDraftingCommand?.Execute(window_0);
		};
		VqqeZoBsgPy = new BeamRelayCommand((object object_2) =>
		{
			UZXe3zLFTf3(object_2 as string);
		});
		CcQeZkeM2Un = new BeamRelayCommand((object object_2) =>
		{
			sfUeZV7xeAy();
		});
		msKeZA8kbQN = new BeamRelayCommand((object object_2) =>
		{
			OmxeZngjh5v();
		});
		kSteZFJCGFv = new BeamRelayCommand((object object_2) =>
		{
			Wm5eZsdHo3q();
		});
		qKceZYkk9EI = new BeamRelayCommand((object object_2) =>
		{
			jbReZHShnXJ();
		});
		k1JeZdvdKSv = new BeamRelayCommand((object object_2) =>
		{
			u4aeZUtXjav();
		});
		lOFeZpWwIEQ = new BeamRelayCommand((object object_2) =>
		{
			dvreZLMyBA2(PolylineBeam2DRevitAction.Pick2DContour);
		});
		uF9eZtI8m6y = new BeamRelayCommand((object object_2) =>
		{
			dvreZLMyBA2(PolylineBeam2DRevitAction.Pick2DPath);
		});
		pbveZzcTJBa = new BeamRelayCommand((object object_2) =>
		{
			dvreZLMyBA2(PolylineBeam2DRevitAction.Pick3DBeams);
		});
		lS6ePVrTGPn = new BeamRelayCommand((object object_2) =>
		{
			KgBeZ6rao7u?.Invoke(CurrentPage, arg2: true);
		});
		vvOePnl7fo5 = new BeamRelayCommand((object object_2) =>
		{
			SelectedGroup?.mJkebev700B();
		});
		AnGePs7oxMH = new BeamRelayCommand((object object_2) =>
		{
			D83eZCg3dIy(PolylineBeam2DRevitAction.LoadTitleBlocks);
		});
		hgeePHWA8Dc = new BeamRelayCommand((object object_2) =>
		{
			CwMeZico7bB(bool_2: false);
		});
		nmEePUhmF7J = new BeamRelayCommand((object object_2) =>
		{
			CwMeZico7bB(bool_2: true);
		});
		mCEePLXFtik = new BeamRelayCommand((object object_2) =>
		{
			IvFeZegNFKn(bool_2: false);
		});
		fmwePCSOC5W = new BeamRelayCommand((object object_2) =>
		{
			IvFeZegNFKn(bool_2: true);
		});
		ISQePi0G5Ie = new BeamRelayCommand((object object_2) =>
		{
			Y2ye3dYobp5();
			ActiveMainTabIndex = 1;
		});
		UdtePlQNMmp = true;
		try
		{
			BeamGroups.Add(PolylineBeamGeometryBuilder.AtWePZwwK8w(PolylineBeamPresetType.ApexRoofBeam));
			BeamGroups.Add(PolylineBeamGeometryBuilder.AtWePZwwK8w(PolylineBeamPresetType.StairZBeam));
			BeamGroups.Add(PolylineBeamGeometryBuilder.AtWePZwwK8w(PolylineBeamPresetType.MultiSlopeRoofBeam));
			BeamGroups.Add(PolylineBeamGeometryBuilder.AtWePZwwK8w(PolylineBeamPresetType.SingleSlopedBeam));
			SelectedGroup = BeamGroups[0];
		}
		finally
		{
			UdtePlQNMmp = false;
		}
	}

	public void Utde34Mr8h2(IList<TitleBlockOption> ilist_0)
	{
		object obj;
		if (ilist_0 != null)
		{
			obj = ilist_0.ToList();
			if (obj != null)
			{
				goto IL_0016;
			}
		}
		else
		{
			obj = null;
		}
		obj = new List<TitleBlockOption>();
		goto IL_0016;
		IL_0016:
		vZYe3oqVGWo((List<TitleBlockOption>)obj);
	}

	private void vZYe3oqVGWo(List<TitleBlockOption> list_7)
	{
		UdtePlQNMmp = true;
		try
		{
			AvailableTitleBlocks.Clear();
			if (list_7 != null)
			{
				foreach (TitleBlockOption item in list_7)
				{
					AvailableTitleBlocks.Add(item);
				}
			}
			if (AvailableTitleBlocks.Count == 0)
			{
				AvailableTitleBlocks.Add(new TitleBlockOption
				{
					DisplayName = "Khung A3 chuẩn (420×297 mm)",
					OuterWidthMm = 420.0,
					OuterHeightMm = 297.0
				});
			}
			SelectedTitleBlock = AvailableTitleBlocks.FirstOrDefault((TitleBlockOption x) => !x.IsExistingSheet) ?? AvailableTitleBlocks[0];
		}
		finally
		{
			UdtePlQNMmp = false;
		}
		XqRe3FUTcFE(bool_2: true);
	}

	private void Cq7e3kh7Ctc(bool bool_2, string string_1)
	{
		StatusText = string_1;
		if (bool_2 && SelectedGroup != null)
		{
			SelectedSegment = SelectedGroup.Segments.FirstOrDefault();
			SelectedNode = SelectedGroup.Nodes.FirstOrDefault();
			XqRe3FUTcFE(bool_2: true);
		}
	}

	private void ddhe3AfVBor()
	{
		XqRe3FUTcFE(bool_2: false);
	}

	public void XqRe3FUTcFE(bool bool_2)
	{
		if (UdtePlQNMmp || O0HePe4Rahq || SelectedGroup == null)
		{
			return;
		}
		O0HePe4Rahq = true;
		try
		{
			CurrentPage = jJre3pG9ej2(SelectedGroup);
			PolylineBeamContour contour = CurrentPage.Contour;
			double value = contour.ScheduleRows.Sum((PolylineBeamBarScheduleItem r) => r.TotalWeightKg);
			StatusText = $"Dầm {SelectedGroup.BeamName}: {SelectedGroup.Segments.Count} đoạn | Dài ngang = {contour.TotalHorizontalLengthMm:0} mm | TL MCD 1:{CurrentPage.McdScale:0} / TL MCN 1:{CurrentPage.McnScale:0} | Tổng khối lượng thép = {value:0.00} kg";
			KgBeZ6rao7u?.Invoke(CurrentPage, bool_2);
			if (ActiveMainTabIndex == 1)
			{
				Y2ye3dYobp5();
			}
		}
		catch (Exception ex)
		{
			StatusText = "Lỗi tính toán bản vẽ 2D: " + ex.Message;
		}
		finally
		{
			O0HePe4Rahq = false;
		}
	}

	private void UXme3YdAAxg(ScheduleExportRequest scheduleExportRequest_0)
	{
		if (scheduleExportRequest_0 == null || HoheZwFnd8U == null || AjreZQIJpKB == null)
		{
			return;
		}
		if (scheduleExportRequest_0.Rows == null || scheduleExportRequest_0.Rows.Count == 0)
		{
			Y2ye3dYobp5();
			scheduleExportRequest_0.Rows = ScheduleManager.AllRows.ToList();
			if (scheduleExportRequest_0.CheckedComponentNames == null || scheduleExportRequest_0.CheckedComponentNames.Count == 0)
			{
				scheduleExportRequest_0.CheckedComponentNames = (from c in ScheduleManager.ComponentExportItems
					where c != null && c.IsChecked && !string.IsNullOrWhiteSpace(c.CompName)
					select c.CompName).ToList();
			}
		}
		if (scheduleExportRequest_0.Rows == null || !scheduleExportRequest_0.Rows.Any((RebarScheduleRowItem r) => r != null && !r.IsGroupHeaderRow && !r.IsSubtotalRow && r.IsSelected))
		{
			StatusText = "Chưa có dòng thép nào được chọn để xuất Bảng Thống Kê 2D.";
			return;
		}
		HoheZwFnd8U.ScheduleExportRequest = scheduleExportRequest_0;
		HoheZwFnd8U.ScheduleTitleBlock = SelectedTitleBlock;
		HoheZwFnd8U.ScheduleFrameScale = ((CurrentPage == null || CurrentPage.FrameScale <= 1.0) ? 25.0 : CurrentPage.FrameScale);
		HoheZwFnd8U.Action = PolylineBeam2DRevitAction.ExportScheduleRevit;
		AjreZQIJpKB.Raise();
	}

	public void Y2ye3dYobp5()
	{
		//IL_0407: Unknown result type (might be due to invalid IL or missing references)
		if (ScheduleManager == null)
		{
			return;
		}
		try
		{
			List<RebarScheduleRowItem> list = new List<RebarScheduleRowItem>();
			foreach (PolylineBeamModel beamGroup in BeamGroups)
			{
				if (beamGroup == null)
				{
					continue;
				}
				PolylineBeamContour polylineBeamContour = jJre3pG9ej2(beamGroup)?.Contour;
				if (polylineBeamContour?.ScheduleRows == null || polylineBeamContour.ScheduleRows.Count == 0)
				{
					continue;
				}
				string text = ((!string.IsNullOrWhiteSpace(beamGroup.BeamName)) ? beamGroup.BeamName.Trim() : "DM1");
				int num = Math.Max(1, beamGroup.BeamCount);
				list.Add(new RebarScheduleRowItem
				{
					IsGroupHeaderRow = true,
					CompName = text,
					StoryName = $"{beamGroup.Segments.Count} đoạn",
					GroupTitle = $"CẤU KIỆN: {text} (SL: {num})"
				});
				foreach (PolylineBeamBarScheduleItem scheduleRow in polylineBeamContour.ScheduleRows)
				{
					List<double> list2 = scheduleRow.SegmentLengthsMm ?? new List<double>();
					string text2 = "";
					string l2Text = "";
					string l3Text = "";
					string l4Text = "";
					string l5Text = "";
					List<Point> list3 = new List<Point>();
					string shapeCode;
					if (scheduleRow.IsStirrup)
					{
						shapeCode = "22";
						text2 = $"{Math.Round(scheduleRow.StirrupWidthMm):0}";
						l2Text = $"{Math.Round(scheduleRow.StirrupHeightMm):0}";
						l3Text = $"{Math.Max(70.0, (double)scheduleRow.DiameterMm * 10.0):0}";
					}
					else if (list2.Count > 1)
					{
						if (list2.Count != 2)
						{
							if (list2.Count != 3 || scheduleRow.ShapePoints == null || scheduleRow.ShapePoints.Count != 4 || !(Math.Abs(scheduleRow.ShapePoints[1].Y - scheduleRow.ShapePoints[2].Y) <= 5.0))
							{
								shapeCode = "KXD";
								if (scheduleRow.ShapePoints != null)
								{
									foreach (DamGayKhuc2DVec2 shapePoint in scheduleRow.ShapePoints)
									{
										list3.Add(new Point(shapePoint.X, shapePoint.Y));
									}
								}
								text2 = $"{Math.Round(list2[0]):0}";
								l2Text = ((list2.Count <= 1) ? "" : $"{Math.Round(list2[1]):0}");
								l3Text = ((list2.Count <= 2) ? "" : $"{Math.Round(list2[2]):0}");
								l4Text = ((list2.Count <= 3) ? "" : $"{Math.Round(list2[3]):0}");
								l5Text = ((list2.Count <= 4) ? "" : $"{Math.Round(list2[4]):0}");
							}
							else
							{
								shapeCode = "04";
								text2 = $"{Math.Round(list2[0]):0}";
								l2Text = $"{Math.Round(list2[1]):0}";
								l3Text = $"{Math.Round(list2[2]):0}";
							}
						}
						else
						{
							shapeCode = "02";
							text2 = $"{Math.Round(list2[0]):0}";
							l2Text = $"{Math.Round(list2[1]):0}";
						}
					}
					else
					{
						shapeCode = "01";
						text2 = $"{Math.Round((list2.Count != 1) ? scheduleRow.LengthOneBarMm : list2[0]):0}";
					}
					list.Add(new RebarScheduleRowItem
					{
						CompName = text,
						StoryName = $"{beamGroup.Segments.Count} đoạn",
						BarMark = scheduleRow.BarMark.ToString(CultureInfo.InvariantCulture),
						ShapeCode = shapeCode,
						DiaMm = Math.Max(6, scheduleRow.DiameterMm),
						LengthMm = Math.Round(scheduleRow.LengthOneBarMm),
						NumComps = num,
						CountPerComp = Math.Max(1, scheduleRow.CountPerBeam),
						L1Text = text2,
						L2Text = l2Text,
						L3Text = l3Text,
						L4Text = l4Text,
						L5Text = l5Text,
						CustomSegmentLengthsMm = list2.ToList(),
						CustomPreviewPoints = list3
					});
				}
			}
			PolylineBeamModel selectedGroup = SelectedGroup;
			object obj;
			if (selectedGroup != null)
			{
				obj = selectedGroup.BeamName;
				if (obj != null)
				{
					goto IL_06da;
				}
			}
			else
			{
				obj = null;
			}
			obj = "DM1";
			goto IL_06da;
			IL_06da:
			string text3 = (string)obj;
			ScheduleManager.Y4gsTtxB1Hs(list, "BẢNG THỐNG KÊ CỐT THÉP DẦM GÃY KHÚC / THANG 2D", "TỔNG CỘNG KHỐI LƯỢNG THÉP", "ThongKeThep_" + text3 + "_2D.xlsx");
		}
		catch (Exception ex)
		{
			StatusText = "Lỗi đồng bộ bảng thống kê: " + ex.Message;
		}
	}

	private PolylineBeamDrawingPage jJre3pG9ej2(PolylineBeamModel ilfscAebLjMWyAgdBfn7_1)
	{
		double double_ = DM5e3tTli8U(SelectedScale);
		double num = DM5e3tTli8U(SelectedMcnScale);
		if (!(num > 1.0))
		{
			num = 20.0;
		}
		TitleBlockOption selectedTitleBlock = SelectedTitleBlock;
		double double_2 = selectedTitleBlock?.OuterWidthMm ?? 420.0;
		double double_3 = selectedTitleBlock?.OuterHeightMm ?? 297.0;
		double double_4 = selectedTitleBlock?.PadLeftMm ?? 22.0;
		double double_5 = selectedTitleBlock?.PadBottomMm ?? 10.0;
		double double_6 = selectedTitleBlock?.PadRightMm ?? 58.0;
		double double_7 = selectedTitleBlock?.PadTopMm ?? 10.0;
		return PolylineBeamSceneRenderer.Se9eRxug0Yo(ilfscAebLjMWyAgdBfn7_1, double_, double_2, double_3, double_4, double_5, double_6, double_7, selectedTitleBlock?.PreviewLinesMm, num);
	}

	private static double DM5e3tTli8U(string string_1)
	{
		if (string.IsNullOrWhiteSpace(string_1) || string_1.IndexOf("Auto", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return 0.0;
		}
		int num = string_1.IndexOf(':');
		if (num >= 0 && double.TryParse(string_1.Substring(num + 1).Trim(), out var result))
		{
			return result;
		}
		return 0.0;
	}

	private void UZXe3zLFTf3(string string_1)
	{
		PolylineBeamPresetType polylineBeamPresetType_ = PolylineBeamPresetType.ApexRoofBeam;
		if (string.Equals(string_1, "StairZ", StringComparison.OrdinalIgnoreCase))
		{
			polylineBeamPresetType_ = PolylineBeamPresetType.StairZBeam;
		}
		else if (!string.Equals(string_1, "MultiSlope", StringComparison.OrdinalIgnoreCase))
		{
			if (string.Equals(string_1, "SingleSlope", StringComparison.OrdinalIgnoreCase))
			{
				polylineBeamPresetType_ = PolylineBeamPresetType.SingleSlopedBeam;
			}
		}
		else
		{
			polylineBeamPresetType_ = PolylineBeamPresetType.MultiSlopeRoofBeam;
		}
		PolylineBeamModel polylineBeamModel = PolylineBeamGeometryBuilder.AtWePZwwK8w(polylineBeamPresetType_);
		if (SelectedGroup != null)
		{
			int num = BeamGroups.IndexOf(SelectedGroup);
			polylineBeamModel.BeamName = SelectedGroup.BeamName;
			if (num >= 0)
			{
				BeamGroups[num] = polylineBeamModel;
				SelectedGroup = polylineBeamModel;
				return;
			}
		}
		BeamGroups.Add(polylineBeamModel);
		SelectedGroup = polylineBeamModel;
	}

	private void sfUeZV7xeAy()
	{
		PolylineBeamModel polylineBeamModel = PolylineBeamGeometryBuilder.AtWePZwwK8w(PolylineBeamPresetType.ApexRoofBeam);
		polylineBeamModel.BeamName = $"DM{BeamGroups.Count + 1}";
		BeamGroups.Add(polylineBeamModel);
		SelectedGroup = polylineBeamModel;
	}

	private void OmxeZngjh5v()
	{
		if (SelectedGroup != null && BeamGroups.Count > 1)
		{
			int val = BeamGroups.IndexOf(SelectedGroup);
			BeamGroups.Remove(SelectedGroup);
			SelectedGroup = BeamGroups[Math.Max(0, Math.Min(BeamGroups.Count - 1, val))];
		}
	}

	private void Wm5eZsdHo3q()
	{
		if (SelectedGroup != null)
		{
			PolylineBeamSegment polylineBeamSegment2 = SelectedGroup.Segments.LastOrDefault();
			PolylineBeamSegment polylineBeamSegment3 = new PolylineBeamSegment
			{
				Index = SelectedGroup.Segments.Count + 1,
				HorizontalLengthMm = (polylineBeamSegment2?.HorizontalLengthMm ?? 2800.0),
				ElevationDeltaMm = ((polylineBeamSegment2 != null) ? (0.0 - polylineBeamSegment2.ElevationDeltaMm) : 0.0),
				WidthMm = (polylineBeamSegment2?.WidthMm ?? 220.0),
				HeightMm = (polylineBeamSegment2?.HeightMm ?? 400.0),
				StirrupDiameter = (polylineBeamSegment2?.StirrupDiameter ?? 8),
				StirrupLegs = (polylineBeamSegment2?.StirrupLegs ?? 2),
				SpacingSupportMm = (polylineBeamSegment2?.SpacingSupportMm ?? 100.0),
				SpacingMidMm = (polylineBeamSegment2?.SpacingMidMm ?? 200.0),
				BotAddCount = 2,
				BotAddDiameter = SelectedGroup.BotMainDiameter
			};
			SelectedGroup.Segments.Add(polylineBeamSegment3);
			SelectedGroup.eMxebjv1Q59();
			SelectedSegment = polylineBeamSegment3;
			XqRe3FUTcFE(bool_2: true);
		}
	}

	private void jbReZHShnXJ()
	{
		if (SelectedGroup != null && SelectedGroup.Segments.Count > 1)
		{
			PolylineBeamSegment item = SelectedSegment ?? SelectedGroup.Segments.Last();
			SelectedGroup.Segments.Remove(item);
			SelectedGroup.eMxebjv1Q59();
			SelectedSegment = SelectedGroup.Segments.LastOrDefault();
			XqRe3FUTcFE(bool_2: true);
		}
	}

	private void u4aeZUtXjav()
	{
		if (SelectedGroup == null)
		{
			return;
		}
		foreach (PolylineBeamSegment segment in SelectedGroup.Segments)
		{
			segment.ElevationDeltaMm = 0.0 - segment.ElevationDeltaMm;
		}
		XqRe3FUTcFE(bool_2: false);
	}

	private void dvreZLMyBA2(PolylineBeam2DRevitAction polylineBeam2DRevitAction_0)
	{
		if (HoheZwFnd8U != null && AjreZQIJpKB != null && SelectedGroup != null)
		{
			HoheZwFnd8U.TargetGroup = SelectedGroup;
			HoheZwFnd8U.Action = polylineBeam2DRevitAction_0;
			AjreZQIJpKB.Raise();
		}
	}

	private void D83eZCg3dIy(PolylineBeam2DRevitAction polylineBeam2DRevitAction_0)
	{
		if (HoheZwFnd8U != null && AjreZQIJpKB != null)
		{
			HoheZwFnd8U.Action = polylineBeam2DRevitAction_0;
			AjreZQIJpKB.Raise();
		}
	}

	private void CwMeZico7bB(bool bool_2)
	{
		try
		{
			List<PolylineBeamDrawingPage> list = new List<PolylineBeamDrawingPage>();
			if (!bool_2)
			{
				if (SelectedGroup != null)
				{
					list.Add(jJre3pG9ej2(SelectedGroup));
				}
			}
			else
			{
				foreach (PolylineBeamModel beamGroup in BeamGroups)
				{
					list.Add(jJre3pG9ej2(beamGroup));
				}
			}
			object obj;
			if (bool_2)
			{
				obj = "TAT_CA_DAM_2D";
			}
			else
			{
				PolylineBeamModel selectedGroup = SelectedGroup;
				if (selectedGroup == null)
				{
					obj = null;
				}
				else
				{
					obj = selectedGroup.BeamName;
					if (obj != null)
					{
						goto IL_0082;
					}
				}
				obj = "DM1";
			}
			goto IL_0082;
			IL_0082:
			string string_ = (string)obj;
			StatusText = PolylineBeam2DAutoCadExporter.YAbeRYmKJw7(list, string_);
		}
		catch (Exception ex)
		{
			StatusText = "Lỗi xuất AutoCAD: " + ex.Message;
		}
	}

	private void IvFeZegNFKn(bool bool_2)
	{
		if (HoheZwFnd8U != null && AjreZQIJpKB != null && SelectedGroup != null)
		{
			HoheZwFnd8U.ExportRequests.Clear();
			HoheZwFnd8U.ExportRequests.Add(new PolylineBeamExportRequest
			{
				Page = jJre3pG9ej2(SelectedGroup),
				BeamName = SelectedGroup.BeamName,
				ViewOnly = bool_2,
				SelectedTitleBlock = SelectedTitleBlock
			});
			HoheZwFnd8U.Action = PolylineBeam2DRevitAction.ExportRevitDrafting;
			AjreZQIJpKB.Raise();
		}
	}

	[CompilerGenerated]
	private void vS5eZlaAioF(string string_1)
	{
		StatusText = string_1;
	}

	[CompilerGenerated]
	private void u8QeZMARAqo(Window window_0, ScheduleExportRequest scheduleExportRequest_0)
	{
		UXme3YdAAxg(scheduleExportRequest_0);
	}

	[CompilerGenerated]
	private void bnYeZ9aejQp(Window window_0)
	{
		ScheduleManager.ExportRevitScheduleDraftingCommand?.Execute(window_0);
	}

	[CompilerGenerated]
	private void gLheZxPxrgw(object object_2)
	{
		UZXe3zLFTf3(object_2 as string);
	}

	[CompilerGenerated]
	private void vC2eZmdN3Sx(object object_2)
	{
		sfUeZV7xeAy();
	}

	[CompilerGenerated]
	private void oZOeZjWDsWQ(object object_2)
	{
		OmxeZngjh5v();
	}

	[CompilerGenerated]
	private void PAQeZNobZt7(object object_2)
	{
		Wm5eZsdHo3q();
	}

	[CompilerGenerated]
	private void LZXeZcG5PdQ(object object_2)
	{
		jbReZHShnXJ();
	}

	[CompilerGenerated]
	private void tv8eZTJqAq4(object object_2)
	{
		u4aeZUtXjav();
	}

	[CompilerGenerated]
	private void cbEeZ3s92N0(object object_2)
	{
		dvreZLMyBA2(PolylineBeam2DRevitAction.Pick2DContour);
	}

	[CompilerGenerated]
	private void x7WeZZAYIhv(object object_2)
	{
		dvreZLMyBA2(PolylineBeam2DRevitAction.Pick2DPath);
	}

	[CompilerGenerated]
	private void UmVeZPaiZjg(object object_2)
	{
		dvreZLMyBA2(PolylineBeam2DRevitAction.Pick3DBeams);
	}

	[CompilerGenerated]
	private void H8KeZR0Kkrx(object object_2)
	{
		KgBeZ6rao7u?.Invoke(CurrentPage, arg2: true);
	}

	[CompilerGenerated]
	private void elleZJK29sf(object object_2)
	{
		SelectedGroup?.mJkebev700B();
	}

	[CompilerGenerated]
	private void ky0eZDEXan4(object object_2)
	{
		D83eZCg3dIy(PolylineBeam2DRevitAction.LoadTitleBlocks);
	}

	[CompilerGenerated]
	private void DnweZbqQtp7(object object_2)
	{
		CwMeZico7bB(bool_2: false);
	}

	[CompilerGenerated]
	private void T2ceZvcgEx3(object object_2)
	{
		CwMeZico7bB(bool_2: true);
	}

	[CompilerGenerated]
	private void xUCeZBu3lSW(object object_2)
	{
		IvFeZegNFKn(bool_2: false);
	}

	[CompilerGenerated]
	private void S6feZG6U7Qc(object object_2)
	{
		IvFeZegNFKn(bool_2: true);
	}

	[CompilerGenerated]
	private void fameZhUvkaq(object object_2)
	{
		Y2ye3dYobp5();
		ActiveMainTabIndex = 1;
	}

	internal static bool ucij9oQxEbn1So7KhDpF()
	{
		return NrYwWUQxKw8Wc0Qm3Ee9 == null;
	}
}
