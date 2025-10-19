using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT;
using EFT.AssetsManager;
using EFT.HealthSystem;
using EFT.Interactive;
using EFT.InventoryLogic;
using EFT.NextObservedPlayer;
using Systems.Effects;
using UnityEngine;

// Token: 0x02000794 RID: 1940
public class GClass921 : IHealthController, GInterface381
{
	// Token: 0x06004046 RID: 16454 RVA: 0x001A2805 File Offset: 0x001A0A05
	public GClass921(ObservedPlayerView player)
	{
		this.ObservedPlayerView_0 = player;
	}

	// Token: 0x17000A09 RID: 2569
	// (get) Token: 0x06004047 RID: 16455 RVA: 0x001A2826 File Offset: 0x001A0A26
	// (set) Token: 0x06004048 RID: 16456 RVA: 0x001A282E File Offset: 0x001A0A2E
	public bool IsAlive { get; set; } = true;

	// Token: 0x17000A0A RID: 2570
	// (get) Token: 0x06004049 RID: 16457 RVA: 0x001A2837 File Offset: 0x001A0A37
	public ObservedCorpse PlayerCorpse
	{
		get
		{
			return this.ObservedCorpse_0;
		}
	}

	// Token: 0x140000CC RID: 204
	// (add) Token: 0x0600404A RID: 16458 RVA: 0x0036CD9C File Offset: 0x0036AF9C
	// (remove) Token: 0x0600404B RID: 16459 RVA: 0x0036CDD4 File Offset: 0x0036AFD4
	public event Action<EPhysicalCondition, EPhysicalCondition> OnPhysicalConditionChanged
	{
		[CompilerGenerated]
		add
		{
			Action<EPhysicalCondition, EPhysicalCondition> action = this.action_0;
			Action<EPhysicalCondition, EPhysicalCondition> action2;
			do
			{
				action2 = action;
				Action<EPhysicalCondition, EPhysicalCondition> value2 = (Action<EPhysicalCondition, EPhysicalCondition>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<EPhysicalCondition, EPhysicalCondition>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<EPhysicalCondition, EPhysicalCondition> action = this.action_0;
			Action<EPhysicalCondition, EPhysicalCondition> action2;
			do
			{
				action2 = action;
				Action<EPhysicalCondition, EPhysicalCondition> value2 = (Action<EPhysicalCondition, EPhysicalCondition>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<EPhysicalCondition, EPhysicalCondition>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x0600404C RID: 16460 RVA: 0x001A283F File Offset: 0x001A0A3F
	public bool PhysicalConditionContainsAny(EPhysicalCondition c)
	{
		return (this.EphysicalCondition_0 & c) > EPhysicalCondition.None;
	}

	// Token: 0x0600404D RID: 16461 RVA: 0x001A284C File Offset: 0x001A0A4C
	public bool PhysicalConditionIs(EPhysicalCondition c)
	{
		return (this.EphysicalCondition_0 & c) == c;
	}

	// Token: 0x0600404E RID: 16462 RVA: 0x001A2859 File Offset: 0x001A0A59
	public void method_0(EPhysicalCondition c)
	{
		this.EphysicalCondition_0 = c;
	}

	// Token: 0x0600404F RID: 16463 RVA: 0x001A2862 File Offset: 0x001A0A62
	public bool HaveMedEffectWithID(string ID)
	{
		return this.HashSet_0.Contains(ID);
	}

	// Token: 0x06004050 RID: 16464 RVA: 0x001A2870 File Offset: 0x001A0A70
	public void Apply(GStruct342 model)
	{
		this.method_0(model.PhysicalCondition);
	}

	// Token: 0x06004051 RID: 16465 RVA: 0x0036CE0C File Offset: 0x0036B00C
	public void Execute(ICommandMessage command)
	{
		CommandMessageType type = command.Type;
		switch (type)
		{
		case CommandMessageType.Temperature:
			this.method_3(command as GClass2843);
			return;
		case CommandMessageType.HealthStatus:
			this.method_5(command as GClass2816);
			return;
		case CommandMessageType.MedEffectStatus:
			this.method_2(command as GClass2822);
			return;
		default:
			if (type == CommandMessageType.EffectOnPlayer)
			{
				this.method_4(command as GClass2810);
				return;
			}
			if (type != CommandMessageType.EquipChanged)
			{
				return;
			}
			this.method_1(command as GClass2803);
			return;
		}
	}

	// Token: 0x06004052 RID: 16466 RVA: 0x0036CE80 File Offset: 0x0036B080
	public void method_1(GClass2803 command)
	{
		if (command.Item == null && !(this.ObservedCorpse_0 == null) && this.ObservedCorpse_0.ItemInHands != null && this.ObservedCorpse_0.ItemInHands.Value != null)
		{
			if (command.ItemId == this.ObservedCorpse_0.ItemInHands.Value.Id)
			{
				this.ObservedCorpse_0.ClearWeaponInHands();
			}
			return;
		}
	}

	// Token: 0x06004053 RID: 16467 RVA: 0x001A287E File Offset: 0x001A0A7E
	public void method_2(GClass2822 medEffectStatusCommandMessage)
	{
		if (medEffectStatusCommandMessage.EffectAdded)
		{
			this.HashSet_0.Add(medEffectStatusCommandMessage.EffectID);
			return;
		}
		this.HashSet_0.Remove(medEffectStatusCommandMessage.EffectID);
	}

	// Token: 0x06004054 RID: 16468 RVA: 0x001A28AD File Offset: 0x001A0AAD
	public void method_3(GClass2843 temperatureCommandMessage)
	{
		this.ObservedPlayerView_0.PlayerBody.SetTemperatureForBody(temperatureCommandMessage.Temperature);
	}

	// Token: 0x06004055 RID: 16469 RVA: 0x0036CEF8 File Offset: 0x0036B0F8
	public void method_4(GClass2810 effectOnPlayerStatusCommandMessage)
	{
		if (effectOnPlayerStatusCommandMessage.ChangedEffectType == GClass2810.EHealthEffectType.HeavyBleeding && Singleton<Effects>.Instantiated)
		{
			if (effectOnPlayerStatusCommandMessage.IsActive)
			{
				Singleton<Effects>.Instance.EffectsCommutator.StartBleedingForPlayer(this.ObservedPlayerView_0);
				return;
			}
			Singleton<Effects>.Instance.EffectsCommutator.StopBleedingForPlayer(this.ObservedPlayerView_0);
		}
	}

	// Token: 0x06004056 RID: 16470 RVA: 0x001A28C5 File Offset: 0x001A0AC5
	public void method_5(GClass2816 healthStatusCommandMessage)
	{
		if (!this.Bool_1)
		{
			this.IsAlive = healthStatusCommandMessage.isAlive;
		}
		this.HealthStatus = healthStatusCommandMessage.HealthStatus;
	}

	// Token: 0x06004057 RID: 16471 RVA: 0x0036CF48 File Offset: 0x0036B148
	public void ApplyDeath(GClass2806 deathPacket)
	{
		if (Singleton<Effects>.Instantiated)
		{
			Singleton<Effects>.Instance.EffectsCommutator.StopBleedingForPlayer(this.ObservedPlayerView_0);
		}
		this.Bool_1 = true;
		this.IsAlive = false;
		this.ObservedPlayerView_0.BodyAnimator.enabled = false;
		Collider[] colliders = this.ObservedPlayerView_0.Colliders;
		for (int i = 0; i < colliders.Length; i++)
		{
			colliders[i].enabled = true;
		}
		this.ObservedPlayerView_0.ApplyDeath();
		if (Singleton<GameWorld>.Instantiated)
		{
			Singleton<GameWorld>.Instance.UnregisterPlayer(this.ObservedPlayerView_0);
		}
		bool flag = !this.ObservedPlayerView_0.ObservedPlayerController.Culling.IsVisible;
		this.ObservedCorpse_0 = this.method_6(deathPacket.CorpseImpulse.OverallVelocity, flag);
		this.ObservedCorpse_0.IsZombieCorpse = this.ObservedPlayerView_0.UsedSimplifiedSkeleton;
		this.ObservedCorpse_0.SetSpecificSettings(this.ObservedPlayerView_0.PlayerBones.RightPalm);
		Singleton<GameWorld>.Instance.ObservedPlayersCorpses.Add(this.ObservedPlayerView_0.ObservedPlayerController.EquipmentViewController.Equipment.Id.GetHashCode(), this.ObservedCorpse_0);
		if (!flag)
		{
			this.method_10(deathPacket.CorpseImpulse.BodyPartColliderType, deathPacket.CorpseImpulse.Direction, deathPacket.CorpseImpulse.Point, deathPacket.CorpseImpulse.Force);
		}
		if (this.ObservedPlayerView_0.BundleAnimationBones.StationaryWeapon != null)
		{
			this.ObservedPlayerView_0.BundleAnimationBones.ApplyDeath();
			this.ObservedPlayerView_0.ObservedPlayerController.HandsController.ResetAnimatorOnDespawnHands();
			this.ObservedPlayerView_0.ObservedPlayerController.HandsController.DestroyHandsController();
			this.method_9();
		}
		else
		{
			this.ObservedCorpse_0.SetItemInHandsLootedCallback(new Action(this.method_9));
			this.method_7(this.ObservedPlayerView_0.ObservedPlayerController.HandsController.ItemInHands, this.ObservedPlayerView_0.ObservedPlayerController.HandsController.CurrentWeaponPrefab.gameObject, deathPacket.CorpseImpulse.OverallVelocity);
		}
		if (flag)
		{
			this.ObservedCorpse_0.ForceStill();
		}
	}

	// Token: 0x06004058 RID: 16472 RVA: 0x0036D160 File Offset: 0x0036B360
	public ObservedCorpse method_6(Vector3 overallVelocity, bool simulateCorpse)
	{
		GClass768 containerCollectionView = null;
		return Corpse.CreateCorpse<ObservedCorpse>(this.ObservedPlayerView_0.gameObject, this.ObservedPlayerView_0.ProfileId, this.ObservedPlayerView_0.ObservedPlayerController.EquipmentViewController.Equipment, this.ObservedPlayerView_0.PlayerBody.BodyCustomization, false, Singleton<GameWorld>.Instance, this.ObservedPlayerView_0.Side, overallVelocity, this.ObservedPlayerView_0.PlayerBones.Pelvis.Original, this.ObservedPlayerView_0.ObservedPlayerController.EquipmentViewController.ItemInHands, simulateCorpse, containerCollectionView, default(MongoID));
	}

	// Token: 0x06004059 RID: 16473 RVA: 0x0036D1F8 File Offset: 0x0036B3F8
	public void method_7(Item item, GameObject prefab, Vector3 velocity)
	{
		int deadbodyLayer = LayerMaskClass.DeadbodyLayer;
		int shellsLayer = LayerMaskClass.ShellsLayer;
		AssetPoolObject[] componentsInChildren = prefab.GetComponentsInChildren<AssetPoolObject>(true);
		Collider collider = null;
		foreach (AssetPoolObject assetPoolObject in componentsInChildren)
		{
			foreach (Collider collider2 in assetPoolObject.Colliders)
			{
				if (!collider2.isTrigger && collider2.gameObject.layer != shellsLayer)
				{
					assetPoolObject.StoreCollider(collider2);
					collider2.enabled = true;
					collider2.gameObject.layer = deadbodyLayer;
					if (collider == null || collider.bounds.extents.sqrMagnitude < collider2.bounds.extents.sqrMagnitude)
					{
						collider = collider2;
					}
				}
			}
		}
		this.Gclass2004_0 = new Player.GClass2004
		{
			Transform = prefab.transform
		};
		Rigidbody rigidbody = prefab.AddComponent<Rigidbody>();
		LootItem component = prefab.GetComponent<LootItem>();
		if (component != null)
		{
			component.SetItemAndRigidbody(item, rigidbody);
		}
		this.Gclass2004_0.Shift = ((rigidbody != null) ? rigidbody.centerOfMass : Vector3.zero);
		if (collider)
		{
			this.Gclass2004_0.Transportee = collider.gameObject.AddComponent<CommonTransportee>();
			this.Gclass2004_0.Transportee.ParentTransform = prefab.transform;
		}
		foreach (object obj in prefab.transform)
		{
			((Transform)obj).localPosition -= this.Gclass2004_0.Shift;
		}
		TransformLinks componentInChildren = prefab.GetComponentInChildren<TransformLinks>();
		bool flag;
		if (!(flag = (item is PistolItemClass || item is ThrowWeapItemClass || item.GetItemComponent<KnifeComponent>() != null)))
		{
			this.ObservedPlayerView_0.ObservedPlayerController.HandsController.BundleAnimationBones.HandPosers[1].Lerp2Target(EFTHardSettings.Instance.RIGHT_HAND_QTS, 5f, 0.5f);
		}
		RigidbodySpawner rigidbodySpawner = flag ? this.ObservedPlayerView_0.PlayerBones.Forearms[1].GetComponent<RigidbodySpawner>() : this.ObservedPlayerView_0.GetComponentInChildren<RigidbodySpawner>();
		this.ObservedCorpse_0.Ragdoll.AttachWeapon(rigidbody, this.ObservedPlayerView_0.gameObject, this.ObservedPlayerView_0.PlayerBones, componentInChildren, flag, velocity);
		rigidbodySpawner.RemoveEvent += this.method_8;
	}

	// Token: 0x0600405A RID: 16474 RVA: 0x001A28E7 File Offset: 0x001A0AE7
	public void method_8(RigidbodySpawner spawner)
	{
		if (spawner != null)
		{
			spawner.RemoveEvent -= this.method_8;
		}
		Player.GClass2004 gclass2004_ = this.Gclass2004_0;
		if (gclass2004_ == null)
		{
			return;
		}
		gclass2004_.RemovePhysics();
	}

	// Token: 0x0600405B RID: 16475 RVA: 0x0036D4AC File Offset: 0x0036B6AC
	public void method_9()
	{
		if (this.Gclass2004_0 != null)
		{
			this.Gclass2004_0.Destroy();
			this.Gclass2004_0 = null;
		}
		this.ObservedPlayerView_0.ObservedPlayerController.HandsController.ResetAnimatorOnDespawnHands();
		this.ObservedPlayerView_0.ObservedPlayerController.HandsController.DestroyHandsController();
		if (this.ObservedPlayerView_0.UsedSimplifiedSkeleton)
		{
			return;
		}
		this.ObservedPlayerView_0.ObservedPlayerController.HandsController.BundleAnimationBones.HandPosers[1].Lerp2Target(EFTHardSettings.Instance.RIGHT_HAND_QTS, 5f, 0.5f);
	}

	// Token: 0x0600405C RID: 16476 RVA: 0x0036D540 File Offset: 0x0036B740
	public void method_10(EBodyPartColliderType bodyPartColliderType, Vector3 direction, Vector3 point, float force)
	{
		BodyPartCollider bodyPartCollider;
		if (bodyPartColliderType != EBodyPartColliderType.None && this.ObservedPlayerView_0.PlayerBones.BodyPartCollidersDictionary.TryGetValue(bodyPartColliderType, out bodyPartCollider))
		{
			this.ObservedCorpse_0.Ragdoll.ApplyImpulse(bodyPartCollider.Collider, direction, point, force);
		}
	}

	// Token: 0x140000CD RID: 205
	// (add) Token: 0x0600405D RID: 16477 RVA: 0x0036D588 File Offset: 0x0036B788
	// (remove) Token: 0x0600405E RID: 16478 RVA: 0x0036D5C0 File Offset: 0x0036B7C0
	public event Action<IEffect> EffectAddedEvent
	{
		[CompilerGenerated]
		add
		{
			Action<IEffect> action = this.action_1;
			Action<IEffect> action2;
			do
			{
				action2 = action;
				Action<IEffect> value2 = (Action<IEffect>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<IEffect>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IEffect> action = this.action_1;
			Action<IEffect> action2;
			do
			{
				action2 = action;
				Action<IEffect> value2 = (Action<IEffect>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<IEffect>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140000CE RID: 206
	// (add) Token: 0x0600405F RID: 16479 RVA: 0x0036D5F8 File Offset: 0x0036B7F8
	// (remove) Token: 0x06004060 RID: 16480 RVA: 0x0036D630 File Offset: 0x0036B830
	public event Action<IEffect> EffectStartedEvent
	{
		[CompilerGenerated]
		add
		{
			Action<IEffect> action = this.action_2;
			Action<IEffect> action2;
			do
			{
				action2 = action;
				Action<IEffect> value2 = (Action<IEffect>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<IEffect>>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IEffect> action = this.action_2;
			Action<IEffect> action2;
			do
			{
				action2 = action;
				Action<IEffect> value2 = (Action<IEffect>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<IEffect>>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140000CF RID: 207
	// (add) Token: 0x06004061 RID: 16481 RVA: 0x0036D668 File Offset: 0x0036B868
	// (remove) Token: 0x06004062 RID: 16482 RVA: 0x0036D6A0 File Offset: 0x0036B8A0
	public event Action<IEffect> EffectUpdatedEvent
	{
		[CompilerGenerated]
		add
		{
			Action<IEffect> action = this.action_3;
			Action<IEffect> action2;
			do
			{
				action2 = action;
				Action<IEffect> value2 = (Action<IEffect>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<IEffect>>(ref this.action_3, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IEffect> action = this.action_3;
			Action<IEffect> action2;
			do
			{
				action2 = action;
				Action<IEffect> value2 = (Action<IEffect>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<IEffect>>(ref this.action_3, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140000D0 RID: 208
	// (add) Token: 0x06004063 RID: 16483 RVA: 0x0036D6D8 File Offset: 0x0036B8D8
	// (remove) Token: 0x06004064 RID: 16484 RVA: 0x0036D710 File Offset: 0x0036B910
	public event Action<IEffect> EffectResidualEvent
	{
		[CompilerGenerated]
		add
		{
			Action<IEffect> action = this.action_4;
			Action<IEffect> action2;
			do
			{
				action2 = action;
				Action<IEffect> value2 = (Action<IEffect>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<IEffect>>(ref this.action_4, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IEffect> action = this.action_4;
			Action<IEffect> action2;
			do
			{
				action2 = action;
				Action<IEffect> value2 = (Action<IEffect>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<IEffect>>(ref this.action_4, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140000D1 RID: 209
	// (add) Token: 0x06004065 RID: 16485 RVA: 0x0036D748 File Offset: 0x0036B948
	// (remove) Token: 0x06004066 RID: 16486 RVA: 0x0036D780 File Offset: 0x0036B980
	public event Action<IEffect> EffectRemovedEvent
	{
		[CompilerGenerated]
		add
		{
			Action<IEffect> action = this.action_5;
			Action<IEffect> action2;
			do
			{
				action2 = action;
				Action<IEffect> value2 = (Action<IEffect>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<IEffect>>(ref this.action_5, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IEffect> action = this.action_5;
			Action<IEffect> action2;
			do
			{
				action2 = action;
				Action<IEffect> value2 = (Action<IEffect>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<IEffect>>(ref this.action_5, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140000D2 RID: 210
	// (add) Token: 0x06004067 RID: 16487 RVA: 0x0036D7B8 File Offset: 0x0036B9B8
	// (remove) Token: 0x06004068 RID: 16488 RVA: 0x0036D7F0 File Offset: 0x0036B9F0
	public event Action<IEffect> EffectStatusUpdateEvent
	{
		[CompilerGenerated]
		add
		{
			Action<IEffect> action = this.action_6;
			Action<IEffect> action2;
			do
			{
				action2 = action;
				Action<IEffect> value2 = (Action<IEffect>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<IEffect>>(ref this.action_6, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IEffect> action = this.action_6;
			Action<IEffect> action2;
			do
			{
				action2 = action;
				Action<IEffect> value2 = (Action<IEffect>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<IEffect>>(ref this.action_6, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140000D3 RID: 211
	// (add) Token: 0x06004069 RID: 16489 RVA: 0x0036D828 File Offset: 0x0036BA28
	// (remove) Token: 0x0600406A RID: 16490 RVA: 0x0036D860 File Offset: 0x0036BA60
	public event Action<EBodyPart, float, DamageInfoStruct> ApplyDamageEvent
	{
		[CompilerGenerated]
		add
		{
			Action<EBodyPart, float, DamageInfoStruct> action = this.action_7;
			Action<EBodyPart, float, DamageInfoStruct> action2;
			do
			{
				action2 = action;
				Action<EBodyPart, float, DamageInfoStruct> value2 = (Action<EBodyPart, float, DamageInfoStruct>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<EBodyPart, float, DamageInfoStruct>>(ref this.action_7, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<EBodyPart, float, DamageInfoStruct> action = this.action_7;
			Action<EBodyPart, float, DamageInfoStruct> action2;
			do
			{
				action2 = action;
				Action<EBodyPart, float, DamageInfoStruct> value2 = (Action<EBodyPart, float, DamageInfoStruct>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<EBodyPart, float, DamageInfoStruct>>(ref this.action_7, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140000D4 RID: 212
	// (add) Token: 0x0600406B RID: 16491 RVA: 0x0036D898 File Offset: 0x0036BA98
	// (remove) Token: 0x0600406C RID: 16492 RVA: 0x0036D8D0 File Offset: 0x0036BAD0
	public event Action<EBodyPart, float, DamageInfoStruct> HealthChangedEvent
	{
		[CompilerGenerated]
		add
		{
			Action<EBodyPart, float, DamageInfoStruct> action = this.action_8;
			Action<EBodyPart, float, DamageInfoStruct> action2;
			do
			{
				action2 = action;
				Action<EBodyPart, float, DamageInfoStruct> value2 = (Action<EBodyPart, float, DamageInfoStruct>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<EBodyPart, float, DamageInfoStruct>>(ref this.action_8, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<EBodyPart, float, DamageInfoStruct> action = this.action_8;
			Action<EBodyPart, float, DamageInfoStruct> action2;
			do
			{
				action2 = action;
				Action<EBodyPart, float, DamageInfoStruct> value2 = (Action<EBodyPart, float, DamageInfoStruct>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<EBodyPart, float, DamageInfoStruct>>(ref this.action_8, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140000D5 RID: 213
	// (add) Token: 0x0600406D RID: 16493 RVA: 0x0036D908 File Offset: 0x0036BB08
	// (remove) Token: 0x0600406E RID: 16494 RVA: 0x0036D940 File Offset: 0x0036BB40
	public event Action<float> EnergyChangedEvent
	{
		[CompilerGenerated]
		add
		{
			Action<float> action = this.action_9;
			Action<float> action2;
			do
			{
				action2 = action;
				Action<float> value2 = (Action<float>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<float>>(ref this.action_9, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<float> action = this.action_9;
			Action<float> action2;
			do
			{
				action2 = action;
				Action<float> value2 = (Action<float>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<float>>(ref this.action_9, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140000D6 RID: 214
	// (add) Token: 0x0600406F RID: 16495 RVA: 0x0036D978 File Offset: 0x0036BB78
	// (remove) Token: 0x06004070 RID: 16496 RVA: 0x0036D9B0 File Offset: 0x0036BBB0
	public event Action<float> HydrationChangedEvent
	{
		[CompilerGenerated]
		add
		{
			Action<float> action = this.action_10;
			Action<float> action2;
			do
			{
				action2 = action;
				Action<float> value2 = (Action<float>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<float>>(ref this.action_10, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<float> action = this.action_10;
			Action<float> action2;
			do
			{
				action2 = action;
				Action<float> value2 = (Action<float>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<float>>(ref this.action_10, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140000D7 RID: 215
	// (add) Token: 0x06004071 RID: 16497 RVA: 0x0036D9E8 File Offset: 0x0036BBE8
	// (remove) Token: 0x06004072 RID: 16498 RVA: 0x0036DA20 File Offset: 0x0036BC20
	public event Action<float> TemperatureChangedEvent
	{
		[CompilerGenerated]
		add
		{
			Action<float> action = this.action_11;
			Action<float> action2;
			do
			{
				action2 = action;
				Action<float> value2 = (Action<float>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<float>>(ref this.action_11, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<float> action = this.action_11;
			Action<float> action2;
			do
			{
				action2 = action;
				Action<float> value2 = (Action<float>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<float>>(ref this.action_11, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140000D8 RID: 216
	// (add) Token: 0x06004073 RID: 16499 RVA: 0x0036DA58 File Offset: 0x0036BC58
	// (remove) Token: 0x06004074 RID: 16500 RVA: 0x0036DA90 File Offset: 0x0036BC90
	public event Action<EBodyPart, EDamageType> BodyPartDestroyedEvent
	{
		[CompilerGenerated]
		add
		{
			Action<EBodyPart, EDamageType> action = this.action_12;
			Action<EBodyPart, EDamageType> action2;
			do
			{
				action2 = action;
				Action<EBodyPart, EDamageType> value2 = (Action<EBodyPart, EDamageType>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<EBodyPart, EDamageType>>(ref this.action_12, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<EBodyPart, EDamageType> action = this.action_12;
			Action<EBodyPart, EDamageType> action2;
			do
			{
				action2 = action;
				Action<EBodyPart, EDamageType> value2 = (Action<EBodyPart, EDamageType>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<EBodyPart, EDamageType>>(ref this.action_12, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140000D9 RID: 217
	// (add) Token: 0x06004075 RID: 16501 RVA: 0x0036DAC8 File Offset: 0x0036BCC8
	// (remove) Token: 0x06004076 RID: 16502 RVA: 0x0036DB00 File Offset: 0x0036BD00
	public event Action<EBodyPart, ValueStruct> BodyPartRestoredEvent
	{
		[CompilerGenerated]
		add
		{
			Action<EBodyPart, ValueStruct> action = this.action_13;
			Action<EBodyPart, ValueStruct> action2;
			do
			{
				action2 = action;
				Action<EBodyPart, ValueStruct> value2 = (Action<EBodyPart, ValueStruct>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<EBodyPart, ValueStruct>>(ref this.action_13, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<EBodyPart, ValueStruct> action = this.action_13;
			Action<EBodyPart, ValueStruct> action2;
			do
			{
				action2 = action;
				Action<EBodyPart, ValueStruct> value2 = (Action<EBodyPart, ValueStruct>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<EBodyPart, ValueStruct>>(ref this.action_13, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140000DA RID: 218
	// (add) Token: 0x06004077 RID: 16503 RVA: 0x0036DB38 File Offset: 0x0036BD38
	// (remove) Token: 0x06004078 RID: 16504 RVA: 0x0036DB70 File Offset: 0x0036BD70
	public event Action<EDamageType> DiedEvent
	{
		[CompilerGenerated]
		add
		{
			Action<EDamageType> action = this.action_14;
			Action<EDamageType> action2;
			do
			{
				action2 = action;
				Action<EDamageType> value2 = (Action<EDamageType>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<EDamageType>>(ref this.action_14, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<EDamageType> action = this.action_14;
			Action<EDamageType> action2;
			do
			{
				action2 = action;
				Action<EDamageType> value2 = (Action<EDamageType>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<EDamageType>>(ref this.action_14, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140000DB RID: 219
	// (add) Token: 0x06004079 RID: 16505 RVA: 0x0036DBA8 File Offset: 0x0036BDA8
	// (remove) Token: 0x0600407A RID: 16506 RVA: 0x0036DBE0 File Offset: 0x0036BDE0
	public event Action<IEffect> HealerDoneEvent
	{
		[CompilerGenerated]
		add
		{
			Action<IEffect> action = this.action_15;
			Action<IEffect> action2;
			do
			{
				action2 = action;
				Action<IEffect> value2 = (Action<IEffect>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<IEffect>>(ref this.action_15, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IEffect> action = this.action_15;
			Action<IEffect> action2;
			do
			{
				action2 = action;
				Action<IEffect> value2 = (Action<IEffect>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<IEffect>>(ref this.action_15, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140000DC RID: 220
	// (add) Token: 0x0600407B RID: 16507 RVA: 0x0036DC18 File Offset: 0x0036BE18
	// (remove) Token: 0x0600407C RID: 16508 RVA: 0x0036DC50 File Offset: 0x0036BE50
	public event Action<Vector3, float, float> BurnEyesEvent
	{
		[CompilerGenerated]
		add
		{
			Action<Vector3, float, float> action = this.action_16;
			Action<Vector3, float, float> action2;
			do
			{
				action2 = action;
				Action<Vector3, float, float> value2 = (Action<Vector3, float, float>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<Vector3, float, float>>(ref this.action_16, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<Vector3, float, float> action = this.action_16;
			Action<Vector3, float, float> action2;
			do
			{
				action2 = action;
				Action<Vector3, float, float> value2 = (Action<Vector3, float, float>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<Vector3, float, float>>(ref this.action_16, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140000DD RID: 221
	// (add) Token: 0x0600407D RID: 16509 RVA: 0x0036DC88 File Offset: 0x0036BE88
	// (remove) Token: 0x0600407E RID: 16510 RVA: 0x0036DCC0 File Offset: 0x0036BEC0
	public event Action<IPlayerBuff> StimulatorBuffEvent
	{
		[CompilerGenerated]
		add
		{
			Action<IPlayerBuff> action = this.action_17;
			Action<IPlayerBuff> action2;
			do
			{
				action2 = action;
				Action<IPlayerBuff> value2 = (Action<IPlayerBuff>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<IPlayerBuff>>(ref this.action_17, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IPlayerBuff> action = this.action_17;
			Action<IPlayerBuff> action2;
			do
			{
				action2 = action;
				Action<IPlayerBuff> value2 = (Action<IPlayerBuff>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<IPlayerBuff>>(ref this.action_17, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140000DE RID: 222
	// (add) Token: 0x0600407F RID: 16511 RVA: 0x0036DCF8 File Offset: 0x0036BEF8
	// (remove) Token: 0x06004080 RID: 16512 RVA: 0x0036DD30 File Offset: 0x0036BF30
	public event Action<IPlayerBuff> StimulatorBuffActivationEvent
	{
		[CompilerGenerated]
		add
		{
			Action<IPlayerBuff> action = this.action_18;
			Action<IPlayerBuff> action2;
			do
			{
				action2 = action;
				Action<IPlayerBuff> value2 = (Action<IPlayerBuff>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<IPlayerBuff>>(ref this.action_18, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IPlayerBuff> action = this.action_18;
			Action<IPlayerBuff> action2;
			do
			{
				action2 = action;
				Action<IPlayerBuff> value2 = (Action<IPlayerBuff>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<IPlayerBuff>>(ref this.action_18, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x17000A0B RID: 2571
	// (get) Token: 0x06004081 RID: 16513 RVA: 0x001A2914 File Offset: 0x001A0B14
	// (set) Token: 0x06004082 RID: 16514 RVA: 0x001A291C File Offset: 0x001A0B1C
	public float FallSafeHeight { get; set; }

	// Token: 0x17000A0C RID: 2572
	// (get) Token: 0x06004083 RID: 16515 RVA: 0x001A2925 File Offset: 0x001A0B25
	public ValueStruct Energy { get; }

	// Token: 0x17000A0D RID: 2573
	// (get) Token: 0x06004084 RID: 16516 RVA: 0x001A292D File Offset: 0x001A0B2D
	public ValueStruct Hydration { get; }

	// Token: 0x17000A0E RID: 2574
	// (get) Token: 0x06004085 RID: 16517 RVA: 0x001A2935 File Offset: 0x001A0B35
	public ValueStruct Temperature { get; }

	// Token: 0x17000A0F RID: 2575
	// (get) Token: 0x06004086 RID: 16518 RVA: 0x001A293D File Offset: 0x001A0B3D
	public ValueStruct Poison { get; }

	// Token: 0x17000A10 RID: 2576
	// (get) Token: 0x06004087 RID: 16519 RVA: 0x001A2945 File Offset: 0x001A0B45
	public float HealthRate { get; }

	// Token: 0x17000A11 RID: 2577
	// (get) Token: 0x06004088 RID: 16520 RVA: 0x001A294D File Offset: 0x001A0B4D
	public float EnergyRate { get; }

	// Token: 0x17000A12 RID: 2578
	// (get) Token: 0x06004089 RID: 16521 RVA: 0x001A2955 File Offset: 0x001A0B55
	public float HydrationRate { get; }

	// Token: 0x17000A13 RID: 2579
	// (get) Token: 0x0600408A RID: 16522 RVA: 0x001A295D File Offset: 0x001A0B5D
	public float TemperatureRate { get; }

	// Token: 0x17000A14 RID: 2580
	// (get) Token: 0x0600408B RID: 16523 RVA: 0x001A2965 File Offset: 0x001A0B65
	public float DamageCoeff { get; }

	// Token: 0x17000A15 RID: 2581
	// (get) Token: 0x0600408C RID: 16524 RVA: 0x001A296D File Offset: 0x001A0B6D
	public float StaminaCoeff { get; }

	// Token: 0x17000A16 RID: 2582
	// (get) Token: 0x0600408D RID: 16525 RVA: 0x001A2975 File Offset: 0x001A0B75
	public int UpdateTime { get; }

	// Token: 0x17000A17 RID: 2583
	// (get) Token: 0x0600408E RID: 16526 RVA: 0x001A297D File Offset: 0x001A0B7D
	public Player Player { get; }

	// Token: 0x0600408F RID: 16527 RVA: 0x001A2985 File Offset: 0x001A0B85
	public ValueStruct GetBodyPartHealth(EBodyPart bodyPart, bool rounded = false)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06004090 RID: 16528 RVA: 0x001A298C File Offset: 0x001A0B8C
	public bool IsBodyPartBroken(EBodyPart bodyPart)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06004091 RID: 16529 RVA: 0x001A2993 File Offset: 0x001A0B93
	public bool IsBodyPartDestroyed(EBodyPart bodyPart)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06004092 RID: 16530 RVA: 0x001A299A File Offset: 0x001A0B9A
	public void GetBodyPartsInCriticalCondition(float threshold, out int all, out int vital)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06004093 RID: 16531 RVA: 0x001A29A1 File Offset: 0x001A0BA1
	public void SetEncumbered(bool encumbered)
	{
	}

	// Token: 0x06004094 RID: 16532 RVA: 0x001A29A3 File Offset: 0x001A0BA3
	public void SetOverEncumbered(bool encumbered)
	{
	}

	// Token: 0x06004095 RID: 16533 RVA: 0x001A29A5 File Offset: 0x001A0BA5
	public void AddFatigue()
	{
	}

	// Token: 0x06004096 RID: 16534 RVA: 0x001A29A7 File Offset: 0x001A0BA7
	public void AddImmunityNotificationEffect()
	{
	}

	// Token: 0x06004097 RID: 16535 RVA: 0x001A29A9 File Offset: 0x001A0BA9
	public TEffect FindExistingEffect<TEffect>(EBodyPart bodyPart = EBodyPart.Common) where TEffect : IEffect
	{
		throw new NotImplementedException();
	}

	// Token: 0x06004098 RID: 16536 RVA: 0x001A29B0 File Offset: 0x001A0BB0
	public TEffect FindActiveEffect<TEffect>(EBodyPart bodyPart = EBodyPart.Common) where TEffect : IEffect
	{
		throw new NotImplementedException();
	}

	// Token: 0x06004099 RID: 16537 RVA: 0x001A29B7 File Offset: 0x001A0BB7
	public IEnumerable<TEffect> FindActiveEffects<TEffect>(EBodyPart bodyPart = EBodyPart.Common) where TEffect : IEffect
	{
		throw new NotImplementedException();
	}

	// Token: 0x0600409A RID: 16538 RVA: 0x001A29BE File Offset: 0x001A0BBE
	public IEnumerable<IEffect> GetAllActiveEffects(EBodyPart bodyPart = EBodyPart.Common)
	{
		throw new NotImplementedException();
	}

	// Token: 0x0600409B RID: 16539 RVA: 0x001A29C5 File Offset: 0x001A0BC5
	public IEnumerable<IEffect> GetAllEffects(EBodyPart bodyPart = EBodyPart.Common)
	{
		throw new NotImplementedException();
	}

	// Token: 0x0600409C RID: 16540 RVA: 0x001A29CC File Offset: 0x001A0BCC
	public IEnumerable<IEffect> GetAllResidualEffects(EBodyPart bodyPart = EBodyPart.Common)
	{
		throw new NotImplementedException();
	}

	// Token: 0x0600409D RID: 16541 RVA: 0x001A29D3 File Offset: 0x001A0BD3
	public GStruct382<EBodyPart> BodyPartsPriority(Item item, bool continuousHealEnabled)
	{
		throw new NotImplementedException();
	}

	// Token: 0x17000A18 RID: 2584
	// (get) Token: 0x0600409E RID: 16542 RVA: 0x001A29DA File Offset: 0x001A0BDA
	public HealthEffects BodyPartEffects { get; }

	// Token: 0x0600409F RID: 16543 RVA: 0x001A29E2 File Offset: 0x001A0BE2
	public bool IsItemForHealing(Item item)
	{
		throw new NotImplementedException();
	}

	// Token: 0x060040A0 RID: 16544 RVA: 0x001A29E9 File Offset: 0x001A0BE9
	public IResult HasPartsToApply(Item item)
	{
		throw new NotImplementedException();
	}

	// Token: 0x060040A1 RID: 16545 RVA: 0x001A29F0 File Offset: 0x001A0BF0
	public bool CanApplyItem(Item item, EBodyPart bodyPart)
	{
		throw new InvalidOperationException();
	}

	// Token: 0x060040A2 RID: 16546 RVA: 0x001A29F7 File Offset: 0x001A0BF7
	public bool ApplyItem(Item item, GStruct382<EBodyPart> bodyPart, float? amount = null)
	{
		throw new InvalidOperationException();
	}

	// Token: 0x060040A3 RID: 16547 RVA: 0x001A29FE File Offset: 0x001A0BFE
	public bool ApplyItem(Item item, EBodyPart bodyPart, float? amount = null)
	{
		throw new NotImplementedException();
	}

	// Token: 0x060040A4 RID: 16548 RVA: 0x001A2A05 File Offset: 0x001A0C05
	public void CancelApplyingItem()
	{
	}

	// Token: 0x060040A5 RID: 16549 RVA: 0x001A2A07 File Offset: 0x001A0C07
	public void ManualUpdate(float deltaTime)
	{
	}

	// Token: 0x060040A6 RID: 16550 RVA: 0x001A2A09 File Offset: 0x001A0C09
	public void PropagateAllEffects()
	{
	}

	// Token: 0x060040A7 RID: 16551 RVA: 0x001A2A0B File Offset: 0x001A0C0B
	public string[] ActiveBuffsNames()
	{
		throw new NotImplementedException();
	}

	// Token: 0x060040A8 RID: 16552 RVA: 0x001A2A12 File Offset: 0x001A0C12
	public void PauseAllEffects()
	{
	}

	// Token: 0x060040A9 RID: 16553 RVA: 0x001A2A14 File Offset: 0x001A0C14
	public void UnpauseAllEffects()
	{
	}

	// Token: 0x17000A19 RID: 2585
	// (get) Token: 0x060040AA RID: 16554 RVA: 0x001A2A16 File Offset: 0x001A0C16
	public float CarryingWeightAbsoluteModifier { get; }

	// Token: 0x17000A1A RID: 2586
	// (get) Token: 0x060040AB RID: 16555 RVA: 0x001A2A1E File Offset: 0x001A0C1E
	public float CarryingWeightRelativeModifier { get; }

	// Token: 0x060040AC RID: 16556 RVA: 0x001A2A26 File Offset: 0x001A0C26
	public void method_11(IEffect iHealthEffect)
	{
		Action<IEffect> action = this.action_1;
		if (action == null)
		{
			return;
		}
		action(iHealthEffect);
	}

	// Token: 0x060040AD RID: 16557 RVA: 0x001A2A39 File Offset: 0x001A0C39
	public void method_12(IEffect iHealthEffect)
	{
		Action<IEffect> action = this.action_2;
		if (action == null)
		{
			return;
		}
		action(iHealthEffect);
	}

	// Token: 0x060040AE RID: 16558 RVA: 0x001A2A4C File Offset: 0x001A0C4C
	public void method_13(IEffect iHealthEffect)
	{
		Action<IEffect> action = this.action_3;
		if (action == null)
		{
			return;
		}
		action(iHealthEffect);
	}

	// Token: 0x060040AF RID: 16559 RVA: 0x001A2A5F File Offset: 0x001A0C5F
	public void method_14(IEffect iHealthEffect)
	{
		Action<IEffect> action = this.action_4;
		if (action == null)
		{
			return;
		}
		action(iHealthEffect);
	}

	// Token: 0x060040B0 RID: 16560 RVA: 0x001A2A72 File Offset: 0x001A0C72
	public void method_15(IEffect iHealthEffect)
	{
		Action<IEffect> action = this.action_5;
		if (action == null)
		{
			return;
		}
		action(iHealthEffect);
	}

	// Token: 0x060040B1 RID: 16561 RVA: 0x001A2A85 File Offset: 0x001A0C85
	public void method_16(IEffect iHealthEffect)
	{
		Action<IEffect> action = this.action_6;
		if (action == null)
		{
			return;
		}
		action(iHealthEffect);
	}

	// Token: 0x060040B2 RID: 16562 RVA: 0x001A2A98 File Offset: 0x001A0C98
	public void method_17(EBodyPart eBodyPart, float damage, DamageInfoStruct damageInfo)
	{
		Action<EBodyPart, float, DamageInfoStruct> action = this.action_7;
		if (action == null)
		{
			return;
		}
		action(eBodyPart, damage, damageInfo);
	}

	// Token: 0x060040B3 RID: 16563 RVA: 0x001A2AAD File Offset: 0x001A0CAD
	public void method_18(EBodyPart eBodyPart, float damage, DamageInfoStruct damageInfo)
	{
		Action<EBodyPart, float, DamageInfoStruct> action = this.action_8;
		if (action == null)
		{
			return;
		}
		action(eBodyPart, damage, damageInfo);
	}

	// Token: 0x060040B4 RID: 16564 RVA: 0x001A2AC2 File Offset: 0x001A0CC2
	public void method_19(float delta)
	{
		Action<float> action = this.action_9;
		if (action == null)
		{
			return;
		}
		action(delta);
	}

	// Token: 0x060040B5 RID: 16565 RVA: 0x001A2AD5 File Offset: 0x001A0CD5
	public void method_20(float delta)
	{
		Action<float> action = this.action_10;
		if (action == null)
		{
			return;
		}
		action(delta);
	}

	// Token: 0x060040B6 RID: 16566 RVA: 0x001A2AE8 File Offset: 0x001A0CE8
	public void method_21(float delta)
	{
		Action<float> action = this.action_11;
		if (action == null)
		{
			return;
		}
		action(delta);
	}

	// Token: 0x060040B7 RID: 16567 RVA: 0x001A2AFB File Offset: 0x001A0CFB
	public void method_22(EBodyPart eBodyPart, EDamageType eDamageType)
	{
		Action<EBodyPart, EDamageType> action = this.action_12;
		if (action == null)
		{
			return;
		}
		action(eBodyPart, eDamageType);
	}

	// Token: 0x060040B8 RID: 16568 RVA: 0x001A2B0F File Offset: 0x001A0D0F
	public void method_23(EBodyPart eBodyPart, ValueStruct value)
	{
		Action<EBodyPart, ValueStruct> action = this.action_13;
		if (action == null)
		{
			return;
		}
		action(eBodyPart, value);
	}

	// Token: 0x060040B9 RID: 16569 RVA: 0x001A2B23 File Offset: 0x001A0D23
	public void method_24(EDamageType eDamageType)
	{
		Action<EDamageType> action = this.action_14;
		if (action == null)
		{
			return;
		}
		action(eDamageType);
	}

	// Token: 0x060040BA RID: 16570 RVA: 0x001A2B36 File Offset: 0x001A0D36
	public void method_25(IEffect iHealthEffect)
	{
		Action<IEffect> action = this.action_15;
		if (action == null)
		{
			return;
		}
		action(iHealthEffect);
	}

	// Token: 0x060040BB RID: 16571 RVA: 0x001A2B49 File Offset: 0x001A0D49
	public void method_26(Vector3 position, float str, float time)
	{
		Action<Vector3, float, float> action = this.action_16;
		if (action == null)
		{
			return;
		}
		action(position, str, time);
	}

	// Token: 0x060040BC RID: 16572 RVA: 0x001A2B5E File Offset: 0x001A0D5E
	public void method_27(IPlayerBuff stimulatorBuff)
	{
		Action<IPlayerBuff> action = this.action_17;
		if (action == null)
		{
			return;
		}
		action(stimulatorBuff);
	}

	// Token: 0x060040BD RID: 16573 RVA: 0x001A2B71 File Offset: 0x001A0D71
	public void method_28(IPlayerBuff stimulatorBuff)
	{
		Action<IPlayerBuff> action = this.action_18;
		if (action == null)
		{
			return;
		}
		action(stimulatorBuff);
	}

	// Token: 0x060040BE RID: 16574 RVA: 0x001A2B84 File Offset: 0x001A0D84
	public void DisableMetabolism()
	{
	}

	// Token: 0x0400346C RID: 13420
	public ETagStatus HealthStatus;

	// Token: 0x0400346D RID: 13421
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400346E RID: 13422
	[NonSerialized]
	public ObservedPlayerView ObservedPlayerView_0;

	// Token: 0x0400346F RID: 13423
	[NonSerialized]
	public ObservedCorpse ObservedCorpse_0;

	// Token: 0x04003470 RID: 13424
	[NonSerialized]
	public Player.GClass2004 Gclass2004_0;

	// Token: 0x04003471 RID: 13425
	[NonSerialized]
	public EPhysicalCondition EphysicalCondition_0;

	// Token: 0x04003472 RID: 13426
	[NonSerialized]
	public HashSet<string> HashSet_0 = new HashSet<string>();

	// Token: 0x04003473 RID: 13427
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04003474 RID: 13428
	[CompilerGenerated]
	private Action<EPhysicalCondition, EPhysicalCondition> action_0;

	// Token: 0x04003475 RID: 13429
	[CompilerGenerated]
	private Action<IEffect> action_1;

	// Token: 0x04003476 RID: 13430
	[CompilerGenerated]
	private Action<IEffect> action_2;

	// Token: 0x04003477 RID: 13431
	[CompilerGenerated]
	private Action<IEffect> action_3;

	// Token: 0x04003478 RID: 13432
	[CompilerGenerated]
	private Action<IEffect> action_4;

	// Token: 0x04003479 RID: 13433
	[CompilerGenerated]
	private Action<IEffect> action_5;

	// Token: 0x0400347A RID: 13434
	[CompilerGenerated]
	private Action<IEffect> action_6;

	// Token: 0x0400347B RID: 13435
	[CompilerGenerated]
	private Action<EBodyPart, float, DamageInfoStruct> action_7;

	// Token: 0x0400347C RID: 13436
	[CompilerGenerated]
	private Action<EBodyPart, float, DamageInfoStruct> action_8;

	// Token: 0x0400347D RID: 13437
	[CompilerGenerated]
	private Action<float> action_9;

	// Token: 0x0400347E RID: 13438
	[CompilerGenerated]
	private Action<float> action_10;

	// Token: 0x0400347F RID: 13439
	[CompilerGenerated]
	private Action<float> action_11;

	// Token: 0x04003480 RID: 13440
	[CompilerGenerated]
	private Action<EBodyPart, EDamageType> action_12;

	// Token: 0x04003481 RID: 13441
	[CompilerGenerated]
	private Action<EBodyPart, ValueStruct> action_13;

	// Token: 0x04003482 RID: 13442
	[CompilerGenerated]
	private Action<EDamageType> action_14;

	// Token: 0x04003483 RID: 13443
	[CompilerGenerated]
	private Action<IEffect> action_15;

	// Token: 0x04003484 RID: 13444
	[CompilerGenerated]
	private Action<Vector3, float, float> action_16;

	// Token: 0x04003485 RID: 13445
	[CompilerGenerated]
	private Action<IPlayerBuff> action_17;

	// Token: 0x04003486 RID: 13446
	[CompilerGenerated]
	private Action<IPlayerBuff> action_18;

	// Token: 0x04003487 RID: 13447
	[CompilerGenerated]
	[NonSerialized]
	public float Float_0;

	// Token: 0x04003488 RID: 13448
	[CompilerGenerated]
	[NonSerialized]
	public ValueStruct ValueStruct_0;

	// Token: 0x04003489 RID: 13449
	[CompilerGenerated]
	[NonSerialized]
	public ValueStruct ValueStruct_1;

	// Token: 0x0400348A RID: 13450
	[CompilerGenerated]
	[NonSerialized]
	public ValueStruct ValueStruct_2;

	// Token: 0x0400348B RID: 13451
	[CompilerGenerated]
	[NonSerialized]
	public ValueStruct ValueStruct_3;

	// Token: 0x0400348C RID: 13452
	[CompilerGenerated]
	[NonSerialized]
	public float Float_1;

	// Token: 0x0400348D RID: 13453
	[CompilerGenerated]
	[NonSerialized]
	public float Float_2;

	// Token: 0x0400348E RID: 13454
	[CompilerGenerated]
	[NonSerialized]
	public float Float_3;

	// Token: 0x0400348F RID: 13455
	[CompilerGenerated]
	[NonSerialized]
	public float Float_4;

	// Token: 0x04003490 RID: 13456
	[CompilerGenerated]
	[NonSerialized]
	public float Float_5;

	// Token: 0x04003491 RID: 13457
	[CompilerGenerated]
	[NonSerialized]
	public float Float_6;

	// Token: 0x04003492 RID: 13458
	[CompilerGenerated]
	[NonSerialized]
	public int Int_0;

	// Token: 0x04003493 RID: 13459
	[CompilerGenerated]
	[NonSerialized]
	public Player Player_0;

	// Token: 0x04003494 RID: 13460
	[CompilerGenerated]
	[NonSerialized]
	public HealthEffects HealthEffects_0;

	// Token: 0x04003495 RID: 13461
	[CompilerGenerated]
	[NonSerialized]
	public float Float_7;

	// Token: 0x04003496 RID: 13462
	[CompilerGenerated]
	[NonSerialized]
	public float Float_8;
}
