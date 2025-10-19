using System;
using UnityEngine;

// Token: 0x0200090F RID: 2319
public class Trigger : MonoBehaviour
{
	// Token: 0x17000AF8 RID: 2808
	// (get) Token: 0x06004AFA RID: 19194 RVA: 0x001A9A7D File Offset: 0x001A7C7D
	public float Single_0
	{
		get
		{
			return this._impactForceThreshold * this._impactForceThreshold;
		}
	}

	// Token: 0x06004AFB RID: 19195 RVA: 0x003ABD4C File Offset: 0x003A9F4C
	public void TriggerDestruction(Vector3 triggerPosition, float magnitude)
	{
		BoxFracture[] components = base.gameObject.GetComponents<BoxFracture>();
		for (int i = 0; i < components.Length; i++)
		{
			components[i].Destroy(triggerPosition, magnitude);
		}
	}

	// Token: 0x06004AFC RID: 19196 RVA: 0x003ABD80 File Offset: 0x003A9F80
	public void OnCollisionEnter(Collision c)
	{
		float sqrMagnitude = c.relativeVelocity.sqrMagnitude;
		if (sqrMagnitude < this.Single_0)
		{
			return;
		}
		this.TriggerDestruction(c.contacts[0].point, sqrMagnitude * 0.1f / this.Single_0);
	}

	// Token: 0x04004182 RID: 16770
	[SerializeField]
	private float _impactForceThreshold;
}
