using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Rebar.Utility.VaryingRebarSet;

public partial class DirectionFilterDialog : BaseWindow, IComponentConnector
{
	[CompilerGenerated]
	private RebarDirectionFilter m5ieUDXOtZo;

	[CompilerGenerated]
	private bool pJEeUbj5YGj;

	private bool E74eUv8J9L6;

	private static object pDbBhLQl8Mem3B1PQNol;

	public RebarDirectionFilter SelectedDirection
	{
		[CompilerGenerated]
		get
		{
			return m5ieUDXOtZo;
		}
		[CompilerGenerated]
		private set
		{
			m5ieUDXOtZo = value;
		}
	}

	public bool DialogResultOk
	{
		[CompilerGenerated]
		get
		{
			return pJEeUbj5YGj;
		}
		[CompilerGenerated]
		private set
		{
			pJEeUbj5YGj = value;
		}
	}

	public DirectionFilterDialog()
	{
		InitializeComponent();
	}

	private void vZXeUZisXOB(object sender, RoutedEventArgs e)
	{
		SelectedDirection = RebarDirectionFilter.DirectionX;
		DialogResultOk = true;
		DialogResult = true;
		Close();
	}

	private void giQeUPa1Jb4(object sender, RoutedEventArgs e)
	{
		SelectedDirection = RebarDirectionFilter.DirectionY;
		DialogResultOk = true;
		DialogResult = true;
		Close();
	}

	private void vpMeURUjXfD(object sender, RoutedEventArgs e)
	{
		SelectedDirection = RebarDirectionFilter.All;
		DialogResultOk = true;
		DialogResult = true;
		Close();
	}

	private void CTkeUJYMvak(object sender, RoutedEventArgs e)
	{
		DialogResultOk = false;
		DialogResult = false;
		Close();
	}


	internal static bool l9E6dIQl5vhGa33CpWys()
	{
		return pDbBhLQl8Mem3B1PQNol == null;
	}
}
