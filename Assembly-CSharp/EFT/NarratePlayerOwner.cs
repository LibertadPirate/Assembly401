using System;
using System.Collections;
using System.Collections.Generic;
using EFT.InputSystem;
using EFT.InventoryLogic;

namespace EFT
{
	// Token: 0x020012CD RID: 4813
	public class NarratePlayerOwner : EftGamePlayerOwner
	{
		// Token: 0x06009B26 RID: 39718 RVA: 0x001DEEC6 File Offset: 0x001DD0C6
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (command != ECommand.Enter)
			{
				if (command != ECommand.ShowConsole)
				{
					return InputNode.ETranslateResult.Ignore;
				}
			}
			return base.TranslateCommand(command);
		}

		// Token: 0x06009B27 RID: 39719 RVA: 0x001DEEDD File Offset: 0x001DD0DD
		public override bool TranslateInventoryScreenInput(ECommand command)
		{
			return base.TranslateInventoryScreenInput(command);
		}

		// Token: 0x06009B28 RID: 39720 RVA: 0x001DEEE6 File Offset: 0x001DD0E6
		public override void ShowBattleUIScreen()
		{
			base.ShowBattleUIScreen();
		}

		// Token: 0x06009B29 RID: 39721 RVA: 0x001DEEEE File Offset: 0x001DD0EE
		public override void ShowInventoryScreenLoot(CompoundItem loot, Action callback, bool isFakeContainer = false)
		{
			base.ShowInventoryScreenLoot(loot, callback, isFakeContainer);
		}

		// Token: 0x06009B2A RID: 39722 RVA: 0x001DEEF9 File Offset: 0x001DD0F9
		public override void CreateInputTranslators()
		{
			base.CreateInputTranslators();
		}

		// Token: 0x06009B2B RID: 39723 RVA: 0x001DEF01 File Offset: 0x001DD101
		public override void TranslateAxes(ref float[] axes)
		{
			base.TranslateAxes(ref axes);
		}

		// Token: 0x06009B2C RID: 39724 RVA: 0x001DEF0A File Offset: 0x001DD10A
		public override void TranslateInput(List<ECommand> commands, ref float[] axes, ref ECursorResult shouldLockCursor)
		{
			base.TranslateInput(commands, ref axes, ref shouldLockCursor);
		}

		// Token: 0x06009B2D RID: 39725 RVA: 0x001DEF15 File Offset: 0x001DD115
		public override void Init()
		{
			base.Init();
		}

		// Token: 0x06009B2E RID: 39726 RVA: 0x001DEF1D File Offset: 0x001DD11D
		public override void vmethod_0()
		{
			base.vmethod_0();
		}

		// Token: 0x06009B2F RID: 39727 RVA: 0x001DEF25 File Offset: 0x001DD125
		public override void vmethod_1()
		{
			base.vmethod_1();
		}

		// Token: 0x06009B30 RID: 39728 RVA: 0x001DEF2D File Offset: 0x001DD12D
		public override IEnumerator CloseBattleUi()
		{
			return base.CloseBattleUi();
		}
	}
}
