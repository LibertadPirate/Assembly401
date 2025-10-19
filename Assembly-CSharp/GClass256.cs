using System;
using EFT;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x020001BC RID: 444
public class GClass256 : GClass200<GClass26>
{
	// Token: 0x06000A2B RID: 2603 RVA: 0x0017C519 File Offset: 0x0017A719
	public GClass256(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x06000A2C RID: 2604 RVA: 0x0029059C File Offset: 0x0028E79C
	public override void UpdateNodeByBrain(GClass26 data)
	{
		bool val = base.method_0(true) == DoorInteractionStatus.CanRun;
		if (this.TargetPosition == null)
		{
			BotEventDebug botEventDebug = UnityEngine.Object.FindObjectOfType<BotEventDebug>();
			if (botEventDebug != null)
			{
				this.TargetPosition = botEventDebug.transform;
			}
			return;
		}
		if (!this.WithRestart && this.BotOwner_0.Memory.IsInCover)
		{
			return;
		}
		this.Float_1 -= Time.deltaTime;
		if (this.Float_1 < 0f)
		{
			float duration = 5f;
			this.Float_1 = this.UpdatePointTimerDelta;
			NavMeshHit navMeshHit;
			Vector3 position;
			if (NavMesh.SamplePosition(this.TargetPosition.position, out navMeshHit, 10f, -1))
			{
				position = navMeshHit.position;
			}
			else
			{
				position = this.TargetPosition.position;
				Debug.LogError(string.Format("Target can't find nav mesh. Original position:{0}", this.TargetPosition.position));
			}
			Debug.DrawLine(this.BotOwner_0.Position + Vector3.up, position + Vector3.up, Color.yellow, duration);
			Debug.DrawLine(this.BotOwner_0.Position + Vector3.up, this.BotOwner_0.Position, Color.yellow, duration);
			Debug.DrawLine(position + Vector3.up, position, Color.yellow, duration);
			this.BotOwner_0.GoToPoint(position, false, -1f, false, false, true, false, false);
		}
		this.BotOwner_0.Sprint(val, true);
		if (this.BotOwner_0.Destination != null)
		{
			Vector3 vector = this.BotOwner_0.Destination.Value - this.BotOwner_0.Transform.position;
			vector.y = ((Math.Abs(vector.y) > 1f) ? vector.y : 0f);
			this.Float_0 = vector.magnitude;
			if (this.Float_0 > this.BotOwner_0.Settings.FileSettings.Move.REACH_DIST)
			{
				return;
			}
			this.method_5();
		}
	}

	// Token: 0x06000A2D RID: 2605 RVA: 0x0017C534 File Offset: 0x0017A734
	public void method_5()
	{
		this.BotOwner_0.SetPose(1f);
		this.BotOwner_0.StopMove();
	}

	// Token: 0x0400088B RID: 2187
	public float UpdatePointTimerDelta = 10f;

	// Token: 0x0400088C RID: 2188
	public bool WithRestart = true;

	// Token: 0x0400088D RID: 2189
	public Transform TargetPosition;

	// Token: 0x0400088E RID: 2190
	[NonSerialized]
	public float Float_0;

	// Token: 0x0400088F RID: 2191
	[NonSerialized]
	public float Float_1;
}
