using System;
using System.Threading.Tasks;

// Token: 0x02000661 RID: 1633
public interface GInterface29 : IDisposable
{
	// Token: 0x17000918 RID: 2328
	// (get) Token: 0x060036E2 RID: 14050
	ESeason Season { get; }

	// Token: 0x17000919 RID: 2329
	// (get) Token: 0x060036E3 RID: 14051
	ESeasonStatus Status { get; }

	// Token: 0x140000B1 RID: 177
	// (add) Token: 0x060036E4 RID: 14052
	// (remove) Token: 0x060036E5 RID: 14053
	event Action<ESeasonStatus> StatusChangedEvent;

	// Token: 0x1700091A RID: 2330
	// (get) Token: 0x060036E6 RID: 14054
	float SnowLevelOnTerrain { get; }

	// Token: 0x140000B2 RID: 178
	// (add) Token: 0x060036E7 RID: 14055
	// (remove) Token: 0x060036E8 RID: 14056
	event Action<float> SnowLevelOnTerrainChangedEvent;

	// Token: 0x060036E9 RID: 14057
	Task HandleReconnect(ESeasonStatus seasonStatus, SeasonsSettingsClass seasonsSettings);

	// Token: 0x060036EA RID: 14058
	void Register(GInterface49 winterVisual);

	// Token: 0x060036EB RID: 14059
	void Unregister(GInterface49 winterVisual);
}
