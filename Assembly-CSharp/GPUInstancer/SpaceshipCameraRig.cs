using System;
using UnityEngine;

namespace GPUInstancer
{
	// Token: 0x02000C3D RID: 3133
	public class SpaceshipCameraRig : MonoBehaviour
	{
		// Token: 0x060060F6 RID: 24822 RVA: 0x001B8BAF File Offset: 0x001B6DAF
		public void Start()
		{
			if (this.m_Target == null)
			{
				return;
			}
			this.rigidbody_0 = this.m_Target.GetComponent<Rigidbody>();
		}

		// Token: 0x060060F7 RID: 24823 RVA: 0x001B8BD1 File Offset: 0x001B6DD1
		public void FixedUpdate()
		{
			this.method_0(Time.deltaTime);
		}

		// Token: 0x060060F8 RID: 24824 RVA: 0x004046AC File Offset: 0x004028AC
		public void method_0(float deltaTime)
		{
			if (deltaTime > 0f && !(this.m_Target == null))
			{
				Vector3 vector = this.m_Target.forward;
				Vector3 up = this.m_Target.up;
				if (this.m_FollowVelocity && Application.isPlaying)
				{
					if (this.rigidbody_0.velocity.magnitude > this.m_TargetVelocityLowerLimit)
					{
						vector = this.rigidbody_0.velocity.normalized;
						up = Vector3.up;
					}
					else
					{
						up = Vector3.up;
					}
					this.float_1 = Mathf.SmoothDamp(this.float_1, 1f, ref this.float_2, this.m_SmoothTurnTime);
				}
				else
				{
					float target = Mathf.Atan2(vector.x, vector.z) * 57.29578f;
					if (this.m_SpinTurnLimit > 0f)
					{
						float value = Mathf.Abs(Mathf.DeltaAngle(this.float_0, target)) / deltaTime;
						float num = Mathf.InverseLerp(this.m_SpinTurnLimit, this.m_SpinTurnLimit * 0.75f, value);
						float smoothTime = (this.float_1 > num) ? 0.1f : 1f;
						if (Application.isPlaying)
						{
							this.float_1 = Mathf.SmoothDamp(this.float_1, num, ref this.float_2, smoothTime);
						}
						else
						{
							this.float_1 = num;
						}
					}
					else
					{
						this.float_1 = 1f;
					}
					this.float_0 = target;
				}
				base.transform.position = Vector3.Lerp(base.transform.position, this.m_Target.position, deltaTime * this.m_MoveSpeed);
				if (!this.m_FollowTilt)
				{
					vector.y = 0f;
					if (vector.sqrMagnitude < 1E-45f)
					{
						vector = base.transform.forward;
					}
				}
				Quaternion b = Quaternion.LookRotation(vector, this.vector3_1);
				this.vector3_1 = ((this.m_RollSpeed > 0f) ? Vector3.Slerp(this.vector3_1, up, this.m_RollSpeed * deltaTime) : Vector3.up);
				base.transform.rotation = Quaternion.Lerp(base.transform.rotation, b, this.m_TurnSpeed * this.float_1 * deltaTime);
				return;
			}
		}

		// Token: 0x04005595 RID: 21909
		public Transform m_Target;

		// Token: 0x04005596 RID: 21910
		public float m_MoveSpeed = 3f;

		// Token: 0x04005597 RID: 21911
		public float m_TurnSpeed = 1f;

		// Token: 0x04005598 RID: 21912
		public float m_RollSpeed = 0.2f;

		// Token: 0x04005599 RID: 21913
		public bool m_FollowVelocity;

		// Token: 0x0400559A RID: 21914
		public bool m_FollowTilt = true;

		// Token: 0x0400559B RID: 21915
		public float m_SpinTurnLimit = 90f;

		// Token: 0x0400559C RID: 21916
		public float m_TargetVelocityLowerLimit = 4f;

		// Token: 0x0400559D RID: 21917
		public float m_SmoothTurnTime = 0.2f;

		// Token: 0x0400559E RID: 21918
		private Vector3 vector3_0;

		// Token: 0x0400559F RID: 21919
		private Rigidbody rigidbody_0;

		// Token: 0x040055A0 RID: 21920
		private float float_0;

		// Token: 0x040055A1 RID: 21921
		private float float_1;

		// Token: 0x040055A2 RID: 21922
		private float float_2;

		// Token: 0x040055A3 RID: 21923
		private Vector3 vector3_1 = Vector3.up;
	}
}
