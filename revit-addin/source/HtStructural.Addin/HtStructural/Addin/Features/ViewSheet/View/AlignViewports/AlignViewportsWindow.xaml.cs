using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using Autodesk.Revit.UI;
using HtStructural.Addin.UI.Core;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.ViewSheet.View.AlignViewports;

public partial class AlignViewportsWindow : BaseWindow, IComponentConnector
{
	private class AlignViewportPreset
	{
		internal static object n8aO8RrGQkk2iDAvespK;

		public string Name { get; set; } = "Mac dinh";

		public string GapHorizontal { get; set; } = "50";

		public string GapVertical { get; set; } = "50";

		public string LabelOffsetX { get; set; } = "0";

		public string LabelOffsetY { get; set; } = "30";

		internal static bool vXb5SKrG6RAsnivUFl5a()
		{
			return n8aO8RrGQkk2iDAvespK == null;
		}
	}

	private class AlignViewportsSettings
	{
		internal static object RcFW3ArGX65DpIgZXG98;

		public string LastSelectedPreset { get; set; } = "Mac dinh";

		public List<AlignViewportPreset> Presets { get; set; } = new List<AlignViewportPreset>();

		public string GapHorizontal { get; set; }

		public string GapVertical { get; set; }

		public string LabelOffsetX { get; set; }

		public string LabelOffsetY { get; set; }

		internal static bool EdnknfrG0wV3q49tIAu7()
		{
			return RcFW3ArGX65DpIgZXG98 == null;
		}
	}

	private readonly ExternalEvent BmMaPLDIhg;

	private readonly AlignViewportsEventHandler X85aRvi3Uf;

	private AlignViewportsSettings sZ5aJ4rBAp = new AlignViewportsSettings();

	private bool PdyaDZ3ay2;

	private static readonly string UKNabFWqtC;

	private bool D9Vavt1Nqa;

	internal static object ixcmYHhqVfK57HF3pxt0;

	public AlignViewportsWindow(ExternalEvent externalEvent_1, AlignViewportsEventHandler alignViewportsEventHandler_1)
	{
		InitializeComponent();
		BmMaPLDIhg = externalEvent_1;
		X85aRvi3Uf = alignViewportsEventHandler_1;
		lDRaCX0Nig();
		((Selector)cb_presets).SelectionChanged += iPZgzAs0Sn;
		((ButtonBase)btn_save_preset).Click += LyWanSugv4;
		((ButtonBase)btn_delete_preset).Click += CIWasvZQZZ;
		((ButtonBase)btn_close).Click += (object sender, RoutedEventArgs e) =>
		{
			f5MairpKXl();
			Close();
		};
		((ButtonBase)btn_align_left).Click += (object sender, RoutedEventArgs e) =>
		{
			dnIaUxopw2(AlignViewportsEventHandler.ActionType.AlignLeft);
		};
		((ButtonBase)btn_align_right).Click += (object sender, RoutedEventArgs e) =>
		{
			dnIaUxopw2(AlignViewportsEventHandler.ActionType.AlignRight);
		};
		((ButtonBase)btn_align_center_h).Click += (object sender, RoutedEventArgs e) =>
		{
			dnIaUxopw2(AlignViewportsEventHandler.ActionType.AlignCenterH);
		};
		((ButtonBase)btn_align_top).Click += (object sender, RoutedEventArgs e) =>
		{
			dnIaUxopw2(AlignViewportsEventHandler.ActionType.AlignTop);
		};
		((ButtonBase)btn_align_bottom).Click += (object sender, RoutedEventArgs e) =>
		{
			dnIaUxopw2(AlignViewportsEventHandler.ActionType.AlignBottom);
		};
		((ButtonBase)btn_distribute_h).Click += (object sender, RoutedEventArgs e) =>
		{
			dnIaUxopw2(AlignViewportsEventHandler.ActionType.DistributeH);
		};
		((ButtonBase)btn_distribute_v).Click += (object sender, RoutedEventArgs e) =>
		{
			dnIaUxopw2(AlignViewportsEventHandler.ActionType.DistributeV);
		};
		((ButtonBase)btn_label_left).Click += (object sender, RoutedEventArgs e) =>
		{
			gceaLFaVaG(0);
		};
		((ButtonBase)btn_label_center).Click += (object sender, RoutedEventArgs e) =>
		{
			gceaLFaVaG(1);
		};
		((ButtonBase)btn_label_right).Click += (object sender, RoutedEventArgs e) =>
		{
			gceaLFaVaG(2);
		};
		Closed += (object? sender, EventArgs e) =>
		{
			f5MairpKXl();
		};
	}

