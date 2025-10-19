using System;
using EFT;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x02000413 RID: 1043
public abstract class AReserveWayAction : MonoBehaviour
{
	// Token: 0x1700058F RID: 1423
	// (get) Token: 0x060021E1 RID: 8673
	public abstract Vector3 GoTo { get; }

	// Token: 0x17000590 RID: 1424
	// (get) Token: 0x060021E2 RID: 8674
	public abstract Vector3 LookShootTo { get; }

	// Token: 0x060021E3 RID: 8675
	public abstract ReserveWayResult ManualUpdate(BotOwner owner);

	// Token: 0x060021E4 RID: 8676
	public abstract void RefreshData();

	// Token: 0x060021E5 RID: 8677
	public abstract void RefreshBot();

	// Token: 0x060021E6 RID: 8678
	public abstract void DrawGizmos();

	// Token: 0x060021E7 RID: 8679 RVA: 0x0018D5A5 File Offset: 0x0018B7A5
	public void SetCurrentUser(BotOwner bot)
	{
		if (bot == null)
		{
			this.SetFree();
			return;
		}
		this.RefreshBot();
	}

	// Token: 0x060021E8 RID: 8680 RVA: 0x0018D5BD File Offset: 0x0018B7BD
	public virtual void SetFree()
	{
	}

	// Token: 0x060021E9 RID: 8681
	public abstract void AutoFix();

	// Token: 0x060021EA RID: 8682
	public abstract void ComeTo(BotOwner bot);

	// Token: 0x060021EB RID: 8683 RVA: 0x0018D5BF File Offset: 0x0018B7BF
	public virtual float TimeToUse(BotOwner owner)
	{
		return owner.Settings.FileSettings.Patrol.RESERVE_TIME_STAY;
	}

	// Token: 0x060021EC RID: 8684 RVA: 0x0018D5D6 File Offset: 0x0018B7D6
	public virtual void SetLeaveUser(BotOwner owner)
	{
	}

	// Token: 0x060021ED RID: 8685 RVA: 0x002FF880 File Offset: 0x002FDA80
	public bool CheckDist(BotOwner bot)
	{
		if (this._nextCheckClose < Time.time)
		{
			this._nextCheckClose = Time.time + 3f;
			Vector3 vector = bot.Position - base.transform.position;
			float y = vector.y;
			vector.y = 0f;
			float sqrMagnitude = vector.sqrMagnitude;
			this._lastDesicion = (sqrMagnitude < 1.4f && Mathf.Abs(y) < 0.3f);
			return this._lastDesicion;
		}
		return this._lastDesicion;
	}

	// Token: 0x060021EE RID: 8686 RVA: 0x002FF908 File Offset: 0x002FDB08
	public void CheckPoint(Vector3 point, string data)
	{
		NavMeshPath navMeshPath = new NavMeshPath();
		bool flag;
		if (flag = NavMesh.CalculatePath(point, base.transform.parent.position, -1, navMeshPath))
		{
			flag = (navMeshPath.status == NavMeshPathStatus.PathComplete);
		}
		if (!flag)
		{
			Debug.LogError(string.Concat(new string[]
			{
				data,
				" can't find path to point ",
				base.gameObject.name,
				"   parent:",
				base.transform.parent.name
			}));
		}
	}

	// Token: 0x060021EF RID: 8687 RVA: 0x002FF98C File Offset: 0x002FDB8C
	public void CheckWayFromParent(string nameInfo, Vector3 from)
	{
		NavMeshPath navMeshPath = new NavMeshPath();
		if (NavMesh.CalculatePath(base.transform.parent.position, from, -1, navMeshPath) && navMeshPath.status != NavMeshPathStatus.PathComplete)
		{
			Debug.LogError(nameInfo + " can't find way from parent transform. try autofix. Check again:" + base.gameObject.name);
			this.AutoFix();
		}
	}

	// Token: 0x060021F0 RID: 8688 RVA: 0x0018D5D8 File Offset: 0x0018B7D8
	public AReserveWayAction()
	{
	}

	// Token: 0x04001820 RID: 6176
	protected ReserveWayResult _cuResult;

	// Token: 0x04001821 RID: 6177
	private float _nextCheckClose;

	// Token: 0x04001822 RID: 6178
	private bool _lastDesicion;
}
