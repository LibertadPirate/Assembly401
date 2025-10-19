using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;

namespace Audio.AmbientSubsystem
{
	// Token: 0x02000B4F RID: 2895
	public class EventGameObjectChanger : MonoBehaviour, GInterface104
	{
		// Token: 0x06005BAA RID: 23466 RVA: 0x003F16D0 File Offset: 0x003EF8D0
		public void Awake()
		{
			this._originalContent.SetActive(this._isOriginalGoEnabledByDefault);
			foreach (KeyValuePair<EEventType, GameObject> keyValuePair in this._eventGameObjects)
			{
				EEventType eeventType;
				GameObject gameObject;
				keyValuePair.Deconstruct(out eeventType, out gameObject);
				gameObject.SetActive(false);
			}
		}

		// Token: 0x06005BAB RID: 23467 RVA: 0x003F1740 File Offset: 0x003EF940
		public void ChangeSoundContent(EEventType eventType)
		{
			GameObject gameObject;
			if (this._eventGameObjects.TryGetValue(eventType, out gameObject))
			{
				gameObject.SetActive(true);
				this._originalContent.SetActive(false);
				return;
			}
			this._originalContent.SetActive(this._isOriginalGoEnabledByDefault);
		}

		// Token: 0x04005107 RID: 20743
		[SerializeField]
		private GameObject _originalContent;

		// Token: 0x04005108 RID: 20744
		[SerializeField]
		private bool _isOriginalGoEnabledByDefault = true;

		// Token: 0x04005109 RID: 20745
		[SerializeField]
		private EventGameObjectChanger.EventGameObjects _eventGameObjects;

		// Token: 0x020026CD RID: 9933
		[Serializable]
		public class EventGameObjects : SerializableEnumDictionary<EEventType, GameObject>
		{
		}
	}
}
