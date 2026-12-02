using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using Autodesk.Revit.DB;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Parameter.ParameterManager;

public partial class SelectGroupWindow : BaseWindow, IComponentConnector
{
	[CompilerGenerated]
	private ForgeTypeId gCWUBg2lDFA = GroupTypeId.IdentityData;

	private bool AbSUBanXgI9;

	internal static object sQrDq2wbgded81HZYU5k;

	public ForgeTypeId SelectedGroupTypeId
	{
		[CompilerGenerated]
		get
		{
			return gCWUBg2lDFA;
		}
		[CompilerGenerated]
		private set
		{
			gCWUBg2lDFA = value;
		}
	}

	public SelectGroupWindow()
	{
		InitializeComponent();
	}

	private void WXvUBOhhHA8(object sender, RoutedEventArgs e)
	{
		if (((ToggleButton)rad_identity).IsChecked != true)
		{
			if (((ToggleButton)rad_data).IsChecked == true)
			{
				SelectedGroupTypeId = GroupTypeId.Data;
			}
			else if (((ToggleButton)rad_text).IsChecked != true)
			{
				if (((ToggleButton)rad_construction).IsChecked == true)
				{
					SelectedGroupTypeId = GroupTypeId.Construction;
				}
				else if (((ToggleButton)rad_graphics).IsChecked != true)
				{
					if (((ToggleButton)rad_dimensions).IsChecked == true)
					{
						SelectedGroupTypeId = new ForgeTypeId("autodesk.parameter.group:dimensions-1.0.0");
					}
					else if (((ToggleButton)rad_structural).IsChecked == true)
					{
						SelectedGroupTypeId = GroupTypeId.Structural;
					}
					else if (((ToggleButton)rad_rebar).IsChecked != true)
					{
						if (((ToggleButton)rad_phasing).IsChecked == true)
						{
							SelectedGroupTypeId = GroupTypeId.Phasing;
						}
					}
					else
					{
						SelectedGroupTypeId = new ForgeTypeId("autodesk.parameter.group:rebar-1.0.0");
					}
				}
				else
				{
					SelectedGroupTypeId = GroupTypeId.Graphics;
				}
			}
			else
			{
				SelectedGroupTypeId = GroupTypeId.Text;
			}
		}
		else
		{
			SelectedGroupTypeId = GroupTypeId.IdentityData;
		}
		DialogResult = true;
		Close();
	}

	private void ebeUBqTWEFA(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
		Close();
	}


	internal static bool DNHq9fwbad3Oq42kcNge()
	{
		return sQrDq2wbgded81HZYU5k == null;
	}
}
