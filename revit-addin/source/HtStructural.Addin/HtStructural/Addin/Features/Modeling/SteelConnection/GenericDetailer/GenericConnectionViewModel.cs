using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Windows.Input;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Drawing;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.UI;
using Microsoft.Win32;
using Newtonsoft.Json;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer;

public class GenericConnectionViewModel : INotifyPropertyChanged
{
	[CompilerGenerated]
	private Action? sdbTxQlmpuP;

	[CompilerGenerated]
	private Action? BhwTx6j925y;

	[CompilerGenerated]
	private ConnectionModel COLTxryr5sh = new ConnectionModel();

	[CompilerGenerated]
	private readonly ObservableCollection<PartBase> VBvTxXutE50 = new ObservableCollection<PartBase>();

	[CompilerGenerated]
	private List<PartSolid> WdoTx01WnlE = new List<PartSolid>();

	[CompilerGenerated]
	private List<BoltGripInfo> gBFTx2dC23m = new List<BoltGripInfo>();

	[CompilerGenerated]
	private readonly IReadOnlyList<OptionItem> biTTxfJpT5W = new OptionItem[3]
	{
		new OptionItem(PartPlane.XZ, "Mặt đứng (XZ)"),
		new OptionItem(PartPlane.YZ, "Mặt cạnh (YZ)"),
		new OptionItem(PartPlane.XY, "Mặt bằng (XY)")
	};

	[CompilerGenerated]
	private readonly IReadOnlyList<OptionItem> nAqTxI2xNR7 = new OptionItem[3]
	{
		new OptionItem(ThicknessSide.Positive, "Phía dương (+)"),
		new OptionItem(ThicknessSide.Center, "Đối xứng"),
		new OptionItem(ThicknessSide.Negative, "Phía âm (-)")
	};

	[CompilerGenerated]
	private readonly IReadOnlyList<OptionItem> BYrTxyR3Fck = new OptionItem[6]
	{
		new OptionItem(ProfileKind.I, "I / H"),
		new OptionItem(ProfileKind.Box, "Hộp"),
		new OptionItem(ProfileKind.Pipe, "Ống tròn"),
		new OptionItem(ProfileKind.Channel, "Chữ C"),
		new OptionItem(ProfileKind.Angle, "Thép góc L"),
		new OptionItem(ProfileKind.RectBar, "Thép dẹt")
	};

	[CompilerGenerated]
	private readonly IReadOnlyList<string> HfHTxSKXMWf = new string[4] { "4.6", "5.6", "8.8", "10.9" };

	[CompilerGenerated]
	private readonly IReadOnlyList<OptionItem> lU8TxWwcldw = new OptionItem[3]
	{
		new OptionItem(MemberEndCut.Square, "Vuông góc"),
		new OptionItem(MemberEndCut.VerticalYZ, "Cắt đứng (YZ)"),
		new OptionItem(MemberEndCut.HorizontalXY, "Cắt ngang (XY)")
	};

	[CompilerGenerated]
	private readonly IReadOnlyList<OptionItem> gNjTx8V9Wlh = new OptionItem[3]
	{
		new OptionItem(BoltKind.Standard, "BL liên kết"),
		new OptionItem(BoltKind.AnchorL, "BL neo chữ L"),
		new OptionItem(BoltKind.Ramset, "BL Ramset (Cải tạo)")
	};

	private ConnectionSample? FfkTx563dYo = ConnectionSampleCatalog.Catalog.FirstOrDefault();

	private CanvasTool TVATxufllvJ;

	private string wmqTx1Yqglq = string.Empty;

	private PartPlane glYTx7TGkhu;

	private double sjHTxOgOvOV;

	private double JiwTxqCP5Uh;

	private double h7PTxg1eBF2;

	private double s8oTxaQ1jSd = 10.0;

	private ThicknessSide bg9TxK8TMDI = ThicknessSide.Center;

	private double Uw7TxEewxqQ = 20.0;

	private string bQ6Tx4wDmuG = "8.8";

	private BoltKind yWATxoSat36;

	private double LlqTxkf9MUp = 260.0;

	private double umaTxAiFLXf = 90.0;

	private bool vXQTxFOrksG = true;

	private string qsQTxYa3CUX = "100";

	private string dtxTxdAshV9 = "120";

	private ProfileKind blyTxpND7rR;

	private double ql6TxtRRKNm = 300.0;

	private double KSITxzgvgey = 150.0;

	private double qXQTmVTjZfQ = 6.5;

	private double H1tTmnLP0qg = 9.0;

	private double U7PTms0oIWo = 10.0;

	private bool hM0TmHVRoAf = true;

	private bool KJ2TmUkKDUx = true;

	private bool NApTmLc1CQZ = true;

	private bool UDsTmCYXSN3 = true;

	private bool JXqTmih3F6J = true;

	private double FxgTmebk1OO = 200.0;

	private double UJqTmlvko8y;

	private double RpNTmMuZnAt;

	private int BbiTm9X5tXB = 1;

	private readonly List<string> A8aTmxHeoHG = new List<string>();

	private readonly List<string> B5WTmmMa0c1 = new List<string>();

	private string lEpTmjitmtJ = string.Empty;

	private bool bvpTmNbXWKC;

	private bool Xe7Tmc8WEgV;

	[CompilerGenerated]
	private readonly HashSet<string> VXaTmTm4dqB = new HashSet<string>();

	private PartBase? u2qTm3VYhpr;

	private string tFmTmZpQAC1 = string.Empty;

	[CompilerGenerated]
	private readonly ICommand n6vTmPDYVx6;

	[CompilerGenerated]
	private readonly ICommand KW0TmRiSaaG;

	[CompilerGenerated]
	private readonly ICommand jhHTmJMA6C8;

	[CompilerGenerated]
	private readonly ICommand xK8TmDdmkS2;

	[CompilerGenerated]
	private readonly ICommand OZGTmbqngYd;

	[CompilerGenerated]
	private readonly ICommand Lh6Tmv7wI9W;

	[CompilerGenerated]
	private readonly ICommand Wt9TmB67e5b;

	[CompilerGenerated]
	private readonly ICommand aAKTmGNmnZ7;

	[CompilerGenerated]
	private readonly ICommand mVqTmh8Uh2U;

	[CompilerGenerated]
	private readonly ICommand X1JTmw7Phyx;

	[CompilerGenerated]
	private readonly ICommand qTHTmQBjE4V;

	[CompilerGenerated]
	private readonly ICommand tVHTm6n7pgt;

	[CompilerGenerated]
	private readonly ICommand sIlTmrPuc3p;

	[CompilerGenerated]
	private readonly ICommand Lt5TmXPFtHf;

	[CompilerGenerated]
	private readonly ICommand rHrTm0uTmJd;

	[CompilerGenerated]
	private readonly ICommand pVbTm28Ubt5;

	[CompilerGenerated]
	private readonly ICommand PWPTmfVNnM7;

	[CompilerGenerated]
	private readonly ICommand UwiTmIwjsul;

	[CompilerGenerated]
	private readonly ICommand PQFTmyPaZTF;

	[CompilerGenerated]
	private readonly ICommand iKQTmSycjMi;

	[CompilerGenerated]
	private readonly ICommand amYTmWXo7QD;

	[CompilerGenerated]
	private readonly ICommand mR8Tm8cSpJp;

	private BoltGroup? aCeTm5bOT7y;

	[CompilerGenerated]
	private readonly ObservableCollection<DrawingViewDef> m9jTmuG0eYW = new ObservableCollection<DrawingViewDef>();

	[CompilerGenerated]
	private readonly IReadOnlyList<OptionItem> wfhTm1vt9hy = new OptionItem[8]
	{
		new OptionItem(DrawingViewKind.Front, "Mặt đứng (nhìn +Y)"),
		new OptionItem(DrawingViewKind.Back, "Mặt sau (nhìn -Y)"),
		new OptionItem(DrawingViewKind.Right, "Mặt cạnh (nhìn -X)"),
		new OptionItem(DrawingViewKind.Left, "Mặt cạnh trái (nhìn +X)"),
		new OptionItem(DrawingViewKind.Top, "Mặt bằng (nhìn xuống)"),
		new OptionItem(DrawingViewKind.Bottom, "Mặt đáy (nhìn lên)"),
		new OptionItem(DrawingViewKind.Iso, "Trục đo"),
		new OptionItem(DrawingViewKind.Custom, "Góc nhìn tùy chọn")
	};

	[CompilerGenerated]
	private readonly IReadOnlyList<string> EKCTm7DXoBK = new string[4] { "A3", "A2", "A1", "A4" };

	[CompilerGenerated]
	private readonly IReadOnlyList<OptionItem> mXYTmO1m0Tc = new OptionItem[2]
	{
		new OptionItem("E", "E - Góc thứ nhất (TCVN)"),
		new OptionItem("A", "A - Góc thứ ba")
	};

	[CompilerGenerated]
	private readonly ObservableCollection<OptionItem> bfETmqZRg0t = new ObservableCollection<OptionItem>
	{
		new OptionItem("__AUTO__", "<Tạo Sheet mới tự động>"),
		new OptionItem("__VIEW_ONLY__", "<Chỉ tạo Drafting View>")
	};

	private DrawingViewDef? nqsTmgPfmED;

	[CompilerGenerated]
	private List<DrawingSheetPage> v2fTmavoD4l = new List<DrawingSheetPage>();

	private int EMETmKuXkDB;

	[CompilerGenerated]
	private bool AbATmEVaopZ;

	[CompilerGenerated]
	private Action? Qd6Tm49uF33;

	[CompilerGenerated]
	private ICommand eNVTmoGDj7O;

	[CompilerGenerated]
	private ICommand xL3TmkhEegx;

	[CompilerGenerated]
	private ICommand nyTTmA7BvA2;

	[CompilerGenerated]
	private ICommand y8ITmF9ITHR;

	[CompilerGenerated]
	private ICommand Y7eTmYKUruT;

	[CompilerGenerated]
	private ICommand yxHTmd7M9Ns;

	[CompilerGenerated]
	private ICommand wyPTmpEXJsT;

	[CompilerGenerated]
	private ICommand wDyTmtWqvHu;

	private double f3CTmzXKJ22 = 6.0;

	private bool cnSTjVyUHAV;

	internal static object E7CRRtrlgLjQD79yTQ3j;

	public ConnectionModel Model
	{
		[CompilerGenerated]
		get
		{
			return COLTxryr5sh;
		}
		[CompilerGenerated]
		private set
		{
			COLTxryr5sh = value;
		}
	}

	public ObservableCollection<PartBase> Parts
	{
		[CompilerGenerated]
		get
		{
			return VBvTxXutE50;
		}
	}

	public List<PartSolid> Solids
	{
		[CompilerGenerated]
		get
		{
			return WdoTx01WnlE;
		}
		[CompilerGenerated]
		private set
		{
			WdoTx01WnlE = value;
		}
	}

	public List<BoltGripInfo> BoltInfos
	{
		[CompilerGenerated]
		get
		{
			return gBFTx2dC23m;
		}
		[CompilerGenerated]
		private set
		{
			gBFTx2dC23m = value;
		}
	}

	public IReadOnlyList<OptionItem> PlaneOptions
	{
		[CompilerGenerated]
		get
		{
			return biTTxfJpT5W;
		}
	}

	public IReadOnlyList<OptionItem> SideOptions
	{
		[CompilerGenerated]
		get
		{
			return nAqTxI2xNR7;
		}
	}

	public IReadOnlyList<OptionItem> ProfileOptions
	{
		[CompilerGenerated]
		get
		{
			return BYrTxyR3Fck;
		}
	}

	public IReadOnlyList<string> GradeOptions
	{
		[CompilerGenerated]
		get
		{
			return HfHTxSKXMWf;
		}
	}

	public IReadOnlyList<OptionItem> EndCutOptions
	{
		[CompilerGenerated]
		get
		{
			return lU8TxWwcldw;
		}
	}

	public IReadOnlyList<OptionItem> BoltKindOptions
	{
		[CompilerGenerated]
		get
		{
			return gNjTx8V9Wlh;
		}
	}

	public IReadOnlyList<ConnectionSample> SampleCatalog => ConnectionSampleCatalog.Catalog;

	public ConnectionSample? SelectedSample
	{
		get
		{
			return FfkTx563dYo;
		}
		set
		{
			if (FfkTx563dYo != value)
			{
				FfkTx563dYo = value;
				MRvT9qb5hKh("SelectedSample");
				if (FfkTx563dYo != null)
				{
					PJ3T9iZyTr5();
				}
			}
		}
	}

	public CanvasTool Tool
	{
		get
		{
			return TVATxufllvJ;
		}
		set
		{
			if (TVATxufllvJ != value)
			{
				TVATxufllvJ = value;
				aCeTm5bOT7y = null;
				wmqTx1Yqglq = string.Empty;
				MRvT9qb5hKh("Tool");
				MRvT9qb5hKh("ToolHint");
			}
		}
	}

	public string ToolHint => Tool switch
	{
		CanvasTool.Weld => "Đường hàn (2D & 3D Tekla): Trên 3D: Click Chi tiết 1 → Click Chi tiết 2 để tự hàn tiếp xúc (hoặc Shift+Click cạnh 3D màu cam). Trên 2D: Click 2 điểm.", 
		CanvasTool.Polygon => "Đa giác: click đỉnh hoặc gõ chiều dài L + Enter. Shift = khóa phương, Backspace / Ctrl+Z = lùi đỉnh, Ctrl+Y = tiến đỉnh.", 
		CanvasTool.Rect => "Chữ nhật: click góc 1 rồi click góc 2 (hoặc gõ W,H + Enter).", 
		CanvasTool.Bolt => "Bu lông: click đặt tâm nhóm bu lông (theo lưới khoảng cách U×V kiểu Tekla hoặc từng con). Tự nhận cao độ bản mã dưới chuột.", 
		CanvasTool.Member => "Cấu kiện: click điểm đầu rồi click điểm cuối (hoặc gõ chiều dài L + Enter).", 
		_ => "Chọn (Tekla): Click / Ctrl+Click, quét khung Trái→Phải (chọn trọn) hoặc Phải→Trái (chọn cắt). Kéo đỉnh / double-click cạnh bản mã để sửa số đo.", 
	};

	public PartPlane ActivePlane
	{
		get
		{
			return glYTx7TGkhu;
		}
		set
		{
			glYTx7TGkhu = value;
			MRvT9qb5hKh("ActivePlane");
		}
	}

	public double DepthXZ
	{
		get
		{
			return sjHTxOgOvOV;
		}
		set
		{
			sjHTxOgOvOV = value;
			MRvT9qb5hKh("DepthXZ");
		}
	}

