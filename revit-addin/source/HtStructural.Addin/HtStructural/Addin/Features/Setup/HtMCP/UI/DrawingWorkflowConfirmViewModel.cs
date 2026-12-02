using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Setup.HtMCP.UI;

public class DrawingWorkflowConfirmViewModel : INotifyPropertyChanged
{
	[CompilerGenerated]
	private string PZRLo1jBQ8S = "structural_floor_plan";

	[CompilerGenerated]
	private string BiWLo7HlxQb = "XÁC NHẬN QUY TRÌNH LẬP BẢN VẼ KẾT CẤU";

	[CompilerGenerated]
	private string YEDLoOqSFsV = "Kiểm tra và chọn các thành phần có sẵn trong dự án trước khi thực thi tự động.";

	[CompilerGenerated]
	private ObservableCollection<WorkflowLevelItem> nZ5LoqVofSb = new ObservableCollection<WorkflowLevelItem>();

	private string iW4LogJDDFE = "MẶT BẰNG KẾT CẤU";

	private int migLoaQCd3W = 70;

	[CompilerGenerated]
	private List<WorkflowViewTemplateOption> MuRLoKRsbOi = new List<WorkflowViewTemplateOption>();

	private WorkflowViewTemplateOption GOELoE14N72;

	private bool OKKLo4oahKp = true;

	private bool avOLooIwyyQ = true;

	private bool UJTLokbOvRl = true;

	private bool P6vLoAe2QxK = true;

	private bool iXkLoFcXmJd = true;

	[CompilerGenerated]
	private string XHOLoYRsdvx = "Tự động tạo chuỗi Dim định vị chi tiết cấu kiện (Cọc / Đài móng / Cột 2 cấp / Dầm & Gối)";

	[CompilerGenerated]
	private string hYDLodi8arB = "Tự động gắn Tag nhãn cấu kiện trên mặt bằng (Tag Cọc / Móng / Cột / Dầm song song từng nhịp)";

	private bool igKLop3UuV9 = true;

	[CompilerGenerated]
	private List<ScheduleOption> rvlLotdkdvx = new List<ScheduleOption>();

	private ScheduleOption FM1LozRi7d3;

	private bool jyrLkVU4V4w;

	[CompilerGenerated]
	private List<ScheduleOption> p5ELknXQfp1 = new List<ScheduleOption>();

	private ScheduleOption swcLksCVqD0;

	private bool cZeLkH6il6B = true;

	[CompilerGenerated]
	private List<WorkflowSheetTarget> wVrLkUoyUTA = new List<WorkflowSheetTarget>();

	private WorkflowSheetTarget ApBLkLfBtVR;

	private bool zZrLkCE2OW1;

	[CompilerGenerated]
	private List<WorkflowSheetTarget> M8uLkiZjQy6 = new List<WorkflowSheetTarget>();

	private WorkflowSheetTarget mFGLkebkPBL;

	private bool kQWLkl1NNiD = true;

	[CompilerGenerated]
	private List<WorkflowViewTemplateOption> qxTLkMpvx6o = new List<WorkflowViewTemplateOption>();

	private WorkflowViewTemplateOption xedLk9m9Sp5;

	private string B4vLkxXnu6v = "KC-04";

	private string GsKLkmQamxb = "MẶT BẰNG ĐỊNH VỊ CỘT";

	private int CYLLkjtJCvD = 1;

	private string ak2LkNNmHpk = "";

	internal static object iguHuTwO6w5idJkXTEwp;

	public string Preset
	{
		[CompilerGenerated]
		get
		{
			return PZRLo1jBQ8S;
		}
		[CompilerGenerated]
		set
		{
			PZRLo1jBQ8S = value;
		}
	}

	public string PresetTitle
	{
		[CompilerGenerated]
		get
		{
			return BiWLo7HlxQb;
		}
		[CompilerGenerated]
		set
		{
			BiWLo7HlxQb = value;
		}
	}

	public string PresetSubtitle
	{
		[CompilerGenerated]
		get
		{
			return YEDLoOqSFsV;
		}
		[CompilerGenerated]
		set
		{
			YEDLoOqSFsV = value;
		}
	}

	public ObservableCollection<WorkflowLevelItem> Levels
	{
		[CompilerGenerated]
		get
		{
			return nZ5LoqVofSb;
		}
		[CompilerGenerated]
		set
		{
			nZ5LoqVofSb = value;
		}
	}

