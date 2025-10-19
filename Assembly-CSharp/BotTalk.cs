using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;

// Token: 0x020002B8 RID: 696
public class BotTalk : GClass429
{
	// Token: 0x06001360 RID: 4960 RVA: 0x00182C4C File Offset: 0x00180E4C
	public BotTalk(BotOwner owner) : base(owner)
	{
		this.BotOwner_0 = owner;
		this.method_0();
	}

	// Token: 0x17000459 RID: 1113
	// (get) Token: 0x06001361 RID: 4961 RVA: 0x00182C6D File Offset: 0x00180E6D
	public bool IsSilenced
	{
		get
		{
			if (this.IsSilence && this.SilenceEnds < Time.time)
			{
				this.IsSilence = false;
			}
			return this.IsSilence;
		}
	}

	// Token: 0x06001362 RID: 4962 RVA: 0x002B75A8 File Offset: 0x002B57A8
	public void Say(EPhraseTrigger type, bool sayImmediately = false, ETagStatus? additionalMask = null)
	{
		if (!this.CanSay)
		{
			return;
		}
		ETagStatus mask = this.method_1(additionalMask);
		if (this.BotOwner_0.Settings.FileSettings.Mind.TALK_WITH_QUERY && !sayImmediately)
		{
			this.method_2(type, true, 0f, mask);
			return;
		}
		if (this.NextCanSayTime < Time.time)
		{
			this.NextCanSayTime = Time.time + GClass856.GreateRandom(LocalBotSettingsProviderClass.Core.TALK_DELAY);
			this.BotOwner_0.GetPlayer.Say(type, true, 0f, mask, 100, false);
		}
	}

	// Token: 0x06001363 RID: 4963 RVA: 0x00182C91 File Offset: 0x00180E91
	public void DropNextSayPeriod()
	{
		this.NextCanSayTime = -1f;
	}

	// Token: 0x06001364 RID: 4964 RVA: 0x00182C9E File Offset: 0x00180E9E
	public void ManualUpdate()
	{
		this.method_4();
	}

	// Token: 0x06001365 RID: 4965 RVA: 0x002B7638 File Offset: 0x002B5838
	public void TrySay(EPhraseTrigger type)
	{
		this.TrySay(type, null, this.BotOwner_0.Memory.HaveEnemy);
	}

	// Token: 0x06001366 RID: 4966 RVA: 0x002B7668 File Offset: 0x002B5868
	public void TrySay(EPhraseTrigger type, bool withGroupDelay)
	{
		this.TrySay(type, null, withGroupDelay);
	}

	// Token: 0x06001367 RID: 4967 RVA: 0x002B7688 File Offset: 0x002B5888
	public void TrySay(EPhraseTrigger type, ETagStatus? additionaMask, bool withGroupDelay)
	{
		if (!this.CanSay)
		{
			return;
		}
		if (withGroupDelay && !this.BotOwner_0.BotsGroup.GroupTalk.CanSay(this.BotOwner_0, type))
		{
			return;
		}
		ETagStatus mask = this.method_1(additionaMask);
		if (this.BotOwner_0.Settings.FileSettings.Mind.TALK_WITH_QUERY)
		{
			this.method_2(type, true, 0f, mask);
			return;
		}
		if (this.NextCanSayTime < Time.time)
		{
			this.method_5(type);
		}
	}

	// Token: 0x06001368 RID: 4968 RVA: 0x00182CA6 File Offset: 0x00180EA6
	public void Activate()
	{
		this.CanSay = this.BotOwner_0.Settings.FileSettings.Mind.CAN_TALK;
	}

