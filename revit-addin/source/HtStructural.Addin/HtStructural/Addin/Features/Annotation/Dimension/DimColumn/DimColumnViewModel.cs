using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Autodesk.Revit.DB;
using HtStructural.Addin.ViewModels;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Annotation.Dimension.DimColumn;

public class DimColumnViewModel : ObservableObject
{
	public enum DimColumnDirection
	{
		LeftBottom,
		RightBottom,
		LeftRight,
		TopLeft,
		TopRight,
		All
	}

	private readonly Document BWGHit9JjhQ;

	private List<DimensionType> P9SHizKygZX = new List<DimensionType>();

	private bool ILiHeVivNLF;

	private bool KMHHenFyQ14 = true;

	private bool KdKHeskK1dH;

	private bool Vo8HeHD6m5u = true;

	private object wveHeUfixaZ;

	private DimColumnDirection aSWHeLWpMtu = DimColumnDirection.RightBottom;

	private double Hq4HeCTAvLU = 600.0;

	private double sK1HeiUfGnD = 500.0;

	private bool NpAHeeEYAT5;

	private bool pdBHelhvgNk = true;

	private double qv0HeM5I0Mb = 0.5;

	private double cChHe9o1hLS = 1.5;

	private bool Nn8HexoOUOO = true;

	private bool tqtHemuC71E = true;

	internal static object arKTwwwx5AHGiaki4ppq;

	public bool DimLeft
	{
		get
		{
			return ILiHeVivNLF;
		}
		set
		{
			ILiHeVivNLF = value;
			OnPropertyChanged("DimLeft");
		}
	}

	public bool DimRight
	{
		get
		{
			return KMHHenFyQ14;
		}
		set
		{
			KMHHenFyQ14 = value;
			OnPropertyChanged("DimRight");
		}
	}

	public bool DimTop
	{
		get
		{
			return KdKHeskK1dH;
		}
		set
		{
			KdKHeskK1dH = value;
			OnPropertyChanged("DimTop");
		}
	}

	public bool DimBottom
	{
		get
		{
			return Vo8HeHD6m5u;
		}
		set
		{
			Vo8HeHD6m5u = value;
			OnPropertyChanged("DimBottom");
		}
	}

	public List<DimensionType> DimensionTypes
	{
		get
		{
			return P9SHizKygZX;
		}
		set
		{
			P9SHizKygZX = value;
			OnPropertyChanged("DimensionTypes");
		}
	}

	public DimensionType SelectedDimensionType
	{
		get
		{
			return (DimensionType)wveHeUfixaZ;
		}
		set
		{
			wveHeUfixaZ = value;
			OnPropertyChanged("SelectedDimensionType");
		}
	}

	public DimColumnDirection SelectedDirection
	{
		get
		{
			return aSWHeLWpMtu;
		}
		set
		{
			aSWHeLWpMtu = value;
			OnPropertyChanged("SelectedDirection");
		}
	}

	public List<DimColumnDirection> AvailableDirections => new List<DimColumnDirection>
	{
		DimColumnDirection.LeftBottom,
		DimColumnDirection.RightBottom,
		DimColumnDirection.LeftRight,
		DimColumnDirection.TopLeft,
		DimColumnDirection.TopRight,
		DimColumnDirection.All
	};

	public double DistanceToColumn
	{
		get
		{
			return Hq4HeCTAvLU;
		}
		set
		{
			Hq4HeCTAvLU = value;
			OnPropertyChanged("DistanceToColumn");
		}
	}

	public double DistanceBetweenRows
	{
		get
		{
			return sK1HeiUfGnD;
		}
		set
		{
			sK1HeiUfGnD = value;
			OnPropertyChanged("DistanceBetweenRows");
		}
	}

	public bool CreateTotalDimension
	{
		get
		{
			return NpAHeeEYAT5;
		}
		set
		{
			NpAHeeEYAT5 = value;
			OnPropertyChanged("CreateTotalDimension");
		}
	}

	public bool AutoMoveSmallDimText
	{
		get
		{
			return pdBHelhvgNk;
		}
		set
		{
			pdBHelhvgNk = value;
			OnPropertyChanged("AutoMoveSmallDimText");
		}
	}

