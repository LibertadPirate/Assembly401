using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using Diz.Binding;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001E8B RID: 7819
	public class SimpleContextMenu : UIElement, IPointerExitHandler, IEventSystemHandler
	{
		// Token: 0x140003EA RID: 1002
		// (add) Token: 0x0600F12D RID: 61741 RVA: 0x005D6918 File Offset: 0x005D4B18
		// (remove) Token: 0x0600F12E RID: 61742 RVA: 0x005D6950 File Offset: 0x005D4B50
		public event Action<PointerEventData> OnMouseExit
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

		// Token: 0x170028EF RID: 10479
		// (set) Token: 0x0600F12F RID: 61743 RVA: 0x00219E91 File Offset: 0x00218091
		public SimpleContextMenu SubMenuTemplate
		{
			set
			{
				this._interactionButtonsContainer.SubMenuTemplate = value;
			}
		}

		// Token: 0x0600F130 RID: 61744 RVA: 0x00219E9F File Offset: 0x0021809F
		public virtual void Show<T>(Vector2 position, ItemInfoInteractionsAbstractClass<T> contextInteractions, IReadOnlyDictionary<T, string> names = null, Item item = null) where T : struct, Enum
		{
			this.method_0<T>(position, contextInteractions, names, null, item);
		}

		// Token: 0x0600F131 RID: 61745 RVA: 0x00219EAD File Offset: 0x002180AD
		public virtual void Show<T>(Vector2 position, ItemInfoInteractionsAbstractClass<T> contextInteractions, IReadOnlyDictionary<T, string> names, IReadOnlyDictionary<T, Sprite> icons) where T : struct, Enum
		{
			this.method_0<T>(position, contextInteractions, names, icons, null);
		}

		// Token: 0x0600F132 RID: 61746 RVA: 0x00219EBB File Offset: 0x002180BB
		public void OnPointerExit(PointerEventData eventData)
		{
			Action<PointerEventData> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(eventData);
		}

		// Token: 0x0600F133 RID: 61747 RVA: 0x005D6988 File Offset: 0x005D4B88
		public void method_0<T>(Vector2 position, ItemInfoInteractionsAbstractClass<T> contextInteractions, IReadOnlyDictionary<T, string> names, IReadOnlyDictionary<T, Sprite> icons, Item item) where T : struct, Enum
		{
			SimpleContextMenu.Class3009<T> @class = new SimpleContextMenu.Class3009<T>();
			@class.contextInteractions = contextInteractions;
			@class.simpleContextMenu_0 = this;
			if (!@class.contextInteractions.HasInteractions)
			{
				return;
			}
			this.UI.Dispose();
			this.UI.AddDisposable<InteractionButtonsContainer>(this._interactionButtonsContainer);
			base.ShowGameObject();
			this._interactionButtonsContainer.Show<T>(@class.contextInteractions, names, null, item, icons, true);
			@class.contextInteractions.OnCloseRequired += this.Close;
			this.UI.AddDisposable(new Action(@class.method_0));
			ContextInteractionsAbstractClass contextInteractionsAbstractClass = @class.contextInteractions as ContextInteractionsAbstractClass;
			if (contextInteractionsAbstractClass == null)
			{
				ContextInteractionsClass contextInteractionsClass = @class.contextInteractions as ContextInteractionsClass;
				if (contextInteractionsClass != null)
				{
					this.UI.AddDisposable(contextInteractionsClass.SubscribeOnClose());
				}
			}
			else
			{
				this.UI.AddDisposable(contextInteractionsAbstractClass.SubscribeOnClose());
			}
			base.transform.position = position;
			this.CorrectPosition(default(MarginsStruct));
		}

		// Token: 0x0600F134 RID: 61748 RVA: 0x00219ECE File Offset: 0x002180CE
		public void Update()
		{
			if (Input.GetMouseButtonUp(0) || Input.GetMouseButtonUp(1) || Input.GetMouseButtonUp(2))
			{
				this.Close();
			}
		}

		// Token: 0x0600F135 RID: 61749 RVA: 0x00219EEE File Offset: 0x002180EE
		public override void Close()
		{
			base.Close();
			this.OnMenuClosed.Invoke();
		}

		// Token: 0x0600F136 RID: 61750 RVA: 0x00219F01 File Offset: 0x00218101
		public override void CorrectPosition(MarginsStruct margins = default(MarginsStruct))
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)base.transform);
			base.CorrectPosition(margins);
		}

		// Token: 0x0400B7EC RID: 47084
		[SerializeField]
		private InteractionButtonsContainer _interactionButtonsContainer;

		// Token: 0x0400B7ED RID: 47085
		[CompilerGenerated]
		private Action<PointerEventData> action_0;

		// Token: 0x0400B7EE RID: 47086
		[NonSerialized]
		public readonly BindableEvent OnMenuClosed = new BindableEvent();

		// Token: 0x0200357C RID: 13692
		[CompilerGenerated]
		public class Class3009<T> where T : struct, Enum
		{
			// Token: 0x06014EDC RID: 85724 RVA: 0x0025B370 File Offset: 0x00259570
			public void method_0()
			{
				this.contextInteractions.OnCloseRequired -= this.simpleContextMenu_0.Close;
			}

			// Token: 0x04011A1A RID: 72218
			public ItemInfoInteractionsAbstractClass<T> contextInteractions;

			// Token: 0x04011A1B RID: 72219
			public SimpleContextMenu simpleContextMenu_0;
		}
	}
}
