using System;
using System.Collections;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.MovingPlatforms;
using UnityEngine;

// Token: 0x02000619 RID: 1561
public class SmokeGrenade : Grenade, MovingPlatform.GInterface459
{
	// Token: 0x17000865 RID: 2149
	// (get) Token: 0x06003428 RID: 13352 RVA: 0x00199648 File Offset: 0x00197848
	public float EmitTime
	{
		get
		{
			return this.float_9;
		}
	}

	// Token: 0x17000866 RID: 2150
	// (get) Token: 0x06003429 RID: 13353 RVA: 0x00199650 File Offset: 0x00197850
	public SmokeGrenadeSettings SmokeGrenadeSettings_0
	{
		get
		{
			return this._grenadeSettings as SmokeGrenadeSettings;
		}
	}

	// Token: 0x17000867 RID: 2151
	// (get) Token: 0x0600342A RID: 13354 RVA: 0x0019965D File Offset: 0x0019785D
	public SphereCollider Area
	{
		get
		{
			return this.SmokeGrenadeSettings_0._emissionArea;
		}
	}

	// Token: 0x17000868 RID: 2152
	// (get) Token: 0x0600342B RID: 13355 RVA: 0x0019966A File Offset: 0x0019786A
	public float Radius
	{
		get
		{
			return this.float_8;
		}
	}

	// Token: 0x17000869 RID: 2153
	// (get) Token: 0x0600342C RID: 13356 RVA: 0x00199672 File Offset: 0x00197872
	// (set) Token: 0x0600342D RID: 13357 RVA: 0x0019967A File Offset: 0x0019787A
	public MovingPlatform Platform { get; set; }

	// Token: 0x1700086A RID: 2154
	// (get) Token: 0x0600342E RID: 13358 RVA: 0x0033E5B4 File Offset: 0x0033C7B4
	public SmokeGrenadeDataPacketStruct NetworkData
	{
		get
		{
			return new SmokeGrenadeDataPacketStruct
			{
				PlatformId = ((this.Platform == null) ? -1 : ((short)Array.IndexOf<MovingPlatform>(Singleton<GameWorld>.Instance.Platforms, this.Platform))),
				Position = ((this.Platform == null) ? base.transform.position : base.transform.localPosition),
				Template = base.WeaponSource.TemplateId,
				Id = base.WeaponSource.Id,
				Time = (int)(Time.time - this.float_7),
				Orientation = ((this.Platform == null) ? base.transform.rotation : base.transform.localRotation)
			};
		}
	}

	// Token: 0x1700086B RID: 2155
	// (get) Token: 0x0600342F RID: 13359 RVA: 0x00199683 File Offset: 0x00197883
	public Vector3 Vector3_0
	{
		get
		{
			return base.transform.position;
		}
	}

	// Token: 0x1700086C RID: 2156
	// (get) Token: 0x06003430 RID: 13360 RVA: 0x0033E690 File Offset: 0x0033C890
	public float LifeTime
	{
		get
		{
			Keyframe keyframe = this.SmokeGrenadeSettings_0._sizeOverTime[this.SmokeGrenadeSettings_0._sizeOverTime.length - 1];
			return this.EmitTime * keyframe.time;
		}
	}

	// Token: 0x06003431 RID: 13361 RVA: 0x0033E6D0 File Offset: 0x0033C8D0
	public override void Init(GrenadeSettings settings, string profileId, ThrowWeapItemClass throwWeap, float timeSpent, ISharedBallisticsCalculator calculator, bool isBeingPlanted)
	{
		this.float_9 = throwWeap.EmitTime;
		if (this.float_9 <= 0f)
		{
			Debug.LogError(throwWeap.ShortName.Localized(null) + " has 0 EmitTime. Update parameters or download templates. Set to 30");
			this.float_9 = 30f;
		}
		this.float_9 -= timeSpent;
		base.Init(settings, profileId, throwWeap, timeSpent, calculator, isBeingPlanted);
		this.StartEmissionBehaviour();
		base.VelocityBelowThreshold += this.RemoveRigidBodyOnVelocityDrop;
		this.StartBehaviourTimer(60f, new Action(this.RemoveRigidbody));
	}

	// Token: 0x06003432 RID: 13362 RVA: 0x0033E76C File Offset: 0x0033C96C
	public void method_7()
	{
		for (int i = 0; i < this.SmokeGrenadeSettings_0._sizeOverTime.length; i++)
		{
			Keyframe keyframe = this.SmokeGrenadeSettings_0._sizeOverTime[i];
			if (keyframe.value > this.float_8)
			{
				this.float_8 = keyframe.value;
			}
		}
	}

	// Token: 0x06003433 RID: 13363 RVA: 0x00199690 File Offset: 0x00197890
	public void SetEmission(float time)
	{
		this.method_7();
		this.float_7 = time;
	}