	private void iPZgzAs0Sn(object sender, SelectionChangedEventArgs e)
	{
		if (!PdyaDZ3ay2)
		{
			string text = ((Selector)cb_presets).SelectedItem as string;
			if (!string.IsNullOrEmpty(text))
			{
				mj5aVETUWQ(text);
			}
		}
	}

	private void mj5aVETUWQ(string string_1)
	{
		AlignViewportPreset alignViewportPreset = sZ5aJ4rBAp.Presets.FirstOrDefault((AlignViewportPreset p) => string.Equals(p.Name, string_1, StringComparison.OrdinalIgnoreCase));
		if (alignViewportPreset != null)
		{
			PdyaDZ3ay2 = true;
			txt_gap_h.Text = alignViewportPreset.GapHorizontal;
			txt_gap_v.Text = alignViewportPreset.GapVertical;
			txt_label_offset_x.Text = alignViewportPreset.LabelOffsetX;
			txt_label_offset_y.Text = alignViewportPreset.LabelOffsetY;
			sZ5aJ4rBAp.LastSelectedPreset = alignViewportPreset.Name;
			PdyaDZ3ay2 = false;
		}
	}

	private void LyWanSugv4(object sender, RoutedEventArgs e)
	{
		string xeqTKndrUeh = ((System.Windows.Controls.ComboBox)cb_presets).Text?.Trim();
		if (string.IsNullOrEmpty(xeqTKndrUeh))
		{
			xeqTKndrUeh = "Cau hinh moi";
		}
		AlignViewportPreset alignViewportPreset = sZ5aJ4rBAp.Presets.FirstOrDefault((AlignViewportPreset p) => string.Equals(p.Name, xeqTKndrUeh, StringComparison.OrdinalIgnoreCase));
		if (alignViewportPreset == null)
		{
			alignViewportPreset = new AlignViewportPreset
			{
				Name = xeqTKndrUeh
			};
			sZ5aJ4rBAp.Presets.Add(alignViewportPreset);
		}
		alignViewportPreset.GapHorizontal = txt_gap_h.Text;
		alignViewportPreset.GapVertical = txt_gap_v.Text;
		alignViewportPreset.LabelOffsetX = txt_label_offset_x.Text;
		alignViewportPreset.LabelOffsetY = txt_label_offset_y.Text;
		sZ5aJ4rBAp.LastSelectedPreset = alignViewportPreset.Name;
		f5MairpKXl();
		Mn8aHq5Ry9(alignViewportPreset.Name);
	}

	private void CIWasvZQZZ(object sender, RoutedEventArgs e)
	{
		string b8tTKHhEMy1 = ((System.Windows.Controls.ComboBox)cb_presets).Text?.Trim();
		if (string.IsNullOrEmpty(b8tTKHhEMy1))
		{
			return;
		}
		AlignViewportPreset alignViewportPreset = sZ5aJ4rBAp.Presets.FirstOrDefault((AlignViewportPreset p) => string.Equals(p.Name, b8tTKHhEMy1, StringComparison.OrdinalIgnoreCase));
		if (alignViewportPreset == null)
		{
			return;
		}
		if (sZ5aJ4rBAp.Presets.Count <= 1)
		{
			TaskDialog.Show("Thong bao", "Khong the xoa mau cau hinh duy nhat con lai.");
			return;
		}
		sZ5aJ4rBAp.Presets.Remove(alignViewportPreset);
		AlignViewportPreset? alignViewportPreset2 = sZ5aJ4rBAp.Presets.FirstOrDefault();
		object obj;
		if (alignViewportPreset2 != null)
		{
			obj = alignViewportPreset2.Name;
			if (obj != null)
			{
				goto IL_0080;
			}
		}
		else
		{
			obj = null;
		}
		obj = "Mac dinh";
		goto IL_0080;
		IL_0080:
		string text = (string)obj;
		sZ5aJ4rBAp.LastSelectedPreset = text;
		f5MairpKXl();
		Mn8aHq5Ry9(text);
	}

