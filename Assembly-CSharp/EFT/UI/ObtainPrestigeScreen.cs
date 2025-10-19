using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using EFT.InventoryLogic;
using EFT.UI.Screens;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001E70 RID: 7792
	public class ObtainPrestigeScreen : StatedEftScreen<ObtainPrestigeScreen.GClass3908, ObtainPrestigeScreen>
	{
		// Token: 0x0600F079 RID: 61561 RVA: 0x002195D4 File Offset: 0x002177D4
		public override void Show(ObtainPrestigeScreen.GClass3908 controller)
		{
			this.Show(controller.InventoryController, controller.Session).HandleExceptions();
		}

		// Token: 0x0600F07A RID: 61562 RVA: 0x005D35A4 File Offset: 0x005D17A4
		public Task Show(InventoryController inventoryController, ISession session)
		{
			ObtainPrestigeScreen.Struct1096 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.obtainPrestigeScreen_0 = this;
			@struct.inventoryController = inventoryController;
			@struct.session = session;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<ObtainPrestigeScreen.Struct1096>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600F07B RID: 61563 RVA: 0x005D35F8 File Offset: 0x005D17F8
		public void method_8(int stateIndex)
		{
			DOTween.Kill(this.tween_0, false);
			float width = this._background.rect.width;
			int num = -1210;
			float num2 = width - 1920f - 500f;
			float endValue = -1210f - num2;
			if (1920f >= width)
			{
				return;
			}
			float duration = this.method_9(width);
			if (stateIndex == 0)
			{
				this.tween_0 = this._background.DOLocalMoveX((float)num, duration, false).SetEase(this._animationEase);
				return;
			}
			if (stateIndex != 1)
			{
				return;
			}
			this.tween_0 = this._background.DOLocalMoveX(endValue, duration, false).SetEase(this._animationEase);
		}

		// Token: 0x0600F07C RID: 61564 RVA: 0x005D36A0 File Offset: 0x005D18A0
		public float method_9(float backgroundWidth)
		{
			float num = backgroundWidth / 4280f;
			return Mathf.Clamp(this._animationDuration * num, 0.5f, 2f);
		}

		// Token: 0x0600F07D RID: 61565 RVA: 0x002195ED File Offset: 0x002177ED
		public void method_10(bool interactable)
		{
			base.SetInteractable(interactable);
			this._canvasGroup.blocksRaycasts = interactable;
		}

		// Token: 0x0600F07E RID: 61566 RVA: 0x005D36CC File Offset: 0x005D18CC
		public override Task ShowAnotherState(int stateIndex)
		{
			ObtainPrestigeScreen.Struct1097 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.obtainPrestigeScreen_0 = this;
			@struct.stateIndex = stateIndex;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<ObtainPrestigeScreen.Struct1097>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600F07F RID: 61567 RVA: 0x00219602 File Offset: 0x00217802
		public void method_11()
		{
			if (this._debugAnimation)
			{
				return;
			}
			this.method_12().HandleExceptions();
		}

		// Token: 0x0600F080 RID: 61568 RVA: 0x00219618 File Offset: 0x00217818
		public override void ShowNextScreen()
		{
		}

		// Token: 0x0600F081 RID: 61569 RVA: 0x005D3718 File Offset: 0x005D1918
		public Task method_12()
		{
			ObtainPrestigeScreen.Struct1095 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<ObtainPrestigeScreen.Struct1095>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600F083 RID: 61571 RVA: 0x0021963B File Offset: 0x0021783B
		[CompilerGenerated]
		public void method_13()
		{
			this._obtainAnimationState.AnimationPlayer.OnAnimationComplete -= this.method_11;
		}

		// Token: 0x0600F084 RID: 61572 RVA: 0x00219659 File Offset: 0x00217859
		[CompilerGenerated]
		[DebuggerHidden]
		public Task method_14()
		{
			return base.Show();
		}

		// Token: 0x0600F085 RID: 61573 RVA: 0x00219661 File Offset: 0x00217861
		[CompilerGenerated]
		[DebuggerHidden]
		public Task method_15(int stateIndex)
		{
			return base.ShowAnotherState(stateIndex);
		}

		// Token: 0x0400B744 RID: 46916
		private const float float_0 = 4280f;

		// Token: 0x0400B745 RID: 46917
		private const int int_0 = 1920;

		// Token: 0x0400B746 RID: 46918
		private const int int_1 = 250;

		// Token: 0x0400B747 RID: 46919
		[SerializeField]
		private RectTransform _background;

		// Token: 0x0400B748 RID: 46920
		[SerializeField]
		private float _animationDuration = 0.5f;

		// Token: 0x0400B749 RID: 46921
		[SerializeField]
		private Ease _animationEase = Ease.Linear;

		// Token: 0x0400B74A RID: 46922
		[SerializeField]
		private PrestigeConformationState _confirmationState;

		// Token: 0x0400B74B RID: 46923
		[SerializeField]
		private PrestigeTransferItemsState _transferItemsState;

		// Token: 0x0400B74C RID: 46924
		[SerializeField]
		private PrestigeObtainAnimationState _obtainAnimationState;

		// Token: 0x0400B74D RID: 46925
		[SerializeField]
		[Range(1f, 20f)]
		private int _debugPrestigeLevel = 1;

		// Token: 0x0400B74E RID: 46926
		[SerializeField]
		private bool _debugAnimation;

		// Token: 0x0400B74F RID: 46927
		private Tween tween_0;

		// Token: 0x02003554 RID: 13652
		public class GClass3908 : GClass3900<ObtainPrestigeScreen.GClass3908, ObtainPrestigeScreen>
		{
			// Token: 0x06014E60 RID: 85600 RVA: 0x0025AF5A File Offset: 0x0025915A
			public GClass3908(InventoryController inventoryController, ISession session)
			{
				this.InventoryController = inventoryController;
				this.Session = session;
			}

			// Token: 0x17003446 RID: 13382
			// (get) Token: 0x06014E61 RID: 85601 RVA: 0x0025AF70 File Offset: 0x00259170
			public override EEftScreenType ScreenType
			{
				get
				{
					return EEftScreenType.ObtainPrestige;
				}
			}

			// Token: 0x17003447 RID: 13383
			// (get) Token: 0x06014E62 RID: 85602 RVA: 0x0025AF74 File Offset: 0x00259174
			public override EStateSwitcher MenuChatBarVisibility
			{
				get
				{
					return EStateSwitcher.Disabled;
				}
			}

			// Token: 0x04011989 RID: 72073
			public readonly InventoryController InventoryController;

			// Token: 0x0401198A RID: 72074
			public readonly ISession Session;
		}
	}
}