	public double TextOffsetFactor
	{
		get
		{
			return qv0HeM5I0Mb;
		}
		set
		{
			qv0HeM5I0Mb = value;
			OnPropertyChanged("TextOffsetFactor");
		}
	}

	public double TextMoveThreshold
	{
		get
		{
			return cChHe9o1hLS;
		}
		set
		{
			cChHe9o1hLS = value;
			OnPropertyChanged("TextMoveThreshold");
		}
	}

	public bool DimColumns
	{
		get
		{
			return Nn8HexoOUOO;
		}
		set
		{
			Nn8HexoOUOO = value;
			OnPropertyChanged("DimColumns");
		}
	}

	public bool DimWalls
	{
		get
		{
			return tqtHemuC71E;
		}
		set
		{
			tqtHemuC71E = value;
			OnPropertyChanged("DimWalls");
		}
	}

	public DimColumnViewModel(Document document_1)
	{
		BWGHit9JjhQ = document_1;
	}

	public bool fyRHiFdDhbt()
	{
		P9SHizKygZX = (from DimensionType x in new FilteredElementCollector(BWGHit9JjhQ).OfClass(typeof(DimensionType))
			where x.StyleType == DimensionStyleType.Linear
			select x).ToList();
		string path = hvUHipM5bef();
		DimColumnSettingData LIWZCr5hchu = null;
		if (File.Exists(path))
		{
			try
			{
				string json = File.ReadAllText(path);
				LIWZCr5hchu = JsonSerializer.Deserialize<DimColumnSettingData>(json);
			}
			catch
			{
			}
		}
		if (LIWZCr5hchu == null)
		{
			ElementId iOxZC0vpZH3 = BWGHit9JjhQ.GetDefaultElementTypeId(ElementTypeGroup.LinearDimensionType);
			SelectedDimensionType = P9SHizKygZX.FirstOrDefault((DimensionType x) => x.Id == iOxZC0vpZH3) ?? P9SHizKygZX.FirstOrDefault();
			DistanceToColumn = 600.0;
			DistanceBetweenRows = 500.0;
			SelectedDirection = DimColumnDirection.RightBottom;
			DimLeft = false;
			DimRight = true;
			DimTop = false;
			DimBottom = true;
			CreateTotalDimension = false;
			AutoMoveSmallDimText = true;
			TextOffsetFactor = 0.5;
			TextMoveThreshold = 1.5;
			DimColumns = true;
			DimWalls = true;
		}
		else
		{
			SelectedDimensionType = P9SHizKygZX.FirstOrDefault((DimensionType x) => x.Name == LIWZCr5hchu.DimensionType) ?? P9SHizKygZX.FirstOrDefault();
			DistanceToColumn = LIWZCr5hchu.DistanceToColumn;
			DistanceBetweenRows = LIWZCr5hchu.DistanceBetweenRows;
			CreateTotalDimension = LIWZCr5hchu.CreateTotalDimension;
			AutoMoveSmallDimText = LIWZCr5hchu.AutoMoveSmallDimText;
			TextOffsetFactor = LIWZCr5hchu.TextOffsetFactor;
			TextMoveThreshold = LIWZCr5hchu.TextMoveThreshold;
			DimColumns = LIWZCr5hchu.DimColumns;
			DimWalls = LIWZCr5hchu.DimWalls;
			if (!LIWZCr5hchu.DimLeft.HasValue && !LIWZCr5hchu.DimRight.HasValue && !LIWZCr5hchu.DimTop.HasValue && !LIWZCr5hchu.DimBottom.HasValue)
			{
				if (!string.IsNullOrEmpty(LIWZCr5hchu.Direction))
				{
					switch (LIWZCr5hchu.Direction)
					{
					case "All":
						DimLeft = true;
						DimRight = true;
						DimTop = true;
						DimBottom = true;
						break;
					case "TopRight":
						DimTop = true;
						DimRight = true;
						DimBottom = false;
						DimLeft = false;
						break;
					case "TopLeft":
						DimTop = true;
						DimLeft = true;
						DimBottom = false;
						DimRight = false;
						break;
					case "LeftRight":
						DimLeft = true;
						DimRight = true;
						DimTop = false;
						DimBottom = false;
						break;
					case "LeftBottom":
						DimLeft = true;
						DimBottom = true;
						DimRight = false;
						DimTop = false;
						break;
					default:
						DimLeft = false;
						DimRight = true;
						DimTop = false;
						DimBottom = true;
						break;
					case "RightBottom":
						DimRight = true;
						DimBottom = true;
						DimLeft = false;
						DimTop = false;
						break;
					}
				}
				else
				{
					DimLeft = false;
					DimRight = true;
					DimTop = false;
					DimBottom = true;
				}
			}
			else
			{
				DimLeft = LIWZCr5hchu.DimLeft == true;
				DimRight = LIWZCr5hchu.DimRight == true;
				DimTop = LIWZCr5hchu.DimTop == true;
				DimBottom = LIWZCr5hchu.DimBottom == true;
			}
			if (!Enum.TryParse<DimColumnDirection>(LIWZCr5hchu.Direction, out var result))
			{
				SelectedDirection = DimColumnDirection.RightBottom;
			}
			else
			{
				SelectedDirection = result;
			}
		}
		return true;
	}

