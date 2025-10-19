using System;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x02000423 RID: 1059
public class GClass507 : GClass429, IProductionUpdate
{
	// Token: 0x06002284 RID: 8836 RVA: 0x00301D5C File Offset: 0x002FFF5C
	public GClass507(BotOwner owner, PatrollingData data, BotObserveDataClass botObserveData) : base(owner)
	{
		this.BotObserveDataClass = botObserveData;
		this.Data = data;
		for (int i = 0; i < 8; i++)
		{
			this.shuffledDirections[i] = i;
		}
		this.shuffledDirections = this.shuffledDirections.OrderBy(new Func<int, float>(GClass507.Class257.class257_0.method_0)).ToArray<int>();
	}

	// Token: 0x06002285 RID: 8837 RVA: 0x00301DEC File Offset: 0x002FFFEC
	public virtual void Update()
	{
		if (this.Data.Status != PatrolStatus.stay)
		{
			this.BotOwner_0.SetPose(1f);
			return;
		}
		this.BotOwner_0.SetPose(this.Float_1);
		this.BotOwner_0.StopMove();
		if (this.Float_0 < Time.time)
		{
			this.Float_0 = this.method_0(this.Data.CurPatrolPoint.TargetPoint);
			this.Int_1--;
			float num = Time.time - this.Data.ComeToPointTime;
			if (this.Int_1 < 0 && num > 2f)
			{
				this.Float_0 = Time.time + 4f;
				this.Data.PointChooser.FindNextPoint(true, false, -1, true, null);
				return;
			}
			if (this.Data.PointChooser.WasCutted)
			{
				Vector3 vector = this.method_1(this.BotOwner_0.LookDirection, this.BotOwner_0.GetPlayer.PlayerBones.Head.position);
				if (vector == Vector3.one)
				{
					this.Data.PointChooser.FindNextPoint(true, true, -1, true, null);
					return;
				}
				this.Vector3_0 = vector;
			}
			else
			{
				Vector3? lookDirection = this.Data.CurPatrolPoint.TargetPoint.GetLookDirection(this.Int_1, this.Data.PointChooser.WasCutted);
				if (lookDirection != null)
				{
					Vector3 value = lookDirection.Value;
					if (value == Vector3.zero)
					{
						this.Vector3_0 = this.BotOwner_0.LookDirection;
					}
					else
					{
						this.Vector3_0 = value;
					}
				}
				else
				{
					Vector3 lookDirection2 = this.BotOwner_0.LookDirection;
					Vector3 vector2 = this.method_1(lookDirection2, this.BotOwner_0.GetPlayer.PlayerBones.Head.position);
					if (vector2 == Vector3.one)
					{
						this.Data.PointChooser.FindNextPoint(true, true, -1, true, null);
						return;
					}
					vector2.y = 0f;
					this.Vector3_0 = vector2;
					if (this.Vector3_0 == Vector3.zero)
					{
						this.Vector3_0 = lookDirection2;
					}
				}
				this.BotObserveDataClass.SetVector(this.Vector3_0, 25f);
			}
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

	// Token: 0x06002286 RID: 8838 RVA: 0x00302084 File Offset: 0x00300284
	public void SetDefault(bool max)
	{
		if (max)
		{
			if (this.Data.CurPatrolPoint != null)
			{
				this.Int_1 = this.Data.CurPatrolPoint.TargetPoint.LookIndexes;
			}
		}
		else
		{
			this.Int_1 = 1;
		}
		this.Float_0 = 0f;
	}

	// Token: 0x06002287 RID: 8839 RVA: 0x0018DBD6 File Offset: 0x0018BDD6
	public void SetComeToPoint()
	{
		this.Float_1 = (GClass856.IsTrue100(50f) ? 1f : 0f);
	}

	// Token: 0x06002288 RID: 8840 RVA: 0x003020D0 File Offset: 0x003002D0
	public float method_0(PatrolPoint point)
	{
		float num = this.BotOwner_0.Settings.FileSettings.Patrol.LOOK_TIME_BASE;
		if (point.PatrolWay.PatrolType == PatrolType.reserved)
		{
			num = point.ActionData.TimeToUse(this.BotOwner_0);
		}
		return Time.time + num;
	}

	// Token: 0x06002289 RID: 8841 RVA: 0x00302120 File Offset: 0x00300320
	public Vector3 method_1(Vector3 dir, Vector3 headPos)
	{
		dir.y = 0f;
		for (int i = 0; i < 8; i++)
		{
			int num = this.shuffledDirections[i];
			Vector3 vector = GClass855.RotateOnAngUp(dir, (float)(num * 360 / 8));
			if (GClass369.TestDir(headPos, vector, LocalBotSettingsProviderClass.Core.PATROL_MIN_LIGHT_DIST))
			{
				return vector;
			}
		}
		return Vector3.one;
	}

	// Token: 0x0400188E RID: 6286
	[NonSerialized]
	public const int Int_0 = 8;

	// Token: 0x0400188F RID: 6287
	public int[] shuffledDirections = new int[8];

	// Token: 0x04001890 RID: 6288
	[NonSerialized]
	public BotObserveDataClass BotObserveDataClass;

	// Token: 0x04001891 RID: 6289
	[NonSerialized]
	public Vector3 Vector3_0 = Vector3.forward;

	// Token: 0x04001892 RID: 6290
	[NonSerialized]
	public float Float_0;

	// Token: 0x04001893 RID: 6291
	[NonSerialized]
	public float Float_1 = 1f;

	// Token: 0x04001894 RID: 6292
	[NonSerialized]
	public PatrollingData Data;

	// Token: 0x04001895 RID: 6293
	[NonSerialized]
	public int Int_1;

	// Token: 0x020022C6 RID: 8902
	[CompilerGenerated]
	[Serializable]
	public class Class257
	{
		// Token: 0x06010F0F RID: 69391 RVA: 0x00230490 File Offset: 0x0022E690
		public float method_0(int x)
		{
			return GClass856.Random(0f, 5f);
		}

		// Token: 0x0400D19D RID: 53661
		public static readonly GClass507.Class257 class257_0 = new GClass507.Class257();

		// Token: 0x0400D19E RID: 53662
		public static Func<int, float> func_0;
	}
}
