using System;
using EFT;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x020001C4 RID: 452
public class GClass257 : GClass200<GClass26>
{
	// Token: 0x06000A43 RID: 2627 RVA: 0x0017C5CE File Offset: 0x0017A7CE
	public GClass257(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x06000A44 RID: 2628 RVA: 0x0029125C File Offset: 0x0028F45C
	public override void UpdateNodeByBrain(GClass26 data)
	{
		this.method_6();
		this.method_5();
		base.method_0(true);
		this.BotOwner_0.GetPlayer.Physical.Stamina.Current = 10000f;
		this.BotOwner_0.Sprint(true, true);
		if (this.Float_0 < Time.time)
		{
			this.Float_0 = Time.time + 1f;
			if (this.BotOwner_0.HasPathAndNotComplete)
			{
				Vector3 vector = this.BotOwner_0.Position - this.BotOwner_0.Mover.TargetPoint.Value;
				if (Mathf.Abs(vector.y) < 0.5f)
				{
					vector.y = 0f;
				}
				if (vector.magnitude < 1f)
				{
					this.BotOwner_0.StopMove();
					return;
				}
				return;
			}
			else
			{
				float x = GClass856.Random(this.Vector3_0.x, this.Vector3_1.x);
				float y = GClass856.Random(this.Vector3_0.y, this.Vector3_1.y);
				float z = GClass856.Random(this.Vector3_0.z, this.Vector3_1.z);
				NavMeshHit navMeshHit;
				if (NavMesh.SamplePosition(new Vector3(x, y, z), out navMeshHit, 100f, -1) && !BotRun.CalcPathToMoveZigZagAndGo(navMeshHit.position, this.BotOwner_0, EZigZAgType.allSteps))
				{
					this.BotOwner_0.StopMove();
				}
			}
		}
	}

	// Token: 0x06000A45 RID: 2629 RVA: 0x002913C8 File Offset: 0x0028F5C8
	public void method_5()
	{
		if (this.Bool_0)
		{
			return;
		}
		AICoversData aicoversData = AICoversData.CreateOrFind(true);
		this.Vector3_1 = aicoversData.MaxVoxelesValues;
		this.Vector3_0 = aicoversData.MinVoxelesValues;
		this.Bool_0 = true;
	}

	// Token: 0x06000A46 RID: 2630 RVA: 0x00291404 File Offset: 0x0028F604
	public void method_6()
	{
		if (this.Float_1 > Time.time)
		{
			return;
		}
		this.Float_1 = Time.time + 5f;
		if (!this.BotOwner_0.HasPathAndNotComplete)
		{
			return;
		}
		if ((this.BotOwner_0.Position - this.Vector3_2).sqrMagnitude < 0.1f)
		{
			Debug.LogError(string.Format("Looks like bot:{0} STUCK at position:{1}", this.BotOwner_0.Id, this.Vector3_2));
		}
		this.Vector3_2 = this.BotOwner_0.Position;
	}

	// Token: 0x040008A7 RID: 2215
	[NonSerialized]
	public float Float_0;

	// Token: 0x040008A8 RID: 2216
	[NonSerialized]
	public float Float_1;

	// Token: 0x040008A9 RID: 2217
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x040008AA RID: 2218
	[NonSerialized]
	public Vector3 Vector3_1;

	// Token: 0x040008AB RID: 2219
	[NonSerialized]
	public Vector3 Vector3_2 = Vector3.positiveInfinity;

	// Token: 0x040008AC RID: 2220
	[NonSerialized]
	public bool Bool_0;
}
