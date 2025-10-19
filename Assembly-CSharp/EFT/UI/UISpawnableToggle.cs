using System;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001DC2 RID: 7618
	public class UISpawnableToggle : ButtonFeedback
	{
		// Token: 0x17002810 RID: 10256
		// (get) Token: 0x0600E97D RID: 59773 RVA: 0x00213F86 File Offset: 0x00212186
		// (set) Token: 0x0600E97E RID: 59774 RVA: 0x00213F93 File Offset: 0x00212193
		public bool Boolean_0
		{
			get
			{
				return this.Toggle.Boolean_0;
			}
			set
			{
				this.Toggle.Boolean_0 = value;
			}
		}

		// Token: 0x17002811 RID: 10257
		// (get) Token: 0x0600E97F RID: 59775 RVA: 0x00213FA1 File Offset: 0x002121A1
		// (set) Token: 0x0600E980 RID: 59776 RVA: 0x00213FA9 File Offset: 0x002121A9
		public override bool Interactable
		{
			get
			{
				return base.Interactable;
			}
			set
			{
				base.Interactable = value;
				this.Toggle.interactable = value;
			}
		}

		// Token: 0x0600E981 RID: 59777 RVA: 0x00213FBE File Offset: 0x002121BE
		public void method_1(ToggleGroup group)
		{
			this.fontStyles_0 = this._headerLabel.fontStyle;
			this.Toggle.group = group;
		}

		// Token: 0x0600E982 RID: 59778 RVA: 0x005B6F18 File Offset: 0x005B5118
		public void method_2(string headerText, int headerSize, [CanBeNull] Sprite sprite, [CanBeNull] GameObject hoverImage)
		{
			this.gameObject_0 = hoverImage;
			this._headerLabel.text = headerText.Localized(null).ToUpper();
			this._headerLabel.fontSize = (float)headerSize;
			bool flag = sprite != null;
			if (this._sizeLabel != null)
			{
				string text = flag ? "___" : string.Empty;
				this._sizeLabel.text = text + this._headerLabel.text + text;
				this._sizeLabel.fontSize = (float)headerSize;
			}
			if (this._iconSprite == null)
			{
				return;
			}
			this._iconSprite.gameObject.SetActive(flag);
			if (flag)
			{
				this._iconSprite.sprite = sprite;
			}
		}

		// Token: 0x0600E983 RID: 59779 RVA: 0x00213FDD File Offset: 0x002121DD
		public void method_3(bool useEllipsis)
		{
			if (!useEllipsis)
			{
				return;
			}
			this._headerLabel.overflowMode = TextOverflowModes.Ellipsis;
			if (this._sizeLabel != null)
			{
				this._sizeLabel.overflowMode = TextOverflowModes.Ellipsis;
			}
		}

		// Token: 0x0600E984 RID: 59780 RVA: 0x005B6FD0 File Offset: 0x005B51D0
		public void method_4(float minWidth)
		{
			LayoutElement component = base.gameObject.GetComponent<LayoutElement>();
			if (component != null)
			{
				component.minWidth = minWidth;
			}
		}

		// Token: 0x0600E985 RID: 59781 RVA: 0x00214009 File Offset: 0x00212209
		public void Highlighted()
		{
			if (this._isBoldOnHover)
			{
				this._headerLabel.fontStyle = (this.fontStyles_0 | FontStyles.Bold);
			}
			if (this.gameObject_0 != null)
			{
				this.gameObject_0.SetActive(true);
			}
		}

		// Token: 0x0600E986 RID: 59782 RVA: 0x00214040 File Offset: 0x00212240
		public void Default()
		{
			this._headerLabel.fontStyle = this.fontStyles_0;
			if (this.gameObject_0 != null)
			{
				this.gameObject_0.SetActive(false);
			}
		}

		// Token: 0x0400B13A RID: 45370
		[SerializeField]
		private TextMeshProUGUI _headerLabel;

		// Token: 0x0400B13B RID: 45371
		[SerializeField]
		private TextMeshProUGUI _sizeLabel;

		// Token: 0x0400B13C RID: 45372
		[SerializeField]
		private Image _iconSprite;

		// Token: 0x0400B13D RID: 45373
		[SerializeField]
		private bool _isBoldOnHover = true;

		// Token: 0x0400B13E RID: 45374
		private GameObject gameObject_0;

		// Token: 0x0400B13F RID: 45375
		public AnimatedToggle Toggle;

		// Token: 0x0400B140 RID: 45376
		private FontStyles fontStyles_0;
	}
}
