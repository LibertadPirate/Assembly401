using System;
using UnityEngine;

namespace EFT.Vehicle.Vehicles
{
	// Token: 0x02001B6E RID: 7022
	public class VehicleWheelsBase : MonoBehaviour
	{
		// Token: 0x0600D588 RID: 54664 RVA: 0x00575DFC File Offset: 0x00573FFC
		public void Awake()
		{
			this.transform_0 = base.transform;
			this.quaternion_0 = this.transform_0.localRotation;
			this.float_2 = this.transform_0.localPosition.y;
			this.float_3 = this.transform_0.localPosition.y;
		}

		// Token: 0x0600D589 RID: 54665 RVA: 0x002054CF File Offset: 0x002036CF
		public void Update()
		{
			if (this.bool_1)
			{
				this.method_1();
			}
		}

		// Token: 0x0600D58A RID: 54666 RVA: 0x00575E54 File Offset: 0x00574054
		public void method_0()
		{
			if (this.float_2 != 0f)
			{
				float num = this.bool_1 ? this.float_2 : this.float_3;
				float y = Mathf.Lerp(this.transform_0.localPosition.y, num + this.heightOffset, this.lerpToTargetHeight);
				Vector3 localPosition = this.transform_0.localPosition;
				localPosition.y = y;
				this.transform_0.localPosition = localPosition;
			}
		}

		// Token: 0x0600D58B RID: 54667 RVA: 0x002054DF File Offset: 0x002036DF
		public void SetWheelSettings(float diameter, float height, float offset, float heightWheelMax, float heightWheelMin, float snapToSurfaceSpeed, float checkSurfaceForWheelsTimer)
		{
			this.diameterWheel = diameter;
			this.heightWheel = height;
			this.heightOffset = offset;
			this.heightMaxPosLimit = heightWheelMax;
			this.heightMinPosLimit = heightWheelMin;
			this.lerpToTargetHeight = snapToSurfaceSpeed;
			this.snapToSurfaceTimer = checkSurfaceForWheelsTimer;
		}

		// Token: 0x0600D58C RID: 54668 RVA: 0x00575ECC File Offset: 0x005740CC
		public void RotateWheel(bool rotateOn, bool rotateForward, float vehicleSpeed, bool turnOn = false, VehicleWheelsBase linkWheel = null)
		{
			this.method_0();
			this.bool_1 = rotateOn;
			this.bool_2 = rotateForward;
			this.float_0 = vehicleSpeed;
			this.bool_0 = turnOn;
			float d = rotateForward ? 1f : -1f;
			if (this.bool_1)
			{
				this.method_4();
			}
			if (this.bool_0 && linkWheel == null)
			{
				Quaternion localRotation = this.transform_0.localRotation;
				Vector3 newDirection = (this.transform_0.position - this.vector3_0).normalized * d;
				Vector3 forward = this.transform_0.forward;
				Vector3 b = this.method_2(newDirection);
				Vector3 b2 = Vector3.Lerp(forward, b, this.lerpTurn);
				this.transform_0.LookAt(this.transform_0.position + b2);
				if (Quaternion.Angle(this.transform_0.localRotation, this.quaternion_0) > this.maxTurnAngle || vehicleSpeed < this.turnSpeedTrashHold)
				{
					this.transform_0.localRotation = localRotation;
				}
			}
			else if (this.bool_0 && linkWheel != null)
			{
				Vector3 eulerAngles = this.transform_0.eulerAngles;
				eulerAngles.y = linkWheel.transform_0.eulerAngles.y;
				this.transform_0.eulerAngles = eulerAngles;
			}
			Vector3 localEulerAngles = this.transform_0.localEulerAngles;
			localEulerAngles.z = 0f;
			localEulerAngles.x = 0f;
			this.transform_0.localEulerAngles = localEulerAngles;
			if (!rotateOn)
			{
				this.method_3();
			}
			this.vector3_0 = this.transform_0.position;
		}