	public string ViewNamePrefix
	{
		get
		{
			return iW4LogJDDFE;
		}
		set
		{
			iW4LogJDDFE = value;
			bA2Lou5DBdj("ViewNamePrefix");
		}
	}

	public int Scale
	{
		get
		{
			return migLoaQCd3W;
		}
		set
		{
			migLoaQCd3W = value;
			bA2Lou5DBdj("Scale");
		}
	}

	public List<WorkflowViewTemplateOption> ViewTemplates
	{
		[CompilerGenerated]
		get
		{
			return MuRLoKRsbOi;
		}
		[CompilerGenerated]
		set
		{
			MuRLoKRsbOi = value;
		}
	}

	public WorkflowViewTemplateOption SelectedViewTemplate
	{
		get
		{
			return GOELoE14N72;
		}
		set
		{
			GOELoE14N72 = value;
			bA2Lou5DBdj("SelectedViewTemplate");
		}
	}

	public bool AutoMarkElements
	{
		get
		{
			return OKKLo4oahKp;
		}
		set
		{
			OKKLo4oahKp = value;
			bA2Lou5DBdj("AutoMarkElements");
			I8RLo58oPf4();
		}
	}

	public bool DimGridLines
	{
		get
		{
			return avOLooIwyyQ;
		}
		set
		{
			avOLooIwyyQ = value;
			bA2Lou5DBdj("DimGridLines");
			I8RLo58oPf4();
		}
	}

	public bool DimStructuralDetails
	{
		get
		{
			return UJTLokbOvRl;
		}
		set
		{
			UJTLokbOvRl = value;
			bA2Lou5DBdj("DimStructuralDetails");
			I8RLo58oPf4();
		}
	}

	public bool TagStructuralElements
	{
		get
		{
			return P6vLoAe2QxK;
		}
		set
		{
			P6vLoAe2QxK = value;
			bA2Lou5DBdj("TagStructuralElements");
			I8RLo58oPf4();
		}
	}

	public bool Place2DSymbols
	{
		get
		{
			return iXkLoFcXmJd;
		}
		set
		{
			iXkLoFcXmJd = value;
			bA2Lou5DBdj("Place2DSymbols");
			I8RLo58oPf4();
		}
	}

	public string DetailDimLabel
	{
		[CompilerGenerated]
		get
		{
			return XHOLoYRsdvx;
		}
		[CompilerGenerated]
		set
		{
			XHOLoYRsdvx = value;
		}
	}

	public string DetailTagLabel
	{
		[CompilerGenerated]
		get
		{
			return hYDLodi8arB;
		}
		[CompilerGenerated]
		set
		{
			hYDLodi8arB = value;
		}
	}

	public bool AttachSchedule
	{
		get
		{
			return igKLop3UuV9;
		}
		set
		{
			igKLop3UuV9 = value;
			bA2Lou5DBdj("AttachSchedule");
			I8RLo58oPf4();
		}
	}

	public List<ScheduleOption> PrimaryScheduleChoices
	{
		[CompilerGenerated]
		get
		{
			return rvlLotdkdvx;
		}
		[CompilerGenerated]
		set
		{
			rvlLotdkdvx = value;
		}
	}

	public ScheduleOption SelectedPrimarySchedule
	{
		get
		{
			return FM1LozRi7d3;
		}
		set
		{
			FM1LozRi7d3 = value;
			bA2Lou5DBdj("SelectedPrimarySchedule");
			I8RLo58oPf4();
		}
	}

	public bool AttachSecondarySchedule
	{
		get
		{
			return jyrLkVU4V4w;
		}
		set
		{
			jyrLkVU4V4w = value;
			bA2Lou5DBdj("AttachSecondarySchedule");
			I8RLo58oPf4();
		}
	}

	public List<ScheduleOption> SecondaryScheduleChoices
	{
		[CompilerGenerated]
		get
		{
			return p5ELknXQfp1;
		}
		[CompilerGenerated]
		set
		{
			p5ELknXQfp1 = value;
		}
	}

	public ScheduleOption SelectedSecondarySchedule
	{
		get
		{
			return swcLksCVqD0;
		}
		set
		{
			swcLksCVqD0 = value;
			bA2Lou5DBdj("SelectedSecondarySchedule");
			I8RLo58oPf4();
		}
	}

	public bool PlaceMaterialNotes
	{
		get
		{
			return cZeLkH6il6B;
		}
		set
		{
			cZeLkH6il6B = value;
			bA2Lou5DBdj("PlaceMaterialNotes");
			I8RLo58oPf4();
		}
	}