	public double DepthYZ
	{
		get
		{
			return JiwTxqCP5Uh;
		}
		set
		{
			JiwTxqCP5Uh = value;
			MRvT9qb5hKh("DepthYZ");
		}
	}

	public double DepthXY
	{
		get
		{
			return h7PTxg1eBF2;
		}
		set
		{
			h7PTxg1eBF2 = value;
			MRvT9qb5hKh("DepthXY");
		}
	}

	public double NewThickness
	{
		get
		{
			return s8oTxaQ1jSd;
		}
		set
		{
			s8oTxaQ1jSd = value;
			MRvT9qb5hKh("NewThickness");
		}
	}

	public ThicknessSide NewSide
	{
		get
		{
			return bg9TxK8TMDI;
		}
		set
		{
			bg9TxK8TMDI = value;
			MRvT9qb5hKh("NewSide");
		}
	}

	public double NewBoltDiameter
	{
		get
		{
			return Uw7TxEewxqQ;
		}
		set
		{
			Uw7TxEewxqQ = value;
			aCeTm5bOT7y = null;
			MRvT9qb5hKh("NewBoltDiameter");
		}
	}

	public string NewBoltGrade
	{
		get
		{
			return bQ6Tx4wDmuG;
		}
		set
		{
			bQ6Tx4wDmuG = value;
			aCeTm5bOT7y = null;
			MRvT9qb5hKh("NewBoltGrade");
		}
	}

	public BoltKind NewBoltKind
	{
		get
		{
			return yWATxoSat36;
		}
		set
		{
			if (yWATxoSat36 == value)
			{
				return;
			}
			yWATxoSat36 = value;
			aCeTm5bOT7y = null;
			if (value != BoltKind.Ramset)
			{
				if (value == BoltKind.AnchorL)
				{
					if (!(LlqTxkf9MUp >= 200.0))
					{
						LlqTxkf9MUp = 260.0;
					}
					if (umaTxAiFLXf < 40.0)
					{
						umaTxAiFLXf = 90.0;
					}
					MRvT9qb5hKh("NewBoltEmbedLength");
					MRvT9qb5hKh("NewBoltHookLength");
				}
			}
			else
			{
				if (LlqTxkf9MUp > 260.0)
				{
					LlqTxkf9MUp = 180.0;
				}
				umaTxAiFLXf = 0.0;
				MRvT9qb5hKh("NewBoltEmbedLength");
				MRvT9qb5hKh("NewBoltHookLength");
			}
			MRvT9qb5hKh("NewBoltKind");
		}
	}

	public double NewBoltEmbedLength
	{
		get
		{
			return LlqTxkf9MUp;
		}
		set
		{
			LlqTxkf9MUp = Math.Max(50.0, value);
			aCeTm5bOT7y = null;
			MRvT9qb5hKh("NewBoltEmbedLength");
		}
	}

	public double NewBoltHookLength
	{
		get
		{
			return umaTxAiFLXf;
		}
		set
		{
			umaTxAiFLXf = Math.Max(0.0, value);
			aCeTm5bOT7y = null;
			MRvT9qb5hKh("NewBoltHookLength");
		}
	}

	public bool BoltPlaceAsGrid
	{
		get
		{
			return vXQTxFOrksG;
		}
		set
		{
			vXQTxFOrksG = value;
			aCeTm5bOT7y = null;
			MRvT9qb5hKh("BoltPlaceAsGrid");
		}
	}

	public string NewBoltDistU
	{
		get
		{
			return qsQTxYa3CUX;
		}
		set
		{
			qsQTxYa3CUX = value ?? "0";
			MRvT9qb5hKh("NewBoltDistU");
		}
	}

	public string NewBoltDistV
	{
		get
		{
			return dtxTxdAshV9;
		}
		set
		{
			dtxTxdAshV9 = value ?? "0";
			MRvT9qb5hKh("NewBoltDistV");
		}
	}

	public ProfileKind NewProfile
	{
		get
		{
			return blyTxpND7rR;
		}
		set
		{
			blyTxpND7rR = value;
			MRvT9qb5hKh("NewProfile");
		}
	}

	public double NewH
	{
		get
		{
			return ql6TxtRRKNm;
		}
		set
		{
			ql6TxtRRKNm = value;
			MRvT9qb5hKh("NewH");
		}
	}

	public double NewB
	{
		get
		{
			return KSITxzgvgey;
		}
		set
		{
			KSITxzgvgey = value;
			MRvT9qb5hKh("NewB");
		}
	}

	public double NewTw
	{
		get
		{
			return qXQTmVTjZfQ;
		}
		set
		{
			qXQTmVTjZfQ = value;
			MRvT9qb5hKh("NewTw");
		}
	}

	public double NewTf
	{
		get
		{
			return H1tTmnLP0qg;
		}
		set
		{
			H1tTmnLP0qg = value;
			MRvT9qb5hKh("NewTf");
		}
	}

	public double GridStep
	{
		get
		{
			return U7PTms0oIWo;
		}
		set
		{
			U7PTms0oIWo = Math.Max(0.5, value);
			MRvT9qb5hKh("GridStep");
		}
	}

	public bool GridSnap
	{
		get
		{
			return hM0TmHVRoAf;
		}
		set
		{
			hM0TmHVRoAf = value;
			MRvT9qb5hKh("GridSnap");
		}
	}

	public bool FilterMember
	{
		get
		{
			return KJ2TmUkKDUx;
		}
		set
		{
			KJ2TmUkKDUx = value;
			MRvT9qb5hKh("FilterMember");
		}
	}

	public bool FilterPlate
	{
		get
		{
			return NApTmLc1CQZ;
		}
		set
		{
			NApTmLc1CQZ = value;
			MRvT9qb5hKh("FilterPlate");
		}
	}

	public bool FilterBolt
	{
		get
		{
			return UDsTmCYXSN3;
		}
		set
		{
			UDsTmCYXSN3 = value;
			MRvT9qb5hKh("FilterBolt");
		}
	}

	public bool FilterWeld
	{
		get
		{
			return JXqTmih3F6J;
		}
		set
		{
			JXqTmih3F6J = value;
			MRvT9qb5hKh("FilterWeld");
		}
	}

	public double CopyDx
	{
		get
		{
			return FxgTmebk1OO;
		}
		set
		{
			FxgTmebk1OO = value;
			MRvT9qb5hKh("CopyDx");
		}
	}

	public double CopyDy
	{
		get
		{
			return UJqTmlvko8y;
		}
		set
		{
			UJqTmlvko8y = value;
			MRvT9qb5hKh("CopyDy");
		}
	}

	public double CopyDz
	{
		get
		{
			return RpNTmMuZnAt;
		}
		set
		{
			RpNTmMuZnAt = value;
			MRvT9qb5hKh("CopyDz");
		}
	}

	public int CopyCount
	{
		get
		{
			return BbiTm9X5tXB;
		}
		set
		{
			BbiTm9X5tXB = Math.Max(1, Math.Min(50, value));
			MRvT9qb5hKh("CopyCount");
		}
	}

	public bool CanUndo => A8aTmxHeoHG.Count > 0;

	public bool CanRedo => B5WTmmMa0c1.Count > 0;

	public HashSet<string> SelectedPartIds
	{
		[CompilerGenerated]
		get
		{
			return VXaTmTm4dqB;
		}
	}

	public PartBase? SelectedPart
	{
		get
		{
			return u2qTm3VYhpr;
		}
		set
		{
			if (u2qTm3VYhpr == value)
			{
				return;
			}
			u2qTm3VYhpr = value;
			if (u2qTm3VYhpr == null || SelectedPartIds.Count > 1)
			{
				if (u2qTm3VYhpr == null && SelectedPartIds.Count <= 1)
				{
					SelectedPartIds.Clear();
				}
			}
			else
			{
				SelectedPartIds.Clear();
				SelectedPartIds.Add(u2qTm3VYhpr.Id);
			}
			MRvT9qb5hKh("SelectedPart");
			MRvT9qb5hKh("SelectedPartId");
			MRvT9qb5hKh("SelectedInfo");
			MRvT9qb5hKh("HasSelection");
			CommandManager.InvalidateRequerySuggested();
		}
	}

	public string SelectedPartId
	{
		get
		{
			PartBase? partBase = u2qTm3VYhpr;
			object obj;
			if (partBase != null)
			{
				obj = partBase.Id;
				if (obj != null)
				{
					goto IL_001b;
				}
			}
			else
			{
				obj = null;
			}
			obj = string.Empty;
			goto IL_001b;
			IL_001b:
			return (string)obj;
		}
	}

	public bool HasSelection
	{
		get
		{
			if (u2qTm3VYhpr == null)
			{
				return SelectedPartIds.Count > 0;
			}
			return true;
		}
	}

