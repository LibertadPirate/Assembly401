using System;
using EFT;
using UnityEngine;

// Token: 0x0200041D RID: 1053
public class PatrolDataFollower : GClass429
{
	// Token: 0x1700059E RID: 1438
	// (get) Token: 0x06002236 RID: 8758 RVA: 0x0018D87D File Offset: 0x0018BA7D
	// (set) Token: 0x06002237 RID: 8759 RVA: 0x0018D885 File Offset: 0x0018BA85
	public bool IsInited { get; set; }

	// Token: 0x1700059F RID: 1439
	// (get) Token: 0x06002238 RID: 8760 RVA: 0x0018D88E File Offset: 0x0018BA8E
	public bool IsMainWay { get; }

	// Token: 0x170005A0 RID: 1440
	// (get) Token: 0x06002239 RID: 8761 RVA: 0x0018D896 File Offset: 0x0018BA96
	// (set) Token: 0x0600223A RID: 8762 RVA: 0x0018D8AD File Offset: 0x0018BAAD
	public bool HaveProblems
	{
		get
		{
			return this.IsInited && this.FollowerAIBase.HaveProblems;
		}
		set
		{
			this.FollowerAIBase.HaveProblems = value;
		}
	}

	// Token: 0x0600223B RID: 8763 RVA: 0x0018D8BB File Offset: 0x0018BABB
	public PatrolDataFollower(BotOwner owner, int index) : base(owner)
	{
		this.IsMainWay = 1;
		this.Index = index;
	}

	// Token: 0x0600223C RID: 8764 RVA: 0x0018D8D2 File Offset: 0x0018BAD2
	public void Init(PatrolFollowerType followerType, GClass513 simple)
	{
		if (this.FollowerAIBase != null)
		{
			this.FollowerAIBase.Dispose();
		}
		this.FollowerAIBase = new GClass569(this.BotOwner_0, this.Index, simple);
		this.IsInited = true;
		this.method_0();
	}

	// Token: 0x0600223D RID: 8765 RVA: 0x00300B78 File Offset: 0x002FED78
	public void Init(PatrolFollowerType followerType, GClass510 bossPatrolMoveSimple)
	{
		GClass563 followerAIBase = this.FollowerAIBase;
		if (followerAIBase != null)
		{
			followerAIBase.Dispose();
		}
		switch (followerType)
		{
		case PatrolFollowerType.Close:
			this.FollowerAIBase = new GClass564(this.BotOwner_0, this.Index);
			goto IL_AD;
		case PatrolFollowerType.CloseCover:
			this.FollowerAIBase = new GClass565(this.BotOwner_0, this.Index);
			goto IL_AD;
		case PatrolFollowerType.CloseCoverWide:
			this.FollowerAIBase = new GClass566(this.BotOwner_0, this.Index, bossPatrolMoveSimple);
			goto IL_AD;
		case PatrolFollowerType.CloseCoverWithStop:
			this.FollowerAIBase = new GClass567(this.BotOwner_0, this.Index);
			goto IL_AD;
		}
		this.FollowerAIBase = new GClass568(this.BotOwner_0, this.Index);
		IL_AD:
		this.IsInited = true;
		this.method_0();
	}

	// Token: 0x0600223E RID: 8766 RVA: 0x0018D90C File Offset: 0x0018BB0C
	public void InitPlayer(Player player)
	{
		if (this.FollowerAIBase != null)
		{
			this.FollowerAIBase.Dispose();
		}
		this.FollowerPlayerBase = new GClass505(player, this.BotOwner_0);
	}

	// Token: 0x0600223F RID: 8767 RVA: 0x0018D933 File Offset: 0x0018BB33
	public void Activate()
	{
		if (this.FollowerAIBase != null)
		{
			this.FollowerAIBase.Activate();
		}
	}

	// Token: 0x06002240 RID: 8768 RVA: 0x0018D948 File Offset: 0x0018BB48
	public bool SetTarget(GStruct25 trg, Vector3? lookSide)
	{
		if (!this.IsInited)
		{
			this.SafeTarget = new Vector3?(trg.Position);
			return true;
		}
		return this.FollowerAIBase.SetTarget(trg, lookSide);
	}

	// Token: 0x06002241 RID: 8769 RVA: 0x0018D972 File Offset: 0x0018BB72
	public void SetProblemsSomebody(bool trg)
	{
		this.FollowerAIBase.SomeBodyhaveProblems(trg);
	}

	// Token: 0x06002242 RID: 8770 RVA: 0x0018D980 File Offset: 0x0018BB80
	public void StopFor(float period)
	{
		this.EndStopTime = Time.time + period;
	}

	// Token: 0x06002243 RID: 8771 RVA: 0x00300C40 File Offset: 0x002FEE40
	public void ManualUpdate()
	{
		if (this.EndStopTime > Time.time)
		{
			this.BotOwner_0.StopMove();
			return;
		}
		if (this.BotOwner_0.BotFollower.BossToFollow.IsAI)
		{
			this.FollowerAIBase.Update();
			return;
		}
		this.FollowerPlayerBase.Update();
	}

	// Token: 0x06002244 RID: 8772 RVA: 0x0018D98F File Offset: 0x0018BB8F
	public void SetIndex(int index)
	{
		if (this.FollowerAIBase != null)
		{
			this.FollowerAIBase.SetIndex(index);
		}
	}

	// Token: 0x06002245 RID: 8773 RVA: 0x0018D9A5 File Offset: 0x0018BBA5
	public void SetFolloweType(bool front)
	{
		this.FollowerAIBase.SetFolloweType(front);
	}

	// Token: 0x06002246 RID: 8774 RVA: 0x0018D9B3 File Offset: 0x0018BBB3
	public void SetCloseToTarget(bool closeToPoint)
	{
		this.FollowerAIBase.SetClseToTarget(closeToPoint);
	}

	// Token: 0x06002247 RID: 8775 RVA: 0x0018D9C1 File Offset: 0x0018BBC1
	public void OnDrawGizmosSelected()
	{
		if (this.FollowerAIBase != null)
		{
			this.FollowerAIBase.OnDrawSelectedGizmos();
		}
	}

	// Token: 0x06002248 RID: 8776 RVA: 0x00300C94 File Offset: 0x002FEE94
	public void method_0()
	{
		if (this.SafeTarget != null)
		{
			this.FollowerAIBase.SetTarget(new GStruct25(this.SafeTarget.Value), null);
			this.SafeTarget = null;
		}
	}

	// Token: 0x06002249 RID: 8777 RVA: 0x0018D9D6 File Offset: 0x0018BBD6
	public void Dispose()
	{
		if (this.IsInited)
		{
			GClass563 followerAIBase = this.FollowerAIBase;
			if (followerAIBase == null)
			{
				return;
			}
			followerAIBase.Dispose();
		}
	}

	// Token: 0x04001853 RID: 6227
	[NonSerialized]
	public GClass563 FollowerAIBase;

	// Token: 0x04001854 RID: 6228
	[NonSerialized]
	public GClass505 FollowerPlayerBase;

	// Token: 0x04001855 RID: 6229
	[NonSerialized]
	public int Index;

	// Token: 0x04001856 RID: 6230
	[NonSerialized]
	public Vector3? SafeTarget;

	// Token: 0x04001857 RID: 6231
	[NonSerialized]
	public float EndStopTime;
}