	private void Mn8aHq5Ry9(string string_1)
	{
		PdyaDZ3ay2 = true;
		((ItemsControl)cb_presets).ItemsSource = null;
		((ItemsControl)cb_presets).ItemsSource = sZ5aJ4rBAp.Presets.Select((AlignViewportPreset p) => p.Name).ToList();
		string text = sZ5aJ4rBAp.Presets.FirstOrDefault((AlignViewportPreset p) => string.Equals(p.Name, string_1, StringComparison.OrdinalIgnoreCase))?.Name;
		if (text == null)
		{
			if (sZ5aJ4rBAp.Presets.Count > 0)
			{
				((Selector)cb_presets).SelectedItem = sZ5aJ4rBAp.Presets[0].Name;
			}
		}
		else
		{
			((Selector)cb_presets).SelectedItem = text;
		}
		PdyaDZ3ay2 = false;
		if (((Selector)cb_presets).SelectedItem is string string_2)
		{
			mj5aVETUWQ(string_2);
		}
	}

	private void dnIaUxopw2(AlignViewportsEventHandler.ActionType actionType_0)
	{
		if (double.TryParse(txt_gap_h.Text, out var result))
		{
			X85aRvi3Uf.GapHMM = result;
		}
		if (double.TryParse(txt_gap_v.Text, out var result2))
		{
			X85aRvi3Uf.GapVMM = result2;
		}
		X85aRvi3Uf.CurrentAction = actionType_0;
		BmMaPLDIhg.Raise();
	}

	private void gceaLFaVaG(int int_0)
	{
		if (double.TryParse(txt_label_offset_x.Text, out var result))
		{
			X85aRvi3Uf.LabelOffsetXMM = result;
		}
		if (double.TryParse(txt_label_offset_y.Text, out var result2))
		{
			X85aRvi3Uf.LabelOffsetYMM = result2;
		}
		X85aRvi3Uf.LabelAlign = int_0;
		X85aRvi3Uf.CurrentAction = AlignViewportsEventHandler.ActionType.SetLabelOffset;
		BmMaPLDIhg.Raise();
	}

	private void lDRaCX0Nig()
	{
		try
		{
			if (File.Exists(UKNabFWqtC))
			{
				string value = File.ReadAllText(UKNabFWqtC);
				sZ5aJ4rBAp = JsonConvert.DeserializeObject<AlignViewportsSettings>(value) ?? new AlignViewportsSettings();
			}
			if (sZ5aJ4rBAp.Presets == null || sZ5aJ4rBAp.Presets.Count == 0)
			{
				sZ5aJ4rBAp.Presets = new List<AlignViewportPreset>();
				string gapHorizontal = ((!string.IsNullOrEmpty(sZ5aJ4rBAp.GapHorizontal)) ? sZ5aJ4rBAp.GapHorizontal : "50");
				string gapVertical = (string.IsNullOrEmpty(sZ5aJ4rBAp.GapVertical) ? "50" : sZ5aJ4rBAp.GapVertical);
				string labelOffsetX = ((!string.IsNullOrEmpty(sZ5aJ4rBAp.LabelOffsetX)) ? sZ5aJ4rBAp.LabelOffsetX : "0");
				string labelOffsetY = (string.IsNullOrEmpty(sZ5aJ4rBAp.LabelOffsetY) ? "30" : sZ5aJ4rBAp.LabelOffsetY);
				sZ5aJ4rBAp.Presets.Add(new AlignViewportPreset
				{
					Name = "Mặc định",
					GapHorizontal = gapHorizontal,
					GapVertical = gapVertical,
					LabelOffsetX = labelOffsetX,
					LabelOffsetY = labelOffsetY
				});
				sZ5aJ4rBAp.Presets.Add(new AlignViewportPreset
				{
					Name = "Khung Cột (15x5)",
					GapHorizontal = "50",
					GapVertical = "50",
					LabelOffsetX = "15",
					LabelOffsetY = "5"
				});
				sZ5aJ4rBAp.Presets.Add(new AlignViewportPreset
				{
					Name = "Chi Tiết Dầm (10x10)",
					GapHorizontal = "30",
					GapVertical = "30",
					LabelOffsetX = "10",
					LabelOffsetY = "10"
				});
			}
			string lastSelectedPreset = sZ5aJ4rBAp.LastSelectedPreset;
			Mn8aHq5Ry9(lastSelectedPreset);
		}
		catch
		{
			sZ5aJ4rBAp = new AlignViewportsSettings();
			sZ5aJ4rBAp.Presets = new List<AlignViewportPreset>
			{
				new AlignViewportPreset
				{
					Name = "Mặc định",
					GapHorizontal = "50",
					GapVertical = "50",
					LabelOffsetX = "0",
					LabelOffsetY = "30"
				},
				new AlignViewportPreset
				{
					Name = "Khung Cột (15x5)",
					GapHorizontal = "50",
					GapVertical = "50",
					LabelOffsetX = "15",
					LabelOffsetY = "5"
				}
			};
			Mn8aHq5Ry9("Mặc định");
		}
	}

