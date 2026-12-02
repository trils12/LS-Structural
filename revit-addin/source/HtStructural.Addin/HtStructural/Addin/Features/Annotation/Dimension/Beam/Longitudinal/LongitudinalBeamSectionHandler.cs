using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Annotation.Dimension.Beam.Longitudinal;

public class LongitudinalBeamSectionHandler : IExternalEventHandler
{
	private readonly LongitudinalBeamSectionViewModel L6MUy68UXsT;

	private readonly BeamSectionViewCreator H2OUyrXZUnh;

	[CompilerGenerated]
	private RequestId mT9UyXdqy1U;

	internal static object MLAaDtwG7eIK89UB8aBE;

	public RequestId Request
	{
		[CompilerGenerated]
		get
		{
			return mT9UyXdqy1U;
		}
		[CompilerGenerated]
		set
		{
			mT9UyXdqy1U = value;
		}
	}

	public LongitudinalBeamSectionHandler(LongitudinalBeamSectionViewModel longitudinalBeamSectionViewModel_1, BeamSectionViewCreator beamSectionViewCreator_1)
	{
		L6MUy68UXsT = longitudinalBeamSectionViewModel_1;
		H2OUyrXZUnh = beamSectionViewCreator_1;
	}

	public void Execute(UIApplication uiapplication_0)
	{
		UIDocument uIDocument = uiapplication_0?.ActiveUIDocument;
		if (uIDocument == null)
		{
			Request = RequestId.None;
			return;
		}
		try
		{
			switch (Request)
			{
			case RequestId.ScanAllBeams:
				L6MUy68UXsT.OBTUS077ZOZ(uIDocument, bool_15: false);
				break;
			case RequestId.SelectBeams:
				L6MUy68UXsT.osKUSfA3iFs(uIDocument);
				break;
			case RequestId.Execute:
				L6MUy68UXsT.pawUS2652Uc(uIDocument);
				break;
			case RequestId.ScanActiveView:
				L6MUy68UXsT.OBTUS077ZOZ(uIDocument, bool_15: true);
				break;
			case RequestId.PickBeams:
				L6MUy68UXsT.cqZUSXDWx9c(uIDocument);
				break;
			}
		}
		catch (Exception ex)
		{
			TaskDialog.Show("Lỗi", ex.Message);
		}
		finally
		{
			Request = RequestId.None;
		}
	}

	public string GetName()
	{
		return "LongitudinalBeamSectionHandler";
	}

	internal static bool TapOFWwGO69Lf59eoFaK()
	{
		return MLAaDtwG7eIK89UB8aBE == null;
	}
}
