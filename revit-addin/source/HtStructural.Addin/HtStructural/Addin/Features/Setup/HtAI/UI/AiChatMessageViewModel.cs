using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace HtStructural.Addin.Features.Setup.HtAI.UI;

public class AiChatMessageViewModel : INotifyPropertyChanged
{
	private static readonly Brush AGQLgL3ikyA;

	private static readonly Brush er7LgCPcnMp;

	private static readonly Brush nr3Lgi95YUx;

	private static readonly Brush Eg5LgeEGkwU;

	private static readonly Brush iC3LglegjM4;

	private static readonly Brush pJ1LgMGtV6H;

	private static readonly Brush DsALg9jhBc3;

	private static readonly Brush pPYLgxi6KXO;

	private static readonly Brush oaSLgmTWvQP;

	private static readonly Brush NoaLgjlv7u1;

	private static readonly Brush wsULgNgNs77;

	private string PqlLgcPvv0Y = "user";

	private string swkLgTQ5fO1 = string.Empty;

	private string i0ELg3hBsVT = string.Empty;

	private bool lMmLgZrw1t7;

	[CompilerGenerated]
	private readonly ObservableCollection<AiActionCardViewModel> YdZLgPv3fc2 = new ObservableCollection<AiActionCardViewModel>();

	[CompilerGenerated]
	private DateTime PmTLgR6rJP5 = DateTime.Now;

	private bool HBwLgJv7xXe;

	[CompilerGenerated]
	private string uiWLgDjche5 = string.Empty;

	private string FnpLgb5WXlu = string.Empty;

	private bool hI6LgvCZ58o;

	[CompilerGenerated]
	private List<AiLabelValueItem> QZSLgBEtFp8 = new List<AiLabelValueItem>();

	private string CK7LgG3tm2c = string.Empty;

	private string stYLghl64Ik = string.Empty;

	[CompilerGenerated]
	private string aMQLgw85avU = string.Empty;

	[CompilerGenerated]
	private string eNDLgQMU27b = string.Empty;

	[CompilerGenerated]
	private string bLlLg6MvDEp = string.Empty;

	private string KIlLgrt47AH = string.Empty;

	private string DH1LgX1DcSJ = string.Empty;

	private string jvNLg0kOSbG = string.Empty;

	private bool pKgLg2IAxmk;

	private bool TtALgfnfHOG;

	[CompilerGenerated]
	private List<string> ns1LgIgM3wc = new List<string>();

	[CompilerGenerated]
	private readonly ObservableCollection<AiImageAttachment> W0oLgyS6oEd = new ObservableCollection<AiImageAttachment>();

	private string? f7lLgSx3cQX;

	private string? oxILgWNveB6;

	private ImageSource? x93Lg87sGNQ;

	private string? Qa3Lg5vqMOR;

	private string? zJFLgu48RaR;

	private string gi0Lg15R7N5 = "FILE";

	private string? wS8Lg7jEhmO;

	internal static object yAGMcqw7lH1fYNE2WJUj;

	public ObservableCollection<AiActionCardViewModel> ToolSteps
	{
		[CompilerGenerated]
		get
		{
			return YdZLgPv3fc2;
		}
	}

	public bool HasToolSteps
	{
		get
		{
			if (ToolSteps == null)
			{
				return false;
			}
			return ToolSteps.Count > 0;
		}
	}

	public bool ShowLegacyActionCard
	{
		get
		{
			if (HBwLgJv7xXe)
			{
				if (!HasToolSteps || CanExecuteActions)
				{
					return true;
				}
				return string.Equals(i0ELg3hBsVT, "Đã bỏ qua", StringComparison.OrdinalIgnoreCase);
			}
			return false;
		}
	}

	public string Role
	{
		get
		{
			return PqlLgcPvv0Y;
		}
		set
		{
			if (PqlLgcPvv0Y != value)
			{
				PqlLgcPvv0Y = value;
				AbkLgsDAcf2("Role");
				AbkLgsDAcf2("IsUser");
				AbkLgsDAcf2("IsAssistant");
				AbkLgsDAcf2("SenderName");
				AbkLgsDAcf2("BackgroundBrush");
				AbkLgsDAcf2("BorderBrush");
				AbkLgsDAcf2("ForegroundBrush");
				AbkLgsDAcf2("SenderBrush");
			}
		}
	}

