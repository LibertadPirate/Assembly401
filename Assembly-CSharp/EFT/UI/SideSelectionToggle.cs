using System;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001F43 RID: 8003
	public class SideSelectionToggle : Toggle
	{
		// Token: 0x0600F6C6 RID: 63174 RVA: 0x0021E486 File Offset: 0x0021C686
		public void Init(Action<EPlayerSide> onSelectedAction)
		{
			this._onSelectedAction = onSelectedAction;
			this.onValueChanged.RemoveAllListeners();
			this.onValueChanged.AddListener(new UnityAction<bool>(this.method_0));
		}

		// Token: 0x0600F6C7 RID: 63175 RVA: 0x0021E4B1 File Offset: 0x0021C6B1
		public void method_0(bool value)
		{
			if (value)
			{
				Action<EPlayerSide> onSelectedAction = this._onSelectedAction;
				if (onSelectedAction != null)
				{
					onSelectedAction(this._side);
				}
			}
			this._sideSelectionToggle.Boolean_0 = value;
		}

		// Token: 0x0600F6C8 RID: 63176 RVA: 0x0021E4D9 File Offset: 0x0021C6D9
		public override void OnPointerEnter([NotNull] PointerEventData eventData)
		{
			base.OnPointerEnter(eventData);
			this._sideSelectionToggle.OnPointerEnter(eventData);
			this.OnHover.Invoke(true);
		}

		// Token: 0x0600F6C9 RID: 63177 RVA: 0x0021E4FA File Offset: 0x0021C6FA
		public override void OnPointerExit([NotNull] PointerEventData eventData)
		{
			base.OnPointerExit(eventData);
			this._sideSelectionToggle.OnPointerExit(eventData);
			this.OnHover.Invoke(false);
		}

		// Token: 0x0400BD2B RID: 48427
		[SerializeField]
		private EPlayerSide _side;

		// Token: 0x0400BD2C RID: 48428
		[SerializeField]
		private AnimatedToggle _sideSelectionToggle;

		// Token: 0x0400BD2D RID: 48429
		[NonSerialized]
		public readonly OnEventClass<bool> OnHover = new OnEventClass<bool>();

		// Token: 0x0400BD2E RID: 48430
		private Action<EPlayerSide> _onSelectedAction;
	}
}
