using System;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x02000138 RID: 312
public class GClass179 : GClass178
{
	// Token: 0x06000866 RID: 2150 RVA: 0x0017AEB0 File Offset: 0x001790B0
	public GClass179(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x06000867 RID: 2151 RVA: 0x00287B54 File Offset: 0x00285D54
	public override Vector3? GetTarget()
	{
		this.method_2();
		this.BotOwner_0.AimingManager.CurrentAiming.DebugDraw();
		if (this.Func_0 != null)
		{
			return new Vector3?(this.Func_0());
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy != null && goalEnemy.CanShoot)
		{
			Vector3 partToShoot = goalEnemy.GetPartToShoot();
			return new Vector3?(partToShoot);
		}
		return this.BotOwner_0.SuppressShoot.GetPoint();
	}

	// Token: 0x06000868 RID: 2152 RVA: 0x00287BD0 File Offset: 0x00285DD0
	public override void ReadyToShoot()
	{
		float magnitude = (this.BotOwner_0.Position - this.Func_0()).magnitude;
	}

	// Token: 0x06000869 RID: 2153 RVA: 0x00287C04 File Offset: 0x00285E04
	public void method_2()
	{
		GClass179.Class112 @class = new GClass179.Class112();
		if (this.Func_0 != null)
		{
			return;
		}
		@class.obj = UnityEngine.Object.FindObjectOfType<DebugShootPractice>();
		if (@class.obj != null)
		{
			this.Func_0 = new Func<Vector3>(@class.method_0);
			return;
		}
		if (GameObject.Find("ShootPractice") != null)
		{
			GClass179.Class113 class2 = new GClass179.Class113();
			class2.tr = GameObject.Find("ShootPracticeTarget");
			this.Func_0 = new Func<Vector3>(class2.method_0);
		}
	}

	// Token: 0x04000774 RID: 1908
	[NonSerialized]
	public Func<Vector3> Func_0;

	// Token: 0x0200221B RID: 8731
	[CompilerGenerated]
	public class Class112
	{
		// Token: 0x06010D78 RID: 68984 RVA: 0x0022F193 File Offset: 0x0022D393
		public Vector3 method_0()
		{
			return this.obj.ShootPracticeTarget.position;
		}

		// Token: 0x0400CFFA RID: 53242
		public DebugShootPractice obj;
	}

	// Token: 0x0200221C RID: 8732
	[CompilerGenerated]
	public class Class113
	{
		// Token: 0x06010D7A RID: 68986 RVA: 0x0022F1AD File Offset: 0x0022D3AD
		public Vector3 method_0()
		{
			return this.tr.transform.position;
		}

		// Token: 0x0400CFFB RID: 53243
		public GameObject tr;
	}
}
