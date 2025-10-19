using System;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.HealthSystem;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001ECF RID: 7887
	[UsedImplicitly]
	public class SkillsScreen : UIElement
	{
		// Token: 0x0600F2D1 RID: 62161 RVA: 0x0021B399 File Offset: 0x00219599
		[UsedImplicitly]
		public void Awake()
		{
			this.gclass3808_0 = new GClass3808(new Tab[]
			{
				this._listTab,
				this._thumbsTab
			}, this._listTab, true);
		}

		// Token: 0x0600F2D2 RID: 62162 RVA: 0x005DD568 File Offset: 0x005DB768
		public void Show(Profile profile, IHealthController healthController)
		{
			SkillsScreen.Class3057 @class = new SkillsScreen.Class3057();
			@class.profile = profile;
			@class.skillsScreen_0 = this;
			@class.healthController = healthController;
			this.UI.Dispose();
			base.ShowGameObject();
			this._sortMethod.method_1();
			this._filterMethod.method_1();
			this.UI.AddDisposable<DropDownBox>(this._sortMethod);
			this.UI.AddDisposable<DropDownBox>(this._filterMethod);
			this._sortMethod.Show(new string[]
			{
				"Default".Localized(null),
				"Most leveled".Localized(null),
				"Most recent".Localized(null)
			}, null);
			this._sortMethod.UpdateValue(0, true, null, null);
			this._filterMethod.Show(new string[]
			{
				"All types".Localized(null)
			}.Concat(Enum.GetNames(typeof(ESkillClass)).Localized(EStringCase.None)).ToArray<string>(), null);
			this._filterMethod.UpdateValue(0, true, null, null);
			this._listTab.Init(new GClass3807<SkillList>(this._skillList, new Action<SkillList>(@class.method_0), null));
			this._thumbsTab.Init(new GClass3807<SkillThumbs>(this._skillThumbs, new Action<SkillThumbs>(@class.method_1), null));
			this.gclass3808_0.Show(null, true);
		}

		// Token: 0x0600F2D3 RID: 62163 RVA: 0x0021B3C5 File Offset: 0x002195C5
		public override void Close()
		{
			base.Close();
			this.gclass3808_0.TryHide();
		}

		// Token: 0x0400B9A4 RID: 47524
		[SerializeField]
		private SkillList _skillList;

		// Token: 0x0400B9A5 RID: 47525
		[SerializeField]
		private SkillThumbs _skillThumbs;

		// Token: 0x0400B9A6 RID: 47526
		[SerializeField]
		private DropDownBox _sortMethod;

		// Token: 0x0400B9A7 RID: 47527
		[SerializeField]
		private DropDownBox _filterMethod;

		// Token: 0x0400B9A8 RID: 47528
		[SerializeField]
		private Tab _listTab;

		// Token: 0x0400B9A9 RID: 47529
		[SerializeField]
		private Tab _thumbsTab;

		// Token: 0x0400B9AA RID: 47530
		private GClass3808 gclass3808_0;

		// Token: 0x020035C4 RID: 13764
		[CompilerGenerated]
		public class Class3057
		{
			// Token: 0x06014F90 RID: 85904 RVA: 0x0025BC93 File Offset: 0x00259E93
			public void method_0(SkillList x)
			{
				x.Show(this.profile.Skills, this.skillsScreen_0._sortMethod, this.skillsScreen_0._filterMethod, this.healthController);
			}

			// Token: 0x06014F91 RID: 85905 RVA: 0x0025BCC2 File Offset: 0x00259EC2
			public void method_1(SkillThumbs x)
			{
				x.Show(this.profile.Skills, this.skillsScreen_0._sortMethod, this.skillsScreen_0._filterMethod, this.healthController);
			}

			// Token: 0x04011AFE RID: 72446
			public Profile profile;

			// Token: 0x04011AFF RID: 72447
			public SkillsScreen skillsScreen_0;

			// Token: 0x04011B00 RID: 72448
			public IHealthController healthController;
		}
	}
}
