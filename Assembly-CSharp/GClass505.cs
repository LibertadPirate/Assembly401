using System;
using EFT;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x02000410 RID: 1040
public class GClass505 : GClass429
{
	// Token: 0x060021DB RID: 8667 RVA: 0x0018D57E File Offset: 0x0018B77E
	public GClass505(Player player, BotOwner owner) : base(owner)
	{
		this.Vector3_0 = owner.Position;
		this.Player_0 = player;
	}

	// Token: 0x060021DC RID: 8668 RVA: 0x002FF358 File Offset: 0x002FD558
	public void Update()
	{
		this.BotOwner_0.LookData.SetLookPointByHearing(null);
		if (this.Float_3 < Time.time)
		{
			this.Float_3 = Time.time + GClass856.Random(1f, 2f);
			float num = Mathf.Abs((this.Bool_0 ? this.Vector3_0 : (this.Player_0.Position - this.BotOwner_0.Position)).magnitude);
			bool flag2;
			bool flag = (flag2 = (num < 5.2f)) != this.Bool_1;
			this.Bool_1 = flag2;
			if (flag2)
			{
				this.BotOwner_0.Mover.Sprint(false, true);
				if (this.Bool_0)
				{
					this.BotOwner_0.StopMove();
					return;
				}
				if (this.Float_4 < Time.time || flag)
				{
					this.Float_4 = Time.time + 8f;
					float num2 = (float)GClass856.RandomSing() * GClass856.Random(0.3f, 3.5f);
					float num3 = (float)GClass856.RandomSing() * GClass856.Random(0.3f, 3.5f);
					float x = num2 + this.Player_0.Position.x;
					float z = num3 + this.Player_0.Position.z;
					NavMeshHit navMeshHit;
					if (!NavMesh.SamplePosition(new Vector3(x, this.Player_0.Position.y, z), out navMeshHit, 2f, -1))
					{
						this.BotOwner_0.StopMove();
						return;
					}
					if (this.BotOwner_0.GoToPoint(navMeshHit.position, true, -1f, false, true, true, false, false) != NavMeshPathStatus.PathComplete)
					{
						this.BotOwner_0.StopMove();
						return;
					}
				}
			}
			else
			{
				this.method_0();
				bool val = num > 10.5f;
				this.BotOwner_0.Mover.Sprint(val, true);
			}
		}
	}

	// Token: 0x060021DD RID: 8669 RVA: 0x002FF520 File Offset: 0x002FD720
	public void method_0()
	{
		this.Bool_0 = false;
		NavMeshHit navMeshHit;
		if (this.method_1(this.Player_0.Position) == NavMeshPathStatus.PathComplete)
		{
			this.Bool_0 = false;
		}
		else if (NavMesh.SamplePosition(this.Player_0.Position, out navMeshHit, 2f, -1) && this.method_1(this.Player_0.Position) != NavMeshPathStatus.PathComplete)
		{
			this.Bool_0 = true;
		}
		if (this.Bool_0)
		{
			CustomNavigationPoint freeClosePoint = this.BotOwner_0.Covers.GetFreeClosePoint(this.Player_0.Position, 0f, false);
			if (freeClosePoint != null)
			{
				this.Bool_0 = true;
				this.method_1(freeClosePoint.Position);
			}
		}
	}

	// Token: 0x060021DE RID: 8670 RVA: 0x002FF5C8 File Offset: 0x002FD7C8
	public NavMeshPathStatus method_1(Vector3 v)
	{
		NavMeshPathStatus navMeshPathStatus = this.BotOwner_0.GoToPoint(v, true, -1f, false, true, true, false, false);
		if (navMeshPathStatus == NavMeshPathStatus.PathComplete)
		{
			this.Vector3_0 = v;
		}
		return navMeshPathStatus;
	}

	// Token: 0x04001811 RID: 6161
	[NonSerialized]
	public const float Float_0 = 5.2f;

	// Token: 0x04001812 RID: 6162
	[NonSerialized]
	public const float Float_1 = 10.5f;

	// Token: 0x04001813 RID: 6163
	[NonSerialized]
	public const float Float_2 = 3.5f;

	// Token: 0x04001814 RID: 6164
	[NonSerialized]
	public float Float_3;

	// Token: 0x04001815 RID: 6165
	[NonSerialized]
	public float Float_4;

	// Token: 0x04001816 RID: 6166
	[NonSerialized]
	public Player Player_0;

	// Token: 0x04001817 RID: 6167
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x04001818 RID: 6168
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04001819 RID: 6169
	[NonSerialized]
	public bool Bool_1;
}
