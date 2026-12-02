using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.Beam.FromCad;

public partial class JoinCollinearBeamsWindow : BaseWindow, IComponentConnector
{
	[CompilerGenerated]
	private bool KORF2QvnXY = true;

	[CompilerGenerated]
	private bool x65FfKa01P;

	private bool C6WFIXIqBs;

	private static object CuYNZnhgMjogSnQid9Hv;

	public bool JoinSameSectionOnly
	{
		[CompilerGenerated]
		get
		{
			return KORF2QvnXY;
		}
		[CompilerGenerated]
		private set
		{
			KORF2QvnXY = value;
		}
	}

	public bool IsConfirmed
	{
		[CompilerGenerated]
		get
		{
			return x65FfKa01P;
		}
		[CompilerGenerated]
		private set
		{
			x65FfKa01P = value;
		}
	}

	public JoinCollinearBeamsWindow()
	{
		InitializeComponent();
	}

	private void u4EFXRWZqJ(object sender, RoutedEventArgs e)
	{
		JoinSameSectionOnly = ((ToggleButton)SameSectionRadio).IsChecked == true;
		IsConfirmed = true;
		DialogResult = true;
		Close();
	}

	private void K6UF0H3Juq(object sender, RoutedEventArgs e)
	{
		IsConfirmed = false;
		DialogResult = false;
		Close();
	}


	internal static bool q0hgwShg9FASUuPcvDaj()
	{
		return CuYNZnhgMjogSnQid9Hv == null;
	}
}
