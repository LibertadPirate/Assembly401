using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI.Ragfair
{
	// Token: 0x020020AC RID: 8364
	public class RenewOfferWindow : UIElement
	{
		// Token: 0x17002B32 RID: 11058
		// (get) Token: 0x0601053E RID: 66878 RVA: 0x00229A37 File Offset: 0x00227C37
		// (set) Token: 0x0601053F RID: 66879 RVA: 0x00229A3F File Offset: 0x00227C3F
		public Offer Offer { get; set; }

		// Token: 0x17002B33 RID: 11059
		// (get) Token: 0x06010540 RID: 66880 RVA: 0x00229A48 File Offset: 0x00227C48
		// (set) Token: 0x06010541 RID: 66881 RVA: 0x00229A50 File Offset: 0x00227C50
		public TimeSpan CurrentTime { get; set; }

		// Token: 0x17002B34 RID: 11060
		// (get) Token: 0x06010542 RID: 66882 RVA: 0x00229A59 File Offset: 0x00227C59
		// (set) Token: 0x06010543 RID: 66883 RVA: 0x00229A61 File Offset: 0x00227C61
		public int HoursCount { get; set; }

		// Token: 0x17002B35 RID: 11061
		// (get) Token: 0x06010544 RID: 66884 RVA: 0x00229A6A File Offset: 0x00227C6A
		// (set) Token: 0x06010545 RID: 66885 RVA: 0x00229A72 File Offset: 0x00227C72
		public bool Prioritized { get; set; }

		// Token: 0x17002B36 RID: 11062
		// (get) Token: 0x06010546 RID: 66886 RVA: 0x00625630 File Offset: 0x00623830
		public TimeSpan TimeSpan_0
		{
			get
			{
				return this.CurrentTime.Subtract(TimeSpan.FromHours(1.0));
			}
		}

		// Token: 0x17002B37 RID: 11063
		// (get) Token: 0x06010547 RID: 66887 RVA: 0x0062565C File Offset: 0x0062385C
		public TimeSpan TimeSpan_1
		{
			get
			{
				return this.CurrentTime.Add(TimeSpan.FromHours(1.0));
			}
		}

		// Token: 0x06010548 RID: 66888 RVA: 0x00625688 File Offset: 0x00623888
		public void Awake()
		{
			this._captionPanel.AddComponent<UIDragComponent>().Init(base.RectTransform, false);
			this._minusButton.onClick.AddListener(new UnityAction(this.method_3));
			this._plusButton.onClick.AddListener(new UnityAction(this.method_4));
			this._renewButton.OnClick.AddListener(new UnityAction(this.method_1));
			this._closeButton.onClick.AddListener(new UnityAction(this.Close));
		}

		// Token: 0x06010549 RID: 66889 RVA: 0x00625720 File Offset: 0x00623920
		public void Show(InventoryController inventoryController, RagFairClass ragfair, Offer offer, TimeSpan time, Action onRenew)
		{
			this.inventoryController_0 = inventoryController;
			this.ragFairClass = ragfair;
			this.Offer = offer;
			this.timeSpan_1 = time;
			this.CurrentTime = time;
			this.action_0 = onRenew;
			this.HoursCount = 0;
			TimeSpan timeSpan = RagFairClass.Settings.DefaultDuration.MultiplyByPercent(offer.RenewPercent);
			this.timeSpan_2 = timeSpan;
			this._captionLabel.text = offer.ShortName.Localized(null);
			this.ragFairClass.OnOfferRemoved += this.method_0;
			this.UI.AddDisposable(new Action(this.method_5));
			base.ShowGameObject();
			this.method_2();
		}

		// Token: 0x0601054A RID: 66890 RVA: 0x00229A7B File Offset: 0x00227C7B
		public void method_0(string offerId)
		{
			if (this.Offer.Id == offerId)
			{
				this.Close();
			}
		}

		// Token: 0x0601054B RID: 66891 RVA: 0x00229A96 File Offset: 0x00227C96
		public void method_1()
		{
			Action action = this.action_0;
			if (action != null)
			{
				action();
			}
			this.Close();
		}

		// Token: 0x0601054C RID: 66892 RVA: 0x006257D0 File Offset: 0x006239D0
		public void method_2()
		{
			int num = this.TimeSpan_0.CompareTo(this.timeSpan_1);
			this._minusButtonGroup.SetUnlockStatus(num >= 0, true);
			int num2 = this.TimeSpan_1.CompareTo(this.timeSpan_2);
			this._plusButtonGroup.SetUnlockStatus(num2 <= 0, true);
			this._currentTimeLabel.text = this.CurrentTime.RagfairDateFormatLong();
			float num3 = (float)((this.Offer.ItemsCost + this.Offer.RequirementsCost) * this.Offer.CurrentItemCount) * (RagFairClass.Settings.renewPricePerHour / 100f) * (float)this.HoursCount;
			this._taxPriceLabel.text = num3.FormatSeparate(" ") + " ₽";
			float num4 = num3;
			Dictionary<ECurrencyType, int> moneySums = GClass3373.GetMoneySums(this.inventoryController_0.Inventory.Stash.Grid.ContainedItems.Keys);
			bool flag = num4 <= (float)moneySums[ECurrencyType.RUB];
			this._renewButton.Interactable = (flag && num4 > 0f);
		}

		// Token: 0x0601054E RID: 66894 RVA: 0x006258F8 File Offset: 0x00623AF8
		[CompilerGenerated]
		public void method_3()
		{
			int hoursCount = this.HoursCount;
			this.HoursCount = hoursCount - 1;
			this.CurrentTime = this.TimeSpan_0;
			this.method_2();
		}

		// Token: 0x0601054F RID: 66895 RVA: 0x00625928 File Offset: 0x00623B28
		[CompilerGenerated]
		public void method_4()
		{
			int hoursCount = this.HoursCount;
			this.HoursCount = hoursCount + 1;
			this.CurrentTime = this.TimeSpan_1;
			this.method_2();
		}

		// Token: 0x06010550 RID: 66896 RVA: 0x00229AB7 File Offset: 0x00227CB7
		[CompilerGenerated]
		public void method_5()
		{
			this.ragFairClass.OnOfferRemoved -= this.method_0;
		}

		// Token: 0x0400C93B RID: 51515
		[SerializeField]
		private GameObject _captionPanel;

		// Token: 0x0400C93C RID: 51516
		[SerializeField]
		private CustomTextMeshProUGUI _captionLabel;

		// Token: 0x0400C93D RID: 51517
		[SerializeField]
		private Button _closeButton;

		// Token: 0x0400C93E RID: 51518
		[SerializeField]
		private CustomTextMeshProUGUI _currentTimeLabel;

		// Token: 0x0400C93F RID: 51519
		[SerializeField]
		private CanvasGroup _minusButtonGroup;

		// Token: 0x0400C940 RID: 51520
		[SerializeField]
		private CanvasGroup _plusButtonGroup;

		// Token: 0x0400C941 RID: 51521
		[SerializeField]
		private Button _minusButton;

		// Token: 0x0400C942 RID: 51522
		[SerializeField]
		private Button _plusButton;

		// Token: 0x0400C943 RID: 51523
		[SerializeField]
		private DefaultUIButton _renewButton;

		// Token: 0x0400C944 RID: 51524
		[SerializeField]
		private CustomTextMeshProUGUI _taxPriceLabel;

		// Token: 0x0400C945 RID: 51525
		[CompilerGenerated]
		private Offer offer_0;

		// Token: 0x0400C946 RID: 51526
		[CompilerGenerated]
		private TimeSpan timeSpan_0;

		// Token: 0x0400C947 RID: 51527
		[CompilerGenerated]
		private int int_0;

		// Token: 0x0400C948 RID: 51528
		[CompilerGenerated]
		private bool bool_0;

		// Token: 0x0400C949 RID: 51529
		private Action action_0;

		// Token: 0x0400C94A RID: 51530
		private RagFairClass ragFairClass;

		// Token: 0x0400C94B RID: 51531
		private InventoryController inventoryController_0;

		// Token: 0x0400C94C RID: 51532
		private TimeSpan timeSpan_1;

		// Token: 0x0400C94D RID: 51533
		private TimeSpan timeSpan_2;
	}
}
