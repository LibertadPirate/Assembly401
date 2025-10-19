using System;
using UnityEngine;

namespace EFT
{
	// Token: 0x020012A5 RID: 4773
	public class NpcPlayerLook : MonoBehaviour
	{
		// Token: 0x060098A7 RID: 39079 RVA: 0x001DD589 File Offset: 0x001DB789
		public void Awake()
		{
			base.enabled = false;
		}

		// Token: 0x060098A8 RID: 39080 RVA: 0x001DD592 File Offset: 0x001DB792
		public void OnPlayerEnter(EftGamePlayerOwner playerOwner, Transform cameraTransform)
		{
			this.transform_0 = cameraTransform;
			base.enabled = true;
		}

		// Token: 0x060098A9 RID: 39081 RVA: 0x001DD5A2 File Offset: 0x001DB7A2
		public void OnPlayerExit()
		{
			base.enabled = false;
		}

		// Token: 0x060098AA RID: 39082 RVA: 0x004C5790 File Offset: 0x004C3990
		public void Update()
		{
			if (!(this.transform_0 == null) && !(this._npcHead == null))
			{
				Vector3 normalized = (this._npcHead.position - this.transform_0.position).normalized;
				Quaternion b = Quaternion.LookRotation(normalized);
				float value = Vector3.Angle(this.transform_0.forward, normalized);
				float time = Mathf.InverseLerp(this._dampingAngleMin, this._dampingAngleMax, value);
				float num = this._speedCurve.Evaluate(time);
				float num2 = this._lookSpeed * num;
				this.transform_0.rotation = Quaternion.Slerp(this.transform_0.rotation, b, num2 * Time.deltaTime);
				return;
			}
		}

		// Token: 0x04007D0B RID: 32011
		[SerializeField]
		private Transform _npcHead;

		// Token: 0x04007D0C RID: 32012
		[SerializeField]
		private float _lookSpeed = 2f;

		// Token: 0x04007D0D RID: 32013
		[SerializeField]
		private float _dampingAngleMin = 5f;

		// Token: 0x04007D0E RID: 32014
		[SerializeField]
		private float _dampingAngleMax = 90f;

		// Token: 0x04007D0F RID: 32015
		[SerializeField]
		private AnimationCurve _speedCurve = AnimationCurve.EaseInOut(0f, 0.1f, 1f, 1f);

		// Token: 0x04007D10 RID: 32016
		private Transform transform_0;
	}
}
