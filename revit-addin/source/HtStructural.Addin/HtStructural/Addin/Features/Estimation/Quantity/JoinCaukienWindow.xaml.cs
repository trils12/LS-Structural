using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Rebar.Foundation;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Estimation.Quantity;

public partial class JoinCaukienWindow : BaseWindow, IComponentConnector, IStyleConnector
{
	public enum AsyncActionType
	{
		None,
		Scan,
		BatchJoin,
		BatchSwitch,
		BatchUnjoin,
		Zoom3D,
		Isolate,
		SingleJoin,
		SingleSwitch,
		SingleUnjoin
	}

	public class TXhSlMT6JM9AkPrltYTl : IExternalEventHandler
	{
		private readonly object BEnT6QT6rtI;

		[CompilerGenerated]
		private AsyncActionType nVqT66iChWX;

		[CompilerGenerated]
		private ICollection<ElementId>? VdJT6rXh0J7;

		[CompilerGenerated]
		private JoinPairItem? hkkT6XDjSP1;

		[CompilerGenerated]
		private List<JoinPairItem>? GvpT60axaRI;

		private static object SnmCP6rZ6mTn4JOvJJTy;

		public AsyncActionType CurrentAction
		{
			[CompilerGenerated]
			get
			{
				return nVqT66iChWX;
			}
			[CompilerGenerated]
			set
			{
				nVqT66iChWX = value;
			}
		}

		public ICollection<ElementId>? SelectedElementIds
		{
			[CompilerGenerated]
			get
			{
				return VdJT6rXh0J7;
			}
			[CompilerGenerated]
			set
			{
				VdJT6rXh0J7 = value;
			}
		}

		public JoinPairItem? TargetPair
		{
			[CompilerGenerated]
			get
			{
				return hkkT6XDjSP1;
			}
			[CompilerGenerated]
			set
			{
				hkkT6XDjSP1 = value;
			}
		}

		public List<JoinPairItem>? TargetPairs
		{
			[CompilerGenerated]
			get
			{
				return GvpT60axaRI;
			}
			[CompilerGenerated]
			set
			{
				GvpT60axaRI = value;
			}
		}

		public TXhSlMT6JM9AkPrltYTl(JoinCaukienWindow joinCaukienWindow_0)
		{
			BEnT6QT6rtI = joinCaukienWindow_0;
		}

		public void Execute(UIApplication uiapplication_0)
		{
			UIDocument activeUIDocument = uiapplication_0.ActiveUIDocument;
			if (activeUIDocument == null)
			{
				return;
			}
			Document document = activeUIDocument.Document;
			try
			{
				switch (CurrentAction)
				{
				case AsyncActionType.SingleUnjoin:
					if (TargetPair != null)
					{
						StructuralJoinHelper.InEU2nFMlFQ(document, new JoinPairItem[1] { TargetPair });
						((DispatcherObject)BEnT6QT6rtI).Dispatcher.Invoke((Action)(() =>
						{
							((JoinCaukienWindow)BEnT6QT6rtI).kY1h5RQRPY();
							((JoinCaukienWindow)BEnT6QT6rtI).eJHhGiDmfo();
							((JoinCaukienWindow)BEnT6QT6rtI).ibAho43tKk($"Đã Unjoin cho cặp {((JoinCaukienWindow)BEnT6QT6rtI).gdTwnUKeJn + 1}.");
						}));
					}
					break;
				case AsyncActionType.BatchSwitch:
					znqT6vdkN45(document);
					break;
				case AsyncActionType.BatchJoin:
					uZUT6bgBh5S(document);
					break;
				case AsyncActionType.SingleJoin:
					if (TargetPair != null)
					{
						StructuralJoinHelper.mJ9U0zSnCJ4(document, new JoinPairItem[1] { TargetPair }, ((JoinCaukienWindow)BEnT6QT6rtI).O3fhpEeUwa);
						((DispatcherObject)BEnT6QT6rtI).Dispatcher.Invoke((Action)(() =>
						{
							((JoinCaukienWindow)BEnT6QT6rtI).kY1h5RQRPY();
							((JoinCaukienWindow)BEnT6QT6rtI).eJHhGiDmfo();
							((JoinCaukienWindow)BEnT6QT6rtI).ibAho43tKk($"Đã thực hiện Join cho cặp {((JoinCaukienWindow)BEnT6QT6rtI).gdTwnUKeJn + 1}.");
						}));
					}
					break;
				case AsyncActionType.Scan:
					m7FT6D8TrcP(document);
					break;
				case AsyncActionType.BatchUnjoin:
					KdaT6B96G9g(document);
					break;
				case AsyncActionType.Isolate:
					if (TargetPair != null)
					{
						StructuralJoinHelper.ED9U2HNhVmf(activeUIDocument, TargetPair);
					}
					break;
				case AsyncActionType.SingleSwitch:
					if (TargetPair != null)
					{
						StructuralJoinHelper.q1dU2VPAgb2(document, new JoinPairItem[1] { TargetPair });
						((DispatcherObject)BEnT6QT6rtI).Dispatcher.Invoke((Action)(() =>
						{
							((JoinCaukienWindow)BEnT6QT6rtI).kY1h5RQRPY();
							((JoinCaukienWindow)BEnT6QT6rtI).eJHhGiDmfo();
							((JoinCaukienWindow)BEnT6QT6rtI).ibAho43tKk($"Đã đảo quyền cắt cho cặp {((JoinCaukienWindow)BEnT6QT6rtI).gdTwnUKeJn + 1}.");
						}));
					}
					break;
				case AsyncActionType.Zoom3D:
					if (TargetPair != null)
					{
						StructuralJoinHelper.iKXU2sLbx67(activeUIDocument, TargetPair);
					}
					break;
				}
			}
			catch (Exception ex)
			{
				Exception ex2 = ex;
				Exception ex3 = ex2;
				((DispatcherObject)BEnT6QT6rtI).Dispatcher.Invoke((Action)(() =>
				{
					MessageBox.Show("Lỗi thao tác Revit: " + ex3.Message, "HT-Structural", MessageBoxButton.OK, MessageBoxImage.Hand);
					((JoinCaukienWindow)BEnT6QT6rtI).ibAho43tKk("Lỗi: " + ex3.Message);
				}));
			}
			finally
			{
				CurrentAction = AsyncActionType.None;
			}
		}

