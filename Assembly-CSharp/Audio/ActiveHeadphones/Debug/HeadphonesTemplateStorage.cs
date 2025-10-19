using System;
using UnityEngine;

namespace Audio.ActiveHeadphones.Debug
{
	// Token: 0x02000B93 RID: 2963
	[CreateAssetMenu(menuName = "Scriptable objects/Audio/Debug/HeadphonesTemplateStorage", fileName = "HeadphonesTemplateStorage")]
	[Serializable]
	public class HeadphonesTemplateStorage : ScriptableObject
	{
		// Token: 0x17000D51 RID: 3409
		// (get) Token: 0x06005CDD RID: 23773 RVA: 0x001B63B2 File Offset: 0x001B45B2
		public EditorHeadphonesTemplates Templates
		{
			get
			{
				return this._editorHeadphonesTemplates;
			}
		}

		// Token: 0x04005217 RID: 21015
		[SerializeField]
		private EditorHeadphonesTemplates _editorHeadphonesTemplates = new EditorHeadphonesTemplates();
	}
}
