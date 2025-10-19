using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001EC8 RID: 7880
	public class SkillContainer<TSkillView> : UIElement where TSkillView : GInterface489
	{
		// Token: 0x0600F2B2 RID: 62130 RVA: 0x005DCBEC File Offset: 0x005DADEC
		public void Show(SkillManager skillManager, DropDownBox sortMethod, DropDownBox filterMethod, Action<SkillClass, TSkillView> showAction)
		{
			SkillContainer<TSkillView>.Class3051 @class = new SkillContainer<TSkillView>.Class3051();
			@class.skillManager = skillManager;
			@class.filterMethod = filterMethod;
			base.ShowGameObject();
			@class.skillPanels = this.UI.AddViewListAsync<SkillClass, TSkillView>(@class.skillManager.DisplayList, this._skillViewTemplate, this._skillsContainer, showAction);
			this.UI.BindEvent<int>(sortMethod.OnValueChanged, new Action<int>(@class.method_0), sortMethod.CurrentIndex);
			this.UI.BindEvent<int>(@class.filterMethod.OnValueChanged, new Action<int>(@class.method_1), @class.filterMethod.CurrentIndex);
		}

		// Token: 0x0400B973 RID: 47475
		[SerializeField]
		private Transform _skillsContainer;

		// Token: 0x0400B974 RID: 47476
		[SerializeField]
		private TSkillView _skillViewTemplate;

		// Token: 0x020035BC RID: 13756
		[CompilerGenerated]
		[Serializable]
		public class Class3050
		{
			// Token: 0x06014F74 RID: 85876 RVA: 0x0025BB19 File Offset: 0x00259D19
			public int method_0(SkillClass skill)
			{
				return skill.Level;
			}

			// Token: 0x06014F75 RID: 85877 RVA: 0x0025BB21 File Offset: 0x00259D21
			public DateTime method_1(SkillClass skill)
			{
				return skill.LastCall;
			}

			// Token: 0x04011AE4 RID: 72420
			public static readonly SkillContainer<TSkillView>.Class3050 class3050_0 = new SkillContainer<TSkillView>.Class3050();

			// Token: 0x04011AE5 RID: 72421
			public static Func<SkillClass, int> func_0;

			// Token: 0x04011AE6 RID: 72422
			public static Func<SkillClass, DateTime> func_1;
		}

		// Token: 0x020035BD RID: 13757
		[CompilerGenerated]
		public class Class3051
		{
			// Token: 0x06014F77 RID: 85879 RVA: 0x00703F60 File Offset: 0x00702160
			public void method_0(int index)
			{
				switch (index)
				{
				case 0:
					this.skillPanels.UpdateOrder(this.skillManager.DisplayList);
					return;
				case 1:
					this.skillPanels.OrderByDescending<int>(new Func<SkillClass, int>(SkillContainer<T>.Class3050.class3050_0.method_0));
					return;
				case 2:
					this.skillPanels.OrderByDescending<DateTime>(new Func<SkillClass, DateTime>(SkillContainer<T>.Class3050.class3050_0.method_1));
					return;
				default:
					return;
				}
			}

			// Token: 0x06014F78 RID: 85880 RVA: 0x00703FEC File Offset: 0x007021EC
			public void method_1(int index)
			{
				if (index == 0)
				{
					this.skillPanels.FilterBy(null);
					return;
				}
				GClass3819<SkillClass, T> gclass = this.skillPanels;
				Func<SkillClass, bool> condition;
				if ((condition = this.func_0) == null)
				{
					condition = (this.func_0 = new Func<SkillClass, bool>(this.method_2));
				}
				gclass.FilterBy(condition);
			}

			// Token: 0x06014F79 RID: 85881 RVA: 0x0025BB31 File Offset: 0x00259D31
			public bool method_2(SkillClass skill)
			{
				return skill.Class == (ESkillClass)(this.filterMethod.CurrentIndex - 1);
			}

			// Token: 0x04011AE7 RID: 72423
			public GClass3820<SkillClass, T> skillPanels;

			// Token: 0x04011AE8 RID: 72424
			public SkillManager skillManager;

			// Token: 0x04011AE9 RID: 72425
			public DropDownBox filterMethod;

			// Token: 0x04011AEA RID: 72426
			public Func<SkillClass, bool> func_0;
		}
	}
}
