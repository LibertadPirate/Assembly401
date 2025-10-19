using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT;
using EFT.Ballistics;
using EFT.HealthSystem;
using EFT.Interactive;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02001110 RID: 4368
public abstract class GClass2085
{
	// Token: 0x140001DA RID: 474
	// (add) Token: 0x06008815 RID: 34837 RVA: 0x00493340 File Offset: 0x00491540
	// (remove) Token: 0x06008816 RID: 34838 RVA: 0x00493374 File Offset: 0x00491574
	public static event Action<Vector3, float> OnExplosion
	{
		[CompilerGenerated]
		add
		{
			Action<Vector3, float> action = GClass2085.action_0;
			Action<Vector3, float> action2;
			do
			{
				action2 = action;
				Action<Vector3, float> value2 = (Action<Vector3, float>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<Vector3, float>>(ref GClass2085.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<Vector3, float> action = GClass2085.action_0;
			Action<Vector3, float> action2;
			do
			{
				action2 = action;
				Action<Vector3, float> value2 = (Action<Vector3, float>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<Vector3, float>>(ref GClass2085.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x06008817 RID: 34839 RVA: 0x004933A8 File Offset: 0x004915A8
	public static void smethod_0(IReadOnlyDictionary<IPlayerOwner, GStruct230> playerAndDistances, IExplosiveItem grenadeItem, Vector3 grenadePosition, Func<DamageInfoStruct> getDamageInfo, float directionalDamageMultiplier, float directionalDamageAngle, Vector3? explosionDirection, bool deadlyMinDistance)
	{
		GClass2085.Class1387 @class = new GClass2085.Class1387();
		@class.grenadePosition = grenadePosition;
		GClass2085.HashSet_0.Clear();
		GClass2085.Dictionary_0.Clear();
		Vector3 a = new Vector3(@class.grenadePosition.x, 0f, @class.grenadePosition.z);
		@class.limbsMask = LayerMaskClass.HighPolyWithTerrainMask;
		Func<float> func = null;
		AmmoItemClass ammoItemClass = grenadeItem.CreateFragment();
		DamageInfoStruct damageInfoStruct = getDamageInfo();
		foreach (KeyValuePair<IPlayerOwner, GStruct230> keyValuePair in playerAndDistances)
		{
			IPlayerOwner playerOwner;
			GStruct230 gstruct;
			keyValuePair.Deconstruct(out playerOwner, out gstruct);
			IPlayerOwner playerOwner2 = playerOwner;
			GStruct230 gstruct2 = gstruct;
			Player alivePlayerByProfileID = Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(playerOwner2.iPlayer.ProfileId);
			bool flag = false;
			bool flag2 = false;
			float num = Mathf.InverseLerp(grenadeItem.MaxExplosionDistance * 3f, grenadeItem.MinExplosionDistance / 2f, gstruct2.Distance);
			if (playerOwner2.iPlayer.IsYourPlayer && num > 0f && alivePlayerByProfileID != null)
			{
				alivePlayerByProfileID.ProceduralWeaponAnimation.StartCoroutine(alivePlayerByProfileID.ProceduralWeaponAnimation.ForceReact.GrenadeShake_CO(num));
			}
			if (gstruct2.Distance <= grenadeItem.MaxExplosionDistance || gstruct2.Distance <= grenadeItem.Contusion.y)
			{
				GClass2085.Dictionary_1.Clear();
				GClass2085.List_0.Clear();
				GClass2085.List_0.AddRange(playerOwner2.iPlayer.PlayerBones.BodyPartColliders);
				foreach (ArmorPlateCollider armorPlateCollider in playerOwner2.iPlayer.PlayerBones.ArmorPlateColliders)
				{
					if (armorPlateCollider.gameObject.activeSelf)
					{
						GClass2085.List_0.Add(armorPlateCollider);
					}
				}
				using (List<BodyPartCollider>.Enumerator enumerator2 = GClass2085.List_0.GetEnumerator())
				{
					IL_556:
					while (enumerator2.MoveNext())
					{
						BodyPartCollider bodyPartCollider = enumerator2.Current;
						GClass2085.Class1388 class2 = new GClass2085.Class1388();
						class2.class1387_0 = @class;
						class2.hitPosition = bodyPartCollider.transform.position;
						class2.distance = Vector3.Distance(class2.hitPosition, class2.class1387_0.grenadePosition);
						class2.hit = default(RaycastHit);
						bool flag3 = false;
						int num2 = Physics.RaycastNonAlloc(class2.class1387_0.grenadePosition, class2.hitPosition - class2.class1387_0.grenadePosition, GClass2085.RaycastHit_0, class2.distance, class2.class1387_0.limbsMask, QueryTriggerInteraction.UseGlobal);
						float num3 = 0f;
						int j = 0;
						while (j < num2)
						{
							if (ammoItemClass != null)
							{
								BallisticCollider ballisticCollider;
								if (GClass2085.smethod_2(GClass2085.RaycastHit_0[j], out ballisticCollider))
								{
									if (ballisticCollider.PenetrationChance < Mathf.Epsilon | (float)ammoItemClass.PenetrationPower < ballisticCollider.PenetrationLevel)
									{
										flag3 = true;
										class2.hit = GClass2085.RaycastHit_0[j];
										break;
									}
									if (ballisticCollider.PenetrationLevel >= Mathf.Epsilon)
									{
										num3 += ballisticCollider.PenetrationLevel + 2f;
									}
								}
								j++;
								continue;
							}
							IL_2E8:
							float value = (float)ammoItemClass.PenetrationPower - num3;
							value = Mathf.Clamp(value, 0f, (float)ammoItemClass.PenetrationPower);
							float num4 = GClass2085.smethod_1(Mathf.InverseLerp(0f, (float)ammoItemClass.PenetrationPower, value));
							if (flag3)
							{
								if (bodyPartCollider.BodyPartType == EBodyPart.Chest)
								{
									class2.forwardHitPoint = class2.hit.point;
									func = new Func<float>(class2.method_0);
									goto IL_556;
								}
								goto IL_556;
							}
							else
							{
								flag2 = true;
								if (grenadeItem.GetStrength > 0f)
								{
									float num5 = (1f - grenadeItem.ArmorDistanceDistanceDamage.InverseLerp(class2.distance)) * grenadeItem.ArmorDistanceDistanceDamage.z;
									flag |= (num5 > 0f);
									if (num5 > 0f)
									{
										EArmorPlateCollider armorPlateCollider2 = (EArmorPlateCollider)0;
										ArmorPlateCollider armorPlateCollider3 = bodyPartCollider as ArmorPlateCollider;
										if (armorPlateCollider3 != null)
										{
											armorPlateCollider2 = armorPlateCollider3.ArmorPlateColliderType;
										}
										ExplosiveHitArmorColliderStruct key = new ExplosiveHitArmorColliderStruct(bodyPartCollider.BodyPartColliderType, armorPlateCollider2);
										GClass2085.Dictionary_0[key] = num5;
									}
									Vector3 b = new Vector3(playerOwner2.iPlayer.Transform.position.x, 0f, playerOwner2.iPlayer.Transform.position.z);
									damageInfoStruct.HitPoint = class2.hitPosition;
									damageInfoStruct.HitNormal = a - b;
									if (!deadlyMinDistance)
									{
										damageInfoStruct.Damage = Mathf.InverseLerp(grenadeItem.MaxExplosionDistance, grenadeItem.MinExplosionDistance, class2.distance) * grenadeItem.GetStrength;
									}
									else
									{
										damageInfoStruct.Damage = 100f;
									}
									if (explosionDirection != null && directionalDamageMultiplier > Mathf.Epsilon && directionalDamageAngle > Mathf.Epsilon)
									{
										Vector3 from = (-gstruct2.DirectionToEmitter).WithY(0f);
										Vector3 to = explosionDirection.Value.WithY(0f);
										if (Vector3.Angle(from, to) < directionalDamageAngle)
										{
											damageInfoStruct.Damage *= directionalDamageMultiplier;
										}
									}
									damageInfoStruct.HitCollider = bodyPartCollider.Collider;
									damageInfoStruct.HittedBallisticCollider = bodyPartCollider;
									damageInfoStruct.Damage *= num4;
									damageInfoStruct.ArmorDamage *= num4;
									ValueTuple<BodyPartCollider, DamageInfoStruct> valueTuple;
									if (!GClass2085.Dictionary_1.TryGetValue(bodyPartCollider.BodyPartType, out valueTuple) || valueTuple.Item2.Damage < damageInfoStruct.Damage)
									{
										GClass2085.Dictionary_1[bodyPartCollider.BodyPartType] = new ValueTuple<BodyPartCollider, DamageInfoStruct>(bodyPartCollider, damageInfoStruct);
									}
									GClass2085.HashSet_0.Add(playerOwner2.iPlayer.ProfileId);
									goto IL_556;
								}
								goto IL_556;
							}
						}
						goto IL_2E8;
					}
				}
				foreach (ValueTuple<BodyPartCollider, DamageInfoStruct> valueTuple2 in GClass2085.Dictionary_1.Values)
				{
					BodyPartCollider item = valueTuple2.Item1;
					DamageInfoStruct item2 = valueTuple2.Item2;
					item.ApplyEnvironmentalDamage(item2);
				}
				if (flag && alivePlayerByProfileID != null)
				{
					alivePlayerByProfileID.ApplyExplosionDamageToArmor(GClass2085.Dictionary_0, damageInfoStruct);
				}
				if (flag2 || func != null)
				{
					float num6 = Mathf.InverseLerp(grenadeItem.Contusion.y, grenadeItem.Contusion.x, gstruct2.Distance) * grenadeItem.Contusion.z;
					if (num6 > 2f)
					{
						float num7 = 1f;
						if (!flag2)
						{
							float t = func();
							num7 = Singleton<BackendConfigSettingsClass>.Instance.WallContusionAbsorption.InverseLerp(t);
						}
						num6 *= num7;
						if (num6 > 2f && (playerOwner2.AIData == null || !playerOwner2.AIData.IsAI) && alivePlayerByProfileID != null)
						{
							ActiveHealthController activeHealthController = alivePlayerByProfileID.ActiveHealthController;
							if (activeHealthController != null)
							{
								activeHealthController.DoContusion(num6, 1f);
							}
						}
					}
				}
				GClass2085.Dictionary_0.Clear();
			}
		}
		GClass2085.Dictionary_2.Clear();
		GClass2085.HashSet_0.Clear();
	}

	// Token: 0x06008818 RID: 34840 RVA: 0x001D29B6 File Offset: 0x001D0BB6
	public static float smethod_1(float p)
	{
		return 1f - Mathf.Sqrt(1f - p * p);
	}

	// Token: 0x06008819 RID: 34841 RVA: 0x00493AC8 File Offset: 0x00491CC8
	public static bool smethod_2(RaycastHit hit, out BallisticCollider ballisticCollider)
	{
		ballisticCollider = null;
		return !(hit.collider == null) && (hit.collider.TryGetComponent<BallisticCollider>(out ballisticCollider) || (!(hit.collider.transform.parent == null) && hit.collider.transform.parent.TryGetComponent<BallisticCollider>(out ballisticCollider)));
	}

	// Token: 0x0600881A RID: 34842 RVA: 0x00493B34 File Offset: 0x00491D34
	public static void Explosion(this IExplosiveItem grenadeItem, Vector3 explosionPosition, [CanBeNull] string playerProfileIDWhoThrew, ISharedBallisticsCalculator ballisticsCalculator, [CanBeNull] Item originalWeaponItem, Func<DamageInfoStruct> getDamageInfo, float directionalDamageMultiplier, float directionalDamageAngle, [CanBeNull] Vector3? explosionDirection, bool deadlyMinDistance)
	{
		if (grenadeItem.IsDummy)
		{
			return;
		}
		GClass2085.Dictionary_2.Clear();
		float radius = Mathf.Max(new float[]
		{
			grenadeItem.MaxExplosionDistance * 2f,
			grenadeItem.Blindness.y,
			grenadeItem.Contusion.y
		});
		int num = Physics.OverlapSphereNonAlloc(explosionPosition, radius, GClass2085.Collider_0, LayerMaskClass.GrenadeAffectedMask);
		GameWorld instance = Singleton<GameWorld>.Instance;
		int i = 0;
		while (i < num)
		{
			Collider collider = GClass2085.Collider_0[i];
			IPlayerOwner alivePlayerBridgeByCollider = instance.GetAlivePlayerBridgeByCollider(collider);
			if (alivePlayerBridgeByCollider == null || !alivePlayerBridgeByCollider.IsAI)
			{
				goto IL_EE;
			}
			IAIData aidata = alivePlayerBridgeByCollider.AIData;
			bool flag;
			if (aidata == null)
			{
				flag = (null != null);
			}
			else
			{
				BotOwner botOwner = aidata.BotOwner;
				if (botOwner == null)
				{
					flag = (null != null);
				}
				else
				{
					BotDifficultySettingsClass settings = botOwner.Settings;
					if (settings == null)
					{
						flag = (null != null);
					}
					else
					{
						BotSettingsComponents fileSettings = settings.FileSettings;
						flag = (((fileSettings != null) ? fileSettings.Mind : null) != null);
					}
				}
			}
			if (!flag || !alivePlayerBridgeByCollider.AIData.BotOwner.Settings.FileSettings.Mind.GRENADE_DAMAGE_IGNORE)
			{
				goto IL_EE;
			}
			IL_208:
			i++;
			continue;
			IL_EE:
			if (alivePlayerBridgeByCollider != null)
			{
				Dictionary<IPlayerOwner, GStruct230> dictionary_ = GClass2085.Dictionary_2;
				IPlayerOwner key = alivePlayerBridgeByCollider;
				GStruct230 gstruct = new GStruct230
				{
					Distance = Vector3.Distance(alivePlayerBridgeByCollider.iPlayer.Position, explosionPosition),
					DirectionToEmitter = (explosionPosition - alivePlayerBridgeByCollider.iPlayer.PlayerBones.Head.position).normalized,
					TryToApplyStun = true,
					TryToApplyBurnEyes = true
				};
				dictionary_.Add(key, gstruct);
				goto IL_208;
			}
			if (grenadeItem.MaxExplosionDistance <= 0f)
			{
				goto IL_208;
			}
			LampController component = collider.gameObject.GetComponent<LampController>();
			if (component != null)
			{
				component.TryToBlowUp(grenadeItem, explosionPosition);
				goto IL_208;
			}
			Transform parent = collider.transform.parent;
			WindowBreaker windowBreaker = (parent != null) ? parent.GetComponent<WindowBreaker>() : null;
			if (windowBreaker != null)
			{
				windowBreaker.TryToBlowUp(grenadeItem, explosionPosition);
				goto IL_208;
			}
			Transform root = collider.transform.root;
			EventObject eventObject = (root != null) ? root.GetComponent<EventObject>() : null;
			if (eventObject != null)
			{
				eventObject.ExplosionCheck(grenadeItem, explosionPosition);
				goto IL_208;
			}
			goto IL_208;
		}
		int num2 = 0;
		if (GClass2085.Dictionary_2.Any<KeyValuePair<IPlayerOwner, GStruct230>>())
		{
			try
			{
				GClass2080.ApplyLightAndSoundHealthEffects(GClass2085.Dictionary_2.Keys.ToList<IPlayerOwner>(), GClass2085.Dictionary_2, explosionPosition, grenadeItem.Blindness, default(Vector3));
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
			if (grenadeItem.FragmentsCount > 0)
			{
				AmmoItemClass ammo = grenadeItem.CreateFragment();
				foreach (KeyValuePair<IPlayerOwner, GStruct230> keyValuePair in GClass2085.Dictionary_2)
				{
					GStruct230 gstruct;
					IPlayerOwner playerOwner;
					keyValuePair.Deconstruct(out playerOwner, out gstruct);
					IPlayerOwner playerOwner2 = playerOwner;
					GStruct230 gstruct2 = gstruct;
					float num3 = Mathf.Clamp((float)grenadeItem.FragmentsCount / (12.566371f * gstruct2.Distance * gstruct2.Distance) * 2f, 0f, 3f);
					while (num3 > 0.3f)
					{
						float num4 = Mathf.Clamp(num3, 0.3f, 2f);
						num3 -= num4;
						GClass2085.Int_3++;
						num2++;
						Vector3 vector = playerOwner2.iPlayer.Position + Vector3.up * 0.8f + 0.5f * Grenade.GrenadeRandoms.GetRandomDirection(GClass2085.Int_3) / num4 - explosionPosition;
						ballisticsCalculator.Shoot(ammo, explosionPosition, vector.normalized, 1, playerProfileIDWhoThrew, originalWeaponItem, 1f, 0);
					}
				}
			}
			if (grenadeItem.GetStrength > 0f || grenadeItem.Contusion.z > 0f)
			{
				GClass2085.smethod_0(GClass2085.Dictionary_2, grenadeItem, explosionPosition, getDamageInfo, directionalDamageMultiplier, directionalDamageAngle, explosionDirection, deadlyMinDistance);
			}
		}
		Array.Clear(GClass2085.Collider_0, 0, num);
		if (grenadeItem.FragmentsCount > 0)
		{
			RaycastHit raycastHit;
			bool skyExpl;
			bool groundExpl = !(skyExpl = !Physics.Raycast(explosionPosition, Vector3.down, out raycastHit, 4f, LayerMaskClass.TerrainLowPoly)) && raycastHit.distance < 0.3f;
			StaticManager.Instance.StartCoroutine(GClass2085.smethod_3(groundExpl, skyExpl, Mathf.Min(30, grenadeItem.FragmentsCount) - num2, ballisticsCalculator, grenadeItem, explosionPosition, playerProfileIDWhoThrew, originalWeaponItem));
		}
		Action<Vector3, float> action = GClass2085.action_0;
		if (action == null)
		{
			return;
		}
		action(explosionPosition, grenadeItem.MaxExplosionDistance);
	}

	// Token: 0x0600881B RID: 34843 RVA: 0x00493FC4 File Offset: 0x004921C4
	public static IEnumerator smethod_3(bool groundExpl, bool skyExpl, int fragmentsCount, ISharedBallisticsCalculator calculator, IExplosiveItem grenadeItem, Vector3 grenadePosition, [CanBeNull] string playerProfileID, [CanBeNull] Item originalWeaponItem)
	{
		GClass2085.Class1389 @class = new GClass2085.Class1389(0);
		@class.groundExpl = groundExpl;
		@class.skyExpl = skyExpl;
		@class.fragmentsCount = fragmentsCount;
		@class.calculator = calculator;
		@class.grenadeItem = grenadeItem;
		@class.grenadePosition = grenadePosition;
		@class.playerProfileID = playerProfileID;
		@class.originalWeaponItem = originalWeaponItem;
		return @class;
	}

	// Token: 0x04007157 RID: 29015
	[CompilerGenerated]
	private static Action<Vector3, float> action_0;

	// Token: 0x04007158 RID: 29016
	[NonSerialized]
	public const int Int_0 = 10;

	// Token: 0x04007159 RID: 29017
	[NonSerialized]
	public const int Int_1 = 30;

	// Token: 0x0400715A RID: 29018
	[NonSerialized]
	public const int Int_2 = 8;

	// Token: 0x0400715B RID: 29019
	[NonSerialized]
	public static int Int_3;

	// Token: 0x0400715C RID: 29020
	[NonSerialized]
	public static Dictionary<ExplosiveHitArmorColliderStruct, float> Dictionary_0 = new Dictionary<ExplosiveHitArmorColliderStruct, float>(50);

	// Token: 0x0400715D RID: 29021
	[NonSerialized]
	public static Collider[] Collider_0 = new Collider[512];

	// Token: 0x0400715E RID: 29022
	[NonSerialized]
	public static List<BodyPartCollider> List_0 = new List<BodyPartCollider>();

	// Token: 0x0400715F RID: 29023
	[NonSerialized]
	public static HashSet<string> HashSet_0 = new HashSet<string>();

	// Token: 0x04007160 RID: 29024
	[NonSerialized]
	public static RaycastHit[] RaycastHit_0 = new RaycastHit[32];

	// Token: 0x04007161 RID: 29025
	[TupleElementNames(new string[]
	{
		"limb",
		"damageInfo"
	})]
	[NonSerialized]
	public static Dictionary<EBodyPart, ValueTuple<BodyPartCollider, DamageInfoStruct>> Dictionary_1 = new Dictionary<EBodyPart, ValueTuple<BodyPartCollider, DamageInfoStruct>>();

	// Token: 0x04007162 RID: 29026
	[NonSerialized]
	public static Dictionary<IPlayerOwner, GStruct230> Dictionary_2 = new Dictionary<IPlayerOwner, GStruct230>(8);

	// Token: 0x02002A0D RID: 10765
	[CompilerGenerated]
	public class Class1387
	{
		// Token: 0x0400EF69 RID: 61289
		public Vector3 grenadePosition;

		// Token: 0x0400EF6A RID: 61290
		public LayerMask limbsMask;
	}

	// Token: 0x02002A0E RID: 10766
	[CompilerGenerated]
	public class Class1388
	{
		// Token: 0x0601287D RID: 75901 RVA: 0x00689D74 File Offset: 0x00687F74
		public float method_0()
		{
			Physics.Raycast(this.hitPosition, this.class1387_0.grenadePosition - this.hitPosition, out this.hit, this.distance, this.class1387_0.limbsMask, QueryTriggerInteraction.UseGlobal);
			return Vector3.Distance(this.forwardHitPoint, this.hit.point);
		}

		// Token: 0x0400EF6B RID: 61291
		public Vector3 hitPosition;

		// Token: 0x0400EF6C RID: 61292
		public RaycastHit hit;

		// Token: 0x0400EF6D RID: 61293
		public float distance;

		// Token: 0x0400EF6E RID: 61294
		public Vector3 forwardHitPoint;

		// Token: 0x0400EF6F RID: 61295
		public GClass2085.Class1387 class1387_0;
	}
}
