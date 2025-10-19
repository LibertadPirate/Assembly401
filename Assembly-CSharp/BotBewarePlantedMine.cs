using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT;
using EFT.SynchronizableObjects;
using UnityEngine;

// Token: 0x0200024A RID: 586
public class BotBewarePlantedMine : GClass429
{
	// Token: 0x1700038E RID: 910
	// (get) Token: 0x06000E70 RID: 3696 RVA: 0x0017F5C1 File Offset: 0x0017D7C1
	public PlantedMineAIInfo DeactivatingPlace
	{
		get
		{
			return this.Deactivating;
		}
	}

	// Token: 0x06000E71 RID: 3697 RVA: 0x0017F5C9 File Offset: 0x0017D7C9
	public BotBewarePlantedMine(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x06000E72 RID: 3698 RVA: 0x0017F5DD File Offset: 0x0017D7DD
	public void Activate()
	{
		this.BotOwner_0.VoxelesPersonalData.OnVoxelChange += this.method_1;
	}

	// Token: 0x06000E73 RID: 3699 RVA: 0x002A1CAC File Offset: 0x0029FEAC
	public void SetMineToDeactivate(PlantedMineAIInfo toDeactivate)
	{
		if (this.Deactivating == toDeactivate)
		{
			return;
		}
		if (this.Deactivating != null)
		{
			this.Deactivating.OnDisposed -= this.method_0;
		}
		this.Deactivating = toDeactivate;
		if (this.Deactivating != null)
		{
			this.Deactivating.SetDeactivate(this.BotOwner_0.Id);
			this.Deactivating.OnDisposed += this.method_0;
		}
		this.NextChance = GClass856.IsTrue100(this.BotOwner_0.Settings.FileSettings.Mind.CHACE_TO_DEACTIVATE);
	}

	// Token: 0x06000E74 RID: 3700 RVA: 0x0017F5FB File Offset: 0x0017D7FB
	public void method_0(PlantedMineAIInfo obj)
	{
		this.SetMineToDeactivate(null);
	}

	// Token: 0x06000E75 RID: 3701 RVA: 0x0017F604 File Offset: 0x0017D804
	public void method_1(NavGraphVoxelSimple obj)
	{
		this.NextCheck = Time.time + 0.3f;
	}

	// Token: 0x06000E76 RID: 3702 RVA: 0x002A1D44 File Offset: 0x0029FF44
	public void Dispose()
	{
		if (this.Deactivating != null)
		{
			this.Deactivating.OnDisposed -= this.method_0;
		}
		this.BotOwner_0.VoxelesPersonalData.OnVoxelChange -= this.method_1;
		this.SetMineToDeactivate(null);
	}

	// Token: 0x06000E77 RID: 3703 RVA: 0x002A1D94 File Offset: 0x0029FF94
	public void Update()
	{
		if (this.NextCheck > Time.time)
		{
			return;
		}
		List<PlantedMineAIInfo> nearestMines = this.BotOwner_0.VoxelesPersonalData.CurVoxel.GetNearestMines();
		if (nearestMines.Count == 0)
		{
			return;
		}
		if (!this.BotOwner_0.HasPathAndNotComplete)
		{
			this.NextCheck = Time.time + 0.5f;
			return;
		}
		if (GClass856.IsTrue100(this.BotOwner_0.Settings.FileSettings.Mind.CHANCE_TO_IGNORE_TRIPWIRE))
		{
			return;
		}
		float num = float.MaxValue;
		float num2 = float.MinValue;
		PlantedMineAIInfo plantedMineAIInfo = null;
		PlantedMineAIInfo plantedMineAIInfo2 = null;
		List<Vector3> list = new List<Vector3>();
		foreach (PlantedMineAIInfo plantedMineAIInfo3 in nearestMines)
		{
			Vector3 vector = plantedMineAIInfo3.Pos - this.BotOwner_0.Position;
			if (Vector3.Dot(vector, this.BotOwner_0.LookDirection) >= 0f && Mathf.Abs(vector.y) <= 1f)
			{
				float sqrMagnitude = vector.sqrMagnitude;
				if (sqrMagnitude < num)
				{
					num = sqrMagnitude;
					plantedMineAIInfo = plantedMineAIInfo3;
				}
				if (sqrMagnitude > num2)
				{
					num2 = sqrMagnitude;
					plantedMineAIInfo2 = plantedMineAIInfo3;
				}
				list.Add(plantedMineAIInfo3.Pos);
			}
		}
		if (plantedMineAIInfo == null)
		{
			return;
		}
		Vector3 vector2 = (plantedMineAIInfo.Pos + plantedMineAIInfo2.Pos) * 0.5f;
		GClass369.DebugDrawArc(this.BotOwner_0.Position, vector2, 2f, 4f, Color.cyan);
		BotCurrentPathAbstractClass botCurrentPathAbstractClass;
		if (this.BotOwner_0.Mover.TryRelacePathAround(vector2, list, out botCurrentPathAbstractClass))
		{
			this.NextCheck = Time.time + 4f;
			return;
		}
		if (plantedMineAIInfo.CanTakeToDeactivate(this.BotOwner_0.Id) && this.BotOwner_0.Mover.IsPointOnCurrentWay(plantedMineAIInfo.Pos, 2.5f))
		{
			this.BotOwner_0.BewarePlantedMine.SetMineToDeactivate(plantedMineAIInfo);
		}
		this.NextCheck = Time.time + 2f;
	}

	// Token: 0x06000E78 RID: 3704 RVA: 0x002A1F9C File Offset: 0x002A019C
	public bool CanDeactivate()
	{
		if (this.Deactivating == null)
		{
			return false;
		}
		if (this.BotOwner_0.Memory.HaveEnemy && Time.time - this.BotOwner_0.Memory.GoalEnemy.PersonalLastSeenTime < this.POSSIBLE_TIME_ENEMY_TO_DEAC)
		{
			return false;
		}
		if (!this.Deactivating.IsActive)
		{
			this.Deactivating = null;
			return false;
		}
		if (!this.Deactivating.CanTakeToDeactivate(this.BotOwner_0.Id))
		{
			this.Deactivating = null;
			return false;
		}
		if (this.DistCheck < Time.time)
		{
			this.DistCheck = Time.time + 3f;
			float sqrMagnitude = (this.Deactivating.Pos - this.BotOwner_0.Position).sqrMagnitude;
			this.LastDistCheck = (sqrMagnitude < 625f);
		}
		return this.LastDistCheck;
	}

	// Token: 0x06000E79 RID: 3705 RVA: 0x002A2078 File Offset: 0x002A0278
	public void DoDeactivateCurrent()
	{
		if (this.IsAtProcessDeactivating)
		{
			if (this.DeativateFinish < Time.time)
			{
				this.IsAtProcessDeactivating = false;
				GameWorld instance = Singleton<GameWorld>.Instance;
				if (instance != null && this.NextChance && this.Deactivating.MineObject.TripwireState == ETripwireState.Wait)
				{
					instance.DeActivateTripwire(this.Deactivating.MineObject);
				}
				Singleton<BotEventHandler>.Instance.DeactivateTripwire(this.Deactivating.MineObject);
				return;
			}
		}
		else
		{
			this.IsAtProcessDeactivating = true;
			this.DeativateFinish = Time.time + 5f;
		}
	}

	// Token: 0x04000C55 RID: 3157
	[NonSerialized]
	public float NextCheck;

	// Token: 0x04000C56 RID: 3158
	[NonSerialized]
	public PlantedMineAIInfo Deactivating;

	// Token: 0x04000C57 RID: 3159
	[NonSerialized]
	public bool NextChance;

	// Token: 0x04000C58 RID: 3160
	[NonSerialized]
	public bool IsAtProcessDeactivating;

	// Token: 0x04000C59 RID: 3161
	[NonSerialized]
	public float DeativateFinish;

	// Token: 0x04000C5A RID: 3162
	[NonSerialized]
	public float DistCheck;

	// Token: 0x04000C5B RID: 3163
	[NonSerialized]
	public bool LastDistCheck;

	// Token: 0x04000C5C RID: 3164
	[NonSerialized]
	public float POSSIBLE_TIME_ENEMY_TO_DEAC = 20f;

	// Token: 0x04000C5D RID: 3165
	[NonSerialized]
	public const float SDITS_TO_WORK_WITH = 625f;
}
