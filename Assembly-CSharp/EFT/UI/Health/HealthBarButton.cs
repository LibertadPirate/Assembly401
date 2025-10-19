using System;
using EFT.HealthSystem;
using EFT.UI.DragAndDrop;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI.Health
{
	// Token: 0x02002060 RID: 8288
	public class HealthBarButton : UIElement, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IDropHandler, IPointerClickHandler
	{
		// Token: 0x060101DA RID: 66010 RVA: 0x00227279 File Offset: 0x00225479
		public void Show(IHealthController healthController, EBodyPart bodyPart)
		{
			base.ShowGameObject();
			this.ebodyPart_0 = bodyPart;
			this.ihealthController_0 = healthController;
			this.itemUiContext_0 = ItemUiContext.Instance;
		}

		// Token: 0x060101DB RID: 66011 RVA: 0x006148B8 File Offset: 0x00612AB8
		public void OnPointerEnter([NotNull] PointerEventData eventData)
		{
			ItemView itemView = (eventData.pointerDrag == null) ? null : eventData.pointerDrag.GetComponent<ItemView>();
			if (itemView == null)
			{
				return;
			}
			if (this.ihealthController_0.CanApplyItem(itemView.Item, this.ebodyPart_0))
			{
				this._animator.SetTrigger(HealthBarButton.int_0);
			}
		}

		// Token: 0x060101DC RID: 66012 RVA: 0x00614918 File Offset: 0x00612B18
		public void OnDrop([NotNull] PointerEventData eventData)
		{
			ItemView component = eventData.pointerDrag.GetComponent<ItemView>();
			if (component == null)
			{
				return;
			}
			this.method_0();
			this.ihealthController_0.ApplyItem(component.Item, this.ebodyPart_0, null);
		}

		// Token: 0x060101DD RID: 66013 RVA: 0x0022729A File Offset: 0x0022549A
		public void method_0()
		{
			this._animator.SetTrigger(HealthBarButton.int_1);
		}

		// Token: 0x060101DE RID: 66014 RVA: 0x002272AC File Offset: 0x002254AC
		public void OnPointerExit([NotNull] PointerEventData eventData)
		{
			this.method_0();
		}

		// Token: 0x060101DF RID: 66015 RVA: 0x002272B4 File Offset: 0x002254B4
		public void OnPointerClick(PointerEventData eventData)
		{
			PointerEventData.InputButton button = eventData.button;
		}

		// Token: 0x0400C609 RID: 50697
		private static readonly int int_0 = Animator.StringToHash("Highlighted");

		// Token: 0x0400C60A RID: 50698
		private static readonly int int_1 = Animator.StringToHash("Normal");

		// Token: 0x0400C60B RID: 50699
		[SerializeField]
		private Animator _animator;

		// Token: 0x0400C60C RID: 50700
		private EBodyPart ebodyPart_0;

		// Token: 0x0400C60D RID: 50701
		private IHealthController ihealthController_0;

		// Token: 0x0400C60E RID: 50702
		private ItemUiContext itemUiContext_0;
	}
}
