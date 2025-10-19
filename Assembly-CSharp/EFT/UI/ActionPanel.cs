using System;
using System.Runtime.CompilerServices;
using EFT.InputSystem;
using EFT.UI.Screens;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001DA3 RID: 7587
	public class ActionPanel : UIInputNode
	{
		// Token: 0x0600E84B RID: 59467 RVA: 0x00212E63 File Offset: 0x00211063
		public void Start()
		{
			this.float_1 = this._pointer.Image.color.a;
			this.method_5();
		}

		// Token: 0x0600E84C RID: 59468 RVA: 0x005B27D8 File Offset: 0x005B09D8
		public void Show(GamePlayerOwner owner)
		{
			this.gamePlayerOwner_0 = owner;
			this.UI.BindState<ActionsReturnClass>(this.gamePlayerOwner_0.AvailableInteractionState, new Action<ActionsReturnClass>(this.method_0));
			this.gamePlayerOwner_0.Player.OnHandsControllerChanged += this.method_6;
			this.UI.AddDisposable(new Action(this.method_7));
			if (this.gamePlayerOwner_0.Player.HandsController != null)
			{
				this.gamePlayerOwner_0.Player.HandsController.OnAimingChanged += this.method_1;
			}
			this.ShowGameObject(false);
		}

		// Token: 0x0600E84D RID: 59469 RVA: 0x005B2884 File Offset: 0x005B0A84
		public void method_0([CanBeNull] ActionsReturnClass interactionState)
		{
			ActionPanel.Class2779 @class = new ActionPanel.Class2779();
			@class.actionPanel_0 = this;
			@class.interactionState = interactionState;
			if (!this.bool_2)
			{
				this.vector2_0 = this.RectTransform.anchoredPosition;
				this.bool_2 = true;
			}
			if (this.gclass3822_0 != null)
			{
				this.gclass3822_0.SoftDispose();
				this.gclass3822_0 = null;
			}
			ActionsReturnClass interactionState2 = @class.interactionState;
			object obj;
			if (interactionState2 == null)
			{
				obj = null;
			}
			else
			{
				ActionsTypesClass selectedAction = interactionState2.SelectedAction;
				obj = ((selectedAction != null) ? selectedAction.TargetName : null);
			}
			bool active = obj != null;
			this._itemPanel.SetActive(active);
			bool flag = @class.interactionState != null && @class.interactionState.Actions.Count == 0 && !string.IsNullOrEmpty(@class.interactionState.Error);
			this._errorPanel.SetActive(flag);
			if (flag)
			{
				this._errorText.text = @class.interactionState.Error.ToUpper();
			}
			this._progressBar.gameObject.SetActive(false);
			this._interactionButtonsContainer.gameObject.SetActive(@class.interactionState != null && @class.interactionState.Actions.Count > 0);
			if (this._interactionButtonsContainer.gameObject.activeSelf)
			{
				if (flag)
				{
					this.method_4();
				}
				else
				{
					this.method_3();
				}
			}
			else
			{
				this.method_5();
			}
			if (this.bool_2 && this.gamePlayerOwner_0.Player.HandsController != null)
			{
				this.method_2(!this.gamePlayerOwner_0.Player.HandsController.IsAiming);
			}
			if (@class.interactionState == null)
			{
				return;
			}
			this.gclass3822_0 = new GClass3822<ActionsTypesClass, InteractionButton>(@class.interactionState.Actions, new Func<ActionsTypesClass, InteractionButton>(@class.method_0), new Func<ActionsTypesClass, Transform>(@class.method_1), new Action<ActionsTypesClass, InteractionButton>(@class.method_2));
			if (@class.interactionState.SelectedAction != null && !string.IsNullOrEmpty(@class.interactionState.SelectedAction.TargetName))
			{
				this._itemName.text = @class.interactionState.SelectedAction.TargetName.Localized(null).ToUpper();
			}
		}

		// Token: 0x0600E84E RID: 59470 RVA: 0x00212E86 File Offset: 0x00211086
		public void method_1(bool isAiming)
		{
			if (this.bool_2)
			{
				this.method_2(!isAiming);
			}
		}

		// Token: 0x0600E84F RID: 59471 RVA: 0x00212E9A File Offset: 0x0021109A
		public void method_2(bool isDefaultPosition)
		{
			this.RectTransform.anchoredPosition = (isDefaultPosition ? this.vector2_0 : (this.vector2_0 + this._aimingShift));
		}

		// Token: 0x0600E850 RID: 59472 RVA: 0x00212EC3 File Offset: 0x002110C3
		public void method_3()
		{
			this.bool_0 = true;
			this._pointer.Image.sprite = this._pointer.HoverSprite;
			this._pointer.Image.SetNativeSize();
			this.float_2 = 1f;
		}

		// Token: 0x0600E851 RID: 59473 RVA: 0x00212F02 File Offset: 0x00211102
		public void method_4()
		{
			this.bool_0 = true;
			this._pointer.Image.sprite = this._pointer.UnavailableSprite;
			this._pointer.Image.SetNativeSize();
			this.float_2 = 1f;
		}

		// Token: 0x0600E852 RID: 59474 RVA: 0x00212F41 File Offset: 0x00211141
		public void method_5()
		{
			this.bool_0 = false;
			if (this.bool_1)
			{
				this.ShowPointer(true);
				return;
			}
			this.float_2 = 0f;
		}

		// Token: 0x0600E853 RID: 59475 RVA: 0x005B2AA0 File Offset: 0x005B0CA0
		public void ShowPointer(bool b)
		{
			this.bool_1 = b;
			if (this.bool_0)
			{
				return;
			}
			this._pointer.Image.sprite = this._pointer.SenseSprite;
			this._pointer.Image.SetNativeSize();
			this.float_2 = (float)(b ? 1 : 0);
		}

		// Token: 0x0600E854 RID: 59476 RVA: 0x005B2AF8 File Offset: 0x005B0CF8
		public void Update()
		{
			if (Mathf.Approximately(this.float_1, this.float_2))
			{
				return;
			}
			this.float_1 = Mathf.Lerp(this.float_1, this.float_2, Time.deltaTime * 5f);
			this._pointer.Image.color = new Color(1f, 1f, 1f, this.float_1);
		}

		// Token: 0x0600E855 RID: 59477 RVA: 0x00212F65 File Offset: 0x00211165
		public override void TranslateAxes(ref float[] axes)
		{
		}

		// Token: 0x0600E856 RID: 59478 RVA: 0x005B2B68 File Offset: 0x005B0D68
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (this.gamePlayerOwner_0 == null)
			{
				return InputNode.ETranslateResult.Ignore;
			}
			if (this.gamePlayerOwner_0.AvailableInteractionState.Value == null)
			{
				return InputNode.ETranslateResult.Ignore;
			}
			if (command != ECommand.BeginInteracting)
			{
				if (command == ECommand.ScrollNext)
				{
					this.gamePlayerOwner_0.AvailableInteractionState.Value.SelectPreviousAction();
					return InputNode.ETranslateResult.Block;
				}
				if (command == ECommand.ScrollPrevious)
				{
					this.gamePlayerOwner_0.AvailableInteractionState.Value.SelectNextAction();
					return InputNode.ETranslateResult.Block;
				}
			}
			else if (this.gamePlayerOwner_0.AvailableInteractionState.Value.SelectedAction != null)
			{
				if (CurrentScreenSingletonClass.Instance.CheckCurrentScreen(EEftScreenType.Inventory))
				{
					return InputNode.ETranslateResult.Block;
				}
				this.gamePlayerOwner_0.AvailableInteractionState.Value.SelectedAction.Action();
				return InputNode.ETranslateResult.Block;
			}
			return InputNode.ETranslateResult.Ignore;
		}

		// Token: 0x0600E857 RID: 59479 RVA: 0x00212F67 File Offset: 0x00211167
		public override ECursorResult ShouldLockCursor()
		{
			return ECursorResult.Ignore;
		}

		// Token: 0x0600E858 RID: 59480 RVA: 0x005B2C24 File Offset: 0x005B0E24
		public void Hide()
		{
			if (this != null)
			{
				base.StopAllCoroutines();
			}
			if (this.gclass3822_0 != null)
			{
				this.gclass3822_0.Dispose();
				this.gclass3822_0 = null;
			}
			if (this.gamePlayerOwner_0 != null && this.gamePlayerOwner_0.Player.HandsController != null)
			{
				this.gamePlayerOwner_0.Player.HandsController.OnAimingChanged -= this.method_1;
			}
			this.UI.Dispose();
			this.gamePlayerOwner_0 = null;
		}

		// Token: 0x0600E85A RID: 59482 RVA: 0x00212F87 File Offset: 0x00211187
		[CompilerGenerated]
		public void method_6(Player.AbstractHandsController oldValue, Player.AbstractHandsController newValue)
		{
			if (oldValue != null)
			{
				oldValue.OnAimingChanged -= this.method_1;
			}
			if (newValue != null)
			{
				newValue.OnAimingChanged += this.method_1;
			}
		}

		// Token: 0x0600E85B RID: 59483 RVA: 0x00212FBF File Offset: 0x002111BF
		[CompilerGenerated]
		public void method_7()
		{
			this.gamePlayerOwner_0.Player.OnHandsControllerChanged -= this.method_6;
		}

		// Token: 0x0400AFF3 RID: 45043
		private const float float_0 = 5f;

		// Token: 0x0400AFF4 RID: 45044
		[SerializeField]
		private TextMeshProUGUI _itemName;

		// Token: 0x0400AFF5 RID: 45045
		[SerializeField]
		private GameObject _itemPanel;

		// Token: 0x0400AFF6 RID: 45046
		[SerializeField]
		private GameObject _errorPanel;

		// Token: 0x0400AFF7 RID: 45047
		[SerializeField]
		private TextMeshProUGUI _errorText;

		// Token: 0x0400AFF8 RID: 45048
		[SerializeField]
		private Image _progressBar;

		// Token: 0x0400AFF9 RID: 45049
		[SerializeField]
		private UIPointer _pointer;

		// Token: 0x0400AFFA RID: 45050
		[SerializeField]
		private InteractionButton _interactionButtonTemplate;

		// Token: 0x0400AFFB RID: 45051
		[SerializeField]
		private RectTransform _interactionButtonsContainer;

		// Token: 0x0400AFFC RID: 45052
		[SerializeField]
		private Vector2 _aimingShift = new Vector2(0f, -200f);

		// Token: 0x0400AFFD RID: 45053
		private Vector2 vector2_0;

		// Token: 0x0400AFFE RID: 45054
		private GClass3822<ActionsTypesClass, InteractionButton> gclass3822_0;

		// Token: 0x0400AFFF RID: 45055
		private GamePlayerOwner gamePlayerOwner_0;

		// Token: 0x0400B000 RID: 45056
		private bool bool_0;

		// Token: 0x0400B001 RID: 45057
		private bool bool_1;

		// Token: 0x0400B002 RID: 45058
		private float float_1;

		// Token: 0x0400B003 RID: 45059
		private float float_2;

		// Token: 0x0400B004 RID: 45060
		private bool bool_2;

		// Token: 0x020033ED RID: 13293
		[CompilerGenerated]
		public class Class2779
		{
			// Token: 0x06014A18 RID: 84504 RVA: 0x00258064 File Offset: 0x00256264
			public InteractionButton method_0(ActionsTypesClass arg)
			{
				return this.actionPanel_0._interactionButtonTemplate;
			}

			// Token: 0x06014A19 RID: 84505 RVA: 0x00258071 File Offset: 0x00256271
			public Transform method_1(ActionsTypesClass arg)
			{
				return this.actionPanel_0._interactionButtonsContainer;
			}

			// Token: 0x06014A1A RID: 84506 RVA: 0x0025807E File Offset: 0x0025627E
			public void method_2(ActionsTypesClass model, InteractionButton view)
			{
				view.Show(this.interactionState, model);
			}

			// Token: 0x040114A5 RID: 70821
			public ActionPanel actionPanel_0;

			// Token: 0x040114A6 RID: 70822
			public ActionsReturnClass interactionState;
		}
	}
}
