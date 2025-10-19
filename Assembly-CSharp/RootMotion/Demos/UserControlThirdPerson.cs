using System;
using UnityEngine;

namespace RootMotion.Demos
{
	// Token: 0x02000DAD RID: 3501
	public class UserControlThirdPerson : MonoBehaviour
	{
		// Token: 0x06006B9A RID: 27546 RVA: 0x001BFD18 File Offset: 0x001BDF18
		public void Start()
		{
			this.cam = Camera.main.transform;
		}

		// Token: 0x06006B9B RID: 27547 RVA: 0x00432F2C File Offset: 0x0043112C
		public virtual void Update()
		{
			this.state.crouch = (this.canCrouch && Input.GetKey(KeyCode.C));
			this.state.jump = (this.canJump && Input.GetButton("Jump"));
			float axisRaw = Input.GetAxisRaw("Horizontal");
			float axisRaw2 = Input.GetAxisRaw("Vertical");
			this.state.move = Quaternion.LookRotation(new Vector3(this.cam.forward.x, 0f, this.cam.forward.z).normalized) * new Vector3(axisRaw, 0f, axisRaw2).normalized;
			bool key = Input.GetKey(KeyCode.LeftShift);
			float d = this.walkByDefault ? (key ? 1f : 0.5f) : (key ? 0.5f : 1f);
			this.state.move = this.state.move * d;
			this.state.lookPos = base.transform.position + this.cam.forward * 100f;
		}

		// Token: 0x04005E75 RID: 24181
		public bool walkByDefault;

		// Token: 0x04005E76 RID: 24182
		public bool canCrouch = true;

		// Token: 0x04005E77 RID: 24183
		public bool canJump = true;

		// Token: 0x04005E78 RID: 24184
		public UserControlThirdPerson.GStruct146 state;

		// Token: 0x04005E79 RID: 24185
		protected Transform cam;

		// Token: 0x020027A0 RID: 10144
		public struct GStruct146
		{
			// Token: 0x0400E5DE RID: 58846
			public Vector3 move;

			// Token: 0x0400E5DF RID: 58847
			public Vector3 lookPos;

			// Token: 0x0400E5E0 RID: 58848
			public bool crouch;

			// Token: 0x0400E5E1 RID: 58849
			public bool jump;
		}
	}
}
