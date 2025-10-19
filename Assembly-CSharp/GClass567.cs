using System;
using EFT;
using UnityEngine;

// Token: 0x0200040B RID: 1035
public class GClass567 : GClass565
{
	// Token: 0x060021B7 RID: 8631 RVA: 0x0018D3F9 File Offset: 0x0018B5F9
	public GClass567(BotOwner owner, int index) : base(owner, index)
	{
	}

	// Token: 0x060021B8 RID: 8632 RVA: 0x002FEA6C File Offset: 0x002FCC6C
	public override void Activate()
	{
		this.Float_8 = this.BotOwner_0.Settings.FileSettings.Boss.DELTA_DIST_DEST_BOSS_START_RUN_FOR_COVER_WITH_STOP;
		float dist_TO_START_RUN_FOR_COVER_WITH_STOP = this.BotOwner_0.Settings.FileSettings.Boss.DIST_TO_START_RUN_FOR_COVER_WITH_STOP;
		this.Float_10 = dist_TO_START_RUN_FOR_COVER_WITH_STOP * dist_TO_START_RUN_FOR_COVER_WITH_STOP;
		float num = dist_TO_START_RUN_FOR_COVER_WITH_STOP * 0.6f;
		this.Float_9 = num * num;
		base.Activate();
	}

	// Token: 0x060021B9 RID: 8633 RVA: 0x002FEAD4 File Offset: 0x002FCCD4
	public override void Update()
	{
		this.method_6();
		this.BotOwner_0.Sprint(this.Bool_7, true);
		if (this.Float_11 < Time.time)
		{
			bool flag = this.Bool_6 || GClass856.IsTrue100(50f);
			float num = this.Bool_6 ? GClass856.GreateRandom(33f) : GClass856.GreateRandom(3f);
			this.Float_11 = Time.time + num;
			if (flag)
			{
				this.Bool_6 = !this.Bool_6;
				if (this.Bool_6)
				{
					this.method_4();
				}
				else
				{
					this.Float_0 = 0f;
				}
			}
		}
		if (this.Bool_6)
		{
			this.BotOwner_0.StopMove();
			this.method_5();
			return;
		}
		base.Update();
	}

	// Token: 0x060021BA RID: 8634 RVA: 0x002FEB94 File Offset: 0x002FCD94
	public void method_4()
	{
		float x = GClass856.Random(-1f, 1f);
		float z = GClass856.Random(-1f, 1f);
		Vector3 direction = GClass369.Test4Sides(new Vector3(x, 0f, z), this.BotOwner_0.GetPlayer.PlayerBones.Head.position);
		this.BotObserveDataClass.SetVector(direction, 15f);
	}

	// Token: 0x060021BB RID: 8635 RVA: 0x0018D424 File Offset: 0x0018B624
	public void method_5()
	{
		this.BotObserveDataClass.Update();
	}

	// Token: 0x060021BC RID: 8636 RVA: 0x002FEC00 File Offset: 0x002FCE00
	public void method_6()
	{
		if (this.Float_12 < Time.time)
		{
			this.Float_12 = Time.time + 2f;
			float distDestination = this.BotOwner_0.Mover.DistDestination;
			if (distDestination < 5f)
			{
				this.Bool_7 = false;
				return;
			}
			if (this.BotOwner_0.BotFollower.HaveBoss)
			{
				float sqrMagnitude = (this.BotOwner_0.BotFollower.BossToFollow.Position - this.BotOwner_0.Position).sqrMagnitude;
				if (this.Bool_7)
				{
					if (sqrMagnitude < this.Float_9)
					{
						this.Bool_7 = false;
						return;
					}
				}
				else if (sqrMagnitude > this.Float_10)
				{
					float distDestination2 = this.BotOwner_0.BotFollower.BossToFollow.Player().AIData.BotOwner.Mover.DistDestination;
					if (distDestination - distDestination2 > this.Float_8)
					{
						this.Bool_7 = true;
						return;
					}
				}
			}
			else
			{
				this.Bool_7 = false;
			}
		}
	}

	// Token: 0x040017ED RID: 6125
	[NonSerialized]
	public const float Float_4 = 50f;

	// Token: 0x040017EE RID: 6126
	[NonSerialized]
	public const float Float_5 = 5f;

	// Token: 0x040017EF RID: 6127
	[NonSerialized]
	public const float Float_6 = 33f;

	// Token: 0x040017F0 RID: 6128
	[NonSerialized]
	public const float Float_7 = 3f;

	// Token: 0x040017F1 RID: 6129
	[NonSerialized]
	public float Float_8 = 10f;

	// Token: 0x040017F2 RID: 6130
	[NonSerialized]
	public float Float_9 = 400f;

	// Token: 0x040017F3 RID: 6131
	[NonSerialized]
	public float Float_10 = 900f;

	// Token: 0x040017F4 RID: 6132
	[NonSerialized]
	public float Float_11;

	// Token: 0x040017F5 RID: 6133
	[NonSerialized]
	public float Float_12;

	// Token: 0x040017F6 RID: 6134
	[NonSerialized]
	public bool Bool_6;

	// Token: 0x040017F7 RID: 6135
	[NonSerialized]
	public bool Bool_7;
}
