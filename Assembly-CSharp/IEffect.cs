using System;
using EFT.HealthSystem;

// Token: 0x02001836 RID: 6198
public interface IEffect
{
	// Token: 0x17001F16 RID: 7958
	// (get) Token: 0x0600C38D RID: 50061
	Type Type { get; }

	// Token: 0x17001F17 RID: 7959
	// (get) Token: 0x0600C38E RID: 50062
	EBodyPart BodyPart { get; }

	// Token: 0x17001F18 RID: 7960
	// (get) Token: 0x0600C38F RID: 50063
	EEffectState State { get; }

	// Token: 0x17001F19 RID: 7961
	// (get) Token: 0x0600C390 RID: 50064
	float CurStateTimeLeft { get; }

	// Token: 0x17001F1A RID: 7962
	// (get) Token: 0x0600C391 RID: 50065
	float WorkStateTime { get; }

	// Token: 0x17001F1B RID: 7963
	// (get) Token: 0x0600C392 RID: 50066
	float WholeTime { get; }

	// Token: 0x17001F1C RID: 7964
	// (get) Token: 0x0600C393 RID: 50067
	float CurrentStrength { get; }

	// Token: 0x17001F1D RID: 7965
	// (get) Token: 0x0600C394 RID: 50068
	float Strength { get; }

	// Token: 0x17001F1E RID: 7966
	// (get) Token: 0x0600C395 RID: 50069
	float TimeLeft { get; }

	// Token: 0x17001F1F RID: 7967
	// (get) Token: 0x0600C396 RID: 50070
	bool Critical { get; }

	// Token: 0x17001F20 RID: 7968
	// (get) Token: 0x0600C397 RID: 50071
	GClass3056[] DisplayableVariations { get; }

	// Token: 0x0600C398 RID: 50072
	void AddWholeTime(float deltaTime);

	// Token: 0x17001F21 RID: 7969
	// (get) Token: 0x0600C399 RID: 50073
	float OverallDuration { get; }

	// Token: 0x17001F22 RID: 7970
	// (get) Token: 0x0600C39A RID: 50074
	bool Existing { get; }

	// Token: 0x17001F23 RID: 7971
	// (get) Token: 0x0600C39B RID: 50075
	bool Active { get; }

	// Token: 0x17001F24 RID: 7972
	// (get) Token: 0x0600C39C RID: 50076
	bool Residual { get; }

	// Token: 0x0600C39D RID: 50077
	void Propagate();

	// Token: 0x17001F25 RID: 7973
	// (get) Token: 0x0600C39E RID: 50078
	bool WasPaused { get; }
}
