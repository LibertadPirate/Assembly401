using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02000270 RID: 624
public class GClass456 : GClass429
{
	// Token: 0x170003E1 RID: 993
	// (get) Token: 0x0600108C RID: 4236 RVA: 0x001809D6 File Offset: 0x0017EBD6
	// (set) Token: 0x0600108D RID: 4237 RVA: 0x001809DE File Offset: 0x0017EBDE
	public virtual int TargetFollowersCount { get; set; }

	// Token: 0x170003E2 RID: 994
	// (get) Token: 0x0600108E RID: 4238 RVA: 0x001809E7 File Offset: 0x0017EBE7
	public virtual List<BotOwner> Followers
	{
		get
		{
			return this.List_0;
		}
	}

	// Token: 0x0600108F RID: 4239 RVA: 0x001809EF File Offset: 0x0017EBEF
	public GClass456([NotNull] BotOwner owner) : base(owner)
	{
	}

	// Token: 0x06001090 RID: 4240 RVA: 0x00180A03 File Offset: 0x0017EC03
	public virtual void Activate()
	{
	}

	// Token: 0x06001091 RID: 4241 RVA: 0x00180A05 File Offset: 0x0017EC05
	public virtual void Clear()
	{
		this.List_0.Clear();
	}

	// Token: 0x06001092 RID: 4242 RVA: 0x00180A12 File Offset: 0x0017EC12
	public virtual void AddFollower(BotOwner botFollower)
	{
		this.List_0.Add(botFollower);
	}

	// Token: 0x06001093 RID: 4243 RVA: 0x00180A20 File Offset: 0x0017EC20
	public virtual void Remove(BotOwner botFollower)
	{
		this.List_0.Remove(botFollower);
	}

	// Token: 0x06001094 RID: 4244 RVA: 0x002A9F74 File Offset: 0x002A8174
	public virtual List<string> DebugInfo()
	{
		return new List<string>
		{
			this.List_0.Count.ToString() + "/" + this.TargetFollowersCount.ToString()
		};
	}

	// Token: 0x06001095 RID: 4245 RVA: 0x00180A2F File Offset: 0x0017EC2F
	public void SetTargetFollowersCount(int followersCount)
	{
		this.TargetFollowersCount = followersCount;
	}

	// Token: 0x06001096 RID: 4246 RVA: 0x002A9FB8 File Offset: 0x002A81B8
	public virtual void CheckFollowers()
	{
		if (this.Followers.Count < this.TargetFollowersCount && this.Float_2 < Time.time)
		{
			this.Float_2 = Time.time + 15f;
			this.UpdateFollowers();
		}
		if (this.Float_3 < Time.time)
		{
			this.Float_3 = Time.time + 0.97f;
			this.BotOwner_0.BotsGroup.BotGroupWarnData.UpdateDistToScavsPlayersAndWarnIntruders();
		}
	}

	// Token: 0x06001097 RID: 4247 RVA: 0x002AA030 File Offset: 0x002A8230
	public void UpdateFollowers()
	{
		BotsGroup botsGroup = this.BotOwner_0.BotsGroup;
		for (int i = 0; i < botsGroup.MembersCount; i++)
		{
			BotOwner botOwner = botsGroup.Member(i);
			if (botOwner.BotState == EBotState.Active && !botOwner.IsDead && !this.BotOwner_0.Boss.OfferSelf(botOwner))
			{
				break;
			}
		}
	}

	// Token: 0x06001098 RID: 4248 RVA: 0x00180A38 File Offset: 0x0017EC38
	public virtual void Dispose()
	{
	}

	// Token: 0x04000D47 RID: 3399
	[NonSerialized]
	public const float Float_0 = 15f;

	// Token: 0x04000D48 RID: 3400
	[NonSerialized]
	public const float Float_1 = 0.97f;

	// Token: 0x04000D49 RID: 3401
	[NonSerialized]
	public float Float_2;

	// Token: 0x04000D4A RID: 3402
	[NonSerialized]
	public float Float_3;

	// Token: 0x04000D4B RID: 3403
	[NonSerialized]
	public List<BotOwner> List_0 = new List<BotOwner>();

	// Token: 0x04000D4C RID: 3404
	[CompilerGenerated]
	[NonSerialized]
	public int Int_0;
}
