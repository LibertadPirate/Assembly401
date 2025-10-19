using System;
using UnityEngine;

namespace EFT.Animations
{
	// Token: 0x020016CB RID: 5835
	[Serializable]
	public class AimingZone
	{
		// Token: 0x0600B776 RID: 46966 RVA: 0x00523C14 File Offset: 0x00521E14
		public void Rotate(Vector2 deltaRotation)
		{
			this.Rotation = this.CachedAimingRotation + deltaRotation * this.AimingSensitivity;
			this.CachedAimingRotation = ((this.AimingZoneRadius > 0f) ? Vector2.ClampMagnitude(this.Rotation, this.AimingZoneRadius) : Vector2.zero);
		}

		// Token: 0x0600B777 RID: 46967 RVA: 0x001F0AC0 File Offset: 0x001EECC0
		public void Reset()
		{
			this.Rotation = Vector2.zero;
		}

		// Token: 0x0600B778 RID: 46968 RVA: 0x001F0ACD File Offset: 0x001EECCD
		public Vector3 GetAimingRotation()
		{
			return new Vector3(this.CachedAimingRotation.y, this.CachedAimingRotation.x, 0f);
		}

		// Token: 0x0600B779 RID: 46969 RVA: 0x001F0AEF File Offset: 0x001EECEF
		public Vector2 GetBodyRotation()
		{
			return this.Rotation - this.CachedAimingRotation;
		}

		// Token: 0x040092E1 RID: 37601
		[NonSerialized]
		public float AimingZoneRadius;

		// Token: 0x040092E2 RID: 37602
		[NonSerialized]
		public float AimingSensitivity = 1f;

		// Token: 0x040092E3 RID: 37603
		[NonSerialized]
		public Vector2 Rotation;

		// Token: 0x040092E4 RID: 37604
		[NonSerialized]
		public Vector2 CachedAimingRotation;
	}
}
