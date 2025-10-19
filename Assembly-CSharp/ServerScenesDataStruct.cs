using System;
using EFT;

// Token: 0x02001204 RID: 4612
public struct ServerScenesDataStruct
{
	// Token: 0x060090C1 RID: 37057 RVA: 0x001D8EA8 File Offset: 0x001D70A8
	public ServerScenesDataStruct(ResourceKey key, bool disableServerScenes)
	{
		this.key = key;
		this.DisableServerScenes = disableServerScenes;
	}

	// Token: 0x0400794D RID: 31053
	public ResourceKey key;

	// Token: 0x0400794E RID: 31054
	public bool DisableServerScenes;
}
