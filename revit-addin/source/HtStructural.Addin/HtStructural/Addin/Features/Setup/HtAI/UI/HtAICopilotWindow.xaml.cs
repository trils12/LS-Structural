using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Controls;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Setup.HtAI.UI;

public partial class HtAICopilotWindow : BaseWindow, IHtAiCopilotView, IComponentConnector
{
	private readonly HtAICopilotPane tJgL5W6MoRZ;

	[CompilerGenerated]
	private readonly HtAiCopilotViewModel msdL58Ygt7U;

	private bool T2BL55h61nA;

	private static object GfiCQ7wuuoW0re3oHHnD;

	public HtAiCopilotViewModel ViewModel
	{
		[CompilerGenerated]
		get
		{
			return msdL58Ygt7U;
		}
	}

	public HtAICopilotWindow(HtAiCopilotViewModel htAiCopilotViewModel_1)
	{
		msdL58Ygt7U = htAiCopilotViewModel_1 ?? throw new ArgumentNullException("vm");
		DataContext = ViewModel;
		InitializeComponent();
		tJgL5W6MoRZ = new HtAICopilotPane(ViewModel);
		((ContentControl)PaneHostFrame).Content = tJgL5W6MoRZ;
	}

	public void TD0L5SrMNey()
	{
		tJgL5W6MoRZ.kYRLu9MnFPU();
	}

	public void OnViewportCaptured(string? string_0)
	{
		tJgL5W6MoRZ.OnViewportCaptured(string_0);
	}

	public void OnElementsPicked(string string_0)
	{
		tJgL5W6MoRZ.OnElementsPicked(string_0);
	}

	public void OnSkillActionExecuted(string string_0)
	{
		tJgL5W6MoRZ.OnSkillActionExecuted(string_0);
	}

	public void UpdateActiveScope(string string_0)
	{
		tJgL5W6MoRZ.UpdateActiveScope(string_0);
	}

	public void ShowStatusNotification(string string_0)
	{
		tJgL5W6MoRZ.ShowStatusNotification(string_0);
	}


	internal static bool AodI1mwu1JBct0rdJYUq()
	{
		return GfiCQ7wuuoW0re3oHHnD == null;
	}
}