	// Token: 0x06001369 RID: 4969 RVA: 0x002B7708 File Offset: 0x002B5908
	public void method_0()
	{
		this.Priority.Add(EPhraseTrigger.OnDeath, 199f);
		this.Priority.Add(EPhraseTrigger.OnAgony, 198f);
		this.Priority.Add(EPhraseTrigger.Stop, 197f);
		this.Priority.Add(EPhraseTrigger.FriendlyFire, 176f);
		this.Priority.Add(EPhraseTrigger.OnFirstContact, 96f);
		this.Priority.Add(EPhraseTrigger.OnRepeatedContact, 95f);
		this.Priority.Add(EPhraseTrigger.HurtHeavy, 94f);
		this.Priority.Add(EPhraseTrigger.OnEnemyGrenade, 93f);
		this.Priority.Add(EPhraseTrigger.LegBroken, 92f);
		this.Priority.Add(EPhraseTrigger.HandBroken, 91f);
		this.Priority.Add(EPhraseTrigger.HurtNearDeath, 90f);
		this.Priority.Add(EPhraseTrigger.GetInCover, 89f);
		this.Priority.Add(EPhraseTrigger.OnBeingHurt, 88f);
		this.Priority.Add(EPhraseTrigger.OnBeingHurtDissapoinment, 87f);
		this.Priority.Add(EPhraseTrigger.OnGrenade, 86f);
		this.Priority.Add(EPhraseTrigger.OnSix, 85f);
		this.Priority.Add(EPhraseTrigger.OnLostVisual, 84f);
		this.Priority.Add(EPhraseTrigger.OnWeaponReload, 83f);
		this.Priority.Add(EPhraseTrigger.OnEnemyShot, 82f);
		this.Priority.Add(EPhraseTrigger.OnOutOfAmmo, 80f);
		this.Priority.Add(EPhraseTrigger.OnFight, 78f);
		this.Priority.Add(EPhraseTrigger.Roger, 74f);
		this.Priority.Add(EPhraseTrigger.Negative, 70f);
		this.Priority.Add(EPhraseTrigger.OnFriendlyDown, 66f);
		this.Priority.Add(EPhraseTrigger.OnGoodWork, 62f);
		this.Priority.Add(EPhraseTrigger.LootBody, 58f);
		this.Priority.Add(EPhraseTrigger.OnEnemyConversation, 54f);
		this.Priority.Add(EPhraseTrigger.OnEnemyDown, 50f);
		this.Priority.Add(EPhraseTrigger.OnBreath, 46f);
		this.Priority.Add(EPhraseTrigger.OnMutter, 42f);
		this.Priority.Add(EPhraseTrigger.EnemyHit, 38f);
		this.Priority.Add(EPhraseTrigger.WeaponBroken, 155f);
		this.Priority.Add(EPhraseTrigger.NeedWeapon, 156f);
	}

	// Token: 0x0600136A RID: 4970 RVA: 0x002B7968 File Offset: 0x002B5B68
	public ETagStatus method_1(ETagStatus? additionaMask = null)
	{
		ETagStatus etagStatus;
		if (this.BotOwner_0.BotsGroup.MembersCount > 1)
		{
			etagStatus = ETagStatus.Coop;
		}
		else
		{
			etagStatus = ETagStatus.Solo;
		}
		if (this.BotOwner_0.Memory.GoalEnemy != null)
		{
			etagStatus |= ETagStatus.Combat;
			switch (this.BotOwner_0.Memory.GoalEnemy.Person.Side)
			{
			case EPlayerSide.Usec:
				etagStatus |= ETagStatus.Usec;
				break;
			case EPlayerSide.Bear:
				etagStatus |= ETagStatus.Bear;
				break;
			case EPlayerSide.Savage:
				etagStatus |= ETagStatus.Scav;
				break;
			}
		}
		else if (this.BotOwner_0.Memory.GoalTarget.HavePlaceTarget())
		{
			etagStatus |= ETagStatus.Aware;
		}
		else
		{
			etagStatus |= ETagStatus.Unaware;
		}
		if (additionaMask != null)
		{
			etagStatus |= additionaMask.Value;
		}
		return etagStatus;
	}

