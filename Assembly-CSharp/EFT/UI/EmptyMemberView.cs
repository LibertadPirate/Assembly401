using System;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001DF3 RID: 7667
	public class EmptyMemberView : ButtonFeedback
	{
		// Token: 0x140003CF RID: 975
		// (add) Token: 0x0600EB02 RID: 60162 RVA: 0x005BC40C File Offset: 0x005BA60C
		// (remove) Token: 0x0600EB03 RID: 60163 RVA: 0x005BC444 File Offset: 0x005BA644
		public event Action<PointerEventData> OnClick
		{
			[CompilerGenerated]
			add
			{
				Action<PointerEventData> action = this.action_0;
				Action<PointerEventData> action2;
				do
				{
					action2 = action;
					Action<PointerEventData> value2 = (Action<PointerEventData>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<PointerEventData>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<PointerEventData> action = this.action_0;
				Action<PointerEventData> action2;
				do
				{
					action2 = action;
					Action<PointerEventData> value2 = (Action<PointerEventData>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<PointerEventData>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x0600EB04 RID: 60164 RVA: 0x002150E6 File Offset: 0x002132E6
		public void Show()
		{
			base.ShowGameObject();
			this.method_1(false);
		}

		// Token: 0x0600EB05 RID: 60165 RVA: 0x002150F5 File Offset: 0x002132F5
		public override void OnPointerClick(PointerEventData eventData)
		{
			base.OnPointerClick(eventData);
			Action<PointerEventData> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(eventData);
		}

		// Token: 0x0600EB06 RID: 60166 RVA: 0x005BC47C File Offset: 0x005BA67C
		public void method_1(bool hover)
		{
			this._bgImage.sprite = (hover ? this._bgHoverSprite : this._bgIdleSprite);
			this._borderImage.sprite = (hover ? this._borderHoverSprite : this._borderIdleSprite);
			this._plusImage.color = (hover ? this._hoverPlusColor : this._idlePlusColor);
		}

		// Token: 0x0600EB07 RID: 60167 RVA: 0x0021510F File Offset: 0x0021330F
		public override void PointerEnterHandler()
		{
			base.PointerEnterHandler();
			this.method_1(true);
		}

		// Token: 0x0600EB08 RID: 60168 RVA: 0x0021511E File Offset: 0x0021331E
		public override void PointerExitHandler()
		{
			base.PointerExitHandler();
			this.method_1(false);
		}

		// Token: 0x0400B2A5 RID: 45733
		[CompilerGenerated]
		private Action<PointerEventData> action_0;

		// Token: 0x0400B2A6 RID: 45734
		[SerializeField]
		private Image _bgImage;

		// Token: 0x0400B2A7 RID: 45735
		[SerializeField]
		private Sprite _bgIdleSprite;

		// Token: 0x0400B2A8 RID: 45736
		[SerializeField]
		private Sprite _bgHoverSprite;

		// Token: 0x0400B2A9 RID: 45737
		[SerializeField]
		private Image _borderImage;

		// Token: 0x0400B2AA RID: 45738
		[SerializeField]
		private Sprite _borderIdleSprite;

		// Token: 0x0400B2AB RID: 45739
		[SerializeField]
		private Sprite _borderHoverSprite;

		// Token: 0x0400B2AC RID: 45740
		[SerializeField]
		private Image _plusImage;

		// Token: 0x0400B2AD RID: 45741
		[SerializeField]
		private Color _idlePlusColor;

		// Token: 0x0400B2AE RID: 45742
		[SerializeField]
		private Color _hoverPlusColor;
	}
}
