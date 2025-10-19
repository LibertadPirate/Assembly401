using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI.Gestures
{
	// Token: 0x02002067 RID: 8295
	public class GesturesAudioItem : UIElement, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
	{
		// Token: 0x17002A9D RID: 10909
		// (get) Token: 0x06010209 RID: 66057 RVA: 0x00227488 File Offset: 0x00225688
		public IReadOnlyList<GesturesAudioSubItem> AudioSubItems
		{
			get
			{
				return this._audioSubItems;
			}
		}

		// Token: 0x17002A9E RID: 10910
		// (get) Token: 0x0601020A RID: 66058 RVA: 0x00227490 File Offset: 0x00225690
		public bool HasOnlySituational
		{
			get
			{
				return this._audioSubItems.All(new Func<GesturesAudioSubItem, bool>(GesturesAudioItem.Class3394.class3394_0.method_0));
			}
		}

		// Token: 0x17002A9F RID: 10911
		// (set) Token: 0x0601020B RID: 66059 RVA: 0x002274BC File Offset: 0x002256BC
		public string LocalizationKey
		{
			set
			{
				if (this._nameText != null)
				{
					this._nameText.LocalizationKey = value;
				}
			}
		}

		// Token: 0x17002AA0 RID: 10912
		// (get) Token: 0x0601020C RID: 66060 RVA: 0x002274D8 File Offset: 0x002256D8
		// (set) Token: 0x0601020D RID: 66061 RVA: 0x00615678 File Offset: 0x00613878
		public bool IsOpen
		{
			get
			{
				return this.bool_0;
			}
			set
			{
				value |= this.GroupIsAlwaysOpen;
				this.bool_0 = value;
				if (this._selectionGlow != null)
				{
					this._selectionGlow.SetActive(this.bool_0);
				}
				if (this._subItemsContainer != null)
				{
					this._subItemsContainer.SetActive(this.bool_0);
				}
			}
		}

		// Token: 0x0601020E RID: 66062 RVA: 0x002274E0 File Offset: 0x002256E0
		public void Awake()
		{
			if (this._subItemTemplate != null)
			{
				this._subItemTemplate.gameObject.SetActive(false);
			}
		}

		// Token: 0x0601020F RID: 66063 RVA: 0x006156D8 File Offset: 0x006138D8
		public GestureBaseItem CreateNewPhrase(EPhraseTrigger phrase, bool isSituational)
		{
			GesturesAudioSubItem gesturesAudioSubItem = UnityEngine.Object.Instantiate<GesturesAudioSubItem>(this._subItemTemplate, this._subItemsContainer.transform);
			gesturesAudioSubItem.gameObject.name = phrase.ToString();
			gesturesAudioSubItem.PhraseTrigger = phrase;
			gesturesAudioSubItem.IsSituational = isSituational;
			this._audioSubItems.Add(gesturesAudioSubItem);
			return gesturesAudioSubItem;
		}

		// Token: 0x06010210 RID: 66064 RVA: 0x00615730 File Offset: 0x00613930
		public void Show(Sprite defaultBackground, Sprite selectedBackground, Color defaultAudioColor, Color selectedAudioColor, GClass3937 binds, HashSet<EPhraseTrigger> availablePhrases)
		{
			base.ShowGameObject();
			this.IsOpen = false;
			bool flag = false;
			foreach (GesturesAudioSubItem gesturesAudioSubItem in this._audioSubItems)
			{
				EPhraseTrigger phraseTrigger = gesturesAudioSubItem.PhraseTrigger;
				if (phraseTrigger != EPhraseTrigger.PhraseNone && (availablePhrases.Contains(phraseTrigger) || phraseTrigger == EPhraseTrigger.MumblePhrase))
				{
					gesturesAudioSubItem.Show(defaultBackground, selectedBackground, defaultAudioColor, selectedAudioColor, binds);
					flag = true;
				}
				else
				{
					gesturesAudioSubItem.Close();
				}
			}
			this._canvasGroup.SetUnlockStatus(this.GroupIsAlwaysOpen || flag, true);
		}

		// Token: 0x06010211 RID: 66065 RVA: 0x00227501 File Offset: 0x00225701
		public void OnPointerEnter([NotNull] PointerEventData eventData)
		{
			this.IsOpen = true;
		}

		// Token: 0x06010212 RID: 66066 RVA: 0x0022750A File Offset: 0x0022570A
		public void OnPointerExit([NotNull] PointerEventData eventData)
		{
			this.IsOpen = false;
		}

		// Token: 0x06010213 RID: 66067 RVA: 0x006157D4 File Offset: 0x006139D4
		public override void Close()
		{
			if (this._audioSubItems != null)
			{
				for (int i = this._audioSubItems.Count - 1; i >= 0; i--)
				{
					this._audioSubItems[i].Close();
				}
			}
			this.IsOpen = false;
			if (this._selectionGlow != null)
			{
				this._selectionGlow.SetActive(false);
			}
			if (this._subItemsContainer != null)
			{
				this._subItemsContainer.SetActive(false);
			}
			base.Close();
		}

		// Token: 0x0400C63B RID: 50747
		public bool GroupIsAlwaysOpen;

		// Token: 0x0400C63C RID: 50748
		[SerializeField]
		private LocalizedText _nameText;

		// Token: 0x0400C63D RID: 50749
		[SerializeField]
		private CanvasGroup _canvasGroup;

		// Token: 0x0400C63E RID: 50750
		[SerializeField]
		private GameObject _selectionGlow;

		// Token: 0x0400C63F RID: 50751
		[SerializeField]
		private GameObject _subItemsContainer;

		// Token: 0x0400C640 RID: 50752
		[SerializeField]
		private GesturesAudioSubItem _subItemTemplate;

		// Token: 0x0400C641 RID: 50753
		[SerializeField]
		private List<GesturesAudioSubItem> _audioSubItems;

		// Token: 0x0400C642 RID: 50754
		private bool bool_0;

		// Token: 0x020037AC RID: 14252
		[CompilerGenerated]
		[Serializable]
		public class Class3394
		{
			// Token: 0x06015594 RID: 87444 RVA: 0x0026038E File Offset: 0x0025E58E
			public bool method_0(GesturesAudioSubItem x)
			{
				return x.IsSituational;
			}

			// Token: 0x0401215F RID: 74079
			public static readonly GesturesAudioItem.Class3394 class3394_0 = new GesturesAudioItem.Class3394();

			// Token: 0x04012160 RID: 74080
			public static Func<GesturesAudioSubItem, bool> func_0;
		}
	}
}
