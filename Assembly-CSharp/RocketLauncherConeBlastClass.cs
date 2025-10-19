using System;
using System.Collections;
using System.Collections.Generic;
using Comfort.Common;
using EFT;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

// Token: 0x020020F8 RID: 8440
public class RocketLauncherConeBlastClass
{
	// Token: 0x060107FA RID: 67578 RVA: 0x0022BA5B File Offset: 0x00229C5B
	public RocketLauncherConeBlastClass()
	{
		this.Queue_0 = new Queue<RaycastCommand>();
	}

	// Token: 0x060107FB RID: 67579 RVA: 0x0022BA79 File Offset: 0x00229C79
	public void Initialize(GInterface508 settings, Transform smokeport, IPlayer player, Weapon weapon)
	{
		this.Ginterface508_0 = settings;
		this.Transform_0 = smokeport;
		this.Iplayer_0 = player;
		this.Weapon_0 = weapon;
	}

	// Token: 0x060107FC RID: 67580 RVA: 0x0022BA98 File Offset: 0x00229C98
	public IEnumerator ConeBlast(Coroutine coroutine)
	{
		float min = 0.01f;
		float max = 180f;
		float num = Mathf.Clamp(this.Float_0, min, max);
		int num2 = Mathf.CeilToInt(360f / num);
		int num3 = Mathf.CeilToInt(this.Ginterface508_0.BackBlastConeAngle / 5f);
		Vector3 up = this.Transform_0.up;
		Vector3 vector = Quaternion.AngleAxis(this.Ginterface508_0.BackBlastConeAngle / 2f, this.Transform_0.right) * up;
		vector.Normalize();
		Quaternion rotation = Quaternion.AngleAxis(num, this.Transform_0.up);
		Quaternion rotation2 = Quaternion.AngleAxis(5f, this.Transform_0.forward);
		Vector3 vector2 = vector;
		NativeArray<RaycastCommand> commands = new NativeArray<RaycastCommand>(num3 * num2, Allocator.TempJob, NativeArrayOptions.ClearMemory);
		NativeArray<RaycastCommand> commands2 = new NativeArray<RaycastCommand>(num3 * num2, Allocator.TempJob, NativeArrayOptions.ClearMemory);
		NativeArray<RaycastHit> results = new NativeArray<RaycastHit>(commands.Length, Allocator.TempJob, NativeArrayOptions.ClearMemory);
		NativeArray<RaycastHit> results2 = new NativeArray<RaycastHit>(commands2.Length, Allocator.TempJob, NativeArrayOptions.ClearMemory);
		int num4 = 0;
		for (int i = 0; i < num3; i++)
		{
			for (int j = 0; j < num2; j++)
			{
				vector2 = rotation * vector2;
				commands[num4] = new RaycastCommand
				{
					from = this.Transform_0.position,
					direction = vector2,
					distance = this.Ginterface508_0.BackBlastDistance,
					queryParameters = new QueryParameters
					{
						layerMask = LayerMaskClass.PlayerCollisionsMask
					}
				};
				commands2[num4] = new RaycastCommand
				{
					from = this.Transform_0.position,
					direction = vector2,
					distance = this.Ginterface508_0.BackBlastDistance,
					queryParameters = new QueryParameters
					{
						layerMask = LayerMaskClass.HitColliderMask
					}
				};
				num4++;
			}
			vector2 = rotation2 * vector2;
		}
		JobHandle jobHandle = RaycastCommand.ScheduleBatch(commands, results, 1, default(JobHandle));
		JobHandle jobHandle2 = RaycastCommand.ScheduleBatch(commands2, results2, 1, default(JobHandle));
		while (!jobHandle.IsCompleted && !jobHandle2.IsCompleted)
		{
			yield return null;
		}
		jobHandle.Complete();
		jobHandle2.Complete();
		vector2 = vector;
		num4 = 0;
		int num5 = num2 * num3;
		for (int k = 0; k < num3; k++)
		{
			for (int l = 0; l < num2; l++)
			{
				vector2 = rotation * vector2;
				if (results[num4].point != Vector3.zero)
				{
					Player player;
					BodyPartCollider bodyPartCollider;
					if (this.method_1(results[num4].collider, out player) && player.Id != this.Iplayer_0.Id && this.method_2(results2[num4].collider, out bodyPartCollider))
					{
						this.method_3(player, bodyPartCollider, this.Ginterface508_0.BackBlastDamage.Evaluate(1f - results2[num4].distance / this.Ginterface508_0.BackBlastDistance) / (float)num5);
					}
					Vector3 normalized = (results[num4].point - this.Transform_0.position).normalized;
					this.Queue_0.Enqueue(this.method_0(results[num4], normalized, LayerMaskClass.PlayerCollisionsMask));
					this.Queue_0.Enqueue(this.method_0(results[num4], normalized, LayerMaskClass.HitColliderMask));
				}
				num4++;
			}
			vector2 = rotation2 * vector2;
		}
		commands.Dispose();
		results.Dispose();
		commands2.Dispose();
		results2.Dispose();
		commands = new NativeArray<RaycastCommand>(this.Queue_0.Count, Allocator.TempJob, NativeArrayOptions.ClearMemory);
		commands2 = new NativeArray<RaycastCommand>(this.Queue_0.Count, Allocator.TempJob, NativeArrayOptions.ClearMemory);
		results = new NativeArray<RaycastHit>(commands.Length, Allocator.TempJob, NativeArrayOptions.ClearMemory);
		results2 = new NativeArray<RaycastHit>(commands2.Length, Allocator.TempJob, NativeArrayOptions.ClearMemory);
		for (int m = 0; m < this.Queue_0.Count / 2; m++)
		{
			commands[m] = this.Queue_0.Dequeue();
			commands2[m] = this.Queue_0.Dequeue();
		}
		jobHandle = RaycastCommand.ScheduleBatch(commands, results, 1, default(JobHandle));
		jobHandle2 = RaycastCommand.ScheduleBatch(commands2, results2, 1, default(JobHandle));
		while (!jobHandle.IsCompleted && !jobHandle2.IsCompleted)
		{
			yield return null;
		}
		jobHandle.Complete();
		jobHandle2.Complete();
		for (int n = 0; n < results.Length; n++)
		{
			Player player3;
			BodyPartCollider bodyPartCollider3;
			if (results2[n].point != Vector3.zero && results[n].point == Vector3.zero)
			{
				BodyPartCollider bodyPartCollider2;
				if (this.method_2(results2[n].collider, out bodyPartCollider2))
				{
					Player player2 = bodyPartCollider2.Player as Player;
					if (player2 != null)
					{
						this.method_3(player2, bodyPartCollider2, this.Ginterface508_0.BackBlastDamage.Evaluate(results2[n].distance / this.Ginterface508_0.BackBlastDistance / (float)num5));
					}
				}
			}
			else if (this.method_1(results[n].collider, out player3) && this.method_2(results2[n].collider, out bodyPartCollider3))
			{
				this.method_3(player3, bodyPartCollider3, this.Ginterface508_0.BackBlastDamage.Evaluate(results2[n].distance / this.Ginterface508_0.BackBlastDistance / (float)num5));
			}
		}
		commands.Dispose();
		results.Dispose();
		commands2.Dispose();
		results2.Dispose();
		yield break;
	}

