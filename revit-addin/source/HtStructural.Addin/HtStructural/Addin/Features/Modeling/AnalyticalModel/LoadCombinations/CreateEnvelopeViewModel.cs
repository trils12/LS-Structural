using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using CSiAPIv1;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LoadCombinations;

public class CreateEnvelopeViewModel : INotifyPropertyChanged
{
	private Document L2xmApiBn5y;

	private object MSrmAtHXOXu;

	private DataSource Ou4mAzFj29r;

	private HTAnalysisViewModel EZAmFVttbKS;

	[CompilerGenerated]
	private ObservableCollection<EnvelopeSourceComboItem> e1CmFngeRro;

	[CompilerGenerated]
	private ObservableCollection<string> rJkmFsEegw1;

	private string DllmFHVrocy = "ENV_UCOMBO";

	private string qqImFUW62kb;

	private bool neGmFL8RRQE;

	private bool? ULfmFCMXbmn = false;

	[CompilerGenerated]
	private LoadCombinationRelayCommand K8XmFiWBRA9;

	[CompilerGenerated]
	private LoadCombinationRelayCommand qlBmFedYPtP;

	private static object ITg2Rv6Q0mUh1EnQNtVt;

	public ObservableCollection<EnvelopeSourceComboItem> ExistingCombos
	{
		[CompilerGenerated]
		get
		{
			return e1CmFngeRro;
		}
		[CompilerGenerated]
		set
		{
			e1CmFngeRro = value;
		}
	}

	public ObservableCollection<string> AvailableStates
	{
		[CompilerGenerated]
		get
		{
			return rJkmFsEegw1;
		}
		[CompilerGenerated]
		set
		{
			rJkmFsEegw1 = value;
		}
	}

	public string EnvelopeName
	{
		get
		{
			return DllmFHVrocy;
		}
		set
		{
			DllmFHVrocy = value;
			OnPropertyChanged("EnvelopeName");
		}
	}

	public string SelectedState
	{
		get
		{
			return qqImFUW62kb;
		}
		set
		{
			qqImFUW62kb = value;
			OnPropertyChanged("SelectedState");
		}
	}

	public bool? IsAllSelected
	{
		get
		{
			return ULfmFCMXbmn;
		}
		set
		{
			if (ULfmFCMXbmn == value)
			{
				return;
			}
			ULfmFCMXbmn = value;
			OnPropertyChanged("IsAllSelected");
			if (!ULfmFCMXbmn.HasValue || neGmFL8RRQE)
			{
				return;
			}
			neGmFL8RRQE = true;
			bool value2 = ULfmFCMXbmn.Value;
			foreach (EnvelopeSourceComboItem existingCombo in ExistingCombos)
			{
				existingCombo.IsSelected = value2;
			}
			neGmFL8RRQE = false;
		}
	}

	public LoadCombinationRelayCommand CreateCommand
	{
		[CompilerGenerated]
		get
		{
			return K8XmFiWBRA9;
		}
		[CompilerGenerated]
		set
		{
			K8XmFiWBRA9 = value;
		}
	}

