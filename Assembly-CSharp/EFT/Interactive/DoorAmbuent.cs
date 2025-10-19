using System;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001D21 RID: 7457
	[ExecuteInEditMode]
	[GAttribute8(10000)]
	public class DoorAmbuent : MonoBehaviour
	{
		// Token: 0x0600E45E RID: 58462 RVA: 0x0020FDAA File Offset: 0x0020DFAA
		public void Awake()
		{
			this.bool_0 = (this.DoorTransform != null);
		}

		// Token: 0x0600E45F RID: 58463 RVA: 0x005A4558 File Offset: 0x005A2758
		public void PlacePerfect()
		{
			if (this.DoorTransform && this.DoorScript)
			{
				Vector3 vector = this.DoorTransform.position;
				Vector3 vector2 = DoorAmbuent.smethod_0(this.DoorScript.DoorAxis);
				Vector3 rhs = DoorAmbuent.smethod_0(this.DoorScript.DoorForward);
				Vector3 vector3 = Vector3.Cross(vector2, rhs);
				this.Source.transform.rotation = this.DoorTransform.parent.rotation * Quaternion.LookRotation(this.Rotate180 ? (-vector3) : vector3, vector2);
				vector -= this.Source.DoorSize.x * this.Source.transform.right * (float)(this.Rotate180 ? -1 : 1);
				vector += this.Source.transform.forward * (1f + this.DoorShift);
				vector.y = this.Source.transform.position.y;
				this.Source.transform.position = vector;
				this.Source.UpdateSettings();
				return;
			}
			if (!this.DoorTransform)
			{
				Debug.Log("DoorTransform is null");
			}
			if (!this.DoorScript)
			{
				Debug.Log("DoorScript is null");
			}
		}

		// Token: 0x0600E460 RID: 58464 RVA: 0x005A46C4 File Offset: 0x005A28C4
		public static Vector3 smethod_0(WorldInteractiveObject.EDoorAxis doorAxis)
		{
			switch (doorAxis)
			{
			case WorldInteractiveObject.EDoorAxis.X:
				return new Vector3(1f, 0f, 0f);
			case WorldInteractiveObject.EDoorAxis.Y:
				return new Vector3(0f, 1f, 0f);
			case WorldInteractiveObject.EDoorAxis.Z:
				return new Vector3(0f, 0f, 1f);
			case WorldInteractiveObject.EDoorAxis.XNegative:
				return new Vector3(-1f, 0f, 0f);
			case WorldInteractiveObject.EDoorAxis.YNegative:
				return new Vector3(0f, -1f, 0f);
			case WorldInteractiveObject.EDoorAxis.ZNegative:
				return new Vector3(0f, 0f, -1f);
			default:
				return Vector3.zero;
			}
		}

		// Token: 0x0600E461 RID: 58465 RVA: 0x005A4774 File Offset: 0x005A2974
		public void LateUpdate()
		{
			if (this.bool_0)
			{
				if (this.quaternion_0 == this.DoorTransform.localRotation)
				{
					return;
				}
				this.quaternion_0 = this.DoorTransform.localRotation;
			}
			float num;
			if (this.bool_0)
			{
				num = (this.Angle = this.DoorTransform.localEulerAngles.z);
			}
			else
			{
				num = this.Angle;
			}
			num = ((num > 180f) ? (num - 360f) : num);
			if (this.InvertDoorRotation)
			{
				num = -num;
			}
			if (Mathf.Abs(this.float_0 - num) < this.MinDeltaAngle)
			{
				return;
			}
			this.float_0 = num;
			float f = num * 0.017453292f;
			if (Mathf.Abs(num) < this.MinTurningOffAngle)
			{
				this.Source.enabled = false;
				return;
			}
			this.Source.enabled = true;
			if (num > 0f)
			{
				float num2 = Mathf.Sin(f);
				float num3 = Mathf.Cos(f);
				Vector2 vector = new Vector2(num3, num2) * this.Source.DoorSize.x * 2f;
				Vector4 vector2 = new Vector4(this.Source.DoorSize.x, -1f, this.Source.DoorSize.x - vector.x, vector.y - 1f);
				Vector2 vector3 = new Vector2(num2, num3 - 1f) * this.DoorShift;
				vector2 += new Vector4(vector3.x, vector3.y, vector3.x, vector3.y);
				if (this.InvertDoorPosition)
				{
					vector2 = new Vector4(-vector2.z, vector2.w, -vector2.x, vector2.y);
				}
				this.Source.MaterialPropertyBlock.SetVector(DoorAmbuent.int_0, vector2);
				this.Source.ShaderPath = 1;
				return;
			}
			if (num > -90f)
			{
				float num4 = Mathf.Sin(f);
				Vector2 v = new Vector2(-num4 * 2f, (float)(this.InvertDoorPosition ? -1 : 1));
				this.Source.MaterialPropertyBlock.SetVector(DoorAmbuent.int_1, v);
				this.Source.ShaderPath = 2;
				return;
			}
			this.Source.ShaderPath = 0;
		}

		// Token: 0x0400AC7F RID: 44159
		public AnalyticSource Source;

		// Token: 0x0400AC80 RID: 44160
		public Transform DoorTransform;

		// Token: 0x0400AC81 RID: 44161
		public Door DoorScript;

		// Token: 0x0400AC82 RID: 44162
		public float Angle;

		// Token: 0x0400AC83 RID: 44163
		public bool InvertDoorPosition;

		// Token: 0x0400AC84 RID: 44164
		public bool InvertDoorRotation;

		// Token: 0x0400AC85 RID: 44165
		public bool Rotate180;

		// Token: 0x0400AC86 RID: 44166
		public float DoorShift;

		// Token: 0x0400AC87 RID: 44167
		public float MinTurningOffAngle = 0.2f;

		// Token: 0x0400AC88 RID: 44168
		public float MinDeltaAngle = 0.1f;

		// Token: 0x0400AC89 RID: 44169
		private float float_0 = -666f;

		// Token: 0x0400AC8A RID: 44170
		private bool bool_0;

		// Token: 0x0400AC8B RID: 44171
		private Quaternion quaternion_0;

		// Token: 0x0400AC8C RID: 44172
		private float float_1 = -1f;

		// Token: 0x0400AC8D RID: 44173
		private static readonly int int_0 = Shader.PropertyToID("_DoorPoses");

		// Token: 0x0400AC8E RID: 44174
		private static readonly int int_1 = Shader.PropertyToID("_OpeningVals");
	}
}
