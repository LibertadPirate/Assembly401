using System;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001D99 RID: 7577
	public class ButtonWithHint : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
	{
		// Token: 0x0600E807 RID: 59399 RVA: 0x002129CD File Offset: 0x00210BCD
		public void Awake()
		{
			this._button.onClick.AddListener(new UnityAction(this.method_0));
		}

		// Token: 0x0600E808 RID: 59400 RVA: 0x002129EB File Offset: 0x00210BEB
		public void Show(Action onClick)
		{
			this.action_0 = onClick;
			this._label.text = this._label.text.Localized(null);
			this._label.gameObject.SetActive(false);
		}

		// Token: 0x0600E809 RID: 59401 RVA: 0x00212A21 File Offset: 0x00210C21
		public void OnPointerEnter([NotNull] PointerEventData eventData)
		{
			this._label.gameObject.SetActive(true);
		}

		// Token: 0x0600E80A RID: 59402 RVA: 0x00212A34 File Offset: 0x00210C34
		public void OnPointerExit([NotNull] PointerEventData eventData)
		{
			this._label.gameObject.SetActive(false);
		}

		// Token: 0x0600E80C RID: 59404 RVA: 0x00212A4F File Offset: 0x00210C4F
		[CompilerGenerated]
		public void method_0()
		{
			Action action = this.action_0;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x0400AFB6 RID: 44982
		[SerializeField]
		private Button _button;

		// Token: 0x0400AFB7 RID: 44983
		[SerializeField]
		private TextMeshProUGUI _label;

		// Token: 0x0400AFB8 RID: 44984
		private Action action_0;
	}
}
