using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Markup;
using Autodesk.Revit.UI;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Rebar.Utility.RebarTypeManager;

public partial class RebarTypeManagerWindow : BaseWindow, IComponentConnector
{
	[CompilerGenerated]
	private readonly RebarTypeManagerViewModel rrveluYtP7W;

	private bool AOuel18Vsbw;

	private static object NTWW03Q9Zk0agqe4SA7Z;

	public RebarTypeManagerViewModel ViewModel
	{
		[CompilerGenerated]
		get
		{
			return rrveluYtP7W;
		}
	}

	public RebarTypeManagerWindow(UIApplication uiapplication_0, RebarTypeManagerHandler kfvvsAeevaFY6mn1hpb5_0, ExternalEvent externalEvent_0)
	{
		InitializeComponent();
		rrveluYtP7W = new RebarTypeManagerViewModel(uiapplication_0, kfvvsAeevaFY6mn1hpb5_0, externalEvent_0);
		DataContext = ViewModel;
	}

	private void bQTel5nY6eD(object sender, RoutedEventArgs e)
	{
		Close();
	}


	internal static bool vil3XVQ9P5icg9LvvJBy()
	{
		return NTWW03Q9Zk0agqe4SA7Z == null;
	}
}
