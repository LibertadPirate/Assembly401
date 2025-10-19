using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT.UI.Tutorial;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Matchmaker
{
	// Token: 0x02001FF5 RID: 8181
	public class MatchmakerBannersPanel : UIElement
	{
		// Token: 0x17002A37 RID: 10807
		// (get) Token: 0x0600FD4B RID: 64843 RVA: 0x0022342A File Offset: 0x0022162A
		public int Int32_0
		{
			get
			{
				this.int_0++;
				this.int_0 %= this.list_0.Count;
				return this.int_0;
			}
		}

		// Token: 0x0600FD4C RID: 64844 RVA: 0x006017D0 File Offset: 0x005FF9D0
		public Task Show(LocationSettingsClass.Location location, ESideType side, ProfileStats stats, GInterface221 textureLoader)
		{
			MatchmakerBannersPanel.Struct1217 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.matchmakerBannersPanel_0 = this;
			@struct.location = location;
			@struct.side = side;
			@struct.stats = stats;
			@struct.textureLoader = textureLoader;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<MatchmakerBannersPanel.Struct1217>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600FD4D RID: 64845 RVA: 0x00601834 File Offset: 0x005FFA34
		public Task method_0(LocationSettingsClass.Location.GClass1428 banner, GInterface221 textureLoader)
		{
			MatchmakerBannersPanel.Struct1218 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.matchmakerBannersPanel_0 = this;
			@struct.banner = banner;
			@struct.textureLoader = textureLoader;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<MatchmakerBannersPanel.Struct1218>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600FD4E RID: 64846 RVA: 0x00601888 File Offset: 0x005FFA88
		public void Update()
		{
			if (this.float_1 + 10f <= Time.time && !this.bool_0 && this.list_0.Count > 0)
			{
				this.float_1 = Time.time;
				this.method_2(this.list_0.ElementAt(this.int_0), false);
				this.method_2(this.list_0.ElementAt(this.Int32_0), true);
				return;
			}
		}

		// Token: 0x0600FD4F RID: 64847 RVA: 0x006018FC File Offset: 0x005FFAFC
		public MatchmakerBanner method_1(string bannerName, string description, Sprite sprite)
		{
			MatchmakerBannersPanel.Class3322 @class = new MatchmakerBannersPanel.Class3322();
			@class.matchmakerBannersPanel_0 = this;
			@class.bannerImage = UnityEngine.Object.Instantiate<MatchmakerBanner>(this._bannerImageTemplate);
			@class.bannerImage.RectTransform().SetRectTransformParent(this._bannerImagesPlaceholder);
			@class.bannerImage.Init(bannerName, description, sprite);
			@class.bannerButton = UnityEngine.Object.Instantiate<BannerPageToggle>(this._bannerPageTemplate, this._bannerPagesPlaceholder, true);
			@class.currentBanner = new GClass3930(@class.bannerImage, @class.bannerButton);
			this._toggleGroup.RegisterToggle(@class.bannerButton);
			@class.bannerButton.Init(this._toggleGroup, @class.bannerImage);
			@class.bannerButton.OnSelected += @class.method_0;
			this.UI.AddDisposable(new Action(@class.method_1));
			this.UI.AddDisposable<BannerPageToggle>(@class.bannerButton);
			this.UI.AddDisposable<MatchmakerBanner>(@class.bannerImage);
			this.list_0.Add(@class.currentBanner);
			return @class.bannerImage;
		}

		// Token: 0x0600FD50 RID: 64848 RVA: 0x00601A0C File Offset: 0x005FFC0C
		public void method_2(GClass3930 bannerWithToggle, bool visible)
		{
			if (visible)
			{
				MatchmakerBanner banner = bannerWithToggle.Banner;
				if (!string.IsNullOrEmpty(banner.BannerName))
				{
					this._bannerHeader.text = banner.BannerName.Localized(null);
				}
				if (!string.IsNullOrEmpty(banner.BannerDescription))
				{
					string text = banner.BannerDescription.Localized(null);
					if (!string.IsNullOrEmpty(text) && !text.Equals(banner.BannerDescription))
					{
						this._bannerDescription.text = text;
						this._bannerDescription.gameObject.SetActive(true);
					}
					else
					{
						this._bannerDescription.text = string.Empty;
						this._bannerDescription.gameObject.SetActive(false);
					}
				}
				else
				{
					this._bannerDescription.gameObject.SetActive(false);
				}
			}
			bannerWithToggle.Banner.SetSelected(visible);
			bannerWithToggle.Toggle.SetSprite(visible);
		}

		// Token: 0x0600FD51 RID: 64849 RVA: 0x00223458 File Offset: 0x00221658
		public override void Close()
		{
			base.Close();
			this.list_0.Clear();
			this.int_0 = 0;
			this.bool_0 = false;
			this.float_1 = 0f;
			this._toggleGroup.SetAllTogglesOff(true);
		}

		// Token: 0x0400C270 RID: 49776
		private const float float_0 = 10f;

		// Token: 0x0400C271 RID: 49777
		public KeyBannerGenerator KeyBannerGenerator;

		// Token: 0x0400C272 RID: 49778
		[SerializeField]
		private ToggleGroup _toggleGroup;

		// Token: 0x0400C273 RID: 49779
		[SerializeField]
		private MatchmakerBanner _bannerImageTemplate;

		// Token: 0x0400C274 RID: 49780
		[SerializeField]
		private BannerPageToggle _bannerPageTemplate;

		// Token: 0x0400C275 RID: 49781
		[SerializeField]
		private Sprite _savageSprite;

		// Token: 0x0400C276 RID: 49782
		[SerializeField]
		private CustomTextMeshProUGUI _bannerHeader;

		// Token: 0x0400C277 RID: 49783
		[SerializeField]
		private CustomTextMeshProUGUI _bannerDescription;

		// Token: 0x0400C278 RID: 49784
		[SerializeField]
		private RectTransform _bannerPagesPlaceholder;

		// Token: 0x0400C279 RID: 49785
		[SerializeField]
		private RectTransform _bannerImagesPlaceholder;

		// Token: 0x0400C27A RID: 49786
		private readonly List<GClass3930> list_0 = new List<GClass3930>();

		// Token: 0x0400C27B RID: 49787
		private bool bool_0;

		// Token: 0x0400C27C RID: 49788
		private bool bool_1;

		// Token: 0x0400C27D RID: 49789
		private float float_1;

		// Token: 0x0400C27E RID: 49790
		private int int_0;

		// Token: 0x02003748 RID: 14152
		[CompilerGenerated]
		public class Class3322
		{
			// Token: 0x0601543D RID: 87101 RVA: 0x00710560 File Offset: 0x0070E760
			public void method_0(bool visible)
			{
				foreach (GClass3930 gclass in this.matchmakerBannersPanel_0.list_0)
				{
					if (gclass != this.currentBanner)
					{
						gclass.Banner.SetSelected(false);
						gclass.Toggle.SetSprite(false);
					}
				}
				if (!visible && !this.matchmakerBannersPanel_0.bool_0 && this.matchmakerBannersPanel_0.list_0[this.matchmakerBannersPanel_0.int_0].Banner != this.bannerImage)
				{
					this.matchmakerBannersPanel_0.method_2(this.matchmakerBannersPanel_0.list_0[this.matchmakerBannersPanel_0.int_0], false);
				}
				this.matchmakerBannersPanel_0.method_2(this.currentBanner, visible);
				if (!this.matchmakerBannersPanel_0.bool_1)
				{
					this.matchmakerBannersPanel_0.bool_1 = true;
					return;
				}
				if (visible)
				{
					this.matchmakerBannersPanel_0.bool_0 = true;
				}
			}

			// Token: 0x0601543E RID: 87102 RVA: 0x0025F180 File Offset: 0x0025D380
			public void method_1()
			{
				this.bannerButton.OnSelected -= this.method_0;
			}

			// Token: 0x04011FF4 RID: 73716
			public MatchmakerBannersPanel matchmakerBannersPanel_0;

			// Token: 0x04011FF5 RID: 73717
			public GClass3930 currentBanner;

			// Token: 0x04011FF6 RID: 73718
			public MatchmakerBanner bannerImage;

			// Token: 0x04011FF7 RID: 73719
			public BannerPageToggle bannerButton;
		}
	}
}
