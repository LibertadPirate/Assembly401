using System;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.Communications;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI.Gestures
{
	// Token: 0x02002072 RID: 8306
	public class GesturesVoipPanel : UIElement
	{
		// Token: 0x17002AB7 RID: 10935
		// (get) Token: 0x060102A1 RID: 66209 RVA: 0x00227C65 File Offset: 0x00225E65
		public bool Boolean_0
		{
			get
			{
				return this.iplayerVoipController_0 != null && this.iplayerVoipController_0.Status.Value != EVoipControllerStatus.Banned;
			}
		}

		// Token: 0x060102A2 RID: 66210 RVA: 0x00227C87 File Offset: 0x00225E87
		public void Awake()
		{
			this._statusButton.onClick.AddListener(new UnityAction(this.method_1));
			this._reportButton.onClick.AddListener(new UnityAction(this.method_2));
		}

		// Token: 0x060102A3 RID: 66211 RVA: 0x00617920 File Offset: 0x00615B20
		public void Show(IPlayerVoipController controller)
		{
			if (controller == null)
			{
				base.HideGameObject();
				return;
			}
			this.iplayerVoipController_0 = controller;
			SharedGameSettingsClass.GClass2390<SoundSettingsControllerClass, GClass1072> sound = Singleton<SharedGameSettingsClass>.Instance.Sound;
			this.UI.BindState<bool>(sound.Settings.VoipEnabled, new Action<bool>(this.method_0));
			if (GClass1072.IsVoipFirstMessageShown)
			{
				base.ShowGameObject();
				return;
			}
			this.action_0 = sound.Settings.VoipEnabled.Bind(new Action<bool>(this.method_3));
		}

		// Token: 0x060102A4 RID: 66212 RVA: 0x0061799C File Offset: 0x00615B9C
		public void method_0(bool value)
		{
			if (value)
			{
				this._statusImage.sprite = this._enabledSprite;
				this._tooltipArea.SetMessageText(new Func<string>(GesturesVoipPanel.Class3403.class3403_0.method_0));
			}
			else
			{
				this._statusImage.sprite = this._disabledSprite;
				this._tooltipArea.SetMessageText(new Func<string>(GesturesVoipPanel.Class3403.class3403_0.method_1));
			}
			this._reportButton.interactable = (value && this.Boolean_0);
			this._statusButton.interactable = this.Boolean_0;
		}

		// Token: 0x060102A5 RID: 66213 RVA: 0x00227CC1 File Offset: 0x00225EC1
		public override void Close()
		{
			Action action = this.action_0;
			if (action != null)
			{
				action();
			}
			this.action_0 = null;
			base.Close();
			this.iplayerVoipController_0 = null;
		}

		// Token: 0x060102A7 RID: 66215 RVA: 0x00617A4C File Offset: 0x00615C4C
		[CompilerGenerated]
		public void method_1()
		{
			if (!this.Boolean_0)
			{
				return;
			}
			SharedGameSettingsClass.GClass2390<SoundSettingsControllerClass, GClass1072> sound = Singleton<SharedGameSettingsClass>.Instance.Sound;
			sound.Settings.VoipEnabled.Value = !sound.Settings.VoipEnabled;
			sound.Save().HandleExceptions();
		}

		// Token: 0x060102A8 RID: 66216 RVA: 0x00617A9C File Offset: 0x00615C9C
		[CompilerGenerated]
		public void method_2()
		{
			if (!this.Boolean_0)
			{
				return;
			}
			NotificationManagerClass.DisplayMessageNotification("Voip/PlayersReported".Localized(null), ENotificationDurationType.Default, ENotificationIconType.Default, null);
			this.iplayerVoipController_0.ReportAbuse();
		}

		// Token: 0x060102A9 RID: 66217 RVA: 0x00227CF0 File Offset: 0x00225EF0
		[CompilerGenerated]
		public void method_3(bool _)
		{
			if (!GClass1072.IsVoipFirstMessageShown)
			{
				base.HideGameObject();
				return;
			}
			base.ShowGameObject();
			this.action_0();
			this.action_0 = null;
		}

		// Token: 0x0400C6AB RID: 50859
		[SerializeField]
		private Button _statusButton;

		// Token: 0x0400C6AC RID: 50860
		[SerializeField]
		private Image _statusImage;

		// Token: 0x0400C6AD RID: 50861
		[SerializeField]
		private HoverTooltipArea _tooltipArea;

		// Token: 0x0400C6AE RID: 50862
		[SerializeField]
		private Button _reportButton;

		// Token: 0x0400C6AF RID: 50863
		[SerializeField]
		[Space]
		private Sprite _enabledSprite;

		// Token: 0x0400C6B0 RID: 50864
		[SerializeField]
		private Sprite _disabledSprite;

		// Token: 0x0400C6B1 RID: 50865
		private IPlayerVoipController iplayerVoipController_0;

		// Token: 0x0400C6B2 RID: 50866
		private Action action_0;

		// Token: 0x020037B7 RID: 14263
		[CompilerGenerated]
		[Serializable]
		public class Class3403
		{
			// Token: 0x060155B4 RID: 87476 RVA: 0x0026051B File Offset: 0x0025E71B
			public string method_0()
			{
				return "Voip/EnabledTooltip".Localized(null);
			}

			// Token: 0x060155B5 RID: 87477 RVA: 0x00260528 File Offset: 0x0025E728
			public string method_1()
			{
				return "Voip/DisabledTooltip".Localized(null);
			}

			// Token: 0x04012180 RID: 74112
			public static readonly GesturesVoipPanel.Class3403 class3403_0 = new GesturesVoipPanel.Class3403();

			// Token: 0x04012181 RID: 74113
			public static Func<string> func_0;

			// Token: 0x04012182 RID: 74114
			public static Func<string> func_1;
		}
	}
}