	public List<WorkflowSheetTarget> NoteChoices
	{
		[CompilerGenerated]
		get
		{
			return wVrLkUoyUTA;
		}
		[CompilerGenerated]
		set
		{
			wVrLkUoyUTA = value;
		}
	}

	public WorkflowSheetTarget SelectedNoteChoice
	{
		get
		{
			return ApBLkLfBtVR;
		}
		set
		{
			ApBLkLfBtVR = value;
			bA2Lou5DBdj("SelectedNoteChoice");
			I8RLo58oPf4();
		}
	}

	public bool AttachExtraLegend
	{
		get
		{
			return zZrLkCE2OW1;
		}
		set
		{
			zZrLkCE2OW1 = value;
			bA2Lou5DBdj("AttachExtraLegend");
			I8RLo58oPf4();
		}
	}

	public List<WorkflowSheetTarget> ExtraLegendChoices
	{
		[CompilerGenerated]
		get
		{
			return M8uLkiZjQy6;
		}
		[CompilerGenerated]
		set
		{
			M8uLkiZjQy6 = value;
		}
	}

	public WorkflowSheetTarget SelectedExtraLegendChoice
	{
		get
		{
			return mFGLkebkPBL;
		}
		set
		{
			mFGLkebkPBL = value;
			bA2Lou5DBdj("SelectedExtraLegendChoice");
			I8RLo58oPf4();
		}
	}

	public bool ComposeSheet
	{
		get
		{
			return kQWLkl1NNiD;
		}
		set
		{
			kQWLkl1NNiD = value;
			bA2Lou5DBdj("ComposeSheet");
			I8RLo58oPf4();
		}
	}

	public List<WorkflowViewTemplateOption> TitleBlocks
	{
		[CompilerGenerated]
		get
		{
			return qxTLkMpvx6o;
		}
		[CompilerGenerated]
		set
		{
			qxTLkMpvx6o = value;
		}
	}

	public WorkflowViewTemplateOption SelectedTitleBlock
	{
		get
		{
			return xedLk9m9Sp5;
		}
		set
		{
			xedLk9m9Sp5 = value;
			bA2Lou5DBdj("SelectedTitleBlock");
		}
	}

	public string SheetPrefix
	{
		get
		{
			return B4vLkxXnu6v;
		}
		set
		{
			B4vLkxXnu6v = value;
			bA2Lou5DBdj("SheetPrefix");
		}
	}

	public string SheetTitlePrefix
	{
		get
		{
			return GsKLkmQamxb;
		}
		set
		{
			GsKLkmQamxb = value;
			bA2Lou5DBdj("SheetTitlePrefix");
		}
	}

	public int ViewsPerSheet
	{
		get
		{
			return CYLLkjtJCvD;
		}
		set
		{
			CYLLkjtJCvD = value;
			bA2Lou5DBdj("ViewsPerSheet");
		}
	}

	public string SummaryFooterText
	{
		get
		{
			return ak2LkNNmHpk;
		}
		set
		{
			ak2LkNNmHpk = value;
			bA2Lou5DBdj("SummaryFooterText");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public void I8RLo58oPf4()
	{
		int num = ((Levels != null) ? Enumerable.Count(Levels, (WorkflowLevelItem l) => l.IsSelected) : 0);
		int num2 = ((Levels != null) ? Enumerable.Count(Levels, (WorkflowLevelItem l) => l.IsSelected && l.ExistingViewId > 0L) : 0);
		int num3 = Math.Max(0, num - num2);
		string text;
		if (AttachSchedule)
		{
			text = ((SelectedPrimarySchedule != null && SelectedPrimarySchedule.ScheduleId > 0L) ? "Dùng lại bảng có sẵn" : "Tạo bảng mới");
		}
		else
		{
			text = "Không gắn Bảng TK";
		}
		string text2;
		if (PlaceMaterialNotes)
		{
			text2 = ((SelectedNoteChoice != null && SelectedNoteChoice.Mode != "create_new") ? "Tải lại Ghi chú có sẵn" : "Tạo mới Ghi chú");
		}
		else
		{
			text2 = "Không gắn Ghi chú";
		}
		SummaryFooterText = $"Đã chọn {num} tầng ({num2} dùng View có sẵn, {num3} tạo mới) | {text} | {text2}";
	}

	protected void bA2Lou5DBdj(string string_9)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string_9));
	}

	internal static bool eaTJliwOrCgnJKwxdFpN()
	{
		return iguHuTwO6w5idJkXTEwp == null;
	}
}
