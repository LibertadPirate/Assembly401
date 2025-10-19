using System;
using EFT;
using UnityEngine;

// Token: 0x0200042E RID: 1070
public class GClass510 : GClass429, GInterface10
{
	// Token: 0x060022D8 RID: 8920 RVA: 0x00303B38 File Offset: 0x00301D38
	public static bool IsCome(BotOwner bot, Vector3? curTrg, bool extraTarget, out float dist)
	{
		if (curTrg == null)
		{
			dist = 0f;
			return true;
		}
		Vector3 vector = curTrg.Value - bot.Transform.position;
		bool result;
		if (extraTarget)
		{
			dist = vector.magnitude;
			result = (dist < 1f);
		}
		else
		{
			vector.y = ((Mathf.Abs(vector.y) > bot.Settings.FileSettings.Move.Y_APPROXIMATION) ? vector.y : 0f);
			dist = vector.magnitude;
			result = (dist < bot.Settings.FileSettings.Move.REACH_DIST);
		}
		return result;
	}

	// Token: 0x060022D9 RID: 8921 RVA: 0x00303BE4 File Offset: 0x00301DE4
	public static Vector3 FrontPos(BotOwner boss, bool isFront, int totalCount, int index)
	{
		if (totalCount > 1)
		{
			float num = 3.2f;
			int num2 = 1 + index / 2;
			if (num2 >= 2)
			{
				num *= 0.8f;
			}
			Vector3 a = boss.Position + (isFront ? 1f : -0.7f) * boss.Mover.NormDirCurPoint * num;
			GClass855.SideTurn side = GClass855.IsOdd(index) ? GClass855.SideTurn.left : GClass855.SideTurn.right;
			Vector3 a2 = GClass855.Rotate90(boss.Mover.NormDirCurPoint, side);
			return a + a2 * (float)num2;
		}
		return boss.Position + (isFront ? 1f : -0.7f) * boss.Mover.NormDirCurPoint * 3.2f;
	}

	// Token: 0x060022DA RID: 8922 RVA: 0x0018DE98 File Offset: 0x0018C098
	public GClass510(BotOwner owner, PatrollingData data) : base(owner)
	{
		this.PatrollingData_0 = data;
	}

	// Token: 0x060022DB RID: 8923 RVA: 0x00303CA0 File Offset: 0x00301EA0
	public virtual void Update()
	{
		this.BotOwner_0.MagazineChecker.ManualUpdate();
		this.BotOwner_0.Mover.SetTargetMoveSpeed(1f);
		if (this.PatrollingData_0.CurPatrolPoint == null)
		{
			return;
		}
		bool flag = this.method_0();
		if (!flag && this.Float_0 < Time.time)
		{
			this.Float_0 = Time.time + 2.5f;
			this.PatrollingData_0.PatrolPathControl.RefreshGoToPoint();
		}
		if (flag)
		{
			this.PatrollingData_0.ComeToPoint();
		}
	}

	// Token: 0x060022DC RID: 8924 RVA: 0x0018DEB3 File Offset: 0x0018C0B3
	public virtual void DrawGizmosSelected()
	{
	}

	// Token: 0x060022DD RID: 8925 RVA: 0x00303D24 File Offset: 0x00301F24
	public bool method_0()
	{
		if (this.PatrollingData_0.Status == PatrolStatus.stay)
		{
			return true;
		}
		Vector3 vector = this.PatrollingData_0.CurTargetPoint - this.BotOwner_0.Transform.position;
		vector.y = ((Mathf.Abs(vector.y) > this.BotOwner_0.Settings.FileSettings.Move.Y_APPROXIMATION) ? vector.y : 0f);
		this.Float_1 = vector.magnitude;
		return this.Float_1 < this.BotOwner_0.Settings.FileSettings.Move.REACH_DIST;
	}

	// Token: 0x060022DE RID: 8926 RVA: 0x0018DEB5 File Offset: 0x0018C0B5
	public virtual void Dispose()
	{
	}

	// Token: 0x040018C6 RID: 6342
	public const float BAD_DIST_TO_FOLLOWER = 3.2f;

	// Token: 0x040018C7 RID: 6343
	public GClass570 AllFollowersPatrolInfo = new GClass570();

	// Token: 0x040018C8 RID: 6344
	[NonSerialized]
	public PatrollingData PatrollingData_0;

	// Token: 0x040018C9 RID: 6345
	[NonSerialized]
	public float Float_0;

	// Token: 0x040018CA RID: 6346
	[NonSerialized]
	public float Float_1;
}
