using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.ViewSheet.RenameBeamViews;

public class BeamViewRenameItem : INotifyPropertyChanged
{
	[CompilerGenerated]
	private ElementId ympLlYMXGPt;

	[CompilerGenerated]
	private ElementId fe6LldbmvCG;

	[CompilerGenerated]
	private bool xZ5LlpJout2;

	[CompilerGenerated]
	private string gf6LltQm43H;

	private bool h4xLlzTu1gU;

	[CompilerGenerated]
	private BeamViewRole bWfLMVyVBDo;

	private ElementCategoryType mgwLMntQ2ND = ElementCategoryType.Beam;

	[CompilerGenerated]
	private string J0ZLMsXrkqy;

	private string mwnLMHdNyH1;

	private string FSFLMUSRQZA;

	private string KPYLMLcfhXy;

	private string BAxLMCm2gHc;

	[CompilerGenerated]
	private bool JcvLMiwPcuT;

	[CompilerGenerated]
	private string iE4LMeGkCI1 = string.Empty;

	private bool ldILMlk8v97;

	private string cABLMM6p11F = string.Empty;

	private ViewRenameStatus CRpLM9MZEiC;

	internal static object kbdWg1w2FisvIpNUegjp;

	public ElementId ViewId
	{
		[CompilerGenerated]
		get
		{
			return ympLlYMXGPt;
		}
		[CompilerGenerated]
		set
		{
			ympLlYMXGPt = value;
		}
	}

	public ElementId PrimaryBeamId
	{
		[CompilerGenerated]
		get
		{
			return fe6LldbmvCG;
		}
		[CompilerGenerated]
		set
		{
			fe6LldbmvCG = value;
		}
	}

	public bool RequiresReview
	{
		[CompilerGenerated]
		get
		{
			return xZ5LlpJout2;
		}
		[CompilerGenerated]
		set
		{
			xZ5LlpJout2 = value;
		}
	}

	public bool CanRename => !RequiresReview;

	public string RecognitionReason
	{
		[CompilerGenerated]
		get
		{
			return gf6LltQm43H;
		}
		[CompilerGenerated]
		set
		{
			gf6LltQm43H = value;
		}
	}

	public bool IsSelected
	{
		get
		{
			return h4xLlzTu1gU;
		}
		set
		{
			bool flag = value && CanRename;
			if (h4xLlzTu1gU != flag)
			{
				h4xLlzTu1gU = flag;
				XpyLlFB2Kn0("IsSelected");
			}
		}
	}

	public BeamViewRole ViewRole
	{
		[CompilerGenerated]
		get
		{
			return bWfLMVyVBDo;
		}
		[CompilerGenerated]
		set
		{
			bWfLMVyVBDo = value;
		}
	}

	public string ViewRoleText
	{
		get
		{
			if (ViewRole == BeamViewRole.Mcd)
			{
				return "MCD";
			}
			if (ViewRole == BeamViewRole.Mcn)
			{
				return "MCN";
			}
			if (ViewRole == BeamViewRole.Plan)
			{
				return "MB";
			}
			return "Khác";
		}
	}

	public ElementCategoryType Category
	{
		get
		{
			return mgwLMntQ2ND;
		}
		set
		{
			if (mgwLMntQ2ND != value)
			{
				mgwLMntQ2ND = value;
				XpyLlFB2Kn0("Category");
				XpyLlFB2Kn0("CategoryBadgeText");
			}
		}
	}

	public string CategoryBadgeText => Category switch
	{
		ElementCategoryType.Foundation => "Móng", 
		ElementCategoryType.Beam => "Dầm", 
		ElementCategoryType.FoundationBeam => "Dầm Móng", 
		ElementCategoryType.Column => "Cột", 
		_ => "Khác", 
	};

	public string SheetInfo
	{
		[CompilerGenerated]
		get
		{
			return J0ZLMsXrkqy;
		}
		[CompilerGenerated]
		set
		{
			J0ZLMsXrkqy = value;
		}
	}

	public string OldMark
	{
		get
		{
			return mwnLMHdNyH1;
		}
		set
		{
			if (mwnLMHdNyH1 != value)
			{
				mwnLMHdNyH1 = value;
				XpyLlFB2Kn0("OldMark");
			}
		}
	}

