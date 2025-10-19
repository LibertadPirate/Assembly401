using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT;
using UnityEngine;

// Token: 0x02000455 RID: 1109
public class BotCurrentEnemiesClass
{
	// Token: 0x14000049 RID: 73
	// (add) Token: 0x060023FE RID: 9214 RVA: 0x00307444 File Offset: 0x00305644
	// (remove) Token: 0x060023FF RID: 9215 RVA: 0x0030747C File Offset: 0x0030567C
	public event Action<int> OnCurrentCheck
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = this.action_0;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<int>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = this.action_0;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<int>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x06002400 RID: 9216 RVA: 0x0018EF06 File Offset: 0x0018D106
	public BotCurrentEnemiesClass(BotsGroup group)
	{
		this.Float_0 = LocalBotSettingsProviderClass.Core.ENEMY_TO_BE_CURRENT;
		this.BotsGroup_0 = group;
	}

	// Token: 0x06002401 RID: 9217 RVA: 0x0018EF30 File Offset: 0x0018D130
	public void GetVision()
	{
		this.method_1();
	}

	// Token: 0x06002402 RID: 9218 RVA: 0x003074B4 File Offset: 0x003056B4
	public void LoseVision()
	{
		this.method_2();
		this.IBotTimer = StaticManager.Instance.TimerManager.MakeTimer(TimeSpan.FromSeconds((double)(this.Float_0 + 1f)), false);
		this.IBotTimer.OnTimer += this.method_0;
	}

	// Token: 0x06002403 RID: 9219 RVA: 0x0018EF38 File Offset: 0x0018D138
	public void method_0()
	{
		this.method_1();
	}

	// Token: 0x06002404 RID: 9220 RVA: 0x00307508 File Offset: 0x00305708
	public void method_1()
	{
		int num = 0;
		foreach (KeyValuePair<IPlayer, BotSettingsClass> keyValuePair in this.BotsGroup_0.Enemies)
		{
			float enemyLastSeenTimeReal = keyValuePair.Value.EnemyLastSeenTimeReal;
			if (Time.time - enemyLastSeenTimeReal < this.Float_0 && enemyLastSeenTimeReal > 1f)
			{
				num++;
			}
		}
		if (num != this.ActiveEnemies)
		{
			this.ActiveEnemies = num;
			if (this.action_0 != null)
			{
				this.action_0(this.ActiveEnemies);
			}
		}
	}

	// Token: 0x06002405 RID: 9221 RVA: 0x0018EF40 File Offset: 0x0018D140
	public void method_2()
	{
		if (this.IBotTimer != null && this.IBotTimer.IsActive)
		{
			this.IBotTimer.Stop(false);
		}
	}

	// Token: 0x06002406 RID: 9222 RVA: 0x0018EF63 File Offset: 0x0018D163
	public void Dispose()
	{
		this.method_2();
	}

	// Token: 0x0400197A RID: 6522
	public int ActiveEnemies;

	// Token: 0x0400197B RID: 6523
	[NonSerialized]
	public GClass641.IBotTimer IBotTimer;

	// Token: 0x0400197C RID: 6524
	[NonSerialized]
	public BotsGroup BotsGroup_0;

	// Token: 0x0400197D RID: 6525
	[NonSerialized]
	public float Float_0 = 10f;

	// Token: 0x0400197E RID: 6526
	[CompilerGenerated]
	private Action<int> action_0;
}
