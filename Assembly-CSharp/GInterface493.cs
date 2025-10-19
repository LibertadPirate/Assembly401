using System;
using EFT;

// Token: 0x02001F92 RID: 8082
public interface GInterface493 : GInterface492, IDisposable
{
	// Token: 0x170029A0 RID: 10656
	// (get) Token: 0x0600F8FB RID: 63739
	float ValueToHeal { get; }

	// Token: 0x0600F8FC RID: 63740
	GInterface493 Clone(Profile profile, HealthControllerClass healthController, Profile.TraderInfo traderInfo);
}