	// Token: 0x060107FD RID: 67581 RVA: 0x0062EF40 File Offset: 0x0062D140
	public RaycastCommand method_0(RaycastHit hit, Vector3 directionIn, LayerMask mask)
	{
		return new RaycastCommand
		{
			from = hit.point,
			direction = Vector3.Reflect(directionIn, hit.normal).normalized,
			distance = this.Ginterface508_0.BackBlastDistance - hit.distance,
			queryParameters = new QueryParameters
			{
				layerMask = mask
			}
		};
	}

	// Token: 0x060107FE RID: 67582 RVA: 0x0022BAAE File Offset: 0x00229CAE
	public bool method_1(Collider collider, out Player player)
	{
		player = Singleton<GameWorld>.Instance.GetPlayerByCollider(collider);
		return player != null;
	}

	// Token: 0x060107FF RID: 67583 RVA: 0x0022BAC5 File Offset: 0x00229CC5
	public bool method_2(Collider collider, out BodyPartCollider bodyPartCollider)
	{
		bodyPartCollider = null;
		return !(collider == null) && collider.TryGetComponent<BodyPartCollider>(out bodyPartCollider);
	}

	// Token: 0x06010800 RID: 67584 RVA: 0x0062EFB8 File Offset: 0x0062D1B8
	public bool method_3(Player player, BodyPartCollider bodyPartCollider, float damageValue)
	{
		if (player == null)
		{
			return false;
		}
		if (player.HealthController == null)
		{
			return false;
		}
		if (!player.HealthController.IsAlive)
		{
			return false;
		}
		IPlayerOwner everExistedBridgeByProfileID = Singleton<GameWorld>.Instance.GetEverExistedBridgeByProfileID(this.Iplayer_0.ProfileId);
		IPlayerOwner everExistedBridgeByProfileID2 = Singleton<GameWorld>.Instance.GetEverExistedBridgeByProfileID(player.ProfileId);
		ArmorPlateCollider armorPlateCollider = bodyPartCollider as ArmorPlateCollider;
		EArmorPlateCollider armorPlateCollider2 = (armorPlateCollider == null) ? ((EArmorPlateCollider)0) : armorPlateCollider.ArmorPlateColliderType;
		DamageInfoStruct damageInfoStruct = new DamageInfoStruct
		{
			DamageType = EDamageType.HotGases,
			Damage = damageValue,
			HitCollider = bodyPartCollider.Collider,
			Player = everExistedBridgeByProfileID,
			BodyPartColliderType = bodyPartCollider.BodyPartColliderType,
			Weapon = this.Weapon_0
		};
		everExistedBridgeByProfileID2.ApplyShot(damageInfoStruct, bodyPartCollider.BodyPartType, bodyPartCollider.BodyPartColliderType, armorPlateCollider2, ShotIdStruct.EMPTY_SHOT_ID);
		ActiveHealthController activeHealthController = player.ActiveHealthController;
		if (activeHealthController != null)
		{
			activeHealthController.ApplyDamage(bodyPartCollider.BodyPartType, damageInfoStruct.Damage, damageInfoStruct);
		}
		return true;
	}

	// Token: 0x06010801 RID: 67585 RVA: 0x0022BADC File Offset: 0x00229CDC
	public void Dispose()
	{
	}

	// Token: 0x0400CB3E RID: 52030
	[NonSerialized]
	public IPlayer Iplayer_0;

	// Token: 0x0400CB3F RID: 52031
	[NonSerialized]
	public GInterface508 Ginterface508_0;

	// Token: 0x0400CB40 RID: 52032
	[NonSerialized]
	public Transform Transform_0;

	// Token: 0x0400CB41 RID: 52033
	[NonSerialized]
	public float Float_0 = 30f;

	// Token: 0x0400CB42 RID: 52034
	[NonSerialized]
	public Weapon Weapon_0;

	// Token: 0x0400CB43 RID: 52035
	[NonSerialized]
	public Queue<RaycastCommand> Queue_0;
}
