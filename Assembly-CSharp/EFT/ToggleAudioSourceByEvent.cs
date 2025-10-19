using System;
using EFT.GlobalEvents;
using UnityEngine;

namespace EFT
{
	// Token: 0x0200124C RID: 4684
	public class ToggleAudioSourceByEvent : MonoBehaviour
	{
		// Token: 0x06009395 RID: 37781 RVA: 0x001DAE77 File Offset: 0x001D9077
		public void Awake()
		{
			this._enableAudioByFilter.OnFilterPassed += this.method_0;
			this._disableAudioByFilter.OnFilterPassed += this.method_1;
		}

		// Token: 0x06009396 RID: 37782 RVA: 0x001DAEA7 File Offset: 0x001D90A7
		public void OnDestroy()
		{
			this._enableAudioByFilter.OnFilterPassed -= this.method_0;
			this._disableAudioByFilter.OnFilterPassed -= this.method_1;
		}

		// Token: 0x06009397 RID: 37783 RVA: 0x001DAED7 File Offset: 0x001D90D7
		public void method_0(BaseEventFilter eventFilter, GClass3542 invokedEvent)
		{
			this._audioSource.enabled = true;
		}

		// Token: 0x06009398 RID: 37784 RVA: 0x001DAEE5 File Offset: 0x001D90E5
		public void method_1(BaseEventFilter eventFilter, GClass3542 invokedEvent)
		{
			this._audioSource.enabled = false;
		}

		// Token: 0x04007B40 RID: 31552
		[SerializeField]
		private AudioSource _audioSource;

		// Token: 0x04007B41 RID: 31553
		[SerializeField]
		private BaseEventFilter _enableAudioByFilter;

		// Token: 0x04007B42 RID: 31554
		[SerializeField]
		private BaseEventFilter _disableAudioByFilter;
	}
}