	// Token: 0x0600136B RID: 4971 RVA: 0x002B7A28 File Offset: 0x002B5C28
	public void method_2(EPhraseTrigger type, bool demand, float delay, ETagStatus mask)
	{
		GClass535 data = new GClass535(type, demand, delay, mask);
		this.TryToTalk = this.method_3(data, this.TryToTalk);
		if (!this.HaveSomeThingToSay)
		{
			this.HaveSomeThingToSay = true;
			this.EndWaitQueryTime = Time.time + 0.15f;
		}
	}

	// Token: 0x0600136C RID: 4972 RVA: 0x002B7A74 File Offset: 0x002B5C74
	public GClass535 method_3(GClass535 data, GClass535 tryToTalk)
	{
		if (tryToTalk == null)
		{
			return data;
		}
		if (data == null)
		{
			return tryToTalk;
		}
		float num = this.Priority.ContainsKey(data.type) ? this.Priority[data.type] : 0f;
		float num2 = this.Priority.ContainsKey(tryToTalk.type) ? this.Priority[tryToTalk.type] : 0f;
		if (num > num2)
		{
			return data;
		}
		return tryToTalk;
	}

	// Token: 0x0600136D RID: 4973 RVA: 0x002B7AE8 File Offset: 0x002B5CE8
	public void method_4()
	{
		if (!this.CanSay)
		{
			return;
		}
		if (!this.HaveSomeThingToSay)
		{
			return;
		}
		if (this.EndWaitQueryTime < Time.time && this.TryToTalk != null)
		{
			this.HaveSomeThingToSay = false;
			if (this.NextCanSayTime < Time.time)
			{
				if (this.BotOwner_0.BotsGroup.GroupTalk.CanSay(this.BotOwner_0, this.TryToTalk.type))
				{
					this.BotOwner_0.BotsGroup.GroupTalk.PhraseSad(this.BotOwner_0, this.TryToTalk.type);
					this.BotOwner_0.GetPlayer.Say(this.TryToTalk.type, this.TryToTalk.demand, this.TryToTalk.delay, this.TryToTalk.mask, 100, false);
				}
				this.NextCanSayTime = Time.time + GClass856.GreateRandom(LocalBotSettingsProviderClass.Core.TALK_DELAY);
			}
			this.TryToTalk = null;
		}
	}

	// Token: 0x0600136E RID: 4974 RVA: 0x002B7BE8 File Offset: 0x002B5DE8
	public void method_5(EPhraseTrigger type)
	{
		this.NextCanSayTime = Time.time + GClass856.GreateRandom(LocalBotSettingsProviderClass.Core.TALK_DELAY);
		this.Say(type, false, null);
	}

	// Token: 0x0600136F RID: 4975 RVA: 0x00182CC8 File Offset: 0x00180EC8
	public void SetSilence(float period)
	{
		this.SilenceEnds = Time.time + period;
		this.IsSilence = true;
	}

	// Token: 0x04000EF0 RID: 3824
	[NonSerialized]
	public const float QUERY_WAIT_TIME = 0.15f;

	// Token: 0x04000EF1 RID: 3825
	[NonSerialized]
	public float NextCanSayTime;

	// Token: 0x04000EF2 RID: 3826
	[NonSerialized]
	public bool HaveSomeThingToSay;

	// Token: 0x04000EF3 RID: 3827
	[NonSerialized]
	public bool CanSay;

	// Token: 0x04000EF4 RID: 3828
	[NonSerialized]
	public float EndWaitQueryTime;

	// Token: 0x04000EF5 RID: 3829
	[NonSerialized]
	public GClass535 TryToTalk;

	// Token: 0x04000EF6 RID: 3830
	[NonSerialized]
	public Dictionary<EPhraseTrigger, float> Priority = new Dictionary<EPhraseTrigger, float>();

	// Token: 0x04000EF7 RID: 3831
	[NonSerialized]
	public bool IsSilence;

	// Token: 0x04000EF8 RID: 3832
	[NonSerialized]
	public float SilenceEnds;
}
