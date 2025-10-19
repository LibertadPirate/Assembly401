using System;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x02000252 RID: 594
public class GClass453<T> : GClass429 where T : ABossLogic
{
	// Token: 0x17000395 RID: 917
	// (get) Token: 0x06000EC5 RID: 3781 RVA: 0x0017F9A4 File Offset: 0x0017DBA4
	// (set) Token: 0x06000EC6 RID: 3782 RVA: 0x0017F9AC File Offset: 0x0017DBAC
	public T BossLogic { get; set; }

	// Token: 0x06000EC7 RID: 3783 RVA: 0x0017F9B5 File Offset: 0x0017DBB5
	public GClass453(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x06000EC8 RID: 3784 RVA: 0x002A3704 File Offset: 0x002A1904
	public void FindBoss(Action callbackOnFind = null)
	{
		if (this.BossLogic == null)
		{
			this.Action_0 = callbackOnFind;
			if (this.BotOwner_0.Boss.IamBoss)
			{
				this.BossLogic = (this.BotOwner_0.Boss.BossLogic as T);
				return;
			}
			if (this.BotOwner_0.BotFollower.BossToFollow != null)
			{
				this.method_1(this.BotOwner_0.BotFollower.BossToFollow);
				return;
			}
			this.BotOwner_0.BotFollower.OnBossFinded += this.method_0;
		}
	}

	// Token: 0x06000EC9 RID: 3785 RVA: 0x0017F9BE File Offset: 0x0017DBBE
	public bool HaveLogic()
	{
		return this.BossLogic != null;
	}

	// Token: 0x06000ECA RID: 3786 RVA: 0x0017F9CE File Offset: 0x0017DBCE
	public void method_0(IBossToFollow bossToFollow)
	{
		this.method_1(bossToFollow);
		this.BotOwner_0.BotFollower.OnBossFinded -= this.method_0;
	}

	// Token: 0x06000ECB RID: 3787 RVA: 0x002A37A0 File Offset: 0x002A19A0
	public void method_1(IBossToFollow bossToFollow)
	{
		this.BossLogic = (bossToFollow.Player().AIData.BotOwner.Boss.BossLogic as T);
		if (this.BossLogic == null)
		{
			Debug.LogError(string.Format("Can't find boss {0}", typeof(T)));
		}
		if (this.BossLogic != null && this.Action_0 != null)
		{
			this.Action_0();
		}
	}

	// Token: 0x06000ECC RID: 3788 RVA: 0x0017F9F3 File Offset: 0x0017DBF3
	public void Dispose()
	{
		this.BotOwner_0.BotFollower.OnBossFinded -= this.method_0;
	}

	// Token: 0x04000C88 RID: 3208
	[NonSerialized]
	public Action Action_0;

	// Token: 0x04000C89 RID: 3209
	[CompilerGenerated]
	[NonSerialized]
	public T Gparam_0;
}
