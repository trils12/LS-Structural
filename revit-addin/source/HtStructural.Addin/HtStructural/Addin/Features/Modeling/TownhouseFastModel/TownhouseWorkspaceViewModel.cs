#define TRACE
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
using System.Text.RegularExpressions;
using System.Windows.Input;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Application.Import;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Application.Tools;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Canvas.Rendering;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Dimension;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Elements;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Project;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Revit;
using Microsoft.Win32;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class TownhouseWorkspaceViewModel : INotifyPropertyChanged
{
	private sealed class S7KcvfJGFYvxw9RlDODr
	{
		[CompilerGenerated]
		private readonly DraftSegment BrJJGYRQ1OO;

		[CompilerGenerated]
		private readonly bool kFcJGdSP2AU;

		[CompilerGenerated]
		private readonly DraftVector2 PKxJGpsZBel;

		[CompilerGenerated]
		private readonly double sHqJGtgXB0W;

		[CompilerGenerated]
		private readonly double OA1JGzjjlZb;

		[CompilerGenerated]
		private readonly DraftGrid? oP7JhVVeoRy;

		[CompilerGenerated]
		private readonly double IsYJhnBNjOG;

		internal static object? ALSAjNfHq7O01VtMXbGV;

		public DraftSegment ReferenceLine
		{
			[CompilerGenerated]
			get
			{
				return BrJJGYRQ1OO;
			}
		}

		public bool AlignExterior
		{
			[CompilerGenerated]
			get
			{
				return kFcJGdSP2AU;
			}
		}

		public DraftVector2 InwardNormal
		{
			[CompilerGenerated]
			get
			{
				return PKxJGpsZBel;
			}
		}

		public double WidthMm
		{
			[CompilerGenerated]
			get
			{
				return sHqJGtgXB0W;
			}
		}

		public double HeightMm
		{
			[CompilerGenerated]
			get
			{
				return OA1JGzjjlZb;
			}
		}

		public DraftGrid? MatchedGrid
		{
			[CompilerGenerated]
			get
			{
				return oP7JhVVeoRy;
			}
		}

		public double SourceWallThicknessMm
		{
			[CompilerGenerated]
			get
			{
				return IsYJhnBNjOG;
			}
		}

		public S7KcvfJGFYvxw9RlDODr(DraftSegment draftSegment_1, bool bool_1, DraftVector2 draftVector2_1, double double_3, double double_4, DraftGrid? draftGrid_1 = null, double double_5 = 0.0)
		{
			BrJJGYRQ1OO = draftSegment_1;
			kFcJGdSP2AU = bool_1;
			PKxJGpsZBel = draftVector2_1.Mt9lgurumdG();
			sHqJGtgXB0W = double_3;
			OA1JGzjjlZb = double_4;
			oP7JhVVeoRy = draftGrid_1;
			IsYJhnBNjOG = ((double_5 <= 0.0) ? double_3 : double_5);
		}

		internal static bool xYNu5vfHgPjN1MrjNmbA()
		{
			return ALSAjNfHq7O01VtMXbGV == null;
		}
	}

	private readonly CanvasSceneBuilder rNLlWOxx5fk = new CanvasSceneBuilder();

	private readonly AutoStructureGenerator v01lWqdAZ6X = new AutoStructureGenerator();

	private IReadOnlyList<SlabProposal> X3plWgg5Igo = Array.Empty<SlabProposal>();

	private readonly CommitPreviewBuilder fRHlWabW4sC = new CommitPreviewBuilder();

	private CommitPreview? WfAlWKTaOBI;

	private Action<TownhouseRevitRequestKind, TownhouseCommitSnapshot>? YNGlWEkHQAB;

	private GridImportResult? HnjlW492ON5;

	private string kVxlWoCFSDc = "Chọn";

	private string x84lWk1exBx = "Sẵn sàng";

	private CanvasScene ceflWArVtKV;

	private CanvasDrawingController G2BlWFJgDpC;

	private CanvasPrimitive? PP0lWYyYqXC;

	private readonly List<StructuralElement> XlglWdnHb73 = new List<StructuralElement>();

	private int UJklWpNETk2;

	private SectionProfile? WeXlWtIWHTs;

	private ElementAlignment vFalWzKpLZn;

	private double gW2l8VrMtLs;

	private double dDgl8n8NK9P;

	private double WNXl8stb53j = 3600.0;

	private bool MMol8Hyj4Kp;

	private string WNpl8UQGFyJ = string.Empty;

	private double SNIl8Lkmxxy;

	private string NCll8C1iMqf = string.Empty;

	private double wwel8iCRobu;

	private string QWFl8eDcZQ9 = "3500x2";

	private string zUTl8l9jCxv = "4000x3";

	private string NwFl8Mu5CLA = "3600x3";

	private double XK9l89ft4dC;

	private bool UEel8xlx2Wr = true;

	private bool M26l8m3hWrQ = true;

	private bool CRul8jN03LX = true;

	private bool kDKl8NWThHu;

	private bool W6xl8c6PnXh;

	private bool UfEl8TfdmFt;

	private int WaVl83qeDAS;

	private DraftPoint? v6El8Zs6bP4;

	private CanvasVisibilityOptions t7dl8PLonHp = new CanvasVisibilityOptions();

	private SnapOptions d4Sl8RlEXeJ = new SnapOptions();

	private BeamDimInfo? i8al8J7uqOi;

	private double n0ql8DvEIbj;

	private double hdgl8bMLWCb;

	private DimMeasureMode xZ3l8vvLyRa;

	private int vIol8BWpInf;

	[CompilerGenerated]
	private readonly ObservableCollection<GridRowItem> nI1l8GuP1dC = new ObservableCollection<GridRowItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<GridRowItem> fnbl8hX7kdn = new ObservableCollection<GridRowItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<TownhouseFastModelLevelRowItem> trXl8wJpiBh = new ObservableCollection<TownhouseFastModelLevelRowItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<RevitLinkInfo> YMPl8Q4J6Hw = new ObservableCollection<RevitLinkInfo>();

	private RevitLinkInfo? jo2l86npKk7;

	[CompilerGenerated]
	private readonly UnderlayVisibilityOptions hihl8rfZjWw = new UnderlayVisibilityOptions();

	private readonly Dictionary<string, LinkUnderlayData> k9Zl8XFkJ2k = new Dictionary<string, LinkUnderlayData>(StringComparer.OrdinalIgnoreCase);

	[CompilerGenerated]
	private readonly ObservableCollection<CadLinkInfo> sPwl80bCeSF = new ObservableCollection<CadLinkInfo>();

	private CadLinkInfo? geCl82xUptS;

	[CompilerGenerated]
	private readonly CadUnderlayOptions rI2l8f9a8cM = new CadUnderlayOptions();

	private readonly Dictionary<string, CadUnderlayData> pZbl8IGCprq = new Dictionary<string, CadUnderlayData>(StringComparer.OrdinalIgnoreCase);

	[CompilerGenerated]
	private readonly ObservableCollection<TownhouseFastModelCadLayerItem> jxSl8yAl2F9 = new ObservableCollection<TownhouseFastModelCadLayerItem>();

	private TownhouseFastModelCadLayerItem? JTPl8SqQsxF;

	private CadEntity? WQEl8WCQIGM;

	private DraftBounds? nogl88eFoTa;

	private List<CadEntity> I1Rl85CKTML = new List<CadEntity>();

	private IReadOnlyList<CadEntity>? h3Ll8ub2SEr;

	private CadEntity? nSAl81MbVix;

	[CompilerGenerated]
	private readonly ICommand OUDl87Jo0p7;

	private double Ko9l8O2Ytwd = 220.0;

	private bool yI4l8qjYTc7 = true;

	private bool k7Ul8gIO3CA = true;

	private double Evsl8a6qHRG = 220.0;

	private double Pvbl8KJ7qVt = 350.0;

	private double v8Ll8E482T7 = 100.0;

	private double Ohsl84Dojxi = 300.0;

	private bool lwtl8obDIpZ = true;

	private double xefl8kiM0VM = 100.0;

	private bool OOKl8AML5yZ = true;

	[CompilerGenerated]
	private readonly ICommand dpWl8FES6mG;

	[CompilerGenerated]
	private readonly ICommand Vuwl8Yl1OUd;

	[CompilerGenerated]
	private readonly ICommand KIbl8dLJxi9;

	[CompilerGenerated]
	private readonly ICommand qdjl8pSrq96;

	[CompilerGenerated]
	private readonly ICommand BNwl8t4oCQG;

	[CompilerGenerated]
	private readonly ICommand pFXl8z0rkav;

	[CompilerGenerated]
	private readonly ICommand tvHl5V1FwEg;

	[CompilerGenerated]
	private readonly ICommand WANl5nf32iH;

	[CompilerGenerated]
	private readonly ICommand M0Fl5ssrejW;

	[CompilerGenerated]
	private readonly ICommand XCal5HRCkhM;

	[CompilerGenerated]
	private readonly ICommand NM5l5U0khVs;

	[CompilerGenerated]
	private readonly ICommand OhUl5LwgOXs;

	[CompilerGenerated]
	private readonly ICommand o9hl5CwFK4x;

	[CompilerGenerated]
	private readonly ICommand t76l5igix1i;

	[CompilerGenerated]
	private readonly ICommand ditl5efF8Nr;

	[CompilerGenerated]
	private readonly ICommand PRil5lPXl76;

	[CompilerGenerated]
	private readonly ICommand nfNl5MZeVH2;

	[CompilerGenerated]
	private readonly ICommand Dirl59FKX53;

	[CompilerGenerated]
	private readonly ICommand KB9l5xOpNuU;

	[CompilerGenerated]
	private readonly ICommand QIZl5mdhWG8;

	[CompilerGenerated]
	private readonly ICommand y2Bl5j5Rdv6;

	[CompilerGenerated]
	private readonly ICommand CiVl5NROYXC;

	[CompilerGenerated]
	private readonly ICommand LvJl5cNIorE;

	[CompilerGenerated]
	private readonly ICommand YI3l5TgyQVb;

	[CompilerGenerated]
	private readonly ICommand Iynl532fyKH;

	[CompilerGenerated]
	private readonly ICommand xcal5ZghlZ7;

	[CompilerGenerated]
	private readonly ICommand cwFl5PEExIW;

	[CompilerGenerated]
	private readonly ICommand DHCl5RZEhT9;

	[CompilerGenerated]
	private readonly ICommand yQCl5JxqfdK;

	[CompilerGenerated]
	private readonly ICommand qXVl5D4An7U;

	[CompilerGenerated]
	private readonly ICommand yFOl5b02Xlp;

	[CompilerGenerated]
	private readonly ICommand VZjl5vZVyYN;

	[CompilerGenerated]
	private readonly ICommand RtVl5BfBaFe;

	[CompilerGenerated]
	private readonly ICommand B7Ol5GBdy3p;

	[CompilerGenerated]
	private readonly ICommand YN1l5hpShLq;

	[CompilerGenerated]
	private readonly ICommand gMll5wSjVHC;

	[CompilerGenerated]
	private readonly ICommand oa5l5QBWBOF;

	[CompilerGenerated]
	private readonly ICommand PEQl56n7ovE;

	[CompilerGenerated]
	private readonly ICommand zQul5rEBDZu;

	[CompilerGenerated]
	private readonly ICommand xTZl5X2FVZH;

	[CompilerGenerated]
	private readonly ICommand rMJl50dHaoN;

	[CompilerGenerated]
	private readonly ICommand lRgl52eNULY;

	[CompilerGenerated]
	private readonly ICommand oN2l5fVWLLr;

	[CompilerGenerated]
	private readonly ICommand kOEl5IKdCy4;

	[CompilerGenerated]
	private readonly ICommand V1ul5yPJGSV;

	[CompilerGenerated]
	private readonly ICommand E7Ql5SsuCim;

	[CompilerGenerated]
	private readonly ICommand Nxll5WV8JKY;

	[CompilerGenerated]
	private readonly ICommand JDpl58TI6gi;

	[CompilerGenerated]
	private readonly ICommand Rtkl55sRuAD;

	[CompilerGenerated]
	private readonly ICommand wJKl5uqBh87;

	[CompilerGenerated]
	private readonly ICommand Eq2l51vxwZM;

	[CompilerGenerated]
	private readonly ICommand Avtl577AFnO;

	[CompilerGenerated]
	private readonly ICommand uo7l5OIFkCL;

	[CompilerGenerated]
	private readonly ICommand W9cl5qWlF69;

	[CompilerGenerated]
	private readonly ICommand rpml5gIhHok;

	[CompilerGenerated]
	private readonly ICommand yK4l5aElVkB;

	[CompilerGenerated]
	private readonly ICommand p5wl5KqDCVR;

	[CompilerGenerated]
	private readonly ICommand AOLl5EZ9XEh;

	[CompilerGenerated]
	private readonly ICommand yOVl546kf6B;

	[CompilerGenerated]
	private readonly ICommand j57l5okBXvV;

	[CompilerGenerated]
	private readonly ICommand y9cl5k81mUs;

	[CompilerGenerated]
	private readonly ICommand Kn4l5AdGSUR;

	private CanvasViewMode IhTl5FDhu8l;

	private bool kTrl5YpOFOg;

	[CompilerGenerated]
	private readonly ICommand G8Jl5d1tGcM;

	private List<string> AN8l5pYI8Ns = new List<string>();

	private string raSl5tWTlvB = string.Empty;

	[CompilerGenerated]
	private readonly ICommand zaMl5z5vWAl;

	[CompilerGenerated]
	private readonly ICommand qKUluVVxJo5;

	[CompilerGenerated]
	private readonly ICommand m9GlunCOoWp;

	[CompilerGenerated]
	private readonly ICommand vRJlus4A0px;

	[CompilerGenerated]
	private readonly ICommand VRXluHpuBds;

	[CompilerGenerated]
	private readonly ICommand hRBluUxAQK3;

	[CompilerGenerated]
	private readonly ICommand JYdluLTIVVx;

	[CompilerGenerated]
	private readonly ICommand bQWluCFnTWk;

	[CompilerGenerated]
	private readonly ICommand iEKluiXhFuD;

	[CompilerGenerated]
	private readonly ICommand frrlueTRdvP;

	[CompilerGenerated]
	private readonly ObservableCollection<SectionProfile> hDflulkhpRg = new ObservableCollection<SectionProfile>();

	private SectionProfile? Y9rluMXAbnW;

	private string l59lu95ZHrw = string.Empty;

	private string? wEiluxsHxuY;

	private double tCrlumm4Sdv;

	private double aT9lujk1dpi;

	private double TOdluNhxlgS;

	[CompilerGenerated]
	private readonly ObservableCollection<string> rZrlucYoYQL = new ObservableCollection<string>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> ME5luTr6RJg = new ObservableCollection<string> { "Cột (Column)", "Dầm (Beam)", "Sàn (Slab)", "Vách (Wall)", "Móng (Foundation)" };

	private string HjQlu3SRlh8 = "C220x220";

	private string z9QluZa99Mk = "Cột (Column)";

	private double uVAluPAeUTb = 220.0;

	private double K0gluRlCNq6 = 220.0;

	private double nDeluJ3fstG;

	private string? DBQluDIDWsj;

	private string? uK9lub3UsxQ;

	private string? Vm2luvGVuEI;

	private string? wluluBMVRji;

	private string? RtjluGRIAny;

	[CompilerGenerated]
	private readonly ObservableCollection<string> EYdluhbq9y7 = new ObservableCollection<string>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> rybluwXN5Us = new ObservableCollection<string>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> uFTluQ08R1o = new ObservableCollection<string>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> CEvlu62n0VC = new ObservableCollection<string>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> fBhlurpc8gy = new ObservableCollection<string>();

	private readonly List<RevitTypeInfo> jIUluXBbU87 = new List<RevitTypeInfo>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> s4Ylu0wjQEg = new ObservableCollection<string>();

	private DraftSectionId? YWYlu2O12xX;

	private DraftSectionId? CYUlufjQWeD;

	private DraftSectionId? QQoluIbBK4T;

	private DraftSectionId? WXAluyhcFch;

	[CompilerGenerated]
	private DraftSession jELluSItvyi;

	private string? y5ZluWUulnu;

	[CompilerGenerated]
	private DraftLevelId pJFlu8IgVZY;

	[CompilerGenerated]
	private readonly IReadOnlyList<ElementAlignment> jAvlu5s38Ag = Enum.GetValues(typeof(ElementAlignment)).Cast<ElementAlignment>().ToList();

	private DraftLevel? R0JluuwGr20;

	private DraftLevel? VI2lu1LlEIV;

	private double dOJlu7RP7i6;

	private double waSluOjAVMx;

	[CompilerGenerated]
	private readonly ObservableCollection<CommitPreviewItem> vcbluqCbrFS = new ObservableCollection<CommitPreviewItem>();

	private bool diglug7b7cC;

	private bool mS6lua3W4QQ = true;

	private double Ol8luKpHtEr = 50.0;

	[CompilerGenerated]
	private readonly ICommand tQqluEJfQwZ;

	[CompilerGenerated]
	private readonly ICommand hIllu4FWMkL;

	[CompilerGenerated]
	private readonly ICommand INvluo4nGFU;

	[CompilerGenerated]
	private readonly ICommand FYxluktvSBh;

	[CompilerGenerated]
	private readonly ICommand RKAluADpoT4;

	[CompilerGenerated]
	private readonly ICommand wEEluFgs2rl;

	[CompilerGenerated]
	private readonly ICommand wdmluYf9ZdL;

	[CompilerGenerated]
	private readonly ICommand aaVludNncBM;

	[CompilerGenerated]
	private readonly ICommand G4Qluprawqt;

	[CompilerGenerated]
	private readonly ICommand ABOlutP3mF7;

	[CompilerGenerated]
	private readonly ICommand KFOluzot8A9;

	[CompilerGenerated]
	private readonly ICommand kLFl1VwbeLk;

	[CompilerGenerated]
	private readonly ICommand ccwl1nWcRer;

	[CompilerGenerated]
	private readonly ICommand p0Ul1svZQSv;

	[CompilerGenerated]
	private readonly ICommand iKSl1Hu0fAS;

	[CompilerGenerated]
	private readonly ICommand TY5l1UILD7G;

	[CompilerGenerated]
	private readonly ICommand bcvl1LJUoPX;

	[CompilerGenerated]
	private readonly ICommand mnhl1CHKVQF;

	[CompilerGenerated]
	private readonly ICommand rs1l1ipVLVE;

	[CompilerGenerated]
	private readonly ICommand lIol1eSxpmW;

	[CompilerGenerated]
	private readonly ICommand n0Il1leBHPc;

	[CompilerGenerated]
	private readonly ICommand F9jl1M0wax9;

	[CompilerGenerated]
	private readonly ICommand V6kl19BPfO0;

	[CompilerGenerated]
	private readonly ICommand wivl1xAJUAL;

	[CompilerGenerated]
	private readonly ICommand Qbql1m9BFPB;

	[CompilerGenerated]
	private readonly ICommand zfyl1jQCGgU;

	[CompilerGenerated]
	private readonly ICommand asNl1N6yYTW;

	[CompilerGenerated]
	private readonly ICommand bBEl1cvWGaY;

	[CompilerGenerated]
	private readonly ICommand C5Ml1TyHtQt;

	[CompilerGenerated]
	private readonly ICommand RkQl13Ngl7g;

	[CompilerGenerated]
	private readonly ICommand RKsl1ZnS3tI;

	[CompilerGenerated]
	private readonly ICommand Fq9l1PChO7p;

	[CompilerGenerated]
	private readonly ICommand nZml1RUEMnc;

	[CompilerGenerated]
	private readonly ICommand qIol1JAJ9tW;

	[CompilerGenerated]
	private readonly ICommand YZMl1DJm3EE;

	[CompilerGenerated]
	private readonly ICommand cYjl1b7yRBH;

	[CompilerGenerated]
	private readonly ICommand hlRl1v7Gcy0;

	[CompilerGenerated]
	private readonly ICommand zgQl1By4NdQ;

	[CompilerGenerated]
	private readonly ICommand ya9l1Grr865;

	[CompilerGenerated]
	private readonly ICommand o24l1hN2EeY;

	[CompilerGenerated]
	private readonly ICommand uN6l1w4UuGN;

	[CompilerGenerated]
	private readonly ICommand LVxl1Qfcyw9;

	[CompilerGenerated]
	private readonly ICommand kh9l16hYihx;

	[CompilerGenerated]
	private readonly ICommand oNCl1rBERuT;

	[CompilerGenerated]
	private readonly ICommand d6Sl1XECser;

	[CompilerGenerated]
	private readonly ICommand cOOl10v38vD;

	[CompilerGenerated]
	private readonly ICommand p7xl126SHoI;

	[CompilerGenerated]
	private readonly ICommand ApBl1ftujbV;

	[CompilerGenerated]
	private readonly ICommand foFl1I3XWDm;

	[CompilerGenerated]
	private readonly ICommand wUpl1ygqqAw;

	[CompilerGenerated]
	private readonly ICommand gvKl1SmTwWc;

	[CompilerGenerated]
	private readonly ICommand v8Bl1W3ZX2s;

	[CompilerGenerated]
	private readonly ICommand MSYl18qLa1w;

	[CompilerGenerated]
	private readonly ICommand R21l155k3mF;

	[CompilerGenerated]
	private readonly ICommand k7Hl1u4BewA;

	[CompilerGenerated]
	private readonly ICommand DSPl11ts3vg;

	[CompilerGenerated]
	private readonly ICommand UaXl17aNbrd;

	[CompilerGenerated]
	private readonly ICommand sLql1OnaCrD;

	[CompilerGenerated]
	private readonly ICommand KrVl1qobFKq;

	[CompilerGenerated]
	private readonly ICommand MTkl1gU2FKa;

	[CompilerGenerated]
	private readonly ICommand g3Sl1afF9DG;

	[CompilerGenerated]
	private readonly ICommand NQjl1KTeIIZ;

	[CompilerGenerated]
	private readonly ICommand bnrl1Eppmm0;

	[CompilerGenerated]
	private readonly ICommand rYll14MFjOr;

	[CompilerGenerated]
	private readonly ICommand F3Gl1o6FU2K;

	[CompilerGenerated]
	private readonly ICommand u4Nl1kSM2qF;

	private DraftPoint? Ti4l1A6eZbC;

	private string PHWl1FMTU6D = "Lầu 1";

	private double EOkl1YtAP4j = 3400.0;

	private bool eukl1dRHDG5;

	[CompilerGenerated]
	private readonly ObservableCollection<string> SNQl1pNUE7i = new ObservableCollection<string>
	{
		"Tầng trệt", "Tầng lửng", "Lầu 1", "Lầu 2", "Lầu 3", "Lầu 4", "Lầu 5", "Sân thượng", "Tum", "Mái",
		"Tầng áp mái", "Tầng hầm", "Móng"
	};

	private bool K8Al1tKnd5o;

	[CompilerGenerated]
	private readonly ObservableCollection<LinkTypeSummaryItem> rUul1zC7WrU = new ObservableCollection<LinkTypeSummaryItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<LinkTypeSummaryItem> g28l7VObeLn = new ObservableCollection<LinkTypeSummaryItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<LinkTypeSummaryItem> UnWl7nM44V0 = new ObservableCollection<LinkTypeSummaryItem>();

	private DraftLevel? kH0l7steTAW;

	private DraftPoint? BGql7HqBvo0;

	private DraftPoint? hZ0l7UOttVo;

	private bool Gm2l7LIo6dv;

	private bool jn2l7CCNrtY;

	private CadUnderlayData? r96l7iIalF2;

	private bool z7ql7eDkXF3;

	private double WJHl7lnbcn2;

	private double qtxl7MaCW21;

	private double cswl79wDvS1;

	private bool i9Tl7xyOsAq;

	private bool bAyl7mrJaVm;

	private static object NeOuFXQrchoZghtRW63k;

	public bool IsCadCropScopeMode => W6xl8c6PnXh;

	public bool IsCadAlignBaseMode => UfEl8TfdmFt;

	public bool IsSnapEnabled
	{
		get
		{
			return CRul8jN03LX;
		}
		set
		{
			if (CRul8jN03LX != value)
			{
				CRul8jN03LX = value;
				NL0lf4hvXlG("IsSnapEnabled");
				StatusText = ((!value) ? "Đã TẮT bắt điểm Snap (F3)" : "Đã BẬT bắt điểm Snap (F3)");
			}
		}
	}

	public bool IsOrthoEnabled
	{
		get
		{
			return kDKl8NWThHu;
		}
		set
		{
			if (kDKl8NWThHu != value)
			{
				kDKl8NWThHu = value;
				NL0lf4hvXlG("IsOrthoEnabled");
				StatusText = ((!value) ? "Đã TẮT chế độ Trực giao Ortho (F8)" : "Đã BẬT chế độ Trực giao Ortho (F8)");
			}
		}
	}

	public CanvasVisibilityOptions Visibility
	{
		get
		{
			return t7dl8PLonHp;
		}
		set
		{
			if (t7dl8PLonHp != null)
			{
				t7dl8PLonHp.PropertyChanged -= OQglXotFU0B;
			}
			t7dl8PLonHp = value;
			if (t7dl8PLonHp != null)
			{
				t7dl8PLonHp.PropertyChanged += OQglXotFU0B;
			}
			NL0lf4hvXlG("Visibility");
			NL0lf4hvXlG("VisibilityOptions");
			wMIlXkTFafo();
		}
	}

	public CanvasVisibilityOptions VisibilityOptions => Visibility;

	public SnapOptions SnapOptions
	{
		get
		{
			return d4Sl8RlEXeJ;
		}
		set
		{
			d4Sl8RlEXeJ = value;
			NL0lf4hvXlG("SnapOptions");
		}
	}

	public double DrawOffsetX
	{
		get
		{
			return G2BlWFJgDpC.DrawOffsetX;
		}
		set
		{
			if (Math.Abs(G2BlWFJgDpC.DrawOffsetX - value) > 0.001)
			{
				G2BlWFJgDpC.DrawOffsetX = value;
				NL0lf4hvXlG("DrawOffsetX");
				voVl0ReBTOK();
				JmolfhMMIkd("Đổi offset X");
			}
		}
	}

	public double DrawOffsetY
	{
		get
		{
			return G2BlWFJgDpC.DrawOffsetY;
		}
		set
		{
			if (Math.Abs(G2BlWFJgDpC.DrawOffsetY - value) > 0.001)
			{
				G2BlWFJgDpC.DrawOffsetY = value;
				NL0lf4hvXlG("DrawOffsetY");
				voVl0ReBTOK();
				JmolfhMMIkd("Đổi offset Y");
			}
		}
	}

	public BeamDimInfo? SelectedBeamDimInfo
	{
		get
		{
			return i8al8J7uqOi;
		}
		private set
		{
			i8al8J7uqOi = value;
			NL0lf4hvXlG("SelectedBeamDimInfo");
			NL0lf4hvXlG("HasSelectedBeamDimInfo");
			NL0lf4hvXlG("SelectedBeamRef1Name");
			NL0lf4hvXlG("SelectedBeamRef2Name");
			NL0lf4hvXlG("HasBeamRef1");
			NL0lf4hvXlG("HasBeamRef2");
		}
	}

	public bool HasSelectedBeamDimInfo => SelectedBeamDimInfo != null;

	public bool HasBeamRef1 => SelectedBeamDimInfo?.HasRef1 ?? false;

	public bool HasBeamRef2 => SelectedBeamDimInfo?.HasRef2 ?? false;

	public string SelectedBeamRef1Name
	{
		get
		{
			BeamDimInfo? selectedBeamDimInfo = SelectedBeamDimInfo;
			object obj;
			if (selectedBeamDimInfo == null)
			{
				obj = null;
			}
			else
			{
				obj = selectedBeamDimInfo.Ref1Name;
				if (obj != null)
				{
					goto IL_001b;
				}
			}
			obj = string.Empty;
			goto IL_001b;
			IL_001b:
			return (string)obj;
		}
	}

	public string SelectedBeamRef2Name
	{
		get
		{
			BeamDimInfo? selectedBeamDimInfo = SelectedBeamDimInfo;
			object obj;
			if (selectedBeamDimInfo == null)
			{
				obj = null;
			}
			else
			{
				obj = selectedBeamDimInfo.Ref2Name;
				if (obj != null)
				{
					goto IL_001b;
				}
			}
			obj = string.Empty;
			goto IL_001b;
			IL_001b:
			return (string)obj;
		}
	}

	public double SelectedBeamRef1Distance
	{
		get
		{
			return n0ql8DvEIbj;
		}
		set
		{
			n0ql8DvEIbj = value;
			NL0lf4hvXlG("SelectedBeamRef1Distance");
		}
	}

	public double SelectedBeamRef2Distance
	{
		get
		{
			return hdgl8bMLWCb;
		}
		set
		{
			hdgl8bMLWCb = value;
			NL0lf4hvXlG("SelectedBeamRef2Distance");
		}
	}

	public double OffsetDistanceMm
	{
		get
		{
			return G2BlWFJgDpC.OffsetDistanceMm;
		}
		set
		{
			if (Math.Abs(G2BlWFJgDpC.OffsetDistanceMm - value) > 0.01)
			{
				G2BlWFJgDpC.OffsetDistanceMm = value;
				NL0lf4hvXlG("OffsetDistanceMm");
			}
		}
	}

	public bool OffsetIsCopy
	{
		get
		{
			return G2BlWFJgDpC.OffsetIsCopy;
		}
		set
		{
			if (G2BlWFJgDpC.OffsetIsCopy != value)
			{
				G2BlWFJgDpC.OffsetIsCopy = value;
				NL0lf4hvXlG("OffsetIsCopy");
			}
		}
	}

	public DimMeasureMode DimMeasureMode
	{
		get
		{
			return xZ3l8vvLyRa;
		}
		set
		{
			if (xZ3l8vvLyRa != value)
			{
				xZ3l8vvLyRa = value;
				NL0lf4hvXlG("DimMeasureMode");
				NL0lf4hvXlG("DimMeasureModeDisplayName");
				NL0lf4hvXlG("IsDimFaceToFace");
				NL0lf4hvXlG("IsDimFaceToGrid");
				zdolfrCTyVQ();
				JmolfhMMIkd("Đã đổi chế độ đo kích thước tạm thời.");
			}
		}
	}

	public bool IsDimFaceToFace => xZ3l8vvLyRa == DimMeasureMode.FaceToFace;

	public bool IsDimFaceToGrid => xZ3l8vvLyRa == DimMeasureMode.FaceToGrid;

	public string DimMeasureModeDisplayName => xZ3l8vvLyRa switch
	{
		DimMeasureMode.FaceToGrid => "Mép dầm đến Trục", 
		DimMeasureMode.FaceToFace => "Mép dầm (Lọt lòng)", 
		_ => "Tim đến Tim", 
	};

	public IReadOnlyList<CanvasPrimitive>? PreviewPrimitives => G2BlWFJgDpC.PreviewPrimitives;

	public int SelectedInspectorTabIndex
	{
		get
		{
			return vIol8BWpInf;
		}
		set
		{
			vIol8BWpInf = value;
			NL0lf4hvXlG("SelectedInspectorTabIndex");
		}
	}

	public ObservableCollection<GridRowItem> XGridItems
	{
		[CompilerGenerated]
		get
		{
			return nI1l8GuP1dC;
		}
	}

	public ObservableCollection<GridRowItem> YGridItems
	{
		[CompilerGenerated]
		get
		{
			return fnbl8hX7kdn;
		}
	}

	public ObservableCollection<TownhouseFastModelLevelRowItem> LevelItems
	{
		[CompilerGenerated]
		get
		{
			return trXl8wJpiBh;
		}
	}

	public ObservableCollection<RevitLinkInfo> AvailableLinks
	{
		[CompilerGenerated]
		get
		{
			return YMPl8Q4J6Hw;
		}
	}

	public RevitLinkInfo? SelectedLink
	{
		get
		{
			return jo2l86npKk7;
		}
		set
		{
			if (jo2l86npKk7 != value)
			{
				jo2l86npKk7 = value;
				NL0lf4hvXlG("SelectedLink");
				NL0lf4hvXlG("HasSelectedLink");
				NL0lf4hvXlG("SelectedLinkSummary");
			}
		}
	}

	public bool HasSelectedLink => SelectedLink != null;

	public string SelectedLinkSummary
	{
		get
		{
			if (SelectedLink == null)
			{
				return "Chưa chọn file Revit Link nào";
			}
			return SelectedLink.DisplayName + " · " + SelectedLink.SummaryText;
		}
	}

	public UnderlayVisibilityOptions UnderlayOptions
	{
		[CompilerGenerated]
		get
		{
			return hihl8rfZjWw;
		}
	}

	public bool HasLinkData => k9Zl8XFkJ2k.Count > 0;

	public string LinkUnderlaySummaryText
	{
		get
		{
			if (!HasLinkData)
			{
				return "Chưa nạp dữ liệu mặt bằng từ file link.";
			}
			return $"Đã nạp {k9Zl8XFkJ2k.Count} tầng mặt bằng kiến trúc từ file link.";
		}
	}

	public ObservableCollection<CadLinkInfo> AvailableRevitCadLinks
	{
		[CompilerGenerated]
		get
		{
			return sPwl80bCeSF;
		}
	}

	public CadLinkInfo? SelectedRevitCadLink
	{
		get
		{
			return geCl82xUptS;
		}
		set
		{
			if (geCl82xUptS != value)
			{
				geCl82xUptS = value;
				NL0lf4hvXlG("SelectedRevitCadLink");
				NL0lf4hvXlG("HasSelectedRevitCadLink");
				NL0lf4hvXlG("SelectedRevitCadLinkSummary");
			}
		}
	}

	public bool HasSelectedRevitCadLink => SelectedRevitCadLink != null;

	public bool HasAvailableRevitCadLinks => AvailableRevitCadLinks.Count > 0;

	public string SelectedRevitCadLinkSummary
	{
		get
		{
			if (SelectedRevitCadLink == null)
			{
				return "Chưa chọn file CAD Link nào trong Revit";
			}
			return SelectedRevitCadLink.DisplayName + " · " + SelectedRevitCadLink.SummaryText;
		}
	}

	public CadUnderlayOptions CadUnderlayOptions
	{
		[CompilerGenerated]
		get
		{
			return rI2l8f9a8cM;
		}
	}

	public ObservableCollection<TownhouseFastModelCadLayerItem> CadLayers
	{
		[CompilerGenerated]
		get
		{
			return jxSl8yAl2F9;
		}
	}

	public TownhouseFastModelCadLayerItem? SelectedCadLayer
	{
		get
		{
			return JTPl8SqQsxF;
		}
		set
		{
			if (JTPl8SqQsxF != value)
			{
				if (JTPl8SqQsxF != null)
				{
					JTPl8SqQsxF.IsSelected = false;
				}
				JTPl8SqQsxF = value;
				if (JTPl8SqQsxF != null)
				{
					JTPl8SqQsxF.IsSelected = true;
				}
				NL0lf4hvXlG("SelectedCadLayer");
				NL0lf4hvXlG("HasSelectedCadLayer");
				NL0lf4hvXlG("SelectedCadLayerSummary");
			}
		}
	}

	public bool HasSelectedCadLayer => SelectedCadLayer != null;

	public string SelectedCadLayerSummary
	{
		get
		{
			if (SelectedCadLayer == null)
			{
				return "Chưa chọn layer nào.";
			}
			return $"Layer: {SelectedCadLayer.Name} ({SelectedCadLayer.TotalCount} đối tượng)";
		}
	}

	public CadEntity? HoveredCadEntity
	{
		get
		{
			return WQEl8WCQIGM;
		}
		set
		{
			if (WQEl8WCQIGM != value)
			{
				WQEl8WCQIGM = value;
				NL0lf4hvXlG("HoveredCadEntity");
				NL0lf4hvXlG("CadHoverInfoText");
			}
		}
	}

	public IReadOnlyList<CadEntity>? SelectedCadEntities
	{
		get
		{
			return h3Ll8ub2SEr;
		}
		set
		{
			if (h3Ll8ub2SEr != value)
			{
				h3Ll8ub2SEr = value;
				NL0lf4hvXlG("SelectedCadEntities");
				NL0lf4hvXlG("HasSelectedCadEntities");
				NL0lf4hvXlG("CadMultiSelectionSummary");
			}
		}
	}

	public bool HasSelectedCadEntities
	{
		get
		{
			if (SelectedCadEntities == null)
			{
				return false;
			}
			return SelectedCadEntities.Count > 0;
		}
	}

	public string CadMultiSelectionSummary
	{
		get
		{
			if (SelectedCadEntities == null || SelectedCadEntities.Count <= 0)
			{
				return string.Empty;
			}
			return $"Đã quét chọn {SelectedCadEntities.Count} nét CAD";
		}
	}

	public CadEntity? SelectedCadEntity
	{
		get
		{
			return nSAl81MbVix;
		}
		set
		{
			if (nSAl81MbVix == value)
			{
				return;
			}
			nSAl81MbVix = value;
			NL0lf4hvXlG("SelectedCadEntity");
			NL0lf4hvXlG("HasSelectedCadEntity");
			NL0lf4hvXlG("CadEntitySelectionSummary");
			if (nSAl81MbVix != null)
			{
				TownhouseFastModelCadLayerItem townhouseFastModelCadLayerItem2 = CadLayers.FirstOrDefault((TownhouseFastModelCadLayerItem townhouseFastModelCadLayerItem_1) => string.Equals(townhouseFastModelCadLayerItem_1.Name, nSAl81MbVix.LayerName, StringComparison.OrdinalIgnoreCase));
				if (townhouseFastModelCadLayerItem2 != null)
				{
					SelectedCadLayer = townhouseFastModelCadLayerItem2;
				}
			}
		}
	}

	public bool HasSelectedCadEntity => SelectedCadEntity != null;

	public string CadEntitySelectionSummary
	{
		get
		{
			if (SelectedCadEntity != null)
			{
				return "[CAD] Layer: " + SelectedCadEntity.LayerName + " · " + SelectedCadEntity.SummaryText;
			}
			return "Click một nét trên Canvas để xem Layer và thông tin hình học";
		}
	}

	public string CadHoverInfoText
	{
		get
		{
			if (HoveredCadEntity == null)
			{
				return string.Empty;
			}
			return "[CAD] Layer: " + HoveredCadEntity.LayerName + " · " + HoveredCadEntity.SummaryText;
		}
	}

	public bool HasCadUnderlay => pZbl8IGCprq.Count > 0;

	public bool HasCadLayerSearchText => !string.IsNullOrWhiteSpace(CadUnderlayOptions.LayerFilterText);

	public ICommand ClearCadLayerSearchCommand
	{
		[CompilerGenerated]
		get
		{
			return OUDl87Jo0p7;
		}
	}

	public IEnumerable<TownhouseFastModelCadLayerItem> FilteredCadLayers
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(CadUnderlayOptions.LayerFilterText))
			{
				return CadLayers.Where((TownhouseFastModelCadLayerItem townhouseFastModelCadLayerItem_1) => townhouseFastModelCadLayerItem_1.Name.IndexOf(CadUnderlayOptions.LayerFilterText, StringComparison.OrdinalIgnoreCase) >= 0);
			}
			return CadLayers;
		}
	}

	public string CadScopeStatusSummary
	{
		get
		{
			if (!Session.Document.CJqlgHN2OXp(ActiveLevelId, out var a1pAeylq2gKgmJQGorCV_))
			{
				return "Chưa nạp nền CAD.";
			}
			if (!pZbl8IGCprq.TryGetValue(a1pAeylq2gKgmJQGorCV_.Name, out CadUnderlayData value) || value == null)
			{
				return a1pAeylq2gKgmJQGorCV_.Name + ": Chưa có nền CAD";
			}
			return a1pAeylq2gKgmJQGorCV_.Name + ": " + value.StatusSummary;
		}
	}

	public double CadOffsetX
	{
		get
		{
			if (!Session.Document.CJqlgHN2OXp(ActiveLevelId, out var a1pAeylq2gKgmJQGorCV_) || !pZbl8IGCprq.TryGetValue(a1pAeylq2gKgmJQGorCV_.Name, out CadUnderlayData value))
			{
				return 0.0;
			}
			return value.OffsetX;
		}
		set
		{
			if (Session.Document.CJqlgHN2OXp(ActiveLevelId, out var a1pAeylq2gKgmJQGorCV_) && pZbl8IGCprq.TryGetValue(a1pAeylq2gKgmJQGorCV_.Name, out CadUnderlayData value2))
			{
				value2.OffsetX = value;
				NL0lf4hvXlG("CadOffsetX");
				NL0lf4hvXlG("CadScopeStatusSummary");
				JmolfhMMIkd("Đã cập nhật độ dời CAD.");
			}
		}
	}

	public double CadOffsetY
	{
		get
		{
			if (!Session.Document.CJqlgHN2OXp(ActiveLevelId, out var a1pAeylq2gKgmJQGorCV_) || !pZbl8IGCprq.TryGetValue(a1pAeylq2gKgmJQGorCV_.Name, out CadUnderlayData value))
			{
				return 0.0;
			}
			return value.OffsetY;
		}
		set
		{
			if (Session.Document.CJqlgHN2OXp(ActiveLevelId, out var a1pAeylq2gKgmJQGorCV_) && pZbl8IGCprq.TryGetValue(a1pAeylq2gKgmJQGorCV_.Name, out CadUnderlayData value2))
			{
				value2.OffsetY = value;
				NL0lf4hvXlG("CadOffsetY");
				NL0lf4hvXlG("CadScopeStatusSummary");
				JmolfhMMIkd("Đã cập nhật độ dời CAD.");
			}
		}
	}

	public double CadRotationDeg
	{
		get
		{
			if (Session.Document.CJqlgHN2OXp(ActiveLevelId, out var a1pAeylq2gKgmJQGorCV_) && pZbl8IGCprq.TryGetValue(a1pAeylq2gKgmJQGorCV_.Name, out CadUnderlayData value))
			{
				return value.RotationDeg;
			}
			return 0.0;
		}
		set
		{
			if (Session.Document.CJqlgHN2OXp(ActiveLevelId, out var a1pAeylq2gKgmJQGorCV_) && pZbl8IGCprq.TryGetValue(a1pAeylq2gKgmJQGorCV_.Name, out CadUnderlayData value2))
			{
				value2.RotationDeg = value;
				NL0lf4hvXlG("CadRotationDeg");
				NL0lf4hvXlG("CadScopeStatusSummary");
				JmolfhMMIkd("Đã cập nhật góc xoay CAD.");
			}
		}
	}

	public string CadUnderlaySummaryText
	{
		get
		{
			if (Session.Document.CJqlgHN2OXp(ActiveLevelId, out var a1pAeylq2gKgmJQGorCV_))
			{
				if (pZbl8IGCprq.TryGetValue(a1pAeylq2gKgmJQGorCV_.Name, out CadUnderlayData value))
				{
					return $"Đã nạp {value.TotalCount} đối tượng CAD trên {value.Layers.Count} Layer cho {a1pAeylq2gKgmJQGorCV_.Name}.";
				}
				return "Tầng " + a1pAeylq2gKgmJQGorCV_.Name + " chưa có nền CAD.";
			}
			return "Chưa nạp nền CAD.";
		}
	}

	public double AutoBeamWidthMm
	{
		get
		{
			return Ko9l8O2Ytwd;
		}
		set
		{
			Ko9l8O2Ytwd = value;
			NL0lf4hvXlG("AutoBeamWidthMm");
		}
	}

	public bool AutoBeamUseFixedWidth
	{
		get
		{
			return yI4l8qjYTc7;
		}
		set
		{
			yI4l8qjYTc7 = value;
			NL0lf4hvXlG("AutoBeamUseFixedWidth");
		}
	}

	public bool AutoBeamAlignExteriorWalls
	{
		get
		{
			return k7Ul8gIO3CA;
		}
		set
		{
			k7Ul8gIO3CA = value;
			NL0lf4hvXlG("AutoBeamAlignExteriorWalls");
		}
	}

	public double AutoBeamPrimaryWidthMm
	{
		get
		{
			return Evsl8a6qHRG;
		}
		set
		{
			Evsl8a6qHRG = value;
			NL0lf4hvXlG("AutoBeamPrimaryWidthMm");
		}
	}

	public double AutoBeamPrimaryHeightMm
	{
		get
		{
			return Pvbl8KJ7qVt;
		}
		set
		{
			Pvbl8KJ7qVt = value;
			NL0lf4hvXlG("AutoBeamPrimaryHeightMm");
		}
	}

	public double AutoBeamSecondaryWidthMm
	{
		get
		{
			return v8Ll8E482T7;
		}
		set
		{
			v8Ll8E482T7 = value;
			NL0lf4hvXlG("AutoBeamSecondaryWidthMm");
		}
	}

	public double AutoBeamSecondaryHeightMm
	{
		get
		{
			return Ohsl84Dojxi;
		}
		set
		{
			Ohsl84Dojxi = value;
			NL0lf4hvXlG("AutoBeamSecondaryHeightMm");
		}
	}

	public bool AutoBeamFollowWallThickness
	{
		get
		{
			return lwtl8obDIpZ;
		}
		set
		{
			lwtl8obDIpZ = value;
			NL0lf4hvXlG("AutoBeamFollowWallThickness");
		}
	}

	public double AutoSlabThicknessMm
	{
		get
		{
			return xefl8kiM0VM;
		}
		set
		{
			xefl8kiM0VM = value;
			NL0lf4hvXlG("AutoSlabThicknessMm");
		}
	}

	public bool AutoGenerateAllLevels
	{
		get
		{
			return OOKl8AML5yZ;
		}
		set
		{
			OOKl8AML5yZ = value;
			NL0lf4hvXlG("AutoGenerateAllLevels");
		}
	}

	public ICommand RefreshLinksCommand
	{
		[CompilerGenerated]
		get
		{
			return dpWl8FES6mG;
		}
	}

	public ICommand ExtractAllFromLinkCommand
	{
		[CompilerGenerated]
		get
		{
			return Vuwl8Yl1OUd;
		}
	}

	public ICommand ExtractGridsFromLinkCommand
	{
		[CompilerGenerated]
		get
		{
			return KIbl8dLJxi9;
		}
	}

	public ICommand ExtractLevelsFromLinkCommand
	{
		[CompilerGenerated]
		get
		{
			return qdjl8pSrq96;
		}
	}

	public ICommand ClearUnderlayCommand
	{
		[CompilerGenerated]
		get
		{
			return BNwl8t4oCQG;
		}
	}

	public ICommand ToggleUnderlayCommand
	{
		[CompilerGenerated]
		get
		{
			return pFXl8z0rkav;
		}
	}

	public ICommand RecutUnderlayCommand
	{
		[CompilerGenerated]
		get
		{
			return tvHl5V1FwEg;
		}
	}

	public ICommand AutoGenerateColumnsFromLinkCommand
	{
		[CompilerGenerated]
		get
		{
			return WANl5nf32iH;
		}
	}

	public ICommand AutoGenerateBeamsFromLinkWallsCommand
	{
		[CompilerGenerated]
		get
		{
			return M0Fl5ssrejW;
		}
	}

	public ICommand AutoGenerateBeamsFromLinkFramingsCommand
	{
		[CompilerGenerated]
		get
		{
			return XCal5HRCkhM;
		}
	}

	public ICommand AutoGenerateSlabsCommand
	{
		[CompilerGenerated]
		get
		{
			return NM5l5U0khVs;
		}
	}

	public ICommand AutoGenerateSlabsFromLinkFloorsCommand
	{
		[CompilerGenerated]
		get
		{
			return OhUl5LwgOXs;
		}
	}

	public ICommand AutoConvertAllSelectedFromLinkCommand
	{
		[CompilerGenerated]
		get
		{
			return o9hl5CwFK4x;
		}
	}

	public ICommand SelectAllLinkColumnTypesCommand
	{
		[CompilerGenerated]
		get
		{
			return t76l5igix1i;
		}
	}

	public ICommand DeselectAllLinkColumnTypesCommand
	{
		[CompilerGenerated]
		get
		{
			return ditl5efF8Nr;
		}
	}

	public ICommand SelectAllLinkFramingTypesCommand
	{
		[CompilerGenerated]
		get
		{
			return PRil5lPXl76;
		}
	}

	public ICommand DeselectAllLinkFramingTypesCommand
	{
		[CompilerGenerated]
		get
		{
			return nfNl5MZeVH2;
		}
	}

	public ICommand SelectAllLinkFloorTypesCommand
	{
		[CompilerGenerated]
		get
		{
			return Dirl59FKX53;
		}
	}

	public ICommand DeselectAllLinkFloorTypesCommand
	{
		[CompilerGenerated]
		get
		{
			return KB9l5xOpNuU;
		}
	}

	public ICommand IncreaseLabelFontSizeCommand
	{
		[CompilerGenerated]
		get
		{
			return QIZl5mdhWG8;
		}
	}

	public ICommand DecreaseLabelFontSizeCommand
	{
		[CompilerGenerated]
		get
		{
			return y2Bl5j5Rdv6;
		}
	}

	public ICommand RefreshRevitCadLinksCommand
	{
		[CompilerGenerated]
		get
		{
			return CiVl5NROYXC;
		}
	}

	public ICommand LoadRevitCadLinkUnderlayCommand
	{
		[CompilerGenerated]
		get
		{
			return LvJl5cNIorE;
		}
	}

	public ICommand StartCadCropScopeCommand
	{
		[CompilerGenerated]
		get
		{
			return YI3l5TgyQVb;
		}
	}

	public ICommand ClearCadScopeCommand
	{
		[CompilerGenerated]
		get
		{
			return Iynl532fyKH;
		}
	}

	public ICommand StartCadAlignBaseCommand
	{
		[CompilerGenerated]
		get
		{
			return xcal5ZghlZ7;
		}
	}

	public ICommand ResetCadAlignmentCommand
	{
		[CompilerGenerated]
		get
		{
			return cwFl5PEExIW;
		}
	}

	public ICommand RotateCad90Command
	{
		[CompilerGenerated]
		get
		{
			return DHCl5RZEhT9;
		}
	}

	public ICommand SetCadScaleMmCommand
	{
		[CompilerGenerated]
		get
		{
			return yQCl5JxqfdK;
		}
	}

	public ICommand SetCadScaleMCommand
	{
		[CompilerGenerated]
		get
		{
			return qXVl5D4An7U;
		}
	}

	public ICommand SetCadScaleCmCommand
	{
		[CompilerGenerated]
		get
		{
			return yFOl5b02Xlp;
		}
	}

	public ICommand SelectAllCadLayersCommand
	{
		[CompilerGenerated]
		get
		{
			return VZjl5vZVyYN;
		}
	}

	public ICommand DeselectAllCadLayersCommand
	{
		[CompilerGenerated]
		get
		{
			return RtVl5BfBaFe;
		}
	}

	public ICommand SelectStructuralCadLayersCommand
	{
		[CompilerGenerated]
		get
		{
			return B7Ol5GBdy3p;
		}
	}

	public ICommand AutoDetectAndBuildAllCadCommand
	{
		[CompilerGenerated]
		get
		{
			return YN1l5hpShLq;
		}
	}

	public ICommand ClearCadUnderlayCommand
	{
		[CompilerGenerated]
		get
		{
			return gMll5wSjVHC;
		}
	}

	public ICommand BuildColumnsFromCadLayerCommand
	{
		[CompilerGenerated]
		get
		{
			return oa5l5QBWBOF;
		}
	}

	public ICommand BuildBeamsFromCadLayerCommand
	{
		[CompilerGenerated]
		get
		{
			return PEQl56n7ovE;
		}
	}

	public ICommand BuildGridsFromCadLayerCommand
	{
		[CompilerGenerated]
		get
		{
			return zQul5rEBDZu;
		}
	}

	public ICommand ClearAllGridsCommand
	{
		[CompilerGenerated]
		get
		{
			return xTZl5X2FVZH;
		}
	}

	public ICommand BuildBoundaryFromCadLayerCommand
	{
		[CompilerGenerated]
		get
		{
			return rMJl50dHaoN;
		}
	}

	public ICommand BuildSingleElementFromCadCommand
	{
		[CompilerGenerated]
		get
		{
			return lRgl52eNULY;
		}
	}

	public ICommand ToggleCadLayerVisibilityCommand
	{
		[CompilerGenerated]
		get
		{
			return oN2l5fVWLLr;
		}
	}

	public ICommand SwitchToCadMasterViewCommand
	{
		[CompilerGenerated]
		get
		{
			return kOEl5IKdCy4;
		}
	}

	public ICommand SwitchToPlanViewCommand
	{
		[CompilerGenerated]
		get
		{
			return V1ul5yPJGSV;
		}
	}

	public ICommand PickPushBasePointCommand
	{
		[CompilerGenerated]
		get
		{
			return E7Ql5SsuCim;
		}
	}

	public ICommand PickPushTargetPointCommand
	{
		[CompilerGenerated]
		get
		{
			return Nxll5WV8JKY;
		}
	}

	public ICommand ResetPushPointsCommand
	{
		[CompilerGenerated]
		get
		{
			return JDpl58TI6gi;
		}
	}

	public ICommand PushSelectedElementsToLevelCommand
	{
		[CompilerGenerated]
		get
		{
			return Rtkl55sRuAD;
		}
	}

	public ICommand CopyAndPushSelectedElementsToLevelCommand
	{
		[CompilerGenerated]
		get
		{
			return wJKl5uqBh87;
		}
	}

	public ICommand AddLevelAboveCommand
	{
		[CompilerGenerated]
		get
		{
			return Eq2l51vxwZM;
		}
	}

	public ICommand AddLevelBelowCommand
	{
		[CompilerGenerated]
		get
		{
			return Avtl577AFnO;
		}
	}

	public ICommand DeleteLevelItemCommand
	{
		[CompilerGenerated]
		get
		{
			return uo7l5OIFkCL;
		}
	}

	public ICommand SetActiveLevelItemCommand
	{
		[CompilerGenerated]
		get
		{
			return W9cl5qWlF69;
		}
	}

	public ICommand ApplyLevelTableCommand
	{
		[CompilerGenerated]
		get
		{
			return rpml5gIhHok;
		}
	}

	public ICommand ToggleSnapCommand
	{
		[CompilerGenerated]
		get
		{
			return yK4l5aElVkB;
		}
	}

	public ICommand ToggleOrthoCommand
	{
		[CompilerGenerated]
		get
		{
			return p5wl5KqDCVR;
		}
	}

	public ICommand ToggleVisibilityCommand
	{
		[CompilerGenerated]
		get
		{
			return AOLl5EZ9XEh;
		}
	}

	public ICommand ToggleSnapModeCommand
	{
		[CompilerGenerated]
		get
		{
			return yOVl546kf6B;
		}
	}

	public ICommand ApplyBeamRef1DistanceCommand
	{
		[CompilerGenerated]
		get
		{
			return j57l5okBXvV;
		}
	}

	public ICommand ApplyBeamRef2DistanceCommand
	{
		[CompilerGenerated]
		get
		{
			return y9cl5k81mUs;
		}
	}

	public ICommand MoveGridsToOriginCommand
	{
		[CompilerGenerated]
		get
		{
			return Kn4l5AdGSUR;
		}
	}

	public CanvasViewMode ViewMode
	{
		get
		{
			return IhTl5FDhu8l;
		}
		set
		{
			if (IhTl5FDhu8l != value)
			{
				IhTl5FDhu8l = value;
				NL0lf4hvXlG("ViewMode");
				NL0lf4hvXlG("IsPlanView");
				NL0lf4hvXlG("IsElevationView");
				NL0lf4hvXlG("Is3DView");
				NL0lf4hvXlG("IsCadMasterView");
				NL0lf4hvXlG("IsElevationMode");
				NL0lf4hvXlG("IsPlanMode");
				NL0lf4hvXlG("Is3DMode");
				NL0lf4hvXlG("IsCadMasterMode");
				NL0lf4hvXlG("IsMainModelTab");
				NL0lf4hvXlG("IsCadDraftTab");
				NL0lf4hvXlG("ViewModeTitle");
				YXSlXAXIDGb();
				JmolfhMMIkd(StatusText);
			}
		}
	}

	public bool IsPlanView => ViewMode == CanvasViewMode.Plan2D;

	public bool IsElevationView => ViewMode == CanvasViewMode.Elevation;

	public bool Is3DView => ViewMode == CanvasViewMode.View3D;

	public bool IsCadMasterView => ViewMode == CanvasViewMode.CadMaster;

	public bool IsElevationMode => ViewMode == CanvasViewMode.Elevation;

	public bool IsPlanMode => ViewMode == CanvasViewMode.Plan2D;

	public bool Is3DMode => ViewMode == CanvasViewMode.View3D;

	public bool IsCadMasterMode => ViewMode == CanvasViewMode.CadMaster;

	public bool IsMainModelTab
	{
		get
		{
			return ViewMode != CanvasViewMode.CadMaster;
		}
		set
		{
			if (value && ViewMode == CanvasViewMode.CadMaster)
			{
				ViewMode = CanvasViewMode.Plan2D;
				if (SelectedInspectorTabIndex == 3)
				{
					SelectedInspectorTabIndex = 0;
				}
				NL0lf4hvXlG("IsMainModelTab");
				NL0lf4hvXlG("IsCadDraftTab");
			}
		}
	}

	public bool IsCadDraftTab
	{
		get
		{
			return ViewMode == CanvasViewMode.CadMaster;
		}
		set
		{
			if (value && ViewMode != CanvasViewMode.CadMaster)
			{
				ViewMode = CanvasViewMode.CadMaster;
				SelectedInspectorTabIndex = 3;
				NL0lf4hvXlG("IsCadDraftTab");
				NL0lf4hvXlG("IsMainModelTab");
			}
		}
	}

	public string ViewModeTitle
	{
		get
		{
			object obj;
			switch (ViewMode)
			{
			case CanvasViewMode.CadMaster:
				return "Soạn thảo CAD & Định vị Mốc các tầng";
			case CanvasViewMode.View3D:
				return "Phối cảnh 3D khung kết cấu";
			case CanvasViewMode.Elevation:
				return "Mặt đứng kết cấu - " + SelectedElevationGridName;
			default:
				return "Mặt bằng 2D";
			case CanvasViewMode.Plan2D:
				{
					DraftLevel selectedLevel = SelectedLevel;
					if (selectedLevel == null)
					{
						obj = null;
					}
					else
					{
						obj = selectedLevel.Name;
						if (obj != null)
						{
							goto IL_0066;
						}
					}
					obj = "Tầng";
					goto IL_0066;
				}
				IL_0066:
				return "Mặt bằng 2D - " + (string?)obj;
			}
		}
	}

	public bool IsWhiteBackground
	{
		get
		{
			return kTrl5YpOFOg;
		}
		set
		{
			if (kTrl5YpOFOg != value)
			{
				kTrl5YpOFOg = value;
				NL0lf4hvXlG("IsWhiteBackground");
				NL0lf4hvXlG("IsDarkBackground");
				NL0lf4hvXlG("ThemeToggleText");
				JmolfhMMIkd(kTrl5YpOFOg ? "Đã chuyển sang nền trắng." : "Đã chuyển sang nền tối.");
			}
		}
	}

	public bool IsDarkBackground => !IsWhiteBackground;

	public string ThemeToggleText
	{
		get
		{
			if (IsWhiteBackground)
			{
				return "Nền tối";
			}
			return "Nền sáng";
		}
	}

	public ICommand ToggleCanvasThemeCommand
	{
		[CompilerGenerated]
		get
		{
			return G8Jl5d1tGcM;
		}
	}

	public IReadOnlyList<string> ElevationGridNames => AN8l5pYI8Ns;

	public string SelectedElevationGridName
	{
		get
		{
			if (string.IsNullOrEmpty(raSl5tWTlvB) && AN8l5pYI8Ns.Count > 0)
			{
				raSl5tWTlvB = AN8l5pYI8Ns[0];
			}
			return raSl5tWTlvB;
		}
		set
		{
			if (!string.IsNullOrEmpty(value) && !(raSl5tWTlvB == value))
			{
				raSl5tWTlvB = value;
				NL0lf4hvXlG("SelectedElevationGridName");
				NL0lf4hvXlG("ViewModeTitle");
				JmolfhMMIkd("Đang xem " + value);
			}
		}
	}

	public DraftDocument Document => Session.Document;

	public ICommand ToggleBeamAlignmentCommand
	{
		[CompilerGenerated]
		get
		{
			return zaMl5z5vWAl;
		}
	}

	public ICommand ToggleColumnAnchorCommand
	{
		[CompilerGenerated]
		get
		{
			return qKUluVVxJo5;
		}
	}

	public ICommand RotateColumnCommand
	{
		[CompilerGenerated]
		get
		{
			return m9GlunCOoWp;
		}
	}

	public ICommand SetColumnAnchorCommand
	{
		[CompilerGenerated]
		get
		{
			return vRJlus4A0px;
		}
	}

	public ICommand SetSelectedColumnAnchorCommand
	{
		[CompilerGenerated]
		get
		{
			return VRXluHpuBds;
		}
	}

	public ICommand AddCustomSectionCommand
	{
		[CompilerGenerated]
		get
		{
			return hRBluUxAQK3;
		}
	}

	public ICommand ApplyDefaultFamiliesCommand
	{
		[CompilerGenerated]
		get
		{
			return JYdluLTIVVx;
		}
	}

	public ICommand UpdateSelectedSectionCommand
	{
		[CompilerGenerated]
		get
		{
			return bQWluCFnTWk;
		}
	}

	public ICommand DeleteSelectedSectionCommand
	{
		[CompilerGenerated]
		get
		{
			return iEKluiXhFuD;
		}
	}

	public ICommand DeleteSectionCommand
	{
		[CompilerGenerated]
		get
		{
			return frrlueTRdvP;
		}
	}

	public ObservableCollection<SectionProfile> ProjectSections
	{
		[CompilerGenerated]
		get
		{
			return hDflulkhpRg;
		}
	}

	public SectionProfile? SelectedProjectSection
	{
		get
		{
			return Y9rluMXAbnW;
		}
		set
		{
			Y9rluMXAbnW = value;
			NL0lf4hvXlG("SelectedProjectSection");
			NL0lf4hvXlG("HasSelectedProjectSection");
			wNclXYufawi();
		}
	}

	public bool HasSelectedProjectSection => SelectedProjectSection != null;

	public string EditSectionName
	{
		get
		{
			return l59lu95ZHrw;
		}
		set
		{
			l59lu95ZHrw = value;
			NL0lf4hvXlG("EditSectionName");
		}
	}

	public string? EditSectionFamily
	{
		get
		{
			return wEiluxsHxuY;
		}
		set
		{
			wEiluxsHxuY = value;
			NL0lf4hvXlG("EditSectionFamily");
		}
	}

	public double EditSectionWidth
	{
		get
		{
			return tCrlumm4Sdv;
		}
		set
		{
			tCrlumm4Sdv = value;
			NL0lf4hvXlG("EditSectionWidth");
		}
	}

	public double EditSectionDepth
	{
		get
		{
			return aT9lujk1dpi;
		}
		set
		{
			aT9lujk1dpi = value;
			NL0lf4hvXlG("EditSectionDepth");
		}
	}

	public double EditSectionThickness
	{
		get
		{
			return TOdluNhxlgS;
		}
		set
		{
			TOdluNhxlgS = value;
			NL0lf4hvXlG("EditSectionThickness");
		}
	}

	public ObservableCollection<string> AvailableEditFamilies
	{
		[CompilerGenerated]
		get
		{
			return rZrlucYoYQL;
		}
	}

	public ObservableCollection<string> SectionUsageOptions
	{
		[CompilerGenerated]
		get
		{
			return ME5luTr6RJg;
		}
	}

	public string NewSectionName
	{
		get
		{
			return HjQlu3SRlh8;
		}
		set
		{
			HjQlu3SRlh8 = value;
			NL0lf4hvXlG("NewSectionName");
		}
	}

	public string NewSectionUsage
	{
		get
		{
			return z9QluZa99Mk;
		}
		set
		{
			z9QluZa99Mk = value ?? "Cột (Column)";
			NL0lf4hvXlG("NewSectionUsage");
			sROlXFRoYky();
		}
	}

	public bool IsSectionWidthEnabled
	{
		get
		{
			if (!z9QluZa99Mk.Contains("Sàn"))
			{
				return !z9QluZa99Mk.Contains("Slab");
			}
			return false;
		}
	}

	public bool IsSectionDepthEnabled
	{
		get
		{
			if (z9QluZa99Mk.Contains("Sàn") || z9QluZa99Mk.Contains("Slab") || z9QluZa99Mk.Contains("Vách"))
			{
				return false;
			}
			return !z9QluZa99Mk.Contains("Wall");
		}
	}

	public bool IsSectionThicknessEnabled
	{
		get
		{
			if (z9QluZa99Mk.Contains("Sàn") || z9QluZa99Mk.Contains("Slab") || z9QluZa99Mk.Contains("Vách") || z9QluZa99Mk.Contains("Wall") || z9QluZa99Mk.Contains("Móng"))
			{
				return true;
			}
			return z9QluZa99Mk.Contains("Foundation");
		}
	}

	public string SectionWidthLabel
	{
		get
		{
			if (!z9QluZa99Mk.Contains("Vách") && !z9QluZa99Mk.Contains("Wall"))
			{
				return "Bề rộng b";
			}
			return "Dày vách b";
		}
	}

	public string SectionDepthLabel
	{
		get
		{
			if (z9QluZa99Mk.Contains("Móng") || z9QluZa99Mk.Contains("Foundation"))
			{
				return "Chiều dài l";
			}
			return "Chiều cao h";
		}
	}

	public string SectionThicknessLabel
	{
		get
		{
			if (z9QluZa99Mk.Contains("Sàn") || z9QluZa99Mk.Contains("Slab"))
			{
				return "Dày sàn t";
			}
			if (!z9QluZa99Mk.Contains("Vách") && !z9QluZa99Mk.Contains("Wall"))
			{
				if (z9QluZa99Mk.Contains("Móng") || z9QluZa99Mk.Contains("Foundation"))
				{
					return "Dày móng h";
				}
				return "Dày sàn t";
			}
			return "Bề dày t";
		}
	}

	public double NewSectionWidthMm
	{
		get
		{
			return uVAluPAeUTb;
		}
		set
		{
			uVAluPAeUTb = value;
			NL0lf4hvXlG("NewSectionWidthMm");
		}
	}

	public double NewSectionDepthMm
	{
		get
		{
			return K0gluRlCNq6;
		}
		set
		{
			K0gluRlCNq6 = value;
			NL0lf4hvXlG("NewSectionDepthMm");
		}
	}

	public double NewSectionThicknessMm
	{
		get
		{
			return nDeluJ3fstG;
		}
		set
		{
			nDeluJ3fstG = value;
			NL0lf4hvXlG("NewSectionThicknessMm");
		}
	}

	public string? SelectedDefaultColumnFamily
	{
		get
		{
			return DBQluDIDWsj;
		}
		set
		{
			DBQluDIDWsj = value;
			NL0lf4hvXlG("SelectedDefaultColumnFamily");
		}
	}

	public string? SelectedDefaultBeamFamily
	{
		get
		{
			return uK9lub3UsxQ;
		}
		set
		{
			uK9lub3UsxQ = value;
			NL0lf4hvXlG("SelectedDefaultBeamFamily");
		}
	}

	public string? SelectedDefaultFoundationFamily
	{
		get
		{
			return Vm2luvGVuEI;
		}
		set
		{
			Vm2luvGVuEI = value;
			NL0lf4hvXlG("SelectedDefaultFoundationFamily");
		}
	}

	public string? SelectedDefaultFloorType
	{
		get
		{
			return wluluBMVRji;
		}
		set
		{
			if (wluluBMVRji != value)
			{
				wluluBMVRji = value;
				NL0lf4hvXlG("SelectedDefaultFloorType");
				X3ll0VgCWfP(value);
			}
		}
	}

	public string? SelectedDefaultWallType
	{
		get
		{
			return RtjluGRIAny;
		}
		set
		{
			RtjluGRIAny = value;
			NL0lf4hvXlG("SelectedDefaultWallType");
		}
	}

	public ObservableCollection<string> AvailableColumnFamilies
	{
		[CompilerGenerated]
		get
		{
			return EYdluhbq9y7;
		}
	}

	public ObservableCollection<string> AvailableBeamFamilies
	{
		[CompilerGenerated]
		get
		{
			return rybluwXN5Us;
		}
	}

	public ObservableCollection<string> AvailableFoundationFamilies
	{
		[CompilerGenerated]
		get
		{
			return uFTluQ08R1o;
		}
	}

	public ObservableCollection<string> AvailableFloorTypes
	{
		[CompilerGenerated]
		get
		{
			return CEvlu62n0VC;
		}
	}

	public ObservableCollection<string> AvailableWallTypes
	{
		[CompilerGenerated]
		get
		{
			return fBhlurpc8gy;
		}
	}

	public ObservableCollection<string> AvailableRevitFamilies
	{
		[CompilerGenerated]
		get
		{
			return s4Ylu0wjQEg;
		}
	}

	public StructuralElementCategory? ActiveCategory => ActiveTool switch
	{
		"Cột" => (StructuralElementCategory?)StructuralElementCategory.Column, 
		"Dầm" => StructuralElementCategory.Beam, 
		"Vách" => StructuralElementCategory.Wall, 
		"Sàn" => StructuralElementCategory.Slab, 
		"Móng" => StructuralElementCategory.Foundation, 
		_ => null, 
	};

	public bool HasActiveSections => AvailableActiveSections.Count > 0;

	public bool IsColumnTool => ActiveTool == "Cột";

	public bool IsFoundationTool => ActiveTool == "Móng";

	public bool IsSlabTool => ActiveTool == "Sàn";

	public IReadOnlyList<SectionProfile> AvailableActiveSections
	{
		get
		{
			if (ActiveCategory.HasValue)
			{
				return (from s in Session.Document.Sections
					where s.Supports(ActiveCategory.Value)
					orderby s.Name
					select s).ToList();
			}
			return Array.Empty<SectionProfile>();
		}
	}

	public SectionProfile? SelectedActiveSection
	{
		get
		{
			if (ActiveCategory.HasValue)
			{
				DraftSectionId? draftSectionId = G2BlWFJgDpC.JcrlFkRP6ry(ActiveCategory.Value);
				if (draftSectionId.HasValue && Session.Document.CKklgLXWDhO(draftSectionId.Value, out var pRHT0GlqVLOP9ZMEH8dQ_))
				{
					return pRHT0GlqVLOP9ZMEH8dQ_;
				}
				SectionProfile sectionProfile2 = AvailableActiveSections.FirstOrDefault();
				if (sectionProfile2 != null)
				{
					G2BlWFJgDpC.kT7lFohk2yT(ActiveCategory.Value, sectionProfile2.Id);
				}
				return sectionProfile2;
			}
			return null;
		}
		set
		{
			if (value != null && ActiveCategory.HasValue)
			{
				G2BlWFJgDpC.kT7lFohk2yT(ActiveCategory.Value, value.Id);
				NL0lf4hvXlG("SelectedActiveSection");
				NL0lf4hvXlG("ActiveSectionSummary");
				NL0lf4hvXlG("ActiveSectionDimensions");
				voVl0ReBTOK();
				JmolfhMMIkd("Chọn tiết diện " + value.Name);
			}
		}
	}

	public IReadOnlyList<SectionProfile> ColumnSections => (from s in Session.Document.Sections
		where s.Supports(StructuralElementCategory.Column)
		orderby s.Name
		select s).ToList();

	public IReadOnlyList<SectionProfile> BeamSections => (from s in Session.Document.Sections
		where s.Supports(StructuralElementCategory.Beam)
		orderby s.Name
		select s).ToList();

	public IReadOnlyList<SectionProfile> FoundationSections => (from s in Session.Document.Sections
		where s.Supports(StructuralElementCategory.Foundation)
		orderby s.Name
		select s).ToList();

	public IReadOnlyList<SectionProfile> SlabSections => (from s in Session.Document.Sections
		where s.Supports(StructuralElementCategory.Slab)
		orderby s.Name
		select s).ToList();

	public SectionProfile? SelectedAutoColumnSection
	{
		get
		{
			if (!YWYlu2O12xX.HasValue || !Session.Document.CKklgLXWDhO(YWYlu2O12xX.Value, out var pRHT0GlqVLOP9ZMEH8dQ_))
			{
				return ColumnSections.FirstOrDefault();
			}
			return pRHT0GlqVLOP9ZMEH8dQ_;
		}
		set
		{
			YWYlu2O12xX = value?.Id;
			NL0lf4hvXlG("SelectedAutoColumnSection");
		}
	}

	public SectionProfile? SelectedAutoBeamSection
	{
		get
		{
			if (!CYUlufjQWeD.HasValue || !Session.Document.CKklgLXWDhO(CYUlufjQWeD.Value, out var pRHT0GlqVLOP9ZMEH8dQ_))
			{
				return BeamSections.FirstOrDefault();
			}
			return pRHT0GlqVLOP9ZMEH8dQ_;
		}
		set
		{
			CYUlufjQWeD = value?.Id;
			NL0lf4hvXlG("SelectedAutoBeamSection");
		}
	}

	public SectionProfile? SelectedAutoFoundationSection
	{
		get
		{
			if (QQoluIbBK4T.HasValue && Session.Document.CKklgLXWDhO(QQoluIbBK4T.Value, out var pRHT0GlqVLOP9ZMEH8dQ_))
			{
				return pRHT0GlqVLOP9ZMEH8dQ_;
			}
			return FoundationSections.FirstOrDefault();
		}
		set
		{
			QQoluIbBK4T = value?.Id;
			NL0lf4hvXlG("SelectedAutoFoundationSection");
		}
	}

	public SectionProfile? SelectedAutoSlabSection
	{
		get
		{
			if (!WXAluyhcFch.HasValue || !Session.Document.CKklgLXWDhO(WXAluyhcFch.Value, out var pRHT0GlqVLOP9ZMEH8dQ_))
			{
				if (!string.IsNullOrWhiteSpace(SelectedDefaultFloorType))
				{
					SectionProfile sectionProfile2 = SlabSections.FirstOrDefault((SectionProfile sectionProfile3) =>
					{
						if (sectionProfile3.Name.Equals(SelectedDefaultFloorType, StringComparison.OrdinalIgnoreCase))
						{
							return true;
						}
						return !string.IsNullOrWhiteSpace(sectionProfile3.FamilyName) && sectionProfile3.FamilyName.Equals(SelectedDefaultFloorType, StringComparison.OrdinalIgnoreCase);
					});
					if (sectionProfile2 != null)
					{
						return sectionProfile2;
					}
				}
				return SlabSections.FirstOrDefault();
			}
			return pRHT0GlqVLOP9ZMEH8dQ_;
		}
		set
		{
			WXAluyhcFch = value?.Id;
			if (value != null)
			{
				G2BlWFJgDpC.kT7lFohk2yT(StructuralElementCategory.Slab, value.Id);
				if (string.IsNullOrWhiteSpace(value.FamilyName))
				{
					wluluBMVRji = value.Name;
				}
				else
				{
					wluluBMVRji = value.FamilyName;
				}
				xefl8kiM0VM = ((value.ThicknessMm <= 0.0) ? 100.0 : value.ThicknessMm);
				NL0lf4hvXlG("SelectedDefaultFloorType");
				NL0lf4hvXlG("AutoSlabThicknessMm");
				NL0lf4hvXlG("SelectedActiveSection");
			}
			NL0lf4hvXlG("SelectedAutoSlabSection");
		}
	}

	public string ActiveSectionSummary
	{
		get
		{
			if (SelectedActiveSection != null)
			{
				return SelectedActiveSection.Name + " (" + SelectedActiveSection.DimensionsText + ")";
			}
			return string.Empty;
		}
	}

	public string ActiveSectionDimensions
	{
		get
		{
			SectionProfile? selectedActiveSection = SelectedActiveSection;
			object obj;
			if (selectedActiveSection != null)
			{
				obj = selectedActiveSection.DimensionsText;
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

	public ColumnPlacementAnchor DrawColumnAnchor
	{
		get
		{
			return G2BlWFJgDpC.ColumnAnchor;
		}
		set
		{
			G2BlWFJgDpC.ColumnAnchor = value;
			NL0lf4hvXlG("DrawColumnAnchor");
			NL0lf4hvXlG("ColumnAnchorDisplayName");
			voVl0ReBTOK();
			JmolfhMMIkd("Điểm neo cột: " + ColumnAnchorDisplayName);
		}
	}

	public double DrawColumnRotation
	{
		get
		{
			return G2BlWFJgDpC.ColumnRotationDegrees;
		}
		set
		{
			G2BlWFJgDpC.ColumnRotationDegrees = value;
			NL0lf4hvXlG("DrawColumnRotation");
			voVl0ReBTOK();
			JmolfhMMIkd($"Góc xoay: {value:0}°");
		}
	}

	public string ColumnAnchorDisplayName => DrawColumnAnchor switch
	{
		ColumnPlacementAnchor.BottomRight => "Góc BR [ ◿ ]", 
		ColumnPlacementAnchor.BottomLeft => "Góc BL [ ◺ ]", 
		ColumnPlacementAnchor.TopRight => "Góc TR [ ◹ ]", 
		ColumnPlacementAnchor.MiddleLeft => "Mép Trái [ ⫳ ]", 
		ColumnPlacementAnchor.TopLeft => "Góc TL [ ◸ ]", 
		ColumnPlacementAnchor.BottomCenter => "Mép Dưới [ ⫱ ]", 
		ColumnPlacementAnchor.TopCenter => "Mép Trên [ ⫲ ]", 
		ColumnPlacementAnchor.MiddleRight => "Mép Phải [ ⫴ ]", 
		_ => "Tâm [ ✛ ]", 
	};

	public ElementAlignment DrawBeamAlignment
	{
		get
		{
			return G2BlWFJgDpC.DrawAlignment;
		}
		set
		{
			G2BlWFJgDpC.DrawAlignment = value;
			NL0lf4hvXlG("DrawBeamAlignment");
			NL0lf4hvXlG("AlignmentDisplayName");
			voVl0ReBTOK();
			JmolfhMMIkd("Căn lề dầm: " + AlignmentDisplayName);
		}
	}

	public BeamDrawMode DrawBeamMode
	{
		get
		{
			return G2BlWFJgDpC.DrawBeamMode;
		}
		set
		{
			G2BlWFJgDpC.jMalFFqUoX7(value);
			NL0lf4hvXlG("DrawBeamMode");
			NL0lf4hvXlG("BeamModeDisplayName");
			NL0lf4hvXlG("IsBeamModeTwoPoints");
			NL0lf4hvXlG("IsBeamModeContinuous");
			NL0lf4hvXlG("IsBeamModeArc");
			NL0lf4hvXlG("IsBeamModeSweep");
			NL0lf4hvXlG("IsBeamModePickLines");
			StatusText = G2BlWFJgDpC.Status;
			voVl0ReBTOK();
			JmolfhMMIkd(StatusText);
		}
	}

	public string BeamModeDisplayName => DrawBeamMode switch
	{
		BeamDrawMode.PickLines => "Pick đường [ ⤹ ]", 
		BeamDrawMode.Arc => "Cung tròn [ ⌒ ]", 
		BeamDrawMode.TwoPoints => "2 Điểm [ ╱ ]", 
		BeamDrawMode.SweepColumns => "Quét lướt cột [ ⇶ ]", 
		BeamDrawMode.Continuous => "Liên tục [ ⌇ ]", 
		_ => "2 Điểm", 
	};

	public bool IsBeamModeTwoPoints => DrawBeamMode == BeamDrawMode.TwoPoints;

	public bool IsBeamModeContinuous => DrawBeamMode == BeamDrawMode.Continuous;

	public bool IsBeamModeArc => DrawBeamMode == BeamDrawMode.Arc;

	public bool IsBeamModeSweep => DrawBeamMode == BeamDrawMode.SweepColumns;

	public bool IsBeamModePickLines => DrawBeamMode == BeamDrawMode.PickLines;

	public bool IsBeamTool => ActiveTool == "Dầm";

	public bool IsBeamOrWallTool
	{
		get
		{
			if (ActiveTool == "Dầm")
			{
				return true;
			}
			return ActiveTool == "Vách";
		}
	}

	public string AlignmentDisplayName => DrawBeamAlignment switch
	{
		ElementAlignment.LeftFace => "Căn trái [ ⇥ ]", 
		ElementAlignment.RightFace => "Căn phải [ ⇤ ]", 
		_ => "Căn tim [ ⫴ ]", 
	};

	public DraftSession Session
	{
		[CompilerGenerated]
		get
		{
			return jELluSItvyi;
		}
		[CompilerGenerated]
		private set
		{
			jELluSItvyi = value;
		}
	}

	public string? CurrentDraftFilePath
	{
		get
		{
			return y5ZluWUulnu;
		}
		private set
		{
			if (y5ZluWUulnu != value)
			{
				y5ZluWUulnu = value;
				NL0lf4hvXlG("CurrentDraftFilePath");
				NL0lf4hvXlG("DraftTitle");
			}
		}
	}

	public string DraftTitle
	{
		get
		{
			string? text;
			if (string.IsNullOrWhiteSpace(y5ZluWUulnu))
			{
				text = ProjectName + " (Phương án mới)";
			}
			else
			{
				text = Path.GetFileName(y5ZluWUulnu);
				if (text == null)
				{
					return "";
				}
			}
			return text;
		}
	}

	public DraftLevelId ActiveLevelId
	{
		[CompilerGenerated]
		get
		{
			return pJFlu8IgVZY;
		}
		[CompilerGenerated]
		private set
		{
			pJFlu8IgVZY = value;
		}
	}

	public string ProjectName => Session.Document.Name;

	public IReadOnlyList<DraftLevel> Levels => Session.Document.Levels.OrderBy((DraftLevel level) => level.ElevationMm).ToList();

	public IReadOnlyList<DraftLevel> ElevationLevels => Session.Document.Levels.OrderByDescending((DraftLevel level) => level.ElevationMm).ToList();

	public DraftLevel SelectedLevel
	{
		get
		{
			return Levels.First((DraftLevel draftLevel_3) => draftLevel_3.Id == ActiveLevelId);
		}
		set
		{
			if (value != null && value.Id != ActiveLevelId)
			{
				aIul0bFBfVh(value.Id);
				NL0lf4hvXlG("SelectedLevel");
				NL0lf4hvXlG("CanGoNextLevel");
				NL0lf4hvXlG("CanGoPreviousLevel");
				csYlf6HM5eh();
			}
		}
	}

	public bool CanGoNextLevel
	{
		get
		{
			List<DraftLevel> list = Levels.ToList();
			int num = list.FindIndex((DraftLevel draftLevel_3) => draftLevel_3.Id == ActiveLevelId);
			if (num < 0)
			{
				return false;
			}
			return num < list.Count - 1;
		}
	}

	public bool CanGoPreviousLevel => Levels.ToList().FindIndex((DraftLevel draftLevel_3) => draftLevel_3.Id == ActiveLevelId) > 0;

	public IReadOnlyCollection<DraftEntityId> SelectionIds => Session.Selection.SelectedIds;

	public bool HasSelection => Session.Selection.SelectedIds.Count > 0;

	public int SelectedCount => Session.Selection.SelectedIds.Count;

	public string SelectedSummary
	{
		get
		{
			if (SelectedCount != 0)
			{
				return $"Đã chọn {SelectedCount} đối tượng";
			}
			return "Chưa chọn đối tượng";
		}
	}

	public bool HasSelectedStructuralElements => SelectionIds.Any((DraftEntityId draftEntityId_0) => Session.Document.boXlgCnG9Rl(draftEntityId_0, out var _));

	public IReadOnlyList<SectionProfile> CompatibleSections
	{
		get
		{
			List<StructuralElement> list = SelectedElements();
			if (list.Count == 0 || list.Select((StructuralElement item) => item.Category).Distinct().Count() != 1)
			{
				return Array.Empty<SectionProfile>();
			}
			StructuralElementCategory tREJ6iIj0kP = list[0].Category;
			return (from section in Session.Document.Sections
				where section.Supports(tREJ6iIj0kP)
				orderby section.Name
				select section).ToList();
		}
	}

	public IReadOnlyList<ElementAlignment> Alignments
	{
		[CompilerGenerated]
		get
		{
			return jAvlu5s38Ag;
		}
	}

	public bool CanEditStructural => SelectedElements().Count > 0;

	public bool CanEditGrid
	{
		get
		{
			if (SelectionIds.Count != 1)
			{
				return false;
			}
			DraftGrid qctkcFlqWSLUZOg3NJGY_;
			return Session.Document.imglgUvROSb(SelectionIds.First(), out qctkcFlqWSLUZOg3NJGY_);
		}
	}

	public bool CanAlignToGrid
	{
		get
		{
			if (CanEditStructural)
			{
				return Session.Document.Grids.Count > 0;
			}
			return false;
		}
	}

	public string InspectorCategory => EA2lf8tYyvu();

	public SectionProfile? InspectorSection
	{
		get
		{
			return WeXlWtIWHTs;
		}
		set
		{
			if (WeXlWtIWHTs != value)
			{
				WeXlWtIWHTs = value;
				NL0lf4hvXlG("InspectorSection");
				if (!MMol8Hyj4Kp && value != null)
				{
					e7gl2jHbHCV(value);
				}
			}
		}
	}

	public ElementAlignment InspectorAlignment
	{
		get
		{
			return vFalWzKpLZn;
		}
		set
		{
			if (vFalWzKpLZn != value)
			{
				vFalWzKpLZn = value;
				NL0lf4hvXlG("InspectorAlignment");
				if (!MMol8Hyj4Kp)
				{
					vYpl2NkISon(value);
				}
			}
		}
	}

	public double InspectorBaseOffsetMm
	{
		get
		{
			return gW2l8VrMtLs;
		}
		set
		{
			if (Math.Abs(gW2l8VrMtLs - value) > 0.001)
			{
				gW2l8VrMtLs = value;
				NL0lf4hvXlG("InspectorBaseOffsetMm");
				if (!MMol8Hyj4Kp)
				{
					RfQl2c9V4aG(value);
				}
			}
		}
	}

	public double InspectorRotationDegrees
	{
		get
		{
			return dDgl8n8NK9P;
		}
		set
		{
			if (Math.Abs(dDgl8n8NK9P - value) > 0.001)
			{
				dDgl8n8NK9P = value;
				NL0lf4hvXlG("InspectorRotationDegrees");
				if (!MMol8Hyj4Kp)
				{
					lCIl2TNXuNS(value);
				}
			}
		}
	}

	public double InspectorHeightMm
	{
		get
		{
			return WNXl8stb53j;
		}
		set
		{
			if (Math.Abs(WNXl8stb53j - value) > 0.001)
			{
				WNXl8stb53j = value;
				NL0lf4hvXlG("InspectorHeightMm");
				if (!MMol8Hyj4Kp)
				{
					Shjl23g1DPy(value);
				}
			}
		}
	}

	public DraftLevel? DrawColumnBaseLevel
	{
		get
		{
			return Session.Document.Levels.FirstOrDefault((DraftLevel draftLevel_3) => draftLevel_3.Id == (G2BlWFJgDpC.ColumnBaseLevelId ?? ActiveLevelId));
		}
		set
		{
			if (value != null)
			{
				G2BlWFJgDpC.ColumnBaseLevelId = value.Id;
				NL0lf4hvXlG("DrawColumnBaseLevel");
				NL0lf4hvXlG("DrawColumnBaseLevelName");
				voVl0ReBTOK();
			}
		}
	}

	public string DrawColumnBaseLevelName
	{
		get
		{
			DraftLevel? drawColumnBaseLevel = DrawColumnBaseLevel;
			object obj;
			if (drawColumnBaseLevel != null)
			{
				obj = drawColumnBaseLevel.Name;
				if (obj != null)
				{
					goto IL_001e;
				}
			}
			else
			{
				obj = null;
			}
			obj = "Tầng vẽ";
			goto IL_001e;
			IL_001e:
			return (string)obj;
		}
	}

	public DraftLevel? DrawColumnTopLevel
	{
		get
		{
			if (!G2BlWFJgDpC.ColumnTopLevelId.HasValue)
			{
				int num = Levels.ToList().FindIndex((DraftLevel draftLevel_3) => draftLevel_3.Id == (G2BlWFJgDpC.ColumnBaseLevelId ?? ActiveLevelId));
				if (num >= 0 && num < Levels.Count - 1)
				{
					return Levels[num + 1];
				}
				return null;
			}
			return Session.Document.Levels.FirstOrDefault((DraftLevel draftLevel_3) => draftLevel_3.Id == G2BlWFJgDpC.ColumnTopLevelId.Value);
		}
		set
		{
			G2BlWFJgDpC.ColumnTopLevelId = value?.Id;
			NL0lf4hvXlG("DrawColumnTopLevel");
			NL0lf4hvXlG("DrawColumnTopLevelName");
			voVl0ReBTOK();
		}
	}

	public string DrawColumnTopLevelName
	{
		get
		{
			DraftLevel? drawColumnTopLevel = DrawColumnTopLevel;
			object obj;
			if (drawColumnTopLevel == null)
			{
				obj = null;
			}
			else
			{
				obj = drawColumnTopLevel.Name;
				if (obj != null)
				{
					goto IL_001c;
				}
			}
			obj = "(Tầng kế tiếp)";
			goto IL_001c;
			IL_001c:
			return (string)obj;
		}
	}

	public double DrawColumnBaseOffsetMm
	{
		get
		{
			return G2BlWFJgDpC.ColumnBaseOffsetMm;
		}
		set
		{
			G2BlWFJgDpC.ColumnBaseOffsetMm = value;
			NL0lf4hvXlG("DrawColumnBaseOffsetMm");
			voVl0ReBTOK();
		}
	}

	public double DrawColumnTopOffsetMm
	{
		get
		{
			return G2BlWFJgDpC.ColumnTopOffsetMm;
		}
		set
		{
			G2BlWFJgDpC.ColumnTopOffsetMm = value;
			NL0lf4hvXlG("DrawColumnTopOffsetMm");
			voVl0ReBTOK();
		}
	}

	public DraftLevel? InspectorColumnBaseLevel
	{
		get
		{
			return R0JluuwGr20;
		}
		set
		{
			if (R0JluuwGr20 != value)
			{
				R0JluuwGr20 = value;
				NL0lf4hvXlG("InspectorColumnBaseLevel");
				if (!MMol8Hyj4Kp)
				{
					JIgl2ZJvkdC();
				}
			}
		}
	}

	public DraftLevel? InspectorColumnTopLevel
	{
		get
		{
			return VI2lu1LlEIV;
		}
		set
		{
			if (VI2lu1LlEIV != value)
			{
				VI2lu1LlEIV = value;
				NL0lf4hvXlG("InspectorColumnTopLevel");
				if (!MMol8Hyj4Kp)
				{
					JIgl2ZJvkdC();
				}
			}
		}
	}

	public double InspectorColumnBaseOffsetMm
	{
		get
		{
			return dOJlu7RP7i6;
		}
		set
		{
			if (Math.Abs(dOJlu7RP7i6 - value) > 0.001)
			{
				dOJlu7RP7i6 = value;
				NL0lf4hvXlG("InspectorColumnBaseOffsetMm");
				if (!MMol8Hyj4Kp)
				{
					JIgl2ZJvkdC();
				}
			}
		}
	}

	public double InspectorColumnTopOffsetMm
	{
		get
		{
			return waSluOjAVMx;
		}
		set
		{
			if (Math.Abs(waSluOjAVMx - value) > 0.001)
			{
				waSluOjAVMx = value;
				NL0lf4hvXlG("InspectorColumnTopOffsetMm");
				if (!MMol8Hyj4Kp)
				{
					JIgl2ZJvkdC();
				}
			}
		}
	}

	public bool IsColumnSelected => SelectedElements().Any((StructuralElement e) => e is ColumnElement);

	public bool IsMultiLevelSelected => SelectedElements().Any((StructuralElement e) => e is ColumnElement || e is SlabOpeningElement);

	public string MultiLevelHeaderTitle
	{
		get
		{
			if (!(SelectedElements().FirstOrDefault() is SlabOpeningElement))
			{
				return "RÀNG BUỘC CỘT";
			}
			return "RÀNG BUỘC LỖ MỞ (SHAFT)";
		}
	}

	public string GridName
	{
		get
		{
			return WNpl8UQGFyJ;
		}
		set
		{
			WNpl8UQGFyJ = value;
			NL0lf4hvXlG("GridName");
			CommandManager.InvalidateRequerySuggested();
		}
	}

	public double GridPositionMm
	{
		get
		{
			return SNIl8Lkmxxy;
		}
		set
		{
			SNIl8Lkmxxy = value;
			NL0lf4hvXlG("GridPositionMm");
		}
	}

	public string LevelName
	{
		get
		{
			return NCll8C1iMqf;
		}
		set
		{
			NCll8C1iMqf = value;
			NL0lf4hvXlG("LevelName");
			CommandManager.InvalidateRequerySuggested();
		}
	}

	public double LevelElevationMm
	{
		get
		{
			return wwel8iCRobu;
		}
		set
		{
			wwel8iCRobu = value;
			NL0lf4hvXlG("LevelElevationMm");
		}
	}

	public string GridXSpans
	{
		get
		{
			return QWFl8eDcZQ9;
		}
		set
		{
			QWFl8eDcZQ9 = value;
			NL0lf4hvXlG("GridXSpans");
		}
	}

	public string GridYSpans
	{
		get
		{
			return zUTl8l9jCxv;
		}
		set
		{
			zUTl8l9jCxv = value;
			NL0lf4hvXlG("GridYSpans");
		}
	}

	public string LevelHeights
	{
		get
		{
			return NwFl8Mu5CLA;
		}
		set
		{
			NwFl8Mu5CLA = value;
			NL0lf4hvXlG("LevelHeights");
		}
	}

	public double BaseElevationMm
	{
		get
		{
			return XK9l89ft4dC;
		}
		set
		{
			XK9l89ft4dC = value;
			NL0lf4hvXlG("BaseElevationMm");
		}
	}

	public bool ReplaceExistingGrids
	{
		get
		{
			return UEel8xlx2Wr;
		}
		set
		{
			UEel8xlx2Wr = value;
			NL0lf4hvXlG("ReplaceExistingGrids");
		}
	}

	public bool ReplaceExistingLevels
	{
		get
		{
			return M26l8m3hWrQ;
		}
		set
		{
			M26l8m3hWrQ = value;
			NL0lf4hvXlG("ReplaceExistingLevels");
		}
	}

	public bool CanDeleteLevel
	{
		get
		{
			if (Levels.Count <= 1)
			{
				return false;
			}
			return !Session.Document.Elements.Any((StructuralElement structuralElement_0) => structuralElement_0.LevelId == ActiveLevelId);
		}
	}

	public bool HasLevelAbove => Levels.Any((DraftLevel draftLevel_3) => draftLevel_3.ElevationMm > SelectedLevel.ElevationMm);

	public bool HasLevelBelow => Levels.Any((DraftLevel draftLevel_3) => draftLevel_3.ElevationMm < SelectedLevel.ElevationMm);

	public TypicalFloorGroup? CurrentTypicalGroup => Session.Document.d1HlgeZSMfa(ActiveLevelId);

	public bool CanCreateTypicalGroup
	{
		get
		{
			if (CurrentTypicalGroup != null)
			{
				return false;
			}
			return Enumerable.Count(Levels, (DraftLevel draftLevel_3) => !(draftLevel_3.ElevationMm <= SelectedLevel.ElevationMm) && Session.Document.d1HlgeZSMfa(draftLevel_3.Id) == null) > 0;
		}
	}

	public bool CanDetachTypicalLevel
	{
		get
		{
			if (CurrentTypicalGroup == null)
			{
				return false;
			}
			return CurrentTypicalGroup.TemplateLevelId != ActiveLevelId;
		}
	}

	public string TypicalScopeSummary
	{
		get
		{
			TypicalFloorGroup LGMJ69pn8PN = CurrentTypicalGroup;
			if (LGMJ69pn8PN != null)
			{
				string name = Levels.First((DraftLevel item) => item.Id == LGMJ69pn8PN.TemplateLevelId).Name;
				return $"Nhóm {LGMJ69pn8PN.Name}: mẫu {name}, {LGMJ69pn8PN.MemberLevelIds.Count} tầng thành viên.";
			}
			int num = Enumerable.Count(Levels, (DraftLevel item) => !(item.ElevationMm <= SelectedLevel.ElevationMm) && Session.Document.d1HlgeZSMfa(item.Id) == null);
			if (num != 0)
			{
				return $"Tầng mẫu: {SelectedLevel.Name}; sẽ ảnh hưởng {num} tầng phía trên.";
			}
			return "Không có tầng phía trên khả dụng.";
		}
	}

	public int SlabProposalCount => X3plWgg5Igo.Count;

	public string SlabProposalSummary
	{
		get
		{
			if (SlabProposalCount != 0)
			{
				return $"Có {SlabProposalCount} ô sàn chờ chấp nhận.";
			}
			return "Chưa có đề xuất sàn.";
		}
	}

	public string PreflightSummary
	{
		get
		{
			CommitPreview? wfAlWKTaOBI = WfAlWKTaOBI;
			object obj;
			if (wfAlWKTaOBI == null)
			{
				obj = null;
			}
			else
			{
				obj = wfAlWKTaOBI.Summary;
				if (obj != null)
				{
					goto IL_001c;
				}
			}
			obj = "Chưa kiểm tra mô hình.";
			goto IL_001c;
			IL_001c:
			return (string)obj;
		}
	}

	public bool CanCommit => WfAlWKTaOBI?.CanCommit ?? false;

	public ObservableCollection<CommitPreviewItem> PreflightIssues
	{
		[CompilerGenerated]
		get
		{
			return vcbluqCbrFS;
		}
	}

	public bool HasPreflightIssues => PreflightIssues.Count > 0;

	public bool IsPreflightDrawerOpen
	{
		get
		{
			return diglug7b7cC;
		}
		set
		{
			diglug7b7cC = value;
			NL0lf4hvXlG("IsPreflightDrawerOpen");
		}
	}

	public bool EnableStructuralLevelOffset
	{
		get
		{
			return mS6lua3W4QQ;
		}
		set
		{
			mS6lua3W4QQ = value;
			NL0lf4hvXlG("EnableStructuralLevelOffset");
		}
	}

	public double StructuralLevelOffsetMm
	{
		get
		{
			return Ol8luKpHtEr;
		}
		set
		{
			Ol8luKpHtEr = value;
			NL0lf4hvXlG("StructuralLevelOffsetMm");
		}
	}

	public int PreflightErrorCount => Enumerable.Count(PreflightIssues, (CommitPreviewItem i) => i.IsError);

	public int PreflightWarningCount => Enumerable.Count(PreflightIssues, (CommitPreviewItem i) => i.IsWarning);

	public int ImportProposalCount => HnjlW492ON5?.Lines.Count ?? 0;

	public bool HasImportProposals => ImportProposalCount > 0;

	public string ImportProposalSummary
	{
		get
		{
			if (ImportProposalCount != 0)
			{
				return $"Có {ImportProposalCount} đường proposal; chưa ghi vào draft.";
			}
			return "Chưa đọc CAD/Revit Link.";
		}
	}

	public bool IsDirty => Session.IsDirty;

	public bool IsSelectionTool => G2BlWFJgDpC.ActiveTool == CanvasToolKind.Select;

	public DraftPoint? CommandStartWorld => G2BlWFJgDpC.CommandStart;

	public CanvasPrimitive? PreviewPrimitive
	{
		get
		{
			return PP0lWYyYqXC;
		}
		private set
		{
			PP0lWYyYqXC = value;
			NL0lf4hvXlG("PreviewPrimitive");
		}
	}

	public CanvasScene Scene
	{
		get
		{
			return ceflWArVtKV;
		}
		private set
		{
			ceflWArVtKV = value;
			NL0lf4hvXlG("Scene");
		}
	}

	public string ActiveTool
	{
		get
		{
			return kVxlWoCFSDc;
		}
		private set
		{
			if (!(kVxlWoCFSDc == value))
			{
				kVxlWoCFSDc = value;
				G2BlWFJgDpC.KAMlYn7mChQ(IKWlfk3jgDr(value));
				PreviewPrimitive = null;
				StatusText = G2BlWFJgDpC.Status;
				NL0lf4hvXlG("ActiveTool");
				NL0lf4hvXlG("CommandStartWorld");
				NL0lf4hvXlG("IsSelectionTool");
				NL0lf4hvXlG("IsBeamOrWallTool");
				NL0lf4hvXlG("IsColumnTool");
				NL0lf4hvXlG("IsFoundationTool");
				NL0lf4hvXlG("IsSlabTool");
				NL0lf4hvXlG("IsTrimExtendTool");
				NL0lf4hvXlG("IsExtendTool");
				NL0lf4hvXlG("IsMeasureTool");
				NL0lf4hvXlG("ManualMeasureSegments");
				NL0lf4hvXlG("AlignmentDisplayName");
				NL0lf4hvXlG("ActiveCategory");
				NL0lf4hvXlG("AvailableActiveSections");
				NL0lf4hvXlG("SelectedActiveSection");
				NL0lf4hvXlG("ActiveSectionSummary");
				NL0lf4hvXlG("ActiveSectionDimensions");
				NL0lf4hvXlG("HasActiveSections");
				voVl0ReBTOK();
			}
		}
	}

	public string StatusText
	{
		get
		{
			return x84lWk1exBx;
		}
		private set
		{
			if (x84lWk1exBx != value)
			{
				x84lWk1exBx = value;
				NL0lf4hvXlG("StatusText");
			}
		}
	}

	public ICommand UndoCommand
	{
		[CompilerGenerated]
		get
		{
			return tQqluEJfQwZ;
		}
	}

	public ICommand RedoCommand
	{
		[CompilerGenerated]
		get
		{
			return hIllu4FWMkL;
		}
	}

	public ICommand SetToolCommand
	{
		[CompilerGenerated]
		get
		{
			return INvluo4nGFU;
		}
	}

	public ICommand ClearSelectionCommand
	{
		[CompilerGenerated]
		get
		{
			return FYxluktvSBh;
		}
	}

	public ICommand DeleteSelectionCommand
	{
		[CompilerGenerated]
		get
		{
			return RKAluADpoT4;
		}
	}

	public ICommand DuplicateSelectionCommand
	{
		[CompilerGenerated]
		get
		{
			return wEEluFgs2rl;
		}
	}

	public ICommand CopySelectionCommand
	{
		[CompilerGenerated]
		get
		{
			return wdmluYf9ZdL;
		}
	}

	public ICommand PasteSelectionCommand
	{
		[CompilerGenerated]
		get
		{
			return aaVludNncBM;
		}
	}

	public ICommand CreateSimilarCommand
	{
		[CompilerGenerated]
		get
		{
			return G4Qluprawqt;
		}
	}

	public ICommand ApplyInspectorCommand
	{
		[CompilerGenerated]
		get
		{
			return ABOlutP3mF7;
		}
	}

	public ICommand ApplyGridCommand
	{
		[CompilerGenerated]
		get
		{
			return KFOluzot8A9;
		}
	}

	public ICommand AlignToGridCommand
	{
		[CompilerGenerated]
		get
		{
			return kLFl1VwbeLk;
		}
	}

	public ICommand AddLevelCommand
	{
		[CompilerGenerated]
		get
		{
			return ccwl1nWcRer;
		}
	}

	public ICommand UpdateLevelCommand
	{
		[CompilerGenerated]
		get
		{
			return p0Ul1svZQSv;
		}
	}

	public ICommand DeleteLevelCommand
	{
		[CompilerGenerated]
		get
		{
			return iKSl1Hu0fAS;
		}
	}

	public ICommand MoveLevelUpCommand
	{
		[CompilerGenerated]
		get
		{
			return TY5l1UILD7G;
		}
	}

	public ICommand MoveLevelDownCommand
	{
		[CompilerGenerated]
		get
		{
			return bcvl1LJUoPX;
		}
	}

	public ICommand ToggleLevelManagerDrawerCommand
	{
		[CompilerGenerated]
		get
		{
			return mnhl1CHKVQF;
		}
	}

	public ICommand AddCustomLevelAboveCommand
	{
		[CompilerGenerated]
		get
		{
			return rs1l1ipVLVE;
		}
	}

	public ICommand AddCustomLevelBelowCommand
	{
		[CompilerGenerated]
		get
		{
			return lIol1eSxpmW;
		}
	}

	public ICommand InsertLevelAboveItemCommand
	{
		[CompilerGenerated]
		get
		{
			return n0Il1leBHPc;
		}
	}

	public ICommand CopySelectionToNextLevelCommand
	{
		[CompilerGenerated]
		get
		{
			return F9jl1M0wax9;
		}
	}

	public ICommand CopySelectionToAllLevelsCommand
	{
		[CompilerGenerated]
		get
		{
			return V6kl19BPfO0;
		}
	}

	public ICommand CreateTypicalGroupCommand
	{
		[CompilerGenerated]
		get
		{
			return wivl1xAJUAL;
		}
	}

	public ICommand SynchronizeTypicalGroupCommand
	{
		[CompilerGenerated]
		get
		{
			return Qbql1m9BFPB;
		}
	}

	public ICommand DetachTypicalLevelCommand
	{
		[CompilerGenerated]
		get
		{
			return zfyl1jQCGgU;
		}
	}

	public ICommand AutoColumnsCommand
	{
		[CompilerGenerated]
		get
		{
			return asNl1N6yYTW;
		}
	}

	public ICommand AutoBeamsCommand
	{
		[CompilerGenerated]
		get
		{
			return bBEl1cvWGaY;
		}
	}

	public ICommand DetectSlabsCommand
	{
		[CompilerGenerated]
		get
		{
			return C5Ml1TyHtQt;
		}
	}

	public ICommand AcceptSlabsCommand
	{
		[CompilerGenerated]
		get
		{
			return RkQl13Ngl7g;
		}
	}

	public ICommand AutoFoundationsCommand
	{
		[CompilerGenerated]
		get
		{
			return RKsl1ZnS3tI;
		}
	}

	public ICommand AlignBoundaryCommand
	{
		[CompilerGenerated]
		get
		{
			return Fq9l1PChO7p;
		}
	}

	public ICommand PreflightCommand
	{
		[CompilerGenerated]
		get
		{
			return nZml1RUEMnc;
		}
	}

	public ICommand CommitToRevitCommand
	{
		[CompilerGenerated]
		get
		{
			return qIol1JAJ9tW;
		}
	}

	public ICommand TogglePreflightDrawerCommand
	{
		[CompilerGenerated]
		get
		{
			return YZMl1DJm3EE;
		}
	}

	public ICommand NavigateToIssueElementCommand
	{
		[CompilerGenerated]
		get
		{
			return cYjl1b7yRBH;
		}
	}

	public ICommand AutoFixMissingSectionsCommand
	{
		[CompilerGenerated]
		get
		{
			return hlRl1v7Gcy0;
		}
	}

	public ICommand ReadLinksCommand
	{
		[CompilerGenerated]
		get
		{
			return zgQl1By4NdQ;
		}
	}

	public ICommand AcceptLinkGridsCommand
	{
		[CompilerGenerated]
		get
		{
			return ya9l1Grr865;
		}
	}

	public ICommand RejectLinkProposalsCommand
	{
		[CompilerGenerated]
		get
		{
			return o24l1hN2EeY;
		}
	}

	public ICommand GenerateGridLayoutCommand
	{
		[CompilerGenerated]
		get
		{
			return uN6l1w4UuGN;
		}
	}

	public ICommand GenerateLevelLayoutCommand
	{
		[CompilerGenerated]
		get
		{
			return LVxl1Qfcyw9;
		}
	}

	public ICommand ApplyGridPresetCommand
	{
		[CompilerGenerated]
		get
		{
			return kh9l16hYihx;
		}
	}

	public ICommand ApplyLevelPresetCommand
	{
		[CompilerGenerated]
		get
		{
			return oNCl1rBERuT;
		}
	}

	public ICommand AddXGridCommand
	{
		[CompilerGenerated]
		get
		{
			return d6Sl1XECser;
		}
	}

	public ICommand AddYGridCommand
	{
		[CompilerGenerated]
		get
		{
			return cOOl10v38vD;
		}
	}

	public ICommand DeleteGridItemCommand
	{
		[CompilerGenerated]
		get
		{
			return p7xl126SHoI;
		}
	}

	public ICommand ApplyGridTableCommand
	{
		[CompilerGenerated]
		get
		{
			return ApBl1ftujbV;
		}
	}

	public ICommand SetViewModeCommand
	{
		[CompilerGenerated]
		get
		{
			return foFl1I3XWDm;
		}
	}

	public ICommand ToggleBeamDrawModeCommand
	{
		[CompilerGenerated]
		get
		{
			return wUpl1ygqqAw;
		}
	}

	public ICommand SetBeamDrawModeCommand
	{
		[CompilerGenerated]
		get
		{
			return gvKl1SmTwWc;
		}
	}

	public ICommand SetBeamAlignmentCommand
	{
		[CompilerGenerated]
		get
		{
			return v8Bl1W3ZX2s;
		}
	}

	public ICommand NextLevelCommand
	{
		[CompilerGenerated]
		get
		{
			return MSYl18qLa1w;
		}
	}

	public ICommand PreviousLevelCommand
	{
		[CompilerGenerated]
		get
		{
			return R21l155k3mF;
		}
	}

	public ICommand ActivateMoveToolCommand
	{
		[CompilerGenerated]
		get
		{
			return k7Hl1u4BewA;
		}
	}

	public ICommand ActivateCopyToolCommand
	{
		[CompilerGenerated]
		get
		{
			return DSPl11ts3vg;
		}
	}

	public ICommand ActivateAlignToolCommand
	{
		[CompilerGenerated]
		get
		{
			return UaXl17aNbrd;
		}
	}

	public ICommand ActivateOffsetToolCommand
	{
		[CompilerGenerated]
		get
		{
			return sLql1OnaCrD;
		}
	}

	public ICommand ActivateTrimExtendToolCommand
	{
		[CompilerGenerated]
		get
		{
			return KrVl1qobFKq;
		}
	}

	public bool IsTrimExtendTool => G2BlWFJgDpC.ActiveTool == CanvasToolKind.TrimExtend;

	public ICommand ActivateExtendToolCommand
	{
		[CompilerGenerated]
		get
		{
			return MTkl1gU2FKa;
		}
	}

	public bool IsExtendTool => G2BlWFJgDpC.ActiveTool == CanvasToolKind.Extend;

	public ICommand ActivateMeasureToolCommand
	{
		[CompilerGenerated]
		get
		{
			return g3Sl1afF9DG;
		}
	}

	public bool IsMeasureTool => G2BlWFJgDpC.ActiveTool == CanvasToolKind.Measure;

	public IReadOnlyList<DraftSegment> ManualMeasureSegments => G2BlWFJgDpC.ManualMeasureSegments;

	public ICommand ToggleDimMeasureModeCommand
	{
		[CompilerGenerated]
		get
		{
			return NQjl1KTeIIZ;
		}
	}

	public ICommand SaveDraftCommand
	{
		[CompilerGenerated]
		get
		{
			return bnrl1Eppmm0;
		}
	}

	public ICommand SaveDraftAsCommand
	{
		[CompilerGenerated]
		get
		{
			return rYll14MFjOr;
		}
	}

	public ICommand OpenDraftCommand
	{
		[CompilerGenerated]
		get
		{
			return F3Gl1o6FU2K;
		}
	}

	public ICommand NewDraftCommand
	{
		[CompilerGenerated]
		get
		{
			return u4Nl1kSM2qF;
		}
	}

	public string NewCustomLevelName
	{
		get
		{
			return PHWl1FMTU6D;
		}
		set
		{
			PHWl1FMTU6D = value;
			NL0lf4hvXlG("NewCustomLevelName");
		}
	}

	public double NewCustomLevelHeightMm
	{
		get
		{
			return EOkl1YtAP4j;
		}
		set
		{
			EOkl1YtAP4j = value;
			NL0lf4hvXlG("NewCustomLevelHeightMm");
		}
	}

	public bool IsLevelManagerDrawerOpen
	{
		get
		{
			return eukl1dRHDG5;
		}
		set
		{
			eukl1dRHDG5 = value;
			NL0lf4hvXlG("IsLevelManagerDrawerOpen");
		}
	}

	public ObservableCollection<string> CommonLevelPresets
	{
		[CompilerGenerated]
		get
		{
			return SNQl1pNUE7i;
		}
	}

	public string LevelSummaryText
	{
		get
		{
			if (LevelItems.Count != 0)
			{
				double elevationMm = LevelItems.Last().ElevationMm;
				double num = ((LevelItems.Count <= 1) ? 0.0 : (elevationMm - LevelItems.First().ElevationMm));
				string value = ((elevationMm < 0.0) ? "" : "+") + (elevationMm / 1000.0).ToString("F2", CultureInfo.InvariantCulture) + "m";
				string value2 = (num / 1000.0).ToString("F2", CultureInfo.InvariantCulture) + "m";
				return $"Tổng: {LevelItems.Count} tầng  ·  Tổng cao: {value2}  ·  Đỉnh: {value}";
			}
			return "Chưa có tầng nào";
		}
	}

	public ObservableCollection<LinkTypeSummaryItem> LinkColumnTypes
	{
		[CompilerGenerated]
		get
		{
			return rUul1zC7WrU;
		}
	}

	public ObservableCollection<LinkTypeSummaryItem> LinkFramingTypes
	{
		[CompilerGenerated]
		get
		{
			return g28l7VObeLn;
		}
	}

	public ObservableCollection<LinkTypeSummaryItem> LinkFloorTypes
	{
		[CompilerGenerated]
		get
		{
			return UnWl7nM44V0;
		}
	}

	public bool HasLinkColumnTypes => LinkColumnTypes.Count > 0;

	public bool HasLinkFramingTypes => LinkFramingTypes.Count > 0;

	public bool HasLinkFloorTypes => LinkFloorTypes.Count > 0;

	public bool HasAnyLinkStructuralTypes
	{
		get
		{
			if (HasLinkColumnTypes || HasLinkFramingTypes)
			{
				return true;
			}
			return HasLinkFloorTypes;
		}
	}

	public DraftLevel? TargetLevelForPush
	{
		get
		{
			return kH0l7steTAW ?? SelectedLevel ?? Levels.FirstOrDefault();
		}
		set
		{
			if (kH0l7steTAW != value)
			{
				kH0l7steTAW = value;
				NL0lf4hvXlG("TargetLevelForPush");
			}
		}
	}

	public DraftPoint? PushBasePoint
	{
		get
		{
			return BGql7HqBvo0;
		}
		set
		{
			if (BGql7HqBvo0 != value)
			{
				BGql7HqBvo0 = value;
				NL0lf4hvXlG("PushBasePoint");
				NL0lf4hvXlG("PushBasePointSummary");
				NL0lf4hvXlG("HasPushBasePoint");
			}
		}
	}

	public bool HasPushBasePoint => BGql7HqBvo0.HasValue;

	public string PushBasePointSummary
	{
		get
		{
			if (!BGql7HqBvo0.HasValue)
			{
				return "Chưa chọn mốc nguồn";
			}
			return $"Mốc nguồn: ({BGql7HqBvo0.Value.X:F0}, {BGql7HqBvo0.Value.Y:F0})";
		}
	}

	public DraftPoint? PushTargetPoint
	{
		get
		{
			return hZ0l7UOttVo;
		}
		set
		{
			if (hZ0l7UOttVo != value)
			{
				hZ0l7UOttVo = value;
				NL0lf4hvXlG("PushTargetPoint");
				NL0lf4hvXlG("PushTargetPointSummary");
			}
		}
	}

	public string PushTargetPointSummary
	{
		get
		{
			if (!hZ0l7UOttVo.HasValue)
			{
				return "Mốc đích: (0, 0) [Gốc dự án]";
			}
			return $"Mốc đích: ({hZ0l7UOttVo.Value.X:F0}, {hZ0l7UOttVo.Value.Y:F0})";
		}
	}

	public double SelectedColumnOffsetX
	{
		get
		{
			return WJHl7lnbcn2;
		}
		set
		{
			if (Math.Abs(WJHl7lnbcn2 - value) > 0.01)
			{
				WJHl7lnbcn2 = value;
				NL0lf4hvXlG("SelectedColumnOffsetX");
				GVQlfunUMnR();
			}
		}
	}

	public double SelectedColumnOffsetY
	{
		get
		{
			return qtxl7MaCW21;
		}
		set
		{
			if (Math.Abs(qtxl7MaCW21 - value) > 0.01)
			{
				qtxl7MaCW21 = value;
				NL0lf4hvXlG("SelectedColumnOffsetY");
				GVQlfunUMnR();
			}
		}
	}

	public double SelectedColumnRotation
	{
		get
		{
			return cswl79wDvS1;
		}
		set
		{
			if (Math.Abs(cswl79wDvS1 - value) > 0.01)
			{
				cswl79wDvS1 = value;
				NL0lf4hvXlG("SelectedColumnRotation");
				GVQlfunUMnR();
			}
		}
	}

	public bool SelectedColumnMirrorX
	{
		get
		{
			return i9Tl7xyOsAq;
		}
		set
		{
			if (i9Tl7xyOsAq != value)
			{
				i9Tl7xyOsAq = value;
				NL0lf4hvXlG("SelectedColumnMirrorX");
				bpdlf1Z66S8();
			}
		}
	}

	public bool SelectedColumnMirrorY
	{
		get
		{
			return bAyl7mrJaVm;
		}
		set
		{
			if (bAyl7mrJaVm != value)
			{
				bAyl7mrJaVm = value;
				NL0lf4hvXlG("SelectedColumnMirrorY");
				FG8lf7LPM3t();
			}
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	private void OQglXotFU0B(object? sender, PropertyChangedEventArgs e)
	{
		NL0lf4hvXlG("VisibilityOptions");
		wMIlXkTFafo();
		if (e?.PropertyName == "ShowColumnsBelow")
		{
			JmolfhMMIkd(StatusText);
		}
	}

	private void wMIlXkTFafo()
	{
		DraftSession session = Session;
		if (session == null || !(session.Selection?.SelectedIds.Count > 0) || Scene?.Primitives == null)
		{
			return;
		}
		List<DraftEntityId> list = new List<DraftEntityId>();
		foreach (DraftEntityId pdGJ6nKUf8B in Session.Selection.SelectedIds)
		{
			CanvasPrimitive fRVXxBlohO0Cdyh8Xaw9 = Scene.Primitives.FirstOrDefault((CanvasPrimitive p) => p.Id == pdGJ6nKUf8B);
			if (fRVXxBlohO0Cdyh8Xaw9 != null && !Visibility.IsVisible(fRVXxBlohO0Cdyh8Xaw9.Kind))
			{
				list.Add(pdGJ6nKUf8B);
			}
		}
		if (list.Count <= 0)
		{
			return;
		}
		foreach (DraftEntityId item in list)
		{
			Session.Selection.GINldBMkb2Z(item);
		}
		zdolfrCTyVQ();
	}

	private void YXSlXAXIDGb()
	{
		List<string> list = (from g in Session.Document.Grids
			orderby g.Axis, g.PositionMm
			select ((g.Axis != GridAxis.X) ? "Trục " : "Trục ") + g.Name).ToList();
		if (list.Count != AN8l5pYI8Ns.Count || !list.SequenceEqual(AN8l5pYI8Ns))
		{
			AN8l5pYI8Ns = list;
			NL0lf4hvXlG("ElevationGridNames");
			if (!AN8l5pYI8Ns.Contains(raSl5tWTlvB))
			{
				raSl5tWTlvB = ((AN8l5pYI8Ns.Count <= 0) ? string.Empty : AN8l5pYI8Ns[0]);
				NL0lf4hvXlG("SelectedElevationGridName");
				NL0lf4hvXlG("ViewModeTitle");
			}
		}
	}

	public TownhouseWorkspaceViewModel(DraftSession? draftSession_1 = null)
	{
		Session = draftSession_1 ?? new DraftSession(RpRlfAMteTW());
		t7dl8PLonHp.PropertyChanged += OQglXotFU0B;
		CadUnderlayOptions.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
		{
			JmolfhMMIkd("Cập nhật hiển thị nền CAD.");
		};
		ActiveLevelId = Session.Document.Levels.OrderBy((DraftLevel level) => level.ElevationMm).First().Id;
		G2BlWFJgDpC = new CanvasDrawingController(Session, ActiveLevelId);
		ceflWArVtKV = eWZlfGw67Dn();
		YXSlXAXIDGb();
		tQqluEJfQwZ = new RelayCommand((object object_1) =>
		{
			Undo();
		}, (object object_1) => Session.History.CanUndo);
		hIllu4FWMkL = new RelayCommand((object object_1) =>
		{
			Redo();
		}, (object object_1) => Session.History.CanRedo);
		bnrl1Eppmm0 = new RelayCommand((object object_1) =>
		{
			iu9l0CMBwtK();
		});
		rYll14MFjOr = new RelayCommand((object object_1) =>
		{
			iu9l0CMBwtK(bool_21: true);
		});
		F3Gl1o6FU2K = new RelayCommand((object object_1) =>
		{
			KAnl0i1WIFE();
		});
		u4Nl1kSM2qF = new RelayCommand((object object_1) =>
		{
			piIl0ewYF3C();
		});
		INvluo4nGFU = new RelayCommand((object object_1) =>
		{
			ActiveTool = (object_1 as string) ?? "Chọn";
		});
		FYxluktvSBh = new RelayCommand((object object_1) =>
		{
			FnZl2emQYm9();
		}, (object object_1) => Session.Selection.SelectedIds.Count > 0);
		RKAluADpoT4 = new RelayCommand((object object_1) =>
		{
			yZgl2lILiQD();
		}, (object object_1) => Session.Selection.SelectedIds.Count > 0);
		wEEluFgs2rl = new RelayCommand((object object_1) =>
		{
			Sljl2Mfy8iM();
		}, (object object_1) => HasSelectedStructuralElements);
		wdmluYf9ZdL = new RelayCommand((object object_1) =>
		{
			LqSl29Lug4U();
		}, (object object_1) => HasSelectedStructuralElements);
		aaVludNncBM = new RelayCommand((object object_1) =>
		{
			k4Rl2xZboUS();
		}, (object object_1) => XlglWdnHb73.Count > 0);
		G4Qluprawqt = new RelayCommand((object object_1) =>
		{
			J6Nl2mZpqNt();
		}, (object object_1) => HasSelectedStructuralElements);
		ABOlutP3mF7 = new RelayCommand((object object_1) =>
		{
			R27l2PGQibk();
		}, (object object_1) => CanEditStructural);
		KFOluzot8A9 = new RelayCommand((object object_1) =>
		{
			tbxl2RmaIr8();
		}, (object object_1) => CanEditGrid && !string.IsNullOrWhiteSpace(GridName));
		kLFl1VwbeLk = new RelayCommand(RHbl2JMM80A, (object object_1) => CanAlignToGrid);
		ccwl1nWcRer = new RelayCommand((object object_1) =>
		{
			eK6l0v0LK10();
		});
		p0Ul1svZQSv = new RelayCommand((object object_1) =>
		{
			OJ2l0BVdtNb();
		}, (object object_1) => !string.IsNullOrWhiteSpace(LevelName));
		iKSl1Hu0fAS = new RelayCommand((object object_1) =>
		{
			NNbl0G8HyLF();
		}, (object object_1) => CanDeleteLevel);
		TY5l1UILD7G = new RelayCommand((object object_1) =>
		{
			DNCl0haayd3(1);
		}, (object object_1) => HasLevelAbove);
		bcvl1LJUoPX = new RelayCommand((object object_1) =>
		{
			DNCl0haayd3(-1);
		}, (object object_1) => HasLevelBelow);
		F9jl1M0wax9 = new RelayCommand((object object_1) =>
		{
			P4Hl0wEuncj();
		}, (object object_1) => HasLevelAbove);
		V6kl19BPfO0 = new RelayCommand((object object_1) =>
		{
			FH7l0Q66Icr();
		}, (object object_1) => Levels.Count > 1);
		wivl1xAJUAL = new RelayCommand((object object_1) =>
		{
			IJJl06NvnfX();
		}, (object object_1) => CanCreateTypicalGroup);
		Qbql1m9BFPB = new RelayCommand((object object_1) =>
		{
			U5dl0rq6Tay();
		}, (object object_1) => CurrentTypicalGroup != null);
		zfyl1jQCGgU = new RelayCommand((object object_1) =>
		{
			KK1l0X808xB();
		}, (object object_1) => CanDetachTypicalLevel);
		asNl1N6yYTW = new RelayCommand((object object_1) =>
		{
			x9gl00Aixr7(Vsol02cguMO);
		});
		bBEl1cvWGaY = new RelayCommand((object object_1) =>
		{
			x9gl00Aixr7(M6Jl0frKdqa);
		});
		C5Ml1TyHtQt = new RelayCommand((object object_1) =>
		{
			TsUl0IcjB6i();
		});
		RkQl13Ngl7g = new RelayCommand((object object_1) =>
		{
			x9gl00Aixr7(O1Kl0SnF2pd);
		}, (object object_1) => SlabProposalCount > 0);
		RKsl1ZnS3tI = new RelayCommand((object object_1) =>
		{
			x9gl00Aixr7(PeBl0WtwGKp);
		});
		Fq9l1PChO7p = new RelayCommand((object object_1) =>
		{
			x9gl00Aixr7(eMGl08Zei1f);
		}, (object object_1) => HasSelectedStructuralElements && Session.Document.SiteBoundary != null);
		nZml1RUEMnc = new RelayCommand((object object_1) =>
		{
			VU8l07AN7mH(TownhouseRevitRequestKind.Preflight);
		});
		qIol1JAJ9tW = new RelayCommand((object object_1) =>
		{
			VU8l07AN7mH(TownhouseRevitRequestKind.Commit);
		}, (object object_1) => CanCommit && YNGlWEkHQAB != null);
		zgQl1By4NdQ = new RelayCommand((object object_1) =>
		{
			VU8l07AN7mH(TownhouseRevitRequestKind.ImportLinks);
		}, (object object_1) => YNGlWEkHQAB != null);
		dpWl8FES6mG = new RelayCommand((object object_1) =>
		{
			VU8l07AN7mH(TownhouseRevitRequestKind.RefreshLinks);
		}, (object object_1) => YNGlWEkHQAB != null);
		Vuwl8Yl1OUd = new RelayCommand((object object_1) =>
		{
			VU8l07AN7mH(TownhouseRevitRequestKind.ExtractLinkData);
		}, (object object_1) => HasSelectedLink && YNGlWEkHQAB != null);
		KIbl8dLJxi9 = new RelayCommand((object object_1) =>
		{
			VU8l07AN7mH(TownhouseRevitRequestKind.ExtractGridsOnly);
		}, (object object_1) => HasSelectedLink && YNGlWEkHQAB != null);
		qdjl8pSrq96 = new RelayCommand((object object_1) =>
		{
			VU8l07AN7mH(TownhouseRevitRequestKind.ExtractLevelsOnly);
		}, (object object_1) => HasSelectedLink && YNGlWEkHQAB != null);
		BNwl8t4oCQG = new RelayCommand((object object_1) =>
		{
			PCfl2rEyn5w();
		}, (object object_1) => HasLinkData);
		pFXl8z0rkav = new RelayCommand((object object_1) =>
		{
			UnderlayOptions.ShowUnderlay = !UnderlayOptions.ShowUnderlay;
		});
		tvHl5V1FwEg = new RelayCommand((object object_1) =>
		{
			VU8l07AN7mH(TownhouseRevitRequestKind.ExtractUnderlayOnly);
		}, (object object_1) => HasSelectedLink && YNGlWEkHQAB != null);
		WANl5nf32iH = new RelayCommand((object object_1) =>
		{
			DHYl2XFmS5r();
		}, (object object_1) => HasLinkData);
		M0Fl5ssrejW = new RelayCommand((object object_1) =>
		{
			zQal2I15eaJ();
		}, (object object_1) => HasLinkData);
		XCal5HRCkhM = new RelayCommand((object object_1) =>
		{
			lhrl204ELFL();
		}, (object object_1) => HasLinkData);
		NM5l5U0khVs = new RelayCommand((object object_1) =>
		{
			DArl0yfmj0s();
		});
		OhUl5LwgOXs = new RelayCommand((object object_1) =>
		{
			NRCl227qG9q();
		}, (object object_1) => HasLinkData);
		o9hl5CwFK4x = new RelayCommand((object object_1) =>
		{
			Ohtl2fCASGA();
		}, (object object_1) => HasLinkData);
		t76l5igix1i = new RelayCommand((object object_1) =>
		{
			FAul2wJY25G("Column", bool_21: true);
		});
		ditl5efF8Nr = new RelayCommand((object object_1) =>
		{
			FAul2wJY25G("Column", bool_21: false);
		});
		PRil5lPXl76 = new RelayCommand((object object_1) =>
		{
			FAul2wJY25G("Framing", bool_21: true);
		});
		nfNl5MZeVH2 = new RelayCommand((object object_1) =>
		{
			FAul2wJY25G("Framing", bool_21: false);
		});
		Dirl59FKX53 = new RelayCommand((object object_1) =>
		{
			FAul2wJY25G("Floor", bool_21: true);
		});
		KB9l5xOpNuU = new RelayCommand((object object_1) =>
		{
			FAul2wJY25G("Floor", bool_21: false);
		});
		YZMl1DJm3EE = new RelayCommand((object object_1) =>
		{
			IsPreflightDrawerOpen = !IsPreflightDrawerOpen;
		});
		cYjl1b7yRBH = new RelayCommand((object object_1) =>
		{
			VnDl0uKxGMg(object_1 as CommitPreviewItem);
		});
		hlRl1v7Gcy0 = new RelayCommand((object object_1) =>
		{
			CMQl01Z9rNM();
		});
		QIZl5mdhWG8 = new RelayCommand((object object_1) =>
		{
			Visibility.LabelFontSize++;
			JmolfhMMIkd("Đã tăng cỡ chữ nhãn.");
		});
		y2Bl5j5Rdv6 = new RelayCommand((object object_1) =>
		{
			Visibility.LabelFontSize--;
			JmolfhMMIkd("Đã giảm cỡ chữ nhãn.");
		});
		CiVl5NROYXC = new RelayCommand((object object_1) =>
		{
			VU8l07AN7mH(TownhouseRevitRequestKind.RefreshCadLinks);
		}, (object object_1) => YNGlWEkHQAB != null);
		LvJl5cNIorE = new RelayCommand((object object_1) =>
		{
			fF7l2Bk5hIC();
		}, (object object_1) => HasSelectedRevitCadLink && YNGlWEkHQAB != null);
		YI3l5TgyQVb = new RelayCommand((object object_1) =>
		{
			cu2lfHiSOrh();
		}, (object object_1) => HasCadUnderlay);
		Iynl532fyKH = new RelayCommand((object object_1) =>
		{
			R68lfUu1Ghj();
		}, (object object_1) => HasCadUnderlay);
		xcal5ZghlZ7 = new RelayCommand((object object_1) =>
		{
			zHDlfLimmgU();
		}, (object object_1) => HasCadUnderlay);
		cwFl5PEExIW = new RelayCommand((object object_1) =>
		{
			qDJlfCfbbaG();
		}, (object object_1) => HasCadUnderlay);
		DHCl5RZEhT9 = new RelayCommand((object object_1) =>
		{
			CfOlfiISJL4();
		}, (object object_1) => HasCadUnderlay);
		yQCl5JxqfdK = new RelayCommand((object object_1) =>
		{
			f4FlfeB80lW(1.0);
		}, (object object_1) => HasCadUnderlay);
		qXVl5D4An7U = new RelayCommand((object object_1) =>
		{
			f4FlfeB80lW(1000.0);
		}, (object object_1) => HasCadUnderlay);
		yFOl5b02Xlp = new RelayCommand((object object_1) =>
		{
			f4FlfeB80lW(10.0);
		}, (object object_1) => HasCadUnderlay);
		VZjl5vZVyYN = new RelayCommand((object object_1) =>
		{
			NDOlfl79Hlr();
		}, (object object_1) => HasCadUnderlay);
		RtVl5BfBaFe = new RelayCommand((object object_1) =>
		{
			F8ZlfMDEm4c();
		}, (object object_1) => HasCadUnderlay);
		B7Ol5GBdy3p = new RelayCommand((object object_1) =>
		{
			zZulf9D2P30();
		}, (object object_1) => HasCadUnderlay);
		YN1l5hpShLq = new RelayCommand((object object_1) =>
		{
			JmHlfxwkTAo();
		}, (object object_1) => HasCadUnderlay);
		gMll5wSjVHC = new RelayCommand((object object_1) =>
		{
			ui1lfmYUBN1();
		}, (object object_1) => HasCadUnderlay);
		oa5l5QBWBOF = new RelayCommand((object object_1) =>
		{
			XJslfNxGHLg((object_1 as string) ?? SelectedCadLayer?.Name);
		}, (object object_1) => HasCadUnderlay);
		PEQl56n7ovE = new RelayCommand((object object_1) =>
		{
			LV9lfcLX8fs((object_1 as string) ?? SelectedCadLayer?.Name);
		}, (object object_1) => HasCadUnderlay);
		zQul5rEBDZu = new RelayCommand((object object_1) =>
		{
			RgQlfTLRNr8((object_1 as string) ?? SelectedCadLayer?.Name);
		}, (object object_1) => HasCadUnderlay);
		Kn4l5AdGSUR = new RelayCommand((object object_1) =>
		{
			HbRlf39IPR7();
		});
		xTZl5X2FVZH = new RelayCommand((object object_1) =>
		{
			w0Al0YHh79D();
		});
		rMJl50dHaoN = new RelayCommand((object object_1) =>
		{
			YyglfZW8SDc((object_1 as string) ?? SelectedCadLayer?.Name);
		}, (object object_1) => HasCadUnderlay);
		lRgl52eNULY = new RelayCommand((object object_1) =>
		{
			GARlfPDB9dw();
		}, (object object_1) => HasSelectedCadEntity);
		oN2l5fVWLLr = new RelayCommand((object object_1) =>
		{
			NO1lfjrksXS(object_1 as TownhouseFastModelCadLayerItem);
		});
		kOEl5IKdCy4 = new RelayCommand((object object_1) =>
		{
			ViewMode = CanvasViewMode.CadMaster;
		}, (object object_1) => HasCadUnderlay);
		V1ul5yPJGSV = new RelayCommand((object object_1) =>
		{
			ViewMode = CanvasViewMode.Plan2D;
		});
		E7Ql5SsuCim = new RelayCommand((object object_1) =>
		{
			x14lfRLEQsk();
		}, (object object_1) => HasCadUnderlay);
		Nxll5WV8JKY = new RelayCommand((object object_1) =>
		{
			nLylfJ8SDuy();
		});
		JDpl58TI6gi = new RelayCommand((object object_1) =>
		{
			FUrlfDugJ6n();
		});
		Rtkl55sRuAD = new RelayCommand((object object_1) =>
		{
			syylfbohxuU();
		}, (object object_1) => HasSelection);
		wJKl5uqBh87 = new RelayCommand((object object_1) =>
		{
			syylfbohxuU();
		}, (object object_1) => HasSelection);
		OUDl87Jo0p7 = new RelayCommand((object object_1) =>
		{
			CadUnderlayOptions.LayerFilterText = string.Empty;
		});
		CadUnderlayOptions.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
		{
			if (e.PropertyName == "LayerFilterText")
			{
				NL0lf4hvXlG("FilteredCadLayers");
				NL0lf4hvXlG("HasCadLayerSearchText");
			}
			JmolfhMMIkd("Đã cập nhật hiển thị nền CAD.");
		};
		UnderlayOptions.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
		{
			JmolfhMMIkd("Đã cập nhật hiển thị lớp lót kiến trúc.");
		};
		ya9l1Grr865 = new RelayCommand((object object_1) =>
		{
			FLOl0Oc8h6j();
		}, (object object_1) => ImportProposalCount > 0);
		o24l1hN2EeY = new RelayCommand((object object_1) =>
		{
			Dt8l0qe6tZK();
		}, (object object_1) => ImportProposalCount > 0);
		uN6l1w4UuGN = new RelayCommand((object object_1) =>
		{
			vIYl0giLYjH();
		});
		LVxl1Qfcyw9 = new RelayCommand((object object_1) =>
		{
			dn8l0aI1XpS();
		});
		kh9l16hYihx = new RelayCommand((object object_1) =>
		{
			Gkil0KoFs9e(object_1 as string);
		});
		oNCl1rBERuT = new RelayCommand((object object_1) =>
		{
			wwgl0ExkDX0(object_1 as string);
		});
		d6Sl1XECser = new RelayCommand((object object_1) =>
		{
			G3Ll0kk9CWu();
		});
		cOOl10v38vD = new RelayCommand((object object_1) =>
		{
			gmfl0AcKVpJ();
		});
		p7xl126SHoI = new RelayCommand((object object_1) =>
		{
			vZyl0FEP2F5(object_1 as GridRowItem);
		});
		Eq2l51vxwZM = new RelayCommand((object object_1) =>
		{
			bMwl2sHfuj0();
		});
		Avtl577AFnO = new RelayCommand((object object_1) =>
		{
			vpQl2HgIoA8();
		});
		rs1l1ipVLVE = new RelayCommand((object object_1) =>
		{
			bMwl2sHfuj0();
		});
		lIol1eSxpmW = new RelayCommand((object object_1) =>
		{
			vpQl2HgIoA8();
		});
		n0Il1leBHPc = new RelayCommand((object object_1) =>
		{
			EIol2UxI5cU(object_1 as TownhouseFastModelLevelRowItem);
		});
		mnhl1CHKVQF = new RelayCommand((object object_1) =>
		{
			IsLevelManagerDrawerOpen = !IsLevelManagerDrawerOpen;
		});
		uo7l5OIFkCL = new RelayCommand((object object_1) =>
		{
			yxOl2LSoLMZ(object_1 as TownhouseFastModelLevelRowItem);
		});
		W9cl5qWlF69 = new RelayCommand((object object_1) =>
		{
			PKUl2CHmMxN(object_1 as TownhouseFastModelLevelRowItem);
		});
		rpml5gIhHok = new RelayCommand((object object_1) =>
		{
			lhol2iO7T8u();
		});
		yK4l5aElVkB = new RelayCommand((object object_1) =>
		{
			IsSnapEnabled = !IsSnapEnabled;
		});
		p5wl5KqDCVR = new RelayCommand((object object_1) =>
		{
			IsOrthoEnabled = !IsOrthoEnabled;
		});
		G8Jl5d1tGcM = new RelayCommand((object object_1) =>
		{
			IsWhiteBackground = !IsWhiteBackground;
		});
		AOLl5EZ9XEh = new RelayCommand((object object_1) =>
		{
			cYelfI9VMpx(object_1 as string);
		});
		yOVl546kf6B = new RelayCommand((object object_1) =>
		{
			zKflfyPhpiJ(object_1 as string);
		});
		j57l5okBXvV = new RelayCommand((object object_1) =>
		{
			CuglfSb3STN();
		});
		y9cl5k81mUs = new RelayCommand((object object_1) =>
		{
			BoTlfWmBatG();
		});
		zaMl5z5vWAl = new RelayCommand((object object_1) =>
		{
			G2BlWFJgDpC.edIlFdY1tmc();
			NL0lf4hvXlG("DrawBeamAlignment");
			NL0lf4hvXlG("AlignmentDisplayName");
			string text = ((G2BlWFJgDpC.DrawAlignment != ElementAlignment.LeftFace) ? ((G2BlWFJgDpC.DrawAlignment != ElementAlignment.RightFace) ? "Căn tim" : "Căn phải") : "Căn trái");
			StatusText = "Chế độ căn dầm: " + text + " (Phím Space để đổi)";
			voVl0ReBTOK();
			JmolfhMMIkd(StatusText);
		});
		v8Bl1W3ZX2s = new RelayCommand((object object_1) =>
		{
			if (!(object_1 is ElementAlignment drawBeamAlignment))
			{
				if (object_1 is string value && Enum.TryParse<ElementAlignment>(value, ignoreCase: true, out var result))
				{
					DrawBeamAlignment = result;
				}
			}
			else
			{
				DrawBeamAlignment = drawBeamAlignment;
			}
		});
		wUpl1ygqqAw = new RelayCommand((object object_1) =>
		{
			G2BlWFJgDpC.agXlFAu2S1k();
			NL0lf4hvXlG("DrawBeamMode");
			NL0lf4hvXlG("BeamModeDisplayName");
			NL0lf4hvXlG("IsBeamModeTwoPoints");
			NL0lf4hvXlG("IsBeamModeContinuous");
			NL0lf4hvXlG("IsBeamModeArc");
			NL0lf4hvXlG("IsBeamModeSweep");
			NL0lf4hvXlG("IsBeamModePickLines");
			StatusText = G2BlWFJgDpC.Status;
			JmolfhMMIkd(StatusText);
		});
		gvKl1SmTwWc = new RelayCommand((object object_1) =>
		{
			BeamDrawMode result;
			if (object_1 is BeamDrawMode drawBeamMode)
			{
				DrawBeamMode = drawBeamMode;
			}
			else if (object_1 is string value && Enum.TryParse<BeamDrawMode>(value, ignoreCase: true, out result))
			{
				DrawBeamMode = result;
			}
		});
		qKUluVVxJo5 = new RelayCommand((object object_1) =>
		{
			G2BlWFJgDpC.U4LlFpsdCKV();
			NL0lf4hvXlG("DrawColumnAnchor");
			NL0lf4hvXlG("ColumnAnchorDisplayName");
			StatusText = "Điểm neo cột: " + ColumnAnchorDisplayName + " (Space để đổi, Tab để xoay)";
			voVl0ReBTOK();
			JmolfhMMIkd(StatusText);
		});
		m9GlunCOoWp = new RelayCommand((object object_1) =>
		{
			G2BlWFJgDpC.LCulFt2YAU4();
			NL0lf4hvXlG("DrawColumnRotation");
			StatusText = $"Góc xoay cột: {G2BlWFJgDpC.ColumnRotationDegrees:0}° (Tab để xoay 90°)";
			voVl0ReBTOK();
			JmolfhMMIkd(StatusText);
		});
		vRJlus4A0px = new RelayCommand((object object_1) =>
		{
			ColumnPlacementAnchor? columnPlacementAnchor = null;
			if (!(object_1 is ColumnPlacementAnchor value))
			{
				if (object_1 is string value2 && Enum.TryParse<ColumnPlacementAnchor>(value2, out var result))
				{
					columnPlacementAnchor = result;
				}
			}
			else
			{
				columnPlacementAnchor = value;
			}
			if (columnPlacementAnchor.HasValue)
			{
				DrawColumnAnchor = columnPlacementAnchor.Value;
				ruSlf5BfWB0(columnPlacementAnchor.Value);
			}
		});
		VRXluHpuBds = SetColumnAnchorCommand;
		foFl1I3XWDm = new RelayCommand((object object_1) =>
		{
			UtDl04caJdE(object_1);
		});
		MSYl18qLa1w = new RelayCommand((object object_1) =>
		{
			easl0UgB7Bd();
		}, (object object_1) => CanGoNextLevel);
		R21l155k3mF = new RelayCommand((object object_1) =>
		{
			sipl0L8O1Ft();
		}, (object object_1) => CanGoPreviousLevel);
		k7Hl1u4BewA = new RelayCommand((object object_1) =>
		{
			ActiveTool = "Di chuyển";
		});
		DSPl11ts3vg = new RelayCommand((object object_1) =>
		{
			ActiveTool = "Sao chép";
		});
		UaXl17aNbrd = new RelayCommand((object object_1) =>
		{
			ActiveTool = "Căn chỉnh";
		});
		sLql1OnaCrD = new RelayCommand((object object_1) =>
		{
			ActiveTool = "Offset";
		});
		KrVl1qobFKq = new RelayCommand((object object_1) =>
		{
			ActiveTool = "Trim";
		});
		MTkl1gU2FKa = new RelayCommand((object object_1) =>
		{
			ActiveTool = "Extend";
		});
		g3Sl1afF9DG = new RelayCommand((object object_1) =>
		{
			ActiveTool = "Đo";
		});
		NQjl1KTeIIZ = new RelayCommand((object object_1) =>
		{
			b9olf0y5Uu0();
		});
		hRBluUxAQK3 = new RelayCommand((object object_1) =>
		{
			Wi7lXdsNJdD();
		});
		JYdluLTIVVx = new RelayCommand((object object_1) =>
		{
			tsnl0nIyLL0();
		});
		bQWluCFnTWk = new RelayCommand((object object_1) =>
		{
			dcTlXp4N4AX();
		});
		iEKluiXhFuD = new RelayCommand((object object_1) =>
		{
			KmAlXtseMLY();
		});
		frrlueTRdvP = new RelayCommand((object object_1) =>
		{
			XSHlXzXa6Kx(object_1 as SectionProfile);
		});
		AvailableColumnFamilies.Add("HT_Concrete-Rectangular-Column");
		AvailableColumnFamilies.Add("M_Concrete-Rectangular-Column");
		AvailableBeamFamilies.Add("HT_Concrete-Rectangular Beam");
		AvailableBeamFamilies.Add("M_Concrete-Rectangular Beam");
		AvailableFoundationFamilies.Add("Wall Foundation");
		AvailableFoundationFamilies.Add("M_Footing-Rectangular");
		AvailableFloorTypes.Add("Generic 100mm");
		AvailableFloorTypes.Add("Sàn BTCT 100mm");
		AvailableFloorTypes.Add("Sàn BTCT 120mm");
		AvailableFloorTypes.Add("Sàn BTCT 150mm");
		AvailableWallTypes.Add("Generic - 200mm");
		AvailableWallTypes.Add("Vách BTCT 200mm");
		AvailableWallTypes.Add("Tường 200mm");
		AvailableWallTypes.Add("Tường 100mm");
		SelectedDefaultColumnFamily = AvailableColumnFamilies.FirstOrDefault();
		SelectedDefaultBeamFamily = AvailableBeamFamilies.FirstOrDefault();
		SelectedDefaultFoundationFamily = AvailableFoundationFamilies.FirstOrDefault();
		SelectedDefaultFloorType = AvailableFloorTypes.FirstOrDefault();
		SelectedDefaultWallType = AvailableWallTypes.FirstOrDefault();
		sbCl0oTbIZN();
		ln5l0pMI33d();
		bPyl0HjiVlV();
		csYlf6HM5eh();
	}

	private void sROlXFRoYky()
	{
		if (z9QluZa99Mk.Contains("Cột") || z9QluZa99Mk.Contains("Column"))
		{
			if (string.IsNullOrWhiteSpace(HjQlu3SRlh8) || HjQlu3SRlh8.StartsWith("D") || HjQlu3SRlh8.StartsWith("S") || HjQlu3SRlh8.StartsWith("V"))
			{
				HjQlu3SRlh8 = "C220x220";
			}
			uVAluPAeUTb = ((uVAluPAeUTb <= 0.0) ? 220.0 : uVAluPAeUTb);
			K0gluRlCNq6 = ((K0gluRlCNq6 <= 0.0) ? 220.0 : K0gluRlCNq6);
			nDeluJ3fstG = 0.0;
		}
		else if (z9QluZa99Mk.Contains("Dầm") || z9QluZa99Mk.Contains("Beam"))
		{
			if (string.IsNullOrWhiteSpace(HjQlu3SRlh8) || HjQlu3SRlh8.StartsWith("C") || HjQlu3SRlh8.StartsWith("S") || HjQlu3SRlh8.StartsWith("V"))
			{
				HjQlu3SRlh8 = "D200x350";
			}
			uVAluPAeUTb = ((uVAluPAeUTb <= 0.0) ? 200.0 : uVAluPAeUTb);
			K0gluRlCNq6 = ((K0gluRlCNq6 <= 0.0) ? 350.0 : K0gluRlCNq6);
			nDeluJ3fstG = 0.0;
		}
		else if (!z9QluZa99Mk.Contains("Sàn") && !z9QluZa99Mk.Contains("Slab"))
		{
			if (!z9QluZa99Mk.Contains("Vách") && !z9QluZa99Mk.Contains("Wall"))
			{
				if (z9QluZa99Mk.Contains("Móng") || z9QluZa99Mk.Contains("Foundation"))
				{
					if (string.IsNullOrWhiteSpace(HjQlu3SRlh8))
					{
						HjQlu3SRlh8 = "M1000x1000";
					}
					uVAluPAeUTb = ((uVAluPAeUTb <= 0.0) ? 1000.0 : uVAluPAeUTb);
					K0gluRlCNq6 = ((K0gluRlCNq6 <= 0.0) ? 1000.0 : K0gluRlCNq6);
					nDeluJ3fstG = ((nDeluJ3fstG <= 0.0) ? 600.0 : nDeluJ3fstG);
				}
			}
			else
			{
				if (string.IsNullOrWhiteSpace(HjQlu3SRlh8) || HjQlu3SRlh8.StartsWith("C") || HjQlu3SRlh8.StartsWith("D") || HjQlu3SRlh8.StartsWith("S"))
				{
					HjQlu3SRlh8 = "V200";
				}
				uVAluPAeUTb = ((uVAluPAeUTb <= 0.0) ? 200.0 : uVAluPAeUTb);
				K0gluRlCNq6 = 0.0;
				nDeluJ3fstG = ((nDeluJ3fstG <= 0.0) ? 200.0 : nDeluJ3fstG);
			}
		}
		else
		{
			if (string.IsNullOrWhiteSpace(HjQlu3SRlh8) || HjQlu3SRlh8.StartsWith("C") || HjQlu3SRlh8.StartsWith("D") || HjQlu3SRlh8.StartsWith("V"))
			{
				HjQlu3SRlh8 = "S100";
			}
			uVAluPAeUTb = 0.0;
			K0gluRlCNq6 = 0.0;
			nDeluJ3fstG = ((nDeluJ3fstG <= 0.0) ? 100.0 : nDeluJ3fstG);
		}
		NL0lf4hvXlG("NewSectionName");
		NL0lf4hvXlG("NewSectionWidthMm");
		NL0lf4hvXlG("NewSectionDepthMm");
		NL0lf4hvXlG("NewSectionThicknessMm");
		NL0lf4hvXlG("IsSectionWidthEnabled");
		NL0lf4hvXlG("IsSectionDepthEnabled");
		NL0lf4hvXlG("IsSectionThicknessEnabled");
		NL0lf4hvXlG("SectionWidthLabel");
		NL0lf4hvXlG("SectionDepthLabel");
		NL0lf4hvXlG("SectionThicknessLabel");
	}

	private void wNclXYufawi()
	{
		AvailableEditFamilies.Clear();
		if (SelectedProjectSection == null)
		{
			return;
		}
		EditSectionName = SelectedProjectSection.Name;
		EditSectionWidth = SelectedProjectSection.WidthMm;
		EditSectionDepth = SelectedProjectSection.DepthMm;
		EditSectionThickness = SelectedProjectSection.ThicknessMm;
		NewSectionName = SelectedProjectSection.Name;
		NewSectionWidthMm = SelectedProjectSection.WidthMm;
		NewSectionDepthMm = SelectedProjectSection.DepthMm;
		NewSectionThicknessMm = SelectedProjectSection.ThicknessMm;
		if (!SelectedProjectSection.Supports(StructuralElementCategory.Column))
		{
			if (!SelectedProjectSection.Supports(StructuralElementCategory.Beam))
			{
				if (SelectedProjectSection.Supports(StructuralElementCategory.Slab))
				{
					z9QluZa99Mk = "Sàn (Slab)";
				}
				else if (SelectedProjectSection.Supports(StructuralElementCategory.Wall))
				{
					z9QluZa99Mk = "Vách (Wall)";
				}
				else if (SelectedProjectSection.Supports(StructuralElementCategory.Foundation))
				{
					z9QluZa99Mk = "Móng (Foundation)";
				}
			}
			else
			{
				z9QluZa99Mk = "Dầm (Beam)";
			}
		}
		else
		{
			z9QluZa99Mk = "Cột (Column)";
		}
		NL0lf4hvXlG("NewSectionUsage");
		NL0lf4hvXlG("IsSectionWidthEnabled");
		NL0lf4hvXlG("IsSectionDepthEnabled");
		NL0lf4hvXlG("IsSectionThicknessEnabled");
		NL0lf4hvXlG("SectionWidthLabel");
		NL0lf4hvXlG("SectionDepthLabel");
		NL0lf4hvXlG("SectionThicknessLabel");
		ObservableCollection<string> observableCollection;
		if (SelectedProjectSection.Supports(StructuralElementCategory.Column))
		{
			observableCollection = AvailableColumnFamilies;
		}
		else if (SelectedProjectSection.Supports(StructuralElementCategory.Beam))
		{
			observableCollection = AvailableBeamFamilies;
		}
		else if (SelectedProjectSection.Supports(StructuralElementCategory.Foundation))
		{
			observableCollection = AvailableFoundationFamilies;
		}
		else
		{
			observableCollection = ((!SelectedProjectSection.Supports(StructuralElementCategory.Slab)) ? AvailableWallTypes : AvailableFloorTypes);
		}
		foreach (string item in observableCollection)
		{
			AvailableEditFamilies.Add(item);
		}
		EditSectionFamily = SelectedProjectSection.FamilyName ?? observableCollection.FirstOrDefault();
	}

	private void Wi7lXdsNJdD()
	{
		string name = ((!string.IsNullOrWhiteSpace(NewSectionName)) ? NewSectionName.Trim() : "SEC_NEW");
		SectionProfileUsage sectionProfileUsage = SectionProfileUsage.Column;
		if (NewSectionUsage.Contains("Dầm") || NewSectionUsage.Contains("Beam"))
		{
			sectionProfileUsage = SectionProfileUsage.Beam;
		}
		else if (!NewSectionUsage.Contains("Sàn") && !NewSectionUsage.Contains("Slab"))
		{
			if (!NewSectionUsage.Contains("Vách") && !NewSectionUsage.Contains("Wall"))
			{
				if (NewSectionUsage.Contains("Móng") || NewSectionUsage.Contains("Foundation"))
				{
					sectionProfileUsage = SectionProfileUsage.Foundation;
				}
			}
			else
			{
				sectionProfileUsage = SectionProfileUsage.Wall;
			}
		}
		else
		{
			sectionProfileUsage = SectionProfileUsage.Slab;
		}
		string string_;
		if (sectionProfileUsage.HasFlag(SectionProfileUsage.Column))
		{
			string_ = SelectedDefaultColumnFamily;
		}
		else if (sectionProfileUsage.HasFlag(SectionProfileUsage.Beam))
		{
			string_ = SelectedDefaultBeamFamily;
		}
		else if (sectionProfileUsage.HasFlag(SectionProfileUsage.Foundation))
		{
			string_ = SelectedDefaultFoundationFamily;
		}
		else
		{
			string_ = ((!sectionProfileUsage.HasFlag(SectionProfileUsage.Slab)) ? SelectedDefaultWallType : SelectedDefaultFloorType);
		}
		double num = NewSectionWidthMm;
		double num2 = NewSectionDepthMm;
		double num3 = NewSectionThicknessMm;
		if (sectionProfileUsage.HasFlag(SectionProfileUsage.Column) || sectionProfileUsage.HasFlag(SectionProfileUsage.Beam))
		{
			num3 = 0.0;
		}
		else if (!sectionProfileUsage.HasFlag(SectionProfileUsage.Slab))
		{
			if (!sectionProfileUsage.HasFlag(SectionProfileUsage.Wall))
			{
				if (sectionProfileUsage.HasFlag(SectionProfileUsage.Foundation))
				{
					if (!(num > 0.0))
					{
						num = 1000.0;
					}
					if (!(num2 > 0.0))
					{
						num2 = 1000.0;
					}
					if (num3 <= 0.0)
					{
						num3 = 600.0;
					}
				}
			}
			else
			{
				num2 = 0.0;
				if (num3 <= 0.0)
				{
					num3 = ((num <= 0.0) ? 200.0 : num);
				}
				if (num <= 0.0)
				{
					num = num3;
				}
			}
		}
		else
		{
			num = 0.0;
			num2 = 0.0;
			if (num3 <= 0.0)
			{
				num3 = 100.0;
			}
		}
		SectionProfile sectionProfile2 = new SectionProfile(DraftSectionId.vGflqhjadgl(), name, SectionShape.Rectangular, sectionProfileUsage, num, num2, num3, null, string_);
		Session.Document.RROlqzT9USG(sectionProfile2);
		bPyl0HjiVlV();
		SelectedProjectSection = sectionProfile2;
		if (sectionProfile2.Supports(StructuralElementCategory.Beam))
		{
			G2BlWFJgDpC.kT7lFohk2yT(StructuralElementCategory.Beam, sectionProfile2.Id);
		}
		if (sectionProfile2.Supports(StructuralElementCategory.Column))
		{
			G2BlWFJgDpC.kT7lFohk2yT(StructuralElementCategory.Column, sectionProfile2.Id);
		}
		if (sectionProfile2.Supports(StructuralElementCategory.Wall))
		{
			G2BlWFJgDpC.kT7lFohk2yT(StructuralElementCategory.Wall, sectionProfile2.Id);
		}
		if (sectionProfile2.Supports(StructuralElementCategory.Slab))
		{
			G2BlWFJgDpC.kT7lFohk2yT(StructuralElementCategory.Slab, sectionProfile2.Id);
		}
		if (sectionProfile2.Supports(StructuralElementCategory.Foundation))
		{
			G2BlWFJgDpC.kT7lFohk2yT(StructuralElementCategory.Foundation, sectionProfile2.Id);
		}
		if (ActiveCategory.HasValue && sectionProfile2.Supports(ActiveCategory.Value))
		{
			SelectedActiveSection = sectionProfile2;
		}
		voVl0ReBTOK();
		JmolfhMMIkd("Đã thêm tiết diện mới " + sectionProfile2.Name + ".");
		StatusText = "Đã thêm tiết diện mới " + sectionProfile2.Name + ".";
	}

	private void dcTlXp4N4AX()
	{
		if (SelectedProjectSection == null)
		{
			return;
		}
		string name;
		if (string.IsNullOrWhiteSpace(NewSectionName))
		{
			name = ((!string.IsNullOrWhiteSpace(EditSectionName)) ? EditSectionName.Trim() : SelectedProjectSection.Name);
		}
		else
		{
			name = NewSectionName.Trim();
		}
		SectionProfileUsage sectionProfileUsage = SelectedProjectSection.Usage;
		if (NewSectionUsage.Contains("Dầm") || NewSectionUsage.Contains("Beam"))
		{
			sectionProfileUsage = SectionProfileUsage.Beam;
		}
		else if (!NewSectionUsage.Contains("Sàn") && !NewSectionUsage.Contains("Slab"))
		{
			if (NewSectionUsage.Contains("Vách") || NewSectionUsage.Contains("Wall"))
			{
				sectionProfileUsage = SectionProfileUsage.Wall;
			}
			else if (NewSectionUsage.Contains("Móng") || NewSectionUsage.Contains("Foundation"))
			{
				sectionProfileUsage = SectionProfileUsage.Foundation;
			}
			else if (NewSectionUsage.Contains("Cột") || NewSectionUsage.Contains("Column"))
			{
				sectionProfileUsage = SectionProfileUsage.Column;
			}
		}
		else
		{
			sectionProfileUsage = SectionProfileUsage.Slab;
		}
		double num = ((NewSectionWidthMm <= 0.0) ? EditSectionWidth : NewSectionWidthMm);
		double double_ = ((NewSectionDepthMm <= 0.0) ? EditSectionDepth : NewSectionDepthMm);
		double num2 = ((NewSectionThicknessMm <= 0.0) ? EditSectionThickness : NewSectionThicknessMm);
		if (sectionProfileUsage.HasFlag(SectionProfileUsage.Column) || sectionProfileUsage.HasFlag(SectionProfileUsage.Beam))
		{
			num2 = 0.0;
		}
		else if (!sectionProfileUsage.HasFlag(SectionProfileUsage.Slab))
		{
			if (sectionProfileUsage.HasFlag(SectionProfileUsage.Wall))
			{
				double_ = 0.0;
				if (!(num2 > 0.0))
				{
					num2 = ((!(num <= 0.0)) ? num : 200.0);
				}
				if (num <= 0.0)
				{
					num = num2;
				}
			}
		}
		else
		{
			num = 0.0;
			double_ = 0.0;
			if (num2 <= 0.0)
			{
				num2 = 100.0;
			}
		}
		SectionProfile sectionProfile2 = new SectionProfile(SelectedProjectSection.Id, name, SelectedProjectSection.Shape, sectionProfileUsage, num, double_, num2, SelectedProjectSection.MaterialKey, EditSectionFamily);
		Session.Document.eyKlgVL7KLM(sectionProfile2);
		bPyl0HjiVlV();
		SelectedProjectSection = sectionProfile2;
		if (ActiveCategory.HasValue && sectionProfile2.Supports(ActiveCategory.Value))
		{
			SelectedActiveSection = sectionProfile2;
		}
		voVl0ReBTOK();
		JmolfhMMIkd("Đã cập nhật tiết diện " + sectionProfile2.Name + ".");
		StatusText = "Đã cập nhật tiết diện " + sectionProfile2.Name + ".";
	}

	private void KmAlXtseMLY()
	{
		if (SelectedProjectSection != null)
		{
			XSHlXzXa6Kx(SelectedProjectSection);
		}
	}

	private void XSHlXzXa6Kx(SectionProfile? sectionProfile_2)
	{
		if (sectionProfile_2 != null)
		{
			if (Session.Document.Sections.Count > 1)
			{
				Session.Document.W3PlgZpCfh6(sectionProfile_2.Id);
				bPyl0HjiVlV();
				SelectedProjectSection = ProjectSections.FirstOrDefault();
				StatusText = "Đã xóa tiết diện " + sectionProfile_2.Name + ".";
			}
			else
			{
				StatusText = "Không thể xóa hết tiết diện của dự án.";
			}
		}
	}

	public void X3ll0VgCWfP(string? string_18)
	{
		if (string.IsNullOrWhiteSpace(string_18))
		{
			return;
		}
		SectionProfile sectionProfile2 = Session.Document.Sections.FirstOrDefault((SectionProfile s) =>
		{
			if (!s.Supports(StructuralElementCategory.Slab))
			{
				return false;
			}
			if (s.Name.Equals(string_18, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			return !string.IsNullOrWhiteSpace(s.FamilyName) && s.FamilyName.Equals(string_18, StringComparison.OrdinalIgnoreCase);
		});
		if (sectionProfile2 == null)
		{
			double double_ = 100.0;
			Match match = Regex.Match(string_18, "(?:^|\\D)(\\d+(?:\\.\\d+)?)\\s*(?:mm)?");
			if (match.Success && double.TryParse(match.Groups[1].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out var result) && result >= 30.0 && result <= 1000.0)
			{
				double_ = result;
			}
			sectionProfile2 = new SectionProfile(DraftSectionId.vGflqhjadgl(), string_18, SectionShape.Layered, SectionProfileUsage.Slab, 0.0, 0.0, double_, null, string_18);
			Session.Document.RROlqzT9USG(sectionProfile2);
			bPyl0HjiVlV();
		}
		WXAluyhcFch = sectionProfile2.Id;
		G2BlWFJgDpC.kT7lFohk2yT(StructuralElementCategory.Slab, sectionProfile2.Id);
		xefl8kiM0VM = ((sectionProfile2.ThicknessMm <= 0.0) ? 100.0 : sectionProfile2.ThicknessMm);
		NL0lf4hvXlG("SelectedAutoSlabSection");
		NL0lf4hvXlG("SelectedActiveSection");
		NL0lf4hvXlG("SlabSections");
		NL0lf4hvXlG("AvailableActiveSections");
		NL0lf4hvXlG("AutoSlabThicknessMm");
	}

	private void tsnl0nIyLL0()
	{
		foreach (SectionProfile item in Session.Document.Sections.ToList())
		{
			string text = null;
			if (!item.Supports(StructuralElementCategory.Column) || string.IsNullOrWhiteSpace(SelectedDefaultColumnFamily))
			{
				if (!item.Supports(StructuralElementCategory.Beam) || string.IsNullOrWhiteSpace(SelectedDefaultBeamFamily))
				{
					if (item.Supports(StructuralElementCategory.Foundation) && !string.IsNullOrWhiteSpace(SelectedDefaultFoundationFamily))
					{
						text = SelectedDefaultFoundationFamily;
					}
					else if (!item.Supports(StructuralElementCategory.Slab) || string.IsNullOrWhiteSpace(SelectedDefaultFloorType))
					{
						if (item.Supports(StructuralElementCategory.Wall) && !string.IsNullOrWhiteSpace(SelectedDefaultWallType))
						{
							text = SelectedDefaultWallType;
						}
					}
					else
					{
						text = SelectedDefaultFloorType;
					}
				}
				else
				{
					text = SelectedDefaultBeamFamily;
				}
			}
			else
			{
				text = SelectedDefaultColumnFamily;
			}
			if (text != null)
			{
				SectionProfile pRHT0GlqVLOP9ZMEH8dQ_ = new SectionProfile(item.Id, item.Name, item.Shape, item.Usage, item.WidthMm, item.DepthMm, item.ThicknessMm, item.MaterialKey, text);
				Session.Document.eyKlgVL7KLM(pRHT0GlqVLOP9ZMEH8dQ_);
			}
		}
		bPyl0HjiVlV();
		StatusText = "Đã áp dụng Family mặc định cho toàn bộ tiết diện.";
	}

	private void vMFl0se4hkC()
	{
		AvailableRevitFamilies.Clear();
		if (jIUluXBbU87.Count == 0)
		{
			return;
		}
		string XlJJ6LIakus = (NewSectionUsage ?? "Cột").ToLowerInvariant();
		foreach (string item in from f in (from t in jIUluXBbU87.Where((RevitTypeInfo t) =>
				{
					string text = t.Category.ToLowerInvariant();
					if (XlJJ6LIakus.Contains("cột") || XlJJ6LIakus.Contains("column"))
					{
						if (!text.Contains("column"))
						{
							return text.Contains("cột");
						}
						return true;
					}
					if (!XlJJ6LIakus.Contains("dầm") && !XlJJ6LIakus.Contains("beam"))
					{
						if (XlJJ6LIakus.Contains("móng") || XlJJ6LIakus.Contains("foundation"))
						{
							if (text.Contains("foundation"))
							{
								return true;
							}
							return text.Contains("móng");
						}
						if (!XlJJ6LIakus.Contains("sàn") && !XlJJ6LIakus.Contains("slab"))
						{
							if (!XlJJ6LIakus.Contains("vách") && !XlJJ6LIakus.Contains("wall"))
							{
								return false;
							}
							if (text.Contains("wall") || text.Contains("vách"))
							{
								return true;
							}
							return text.Contains("tường");
						}
						if (!text.Contains("floor"))
						{
							return text.Contains("sàn");
						}
						return true;
					}
					return text.Contains("framing") || text.Contains("dầm") || text.Contains("khung");
				})
				select string.IsNullOrWhiteSpace(t.FamilyName) ? t.TypeName : t.FamilyName).Distinct()
			orderby f
			select f)
		{
			AvailableRevitFamilies.Add(item);
		}
	}

	public void bPyl0HjiVlV()
	{
		foreach (SectionProfile item in Session.Document.Sections.Where((SectionProfile s) => (s.Supports(StructuralElementCategory.Column) || s.Supports(StructuralElementCategory.Beam)) && s.ThicknessMm > 0.0).ToList())
		{
			SectionProfile pRHT0GlqVLOP9ZMEH8dQ_ = new SectionProfile(item.Id, item.Name, item.Shape, item.Usage, item.WidthMm, item.DepthMm, 0.0, item.MaterialKey, item.FamilyName);
			Session.Document.eyKlgVL7KLM(pRHT0GlqVLOP9ZMEH8dQ_);
		}
		ProjectSections.Clear();
		foreach (SectionProfile item2 in Session.Document.Sections.OrderBy((SectionProfile s) => s.Name))
		{
			ProjectSections.Add(item2);
		}
		NL0lf4hvXlG("ColumnSections");
		NL0lf4hvXlG("BeamSections");
		NL0lf4hvXlG("FoundationSections");
		NL0lf4hvXlG("SlabSections");
		NL0lf4hvXlG("AvailableActiveSections");
		NL0lf4hvXlG("SelectedActiveSection");
		NL0lf4hvXlG("HasActiveSections");
		NL0lf4hvXlG("ActiveSectionSummary");
		NL0lf4hvXlG("ActiveSectionDimensions");
	}

	public void easl0UgB7Bd()
	{
		List<DraftLevel> list = Levels.ToList();
		int num = list.FindIndex((DraftLevel draftLevel_3) => draftLevel_3.Id == ActiveLevelId);
		if (num >= 0 && num < list.Count - 1)
		{
			SelectedLevel = list[num + 1];
		}
	}

	public void sipl0L8O1Ft()
	{
		List<DraftLevel> list = Levels.ToList();
		int num = list.FindIndex((DraftLevel draftLevel_3) => draftLevel_3.Id == ActiveLevelId);
		if (num > 0)
		{
			SelectedLevel = list[num - 1];
		}
	}

	public void iu9l0CMBwtK(bool bool_21 = false)
	{
		try
		{
			string fileName = y5ZluWUulnu;
			if (bool_21 || string.IsNullOrWhiteSpace(fileName))
			{
				SaveFileDialog saveFileDialog = new SaveFileDialog
				{
					Title = "Lưu phiên làm việc kết cấu FastModel",
					Filter = "Townhouse FastModel Draft (*.thdraft)|*.thdraft|JSON File (*.json)|*.json",
					DefaultExt = ".thdraft",
					FileName = $"{ProjectName}_{DateTime.Now:yyyyMMdd_HHmm}.thdraft"
				};
				string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "TownhouseFastModel", "Drafts");
				if (!Directory.Exists(text))
				{
					Directory.CreateDirectory(text);
				}
				saveFileDialog.InitialDirectory = text;
				if (saveFileDialog.ShowDialog() != true)
				{
					return;
				}
				fileName = saveFileDialog.FileName;
			}
			new DraftAutosaveService().K7ulpMqoy9t(Session, fileName, DateTime.UtcNow);
			CurrentDraftFilePath = fileName;
			StatusText = "Đã lưu phiên làm việc: " + Path.GetFileName(fileName);
			NL0lf4hvXlG("IsDirty");
			JmolfhMMIkd("Đã lưu phiên làm việc: " + Path.GetFileName(fileName));
		}
		catch (Exception ex)
		{
			StatusText = "Lỗi khi lưu phiên: " + ex.Message;
		}
	}

	public void KAnl0i1WIFE()
	{
		try
		{
			OpenFileDialog openFileDialog = new OpenFileDialog
			{
				Title = "Mở phiên làm việc FastModel đã lưu",
				Filter = "Townhouse FastModel Draft (*.thdraft;*.json)|*.thdraft;*.json|Tất cả tệp (*.*)|*.*"
			};
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "TownhouseFastModel", "Drafts");
			if (Directory.Exists(text))
			{
				openFileDialog.InitialDirectory = text;
			}
			if (openFileDialog.ShowDialog() == true)
			{
				DraftSession gSGfSDlAEhjA3PoIR8qx_ = new DraftAutosaveService().Load(openFileDialog.FileName);
				lMHl0lM6NTG(gSGfSDlAEhjA3PoIR8qx_, openFileDialog.FileName);
			}
		}
		catch (Exception ex)
		{
			StatusText = "Lỗi khi mở phiên: " + ex.Message;
		}
	}

	public void piIl0ewYF3C()
	{
		try
		{
			DraftSession gSGfSDlAEhjA3PoIR8qx_ = new DraftSession(RpRlfAMteTW());
			lMHl0lM6NTG(gSGfSDlAEhjA3PoIR8qx_);
			StatusText = "Đã khởi tạo phiên làm việc mới.";
		}
		catch (Exception ex)
		{
			StatusText = "Lỗi tạo mới: " + ex.Message;
		}
	}

	public void lMHl0lM6NTG(DraftSession draftSession_1, string? filePath = null)
	{
		if (draftSession_1 != null)
		{
			Session = draftSession_1;
			CurrentDraftFilePath = filePath;
			ActiveLevelId = Session.Document.Levels.OrderBy((DraftLevel l) => l.ElevationMm).First().Id;
			G2BlWFJgDpC = new CanvasDrawingController(Session, ActiveLevelId);
			Ti4l1A6eZbC = null;
			PreviewPrimitive = null;
			bPyl0HjiVlV();
			sbCl0oTbIZN();
			ln5l0pMI33d();
			YXSlXAXIDGb();
			NL0lf4hvXlG("ProjectName");
			NL0lf4hvXlG("Document");
			NL0lf4hvXlG("Levels");
			NL0lf4hvXlG("ElevationLevels");
			NL0lf4hvXlG("SelectedLevel");
			NL0lf4hvXlG("IsDirty");
			jIulfQyhcXW(string.IsNullOrWhiteSpace(filePath) ? "Đã nạp phiên làm việc." : ("Đã mở phiên làm việc: " + Path.GetFileName(filePath)));
		}
	}

	public void vxAl0M20tOD()
	{
		try
		{
			if (Session.IsDirty)
			{
				new DraftAutosaveService().Autosave(Session, "autosave", DateTime.UtcNow);
			}
		}
		catch
		{
		}
	}

	public void SgCl0978f3J(Action<TownhouseRevitRequestKind, TownhouseCommitSnapshot?> raiseRequest)
	{
		if (raiseRequest != null)
		{
			YNGlWEkHQAB = raiseRequest;
			CommandManager.InvalidateRequerySuggested();
			try
			{
				YNGlWEkHQAB(TownhouseRevitRequestKind.RefreshCadLinks, null);
				return;
			}
			catch
			{
				return;
			}
		}
		throw new ArgumentNullException("raiseRequest");
	}

	public void RpQl0xi4qrw(RevitProjectCatalog revitProjectCatalog_0)
	{
		if (revitProjectCatalog_0 == null)
		{
			return;
		}
		jIUluXBbU87.Clear();
		jIUluXBbU87.AddRange(revitProjectCatalog_0.Types);
		if (revitProjectCatalog_0.Links != null && revitProjectCatalog_0.Links.Count > 0)
		{
			AvailableLinks.Clear();
			foreach (RevitLinkInfo link in revitProjectCatalog_0.Links)
			{
				AvailableLinks.Add(link);
			}
			if (SelectedLink == null && AvailableLinks.Count > 0)
			{
				SelectedLink = AvailableLinks[0];
			}
			NL0lf4hvXlG("HasSelectedLink");
			NL0lf4hvXlG("SelectedLinkSummary");
		}
		foreach (RevitTypeInfo type in revitProjectCatalog_0.Types)
		{
			StructuralElementCategory? structuralElementCategory = null;
			string text = type.Category.ToLowerInvariant();
			if (text.Contains("column") || text.Contains("cột"))
			{
				structuralElementCategory = StructuralElementCategory.Column;
			}
			else if (text.Contains("framing") || text.Contains("dầm") || text.Contains("khung"))
			{
				structuralElementCategory = StructuralElementCategory.Beam;
			}
			else if (!text.Contains("wall") && !text.Contains("vách") && !text.Contains("tường"))
			{
				if (!text.Contains("floor") && !text.Contains("sàn"))
				{
					if (text.Contains("foundation") || text.Contains("móng"))
					{
						structuralElementCategory = StructuralElementCategory.Foundation;
					}
				}
				else
				{
					structuralElementCategory = StructuralElementCategory.Slab;
				}
			}
			else
			{
				structuralElementCategory = StructuralElementCategory.Wall;
			}
			if (!structuralElementCategory.HasValue)
			{
				continue;
			}
			SectionProfileUsage sectionProfileUsage_ = structuralElementCategory.Value switch
			{
				StructuralElementCategory.Slab => SectionProfileUsage.Slab, 
				StructuralElementCategory.Beam => SectionProfileUsage.Beam, 
				StructuralElementCategory.Column => SectionProfileUsage.Column, 
				StructuralElementCategory.Wall => SectionProfileUsage.Wall, 
				_ => SectionProfileUsage.Foundation, 
			};
			string Ho6JhUmix4N = type.TypeName;
			if (string.IsNullOrWhiteSpace(Ho6JhUmix4N) || Ho6JhUmix4N.StartsWith("@") || Ho6JhUmix4N.ToLowerInvariant().Contains("tag"))
			{
				continue;
			}
			string text2 = Ho6JhUmix4N.ToLowerInvariant();
			string text3 = (type.FamilyName ?? string.Empty).ToLowerInvariant();
			if ((structuralElementCategory.Value == StructuralElementCategory.Slab && (text3.Contains("foundation") || text3.Contains("móng") || text2.Contains("foundation") || text2.Contains("móng") || text2.Contains("metal roof deck") || text2.Contains("metal deck") || text2.Contains("deck") || text2.Contains("wood") || text2.Contains("timber") || text2.Contains("carpet"))) || Session.Document.Sections.Any((SectionProfile s) => s.Name.Equals(Ho6JhUmix4N, StringComparison.OrdinalIgnoreCase)))
			{
				continue;
			}
			double double_ = 200.0;
			double double_2 = 200.0;
			double double_3 = 0.0;
			SectionShape sectionShape_ = SectionShape.Rectangular;
			if (structuralElementCategory.Value != StructuralElementCategory.Slab)
			{
				if (structuralElementCategory.Value != StructuralElementCategory.Wall)
				{
					Match match = Regex.Match(Ho6JhUmix4N, "(\\d+(?:\\.\\d+)?)\\s*[xX*×]\\s*(\\d+(?:\\.\\d+)?)");
					if (match.Success && double.TryParse(match.Groups[1].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out var result) && double.TryParse(match.Groups[2].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out var result2))
					{
						double_ = result;
						double_2 = result2;
					}
				}
				else
				{
					Match match2 = Regex.Match(Ho6JhUmix4N, "(?:^|\\D)(\\d+(?:\\.\\d+)?)\\s*(?:mm)?");
					double_3 = ((match2.Success && double.TryParse(match2.Groups[1].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out var result3) && result3 >= 30.0 && result3 <= 1000.0) ? result3 : 150.0);
				}
			}
			else
			{
				sectionShape_ = SectionShape.Layered;
				double_ = 0.0;
				double_2 = 0.0;
				Match match3 = Regex.Match(Ho6JhUmix4N, "(?:^|\\D)(\\d+(?:\\.\\d+)?)\\s*(?:mm)?");
				double_3 = ((match3.Success && double.TryParse(match3.Groups[1].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out var result4) && result4 >= 30.0 && result4 <= 1000.0) ? result4 : 120.0);
			}
			SectionProfile pRHT0GlqVLOP9ZMEH8dQ_ = new SectionProfile(DraftSectionId.vGflqhjadgl(), Ho6JhUmix4N, sectionShape_, sectionProfileUsage_, double_, double_2, double_3, null, type.FamilyName);
			Session.Document.RROlqzT9USG(pRHT0GlqVLOP9ZMEH8dQ_);
		}
		AvailableColumnFamilies.Clear();
		AvailableBeamFamilies.Clear();
		AvailableFoundationFamilies.Clear();
		AvailableFloorTypes.Clear();
		AvailableWallTypes.Clear();
		foreach (RevitTypeInfo type2 in revitProjectCatalog_0.Types)
		{
			string text4 = type2.Category.ToLowerInvariant();
			string item = ((!string.IsNullOrWhiteSpace(type2.FamilyName)) ? type2.FamilyName : type2.TypeName);
			if (!text4.Contains("column") && !text4.Contains("cột"))
			{
				if (text4.Contains("framing") || text4.Contains("dầm") || text4.Contains("khung"))
				{
					if (!AvailableBeamFamilies.Contains(item))
					{
						AvailableBeamFamilies.Add(item);
					}
					continue;
				}
				if (text4.Contains("foundation") || text4.Contains("móng"))
				{
					if (!AvailableFoundationFamilies.Contains(item))
					{
						AvailableFoundationFamilies.Add(item);
					}
					continue;
				}
				switch (text4)
				{
				case "floors":
				case "floor":
				case "sàn":
				{
					string typeName2 = type2.TypeName;
					string text5 = (type2.FamilyName ?? string.Empty).ToLowerInvariant();
					string text6 = (typeName2 ?? string.Empty).ToLowerInvariant();
					if (!text5.Contains("foundation") && !text5.Contains("móng") && !text6.Contains("foundation") && !text6.Contains("móng") && !text6.Contains("metal roof deck") && !text6.Contains("metal deck") && !text6.Contains("deck") && !text6.Contains("wood") && !text6.Contains("timber") && !text6.Contains("carpet") && !string.IsNullOrWhiteSpace(typeName2) && !typeName2.StartsWith("@") && !typeName2.ToLowerInvariant().Contains("tag") && !AvailableFloorTypes.Contains(typeName2))
					{
						AvailableFloorTypes.Add(typeName2);
					}
					break;
				}
				case "walls":
				case "wall":
				case "vách":
				case "tường":
				{
					string typeName = type2.TypeName;
					if (!string.IsNullOrWhiteSpace(typeName) && !typeName.StartsWith("@") && !typeName.ToLowerInvariant().Contains("tag") && !AvailableWallTypes.Contains(typeName))
					{
						AvailableWallTypes.Add(typeName);
					}
					break;
				}
				}
			}
			else if (!AvailableColumnFamilies.Contains(item))
			{
				AvailableColumnFamilies.Add(item);
			}
		}
		if (AvailableFloorTypes.Count == 0)
		{
			AvailableFloorTypes.Add("S 100");
			AvailableFloorTypes.Add("S 120");
			AvailableFloorTypes.Add("S 150");
			AvailableFloorTypes.Add("Generic 100mm");
			AvailableFloorTypes.Add("Sàn BTCT 100mm");
			AvailableFloorTypes.Add("Sàn BTCT 120mm");
			AvailableFloorTypes.Add("Sàn BTCT 150mm");
		}
		if (AvailableWallTypes.Count == 0)
		{
			AvailableWallTypes.Add("Generic - 200mm");
			AvailableWallTypes.Add("Vách BTCT 200mm");
			AvailableWallTypes.Add("Tường 200mm");
			AvailableWallTypes.Add("Tường 100mm");
		}
		if (AvailableColumnFamilies.Count == 0)
		{
			AvailableColumnFamilies.Add("HT_Concrete-Rectangular-Column");
			AvailableColumnFamilies.Add("M_Concrete-Rectangular-Column");
		}
		if (AvailableBeamFamilies.Count == 0)
		{
			AvailableBeamFamilies.Add("HT_Concrete-Rectangular Beam");
			AvailableBeamFamilies.Add("M_Concrete-Rectangular Beam");
		}
		if (AvailableFoundationFamilies.Count == 0)
		{
			AvailableFoundationFamilies.Add("Wall Foundation");
			AvailableFoundationFamilies.Add("M_Footing-Rectangular");
		}
		SelectedDefaultColumnFamily = AvailableColumnFamilies.FirstOrDefault((string f) =>
		{
			string text7 = f.ToLowerInvariant();
			return text7.Contains("concrete") || text7.Contains("bê tông") || text7.Contains("be tong") || text7.Contains("rectangular") || text7.Contains("chữ nhật");
		}) ?? AvailableColumnFamilies.FirstOrDefault();
		SelectedDefaultBeamFamily = AvailableBeamFamilies.FirstOrDefault((string f) =>
		{
			string text7 = f.ToLowerInvariant();
			return text7.Contains("concrete") || text7.Contains("bê tông") || text7.Contains("be tong") || text7.Contains("rectangular") || text7.Contains("chữ nhật");
		}) ?? AvailableBeamFamilies.FirstOrDefault();
		SelectedDefaultFoundationFamily = AvailableFoundationFamilies.FirstOrDefault();
		SelectedDefaultFloorType = AvailableFloorTypes.FirstOrDefault((string f) =>
		{
			string text7 = f.ToLowerInvariant();
			return (text7.StartsWith("s ") || text7.StartsWith("s_") || text7.StartsWith("s1") || text7.StartsWith("s2") || text7.Contains("btct") || text7.Contains("concrete") || text7.Contains("sàn") || text7.StartsWith("generic")) && !text7.Contains("deck") && !text7.Contains("roof") && !text7.Contains("wood") && !text7.Contains("timber") && !text7.Contains("metal");
		}) ?? AvailableFloorTypes.FirstOrDefault((string f) =>
		{
			string text7 = f.ToLowerInvariant();
			return !text7.Contains("foundation") && !text7.Contains("móng") && !text7.Contains("deck");
		}) ?? AvailableFloorTypes.FirstOrDefault();
		SelectedDefaultWallType = AvailableWallTypes.FirstOrDefault();
		if (!string.IsNullOrWhiteSpace(SelectedDefaultFloorType))
		{
			X3ll0VgCWfP(SelectedDefaultFloorType);
		}
		tsnl0nIyLL0();
		vMFl0se4hkC();
		bPyl0HjiVlV();
		NL0lf4hvXlG("ColumnSections");
		NL0lf4hvXlG("BeamSections");
		NL0lf4hvXlG("FoundationSections");
		NL0lf4hvXlG("SlabSections");
		NL0lf4hvXlG("AvailableActiveSections");
		NL0lf4hvXlG("SelectedActiveSection");
		NL0lf4hvXlG("HasActiveSections");
	}

	public void iBcl0mEmduT(CommitPreview commitPreview_1)
	{
		WfAlWKTaOBI = commitPreview_1;
		PreflightIssues.Clear();
		if (commitPreview_1?.Items != null)
		{
			foreach (CommitPreviewItem item in commitPreview_1.Items.Where((CommitPreviewItem i) => i.IsError || i.IsWarning))
			{
				PreflightIssues.Add(item);
			}
		}
		IsPreflightDrawerOpen = PreflightIssues.Any((CommitPreviewItem i) => i.IsError);
		object obj;
		if (commitPreview_1 == null)
		{
			obj = null;
		}
		else
		{
			obj = commitPreview_1.Summary;
			if (obj != null)
			{
				goto IL_00c7;
			}
		}
		obj = "Đã kiểm tra mô hình kết cấu.";
		goto IL_00c7;
		IL_00c7:
		StatusText = (string)obj;
		NL0lf4hvXlG("PreflightSummary");
		NL0lf4hvXlG("CanCommit");
	}

	public void OAol0jfBcFp(string string_18)
	{
		StatusText = string_18;
		JmolfhMMIkd(string_18);
		NL0lf4hvXlG("StatusText");
	}

	public void imIl0NmtqAi(GridImportResult gridImportResult_1)
	{
		HnjlW492ON5 = gridImportResult_1;
		NL0lf4hvXlG("HasImportProposals");
		NL0lf4hvXlG("ImportProposalSummary");
	}

	public void vtTl0cZxAZC(string string_18)
	{
		StatusText = "Lỗi Revit: " + string_18;
		NL0lf4hvXlG("StatusText");
	}

	public void ykml0TEH64Q(CanvasPointerEventArgs canvasPointerEventArgs_0, bool bool_21)
	{
		if (canvasPointerEventArgs_0 != null)
		{
			if (!Gm2l7LIo6dv)
			{
				if (jn2l7CCNrtY)
				{
					PushTargetPoint = canvasPointerEventArgs_0.Snap?.Point ?? canvasPointerEventArgs_0.WorldPoint;
					jn2l7CCNrtY = false;
					ActiveTool = "Chọn";
					StatusText = $"Đã chọn mốc đích dự án ({PushTargetPoint.Value.X:F0}, {PushTargetPoint.Value.Y:F0}).";
					return;
				}
				if (UfEl8TfdmFt)
				{
					if (WaVl83qeDAS == 1)
					{
						v6El8Zs6bP4 = canvasPointerEventArgs_0.Snap?.Point ?? canvasPointerEventArgs_0.WorldPoint;
						WaVl83qeDAS = 2;
						StatusText = $"Đã chọn mốc CAD ({v6El8Zs6bP4.Value.X:F0}, {v6El8Zs6bP4.Value.Y:F0}) -> Click chọn điểm mốc tương ứng trên hệ trục dự án...";
						return;
					}
					if (WaVl83qeDAS == 2 && v6El8Zs6bP4.HasValue)
					{
						DraftPoint loI0k5lg2Z3RJo5lEPGj_ = canvasPointerEventArgs_0.Snap?.Point ?? canvasPointerEventArgs_0.WorldPoint;
						if (Session.Document.CJqlgHN2OXp(ActiveLevelId, out var a1pAeylq2gKgmJQGorCV_) && pZbl8IGCprq.TryGetValue(a1pAeylq2gKgmJQGorCV_.Name, out CadUnderlayData value) && value != null)
						{
							value.FY4ltMGeJdp(v6El8Zs6bP4.Value, loI0k5lg2Z3RJo5lEPGj_);
							UfEl8TfdmFt = false;
							WaVl83qeDAS = 0;
							v6El8Zs6bP4 = null;
							ActiveTool = "Chọn";
							JmolfhMMIkd($"Đã căn mốc mặt bằng CAD cho {a1pAeylq2gKgmJQGorCV_.Name}: ΔX = {value.OffsetX:F0} mm, ΔY = {value.OffsetY:F0} mm.");
							NL0lf4hvXlG("CadScopeStatusSummary");
							NL0lf4hvXlG("CadOffsetX");
							NL0lf4hvXlG("CadOffsetY");
							return;
						}
					}
				}
				if (G2BlWFJgDpC.ActiveTool != CanvasToolKind.Select)
				{
					bool flag = G2BlWFJgDpC.E8hlYsEicZK(canvasPointerEventArgs_0.WorldPoint);
					PreviewPrimitive = G2BlWFJgDpC.Preview;
					StatusText = G2BlWFJgDpC.Status;
					NL0lf4hvXlG("CommandStartWorld");
					NL0lf4hvXlG("IsMeasureTool");
					NL0lf4hvXlG("ManualMeasureSegments");
					zdolfrCTyVQ();
					if (flag)
					{
						JmolfhMMIkd(G2BlWFJgDpC.Status);
					}
					return;
				}
				if (canvasPointerEventArgs_0.Hit == null || !Visibility.IsVisible(canvasPointerEventArgs_0.Hit.Primitive.Kind))
				{
					if (!bool_21)
					{
						Session.Selection.Clear();
						nogl88eFoTa = null;
						I1Rl85CKTML.Clear();
						SelectedCadEntities = null;
						SelectedCadEntity = null;
					}
					StatusText = $"X: {canvasPointerEventArgs_0.WorldPoint.X:0} mm  Y: {canvasPointerEventArgs_0.WorldPoint.Y:0} mm";
				}
				else
				{
					DraftEntityId id = canvasPointerEventArgs_0.Hit.Primitive.Id;
					if (bool_21)
					{
						Session.Selection.Toggle(id);
					}
					else
					{
						Session.Selection.Uk2ldbR52nO(id);
					}
					StatusText = "Đã chọn " + wZQlfoDJK7v(canvasPointerEventArgs_0.Hit.Primitive.Kind);
				}
				zdolfrCTyVQ();
			}
			else
			{
				PushBasePoint = canvasPointerEventArgs_0.Snap?.Point ?? canvasPointerEventArgs_0.WorldPoint;
				Gm2l7LIo6dv = false;
				ActiveTool = "Chọn";
				StatusText = $"Đã chọn mốc nguồn CAD ({PushBasePoint.Value.X:F0}, {PushBasePoint.Value.Y:F0}). Hãy chọn Tầng đích và bấm [Đẩy Lên Tầng].";
			}
			return;
		}
		throw new ArgumentNullException("args");
	}

	public void GIbl03g4XG9(SelectionRectangleEventArgs selectionRectangleEventArgs_0)
	{
		if (!W6xl8c6PnXh || !Session.Document.CJqlgHN2OXp(ActiveLevelId, out var a1pAeylq2gKgmJQGorCV_) || !pZbl8IGCprq.TryGetValue(a1pAeylq2gKgmJQGorCV_.Name, out CadUnderlayData value) || value == null)
		{
			nogl88eFoTa = selectionRectangleEventArgs_0.Bounds;
			CadUnderlayData cadUnderlayData2 = hdvlfBfaYJx();
			if (cadUnderlayData2 == null || !cadUnderlayData2.HasContent)
			{
				I1Rl85CKTML.Clear();
				SelectedCadEntities = null;
			}
			else
			{
				DraftBounds b = selectionRectangleEventArgs_0.Bounds;
				HashSet<string> PutJhMq2DZ2 = new HashSet<string>(from l in cadUnderlayData2.Layers
					where !l.IsVisible
					select l.Name, StringComparer.OrdinalIgnoreCase);
				I1Rl85CKTML = cadUnderlayData2.Entities.Where((CadEntity e) =>
				{
					if (PutJhMq2DZ2.Contains(e.LayerName))
					{
						return false;
					}
					if (!selectionRectangleEventArgs_0.Crossing)
					{
						if (!(e.MinX < b.MinX) && e.MaxX <= b.MaxX && e.MinY >= b.MinY)
						{
							return e.MaxY <= b.MaxY;
						}
						return false;
					}
					return e.MinX <= b.MaxX && !(e.MaxX < b.MinX) && e.MinY <= b.MaxY && e.MaxY >= b.MinY;
				}).ToList();
				SelectedCadEntities = ((I1Rl85CKTML.Count <= 0) ? null : I1Rl85CKTML.ToList());
				if (I1Rl85CKTML.Count > 0)
				{
					string AF1JhmFZrBv = (from e in I1Rl85CKTML
						group e by e.LayerName into g
						orderby g.Count() descending
						select g).FirstOrDefault()?.Key;
					if (!string.IsNullOrEmpty(AF1JhmFZrBv))
					{
						TownhouseFastModelCadLayerItem townhouseFastModelCadLayerItem2 = CadLayers.FirstOrDefault((TownhouseFastModelCadLayerItem l) => string.Equals(l.Name, AF1JhmFZrBv, StringComparison.OrdinalIgnoreCase));
						if (townhouseFastModelCadLayerItem2 != null)
						{
							SelectedCadLayer = townhouseFastModelCadLayerItem2;
						}
					}
				}
			}
			if (!selectionRectangleEventArgs_0.ExtendSelection)
			{
				Session.Selection.Clear();
			}
			IEnumerable<CanvasPrimitive> source = from primitive in Scene.Primitives
				where Visibility.IsVisible(primitive.Kind)
				where selectionRectangleEventArgs_0.Crossing ? primitive.Bounds.xXhlA2yNUp5(selectionRectangleEventArgs_0.Bounds) : Contains(selectionRectangleEventArgs_0.Bounds, primitive.Bounds)
				select primitive;
			Session.Selection.r3oldvErhoq(source.Select((CanvasPrimitive item) => item.Id));
			if (SelectedCount <= 0)
			{
				if (I1Rl85CKTML.Count > 0)
				{
					StatusText = $"Đã quét chọn {I1Rl85CKTML.Count} nét CAD trong vùng. (Bấm Dựng Trục / Dựng Cột / Dựng Dầm để sinh mô hình)";
				}
			}
			else
			{
				StatusText = ((!selectionRectangleEventArgs_0.Crossing) ? $"Đã chọn trong vùng {SelectedCount} đối tượng kết cấu." : $"Đã chọn giao cắt {SelectedCount} đối tượng kết cấu.");
			}
			zdolfrCTyVQ();
		}
		else
		{
			value.AqLltejePas(selectionRectangleEventArgs_0.Bounds.MinX, selectionRectangleEventArgs_0.Bounds.MaxX, selectionRectangleEventArgs_0.Bounds.MinY, selectionRectangleEventArgs_0.Bounds.MaxY);
			W6xl8c6PnXh = false;
			ActiveTool = "Chọn";
			JmolfhMMIkd($"Đã gán khung quét mặt bằng cho {a1pAeylq2gKgmJQGorCV_.Name} ({value.TotalCount} đối tượng).");
			NL0lf4hvXlG("CadScopeStatusSummary");
		}
	}

	public void V8Sl0ZNDq48(VertexDragEventArgs evxybvlK35R9Dsj9dwk6_0)
	{
		if (!Session.Document.boXlgCnG9Rl(evxybvlK35R9Dsj9dwk6_0.EntityId, out var yt13eglalaLmuXREb6Na_))
		{
			if (!Session.Document.imglgUvROSb(evxybvlK35R9Dsj9dwk6_0.EntityId, out var qctkcFlqWSLUZOg3NJGY_))
			{
				DraftBoundary siteBoundary = Session.Document.SiteBoundary;
				if (siteBoundary != null && siteBoundary.Id == evxybvlK35R9Dsj9dwk6_0.EntityId && evxybvlK35R9Dsj9dwk6_0.VertexIndex >= 0 && evxybvlK35R9Dsj9dwk6_0.VertexIndex < siteBoundary.Polygon.Vertices.Count)
				{
					List<DraftPoint> list = siteBoundary.Polygon.Vertices.ToList();
					list[evxybvlK35R9Dsj9dwk6_0.VertexIndex] = evxybvlK35R9Dsj9dwk6_0.TargetPoint;
					Session.jsllAo6DhwW(new EditSiteBoundaryCommand(new DraftBoundary(siteBoundary.Id, siteBoundary.Kind, new DraftPolygon(list))));
					JmolfhMMIkd("Đã chỉnh đỉnh ranh đất.");
				}
			}
			else
			{
				double double_ = ((qctkcFlqWSLUZOg3NJGY_.Axis != GridAxis.X) ? evxybvlK35R9Dsj9dwk6_0.TargetPoint.Y : evxybvlK35R9Dsj9dwk6_0.TargetPoint.X);
				Session.jsllAo6DhwW(new EditGridCommand(new DraftGrid(qctkcFlqWSLUZOg3NJGY_.Id, qctkcFlqWSLUZOg3NJGY_.Name, qctkcFlqWSLUZOg3NJGY_.Axis, double_)));
				JmolfhMMIkd("Đã di chuyển trục.");
			}
		}
		else
		{
			Session.jsllAo6DhwW(new EditElementCommand(ElementEditOperations.AhFldHHg2Vd(yt13eglalaLmuXREb6Na_, evxybvlK35R9Dsj9dwk6_0.VertexIndex, evxybvlK35R9Dsj9dwk6_0.TargetPoint), "Chỉnh grip"));
			JmolfhMMIkd("Đã chỉnh hình học bằng grip.");
		}
	}

	public void kHkl0PT3E3N(CanvasPointerEventArgs canvasPointerEventArgs_0)
	{
		if (G2BlWFJgDpC.ActiveTool != CanvasToolKind.Select)
		{
			Ti4l1A6eZbC = canvasPointerEventArgs_0.WorldPoint;
			G2BlWFJgDpC.nr8lYH1INfl(canvasPointerEventArgs_0.WorldPoint);
			PreviewPrimitive = G2BlWFJgDpC.Preview;
			NL0lf4hvXlG("PreviewPrimitives");
		}
	}

	public void voVl0ReBTOK()
	{
		if (Ti4l1A6eZbC.HasValue)
		{
			G2BlWFJgDpC.nr8lYH1INfl(Ti4l1A6eZbC.Value);
			PreviewPrimitive = G2BlWFJgDpC.Preview;
			NL0lf4hvXlG("PreviewPrimitives");
		}
	}

	public void s2Wl0JAN5y8()
	{
		bool flag = G2BlWFJgDpC.krllYUhGqPR();
		PreviewPrimitive = G2BlWFJgDpC.Preview;
		StatusText = G2BlWFJgDpC.Status;
		NL0lf4hvXlG("CommandStartWorld");
		if (flag)
		{
			JmolfhMMIkd(G2BlWFJgDpC.Status);
		}
	}

	public void Ok2l0Du9iBj()
	{
		if (!W6xl8c6PnXh && !UfEl8TfdmFt)
		{
			if (!G2BlWFJgDpC.IsDrawing)
			{
				if (ActiveTool != "Chọn")
				{
					ActiveTool = "Chọn";
				}
			}
			else
			{
				G2BlWFJgDpC.Cancel();
				PreviewPrimitive = null;
				StatusText = G2BlWFJgDpC.Status;
				NL0lf4hvXlG("CommandStartWorld");
				voVl0ReBTOK();
			}
		}
		else
		{
			W6xl8c6PnXh = false;
			UfEl8TfdmFt = false;
			WaVl83qeDAS = 0;
			v6El8Zs6bP4 = null;
			ActiveTool = "Chọn";
			StatusText = "Đã hủy thao tác CAD.";
			JmolfhMMIkd("Đã hủy thao tác.");
		}
	}

	public void aIul0bFBfVh(DraftLevelId cg7MEClqRoP1PRRXRqF0_1)
	{
		if (!Session.Document.CJqlgHN2OXp(cg7MEClqRoP1PRRXRqF0_1, out var a1pAeylq2gKgmJQGorCV_))
		{
			return;
		}
		ActiveLevelId = cg7MEClqRoP1PRRXRqF0_1;
		G2BlWFJgDpC.WAOlYVTBTTa(cg7MEClqRoP1PRRXRqF0_1);
		Session.Selection.Clear();
		if (!pZbl8IGCprq.ContainsKey(a1pAeylq2gKgmJQGorCV_.Name) && pZbl8IGCprq.Count > 0)
		{
			CadUnderlayData cadUnderlayData2 = pZbl8IGCprq.Values.FirstOrDefault();
			if (cadUnderlayData2 != null)
			{
				pZbl8IGCprq[a1pAeylq2gKgmJQGorCV_.Name] = cadUnderlayData2.FRWltxxRiIP(a1pAeylq2gKgmJQGorCV_.Name);
			}
		}
		Scene = eWZlfGw67Dn();
		StatusText = "Đang xem " + a1pAeylq2gKgmJQGorCV_.Name;
		csYlf6HM5eh();
		zdolfrCTyVQ();
		NL0lf4hvXlG("DrawColumnBaseLevel");
		NL0lf4hvXlG("DrawColumnTopLevel");
		NL0lf4hvXlG("DrawColumnBaseLevelName");
		NL0lf4hvXlG("DrawColumnTopLevelName");
		voVl0ReBTOK();
	}

	private void eK6l0v0LK10()
	{
		double double_ = ((Levels.Count == 0) ? 0.0 : (Levels.Max((DraftLevel item) => item.ElevationMm) + 3600.0));
		int num = Levels.Count + 1;
		string plaJhNHqlPb;
		do
		{
			plaJhNHqlPb = $"Tầng {num++}";
		}
		while (Levels.Any((DraftLevel item) => string.Equals(item.Name, plaJhNHqlPb, StringComparison.OrdinalIgnoreCase)));
		DraftLevel draftLevel2 = new DraftLevel(DraftLevelId.tkClqDctpf7(), plaJhNHqlPb, double_);
		Session.jsllAo6DhwW(new AddLevelCommand(draftLevel2));
		ActiveLevelId = draftLevel2.Id;
		jIulfQyhcXW("Đã thêm tầng mới.");
	}

	private void OJ2l0BVdtNb()
	{
		DraftLevel a1pAeylq2gKgmJQGorCV_ = new DraftLevel(ActiveLevelId, LevelName, LevelElevationMm);
		Session.jsllAo6DhwW(new EditLevelCommand(a1pAeylq2gKgmJQGorCV_));
		jIulfQyhcXW("Đã cập nhật tầng.");
	}

	private void NNbl0G8HyLF()
	{
		if (CanDeleteLevel)
		{
			Session.jsllAo6DhwW(new DeleteLevelCommand(ActiveLevelId));
			ActiveLevelId = Levels.OrderBy((DraftLevel draftLevel_3) => Math.Abs(draftLevel_3.ElevationMm - LevelElevationMm)).First().Id;
			jIulfQyhcXW("Đã xóa tầng trống.");
		}
	}

	private void DNCl0haayd3(int int_3)
	{
		DraftLevel FseJh3DSOrx = SelectedLevel;
		DraftLevel draftLevel2 = ((int_3 <= 0) ? (from item in Levels
			where item.ElevationMm < FseJh3DSOrx.ElevationMm
			orderby item.ElevationMm descending
			select item).FirstOrDefault() : (from item in Levels
			where item.ElevationMm > FseJh3DSOrx.ElevationMm
			orderby item.ElevationMm
			select item).FirstOrDefault());
		if (draftLevel2 != null)
		{
			Session.jsllAo6DhwW(new CompositeDraftCommand("Đổi thứ tự tầng", new IDraftCommand[2]
			{
				new EditLevelCommand(new DraftLevel(FseJh3DSOrx.Id, FseJh3DSOrx.Name, draftLevel2.ElevationMm)),
				new EditLevelCommand(new DraftLevel(draftLevel2.Id, draftLevel2.Name, FseJh3DSOrx.ElevationMm))
			}));
			jIulfQyhcXW((int_3 <= 0) ? "Đã đưa tầng xuống." : "Đã đưa tầng lên.");
		}
	}

	private void P4Hl0wEuncj()
	{
		List<StructuralElement> list = ((SelectionIds.Count > 0) ? (from draftEntityId_0 in SelectionIds
			select (!Session.Document.boXlgCnG9Rl(draftEntityId_0, out var yt13eglalaLmuXREb6Na_)) ? null : yt13eglalaLmuXREb6Na_ into e
			where e != null
			select e).Cast<StructuralElement>().ToList() : Session.Document.Elements.Where((StructuralElement structuralElement_0) => structuralElement_0.LevelId == ActiveLevelId).ToList());
		if (list.Count != 0)
		{
			List<DraftLevel> source = Levels.OrderBy((DraftLevel l) => l.ElevationMm).ToList();
			List<IDraftCommand> list2 = new List<IDraftCommand>();
			List<DraftEntityId> list3 = new List<DraftEntityId>();
			foreach (IGrouping<DraftLevelId, StructuralElement> item2 in (from e in list
				group e by e.LevelId).ToList())
			{
				DraftLevelId key = item2.Key;
				if (!Session.Document.CJqlgHN2OXp(key, out var IWaJhPR5OCk))
				{
					continue;
				}
				DraftLevel draftLevel2 = source.FirstOrDefault((DraftLevel l) => l.ElevationMm > IWaJhPR5OCk.ElevationMm);
				if (draftLevel2 != null)
				{
					List<DraftEntityId> ienumerable_ = item2.Select((StructuralElement e) => e.Id).ToList();
					IDraftCommand item = ElementEditOperations.uuMldmqFsYL(Session.Document, ienumerable_, new DraftLevelId[1] { draftLevel2.Id }, out IReadOnlyList<DraftEntityId> ireadOnlyList_);
					list2.Add(item);
					list3.AddRange(ireadOnlyList_);
				}
			}
			if (list2.Count == 0)
			{
				StatusText = "Các cấu kiện đã ở tầng cao nhất, không có tầng trên để copy.";
				return;
			}
			if (list2.Count != 1)
			{
				Session.jsllAo6DhwW(new CompositeDraftCommand("Copy cấu kiện sang tầng trên", list2));
			}
			else
			{
				Session.jsllAo6DhwW(list2[0]);
			}
			DraftLevel draftLevel3 = source.FirstOrDefault((DraftLevel draftLevel_3) => draftLevel_3.ElevationMm > SelectedLevel.ElevationMm);
			if (draftLevel3 != null)
			{
				ActiveLevelId = draftLevel3.Id;
				G2BlWFJgDpC.WAOlYVTBTTa(draftLevel3.Id);
			}
			Session.Selection.Clear();
			Session.Selection.r3oldvErhoq(list3);
			jIulfQyhcXW($"Đã copy {list3.Count} cấu kiện lên tầng trên.");
			JmolfhMMIkd($"Đã chuyển sang {SelectedLevel.Name} với {list3.Count} cấu kiện vừa copy.");
		}
		else
		{
			StatusText = "Không có cấu kiện nào ở tầng hiện tại để copy.";
		}
	}

	private void FH7l0Q66Icr()
	{
		List<StructuralElement> list = ((SelectionIds.Count > 0) ? (from draftEntityId_0 in SelectionIds
			select Session.Document.boXlgCnG9Rl(draftEntityId_0, out var yt13eglalaLmuXREb6Na_) ? yt13eglalaLmuXREb6Na_ : null into e
			where e != null
			select e).Cast<StructuralElement>().ToList() : Session.Document.Elements.Where((StructuralElement structuralElement_0) => structuralElement_0.LevelId == ActiveLevelId).ToList());
		if (list.Count == 0)
		{
			StatusText = "Không có cấu kiện nào ở tầng hiện tại để copy.";
			return;
		}
		if (Levels.Count <= 1)
		{
			StatusText = "Dự án chỉ có 1 tầng, không có tầng khác để copy.";
			return;
		}
		List<IDraftCommand> list2 = new List<IDraftCommand>();
		List<DraftEntityId> list3 = new List<DraftEntityId>();
		foreach (IGrouping<DraftLevelId, StructuralElement> item2 in (from e in list
			group e by e.LevelId).ToList())
		{
			DraftLevelId H2IJhJu3RPQ = item2.Key;
			List<DraftLevelId> list4 = (from draftLevel2 in Levels
				where draftLevel2.Id != H2IJhJu3RPQ
				select draftLevel2.Id).ToList();
			if (list4.Count != 0)
			{
				List<DraftEntityId> ienumerable_ = item2.Select((StructuralElement e) => e.Id).ToList();
				IDraftCommand item = ElementEditOperations.uuMldmqFsYL(Session.Document, ienumerable_, list4, out IReadOnlyList<DraftEntityId> ireadOnlyList_);
				list2.Add(item);
				list3.AddRange(ireadOnlyList_);
			}
		}
		if (list2.Count == 0)
		{
			StatusText = "Không có tầng khác để copy.";
			return;
		}
		if (list2.Count != 1)
		{
			Session.jsllAo6DhwW(new CompositeDraftCommand("Copy cấu kiện sang mọi tầng", list2));
		}
		else
		{
			Session.jsllAo6DhwW(list2[0]);
		}
		Session.Selection.Clear();
		jIulfQyhcXW($"Đã copy {list3.Count} cấu kiện sang các tầng còn lại.");
		JmolfhMMIkd($"Đã hoàn tất copy sang {Levels.Count - 1} tầng.");
	}

	private void IJJl06NvnfX()
	{
		List<DraftLevelId> list = (from item in Levels
			where !(item.ElevationMm <= SelectedLevel.ElevationMm) && Session.Document.d1HlgeZSMfa(item.Id) == null
			select item.Id).ToList();
		if (list.Count != 0)
		{
			TypicalFloorGroup typicalFloorGroup2 = new TypicalFloorGroup(TypicalGroupId.rojlqXeNGLt(), "Nhóm " + SelectedLevel.Name, ActiveLevelId, list);
			Session.jsllAo6DhwW(new CompositeDraftCommand("Tạo và đồng bộ nhóm tầng điển hình", new IDraftCommand[2]
			{
				new CreateTypicalGroupCommand(typicalFloorGroup2),
				new SyncTypicalGroupCommand(typicalFloorGroup2.Id)
			}));
			jIulfQyhcXW($"Đã tạo nhóm tầng điển hình cho {list.Count} tầng.");
		}
	}

	private void U5dl0rq6Tay()
	{
		TypicalFloorGroup currentTypicalGroup = CurrentTypicalGroup;
		if (currentTypicalGroup != null)
		{
			Session.jsllAo6DhwW(new SyncTypicalGroupCommand(currentTypicalGroup.Id));
			Session.Selection.Clear();
			jIulfQyhcXW($"Đã đồng bộ {currentTypicalGroup.MemberLevelIds.Count} tầng từ tầng mẫu.");
		}
	}

	private void KK1l0X808xB()
	{
		TypicalFloorGroup currentTypicalGroup = CurrentTypicalGroup;
		if (currentTypicalGroup != null && !(currentTypicalGroup.TemplateLevelId == ActiveLevelId))
		{
			List<DraftLevelId> list = currentTypicalGroup.MemberLevelIds.Where((DraftLevelId cg7MEClqRoP1PRRXRqF0_1) => cg7MEClqRoP1PRRXRqF0_1 != ActiveLevelId).ToList();
			IDraftCommand iDraftCommand3;
			if (list.Count != 0)
			{
				IDraftCommand iDraftCommand2 = new DetachTypicalLevelCommand(new TypicalFloorGroup(currentTypicalGroup.Id, currentTypicalGroup.Name, currentTypicalGroup.TemplateLevelId, list));
				iDraftCommand3 = iDraftCommand2;
			}
			else
			{
				IDraftCommand iDraftCommand2 = new DeleteTypicalGroupCommand(currentTypicalGroup.Id);
				iDraftCommand3 = iDraftCommand2;
			}
			IDraftCommand pP3YGlMn5lKjsLpj6hNA_ = iDraftCommand3;
			Session.jsllAo6DhwW(pP3YGlMn5lKjsLpj6hNA_);
			jIulfQyhcXW("Đã tách tầng khỏi nhóm điển hình.");
		}
	}

	private void x9gl00Aixr7(Action action_1)
	{
		try
		{
			action_1();
		}
		catch (InvalidOperationException ex)
		{
			StatusText = ex.Message;
		}
	}

	private void Vsol02cguMO()
	{
		SectionProfile sectionProfile2 = SelectedAutoColumnSection ?? Session.Document.Sections.First((SectionProfile item) => item.Supports(StructuralElementCategory.Column));
		List<DraftEntityId> list = SelectionIds.Where((DraftEntityId draftEntityId_0) => Session.Document.imglgUvROSb(draftEntityId_0, out var _)).ToList();
		Session.jsllAo6DhwW(v01lWqdAZ6X.eA5MsIhbrGa(Session.Document, ActiveLevelId, sectionProfile2.Id, (list.Count != 0) ? list : null));
		JmolfhMMIkd("Đã tạo cột (" + sectionProfile2.Name + ") tại các giao trục còn thiếu.");
	}

	private void M6Jl0frKdqa()
	{
		SectionProfile sectionProfile2 = SelectedAutoBeamSection ?? Session.Document.Sections.First((SectionProfile item) => item.Supports(StructuralElementCategory.Beam));
		List<DraftEntityId> list = SelectionIds.Where((DraftEntityId draftEntityId_0) => Session.Document.imglgUvROSb(draftEntityId_0, out var _)).ToList();
		Session.jsllAo6DhwW(v01lWqdAZ6X.lL5MsyRqEXl(Session.Document, ActiveLevelId, sectionProfile2.Id, (list.Count == 0) ? null : list));
		JmolfhMMIkd("Đã tạo dầm (" + sectionProfile2.Name + ") trên các nhánh trục còn thiếu.");
	}

	private void TsUl0IcjB6i()
	{
		X3plWgg5Igo = v01lWqdAZ6X.zwCMsW74eS1(Session.Document, ActiveLevelId);
		StatusText = SlabProposalSummary;
		NL0lf4hvXlG("SlabProposalCount");
		NL0lf4hvXlG("SlabProposalSummary");
		CommandManager.InvalidateRequerySuggested();
	}

	public void DArl0yfmj0s()
	{
		List<DraftLevel> list = (AutoGenerateAllLevels ? Session.Document.Levels.OrderBy((DraftLevel l) => l.ElevationMm).ToList() : Session.Document.Levels.Where((DraftLevel draftLevel_3) => draftLevel_3.Id == ActiveLevelId).ToList());
		SectionProfile sectionProfile2 = SelectedAutoSlabSection;
		if ((sectionProfile2 == null || !sectionProfile2.Supports(StructuralElementCategory.Slab)) && !string.IsNullOrWhiteSpace(SelectedDefaultFloorType))
		{
			sectionProfile2 = Session.Document.Sections.FirstOrDefault((SectionProfile sectionProfile_2) =>
			{
				if (!sectionProfile_2.Supports(StructuralElementCategory.Slab))
				{
					return false;
				}
				if (sectionProfile_2.Name.Equals(SelectedDefaultFloorType, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
				return !string.IsNullOrWhiteSpace(sectionProfile_2.FamilyName) && sectionProfile_2.FamilyName.Equals(SelectedDefaultFloorType, StringComparison.OrdinalIgnoreCase);
			});
		}
		if (sectionProfile2 == null)
		{
			double num = ((AutoSlabThicknessMm < 30.0) ? 100.0 : AutoSlabThicknessMm);
			sectionProfile2 = new SectionProfile(name: (!string.IsNullOrWhiteSpace(SelectedDefaultFloorType)) ? SelectedDefaultFloorType : $"S{num:0}", draftSectionId_1: DraftSectionId.vGflqhjadgl(), sectionShape_1: SectionShape.Layered, sectionProfileUsage_1: SectionProfileUsage.Slab, double_3: 0.0, double_4: 0.0, double_5: num, string_3: null, string_4: SelectedDefaultFloorType);
			Session.Document.RROlqzT9USG(sectionProfile2);
			bPyl0HjiVlV();
		}
		List<IDraftCommand> list2 = new List<IDraftCommand>();
		int num2 = 0;
		foreach (DraftLevel item in list)
		{
			IReadOnlyList<SlabProposal> readOnlyList = v01lWqdAZ6X.zwCMsW74eS1(Session.Document, item.Id);
			if (readOnlyList.Count <= 0)
			{
				continue;
			}
			foreach (SlabProposal item2 in readOnlyList)
			{
				list2.Add(new AddElementCommand(new SlabElement(DraftEntityId.tUjlq3yy5Z6(), item.Id, sectionProfile2.Id, item2.Boundary), "Tạo sàn " + sectionProfile2.Name));
				num2++;
			}
		}
		if (list2.Count <= 0)
		{
			StatusText = "Không tìm thấy ô sàn khép kín mới nào từ hệ dầm/tường (hoặc các ô sàn đã được tạo đủ).";
			return;
		}
		Session.jsllAo6DhwW(new CompositeDraftCommand("Tự động dựng sàn từ lưới dầm", list2));
		X3plWgg5Igo = Array.Empty<SlabProposal>();
		NL0lf4hvXlG("SlabProposalCount");
		NL0lf4hvXlG("SlabProposalSummary");
		JmolfhMMIkd($"Đã tự động nhận diện và tạo thành công {num2} ô sàn ({sectionProfile2.Name} dày {sectionProfile2.ThicknessMm:0}mm).");
	}

	private void O1Kl0SnF2pd()
	{
		SectionProfile sectionProfile2 = SelectedAutoSlabSection ?? Session.Document.Sections.First((SectionProfile item) => item.Supports(StructuralElementCategory.Slab));
		Session.jsllAo6DhwW(v01lWqdAZ6X.yuAMsgoQ19t(ActiveLevelId, sectionProfile2.Id, X3plWgg5Igo));
		int count = X3plWgg5Igo.Count;
		X3plWgg5Igo = Array.Empty<SlabProposal>();
		NL0lf4hvXlG("SlabProposalCount");
		NL0lf4hvXlG("SlabProposalSummary");
		JmolfhMMIkd($"Đã tạo {count} sàn ({sectionProfile2.Name}) từ đề xuất.");
	}

	private void PeBl0WtwGKp()
	{
		SectionProfile sectionProfile2 = SelectedAutoFoundationSection ?? Session.Document.Sections.First((SectionProfile item) => item.Supports(StructuralElementCategory.Foundation));
		List<DraftEntityId> list = SelectionIds.Where((DraftEntityId draftEntityId_0) => Session.Document.boXlgCnG9Rl(draftEntityId_0, out var yt13eglalaLmuXREb6Na_) && yt13eglalaLmuXREb6Na_ is ColumnElement).ToList();
		Session.jsllAo6DhwW(v01lWqdAZ6X.dsuMsastohS(Session.Document, ActiveLevelId, sectionProfile2.Id, (list.Count == 0) ? null : list));
		JmolfhMMIkd("Đã tạo móng (" + sectionProfile2.Name + ") tại các cột còn thiếu.");
	}

	private void eMGl08Zei1f()
	{
		Session.jsllAo6DhwW(v01lWqdAZ6X.GbgMsKpw5cC(Session.Document, SelectionIds));
		JmolfhMMIkd("Đã căn mặt ngoài cấu kiện theo ranh gần nhất.");
	}

	private void Pcel05Va3bJ()
	{
		WfAlWKTaOBI = fRHlWabW4sC.mhFMnD5MQKN(Session.Document);
		PreflightIssues.Clear();
		if (WfAlWKTaOBI?.Items != null)
		{
			foreach (CommitPreviewItem item in WfAlWKTaOBI.Items.Where((CommitPreviewItem i) => i.IsError || i.IsWarning))
			{
				PreflightIssues.Add(item);
			}
		}
		IsPreflightDrawerOpen = PreflightIssues.Any((CommitPreviewItem i) => i.IsError);
		StatusText = WfAlWKTaOBI.Summary;
		NL0lf4hvXlG("PreflightSummary");
		NL0lf4hvXlG("CanCommit");
		NL0lf4hvXlG("HasPreflightIssues");
		NL0lf4hvXlG("IsPreflightDrawerOpen");
		NL0lf4hvXlG("PreflightErrorCount");
		NL0lf4hvXlG("PreflightWarningCount");
	}

	public void VnDl0uKxGMg(CommitPreviewItem? commitPreviewItem_0)
	{
		if (commitPreviewItem_0 != null)
		{
			if (commitPreviewItem_0.LevelId.HasValue && commitPreviewItem_0.LevelId.Value != ActiveLevelId)
			{
				aIul0bFBfVh(commitPreviewItem_0.LevelId.Value);
			}
			if (commitPreviewItem_0.EntityId.HasValue && !commitPreviewItem_0.EntityId.Value.IsEmpty)
			{
				Session.Selection.Uk2ldbR52nO(commitPreviewItem_0.EntityId.Value);
				zdolfrCTyVQ();
				JmolfhMMIkd("Đã chọn cấu kiện: " + commitPreviewItem_0.Message);
			}
		}
	}

	public void CMQl01Z9rNM()
	{
		SectionProfile sectionProfile2 = ColumnSections.FirstOrDefault() ?? ProjectSections.FirstOrDefault((SectionProfile s) => s.Supports(StructuralElementCategory.Column));
		SectionProfile sectionProfile3 = BeamSections.FirstOrDefault() ?? ProjectSections.FirstOrDefault((SectionProfile s) => s.Supports(StructuralElementCategory.Beam));
		SectionProfile sectionProfile4 = FoundationSections.FirstOrDefault() ?? ProjectSections.FirstOrDefault((SectionProfile s) => s.Supports(StructuralElementCategory.Foundation));
		SectionProfile sectionProfile5 = SlabSections.FirstOrDefault() ?? ProjectSections.FirstOrDefault((SectionProfile s) => s.Supports(StructuralElementCategory.Slab));
		SectionProfile sectionProfile6 = ProjectSections.FirstOrDefault((SectionProfile s) => s.Supports(StructuralElementCategory.Wall));
		List<IDraftCommand> list = new List<IDraftCommand>();
		IEnumerable<IGrouping<string, StructuralElement>> enumerable = from g in Session.Document.Elements.GroupBy((StructuralElement structuralElement2) =>
			{
				string value = ((!(structuralElement2 is ColumnElement columnElement3)) ? ((structuralElement2 is FoundationElement qUqIEFlaWSHBMmuC8lt3) ? MjClW8drh1J(qUqIEFlaWSHBMmuC8lt3.Location) : ((!(structuralElement2 is BeamElement beamElement)) ? ((structuralElement2 is WallElement { CenterLine: var centerLine } wallElement) ? ((string.CompareOrdinal(MjClW8drh1J(centerLine.Start), MjClW8drh1J(wallElement.CenterLine.End)) <= 0) ? (MjClW8drh1J(wallElement.CenterLine.Start) + ";" + MjClW8drh1J(wallElement.CenterLine.End)) : (MjClW8drh1J(wallElement.CenterLine.End) + ";" + MjClW8drh1J(wallElement.CenterLine.Start))) : ((!(structuralElement2 is SlabElement slabElement)) ? ((!(structuralElement2 is SlabOpeningElement slabOpeningElement)) ? structuralElement2.Id.ToString() : string.Join(";", slabOpeningElement.Boundary.Vertices.Select((DraftPoint draftPoint_0) => Math.Round(draftPoint_0.X, 1).ToString(CultureInfo.InvariantCulture) + "," + Math.Round(draftPoint_0.Y, 1).ToString(CultureInfo.InvariantCulture)))) : string.Join(";", slabElement.Boundary.Vertices.Select((DraftPoint draftPoint_0) => Math.Round(draftPoint_0.X, 1).ToString(CultureInfo.InvariantCulture) + "," + Math.Round(draftPoint_0.Y, 1).ToString(CultureInfo.InvariantCulture))))) : ((beamElement.IsArc && beamElement.Arc.HasValue) ? $"{MjClW8drh1J(beamElement.Arc.Value.Start)};{MjClW8drh1J(beamElement.Arc.Value.Mid)};{MjClW8drh1J(beamElement.Arc.Value.End)}" : ((string.CompareOrdinal(MjClW8drh1J(beamElement.CenterLine.Start), MjClW8drh1J(beamElement.CenterLine.End)) <= 0) ? (MjClW8drh1J(beamElement.CenterLine.Start) + ";" + MjClW8drh1J(beamElement.CenterLine.End)) : (MjClW8drh1J(beamElement.CenterLine.End) + ";" + MjClW8drh1J(beamElement.CenterLine.Start)))))) : MjClW8drh1J(columnElement3.Location));
				return $"{structuralElement2.LevelId}|{structuralElement2.Category}|{value}";
			})
			where g.Count() > 1
			select g;
		int num = 0;
		foreach (IGrouping<string, StructuralElement> item in enumerable)
		{
			foreach (StructuralElement item2 in item.Skip(1))
			{
				list.Add(new DeleteElementCommand(item2.Id, "Xóa cấu kiện trùng"));
				num++;
			}
		}
		IEnumerable<IGrouping<DraftLevelId, ColumnElement>> enumerable2 = from c in Session.Document.Elements.OfType<ColumnElement>()
			group c by c.LevelId;
		HashSet<DraftEntityId> hashSet = new HashSet<DraftEntityId>();
		foreach (IGrouping<DraftLevelId, ColumnElement> item3 in enumerable2)
		{
			List<ColumnElement> list2 = item3.ToList();
			for (int num2 = 0; num2 < list2.Count; num2++)
			{
				if (hashSet.Contains(list2[num2].Id))
				{
					continue;
				}
				ColumnElement columnElement = list2[num2];
				Session.Document.CKklgLXWDhO(columnElement.SectionProfileId ?? DraftSectionId.GHxlqw7aN2Z, out var pRHT0GlqVLOP9ZMEH8dQ_);
				double num3 = ((pRHT0GlqVLOP9ZMEH8dQ_ != null && !(pRHT0GlqVLOP9ZMEH8dQ_.WidthMm <= 0.0)) ? pRHT0GlqVLOP9ZMEH8dQ_.WidthMm : 220.0);
				double num4 = ((pRHT0GlqVLOP9ZMEH8dQ_ != null && !(pRHT0GlqVLOP9ZMEH8dQ_.DepthMm <= 0.0)) ? pRHT0GlqVLOP9ZMEH8dQ_.DepthMm : 220.0);
				for (int num5 = num2 + 1; num5 < list2.Count; num5++)
				{
					if (hashSet.Contains(list2[num5].Id))
					{
						continue;
					}
					ColumnElement columnElement2 = list2[num5];
					Session.Document.CKklgLXWDhO(columnElement2.SectionProfileId ?? DraftSectionId.GHxlqw7aN2Z, out var sectionProfile_2);
					double num6 = ((sectionProfile_2 != null && !(sectionProfile_2.WidthMm <= 0.0)) ? sectionProfile_2.WidthMm : 220.0);
					double num7 = ((sectionProfile_2 != null && !(sectionProfile_2.DepthMm <= 0.0)) ? sectionProfile_2.DepthMm : 220.0);
					double num8 = columnElement.Location.ED3lgIV0hQa(columnElement2.Location);
					double num9 = Math.Max(0.0, Math.Min(columnElement.Location.X + num3 * 0.5, columnElement2.Location.X + num6 * 0.5) - Math.Max(columnElement.Location.X - num3 * 0.5, columnElement2.Location.X - num6 * 0.5));
					double num10 = Math.Max(0.0, Math.Min(columnElement.Location.Y + num4 * 0.5, columnElement2.Location.Y + num7 * 0.5) - Math.Max(columnElement.Location.Y - num4 * 0.5, columnElement2.Location.Y - num7 * 0.5));
					if (!(num8 > 150.0) || (num9 >= 60.0 && !(num10 < 60.0) && num9 * num10 >= 0.2 * Math.Min(num3 * num4, num6 * num7)))
					{
						if (!(num3 * num4 >= num6 * num7))
						{
							list.Add(new DeleteElementCommand(columnElement.Id, "Xóa cột bị overlap"));
							hashSet.Add(columnElement.Id);
							num++;
							break;
						}
						list.Add(new DeleteElementCommand(columnElement2.Id, "Xóa cột bị overlap"));
						hashSet.Add(columnElement2.Id);
						num++;
					}
				}
			}
		}
		int num11 = 0;
		foreach (StructuralElement element in Session.Document.Elements)
		{
			if (element.Category != StructuralElementCategory.Opening && (!element.SectionProfileId.HasValue || !Session.Document.CKklgLXWDhO(element.SectionProfileId.Value, out var sectionProfile_3)))
			{
				if (element is ColumnElement)
				{
					sectionProfile_3 = sectionProfile2;
				}
				else if (element is BeamElement)
				{
					sectionProfile_3 = sectionProfile3;
				}
				else if (element is FoundationElement)
				{
					sectionProfile_3 = sectionProfile4;
				}
				else if (element is SlabElement)
				{
					sectionProfile_3 = sectionProfile5;
				}
				else
				{
					sectionProfile_3 = ((!(element is WallElement)) ? null : sectionProfile6);
				}
				SectionProfile sectionProfile7 = sectionProfile_3;
				if (sectionProfile7 != null)
				{
					StructuralElement yt13eglalaLmuXREb6Na_ = ElementEditOperations.gnEldLo5NC9(element, sectionProfile7.Id);
					list.Add(new EditElementCommand(yt13eglalaLmuXREb6Na_, "Gán tiết diện " + sectionProfile7.Name));
					num11++;
				}
			}
		}
		if (list.Count <= 0)
		{
			Pcel05Va3bJ();
			JmolfhMMIkd("Mô hình đã chuẩn, không phát hiện lỗi trùng lặp hay thiếu tiết diện.");
			return;
		}
		Session.jsllAo6DhwW(new CompositeDraftCommand("Tự động sửa lỗi mô hình", list));
		Pcel05Va3bJ();
		List<string> list3 = new List<string>();
		if (num > 0)
		{
			list3.Add($"xóa {num} cấu kiện trùng");
		}
		if (num11 > 0)
		{
			list3.Add($"gán {num11} tiết diện");
		}
		JmolfhMMIkd("Đã " + string.Join(", ", list3) + ".");
	}

	private void VU8l07AN7mH(TownhouseRevitRequestKind townhouseRevitRequestKind_0)
	{
		if (YNGlWEkHQAB != null)
		{
			YNGlWEkHQAB(townhouseRevitRequestKind_0, new TownhouseCommitSnapshot(Session.Document, SelectedDefaultColumnFamily, SelectedDefaultBeamFamily, SelectedDefaultFoundationFamily, SelectedDefaultFloorType, SelectedDefaultWallType, EnableStructuralLevelOffset, StructuralLevelOffsetMm));
			TownhouseWorkspaceViewModel townhouseWorkspaceViewModel = this;
			string statusText;
			if (townhouseRevitRequestKind_0 == TownhouseRevitRequestKind.Preflight)
			{
				statusText = "Đang đọc dữ liệu Revit để preflight...";
			}
			else
			{
				statusText = ((townhouseRevitRequestKind_0 != TownhouseRevitRequestKind.Commit) ? "Đang đọc CAD/Revit Link..." : "Đang dựng mô hình vào Revit...");
			}
			townhouseWorkspaceViewModel.StatusText = statusText;
		}
		else
		{
			Pcel05Va3bJ();
		}
	}

	private void FLOl0Oc8h6j()
	{
		if (HnjlW492ON5 == null)
		{
			return;
		}
		try
		{
			Session.jsllAo6DhwW(new GridProposalAcceptor().DjglpBbohRU(Session.Document, HnjlW492ON5.Lines));
			HnjlW492ON5 = null;
			JmolfhMMIkd("Đã chấp nhận proposal thành grid draft.");
			NL0lf4hvXlG("ImportProposalCount");
			NL0lf4hvXlG("HasImportProposals");
			NL0lf4hvXlG("ImportProposalSummary");
		}
		catch (InvalidOperationException ex)
		{
			StatusText = ex.Message;
		}
	}

	private void Dt8l0qe6tZK()
	{
		HnjlW492ON5 = null;
		StatusText = "Đã bỏ toàn bộ proposal Link.";
		NL0lf4hvXlG("ImportProposalCount");
		NL0lf4hvXlG("HasImportProposals");
		NL0lf4hvXlG("ImportProposalSummary");
		CommandManager.InvalidateRequerySuggested();
	}

	private void vIYl0giLYjH()
	{
		try
		{
			GridLevelGenerator gridLevelGenerator = new GridLevelGenerator();
			Session.jsllAo6DhwW(gridLevelGenerator.qWxMsBQ9Kap(Session.Document, GridXSpans, GridYSpans, ReplaceExistingGrids));
			Session.Selection.Clear();
			JmolfhMMIkd("Đã tạo hệ trục tự động từ chuỗi nhịp.");
		}
		catch (InvalidOperationException ex)
		{
			StatusText = ex.Message;
		}
	}

	private void dn8l0aI1XpS()
	{
		try
		{
			GridLevelGenerator gridLevelGenerator = new GridLevelGenerator();
			Session.jsllAo6DhwW(gridLevelGenerator.BZGMsG4E4Z0(Session.Document, BaseElevationMm, LevelHeights, ReplaceExistingLevels));
			jIulfQyhcXW("Đã tạo cao trình tự động từ chiều cao tầng.");
		}
		catch (InvalidOperationException ex)
		{
			StatusText = ex.Message;
		}
	}

	private void Gkil0KoFs9e(string? string_18)
	{
		switch (string_18)
		{
		default:
			return;
		case "4x16":
			GridXSpans = "4000";
			GridYSpans = "4000x4";
			break;
		case "5x20":
			GridXSpans = "5000";
			GridYSpans = "5000x4";
			break;
		case "6x20":
			GridXSpans = "3000x2";
			GridYSpans = "5000x4";
			break;
		case "4x18":
			GridXSpans = "4000";
			GridYSpans = "4500x4";
			break;
		case "5x16":
			GridXSpans = "2500x2";
			GridYSpans = "4000x4";
			break;
		}
		vIYl0giLYjH();
	}

	private void wwgl0ExkDX0(string? string_18)
	{
		switch (string_18)
		{
		default:
			return;
		case "4tang":
			BaseElevationMm = 0.0;
			LevelHeights = "3800; 3400; 3400; 3400";
			break;
		case "2tang":
			BaseElevationMm = 0.0;
			LevelHeights = "3800; 3400";
			break;
		case "3tang":
			BaseElevationMm = 0.0;
			LevelHeights = "3800; 3400; 3400";
			break;
		case "5tang":
			BaseElevationMm = 0.0;
			LevelHeights = "3800; 3400; 3400; 3400; 3000";
			break;
		}
		dn8l0aI1XpS();
	}

	private void UtDl04caJdE(object? object_1)
	{
		if (object_1 is CanvasViewMode viewMode)
		{
			ViewMode = viewMode;
		}
		else
		{
			if (!(object_1 is string text))
			{
				return;
			}
			if (!text.Equals("Plan2D", StringComparison.OrdinalIgnoreCase) && !text.Equals("FloorPlan2D", StringComparison.OrdinalIgnoreCase) && !text.Equals("Plan", StringComparison.OrdinalIgnoreCase) && !text.Equals("2D", StringComparison.OrdinalIgnoreCase))
			{
				CanvasViewMode result;
				if (text.Equals("Elevation", StringComparison.OrdinalIgnoreCase) || text.Equals("GridElevation", StringComparison.OrdinalIgnoreCase) || text.Equals("MatDung", StringComparison.OrdinalIgnoreCase))
				{
					ViewMode = CanvasViewMode.Elevation;
				}
				else if (text.Equals("View3D", StringComparison.OrdinalIgnoreCase) || text.Equals("3D", StringComparison.OrdinalIgnoreCase))
				{
					ViewMode = CanvasViewMode.View3D;
				}
				else if (Enum.TryParse<CanvasViewMode>(text, ignoreCase: true, out result))
				{
					ViewMode = result;
				}
			}
			else
			{
				ViewMode = CanvasViewMode.Plan2D;
			}
		}
	}

	public void sbCl0oTbIZN()
	{
		XGridItems.Clear();
		YGridItems.Clear();
		List<DraftGrid> list = (from g in Session.Document.Grids
			where g.Axis == GridAxis.X
			orderby g.PositionMm
			select g).ToList();
		for (int num = 0; num < list.Count; num++)
		{
			double double_ = ((num != 0) ? Math.Round(list[num].PositionMm - list[num - 1].PositionMm) : 0.0);
			XGridItems.Add(new GridRowItem(list[num].Id, GridAxis.X, list[num].Name, double_, list[num].PositionMm, num == 0));
		}
		List<DraftGrid> list2 = (from g in Session.Document.Grids
			where g.Axis == GridAxis.Y
			orderby g.PositionMm
			select g).ToList();
		for (int num2 = 0; num2 < list2.Count; num2++)
		{
			double double_2 = ((num2 == 0) ? 0.0 : Math.Round(list2[num2].PositionMm - list2[num2 - 1].PositionMm));
			YGridItems.Add(new GridRowItem(list2[num2].Id, GridAxis.Y, list2[num2].Name, double_2, list2[num2].PositionMm, num2 == 0));
		}
	}

	private void G3Ll0kk9CWu()
	{
		double double_ = ((XGridItems.Count == 0) ? 0.0 : (XGridItems.Last().PositionMm + 4000.0));
		string string_ = (XGridItems.Count + 1).ToString();
		DraftGrid qctkcFlqWSLUZOg3NJGY_ = new DraftGrid(DraftEntityId.tUjlq3yy5Z6(), string_, GridAxis.X, double_);
		Session.jsllAo6DhwW(new AddGridCommand(qctkcFlqWSLUZOg3NJGY_));
		JmolfhMMIkd("Đã thêm trục X mới.");
	}

	private void gmfl0AcKVpJ()
	{
		double double_ = ((YGridItems.Count == 0) ? 0.0 : (YGridItems.Last().PositionMm + 4500.0));
		string string_ = ((char)(65 + YGridItems.Count % 26)).ToString();
		DraftGrid qctkcFlqWSLUZOg3NJGY_ = new DraftGrid(DraftEntityId.tUjlq3yy5Z6(), string_, GridAxis.Y, double_);
		Session.jsllAo6DhwW(new AddGridCommand(qctkcFlqWSLUZOg3NJGY_));
		JmolfhMMIkd("Đã thêm trục Y mới.");
	}

	private void vZyl0FEP2F5(GridRowItem? gridRowItem_0)
	{
		if (gridRowItem_0 != null)
		{
			Session.jsllAo6DhwW(new DeleteGridCommand(gridRowItem_0.Id));
			JmolfhMMIkd("Đã xóa trục " + gridRowItem_0.Name + ".");
		}
	}

	private void w0Al0YHh79D()
	{
		List<DeleteGridCommand> list = Session.Document.Grids.Select((DraftGrid g) => new DeleteGridCommand(g.Id)).ToList();
		if (list.Count == 0)
		{
			StatusText = "Hiện không có lưới trục nào.";
			return;
		}
		Session.jsllAo6DhwW(new CompositeDraftCommand("Xóa toàn bộ lưới trục", list));
		sbCl0oTbIZN();
		YXSlXAXIDGb();
		JmolfhMMIkd("Đã xóa toàn bộ lưới trục.");
	}

	private void gfRl0dEe45s()
	{
		List<IDraftCommand> list = new List<IDraftCommand>();
		double num = 0.0;
		for (int i = 0; i < XGridItems.Count; i++)
		{
			GridRowItem gridRowItem = XGridItems[i];
			if (i > 0)
			{
				num += gridRowItem.SpacingMm;
			}
			gridRowItem.PositionMm = num;
			list.Add(new DeleteGridCommand(gridRowItem.Id));
			list.Add(new AddGridCommand(new DraftGrid(gridRowItem.Id, gridRowItem.Name, GridAxis.X, num)));
		}
		double num2 = 0.0;
		for (int j = 0; j < YGridItems.Count; j++)
		{
			GridRowItem gridRowItem2 = YGridItems[j];
			if (j > 0)
			{
				num2 += gridRowItem2.SpacingMm;
			}
			gridRowItem2.PositionMm = num2;
			list.Add(new DeleteGridCommand(gridRowItem2.Id));
			list.Add(new AddGridCommand(new DraftGrid(gridRowItem2.Id, gridRowItem2.Name, GridAxis.Y, num2)));
		}
		Session.jsllAo6DhwW(new CompositeDraftCommand("Cập nhật hệ trục từ bảng", list));
		JmolfhMMIkd("Đã cập nhật hệ trục từ bảng chi tiết.");
	}

	public void ln5l0pMI33d()
	{
		K8Al1tKnd5o = true;
		try
		{
			LevelItems.Clear();
			List<DraftLevel> list = Session.Document.Levels.OrderBy((DraftLevel l) => l.ElevationMm).ToList();
			for (int num = 0; num < list.Count; num++)
			{
				double double_ = ((num == 0) ? 0.0 : Math.Round(list[num].ElevationMm - list[num - 1].ElevationMm));
				bool bool_ = list[num].Id == ActiveLevelId;
				TownhouseFastModelLevelRowItem townhouseFastModelLevelRowItem2 = new TownhouseFastModelLevelRowItem(list[num].Id, list[num].Name, double_, list[num].ElevationMm, num == 0, bool_);
				townhouseFastModelLevelRowItem2.OnPropertyChangedCallback = NqLl0tkdHGM;
				LevelItems.Add(townhouseFastModelLevelRowItem2);
			}
			NL0lf4hvXlG("LevelSummaryText");
		}
		finally
		{
			K8Al1tKnd5o = false;
		}
	}

	private void NqLl0tkdHGM(TownhouseFastModelLevelRowItem townhouseFastModelLevelRowItem_0, string string_18)
	{
		if (K8Al1tKnd5o)
		{
			return;
		}
		try
		{
			K8Al1tKnd5o = true;
			switch (string_18)
			{
			case "Name":
			{
				if (string.IsNullOrWhiteSpace(townhouseFastModelLevelRowItem_0.Name) || !Session.Document.CJqlgHN2OXp(townhouseFastModelLevelRowItem_0.Id, out var a1pAeylq2gKgmJQGorCV_))
				{
					break;
				}
				string name = a1pAeylq2gKgmJQGorCV_.Name;
				string text = townhouseFastModelLevelRowItem_0.Name.Trim();
				if (!string.Equals(name, text, StringComparison.OrdinalIgnoreCase))
				{
					if (pZbl8IGCprq.TryGetValue(name, out CadUnderlayData value))
					{
						pZbl8IGCprq.Remove(name);
						pZbl8IGCprq[text] = value;
					}
					if (k9Zl8XFkJ2k.TryGetValue(name, out LinkUnderlayData value2))
					{
						k9Zl8XFkJ2k.Remove(name);
						k9Zl8XFkJ2k[text] = value2;
					}
				}
				DraftLevel draftLevel_2 = new DraftLevel(a1pAeylq2gKgmJQGorCV_.Id, text, a1pAeylq2gKgmJQGorCV_.ElevationMm);
				Session.Document.Hjjlg32Zv0L(draftLevel_2);
				NL0lf4hvXlG("Levels");
				NL0lf4hvXlG("ElevationLevels");
				NL0lf4hvXlG("SelectedLevel");
				NL0lf4hvXlG("ViewModeTitle");
				NL0lf4hvXlG("LevelSummaryText");
				if (ActiveLevelId == townhouseFastModelLevelRowItem_0.Id)
				{
					StatusText = "Đã đổi tên tầng thành: " + townhouseFastModelLevelRowItem_0.Name;
				}
				break;
			}
			case "ElevationMm":
				PPjl2VsNDNt();
				break;
			case "HeightMm":
				tqrl0zKfIdd();
				break;
			}
		}
		finally
		{
			K8Al1tKnd5o = false;
		}
	}

	private void tqrl0zKfIdd()
	{
		if (LevelItems.Count == 0)
		{
			return;
		}
		List<IDraftCommand> list = new List<IDraftCommand>();
		double num = LevelItems[0].ElevationMm;
		for (int i = 0; i < LevelItems.Count; i++)
		{
			TownhouseFastModelLevelRowItem townhouseFastModelLevelRowItem2 = LevelItems[i];
			if (i > 0)
			{
				num = (townhouseFastModelLevelRowItem2.ElevationMm = num + townhouseFastModelLevelRowItem2.HeightMm);
			}
			list.Add(new EditLevelCommand(new DraftLevel(townhouseFastModelLevelRowItem2.Id, townhouseFastModelLevelRowItem2.Name, townhouseFastModelLevelRowItem2.ElevationMm)));
		}
		Session.jsllAo6DhwW(new CompositeDraftCommand("Cập nhật cao trình", list));
		NL0lf4hvXlG("Levels");
		NL0lf4hvXlG("ElevationLevels");
		NL0lf4hvXlG("SelectedLevel");
		NL0lf4hvXlG("LevelSummaryText");
		Scene = eWZlfGw67Dn();
		JmolfhMMIkd("Đã cập nhật cao độ các tầng theo chiều cao mới.");
	}

	private void PPjl2VsNDNt()
	{
		if (LevelItems.Count == 0)
		{
			return;
		}
		List<IDraftCommand> list = new List<IDraftCommand>();
		for (int i = 0; i < LevelItems.Count; i++)
		{
			TownhouseFastModelLevelRowItem townhouseFastModelLevelRowItem2 = LevelItems[i];
			if (i > 0)
			{
				townhouseFastModelLevelRowItem2.HeightMm = Math.Max(0.0, townhouseFastModelLevelRowItem2.ElevationMm - LevelItems[i - 1].ElevationMm);
			}
			list.Add(new EditLevelCommand(new DraftLevel(townhouseFastModelLevelRowItem2.Id, townhouseFastModelLevelRowItem2.Name, townhouseFastModelLevelRowItem2.ElevationMm)));
		}
		Session.jsllAo6DhwW(new CompositeDraftCommand("Cập nhật cao trình", list));
		NL0lf4hvXlG("Levels");
		NL0lf4hvXlG("ElevationLevels");
		NL0lf4hvXlG("SelectedLevel");
		NL0lf4hvXlG("LevelSummaryText");
		Scene = eWZlfGw67Dn();
		JmolfhMMIkd("Đã cập nhật cao độ tầng.");
	}

	private string EiMl2n3csGB(List<DraftLevel> list_4)
	{
		if (list_4.Count != 0)
		{
			string text = list_4.Last().Name.ToLowerInvariant();
			if (text.Contains("móng") || text.Contains("hầm"))
			{
				return "Tầng trệt";
			}
			if (text.Contains("trệt") || text.Contains("tầng 1"))
			{
				return "Lầu 1";
			}
			if (!text.Contains("lửng"))
			{
				Match match = Regex.Match(text, "lầu\\s*(\\d+)");
				if (!match.Success || !int.TryParse(match.Groups[1].Value, out var result))
				{
					Match match2 = Regex.Match(text, "tầng\\s*(\\d+)");
					if (!match2.Success || !int.TryParse(match2.Groups[1].Value, out var result2))
					{
						if (text.Contains("sân thượng") || text.Contains("thượng"))
						{
							return "Tum mái";
						}
						if (!text.Contains("tum"))
						{
							return $"Tầng {list_4.Count + 1}";
						}
						return "Mái";
					}
					if (result2 < 4)
					{
						return $"Tầng {result2 + 1}";
					}
					return "Sân thượng";
				}
				if (result < 3)
				{
					return $"Lầu {result + 1}";
				}
				return "Sân thượng";
			}
			return "Lầu 1";
		}
		return "Tầng trệt";
	}

	private void bMwl2sHfuj0()
	{
		List<DraftLevel> list = Session.Document.Levels.OrderBy((DraftLevel l) => l.ElevationMm).ToList();
		double num = ((list.Count == 0) ? 0.0 : list.Last().ElevationMm);
		double num2 = ((NewCustomLevelHeightMm <= 0.0) ? 3400.0 : NewCustomLevelHeightMm);
		double num3 = num + num2;
		string text = (string.IsNullOrWhiteSpace(NewCustomLevelName) ? EiMl2n3csGB(list) : NewCustomLevelName.Trim());
		DraftLevel draftLevel2 = new DraftLevel(DraftLevelId.tkClqDctpf7(), text, num3);
		Session.jsllAo6DhwW(new AddLevelCommand(draftLevel2));
		ActiveLevelId = draftLevel2.Id;
		ln5l0pMI33d();
		jIulfQyhcXW($"Đã thêm tầng mới: {text} (+{num3:0}mm).");
		NewCustomLevelName = EiMl2n3csGB(Session.Document.Levels.OrderBy((DraftLevel l) => l.ElevationMm).ToList());
	}

	private void vpQl2HgIoA8()
	{
		List<DraftLevel> list = Session.Document.Levels.OrderBy((DraftLevel l) => l.ElevationMm).ToList();
		double num = ((list.Count == 0) ? 0.0 : list.First().ElevationMm);
		double num2 = ((NewCustomLevelHeightMm <= 0.0) ? 3000.0 : NewCustomLevelHeightMm);
		double num3 = num - num2;
		string text = ((num > 0.0) ? "Móng" : "Tầng hầm");
		if (!string.IsNullOrWhiteSpace(NewCustomLevelName) && !NewCustomLevelName.StartsWith("Lầu") && !NewCustomLevelName.StartsWith("Tầng"))
		{
			text = NewCustomLevelName.Trim();
		}
		DraftLevel draftLevel2 = new DraftLevel(DraftLevelId.tkClqDctpf7(), text, num3);
		Session.jsllAo6DhwW(new AddLevelCommand(draftLevel2));
		ActiveLevelId = draftLevel2.Id;
		ln5l0pMI33d();
		jIulfQyhcXW($"Đã thêm tầng dưới: {text} ({num3:0}mm).");
	}

	private void EIol2UxI5cU(TownhouseFastModelLevelRowItem? townhouseFastModelLevelRowItem_0)
	{
		if (townhouseFastModelLevelRowItem_0 == null)
		{
			return;
		}
		List<DraftLevel> list = Session.Document.Levels.OrderBy((DraftLevel l) => l.ElevationMm).ToList();
		int num = list.FindIndex((DraftLevel l) => l.Id == townhouseFastModelLevelRowItem_0.Id);
		if (num >= 0)
		{
			double elevationMm = list[num].ElevationMm;
			double num2 = ((NewCustomLevelHeightMm <= 0.0) ? 3400.0 : NewCustomLevelHeightMm);
			double num3 = elevationMm + num2;
			string text = ((!string.IsNullOrWhiteSpace(NewCustomLevelName)) ? NewCustomLevelName.Trim() : "Tầng mới");
			List<IDraftCommand> list2 = new List<IDraftCommand>();
			DraftLevel draftLevel2 = new DraftLevel(DraftLevelId.tkClqDctpf7(), text, num3);
			list2.Add(new AddLevelCommand(draftLevel2));
			for (int num4 = num + 1; num4 < list.Count; num4++)
			{
				DraftLevel draftLevel3 = list[num4];
				list2.Add(new EditLevelCommand(new DraftLevel(draftLevel3.Id, draftLevel3.Name, draftLevel3.ElevationMm + num2)));
			}
			Session.jsllAo6DhwW(new CompositeDraftCommand("Chèn tầng " + text, list2));
			ActiveLevelId = draftLevel2.Id;
			ln5l0pMI33d();
			jIulfQyhcXW($"Đã chèn tầng: {text} (+{num3:0}mm).");
		}
	}

	private void yxOl2LSoLMZ(TownhouseFastModelLevelRowItem? townhouseFastModelLevelRowItem_0)
	{
		if (townhouseFastModelLevelRowItem_0 == null)
		{
			return;
		}
		if (Session.Document.Levels.Count <= 1)
		{
			StatusText = "Không thể xóa tầng cuối cùng của dự án.";
		}
		else if (!Session.Document.Elements.Any((StructuralElement e) => e.LevelId == townhouseFastModelLevelRowItem_0.Id))
		{
			Session.jsllAo6DhwW(new DeleteLevelCommand(townhouseFastModelLevelRowItem_0.Id));
			if (ActiveLevelId == townhouseFastModelLevelRowItem_0.Id)
			{
				ActiveLevelId = Session.Document.Levels.OrderBy((DraftLevel l) => l.ElevationMm).First().Id;
			}
			ln5l0pMI33d();
			jIulfQyhcXW("Đã xóa tầng " + townhouseFastModelLevelRowItem_0.Name + ".");
		}
		else
		{
			StatusText = "Tầng '" + townhouseFastModelLevelRowItem_0.Name + "' đang có chứa cấu kiện, không thể xóa trực tiếp.";
		}
	}

	private void PKUl2CHmMxN(TownhouseFastModelLevelRowItem? townhouseFastModelLevelRowItem_0)
	{
		if (townhouseFastModelLevelRowItem_0 == null)
		{
			return;
		}
		ActiveLevelId = townhouseFastModelLevelRowItem_0.Id;
		G2BlWFJgDpC.WAOlYVTBTTa(ActiveLevelId);
		foreach (TownhouseFastModelLevelRowItem levelItem in LevelItems)
		{
			levelItem.IsCurrent = levelItem.Id == townhouseFastModelLevelRowItem_0.Id;
		}
		NL0lf4hvXlG("ActiveLevelId");
		NL0lf4hvXlG("SelectedLevel");
		NL0lf4hvXlG("ViewModeTitle");
		JmolfhMMIkd("Chuyển sang làm việc tại: " + townhouseFastModelLevelRowItem_0.Name);
	}

	private void lhol2iO7T8u()
	{
		if (LevelItems.Count == 0)
		{
			return;
		}
		List<IDraftCommand> list = new List<IDraftCommand>();
		double num = LevelItems[0].ElevationMm;
		for (int i = 0; i < LevelItems.Count; i++)
		{
			TownhouseFastModelLevelRowItem townhouseFastModelLevelRowItem2 = LevelItems[i];
			if (i > 0)
			{
				num += townhouseFastModelLevelRowItem2.HeightMm;
			}
			townhouseFastModelLevelRowItem2.ElevationMm = num;
			list.Add(new EditLevelCommand(new DraftLevel(townhouseFastModelLevelRowItem2.Id, townhouseFastModelLevelRowItem2.Name, num)));
		}
		Session.jsllAo6DhwW(new CompositeDraftCommand("Cập nhật cao trình từ bảng", list));
		jIulfQyhcXW("Đã cập nhật tên và cao độ toàn bộ các tầng.");
	}

	private void Undo()
	{
		if (Session.Undo())
		{
			jIulfQyhcXW("Đã hoàn tác");
		}
	}

	private void Redo()
	{
		if (Session.Redo())
		{
			jIulfQyhcXW("Đã làm lại");
		}
	}

	private void FnZl2emQYm9()
	{
		Session.Selection.Clear();
		StatusText = "Đã bỏ chọn";
		zdolfrCTyVQ();
	}

	private void yZgl2lILiQD()
	{
		try
		{
			List<DraftEntityId> list = Session.Selection.SelectedIds.ToList();
			if (list.Count != 0)
			{
				Session.jsllAo6DhwW(ElementEditOperations.NaOldsVFfqt(Session.Document, list));
				Session.Selection.Clear();
				zdolfrCTyVQ();
				JmolfhMMIkd("Đã xóa cấu kiện.");
			}
		}
		catch (Exception ex)
		{
			StatusText = "Lỗi khi xóa: " + ex.Message;
		}
	}

	private void Sljl2Mfy8iM()
	{
		List<DraftEntityId> list = Session.Selection.SelectedIds.ToList();
		if (list.Count != 0)
		{
			IDraftCommand pP3YGlMn5lKjsLpj6hNA_ = ElementEditOperations.RjEldjmvm0P(draftVector2_0: new DraftVector2(500.0, -500.0), draftDocument_0: Session.Document, ienumerable_0: list, ireadOnlyList_0: out IReadOnlyList<DraftEntityId> ireadOnlyList_);
			Session.jsllAo6DhwW(pP3YGlMn5lKjsLpj6hNA_);
			Session.Selection.Clear();
			Session.Selection.r3oldvErhoq(ireadOnlyList_);
			JmolfhMMIkd("Đã nhân bản và dịch 500 mm.");
		}
	}

	private void LqSl29Lug4U()
	{
		XlglWdnHb73.Clear();
		foreach (DraftEntityId selectedId in Session.Selection.SelectedIds)
		{
			if (Session.Document.boXlgCnG9Rl(selectedId, out var yt13eglalaLmuXREb6Na_))
			{
				XlglWdnHb73.Add(yt13eglalaLmuXREb6Na_);
			}
		}
		UJklWpNETk2 = 0;
		StatusText = $"Đã sao chép {XlglWdnHb73.Count} cấu kiện.";
		CommandManager.InvalidateRequerySuggested();
	}

	private void k4Rl2xZboUS()
	{
		if (XlglWdnHb73.Count == 0)
		{
			return;
		}
		UJklWpNETk2++;
		DraftVector2 gn3RsClg81XuXEWYix6y_ = new DraftVector2(500.0 * (double)UJklWpNETk2, -500.0 * (double)UJklWpNETk2);
		List<DraftEntityId> list = new List<DraftEntityId>();
		List<IDraftCommand> list2 = new List<IDraftCommand>();
		foreach (StructuralElement item in XlglWdnHb73)
		{
			DraftEntityId draftEntityId = DraftEntityId.tUjlq3yy5Z6();
			list.Add(draftEntityId);
			list2.Add(new AddElementCommand(ElementEditOperations.GxpldnHXvYQ(item, gn3RsClg81XuXEWYix6y_, draftEntityId)));
		}
		Session.jsllAo6DhwW(new CompositeDraftCommand("Dán cấu kiện", list2));
		Session.Selection.Clear();
		Session.Selection.r3oldvErhoq(list);
		JmolfhMMIkd($"Đã dán {XlglWdnHb73.Count} cấu kiện.");
	}

	public void J6Nl2mZpqNt()
	{
		List<StructuralElement> list = SelectedElements();
		if (list.Count == 0)
		{
			return;
		}
		StructuralElement structuralElement2 = list[0];
		if (!(structuralElement2 is ColumnElement columnElement))
		{
			if (structuralElement2 is BeamElement beamElement)
			{
				ActiveTool = "Dầm";
				if (beamElement.SectionProfileId.HasValue && Session.Document.CKklgLXWDhO(beamElement.SectionProfileId.Value, out var pRHT0GlqVLOP9ZMEH8dQ_))
				{
					SelectedActiveSection = pRHT0GlqVLOP9ZMEH8dQ_;
				}
				G2BlWFJgDpC.DrawAlignment = beamElement.Alignment;
				NL0lf4hvXlG("DrawBeamAlignment");
				NL0lf4hvXlG("AlignmentDisplayName");
			}
			else if (structuralElement2 is WallElement wallElement)
			{
				ActiveTool = "Vách";
				if (wallElement.SectionProfileId.HasValue && Session.Document.CKklgLXWDhO(wallElement.SectionProfileId.Value, out var sectionProfile_2))
				{
					SelectedActiveSection = sectionProfile_2;
				}
				G2BlWFJgDpC.DrawAlignment = wallElement.Alignment;
				NL0lf4hvXlG("DrawBeamAlignment");
				NL0lf4hvXlG("AlignmentDisplayName");
			}
			else if (!(structuralElement2 is SlabElement slabElement))
			{
				if (!(structuralElement2 is FoundationElement qUqIEFlaWSHBMmuC8lt3))
				{
					if (structuralElement2 is SlabOpeningElement)
					{
						ActiveTool = "Lỗ mở";
					}
				}
				else
				{
					ActiveTool = "Móng";
					if (qUqIEFlaWSHBMmuC8lt3.SectionProfileId.HasValue && Session.Document.CKklgLXWDhO(qUqIEFlaWSHBMmuC8lt3.SectionProfileId.Value, out var sectionProfile_3))
					{
						SelectedActiveSection = sectionProfile_3;
					}
				}
			}
			else
			{
				ActiveTool = "Sàn";
				if (slabElement.SectionProfileId.HasValue && Session.Document.CKklgLXWDhO(slabElement.SectionProfileId.Value, out var sectionProfile_4))
				{
					SelectedActiveSection = sectionProfile_4;
				}
			}
		}
		else
		{
			ActiveTool = "Cột";
			if (columnElement.SectionProfileId.HasValue && Session.Document.CKklgLXWDhO(columnElement.SectionProfileId.Value, out var sectionProfile_5))
			{
				SelectedActiveSection = sectionProfile_5;
			}
			DrawColumnRotation = columnElement.RotationDegrees;
			G2BlWFJgDpC.ColumnBaseLevelId = columnElement.LevelId;
			NL0lf4hvXlG("DrawColumnBaseLevel");
			NL0lf4hvXlG("DrawColumnBaseLevelName");
			if (columnElement.TopLevelId.HasValue)
			{
				G2BlWFJgDpC.ColumnTopLevelId = columnElement.TopLevelId.Value;
				NL0lf4hvXlG("DrawColumnTopLevel");
				NL0lf4hvXlG("DrawColumnTopLevelName");
			}
			DrawColumnBaseOffsetMm = columnElement.BaseOffsetMm;
			DrawColumnTopOffsetMm = columnElement.TopOffsetMm;
		}
		Session.Selection.Clear();
		zdolfrCTyVQ();
		voVl0ReBTOK();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(36, 2);
		defaultInterpolatedStringHandler.AppendLiteral("Tạo tương tự: Đang vẽ ");
		defaultInterpolatedStringHandler.AppendFormatted(ActiveTool);
		defaultInterpolatedStringHandler.AppendLiteral(" (Tiết diện ");
		SectionProfile? selectedActiveSection = SelectedActiveSection;
		object obj;
		if (selectedActiveSection != null)
		{
			obj = selectedActiveSection.Name;
			if (obj != null)
			{
				goto IL_00e8;
			}
		}
		else
		{
			obj = null;
		}
		obj = "chuẩn";
		goto IL_00e8;
		IL_00e8:
		defaultInterpolatedStringHandler.AppendFormatted((string?)obj);
		defaultInterpolatedStringHandler.AppendLiteral(").");
		JmolfhMMIkd(defaultInterpolatedStringHandler.ToStringAndClear());
	}

	private void e7gl2jHbHCV(SectionProfile? sectionProfile_2)
	{
		if (sectionProfile_2 == null)
		{
			return;
		}
		List<StructuralElement> list = SelectedElements();
		if (list.Count == 0)
		{
			return;
		}
		List<IDraftCommand> list2 = new List<IDraftCommand>();
		foreach (StructuralElement item in list)
		{
			if (sectionProfile_2.Supports(item.Category))
			{
				list2.Add(new EditElementCommand(ElementEditOperations.gnEldLo5NC9(item, sectionProfile_2.Id), "Đổi tiết diện sang " + sectionProfile_2.Name));
			}
		}
		if (list2.Count != 0)
		{
			Session.jsllAo6DhwW(new CompositeDraftCommand("Đổi tiết diện", list2));
			JmolfhMMIkd($"Đã đổi tiết diện sang {sectionProfile_2.Name} ({list2.Count} cấu kiện).");
		}
	}

	private void vYpl2NkISon(ElementAlignment elementAlignment_1)
	{
		List<StructuralElement> list = SelectedElements();
		if (list.Count == 0)
		{
			return;
		}
		List<IDraftCommand> list2 = new List<IDraftCommand>();
		foreach (StructuralElement item in list)
		{
			list2.Add(new EditElementCommand(ElementEditOperations.dWvldCYQPvP(item, elementAlignment_1), $"Đổi căn chỉnh sang {elementAlignment_1}"));
		}
		if (list2.Count != 0)
		{
			Session.jsllAo6DhwW(new CompositeDraftCommand("Đổi căn chỉnh", list2));
			JmolfhMMIkd($"Đã đổi căn chỉnh sang {elementAlignment_1} ({list2.Count} cấu kiện).");
		}
	}

	private void RfQl2c9V4aG(double double_27)
	{
		List<StructuralElement> list = SelectedElements();
		if (list.Count == 0)
		{
			return;
		}
		List<IDraftCommand> list2 = new List<IDraftCommand>();
		foreach (StructuralElement item in list)
		{
			list2.Add(new EditElementCommand(ElementEditOperations.Q9PldiRNXrg(item, double_27), $"Đổi cao độ đáy {double_27:N0} mm"));
		}
		if (list2.Count != 0)
		{
			Session.jsllAo6DhwW(new CompositeDraftCommand("Đổi cao độ đáy", list2));
			JmolfhMMIkd($"Đã đổi cao độ đáy {double_27:N0} mm ({list2.Count} cấu kiện).");
		}
	}

	private void lCIl2TNXuNS(double double_27)
	{
		List<StructuralElement> list = SelectedElements();
		if (list.Count == 0)
		{
			return;
		}
		List<IDraftCommand> list2 = new List<IDraftCommand>();
		foreach (StructuralElement item in list)
		{
			list2.Add(new EditElementCommand(ElementEditOperations.jVhldewcNdV(item, double_27), $"Đổi góc xoay {double_27:N0}°"));
		}
		if (list2.Count != 0)
		{
			Session.jsllAo6DhwW(new CompositeDraftCommand("Đổi góc xoay", list2));
			JmolfhMMIkd($"Đã đổi góc xoay {double_27:N0}° ({list2.Count} cấu kiện).");
		}
	}

	private void Shjl23g1DPy(double double_27)
	{
		List<StructuralElement> list = SelectedElements();
		if (list.Count == 0)
		{
			return;
		}
		List<IDraftCommand> list2 = new List<IDraftCommand>();
		foreach (StructuralElement item in list)
		{
			if (item is WallElement)
			{
				list2.Add(new EditElementCommand(ElementEditOperations.EHvldlmEnes(item, double_27), $"Đổi chiều cao {double_27:N0} mm"));
			}
		}
		if (list2.Count != 0)
		{
			Session.jsllAo6DhwW(new CompositeDraftCommand("Đổi chiều cao vách", list2));
			JmolfhMMIkd($"Đã đổi chiều cao {double_27:N0} mm ({list2.Count} cấu kiện).");
		}
	}

	private void JIgl2ZJvkdC()
	{
		List<StructuralElement> list = SelectedElements();
		if (list.Count == 0)
		{
			return;
		}
		List<IDraftCommand> list2 = new List<IDraftCommand>();
		DraftLevelId? nullable_ = InspectorColumnBaseLevel?.Id;
		DraftLevelId? nullable_2 = InspectorColumnTopLevel?.Id;
		double inspectorColumnBaseOffsetMm = InspectorColumnBaseOffsetMm;
		double inspectorColumnTopOffsetMm = InspectorColumnTopOffsetMm;
		foreach (StructuralElement item in list)
		{
			if (item is ColumnElement || item is SlabOpeningElement)
			{
				list2.Add(new EditElementCommand(ElementEditOperations.uvVldMofyAb(item, nullable_, inspectorColumnBaseOffsetMm, nullable_2, inspectorColumnTopOffsetMm), "Đổi ràng buộc tầng"));
			}
		}
		if (list2.Count != 0)
		{
			Session.jsllAo6DhwW(new CompositeDraftCommand("Đổi ràng buộc tầng", list2));
			JmolfhMMIkd($"Đã cập nhật ràng buộc tầng ({list2.Count} cấu kiện).");
		}
	}

	private void R27l2PGQibk()
	{
		List<StructuralElement> list = SelectedElements();
		List<IDraftCommand> list2 = new List<IDraftCommand>();
		using (List<StructuralElement>.Enumerator enumerator = list.GetEnumerator())
		{
			DraftLevelId? nullable_2;
			DraftLevelId? draftLevelId;
			DraftLevelId? nullable_3;
			int num;
			double double_;
			double double_2;
			StructuralElement current;
			DraftSectionId? nullable_;
			for (; enumerator.MoveNext(); nullable_2 = draftLevelId, nullable_3 = ((num != 0 && InspectorColumnTopLevel != null) ? new DraftLevelId?(InspectorColumnTopLevel.Id) : ((DraftLevelId?)null)), double_ = ((num == 0) ? InspectorBaseOffsetMm : InspectorColumnBaseOffsetMm), double_2 = ((num != 0) ? InspectorColumnTopOffsetMm : 0.0), list2.Add(new EditElementCommand(ElementEditOperations.Wtgld98JbiQ(current, nullable_, InspectorAlignment, double_, InspectorRotationDegrees, InspectorHeightMm, nullable_3, double_2, nullable_2), "Sửa thuộc tính")))
			{
				current = enumerator.Current;
				nullable_ = ((InspectorSection != null && InspectorSection.Supports(current.Category)) ? new DraftSectionId?(InspectorSection.Id) : current.SectionProfileId);
				if (current is ColumnElement)
				{
					num = 1;
				}
				else
				{
					num = ((current is SlabOpeningElement) ? 1 : 0);
					if (num == 0)
					{
						goto IL_005c;
					}
				}
				if (InspectorColumnBaseLevel != null)
				{
					draftLevelId = InspectorColumnBaseLevel.Id;
					continue;
				}
				goto IL_005c;
				IL_005c:
				draftLevelId = null;
			}
		}
		if (list2.Count != 0)
		{
			Session.jsllAo6DhwW(new CompositeDraftCommand("Sửa thuộc tính cấu kiện", list2));
			JmolfhMMIkd($"Đã cập nhật {list2.Count} cấu kiện.");
		}
	}

	private void tbxl2RmaIr8()
	{
		if (CanEditGrid && Session.Document.imglgUvROSb(SelectionIds.First(), out var qctkcFlqWSLUZOg3NJGY_))
		{
			Session.jsllAo6DhwW(new EditGridCommand(new DraftGrid(qctkcFlqWSLUZOg3NJGY_.Id, GridName, qctkcFlqWSLUZOg3NJGY_.Axis, GridPositionMm)));
			JmolfhMMIkd("Đã cập nhật tên và vị trí trục.");
		}
	}

	private void RHbl2JMM80A(object? object_1)
	{
		if (!Enum.TryParse<ElementAlignment>(object_1 as string, out var result))
		{
			result = ElementAlignment.Center;
		}
		List<IDraftCommand> list = new List<IDraftCommand>();
		foreach (StructuralElement item in SelectedElements())
		{
			DraftVector2 gn3RsClg81XuXEWYix6y_ = E3IlfOIwAmD(item, result);
			if (Math.Abs(gn3RsClg81XuXEWYix6y_.X) >= 0.001 || !(Math.Abs(gn3RsClg81XuXEWYix6y_.Y) < 0.001))
			{
				StructuralElement structuralElement2 = ElementEditOperations.GxpldnHXvYQ(item, gn3RsClg81XuXEWYix6y_);
				structuralElement2 = ElementEditOperations.Wtgld98JbiQ(structuralElement2, structuralElement2.SectionProfileId, result, structuralElement2.BaseOffsetMm, CQAlfKDBQ6X(structuralElement2), TGNlfEu1KEL(structuralElement2));
				list.Add(new EditElementCommand(structuralElement2, "Căn theo trục"));
			}
		}
		if (list.Count != 0)
		{
			Session.jsllAo6DhwW(new CompositeDraftCommand("Căn cấu kiện theo trục", list));
			JmolfhMMIkd($"Đã căn {list.Count} cấu kiện theo trục.");
		}
	}

	private void YObl2D7MU7a(TownhouseRevitRequestKind townhouseRevitRequestKind_0, TownhouseCommitSnapshot? townhouseCommitSnapshot_0 = null)
	{
		if (YNGlWEkHQAB != null)
		{
			YNGlWEkHQAB(townhouseRevitRequestKind_0, townhouseCommitSnapshot_0);
		}
	}

	public void nlJl2bdOPlu(IEnumerable<RevitLinkInfo> ienumerable_0)
	{
		AvailableLinks.Clear();
		foreach (RevitLinkInfo item in ienumerable_0)
		{
			AvailableLinks.Add(item);
		}
		if (SelectedLink == null && AvailableLinks.Count > 0)
		{
			SelectedLink = AvailableLinks[0];
		}
		NL0lf4hvXlG("HasSelectedLink");
		NL0lf4hvXlG("SelectedLinkSummary");
		StatusText = $"Đã quét thấy {AvailableLinks.Count} file Revit Link trong dự án.";
	}

	public void BMYl2vkAr3x(IEnumerable<CadLinkInfo> ienumerable_0)
	{
		AvailableRevitCadLinks.Clear();
		foreach (CadLinkInfo item in ienumerable_0)
		{
			AvailableRevitCadLinks.Add(item);
		}
		if (SelectedRevitCadLink == null && AvailableRevitCadLinks.Count > 0)
		{
			SelectedRevitCadLink = AvailableRevitCadLinks[0];
		}
		NL0lf4hvXlG("HasAvailableRevitCadLinks");
		NL0lf4hvXlG("HasSelectedRevitCadLink");
		NL0lf4hvXlG("SelectedRevitCadLinkSummary");
		StatusText = $"Đã quét thấy {AvailableRevitCadLinks.Count} file CAD Link trong dự án Revit.";
	}

	private void fF7l2Bk5hIC()
	{
		if (SelectedRevitCadLink == null)
		{
			StatusText = "Vui lòng chọn 1 file CAD Link trong Revit.";
			return;
		}
		StatusText = "Đang trích xuất hình học từ CAD Link [" + SelectedRevitCadLink.Name + "]...";
		VU8l07AN7mH(TownhouseRevitRequestKind.ExtractRevitCadLinkData);
	}

	public void TCTl2GOaBtv(CadUnderlayData? cadUnderlayData_1)
	{
		if (cadUnderlayData_1 == null || !cadUnderlayData_1.HasContent)
		{
			StatusText = "Không tìm thấy hình học hợp lệ nào trong file CAD Link được chọn.";
		}
		else
		{
			if (!Session.Document.CJqlgHN2OXp(ActiveLevelId, out var a1pAeylq2gKgmJQGorCV_))
			{
				return;
			}
			pZbl8IGCprq[a1pAeylq2gKgmJQGorCV_.Name] = cadUnderlayData_1;
			CadLayers.Clear();
			foreach (TownhouseFastModelCadLayerItem KrJJhhWyt7H in cadUnderlayData_1.Layers)
			{
				KrJJhhWyt7H.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
				{
					JmolfhMMIkd("Cập nhật hiển thị layer CAD: " + KrJJhhWyt7H.Name);
				};
				CadLayers.Add(KrJJhhWyt7H);
			}
			if (CadLayers.Count > 0)
			{
				SelectedCadLayer = CadLayers[0];
			}
			NL0lf4hvXlG("HasCadUnderlay");
			NL0lf4hvXlG("CadUnderlaySummaryText");
			JmolfhMMIkd($"Đã nạp thành công {cadUnderlayData_1.TotalCount} đối tượng từ CAD Link [{SelectedRevitCadLink?.Name}] cho tầng {a1pAeylq2gKgmJQGorCV_.Name}.");
		}
	}

	public void op5l2hiSsno()
	{
		LinkColumnTypes.Clear();
		LinkFramingTypes.Clear();
		LinkFloorTypes.Clear();
		if (k9Zl8XFkJ2k.Count != 0)
		{
			foreach (IGrouping<string, UnderlayColumn> item in from g in k9Zl8XFkJ2k.Values.SelectMany((LinkUnderlayData d) => d.Columns).ToList().GroupBy((UnderlayColumn c) => c.ColumnTypeName, StringComparer.OrdinalIgnoreCase)
				orderby g.Key
				select g)
			{
				UnderlayColumn underlayColumn = item.First();
				double num = Math.Round(underlayColumn.WidthMm / 10.0) * 10.0;
				double num2 = Math.Round(underlayColumn.DepthMm / 10.0) * 10.0;
				if (!(num >= 100.0))
				{
					num = 220.0;
				}
				if (!(num2 >= 100.0))
				{
					num2 = 220.0;
				}
				bool isSelected = !(num < 150.0) && num2 >= 150.0;
				LinkColumnTypes.Add(new LinkTypeSummaryItem
				{
					Category = "Column",
					TypeName = item.Key,
					DimensionsText = $"{num:0}x{num2:0} mm",
					WidthMm = num,
					DepthMm = num2,
					Count = item.Count(),
					IsSelected = isSelected
				});
			}
			foreach (IGrouping<string, UnderlayFraming> item2 in from g in k9Zl8XFkJ2k.Values.SelectMany((LinkUnderlayData d) => d.Framings).ToList().GroupBy((UnderlayFraming f) => f.FramingTypeName, StringComparer.OrdinalIgnoreCase)
				orderby g.Key
				select g)
			{
				UnderlayFraming underlayFraming2 = item2.First();
				double num3 = Math.Round(underlayFraming2.WidthMm / 10.0) * 10.0;
				double num4 = Math.Round(underlayFraming2.DepthMm / 10.0) * 10.0;
				if (!(num3 >= 100.0))
				{
					num3 = 200.0;
				}
				if (!(num4 >= 100.0))
				{
					num4 = 350.0;
				}
				bool isSelected2 = num4 >= 200.0;
				LinkFramingTypes.Add(new LinkTypeSummaryItem
				{
					Category = "Framing",
					TypeName = item2.Key,
					DimensionsText = $"{num3:0}x{num4:0} mm",
					WidthMm = num3,
					DepthMm = num4,
					Count = item2.Count(),
					IsSelected = isSelected2
				});
			}
			foreach (IGrouping<string, UnderlayFloor> item3 in from g in k9Zl8XFkJ2k.Values.SelectMany((LinkUnderlayData d) => d.Floors).ToList().GroupBy((UnderlayFloor f) => f.FloorTypeName, StringComparer.OrdinalIgnoreCase)
				orderby g.Key
				select g)
			{
				double num5 = Math.Round(item3.First().ThicknessMm);
				if (!(num5 > 0.0))
				{
					num5 = 100.0;
				}
				bool isSelected3 = num5 >= 80.0;
				LinkFloorTypes.Add(new LinkTypeSummaryItem
				{
					Category = "Floor",
					TypeName = item3.Key,
					DimensionsText = $"Dày {num5:0} mm",
					ThicknessMm = num5,
					Count = item3.Count(),
					IsSelected = isSelected3
				});
			}
			NL0lf4hvXlG("LinkColumnTypes");
			NL0lf4hvXlG("LinkFramingTypes");
			NL0lf4hvXlG("LinkFloorTypes");
			NL0lf4hvXlG("HasLinkColumnTypes");
			NL0lf4hvXlG("HasLinkFramingTypes");
			NL0lf4hvXlG("HasLinkFloorTypes");
			NL0lf4hvXlG("HasAnyLinkStructuralTypes");
		}
		else
		{
			NL0lf4hvXlG("HasLinkColumnTypes");
			NL0lf4hvXlG("HasLinkFramingTypes");
			NL0lf4hvXlG("HasLinkFloorTypes");
			NL0lf4hvXlG("HasAnyLinkStructuralTypes");
		}
	}

	public void FAul2wJY25G(string string_18, bool bool_21)
	{
		switch (string_18)
		{
		case "Floor":
		{
			foreach (LinkTypeSummaryItem linkFloorType in LinkFloorTypes)
			{
				linkFloorType.IsSelected = bool_21;
			}
			break;
		}
		case "All":
			foreach (LinkTypeSummaryItem linkColumnType in LinkColumnTypes)
			{
				linkColumnType.IsSelected = bool_21;
			}
			foreach (LinkTypeSummaryItem linkFramingType in LinkFramingTypes)
			{
				linkFramingType.IsSelected = bool_21;
			}
			{
				foreach (LinkTypeSummaryItem linkFloorType2 in LinkFloorTypes)
				{
					linkFloorType2.IsSelected = bool_21;
				}
				break;
			}
		case "Column":
		{
			foreach (LinkTypeSummaryItem linkColumnType2 in LinkColumnTypes)
			{
				linkColumnType2.IsSelected = bool_21;
			}
			break;
		}
		case "Framing":
		{
			foreach (LinkTypeSummaryItem linkFramingType2 in LinkFramingTypes)
			{
				linkFramingType2.IsSelected = bool_21;
			}
			break;
		}
		}
	}

	public void SuPl2Q9McM5(Dictionary<string, LinkUnderlayData> dictionary_2)
	{
		try
		{
			if (dictionary_2 == null || dictionary_2.Count == 0)
			{
				StatusText = "Không cắt được mặt bằng nào từ file link.";
				return;
			}
			k9Zl8XFkJ2k.Clear();
			foreach (KeyValuePair<string, LinkUnderlayData> item in dictionary_2)
			{
				k9Zl8XFkJ2k[item.Key] = item.Value;
			}
			op5l2hiSsno();
			int value = dictionary_2.Values.Sum((LinkUnderlayData d) => d.Outlines.Count);
			JmolfhMMIkd($"Đã cắt lại mặt bằng kiến trúc tại cao độ {UnderlayOptions.CutHeightMm:0}mm ({value} đường bao).");
		}
		catch (Exception ex)
		{
			StatusText = "Lỗi khi cắt lại mặt bằng: " + ex.Message;
		}
	}

	public void Fxsl265LxWP(List<DraftGrid> list_4, List<DraftLevel> list_5, Dictionary<string, LinkUnderlayData> dictionary_2)
	{
		try
		{
			List<IDraftCommand> list = new List<IDraftCommand>();
			if (list_4 != null && list_4.Count > 0)
			{
				foreach (DraftGrid grid in Session.Document.Grids)
				{
					list.Add(new DeleteGridCommand(grid.Id));
				}
				foreach (DraftGrid item in list_4)
				{
					list.Add(new AddGridCommand(item));
				}
			}
			if (list_5 != null && list_5.Count > 0)
			{
				DraftLevelId id = list_5[0].Id;
				foreach (StructuralElement G1NJh6Db4xe in Session.Document.Elements.ToList())
				{
					DraftLevel YFZJh0GGC4D = Session.Document.Levels.FirstOrDefault((DraftLevel l) => l.Id == G1NJh6Db4xe.LevelId);
					DraftLevel draftLevel2 = null;
					if (YFZJh0GGC4D != null)
					{
						draftLevel2 = list_5.FirstOrDefault((DraftLevel l) => string.Equals(l.Name, YFZJh0GGC4D.Name, StringComparison.OrdinalIgnoreCase)) ?? list_5.OrderBy((DraftLevel l) => Math.Abs(l.ElevationMm - YFZJh0GGC4D.ElevationMm)).FirstOrDefault();
					}
					DraftLevelId draftLevelId = draftLevel2?.Id ?? id;
					if (draftLevelId != G1NJh6Db4xe.LevelId)
					{
						list.Add(new EditElementCommand(ElementEditOperations.DtIldxyjPSX(G1NJh6Db4xe, draftLevelId), "Chuyen level"));
					}
				}
				foreach (TypicalFloorGroup item2 in Session.Document.TypicalFloorGroups.ToList())
				{
					list.Add(new DeleteTypicalGroupCommand(item2.Id));
				}
				foreach (DraftLevel level in Session.Document.Levels)
				{
					list.Add(new DeleteLevelCommand(level.Id));
				}
				foreach (DraftLevel item3 in list_5)
				{
					list.Add(new AddLevelCommand(item3));
				}
			}
			if (list.Count > 0)
			{
				Session.jsllAo6DhwW(new CompositeDraftCommand("Nhận dữ liệu từ Revit Link", list));
			}
			if (dictionary_2 != null && dictionary_2.Count > 0)
			{
				k9Zl8XFkJ2k.Clear();
				foreach (KeyValuePair<string, LinkUnderlayData> item4 in dictionary_2)
				{
					k9Zl8XFkJ2k[item4.Key] = item4.Value;
				}
			}
			op5l2hiSsno();
			if (list_5 == null || list_5.Count <= 0)
			{
				JmolfhMMIkd($"Đã nhận {list_4?.Count ?? 0} trục và {k9Zl8XFkJ2k.Count} mặt bằng kiến trúc từ Link.");
			}
			else
			{
				ActiveLevelId = list_5[0].Id;
				jIulfQyhcXW($"Đã nhận {list_4?.Count ?? 0} trục, {list_5.Count} tầng và {k9Zl8XFkJ2k.Count} mặt bằng kiến trúc từ Link.");
			}
		}
		catch (Exception ex)
		{
			StatusText = "Lỗi khi nhận dữ liệu từ Link: " + ex.Message;
			Trace.WriteLine($"[TownhouseWorkspaceViewModel] ApplyExtractedLinkData error: {ex}");
		}
	}

	private void PCfl2rEyn5w()
	{
		k9Zl8XFkJ2k.Clear();
		op5l2hiSsno();
		NL0lf4hvXlG("HasLinkData");
		NL0lf4hvXlG("LinkUnderlaySummaryText");
		JmolfhMMIkd("Đã xóa dữ liệu lớp lót kiến trúc.");
	}

	public void DHYl2XFmS5r()
	{
		if (k9Zl8XFkJ2k.Count == 0)
		{
			StatusText = "Chưa có dữ liệu cột kiến trúc từ Revit Link. Vui lòng nhận dữ liệu từ file Link trước.";
			return;
		}
		List<DraftLevel> list = ((!AutoGenerateAllLevels) ? Session.Document.Levels.Where((DraftLevel l) => l.Id == ActiveLevelId).ToList() : Session.Document.Levels.OrderBy((DraftLevel l) => l.ElevationMm).ToList());
		HashSet<string> AwUJhylHLOK = new HashSet<string>(from t in LinkColumnTypes
			where t.IsSelected
			select t.TypeName, StringComparer.OrdinalIgnoreCase);
		List<DraftLevel> list2 = Session.Document.Levels.OrderBy((DraftLevel l) => l.ElevationMm).ToList();
		List<IDraftCommand> list3 = new List<IDraftCommand>();
		int num = 0;
		foreach (DraftLevel q4rJhuHfjyW in list)
		{
			LinkUnderlayData value = null;
			if (!k9Zl8XFkJ2k.TryGetValue(q4rJhuHfjyW.Name, out value))
			{
				value = k9Zl8XFkJ2k.Values.OrderBy((LinkUnderlayData linkUnderlayData) => Math.Abs(linkUnderlayData.ElevationMm - q4rJhuHfjyW.ElevationMm)).FirstOrDefault();
			}
			if (value == null || value.Columns.Count == 0)
			{
				continue;
			}
			int num2 = list2.FindIndex((DraftLevel l) => l.Id == q4rJhuHfjyW.Id);
			DraftLevel draftLevel2 = ((num2 >= 0 && num2 < list2.Count - 1) ? list2[num2 + 1] : null);
			List<UnderlayColumn> list4 = AutoStructureGenerator.YqGMs5QICc6(value.Columns.ToList());
			List<UnderlayColumn> list5 = ((AwUJhylHLOK.Count <= 0) ? list4 : list4.Where((UnderlayColumn c) => AwUJhylHLOK.Contains(c.ColumnTypeName)).ToList());
			if (list5.Count == 0)
			{
				continue;
			}
			List<ColumnElement> list6 = (from c in Session.Document.Elements.OfType<ColumnElement>()
				where c.LevelId == q4rJhuHfjyW.Id
				select c).ToList();
			foreach (UnderlayColumn item in list5)
			{
				double TZIJhOGsGuc = Math.Round(item.WidthMm / 10.0) * 10.0;
				double d = Math.Round(item.DepthMm / 10.0) * 10.0;
				if (!(TZIJhOGsGuc >= 100.0))
				{
					TZIJhOGsGuc = 220.0;
				}
				if (!(d >= 100.0))
				{
					d = 220.0;
				}
				bool flag = false;
				foreach (ColumnElement item2 in list6)
				{
					if (item2.Location.hGHlgybdGhL(item.Location, 150.0))
					{
						flag = true;
						break;
					}
					if (Session.Document.CKklgLXWDhO(item2.SectionProfileId ?? DraftSectionId.GHxlqw7aN2Z, out var pRHT0GlqVLOP9ZMEH8dQ_))
					{
						double num3 = ((pRHT0GlqVLOP9ZMEH8dQ_.WidthMm <= 0.0) ? 220.0 : pRHT0GlqVLOP9ZMEH8dQ_.WidthMm);
						double num4 = ((pRHT0GlqVLOP9ZMEH8dQ_.DepthMm <= 0.0) ? 220.0 : pRHT0GlqVLOP9ZMEH8dQ_.DepthMm);
						double num5 = Math.Max(0.0, Math.Min(item.Location.X + TZIJhOGsGuc * 0.5, item2.Location.X + num3 * 0.5) - Math.Max(item.Location.X - TZIJhOGsGuc * 0.5, item2.Location.X - num3 * 0.5));
						double num6 = Math.Max(0.0, Math.Min(item.Location.Y + d * 0.5, item2.Location.Y + num4 * 0.5) - Math.Max(item.Location.Y - d * 0.5, item2.Location.Y - num4 * 0.5));
						if (num5 >= 60.0 && num6 >= 60.0 && num5 * num6 >= 0.2 * Math.Min(TZIJhOGsGuc * d, num3 * num4))
						{
							flag = true;
							break;
						}
					}
				}
				if (flag)
				{
					continue;
				}
				string VfqJh7Eqn8x = $"C{TZIJhOGsGuc:0}x{d:0}";
				SectionProfile sectionProfile2 = Session.Document.Sections.FirstOrDefault((SectionProfile s) =>
				{
					if (!s.Supports(StructuralElementCategory.Column))
					{
						return false;
					}
					if (s.Name.Equals(VfqJh7Eqn8x, StringComparison.OrdinalIgnoreCase))
					{
						return true;
					}
					return !(Math.Abs(s.WidthMm - TZIJhOGsGuc) >= 2.0) && Math.Abs(s.DepthMm - d) < 2.0;
				});
				if (sectionProfile2 == null)
				{
					sectionProfile2 = new SectionProfile(DraftSectionId.vGflqhjadgl(), VfqJh7Eqn8x, SectionShape.Rectangular, SectionProfileUsage.Column | SectionProfileUsage.Foundation, TZIJhOGsGuc, d, 0.0, null, SelectedDefaultColumnFamily);
					Session.Document.RROlqzT9USG(sectionProfile2);
					bPyl0HjiVlV();
				}
				double rotationDegrees = item.RotationDegrees;
				ColumnElement columnElement = new ColumnElement(DraftEntityId.tUjlq3yy5Z6(), q4rJhuHfjyW.Id, sectionProfile2.Id, item.Location, rotationDegrees, ElementAlignment.Center, 0.0, draftLevel2?.Id);
				list3.Add(new AddElementCommand(columnElement, "Tạo cột " + sectionProfile2.Name));
				list6.Add(columnElement);
				num++;
			}
		}
		if (list3.Count <= 0)
		{
			if (!AutoGenerateAllLevels)
			{
				StatusText = "Tầng '" + SelectedLevel.Name + "' không có cột mới cần tạo. Hãy bật 'Đa tầng (Tất cả tầng)' để tự động dựng cột toàn bộ nhà.";
			}
			else
			{
				StatusText = "Không có cột kiến trúc mới nào cần tạo (đã có đủ hoặc chưa tích chọn Type cột).";
			}
		}
		else
		{
			Session.jsllAo6DhwW(new CompositeDraftCommand("Dựng cột từ Revit Link", list3));
			JmolfhMMIkd($"Đã tự động tạo {num} cột kết cấu từ file link kiến trúc.");
		}
	}

	public void lhrl204ELFL()
	{
		if (k9Zl8XFkJ2k.Count != 0)
		{
			List<DraftLevel> list = (AutoGenerateAllLevels ? Session.Document.Levels.OrderBy((DraftLevel l) => l.ElevationMm).ToList() : Session.Document.Levels.Where((DraftLevel l) => l.Id == ActiveLevelId).ToList());
			HashSet<string> VxtJhK7tGJy = new HashSet<string>(from t in LinkFramingTypes
				where t.IsSelected
				select t.TypeName, StringComparer.OrdinalIgnoreCase);
			List<IDraftCommand> list2 = new List<IDraftCommand>();
			int num = 0;
			foreach (DraftLevel uFKJhkjfPkK in list)
			{
				LinkUnderlayData value = null;
				if (!k9Zl8XFkJ2k.TryGetValue(uFKJhkjfPkK.Name, out value))
				{
					value = k9Zl8XFkJ2k.Values.OrderBy((LinkUnderlayData linkUnderlayData) => Math.Abs(linkUnderlayData.ElevationMm - uFKJhkjfPkK.ElevationMm)).FirstOrDefault();
				}
				if (value == null || value.Framings.Count == 0)
				{
					continue;
				}
				List<UnderlayFraming> list3 = ((VxtJhK7tGJy.Count <= 0) ? value.Framings.ToList() : value.Framings.Where((UnderlayFraming f) => VxtJhK7tGJy.Contains(f.FramingTypeName)).ToList());
				if (list3.Count == 0)
				{
					continue;
				}
				List<BeamElement> list4 = (from b in Session.Document.Elements.OfType<BeamElement>()
					where b.LevelId == uFKJhkjfPkK.Id
					select b).ToList();
				foreach (UnderlayFraming item in list3)
				{
					bool flag = false;
					foreach (BeamElement item2 in list4)
					{
						if (item2.IsArc == item.IsArc && ((item2.CenterLine.Start.hGHlgybdGhL(item.Start, 80.0) && item2.CenterLine.End.hGHlgybdGhL(item.End, 80.0)) || (item2.CenterLine.Start.hGHlgybdGhL(item.End, 80.0) && item2.CenterLine.End.hGHlgybdGhL(item.Start, 80.0))))
						{
							flag = true;
							break;
						}
					}
					if (flag)
					{
						continue;
					}
					double fVQJhYaUDM7 = Math.Round(item.WidthMm / 10.0) * 10.0;
					double d = Math.Round(item.DepthMm / 10.0) * 10.0;
					if (!(fVQJhYaUDM7 >= 100.0))
					{
						fVQJhYaUDM7 = 200.0;
					}
					if (!(d >= 100.0))
					{
						d = 350.0;
					}
					string X4aJhF5anj5 = $"D{fVQJhYaUDM7:0}x{d:0}";
					SectionProfile sectionProfile2 = Session.Document.Sections.FirstOrDefault((SectionProfile s) =>
					{
						if (!s.Supports(StructuralElementCategory.Beam))
						{
							return false;
						}
						if (s.Name.Equals(X4aJhF5anj5, StringComparison.OrdinalIgnoreCase))
						{
							return true;
						}
						return !(Math.Abs(s.WidthMm - fVQJhYaUDM7) >= 2.0) && Math.Abs(s.DepthMm - d) < 2.0;
					});
					if (sectionProfile2 == null)
					{
						sectionProfile2 = new SectionProfile(DraftSectionId.vGflqhjadgl(), X4aJhF5anj5, SectionShape.Rectangular, SectionProfileUsage.Beam, fVQJhYaUDM7, d, 0.0, null, SelectedDefaultBeamFamily);
						Session.Document.RROlqzT9USG(sectionProfile2);
						bPyl0HjiVlV();
					}
					BeamElement beamElement;
					if (!item.IsArc || !item.ArcMidPoint.HasValue)
					{
						beamElement = new BeamElement(draftSegment_1: new DraftSegment(item.Start, item.End), draftEntityId_1: DraftEntityId.tUjlq3yy5Z6(), cg7MEClqRoP1PRRXRqF0_1: uFKJhkjfPkK.Id, draftSectionId_0: sectionProfile2.Id, elementAlignment_1: ElementAlignment.Center, double_1: item.ZOffsetMm);
					}
					else
					{
						DraftArc okgdcalgkBTE8HKCjEmY_ = new DraftArc(item.Start, item.ArcMidPoint.Value, item.End);
						beamElement = new BeamElement(DraftEntityId.tUjlq3yy5Z6(), uFKJhkjfPkK.Id, sectionProfile2.Id, okgdcalgkBTE8HKCjEmY_, ElementAlignment.Center, item.ZOffsetMm);
					}
					list2.Add(new AddElementCommand(beamElement, "Tạo dầm " + sectionProfile2.Name));
					list4.Add(beamElement);
					num++;
				}
			}
			if (list2.Count <= 0)
			{
				if (!AutoGenerateAllLevels)
				{
					StatusText = "Tầng '" + SelectedLevel.Name + "' không có dầm trong file Link (dầm nằm ở tầng khác). Hãy bật 'Đa tầng (Tất cả tầng)' để tự động dựng dầm toàn bộ nhà.";
				}
				else
				{
					StatusText = "Không có dầm mới nào cần tạo (đã có đủ hoặc chưa tích chọn Type dầm).";
				}
			}
			else
			{
				Session.jsllAo6DhwW(new CompositeDraftCommand("Dựng dầm từ Dầm Link", list2));
				JmolfhMMIkd($"Đã tự động tạo {num} dầm kết cấu từ Dầm Link.");
			}
		}
		else
		{
			StatusText = "Chưa có dữ liệu dầm kết cấu từ Revit Link. Vui lòng nhận dữ liệu từ file Link trước.";
		}
	}

	public void NRCl227qG9q()
	{
		if (k9Zl8XFkJ2k.Count == 0)
		{
			StatusText = "Chưa có dữ liệu sàn từ Revit Link.";
			return;
		}
		List<DraftLevel> list = (AutoGenerateAllLevels ? Session.Document.Levels.OrderBy((DraftLevel l) => l.ElevationMm).ToList() : Session.Document.Levels.Where((DraftLevel l) => l.Id == ActiveLevelId).ToList());
		HashSet<string> u2LJhzcTrnf = new HashSet<string>(from linkTypeSummaryItem in LinkFloorTypes
			where linkTypeSummaryItem.IsSelected
			select linkTypeSummaryItem.TypeName, StringComparer.OrdinalIgnoreCase);
		List<IDraftCommand> list2 = new List<IDraftCommand>();
		int num = 0;
		foreach (DraftLevel TuUJwH5rCHB in list)
		{
			LinkUnderlayData value = null;
			if (!k9Zl8XFkJ2k.TryGetValue(TuUJwH5rCHB.Name, out value))
			{
				value = k9Zl8XFkJ2k.Values.OrderBy((LinkUnderlayData d) => Math.Abs(d.ElevationMm - TuUJwH5rCHB.ElevationMm)).FirstOrDefault();
			}
			if (value == null || value.Floors.Count == 0)
			{
				continue;
			}
			List<UnderlayFloor> list3 = ((u2LJhzcTrnf.Count <= 0) ? value.Floors.ToList() : value.Floors.Where((UnderlayFloor f) => u2LJhzcTrnf.Contains(f.FloorTypeName)).ToList());
			if (list3.Count == 0)
			{
				continue;
			}
			List<SlabElement> list4 = (from s in Session.Document.Elements.OfType<SlabElement>()
				where s.LevelId == TuUJwH5rCHB.Id
				select s).ToList();
			foreach (UnderlayFloor item in list3)
			{
				if (item.OuterBoundary.Count < 3)
				{
					continue;
				}
				double t = Math.Round(item.ThicknessMm);
				if (!(t > 0.0))
				{
					t = 100.0;
				}
				string x5MJwLeUZan = $"S{t:0}";
				SectionProfile sectionProfile2 = Session.Document.Sections.FirstOrDefault((SectionProfile s) => s.Supports(StructuralElementCategory.Slab) && (s.Name.Equals(x5MJwLeUZan, StringComparison.OrdinalIgnoreCase) || Math.Abs(s.ThicknessMm - t) < 2.0));
				if (sectionProfile2 == null)
				{
					sectionProfile2 = new SectionProfile(DraftSectionId.vGflqhjadgl(), x5MJwLeUZan, SectionShape.Layered, SectionProfileUsage.Slab, 0.0, 0.0, t, null, SelectedDefaultFloorType);
					Session.Document.RROlqzT9USG(sectionProfile2);
					bPyl0HjiVlV();
				}
				DraftPolygon f6nL0hlane3tVpcOMv3j_ = new DraftPolygon(item.OuterBoundary);
				SlabElement slabElement = new SlabElement(DraftEntityId.tUjlq3yy5Z6(), TuUJwH5rCHB.Id, sectionProfile2.Id, f6nL0hlane3tVpcOMv3j_, item.ElevationOffsetMm);
				list2.Add(new AddElementCommand(slabElement, "Tạo sàn " + sectionProfile2.Name));
				list4.Add(slabElement);
				num++;
				if (item.OpeningBoundaries == null)
				{
					continue;
				}
				foreach (IReadOnlyList<DraftPoint> openingBoundary in item.OpeningBoundaries)
				{
					if (openingBoundary != null && openingBoundary.Count >= 3)
					{
						DraftPolygon draftPolygon_2 = new DraftPolygon(openingBoundary);
						SlabOpeningElement yt13eglalaLmuXREb6Na_ = new SlabOpeningElement(DraftEntityId.tUjlq3yy5Z6(), TuUJwH5rCHB.Id, slabElement.Id, draftPolygon_2, item.ElevationOffsetMm);
						list2.Add(new AddElementCommand(yt13eglalaLmuXREb6Na_, "Tạo lỗ mở sàn"));
					}
				}
			}
		}
		if (list2.Count <= 0)
		{
			if (AutoGenerateAllLevels)
			{
				StatusText = "Không có sàn mới nào cần tạo (đã có đủ hoặc chưa tích chọn Type sàn).";
			}
			else
			{
				StatusText = "Tầng '" + SelectedLevel.Name + "' không có sàn mới cần tạo. Hãy bật 'Đa tầng (Tất cả tầng)' để tự động dựng sàn toàn bộ nhà.";
			}
		}
		else
		{
			Session.jsllAo6DhwW(new CompositeDraftCommand("Dựng sàn từ Sàn Link", list2));
			JmolfhMMIkd($"Đã tự động tạo {num} sàn kết cấu từ Sàn Link.");
		}
	}

	public void Ohtl2fCASGA()
	{
		if (k9Zl8XFkJ2k.Count != 0)
		{
			int num = Session.Document.Elements.OfType<ColumnElement>().Count();
			int num2 = Session.Document.Elements.OfType<BeamElement>().Count();
			int num3 = Session.Document.Elements.OfType<SlabElement>().Count();
			DHYl2XFmS5r();
			if (LinkFramingTypes.Any((LinkTypeSummaryItem t) => t.IsSelected) || k9Zl8XFkJ2k.Values.Any((LinkUnderlayData d) => d.Framings.Count > 0))
			{
				lhrl204ELFL();
			}
			else
			{
				zQal2I15eaJ();
			}
			if (LinkFloorTypes.Any((LinkTypeSummaryItem t) => t.IsSelected) || k9Zl8XFkJ2k.Values.Any((LinkUnderlayData d) => d.Floors.Count > 0))
			{
				NRCl227qG9q();
			}
			else
			{
				DArl0yfmj0s();
			}
			int num4 = Session.Document.Elements.OfType<ColumnElement>().Count() - num;
			int num5 = Session.Document.Elements.OfType<BeamElement>().Count() - num2;
			int num6 = Session.Document.Elements.OfType<SlabElement>().Count() - num3;
			if (num4 > 0 || num5 > 0 || num6 > 0)
			{
				JmolfhMMIkd($"Đã chuyển đổi thành công từ Revit Link: {num4} cột, {num5} dầm, {num6} sàn.");
			}
			else if (AutoGenerateAllLevels)
			{
				StatusText = "Không có cấu kiện mới nào được tạo (đã có đủ hoặc chưa tích chọn Type tương ứng).";
			}
			else
			{
				StatusText = "Tầng hiện tại '" + SelectedLevel.Name + "' không có cấu kiện mới cần tạo. Hãy bật checkbox 'Đa tầng (Tất cả tầng)' để chuyển đổi toàn bộ nhà.";
			}
		}
		else
		{
			StatusText = "Chưa có dữ liệu từ Revit Link. Vui lòng nhận dữ liệu từ file Link trước.";
		}
	}

	public void zQal2I15eaJ()
	{
		try
		{
			if (k9Zl8XFkJ2k.Count != 0)
			{
				List<DraftLevel> list = (AutoGenerateAllLevels ? Session.Document.Levels.OrderBy((DraftLevel l) => l.ElevationMm).ToList() : Session.Document.Levels.Where((DraftLevel draftLevel_3) => draftLevel_3.Id == ActiveLevelId).ToList());
				List<IDraftCommand> list2 = new List<IDraftCommand>();
				int num = 0;
				BL6l27C6ODo($"RUN_START levels={list.Count} primary={AutoBeamPrimaryWidthMm:0}x{AutoBeamPrimaryHeightMm:0} secondary={AutoBeamSecondaryWidthMm:0}x{AutoBeamSecondaryHeightMm:0}");
				foreach (DraftLevel YvKJweMqhb4 in list)
				{
					LinkUnderlayData value = null;
					if (!k9Zl8XFkJ2k.TryGetValue(YvKJweMqhb4.Name, out value))
					{
						value = k9Zl8XFkJ2k.Values.OrderBy((LinkUnderlayData d) => Math.Abs(d.ElevationMm - YvKJweMqhb4.ElevationMm)).FirstOrDefault();
					}
					if (value == null || value.Walls.Count == 0)
					{
						continue;
					}
					List<DraftSegment> list3 = (from b in Session.Document.Elements.OfType<BeamElement>()
						where b.LevelId == YvKJweMqhb4.Id && !b.IsArc
						select b.CenterLine).ToList();
					List<UnderlayWall> list4 = value.Walls.ToList();
					BL6l27C6ODo($"LEVEL name={YvKJweMqhb4.Name} elevation={YvKJweMqhb4.ElevationMm:0.###} walls={list4.Count} existingBeams={list3.Count}");
					List<DraftPoint> ireadOnlyList_ = (from w in list4
						where !(w.RawThicknessMm < 80.0) && w.RawCenterLine.Length >= 350.0
						select w.RawCenterLine.Midpoint()).ToList();
					List<S7KcvfJGFYvxw9RlDODr> list5 = new List<S7KcvfJGFYvxw9RlDODr>();
					List<(DraftPoint, double, double, double)> list6 = Session.Document.Elements.OfType<ColumnElement>().Select((ColumnElement columnElement_0) =>
					{
						SectionProfile? obj5 = ((!columnElement_0.SectionProfileId.HasValue) ? null : Session.Document.Sections.FirstOrDefault((SectionProfile s) => s.Id == columnElement_0.SectionProfileId.Value));
						double item3 = obj5?.WidthMm ?? 220.0;
						double item4 = obj5?.DepthMm ?? 220.0;
						return (columnElement_0.Location, item3, item4, columnElement_0.RotationDegrees);
					}).ToList();
					List<DraftGrid> source = Session.Document.Grids.ToList();
					List<DraftGrid> list7 = (from g in source
						where g.Axis == GridAxis.X
						orderby g.PositionMm
						select g).ToList();
					List<DraftGrid> list8 = (from g in source
						where g.Axis == GridAxis.Y
						orderby g.PositionMm
						select g).ToList();
					double? num2 = ((list7.Count <= 0) ? ((double?)null) : new double?(list7.First().PositionMm));
					double? num3 = ((list7.Count <= 0) ? ((double?)null) : new double?(list7.Last().PositionMm));
					double? num4 = ((list8.Count <= 0) ? ((double?)null) : new double?(list8.First().PositionMm));
					double? num5 = ((list8.Count <= 0) ? ((double?)null) : new double?(list8.Last().PositionMm));
					IReadOnlyList<DraftPolygon> readOnlyList = Oeel2yUGxkV(value);
					BL6l27C6ODo($"ENVELOPES level={YvKJweMqhb4.Name} count={readOnlyList.Count} areas={string.Join(",", readOnlyList.Select((DraftPolygon polygon) => polygon.AreaSquareMm.ToString("0.###", CultureInfo.InvariantCulture)))}");
					for (int num6 = 0; num6 < readOnlyList.Count; num6++)
					{
						BL6l27C6ODo($"ENVELOPE level={YvKJweMqhb4.Name} idx={num6 + 1} canvasPolygon={WTul2aQv3qF(readOnlyList[num6].Vertices)}");
					}
					double num7 = list4.Min((UnderlayWall w) => Math.Min(w.RawCenterLine.Start.X, w.RawCenterLine.End.X));
					double num8 = list4.Max((UnderlayWall w) => Math.Max(w.RawCenterLine.Start.X, w.RawCenterLine.End.X));
					double num9 = list4.Min((UnderlayWall w) => Math.Min(w.RawCenterLine.Start.Y, w.RawCenterLine.End.Y));
					double num10 = list4.Max((UnderlayWall w) => Math.Max(w.RawCenterLine.Start.Y, w.RawCenterLine.End.Y));
					DraftPoint draftPoint2 = new DraftPoint((num7 + num8) * 0.5, (num9 + num10) * 0.5);
					int num11 = 0;
					foreach (UnderlayWall item5 in list4)
					{
						num11++;
						double rawThicknessMm = item5.RawThicknessMm;
						if (rawThicknessMm < 80.0)
						{
							continue;
						}
						DraftSegment W2LJwj35GGK = Tidl2te9Bem(Htel2Scqsed(item5), 0.1);
						if (W2LJwj35GGK.Length < 350.0)
						{
							continue;
						}
						DraftVector2 draftVector2 = W2LJwj35GGK.Direction.Mt9lgurumdG();
						DraftVector2 draftVector22 = new DraftVector2(0.0 - draftVector2.Y, draftVector2.X);
						DraftVector2 draftVector23 = new DraftVector2(draftVector2.Y, 0.0 - draftVector2.X);
						DraftPoint draftPoint3 = W2LJwj35GGK.Midpoint();
						DraftVector2 draftVector24 = draftPoint2 - draftPoint3;
						DraftVector2 gn3RsClg81XuXEWYix6y_ = ((draftVector24.X * draftVector22.X + draftVector24.Y * draftVector22.Y < 0.0) ? draftVector23 : draftVector22);
						DraftSegment noge7elgqlsPUyYRUQcm_ = W2LJwj35GGK;
						bool flag;
						if (flag = Cq2l28OOOpq(W2LJwj35GGK, gn3RsClg81XuXEWYix6y_, Session.Document.SiteBoundary?.Polygon, list6, num7, num8, num9, num10, ireadOnlyList_))
						{
							aewl2Fm1owP(item5, draftPoint2, out noge7elgqlsPUyYRUQcm_, out gn3RsClg81XuXEWYix6y_);
							noge7elgqlsPUyYRUQcm_ = PvZl2Wj5DYV(noge7elgqlsPUyYRUQcm_, gn3RsClg81XuXEWYix6y_, list6, Session.Document.SiteBoundary?.Polygon);
							noge7elgqlsPUyYRUQcm_ = CEWl2z4QlkZ(noge7elgqlsPUyYRUQcm_, W2LJwj35GGK.Direction);
							gn3RsClg81XuXEWYix6y_ = KeFlfs0GTA5(noge7elgqlsPUyYRUQcm_, W2LJwj35GGK);
						}
						DraftGrid draftGrid = null;
						bool flag2 = Math.Abs(W2LJwj35GGK.Direction.X) <= 0.1;
						bool flag3 = Math.Abs(W2LJwj35GGK.Direction.Y) <= 0.1;
						if (!flag2)
						{
							if (flag3)
							{
								draftGrid = (from grid in source
									where grid.Axis == GridAxis.Y
									orderby Math.Abs(grid.PositionMm - W2LJwj35GGK.Midpoint().Y)
									select grid).FirstOrDefault((DraftGrid grid) => Math.Abs(grid.PositionMm - W2LJwj35GGK.Midpoint().Y) <= 150.0);
							}
						}
						else
						{
							draftGrid = (from grid in source
								where grid.Axis == GridAxis.X
								orderby Math.Abs(grid.PositionMm - W2LJwj35GGK.Midpoint().X)
								select grid).FirstOrDefault((DraftGrid grid) => Math.Abs(grid.PositionMm - W2LJwj35GGK.Midpoint().X) <= 150.0);
						}
						if (draftGrid != null && ((draftGrid.Axis == GridAxis.X && ((num2.HasValue && Math.Abs(draftGrid.PositionMm - num2.Value) < 2.0) || (num3.HasValue && Math.Abs(draftGrid.PositionMm - num3.Value) < 2.0))) || (draftGrid.Axis == GridAxis.Y && ((num4.HasValue && Math.Abs(draftGrid.PositionMm - num4.Value) < 2.0) || (num5.HasValue && Math.Abs(draftGrid.PositionMm - num5.Value) < 2.0)))))
						{
							flag = true;
						}
						double num12;
						double num13;
						if (flag || draftGrid != null || !(rawThicknessMm < 180.0) || item5.ThicknessMm >= 180.0)
						{
							num12 = ((AutoBeamPrimaryWidthMm < 100.0) ? 220.0 : (Math.Round(AutoBeamPrimaryWidthMm / 10.0) * 10.0));
							num13 = ((AutoBeamPrimaryHeightMm < 150.0) ? 350.0 : (Math.Round(AutoBeamPrimaryHeightMm / 10.0) * 10.0));
						}
						else
						{
							num12 = ((AutoBeamSecondaryWidthMm < 50.0) ? 110.0 : (Math.Round(AutoBeamSecondaryWidthMm / 10.0) * 10.0));
							num13 = ((AutoBeamSecondaryHeightMm < 150.0) ? 300.0 : (Math.Round(AutoBeamSecondaryHeightMm / 10.0) * 10.0));
						}
						bool flag4 = flag;
						S7KcvfJGFYvxw9RlDODr s7KcvfJGFYvxw9RlDODr = new S7KcvfJGFYvxw9RlDODr(bool_1: flag4, draftSegment_1: flag4 ? noge7elgqlsPUyYRUQcm_ : W2LJwj35GGK, draftVector2_1: gn3RsClg81XuXEWYix6y_, double_3: num12, double_4: num13, draftGrid_1: draftGrid, double_5: rawThicknessMm);
						list5.Add(s7KcvfJGFYvxw9RlDODr);
						double num14 = x0Tl2EOya5S(item5, GA9l2pnSdQj(s7KcvfJGFYvxw9RlDODr, s7KcvfJGFYvxw9RlDODr.WidthMm), s7KcvfJGFYvxw9RlDODr.WidthMm);
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(153, 18);
						defaultInterpolatedStringHandler.AppendLiteral("WALL level=");
						defaultInterpolatedStringHandler.AppendFormatted(YvKJweMqhb4.Name);
						defaultInterpolatedStringHandler.AppendLiteral(" idx=");
						defaultInterpolatedStringHandler.AppendFormatted(num11);
						defaultInterpolatedStringHandler.AppendLiteral(" type=");
						defaultInterpolatedStringHandler.AppendFormatted(item5.WallTypeName);
						defaultInterpolatedStringHandler.AppendLiteral(" totalW=");
						defaultInterpolatedStringHandler.AppendFormatted(item5.ThicknessMm, "0.###");
						defaultInterpolatedStringHandler.AppendLiteral(" rawW=");
						defaultInterpolatedStringHandler.AppendFormatted(rawThicknessMm, "0.###");
						defaultInterpolatedStringHandler.AppendLiteral(" ");
						defaultInterpolatedStringHandler.AppendLiteral("totalCenter=");
						defaultInterpolatedStringHandler.AppendFormatted(qYKl2OkDDqi(item5.CenterLine));
						defaultInterpolatedStringHandler.AppendLiteral(" rawCenter=");
						defaultInterpolatedStringHandler.AppendFormatted(qYKl2OkDDqi(Htel2Scqsed(item5)));
						defaultInterpolatedStringHandler.AppendLiteral(" ");
						defaultInterpolatedStringHandler.AppendLiteral("rawExt=");
						defaultInterpolatedStringHandler.AppendFormatted(YJcl2qVqfvy(item5.RawExteriorFace));
						defaultInterpolatedStringHandler.AppendLiteral(" rawInt=");
						defaultInterpolatedStringHandler.AppendFormatted(YJcl2qVqfvy(item5.RawInteriorFace));
						defaultInterpolatedStringHandler.AppendLiteral(" canvasWallPolygon=");
						defaultInterpolatedStringHandler.AppendFormatted(WTul2aQv3qF(item5.Polygon));
						defaultInterpolatedStringHandler.AppendLiteral(" ");
						defaultInterpolatedStringHandler.AppendLiteral("class=");
						string value2;
						if (flag)
						{
							value2 = "EXTERIOR";
						}
						else
						{
							value2 = ((draftGrid != null) ? "GRID_MAIN" : "SECONDARY");
						}
						defaultInterpolatedStringHandler.AppendFormatted(value2);
						defaultInterpolatedStringHandler.AppendLiteral(" grid=");
						object obj;
						if (draftGrid == null)
						{
							obj = null;
						}
						else
						{
							obj = draftGrid.Name;
							if (obj != null)
							{
								goto IL_0c65;
							}
						}
						obj = "-";
						goto IL_0c65;
						IL_0c65:
						defaultInterpolatedStringHandler.AppendFormatted((string?)obj);
						defaultInterpolatedStringHandler.AppendLiteral(" ");
						defaultInterpolatedStringHandler.AppendLiteral("section=");
						defaultInterpolatedStringHandler.AppendFormatted(num12, "0");
						defaultInterpolatedStringHandler.AppendLiteral("x");
						defaultInterpolatedStringHandler.AppendFormatted(num13, "0");
						defaultInterpolatedStringHandler.AppendLiteral(" ref=");
						defaultInterpolatedStringHandler.AppendFormatted(qYKl2OkDDqi(s7KcvfJGFYvxw9RlDODr.ReferenceLine));
						defaultInterpolatedStringHandler.AppendLiteral(" center=");
						defaultInterpolatedStringHandler.AppendFormatted(qYKl2OkDDqi(GA9l2pnSdQj(s7KcvfJGFYvxw9RlDODr, s7KcvfJGFYvxw9RlDODr.WidthMm)));
						defaultInterpolatedStringHandler.AppendLiteral(" ");
						defaultInterpolatedStringHandler.AppendLiteral("rawClearance=");
						defaultInterpolatedStringHandler.AppendFormatted(num14, "0.###");
						defaultInterpolatedStringHandler.AppendLiteral(" status=");
						defaultInterpolatedStringHandler.AppendFormatted((num14 >= -1.0) ? "OK" : "OUTSIDE");
						BL6l27C6ODo(defaultInterpolatedStringHandler.ToStringAndClear());
					}
					List<S7KcvfJGFYvxw9RlDODr> list9 = URYl2YKZOwV(list5, 4000.0, 350.0);
					BL6l27C6ODo($"RUNS level={YvKJweMqhb4.Name} drafts={list5.Count} merged={list9.Count}");
					List<(SectionProfile, DraftSegment, S7KcvfJGFYvxw9RlDODr, ElementAlignment)> list10 = new List<(SectionProfile, DraftSegment, S7KcvfJGFYvxw9RlDODr, ElementAlignment)>();
					foreach (S7KcvfJGFYvxw9RlDODr llTJwTNit7Z in list9)
					{
						ElementAlignment elementAlignment = ElementAlignment.Center;
						DraftSegment HjnJw3Eeafv = llTJwTNit7Z.ReferenceLine;
						if (llTJwTNit7Z.AlignExterior)
						{
							DraftVector2 draftVector25 = llTJwTNit7Z.ReferenceLine.Direction.Mt9lgurumdG();
							DraftVector2 other = new DraftVector2(0.0 - draftVector25.Y, draftVector25.X);
							elementAlignment = ((!(llTJwTNit7Z.InwardNormal.Dot(other) < 0.0)) ? ElementAlignment.LeftFace : ElementAlignment.RightFace);
						}
						if (list3.Any((DraftSegment existing) => viflfn3EEWE(existing, HjnJw3Eeafv, 150.0)))
						{
							continue;
						}
						string jGNJwZuBFqn = $"D{llTJwTNit7Z.WidthMm:0}x{llTJwTNit7Z.HeightMm:0}";
						SectionProfile sectionProfile2 = Session.Document.Sections.FirstOrDefault((SectionProfile section) =>
						{
							if (!section.Supports(StructuralElementCategory.Beam))
							{
								return false;
							}
							if (section.Name.Equals(jGNJwZuBFqn, StringComparison.OrdinalIgnoreCase))
							{
								return true;
							}
							return Math.Abs(section.WidthMm - llTJwTNit7Z.WidthMm) < 2.0 && Math.Abs(section.DepthMm - llTJwTNit7Z.HeightMm) < 2.0;
						});
						if (sectionProfile2 == null)
						{
							sectionProfile2 = new SectionProfile(DraftSectionId.vGflqhjadgl(), jGNJwZuBFqn, SectionShape.Rectangular, SectionProfileUsage.Beam, llTJwTNit7Z.WidthMm, llTJwTNit7Z.HeightMm, 0.0, null, SelectedDefaultBeamFamily);
							Session.Document.RROlqzT9USG(sectionProfile2);
							bPyl0HjiVlV();
						}
						list10.Add((sectionProfile2, HjnJw3Eeafv, llTJwTNit7Z, elementAlignment));
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(52, 7);
						defaultInterpolatedStringHandler2.AppendLiteral("CANDIDATE level=");
						defaultInterpolatedStringHandler2.AppendFormatted(YvKJweMqhb4.Name);
						defaultInterpolatedStringHandler2.AppendLiteral(" class=");
						string value3;
						if (llTJwTNit7Z.AlignExterior)
						{
							value3 = "EXTERIOR";
						}
						else
						{
							value3 = ((llTJwTNit7Z.MatchedGrid == null) ? "SECONDARY" : "GRID_MAIN");
						}
						defaultInterpolatedStringHandler2.AppendFormatted(value3);
						defaultInterpolatedStringHandler2.AppendLiteral(" ");
						defaultInterpolatedStringHandler2.AppendLiteral("align=");
						defaultInterpolatedStringHandler2.AppendFormatted(elementAlignment);
						defaultInterpolatedStringHandler2.AppendLiteral(" grid=");
						DraftGrid? matchedGrid = llTJwTNit7Z.MatchedGrid;
						object obj2;
						if (matchedGrid == null)
						{
							obj2 = null;
						}
						else
						{
							obj2 = matchedGrid.Name;
							if (obj2 != null)
							{
								goto IL_127a;
							}
						}
						obj2 = "-";
						goto IL_127a;
						IL_127a:
						defaultInterpolatedStringHandler2.AppendFormatted((string?)obj2);
						defaultInterpolatedStringHandler2.AppendLiteral(" section=");
						defaultInterpolatedStringHandler2.AppendFormatted(sectionProfile2.WidthMm, "0.###");
						defaultInterpolatedStringHandler2.AppendLiteral("x");
						defaultInterpolatedStringHandler2.AppendFormatted(sectionProfile2.DepthMm, "0.###");
						defaultInterpolatedStringHandler2.AppendLiteral(" line=");
						defaultInterpolatedStringHandler2.AppendFormatted(qYKl2OkDDqi(HjnJw3Eeafv));
						BL6l27C6ODo(defaultInterpolatedStringHandler2.ToStringAndClear());
					}
					if (list10.Count <= 0)
					{
						continue;
					}
					List<DraftSegment> list11 = AutoStructureGenerator.v0aMsu6bcB7(list10.Select(((SectionProfile Sec, DraftSegment Line, S7KcvfJGFYvxw9RlDODr Run, ElementAlignment Alignment) c) => c.Line).ToList());
					for (int num15 = 0; num15 < list10.Count; num15++)
					{
						DraftSegment draftSegment = ((num15 >= list11.Count) ? list10[num15].Item2 : list11[num15]);
						if (!(draftSegment.Length >= 80.0))
						{
							continue;
						}
						SectionProfile item = list10[num15].Item1;
						ElementAlignment item2 = list10[num15].Item4;
						UnderlayWall underlayWall2 = BjCl24xpM21(list4, draftSegment);
						double num16 = ((underlayWall2 == null) ? double.NaN : x0Tl2EOya5S(underlayWall2, draftSegment, item.WidthMm));
						IReadOnlyList<DraftPoint> ienumerable_ = iXpl2KfpgFT(draftSegment, item.WidthMm);
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(97, 10);
						defaultInterpolatedStringHandler3.AppendLiteral("FINAL level=");
						defaultInterpolatedStringHandler3.AppendFormatted(YvKJweMqhb4.Name);
						defaultInterpolatedStringHandler3.AppendLiteral(" class=");
						string value4;
						if (list10[num15].Item3.AlignExterior)
						{
							value4 = "EXTERIOR";
						}
						else
						{
							value4 = ((list10[num15].Item3.MatchedGrid == null) ? "SECONDARY" : "GRID_MAIN");
						}
						defaultInterpolatedStringHandler3.AppendFormatted(value4);
						defaultInterpolatedStringHandler3.AppendLiteral(" ");
						defaultInterpolatedStringHandler3.AppendLiteral("section=");
						defaultInterpolatedStringHandler3.AppendFormatted(item.WidthMm, "0.###");
						defaultInterpolatedStringHandler3.AppendLiteral("x");
						defaultInterpolatedStringHandler3.AppendFormatted(item.DepthMm, "0.###");
						defaultInterpolatedStringHandler3.AppendLiteral(" line=");
						defaultInterpolatedStringHandler3.AppendFormatted(qYKl2OkDDqi(draftSegment));
						defaultInterpolatedStringHandler3.AppendLiteral(" canvasBeamFootprint=");
						defaultInterpolatedStringHandler3.AppendFormatted(WTul2aQv3qF(ienumerable_));
						defaultInterpolatedStringHandler3.AppendLiteral(" ");
						defaultInterpolatedStringHandler3.AppendLiteral("nearestWall=");
						object obj3;
						if (underlayWall2 == null)
						{
							obj3 = null;
						}
						else
						{
							obj3 = underlayWall2.WallTypeName;
							if (obj3 != null)
							{
								goto IL_0699;
							}
						}
						obj3 = "-";
						goto IL_0699;
						IL_0699:
						defaultInterpolatedStringHandler3.AppendFormatted((string?)obj3);
						defaultInterpolatedStringHandler3.AppendLiteral(" rawW=");
						object obj4;
						if (underlayWall2 != null)
						{
							obj4 = underlayWall2.RawThicknessMm.ToString("0.###", CultureInfo.InvariantCulture);
							if (obj4 != null)
							{
								goto IL_06d5;
							}
						}
						else
						{
							obj4 = null;
						}
						obj4 = "-";
						goto IL_06d5;
						IL_06d5:
						defaultInterpolatedStringHandler3.AppendFormatted((string?)obj4);
						defaultInterpolatedStringHandler3.AppendLiteral(" ");
						defaultInterpolatedStringHandler3.AppendLiteral("rawClearance=");
						defaultInterpolatedStringHandler3.AppendFormatted((!double.IsNaN(num16)) ? num16.ToString("0.###", CultureInfo.InvariantCulture) : "-");
						defaultInterpolatedStringHandler3.AppendLiteral(" ");
						defaultInterpolatedStringHandler3.AppendLiteral("status=");
						defaultInterpolatedStringHandler3.AppendFormatted((!double.IsNaN(num16) && !(num16 >= -1.0)) ? "OUTSIDE" : "OK");
						BL6l27C6ODo(defaultInterpolatedStringHandler3.ToStringAndClear());
						BeamElement yt13eglalaLmuXREb6Na_ = new BeamElement(DraftEntityId.tUjlq3yy5Z6(), YvKJweMqhb4.Id, item.Id, draftSegment, item2);
						list2.Add(new AddElementCommand(yt13eglalaLmuXREb6Na_, "Tạo dầm " + item.Name));
						list3.Add(draftSegment);
						num++;
					}
				}
				if (list2.Count <= 0)
				{
					BL6l27C6ODo("RUN_END created=0");
					StatusText = "Không có dầm mới nào cần tạo từ tường (đã có đủ hoặc không tìm thấy).";
					return;
				}
				Session.jsllAo6DhwW(new CompositeDraftCommand("Dựng dầm từ tường kiến trúc", list2));
				BL6l27C6ODo($"RUN_END created={num}");
				JmolfhMMIkd($"Đã tự động tạo {num} dầm theo vị trí và bề dày tường kiến trúc.");
			}
			else
			{
				StatusText = "Chưa có dữ liệu tường kiến trúc từ Revit Link. Vui lòng nhận dữ liệu từ file Link trước.";
			}
		}
		catch (Exception ex)
		{
			BL6l27C6ODo($"RUN_ERROR {ex}");
			StatusText = "Lỗi khi dựng dầm từ link kiến trúc: " + ex.Message;
			Trace.WriteLine($"[TownhouseWorkspaceViewModel] Error in AutoGenerateBeamsFromLinkWalls: {ex}");
		}
	}

	private static IReadOnlyList<DraftPolygon> Oeel2yUGxkV(LinkUnderlayData linkUnderlayData_0)
	{
		return (from polygon in linkUnderlayData_0.Floors.Where((UnderlayFloor floor) => floor.OuterBoundary != null && floor.OuterBoundary.Count >= 3).Select((UnderlayFloor floor) =>
			{
				try
				{
					return new DraftPolygon(floor.OuterBoundary);
				}
				catch
				{
					return (DraftPolygon)null;
				}
			})
			where polygon != null && !polygon.CoWlaUhVXPP()
			select (polygon) into polygon
			orderby polygon.AreaSquareMm descending
			select polygon).ToList();
	}

	private static DraftSegment Htel2Scqsed(UnderlayWall underlayWall_0)
	{
		if (!underlayWall_0.RawExteriorFace.HasValue || !underlayWall_0.RawInteriorFace.HasValue)
		{
			return underlayWall_0.RawCenterLine;
		}
		DraftSegment value = underlayWall_0.RawExteriorFace.Value;
		DraftSegment draftSegment = underlayWall_0.RawInteriorFace.Value;
		double num = value.Start.ED3lgIV0hQa(draftSegment.Start) + value.End.ED3lgIV0hQa(draftSegment.End);
		if (value.Start.ED3lgIV0hQa(draftSegment.End) + value.End.ED3lgIV0hQa(draftSegment.Start) < num)
		{
			draftSegment = new DraftSegment(draftSegment.End, draftSegment.Start);
		}
		return new DraftSegment(Midpoint(value.Start, draftSegment.Start), Midpoint(value.End, draftSegment.End));
	}

	private static DraftSegment PvZl2Wj5DYV(DraftSegment draftSegment_0, DraftVector2 draftVector2_0, IReadOnlyList<(DraftPoint, double, double, double)> levelColumns, DraftPolygon? draftPolygon_0, double double_27 = 600.0)
	{
		DraftVector2 draftVector2 = draftSegment_0.Direction.Mt9lgurumdG();
		bool flag = Math.Abs(draftVector2.X) <= 0.15;
		bool flag2 = Math.Abs(draftVector2.Y) <= 0.15;
		if (levelColumns != null && levelColumns.Count > 0)
		{
			if (!flag)
			{
				if (flag2)
				{
					double x1TJwGX8bkX = draftSegment_0.Midpoint().Y;
					double MMaJwhgmOJo = Math.Min(draftSegment_0.Start.X, draftSegment_0.End.X);
					double Yq4JwwGhvDE = Math.Max(draftSegment_0.Start.X, draftSegment_0.End.X);
					List<(DraftPoint, double, double, double)> list = levelColumns.Where(((DraftPoint Center, double Width, double Depth, double Rotation) c) => !(Math.Abs(c.Center.Y - x1TJwGX8bkX) > double_27) && c.Center.X >= MMaJwhgmOJo - double_27 && c.Center.X <= Yq4JwwGhvDE + double_27).ToList();
					if (list.Count > 0)
					{
						double double_28 = ((draftVector2_0.Y >= 0.0) ? list.Min(((DraftPoint Center, double Width, double Depth, double Rotation) c) => c.Center.Y - c.Depth * 0.5) : list.Max(((DraftPoint Center, double Width, double Depth, double Rotation) c) => c.Center.Y + c.Depth * 0.5));
						return new DraftSegment(new DraftPoint(draftSegment_0.Start.X, double_28), new DraftPoint(draftSegment_0.End.X, double_28));
					}
				}
			}
			else
			{
				double LRgJwJsoxoe = draftSegment_0.Midpoint().X;
				double vbRJwD5ERpC = Math.Min(draftSegment_0.Start.Y, draftSegment_0.End.Y);
				double yuUJwb43TGi = Math.Max(draftSegment_0.Start.Y, draftSegment_0.End.Y);
				List<(DraftPoint, double, double, double)> list2 = levelColumns.Where(((DraftPoint Center, double Width, double Depth, double Rotation) c) => !(Math.Abs(c.Center.X - LRgJwJsoxoe) > double_27) && c.Center.Y >= vbRJwD5ERpC - double_27 && c.Center.Y <= yuUJwb43TGi + double_27).ToList();
				if (list2.Count > 0)
				{
					double double_29 = ((draftVector2_0.X >= 0.0) ? list2.Min(((DraftPoint Center, double Width, double Depth, double Rotation) c) => c.Center.X - c.Width * 0.5) : list2.Max(((DraftPoint Center, double Width, double Depth, double Rotation) c) => c.Center.X + c.Width * 0.5));
					return new DraftSegment(new DraftPoint(double_29, draftSegment_0.Start.Y), new DraftPoint(double_29, draftSegment_0.End.Y));
				}
			}
		}
		if (draftPolygon_0 != null && draftPolygon_0.Vertices.Count >= 3)
		{
			DraftPoint draftPoint2 = draftSegment_0.Midpoint();
			for (int num = 0; num < draftPolygon_0.Vertices.Count; num++)
			{
				DraftPoint draftPoint3 = draftPolygon_0.Vertices[num];
				DraftPoint loI0k5lg2Z3RJo5lEPGj_ = draftPolygon_0.Vertices[(num + 1) % draftPolygon_0.Vertices.Count];
				DraftSegment draftSegment = new DraftSegment(draftPoint3, loI0k5lg2Z3RJo5lEPGj_);
				if (!(draftSegment.Length >= 100.0))
				{
					continue;
				}
				DraftVector2 draftVector22 = draftSegment.Direction.Mt9lgurumdG();
				if (Math.Abs(draftVector2.Dot(draftVector22)) >= 0.95)
				{
					DraftVector2 other = new DraftVector2(0.0 - draftVector22.Y, draftVector22.X);
					if (Math.Abs((draftPoint2 - draftPoint3).Dot(other)) <= double_27)
					{
						DraftPoint draftPoint_2 = draftPoint3 + draftVector22 * (draftSegment_0.Start - draftPoint3).Dot(draftVector22);
						DraftPoint draftPoint_3 = draftPoint3 + draftVector22 * (draftSegment_0.End - draftPoint3).Dot(draftVector22);
						return new DraftSegment(draftPoint_2, draftPoint_3);
					}
				}
			}
		}
		return draftSegment_0;
	}

	private static bool Cq2l28OOOpq(DraftSegment draftSegment_0, DraftVector2 draftVector2_0, DraftPolygon? siteBoundary, IReadOnlyList<(DraftPoint, double, double, double)> columns, double double_27, double double_28, double double_29, double double_30, IReadOnlyList<DraftPoint> ireadOnlyList_3)
	{
		DraftVector2 draftVector2 = draftSegment_0.Direction.Mt9lgurumdG();
		bool flag = Math.Abs(draftVector2.X) <= 0.15;
		bool flag2 = Math.Abs(draftVector2.Y) <= 0.15;
		DraftPoint draftPoint2 = draftSegment_0.Midpoint();
		_ = -draftVector2_0;
		if (siteBoundary != null && siteBoundary.Vertices.Count >= 3)
		{
			for (int i = 0; i < siteBoundary.Vertices.Count; i++)
			{
				DraftPoint draftPoint3 = siteBoundary.Vertices[i];
				DraftPoint loI0k5lg2Z3RJo5lEPGj_ = siteBoundary.Vertices[(i + 1) % siteBoundary.Vertices.Count];
				DraftSegment draftSegment = new DraftSegment(draftPoint3, loI0k5lg2Z3RJo5lEPGj_);
				if (!(draftSegment.Length >= 100.0))
				{
					continue;
				}
				DraftVector2 other = draftSegment.Direction.Mt9lgurumdG();
				if (Math.Abs(draftVector2.Dot(other)) >= 0.9)
				{
					DraftVector2 other2 = new DraftVector2(0.0 - other.Y, other.X);
					if (Math.Abs((draftPoint2 - draftPoint3).Dot(other2)) <= 300.0)
					{
						return true;
					}
				}
			}
		}
		if (columns != null && columns.Count > 0)
		{
			double num = columns.Min(((DraftPoint Center, double Width, double Depth, double Rotation) c) => c.Center.X - c.Width * 0.5);
			double num2 = columns.Max(((DraftPoint Center, double Width, double Depth, double Rotation) c) => c.Center.X + c.Width * 0.5);
			double num3 = columns.Min(((DraftPoint Center, double Width, double Depth, double Rotation) c) => c.Center.Y - c.Depth * 0.5);
			double num4 = columns.Max(((DraftPoint Center, double Width, double Depth, double Rotation) c) => c.Center.Y + c.Depth * 0.5);
			if (flag && (!(Math.Abs(draftPoint2.X - num) > 300.0) || Math.Abs(draftPoint2.X - num2) <= 300.0))
			{
				return true;
			}
			if (flag2 && (!(Math.Abs(draftPoint2.Y - num3) > 300.0) || Math.Abs(draftPoint2.Y - num4) <= 300.0))
			{
				return true;
			}
		}
		if (!flag || (Math.Abs(draftPoint2.X - double_27) > 250.0 && !(Math.Abs(draftPoint2.X - double_28) <= 250.0)))
		{
			if (!flag2 || (!(Math.Abs(draftPoint2.Y - double_29) <= 250.0) && !(Math.Abs(draftPoint2.Y - double_30) <= 250.0)))
			{
				return false;
			}
			return true;
		}
		return true;
	}

	private static void Dbll25TwBb2(List<S7KcvfJGFYvxw9RlDODr> list_4, IReadOnlyList<DraftPolygon> ireadOnlyList_3, double double_27, double double_28)
	{
		if (ireadOnlyList_3.Count == 0)
		{
			return;
		}
		List<S7KcvfJGFYvxw9RlDODr> list = new List<S7KcvfJGFYvxw9RlDODr>();
		foreach (IGrouping<DraftEntityId, S7KcvfJGFYvxw9RlDODr> item in from draft in list_4
			where !draft.AlignExterior && draft.MatchedGrid != null
			group draft by draft.MatchedGrid.Id)
		{
			DraftGrid matchedGrid = item.First().MatchedGrid;
			List<DraftSegment> list2 = new List<DraftSegment>();
			foreach (S7KcvfJGFYvxw9RlDODr item2 in item)
			{
				DraftPoint loI0k5lg2Z3RJo5lEPGj_ = item2.ReferenceLine.Midpoint();
				if (ChTl21EBglL(matchedGrid, ireadOnlyList_3, loI0k5lg2Z3RJo5lEPGj_, out var YNXJwrpr3Yo) && !list2.Any((DraftSegment existing) => viflfn3EEWE(existing, YNXJwrpr3Yo, 5.0)))
				{
					DraftVector2 gn3RsClg81XuXEWYix6y_ = ((matchedGrid.Axis != GridAxis.X) ? new DraftVector2(0.0, 1.0) : new DraftVector2(1.0, 0.0));
					list.Add(new S7KcvfJGFYvxw9RlDODr(YNXJwrpr3Yo, bool_1: false, gn3RsClg81XuXEWYix6y_, double_27, double_28, matchedGrid, double_27));
					list2.Add(YNXJwrpr3Yo);
				}
			}
		}
		list_4.AddRange(list);
	}

	private static bool logl2ulWBNm(DraftGrid draftGrid_0, DraftPolygon draftPolygon_0, DraftPoint draftPoint_0, out DraftSegment draftSegment_0)
	{
		draftSegment_0 = default;
		List<double> list = new List<double>();
		IReadOnlyList<DraftPoint> vertices = draftPolygon_0.Vertices;
		for (int i = 0; i < vertices.Count; i++)
		{
			DraftPoint draftPoint2 = vertices[i];
			DraftPoint draftPoint3 = vertices[(i + 1) % vertices.Count];
			if (draftGrid_0.Axis == GridAxis.X)
			{
				double num = draftPoint3.X - draftPoint2.X;
				if (Math.Abs(num) > 0.001)
				{
					double num2 = (draftGrid_0.PositionMm - draftPoint2.X) / num;
					if (!(num2 < -0.0001) && num2 <= 1.0001)
					{
						list.Add(draftPoint2.Y + (draftPoint3.Y - draftPoint2.Y) * num2);
					}
				}
				else if (Math.Abs(draftPoint2.X - draftGrid_0.PositionMm) <= 1.0)
				{
					list.Add(draftPoint2.Y);
					list.Add(draftPoint3.Y);
				}
				continue;
			}
			double num3 = draftPoint3.Y - draftPoint2.Y;
			if (!(Math.Abs(num3) <= 0.001))
			{
				double num4 = (draftGrid_0.PositionMm - draftPoint2.Y) / num3;
				if (num4 >= -0.0001 && num4 <= 1.0001)
				{
					list.Add(draftPoint2.X + (draftPoint3.X - draftPoint2.X) * num4);
				}
			}
			else if (Math.Abs(draftPoint2.Y - draftGrid_0.PositionMm) <= 1.0)
			{
				list.Add(draftPoint2.X);
				list.Add(draftPoint3.X);
			}
		}
		List<double> list2 = list.OrderBy((double value) => value).Aggregate(new List<double>(), (List<double> result, double value) =>
		{
			if (result.Count == 0 || !(Math.Abs(result[result.Count - 1] - value) <= 1.0))
			{
				result.Add(value);
			}
			return result;
		});
		if (list2.Count < 2)
		{
			return false;
		}
		double O7OJw0JH0Re = ((draftGrid_0.Axis != GridAxis.X) ? draftPoint_0.X : draftPoint_0.Y);
		List<(double, double)> list3 = new List<(double, double)>();
		for (int num5 = 0; num5 < list2.Count - 1; num5++)
		{
			double num6 = list2[num5];
			double num7 = list2[num5 + 1];
			if (!(num7 - num6 < 10.0))
			{
				double num8 = (num6 + num7) * 0.5;
				DraftPoint point = ((draftGrid_0.Axis != GridAxis.X) ? new DraftPoint(num8, draftGrid_0.PositionMm) : new DraftPoint(draftGrid_0.PositionMm, num8));
				if (draftPolygon_0.Contains(point))
				{
					list3.Add((num6, num7));
				}
			}
		}
		if (list3.Count == 0)
		{
			return false;
		}
		(double, double) tuple = list3.OrderBy(((double Start, double End) interval) =>
		{
			if (!(O7OJw0JH0Re >= interval.Start))
			{
				return interval.Start - O7OJw0JH0Re;
			}
			return (!(O7OJw0JH0Re <= interval.End)) ? (O7OJw0JH0Re - interval.End) : 0.0;
		}).First();
		draftSegment_0 = ((draftGrid_0.Axis == GridAxis.X) ? new DraftSegment(new DraftPoint(draftGrid_0.PositionMm, tuple.Item1), new DraftPoint(draftGrid_0.PositionMm, tuple.Item2)) : new DraftSegment(new DraftPoint(tuple.Item1, draftGrid_0.PositionMm), new DraftPoint(tuple.Item2, draftGrid_0.PositionMm)));
		return true;
	}

	private static bool ChTl21EBglL(DraftGrid draftGrid_0, IReadOnlyList<DraftPolygon> ireadOnlyList_3, DraftPoint draftPoint_0, out DraftSegment draftSegment_0)
	{
		draftSegment_0 = default;
		List<(double, double)> list = new List<(double, double)>();
		foreach (DraftPolygon item in ireadOnlyList_3)
		{
			if (logl2ulWBNm(draftGrid_0, item, draftPoint_0, out var draftSegment_1))
			{
				double val = ((draftGrid_0.Axis != GridAxis.X) ? draftSegment_1.Start.X : draftSegment_1.Start.Y);
				double val2 = ((draftGrid_0.Axis != GridAxis.X) ? draftSegment_1.End.X : draftSegment_1.End.Y);
				list.Add((Math.Min(val, val2), Math.Max(val, val2)));
			}
		}
		if (list.Count != 0)
		{
			List<(double, double)> list2 = new List<(double, double)>();
			foreach (var item2 in list.OrderBy(((double Start, double End) item) => item.Start))
			{
				if (list2.Count == 0 || !(item2.Item1 <= list2[list2.Count - 1].Item2 + 10.0))
				{
					list2.Add(item2);
					continue;
				}
				(double, double) tuple = list2[list2.Count - 1];
				list2[list2.Count - 1] = (tuple.Item1, Math.Max(tuple.Item2, item2.Item2));
			}
			double s5pJwfOsheS = ((draftGrid_0.Axis != GridAxis.X) ? draftPoint_0.X : draftPoint_0.Y);
			(double, double) tuple2 = list2.OrderBy(((double Start, double End) interval) =>
			{
				if (!(s5pJwfOsheS >= interval.Start))
				{
					return interval.Start - s5pJwfOsheS;
				}
				return (!(s5pJwfOsheS <= interval.End)) ? (s5pJwfOsheS - interval.End) : 0.0;
			}).First();
			draftSegment_0 = ((draftGrid_0.Axis != GridAxis.X) ? new DraftSegment(new DraftPoint(tuple2.Item1, draftGrid_0.PositionMm), new DraftPoint(tuple2.Item2, draftGrid_0.PositionMm)) : new DraftSegment(new DraftPoint(draftGrid_0.PositionMm, tuple2.Item1), new DraftPoint(draftGrid_0.PositionMm, tuple2.Item2)));
			return true;
		}
		return false;
	}

	private static DraftPoint Midpoint(DraftPoint first, DraftPoint second)
	{
		return new DraftPoint((first.X + second.X) * 0.5, (first.Y + second.Y) * 0.5);
	}

	private static void BL6l27C6ODo(string string_18)
	{
		try
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs");
			Directory.CreateDirectory(text);
			File.AppendAllText(Path.Combine(text, "Townhouse_BeamGeometry.log"), $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] {string_18}{Environment.NewLine}", new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		}
		catch
		{
		}
	}

	private static string qYKl2OkDDqi(DraftSegment draftSegment_0)
	{
		return Dewl2gUVbe6(draftSegment_0.Start) + "->" + Dewl2gUVbe6(draftSegment_0.End);
	}

	private static string YJcl2qVqfvy(DraftSegment? nullable_9)
	{
		if (nullable_9.HasValue)
		{
			return qYKl2OkDDqi(nullable_9.Value);
		}
		return "-";
	}

	private static string Dewl2gUVbe6(DraftPoint draftPoint_0)
	{
		return string.Format(CultureInfo.InvariantCulture, "({0:0.###},{1:0.###})", draftPoint_0.X, draftPoint_0.Y);
	}

	private static string WTul2aQv3qF(IEnumerable<DraftPoint> ienumerable_0)
	{
		return string.Join(";", ienumerable_0.Select(Dewl2gUVbe6));
	}

	private static IReadOnlyList<DraftPoint> iXpl2KfpgFT(DraftSegment draftSegment_0, double double_27)
	{
		DraftVector2 draftVector2 = draftSegment_0.Direction.Mt9lgurumdG();
		DraftVector2 draftVector22 = new DraftVector2(0.0 - draftVector2.Y, draftVector2.X) * (double_27 * 0.5);
		return new DraftPoint[4]
		{
			draftSegment_0.Start - draftVector22,
			draftSegment_0.End - draftVector22,
			draftSegment_0.End + draftVector22,
			draftSegment_0.Start + draftVector22
		};
	}

	private static double x0Tl2EOya5S(UnderlayWall underlayWall_0, DraftSegment draftSegment_0, double double_27)
	{
		DraftSegment draftSegment = Tidl2te9Bem(Htel2Scqsed(underlayWall_0), 0.1);
		if (!(draftSegment.Length >= 1.0) || !(draftSegment_0.Length >= 1.0))
		{
			return double.NaN;
		}
		DraftVector2 draftVector2 = draftSegment.Direction.Mt9lgurumdG();
		DraftVector2 other = draftSegment_0.Direction.Mt9lgurumdG();
		if (Math.Abs(draftVector2.Dot(other)) >= 0.98)
		{
			DraftVector2 other2 = new DraftVector2(0.0 - draftVector2.Y, draftVector2.X);
			double num = Math.Abs((draftSegment_0.Midpoint() - draftSegment.Midpoint()).Dot(other2));
			if (!(num > 20.0))
			{
				num = 0.0;
			}
			return underlayWall_0.RawThicknessMm * 0.5 - num - double_27 * 0.5;
		}
		return double.NaN;
	}

	private static UnderlayWall? BjCl24xpM21(IEnumerable<UnderlayWall> ienumerable_0, DraftSegment draftSegment_0)
	{
		if (draftSegment_0.Length >= 1.0)
		{
			DraftVector2 other = draftSegment_0.Direction.Mt9lgurumdG();
			UnderlayWall result = null;
			double num = double.MaxValue;
			{
				foreach (UnderlayWall item in ienumerable_0)
				{
					DraftSegment draftSegment = Tidl2te9Bem(Htel2Scqsed(item), 0.1);
					if (draftSegment.Length < 1.0)
					{
						continue;
					}
					DraftVector2 other2 = draftSegment.Direction.Mt9lgurumdG();
					if (Math.Abs(other.Dot(other2)) < 0.98)
					{
						continue;
					}
					DraftVector2 other3 = new DraftVector2(0.0 - other.Y, other.X);
					double num2 = Math.Abs((draftSegment.Midpoint() - draftSegment_0.Midpoint()).Dot(other3));
					double val = (draftSegment.Start - draftSegment_0.Start).Dot(other);
					double val2 = (draftSegment.End - draftSegment_0.Start).Dot(other);
					double num3 = Math.Min(val, val2);
					double num4 = Math.Max(val, val2);
					double num5;
					if (num3 <= draftSegment_0.Length)
					{
						num5 = ((num4 >= 0.0) ? 0.0 : (0.0 - num4));
					}
					else
					{
						num5 = num3 - draftSegment_0.Length;
					}
					if (!(num5 > 1200.0))
					{
						double num6 = num2 + num5 * 0.1;
						if (!(num6 >= num))
						{
							num = num6;
							result = item;
						}
					}
				}
				return result;
			}
		}
		return null;
	}

	private static bool C7fl2olWFZa(UnderlayWall underlayWall_0, IReadOnlyList<DraftPolygon> ireadOnlyList_3, out DraftSegment draftSegment_0, out DraftVector2 draftVector2_0, out int int_3, out int int_4)
	{
		DraftSegment draftSegment = Htel2Scqsed(underlayWall_0);
		double rawThicknessMm = underlayWall_0.RawThicknessMm;
		DraftVector2 draftVector2 = draftSegment.Direction.Mt9lgurumdG();
		DraftVector2 draftVector22 = new DraftVector2(0.0 - draftVector2.Y, draftVector2.X);
		DraftSegment draftSegment2 = underlayWall_0.RawExteriorFace ?? G1DlfV0Slft(draftSegment, draftVector22 * (rawThicknessMm * 0.5));
		DraftSegment draftSegment3 = underlayWall_0.RawInteriorFace ?? G1DlfV0Slft(draftSegment, -draftVector22 * (rawThicknessMm * 0.5));
		double num = Math.Max(75.0, rawThicknessMm + 25.0);
		double[] array = new double[5] { 0.1, 0.25, 0.5, 0.75, 0.9 };
		DraftSegment draftSegment4 = draftSegment;
		DraftVector2 draftVector23 = draftVector22;
		int num2 = 0;
		int num3 = 0;
		DraftSegment[] array2 = new DraftSegment[2] { draftSegment2, draftSegment3 };
		for (int i = 0; i < array2.Length; i++)
		{
			DraftSegment draftSegment5 = array2[i];
			DraftVector2 draftVector24 = draftSegment5.Midpoint() - draftSegment.Midpoint();
			if (!(draftVector24.Length >= 1.0))
			{
				continue;
			}
			DraftVector2 draftVector25 = draftVector24.Mt9lgurumdG();
			int num4 = 0;
			int num5 = 0;
			double[] array3 = array;
			foreach (double double_ in array3)
			{
				DraftPoint draftPoint2 = qmul2kQAEE0(draftSegment5, double_);
				DraftPoint loI0k5lg2Z3RJo5lEPGj_ = draftPoint2 + draftVector25 * 50.0;
				DraftPoint draftPoint_2 = draftPoint2 - draftVector25 * num;
				bool flag = odHl2AkaPRK(ireadOnlyList_3, draftPoint_2);
				if (flag)
				{
					num5++;
				}
				if (flag && !odHl2AkaPRK(ireadOnlyList_3, loI0k5lg2Z3RJo5lEPGj_))
				{
					num4++;
				}
			}
			if (num4 >= num2 && (num4 != num2 || num5 > num3))
			{
				draftSegment4 = draftSegment5;
				draftVector23 = draftVector25;
				num2 = num4;
				num3 = num5;
			}
		}
		if (num2 < 2)
		{
			draftSegment_0 = draftSegment;
			draftVector2_0 = draftVector22;
			int_3 = num2;
			int_4 = num3;
			return false;
		}
		draftSegment_0 = draftSegment4;
		draftVector2_0 = -draftVector23;
		int_3 = num2;
		int_4 = num3;
		return true;
	}

	private static DraftPoint qmul2kQAEE0(DraftSegment draftSegment_0, double double_27)
	{
		double num = Math.Max(0.0, Math.Min(1.0, double_27));
		return new DraftPoint(draftSegment_0.Start.X + (draftSegment_0.End.X - draftSegment_0.Start.X) * num, draftSegment_0.Start.Y + (draftSegment_0.End.Y - draftSegment_0.Start.Y) * num);
	}

	private static bool odHl2AkaPRK(IReadOnlyList<DraftPolygon> ireadOnlyList_3, DraftPoint draftPoint_0)
	{
		return ireadOnlyList_3.Any((DraftPolygon envelope) => envelope.Contains(draftPoint_0));
	}

	private static void aewl2Fm1owP(UnderlayWall underlayWall_0, DraftPoint draftPoint_0, out DraftSegment draftSegment_0, out DraftVector2 draftVector2_0)
	{
		DraftSegment draftSegment_1 = Htel2Scqsed(underlayWall_0);
		double rawThicknessMm = underlayWall_0.RawThicknessMm;
		DraftVector2 draftVector2 = draftSegment_1.Direction.Mt9lgurumdG();
		DraftVector2 draftVector22 = new DraftVector2(0.0 - draftVector2.Y, draftVector2.X);
		DraftSegment draftSegment = underlayWall_0.RawExteriorFace ?? G1DlfV0Slft(draftSegment_1, draftVector22 * (rawThicknessMm * 0.5));
		DraftSegment draftSegment2 = underlayWall_0.RawInteriorFace ?? G1DlfV0Slft(draftSegment_1, -draftVector22 * (rawThicknessMm * 0.5));
		draftSegment_0 = ((draftSegment.Midpoint().ED3lgIV0hQa(draftPoint_0) < draftSegment2.Midpoint().ED3lgIV0hQa(draftPoint_0)) ? draftSegment2 : draftSegment);
		draftVector2_0 = (draftSegment_1.Midpoint() - draftSegment_0.Midpoint()).Mt9lgurumdG();
	}

	private static List<S7KcvfJGFYvxw9RlDODr> URYl2YKZOwV(IEnumerable<S7KcvfJGFYvxw9RlDODr> ienumerable_0, double double_27, double double_28)
	{
		List<S7KcvfJGFYvxw9RlDODr> list = (from item in ienumerable_0
			orderby item.ReferenceLine.Start.X, item.ReferenceLine.Start.Y
			select item).ToList();
		bool flag;
		do
		{
			flag = false;
			for (int num = 0; num < list.Count; num++)
			{
				if (flag)
				{
					break;
				}
				for (int num2 = num + 1; num2 < list.Count; num2++)
				{
					if (MZsl2dRHnwX(list[num], list[num2], double_27, double_28, out S7KcvfJGFYvxw9RlDODr s7KcvfJGFYvxw9RlDODr_))
					{
						list[num] = s7KcvfJGFYvxw9RlDODr_;
						list.RemoveAt(num2);
						flag = true;
						break;
					}
				}
			}
		}
		while (flag);
		return list;
	}

	private static bool MZsl2dRHnwX(S7KcvfJGFYvxw9RlDODr s7KcvfJGFYvxw9RlDODr_0, S7KcvfJGFYvxw9RlDODr s7KcvfJGFYvxw9RlDODr_1, double double_27, double double_28, out S7KcvfJGFYvxw9RlDODr s7KcvfJGFYvxw9RlDODr_2)
	{
		s7KcvfJGFYvxw9RlDODr_2 = s7KcvfJGFYvxw9RlDODr_0;
		double num = Math.Max(s7KcvfJGFYvxw9RlDODr_0.WidthMm, s7KcvfJGFYvxw9RlDODr_1.WidthMm);
		DraftSegment noge7elgqlsPUyYRUQcm_ = GA9l2pnSdQj(s7KcvfJGFYvxw9RlDODr_0, num);
		DraftSegment draftSegment_2 = GA9l2pnSdQj(s7KcvfJGFYvxw9RlDODr_1, num);
		DraftVector2 other = noge7elgqlsPUyYRUQcm_.Direction.Mt9lgurumdG();
		DraftVector2 other2 = draftSegment_2.Direction.Mt9lgurumdG();
		if (Math.Abs(other.Dot(other2)) >= 0.995)
		{
			if (!s7KcvfJGFYvxw9RlDODr_0.AlignExterior || !s7KcvfJGFYvxw9RlDODr_1.AlignExterior || s7KcvfJGFYvxw9RlDODr_0.InwardNormal.Dot(s7KcvfJGFYvxw9RlDODr_1.InwardNormal) >= 0.9)
			{
				DraftVector2 other3 = new DraftVector2(0.0 - other.Y, other.X);
				double num2 = Math.Abs((draftSegment_2.Midpoint() - noge7elgqlsPUyYRUQcm_.Midpoint()).Dot(other3));
				if (num2 <= double_28)
				{
					double val = (draftSegment_2.Start - noge7elgqlsPUyYRUQcm_.Start).Dot(other);
					double val2 = (draftSegment_2.End - noge7elgqlsPUyYRUQcm_.Start).Dot(other);
					double val3 = Math.Min(val, val2);
					double val4 = Math.Max(val, val2);
					double num3 = Math.Min(noge7elgqlsPUyYRUQcm_.Length, val4) - Math.Max(0.0, val3);
					double num4 = (s7KcvfJGFYvxw9RlDODr_0.SourceWallThicknessMm + s7KcvfJGFYvxw9RlDODr_1.SourceWallThicknessMm) * 0.5;
					bool flag = !(num3 <= 150.0) && num2 > 15.0 && num2 <= num4 + 40.0;
					if (num2 <= 60.0 || flag)
					{
						bool flag2 = s7KcvfJGFYvxw9RlDODr_0.MatchedGrid == null != (s7KcvfJGFYvxw9RlDODr_1.MatchedGrid == null);
						if (!((!flag && !s7KcvfJGFYvxw9RlDODr_0.AlignExterior && !s7KcvfJGFYvxw9RlDODr_1.AlignExterior) & flag2) || !(num2 > 15.0))
						{
							if (flag || s7KcvfJGFYvxw9RlDODr_0.AlignExterior || s7KcvfJGFYvxw9RlDODr_1.AlignExterior || s7KcvfJGFYvxw9RlDODr_0.MatchedGrid != null || s7KcvfJGFYvxw9RlDODr_1.MatchedGrid != null || !(num2 > 15.0))
							{
								S7KcvfJGFYvxw9RlDODr s7KcvfJGFYvxw9RlDODr = s7KcvfJGFYvxw9RlDODr_0;
								S7KcvfJGFYvxw9RlDODr s7KcvfJGFYvxw9RlDODr2 = s7KcvfJGFYvxw9RlDODr_1;
								if (!s7KcvfJGFYvxw9RlDODr_0.AlignExterior && s7KcvfJGFYvxw9RlDODr_1.AlignExterior)
								{
									s7KcvfJGFYvxw9RlDODr = s7KcvfJGFYvxw9RlDODr_1;
									s7KcvfJGFYvxw9RlDODr2 = s7KcvfJGFYvxw9RlDODr_0;
								}
								else if (s7KcvfJGFYvxw9RlDODr_0.AlignExterior && s7KcvfJGFYvxw9RlDODr_1.AlignExterior)
								{
									if ((s7KcvfJGFYvxw9RlDODr_1.ReferenceLine.Midpoint() - s7KcvfJGFYvxw9RlDODr_0.ReferenceLine.Midpoint()).Dot(s7KcvfJGFYvxw9RlDODr_0.InwardNormal) < -1.0)
									{
										s7KcvfJGFYvxw9RlDODr = s7KcvfJGFYvxw9RlDODr_1;
										s7KcvfJGFYvxw9RlDODr2 = s7KcvfJGFYvxw9RlDODr_0;
									}
								}
								else if (!s7KcvfJGFYvxw9RlDODr_0.AlignExterior && !s7KcvfJGFYvxw9RlDODr_1.AlignExterior && s7KcvfJGFYvxw9RlDODr_0.MatchedGrid == null && s7KcvfJGFYvxw9RlDODr_1.MatchedGrid != null)
								{
									s7KcvfJGFYvxw9RlDODr = s7KcvfJGFYvxw9RlDODr_1;
									s7KcvfJGFYvxw9RlDODr2 = s7KcvfJGFYvxw9RlDODr_0;
								}
								else if (!s7KcvfJGFYvxw9RlDODr_0.AlignExterior && !s7KcvfJGFYvxw9RlDODr_1.AlignExterior && s7KcvfJGFYvxw9RlDODr_0.MatchedGrid == null && s7KcvfJGFYvxw9RlDODr_1.MatchedGrid == null && s7KcvfJGFYvxw9RlDODr_1.WidthMm > s7KcvfJGFYvxw9RlDODr_0.WidthMm)
								{
									s7KcvfJGFYvxw9RlDODr = s7KcvfJGFYvxw9RlDODr_1;
									s7KcvfJGFYvxw9RlDODr2 = s7KcvfJGFYvxw9RlDODr_0;
								}
								DraftSegment referenceLine = s7KcvfJGFYvxw9RlDODr.ReferenceLine;
								DraftSegment draftSegment = (s7KcvfJGFYvxw9RlDODr2.AlignExterior ? s7KcvfJGFYvxw9RlDODr2.ReferenceLine : GA9l2pnSdQj(s7KcvfJGFYvxw9RlDODr2, num));
								DraftVector2 draftVector2 = referenceLine.Direction.Mt9lgurumdG();
								double length = referenceLine.Length;
								double val5 = (draftSegment.Start - referenceLine.Start).Dot(draftVector2);
								double val6 = (draftSegment.End - referenceLine.Start).Dot(draftVector2);
								double num5 = Math.Min(val5, val6);
								double num6 = Math.Max(val5, val6);
								if (((!(num5 <= length)) ? (num5 - length) : ((!(num6 >= 0.0)) ? (0.0 - num6) : 0.0)) <= double_27)
								{
									double num7 = Math.Min(0.0, num5);
									double num8 = Math.Max(length, num6);
									DraftSegment draftSegment_3 = new DraftSegment(referenceLine.Start + draftVector2 * num7, referenceLine.Start + draftVector2 * num8);
									s7KcvfJGFYvxw9RlDODr_2 = new S7KcvfJGFYvxw9RlDODr(draftSegment_3, s7KcvfJGFYvxw9RlDODr.AlignExterior, s7KcvfJGFYvxw9RlDODr.InwardNormal, num, Math.Max(s7KcvfJGFYvxw9RlDODr_0.HeightMm, s7KcvfJGFYvxw9RlDODr_1.HeightMm), s7KcvfJGFYvxw9RlDODr.MatchedGrid ?? s7KcvfJGFYvxw9RlDODr2.MatchedGrid, Math.Max(s7KcvfJGFYvxw9RlDODr_0.SourceWallThicknessMm, s7KcvfJGFYvxw9RlDODr_1.SourceWallThicknessMm));
									BL6l27C6ODo($"MERGE sameRibbon={flag} perpendicular={num2:0.###} overlap={num3:0.###} first={qYKl2OkDDqi(noge7elgqlsPUyYRUQcm_)} second={qYKl2OkDDqi(draftSegment_2)} resultClass={(s7KcvfJGFYvxw9RlDODr_2.AlignExterior ? "EXTERIOR" : ((s7KcvfJGFYvxw9RlDODr_2.MatchedGrid != null) ? "GRID_MAIN" : "SECONDARY"))} resultRef={qYKl2OkDDqi(s7KcvfJGFYvxw9RlDODr_2.ReferenceLine)} resultCenter={qYKl2OkDDqi(GA9l2pnSdQj(s7KcvfJGFYvxw9RlDODr_2, s7KcvfJGFYvxw9RlDODr_2.WidthMm))} section={s7KcvfJGFYvxw9RlDODr_2.WidthMm:0.###}x{s7KcvfJGFYvxw9RlDODr_2.HeightMm:0.###}");
									return true;
								}
								return false;
							}
							return false;
						}
						return false;
					}
					return false;
				}
				return false;
			}
			return false;
		}
		return false;
	}

	private static DraftSegment GA9l2pnSdQj(S7KcvfJGFYvxw9RlDODr s7KcvfJGFYvxw9RlDODr_0, double double_27)
	{
		if (s7KcvfJGFYvxw9RlDODr_0.AlignExterior)
		{
			return G1DlfV0Slft(s7KcvfJGFYvxw9RlDODr_0.ReferenceLine, s7KcvfJGFYvxw9RlDODr_0.InwardNormal * (double_27 * 0.5));
		}
		return s7KcvfJGFYvxw9RlDODr_0.ReferenceLine;
	}

	private static DraftSegment Tidl2te9Bem(DraftSegment draftSegment_0, double double_27)
	{
		DraftVector2 direction = draftSegment_0.Direction;
		double length = direction.Length;
		if (length >= 1.0)
		{
			if (Math.Abs(direction.Y) / length > double_27)
			{
				if (Math.Abs(direction.X) / length > double_27)
				{
					return draftSegment_0;
				}
				double double_28 = (draftSegment_0.Start.X + draftSegment_0.End.X) * 0.5;
				return new DraftSegment(new DraftPoint(double_28, draftSegment_0.Start.Y), new DraftPoint(double_28, draftSegment_0.End.Y));
			}
			double double_29 = (draftSegment_0.Start.Y + draftSegment_0.End.Y) * 0.5;
			return new DraftSegment(new DraftPoint(draftSegment_0.Start.X, double_29), new DraftPoint(draftSegment_0.End.X, double_29));
		}
		return draftSegment_0;
	}

	private static DraftSegment CEWl2z4QlkZ(DraftSegment draftSegment_0, DraftVector2 draftVector2_0)
	{
		DraftVector2 draftVector2 = draftVector2_0.Mt9lgurumdG();
		DraftPoint draftPoint2 = draftSegment_0.Midpoint();
		double num = draftSegment_0.Length * 0.5;
		return new DraftSegment(draftPoint2 - draftVector2 * num, draftPoint2 + draftVector2 * num);
	}

	private static DraftSegment G1DlfV0Slft(DraftSegment draftSegment_0, DraftVector2 draftVector2_0)
	{
		return new DraftSegment(draftSegment_0.Start + draftVector2_0, draftSegment_0.End + draftVector2_0);
	}

	private static bool viflfn3EEWE(DraftSegment draftSegment_0, DraftSegment draftSegment_1, double double_27 = 10.0)
	{
		if (draftSegment_0.Start.ED3lgIV0hQa(draftSegment_1.Start) > double_27 || draftSegment_0.End.ED3lgIV0hQa(draftSegment_1.End) > double_27)
		{
			if (draftSegment_0.Start.ED3lgIV0hQa(draftSegment_1.End) > double_27)
			{
				return false;
			}
			return draftSegment_0.End.ED3lgIV0hQa(draftSegment_1.Start) <= double_27;
		}
		return true;
	}

	private static DraftVector2 KeFlfs0GTA5(DraftSegment draftSegment_0, DraftSegment draftSegment_1)
	{
		DraftVector2 draftVector2 = draftSegment_0.Direction.Mt9lgurumdG();
		DraftVector2 draftVector22 = new DraftVector2(0.0 - draftVector2.Y, draftVector2.X);
		DraftVector2 result = new DraftVector2(draftVector2.Y, 0.0 - draftVector2.X);
		DraftPoint draftPoint2 = draftSegment_0.Midpoint();
		if (!((draftSegment_1.Midpoint() - draftPoint2).Dot(draftVector22) < 0.0))
		{
			return draftVector22;
		}
		return result;
	}

	private void cu2lfHiSOrh()
	{
		CadUnderlayData cadUnderlayData2 = hdvlfBfaYJx();
		if (cadUnderlayData2 == null || !cadUnderlayData2.HasContent)
		{
			StatusText = "Chưa có dữ liệu CAD Link để quét vùng.";
			return;
		}
		W6xl8c6PnXh = true;
		UfEl8TfdmFt = false;
		ActiveTool = "CadCropScope";
		StatusText = "Kéo chuột trái trên Canvas để vẽ khung chữ nhật bao quanh mặt bằng tầng này (Nhấn Esc để hủy)...";
	}

	private void R68lfUu1Ghj()
	{
		if (Session.Document.CJqlgHN2OXp(ActiveLevelId, out var a1pAeylq2gKgmJQGorCV_) && pZbl8IGCprq.TryGetValue(a1pAeylq2gKgmJQGorCV_.Name, out CadUnderlayData value) && value != null)
		{
			value.Qi6ltlAoCQi();
			JmolfhMMIkd("Đã xóa khung quét mặt bằng của " + a1pAeylq2gKgmJQGorCV_.Name + " (hiện toàn bộ file CAD).");
			NL0lf4hvXlG("CadScopeStatusSummary");
		}
	}

	private void zHDlfLimmgU()
	{
		CadUnderlayData cadUnderlayData2 = hdvlfBfaYJx();
		if (cadUnderlayData2 != null && cadUnderlayData2.HasContent)
		{
			UfEl8TfdmFt = true;
			W6xl8c6PnXh = false;
			WaVl83qeDAS = 1;
			v6El8Zs6bP4 = null;
			ActiveTool = "CadAlignBase";
			StatusText = "Bước 1: Click chọn 1 điểm mốc trên CAD (ví dụ: giao trục 1-A hoặc góc cột)...";
		}
		else
		{
			StatusText = "Chưa có dữ liệu CAD Link để căn mốc.";
		}
	}

	private void qDJlfCfbbaG()
	{
		if (Session.Document.CJqlgHN2OXp(ActiveLevelId, out var a1pAeylq2gKgmJQGorCV_) && pZbl8IGCprq.TryGetValue(a1pAeylq2gKgmJQGorCV_.Name, out CadUnderlayData value) && value != null)
		{
			value.O2Rlt91CCqc();
			JmolfhMMIkd("Đã khôi phục mốc gốc cho " + a1pAeylq2gKgmJQGorCV_.Name + ".");
			NL0lf4hvXlG("CadScopeStatusSummary");
			NL0lf4hvXlG("CadOffsetX");
			NL0lf4hvXlG("CadOffsetY");
			NL0lf4hvXlG("CadRotationDeg");
		}
	}

	private void CfOlfiISJL4()
	{
		if (Session.Document.CJqlgHN2OXp(ActiveLevelId, out var a1pAeylq2gKgmJQGorCV_) && pZbl8IGCprq.TryGetValue(a1pAeylq2gKgmJQGorCV_.Name, out CadUnderlayData value) && value != null)
		{
			value.RotationDeg = (value.RotationDeg + 90.0) % 360.0;
			JmolfhMMIkd($"Đã xoay mặt bằng CAD 90° (Góc hiện tại: {value.RotationDeg:F0}°).");
			NL0lf4hvXlG("CadScopeStatusSummary");
			NL0lf4hvXlG("CadRotationDeg");
		}
	}

	private void f4FlfeB80lW(double double_27)
	{
		if (Session.Document.CJqlgHN2OXp(ActiveLevelId, out var a1pAeylq2gKgmJQGorCV_) && pZbl8IGCprq.TryGetValue(a1pAeylq2gKgmJQGorCV_.Name, out CadUnderlayData value) && value != null)
		{
			value.UnitScale = double_27;
			string text;
			if (Math.Abs(double_27 - 1000.0) >= 0.1)
			{
				text = ((Math.Abs(double_27 - 10.0) >= 0.1) ? "Milimet (mm - 1:1)" : "Centimet (cm - x10)");
			}
			else
			{
				text = "Mét (m - x1000)";
			}
			JmolfhMMIkd("Đã đặt tỷ lệ đơn vị CAD: " + text + ".");
			NL0lf4hvXlG("CadScopeStatusSummary");
		}
	}

	private void NDOlfl79Hlr()
	{
		foreach (TownhouseFastModelCadLayerItem cadLayer in CadLayers)
		{
			cadLayer.IsVisible = true;
		}
		JmolfhMMIkd("Đã hiển thị tất cả các Layer CAD.");
	}

	private void F8ZlfMDEm4c()
	{
		foreach (TownhouseFastModelCadLayerItem cadLayer in CadLayers)
		{
			cadLayer.IsVisible = false;
		}
		JmolfhMMIkd("Đã ẩn tất cả các Layer CAD.");
	}

	private void zZulf9D2P30()
	{
		string[] source = new string[13]
		{
			"cot", "col", "pillar", "dam", "beam", "truc", "grid", "axis", "wall", "tuong",
			"vach", "ranh", "boundary"
		};
		string[] source2 = new string[9] { "dim", "text", "hatch", "noi that", "furniture", "door", "cua", "cay", "san vuon" };
		int num = 0;
		foreach (TownhouseFastModelCadLayerItem cadLayer in CadLayers)
		{
			string Ia6Jw8Dv3NB = cadLayer.Name.ToLowerInvariant();
			bool flag = source2.Any((string k) => Ia6Jw8Dv3NB.Contains(k));
			bool flag2 = source.Any((string k) => Ia6Jw8Dv3NB.Contains(k));
			cadLayer.IsVisible = flag2 && !flag;
			if (cadLayer.IsVisible)
			{
				num++;
			}
		}
		JmolfhMMIkd($"Đã bật {num} Layer kết cấu chính (Cột, Dầm, Trục, Tường).");
	}

	private void JmHlfxwkTAo()
	{
		CadUnderlayData cadUnderlayData2 = hdvlfBfaYJx();
		if (cadUnderlayData2 == null || !cadUnderlayData2.HasContent)
		{
			StatusText = "Chưa có dữ liệu nền CAD.";
			return;
		}
		List<TownhouseFastModelCadLayerItem> list = cadUnderlayData2.Layers.Where((TownhouseFastModelCadLayerItem l) => l.Name.IndexOf("cot", StringComparison.OrdinalIgnoreCase) >= 0 || l.Name.IndexOf("col", StringComparison.OrdinalIgnoreCase) >= 0 || l.Name.IndexOf("pillar", StringComparison.OrdinalIgnoreCase) >= 0).ToList();
		List<TownhouseFastModelCadLayerItem> list2 = cadUnderlayData2.Layers.Where((TownhouseFastModelCadLayerItem l) => l.Name.IndexOf("truc", StringComparison.OrdinalIgnoreCase) >= 0 || l.Name.IndexOf("grid", StringComparison.OrdinalIgnoreCase) >= 0 || l.Name.IndexOf("axis", StringComparison.OrdinalIgnoreCase) >= 0).ToList();
		List<TownhouseFastModelCadLayerItem> list3 = cadUnderlayData2.Layers.Where((TownhouseFastModelCadLayerItem l) => l.Name.IndexOf("ranh", StringComparison.OrdinalIgnoreCase) >= 0 || l.Name.IndexOf("boundary", StringComparison.OrdinalIgnoreCase) >= 0).ToList();
		foreach (TownhouseFastModelCadLayerItem item in list)
		{
			XJslfNxGHLg(item.Name);
		}
		foreach (TownhouseFastModelCadLayerItem item2 in list2)
		{
			RgQlfTLRNr8(item2.Name);
		}
		foreach (TownhouseFastModelCadLayerItem item3 in list3)
		{
			YyglfZW8SDc(item3.Name);
		}
		JmolfhMMIkd($"Tự động quét hoàn tất: {list.Count} layer Cột, {list2.Count} layer Trục, {list3.Count} layer Ranh.");
	}

	private void ui1lfmYUBN1()
	{
		if (Session.Document.CJqlgHN2OXp(ActiveLevelId, out var a1pAeylq2gKgmJQGorCV_) && pZbl8IGCprq.Remove(a1pAeylq2gKgmJQGorCV_.Name))
		{
			CadLayers.Clear();
			SelectedCadLayer = null;
			SelectedCadEntity = null;
			HoveredCadEntity = null;
			NL0lf4hvXlG("HasCadUnderlay");
			NL0lf4hvXlG("CadUnderlaySummaryText");
			JmolfhMMIkd("Đã xóa nền CAD của tầng " + a1pAeylq2gKgmJQGorCV_.Name + ".");
		}
	}

	private void NO1lfjrksXS(TownhouseFastModelCadLayerItem? townhouseFastModelCadLayerItem_1)
	{
		if (townhouseFastModelCadLayerItem_1 == null)
		{
			return;
		}
		townhouseFastModelCadLayerItem_1.IsVisible = !townhouseFastModelCadLayerItem_1.IsVisible;
		if (!townhouseFastModelCadLayerItem_1.IsVisible)
		{
			if (SelectedCadEntity != null && string.Equals(SelectedCadEntity.LayerName, townhouseFastModelCadLayerItem_1.Name, StringComparison.OrdinalIgnoreCase))
			{
				SelectedCadEntity = null;
			}
			if (HoveredCadEntity != null && string.Equals(HoveredCadEntity.LayerName, townhouseFastModelCadLayerItem_1.Name, StringComparison.OrdinalIgnoreCase))
			{
				HoveredCadEntity = null;
			}
			if (I1Rl85CKTML.Count > 0)
			{
				I1Rl85CKTML.RemoveAll((CadEntity e) => string.Equals(e.LayerName, townhouseFastModelCadLayerItem_1.Name, StringComparison.OrdinalIgnoreCase));
				SelectedCadEntities = ((I1Rl85CKTML.Count <= 0) ? null : I1Rl85CKTML.ToList());
			}
		}
		JmolfhMMIkd($"Đã {((!townhouseFastModelCadLayerItem_1.IsVisible) ? "ẩn" : "hiện")} Layer [{townhouseFastModelCadLayerItem_1.Name}].");
	}

	private void XJslfNxGHLg(string? string_18)
	{
		CadUnderlayData cadUnderlayData2 = hdvlfBfaYJx();
		if (cadUnderlayData2 == null || !cadUnderlayData2.HasContent)
		{
			StatusText = "Chưa có dữ liệu nền CAD.";
			return;
		}
		HashSet<string> HCPJwqtGZ9j = new HashSet<string>(from l in cadUnderlayData2.Layers
			where !l.IsVisible
			select l.Name, StringComparer.OrdinalIgnoreCase);
		if (string.IsNullOrWhiteSpace(string_18))
		{
			if (SelectedCadEntity == null || HCPJwqtGZ9j.Contains(SelectedCadEntity.LayerName))
			{
				if (I1Rl85CKTML.Count > 0)
				{
					CadEntity cadEntity = I1Rl85CKTML.FirstOrDefault((CadEntity e) =>
					{
						if (HCPJwqtGZ9j.Contains(e.LayerName))
						{
							return false;
						}
						return e.LayerName.IndexOf("cot", StringComparison.OrdinalIgnoreCase) >= 0 || e.LayerName.IndexOf("col", StringComparison.OrdinalIgnoreCase) >= 0;
					});
					string_18 = ((cadEntity != null) ? cadEntity.LayerName : I1Rl85CKTML.FirstOrDefault((CadEntity e) => !HCPJwqtGZ9j.Contains(e.LayerName))?.LayerName);
				}
			}
			else
			{
				string_18 = SelectedCadEntity.LayerName;
			}
		}
		List<CadEntity> list;
		if (nogl88eFoTa.HasValue)
		{
			DraftBounds b = nogl88eFoTa.Value;
			list = cadUnderlayData2.Entities.Where((CadEntity e) => !HCPJwqtGZ9j.Contains(e.LayerName) && (string.IsNullOrWhiteSpace(string_18) || string.Equals(e.LayerName, string_18, StringComparison.OrdinalIgnoreCase)) && (e.IsRectangle || e.EntityType == CadEntityType.Circle || (e.IsClosed && e.AreaMm2 >= 10000.0 && e.AreaMm2 <= 2000000.0)) && e.MinX <= b.MaxX && e.MaxX >= b.MinX && e.MinY <= b.MaxY && e.MaxY >= b.MinY).ToList();
			if (list.Count == 0)
			{
				list = cadUnderlayData2.Entities.Where((CadEntity e) => !HCPJwqtGZ9j.Contains(e.LayerName) && (e.IsRectangle || e.EntityType == CadEntityType.Circle || (e.IsClosed && e.AreaMm2 >= 10000.0 && e.AreaMm2 <= 2000000.0)) && e.MinX <= b.MaxX && e.MaxX >= b.MinX && e.MinY <= b.MaxY && e.MaxY >= b.MinY).ToList();
			}
		}
		else if (SelectedCadEntity == null || HCPJwqtGZ9j.Contains(SelectedCadEntity.LayerName) || (!SelectedCadEntity.IsRectangle && SelectedCadEntity.EntityType != CadEntityType.Circle && !SelectedCadEntity.IsClosed))
		{
			if (string.IsNullOrWhiteSpace(string_18) || HCPJwqtGZ9j.Contains(string_18))
			{
				StatusText = "Vui lòng chọn 1 Layer Cột đang bật hoặc quét chọn các hình cột trên Canvas.";
				return;
			}
			list = cadUnderlayData2.Entities.Where((CadEntity e) =>
			{
				if (HCPJwqtGZ9j.Contains(e.LayerName) || !string.Equals(e.LayerName, string_18, StringComparison.OrdinalIgnoreCase))
				{
					return false;
				}
				if (e.IsRectangle || e.EntityType == CadEntityType.Circle)
				{
					return true;
				}
				return e.IsClosed && e.AreaMm2 >= 10000.0 && e.AreaMm2 <= 2000000.0;
			}).ToList();
		}
		else
		{
			list = new List<CadEntity> { SelectedCadEntity };
		}
		if (list.Count == 0)
		{
			StatusText = "Không tìm thấy hình chữ nhật/cột nào " + ((!string.IsNullOrWhiteSpace(string_18)) ? ("thuộc Layer [" + string_18 + "]") : "") + " trong phạm vi chọn.";
			return;
		}
		int num = 0;
		foreach (CadEntity DWrJwoAuKOA in list)
		{
			double num2 = Math.Round(DWrJwoAuKOA.WidthMm / 10.0) * 10.0;
			double num3 = Math.Round(DWrJwoAuKOA.DepthMm / 10.0) * 10.0;
			if (!(num2 >= 100.0))
			{
				num2 = 220.0;
			}
			if (!(num3 >= 100.0))
			{
				num3 = 220.0;
			}
			string kGwJwAYMHpk = $"C{num2:0}x{num3:0}";
			SectionProfile sectionProfile2 = Session.Document.Sections.FirstOrDefault((SectionProfile s) => s.Supports(StructuralElementCategory.Column) && s.Name.Equals(kGwJwAYMHpk, StringComparison.OrdinalIgnoreCase));
			if (sectionProfile2 == null)
			{
				sectionProfile2 = new SectionProfile(DraftSectionId.vGflqhjadgl(), kGwJwAYMHpk, SectionShape.Rectangular, SectionProfileUsage.Column | SectionProfileUsage.Foundation, num2, num3, 0.0, null, SelectedDefaultColumnFamily);
				Session.Document.RROlqzT9USG(sectionProfile2);
				bPyl0HjiVlV();
			}
			if (!Session.Document.Elements.OfType<ColumnElement>().Any((ColumnElement c) => c.Location.ED3lgIV0hQa(DWrJwoAuKOA.Center) < 120.0))
			{
				ColumnElement yt13eglalaLmuXREb6Na_ = new ColumnElement(DraftEntityId.tUjlq3yy5Z6(), ActiveLevelId, sectionProfile2.Id, DWrJwoAuKOA.Center);
				Session.jsllAo6DhwW(new AddElementCommand(yt13eglalaLmuXREb6Na_, "Tạo cột " + kGwJwAYMHpk + " từ CAD"));
				num++;
			}
		}
		JmolfhMMIkd($"Đã tự động dựng {num} Cột {(string.IsNullOrWhiteSpace(string_18) ? "" : ("từ Layer [" + string_18 + "]"))}.");
	}

	private void LV9lfcLX8fs(string? string_18)
	{
		CadUnderlayData cadUnderlayData2 = hdvlfBfaYJx();
		if (cadUnderlayData2 != null && cadUnderlayData2.HasContent)
		{
			HashSet<string> mqoJwtjrQs6 = new HashSet<string>(from l in cadUnderlayData2.Layers
				where !l.IsVisible
				select l.Name, StringComparer.OrdinalIgnoreCase);
			if (string.IsNullOrWhiteSpace(string_18))
			{
				if (SelectedCadEntity == null || mqoJwtjrQs6.Contains(SelectedCadEntity.LayerName))
				{
					if (I1Rl85CKTML.Count > 0)
					{
						CadEntity cadEntity = I1Rl85CKTML.FirstOrDefault((CadEntity e) => !mqoJwtjrQs6.Contains(e.LayerName) && (e.LayerName.IndexOf("dam", StringComparison.OrdinalIgnoreCase) >= 0 || e.LayerName.IndexOf("beam", StringComparison.OrdinalIgnoreCase) >= 0));
						string_18 = ((cadEntity != null) ? cadEntity.LayerName : I1Rl85CKTML.FirstOrDefault((CadEntity e) => !mqoJwtjrQs6.Contains(e.LayerName))?.LayerName);
					}
				}
				else
				{
					string_18 = SelectedCadEntity.LayerName;
				}
			}
			List<CadEntity> list;
			if (nogl88eFoTa.HasValue)
			{
				DraftBounds b = nogl88eFoTa.Value;
				list = cadUnderlayData2.Entities.Where((CadEntity e) => !mqoJwtjrQs6.Contains(e.LayerName) && (string.IsNullOrWhiteSpace(string_18) || string.Equals(e.LayerName, string_18, StringComparison.OrdinalIgnoreCase)) && e.MinX <= b.MaxX && e.MaxX >= b.MinX && e.MinY <= b.MaxY && e.MaxY >= b.MinY).ToList();
				if (list.Count == 0)
				{
					list = cadUnderlayData2.Entities.Where((CadEntity e) => !mqoJwtjrQs6.Contains(e.LayerName) && !(e.MinX > b.MaxX) && e.MaxX >= b.MinX && e.MinY <= b.MaxY && e.MaxY >= b.MinY).ToList();
				}
			}
			else if (SelectedCadEntity == null || mqoJwtjrQs6.Contains(SelectedCadEntity.LayerName))
			{
				if (string.IsNullOrWhiteSpace(string_18) || mqoJwtjrQs6.Contains(string_18))
				{
					StatusText = "Vui lòng chọn 1 Layer Dầm đang bật hoặc quét chọn các nét dầm trên Canvas.";
					return;
				}
				list = cadUnderlayData2.Entities.Where((CadEntity e) => !mqoJwtjrQs6.Contains(e.LayerName) && string.Equals(e.LayerName, string_18, StringComparison.OrdinalIgnoreCase)).ToList();
			}
			else
			{
				list = new List<CadEntity> { SelectedCadEntity };
			}
			if (list.Count != 0)
			{
				string zUMJQV4xck0 = "D200x350";
				SectionProfile sectionProfile2 = Session.Document.Sections.FirstOrDefault((SectionProfile s) => s.Supports(StructuralElementCategory.Beam) && s.Name.Equals(zUMJQV4xck0, StringComparison.OrdinalIgnoreCase));
				if (sectionProfile2 == null)
				{
					sectionProfile2 = new SectionProfile(DraftSectionId.vGflqhjadgl(), zUMJQV4xck0, SectionShape.Rectangular, SectionProfileUsage.Beam, 200.0, 350.0, 0.0, null, SelectedDefaultBeamFamily);
					Session.Document.RROlqzT9USG(sectionProfile2);
					bPyl0HjiVlV();
				}
				int num = 0;
				foreach (CadEntity item in list)
				{
					if (item.Points.Count < 2)
					{
						continue;
					}
					for (int num2 = 0; num2 < item.Points.Count - 1; num2++)
					{
						DraftPoint qWjJQL9jV2P = item.Points[num2];
						DraftPoint NlJJQCW5Eo9 = item.Points[num2 + 1];
						if (qWjJQL9jV2P.ED3lgIV0hQa(NlJJQCW5Eo9) >= 300.0 && !Session.Document.Elements.OfType<BeamElement>().Any((BeamElement beamElement) => (!(beamElement.CenterLine.Start.ED3lgIV0hQa(qWjJQL9jV2P) >= 150.0) && !(beamElement.CenterLine.End.ED3lgIV0hQa(NlJJQCW5Eo9) >= 150.0)) || (!(beamElement.CenterLine.Start.ED3lgIV0hQa(NlJJQCW5Eo9) >= 150.0) && beamElement.CenterLine.End.ED3lgIV0hQa(qWjJQL9jV2P) < 150.0)))
						{
							BeamElement yt13eglalaLmuXREb6Na_ = new BeamElement(draftSegment_1: new DraftSegment(qWjJQL9jV2P, NlJJQCW5Eo9), draftEntityId_1: DraftEntityId.tUjlq3yy5Z6(), cg7MEClqRoP1PRRXRqF0_1: ActiveLevelId, draftSectionId_0: sectionProfile2.Id);
							Session.jsllAo6DhwW(new AddElementCommand(yt13eglalaLmuXREb6Na_, "Tạo dầm từ CAD Layer [" + item.LayerName + "]"));
							num++;
						}
					}
					if (item.IsClosed && item.Points.Count >= 3)
					{
						DraftPoint ilcJQeIJuki = item.Points[item.Points.Count - 1];
						DraftPoint B9JJQl7Pxyh = item.Points[0];
						if (ilcJQeIJuki.ED3lgIV0hQa(B9JJQl7Pxyh) >= 300.0 && !Session.Document.Elements.OfType<BeamElement>().Any((BeamElement beamElement) =>
						{
							if (!(beamElement.CenterLine.Start.ED3lgIV0hQa(ilcJQeIJuki) >= 150.0) && !(beamElement.CenterLine.End.ED3lgIV0hQa(B9JJQl7Pxyh) >= 150.0))
							{
								return true;
							}
							return !(beamElement.CenterLine.Start.ED3lgIV0hQa(B9JJQl7Pxyh) >= 150.0) && beamElement.CenterLine.End.ED3lgIV0hQa(ilcJQeIJuki) < 150.0;
						}))
						{
							BeamElement structuralElement_2 = new BeamElement(draftSegment_1: new DraftSegment(ilcJQeIJuki, B9JJQl7Pxyh), draftEntityId_1: DraftEntityId.tUjlq3yy5Z6(), cg7MEClqRoP1PRRXRqF0_1: ActiveLevelId, draftSectionId_0: sectionProfile2.Id);
							Session.jsllAo6DhwW(new AddElementCommand(structuralElement_2, "Tạo dầm từ CAD Layer [" + item.LayerName + "]"));
							num++;
						}
					}
				}
				JmolfhMMIkd($"Đã tự động dựng {num} Dầm {(string.IsNullOrWhiteSpace(string_18) ? "" : ("từ Layer [" + string_18 + "]"))}.");
			}
			else
			{
				StatusText = "Không tìm thấy đối tượng nào " + (string.IsNullOrWhiteSpace(string_18) ? "" : ("thuộc Layer [" + string_18 + "]")) + " trong phạm vi chọn.";
			}
		}
		else
		{
			StatusText = "Chưa có dữ liệu nền CAD.";
		}
	}

	private void RgQlfTLRNr8(string? string_18)
	{
		CadUnderlayData cadUnderlayData2 = hdvlfBfaYJx();
		if (cadUnderlayData2 == null || !cadUnderlayData2.HasContent)
		{
			StatusText = "Chưa có dữ liệu nền CAD.";
			return;
		}
		HashSet<string> YsHJQjhumIc = new HashSet<string>(from l in cadUnderlayData2.Layers
			where !l.IsVisible
			select l.Name, StringComparer.OrdinalIgnoreCase);
		if (string.IsNullOrWhiteSpace(string_18))
		{
			if (SelectedCadEntity == null || YsHJQjhumIc.Contains(SelectedCadEntity.LayerName))
			{
				if (I1Rl85CKTML.Count > 0)
				{
					CadEntity cadEntity = I1Rl85CKTML.FirstOrDefault((CadEntity e) => !YsHJQjhumIc.Contains(e.LayerName) && (e.LayerName.IndexOf("axis", StringComparison.OrdinalIgnoreCase) >= 0 || e.LayerName.IndexOf("truc", StringComparison.OrdinalIgnoreCase) >= 0 || e.LayerName.IndexOf("grid", StringComparison.OrdinalIgnoreCase) >= 0));
					string_18 = ((cadEntity != null) ? cadEntity.LayerName : I1Rl85CKTML.FirstOrDefault((CadEntity e) => !YsHJQjhumIc.Contains(e.LayerName))?.LayerName);
				}
			}
			else
			{
				string_18 = SelectedCadEntity.LayerName;
			}
		}
		List<CadEntity> list;
		if (!nogl88eFoTa.HasValue)
		{
			if (SelectedCadEntity == null || YsHJQjhumIc.Contains(SelectedCadEntity.LayerName) || SelectedCadEntity.EntityType != CadEntityType.Line)
			{
				if (string.IsNullOrWhiteSpace(string_18) || YsHJQjhumIc.Contains(string_18))
				{
					StatusText = "Vui lòng chọn 1 Layer Trục đang bật hoặc quét chọn vùng các đường trục trên Canvas.";
					return;
				}
				list = cadUnderlayData2.Entities.Where((CadEntity e) => !YsHJQjhumIc.Contains(e.LayerName) && string.Equals(e.LayerName, string_18, StringComparison.OrdinalIgnoreCase) && e.EntityType == CadEntityType.Line && e.LengthMm >= 300.0).ToList();
			}
			else
			{
				list = new List<CadEntity> { SelectedCadEntity };
			}
		}
		else
		{
			DraftBounds b = nogl88eFoTa.Value;
			list = cadUnderlayData2.Entities.Where((CadEntity e) => !YsHJQjhumIc.Contains(e.LayerName) && (string.IsNullOrWhiteSpace(string_18) || string.Equals(e.LayerName, string_18, StringComparison.OrdinalIgnoreCase)) && e.EntityType == CadEntityType.Line && e.MinX <= b.MaxX && e.MaxX >= b.MinX && e.MinY <= b.MaxY && e.MaxY >= b.MinY && e.LengthMm >= 300.0).ToList();
			if (list.Count == 0)
			{
				list = cadUnderlayData2.Entities.Where((CadEntity e) => !YsHJQjhumIc.Contains(e.LayerName) && e.EntityType == CadEntityType.Line && !(e.MinX > b.MaxX) && e.MaxX >= b.MinX && e.MinY <= b.MaxY && e.MaxY >= b.MinY && e.LengthMm >= 300.0).ToList();
			}
		}
		if (list.Count != 0)
		{
			List<IDraftCommand> list2 = new List<IDraftCommand>();
			bool flag;
			if (flag = Session.Document.Elements.Count == 0 || Session.Document.Grids.All((DraftGrid g) => (g.Name == "1" || g.Name == "2" || g.Name == "3" || g.Name == "A" || g.Name == "B" || g.Name == "C" || g.Name == "D") && g.PositionMm <= 15000.0) || (list.Count >= 2 && Session.Document.Grids.Any((DraftGrid g) => g.PositionMm < 20000.0) && list.All((CadEntity l) => !(l.MinX <= 20000.0) || l.MinY > 20000.0)))
			{
				foreach (DraftGrid grid in Session.Document.Grids)
				{
					list2.Add(new DeleteGridCommand(grid.Id));
				}
			}
			List<CadEntity> list3 = cadUnderlayData2.Entities.Where((CadEntity e) => !YsHJQjhumIc.Contains(e.LayerName) && (e.EntityType == CadEntityType.Text || e.EntityType == CadEntityType.MText) && !string.IsNullOrWhiteSpace(e.TextContent)).ToList();
			int num = 0;
			List<CadEntity> list4 = list.OrderBy((CadEntity e) =>
			{
				DraftPoint draftPoint6 = e.Points[0];
				DraftPoint draftPoint7 = e.Points[1];
				return (!(Math.Abs(draftPoint6.X - draftPoint7.X) > Math.Abs(draftPoint6.Y - draftPoint7.Y))) ? ((draftPoint6.X + draftPoint7.X) * 0.5) : ((draftPoint6.Y + draftPoint7.Y) * 0.5);
			}).ToList();
			double? num2 = null;
			double? num3 = null;
			foreach (CadEntity item in list4)
			{
				if (item.Points.Count < 2)
				{
					continue;
				}
				DraftPoint draftPoint2 = item.Points[0];
				DraftPoint draftPoint3 = item.Points[1];
				double num4 = Math.Abs(draftPoint2.X - draftPoint3.X);
				double num5 = Math.Abs(draftPoint2.Y - draftPoint3.Y);
				bool flag2 = num4 <= num5 * 0.5;
				double num6 = Math.Round(((!flag2) ? ((draftPoint2.Y + draftPoint3.Y) * 0.5) : ((draftPoint2.X + draftPoint3.X) * 0.5)) / 10.0) * 10.0;
				if (!flag2)
				{
					if (!num3.HasValue || num6 < num3.Value)
					{
						num3 = num6;
					}
				}
				else if (!num2.HasValue || num6 < num2.Value)
				{
					num2 = num6;
				}
			}
			double num7 = ((flag && num2.HasValue) ? num2.Value : 0.0);
			double num8 = ((flag && num3.HasValue) ? num3.Value : 0.0);
			if (!(num7 <= 0.0) || num8 > 0.0)
			{
				PushBasePoint = new DraftPoint(num7, num8);
			}
			List<double> list5 = (flag ? new List<double>() : (from g in Session.Document.Grids
				where g.Axis == GridAxis.X
				select g.PositionMm).ToList());
			List<double> list6 = ((!flag) ? (from g in Session.Document.Grids
				where g.Axis == GridAxis.Y
				select g.PositionMm).ToList() : new List<double>());
			HashSet<string> hashSet = ((!flag) ? new HashSet<string>(Session.Document.Grids.Select((DraftGrid g) => g.Name), StringComparer.OrdinalIgnoreCase) : new HashSet<string>(StringComparer.OrdinalIgnoreCase));
			foreach (CadEntity item2 in list4)
			{
				if (item2.Points.Count < 2)
				{
					continue;
				}
				DraftPoint draftPoint4 = item2.Points[0];
				DraftPoint draftPoint5 = item2.Points[1];
				double num9 = Math.Abs(draftPoint4.X - draftPoint5.X);
				double num10 = Math.Abs(draftPoint4.Y - draftPoint5.Y);
				bool flag3;
				double num11 = Math.Round(((!(flag3 = num9 <= num10 * 0.5)) ? ((draftPoint4.Y + draftPoint5.Y) * 0.5) : ((draftPoint4.X + draftPoint5.X) * 0.5)) / 10.0) * 10.0;
				double YuDJQPqCnnc = ((!flag3) ? (num11 - num8) : (num11 - num7));
				YuDJQPqCnnc = Math.Round(YuDJQPqCnnc / 10.0) * 10.0;
				List<double> list7 = (flag3 ? list5 : list6);
				if (list7.Any((double p) => Math.Abs(p - YuDJQPqCnnc) < 200.0))
				{
					continue;
				}
				string text = null;
				double num12 = 2500.0;
				foreach (CadEntity item3 in list3)
				{
					string text2 = item3.TextContent.Trim();
					if (text2.Length <= 4 && !text2.Contains(" ") && !text2.StartsWith("±") && !text2.StartsWith("+"))
					{
						double val = draftPoint4.ED3lgIV0hQa(item3.Center);
						double val2 = draftPoint5.ED3lgIV0hQa(item3.Center);
						double num13 = Math.Min(val, val2);
						if (num13 < num12)
						{
							num12 = num13;
							text = text2;
						}
					}
				}
				string text3;
				if (string.IsNullOrEmpty(text) || hashSet.Contains(text))
				{
					int num14 = list7.Count + 1;
					text3 = (flag3 ? num14.ToString() : ((char)(65 + num14 - 1)).ToString());
				}
				else
				{
					text3 = text;
				}
				hashSet.Add(text3);
				list7.Add(YuDJQPqCnnc);
				DraftGrid qctkcFlqWSLUZOg3NJGY_ = new DraftGrid(DraftEntityId.tUjlq3yy5Z6(), text3, (!flag3) ? GridAxis.Y : GridAxis.X, YuDJQPqCnnc);
				list2.Add(new AddGridCommand(qctkcFlqWSLUZOg3NJGY_));
				num++;
			}
			if (list2.Count <= 0)
			{
				StatusText = "Không có trục mới nào được tạo (đã tồn tại trục tại các vị trí này).";
				return;
			}
			Session.jsllAo6DhwW(new CompositeDraftCommand("Dựng trục từ CAD", list2));
			sbCl0oTbIZN();
			YXSlXAXIDGb();
			if (num7 <= 0.0 && num8 <= 0.0)
			{
				JmolfhMMIkd($"Đã tạo {num} Trục {((!string.IsNullOrWhiteSpace(string_18)) ? ("từ Layer [" + string_18 + "]") : "")} thành công.");
			}
			else
			{
				JmolfhMMIkd($"Đã tạo {num} Trục và tự động dời Trục 1-A về gốc (0, 0). Mốc CAD: ({num7:0}, {num8:0}).");
			}
		}
		else
		{
			StatusText = "Không tìm thấy đường nét trục nào " + (string.IsNullOrWhiteSpace(string_18) ? "" : ("thuộc Layer [" + string_18 + "]")) + " trong phạm vi chọn.";
		}
	}

	public void HbRlf39IPR7(DraftPoint? nullable_9 = null)
	{
		List<DraftGrid> list = (from g in Session.Document.Grids
			where g.Axis == GridAxis.X
			orderby g.PositionMm
			select g).ToList();
		List<DraftGrid> list2 = (from g in Session.Document.Grids
			where g.Axis == GridAxis.Y
			orderby g.PositionMm
			select g).ToList();
		if (list.Count != 0 || list2.Count != 0)
		{
			double num = nullable_9?.X ?? ((list.Count <= 0) ? 0.0 : list[0].PositionMm);
			double num2 = nullable_9?.Y ?? ((list2.Count <= 0) ? 0.0 : list2[0].PositionMm);
			List<IDraftCommand> list3 = new List<IDraftCommand>();
			foreach (DraftGrid grid in Session.Document.Grids)
			{
				double num3 = ((grid.Axis != GridAxis.X) ? (grid.PositionMm - num2) : (grid.PositionMm - num));
				num3 = Math.Round(num3 / 10.0) * 10.0;
				list3.Add(new EditGridCommand(new DraftGrid(grid.Id, grid.Name, grid.Axis, num3)));
			}
			if (Session.Document.Elements.Count > 0)
			{
				DraftVector2 gn3RsClg81XuXEWYix6y_ = new DraftVector2(0.0 - num, 0.0 - num2);
				foreach (StructuralElement element in Session.Document.Elements)
				{
					StructuralElement yt13eglalaLmuXREb6Na_ = ElementEditOperations.GxpldnHXvYQ(element, gn3RsClg81XuXEWYix6y_);
					list3.Add(new EditElementCommand(yt13eglalaLmuXREb6Na_, "Dời cấu kiện về gốc"));
				}
			}
			Session.jsllAo6DhwW(new CompositeDraftCommand("Dời hệ trục và mô hình về gốc (0, 0)", list3));
			sbCl0oTbIZN();
			YXSlXAXIDGb();
			JmolfhMMIkd($"Đã dời toàn bộ hệ trục về gốc (0, 0) (Mốc cũ: {num:0}, {num2:0}).");
		}
		else
		{
			StatusText = "Chưa có trục nào trong dự án để dời về gốc.";
		}
	}

	private void YyglfZW8SDc(string? string_18)
	{
		CadUnderlayData cadUnderlayData2 = hdvlfBfaYJx();
		if (cadUnderlayData2 == null || !cadUnderlayData2.HasContent)
		{
			StatusText = "Chưa có dữ liệu nền CAD.";
			return;
		}
		HashSet<string> I2SJQbmK71O = new HashSet<string>(from l in cadUnderlayData2.Layers
			where !l.IsVisible
			select l.Name, StringComparer.OrdinalIgnoreCase);
		if (string.IsNullOrWhiteSpace(string_18))
		{
			if (SelectedCadEntity == null || I2SJQbmK71O.Contains(SelectedCadEntity.LayerName))
			{
				if (I1Rl85CKTML.Count > 0)
				{
					CadEntity cadEntity = I1Rl85CKTML.FirstOrDefault((CadEntity e) =>
					{
						if (I2SJQbmK71O.Contains(e.LayerName))
						{
							return false;
						}
						return e.LayerName.IndexOf("ranh", StringComparison.OrdinalIgnoreCase) >= 0 || e.LayerName.IndexOf("boundary", StringComparison.OrdinalIgnoreCase) >= 0;
					});
					string_18 = ((cadEntity != null) ? cadEntity.LayerName : I1Rl85CKTML.FirstOrDefault((CadEntity e) => !I2SJQbmK71O.Contains(e.LayerName))?.LayerName);
				}
			}
			else
			{
				string_18 = SelectedCadEntity.LayerName;
			}
		}
		CadEntity cadEntity2 = null;
		if (nogl88eFoTa.HasValue)
		{
			DraftBounds b = nogl88eFoTa.Value;
			cadEntity2 = (from e in cadUnderlayData2.Entities
				where !I2SJQbmK71O.Contains(e.LayerName) && (string.IsNullOrWhiteSpace(string_18) || string.Equals(e.LayerName, string_18, StringComparison.OrdinalIgnoreCase)) && e.IsClosed && e.Points.Count >= 3 && e.MinX <= b.MaxX && e.MaxX >= b.MinX && e.MinY <= b.MaxY && e.MaxY >= b.MinY
				orderby e.AreaMm2 descending
				select e).FirstOrDefault();
			if (cadEntity2 == null)
			{
				cadEntity2 = (from e in cadUnderlayData2.Entities
					where !I2SJQbmK71O.Contains(e.LayerName) && e.IsClosed && e.Points.Count >= 3 && e.MinX <= b.MaxX && e.MaxX >= b.MinX && e.MinY <= b.MaxY && e.MaxY >= b.MinY
					orderby e.AreaMm2 descending
					select e).FirstOrDefault();
			}
		}
		else if (SelectedCadEntity == null || I2SJQbmK71O.Contains(SelectedCadEntity.LayerName) || !SelectedCadEntity.IsClosed || SelectedCadEntity.Points.Count < 3)
		{
			if (string.IsNullOrWhiteSpace(string_18) || I2SJQbmK71O.Contains(string_18))
			{
				StatusText = "Vui lòng chọn 1 Layer Ranh đất đang bật hoặc quét chọn đường bao trên Canvas.";
				return;
			}
			cadEntity2 = (from e in cadUnderlayData2.Entities
				where !I2SJQbmK71O.Contains(e.LayerName) && string.Equals(e.LayerName, string_18, StringComparison.OrdinalIgnoreCase) && e.IsClosed && e.Points.Count >= 3
				orderby e.AreaMm2 descending
				select e).FirstOrDefault();
		}
		else
		{
			cadEntity2 = SelectedCadEntity;
		}
		if (cadEntity2 == null)
		{
			StatusText = "Không tìm thấy Polyline kín nào " + (string.IsNullOrWhiteSpace(string_18) ? "" : ("trên Layer [" + string_18 + "]")) + " trong phạm vi chọn.";
			return;
		}
		DraftBoundary njT0WZlqOmatJyYnDuQ3_ = new DraftBoundary(DraftEntityId.tUjlq3yy5Z6(), BoundaryKind.Site, new DraftPolygon(cadEntity2.Points));
		Session.jsllAo6DhwW(new EditSiteBoundaryCommand(njT0WZlqOmatJyYnDuQ3_));
		JmolfhMMIkd($"Đã nhận Ranh đất gồm {cadEntity2.Points.Count} đỉnh {(string.IsNullOrWhiteSpace(string_18) ? "" : ("từ Layer [" + string_18 + "]"))}.");
	}

	private void GARlfPDB9dw()
	{
		if (SelectedCadEntity == null)
		{
			StatusText = "Vui lòng click chọn 1 nét CAD trên Canvas trước.";
			return;
		}
		CadEntity selectedCadEntity = SelectedCadEntity;
		if (selectedCadEntity.IsRectangle || selectedCadEntity.EntityType == CadEntityType.Circle)
		{
			double num = Math.Round(selectedCadEntity.WidthMm / 10.0) * 10.0;
			double num2 = Math.Round(selectedCadEntity.DepthMm / 10.0) * 10.0;
			if (num < 100.0)
			{
				num = 220.0;
			}
			if (!(num2 >= 100.0))
			{
				num2 = 220.0;
			}
			string A9dJQQbFMJO = $"C{num:0}x{num2:0}";
			SectionProfile sectionProfile2 = Session.Document.Sections.FirstOrDefault((SectionProfile s) => s.Supports(StructuralElementCategory.Column) && s.Name.Equals(A9dJQQbFMJO, StringComparison.OrdinalIgnoreCase));
			if (sectionProfile2 == null)
			{
				sectionProfile2 = new SectionProfile(DraftSectionId.vGflqhjadgl(), A9dJQQbFMJO, SectionShape.Rectangular, SectionProfileUsage.Column | SectionProfileUsage.Foundation, num, num2, 0.0, null, SelectedDefaultColumnFamily);
				Session.Document.RROlqzT9USG(sectionProfile2);
				bPyl0HjiVlV();
			}
			ColumnElement yt13eglalaLmuXREb6Na_ = new ColumnElement(DraftEntityId.tUjlq3yy5Z6(), ActiveLevelId, sectionProfile2.Id, selectedCadEntity.Center);
			Session.jsllAo6DhwW(new AddElementCommand(yt13eglalaLmuXREb6Na_, "Tạo cột " + A9dJQQbFMJO + " từ nét CAD"));
			JmolfhMMIkd($"Đã tạo 1 Cột {A9dJQQbFMJO} tại ({selectedCadEntity.Center.X:N0}, {selectedCadEntity.Center.Y:N0}).");
		}
		else if (selectedCadEntity.EntityType != CadEntityType.Line || selectedCadEntity.Points.Count < 2)
		{
			if (selectedCadEntity.IsClosed && selectedCadEntity.Points.Count >= 3)
			{
				DraftBoundary njT0WZlqOmatJyYnDuQ3_ = new DraftBoundary(DraftEntityId.tUjlq3yy5Z6(), BoundaryKind.Site, new DraftPolygon(selectedCadEntity.Points));
				Session.jsllAo6DhwW(new EditSiteBoundaryCommand(njT0WZlqOmatJyYnDuQ3_));
				JmolfhMMIkd($"Đã tạo Ranh đất ({selectedCadEntity.Points.Count} đỉnh) từ Polyline CAD.");
			}
		}
		else
		{
			string cXmJQrywrL3 = "D200x350";
			SectionProfile sectionProfile3 = Session.Document.Sections.FirstOrDefault((SectionProfile s) => s.Supports(StructuralElementCategory.Beam) && s.Name.Equals(cXmJQrywrL3, StringComparison.OrdinalIgnoreCase));
			if (sectionProfile3 == null)
			{
				sectionProfile3 = new SectionProfile(DraftSectionId.vGflqhjadgl(), cXmJQrywrL3, SectionShape.Rectangular, SectionProfileUsage.Beam, 200.0, 350.0, 0.0, null, SelectedDefaultBeamFamily);
				Session.Document.RROlqzT9USG(sectionProfile3);
				bPyl0HjiVlV();
			}
			BeamElement structuralElement_2 = new BeamElement(draftSegment_1: new DraftSegment(selectedCadEntity.Points[0], selectedCadEntity.Points[1]), draftEntityId_1: DraftEntityId.tUjlq3yy5Z6(), cg7MEClqRoP1PRRXRqF0_1: ActiveLevelId, draftSectionId_0: sectionProfile3.Id);
			Session.jsllAo6DhwW(new AddElementCommand(structuralElement_2, "Tạo dầm từ nét CAD"));
			JmolfhMMIkd($"Đã tạo 1 Dầm (L={selectedCadEntity.LengthMm:N0} mm) từ nét CAD.");
		}
	}

	private void x14lfRLEQsk()
	{
		Gm2l7LIo6dv = true;
		jn2l7CCNrtY = false;
		ActiveTool = "Chọn mốc nguồn";
		StatusText = "Click 1 điểm mốc trên mặt bằng CAD (ví dụ: giao điểm Trục 1 - A hoặc tâm 1 cột góc) để làm mốc đẩy...";
	}

	private void nLylfJ8SDuy()
	{
		jn2l7CCNrtY = true;
		Gm2l7LIo6dv = false;
		ActiveTool = "Chọn mốc đích";
		StatusText = "Click 1 điểm mốc đích trên hệ trục dự án (hoặc để mặc định (0, 0))...";
	}

	private void FUrlfDugJ6n()
	{
		PushBasePoint = null;
		PushTargetPoint = null;
		StatusText = "Đã đặt lại điểm mốc đẩy tầng.";
	}

	private void syylfbohxuU(bool bool_21 = true)
	{
		List<DraftEntityId> list = SelectionIds.ToList();
		if (list.Count == 0)
		{
			StatusText = "Vui lòng quét chọn các cấu kiện trên Canvas trước khi bấm Đẩy lên tầng.";
			return;
		}
		DraftLevel HWHJQfJEDh8 = TargetLevelForPush ?? SelectedLevel ?? Levels.FirstOrDefault();
		if (HWHJQfJEDh8 == null)
		{
			StatusText = "Vui lòng chọn Tầng đích trong danh sách.";
			return;
		}
		if (!PushBasePoint.HasValue)
		{
			x14lfRLEQsk();
			return;
		}
		DraftPoint value = PushBasePoint.Value;
		DraftPoint draftPoint2 = PushTargetPoint ?? new DraftPoint(0.0, 0.0);
		DraftVector2 v6yJQILC30H = draftPoint2 - value;
		double x = v6yJQILC30H.X;
		double y = v6yJQILC30H.Y;
		DraftLevelId id = HWHJQfJEDh8.Id;
		DraftLevelId? draftLevelId = Levels.OrderBy((DraftLevel l) => l.ElevationMm).FirstOrDefault((DraftLevel l) => l.ElevationMm > HWHJQfJEDh8.ElevationMm)?.Id;
		List<IDraftCommand> list2 = new List<IDraftCommand>();
		int num = 0;
		foreach (DraftEntityId item in list)
		{
			if (!Session.Document.boXlgCnG9Rl(item, out var yt13eglalaLmuXREb6Na_))
			{
				continue;
			}
			if (!(yt13eglalaLmuXREb6Na_ is ColumnElement columnElement))
			{
				if (!(yt13eglalaLmuXREb6Na_ is BeamElement beamElement))
				{
					if (!(yt13eglalaLmuXREb6Na_ is SlabElement slabElement))
					{
						if (!(yt13eglalaLmuXREb6Na_ is WallElement wallElement))
						{
							if (yt13eglalaLmuXREb6Na_ is SlabOpeningElement slabOpeningElement)
							{
								List<DraftPoint> ienumerable_ = slabOpeningElement.Boundary.Vertices.Select((DraftPoint v) => v + v6yJQILC30H).ToList();
								SlabOpeningElement structuralElement_2 = new SlabOpeningElement(DraftEntityId.tUjlq3yy5Z6(), id, slabOpeningElement.HostSlabId, new DraftPolygon(ienumerable_), slabOpeningElement.BaseOffsetMm, draftLevelId ?? slabOpeningElement.TopLevelId, slabOpeningElement.TopOffsetMm);
								list2.Add(new AddElementCommand(structuralElement_2));
								num++;
							}
							else if (yt13eglalaLmuXREb6Na_ is FoundationElement qUqIEFlaWSHBMmuC8lt3)
							{
								DraftPoint loI0k5lg2Z3RJo5lEPGj_ = qUqIEFlaWSHBMmuC8lt3.Location + v6yJQILC30H;
								FoundationElement structuralElement_3 = new FoundationElement(DraftEntityId.tUjlq3yy5Z6(), id, qUqIEFlaWSHBMmuC8lt3.SectionProfileId ?? DraftSectionId.vGflqhjadgl(), loI0k5lg2Z3RJo5lEPGj_, qUqIEFlaWSHBMmuC8lt3.RotationDegrees, qUqIEFlaWSHBMmuC8lt3.Alignment, qUqIEFlaWSHBMmuC8lt3.BaseOffsetMm);
								list2.Add(new AddElementCommand(structuralElement_3));
								num++;
							}
						}
						else
						{
							DraftSegment noge7elgqlsPUyYRUQcm_ = new DraftSegment(wallElement.CenterLine.Start + v6yJQILC30H, wallElement.CenterLine.End + v6yJQILC30H);
							WallElement structuralElement_4 = new WallElement(DraftEntityId.tUjlq3yy5Z6(), id, wallElement.SectionProfileId ?? DraftSectionId.vGflqhjadgl(), noge7elgqlsPUyYRUQcm_, wallElement.UnconnectedHeightMm, wallElement.Alignment, wallElement.BaseOffsetMm);
							list2.Add(new AddElementCommand(structuralElement_4));
							num++;
						}
					}
					else
					{
						List<DraftPoint> ienumerable_2 = slabElement.Boundary.Vertices.Select((DraftPoint v) => v + v6yJQILC30H).ToList();
						SlabElement structuralElement_5 = new SlabElement(DraftEntityId.tUjlq3yy5Z6(), id, slabElement.SectionProfileId ?? DraftSectionId.vGflqhjadgl(), new DraftPolygon(ienumerable_2), slabElement.BaseOffsetMm);
						list2.Add(new AddElementCommand(structuralElement_5));
						num++;
					}
				}
				else
				{
					BeamElement structuralElement_6 = ((beamElement.IsArc && beamElement.Arc.HasValue) ? new BeamElement(DraftEntityId.tUjlq3yy5Z6(), id, beamElement.SectionProfileId ?? DraftSectionId.vGflqhjadgl(), new DraftArc(beamElement.Arc.Value.Start + v6yJQILC30H, beamElement.Arc.Value.Mid + v6yJQILC30H, beamElement.Arc.Value.End + v6yJQILC30H), beamElement.Alignment, beamElement.BaseOffsetMm) : new BeamElement(DraftEntityId.tUjlq3yy5Z6(), id, beamElement.SectionProfileId ?? DraftSectionId.vGflqhjadgl(), new DraftSegment(beamElement.CenterLine.Start + v6yJQILC30H, beamElement.CenterLine.End + v6yJQILC30H), beamElement.Alignment, beamElement.BaseOffsetMm));
					list2.Add(new AddElementCommand(structuralElement_6));
					num++;
				}
			}
			else
			{
				DraftPoint draftPoint_2 = columnElement.Location + v6yJQILC30H;
				ColumnElement structuralElement_7 = new ColumnElement(DraftEntityId.tUjlq3yy5Z6(), id, columnElement.SectionProfileId ?? DraftSectionId.vGflqhjadgl(), draftPoint_2, columnElement.RotationDegrees, columnElement.Alignment, columnElement.BaseOffsetMm, draftLevelId ?? columnElement.TopLevelId, columnElement.TopOffsetMm);
				list2.Add(new AddElementCommand(structuralElement_7));
				num++;
			}
		}
		if (list2.Count <= 0)
		{
			StatusText = "Không có cấu kiện hợp lệ nào được chọn để đẩy.";
			return;
		}
		string string_ = $"Đẩy {num} cấu kiện lên {HWHJQfJEDh8.Name}";
		Session.jsllAo6DhwW(new CompositeDraftCommand(string_, list2));
		JmolfhMMIkd($"Đã đẩy thành công {num} cấu kiện lên [{HWHJQfJEDh8.Name}] (mốc: {x:+0;-0;0}, {y:+0;-0;0} mm). Cấu kiện trên CAD vẫn được giữ nguyên để tiếp tục thao tác.");
	}

	private LinkUnderlayData? Fhylfvdvbsd()
	{
		if (k9Zl8XFkJ2k.Count != 0)
		{
			if (!Session.Document.CJqlgHN2OXp(ActiveLevelId, out var W2ZJQ8jt8sv))
			{
				return null;
			}
			if (k9Zl8XFkJ2k.TryGetValue(W2ZJQ8jt8sv.Name, out LinkUnderlayData value))
			{
				return value;
			}
			return k9Zl8XFkJ2k.Values.OrderBy((LinkUnderlayData d) => Math.Abs(d.ElevationMm - W2ZJQ8jt8sv.ElevationMm)).FirstOrDefault();
		}
		return null;
	}

	private CadUnderlayData? hdvlfBfaYJx()
	{
		if (pZbl8IGCprq.Count == 0)
		{
			return null;
		}
		if (ViewMode == CanvasViewMode.CadMaster)
		{
			CadUnderlayData cadUnderlayData2 = pZbl8IGCprq.Values.FirstOrDefault();
			if (cadUnderlayData2 == null)
			{
				return null;
			}
			if (r96l7iIalF2 == null || !(Math.Abs(r96l7iIalF2.UnitScale - cadUnderlayData2.UnitScale) <= 0.0001) || r96l7iIalF2.MasterTotalCount != cadUnderlayData2.MasterEntities.Count)
			{
				r96l7iIalF2 = new CadUnderlayData("CAD Master", null, null, null, cadUnderlayData2.MasterEntities, cadUnderlayData2.Layers)
				{
					UnitScale = cadUnderlayData2.UnitScale,
					OffsetX = 0.0,
					OffsetY = 0.0
				};
			}
			return r96l7iIalF2;
		}
		if (Session.Document.CJqlgHN2OXp(ActiveLevelId, out var a1pAeylq2gKgmJQGorCV_))
		{
			if (!pZbl8IGCprq.TryGetValue(a1pAeylq2gKgmJQGorCV_.Name, out CadUnderlayData value))
			{
				return null;
			}
			return value;
		}
		return null;
	}

	private CanvasScene eWZlfGw67Dn()
	{
		bool bool_;
		DraftLevelId? nullable_ = ((!(bool_ = ViewMode == CanvasViewMode.CadMaster)) ? new DraftLevelId?(ActiveLevelId) : ((DraftLevelId?)null));
		return rNLlWOxx5fk.ltnloq0DW8H(Session.Document, nullable_, Visibility, Fhylfvdvbsd(), UnderlayOptions, hdvlfBfaYJx(), CadUnderlayOptions, bool_);
	}

	private void JmolfhMMIkd(string string_18)
	{
		if (!z7ql7eDkXF3)
		{
			z7ql7eDkXF3 = true;
			try
			{
				LehlfwaZ3LM(string_18);
				return;
			}
			finally
			{
				z7ql7eDkXF3 = false;
			}
		}
		StatusText = string_18;
	}

	private void LehlfwaZ3LM(string string_18)
	{
		if (!Session.Document.CJqlgHN2OXp(ActiveLevelId, out var _))
		{
			ActiveLevelId = Levels.First().Id;
		}
		Scene = eWZlfGw67Dn();
		sbCl0oTbIZN();
		ln5l0pMI33d();
		StatusText = string_18;
		NL0lf4hvXlG("IsDirty");
		YXSlXAXIDGb();
		NL0lf4hvXlG("Document");
		NL0lf4hvXlG("ViewModeTitle");
		NL0lf4hvXlG("HasLinkData");
		NL0lf4hvXlG("LinkUnderlaySummaryText");
		zdolfrCTyVQ();
		CommandManager.InvalidateRequerySuggested();
	}

	private void jIulfQyhcXW(string string_18)
	{
		if (!Session.Document.CJqlgHN2OXp(ActiveLevelId, out var _))
		{
			ActiveLevelId = Levels.First().Id;
		}
		G2BlWFJgDpC.WAOlYVTBTTa(ActiveLevelId);
		NL0lf4hvXlG("Levels");
		NL0lf4hvXlG("ElevationLevels");
		NL0lf4hvXlG("SelectedLevel");
		NL0lf4hvXlG("CanDeleteLevel");
		NL0lf4hvXlG("HasLevelAbove");
		NL0lf4hvXlG("HasLevelBelow");
		NL0lf4hvXlG("CurrentTypicalGroup");
		NL0lf4hvXlG("CanCreateTypicalGroup");
		NL0lf4hvXlG("CanDetachTypicalLevel");
		NL0lf4hvXlG("TypicalScopeSummary");
		csYlf6HM5eh();
		JmolfhMMIkd(string_18);
	}

	private void csYlf6HM5eh()
	{
		if (Session.Document.CJqlgHN2OXp(ActiveLevelId, out var a1pAeylq2gKgmJQGorCV_))
		{
			NCll8C1iMqf = a1pAeylq2gKgmJQGorCV_.Name;
			wwel8iCRobu = a1pAeylq2gKgmJQGorCV_.ElevationMm;
			NL0lf4hvXlG("LevelName");
			NL0lf4hvXlG("LevelElevationMm");
		}
	}

	private void zdolfrCTyVQ()
	{
		NL0lf4hvXlG("SelectionIds");
		NL0lf4hvXlG("HasSelection");
		NL0lf4hvXlG("SelectedCount");
		NL0lf4hvXlG("SelectedSummary");
		NL0lf4hvXlG("HasSelectedStructuralElements");
		FYmlfXxNhOm();
		NL0lf4hvXlG("CompatibleSections");
		NL0lf4hvXlG("CanEditStructural");
		NL0lf4hvXlG("CanEditGrid");
		NL0lf4hvXlG("CanAlignToGrid");
		NL0lf4hvXlG("CanDeleteLevel");
		NL0lf4hvXlG("HasLevelAbove");
		NL0lf4hvXlG("HasLevelBelow");
		NL0lf4hvXlG("CanGoNextLevel");
		NL0lf4hvXlG("CanGoPreviousLevel");
		NL0lf4hvXlG("InspectorCategory");
		NL0lf4hvXlG("PreviewPrimitives");
		CommandManager.InvalidateRequerySuggested();
	}

	private void FYmlfXxNhOm()
	{
		MMol8Hyj4Kp = true;
		try
		{
			List<StructuralElement> list = SelectedElements();
			if (list.Count > 0)
			{
				SelectedInspectorTabIndex = 1;
				StructuralElement structuralElement2 = list[0];
				WeXlWtIWHTs = ((structuralElement2.SectionProfileId.HasValue && Session.Document.CKklgLXWDhO(structuralElement2.SectionProfileId.Value, out var pRHT0GlqVLOP9ZMEH8dQ_)) ? pRHT0GlqVLOP9ZMEH8dQ_ : null);
				gW2l8VrMtLs = structuralElement2.BaseOffsetMm;
				vFalWzKpLZn = SDMlfanHoOR(structuralElement2);
				dDgl8n8NK9P = CQAlfKDBQ6X(structuralElement2);
				WNXl8stb53j = TGNlfEu1KEL(structuralElement2);
				ColumnElement e9uJQ1QPCCR = structuralElement2 as ColumnElement;
				if (e9uJQ1QPCCR != null)
				{
					R0JluuwGr20 = Session.Document.Levels.FirstOrDefault((DraftLevel l) => l.Id == e9uJQ1QPCCR.LevelId);
					VI2lu1LlEIV = (e9uJQ1QPCCR.TopLevelId.HasValue ? Session.Document.Levels.FirstOrDefault((DraftLevel l) => l.Id == e9uJQ1QPCCR.TopLevelId.Value) : null);
					dOJlu7RP7i6 = e9uJQ1QPCCR.BaseOffsetMm;
					waSluOjAVMx = e9uJQ1QPCCR.TopOffsetMm;
					cswl79wDvS1 = e9uJQ1QPCCR.RotationDegrees;
					WJHl7lnbcn2 = 0.0;
					qtxl7MaCW21 = 0.0;
					i9Tl7xyOsAq = false;
					bAyl7mrJaVm = false;
					NL0lf4hvXlG("SelectedColumnRotation");
					NL0lf4hvXlG("SelectedColumnOffsetX");
					NL0lf4hvXlG("SelectedColumnOffsetY");
					NL0lf4hvXlG("SelectedColumnMirrorX");
					NL0lf4hvXlG("SelectedColumnMirrorY");
				}
				else
				{
					SlabOpeningElement CjlJQqBDcx2 = structuralElement2 as SlabOpeningElement;
					if (CjlJQqBDcx2 != null)
					{
						R0JluuwGr20 = Session.Document.Levels.FirstOrDefault((DraftLevel l) => l.Id == CjlJQqBDcx2.LevelId);
						VI2lu1LlEIV = ((!CjlJQqBDcx2.TopLevelId.HasValue) ? null : Session.Document.Levels.FirstOrDefault((DraftLevel l) => l.Id == CjlJQqBDcx2.TopLevelId.Value));
						dOJlu7RP7i6 = CjlJQqBDcx2.BaseOffsetMm;
						waSluOjAVMx = CjlJQqBDcx2.TopOffsetMm;
					}
					else
					{
						R0JluuwGr20 = null;
						VI2lu1LlEIV = null;
						dOJlu7RP7i6 = 0.0;
						waSluOjAVMx = 0.0;
					}
				}
				NL0lf4hvXlG("InspectorSection");
				NL0lf4hvXlG("InspectorBaseOffsetMm");
				NL0lf4hvXlG("InspectorAlignment");
				NL0lf4hvXlG("InspectorRotationDegrees");
				NL0lf4hvXlG("InspectorHeightMm");
				NL0lf4hvXlG("InspectorColumnBaseLevel");
				NL0lf4hvXlG("InspectorColumnTopLevel");
				NL0lf4hvXlG("InspectorColumnBaseOffsetMm");
				NL0lf4hvXlG("InspectorColumnTopOffsetMm");
				NL0lf4hvXlG("IsColumnSelected");
				NL0lf4hvXlG("IsMultiLevelSelected");
				NL0lf4hvXlG("MultiLevelHeaderTitle");
			}
			if (list.Count != 1 || !(list[0] is BeamElement beamElement_))
			{
				SelectedBeamDimInfo = null;
			}
			else
			{
				SelectedBeamDimInfo = BeamDimensionHelper.TYllKnv2qNe(Session.Document, beamElement_, xZ3l8vvLyRa);
				if (SelectedBeamDimInfo != null)
				{
					SelectedBeamRef1Distance = SelectedBeamDimInfo.Ref1DistanceMm;
					SelectedBeamRef2Distance = SelectedBeamDimInfo.Ref2DistanceMm;
				}
			}
			if (CanEditGrid && Session.Document.imglgUvROSb(SelectionIds.First(), out var qctkcFlqWSLUZOg3NJGY_))
			{
				WNpl8UQGFyJ = qctkcFlqWSLUZOg3NJGY_.Name;
				SNIl8Lkmxxy = qctkcFlqWSLUZOg3NJGY_.PositionMm;
				NL0lf4hvXlG("GridName");
				NL0lf4hvXlG("GridPositionMm");
			}
		}
		finally
		{
			MMol8Hyj4Kp = false;
		}
	}

	public void b9olf0y5Uu0()
	{
		DimMeasureMode = ((DimMeasureMode == DimMeasureMode.FaceToFace) ? DimMeasureMode.FaceToGrid : DimMeasureMode.FaceToFace);
	}

	public void cWUlf2rautK(DraftEntityId draftEntityId_0, bool bool_21)
	{
		if (draftEntityId_0.IsEmpty)
		{
			if (!bool_21)
			{
				Session.Selection.Clear();
			}
			zdolfrCTyVQ();
			JmolfhMMIkd("Bỏ chọn");
		}
		else
		{
			if (!bool_21)
			{
				Session.Selection.Uk2ldbR52nO(draftEntityId_0);
			}
			else
			{
				Session.Selection.Toggle(draftEntityId_0);
			}
			zdolfrCTyVQ();
			JmolfhMMIkd("Đã chọn cấu kiện 3D");
		}
	}

	public void C4ElffZBn23(IEnumerable<DraftEntityId> ienumerable_0, bool bool_21)
	{
		object obj;
		if (ienumerable_0 != null)
		{
			obj = ienumerable_0.Where((DraftEntityId id) => !id.IsEmpty).ToList();
			if (obj != null)
			{
				goto IL_001f;
			}
		}
		else
		{
			obj = null;
		}
		obj = new List<DraftEntityId>();
		goto IL_001f;
		IL_001f:
		List<DraftEntityId> list = (List<DraftEntityId>)obj;
		if (list.Count != 0)
		{
			if (!bool_21)
			{
				Session.Selection.Clear();
			}
			Session.Selection.r3oldvErhoq(list);
			zdolfrCTyVQ();
			JmolfhMMIkd($"Đã chọn {list.Count} cấu kiện 3D");
		}
		else
		{
			if (!bool_21)
			{
				Session.Selection.Clear();
			}
			zdolfrCTyVQ();
			JmolfhMMIkd("Bỏ chọn");
		}
	}

	private void cYelfI9VMpx(string? string_18)
	{
		if (string.IsNullOrWhiteSpace(string_18))
		{
			return;
		}
		string text = string_18.ToLowerInvariant();
		if (text != null)
		{
			switch (text.Length)
			{
			case 15:
				if (!(text == "underlaycolumns"))
				{
					break;
				}
				goto IL_00bd;
			case 10:
				if (text == "foundation")
				{
					Visibility.ShowFoundations = !Visibility.ShowFoundations;
				}
				break;
			case 11:
				if (!(text == "columnbelow"))
				{
					break;
				}
				goto IL_00bd;
			case 7:
			{
				char c = text[0];
				if (c == 'c')
				{
					if (!(text == "cotduoi"))
					{
						break;
					}
					goto IL_00bd;
				}
				if (c != 'o')
				{
					if (c != 'r' || !(text == "ranhdat"))
					{
						break;
					}
					goto IL_0313;
				}
				if (text == "opening")
				{
					Visibility.ShowOpenings = !Visibility.ShowOpenings;
				}
				break;
			}
			case 4:
				switch (text[0])
				{
				case 'w':
					if (text == "wall")
					{
						Visibility.ShowWalls = !Visibility.ShowWalls;
					}
					break;
				case 't':
					goto IL_01bc;
				case 'b':
					if (text == "beam")
					{
						Visibility.ShowBeams = !Visibility.ShowBeams;
					}
					break;
				case 'g':
					if (text == "grid")
					{
						Visibility.ShowGrids = !Visibility.ShowGrids;
					}
					break;
				case 's':
					if (text == "slab")
					{
						Visibility.ShowSlabs = !Visibility.ShowSlabs;
					}
					break;
				case 'r':
					goto IL_03f8;
				}
				break;
			case 6:
			{
				char c = text[0];
				if (c == 'c')
				{
					if (text == "column")
					{
						Visibility.ShowColumns = !Visibility.ShowColumns;
					}
					break;
				}
				if (c != 'l' || !(text == "labels"))
				{
					break;
				}
				goto IL_0049;
			}
			case 12:
			{
				char c = text[0];
				if (c == 'c')
				{
					if (!(text == "columnsbelow"))
					{
						break;
					}
					goto IL_00bd;
				}
				if (c != 's' || !(text == "siteboundary"))
				{
					break;
				}
				goto IL_0313;
			}
			case 9:
				if (!(text == "dimension"))
				{
					break;
				}
				goto IL_01f9;
			case 5:
				if (!(text == "label"))
				{
					break;
				}
				goto IL_0049;
			case 3:
			{
				char c = text[0];
				if (c != 'd')
				{
					if (c != 't' || !(text == "tag"))
					{
						break;
					}
					goto IL_0049;
				}
				if (!(text == "dim"))
				{
					break;
				}
				goto IL_01f9;
			}
			case 8:
				{
					if (!(text == "boundary"))
					{
						break;
					}
					goto IL_0313;
				}
				IL_01bc:
				if (!(text == "tags"))
				{
					break;
				}
				goto IL_0049;
				IL_03f8:
				if (!(text == "ranh"))
				{
					break;
				}
				goto IL_0313;
				IL_01f9:
				Visibility.ShowDimensions = !Visibility.ShowDimensions;
				break;
				IL_0049:
				Visibility.ShowLabels = !Visibility.ShowLabels;
				break;
				IL_0313:
				Visibility.ShowSiteBoundary = !Visibility.ShowSiteBoundary;
				break;
				IL_00bd:
				Visibility.ShowColumnsBelow = !Visibility.ShowColumnsBelow;
				break;
			}
		}
		NL0lf4hvXlG("Visibility");
		JmolfhMMIkd("Đã đổi hiển thị: " + string_18);
	}

	private void zKflfyPhpiJ(string? string_18)
	{
		if (string.IsNullOrWhiteSpace(string_18))
		{
			return;
		}
		string text = string_18.ToLowerInvariant();
		if (text != null)
		{
			switch (text.Length)
			{
			case 17:
				if (!(text == "gridintersections"))
				{
					break;
				}
				goto IL_000c;
			case 6:
			{
				char c = text[1];
				if (c != 'e')
				{
					if (c != 'o' || !(text == "corner"))
					{
						break;
					}
					goto IL_018d;
				}
				if (!(text == "center"))
				{
					break;
				}
				goto IL_01ab;
			}
			case 7:
			{
				char c = text[2];
				if (c != 'a')
				{
					if (c != 'n')
					{
						if (c != 'r' || !(text == "corners"))
						{
							break;
						}
						goto IL_018d;
					}
					if (!(text == "centers"))
					{
						break;
					}
					goto IL_01ab;
				}
				if (!(text == "nearest"))
				{
					break;
				}
				goto IL_00e4;
			}
			case 8:
			{
				char c = text[0];
				if (c == 'e')
				{
					if (!(text == "endpoint"))
					{
						break;
					}
					goto IL_0059;
				}
				if (c == 'g')
				{
					if (!(text == "gridline"))
					{
						break;
					}
					goto IL_003b;
				}
				if (c != 'm' || !(text == "midpoint"))
				{
					break;
				}
				goto IL_0125;
			}
			case 9:
			{
				char c = text[0];
				if (c != 'e')
				{
					if (c == 'g')
					{
						if (!(text == "gridlines"))
						{
							break;
						}
						goto IL_003b;
					}
					if (c != 'm' || !(text == "midpoints"))
					{
						break;
					}
					goto IL_0125;
				}
				if (!(text == "endpoints"))
				{
					break;
				}
				goto IL_0059;
			}
			case 13:
			{
				char c = text[0];
				if (c != 'i')
				{
					if (c != 'n')
					{
						if (c == 'p' && text == "perpendicular")
						{
							SnapOptions.Perpendicular = !SnapOptions.Perpendicular;
						}
						break;
					}
					if (!(text == "nearestonbeam"))
					{
						break;
					}
					goto IL_00e4;
				}
				if (!(text == "intersections"))
				{
					break;
				}
				goto IL_023c;
			}
			case 12:
				if (!(text == "intersection"))
				{
					break;
				}
				goto IL_023c;
			case 16:
				{
					if (!(text == "gridintersection"))
					{
						break;
					}
					goto IL_000c;
				}
				IL_018d:
				SnapOptions.Corners = !SnapOptions.Corners;
				break;
				IL_0125:
				SnapOptions.Midpoints = !SnapOptions.Midpoints;
				break;
				IL_01ab:
				SnapOptions.Centers = !SnapOptions.Centers;
				break;
				IL_00e4:
				SnapOptions.NearestOnBeam = !SnapOptions.NearestOnBeam;
				break;
				IL_000c:
				SnapOptions.GridIntersections = !SnapOptions.GridIntersections;
				break;
				IL_023c:
				SnapOptions.Intersections = !SnapOptions.Intersections;
				break;
				IL_003b:
				SnapOptions.GridLines = !SnapOptions.GridLines;
				break;
				IL_0059:
				SnapOptions.Endpoints = !SnapOptions.Endpoints;
				break;
			}
		}
		NL0lf4hvXlG("SnapOptions");
		JmolfhMMIkd("Đã cập nhật chế độ bắt điểm: " + string_18);
	}

	private void CuglfSb3STN()
	{
		if (SelectedBeamDimInfo == null || !SelectedBeamDimInfo.HasRef1)
		{
			return;
		}
		List<StructuralElement> list = SelectedElements();
		if (list.Count == 1 && list[0] is BeamElement yt13eglalaLmuXREb6Na_)
		{
			DraftVector2 draftVector2 = SelectedBeamDimInfo.Ref1Start - SelectedBeamDimInfo.Ref1End;
			double length = draftVector2.Length;
			if (length >= 0.001)
			{
				DraftVector2 draftVector22 = draftVector2 / length;
				DraftVector2 gn3RsClg81XuXEWYix6y_ = SelectedBeamDimInfo.Ref1End + draftVector22 * SelectedBeamRef1Distance - SelectedBeamDimInfo.Ref1Start;
				Session.jsllAo6DhwW(new EditElementCommand(ElementEditOperations.GxpldnHXvYQ(yt13eglalaLmuXREb6Na_, gn3RsClg81XuXEWYix6y_), "Định vị dầm theo mốc 1"));
				JmolfhMMIkd($"Đã định vị dầm cách {SelectedBeamDimInfo.Ref1Name} {SelectedBeamRef1Distance:N0} mm.");
			}
		}
	}

	private void BoTlfWmBatG()
	{
		if (SelectedBeamDimInfo == null || !SelectedBeamDimInfo.HasRef2)
		{
			return;
		}
		List<StructuralElement> list = SelectedElements();
		if (list.Count == 1 && list[0] is BeamElement yt13eglalaLmuXREb6Na_)
		{
			DraftVector2 draftVector2 = SelectedBeamDimInfo.Ref2Start - SelectedBeamDimInfo.Ref2End;
			double length = draftVector2.Length;
			if (!(length < 0.001))
			{
				DraftVector2 draftVector22 = draftVector2 / length;
				DraftVector2 gn3RsClg81XuXEWYix6y_ = SelectedBeamDimInfo.Ref2End + draftVector22 * SelectedBeamRef2Distance - SelectedBeamDimInfo.Ref2Start;
				Session.jsllAo6DhwW(new EditElementCommand(ElementEditOperations.GxpldnHXvYQ(yt13eglalaLmuXREb6Na_, gn3RsClg81XuXEWYix6y_), "Định vị dầm theo mốc 2"));
				JmolfhMMIkd($"Đã định vị dầm cách {SelectedBeamDimInfo.Ref2Name} {SelectedBeamRef2Distance:N0} mm.");
			}
		}
	}

	private List<StructuralElement> SelectedElements()
	{
		return (from draftEntityId_0 in SelectionIds
			select (!Session.Document.boXlgCnG9Rl(draftEntityId_0, out var yt13eglalaLmuXREb6Na_)) ? null : yt13eglalaLmuXREb6Na_ into item
			where item != null
			select item).Cast<StructuralElement>().ToList();
	}

	private string EA2lf8tYyvu()
	{
		List<StructuralElement> list = SelectedElements();
		if (list.Count <= 0)
		{
			if (CanEditGrid)
			{
				return "Trục";
			}
			if (SelectionIds.Count == 1 && Session.Document.SiteBoundary?.Id == SelectionIds.First())
			{
				return "Ranh đất";
			}
			return "Chưa có đối tượng";
		}
		if (list.Select((StructuralElement item) => item.Category).Distinct().Count() == 1)
		{
			return list[0].Category.ToString();
		}
		return "Nhiều loại cấu kiện";
	}

	private void ruSlf5BfWB0(ColumnPlacementAnchor columnPlacementAnchor_0)
	{
		List<ColumnElement> list = SelectedElements().OfType<ColumnElement>().ToList();
		if (list.Count == 0)
		{
			return;
		}
		List<IDraftCommand> list2 = new List<IDraftCommand>();
		foreach (ColumnElement WOdJQKUtpjf in list)
		{
			DraftGrid draftGrid = (from g in Session.Document.Grids
				where g.Axis == GridAxis.X
				orderby Math.Abs(g.PositionMm - WOdJQKUtpjf.Location.X)
				select g).FirstOrDefault();
			DraftGrid draftGrid2 = (from g in Session.Document.Grids
				where g.Axis == GridAxis.Y
				orderby Math.Abs(g.PositionMm - WOdJQKUtpjf.Location.Y)
				select g).FirstOrDefault();
			DraftPoint draftPoint2;
			if (draftGrid != null && draftGrid2 != null && Math.Abs(draftGrid.PositionMm - WOdJQKUtpjf.Location.X) <= 3000.0 && Math.Abs(draftGrid2.PositionMm - WOdJQKUtpjf.Location.Y) <= 3000.0)
			{
				draftPoint2 = new DraftPoint(draftGrid.PositionMm, draftGrid2.PositionMm);
			}
			else if (draftGrid != null && Math.Abs(draftGrid.PositionMm - WOdJQKUtpjf.Location.X) <= 3000.0)
			{
				draftPoint2 = new DraftPoint(draftGrid.PositionMm, WOdJQKUtpjf.Location.Y);
			}
			else
			{
				draftPoint2 = ((draftGrid2 != null && Math.Abs(draftGrid2.PositionMm - WOdJQKUtpjf.Location.Y) <= 3000.0) ? new DraftPoint(WOdJQKUtpjf.Location.X, draftGrid2.PositionMm) : WOdJQKUtpjf.Location);
			}
			double num = 220.0;
			double num2 = 220.0;
			if (WOdJQKUtpjf.SectionProfileId.HasValue && Session.Document.CKklgLXWDhO(WOdJQKUtpjf.SectionProfileId.Value, out var pRHT0GlqVLOP9ZMEH8dQ_))
			{
				if (!(pRHT0GlqVLOP9ZMEH8dQ_.WidthMm <= 0.0))
				{
					num = pRHT0GlqVLOP9ZMEH8dQ_.WidthMm;
				}
				if (pRHT0GlqVLOP9ZMEH8dQ_.DepthMm > 0.0)
				{
					num2 = pRHT0GlqVLOP9ZMEH8dQ_.DepthMm;
				}
			}
			double num3 = num * 0.5;
			double num4 = num2 * 0.5;
			double num5;
			switch (columnPlacementAnchor_0)
			{
			case ColumnPlacementAnchor.TopRight:
			case ColumnPlacementAnchor.MiddleRight:
			case ColumnPlacementAnchor.BottomRight:
				num5 = 0.0 - num3;
				break;
			case ColumnPlacementAnchor.TopLeft:
			case ColumnPlacementAnchor.MiddleLeft:
			case ColumnPlacementAnchor.BottomLeft:
				num5 = num3;
				break;
			default:
				num5 = 0.0;
				break;
			}
			double num6 = num5;
			if ((uint)(columnPlacementAnchor_0 - 1) <= 2u)
			{
				num5 = 0.0 - num4;
			}
			else
			{
				num5 = (((uint)(columnPlacementAnchor_0 - 6) > 2u) ? 0.0 : num4);
			}
			double num7 = num5;
			if (i9Tl7xyOsAq)
			{
				num6 = 0.0 - num6;
			}
			if (bAyl7mrJaVm)
			{
				num7 = 0.0 - num7;
			}
			num6 += WJHl7lnbcn2;
			num7 += qtxl7MaCW21;
			double num8 = num6;
			double num9 = num7;
			double num10 = ((Math.Abs(cswl79wDvS1) <= 0.001) ? WOdJQKUtpjf.RotationDegrees : cswl79wDvS1);
			if (!(Math.Abs(num10) <= 0.001))
			{
				double num11 = num10 * Math.PI / 180.0;
				num8 = num6 * Math.Cos(num11) - num7 * Math.Sin(num11);
				num9 = num6 * Math.Sin(num11) + num7 * Math.Cos(num11);
			}
			ColumnElement yt13eglalaLmuXREb6Na_ = new ColumnElement(draftPoint_1: new DraftPoint(draftPoint2.X + num8, draftPoint2.Y + num9), draftEntityId_1: WOdJQKUtpjf.Id, cg7MEClqRoP1PRRXRqF0_1: WOdJQKUtpjf.LevelId, draftSectionId_0: WOdJQKUtpjf.SectionProfileId.Value, double_3: num10, elementAlignment_1: WOdJQKUtpjf.Alignment, double_4: WOdJQKUtpjf.BaseOffsetMm, nullable_1: WOdJQKUtpjf.TopLevelId, double_5: WOdJQKUtpjf.TopOffsetMm);
			list2.Add(new EditElementCommand(yt13eglalaLmuXREb6Na_, $"Căn chỉnh cột {WOdJQKUtpjf.Id}"));
		}
		if (list2.Count != 1)
		{
			if (list2.Count > 1)
			{
				Session.jsllAo6DhwW(new CompositeDraftCommand($"Căn chỉnh {list2.Count} cột", list2));
			}
		}
		else
		{
			Session.jsllAo6DhwW(list2[0]);
		}
		JmolfhMMIkd($"Đã căn chỉnh {list.Count} cột sang {columnPlacementAnchor_0}");
	}

	private void GVQlfunUMnR()
	{
		List<ColumnElement> list = SelectedElements().OfType<ColumnElement>().ToList();
		if (list.Count == 0)
		{
			return;
		}
		List<IDraftCommand> list2 = new List<IDraftCommand>();
		foreach (ColumnElement item in list)
		{
			ColumnElement yt13eglalaLmuXREb6Na_ = new ColumnElement(item.Id, item.LevelId, item.SectionProfileId.Value, new DraftPoint(item.Location.X + WJHl7lnbcn2, item.Location.Y + qtxl7MaCW21), cswl79wDvS1, item.Alignment, item.BaseOffsetMm, item.TopLevelId, item.TopOffsetMm);
			list2.Add(new EditElementCommand(yt13eglalaLmuXREb6Na_, $"Điều chỉnh thông số cột {item.Id}"));
		}
		if (list2.Count != 1)
		{
			if (list2.Count > 1)
			{
				Session.jsllAo6DhwW(new CompositeDraftCommand($"Điều chỉnh {list2.Count} cột", list2));
			}
		}
		else
		{
			Session.jsllAo6DhwW(list2[0]);
		}
		JmolfhMMIkd($"Đã cập nhật thông số {list.Count} cột.");
	}

	private void bpdlf1Z66S8()
	{
		List<ColumnElement> list = SelectedElements().OfType<ColumnElement>().ToList();
		if (list.Count == 0)
		{
			return;
		}
		List<IDraftCommand> list2 = new List<IDraftCommand>();
		foreach (ColumnElement UpIJQ43C1BY in list)
		{
			DraftGrid draftGrid = (from g in Session.Document.Grids
				where g.Axis == GridAxis.X
				orderby Math.Abs(g.PositionMm - UpIJQ43C1BY.Location.X)
				select g).FirstOrDefault();
			double double_ = UpIJQ43C1BY.Location.X;
			if (draftGrid != null)
			{
				double num = UpIJQ43C1BY.Location.X - draftGrid.PositionMm;
				double_ = draftGrid.PositionMm - num;
			}
			ColumnElement yt13eglalaLmuXREb6Na_ = new ColumnElement(UpIJQ43C1BY.Id, UpIJQ43C1BY.LevelId, UpIJQ43C1BY.SectionProfileId.Value, new DraftPoint(double_, UpIJQ43C1BY.Location.Y), UpIJQ43C1BY.RotationDegrees, UpIJQ43C1BY.Alignment, UpIJQ43C1BY.BaseOffsetMm, UpIJQ43C1BY.TopLevelId, UpIJQ43C1BY.TopOffsetMm);
			list2.Add(new EditElementCommand(yt13eglalaLmuXREb6Na_, $"Lật X cột {UpIJQ43C1BY.Id}"));
		}
		if (list2.Count != 1)
		{
			if (list2.Count > 1)
			{
				Session.jsllAo6DhwW(new CompositeDraftCommand($"Lật X {list2.Count} cột", list2));
			}
		}
		else
		{
			Session.jsllAo6DhwW(list2[0]);
		}
		JmolfhMMIkd($"Đã lật X {list.Count} cột.");
	}

	private void FG8lf7LPM3t()
	{
		List<ColumnElement> list = SelectedElements().OfType<ColumnElement>().ToList();
		if (list.Count == 0)
		{
			return;
		}
		List<IDraftCommand> list2 = new List<IDraftCommand>();
		foreach (ColumnElement Wj3JQkB4Re4 in list)
		{
			DraftGrid draftGrid = (from g in Session.Document.Grids
				where g.Axis == GridAxis.Y
				orderby Math.Abs(g.PositionMm - Wj3JQkB4Re4.Location.Y)
				select g).FirstOrDefault();
			double double_ = Wj3JQkB4Re4.Location.Y;
			if (draftGrid != null)
			{
				double num = Wj3JQkB4Re4.Location.Y - draftGrid.PositionMm;
				double_ = draftGrid.PositionMm - num;
			}
			ColumnElement yt13eglalaLmuXREb6Na_ = new ColumnElement(Wj3JQkB4Re4.Id, Wj3JQkB4Re4.LevelId, Wj3JQkB4Re4.SectionProfileId.Value, new DraftPoint(Wj3JQkB4Re4.Location.X, double_), Wj3JQkB4Re4.RotationDegrees, Wj3JQkB4Re4.Alignment, Wj3JQkB4Re4.BaseOffsetMm, Wj3JQkB4Re4.TopLevelId, Wj3JQkB4Re4.TopOffsetMm);
			list2.Add(new EditElementCommand(yt13eglalaLmuXREb6Na_, $"Lật Y cột {Wj3JQkB4Re4.Id}"));
		}
		if (list2.Count != 1)
		{
			if (list2.Count > 1)
			{
				Session.jsllAo6DhwW(new CompositeDraftCommand($"Lật Y {list2.Count} cột", list2));
			}
		}
		else
		{
			Session.jsllAo6DhwW(list2[0]);
		}
		JmolfhMMIkd($"Đã lật Y {list.Count} cột.");
	}

	private DraftVector2 E3IlfOIwAmD(StructuralElement structuralElement_0, ElementAlignment elementAlignment_1)
	{
		if (structuralElement_0 is ColumnElement columnElement)
		{
			return Yy9lfq713CU(columnElement.Location, structuralElement_0, elementAlignment_1);
		}
		if (!(structuralElement_0 is FoundationElement qUqIEFlaWSHBMmuC8lt3))
		{
			DraftPoint draftPoint2;
			bool dCPJQYmEYdD;
			if (structuralElement_0 is BeamElement beamElement)
			{
				draftPoint2 = new DraftPoint((beamElement.CenterLine.Start.X + beamElement.CenterLine.End.X) * 0.5, (beamElement.CenterLine.Start.Y + beamElement.CenterLine.End.Y) * 0.5);
				dCPJQYmEYdD = Math.Abs(beamElement.CenterLine.End.Y - beamElement.CenterLine.Start.Y) >= Math.Abs(beamElement.CenterLine.End.X - beamElement.CenterLine.Start.X);
			}
			else
			{
				if (!(structuralElement_0 is WallElement wallElement))
				{
					return new DraftVector2(0.0, 0.0);
				}
				draftPoint2 = new DraftPoint((wallElement.CenterLine.Start.X + wallElement.CenterLine.End.X) * 0.5, (wallElement.CenterLine.Start.Y + wallElement.CenterLine.End.Y) * 0.5);
				dCPJQYmEYdD = Math.Abs(wallElement.CenterLine.End.Y - wallElement.CenterLine.Start.Y) >= Math.Abs(wallElement.CenterLine.End.X - wallElement.CenterLine.Start.X);
			}
			IReadOnlyList<DraftGrid> readOnlyList = Session.Document.Grids.Where((DraftGrid grid) => grid.Axis == ((!dCPJQYmEYdD) ? GridAxis.Y : GridAxis.X)).ToList();
			if (readOnlyList.Count != 0)
			{
				double t3LJQdIiQ2H = (dCPJQYmEYdD ? draftPoint2.X : draftPoint2.Y);
				DraftGrid draftGrid = readOnlyList.OrderBy((DraftGrid grid) => Math.Abs(grid.PositionMm - t3LJQdIiQ2H)).First();
				double num = Mh0lfgIrx6Z(structuralElement_0);
				double num2 = draftGrid.PositionMm + ((elementAlignment_1 == ElementAlignment.LeftFace) ? num : ((elementAlignment_1 != ElementAlignment.RightFace) ? 0.0 : (0.0 - num)));
				if (dCPJQYmEYdD)
				{
					return new DraftVector2(num2 - t3LJQdIiQ2H, 0.0);
				}
				return new DraftVector2(0.0, num2 - t3LJQdIiQ2H);
			}
			return new DraftVector2(0.0, 0.0);
		}
		return Yy9lfq713CU(qUqIEFlaWSHBMmuC8lt3.Location, structuralElement_0, elementAlignment_1);
	}

	private DraftVector2 Yy9lfq713CU(DraftPoint draftPoint_0, StructuralElement structuralElement_0, ElementAlignment elementAlignment_1)
	{
		DraftGrid draftGrid = (from grid in Session.Document.Grids
			where grid.Axis == GridAxis.X
			orderby Math.Abs(grid.PositionMm - draftPoint_0.X)
			select grid).FirstOrDefault();
		DraftGrid draftGrid2 = (from grid in Session.Document.Grids
			where grid.Axis == GridAxis.Y
			orderby Math.Abs(grid.PositionMm - draftPoint_0.Y)
			select grid).FirstOrDefault();
		double num = Mh0lfgIrx6Z(structuralElement_0);
		double num2;
		if (elementAlignment_1 == ElementAlignment.LeftFace)
		{
			num2 = num;
		}
		else
		{
			num2 = ((elementAlignment_1 == ElementAlignment.RightFace) ? (0.0 - num) : 0.0);
		}
		double double_ = ((draftGrid == null) ? 0.0 : (draftGrid.PositionMm + num2 - draftPoint_0.X));
		double double_2 = ((draftGrid2 != null) ? (draftGrid2.PositionMm + num2 - draftPoint_0.Y) : 0.0);
		return new DraftVector2(double_, double_2);
	}

	private double Mh0lfgIrx6Z(StructuralElement structuralElement_0)
	{
		if (structuralElement_0.SectionProfileId.HasValue && Session.Document.CKklgLXWDhO(structuralElement_0.SectionProfileId.Value, out var pRHT0GlqVLOP9ZMEH8dQ_))
		{
			return pRHT0GlqVLOP9ZMEH8dQ_.WidthMm * 0.5;
		}
		return 0.0;
	}

	private static ElementAlignment SDMlfanHoOR(object object_1)
	{
		if (!(object_1 is ColumnElement { Alignment: var alignment }))
		{
			if (object_1 is FoundationElement { Alignment: var alignment2 })
			{
				return alignment2;
			}
			if (object_1 is BeamElement { Alignment: var alignment3 })
			{
				return alignment3;
			}
			if (!(object_1 is WallElement { Alignment: var alignment4 }))
			{
				return ElementAlignment.Center;
			}
			return alignment4;
		}
		return alignment;
	}

	private static double CQAlfKDBQ6X(object object_1)
	{
		if (!(object_1 is ColumnElement { RotationDegrees: var rotationDegrees }))
		{
			if (!(object_1 is FoundationElement { RotationDegrees: var rotationDegrees2 }))
			{
				return 0.0;
			}
			return rotationDegrees2;
		}
		return rotationDegrees;
	}

	private static double TGNlfEu1KEL(object object_1)
	{
		if (!(object_1 is WallElement wallElement))
		{
			return 3600.0;
		}
		return wallElement.UnconnectedHeightMm;
	}

	private static bool Contains(DraftBounds outer, DraftBounds inner)
	{
		if (inner.MinX < outer.MinX || !(inner.MaxX <= outer.MaxX) || !(inner.MinY >= outer.MinY))
		{
			return false;
		}
		return inner.MaxY <= outer.MaxY;
	}

	private void NL0lf4hvXlG([CallerMemberName] string? propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	private static string wZQlfoDJK7v(CanvasPrimitiveKind canvasPrimitiveKind_0)
	{
		return canvasPrimitiveKind_0 switch
		{
			CanvasPrimitiveKind.Foundation => "móng", 
			CanvasPrimitiveKind.Grid => "trục", 
			CanvasPrimitiveKind.SiteBoundary => "ranh đất", 
			CanvasPrimitiveKind.Column => "cột", 
			CanvasPrimitiveKind.Beam => "dầm", 
			CanvasPrimitiveKind.Wall => "vách", 
			CanvasPrimitiveKind.Slab => "sàn", 
			CanvasPrimitiveKind.Opening => "lỗ mở", 
			_ => "đối tượng", 
		};
	}

	private static CanvasToolKind IKWlfk3jgDr(string string_18)
	{
		switch (string_18?.Trim().ToLowerInvariant())
		{
		case "trim/extend":
		case "trim":
		case "trimextend":
			return CanvasToolKind.TrimExtend;
		default:
			return CanvasToolKind.Select;
		case "extend":
		case "kéo dài":
		case "ex":
			return CanvasToolKind.Extend;
		case "căn chỉnh":
		case "align":
			return CanvasToolKind.Align;
		case "boundary":
		case "ranh đất":
			return CanvasToolKind.Boundary;
		case "slab":
		case "sàn":
			return CanvasToolKind.Slab;
		case "vách":
		case "wall":
			return CanvasToolKind.Wall;
		case "column":
		case "cột":
			return CanvasToolKind.Column;
		case "beam":
		case "dầm":
			return CanvasToolKind.Beam;
		case "lỗ mở":
		case "opening":
			return CanvasToolKind.Opening;
		case "móng":
		case "foundation":
			return CanvasToolKind.Foundation;
		case "di chuyển":
		case "move":
			return CanvasToolKind.Move;
		case "sao chép":
		case "copy":
			return CanvasToolKind.Copy;
		case "offset":
			return CanvasToolKind.Offset;
		case "measure":
		case "dim":
		case "di":
		case "đo":
			return CanvasToolKind.Measure;
		case "grid":
		case "trục":
			return CanvasToolKind.Grid;
		}
	}

	private static DraftDocument RpRlfAMteTW()
	{
		DraftDocument draftDocument2 = new DraftDocument(DraftProjectId.hL3lqmdKZnj(), "Nhà phố - Phương án kết cấu");
		DraftLevelId cg7MEClqRoP1PRRXRqF0_ = DraftLevelId.tkClqDctpf7();
		DraftLevelId cg7MEClqRoP1PRRXRqF0_2 = DraftLevelId.tkClqDctpf7();
		DraftLevelId cg7MEClqRoP1PRRXRqF0_3 = DraftLevelId.tkClqDctpf7();
		draftDocument2.Deelqp7y8N8(new DraftLevel(cg7MEClqRoP1PRRXRqF0_, "Tầng trệt", 0.0));
		draftDocument2.Deelqp7y8N8(new DraftLevel(cg7MEClqRoP1PRRXRqF0_2, "Lầu 1", 3600.0));
		draftDocument2.Deelqp7y8N8(new DraftLevel(cg7MEClqRoP1PRRXRqF0_3, "Sân thượng / Mái", 7200.0));
		SectionProfile pRHT0GlqVLOP9ZMEH8dQ_ = new SectionProfile(DraftSectionId.vGflqhjadgl(), "C200x200", SectionShape.Rectangular, SectionProfileUsage.Column | SectionProfileUsage.Foundation, 200.0, 200.0);
		SectionProfile sectionProfile_2 = new SectionProfile(DraftSectionId.vGflqhjadgl(), "D200x400", SectionShape.Rectangular, SectionProfileUsage.Beam, 200.0, 400.0);
		SectionProfile sectionProfile_3 = new SectionProfile(DraftSectionId.vGflqhjadgl(), "S 100", SectionShape.Layered, SectionProfileUsage.Slab, 0.0, 0.0, 100.0, null, "S 100");
		SectionProfile sectionProfile_4 = new SectionProfile(DraftSectionId.vGflqhjadgl(), "V150", SectionShape.Rectangular, SectionProfileUsage.Wall, 150.0, 3600.0);
		draftDocument2.RROlqzT9USG(pRHT0GlqVLOP9ZMEH8dQ_);
		draftDocument2.RROlqzT9USG(sectionProfile_2);
		draftDocument2.RROlqzT9USG(sectionProfile_3);
		draftDocument2.RROlqzT9USG(sectionProfile_4);
		double[] array = new double[3] { 0.0, 4000.0, 8000.0 };
		double[] array2 = new double[4] { 0.0, 4500.0, 9000.0, 13500.0 };
		for (int i = 0; i < array.Length; i++)
		{
			draftDocument2.uBqlqtuHwcc(new DraftGrid(DraftEntityId.tUjlq3yy5Z6(), (i + 1).ToString(), GridAxis.X, array[i]));
		}
		for (int j = 0; j < array2.Length; j++)
		{
			draftDocument2.uBqlqtuHwcc(new DraftGrid(DraftEntityId.tUjlq3yy5Z6(), ((char)(65 + j)).ToString(), GridAxis.Y, array2[j]));
		}
		return draftDocument2;
	}

	[CompilerGenerated]
	private bool WFUlfFpU7BI(TownhouseFastModelCadLayerItem townhouseFastModelCadLayerItem_1)
	{
		return string.Equals(townhouseFastModelCadLayerItem_1.Name, nSAl81MbVix.LayerName, StringComparison.OrdinalIgnoreCase);
	}

	[CompilerGenerated]
	private bool lWulfYNuyRD(TownhouseFastModelCadLayerItem townhouseFastModelCadLayerItem_1)
	{
		return townhouseFastModelCadLayerItem_1.Name.IndexOf(CadUnderlayOptions.LayerFilterText, StringComparison.OrdinalIgnoreCase) >= 0;
	}

	[CompilerGenerated]
	private void cFxlfdMyyqL(object? sender, PropertyChangedEventArgs e)
	{
		JmolfhMMIkd("Cập nhật hiển thị nền CAD.");
	}

	[CompilerGenerated]
	private void ce6lfpfuMCB(object object_1)
	{
		Undo();
	}

	[CompilerGenerated]
	private bool O6YlftZVWSS(object object_1)
	{
		return Session.History.CanUndo;
	}

	[CompilerGenerated]
	private void FA5lfz2odLo(object object_1)
	{
		Redo();
	}

	[CompilerGenerated]
	private bool JholIVFUE4V(object object_1)
	{
		return Session.History.CanRedo;
	}

	[CompilerGenerated]
	private void HSRlInlosXT(object object_1)
	{
		iu9l0CMBwtK();
	}

	[CompilerGenerated]
	private void E18lIsrdYoq(object object_1)
	{
		iu9l0CMBwtK(bool_21: true);
	}

	[CompilerGenerated]
	private void XmQlIH3a8VU(object object_1)
	{
		KAnl0i1WIFE();
	}

	[CompilerGenerated]
	private void qoalIUTYTjc(object object_1)
	{
		piIl0ewYF3C();
	}

	[CompilerGenerated]
	private void PCGlIL9veEr(object object_1)
	{
		ActiveTool = (object_1 as string) ?? "Chọn";
	}

	[CompilerGenerated]
	private void qKWlIChPa4o(object object_1)
	{
		FnZl2emQYm9();
	}

	[CompilerGenerated]
	private bool MjslIia9ITa(object object_1)
	{
		return Session.Selection.SelectedIds.Count > 0;
	}

	[CompilerGenerated]
	private void Y9HlIeXRmvT(object object_1)
	{
		yZgl2lILiQD();
	}

	[CompilerGenerated]
	private bool WhvlIlnAgHL(object object_1)
	{
		return Session.Selection.SelectedIds.Count > 0;
	}

	[CompilerGenerated]
	private void CoSlIMfhMDh(object object_1)
	{
		Sljl2Mfy8iM();
	}

	[CompilerGenerated]
	private bool wOOlI9Mgmso(object object_1)
	{
		return HasSelectedStructuralElements;
	}

	[CompilerGenerated]
	private void PW2lIxM9y6y(object object_1)
	{
		LqSl29Lug4U();
	}

	[CompilerGenerated]
	private bool WlUlImENCSS(object object_1)
	{
		return HasSelectedStructuralElements;
	}

	[CompilerGenerated]
	private void cgjlIjtTs6s(object object_1)
	{
		k4Rl2xZboUS();
	}

	[CompilerGenerated]
	private bool cKAlINfJG6O(object object_1)
	{
		return XlglWdnHb73.Count > 0;
	}

	[CompilerGenerated]
	private void BqrlIcUQIva(object object_1)
	{
		J6Nl2mZpqNt();
	}

	[CompilerGenerated]
	private bool k1tlITRxDW4(object object_1)
	{
		return HasSelectedStructuralElements;
	}

	[CompilerGenerated]
	private void YI2lI3APEy2(object object_1)
	{
		R27l2PGQibk();
	}

	[CompilerGenerated]
	private bool epKlIZwFbMr(object object_1)
	{
		return CanEditStructural;
	}

	[CompilerGenerated]
	private void cPLlIPxIscx(object object_1)
	{
		tbxl2RmaIr8();
	}

	[CompilerGenerated]
	private bool B8OlIRGFjWW(object object_1)
	{
		if (CanEditGrid)
		{
			return !string.IsNullOrWhiteSpace(GridName);
		}
		return false;
	}

	[CompilerGenerated]
	private bool BKclIJHiJ5H(object object_1)
	{
		return CanAlignToGrid;
	}

	[CompilerGenerated]
	private void vnglIDNleFe(object object_1)
	{
		eK6l0v0LK10();
	}

	[CompilerGenerated]
	private void DjvlIbUit1O(object object_1)
	{
		OJ2l0BVdtNb();
	}

	[CompilerGenerated]
	private bool V4MlIvxThc9(object object_1)
	{
		return !string.IsNullOrWhiteSpace(LevelName);
	}

	[CompilerGenerated]
	private void YF5lIBIxVm9(object object_1)
	{
		NNbl0G8HyLF();
	}

	[CompilerGenerated]
	private bool fPolIGoRMPr(object object_1)
	{
		return CanDeleteLevel;
	}

	[CompilerGenerated]
	private void IkwlIhVvehK(object object_1)
	{
		DNCl0haayd3(1);
	}

	[CompilerGenerated]
	private bool zDPlIwiJB6o(object object_1)
	{
		return HasLevelAbove;
	}

	[CompilerGenerated]
	private void RNUlIQxjAIJ(object object_1)
	{
		DNCl0haayd3(-1);
	}

	[CompilerGenerated]
	private bool hBilI6P2Qe2(object object_1)
	{
		return HasLevelBelow;
	}

	[CompilerGenerated]
	private void xeYlIrrdu10(object object_1)
	{
		P4Hl0wEuncj();
	}

	[CompilerGenerated]
	private bool jLdlIXhMH6k(object object_1)
	{
		return HasLevelAbove;
	}

	[CompilerGenerated]
	private void zPPlI04SS4B(object object_1)
	{
		FH7l0Q66Icr();
	}

	[CompilerGenerated]
	private bool juIlI25vuZG(object object_1)
	{
		return Levels.Count > 1;
	}

	[CompilerGenerated]
	private void nxplIfBnh5R(object object_1)
	{
		IJJl06NvnfX();
	}

	[CompilerGenerated]
	private bool npelIIwh91C(object object_1)
	{
		return CanCreateTypicalGroup;
	}

	[CompilerGenerated]
	private void TGllIy9Hs0I(object object_1)
	{
		U5dl0rq6Tay();
	}

	[CompilerGenerated]
	private bool ymPlISfMHY2(object object_1)
	{
		return CurrentTypicalGroup != null;
	}

	[CompilerGenerated]
	private void FRGlIW26GBC(object object_1)
	{
		KK1l0X808xB();
	}

	[CompilerGenerated]
	private bool BtflI8fj7EN(object object_1)
	{
		return CanDetachTypicalLevel;
	}

	[CompilerGenerated]
	private void psblI5MQ1Jl(object object_1)
	{
		x9gl00Aixr7(Vsol02cguMO);
	}

	[CompilerGenerated]
	private void rQslIu7UJ4X(object object_1)
	{
		x9gl00Aixr7(M6Jl0frKdqa);
	}

	[CompilerGenerated]
	private void STalI1AlNRI(object object_1)
	{
		TsUl0IcjB6i();
	}

	[CompilerGenerated]
	private void xNRlI7YMB7c(object object_1)
	{
		x9gl00Aixr7(O1Kl0SnF2pd);
	}

	[CompilerGenerated]
	private bool Qr0lIOHINje(object object_1)
	{
		return SlabProposalCount > 0;
	}

	[CompilerGenerated]
	private void mr5lIqjXu3S(object object_1)
	{
		x9gl00Aixr7(PeBl0WtwGKp);
	}

	[CompilerGenerated]
	private void JlPlIgee3ud(object object_1)
	{
		x9gl00Aixr7(eMGl08Zei1f);
	}

	[CompilerGenerated]
	private bool dUClIaBPLZ6(object object_1)
	{
		if (!HasSelectedStructuralElements)
		{
			return false;
		}
		return Session.Document.SiteBoundary != null;
	}

	[CompilerGenerated]
	private void YU5lIKyHdxl(object object_1)
	{
		VU8l07AN7mH(TownhouseRevitRequestKind.Preflight);
	}

	[CompilerGenerated]
	private void ydAlIEwOITP(object object_1)
	{
		VU8l07AN7mH(TownhouseRevitRequestKind.Commit);
	}

	[CompilerGenerated]
	private bool CvllI4AwxQp(object object_1)
	{
		if (!CanCommit)
		{
			return false;
		}
		return YNGlWEkHQAB != null;
	}

	[CompilerGenerated]
	private void GeJlIoopXD9(object object_1)
	{
		VU8l07AN7mH(TownhouseRevitRequestKind.ImportLinks);
	}

	[CompilerGenerated]
	private bool ca8lIkMZ8xg(object object_1)
	{
		return YNGlWEkHQAB != null;
	}

	[CompilerGenerated]
	private void M32lIA1oKGw(object object_1)
	{
		VU8l07AN7mH(TownhouseRevitRequestKind.RefreshLinks);
	}

	[CompilerGenerated]
	private bool WRFlIFbpJOq(object object_1)
	{
		return YNGlWEkHQAB != null;
	}

	[CompilerGenerated]
	private void BPvlIYXIBQB(object object_1)
	{
		VU8l07AN7mH(TownhouseRevitRequestKind.ExtractLinkData);
	}

	[CompilerGenerated]
	private bool WDblIddtfvp(object object_1)
	{
		if (HasSelectedLink)
		{
			return YNGlWEkHQAB != null;
		}
		return false;
	}

	[CompilerGenerated]
	private void in2lIpLrkTd(object object_1)
	{
		VU8l07AN7mH(TownhouseRevitRequestKind.ExtractGridsOnly);
	}

	[CompilerGenerated]
	private bool Sv0lItyx0Iu(object object_1)
	{
		if (!HasSelectedLink)
		{
			return false;
		}
		return YNGlWEkHQAB != null;
	}

	[CompilerGenerated]
	private void QvblIz5nuSC(object object_1)
	{
		VU8l07AN7mH(TownhouseRevitRequestKind.ExtractLevelsOnly);
	}

	[CompilerGenerated]
	private bool HTxlyVwojJ8(object object_1)
	{
		if (!HasSelectedLink)
		{
			return false;
		}
		return YNGlWEkHQAB != null;
	}

	[CompilerGenerated]
	private void ciglynibHXt(object object_1)
	{
		PCfl2rEyn5w();
	}

	[CompilerGenerated]
	private bool YSylysrbS8t(object object_1)
	{
		return HasLinkData;
	}

	[CompilerGenerated]
	private void Xe0lyHOgFny(object object_1)
	{
		UnderlayOptions.ShowUnderlay = !UnderlayOptions.ShowUnderlay;
	}

	[CompilerGenerated]
	private void UUmlyUYMDvq(object object_1)
	{
		VU8l07AN7mH(TownhouseRevitRequestKind.ExtractUnderlayOnly);
	}

	[CompilerGenerated]
	private bool rTMlyL2R8u3(object object_1)
	{
		if (!HasSelectedLink)
		{
			return false;
		}
		return YNGlWEkHQAB != null;
	}

	[CompilerGenerated]
	private void oollyC8eMuJ(object object_1)
	{
		DHYl2XFmS5r();
	}

	[CompilerGenerated]
	private bool voplyiYn3HY(object object_1)
	{
		return HasLinkData;
	}

	[CompilerGenerated]
	private void IXQlyeTfOCi(object object_1)
	{
		zQal2I15eaJ();
	}

	[CompilerGenerated]
	private bool I0QlylZ5VaC(object object_1)
	{
		return HasLinkData;
	}

	[CompilerGenerated]
	private void y3BlyMSOjBU(object object_1)
	{
		lhrl204ELFL();
	}

	[CompilerGenerated]
	private bool lJfly9NXMPe(object object_1)
	{
		return HasLinkData;
	}

	[CompilerGenerated]
	private void V8vlyxBu3s3(object object_1)
	{
		DArl0yfmj0s();
	}

	[CompilerGenerated]
	private void phTlymcQmHr(object object_1)
	{
		NRCl227qG9q();
	}

	[CompilerGenerated]
	private bool E7PlyjFBxwb(object object_1)
	{
		return HasLinkData;
	}

	[CompilerGenerated]
	private void zcdlyNtKrSs(object object_1)
	{
		Ohtl2fCASGA();
	}

	[CompilerGenerated]
	private bool N5ulyc83PtT(object object_1)
	{
		return HasLinkData;
	}

	[CompilerGenerated]
	private void FuXlyTpCDU2(object object_1)
	{
		FAul2wJY25G("Column", bool_21: true);
	}

	[CompilerGenerated]
	private void Nn0ly31VGuV(object object_1)
	{
		FAul2wJY25G("Column", bool_21: false);
	}

	[CompilerGenerated]
	private void d8DlyZ2dAHE(object object_1)
	{
		FAul2wJY25G("Framing", bool_21: true);
	}

	[CompilerGenerated]
	private void J3BlyPgxhnR(object object_1)
	{
		FAul2wJY25G("Framing", bool_21: false);
	}

	[CompilerGenerated]
	private void RPklyRG3TPm(object object_1)
	{
		FAul2wJY25G("Floor", bool_21: true);
	}

	[CompilerGenerated]
	private void af7lyJywyEC(object object_1)
	{
		FAul2wJY25G("Floor", bool_21: false);
	}

	[CompilerGenerated]
	private void N2RlyDJ0P7n(object object_1)
	{
		IsPreflightDrawerOpen = !IsPreflightDrawerOpen;
	}

	[CompilerGenerated]
	private void wAWlybCTcAb(object object_1)
	{
		VnDl0uKxGMg(object_1 as CommitPreviewItem);
	}

	[CompilerGenerated]
	private void l2TlyvlGfwp(object object_1)
	{
		CMQl01Z9rNM();
	}

	[CompilerGenerated]
	private void e2GlyBGj9jU(object object_1)
	{
		Visibility.LabelFontSize++;
		JmolfhMMIkd("Đã tăng cỡ chữ nhãn.");
	}

	[CompilerGenerated]
	private void OihlyGbiVAq(object object_1)
	{
		Visibility.LabelFontSize--;
		JmolfhMMIkd("Đã giảm cỡ chữ nhãn.");
	}

	[CompilerGenerated]
	private void rF8lyhwK9QG(object object_1)
	{
		VU8l07AN7mH(TownhouseRevitRequestKind.RefreshCadLinks);
	}

	[CompilerGenerated]
	private bool nZmlywJHZMs(object object_1)
	{
		return YNGlWEkHQAB != null;
	}

	[CompilerGenerated]
	private void NZAlyQwjrNs(object object_1)
	{
		fF7l2Bk5hIC();
	}

	[CompilerGenerated]
	private bool rU0ly6AaUOT(object object_1)
	{
		if (HasSelectedRevitCadLink)
		{
			return YNGlWEkHQAB != null;
		}
		return false;
	}

	[CompilerGenerated]
	private void hiDlyrIx7c4(object object_1)
	{
		cu2lfHiSOrh();
	}

	[CompilerGenerated]
	private bool HTdlyXkEwm9(object object_1)
	{
		return HasCadUnderlay;
	}

	[CompilerGenerated]
	private void Y3ely0OxNlA(object object_1)
	{
		R68lfUu1Ghj();
	}

	[CompilerGenerated]
	private bool sAmly2H599l(object object_1)
	{
		return HasCadUnderlay;
	}

	[CompilerGenerated]
	private void fVilyfk33Ym(object object_1)
	{
		zHDlfLimmgU();
	}

	[CompilerGenerated]
	private bool yorlyIUJTQZ(object object_1)
	{
		return HasCadUnderlay;
	}

	[CompilerGenerated]
	private void PLRlyy4Iv8Y(object object_1)
	{
		qDJlfCfbbaG();
	}

	[CompilerGenerated]
	private bool EcJlyS3D73K(object object_1)
	{
		return HasCadUnderlay;
	}

	[CompilerGenerated]
	private void jQSlyWyGeR0(object object_1)
	{
		CfOlfiISJL4();
	}

	[CompilerGenerated]
	private bool lI4ly8aMOEN(object object_1)
	{
		return HasCadUnderlay;
	}

	[CompilerGenerated]
	private void T49ly53AlnR(object object_1)
	{
		f4FlfeB80lW(1.0);
	}

	[CompilerGenerated]
	private bool jYglyuWEgrw(object object_1)
	{
		return HasCadUnderlay;
	}

	[CompilerGenerated]
	private void pL8ly1wlwg5(object object_1)
	{
		f4FlfeB80lW(1000.0);
	}

	[CompilerGenerated]
	private bool qK4ly743H9s(object object_1)
	{
		return HasCadUnderlay;
	}

	[CompilerGenerated]
	private void FqMlyO6hWt2(object object_1)
	{
		f4FlfeB80lW(10.0);
	}

	[CompilerGenerated]
	private bool suZlyqKCK29(object object_1)
	{
		return HasCadUnderlay;
	}

	[CompilerGenerated]
	private void G73lygMCB6h(object object_1)
	{
		NDOlfl79Hlr();
	}

	[CompilerGenerated]
	private bool AXmlyad2OQp(object object_1)
	{
		return HasCadUnderlay;
	}

	[CompilerGenerated]
	private void MMtlyKJJWXS(object object_1)
	{
		F8ZlfMDEm4c();
	}

	[CompilerGenerated]
	private bool gF4lyEGbyxk(object object_1)
	{
		return HasCadUnderlay;
	}

	[CompilerGenerated]
	private void W0cly4QFnAf(object object_1)
	{
		zZulf9D2P30();
	}

	[CompilerGenerated]
	private bool Wq2lyoNfEui(object object_1)
	{
		return HasCadUnderlay;
	}

	[CompilerGenerated]
	private void IwHlykwUiil(object object_1)
	{
		JmHlfxwkTAo();
	}

	[CompilerGenerated]
	private bool aovlyAZAGjf(object object_1)
	{
		return HasCadUnderlay;
	}

	[CompilerGenerated]
	private void uqLlyFXEJhm(object object_1)
	{
		ui1lfmYUBN1();
	}

	[CompilerGenerated]
	private bool YVflyYXxEpF(object object_1)
	{
		return HasCadUnderlay;
	}

	[CompilerGenerated]
	private void h5Jlydl0CPM(object object_1)
	{
		XJslfNxGHLg((object_1 as string) ?? SelectedCadLayer?.Name);
	}

	[CompilerGenerated]
	private bool mLalypRUW1c(object object_1)
	{
		return HasCadUnderlay;
	}

	[CompilerGenerated]
	private void UdTlytTmMG1(object object_1)
	{
		LV9lfcLX8fs((object_1 as string) ?? SelectedCadLayer?.Name);
	}

	[CompilerGenerated]
	private bool NNdlyzbtYUh(object object_1)
	{
		return HasCadUnderlay;
	}

	[CompilerGenerated]
	private void YTqlSVxEeck(object object_1)
	{
		RgQlfTLRNr8((object_1 as string) ?? SelectedCadLayer?.Name);
	}

	[CompilerGenerated]
	private bool ytWlSnJ7YHl(object object_1)
	{
		return HasCadUnderlay;
	}

	[CompilerGenerated]
	private void IsMlSsHFUii(object object_1)
	{
		HbRlf39IPR7();
	}

	[CompilerGenerated]
	private void NJslSHGTdfB(object object_1)
	{
		w0Al0YHh79D();
	}

	[CompilerGenerated]
	private void iEclSULLV18(object object_1)
	{
		YyglfZW8SDc((object_1 as string) ?? SelectedCadLayer?.Name);
	}

	[CompilerGenerated]
	private bool atalSLRR6XD(object object_1)
	{
		return HasCadUnderlay;
	}

	[CompilerGenerated]
	private void QgalSCkF5Fk(object object_1)
	{
		GARlfPDB9dw();
	}

	[CompilerGenerated]
	private bool XPklSiYS2PF(object object_1)
	{
		return HasSelectedCadEntity;
	}

	[CompilerGenerated]
	private void BIrlSenBnxX(object object_1)
	{
		NO1lfjrksXS(object_1 as TownhouseFastModelCadLayerItem);
	}

	[CompilerGenerated]
	private void egXlSlYq48T(object object_1)
	{
		ViewMode = CanvasViewMode.CadMaster;
	}

	[CompilerGenerated]
	private bool oPGlSM8iQEe(object object_1)
	{
		return HasCadUnderlay;
	}

	[CompilerGenerated]
	private void kRRlS9XmwIg(object object_1)
	{
		ViewMode = CanvasViewMode.Plan2D;
	}

	[CompilerGenerated]
	private void OQflSx1mUMl(object object_1)
	{
		x14lfRLEQsk();
	}

	[CompilerGenerated]
	private bool rHElSmQT7ri(object object_1)
	{
		return HasCadUnderlay;
	}

	[CompilerGenerated]
	private void uWalSjN294B(object object_1)
	{
		nLylfJ8SDuy();
	}

	[CompilerGenerated]
	private void MeJlSNJD5JN(object object_1)
	{
		FUrlfDugJ6n();
	}

	[CompilerGenerated]
	private void edtlScgKMOZ(object object_1)
	{
		syylfbohxuU();
	}

	[CompilerGenerated]
	private bool gBmlSToE4TM(object object_1)
	{
		return HasSelection;
	}

	[CompilerGenerated]
	private void MNqlS33Kygo(object object_1)
	{
		syylfbohxuU();
	}

	[CompilerGenerated]
	private bool Ix0lSZIODQ2(object object_1)
	{
		return HasSelection;
	}

	[CompilerGenerated]
	private void eFllSPu9DIR(object object_1)
	{
		CadUnderlayOptions.LayerFilterText = string.Empty;
	}

	[CompilerGenerated]
	private void b4WlSRiiYn9(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "LayerFilterText")
		{
			NL0lf4hvXlG("FilteredCadLayers");
			NL0lf4hvXlG("HasCadLayerSearchText");
		}
		JmolfhMMIkd("Đã cập nhật hiển thị nền CAD.");
	}

	[CompilerGenerated]
	private void OL6lSJH0W0Y(object? sender, PropertyChangedEventArgs e)
	{
		JmolfhMMIkd("Đã cập nhật hiển thị lớp lót kiến trúc.");
	}

	[CompilerGenerated]
	private void NrslSD0AnvX(object object_1)
	{
		FLOl0Oc8h6j();
	}

	[CompilerGenerated]
	private bool o1QlSbqdBlW(object object_1)
	{
		return ImportProposalCount > 0;
	}

	[CompilerGenerated]
	private void s9klSvbIlZO(object object_1)
	{
		Dt8l0qe6tZK();
	}

	[CompilerGenerated]
	private bool u2JlSBTp3Ht(object object_1)
	{
		return ImportProposalCount > 0;
	}

	[CompilerGenerated]
	private void rOslSGJYuj0(object object_1)
	{
		vIYl0giLYjH();
	}

	[CompilerGenerated]
	private void a1blSh3S1fJ(object object_1)
	{
		dn8l0aI1XpS();
	}

	[CompilerGenerated]
	private void nC7lSwIhYSD(object object_1)
	{
		Gkil0KoFs9e(object_1 as string);
	}

	[CompilerGenerated]
	private void QtYlSQpTDnu(object object_1)
	{
		wwgl0ExkDX0(object_1 as string);
	}

	[CompilerGenerated]
	private void XcvlS6FZnaR(object object_1)
	{
		G3Ll0kk9CWu();
	}

	[CompilerGenerated]
	private void QuwlSrWvif7(object object_1)
	{
		gmfl0AcKVpJ();
	}

	[CompilerGenerated]
	private void n6qlSXubSkC(object object_1)
	{
		vZyl0FEP2F5(object_1 as GridRowItem);
	}

	[CompilerGenerated]
	private void IQZlS0rLWdk(object object_1)
	{
		bMwl2sHfuj0();
	}

	[CompilerGenerated]
	private void T7qlS2F1dij(object object_1)
	{
		vpQl2HgIoA8();
	}

	[CompilerGenerated]
	private void FqplSfo1KGX(object object_1)
	{
		bMwl2sHfuj0();
	}

	[CompilerGenerated]
	private void P1DlSItHIv5(object object_1)
	{
		vpQl2HgIoA8();
	}

	[CompilerGenerated]
	private void MtmlSyLiIKi(object object_1)
	{
		EIol2UxI5cU(object_1 as TownhouseFastModelLevelRowItem);
	}

	[CompilerGenerated]
	private void VIblSSRy0Li(object object_1)
	{
		IsLevelManagerDrawerOpen = !IsLevelManagerDrawerOpen;
	}

	[CompilerGenerated]
	private void S4BlSW7dZ8h(object object_1)
	{
		yxOl2LSoLMZ(object_1 as TownhouseFastModelLevelRowItem);
	}

	[CompilerGenerated]
	private void AuYlS8DDPCr(object object_1)
	{
		PKUl2CHmMxN(object_1 as TownhouseFastModelLevelRowItem);
	}

	[CompilerGenerated]
	private void VTFlS5XbtRm(object object_1)
	{
		lhol2iO7T8u();
	}

	[CompilerGenerated]
	private void xF5lSuYCKqk(object object_1)
	{
		IsSnapEnabled = !IsSnapEnabled;
	}

	[CompilerGenerated]
	private void n7QlS19ZVoW(object object_1)
	{
		IsOrthoEnabled = !IsOrthoEnabled;
	}

	[CompilerGenerated]
	private void r4elS7bfLVO(object object_1)
	{
		IsWhiteBackground = !IsWhiteBackground;
	}

	[CompilerGenerated]
	private void wEBlSOtxjiQ(object object_1)
	{
		cYelfI9VMpx(object_1 as string);
	}

	[CompilerGenerated]
	private void HAclSq2ZWCZ(object object_1)
	{
		zKflfyPhpiJ(object_1 as string);
	}

	[CompilerGenerated]
	private void fTmlSgpviWF(object object_1)
	{
		CuglfSb3STN();
	}

	[CompilerGenerated]
	private void jyGlSab3EcX(object object_1)
	{
		BoTlfWmBatG();
	}

	[CompilerGenerated]
	private void CnrlSK8pfwK(object object_1)
	{
		G2BlWFJgDpC.edIlFdY1tmc();
		NL0lf4hvXlG("DrawBeamAlignment");
		NL0lf4hvXlG("AlignmentDisplayName");
		string text;
		if (G2BlWFJgDpC.DrawAlignment != ElementAlignment.LeftFace)
		{
			text = ((G2BlWFJgDpC.DrawAlignment != ElementAlignment.RightFace) ? "Căn tim" : "Căn phải");
		}
		else
		{
			text = "Căn trái";
		}
		StatusText = "Chế độ căn dầm: " + text + " (Phím Space để đổi)";
		voVl0ReBTOK();
		JmolfhMMIkd(StatusText);
	}

	[CompilerGenerated]
	private void crhlSEKuwdg(object object_1)
	{
		if (!(object_1 is ElementAlignment drawBeamAlignment))
		{
			if (object_1 is string value && Enum.TryParse<ElementAlignment>(value, ignoreCase: true, out var result))
			{
				DrawBeamAlignment = result;
			}
		}
		else
		{
			DrawBeamAlignment = drawBeamAlignment;
		}
	}

	[CompilerGenerated]
	private void JCplS4LZw5n(object object_1)
	{
		G2BlWFJgDpC.agXlFAu2S1k();
		NL0lf4hvXlG("DrawBeamMode");
		NL0lf4hvXlG("BeamModeDisplayName");
		NL0lf4hvXlG("IsBeamModeTwoPoints");
		NL0lf4hvXlG("IsBeamModeContinuous");
		NL0lf4hvXlG("IsBeamModeArc");
		NL0lf4hvXlG("IsBeamModeSweep");
		NL0lf4hvXlG("IsBeamModePickLines");
		StatusText = G2BlWFJgDpC.Status;
		JmolfhMMIkd(StatusText);
	}

	[CompilerGenerated]
	private void zEJlSotqbuY(object object_1)
	{
		BeamDrawMode result;
		if (object_1 is BeamDrawMode drawBeamMode)
		{
			DrawBeamMode = drawBeamMode;
		}
		else if (object_1 is string value && Enum.TryParse<BeamDrawMode>(value, ignoreCase: true, out result))
		{
			DrawBeamMode = result;
		}
	}

	[CompilerGenerated]
	private void x9VlSk2b988(object object_1)
	{
		G2BlWFJgDpC.U4LlFpsdCKV();
		NL0lf4hvXlG("DrawColumnAnchor");
		NL0lf4hvXlG("ColumnAnchorDisplayName");
		StatusText = "Điểm neo cột: " + ColumnAnchorDisplayName + " (Space để đổi, Tab để xoay)";
		voVl0ReBTOK();
		JmolfhMMIkd(StatusText);
	}

	[CompilerGenerated]
	private void xJNlSAnXwaL(object object_1)
	{
		G2BlWFJgDpC.LCulFt2YAU4();
		NL0lf4hvXlG("DrawColumnRotation");
		StatusText = $"Góc xoay cột: {G2BlWFJgDpC.ColumnRotationDegrees:0}° (Tab để xoay 90°)";
		voVl0ReBTOK();
		JmolfhMMIkd(StatusText);
	}

	[CompilerGenerated]
	private void p0ulSFGjxSB(object object_1)
	{
		ColumnPlacementAnchor? columnPlacementAnchor = null;
		if (!(object_1 is ColumnPlacementAnchor value))
		{
			if (object_1 is string value2 && Enum.TryParse<ColumnPlacementAnchor>(value2, out var result))
			{
				columnPlacementAnchor = result;
			}
		}
		else
		{
			columnPlacementAnchor = value;
		}
		if (columnPlacementAnchor.HasValue)
		{
			DrawColumnAnchor = columnPlacementAnchor.Value;
			ruSlf5BfWB0(columnPlacementAnchor.Value);
		}
	}

	[CompilerGenerated]
	private void bcNlSYYZVE8(object object_1)
	{
		UtDl04caJdE(object_1);
	}

	[CompilerGenerated]
	private void CCqlSdRD6vy(object object_1)
	{
		easl0UgB7Bd();
	}

	[CompilerGenerated]
	private bool VeQlSpI0ArZ(object object_1)
	{
		return CanGoNextLevel;
	}

	[CompilerGenerated]
	private void fhFlStOOUwX(object object_1)
	{
		sipl0L8O1Ft();
	}

	[CompilerGenerated]
	private bool APTlSzNriJs(object object_1)
	{
		return CanGoPreviousLevel;
	}

	[CompilerGenerated]
	private void D44lWVAkvvZ(object object_1)
	{
		ActiveTool = "Di chuyển";
	}

	[CompilerGenerated]
	private void j78lWnYB4g4(object object_1)
	{
		ActiveTool = "Sao chép";
	}

	[CompilerGenerated]
	private void xfulWs3ZYFt(object object_1)
	{
		ActiveTool = "Căn chỉnh";
	}

	[CompilerGenerated]
	private void jZLlWHDkFO4(object object_1)
	{
		ActiveTool = "Offset";
	}

	[CompilerGenerated]
	private void qZelWUlYUOq(object object_1)
	{
		ActiveTool = "Trim";
	}

	[CompilerGenerated]
	private void nOIlWL3g0eo(object object_1)
	{
		ActiveTool = "Extend";
	}

	[CompilerGenerated]
	private void NjblWCPt5lO(object object_1)
	{
		ActiveTool = "Đo";
	}

	[CompilerGenerated]
	private void ebXlWiuTsQl(object object_1)
	{
		b9olf0y5Uu0();
	}

	[CompilerGenerated]
	private void NvqlWeEVwOJ(object object_1)
	{
		Wi7lXdsNJdD();
	}

	[CompilerGenerated]
	private void xOxlWl1r5lJ(object object_1)
	{
		tsnl0nIyLL0();
	}

	[CompilerGenerated]
	private void lZXlWMNmoqE(object object_1)
	{
		dcTlXp4N4AX();
	}

	[CompilerGenerated]
	private void iiulW96KsMS(object object_1)
	{
		KmAlXtseMLY();
	}

	[CompilerGenerated]
	private void oO1lWx7RS0k(object object_1)
	{
		XSHlXzXa6Kx(object_1 as SectionProfile);
	}

	[CompilerGenerated]
	private bool bMVlWmr59sI(SectionProfile sectionProfile_2)
	{
		return sectionProfile_2.Supports(ActiveCategory.Value);
	}

	[CompilerGenerated]
	private bool N5qlWjZZQZO(SectionProfile sectionProfile_2)
	{
		if (sectionProfile_2.Name.Equals(SelectedDefaultFloorType, StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		if (string.IsNullOrWhiteSpace(sectionProfile_2.FamilyName))
		{
			return false;
		}
		return sectionProfile_2.FamilyName.Equals(SelectedDefaultFloorType, StringComparison.OrdinalIgnoreCase);
	}

	[CompilerGenerated]
	private bool mYqlWNNcqnr(DraftLevel draftLevel_3)
	{
		return draftLevel_3.Id == ActiveLevelId;
	}

	[CompilerGenerated]
	private bool opilWcMqX9W(DraftLevel draftLevel_3)
	{
		return draftLevel_3.Id == ActiveLevelId;
	}

	[CompilerGenerated]
	private bool Je5lWTrbdfe(DraftLevel draftLevel_3)
	{
		return draftLevel_3.Id == ActiveLevelId;
	}

	[CompilerGenerated]
	private bool U8ZlW3VvedG(DraftLevel draftLevel_3)
	{
		return draftLevel_3.Id == ActiveLevelId;
	}

	[CompilerGenerated]
	private bool gPZlWZE10AR(DraftLevel draftLevel_3)
	{
		return draftLevel_3.Id == ActiveLevelId;
	}

	[CompilerGenerated]
	private bool nIjlWPn8PMg(DraftEntityId draftEntityId_0)
	{
		StructuralElement yt13eglalaLmuXREb6Na_;
		return Session.Document.boXlgCnG9Rl(draftEntityId_0, out yt13eglalaLmuXREb6Na_);
	}

	[CompilerGenerated]
	private bool YqKlWRKdc1e(DraftLevel draftLevel_3)
	{
		return draftLevel_3.Id == (G2BlWFJgDpC.ColumnBaseLevelId ?? ActiveLevelId);
	}

	[CompilerGenerated]
	private bool YSQlWJ8iNGk(DraftLevel draftLevel_3)
	{
		return draftLevel_3.Id == G2BlWFJgDpC.ColumnTopLevelId.Value;
	}

	[CompilerGenerated]
	private bool BbHlWDAcaNw(DraftLevel draftLevel_3)
	{
		return draftLevel_3.Id == (G2BlWFJgDpC.ColumnBaseLevelId ?? ActiveLevelId);
	}

	[CompilerGenerated]
	private bool rESlWbSrkAt(StructuralElement structuralElement_0)
	{
		return structuralElement_0.LevelId == ActiveLevelId;
	}

	[CompilerGenerated]
	private bool lv7lWvjK1PN(DraftLevel draftLevel_3)
	{
		return draftLevel_3.ElevationMm > SelectedLevel.ElevationMm;
	}

	[CompilerGenerated]
	private bool YKTlWBQNF7A(DraftLevel draftLevel_3)
	{
		return draftLevel_3.ElevationMm < SelectedLevel.ElevationMm;
	}

	[CompilerGenerated]
	private bool aYjlWG6Rlmv(DraftLevel draftLevel_3)
	{
		if (draftLevel_3.ElevationMm <= SelectedLevel.ElevationMm)
		{
			return false;
		}
		return Session.Document.d1HlgeZSMfa(draftLevel_3.Id) == null;
	}

	[CompilerGenerated]
	private double d5elWheq8Xs(DraftLevel draftLevel_3)
	{
		return Math.Abs(draftLevel_3.ElevationMm - LevelElevationMm);
	}

	[CompilerGenerated]
	private StructuralElement N8klWwiK6ir(DraftEntityId draftEntityId_0)
	{
		if (!Session.Document.boXlgCnG9Rl(draftEntityId_0, out var yt13eglalaLmuXREb6Na_))
		{
			return null;
		}
		return yt13eglalaLmuXREb6Na_;
	}

	[CompilerGenerated]
	private bool AQolWQN7VPX(StructuralElement structuralElement_0)
	{
		return structuralElement_0.LevelId == ActiveLevelId;
	}

	[CompilerGenerated]
	private bool dvLlW6AB1XV(DraftLevel draftLevel_3)
	{
		return draftLevel_3.ElevationMm > SelectedLevel.ElevationMm;
	}

	[CompilerGenerated]
	private StructuralElement diJlWrAn04X(DraftEntityId draftEntityId_0)
	{
		if (Session.Document.boXlgCnG9Rl(draftEntityId_0, out var yt13eglalaLmuXREb6Na_))
		{
			return yt13eglalaLmuXREb6Na_;
		}
		return null;
	}

	[CompilerGenerated]
	private bool xPklWXFEpPu(StructuralElement structuralElement_0)
	{
		return structuralElement_0.LevelId == ActiveLevelId;
	}

	[CompilerGenerated]
	private bool n4tlW04qGmY(DraftLevel draftLevel_3)
	{
		if (draftLevel_3.ElevationMm <= SelectedLevel.ElevationMm)
		{
			return false;
		}
		return Session.Document.d1HlgeZSMfa(draftLevel_3.Id) == null;
	}

	[CompilerGenerated]
	private bool bIplW2lVsRt(DraftLevelId cg7MEClqRoP1PRRXRqF0_1)
	{
		return cg7MEClqRoP1PRRXRqF0_1 != ActiveLevelId;
	}

	[CompilerGenerated]
	private bool Bm3lWfdTvOO(DraftEntityId draftEntityId_0)
	{
		DraftGrid qctkcFlqWSLUZOg3NJGY_;
		return Session.Document.imglgUvROSb(draftEntityId_0, out qctkcFlqWSLUZOg3NJGY_);
	}

	[CompilerGenerated]
	private bool c21lWI4U6ph(DraftEntityId draftEntityId_0)
	{
		DraftGrid qctkcFlqWSLUZOg3NJGY_;
		return Session.Document.imglgUvROSb(draftEntityId_0, out qctkcFlqWSLUZOg3NJGY_);
	}

	[CompilerGenerated]
	private bool QAulWyBWxcX(DraftLevel draftLevel_3)
	{
		return draftLevel_3.Id == ActiveLevelId;
	}

	[CompilerGenerated]
	private bool HpqlWSNWe4C(SectionProfile sectionProfile_2)
	{
		if (!sectionProfile_2.Supports(StructuralElementCategory.Slab))
		{
			return false;
		}
		if (!sectionProfile_2.Name.Equals(SelectedDefaultFloorType, StringComparison.OrdinalIgnoreCase))
		{
			if (string.IsNullOrWhiteSpace(sectionProfile_2.FamilyName))
			{
				return false;
			}
			return sectionProfile_2.FamilyName.Equals(SelectedDefaultFloorType, StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	[CompilerGenerated]
	private bool UVHlWWDMOJT(DraftEntityId draftEntityId_0)
	{
		if (!Session.Document.boXlgCnG9Rl(draftEntityId_0, out var yt13eglalaLmuXREb6Na_))
		{
			return false;
		}
		return yt13eglalaLmuXREb6Na_ is ColumnElement;
	}

	[CompilerGenerated]
	internal static string MjClW8drh1J(DraftPoint draftPoint_0)
	{
		return Math.Round(draftPoint_0.X, 1).ToString(CultureInfo.InvariantCulture) + "," + Math.Round(draftPoint_0.Y, 1).ToString(CultureInfo.InvariantCulture);
	}

	[CompilerGenerated]
	internal static string uQrlW5DsUUi(StructuralElement structuralElement_0)
	{
		string value;
		if (structuralElement_0 is ColumnElement columnElement)
		{
			value = MjClW8drh1J(columnElement.Location);
		}
		else if (structuralElement_0 is FoundationElement qUqIEFlaWSHBMmuC8lt3)
		{
			value = MjClW8drh1J(qUqIEFlaWSHBMmuC8lt3.Location);
		}
		else if (structuralElement_0 is BeamElement beamElement)
		{
			if (beamElement.IsArc && beamElement.Arc.HasValue)
			{
				value = $"{MjClW8drh1J(beamElement.Arc.Value.Start)};{MjClW8drh1J(beamElement.Arc.Value.Mid)};{MjClW8drh1J(beamElement.Arc.Value.End)}";
			}
			else
			{
				value = ((string.CompareOrdinal(MjClW8drh1J(beamElement.CenterLine.Start), MjClW8drh1J(beamElement.CenterLine.End)) <= 0) ? (MjClW8drh1J(beamElement.CenterLine.Start) + ";" + MjClW8drh1J(beamElement.CenterLine.End)) : (MjClW8drh1J(beamElement.CenterLine.End) + ";" + MjClW8drh1J(beamElement.CenterLine.Start)));
			}
		}
		else if (structuralElement_0 is WallElement { CenterLine: var centerLine } wallElement)
		{
			value = ((string.CompareOrdinal(MjClW8drh1J(centerLine.Start), MjClW8drh1J(wallElement.CenterLine.End)) <= 0) ? (MjClW8drh1J(wallElement.CenterLine.Start) + ";" + MjClW8drh1J(wallElement.CenterLine.End)) : (MjClW8drh1J(wallElement.CenterLine.End) + ";" + MjClW8drh1J(wallElement.CenterLine.Start)));
		}
		else if (structuralElement_0 is SlabElement slabElement)
		{
			value = string.Join(";", slabElement.Boundary.Vertices.Select((DraftPoint draftPoint_0) => Math.Round(draftPoint_0.X, 1).ToString(CultureInfo.InvariantCulture) + "," + Math.Round(draftPoint_0.Y, 1).ToString(CultureInfo.InvariantCulture)));
		}
		else
		{
			value = ((!(structuralElement_0 is SlabOpeningElement slabOpeningElement)) ? structuralElement_0.Id.ToString() : string.Join(";", slabOpeningElement.Boundary.Vertices.Select((DraftPoint draftPoint_0) => Math.Round(draftPoint_0.X, 1).ToString(CultureInfo.InvariantCulture) + "," + Math.Round(draftPoint_0.Y, 1).ToString(CultureInfo.InvariantCulture))));
		}
		return $"{structuralElement_0.LevelId}|{structuralElement_0.Category}|{value}";
	}

	[CompilerGenerated]
	private bool UWrlWuy7Zpq(DraftLevel draftLevel_3)
	{
		return draftLevel_3.Id == ActiveLevelId;
	}

	[CompilerGenerated]
	private (DraftPoint, double, double, double) VtulW1bZxNk(ColumnElement columnElement_0)
	{
		SectionProfile? obj = ((!columnElement_0.SectionProfileId.HasValue) ? null : Session.Document.Sections.FirstOrDefault((SectionProfile s) => s.Id == columnElement_0.SectionProfileId.Value));
		double item = obj?.WidthMm ?? 220.0;
		double item2 = obj?.DepthMm ?? 220.0;
		return (columnElement_0.Location, item, item2, columnElement_0.RotationDegrees);
	}

	[CompilerGenerated]
	private StructuralElement Cf7lW7YpSxB(DraftEntityId draftEntityId_0)
	{
		if (!Session.Document.boXlgCnG9Rl(draftEntityId_0, out var yt13eglalaLmuXREb6Na_))
		{
			return null;
		}
		return yt13eglalaLmuXREb6Na_;
	}

	internal static bool zIweSHQrThRD7d74BxPc()
	{
		return NeOuFXQrchoZghtRW63k == null;
	}
}