		// Token: 0x0600D58D RID: 54669 RVA: 0x00576068 File Offset: 0x00574268
		public void method_1()
		{
			this.float_1 += Time.deltaTime;
			if (this.float_1 < this.snapToSurfaceTimer)
			{
				return;
			}
			this.float_1 = 0f;
			Vector3 position = this.surfaceChecker.position;
			Vector3 direction = this.surfaceChecker.up * -1f;
			if (Physics.RaycastNonAlloc(new Ray
			{
				origin = position,
				direction = direction
			}, this.raycastHit_0, 2f, EFTHardSettings.Instance.MOVEMENT_MASK) > 0)
			{
				RaycastHit raycastHit = this.raycastHit_0[0];
				float num = this.transform_0.parent.InverseTransformPoint(raycastHit.point).y + this.heightWheel;
				if (Math.Abs(this.transform_0.localPosition.y - num) < this.snapDeltaThreshold)
				{
					this.float_2 = Mathf.Clamp(num, this.heightMinPosLimit, this.heightMaxPosLimit);
				}
			}
		}

		// Token: 0x0600D58E RID: 54670 RVA: 0x0057616C File Offset: 0x0057436C
		public Vector3 method_2(Vector3 newDirection)
		{
			this.int_0++;
			if (this.int_0 == this.int_1)
			{
				this.vector3_1 = Vector3.zero;
				this.int_0 = 1;
			}
			this.vector3_1.x = this.vector3_1.x + newDirection.x;
			this.vector3_1.y = this.vector3_1.y + newDirection.y;
			this.vector3_1.z = this.vector3_1.z + newDirection.z;
			return this.vector3_1 / (float)this.int_0;
		}

		// Token: 0x0600D58F RID: 54671 RVA: 0x00205516 File Offset: 0x00203716
		public void method_3()
		{
			this.transform_0.localRotation = Quaternion.Lerp(this.transform_0.localRotation, this.quaternion_0, this.lerpTurn);
		}

		// Token: 0x0600D590 RID: 54672 RVA: 0x005761F8 File Offset: 0x005743F8
		public void method_4()
		{
			float num = this.bool_2 ? -1f : 1f;
			this.horizontalAxis.RotateAround(this.horizontalAxis.position, this.horizontalAxis.right, this.diameterWheel * this.float_0 * Time.deltaTime * num);
		}

		// Token: 0x0400A4DC RID: 42204
		public Transform surfaceChecker;

		// Token: 0x0400A4DD RID: 42205
		public Transform horizontalAxis;

		// Token: 0x0400A4DE RID: 42206
		public float diameterWheel = 1f;

		// Token: 0x0400A4DF RID: 42207
		public float maxTurnAngle = 30f;

		// Token: 0x0400A4E0 RID: 42208
		public float lerpTurn = 0.1f;

		// Token: 0x0400A4E1 RID: 42209
		public float turnSpeedTrashHold = 0.1f;

		// Token: 0x0400A4E2 RID: 42210
		public float heightWheel = 1f;

		// Token: 0x0400A4E3 RID: 42211
		public float heightMaxPosLimit = 0.8f;

		// Token: 0x0400A4E4 RID: 42212
		public float heightMinPosLimit = 0.56f;

		// Token: 0x0400A4E5 RID: 42213
		public float heightOffset = -0.08f;

		// Token: 0x0400A4E6 RID: 42214
		public float snapDeltaThreshold = 0.5f;

		// Token: 0x0400A4E7 RID: 42215
		private bool bool_0;

		// Token: 0x0400A4E8 RID: 42216
		private bool bool_1;

		// Token: 0x0400A4E9 RID: 42217
		private bool bool_2;

		// Token: 0x0400A4EA RID: 42218
		private float float_0;

		// Token: 0x0400A4EB RID: 42219
		private Vector3 vector3_0;

		// Token: 0x0400A4EC RID: 42220
		private Quaternion quaternion_0;

		// Token: 0x0400A4ED RID: 42221
		private Vector3 vector3_1;

		// Token: 0x0400A4EE RID: 42222
		private int int_0;

		// Token: 0x0400A4EF RID: 42223
		private int int_1 = 12;

		// Token: 0x0400A4F0 RID: 42224
		public float lerpToTargetHeight = 0.3f;

		// Token: 0x0400A4F1 RID: 42225
		public float snapToSurfaceTimer = 0.5f;

		// Token: 0x0400A4F2 RID: 42226
		private float float_1;

		// Token: 0x0400A4F3 RID: 42227
		private float float_2;

		// Token: 0x0400A4F4 RID: 42228
		private float float_3;

		// Token: 0x0400A4F5 RID: 42229
		private Transform transform_0;

		// Token: 0x0400A4F6 RID: 42230
		private RaycastHit[] raycastHit_0 = new RaycastHit[1];
	}
}
