using System.Data;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public delegate void LayerRowsWriteCallback(IDbConnection conn, IDbTransaction tx, string groupGuid, string layer);
