using System;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001D1E RID: 7454
	public class PhotoSensorGroup : MonoBehaviour
	{
		// Token: 0x0600E44E RID: 58446 RVA: 0x005A4044 File Offset: 0x005A2244
		public void Awake()
		{
			if (GClass4.Instance == null)
			{
				return;
			}
			float num = -GClass4.Instance.LightObject.transform.forward.y;
			this.bool_0 = (num > this.SunHeihgtThreshold);
		}

		// Token: 0x0600E44F RID: 58447 RVA: 0x005A4084 File Offset: 0x005A2284
		public void Update()
		{
			if (!GClass4.IsAvailable)
			{
				return;
			}
			bool flag;
			if ((flag = (-GClass4.Instance.LightObject.transform.forward.y < this.SunHeihgtThreshold)) == this.bool_0)
			{
				return;
			}
			this.bool_0 = flag;
			Turnable[] items = this.Items;
			for (int i = 0; i < items.Length; i++)
			{
				items[i].Switch(flag ? Turnable.EState.On : Turnable.EState.Off);
			}
		}

		// Token: 0x0400AC6C RID: 44140
		public float SunHeihgtThreshold = 0.1f;

		// Token: 0x0400AC6D RID: 44141
		public Turnable[] Items;

		// Token: 0x0400AC6E RID: 44142
		private bool bool_0;
	}
}
