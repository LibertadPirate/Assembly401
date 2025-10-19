using System;
using UnityEngine;

namespace RootMotion.Demos
{
	// Token: 0x02000DAE RID: 3502
	public class SlowMo : MonoBehaviour
	{
		// Token: 0x06006B9D RID: 27549 RVA: 0x001BFD40 File Offset: 0x001BDF40
		public void Update()
		{
			Time.timeScale = (this.method_0() ? this.slowMoTimeScale : 1f);
		}

		// Token: 0x06006B9E RID: 27550 RVA: 0x0043306C File Offset: 0x0043126C
		public bool method_0()
		{
			if (this.mouse0 && Input.GetMouseButton(0))
			{
				return true;
			}
			if (this.mouse1 && Input.GetMouseButton(1))
			{
				return true;
			}
			for (int i = 0; i < this.keyCodes.Length; i++)
			{
				if (Input.GetKey(this.keyCodes[i]))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x04005E7A RID: 24186
		[SerializeField]
		private KeyCode[] keyCodes;

		// Token: 0x04005E7B RID: 24187
		[SerializeField]
		private bool mouse0;

		// Token: 0x04005E7C RID: 24188
		[SerializeField]
		private bool mouse1;

		// Token: 0x04005E7D RID: 24189
		[SerializeField]
		private float slowMoTimeScale = 0.3f;
	}
}
