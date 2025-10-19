using System;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI
{
	// Token: 0x02001EA7 RID: 7847
	public class HoverTooltipArea : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
	{
		// Token: 0x170028F4 RID: 10484
		// (get) Token: 0x0600F1E5 RID: 61925 RVA: 0x005D8FAC File Offset: 0x005D71AC
		public float? Nullable_0
		{
			get
			{
				if (!this._limitTooltipWidth)
				{
					return new float?(-1f);
				}
				return null;
			}
		}

		// Token: 0x170028F5 RID: 10485
		// (get) Token: 0x0600F1E6 RID: 61926 RVA: 0x0021A78A File Offset: 0x0021898A
		public string String_0
		{
			get
			{
				Func<string> func = this.func_0;
				string result;
				if (func != null)
				{
					if ((result = func()) != null)
					{
						return result;
					}
				}
				result = this._message;
				return result;
			}
		}

		// Token: 0x170028F6 RID: 10486
		// (get) Token: 0x0600F1E7 RID: 61927 RVA: 0x0021A7A8 File Offset: 0x002189A8
		public string String_1
		{
			get
			{
				if (!this.bool_0)
				{
					return this.String_0.Localized(null);
				}
				return this.String_0;
			}
		}

		// Token: 0x170028F7 RID: 10487
		// (get) Token: 0x0600F1E8 RID: 61928 RVA: 0x005D8FD8 File Offset: 0x005D71D8
		public CanvasGroup CanvasGroup
		{
			get
			{
				if (!this.canvasGroup_0)
				{
					return this.canvasGroup_0 = base.GetComponent<CanvasGroup>();
				}
				return this.canvasGroup_0;
			}
		}

		// Token: 0x0600F1E9 RID: 61929 RVA: 0x0021A7C5 File Offset: 0x002189C5
		public void Awake()
		{
			this.simpleTooltip_0 = ItemUiContext.Instance.Tooltip;
			this.simpleTooltip_0.Close();
			this.bool_1 = false;
		}

		// Token: 0x0600F1EA RID: 61930 RVA: 0x0021A7E9 File Offset: 0x002189E9
		public void Init(SimpleTooltip tooltip, string text, bool rawText = false)
		{
			this.simpleTooltip_0 = tooltip;
			this.SetMessageText(text, rawText);
		}

		// Token: 0x0600F1EB RID: 61931 RVA: 0x0021A7FA File Offset: 0x002189FA
		public void SetMessageText(string text, bool rawText = false)
		{
			this._message = text;
			this.func_0 = null;
			this.bool_0 = rawText;
			if (this.bool_1)
			{
				this.Show();
			}
		}

		// Token: 0x0600F1EC RID: 61932 RVA: 0x0021A81F File Offset: 0x00218A1F
		public void SetMessageText(Func<string> textGetter)
		{
			this._message = string.Empty;
			this.bool_0 = true;
			this.func_0 = textGetter;
			if (this.bool_1)
			{
				this.Show();
			}
		}

		// Token: 0x0600F1ED RID: 61933 RVA: 0x0021A848 File Offset: 0x00218A48
		public void SetUnlockStatus(bool value)
		{
			base.enabled = !value;
			this.CanvasGroup.SetUnlockStatus(value, false);
		}

		// Token: 0x0600F1EE RID: 61934 RVA: 0x0021A861 File Offset: 0x00218A61
		public void OnPointerEnter([NotNull] PointerEventData eventData)
		{
			if (!string.IsNullOrEmpty(this.String_0))
			{
				this.Show();
				this.bool_1 = true;
			}
		}

		// Token: 0x0600F1EF RID: 61935 RVA: 0x0021A87D File Offset: 0x00218A7D
		public void OnPointerExit([NotNull] PointerEventData eventData)
		{
			this.bool_1 = false;
			this.simpleTooltip_0.Close();
		}

		// Token: 0x0600F1F0 RID: 61936 RVA: 0x005D9008 File Offset: 0x005D7208
		public void Show()
		{
			Vector2? offset = this._customOffset ? new Vector2?(this._offset) : null;
			this.simpleTooltip_0.Show(this.String_1, offset, this._delay, this.Nullable_0);
		}

		// Token: 0x0600F1F1 RID: 61937 RVA: 0x0021A891 File Offset: 0x00218A91
		public void OnApplicationFocus(bool inFocus)
		{
			this.OnDisable();
		}

		// Token: 0x0600F1F2 RID: 61938 RVA: 0x0021A899 File Offset: 0x00218A99
		public void OnDisable()
		{
			this.bool_1 = false;
			if (this.simpleTooltip_0 != null && this.simpleTooltip_0.isActiveAndEnabled)
			{
				this.simpleTooltip_0.Close();
			}
		}

		// Token: 0x0400B882 RID: 47234
		[SerializeField]
		private string _message = string.Empty;

		// Token: 0x0400B883 RID: 47235
		[SerializeField]
		private float _delay;

		// Token: 0x0400B884 RID: 47236
		[SerializeField]
		private bool _limitTooltipWidth = true;

		// Token: 0x0400B885 RID: 47237
		[SerializeField]
		private bool _customOffset;

		// Token: 0x0400B886 RID: 47238
		[SerializeField]
		private Vector2 _offset;

		// Token: 0x0400B887 RID: 47239
		private Func<string> func_0;

		// Token: 0x0400B888 RID: 47240
		private SimpleTooltip simpleTooltip_0;

		// Token: 0x0400B889 RID: 47241
		private CanvasGroup canvasGroup_0;

		// Token: 0x0400B88A RID: 47242
		private bool bool_0;

		// Token: 0x0400B88B RID: 47243
		private bool bool_1;
	}
}
