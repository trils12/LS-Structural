using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using CSiAPIv1;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LoadCombinations;

public class DeleteCombosViewModel : INotifyPropertyChanged
{
	private Document Lx7mFQuopRv;

	private object gYemF6HHB49;

	private DataSource xHnmFrtMWh9;

	[CompilerGenerated]
	private ObservableCollection<ExistingComboItem> F8dmFX6KXTb;

	private bool F0ZmF0dEXgi;

	private bool? J50mF201tGc = false;

	[CompilerGenerated]
	private LoadCombinationRelayCommand dmBmFfQaLvO;

	[CompilerGenerated]
	private LoadCombinationRelayCommand d3ZmFIOv7G3;

	internal static object pnWMhx6QON92p2SWxjuO;

	public ObservableCollection<ExistingComboItem> ExistingCombos
	{
		[CompilerGenerated]
		get
		{
			return F8dmFX6KXTb;
		}
		[CompilerGenerated]
		set
		{
			F8dmFX6KXTb = value;
		}
	}

	public bool? IsAllSelected
	{
		get
		{
			return J50mF201tGc;
		}
		set
		{
			if (J50mF201tGc == value)
			{
				return;
			}
			J50mF201tGc = value;
			OnPropertyChanged("IsAllSelected");
			if (!J50mF201tGc.HasValue || F0ZmF0dEXgi)
			{
				return;
			}
			F0ZmF0dEXgi = true;
			bool value2 = J50mF201tGc.Value;
			foreach (ExistingComboItem existingCombo in ExistingCombos)
			{
				existingCombo.IsSelected = value2;
			}
			F0ZmF0dEXgi = false;
		}
	}

	public LoadCombinationRelayCommand DeleteCommand
	{
		[CompilerGenerated]
		get
		{
			return dmBmFfQaLvO;
		}
		[CompilerGenerated]
		set
		{
			dmBmFfQaLvO = value;
		}
	}

