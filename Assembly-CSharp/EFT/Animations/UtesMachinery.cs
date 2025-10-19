using System;
using UnityEngine;

namespace EFT.Animations
{
	// Token: 0x020016CE RID: 5838
	public class UtesMachinery : WeaponMachinery
	{
		// Token: 0x0600B782 RID: 46978 RVA: 0x001F0B37 File Offset: 0x001EED37
		public override void SetTransforms(TransformLinks hierarchy)
		{
		}

		// Token: 0x0600B783 RID: 46979 RVA: 0x00523DEC File Offset: 0x00521FEC
		public override void UpdateJoints()
		{
			Vector3 position = this._weaponJoint.position;
			Vector3 vector = this._hingeJoint1.parent.InverseTransformPoint(position) - this._hingeJoint1.localPosition;
			Vector2 normalized = new Vector2(vector.x, vector.y).normalized;
			this._hingeJoint1.localRotation = Quaternion.Euler(0f, 0f, -Mathf.Asin(normalized.x) * 57.29578f);
			Vector3 vector2 = this._verticalJoint.position - position;
			Vector3 vector3 = Quaternion.Inverse(this._hingeJoint2.rotation) * (this._hingeJoint2DirectionTransform.position - this._hingeJoint2.position);
			this._hingeJoint2.SetPositionAndRotation(position, Quaternion.identity * Quaternion.FromToRotation(vector3.normalized, vector2.normalized));
		}

		// Token: 0x0600B784 RID: 46980 RVA: 0x001F0B39 File Offset: 0x001EED39
		public override void OnRotation()
		{
		}

		// Token: 0x040092EB RID: 37611
		[SerializeField]
		private Transform _hingeJoint1;

		// Token: 0x040092EC RID: 37612
		[SerializeField]
		private Transform _hingeJoint2;

		// Token: 0x040092ED RID: 37613
		[SerializeField]
		private Transform _hingeJoint2DirectionTransform;

		// Token: 0x040092EE RID: 37614
		[SerializeField]
		private Transform _weaponJoint;

		// Token: 0x040092EF RID: 37615
		[SerializeField]
		private Transform _verticalJoint;
	}
}
