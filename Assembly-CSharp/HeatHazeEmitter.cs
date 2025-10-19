using System;
using System.Collections;
using UnityEngine;

// Token: 0x0200089A RID: 2202
public class HeatHazeEmitter : MonoBehaviour
{
	// Token: 0x060047BF RID: 18367 RVA: 0x003932B0 File Offset: 0x003914B0
	public void OnShot(GInterface50 emitter)
	{
		if (!EFTHardSettings.Instance.HEAT_EMITTER_ENABLED)
		{
			return;
		}
		if (this.Count <= 0)
		{
			return;
		}
		if (UnityEngine.Random.Range(0.001f, 1f) > this.Chance)
		{
			return;
		}
		if (base.gameObject.activeInHierarchy)
		{
			base.StartCoroutine(this.method_0(emitter));
		}
	}

	// Token: 0x060047C0 RID: 18368 RVA: 0x001A7976 File Offset: 0x001A5B76
	public IEnumerator method_0(GInterface50 emitter)
	{
		HeatHazeEmitter.Class616 @class = new HeatHazeEmitter.Class616(0);
		@class.heatHazeEmitter_0 = this;
		@class.emitter = emitter;
		return @class;
	}

	// Token: 0x060047C1 RID: 18369 RVA: 0x00393308 File Offset: 0x00391508
	public void method_1(GInterface50 emitter)
	{
		float num = UnityEngine.Random.Range(this.Size.x, this.Size.y);
		for (int i = 0; i < this.Count; i++)
		{
			Vector3 vector = base.transform.rotation * Quaternion.Inverse(base.transform.localRotation) * base.transform.localPosition + UnityEngine.Random.insideUnitSphere * this.Angle;
			vector *= this.VelocityFactor;
			int num2 = UnityEngine.Random.Range(0, 90);
			Vector3 vector2 = base.transform.position;
			vector2 += vector.normalized * num * 0.5f;
			float lifetime = UnityEngine.Random.Range(this.LifetimeDelta.x, this.LifetimeDelta.y);
			emitter.Emit(vector2, (float)num2, vector, num, lifetime, Color.white);
		}
	}

	// Token: 0x060047C2 RID: 18370 RVA: 0x001A798C File Offset: 0x001A5B8C
	public void OnDrawGizmosSelected()
	{
		Gizmos.DrawWireSphere(base.transform.position, this.Size.y);
	}

	// Token: 0x04003CFB RID: 15611
	public Vector3 Bounds = new Vector3(1f, 1f, 1f);

	// Token: 0x04003CFC RID: 15612
	public Vector3 Center;

	// Token: 0x04003CFD RID: 15613
	[GAttribute6(0f, 2f, -1f)]
	public Vector2 LifetimeDelta = new Vector2(1f, 2f);

	// Token: 0x04003CFE RID: 15614
	[GAttribute6(0.01f, 1f, -1f)]
	public Vector2 Size = new Vector2(1f, 2f);

	// Token: 0x04003CFF RID: 15615
	public int Count = 5;

	// Token: 0x04003D00 RID: 15616
	public float VelocityFactor = 10f;

	// Token: 0x04003D01 RID: 15617
	public float Angle = 0.04f;

	// Token: 0x04003D02 RID: 15618
	public float DelayInSec = 0.1f;

	// Token: 0x04003D03 RID: 15619
	[HideInInspector]
	public float Chance = 1f;
}