	// Token: 0x06003434 RID: 13364 RVA: 0x0033E7C4 File Offset: 0x0033C9C4
	[ContextMenu("Update Emission Area")]
	public void UpdateEmissionArea(float normalTime)
	{
		float num = Mathf.Clamp01(this.SmokeGrenadeSettings_0._sizeOverTime.Evaluate(normalTime));
		bool flag = num > 0.1f;
		this.SmokeGrenadeSettings_0._emissionArea.gameObject.SetActive(flag);
		this.SmokeGrenadeSettings_0._emissionArea.transform.parent = (flag ? null : base.transform);
		float d = (normalTime < 0.5f) ? Mathf.Lerp(this.SmokeGrenadeSettings_0._areaStartPosNorm, 1f, num) : 1f;
		if (flag)
		{
			this.SmokeGrenadeSettings_0._emissionArea.transform.position = base.transform.position + base.transform.rotation * this.SmokeGrenadeSettings_0._pivot * d;
			this.SmokeGrenadeSettings_0._emissionArea.transform.localScale = this.vector3_3 * (this.SmokeGrenadeSettings_0._initialRadius * num * this.SmokeGrenadeSettings_0._radiusMultiplier);
			this.SmokeGrenadeSettings_0._emissionArea.transform.rotation = Quaternion.identity;
		}
	}

	// Token: 0x06003435 RID: 13365 RVA: 0x0019969F File Offset: 0x0019789F
	public override void OnExplosion()
	{
		this.SetEmission(Time.time);
		base.StartCoroutine(this.EmissionAreaHandler(2f));
		base.StartCoroutine(this.DelayForEmitEvent(3f));
	}

	// Token: 0x06003436 RID: 13366 RVA: 0x0033E8F0 File Offset: 0x0033CAF0
	public override void SetThrowForce(Vector3 force)
	{
		base.SetThrowForce(force);
		this.Rigidbody.AddTorque(this.SmokeGrenadeSettings_0._torque + this.SmokeGrenadeSettings_0._torque * UnityEngine.Random.Range(-this.SmokeGrenadeSettings_0._torqueDelta, this.SmokeGrenadeSettings_0._torqueDelta), ForceMode.Acceleration);
	}

	// Token: 0x06003437 RID: 13367 RVA: 0x001996D0 File Offset: 0x001978D0
	public void StartEmissionBehaviour()
	{
		this.StartBehaviourTimer(this.EmitTime, new Action(this.InvokeEmissionEndEvent));
	}

	// Token: 0x06003438 RID: 13368 RVA: 0x001996EB File Offset: 0x001978EB
	public virtual void RemoveRigidBodyOnVelocityDrop(Throwable grenade)
	{
		this.RemoveRigidbody();
	}

	// Token: 0x06003439 RID: 13369 RVA: 0x0033E94C File Offset: 0x0033CB4C
	public void RemoveRigidbody()
	{
		if (this.Rigidbody != null)
		{
			UnityEngine.Object.Destroy(this.Rigidbody);
			this.Rigidbody = null;
		}
		if (this.Platform == null)
		{
			Singleton<GameWorld>.Instance.BoardIfOnPlatform(this, base.transform.position);
		}
	}

	// Token: 0x0600343A RID: 13370 RVA: 0x001996F3 File Offset: 0x001978F3
	[ContextMenu("EmissionEnd")]
	public void InvokeEmissionEndEvent()
	{
		if (this.EmissionEnd != null)
		{
			this.EmissionEnd(this);
		}
	}

	// Token: 0x0600343B RID: 13371 RVA: 0x00199709 File Offset: 0x00197909
	public IEnumerator DelayForEmitEvent(float time)
	{
		SmokeGrenade.Class427 @class = new SmokeGrenade.Class427(0);
		@class.smokeGrenade_0 = this;
		@class.time = time;
		return @class;
	}

	// Token: 0x0600343C RID: 13372 RVA: 0x0019971F File Offset: 0x0019791F
	public IEnumerator EmissionAreaHandler(float rate)
	{
		SmokeGrenade.Class428 @class = new SmokeGrenade.Class428(0);
		@class.smokeGrenade_0 = this;
		@class.rate = rate;
		return @class;
	}

	// Token: 0x0600343D RID: 13373 RVA: 0x00199735 File Offset: 0x00197935
	public void Board(MovingPlatform platform)
	{
		this.Platform = platform;
		base.transform.parent = platform.transform;
	}

	// Token: 0x0600343E RID: 13374 RVA: 0x0019974F File Offset: 0x0019794F
	public void GetOff(MovingPlatform platform)
	{
		if (this.Platform != platform)
		{
			return;
		}
		this.Platform = null;
		base.transform.parent = null;
	}

	// Token: 0x04002873 RID: 10355
	private float float_7;

	// Token: 0x04002874 RID: 10356
	private float float_8;

	// Token: 0x04002875 RID: 10357
	private float float_9;

	// Token: 0x04002876 RID: 10358
	private Vector3 vector3_3 = new Vector3(1f, 1f, 1f);

	// Token: 0x04002877 RID: 10359
	public Action<Grenade> EmissionEnd;

	// Token: 0x04002878 RID: 10360
	private const float float_10 = 60f;

	// Token: 0x04002879 RID: 10361
	[CompilerGenerated]
	private MovingPlatform movingPlatform_0;
}
