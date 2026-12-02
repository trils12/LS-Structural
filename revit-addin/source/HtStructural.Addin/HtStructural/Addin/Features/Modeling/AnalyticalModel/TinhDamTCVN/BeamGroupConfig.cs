using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public class BeamGroupConfig
{
	[CompilerGenerated]
	private BeamGroupingRule hM7jQMu1KKS;

	[CompilerGenerated]
	private double dAZjQ9vAahU = 2.5;

	[CompilerGenerated]
	private string N6ijQxHTt69 = "BX";

	[CompilerGenerated]
	private int uaDjQmrxLXx = 1;

	[CompilerGenerated]
	private string IQwjQjnAAS0 = "BY";

	[CompilerGenerated]
	private int M8kjQNg1ZPW = 1;

	[CompilerGenerated]
	private double U2ejQcDyFAG = 1.0;

	[CompilerGenerated]
	private double t5fjQT9fHd6 = 5.0;

	[CompilerGenerated]
	private double zadjQ3CudtR = 45.0;

	[CompilerGenerated]
	private double ikqjQZfrcMS = 1.0;

	[CompilerGenerated]
	private bool M7yjQPNa8Mv;

	[CompilerGenerated]
	private string itTjQR2EeSp = "{P}{N}";

	[CompilerGenerated]
	private bool n3njQJWvbUm;

	private static readonly string ConfigFolderPath;

	private static readonly string KnxjQDrZGXT;

	private static object JCdT3Z6SzWIBnsdZE3dZ;

	public BeamGroupingRule Rule
	{
		[CompilerGenerated]
		get
		{
			return hM7jQMu1KKS;
		}
		[CompilerGenerated]
		set
		{
			hM7jQMu1KKS = value;
		}
	}

	public double MaxSupportWidth
	{
		[CompilerGenerated]
		get
		{
			return dAZjQ9vAahU;
		}
		[CompilerGenerated]
		set
		{
			dAZjQ9vAahU = value;
		}
	}

	public string GroupNameX
	{
		[CompilerGenerated]
		get
		{
			return N6ijQxHTt69;
		}
		[CompilerGenerated]
		set
		{
			N6ijQxHTt69 = value;
		}
	}

	public int StartNumberX
	{
		[CompilerGenerated]
		get
		{
			return uaDjQmrxLXx;
		}
		[CompilerGenerated]
		set
		{
			uaDjQmrxLXx = value;
		}
	}

	public string GroupNameY
	{
		[CompilerGenerated]
		get
		{
			return IQwjQjnAAS0;
		}
		[CompilerGenerated]
		set
		{
			IQwjQjnAAS0 = value;
		}
	}

	public int StartNumberY
	{
		[CompilerGenerated]
		get
		{
			return M8kjQNg1ZPW;
		}
		[CompilerGenerated]
		set
		{
			M8kjQNg1ZPW = value;
		}
	}

	public double MaxGap
	{
		[CompilerGenerated]
		get
		{
			return U2ejQcDyFAG;
		}
		[CompilerGenerated]
		set
		{
			U2ejQcDyFAG = value;
		}
	}

	public double MaxAngleBreak
	{
		[CompilerGenerated]
		get
		{
			return t5fjQT9fHd6;
		}
		[CompilerGenerated]
		set
		{
			t5fjQT9fHd6 = value;
		}
	}

	public double XAxisDeviation
	{
		[CompilerGenerated]
		get
		{
			return zadjQ3CudtR;
		}
		[CompilerGenerated]
		set
		{
			zadjQ3CudtR = value;
		}
	}

	public double SnapErrorTolerance
	{
		[CompilerGenerated]
		get
		{
			return ikqjQZfrcMS;
		}
		[CompilerGenerated]
		set
		{
			ikqjQZfrcMS = value;
		}
	}

	public bool MultiStoryGrouping
	{
		[CompilerGenerated]
		get
		{
			return M7yjQPNa8Mv;
		}
		[CompilerGenerated]
		set
		{
			M7yjQPNa8Mv = value;
		}
	}

	public string NameFormat
	{
		[CompilerGenerated]
		get
		{
			return itTjQR2EeSp;
		}
		[CompilerGenerated]
		set
		{
			itTjQR2EeSp = value;
		}
	}

	public bool IncludeSequenceNumber
	{
		[CompilerGenerated]
		get
		{
			return n3njQJWvbUm;
		}
		[CompilerGenerated]
		set
		{
			n3njQJWvbUm = value;
		}
	}

	public static BeamGroupConfig qqMjQlPm8UK()
	{
		if (File.Exists(KnxjQDrZGXT))
		{
			try
			{
				XmlSerializer xmlSerializer = new XmlSerializer(typeof(BeamGroupConfig));
				using FileStream stream = new FileStream(KnxjQDrZGXT, FileMode.Open);
				BeamGroupConfig beamGroupConfig2 = (BeamGroupConfig)xmlSerializer.Deserialize(stream);
				if (beamGroupConfig2 != null)
				{
					return beamGroupConfig2;
				}
			}
			catch
			{
			}
		}
		return new BeamGroupConfig();
	}

	public void Save()
	{
		if (!Directory.Exists(ConfigFolderPath))
		{
			Directory.CreateDirectory(ConfigFolderPath);
		}
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(BeamGroupConfig));
		using FileStream stream = new FileStream(KnxjQDrZGXT, FileMode.Create);
		xmlSerializer.Serialize(stream, this);
	}

	static BeamGroupConfig()
	{
		ConfigFolderPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Config");
		KnxjQDrZGXT = Path.Combine(ConfigFolderPath, "beam_group_config.xml");
	}

	internal static bool tjNdQv6WVQH4jOWxsFdh()
	{
		return JCdT3Z6SzWIBnsdZE3dZ == null;
	}
}
