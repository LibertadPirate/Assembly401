using System;
using UnityEngine;

namespace EFT.Animations
{
	// Token: 0x020016CD RID: 5837
	public class AGSMachinery : WeaponMachinery
	{
		// Token: 0x0600B77E RID: 46974 RVA: 0x00523C6C File Offset: 0x00521E6C
		public override void SetTransforms(TransformLinks hierarchy)
		{
			AGSMachineryBones component = hierarchy.GetComponent<AGSMachineryBones>();
			if (component)
			{
				this.transform_0 = component.Target;
				this.transform_1 = component.Lever;
				this.transform_2 = component.VerticalPart;
				this.transform_3 = component.Scope;
				return;
			}
			this.transform_0 = hierarchy.transform.FindTransform("lever_target");
			this.transform_1 = hierarchy.transform.FindTransform("weapon_vertical_lever_axis");
			this.transform_2 = hierarchy.transform.FindTransform("weapon_vertical_lever_handle");
			this.transform_3 = hierarchy.transform.FindTransform("mod_scope");
		}

		// Token: 0x0600B77F RID: 46975 RVA: 0x001F0B2D File Offset: 0x001EED2D
		public override void UpdateJoints()
		{
		}

		// Token: 0x0600B780 RID: 46976 RVA: 0x00523D14 File Offset: 0x00521F14
		public override void OnRotation()
		{
			Vector3 position = this.transform_1.position;
			Vector3 position2 = this.transform_0.position;
			Vector3 localPosition = this.transform_2.localPosition;
			float num = Vector3.Distance(position, position2);
			float num2 = Mathf.Asin(localPosition.y / num);
			this.transform_2.localPosition = new Vector3(localPosition.x, localPosition.y, num);
			Vector3 vector = position2 - position;
			Vector3 vector2 = this.transform_1.parent.InverseTransformDirection(vector.normalized);
			this.transform_1.localRotation = Quaternion.Euler((num2 - Mathf.Asin(vector2.y)) * 57.29578f, 0f, 0f);
			this.transform_3.rotation = Quaternion.LookRotation(Vector3.up, this.transform_3.up);
		}

		// Token: 0x040092E7 RID: 37607
		private Transform transform_0;

		// Token: 0x040092E8 RID: 37608
		private Transform transform_1;

		// Token: 0x040092E9 RID: 37609
		private Transform transform_2;

		// Token: 0x040092EA RID: 37610
		private Transform transform_3;
	}
}
