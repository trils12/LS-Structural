using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTCVN;

public partial class TextAnnotationConfigWindow : BaseWindow, IComponentConnector
{
	private bool gbKmZHCkVEA;

	internal static object ev2TfW6DYFrmMx61mfB8;

	public TextAnnotationConfigWindow(TinhCotTCVNViewModel tinhCotTCVNViewModel_0)
	{
		InitializeComponent();
		DataContext = tinhCotTCVNViewModel_0;
	}

	private void MqSmZsqJRNj(object sender, RoutedEventArgs e)
	{
		Close();
	}


	internal static bool evS3pd6DdxjkLPUYwFUQ()
	{
		return ev2TfW6DYFrmMx61mfB8 == null;
	}
}