	private void f5MairpKXl()
	{
		try
		{
			string KdLTapyQNQg = ((System.Windows.Controls.ComboBox)cb_presets).Text?.Trim();
			if (!string.IsNullOrEmpty(KdLTapyQNQg))
			{
				AlignViewportPreset alignViewportPreset = sZ5aJ4rBAp.Presets.FirstOrDefault((AlignViewportPreset p) => string.Equals(p.Name, KdLTapyQNQg, StringComparison.OrdinalIgnoreCase));
				if (alignViewportPreset != null)
				{
					alignViewportPreset.GapHorizontal = txt_gap_h.Text;
					alignViewportPreset.GapVertical = txt_gap_v.Text;
					alignViewportPreset.LabelOffsetX = txt_label_offset_x.Text;
					alignViewportPreset.LabelOffsetY = txt_label_offset_y.Text;
				}
				sZ5aJ4rBAp.LastSelectedPreset = KdLTapyQNQg;
			}
			string directoryName = Path.GetDirectoryName(UKNabFWqtC);
			if (!Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			string contents = JsonConvert.SerializeObject(sZ5aJ4rBAp, Formatting.Indented);
			File.WriteAllText(UKNabFWqtC, contents);
		}
		catch
		{
		}
	}


	static AlignViewportsWindow()
	{
		UKNabFWqtC = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "AlignViewportsSettings.json");
	}

	[CompilerGenerated]
	private void Pmrae1TniU(object sender, RoutedEventArgs e)
	{
		f5MairpKXl();
		Close();
	}

	[CompilerGenerated]
	private void FcDalA0qgC(object sender, RoutedEventArgs e)
	{
		dnIaUxopw2(AlignViewportsEventHandler.ActionType.AlignLeft);
	}

	[CompilerGenerated]
	private void foqaMnpI6b(object sender, RoutedEventArgs e)
	{
		dnIaUxopw2(AlignViewportsEventHandler.ActionType.AlignRight);
	}

	[CompilerGenerated]
	private void Rq3a9FyFF9(object sender, RoutedEventArgs e)
	{
		dnIaUxopw2(AlignViewportsEventHandler.ActionType.AlignCenterH);
	}

	[CompilerGenerated]
	private void kJJaxnlM2I(object sender, RoutedEventArgs e)
	{
		dnIaUxopw2(AlignViewportsEventHandler.ActionType.AlignTop);
	}

	[CompilerGenerated]
	private void HZTamdKbgy(object sender, RoutedEventArgs e)
	{
		dnIaUxopw2(AlignViewportsEventHandler.ActionType.AlignBottom);
	}

	[CompilerGenerated]
	private void j2Fajn8lbK(object sender, RoutedEventArgs e)
	{
		dnIaUxopw2(AlignViewportsEventHandler.ActionType.DistributeH);
	}

	[CompilerGenerated]
	private void BeOaNSXmV9(object sender, RoutedEventArgs e)
	{
		dnIaUxopw2(AlignViewportsEventHandler.ActionType.DistributeV);
	}

	[CompilerGenerated]
	private void XmXacqTtsk(object sender, RoutedEventArgs e)
	{
		gceaLFaVaG(0);
	}

	[CompilerGenerated]
	private void ACWaTNx4l0(object sender, RoutedEventArgs e)
	{
		gceaLFaVaG(1);
	}

	[CompilerGenerated]
	private void eBKa3HGSSv(object sender, RoutedEventArgs e)
	{
		gceaLFaVaG(2);
	}

	[CompilerGenerated]
	private void hRFaZLNdEP(object? sender, EventArgs e)
	{
		f5MairpKXl();
	}

	internal static bool OplUPZhqnYb1u4wsvnE9()
	{
		return ixcmYHhqVfK57HF3pxt0 == null;
	}
}