	public string Content
	{
		get
		{
			return swkLgTQ5fO1;
		}
		set
		{
			if (swkLgTQ5fO1 != value)
			{
				swkLgTQ5fO1 = value;
				AbkLgsDAcf2("Content");
				AbkLgsDAcf2("HasContent");
				AbkLgsDAcf2("ShowBubbleBody");
			}
		}
	}

	public bool HasContent => !string.IsNullOrWhiteSpace(swkLgTQ5fO1);

	public bool ShowBubbleBody
	{
		get
		{
			if (HasContent || HasReasoning || HasToolSteps || HasAttachedImages || HasAttachedImage || HasAttachedFile)
			{
				return true;
			}
			return !HasActionCard;
		}
	}

	public DateTime Timestamp
	{
		[CompilerGenerated]
		get
		{
			return PmTLgR6rJP5;
		}
		[CompilerGenerated]
		set
		{
			PmTLgR6rJP5 = value;
		}
	}

	public bool IsUser => string.Equals(Role, "user", StringComparison.OrdinalIgnoreCase);

	public bool IsAssistant => !IsUser;

	public string SenderName
	{
		get
		{
			if (IsUser)
			{
				return "Ky su";
			}
			return "HT-STRUCTURAL COPILOT";
		}
	}

	public Brush BackgroundBrush
	{
		get
		{
			if (!IsUser)
			{
				return iC3LglegjM4;
			}
			return AGQLgL3ikyA;
		}
	}

	public Brush BorderBrush
	{
		get
		{
			if (!IsUser)
			{
				return pJ1LgMGtV6H;
			}
			return er7LgCPcnMp;
		}
	}

	public Brush ForegroundBrush
	{
		get
		{
			if (!IsUser)
			{
				return DsALg9jhBc3;
			}
			return nr3Lgi95YUx;
		}
	}

	public Brush SenderBrush
	{
		get
		{
			if (IsUser)
			{
				return Eg5LgeEGkwU;
			}
			return pPYLgxi6KXO;
		}
	}

	public bool HasActionCard
	{
		get
		{
			return HBwLgJv7xXe;
		}
		set
		{
			if (HBwLgJv7xXe != value)
			{
				HBwLgJv7xXe = value;
				AbkLgsDAcf2("HasActionCard");
				AbkLgsDAcf2("ShowLegacyActionCard");
				AbkLgsDAcf2("ShowBubbleBody");
			}
		}
	}

	public string ActionCardTitle
	{
		[CompilerGenerated]
		get
		{
			return uiWLgDjche5;
		}
		[CompilerGenerated]
		set
		{
			uiWLgDjche5 = value;
		}
	}

	public string ActionResultSummary
	{
		get
		{
			return FnpLgb5WXlu;
		}
		set
		{
			if (FnpLgb5WXlu != value)
			{
				FnpLgb5WXlu = value;
				AbkLgsDAcf2("ActionResultSummary");
				AbkLgsDAcf2("HasActionResultSummary");
			}
		}
	}

	public bool HasActionResultSummary => !string.IsNullOrWhiteSpace(FnpLgb5WXlu);

	public bool IsActionDetailsExpanded
	{
		get
		{
			return hI6LgvCZ58o;
		}
		set
		{
			if (hI6LgvCZ58o != value)
			{
				hI6LgvCZ58o = value;
				AbkLgsDAcf2("IsActionDetailsExpanded");
			}
		}
	}

	public string ActionCardStatus
	{
		get
		{
			return i0ELg3hBsVT;
		}
		set
		{
			if (i0ELg3hBsVT != value)
			{
				i0ELg3hBsVT = value;
				AbkLgsDAcf2("ActionCardStatus");
				AbkLgsDAcf2("ActionCardStatusBrush");
				AbkLgsDAcf2("ShowLegacyActionCard");
			}
		}
	}