	public LoadCombinationRelayCommand CancelCommand
	{
		[CompilerGenerated]
		get
		{
			return qlBmFedYPtP;
		}
		[CompilerGenerated]
		set
		{
			qlBmFedYPtP = value;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	public CreateEnvelopeViewModel(Document document_1, CreateEnvelopeWindow createEnvelopeWindow_0, DataSource dataSource_1 = DataSource.Revit, HTAnalysisViewModel hTAnalysisViewModel_1 = null)
	{
		L2xmApiBn5y = document_1;
		MSrmAtHXOXu = createEnvelopeWindow_0;
		Ou4mAzFj29r = dataSource_1;
		EZAmFVttbKS = hTAnalysisViewModel_1;
		if (EZAmFVttbKS != null && Ou4mAzFj29r == DataSource.Revit)
		{
			Ou4mAzFj29r = DataSource.Fem3D;
		}
		AvailableStates = new ObservableCollection<string> { "Ultimate (TTGH1 - Độ Bền)", "Serviceability (TTGH2 - Nứt, Võng)" };
		SelectedState = AvailableStates[0];
		ExistingCombos = new ObservableCollection<EnvelopeSourceComboItem>();
		JrbmAo46y8b();
		foreach (EnvelopeSourceComboItem existingCombo in ExistingCombos)
		{
			existingCombo.PropertyChanged += h7nmAErEc2d;
		}
		gERmA4dANF9();
		CreateCommand = new LoadCombinationRelayCommand(x3SmAktgbsx);
		CancelCommand = new LoadCombinationRelayCommand((object object_2) =>
		{
			((Window)MSrmAtHXOXu).Close();
		});
	}

	private void h7nmAErEc2d(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "IsSelected" && !neGmFL8RRQE)
		{
			gERmA4dANF9();
		}
	}

	private void gERmA4dANF9()
	{
		if (!ExistingCombos.Any())
		{
			ULfmFCMXbmn = false;
		}
		else if (ExistingCombos.All((EnvelopeSourceComboItem x) => x.IsSelected))
		{
			ULfmFCMXbmn = true;
		}
		else if (ExistingCombos.All((EnvelopeSourceComboItem x) => !x.IsSelected))
		{
			ULfmFCMXbmn = false;
		}
		else
		{
			ULfmFCMXbmn = null;
		}
		neGmFL8RRQE = true;
		OnPropertyChanged("IsAllSelected");
		neGmFL8RRQE = false;
	}

	private void JrbmAo46y8b()
	{
		ExistingCombos.Clear();
		object obj;
		if (Ou4mAzFj29r == DataSource.Fem3D || EZAmFVttbKS != null)
		{
			HTAnalysisViewModel eZAmFVttbKS = EZAmFVttbKS;
			if (eZAmFVttbKS != null)
			{
				ObservableCollection<HtRevitLoadCombination> displayLoadCombos = eZAmFVttbKS.DisplayLoadCombos;
				if (displayLoadCombos != null)
				{
					obj = displayLoadCombos.ToList();
					if (obj != null)
					{
						goto IL_004d;
					}
				}
				else
				{
					obj = null;
				}
			}
			else
			{
				obj = null;
			}
			HTAnalysisViewModel eZAmFVttbKS2 = EZAmFVttbKS;
			if (eZAmFVttbKS2 == null)
			{
				obj = null;
			}
			else
			{
				HtFemEngine engine = eZAmFVttbKS2.Engine;
				if (engine != null)
				{
					List<HtRevitLoadCombination> revitCombinations = engine.RevitCombinations;
					if (revitCombinations == null)
					{
						obj = null;
					}
					else
					{
						obj = revitCombinations.ToList();
						if (obj != null)
						{
							goto IL_004d;
						}
					}
				}
				else
				{
					obj = null;
				}
			}
			obj = new List<HtRevitLoadCombination>();
			goto IL_004d;
		}
		if (Ou4mAzFj29r == DataSource.Etabs || Ou4mAzFj29r == DataSource.Safe)
		{
			try
			{
				if (GetActiveComObject((Ou4mAzFj29r != DataSource.Safe) ? "CSI.ETABS.API.ETABSObject" : "CSI.SAFE.API.ETABSObject") is cOAPI { SapModel: not null } cOAPI2)
				{
					int NumberNames = 0;
					string[] MyName = null;
					cOAPI2.SapModel.RespCombo.GetNameList(ref NumberNames, ref MyName);
					if (MyName != null)
					{
						string[] array = MyName;
						foreach (string text in array)
						{
							string text2 = text.ToUpper();
							if (!text2.StartsWith("ENV") && !text2.StartsWith("ENV_"))
							{
								string stateDisplay = ((!text2.StartsWith("UCOMBO") && !text2.Contains("BE B") && !text2.Contains("TTGH1")) ? "Serviceability" : "Ultimate");
								ExistingCombos.Add(new EnvelopeSourceComboItem
								{
									Name = text,
									StateDisplay = stateDisplay,
									IsSelected = false
								});
							}
						}
					}
				}
				return;
			}
			catch
			{
				return;
			}
		}
		foreach (LoadCombination item in (from LoadCombination x in new FilteredElementCollector(L2xmApiBn5y).OfClass(typeof(LoadCombination))
			orderby x.Name
			select x).ToList())
		{
			if (item.Type != LoadCombinationType.Envelope)
			{
				string stateDisplay2 = ((item.State != LoadCombinationState.Ultimate) ? "Serviceability" : "Ultimate");
				ExistingCombos.Add(new EnvelopeSourceComboItem
				{
					Id = item.Id,
					Name = item.Name,
					StateDisplay = stateDisplay2,
					State = item.State,
					IsSelected = false
				});
			}
		}
		return;
		IL_004d:
		foreach (HtRevitLoadCombination item2 in (List<HtRevitLoadCombination>)obj)
		{
			if (item2.Type != null && item2.Type.Equals("Envelope", StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			string name = item2.Name;
			object obj3;
			if (name != null)
			{
				obj3 = name.ToUpperInvariant();
				if (obj3 != null)
				{
					goto IL_009e;
				}
			}
			else
			{
				obj3 = null;
			}
			obj3 = "";
			goto IL_009e;
			IL_009e:
			string text3 = (string)obj3;
			if (!text3.StartsWith("ENV") && !text3.StartsWith("ENV_") && !text3.StartsWith("BAO_"))
			{
				string text4 = ((item2.State == null || (item2.State.IndexOf("SLS", StringComparison.OrdinalIgnoreCase) < 0 && item2.State.IndexOf("Serviceability", StringComparison.OrdinalIgnoreCase) < 0)) ? "Ultimate" : "Serviceability");
				ExistingCombos.Add(new EnvelopeSourceComboItem
				{
					Name = item2.Name,
					StateDisplay = text4,
					State = ((text4 == "Ultimate") ? LoadCombinationState.Ultimate : LoadCombinationState.Serviceability),
					IsSelected = false
				});
			}
		}
	}

	private void x3SmAktgbsx(object object_2)
	{
		List<EnvelopeSourceComboItem> list = ExistingCombos.Where((EnvelopeSourceComboItem x) => x.IsSelected).ToList();
		if (list.Count != 0)
		{
			if (!string.IsNullOrWhiteSpace(EnvelopeName))
			{
				LoadCombinationState loadCombinationState = (SelectedState.StartsWith("Ultimate") ? LoadCombinationState.Ultimate : LoadCombinationState.Serviceability);
				try
				{
					if (Ou4mAzFj29r == DataSource.Fem3D || EZAmFVttbKS != null)
					{
						if (EZAmFVttbKS == null)
						{
							MessageBox.Show("Không tìm thấy bộ giải FEM 3D để ghi tổ hợp.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Exclamation);
							return;
						}
						int id = ((EZAmFVttbKS.Engine.RevitCombinations.Count <= 0) ? 1 : (EZAmFVttbKS.Engine.RevitCombinations.Max((HtRevitLoadCombination x) => x.Id) + 1));
						HtRevitLoadCombination htRevitLoadCombination = new HtRevitLoadCombination
						{
							Id = id,
							Name = EnvelopeName,
							Type = "Envelope",
							State = ((loadCombinationState != LoadCombinationState.Ultimate) ? "SLS" : "ULS")
						};
						foreach (EnvelopeSourceComboItem item in list)
						{
							htRevitLoadCombination.Components[item.Name] = 1.0;
						}
						EZAmFVttbKS.Engine.RevitCombinations.RemoveAll((HtRevitLoadCombination htRevitLoadCombination_0) => htRevitLoadCombination_0.Name.Equals(EnvelopeName, StringComparison.OrdinalIgnoreCase));
						EZAmFVttbKS.Engine.RevitCombinations.Add(htRevitLoadCombination);
						if (EZAmFVttbKS.Engine.FemModel != null)
						{
							EZAmFVttbKS.Engine.FemModel.Combinations[EnvelopeName] = htRevitLoadCombination;
						}
						HtRevitLoadCombination htRevitLoadCombination2 = EZAmFVttbKS.DisplayLoadCombos.FirstOrDefault((HtRevitLoadCombination htRevitLoadCombination_0) => htRevitLoadCombination_0.Name.Equals(EnvelopeName, StringComparison.OrdinalIgnoreCase));
						if (htRevitLoadCombination2 != null)
						{
							EZAmFVttbKS.DisplayLoadCombos.Remove(htRevitLoadCombination2);
						}
						EZAmFVttbKS.DisplayLoadCombos.Add(htRevitLoadCombination);
						EZAmFVttbKS.CaseType = "combo";
						EZAmFVttbKS.mlVhwXq74Hw();
						EZAmFVttbKS.ActiveCase = EnvelopeName;
						EZAmFVttbKS.nOsNYrFtduZ();
						EZAmFVttbKS.StatusMessage = $"Đã tạo Tổ Hợp Bao '{EnvelopeName}' gồm {list.Count} tổ hợp thành phần trong FEM 3D.";
						EZAmFVttbKS.zfYNFI1M0Ok();
					}
					else if (Ou4mAzFj29r == DataSource.Etabs || Ou4mAzFj29r == DataSource.Safe)
					{
						if (GetActiveComObject((Ou4mAzFj29r != DataSource.Safe) ? "CSI.ETABS.API.ETABSObject" : "CSI.SAFE.API.ETABSObject") is cOAPI { SapModel: not null } cOAPI2)
						{
							cOAPI2.SapModel.RespCombo.Delete(EnvelopeName);
							cOAPI2.SapModel.RespCombo.Add(EnvelopeName, 1);
							foreach (EnvelopeSourceComboItem item2 in list)
							{
								eCNameType CNameType = eCNameType.LoadCombo;
								cOAPI2.SapModel.RespCombo.SetCaseList(EnvelopeName, ref CNameType, item2.Name, 1.0);
							}
						}
					}
					else
					{
						using Transaction transaction = new Transaction(L2xmApiBn5y, "Tạo Tổ Hợp Bao");
						transaction.Start();
						LoadCombination loadCombination = LoadCombination.Create(L2xmApiBn5y, EnvelopeName, LoadCombinationType.Envelope, loadCombinationState);
						List<LoadComponent> components = list.Select((EnvelopeSourceComboItem item) => new LoadComponent(item.Id, 1.0)).ToList();
						loadCombination.SetComponents(components);
						transaction.Commit();
					}
					MessageBox.Show($"Đã tạo thành công Tổ Hợp Bao '{EnvelopeName}' chứa {list.Count} thành phần.", "Thành công", MessageBoxButton.OK, MessageBoxImage.Asterisk);
					((Window)MSrmAtHXOXu).Close();
					return;
				}
				catch (Exception ex)
				{
					MessageBox.Show("Lỗi khi tạo Tổ Hợp Bao: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
					return;
				}
			}
			MessageBox.Show("Vui lòng nhập Tên cho Tổ Hợp Bao.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
		else
		{
			MessageBox.Show("Bạn chưa chọn tổ hợp nào để cấu thành Tổ Hợp Bao.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
	}

	private static object GetActiveComObject(string progId)
	{
		if (WgZmAABgTBX(progId, out var guid_) >= 0)
		{
			if (GetActiveObject(ref guid_, IntPtr.Zero, out var ppunk) >= 0)
			{
				return ppunk;
			}
			return null;
		}
		return null;
	}

	[DllImport("ole32.dll", EntryPoint = "CLSIDFromProgIDEx")]
	private static extern int WgZmAABgTBX([MarshalAs(UnmanagedType.LPWStr)] string string_2, out Guid guid_0);

	[DllImport("oleaut32.dll")]
	private static extern int GetActiveObject(ref Guid rclsid, nint pvReserved, [MarshalAs(UnmanagedType.IUnknown)] out object ppunk);

	[CompilerGenerated]
	private void nPBmAFWoVto(object object_2)
	{
		((Window)MSrmAtHXOXu).Close();
	}

	[CompilerGenerated]
	private bool fdHmAY5ogJu(HtRevitLoadCombination htRevitLoadCombination_0)
	{
		return htRevitLoadCombination_0.Name.Equals(EnvelopeName, StringComparison.OrdinalIgnoreCase);
	}

	[CompilerGenerated]
	private bool MhCmAdanEcs(HtRevitLoadCombination htRevitLoadCombination_0)
	{
		return htRevitLoadCombination_0.Name.Equals(EnvelopeName, StringComparison.OrdinalIgnoreCase);
	}

	internal static bool H83Ct36Q2gIJVyRK6rVn()
	{
		return ITg2Rv6Q0mUh1EnQNtVt == null;
	}
}
