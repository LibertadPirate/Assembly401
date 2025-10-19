using System;
using System.Collections.Generic;
using System.Threading;
using Diz.Binding;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI
{
	// Token: 0x02001DAF RID: 7599
	[UsedImplicitly]
	[ExecuteInEditMode]
	public class DefaultUiButtonNewStyle : UIElement, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler
	{
		// Token: 0x170027FD RID: 10237
		// (get) Token: 0x0600E8B8 RID: 59576 RVA: 0x002135CC File Offset: 0x002117CC
		public IBindableEvent OnClick
		{
			get
			{
				return this.bindableEvent_0;
			}
		}

		// Token: 0x170027FE RID: 10238
		// (get) Token: 0x0600E8B9 RID: 59577 RVA: 0x002135D4 File Offset: 0x002117D4
		public bool Boolean_0
		{
			get
			{
				return !this.cancellationToken_0.IsCancellationRequested;
			}
		}

		// Token: 0x170027FF RID: 10239
		// (get) Token: 0x0600E8BA RID: 59578 RVA: 0x005B39EC File Offset: 0x005B1BEC
		public CanvasGroup CanvasGroup
		{
			get
			{
				if (!(this.canvasGroup_0 != null))
				{
					return this.canvasGroup_0 = base.gameObject.GetOrAddComponent<CanvasGroup>();
				}
				return this.canvasGroup_0;
			}
		}

		// Token: 0x0600E8BB RID: 59579 RVA: 0x005B3A24 File Offset: 0x005B1C24
		public void SetLabel(string label)
		{
			foreach (TMP_Text tmp_Text in this._labels)
			{
				tmp_Text.text = label;
			}
		}

		// Token: 0x0600E8BC RID: 59580 RVA: 0x005B3A78 File Offset: 0x005B1C78
		public void SetAvailability(bool interactive, string tooltip = null)
		{
			if (this.bool_2 == interactive && tooltip == this.string_0)
			{
				return;
			}
			if (this.Boolean_0 && tooltip != this.string_0)
			{
				ItemUiContext.Instance.Tooltip.Close();
			}
			this.bool_2 = interactive;
			this.string_0 = tooltip;
			if (!this.bool_2)
			{
				this.bool_1 = false;
			}
			this.method_0();
		}

		// Token: 0x0600E8BD RID: 59581 RVA: 0x005B3AE8 File Offset: 0x005B1CE8
		public void method_0()
		{
			DefaultUiButtonNewStyle.EButtonState ebuttonState;
			if (!this.bool_2)
			{
				ebuttonState = DefaultUiButtonNewStyle.EButtonState.Disabled;
			}
			else if (!this.bool_0)
			{
				ebuttonState = DefaultUiButtonNewStyle.EButtonState.Normal;
			}
			else if (this.bool_1)
			{
				ebuttonState = DefaultUiButtonNewStyle.EButtonState.Pressed;
			}
			else
			{
				ebuttonState = DefaultUiButtonNewStyle.EButtonState.Hover;
			}
			foreach (KeyValuePair<DefaultUiButtonNewStyle.EButtonState, List<GameObject>> keyValuePair in this._states)
			{
				DefaultUiButtonNewStyle.EButtonState ebuttonState2;
				List<GameObject> list;
				keyValuePair.Deconstruct(out ebuttonState2, out list);
				DefaultUiButtonNewStyle.EButtonState ebuttonState3 = ebuttonState2;
				List<GameObject> list2 = list;
				if (ebuttonState3 != ebuttonState)
				{
					foreach (GameObject gameObject in list2)
					{
						if (gameObject != null)
						{
							gameObject.SetActive(false);
						}
						else if (Application.isPlaying)
						{
							Debug.LogError(string.Format("stateObject for state {0} is null for object {1}", ebuttonState3, base.gameObject.name));
						}
					}
				}
			}
			foreach (GameObject gameObject2 in this._states[ebuttonState])
			{
				if (gameObject2 != null)
				{
					gameObject2.SetActive(true);
				}
				else if (Application.isPlaying)
				{
					Debug.LogError(string.Format("stateObject for state {0} is null for object {1}", ebuttonState, base.gameObject.name));
				}
			}
			if (this.Boolean_0 && !this.bool_0)
			{
				ItemUiContext.Instance.Tooltip.Close();
				return;
			}
			if (!this.Boolean_0 && this.bool_0 && !this.string_0.IsNullOrEmpty())
			{
				this.cancellationToken_0 = ItemUiContext.Instance.Tooltip.Show(this.string_0, null, 0f, null);
			}
		}

		// Token: 0x0600E8BE RID: 59582 RVA: 0x002135E4 File Offset: 0x002117E4
		public void OnPointerDown(PointerEventData eventData)
		{
			if (!this.bool_2)
			{
				return;
			}
			this.bool_1 = true;
			this.method_0();
		}

		// Token: 0x0600E8BF RID: 59583 RVA: 0x002135FC File Offset: 0x002117FC
		public void OnPointerUp(PointerEventData eventData)
		{
			if (this.bool_1)
			{
				this.bindableEvent_0.Invoke();
			}
			this.bool_1 = false;
			this.method_0();
		}

		// Token: 0x0600E8C0 RID: 59584 RVA: 0x0021361E File Offset: 0x0021181E
		public void OnPointerEnter(PointerEventData eventData)
		{
			this.bool_0 = true;
			this.method_0();
		}

		// Token: 0x0600E8C1 RID: 59585 RVA: 0x0021362D File Offset: 0x0021182D
		public void OnPointerExit(PointerEventData eventData)
		{
			this.bool_0 = false;
			this.bool_1 = false;
			this.method_0();
		}

		// Token: 0x0600E8C2 RID: 59586 RVA: 0x00213643 File Offset: 0x00211843
		[UsedImplicitly]
		public void OnDisable()
		{
			this.bool_0 = false;
			this.bool_1 = false;
		}

		// Token: 0x0600E8C3 RID: 59587 RVA: 0x00213653 File Offset: 0x00211853
		[UsedImplicitly]
		public void OnEnable()
		{
			this.method_0();
		}

		// Token: 0x0400B05C RID: 45148
		[SerializeField]
		private Dictionary<DefaultUiButtonNewStyle.EButtonState, List<GameObject>> _states;

		// Token: 0x0400B05D RID: 45149
		[SerializeField]
		private List<TMP_Text> _labels;

		// Token: 0x0400B05E RID: 45150
		private bool bool_0;

		// Token: 0x0400B05F RID: 45151
		private bool bool_1;

		// Token: 0x0400B060 RID: 45152
		private bool bool_2 = true;

		// Token: 0x0400B061 RID: 45153
		private string string_0;

		// Token: 0x0400B062 RID: 45154
		private CancellationToken cancellationToken_0 = new CancellationToken(true);

		// Token: 0x0400B063 RID: 45155
		private CanvasGroup canvasGroup_0;

		// Token: 0x0400B064 RID: 45156
		private BindableEvent bindableEvent_0 = new BindableEvent();

		// Token: 0x020033F5 RID: 13301
		[UsedImplicitly]
		public enum EButtonState
		{
			// Token: 0x040114C6 RID: 70854
			Normal,
			// Token: 0x040114C7 RID: 70855
			Hover,
			// Token: 0x040114C8 RID: 70856
			Pressed,
			// Token: 0x040114C9 RID: 70857
			Disabled
		}
	}
}