	public Brush ActionCardStatusBrush
	{
		get
		{
			if (!string.Equals(i0ELg3hBsVT, "Đã bỏ qua", StringComparison.OrdinalIgnoreCase))
			{
				if (lMmLgZrw1t7 || i0ELg3hBsVT.IndexOf("PASS", StringComparison.OrdinalIgnoreCase) >= 0 || i0ELg3hBsVT.IndexOf("THANH CONG", StringComparison.OrdinalIgnoreCase) >= 0 || i0ELg3hBsVT.IndexOf("Hoàn tất", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return oaSLgmTWvQP;
				}
				return NoaLgjlv7u1;
			}
			return wsULgNgNs77;
		}
	}

	public bool IsActionExecuted
	{
		get
		{
			return lMmLgZrw1t7;
		}
		set
		{
			if (lMmLgZrw1t7 != value)
			{
				lMmLgZrw1t7 = value;
				AbkLgsDAcf2("IsActionExecuted");
				AbkLgsDAcf2("CanExecuteActions");
				AbkLgsDAcf2("ShowActionButtons");
				AbkLgsDAcf2("ActionCardStatusBrush");
				AbkLgsDAcf2("ShowLegacyActionCard");
			}
		}
	}

	public bool CanExecuteActions => !lMmLgZrw1t7;

	public List<AiLabelValueItem> Metrics
	{
		[CompilerGenerated]
		get
		{
			return QZSLgBEtFp8;
		}
		[CompilerGenerated]
		set
		{
			QZSLgBEtFp8 = value;
		}
	}

	public bool HasMetrics
	{
		get
		{
			if (Metrics != null)
			{
				return Metrics.Count > 0;
			}
			return false;
		}
	}

	public bool HasPrimaryAction => !string.IsNullOrEmpty(CK7LgG3tm2c);

	public string PrimaryActionText
	{
		get
		{
			return CK7LgG3tm2c;
		}
		set
		{
			if (CK7LgG3tm2c != value)
			{
				CK7LgG3tm2c = value;
				AbkLgsDAcf2("PrimaryActionText");
				AbkLgsDAcf2("HasPrimaryAction");
				AbkLgsDAcf2("ShowActionButtons");
			}
		}
	}

	public bool HasSecondaryAction => !string.IsNullOrEmpty(stYLghl64Ik);

	public string SecondaryActionText
	{
		get
		{
			return stYLghl64Ik;
		}
		set
		{
			if (stYLghl64Ik != value)
			{
				stYLghl64Ik = value;
				AbkLgsDAcf2("SecondaryActionText");
				AbkLgsDAcf2("HasSecondaryAction");
				AbkLgsDAcf2("ShowActionButtons");
			}
		}
	}

	public bool ShowActionButtons
	{
		get
		{
			if (CanExecuteActions)
			{
				if (!HasPrimaryAction)
				{
					return HasSecondaryAction;
				}
				return true;
			}
			return false;
		}
	}

	public string ActionKey
	{
		[CompilerGenerated]
		get
		{
			return aMQLgw85avU;
		}
		[CompilerGenerated]
		set
		{
			aMQLgw85avU = value;
		}
	}

	public string SecondaryActionKey
	{
		[CompilerGenerated]
		get
		{
			return eNDLgQMU27b;
		}
		[CompilerGenerated]
		set
		{
			eNDLgQMU27b = value;
		}
	}

	public string ActionPayload
	{
		[CompilerGenerated]
		get
		{
			return bLlLg6MvDEp;
		}
		[CompilerGenerated]
		set
		{
			bLlLg6MvDEp = value;
		}
	}

	public string ModelName
	{
		get
		{
			return KIlLgrt47AH;
		}
		set
		{
			if (KIlLgrt47AH != value)
			{
				KIlLgrt47AH = value;
				AbkLgsDAcf2("ModelName");
			}
		}
	}

	public string ModelBadge
	{
		get
		{
			return DH1LgX1DcSJ;
		}
		set
		{
			if (DH1LgX1DcSJ != value)
			{
				DH1LgX1DcSJ = value;
				AbkLgsDAcf2("ModelBadge");
				AbkLgsDAcf2("HasModelBadge");
			}
		}
	}

	public bool HasModelBadge
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(DH1LgX1DcSJ))
			{
				return IsAssistant;
			}
			return false;
		}
	}

	public string ReasoningContent
	{
		get
		{
			return jvNLg0kOSbG;
		}
		set
		{
			if (jvNLg0kOSbG != value)
			{
				jvNLg0kOSbG = value;
				AbkLgsDAcf2("ReasoningContent");
				AbkLgsDAcf2("HasReasoning");
				AbkLgsDAcf2("ShowBubbleBody");
			}
		}
	}

	public bool HasReasoning => !string.IsNullOrWhiteSpace(jvNLg0kOSbG);

	public bool IsThinkingExpanded
	{
		get
		{
			return pKgLg2IAxmk;
		}
		set
		{
			if (pKgLg2IAxmk != value)
			{
				pKgLg2IAxmk = value;
				AbkLgsDAcf2("IsThinkingExpanded");
			}
		}
	}

	public List<string> ImagesBase64
	{
		[CompilerGenerated]
		get
		{
			return ns1LgIgM3wc;
		}
		[CompilerGenerated]
		set
		{
			ns1LgIgM3wc = value;
		}
	}

	public ObservableCollection<AiImageAttachment> AttachedImageItems
	{
		[CompilerGenerated]
		get
		{
			return W0oLgyS6oEd;
		}
	}

	public bool HasAttachedImages
	{
		get
		{
			if (AttachedImageItems == null)
			{
				return false;
			}
			return AttachedImageItems.Count > 0;
		}
	}

	public string? AttachedImageBase64
	{
		get
		{
			return f7lLgSx3cQX;
		}
		set
		{
			if (f7lLgSx3cQX != value)
			{
				f7lLgSx3cQX = value;
				AbkLgsDAcf2("AttachedImageBase64");
				L0TLgnlBgGu();
			}
		}
	}

	public string? AttachedImageFilePath
	{
		get
		{
			return oxILgWNveB6;
		}
		set
		{
			if (oxILgWNveB6 != value)
			{
				oxILgWNveB6 = value;
				if (!TtALgfnfHOG && AttachedImageItems.Count > 0 && !string.IsNullOrEmpty(value))
				{
					AttachedImageItems[0].FilePath = value;
				}
				AbkLgsDAcf2("AttachedImageFilePath");
				AbkLgsDAcf2("HasAttachedImageFilePath");
			}
		}
	}

	public bool HasAttachedImageFilePath => !string.IsNullOrEmpty(oxILgWNveB6);

	public ImageSource? AttachedImageSource
	{
		get
		{
			return x93Lg87sGNQ;
		}
		set
		{
			if (x93Lg87sGNQ != value)
			{
				x93Lg87sGNQ = value;
				AbkLgsDAcf2("AttachedImageSource");
				AbkLgsDAcf2("HasAttachedImage");
				AbkLgsDAcf2("ShowBubbleBody");
			}
		}
	}

	public bool HasAttachedImage
	{
		get
		{
			if (HasAttachedImages)
			{
				return true;
			}
			return x93Lg87sGNQ != null;
		}
	}

	public string? AttachedFileName
	{
		get
		{
			return Qa3Lg5vqMOR;
		}
		set
		{
			if (Qa3Lg5vqMOR != value)
			{
				Qa3Lg5vqMOR = value;
				AbkLgsDAcf2("AttachedFileName");
				AbkLgsDAcf2("HasAttachedFile");
				AbkLgsDAcf2("ShowBubbleBody");
			}
		}
	}

	public string? AttachedFilePath
	{
		get
		{
			return zJFLgu48RaR;
		}
		set
		{
			if (zJFLgu48RaR != value)
			{
				zJFLgu48RaR = value;
				AbkLgsDAcf2("AttachedFilePath");
				AbkLgsDAcf2("HasAttachedFilePath");
			}
		}
	}

	public bool HasAttachedFilePath => !string.IsNullOrEmpty(zJFLgu48RaR);

	public string AttachedFileTypeBadge
	{
		get
		{
			return gi0Lg15R7N5;
		}
		set
		{
			if (gi0Lg15R7N5 != value)
			{
				gi0Lg15R7N5 = value;
				AbkLgsDAcf2("AttachedFileTypeBadge");
			}
		}
	}

	public string? AttachedFileSizeStr
	{
		get
		{
			return wS8Lg7jEhmO;
		}
		set
		{
			if (wS8Lg7jEhmO != value)
			{
				wS8Lg7jEhmO = value;
				AbkLgsDAcf2("AttachedFileSizeStr");
			}
		}
	}

	public bool HasAttachedFile => !string.IsNullOrEmpty(Qa3Lg5vqMOR);

	public event PropertyChangedEventHandler? PropertyChanged;

	private static Brush ujpLqp67Wkd(string string_19)
	{
		SolidColorBrush solidColorBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(string_19));
		((Freezable)solidColorBrush).Freeze();
		return solidColorBrush;
	}

	public AiChatMessageViewModel()
	{
		ToolSteps.CollectionChanged += (object? sender, NotifyCollectionChangedEventArgs e) =>
		{
			AbkLgsDAcf2("HasToolSteps");
			AbkLgsDAcf2("ShowLegacyActionCard");
			AbkLgsDAcf2("ShowBubbleBody");
		};
		AttachedImageItems.CollectionChanged += (object? sender, NotifyCollectionChangedEventArgs e) =>
		{
			bool isSingleInMessage = AttachedImageItems.Count == 1;
			for (int i = 0; i < AttachedImageItems.Count; i++)
			{
				if (AttachedImageItems[i] != null)
				{
					AttachedImageItems[i].IsSingleInMessage = isSingleInMessage;
				}
			}
			AbkLgsDAcf2("HasAttachedImages");
			AbkLgsDAcf2("HasAttachedImage");
			AbkLgsDAcf2("ShowBubbleBody");
		};
	}

	public void L4tLqtP0S1D(IEnumerable<AiImageAttachment>? items)
	{
		TtALgfnfHOG = true;
		try
		{
			AttachedImageItems.Clear();
			ImagesBase64.Clear();
			if (items != null)
			{
				foreach (AiImageAttachment item2 in items)
				{
					if (item2 != null && !string.IsNullOrWhiteSpace(item2.Base64))
					{
						string text = AiImageAttachment.HOwLqvckb4K(item2.Base64);
						if (!string.IsNullOrEmpty(text))
						{
							BitmapImage preview = item2.Preview ?? AiImageAttachment.HWsLqBEWH0I(text);
							AiImageAttachment item = new AiImageAttachment
							{
								Base64 = text,
								Label = (item2.Label ?? string.Empty),
								FilePath = item2.FilePath,
								Preview = preview
							};
							AttachedImageItems.Add(item);
							ImagesBase64.Add(text);
						}
					}
				}
			}
			if (AttachedImageItems.Count <= 0)
			{
				f7lLgSx3cQX = null;
				oxILgWNveB6 = null;
				AttachedImageSource = null;
			}
			else
			{
				f7lLgSx3cQX = AttachedImageItems[0].Base64;
				oxILgWNveB6 = AttachedImageItems[0].FilePath;
				AttachedImageSource = AttachedImageItems[0].Preview;
			}
			AbkLgsDAcf2("AttachedImageBase64");
			AbkLgsDAcf2("AttachedImageFilePath");
			AbkLgsDAcf2("HasAttachedImageFilePath");
			AbkLgsDAcf2("HasAttachedImages");
			AbkLgsDAcf2("HasAttachedImage");
			AbkLgsDAcf2("ShowBubbleBody");
		}
		finally
		{
			TtALgfnfHOG = false;
		}
	}

	public void gYCLqzvBUmB(IEnumerable<string>? ienumerable_0, IEnumerable<string>? labels = null, string? string_19 = null)
	{
		List<AiImageAttachment> list = new List<AiImageAttachment>();
		if (ienumerable_0 != null)
		{
			List<string> list2 = ((labels == null) ? null : new List<string>(labels));
			int num = 0;
			foreach (string item in ienumerable_0)
			{
				string string_20 = ((list2 != null && num < list2.Count && !string.IsNullOrWhiteSpace(list2[num])) ? list2[num] : string.Empty);
				string string_21 = ((num != 0) ? null : string_19);
				AiImageAttachment aiImageAttachment2 = AiImageAttachment.NxMLqGOcjx3(item, string_20, string_21);
				if (aiImageAttachment2 != null)
				{
					list.Add(aiImageAttachment2);
				}
				num++;
			}
		}
		L4tLqtP0S1D(list);
	}

	public List<string> PGuLgVB8Xab()
	{
		List<string> list = new List<string>();
		HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
		if (AttachedImageItems != null)
		{
			for (int i = 0; i < AttachedImageItems.Count; i++)
			{
				string text = AiImageAttachment.HOwLqvckb4K(AttachedImageItems[i]?.Base64);
				if (!string.IsNullOrEmpty(text) && hashSet.Add(text))
				{
					list.Add(text);
				}
			}
		}
		if (ImagesBase64 != null)
		{
			for (int j = 0; j < ImagesBase64.Count; j++)
			{
				string text2 = AiImageAttachment.HOwLqvckb4K(ImagesBase64[j]);
				if (!string.IsNullOrEmpty(text2) && hashSet.Add(text2))
				{
					list.Add(text2);
				}
			}
		}
		string text3 = AiImageAttachment.HOwLqvckb4K(f7lLgSx3cQX);
		if (!string.IsNullOrEmpty(text3) && hashSet.Add(text3))
		{
			list.Add(text3);
		}
		return list;
	}

	private void L0TLgnlBgGu()
	{
		if (string.IsNullOrEmpty(f7lLgSx3cQX))
		{
			AttachedImageSource = null;
			if (!TtALgfnfHOG)
			{
				TtALgfnfHOG = true;
				try
				{
					AttachedImageItems.Clear();
					ImagesBase64.Clear();
					return;
				}
				finally
				{
					TtALgfnfHOG = false;
				}
			}
			return;
		}
		BitmapImage preview = (BitmapImage)(AttachedImageSource = AiImageAttachment.HWsLqBEWH0I(f7lLgSx3cQX));
		if (TtALgfnfHOG)
		{
			return;
		}
		TtALgfnfHOG = true;
		try
		{
			string text = AiImageAttachment.HOwLqvckb4K(f7lLgSx3cQX);
			AttachedImageItems.Clear();
			ImagesBase64.Clear();
			if (!string.IsNullOrEmpty(text))
			{
				ImagesBase64.Add(text);
				AttachedImageItems.Add(new AiImageAttachment
				{
					Base64 = text,
					FilePath = oxILgWNveB6,
					Preview = preview,
					IsSingleInMessage = true
				});
			}
		}
		finally
		{
			TtALgfnfHOG = false;
		}
		AbkLgsDAcf2("HasAttachedImages");
		AbkLgsDAcf2("HasAttachedImage");
		AbkLgsDAcf2("ShowBubbleBody");
	}

	protected void AbkLgsDAcf2([CallerMemberName] string? propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	static AiChatMessageViewModel()
	{
		AGQLgL3ikyA = ujpLqp67Wkd("#1E3246");
		er7LgCPcnMp = ujpLqp67Wkd("#2563EB");
		nr3Lgi95YUx = ujpLqp67Wkd("#FFFFFF");
		Eg5LgeEGkwU = ujpLqp67Wkd("#38BDF8");
		iC3LglegjM4 = ujpLqp67Wkd("#1F232E");
		pJ1LgMGtV6H = ujpLqp67Wkd("#334155");
		DsALg9jhBc3 = ujpLqp67Wkd("#F8FAFC");
		pPYLgxi6KXO = ujpLqp67Wkd("#2DD4BF");
		oaSLgmTWvQP = ujpLqp67Wkd("#10B981");
		NoaLgjlv7u1 = ujpLqp67Wkd("#38BDF8");
		wsULgNgNs77 = ujpLqp67Wkd("#94A3B8");
	}

	[CompilerGenerated]
	private void w2HLgHNXRQ8(object? sender, NotifyCollectionChangedEventArgs e)
	{
		AbkLgsDAcf2("HasToolSteps");
		AbkLgsDAcf2("ShowLegacyActionCard");
		AbkLgsDAcf2("ShowBubbleBody");
	}

	[CompilerGenerated]
	private void DdOLgU5W58R(object? sender, NotifyCollectionChangedEventArgs e)
	{
		bool isSingleInMessage = AttachedImageItems.Count == 1;
		for (int i = 0; i < AttachedImageItems.Count; i++)
		{
			if (AttachedImageItems[i] != null)
			{
				AttachedImageItems[i].IsSingleInMessage = isSingleInMessage;
			}
		}
		AbkLgsDAcf2("HasAttachedImages");
		AbkLgsDAcf2("HasAttachedImage");
		AbkLgsDAcf2("ShowBubbleBody");
	}

	internal static bool TihIGgw7Ma3IEBKUM4rf()
	{
		return yAGMcqw7lH1fYNE2WJUj == null;
	}
}
