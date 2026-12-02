using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Setup.HtMCP.UI;

public partial class DrawingWorkflowConfirmWindow : BaseWindow, IComponentConnector
{
	[CompilerGenerated]
	private readonly DrawingWorkflowConfirmViewModel f5tLoIWvjcP;

	[CompilerGenerated]
	private bool PaiLoy1mGHf;

	private bool RDSLoSkx4xX;

	internal static object gNUMqowOhk30Y65K9S1M;

	public DrawingWorkflowConfirmViewModel Model
	{
		[CompilerGenerated]
		get
		{
			return f5tLoIWvjcP;
		}
	}

	public bool IsConfirmed
	{
		[CompilerGenerated]
		get
		{
			return PaiLoy1mGHf;
		}
		[CompilerGenerated]
		private set
		{
			PaiLoy1mGHf = value;
		}
	}

	public DrawingWorkflowConfirmWindow(DrawingWorkflowConfirmViewModel drawingWorkflowConfirmViewModel_1)
	{
		f5tLoIWvjcP = drawingWorkflowConfirmViewModel_1 ?? new DrawingWorkflowConfirmViewModel();
		DataContext = Model;
		InitializeComponent();
	}

	private void tXdLoXVo45V(object sender, RoutedEventArgs e)
	{
		if (Model?.Levels == null)
		{
			return;
		}
		foreach (WorkflowLevelItem level in Model.Levels)
		{
			level.IsSelected = true;
		}
		Model.I8RLo58oPf4();
	}

	private void HCMLo0Mg0cx(object sender, RoutedEventArgs e)
	{
		if (Model?.Levels == null)
		{
			return;
		}
		foreach (WorkflowLevelItem level in Model.Levels)
		{
			level.IsSelected = false;
		}
		Model.I8RLo58oPf4();
	}

	private void kXrLo2JrjmV(object sender, RoutedEventArgs e)
	{
		if (Model == null || Model.Levels == null || Model.Levels.Any((WorkflowLevelItem l) => l.IsSelected))
		{
			IsConfirmed = true;
			DialogResult = true;
			Close();
		}
		else
		{
			MessageBox.Show(this, "Vui lòng tích chọn ít nhất 1 tầng để lập bản vẽ.", "Chưa chọn tầng", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private void fquLof2iAU2(object sender, RoutedEventArgs e)
	{
		IsConfirmed = false;
		DialogResult = false;
		Close();
	}


	internal static bool uDGiPQwOwyDXYEyrMExY()
	{
		return gNUMqowOhk30Y65K9S1M == null;
	}
}
