using System;
using EFT;
using UnityEngine;

// Token: 0x02000411 RID: 1041
public class GClass508 : GClass507
{
	// Token: 0x060021DF RID: 8671 RVA: 0x0018D59A File Offset: 0x0018B79A
	public GClass508(BotOwner owner, PatrollingData data, BotObserveDataClass botObserveData) : base(owner, data, botObserveData)
	{
	}

	// Token: 0x060021E0 RID: 8672 RVA: 0x002FF5F8 File Offset: 0x002FD7F8
	public override void Update()
	{
		if (this.Data.Status != PatrolStatus.stay)
		{
			this.BotOwner_0.SetPose(1f);
			return;
		}
		this.BotOwner_0.StopMove();
		if (this.Float_0 < Time.time)
		{
			this.Float_0 = base.method_0(this.Data.CurPatrolPoint.TargetPoint);
			this.Int_1 = GClass856.RandomInclude(0, this.Data.CurPatrolPoint.TargetPoint.LookIndexes - 1);
			if (this.Int_1 < 0)
			{
				Vector3 vector = base.method_1(this.BotOwner_0.LookDirection, this.BotOwner_0.GetPlayer.PlayerBones.Head.position);
				if (vector == Vector3.one)
				{
					return;
				}
				this.Vector3_0 = vector;
			}
			else
			{
				Vector3? lookDirection = this.Data.CurPatrolPoint.TargetPoint.GetLookDirection(this.Int_1, this.Data.PointChooser.WasCutted);
				if (lookDirection != null)
				{
					Vector3 vector2 = lookDirection.Value - this.Data.CurPatrolPoint.Position;
					Debug.DrawRay(this.BotOwner_0.Position + Vector3.up, vector2, Color.yellow, 6f);
					if (vector2 == Vector3.zero)
					{
						this.Vector3_0 = this.BotOwner_0.LookDirection;
					}
					else
					{
						Vector3 vector3 = base.method_1(vector2, this.BotOwner_0.GetPlayer.PlayerBones.Head.position);
						if (vector3 == Vector3.one)
						{
							return;
						}
						this.Vector3_0 = vector3;
					}
				}
				else
				{
					Vector3 lookDirection2 = this.BotOwner_0.LookDirection;
					Vector3 vector4 = base.method_1(lookDirection2, this.BotOwner_0.GetPlayer.PlayerBones.Head.position);
					if (vector4 == Vector3.one)
					{
						return;
					}
					vector4.y = 0f;
					this.Vector3_0 = vector4;
					if (this.Vector3_0 == Vector3.zero)
					{
						this.Vector3_0 = lookDirection2;
					}
				}
			}
			this.BotObserveDataClass.SetVector(this.Vector3_0, 25f);
		}
		this.BotObserveDataClass.SetVectorToLook(this.Vector3_0);
		this.BotObserveDataClass.Update();
		if (this.Data.CurPatrolPoint.TargetPoint.ShallSit)
		{
			this.BotOwner_0.SetPose(0.01f);
			return;
		}
		this.BotOwner_0.SetPose(1f);
	}
}
