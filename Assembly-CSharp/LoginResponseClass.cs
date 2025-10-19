using System;
using System.Collections.Generic;
using JsonType;

// Token: 0x02000D3A RID: 3386
public class LoginResponseClass
{
	// Token: 0x04005BF6 RID: 23542
	public bool queued;

	// Token: 0x04005BF7 RID: 23543
	public double banTime;

	// Token: 0x04005BF8 RID: 23544
	public string hash;

	// Token: 0x04005BF9 RID: 23545
	public string lang;

	// Token: 0x04005BFA RID: 23546
	public string aid;

	// Token: 0x04005BFB RID: 23547
	public string token;

	// Token: 0x04005BFC RID: 23548
	public string taxonomy;

	// Token: 0x04005BFD RID: 23549
	public string activeProfileId;

	// Token: 0x04005BFE RID: 23550
	public string nickname;

	// Token: 0x04005BFF RID: 23551
	public double utc_time;

	// Token: 0x04005C00 RID: 23552
	public GClass1392 backend;

	// Token: 0x04005C01 RID: 23553
	public long totalInGame;

	// Token: 0x04005C02 RID: 23554
	public bool reportAvailable;

	// Token: 0x04005C03 RID: 23555
	public Dictionary<EGame, bool> purchasedGames;

	// Token: 0x04005C04 RID: 23556
	public bool isGameSynced;
}
