using System;
using System.Collections.Generic;
using EFT;

// Token: 0x020001F8 RID: 504
public interface GInterface4
{
	// Token: 0x1400000D RID: 13
	// (add) Token: 0x06000BC9 RID: 3017
	// (remove) Token: 0x06000BCA RID: 3018
	event Action<string, GClass408> OnPlayerDataAdded;

	// Token: 0x1400000E RID: 14
	// (add) Token: 0x06000BCB RID: 3019
	// (remove) Token: 0x06000BCC RID: 3020
	event Action<string, GClass408> OnPlayerDataRemoved;

	// Token: 0x17000310 RID: 784
	// (get) Token: 0x06000BCD RID: 3021
	Player MyPlayer { get; }

	// Token: 0x17000311 RID: 785
	// (get) Token: 0x06000BCE RID: 3022
	bool IsDeveloperMode { get; }

	// Token: 0x17000312 RID: 786
	// (get) Token: 0x06000BCF RID: 3023
	GameWorld GameWorld { get; }

	// Token: 0x06000BD0 RID: 3024
	void Initialize(int playerId = 0);

	// Token: 0x06000BD1 RID: 3025
	List<GStruct21> GetGroupData();

	// Token: 0x06000BD2 RID: 3026
	GClass406 GetProfilesData();

	// Token: 0x06000BD3 RID: 3027
	void SetNetworkDataUpdateKd(float networkDataUpdateKd);
}
