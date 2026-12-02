using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Windows;

namespace HtStructural.Addin.Features.Annotation.Tag.RebarInfo;

public partial class AssignRebarInfoWindow : BaseWindow, IComponentConnector
{
	[CompilerGenerated]
	private RebarInfoSettings mjbDEIRStP;

	private bool mUgD4T1619;

	internal static object tX7vafh5IBayLtJQLO37;

	public RebarInfoSettings Settings
	{
		[CompilerGenerated]
		get
		{
			return mjbDEIRStP;
		}
		[CompilerGenerated]
		private set
		{
			mjbDEIRStP = value;
		}
	}

	public AssignRebarInfoWindow()
	{
		InitializeComponent();
	}

	public void d3KDgQGut0(RebarInfoSettings rebarInfoSettings_1, List<string> list_0)
	{
		if (list_0 != null)
		{
			((ItemsControl)CmbLevelParam).ItemsSource = list_0;
		}
		if (rebarInfoSettings_1 != null)
		{
			((ToggleButton)RbHostMark).IsChecked = rebarInfoSettings_1.AssignHostMark;
			((ToggleButton)RbLevel).IsChecked = rebarInfoSettings_1.AssignLevelToPartition;
			((ComboBox)CmbLevelParam).Text = rebarInfoSettings_1.LevelParameterName;
			TxtBottomX.Text = rebarInfoSettings_1.TagBottomX;
			TxtBottomY.Text = rebarInfoSettings_1.TagBottomY;
			TxtTopX.Text = rebarInfoSettings_1.TagTopX;
			TxtTopY.Text = rebarInfoSettings_1.TagTopY;
			TxtHatX.Text = rebarInfoSettings_1.TagHatX;
			TxtHatY.Text = rebarInfoSettings_1.TagHatY;
			TxtDist.Text = rebarInfoSettings_1.TagDist;
		}
	}

	private void mKgDacfFWG(object sender, RoutedEventArgs e)
	{
		Settings = new RebarInfoSettings
		{
			AssignHostMark = (((ToggleButton)RbHostMark).IsChecked == true),
			AssignLevelToPartition = (((ToggleButton)RbLevel).IsChecked == true),
			LevelParameterName = ((ComboBox)CmbLevelParam).Text,
			TagBottomX = TxtBottomX.Text,
			TagBottomY = TxtBottomY.Text,
			TagTopX = TxtTopX.Text,
			TagTopY = TxtTopY.Text,
			TagHatX = TxtHatX.Text,
			TagHatY = TxtHatY.Text,
			TagDist = TxtDist.Text
		};
		DialogResult = true;
		Close();
	}

	private void maJDKZO3Qg(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
		Close();
	}


	internal static bool kbJcm0h5yv3VmgEwwRs7()
	{
		return tX7vafh5IBayLtJQLO37 == null;
	}
}
