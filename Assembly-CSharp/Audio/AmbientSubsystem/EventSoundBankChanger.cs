using System;
using EFT;
using UnityEngine;

namespace Audio.AmbientSubsystem
{
	// Token: 0x02000B50 RID: 2896
	public class EventSoundBankChanger : MonoBehaviour, GInterface104
	{
		// Token: 0x06005BAD RID: 23469 RVA: 0x001B574F File Offset: 0x001B394F
		public void Awake()
		{
			this.ginterface105_0 = base.GetComponentsInChildren<GInterface105>();
		}

		// Token: 0x06005BAE RID: 23470 RVA: 0x003F1784 File Offset: 0x003EF984
		public void ChangeSoundContent(EEventType eventType)
		{
			if (!base.enabled)
			{
				Debug.Log(" [AMBIENT SYSTEM] Not working EventSoundBankChanger component " + base.name + " on scene!");
				return;
			}
			if (this.ginterface105_0 == null || this.ginterface105_0.Length == 0)
			{
				Debug.LogError(" [AMBIENT SYSTEM] Not find any changeable components " + base.name + "!");
				return;
			}
			SoundBank newSoundBank;
			if (!this._eventSoundBanks.TryGetValue(eventType, out newSoundBank))
			{
				Debug.Log(string.Format("[AMBIENT SYSTEM] Not suit soundbank for event: {0}!", eventType));
				return;
			}
			GInterface105[] array = this.ginterface105_0;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].ChangeSoundBank(newSoundBank);
			}
		}

		// Token: 0x0400510A RID: 20746
		[SerializeField]
		private EventSoundBankChanger.EventSoundBanks _eventSoundBanks;

		// Token: 0x0400510B RID: 20747
		private GInterface105[] ginterface105_0;

		// Token: 0x020026CE RID: 9934
		[Serializable]
		public class EventSoundBanks : SerializableEnumDictionary<EEventType, SoundBank>
		{
		}
	}
}
