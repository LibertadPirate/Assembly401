using System;
using System.Collections.Generic;
using UnityEngine;

namespace EFT.NextObservedPlayer
{
	// Token: 0x020016F2 RID: 5874
	public class CommandMessageAutoSenderCoroutineController : MonoBehaviour
	{
		// Token: 0x0600B935 RID: 47413 RVA: 0x0052B5F4 File Offset: 0x005297F4
		public void StartAutoSenderCoroutine(GClass2794 autoSender)
		{
			Coroutine item = base.StartCoroutine(autoSender.StartCommandCheckerCoroutine());
			this.list_0.Add(item);
		}

		// Token: 0x0600B936 RID: 47414 RVA: 0x0052B61C File Offset: 0x0052981C
		public void StopAllAutoSendersCoroutines()
		{
			foreach (Coroutine coroutine in this.list_0)
			{
				if (coroutine != null)
				{
					base.StopCoroutine(coroutine);
				}
			}
			this.list_0.Clear();
		}

		// Token: 0x0600B937 RID: 47415 RVA: 0x001F1C78 File Offset: 0x001EFE78
		public void OnDestroy()
		{
			this.StopAllAutoSendersCoroutines();
		}

		// Token: 0x040094A6 RID: 38054
		private List<Coroutine> list_0 = new List<Coroutine>();
	}
}
