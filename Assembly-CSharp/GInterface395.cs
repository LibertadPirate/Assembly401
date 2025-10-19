using System;
using UnityEngine;

// Token: 0x020018D9 RID: 6361
public interface GInterface395
{
	// Token: 0x17001FE3 RID: 8163
	// (get) Token: 0x0600C66B RID: 50795
	float KnifeHitDelay { get; }

	// Token: 0x17001FE4 RID: 8164
	// (get) Token: 0x0600C66C RID: 50796
	float KnifeHitSlashRate { get; }

	// Token: 0x17001FE5 RID: 8165
	// (get) Token: 0x0600C66D RID: 50797
	float KnifeHitStabRate { get; }

	// Token: 0x17001FE6 RID: 8166
	// (get) Token: 0x0600C66E RID: 50798
	float KnifeHitRadius { get; }

	// Token: 0x17001FE7 RID: 8167
	// (get) Token: 0x0600C66F RID: 50799
	int KnifeHitSlashDam { get; }

	// Token: 0x17001FE8 RID: 8168
	// (get) Token: 0x0600C670 RID: 50800
	int KnifeHitStabDam { get; }

	// Token: 0x17001FE9 RID: 8169
	// (get) Token: 0x0600C671 RID: 50801
	float PrimaryDistance { get; }

	// Token: 0x17001FEA RID: 8170
	// (get) Token: 0x0600C672 RID: 50802
	float SecondaryDistance { get; }

	// Token: 0x17001FEB RID: 8171
	// (get) Token: 0x0600C673 RID: 50803
	int StabPenetration { get; }

	// Token: 0x17001FEC RID: 8172
	// (get) Token: 0x0600C674 RID: 50804
	int SlashPenetration { get; }

	// Token: 0x17001FED RID: 8173
	// (get) Token: 0x0600C675 RID: 50805
	float PrimaryConsumption { get; }

	// Token: 0x17001FEE RID: 8174
	// (get) Token: 0x0600C676 RID: 50806
	float SecondaryConsumption { get; }

	// Token: 0x17001FEF RID: 8175
	// (get) Token: 0x0600C677 RID: 50807
	float DeflectionConsumption { get; }

	// Token: 0x17001FF0 RID: 8176
	// (get) Token: 0x0600C678 RID: 50808
	Vector2 AppliedTrunkRotation { get; }

	// Token: 0x17001FF1 RID: 8177
	// (get) Token: 0x0600C679 RID: 50809
	Vector2 AppliedHeadRotation { get; }

	// Token: 0x17001FF2 RID: 8178
	// (get) Token: 0x0600C67A RID: 50810
	bool DisplayOnModel { get; }

	// Token: 0x17001FF3 RID: 8179
	// (get) Token: 0x0600C67B RID: 50811
	int AdditionalAnimationLayer { get; }

	// Token: 0x17001FF4 RID: 8180
	// (get) Token: 0x0600C67C RID: 50812
	float StaminaBurnRate { get; }

	// Token: 0x17001FF5 RID: 8181
	// (get) Token: 0x0600C67D RID: 50813
	Vector3 ColliderScaleMultiplier { get; }
}
