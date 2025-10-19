using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI.Screens;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI.SessionEnd
{
	// Token: 0x02001FAA RID: 8106
	public class HealthTreatmentScreen : EftScreen<HealthTreatmentScreen.GClass3898, HealthTreatmentScreen>
	{
		// Token: 0x0600FA3C RID: 64060 RVA: 0x00220E4F File Offset: 0x0021F04F
		public void Awake()
		{
			this._nextButton.OnClick.AddListener(new UnityAction(this.method_4));
			this._backButton.OnClick.AddListener(new UnityAction(this.method_5));
		}

		// Token: 0x0600FA3D RID: 64061 RVA: 0x005F82CC File Offset: 0x005F64CC
		public static bool IsAvailable(Profile profile, HealthControllerClass healthController, Profile.TraderInfo trader)
		{
			bool flag = false;
			foreach (GInterface492 ginterface in HealthTreatmentServiceView.GetHealthObservers(profile, healthController, trader))
			{
				flag = (flag || ginterface.Active);
				ginterface.Dispose();
			}
			return flag;
		}

		// Token: 0x0600FA3E RID: 64062 RVA: 0x005F832C File Offset: 0x005F652C
		public override void Show(HealthTreatmentScreen.GClass3898 controller)
		{
			HealthTreatmentScreen.Class3244 @class = new HealthTreatmentScreen.Class3244();
			@class.controller = controller;
			@class.healthTreatmentScreen_0 = this;
			this.Show(@class.controller.Profile, @class.controller.InventoryController, @class.controller.HealthController, @class.controller.Context, @class.controller.Session);
			@class.controller.OnCloseInProgress += this.method_3;
			this.UI.AddDisposable(new Action(@class.method_0));
		}

		// Token: 0x0600FA3F RID: 64063 RVA: 0x00220E89 File Offset: 0x0021F089
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			return InputNode.ETranslateResult.Ignore;
		}

		// Token: 0x0600FA40 RID: 64064 RVA: 0x005F83B8 File Offset: 0x005F65B8
		public void Show(Profile profile, InventoryController inventoryController, HealthControllerClass healthController, ItemUiContext uiContext, ISession session)
		{
			this.UI.Dispose();
			this.ShowGameObject(false);
			this.UI.AddDisposable<HealthTreatmentServiceView>(this._healthTreatmentView);
			this._healthTreatmentView.Show(this.ScreenController.Trader, profile, inventoryController, healthController, null, null, uiContext, session);
			this.method_3(false);
		}

		// Token: 0x0600FA41 RID: 64065 RVA: 0x00220E8C File Offset: 0x0021F08C
		public void method_3(bool blocked)
		{
			this._nextButton.Interactable = !blocked;
			this._backButton.Interactable = !blocked;
		}

		// Token: 0x0600FA42 RID: 64066 RVA: 0x00220EAC File Offset: 0x0021F0AC
		public override void Close()
		{
			this._healthTreatmentView.Close();
			base.Close();
		}

		// Token: 0x0600FA44 RID: 64068 RVA: 0x00220EC7 File Offset: 0x0021F0C7
		[CompilerGenerated]
		public void method_4()
		{
			this.ScreenController.ShowNextScreen();
		}

		// Token: 0x0600FA45 RID: 64069 RVA: 0x00220ED4 File Offset: 0x0021F0D4
		[CompilerGenerated]
		public void method_5()
		{
			this.ScreenController.CloseScreen();
		}

		// Token: 0x0400C00C RID: 49164
		[SerializeField]
		private HealthTreatmentServiceView _healthTreatmentView;

		// Token: 0x0400C00D RID: 49165
		[SerializeField]
		private DefaultUIButton _nextButton;

		// Token: 0x0400C00E RID: 49166
		[SerializeField]
		private DefaultUIButton _backButton;

		// Token: 0x020036D8 RID: 14040
		public class GClass3898 : CurrentScreenSingletonClass.GClass3861<HealthTreatmentScreen.GClass3898, HealthTreatmentScreen>
		{
			// Token: 0x140004AC RID: 1196
			// (add) Token: 0x060152BB RID: 86715 RVA: 0x0070D524 File Offset: 0x0070B724
			// (remove) Token: 0x060152BC RID: 86716 RVA: 0x0070D55C File Offset: 0x0070B75C
			public event Action OnShowNextScreen
			{
				[CompilerGenerated]
				add
				{
					Action action = this.action_2;
					Action action2;
					do
					{
						action2 = action;
						Action value2 = (Action)Delegate.Combine(action2, value);
						action = Interlocked.CompareExchange<Action>(ref this.action_2, value2, action2);
					}
					while (action != action2);
				}
				[CompilerGenerated]
				remove
				{
					Action action = this.action_2;
					Action action2;
					do
					{
						action2 = action;
						Action value2 = (Action)Delegate.Remove(action2, value);
						action = Interlocked.CompareExchange<Action>(ref this.action_2, value2, action2);
					}
					while (action != action2);
				}
			}

			// Token: 0x140004AD RID: 1197
			// (add) Token: 0x060152BD RID: 86717 RVA: 0x0070D594 File Offset: 0x0070B794
			// (remove) Token: 0x060152BE RID: 86718 RVA: 0x0070D5CC File Offset: 0x0070B7CC
			public event Action<bool> OnCloseInProgress
			{
				[CompilerGenerated]
				add
				{
					Action<bool> action = this.action_3;
					Action<bool> action2;
					do
					{
						action2 = action;
						Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
						action = Interlocked.CompareExchange<Action<bool>>(ref this.action_3, value2, action2);
					}
					while (action != action2);
				}
				[CompilerGenerated]
				remove
				{
					Action<bool> action = this.action_3;
					Action<bool> action2;
					do
					{
						action2 = action;
						Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
						action = Interlocked.CompareExchange<Action<bool>>(ref this.action_3, value2, action2);
					}
					while (action != action2);
				}
			}

			// Token: 0x1700349D RID: 13469
			// (get) Token: 0x060152BF RID: 86719 RVA: 0x0025E10B File Offset: 0x0025C30B
			public override EEftScreenType ScreenType
			{
				get
				{
					return EEftScreenType.HealthTreatment;
				}
			}

			// Token: 0x1700349E RID: 13470
			// (get) Token: 0x060152C0 RID: 86720 RVA: 0x0025E10F File Offset: 0x0025C30F
			public override bool MainEnvironment
			{
				get
				{
					return false;
				}
			}

			// Token: 0x1700349F RID: 13471
			// (get) Token: 0x060152C1 RID: 86721 RVA: 0x0025E112 File Offset: 0x0025C312
			public override bool KeyScreen
			{
				get
				{
					return true;
				}
			}

			// Token: 0x170034A0 RID: 13472
			// (get) Token: 0x060152C2 RID: 86722 RVA: 0x0025E115 File Offset: 0x0025C315
			public override EStateSwitcher TaskBarButtonsAvailability
			{
				get
				{
					return EStateSwitcher.Disabled;
				}
			}

			// Token: 0x170034A1 RID: 13473
			// (get) Token: 0x060152C3 RID: 86723 RVA: 0x0025E118 File Offset: 0x0025C318
			public override EStateSwitcher MenuChatBarVisibility
			{
				get
				{
					return EStateSwitcher.Disabled;
				}
			}

			// Token: 0x060152C4 RID: 86724 RVA: 0x0025E11B File Offset: 0x0025C31B
			public GClass3898(Profile profile, InventoryController inventoryController, HealthControllerClass healthController, ItemUiContext context, ISession session)
			{
				this.Profile = profile;
				this.InventoryController = inventoryController;
				this.HealthController = healthController;
				this.Context = context;
				this.Session = session;
				this.Trader = this.Session.Medic;
			}

			// Token: 0x060152C5 RID: 86725 RVA: 0x0025E159 File Offset: 0x0025C359
			public void ShowNextScreen()
			{
				Action action = this.action_2;
				if (action == null)
				{
					return;
				}
				action();
			}

			// Token: 0x060152C6 RID: 86726 RVA: 0x0070D604 File Offset: 0x0070B804
			public override Task<bool> CloseScreenInterruption(bool moveForward)
			{
				HealthTreatmentScreen.GClass3898.Struct1192 @struct;
				@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
				@struct.gclass3898_0 = this;
				@struct.moveForward = moveForward;
				@struct.int_0 = -1;
				@struct.asyncTaskMethodBuilder_0.Start<HealthTreatmentScreen.GClass3898.Struct1192>(ref @struct);
				return @struct.asyncTaskMethodBuilder_0.Task;
			}

			// Token: 0x060152C7 RID: 86727 RVA: 0x0025E16B File Offset: 0x0025C36B
			[CompilerGenerated]
			[DebuggerHidden]
			public Task<bool> method_11(bool moveForward)
			{
				return base.CloseScreenInterruption(moveForward);
			}

			// Token: 0x04011EA5 RID: 73381
			[CompilerGenerated]
			private Action action_2;

			// Token: 0x04011EA6 RID: 73382
			[CompilerGenerated]
			private Action<bool> action_3;

			// Token: 0x04011EA7 RID: 73383
			public readonly Profile Profile;

			// Token: 0x04011EA8 RID: 73384
			public readonly InventoryController InventoryController;

			// Token: 0x04011EA9 RID: 73385
			public readonly HealthControllerClass HealthController;

			// Token: 0x04011EAA RID: 73386
			public readonly ItemUiContext Context;

			// Token: 0x04011EAB RID: 73387
			public readonly ISession Session;

			// Token: 0x04011EAC RID: 73388
			public readonly TraderClass Trader;
		}

		// Token: 0x020036D9 RID: 14041
		[CompilerGenerated]
		public class Class3244
		{
			// Token: 0x060152C9 RID: 86729 RVA: 0x0025E17C File Offset: 0x0025C37C
			public void method_0()
			{
				this.controller.OnCloseInProgress -= this.healthTreatmentScreen_0.method_3;
			}

			// Token: 0x04011EAD RID: 73389
			public HealthTreatmentScreen.GClass3898 controller;

			// Token: 0x04011EAE RID: 73390
			public HealthTreatmentScreen healthTreatmentScreen_0;
		}
	}
}
