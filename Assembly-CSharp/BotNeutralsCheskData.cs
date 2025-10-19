using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;

// Token: 0x020003C5 RID: 965
public class BotNeutralsCheskData : GClass429
{
	// Token: 0x1700051C RID: 1308
	// (get) Token: 0x06001F0C RID: 7948 RVA: 0x0018B88D File Offset: 0x00189A8D
	public IPlayer ClosestsVisible
	{
		get
		{
			return this.ClosestsVisible_1;
		}
	}

	// Token: 0x06001F0D RID: 7949 RVA: 0x0018B895 File Offset: 0x00189A95
	public BotNeutralsCheskData(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x06001F0E RID: 7950 RVA: 0x002F2630 File Offset: 0x002F0830
	public void ManualUpdate()
	{
		if (this.PeriodUpdate > Time.time)
		{
			return;
		}
		this.PeriodUpdate = Time.time + 5f;
		IPlayer player = null;
		float maxValue = float.MaxValue;
		foreach (KeyValuePair<IPlayer, BotSettingsClass> keyValuePair in this.BotOwner_0.BotsGroup.Neutrals)
		{
			float sqrMagnitude = (keyValuePair.Key.Position - this.BotOwner_0.Position).sqrMagnitude;
			if (sqrMagnitude < 10000f && sqrMagnitude < maxValue && this.CanSeeNeautral(keyValuePair.Key))
			{
				player = keyValuePair.Key;
			}
		}
		this.method_0(player);
	}

	// Token: 0x06001F0F RID: 7951 RVA: 0x002F2704 File Offset: 0x002F0904
	public bool CanSeeNeautral(IPlayer player)
	{
		Vector3 position = this.BotOwner_0.PlayerBones.Head.position;
		return Physics.Linecast(player.PlayerBones.Head.position, position);
	}

	// Token: 0x06001F10 RID: 7952 RVA: 0x002F2740 File Offset: 0x002F0940
	public void method_0(IPlayer player)
	{
		if (this.ClosestsVisible_1 != null)
		{
			this.ClosestsVisible_1.OnIPlayerDeadOrUnspawn -= this.method_1;
		}
		this.ClosestsVisible_1 = player;
		if (this.ClosestsVisible_1 != null)
		{
			this.SettedTime = Time.time;
			this.ClosestsVisible_1.OnIPlayerDeadOrUnspawn += this.method_1;
		}
	}

	// Token: 0x06001F11 RID: 7953 RVA: 0x0018B89E File Offset: 0x00189A9E
	public void method_1(IPlayer obj)
	{
		this.method_0(null);
	}

	// Token: 0x06001F12 RID: 7954 RVA: 0x0018B8A7 File Offset: 0x00189AA7
	public void Dispose()
	{
		if (this.ClosestsVisible_1 != null)
		{
			this.ClosestsVisible_1.OnIPlayerDeadOrUnspawn -= this.method_1;
		}
	}

	// Token: 0x06001F13 RID: 7955 RVA: 0x0018B8C8 File Offset: 0x00189AC8
	public bool IsInPeriod()
	{
		return Time.time - this.SettedTime < 5.5f;
	}

	// Token: 0x0400165F RID: 5727
	[NonSerialized]
	public IPlayer ClosestsVisible_1;

	// Token: 0x04001660 RID: 5728
	[NonSerialized]
	public float PeriodUpdate;

	// Token: 0x04001661 RID: 5729
	[NonSerialized]
	public float SettedTime;

	// Token: 0x04001662 RID: 5730
	[NonSerialized]
	public const float PERIOD_CHECK = 5f;
}
