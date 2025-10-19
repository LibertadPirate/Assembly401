using System;
using EFT.InputSystem;

namespace EFT
{
	// Token: 0x020012CA RID: 4810
	public class ExtendedPlayerOwner : PlayerOwner
	{
		// Token: 0x06009B0E RID: 39694 RVA: 0x001DEE3A File Offset: 0x001DD03A
		public static ExtendedPlayerOwner smethod_2(Player player)
		{
			return PlayerOwner.smethod_0<ExtendedPlayerOwner>(player, new ExtendedPlayerOwner.Class1784());
		}

		// Token: 0x06009B0F RID: 39695 RVA: 0x001DEE47 File Offset: 0x001DD047
		public InputNode.ETranslateResult ExtendedTranslateCommand(ECommand command)
		{
			return this.TranslateCommand(command);
		}

		// Token: 0x06009B10 RID: 39696 RVA: 0x001DEE50 File Offset: 0x001DD050
		public void ExtendedTranslateAxes(ref float[] axes)
		{
			this.TranslateAxes(ref axes);
		}

		// Token: 0x06009B11 RID: 39697 RVA: 0x001DEE59 File Offset: 0x001DD059
		public ECursorResult ExtendedShouldLockCursor()
		{
			return this.ShouldLockCursor();
		}

		// Token: 0x02002C87 RID: 11399
		public class Class1784 : IInputTree
		{
			// Token: 0x0601311C RID: 78108 RVA: 0x002472EC File Offset: 0x002454EC
			public void AddWithLowPriority(InputNode node)
			{
			}

			// Token: 0x0601311D RID: 78109 RVA: 0x002472EE File Offset: 0x002454EE
			public void Add(InputNode node)
			{
			}

			// Token: 0x0601311E RID: 78110 RVA: 0x002472F0 File Offset: 0x002454F0
			public void Remove(InputNode node)
			{
			}

			// Token: 0x0601311F RID: 78111 RVA: 0x002472F2 File Offset: 0x002454F2
			public bool Contains(InputNode node)
			{
				return false;
			}
		}
	}
}
