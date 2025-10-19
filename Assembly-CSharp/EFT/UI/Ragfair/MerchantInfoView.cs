using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Ragfair
{
	// Token: 0x02002090 RID: 8336
	public class MerchantInfoView : UIElement
	{
		// Token: 0x17002AFB RID: 11003
		// (get) Token: 0x060103FB RID: 66555 RVA: 0x00228C30 File Offset: 0x00226E30
		public Color32 Color32_0
		{
			get
			{
				return new Color32(197, 195, 178, byte.MaxValue);
			}
		}

		// Token: 0x17002AFC RID: 11004
		// (get) Token: 0x060103FC RID: 66556 RVA: 0x00228C4B File Offset: 0x00226E4B
		public Color32 Color32_1
		{
			get
			{
				return new Color32(232, 0, 0, byte.MaxValue);
			}
		}

		// Token: 0x060103FD RID: 66557 RVA: 0x0061E5D0 File Offset: 0x0061C7D0
		public void Show(RagFairClass ragfair, Offer.GClass3939 merchant, bool isMyOffer)
		{
			MerchantInfoView.Class3448 @class = new MerchantInfoView.Class3448();
			@class.ragfair = ragfair;
			@class.merchantInfoView_0 = this;
			this.UI.Dispose();
			base.ShowGameObject();
			this._specialIcon.Show(merchant.SelectedMemberType, null, true, 0);
			this._rankPanel.Close();
			float num = isMyOffer ? @class.ragfair.MyRating : merchant.Rating;
			bool flag = isMyOffer ? @class.ragfair.IsRatingGrowing : merchant.IsRatingGrowing;
			this._merchantName.text = merchant.CorrectedNickname;
			this._merchantReputation.text = num.ToString("F2");
			this._positiveReputation.SetActive(flag);
			this._negativeReputation.SetActive(!flag);
			this._merchantReputation.color = ((num < 0f) ? this.Color32_1 : this.Color32_0);
			this._reputationIcon.SetActive(true);
			this._standingIcon.SetActive(false);
			this.method_1(merchant.Avatar).HandleExceptions();
			if (!isMyOffer)
			{
				return;
			}
			@class.ragfair.OnRatingUpdated += this.method_0;
			this.UI.AddDisposable(new Action(@class.method_0));
		}

		// Token: 0x060103FE RID: 66558 RVA: 0x00228C5E File Offset: 0x00226E5E
		public void method_0(float rating, bool isRatingGrowing)
		{
			if (this == null)
			{
				return;
			}
			this._merchantReputation.text = rating.ToString("F2");
			this._positiveReputation.SetActive(isRatingGrowing);
			this._negativeReputation.SetActive(!isRatingGrowing);
		}

		// Token: 0x060103FF RID: 66559 RVA: 0x0061E714 File Offset: 0x0061C914
		public void Show([CanBeNull] Profile.TraderInfo traderInfo)
		{
			this.UI.Dispose();
			base.ShowGameObject();
			if (traderInfo == null)
			{
				this._rankPanel.HideGameObject();
				this._merchantName.text = string.Empty;
				this._merchantReputation.text = string.Empty;
				return;
			}
			this._specialIcon.Close();
			this._rankPanel.Show(traderInfo.LoyaltyLevel, traderInfo.MaxLoyaltyLevel);
			this._merchantName.text = traderInfo.Settings.Nickname.Localized(null);
			this._merchantReputation.text = traderInfo.Standing.ToString("F2");
			this._merchantReputation.color = this.Color32_0;
			this._positiveReputation.SetActive(false);
			this._negativeReputation.SetActive(false);
			this._reputationIcon.SetActive(false);
			this._standingIcon.SetActive(true);
			this.method_2(traderInfo).HandleExceptions();
		}

		// Token: 0x06010400 RID: 66560 RVA: 0x0061E810 File Offset: 0x0061CA10
		public Task method_1(string path)
		{
			MerchantInfoView.Struct1240 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.merchantInfoView_0 = this;
			@struct.path = path;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<MerchantInfoView.Struct1240>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06010401 RID: 66561 RVA: 0x0061E85C File Offset: 0x0061CA5C
		public Task method_2(Profile.TraderInfo traderInfo)
		{
			MerchantInfoView.Struct1241 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.merchantInfoView_0 = this;
			@struct.traderInfo = traderInfo;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<MerchantInfoView.Struct1241>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06010402 RID: 66562 RVA: 0x0061E8A8 File Offset: 0x0061CAA8
		public void method_3(bool visible)
		{
			if (this._loader != null)
			{
				this._loader.SetActive(visible);
			}
			if (this._avatar != null)
			{
				this._avatar.color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, visible ? 0 : byte.MaxValue);
			}
		}

		// Token: 0x06010403 RID: 66563 RVA: 0x00228C9C File Offset: 0x00226E9C
		public void SetExpandedStatus(bool status)
		{
			this._avatar.gameObject.SetActive(status);
		}

		// Token: 0x0400C7BE RID: 51134
		[SerializeField]
		private Image _avatar;

		// Token: 0x0400C7BF RID: 51135
		[SerializeField]
		private GameObject _loader;

		// Token: 0x0400C7C0 RID: 51136
		[SerializeField]
		private Sprite _defaultAvatar;

		// Token: 0x0400C7C1 RID: 51137
		[SerializeField]
		private ChatSpecialIcon _specialIcon;

		// Token: 0x0400C7C2 RID: 51138
		[SerializeField]
		private RankPanel _rankPanel;

		// Token: 0x0400C7C3 RID: 51139
		[SerializeField]
		private GameObject _reputationIcon;

		// Token: 0x0400C7C4 RID: 51140
		[SerializeField]
		private GameObject _standingIcon;

		// Token: 0x0400C7C5 RID: 51141
		[SerializeField]
		private TextMeshProUGUI _merchantName;

		// Token: 0x0400C7C6 RID: 51142
		[SerializeField]
		private TextMeshProUGUI _merchantReputation;

		// Token: 0x0400C7C7 RID: 51143
		[SerializeField]
		private GameObject _positiveReputation;

		// Token: 0x0400C7C8 RID: 51144
		[SerializeField]
		private GameObject _negativeReputation;

		// Token: 0x020037F2 RID: 14322
		[CompilerGenerated]
		public class Class3448
		{
			// Token: 0x0601566A RID: 87658 RVA: 0x00260D94 File Offset: 0x0025EF94
			public void method_0()
			{
				this.ragfair.OnRatingUpdated -= this.merchantInfoView_0.method_0;
			}

			// Token: 0x04012240 RID: 74304
			public RagFairClass ragfair;

			// Token: 0x04012241 RID: 74305
			public MerchantInfoView merchantInfoView_0;
		}
	}
}
