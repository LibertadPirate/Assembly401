using System;
using EFT;

// Token: 0x02000601 RID: 1537
public interface GInterface28
{
	// Token: 0x1400009F RID: 159
	// (add) Token: 0x060033B8 RID: 13240
	// (remove) Token: 0x060033B9 RID: 13241
	event Action<bool> OnSprintStateChangedEvent;

	// Token: 0x140000A0 RID: 160
	// (add) Token: 0x060033BA RID: 13242
	// (remove) Token: 0x060033BB RID: 13243
	event Action WeightRelatedValuesUpdated;

	// Token: 0x17000854 RID: 2132
	// (get) Token: 0x060033BC RID: 13244
	bool Exhausted { get; }

	// Token: 0x17000855 RID: 2133
	// (get) Token: 0x060033BD RID: 13245
	bool CanSprint { get; }

	// Token: 0x17000856 RID: 2134
	// (get) Token: 0x060033BE RID: 13246
	bool Sprinting { get; }

	// Token: 0x17000857 RID: 2135
	// (get) Token: 0x060033BF RID: 13247
	bool HoldingBreath { get; }

	// Token: 0x17000858 RID: 2136
	// (get) Token: 0x060033C0 RID: 13248
	float CarryingWeightModifier { get; }

	// Token: 0x17000859 RID: 2137
	// (get) Token: 0x060033C1 RID: 13249
	float SprintAcceleration { get; }

	// Token: 0x1700085A RID: 2138
	// (get) Token: 0x060033C2 RID: 13250
	float SprintSpeed { get; }

	// Token: 0x1700085B RID: 2139
	// (get) Token: 0x060033C3 RID: 13251
	float SprintSensitivity { get; }

	// Token: 0x1700085C RID: 2140
	// (get) Token: 0x060033C4 RID: 13252
	bool CanJump { get; }

	// Token: 0x1700085D RID: 2141
	// (get) Token: 0x060033C5 RID: 13253
	bool CanMeleeHit { get; }

	// Token: 0x1700085E RID: 2142
	// (get) Token: 0x060033C6 RID: 13254
	BackendConfigSettingsClass.GClass1736 StaminaParameters { get; }

	// Token: 0x1700085F RID: 2143
	// (set) Token: 0x060033C7 RID: 13255
	bool BerserkRestorationFactor { set; }

	// Token: 0x060033C8 RID: 13256
	void Init(Player player);

	// Token: 0x060033C9 RID: 13257
	void StandUp();

	// Token: 0x060033CA RID: 13258
	void UpdatePose(int i);

	// Token: 0x060033CB RID: 13259
	void UpdateWeightLimits();

	// Token: 0x060033CC RID: 13260
	void OnWeightUpdated();

	// Token: 0x060033CD RID: 13261
	void Sprint(bool target);

	// Token: 0x060033CE RID: 13262
	void Aim(float mass = 0f);

	// Token: 0x060033CF RID: 13263
	void HoldBreath(bool enable);

	// Token: 0x060033D0 RID: 13264
	void Update(float dt);

	// Token: 0x060033D1 RID: 13265
	void LateUpdate();

	// Token: 0x060033D2 RID: 13266
	void OnBreach();

	// Token: 0x060033D3 RID: 13267
	void InvokeInsufficient();

	// Token: 0x060033D4 RID: 13268
	void OnThrow(bool lowThrow);

	// Token: 0x060033D5 RID: 13269
	void ConsumeAsMelee(float expense);

	// Token: 0x060033D6 RID: 13270
	void OnJump(bool enabled);

	// Token: 0x060033D7 RID: 13271
	void BulletHit(float staminaBurnRate);
}
