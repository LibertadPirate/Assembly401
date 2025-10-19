using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EFT.Vehicle
{
	// Token: 0x02001B67 RID: 7015
	public class BTRTurretServer : MonoBehaviour
	{
		// Token: 0x17002464 RID: 9316
		// (get) Token: 0x0600D529 RID: 54569 RVA: 0x0020510B File Offset: 0x0020330B
		// (set) Token: 0x0600D52A RID: 54570 RVA: 0x00205113 File Offset: 0x00203313
		public bool IsCanShoot { get; set; }

		// Token: 0x17002465 RID: 9317
		// (get) Token: 0x0600D52B RID: 54571 RVA: 0x0020511C File Offset: 0x0020331C
		// (set) Token: 0x0600D52C RID: 54572 RVA: 0x00205124 File Offset: 0x00203324
		public float MachineGunAngleToTarget { get; set; }

		// Token: 0x0600D52D RID: 54573 RVA: 0x0020512D File Offset: 0x0020332D
		public void Start()
		{
			this.defaultAimingPosition = this.targetTransform.localPosition;
		}

		// Token: 0x0600D52E RID: 54574 RVA: 0x00205140 File Offset: 0x00203340
		public void FixedUpdate()
		{
			this.method_3();
			this.method_4();
			this.method_0();
			this.method_1();
		}

		// Token: 0x0600D52F RID: 54575 RVA: 0x0020515A File Offset: 0x0020335A
		public void DisableAiming()
		{
			this.targetPosition = Vector3.zero;
			this.targetTransform = this.defaultTargetTransform;
		}

		// Token: 0x0600D530 RID: 54576 RVA: 0x00205173 File Offset: 0x00203373
		public void EnableAimingPosition(Vector3 position)
		{
			this.targetPosition = position;
			this.targetTransform = null;
		}

		// Token: 0x0600D531 RID: 54577 RVA: 0x00205183 File Offset: 0x00203383
		public void EnableAimingObject(Transform targetObject)
		{
			this.targetTransform = targetObject;
			this.targetPosition = Vector3.zero;
		}

		// Token: 0x0600D532 RID: 54578 RVA: 0x00574484 File Offset: 0x00572684
		public bool CheckPositionInAimingZone(Vector3 position)
		{
			Vector3 eulerAngles = this.gunsBlockRoot.eulerAngles;
			this.gunsBlockRoot.LookAt(position);
			bool result = this.method_9(this.gunsBlockRoot.eulerAngles.x);
			this.gunsBlockRoot.eulerAngles = eulerAngles;
			return result;
		}

		// Token: 0x0600D533 RID: 54579 RVA: 0x005744CC File Offset: 0x005726CC
		public void method_0()
		{
			Vector3 a = this.method_7();
			float machineGunAngleToTarget = Vector3.Angle(this.machineGunRoot.forward, (a - this.machineGunRoot.position).normalized);
			this.MachineGunAngleToTarget = machineGunAngleToTarget;
		}

		// Token: 0x0600D534 RID: 54580 RVA: 0x00574514 File Offset: 0x00572714
		public void method_1()
		{
			bool flag = this.targetTransform != null;
			bool flag2 = this.method_2();
			bool flag3 = this.targetPosition != Vector3.zero && this.targetPosition != this.defaultAimingPosition;
			this.IsCanShoot = ((flag || flag3) && flag2);
		}

		// Token: 0x0600D535 RID: 54581 RVA: 0x00574568 File Offset: 0x00572768
		public bool method_2()
		{
			if (this.targetPosition != Vector3.zero && this.targetPosition.SqrDistance(base.transform.position) > 100f)
			{
				return !this.bool_3 || (this.bool_3 && Mathf.Abs(this.float_1) < 1.5f);
			}
			return !this.bool_3;
		}

		// Token: 0x0600D536 RID: 54582 RVA: 0x005745D4 File Offset: 0x005727D4
		public void method_3()
		{
			Vector3 a = this.method_7();
			a.y = this.machineGunRoot.position.y;
			Vector3 vector = a - this.machineGunRoot.position;
			float num = Vector3.Dot(this.machineGunRoot.right.normalized, vector.normalized);
			if (num < -0.02f)
			{
				this.method_6(false);
				return;
			}
			if (num > 0.02f)
			{
				this.method_6(true);
				return;
			}
			if (num > -0.02f && num < 0.02f)
			{
				Vector3 forward = this.machineGunRoot.forward;
				forward.y = 0f;
				a.y = base.transform.position.y;
				Vector3 position = this.machineGunRoot.position;
				position.y = base.transform.position.y;
				Vector3 normalized = (a - position).normalized;
				float num2 = Vector3.Angle(forward, normalized);
				Vector3 eulerAngles = base.transform.eulerAngles;
				if (num2 > 90f)
				{
					return;
				}
				if (this.bool_1)
				{
					eulerAngles.y += num2;
				}
				else
				{
					eulerAngles.y -= num2;
				}
				base.transform.eulerAngles = eulerAngles;
			}
		}

		// Token: 0x0600D537 RID: 54583 RVA: 0x00574720 File Offset: 0x00572920
		public void method_4()
		{
			Vector3 localEulerAngles = this.gunsBlockRoot.localEulerAngles;
			Vector3 a = this.method_7();
			Vector3 forward = this.machineGunRoot.forward;
			Vector3 normalized = (a - this.machineGunRoot.position).normalized;
			forward.y = normalized.y;
			float num = Vector3.Dot(this.machineGunRoot.up, forward.normalized);
			num = Mathf.Clamp(num, -1f, 1f);
			if (num < -0.02f)
			{
				this.method_5(true);
			}
			else if (num > 0.02f)
			{
				this.method_5(false);
			}
			else if (num > -0.02f && num < 0.02f)
			{
				float num2 = Vector3.Angle(this.machineGunRoot.forward, forward.normalized);
				Vector3 localEulerAngles2 = this.gunsBlockRoot.localEulerAngles;
				if (this.bool_2)
				{
					localEulerAngles2.x += num2;
				}
				else
				{
					localEulerAngles2.x -= num2;
				}
				this.gunsBlockRoot.localEulerAngles = localEulerAngles2;
			}
			this.bool_3 = this.method_9(this.gunsBlockRoot.localEulerAngles.x);
			if (this.bool_3)
			{
				this.float_1 = this.method_8(this.gunsBlockRoot.localEulerAngles.x);
				Vector3 localEulerAngles3 = this.gunsBlockRoot.localEulerAngles;
				if (this.bool_2)
				{
					localEulerAngles3.x = this.verticalRotateLimits.x;
				}
				else
				{
					localEulerAngles3.x = this.verticalRotateLimits.y;
				}
				this.gunsBlockRoot.localEulerAngles = localEulerAngles3;
			}
		}

		// Token: 0x0600D538 RID: 54584 RVA: 0x005748AC File Offset: 0x00572AAC
		public void method_5(bool rotateUp)
		{
			this.bool_2 = rotateUp;
			Vector3 localEulerAngles = this.gunsBlockRoot.transform.localEulerAngles;
			Vector3 localEulerAngles2 = default(Vector3);
			if (rotateUp)
			{
				localEulerAngles2 = new Vector3(localEulerAngles.x + this.verticalRotateSpeed * Time.fixedDeltaTime, localEulerAngles.y, localEulerAngles.z);
				this.gunsBlockRoot.transform.localEulerAngles = localEulerAngles2;
				return;
			}
			localEulerAngles2 = new Vector3(localEulerAngles.x + this.verticalRotateSpeed * Time.fixedDeltaTime * -1f, localEulerAngles.y, localEulerAngles.z);
			this.gunsBlockRoot.transform.localEulerAngles = localEulerAngles2;
		}

		// Token: 0x0600D539 RID: 54585 RVA: 0x00574954 File Offset: 0x00572B54
		public void method_6(bool rotateRight)
		{
			this.bool_1 = rotateRight;
			Vector3 eulerAngles = base.transform.eulerAngles;
			Vector3 eulerAngles2 = default(Vector3);
			if (rotateRight)
			{
				eulerAngles2 = new Vector3(eulerAngles.x, eulerAngles.y + this.horizontalRotateSpeed * Time.fixedDeltaTime, eulerAngles.z);
				base.transform.eulerAngles = eulerAngles2;
				return;
			}
			eulerAngles2 = new Vector3(eulerAngles.x, eulerAngles.y + this.horizontalRotateSpeed * Time.fixedDeltaTime * -1f, eulerAngles.z);
			base.transform.eulerAngles = eulerAngles2;
		}

		// Token: 0x0600D53A RID: 54586 RVA: 0x005749EC File Offset: 0x00572BEC
		public Vector3 method_7()
		{
			Vector3 result = Vector3.zero;
			if (this.targetTransform != null && this.targetPosition == Vector3.zero)
			{
				result = this.targetTransform.position;
			}
			else if (this.targetTransform == null && this.targetPosition == Vector3.zero)
			{
				this.targetTransform = this.defaultTargetTransform;
			}
			else if (this.targetPosition != Vector3.zero)
			{
				result = this.targetPosition;
			}
			return result;
		}

		// Token: 0x0600D53B RID: 54587 RVA: 0x00205197 File Offset: 0x00203397
		public float method_8(float value)
		{
			if (value > this.verticalRotateLimits.x)
			{
				return this.verticalRotateLimits.x - value;
			}
			return value - this.verticalRotateLimits.x;
		}

		// Token: 0x0600D53C RID: 54588 RVA: 0x002051C2 File Offset: 0x002033C2
		public bool method_9(float value)
		{
			return value > this.verticalRotateLimits.x && value < this.verticalRotateLimits.y;
		}

		// Token: 0x0400A481 RID: 42113
		[CompilerGenerated]
		private bool bool_0;

		// Token: 0x0400A482 RID: 42114
		[CompilerGenerated]
		private float float_0;

		// Token: 0x0400A483 RID: 42115
		public Transform gunsBlockRoot;

		// Token: 0x0400A484 RID: 42116
		public Transform machineGunRoot;

		// Token: 0x0400A485 RID: 42117
		public Transform machineGunLaunchPoint;

		// Token: 0x0400A486 RID: 42118
		public Transform targetTransform;

		// Token: 0x0400A487 RID: 42119
		public float horizontalRotateSpeed = 0.5f;

		// Token: 0x0400A488 RID: 42120
		public float verticalRotateSpeed = 0.5f;

		// Token: 0x0400A489 RID: 42121
		public Vector3 defaultAimingPosition;

		// Token: 0x0400A48A RID: 42122
		public Vector3 targetPosition;

		// Token: 0x0400A48B RID: 42123
		public Vector2 verticalRotateLimits = new Vector2(10f, -50f);

		// Token: 0x0400A48C RID: 42124
		private bool bool_1;

		// Token: 0x0400A48D RID: 42125
		private bool bool_2;

		// Token: 0x0400A48E RID: 42126
		private bool bool_3;

		// Token: 0x0400A48F RID: 42127
		private float float_1;

		// Token: 0x0400A490 RID: 42128
		[SerializeField]
		private Transform defaultTargetTransform;

		// Token: 0x0400A491 RID: 42129
		private const float float_2 = 0.02f;

		// Token: 0x0400A492 RID: 42130
		private const float float_3 = 0.02f;

		// Token: 0x0400A493 RID: 42131
		private const float float_4 = 100f;

		// Token: 0x0400A494 RID: 42132
		private const float float_5 = 1.5f;
	}
}
