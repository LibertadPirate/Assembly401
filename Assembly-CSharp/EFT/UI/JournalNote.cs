using System;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001EAB RID: 7851
	public class JournalNote : UIElement, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
	{
		// Token: 0x170028FA RID: 10490
		// (get) Token: 0x0600F207 RID: 61959 RVA: 0x0021A9A1 File Offset: 0x00218BA1
		// (set) Token: 0x0600F208 RID: 61960 RVA: 0x0021A9A9 File Offset: 0x00218BA9
		public GClass3107 Note { get; set; }

		// Token: 0x0600F209 RID: 61961 RVA: 0x005D9438 File Offset: 0x005D7638
		public void Awake()
		{
			this._minHeight = this._layoutElement.preferredHeight;
			this._minTextHeight = this._noteDescription.rectTransform.rect.height;
			this._deleteNoteButton.gameObject.SetActive(false);
			this._editNoteButton.gameObject.SetActive(false);
			this._editNoteButton.onClick.AddListener(delegate()
			{
				Action<GClass3107> editButtonPressed = this._editButtonPressed;
				if (editButtonPressed == null)
				{
					return;
				}
				editButtonPressed(this.Note);
			});
			this._deleteNoteButton.onClick.AddListener(delegate()
			{
				Action<GClass3107> destroyButtonPressed = this._destroyButtonPressed;
				if (destroyButtonPressed == null)
				{
					return;
				}
				destroyButtonPressed(this.Note);
			});
		}

		// Token: 0x0600F20A RID: 61962 RVA: 0x0021A9B2 File Offset: 0x00218BB2
		public void OnDestroy()
		{
			if (JournalNote._selectedNote == this)
			{
				JournalNote._selectedNote = null;
			}
		}

		// Token: 0x0600F20B RID: 61963 RVA: 0x0021A9C7 File Offset: 0x00218BC7
		public void Init([CanBeNull] Action<GClass3107> editButtonPressed, [CanBeNull] Action<GClass3107> destroyButtonPressed)
		{
			this._editButtonPressed = editButtonPressed;
			this._destroyButtonPressed = destroyButtonPressed;
		}

		// Token: 0x0600F20C RID: 61964 RVA: 0x005D94D0 File Offset: 0x005D76D0
		public void Show(GClass3107 note)
		{
			this.Note = note;
			base.ShowGameObject();
			string text = string.Empty;
			int num = note.Text.IndexOf("\n", StringComparison.Ordinal);
			if (num == -1)
			{
				num = note.Text.Length;
			}
			num = Math.Min(num, this._maxTitleLength - 1);
			num = Math.Min(num, note.Text.Length - 1);
			bool flag = false;
			if (note.Text[num] != '\n' && note.Text[num] != ' ' && num < note.Text.Length - 1)
			{
				int num2 = note.Text.LastIndexOf(' ', num);
				if (num2 == -1)
				{
					num2 = num;
				}
				num = num2;
				flag = true;
			}
			string text2 = note.Text.Substring(0, num + 1);
			if (num + 1 < note.Text.Length)
			{
				text = note.Text.Substring(num + 1, note.Text.Length - (num + 1));
			}
			text2 = text2.Trim();
			text = text.Trim();
			if (flag)
			{
				text2 += "...";
				text = "..." + text;
			}
			string str = EFTDateTimeClass.LocalDateTimeFromUnixTime((double)note.Time).ToString("dd.MM.yyyy");
			this._noteName.text = text2;
			this._noteDescription.text = "[" + str + "]<color=#00000000>_</color>" + text;
		}

		// Token: 0x0600F20D RID: 61965 RVA: 0x005D9630 File Offset: 0x005D7830
		public void ShowFull()
		{
			this._layoutElement.preferredHeight = this._minHeight + this._noteDescription.rectTransform.rect.height - this._minTextHeight;
			this._mask.sizeDelta = this._noteDescription.rectTransform.sizeDelta;
		}

		// Token: 0x0600F20E RID: 61966 RVA: 0x0021A9D7 File Offset: 0x00218BD7
		public void HideFull()
		{
			this._layoutElement.preferredHeight = this._minHeight;
			this._mask.sizeDelta = new Vector2(this._noteDescription.rectTransform.sizeDelta.x, this._minTextHeight);
		}

		// Token: 0x0600F20F RID: 61967 RVA: 0x005D968C File Offset: 0x005D788C
		public void ButtonClickHandler()
		{
			if (JournalNote._selectedNote != null && JournalNote._selectedNote != this)
			{
				JournalNote._selectedNote.HideFull();
			}
			if (JournalNote._selectedNote == this)
			{
				JournalNote._selectedNote.HideFull();
				JournalNote._selectedNote = null;
				return;
			}
			this.ShowFull();
			JournalNote._selectedNote = this;
		}

		// Token: 0x0600F210 RID: 61968 RVA: 0x0021AA15 File Offset: 0x00218C15
		public void OnPointerEnter([NotNull] PointerEventData eventData)
		{
			this._deleteNoteButton.gameObject.SetActive(true);
			this._editNoteButton.gameObject.SetActive(true);
		}

		// Token: 0x0600F211 RID: 61969 RVA: 0x0021AA39 File Offset: 0x00218C39
		public void OnPointerExit([NotNull] PointerEventData eventData)
		{
			this._deleteNoteButton.gameObject.SetActive(false);
			this._editNoteButton.gameObject.SetActive(false);
		}

		// Token: 0x0400B8A8 RID: 47272
		private const string TRUNCATE_STRING = "...";

		// Token: 0x0400B8A9 RID: 47273
		[SerializeField]
		private CustomTextMeshProUGUI _noteName;

		// Token: 0x0400B8AA RID: 47274
		[SerializeField]
		private CustomTextMeshProUGUI _noteDescription;

		// Token: 0x0400B8AB RID: 47275
		[SerializeField]
		private Button _deleteNoteButton;

		// Token: 0x0400B8AC RID: 47276
		[SerializeField]
		private Button _editNoteButton;

		// Token: 0x0400B8AD RID: 47277
		[SerializeField]
		private LayoutElement _layoutElement;

		// Token: 0x0400B8AE RID: 47278
		[SerializeField]
		private RectTransform _mask;

		// Token: 0x0400B8AF RID: 47279
		[SerializeField]
		private int _maxTitleLength;

		// Token: 0x0400B8B1 RID: 47281
		private float _minHeight;

		// Token: 0x0400B8B2 RID: 47282
		private float _minTextHeight;

		// Token: 0x0400B8B3 RID: 47283
		private static JournalNote _selectedNote;

		// Token: 0x0400B8B4 RID: 47284
		private Action<GClass3107> _editButtonPressed;

		// Token: 0x0400B8B5 RID: 47285
		private Action<GClass3107> _destroyButtonPressed;
	}
}
