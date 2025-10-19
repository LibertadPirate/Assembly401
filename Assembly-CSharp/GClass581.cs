using System;
using EFT;
using UnityEngine;

// Token: 0x0200046D RID: 1133
public class GClass581
{
	// Token: 0x17000609 RID: 1545
	// (get) Token: 0x06002520 RID: 9504 RVA: 0x0030BC68 File Offset: 0x00309E68
	public Vector3 DangerPoint
	{
		get
		{
			if (!(this.Grenade != null) || !(this.Grenade.gameObject != null))
			{
				this.Bool_0 = true;
				return this.Vector3_0;
			}
			int beware_TYPE = this.BotOwner_0.Settings.FileSettings.Grenade.BEWARE_TYPE;
			if (beware_TYPE == 2)
			{
				return this.Grenade.transform.position;
			}
			if (beware_TYPE != 3)
			{
				return (this.Vector3_0 + this.Grenade.transform.position) / 2f;
			}
			return this.Vector3_0;
		}
	}

	// Token: 0x06002521 RID: 9505 RVA: 0x0030BD04 File Offset: 0x00309F04
	public GClass581(Vector3 point, Grenade grenade, BotOwner owner, float startDelay)
	{
		this.BotOwner_0 = owner;
		this.Grenade = grenade;
		grenade.DestroyEvent += this.method_0;
		this.Vector3_0 = point;
		this.StartTime = Time.time + startDelay;
		this.EndTime = Time.time + LocalBotSettingsProviderClass.Core.DELTA_GRENADE_END_TIME;
	}

	// Token: 0x06002522 RID: 9506 RVA: 0x0018F8FC File Offset: 0x0018DAFC
	public bool ShallDestroy()
	{
		if (this.Bool_0)
		{
			this.method_1();
			return true;
		}
		if (Time.time > this.EndTime)
		{
			this.method_1();
			return true;
		}
		if (this.Grenade == null)
		{
			this.method_1();
			return true;
		}
		return false;
	}

	// Token: 0x06002523 RID: 9507 RVA: 0x0030BD64 File Offset: 0x00309F64
	public bool ShallRunAway()
	{
		return this.IsActive() && (this.BotOwner_0.Transform.position - this.DangerPoint).sqrMagnitude < LocalBotSettingsProviderClass.Core.DELTA_GRENADE_SAFE_DIST_SQRT;
	}

	// Token: 0x06002524 RID: 9508 RVA: 0x0018F93A File Offset: 0x0018DB3A
	public bool IsActive()
	{
		return Time.time > this.StartTime;
	}

	// Token: 0x06002525 RID: 9509 RVA: 0x0018F949 File Offset: 0x0018DB49
	public void method_0(Throwable arg3)
	{
		arg3.DestroyEvent -= this.method_0;
		this.Bool_0 = true;
		if (!(this.Grenade != null) || !(this.Grenade is SmokeGrenade))
		{
			this.Grenade = null;
		}
	}

	// Token: 0x06002526 RID: 9510 RVA: 0x0030BDAC File Offset: 0x00309FAC
	public bool IsCoverSafe(Vector3 posOnFloor)
	{
		if (this.Float_0 > Time.time)
		{
			return this.Bool_1;
		}
		this.Float_0 = Time.time + 2f;
		Vector3 direction = posOnFloor + Vector3.up - this.DangerPoint;
		float magnitude = direction.magnitude;
		Ray ray = new Ray(this.DangerPoint, direction);
		RaycastHit raycastHit;
		this.Bool_1 = Physics.Raycast(ray, out raycastHit, magnitude, LayerMaskClass.HighPolyWithTerrainMask);
		return this.Bool_1;
	}

	// Token: 0x06002527 RID: 9511 RVA: 0x0018F986 File Offset: 0x0018DB86
	public void method_1()
	{
		if (this.Grenade != null)
		{
			this.Grenade.DestroyEvent -= this.method_0;
		}
	}

	// Token: 0x04001A3F RID: 6719
	public Grenade Grenade;

	// Token: 0x04001A40 RID: 6720
	public float StartTime;

	// Token: 0x04001A41 RID: 6721
	public float EndTime;

	// Token: 0x04001A42 RID: 6722
	[NonSerialized]
	public float Float_0;

	// Token: 0x04001A43 RID: 6723
	public bool SafePlaceFound;

	// Token: 0x04001A44 RID: 6724
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x04001A45 RID: 6725
	[NonSerialized]
	public BotOwner BotOwner_0;

	// Token: 0x04001A46 RID: 6726
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04001A47 RID: 6727
	[NonSerialized]
	public bool Bool_1;
}
