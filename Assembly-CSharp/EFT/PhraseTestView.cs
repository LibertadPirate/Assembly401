using System;
using System.Runtime.CompilerServices;
using Comfort.Common;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT
{
	// Token: 0x020012F8 RID: 4856
	public class PhraseTestView : MonoBehaviour
	{
		// Token: 0x06009C4C RID: 40012 RVA: 0x001DFAAD File Offset: 0x001DDCAD
		public void Awake()
		{
			if (this._showUi != null)
			{
				this._showUi.onClick.AddListener(new UnityAction(this.method_2));
			}
		}

		// Token: 0x06009C4D RID: 40013 RVA: 0x004D4EA4 File Offset: 0x004D30A4
		public void method_0()
		{
			this.method_1(this._speakersPanel);
			foreach (PhraseSpeakerClass tmpSpeaker in Singleton<GameWorld>.Instance.SpeakerManager.Speakers)
			{
				PhraseTestView.Class1813 @class = new PhraseTestView.Class1813();
				@class.phraseTestView_0 = this;
				Button button = UnityEngine.Object.Instantiate<Button>(this._speakerLayoutButton);
				button.transform.SetParent(this._speakersPanel.transform);
				button.GetComponent<RectTransform>().localScale = Vector3.one;
				button.gameObject.SetActive(true);
				button.GetComponent<Image>().color = new Color(UnityEngine.Random.Range(0f, 1f), UnityEngine.Random.Range(0f, 1f), UnityEngine.Random.Range(0f, 1f));
				@class.tmpSpeaker = tmpSpeaker;
				button.onClick.AddListener(new UnityAction(@class.method_0));
			}
		}

		// Token: 0x06009C4E RID: 40014 RVA: 0x001DFAD9 File Offset: 0x001DDCD9
		public void UpdateSoundList(PhraseSpeakerClass speaker)
		{
		}

		// Token: 0x06009C4F RID: 40015 RVA: 0x004D4FB0 File Offset: 0x004D31B0
		public void method_1(GameObject panel)
		{
			Button[] componentsInChildren = panel.GetComponentsInChildren<Button>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				UnityEngine.Object.DestroyImmediate(componentsInChildren[i].gameObject);
			}
		}

		// Token: 0x06009C51 RID: 40017 RVA: 0x001DFAE3 File Offset: 0x001DDCE3
		[CompilerGenerated]
		public void method_2()
		{
			this._mainPanel.SetActive(!this._mainPanel.activeSelf);
		}

		// Token: 0x04007ECC RID: 32460
		[SerializeField]
		private GameObject _speakersPanel;

		// Token: 0x04007ECD RID: 32461
		[SerializeField]
		private GameObject _mainPanel;

		// Token: 0x04007ECE RID: 32462
		[SerializeField]
		private Button _showUi;

		// Token: 0x04007ECF RID: 32463
		[SerializeField]
		private Button _speakerLayoutButton;

		// Token: 0x04007ED0 RID: 32464
		private int int_0;

		// Token: 0x02002CAF RID: 11439
		[CompilerGenerated]
		public class Class1813
		{
			// Token: 0x06013199 RID: 78233 RVA: 0x00247844 File Offset: 0x00245A44
			public void method_0()
			{
				this.phraseTestView_0.UpdateSoundList(this.tmpSpeaker);
			}

			// Token: 0x0400FB3F RID: 64319
			public PhraseSpeakerClass tmpSpeaker;

			// Token: 0x0400FB40 RID: 64320
			public PhraseTestView phraseTestView_0;
		}
	}
}
