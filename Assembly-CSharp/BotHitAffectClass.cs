using System;
using EFT;
using UnityEngine;

// Token: 0x02000494 RID: 1172
public class BotHitAffectClass
{
	// Token: 0x06002716 RID: 10006 RVA: 0x00190CB8 File Offset: 0x0018EEB8
	public BotHitAffectClass(BotOwner owner)
	{
		this.BotOwner_0 = owner;
	}

	// Token: 0x06002717 RID: 10007 RVA: 0x00190CDD File Offset: 0x0018EEDD
	public Vector3 Affect(Vector3 dir)
	{
		if (this.Bool_0)
		{
			this.method_0();
			return dir.RotateAroundPivot(Vector3.zero, this.Vector3_0 * this.Float_0);
		}
		return dir;
	}

	// Token: 0x06002718 RID: 10008 RVA: 0x0030F588 File Offset: 0x0030D788
	public void DoAffection()
	{
		float x = (float)GClass856.RandomSing() * GClass856.Random(this.BotOwner_0.Settings.FileSettings.Aiming.BASE_HIT_AFFECTION_MIN_ANG, this.BotOwner_0.Settings.FileSettings.Aiming.BASE_HIT_AFFECTION_MAX_ANG);
		float y = (float)GClass856.RandomSing() * GClass856.Random(this.BotOwner_0.Settings.FileSettings.Aiming.BASE_HIT_AFFECTION_MIN_ANG, this.BotOwner_0.Settings.FileSettings.Aiming.BASE_HIT_AFFECTION_MAX_ANG);
		float z = (float)GClass856.RandomSing() * GClass856.Random(this.BotOwner_0.Settings.FileSettings.Aiming.BASE_HIT_AFFECTION_MIN_ANG, this.BotOwner_0.Settings.FileSettings.Aiming.BASE_HIT_AFFECTION_MAX_ANG);
		this.Vector3_0 = new Vector3(x, y, z);
		this.Bool_0 = true;
		this.Float_1 = this.BotOwner_0.Settings.FileSettings.Aiming.BASE_HIT_AFFECTION_DELAY_SEC;
		this.Float_2 = Time.time + this.Float_1 * GClass856.Random(0.8f, 1.2f);
	}

	// Token: 0x06002719 RID: 10009 RVA: 0x0030F6B0 File Offset: 0x0030D8B0
	public void method_0()
	{
		if (this.Bool_0)
		{
			float num = this.Float_2 - Time.time;
			if (num < 0f)
			{
				this.Bool_0 = false;
				return;
			}
			this.Float_0 = num / this.Float_1;
		}
	}

	// Token: 0x04001B2F RID: 6959
	[NonSerialized]
	public Vector3 Vector3_0 = Vector3.zero;

	// Token: 0x04001B30 RID: 6960
	[NonSerialized]
	public float Float_0;

	// Token: 0x04001B31 RID: 6961
	[NonSerialized]
	public float Float_1 = 1f;

	// Token: 0x04001B32 RID: 6962
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04001B33 RID: 6963
	[NonSerialized]
	public float Float_2;

	// Token: 0x04001B34 RID: 6964
	[NonSerialized]
	public BotOwner BotOwner_0;
}
