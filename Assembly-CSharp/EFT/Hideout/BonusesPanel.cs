using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.UI;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x0200141A RID: 5146
	public class BonusesPanel : AbstractPanel<List<SkillBonusAbstractClass>>
	{
		// Token: 0x0600A558 RID: 42328 RVA: 0x004F10A0 File Offset: 0x004EF2A0
		public override Task Show(RelatedData relatedData, Stage stage, ELevelType levelType, AreaData areaData, InventoryController inventoryController, ISession session)
		{
			BonusesPanel.Struct666 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.bonusesPanel_0 = this;
			@struct.relatedData = relatedData;
			@struct.stage = stage;
			@struct.levelType = levelType;
			@struct.areaData = areaData;
			@struct.inventoryController = inventoryController;
			@struct.session = session;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<BonusesPanel.Struct666>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600A559 RID: 42329 RVA: 0x004F1118 File Offset: 0x004EF318
		public void method_1(bool hasPositiveBonus, bool hasNegativeBonus)
		{
			if (!this._infoButtonPositiveBonuses || !this._infoButtonNegativeBonuses)
			{
				return;
			}
			this._infoButtonPositiveBonuses.gameObject.SetActive(false);
			this._infoButtonNegativeBonuses.gameObject.SetActive(false);
			GInterface254 ginterface = base.AreaData.Template.AreaBehaviour as GInterface254;
			if (ginterface == null)
			{
				return;
			}
			string text;
			if (!ginterface.TryGetTooltipText(out text))
			{
				return;
			}
			if (hasNegativeBonus && !hasPositiveBonus)
			{
				this._infoButtonNegativeBonuses.SetMessageText(text, false);
				this._infoButtonNegativeBonuses.gameObject.SetActive(true);
				return;
			}
			this._infoButtonPositiveBonuses.SetMessageText(text, false);
			this._infoButtonPositiveBonuses.gameObject.SetActive(true);
		}

		// Token: 0x0600A55A RID: 42330 RVA: 0x004F11D0 File Offset: 0x004EF3D0
		public override Task ShowContents()
		{
			BonusesPanel.Struct667 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.bonusesPanel_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<BonusesPanel.Struct667>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600A55B RID: 42331 RVA: 0x001E5C97 File Offset: 0x001E3E97
		public override void SetInfo()
		{
		}

		// Token: 0x0600A55C RID: 42332 RVA: 0x001E5C99 File Offset: 0x001E3E99
		public void method_2(bool added, EBonusType type)
		{
			this._positiveBonusesPanel.Close();
			this._negativeBonusesPanel.Close();
			this.ShowContents().HandleExceptions();
		}

		// Token: 0x0600A55F RID: 42335 RVA: 0x001E5CC4 File Offset: 0x001E3EC4
		[CompilerGenerated]
		public void method_3()
		{
			Singleton<BonusController>.Instance.OnBonusChanged -= this.method_2;
		}

		// Token: 0x0600A560 RID: 42336 RVA: 0x001E5CDC File Offset: 0x001E3EDC
		[CompilerGenerated]
		public void method_4()
		{
			this.ShowContents().HandleExceptions();
		}

		// Token: 0x0600A561 RID: 42337 RVA: 0x001E5CE9 File Offset: 0x001E3EE9
		[CompilerGenerated]
		[DebuggerHidden]
		public Task method_5(RelatedData relatedData, Stage stage, ELevelType levelType, AreaData areaData, InventoryController inventoryController, ISession session)
		{
			return base.Show(relatedData, stage, levelType, areaData, inventoryController, session);
		}

		// Token: 0x040085E2 RID: 34274
		private const string string_0 = "CURRENT BONUSES:";

		// Token: 0x040085E3 RID: 34275
		private const string string_1 = "FUTURE BONUSES:";

		// Token: 0x040085E4 RID: 34276
		private const string string_2 = "CURRENT NEGATIV BONUSES:";

		// Token: 0x040085E5 RID: 34277
		private const string string_3 = "FUTURE NEGATIV BONUSES:";

		// Token: 0x040085E6 RID: 34278
		private static readonly IReadOnlyDictionary<ELevelType, string> ireadOnlyDictionary_0 = new Dictionary<ELevelType, string>
		{
			{
				ELevelType.Current,
				"CURRENT BONUSES:"
			},
			{
				ELevelType.Next,
				"FUTURE BONUSES:"
			}
		};

		// Token: 0x040085E7 RID: 34279
		private static readonly IReadOnlyDictionary<ELevelType, string> ireadOnlyDictionary_1 = new Dictionary<ELevelType, string>
		{
			{
				ELevelType.Current,
				"CURRENT NEGATIV BONUSES:"
			},
			{
				ELevelType.Next,
				"FUTURE NEGATIV BONUSES:"
			}
		};

		// Token: 0x040085E8 RID: 34280
		[SerializeField]
		private GroupBonusPanel _positiveBonusesPanel;

		// Token: 0x040085E9 RID: 34281
		[SerializeField]
		private GroupBonusPanel _negativeBonusesPanel;

		// Token: 0x040085EA RID: 34282
		[SerializeField]
		private HoverTooltipArea _infoButtonPositiveBonuses;

		// Token: 0x040085EB RID: 34283
		[SerializeField]
		private HoverTooltipArea _infoButtonNegativeBonuses;

		// Token: 0x02002DD8 RID: 11736
		[CompilerGenerated]
		[Serializable]
		public class Class1976
		{
			// Token: 0x060134DF RID: 79071 RVA: 0x00249A68 File Offset: 0x00247C68
			public bool method_0(SkillBonusAbstractClass b)
			{
				return b.IsVisible;
			}

			// Token: 0x060134E0 RID: 79072 RVA: 0x00249A70 File Offset: 0x00247C70
			public bool method_1(GClass2427 v)
			{
				return v.Completed;
			}

			// Token: 0x060134E1 RID: 79073 RVA: 0x00249A78 File Offset: 0x00247C78
			public SkillBonusAbstractClass[] method_2(GClass2427 v)
			{
				return v.Bonuses;
			}

			// Token: 0x060134E2 RID: 79074 RVA: 0x00249A80 File Offset: 0x00247C80
			public bool method_3(SkillBonusAbstractClass b)
			{
				return b.IsVisible;
			}

			// Token: 0x060134E3 RID: 79075 RVA: 0x00249A88 File Offset: 0x00247C88
			public bool method_4(SkillBonusAbstractClass v)
			{
				return v.IsVisible;
			}

			// Token: 0x060134E4 RID: 79076 RVA: 0x00249A90 File Offset: 0x00247C90
			public bool method_5(SkillBonusAbstractClass x)
			{
				return x.IsPositive;
			}

			// Token: 0x060134E5 RID: 79077 RVA: 0x00249A98 File Offset: 0x00247C98
			public bool method_6(SkillBonusAbstractClass x)
			{
				return !x.IsPositive;
			}

			// Token: 0x0400FF47 RID: 65351
			public static readonly BonusesPanel.Class1976 class1976_0 = new BonusesPanel.Class1976();

			// Token: 0x0400FF48 RID: 65352
			public static Func<SkillBonusAbstractClass, bool> func_0;

			// Token: 0x0400FF49 RID: 65353
			public static Func<GClass2427, bool> func_1;

			// Token: 0x0400FF4A RID: 65354
			public static Func<GClass2427, SkillBonusAbstractClass[]> func_2;

			// Token: 0x0400FF4B RID: 65355
			public static Func<SkillBonusAbstractClass, bool> func_3;

			// Token: 0x0400FF4C RID: 65356
			public static Func<SkillBonusAbstractClass, bool> func_4;

			// Token: 0x0400FF4D RID: 65357
			public static Func<SkillBonusAbstractClass, bool> func_5;

			// Token: 0x0400FF4E RID: 65358
			public static Func<SkillBonusAbstractClass, bool> func_6;
		}
	}
}
