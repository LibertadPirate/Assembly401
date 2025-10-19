using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InputSystem;
using UnityEngine;

namespace EFT
{
	// Token: 0x020012CB RID: 4811
	public class MultilePlayerOwner : InputNode
	{
		// Token: 0x06009B13 RID: 39699 RVA: 0x004D0748 File Offset: 0x004CE948
		public static MultilePlayerOwner smethod_0(Player[] players, IInputTree inputTree)
		{
			MultilePlayerOwner multilePlayerOwner = new GameObject(typeof(MultilePlayerOwner).Name).AddComponent<MultilePlayerOwner>();
			multilePlayerOwner.list_1 = new List<ExtendedPlayerOwner>();
			multilePlayerOwner.InputTree = inputTree;
			for (int i = 0; i < players.Length; i++)
			{
				ExtendedPlayerOwner item = ExtendedPlayerOwner.smethod_2(players[i]);
				multilePlayerOwner.list_1.Add(item);
			}
			return multilePlayerOwner;
		}

		// Token: 0x1700170C RID: 5900
		// (get) Token: 0x06009B14 RID: 39700 RVA: 0x001DEE69 File Offset: 0x001DD069
		// (set) Token: 0x06009B15 RID: 39701 RVA: 0x001DEE71 File Offset: 0x001DD071
		public IInputTree InputTree { get; set; }

		// Token: 0x1700170D RID: 5901
		// (get) Token: 0x06009B16 RID: 39702 RVA: 0x001DEE7A File Offset: 0x001DD07A
		// (set) Token: 0x06009B17 RID: 39703 RVA: 0x001DEE82 File Offset: 0x001DD082
		public MultilePlayerOwner.EState State { get; set; }

		// Token: 0x06009B18 RID: 39704 RVA: 0x004D07A8 File Offset: 0x004CE9A8
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			for (int i = 0; i < this.list_1.Count; i++)
			{
				this.list_1[i].ExtendedTranslateCommand(command);
			}
			if (command.IsCommand(ECommand.ChangePointOfView))
			{
				for (int j = 0; j < this.list_1.Count; j++)
				{
					Player player = this.list_1[j].Player;
					player.PointOfView = ((player.PointOfView == EPointOfView.FirstPerson) ? EPointOfView.ThirdPerson : EPointOfView.FirstPerson);
				}
			}
			return InputNode.ETranslateResult.Ignore;
		}

		// Token: 0x06009B19 RID: 39705 RVA: 0x004D0824 File Offset: 0x004CEA24
		public override void TranslateAxes(ref float[] axes)
		{
			for (int i = 0; i < this.list_1.Count; i++)
			{
				this.list_1[i].ExtendedTranslateAxes(ref axes);
			}
		}

		// Token: 0x06009B1A RID: 39706 RVA: 0x001DEE8B File Offset: 0x001DD08B
		public override ECursorResult ShouldLockCursor()
		{
			return ECursorResult.LockCursor;
		}

		// Token: 0x06009B1B RID: 39707 RVA: 0x004D085C File Offset: 0x004CEA5C
		public void method_0()
		{
			foreach (ExtendedPlayerOwner extendedPlayerOwner in this.list_1)
			{
				extendedPlayerOwner.vmethod_0();
			}
			this.InputTree.Add(this);
			this.State = MultilePlayerOwner.EState.Started;
		}

		// Token: 0x06009B1C RID: 39708 RVA: 0x001DEE8E File Offset: 0x001DD08E
		public virtual void vmethod_0()
		{
			if (this.State == MultilePlayerOwner.EState.Started)
			{
				this.InputTree.Remove(this);
				this.State = MultilePlayerOwner.EState.Stopped;
			}
		}

		// Token: 0x04007DC9 RID: 32201
		private List<ExtendedPlayerOwner> list_1;

		// Token: 0x04007DCA RID: 32202
		[CompilerGenerated]
		private IInputTree iInputTree;

		// Token: 0x04007DCB RID: 32203
		[CompilerGenerated]
		private MultilePlayerOwner.EState estate_0;

		// Token: 0x02002C88 RID: 11400
		public enum EState
		{
			// Token: 0x0400FA9C RID: 64156
			None,
			// Token: 0x0400FA9D RID: 64157
			Started,
			// Token: 0x0400FA9E RID: 64158
			Stopped
		}
	}
}
