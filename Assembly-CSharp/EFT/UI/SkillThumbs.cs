using System;
using System.Runtime.CompilerServices;
using EFT.HealthSystem;
using UnityEngine.EventSystems;

namespace EFT.UI
{
	// Token: 0x02001ED0 RID: 7888
	public class SkillThumbs : SkillContainer<SkillIcon>
	{
		// Token: 0x0600F2D5 RID: 62165 RVA: 0x005DD6E8 File Offset: 0x005DB8E8
		public void Show(SkillManager skills, DropDownBox sortMethod, DropDownBox filterMethod, IHealthController healthController)
		{
			SkillThumbs.Class3058 @class = new SkillThumbs.Class3058();
			@class.healthController = healthController;
			@class.skillThumbs_0 = this;
			this.skillTooltip_0 = ItemUiContext.Instance.SkillTooltip;
			base.Show(skills, sortMethod, filterMethod, new Action<SkillClass, SkillIcon>(@class.method_0));
		}

		// Token: 0x0600F2D6 RID: 62166 RVA: 0x0021B3E1 File Offset: 0x002195E1
		public override void Close()
		{
			if (this.skillTooltip_0 != null && this.skillTooltip_0.gameObject.activeSelf)
			{
				this.skillTooltip_0.Close();
			}
			base.Close();
		}

		// Token: 0x0400B9AB RID: 47531
		private SkillTooltip skillTooltip_0;

		// Token: 0x020035C5 RID: 13765
		[CompilerGenerated]
		public class Class3058
		{
			// Token: 0x06014F93 RID: 85907 RVA: 0x00704100 File Offset: 0x00702300
			public void method_0(SkillClass skill, SkillIcon skillIcon)
			{
				SkillThumbs.Class3059 @class = new SkillThumbs.Class3059();
				@class.class3058_0 = this;
				@class.skill = skill;
				skillIcon.Show(@class.skill, this.healthController, new Action<bool, PointerEventData>(@class.method_0));
			}

			// Token: 0x04011B01 RID: 72449
			public IHealthController healthController;

			// Token: 0x04011B02 RID: 72450
			public SkillThumbs skillThumbs_0;
		}

		// Token: 0x020035C6 RID: 13766
		[CompilerGenerated]
		public class Class3059
		{
			// Token: 0x06014F95 RID: 85909 RVA: 0x0025BD01 File Offset: 0x00259F01
			public void method_0(bool hover, PointerEventData eventData)
			{
				if (hover)
				{
					this.class3058_0.skillThumbs_0.skillTooltip_0.Show(this.skill);
					return;
				}
				this.class3058_0.skillThumbs_0.skillTooltip_0.Close();
			}

			// Token: 0x04011B03 RID: 72451
			public SkillClass skill;

			// Token: 0x04011B04 RID: 72452
			public SkillThumbs.Class3058 class3058_0;
		}
	}
}
