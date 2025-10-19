using System;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT.Weather;
using JsonType;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI.Matchmaker
{
	// Token: 0x02001FF0 RID: 8176
	public class LocationConditionsPanel : UIElement
	{
		// Token: 0x17002A2E RID: 10798
		// (get) Token: 0x0600FD08 RID: 64776 RVA: 0x002230A0 File Offset: 0x002212A0
		public static DateTime DateTime_0
		{
			get
			{
				return new DateTime(2016, 8, 4, 15, 28, 0);
			}
		}

		// Token: 0x17002A2F RID: 10799
		// (get) Token: 0x0600FD09 RID: 64777 RVA: 0x002230B3 File Offset: 0x002212B3
		public static DateTime DateTime_1
		{
			get
			{
				return new DateTime(2016, 8, 4, 3, 28, 0);
			}
		}

		// Token: 0x1400043A RID: 1082
		// (add) Token: 0x0600FD0A RID: 64778 RVA: 0x006005C8 File Offset: 0x005FE7C8
		// (remove) Token: 0x0600FD0B RID: 64779 RVA: 0x00600600 File Offset: 0x005FE800
		public event Action<EDateTime> OnTimeChanged
		{
			[CompilerGenerated]
			add
			{
				Action<EDateTime> action = this.action_0;
				Action<EDateTime> action2;
				do
				{
					action2 = action;
					Action<EDateTime> value2 = (Action<EDateTime>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<EDateTime>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<EDateTime> action = this.action_0;
				Action<EDateTime> action2;
				do
				{
					action2 = action;
					Action<EDateTime> value2 = (Action<EDateTime>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<EDateTime>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x17002A30 RID: 10800
		// (get) Token: 0x0600FD0C RID: 64780 RVA: 0x002230C5 File Offset: 0x002212C5
		// (set) Token: 0x0600FD0D RID: 64781 RVA: 0x002230CD File Offset: 0x002212CD
		public EDateTime SelectedDateTime
		{
			get
			{
				return this.edateTime_0;
			}
			set
			{
				this.edateTime_0 = value;
				Action<EDateTime> action = this.action_0;
				if (action == null)
				{
					return;
				}
				action(this.edateTime_0);
			}
		}

		// Token: 0x17002A31 RID: 10801
		// (get) Token: 0x0600FD0E RID: 64782 RVA: 0x002230EC File Offset: 0x002212EC
		public DateTime DateTime_2
		{
			get
			{
				return this.ginterface225_0.GetCurrentLocationTime;
			}
		}

		// Token: 0x0600FD0F RID: 64783 RVA: 0x00600638 File Offset: 0x005FE838
		public void Start()
		{
			if (this._amTimeToggle != null)
			{
				this._amTimeToggle.onValueChanged.AddListener(new UnityAction<bool>(this.method_2));
			}
			if (this._pmTimeToggle != null)
			{
				this._pmTimeToggle.onValueChanged.AddListener(new UnityAction<bool>(this.method_3));
			}
		}

		// Token: 0x0600FD10 RID: 64784 RVA: 0x0060069C File Offset: 0x005FE89C
		public void Set(GInterface225<RaidSettings> session, RaidSettings raidSettings, bool takeFromCurrent)
		{
			base.ShowGameObject();
			this.ginterface225_0 = session;
			this.edateTime_0 = raidSettings.SelectedDateTime;
			this.bool_1 = takeFromCurrent;
			EWeatherType weatherTypeByNode = this.ginterface225_0.Weather.GetWeatherTypeByNode();
			this.method_1();
			if (this._canvasGroup != null)
			{
				this._canvasGroup.SetUnlockStatus(true, true);
			}
			this._weatherIcon.gameObject.SetActive(weatherTypeByNode != EWeatherType.None);
			LocationSettingsClass.Location selectedLocation = raidSettings.SelectedLocation;
			string a = (selectedLocation != null) ? selectedLocation.Id : null;
			if (!(a == "factory4_day") && !(a == "factory4_night"))
			{
				if (weatherTypeByNode != EWeatherType.None)
				{
					this._weatherIcon.sprite = CacheResourcesPopAbstractClass.Pop<Sprite>("UI/WeatherIcons/" + weatherTypeByNode.ToString());
				}
				this.bool_0 = true;
			}
			else
			{
				this._weatherIcon.sprite = CacheResourcesPopAbstractClass.Pop<Sprite>("UI/WeatherIcons/" + EWeatherType.ClearDay.ToString());
				if (this._amTimeToggle != null && this._pmTimeToggle != null)
				{
					string text = LocationConditionsPanel.DateTime_0.ToString("HH:mm:ss");
					string text2 = LocationConditionsPanel.DateTime_1.ToString("HH:mm:ss");
					this._currentPhaseTime.SetMonospaceText(text, true);
					this._nextPhaseTime.SetMonospaceText(text2, true);
				}
				else
				{
					this._currentPhaseTime.text = ((raidSettings.SelectedDateTime == EDateTime.CURR) ? LocationConditionsPanel.DateTime_0.ToString("HH:mm:ss") : LocationConditionsPanel.DateTime_1.ToString("HH:mm:ss"));
				}
				this.bool_0 = false;
			}
			if (this._amTimeToggle == null && this._pmTimeToggle == null)
			{
				return;
			}
			this._amTimeToggle.isOn = (this.edateTime_0 != EDateTime.PAST);
			this._pmTimeToggle.isOn = (this.edateTime_0 == EDateTime.PAST);
			Action<EDateTime> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(this.edateTime_0);
		}

		// Token: 0x0600FD11 RID: 64785 RVA: 0x006008A4 File Offset: 0x005FEAA4
		public void method_0(LocationSettingsClass.Location location)
		{
			BackendConfigSettingsClass.SeasonActivity seasonActivityConfig = Singleton<BackendConfigSettingsClass>.Instance.SeasonActivityConfig;
			BackendConfigSettingsClass.SeasonActivity.InfectionHalloween infectionHalloween = (seasonActivityConfig != null) ? seasonActivityConfig.InfectionHalloweenConfig : null;
			string text = (location != null) ? location.Id : null;
			if (!(text == "factory4_day") && !(text == "factory4_night"))
			{
				if (text == "Sandbox" || text == "Sandbox_high")
				{
					text = "Sandbox";
				}
			}
			else
			{
				text = "factory4";
			}
			int infection;
			if (location != null && infectionHalloween != null && infectionHalloween.DisplayUIEnabled && infectionHalloween.LocationInfection.TryGetValue(text, out infection))
			{
				this._infectionInfo.SetInfection(infection, infectionHalloween.RedThreatValue);
				this._infectionInfo.ShowGameObject();
				return;
			}
			this._infectionInfo.HideGameObject();
		}

		// Token: 0x0600FD12 RID: 64786 RVA: 0x002230F9 File Offset: 0x002212F9
		public void Update()
		{
			this.method_1();
		}

		// Token: 0x0600FD13 RID: 64787 RVA: 0x00600960 File Offset: 0x005FEB60
		public void method_1()
		{
			if (!this.bool_0)
			{
				return;
			}
			if (!this.bool_1)
			{
				string text = (this.edateTime_0 == EDateTime.CURR) ? this.DateTime_2.ToString("HH:mm:ss") : this.DateTime_2.AddHours(-12.0).ToString("HH:mm:ss");
				this._currentPhaseTime.SetMonospaceText(text, true);
				return;
			}
			string text2 = this.DateTime_2.ToString("HH:mm:ss");
			this._currentPhaseTime.SetMonospaceText(text2, true);
			if (this._nextPhaseTime == null)
			{
				return;
			}
			text2 = this.DateTime_2.AddHours(-12.0).ToString("HH:mm:ss");
			this._nextPhaseTime.SetMonospaceText(text2, true);
		}

		// Token: 0x0600FD15 RID: 64789 RVA: 0x00223109 File Offset: 0x00221309
		[CompilerGenerated]
		public void method_2(bool arg)
		{
			if (arg)
			{
				this.SelectedDateTime = EDateTime.CURR;
			}
		}

		// Token: 0x0600FD16 RID: 64790 RVA: 0x00223115 File Offset: 0x00221315
		[CompilerGenerated]
		public void method_3(bool arg)
		{
			if (arg)
			{
				this.SelectedDateTime = EDateTime.PAST;
			}
		}

		// Token: 0x0400C23C RID: 49724
		public const string DATE_TIME_FORMAT = "HH:mm:ss";

		// Token: 0x0400C23D RID: 49725
		[SerializeField]
		private TextMeshProUGUI _currentPhaseTime;

		// Token: 0x0400C23E RID: 49726
		[SerializeField]
		private TextMeshProUGUI _nextPhaseTime;

		// Token: 0x0400C23F RID: 49727
		[SerializeField]
		private Image _weatherIcon;

		// Token: 0x0400C240 RID: 49728
		[SerializeField]
		private CanvasGroup _canvasGroup;

		// Token: 0x0400C241 RID: 49729
		[SerializeField]
		private Toggle _amTimeToggle;

		// Token: 0x0400C242 RID: 49730
		[SerializeField]
		private Toggle _pmTimeToggle;

		// Token: 0x0400C243 RID: 49731
		[SerializeField]
		private ZombieEventLocationInfectionInfo _infectionInfo;

		// Token: 0x0400C244 RID: 49732
		[CompilerGenerated]
		private Action<EDateTime> action_0;

		// Token: 0x0400C245 RID: 49733
		private bool bool_0;

		// Token: 0x0400C246 RID: 49734
		private GInterface225<RaidSettings> ginterface225_0;

		// Token: 0x0400C247 RID: 49735
		private EDateTime edateTime_0;

		// Token: 0x0400C248 RID: 49736
		private bool bool_1;
	}
}
