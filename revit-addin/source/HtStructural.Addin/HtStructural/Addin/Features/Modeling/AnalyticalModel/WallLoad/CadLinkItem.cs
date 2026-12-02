using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.WallLoad;

public sealed class CadLinkItem
{
	[CompilerGenerated]
	private readonly ElementId q0LnTXSva4d;

	[CompilerGenerated]
	private readonly ImportInstance pRYnT082pJL;

	[CompilerGenerated]
	private readonly string ulanT2OVljj;

	[CompilerGenerated]
	private readonly string? lE7nTfi3XxR;

	[CompilerGenerated]
	private List<CadLayerItem> KRynTITLMKW = new List<CadLayerItem>();

	[CompilerGenerated]
	private CadLayerItem? BssnTywGtcm;

	[CompilerGenerated]
	private List<CadLayerItem> hZfnTSqVBcV = new List<CadLayerItem>();

	[CompilerGenerated]
	private CadLayerItem? fttnTW7lasO;

	[CompilerGenerated]
	private CadLayerItem? dWunT8cAeW3;

	[CompilerGenerated]
	private CadLayerItem? w6UnT51fc9W;

	internal static object mNoKbhhKgRSCqMojWbEc;

	public ElementId InstanceId
	{
		[CompilerGenerated]
		get
		{
			return q0LnTXSva4d;
		}
	}

	public ImportInstance Instance
	{
		[CompilerGenerated]
		get
		{
			return pRYnT082pJL;
		}
	}

	public string DisplayName
	{
		[CompilerGenerated]
		get
		{
			return ulanT2OVljj;
		}
	}

	public string? FilePath
	{
		[CompilerGenerated]
		get
		{
			return lE7nTfi3XxR;
		}
	}

	public List<CadLayerItem> Layers
	{
		[CompilerGenerated]
		get
		{
			return KRynTITLMKW;
		}
		[CompilerGenerated]
		private set
		{
			KRynTITLMKW = value;
		}
	}

	public CadLayerItem? SelectedLayer
	{
		[CompilerGenerated]
		get
		{
			return BssnTywGtcm;
		}
		[CompilerGenerated]
		set
		{
			BssnTywGtcm = value;
		}
	}

	public List<CadLayerItem> OptionalLayers
	{
		[CompilerGenerated]
		get
		{
			return hZfnTSqVBcV;
		}
		[CompilerGenerated]
		private set
		{
			hZfnTSqVBcV = value;
		}
	}

	public CadLayerItem? SelectedDoorLayer
	{
		[CompilerGenerated]
		get
		{
			return fttnTW7lasO;
		}
		[CompilerGenerated]
		set
		{
			fttnTW7lasO = value;
		}
	}

	public CadLayerItem? SelectedWindowLayer
	{
		[CompilerGenerated]
		get
		{
			return dWunT8cAeW3;
		}
		[CompilerGenerated]
		set
		{
			dWunT8cAeW3 = value;
		}
	}

	public CadLayerItem? SelectedColumnLayer
	{
		[CompilerGenerated]
		get
		{
			return w6UnT51fc9W;
		}
		[CompilerGenerated]
		set
		{
			w6UnT51fc9W = value;
		}
	}

	public CadLinkItem(ImportInstance importInstance_1)
	{
		ImportInstance importInstance = (pRYnT082pJL = importInstance_1 ?? throw new ArgumentNullException("instance"));
		q0LnTXSva4d = importInstance.Id;
		string text = importInstance.Name ?? "CAD Link";
		string text2 = null;
		string text3 = null;
		try
		{
			Document document = importInstance.Document;
			if (document != null && document.GetElement(importInstance.GetTypeId()) is CADLinkType cADLinkType)
			{
				ExternalFileReference externalFileReference = cADLinkType.GetExternalFileReference();
				if (externalFileReference != null)
				{
					string text4 = ModelPathUtils.ConvertModelPathToUserVisiblePath(externalFileReference.GetAbsolutePath());
					if (!string.IsNullOrWhiteSpace(text4))
					{
						text3 = text4;
						text2 = Path.GetFileName(text4);
						text = Path.GetFileNameWithoutExtension(text4);
					}
				}
			}
		}
		catch
		{
		}
		string value = text2 ?? text;
		ulanT2OVljj = $"{value} (Id {importInstance.Id.bqynAg4Pog4()})";
		lE7nTfi3XxR = text3;
		try
		{
			Layers = CadLayerItem.SmAnTvHEsQd(importInstance);
			SelectedLayer = ((Layers.Count > 0) ? Layers[0] : null);
			OptionalLayers.Add(new CadLayerItem("<Không chọn>"));
			OptionalLayers.AddRange(Layers);
			SelectedDoorLayer = OptionalLayers[0];
			SelectedWindowLayer = OptionalLayers[0];
			SelectedColumnLayer = OptionalLayers[0];
		}
		catch
		{
		}
	}

	public override string ToString()
	{
		return DisplayName;
	}

	internal static bool nDPoIRhKaojXYRYsuXAu()
	{
		return mNoKbhhKgRSCqMojWbEc == null;
	}
}
