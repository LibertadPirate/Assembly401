using System;
using EFT;
using UnityEngine;

namespace Audio.AmbientSubsystem
{
	// Token: 0x02000B51 RID: 2897
	public abstract class EventSoundContentChangerAbstract : MonoBehaviour, GInterface104
	{
		// Token: 0x06005BB0 RID: 23472
		public abstract void ChangeSoundContent(EEventType eventType);

		// Token: 0x06005BB1 RID: 23473 RVA: 0x001B5765 File Offset: 0x001B3965
		public EventSoundContentChangerAbstract()
		{
		}
	}
}
