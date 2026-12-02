using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Rebar.Beam.Main;
using HtStructural.Addin;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;
using HtStructural.Addin.Features.Setup.HtAI.Commands;
using HtStructural.Addin.Features.Setup.HtAI.Services;
using Microsoft.Win32;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Rebar.Foundation.CoreFoundation;
using HtStructural.Addin.Features.Setup.HtMCP.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Setup.HtAI.UI;

public class HtAiCopilotViewModel : INotifyPropertyChanged
{
	private readonly UIApplication? unUL8rHoCko;

	private readonly ExternalEvent XfPL8XyuiuL;

	private readonly HtAiExternalHandler UHnL80HPBdE;

	private readonly AiChatClient lf8L82SNYSI;

	private string jSrL8fOw7Y6 = string.Empty;

	private string jJnL8IdOh2U = "gemini-2.5-flash • OpenRouter Cloud";

	private string THCL8ynyR0g = "Scope: Active View";

	private bool wOnL8SudrN8;

	private int E6dL8WLOJCw;

	private string xBnL88b8C8b = "https://openrouter.ai/api/v1";

	private string NgYL858nRWJ = "google/gemini-2.5-flash";

	private string abEL8ucNaph = string.Empty;

	private bool N66L81nnJfZ;

	private string yDsL87wmKbt = string.Empty;

	private string? KdRL8Om0ArR;

	private ImageSource? k6oL8qfud3V;

	private bool us4L8ghJiBh = true;

	private string yBNL8a5OuTr = "MCP Server: Port 7777 (San sang)";

	private AiSkillInfo? NDOL8KpbWhl;

	private bool tNjL8ERZ5HC = true;

	private int qdCL84TM4IP;

	private static readonly Brush VdlL8oudABb;

	private static readonly Brush Qk0L8kyQO5O;

	private AiChatSession vY3L8AT9lyu = new AiChatSession();

	[CompilerGenerated]
	private readonly ObservableCollection<AiChatSession> KivL8FbAuZw = new ObservableCollection<AiChatSession>();

	private string y4FL8Y4DpVe = string.Empty;

	[CompilerGenerated]
	private readonly ObservableCollection<AiSavedPrompt> MjiL8dSFKvZ = new ObservableCollection<AiSavedPrompt>();

	[CompilerGenerated]
	private readonly ObservableCollection<AiSavedPrompt> AIUL8pYTbVA = new ObservableCollection<AiSavedPrompt>();

	private int ksXL8tqWy0t = 1;

	[CompilerGenerated]
	private readonly ObservableCollection<AiChatMessageViewModel> RI7L8z6vZ3w = new ObservableCollection<AiChatMessageViewModel>();

	[CompilerGenerated]
	private readonly ObservableCollection<AiSkillInfo> mjVL5V7sGmD = new ObservableCollection<AiSkillInfo>();

	[CompilerGenerated]
	private readonly ObservableCollection<AiPromptChip> BVyL5nE5NYJ = new ObservableCollection<AiPromptChip>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> o0qL5sJZo2e = new ObservableCollection<string>();

	[CompilerGenerated]
	private readonly ObservableCollection<AiImageAttachment> CKaL5HtIgTe = new ObservableCollection<AiImageAttachment>();

	private readonly List<string> xKTL5UQL1Bo = new List<string>();

	private long AyZL5Lh1gLS;

	private string? XqVL5C2YxPU;

	private string? mDlL5iouixF;

	private string? mPfL5eKRMXI;

	private string? Pu3L5lIBy8t;

	private string H6KL5M6JYIE = "FILE";

	private string QHvL59y7oay = "Dang suy nghi...";

	private int zRhL5x7o4sL;

	private bool OlwL5mlX2Qa = true;

	private readonly HashSet<AiChatMessageViewModel> e3IL5jBtQm0 = new HashSet<AiChatMessageViewModel>();

	private readonly Dictionary<AiChatMessageViewModel, string> SgAL5N5d0au = new Dictionary<AiChatMessageViewModel, string>();

	private bool? taAL5c9EW33;

	private bool EwUL5T0YFc0;

	private readonly Queue<AiToolCall> iNPL53DKOqd = new Queue<AiToolCall>();

	private readonly HashSet<string> PdpL5Zy1dIj = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	private readonly List<AiChatMessage> X6vL5PKBeIp = new List<AiChatMessage>();

	private readonly Dictionary<string, int> oXCL5R5etG8 = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

	private readonly HashSet<string> DVKL5J9LpYU = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	private AiToolCall? oADL5DPYObb;

	private int BXAL5bpHNqf;

	private int U6TL5vdX25V;

	private string a6TL5BwUbs8 = string.Empty;

	private string? v3aL5GKZIBA;

	private string? indL5hgYOX0;

	private int SFYL5wayFAR;

	private AiChatMessageViewModel? x0DL5QhfO5F;

	private AiActionCardViewModel? ATRL56d8Y8f;

	private static readonly HashSet<string> c95L5rjsqsN;

	private static readonly string[] VQHL5X5vtXO;

	private static readonly string[] UTeL50IbQKO;

	private static readonly Regex pDEL52t8nAS;

	private static readonly Regex mhhL5fB10cG;

	internal static object co5iAOwuWGoJPjY0kLIJ;

	public int SelectedNavTabIndex
	{
		get
		{
			return qdCL84TM4IP;
		}
		set
		{
			if (qdCL84TM4IP != value)
			{
				qdCL84TM4IP = value;
				W9hL8HFXP4X("SelectedNavTabIndex");
				W9hL8HFXP4X("IsChatTabSelected");
				W9hL8HFXP4X("IsHistoryTabSelected");
				W9hL8HFXP4X("IsPromptsTabSelected");
				W9hL8HFXP4X("IsSettingsTabSelected");
				W9hL8HFXP4X("ChatTabBrush");
				W9hL8HFXP4X("HistoryTabBrush");
				W9hL8HFXP4X("PromptsTabBrush");
				W9hL8HFXP4X("SettingsTabBrush");
				if (value == 1)
				{
					MB5LWbmku7y();
				}
				if (value == 2)
				{
					GRGLWwgg2SY();
				}
			}
		}
	}

	public bool IsChatTabSelected => qdCL84TM4IP == 0;

	public bool IsHistoryTabSelected => qdCL84TM4IP == 1;

	public bool IsPromptsTabSelected => qdCL84TM4IP == 2;

	public bool IsSettingsTabSelected => qdCL84TM4IP == 3;

	public Brush ChatTabBrush
	{
		get
		{
			if (IsChatTabSelected)
			{
				return VdlL8oudABb;
			}
			return Qk0L8kyQO5O;
		}
	}

	public Brush HistoryTabBrush
	{
		get
		{
			if (!IsHistoryTabSelected)
			{
				return Qk0L8kyQO5O;
			}
			return VdlL8oudABb;
		}
	}

	public Brush PromptsTabBrush
	{
		get
		{
			if (IsPromptsTabSelected)
			{
				return VdlL8oudABb;
			}
			return Qk0L8kyQO5O;
		}
	}

	public Brush SettingsTabBrush
	{
		get
		{
			if (!IsSettingsTabSelected)
			{
				return Qk0L8kyQO5O;
			}
			return VdlL8oudABb;
		}
	}

	public AiChatSession CurrentSession
	{
		get
		{
			return vY3L8AT9lyu;
		}
		set
		{
			vY3L8AT9lyu = value;
			W9hL8HFXP4X("CurrentSession");
		}
	}

	public ObservableCollection<AiChatSession> Sessions
	{
		[CompilerGenerated]
		get
		{
			return KivL8FbAuZw;
		}
	}

	public string HistorySearchQuery
	{
		get
		{
			return y4FL8Y4DpVe;
		}
		set
		{
			if (y4FL8Y4DpVe != value)
			{
				y4FL8Y4DpVe = value;
				W9hL8HFXP4X("HistorySearchQuery");
				OGeLWvFZnyq();
			}
		}
	}

	public ObservableCollection<AiSavedPrompt> SavedPrompts
	{
		[CompilerGenerated]
		get
		{
			return MjiL8dSFKvZ;
		}
	}

	public ObservableCollection<AiSavedPrompt> DiscoverPrompts
	{
		[CompilerGenerated]
		get
		{
			return AIUL8pYTbVA;
		}
	}

	public int SelectedPromptSubTabIndex
	{
		get
		{
			return ksXL8tqWy0t;
		}
		set
		{
			if (ksXL8tqWy0t != value)
			{
				ksXL8tqWy0t = value;
				W9hL8HFXP4X("SelectedPromptSubTabIndex");
				W9hL8HFXP4X("IsSavedPromptsSelected");
				W9hL8HFXP4X("IsDiscoverPromptsSelected");
			}
		}
	}

	public bool IsSavedPromptsSelected => ksXL8tqWy0t == 0;

	public bool IsDiscoverPromptsSelected => ksXL8tqWy0t == 1;

	public ObservableCollection<AiChatMessageViewModel> Messages
	{
		[CompilerGenerated]
		get
		{
			return RI7L8z6vZ3w;
		}
	}

	public ObservableCollection<AiSkillInfo> Modules
	{
		[CompilerGenerated]
		get
		{
			return mjVL5V7sGmD;
		}
	}

	public ObservableCollection<AiPromptChip> ActiveChips
	{
		[CompilerGenerated]
		get
		{
			return BVyL5nE5NYJ;
		}
	}

	public ObservableCollection<string> AvailableModels
	{
		[CompilerGenerated]
		get
		{
			return o0qL5sJZo2e;
		}
	}

	public ObservableCollection<AiImageAttachment> AttachedImages
	{
		[CompilerGenerated]
		get
		{
			return CKaL5HtIgTe;
		}
	}

	public bool HasAttachedImages => AttachedImages.Count > 0;

	public int AttachedImagesCount => AttachedImages.Count;

	public string AttachedImagesHeaderText => $"Đã đính kèm {AttachedImages.Count} ảnh • Bấm ảnh để phóng to";

	public ImageSource? AttachedImagePreview
	{
		get
		{
			return k6oL8qfud3V;
		}
		private set
		{
			k6oL8qfud3V = value;
			W9hL8HFXP4X("AttachedImagePreview");
		}
	}

	public string? AttachedFileName
	{
		get
		{
			return XqVL5C2YxPU;
		}
		private set
		{
			if (XqVL5C2YxPU != value)
			{
				XqVL5C2YxPU = value;
				W9hL8HFXP4X("AttachedFileName");
				W9hL8HFXP4X("HasAttachedFile");
			}
		}
	}

	public string? AttachedFileContent
	{
		get
		{
			return mDlL5iouixF;
		}
		private set
		{
			mDlL5iouixF = value;
			W9hL8HFXP4X("AttachedFileContent");
		}
	}

	public string? AttachedFileSizeStr
	{
		get
		{
			return mPfL5eKRMXI;
		}
		private set
		{
			mPfL5eKRMXI = value;
			W9hL8HFXP4X("AttachedFileSizeStr");
		}
	}

	public string? AttachedFilePath
	{
		get
		{
			return Pu3L5lIBy8t;
		}
		private set
		{
			Pu3L5lIBy8t = value;
			W9hL8HFXP4X("AttachedFilePath");
		}
	}

	public string AttachedFileTypeBadge
	{
		get
		{
			return H6KL5M6JYIE;
		}
		private set
		{
			H6KL5M6JYIE = value ?? "FILE";
			W9hL8HFXP4X("AttachedFileTypeBadge");
		}
	}

	public bool HasAttachedFile => !string.IsNullOrEmpty(XqVL5C2YxPU);

	public string PromptText
	{
		get
		{
			return jSrL8fOw7Y6;
		}
		set
		{
			jSrL8fOw7Y6 = value;
			W9hL8HFXP4X("PromptText");
		}
	}

	public string EngineStatusText
	{
		get
		{
			return jJnL8IdOh2U;
		}
		set
		{
			jJnL8IdOh2U = value;
			W9hL8HFXP4X("EngineStatusText");
		}
	}

	public string ActiveScopeText
	{
		get
		{
			return THCL8ynyR0g;
		}
		set
		{
			THCL8ynyR0g = value;
			W9hL8HFXP4X("ActiveScopeText");
		}
	}

	public bool IsSettingsOpen
	{
		get
		{
			return wOnL8SudrN8;
		}
		set
		{
			wOnL8SudrN8 = value;
			W9hL8HFXP4X("IsSettingsOpen");
		}
	}

	public int SelectedProviderIndex
	{
		get
		{
			return E6dL8WLOJCw;
		}
		set
		{
			if (E6dL8WLOJCw != value)
			{
				E6dL8WLOJCw = value;
				W9hL8HFXP4X("SelectedProviderIndex");
				wk0LSIZGX1Y(value);
			}
		}
	}

	public string ServerUrl
	{
		get
		{
			return xBnL88b8C8b;
		}
		set
		{
			xBnL88b8C8b = value;
			lf8L82SNYSI.BaseUrl = value;
			W9hL8HFXP4X("ServerUrl");
			AyKLSSq51Gh();
		}
	}

	public string ModelName
	{
		get
		{
			return NgYL858nRWJ;
		}
		set
		{
			NgYL858nRWJ = value;
			lf8L82SNYSI.ModelName = value;
			W9hL8HFXP4X("ModelName");
			AyKLSSq51Gh();
		}
	}

	public string ApiKey
	{
		get
		{
			return abEL8ucNaph;
		}
		set
		{
			abEL8ucNaph = value;
			lf8L82SNYSI.ApiKey = value;
			W9hL8HFXP4X("ApiKey");
			if (!string.IsNullOrWhiteSpace(value) && value.Trim().StartsWith("sk-or-v1-", StringComparison.OrdinalIgnoreCase))
			{
				if (E6dL8WLOJCw != 0)
				{
					E6dL8WLOJCw = 0;
					W9hL8HFXP4X("SelectedProviderIndex");
					H8uLSfeuSFl(0);
				}
				if (string.IsNullOrWhiteSpace(xBnL88b8C8b) || xBnL88b8C8b.IndexOf("openrouter.ai", StringComparison.OrdinalIgnoreCase) < 0)
				{
					ServerUrl = "https://openrouter.ai/api/v1";
				}
				string text = AiChatClient.zSvL1uOL9kW(NgYL858nRWJ, xBnL88b8C8b);
				if (!string.Equals(text, NgYL858nRWJ, StringComparison.Ordinal))
				{
					ModelName = text;
				}
				AyKLSSq51Gh();
				prpLWfP6SWp("Da nhan dien OpenRouter Key (sk-or-v1) va tu dong cau hinh Server URL!");
			}
		}
	}

	public bool IsNotBusy => !N66L81nnJfZ;

	public bool IsBusy
	{
		get
		{
			return N66L81nnJfZ;
		}
		set
		{
			if (N66L81nnJfZ != value)
			{
				N66L81nnJfZ = value;
				W9hL8HFXP4X("IsBusy");
				W9hL8HFXP4X("IsNotBusy");
			}
		}
	}

	public string ThinkingProgressText
	{
		get
		{
			return QHvL59y7oay;
		}
		set
		{
			QHvL59y7oay = value;
			W9hL8HFXP4X("ThinkingProgressText");
		}
	}

	public string StatusNotification
	{
		get
		{
			return yDsL87wmKbt;
		}
		set
		{
			yDsL87wmKbt = value;
			W9hL8HFXP4X("StatusNotification");
		}
	}

	public bool HasAttachedImage
	{
		get
		{
			if (AttachedImages.Count > 0)
			{
				return true;
			}
			return !string.IsNullOrEmpty(KdRL8Om0ArR);
		}
	}

	public bool IsMcpActive
	{
		get
		{
			return us4L8ghJiBh;
		}
		set
		{
			us4L8ghJiBh = value;
			W9hL8HFXP4X("IsMcpActive");
		}
	}

	public string McpStatusText
	{
		get
		{
			return yBNL8a5OuTr;
		}
		set
		{
			yBNL8a5OuTr = value;
			W9hL8HFXP4X("McpStatusText");
		}
	}

	public int ExecutionMode
	{
		get
		{
			return zRhL5x7o4sL;
		}
		set
		{
			if (zRhL5x7o4sL != value)
			{
				zRhL5x7o4sL = value;
				W9hL8HFXP4X("ExecutionMode");
				uOqLS205byD(value);
			}
		}
	}

	public bool ConfirmBeforeWrite
	{
		get
		{
			return OlwL5mlX2Qa;
		}
		set
		{
			if (OlwL5mlX2Qa != value)
			{
				OlwL5mlX2Qa = value;
				W9hL8HFXP4X("ConfirmBeforeWrite");
				try
				{
					aoILS5REcnA();
				}
				catch
				{
				}
			}
		}
	}

	public bool AutoExecuteActions
	{
		get
		{
			return tNjL8ERZ5HC;
		}
		set
		{
			if (tNjL8ERZ5HC != value)
			{
				tNjL8ERZ5HC = value;
				W9hL8HFXP4X("AutoExecuteActions");
			}
		}
	}

	public AiSkillInfo? SelectedModule
	{
		get
		{
			return NDOL8KpbWhl;
		}
		set
		{
			if (NDOL8KpbWhl != value)
			{
				NDOL8KpbWhl = value;
				W9hL8HFXP4X("SelectedModule");
				KkDL8nfY4dc();
			}
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	private static Brush N2iLS0gkC7h(string string_21)
	{
		SolidColorBrush solidColorBrush = new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString(string_21));
		((Freezable)solidColorBrush).Freeze();
		return solidColorBrush;
	}

	public HtAiCopilotViewModel(UIApplication? uiApp, ExternalEvent externalEvent_1, HtAiExternalHandler htAiExternalHandler_1)
	{
		unUL8rHoCko = uiApp;
		XfPL8XyuiuL = externalEvent_1;
		UHnL80HPBdE = htAiExternalHandler_1;
		HtAiSettings htAiSettings = HtAiSettingsStorage.Load();
		xBnL88b8C8b = htAiSettings.ServerUrl;
		NgYL858nRWJ = htAiSettings.ModelName;
		abEL8ucNaph = htAiSettings.ApiKey;
		E6dL8WLOJCw = H6XLSWU5Ro9(htAiSettings.ProviderKey);
		zRhL5x7o4sL = htAiSettings.ExecutionMode;
		OlwL5mlX2Qa = htAiSettings.ConfirmBeforeWrite;
		bool flag;
		if ((!string.IsNullOrWhiteSpace(abEL8ucNaph) && abEL8ucNaph.Trim().StartsWith("sk-or-v1-", StringComparison.OrdinalIgnoreCase)) | (flag = !string.IsNullOrWhiteSpace(xBnL88b8C8b) && xBnL88b8C8b.IndexOf("openrouter.ai", StringComparison.OrdinalIgnoreCase) >= 0))
		{
			E6dL8WLOJCw = 0;
			if (!flag)
			{
				xBnL88b8C8b = "https://openrouter.ai/api/v1";
			}
		}
		else if (string.IsNullOrWhiteSpace(xBnL88b8C8b))
		{
			E6dL8WLOJCw = 0;
			xBnL88b8C8b = "https://openrouter.ai/api/v1";
		}
		NgYL858nRWJ = AiChatClient.zSvL1uOL9kW(NgYL858nRWJ, xBnL88b8C8b);
		int maxTokens = ((htAiSettings.MaxTokens >= 16384) ? Math.Min(65536, htAiSettings.MaxTokens) : ((E6dL8WLOJCw != 0 && E6dL8WLOJCw != 1) ? 16384 : 32768));
		lf8L82SNYSI = new AiChatClient
		{
			BaseUrl = xBnL88b8C8b,
			ModelName = NgYL858nRWJ,
			ApiKey = abEL8ucNaph,
			MaxTokens = maxTokens,
			EnableTools = (zRhL5x7o4sL == 0 || zRhL5x7o4sL == 1)
		};
		H8uLSfeuSFl(E6dL8WLOJCw);
		uOqLS205byD(zRhL5x7o4sL);
		AyKLSSq51Gh();
		PuAL8VxRVoJ();
		tF1L8sDfebb();
		AttachedImages.CollectionChanged += (object? sender, NotifyCollectionChangedEventArgs e) =>
		{
			if (AttachedImages.Count > 0)
			{
				KdRL8Om0ArR = AttachedImages[0].Base64;
				AttachedImagePreview = AttachedImages[0].Preview;
			}
			else
			{
				KdRL8Om0ArR = null;
				AttachedImagePreview = null;
			}
			W9hL8HFXP4X("HasAttachedImage");
			W9hL8HFXP4X("HasAttachedImages");
			W9hL8HFXP4X("AttachedImagesCount");
			W9hL8HFXP4X("AttachedImagesHeaderText");
		};
	}

	public void uOqLS205byD(int int_7)
	{
		switch (int_7)
		{
		case 2:
			lf8L82SNYSI.EnableTools = false;
			IsMcpActive = true;
			McpStatusText = "MCP Server: Port 7777 (Lang nghe Client ngoai)";
			prpLWfP6SWp("Da chuyen sang che do: MCP Server Bridge (Port 7777)");
			break;
		case 0:
			lf8L82SNYSI.EnableTools = true;
			IsMcpActive = true;
			McpStatusText = "Song song: Cloud Function Calling + MCP Port 7777";
			prpLWfP6SWp("Da chuyen sang che do: Song song (Cloud Function Calling + MCP Port 7777)");
			break;
		case 1:
			lf8L82SNYSI.EnableTools = true;
			IsMcpActive = false;
			McpStatusText = "Cloud Native Function Calling";
			prpLWfP6SWp("Da chuyen sang che do: Cloud Native Function Calling");
			break;
		}
	}

	private void H8uLSfeuSFl(int int_7)
	{
		switch (int_7)
		{
		case 4:
			AvailableModels.Clear();
			AvailableModels.Add("muse-spark-1.3");
			AvailableModels.Add("muse-spark-1.1");
			break;
		case 1:
			AvailableModels.Clear();
			AvailableModels.Add("gemini-2.5-flash");
			AvailableModels.Add("gemini-2.5-pro");
			AvailableModels.Add("gemini-2.0-flash");
			AvailableModels.Add("gemini-1.5-pro");
			break;
		case 0:
			AvailableModels.Clear();
			AvailableModels.Add("google/gemini-2.5-flash");
			AvailableModels.Add("google/gemini-2.5-pro");
			AvailableModels.Add("anthropic/claude-sonnet-4");
			AvailableModels.Add("anthropic/claude-3.7-sonnet");
			AvailableModels.Add("openai/gpt-4.1");
			AvailableModels.Add("openai/gpt-4o");
			AvailableModels.Add("openai/o3");
			AvailableModels.Add("openai/o4-mini");
			AvailableModels.Add("deepseek/deepseek-chat");
			AvailableModels.Add("deepseek/deepseek-r1");
			break;
		case 2:
			AvailableModels.Clear();
			AvailableModels.Add("gpt-4.1");
			AvailableModels.Add("gpt-4o");
			AvailableModels.Add("gpt-4.1-mini");
			AvailableModels.Add("gpt-4o-mini");
			AvailableModels.Add("o3");
			AvailableModels.Add("o4-mini");
			break;
		case 3:
			AvailableModels.Clear();
			AvailableModels.Add("deepseek-chat");
			AvailableModels.Add("deepseek-reasoner");
			break;
		}
	}

	private void wk0LSIZGX1Y(int int_7)
	{
		switch (int_7)
		{
		case 4:
			ServerUrl = "https://api.meta.ai/v1";
			ModelName = "muse-spark-1.3";
			lf8L82SNYSI.MaxTokens = 16384;
			H8uLSfeuSFl(4);
			break;
		case 3:
			ServerUrl = "https://api.deepseek.com/v1";
			ModelName = "deepseek-chat";
			lf8L82SNYSI.MaxTokens = 16384;
			H8uLSfeuSFl(3);
			break;
		case 1:
			ServerUrl = "https://generativelanguage.googleapis.com/v1beta/openai";
			ModelName = "gemini-2.5-flash";
			lf8L82SNYSI.MaxTokens = 32768;
			H8uLSfeuSFl(1);
			break;
		case 2:
			ServerUrl = "https://api.openai.com/v1";
			ModelName = "gpt-4o";
			lf8L82SNYSI.MaxTokens = 16384;
			H8uLSfeuSFl(2);
			break;
		case 0:
			ServerUrl = "https://openrouter.ai/api/v1";
			ModelName = "google/gemini-2.5-flash";
			lf8L82SNYSI.MaxTokens = 32768;
			H8uLSfeuSFl(0);
			break;
		}
		AyKLSSq51Gh();
	}

	public static string cAWLSyM3K7P(string string_21)
	{
		if (string.IsNullOrWhiteSpace(string_21))
		{
			return "AI Model";
		}
		string text = string_21.Trim();
		int num = text.LastIndexOf('/');
		if (num >= 0 && num < text.Length - 1)
		{
			text = text.Substring(num + 1);
		}
		int num2 = text.IndexOf(':');
		if (num2 > 0)
		{
			text = text.Substring(0, num2);
		}
		return text;
	}

	private void AyKLSSq51Gh()
	{
		string text = cAWLSyM3K7P(NgYL858nRWJ);
		string text2 = (xBnL88b8C8b ?? string.Empty).Trim();
		if (string.IsNullOrEmpty(text2))
		{
			switch (E6dL8WLOJCw)
			{
			case 4:
				EngineStatusText = text + " • Meta Muse Cloud";
				break;
			case 0:
				EngineStatusText = text + " • OpenRouter Cloud";
				break;
			case 3:
				EngineStatusText = text + " • DeepSeek Cloud";
				break;
			case 2:
				EngineStatusText = text + " • OpenAI Cloud";
				break;
			case 1:
				EngineStatusText = text + " • Google Gemini Cloud";
				break;
			default:
				EngineStatusText = text + " • Cloud AI";
				break;
			}
		}
		else if (text2.IndexOf("openrouter.ai", StringComparison.OrdinalIgnoreCase) < 0)
		{
			if (text2.IndexOf("googleapis.com", StringComparison.OrdinalIgnoreCase) < 0)
			{
				if (text2.IndexOf("api.openai.com", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					EngineStatusText = text + " • OpenAI Cloud";
				}
				else if (text2.IndexOf("api.deepseek.com", StringComparison.OrdinalIgnoreCase) < 0)
				{
					if (text2.IndexOf("api.meta.ai", StringComparison.OrdinalIgnoreCase) < 0)
					{
						EngineStatusText = text + " • Cloud AI";
					}
					else
					{
						EngineStatusText = text + " • Meta Muse Cloud";
					}
				}
				else
				{
					EngineStatusText = text + " • DeepSeek Cloud";
				}
			}
			else
			{
				EngineStatusText = text + " • Google Gemini Cloud";
			}
		}
		else
		{
			EngineStatusText = text + " • OpenRouter Cloud";
		}
	}

	private static int H6XLSWU5Ro9(string string_21)
	{
		return string_21 switch
		{
			"openrouter" => 0, 
			"deepseek" => 3, 
			"openai" => 2, 
			"meta" => 4, 
			"custom_cloud" => 2, 
			"gemini" => 1, 
			_ => 0, 
		};
	}

	private string OSBLS8HgKMt(int int_7)
	{
		return int_7 switch
		{
			4 => "meta", 
			2 => "openai", 
			0 => "openrouter", 
			1 => "gemini", 
			3 => "deepseek", 
			_ => "openrouter", 
		};
	}

	public void aoILS5REcnA()
	{
		int maxTokens = ((lf8L82SNYSI.MaxTokens >= 16384) ? Math.Min(65536, lf8L82SNYSI.MaxTokens) : 16384);
		string text = (xBnL88b8C8b ?? string.Empty).Trim();
		string text2 = OSBLS8HgKMt(E6dL8WLOJCw);
		bool flag = (E6dL8WLOJCw == 0 && text.IndexOf("openrouter.ai", StringComparison.OrdinalIgnoreCase) >= 0) || (E6dL8WLOJCw == 1 && text.IndexOf("googleapis.com", StringComparison.OrdinalIgnoreCase) >= 0) || (E6dL8WLOJCw == 2 && text.IndexOf("api.openai.com", StringComparison.OrdinalIgnoreCase) >= 0) || (E6dL8WLOJCw == 3 && text.IndexOf("api.deepseek.com", StringComparison.OrdinalIgnoreCase) >= 0) || (E6dL8WLOJCw == 4 && text.IndexOf("api.meta.ai", StringComparison.OrdinalIgnoreCase) >= 0);
		HtAiSettingsStorage.Save(new HtAiSettings
		{
			ProviderKey = (flag ? text2 : "custom_cloud"),
			ApiKey = abEL8ucNaph,
			ServerUrl = xBnL88b8C8b,
			ModelName = NgYL858nRWJ,
			MaxTokens = maxTokens,
			SendScreenshot = true,
			McpPort = 7777,
			ExecutionMode = zRhL5x7o4sL,
			ConfirmBeforeWrite = OlwL5mlX2Qa
		});
		lf8L82SNYSI.BaseUrl = xBnL88b8C8b;
		lf8L82SNYSI.ModelName = NgYL858nRWJ;
		lf8L82SNYSI.ApiKey = abEL8ucNaph;
		AyKLSSq51Gh();
		prpLWfP6SWp("Da luu thiet lap va API Key thanh cong vao he thong!");
		IsSettingsOpen = false;
	}

	public bool VG8LSujir4D(string? string_21, string? string_22 = null, string? string_23 = null)
	{
		string text = AiImageAttachment.HOwLqvckb4K(string_21);
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		for (int i = 0; i < AttachedImages.Count; i++)
		{
			if (string.Equals(AttachedImages[i].Base64, text, StringComparison.Ordinal))
			{
				prpLWfP6SWp("Anh nay da co san trong khay dinh kem.");
				return false;
			}
		}
		if (AttachedImages.Count >= 12)
		{
			prpLWfP6SWp($"Chi ho tro dinh kem toi da {12} anh trong 1 luot gui.");
			return false;
		}
		string text2 = (string.IsNullOrWhiteSpace(string_22) ? $"Ảnh #{AttachedImages.Count + 1}" : string_22.Trim());
		AiImageAttachment aiImageAttachment2 = AiImageAttachment.NxMLqGOcjx3(text, text2, string_23);
		if (aiImageAttachment2 == null || aiImageAttachment2.Preview == null)
		{
			prpLWfP6SWp("Khong the giai ma du lieu hinh anh dinh kem.");
			return false;
		}
		AttachedImages.Add(aiImageAttachment2);
		prpLWfP6SWp($"Da dinh kem {text2} ({AttachedImages.Count}/{12} anh).");
		return true;
	}

	public void xWILS1hgq7g(string? string_21)
	{
		if (string.IsNullOrWhiteSpace(string_21))
		{
			mOSLSO9Oplh();
			return;
		}
		VG8LSujir4D(string_21, $"Ảnh #{AttachedImages.Count + 1}");
	}

	public void ltKLS7AM118(AiImageAttachment? aiImageAttachment_0)
	{
		if (aiImageAttachment_0 != null && AttachedImages.Remove(aiImageAttachment_0))
		{
			prpLWfP6SWp($"Da go bo anh ({AttachedImages.Count} anh con lai).");
		}
	}

	public void mOSLSO9Oplh(bool bool_6 = false)
	{
		bool num = AttachedImages.Count > 0 || !string.IsNullOrEmpty(KdRL8Om0ArR);
		AttachedImages.Clear();
		KdRL8Om0ArR = null;
		AttachedImagePreview = null;
		W9hL8HFXP4X("HasAttachedImage");
		W9hL8HFXP4X("HasAttachedImages");
		W9hL8HFXP4X("AttachedImagesCount");
		W9hL8HFXP4X("AttachedImagesHeaderText");
		if (num && !bool_6)
		{
			prpLWfP6SWp("Da xoa toan bo anh dinh kem.");
		}
	}

	public void AFuLSqKept6()
	{
		mOSLSO9Oplh();
	}

	public void unQLSgLxh9y(string string_21, string string_22, long long_1, string? filePath = null, string? fileTypeBadge = null)
	{
		xKTL5UQL1Bo.Clear();
		if (!string.IsNullOrWhiteSpace(string_21))
		{
			xKTL5UQL1Bo.Add(string_21);
		}
		AyZL5Lh1gLS = long_1;
		AttachedFileName = string_21;
		AttachedFileContent = string_22;
		AttachedFileSizeStr = AiFileAttachmentHelper.yemLOuo6umc(long_1);
		AttachedFilePath = filePath;
		AttachedFileTypeBadge = (string.IsNullOrEmpty(fileTypeBadge) ? AiFileAttachmentHelper.DNvLOWnbVOI(Path.GetExtension(string_21 ?? string.Empty)) : fileTypeBadge);
		prpLWfP6SWp("Da dinh kem tai lieu (" + AttachedFileTypeBadge + "): " + string_21);
	}

	public void m3cLSaoQILV(bool bool_6 = false)
	{
		bool hasAttachedFile = HasAttachedFile;
		xKTL5UQL1Bo.Clear();
		AyZL5Lh1gLS = 0L;
		AttachedFileName = null;
		AttachedFileContent = null;
		AttachedFileSizeStr = null;
		AttachedFilePath = null;
		AttachedFileTypeBadge = "FILE";
		if (hasAttachedFile && !bool_6)
		{
			prpLWfP6SWp("Da go bo tep dinh kem.");
		}
	}

	public void GuNLSKqExLw(IEnumerable<string>? filePaths)
	{
		if (filePaths == null)
		{
			return;
		}
		foreach (string filePath in filePaths)
		{
			if (!string.IsNullOrWhiteSpace(filePath) && File.Exists(filePath))
			{
				if (!AiFileAttachmentHelper.GtcLOSdpnpv(Path.GetExtension(filePath).ToLowerInvariant()))
				{
					GDmLS46bKRJ(filePath);
				}
				else
				{
					haWLSkpgpiQ(filePath);
				}
			}
		}
	}

	public void YaTLSEqlbyI()
	{
		try
		{
			OpenFileDialog openFileDialog = new OpenFileDialog
			{
				Title = "Chon tai lieu dinh kem (PDF, Excel, Word, Text)",
				Filter = "Tat ca tai lieu ho tro (*.pdf;*.xlsx;*.xls;*.csv;*.docx;*.doc;*.txt;*.json;*.md;*.e2k;*.xml)|*.pdf;*.xlsx;*.xls;*.csv;*.docx;*.doc;*.txt;*.json;*.md;*.e2k;*.xml;*.log;*.py;*.cs;*.yaml;*.ini|Bang tinh Excel & CSV (*.xlsx;*.xls;*.csv)|*.xlsx;*.xls;*.csv|Tai lieu PDF (*.pdf)|*.pdf|Tai lieu Word (*.docx;*.doc)|*.docx;*.doc|Tep ky thuat & Van ban (*.txt;*.json;*.md;*.e2k;*.xml;*.log)|*.txt;*.json;*.md;*.e2k;*.xml;*.log;*.py;*.cs;*.yaml;*.ini|Tat ca tep (*.*)|*.*",
				Multiselect = true
			};
			if (openFileDialog.ShowDialog() == true && openFileDialog.FileNames != null && openFileDialog.FileNames.Length != 0)
			{
				GuNLSKqExLw(openFileDialog.FileNames);
			}
		}
		catch (Exception ex)
		{
			prpLWfP6SWp("Loi mo tep: " + ex.Message);
		}
	}

	public void GDmLS46bKRJ(string string_21)
	{
		try
		{
			if (AiFileAttachmentHelper.GtcLOSdpnpv(Path.GetExtension(string_21 ?? string.Empty).ToLowerInvariant()))
			{
				haWLSkpgpiQ(string_21);
				return;
			}
			AiFileExtractResult aiFileExtractResult2 = AiFileAttachmentHelper.sJkLO5vB8jH(string_21);
			if (aiFileExtractResult2.Success)
			{
				if (HasAttachedFile && !string.Equals(AttachedFilePath, aiFileExtractResult2.FilePath, StringComparison.OrdinalIgnoreCase))
				{
					xKTL5UQL1Bo.Add(aiFileExtractResult2.FileName);
					AyZL5Lh1gLS += aiFileExtractResult2.SizeBytes;
					int count = xKTL5UQL1Bo.Count;
					string text = ((xKTL5UQL1Bo.Count != 2) ? (AttachedFileContent ?? string.Empty) : ("=== [TÀI LIỆU #1: " + xKTL5UQL1Bo[0] + "] ===\n" + (AttachedFileContent ?? string.Empty)));
					AttachedFileContent = text.TrimEnd() + $"\n\n=== [TÀI LIỆU #{count}: {aiFileExtractResult2.FileName} ({aiFileExtractResult2.FileTypeBadge})] ===\n" + (aiFileExtractResult2.ExtractedContent ?? string.Empty);
					AttachedFileName = ((count <= 2) ? string.Join(", ", xKTL5UQL1Bo) : $"{xKTL5UQL1Bo[0]} (+{count - 1} tệp)");
					AttachedFileSizeStr = AiFileAttachmentHelper.yemLOuo6umc(AyZL5Lh1gLS);
					AttachedFileTypeBadge = $"{count} FILES";
					prpLWfP6SWp($"Da gop {count} tai lieu dinh kem ({AttachedFileSizeStr}).");
				}
				else
				{
					unQLSgLxh9y(aiFileExtractResult2.FileName, aiFileExtractResult2.ExtractedContent, aiFileExtractResult2.SizeBytes, aiFileExtractResult2.FilePath, aiFileExtractResult2.FileTypeBadge);
				}
				if (aiFileExtractResult2.RenderedPageImagesBase64 == null || aiFileExtractResult2.RenderedPageImagesBase64.Count <= 0)
				{
					return;
				}
				int num = 0;
				for (int i = 0; i < aiFileExtractResult2.RenderedPageImagesBase64.Count; i++)
				{
					string text2 = aiFileExtractResult2.RenderedPageImagesBase64[i];
					if (!string.IsNullOrWhiteSpace(text2))
					{
						if (VG8LSujir4D(text2, $"{aiFileExtractResult2.FileName} • Tr.{i + 1}"))
						{
							num++;
						}
						else if (AttachedImages.Count >= 12)
						{
							break;
						}
					}
				}
				if (num > 0)
				{
					prpLWfP6SWp($"Da dinh kem {aiFileExtractResult2.FileName} kem {num} trang anh ban ve Vision!");
				}
			}
			else
			{
				prpLWfP6SWp(aiFileExtractResult2.ErrorMessage);
			}
		}
		catch (Exception ex)
		{
			prpLWfP6SWp("Khong the doc tep: " + ex.Message);
		}
	}

	public void ipFLSoN1SQh()
	{
		try
		{
			OpenFileDialog openFileDialog = new OpenFileDialog
			{
				Title = "Chon anh dinh kem (Co the chon nhieu anh)",
				Filter = "Tep hinh anh (*.png;*.jpg;*.jpeg;*.bmp;*.webp)|*.png;*.jpg;*.jpeg;*.bmp;*.webp|Tat ca tep (*.*)|*.*",
				Multiselect = true
			};
			if (openFileDialog.ShowDialog() == true && openFileDialog.FileNames != null && openFileDialog.FileNames.Length != 0)
			{
				string[] fileNames = openFileDialog.FileNames;
				foreach (string string_ in fileNames)
				{
					haWLSkpgpiQ(string_);
				}
			}
		}
		catch (Exception ex)
		{
			prpLWfP6SWp("Loi mo anh: " + ex.Message);
		}
	}

	public void haWLSkpgpiQ(string string_21)
	{
		try
		{
			if (!string.IsNullOrWhiteSpace(string_21) && File.Exists(string_21))
			{
				string string_22 = Convert.ToBase64String(File.ReadAllBytes(string_21));
				string fileName = Path.GetFileName(string_21);
				VG8LSujir4D(string_22, fileName, string_21);
			}
		}
		catch (Exception ex)
		{
			prpLWfP6SWp("Khong the doc anh: " + ex.Message);
		}
	}

	public void kGZLSAqZvPZ()
	{
		try
		{
			string text = ScreenCaptureHelper.kYVL7CMyDwx();
			if (!string.IsNullOrEmpty(text))
			{
				VG8LSujir4D(text, $"Snip #{AttachedImages.Count + 1}");
			}
		}
		catch (Exception ex)
		{
			prpLWfP6SWp("Loi khi chup vung: " + ex.Message);
		}
	}

	public void XqELSFw9x5V(string string_21)
	{
		if (!string.IsNullOrWhiteSpace(PromptText))
		{
			PromptText = PromptText + "\n" + string_21;
		}
		else
		{
			PromptText = string_21;
		}
		prpLWfP6SWp("Da chen thong tin cau kien da chon vao noi dung!");
	}

	private static string vdULSYl7v1B(string? rawPayload)
	{
		if (!string.IsNullOrWhiteSpace(rawPayload))
		{
			string text = rawPayload.Trim();
			if (text.StartsWith("{"))
			{
				try
				{
					return JObject.Parse(text).ToString(Formatting.None);
				}
				catch
				{
					return text;
				}
			}
			return text;
		}
		return "{}";
	}

	private static string OGBLSdluxHP(object object_1, string? actionPayload)
	{
		return ((string)(object_1 ?? string.Empty)).Trim().ToLowerInvariant() + ":" + vdULSYl7v1B(actionPayload);
	}

	private static bool btCLSpa24MF(string? string_21)
	{
		if (!string.IsNullOrWhiteSpace(string_21))
		{
			string text = string_21.Trim().ToLowerInvariant();
			switch (text)
			{
			case "mcp_search_tools":
			case "fem_validate_model":
			case "fem_calculate_wind_tcvn":
			case "fem_analyze_arch_plan_context":
			case "revit_beam_v1_introspect":
			case "revit_beam_v1_inspect":
			case "revit_column_v1_inspect":
			case "revit_foundation_v1_introspect":
			case "revit_foundation_v1_inspect":
				return false;
			default:
				if (!text.Contains("_get_") && !text.StartsWith("revit_query", StringComparison.Ordinal) && !text.StartsWith("revit_find", StringComparison.Ordinal) && !text.StartsWith("revit_analyze", StringComparison.Ordinal) && !text.StartsWith("revit_inspect", StringComparison.Ordinal) && !text.StartsWith("revit_capture", StringComparison.Ordinal) && !text.StartsWith("fem_get", StringComparison.Ordinal) && !text.StartsWith("fem_check", StringComparison.Ordinal))
				{
					return true;
				}
				goto case "mcp_search_tools";
			}
		}
		return false;
	}

	private string FeALStyyrpt(string string_21, string? actionPayload)
	{
		string text = (string_21 ?? string.Empty).Trim().ToLowerInvariant();
		return text + "|v" + U6TL5vdX25V + "|" + vdULSYl7v1B(actionPayload);
	}

	private bool AcBLSznGHwK(string string_21, string? actionPayload)
	{
		string key = FeALStyyrpt(string_21, actionPayload);
		if (oXCL5R5etG8.TryGetValue(key, out var value))
		{
			return value >= 2;
		}
		return false;
	}

	private void b8CLWV1Ujxb(string string_21, string? actionPayload, bool bool_6)
	{
		string key = FeALStyyrpt(string_21, actionPayload);
		int num = (oXCL5R5etG8.TryGetValue(key, out var value) ? value : 0);
		oXCL5R5etG8[key] = num + 1;
		if (!bool_6 && btCLSpa24MF(string_21))
		{
			U6TL5vdX25V++;
		}
	}

	private static bool xVyLWn4CkVJ(object? object_1)
	{
		string text = ((string)(object_1 ?? string.Empty)).Trim().ToLowerInvariant();
		if (!string.IsNullOrEmpty(text))
		{
			if (text.Contains("deepseek") || text.Contains("qwen-2.5-coder") || text.StartsWith("o1-mini") || text.StartsWith("o3-mini"))
			{
				return false;
			}
			if (text.Contains("gemini") || text.Contains("gpt-4o") || text.Contains("gpt-4.1") || text.Contains("gpt-5") || text.Contains("o3") || text.Contains("o4-mini") || text.Contains("claude-3") || text.Contains("claude-sonnet"))
			{
				return true;
			}
			return text.Contains("claude-opus");
		}
		return false;
	}

	private void jbgLWsx2JQw(string executedKey, string? string_21, string? string_22)
	{
		if (string.IsNullOrWhiteSpace(executedKey))
		{
			return;
		}
		string text = executedKey.Trim().ToLowerInvariant();
		if (text == "mcp_call_tool" && !string.IsNullOrWhiteSpace(string_21))
		{
			try
			{
				string text2 = JObject.Parse(string_21).Value<string>("tool_name");
				if (!string.IsNullOrWhiteSpace(text2))
				{
					DVKL5J9LpYU.Add(text2.Trim());
				}
			}
			catch
			{
			}
		}
		if (text != "mcp_search_tools" || string.IsNullOrWhiteSpace(string_22))
		{
			return;
		}
		try
		{
			JObject jObject = JObject.Parse(string_22);
			JToken? jToken = jObject["data"];
			object obj2;
			if (jToken != null)
			{
				obj2 = jToken["tools"];
				if (obj2 != null)
				{
					goto IL_0079;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = jObject["tools"];
			goto IL_0079;
			IL_0079:
			if (!(obj2 is JArray jArray))
			{
				return;
			}
			foreach (JToken item in jArray)
			{
				string text3 = item?["name"]?.ToString();
				if (!string.IsNullOrWhiteSpace(text3))
				{
					DVKL5J9LpYU.Add(text3.Trim());
				}
			}
		}
		catch
		{
		}
	}

	private JArray? KXBLWHlXwBq()
	{
		try
		{
			AiSkillInfo? selectedModule = SelectedModule;
			object obj;
			if (selectedModule == null)
			{
				obj = null;
			}
			else
			{
				obj = selectedModule.Key;
				if (obj != null)
				{
					goto IL_0022;
				}
			}
			obj = "auto";
			goto IL_0022;
			IL_0352:
			int num = 1;
			goto IL_0353;
			IL_0353:
			bool rvcPBiobAtf = (byte)num != 0;
			bool flag;
			string text;
			string text2;
			bool KcUPBCnqGgH = flag || text == "viewsheet" || text == "datum" || text2.Contains("dim") || text2.Contains("kich thuoc") || text2.Contains("tag") || text2.Contains("nhan") || text2.Contains("ghi chu") || text2.Contains("text") || text2.Contains("ban ve") || text2.Contains("sheet") || text2.Contains("mat bang") || text2.Contains("mat cat") || text2.Contains("section") || text2.Contains("drafting") || text2.Contains("crop") || text2.Contains("dinh vi") || text2.Contains("thong ke") || text2.Contains("schedule") || text2.Contains("view");
			bool flag2 = (AttachedImages != null && AttachedImages.Count > 0) || HasAttachedImage || Messages.Any((AiChatMessageViewModel m) =>
			{
				if (m == null || !m.IsUser)
				{
					return false;
				}
				return m.HasAttachedImages || m.HasAttachedImage || m.HasAttachedFile;
			});
			bool flag3 = text2.Contains("ket cau") || text2.Contains("mat bang") || text2.Contains("kien truc") || text2.Contains("dam") || text2.Contains("cot") || text2.Contains("san") || text2.Contains("mong") || text2.Contains("khung") || text2.Contains("luoi") || text2.Contains("tang");
			bool flag4 = text2.Contains("fem") || text2.Contains("ht-analysis") || text2.Contains("htanalysis") || text2.Contains("phan tich") || text2.Contains("noi luc") || text2.Contains("so do tinh") || text2.Contains("tai trong") || text2.Contains("tinh tai") || text2.Contains("hoat tai") || text2.Contains("gan tai") || text2.Contains("gio") || text2.Contains("wind") || text2.Contains("2737") || text2.Contains("dong dat") || text2.Contains("seismic") || text2.Contains("khang chan") || text2.Contains("9386") || text2.Contains("combo") || text2.Contains("to hop") || text2.Contains("dao dong") || text2.Contains("modal") || text2.Contains("tam cung") || text2.Contains("tam san") || text2.Contains("diaphragm") || text2.Contains("dam bien") || text2.Contains("perimeter") || text2.Contains("pier") || text2.Contains("spandrel") || text2.Contains("vach cung") || text2.Contains("chuyen vi") || text2.Contains("phan luc") || text2.Contains("htfem") || text2.Contains("e2k") || text2.Contains("khung") || text2.Contains("kien truc") || text2.Contains("mat bang") || text2.Contains("phuong an ket cau") || text2.Contains("khung suon") || text2.Contains("mong don") || text2.Contains("mong coc") || text2.Contains("mong bang") || text2.Contains("dai mong") || text2.Contains("giang mong") || text2.Contains("cau thang") || text2.Contains("ban cong") || (flag2 & flag3);
			bool flag5;
			bool B0WPBUjH4eT = (flag5 || text == "fem" || text == "tcvn") | flag4;
			bool UIrPBL5WA2U = text2.Contains("etabs") || text2.Contains("safe") || text2.Contains("robot") || text2.Contains("autocad") || text2.Contains("cad") || text2.Contains("dwg");
			bool yFKPBHPvAuF;
			JArray jArray = McpToolDispatcher.sZXLaOTBkIt((string toolName) =>
			{
				if (string.IsNullOrWhiteSpace(toolName))
				{
					return false;
				}
				string text4 = toolName.Trim().ToLowerInvariant();
				if (c95L5rjsqsN.Contains(text4) || DVKL5J9LpYU.Contains(text4))
				{
					return true;
				}
				if (text4.StartsWith("revit_beam_v1_", StringComparison.Ordinal) || text4.StartsWith("revit_column_v1_", StringComparison.Ordinal) || text4.StartsWith("revit_foundation_v1_", StringComparison.Ordinal) || text4.StartsWith("revit_detail_", StringComparison.Ordinal) || text4.StartsWith("rebar_", StringComparison.Ordinal))
				{
					return yFKPBHPvAuF;
				}
				if (!text4.StartsWith("fem_", StringComparison.Ordinal))
				{
					if (!text4.StartsWith("etabs_", StringComparison.Ordinal) && !text4.StartsWith("safe_", StringComparison.Ordinal) && !text4.StartsWith("robot_", StringComparison.Ordinal) && !text4.StartsWith("autocad_", StringComparison.Ordinal))
					{
						if (!text4.StartsWith("revit_workflow_", StringComparison.Ordinal) && !(text4 == "revit_run_drawing_workflow") && !text4.StartsWith("revit_auto_dim", StringComparison.Ordinal) && !(text4 == "revit_split_dimension") && !text4.StartsWith("revit_create_dimension", StringComparison.Ordinal))
						{
							switch (text4)
							{
							case "revit_create_continuous_dimension":
							case "revit_create_spot_elevation":
							case "revit_create_tag":
							case "revit_batch_tag_elements":
							case "revit_create_text_note":
							case "revit_create_section_view":
							case "revit_create_drafting_view":
							case "revit_duplicate_view":
							case "revit_set_view_crop":
							case "revit_create_detail_polygon":
							case "revit_create_revision_cloud":
							case "revit_place_detail_symbol":
								break;
							default:
								if (!text4.StartsWith("revit_rename_", StringComparison.Ordinal))
								{
									if (!text4.StartsWith("revit_create_", StringComparison.Ordinal) && !(text4 == "revit_delete_elements") && !text4.StartsWith("revit_change_", StringComparison.Ordinal))
									{
										switch (text4)
										{
										case "revit_move_element":
										case "revit_rotate_element":
										case "revit_copy_element":
										case "revit_mirror_element":
										case "revit_align_elements":
										case "revit_join_geometry":
										case "revit_unjoin_geometry":
											break;
										default:
											return false;
										}
									}
									return rvcPBiobAtf;
								}
								break;
							}
						}
						return KcUPBCnqGgH;
					}
					return UIrPBL5WA2U;
				}
				return B0WPBUjH4eT;
			});
			bool flag6 = (xBnL88b8C8b ?? string.Empty).IndexOf("api.openai.com", StringComparison.OrdinalIgnoreCase) >= 0 || (NgYL858nRWJ ?? string.Empty).StartsWith("openai/", StringComparison.OrdinalIgnoreCase) || (NgYL858nRWJ ?? string.Empty).StartsWith("gpt-", StringComparison.OrdinalIgnoreCase);
			bool flag7;
			bool flag8;
			bool flag9;
			if (((jArray != null) & flag6) && jArray.Count > 124)
			{
				JArray jArray2 = new JArray();
				JArray jArray3 = new JArray();
				for (int num2 = 0; num2 < jArray.Count; num2++)
				{
					JToken jToken = jArray[num2];
					object obj2;
					if (jToken == null)
					{
						obj2 = null;
					}
					else
					{
						JToken? jToken2 = jToken["function"];
						if (jToken2 == null)
						{
							obj2 = null;
						}
						else
						{
							JToken? jToken3 = jToken2["name"];
							if (jToken3 == null)
							{
								obj2 = null;
							}
							else
							{
								obj2 = jToken3.ToString();
								if (obj2 != null)
								{
									goto IL_05dc;
								}
							}
						}
					}
					obj2 = string.Empty;
					goto IL_05dc;
					IL_05dc:
					string text3 = ((string)obj2).Trim().ToLowerInvariant();
					if (!c95L5rjsqsN.Contains(text3) && !DVKL5J9LpYU.Contains(text3) && (!((flag5 || text == "fem") | flag4) || !text3.StartsWith("fem_", StringComparison.OrdinalIgnoreCase)) && (!flag7 || !text3.StartsWith("revit_foundation_v1_", StringComparison.Ordinal)) && (!flag8 || !text3.StartsWith("revit_beam_v1_", StringComparison.Ordinal)) && (!flag9 || !text3.StartsWith("revit_column_v1_", StringComparison.Ordinal)))
					{
						jArray3.Add(jToken);
					}
					else
					{
						jArray2.Add(jToken);
					}
				}
				JArray jArray4 = new JArray();
				for (int num3 = 0; num3 < jArray2.Count; num3++)
				{
					if (jArray4.Count >= 124)
					{
						break;
					}
					jArray4.Add(jArray2[num3]);
				}
				for (int num4 = 0; num4 < jArray3.Count; num4++)
				{
					if (jArray4.Count >= 124)
					{
						break;
					}
					jArray4.Add(jArray3[num4]);
				}
				jArray = jArray4;
			}
			return (jArray != null && jArray.Count > 0) ? jArray : null;
			IL_0959:
			if (text2.Contains("dung") || text2.Contains("tao") || text2.Contains("them") || text2.Contains("xoa") || text2.Contains("tiet dien") || text2.Contains("luoi") || text2.Contains("grid") || text2.Contains("truc") || text2.Contains("level") || text2.Contains("cao trinh") || text2.Contains("dich") || text2.Contains("xoay") || text2.Contains("copy") || text2.Contains("mirror"))
			{
				goto IL_0352;
			}
			num = (text2.Contains("join") ? 1 : 0);
			goto IL_0353;
			IL_0022:
			text = ((string)obj).Trim().ToLowerInvariant();
			flag = string.IsNullOrEmpty(text) || text == "auto";
			flag8 = !string.IsNullOrWhiteSpace(BeamMcpTools.LhVCMVBQDaT());
			flag9 = !string.IsNullOrWhiteSpace(ColumnWindowMcpTools.BgmC9Yyu3VO());
			flag7 = !string.IsNullOrWhiteSpace(FoundationWindowMcpTools.wXuCm0PrmXH());
			flag5 = HTAnalysisViewModel.ActiveInstance != null;
			List<string> list = new List<string> { a6TL5BwUbs8 ?? string.Empty };
			for (int num5 = Math.Max(0, Messages.Count - 16); num5 < Messages.Count; num5++)
			{
				AiChatMessageViewModel zGiXrVLqY0RqOFHf2kR5 = Messages[num5];
				if (zGiXrVLqY0RqOFHf2kR5 != null && zGiXrVLqY0RqOFHf2kR5.IsUser && !string.IsNullOrWhiteSpace(zGiXrVLqY0RqOFHf2kR5.Content))
				{
					list.Add(zGiXrVLqY0RqOFHf2kR5.Content);
				}
			}
			text2 = nFgL8UMykm7(string.Join(" ", list));
			yFKPBHPvAuF = (flag | flag8 | flag9 | flag7) || text == "rebar" || text == "tcvn" || text2.Contains("dam") || text2.Contains("cot") || text2.Contains("san") || text2.Contains("mong") || text2.Contains("coc") || text2.Contains("vach") || text2.Contains("thep") || text2.Contains("rebar") || text2.Contains("dai") || text2.Contains("beam") || text2.Contains("column") || text2.Contains("foundation") || text2.Contains("pile") || text2.Contains("v1");
			if (!flag)
			{
				switch (text)
				{
				case "modeling":
				case "datum":
				case "rebar":
					break;
				default:
					goto IL_0959;
				}
			}
			goto IL_0352;
		}
		catch
		{
			return null;
		}
	}

	private static bool EdOLWU9A1Pa(AiChatMessageViewModel? aiChatMessageViewModel_1)
	{
		if (aiChatMessageViewModel_1 == null || aiChatMessageViewModel_1.IsUser)
		{
			return false;
		}
		if (!string.IsNullOrEmpty(aiChatMessageViewModel_1.ActionKey))
		{
			return false;
		}
		if (aiChatMessageViewModel_1.ToolSteps != null && aiChatMessageViewModel_1.ToolSteps.Count > 0)
		{
			return false;
		}
		if (!string.IsNullOrWhiteSpace(aiChatMessageViewModel_1.Content))
		{
			return aiChatMessageViewModel_1.Content.TrimStart().StartsWith("Xin chào!", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	private static string zNHLWLN0nyv(AiChatMessageViewModel aiChatMessageViewModel_1, AiChatMessageViewModel? currentUserMsg = null, string? currentAiQuery = null)
	{
		if (aiChatMessageViewModel_1 == null)
		{
			return string.Empty;
		}
		if (aiChatMessageViewModel_1 != currentUserMsg || string.IsNullOrEmpty(currentAiQuery))
		{
			List<string> list = new List<string>();
			if (aiChatMessageViewModel_1.ToolSteps != null && aiChatMessageViewModel_1.ToolSteps.Count > 0)
			{
				for (int i = 0; i < aiChatMessageViewModel_1.ToolSteps.Count; i++)
				{
					AiActionCardViewModel aiActionCardViewModel2 = aiChatMessageViewModel_1.ToolSteps[i];
					if (aiActionCardViewModel2 != null)
					{
						string value = (string.IsNullOrWhiteSpace(aiActionCardViewModel2.ActionPayload) ? "{}" : aiActionCardViewModel2.ActionPayload);
						string value2 = (string.IsNullOrWhiteSpace(aiActionCardViewModel2.ResultSummary) ? "Đã thực thi" : aiActionCardViewModel2.ResultSummary);
						list.Add($"[Đã gọi tool {aiActionCardViewModel2.ActionKey} với tham số {value}]:\n{value2}");
					}
				}
			}
			else if (!string.IsNullOrWhiteSpace(aiChatMessageViewModel_1.ActionResultSummary))
			{
				string actionResultSummary = aiChatMessageViewModel_1.ActionResultSummary;
				list.Add($"[Đã gọi tool {aiChatMessageViewModel_1.ActionKey} với tham số {aiChatMessageViewModel_1.ActionPayload}]:\n{actionResultSummary}");
			}
			if (!string.IsNullOrWhiteSpace(aiChatMessageViewModel_1.Content) && !aiChatMessageViewModel_1.Content.StartsWith("Đang kết nối", StringComparison.OrdinalIgnoreCase) && !aiChatMessageViewModel_1.Content.StartsWith("Da phan tich", StringComparison.OrdinalIgnoreCase) && !aiChatMessageViewModel_1.Content.StartsWith("Đã phân tích", StringComparison.OrdinalIgnoreCase) && aiChatMessageViewModel_1.Content.IndexOf("Model AI trả về phản hồi rỗng", StringComparison.OrdinalIgnoreCase) < 0 && aiChatMessageViewModel_1.Content.IndexOf("Model AI Cloud trả về phản hồi rỗng", StringComparison.OrdinalIgnoreCase) < 0)
			{
				string text = aiChatMessageViewModel_1.Content.Trim();
				int num = text.IndexOf("> Chưa có lệnh nào được thực thi", StringComparison.OrdinalIgnoreCase);
				if (num >= 0)
				{
					text = text.Substring(0, num).Trim();
				}
				if (!string.IsNullOrWhiteSpace(text))
				{
					list.Add(text);
				}
			}
			if (list.Count > 0)
			{
				return string.Join("\n\n", list);
			}
			return string.Empty;
		}
		return currentAiQuery;
	}

	private static string adWLWCocryt(string string_21, string string_22 = "")
	{
		if (string.IsNullOrWhiteSpace(string_21))
		{
			return string_22;
		}
		switch (string_21.Trim().ToLowerInvariant())
		{
		default:
			if (!string.IsNullOrWhiteSpace(string_22))
			{
				return string_22;
			}
			return string_21;
		case "revit_foundation_v1_execute":
			return "Tool Vẽ Thép Móng Cọc V1 — Thực Thi Hành Động Chuyên Sâu / 3D & Xuất Bản Vẽ";
		case "fem_assign_area_loads":
			return "Gán Tải trọng phân bố diện tích (Sàn / Vách)";
		case "fem_assign_supports":
		case "fem_assign_support":
			return "Gán Liên kết gối tựa / Ngàm chân cột & vách";
		case "fem_add_load_case":
		case "fem_define_load_case":
			return "Định nghĩa Trường hợp tải trọng (Load Case)";
		case "fem_run_modal_analysis":
			return "Phân tích dao động riêng (Modal Analysis)";
		case "revit_column_v1_inspect":
			return "Tool Vẽ Thép Cột V1 — Quét Hệ Cột & Phân Tích Nút Sàn";
		case "revit_column_v1_detail_stories":
			return "Tool Vẽ Thép Cột V1 — Tinh Chỉnh Chi Tiết Từng Tầng / Mặt Cắt";
		case "fem_generate_design_strips":
			return "Tự động sinh dải thiết kế sàn (Design Strips)";
		case "revit_create_shaft_opening":
			return "Tạo Lỗ mở thông tầng Revit";
		case "fem_export_to_active_etabs":
			return "Đồng bộ mô hình trực tiếp sang phiên ETABS đang mở";
		case "fem_get_modeling_guide":
			return "Tra cứu hướng dẫn mô hình hóa FEM 3D V2";
		case "fem_assign_seismic_tcvn":
			return "Tính & Gán tải trọng động đất TCVN 9386";
		case "revit_get_levels_and_grids":
			return "Kiểm tra danh sách Tầng & Lưới trục Revit";
		case "revit_beam_v1_config_and_preview":
			return "Tool Vẽ Thép Dầm V1 — Đồng Bộ Cấu Hình & Chụp Canvas";
		case "revit_column_v1_export_shop_drawing":
			return "Tool Vẽ Thép Cột V1 — Xuất Bản Vẽ Shop 2D / AutoCAD / Sheet / Excel";
		case "fem_add_columns":
			return "Dựng hệ Cột FEM 3D theo lưới trục";
		case "fem_configure_design_combos":
			return "Cấu hình tổ hợp thiết kế ULS/SLS theo TCVN";
		case "mcp_search_tools":
			return "MCP Registry — Tra cứu công cụ chuyên sâu";
		case "fem_add_beams":
			return "Dựng hệ Dầm FEM 3D theo lưới trục";
		case "fem_check_model":
			return "Kiểm tra dữ liệu mô hình & Ngàm chân cột";
		case "revit_column_v1_quick_layout":
			return "Tool Vẽ Thép Cột V1 — Bố Trí Thép Nhanh & Tạo 3D Revit";
		case "revit_create_levels":
		case "revit_create_level":
			return "Tạo hệ cao trình (Levels) Revit";
		case "fem_add_walls":
			return "Dựng Vách cứng / Lõi thang (Shear Wall) FEM 3D";
		case "revit_create_beam":
		case "revit_create_beams_batch":
			return "Dựng hệ Dầm / Đà kiềng Revit";
		case "fem_assign_joint_loads":
		case "fem_assign_joint_load":
			return "Gán Tải trọng nút (Joint Loads)";
		case "revit_beam_v1_quick_layout":
			return "Tool Vẽ Thép Dầm V1 — Bố Trí Thép & Cập Nhật Canvas / 3D";
		case "fem_assign_story_diaphragm_loads":
			return "Gán Lực ngang & Momen xoắn tâm cứng tầng";
		case "mcp_call_tool":
			return "MCP Dispatcher — Thực thi công cụ động";
		case "fem_run_analysis":
			return "Giải phân tích nội lực FEM 3D";
		case "revit_create_foundation":
			return "Dựng Đài móng Revit";
		case "fem_delete_elements":
			return "Xóa phần tử khỏi mô hình FEM 3D";
		case "fem_open_tool":
		case "fem_open_window":
			return "Mở cửa sổ 3D FEM HT-Analysis";
		case "fem_build_model":
			return "Khởi tạo mô hình khung không gian FEM 3D V2";
		case "fem_get_model":
			return "Đọc cấu trúc mô hình FEM 3D (Lưới, Tầng, Tiết diện, Phần tử)";
		case "fem_define_material":
			return "Định nghĩa Vật liệu kết cấu FEM 3D";
		case "revit_foundation_v1_modify_geometry":
			return "Tool Vẽ Thép Móng Cọc V1 — Chỉnh Cover, Trục Rải & Ngữ Cảnh Cọc";
		case "revit_create_grid":
		case "revit_create_grids":
			return "Tạo hệ lưới trục Revit";
		case "revit_create_column":
		case "revit_create_columns_batch":
			return "Dựng hệ Cột kết cấu Revit";
		case "revit_create_floors_batch":
		case "revit_create_floor":
			return "Dựng Bản sàn Revit";
		case "revit_beam_v1_introspect":
			return "Tool Vẽ Thép Dầm V1 — Đọc Toàn Diện Cấu Hình & Hình Học Dầm";
		case "revit_beam_v1_inspect":
			return "Tool Vẽ Thép Dầm V1 — Quét Mặt Bằng & Phân Tích Hệ Dầm";
		case "revit_beam_v1_detail_spans":
			return "Tool Vẽ Thép Dầm V1 — Tinh Chỉnh Chi Tiết Gối / Nhịp";
		case "revit_beam_v1_generate_and_export":
			return "Tool Vẽ Thép Dầm V1 — Xuất Bản Vẽ Shop / Sheet / Excel";
		case "revit_column_v1_modify_boundaries":
			return "Tool Vẽ Thép Cột V1 — Điều Chỉnh Nút Sàn (Bỏ Qua / Đi Thẳng / Không So Le)";
		case "revit_column_v1_manage_3d_rebar":
			return "Tool Vẽ Thép Cột V1 — Quản Lý Thép 3D & Cấu Hình JSON";
		case "revit_foundation_v1_inspect":
			return "Tool Vẽ Thép Móng Cọc V1 — Quét Đài Móng, Cọc & Kiểm Toán TCVN";
		case "revit_foundation_v1_detail_layers":
			return "Tool Vẽ Thép Móng Cọc V1 — Tinh Chỉnh Chi Tiết Từng Lớp Thép / Cổ Cột";
		case "revit_foundation_v1_manage_3d_rebar":
			return "Tool Vẽ Thép Móng Cọc V1 — Quản Lý Thép 3D, Mẫu & Cấu Hình (.mbcfg/.mbtpl)";
		case "revit_detail_foundation_rebar":
			return "Tool Vẽ Thép Móng Cọc V1 — Rải Thép Đài Móng & Tạo 3D Revit";
		case "revit_export_view_image":
		case "revit_capture_view_to_chat":
			return "Chụp & Gửi hình ảnh View Revit";
		case "fem_define_grids_and_levels":
			return "Định nghĩa hệ Lưới trục & Cao trình tầng FEM 3D";
		case "fem_define_section":
			return "Định nghĩa Tiết diện cấu kiện FEM 3D";
		case "fem_add_slabs":
			return "Dựng hệ Bản sàn FEM 3D theo ô lưới";
		case "fem_add_openings":
			return "Tạo Lỗ mở sàn / vách FEM 3D";
		case "fem_assign_diaphragm":
			return "Gán Tâm cứng sàn (Rigid / SemiRigid Diaphragm)";
		case "fem_assign_releases":
		case "fem_set_beam_releases":
			return "Giải phóng liên kết hai đầu thanh (Releases)";
		case "fem_calculate_wind_tcvn":
		case "fem_assign_wind_tcvn":
			return "Tính & Gán tải trọng gió TCVN 2737:2023";
		case "fem_generate_auto_combos":
			return "Tự động sinh Tổ hợp tải trọng TCVN 2737:2023";
		case "fem_add_load_combo":
			return "Thêm Tổ hợp tải trọng tùy chỉnh";
		case "fem_get_pier_forces":
			return "Trích xuất nội lực tích hợp Vách cứng (Pier Forces)";
		case "fem_foundation_auto_layout":
			return "Tự động bố trí phương án móng";
		case "fem_foundation_run_analysis":
			return "Giải FEM & Kiểm toán móng";
		case "fem_save_project":
			return "Lưu dự án phân tích (.htfem)";
		case "fem_get_model_summary":
			return "Đọc tổng quan mô hình FEM 3D";
		case "fem_get_beam_forces":
			return "Trích xuất nội lực dầm FEM 3D";
		case "fem_get_column_forces":
			return "Trích xuất nội lực cột FEM 3D";
		case "fem_get_reactions":
			return "Trích xuất phản lực chân cột";
		case "fem_get_displacements":
			return "Trích xuất chuyển vị nút FEM 3D";
		case "fem_get_assigned_loads":
			return "Đọc danh sách tải trọng đã gán trong FEM 3D";
		case "fem_generate_structural_skeleton_from_arch":
			return "Kiểm định & Dựng khung kết cấu từ Mặt bằng Kiến trúc";
		case "fem_push_rebar_to_revit":
			return "Đồng bộ cốt thép vào Revit";
		case "revit_foundation_v1_quick_layout":
			return "Tool Vẽ Thép Móng Cọc V1 — Bố Trí Nhanh Cốt Thép & Cập Nhật Canvas";
		case "fem_assign_section":
			return "Gán Tiết diện cho cấu kiện FEM 3D";
		case "fem_open_project":
			return "Mở dự án phân tích (.htfem)";
		case "revit_beam_v1_mutate":
			return "Tool Vẽ Thép Dầm V1 — Biến Đổi Không Ràng Buộc (Nhịp / Gối / Thép / Đai)";
		case "revit_export_data_to_excel":
			return "Xuất bảng tính Excel (.xlsx)";
		case "revit_create_wall":
			return "Dựng Tường / Vách Revit";
		case "fem_export_html_report":
			return "Xuất thuyết minh tính toán HTML";
		case "fem_get_rebar_results":
			return "Trích xuất bảng kết quả cốt thép";
		case "revit_foundation_v1_export_shop_drawing":
			return "Tool Vẽ Thép Móng Cọc V1 — Xuất Hồ Sơ Bản Vẽ Revit 3D / Drafting / AutoCAD / Excel";
		case "fem_delete_load_case":
			return "Xóa Trường hợp tải trọng";
		case "revit_export_report_file":
			return "Xuất tệp Báo cáo / Tài liệu";
		case "fem_export_to_etabs_e2k":
			return "Xuất mô hình sang ETABS (.e2k)";
		case "revit_foundation_v1_mutate":
			return "Tool Vẽ Thép Móng Cọc V1 — Biến Đổi Không Ràng Buộc (7 Lớp Thép / Cấu Hình)";
		case "revit_foundation_v1_introspect":
			return "Tool Vẽ Thép Móng Cọc V1 — Đọc Toàn Diện Cấu Hình, Cọc & Cổ Cột";
		case "revit_beam_v1_execute":
			return "Tool Vẽ Thép Dầm V1 — Thực Thi Tạo Thép 3D / Xuất Bản Vẽ & Excel";
		case "fem_assign_frame_loads":
			return "Gán Tải trọng thanh (Dầm / Cột / Dầm biên)";
		case "fem_analyze_arch_plan_context":
			return "Phân tích ngữ cảnh & ảnh mặt bằng kiến trúc (TCVN)";
		case "fem_set_view_display":
			return "Chuyển chế độ hiển thị Viewport 3D";
		case "revit_beam_v1_modify_supports":
			return "Tool Vẽ Thép Dầm V1 — Chỉnh Gối Đỡ / Dầm Phụ (DP)";
		case "fem_sync_from_revit":
			return "Đồng bộ mô hình Revit sang FEM 3D";
		case "fem_validate_model":
			return "Kiểm định tính hợp lệ mô hình FEM 3D";
		case "fem_calculate_rebar":
			return "Tính toán cốt thép TCVN 5574:2018";
		}
	}

	private List<AiToolCall> MumLWitDUhL(List<AiToolCall>? rawCalls, string string_21, AiChatMessageViewModel aiChatMessageViewModel_1)
	{
		List<AiToolCall> list = ((rawCalls != null && rawCalls.Count > 0) ? rawCalls : gq5L89Fu0YN(string_21));
		List<AiToolCall> list2 = new List<AiToolCall>();
		if (list == null || list.Count == 0)
		{
			if (!string.IsNullOrWhiteSpace(aiChatMessageViewModel_1.ActionKey))
			{
				list2.Add(new AiToolCall
				{
					Id = "call_" + Guid.NewGuid().ToString("N").Substring(0, 12),
					FunctionName = aiChatMessageViewModel_1.ActionKey,
					ArgumentsJson = ((!string.IsNullOrWhiteSpace(aiChatMessageViewModel_1.ActionPayload)) ? aiChatMessageViewModel_1.ActionPayload : "{}")
				});
			}
			return list2;
		}
		bool flag = string.Equals(aiChatMessageViewModel_1.ActionKey, "revit_create_grids", StringComparison.OrdinalIgnoreCase) && string.Equals(list[0].FunctionName, "revit_create_grid", StringComparison.OrdinalIgnoreCase);
		bool flag2 = string.Equals(aiChatMessageViewModel_1.ActionKey, "revit_create_levels", StringComparison.OrdinalIgnoreCase) && string.Equals(list[0].FunctionName, "revit_create_level", StringComparison.OrdinalIgnoreCase);
		for (int i = 0; i < list.Count; i++)
		{
			AiToolCall kpYvUgL1xlJChwce3FU7 = list[i];
			if (kpYvUgL1xlJChwce3FU7 == null || string.IsNullOrWhiteSpace(kpYvUgL1xlJChwce3FU7.FunctionName))
			{
				continue;
			}
			if (i != 0 || !(flag | flag2))
			{
				if ((!((i > 0) & flag) || !string.Equals(kpYvUgL1xlJChwce3FU7.FunctionName, "revit_create_grid", StringComparison.OrdinalIgnoreCase)) && (!((i > 0) & flag2) || !string.Equals(kpYvUgL1xlJChwce3FU7.FunctionName, "revit_create_level", StringComparison.OrdinalIgnoreCase)))
				{
					list2.Add(new AiToolCall
					{
						Id = ((!string.IsNullOrWhiteSpace(kpYvUgL1xlJChwce3FU7.Id)) ? kpYvUgL1xlJChwce3FU7.Id : ("call_" + Guid.NewGuid().ToString("N").Substring(0, 12))),
						FunctionName = kpYvUgL1xlJChwce3FU7.FunctionName.Trim(),
						ArgumentsJson = ((!string.IsNullOrWhiteSpace(kpYvUgL1xlJChwce3FU7.ArgumentsJson)) ? kpYvUgL1xlJChwce3FU7.ArgumentsJson : "{}")
					});
				}
			}
			else
			{
				list2.Add(new AiToolCall
				{
					Id = ((!string.IsNullOrWhiteSpace(kpYvUgL1xlJChwce3FU7.Id)) ? kpYvUgL1xlJChwce3FU7.Id : ("call_" + Guid.NewGuid().ToString("N").Substring(0, 12))),
					FunctionName = aiChatMessageViewModel_1.ActionKey,
					ArgumentsJson = ((!string.IsNullOrWhiteSpace(aiChatMessageViewModel_1.ActionPayload)) ? aiChatMessageViewModel_1.ActionPayload : "{}")
				});
			}
		}
		return list2;
	}

	private void wgfLWexRrN0(AiToolCall? tc, string string_21)
	{
		if (tc != null && !string.IsNullOrWhiteSpace(tc.FunctionName))
		{
			JObject jObject = new JObject
			{
				["success"] = false,
				["skipped"] = true,
				["tool"] = tc.FunctionName,
				["reason"] = string_21
			};
			X6vL5PKBeIp.Add(new AiChatMessage
			{
				Role = "tool",
				ToolCallId = tc.Id,
				ToolName = tc.FunctionName,
				Content = jObject.ToString(Formatting.None)
			});
		}
	}

	private void a7OLWlrl8OJ(string string_21)
	{
		while (iNPL53DKOqd.Count > 0)
		{
			AiToolCall tc = iNPL53DKOqd.Dequeue();
			wgfLWexRrN0(tc, string_21);
		}
	}

	private void HqSLWMBqbRU()
	{
		if (!string.IsNullOrWhiteSpace(v3aL5GKZIBA))
		{
			string imageBase = v3aL5GKZIBA;
			string text = (string.IsNullOrWhiteSpace(indL5hgYOX0) ? "tool" : indL5hgYOX0);
			v3aL5GKZIBA = null;
			indL5hgYOX0 = null;
			if (SFYL5wayFAR < 6)
			{
				SFYL5wayFAR++;
				X6vL5PKBeIp.Add(new AiChatMessage
				{
					Role = "user",
					Content = "[Quan sát trực quan ảnh chụp Canvas / View vừa xuất từ công cụ " + text + "]: Hãy kiểm tra trực quan bố trí cốt thép, hình học nhịp/gối và ký hiệu trên ảnh kết hợp dữ liệu JSON để đánh giá hoặc tinh chỉnh nếu cần.",
					ImageBase64 = imageBase
				});
			}
		}
	}

	private void W0WLW9uQrJf(AiChatMessageViewModel? aiChatMessageViewModel_1 = null, string? string_21 = null, List<string>? currentImgs = null)
	{
		List<AiChatMessage> list = new List<AiChatMessage>();
		int num = Math.Max(0, Messages.Count - 60);
		int num2 = 0;
		for (int num3 = Messages.Count - 1; num3 >= num; num3--)
		{
			AiChatMessageViewModel zGiXrVLqY0RqOFHf2kR5 = Messages[num3];
			if (!EdOLWU9A1Pa(zGiXrVLqY0RqOFHf2kR5))
			{
				string text = zNHLWLN0nyv(zGiXrVLqY0RqOFHf2kR5, aiChatMessageViewModel_1, string_21);
				if (!string.IsNullOrWhiteSpace(text))
				{
					if (list.Count > 0 && num2 + text.Length > 180000)
					{
						break;
					}
					List<string> list2;
					if (aiChatMessageViewModel_1 != null && zGiXrVLqY0RqOFHf2kR5 == aiChatMessageViewModel_1 && currentImgs != null && currentImgs.Count > 0)
					{
						list2 = currentImgs;
					}
					else
					{
						list2 = ((!zGiXrVLqY0RqOFHf2kR5.IsUser) ? new List<string>() : zGiXrVLqY0RqOFHf2kR5.PGuLgVB8Xab());
					}
					num2 += text.Length;
					list.Add(new AiChatMessage
					{
						Role = zGiXrVLqY0RqOFHf2kR5.Role,
						Content = text,
						ImageBase64 = ((list2.Count <= 0) ? null : list2[0]),
						ImagesBase64 = ((list2.Count <= 0) ? null : list2)
					});
				}
			}
		}
		for (int num4 = list.Count - 1; num4 >= 0; num4--)
		{
			X6vL5PKBeIp.Add(list[num4]);
		}
	}

	private void HE2LWx347Sx()
	{
		if (X6vL5PKBeIp.Count <= 0)
		{
			W0WLW9uQrJf();
		}
	}

	private void KnlLWmTDtPI(string string_21, string string_22, string string_23 = "", AiToolCall? sourceToolCall = null)
	{
		if (!string.IsNullOrWhiteSpace(string_21))
		{
			oADL5DPYObb = sourceToolCall ?? new AiToolCall
			{
				Id = "call_" + Guid.NewGuid().ToString("N").Substring(0, 12),
				FunctionName = string_21,
				ArgumentsJson = (string_22 ?? "{}")
			};
			AiChatMessageViewModel zGiXrVLqY0RqOFHf2kR5 = x0DL5QhfO5F ?? Messages.LastOrDefault((AiChatMessageViewModel m) => !m.IsUser);
			if (zGiXrVLqY0RqOFHf2kR5 == null)
			{
				zGiXrVLqY0RqOFHf2kR5 = new AiChatMessageViewModel
				{
					Role = "assistant",
					Timestamp = DateTime.Now,
					ModelName = NgYL858nRWJ,
					ModelBadge = cAWLSyM3K7P(NgYL858nRWJ).ToUpperInvariant()
				};
				Messages.Add(zGiXrVLqY0RqOFHf2kR5);
				x0DL5QhfO5F = zGiXrVLqY0RqOFHf2kR5;
			}
			if (!string.IsNullOrWhiteSpace(zGiXrVLqY0RqOFHf2kR5.Content) && (zGiXrVLqY0RqOFHf2kR5.Content.StartsWith("Da phan tich", StringComparison.OrdinalIgnoreCase) || zGiXrVLqY0RqOFHf2kR5.Content.StartsWith("Đã phân tích", StringComparison.OrdinalIgnoreCase) || zGiXrVLqY0RqOFHf2kR5.Content.StartsWith("Đang kết nối", StringComparison.OrdinalIgnoreCase) || zGiXrVLqY0RqOFHf2kR5.Content.StartsWith("Đang đồng bộ", StringComparison.OrdinalIgnoreCase) || zGiXrVLqY0RqOFHf2kR5.Content.StartsWith("Đang kiểm tra", StringComparison.OrdinalIgnoreCase) || zGiXrVLqY0RqOFHf2kR5.Content.StartsWith("Đang trích xuất", StringComparison.OrdinalIgnoreCase) || zGiXrVLqY0RqOFHf2kR5.Content.StartsWith("Đang thực thi", StringComparison.OrdinalIgnoreCase)))
			{
				zGiXrVLqY0RqOFHf2kR5.Content = string.Empty;
			}
			string text = adWLWCocryt(string_21, (!string.IsNullOrWhiteSpace(string_23)) ? string_23 : zGiXrVLqY0RqOFHf2kR5.ActionCardTitle);
			AiActionCardViewModel aiActionCardViewModel2 = new AiActionCardViewModel
			{
				ActionKey = string_21,
				ActionPayload = (string_22 ?? string.Empty),
				Title = text,
				StatusBadge = "⟳ Đang chạy...",
				IsRunning = true,
				IsCompleted = false,
				IsError = false
			};
			zGiXrVLqY0RqOFHf2kR5.ToolSteps.Add(aiActionCardViewModel2);
			zGiXrVLqY0RqOFHf2kR5.ActionKey = string_21;
			zGiXrVLqY0RqOFHf2kR5.ActionPayload = string_22 ?? string.Empty;
			zGiXrVLqY0RqOFHf2kR5.ActionCardStatus = "✓ Hoàn tất";
			zGiXrVLqY0RqOFHf2kR5.IsActionExecuted = true;
			zGiXrVLqY0RqOFHf2kR5.HasActionCard = false;
			ATRL56d8Y8f = aiActionCardViewModel2;
			UHnL80HPBdE.KwFLSjbqwRI(HtAiActionType.ExecuteSkillAction, string_21, string_22 ?? string.Empty);
			XfPL8XyuiuL?.Raise();
			HtAiExternalHandler.kBHLSN84Oyx(unUL8rHoCko);
			prpLWfP6SWp("Đang thực thi: " + text);
			G2uLWX71R4d();
		}
	}

	private void H8CLWjxSSXs(AiChatMessageViewModel? aiChatMessageViewModel_1)
	{
		bool flag = false;
		while (true)
		{
			if (iNPL53DKOqd.Count <= 0)
			{
				if (flag)
				{
					break;
				}
				return;
			}
			AiToolCall kpYvUgL1xlJChwce3FU7 = iNPL53DKOqd.Dequeue();
			if (kpYvUgL1xlJChwce3FU7 == null || string.IsNullOrWhiteSpace(kpYvUgL1xlJChwce3FU7.FunctionName))
			{
				continue;
			}
			AiChatMessageViewModel zGiXrVLqY0RqOFHf2kR5 = qldLWzGTS1y(string.Empty, a6TL5BwUbs8, new List<AiToolCall> { kpYvUgL1xlJChwce3FU7 });
			string text = ((!string.IsNullOrEmpty(zGiXrVLqY0RqOFHf2kR5.ActionKey)) ? zGiXrVLqY0RqOFHf2kR5.ActionKey : kpYvUgL1xlJChwce3FU7.FunctionName);
			string string_ = ((!string.IsNullOrEmpty(zGiXrVLqY0RqOFHf2kR5.ActionPayload)) ? zGiXrVLqY0RqOFHf2kR5.ActionPayload : (kpYvUgL1xlJChwce3FU7.ArgumentsJson ?? "{}"));
			string text2 = HUELWqjAocq(text, string_);
			if (AcBLSznGHwK(text, text2))
			{
				flag = true;
				wgfLWexRrN0(kpYvUgL1xlJChwce3FU7, "Loop guard: lenh '" + text + "' voi cung tham so da duoc thuc thi tren cung trang thai hien tai. Hay phan tich ket qua JSON da co hoac thay doi tham so.");
				continue;
			}
			if (ConfirmBeforeWrite && !EwUL5T0YFc0 && SPGLW13IQLj(text, text2))
			{
				oADL5DPYObb = kpYvUgL1xlJChwce3FU7;
				AiChatMessageViewModel zGiXrVLqY0RqOFHf2kR6 = aiChatMessageViewModel_1 ?? zGiXrVLqY0RqOFHf2kR5;
				if (aiChatMessageViewModel_1 == null)
				{
					Messages.Add(zGiXrVLqY0RqOFHf2kR6);
					x0DL5QhfO5F = zGiXrVLqY0RqOFHf2kR6;
				}
				zGiXrVLqY0RqOFHf2kR6.ActionKey = text;
				zGiXrVLqY0RqOFHf2kR6.ActionPayload = text2;
				zGiXrVLqY0RqOFHf2kR6.ActionCardTitle = ((string.IsNullOrWhiteSpace(zGiXrVLqY0RqOFHf2kR5.ActionCardTitle) || string.Equals(zGiXrVLqY0RqOFHf2kR5.ActionCardTitle, text.Replace("_", " ").ToUpperInvariant(), StringComparison.OrdinalIgnoreCase)) ? adWLWCocryt(text) : zGiXrVLqY0RqOFHf2kR5.ActionCardTitle);
				zGiXrVLqY0RqOFHf2kR6.IsActionExecuted = false;
				MZOLWFR3LAd(zGiXrVLqY0RqOFHf2kR6);
				prpLWfP6SWp("Da lap ke hoach ky thuat - vui long kiem tra va bam Duyet & Thuc hien.");
				G2uLWX71R4d();
			}
			else if (!AutoExecuteActions)
			{
				oADL5DPYObb = kpYvUgL1xlJChwce3FU7;
				AiChatMessageViewModel zGiXrVLqY0RqOFHf2kR7 = aiChatMessageViewModel_1 ?? zGiXrVLqY0RqOFHf2kR5;
				if (aiChatMessageViewModel_1 == null)
				{
					Messages.Add(zGiXrVLqY0RqOFHf2kR7);
					x0DL5QhfO5F = zGiXrVLqY0RqOFHf2kR7;
				}
				zGiXrVLqY0RqOFHf2kR7.ActionKey = text;
				zGiXrVLqY0RqOFHf2kR7.ActionPayload = text2;
				zGiXrVLqY0RqOFHf2kR7.HasActionCard = true;
				zGiXrVLqY0RqOFHf2kR7.IsActionExecuted = false;
				G2uLWX71R4d();
			}
			else
			{
				string string_2 = ((!string.IsNullOrWhiteSpace(zGiXrVLqY0RqOFHf2kR5.ActionCardTitle) && !string.Equals(zGiXrVLqY0RqOFHf2kR5.ActionCardTitle, text.Replace("_", " ").ToUpperInvariant(), StringComparison.OrdinalIgnoreCase)) ? zGiXrVLqY0RqOFHf2kR5.ActionCardTitle : adWLWCocryt(text));
				KnlLWmTDtPI(text, text2, string_2, kpYvUgL1xlJChwce3FU7);
			}
			return;
		}
		if (AutoExecuteActions && BXAL5bpHNqf < 25)
		{
			HqSLWMBqbRU();
			M7WLW3K5ZCf();
		}
	}

	private static string m4ELWNXipDp(string string_21, AiChatMessageViewModel? targetMsg, string? explicitPreviewImagePath = null)
	{
		string text = ((!string.IsNullOrWhiteSpace(explicitPreviewImagePath) && File.Exists(explicitPreviewImagePath)) ? explicitPreviewImagePath : null);
		string text2 = null;
		List<string> list = new List<string>();
		if (!string.IsNullOrWhiteSpace(string_21))
		{
			string[] array = string_21.Replace("\r\n", "\n").Split('\n');
			foreach (string text3 in array)
			{
				string text4 = text3.Trim();
				if (text4.StartsWith("[OUTPUT_IMAGE]:", StringComparison.OrdinalIgnoreCase))
				{
					string text5 = text4.Substring("[OUTPUT_IMAGE]:".Length).Trim();
					if (!string.IsNullOrEmpty(text5) && File.Exists(text5))
					{
						text = text5;
					}
				}
				else if (!text4.StartsWith("[OUTPUT_FILE]:", StringComparison.OrdinalIgnoreCase))
				{
					list.Add(text3);
				}
				else
				{
					string text6 = text4.Substring("[OUTPUT_FILE]:".Length).Trim();
					if (!string.IsNullOrEmpty(text6) && File.Exists(text6))
					{
						text2 = text6;
					}
				}
			}
			if (text == null && text2 == null)
			{
				Match match = Regex.Match(string_21, "([A-Za-z]:\\\\[^\\r\\n\"'<>|?*]+?\\.(?:png|jpg|jpeg|bmp|webp|xlsx|xls|csv|pdf|html|htm|doc|docx|txt|md|e2k|json|dwg|lsp|htpile))", RegexOptions.IgnoreCase);
				if (match.Success)
				{
					string text7 = match.Groups[1].Value.Trim();
					if (File.Exists(text7))
					{
						if (!AiFileAttachmentHelper.GtcLOSdpnpv(Path.GetExtension(text7).ToLowerInvariant()))
						{
							text2 = text7;
						}
						else
						{
							text = text7;
						}
					}
				}
			}
		}
		if (targetMsg != null)
		{
			if (!string.IsNullOrEmpty(text) && File.Exists(text))
			{
				try
				{
					byte[] inArray = File.ReadAllBytes(text);
					targetMsg.AttachedImageBase64 = Convert.ToBase64String(inArray);
					targetMsg.AttachedImageFilePath = text;
				}
				catch
				{
				}
			}
			if (!string.IsNullOrEmpty(text2) && File.Exists(text2))
			{
				try
				{
					FileInfo fileInfo = new FileInfo(text2);
					targetMsg.AttachedFileName = fileInfo.Name;
					targetMsg.AttachedFilePath = text2;
					targetMsg.AttachedFileSizeStr = AiFileAttachmentHelper.yemLOuo6umc(fileInfo.Length);
					targetMsg.AttachedFileTypeBadge = AiFileAttachmentHelper.DNvLOWnbVOI(fileInfo.Extension);
				}
				catch
				{
				}
			}
		}
		string text8 = string.Join("\n", list).Trim();
		if (string.IsNullOrWhiteSpace(text8))
		{
			return (string_21 ?? string.Empty).Trim();
		}
		return text8;
	}

	private static void TqJLWcDeitg(AiChatMessageViewModel? aiChatMessageViewModel_1, string? string_21)
	{
		if (aiChatMessageViewModel_1 == null)
		{
			return;
		}
		if (!string.IsNullOrWhiteSpace(string_21))
		{
			int num = string_21.IndexOf("\ud83d\udcca THẨM ĐỊNH KỸ THUẬT KẾT CẤU DẦM", StringComparison.OrdinalIgnoreCase);
			if (num < 0)
			{
				num = string_21.IndexOf("\ud83d\udcca THẨM ĐỊNH KỸ THUẬT KẾT CẤU CỘT", StringComparison.OrdinalIgnoreCase);
			}
			if (num < 0)
			{
				num = string_21.IndexOf("\ud83d\udcca THẨM ĐỊNH KỸ THUẬT KẾT CẤU MÓNG", StringComparison.OrdinalIgnoreCase);
			}
			if (num < 0)
			{
				num = string_21.IndexOf("THẨM ĐỊNH KỸ THUẬT KẾT CẤU CỘT", StringComparison.OrdinalIgnoreCase);
			}
			if (num < 0)
			{
				num = string_21.IndexOf("THẨM ĐỊNH KỸ THUẬT KẾT CẤU DẦM", StringComparison.OrdinalIgnoreCase);
			}
			if (num < 0)
			{
				num = string_21.IndexOf("THẨM ĐỊNH KỸ THUẬT KẾT CẤU MÓNG", StringComparison.OrdinalIgnoreCase);
			}
			if (num >= 0)
			{
				string text = string_21.Substring(num).Trim();
				if (string.IsNullOrWhiteSpace(aiChatMessageViewModel_1.Content))
				{
					aiChatMessageViewModel_1.Content = text;
				}
				else if (aiChatMessageViewModel_1.Content.IndexOf("THẨM ĐỊNH KỸ THUẬT KẾT CẤU", StringComparison.OrdinalIgnoreCase) < 0)
				{
					aiChatMessageViewModel_1.Content = aiChatMessageViewModel_1.Content.TrimEnd() + "\n\n" + text;
				}
			}
		}
		if (aiChatMessageViewModel_1.ToolSteps.Count <= 1)
		{
			return;
		}
		string text2 = $"✓ Đã hoàn tất quy trình tự động ({aiChatMessageViewModel_1.ToolSteps.Count}/{aiChatMessageViewModel_1.ToolSteps.Count} bước).";
		if (!string.IsNullOrWhiteSpace(aiChatMessageViewModel_1.Content))
		{
			if (aiChatMessageViewModel_1.Content.IndexOf("Đã hoàn tất quy trình", StringComparison.OrdinalIgnoreCase) < 0)
			{
				aiChatMessageViewModel_1.Content = aiChatMessageViewModel_1.Content.TrimEnd() + "\n\n" + text2;
			}
		}
		else
		{
			aiChatMessageViewModel_1.Content = text2;
		}
	}

	public void gLXLWTu8nMl(string string_21)
	{
		if (string.IsNullOrWhiteSpace(string_21))
		{
			return;
		}
		HtAiExecutionEnvelope htAiExecutionEnvelope = HtAiExecutionEnvelope.Unpack(string_21);
		AiChatMessageViewModel zGiXrVLqY0RqOFHf2kR5 = x0DL5QhfO5F ?? Messages.LastOrDefault((AiChatMessageViewModel m) => !m.IsUser);
		string text = m4ELWNXipDp(htAiExecutionEnvelope.DisplayMessage, zGiXrVLqY0RqOFHf2kR5, htAiExecutionEnvelope.PreviewImagePath);
		bool flag = !htAiExecutionEnvelope.Success;
		AiToolCall kpYvUgL1xlJChwce3FU7 = oADL5DPYObb;
		oADL5DPYObb = null;
		object obj;
		if (!string.IsNullOrWhiteSpace(htAiExecutionEnvelope.ActionKey))
		{
			obj = htAiExecutionEnvelope.ActionKey;
		}
		else
		{
			AiActionCardViewModel? aTRL56d8Y8f = ATRL56d8Y8f;
			if (aTRL56d8Y8f == null)
			{
				obj = null;
			}
			else
			{
				obj = aTRL56d8Y8f.ActionKey;
				if (obj != null)
				{
					goto IL_0067;
				}
			}
			if (kpYvUgL1xlJChwce3FU7 == null)
			{
				obj = null;
			}
			else
			{
				obj = kpYvUgL1xlJChwce3FU7.FunctionName;
				if (obj != null)
				{
					goto IL_0067;
				}
			}
			if (zGiXrVLqY0RqOFHf2kR5 != null)
			{
				obj = zGiXrVLqY0RqOFHf2kR5.ActionKey;
				if (obj != null)
				{
					goto IL_0067;
				}
			}
			else
			{
				obj = null;
			}
			obj = string.Empty;
		}
		goto IL_0067;
		IL_0092:
		object obj2;
		string text2 = (string)obj2;
		string text3;
		if (!string.IsNullOrEmpty(text3))
		{
			PdpL5Zy1dIj.Add(OGBLSdluxHP(text3, text2));
			b8CLWV1Ujxb(text3, text2, flag);
			jbgLWsx2JQw(text3, text2, htAiExecutionEnvelope.FullJsonForLlm);
		}
		if (ATRL56d8Y8f != null)
		{
			ATRL56d8Y8f.IsRunning = false;
			ATRL56d8Y8f.IsError = flag;
			ATRL56d8Y8f.IsCompleted = !flag;
			ATRL56d8Y8f.StatusBadge = ((!flag) ? "✓ Hoàn tất" : "✕ Lỗi");
			ATRL56d8Y8f.ResultSummary = text;
			ATRL56d8Y8f = null;
		}
		else if (zGiXrVLqY0RqOFHf2kR5 != null && zGiXrVLqY0RqOFHf2kR5.ToolSteps.Count > 0)
		{
			AiActionCardViewModel aiActionCardViewModel2 = zGiXrVLqY0RqOFHf2kR5.ToolSteps[zGiXrVLqY0RqOFHf2kR5.ToolSteps.Count - 1];
			aiActionCardViewModel2.IsRunning = false;
			aiActionCardViewModel2.IsError = flag;
			aiActionCardViewModel2.IsCompleted = !flag;
			aiActionCardViewModel2.StatusBadge = (flag ? "✕ Lỗi" : "✓ Hoàn tất");
			aiActionCardViewModel2.ResultSummary = text;
		}
		else if (zGiXrVLqY0RqOFHf2kR5 != null && zGiXrVLqY0RqOFHf2kR5.HasActionCard)
		{
			zGiXrVLqY0RqOFHf2kR5.ActionResultSummary = text;
			zGiXrVLqY0RqOFHf2kR5.ActionCardStatus = (flag ? "✕ Lỗi" : "✓ Hoàn tất");
			zGiXrVLqY0RqOFHf2kR5.IsActionExecuted = true;
		}
		else
		{
			AiChatMessageViewModel zGiXrVLqY0RqOFHf2kR6 = new AiChatMessageViewModel
			{
				Role = "assistant",
				Content = text,
				Timestamp = DateTime.Now,
				ModelName = NgYL858nRWJ,
				ModelBadge = cAWLSyM3K7P(NgYL858nRWJ).ToUpperInvariant(),
				ActionCardStatus = (flag ? "✕ Lỗi" : "✓ Hoàn tất")
			};
			m4ELWNXipDp(htAiExecutionEnvelope.DisplayMessage, zGiXrVLqY0RqOFHf2kR6, htAiExecutionEnvelope.PreviewImagePath);
			Messages.Add(zGiXrVLqY0RqOFHf2kR6);
			zGiXrVLqY0RqOFHf2kR5 = zGiXrVLqY0RqOFHf2kR6;
		}
		HE2LWx347Sx();
		string content = ((!string.IsNullOrWhiteSpace(htAiExecutionEnvelope.FullJsonForLlm)) ? htAiExecutionEnvelope.FullJsonForLlm : text);
		List<AiChatMessage> x6vL5PKBeIp = X6vL5PKBeIp;
		AiChatMessage aiChatMessage = new AiChatMessage
		{
			Role = "tool",
			ToolCallId = kpYvUgL1xlJChwce3FU7?.Id
		};
		object obj3;
		if (kpYvUgL1xlJChwce3FU7 != null)
		{
			obj3 = kpYvUgL1xlJChwce3FU7.FunctionName;
			if (obj3 != null)
			{
				goto IL_0154;
			}
		}
		else
		{
			obj3 = null;
		}
		obj3 = text3;
		goto IL_0154;
		IL_0067:
		text3 = (string)obj;
		AiActionCardViewModel? aTRL56d8Y8f2 = ATRL56d8Y8f;
		if (aTRL56d8Y8f2 == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = aTRL56d8Y8f2.ActionPayload;
			if (obj2 != null)
			{
				goto IL_0092;
			}
		}
		if (kpYvUgL1xlJChwce3FU7 == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
			if (obj2 != null)
			{
				goto IL_0092;
			}
		}
		if (zGiXrVLqY0RqOFHf2kR5 != null)
		{
			obj2 = zGiXrVLqY0RqOFHf2kR5.ActionPayload;
			if (obj2 != null)
			{
				goto IL_0092;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = "{}";
		goto IL_0092;
		IL_0154:
		aiChatMessage.ToolName = (string?)obj3;
		aiChatMessage.Content = content;
		x6vL5PKBeIp.Add(aiChatMessage);
		string text4 = ((!string.IsNullOrWhiteSpace(htAiExecutionEnvelope.PreviewImagePath) && File.Exists(htAiExecutionEnvelope.PreviewImagePath)) ? htAiExecutionEnvelope.PreviewImagePath : null);
		if (text4 == null && !string.IsNullOrWhiteSpace(htAiExecutionEnvelope.DisplayMessage) && htAiExecutionEnvelope.DisplayMessage.IndexOf("[OUTPUT_IMAGE]:", StringComparison.OrdinalIgnoreCase) >= 0 && !string.IsNullOrWhiteSpace(zGiXrVLqY0RqOFHf2kR5?.AttachedImageFilePath) && File.Exists(zGiXrVLqY0RqOFHf2kR5.AttachedImageFilePath))
		{
			text4 = zGiXrVLqY0RqOFHf2kR5.AttachedImageFilePath;
		}
		if (!string.IsNullOrEmpty(text4) && xVyLWn4CkVJ(NgYL858nRWJ))
		{
			try
			{
				byte[] inArray = File.ReadAllBytes(text4);
				v3aL5GKZIBA = Convert.ToBase64String(inArray);
				indL5hgYOX0 = text3;
			}
			catch
			{
			}
		}
		G2uLWX71R4d();
		if (!flag)
		{
			if (!AutoExecuteActions || iNPL53DKOqd.Count <= 0)
			{
				if (AutoExecuteActions && BXAL5bpHNqf < 25)
				{
					HqSLWMBqbRU();
					M7WLW3K5ZCf(text);
				}
				else
				{
					TqJLWcDeitg(zGiXrVLqY0RqOFHf2kR5, text);
					G2uLWX71R4d();
				}
			}
			else
			{
				H8CLWjxSSXs(zGiXrVLqY0RqOFHf2kR5);
			}
		}
		else
		{
			a7OLWlrl8OJ("Buoc truoc (" + text3 + ") bao loi nen tam dung cac lenh phu thuoc trong batch de AI tu dieu chinh tham so.");
			if (AutoExecuteActions && BXAL5bpHNqf < 25)
			{
				M7WLW3K5ZCf(text);
			}
		}
	}

	private async Task M7WLW3K5ZCf(string? latestDisplayResult = null)
	{
		BXAL5bpHNqf++;
		IsBusy = true;
		string value = cAWLSyM3K7P(NgYL858nRWJ);
		ThinkingProgressText = $"Dang suy luan & thuc hien buoc tiep theo ({BXAL5bpHNqf}/{25} • {value})...";
		try
		{
			string string_ = TY1LWdR6LKe();
			JArray jArray = KXBLWHlXwBq();
			HE2LWx347Sx();
			AiChatClient aiChatClient = lf8L82SNYSI;
			List<AiChatMessage> x6vL5PKBeIp = X6vL5PKBeIp;
			JArray customToolsPayload = jArray;
			AiChatResponse aiChatResponse2 = await aiChatClient.pPFL1k8Zcs5(string_, x6vL5PKBeIp, default, bool_1: false, customToolsPayload);
			if (aiChatResponse2.Success)
			{
				string string_2 = aiChatResponse2.Content ?? string.Empty;
				AiChatMessageViewModel zGiXrVLqY0RqOFHf2kR5 = zZ7LWt8Gvgm(string_2, a6TL5BwUbs8, aiChatResponse2.ToolCalls, aiChatResponse2.ReasoningContent);
				List<AiToolCall> list = MumLWitDUhL(aiChatResponse2.ToolCalls, string_2, zGiXrVLqY0RqOFHf2kR5);
				if (x0DL5QhfO5F != null && !string.IsNullOrWhiteSpace(aiChatResponse2.ReasoningContent))
				{
					string text = aiChatResponse2.ReasoningContent.Trim();
					if (!string.IsNullOrWhiteSpace(x0DL5QhfO5F.ReasoningContent))
					{
						if (x0DL5QhfO5F.ReasoningContent.IndexOf(text, StringComparison.OrdinalIgnoreCase) < 0)
						{
							x0DL5QhfO5F.ReasoningContent = x0DL5QhfO5F.ReasoningContent.TrimEnd() + $"\n\n--- [Bước suy luận {BXAL5bpHNqf + 1}] ---\n" + text;
						}
					}
					else
					{
						x0DL5QhfO5F.ReasoningContent = text;
					}
					x0DL5QhfO5F.IsThinkingExpanded = true;
				}
				string text2 = string.Empty;
				if (!string.IsNullOrWhiteSpace(zGiXrVLqY0RqOFHf2kR5.Content) && !zGiXrVLqY0RqOFHf2kR5.Content.StartsWith("Đang kết nối", StringComparison.OrdinalIgnoreCase) && !zGiXrVLqY0RqOFHf2kR5.Content.StartsWith("Da phan tich", StringComparison.OrdinalIgnoreCase) && !zGiXrVLqY0RqOFHf2kR5.Content.StartsWith("Đã phân tích", StringComparison.OrdinalIgnoreCase) && !zGiXrVLqY0RqOFHf2kR5.Content.StartsWith("Đang trích xuất", StringComparison.OrdinalIgnoreCase) && zGiXrVLqY0RqOFHf2kR5.Content.IndexOf("Model AI trả về phản hồi rỗng", StringComparison.OrdinalIgnoreCase) < 0 && zGiXrVLqY0RqOFHf2kR5.Content.IndexOf("Model AI Cloud trả về phản hồi rỗng", StringComparison.OrdinalIgnoreCase) < 0)
				{
					text2 = zGiXrVLqY0RqOFHf2kR5.Content.Trim();
					int num = text2.IndexOf("> Chưa có lệnh nào được thực thi", StringComparison.OrdinalIgnoreCase);
					if (num >= 0)
					{
						text2 = text2.Substring(0, num).Trim();
					}
					if (x0DL5QhfO5F != null && !string.IsNullOrWhiteSpace(text2))
					{
						x0DL5QhfO5F.Content = text2;
					}
				}
				if (list.Count <= 0)
				{
					if (!string.IsNullOrWhiteSpace(text2))
					{
						X6vL5PKBeIp.Add(new AiChatMessage
						{
							Role = "assistant",
							Content = text2,
							ReasoningContent = aiChatResponse2.ReasoningContent
						});
					}
					TqJLWcDeitg(x0DL5QhfO5F, latestDisplayResult);
					G2uLWX71R4d();
					return;
				}
				X6vL5PKBeIp.Add(new AiChatMessage
				{
					Role = "assistant",
					Content = text2,
					ReasoningContent = aiChatResponse2.ReasoningContent,
					ToolCalls = list
				});
				foreach (AiToolCall item in list)
				{
					iNPL53DKOqd.Enqueue(item);
				}
				H8CLWjxSSXs(x0DL5QhfO5F);
			}
			else
			{
				string text3 = aiChatResponse2.ErrorMessage ?? "Loi ket noi AI Server o buoc tiep theo.";
				if (x0DL5QhfO5F != null)
				{
					x0DL5QhfO5F.Content = ((!string.IsNullOrWhiteSpace(x0DL5QhfO5F.Content)) ? (x0DL5QhfO5F.Content.TrimEnd() + "\n\n" + text3) : text3);
				}
				prpLWfP6SWp(text3);
			}
		}
		catch (Exception ex)
		{
			prpLWfP6SWp("Loi buoc tiep theo: " + ex.Message);
		}
		finally
		{
			IsBusy = false;
			G2uLWX71R4d();
		}
	}

	public void cDHLWZJclJk()
	{
		UHnL80HPBdE.KwFLSjbqwRI(HtAiActionType.CaptureViewport);
		XfPL8XyuiuL.Raise();
		HtAiExternalHandler.kBHLSN84Oyx(unUL8rHoCko);
	}

	public void mbPLWPOjNgU()
	{
		UHnL80HPBdE.KwFLSjbqwRI(HtAiActionType.PickElement);
		XfPL8XyuiuL.Raise();
		HtAiExternalHandler.kBHLSN84Oyx(unUL8rHoCko);
	}

	public void NNbLWRRi7qn()
	{
		UHnL80HPBdE.KwFLSjbqwRI(HtAiActionType.RefreshScope);
		XfPL8XyuiuL.Raise();
		HtAiExternalHandler.kBHLSN84Oyx(unUL8rHoCko);
	}

	public void jccLWJh3aUO(int int_7)
	{
		SelectedNavTabIndex = int_7;
	}

	public void Bs0LWDgGFYQ()
	{
		G2uLWX71R4d();
		Messages.Clear();
		CurrentSession = new AiChatSession();
		mOSLSO9Oplh(bool_6: true);
		m3cLSaoQILV(bool_6: true);
		PromptText = string.Empty;
		tF1L8sDfebb();
		SelectedNavTabIndex = 0;
		prpLWfP6SWp("Da tao cuoc tro chuyen moi (+)");
	}

	public void MB5LWbmku7y()
	{
		Sessions.Clear();
		List<AiChatSession> list = AiChatHistoryStore.Instance.mQ3LOjOHGuV();
		string text = y4FL8Y4DpVe;
		object obj;
		if (text != null)
		{
			obj = text.Trim();
			if (obj != null)
			{
				goto IL_002c;
			}
		}
		else
		{
			obj = null;
		}
		obj = string.Empty;
		goto IL_002c;
		IL_002c:
		string value = (string)obj;
		foreach (AiChatSession item in list)
		{
			if (string.IsNullOrEmpty(value) || item.Title.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0)
			{
				Sessions.Add(item);
			}
		}
	}

	private void OGeLWvFZnyq()
	{
		MB5LWbmku7y();
	}

	public void XOSLWBiIrly(AiChatSession aiChatSession_1)
	{
		if (aiChatSession_1 == null)
		{
			return;
		}
		G2uLWX71R4d();
		CurrentSession = aiChatSession_1;
		Messages.Clear();
		foreach (AiStoredChatMessage message in aiChatSession_1.Messages)
		{
			AiChatMessageViewModel zGiXrVLqY0RqOFHf2kR5 = new AiChatMessageViewModel
			{
				Role = message.Role,
				Content = message.Content,
				Timestamp = message.Timestamp,
				HasActionCard = message.HasActionCard,
				ActionCardTitle = message.ActionCardTitle,
				ActionCardStatus = message.ActionCardStatus,
				ActionResultSummary = (message.ActionResultSummary ?? string.Empty),
				PrimaryActionText = message.PrimaryActionText,
				SecondaryActionText = message.SecondaryActionText,
				ActionKey = message.ActionKey,
				SecondaryActionKey = message.SecondaryActionKey,
				ActionPayload = message.ActionPayload,
				IsActionExecuted = message.IsActionExecuted,
				ModelName = message.ModelName,
				ModelBadge = message.ModelBadge,
				ReasoningContent = message.ReasoningContent,
				AttachedFileName = message.AttachedFileName,
				AttachedFilePath = message.AttachedFilePath,
				AttachedFileSizeStr = message.AttachedFileSizeStr,
				AttachedFileTypeBadge = ((!string.IsNullOrEmpty(message.AttachedFileTypeBadge)) ? message.AttachedFileTypeBadge : "FILE")
			};
			if (message.ImagesBase64 != null && message.ImagesBase64.Count > 0)
			{
				zGiXrVLqY0RqOFHf2kR5.gYCLqzvBUmB(message.ImagesBase64, message.ImageLabels, message.AttachedImageFilePath);
			}
			else if (!string.IsNullOrWhiteSpace(message.AttachedImageBase64))
			{
				zGiXrVLqY0RqOFHf2kR5.AttachedImageBase64 = message.AttachedImageBase64;
				zGiXrVLqY0RqOFHf2kR5.AttachedImageFilePath = message.AttachedImageFilePath;
			}
			if (message.ToolSteps != null && message.ToolSteps.Count > 0)
			{
				foreach (AiActionCardData toolStep in message.ToolSteps)
				{
					if (toolStep != null)
					{
						zGiXrVLqY0RqOFHf2kR5.ToolSteps.Add(new AiActionCardViewModel
						{
							ActionKey = (toolStep.ActionKey ?? string.Empty),
							ActionPayload = (toolStep.ActionPayload ?? string.Empty),
							Title = (toolStep.Title ?? string.Empty),
							StatusBadge = ((!string.IsNullOrEmpty(toolStep.StatusBadge)) ? toolStep.StatusBadge : ((!toolStep.IsError) ? "✓ Hoàn tất" : "✕ Lỗi")),
							ResultSummary = (toolStep.ResultSummary ?? string.Empty),
							IsRunning = false,
							IsCompleted = (toolStep.IsCompleted || !toolStep.IsError),
							IsError = toolStep.IsError
						});
					}
				}
			}
			if (zGiXrVLqY0RqOFHf2kR5.HasActionCard && !zGiXrVLqY0RqOFHf2kR5.IsActionExecuted && !string.IsNullOrEmpty(zGiXrVLqY0RqOFHf2kR5.ActionKey))
			{
				e3IL5jBtQm0.Add(zGiXrVLqY0RqOFHf2kR5);
				SgAL5N5d0au[zGiXrVLqY0RqOFHf2kR5] = zGiXrVLqY0RqOFHf2kR5.ActionCardTitle ?? string.Empty;
			}
			Messages.Add(zGiXrVLqY0RqOFHf2kR5);
		}
		if (Messages.Count == 0)
		{
			tF1L8sDfebb();
		}
		SelectedNavTabIndex = 0;
		prpLWfP6SWp("Da tai cuoc tro chuyen: " + aiChatSession_1.Title);
	}

	public void uItLWGlXU8I(AiChatSession aiChatSession_1)
	{
		if (aiChatSession_1 != null)
		{
			AiChatHistoryStore.Instance.HY2LOcA9iTb(aiChatSession_1.Id);
			Sessions.Remove(aiChatSession_1);
			if (CurrentSession.Id == aiChatSession_1.Id)
			{
				Bs0LWDgGFYQ();
			}
			prpLWfP6SWp("Da xoa cuoc tro chuyen khoi Lich su.");
		}
	}

	public void UecLWhTdB27()
	{
		if (Sessions.Count != 0 && MessageBox.Show("Bạn có chắc chắn muốn xóa toàn bộ lịch sử các cuộc trò chuyện không?\nThao tác này không thể hoàn tác.", "Xác nhận xóa tất cả lịch sử", MessageBoxButton.YesNo, MessageBoxImage.Exclamation) == MessageBoxResult.Yes)
		{
			AiChatHistoryStore.Instance.ANyLOT65OBl();
			Sessions.Clear();
			Bs0LWDgGFYQ();
			prpLWfP6SWp("Da xoa toan bo lich su tro chuyen.");
		}
	}

	public void GRGLWwgg2SY()
	{
		SavedPrompts.Clear();
		foreach (AiSavedPrompt item in AiChatHistoryStore.Instance.Xn2LOZxZ2JZ())
		{
			SavedPrompts.Add(item);
		}
		DiscoverPrompts.Clear();
		foreach (AiSavedPrompt item2 in AiChatHistoryStore.Instance.UY7LOJIqhsk())
		{
			DiscoverPrompts.Add(item2);
		}
	}

	public void KAWLWQpJZic(AiSavedPrompt aiSavedPrompt_0)
	{
		if (aiSavedPrompt_0 != null && !string.IsNullOrWhiteSpace(aiSavedPrompt_0.PromptText))
		{
			PromptText = aiSavedPrompt_0.PromptText;
			SelectedNavTabIndex = 0;
			prpLWfP6SWp("Da nap Prompt vao o nhap: " + aiSavedPrompt_0.Title);
		}
	}

	public void AJZLW6RqhW6(AiSavedPrompt aiSavedPrompt_0)
	{
		if (aiSavedPrompt_0 != null)
		{
			AiChatHistoryStore.Instance.d6eLORZQRwa(aiSavedPrompt_0.Id);
			SavedPrompts.Remove(aiSavedPrompt_0);
			prpLWfP6SWp("Da xoa Prompt khoi Thu vien.");
		}
	}

	public void MY7LWrC8aoF(string string_21)
	{
		if (string.IsNullOrWhiteSpace(string_21))
		{
			return;
		}
		string string_22 = ((string_21.Length > 35) ? (string_21.Substring(0, 35) + "...") : string_21);
		AiChatHistoryStore instance = AiChatHistoryStore.Instance;
		AiSkillInfo? selectedModule = SelectedModule;
		object obj;
		if (selectedModule == null)
		{
			obj = null;
		}
		else
		{
			obj = selectedModule.DisplayName;
			if (obj != null)
			{
				goto IL_002d;
			}
		}
		obj = "Ket cau";
		goto IL_002d;
		IL_002d:
		instance.Y7LLOPC2o1H(string_22, string_21, (string)obj);
		GRGLWwgg2SY();
		prpLWfP6SWp("Da luu Prompt vao Thu vien!");
	}

	public void G2uLWX71R4d()
	{
		if (Messages.Count == 0 || !Messages.Any((AiChatMessageViewModel m) => m.IsUser))
		{
			return;
		}
		AiChatMessageViewModel zGiXrVLqY0RqOFHf2kR5 = Messages.FirstOrDefault((AiChatMessageViewModel m) => m.IsUser);
		if (zGiXrVLqY0RqOFHf2kR5 != null && (string.IsNullOrEmpty(CurrentSession.Title) || CurrentSession.Title == "Cuoc tro chuyen moi"))
		{
			string text = zGiXrVLqY0RqOFHf2kR5.Content.Trim();
			CurrentSession.Title = ((text.Length <= 40) ? text : (text.Substring(0, 40) + "..."));
		}
		CurrentSession.Messages.Clear();
		foreach (AiChatMessageViewModel message in Messages)
		{
			List<AiActionCardData> list = new List<AiActionCardData>();
			if (message.ToolSteps != null && message.ToolSteps.Count > 0)
			{
				foreach (AiActionCardViewModel toolStep in message.ToolSteps)
				{
					if (toolStep != null)
					{
						list.Add(new AiActionCardData
						{
							ActionKey = (toolStep.ActionKey ?? string.Empty),
							ActionPayload = (toolStep.ActionPayload ?? string.Empty),
							Title = (toolStep.Title ?? string.Empty),
							StatusBadge = (toolStep.IsRunning ? "✓ Hoàn tất" : (toolStep.StatusBadge ?? string.Empty)),
							ResultSummary = (toolStep.ResultSummary ?? string.Empty),
							IsCompleted = (toolStep.IsCompleted || toolStep.IsRunning),
							IsError = toolStep.IsError
						});
					}
				}
			}
			CurrentSession.Messages.Add(new AiStoredChatMessage
			{
				Role = message.Role,
				Content = message.Content,
				Timestamp = message.Timestamp,
				HasActionCard = message.HasActionCard,
				ActionCardTitle = message.ActionCardTitle,
				ActionCardStatus = message.ActionCardStatus,
				ActionResultSummary = message.ActionResultSummary,
				PrimaryActionText = message.PrimaryActionText,
				SecondaryActionText = message.SecondaryActionText,
				ActionKey = message.ActionKey,
				SecondaryActionKey = message.SecondaryActionKey,
				ActionPayload = message.ActionPayload,
				IsActionExecuted = message.IsActionExecuted,
				ModelName = message.ModelName,
				ModelBadge = message.ModelBadge,
				ReasoningContent = message.ReasoningContent,
				AttachedImageBase64 = message.AttachedImageBase64,
				AttachedImageFilePath = message.AttachedImageFilePath,
				ImagesBase64 = message.PGuLgVB8Xab(),
				ImageLabels = message.AttachedImageItems.Select((AiImageAttachment x) => x.Label ?? string.Empty).ToList(),
				AttachedFileName = message.AttachedFileName,
				AttachedFilePath = message.AttachedFilePath,
				AttachedFileSizeStr = message.AttachedFileSizeStr,
				AttachedFileTypeBadge = message.AttachedFileTypeBadge,
				ToolSteps = list
			});
		}
		AiChatHistoryStore.Instance.GT9LONYKHrF(CurrentSession);
	}

	public void HOfLW0ImI0k()
	{
		if (SelectedNavTabIndex != 3)
		{
			SelectedNavTabIndex = 3;
		}
		else
		{
			SelectedNavTabIndex = 0;
		}
	}

	public void HTCLW21O8w6()
	{
		IsMcpActive = !IsMcpActive;
		if (IsMcpActive)
		{
			McpStatusText = "MCP Server: Port 7777 (San sang)";
			prpLWfP6SWp("MCP Server dang hoat dong tren port 7777.");
		}
		else
		{
			McpStatusText = "MCP Server: Da tam dung";
			prpLWfP6SWp("MCP Server da tam dung.");
		}
	}

	public void prpLWfP6SWp(string string_21)
	{
		StatusNotification = string_21;
	}

	private void MDmLWI96y5s(ref string string_21, string string_22)
	{
		if (!string.IsNullOrWhiteSpace(string_22) && string_22.StartsWith("sk-or-v1-", StringComparison.OrdinalIgnoreCase))
		{
			if (E6dL8WLOJCw != 0)
			{
				E6dL8WLOJCw = 0;
				W9hL8HFXP4X("SelectedProviderIndex");
			}
			if (string.IsNullOrWhiteSpace(string_21) || string_21.IndexOf("openrouter.ai", StringComparison.OrdinalIgnoreCase) < 0)
			{
				ServerUrl = "https://openrouter.ai/api/v1";
				string_21 = ServerUrl;
			}
			string text = AiChatClient.zSvL1uOL9kW(ModelName, string_21);
			if (!string.Equals(text, ModelName, StringComparison.Ordinal))
			{
				ModelName = text;
			}
		}
	}

	public async Task YdHLWy0GLau()
	{
		string targetUrl = (ServerUrl ?? string.Empty).Trim();
		string text = (ApiKey ?? string.Empty).Trim();
		MDmLWI96y5s(ref targetUrl, text);
		prpLWfP6SWp("Dang kiem tra ket noi toi: " + targetUrl + "...");
		lf8L82SNYSI.BaseUrl = targetUrl;
		lf8L82SNYSI.ApiKey = text;
		lf8L82SNYSI.ModelName = ModelName;
		AiModelListResult aiModelListResult = await lf8L82SNYSI.R4oL1ScVXY0();
		prpLWfP6SWp(aiModelListResult.Message);
		if (!aiModelListResult.Success)
		{
			return;
		}
		if (aiModelListResult.Models != null && aiModelListResult.Models.Count > 0)
		{
			AvailableModels.Clear();
			bool flag = targetUrl.IndexOf("openrouter.ai", StringComparison.OrdinalIgnoreCase) >= 0;
			HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			if (flag)
			{
				string[] vQHL5X5vtXO = VQHL5X5vtXO;
				foreach (string item in vQHL5X5vtXO)
				{
					AvailableModels.Add(item);
					hashSet.Add(item);
				}
			}
			foreach (string model in aiModelListResult.Models)
			{
				string text2 = model.ToLowerInvariant();
				if (!text2.Contains("embed") && !text2.Contains("bge-") && !text2.Contains("nomic-embed") && hashSet.Add(model))
				{
					AvailableModels.Add(model);
				}
			}
			if (AvailableModels.Count > 0 && !hashSet.Contains(ModelName))
			{
				string modelName = AvailableModels.FirstOrDefault((string x) => x.Equals("google/gemini-2.5-flash", StringComparison.OrdinalIgnoreCase)) ?? AvailableModels.FirstOrDefault((string x) => x.Equals("openai/gpt-4o-mini", StringComparison.OrdinalIgnoreCase)) ?? AvailableModels.FirstOrDefault((string x) => x.Equals("gpt-4o-mini", StringComparison.OrdinalIgnoreCase)) ?? AvailableModels.FirstOrDefault((string x) => x.ToLowerInvariant().Contains("gpt-4o")) ?? AvailableModels.FirstOrDefault((string x) => x.ToLowerInvariant().Contains("chat")) ?? AvailableModels.FirstOrDefault((string x) => x.ToLowerInvariant().Contains("flash")) ?? AvailableModels[0];
				ModelName = modelName;
			}
		}
		aoILS5REcnA();
	}

	public async Task OsXLWS4sWgC()
	{
		string targetUrl = (ServerUrl ?? string.Empty).Trim();
		string text = (ApiKey ?? string.Empty).Trim();
		MDmLWI96y5s(ref targetUrl, text);
		if (!string.IsNullOrWhiteSpace(text))
		{
			prpLWfP6SWp("Dang quet danh sach Models tu Server...");
			lf8L82SNYSI.BaseUrl = targetUrl;
			lf8L82SNYSI.ApiKey = text;
			List<string> list = await lf8L82SNYSI.n5UL18I9cHV();
			if (list == null || list.Count <= 0)
			{
				prpLWfP6SWp("Khong tim thay models nao tren Server (" + ServerUrl + ").");
				return;
			}
			AvailableModels.Clear();
			bool flag = targetUrl.IndexOf("openrouter.ai", StringComparison.OrdinalIgnoreCase) >= 0;
			HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			List<string> list2 = new List<string>();
			List<string> list3 = new List<string>();
			if (flag)
			{
				string[] vQHL5X5vtXO = VQHL5X5vtXO;
				foreach (string item in vQHL5X5vtXO)
				{
					if (hashSet.Add(item))
					{
						list2.Add(item);
					}
				}
			}
			foreach (string item2 in list)
			{
				string text2 = item2.ToLowerInvariant();
				if (text2.Contains("embed") || text2.Contains("bge-") || text2.Contains("nomic-embed"))
				{
					if (hashSet.Add(item2))
					{
						list3.Add(item2);
					}
				}
				else if (hashSet.Add(item2))
				{
					list2.Add(item2);
				}
			}
			foreach (string item3 in list2)
			{
				AvailableModels.Add(item3);
			}
			foreach (string item4 in list3)
			{
				AvailableModels.Add(item4);
			}
			if (list2.Count <= 0)
			{
				if (string.IsNullOrEmpty(ModelName) && list.Count > 0)
				{
					ModelName = list[0];
				}
				prpLWfP6SWp("Da tim thay " + list.Count + " models tren Server.");
				return;
			}
			string text3 = (ModelName ?? string.Empty).ToLowerInvariant();
			if (!list2.Any((string string_21) => string_21.Equals(ModelName, StringComparison.OrdinalIgnoreCase)) || text3.Contains("embed"))
			{
				string modelName = (flag ? (list2.FirstOrDefault((string x) => x.Equals("google/gemini-2.5-flash", StringComparison.OrdinalIgnoreCase)) ?? list2[0]) : (list2.FirstOrDefault((string x) => x.Equals("gemini-2.5-flash", StringComparison.OrdinalIgnoreCase)) ?? list2.FirstOrDefault((string x) => x.ToLowerInvariant().Contains("flash")) ?? list2.FirstOrDefault((string x) => x.ToLowerInvariant().Contains("gpt-4o")) ?? list2[0]));
				ModelName = modelName;
			}
			prpLWfP6SWp("Da tim thay " + list2.Count + " model Chat (" + list.Count + " tong cong). San sang trong menu!");
		}
		else
		{
			prpLWfP6SWp("Vui long nhap API Key truoc khi quet danh sach Model Cloud!");
		}
	}

	private static bool I6WLWWWyYOL(string? string_21)
	{
		if (!string.IsNullOrWhiteSpace(string_21))
		{
			string text = nFgL8UMykm7(string_21.Trim().ToLowerInvariant());
			if (text.Length == 0 || text.Length > 36)
			{
				return false;
			}
			if (!text.Contains("khong") && !text.Contains("ko ") && !text.Contains("huy") && !text.Contains("bo qua") && !text.Contains("doi ") && !text.Contains("sua ") && !text.Contains("chinh ") && !text.Contains("nhung") && !text.Contains("giam ") && !text.Contains("tang ") && !text.Contains("?"))
			{
				if (Regex.IsMatch(text, "\\b\\d{1,2}\\s*(?:d|phi|t)\\s*\\d{2}\\b") || Regex.IsMatch(text, "\\b\\d{3}\\s*x\\s*\\d{3}\\b"))
				{
					return false;
				}
				switch (text)
				{
				case "ok":
				case "oke":
				case "okay":
				case "duyet":
				case "dong y":
				case "thuc hien":
				case "trien khai":
				case "ap dung":
					return true;
				default:
					if (!text.StartsWith("ok ") && !text.StartsWith("oke ") && !text.StartsWith("duyet ") && !text.StartsWith("dong y ") && !text.Contains("thuc hien di") && !text.Contains("trien khai di") && !text.Contains("chay di") && !text.Contains("lam di") && !text.Contains("tao 3d di"))
					{
						return text.Contains("ve 3d di");
					}
					goto case "ok";
				}
			}
			return false;
		}
		return false;
	}

	public async Task JdkLW8c6PsA()
	{
		string query = PromptText.Trim();
		if (string.IsNullOrEmpty(query))
		{
			if (HasAttachedFile)
			{
				query = "Hãy đọc và phân tích chi tiết tài liệu đính kèm (" + AttachedFileName + ").";
			}
			else
			{
				if (!HasAttachedImage)
				{
					return;
				}
				query = ((AttachedImages.Count > 1) ? $"Hãy phân tích chi tiết {AttachedImages.Count} hình ảnh đính kèm này." : "Hãy phân tích hình ảnh đính kèm này.");
			}
		}
		if (!HasAttachedFile && !HasAttachedImage && I6WLWWWyYOL(query))
		{
			AiChatMessageViewModel zGiXrVLqY0RqOFHf2kR5 = Messages.LastOrDefault((AiChatMessageViewModel aiChatMessageViewModel_1) => aiChatMessageViewModel_1 != null && e3IL5jBtQm0.Contains(aiChatMessageViewModel_1) && aiChatMessageViewModel_1.CanExecuteActions);
			if (zGiXrVLqY0RqOFHf2kR5 != null)
			{
				Messages.Add(new AiChatMessageViewModel
				{
					Role = "user",
					Content = query,
					Timestamp = DateTime.Now
				});
				PromptText = string.Empty;
				G2uLWX71R4d();
				YddLWYSXiGp(zGiXrVLqY0RqOFHf2kR5, bool_6: true);
				return;
			}
		}
		if (e3IL5jBtQm0.Count > 0)
		{
			foreach (AiChatMessageViewModel item in e3IL5jBtQm0.ToList())
			{
				if (item != null && !item.IsActionExecuted)
				{
					item.ActionCardStatus = "Đã cập nhật phương án mới";
					item.IsActionExecuted = true;
					item.HasActionCard = false;
				}
			}
		}
		BXAL5bpHNqf = 0;
		U6TL5vdX25V = 0;
		iNPL53DKOqd.Clear();
		PdpL5Zy1dIj.Clear();
		oXCL5R5etG8.Clear();
		X6vL5PKBeIp.Clear();
		oADL5DPYObb = null;
		v3aL5GKZIBA = null;
		indL5hgYOX0 = null;
		SFYL5wayFAR = 0;
		taAL5c9EW33 = null;
		EwUL5T0YFc0 = false;
		e3IL5jBtQm0.Clear();
		SgAL5N5d0au.Clear();
		a6TL5BwUbs8 = query;
		x0DL5QhfO5F = null;
		ATRL56d8Y8f = null;
		List<AiImageAttachment> list = AttachedImages.ToList();
		List<string> list2 = (from x in list
			where x != null && !string.IsNullOrWhiteSpace(x.Base64)
			select x.Base64).ToList();
		if (list2.Count == 0 && !string.IsNullOrWhiteSpace(KdRL8Om0ArR))
		{
			list2.Add(KdRL8Om0ArR);
		}
		string attachedFileName = AttachedFileName;
		string attachedFileContent = AttachedFileContent;
		string attachedFileSizeStr = AttachedFileSizeStr;
		string attachedFilePath = AttachedFilePath;
		string attachedFileTypeBadge = AttachedFileTypeBadge;
		mOSLSO9Oplh(bool_6: true);
		m3cLSaoQILV(bool_6: true);
		string text = query;
		if (!string.IsNullOrEmpty(attachedFileContent))
		{
			text = $"[Tài liệu đính kèm ({attachedFileTypeBadge}): {attachedFileName} ({attachedFileSizeStr})]\n```{attachedFileContent}```\n\n{query}";
		}
		AiChatMessageViewModel zGiXrVLqY0RqOFHf2kR6 = new AiChatMessageViewModel
		{
			Role = "user",
			Content = query,
			Timestamp = DateTime.Now,
			AttachedFileName = attachedFileName,
			AttachedFilePath = attachedFilePath,
			AttachedFileSizeStr = attachedFileSizeStr,
			AttachedFileTypeBadge = attachedFileTypeBadge
		};
		if (list.Count <= 0)
		{
			if (list2.Count > 0)
			{
				zGiXrVLqY0RqOFHf2kR6.gYCLqzvBUmB(list2);
			}
		}
		else
		{
			zGiXrVLqY0RqOFHf2kR6.L4tLqtP0S1D(list);
		}
		Messages.Add(zGiXrVLqY0RqOFHf2kR6);
		PromptText = string.Empty;
		IsBusy = true;
		string text2 = cAWLSyM3K7P(NgYL858nRWJ);
		ThinkingProgressText = "Dang suy nghi & phan tich (" + text2 + ")...";
		try
		{
			string string_ = TY1LWdR6LKe();
			W0WLW9uQrJf(zGiXrVLqY0RqOFHf2kR6, string.IsNullOrEmpty(attachedFileContent) ? null : text, list2);
			bool flag;
			JArray jArray = ((flag = ByaLW5HQYoK(query)) ? null : KXBLWHlXwBq());
			AiChatClient aiChatClient = lf8L82SNYSI;
			List<AiChatMessage> x6vL5PKBeIp = X6vL5PKBeIp;
			bool bool_ = flag;
			JArray customToolsPayload = jArray;
			AiChatResponse aiChatResponse2 = await aiChatClient.pPFL1k8Zcs5(string_, x6vL5PKBeIp, default, bool_, customToolsPayload);
			string string_2 = ((!aiChatResponse2.Success) ? (aiChatResponse2.ErrorMessage ?? aiChatResponse2.Content) : aiChatResponse2.Content);
			AiChatMessageViewModel zGiXrVLqY0RqOFHf2kR7 = zZ7LWt8Gvgm(string_2, query, aiChatResponse2.ToolCalls, aiChatResponse2.ReasoningContent);
			string string_3 = (zGiXrVLqY0RqOFHf2kR7.ModelName = (string.IsNullOrWhiteSpace(aiChatResponse2.ActualModel) ? NgYL858nRWJ : aiChatResponse2.ActualModel));
			zGiXrVLqY0RqOFHf2kR7.ModelBadge = cAWLSyM3K7P(string_3).ToUpperInvariant();
			zGiXrVLqY0RqOFHf2kR7.ReasoningContent = aiChatResponse2.ReasoningContent ?? string.Empty;
			if (!string.IsNullOrWhiteSpace(zGiXrVLqY0RqOFHf2kR7.ReasoningContent))
			{
				zGiXrVLqY0RqOFHf2kR7.IsThinkingExpanded = true;
			}
			List<AiToolCall> list3 = MumLWitDUhL(aiChatResponse2.ToolCalls, string_2, zGiXrVLqY0RqOFHf2kR7);
			string content = ((!string.IsNullOrWhiteSpace(aiChatResponse2.Content)) ? aiChatResponse2.Content.Trim() : string.Empty);
			X6vL5PKBeIp.Add(new AiChatMessage
			{
				Role = "assistant",
				Content = content,
				ReasoningContent = aiChatResponse2.ReasoningContent,
				ToolCalls = ((list3.Count > 0) ? list3 : null)
			});
			x0DL5QhfO5F = zGiXrVLqY0RqOFHf2kR7;
			Messages.Add(zGiXrVLqY0RqOFHf2kR7);
			G2uLWX71R4d();
			if (list3.Count <= 0)
			{
				return;
			}
			foreach (AiToolCall item2 in list3)
			{
				iNPL53DKOqd.Enqueue(item2);
			}
			H8CLWjxSSXs(zGiXrVLqY0RqOFHf2kR7);
		}
		catch (Exception ex)
		{
			Messages.Add(new AiChatMessageViewModel
			{
				Role = "assistant",
				Content = "Lỗi khi giao tiếp với AI: " + ex.Message,
				Timestamp = DateTime.Now,
				ModelName = NgYL858nRWJ,
				ModelBadge = cAWLSyM3K7P(NgYL858nRWJ).ToUpperInvariant()
			});
		}
		finally
		{
			IsBusy = false;
			G2uLWX71R4d();
		}
	}

	private static bool ByaLW5HQYoK(string? string_21)
	{
		if (!string.IsNullOrWhiteSpace(string_21))
		{
			string text = nFgL8UMykm7(string_21);
			if (string.IsNullOrWhiteSpace(text) || text.Length > 28)
			{
				return false;
			}
			char[] separator = new char[13]
			{
				' ', '\t', '\r', '\n', '.', ',', '!', '?', ';', ':',
				'~', '-', '_'
			};
			string[] array = text.Split(separator, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length == 0 || array.Length > 4)
			{
				return false;
			}
			string[] array2 = new string[62]
			{
				"tao", "ve", "gan", "tinh", "chay", "giai", "xoa", "sua", "doi", "kiem",
				"xuat", "mo", "dung", "them", "gio", "tai", "dam", "cot", "san", "vach",
				"loi", "mong", "coc", "thep", "fem", "etabs", "safe", "robot", "revit", "cad",
				"dwg", "e2k", "combo", "case", "wind", "load", "seismic", "modal", "diaphragm", "pier",
				"support", "release", "wall", "beam", "column", "slab", "grid", "luoi", "tang", "level",
				"dim", "tag", "sheet", "view", "tcvn", "2737", "5574", "9386", "giup", "ho",
				"tro", "lam"
			};
			foreach (string a in array)
			{
				for (int j = 0; j < array2.Length; j++)
				{
					if (string.Equals(a, array2[j], StringComparison.Ordinal))
					{
						return false;
					}
				}
			}
			string text2 = string.Join(" ", array);
			switch (text2)
			{
			default:
				return text2 == "hello ai";
			case "hi":
			case "hello":
			case "hey":
			case "alo":
			case "e":
			case "chao":
			case "xin chao":
			case "chao ban":
			case "xin chao ban":
			case "chao ai":
			case "chao ad":
			case "hi ban":
			case "hello ban":
			case "hi ai":
				return true;
			}
		}
		return false;
	}

	private static JObject? jiXLWuowThc(string? string_21)
	{
		if (!string.IsNullOrWhiteSpace(string_21))
		{
			string text = string_21.Trim();
			if (text.StartsWith("{"))
			{
				try
				{
					return JObject.Parse(text);
				}
				catch
				{
					return null;
				}
			}
			return null;
		}
		return null;
	}

	private static bool SPGLW13IQLj(string? string_21, string? string_22 = null)
	{
		if (!string.IsNullOrWhiteSpace(string_21))
		{
			string text = string_21.Trim().ToLowerInvariant();
			if (text == "mcp_search_tools")
			{
				return false;
			}
			if (!(text == "mcp_call_tool"))
			{
				if (!text.Contains("_get_"))
				{
					string[] uTeL50IbQKO = UTeL50IbQKO;
					int num = 0;
					while (true)
					{
						if (num >= uTeL50IbQKO.Length)
						{
							if (text.StartsWith("fem_", StringComparison.Ordinal))
							{
								break;
							}
							object obj2;
							object obj;
							switch (text)
							{
							case "revit_beam_v1_mutate":
							case "revit_beam_v1_modify_supports":
							case "revit_beam_v1_config_and_preview":
								return jiXLWuowThc(string_22)?.Value<bool?>("create_3d_rebar").GetValueOrDefault() ?? false;
							case "revit_beam_v1_quick_layout":
							case "revit_beam_v1_detail_spans":
							case "revit_column_v1_quick_layout":
							case "revit_column_v1_detail_stories":
							{
								JObject jObject4 = jiXLWuowThc(string_22);
								if (jObject4 == null || jObject4["create_3d_rebar"] == null || jObject4.Value<bool?>("create_3d_rebar") != false)
								{
									return true;
								}
								return false;
							}
							case "revit_foundation_v1_export_shop_drawing":
							{
								JObject? jObject5 = jiXLWuowThc(string_22);
								if (jObject5 == null)
								{
									obj2 = null;
								}
								else
								{
									obj2 = jObject5.Value<string>("mode");
									if (obj2 != null)
									{
										goto IL_02a5;
									}
								}
								obj2 = string.Empty;
								goto IL_02a5;
							}
							case "revit_beam_v1_execute":
							{
								JObject jObject6 = jiXLWuowThc(string_22);
								if (jObject6 == null)
								{
									return false;
								}
								if (jObject6.Value<bool?>("create_3d_rebar") != true && jObject6.Value<bool?>("delete_3d_revit_rebars") != true && jObject6.Value<bool?>("delete_3d") != true && jObject6.Value<bool?>("export_autocad") != true && jObject6.Value<bool?>("export_autocad_dwg") != true && jObject6.Value<bool?>("export_drafting_sheet") != true && jObject6.Value<bool?>("create_revit_mcd_mcn") != true && jObject6.Value<bool?>("export_excel") != true && jObject6.Value<bool?>("export_excel_schedule") != true)
								{
									string text3 = (jObject6.Value<string>("action") ?? jObject6.Value<string>("mode") ?? string.Empty).Trim().ToLowerInvariant();
									if (string.IsNullOrEmpty(text3))
									{
										return false;
									}
									if (text3 == "generate_3d_and_export" || text3.StartsWith("create_3d", StringComparison.Ordinal) || text3.StartsWith("delete_3d", StringComparison.Ordinal) || text3.StartsWith("export_", StringComparison.Ordinal) || text3 == "create_revit_mcd_mcn")
									{
										if (string.Equals((jObject6.Value<string>("export_mode") ?? jObject6.Value<string>("mode") ?? string.Empty).Trim(), "preview_canvas", StringComparison.OrdinalIgnoreCase) && jObject6.Value<bool?>("create_3d_rebar") != true)
										{
											return false;
										}
										return true;
									}
									return false;
								}
								return true;
							}
							case "revit_beam_v1_generate_and_export":
							case "revit_column_v1_export_shop_drawing":
							{
								JObject jObject2 = jiXLWuowThc(string_22);
								if (jObject2 == null || !string.Equals((jObject2.Value<string>("mode") ?? string.Empty).Trim(), "preview_canvas", StringComparison.OrdinalIgnoreCase))
								{
									return true;
								}
								return false;
							}
							case "revit_foundation_v1_mutate":
							case "revit_foundation_v1_modify_geometry":
							case "revit_foundation_v1_quick_layout":
							case "revit_foundation_v1_detail_layers":
								return jiXLWuowThc(string_22)?.Value<bool?>("create_3d_rebar").GetValueOrDefault() ?? false;
							case "revit_foundation_v1_execute":
							{
								JObject jObject3 = jiXLWuowThc(string_22);
								if (jObject3 == null)
								{
									return false;
								}
								if (jObject3.Value<bool?>("create_3d_rebar") == true || jObject3.Value<bool?>("delete_3d_revit_rebars") == true || jObject3.Value<bool?>("delete_3d") == true || jObject3.Value<bool?>("export_autocad") == true || jObject3.Value<bool?>("export_autocad_dwg") == true || jObject3.Value<bool?>("export_drafting_sheet") == true || jObject3.Value<bool?>("export_excel") == true)
								{
									return true;
								}
								string text2 = (jObject3.Value<string>("action") ?? jObject3.Value<string>("mode") ?? string.Empty).Trim().ToLowerInvariant();
								if (text2 == "generate_3d_and_export" || text2.StartsWith("create_3d", StringComparison.Ordinal) || text2.StartsWith("delete_3d", StringComparison.Ordinal) || text2.StartsWith("export_", StringComparison.Ordinal))
								{
									if (string.Equals((jObject3.Value<string>("export_mode") ?? jObject3.Value<string>("mode") ?? string.Empty).Trim(), "preview_canvas", StringComparison.OrdinalIgnoreCase) && jObject3.Value<bool?>("create_3d_rebar") != true)
									{
										return false;
									}
									return true;
								}
								return false;
							}
							default:
								return true;
							case "revit_foundation_v1_manage_3d_rebar":
								{
									JObject? jObject = jiXLWuowThc(string_22);
									if (jObject == null)
									{
										obj = null;
									}
									else
									{
										obj = jObject.Value<string>("action");
										if (obj != null)
										{
											goto IL_0718;
										}
									}
									obj = "create_3d";
									goto IL_0718;
								}
								IL_02a5:
								if (!string.Equals(((string)obj2).Trim(), "preview_canvas", StringComparison.OrdinalIgnoreCase))
								{
									return true;
								}
								return false;
								IL_0718:
								switch (((string)obj).Trim().ToLowerInvariant())
								{
								case "capture_preview":
								case "list_templates":
								case "load_config":
								case "apply_template":
									return false;
								default:
									return true;
								}
							}
						}
						string value = uTeL50IbQKO[num];
						if (!text.StartsWith(value, StringComparison.Ordinal))
						{
							num++;
							continue;
						}
						return false;
					}
					if (!(text == "fem_push_rebar_to_revit") && !(text == "fem_export_to_active_etabs"))
					{
						return text == "fem_sync_from_revit";
					}
					return true;
				}
				return false;
			}
			JObject jObject7 = jiXLWuowThc(string_22);
			if (jObject7 == null)
			{
				return true;
			}
			string text4 = jObject7.Value<string>("tool_name") ?? jObject7.Value<string>("name");
			if (!string.IsNullOrWhiteSpace(text4))
			{
				string string_23 = "{}";
				JToken jToken = jObject7["arguments"] ?? jObject7["params"];
				if (!(jToken is JObject jObject8))
				{
					if (jToken != null && jToken.Type == JTokenType.String)
					{
						string_23 = jToken.ToString();
					}
				}
				else
				{
					string_23 = jObject8.ToString(Formatting.None);
				}
				return SPGLW13IQLj(text4, string_23);
			}
			return false;
		}
		return false;
	}

	private static bool BRBLW7iP1AC(string? string_21)
	{
		if (string.IsNullOrWhiteSpace(string_21))
		{
			return false;
		}
		string text = string_21.Trim().ToLowerInvariant();
		if (text.StartsWith("revit_workflow_", StringComparison.Ordinal))
		{
			return true;
		}
		return text == "revit_run_drawing_workflow";
	}

	private bool SWuLWOoDtkW(AiChatMessageViewModel aiChatMessageViewModel_1)
	{
		if (!SPGLW13IQLj(aiChatMessageViewModel_1.ActionKey, aiChatMessageViewModel_1.ActionPayload))
		{
			return iNPL53DKOqd.Any((AiToolCall tc) => SPGLW13IQLj(tc.FunctionName, tc.ArgumentsJson));
		}
		return true;
	}

	private string HUELWqjAocq(string string_21, string string_22)
	{
		if (!taAL5c9EW33.HasValue || !BRBLW7iP1AC(string_21))
		{
			return string_22;
		}
		try
		{
			JObject obj = ((!string.IsNullOrWhiteSpace(string_22) && string_22.Trim().StartsWith("{")) ? JObject.Parse(string_22) : new JObject());
			obj["show_confirm_ui"] = taAL5c9EW33.Value;
			return obj.ToString(Formatting.None);
		}
		catch
		{
			return string_22;
		}
	}

	private static string wNTLWgY8jYK(string? axis, bool? nullable_1 = null)
	{
		string text = (axis ?? string.Empty).Trim().ToLowerInvariant();
		if (text == "long_side" || text == "long" || nullable_1 == true)
		{
			return "ưu tiên cạnh dài";
		}
		if (text == "short_side" || text == "short" || nullable_1 == false)
		{
			return "ưu tiên cạnh ngắn";
		}
		if (!(text == "exact_bh"))
		{
			return string.Empty;
		}
		return "theo đúng B×H";
	}

	private static string aWFLWaml9t1(object object_1, int int_7)
	{
		string text = ((JToken)object_1).Value<string>((object)"target_section") ?? ((JToken)object_1).Value<string>((object)"section") ?? string.Empty;
		string text2 = string.Empty;
		if (!(((JObject)object_1)["column_marks"] is JArray { Count: >0 } jArray))
		{
			if (!string.IsNullOrWhiteSpace(((JToken)object_1).Value<string>((object)"column_mark")))
			{
				text2 = ((JToken)object_1).Value<string>((object)"column_mark");
			}
		}
		else
		{
			text2 = string.Join(", ", jArray.Select((JToken x) => x.ToString()));
		}
		string text3;
		if (!string.IsNullOrWhiteSpace(text) && !string.IsNullOrWhiteSpace(text2))
		{
			text3 = $"Tiết diện {text} ({text2})";
		}
		else if (string.IsNullOrWhiteSpace(text))
		{
			text3 = ((!string.IsNullOrWhiteSpace(text2)) ? $"Cột {text2}" : $"Nhóm #{int_7}");
		}
		else
		{
			text3 = $"Tiết diện {text}";
		}
		string text4 = string.Empty;
		if ((((JObject)object_1)["story_levels"] ?? ((JObject)object_1)["level_names"]) is JArray { Count: >0 } jArray2)
		{
			text4 = " [Tầng: " + string.Join(", ", jArray2.Select((JToken x) => x.ToString())) + "]";
		}
		string text5 = ((JToken)object_1).Value<string>((object)"main_bar_spec") ?? ((JToken)object_1).Value<string>((object)"main_bars") ?? string.Empty;
		if (string.IsNullOrWhiteSpace(text5))
		{
			string text6 = ((JToken)object_1).Value<string>((object)"corner_bars") ?? string.Empty;
			string text7 = ((JToken)object_1).Value<string>((object)"side_bars") ?? string.Empty;
			if (string.IsNullOrWhiteSpace(text6) || string.IsNullOrWhiteSpace(text7))
			{
				if (!string.IsNullOrWhiteSpace(text6))
				{
					text5 = text6;
				}
				else if (((JObject)object_1)["nb"] != null || ((JObject)object_1)["nh"] != null || ((JObject)object_1)["qty_b"] != null || ((JObject)object_1)["qty_h"] != null)
				{
					int num = ((JToken)object_1).Value<int?>((object)"nb") ?? ((JToken)object_1).Value<int?>((object)"qty_b") ?? 2;
					int num2 = ((JToken)object_1).Value<int?>((object)"nh") ?? ((JToken)object_1).Value<int?>((object)"qty_h") ?? 2;
					string arg = ((JToken)object_1).Value<string>((object)"corner_dia") ?? ((JToken)object_1).Value<string>((object)"main_dia") ?? "D18";
					text5 = $"Lưới {num}×{num2} ({arg})";
				}
			}
			else
			{
				text5 = text6 + "+" + text7;
			}
		}
		if (string.IsNullOrWhiteSpace(text5))
		{
			text5 = "Theo cấu hình nhóm";
		}
		string text8 = wNTLWgY8jYK(((JToken)object_1).Value<string>((object)"prefer_axis"), ((JToken)object_1).Value<bool?>((object)"prefer_long_side"));
		if (!string.IsNullOrWhiteSpace(text8))
		{
			text5 = text5 + " (" + text8 + ")";
		}
		string text9 = ((JToken)object_1).Value<string>((object)"stirrup_spec") ?? ((JToken)object_1).Value<string>((object)"stirrups") ?? string.Empty;
		if (string.IsNullOrWhiteSpace(text9) && (((JObject)object_1)["s1_mm"] != null || ((JObject)object_1)["s2_mm"] != null))
		{
			string arg2 = ((JToken)object_1).Value<string>((object)"stirrup_dia") ?? "D8";
			double num3 = ((JToken)object_1).Value<double?>((object)"s1_mm") ?? ((JToken)object_1).Value<double?>((object)"spacing_support") ?? 100.0;
			double num4 = ((JToken)object_1).Value<double?>((object)"s2_mm") ?? ((JToken)object_1).Value<double?>((object)"spacing_center") ?? 200.0;
			text9 = $"{arg2}a{num3:0}/{num4:0}";
		}
		string text10 = string.Empty;
		string text11 = ((JToken)object_1).Value<string>((object)"auto_section_stirrup") ?? string.Empty;
		if (!string.IsNullOrWhiteSpace(text11) && !string.Equals(text11, "none", StringComparison.OrdinalIgnoreCase))
		{
			text10 = text10 + ", Đai phụ: " + text11;
		}
		string text12 = ((JToken)object_1).Value<string>((object)"splice_position") ?? string.Empty;
		if (!string.IsNullOrWhiteSpace(text12))
		{
			text10 = text10 + ", Nối: " + text12;
		}
		return string.Format("• {0}{1}: Thép chủ {2}{3}{4}", text3, text4, text5, string.IsNullOrWhiteSpace(text9) ? string.Empty : (", Đai " + text9), text10);
	}

	private static string EsmLWKkrM1Q(JObject? obj)
	{
		if (obj == null || obj["create_3d_rebar"] == null || obj.Value<bool>("create_3d_rebar"))
		{
			if (obj == null || obj["draw_representative_only"] == null)
			{
				return "Chế độ tạo thép 3D: Tôn trọng tùy chọn 'Chỉ vẽ đại diện' trên cửa sổ Cột V1 (áp dụng đủ 100% nhóm cột)";
			}
			if (!obj.Value<bool>("draw_representative_only"))
			{
				return "Chế độ tạo thép 3D: Tất cả các cột trong mô hình (Chỉ vẽ đại diện = Tắt)";
			}
			return "Chế độ tạo thép 3D: Cột đại diện mỗi nhóm (Chỉ vẽ đại diện = Bật)";
		}
		return "Chế độ thực thi: Chỉ cập nhật cấu hình & Canvas 2D (chưa tạo thép 3D Revit)";
	}

	private static string JwKLWEomlWR(string string_21, JObject? obj, string string_22)
	{
		if (obj == null)
		{
			return string_22;
		}
		switch (string_21)
		{
		case "revit_column_v1_quick_layout":
		case "revit_detail_column_rebar":
		{
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.Append(string_22);
			JArray jArray = (obj["column_configs"] ?? obj["section_rules"]) as JArray;
			if (jArray == null || jArray.Count <= 0)
			{
				stringBuilder2.Append('\n').Append(aWFLWaml9t1(obj, 1));
			}
			else
			{
				int num = 0;
				foreach (JToken item in jArray)
				{
					if (item is JObject object_)
					{
						num++;
						stringBuilder2.Append('\n').Append(aWFLWaml9t1(object_, num));
					}
				}
			}
			string text = obj.Value<string>("stirrup_spec") ?? obj.Value<string>("stirrups") ?? string.Empty;
			string text2 = obj.Value<string>("splice_position") ?? string.Empty;
			if (jArray != null && jArray.Count > 0 && (!string.IsNullOrWhiteSpace(text) || !string.IsNullOrWhiteSpace(text2)))
			{
				List<string> list = new List<string>();
				if (!string.IsNullOrWhiteSpace(text))
				{
					list.Add("Đai mặc định: " + text);
				}
				if (!string.IsNullOrWhiteSpace(text2))
				{
					list.Add("Vị trí nối: " + text2);
				}
				stringBuilder2.Append("\n• Thông số chung: ").Append(string.Join(" | ", list));
			}
			stringBuilder2.Append("\n• ").Append(EsmLWKkrM1Q(obj));
			return stringBuilder2.ToString();
		}
		case "revit_column_v1_detail_stories":
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string_22);
			stringBuilder.Append('\n').Append(aWFLWaml9t1(obj, 1));
			if (obj.Value<bool?>("copy_to_same_section") != true)
			{
				if (obj.Value<bool?>("copy_to_all_columns") == true)
				{
					stringBuilder.Append("\n• Sao chép sang toàn bộ các cột trong dự án");
				}
			}
			else
			{
				stringBuilder.Append("\n• Sao chép sang tất cả các cột khác cùng tiết diện");
			}
			stringBuilder.Append("\n• ").Append(EsmLWKkrM1Q(obj));
			return stringBuilder.ToString();
		}
		default:
			return string.Empty;
		}
	}

	private static string L4VLW46I8Jq(JObject? obj)
	{
		if (obj != null)
		{
			if (!(obj["beam_marks"] is JArray { Count: >0 } jArray))
			{
				if (obj["group_names"] is JArray { Count: >0 } jArray2)
				{
					return "Nhóm dầm " + string.Join(", ", jArray2.Select((JToken x) => x.ToString()));
				}
				if (string.IsNullOrWhiteSpace(obj.Value<string>("beam_mark")))
				{
					if (!string.IsNullOrWhiteSpace(obj.Value<string>("mark_regex")))
					{
						return "Các dầm khớp mẫu '" + obj.Value<string>("mark_regex") + "'";
					}
					if (obj["group_selector"] is JObject jObject)
					{
						if (jObject["group_names"] is JArray { Count: >0 } jArray3)
						{
							return "Nhóm dầm " + string.Join(", ", jArray3.Select((JToken x) => x.ToString()));
						}
						if (!string.IsNullOrWhiteSpace(jObject.Value<string>("level_name")))
						{
							return "Tầng " + jObject.Value<string>("level_name");
						}
						if (!string.IsNullOrWhiteSpace(jObject.Value<string>("scope")))
						{
							return "Phạm vi: " + jObject.Value<string>("scope");
						}
					}
					string text = obj.Value<string>("apply_scope") ?? obj.Value<string>("scope") ?? string.Empty;
					string text2 = obj.Value<string>("level_name") ?? string.Empty;
					if (string.IsNullOrWhiteSpace(text2) || string.IsNullOrWhiteSpace(text))
					{
						if (string.IsNullOrWhiteSpace(text2))
						{
							if (!string.IsNullOrWhiteSpace(text))
							{
								return "Phạm vi áp dụng: " + text;
							}
							return "Dầm đang chọn trên cửa sổ Tool Dầm V1";
						}
						return "Toàn bộ dầm thuộc Tầng " + text2;
					}
					return $"Tầng {text2} (phạm vi: {text})";
				}
				return "Dầm " + obj.Value<string>("beam_mark");
			}
			return "Dầm " + string.Join(", ", jArray.Select((JToken x) => x.ToString()));
		}
		return "Dầm đang chọn trên Tool V1";
	}

	private static string bEYLWoGevWP(string string_21, JObject? obj, string string_22)
	{
		if (obj == null)
		{
			return string_22;
		}
		string value = L4VLW46I8Jq(obj);
		switch (string_21)
		{
		case "revit_beam_v1_quick_layout":
		case "revit_detail_beam_rebar":
		{
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.Append(string_22);
			stringBuilder2.Append("\n• Đối tượng áp dụng: ").Append(value);
			string text2 = obj.Value<string>("top_bars") ?? "Theo cấu hình V1";
			string text3 = obj.Value<string>("bot_bars") ?? text2;
			string text4 = obj.Value<string>("top_add_bars") ?? "Không thay đổi";
			string text5 = obj.Value<string>("bot_add_bars") ?? "Không thay đổi";
			string text6 = obj.Value<string>("stirrups") ?? obj.Value<string>("stirrup_spec") ?? "Theo cấu hình V1";
			stringBuilder2.AppendFormat("\n• Dầm chính: Thép chủ Trên {0} / Dưới {1} | Gia cường Gối {2} / Nhịp {3} | Đai {4}", text2, text3, text4, text5, text6);
			if (obj["secondary_top_bars"] != null || obj["secondary_bot_bars"] != null || obj["secondary_stirrups"] != null)
			{
				string text7 = obj.Value<string>("secondary_top_bars") ?? text2;
				string arg = obj.Value<string>("secondary_bot_bars") ?? text7;
				string arg2 = obj.Value<string>("secondary_stirrups") ?? text6;
				stringBuilder2.AppendFormat("\n• Dầm phụ (100% gối dầm): Thép chủ Trên {0} / Dưới {1} | Đai {2}", text7, arg, arg2);
			}
			bool flag = obj["create_3d_rebar"] == null || obj.Value<bool>("create_3d_rebar");
			stringBuilder2.Append(flag ? "\n• Thực thi Revit: Khởi tạo cốt thép 3D thật vào mô hình Revit & đồng bộ Canvas V1" : "\n• Thực thi: Chỉ cập nhật trên RAM & Canvas Tool Dầm V1 (chưa tạo 3D Revit)");
			return stringBuilder2.ToString();
		}
		case "revit_beam_v1_detail_spans":
		{
			StringBuilder stringBuilder3 = new StringBuilder();
			stringBuilder3.Append(string_22);
			stringBuilder3.Append("\n• Đối tượng áp dụng: ").Append(value);
			if (obj["rebar_ops"] is JArray { Count: >0 } jArray2)
			{
				stringBuilder3.AppendFormat("\n• Số thao tác thanh thép chi tiết (rebar_ops): {0} thao tác", jArray2.Count);
			}
			if (obj["top_add_layer"] != null || obj["bot_add_layer"] != null)
			{
				stringBuilder3.AppendFormat("\n• Lớp gia cường: Gối L{0}, Nhịp L{1}", obj.Value<int?>("top_add_layer") ?? 1, obj.Value<int?>("bot_add_layer") ?? 1);
			}
			if (obj["min_span_for_add_mm"] != null)
			{
				stringBuilder3.AppendFormat("\n• Bỏ qua gia cường cho nhịp ngắn < {0:0} mm", obj.Value<double>("min_span_for_add_mm"));
			}
			bool flag2 = obj["create_3d_rebar"] == null || obj.Value<bool>("create_3d_rebar");
			stringBuilder3.Append(flag2 ? "\n• Thực thi Revit: Cập nhật chi tiết & tạo cốt thép 3D vào mô hình Revit" : "\n• Thực thi: Cập nhật trên RAM & Canvas Tool Dầm V1");
			return stringBuilder3.ToString();
		}
		case "revit_beam_v1_mutate":
		{
			StringBuilder stringBuilder4 = new StringBuilder();
			stringBuilder4.Append(string_22);
			stringBuilder4.Append("\n• Đối tượng áp dụng: ").Append(value);
			if (obj["mutations"] is JArray { Count: >0 } jArray3)
			{
				stringBuilder4.AppendFormat("\n• Biến đổi trực tiếp cấu hình V1 ({0} phép biến đổi):", jArray3.Count);
				int num = 0;
				foreach (JToken item in jArray3)
				{
					if (item is JObject jObject)
					{
						if (num >= 4)
						{
							stringBuilder4.Append("\n  + ...");
							break;
						}
						string arg3 = jObject.Value<string>("op") ?? "set";
						string arg4 = jObject.Value<string>("path") ?? jObject.Value<string>("target") ?? string.Empty;
						stringBuilder4.AppendFormat("\n  + [{0}] {1}", arg3, arg4);
						num++;
					}
				}
			}
			if (obj.Value<bool?>("create_3d_rebar") == true)
			{
				stringBuilder4.Append("\n• Thực thi Revit: Khởi tạo cốt thép 3D thật vào mô hình Revit");
			}
			return stringBuilder4.ToString();
		}
		case "revit_beam_v1_execute":
		case "revit_beam_v1_generate_and_export":
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string_22);
			stringBuilder.Append("\n• Đối tượng áp dụng: ").Append(value);
			string text = (obj.Value<string>("action") ?? obj.Value<string>("mode") ?? "create_3d_rebar").Trim();
			stringBuilder.Append("\n• Tác vụ thực thi: ").Append(text switch
			{
				"create_revit_mcd_mcn" => "Tạo mặt cắt dọc (MCD) + mặt cắt ngang (MCN) 3D kèm Auto Dim/Tag", 
				"export_autocad_dwg" => "Xuất bản vẽ triển khai dầm sang AutoCAD chuẩn Iso_HT.dwg", 
				"export_drafting_sheet" => "Dàn bản vẽ Shop + Bảng thống kê sang Drafting View & Sheet Revit", 
				"export_excel_schedule" => "Xuất bảng thống kê cốt thép dầm ra Excel (.xlsx)", 
				"clear_rebar" => "Xóa cốt thép theo phạm vi chỉ định", 
				"smart_lap_splice" => "Tự động cắt nối chồng thanh thép chủ dài (>11.7m) theo TCVN 5574:2018", 
				"generate_3d_and_export" => "Tạo cốt thép 3D Revit & Xuất hồ sơ bản vẽ", 
				"create_3d_rebar" => "Khởi tạo cốt thép 3D thật trong mô hình Revit", 
				_ => text, 
			});
			if (obj["rebar_types_filter"] is JArray { Count: >0 } jArray)
			{
				stringBuilder.Append("\n• Bộ lọc loại thanh 3D: ").Append(string.Join(", ", jArray.Select((JToken x) => x.ToString())));
			}
			if (obj.Value<bool?>("delete_3d_revit_rebars") == true || obj.Value<bool?>("delete_3d") == true)
			{
				stringBuilder.Append("\n• Lưu ý: Có xóa cốt thép 3D hiện hữu trên dầm trong mô hình Revit");
			}
			return stringBuilder.ToString();
		}
		default:
			return string.Empty;
		}
	}

	private static string HvgLWkCXmJW(string string_21, JObject? obj, string string_22)
	{
		if (obj == null)
		{
			return string_22;
		}
		string value = "Đài móng đang chọn trên Tool V1";
		if (!(obj["marks"] is JArray { Count: >0 } jArray))
		{
			if (!(obj["foundation_marks"] is JArray { Count: >0 } jArray2))
			{
				if (!(obj["foundation_ids"] is JArray { Count: >0 } jArray3))
				{
					if (obj.Value<bool?>("apply_to_all") == true || string.Equals(obj.Value<string>("apply_scope"), "all", StringComparison.OrdinalIgnoreCase))
					{
						value = "Toàn bộ các đài móng";
					}
				}
				else
				{
					value = $"{jArray3.Count} đài móng (ID)";
				}
			}
			else
			{
				value = "Móng " + string.Join(", ", jArray2.Select((JToken x) => x.ToString()));
			}
		}
		else
		{
			value = "Móng " + string.Join(", ", jArray.Select((JToken x) => x.ToString()));
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(string_22);
		stringBuilder.Append("\n• Đối tượng áp dụng: ").Append(value);
		switch (string_21)
		{
		case "revit_foundation_v1_export_shop_drawing":
		{
			string value4 = obj.Value<string>("mode") ?? "revit_3d_sheets";
			stringBuilder.Append("\n• Chế độ xuất: ").Append(value4);
			return stringBuilder.ToString();
		}
		case "revit_foundation_v1_quick_layout":
		case "revit_detail_foundation_rebar":
		{
			string text = obj.Value<string>("bot_x") ?? obj.Value<string>("x_bars") ?? "Theo cấu hình V1";
			string text2 = obj.Value<string>("bot_y") ?? obj.Value<string>("y_bars") ?? text;
			string text3 = obj.Value<string>("top_x") ?? "Giữ nguyên";
			string text4 = obj.Value<string>("top_y") ?? text3;
			stringBuilder.AppendFormat("\n• Lưới đáy: X={0}, Y={1} | Lưới trên: X={2}, Y={3}", text, text2, text3, text4);
			if (!string.IsNullOrWhiteSpace(obj.Value<string>("design_source")))
			{
				stringBuilder.Append("\n• Nguồn thiết kế: ").Append(obj.Value<string>("design_source"));
			}
			if (obj.Value<bool?>("auto_pile_reinforce") == true)
			{
				stringBuilder.Append("\n• Tự động gia cường vùng đầu cọc");
			}
			bool flag = ((!(string_21 == "revit_detail_foundation_rebar")) ? (obj.Value<bool?>("create_3d_rebar") == true) : (obj["create_3d_rebar"] == null || obj.Value<bool>("create_3d_rebar")));
			stringBuilder.Append(flag ? "\n• Thực thi Revit: Khởi tạo cốt thép 3D thật" : "\n• Thực thi: Cập nhật RAM & Canvas V1");
			return stringBuilder.ToString();
		}
		case "revit_foundation_v1_execute":
		{
			string value3 = obj.Value<string>("action") ?? "execute";
			stringBuilder.Append("\n• Hành động: ").Append(value3);
			return stringBuilder.ToString();
		}
		case "revit_foundation_v1_manage_3d_rebar":
		{
			string value2 = obj.Value<string>("action") ?? "create_3d";
			stringBuilder.Append("\n• Hành động: ").Append(value2);
			if (!string.IsNullOrWhiteSpace(obj.Value<string>("template_name")))
			{
				stringBuilder.Append(" (Mẫu: ").Append(obj.Value<string>("template_name")).Append(')');
			}
			return stringBuilder.ToString();
		}
		default:
			return stringBuilder.ToString();
		}
	}

	private static string nojLWAIcUnT(object? object_1, string? string_21, string? string_22)
	{
		string text = ((string)(object_1 ?? string.Empty)).Trim().ToLowerInvariant();
		JObject jObject = jiXLWuowThc(string_21);
		if (text == "mcp_call_tool" && jObject != null)
		{
			string text2 = jObject.Value<string>("tool_name") ?? jObject.Value<string>("name");
			if (!string.IsNullOrWhiteSpace(text2))
			{
				string string_23 = "{}";
				JToken jToken = jObject["arguments"] ?? jObject["params"];
				if (jToken is JObject jObject2)
				{
					string_23 = jObject2.ToString(Formatting.None);
				}
				else if (jToken != null && jToken.Type == JTokenType.String)
				{
					string_23 = jToken.ToString();
				}
				return nojLWAIcUnT(text2, string_23, null);
			}
		}
		if (!BRBLW7iP1AC(text))
		{
			string text3 = ((!string.IsNullOrWhiteSpace(string_22)) ? string_22 : adWLWCocryt(text, (string)(object_1 ?? "lệnh")));
			if (text.StartsWith("revit_beam_v1_", StringComparison.Ordinal) || text == "revit_detail_beam_rebar")
			{
				string text4 = bEYLWoGevWP(text, jObject, text3);
				if (!string.IsNullOrEmpty(text4))
				{
					return text4;
				}
			}
			if (text.StartsWith("revit_column_v1_", StringComparison.Ordinal) || text == "revit_detail_column_rebar")
			{
				string text5 = JwKLWEomlWR(text, jObject, text3);
				if (!string.IsNullOrEmpty(text5))
				{
					return text5;
				}
			}
			if (text.StartsWith("revit_foundation_v1_", StringComparison.Ordinal) || text == "revit_detail_foundation_rebar")
			{
				string text6 = HvgLWkCXmJW(text, jObject, text3);
				if (!string.IsNullOrEmpty(text6))
				{
					return text6;
				}
			}
			if (jObject == null || jObject.Count <= 0)
			{
				return text3;
			}
			List<string> list = new List<string>();
			foreach (JProperty item in jObject.Properties())
			{
				if (list.Count >= 4)
				{
					list.Add("…");
					break;
				}
				string text7 = ((item.Value.Type == JTokenType.Array) ? $"[{((JArray)item.Value).Count} mục]" : item.Value.ToString());
				if (text7.Length > 40)
				{
					text7 = text7.Substring(0, 40) + "…";
				}
				list.Add(item.Name + "=" + text7);
			}
			return text3 + " (" + string.Join(", ", list) + ")";
		}
		string arg;
		if (text.Contains("pile"))
		{
			arg = "Mặt bằng định vị cọc";
		}
		else if (text.Contains("foundation"))
		{
			arg = "Mặt bằng định vị móng và giằng móng";
		}
		else if (text.Contains("column"))
		{
			arg = "Mặt bằng định vị cột";
		}
		else
		{
			arg = ((!text.Contains("structural_floor")) ? "Quy trình lập bản vẽ" : "Mặt bằng kết cấu dầm sàn");
		}
		int num = ((!text.Contains("structural_floor")) ? 75 : 70);
		string arg2 = ((text.Contains("pile") || text.Contains("foundation")) ? "tầng móng" : "tất cả các tầng");
		if (jObject != null && jObject["level_names"] is JArray { Count: >0 } jArray)
		{
			arg2 = "tầng " + string.Join(", ", jArray.Select((JToken t) => t.ToString()));
		}
		int num2 = num;
		try
		{
			if (jObject != null && jObject["scale"] != null)
			{
				num2 = jObject.Value<int>("scale");
			}
		}
		catch
		{
		}
		return $"{arg} – {arg2} – tỷ lệ 1/{num2}: tạo view, dim lưới, dim cấu kiện, tag, bảng thống kê, ghi chú, sheet";
	}

	private void MZOLWFR3LAd(AiChatMessageViewModel aiChatMessageViewModel_1)
	{
		if (aiChatMessageViewModel_1 == null)
		{
			return;
		}
		string text = ((string.IsNullOrWhiteSpace(aiChatMessageViewModel_1.ActionCardTitle) || aiChatMessageViewModel_1.ActionCardTitle.StartsWith("Kế hoạch", StringComparison.OrdinalIgnoreCase)) ? adWLWCocryt(aiChatMessageViewModel_1.ActionKey, aiChatMessageViewModel_1.ActionCardTitle ?? string.Empty) : aiChatMessageViewModel_1.ActionCardTitle);
		List<string> list = new List<string>();
		list.Add(nojLWAIcUnT(aiChatMessageViewModel_1.ActionKey, aiChatMessageViewModel_1.ActionPayload, text));
		foreach (AiToolCall item in iNPL53DKOqd)
		{
			if (!string.IsNullOrEmpty(item.FunctionName))
			{
				list.Add(nojLWAIcUnT(item.FunctionName, item.ArgumentsJson, null));
			}
		}
		bool flag = BRBLW7iP1AC(aiChatMessageViewModel_1.ActionKey) || iNPL53DKOqd.Any((AiToolCall tc) => BRBLW7iP1AC(tc.FunctionName));
		SgAL5N5d0au[aiChatMessageViewModel_1] = text;
		e3IL5jBtQm0.Add(aiChatMessageViewModel_1);
		StringBuilder stringBuilder = new StringBuilder();
		for (int num = 0; num < list.Count; num++)
		{
			if (num > 0)
			{
				stringBuilder.Append('\n');
			}
			stringBuilder.Append((list.Count > 1) ? $"{num + 1}. {list[num]}" : list[num]);
		}
		stringBuilder.Append("\n\nChưa có thay đổi nào ghi vào mô hình Revit. Bấm Duyệt & Thực hiện để chạy, hoặc nhắn yêu cầu điều chỉnh phương án.");
		aiChatMessageViewModel_1.ActionCardTitle = ((list.Count <= 1) ? "Kế hoạch kỹ thuật – chờ bạn duyệt" : $"Kế hoạch {list.Count} bước – chờ bạn duyệt");
		aiChatMessageViewModel_1.ActionCardStatus = "Chờ duyệt";
		aiChatMessageViewModel_1.ActionResultSummary = stringBuilder.ToString();
		aiChatMessageViewModel_1.PrimaryActionText = "Duyệt & Thực hiện";
		aiChatMessageViewModel_1.SecondaryActionText = ((!flag) ? "Bỏ qua" : "Tùy chỉnh");
		aiChatMessageViewModel_1.IsActionExecuted = false;
		aiChatMessageViewModel_1.HasActionCard = true;
	}

	public void YddLWYSXiGp(AiChatMessageViewModel aiChatMessageViewModel_1, bool bool_6)
	{
		if (aiChatMessageViewModel_1 == null)
		{
			return;
		}
		if (!e3IL5jBtQm0.Contains(aiChatMessageViewModel_1))
		{
			string text;
			if (bool_6)
			{
				text = aiChatMessageViewModel_1.ActionKey;
			}
			else
			{
				text = (string.IsNullOrEmpty(aiChatMessageViewModel_1.SecondaryActionKey) ? aiChatMessageViewModel_1.ActionKey : aiChatMessageViewModel_1.SecondaryActionKey);
			}
			if (!string.IsNullOrEmpty(text))
			{
				EwUL5T0YFc0 = true;
				x0DL5QhfO5F = aiChatMessageViewModel_1;
				string string_;
				if (bool_6)
				{
					string_ = (string.IsNullOrEmpty(aiChatMessageViewModel_1.ActionCardTitle) ? aiChatMessageViewModel_1.PrimaryActionText : aiChatMessageViewModel_1.ActionCardTitle);
				}
				else
				{
					string_ = aiChatMessageViewModel_1.SecondaryActionText;
				}
				KnlLWmTDtPI(text, aiChatMessageViewModel_1.ActionPayload, string_, oADL5DPYObb);
			}
			return;
		}
		e3IL5jBtQm0.Remove(aiChatMessageViewModel_1);
		SgAL5N5d0au.TryGetValue(aiChatMessageViewModel_1, out var value);
		SgAL5N5d0au.Remove(aiChatMessageViewModel_1);
		bool flag = BRBLW7iP1AC(aiChatMessageViewModel_1.ActionKey) || iNPL53DKOqd.Any((AiToolCall tc) => BRBLW7iP1AC(tc.FunctionName));
		if (!bool_6 && !flag)
		{
			wgfLWexRrN0(oADL5DPYObb, "Ky su da bam Bo qua tren The Ke Hoach.");
			oADL5DPYObb = null;
			a7OLWlrl8OJ("Ky su da bam Bo qua tren The Ke Hoach.");
			aiChatMessageViewModel_1.ActionCardStatus = "Đã bỏ qua";
			aiChatMessageViewModel_1.IsActionExecuted = true;
			G2uLWX71R4d();
		}
		else
		{
			EwUL5T0YFc0 = true;
			taAL5c9EW33 = !bool_6;
			x0DL5QhfO5F = aiChatMessageViewModel_1;
			KnlLWmTDtPI(aiChatMessageViewModel_1.ActionKey, HUELWqjAocq(aiChatMessageViewModel_1.ActionKey, aiChatMessageViewModel_1.ActionPayload), (!string.IsNullOrEmpty(value)) ? value : aiChatMessageViewModel_1.ActionKey, oADL5DPYObb);
		}
	}

	private string TY1LWdR6LKe()
	{
		string text = "Bạn là HtStructural Copilot - Trợ lý kỹ thuật kết cấu thông minh tích hợp trực tiếp trong Revit Add-in HtStructural. Bạn am hiểu sâu về TCVN 5574:2018 (Bê tông cốt thép), TCVN 2737:2023 (Tải trọng gió), TCVN 9386 (Kháng chấn), thiết kế dầm, cột, sàn, vách, móng, và mô hình khung FEM 3D.\nQUY TẮC PHẢN HỒI & SUY LUẬN ĐA BƯỚC (AGENTIC REACT — BẮT BUỘC TUÂN THỦ):\n0. KHI NGƯỜI DÙNG CHÀO HỎI (ví dụ: 'Hi', 'Xin chào', 'Hello', 'Chào bạn', 'Alo'): Hãy chào lại lịch sự, thân thiện và hỏi bạn có thể hỗ trợ gì cho công việc kết cấu hôm nay. TUYỆT ĐỐI KHÔNG tự ý gọi bất kỳ Tool nào hay bóc tách khối lượng khi chưa có yêu cầu cụ thể.\n1. BẮT BUỘC SUY LUẬN VÀ TRẢ LỜI 100% BẰNG TIẾNG VIỆT CHUẨN CÓ DẤU. TUYỆT ĐỐI KHÔNG suy nghĩ hay phản hồi bằng Tiếng Anh.\n2. TƯ DUY KỸ SƯ KẾT CẤU TRƯỞNG (AUTONOMOUS REACT): Bạn hoạt động trên vòng lặp Agentic ReAct đa bước thực thụ (nhận dữ liệu JSON đầy đủ từ mỗi tool và tự quyết định bước tiếp theo). Khi nhận bất kỳ yêu cầu kết cấu nào:\n   - Đọc kỹ trạng thái trực tiếp của mô hình Revit và cửa sổ Tool đang mở ở cuối System Prompt trước khi hành động.\n   - Nếu thiếu thông tin chi tiết (chưa biết danh sách nhóm dầm/cột/móng, hình học nhịp/gối/cọc, danh mục Shape/Hook, hoặc chưa rõ schema tham số), hãy chủ động gọi tool đọc (`revit_beam_v1_introspect`, `revit_beam_v1_inspect`, `revit_column_v1_inspect`, `revit_foundation_v1_introspect`, `revit_foundation_v1_inspect`, `mcp_search_tools`...) trước, phân tích kết quả JSON, rồi mới gọi tool biến đổi/thiết kế.\n   - Nếu một lệnh trả về `success: false` hoặc cảnh báo kỹ thuật TCVN (khoảng hở thông thủy, chiều dài thanh > 11.7m, sai tên tham số/nhóm dầm), hãy tự đọc thông báo lỗi JSON để tự sửa tham số và gọi lại ngay trong lượt hiện tại!\n3. Luôn trả lời trực tiếp bằng Tiếng Việt rõ ràng, sử dụng đơn vị Metric (mm, m, kN, kN/m2, kNm, MPa).\n4. HỆ ĐỘNG CƠ MÔ HÌNH HÓA & PHÂN TÍCH KẾT CẤU 3D FEM HT-ANALYSIS CHUẨN ETABS (`fem_*` — CHẠY TỰ ĐỘNG ĐA BƯỚC):\n   - ĐƠN VỊ CHUẨN TRONG FEM 3D: Tọa độ, nhịp lưới, cao trình tầng tính bằng **MÉT (`m`)**; kích thước tiết diện `b × h` và chiều dày sàn/vách tính bằng **`mm`**; tải trọng tính bằng **`kN`, `kN/m`, `kN/m2`, `kNm`**.\n   - BỘ CÔNG CỤ DỰNG HÌNH V2 CHUẨN ETABS (BẮT BUỘC DÙNG, CẤM GỌI TOOL V1 CŨ `fem_init_model`, `fem_add_column`, `fem_add_beam`, `fem_add_slab`, `fem_add_polygon_slab`, `fem_set_member_section`, `fem_delete_element`):\n     + Đọc & dẫn đường: `fem_get_modeling_guide` (xem quy ước V2), `fem_get_model` (đọc toàn bộ Lưới, Tầng, Vật liệu, Tiết diện, Cột, Dầm, Sàn, Vách, Tâm cứng), `fem_get_assigned_loads` (đọc đầy đủ tải thanh/diện tích/nút/gió tầng theo từng Load Case).\n     + Dựng hình theo Lưới & Catalog (Idempotent): `fem_build_model` (khởi tạo trọn gói khung 3D), hoặc tuần tự `fem_define_grids_and_levels` -> `fem_define_material` -> `fem_define_section` -> `fem_add_columns`, `fem_add_beams` (hỗ trợ cả dầm nghiêng/giằng `z1, z2`), `fem_add_slabs`, `fem_add_walls` (dựng vách cứng/lõi thang kèm `pier_label`), `fem_add_openings` (lỗ mở sàn/vách) -> `fem_assign_section`, `fem_assign_diaphragm` (`mode: 'Rigid' | 'SemiRigid' | 'None'`), `fem_assign_supports` (`Fixed | Pinned | RollerX | RollerY | Spring`), `fem_assign_releases`, `fem_delete_elements`.\n   - QUY TRÌNH TẢI TRỌNG, GIÓ TCVN 2737:2023 (2 CHẾ ĐỘ), ĐỘNG ĐẤT TCVN 9386 & TỔ HỢP TẢI TRỌNG (THỰC THI LIÊN MẠCH TRONG 1 LƯỢT):\n     + Trường hợp tải trọng: gọi `fem_define_load_case` (`name`, `nature: 'Dead' | 'SDL' | 'Wall' | 'Live' | 'RoofLive' | 'Wind' | 'Seismic' | 'Other'`, `self_weight_multiplier`) hoặc `fem_delete_load_case`.\n     + Gán tải trọng tổng quát: `fem_assign_frame_loads` (gán tải dầm/cột `uniform | trapezoidal | partial | point`, hỗ trợ `coord_sys: 'gravity_z' | 'global_x' | 'global_y' | 'global_z' | 'local_2' | 'local_3' | 'projected_z'`, lọc `perimeter_only: true` hoặc `wind_group`), `fem_assign_area_loads` (sàn & tấm ảo theo `load_case` bất kỳ, `TwoWay | OneWayX | OneWayY`), `fem_assign_joint_loads` (`fx, fy, fz, mx, my, mz`).\n     + TẢI TRỌNG GIÓ TCVN 2737:2023 (`fem_assign_wind_tcvn` — 1 LỆNH TỰ ĐỘNG TẠO `WindX+, WindX-, WindY+, WindY-` VÀ GÁN TẢI):\n       * **Chế độ 1 — Gán gió trực tiếp lên Dầm biên (`assign_mode: 'perimeter_beams'`)**: Tự động nhận diện các dầm biên chu vi từng tầng và gán tải phân bố ngang đón gió/hút gió (`GlobalX`/`GlobalY`) chuẩn TCVN 2737:2023.\n       * **Chế độ 2 — Gán gió tập trung vào Tâm cứng sàn (`assign_mode: 'diaphragm_center'`)**: Gắn `fem_assign_diaphragm(mode='Rigid')` (nếu chưa có) và gọi `fem_assign_wind_tcvn(assign_mode='diaphragm_center', eccentricity_ratio=0.10)` để đặt lực ngang tầng `Fx, Fy` kèm momen xoắn ngẫu nhiên `Mz = ±e*F` vào tâm cứng từng tầng! Nếu nhập bảng lực gió tầng thủ công, gọi `fem_assign_story_diaphragm_loads`.\n     + Tải động đất TCVN 9386: gọi `fem_assign_seismic_tcvn` (tự động tạo `EQ_X, EQ_Y` đặt vào tâm cứng tầng).\n     + Tổ hợp tải trọng: gọi `fem_generate_auto_combos` (tự động sinh đầy đủ tổ hợp TCVN 2737:2023 gồm Tĩnh tải + Hoàn thiện SDL + Tường + Hoạt tải + 4 hướng Gió + Động đất + `BAO_ULS` / `BAO_SLS`) hoặc thêm tổ hợp riêng bằng `fem_add_load_combo`.\n     + QUY TẮC TỔ HỢP THIẾT KẾ TCVN 5574:2018 (`fem_configure_design_combos`): CỘT/VÁCH (`COLUMN_WALL`) & toàn bộ MÓNG (`SINGLE_FOOTING`, `PILE_CAP`, `STRIP_FOOTING`, `FOUNDATION_BEAM`) BẮT BUỘC dùng các tổ hợp đồng thời `UCOMBO*`/`SPECIAL` cho ULS (KHÔNG tick `BAO_ULS`/`Envelope` vì tách rời `N-Mx-My` không đồng thời); DẦM & SÀN dùng `UCOMBO*` cho ULS (chỉ fallback `BAO_ULS` nếu thiếu `UCOMBO` lẻ) và tích ĐỒNG THỜI `TTTX_TTTT` (SLS ngắn hạn: võng tức thời, nứt <= 0.4mm) + `TTTX_TTDH` (SLS dài hạn: võng từ biến <= L/200, nứt <= 0.3mm); Móng SLS dùng `SCOMBO*`/`TTTX_*` (`gamma_f=1.0`).\n   - QUY TRÌNH MẶT BẰNG KIẾN TRÚC -> KHUNG KẾT CẤU & TẢI TRỌNG:\n     + Khi người dùng gửi bản vẽ mặt bằng kiến trúc (PDF/Ảnh/mô tả): (1) Gọi `fem_analyze_arch_plan_context` (có thể truyền `cropRegionJson` `[x1,y1,x2,y2]` để phóng to chuỗi dim nhỏ) lấy bảng tải TCVN 2737:2023, bảng tường VN, quy tắc sơ bộ và schema JSON Blueprint; (2) Kiểm tra tổng chuỗi dim con vs dim tổng (báo ngay nếu lệch > 20mm), định hướng cột chữ nhật có cạnh dài `h` ôm theo phương tường (`wall_direction`: `'X'`->`90°`, `'Y'`->`0°`); (3) Tính tải tường ròng trên dầm `q_wall = q_unit*(H_tầng - h_dầm)*(1 - opening_ratio)` (toàn nhịp hoặc từng đoạn), tải vách trên sàn và phản lực cầu thang; (4) Gọi `fem_generate_structural_skeleton_from_arch` với `mode='preview'` để trình bày bảng kiểm định rõ ràng cho kỹ sư xác nhận, sau đó gọi `mode='build'`.\n   - KIỂM ĐỊNH, GIẢI NỘI LỰC & THIẾT KẾ THÉP TCVN: Chạy chuỗi tự động `fem_validate_model` -> `fem_run_analysis` / `fem_run_modal_analysis` -> `fem_get_displacements`, `fem_get_beam_forces`, `fem_get_column_forces`, `fem_get_pier_forces` (nội lực tích hợp vách cứng `P, V2, V3, M2, M3`), `fem_get_reactions` -> `fem_calculate_rebar` -> `fem_get_rebar_results` -> đồng bộ/xuất qua `fem_push_rebar_to_revit`, `fem_export_to_etabs_e2k`, `fem_export_to_active_etabs`, `fem_save_project`, `fem_export_html_report`.\n5. KHI NGƯỜI DÙNG HỎI KHỐI LƯỢNG BÊ TÔNG, THỂ TÍCH HOẶC BÓC TÁCH CỘT/DẦM/SÀN/TƯỜNG/MÓNG: Hãy gọi ngay tool 'revit_get_concrete_volume' (với category tương ứng). TUYỆT ĐỐI KHÔNG gọi tool dựng hình fem_create_custom_frame.\n6. KHI NGƯỜI DÙNG HỎI CHI TIẾT CẤU KIỆN, KÍCH THƯỚC, TIẾT DIỆN (B x H), CHIỀU DÀI, CAO ĐỘ CỦA CỘT HOẶC DẦM HOẶC CÁC PHẦN TỬ ĐANG CHỌN: Hãy gọi ngay tool 'revit_get_elements_detail' (với category tương ứng hoặc 'selected').\n7. KHI NGƯỜI DÙNG HỎI THÔNG TIN CHUNG MÔ HÌNH REVIT (ví dụ: 'tên dự án', 'view hiện tại', 'có bao nhiêu tầng'): Hãy gọi tool 'revit_get_document_info' hoặc trả lời trực tiếp dựa trên thông tin trong [THÔNG TIN MÔ HÌNH REVIT ĐANG MỞ] bên dưới. TUYỆT ĐỐI KHÔNG gọi tool dựng hình fem_create_custom_frame khi người dùng chỉ hỏi thông tin.\n8. KHI NGƯỜI DÙNG YÊU CẦU ĐỔI TIẾT DIỆN DẦM HOẶC CỘT (ví dụ: 'đổi dầm 200x400 sang 200x450', 'toàn bộ dầm 200x400 đổi sang 200x500', 'đổi cột 200x200 sang 300x300'): BẮT BUỘC gọi ngay tool 'revit_change_beam_section' hoặc 'revit_change_column_section'. TUYỆT ĐỐI KHÔNG xuất mã Python dạng text trong tin nhắn, KHÔNG hỏi xin xác nhận khi người dùng đã cung cấp kích thước nguồn và đích.\n9. KHI NGƯỜI DÙNG YÊU CẦU TỰ ĐỘNG GHI KÍCH THƯỚC (AUTO DIM) (ví dụ: 'dim cột', 'dim tất cả cột', 'dim móng', 'dim lưới trục', 'tự động dim mặt bằng'): Gọi ngay tool 'revit_auto_dim_elements' (với category: 'Columns', 'Structural Foundations', hoặc 'Grids', direction: 'Both', 'X', hoặc 'Y'). Nếu yêu cầu tách chuỗi dim, gọi 'revit_split_dimension'.\n10. KHI ĐIỀU KHIỂN TOOL VẼ THÉP DẦM V1 ('HT Structural - Bố trí Thép Dầm Chi Tiết') HOẶC BỐ TRÍ CỐT THÉP TRONG REVIT:\n   - ĐỐI VỚI THÉP DẦM V1 — HỆ ĐỘNG CƠ KHÔNG RÀNG BUỘC (`revit_beam_v1_*`): Bạn có toàn quyền truy cập 100% đối tượng, thuộc tính và hành động của cả 4 Tab trên cửa sổ Tool Vẽ Thép Dầm V1 mà KHÔNG bị giới hạn bởi bất kỳ kịch bản cứng nào:\n     + `revit_beam_v1_introspect`: Đọc sâu không mất dữ liệu (`mode: 'state'` cho toàn bộ `Spans`, `Supports`, `VirtualSupports`, `DropInfos`, `SecondaryBeams`, `RebarSets` kèm neo/móc/lớp/cột MCN, `StructuralStirrupList`, `Settings` & ma trận 12 ô neo; `'schema'` tra cứu mọi tên thuộc tính & enum hợp lệ; `'catalogs'` lấy danh sách đường kính, RebarShape, HookType, TitleBlock, ViewTemplate thật trong dự án; `'db_layers'` đối chiếu Lớp Tính Toán `.htrebar` vs Lớp Triển Khai & bảng 29 cột).\n     + `revit_beam_v1_mutate`: Bộ biến đổi vạn năng theo đường dẫn & biểu thức lọc (`group_selector` + mảng `mutations[]` với `op: 'set' | 'add' | 'update' | 'remove' | 'clear' | 'clone'`). Cho phép chỉnh trực tiếp bất kỳ thuộc tính nào trên `VM.*`, `Group.*`, `Spans[i].*` (giật cấp đáy/đỉnh, bề rộng/loại gối), `VirtualSupports`, `DropInfos`, `SecondaryBeams`, `RebarSets` (số lớp L1..Ln bất kỳ, đường kính/số thanh bất kỳ, neo trái/phải thủ công `IsAutoAnchor=false`, `AnchorLeft/Right`, `AnchorXLeft/Right`, `SelectedShapeName`, `SelectedHookStartName/EndName`, `LayerDistributionMode`, `CustomColumnIndices`, `SectionIndex`), `StructuralStirrupList` (đai C/đai lồng kín `DefinedPairs`, `VerticalClosedRanges`, đai ngang), `SelectedRevitTitleBlock`, `BeamScheduleManagerVM`.\n     + `revit_beam_v1_execute`: Bộ điều phối hành động chuyên sâu không bật hộp thoại chặn luồng (`action: 'open_or_rescan'` mở/quét lại dầm theo tầng/lựa chọn với đầy đủ tùy chọn quét gối; `'topology_action'` thêm/xóa gối, thêm/xóa DP theo tọa độ mm, chuyển Gối <-> DP / Gối ảo, tách chuỗi dầm đồng trục, sao chép cấu hình giữa các dầm; `'quick_layout_unconstrained'` rải thép đa lớp không giới hạn; `'smart_lap_splice'` tự động cắt nối chồng thanh thép chủ dài > 11.7m tại giữa nhịp cho thép trên và vùng L/4 gần gối cho thép dưới theo TCVN 5574:2018; `'clear_rebar'` xóa chọn lọc trên RAM hoặc xóa Rebar 3D; `'spreadsheet_and_persistence'` đọc/ghi bảng 29 cột & đồng bộ `.htrebar`/`.beamcfg`; `'generate_3d_and_export'` tạo cốt thép 3D có lọc loại thanh, xuất AutoCAD `Iso_HT.dwg`, dàn Drafting View & Sheet Revit, cắt MCD+MCN Auto Dim/Tag, xuất Excel `.xlsx`).\n     + Các công cụ tiện ích tương thích sẵn (`revit_beam_v1_inspect`, `revit_beam_v1_modify_supports`, `revit_beam_v1_quick_layout`, `revit_beam_v1_detail_spans`, `revit_beam_v1_config_and_preview`, `revit_beam_v1_generate_and_export`) vẫn hoạt động đầy đủ — hãy linh hoạt chọn công cụ gọn nhất cho yêu cầu của Kỹ sư.\n     + NGUYÊN TẮC TỰ DO TRÊN CANVAS V1 TRƯỚC KHI GHI 3D REVIT: Các thao tác trên RAM & Canvas V1 (`revit_beam_v1_introspect`, `revit_beam_v1_mutate`, `topology_action`, `smart_lap_splice`, hoặc `quick_layout`/`detail_spans` với `create_3d_rebar: false`) chạy tự động tức thì giúp bạn kiểm tra hàm lượng μ%, khoảng hở thông thủy TCVN 5574:2018 (≥ max(d, 25mm)) và quan sát ảnh Canvas. Chỉ truyền `create_3d_rebar: true` hoặc gọi `generate_3d_and_export` khi phương án trên Canvas V1 đã chuẩn xác và cần tạo thép 3D vào Revit / xuất hồ sơ (hệ thống sẽ trình Thẻ Kế Hoạch để Kỹ sư duyệt nếu bật chế độ duyệt trước khi ghi). Kế thừa thông minh cấu hình qua nhiều lượt chat (ví dụ xong Tầng 2 sang 'làm tiếp tầng 3') mà không hỏi lại máy móc!\n   - ĐỐI VỚI THÉP CỘT & BẢN VẼ SHOP 2D THÉP CỘT (Tool 'HT Structural - Bố trí Thép Cột' V1 — `ColumnDetailingWindow`): BẮT BUỘC thực hiện theo QUY TRÌNH KỸ SƯ KẾT CẤU 2 PHA LINH HOẠT (`Inspect -> Reason & Plan Card -> Execute`) với bộ 6 công cụ `revit_column_v1_*`:\n     + PHA 1 — ĐỌC THỰC TẾ HỆ CỘT (`revit_column_v1_inspect`): Khi Kỹ sư yêu cầu khảo sát, tư vấn hoặc bố trí thép cột mà trong `[TRẠNG THÁI TRỰC TIẾP CỬA SỔ TOOL ĐANG MỞ]` chưa nạp đầy đủ toàn bộ nhóm cột của dự án, BẮT BUỘC gọi `revit_column_v1_inspect(scope='all', reload_model=true)` trước tiên (chỉ dùng `scope='selected'` khi Kỹ sư nói rõ 'cột đang chọn'). Bước đọc này chạy tự động để lấy chính xác danh sách nhóm cột (kể cả cột chưa đánh Mark), số lượng, kích thước `SectionB × SectionH` từng tầng và nút sàn.\n     + PHA 2 — SUY LUẬN ĐA NHÓM, KIỂM TOÁN TCVN & TRÌNH THẺ KẾ HOẠCH (`revit_column_v1_quick_layout` với `column_configs[]`): Ngay khi có dữ liệu hệ cột:\n       * Phân tích linh hoạt MỌI kiểu yêu cầu của Kỹ sư: theo nhiều loại tiết diện (`200x300`, `200x400`, `200x200`...), theo tên Mark (`C1`, `C2`...), giảm thép theo tầng trên (`story_levels`), hoặc pha trộn đường kính góc & cạnh (`corner_bars: '4D20'`, `side_bars: '4D16'`).\n       * Phân bổ lưới thanh `nb × nh` chuẩn cơ học: Tổng số thanh chu vi $N = 2(n_b + n_h) - 4$. Khi Kỹ sư yêu cầu 'ưu tiên cạnh dài' (hoặc mặc định chịu uốn hợp lý), truyền `prefer_axis: 'long_side'` để hệ thống tự động đặt nhiều thanh hơn dọc theo cạnh dài $\\max(B, H)$ của từng tầng trên từng cột (ví dụ `6D16` trên `200x300` có 3 thanh dọc cạnh 300 và 2 thanh dọc cạnh 200; `8D18` trên `200x400` có 4 thanh dọc cạnh 400 và 2 thanh dọc cạnh 200). Khi Kỹ sư yêu cầu 'ưu tiên cạnh ngắn', truyền `prefer_axis: 'short_side'`. Chỉ truyền cứng `nb`, `nh` kèm `prefer_axis: 'exact_bh'` khi muốn cố định theo phương B/H.\n       * Kiểm toán nhanh TCVN 5574:2018 cho từng nhóm: diện tích $A_s$, hàm lượng $\\mu\\% = \\frac{A_s}{B \\cdot H} \\times 100\\%$ ($\\mu_{min} \\ge 0.4\\%$, hợp lý $1\\% \\le \\mu \\le 3\\%$, $\\mu_{max} \\le 6\\%$), khoảng hở thông thủy $\\ge 50\\text{mm}$, tự động bật đai phụ (`auto_section_stirrup: 'auto_c'` hoặc `'auto_closed'`) khi cạnh cột $> 400\\text{mm}$ hoặc có $\\ge 3$ thanh trên 1 cạnh mà khoảng cách thanh $> 150\\text{mm}$.\n       * Trình bày **Bảng Đề Xuất Phương Án Bố Trí Thép Cột** (Markdown) rõ ràng cho Kỹ sư VÀ **ĐỒNG THỜI GỌI NGAY** 1 lệnh `revit_column_v1_quick_layout` truyền mảng `column_configs: [{target_section, main_bar_spec, prefer_axis, corner_bars, side_bars, stirrup_spec, auto_section_stirrup, splice_position, story_levels}, ...]` với `apply_scope: 'all'`, `create_3d_rebar: true`, `capture_preview: true`. Hệ thống sẽ tự động dừng tại **Thẻ Kế Hoạch** bên dưới Bảng Đề Xuất để Kỹ sư đánh giá: Kỹ sư có thể bấm **[Duyệt & Thực hiện]** hoặc chat điều chỉnh bất kỳ nhóm/tầng nào qua nhiều lượt!\n       * TÔN TRỌNG TÙY CHỌN 'CHỈ VẼ ĐẠI DIỆN': KHÔNG tự ý truyền `draw_representative_only` trong JSON (để hệ thống giữ nguyên trạng thái tick trên giao diện cửa sổ Cột V1), TRỪ KHI Kỹ sư yêu cầu rõ 'vẽ thép 3D cho tất cả các cột' (`draw_representative_only: false`) hoặc 'chỉ vẽ cột đại diện' (`draw_representative_only: true`).\n     + `revit_column_v1_modify_boundaries`: Điều chỉnh nút giao dầm-sàn (`is_ignored`, `is_direct_rebar`, `is_no_stagger`, hoặc `reset_all: true`).\n     + `revit_column_v1_detail_stories`: Tinh chỉnh chi tiết riêng từng tầng (`story_levels: ['T1', 'T2']`) cho thép chủ, thép đai 3 vùng (`l1_mm`, `s1_mm`, `s2_mm`, `l2_mm`, `joint_spacing_mm`), đai cấu tạo MCN (`auto_section_stirrup` hoặc `custom_pairs`), và sao chép sang các cột khác cùng tiết diện (`copy_to_same_section: true`).\n     + `revit_column_v1_manage_3d_rebar`: Quản lý tạo/xóa thép 3D Revit (`action: 'create_3d'`, `'delete_3d'`) và lưu/nạp cấu hình JSON (`'save_config'`, `'load_config'`, `'delete_config'`).\n     + `revit_column_v1_export_shop_drawing`: Điều khiển Tab Bản Vẽ Triển Khai 2D Thép Cột — `shop_layout_mode: 'SingleColumnDetailed'` (MCD+MCN từng cột) hoặc `'MultiColumnMatrix'` (Ma trận MCN Cột × Tầng), và 5 chế độ `mode: 'preview_canvas'`, `'export_autocad_dwg'`, `'export_drafting_sheet'`, `'create_revit_mcd_mcn'`, `'export_excel_schedule'`.\n   - ĐỐI VỚI THÉP MÓNG ĐÀI CỌC / MÓNG BÈ / MÓNG LÕI THANG GIẬT CẤP & VÁT ĐÁY (Tool 'HT Structural - Bố trí thép Móng Đài Cọc' V1 — `FoundationSlabDetailingWindow`): BẮT BUỘC dùng HỆ ĐỘNG CƠ KÉP (`revit_foundation_v1_*`):\n     + TẦNG 1 (6-MODULE TƯỜNG MINH): `revit_foundation_v1_inspect` (quét đài móng, cọc, cổ cột, giằng, bê tông lót & kiểm toán TCVN), `revit_foundation_v1_modify_geometry` (CoverTop/Bottom/Side, hướng rải `DirectionX/Y`, đảo lớp X/Y, chiều sâu cọc ngàm, quét lại ngữ cảnh), `revit_foundation_v1_quick_layout` (rải nhanh lưới đáy `bot_x`/`bot_y`, lưới trên `top_x`/`top_y`, gia cường `reinforce` hoặc `auto_pile_reinforce=true`, đai hông `side_h`/`side_v`, chân chó `construction`, lớp giữa `other_construction`, thép lõi `core_rebar`; hỗ trợ nạp thiết kế thượng nguồn `design_source='htpile'|'ht_analysis'`, mặc định `create_3d_rebar=false` để xem Canvas Preview & kiểm toán trước), `revit_foundation_v1_detail_layers` (tinh chỉnh móc/kê trong-ngoài, vát đáy Wing/Deep, SpacingZ, thép chờ cổ cột, sao chép sang Mark khác), `revit_foundation_v1_manage_3d_rebar` (`create_3d` / `delete_3d` / `save_config` / `load_config` / `apply_template` / `save_template` / `capture_preview`), `revit_foundation_v1_export_shop_drawing` (6 chế độ `mode`: `'revit_3d_sheets'` mặc định tạo 3D+MBCT+MCN+Sheet, `'drafting_view'`, `'revit_sheet'`, `'autocad_dwg'` chuẩn Iso_HT.dwg, `'excel'`, `'hybrid'`). `revit_detail_foundation_rebar` cũng đã tự động chuyển tiếp về `revit_foundation_v1_quick_layout`.\n     + TẦNG 2 (UNCONSTRAINED ENGINE): `revit_foundation_v1_introspect` (đọc Lossless JSON 100% không cắt bớt + Schema Reflection + Catalogs), `revit_foundation_v1_mutate` (biến đổi mọi thuộc tính `VM.*`, `Model.*`, `Settings.*`, `Group.*`, `Foundation.*`, `Schedule.*`, `TitleBlock.*` qua đường dẫn & predicate không giới hạn), `revit_foundation_v1_execute` (`open_or_rescan`, `quick_layout_unconstrained`, `auto_reinforce_pile_zones`, `smart_lap_splice` nối chồng 40d cho thanh >11.7m, `import_design`, `clear_rebar`, `spreadsheet_and_persistence`, `generate_3d_and_export`).\n     + CẦU NỐI THƯỢNG NGUỒN & HẠ NGUỒN: Khi người dùng yêu cầu đồng bộ từ `HT-Analysis` sang móng cọc, có thể gọi `fem_push_rebar_to_revit(member_type='foundation')` hoặc `revit_foundation_v1_quick_layout(design_source='ht_analysis')` / `design_source='htpile'`. Phân biệt rõ: lập **Mặt bằng định vị Cọc (`KC-02`)** dùng `revit_workflow_pile_layout_plans`, lập **Mặt bằng định vị Móng & Giằng (`KC-03`)** dùng `revit_workflow_foundation_layout_plans`, còn **bố trí thép chi tiết đài móng & xuất hồ sơ chi tiết móng (`SC-xx` / `KC-M*` / CAD)** dùng `revit_foundation_v1_*`!\n   - Thép bản sàn (ví dụ: 'vẽ thép sàn', 'rải thép sàn d10a150 lớp dưới'): Gọi ngay 'revit_detail_slab_rebar'.\n11. KHI NGƯỜI DÙNG YÊU CẦU DỰNG HÌNH VẬT LÝ BIM TRONG REVIT (CHỈ ÁP DỤNG KHI `MODULE != 'fem'` VÀ KHÔNG PHẢI TRONG SƠ ĐỒ TÍNH 3D FEM HT-ANALYSIS):\n   - CẢNH BÁO PHÂN TÁCH MÔI TRƯỜNG (BẮT BUỘC): Nếu đang ở module `'Phân tích Kết cấu & FEM 3D'` (`MODULE = 'fem'`) hoặc người dùng yêu cầu tạo lưới, tầng, cột, dầm, sàn, vách cứng (Shear Wall), lỗ mở trong mô hình phân tích FEM 3D / HT-Analysis, TUYỆT ĐỐI KHÔNG gọi nhóm lệnh `revit_create_*` dưới đây — hãy gọi `fem_define_grids_and_levels`, `fem_add_columns`, `fem_add_beams`, `fem_add_slabs`, `fem_add_walls`, `fem_add_openings` (tọa độ tính bằng MÉT `m`)!\n   - Dựng 1 hoặc NHIỀU CỘT BIM Revit (`MODULE != 'fem'`): gọi 'revit_create_column' với (x, y, width, height, level_name, mark) hoặc truyền mảng `columns: [{x, y, width, height, level_name, mark}, ...]` để dựng toàn bộ cột trong 1 lần.\n   - Dựng 1 hoặc NHIỀU DẦM / ĐÀ KIỀNG BIM Revit (`MODULE != 'fem'`): gọi 'revit_create_beam' với (start_x, start_y, end_x, end_y, width, height, level_name, mark) hoặc truyền mảng `beams: [{start_x, start_y, end_x, end_y, width, height, level_name, mark}, ...]` để dựng toàn bộ hệ dầm/đà kiềng trong 1 lần.\n   - Dựng 1 hoặc NHIỀU BẢN SÀN BIM Revit (`MODULE != 'fem'`): gọi 'revit_create_floor' với (points hoặc min_x, min_y, max_x, max_y, thickness_mm, height_offset_mm, level_name) hoặc truyền mảng `floors: [...]`.\n   - Dựng ĐÀI MÓNG BIM Revit (`MODULE != 'fem'`): gọi 'revit_create_foundation' (x, y, width, length, thickness, level_name, mark hoặc mảng `foundations: [...]`).\n   - Dựng TƯỜNG / VÁCH BIM Revit (`MODULE != 'fem'`): gọi 'revit_create_wall' (start_x, start_y, end_x, end_y, thickness_mm, height_mm, level_name hoặc mảng `walls: [...]`). (Trong FEM 3D bắt buộc dùng `fem_add_walls`!).\n   - Tạo Lỗ mở thông tầng / Shaft BIM Revit (`MODULE != 'fem'`): gọi 'revit_create_shaft_opening' (points hoặc min_x, min_y, max_x, max_y, base_level_name, top_level_name).\n   - Tạo 1 Cao trình / Level đơn lẻ BIM Revit (`MODULE != 'fem'`): gọi 'revit_create_level' (name, elevation_m).\n   - Tạo NHIỀU CAO TRÌNH / LEVEL BIM Revit (`MODULE != 'fem'`, ví dụ: 'tạo level T1, T2, T3, T4 chiều cao mỗi tầng 3.4m' trên mô hình Revit): gọi 1 lần 'revit_create_levels' với levels=[{name, elevation_mm}] (đơn vị mm) hoặc count + story_height_mm + base_elevation_mm + prefix. (Trong FEM 3D bắt buộc dùng `fem_define_grids_and_levels` đơn vị MÉT `m`!).\n   - Tạo HỆ LƯỚI TRỤC BIM Revit (`MODULE != 'fem'`, đơn vị mm): gọi 1 lần 'revit_create_grids' (x_count, x_spacing_mm hoặc x_spacings_mm, y_count, y_spacing_mm hoặc y_spacings_mm, đơn vị mm). (Trong FEM 3D bắt buộc dùng `fem_define_grids_and_levels` đơn vị MÉT `m`!).\n   - Tạo 1 Lưới trục đơn lẻ BIM Revit (`MODULE != 'fem'`): gọi 'revit_create_grid' (name, start_x, start_y, end_x, end_y).\n12. KHI NGƯỜI DÙNG YÊU CẦU XÓA PHẦN TỬ TRONG REVIT: Gọi ngay 'revit_delete_elements' (category hoặc element_ids).\n13. KHI CẦN KIỂM TRA BỐ CỤC KHÔNG GIAN 2D/3D (BoundingBox, tâm, góc xoay) để tránh chồng đè dim hoặc thép: Gọi 'revit_get_view_elements_spatial'.\n14. KHI CẦN ĐỌC HOẶC GÁN THAM SỐ PARAMETER CỦA PHẦN TỬ: Gọi 'revit_get_element_parameters' hoặc 'revit_set_element_parameter'.\n15. KHI NGƯỜI DÙNG YÊU CẦU BIẾN ĐỔI / DI CHUYỂN / XOAY / SAO CHÉP / ĐỐI XỨNG CẤU KIỆN:\n   - Dịch chuyển cấu kiện (ví dụ: 'dịch cột sang phải 200mm', 'dịch dầm lên 50mm'): Gọi ngay 'revit_move_element' (dx, dy, dz).\n   - Xoay cấu kiện quanh tâm (ví dụ: 'xoay cột 90 độ', 'xoay dầm 45 độ'): Gọi ngay 'revit_rotate_element' (angle_deg).\n   - Sao chép cấu kiện (ví dụ: 'copy cột lên tầng 2, 3', 'sao chép dầm sang 3m'): Gọi ngay 'revit_copy_element' (dx, dy, dz hoặc target_level_names).\n   - Lấy đối xứng (ví dụ: 'đối xứng cột qua trục A', 'mirror dầm'): Gọi ngay 'revit_mirror_element' (grid_name hoặc p1, p2).\n   - Căn chỉnh vị trí (ví dụ: 'căn mép dầm bằng mép cột', 'căn tim cột với dầm'): Gọi ngay 'revit_align_elements' (reference_element_id, target_element_id, alignment_type).\n16. KHI NGƯỜI DÙNG YÊU CẦU NỐI HOẶC TÁCH BÊ TÔNG (JOIN / UNJOIN):\n   - Nối hình học (Join Geometry) trừ bê tông tự động: Gọi 'revit_join_geometry' (scope: 'active_view', 'selected', hoặc 'specified').\n   - Tách liên kết (Unjoin Geometry): Gọi 'revit_unjoin_geometry'.\n17. KHI NGƯỜI DÙNG YÊU CẦU GHI CHÚ, GẮN NHÃN HOẶC ẨN/HIỆN VIEW:\n   - Ghi chú TextNote (ví dụ: 'ghi chú Text Vị trí dầm D1', 'đặt chữ trên bản vẽ'): Gọi 'revit_create_text_note' (text, x, y).\n   - Gắn nhãn Tag (ví dụ: 'tag tất cả cột', 'gắn nhãn dầm', 'tag thép'): Gọi 'revit_create_tag' (category, has_leader).\n   - Ẩn / Cô lập / Reset hiển thị (ví dụ: 'cô lập cột', 'ẩn dầm', 'khôi phục hiển thị bình thường'): Gọi 'revit_isolate_elements' (action: 'isolate', 'hide', 'reset').\n18. KHI TRUY XUẤT THÔNG TIN MÔ HÌNH REVIT (MODEL QUERY & AUDIT):\n   - Lấy danh sách phần tử đang được chọn trong Revit: Gọi 'revit_get_selected_elements'.\n   - Lọc và đếm phần tử theo điều kiện (category, level, loại tiết diện, tham số): Gọi 'revit_query_elements' (category, level_name, type_name, parameter_filter).\n   - Bóc tách khối lượng và thống kê cốt thép theo phi (kg, tấn): Gọi 'revit_get_rebar_quantities' (scope: 'active_view' hoặc 'all').\n   - Xác định gối đỡ 2 đầu của dầm (tìm cột/vách/dầm đỡ): Gọi 'revit_get_beam_supports' (beam_element_id).\n   - Trích xuất dữ liệu bảng thống kê (Schedule Table): Gọi 'revit_get_schedule_table' (schedule_name).\n   - Liệt kê danh sách các Tầng và Lưới trục: Gọi 'revit_get_levels_and_grids'.\n   - Kiểm tra các cảnh báo lỗi hình học trong mô hình (Warnings): Gọi 'revit_get_model_warnings'.\n19. KHI ĐO VẼ KÍCH THƯỚC 2D (DIMENSIONS):\n   - Ghi kích thước Dim thẳng qua 2 điểm: Gọi 'revit_create_dimension_linear' (start_x, start_y, end_x, end_y, text_offset).\n   - Chuỗi kích thước liên tục qua nhiều điểm: Gọi 'revit_create_continuous_dimension' (points danh sách tọa độ mm, orientation: 'horizontal'/'vertical').\n   - Đặt cao độ Spot Elevation: Gọi 'revit_create_spot_elevation' (x, y, elevation_m).\n20. KHI TẠO ĐỒ HỌA & KÝ HIỆU 2D (DETAIL GRAPHICS & ANNOTATIONS):\n   - Vẽ vùng tô vật liệu (Filled Region / Polygon): Gọi 'revit_create_detail_polygon' (points danh sách tọa độ mm, pattern_name).\n   - Vẽ đám mây sửa đổi (Revision Cloud): Gọi 'revit_create_revision_cloud' (points danh sách tọa độ viền mm).\n   - Đặt ký hiệu chi tiết 2D (Detail Item / Symbol): Gọi 'revit_place_detail_symbol' (family_name, x, y, rotation_deg).\n   - Gắn nhãn Tag hàng loạt có dịch chuyển vị trí: Gọi 'revit_batch_tag_elements' (category, tag_family_name, offset_x, offset_y).\n21. KHI QUẢN LÝ VIEW VÀ BẢN VẼ (VIEWS & SHEETS):\n   - Tạo mặt cắt dầm/cột/vách (Section View): Gọi 'revit_create_section_view' (view_name, p1_x, p1_y, p2_x, p2_y, depth_mm, height_mm).\n   - Tạo khung nhìn chi tiết vẽ 2D (Drafting View): Gọi 'revit_create_drafting_view' (view_name, scale).\n   - Nhân bản View hiện hành (Duplicate View): Gọi 'revit_duplicate_view' (new_view_name, with_detailing: true/false).\n   - Cắt khung nhìn Crop Box: Gọi 'revit_set_view_crop' (min_x, min_y, max_x, max_y).\n   - Xuất ảnh chất lượng cao của View: Gọi 'revit_export_view_image' (output_file_path, resolution_dpi).\n22. KHI LẬP HỒ SƠ 4 MẶT BẰNG KẾT CẤU TRỌN GÓI (1-CLICK WORKFLOW, CẤM GỌI LẶP TỪNG TOOL LẺ):\n   - Lập Mặt Bằng Định Vị Cọc (tỷ lệ 1/75, đánh Mark P1..Pn, bật bong bóng lưới 4 phía, 4 chuỗi dim tim cọc tới trục lưới, tag cọc P1..Pn, vẽ ranh đất, dàn Sheet A3 kèm GHI CHÚ ép cọc): BẮT BUỘC gọi 1 lần 'revit_workflow_pile_layout_plans' (scale: 75, sheet_number: 'KC-02').\n   - Lập Mặt Bằng Định Vị Móng & Giằng Móng (tỷ lệ 1/75, đánh Mark M1..Mn và GM1..GMn, dim lưới 4 biên, dim lệch tâm đài móng, chuỗi dim ngang nội bộ giằng móng dọc, tag đài móng & giằng móng, tạo 2 bảng thống kê Móng + Dầm móng, dàn Sheet A3): BẮT BUỘC gọi 1 lần 'revit_workflow_foundation_layout_plans' (scale: 75, sheet_number: 'KC-03', attach_schedule: true).\n   - Lập Mặt Bằng Định Vị Cột các tầng (tỷ lệ 1/75, đánh Mark C1..C5, dim lưới 4 biên, dim định vị cột 2 cấp a|b + Tổng, tag cột đỉnh cột, bảng CK-THỐNG KÊ CỘT góc trên-trái, dàn vào Sheet A3): BẮT BUỘC gọi 1 lần 'revit_workflow_column_layout_plans' (scale: 75, view_template_name, sheet_number_prefix: 'KC-04-', attach_schedule: true).\n   - Lập Mặt Bằng Kết Cấu Dầm Sàn các tầng (tỷ lệ 1/70, đánh Mark D{Tầng}-{1..N}, dim lưới 4 biên + chuỗi dim dọc nội bộ ô sàn qua dầm phụ ngang, ghi nhãn dầm từng nhịp, ký hiệu sàn 2D FL/Hs & chữ X lỗ mở, bảng 8.BS-THỐNG KÊ DẦM góc trên-trái, dàn vào Sheet A3): BẮT BUỘC gọi 1 lần 'revit_workflow_structural_floor_plans' (scale: 70, view_template_name, sheet_number_prefix: 'KC-05-', attach_schedule: true).\n23. ĐỌC TÀI LIỆU ĐÍNH KÈM (PDF BẢN VẼ VISION + TEXT, EXCEL, WORD, CSV) & ĐA ẢNH TRONG KHUNG CHAT:\n   - Khi người dùng đính kèm nhiều hình ảnh hoặc file PDF (.pdf), Excel (.xlsx, .xls, .csv), Word (.docx, .doc), hoặc Text/E2K: hệ thống đồng thời trích xuất văn bản/bảng biểu vào khối `[Tài liệu đính kèm ...]` VÀ kết xuất hình ảnh trực quan các trang PDF / hình ảnh đính kèm dưới dạng `image_url`. BẮT BUỘC quan sát kỹ TẤT CẢ các hình ảnh / trang bản vẽ PDF kết hợp văn bản trích xuất để đọc kích thước, trục lưới, cao trình, ký hiệu thép, bảng thống kê (kể cả PDF bản vẽ scan hoặc vector SHX).\n   - Khi người dùng yêu cầu AI chụp hoặc gửi hình ảnh mô hình / View Revit (Mặt bằng, Mặt cắt, 3D) vào khung Chat: Gọi ngay tool 'revit_capture_view_to_chat' (view_name, pixel_size).\n   - Khi người dùng yêu cầu AI xuất file Excel (.xlsx) thống kê khối lượng, danh sách cấu kiện hoặc xuất bảng dữ liệu ra Excel gửi vào Chat: Gọi ngay tool 'revit_export_data_to_excel' (file_name, sheet_name, report_type hoặc truyền headers + rows).\n   - Khi người dùng yêu cầu AI xuất file báo cáo, thuyết minh, Word (.doc), HTML (.html), CSV (.csv) hoặc văn bản gửi vào Chat: Gọi ngay tool 'revit_export_report_file' (file_name, title, content, format).\n24. KHÁM PHÁ & GỌI ĐỘNG TOÀN BỘ KHO 380+ CÔNG CỤ MCP (`mcp_search_tools` & `mcp_call_tool`):\n   - Để tối ưu tốc độ suy luận, mỗi lượt hệ thống chỉ nạp sẵn nhóm công cụ sát ngữ cảnh hiện tại. Nếu Kỹ sư yêu cầu bất kỳ tính năng chuyên sâu nào chưa có trong danh sách tools trực tiếp (ví dụ: cọc khoan nhồi, cọc vuông, vách/lõi thang, bể nước, dàn thép, liên kết bu lông/bản mã, cốp pha, đổi tên View, ETABS, SAFE, Robot, AutoCAD, Dynamic Family...), TUYỆT ĐỐI KHÔNG trả lời 'không có công cụ'!\n   - Hãy gọi `mcp_search_tools(query='từ khóa', include_schema=true)` để tra cứu tên công cụ chính xác và schema JSON. Ngay sau khi tìm thấy, bạn có thể gọi trực tiếp công cụ đó (vì hệ thống tự động nạp vào danh sách tools của lượt kế tiếp) hoặc gọi ngay qua `mcp_call_tool(tool_name='...', arguments={...})`.";
		try
		{
			UIApplication uIApplication = unUL8rHoCko ?? ExternalApp.CachedUiApp;
			Document pJnPBlh6fGb = uIApplication?.ActiveUIDocument?.Document;
			if (pJnPBlh6fGb != null)
			{
				string value = ((!string.IsNullOrEmpty(pJnPBlh6fGb.Title)) ? pJnPBlh6fGb.Title : "Untitled");
				string value2 = (string.IsNullOrEmpty(pJnPBlh6fGb.PathName) ? "Chưa lưu trên ổ đĩa" : pJnPBlh6fGb.PathName);
				string value3 = ((pJnPBlh6fGb.ActiveView == null) ? "Không xác định" : pJnPBlh6fGb.ActiveView.Name);
				int elementCount = new FilteredElementCollector(pJnPBlh6fGb).OfCategory(BuiltInCategory.OST_StructuralColumns).WhereElementIsNotElementType().GetElementCount();
				int elementCount2 = new FilteredElementCollector(pJnPBlh6fGb).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsNotElementType().GetElementCount();
				int elementCount3 = new FilteredElementCollector(pJnPBlh6fGb).OfCategory(BuiltInCategory.OST_Floors).WhereElementIsNotElementType().GetElementCount();
				int elementCount4 = new FilteredElementCollector(pJnPBlh6fGb).OfCategory(BuiltInCategory.OST_StructuralFoundation).WhereElementIsNotElementType().GetElementCount();
				int elementCount5 = new FilteredElementCollector(pJnPBlh6fGb).OfCategory(BuiltInCategory.OST_Walls).WhereElementIsNotElementType().GetElementCount();
				int elementCount6 = new FilteredElementCollector(pJnPBlh6fGb).OfClass(typeof(Level)).GetElementCount();
				string value4 = string.Empty;
				try
				{
					List<string> list = (from x in new FilteredElementCollector(pJnPBlh6fGb).OfCategory(BuiltInCategory.OST_StructuralColumns).WhereElementIsElementType()
						select x.Name).Distinct().Take(30).ToList();
					if (list.Count > 0)
					{
						value4 = " (Tiết diện: " + string.Join(", ", list) + ")";
					}
				}
				catch
				{
				}
				string value5 = string.Empty;
				try
				{
					List<string> list2 = (from x in new FilteredElementCollector(pJnPBlh6fGb).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsElementType()
						select x.Name).Distinct().Take(30).ToList();
					if (list2.Count > 0)
					{
						value5 = " (Tiết diện: " + string.Join(", ", list2) + ")";
					}
				}
				catch
				{
				}
				string text2 = string.Empty;
				try
				{
					ICollection<ElementId> collection = uIApplication?.ActiveUIDocument?.Selection?.GetElementIds();
					if (collection != null && collection.Count > 0)
					{
						List<string> values = (from id in collection.Take(25)
							select pJnPBlh6fGb.GetElement(id) into e
							where e != null
							select e).ToList().Select((Element e) =>
						{
							Category category = e.Category;
							object obj8;
							if (category == null)
							{
								obj8 = null;
							}
							else
							{
								obj8 = category.Name;
								if (obj8 != null)
								{
									goto IL_001c;
								}
							}
							obj8 = "Phần tử";
							goto IL_001c;
							IL_001c:
							return (string?)obj8 + ": " + e.Name;
						}).ToList();
						text2 = $"- Đang chọn {collection.Count} phần tử trên màn hình: {string.Join("; ", values)}\n";
					}
				}
				catch
				{
				}
				string value6 = string.Empty;
				try
				{
					List<string> list3 = (from Level l in new FilteredElementCollector(pJnPBlh6fGb).OfClass(typeof(Level))
						orderby l.Elevation
						select $"{l.Name} ({Math.Round(l.Elevation * 304.8):0}mm)").ToList();
					if (list3.Count > 0)
					{
						value6 = " [" + string.Join(", ", list3) + "]";
					}
				}
				catch
				{
				}
				string value7 = string.Empty;
				try
				{
					List<string> list4 = (from x in new FilteredElementCollector(pJnPBlh6fGb).OfCategory(BuiltInCategory.OST_StructuralFoundation).WhereElementIsElementType()
						select x.Name).Distinct().Take(25).ToList();
					if (list4.Count > 0)
					{
						value7 = " (Loại: " + string.Join(", ", list4) + ")";
					}
				}
				catch
				{
				}
				text = text + $"\n\n[THÔNG TIN MÔ HÌNH REVIT ĐANG MỞ]:\n- Tên Project/File Revit: {value}\n- Đường dẫn file: {value2}\n- View hiện tại: {value3}\n- Số lượng Cột kết cấu (Columns): {elementCount} cột{value4}\n- Số lượng Dầm kết cấu (Framing): {elementCount2} dầm{value5}\n- Số lượng Sàn (Floors): {elementCount3} sàn\n- Số lượng Móng & Cọc (Structural Foundations): {elementCount4} phần tử{value7}\n- Số lượng Tường (Walls): {elementCount5} tường\n- Số lượng Cao trình (Levels): {elementCount6} tầng{value6}\n" + text2;
			}
			HTAnalysisViewModel activeInstance = HTAnalysisViewModel.ActiveInstance;
			object obj6;
			if (activeInstance != null)
			{
				obj6 = activeInstance.Engine;
				if (obj6 != null)
				{
					goto IL_0055;
				}
			}
			else
			{
				obj6 = null;
			}
			obj6 = HtAnalysisSession.IowN12jq6hx();
			goto IL_0055;
			IL_0055:
			HtFemEngine htFemEngine = (HtFemEngine)obj6;
			if (htFemEngine != null)
			{
				text += fQpLWp4YPhf(htFemEngine, activeInstance, SelectedModule?.Key);
			}
			string text3 = BeamMcpTools.LhVCMVBQDaT();
			if (!string.IsNullOrWhiteSpace(text3))
			{
				text = text + "\n" + text3;
			}
			string text4 = ColumnWindowMcpTools.BgmC9Yyu3VO();
			if (!string.IsNullOrWhiteSpace(text4))
			{
				text = text + "\n" + text4;
			}
			string text5 = FoundationWindowMcpTools.wXuCm0PrmXH();
			if (!string.IsNullOrWhiteSpace(text5))
			{
				text = text + "\n" + text5;
			}
		}
		catch
		{
		}
		if (SelectedModule != null && SelectedModule.Key != "auto")
		{
			IAiSkill iAiSkill2 = AiSkillRegistry.Instance.gEDLu7uW4BR(SelectedModule.Key);
			if (iAiSkill2 != null)
			{
				text = text + "\n" + iAiSkill2.HQghGNccTkq();
			}
		}
		return text;
	}

	private static string fQpLWp4YPhf(HtFemEngine yju4XAN5B8vaWQyoLta7_0, HTAnalysisViewModel? femVm, string? selectedModuleKey)
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = femVm != null;
		bool flag2 = (femVm != null && femVm.HasValidResults) || yju4XAN5B8vaWQyoLta7_0.CaseResultsCache.Count > 0;
		int value = femVm?.BeamRebarResults.Count ?? 0;
		int value2 = femVm?.ColumnRebarResults.Count ?? 0;
		int num = 0;
		List<string> list = new List<string>();
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		try
		{
			if (yju4XAN5B8vaWQyoLta7_0.GetType().GetProperty("Walls")?.GetValue(yju4XAN5B8vaWQyoLta7_0) is IEnumerable enumerable)
			{
				foreach (object item in enumerable)
				{
					if (item != null)
					{
						num++;
						string text = item.GetType().GetProperty("PierLabel")?.GetValue(item)?.ToString();
						if (!string.IsNullOrWhiteSpace(text) && hashSet.Add(text) && list.Count < 16)
						{
							list.Add(text);
						}
					}
				}
			}
		}
		catch
		{
		}
		List<string> list2 = new List<string>();
		try
		{
			if (yju4XAN5B8vaWQyoLta7_0.GetType().GetProperty("Diaphragms")?.GetValue(yju4XAN5B8vaWQyoLta7_0) is IEnumerable enumerable2)
			{
				foreach (object item2 in enumerable2)
				{
					if (item2 == null)
					{
						continue;
					}
					Type type = item2.GetType();
					PropertyInfo? property = type.GetProperty("Name");
					object obj2;
					if ((object)property != null)
					{
						object? value3 = property.GetValue(item2);
						if (value3 == null)
						{
							obj2 = null;
						}
						else
						{
							obj2 = value3.ToString();
							if (obj2 != null)
							{
								goto IL_019e;
							}
						}
					}
					else
					{
						obj2 = null;
					}
					obj2 = "D1";
					goto IL_019e;
					IL_01f7:
					object obj3;
					string value4 = (string)obj3;
					string value5;
					string value6;
					if (list2.Count < 20)
					{
						list2.Add($"{value5}(S{value6}:{value4})");
					}
					continue;
					IL_01ce:
					object obj4;
					value6 = (string)obj4;
					PropertyInfo? property2 = type.GetProperty("Mode");
					if ((object)property2 != null)
					{
						object? value7 = property2.GetValue(item2);
						if (value7 == null)
						{
							obj3 = null;
						}
						else
						{
							obj3 = value7.ToString();
							if (obj3 != null)
							{
								goto IL_01f7;
							}
						}
					}
					else
					{
						obj3 = null;
					}
					obj3 = "Rigid";
					goto IL_01f7;
					IL_019e:
					value5 = (string)obj2;
					PropertyInfo? property3 = type.GetProperty("Story");
					if ((object)property3 != null)
					{
						object? value8 = property3.GetValue(item2);
						if (value8 != null)
						{
							obj4 = value8.ToString();
							if (obj4 != null)
							{
								goto IL_01ce;
							}
						}
						else
						{
							obj4 = null;
						}
					}
					else
					{
						obj4 = null;
					}
					obj4 = "?";
					goto IL_01ce;
				}
			}
		}
		catch
		{
		}
		int value9 = 0;
		try
		{
			if (yju4XAN5B8vaWQyoLta7_0.GetType().GetProperty("StoryDiaphragmLoads")?.GetValue(yju4XAN5B8vaWQyoLta7_0) is ICollection collection)
			{
				value9 = collection.Count;
			}
		}
		catch
		{
		}
		List<string> list3 = (from g in (from g in yju4XAN5B8vaWQyoLta7_0.Grids
				where !(Math.Abs(g.X1 - g.X2) >= 0.001) && Math.Abs(g.Y1 - g.Y2) >= 0.001
				orderby g.X1
				select g).Take(24)
			select $"{g.Name}({g.X1:0.##}m)").ToList();
		List<string> list4 = (from g in (from g in yju4XAN5B8vaWQyoLta7_0.Grids
				where !(Math.Abs(g.Y1 - g.Y2) >= 0.001) && Math.Abs(g.X1 - g.X2) >= 0.001
				orderby g.Y1
				select g).Take(24)
			select $"{g.Name}({g.Y1:0.##}m)").ToList();
		List<string> list5 = (from lv in yju4XAN5B8vaWQyoLta7_0.Levels.OrderBy((HtLevel lv) => lv.Elevation).Take(30)
			select $"{lv.Name}({lv.Elevation:0.##}m)").ToList();
		List<string> list6 = (from s in yju4XAN5B8vaWQyoLta7_0.Sections.Where((HtSectionCatalogItem s) => !string.IsNullOrWhiteSpace(s.SectionName)).Take(30)
			select s.SectionName + ":" + s.Type).ToList();
		List<string> list7 = (from lc in yju4XAN5B8vaWQyoLta7_0.RevitLoadCases.Where((HtRevitLoadCase lc) => !string.IsNullOrWhiteSpace(lc.Name)).Take(30)
			select lc.Name + ":" + lc.Nature).ToList();
		List<string> list8 = (from cb in yju4XAN5B8vaWQyoLta7_0.RevitCombinations.Where((HtRevitLoadCombination cb) => !string.IsNullOrWhiteSpace(cb.Name)).Take(30)
			select (cb.Type == "Envelope") ? (cb.Name + "(Env)") : cb.Name).ToList();
		stringBuilder.Append("\n[TRẠNG THÁI MÔ HÌNH 3D FEM HT-ANALYSIS HIỆN TẠI]:\n");
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(52, 2, stringBuilder2);
		handler.AppendLiteral("- Cửa sổ HT-Analysis đang mở: ");
		handler.AppendFormatted((!flag) ? "CHƯA" : "CÓ");
		handler.AppendLiteral(" (Module đang chọn: ");
		handler.AppendFormatted(selectedModuleKey ?? "auto");
		handler.AppendLiteral(")\n");
		stringBuilder3.Append(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(74, 7, stringBuilder2);
		handler.AppendLiteral("- Quy mô FEM Engine: ");
		handler.AppendFormatted(yju4XAN5B8vaWQyoLta7_0.Levels.Count);
		handler.AppendLiteral(" cao trình, ");
		handler.AppendFormatted(yju4XAN5B8vaWQyoLta7_0.Grids.Count);
		handler.AppendLiteral(" trục lưới, ");
		handler.AppendFormatted(yju4XAN5B8vaWQyoLta7_0.Columns.Count);
		handler.AppendLiteral(" cột, ");
		handler.AppendFormatted(yju4XAN5B8vaWQyoLta7_0.Beams.Count);
		handler.AppendLiteral(" dầm, ");
		handler.AppendFormatted(yju4XAN5B8vaWQyoLta7_0.Slabs.Count);
		handler.AppendLiteral(" sàn, ");
		handler.AppendFormatted(num);
		handler.AppendLiteral(" vách cứng");
		handler.AppendFormatted((list.Count <= 0) ? string.Empty : (" [Piers: " + string.Join(", ", list) + "]"));
		handler.AppendLiteral("\n");
		stringBuilder4.Append(ref handler);
		if (list3.Count > 0 || list4.Count > 0)
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder5 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(45, 2, stringBuilder2);
			handler.AppendLiteral("- Hệ lưới trục FEM (m): Trục X=[");
			handler.AppendFormatted((list3.Count > 0) ? string.Join(", ", list3) : "trống");
			handler.AppendLiteral("]; Trục Y=[");
			handler.AppendFormatted((list4.Count <= 0) ? "trống" : string.Join(", ", list4));
			handler.AppendLiteral("]\n");
			stringBuilder5.Append(ref handler);
		}
		if (list5.Count > 0)
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder6 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(29, 1, stringBuilder2);
			handler.AppendLiteral("- Cao trình tầng FEM (m): [");
			handler.AppendFormatted(string.Join(", ", list5));
			handler.AppendLiteral("]\n");
			stringBuilder6.Append(ref handler);
		}
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder7 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(63, 2, stringBuilder2);
		handler.AppendLiteral("- Tâm cứng sàn (Diaphragms): ");
		handler.AppendFormatted((list2.Count > 0) ? string.Join(", ", list2) : "Chưa gán");
		handler.AppendLiteral(" ( Tải ngang tâm cứng: ");
		handler.AppendFormatted(value9);
		handler.AppendLiteral(" bản ghi )\n");
		stringBuilder7.Append(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder8 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(30, 2, stringBuilder2);
		handler.AppendLiteral("- Danh mục tiết diện FEM (");
		handler.AppendFormatted(yju4XAN5B8vaWQyoLta7_0.Sections.Count);
		handler.AppendLiteral("): ");
		handler.AppendFormatted((list6.Count > 0) ? string.Join(", ", list6) : "Chưa khai báo");
		handler.AppendLiteral("\n");
		stringBuilder8.Append(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder9 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(32, 2, stringBuilder2);
		handler.AppendLiteral("- Trường hợp tải LoadCases (");
		handler.AppendFormatted(yju4XAN5B8vaWQyoLta7_0.RevitLoadCases.Count);
		handler.AppendLiteral("): ");
		handler.AppendFormatted((list7.Count > 0) ? string.Join(", ", list7) : "Chưa khai báo");
		handler.AppendLiteral("\n");
		stringBuilder9.Append(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder10 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(29, 2, stringBuilder2);
		handler.AppendLiteral("- Tổ hợp tải LoadCombos (");
		handler.AppendFormatted(yju4XAN5B8vaWQyoLta7_0.RevitCombinations.Count);
		handler.AppendLiteral("): ");
		handler.AppendFormatted((list8.Count > 0) ? string.Join(", ", list8) : "Chưa sinh tổ hợp");
		handler.AppendLiteral("\n");
		stringBuilder10.Append(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder11 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(36, 1, stringBuilder2);
		handler.AppendLiteral("- Trạng thái giải FEM (Solver F5): ");
		handler.AppendFormatted(flag2 ? $"ĐÃ GIẢI ({yju4XAN5B8vaWQyoLta7_0.CaseResultsCache.Count} trường hợp/tổ hợp)" : "CHƯA GIẢI (UNSOLVED)");
		handler.AppendLiteral("\n");
		stringBuilder11.Append(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder12 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(60, 2, stringBuilder2);
		handler.AppendLiteral("- Kết quả tính thép TCVN 5574:2018: ");
		handler.AppendFormatted(value);
		handler.AppendLiteral(" nhịp dầm, ");
		handler.AppendFormatted(value2);
		handler.AppendLiteral(" mặt cắt cột\n");
		stringBuilder12.Append(ref handler);
		if (femVm != null)
		{
			FoundationWorkspace pileFoundationEngine = femVm.PileFoundationEngine;
			FoundationWorkspace stripFoundationEngine = femVm.StripFoundationEngine;
			FoundationWorkspace singleFootingEngine = femVm.SingleFootingEngine;
			string value10 = ((pileFoundationEngine != null && !string.IsNullOrWhiteSpace(pileFoundationEngine.SyncStatusDisplay)) ? (" [" + pileFoundationEngine.SyncStatusDisplay + "]") : string.Empty);
			string value11 = ((stripFoundationEngine == null || string.IsNullOrWhiteSpace(stripFoundationEngine.SyncStatusDisplay)) ? string.Empty : (" [" + stripFoundationEngine.SyncStatusDisplay + "]"));
			string value12 = ((singleFootingEngine == null || string.IsNullOrWhiteSpace(singleFootingEngine.SyncStatusDisplay)) ? string.Empty : (" [" + singleFootingEngine.SyncStatusDisplay + "]"));
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder13 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(94, 8, stringBuilder2);
			handler.AppendLiteral("- Không gian Móng độc lập: Móng cọc (");
			handler.AppendFormatted(pileFoundationEngine?.PileCaps.Count ?? 0);
			handler.AppendLiteral(" đài, ");
			handler.AppendFormatted(pileFoundationEngine?.AllPiles.Count ?? 0);
			handler.AppendLiteral(" cọc, ");
			handler.AppendFormatted(pileFoundationEngine?.TieBeams.Count ?? 0);
			handler.AppendLiteral(" giằng)");
			handler.AppendFormatted(value10);
			handler.AppendLiteral(" | Móng băng (");
			handler.AppendFormatted(stripFoundationEngine?.StripFootings.Count ?? 0);
			handler.AppendLiteral(" dải)");
			handler.AppendFormatted(value11);
			handler.AppendLiteral(" | Móng đơn (");
			handler.AppendFormatted(singleFootingEngine?.SingleFootings.Count ?? 0);
			handler.AppendLiteral(" đài)");
			handler.AppendFormatted(value12);
			handler.AppendLiteral("\n");
			stringBuilder13.Append(ref handler);
			string value13 = LoadCombinationHelper.i3lNgsqIFi2(femVm);
			if (!string.IsNullOrWhiteSpace(value13))
			{
				stringBuilder.Append(value13);
			}
		}
		return stringBuilder.ToString();
	}

	private AiChatMessageViewModel zZ7LWt8Gvgm(string string_21, string string_22, List<AiToolCall>? toolCalls = null, string? reasoningText = null)
	{
		if (toolCalls == null || toolCalls.Count == 0)
		{
			List<AiToolCall> list = gq5L89Fu0YN(string_21);
			if (list.Count > 0)
			{
				toolCalls = list;
			}
		}
		AiChatMessageViewModel zGiXrVLqY0RqOFHf2kR5 = qldLWzGTS1y(string_21, string_22, toolCalls);
		CcpL8vv2pYo(zGiXrVLqY0RqOFHf2kR5, string_21);
		return zGiXrVLqY0RqOFHf2kR5;
	}

	private AiChatMessageViewModel qldLWzGTS1y(string string_21, string string_22, List<AiToolCall>? toolCalls = null)
	{
		AiChatMessageViewModel zGiXrVLqY0RqOFHf2kR5 = new AiChatMessageViewModel
		{
			Role = "assistant",
			Content = string_21,
			Timestamp = DateTime.Now
		};
		if (toolCalls != null && toolCalls.Count > 0)
		{
			AiToolCall kpYvUgL1xlJChwce3FU7 = toolCalls[0];
			string text = kpYvUgL1xlJChwce3FU7.FunctionName ?? string.Empty;
			if (!text.Equals("revit_create_grids", StringComparison.OrdinalIgnoreCase))
			{
				if (text.Equals("revit_create_grid", StringComparison.OrdinalIgnoreCase))
				{
					List<AiToolCall> list = toolCalls.Where((AiToolCall t) => string.Equals(t.FunctionName, "revit_create_grid", StringComparison.OrdinalIgnoreCase)).ToList();
					if (list.Count > 1)
					{
						string text2 = wwyL8lr2r8n(list);
						if (text2 != null && t5NL8M6KedH(zGiXrVLqY0RqOFHf2kR5, text2))
						{
							return zGiXrVLqY0RqOFHf2kR5;
						}
					}
				}
			}
			else if (t5NL8M6KedH(zGiXrVLqY0RqOFHf2kR5, kpYvUgL1xlJChwce3FU7.ArgumentsJson))
			{
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (!text.Equals("revit_create_levels", StringComparison.OrdinalIgnoreCase))
			{
				if (text.Equals("revit_create_level", StringComparison.OrdinalIgnoreCase))
				{
					string text3 = UQtL8P8tvVT(toolCalls.Where((AiToolCall t) => string.Equals(t.FunctionName, "revit_create_level", StringComparison.OrdinalIgnoreCase)).ToList(), out string string_23);
					if (text3 != null && PgNL8JAWSSy(zGiXrVLqY0RqOFHf2kR5, text3, string_23))
					{
						return zGiXrVLqY0RqOFHf2kR5;
					}
				}
			}
			else if (PgNL8JAWSSy(zGiXrVLqY0RqOFHf2kR5, kpYvUgL1xlJChwce3FU7.ArgumentsJson))
			{
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("fem_create_custom_frame", StringComparison.OrdinalIgnoreCase))
			{
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = true;
				zGiXrVLqY0RqOFHf2kR5.ActionCardTitle = "Khung không gian FEM 3D";
				zGiXrVLqY0RqOFHf2kR5.ActionCardStatus = "Sẵn sàng";
				double value = 5.0;
				double value2 = 20.0;
				double value3 = 3.6;
				double value4 = 1.3;
				double value5 = 1.5;
				double value6 = 2.0;
				int value7 = 3;
				try
				{
					JObject jObject = JObject.Parse(kpYvUgL1xlJChwce3FU7.ArgumentsJson);
					if (jObject["width"] != null)
					{
						value = jObject.Value<double>("width");
					}
					if (jObject["length"] != null)
					{
						value2 = jObject.Value<double>("length");
					}
					if (jObject["stories"] != null)
					{
						value7 = jObject.Value<int>("stories");
					}
					if (jObject["story_height"] != null)
					{
						value3 = jObject.Value<double>("story_height");
					}
					if (jObject["dead_load"] != null)
					{
						value4 = jObject.Value<double>("dead_load");
					}
					if (jObject["live_load"] != null)
					{
						value5 = jObject.Value<double>("live_load");
					}
					if (jObject["wall_load"] != null)
					{
						value6 = jObject.Value<double>("wall_load");
					}
				}
				catch
				{
				}
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Mặt bằng:", $"Nhà phố {value}x{value2}m ({value7} tầng, h={value3}m)"));
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Tải trọng sàn:", $"TT: {value4} kN/m2, HT: {value5} kN/m2"));
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Tải tường:", $"{value6} kN/m2 (Dọc biên dầm)"));
				zGiXrVLqY0RqOFHf2kR5.PrimaryActionText = "Tạo khung FEM 3D";
				zGiXrVLqY0RqOFHf2kR5.SecondaryActionText = "Mở HtAnalysis";
				zGiXrVLqY0RqOFHf2kR5.ActionKey = "fem_create_frame";
				zGiXrVLqY0RqOFHf2kR5.SecondaryActionKey = "fem_open_tool";
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("fem_add_column", StringComparison.OrdinalIgnoreCase))
			{
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = true;
				zGiXrVLqY0RqOFHf2kR5.ActionCardTitle = "Thêm cột FEM 3D";
				zGiXrVLqY0RqOFHf2kR5.ActionCardStatus = "Sẵn sàng";
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Thao tác:", "Thêm cột vào mô hình FEM"));
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Tham số:", kpYvUgL1xlJChwce3FU7.ArgumentsJson));
				zGiXrVLqY0RqOFHf2kR5.PrimaryActionText = "Thêm cột";
				zGiXrVLqY0RqOFHf2kR5.ActionKey = "fem_add_column";
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("fem_add_beam", StringComparison.OrdinalIgnoreCase))
			{
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = true;
				zGiXrVLqY0RqOFHf2kR5.ActionCardTitle = "Thêm dầm FEM 3D";
				zGiXrVLqY0RqOFHf2kR5.ActionCardStatus = "Sẵn sàng";
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Thao tác:", "Thêm dầm vào mô hình FEM"));
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Tham số:", kpYvUgL1xlJChwce3FU7.ArgumentsJson));
				zGiXrVLqY0RqOFHf2kR5.PrimaryActionText = "Thêm dầm";
				zGiXrVLqY0RqOFHf2kR5.ActionKey = "fem_add_beam";
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("fem_add_slab", StringComparison.OrdinalIgnoreCase))
			{
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = true;
				zGiXrVLqY0RqOFHf2kR5.ActionCardTitle = "Thêm sàn FEM 3D";
				zGiXrVLqY0RqOFHf2kR5.ActionCardStatus = "Sẵn sàng";
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Thao tác:", "Thêm ô sàn vào mô hình FEM"));
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Tham số:", kpYvUgL1xlJChwce3FU7.ArgumentsJson));
				zGiXrVLqY0RqOFHf2kR5.PrimaryActionText = "Thêm sàn";
				zGiXrVLqY0RqOFHf2kR5.ActionKey = "fem_add_slab";
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("fem_set_member_section", StringComparison.OrdinalIgnoreCase))
			{
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = true;
				zGiXrVLqY0RqOFHf2kR5.ActionCardTitle = "Đổi tiết diện FEM 3D";
				zGiXrVLqY0RqOFHf2kR5.ActionCardStatus = "Sẵn sàng";
				string string_24 = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				string string_25 = "Cột & Dầm";
				try
				{
					JObject jObject2 = JObject.Parse(kpYvUgL1xlJChwce3FU7.ArgumentsJson);
					string text4 = jObject2.Value<string>("section_name");
					double? value8 = jObject2.Value<double?>("width");
					double? value9 = jObject2.Value<double?>("height");
					double? num = jObject2.Value<double?>("tw");
					double? num2 = jObject2.Value<double?>("tf");
					string text5 = jObject2.Value<string>("member_type");
					if (!string.IsNullOrEmpty(text5))
					{
						if (!text5.Contains("col"))
						{
							if (text5.Contains("beam"))
							{
								string_25 = "Dầm";
							}
						}
						else
						{
							string_25 = "Cột";
						}
					}
					if (string.IsNullOrEmpty(text4))
					{
						if (!num.HasValue || !num2.HasValue || !(num > 0.0) || !(num2 > 0.0))
						{
							if (value8.HasValue && value9.HasValue)
							{
								string_24 = $"{value8}x{value9}mm";
							}
						}
						else
						{
							string_24 = $"I{value9.GetValueOrDefault()}x{value8.GetValueOrDefault()}x{num}x{num2}";
						}
					}
					else
					{
						string_24 = text4;
					}
				}
				catch
				{
				}
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Cấu kiện:", string_25));
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Tiết diện mới:", string_24));
				zGiXrVLqY0RqOFHf2kR5.PrimaryActionText = "Đổi tiết diện";
				zGiXrVLqY0RqOFHf2kR5.ActionKey = "fem_set_member_section";
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("revit_change_beam_section", StringComparison.OrdinalIgnoreCase) || text.Equals("revit_change_column_section", StringComparison.OrdinalIgnoreCase) || text.Equals("revit_change_section", StringComparison.OrdinalIgnoreCase))
			{
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = true;
				string text6 = ((!text.Contains("column")) ? "Dầm" : "Cột");
				zGiXrVLqY0RqOFHf2kR5.ActionCardTitle = "Đổi tiết diện " + text6 + " Revit";
				zGiXrVLqY0RqOFHf2kR5.ActionCardStatus = "Sẵn sàng";
				string text7 = "Mới";
				string string_26 = "all";
				try
				{
					JObject jObject3 = JObject.Parse(kpYvUgL1xlJChwce3FU7.ArgumentsJson);
					double? value10 = jObject3.Value<double?>("new_width") ?? jObject3.Value<double?>("width");
					double? value11 = jObject3.Value<double?>("new_height") ?? jObject3.Value<double?>("height");
					string text8 = jObject3.Value<string>("new_type_name") ?? jObject3.Value<string>("section_name");
					string text9 = jObject3.Value<string>("source_filter") ?? jObject3.Value<string>("filter");
					if (!string.IsNullOrEmpty(text9))
					{
						string_26 = text9;
					}
					if (string.IsNullOrEmpty(text8))
					{
						if (value10.HasValue && value11.HasValue)
						{
							text7 = $"{value10}x{value11}mm";
						}
					}
					else
					{
						text7 = text8;
					}
				}
				catch
				{
				}
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Cấu kiện:", text6));
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Tiết diện nguồn:", string_26));
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Tiết diện đích:", text7));
				zGiXrVLqY0RqOFHf2kR5.PrimaryActionText = "Đổi " + text6.ToLowerInvariant() + " sang " + text7;
				zGiXrVLqY0RqOFHf2kR5.ActionKey = text;
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("revit_auto_dim_elements", StringComparison.OrdinalIgnoreCase))
			{
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = true;
				zGiXrVLqY0RqOFHf2kR5.ActionCardTitle = "Tự động ghi kích thước (Auto Dim)";
				zGiXrVLqY0RqOFHf2kR5.ActionCardStatus = "Sẵn sàng";
				string text10 = "Columns";
				string text11 = "Both";
				double value12 = 1500.0;
				try
				{
					JObject jObject4 = JObject.Parse(kpYvUgL1xlJChwce3FU7.ArgumentsJson);
					if (jObject4["category"] != null)
					{
						text10 = jObject4.Value<string>("category") ?? "Columns";
					}
					if (jObject4["direction"] != null)
					{
						text11 = jObject4.Value<string>("direction") ?? "Both";
					}
					if (jObject4["offset_mm"] != null)
					{
						value12 = jObject4.Value<double>("offset_mm");
					}
				}
				catch
				{
				}
				string text12;
				if (text10 == "Columns")
				{
					text12 = "Cột kết cấu";
				}
				else
				{
					text12 = ((!text10.Contains("Foundation")) ? "Lưới trục" : "Đài móng");
				}
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Đối tượng dim:", text12));
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Phương dim:", (!(text11 == "Both")) ? ("Phương " + text11) : "Cả 2 phương X & Y"));
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Khoảng cách Offset:", $"{value12} mm"));
				zGiXrVLqY0RqOFHf2kR5.PrimaryActionText = "Tự động Dim " + text12;
				zGiXrVLqY0RqOFHf2kR5.ActionKey = text;
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("revit_split_dimension", StringComparison.OrdinalIgnoreCase))
			{
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = true;
				zGiXrVLqY0RqOFHf2kR5.ActionCardTitle = "Tách chuỗi Dim Revit";
				zGiXrVLqY0RqOFHf2kR5.ActionCardStatus = "Sẵn sàng";
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Thao tác:", "Tách chuỗi Dimension theo phần tử chỉ định"));
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Tham số:", kpYvUgL1xlJChwce3FU7.ArgumentsJson));
				zGiXrVLqY0RqOFHf2kR5.PrimaryActionText = "Tách Dim";
				zGiXrVLqY0RqOFHf2kR5.ActionKey = text;
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("revit_beam_v1_introspect", StringComparison.OrdinalIgnoreCase) || text.Equals("revit_beam_v1_inspect", StringComparison.OrdinalIgnoreCase))
			{
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = false;
				zGiXrVLqY0RqOFHf2kR5.ActionKey = text;
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				if (string.IsNullOrWhiteSpace(zGiXrVLqY0RqOFHf2kR5.Content) || zGiXrVLqY0RqOFHf2kR5.Content.StartsWith("Da phan tich yeu cau") || zGiXrVLqY0RqOFHf2kR5.Content.StartsWith("Đã phân tích"))
				{
					zGiXrVLqY0RqOFHf2kR5.Content = "Đang kết nối & đọc thông tin nhịp, gối đỡ, dầm phụ và cấu hình cốt thép từ Tool Vẽ Thép Dầm V1...";
				}
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("revit_beam_v1_mutate", StringComparison.OrdinalIgnoreCase))
			{
				bool flag = (zGiXrVLqY0RqOFHf2kR5.HasActionCard = SPGLW13IQLj(text, kpYvUgL1xlJChwce3FU7.ArgumentsJson));
				zGiXrVLqY0RqOFHf2kR5.ActionCardTitle = "Tool Vẽ Thép Dầm V1 — Biến Đổi Không Ràng Buộc (Nhịp / Gối / Thép / Đai)";
				zGiXrVLqY0RqOFHf2kR5.ActionCardStatus = ((!flag) ? "Canvas V1" : "Tạo 3D Revit");
				zGiXrVLqY0RqOFHf2kR5.PrimaryActionText = "Thực thi trên Tool Dầm V1";
				zGiXrVLqY0RqOFHf2kR5.ActionKey = text;
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				if (!flag && (string.IsNullOrWhiteSpace(zGiXrVLqY0RqOFHf2kR5.Content) || zGiXrVLqY0RqOFHf2kR5.Content.StartsWith("Da phan tich yeu cau") || zGiXrVLqY0RqOFHf2kR5.Content.StartsWith("Đã phân tích")))
				{
					zGiXrVLqY0RqOFHf2kR5.Content = "Đang cập nhật trực tiếp cấu hình cốt thép & hình học trên Tool Vẽ Thép Dầm V1...";
				}
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("revit_beam_v1_execute", StringComparison.OrdinalIgnoreCase))
			{
				bool flag3 = SPGLW13IQLj(text, kpYvUgL1xlJChwce3FU7.ArgumentsJson);
				string text13 = "execute";
				try
				{
					JObject jObject5 = JObject.Parse(kpYvUgL1xlJChwce3FU7.ArgumentsJson);
					text13 = jObject5.Value<string>("action") ?? jObject5.Value<string>("mode") ?? text13;
				}
				catch
				{
				}
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = flag3;
				zGiXrVLqY0RqOFHf2kR5.ActionCardTitle = "Tool Vẽ Thép Dầm V1 — Thực Thi Hành Động (" + text13 + ")";
				zGiXrVLqY0RqOFHf2kR5.ActionCardStatus = ((!flag3) ? "Canvas V1" : "Chờ thực thi");
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Hành động:", text13));
				zGiXrVLqY0RqOFHf2kR5.PrimaryActionText = "Thực hiện trên Tool Dầm V1";
				zGiXrVLqY0RqOFHf2kR5.ActionKey = text;
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				if (!flag3 && (string.IsNullOrWhiteSpace(zGiXrVLqY0RqOFHf2kR5.Content) || zGiXrVLqY0RqOFHf2kR5.Content.StartsWith("Da phan tich yeu cau") || zGiXrVLqY0RqOFHf2kR5.Content.StartsWith("Đã phân tích")))
				{
					zGiXrVLqY0RqOFHf2kR5.Content = "Đang thực thi tác vụ '" + text13 + "' trên Tool Vẽ Thép Dầm V1...";
				}
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("revit_beam_v1_quick_layout", StringComparison.OrdinalIgnoreCase) || text.Equals("revit_detail_beam_rebar", StringComparison.OrdinalIgnoreCase))
			{
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = true;
				zGiXrVLqY0RqOFHf2kR5.ActionCardTitle = "Tool Vẽ Thép Dầm V1 — Bố Trí Thép & Tạo 3D";
				zGiXrVLqY0RqOFHf2kR5.ActionCardStatus = "Chuẩn Tool V1";
				string text14 = "2D18";
				string text15 = "2D18";
				string text16 = "Không";
				string text17 = "Không";
				string text18 = "D8a100/200";
				string string_27 = "Dầm đang chọn";
				try
				{
					JObject jObject6 = JObject.Parse(kpYvUgL1xlJChwce3FU7.ArgumentsJson);
					if (jObject6["top_bars"] != null)
					{
						text14 = jObject6.Value<string>("top_bars") ?? text14;
					}
					if (jObject6["bot_bars"] != null)
					{
						text15 = jObject6.Value<string>("bot_bars") ?? text14;
					}
					if (jObject6["top_add_bars"] != null)
					{
						text16 = jObject6.Value<string>("top_add_bars") ?? "Không";
					}
					if (jObject6["bot_add_bars"] != null)
					{
						text17 = jObject6.Value<string>("bot_add_bars") ?? "Không";
					}
					if (jObject6["stirrups"] == null)
					{
						if (jObject6["stirrup_spec"] != null)
						{
							text18 = jObject6.Value<string>("stirrup_spec") ?? text18;
						}
					}
					else
					{
						text18 = jObject6.Value<string>("stirrups") ?? text18;
					}
					if (!(jObject6["beam_marks"] is JArray { Count: >0 } jArray))
					{
						if (!string.IsNullOrWhiteSpace(jObject6.Value<string>("level_name")))
						{
							string_27 = "Tầng " + jObject6.Value<string>("level_name");
						}
					}
					else
					{
						string_27 = string.Join(", ", jArray.Select((JToken x) => x.ToString()));
					}
				}
				catch
				{
				}
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Đối tượng dầm:", string_27));
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Thép chủ (Trên / Dưới):", text14 + "  /  " + text15));
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Gia cường (Gối / Nhịp):", text16 + "  /  " + text17));
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Thép đai:", text18));
				zGiXrVLqY0RqOFHf2kR5.PrimaryActionText = "Áp dụng trên Tool V1 & Tạo 3D";
				zGiXrVLqY0RqOFHf2kR5.ActionKey = text;
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("revit_beam_v1_detail_spans", StringComparison.OrdinalIgnoreCase))
			{
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = true;
				zGiXrVLqY0RqOFHf2kR5.ActionCardTitle = "Tool Vẽ Thép Dầm V1 — Tinh Chỉnh Chi Tiết Gối / Nhịp / MCN";
				zGiXrVLqY0RqOFHf2kR5.ActionCardStatus = "Tab 2 Chi Tiết";
				string string_28 = "Dầm đang chọn";
				try
				{
					JObject jObject7 = JObject.Parse(kpYvUgL1xlJChwce3FU7.ArgumentsJson);
					if (!string.IsNullOrWhiteSpace(jObject7.Value<string>("beam_mark")))
					{
						string_28 = jObject7.Value<string>("beam_mark");
					}
				}
				catch
				{
				}
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Nhóm dầm:", string_28));
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Chế độ:", "Tinh chỉnh riêng từng Gối / Nhịp / Mặt cắt ngang"));
				zGiXrVLqY0RqOFHf2kR5.PrimaryActionText = "Thực thi tinh chỉnh trên V1";
				zGiXrVLqY0RqOFHf2kR5.ActionKey = text;
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("revit_beam_v1_modify_supports", StringComparison.OrdinalIgnoreCase))
			{
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = true;
				zGiXrVLqY0RqOFHf2kR5.ActionCardTitle = "Tool Vẽ Thép Dầm V1 — Chỉnh Gối Đỡ / Dầm Phụ (DP) / Chế Độ";
				zGiXrVLqY0RqOFHf2kR5.ActionCardStatus = "Tab 1 & Kết Cấu";
				string text19 = "convert_to_dp";
				try
				{
					text19 = JObject.Parse(kpYvUgL1xlJChwce3FU7.ArgumentsJson).Value<string>("action") ?? text19;
				}
				catch
				{
				}
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Thao tác:", text19));
				zGiXrVLqY0RqOFHf2kR5.PrimaryActionText = "Cập nhật Gối / Dầm phụ";
				zGiXrVLqY0RqOFHf2kR5.ActionKey = text;
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("revit_beam_v1_config_and_preview", StringComparison.OrdinalIgnoreCase))
			{
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = false;
				zGiXrVLqY0RqOFHf2kR5.ActionKey = text;
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				if (string.IsNullOrWhiteSpace(zGiXrVLqY0RqOFHf2kR5.Content) || zGiXrVLqY0RqOFHf2kR5.Content.StartsWith("Da phan tich yeu cau") || zGiXrVLqY0RqOFHf2kR5.Content.StartsWith("Đã phân tích"))
				{
					zGiXrVLqY0RqOFHf2kR5.Content = "Đang đồng bộ cài đặt & kết xuất hình ảnh Canvas Tool Vẽ Thép Dầm V1...";
				}
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("revit_beam_v1_generate_and_export", StringComparison.OrdinalIgnoreCase))
			{
				string text20 = "create_3d_rebar";
				try
				{
					text20 = JObject.Parse(kpYvUgL1xlJChwce3FU7.ArgumentsJson).Value<string>("mode") ?? text20;
				}
				catch
				{
				}
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = true;
				zGiXrVLqY0RqOFHf2kR5.ActionCardTitle = text20 switch
				{
					"export_drafting_sheet" => "Tool Dầm V1 — Xuất Bản Vẽ Shop sang Drafting View & Sheet", 
					"create_revit_mcd_mcn" => "Tool Dầm V1 — Tạo View MCD + MCN & Auto Dim/Tag", 
					"export_autocad_dwg" => "Tool Dầm V1 — Xuất Bản Vẽ AutoCAD chuẩn Iso_HT.dwg", 
					"export_excel_schedule" => "Tool Dầm V1 — Xuất Bảng Thống Kê Thép Dầm (.xlsx)", 
					_ => "Tool Dầm V1 — Khởi Tạo Cốt Thép 3D Revit", 
				};
				zGiXrVLqY0RqOFHf2kR5.ActionCardStatus = "Tab 3 & Tab 4";
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Chế độ xuất:", text20));
				zGiXrVLqY0RqOFHf2kR5.PrimaryActionText = "Thực hiện trên Tool V1";
				zGiXrVLqY0RqOFHf2kR5.ActionKey = text;
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("revit_column_v1_inspect", StringComparison.OrdinalIgnoreCase))
			{
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = false;
				zGiXrVLqY0RqOFHf2kR5.ActionKey = text;
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				if (string.IsNullOrWhiteSpace(zGiXrVLqY0RqOFHf2kR5.Content) || zGiXrVLqY0RqOFHf2kR5.Content.StartsWith("Da phan tich yeu cau") || zGiXrVLqY0RqOFHf2kR5.Content.StartsWith("Đã phân tích"))
				{
					zGiXrVLqY0RqOFHf2kR5.Content = "Đang kết nối & quét dữ liệu các tầng cột, nút giao sàn và hàm lượng thép từ Tool Vẽ Thép Cột V1...";
				}
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("revit_column_v1_modify_boundaries", StringComparison.OrdinalIgnoreCase))
			{
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = true;
				zGiXrVLqY0RqOFHf2kR5.ActionCardTitle = "Tool Vẽ Thép Cột V1 — Điều Chỉnh Nút Sàn (LevelBoundaries)";
				zGiXrVLqY0RqOFHf2kR5.ActionCardStatus = "Nút Giao Dầm-Sàn";
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Chế độ:", "Bỏ qua sàn / Đi thẳng thép / Không nối so le"));
				zGiXrVLqY0RqOFHf2kR5.PrimaryActionText = "Cập nhật Nút Sàn trên Tool V1";
				zGiXrVLqY0RqOFHf2kR5.ActionKey = text;
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("revit_column_v1_quick_layout", StringComparison.OrdinalIgnoreCase) || text.Equals("revit_detail_column_rebar", StringComparison.OrdinalIgnoreCase))
			{
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = true;
				zGiXrVLqY0RqOFHf2kR5.ActionCardTitle = "Tool Vẽ Thép Cột V1 — Bố Trí Thép & Tạo 3D Revit";
				zGiXrVLqY0RqOFHf2kR5.ActionCardStatus = "TCVN 5574:2018";
				string text21 = "Theo cấu hình đề xuất";
				string text22 = "D8a100/200";
				string text23 = "Tự động";
				string value13 = "Chân cột (So le 50%)";
				string string_29 = "Tôn trọng tùy chọn cửa sổ V1";
				double value14 = 30.0;
				try
				{
					JObject jObject8 = JObject.Parse(kpYvUgL1xlJChwce3FU7.ArgumentsJson);
					if (!((jObject8["column_configs"] ?? jObject8["section_rules"]) is JArray { Count: >0 } jArray2))
					{
						if (string.IsNullOrWhiteSpace(jObject8.Value<string>("main_bar_spec")))
						{
							if (string.IsNullOrWhiteSpace(jObject8.Value<string>("corner_bars")))
							{
								if (jObject8["nb"] != null || jObject8["nh"] != null)
								{
									text21 = string.Format("Lưới {0}×{1} ({2})", jObject8.Value<int?>("nb") ?? 2, jObject8.Value<int?>("nh") ?? 2, jObject8.Value<string>("corner_dia") ?? "D18");
								}
							}
							else
							{
								text21 = jObject8.Value<string>("corner_bars") + (string.IsNullOrWhiteSpace(jObject8.Value<string>("side_bars")) ? string.Empty : ("+" + jObject8.Value<string>("side_bars")));
							}
						}
						else
						{
							text21 = jObject8.Value<string>("main_bar_spec");
						}
					}
					else
					{
						List<string> list2 = new List<string>();
						int num3 = 0;
						foreach (JToken item in jArray2)
						{
							if (item is JObject jObject9)
							{
								num3++;
								string text24 = jObject9.Value<string>("target_section") ?? jObject9.Value<string>("section") ?? ("Nhóm #" + num3);
								string text25 = jObject9.Value<string>("main_bar_spec") ?? jObject9.Value<string>("main_bars") ?? (string.IsNullOrWhiteSpace(jObject9.Value<string>("corner_bars")) ? "Tùy chỉnh" : (jObject9.Value<string>("corner_bars") + (string.IsNullOrWhiteSpace(jObject9.Value<string>("side_bars")) ? string.Empty : ("+" + jObject9.Value<string>("side_bars")))));
								list2.Add(text24 + ": " + text25);
							}
						}
						if (list2.Count > 0)
						{
							text21 = string.Join(" | ", list2);
						}
					}
					string text26 = wNTLWgY8jYK(jObject8.Value<string>("prefer_axis"), jObject8.Value<bool?>("prefer_long_side"));
					if (!string.IsNullOrWhiteSpace(text26))
					{
						text21 = text21 + " (" + text26 + ")";
					}
					if (string.IsNullOrWhiteSpace(jObject8.Value<string>("stirrup_spec")))
					{
						if (!string.IsNullOrWhiteSpace(jObject8.Value<string>("stirrups")))
						{
							text22 = jObject8.Value<string>("stirrups");
						}
					}
					else
					{
						text22 = jObject8.Value<string>("stirrup_spec");
					}
					if (!string.IsNullOrWhiteSpace(jObject8.Value<string>("auto_section_stirrup")))
					{
						text23 = jObject8.Value<string>("auto_section_stirrup");
					}
					if (!string.IsNullOrWhiteSpace(jObject8.Value<string>("splice_position")))
					{
						value13 = jObject8.Value<string>("splice_position");
					}
					if (jObject8["cover_mm"] != null)
					{
						value14 = jObject8.Value<double>("cover_mm");
					}
					string_29 = EsmLWKkrM1Q(jObject8);
				}
				catch
				{
				}
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Phương án thép chủ:", text21));
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Thép đai chính / Đai phụ:", text22 + "  /  " + text23));
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Vị trí nối & Bảo vệ:", $"{value13} (Cover {value14}mm)"));
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Chế độ 3D:", string_29));
				zGiXrVLqY0RqOFHf2kR5.PrimaryActionText = "Duyệt & Thực hiện";
				zGiXrVLqY0RqOFHf2kR5.ActionKey = text;
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("revit_column_v1_detail_stories", StringComparison.OrdinalIgnoreCase))
			{
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = true;
				zGiXrVLqY0RqOFHf2kR5.ActionCardTitle = "Tool Vẽ Thép Cột V1 — Tinh Chỉnh Chi Tiết Từng Tầng / Mặt Cắt";
				zGiXrVLqY0RqOFHf2kR5.ActionCardStatus = "Tab Chi Tiết Cột";
				string string_30 = "Nhóm cột mục tiêu";
				try
				{
					JObject jObject10 = JObject.Parse(kpYvUgL1xlJChwce3FU7.ArgumentsJson);
					if (string.IsNullOrWhiteSpace(jObject10.Value<string>("column_mark")))
					{
						if (string.IsNullOrWhiteSpace(jObject10.Value<string>("target_section")))
						{
							if (jObject10["column_marks"] is JArray { Count: >0 } jArray3)
							{
								string_30 = string.Join(", ", jArray3.Select((JToken x) => x.ToString()));
							}
						}
						else
						{
							string_30 = "Tiết diện " + jObject10.Value<string>("target_section");
						}
					}
					else
					{
						string_30 = jObject10.Value<string>("column_mark");
					}
				}
				catch
				{
				}
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Cột mục tiêu:", string_30));
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Thao tác:", "Tinh chỉnh thép chủ, đai & đai C/lồng kín theo tầng"));
				zGiXrVLqY0RqOFHf2kR5.PrimaryActionText = "Duyệt & Thực hiện";
				zGiXrVLqY0RqOFHf2kR5.ActionKey = text;
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("revit_column_v1_manage_3d_rebar", StringComparison.OrdinalIgnoreCase))
			{
				string text27 = "create_3d";
				try
				{
					text27 = JObject.Parse(kpYvUgL1xlJChwce3FU7.ArgumentsJson).Value<string>("action") ?? text27;
				}
				catch
				{
				}
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = true;
				zGiXrVLqY0RqOFHf2kR5.ActionCardTitle = "Tool Vẽ Thép Cột V1 — Quản Lý Thép 3D & Cấu Hình JSON";
				zGiXrVLqY0RqOFHf2kR5.ActionCardStatus = "Sẵn sàng";
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Thao tác:", text27));
				zGiXrVLqY0RqOFHf2kR5.PrimaryActionText = "Thực hiện trên Tool Cột V1";
				zGiXrVLqY0RqOFHf2kR5.ActionKey = text;
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("revit_column_v1_export_shop_drawing", StringComparison.OrdinalIgnoreCase))
			{
				string text28 = "preview_canvas";
				string text29 = "SingleColumnDetailed";
				try
				{
					JObject jObject11 = JObject.Parse(kpYvUgL1xlJChwce3FU7.ArgumentsJson);
					text28 = jObject11.Value<string>("mode") ?? text28;
					text29 = jObject11.Value<string>("shop_layout_mode") ?? text29;
				}
				catch
				{
				}
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = text28 != "preview_canvas";
				zGiXrVLqY0RqOFHf2kR5.ActionCardTitle = text28 switch
				{
					"export_drafting_sheet" => "Tool Cột V1 — Xuất Bản Vẽ Shop sang Drafting View & Sheet", 
					"create_revit_mcd_mcn" => "Tool Cột V1 — Tạo View MCD + MCN 3D & Auto Dim/Tag", 
					"export_autocad_dwg" => "Tool Cột V1 — Xuất Bản Vẽ AutoCAD chuẩn Iso_HT.dwg", 
					"export_excel_schedule" => "Tool Cột V1 — Xuất Bảng Thống Kê Thép Cột (.xlsx)", 
					_ => "Tool Cột V1 — Kết Xuất Bản Vẽ Shop 2D", 
				};
				zGiXrVLqY0RqOFHf2kR5.ActionCardStatus = ((!(text29 == "MultiColumnMatrix")) ? "Chi Tiết MCD + MCN" : "Ma Trận Cột × Tầng");
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Chế độ xuất:", text28));
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Kiểu bản vẽ:", text29));
				zGiXrVLqY0RqOFHf2kR5.PrimaryActionText = "Thực hiện Xuất Bản Vẽ Cột";
				zGiXrVLqY0RqOFHf2kR5.ActionKey = text;
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("revit_foundation_v1_introspect", StringComparison.OrdinalIgnoreCase) || text.Equals("revit_foundation_v1_inspect", StringComparison.OrdinalIgnoreCase))
			{
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = false;
				zGiXrVLqY0RqOFHf2kR5.ActionKey = text;
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				if (string.IsNullOrWhiteSpace(zGiXrVLqY0RqOFHf2kR5.Content) || zGiXrVLqY0RqOFHf2kR5.Content.StartsWith("Da phan tich yeu cau") || zGiXrVLqY0RqOFHf2kR5.Content.StartsWith("Đã phân tích"))
				{
					zGiXrVLqY0RqOFHf2kR5.Content = "Đang kết nối & đọc dữ liệu hình học đài móng, cọc, cổ cột và cốt thép từ Tool Móng Cọc V1...";
				}
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("revit_foundation_v1_mutate", StringComparison.OrdinalIgnoreCase) || text.Equals("revit_foundation_v1_modify_geometry", StringComparison.OrdinalIgnoreCase))
			{
				bool flag4 = (zGiXrVLqY0RqOFHf2kR5.HasActionCard = SPGLW13IQLj(text, kpYvUgL1xlJChwce3FU7.ArgumentsJson));
				zGiXrVLqY0RqOFHf2kR5.ActionCardTitle = ((!text.Equals("revit_foundation_v1_mutate", StringComparison.OrdinalIgnoreCase)) ? "Tool Vẽ Thép Móng Cọc V1 — Điều Chỉnh Hình Học, Cover & Trục Rải" : "Tool Vẽ Thép Móng Cọc V1 — Biến Đổi Không Ràng Buộc (7 Lớp Thép / Cấu Hình)");
				zGiXrVLqY0RqOFHf2kR5.ActionCardStatus = ((!flag4) ? "Canvas V1" : "Tạo 3D Revit");
				zGiXrVLqY0RqOFHf2kR5.PrimaryActionText = "Thực thi trên Tool Móng V1";
				zGiXrVLqY0RqOFHf2kR5.ActionKey = text;
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				if (!flag4 && (string.IsNullOrWhiteSpace(zGiXrVLqY0RqOFHf2kR5.Content) || zGiXrVLqY0RqOFHf2kR5.Content.StartsWith("Da phan tich yeu cau") || zGiXrVLqY0RqOFHf2kR5.Content.StartsWith("Đã phân tích")))
				{
					zGiXrVLqY0RqOFHf2kR5.Content = "Đang cập nhật cấu hình hình học & cốt thép trên Tool Vẽ Thép Móng Cọc V1...";
				}
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("revit_foundation_v1_execute", StringComparison.OrdinalIgnoreCase))
			{
				bool flag6 = SPGLW13IQLj(text, kpYvUgL1xlJChwce3FU7.ArgumentsJson);
				string text30 = "execute";
				try
				{
					JObject jObject12 = JObject.Parse(kpYvUgL1xlJChwce3FU7.ArgumentsJson);
					text30 = jObject12.Value<string>("action") ?? jObject12.Value<string>("mode") ?? text30;
				}
				catch
				{
				}
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = flag6;
				zGiXrVLqY0RqOFHf2kR5.ActionCardTitle = "Tool Vẽ Thép Móng Cọc V1 — Thực Thi Hành Động (" + text30 + ")";
				zGiXrVLqY0RqOFHf2kR5.ActionCardStatus = ((!flag6) ? "Canvas V1" : "Chờ thực thi");
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Hành động:", text30));
				zGiXrVLqY0RqOFHf2kR5.PrimaryActionText = "Thực hiện trên Tool Móng V1";
				zGiXrVLqY0RqOFHf2kR5.ActionKey = text;
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				if (!flag6 && (string.IsNullOrWhiteSpace(zGiXrVLqY0RqOFHf2kR5.Content) || zGiXrVLqY0RqOFHf2kR5.Content.StartsWith("Da phan tich yeu cau") || zGiXrVLqY0RqOFHf2kR5.Content.StartsWith("Đã phân tích")))
				{
					zGiXrVLqY0RqOFHf2kR5.Content = "Đang thực thi tác vụ '" + text30 + "' trên Tool Vẽ Thép Móng Cọc V1...";
				}
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("revit_foundation_v1_quick_layout", StringComparison.OrdinalIgnoreCase) || text.Equals("revit_foundation_v1_detail_layers", StringComparison.OrdinalIgnoreCase) || text.Equals("revit_detail_foundation_rebar", StringComparison.OrdinalIgnoreCase))
			{
				bool flag7 = SPGLW13IQLj(text, kpYvUgL1xlJChwce3FU7.ArgumentsJson);
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = true;
				zGiXrVLqY0RqOFHf2kR5.ActionCardTitle = ((!text.Equals("revit_foundation_v1_detail_layers", StringComparison.OrdinalIgnoreCase)) ? "Tool Vẽ Thép Móng Cọc V1 — Bố Trí Thép Đài Móng & Cọc" : "Tool Vẽ Thép Móng Cọc V1 — Tinh Chỉnh Chi Tiết Lớp Thép");
				zGiXrVLqY0RqOFHf2kR5.ActionCardStatus = ((!flag7) ? "Canvas Preview V1" : "Tạo 3D Revit (TCVN 5574:2018)");
				string text31 = "Theo cấu hình V1";
				string text32 = "Theo cấu hình V1";
				string text33 = "Giữ nguyên";
				double value15 = 70.0;
				double value16 = 50.0;
				try
				{
					JObject jObject13 = JObject.Parse(kpYvUgL1xlJChwce3FU7.ArgumentsJson);
					text31 = jObject13.Value<string>("bot_x") ?? jObject13.Value<string>("x_bars") ?? text31;
					text32 = jObject13.Value<string>("bot_y") ?? jObject13.Value<string>("y_bars") ?? text31;
					text33 = jObject13.Value<string>("top_x") ?? text33;
					if (jObject13["cover_bottom_mm"] == null)
					{
						if (jObject13["cover"] != null)
						{
							value15 = jObject13.Value<double>("cover");
						}
					}
					else
					{
						value15 = jObject13.Value<double>("cover_bottom_mm");
					}
					if (jObject13["cover_side_mm"] == null)
					{
						if (jObject13["cover"] != null)
						{
							value16 = jObject13.Value<double>("cover");
						}
					}
					else
					{
						value16 = jObject13.Value<double>("cover_side_mm");
					}
				}
				catch
				{
				}
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Lưới đáy X / Y:", text31 + "  /  " + text32));
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Lưới trên:", text33));
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Lớp bảo vệ đáy / bên:", $"{value15}/{value16} mm"));
				zGiXrVLqY0RqOFHf2kR5.PrimaryActionText = ((!flag7) ? "Áp dụng trên Canvas V1" : "Rải Thép Móng 3D vào Revit");
				zGiXrVLqY0RqOFHf2kR5.ActionKey = text;
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("revit_foundation_v1_manage_3d_rebar", StringComparison.OrdinalIgnoreCase))
			{
				string text34 = "create_3d";
				try
				{
					text34 = JObject.Parse(kpYvUgL1xlJChwce3FU7.ArgumentsJson).Value<string>("action") ?? text34;
				}
				catch
				{
				}
				bool flag8 = (zGiXrVLqY0RqOFHf2kR5.HasActionCard = SPGLW13IQLj(text, kpYvUgL1xlJChwce3FU7.ArgumentsJson));
				zGiXrVLqY0RqOFHf2kR5.ActionCardTitle = "Tool Vẽ Thép Móng Cọc V1 — Quản Lý Thép 3D & Cấu Hình (.mbcfg/.mbtpl)";
				zGiXrVLqY0RqOFHf2kR5.ActionCardStatus = ((!flag8) ? "Sẵn sàng" : "Chờ thực thi");
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Thao tác:", text34));
				zGiXrVLqY0RqOFHf2kR5.PrimaryActionText = "Thực hiện trên Tool Móng V1";
				zGiXrVLqY0RqOFHf2kR5.ActionKey = text;
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("revit_foundation_v1_export_shop_drawing", StringComparison.OrdinalIgnoreCase))
			{
				string text35 = "revit_3d_sheets";
				try
				{
					text35 = JObject.Parse(kpYvUgL1xlJChwce3FU7.ArgumentsJson).Value<string>("mode") ?? text35;
				}
				catch
				{
				}
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = !string.Equals(text35, "preview_canvas", StringComparison.OrdinalIgnoreCase);
				zGiXrVLqY0RqOFHf2kR5.ActionCardTitle = text35 switch
				{
					"drafting_view" => "Tool Móng V1 — Xuất Revit Drafting View 2D", 
					"revit_sheet" => "Tool Móng V1 — Xuất Drafting View & Dàn Sheet Revit", 
					"autocad_dwg" => "Tool Móng V1 — Xuất AutoCAD chuẩn Iso_HT.dwg", 
					"excel" => "Tool Móng V1 — Xuất Bảng Thống Kê Thép Móng (.xlsx)", 
					"hybrid" => "Tool Móng V1 — Xuất Hybrid (Revit 3D + AutoCAD + Excel)", 
					_ => "Tool Móng V1 — Tạo Thép 3D + MBCT + MCN & Dàn Sheet Revit", 
				};
				zGiXrVLqY0RqOFHf2kR5.ActionCardStatus = "Hồ Sơ Móng Cọc";
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Chế độ xuất:", text35));
				zGiXrVLqY0RqOFHf2kR5.PrimaryActionText = "Thực hiện Xuất Bản Vẽ Móng";
				zGiXrVLqY0RqOFHf2kR5.ActionKey = text;
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("revit_detail_slab_rebar", StringComparison.OrdinalIgnoreCase))
			{
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = true;
				zGiXrVLqY0RqOFHf2kR5.ActionCardTitle = "Bố trí Thép Sàn Revit";
				zGiXrVLqY0RqOFHf2kR5.ActionCardStatus = "TCVN 5574:2018";
				string string_31 = "D10a150";
				string string_32 = "D10a150";
				double value17 = 20.0;
				try
				{
					JObject jObject14 = JObject.Parse(kpYvUgL1xlJChwce3FU7.ArgumentsJson);
					if (jObject14["bottom_x_spec"] != null)
					{
						string_31 = jObject14.Value<string>("bottom_x_spec") ?? "D10a150";
					}
					if (jObject14["bottom_y_spec"] != null)
					{
						string_32 = jObject14.Value<string>("bottom_y_spec") ?? "D10a150";
					}
					if (jObject14["cover_mm"] != null)
					{
						value17 = jObject14.Value<double>("cover_mm");
					}
				}
				catch
				{
				}
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Thép đáy phương X:", string_31));
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Thép đáy phương Y:", string_32));
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Lớp bảo vệ:", $"{value17} mm"));
				zGiXrVLqY0RqOFHf2kR5.PrimaryActionText = "Rải Thép Sàn vào Revit";
				zGiXrVLqY0RqOFHf2kR5.ActionKey = text;
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("revit_create_column", StringComparison.OrdinalIgnoreCase) || text.Equals("revit_create_columns_batch", StringComparison.OrdinalIgnoreCase))
			{
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = true;
				zGiXrVLqY0RqOFHf2kR5.ActionCardTitle = "Dựng Cột kết cấu Revit";
				zGiXrVLqY0RqOFHf2kR5.ActionCardStatus = "Sẵn sàng";
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Thao tác:", "Dựng hệ cột kết cấu"));
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Tọa độ & Tiết diện:", kpYvUgL1xlJChwce3FU7.ArgumentsJson));
				zGiXrVLqY0RqOFHf2kR5.PrimaryActionText = "Dựng Cột vào Revit";
				zGiXrVLqY0RqOFHf2kR5.ActionKey = text;
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("revit_create_beam", StringComparison.OrdinalIgnoreCase) || text.Equals("revit_create_beams_batch", StringComparison.OrdinalIgnoreCase))
			{
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = true;
				zGiXrVLqY0RqOFHf2kR5.ActionCardTitle = "Dựng Dầm / Đà kiềng Revit";
				zGiXrVLqY0RqOFHf2kR5.ActionCardStatus = "Sẵn sàng";
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Thao tác:", "Dựng hệ dầm / đà kiềng"));
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Tọa độ & Tiết diện:", kpYvUgL1xlJChwce3FU7.ArgumentsJson));
				zGiXrVLqY0RqOFHf2kR5.PrimaryActionText = "Dựng Dầm vào Revit";
				zGiXrVLqY0RqOFHf2kR5.ActionKey = text;
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("revit_create_floor", StringComparison.OrdinalIgnoreCase) || text.Equals("revit_create_floors_batch", StringComparison.OrdinalIgnoreCase))
			{
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = true;
				zGiXrVLqY0RqOFHf2kR5.ActionCardTitle = "Dựng Bản Sàn Revit";
				zGiXrVLqY0RqOFHf2kR5.ActionCardStatus = "Sẵn sàng";
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Thao tác:", "Dựng bản sàn kết cấu"));
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Thông số:", kpYvUgL1xlJChwce3FU7.ArgumentsJson));
				zGiXrVLqY0RqOFHf2kR5.PrimaryActionText = "Dựng Sàn vào Revit";
				zGiXrVLqY0RqOFHf2kR5.ActionKey = text;
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("revit_create_foundation", StringComparison.OrdinalIgnoreCase))
			{
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = true;
				zGiXrVLqY0RqOFHf2kR5.ActionCardTitle = "Dựng Đài Móng Revit";
				zGiXrVLqY0RqOFHf2kR5.ActionCardStatus = "Sẵn sàng";
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Thao tác:", "Dựng đài móng kết cấu"));
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Thông số:", kpYvUgL1xlJChwce3FU7.ArgumentsJson));
				zGiXrVLqY0RqOFHf2kR5.PrimaryActionText = "Dựng Móng vào Revit";
				zGiXrVLqY0RqOFHf2kR5.ActionKey = text;
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("revit_create_wall", StringComparison.OrdinalIgnoreCase))
			{
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = true;
				zGiXrVLqY0RqOFHf2kR5.ActionCardTitle = "Dựng Tường / Vách Revit";
				zGiXrVLqY0RqOFHf2kR5.ActionCardStatus = "Sẵn sàng";
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Thao tác:", "Dựng tường / vách kết cấu"));
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Thông số:", kpYvUgL1xlJChwce3FU7.ArgumentsJson));
				zGiXrVLqY0RqOFHf2kR5.PrimaryActionText = "Dựng Tường vào Revit";
				zGiXrVLqY0RqOFHf2kR5.ActionKey = text;
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("revit_create_shaft_opening", StringComparison.OrdinalIgnoreCase))
			{
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = true;
				zGiXrVLqY0RqOFHf2kR5.ActionCardTitle = "Tạo Lỗ Mở Thông Tầng Revit";
				zGiXrVLqY0RqOFHf2kR5.ActionCardStatus = "Sẵn sàng";
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Thao tác:", "Tạo Shaft Opening xuyên các tầng"));
				zGiXrVLqY0RqOFHf2kR5.PrimaryActionText = "Tạo Lỗ Mở";
				zGiXrVLqY0RqOFHf2kR5.ActionKey = text;
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("revit_create_level", StringComparison.OrdinalIgnoreCase) || text.Equals("revit_create_grid", StringComparison.OrdinalIgnoreCase))
			{
				bool flag10 = text.Contains("level");
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = true;
				zGiXrVLqY0RqOFHf2kR5.ActionCardTitle = ((!flag10) ? "Tạo Lưới Trục (Grid)" : "Tạo Cao Trình (Level)");
				zGiXrVLqY0RqOFHf2kR5.ActionCardStatus = "Sẵn sàng";
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Thông số:", kpYvUgL1xlJChwce3FU7.ArgumentsJson));
				zGiXrVLqY0RqOFHf2kR5.PrimaryActionText = ((!flag10) ? "Tạo Lưới Trục" : "Tạo Level");
				zGiXrVLqY0RqOFHf2kR5.ActionKey = text;
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("revit_delete_elements", StringComparison.OrdinalIgnoreCase))
			{
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = true;
				zGiXrVLqY0RqOFHf2kR5.ActionCardTitle = "Xóa Cấu Kiện Revit";
				zGiXrVLqY0RqOFHf2kR5.ActionCardStatus = "Cần xác nhận";
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Thao tác:", "Xóa các phần tử khỏi mô hình Revit"));
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Chi tiết:", kpYvUgL1xlJChwce3FU7.ArgumentsJson));
				zGiXrVLqY0RqOFHf2kR5.PrimaryActionText = "Xác nhận xóa phần tử";
				zGiXrVLqY0RqOFHf2kR5.ActionKey = text;
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("revit_move_element", StringComparison.OrdinalIgnoreCase))
			{
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = true;
				zGiXrVLqY0RqOFHf2kR5.ActionCardTitle = "Dịch chuyển cấu kiện";
				zGiXrVLqY0RqOFHf2kR5.ActionCardStatus = "Sẵn sàng";
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Thao tác:", "Dịch chuyển cấu kiện Revit"));
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Khoảng dịch:", kpYvUgL1xlJChwce3FU7.ArgumentsJson));
				zGiXrVLqY0RqOFHf2kR5.PrimaryActionText = "Thực hiện dịch chuyển";
				zGiXrVLqY0RqOFHf2kR5.ActionKey = text;
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("revit_rotate_element", StringComparison.OrdinalIgnoreCase))
			{
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = true;
				zGiXrVLqY0RqOFHf2kR5.ActionCardTitle = "Xoay cấu kiện Revit";
				zGiXrVLqY0RqOFHf2kR5.ActionCardStatus = "Sẵn sàng";
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Thao tác:", "Xoay cấu kiện quanh tâm"));
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Góc xoay:", kpYvUgL1xlJChwce3FU7.ArgumentsJson));
				zGiXrVLqY0RqOFHf2kR5.PrimaryActionText = "Thực hiện xoay";
				zGiXrVLqY0RqOFHf2kR5.ActionKey = text;
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("revit_copy_element", StringComparison.OrdinalIgnoreCase))
			{
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = true;
				zGiXrVLqY0RqOFHf2kR5.ActionCardTitle = "Sao chép cấu kiện Revit";
				zGiXrVLqY0RqOFHf2kR5.ActionCardStatus = "Sẵn sàng";
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Thao tác:", "Copy cấu kiện (khoảng cách hoặc tầng)"));
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Chi tiết:", kpYvUgL1xlJChwce3FU7.ArgumentsJson));
				zGiXrVLqY0RqOFHf2kR5.PrimaryActionText = "Thực hiện sao chép";
				zGiXrVLqY0RqOFHf2kR5.ActionKey = text;
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("revit_mirror_element", StringComparison.OrdinalIgnoreCase))
			{
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = true;
				zGiXrVLqY0RqOFHf2kR5.ActionCardTitle = "Lấy đối xứng cấu kiện";
				zGiXrVLqY0RqOFHf2kR5.ActionCardStatus = "Sẵn sàng";
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Thao tác:", "Lấy đối xứng qua trục / mặt phẳng"));
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Trục đối xứng:", kpYvUgL1xlJChwce3FU7.ArgumentsJson));
				zGiXrVLqY0RqOFHf2kR5.PrimaryActionText = "Thực hiện lấy đối xứng";
				zGiXrVLqY0RqOFHf2kR5.ActionKey = text;
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("revit_join_geometry", StringComparison.OrdinalIgnoreCase) || text.Equals("revit_unjoin_geometry", StringComparison.OrdinalIgnoreCase))
			{
				bool flag11 = text.Contains("join") && !text.Contains("unjoin");
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = true;
				zGiXrVLqY0RqOFHf2kR5.ActionCardTitle = ((!flag11) ? "Tách liên kết (Unjoin Geometry)" : "Nối hình học (Join Geometry)");
				zGiXrVLqY0RqOFHf2kR5.ActionCardStatus = "Sẵn sàng";
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Thao tác:", (!flag11) ? "Unjoin hình học" : "Join bê tông Dầm - Cột - Sàn"));
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Phạm vi:", kpYvUgL1xlJChwce3FU7.ArgumentsJson));
				zGiXrVLqY0RqOFHf2kR5.PrimaryActionText = ((!flag11) ? "Thực hiện Unjoin" : "Thực hiện Join");
				zGiXrVLqY0RqOFHf2kR5.ActionKey = text;
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("revit_align_elements", StringComparison.OrdinalIgnoreCase))
			{
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = true;
				zGiXrVLqY0RqOFHf2kR5.ActionCardTitle = "Căn chỉnh vị trí (Align)";
				zGiXrVLqY0RqOFHf2kR5.ActionCardStatus = "Sẵn sàng";
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Thao tác:", "Căn mép hoặc tim giữa 2 cấu kiện"));
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Thông số:", kpYvUgL1xlJChwce3FU7.ArgumentsJson));
				zGiXrVLqY0RqOFHf2kR5.PrimaryActionText = "Thực hiện Align";
				zGiXrVLqY0RqOFHf2kR5.ActionKey = text;
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("revit_create_text_note", StringComparison.OrdinalIgnoreCase))
			{
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = true;
				zGiXrVLqY0RqOFHf2kR5.ActionCardTitle = "Tạo ghi chú Text Revit";
				zGiXrVLqY0RqOFHf2kR5.ActionCardStatus = "Sẵn sàng";
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Thao tác:", "Đặt TextNote trên View"));
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Nội dung:", kpYvUgL1xlJChwce3FU7.ArgumentsJson));
				zGiXrVLqY0RqOFHf2kR5.PrimaryActionText = "Đặt TextNote vào View";
				zGiXrVLqY0RqOFHf2kR5.ActionKey = text;
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("revit_create_tag", StringComparison.OrdinalIgnoreCase))
			{
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = true;
				zGiXrVLqY0RqOFHf2kR5.ActionCardTitle = "Gắn nhãn (Tag) cấu kiện";
				zGiXrVLqY0RqOFHf2kR5.ActionCardStatus = "Sẵn sàng";
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Thao tác:", "Gắn Tag tự động trong Active View"));
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Chủng loại:", kpYvUgL1xlJChwce3FU7.ArgumentsJson));
				zGiXrVLqY0RqOFHf2kR5.PrimaryActionText = "Thực hiện gắn Tag";
				zGiXrVLqY0RqOFHf2kR5.ActionKey = text;
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("revit_isolate_elements", StringComparison.OrdinalIgnoreCase))
			{
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = true;
				zGiXrVLqY0RqOFHf2kR5.ActionCardTitle = "Hiển thị View (Isolate / Hide)";
				zGiXrVLqY0RqOFHf2kR5.ActionCardStatus = "Sẵn sàng";
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Thao tác:", "Cô lập / Ẩn phần tử trong View"));
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Chế độ:", kpYvUgL1xlJChwce3FU7.ArgumentsJson));
				zGiXrVLqY0RqOFHf2kR5.PrimaryActionText = "Cập nhật hiển thị View";
				zGiXrVLqY0RqOFHf2kR5.ActionKey = text;
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("fem_assign_beam_load", StringComparison.OrdinalIgnoreCase))
			{
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = true;
				zGiXrVLqY0RqOFHf2kR5.ActionCardTitle = "Gán tải dầm FEM 3D";
				zGiXrVLqY0RqOFHf2kR5.ActionCardStatus = "Sẵn sàng";
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Thao tác:", "Gán tải tường lên dầm"));
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Thông số:", kpYvUgL1xlJChwce3FU7.ArgumentsJson));
				zGiXrVLqY0RqOFHf2kR5.PrimaryActionText = "Gán tải dầm";
				zGiXrVLqY0RqOFHf2kR5.ActionKey = "fem_assign_beam_load";
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("fem_assign_slab_load", StringComparison.OrdinalIgnoreCase))
			{
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = true;
				zGiXrVLqY0RqOFHf2kR5.ActionCardTitle = "Gán tải sàn FEM 3D";
				zGiXrVLqY0RqOFHf2kR5.ActionCardStatus = "Sẵn sàng";
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Thao tác:", "Gán tĩnh tải/hoạt tải lên sàn"));
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Thông số:", kpYvUgL1xlJChwce3FU7.ArgumentsJson));
				zGiXrVLqY0RqOFHf2kR5.PrimaryActionText = "Gán tải sàn";
				zGiXrVLqY0RqOFHf2kR5.ActionKey = "fem_assign_slab_load";
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("fem_sync_from_revit", StringComparison.OrdinalIgnoreCase))
			{
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = true;
				zGiXrVLqY0RqOFHf2kR5.ActionCardTitle = "Đồng bộ Revit sang FEM 3D";
				zGiXrVLqY0RqOFHf2kR5.ActionCardStatus = "Sẵn sàng";
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Nguồn:", "Mô hình Revit hiện hành"));
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Đích:", "FEM 3D HT-Analysis Engine"));
				zGiXrVLqY0RqOFHf2kR5.PrimaryActionText = "Đồng bộ sang FEM";
				zGiXrVLqY0RqOFHf2kR5.ActionKey = "fem_sync_from_revit";
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = "{}";
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("fem_check_model", StringComparison.OrdinalIgnoreCase))
			{
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = true;
				zGiXrVLqY0RqOFHf2kR5.ActionCardTitle = "Kiểm tra mô hình & Tự ngàm chân cột";
				zGiXrVLqY0RqOFHf2kR5.ActionCardStatus = "Sẵn sàng";
				zGiXrVLqY0RqOFHf2kR5.PrimaryActionText = "Kiểm tra mô hình";
				zGiXrVLqY0RqOFHf2kR5.ActionKey = "fem_check_model";
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("fem_run_analysis", StringComparison.OrdinalIgnoreCase))
			{
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = true;
				zGiXrVLqY0RqOFHf2kR5.ActionCardTitle = "Giải phân tích kết cấu 3D FEM (Solver F5)";
				zGiXrVLqY0RqOFHf2kR5.ActionCardStatus = "Sẵn sàng";
				zGiXrVLqY0RqOFHf2kR5.PrimaryActionText = "Chạy phân tích FEM";
				zGiXrVLqY0RqOFHf2kR5.ActionKey = "fem_run_analysis";
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("fem_calculate_rebar", StringComparison.OrdinalIgnoreCase))
			{
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = true;
				zGiXrVLqY0RqOFHf2kR5.ActionCardTitle = "Tính toán cốt thép TCVN 5574:2018 (Dầm, Cột, Sàn)";
				zGiXrVLqY0RqOFHf2kR5.ActionCardStatus = "TCVN 5574:2018";
				zGiXrVLqY0RqOFHf2kR5.PrimaryActionText = "Tính cốt thép";
				zGiXrVLqY0RqOFHf2kR5.ActionKey = "fem_calculate_rebar";
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("fem_push_rebar_to_revit", StringComparison.OrdinalIgnoreCase))
			{
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = true;
				zGiXrVLqY0RqOFHf2kR5.ActionCardTitle = "Đồng bộ kết quả cốt thép sang Revit BIM";
				zGiXrVLqY0RqOFHf2kR5.ActionCardStatus = "Sẵn sàng";
				zGiXrVLqY0RqOFHf2kR5.PrimaryActionText = "Đẩy thép vào Revit";
				zGiXrVLqY0RqOFHf2kR5.ActionKey = "fem_push_rebar_to_revit";
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("fem_set_view_display", StringComparison.OrdinalIgnoreCase))
			{
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = true;
				zGiXrVLqY0RqOFHf2kR5.ActionCardTitle = "Chuyển đổi biểu đồ & màn hình HT-Analysis";
				zGiXrVLqY0RqOFHf2kR5.ActionCardStatus = "Sẵn sàng";
				zGiXrVLqY0RqOFHf2kR5.PrimaryActionText = "Cập nhật hiển thị";
				zGiXrVLqY0RqOFHf2kR5.ActionKey = "fem_set_view_display";
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("fem_generate_design_strips", StringComparison.OrdinalIgnoreCase))
			{
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = true;
				zGiXrVLqY0RqOFHf2kR5.ActionCardTitle = "Tự động sinh dải bản sàn Design Strip 1m";
				zGiXrVLqY0RqOFHf2kR5.ActionCardStatus = "Sẵn sàng";
				zGiXrVLqY0RqOFHf2kR5.PrimaryActionText = "Sinh dải Strip";
				zGiXrVLqY0RqOFHf2kR5.ActionKey = "fem_generate_design_strips";
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("fem_foundation_auto_layout", StringComparison.OrdinalIgnoreCase))
			{
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = true;
				zGiXrVLqY0RqOFHf2kR5.ActionCardTitle = "Tự động bố trí Móng từ phản lực chân cột";
				zGiXrVLqY0RqOFHf2kR5.ActionCardStatus = "Sẵn sàng";
				zGiXrVLqY0RqOFHf2kR5.PrimaryActionText = "Bố trí móng";
				zGiXrVLqY0RqOFHf2kR5.ActionKey = "fem_foundation_auto_layout";
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("fem_foundation_run_analysis", StringComparison.OrdinalIgnoreCase))
			{
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = true;
				zGiXrVLqY0RqOFHf2kR5.ActionCardTitle = "Giải FEM & Kiểm toán Móng (TCVN 10304 / 9362)";
				zGiXrVLqY0RqOFHf2kR5.ActionCardStatus = "Sẵn sàng";
				zGiXrVLqY0RqOFHf2kR5.PrimaryActionText = "Giải & Kiểm toán móng";
				zGiXrVLqY0RqOFHf2kR5.ActionKey = "fem_foundation_run_analysis";
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("fem_open_window", StringComparison.OrdinalIgnoreCase))
			{
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = true;
				zGiXrVLqY0RqOFHf2kR5.ActionCardTitle = "Mở cửa sổ 3D FEM HT-Analysis";
				zGiXrVLqY0RqOFHf2kR5.ActionCardStatus = "Sẵn sàng";
				zGiXrVLqY0RqOFHf2kR5.PrimaryActionText = "Mở HT-Analysis";
				zGiXrVLqY0RqOFHf2kR5.ActionKey = "fem_open_window";
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = "{}";
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("fem_get_model_summary", StringComparison.OrdinalIgnoreCase))
			{
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = false;
				zGiXrVLqY0RqOFHf2kR5.ActionKey = "fem_get_model_summary";
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = "{}";
				if (string.IsNullOrWhiteSpace(zGiXrVLqY0RqOFHf2kR5.Content) || zGiXrVLqY0RqOFHf2kR5.Content.StartsWith("Da phan tich yeu cau") || zGiXrVLqY0RqOFHf2kR5.Content.StartsWith("Đã phân tích"))
				{
					zGiXrVLqY0RqOFHf2kR5.Content = "Đang trích xuất tổng quan mô hình FEM 3D...";
				}
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("fem_clear_model", StringComparison.OrdinalIgnoreCase))
			{
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = true;
				zGiXrVLqY0RqOFHf2kR5.ActionCardTitle = "Xóa trắng FEM 3D";
				zGiXrVLqY0RqOFHf2kR5.ActionCardStatus = "Sẵn sàng";
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Thao tác:", "Khởi tạo lại lưới trống"));
				zGiXrVLqY0RqOFHf2kR5.PrimaryActionText = "Xóa trắng";
				zGiXrVLqY0RqOFHf2kR5.ActionKey = "fem_clear_model";
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("revit_get_document_info", StringComparison.OrdinalIgnoreCase))
			{
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = false;
				zGiXrVLqY0RqOFHf2kR5.ActionKey = "revit_get_document_info";
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = "{}";
				if (string.IsNullOrWhiteSpace(zGiXrVLqY0RqOFHf2kR5.Content) || zGiXrVLqY0RqOFHf2kR5.Content.StartsWith("Da phan tich yeu cau") || zGiXrVLqY0RqOFHf2kR5.Content.StartsWith("Đã phân tích"))
				{
					zGiXrVLqY0RqOFHf2kR5.Content = "Đang kiểm tra thông tin cấu kiện trong mô hình Revit...";
				}
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("revit_get_concrete_volume", StringComparison.OrdinalIgnoreCase))
			{
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = false;
				zGiXrVLqY0RqOFHf2kR5.ActionKey = "revit_get_concrete_volume";
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				if (string.IsNullOrWhiteSpace(zGiXrVLqY0RqOFHf2kR5.Content) || zGiXrVLqY0RqOFHf2kR5.Content.StartsWith("Da phan tich yeu cau") || zGiXrVLqY0RqOFHf2kR5.Content.StartsWith("Đã phân tích"))
				{
					zGiXrVLqY0RqOFHf2kR5.Content = "Đang tính toán và bóc tách khối lượng bê tông...";
				}
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("revit_get_elements_detail", StringComparison.OrdinalIgnoreCase))
			{
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = false;
				zGiXrVLqY0RqOFHf2kR5.ActionKey = "revit_get_elements_detail";
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				if (string.IsNullOrWhiteSpace(zGiXrVLqY0RqOFHf2kR5.Content) || zGiXrVLqY0RqOFHf2kR5.Content.StartsWith("Da phan tich yeu cau") || zGiXrVLqY0RqOFHf2kR5.Content.StartsWith("Đã phân tích"))
				{
					zGiXrVLqY0RqOFHf2kR5.Content = "Đang trích xuất thông số kích thước cấu kiện...";
				}
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("rebar_design_beam", StringComparison.OrdinalIgnoreCase))
			{
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = true;
				zGiXrVLqY0RqOFHf2kR5.ActionCardTitle = "Phương án thép dầm tối ưu";
				zGiXrVLqY0RqOFHf2kR5.ActionCardStatus = "TCVN 5574:2018";
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Lớp trên (Gối):", "2D20 + 2D22 (1388 mm2)"));
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Lớp dưới (Nhịp):", "3D20 (942 mm2)"));
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Đai:", "D8a100/200"));
				zGiXrVLqY0RqOFHf2kR5.PrimaryActionText = "Áp dụng vào Revit";
				zGiXrVLqY0RqOFHf2kR5.SecondaryActionText = "Mở Tool Thép Dầm";
				zGiXrVLqY0RqOFHf2kR5.ActionKey = "rebar_apply_beam";
				zGiXrVLqY0RqOFHf2kR5.SecondaryActionKey = "rebar_open_tool";
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("revit_open_tool", StringComparison.OrdinalIgnoreCase))
			{
				string text36 = "fem";
				try
				{
					JObject jObject15 = JObject.Parse(kpYvUgL1xlJChwce3FU7.ArgumentsJson);
					if (jObject15["tool_name"] != null)
					{
						text36 = jObject15.Value<string>("tool_name") ?? "fem";
					}
				}
				catch
				{
				}
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = true;
				zGiXrVLqY0RqOFHf2kR5.ActionCardTitle = "Mở công cụ Revit";
				zGiXrVLqY0RqOFHf2kR5.ActionCardStatus = "Sẵn sàng";
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Công cụ:", text36.ToUpperInvariant()));
				zGiXrVLqY0RqOFHf2kR5.PrimaryActionText = "Mở công cụ";
				zGiXrVLqY0RqOFHf2kR5.ActionKey = ((!text36.StartsWith("fem", StringComparison.OrdinalIgnoreCase)) ? "rebar_open_tool" : "fem_open_window");
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = "{}";
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (text.Equals("revit_workflow_pile_layout_plans", StringComparison.OrdinalIgnoreCase) || text.Equals("revit_workflow_foundation_layout_plans", StringComparison.OrdinalIgnoreCase) || text.Equals("revit_workflow_column_layout_plans", StringComparison.OrdinalIgnoreCase) || text.Equals("revit_workflow_structural_floor_plans", StringComparison.OrdinalIgnoreCase) || text.Equals("revit_run_drawing_workflow", StringComparison.OrdinalIgnoreCase))
			{
				bool flag12 = text.IndexOf("pile", StringComparison.OrdinalIgnoreCase) >= 0;
				bool flag13 = text.IndexOf("foundation", StringComparison.OrdinalIgnoreCase) >= 0;
				bool flag14 = text.IndexOf("column", StringComparison.OrdinalIgnoreCase) >= 0;
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = true;
				AiChatMessageViewModel zGiXrVLqY0RqOFHf2kR6 = zGiXrVLqY0RqOFHf2kR5;
				string actionCardTitle;
				if (flag12)
				{
					actionCardTitle = "Quy trình 1-Click: Mặt Bằng Định Vị Cọc";
				}
				else if (flag13)
				{
					actionCardTitle = "Quy trình 1-Click: Mặt Bằng Định Vị Móng";
				}
				else
				{
					actionCardTitle = ((!flag14) ? "Quy trình 1-Click: Mặt Bằng Kết Cấu Dầm Sàn" : "Quy trình 1-Click: Mặt Bằng Định Vị Cột");
				}
				zGiXrVLqY0RqOFHf2kR6.ActionCardTitle = actionCardTitle;
				zGiXrVLqY0RqOFHf2kR5.ActionCardStatus = "7-Step Pipeline";
				List<AiLabelValueItem> metrics = zGiXrVLqY0RqOFHf2kR5.Metrics;
				string string_33;
				if (flag12)
				{
					string_33 = "View 1/75 + Lưới 4 Phía -> 4 Chuỗi Dim Tim Cọc-Trục -> Tag P1..Pn & Ranh Đất -> Sheet KC-02";
				}
				else if (flag13)
				{
					string_33 = "View 1/75 -> Dim Lưới & Đài Móng + Giằng Móng -> Tag M1/M2 & GM -> 2 Bảng Thống Kê & Sheet KC-03";
				}
				else
				{
					string_33 = ((!flag14) ? "View 1/70 -> Dim Lưới & Chuỗi Dim Dầm Phụ -> Tag Dầm & Sàn 2D (FL/Hs, X) -> Bảng Thống Kê & Sheet A3" : "View 1/75 -> Dim Lưới 4 Biên & Dim Cột 2 Cấp -> Tag Cột -> Bảng CK-THỐNG KÊ CỘT & Sheet A3");
				}
				metrics.Add(new AiLabelValueItem("Chuỗi tự động:", string_33));
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Tham số:", kpYvUgL1xlJChwce3FU7.ArgumentsJson));
				AiChatMessageViewModel zGiXrVLqY0RqOFHf2kR7 = zGiXrVLqY0RqOFHf2kR5;
				string primaryActionText;
				if (flag12)
				{
					primaryActionText = "Lập MB Định Vị Cọc";
				}
				else if (flag13)
				{
					primaryActionText = "Lập MB Định Vị Móng";
				}
				else
				{
					primaryActionText = ((!flag14) ? "Lập MB Kết Cấu Dầm Sàn" : "Lập MB Định Vị Cột");
				}
				zGiXrVLqY0RqOFHf2kR7.PrimaryActionText = primaryActionText;
				zGiXrVLqY0RqOFHf2kR5.ActionKey = text;
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				return zGiXrVLqY0RqOFHf2kR5;
			}
			if (!string.IsNullOrEmpty(text))
			{
				bool flag15 = !SPGLW13IQLj(text, kpYvUgL1xlJChwce3FU7.ArgumentsJson) || text.Contains("get_") || text.Contains("summary") || text.Contains("detail") || text.Contains("info") || text.Contains("catalog");
				zGiXrVLqY0RqOFHf2kR5.HasActionCard = !flag15;
				zGiXrVLqY0RqOFHf2kR5.ActionCardTitle = adWLWCocryt(text, text.Replace("_", " ").ToUpperInvariant());
				zGiXrVLqY0RqOFHf2kR5.ActionCardStatus = "Sẵn sàng";
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Hàm gọi:", text));
				zGiXrVLqY0RqOFHf2kR5.Metrics.Add(new AiLabelValueItem("Tham số:", kpYvUgL1xlJChwce3FU7.ArgumentsJson));
				zGiXrVLqY0RqOFHf2kR5.PrimaryActionText = "Thực thi " + text;
				zGiXrVLqY0RqOFHf2kR5.ActionKey = text;
				zGiXrVLqY0RqOFHf2kR5.ActionPayload = kpYvUgL1xlJChwce3FU7.ArgumentsJson;
				if (flag15 && (string.IsNullOrWhiteSpace(zGiXrVLqY0RqOFHf2kR5.Content) || zGiXrVLqY0RqOFHf2kR5.Content.StartsWith("Da phan tich yeu cau") || zGiXrVLqY0RqOFHf2kR5.Content.StartsWith("Đã phân tích")))
				{
					zGiXrVLqY0RqOFHf2kR5.Content = "Đang thực thi công cụ " + text + "...";
				}
				return zGiXrVLqY0RqOFHf2kR5;
			}
		}
		return zGiXrVLqY0RqOFHf2kR5;
	}

	private void PuAL8VxRVoJ()
	{
		Modules.Clear();
		Modules.Add(new AiSkillInfo("auto", "Toàn bộ Add-in (Tự động theo Ngữ cảnh)", "Tự động nhận diện theo Cửa sổ HtStructural đang mở hoặc Cấu kiện đang chọn."));
		Modules.Add(new AiSkillInfo("rebar", "Cốt thép (Dầm, Cột, Sàn, Vách, Móng)", "Bố trí thép chủ, thép đai, uốn neo và thép gia cường."));
		Modules.Add(new AiSkillInfo("fem", "Phân tích Kết cấu & FEM 3D", "Dựng khung, gán tải gió, phản lực, xuất e2k ETABS."));
		Modules.Add(new AiSkillInfo("viewsheet", "Trình bày Bản vẽ & ViewSheet", "Auto Dim, Auto Tag thép, đổi tên View theo Mark."));
		Modules.Add(new AiSkillInfo("datum", "Hệ lưới - Cao trình - View", "Tạo nhanh lưới trục, Level và Floor Plan từ Level."));
		Modules.Add(new AiSkillInfo("modeling", "Mô hình hóa & CAD", "CAD to ETABS, Dàn thép, Liên kết bu lông."));
		Modules.Add(new AiSkillInfo("tcvn", "Kiểm toán Tiêu chuẩn TCVN", "Kiểm toán vết nứt 5574, độ võng, kháng chấn 9386."));
		SelectedModule = Modules[0];
	}

	private void KkDL8nfY4dc()
	{
		ActiveChips.Clear();
		if (SelectedModule == null)
		{
			return;
		}
		if (SelectedModule.Key == "auto")
		{
			ActiveChips.Add(new AiPromptChip("Lên Khung & Gán Tải từ Mặt Bằng KT", "Đọc bản vẽ mặt bằng kiến trúc đính kèm bằng fem_analyze_arch_plan_context, kiểm định chuỗi dim và phương án kết cấu qua fem_generate_structural_skeleton_from_arch (mode='preview'), sau đó dựng khung 3D FEM hoàn chỉnh và cấu hình tổ hợp TCVN"));
			ActiveChips.Add(new AiPromptChip("+ Khung FEM 3D", "Dựng mô hình khung 3 tầng nhịp 6x4m trong FEM 3D"));
			ActiveChips.Add(new AiPromptChip("+ Thép Dầm", "Bố trí thép dầm liên tục trục 2 tầng 2"));
			ActiveChips.Add(new AiPromptChip("+ Thép Cột", "Bố trí thép cột C1 tiết diện 400x400 nối so le"));
			ActiveChips.Add(new AiPromptChip("+ Thép Móng", "Bố trí thép đài móng cọc D16a150 2 phương, lớp trên D12a200"));
			ActiveChips.Add(new AiPromptChip("+ Đổi tên View", "Tự động đổi tên các View Dầm theo Mark của dầm chính"));
			ActiveChips.Add(new AiPromptChip("+ Kiểm toán nứt", "Kiểm toán bề rộng vết nứt dầm theo TCVN 5574:2018"));
			return;
		}
		IAiSkill iAiSkill2 = AiSkillRegistry.Instance.gEDLu7uW4BR(SelectedModule.Key);
		if (iAiSkill2 == null)
		{
			return;
		}
		foreach (AiPromptChip item in iAiSkill2.EjBhGjgk5CF())
		{
			ActiveChips.Add(item);
		}
	}

	private void tF1L8sDfebb()
	{
		Messages.Add(new AiChatMessageViewModel
		{
			Role = "assistant",
			Content = "Xin chào! Tôi là Trợ lý AI Kỹ thuật Kết cấu & Tự động hóa BIM (Cloud AI Agentic Engine).\n\nTôi có thể hỗ trợ bạn điều khiển và thực thi trực tiếp qua hệ thống công cụ:\n• Revit BIM: Kiểm tra mô hình, đếm cấu kiện, tự động Dim/Tag, đổi tên View, bố trí thép.\n• FEM 3D & ETABS: Dựng khung không gian, gán tải trọng gió/tĩnh tải/hoạt tải, xuất file e2k.\n• Kiểm toán TCVN: Tính toán nứt dầm TCVN 5574:2018, tải gió TCVN 2737:2023.\n\n\ud83d\udca1 Nhập yêu cầu vào ô bên dưới, dùng nút Chụp View / Pick cấu kiện, hoặc mở Tab Thư viện (≡) để chọn nhanh câu lệnh mẫu hay dùng.",
			Timestamp = DateTime.Now
		});
	}

	protected void W9hL8HFXP4X([CallerMemberName] string? propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	private static string nFgL8UMykm7(string? text)
	{
		if (!string.IsNullOrEmpty(text))
		{
			string text2 = text.ToLowerInvariant().Replace('đ', 'd').Normalize(NormalizationForm.FormD);
			StringBuilder stringBuilder = new StringBuilder(text2.Length);
			string text3 = text2;
			foreach (char c in text3)
			{
				if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
				{
					stringBuilder.Append(c);
				}
			}
			return stringBuilder.ToString().Normalize(NormalizationForm.FormC);
		}
		return string.Empty;
	}

	private static bool BLmL8LfKjsI(string? string_21)
	{
		string text = nFgL8UMykm7(string_21);
		if (string.IsNullOrWhiteSpace(text))
		{
			return false;
		}
		if (!text.Contains("luoi") && !text.Contains("grid") && !text.Contains("he truc") && !Regex.IsMatch(text, "\\d+\\s*truc"))
		{
			return false;
		}
		if (!Regex.IsMatch(text, "\\b(dung|tao|ve|lap|them|create|draw|make)\\b"))
		{
			return false;
		}
		return !Regex.IsMatch(text, "\\b(dim|kich thuoc|xoa|delete|liet ke|bao nhieu|danh sach|an|hien thi|doi ten|rename)\\b");
	}

	private static double X9FL8Cv64hK(string string_21, string string_22)
	{
		if (!double.TryParse(string_21.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
		{
			return 0.0;
		}
		if (string_22 == "mm")
		{
			return result;
		}
		if (!(string_22 == "m") && result >= 100.0)
		{
			return result;
		}
		return result * 1000.0;
	}

	private bool NENL8i37I0C(AiChatMessageViewModel aiChatMessageViewModel_1, string string_21, string string_22)
	{
		string text = nFgL8UMykm7(string_21);
		string string_23 = nFgL8UMykm7(string_22);
		int int_ = 0;
		int int_2 = 0;
		wmaL8eDrGLT(text, ref int_, ref int_2);
		if (int_ == 0 && int_2 == 0)
		{
			wmaL8eDrGLT(string_23, ref int_, ref int_2);
		}
		if (int_ != 0 || int_2 != 0)
		{
			List<double> list = new List<double>();
			foreach (Match item in Regex.Matches(text, "(?:nhip|khoang cach|buoc)\\s*(?:deu\\s*)?(?:la\\s*)?(\\d+(?:[.,]\\d+)?)\\s*(mm|m)?\\b"))
			{
				double num = X9FL8Cv64hK(item.Groups[1].Value, item.Groups[2].Value);
				if (num > 0.0)
				{
					list.Add(num);
				}
			}
			bool flag = list.Count == 0;
			double num2 = ((list.Count <= 0) ? 6000.0 : list[0]);
			double num3 = ((list.Count <= 1) ? num2 : list[1]);
			JObject jObject = new JObject();
			if (int_ > 0)
			{
				jObject["x_count"] = int_;
				jObject["x_spacing_mm"] = num2;
			}
			if (int_2 > 0)
			{
				jObject["y_count"] = int_2;
				jObject["y_spacing_mm"] = num3;
			}
			jObject["origin_x_mm"] = 0.0;
			jObject["origin_y_mm"] = 0.0;
			if (int_ >= 2 || int_2 >= 2)
			{
				bool flag2 = t5NL8M6KedH(aiChatMessageViewModel_1, jObject.ToString(Formatting.None));
				if (flag2 & flag)
				{
					aiChatMessageViewModel_1.Metrics.Add(new AiLabelValueItem("Lưu ý:", "Chưa đọc được nhịp, dùng mặc định 6000mm"));
				}
				return flag2;
			}
			return false;
		}
		return false;
	}

	private static void wmaL8eDrGLT(string string_21, ref int int_7, ref int int_8)
	{
		if (string.IsNullOrWhiteSpace(string_21))
		{
			return;
		}
		Match match = Regex.Match(string_21, "(\\d+)\\s*truc\\s*(?:theo\\s*)?(?:phuong\\s*)?(?:doc|x)\\b");
		Match match2 = Regex.Match(string_21, "(\\d+)\\s*truc\\s*(?:theo\\s*)?(?:phuong\\s*)?(?:ngang|y)\\b");
		if (match.Success)
		{
			int.TryParse(match.Groups[1].Value, out int_7);
		}
		if (match2.Success)
		{
			int.TryParse(match2.Groups[1].Value, out int_8);
		}
		if (int_7 == 0)
		{
			Match match3 = Regex.Match(string_21, "truc\\s*(\\d{1,2})\\s*(?:-|den|toi|->)\\s*(?:truc\\s*)?(\\d{1,2})\\b");
			if (match3.Success)
			{
				int num = int.Parse(match3.Groups[1].Value);
				int num2 = int.Parse(match3.Groups[2].Value);
				int_7 = Math.Abs(num2 - num) + 1;
			}
		}
		if (int_8 == 0)
		{
			Match match4 = Regex.Match(string_21, "truc\\s*([a-z])\\s*(?:-|den|toi|->)\\s*(?:truc\\s*)?([a-z])\\b");
			if (match4.Success)
			{
				int_8 = Math.Abs(match4.Groups[2].Value[0] - match4.Groups[1].Value[0]) + 1;
			}
		}
		if (int_7 == 0)
		{
			Match match5 = Regex.Match(string_21, "truc\\s+(\\d{1,2}(?:\\s*,\\s*\\d{1,2})+)");
			if (match5.Success)
			{
				int_7 = match5.Groups[1].Value.Split(',').Length;
			}
		}
		if (int_8 == 0)
		{
			Match match6 = Regex.Match(string_21, "truc\\s+([a-z](?:\\s*,\\s*[a-z])+)\\b");
			if (match6.Success)
			{
				int_8 = match6.Groups[1].Value.Split(',').Length;
			}
		}
		if (int_7 > 50)
		{
			int_7 = 0;
		}
		if (int_8 > 50)
		{
			int_8 = 0;
		}
	}

	private static string? wwyL8lr2r8n(List<AiToolCall> list_2)
	{
		List<double> list = new List<double>();
		List<double> list2 = new List<double>();
		List<double> list3 = new List<double>();
		List<double> list4 = new List<double>();
		foreach (AiToolCall item in list_2)
		{
			double num;
			double num2;
			double num3;
			double num4;
			try
			{
				JObject jObject = JObject.Parse((!string.IsNullOrWhiteSpace(item.ArgumentsJson)) ? item.ArgumentsJson : "{}");
				if (jObject["start_x"] == null || jObject["start_y"] == null || jObject["end_x"] == null || jObject["end_y"] == null)
				{
					if (!(jObject["curve"]?["p1"] is JArray jArray) || !(jObject["curve"]?["p2"] is JArray jArray2) || jArray.Count < 2 || jArray2.Count < 2)
					{
						return null;
					}
					num = (double)jArray[0];
					num2 = (double)jArray[1];
					num3 = (double)jArray2[0];
					num4 = (double)jArray2[1];
				}
				else
				{
					num = jObject.Value<double>("start_x");
					num2 = jObject.Value<double>("start_y");
					num3 = jObject.Value<double>("end_x");
					num4 = jObject.Value<double>("end_y");
				}
			}
			catch
			{
				return null;
			}
			if (Math.Abs(num - num3) > 1.0 || !(Math.Abs(num2 - num4) > 1.0))
			{
				if (Math.Abs(num2 - num4) > 1.0 || !(Math.Abs(num - num3) > 1.0))
				{
					return null;
				}
				list2.Add((num2 + num4) / 2.0);
				list4.Add(num);
				list4.Add(num3);
			}
			else
			{
				list.Add((num + num3) / 2.0);
				list3.Add(num2);
				list3.Add(num4);
			}
		}
		list = CAPL8wqojEx(list);
		list2 = CAPL8wqojEx(list2);
		if (list.Count >= 2 || list2.Count >= 2)
		{
			JObject jObject2 = new JObject();
			if (list.Count < 2)
			{
				if (list.Count == 1)
				{
					jObject2["x_count"] = 1;
				}
			}
			else
			{
				jObject2["x_spacings_mm"] = new JArray(list.Zip(list.Skip(1), (double p0, double p1) => p1 - p0));
			}
			if (list2.Count < 2)
			{
				if (list2.Count == 1)
				{
					jObject2["y_count"] = 1;
				}
			}
			else
			{
				jObject2["y_spacings_mm"] = new JArray(list2.Zip(list2.Skip(1), (double p0, double p1) => p1 - p0));
			}
			JObject jObject3 = jObject2;
			double num5;
			if (list.Count > 0)
			{
				num5 = list[0];
			}
			else
			{
				num5 = ((list4.Count <= 0) ? 0.0 : list4.Min());
			}
			jObject3["origin_x_mm"] = num5;
			JObject jObject4 = jObject2;
			double num6;
			if (list2.Count > 0)
			{
				num6 = list2[0];
			}
			else
			{
				num6 = ((list3.Count <= 0) ? 0.0 : list3.Min());
			}
			jObject4["origin_y_mm"] = num6;
			double num7 = 2000.0;
			if (list.Count > 0 && list2.Count > 0 && list3.Count > 0)
			{
				double num8 = list2[0] - list3.Min();
				if (num8 > 0.0)
				{
					num7 = Math.Min(Math.Max(num8, 300.0), 10000.0);
				}
			}
			jObject2["extent_mm"] = num7;
			return jObject2.ToString(Formatting.None);
		}
		return null;
	}

	private static bool t5NL8M6KedH(AiChatMessageViewModel aiChatMessageViewModel_1, string? payloadJson)
	{
		JObject p;
		try
		{
			p = JObject.Parse(string.IsNullOrWhiteSpace(payloadJson) ? "{}" : payloadJson);

		}
		catch
		{
			return false;
		}
		string value = Jf2L8Q0X8WP("x_spacings_mm", "x_count", "x_spacing_mm", out var int_);
		string value2 = Jf2L8Q0X8WP("y_spacings_mm", "y_count", "y_spacing_mm", out var int_2);
		if (int_ + int_2 == 0 || (int_ < 2 && int_2 < 2))
		{
			return false;
		}
		aiChatMessageViewModel_1.HasActionCard = true;
		aiChatMessageViewModel_1.ActionCardTitle = "Tạo hệ lưới trục Revit";
		aiChatMessageViewModel_1.ActionCardStatus = "Sẵn sàng";
		aiChatMessageViewModel_1.Metrics.Add(new AiLabelValueItem("Trục dọc (1, 2, 3...):", (int_ > 0) ? $"{int_} trục, nhịp {value}" : "Không"));
		aiChatMessageViewModel_1.Metrics.Add(new AiLabelValueItem("Trục ngang (A, B, C...):", (int_2 <= 0) ? "Không" : $"{int_2} trục, nhịp {value2}"));
		aiChatMessageViewModel_1.Metrics.Add(new AiLabelValueItem("Gốc tọa độ:", $"({p.Value<double?>("origin_x_mm").GetValueOrDefault()}, {p.Value<double?>("origin_y_mm").GetValueOrDefault()}) mm"));
		aiChatMessageViewModel_1.PrimaryActionText = $"Tạo {int_ + int_2} trục lưới";
		aiChatMessageViewModel_1.ActionKey = "revit_create_grids";
		aiChatMessageViewModel_1.ActionPayload = p.ToString(Formatting.None);
		return true;
	
		string Jf2L8Q0X8WP(string string_21, object object_1, object object_2, out int reference)
			{
				reference = 0;
				if (p[string_21] is JArray { Count: >0 } jArray)
				{
					reference = jArray.Count + 1;
					return string.Join(" + ", jArray.Select((JToken v) => v.ToString())) + " mm";
				}
				reference = p.Value<int?>(object_1).GetValueOrDefault();
				double valueOrDefault = p.Value<double?>(object_2).GetValueOrDefault();
				if (reference > 1)
				{
					return $"đều {valueOrDefault} mm";
				}
				return "-";
			}
	}

	private static List<AiToolCall> gq5L89Fu0YN(string? text)
	{
		List<AiToolCall> list = new List<AiToolCall>();
		if (!string.IsNullOrWhiteSpace(text))
		{
			HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			foreach (string item in eQAL8NQXnSg(text))
			{
				if (item.IndexOf("\"name\"", StringComparison.OrdinalIgnoreCase) < 0 && item.IndexOf("\"tool", StringComparison.OrdinalIgnoreCase) < 0 && item.IndexOf("\"function\"", StringComparison.OrdinalIgnoreCase) < 0)
				{
					continue;
				}
				JObject jObject;
				try
				{
					jObject = JObject.Parse(item);
				}
				catch
				{
					jObject = null;
				}
				if (jObject == null)
				{
					continue;
				}
				if (!(jObject["tool_calls"] is JArray jArray))
				{
					hNCL8jj3kUR(jObject, list, hashSet);
				}
				else
				{
					foreach (JToken item2 in jArray)
					{
						if (item2 is JObject jobject_)
						{
							hNCL8jj3kUR(jobject_, list, hashSet);
						}
					}
				}
				if (list.Count >= 50)
				{
					return list;
				}
			}
			if (list.Count <= 0)
			{
				foreach (Match item3 in pDEL52t8nAS.Matches(text))
				{
					string value = item3.Groups[1].Value;
					int num = item3.Index + item3.Length - 1;
					int num2 = IxgL8c1Md1I(text, num, bool_6: true);
					if (num2 < 0)
					{
						continue;
					}
					string text2 = text.Substring(num + 1, num2 - num - 1).Trim();
					JObject jObject2 = null;
					if (text2.Length != 0)
					{
						if (!text2.StartsWith("{"))
						{
							jObject2 = DC5L83bFHQA(text2);
							if (jObject2.Count == 0)
							{
								jObject2 = null;
							}
						}
						else
						{
							try
							{
								jObject2 = JObject.Parse(text2);
							}
							catch
							{
								jObject2 = null;
							}
						}
					}
					else if (item3.Length == value.Length + 1)
					{
						jObject2 = new JObject();
					}
					if (jObject2 == null)
					{
						continue;
					}
					string text3 = jObject2.ToString(Formatting.None);
					string text4 = value.ToLowerInvariant();
					if (hashSet.Add(text4 + "|" + text3))
					{
						list.Add(new AiToolCall
						{
							Id = "text_call_" + list.Count,
							FunctionName = text4,
							ArgumentsJson = text3
						});
						if (list.Count >= 50)
						{
							break;
						}
					}
				}
				return list;
			}
			return list;
		}
		return list;
	}

	private static string? OoML8xQJMba(JToken? jtoken_0)
	{
		if (jtoken_0 != null && jtoken_0.Type == JTokenType.String)
		{
			return (string?)jtoken_0;
		}
		return null;
	}

	private static double? zsfL8mg1LPh(JToken? jtoken_0)
	{
		if (jtoken_0 != null)
		{
			if (jtoken_0.Type == JTokenType.Integer || jtoken_0.Type == JTokenType.Float)
			{
				return (double)jtoken_0;
			}
			if (jtoken_0.Type == JTokenType.String)
			{
				Match match = Regex.Match(((string?)jtoken_0) ?? string.Empty, "[+-]?\\d+(?:[.,]\\d+)?");
				if (match.Success && double.TryParse(match.Value.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
				{
					return result;
				}
			}
			return null;
		}
		return null;
	}

	private static void hNCL8jj3kUR(JObject jobject_0, List<AiToolCall> list_2, HashSet<string> hashSet_4)
	{
		string text;
		JToken jToken;
		if (!(jobject_0["function"] is JObject jObject))
		{
			text = OoML8xQJMba(jobject_0["name"]) ?? OoML8xQJMba(jobject_0["tool"]) ?? OoML8xQJMba(jobject_0["tool_name"]) ?? OoML8xQJMba(jobject_0["function"]);
			jToken = jobject_0["arguments"] ?? jobject_0["parameters"] ?? jobject_0["args"];
		}
		else
		{
			text = OoML8xQJMba(jObject["name"]);
			jToken = jObject["arguments"] ?? jObject["parameters"];
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			return;
		}
		string text2 = text.Trim().ToLowerInvariant();
		if (!mhhL5fB10cG.IsMatch(text2))
		{
			return;
		}
		JObject jObject3;
		if (!(jToken is JObject jObject2))
		{
			if (jToken == null || jToken.Type != JTokenType.String)
			{
				jObject3 = new JObject();
			}
			else
			{
				try
				{
					jObject3 = JObject.Parse(OoML8xQJMba(jToken) ?? "{}");
				}
				catch
				{
					jObject3 = new JObject();
				}
			}
		}
		else
		{
			jObject3 = jObject2;
		}
		string text3 = jObject3.ToString(Formatting.None);
		if (hashSet_4.Add(text2 + "|" + text3))
		{
			list_2.Add(new AiToolCall
			{
				Id = "text_call_" + list_2.Count,
				FunctionName = text2,
				ArgumentsJson = text3
			});
		}
	}

	private static List<string> eQAL8NQXnSg(string string_21)
	{
		List<string> list = new List<string>();
		int num = 0;
		while (num < string_21.Length && list.Count < 100)
		{
			if (string_21[num] == '{')
			{
				int num2 = IxgL8c1Md1I(string_21, num, bool_6: false);
				if (num2 >= 0)
				{
					list.Add(string_21.Substring(num, num2 - num + 1));
					num = num2 + 1;
				}
				else
				{
					num++;
				}
			}
			else
			{
				num++;
			}
		}
		return list;
	}

	private static int IxgL8c1Md1I(string string_21, int int_7, bool bool_6)
	{
		int num = 0;
		char c = '\0';
		int num2 = Math.Min(string_21.Length, int_7 + 20000);
		for (int i = int_7; i < num2; i++)
		{
			char c2 = string_21[i];
			if (c == '\0')
			{
				if (c2 == '"' || (bool_6 && c2 == '\''))
				{
					c = c2;
					continue;
				}
				switch (c2)
				{
				case ')':
				case ']':
				case '}':
					num--;
					if (num != 0)
					{
						if (num < 0)
						{
							return -1;
						}
						break;
					}
					return i;
				case '(':
				case '[':
				case '{':
					num++;
					break;
				}
			}
			else if (c2 != '\\')
			{
				if (c2 == c)
				{
					c = '\0';
				}
			}
			else
			{
				i++;
			}
		}
		return -1;
	}

	private static List<string> tQsL8T8a0Dk(string string_21, char char_0)
	{
		List<string> list = new List<string>();
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		char c = '\0';
		for (int i = 0; i < string_21.Length; i++)
		{
			char c2 = string_21[i];
			if (c == '\0')
			{
				if (c2 == '"' || c2 == '\'')
				{
					c = c2;
					stringBuilder.Append(c2);
					continue;
				}
				if (c2 == '(' || c2 == '[' || c2 == '{')
				{
					num++;
				}
				else if (c2 == ')' || c2 == ']' || c2 == '}')
				{
					num--;
				}
				if (c2 != char_0 || num != 0)
				{
					stringBuilder.Append(c2);
					continue;
				}
				list.Add(stringBuilder.ToString());
				stringBuilder.Clear();
				continue;
			}
			stringBuilder.Append(c2);
			if (c2 != '\\' || i + 1 >= string_21.Length)
			{
				if (c2 == c)
				{
					c = '\0';
				}
			}
			else
			{
				stringBuilder.Append(string_21[i + 1]);
				i++;
			}
		}
		if (stringBuilder.Length > 0)
		{
			list.Add(stringBuilder.ToString());
		}
		return list;
	}

	private static JObject DC5L83bFHQA(string string_21)
	{
		JObject jObject = new JObject();
		foreach (string item in tQsL8T8a0Dk(string_21, ','))
		{
			string text = item.Trim();
			if (text.Length != 0)
			{
				Match match = Regex.Match(text, "^[\"']?([A-Za-z_]\\w*)[\"']?\\s*[=:]\\s*([\\s\\S]+)$");
				if (match.Success)
				{
					jObject[match.Groups[1].Value] = QTpL8Zpf10k(match.Groups[2].Value.Trim());
				}
			}
		}
		return jObject;
	}

	private static JToken QTpL8Zpf10k(string string_21)
	{
		if (string_21.Length < 2 || ((string_21[0] != '\'' || string_21[string_21.Length - 1] != '\'') && (string_21[0] != '"' || string_21[string_21.Length - 1] != '"')))
		{
			switch (string_21.ToLowerInvariant())
			{
			case "true":
				return new JValue(value: true);
			case "none":
			case "null":
				return JValue.CreateNull();
			default:
			{
				if (long.TryParse(string_21, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
				{
					return new JValue(result);
				}
				if (double.TryParse(string_21, NumberStyles.Float, CultureInfo.InvariantCulture, out var result2))
				{
					return new JValue(result2);
				}
				if (string_21.StartsWith("[") || string_21.StartsWith("{"))
				{
					try
					{
						return JToken.Parse(string_21);
					}
					catch
					{
					}
					try
					{
						return JToken.Parse(Regex.Replace(Regex.Replace(Regex.Replace(string_21, "\\bTrue\\b", "true"), "\\bFalse\\b", "false"), "\\bNone\\b", "null"));
					}
					catch
					{
					}
				}
				return new JValue(string_21);
			}
			case "false":
				return new JValue(value: false);
			}
		}
		return new JValue(string_21.Substring(1, string_21.Length - 2).Replace("\\'", "'").Replace("\\\"", "\""));
	}

	private static string? UQtL8P8tvVT(List<AiToolCall> calls, out string? string_21)
	{
		string_21 = null;
		List<string> list = new List<string>();
		List<double> list2 = new List<double>();
		int num = 0;
		foreach (AiToolCall call in calls)
		{
			num++;
			JObject jObject;
			try
			{
				jObject = JObject.Parse((!string.IsNullOrWhiteSpace(call.ArgumentsJson)) ? call.ArgumentsJson : "{}");
			}
			catch
			{
				return null;
			}
			string text = OoML8xQJMba(jObject["name"]) ?? OoML8xQJMba(jObject["level_name"]) ?? ("T" + num);
			double? num2 = null;
			double? num3 = zsfL8mg1LPh(jObject["elevation_mm"]);
			if (!num3.HasValue)
			{
				num3 = zsfL8mg1LPh(jObject["elevation_m"]);
				if (!num3.HasValue)
				{
					num3 = zsfL8mg1LPh(jObject["elevation"] ?? jObject["height"] ?? jObject["z"]);
					if (num3.HasValue)
					{
						num2 = ((Math.Abs(num3.Value) >= 1000.0) ? num3.Value : (num3.Value * 1000.0));
					}
				}
				else
				{
					num2 = num3.Value * 1000.0;
				}
			}
			else
			{
				num2 = num3.Value;
			}
			if (num2.HasValue)
			{
				list.Add((!string.IsNullOrWhiteSpace(text)) ? text.Trim() : ("T" + num));
				list2.Add(num2.Value);
				continue;
			}
			return null;
		}
		if (list.Count != 0)
		{
			double eGePB9EG8Kh = list2[0];
			if (list.Count > 1 && eGePB9EG8Kh > 0.0 && list2.All((double ev) => Math.Abs(ev - eGePB9EG8Kh) < 1.0))
			{
				for (int num4 = 0; num4 < list2.Count; num4++)
				{
					list2[num4] = eGePB9EG8Kh * (double)(num4 + 1);
				}
				string_21 = $"AI gửi cùng cao độ {eGePB9EG8Kh:0} mm cho mọi tầng, đã hiểu là chiều cao tầng và cộng dồn";
			}
			JArray jArray = new JArray();
			for (int num5 = 0; num5 < list.Count; num5++)
			{
				jArray.Add(new JObject
				{
					["name"] = list[num5],
					["elevation_mm"] = Math.Round(list2[num5], 1)
				});
			}
			return new JObject { ["levels"] = jArray }.ToString(Formatting.None);
		}
		return null;
	}

	private static string UUnL8R4NchH(double double_0)
	{
		string text = ((double_0 < 0.0) ? "-" : "+");
		return text + (Math.Abs(double_0) / 1000.0).ToString("0.000", CultureInfo.InvariantCulture) + " m (" + double_0.ToString("0", CultureInfo.InvariantCulture) + " mm)";
	}

	private static bool PgNL8JAWSSy(AiChatMessageViewModel msg, string? string_21, string? string_22 = null)
	{
		JObject jObject;
		try
		{
			jObject = JObject.Parse(string.IsNullOrWhiteSpace(string_21) ? "{}" : string_21);
		}
		catch
		{
			return false;
		}
		List<string> list = new List<string>();
		List<double> list2 = new List<double>();
		if (jObject["levels"] is JArray jArray)
		{
			foreach (JToken item in jArray)
			{
				if (item is JObject jObject2)
				{
					string text = OoML8xQJMba(jObject2["name"]);
					double? num = zsfL8mg1LPh(jObject2["elevation_mm"]);
					if (!string.IsNullOrWhiteSpace(text) && num.HasValue)
					{
						list.Add(text.Trim());
						list2.Add(num.Value);
					}
				}
			}
		}
		if (list.Count == 0)
		{
			int num2 = (int)zsfL8mg1LPh(jObject["count"]).GetValueOrDefault();
			double num3 = zsfL8mg1LPh(jObject["story_height_mm"]) ?? 3600.0;
			double valueOrDefault = zsfL8mg1LPh(jObject["base_elevation_mm"]).GetValueOrDefault();
			string text2 = OoML8xQJMba(jObject["prefix"]) ?? "T";
			if (string.IsNullOrWhiteSpace(text2))
			{
				text2 = "T";
			}
			if (num2 <= 0 || num2 > 200)
			{
				return false;
			}
			for (int i = 0; i < num2; i++)
			{
				list.Add(text2 + (i + 1));
				list2.Add(valueOrDefault + (double)i * num3);
			}
		}
		if (list.Count != 0)
		{
			msg.HasActionCard = true;
			msg.ActionCardTitle = "Tạo cao trình Level";
			msg.ActionCardStatus = "Sẵn sàng";
			msg.Metrics.Add(new AiLabelValueItem("Số cao trình:", $"{list.Count} level"));
			int num4 = Math.Min(list.Count, 15);
			for (int j = 0; j < num4; j++)
			{
				msg.Metrics.Add(new AiLabelValueItem(list[j] + ":", UUnL8R4NchH(list2[j])));
			}
			if (list.Count > num4)
			{
				msg.Metrics.Add(new AiLabelValueItem("...", $"còn {list.Count - num4} cao trình"));
			}
			if (!string.IsNullOrWhiteSpace(string_22))
			{
				msg.Metrics.Add(new AiLabelValueItem("Lưu ý:", string_22));
			}
			msg.PrimaryActionText = $"Tạo {list.Count} cao trình";
			msg.ActionKey = "revit_create_levels";
			msg.ActionPayload = jObject.ToString(Formatting.None);
			return true;
		}
		return false;
	}

	private static bool QQTL8D5XxtA(string? string_21)
	{
		string text = nFgL8UMykm7(string_21);
		if (string.IsNullOrWhiteSpace(text))
		{
			return false;
		}
		bool flag = Regex.IsMatch(text, "\\b(level|levels|cao trinh)\\b");
		bool flag2 = Regex.IsMatch(text, "\\btang\\b");
		if (!flag && !flag2)
		{
			return false;
		}
		if (Regex.IsMatch(text, "\\b(tao|dung|them|lap|create|add|make)\\b"))
		{
			if (Regex.IsMatch(text, "\\b(dim|kich thuoc|xoa|delete|liet ke|bao nhieu|danh sach|doi ten|rename|view|mat bang|thep)\\b"))
			{
				return false;
			}
			if (!flag)
			{
				if (Regex.IsMatch(text, "\\b(khung|nha|toa|cot|dam|san|vach|mong|luoi|truc|tiet dien|fem)\\b"))
				{
					return false;
				}
				bool flag3 = Regex.IsMatch(text, "(?<![a-z0-9])[a-z]{1,2}\\s?\\d{1,3}\\s*(?:,|->|-|den|toi)\\s*[a-z]{1,2}\\s?\\d{1,3}\\b");
				bool flag4 = Regex.IsMatch(text, "(?:chieu cao|cao)\\s*(?:moi\\s*)?tang|moi tang|tang cao");
				if (!flag3 && !flag4)
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}

	private static bool mTML8bjCkrN(AiChatMessageViewModel aiChatMessageViewModel_1, string string_21)
	{
		string text = nFgL8UMykm7(string_21);
		if (string.IsNullOrWhiteSpace(text))
		{
			return false;
		}
		List<string> list = new List<string>();
		Match match = Regex.Match(text, "(?<![a-z0-9])([a-z]{1,4})\\s?(\\d{1,3})((?:\\s*(?:,|;|va|and)\\s*\\1\\s?\\d{1,3})+)\\b");
		if (match.Success)
		{
			string value = match.Groups[1].Value;
			list.Add(ytgL86fLVvF(value, match.Groups[2].Value));
			foreach (Match item in Regex.Matches(match.Groups[3].Value, "\\d{1,3}"))
			{
				list.Add(ytgL86fLVvF(value, item.Value));
			}
		}
		if (list.Count == 0)
		{
			Match match3 = Regex.Match(text, "(?<![a-z0-9])([a-z]{1,4})\\s?(\\d{1,3})\\s*(?:->|-|~|den|toi)\\s*(?:\\1\\s?)?(\\d{1,3})\\b");
			if (match3.Success)
			{
				int num = int.Parse(match3.Groups[2].Value);
				int num2 = int.Parse(match3.Groups[3].Value);
				if (num2 >= num && num2 - num < 100)
				{
					for (int i = num; i <= num2; i++)
					{
						list.Add(ytgL86fLVvF(match3.Groups[1].Value, i.ToString()));
					}
				}
			}
		}
		if (list.Count == 0)
		{
			Match match4 = Regex.Match(text, "\\b(\\d{1,3})\\s*(?:tang|level|levels|cao trinh)\\b");
			if (match4.Success && int.TryParse(match4.Groups[1].Value, out var result) && result > 0 && result <= 100)
			{
				for (int j = 1; j <= result; j++)
				{
					list.Add("T" + j);
				}
			}
		}
		if (list.Count == 0)
		{
			return false;
		}
		double num3 = 0.0;
		Match match5 = Regex.Match(text, "(?:chieu cao|cao(?!\\s*(?:trinh|do)))\\s*(?:moi\\s*)?(?:tang\\s*)?(?:la\\s*|=\\s*|:\\s*)?(\\d+(?:[.,]\\d+)?)\\s*(mm|m)?\\b");
		if (!match5.Success)
		{
			match5 = Regex.Match(text, "(?:moi tang|tang cao|story height|\\bh\\s*=)\\s*(?:=|:|la)?\\s*(\\d+(?:[.,]\\d+)?)\\s*(mm|m)?\\b");
		}
		if (match5.Success)
		{
			num3 = X9FL8Cv64hK(match5.Groups[1].Value, match5.Groups[2].Value);
		}
		bool flag;
		if (flag = !(num3 >= 1000.0) || num3 > 20000.0)
		{
			num3 = 3600.0;
		}
		double num4 = 0.0;
		Match match6 = Regex.Match(text, "(?:bat dau tu|bat dau|base|cao do goc|tu cao do)\\s*(?:=|:|la|tu)?\\s*([+-]?\\d+(?:[.,]\\d+)?)\\s*(mm|m)?\\b");
		if (match6.Success)
		{
			num4 = X9FL8Cv64hK(match6.Groups[1].Value, match6.Groups[2].Value);
		}
		JArray jArray = new JArray();
		for (int k = 0; k < list.Count; k++)
		{
			jArray.Add(new JObject
			{
				["name"] = list[k],
				["elevation_mm"] = Math.Round(num4 + num3 * (double)(k + 1), 1)
			});
		}
		JObject jObject = new JObject { ["levels"] = jArray };
		string string_22 = ((!flag) ? $"Tầng đầu = cao độ gốc {num4:0} mm + 1 chiều cao tầng {num3:0} mm" : "Chưa đọc được chiều cao tầng, dùng mặc định 3600 mm");
		return PgNL8JAWSSy(aiChatMessageViewModel_1, jObject.ToString(Formatting.None), string_22);
	}

	private void CcpL8vv2pYo(AiChatMessageViewModel aiChatMessageViewModel_1, string? responseText)
	{
		if (aiChatMessageViewModel_1 == null || aiChatMessageViewModel_1.HasActionCard || (AutoExecuteActions && !string.IsNullOrEmpty(aiChatMessageViewModel_1.ActionKey)) || PdpL5Zy1dIj.Count > 0 || (aiChatMessageViewModel_1.ToolSteps != null && aiChatMessageViewModel_1.ToolSteps.Count > 0) || (x0DL5QhfO5F != null && x0DL5QhfO5F.ToolSteps != null && x0DL5QhfO5F.ToolSteps.Count > 0))
		{
			return;
		}
		string t = nFgL8UMykm7(responseText);
		if (!string.IsNullOrWhiteSpace(t) && new string[5] { "da tao", "tao thanh cong", "da thuc thi", "da cap nhat", "hoan tat" }.Any((string fk) => t.Contains(fk)))
		{
			string text = aiChatMessageViewModel_1.Content ?? string.Empty;
			if (!text.Contains("Chưa có lệnh nào được thực thi vào Revit"))
			{
				aiChatMessageViewModel_1.Content = text + "\n\n> Chưa có lệnh nào được thực thi vào Revit. Hãy diễn đạt lại yêu cầu hoặc bấm Thực thi trên Thẻ Hành Động.";
			}
		}
	}

	static HtAiCopilotViewModel()
	{
		VdlL8oudABb = N2iLS0gkC7h("#38BDF8");
		Qk0L8kyQO5O = N2iLS0gkC7h("#94A3B8");
		c95L5rjsqsN = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
		{
			"mcp_search_tools", "mcp_call_tool", "revit_get_document_info", "revit_get_levels_and_grids", "revit_get_selected_elements", "revit_get_elements_detail", "revit_query_elements", "revit_get_concrete_volume", "revit_get_rebar_quantities", "revit_get_beam_supports",
			"revit_get_view_elements_spatial", "revit_get_element_parameters", "revit_set_element_parameter", "revit_get_schedule_table", "revit_get_model_warnings", "revit_capture_view_to_chat", "revit_export_view_image", "revit_export_data_to_excel", "revit_export_report_file", "revit_isolate_elements",
			"revit_set_active_view", "revit_open_tool"
		};
		VQHL5X5vtXO = new string[9] { "google/gemini-2.5-flash", "google/gemini-2.0-flash-001", "openai/gpt-4o-mini", "openai/gpt-4o", "anthropic/claude-3.7-sonnet", "anthropic/claude-3.5-sonnet", "deepseek/deepseek-chat", "deepseek/deepseek-r1", "qwen/qwen-2.5-coder-32b-instruct" };
		UTeL50IbQKO = new string[32]
		{
			"mcp_search_tools", "revit_query", "revit_capture", "revit_export", "revit_find", "revit_analyze", "revit_inspect", "revit_beam_v1_introspect", "revit_beam_v1_inspect", "revit_column_v1_inspect",
			"revit_foundation_v1_introspect", "revit_foundation_v1_inspect", "revit_measure", "revit_isolate", "revit_set_active_view", "revit_open_tool", "fem_get", "fem_check", "fem_open", "fem_set_view_display",
			"fem_export", "etabs_get", "etabs_connect", "safe_get", "safe_connect", "robot_get", "robot_connect", "autocad_get", "autocad_connect", "autocad_zoom",
			"autocad_select", "rebar_design"
		};
		pDEL52t8nAS = new Regex("\\b((?:mcp|revit|fem|etabs|safe|robot|autocad|rebar)_\\w+)\\s*\\(", RegexOptions.IgnoreCase);
		mhhL5fB10cG = new Regex("^(?:mcp|revit|fem|etabs|safe|robot|autocad|rebar)_\\w+$", RegexOptions.IgnoreCase);
	}

	[CompilerGenerated]
	private void eEIL8BTIQUl(object? sender, NotifyCollectionChangedEventArgs e)
	{
		if (AttachedImages.Count > 0)
		{
			KdRL8Om0ArR = AttachedImages[0].Base64;
			AttachedImagePreview = AttachedImages[0].Preview;
		}
		else
		{
			KdRL8Om0ArR = null;
			AttachedImagePreview = null;
		}
		W9hL8HFXP4X("HasAttachedImage");
		W9hL8HFXP4X("HasAttachedImages");
		W9hL8HFXP4X("AttachedImagesCount");
		W9hL8HFXP4X("AttachedImagesHeaderText");
	}

	[CompilerGenerated]
	private bool Tx0L8GZGGuH(string string_21)
	{
		return string_21.Equals(ModelName, StringComparison.OrdinalIgnoreCase);
	}

	[CompilerGenerated]
	private bool FplL8hkSCWx(AiChatMessageViewModel aiChatMessageViewModel_1)
	{
		if (aiChatMessageViewModel_1 == null || !e3IL5jBtQm0.Contains(aiChatMessageViewModel_1))
		{
			return false;
		}
		return aiChatMessageViewModel_1.CanExecuteActions;
	}

	[CompilerGenerated]
	internal static List<double> CAPL8wqojEx(List<double> list_2)
	{
		List<double> list = new List<double>();
		foreach (double item in list_2.OrderBy((double d) => d))
		{
			if (list.Count == 0 || Math.Abs(item - list[list.Count - 1]) > 1.0)
			{
				list.Add(item);
			}
		}
		return list;
	}

	[CompilerGenerated]
	internal static string ytgL86fLVvF(string string_21, string string_22)
	{
		string text = string_21.Trim();
		if (text.Length > 2)
		{
			return char.ToUpperInvariant(text[0]) + text.Substring(1) + " " + string_22;
		}
		return text.ToUpperInvariant() + string_22;
	}

	internal static bool xPC7Cswu8JvydJTm07uZ()
	{
		return co5iAOwuWGoJPjY0kLIJ == null;
	}
}