	public bool KgxHiYimrIE()
	{
		return new DimColumnWindow
		{
			DataContext = this
		}.ShowDialog() == true;
	}

	public void AwTHido1AcY()
	{
		string direction = "Custom";
		if (!ILiHeVivNLF || !Vo8HeHD6m5u || KMHHenFyQ14 || KdKHeskK1dH)
		{
			if (!KMHHenFyQ14 || !Vo8HeHD6m5u || ILiHeVivNLF || KdKHeskK1dH)
			{
				if (!ILiHeVivNLF || !KdKHeskK1dH || KMHHenFyQ14 || Vo8HeHD6m5u)
				{
					if (!KMHHenFyQ14 || !KdKHeskK1dH || ILiHeVivNLF || Vo8HeHD6m5u)
					{
						if (!ILiHeVivNLF || !KMHHenFyQ14 || !KdKHeskK1dH || !Vo8HeHD6m5u)
						{
							if (ILiHeVivNLF && KMHHenFyQ14 && !KdKHeskK1dH && !Vo8HeHD6m5u)
							{
								direction = "LeftRight";
							}
						}
						else
						{
							direction = "All";
						}
					}
					else
					{
						direction = "TopRight";
					}
				}
				else
				{
					direction = "TopLeft";
				}
			}
			else
			{
				direction = "RightBottom";
			}
		}
		else
		{
			direction = "LeftBottom";
		}
		DimColumnSettingData value = new DimColumnSettingData
		{
			DimensionType = ((Element)wveHeUfixaZ)?.Name,
			DistanceToColumn = Hq4HeCTAvLU,
			DistanceBetweenRows = sK1HeiUfGnD,
			Direction = direction,
			DimLeft = ILiHeVivNLF,
			DimRight = KMHHenFyQ14,
			DimTop = KdKHeskK1dH,
			DimBottom = Vo8HeHD6m5u,
			CreateTotalDimension = NpAHeeEYAT5,
			AutoMoveSmallDimText = pdBHelhvgNk,
			TextOffsetFactor = qv0HeM5I0Mb,
			TextMoveThreshold = cChHe9o1hLS,
			DimColumns = Nn8HexoOUOO,
			DimWalls = tqtHemuC71E
		};
		string path = hvUHipM5bef();
		try
		{
			string directoryName = Path.GetDirectoryName(path);
			if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			string contents = JsonSerializer.Serialize(value, new JsonSerializerOptions
			{
				WriteIndented = true
			});
			File.WriteAllText(path, contents);
		}
		catch
		{
		}
	}

	private string hvUHipM5bef()
	{
		return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT-Structural", "DimColumnSetting.json");
	}

	internal static bool A3QJRBwxuY8wXT7tQZhC()
	{
		return arKTwwwx5AHGiaki4ppq == null;
	}
}
