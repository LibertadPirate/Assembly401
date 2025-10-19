using System;
using EFT;
using UnityEngine;

namespace Audio.AmbientSubsystem
{
	// Token: 0x02000B52 RID: 2898
	public class EventTimeDependentSoundChanger : MonoBehaviour, GInterface104
	{
		// Token: 0x06005BB2 RID: 23474 RVA: 0x001B576D File Offset: 0x001B396D
		public void Awake()
		{
			this.ginterface103_0 = base.GetComponentsInChildren<GInterface103>();
		}

		// Token: 0x06005BB3 RID: 23475 RVA: 0x003F1824 File Offset: 0x003EFA24
		public void ChangeSoundContent(EEventType eventType)
		{
			if (this.ginterface103_0 != null && this.ginterface103_0.Length != 0)
			{
				GInterface103[] array = this.ginterface103_0;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].ChangeSoundContainer(this._soundContainer);
				}
				return;
			}
			Debug.LogError("Not find any changeable components!");
		}

		// Token: 0x0400510C RID: 20748
		[SerializeField]
		private DayTimeAmbientSoundContainer _soundContainer;

		// Token: 0x0400510D RID: 20749
		private GInterface103[] ginterface103_0;
	}
}
