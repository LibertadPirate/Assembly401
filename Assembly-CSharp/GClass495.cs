using System;
using EFT;
using UnityEngine;

// Token: 0x020003E3 RID: 995
public class GClass495 : BotMover
{
	// Token: 0x0600207C RID: 8316 RVA: 0x0018C78F File Offset: 0x0018A98F
	public GClass495(BotOwner owner, Player player, AICoversData covers) : base(owner, player, covers)
	{
	}

	// Token: 0x0600207D RID: 8317 RVA: 0x0018C79A File Offset: 0x0018A99A
	public override void SetLastContex(float remainDist, Vector3 direction, Vector3 realDestPoint)
	{
	}

	// Token: 0x0600207E RID: 8318 RVA: 0x0018C79C File Offset: 0x0018A99C
	public override bool CheckIsOnPoint(Vector3 position)
	{
		return true;
	}

	// Token: 0x0600207F RID: 8319 RVA: 0x002F75F8 File Offset: 0x002F57F8
	public override bool CheckCornerIndexByReachDist(float distCur, Vector3 position)
	{
		if (distCur < base.ActualPathController.CurPath.ReachDist)
		{
			if (base.ActualPathController.IsLast())
			{
				this.Player.EnableSprint(false);
				base.Stop();
				return false;
			}
			base.ActualPathController.IncCornerIndex();
			this.CurrentTargetPoint = base.ActualPathController.CurPath.CurrentCorner();
			Vector3 dirCurPoint_ = this.CurrentTargetPoint - position;
			if (base.ActualPathController.CurPath == null)
			{
				base.IsMoving = false;
				this.Player.EnableSprint(false);
				base.Stop();
				return false;
			}
			if (dirCurPoint_.sqrMagnitude > 0.01f)
			{
				this.DirCurPoint_1 = dirCurPoint_;
			}
			this.BotOwner_0.Memory.botObserveData.SetVector(true);
		}
		return true;
	}
}