	public LoadCombinationRelayCommand CancelCommand
	{
		[CompilerGenerated]
		get
		{
			return d3ZmFIOv7G3;
		}
		[CompilerGenerated]
		set
		{
			d3ZmFIOv7G3 = value;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	public DeleteCombosViewModel(Document document_1, DeleteCombosWindow deleteCombosWindow_0, DataSource dataSource_1 = DataSource.Revit)
	{
		Lx7mFQuopRv = document_1;
		gYemF6HHB49 = deleteCombosWindow_0;
		xHnmFrtMWh9 = dataSource_1;
		ExistingCombos = new ObservableCollection<ExistingComboItem>();
		rCFmFvm7eRD();
		foreach (ExistingComboItem existingCombo in ExistingCombos)
		{
			existingCombo.PropertyChanged += uSjmFDmJ9oU;
		}
		CTPmFbCAEdI();
		DeleteCommand = new LoadCombinationRelayCommand(FYHmFBcgLXJ);
		CancelCommand = new LoadCombinationRelayCommand((object object_2) =>
		{
			((Window)gYemF6HHB49).Close();
		});
	}

	private void uSjmFDmJ9oU(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "IsSelected" && !F0ZmF0dEXgi)
		{
			CTPmFbCAEdI();
		}
	}

	private void CTPmFbCAEdI()
	{
		if (!ExistingCombos.Any())
		{
			J50mF201tGc = false;
		}
		else if (!ExistingCombos.All((ExistingComboItem x) => x.IsSelected))
		{
			if (!ExistingCombos.All((ExistingComboItem x) => !x.IsSelected))
			{
				J50mF201tGc = null;
			}
			else
			{
				J50mF201tGc = false;
			}
		}
		else
		{
			J50mF201tGc = true;
		}
		F0ZmF0dEXgi = true;
		OnPropertyChanged("IsAllSelected");
		F0ZmF0dEXgi = false;
	}

	private void rCFmFvm7eRD()
	{
		ExistingCombos.Clear();
		if (xHnmFrtMWh9 == DataSource.Etabs || xHnmFrtMWh9 == DataSource.Safe)
		{
			try
			{
				if (GetActiveComObject((xHnmFrtMWh9 != DataSource.Safe) ? "CSI.ETABS.API.ETABSObject" : "CSI.SAFE.API.ETABSObject") is cOAPI { SapModel: not null } cOAPI2)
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
							ExistingCombos.Add(new ExistingComboItem
							{
								Name = text,
								IsSelected = (text2.StartsWith("UCOMBO") || text2.StartsWith("SCOMBO") || text2.StartsWith("ENV") || text2.StartsWith("TTTX"))
							});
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
		if (xHnmFrtMWh9 != DataSource.Robot)
		{
			{
				foreach (LoadCombination item in (from LoadCombination x in new FilteredElementCollector(Lx7mFQuopRv).OfClass(typeof(LoadCombination))
					orderby x.Name
					select x).ToList())
				{
					ExistingCombos.Add(new ExistingComboItem
					{
						Id = item.Id,
						Name = item.Name,
						IsSelected = false
					});
				}
				return;
			}
		}
		try
		{
			Type typeFromProgID = Type.GetTypeFromProgID("Robot.Application");
			if (!(typeFromProgID != null))
			{
				return;
			}
			object object_ = Activator.CreateInstance(typeFromProgID);
			object object_2 = nEvmFGOB3ls(object_, "Project");
			object object_3 = nEvmFGOB3ls(object_2, "Structure");
			object object_4 = nEvmFGOB3ls(object_3, "Cases");
			object object_5 = nEvmFGOB3ls(object_4, "GetAll");
			int num = Convert.ToInt32(nEvmFGOB3ls(object_5, "Count"));
			for (int num2 = 1; num2 <= num; num2++)
			{
				object obj2 = nEvmFGOB3ls(object_5, "Get", num2);
				if (obj2 != null)
				{
					string text3 = (string)nEvmFGOB3ls(obj2, "Name");
					string text4 = text3.ToUpper();
					ExistingCombos.Add(new ExistingComboItem
					{
						Name = text3,
						RobotId = Convert.ToInt32(nEvmFGOB3ls(obj2, "Number")),
						IsSelected = (text4.StartsWith("UCOMBO") || text4.StartsWith("SCOMBO") || text4.StartsWith("ENV") || text4.StartsWith("TTTX"))
					});
				}
			}
		}
		catch
		{
		}
	}

	private void FYHmFBcgLXJ(object object_2)
	{
		List<ExistingComboItem> list = ExistingCombos.Where((ExistingComboItem x) => x.IsSelected).ToList();
		if (list.Count == 0)
		{
			MessageBox.Show("Bạn chưa chọn tổ hợp nào để xóa.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		else
		{
			if (MessageBox.Show($"Bạn có chắc chắn muốn xóa {list.Count} tổ hợp đã chọn không?", "Xác nhận xóa", MessageBoxButton.YesNo, MessageBoxImage.Exclamation) != MessageBoxResult.Yes)
			{
				return;
			}
			try
			{
				int num = 0;
				if (xHnmFrtMWh9 == DataSource.Etabs || xHnmFrtMWh9 == DataSource.Safe)
				{
					if (GetActiveComObject((xHnmFrtMWh9 != DataSource.Safe) ? "CSI.ETABS.API.ETABSObject" : "CSI.SAFE.API.ETABSObject") is cOAPI { SapModel: not null } cOAPI2)
					{
						foreach (ExistingComboItem item in list)
						{
							try
							{
								cOAPI2.SapModel.RespCombo.Delete(item.Name);
								num++;
							}
							catch
							{
							}
						}
					}
				}
				else if (xHnmFrtMWh9 != DataSource.Robot)
				{
					using Transaction transaction = new Transaction(Lx7mFQuopRv, "Xóa Load Combinations");
					transaction.Start();
					foreach (ExistingComboItem item2 in list)
					{
						try
						{
							Lx7mFQuopRv.Delete(item2.Id);
							num++;
						}
						catch
						{
						}
					}
					transaction.Commit();
				}
				else
				{
					Type typeFromProgID = Type.GetTypeFromProgID("Robot.Application");
					if (typeFromProgID != null)
					{
						object object_3 = Activator.CreateInstance(typeFromProgID);
						object object_4 = nEvmFGOB3ls(object_3, "Project");
						object object_5 = nEvmFGOB3ls(object_4, "Structure");
						object object_6 = nEvmFGOB3ls(object_5, "Cases");
						foreach (ExistingComboItem item3 in list)
						{
							try
							{
								nEvmFGOB3ls(object_6, "Delete", item3.RobotId);
								num++;
							}
							catch
							{
							}
						}
					}
				}
				MessageBox.Show($"Đã xóa {num} tổ hợp tải trọng.", "Thành công", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				((Window)gYemF6HHB49).Close();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi khi xóa: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
			}
		}
	}

	private object nEvmFGOB3ls(object object_2, string string_0, params object[] args)
	{
		if (object_2 == null)
		{
			return null;
		}
		object obj = object_2;
		string[] array = string_0.Split('.');
		int num = 0;
		while (true)
		{
			if (num >= array.Length)
			{
				return obj;
			}
			if (obj == null)
			{
				break;
			}
			bool flag;
			BindingFlags invokeAttr = (((flag = num == array.Length - 1) && args.Length != 0) ? BindingFlags.InvokeMethod : (BindingFlags.InvokeMethod | BindingFlags.GetProperty));
			obj = obj.GetType().InvokeMember(array[num], invokeAttr, null, obj, (flag && args.Length != 0) ? args : null);
			num++;
		}
		return null;
	}

	private static object GetActiveComObject(string progId)
	{
		if (rCJmFhbajKq(progId, out var guid_) < 0)
		{
			return null;
		}
		if (GetActiveObject(ref guid_, IntPtr.Zero, out var ppunk) < 0)
		{
			return null;
		}
		return ppunk;
	}

	[DllImport("ole32.dll", EntryPoint = "CLSIDFromProgIDEx")]
	private static extern int rCJmFhbajKq([MarshalAs(UnmanagedType.LPWStr)] string string_0, out Guid guid_0);

	[DllImport("oleaut32.dll")]
	private static extern int GetActiveObject(ref Guid rclsid, nint pvReserved, [MarshalAs(UnmanagedType.IUnknown)] out object ppunk);

	[CompilerGenerated]
	private void gklmFwr9PbL(object object_2)
	{
		((Window)gYemF6HHB49).Close();
	}

	internal static bool CB8nMq6QqU7n0NvP2NCl()
	{
		return pnWMhx6QON92p2SWxjuO == null;
	}
}
