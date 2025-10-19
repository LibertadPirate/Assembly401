using System;
using System.Runtime.CompilerServices;
using EFT.Weather;
using JsonType;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI.Matchmaker
{
	// Token: 0x02001FF1 RID: 8177
	public class LocationConditionsPanelFactory : UIElement
	{
		// Token: 0x17002A32 RID: 10802
		// (get) Token: 0x0600FD17 RID: 64791 RVA: 0x00223121 File Offset: 0x00221321
		// (set) Token: 0x0600FD18 RID: 64792 RVA: 0x00223129 File Offset: 0x00221329
		public EDateTime EDateTime_0 { get; set; }

		// Token: 0x17002A33 RID: 10803
		// (get) Token: 0x0600FD19 RID: 64793 RVA: 0x00223132 File Offset: 0x00221332
		public static DateTime DateTime_0
		{
			get
			{
				return new DateTime(2016, 8, 4, 15, 28, 0);
			}
		}

		// Token: 0x17002A34 RID: 10804
		// (get) Token: 0x0600FD1A RID: 64794 RVA: 0x00223145 File Offset: 0x00221345
		public static DateTime DateTime_1
		{
			get
			{
				return new DateTime(2016, 8, 4, 3, 28, 0);
			}
		}

		// Token: 0x0600FD1B RID: 64795 RVA: 0x00600A30 File Offset: 0x005FEC30
		public void Awake()
		{
			if (this._amTimeToggle != null)
			{
				this._amTimeToggle.onValueChanged.AddListener(new UnityAction<bool>(this.method_0));
			}
			if (this._pmTimeToggle != null)
			{
				this._pmTimeToggle.onValueChanged.AddListener(new UnityAction<bool>(this.method_1));
			}
		}

		// Token: 0x0600FD1C RID: 64796 RVA: 0x00600A94 File Offset: 0x005FEC94
		public void Set(EDateTime selectedTime, Action<EDateTime> onDateTimeSelected)
		{
			this.EDateTime_0 = selectedTime;
			this.action_0 = onDateTimeSelected;
			base.ShowGameObject();
			this._weatherIcon.sprite = CacheResourcesPopAbstractClass.Pop<Sprite>("UI/WeatherIcons/" + EWeatherType.ClearDay.ToString());
			if (this._amTimeToggle != null && this._pmTimeToggle != null)
			{
				string text = LocationConditionsPanelFactory.DateTime_0.ToString("HH:mm:ss");
				string text2 = LocationConditionsPanelFactory.DateTime_1.ToString("HH:mm:ss");
				this._currentPhaseTime.SetMonospaceText(text, true);
				this._nextPhaseTime.SetMonospaceText(text2, true);
				this._amTimeToggle.isOn = (selectedTime != EDateTime.PAST);
				this._pmTimeToggle.isOn = (selectedTime == EDateTime.PAST);
				onDateTimeSelected(this.EDateTime_0);
				return;
			}
			this._currentPhaseTime.text = ((selectedTime == EDateTime.CURR) ? LocationConditionsPanelFactory.DateTime_0.ToString("HH:mm:ss") : LocationConditionsPanelFactory.DateTime_1.ToString("HH:mm:ss"));
		}

		// Token: 0x0600FD1E RID: 64798 RVA: 0x0022315F File Offset: 0x0022135F
		[CompilerGenerated]
		public void method_0(bool arg)
		{
			if (!arg)
			{
				return;
			}
			this.EDateTime_0 = EDateTime.CURR;
			this.action_0(EDateTime.CURR);
		}

		// Token: 0x0600FD1F RID: 64799 RVA: 0x00223178 File Offset: 0x00221378
		[CompilerGenerated]
		public void method_1(bool arg)
		{
			if (!arg)
			{
				return;
			}
			this.EDateTime_0 = EDateTime.PAST;
			this.action_0(EDateTime.PAST);
		}

		// Token: 0x0400C249 RID: 49737
		[SerializeField]
		private TextMeshProUGUI _currentPhaseTime;

		// Token: 0x0400C24A RID: 49738
		[SerializeField]
		private TextMeshProUGUI _nextPhaseTime;

		// Token: 0x0400C24B RID: 49739
		[SerializeField]
		private Image _weatherIcon;

		// Token: 0x0400C24C RID: 49740
		[SerializeField]
		private Toggle _amTimeToggle;

		// Token: 0x0400C24D RID: 49741
		[SerializeField]
		private Toggle _pmTimeToggle;

		// Token: 0x0400C24E RID: 49742
		private Coroutine coroutine_0;

		// Token: 0x0400C24F RID: 49743
		private Action<EDateTime> action_0;

		// Token: 0x0400C250 RID: 49744
		[CompilerGenerated]
		private EDateTime edateTime_0;
	}
}
