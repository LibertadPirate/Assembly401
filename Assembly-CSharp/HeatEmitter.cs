using System;
using Comfort.Common;
using Systems.Effects;
using UnityEngine;

// Token: 0x02000899 RID: 2201
public class HeatEmitter : MonoBehaviour
{
	// Token: 0x060047B9 RID: 18361 RVA: 0x001A78CD File Offset: 0x001A5ACD
	public void Start()
	{
		this.vector3_0 = base.transform.position;
	}

	// Token: 0x060047BA RID: 18362 RVA: 0x00392FDC File Offset: 0x003911DC
	public void Emit()
	{
		if (!EFTHardSettings.Instance.HEAT_EMITTER_ENABLED)
		{
			return;
		}
		float num = this.CountByHeat.Evaluate(this._heat);
		if (num <= 0f)
		{
			return;
		}
		float num2 = 1f / num;
		this.float_0 = ((this.float_0 == 0f) ? Time.deltaTime : this.float_0);
		Vector3 a = base.transform.position - this.vector3_0;
		while (this.float_0 + num2 < Time.time)
		{
			float num3 = this.LifeTimeByHeat.Evaluate(this._heat);
			int num4 = 0;
			while ((float)num4 < num)
			{
				Vector3 position = new Vector3(UnityEngine.Random.Range(-this.Bounds.x, this.Bounds.x), UnityEngine.Random.Range(-this.Bounds.y, this.Bounds.y), UnityEngine.Random.Range(-this.Bounds.z, this.Bounds.z)) / 2f + this.Center;
				position = base.transform.TransformPoint(position);
				Singleton<Effects>.Instance.MuzzleEffect.Heat.Emit(new ParticleSystem.EmitParams
				{
					position = position,
					velocity = a * this.VelocityFactor,
					startSize = UnityEngine.Random.Range(this.Size.x, this.Size.y),
					startLifetime = num3 + UnityEngine.Random.Range(this.LifetimeDelta.x, this.LifetimeDelta.y),
					startColor = Color.white
				}, 1);
				num4++;
			}
			this.float_0 += num2;
		}
	}

	// Token: 0x060047BB RID: 18363 RVA: 0x001A78E0 File Offset: 0x001A5AE0
	public void LateUpdate()
	{
		this.Emit();
		if (this._heat > 0f)
		{
			this._heat -= this.IrradiationRate * Time.deltaTime;
		}
		this.vector3_0 = base.transform.position;
	}

	// Token: 0x060047BC RID: 18364 RVA: 0x001A791F File Offset: 0x001A5B1F
	public void OnShot()
	{
		this._heat = Mathf.Clamp01(this._heat + this.HeatIncreasePerShot);
	}

	// Token: 0x060047BD RID: 18365 RVA: 0x001A7939 File Offset: 0x001A5B39
	public void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.yellow;
		Gizmos.DrawWireCube(base.transform.position + base.transform.localRotation * this.Center, this.Bounds);
	}

	// Token: 0x04003CEF RID: 15599
	public Vector3 Bounds = new Vector3(1f, 1f, 1f);

	// Token: 0x04003CF0 RID: 15600
	public Vector3 Center;

	// Token: 0x04003CF1 RID: 15601
	[GAttribute6(0f, 3f, -1f)]
	public Vector2 LifetimeDelta = new Vector2(1f, 2f);

	// Token: 0x04003CF2 RID: 15602
	[GAttribute6(0.01f, 1f, -1f)]
	public Vector2 Size = new Vector2(1f, 2f);

	// Token: 0x04003CF3 RID: 15603
	public float IrradiationRate = 0.016f;

	// Token: 0x04003CF4 RID: 15604
	public float HeatIncreasePerShot = 0.006f;

	// Token: 0x04003CF5 RID: 15605
	public AnimationCurve CountByHeat = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 10f),
		new Keyframe(1f, 10f)
	});

	// Token: 0x04003CF6 RID: 15606
	public AnimationCurve LifeTimeByHeat = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0.15f),
		new Keyframe(1f, 0.3f)
	});

	// Token: 0x04003CF7 RID: 15607
	public float _heat = 1f;

	// Token: 0x04003CF8 RID: 15608
	private float float_0;

	// Token: 0x04003CF9 RID: 15609
	private Vector3 vector3_0;

	// Token: 0x04003CFA RID: 15610
	public float VelocityFactor = 10f;
}
