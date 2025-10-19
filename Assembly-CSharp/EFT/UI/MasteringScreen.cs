using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001EB1 RID: 7857
	[UsedImplicitly]
	public class MasteringScreen : UIElement
	{
		// Token: 0x170028FB RID: 10491
		// (get) Token: 0x0600F225 RID: 61989 RVA: 0x0021ABAE File Offset: 0x00218DAE
		public static List<string> ItemTemplates
		{
			get
			{
				return MasteringScreen.list_0.Select(new Func<string, string>(MasteringScreen.GetItemTemplateText)).Distinct<string>().ToList<string>();
			}
		}

		// Token: 0x0600F226 RID: 61990 RVA: 0x0021ABD0 File Offset: 0x00218DD0
		[UsedImplicitly]
		public void Awake()
		{
			this.gclass3808_0 = new GClass3808(new Tab[]
			{
				this._listTab,
				this._thumbsTab
			}, this._listTab, true);
		}

		// Token: 0x0600F227 RID: 61991 RVA: 0x005D99E4 File Offset: 0x005D7BE4
		public void Show(Profile profile, InventoryController inventoryController)
		{
			MasteringScreen.Class3032 @class = new MasteringScreen.Class3032();
			@class.masteringScreen_0 = this;
			@class.profile = profile;
			@class.inventoryController = inventoryController;
			base.ShowGameObject();
			this.keyValuePair_0 = @class.profile.Skills.Mastering.SelectMany(new Func<KeyValuePair<string, MasterSkillClass>, IEnumerable<KeyValuePair<string, MasterSkillClass>>>(MasteringScreen.Class3031.class3031_0.method_0)).ToArray<KeyValuePair<string, MasterSkillClass>>();
			MasteringScreen.list_0 = new List<string>(this.keyValuePair_0.Select(new Func<KeyValuePair<string, MasterSkillClass>, string>(MasteringScreen.Class3031.class3031_0.method_1)));
			this._sortMethod.method_1();
			this._filterMethod.method_1();
			this._sortMethod.Show(new string[]
			{
				"Default".Localized(null),
				"Most leveled".Localized(null),
				"Most recent".Localized(null)
			}, null);
			this._sortMethod.UpdateValue(0, true, null, null);
			string[] array = new string[]
			{
				"All types".Localized(null)
			}.Concat(MasteringScreen.ItemTemplates).ToArray<string>();
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array;
				int num = i;
				array2[num] = array2[num] + " (" + this.method_0(i).ToString() + ")";
			}
			this._filterMethod.Show(array, null);
			this._filterMethod.UpdateValue(0, true, null, null);
			this._listTab.Init(new GClass3807<MasteringList>(this._masteringList, new Action<MasteringList>(@class.method_1), null));
			this._thumbsTab.Init(new GClass3807<MasteringThumbs>(this._masteringThumbs, new Action<MasteringThumbs>(@class.method_2), null));
			@class.profile.Skills.NewWeaponMastered += @class.method_0;
			this.UI.AddDisposable(new Action(@class.method_3));
			this.UI.AddDisposable(new Action(@class.method_4));
			this.UI.AddDisposable<DropDownBox>(this._sortMethod);
			this.UI.AddDisposable<DropDownBox>(this._filterMethod);
			this.gclass3808_0.Show(null, true);
		}

		// Token: 0x0600F228 RID: 61992 RVA: 0x005D9C40 File Offset: 0x005D7E40
		public int method_0(int index)
		{
			MasteringScreen.Class3034 @class = new MasteringScreen.Class3034();
			@class.index = index;
			if (@class.index != 0)
			{
				return this.keyValuePair_0.Count(new Func<KeyValuePair<string, MasterSkillClass>, bool>(@class.method_0));
			}
			return this.keyValuePair_0.Length;
		}

		// Token: 0x0600F229 RID: 61993 RVA: 0x0021ABFC File Offset: 0x00218DFC
		public static string GetItemTemplateText(string id)
		{
			return ((WeaponTemplate)Singleton<ItemFactoryClass>.Instance.ItemTemplates[id]).MasteringLocalizationKey.Localized(null);
		}

		// Token: 0x0400B8C8 RID: 47304
		[SerializeField]
		private MasteringList _masteringList;

		// Token: 0x0400B8C9 RID: 47305
		[SerializeField]
		private MasteringThumbs _masteringThumbs;

		// Token: 0x0400B8CA RID: 47306
		[SerializeField]
		private DropDownBox _sortMethod;

		// Token: 0x0400B8CB RID: 47307
		[SerializeField]
		private DropDownBox _filterMethod;

		// Token: 0x0400B8CC RID: 47308
		[SerializeField]
		private TMP_InputField _searchWeaponInputField;

		// Token: 0x0400B8CD RID: 47309
		[SerializeField]
		private Tab _listTab;

		// Token: 0x0400B8CE RID: 47310
		[SerializeField]
		private Tab _thumbsTab;

		// Token: 0x0400B8CF RID: 47311
		private static List<string> list_0 = new List<string>();

		// Token: 0x0400B8D0 RID: 47312
		private GClass3808 gclass3808_0;

		// Token: 0x0400B8D1 RID: 47313
		private KeyValuePair<string, MasterSkillClass>[] keyValuePair_0;

		// Token: 0x020035A2 RID: 13730
		[CompilerGenerated]
		[Serializable]
		public class Class3031
		{
			// Token: 0x06014F3A RID: 85818 RVA: 0x00703B48 File Offset: 0x00701D48
			public IEnumerable<KeyValuePair<string, MasterSkillClass>> method_0(KeyValuePair<string, MasterSkillClass> mastering)
			{
				MasteringScreen.Class3033 @class = new MasteringScreen.Class3033();
				@class.mastering = mastering;
				return @class.mastering.Value.MasteringGroup.Templates.Select(new Func<string, KeyValuePair<string, MasterSkillClass>>(@class.method_0));
			}

			// Token: 0x06014F3B RID: 85819 RVA: 0x0025B766 File Offset: 0x00259966
			public string method_1(KeyValuePair<string, MasterSkillClass> masteringData)
			{
				return masteringData.Key;
			}

			// Token: 0x04011AA0 RID: 72352
			public static readonly MasteringScreen.Class3031 class3031_0 = new MasteringScreen.Class3031();

			// Token: 0x04011AA1 RID: 72353
			public static Func<KeyValuePair<string, MasterSkillClass>, IEnumerable<KeyValuePair<string, MasterSkillClass>>> func_0;

			// Token: 0x04011AA2 RID: 72354
			public static Func<KeyValuePair<string, MasterSkillClass>, string> func_1;
		}

		// Token: 0x020035A3 RID: 13731
		[CompilerGenerated]
		public class Class3032
		{
			// Token: 0x06014F3D RID: 85821 RVA: 0x0025B777 File Offset: 0x00259977
			public void method_0(MasterSkillClass newMastering)
			{
				this.masteringScreen_0.Close();
				this.masteringScreen_0.Show(this.profile, this.inventoryController);
			}

			// Token: 0x06014F3E RID: 85822 RVA: 0x0025B79B File Offset: 0x0025999B
			public void method_1(MasteringList x)
			{
				x.Show(this.masteringScreen_0.keyValuePair_0, this.masteringScreen_0._sortMethod, this.masteringScreen_0._filterMethod, this.masteringScreen_0._searchWeaponInputField, this.inventoryController);
			}

			// Token: 0x06014F3F RID: 85823 RVA: 0x0025B7D5 File Offset: 0x002599D5
			public void method_2(MasteringThumbs x)
			{
				x.Show(this.masteringScreen_0.keyValuePair_0, this.masteringScreen_0._sortMethod, this.masteringScreen_0._filterMethod, this.masteringScreen_0._searchWeaponInputField, this.inventoryController);
			}

			// Token: 0x06014F40 RID: 85824 RVA: 0x0025B80F File Offset: 0x00259A0F
			public void method_3()
			{
				this.masteringScreen_0.gclass3808_0.TryHide().HandleExceptions();
			}

			// Token: 0x06014F41 RID: 85825 RVA: 0x0025B826 File Offset: 0x00259A26
			public void method_4()
			{
				this.profile.Skills.NewWeaponMastered -= this.method_0;
			}

			// Token: 0x04011AA3 RID: 72355
			public MasteringScreen masteringScreen_0;

			// Token: 0x04011AA4 RID: 72356
			public Profile profile;

			// Token: 0x04011AA5 RID: 72357
			public InventoryController inventoryController;
		}

		// Token: 0x020035A4 RID: 13732
		[CompilerGenerated]
		public class Class3033
		{
			// Token: 0x06014F43 RID: 85827 RVA: 0x0025B84C File Offset: 0x00259A4C
			public KeyValuePair<string, MasterSkillClass> method_0(string templateId)
			{
				return new KeyValuePair<string, MasterSkillClass>(templateId, this.mastering.Value);
			}

			// Token: 0x04011AA6 RID: 72358
			public KeyValuePair<string, MasterSkillClass> mastering;
		}

		// Token: 0x020035A5 RID: 13733
		[CompilerGenerated]
		public class Class3034
		{
			// Token: 0x06014F45 RID: 85829 RVA: 0x0025B867 File Offset: 0x00259A67
			public bool method_0(KeyValuePair<string, MasterSkillClass> skill)
			{
				return MasteringScreen.GetItemTemplateText(skill.Key) == MasteringScreen.ItemTemplates[this.index - 1];
			}

			// Token: 0x04011AA7 RID: 72359
			public int index;
		}
	}
}
