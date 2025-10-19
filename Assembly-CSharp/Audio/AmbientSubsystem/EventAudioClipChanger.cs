using System;
using EFT;
using UnityEngine;

namespace Audio.AmbientSubsystem
{
	// Token: 0x02000B4E RID: 2894
	public class EventAudioClipChanger : MonoBehaviour, GInterface104
	{
		// Token: 0x06005BA7 RID: 23463 RVA: 0x001B572A File Offset: 0x001B392A
		public void Awake()
		{
			this.ginterface102_0 = base.GetComponentsInChildren<GInterface102>();
		}

		// Token: 0x06005BA8 RID: 23464 RVA: 0x003F1660 File Offset: 0x003EF860
		public void ChangeSoundContent(EEventType eventType)
		{
			if (this.ginterface102_0 == null || this.ginterface102_0.Length == 0)
			{
				Debug.LogError("Not find any changeable components!");
				return;
			}
			AudioClip newClip;
			if (!this._eventAudioClips.TryGetValue(eventType, out newClip))
			{
				Debug.Log(string.Format("Not suitable clip for event: {0}!", eventType));
				return;
			}
			GInterface102[] array = this.ginterface102_0;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].ChangeAudioClip(newClip);
			}
		}

		// Token: 0x04005105 RID: 20741
		[SerializeField]
		private EventAudioClipChanger.EventAudioClips _eventAudioClips;

		// Token: 0x04005106 RID: 20742
		private GInterface102[] ginterface102_0;

		// Token: 0x020026CC RID: 9932
		[Serializable]
		public class EventAudioClips : SerializableEnumDictionary<EEventType, AudioClip>
		{
		}
	}
}
