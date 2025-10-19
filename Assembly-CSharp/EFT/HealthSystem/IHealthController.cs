using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.HealthSystem
{
	// Token: 0x0200186E RID: 6254
	public interface IHealthController : GInterface381
	{
		// Token: 0x14000347 RID: 839
		// (add) Token: 0x0600C3AE RID: 50094
		// (remove) Token: 0x0600C3AF RID: 50095
		event Action<IEffect> EffectAddedEvent;

		// Token: 0x14000348 RID: 840
		// (add) Token: 0x0600C3B0 RID: 50096
		// (remove) Token: 0x0600C3B1 RID: 50097
		event Action<IEffect> EffectStartedEvent;

		// Token: 0x14000349 RID: 841
		// (add) Token: 0x0600C3B2 RID: 50098
		// (remove) Token: 0x0600C3B3 RID: 50099
		event Action<IEffect> EffectUpdatedEvent;

		// Token: 0x1400034A RID: 842
		// (add) Token: 0x0600C3B4 RID: 50100
		// (remove) Token: 0x0600C3B5 RID: 50101
		event Action<IEffect> EffectResidualEvent;

		// Token: 0x1400034B RID: 843
		// (add) Token: 0x0600C3B6 RID: 50102
		// (remove) Token: 0x0600C3B7 RID: 50103
		event Action<IEffect> EffectRemovedEvent;

		// Token: 0x1400034C RID: 844
		// (add) Token: 0x0600C3B8 RID: 50104
		// (remove) Token: 0x0600C3B9 RID: 50105
		event Action<IEffect> EffectStatusUpdateEvent;

		// Token: 0x1400034D RID: 845
		// (add) Token: 0x0600C3BA RID: 50106
		// (remove) Token: 0x0600C3BB RID: 50107
		event Action<EBodyPart, float, DamageInfoStruct> ApplyDamageEvent;

		// Token: 0x1400034E RID: 846
		// (add) Token: 0x0600C3BC RID: 50108
		// (remove) Token: 0x0600C3BD RID: 50109
		event Action<EBodyPart, float, DamageInfoStruct> HealthChangedEvent;

		// Token: 0x1400034F RID: 847
		// (add) Token: 0x0600C3BE RID: 50110
		// (remove) Token: 0x0600C3BF RID: 50111
		event Action<float> EnergyChangedEvent;

		// Token: 0x14000350 RID: 848
		// (add) Token: 0x0600C3C0 RID: 50112
		// (remove) Token: 0x0600C3C1 RID: 50113
		event Action<float> HydrationChangedEvent;

		// Token: 0x14000351 RID: 849
		// (add) Token: 0x0600C3C2 RID: 50114
		// (remove) Token: 0x0600C3C3 RID: 50115
		event Action<float> TemperatureChangedEvent;

		// Token: 0x14000352 RID: 850
		// (add) Token: 0x0600C3C4 RID: 50116
		// (remove) Token: 0x0600C3C5 RID: 50117
		event Action<EBodyPart, EDamageType> BodyPartDestroyedEvent;

		// Token: 0x14000353 RID: 851
		// (add) Token: 0x0600C3C6 RID: 50118
		// (remove) Token: 0x0600C3C7 RID: 50119
		event Action<EBodyPart, ValueStruct> BodyPartRestoredEvent;

		// Token: 0x14000354 RID: 852
		// (add) Token: 0x0600C3C8 RID: 50120
		// (remove) Token: 0x0600C3C9 RID: 50121
		event Action<EDamageType> DiedEvent;

		// Token: 0x14000355 RID: 853
		// (add) Token: 0x0600C3CA RID: 50122
		// (remove) Token: 0x0600C3CB RID: 50123
		event Action<IEffect> HealerDoneEvent;

		// Token: 0x14000356 RID: 854
		// (add) Token: 0x0600C3CC RID: 50124
		// (remove) Token: 0x0600C3CD RID: 50125
		event Action<Vector3, float, float> BurnEyesEvent;

		// Token: 0x14000357 RID: 855
		// (add) Token: 0x0600C3CE RID: 50126
		// (remove) Token: 0x0600C3CF RID: 50127
		event Action<IPlayerBuff> StimulatorBuffEvent;

		// Token: 0x14000358 RID: 856
		// (add) Token: 0x0600C3D0 RID: 50128
		// (remove) Token: 0x0600C3D1 RID: 50129
		event Action<IPlayerBuff> StimulatorBuffActivationEvent;

		// Token: 0x17001F31 RID: 7985
		// (set) Token: 0x0600C3D2 RID: 50130
		float FallSafeHeight { set; }

		// Token: 0x17001F32 RID: 7986
		// (get) Token: 0x0600C3D3 RID: 50131
		bool IsAlive { get; }

		// Token: 0x17001F33 RID: 7987
		// (get) Token: 0x0600C3D4 RID: 50132
		float HealthRate { get; }

		// Token: 0x17001F34 RID: 7988
		// (get) Token: 0x0600C3D5 RID: 50133
		float EnergyRate { get; }

		// Token: 0x17001F35 RID: 7989
		// (get) Token: 0x0600C3D6 RID: 50134
		float HydrationRate { get; }

		// Token: 0x17001F36 RID: 7990
		// (get) Token: 0x0600C3D7 RID: 50135
		float TemperatureRate { get; }

		// Token: 0x17001F37 RID: 7991
		// (get) Token: 0x0600C3D8 RID: 50136
		float DamageCoeff { get; }

		// Token: 0x17001F38 RID: 7992
		// (get) Token: 0x0600C3D9 RID: 50137
		float StaminaCoeff { get; }

		// Token: 0x17001F39 RID: 7993
		// (get) Token: 0x0600C3DA RID: 50138
		int UpdateTime { get; }

		// Token: 0x0600C3DB RID: 50139
		bool IsBodyPartBroken(EBodyPart bodyPart);

		// Token: 0x0600C3DC RID: 50140
		bool IsBodyPartDestroyed(EBodyPart bodyPart);

		// Token: 0x0600C3DD RID: 50141
		void GetBodyPartsInCriticalCondition(float threshold, out int all, out int vital);

		// Token: 0x0600C3DE RID: 50142
		void SetEncumbered(bool encumbered);

		// Token: 0x0600C3DF RID: 50143
		void SetOverEncumbered(bool encumbered);

		// Token: 0x0600C3E0 RID: 50144
		void AddFatigue();

		// Token: 0x0600C3E1 RID: 50145
		void AddImmunityNotificationEffect();

		// Token: 0x0600C3E2 RID: 50146
		[CanBeNull]
		TEffect FindExistingEffect<TEffect>(EBodyPart bodyPart = EBodyPart.Common) where TEffect : IEffect;

		// Token: 0x0600C3E3 RID: 50147
		[CanBeNull]
		TEffect FindActiveEffect<TEffect>(EBodyPart bodyPart = EBodyPart.Common) where TEffect : IEffect;

		// Token: 0x0600C3E4 RID: 50148
		IEnumerable<TEffect> FindActiveEffects<TEffect>(EBodyPart bodyPart = EBodyPart.Common) where TEffect : IEffect;

		// Token: 0x0600C3E5 RID: 50149
		IEnumerable<IEffect> GetAllActiveEffects(EBodyPart bodyPart = EBodyPart.Common);

		// Token: 0x0600C3E6 RID: 50150
		IEnumerable<IEffect> GetAllEffects(EBodyPart bodyPart = EBodyPart.Common);

		// Token: 0x0600C3E7 RID: 50151
		IEnumerable<IEffect> GetAllResidualEffects(EBodyPart bodyPart = EBodyPart.Common);

		// Token: 0x0600C3E8 RID: 50152
		GStruct382<EBodyPart> BodyPartsPriority(Item item, bool continuousHealEnabled);

		// Token: 0x17001F3A RID: 7994
		// (get) Token: 0x0600C3E9 RID: 50153
		HealthEffects BodyPartEffects { get; }

		// Token: 0x0600C3EA RID: 50154
		bool IsItemForHealing(Item item);

		// Token: 0x0600C3EB RID: 50155
		IResult HasPartsToApply(Item item);

		// Token: 0x0600C3EC RID: 50156
		bool CanApplyItem(Item item, EBodyPart bodyPart);

		// Token: 0x0600C3ED RID: 50157
		bool ApplyItem(Item item, GStruct382<EBodyPart> bodyPart, float? amount = null);

		// Token: 0x0600C3EE RID: 50158
		bool ApplyItem(Item item, EBodyPart bodyPart, float? amount = null);

		// Token: 0x0600C3EF RID: 50159
		void CancelApplyingItem();

		// Token: 0x0600C3F0 RID: 50160
		void ManualUpdate(float deltaTime);

		// Token: 0x0600C3F1 RID: 50161
		void PropagateAllEffects();

		// Token: 0x0600C3F2 RID: 50162
		string[] ActiveBuffsNames();

		// Token: 0x17001F3B RID: 7995
		// (get) Token: 0x0600C3F3 RID: 50163
		float CarryingWeightAbsoluteModifier { get; }

		// Token: 0x17001F3C RID: 7996
		// (get) Token: 0x0600C3F4 RID: 50164
		float CarryingWeightRelativeModifier { get; }

		// Token: 0x0600C3F5 RID: 50165
		void DisableMetabolism();
	}
}
