using System;
using System.Runtime.CompilerServices;
using EFT.HealthSystem;

namespace EFT.UI
{
	// Token: 0x02001ECB RID: 7883
	public class SkillList : SkillContainer<SkillPanel>
	{
		// Token: 0x0600F2BE RID: 62142 RVA: 0x005DCEF8 File Offset: 0x005DB0F8
		public void Show(SkillManager skills, DropDownBox sortMethod, DropDownBox filterMethod, IHealthController healthController)
		{
			SkillList.Class3054 @class = new SkillList.Class3054();
			@class.healthController = healthController;
			base.Show(skills, sortMethod, filterMethod, new Action<SkillClass, SkillPanel>(@class.method_0));
		}

		// Token: 0x020035C0 RID: 13760
		[CompilerGenerated]
		public class Class3054
		{
			// Token: 0x06014F81 RID: 85889 RVA: 0x0025BB92 File Offset: 0x00259D92
			public void method_0(SkillClass skill, SkillPanel skillView)
			{
				skillView.Show(skill, this.healthController);
			}

			// Token: 0x04011AF0 RID: 72432
			public IHealthController healthController;
		}
	}
}
