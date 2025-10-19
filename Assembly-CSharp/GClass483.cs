using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x020003C2 RID: 962
public class GClass483 : GClass429
{
	// Token: 0x17000518 RID: 1304
	// (get) Token: 0x06001EF9 RID: 7929 RVA: 0x0018B835 File Offset: 0x00189A35
	public EShootPositionType ShootPositionType
	{
		get
		{
			return this.EshootPositionType_0;
		}
	}

	// Token: 0x17000519 RID: 1305
	// (get) Token: 0x06001EFA RID: 7930 RVA: 0x0018B83D File Offset: 0x00189A3D
	// (set) Token: 0x06001EFB RID: 7931 RVA: 0x0018B845 File Offset: 0x00189A45
	public Vector3? LastGoodPoint { get; set; }

	// Token: 0x1700051A RID: 1306
	// (get) Token: 0x06001EFC RID: 7932 RVA: 0x0018B84E File Offset: 0x00189A4E
	// (set) Token: 0x06001EFD RID: 7933 RVA: 0x0018B856 File Offset: 0x00189A56
	public ShootPointClass LastGoodPointShoot { get; set; }

	// Token: 0x06001EFE RID: 7934 RVA: 0x002F1F70 File Offset: 0x002F0170
	public GClass483(BotOwner owner, int dist, int minDist, float periodCheck) : base(owner)
	{
		this.Float_5 = periodCheck;
		this.Float_0 = (float)dist;
		this.Float_3 = (float)minDist;
		this.Float_1 = Mathf.Clamp(this.Float_0 * 0.2f, 2f, 18f);
		this.Set(EShootPositionType.stand);
		this.method_0();
	}

	// Token: 0x06001EFF RID: 7935 RVA: 0x002F2010 File Offset: 0x002F0210
	public bool ManualUpdateSearch(ShootPointClass shootTarget, float enemyCheck, out Vector3 point)
	{
		if (this.Float_2 > Time.time)
		{
			point = Vector3.zero;
			return false;
		}
		this.Float_2 = Time.time + this.Float_5;
		if (this.method_1(shootTarget, enemyCheck, out point))
		{
			this.LastGoodPoint = new Vector3?(point);
			this.LastGoodPointShoot = shootTarget;
			return true;
		}
		return false;
	}

	// Token: 0x06001F00 RID: 7936 RVA: 0x002F2070 File Offset: 0x002F0270
	public void Drop()
	{
		this.LastGoodPointShoot = null;
		this.LastGoodPoint = null;
	}

	// Token: 0x06001F01 RID: 7937 RVA: 0x002F2094 File Offset: 0x002F0294
	public void Set(EShootPositionType positionType)
	{
		this.EshootPositionType_0 = positionType;
		switch (this.EshootPositionType_0)
		{
		case EShootPositionType.stand:
			this.Vector3_1 = this.BotOwner_0.ShootData.WeaponRootOffset;
			return;
		case EShootPositionType.sit:
			this.Vector3_1 = this.BotOwner_0.ShootData.WeaponRootOffset * 0.5f;
			return;
		case EShootPositionType.lay:
			this.Vector3_1 = this.BotOwner_0.ShootData.WeaponRootOffset * 0.1f;
			return;
		default:
			return;
		}
	}

	// Token: 0x06001F02 RID: 7938 RVA: 0x002F211C File Offset: 0x002F031C
	public bool IsShootToThis(ShootPointClass pointToTest)
	{
		return this.LastGoodPoint == null || (this.LastGoodPointShoot.Point - pointToTest.Point).sqrMagnitude <= 9f;
	}

	// Token: 0x06001F03 RID: 7939 RVA: 0x002F2164 File Offset: 0x002F0364
	public void method_0()
	{
		float num = Mathf.Acos(this.Float_1 / this.Float_0) * 57.29578f;
		this.Float_4 = 180f - 2f * num;
		this.Vector3_0 *= this.Float_0;
		Vector3 vector = new Vector3(0f, 0f, 1f);
		int num2 = 6;
		float angDegree = 60f;
		for (int i = 0; i < num2; i++)
		{
			vector = GClass855.RotateOnAngUp(vector, angDegree);
			this.List_0.Add(vector * this.Float_1 * 0.7f);
		}
		int num3 = 4;
		angDegree = 90f;
		vector = new Vector3(0f, 0f, 1f);
		for (int j = 0; j < num3; j++)
		{
			vector = GClass855.RotateOnAngUp(vector, angDegree);
			this.List_0.Add(vector * this.Float_1 * 0.4f);
		}
	}

