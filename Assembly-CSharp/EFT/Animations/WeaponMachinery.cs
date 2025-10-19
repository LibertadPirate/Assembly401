using System;
using UnityEngine;

namespace EFT.Animations
{
	// Token: 0x020016E3 RID: 5859
	public abstract class WeaponMachinery : MonoBehaviour
	{
		// Token: 0x0600B889 RID: 47241
		public abstract void SetTransforms(TransformLinks hierarchy);

		// Token: 0x0600B88A RID: 47242
		public abstract void UpdateJoints();

		// Token: 0x0600B88B RID: 47243
		public abstract void OnRotation();

		// Token: 0x0600B88C RID: 47244 RVA: 0x001F16F7 File Offset: 0x001EF8F7
		public WeaponMachinery()
		{
		}
	}
}
