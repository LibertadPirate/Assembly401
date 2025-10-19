using System;
using System.Collections;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001CC2 RID: 7362
	public class ExfiltrationSubscriber : MonoBehaviour
	{
		// Token: 0x0600E109 RID: 57609 RVA: 0x0020DB65 File Offset: 0x0020BD65
		public virtual void Start()
		{
			if (this.Subscribee != null)
			{
				this.Subscribee.OnStatusChanged += this.OnStatusChangedHandler;
			}
		}

		// Token: 0x0600E10A RID: 57610 RVA: 0x0020DB8D File Offset: 0x0020BD8D
		public virtual void OnStatusChangedHandler(ExfiltrationPoint point, EExfiltrationStatus prevStatus)
		{
			if (point.Status == EExfiltrationStatus.NotPresent)
			{
				if (prevStatus == EExfiltrationStatus.Pending)
				{
					this.Play(true);
					return;
				}
				base.StartCoroutine(this.Wait());
			}
		}

		// Token: 0x0600E10B RID: 57611 RVA: 0x0020DBB1 File Offset: 0x0020BDB1
		public IEnumerator Wait()
		{
			ExfiltrationSubscriber.Class2666 @class = new ExfiltrationSubscriber.Class2666(0);
			@class.exfiltrationSubscriber_0 = this;
			return @class;
		}

		// Token: 0x0600E10C RID: 57612 RVA: 0x0020DBC0 File Offset: 0x0020BDC0
		public virtual void Play(bool force = false)
		{
		}

		// Token: 0x0600E10D RID: 57613 RVA: 0x0020DBC2 File Offset: 0x0020BDC2
		public virtual void Dispose()
		{
			if (this.Subscribee != null)
			{
				this.Subscribee.OnStatusChanged -= this.OnStatusChangedHandler;
			}
		}

		// Token: 0x0400A9FB RID: 43515
		public ExfiltrationPoint Subscribee;

		// Token: 0x0400A9FC RID: 43516
		public float Delay;
	}
}
