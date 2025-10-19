using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT.InventoryLogic;
using TMPro;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x0200141C RID: 5148
	public class GroupBonusPanel : AbstractPanel<List<SkillBonusAbstractClass>>
	{
		// Token: 0x0600A567 RID: 42343 RVA: 0x004F14B4 File Offset: 0x004EF6B4
		public Task Show(RelatedBonuses relatedBonuses, Stage stage, ELevelType levelType, AreaData areaData, InventoryController inventoryController, ISession session, IReadOnlyDictionary<ELevelType, string> localizationTexts)
		{
			GroupBonusPanel.Struct669 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.groupBonusPanel_0 = this;
			@struct.relatedBonuses = relatedBonuses;
			@struct.stage = stage;
			@struct.levelType = levelType;
			@struct.areaData = areaData;
			@struct.inventoryController = inventoryController;
			@struct.session = session;
			@struct.localizationTexts = localizationTexts;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<GroupBonusPanel.Struct669>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600A568 RID: 42344 RVA: 0x004F1534 File Offset: 0x004EF734
		public override Task ShowContents()
		{
			GroupBonusPanel.Struct670 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.groupBonusPanel_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<GroupBonusPanel.Struct670>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600A569 RID: 42345 RVA: 0x004F1578 File Offset: 0x004EF778
		public Task method_1(string icon, BonusPanel view)
		{
			GroupBonusPanel.Struct668 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.groupBonusPanel_0 = this;
			@struct.icon = icon;
			@struct.view = view;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<GroupBonusPanel.Struct668>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600A56A RID: 42346 RVA: 0x001E5D15 File Offset: 0x001E3F15
		public override void SetInfo()
		{
		}

		// Token: 0x0600A56B RID: 42347 RVA: 0x004F15CC File Offset: 0x004EF7CC
		public void method_2()
		{
			if (this.gclass3820_0 != null && this.gclass3820_0.Count != 0)
			{
				ELightStatus lightStatus = base.AreaData.LightStatus;
				bool hasActiveProduction = base.AreaData.HasActiveProduction;
				foreach (KeyValuePair<SkillBonusAbstractClass, BonusPanel> keyValuePair in this.gclass3820_0)
				{
					SkillBonusAbstractClass skillBonusAbstractClass;
					BonusPanel bonusPanel;
					keyValuePair.Deconstruct(out skillBonusAbstractClass, out bonusPanel);
					bonusPanel.UpdateView(lightStatus, hasActiveProduction, base.LevelType);
				}
				return;
			}
		}

		// Token: 0x0600A56D RID: 42349 RVA: 0x001E5D1F File Offset: 0x001E3F1F
		[CompilerGenerated]
		public void method_3(ELightStatus status)
		{
			this.method_2();
		}

		// Token: 0x0600A56E RID: 42350 RVA: 0x001E5D27 File Offset: 0x001E3F27
		[CompilerGenerated]
		public void method_4(bool state)
		{
			this.method_2();
		}

		// Token: 0x0600A56F RID: 42351 RVA: 0x001E5D2F File Offset: 0x001E3F2F
		[CompilerGenerated]
		[DebuggerHidden]
		public Task method_5(RelatedData relatedData, Stage stage, ELevelType levelType, AreaData areaData, InventoryController inventoryController, ISession session)
		{
			return base.Show(relatedData, stage, levelType, areaData, inventoryController, session);
		}

		// Token: 0x0600A570 RID: 42352 RVA: 0x001E5D40 File Offset: 0x001E3F40
		[CompilerGenerated]
		public BonusPanel method_6(SkillBonusAbstractClass arg)
		{
			return this._bonusPanel;
		}

		// Token: 0x0600A571 RID: 42353 RVA: 0x001E5D48 File Offset: 0x001E3F48
		[CompilerGenerated]
		public Transform method_7(SkillBonusAbstractClass arg)
		{
			return this._container;
		}

		// Token: 0x0600A572 RID: 42354 RVA: 0x004F165C File Offset: 0x004EF85C
		[CompilerGenerated]
		public void method_8(SkillBonusAbstractClass item, BonusPanel view)
		{
			view.Show(item, this._settings[item.TargetType]);
			view.UpdateView(base.AreaData.LightStatus, base.AreaData.HasActiveProduction, base.LevelType);
			if (!string.IsNullOrEmpty(item.Icon))
			{
				this.method_1(item.Icon, view).HandleExceptions();
			}
		}

		// Token: 0x040085F4 RID: 34292
		[SerializeField]
		private BonusesPanelSettings _settings;

		// Token: 0x040085F5 RID: 34293
		[SerializeField]
		private BonusPanel _bonusPanel;

		// Token: 0x040085F6 RID: 34294
		[SerializeField]
		private TextMeshProUGUI _bonusesLabel;

		// Token: 0x040085F7 RID: 34295
		[SerializeField]
		private RectTransform _container;

		// Token: 0x040085F8 RID: 34296
		private GClass3820<SkillBonusAbstractClass, BonusPanel> gclass3820_0;

		// Token: 0x040085F9 RID: 34297
		private IReadOnlyDictionary<ELevelType, string> ireadOnlyDictionary_0;
	}
}
