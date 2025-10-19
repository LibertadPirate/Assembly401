using System;
using UnityEngine;

// Token: 0x020005B6 RID: 1462
[ExecuteInEditMode]
public class EasySuspension : MonoBehaviour
{
	// Token: 0x06002FE0 RID: 12256 RVA: 0x00196568 File Offset: 0x00194768
	public void SetRigidbody(Rigidbody rigidbody)
	{
		this.rigidbody_0 = rigidbody;
	}

	// Token: 0x06002FE1 RID: 12257 RVA: 0x00331EA8 File Offset: 0x003300A8
	public void Update()
	{
		if (this.rigidbody_0 == null)
		{
			return;
		}
		foreach (WheelCollider wheelCollider in base.GetComponentsInChildren<WheelCollider>())
		{
			JointSpring suspensionSpring = wheelCollider.suspensionSpring;
			float num = Mathf.Sqrt(wheelCollider.sprungMass);
			suspensionSpring.spring = num * this.naturalFrequency * num * this.naturalFrequency;
			suspensionSpring.damper = 2f * this.dampingRatio * Mathf.Sqrt(suspensionSpring.spring * wheelCollider.sprungMass);
			wheelCollider.suspensionSpring = suspensionSpring;
			Vector3 vector = base.transform.InverseTransformPoint(wheelCollider.transform.position);
			float num2 = this.rigidbody_0.centerOfMass.y - vector.y + wheelCollider.radius;
			wheelCollider.forceAppPointDistance = num2 - this.forceShift;
			if (suspensionSpring.targetPosition > 0f && this.setSuspensionDistance)
			{
				wheelCollider.suspensionDistance = wheelCollider.sprungMass * Physics.gravity.magnitude / (suspensionSpring.targetPosition * suspensionSpring.spring);
			}
		}
	}

	// Token: 0x040025C4 RID: 9668
	[Range(0.1f, 20f)]
	[Tooltip("Natural frequency of the suspension springs. Describes bounciness of the suspension.")]
	public float naturalFrequency = 10f;

	// Token: 0x040025C5 RID: 9669
	[Range(0f, 3f)]
	[Tooltip("Damping ratio of the suspension springs. Describes how fast the spring returns back after a bounce. ")]
	public float dampingRatio = 0.8f;

	// Token: 0x040025C6 RID: 9670
	[Range(-1f, 1f)]
	[Tooltip("The distance along the Y axis the suspension forces application point is offset below the center of mass")]
	public float forceShift = 0.03f;

	// Token: 0x040025C7 RID: 9671
	[Tooltip("Adjust the length of the suspension springs according to the natural frequency and damping ratio. When off, can cause unrealistic suspension bounce.")]
	public bool setSuspensionDistance = true;

	// Token: 0x040025C8 RID: 9672
	private Rigidbody rigidbody_0;
}
