using System;
using UnityEngine;

namespace RootMotion.Demos
{
	// Token: 0x02000DAC RID: 3500
	public class UserControlAI : UserControlThirdPerson
	{
		// Token: 0x06006B98 RID: 27544 RVA: 0x00432E8C File Offset: 0x0043108C
		public override void Update()
		{
			float d = this.walkByDefault ? 0.5f : 1f;
			Vector3 vector = this.moveTarget.position - base.transform.position;
			vector.y = 0f;
			float num = (this.state.move != Vector3.zero) ? this.stoppingDistance : (this.stoppingDistance * this.stoppingThreshold);
			this.state.move = ((vector.magnitude > num) ? (vector.normalized * d) : Vector3.zero);
		}

		// Token: 0x04005E72 RID: 24178
		public Transform moveTarget;

		// Token: 0x04005E73 RID: 24179
		public float stoppingDistance = 0.5f;

		// Token: 0x04005E74 RID: 24180
		public float stoppingThreshold = 1.5f;
	}
}
