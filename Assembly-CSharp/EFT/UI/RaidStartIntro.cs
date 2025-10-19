using System;
using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001D93 RID: 7571
	public class RaidStartIntro : UIElement
	{
		// Token: 0x170027F2 RID: 10226
		// (get) Token: 0x0600E7E6 RID: 59366 RVA: 0x00212785 File Offset: 0x00210985
		// (set) Token: 0x0600E7E7 RID: 59367 RVA: 0x0021278D File Offset: 0x0021098D
		public float AlphaMultiplier
		{
			get
			{
				return this.float_3;
			}
			set
			{
				this.float_3 = value;
				this._canvasGroup.alpha = this.float_2 * this.float_3;
			}
		}

		// Token: 0x0600E7E8 RID: 59368 RVA: 0x005B1A5C File Offset: 0x005AFC5C
		public void ShowIntro(long raidNumber, DateTime registrationDate, GameDateTime locationTime, EPlayerSide side, string playerName, string location)
		{
			RaidStartIntro.Class2771 @class = new RaidStartIntro.Class2771();
			@class.raidStartIntro_0 = this;
			@class.playerName = playerName;
			@class.location = location;
			base.ShowGameObject();
			this.Reset();
			this.dateTime_0 = registrationDate;
			this.gameDateTime_0 = locationTime;
			this.bool_0 = false;
			base.StartCoroutine(this.method_1(this._raidNumberLabel, string.Format("Raid №{0}".Localized(null), raidNumber)));
			this.WaitSeconds(0.3f, new Action(@class.method_0));
		}

		// Token: 0x0600E7E9 RID: 59369 RVA: 0x005B1AE8 File Offset: 0x005AFCE8
		public void Update()
		{
			if (this.gameDateTime_0 == null)
			{
				return;
			}
			DateTime dateTime = this.gameDateTime_0.Calculate();
			int hours = dateTime.TimeOfDay.Hours;
			bool flag = hours >= 13 && (hours <= 24 || hours <= 0);
			this.string_0 = string.Concat(new string[]
			{
				"Day".Localized(null),
				" ",
				this.dateTime_0.ToString("dd " + dateTime.ToString("hh:mm:ss")),
				" ",
				flag ? "PM" : "AM"
			});
			if (this.bool_0)
			{
				this._dayLabel.text = this.string_0;
			}
		}

		// Token: 0x0600E7EA RID: 59370 RVA: 0x002127AE File Offset: 0x002109AE
		public IEnumerator method_0()
		{
			RaidStartIntro.Class2772 @class = new RaidStartIntro.Class2772(0);
			@class.raidStartIntro_0 = this;
			return @class;
		}

		// Token: 0x0600E7EB RID: 59371 RVA: 0x002127BD File Offset: 0x002109BD
		public IEnumerator method_1(CustomTextMeshProUGUI label, string to)
		{
			RaidStartIntro.Class2773 @class = new RaidStartIntro.Class2773(0);
			@class.label = label;
			@class.to = to;
			return @class;
		}

		// Token: 0x0600E7EC RID: 59372 RVA: 0x002127D3 File Offset: 0x002109D3
		public IEnumerator method_2(CustomTextMeshProUGUI label)
		{
			RaidStartIntro.Class2774 @class = new RaidStartIntro.Class2774(0);
			@class.raidStartIntro_0 = this;
			@class.label = label;
			return @class;
		}

		// Token: 0x0600E7ED RID: 59373 RVA: 0x005B1BB0 File Offset: 0x005AFDB0
		public void Reset()
		{
			base.StopAllCoroutines();
			this.float_2 = 1f;
			this._raidNumberLabel.text = string.Empty;
			this._dayLabel.text = string.Empty;
			this._nameLabel.text = string.Empty;
			this._locationLabel.text = string.Empty;
		}

		// Token: 0x0400AF98 RID: 44952
		private const float float_0 = 0.3f;

		// Token: 0x0400AF99 RID: 44953
		private const float float_1 = 4f;

		// Token: 0x0400AF9A RID: 44954
		[SerializeField]
		private CanvasGroup _canvasGroup;

		// Token: 0x0400AF9B RID: 44955
		[SerializeField]
		private CustomTextMeshProUGUI _raidNumberLabel;

		// Token: 0x0400AF9C RID: 44956
		[SerializeField]
		private CustomTextMeshProUGUI _dayLabel;

		// Token: 0x0400AF9D RID: 44957
		[SerializeField]
		private CustomTextMeshProUGUI _nameLabel;

		// Token: 0x0400AF9E RID: 44958
		[SerializeField]
		private CustomTextMeshProUGUI _locationLabel;

		// Token: 0x0400AF9F RID: 44959
		private string string_0 = string.Empty;

		// Token: 0x0400AFA0 RID: 44960
		private DateTime dateTime_0;

		// Token: 0x0400AFA1 RID: 44961
		private GameDateTime gameDateTime_0;

		// Token: 0x0400AFA2 RID: 44962
		private bool bool_0;

		// Token: 0x0400AFA3 RID: 44963
		private float float_2 = 1f;

		// Token: 0x0400AFA4 RID: 44964
		private float float_3 = 1f;

		// Token: 0x020033E2 RID: 13282
		[CompilerGenerated]
		public class Class2771
		{
			// Token: 0x060149F0 RID: 84464 RVA: 0x006F4BD4 File Offset: 0x006F2DD4
			public void method_0()
			{
				this.raidStartIntro_0.StartCoroutine(this.raidStartIntro_0.method_2(this.raidStartIntro_0._dayLabel));
				MonoBehaviour component = this.raidStartIntro_0;
				float time = 0.3f;
				Action action;
				if ((action = this.action_2) == null)
				{
					action = (this.action_2 = new Action(this.method_1));
				}
				component.WaitSeconds(time, action);
			}

			// Token: 0x060149F1 RID: 84465 RVA: 0x006F4C34 File Offset: 0x006F2E34
			public void method_1()
			{
				this.raidStartIntro_0.StartCoroutine(this.raidStartIntro_0.method_1(this.raidStartIntro_0._nameLabel, this.playerName.Transliterate()));
				MonoBehaviour component = this.raidStartIntro_0;
				float time = 0.3f;
				Action action;
				if ((action = this.action_1) == null)
				{
					action = (this.action_1 = new Action(this.method_2));
				}
				component.WaitSeconds(time, action);
			}

			// Token: 0x060149F2 RID: 84466 RVA: 0x006F4CA0 File Offset: 0x006F2EA0
			public void method_2()
			{
				this.raidStartIntro_0.StartCoroutine(this.raidStartIntro_0.method_1(this.raidStartIntro_0._locationLabel, this.location));
				MonoBehaviour component = this.raidStartIntro_0;
				float time = 4f;
				Action action;
				if ((action = this.action_0) == null)
				{
					action = (this.action_0 = new Action(this.method_3));
				}
				component.WaitSeconds(time, action);
			}

			// Token: 0x060149F3 RID: 84467 RVA: 0x00257EBD File Offset: 0x002560BD
			public void method_3()
			{
				this.raidStartIntro_0.StartCoroutine(this.raidStartIntro_0.method_0());
				this.raidStartIntro_0.WaitSeconds(4f, new Action(this.raidStartIntro_0.Close));
			}

			// Token: 0x0401147C RID: 70780
			public RaidStartIntro raidStartIntro_0;

			// Token: 0x0401147D RID: 70781
			public string playerName;

			// Token: 0x0401147E RID: 70782
			public string location;

			// Token: 0x0401147F RID: 70783
			public Action action_0;

			// Token: 0x04011480 RID: 70784
			public Action action_1;

			// Token: 0x04011481 RID: 70785
			public Action action_2;
		}
	}
}
