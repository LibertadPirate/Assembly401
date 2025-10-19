using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001E63 RID: 7779
	public class NoteWindow : MonoBehaviour
	{
		// Token: 0x170028DD RID: 10461
		// (get) Token: 0x0600EFE1 RID: 61409 RVA: 0x00218DD9 File Offset: 0x00216FD9
		public RectTransform RectTransform
		{
			get
			{
				return (RectTransform)base.transform;
			}
		}

		// Token: 0x0600EFE2 RID: 61410 RVA: 0x005D16CC File Offset: 0x005CF8CC
		public void Awake()
		{
			this._captionPanel.AddComponent<UIDragComponent>().Init(this._mainWindow, false);
			this._closeButton.onClick.AddListener(delegate()
			{
				this._cancelAction();
			});
			this._button.OnClick.AddListener(delegate()
			{
				this._acceptAction(this._note.text.Trim());
			});
			this._note.characterLimit = 1024;
			this._note.onValueChanged.AddListener(new UnityAction<string>(this.TextChangedHandler));
		}

		// Token: 0x0600EFE3 RID: 61411 RVA: 0x005D1754 File Offset: 0x005CF954
		public void Show(Action<string> acceptAction, Action cancelAction)
		{
			this._note.text = string.Empty;
			this._acceptAction = acceptAction;
			this._cancelAction = cancelAction;
			this.RectTransform.SetInCenter();
			this.TextChangedHandler(this._note.text);
			this.UpdateAcceptButton();
			base.gameObject.SetActive(true);
		}

		// Token: 0x0600EFE4 RID: 61412 RVA: 0x00218DE6 File Offset: 0x00216FE6
		public void FillData(GClass3107 note)
		{
			this._note.text = note.Text;
		}

		// Token: 0x0600EFE5 RID: 61413 RVA: 0x00218DF9 File Offset: 0x00216FF9
		public void Hide()
		{
			base.gameObject.SetActive(false);
		}

		// Token: 0x0600EFE6 RID: 61414 RVA: 0x005D17B0 File Offset: 0x005CF9B0
		public void TextChangedHandler(string value)
		{
			this._lettersCounter.text = this._note.text.Length.ToString() + "/" + 1024.ToString();
			this.UpdateAcceptButton();
		}

		// Token: 0x0600EFE7 RID: 61415 RVA: 0x00218E07 File Offset: 0x00217007
		public void TitleChangedHandler(string value)
		{
			this.UpdateAcceptButton();
		}

		// Token: 0x0600EFE8 RID: 61416 RVA: 0x00218E0F File Offset: 0x0021700F
		public void UpdateAcceptButton()
		{
			this._button.Interactable = (this._note.text.Length > 0);
		}

		// Token: 0x0400B6B6 RID: 46774
		[SerializeField]
		private RectTransform _mainWindow;

		// Token: 0x0400B6B7 RID: 46775
		[SerializeField]
		private GameObject _captionPanel;

		// Token: 0x0400B6B8 RID: 46776
		[SerializeField]
		private Button _closeButton;

		// Token: 0x0400B6B9 RID: 46777
		[SerializeField]
		private TMP_InputField _note;

		// Token: 0x0400B6BA RID: 46778
		[SerializeField]
		private CustomTextMeshProUGUI _lettersCounter;

		// Token: 0x0400B6BB RID: 46779
		[SerializeField]
		private DefaultUIButton _button;

		// Token: 0x0400B6BC RID: 46780
		private Action<string> _acceptAction;

		// Token: 0x0400B6BD RID: 46781
		private Action _cancelAction;
	}
}
