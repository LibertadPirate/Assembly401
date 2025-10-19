using System;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.InputSystem;
using EFT.UI.Matchmaker;
using EFT.UI.Screens;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI
{
	// Token: 0x02001E7D RID: 7805
	public class ReconnectionScreen : EftScreen<ReconnectionScreen.GClass3885, ReconnectionScreen>
	{
		// Token: 0x0600F0CD RID: 61645 RVA: 0x0021991D File Offset: 0x00217B1D
		public override void Show(ReconnectionScreen.GClass3885 controller)
		{
			this.Show(controller.ActiveProfile, controller.Location, controller.Side, controller.ReturnAllowed, controller.NextScreenAllowed, controller.Session);
		}

		// Token: 0x0600F0CE RID: 61646 RVA: 0x005D478C File Offset: 0x005D298C
		public void Awake()
		{
			this._reconnectButton.OnClick.AddListener(new UnityAction(this.method_4));
			this._backButton.OnClick.AddListener(new UnityAction(this.method_5));
			this._exitButton.OnClick.AddListener(new UnityAction(this.method_6));
		}

		// Token: 0x0600F0CF RID: 61647 RVA: 0x005D47F0 File Offset: 0x005D29F0
		public void Show(Profile activeProfile, [CanBeNull] LocationSettingsClass.Location location, ESideType side, bool returnAllowed, bool nextScreenAllowed, ISession session)
		{
			this.Display();
			this._levelPanel.Set(activeProfile.Info.Level, side);
			this._locationName.text = ((location != null) ? location.LocalizedName : "RANDOM".Localized(null));
			this._reconnectButton.gameObject.SetActive(nextScreenAllowed);
			this._backButton.gameObject.SetActive(returnAllowed);
			this._exitButton.gameObject.SetActive(true);
			this.method_3(true);
			this._playerModelView.Show(activeProfile, null, null, 0f, null, true).HandleExceptions();
			this.UI.AddDisposable<PlayerModelView>(this._playerModelView);
			if (location != null)
			{
				this._bannersPanel.Show(location, side, activeProfile.EftStats, session).HandleExceptions();
			}
		}

		// Token: 0x0600F0D0 RID: 61648 RVA: 0x00219949 File Offset: 0x00217B49
		public void method_3(bool available)
		{
			this._reconnectButton.Interactable = available;
			this._backButton.Interactable = available;
			this._exitButton.Interactable = available;
		}

		// Token: 0x0600F0D1 RID: 61649 RVA: 0x0021996F File Offset: 0x00217B6F
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			return InputNode.GetDefaultBlockResult(command);
		}

		// Token: 0x0600F0D2 RID: 61650 RVA: 0x00219977 File Offset: 0x00217B77
		public override void TranslateAxes(ref float[] axes)
		{
			axes = null;
		}

		// Token: 0x0600F0D3 RID: 61651 RVA: 0x0021997C File Offset: 0x00217B7C
		public override ECursorResult ShouldLockCursor()
		{
			return ECursorResult.ShowCursor;
		}

		// Token: 0x0600F0D4 RID: 61652 RVA: 0x0021997F File Offset: 0x00217B7F
		public override void Close()
		{
			this._bannersPanel.Close();
			base.Close();
		}

		// Token: 0x0600F0D6 RID: 61654 RVA: 0x0021999A File Offset: 0x00217B9A
		[CompilerGenerated]
		public void method_4()
		{
			this.ScreenController.Reconnect();
		}

		// Token: 0x0600F0D7 RID: 61655 RVA: 0x002199A7 File Offset: 0x00217BA7
		[CompilerGenerated]
		public void method_5()
		{
			this.ScreenController.CloseScreen();
		}

		// Token: 0x0600F0D8 RID: 61656 RVA: 0x002199B4 File Offset: 0x00217BB4
		[CompilerGenerated]
		public void method_6()
		{
			this.method_3(false);
			this.ScreenController.Leave();
		}

		// Token: 0x0400B79E RID: 47006
		[SerializeField]
		private DefaultUIButton _reconnectButton;

		// Token: 0x0400B79F RID: 47007
		[SerializeField]
		private DefaultUIButton _backButton;

		// Token: 0x0400B7A0 RID: 47008
		[SerializeField]
		private DefaultUIButton _exitButton;

		// Token: 0x0400B7A1 RID: 47009
		[SerializeField]
		private CustomTextMeshProUGUI _locationName;

		// Token: 0x0400B7A2 RID: 47010
		[SerializeField]
		private PlayerLevelPanel _levelPanel;

		// Token: 0x0400B7A3 RID: 47011
		[SerializeField]
		private PlayerModelView _playerModelView;

		// Token: 0x0400B7A4 RID: 47012
		[SerializeField]
		private MatchmakerBannersPanel _bannersPanel;

		// Token: 0x02003569 RID: 13673
		public class GClass3885 : CurrentScreenSingletonClass.GClass3861<ReconnectionScreen.GClass3885, ReconnectionScreen>
		{
			// Token: 0x17003454 RID: 13396
			// (get) Token: 0x06014E9E RID: 85662 RVA: 0x0025B113 File Offset: 0x00259313
			public override EEftScreenType ScreenType
			{
				get
				{
					return EEftScreenType.Reconnect;
				}
			}

			// Token: 0x140004A8 RID: 1192
			// (add) Token: 0x06014E9F RID: 85663 RVA: 0x00701D84 File Offset: 0x006FFF84
			// (remove) Token: 0x06014EA0 RID: 85664 RVA: 0x00701DBC File Offset: 0x006FFFBC
			public event Action OnReconnectAction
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

			// Token: 0x140004A9 RID: 1193
			// (add) Token: 0x06014EA1 RID: 85665 RVA: 0x00701DF4 File Offset: 0x006FFFF4
			// (remove) Token: 0x06014EA2 RID: 85666 RVA: 0x00701E2C File Offset: 0x0070002C
			public event Action OnLeave
			{
				[CompilerGenerated]
				add
				{
					Action action = this.action_3;
					Action action2;
					do
					{
						action2 = action;
						Action value2 = (Action)Delegate.Combine(action2, value);
						action = Interlocked.CompareExchange<Action>(ref this.action_3, value2, action2);
					}
					while (action != action2);
				}
				[CompilerGenerated]
				remove
				{
					Action action = this.action_3;
					Action action2;
					do
					{
						action2 = action;
						Action value2 = (Action)Delegate.Remove(action2, value);
						action = Interlocked.CompareExchange<Action>(ref this.action_3, value2, action2);
					}
					while (action != action2);
				}
			}

			// Token: 0x17003455 RID: 13397
			// (get) Token: 0x06014EA3 RID: 85667 RVA: 0x0025B117 File Offset: 0x00259317
			public override bool KeyScreen
			{
				get
				{
					return true;
				}
			}

			// Token: 0x17003456 RID: 13398
			// (get) Token: 0x06014EA4 RID: 85668 RVA: 0x0025B11A File Offset: 0x0025931A
			public override EStateSwitcher TaskBarButtonsAvailability
			{
				get
				{
					return EStateSwitcher.Disabled;
				}
			}

			// Token: 0x06014EA5 RID: 85669 RVA: 0x0025B11D File Offset: 0x0025931D
			public GClass3885(Profile activeProfile, LocationSettingsClass.Location location, ESideType side, bool returnAllowed, bool nextScreenAllowed, ISession session)
			{
				this.ActiveProfile = activeProfile;
				this.Location = location;
				this.Side = side;
				this.ReturnAllowed = returnAllowed;
				this.NextScreenAllowed = nextScreenAllowed;
				this.Session = session;
			}

			// Token: 0x06014EA6 RID: 85670 RVA: 0x0025B152 File Offset: 0x00259352
			public void Reconnect()
			{
				Action action = this.action_2;
				if (action == null)
				{
					return;
				}
				action();
			}

			// Token: 0x06014EA7 RID: 85671 RVA: 0x0025B164 File Offset: 0x00259364
			public void Leave()
			{
				MonoBehaviourSingleton<PreloaderUI>.Instance.SetMenuTaskBarVisibility(false);
				Action action = this.action_3;
				if (action == null)
				{
					return;
				}
				action();
			}

			// Token: 0x040119D0 RID: 72144
			[CompilerGenerated]
			private Action action_2;

			// Token: 0x040119D1 RID: 72145
			[CompilerGenerated]
			private Action action_3;

			// Token: 0x040119D2 RID: 72146
			public readonly Profile ActiveProfile;

			// Token: 0x040119D3 RID: 72147
			public readonly LocationSettingsClass.Location Location;

			// Token: 0x040119D4 RID: 72148
			public readonly ESideType Side;

			// Token: 0x040119D5 RID: 72149
			public readonly bool ReturnAllowed;

			// Token: 0x040119D6 RID: 72150
			public readonly bool NextScreenAllowed;

			// Token: 0x040119D7 RID: 72151
			public readonly ISession Session;
		}
	}
}
