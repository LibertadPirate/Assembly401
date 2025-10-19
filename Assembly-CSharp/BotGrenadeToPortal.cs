using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT;
using UnityEngine;

// Token: 0x02000298 RID: 664
public class BotGrenadeToPortal : GClass429
{
	// Token: 0x0600120A RID: 4618 RVA: 0x00181BB5 File Offset: 0x0017FDB5
	public BotGrenadeToPortal(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x0600120B RID: 4619 RVA: 0x00181BC9 File Offset: 0x0017FDC9
	public void ManualUpdate()
	{
		if (this.NextCheck > Time.time)
		{
			return;
		}
		this.NextCheck = Time.time + 3f;
		this.method_0();
	}

	// Token: 0x0600120C RID: 4620 RVA: 0x002B04C0 File Offset: 0x002AE6C0
	public void method_0()
	{
		EnemyInfo enemyInfo = this.BotOwner_0.Memory.GoalEnemy;
		if (enemyInfo == null && this.BotOwner_0.Memory.LastEnemy != null)
		{
			enemyInfo = this.BotOwner_0.Memory.LastEnemy;
			if (Time.time - enemyInfo.GroupInfo.EnemyLastSeenTimeSense > 120f)
			{
				return;
			}
		}
		if (enemyInfo == null)
		{
			return;
		}
		if (!enemyInfo.Person.AIData.roomLogicLogic.HaveRoom())
		{
			return;
		}
		if (!this.BotOwner_0.WeaponManager.Grenades.HaveGrenade)
		{
			return;
		}
		if (this.BotOwner_0.HasPathAndNotComplete && this.BotOwner_0.Mover.Sprinting)
		{
			return;
		}
		List<ISpatialPortal> portals = enemyInfo.Person.AIData.roomLogicLogic.GetPortals();
		if (portals.Count <= 0)
		{
			return;
		}
		float num = float.MaxValue;
		ISpatialPortal spatialPortal = null;
		foreach (ISpatialPortal spatialPortal2 in portals)
		{
			if (spatialPortal2.IsOpen())
			{
				float sqrMagnitude = (spatialPortal2.Center() - this.BotOwner_0.Position).sqrMagnitude;
				if (sqrMagnitude < num)
				{
					num = sqrMagnitude;
					spatialPortal = spatialPortal2;
				}
			}
		}
		if (spatialPortal == null)
		{
			return;
		}
		if (num > 2500f)
		{
			return;
		}
		if ((spatialPortal.Center() - enemyInfo.CurrPosition).sqrMagnitude > 100f)
		{
			return;
		}
		AIGreanageThrowData throwData;
		GClass601 gclass;
		if (this.method_1(spatialPortal, out throwData) && this.BotOwner_0.BotsGroup.RequestsController.TryActivateThrowGrenadeRequest(this.BotOwner_0, throwData, out gclass))
		{
			this.NextCheck = Time.time + 25f;
			return;
		}
	}

	// Token: 0x0600120D RID: 4621 RVA: 0x002B067C File Offset: 0x002AE87C
	public bool method_1(ISpatialPortal portal, out AIGreanageThrowData aiGreanageThrowData)
	{
		if (!portal.IsOpen())
		{
			aiGreanageThrowData = null;
			return false;
		}
		Vector3 placeToThrow = portal.Center();
		this.IndexAng++;
		if (this.IndexAng >= BotGrenadeToPortal.ListOfPossibleAng.Count)
		{
			this.IndexAng = 0;
		}
		List<AIGreandeAng> angsToTest = BotGrenadeToPortal.ListOfPossibleAng[this.IndexAng];
		AIGreanageThrowData throwTraectory = GClass601.GetThrowTraectory(placeToThrow, this.BotOwner_0, null, new Vector3?(this.BotOwner_0.Position), angsToTest);
		if (throwTraectory != null)
		{
			aiGreanageThrowData = throwTraectory;
			if (throwTraectory.CanThrow)
			{
				this.method_2(throwTraectory.Direction);
			}
			return throwTraectory.CanThrow;
		}
		aiGreanageThrowData = null;
		return false;
	}

	// Token: 0x0600120E RID: 4622 RVA: 0x002B0720 File Offset: 0x002AE920
	public void method_2(Vector3 dir)
	{
		BotGrenadeToPortal.Struct10 @struct;
		@struct.d = this.BotOwner_0.Settings.FileSettings.Grenade.GRENADE_PRECISION_PORTALS;
		Vector3 nextOffset = new Vector3(BotGrenadeToPortal.smethod_0(ref @struct), BotGrenadeToPortal.smethod_0(ref @struct), BotGrenadeToPortal.smethod_0(ref @struct));
		this.BotOwner_0.WeaponManager.Grenades.NextThrowOffset(nextOffset);
	}

	// Token: 0x06001210 RID: 4624 RVA: 0x00181BF0 File Offset: 0x0017FDF0
	[CompilerGenerated]
	public static float smethod_0(ref BotGrenadeToPortal.Struct10 struct10_0)
	{
		return GClass856.Random(-struct10_0.d, struct10_0.d);
	}

	// Token: 0x04000E2E RID: 3630
	[NonSerialized]
	public float NextCheck = Time.time;

	// Token: 0x04000E2F RID: 3631
	[NonSerialized]
	public int IndexAng;

	// Token: 0x04000E30 RID: 3632
	[NonSerialized]
	public const float MaxThrowSDist = 2500f;

	// Token: 0x04000E31 RID: 3633
	[NonSerialized]
	public const float MaxEnemyToPortalSDist = 100f;

	// Token: 0x04000E32 RID: 3634
	[NonSerialized]
	public const float PERIOD_GRENADE_TO_PORTALS = 25f;

	// Token: 0x04000E33 RID: 3635
	[NonSerialized]
	public static List<List<AIGreandeAng>> ListOfPossibleAng = new List<List<AIGreandeAng>>
	{
		new List<AIGreandeAng>
		{
			AIGreandeAng.ang5,
			AIGreandeAng.ang25
		},
		new List<AIGreandeAng>
		{
			AIGreandeAng.ang15,
			AIGreandeAng.ang35
		},
		new List<AIGreandeAng>
		{
			AIGreandeAng.ang45,
			AIGreandeAng.ang55
		}
	};

	// Token: 0x0200226F RID: 8815
	[CompilerGenerated]
	[StructLayout(LayoutKind.Auto)]
	public struct Struct10
	{
		// Token: 0x0400D0C2 RID: 53442
		public float d;
	}
}