	public string ModelMark
	{
		get
		{
			return FSFLMUSRQZA;
		}
		set
		{
			if (FSFLMUSRQZA != value)
			{
				FSFLMUSRQZA = value;
				XpyLlFB2Kn0("ModelMark");
			}
		}
	}

	public string CurrentName
	{
		get
		{
			return KPYLMLcfhXy;
		}
		set
		{
			if (KPYLMLcfhXy != value)
			{
				KPYLMLcfhXy = value;
				XpyLlFB2Kn0("CurrentName");
			}
		}
	}

	public string NewName
	{
		get
		{
			return BAxLMCm2gHc;
		}
		set
		{
			if (!(BAxLMCm2gHc == value))
			{
				BAxLMCm2gHc = value;
				XpyLlFB2Kn0("NewName");
				Status = (RequiresReview ? ViewRenameStatus.NeedsReview : (string.Equals(CurrentName, value, StringComparison.OrdinalIgnoreCase) ? ViewRenameStatus.AlreadyMatched : ViewRenameStatus.NeedsRename));
			}
		}
	}

	public bool IsSplitSegment
	{
		[CompilerGenerated]
		get
		{
			return JcvLMiwPcuT;
		}
		[CompilerGenerated]
		set
		{
			JcvLMiwPcuT = value;
		}
	}

	public string SegmentSuffix
	{
		[CompilerGenerated]
		get
		{
			return iE4LMeGkCI1;
		}
		[CompilerGenerated]
		set
		{
			iE4LMeGkCI1 = value;
		}
	}

	public bool IsPulledConflict
	{
		get
		{
			return ldILMlk8v97;
		}
		set
		{
			if (ldILMlk8v97 != value)
			{
				ldILMlk8v97 = value;
				XpyLlFB2Kn0("IsPulledConflict");
				XpyLlFB2Kn0("StatusDescription");
			}
		}
	}

	public string ConflictReason
	{
		get
		{
			return cABLMM6p11F;
		}
		set
		{
			if (cABLMM6p11F != value)
			{
				cABLMM6p11F = value;
				XpyLlFB2Kn0("ConflictReason");
				XpyLlFB2Kn0("StatusDescription");
			}
		}
	}

	public ViewRenameStatus Status
	{
		get
		{
			return CRpLM9MZEiC;
		}
		set
		{
			if (CRpLM9MZEiC != value)
			{
				CRpLM9MZEiC = value;
				XpyLlFB2Kn0("Status");
				XpyLlFB2Kn0("StatusDescription");
				XpyLlFB2Kn0("IsChanged");
			}
		}
	}

	public bool IsChanged
	{
		get
		{
			if (Status == ViewRenameStatus.NeedsRename || Status == ViewRenameStatus.Conflict)
			{
				return true;
			}
			return IsPulledConflict;
		}
	}

	public string StatusDescription
	{
		get
		{
			if (!IsPulledConflict)
			{
				switch (Status)
				{
				case ViewRenameStatus.NeedsReview:
					return "Cần kiểm tra (xem lý do)";
				case ViewRenameStatus.Renamed:
					return "Đã đổi thành công";
				case ViewRenameStatus.AlreadyMatched:
					return "Đã khớp tên";
				case ViewRenameStatus.Conflict:
					if (!string.IsNullOrWhiteSpace(ConflictReason))
					{
						return ConflictReason;
					}
					return "Trùng tên";
				default:
					return "Sẵn sàng";
				case ViewRenameStatus.NeedsRename:
					if (!IsSplitSegment)
					{
						return "Cần đổi tên";
					}
					return "Cần đổi (Giữ " + SegmentSuffix.Trim('-', ' ') + ")";
				}
			}
			if (!string.IsNullOrEmpty(ConflictReason))
			{
				return ConflictReason;
			}
			return "Xung đột tên (Tự kéo vào)";
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public void XpyLlFB2Kn0([CallerMemberName] string propName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	internal static bool BnqTykw2YceheoNee9ob()
	{
		return kbdWg1w2FisvIpNUegjp == null;
	}
}
