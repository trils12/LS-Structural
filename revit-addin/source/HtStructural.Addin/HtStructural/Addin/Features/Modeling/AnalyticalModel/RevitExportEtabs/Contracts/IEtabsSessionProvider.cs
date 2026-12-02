using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.RevitExportEtabs.Contracts;

public interface IEtabsSessionProvider
{
	Task<IReadOnlyList<EtabsProcessInfo>> IDvhhoO8TUY(CancellationToken cancellationToken_0 = default(CancellationToken));

	Task<IReadOnlyList<EtabsInstallationInfo>> rJyhhkEg6lM(CancellationToken cancellationToken_0 = default(CancellationToken));

	Task<IEtabsSession> P72hhAMoRMG(int int_0, CancellationToken cancellationToken_0 = default(CancellationToken));

	Task<IEtabsSession> gQvhhFRa1Gb(EtabsInstallationInfo etabsInstallationInfo_0, CancellationToken cancellationToken_0 = default(CancellationToken));
}
