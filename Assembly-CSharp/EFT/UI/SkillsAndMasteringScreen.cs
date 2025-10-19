using System;
using System.Runtime.CompilerServices;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001ECE RID: 7886
	public class SkillsAndMasteringScreen : UIElement
	{
		// Token: 0x0600F2CE RID: 62158 RVA: 0x0021B365 File Offset: 0x00219565
		public void Awake()
		{
			this.gclass3808_0 = new GClass3808(new Tab[]
			{
				this._skillsTab,
				this._masteringTab
			}, this._skillsTab, true);
		}

		// Token: 0x0600F2CF RID: 62159 RVA: 0x005DD488 File Offset: 0x005DB688
		public void Show(Profile profile, InventoryController inventoryController, IHealthController healthController)
		{
			SkillsAndMasteringScreen.Class3056 @class = new SkillsAndMasteringScreen.Class3056();
			@class.profile = profile;
			@class.healthController = healthController;
			@class.inventoryController = inventoryController;
			@class.skillsAndMasteringScreen_0 = this;
			@class.inventoryController.StopProcesses();
			ItemUiContext.Instance.CloseAllWindows();
			base.ShowGameObject();
			this._playerExperiencePanel.Set(@class.profile.Info.Experience, @class.profile.Info.Experience);
			this._skillsTab.Init(new GClass3807<SkillsScreen>(this._skillsScreen, new Action<SkillsScreen>(@class.method_0), null));
			this._masteringTab.Init(new GClass3807<MasteringScreen>(this._masteringScreen, new Action<MasteringScreen>(@class.method_1), null));
			this.UI.AddDisposable(new Action(@class.method_2));
			this.gclass3808_0.Show(null, true);
		}

		// Token: 0x0400B99E RID: 47518
		[SerializeField]
		private PlayerExperiencePanel _playerExperiencePanel;

		// Token: 0x0400B99F RID: 47519
		[SerializeField]
		private SkillsScreen _skillsScreen;

		// Token: 0x0400B9A0 RID: 47520
		[SerializeField]
		private MasteringScreen _masteringScreen;

		// Token: 0x0400B9A1 RID: 47521
		[SerializeField]
		private Tab _skillsTab;

		// Token: 0x0400B9A2 RID: 47522
		[SerializeField]
		private Tab _masteringTab;

		// Token: 0x0400B9A3 RID: 47523
		private GClass3808 gclass3808_0;

		// Token: 0x020035C2 RID: 13762
		public class GClass3804 : GClass3800<SkillsAndMasteringScreen>
		{
			// Token: 0x06014F89 RID: 85897 RVA: 0x0025BC0A File Offset: 0x00259E0A
			public GClass3804(SkillsAndMasteringScreen skillsTab, Profile profile, InventoryController inventoryController, IHealthController healthController) : base(skillsTab)
			{
				this.Profile_0 = profile;
				this.InventoryController_0 = inventoryController;
				this.IhealthController_0 = healthController;
			}

			// Token: 0x06014F8A RID: 85898 RVA: 0x0025BC29 File Offset: 0x00259E29
			public override void Show()
			{
				this.Gparam_0.Show(this.Profile_0, this.InventoryController_0, this.IhealthController_0);
			}

			// Token: 0x04011AF7 RID: 72439
			[NonSerialized]
			public Profile Profile_0;

			// Token: 0x04011AF8 RID: 72440
			[NonSerialized]
			public InventoryController InventoryController_0;

			// Token: 0x04011AF9 RID: 72441
			[NonSerialized]
			public IHealthController IhealthController_0;
		}

		// Token: 0x020035C3 RID: 13763
		[CompilerGenerated]
		public class Class3056
		{
			// Token: 0x06014F8C RID: 85900 RVA: 0x0025BC50 File Offset: 0x00259E50
			public void method_0(SkillsScreen x)
			{
				x.Show(this.profile, this.healthController);
			}

			// Token: 0x06014F8D RID: 85901 RVA: 0x0025BC64 File Offset: 0x00259E64
			public void method_1(MasteringScreen x)
			{
				x.Show(this.profile, this.inventoryController);
			}

			// Token: 0x06014F8E RID: 85902 RVA: 0x0025BC78 File Offset: 0x00259E78
			public void method_2()
			{
				this.skillsAndMasteringScreen_0.gclass3808_0.TryHide();
			}

			// Token: 0x04011AFA RID: 72442
			public Profile profile;

			// Token: 0x04011AFB RID: 72443
			public IHealthController healthController;

			// Token: 0x04011AFC RID: 72444
			public InventoryController inventoryController;

			// Token: 0x04011AFD RID: 72445
			public SkillsAndMasteringScreen skillsAndMasteringScreen_0;
		}
	}
}
