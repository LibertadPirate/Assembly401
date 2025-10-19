using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Sirenix.Utilities;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001F60 RID: 8032
	public class AcceptQuestChangeWindow : DialogWindow<GClass3834>
	{
		// Token: 0x1700297C RID: 10620
		// (get) Token: 0x0600F79A RID: 63386 RVA: 0x0021F091 File Offset: 0x0021D291
		public override bool CloseOnAccept
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600F79B RID: 63387 RVA: 0x005EDA3C File Offset: 0x005EBC3C
		public GClass3834 Show(GStruct446 arguments)
		{
			GClass3834 result = base.Show("Confirmation".Localized(null), true);
			this.gstruct446_0 = arguments;
			this._traderReplica.text = arguments.TraderCancelText;
			this.method_6().HandleExceptions();
			this.method_5();
			this.method_4();
			return result;
		}

		// Token: 0x0600F79C RID: 63388 RVA: 0x0021F094 File Offset: 0x0021D294
		public override void Accept()
		{
			if (!this.gstruct446_0.QuestToChange.IsChangeAllowed)
			{
				return;
			}
			this.method_2(false);
			base.Accept();
		}

		// Token: 0x0600F79D RID: 63389 RVA: 0x0021F0B6 File Offset: 0x0021D2B6
		public override void Decline()
		{
			if (!this.bool_1)
			{
				base.Decline();
				return;
			}
			base.CloseSilent();
		}

		// Token: 0x0600F79E RID: 63390 RVA: 0x0021F0CD File Offset: 0x0021D2CD
		public void method_2(bool status)
		{
			this.bool_1 = !status;
			base.AcceptButton.Interactable = status;
		}

		// Token: 0x0600F79F RID: 63391 RVA: 0x0021F0E5 File Offset: 0x0021D2E5
		public override void Update()
		{
			if (!this.gstruct446_0.QuestToChange.IsChangeAllowed)
			{
				this.Close();
			}
			else
			{
				this.method_3();
			}
			base.Update();
		}

		// Token: 0x0600F7A0 RID: 63392 RVA: 0x005EDA8C File Offset: 0x005EBC8C
		public void method_3()
		{
			if (this.gstruct446_0.QuestToChange == null)
			{
				return;
			}
			if (!this.gstruct446_0.QuestToChange.NeedCountdown)
			{
				return;
			}
			if (this.dateTime_0 + TimeSpan.FromSeconds(1.0) > EFTDateTimeClass.UtcNow)
			{
				return;
			}
			if (this.gstruct446_0.QuestToChange.ExpirationDate - EFTDateTimeClass.UtcNowUnixInt < 0)
			{
				return;
			}
			TimeSpan timeSpan = TimeSpan.FromSeconds((double)(this.gstruct446_0.QuestToChange.ExpirationDate - EFTDateTimeClass.UtcNowUnixInt));
			this._timer.SetMonospaceText(timeSpan.DailyQuestFormat(), true);
			this.dateTime_0 = EFTDateTimeClass.UtcNow - TimeSpan.FromMilliseconds((double)timeSpan.Milliseconds);
		}

		// Token: 0x0600F7A1 RID: 63393 RVA: 0x0021F10D File Offset: 0x0021D30D
		public void method_4()
		{
			this._timerElements.ForEach(new Action<GameObject>(this.method_7));
		}

		// Token: 0x0600F7A2 RID: 63394 RVA: 0x005EDB48 File Offset: 0x005EBD48
		public void method_5()
		{
			this._priceContainer.SetActive(this.gstruct446_0.Price.Lines.Any<GClass3842>());
			this.gstruct446_0.Price.Lines.ForEach(new Action<GClass3842>(this.method_8));
		}

		// Token: 0x0600F7A3 RID: 63395 RVA: 0x005EDB98 File Offset: 0x005EBD98
		public Task method_6()
		{
			AcceptQuestChangeWindow.Struct1169 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.acceptQuestChangeWindow_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<AcceptQuestChangeWindow.Struct1169>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600F7A4 RID: 63396 RVA: 0x005EDBDC File Offset: 0x005EBDDC
		public override void Close()
		{
			base.Close();
			foreach (PriceRow priceRow in this.list_1)
			{
				UnityEngine.Object.Destroy(priceRow.gameObject);
			}
			this.list_1.Clear();
			this.method_2(true);
			this.dateTime_0 = default(DateTime);
		}

		// Token: 0x0600F7A6 RID: 63398 RVA: 0x0021F13A File Offset: 0x0021D33A
		[CompilerGenerated]
		public void method_7(GameObject te)
		{
			te.SetActive(this.gstruct446_0.QuestToChange.NeedCountdown);
		}

		// Token: 0x0600F7A7 RID: 63399 RVA: 0x005EDC58 File Offset: 0x005EBE58
		[CompilerGenerated]
		public void method_8(GClass3842 priceInfo)
		{
			PriceRow priceRow = UnityEngine.Object.Instantiate<PriceRow>(this._priceRowOriginal, this._priceContainer.transform, false);
			this.list_1.Add(priceRow);
			priceRow.Show(priceInfo);
		}

		// Token: 0x0400BDBD RID: 48573
		[SerializeField]
		private TextMeshProUGUI _traderReplica;

		// Token: 0x0400BDBE RID: 48574
		[SerializeField]
		private TextMeshProUGUI _timer;

		// Token: 0x0400BDBF RID: 48575
		[SerializeField]
		private Image _avatar;

		// Token: 0x0400BDC0 RID: 48576
		[SerializeField]
		private GameObject _loader;

		// Token: 0x0400BDC1 RID: 48577
		[SerializeField]
		private GameObject _priceContainer;

		// Token: 0x0400BDC2 RID: 48578
		[SerializeField]
		private GameObject[] _timerElements;

		// Token: 0x0400BDC3 RID: 48579
		[SerializeField]
		private PriceRow _priceRowOriginal;

		// Token: 0x0400BDC4 RID: 48580
		private readonly List<PriceRow> list_1 = new List<PriceRow>();

		// Token: 0x0400BDC5 RID: 48581
		private GStruct446 gstruct446_0;

		// Token: 0x0400BDC6 RID: 48582
		private bool bool_1;

		// Token: 0x0400BDC7 RID: 48583
		private DateTime dateTime_0;
	}
}