	// Token: 0x06001F04 RID: 7940 RVA: 0x002F2264 File Offset: 0x002F0464
	public bool method_1(ShootPointClass shootTarget, float enemyCheck, out Vector3 point)
	{
		Vector3 point2 = shootTarget.Point;
		this.Vector3_0 = GClass855.RotateOnAngUp(this.Vector3_0, this.Float_4);
		Vector3 vector = point2 + this.Vector3_0;
		if (enemyCheck > 0f)
		{
			float num = enemyCheck * enemyCheck;
			foreach (KeyValuePair<IPlayer, EnemyInfo> keyValuePair in this.BotOwner_0.EnemiesController.EnemyInfos)
			{
				if ((keyValuePair.Value.CurrPosition - vector).sqrMagnitude < num)
				{
					point = Vector3.zero;
					GClass810.DebugCircle(vector, Vector3.up, Color.red, this.Float_1, 1f, true);
					return false;
				}
			}
		}
		GClass810.DebugCircle(vector, Vector3.up, Color.magenta, this.Float_1, 1f, true);
		foreach (Vector3 b in this.List_0)
		{
			Vector3 pointToTest = vector + b;
			Vector3 vector2;
			if (this.method_2(pointToTest, point2, out vector2))
			{
				point = vector2;
				return true;
			}
		}
		point = Vector3.zero;
		return false;
	}

	// Token: 0x06001F05 RID: 7941 RVA: 0x002F23D0 File Offset: 0x002F05D0
	public bool method_2(Vector3 pointToTest, Vector3 shootPoint, out Vector3 navMeshPoint)
	{
		ShootPointClass shootToPoint = new ShootPointClass(shootPoint, 1f);
		NavMeshHit navMeshHit;
		if (NavMesh.SamplePosition(pointToTest, out navMeshHit, this.Float_1 * 0.5f, -1))
		{
			navMeshPoint = navMeshHit.position;
			Vector3 vector = navMeshPoint + this.Vector3_1;
			bool flag = GClass369.CanShootToTarget(shootToPoint, vector, this.BotOwner_0.LookSensor.Mask, false);
			float magnitude = (shootPoint - navMeshPoint).magnitude;
			GClass810.DebugPoint(pointToTest, Color.white, 0.8f, 1f, true);
			Debug.DrawLine(vector, pointToTest, Color.white, 1f);
			if (!flag)
			{
				GClass810.DebugPoint(vector, Color.red, 0.5f, 1f, true);
				return false;
			}
			GClass810.DebugPoint(vector, Color.magenta, 0.5f, 1f, true);
			if (magnitude > this.Float_3)
			{
				NavMeshPath navMeshPath = new NavMeshPath();
				if (NavMesh.CalculatePath(this.BotOwner_0.Position, navMeshPoint, -1, navMeshPath) && navMeshPath.status == NavMeshPathStatus.PathComplete)
				{
					Debug.DrawLine(vector, shootPoint, Color.green, 1f);
					return true;
				}
				Debug.DrawLine(vector, shootPoint, Color.yellow, 1f);
				navMeshPoint = Vector3.zero;
				return false;
			}
			else
			{
				Debug.DrawLine(vector, shootPoint, Color.blue, 1f);
			}
		}
		else
		{
			GClass810.DebugPoint(pointToTest, Color.red, 0.5f, 1f, true);
		}
		navMeshPoint = Vector3.zero;
		return false;
	}

	// Token: 0x0400164F RID: 5711
	[NonSerialized]
	public float Float_0 = 60f;

	// Token: 0x04001650 RID: 5712
	[NonSerialized]
	public float Float_1 = 8f;

	// Token: 0x04001651 RID: 5713
	[NonSerialized]
	public float Float_2;

	// Token: 0x04001652 RID: 5714
	[NonSerialized]
	public float Float_3 = 40f;

	// Token: 0x04001653 RID: 5715
	[NonSerialized]
	public float Float_4;

	// Token: 0x04001654 RID: 5716
	[NonSerialized]
	public Vector3 Vector3_0 = new Vector3(1f, 0f, 0f);

	// Token: 0x04001655 RID: 5717
	[NonSerialized]
	public List<Vector3> List_0 = new List<Vector3>();

	// Token: 0x04001656 RID: 5718
	[NonSerialized]
	public float Float_5;

	// Token: 0x04001657 RID: 5719
	[NonSerialized]
	public EShootPositionType EshootPositionType_0;

	// Token: 0x04001658 RID: 5720
	[NonSerialized]
	public Vector3 Vector3_1;

	// Token: 0x04001659 RID: 5721
	[CompilerGenerated]
	[NonSerialized]
	public Vector3? Nullable_0;

	// Token: 0x0400165A RID: 5722
	[CompilerGenerated]
	[NonSerialized]
	public ShootPointClass ShootPointClass;
}