		private void m7FT6D8TrcP(Document document_0)
		{
			string string_ = ((JoinCaukienWindow)BEnT6QT6rtI).FX6hRTlZrH();
			object selectedItem = ((Selector)((JoinCaukienWindow)BEnT6QT6rtI).cmbLevels).SelectedItem;
			object obj;
			if (selectedItem != null)
			{
				obj = selectedItem.ToString();
				if (obj != null)
				{
					goto IL_0040;
				}
			}
			else
			{
				obj = null;
			}
			obj = "";
			goto IL_0040;
			IL_0040:
			string string_2 = (string)obj;
			bool valueOrDefault = ((System.Windows.Controls.Primitives.ToggleButton)((JoinCaukienWindow)BEnT6QT6rtI).chkIncludeCol).IsChecked == true;
			bool valueOrDefault2 = ((System.Windows.Controls.Primitives.ToggleButton)((JoinCaukienWindow)BEnT6QT6rtI).chkIncludeBeam).IsChecked == true;
			bool valueOrDefault3 = ((System.Windows.Controls.Primitives.ToggleButton)((JoinCaukienWindow)BEnT6QT6rtI).chkIncludeWall).IsChecked == true;
			bool valueOrDefault4 = ((System.Windows.Controls.Primitives.ToggleButton)((JoinCaukienWindow)BEnT6QT6rtI).chkIncludeFloor).IsChecked == true;
			bool valueOrDefault5 = ((System.Windows.Controls.Primitives.ToggleButton)((JoinCaukienWindow)BEnT6QT6rtI).chkIncludeFound).IsChecked == true;
			bool valueOrDefault6 = ((System.Windows.Controls.Primitives.ToggleButton)((JoinCaukienWindow)BEnT6QT6rtI).chkIncludeArchWall).IsChecked == true;
			bool valueOrDefault7 = ((System.Windows.Controls.Primitives.ToggleButton)((JoinCaukienWindow)BEnT6QT6rtI).chkIncludeGeneric).IsChecked == true;
			bool valueOrDefault8 = ((System.Windows.Controls.Primitives.ToggleButton)((JoinCaukienWindow)BEnT6QT6rtI).chkIncludeTouchContact).IsChecked == true;
			string string_3 = ((JoinCaukienWindow)BEnT6QT6rtI).txtMarkFilter.Text.Trim();
			List<JoinPairItem> pyBhRawtRfY = StructuralJoinHelper.fMrU0pR0BsC(document_0, string_, SelectedElementIds, string_2, valueOrDefault, valueOrDefault2, valueOrDefault3, valueOrDefault4, valueOrDefault5, valueOrDefault6, valueOrDefault7, valueOrDefault8, string_3, ((JoinCaukienWindow)BEnT6QT6rtI).O3fhpEeUwa, out var hpPhRKmWGjC);
			((DispatcherObject)BEnT6QT6rtI).Dispatcher.Invoke((Action)(() =>
			{
				((JoinCaukienWindow)BEnT6QT6rtI).VsGhzhQZpt = pyBhRawtRfY;
				((JoinCaukienWindow)BEnT6QT6rtI).KAxhJAd3PW(2);
				((JoinCaukienWindow)BEnT6QT6rtI).ibAho43tKk($"Quét hoàn tất: {hpPhRKmWGjC} · Tìm thấy {pyBhRawtRfY.Count} cặp.");
				if (pyBhRawtRfY.Count == 0)
				{
					MessageBox.Show("Kết quả quét cấu kiện:\n- " + hpPhRKmWGjC + "\n- Không phát hiện cặp cấu kiện nào giao cắt/tiếp xúc hoặc đã Join trong phạm vi này.\n\nGợi ý: Bạn có thể chọn phạm vi 'Toàn bộ dự án' hoặc bật tùy chọn 'Quét cả đối tượng tiếp xúc cạnh, mép, mặt (V = 0)'.", "HT-Structural", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				}
			}));
		}

		private void uZUT6bgBh5S(Document document_0)
		{
			if (TargetPairs != null && TargetPairs.Any())
			{
				var (Ey1hRoCMffI, sX2hRkOx2Gr, PaShRAoYCHD) = StructuralJoinHelper.mJ9U0zSnCJ4(document_0, TargetPairs, ((JoinCaukienWindow)BEnT6QT6rtI).O3fhpEeUwa);
				((DispatcherObject)BEnT6QT6rtI).Dispatcher.Invoke((Action)(() =>
				{
					((JoinCaukienWindow)BEnT6QT6rtI).eJHhGiDmfo();
					((JoinCaukienWindow)BEnT6QT6rtI).ibAho43tKk($"Hoàn tất: Đã Join mới {Ey1hRoCMffI} cặp, Đảo chiều {sX2hRkOx2Gr} cặp, Lỗi {PaShRAoYCHD}.");
					MessageBox.Show($"Kết quả giao trừ hình học:\n- Join mới thành công: {Ey1hRoCMffI} cặp\n- Đảo chiều chuẩn ma trận: {sX2hRkOx2Gr} cặp\n- Bỏ qua/Lỗi: {PaShRAoYCHD}", "Kết quả", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				}));
			}
		}

		private void znqT6vdkN45(Document document_0)
		{
			if (TargetPairs != null && TargetPairs.Any())
			{
				int vyBhRdI9NnP = StructuralJoinHelper.q1dU2VPAgb2(document_0, TargetPairs);
				((DispatcherObject)BEnT6QT6rtI).Dispatcher.Invoke((Action)(() =>
				{
					((JoinCaukienWindow)BEnT6QT6rtI).eJHhGiDmfo();
					((JoinCaukienWindow)BEnT6QT6rtI).ibAho43tKk($"Đã đảo quyền cắt (Switch Join) cho {vyBhRdI9NnP} cặp cấu kiện.");
					MessageBox.Show($"Đã đảo quyền cắt thành công cho {vyBhRdI9NnP} cặp cấu kiện!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				}));
			}
		}

		private void KdaT6B96G9g(Document document_0)
		{
			if (TargetPairs != null && TargetPairs.Any())
			{
				int s8ghRzCaQe2 = StructuralJoinHelper.InEU2nFMlFQ(document_0, TargetPairs);
				((DispatcherObject)BEnT6QT6rtI).Dispatcher.Invoke((Action)(() =>
				{
					((JoinCaukienWindow)BEnT6QT6rtI).eJHhGiDmfo();
					((JoinCaukienWindow)BEnT6QT6rtI).ibAho43tKk($"Đã Unjoin thành công {s8ghRzCaQe2} cặp cấu kiện.");
					MessageBox.Show($"Đã hủy Join (Unjoin) cho {s8ghRzCaQe2} cặp cấu kiện!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				}));
			}
		}

		public string GetName()
		{
			return "JoinCauKienAsyncHandler";
		}

		[CompilerGenerated]
		private void xGOT6GyIqYR()
		{
			((JoinCaukienWindow)BEnT6QT6rtI).kY1h5RQRPY();
			((JoinCaukienWindow)BEnT6QT6rtI).eJHhGiDmfo();
			((JoinCaukienWindow)BEnT6QT6rtI).ibAho43tKk($"Đã thực hiện Join cho cặp {((JoinCaukienWindow)BEnT6QT6rtI).gdTwnUKeJn + 1}.");
		}

		[CompilerGenerated]
		private void EAeT6hMKSwv()
		{
			((JoinCaukienWindow)BEnT6QT6rtI).kY1h5RQRPY();
			((JoinCaukienWindow)BEnT6QT6rtI).eJHhGiDmfo();
			((JoinCaukienWindow)BEnT6QT6rtI).ibAho43tKk($"Đã đảo quyền cắt cho cặp {((JoinCaukienWindow)BEnT6QT6rtI).gdTwnUKeJn + 1}.");
		}

		[CompilerGenerated]
		private void fvIT6wjyGv2()
		{
			((JoinCaukienWindow)BEnT6QT6rtI).kY1h5RQRPY();
			((JoinCaukienWindow)BEnT6QT6rtI).eJHhGiDmfo();
			((JoinCaukienWindow)BEnT6QT6rtI).ibAho43tKk($"Đã Unjoin cho cặp {((JoinCaukienWindow)BEnT6QT6rtI).gdTwnUKeJn + 1}.");
		}

		internal static bool hQTUvDrZrYGERyRRyePV()
		{
			return SnmCP6rZ6mTn4JOvJJTy == null;
		}
	}

	private readonly UIApplication eushAN1hgx;

	private UIDocument uW6hF11eHB;

	private Document LHIhYSB5Yw;

	private readonly string MZJhdB4bWe;

	private JoinPriorityMatrix O3fhpEeUwa = new JoinPriorityMatrix();

	private JoinCauKienFullSettings nCeht4H0YZ = new JoinCauKienFullSettings();

	private List<JoinPairItem> VsGhzhQZpt = new List<JoinPairItem>();

	private ObservableCollection<JoinPairItem> rgBwVkp4PW = new ObservableCollection<JoinPairItem>();

	private int gdTwnUKeJn;

	private readonly TXhSlMT6JM9AkPrltYTl CLdwsMqJex;

	private readonly ExternalEvent urXwHLoBZe;

	private CheckBox[,] vDKwUVoIcK = new CheckBox[7, 7];

	private bool B1XwLxNROY;

	internal static object TKlMmmhuj8jYXOG2SucE;

	public JoinCaukienWindow(UIApplication uiapplication_1)
	{
		InitializeComponent();
		eushAN1hgx = uiapplication_1;
		uW6hF11eHB = uiapplication_1.ActiveUIDocument ?? throw new System.InvalidOperationException("No active document.");
		LHIhYSB5Yw = uW6hF11eHB.Document;
		CLdwsMqJex = new TXhSlMT6JM9AkPrltYTl(this);
		urXwHLoBZe = ExternalEvent.Create(CLdwsMqJex);
		string text = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural");
		Directory.CreateDirectory(text);
		MZJhdB4bWe = System.IO.Path.Combine(text, "JoinCauKienSettings.json");
		KUuheyj5SZ();
		Loaded += acphlw052B;
		Closed += (object? sender, EventArgs e) =>
		{
			urXwHLoBZe?.Dispose();
		};
	}

	private void KUuheyj5SZ()
	{
		vDKwUVoIcK[0, 1] = (CheckBox)chk_0_1;
		vDKwUVoIcK[0, 2] = (CheckBox)chk_0_2;
		vDKwUVoIcK[0, 3] = (CheckBox)chk_0_3;
		vDKwUVoIcK[0, 4] = (CheckBox)chk_0_4;
		vDKwUVoIcK[0, 5] = (CheckBox)chk_0_5;
		vDKwUVoIcK[0, 6] = (CheckBox)chk_0_6;
		vDKwUVoIcK[1, 0] = (CheckBox)chk_1_0;
		vDKwUVoIcK[1, 2] = (CheckBox)chk_1_2;
		vDKwUVoIcK[1, 3] = (CheckBox)chk_1_3;
		vDKwUVoIcK[1, 4] = (CheckBox)chk_1_4;
		vDKwUVoIcK[1, 5] = (CheckBox)chk_1_5;
		vDKwUVoIcK[1, 6] = (CheckBox)chk_1_6;
		vDKwUVoIcK[2, 0] = (CheckBox)chk_2_0;
		vDKwUVoIcK[2, 1] = (CheckBox)chk_2_1;
		vDKwUVoIcK[2, 3] = (CheckBox)chk_2_3;
		vDKwUVoIcK[2, 4] = (CheckBox)chk_2_4;
		vDKwUVoIcK[2, 5] = (CheckBox)chk_2_5;
		vDKwUVoIcK[2, 6] = (CheckBox)chk_2_6;
		vDKwUVoIcK[3, 0] = (CheckBox)chk_3_0;
		vDKwUVoIcK[3, 1] = (CheckBox)chk_3_1;
		vDKwUVoIcK[3, 2] = (CheckBox)chk_3_2;
		vDKwUVoIcK[3, 4] = (CheckBox)chk_3_4;
		vDKwUVoIcK[3, 5] = (CheckBox)chk_3_5;
		vDKwUVoIcK[3, 6] = (CheckBox)chk_3_6;
		vDKwUVoIcK[4, 0] = (CheckBox)chk_4_0;
		vDKwUVoIcK[4, 1] = (CheckBox)chk_4_1;
		vDKwUVoIcK[4, 2] = (CheckBox)chk_4_2;
		vDKwUVoIcK[4, 3] = (CheckBox)chk_4_3;
		vDKwUVoIcK[4, 5] = (CheckBox)chk_4_5;
		vDKwUVoIcK[4, 6] = (CheckBox)chk_4_6;
		vDKwUVoIcK[5, 0] = (CheckBox)chk_5_0;
		vDKwUVoIcK[5, 1] = (CheckBox)chk_5_1;
		vDKwUVoIcK[5, 2] = (CheckBox)chk_5_2;
		vDKwUVoIcK[5, 3] = (CheckBox)chk_5_3;
		vDKwUVoIcK[5, 4] = (CheckBox)chk_5_4;
		vDKwUVoIcK[5, 6] = (CheckBox)chk_5_6;
		vDKwUVoIcK[6, 0] = (CheckBox)chk_6_0;
		vDKwUVoIcK[6, 1] = (CheckBox)chk_6_1;
		vDKwUVoIcK[6, 2] = (CheckBox)chk_6_2;
		vDKwUVoIcK[6, 3] = (CheckBox)chk_6_3;
		vDKwUVoIcK[6, 4] = (CheckBox)chk_6_4;
		vDKwUVoIcK[6, 5] = (CheckBox)chk_6_5;
	}

	private void acphlw052B(object sender, RoutedEventArgs e)
	{
		try
		{
			((Selector)cmbFilterStatus).SelectedIndex = 0;
			((Selector)cmbFilterCategory).SelectedIndex = 0;
			geJhMvlUpl();
			hsxhjTa3QS();
			JbYh9ChBQc();
			((ItemsControl)dgClashPairs).ItemsSource = rgBwVkp4PW;
		}
		catch (Exception ex)
		{
			MessageBox.Show("Loi khoi tao: " + ex.Message, "HT-Structural", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void geJhMvlUpl()
	{
		((ItemsControl)cmbLevels).Items.Clear();
		((ItemsControl)cmbLevels).Items.Add("Tất cả các tầng");
		foreach (Level item in (from Level l in new FilteredElementCollector(LHIhYSB5Yw).OfClass(typeof(Level))
			orderby l.Elevation
			select l).ToList())
		{
			((ItemsControl)cmbLevels).Items.Add(item.Name);
		}
		((Selector)cmbLevels).SelectedIndex = 0;
	}

	private void JbYh9ChBQc()
	{
		for (int i = 0; i < 7; i++)
		{
			for (int j = 0; j < 7; j++)
			{
				if (i != j)
				{
					CheckBox checkBox = vDKwUVoIcK[i, j];
					if (checkBox != null)
					{
						bool value = O3fhpEeUwa.Matrix[i][j];
						checkBox.IsChecked = value;
						checkBox.IsEnabled = true;
					}
				}
			}
		}
	}

	private void r2ahxc2AGO(object sender, RoutedEventArgs e)
	{
		if (!(sender is CheckBox { Tag: string tag } checkBox))
		{
			return;
		}
		string[] array = tag.Split(',');
		if (array.Length != 2 || !int.TryParse(array[0], out var result) || !int.TryParse(array[1], out var result2))
		{
			return;
		}
		bool valueOrDefault = checkBox.IsChecked == true;
		O3fhpEeUwa.hrwU03mrjot((StructuralJoinCategory)result, (StructuralJoinCategory)result2, valueOrDefault);
		CheckBox checkBox2 = vDKwUVoIcK[result2, result];
		if (checkBox2 != null)
		{
			if (valueOrDefault)
			{
				checkBox2.IsChecked = false;
			}
			checkBox2.IsEnabled = true;
		}
		string value = StructuralJoinHelper.Aa0U0qrvnAl((StructuralJoinCategory)result2);
		string value2 = StructuralJoinHelper.Aa0U0qrvnAl((StructuralJoinCategory)result);
		ibAho43tKk($"Đã lưu quy tắc: {value} {((!valueOrDefault) ? "không cắt" : "cắt")} {value2}.");
	}

	private void JqXhmVhe8A(object sender, RoutedEventArgs e)
	{
		O3fhpEeUwa.Clear();
		JbYh9ChBQc();
		ibAho43tKk("Đã bỏ tất cả các ô trong ma trận.");
	}

	private void hsxhjTa3QS()
	{
		if (File.Exists(MZJhdB4bWe))
		{
			try
			{
				JoinCauKienFullSettings joinCauKienFullSettings = JsonSerializerHelper.cGBnYC0I6N9<JoinCauKienFullSettings>(File.ReadAllText(MZJhdB4bWe));
				if (joinCauKienFullSettings != null)
				{
					nCeht4H0YZ = joinCauKienFullSettings;
				}
			}
			catch
			{
				nCeht4H0YZ = new JoinCauKienFullSettings();
			}
		}
		if (nCeht4H0YZ == null)
		{
			nCeht4H0YZ = new JoinCauKienFullSettings();
		}
		if (nCeht4H0YZ.Templates == null)
		{
			nCeht4H0YZ.Templates = new Dictionary<string, JoinTemplateItem>();
		}
		if (!nCeht4H0YZ.Templates.TryGetValue("Mặc định", out var value) || value?.Matrix == null || value.Matrix.Length < 7)
		{
			JoinTemplateItem joinTemplateItem = new JoinTemplateItem
			{
				Name = "Mặc định"
			};
			JoinPriorityMatrix joinPriorityMatrix = new JoinPriorityMatrix();
			joinPriorityMatrix.LP9U0cPEY8W();
			joinTemplateItem.Matrix = joinPriorityMatrix.Matrix;
			nCeht4H0YZ.Templates["Mặc định"] = joinTemplateItem;
		}
		((System.Windows.Controls.Primitives.ToggleButton)chkIncludeCol).IsChecked = nCeht4H0YZ.IncludeCol;
		((System.Windows.Controls.Primitives.ToggleButton)chkIncludeBeam).IsChecked = nCeht4H0YZ.IncludeBeam;
		((System.Windows.Controls.Primitives.ToggleButton)chkIncludeWall).IsChecked = nCeht4H0YZ.IncludeWall;
		((System.Windows.Controls.Primitives.ToggleButton)chkIncludeFloor).IsChecked = nCeht4H0YZ.IncludeFloor;
		((System.Windows.Controls.Primitives.ToggleButton)chkIncludeFound).IsChecked = nCeht4H0YZ.IncludeFound;
		((System.Windows.Controls.Primitives.ToggleButton)chkIncludeArchWall).IsChecked = nCeht4H0YZ.IncludeArchWall;
		((System.Windows.Controls.Primitives.ToggleButton)chkIncludeGeneric).IsChecked = nCeht4H0YZ.IncludeGeneric;
		((System.Windows.Controls.Primitives.ToggleButton)chkIncludeTouchContact).IsChecked = nCeht4H0YZ.IncludeTouchContact;
		txtMarkFilter.Text = nCeht4H0YZ.MarkFilter ?? "";
		kaVhcYo1if();
		string text = nCeht4H0YZ.LastTemplateName;
		if (string.IsNullOrEmpty(text) || !nCeht4H0YZ.Templates.ContainsKey(text))
		{
			text = "Mặc định";
		}
		((Selector)cmbTemplates).SelectedItem = text;
		apjhTa2b1r(text);
	}

	private void PQhhN33ADF()
	{
		try
		{
			JoinCauKienFullSettings joinCauKienFullSettings = nCeht4H0YZ;
			object selectedItem = ((Selector)cmbTemplates).SelectedItem;
			object obj;
			if (selectedItem == null)
			{
				obj = null;
			}
			else
			{
				obj = selectedItem.ToString();
				if (obj != null)
				{
					goto IL_001e;
				}
			}
			obj = "Mặc định";
			goto IL_001e;
			IL_0064:
			JoinCauKienFullSettings joinCauKienFullSettings2;
			object obj2;
			joinCauKienFullSettings2.SelectedLevelName = (string)obj2;
			nCeht4H0YZ.IncludeCol = ((System.Windows.Controls.Primitives.ToggleButton)chkIncludeCol).IsChecked == true;
			nCeht4H0YZ.IncludeBeam = ((System.Windows.Controls.Primitives.ToggleButton)chkIncludeBeam).IsChecked == true;
			nCeht4H0YZ.IncludeWall = ((System.Windows.Controls.Primitives.ToggleButton)chkIncludeWall).IsChecked == true;
			nCeht4H0YZ.IncludeFloor = ((System.Windows.Controls.Primitives.ToggleButton)chkIncludeFloor).IsChecked == true;
			nCeht4H0YZ.IncludeFound = ((System.Windows.Controls.Primitives.ToggleButton)chkIncludeFound).IsChecked == true;
			nCeht4H0YZ.IncludeArchWall = ((System.Windows.Controls.Primitives.ToggleButton)chkIncludeArchWall).IsChecked == true;
			nCeht4H0YZ.IncludeGeneric = ((System.Windows.Controls.Primitives.ToggleButton)chkIncludeGeneric).IsChecked == true;
			nCeht4H0YZ.IncludeTouchContact = ((System.Windows.Controls.Primitives.ToggleButton)chkIncludeTouchContact).IsChecked == true;
			nCeht4H0YZ.MarkFilter = txtMarkFilter.Text.Trim();
			string contents = JsonSerializerHelper.McUnYeWLV6q(nCeht4H0YZ);
			File.WriteAllText(MZJhdB4bWe, contents);
			return;
			IL_001e:
			joinCauKienFullSettings.LastTemplateName = (string)obj;
			nCeht4H0YZ.Scope = FX6hRTlZrH();
			joinCauKienFullSettings2 = nCeht4H0YZ;
			object selectedItem2 = ((Selector)cmbLevels).SelectedItem;
			if (selectedItem2 == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = selectedItem2.ToString();
				if (obj2 != null)
				{
					goto IL_0064;
				}
			}
			obj2 = "";
			goto IL_0064;
		}
		catch
		{
		}
	}

	private void kaVhcYo1if()
	{
		((ItemsControl)cmbTemplates).Items.Clear();
		if (nCeht4H0YZ?.Templates == null)
		{
			return;
		}
		foreach (string item in nCeht4H0YZ.Templates.Keys.OrderBy((string k) => (k == "Mặc định") ? "0" : k))
		{
			((ItemsControl)cmbTemplates).Items.Add(item);
		}
	}

	private void apjhTa2b1r(string string_1)
	{
		if (nCeht4H0YZ?.Templates == null || !nCeht4H0YZ.Templates.TryGetValue(string_1, out var value))
		{
			return;
		}
		O3fhpEeUwa.LP9U0cPEY8W();
		if (value?.Matrix != null)
		{
			for (int i = 0; i < 7; i++)
			{
				if (i >= value.Matrix.Length || value.Matrix[i] == null)
				{
					continue;
				}
				for (int j = 0; j < 7; j++)
				{
					if (j < value.Matrix[i].Length)
					{
						O3fhpEeUwa.Matrix[i][j] = value.Matrix[i][j];
					}
				}
			}
		}
		JbYh9ChBQc();
		ibAho43tKk("Đã nạp cấu hình: '" + string_1 + "'");
	}

	private void AKuh3oxUKq(object sender, SelectionChangedEventArgs e)
	{
		if (((Selector)cmbTemplates).SelectedItem is string string_)
		{
			apjhTa2b1r(string_);
		}
	}

	private void nyDhZWaXIE(object sender, RoutedEventArgs e)
	{
		string text = txtTemplateName.Text.Trim();
		if (string.IsNullOrEmpty(text))
		{
			MessageBox.Show("Vui lòng nhập tên cấu hình mới vào ô bên cạnh!", "HT-Structural", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return;
		}
		JoinTemplateItem value = new JoinTemplateItem
		{
			Name = text,
			Matrix = O3fhpEeUwa.ibEU0ZMbrOE().Matrix
		};
		nCeht4H0YZ.Templates[text] = value;
		PQhhN33ADF();
		kaVhcYo1if();
		((Selector)cmbTemplates).SelectedItem = text;
		txtTemplateName.Text = "";
		ibAho43tKk("Đã lưu cấu hình '" + text + "' thành công.");
	}

	private void E6ehPHdBPo(object sender, RoutedEventArgs e)
	{
		string text = ((Selector)cmbTemplates).SelectedItem?.ToString();
		if (string.IsNullOrEmpty(text) || text == "Mặc định")
		{
			MessageBox.Show("Không thể xóa cấu hình 'Mặc định'!", "HT-Structural", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
		else if (MessageBox.Show("Bạn có chắc chắn muốn xóa cấu hình '" + text + "'?", "Xác nhận xóa", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			nCeht4H0YZ.Templates.Remove(text);
			PQhhN33ADF();
			kaVhcYo1if();
			((Selector)cmbTemplates).SelectedIndex = 0;
			ibAho43tKk("Đã xóa cấu hình '" + text + "'.");
		}
	}

	private string FX6hRTlZrH()
	{
		if (((System.Windows.Controls.Primitives.ToggleButton)rbScopeSelection).IsChecked != true)
		{
			if (((System.Windows.Controls.Primitives.ToggleButton)rbScopeLevel).IsChecked != true)
			{
				if (((System.Windows.Controls.Primitives.ToggleButton)rbScopeProject).IsChecked != true)
				{
					return "active_view";
				}
				return "project";
			}
			return "level";
		}
		return "selection";
	}

	private void KAxhJAd3PW(int int_1)
	{
		((UIElement)tab1Content).Visibility = ((int_1 != 1) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
		((UIElement)tab2Content).Visibility = ((int_1 != 2) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
		((UIElement)tab3Content).Visibility = ((int_1 != 3) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
		((System.Windows.Controls.Control)tabBtn1).Background = ((int_1 != 1) ? Brushes.Transparent : new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString("#1C2635")));
		((System.Windows.Controls.Control)tabBtn1).BorderBrush = ((int_1 != 1) ? Brushes.Transparent : new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString("#0284C7")));
		((System.Windows.Controls.Control)tabBtn2).Background = ((int_1 != 2) ? Brushes.Transparent : new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString("#1C2635")));
		((System.Windows.Controls.Control)tabBtn2).BorderBrush = ((int_1 != 2) ? Brushes.Transparent : new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString("#0284C7")));
		((System.Windows.Controls.Control)tabBtn3).Background = ((int_1 != 3) ? Brushes.Transparent : new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString("#1C2635")));
		((System.Windows.Controls.Control)tabBtn3).BorderBrush = ((int_1 != 3) ? Brushes.Transparent : new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString("#0284C7")));
		switch (int_1)
		{
		case 3:
			I99h876sDc();
			kY1h5RQRPY();
			break;
		case 2:
			eJHhGiDmfo();
			break;
		}
	}

	private void dtAhD4Rldh(object sender, RoutedEventArgs e)
	{
		KAxhJAd3PW(1);
	}

	private void VHhhbourhj(object sender, RoutedEventArgs e)
	{
		KAxhJAd3PW(2);
	}

	private void bm5hvkl52a(object sender, RoutedEventArgs e)
	{
		KAxhJAd3PW(3);
	}

	private void m7phBBVc7d(object sender, RoutedEventArgs e)
	{
		PQhhN33ADF();
		ibAho43tKk("Đang quét cấu kiện và phân tích va chạm hình học Solid...");
		if (FX6hRTlZrH() == "selection")
		{
			Hide();
			ICollection<ElementId> collection = null;
			try
			{
				SelectionPromptBanner.Show("CHỌN CẤU KIỆN", "Quét chọn các cấu kiện trên mô hình để giao trừ hình học", "Nhấn ESC hoặc Finish để hoàn tất");
				collection = (from r in uW6hF11eHB.Selection.PickObjects(ObjectType.Element, "Quét chọn các cấu kiện")
					select r.ElementId).ToList();
			}
			catch (Autodesk.Revit.Exceptions.OperationCanceledException)
			{
				Show();
				SelectionPromptBanner.kgo9bEPQU1();
				ibAho43tKk("Đã hủy thao tác chọn.");
				return;
			}
			finally
			{
				SelectionPromptBanner.kgo9bEPQU1();
				Show();
			}
			if (collection == null || !collection.Any())
			{
				MessageBox.Show("Không có cấu kiện nào được chọn!", "HT-Structural", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				return;
			}
			CLdwsMqJex.SelectedElementIds = collection;
		}
		CLdwsMqJex.CurrentAction = AsyncActionType.Scan;
		urXwHLoBZe.Raise();
	}

	private void eJHhGiDmfo()
	{
		if (txtSearchClash == null || cmbFilterStatus == null || cmbFilterCategory == null || rgBwVkp4PW == null || VsGhzhQZpt == null)
		{
			return;
		}
		string text = ((System.Windows.Controls.TextBox)txtSearchClash).Text;
		object obj;
		if (text != null)
		{
			obj = text.Trim().ToLowerInvariant();
			if (obj != null)
			{
				goto IL_00fd;
			}
		}
		else
		{
			obj = null;
		}
		obj = "";
		goto IL_00fd;
		IL_0121:
		object obj2;
		string text2 = (string)obj2;
		ComboBoxItem obj3 = ((Selector)cmbFilterCategory).SelectedItem as ComboBoxItem;
		object obj4;
		if (obj3 != null)
		{
			object content = obj3.Content;
			if (content != null)
			{
				obj4 = content.ToString();
				if (obj4 != null)
				{
					goto IL_014e;
				}
			}
			else
			{
				obj4 = null;
			}
		}
		else
		{
			obj4 = null;
		}
		obj4 = "Tất cả các cặp";
		goto IL_014e;
		IL_00fd:
		string VLjT6fET0FM = (string)obj;
		ComboBoxItem obj5 = ((Selector)cmbFilterStatus).SelectedItem as ComboBoxItem;
		if (obj5 == null)
		{
			obj2 = null;
		}
		else
		{
			object content2 = obj5.Content;
			if (content2 == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = content2.ToString();
				if (obj2 != null)
				{
					goto IL_0121;
				}
			}
		}
		obj2 = "Tất cả trạng thái";
		goto IL_0121;
		IL_014e:
		string text3 = (string)obj4;
		rgBwVkp4PW.Clear();
		IEnumerable<JoinPairItem> enumerable = VsGhzhQZpt.AsEnumerable();
		if (!string.IsNullOrEmpty(VLjT6fET0FM))
		{
			enumerable = enumerable.Where((JoinPairItem p) => p.ElementNameA.ToLowerInvariant().Contains(VLjT6fET0FM) || p.ElementNameB.ToLowerInvariant().Contains(VLjT6fET0FM));
		}
		switch (text2)
		{
		case "Đã chuẩn":
			enumerable = enumerable.Where((JoinPairItem p) => p.Status == ClashJoinStatus.Correct);
			break;
		case "Chỉ giao cắt (V > 0)":
			enumerable = enumerable.Where((JoinPairItem p) => !p.IsTouchContact);
			break;
		case "Chưa Join":
			enumerable = enumerable.Where((JoinPairItem p) => p.Status == ClashJoinStatus.Unjoined);
			break;
		case "Cắt ngược":
			enumerable = enumerable.Where((JoinPairItem p) => p.Status == ClashJoinStatus.WrongOrder);
			break;
		case "Chỉ tiếp xúc (V = 0)":
			enumerable = enumerable.Where((JoinPairItem p) => p.IsTouchContact);
			break;
		}
		switch (text3)
		{
		case "Cột - Dầm":
			enumerable = enumerable.Where((JoinPairItem p) =>
			{
				if (p.CatA == StructuralJoinCategory.Column && p.CatB == StructuralJoinCategory.Beam)
				{
					return true;
				}
				return p.CatB == StructuralJoinCategory.Column && p.CatA == StructuralJoinCategory.Beam;
			});
			break;
		case "Cột - Sàn":
			enumerable = enumerable.Where((JoinPairItem p) =>
			{
				if (p.CatA == StructuralJoinCategory.Column && p.CatB == StructuralJoinCategory.Floor)
				{
					return true;
				}
				return p.CatB == StructuralJoinCategory.Column && p.CatA == StructuralJoinCategory.Floor;
			});
			break;
		case "Liên quan Tường KT":
			enumerable = enumerable.Where((JoinPairItem p) => p.CatA == StructuralJoinCategory.ArchWall || p.CatB == StructuralJoinCategory.ArchWall);
			break;
		case "Dầm - Sàn":
			enumerable = enumerable.Where((JoinPairItem p) =>
			{
				if (p.CatA == StructuralJoinCategory.Beam && p.CatB == StructuralJoinCategory.Floor)
				{
					return true;
				}
				return p.CatB == StructuralJoinCategory.Beam && p.CatA == StructuralJoinCategory.Floor;
			});
			break;
		case "Dầm - Vách":
			enumerable = enumerable.Where((JoinPairItem p) => (p.CatA == StructuralJoinCategory.Beam && p.CatB == StructuralJoinCategory.Wall) || (p.CatB == StructuralJoinCategory.Beam && p.CatA == StructuralJoinCategory.Wall));
			break;
		case "Cột - Móng":
			enumerable = enumerable.Where((JoinPairItem p) =>
			{
				if (p.CatA == StructuralJoinCategory.Column && p.CatB == StructuralJoinCategory.Foundation)
				{
					return true;
				}
				return p.CatB == StructuralJoinCategory.Column && p.CatA == StructuralJoinCategory.Foundation;
			});
			break;
		case "Liên quan Generic Model":
			enumerable = enumerable.Where((JoinPairItem p) => p.CatA == StructuralJoinCategory.GenericModel || p.CatB == StructuralJoinCategory.GenericModel);
			break;
		}
		foreach (JoinPairItem item in enumerable)
		{
			rgBwVkp4PW.Add(item);
		}
		VRRhh7pa3l();
	}

	private void VRRhh7pa3l()
	{
		if (VsGhzhQZpt != null && txtSummaryStats != null && txtTab2Badge != null)
		{
			int value = Enumerable.Count(VsGhzhQZpt, (JoinPairItem p) => p.IsSelected);
			int count = VsGhzhQZpt.Count;
			txtSummaryStats.Text = $"Đã chọn: {value} / Tổng: {count} cặp";
			txtTab2Badge.Text = $"{count} cặp";
		}
	}

	private void SB2hwDg79j(object sender, TextChangedEventArgs e)
	{
		eJHhGiDmfo();
	}

	private void Um7hQEYAG1(object sender, SelectionChangedEventArgs e)
	{
		eJHhGiDmfo();
	}

	private void Tu7h63bjp0(object sender, SelectionChangedEventArgs e)
	{
		eJHhGiDmfo();
	}

	private void uHthrkJQMY(object sender, RoutedEventArgs e)
	{
		if (!(sender is CheckBox { IsChecked: var isChecked }))
		{
			return;
		}
		bool valueOrDefault = isChecked == true;
		foreach (JoinPairItem item in rgBwVkp4PW)
		{
			item.IsSelected = valueOrDefault;
		}
		VRRhh7pa3l();
	}

	private void XkthXapuIf(object sender, RoutedEventArgs e)
	{
		VRRhh7pa3l();
	}

	private void Qavh0bxPYZ(object sender, RoutedEventArgs e)
	{
		if (sender is Button { DataContext: JoinPairItem dataContext })
		{
			gdTwnUKeJn = VsGhzhQZpt.IndexOf(dataContext);
			if (gdTwnUKeJn < 0)
			{
				gdTwnUKeJn = 0;
			}
			KAxhJAd3PW(3);
		}
	}

	private void bfYh2OxjPh(object sender, RoutedEventArgs e)
	{
		if (sender is Button { DataContext: JoinPairItem dataContext })
		{
			CLdwsMqJex.TargetPair = dataContext;
			CLdwsMqJex.CurrentAction = AsyncActionType.Zoom3D;
			urXwHLoBZe.Raise();
		}
	}

	private void OuphfaIwEB(object sender, RoutedEventArgs e)
	{
		JoinPairItem joinPairItem2 = (((Selector)dgClashPairs).SelectedItem as JoinPairItem) ?? rgBwVkp4PW.FirstOrDefault((JoinPairItem p) => p.IsSelected);
		if (joinPairItem2 == null)
		{
			MessageBox.Show("Vui lòng chọn một dòng cấu kiện để xem 3D!", "HT-Structural", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			return;
		}
		CLdwsMqJex.TargetPair = joinPairItem2;
		CLdwsMqJex.CurrentAction = AsyncActionType.Zoom3D;
		urXwHLoBZe.Raise();
	}

	private void bPXhIhxowU(object sender, RoutedEventArgs e)
	{
		JoinPairItem joinPairItem2 = (((Selector)dgClashPairs).SelectedItem as JoinPairItem) ?? rgBwVkp4PW.FirstOrDefault((JoinPairItem p) => p.IsSelected);
		if (joinPairItem2 == null)
		{
			MessageBox.Show("Vui lòng chọn một dòng cấu kiện để cô lập!", "HT-Structural", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			return;
		}
		CLdwsMqJex.TargetPair = joinPairItem2;
		CLdwsMqJex.CurrentAction = AsyncActionType.Isolate;
		urXwHLoBZe.Raise();
	}

	private void ko3hyMkEGG(object sender, RoutedEventArgs e)
	{
		List<JoinPairItem> list = VsGhzhQZpt.Where((JoinPairItem p) => p.IsSelected).ToList();
		if (list.Any())
		{
			CLdwsMqJex.TargetPairs = list;
			CLdwsMqJex.CurrentAction = AsyncActionType.BatchJoin;
			urXwHLoBZe.Raise();
		}
		else
		{
			MessageBox.Show("Vui lòng tick chọn ít nhất 1 cặp cấu kiện trong danh sách để chạy Join!", "HT-Structural", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private void Ae7hSMvpMM(object sender, RoutedEventArgs e)
	{
		List<JoinPairItem> list = VsGhzhQZpt.Where((JoinPairItem p) => p.IsSelected).ToList();
		if (list.Any())
		{
			CLdwsMqJex.TargetPairs = list;
			CLdwsMqJex.CurrentAction = AsyncActionType.BatchSwitch;
			urXwHLoBZe.Raise();
		}
		else
		{
			MessageBox.Show("Vui lòng tick chọn ít nhất 1 cặp cấu kiện trong danh sách để đảo quyền cắt!", "HT-Structural", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private void F1AhWmZVq6(object sender, RoutedEventArgs e)
	{
		List<JoinPairItem> list = VsGhzhQZpt.Where((JoinPairItem p) => p.IsSelected).ToList();
		if (!list.Any())
		{
			MessageBox.Show("Vui lòng tick chọn ít nhất 1 cặp cấu kiện trong danh sách để Unjoin!", "HT-Structural", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
		else if (MessageBox.Show($"Bạn có chắc chắn muốn hủy Join (Unjoin) cho {list.Count} cặp cấu kiện đã chọn?", "Xác nhận Unjoin", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			CLdwsMqJex.TargetPairs = list;
			CLdwsMqJex.CurrentAction = AsyncActionType.BatchUnjoin;
			urXwHLoBZe.Raise();
		}
	}

	private void I99h876sDc()
	{
		((ItemsControl)cmbClashSelector).Items.Clear();
		if (VsGhzhQZpt.Any())
		{
			for (int i = 0; i < VsGhzhQZpt.Count; i++)
			{
				JoinPairItem joinPairItem2 = VsGhzhQZpt[i];
				string value = joinPairItem2.ElementNameA.Split('(')[0].Trim();
				string value2 = joinPairItem2.ElementNameB.Split('(')[0].Trim();
				string value3 = (joinPairItem2.IsTouchContact ? "Tiếp xúc" : $"{joinPairItem2.IntersectVolumeM3:F4} m³");
				((ItemsControl)cmbClashSelector).Items.Add($"Cặp {i + 1}: {value} vs {value2} ({value3})");
			}
			if (gdTwnUKeJn < 0 || gdTwnUKeJn >= VsGhzhQZpt.Count)
			{
				gdTwnUKeJn = 0;
			}
			((Selector)cmbClashSelector).SelectedIndex = gdTwnUKeJn;
			txtClashIndexBadge.Text = $"{gdTwnUKeJn + 1} / {VsGhzhQZpt.Count}";
		}
		else
		{
			txtClashIndexBadge.Text = "0 / 0";
		}
	}

	private void kY1h5RQRPY()
	{
		if (!VsGhzhQZpt.Any() || gdTwnUKeJn < 0 || gdTwnUKeJn >= VsGhzhQZpt.Count)
		{
			txtDetailA.Text = "-";
			txtLevelA.Text = "Tầng: -";
			txtDetailB.Text = "-";
			txtLevelB.Text = "Tầng: -";
			txtDetailVol.Text = "0.0000 m³";
			txtDetailMatrix.Text = "-";
			txtDetailStatus.Text = "Chưa có dữ liệu";
			((System.Windows.Controls.Panel)canvas3D).Children.Clear();
			return;
		}
		JoinPairItem joinPairItem2 = VsGhzhQZpt[gdTwnUKeJn];
		txtDetailA.Text = joinPairItem2.ElementNameA;
		txtLevelA.Text = "Tầng: " + joinPairItem2.LevelNameA;
		txtDetailB.Text = joinPairItem2.ElementNameB;
		txtLevelB.Text = "Tầng: " + joinPairItem2.LevelNameB;
		txtDetailVol.Text = ((!joinPairItem2.IsTouchContact) ? $"{joinPairItem2.IntersectVolumeM3:F4} m³" : "Tiếp xúc (0 m³)");
		txtDetailMatrix.Text = joinPairItem2.MatrixDirection;
		txtDetailStatus.Text = joinPairItem2.StatusBadgeText;
		txtDetailStatus.Foreground = new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString(joinPairItem2.StatusBadgeForeground));
		borderDetailStatus.Background = new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString(joinPairItem2.StatusBadgeBackground));
		borderDetailStatus.BorderBrush = new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString(joinPairItem2.StatusBadgeBorder));
		txtClashIndexBadge.Text = $"{gdTwnUKeJn + 1} / {VsGhzhQZpt.Count}";
		oKShqjLmyT(joinPairItem2);
	}

	private void tnghupdxpN(object sender, SelectionChangedEventArgs e)
	{
		if (((Selector)cmbClashSelector).SelectedIndex >= 0)
		{
			gdTwnUKeJn = ((Selector)cmbClashSelector).SelectedIndex;
			kY1h5RQRPY();
		}
	}

	private void NH2h1ptGTn(object sender, RoutedEventArgs e)
	{
		if (VsGhzhQZpt.Any())
		{
			gdTwnUKeJn--;
			if (gdTwnUKeJn < 0)
			{
				gdTwnUKeJn = VsGhzhQZpt.Count - 1;
			}
			((Selector)cmbClashSelector).SelectedIndex = gdTwnUKeJn;
		}
	}

	private void tCZh7xNNtx(object sender, RoutedEventArgs e)
	{
		if (VsGhzhQZpt.Any())
		{
			gdTwnUKeJn++;
			if (gdTwnUKeJn >= VsGhzhQZpt.Count)
			{
				gdTwnUKeJn = 0;
			}
			((Selector)cmbClashSelector).SelectedIndex = gdTwnUKeJn;
		}
	}

	private void xCwhOk5dVm(object sender, SizeChangedEventArgs e)
	{
		if (VsGhzhQZpt.Any() && gdTwnUKeJn >= 0 && gdTwnUKeJn < VsGhzhQZpt.Count)
		{
			oKShqjLmyT(VsGhzhQZpt[gdTwnUKeJn]);
		}
	}

	private void oKShqjLmyT(JoinPairItem joinPairItem_0)
	{
		((System.Windows.Controls.Panel)canvas3D).Children.Clear();
		double actualWidth = ((FrameworkElement)canvas3D).ActualWidth;
		double actualHeight = ((FrameworkElement)canvas3D).ActualHeight;
		if (actualWidth >= 50.0 && actualHeight >= 50.0)
		{
			double num = actualWidth / 2.0;
			double num2 = actualHeight / 2.0;
			bool flag = joinPairItem_0.CatA == StructuralJoinCategory.Column || joinPairItem_0.CatA == StructuralJoinCategory.Wall || joinPairItem_0.CatA == StructuralJoinCategory.ArchWall;
			if (joinPairItem_0.CatB == StructuralJoinCategory.Column || joinPairItem_0.CatB == StructuralJoinCategory.Wall)
			{
				_ = 1;
			}
			else
				_ = joinPairItem_0.CatB == StructuralJoinCategory.ArchWall;
			double num3 = (flag ? 54 : 260);
			double num4 = ((!flag) ? 54 : 200);
			double num5 = num - num3 / 2.0;
			double num6 = num2 - num4 / 2.0;
			System.Windows.Shapes.Rectangle element = new System.Windows.Shapes.Rectangle
			{
				Width = num3,
				Height = num4,
				Fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(50, 2, 132, 199)),
				Stroke = new SolidColorBrush(System.Windows.Media.Color.FromArgb(200, 2, 132, 199)),
				StrokeThickness = 1.5,
				RadiusX = 3.0,
				RadiusY = 3.0
			};
			Canvas.SetLeft(element, num5);
			Canvas.SetTop(element, num6);
			((System.Windows.Controls.Panel)canvas3D).Children.Add(element);
			double num7 = ((!flag) ? 54 : 260);
			double num8 = ((!flag) ? 200 : 54);
			double num9 = num - num7 / 2.0;
			double num10 = num2 - num8 / 2.0;
			System.Windows.Shapes.Rectangle element2 = new System.Windows.Shapes.Rectangle
			{
				Width = num7,
				Height = num8,
				Fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(45, 148, 163, 184)),
				Stroke = new SolidColorBrush(System.Windows.Media.Color.FromArgb(180, 148, 163, 184)),
				StrokeThickness = 1.5,
				RadiusX = 3.0,
				RadiusY = 3.0
			};
			Canvas.SetLeft(element2, num9);
			Canvas.SetTop(element2, num10);
			((System.Windows.Controls.Panel)canvas3D).Children.Add(element2);
			double num11 = Math.Min(num3, num7);
			double num12 = Math.Min(num4, num8);
			double num13 = num - num11 / 2.0;
			double num14 = num2 - num12 / 2.0;
			ClashJoinStatus status = joinPairItem_0.Status;
			System.Windows.Media.Color color;
			if (status == ClashJoinStatus.WrongOrder)
			{
				color = (System.Windows.Media.Color)ColorConverter.ConvertFromString("#F59E0B");
			}
			else
			{
				color = ((status == ClashJoinStatus.Correct) ? ((System.Windows.Media.Color)ColorConverter.ConvertFromString("#10B981")) : ((System.Windows.Media.Color)ColorConverter.ConvertFromString("#EF4444")));
			}
			System.Windows.Media.Color color2 = color;
			System.Windows.Shapes.Rectangle element3 = new System.Windows.Shapes.Rectangle
			{
				Width = num11,
				Height = num12,
				Fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(75, color2.R, color2.G, color2.B)),
				Stroke = new SolidColorBrush(color2),
				StrokeThickness = 2.0,
				StrokeDashArray = new DoubleCollection { 4.0, 3.0 }
			};
			Canvas.SetLeft(element3, num13);
			Canvas.SetTop(element3, num14);
			((System.Windows.Controls.Panel)canvas3D).Children.Add(element3);
			TextBlock element4 = new TextBlock
			{
				Text = joinPairItem_0.ElementNameA.Split('(')[0].Trim(),
				Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(241, 245, 249)),
				FontSize = 11.0,
				FontWeight = FontWeights.SemiBold
			};
			Canvas.SetLeft(element4, num5 + 6.0);
			Canvas.SetTop(element4, num6 + 6.0);
			((System.Windows.Controls.Panel)canvas3D).Children.Add(element4);
			TextBlock element5 = new TextBlock
			{
				Text = joinPairItem_0.ElementNameB.Split('(')[0].Trim(),
				Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(203, 213, 225)),
				FontSize = 11.0
			};
			Canvas.SetLeft(element5, num9 + num7 - 75.0);
			Canvas.SetTop(element5, num10 + 6.0);
			((System.Windows.Controls.Panel)canvas3D).Children.Add(element5);
			TextBlock element6 = new TextBlock
			{
				Text = ((!joinPairItem_0.IsTouchContact) ? $"V = {joinPairItem_0.IntersectVolumeM3:F4} m³" : "Tiếp xúc (V = 0)"),
				Foreground = new SolidColorBrush(color2),
				FontSize = 10.5,
				FontFamily = new FontFamily("Consolas"),
				FontWeight = FontWeights.Bold
			};
			Canvas.SetLeft(element6, num13 - 10.0);
			Canvas.SetTop(element6, num14 + num12 + 4.0);
			((System.Windows.Controls.Panel)canvas3D).Children.Add(element6);
		}
	}

	private void bnchgH8B3p(object sender, RoutedEventArgs e)
	{
		if (VsGhzhQZpt.Any() && gdTwnUKeJn >= 0 && gdTwnUKeJn < VsGhzhQZpt.Count)
		{
			CLdwsMqJex.TargetPair = VsGhzhQZpt[gdTwnUKeJn];
			CLdwsMqJex.CurrentAction = AsyncActionType.Zoom3D;
			urXwHLoBZe.Raise();
		}
	}

	private void x1ChaNWeKW(object sender, RoutedEventArgs e)
	{
		if (VsGhzhQZpt.Any() && gdTwnUKeJn >= 0 && gdTwnUKeJn < VsGhzhQZpt.Count)
		{
			CLdwsMqJex.TargetPair = VsGhzhQZpt[gdTwnUKeJn];
			CLdwsMqJex.CurrentAction = AsyncActionType.Isolate;
			urXwHLoBZe.Raise();
		}
	}

	private void so0hKKt0a3(object sender, RoutedEventArgs e)
	{
		if (VsGhzhQZpt.Any() && gdTwnUKeJn >= 0 && gdTwnUKeJn < VsGhzhQZpt.Count)
		{
			CLdwsMqJex.TargetPair = VsGhzhQZpt[gdTwnUKeJn];
			CLdwsMqJex.CurrentAction = AsyncActionType.SingleSwitch;
			urXwHLoBZe.Raise();
		}
	}

	private void KeBhEf1BKQ(object sender, RoutedEventArgs e)
	{
		if (VsGhzhQZpt.Any() && gdTwnUKeJn >= 0 && gdTwnUKeJn < VsGhzhQZpt.Count)
		{
			CLdwsMqJex.TargetPair = VsGhzhQZpt[gdTwnUKeJn];
			CLdwsMqJex.CurrentAction = AsyncActionType.SingleJoin;
			urXwHLoBZe.Raise();
		}
	}

	private void Mkbh40G179(object sender, RoutedEventArgs e)
	{
		if (VsGhzhQZpt.Any() && gdTwnUKeJn >= 0 && gdTwnUKeJn < VsGhzhQZpt.Count)
		{
			CLdwsMqJex.TargetPair = VsGhzhQZpt[gdTwnUKeJn];
			CLdwsMqJex.CurrentAction = AsyncActionType.SingleUnjoin;
			urXwHLoBZe.Raise();
		}
	}

	public void ibAho43tKk(string string_1)
	{
		txtStatus.Text = string_1;
	}


	[CompilerGenerated]
	private void jSAhkJHAMp(object? sender, EventArgs e)
	{
		urXwHLoBZe?.Dispose();
	}

	internal static bool zG0IbOhuNEDEvIfV0rZo()
	{
		return TKlMmmhuj8jYXOG2SucE == null;
	}
}
