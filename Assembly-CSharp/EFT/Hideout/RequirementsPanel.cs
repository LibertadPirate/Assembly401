using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT.UI;
using TMPro;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x0200144A RID: 5194
	public class RequirementsPanel : AbstractPanel<List<Requirement>>
	{
		// Token: 0x0600A68C RID: 42636 RVA: 0x004F4D0C File Offset: 0x004F2F0C
		public override Task ShowContents()
		{
			RequirementsPanel.Struct690 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.requirementsPanel_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<RequirementsPanel.Struct690>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600A68D RID: 42637 RVA: 0x001E6911 File Offset: 0x001E4B11
		public override void SetInfo()
		{
			GClass3820<Requirement, GInterface258> gclass = this.gclass3820_0;
			if (gclass == null)
			{
				return;
			}
			gclass.Dispose();
		}

		// Token: 0x0600A68E RID: 42638 RVA: 0x004F4D50 File Offset: 0x004F2F50
		public GInterface258 method_1(Requirement requirement)
		{
			switch (requirement.Type)
			{
			case ERequirementType.Area:
				return this._areaRequirementPanel;
			case ERequirementType.Item:
				return this._itemRequirementPanel;
			case ERequirementType.TraderUnlock:
			case ERequirementType.TraderLoyalty:
				return this._traderRequirementPanel;
			case ERequirementType.Skill:
				return this._skillRequirementPanel;
			default:
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x0600A68F RID: 42639 RVA: 0x004F4DA0 File Offset: 0x004F2FA0
		public Transform method_2(Requirement requirement)
		{
			switch (requirement.Type)
			{
			case ERequirementType.Area:
				this._areaContainer.gameObject.SetActive(true);
				return this._areaContainer;
			case ERequirementType.Item:
				this._itemContainer.gameObject.SetActive(true);
				return this._itemContainer;
			case ERequirementType.TraderUnlock:
			case ERequirementType.TraderLoyalty:
				this._traderContainer.gameObject.SetActive(true);
				return this._traderContainer;
			case ERequirementType.Skill:
				this._skillContainer.gameObject.SetActive(true);
				return this._skillContainer;
			default:
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x040086BB RID: 34491
		private const string string_0 = "LEVEL {0} UPGRADE REQUIREMENTS";

		// Token: 0x040086BC RID: 34492
		private const string string_1 = "NEXT LEVEL UPGRADE REQUIREMENTS";

		// Token: 0x040086BD RID: 34493
		private const string string_2 = "CONSTRUCT REQUIREMENTS";

		// Token: 0x040086BE RID: 34494
		[SerializeField]
		private TextMeshProUGUI _requirementsLabel;

		// Token: 0x040086BF RID: 34495
		[SerializeField]
		private AreaRequirementPanel _areaRequirementPanel;

		// Token: 0x040086C0 RID: 34496
		[SerializeField]
		private ItemRequirementPanel _itemRequirementPanel;

		// Token: 0x040086C1 RID: 34497
		[SerializeField]
		private TraderRequirementPanel _traderRequirementPanel;

		// Token: 0x040086C2 RID: 34498
		[SerializeField]
		private SkillRequirementPanel _skillRequirementPanel;

		// Token: 0x040086C3 RID: 34499
		[SerializeField]
		private RectTransform _areaContainer;

		// Token: 0x040086C4 RID: 34500
		[SerializeField]
		private RectTransform _itemContainer;

		// Token: 0x040086C5 RID: 34501
		[SerializeField]
		private RectTransform _traderContainer;

		// Token: 0x040086C6 RID: 34502
		[SerializeField]
		private RectTransform _skillContainer;

		// Token: 0x040086C7 RID: 34503
		private GClass3820<Requirement, GInterface258> gclass3820_0;

		// Token: 0x02002E0F RID: 11791
		[CompilerGenerated]
		[Serializable]
		public class Class2006
		{
			// Token: 0x06013571 RID: 79217 RVA: 0x0024A115 File Offset: 0x00248315
			public ERequirementType method_0(Requirement x)
			{
				return x.Type;
			}

			// Token: 0x04010024 RID: 65572
			public static readonly RequirementsPanel.Class2006 class2006_0 = new RequirementsPanel.Class2006();

			// Token: 0x04010025 RID: 65573
			public static Func<Requirement, ERequirementType> func_0;
		}

		// Token: 0x02002E10 RID: 11792
		[CompilerGenerated]
		public class Class2007
		{
			// Token: 0x06013573 RID: 79219 RVA: 0x006C1568 File Offset: 0x006BF768
			public bool method_0()
			{
				switch (this.requirementsPanel_0.AreaData.Status)
				{
				case EAreaStatus.Constructing:
				case EAreaStatus.ReadyToInstallConstruct:
				case EAreaStatus.Upgrading:
				case EAreaStatus.ReadyToInstallUpgrade:
				case EAreaStatus.AutoUpgrading:
					return true;
				default:
					return false;
				}
			}

			// Token: 0x06013574 RID: 79220 RVA: 0x0024A125 File Offset: 0x00248325
			public void method_1(Requirement requirement, GInterface258 view)
			{
				view.Show(this.itemUiContext, this.requirementsPanel_0.InventoryController, requirement, this.requirementsPanel_0.AreaData.Template.Type, this.method_0());
			}

			// Token: 0x04010026 RID: 65574
			public RequirementsPanel requirementsPanel_0;

			// Token: 0x04010027 RID: 65575
			public ItemUiContext itemUiContext;
		}
	}
}
