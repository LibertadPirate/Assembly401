using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI
{
	// Token: 0x02001E40 RID: 7744
	public class InteractionButtonsContainer : UIElement, ISubInteractions, IPointerExitHandler, IEventSystemHandler
	{
		// Token: 0x140003DD RID: 989
		// (add) Token: 0x0600EDCC RID: 60876 RVA: 0x005C7D20 File Offset: 0x005C5F20
		// (remove) Token: 0x0600EDCD RID: 60877 RVA: 0x005C7D58 File Offset: 0x005C5F58
		public event Action Event_0
		{
			[CompilerGenerated]
			add
			{
				Action action = this.action_0;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.action_0;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x0600EDCE RID: 60878 RVA: 0x0021769D File Offset: 0x0021589D
		public void OnDisable()
		{
			this.UI.Dispose();
		}

		// Token: 0x0600EDCF RID: 60879 RVA: 0x002176AA File Offset: 0x002158AA
		public void Awake()
		{
			this.bool_0 = (this._background != null && this._background.activeSelf);
			if (this.bool_0)
			{
				this._background.SetActive(false);
			}
		}

		// Token: 0x0600EDD0 RID: 60880 RVA: 0x002176E2 File Offset: 0x002158E2
		public void Update()
		{
			if (this.bool_2)
			{
				Action action = this.action_0;
				if (action == null)
				{
					return;
				}
				action();
			}
		}

		// Token: 0x0600EDD1 RID: 60881 RVA: 0x005C7D90 File Offset: 0x005C5F90
		public void Show<T>(ItemInfoInteractionsAbstractClass<T> contextInteractions, IReadOnlyDictionary<T, string> names = null, List<T> prohibitedInteractions = null, Item item = null, IReadOnlyDictionary<T, Sprite> icons = null, bool autoClose = true) where T : struct, Enum
		{
			InteractionButtonsContainer.Class2903<T> @class = new InteractionButtonsContainer.Class2903<T>();
			@class.contextInteractions = contextInteractions;
			@class.interactionButtonsContainer_0 = this;
			@class.prohibitedInteractions = prohibitedInteractions;
			@class.names = names;
			@class.icons = icons;
			@class.autoClose = autoClose;
			this.UI.Dispose();
			if (this.SubMenuContainer == null)
			{
				this.SubMenuContainer = base.transform;
			}
			this.bool_1 = @class.contextInteractions.HasIcons;
			@class.names = (@class.names ?? @class.contextInteractions.CustomNames);
			base.ShowGameObject();
			@class.method_4();
			this.UI.AddDisposable(@class.contextInteractions.SubscribeOnRedraw());
			ContextInteractionsAbstractClass contextInteractionsAbstractClass = @class.contextInteractions as ContextInteractionsAbstractClass;
			if (contextInteractionsAbstractClass != null && item is MedsItemClass)
			{
				this.UI.AddDisposable(contextInteractionsAbstractClass.SubscribeOnEffectsChange(new Action<IEffect>(@class.method_0)));
			}
			@class.contextInteractions.OnRedrawRequired += @class.method_3;
			this.UI.AddDisposable(new Action(@class.method_1));
			this.Event_0 += @class.method_4;
			this.UI.AddDisposable(new Action(@class.method_2));
			this.UI.AddDisposable<AddViewListClass>(this.addViewListClass);
			this.UI.AddDisposable<AddViewListClass>(this.addViewListClass_1);
		}

		// Token: 0x0600EDD2 RID: 60882 RVA: 0x005C7EF4 File Offset: 0x005C60F4
		public SimpleContextMenuButton method_0<T>(T key, string caption, [CanBeNull] Sprite sprite, [CanBeNull] Action onButtonClicked, [CanBeNull] Action onMouseHover = null, bool subMenu = false, bool autoClose = true) where T : Enum
		{
			string key2 = key.ToString();
			SimpleContextMenuButton template = this._buttonTemplate;
			if (this._specifiedButtons != null)
			{
				template = this._specifiedButtons.GetSpecifiedButton<T>(key, this._buttonTemplate);
			}
			return this.method_1(key2, caption, template, this._buttonsContainer, sprite, onButtonClicked, onMouseHover, subMenu, autoClose);
		}

		// Token: 0x0600EDD3 RID: 60883 RVA: 0x005C7F50 File Offset: 0x005C6150
		public SimpleContextMenuButton method_1(string key, string caption, SimpleContextMenuButton template, RectTransform container, [CanBeNull] Sprite sprite, [CanBeNull] Action onButtonClicked, [CanBeNull] Action onMouseHover, bool subMenu = false, bool autoClose = true)
		{
			InteractionButtonsContainer.Class2904 @class = new InteractionButtonsContainer.Class2904();
			@class.autoClose = autoClose;
			@class.interactionButtonsContainer_0 = this;
			@class.onButtonClicked = onButtonClicked;
			@class.onMouseHover = onMouseHover;
			string imageText = key.ToUpper();
			SimpleContextMenuButton simpleContextMenuButton = template.SingleInstance ? template : UnityEngine.Object.Instantiate<SimpleContextMenuButton>(template, container);
			simpleContextMenuButton.Transform.SetAsLastSibling();
			simpleContextMenuButton.Show(caption, imageText, sprite, new Action(@class.method_0), new Action(@class.method_1), subMenu, !this.bool_1);
			return simpleContextMenuButton;
		}

		// Token: 0x0600EDD4 RID: 60884 RVA: 0x005C7FD4 File Offset: 0x005C61D4
		public void OnPointerExit(PointerEventData eventData)
		{
			if (this.simpleContextMenu_0 == null)
			{
				return;
			}
			if (eventData.pointerCurrentRaycast.gameObject != null)
			{
				Transform transform = eventData.pointerCurrentRaycast.gameObject.transform;
				Transform transform2 = this.simpleContextMenu_0.transform;
				if (transform.IsChildOf(transform2) || transform == transform2 || transform.IsChildOf(base.transform) || transform == base.transform)
				{
					return;
				}
			}
			this.method_4();
		}

		// Token: 0x0600EDD5 RID: 60885 RVA: 0x005C805C File Offset: 0x005C625C
		public void method_2<T>(T interaction, ItemInfoInteractionsAbstractClass<T> contextInteractions, string caption, [CanBeNull] Sprite sprite, bool autoClose) where T : struct, Enum
		{
			InteractionButtonsContainer.Class2905<T> @class = new InteractionButtonsContainer.Class2905<T>();
			@class.interactionButtonsContainer_0 = this;
			@class.contextInteractions = contextInteractions;
			@class.interaction = interaction;
			@class.button = null;
			@class.button = this.method_0<T>(@class.interaction, caption, sprite, new Action(@class.method_1), new Action(@class.method_0), @class.contextInteractions.HasSubInteractions(@class.interaction), autoClose);
			@class.button.SetButtonInteraction(@class.contextInteractions.IsInteractive(@class.interaction));
			this.method_5(@class.button);
		}

		// Token: 0x0600EDD6 RID: 60886 RVA: 0x005C80F4 File Offset: 0x005C62F4
		public void method_3(DynamicInteractionClass interaction)
		{
			SimpleContextMenuButton simpleContextMenuButton = this.method_1(interaction.Key, interaction.Key, this._buttonTemplate, this._buttonsContainer, interaction.Icon, new Action(interaction.Execute), new Action(this.method_4), false, true);
			simpleContextMenuButton.SetButtonInteraction(SuccessfulResult.New);
			this.method_5(simpleContextMenuButton);
		}

		// Token: 0x0600EDD7 RID: 60887 RVA: 0x005C8154 File Offset: 0x005C6354
		public void SetSubInteractions<T>(ItemInfoInteractionsAbstractClass<T> contextInteractions) where T : struct, Enum
		{
			InteractionButtonsContainer.Class2906<T> @class = new InteractionButtonsContainer.Class2906<T>();
			@class.interactionButtonsContainer_0 = this;
			if (this.simpleContextMenu_0 == null)
			{
				@class.subMenuButton = this.simpleContextMenuButton_0;
				this.simpleContextMenu_0 = UnityEngine.Object.Instantiate<SimpleContextMenu>(this.SubMenuTemplate, this.SubMenuContainer, false);
				this.simpleContextMenu_0.SubMenuTemplate = this.SubMenuTemplate;
				this.simpleContextMenu_0.OnMouseExit += this.OnPointerExit;
				this.addViewListClass_1.AddDisposable(new Action(@class.method_0));
			}
			else
			{
				this.simpleContextMenu_0.transform.SetAsLastSibling();
			}
			this.simpleContextMenuButton_0.Blocked = true;
			RectTransform rectTransform = (RectTransform)this.simpleContextMenuButton_0.transform;
			Vector2 size = rectTransform.rect.size;
			Vector2 vector = size - size * rectTransform.pivot;
			vector = rectTransform.TransformPoint(vector);
			this.simpleContextMenu_0.Show<T>(vector, contextInteractions, null, null);
			RectTransform rectTransform2 = (RectTransform)this.simpleContextMenu_0.transform;
			if (!(rectTransform2.position.x - vector.x).IsZero())
			{
				float num = (size.x + rectTransform2.rect.size.x) * rectTransform2.lossyScale.x;
				vector.x -= num;
				vector.y = rectTransform2.position.y;
				rectTransform2.position = vector;
			}
		}

		// Token: 0x0600EDD8 RID: 60888 RVA: 0x002176FC File Offset: 0x002158FC
		public void method_4()
		{
			this.addViewListClass_1.Dispose();
		}

		// Token: 0x0600EDD9 RID: 60889 RVA: 0x005C82D8 File Offset: 0x005C64D8
		public void method_5(SimpleContextMenuButton button)
		{
			InteractionButtonsContainer.Class2907 @class = new InteractionButtonsContainer.Class2907();
			@class.button = button;
			this.addViewListClass.AddDisposable(new Action(@class.method_0));
		}

		// Token: 0x0400B4DB RID: 46299
		private const string string_0 = "Characteristics/Icons/";

		// Token: 0x0400B4DC RID: 46300
		[CompilerGenerated]
		private Action action_0;

		// Token: 0x0400B4DD RID: 46301
		[SerializeField]
		public SimpleContextMenu SubMenuTemplate;

		// Token: 0x0400B4DE RID: 46302
		[SerializeField]
		public Transform SubMenuContainer;

		// Token: 0x0400B4DF RID: 46303
		[SerializeField]
		private SimpleContextMenuButton _buttonTemplate;

		// Token: 0x0400B4E0 RID: 46304
		[SerializeField]
		private RectTransform _buttonsContainer;

		// Token: 0x0400B4E1 RID: 46305
		[SerializeField]
		private GameObject _background;

		// Token: 0x0400B4E2 RID: 46306
		[SerializeField]
		private SimpleSpecifiedContextButtons _specifiedButtons;

		// Token: 0x0400B4E3 RID: 46307
		private AddViewListClass addViewListClass = new AddViewListClass();

		// Token: 0x0400B4E4 RID: 46308
		private AddViewListClass addViewListClass_1 = new AddViewListClass();

		// Token: 0x0400B4E5 RID: 46309
		private bool bool_0;

		// Token: 0x0400B4E6 RID: 46310
		private SimpleContextMenu simpleContextMenu_0;

		// Token: 0x0400B4E7 RID: 46311
		private SimpleContextMenuButton simpleContextMenuButton_0;

		// Token: 0x0400B4E8 RID: 46312
		private bool bool_1;

		// Token: 0x0400B4E9 RID: 46313
		private bool bool_2;

		// Token: 0x020034D0 RID: 13520
		[CompilerGenerated]
		public class Class2903<T> where T : struct, Enum
		{
			// Token: 0x06014CB9 RID: 85177 RVA: 0x00259C76 File Offset: 0x00257E76
			public void method_0(IEffect effect)
			{
				if (effect is GInterface376)
				{
					this.method_3();
				}
			}

			// Token: 0x06014CBA RID: 85178 RVA: 0x00259C86 File Offset: 0x00257E86
			public void method_1()
			{
				this.contextInteractions.OnRedrawRequired -= this.method_3;
			}

			// Token: 0x06014CBB RID: 85179 RVA: 0x00259C9F File Offset: 0x00257E9F
			public void method_2()
			{
				this.interactionButtonsContainer_0.Event_0 -= this.method_4;
			}

			// Token: 0x06014CBC RID: 85180 RVA: 0x00259CB8 File Offset: 0x00257EB8
			public void method_3()
			{
				this.interactionButtonsContainer_0.bool_2 = true;
			}

			// Token: 0x06014CBD RID: 85181 RVA: 0x006FCB6C File Offset: 0x006FAD6C
			public void method_4()
			{
				if (this.interactionButtonsContainer_0.bool_2)
				{
					this.interactionButtonsContainer_0.bool_2 = false;
				}
				this.interactionButtonsContainer_0.addViewListClass.Dispose();
				bool active = false;
				foreach (T t in this.contextInteractions.AllInteractions)
				{
					if ((this.prohibitedInteractions == null || !this.prohibitedInteractions.Contains(t)) && this.contextInteractions.IsActive(t))
					{
						active = true;
						string caption;
						if (this.names == null || !this.names.TryGetValue(t, out caption))
						{
							caption = t.ToString();
						}
						Sprite sprite;
						if ((this.icons == null || !this.icons.TryGetValue(t, out sprite)) && !this.contextInteractions.TryGetCustomIcon(t, out sprite))
						{
							string str = "Characteristics/Icons/";
							T t2 = t;
							sprite = CacheResourcesPopAbstractClass.Pop<Sprite>(str + t2.ToString());
						}
						this.interactionButtonsContainer_0.method_2<T>(t, this.contextInteractions, caption, sprite, this.autoClose);
					}
				}
				foreach (DynamicInteractionClass interaction in this.contextInteractions.DynamicInteractions)
				{
					this.interactionButtonsContainer_0.method_3(interaction);
					active = true;
				}
				if (this.interactionButtonsContainer_0.bool_0)
				{
					this.interactionButtonsContainer_0._background.SetActive(active);
				}
			}

			// Token: 0x040117C2 RID: 71618
			public ItemInfoInteractionsAbstractClass<T> contextInteractions;

			// Token: 0x040117C3 RID: 71619
			public InteractionButtonsContainer interactionButtonsContainer_0;

			// Token: 0x040117C4 RID: 71620
			public List<T> prohibitedInteractions;

			// Token: 0x040117C5 RID: 71621
			public IReadOnlyDictionary<T, string> names;

			// Token: 0x040117C6 RID: 71622
			public IReadOnlyDictionary<T, Sprite> icons;

			// Token: 0x040117C7 RID: 71623
			public bool autoClose;
		}

		// Token: 0x020034D1 RID: 13521
		[CompilerGenerated]
		public class Class2904
		{
			// Token: 0x06014CBF RID: 85183 RVA: 0x00259CCE File Offset: 0x00257ECE
			public void method_0()
			{
				if (this.autoClose)
				{
					this.interactionButtonsContainer_0.Close();
				}
				Action action = this.onButtonClicked;
				if (action == null)
				{
					return;
				}
				action();
			}

			// Token: 0x06014CC0 RID: 85184 RVA: 0x00259CF3 File Offset: 0x00257EF3
			public void method_1()
			{
				Action action = this.onMouseHover;
				if (action == null)
				{
					return;
				}
				action();
			}

			// Token: 0x040117C8 RID: 71624
			public bool autoClose;

			// Token: 0x040117C9 RID: 71625
			public InteractionButtonsContainer interactionButtonsContainer_0;

			// Token: 0x040117CA RID: 71626
			public Action onButtonClicked;

			// Token: 0x040117CB RID: 71627
			public Action onMouseHover;
		}

		// Token: 0x020034D2 RID: 13522
		[CompilerGenerated]
		public class Class2905<T> where T : struct, Enum
		{
			// Token: 0x06014CC2 RID: 85186 RVA: 0x006FCD10 File Offset: 0x006FAF10
			public void method_0()
			{
				this.interactionButtonsContainer_0.simpleContextMenuButton_0 = this.button;
				this.interactionButtonsContainer_0.method_4();
				if (this.contextInteractions.HasSubInteractions(this.interaction) && !this.contextInteractions.IsInteractionAvailable(this.interaction).Failed)
				{
					this.contextInteractions.CreateSubInteractions(this.interaction, this.interactionButtonsContainer_0);
					return;
				}
			}

			// Token: 0x06014CC3 RID: 85187 RVA: 0x00259D0D File Offset: 0x00257F0D
			public void method_1()
			{
				this.contextInteractions.ExecuteInteraction(this.interaction);
			}

			// Token: 0x040117CC RID: 71628
			public InteractionButtonsContainer interactionButtonsContainer_0;

			// Token: 0x040117CD RID: 71629
			public SimpleContextMenuButton button;

			// Token: 0x040117CE RID: 71630
			public ItemInfoInteractionsAbstractClass<T> contextInteractions;

			// Token: 0x040117CF RID: 71631
			public T interaction;
		}

		// Token: 0x020034D3 RID: 13523
		[CompilerGenerated]
		public class Class2906<T> where T : struct, Enum
		{
			// Token: 0x06014CC5 RID: 85189 RVA: 0x006FCD7C File Offset: 0x006FAF7C
			public void method_0()
			{
				if (this.subMenuButton != null)
				{
					this.subMenuButton.Blocked = false;
				}
				if (this.interactionButtonsContainer_0.simpleContextMenu_0 == null)
				{
					return;
				}
				this.interactionButtonsContainer_0.simpleContextMenu_0.OnMouseExit -= this.interactionButtonsContainer_0.OnPointerExit;
				this.interactionButtonsContainer_0.simpleContextMenu_0.Close();
				UnityEngine.Object.Destroy(this.interactionButtonsContainer_0.simpleContextMenu_0.gameObject);
				this.interactionButtonsContainer_0.simpleContextMenu_0 = null;
			}

			// Token: 0x040117D0 RID: 71632
			public InteractionButtonsContainer interactionButtonsContainer_0;

			// Token: 0x040117D1 RID: 71633
			public SimpleContextMenuButton subMenuButton;
		}

		// Token: 0x020034D4 RID: 13524
		[CompilerGenerated]
		public class Class2907
		{
			// Token: 0x06014CC7 RID: 85191 RVA: 0x006FCE0C File Offset: 0x006FB00C
			public void method_0()
			{
				if (!(this.button == null) && !(this.button.gameObject == null))
				{
					this.button.Close();
					if (!this.button.SingleInstance)
					{
						UnityEngine.Object.DestroyImmediate(this.button.GameObject);
					}
					return;
				}
			}

			// Token: 0x040117D2 RID: 71634
			public SimpleContextMenuButton button;
		}
	}
}
