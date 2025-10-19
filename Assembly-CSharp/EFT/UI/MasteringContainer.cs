using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI
{
	// Token: 0x02001EAD RID: 7853
	public class MasteringContainer<TSkillView> : UIElement where TSkillView : GInterface489
	{
		// Token: 0x0600F218 RID: 61976 RVA: 0x005D9814 File Offset: 0x005D7A14
		public void Show(KeyValuePair<string, MasterSkillClass>[] skills, DropDownBox sortMethod, DropDownBox filterMethod, TMP_InputField inputField, InventoryController inventoryController, Action<KeyValuePair<string, MasterSkillClass>, TSkillView> showAction)
		{
			MasteringContainer<TSkillView>.Class3027 @class = new MasteringContainer<TSkillView>.Class3027();
			@class.skills = skills;
			@class.filterMethod = filterMethod;
			@class.inputField = inputField;
			base.ShowGameObject();
			@class.skillPanels = this.UI.AddViewList<KeyValuePair<string, MasterSkillClass>, TSkillView>(@class.skills, this._skillViewTemplate, this._skillsContainer, showAction);
			this.UI.BindEvent<int>(sortMethod.OnValueChanged, new Action<int>(@class.method_0), sortMethod.CurrentIndex);
			this.UI.BindEvent<int>(@class.filterMethod.OnValueChanged, new Action<int>(@class.method_1), @class.filterMethod.CurrentIndex);
			@class.inputField.onValueChanged.AddListener(new UnityAction<string>(@class.method_4));
		}

		// Token: 0x0600F219 RID: 61977 RVA: 0x0021AA9D File Offset: 0x00218C9D
		public static bool smethod_0(KeyValuePair<string, MasterSkillClass> skill, DropDownBox filterMethod, string weaponName)
		{
			return MasteringContainer<TSkillView>.smethod_1(skill, filterMethod) && MasteringContainer<TSkillView>.smethod_2(skill, weaponName);
		}

		// Token: 0x0600F21A RID: 61978 RVA: 0x0021AAB1 File Offset: 0x00218CB1
		public static bool smethod_1(KeyValuePair<string, MasterSkillClass> skill, DropDownBox filterMethod)
		{
			return filterMethod.CurrentIndex == 0 || MasteringScreen.GetItemTemplateText(skill.Key) == MasteringScreen.ItemTemplates.ElementAt(filterMethod.CurrentIndex - 1);
		}

		// Token: 0x0600F21B RID: 61979 RVA: 0x0021AAE0 File Offset: 0x00218CE0
		public static bool smethod_2(KeyValuePair<string, MasterSkillClass> skill, string weaponName)
		{
			return (skill.Key + " Name").Localized(null).IndexOf(weaponName, 0, StringComparison.CurrentCultureIgnoreCase) != -1;
		}

		// Token: 0x0400B8BC RID: 47292
		[SerializeField]
		private Transform _skillsContainer;

		// Token: 0x0400B8BD RID: 47293
		[SerializeField]
		private TSkillView _skillViewTemplate;

		// Token: 0x0200359D RID: 13725
		[CompilerGenerated]
		[Serializable]
		public class Class3026
		{
			// Token: 0x06014F29 RID: 85801 RVA: 0x0025B6C1 File Offset: 0x002598C1
			public KeyValuePair<string, MasterSkillClass> method_0(KeyValuePair<string, MasterSkillClass> skill)
			{
				return skill;
			}

			// Token: 0x06014F2A RID: 85802 RVA: 0x0025B6C4 File Offset: 0x002598C4
			public DateTime method_1(KeyValuePair<string, MasterSkillClass> skill)
			{
				return skill.Value.LastCall;
			}

			// Token: 0x04011A91 RID: 72337
			public static readonly MasteringContainer<TSkillView>.Class3026 class3026_0 = new MasteringContainer<TSkillView>.Class3026();

			// Token: 0x04011A92 RID: 72338
			public static Func<KeyValuePair<string, MasterSkillClass>, KeyValuePair<string, MasterSkillClass>> func_0;

			// Token: 0x04011A93 RID: 72339
			public static Func<KeyValuePair<string, MasterSkillClass>, DateTime> func_1;
		}

		// Token: 0x0200359E RID: 13726
		[CompilerGenerated]
		public class Class3027
		{
			// Token: 0x06014F2C RID: 85804 RVA: 0x00703978 File Offset: 0x00701B78
			public void method_0(int index)
			{
				switch (index)
				{
				case 0:
					this.skillPanels.UpdateOrder(this.skills);
					return;
				case 1:
				{
					GClass2262 comparer = new GClass2262();
					this.skillPanels.OrderBy<KeyValuePair<string, MasterSkillClass>>(new Func<KeyValuePair<string, MasterSkillClass>, KeyValuePair<string, MasterSkillClass>>(MasteringContainer<T>.Class3026.class3026_0.method_0), comparer);
					return;
				}
				case 2:
					this.skillPanels.OrderByDescending<DateTime>(new Func<KeyValuePair<string, MasterSkillClass>, DateTime>(MasteringContainer<T>.Class3026.class3026_0.method_1));
					return;
				default:
					return;
				}
			}

			// Token: 0x06014F2D RID: 85805 RVA: 0x00703A08 File Offset: 0x00701C08
			public void method_1(int index)
			{
				if (index == 0)
				{
					GClass3819<KeyValuePair<string, MasterSkillClass>, T> gclass = this.skillPanels;
					Func<KeyValuePair<string, MasterSkillClass>, bool> condition;
					if ((condition = this.func_0) == null)
					{
						condition = (this.func_0 = new Func<KeyValuePair<string, MasterSkillClass>, bool>(this.method_2));
					}
					gclass.FilterBy(condition);
					return;
				}
				GClass3819<KeyValuePair<string, MasterSkillClass>, T> gclass2 = this.skillPanels;
				Func<KeyValuePair<string, MasterSkillClass>, bool> condition2;
				if ((condition2 = this.func_1) == null)
				{
					condition2 = (this.func_1 = new Func<KeyValuePair<string, MasterSkillClass>, bool>(this.method_3));
				}
				gclass2.FilterBy(condition2);
			}

			// Token: 0x06014F2E RID: 85806 RVA: 0x0025B6DA File Offset: 0x002598DA
			public bool method_2(KeyValuePair<string, MasterSkillClass> skill)
			{
				return MasteringContainer<T>.smethod_0(skill, this.filterMethod, this.inputField.text);
			}

			// Token: 0x06014F2F RID: 85807 RVA: 0x0025B6F3 File Offset: 0x002598F3
			public bool method_3(KeyValuePair<string, MasterSkillClass> skill)
			{
				return MasteringContainer<T>.smethod_0(skill, this.filterMethod, this.inputField.text);
			}

			// Token: 0x06014F30 RID: 85808 RVA: 0x00703A70 File Offset: 0x00701C70
			public void method_4(string arg)
			{
				MasteringContainer<T>.Class3028 @class = new MasteringContainer<T>.Class3028();
				@class.class3027_0 = this;
				@class.arg = arg;
				this.skillPanels.FilterBy(new Func<KeyValuePair<string, MasterSkillClass>, bool>(@class.method_0));
			}

			// Token: 0x04011A94 RID: 72340
			public GClass3822<KeyValuePair<string, MasterSkillClass>, T> skillPanels;

			// Token: 0x04011A95 RID: 72341
			public KeyValuePair<string, MasterSkillClass>[] skills;

			// Token: 0x04011A96 RID: 72342
			public DropDownBox filterMethod;

			// Token: 0x04011A97 RID: 72343
			public TMP_InputField inputField;

			// Token: 0x04011A98 RID: 72344
			public Func<KeyValuePair<string, MasterSkillClass>, bool> func_0;

			// Token: 0x04011A99 RID: 72345
			public Func<KeyValuePair<string, MasterSkillClass>, bool> func_1;
		}

		// Token: 0x0200359F RID: 13727
		[CompilerGenerated]
		public class Class3028
		{
			// Token: 0x06014F32 RID: 85810 RVA: 0x0025B714 File Offset: 0x00259914
			public bool method_0(KeyValuePair<string, MasterSkillClass> skill)
			{
				return MasteringContainer<T>.smethod_0(skill, this.class3027_0.filterMethod, this.arg);
			}

			// Token: 0x04011A9A RID: 72346
			public string arg;

			// Token: 0x04011A9B RID: 72347
			public MasteringContainer<T>.Class3027 class3027_0;
		}
	}
}