	public string SelectedInfo
	{
		get
		{
			if (SelectedPartIds.Count <= 1)
			{
				PartBase partBase = u2qTm3VYhpr;
				BoltGroup g = partBase as BoltGroup;
				if (g == null)
				{
					if (!(u2qTm3VYhpr is MemberPart memberPart))
					{
						if (u2qTm3VYhpr is PlatePart platePart)
						{
							double num = Math.Abs(Polygon2DUtils.n5STJxCdkEP(platePart.Outline)) * platePart.Thickness * 7.85E-06;
							List<PlateHole> holes = ConnectionBomBuilder.rXLTT2sMPSs(platePart, Model, BoltInfos);
							double num2 = ConnectionBomBuilder.FZ3TTrG9XUv(platePart, holes);
							return string.Format(CultureInfo.InvariantCulture, "Số đỉnh: {0}   |   KL: {1:0.##} kg   |   DT sơn: {2:0.###} m²", platePart.Outline.Count, num, num2);
						}
						if (!(u2qTm3VYhpr is WeldPart weldPart))
						{
							return string.Empty;
						}
						return string.Format(CultureInfo.InvariantCulture, "Chiều dài 3D: L = {0:0.#} mm   |   Chiều cao cạnh hàn: hf = {1:0.#} mm", weldPart.Length, weldPart.Size);
					}
					return string.Format(CultureInfo.InvariantCulture, "Cấu kiện chính: {0}   |   Đoạn hiển thị: L = {1:0.#} mm", memberPart.ProfileText, memberPart.Length);
				}
				List<BoltGripInfo> list = BoltInfos.Where((BoltGripInfo i) => i.GroupId == g.Id).ToList();
				if (list.Count == 0)
				{
					return "Chưa có bu lông.";
				}
				double num3 = list.Min((BoltGripInfo i) => i.Grip);
				double num4 = list.Max((BoltGripInfo i) => i.Grip);
				double num5 = list.Max((BoltGripInfo i) => i.SuggestedLength);
				if (g.IsRamsetBolt)
				{
					return string.Format(CultureInfo.InvariantCulture, "BL Ramset cải tạo: {0}×M{1:0}   |   Chiều dài cấy L = {2:0} mm   |   Tổng dài ty ren: {3:0} mm", list.Count, g.Diameter, g.AnchorEmbedLength, num5);
				}
				if (!g.IsAnchorBolt)
				{
					int num6 = Enumerable.Count(list, (BoltGripInfo i) => !i.GripFound);
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "Số lượng: {0}   |   Chiều dày kẹp: {1:0.#}", list.Count, num3));
					if (num4 - num3 > 0.1)
					{
						stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, " – {0:0.#}", num4));
					}
					stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, " mm   |   L đề xuất: {0:0} mm", num5));
					if (num6 > 0)
					{
						stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "\nCảnh báo: {0} bu lông không xuyên qua vật liệu nào.", num6));
					}
					return stringBuilder.ToString();
				}
				return string.Format(CultureInfo.InvariantCulture, "Bu lông neo móng: {0}×M{1:0}   |   Chiều sâu neo L = {2:0} mm (Móc = {3:0} mm)   |   Tổng dài: {4:0} mm", list.Count, g.Diameter, g.AnchorEmbedLength, g.AnchorHookLength, num5);
			}
			return $"Đang chọn {SelectedPartIds.Count} chi tiết. Có thể Xóa, Copy/Rải, Đối xứng X/Y/Z hoặc Dời chỗ hàng loạt.";
		}
	}

	public string Status
	{
		get
		{
			return tFmTmZpQAC1;
		}
		set
		{
			tFmTmZpQAC1 = value;
			MRvT9qb5hKh("Status");
		}
	}

	public ICommand UndoCommand
	{
		[CompilerGenerated]
		get
		{
			return n6vTmPDYVx6;
		}
	}

	public ICommand RedoCommand
	{
		[CompilerGenerated]
		get
		{
			return KW0TmRiSaaG;
		}
	}

	public ICommand DeleteSelectedCommand
	{
		[CompilerGenerated]
		get
		{
			return jhHTmJMA6C8;
		}
	}

	public ICommand AutoWeldSelectedCommand
	{
		[CompilerGenerated]
		get
		{
			return xK8TmDdmkS2;
		}
	}

	public ICommand CopyArrayCommand
	{
		[CompilerGenerated]
		get
		{
			return OZGTmbqngYd;
		}
	}

	public ICommand MoveSelectedCommand
	{
		[CompilerGenerated]
		get
		{
			return Lh6Tmv7wI9W;
		}
	}

	public ICommand MirrorXCommand
	{
		[CompilerGenerated]
		get
		{
			return Wt9TmB67e5b;
		}
	}

	public ICommand MirrorYCommand
	{
		[CompilerGenerated]
		get
		{
			return aAKTmGNmnZ7;
		}
	}

	public ICommand MirrorZCommand
	{
		[CompilerGenerated]
		get
		{
			return mVqTmh8Uh2U;
		}
	}

	public ICommand ClearCommand
	{
		[CompilerGenerated]
		get
		{
			return X1JTmw7Phyx;
		}
	}

	public ICommand LoadSampleCommand
	{
		[CompilerGenerated]
		get
		{
			return qTHTmQBjE4V;
		}
	}

	public ICommand SaveCommand
	{
		[CompilerGenerated]
		get
		{
			return tVHTm6n7pgt;
		}
	}

	public ICommand OpenCommand
	{
		[CompilerGenerated]
		get
		{
			return sIlTmrPuc3p;
		}
	}

	public ICommand FitMemberEndCommand
	{
		[CompilerGenerated]
		get
		{
			return Lt5TmXPFtHf;
		}
	}

	public ICommand FlushMemberTopCommand
	{
		[CompilerGenerated]
		get
		{
			return rHrTm0uTmJd;
		}
	}

	public ICommand AddMemberStiffenersCommand
	{
		[CompilerGenerated]
		get
		{
			return pVbTm28Ubt5;
		}
	}

	public ICommand AddMemberEndPlateCommand
	{
		[CompilerGenerated]
		get
		{
			return PWPTmfVNnM7;
		}
	}

	public ICommand SnapPlateFaceCommand
	{
		[CompilerGenerated]
		get
		{
			return UwiTmIwjsul;
		}
	}

	public ICommand ChamferPlateCopeCommand
	{
		[CompilerGenerated]
		get
		{
			return PQFTmyPaZTF;
		}
	}

	public ICommand InsertPlateVertexCommand
	{
		[CompilerGenerated]
		get
		{
			return iKQTmSycjMi;
		}
	}

	public ICommand DeletePlateVertexCommand
	{
		[CompilerGenerated]
		get
		{
			return amYTmWXo7QD;
		}
	}

	public ICommand RotatePlate90Command
	{
		[CompilerGenerated]
		get
		{
			return mR8Tm8cSpJp;
		}
	}

	public ObservableCollection<DrawingViewDef> Views
	{
		[CompilerGenerated]
		get
		{
			return m9jTmuG0eYW;
		}
	}

	public IReadOnlyList<OptionItem> ViewKindOptions
	{
		[CompilerGenerated]
		get
		{
			return wfhTm1vt9hy;
		}
	}

	public IReadOnlyList<string> PaperOptions
	{
		[CompilerGenerated]
		get
		{
			return EKCTm7DXoBK;
		}
	}

	public IReadOnlyList<OptionItem> ProjectionOptions
	{
		[CompilerGenerated]
		get
		{
			return mXYTmO1m0Tc;
		}
	}

	public ObservableCollection<OptionItem> AvailableSheets
	{
		[CompilerGenerated]
		get
		{
			return bfETmqZRg0t;
		}
	}

	public DrawingSheetSettings Sheet => Model.Sheet;

	public DrawingViewDef? SelectedView
	{
		get
		{
			return nqsTmgPfmED;
		}
		set
		{
			nqsTmgPfmED = value;
			MRvT9qb5hKh("SelectedView");
			MRvT9qb5hKh("HasSelectedView");
		}
	}

	public bool HasSelectedView => nqsTmgPfmED != null;

	public List<DrawingSheetPage> Pages
	{
		[CompilerGenerated]
		get
		{
			return v2fTmavoD4l;
		}
		[CompilerGenerated]
		private set
		{
			v2fTmavoD4l = value;
		}
	}

	public int PageIndex
	{
		get
		{
			return EMETmKuXkDB;
		}
		set
		{
			int eMETmKuXkDB = Math.Max(0, Math.Min(value, Math.Max(0, Pages.Count - 1)));
			EMETmKuXkDB = eMETmKuXkDB;
			MRvT9qb5hKh("PageIndex");
			MRvT9qb5hKh("PageLabel");
			MRvT9qb5hKh("CurrentPage");
		}
	}

	public DrawingSheetPage? CurrentPage
	{
		get
		{
			if (Pages.Count <= 0)
			{
				return null;
			}
			return Pages[Math.Min(EMETmKuXkDB, Pages.Count - 1)];
		}
	}

	public string PageLabel
	{
		get
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
			object obj;
			if (Pages.Count != 0)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(12, 3);
				defaultInterpolatedStringHandler.AppendLiteral("Trang ");
				defaultInterpolatedStringHandler.AppendFormatted(EMETmKuXkDB + 1);
				defaultInterpolatedStringHandler.AppendLiteral("/");
				defaultInterpolatedStringHandler.AppendFormatted(Pages.Count);
				defaultInterpolatedStringHandler.AppendLiteral("  –  ");
				DrawingSheetPage? currentPage = CurrentPage;
				if (currentPage == null)
				{
					obj = null;
				}
				else
				{
					obj = currentPage.ViewNames;
					if (obj != null)
					{
						goto IL_007b;
					}
				}
				obj = new List<string>();
				goto IL_007b;
			}
			return "Trang 0/0";
			IL_007b:
			defaultInterpolatedStringHandler.AppendFormatted(string.Join(", ", (IEnumerable<string?>)obj));
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
	}

	public bool DrawingActive
	{
		[CompilerGenerated]
		get
		{
			return AbATmEVaopZ;
		}
		[CompilerGenerated]
		set
		{
			AbATmEVaopZ = value;
		}
	}

	public ICommand AddViewCommand
	{
		[CompilerGenerated]
		get
		{
			return eNVTmoGDj7O;
		}
		[CompilerGenerated]
		private set
		{
			eNVTmoGDj7O = value;
		}
	}

	public ICommand RemoveViewCommand
	{
		[CompilerGenerated]
		get
		{
			return xL3TmkhEegx;
		}
		[CompilerGenerated]
		private set
		{
			xL3TmkhEegx = value;
		}
	}

	public ICommand RefreshDrawingCommand
	{
		[CompilerGenerated]
		get
		{
			return nyTTmA7BvA2;
		}
		[CompilerGenerated]
		private set
		{
			nyTTmA7BvA2 = value;
		}
	}

	public ICommand PrevPageCommand
	{
		[CompilerGenerated]
		get
		{
			return y8ITmF9ITHR;
		}
		[CompilerGenerated]
		private set
		{
			y8ITmF9ITHR = value;
		}
	}

	public ICommand NextPageCommand
	{
		[CompilerGenerated]
		get
		{
			return Y7eTmYKUruT;
		}
		[CompilerGenerated]
		private set
		{
			Y7eTmYKUruT = value;
		}
	}

	public ICommand ExportCadCommand
	{
		[CompilerGenerated]
		get
		{
			return yxHTmd7M9Ns;
		}
		[CompilerGenerated]
		private set
		{
			yxHTmd7M9Ns = value;
		}
	}

	public ICommand ExportPlateShopCommand
	{
		[CompilerGenerated]
		get
		{
			return wyPTmpEXJsT;
		}
		[CompilerGenerated]
		private set
		{
			wyPTmpEXJsT = value;
		}
	}

	public ICommand ResetViewEditsCommand
	{
		[CompilerGenerated]
		get
		{
			return wDyTmtWqvHu;
		}
		[CompilerGenerated]
		private set
		{
			wDyTmtWqvHu = value;
		}
	}

	public double NewWeldSize
	{
		get
		{
			return f3CTmzXKJ22;
		}
		set
		{
			f3CTmzXKJ22 = Math.Max(1.0, value);
			MRvT9qb5hKh("NewWeldSize");
		}
	}

	public string ConnectionName
	{
		get
		{
			return Model.Name;
		}
		set
		{
			Model.Name = ((!string.IsNullOrWhiteSpace(value)) ? value.Trim() : "LK");
			MRvT9qb5hKh("ConnectionName");
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	public event Action? SceneRebuilt
	{
		[CompilerGenerated]
		add
		{
			Action action = sdbTxQlmpuP;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref sdbTxQlmpuP, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = sdbTxQlmpuP;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref sdbTxQlmpuP, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action? SampleLoaded
	{
		[CompilerGenerated]
		add
		{
			Action action = BhwTx6j925y;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref BhwTx6j925y, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = BhwTx6j925y;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref BhwTx6j925y, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action? DrawingRebuilt
	{
		[CompilerGenerated]
		add
		{
			Action action = Qd6Tm49uF33;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref Qd6Tm49uF33, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = Qd6Tm49uF33;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref Qd6Tm49uF33, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public List<PartBase> hVrTMI08sXP()
	{
		List<PartBase> list = Parts.Where((PartBase partBase_1) => SelectedPartIds.Contains(partBase_1.Id)).ToList();
		if (list.Count == 0 && u2qTm3VYhpr != null)
		{
			list.Add(u2qTm3VYhpr);
		}
		return list;
	}

	public void ODdTMy7oQuJ(IEnumerable<KeyValuePair<string, string>> ienumerable_0)
	{
		string iX3hj27IHsC = Sheet.TargetSheetNumber;
		AvailableSheets.Clear();
		AvailableSheets.Add(new OptionItem("__AUTO__", "<Tạo Sheet mới tự động>"));
		AvailableSheets.Add(new OptionItem("__VIEW_ONLY__", "<Chỉ tạo Drafting View>"));
		if (ienumerable_0 != null)
		{
			foreach (KeyValuePair<string, string> item in ienumerable_0)
			{
				if (!string.IsNullOrWhiteSpace(item.Key))
				{
					string string_ = ((!string.IsNullOrWhiteSpace(item.Value)) ? (item.Key + " - " + item.Value) : item.Key);
					AvailableSheets.Add(new OptionItem(item.Key, string_));
				}
			}
		}
		if (!AvailableSheets.Any((OptionItem o) => string.Equals(o.Value as string, iX3hj27IHsC, StringComparison.OrdinalIgnoreCase)))
		{
			Sheet.TargetSheetNumber = "__AUTO__";
		}
		else
		{
			Sheet.TargetSheetNumber = iX3hj27IHsC;
		}
	}

	private void odxTMSQbkhf()
	{
		ResetViewEditsCommand = new DetailerRelayCommand((object? object_1) =>
		{
			LFZT9VdXJUy();
		});
		AddViewCommand = new DetailerRelayCommand((object? object_1) =>
		{
			yqBTMu9GvrO();
		});
		RemoveViewCommand = new DetailerRelayCommand((object? object_1) =>
		{
			sKUTMO9yF7H();
		}, (object? object_1) => SelectedView != null);
		RefreshDrawingCommand = new DetailerRelayCommand((object? object_1) =>
		{
			IPRTMqB3E3x();
		});
		PrevPageCommand = new DetailerRelayCommand((object? object_1) =>
		{
			PageIndex--;
		}, (object? object_1) => EMETmKuXkDB > 0);
		NextPageCommand = new DetailerRelayCommand((object? object_1) =>
		{
			PageIndex++;
		}, (object? object_1) => EMETmKuXkDB < Pages.Count - 1);
		ExportCadCommand = new DetailerRelayCommand((object? object_1) =>
		{
			fdgTMgmTbu0();
		});
		ExportPlateShopCommand = new DetailerRelayCommand((object? object_1) =>
		{
			kmITMaq44hO();
		});
	}

	private void T62TMWI6Ms3()
	{
		foreach (DrawingViewDef view in Views)
		{
			view.PropertyChanged -= ChtTM80JDGZ;
		}
		Views.Clear();
		if (Model.Views.Count == 0)
		{
			Model.Views.AddRange(DrawingViewDefFactory.Create());
		}
		foreach (DrawingViewDef view2 in Model.Views)
		{
			view2.PropertyChanged += ChtTM80JDGZ;
			Views.Add(view2);
		}
		Model.Sheet.PropertyChanged -= FghTM50I2HF;
		Model.Sheet.PropertyChanged += FghTM50I2HF;
		SelectedView = Views.FirstOrDefault();
		MRvT9qb5hKh("Sheet");
	}

	private void ChtTM80JDGZ(object? sender, PropertyChangedEventArgs e)
	{
		if (!(e.PropertyName == "DisplayText") && !(e.PropertyName == "CanSection") && DrawingActive)
		{
			IPRTMqB3E3x();
		}
	}

	private void FghTM50I2HF(object? sender, PropertyChangedEventArgs e)
	{
		if (!(e.PropertyName == "TargetSheetNumber") && !(e.PropertyName == "SheetPrefix") && DrawingActive)
		{
			IPRTMqB3E3x();
		}
	}

	public void yqBTMu9GvrO()
	{
		DrawingViewDef drawingViewDef_ = new DrawingViewDef
		{
			Name = "MẶT CẮT " + (Enumerable.Count(Views, (DrawingViewDef x) => x.IsSection) + 1) + "-" + (Enumerable.Count(Views, (DrawingViewDef x) => x.IsSection) + 1),
			Kind = DrawingViewKind.Front,
			Scale = Model.Sheet.FrameScale,
			IsSection = true,
			SectionPos = 0.0
		};
		TurTM7FSFQe(drawingViewDef_);
		Status = "Đã thêm hình chiếu mới (mặc định: mặt cắt đứng tại Y = 0). Chỉnh hướng nhìn / vị trí cắt bên dưới.";
	}

	public void lmTTM1HVWZ2(double double_16, double double_17)
	{
		DrawingViewDef drawingViewDef = new DrawingViewDef
		{
			Name = "HÌNH CHIẾU 3D " + (Enumerable.Count(Views, (DrawingViewDef x) => x.Kind == DrawingViewKind.Custom) + 1),
			Kind = DrawingViewKind.Custom,
			Yaw = Math.Round(double_16, 1),
			Pitch = Math.Round(double_17, 1),
			Scale = Model.Sheet.FrameScale,
			ShowHidden = false,
			ShowDims = false
		};
		TurTM7FSFQe(drawingViewDef);
		Status = string.Format(CultureInfo.InvariantCulture, "Đã thêm hình chiếu theo góc nhìn 3D (yaw {0:0.#}°, pitch {1:0.#}°).", drawingViewDef.Yaw, drawingViewDef.Pitch);
	}

	private void TurTM7FSFQe(DrawingViewDef drawingViewDef_1)
	{
		Model.Views.Add(drawingViewDef_1);
		drawingViewDef_1.PropertyChanged += ChtTM80JDGZ;
		Views.Add(drawingViewDef_1);
		SelectedView = drawingViewDef_1;
		if (DrawingActive)
		{
			IPRTMqB3E3x();
		}
	}

	public void sKUTMO9yF7H()
	{
		DrawingViewDef selectedView = SelectedView;
		if (selectedView != null)
		{
			selectedView.PropertyChanged -= ChtTM80JDGZ;
			Model.Views.Remove(selectedView);
			Views.Remove(selectedView);
			SelectedView = Views.FirstOrDefault();
			if (DrawingActive)
			{
				IPRTMqB3E3x();
			}
		}
	}

	public void IPRTMqB3E3x()
	{
		try
		{
			Stopwatch stopwatch = Stopwatch.StartNew();
			List<ProjectedDrawingView> list = new List<ProjectedDrawingView>();
			for (int i = 0; i < Views.Count; i++)
			{
				list.Add(ConnectionDrawingAnnotator.jfwTc0lu9vc(Model, Solids, BoltInfos, Views[i], Model.Sheet, i));
			}
			ConnectionDrawingAnnotator.rVqTc2akBTD(list, Model.Sheet);
			List<ProjectedDrawingView> collection = ConnectionBomBuilder.CvCTTu1XGjH(Model, BoltInfos, Model.Sheet, list.Count);
			list.AddRange(collection);
			ConnectionBomResult bom = ((!Model.Sheet.ShowBomTable) ? null : ConnectionBomBuilder.FcbTTWAb5rp(Model, BoltInfos, Model.Sheet.GroupIdenticalPlates));
			Pages = DrawingSheetLayoutEngine.OCST3prSsYo(list, Model.Sheet, Model.Name, bom);
			PageIndex = Math.Min(EMETmKuXkDB, Math.Max(0, Pages.Count - 1));
			int num = Pages.Sum((DrawingSheetPage p) => p.Scene.Lines.Count);
			Status = string.Format(CultureInfo.InvariantCulture, "Bản vẽ: {0} hình chiếu, {1} trang, {2} nét ({3} ms).", list.Count, Pages.Count, num, stopwatch.ElapsedMilliseconds);
		}
		catch (Exception ex)
		{
			Pages = new List<DrawingSheetPage>();
			Status = "Lỗi tạo hình chiếu: " + ex.Message;
		}
		MRvT9qb5hKh("PageLabel");
		MRvT9qb5hKh("CurrentPage");
		Qd6Tm49uF33?.Invoke();
	}

	private void fdgTMgmTbu0()
	{
		if (Pages.Count == 0)
		{
			IPRTMqB3E3x();
		}
		try
		{
			Status = AutoCadComInterop.Export(Pages, Model.Sheet.FrameScale, Model.Name);
		}
		catch (Exception ex)
		{
			Status = "Lỗi xuất AutoCAD: " + ex.Message;
		}
	}

	private void kmITMaq44hO()
	{
		try
		{
			Status = ConnectionBomBuilder.pFKTT7blxf6(Model, BoltInfos, Model.Sheet);
		}
		catch (Exception ex)
		{
			Status = "Lỗi xuất Shop bản mã: " + ex.Message;
		}
	}

	private DrawingViewDef? q95TMKhDe6k(int int_2)
	{
		if (int_2 < 0 || int_2 >= Views.Count)
		{
			return CurrentPage?.Placements.FirstOrDefault((SheetViewPlacement p) => p.JiVT3QQGQI8 == int_2)?.uJWT3XIls78;
		}
		return Views[int_2];
	}

	public void WG3TMEPmJ2U(PickedMembersResult pickedMembersResult_0)
	{
		if (pickedMembersResult_0 == null || pickedMembersResult_0.Members.Count == 0)
		{
			return;
		}
		List<MemberPart> list = Model.Members.ToList();
		cnSTjVyUHAV = true;
		try
		{
			HashSet<MemberPart> l1DhjSZgnnp = new HashSet<MemberPart>();
			foreach (MemberPart member in pickedMembersResult_0.Members)
			{
				V3 gPchju3jCXa = (member.End - member.Start).Normalize();
				MemberPart memberPart = (from om in list
					where !l1DhjSZgnnp.Contains(om)
					orderby Math.Abs(V3.Dot((om.End - om.Start).Normalize(), gPchju3jCXa)) descending
					select om).FirstOrDefault((MemberPart om) => Math.Abs(V3.Dot((om.End - om.Start).Normalize(), gPchju3jCXa)) > 0.85);
				if (memberPart != null)
				{
					l1DhjSZgnnp.Add(memberPart);
					double h = memberPart.H;
					double b = memberPart.B;
					double tw = memberPart.Tw;
					double tf = memberPart.Tf;
					memberPart.H = member.H;
					memberPart.B = member.B;
					memberPart.Tw = member.Tw;
					memberPart.Tf = member.Tf;
					MemberFitHelper.DyATPCLZ59b(Model, memberPart, h, b, tw, tf);
				}
			}
		}
		finally
		{
			cnSTjVyUHAV = false;
		}
		foreach (MemberPart item in list)
		{
			item.PropertyChanged -= c4UT9NaDs5Y;
			Parts.Remove(item);
		}
		Model.Members.Clear();
		Model.HasRevitOrigin = true;
		Model.OriginXMm = Math.Round(pickedMembersResult_0.OriginMm.X, 1);
		Model.OriginYMm = Math.Round(pickedMembersResult_0.OriginMm.Y, 1);
		Model.OriginZMm = Math.Round(pickedMembersResult_0.OriginMm.Z, 1);
		for (int num = 0; num < pickedMembersResult_0.Members.Count; num++)
		{
			MemberPart memberPart2 = pickedMembersResult_0.Members[num];
			memberPart2.SyncSectionSnapshot();
			Model.Members.Add(memberPart2);
			memberPart2.PropertyChanged += c4UT9NaDs5Y;
			Parts.Insert(num, memberPart2);
		}
		MemberFitHelper.eQ5TPeyTxR1(Model);
		ndhT9m9YmWY();
		SelectedPart = pickedMembersResult_0.Members.FirstOrDefault();
		mwpT9ueRfrs();
		if (!string.IsNullOrWhiteSpace(pickedMembersResult_0.Message))
		{
			Status = pickedMembersResult_0.Message;
		}
	}

	public void TUsTM4iVJvD(List<TagMoveOffset> list_5)
	{
		foreach (TagMoveOffset m in list_5)
		{
			DrawingViewDef drawingViewDef = q95TMKhDe6k(m.GBpTLTyVRYy);
			if (drawingViewDef != null)
			{
				ManualTag manualTag = drawingViewDef.ManualTags?.FirstOrDefault((ManualTag x) => "MT|" + x.Id == m.Key);
				if (manualTag == null)
				{
					TagOverride orAddTag = drawingViewDef.GetOrAddTag(m.Key);
					orAddTag.Dx = Math.Round(m.Dx, 2);
					orAddTag.Dy = Math.Round(m.Dy, 2);
					orAddTag.Hidden = false;
				}
				else
				{
					manualTag.Dx = Math.Round(m.Dx, 2);
					manualTag.Dy = Math.Round(m.Dy, 2);
				}
			}
		}
		IPRTMqB3E3x();
		Status = $"Đã di chuyển {list_5.Count} nhãn.";
	}

	public void mXgTMoId6pH(TagAnchorMove tagAnchorMove_0)
	{
		if (tagAnchorMove_0 == null)
		{
			return;
		}
		DrawingViewDef drawingViewDef = q95TMKhDe6k(tagAnchorMove_0.m9MTLPyAsPi);
		if (drawingViewDef == null)
		{
			return;
		}
		ManualTag manualTag = drawingViewDef.ManualTags?.FirstOrDefault((ManualTag x) => "MT|" + x.Id == tagAnchorMove_0.Key);
		if (manualTag == null)
		{
			TagOverride orAddTag = drawingViewDef.GetOrAddTag(tagAnchorMove_0.Key);
			if (!(Math.Abs(orAddTag.Dx) >= 1E-06) && Math.Abs(orAddTag.Dy) < 1E-06)
			{
				orAddTag.Dx = Math.Round(tagAnchorMove_0.tb8TLDfiFJy, 2);
				orAddTag.Dy = Math.Round(tagAnchorMove_0.IUSTLbZI8vh, 2);
			}
			orAddTag.AnchorDx = Math.Round(tagAnchorMove_0.erATLRAhP5j, 2);
			orAddTag.AnchorDy = Math.Round(tagAnchorMove_0.uAETLJQ9YoG, 2);
			orAddTag.Hidden = false;
		}
		else
		{
			if (Math.Abs(manualTag.Dx) < 1E-06 && Math.Abs(manualTag.Dy) < 1E-06)
			{
				manualTag.Dx = Math.Round(tagAnchorMove_0.tb8TLDfiFJy, 2);
				manualTag.Dy = Math.Round(tagAnchorMove_0.IUSTLbZI8vh, 2);
			}
			manualTag.AnchorDx = Math.Round(tagAnchorMove_0.erATLRAhP5j, 2);
			manualTag.AnchorDy = Math.Round(tagAnchorMove_0.uAETLJQ9YoG, 2);
		}
		IPRTMqB3E3x();
		Status = "Đã dời vị trí đặt chân mũi tên Leader của nhãn.";
	}

	public void TO2TMkYttZh(int int_2, bool bool_10, double double_16, int int_3, double double_17)
	{
		DrawingViewDef drawingViewDef = q95TMKhDe6k(int_2);
		if (drawingViewDef == null || !drawingViewDef.CanSection)
		{
			return;
		}
		ViewProjectionFrame frame = drawingViewDef.GetFrame();
		V3 v = (bool_10 ? frame.Up : frame.Right);
		V3 a = v * ((int_3 < 0) ? (-1.0) : 1.0);
		V3 v2 = v * double_16;
		DrawingViewKind kind;
		double value;
		if (V3.Dot(a, V3.UnitY) <= 0.9)
		{
			if (V3.Dot(a, -V3.UnitY) <= 0.9)
			{
				if (V3.Dot(a, -V3.UnitX) <= 0.9)
				{
					if (V3.Dot(a, V3.UnitX) <= 0.9)
					{
						if (V3.Dot(a, -V3.UnitZ) <= 0.9)
						{
							kind = DrawingViewKind.Bottom;
							value = v2.Z;
						}
						else
						{
							kind = DrawingViewKind.Top;
							value = v2.Z;
						}
					}
					else
					{
						kind = DrawingViewKind.Left;
						value = v2.X;
					}
				}
				else
				{
					kind = DrawingViewKind.Right;
					value = v2.X;
				}
			}
			else
			{
				kind = DrawingViewKind.Back;
				value = v2.Y;
			}
		}
		else
		{
			kind = DrawingViewKind.Front;
			value = v2.Y;
		}
		int value2 = Enumerable.Count(Views, (DrawingViewDef x) => x.IsSection) + 1;
		DrawingViewDef drawingViewDef2 = new DrawingViewDef
		{
			Name = $"MẶT CẮT {value2}-{value2}",
			Kind = kind,
			Scale = drawingViewDef.Scale,
			IsSection = true,
			SectionPos = Math.Round(value, 1),
			SectionDepth = Math.Round(Math.Max(0.0, double_17), 1),
			ParentViewName = drawingViewDef.Name
		};
		TurTM7FSFQe(drawingViewDef2);
		string value3 = ((drawingViewDef2.SectionDepth <= 0.0) ? "không giới hạn độ sâu" : $"độ sâu vùng nhìn {drawingViewDef2.SectionDepth:0} mm");
		Status = $"Đã tạo [{drawingViewDef2.Name}] từ [{drawingViewDef.Name}] tại tọa độ cắt {drawingViewDef2.SectionPos:0.#} mm ({value3}).";
	}

	public void CqWTMAlW31W(List<DimMoveOffset> list_5)
	{
		foreach (DimMoveOffset m in list_5)
		{
			DrawingViewDef drawingViewDef = q95TMKhDe6k(m.WjYTLGbgY1n);
			if (drawingViewDef == null)
			{
				continue;
			}
			if (!m.tObTLhMaDQI)
			{
				drawingViewDef.GetOrAddDim(m.Key).Pos = Math.Round(m.pQLTLwBpk8n, 1);
				continue;
			}
			ManualDim manualDim = drawingViewDef.ManualDims.FirstOrDefault((ManualDim x) => "M|" + x.Id == m.Key);
			if (manualDim != null)
			{
				manualDim.Pos = Math.Round(m.pQLTLwBpk8n, 1);
			}
		}
		IPRTMqB3E3x();
		Status = $"Đã dời {list_5.Count} đường kích thước.";
	}

	public void xxuTMFsGgLL(BlockMoveInfo blockMoveInfo_0)
	{
		if (blockMoveInfo_0 != null && !string.IsNullOrEmpty(blockMoveInfo_0.nlPTLrSGHvD))
		{
			DrawingSheetSettings sheet = Model.Sheet;
			if (sheet.BlockOffsets == null)
			{
				sheet.BlockOffsets = new Dictionary<string, V2>();
			}
			Model.Sheet.BlockOffsets.TryGetValue(blockMoveInfo_0.nlPTLrSGHvD, out var value);
			Model.Sheet.BlockOffsets[blockMoveInfo_0.nlPTLrSGHvD] = new V2(Math.Round(value.X + blockMoveInfo_0.dt1TL0eOrTP, 2), Math.Round(value.Y + blockMoveInfo_0.P9BTL25vV9d, 2));
			IPRTMqB3E3x();
			Status = $"Đã dời khung [{blockMoveInfo_0.lBXTLXhf6cA}] thêm ({blockMoveInfo_0.dt1TL0eOrTP:0.#}, {blockMoveInfo_0.P9BTL25vV9d:0.#}) mm giấy.";
		}
	}

	public void l8oTMY8NOBp(List<SheetAnnotationLayer> list_5)
	{
		int num = 0;
		foreach (SheetAnnotationLayer a in list_5)
		{
			DrawingViewDef drawingViewDef = q95TMKhDe6k(a.hwDT3L0Xrdm);
			if (drawingViewDef == null)
			{
				continue;
			}
			if (a.Kind != AnnItemKind.Dim)
			{
				if (!a.jHJT3ifqYgH || drawingViewDef.ManualTags == null)
				{
					drawingViewDef.GetOrAddTag(a.Key).Hidden = true;
				}
				else
				{
					drawingViewDef.ManualTags.RemoveAll((ManualTag x) => "MT|" + x.Id == a.Key);
				}
			}
			else if (!a.jHJT3ifqYgH)
			{
				drawingViewDef.GetOrAddDim(a.Key).Hidden = true;
			}
			else
			{
				drawingViewDef.ManualDims.RemoveAll((ManualDim x) => "M|" + x.Id == a.Key);
			}
			num++;
		}
		IPRTMqB3E3x();
		Status = $"Đã xóa / ẩn {num} chú thích. Bấm \"Khôi phục\" để lấy lại kết quả tự động.";
	}

	public void XJwTMdYsswJ(SheetAnnotationLayer sheetAnnotationLayer_0, string string_5)
	{
		DrawingViewDef drawingViewDef = q95TMKhDe6k(sheetAnnotationLayer_0.hwDT3L0Xrdm);
		if (drawingViewDef == null)
		{
			return;
		}
		string_5 = (string_5 ?? string.Empty).Trim();
		if (sheetAnnotationLayer_0.jHJT3ifqYgH)
		{
			ManualDim manualDim = drawingViewDef.ManualDims.FirstOrDefault((ManualDim x) => "M|" + x.Id == sheetAnnotationLayer_0.Key);
			if (manualDim != null)
			{
				manualDim.Text = string_5;
			}
		}
		else
		{
			drawingViewDef.GetOrAddDim(sheetAnnotationLayer_0.Key).Text = string_5;
		}
		IPRTMqB3E3x();
	}

	public void r2MTMpiEOYi(SheetAnnotationLayer sheetAnnotationLayer_0, string string_5)
	{
		DrawingViewDef drawingViewDef = q95TMKhDe6k(sheetAnnotationLayer_0.hwDT3L0Xrdm);
		if (drawingViewDef == null)
		{
			return;
		}
		string_5 = (string_5 ?? string.Empty).Trim();
		if (!string.IsNullOrEmpty(string_5))
		{
			ManualTag manualTag = drawingViewDef.ManualTags?.FirstOrDefault((ManualTag x) => "MT|" + x.Id == sheetAnnotationLayer_0.Key);
			if (manualTag == null)
			{
				drawingViewDef.GetOrAddTag(sheetAnnotationLayer_0.Key).Text = string_5;
			}
			else
			{
				manualTag.Text = string_5;
			}
			IPRTMqB3E3x();
			Status = "Đã cập nhật nội dung nhãn = \"" + string_5 + "\".";
		}
	}

	public void s7DTMt8UUUC(int int_2, bool bool_10, V2 v2_0, double double_16, double double_17)
	{
		DrawingViewDef drawingViewDef = q95TMKhDe6k(int_2);
		if (drawingViewDef != null)
		{
			DrawingViewDef drawingViewDef2 = drawingViewDef;
			if (drawingViewDef2.ManualTags == null)
			{
				drawingViewDef2.ManualTags = new List<ManualTag>();
			}
			string text = ConnectionDrawingAnnotator.OHcTcqdEKsd(Model, Solids, BoltInfos, drawingViewDef, Model.Sheet, v2_0, bool_10, NewWeldSize);
			drawingViewDef.ManualTags.Add(new ManualTag
			{
				IsWeld = bool_10,
				AnchorX = Math.Round(v2_0.X, 2),
				AnchorY = Math.Round(v2_0.Y, 2),
				Dx = Math.Round(double_16, 2),
				Dy = Math.Round(double_17, 2),
				Text = text
			});
			IPRTMqB3E3x();
			Status = (bool_10 ? $"Đã đặt ký hiệu đường hàn thủ công [{text}] trên \"{drawingViewDef.Name}\". (Double-click vào nhãn để sửa chữ nếu cần)." : $"Đã đặt nhãn bản mã / cấu kiện [{text}] trên \"{drawingViewDef.Name}\". (Double-click vào nhãn để sửa chữ nếu cần).");
		}
	}

	public void YC2TMzPEnPr(int int_2, List<V2[]> list_5, bool bool_10, double double_16)
	{
		DrawingViewDef drawingViewDef = q95TMKhDe6k(int_2);
		if (drawingViewDef == null)
		{
			return;
		}
		foreach (V2[] item in list_5)
		{
			if (!((!bool_10) ? (Math.Abs(item[1].Y - item[0].Y) < 0.5) : (Math.Abs(item[1].X - item[0].X) < 0.5)))
			{
				drawingViewDef.ManualDims.Add(new ManualDim
				{
					X1 = Math.Round(item[0].X, 2),
					Y1 = Math.Round(item[0].Y, 2),
					X2 = Math.Round(item[1].X, 2),
					Y2 = Math.Round(item[1].Y, 2),
					Horizontal = bool_10,
					Pos = Math.Round(double_16, 1)
				});
			}
		}
		IPRTMqB3E3x();
		Status = "Đã thêm dim thủ công vào \"" + drawingViewDef.Name + "\". Click tiếp để dim chuỗi, Esc / chuột phải để kết thúc.";
	}

	public void LFZT9VdXJUy()
	{
		DrawingViewDef selectedView = SelectedView;
		if (selectedView != null)
		{
			selectedView.TagOverrides.Clear();
			selectedView.DimOverrides.Clear();
			selectedView.ManualDims.Clear();
			selectedView.ManualTags?.Clear();
		}
		Model.Sheet.BlockOffsets?.Clear();
		IPRTMqB3E3x();
		Status = ((selectedView == null) ? "Đã khôi phục bố cục hình chiếu và bảng thống kê tự động." : ("Đã khôi phục bố cục hình chiếu, bảng thống kê và chú thích tự động (\"" + selectedView.Name + "\")."));
	}

	public void kubT9n3Yqk0(PartPlane partPlane_1, V2 v2_0, V2 v2_1)
	{
		V2 v = v2_1 - v2_0;
		if (v.Length >= 1.0)
		{
			double double_ = YH8T9eMEFwH(partPlane_1);
			bool flag;
			WeldPart weldPart;
			if (!(flag = SolidPrimitiveBuilder.DRlTDGW78tM(Solids, partPlane_1, v2_0, v2_1, double_, out var enCbf1hPFLQchpxxOReX_)))
			{
				V3 start = PartPlaneHelper.CspTPVf2uGx(partPlane_1, v2_0, double_);
				V3 end = PartPlaneHelper.CspTPVf2uGx(partPlane_1, v2_1, double_);
				V2 v2 = new V2(0.0 - v.Y, v.X) * (1.0 / v.Length);
				V3 leg2Dir = PartPlaneHelper.yRxTZtIs2jy(partPlane_1) * v2.X + PartPlaneHelper.hgkTZzDFgQu(partPlane_1) * v2.Y;
				weldPart = new WeldPart
				{
					Name = Model.NextName("W"),
					Size = NewWeldSize,
					Start = start,
					End = end,
					Leg1Dir = PartPlaneHelper.bT8TZpUt0cK(partPlane_1),
					Leg2Dir = leg2Dir
				};
			}
			else
			{
				weldPart = new WeldPart
				{
					Name = Model.NextName("W"),
					Size = NewWeldSize,
					Start = enCbf1hPFLQchpxxOReX_.D8thPY1kiEo,
					End = enCbf1hPFLQchpxxOReX_.End,
					Leg1Dir = enCbf1hPFLQchpxxOReX_.roVhPdZvsX8,
					Leg2Dir = enCbf1hPFLQchpxxOReX_.U60hPpQVymZ
				};
			}
			Ml8T9B2L255(weldPart);
			Status = ((!flag) ? string.Format(CultureInfo.InvariantCulture, "Đã thêm đường hàn {0} hf={1:0.#}, L={2:0} mm. Dùng \"Đảo chân\" nếu sai phía.", weldPart.Name, weldPart.Size, weldPart.Length) : string.Format(CultureInfo.InvariantCulture, "Đã thêm đường hàn {0} hf={1:0.#}, L={2:0} mm (đã tự bắt dính giao tuyến tiếp xúc 3D).", weldPart.Name, weldPart.Size, weldPart.Length));
		}
	}

	public void hVAT9sYOg7y(string string_5, V3 v3_0, V3 v3_1, bool bool_10)
	{
		if ((!bool_10 && (string.IsNullOrEmpty(string_5) || !(string_5 == wmqTx1Yqglq))) || !SolidPrimitiveBuilder.RvHTDwJSSy9(Solids, v3_0, v3_1, 80.0, out var enCbf1hPFLQchpxxOReX_, out var string_6))
		{
			if (string.IsNullOrEmpty(string_5))
			{
				if (!SolidPrimitiveBuilder.RvHTDwJSSy9(Solids, v3_0, v3_1, 45.0, out var enCbf1hPFLQchpxxOReX_2, out string_6))
				{
					wmqTx1Yqglq = string.Empty;
					Status = "Hàn 3D: Hãy click vào Chi tiết thứ 1 rồi Chi tiết thứ 2 (hoặc giữ Shift + Click vào cạnh 3D màu cam).";
					return;
				}
				wmqTx1Yqglq = string.Empty;
				WeldPart weldPart = w1aT9C4L060(enCbf1hPFLQchpxxOReX_2);
				Ml8T9B2L255(weldPart);
				Status = string.Format(CultureInfo.InvariantCulture, "Đã đặt đường hàn 3D {0} (hf={1:0.#}, L={2:0} mm) dọc cạnh 3D và đồng bộ sang 2D.", weldPart.Name, weldPart.Size, weldPart.Length);
				return;
			}
			PartBase partBase = Parts.FirstOrDefault((PartBase p) => p.Id == string_5);
			if (partBase != null && partBase.Kind != PartKind.Bolt && partBase.Kind != PartKind.Weld)
			{
				if (!string.IsNullOrEmpty(wmqTx1Yqglq))
				{
					string string_7 = wmqTx1Yqglq;
					wmqTx1Yqglq = string.Empty;
					if (uLtT9UBAf3Q(string_7, string_5) == 0 && SolidPrimitiveBuilder.RvHTDwJSSy9(Solids, v3_0, v3_1, 60.0, out var enCbf1hPFLQchpxxOReX_3, out string_6))
					{
						WeldPart weldPart2 = w1aT9C4L060(enCbf1hPFLQchpxxOReX_3);
						Ml8T9B2L255(weldPart2);
						Status = string.Format(CultureInfo.InvariantCulture, "Hai chi tiết cách xa nhau; đã đặt đường hàn 3D {0} (hf={1:0.#}, L={2:0} mm) trên cạnh vừa chọn.", weldPart2.Name, weldPart2.Size, weldPart2.Length);
					}
				}
				else
				{
					wmqTx1Yqglq = string_5;
					UJFT96roToU(string_5);
					Status = $"Hàn 3D (Tekla): Đã chọn chi tiết 1 [{partBase.Name}]. Click tiếp vào chi tiết thứ 2 tiếp xúc với [{partBase.Name}] để tự động hàn (hoặc Click lần nữa / Shift+Click vào cạnh 3D để đặt 1 đường hàn).";
				}
			}
			else
			{
				Status = "Hãy chọn Cấu kiện hoặc Bản mã để tạo đường hàn 3D.";
			}
		}
		else
		{
			wmqTx1Yqglq = string.Empty;
			WeldPart weldPart3 = w1aT9C4L060(enCbf1hPFLQchpxxOReX_);
			Ml8T9B2L255(weldPart3);
			Status = string.Format(CultureInfo.InvariantCulture, "Đã đặt đường hàn 3D {0} (hf={1:0.#}, L={2:0} mm) dọc cạnh 3D và đồng bộ sang 2D.", weldPart3.Name, weldPart3.Size, weldPart3.Length);
		}
	}

	public void WqxT9HTtfWF()
	{
		List<PartBase> list = (from p in hVrTMI08sXP()
			where p.Kind == PartKind.Member || p.Kind == PartKind.Plate
			select p).ToList();
		if (list.Count != 0)
		{
			int num = 0;
			if (list.Count != 1)
			{
				for (int num2 = 0; num2 < list.Count; num2++)
				{
					for (int num3 = num2 + 1; num3 < list.Count; num3++)
					{
						num += uLtT9UBAf3Q(list[num2].Id, list[num3].Id, bool_10: true);
					}
				}
				if (num <= 0)
				{
					Status = "Không tìm thấy cạnh giao tiếp xúc mới giữa các chi tiết đang chọn.";
					return;
				}
				mwpT9ueRfrs();
				Status = $"Đã tự động tạo {num} đường hàn 3D (hf={NewWeldSize:0.#}) giữa {list.Count} chi tiết đang chọn và đồng bộ sang 2D.";
				return;
			}
			PartBase I3ghjk2VT5i = list[0];
			foreach (PartBase item in Parts.Where((PartBase p) =>
			{
				if (!(p.Id != I3ghjk2VT5i.Id))
				{
					return false;
				}
				return p.Kind == PartKind.Member || p.Kind == PartKind.Plate;
			}).ToList())
			{
				num += uLtT9UBAf3Q(I3ghjk2VT5i.Id, item.Id, bool_10: true);
			}
			if (num <= 0)
			{
				Status = "Không tìm thấy bề mặt tiếp xúc (≤ 3mm) quanh [" + I3ghjk2VT5i.Name + "] hoặc các đường hàn đã tồn tại.";
				return;
			}
			mwpT9ueRfrs();
			Status = $"Đã tự động tạo {num} đường hàn 3D (hf={NewWeldSize:0.#}) quanh [{I3ghjk2VT5i.Name}] và đồng bộ sang 2D.";
		}
		else
		{
			Status = "Hãy chọn ít nhất 1 Bản mã hoặc Cấu kiện để tự động tạo đường hàn tiếp xúc 3D.";
		}
	}

	private int uLtT9UBAf3Q(string string_5, string string_6, bool bool_10 = false)
	{
		PartSolid partSolid = Solids.FirstOrDefault((PartSolid s) => s.PartId == string_5);
		PartSolid partSolid2 = Solids.FirstOrDefault((PartSolid s) => s.PartId == string_6);
		if (partSolid == null || partSolid2 == null)
		{
			return 0;
		}
		List<SolidPrimitiveBuilder.EnCbf1hPFLQchpxxOReX> list = SolidPrimitiveBuilder.Qb5TDRoqHdd(partSolid, partSolid2, 3.5);
		int num = 0;
		WeldPart selectedPart = null;
		foreach (SolidPrimitiveBuilder.EnCbf1hPFLQchpxxOReX item in list)
		{
			if (!J5mT9LOJ0gb(item))
			{
				WeldPart weldPart = w1aT9C4L060(item);
				Model.Add(weldPart);
				bhgT9jtae9H(weldPart);
				selectedPart = weldPart;
				num++;
			}
		}
		if (!bool_10)
		{
			if (num <= 0)
			{
				Status = "Không tìm thấy giao tuyến tiếp xúc mới (≤ 3.5mm) giữa 2 chi tiết vừa chọn.";
			}
			else
			{
				SelectedPart = selectedPart;
				mwpT9ueRfrs();
				PartBase partBase = Parts.FirstOrDefault((PartBase p) => p.Id == string_5);
				PartBase partBase2 = Parts.FirstOrDefault((PartBase p) => p.Id == string_6);
				Status = $"Đã tự động tạo {num} đường hàn 3D (hf={NewWeldSize:0.#}) giữa [{partBase?.Name}] và [{partBase2?.Name}] — đã đồng bộ sang 2D.";
			}
		}
		return num;
	}

	private bool J5mT9LOJ0gb(SolidPrimitiveBuilder.EnCbf1hPFLQchpxxOReX enCbf1hPFLQchpxxOReX_0)
	{
		V3 v = (enCbf1hPFLQchpxxOReX_0.D8thPY1kiEo + enCbf1hPFLQchpxxOReX_0.End) * 0.5;
		V3 a = (enCbf1hPFLQchpxxOReX_0.End - enCbf1hPFLQchpxxOReX_0.D8thPY1kiEo).Normalize();
		foreach (WeldPart weld in Model.Welds)
		{
			if (weld.Length < 1.0)
			{
				continue;
			}
			V3 b = (weld.End - weld.Start).Normalize();
			if (!(Math.Abs(V3.Dot(a, b)) < 0.95))
			{
				V3 v2 = (weld.Start + weld.End) * 0.5;
				if (!((v - v2).Length >= 8.0))
				{
					return true;
				}
			}
		}
		return false;
	}

	private WeldPart w1aT9C4L060(SolidPrimitiveBuilder.EnCbf1hPFLQchpxxOReX enCbf1hPFLQchpxxOReX_0)
	{
		return new WeldPart
		{
			Name = Model.NextName("W"),
			Size = NewWeldSize,
			Start = enCbf1hPFLQchpxxOReX_0.D8thPY1kiEo,
			End = enCbf1hPFLQchpxxOReX_0.End,
			Leg1Dir = enCbf1hPFLQchpxxOReX_0.roVhPdZvsX8,
			Leg2Dir = enCbf1hPFLQchpxxOReX_0.U60hPpQVymZ
		};
	}

	public GenericConnectionViewModel()
	{
		n6vTmPDYVx6 = new DetailerRelayCommand((object? object_1) =>
		{
			Undo();
		}, (object? object_1) => CanUndo);
		KW0TmRiSaaG = new DetailerRelayCommand((object? object_1) =>
		{
			Redo();
		}, (object? object_1) => CanRedo);
		jhHTmJMA6C8 = new DetailerRelayCommand((object? object_1) =>
		{
			ti1T90rf7V5();
		}, (object? object_1) => HasSelection);
		xK8TmDdmkS2 = new DetailerRelayCommand((object? object_1) =>
		{
			WqxT9HTtfWF();
		}, (object? object_1) => HasSelection);
		OZGTmbqngYd = new DetailerRelayCommand((object? object_1) =>
		{
			iTaT9SHVTGp();
		}, (object? object_1) => HasSelection);
		Lh6Tmv7wI9W = new DetailerRelayCommand((object? object_1) =>
		{
			AhlT9WKmQLV();
		}, (object? object_1) => HasSelection);
		Wt9TmB67e5b = new DetailerRelayCommand((object? object_1) =>
		{
			nMFT98XuPRH(0);
		}, (object? object_1) => HasSelection);
		aAKTmGNmnZ7 = new DetailerRelayCommand((object? object_1) =>
		{
			nMFT98XuPRH(1);
		}, (object? object_1) => HasSelection);
		mVqTmh8Uh2U = new DetailerRelayCommand((object? object_1) =>
		{
			nMFT98XuPRH(2);
		}, (object? object_1) => HasSelection);
		X1JTmw7Phyx = new DetailerRelayCommand((object? object_1) =>
		{
			eaQT9556cQM();
		});
		qTHTmQBjE4V = new DetailerRelayCommand((object? object_1) =>
		{
			PJ3T9iZyTr5();
		});
		tVHTm6n7pgt = new DetailerRelayCommand((object? object_1) =>
		{
			IuyT97HbNm3();
		});
		sIlTmrPuc3p = new DetailerRelayCommand((object? object_1) =>
		{
			dYJT9OeSrgj();
		});
		Lt5TmXPFtHf = new DetailerRelayCommand((object? object_1) =>
		{
			eMRT9cxthse((object_1 as MemberPart) ?? (SelectedPart as MemberPart));
		});
		rHrTm0uTmJd = new DetailerRelayCommand((object? object_1) =>
		{
			UYbT9TJ5fDA((object_1 as MemberPart) ?? (SelectedPart as MemberPart));
		});
		pVbTm28Ubt5 = new DetailerRelayCommand((object? object_1) =>
		{
			p9XT93hvL1r((object_1 as MemberPart) ?? (SelectedPart as MemberPart));
		});
		PWPTmfVNnM7 = new DetailerRelayCommand((object? object_1) =>
		{
			STDT9ZlckL5((object_1 as MemberPart) ?? (SelectedPart as MemberPart));
		});
		UwiTmIwjsul = new DetailerRelayCommand((object? object_1) =>
		{
			VvQT9PTwfkI((object_1 as PlatePart) ?? (SelectedPart as PlatePart));
		});
		PQFTmyPaZTF = new DetailerRelayCommand((object? object_1) =>
		{
			k1kT9R7ZhVB((object_1 as PlatePart) ?? (SelectedPart as PlatePart));
		});
		iKQTmSycjMi = new DetailerRelayCommand((object? object_1) =>
		{
			TtQT9DgZ2su((object_1 as PlatePart) ?? (SelectedPart as PlatePart));
		});
		amYTmWXo7QD = new DetailerRelayCommand((object? object_1) =>
		{
			kF8T9byQemD((object_1 as PlatePart) ?? (SelectedPart as PlatePart));
		});
		mR8Tm8cSpJp = new DetailerRelayCommand((object? object_1) =>
		{
			Eh0T9vnmsPR((object_1 as PlatePart) ?? (SelectedPart as PlatePart));
		});
		odxTMSQbkhf();
		FcwT9xNBcvA(ConnectionSampleCatalog.xLJTPWkUZEw(), bool_10: true);
	}

	public void PJ3T9iZyTr5()
	{
		ConnectionSample uEjOUcTPvNugDkxJrtt5 = SelectedSample ?? SampleCatalog.FirstOrDefault();
		if (uEjOUcTPvNugDkxJrtt5 != null)
		{
			FcwT9xNBcvA(uEjOUcTPvNugDkxJrtt5.Factory());
			Status = "Đã nạp mẫu [" + uEjOUcTPvNugDkxJrtt5.DisplayText + "]. Chọn chi tiết trên Canvas / Danh sách để hiệu chỉnh thông số.";
			BhwTx6j925y?.Invoke();
		}
	}

	public double YH8T9eMEFwH(PartPlane partPlane_1)
	{
		return partPlane_1 switch
		{
			PartPlane.XZ => DepthXZ, 
			PartPlane.YZ => DepthYZ, 
			_ => DepthXY, 
		};
	}

	public void xbvT9lS8tQV(PlatePart platePart_0)
	{
		if (!bvpTmNbXWKC && !string.IsNullOrEmpty(lEpTmjitmtJ) && (A8aTmxHeoHG.Count == 0 || A8aTmxHeoHG[A8aTmxHeoHG.Count - 1] != lEpTmjitmtJ))
		{
			A8aTmxHeoHG.Add(lEpTmjitmtJ);
			if (A8aTmxHeoHG.Count > 50)
			{
				A8aTmxHeoHG.RemoveAt(0);
			}
			B5WTmmMa0c1.Clear();
			MRvT9qb5hKh("CanUndo");
			MRvT9qb5hKh("CanRedo");
		}
		Xe7Tmc8WEgV = true;
	}

	public void Pt2T9MLZ5Gc()
	{
		Xe7Tmc8WEgV = false;
		lEpTmjitmtJ = JsonConvert.SerializeObject(Model);
		CommandManager.InvalidateRequerySuggested();
	}

	public void Undo()
	{
		if (A8aTmxHeoHG.Count != 0)
		{
			string string_ = A8aTmxHeoHG[A8aTmxHeoHG.Count - 1];
			A8aTmxHeoHG.RemoveAt(A8aTmxHeoHG.Count - 1);
			if (!string.IsNullOrEmpty(lEpTmjitmtJ))
			{
				B5WTmmMa0c1.Add(lEpTmjitmtJ);
			}
			rEKT99diKC4(string_, "Đã hoàn tác (Ctrl+Z).");
		}
	}

	public void Redo()
	{
		if (B5WTmmMa0c1.Count != 0)
		{
			string string_ = B5WTmmMa0c1[B5WTmmMa0c1.Count - 1];
			B5WTmmMa0c1.RemoveAt(B5WTmmMa0c1.Count - 1);
			if (!string.IsNullOrEmpty(lEpTmjitmtJ))
			{
				A8aTmxHeoHG.Add(lEpTmjitmtJ);
			}
			rEKT99diKC4(string_, "Đã làm lại (Ctrl+Y).");
		}
	}

	private void rEKT99diKC4(string string_5, string string_6)
	{
		try
		{
			ConnectionModel connectionModel = JsonConvert.DeserializeObject<ConnectionModel>(string_5);
			if (connectionModel != null)
			{
				bvpTmNbXWKC = true;
				try
				{
					FcwT9xNBcvA(connectionModel);
					lEpTmjitmtJ = string_5;
					Status = string_6;
				}
				finally
				{
					bvpTmNbXWKC = false;
				}
				MRvT9qb5hKh("CanUndo");
				MRvT9qb5hKh("CanRedo");
				CommandManager.InvalidateRequerySuggested();
			}
		}
		catch (Exception ex)
		{
			Status = "Lỗi khôi phục lịch sử: " + ex.Message;
		}
	}

	public void FcwT9xNBcvA(ConnectionModel connectionModel_1, bool bool_10 = false)
	{
		if (bool_10 || bvpTmNbXWKC || string.IsNullOrEmpty(lEpTmjitmtJ))
		{
			if (bool_10)
			{
				A8aTmxHeoHG.Clear();
				B5WTmmMa0c1.Clear();
			}
		}
		else
		{
			A8aTmxHeoHG.Add(lEpTmjitmtJ);
			if (A8aTmxHeoHG.Count > 50)
			{
				A8aTmxHeoHG.RemoveAt(0);
			}
			B5WTmmMa0c1.Clear();
		}
		foreach (PartBase part in Parts)
		{
			part.PropertyChanged -= c4UT9NaDs5Y;
		}
		Parts.Clear();
		Model = connectionModel_1 ?? new ConnectionModel();
		if (!bvpTmNbXWKC)
		{
			MemberFitHelper.eQ5TPeyTxR1(Model);
			SolidPrimitiveBuilder.uYuTDh79Mi8(Model);
		}
		foreach (MemberPart member in Model.Members)
		{
			member.SyncSectionSnapshot();
		}
		foreach (BoltGroup bolt in Model.Bolts)
		{
			bolt.SyncSpecFromPoints();
		}
		foreach (PartBase allPart in Model.AllParts)
		{
			bhgT9jtae9H(allPart);
		}
		aCeTm5bOT7y = null;
		SelectedPartIds.Clear();
		PartBase selectedPart = Model.Bolts.FirstOrDefault((BoltGroup b) => b.IsAnchorOrRamset) ?? Parts.FirstOrDefault();
		SelectedPart = selectedPart;
		ndhT9m9YmWY();
		T62TMWI6Ms3();
		MRvT9qb5hKh("ConnectionName");
		lEpTmjitmtJ = JsonConvert.SerializeObject(Model);
		MRvT9qb5hKh("CanUndo");
		MRvT9qb5hKh("CanRedo");
		mwpT9ueRfrs();
	}

	private void ndhT9m9YmWY()
	{
		PlatePart platePart = Model.Plates.FirstOrDefault((PlatePart x) => x.Plane == PartPlane.XZ);
		PlatePart platePart2 = Model.Plates.FirstOrDefault((PlatePart x) => x.Plane == PartPlane.YZ);
		PlatePart platePart3 = Model.Plates.FirstOrDefault((PlatePart x) => x.Plane == PartPlane.XY);
		DepthXZ = platePart?.Depth ?? 0.0;
		DepthYZ = platePart2?.Depth ?? 0.0;
		DepthXY = platePart3?.Depth ?? 0.0;
	}

	private void bhgT9jtae9H(PartBase partBase_1)
	{
		if (partBase_1 is MemberPart { SyncedH: <=0.0 } memberPart)
		{
			memberPart.SyncSectionSnapshot();
		}
		partBase_1.PropertyChanged += c4UT9NaDs5Y;
		Parts.Add(partBase_1);
	}

	private void c4UT9NaDs5Y(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "DisplayText" || e.PropertyName == "SpanU" || e.PropertyName == "SpanV" || e.PropertyName == "VerticesText" || cnSTjVyUHAV)
		{
			return;
		}
		int num = 0;
		MemberPart memberPart = null;
		if (sender is MemberPart memberPart2)
		{
			if (!(e.PropertyName == "Profile"))
			{
				if (e.PropertyName == "H" || e.PropertyName == "B" || e.PropertyName == "Tw" || e.PropertyName == "Tf")
				{
					if (!(memberPart2.SyncedH <= 0.0) && memberPart2.SyncedB > 0.0)
					{
						cnSTjVyUHAV = true;
						try
						{
							num = MemberFitHelper.DyATPCLZ59b(Model, memberPart2, memberPart2.SyncedH, memberPart2.SyncedB, memberPart2.SyncedTw, memberPart2.SyncedTf);
							ndhT9m9YmWY();
						}
						finally
						{
							cnSTjVyUHAV = false;
						}
						memberPart = memberPart2;
					}
					memberPart2.SyncSectionSnapshot();
				}
			}
			else
			{
				cnSTjVyUHAV = true;
				try
				{
					num = MemberFitHelper.RaHTPLYw6VR(Model, memberPart2, memberPart2.SyncedProfile);
					ndhT9m9YmWY();
				}
				finally
				{
					cnSTjVyUHAV = false;
				}
				memberPart = memberPart2;
				memberPart2.SyncSectionSnapshot();
			}
		}
		mwpT9ueRfrs();
		if (memberPart != null && num > 0)
		{
			Status = $"Đã tự động điều chỉnh {num} chi tiết liên kết bám theo tiết diện mới của [{memberPart.Name}] ({memberPart.ProfileText}).";
		}
	}

	public void eMRT9cxthse(MemberPart? memberPart_0)
	{
		if (memberPart_0 != null)
		{
			if (MemberFitHelper.WMsTPlVD7DS(Model, memberPart_0, out var string_))
			{
				mwpT9ueRfrs();
			}
			Status = string_;
		}
	}

	public void UYbT9TJ5fDA(MemberPart? memberPart_0)
	{
		if (memberPart_0 != null)
		{
			if (MemberFitHelper.WG2TPMnYST7(Model, memberPart_0, out var string_))
			{
				ndhT9m9YmWY();
				mwpT9ueRfrs();
			}
			Status = string_;
		}
	}

	public void p9XT93hvL1r(MemberPart? memberPart_0)
	{
		if (memberPart_0 == null)
		{
			return;
		}
		if (MemberFitHelper.Oo8TP9VJwe2(Model, memberPart_0, NewThickness, out var list_, out var string_))
		{
			foreach (PlatePart item in list_)
			{
				bhgT9jtae9H(item);
			}
			if (list_.Count > 0)
			{
				SelectedPartIds.Clear();
				foreach (PlatePart item2 in list_)
				{
					SelectedPartIds.Add(item2.Id);
				}
				SelectedPart = list_[0];
			}
			ndhT9m9YmWY();
			mwpT9ueRfrs();
		}
		Status = string_;
	}

	public void STDT9ZlckL5(MemberPart? memberPart_0)
	{
		if (memberPart_0 == null)
		{
			return;
		}
		if (MemberFitHelper.kmkTPx4NGH8(Model, memberPart_0, NewThickness, NewBoltDiameter, NewBoltGrade, out PlatePart plate, out BoltGroup bolts, out string string_))
		{
			if (plate != null)
			{
				bhgT9jtae9H(plate);
			}
			if (bolts != null)
			{
				bhgT9jtae9H(bolts);
			}
			if (plate != null)
			{
				SelectedPartIds.Clear();
				SelectedPartIds.Add(plate.Id);
				SelectedPart = plate;
			}
			ndhT9m9YmWY();
			mwpT9ueRfrs();
		}
		Status = string_;
	}

	public void VvQT9PTwfkI(PlatePart? platePart_0)
	{
		if (platePart_0 != null)
		{
			if (MemberFitHelper.U2nTPm78WNL(Model, platePart_0, out var string_))
			{
				ndhT9m9YmWY();
				mwpT9ueRfrs();
			}
			Status = string_;
		}
	}

	public void k1kT9R7ZhVB(PlatePart? platePart_0, double double_16 = 15.0)
	{
		if (platePart_0 != null)
		{
			if (!platePart_0.ToggleWebCopeChamfers(double_16))
			{
				Status = $"Bản mã {platePart_0.Name} quá nhỏ để vát góc {double_16:0}mm.";
			}
			else
			{
				mwpT9ueRfrs();
				Status = ((platePart_0.Outline.Count <= 4) ? ("Đã khôi phục " + platePart_0.Name + " về hình chữ nhật 4 đỉnh.") : $"Đã vát góc Cope {double_16:0}×{double_16:0}mm cho bản mã {platePart_0.Name} ({platePart_0.Outline.Count} đỉnh).");
			}
		}
	}

	public void QdlT9JNr7ox(PlatePart? platePart_0, int int_2, double double_16 = 15.0, double double_17 = 15.0)
	{
		if (platePart_0 != null && platePart_0.ChamferVertex(int_2, double_16, double_17))
		{
			mwpT9ueRfrs();
			Status = $"Đã vát góc đỉnh #{int_2 + 1} của {platePart_0.Name} ({double_16:0}×{double_17:0} mm).";
		}
	}

	public void TtQT9DgZ2su(PlatePart? platePart_0, int int_2 = -1)
	{
		if (platePart_0 != null)
		{
			int num = platePart_0.InsertVertexOnEdge(int_2);
			if (num >= 0)
			{
				mwpT9ueRfrs();
				Status = $"Đã chèn thêm đỉnh #{num + 1} vào {platePart_0.Name} (tổng {platePart_0.Outline.Count} đỉnh). Kéo đỉnh màu vàng trên Canvas 2D để tạo hình.";
			}
		}
	}

	public void kF8T9byQemD(PlatePart? platePart_0, int int_2 = -1)
	{
		if (platePart_0 != null)
		{
			if (!platePart_0.DeleteVertexAt(int_2))
			{
				Status = "Đa giác bản mã " + platePart_0.Name + " cần tối thiểu 3 đỉnh.";
				return;
			}
			mwpT9ueRfrs();
			Status = $"Đã xóa 1 đỉnh của {platePart_0.Name} (còn {platePart_0.Outline.Count} đỉnh).";
		}
	}

	public void Eh0T9vnmsPR(PlatePart? platePart_0)
	{
		if (platePart_0 != null)
		{
			platePart_0.RotateInPlane();
			mwpT9ueRfrs();
			Status = $"Đã xoay bản mã {platePart_0.Name} một góc 90° trong mặt phẳng {platePart_0.Plane}.";
		}
	}

	private void Ml8T9B2L255(PartBase partBase_1, bool bool_10 = true)
	{
		Model.Add(partBase_1);
		bhgT9jtae9H(partBase_1);
		if (bool_10)
		{
			SelectedPartIds.Clear();
			SelectedPartIds.Add(partBase_1.Id);
			SelectedPart = partBase_1;
		}
		mwpT9ueRfrs();
	}

	public void SjRT9G1L0iq(PartPlane partPlane_1, List<V2> list_5)
	{
		PlatePart platePart = new PlatePart
		{
			Name = Model.NextName("PL"),
			Plane = partPlane_1,
			Depth = YH8T9eMEFwH(partPlane_1),
			Thickness = NewThickness,
			Side = NewSide,
			Outline = Polygon2DUtils.P6FTJmIlNxC(list_5)
		};
		Ml8T9B2L255(platePart);
		Status = $"Đã thêm bản mã {platePart.Name} ({platePart.SpanU:0.#}×{platePart.SpanV:0.#} mm) trên {PartPlaneHelper.Label(partPlane_1)}.";
	}

	public void ztLT9hSvFWv(PartPlane partPlane_1, V2 v2_0)
	{
		double num = Model.Plates.FirstOrDefault((PlatePart pl) => pl.Plane == partPlane_1 && Polygon2DUtils.RILTJjwnsS3(pl.Outline, v2_0))?.Depth ?? YH8T9eMEFwH(partPlane_1);
		string prefix;
		if (NewBoltKind == BoltKind.Ramset)
		{
			prefix = "RS";
		}
		else
		{
			prefix = ((NewBoltKind != BoltKind.AnchorL) ? "B" : "AB");
		}
		if (!BoltPlaceAsGrid)
		{
			BoltGroup boltGroup = aCeTm5bOT7y;
			if (boltGroup == null || boltGroup.Plane != partPlane_1 || Math.Abs(boltGroup.Depth - num) > 1E-06 || boltGroup.BoltType != NewBoltKind || !Model.Bolts.Contains(boltGroup))
			{
				boltGroup = new BoltGroup
				{
					Name = Model.NextName(prefix),
					Plane = partPlane_1,
					Depth = num,
					Diameter = NewBoltDiameter,
					Grade = NewBoltGrade,
					HeadSide = ThicknessSide.Negative,
					BoltType = NewBoltKind,
					AnchorEmbedLength = NewBoltEmbedLength,
					AnchorHookLength = ((NewBoltKind != BoltKind.Ramset) ? NewBoltHookLength : 0.0)
				};
				boltGroup.Points.Add(v2_0);
				boltGroup.SyncSpecFromPoints();
				aCeTm5bOT7y = boltGroup;
				Ml8T9B2L255(boltGroup);
			}
			else
			{
				if (boltGroup.Points.Any((V2 p) => (p - v2_0).Length < 0.5))
				{
					return;
				}
				boltGroup.Points.Add(v2_0);
				boltGroup.SyncSpecFromPoints();
				boltGroup.NotifyGeometryChanged();
				SelectedPart = boltGroup;
				MRvT9qb5hKh("SelectedInfo");
			}
			Status = $"Nhóm {boltGroup.KindLabel} {boltGroup.Name}: {boltGroup.Points.Count}×M{boltGroup.Diameter:0}.";
		}
		else
		{
			BoltGroup boltGroup2 = new BoltGroup
			{
				Name = Model.NextName(prefix),
				Plane = partPlane_1,
				Depth = num,
				Diameter = NewBoltDiameter,
				Grade = NewBoltGrade,
				HeadSide = ThicknessSide.Negative,
				BoltType = NewBoltKind,
				AnchorEmbedLength = NewBoltEmbedLength,
				AnchorHookLength = ((NewBoltKind != BoltKind.Ramset) ? NewBoltHookLength : 0.0)
			};
			boltGroup2.OriginU = Math.Round(v2_0.X, 1);
			boltGroup2.OriginV = Math.Round(v2_0.Y, 1);
			boltGroup2.DistUSpec = NewBoltDistU;
			boltGroup2.DistVSpec = NewBoltDistV;
			boltGroup2.RebuildGridPoints();
			aCeTm5bOT7y = boltGroup2;
			Ml8T9B2L255(boltGroup2);
			Status = $"Đã tạo nhóm {boltGroup2.KindLabel} {boltGroup2.Name}: {boltGroup2.Points.Count}×M{boltGroup2.Diameter:0} (U: \"{boltGroup2.DistUSpec}\", V: \"{boltGroup2.DistVSpec}\") tại cao độ {num:0.#} mm.";
		}
	}

	public void Nx0T9w0YQI8(BoltGroup? boltGroup_1)
	{
		if (boltGroup_1 == null)
		{
			return;
		}
		V2 DgfhNCRegl3 = new V2(boltGroup_1.OriginU, boltGroup_1.OriginV);
		PlatePart platePart = (from pl in Model.Plates
			where pl.Plane == boltGroup_1.Plane && pl.Outline.Count >= 3
			orderby (!Polygon2DUtils.RILTJjwnsS3(pl.Outline, DgfhNCRegl3)) ? 1 : 0, Math.Abs(pl.Depth - boltGroup_1.Depth)
			select pl).FirstOrDefault();
		if (platePart == null)
		{
			Status = "Không tìm thấy bản mã cùng mặt phẳng để căn tâm.";
			return;
		}
		double num = Math.Round(0.5 * (platePart.Outline.Min((V2 p) => p.X) + platePart.Outline.Max((V2 p) => p.X)), 1);
		double num2 = Math.Round(0.5 * (platePart.Outline.Min((V2 p) => p.Y) + platePart.Outline.Max((V2 p) => p.Y)), 1);
		boltGroup_1.Depth = platePart.Depth;
		boltGroup_1.OriginU = num;
		boltGroup_1.OriginV = num2;
		boltGroup_1.RebuildGridPoints();
		Status = $"Đã căn tâm nhóm bu lông {boltGroup_1.Name} vào tâm bản mã {platePart.Name} ({num:0.#}, {num2:0.#}).";
	}

	public void FHQT9QpLiaD(PartPlane partPlane_1, V2 v2_0, V2 v2_1)
	{
		double double_ = YH8T9eMEFwH(partPlane_1);
		V3 start = PartPlaneHelper.CspTPVf2uGx(partPlane_1, v2_0, double_);
		V3 end = PartPlaneHelper.CspTPVf2uGx(partPlane_1, v2_1, double_);
		MemberPart memberPart = new MemberPart
		{
			Name = Model.NextName("M"),
			Profile = NewProfile,
			H = NewH,
			B = NewB,
			Tw = NewTw,
			Tf = NewTf
		};
		memberPart.Start = start;
		memberPart.End = end;
		Ml8T9B2L255(memberPart);
		Status = $"Đã thêm cấu kiện {memberPart.Name} [{memberPart.ProfileText}], L = {memberPart.Length:0} mm.";
	}

	public void UJFT96roToU(string string_5, bool bool_10 = false)
	{
		if (!bool_10)
		{
			SelectedPartIds.Clear();
			if (!string.IsNullOrEmpty(string_5))
			{
				SelectedPartIds.Add(string_5);
			}
			SelectedPart = ((!string.IsNullOrEmpty(string_5)) ? Parts.FirstOrDefault((PartBase p) => p.Id == string_5) : null);
		}
		else
		{
			if (!string.IsNullOrEmpty(string_5))
			{
				if (!SelectedPartIds.Contains(string_5))
				{
					SelectedPartIds.Add(string_5);
				}
				else
				{
					SelectedPartIds.Remove(string_5);
				}
			}
			u2qTm3VYhpr = Parts.FirstOrDefault((PartBase p) => p.Id == string_5 && SelectedPartIds.Contains(p.Id)) ?? Parts.FirstOrDefault((PartBase p) => SelectedPartIds.Contains(p.Id));
		}
		krFT9XjLDWP();
	}

	public void FCLT9rhIfST(List<string> list_5, bool bool_10)
	{
		if (!bool_10)
		{
			SelectedPartIds.Clear();
		}
		foreach (string item in list_5)
		{
			if (!string.IsNullOrEmpty(item))
			{
				SelectedPartIds.Add(item);
			}
		}
		u2qTm3VYhpr = Parts.FirstOrDefault((PartBase partBase_1) => SelectedPartIds.Contains(partBase_1.Id));
		krFT9XjLDWP();
		Status = ((SelectedPartIds.Count <= 0) ? "Không có chi tiết nào thỏa điều kiện trong khung quét." : $"Đã chọn {SelectedPartIds.Count} chi tiết.");
	}

	private void krFT9XjLDWP()
	{
		MRvT9qb5hKh("SelectedPart");
		MRvT9qb5hKh("SelectedPartId");
		MRvT9qb5hKh("SelectedInfo");
		MRvT9qb5hKh("HasSelection");
		CommandManager.InvalidateRequerySuggested();
	}

	public void ti1T90rf7V5()
	{
		List<PartBase> list = hVrTMI08sXP();
		if (list.Count == 0)
		{
			return;
		}
		foreach (PartBase item in list)
		{
			item.PropertyChanged -= c4UT9NaDs5Y;
			Model.Remove(item);
			Parts.Remove(item);
			if (item == aCeTm5bOT7y)
			{
				aCeTm5bOT7y = null;
			}
		}
		SelectedPartIds.Clear();
		SelectedPart = null;
		mwpT9ueRfrs();
		Status = ((list.Count != 1) ? $"Đã xóa {list.Count} chi tiết." : $"Đã xóa {list[0].KindLabel.ToLowerInvariant()} {list[0].Name}.");
	}

	private static string X4ET92owMOD(PartBase partBase_1)
	{
		return partBase_1.Kind switch
		{
			PartKind.Bolt => "B", 
			PartKind.Member => "M", 
			PartKind.Plate => "PL", 
			_ => "W", 
		};
	}

	private V3 E4HT9fu1oMc(PartBase partBase_1, V3 v3_0)
	{
		PartPlane? partPlane;
		if (partBase_1 is PlatePart platePart)
		{
			partPlane = platePart.Plane;
		}
		else
		{
			partPlane = ((!(partBase_1 is BoltGroup boltGroup)) ? ((PartPlane?)null) : new PartPlane?(boltGroup.Plane));
		}
		if (partPlane != PartPlane.YZ)
		{
			if (partPlane == PartPlane.XZ && ActivePlane == PartPlane.XZ && Math.Abs(v3_0.Z) < 0.0001 && Math.Abs(v3_0.Y) > 0.0001)
			{
				return new V3(v3_0.X, 0.0, v3_0.Y);
			}
		}
		else if (ActivePlane == PartPlane.YZ || (Math.Abs(v3_0.Y) < 0.0001 && Math.Abs(v3_0.Z) < 0.0001 && Math.Abs(v3_0.X) > 0.0001))
		{
			double y = ((Math.Abs(v3_0.X) <= 0.0001) ? v3_0.Y : v3_0.X);
			double z;
			if (Math.Abs(v3_0.Z) <= 0.0001)
			{
				z = ((!(Math.Abs(v3_0.X) <= 0.0001)) ? v3_0.Y : 0.0);
			}
			else
			{
				z = v3_0.Z;
			}
			return new V3(0.0, y, z);
		}
		return v3_0;
	}

	private int eMCT9IPVwWX(PartBase partBase_1, int int_2)
	{
		PartPlane? partPlane;
		if (partBase_1 is PlatePart platePart)
		{
			partPlane = platePart.Plane;
		}
		else
		{
			partPlane = ((partBase_1 is BoltGroup boltGroup) ? new PartPlane?(boltGroup.Plane) : ((PartPlane?)null));
		}
		if (partPlane != PartPlane.YZ)
		{
			if (partPlane == PartPlane.XZ && int_2 == 1 && ActivePlane == PartPlane.XZ && partBase_1 is PlatePart platePart2 && platePart2.Outline.Count >= 3 && Math.Abs(platePart2.Outline.Average((V2 pt) => pt.Y)) > 2.0 && Math.Abs(platePart2.Depth) < 25.0)
			{
				return 2;
			}
		}
		else
		{
			if (int_2 == 0 && ActivePlane == PartPlane.YZ)
			{
				return 1;
			}
			if (int_2 == 0 && partBase_1 is PlatePart platePart3 && platePart3.Outline.Count >= 3 && Math.Abs(platePart3.Outline.Average((V2 pt) => pt.X)) > 2.0 && Math.Abs(platePart3.Depth) < 25.0)
			{
				return 1;
			}
		}
		return int_2;
	}

	public void n7vT9yO8HUO(PlatePart platePart_0, V2 v2_0)
	{
		if (platePart_0 != null && v2_0.Length >= 0.001)
		{
			PlatePart platePart = (PlatePart)platePart_0.CloneWithNewName(Model.NextName("PL"));
			for (int i = 0; i < platePart.Outline.Count; i++)
			{
				platePart.Outline[i] = new V2(Math.Round(platePart.Outline[i].X + v2_0.X, 2), Math.Round(platePart.Outline[i].Y + v2_0.Y, 2));
			}
			Ml8T9B2L255(platePart);
			Status = $"Đã sao chép bản mã {platePart_0.Name} → {platePart.Name} theo Δ=({v2_0.X:0.#}, {v2_0.Y:0.#}) mm.";
		}
	}

	public void iTaT9SHVTGp()
	{
		List<PartBase> list = hVrTMI08sXP();
		if (list.Count == 0)
		{
			return;
		}
		V3 v3_ = new V3(CopyDx, CopyDy, CopyDz);
		if (v3_.Length >= 0.001)
		{
			List<PartBase> list2 = new List<PartBase>();
			for (int i = 1; i <= CopyCount; i++)
			{
				foreach (PartBase item in list)
				{
					V3 deltaMm = E4HT9fu1oMc(item, v3_) * i;
					PartBase partBase = item.CloneWithNewName(Model.NextName(X4ET92owMOD(item)));
					partBase.Translate(deltaMm);
					Model.Add(partBase);
					bhgT9jtae9H(partBase);
					list2.Add(partBase);
				}
			}
			SelectedPartIds.Clear();
			foreach (PartBase item2 in list2)
			{
				SelectedPartIds.Add(item2.Id);
			}
			u2qTm3VYhpr = list2.FirstOrDefault();
			krFT9XjLDWP();
			mwpT9ueRfrs();
			Status = $"Đã copy / rải thêm {list2.Count} chi tiết (bước Δ=({CopyDx:0.#}, {CopyDy:0.#}, {CopyDz:0.#}) mm × {CopyCount}).";
		}
		else
		{
			Status = "Hãy nhập khoảng cách ΔX, ΔY hoặc ΔZ khác 0 để Copy / Rải.";
		}
	}

	public void AhlT9WKmQLV()
	{
		List<PartBase> list = hVrTMI08sXP();
		if (list.Count == 0)
		{
			return;
		}
		V3 v3_ = new V3(CopyDx, CopyDy, CopyDz);
		if (!(v3_.Length >= 0.001))
		{
			return;
		}
		foreach (PartBase item in list)
		{
			V3 deltaMm = E4HT9fu1oMc(item, v3_);
			item.PropertyChanged -= c4UT9NaDs5Y;
			item.Translate(deltaMm);
			item.PropertyChanged += c4UT9NaDs5Y;
		}
		mwpT9ueRfrs();
		Status = $"Đã dời chỗ {list.Count} chi tiết theo Δ=({CopyDx:0.#}, {CopyDy:0.#}, {CopyDz:0.#}) mm.";
	}

	public void nMFT98XuPRH(int int_2)
	{
		List<PartBase> list = hVrTMI08sXP();
		if (list.Count == 0)
		{
			return;
		}
		List<PartBase> list2 = new List<PartBase>();
		foreach (PartBase item in list)
		{
			int axis = eMCT9IPVwWX(item, int_2);
			PartBase partBase = item.CloneWithNewName(Model.NextName(X4ET92owMOD(item)));
			partBase.Mirror(axis);
			Model.Add(partBase);
			bhgT9jtae9H(partBase);
			list2.Add(partBase);
		}
		SelectedPartIds.Clear();
		foreach (PartBase item2 in list2)
		{
			SelectedPartIds.Add(item2.Id);
		}
		u2qTm3VYhpr = list2.FirstOrDefault();
		krFT9XjLDWP();
		mwpT9ueRfrs();
		string value = int_2 switch
		{
			1 => "Y = 0", 
			0 => "X = 0", 
			_ => "Z = 0", 
		};
		Status = $"Đã tạo {list2.Count} bản sao đối xứng qua mặt phẳng {value}.";
	}

	public void eaQT9556cQM()
	{
		FcwT9xNBcvA(new ConnectionModel());
		Status = "Đã xóa toàn bộ chi tiết.";
	}

	public void mwpT9ueRfrs()
	{
		try
		{
			if (!bvpTmNbXWKC && !Xe7Tmc8WEgV)
			{
				string text = JsonConvert.SerializeObject(Model);
				if (!string.IsNullOrEmpty(lEpTmjitmtJ) && text != lEpTmjitmtJ)
				{
					A8aTmxHeoHG.Add(lEpTmjitmtJ);
					if (A8aTmxHeoHG.Count > 50)
					{
						A8aTmxHeoHG.RemoveAt(0);
					}
					B5WTmmMa0c1.Clear();
					lEpTmjitmtJ = text;
					MRvT9qb5hKh("CanUndo");
					MRvT9qb5hKh("CanRedo");
				}
				else if (string.IsNullOrEmpty(lEpTmjitmtJ))
				{
					lEpTmjitmtJ = text;
				}
			}
			List<BoltGripInfo> boltInfos = new List<BoltGripInfo>();
			Solids = SolidPrimitiveBuilder.bJOTDP10Tg5(Model, boltInfos);
			BoltInfos = boltInfos;
			int num = Model.Bolts.Sum((BoltGroup b) => b.Points.Count);
			Status = string.Format(CultureInfo.InvariantCulture, "Cấu kiện: {0}   |   Bản mã: {1}   |   Bu lông: {2}   |   Đường hàn: {3}", Model.Members.Count, Model.Plates.Count, num, Model.Welds.Count);
		}
		catch (Exception ex)
		{
			Status = "Lỗi dựng 3D: " + ex.Message;
		}
		MRvT9qb5hKh("SelectedInfo");
		sdbTxQlmpuP?.Invoke();
		if (DrawingActive)
		{
			IPRTMqB3E3x();
		}
	}

	private static string m84T91Va958()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "GenericConnection");
		Directory.CreateDirectory(text);
		return text;
	}

	private void IuyT97HbNm3()
	{
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Filter = "Liên kết HT (*.htlk.json)|*.htlk.json",
			InitialDirectory = m84T91Va958(),
			FileName = (Model.Name ?? "LK") + ".htlk.json"
		};
		if (saveFileDialog.ShowDialog() != true)
		{
			return;
		}
		try
		{
			string contents = JsonConvert.SerializeObject(Model, Formatting.Indented);
			File.WriteAllText(saveFileDialog.FileName, contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			Status = "Đã lưu: " + saveFileDialog.FileName;
		}
		catch (Exception ex)
		{
			Status = "Lỗi lưu file: " + ex.Message;
		}
	}

	private void dYJT9OeSrgj()
	{
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Filter = "Liên kết HT (*.htlk.json)|*.htlk.json|JSON (*.json)|*.json",
			InitialDirectory = m84T91Va958()
		};
		if (openFileDialog.ShowDialog() != true)
		{
			return;
		}
		try
		{
			ConnectionModel connectionModel = JsonConvert.DeserializeObject<ConnectionModel>(File.ReadAllText(openFileDialog.FileName, Encoding.UTF8));
			if (connectionModel == null)
			{
				throw new InvalidDataException("File rỗng hoặc sai định dạng.");
			}
			FcwT9xNBcvA(connectionModel);
			Status = "Đã mở: " + openFileDialog.FileName;
		}
		catch (Exception ex)
		{
			Status = "Lỗi mở file: " + ex.Message;
		}
	}

	protected void MRvT9qb5hKh([CallerMemberName] string? name = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}

	[CompilerGenerated]
	private bool mhuT9g9RwWl(PartBase partBase_1)
	{
		return SelectedPartIds.Contains(partBase_1.Id);
	}

	[CompilerGenerated]
	private void M3KT9a1GZWH(object? object_1)
	{
		LFZT9VdXJUy();
	}

	[CompilerGenerated]
	private void XOgT9KMksE2(object? object_1)
	{
		yqBTMu9GvrO();
	}

	[CompilerGenerated]
	private void U7nT9EGUCNo(object? object_1)
	{
		sKUTMO9yF7H();
	}

	[CompilerGenerated]
	private bool iPCT949AApB(object? object_1)
	{
		return SelectedView != null;
	}

	[CompilerGenerated]
	private void hjDT9oUu0if(object? object_1)
	{
		IPRTMqB3E3x();
	}

	[CompilerGenerated]
	private void tkkT9kA0ePj(object? object_1)
	{
		PageIndex--;
	}

	[CompilerGenerated]
	private bool m02T9AYVKMY(object? object_1)
	{
		return EMETmKuXkDB > 0;
	}

	[CompilerGenerated]
	private void EAJT9FQ544l(object? object_1)
	{
		PageIndex++;
	}

	[CompilerGenerated]
	private bool UZlT9YNHUb3(object? object_1)
	{
		return EMETmKuXkDB < Pages.Count - 1;
	}

	[CompilerGenerated]
	private void SwTT9dcZgIw(object? object_1)
	{
		fdgTMgmTbu0();
	}

	[CompilerGenerated]
	private void OFLT9pq9Rat(object? object_1)
	{
		kmITMaq44hO();
	}

	[CompilerGenerated]
	private void ACQT9tLZ4pR(object? object_1)
	{
		Undo();
	}

	[CompilerGenerated]
	private bool rUYT9zN36XO(object? object_1)
	{
		return CanUndo;
	}

	[CompilerGenerated]
	private void nScTxVxHDPO(object? object_1)
	{
		Redo();
	}

	[CompilerGenerated]
	private bool gpkTxnswFLZ(object? object_1)
	{
		return CanRedo;
	}

	[CompilerGenerated]
	private void pZMTxsNgrpc(object? object_1)
	{
		ti1T90rf7V5();
	}

	[CompilerGenerated]
	private bool lefTxHFYi9w(object? object_1)
	{
		return HasSelection;
	}

	[CompilerGenerated]
	private void B0DTxUDulWW(object? object_1)
	{
		WqxT9HTtfWF();
	}

	[CompilerGenerated]
	private bool f7hTxLDoU4S(object? object_1)
	{
		return HasSelection;
	}

	[CompilerGenerated]
	private void EqmTxCXtsDH(object? object_1)
	{
		iTaT9SHVTGp();
	}

	[CompilerGenerated]
	private bool dvGTxiJWoV5(object? object_1)
	{
		return HasSelection;
	}

	[CompilerGenerated]
	private void GoUTxeWdjVr(object? object_1)
	{
		AhlT9WKmQLV();
	}

	[CompilerGenerated]
	private bool DBtTxlQnJ7M(object? object_1)
	{
		return HasSelection;
	}

	[CompilerGenerated]
	private void SYkTxM65Ac7(object? object_1)
	{
		nMFT98XuPRH(0);
	}

	[CompilerGenerated]
	private bool gHTTx9RaK0J(object? object_1)
	{
		return HasSelection;
	}

	[CompilerGenerated]
	private void eoWTxxsOBex(object? object_1)
	{
		nMFT98XuPRH(1);
	}

	[CompilerGenerated]
	private bool Js7TxmXL9mX(object? object_1)
	{
		return HasSelection;
	}

	[CompilerGenerated]
	private void m8JTxjuNOHZ(object? object_1)
	{
		nMFT98XuPRH(2);
	}

	[CompilerGenerated]
	private bool ErHTxN34e24(object? object_1)
	{
		return HasSelection;
	}

	[CompilerGenerated]
	private void G4iTxcU9dHZ(object? object_1)
	{
		eaQT9556cQM();
	}

	[CompilerGenerated]
	private void N9BTxT8u7Cw(object? object_1)
	{
		PJ3T9iZyTr5();
	}

	[CompilerGenerated]
	private void fTpTx3dCFsD(object? object_1)
	{
		IuyT97HbNm3();
	}

	[CompilerGenerated]
	private void MgqTxZVlHsG(object? object_1)
	{
		dYJT9OeSrgj();
	}

	[CompilerGenerated]
	private void QPETxPpkY6e(object? object_1)
	{
		eMRT9cxthse((object_1 as MemberPart) ?? (SelectedPart as MemberPart));
	}

	[CompilerGenerated]
	private void EF1TxRAnN3j(object? object_1)
	{
		UYbT9TJ5fDA((object_1 as MemberPart) ?? (SelectedPart as MemberPart));
	}

	[CompilerGenerated]
	private void IWNTxJYBaeS(object? object_1)
	{
		p9XT93hvL1r((object_1 as MemberPart) ?? (SelectedPart as MemberPart));
	}

	[CompilerGenerated]
	private void y8fTxD2JvUu(object? object_1)
	{
		STDT9ZlckL5((object_1 as MemberPart) ?? (SelectedPart as MemberPart));
	}

	[CompilerGenerated]
	private void mr9TxbMykoK(object? object_1)
	{
		VvQT9PTwfkI((object_1 as PlatePart) ?? (SelectedPart as PlatePart));
	}

	[CompilerGenerated]
	private void XVHTxv2FKUN(object? object_1)
	{
		k1kT9R7ZhVB((object_1 as PlatePart) ?? (SelectedPart as PlatePart));
	}

	[CompilerGenerated]
	private void riyTxB5TEeF(object? object_1)
	{
		TtQT9DgZ2su((object_1 as PlatePart) ?? (SelectedPart as PlatePart));
	}

	[CompilerGenerated]
	private void QaETxGo2ZVA(object? object_1)
	{
		kF8T9byQemD((object_1 as PlatePart) ?? (SelectedPart as PlatePart));
	}

	[CompilerGenerated]
	private void ARXTxhM4ME9(object? object_1)
	{
		Eh0T9vnmsPR((object_1 as PlatePart) ?? (SelectedPart as PlatePart));
	}

	[CompilerGenerated]
	private bool vo4TxwXOngi(PartBase partBase_1)
	{
		return SelectedPartIds.Contains(partBase_1.Id);
	}

	internal static bool E7XWc6rlasvTEXVpRTOF()
	{
		return E7CRRtrlgLjQD79yTQ3j == null;
	}
}
