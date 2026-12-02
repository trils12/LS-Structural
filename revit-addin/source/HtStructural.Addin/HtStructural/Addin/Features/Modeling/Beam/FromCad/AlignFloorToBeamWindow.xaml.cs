using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.Beam.FromCad;

public partial class AlignFloorToBeamWindow : BaseWindow, IComponentConnector
{
	[CompilerGenerated]
	private bool uUbFvWUkd3 = true;

	[CompilerGenerated]
	private double k7iFB6s3Pm = 500.0;

	private bool t6OFGh6ARB;

	internal static object QmDq9ShgUmTnwt00SGdN;

	public bool IsAutoMode
	{
		[CompilerGenerated]
		get
		{
			return uUbFvWUkd3;
		}
		[CompilerGenerated]
		private set
		{
			uUbFvWUkd3 = value;
		}
	}

	public double Tolerance
	{
		[CompilerGenerated]
		get
		{
			return k7iFB6s3Pm;
		}
		[CompilerGenerated]
		private set
		{
			k7iFB6s3Pm = value;
		}
	}

	public AlignFloorToBeamWindow()
	{
		InitializeComponent();
	}

	private void OGiFDePsMO(object sender, RoutedEventArgs e)
	{
		IsAutoMode = ((ToggleButton)RadioAuto).IsChecked == true;
		if (double.TryParse(TxtTolerance.Text, out var result))
		{
			Tolerance = result;
		}
		DialogResult = true;
		Close();
	}

	private void ErRFbQivwS(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
		Close();
	}


	internal static bool WMOPMRhgLj7qpnVBj5H0()
	{
		return QmDq9ShgUmTnwt00SGdN == null;
	}
}
