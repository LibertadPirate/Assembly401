using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DEA RID: 3562
	public abstract class RotationLimit : MonoBehaviour
	{
		// Token: 0x06006E76 RID: 28278 RVA: 0x001C1988 File Offset: 0x001BFB88
		public void SetDefaultLocalRotation()
		{
			this.defaultLocalRotation = base.transform.localRotation;
		}

		// Token: 0x06006E77 RID: 28279 RVA: 0x004436CC File Offset: 0x004418CC
		public Quaternion GetLimitedLocalRotation(Quaternion localRotation, out bool changed)
		{
			if (!this.initiated)
			{
				this.Awake();
			}
			Quaternion quaternion = Quaternion.Inverse(this.defaultLocalRotation) * localRotation;
			Quaternion quaternion2 = this.LimitRotation(quaternion);
			changed = (quaternion2 != quaternion);
			if (!changed)
			{
				return localRotation;
			}
			return this.defaultLocalRotation * quaternion2;
		}

		// Token: 0x06006E78 RID: 28280 RVA: 0x0044371C File Offset: 0x0044191C
		public bool Apply()
		{
			bool result = false;
			base.transform.localRotation = this.GetLimitedLocalRotation(base.transform.localRotation, out result);
			return result;
		}

		// Token: 0x06006E79 RID: 28281 RVA: 0x001C199B File Offset: 0x001BFB9B
		public void Disable()
		{
			if (this.initiated)
			{
				base.enabled = false;
				return;
			}
			this.Awake();
			base.enabled = false;
		}

		// Token: 0x17000F7B RID: 3963
		// (get) Token: 0x06006E7A RID: 28282 RVA: 0x001C19BA File Offset: 0x001BFBBA
		public Vector3 secondaryAxis
		{
			get
			{
				return new Vector3(this.axis.y, this.axis.z, this.axis.x);
			}
		}

		// Token: 0x17000F7C RID: 3964
		// (get) Token: 0x06006E7B RID: 28283 RVA: 0x001C19E2 File Offset: 0x001BFBE2
		public Vector3 crossAxis
		{
			get
			{
				return Vector3.Cross(this.axis, this.secondaryAxis);
			}
		}

		// Token: 0x06006E7C RID: 28284
		public abstract Quaternion LimitRotation(Quaternion rotation);

		// Token: 0x06006E7D RID: 28285 RVA: 0x001C19F5 File Offset: 0x001BFBF5
		public void Awake()
		{
			this.SetDefaultLocalRotation();
			if (this.axis == Vector3.zero)
			{
				Debug.LogError("Axis is Vector3.zero.");
			}
			this.initiated = true;
		}

		// Token: 0x06006E7E RID: 28286 RVA: 0x001C1A20 File Offset: 0x001BFC20
		public void LateUpdate()
		{
			this.Apply();
		}

		// Token: 0x06006E7F RID: 28287 RVA: 0x001C1A29 File Offset: 0x001BFC29
		public void LogWarning(string message)
		{
			GClass1465.Log(message, base.transform, false);
		}

		// Token: 0x06006E80 RID: 28288 RVA: 0x001C1A38 File Offset: 0x001BFC38
		public static Quaternion Limit1DOF(Quaternion rotation, Vector3 axis)
		{
			return Quaternion.FromToRotation(rotation * axis, axis) * rotation;
		}

		// Token: 0x06006E81 RID: 28289 RVA: 0x0044374C File Offset: 0x0044194C
		public static Quaternion LimitTwist(Quaternion rotation, Vector3 axis, Vector3 orthoAxis, float twistLimit)
		{
			twistLimit = Mathf.Clamp(twistLimit, 0f, 180f);
			if (twistLimit >= 180f)
			{
				return rotation;
			}
			Vector3 vector = rotation * axis;
			Vector3 toDirection = orthoAxis;
			Vector3.OrthoNormalize(ref vector, ref toDirection);
			Vector3 fromDirection = rotation * orthoAxis;
			Vector3.OrthoNormalize(ref vector, ref fromDirection);
			Quaternion quaternion = Quaternion.FromToRotation(fromDirection, toDirection) * rotation;
			if (twistLimit <= 0f)
			{
				return quaternion;
			}
			return Quaternion.RotateTowards(quaternion, rotation, twistLimit);
		}

		// Token: 0x06006E82 RID: 28290 RVA: 0x001C1A4D File Offset: 0x001BFC4D
		public static float GetOrthogonalAngle(Vector3 v1, Vector3 v2, Vector3 normal)
		{
			Vector3.OrthoNormalize(ref normal, ref v1);
			Vector3.OrthoNormalize(ref normal, ref v2);
			return Vector3.Angle(v1, v2);
		}

		// Token: 0x06006E83 RID: 28291 RVA: 0x001C1A68 File Offset: 0x001BFC68
		public RotationLimit()
		{
		}

		// Token: 0x0400608F RID: 24719
		public Vector3 axis = Vector3.forward;

		// Token: 0x04006090 RID: 24720
		[HideInInspector]
		public Quaternion defaultLocalRotation;

		// Token: 0x04006091 RID: 24721
		private bool initiated;

		// Token: 0x04006092 RID: 24722
		private bool applicationQuit;
	}
}
