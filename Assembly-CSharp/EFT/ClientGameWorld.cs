using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.Interactive;
using EFT.InventoryLogic;
using EFT.MovingPlatforms;
using EFT.NetworkPackets;
using EFT.SynchronizableObjects;
using Systems.Effects;
using UnityEngine;

namespace EFT
{
	// Token: 0x02001283 RID: 4739
	public abstract class ClientGameWorld : GameWorld
	{
		// Token: 0x170016B2 RID: 5810
		// (get) Token: 0x060096CE RID: 38606 RVA: 0x001DC29B File Offset: 0x001DA49B
		// (set) Token: 0x060096CF RID: 38607 RVA: 0x001DC2A3 File Offset: 0x001DA4A3
		public SynchronizableObjectLogicProcessorClass ClientSynchronizableObjectLogicProcessor { get; set; }

		// Token: 0x170016B3 RID: 5811
		// (get) Token: 0x060096D0 RID: 38608 RVA: 0x001DC2AC File Offset: 0x001DA4AC
		// (set) Token: 0x060096D1 RID: 38609 RVA: 0x001DC2B4 File Offset: 0x001DA4B4
		public GClass2346 KarmaClientController { get; set; }

		// Token: 0x170016B4 RID: 5812
		// (get) Token: 0x060096D2 RID: 38610 RVA: 0x001DC2BD File Offset: 0x001DA4BD
		public override ulong TotalOutgoingBytes
		{
			get
			{
				return this.ulong_0;
			}
		}

		// Token: 0x170016B5 RID: 5813
		// (get) Token: 0x060096D3 RID: 38611 RVA: 0x001DC2C5 File Offset: 0x001DA4C5
		// (set) Token: 0x060096D4 RID: 38612 RVA: 0x001DC2CD File Offset: 0x001DA4CD
		public float LastServerWorldTime { get; set; }

		// Token: 0x060096D5 RID: 38613 RVA: 0x001DC2D6 File Offset: 0x001DA4D6
		public override SyncObjectProcessorClass SyncObjectProcessorFactory()
		{
			this.ClientSynchronizableObjectLogicProcessor = new SynchronizableObjectLogicProcessorClass();
			return this.ClientSynchronizableObjectLogicProcessor;
		}

		// Token: 0x060096D6 RID: 38614 RVA: 0x004C0AA8 File Offset: 0x004BECA8
		public override void vmethod_0(World world)
		{
			ClientGameWorld.Class1639 @class = new ClientGameWorld.Class1639();
			@class.clientGameWorld_0 = this;
			base.vmethod_0(world);
			@class.clientWorld = (world as ClientWorld);
			if (@class.clientWorld != null)
			{
				@class.clientWorld.OnRpcLampStateChanged += this.method_17;
				this.CompositeDisposable.AddDisposable(new Action(@class.method_0));
				@class.clientWorld.OnRpcWindowHit += this.method_18;
				this.CompositeDisposable.AddDisposable(new Action(@class.method_1));
				return;
			}
			UnityEngine.Debug.LogError("wrong world: " + ((world != null) ? world.ToString() : null));
		}

		// Token: 0x060096D7 RID: 38615 RVA: 0x004C0B58 File Offset: 0x004BED58
		public void method_15(Vector3 pos)
		{
			UnityEngine.Debug.DrawRay(pos + Vector3.up / 4f, Vector3.down / 2f, Color.red, 10f);
			UnityEngine.Debug.DrawRay(pos + Vector3.left / 4f, Vector3.right / 2f, Color.red, 10f);
			UnityEngine.Debug.DrawRay(pos + Vector3.forward / 4f, Vector3.back / 2f, Color.red, 10f);
		}

		// Token: 0x060096D8 RID: 38616 RVA: 0x004C0C00 File Offset: 0x004BEE00
		public override Task PreloadAdditionalData()
		{
			ClientGameWorld.Struct535 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.clientGameWorld_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<ClientGameWorld.Struct535>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x060096D9 RID: 38617 RVA: 0x004C0C44 File Offset: 0x004BEE44
		public Task method_16()
		{
			ClientGameWorld.Struct534 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.clientGameWorld_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<ClientGameWorld.Struct534>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x060096DA RID: 38618 RVA: 0x004C0C88 File Offset: 0x004BEE88
		public void method_17(int netId, Turnable.EState state)
		{
			Turnable turnable;
			if (this.Turnables.TryGetValue(netId, out turnable))
			{
				turnable.Switch(state);
			}
		}

		// Token: 0x060096DB RID: 38619 RVA: 0x004C0CAC File Offset: 0x004BEEAC
		public void method_18(int netId, Vector3 hitPosition)
		{
			WindowBreaker windowBreaker;
			if (this.Windows.TryGetByKey(netId, out windowBreaker))
			{
				WindowBreaker windowBreaker2 = windowBreaker;
				DamageInfoStruct damageInfoStruct = default(DamageInfoStruct);
				damageInfoStruct.HitPoint = hitPosition;
				windowBreaker2.MakeHit(damageInfoStruct, false);
			}
		}

		// Token: 0x060096DC RID: 38620 RVA: 0x004C0CE4 File Offset: 0x004BEEE4
		public override void ShotDelegate(EftBulletClass shotResult)
		{
			if (!shotResult.IsFlyingOutOfTime)
			{
				DamageInfoStruct damageInfo = new DamageInfoStruct(EDamageType.Bullet, shotResult);
				ShotIdStruct shotID = new ShotIdStruct(shotResult.Ammo.Id, shotResult.FragmentIndex);
				ShotInfoClass playerHitInfo = (shotResult.HittedBallisticCollider != null) ? shotResult.HittedBallisticCollider.ApplyHit(damageInfo, shotID) : null;
				AbstractGame instance = Singleton<AbstractGame>.Instance;
				if (instance != null && instance.GameType == EGameType.Offline && shotResult.HittedBallisticCollider.HitType == EHitType.Btr)
				{
					Player alivePlayerByProfileID = Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(shotResult.PlayerProfileID);
					BTRControllerClass btrController = Singleton<GameWorld>.Instance.BtrController;
					if (btrController != null)
					{
						btrController.HitFromPlayer(alivePlayerByProfileID);
					}
				}
				shotResult.AddClientHitPosition(playerHitInfo);
				ExplosiveItemComponentClass itemComponent = shotResult.Ammo.GetItemComponent<ExplosiveItemComponentClass>();
				if (itemComponent != null && shotResult.TimeSinceShot >= itemComponent.Template.FuzeArmTimeSec)
				{
					if (Singleton<Effects>.Instantiated)
					{
						string explosionType = itemComponent.Template.ExplosionType;
						if (!string.IsNullOrEmpty(explosionType) && shotResult.IsFirstHit)
						{
							Singleton<Effects>.Instance.EmitGrenade(explosionType, shotResult.HitPoint, shotResult.HitNormal, (float)(shotResult.IsForwardHit ? 1 : 0));
						}
						if (itemComponent.Template.ShowHitEffectOnExplode)
						{
							Singleton<Effects>.Instance.EffectsCommutator.PlayHitEffect(shotResult, playerHitInfo);
						}
					}
					Grenade.Explosion(null, itemComponent, shotResult.HitPoint, shotResult.Player.iPlayer.ProfileId, base.SharedBallisticsCalculator, shotResult.Weapon, shotResult.HitNormal * 0.08f, false);
					return;
				}
				if (Singleton<Effects>.Instantiated)
				{
					Singleton<Effects>.Instance.EffectsCommutator.PlayHitEffect(shotResult, playerHitInfo);
				}
			}
		}

		// Token: 0x060096DD RID: 38621 RVA: 0x001DC2E9 File Offset: 0x001DA4E9
		public override ShotInfoClass HackShot(DamageInfoStruct damageInfo)
		{
			ShotInfoClass result = base.HackShot(damageInfo);
			if (this._effectsCommutator == null)
			{
				this._effectsCommutator = Singleton<Effects>.Instance.EffectsCommutator;
			}
			this._effectsCommutator.PlayKnifeHitEffect(damageInfo);
			return result;
		}

		// Token: 0x060096DE RID: 38622 RVA: 0x001DC31C File Offset: 0x001DA51C
		public override void OnDestroy()
		{
			Singleton<Effects>.Release(Singleton<Effects>.Instance);
			base.OnDestroy();
		}

		// Token: 0x060096DF RID: 38623 RVA: 0x004C0E78 File Offset: 0x004BF078
		public override void RegisterPlayer(IPlayer iPlayer)
		{
			base.RegisterPlayer(iPlayer);
			ClientPlayer clientPlayer = iPlayer as ClientPlayer;
			if (clientPlayer != null)
			{
				clientPlayer.OnPacketSent += this.method_22;
			}
			Player player = iPlayer as Player;
			if (player != null && this.SpeedLimitsEnabled && (player.PointOfView == EPointOfView.FirstPerson || player.IsYourPlayer || player is ClientPlayer))
			{
				player.MovementContext.CreateSpeedLimiter(this.SpeedLimits);
			}
			BotEventHandler instance = Singleton<BotEventHandler>.Instance;
			AbstractGame instance2 = Singleton<AbstractGame>.Instance;
			if (instance2 != null && instance2.GameType == EGameType.Offline && instance != null)
			{
				instance.OnFlareDelegate += this.method_19;
			}
		}

		// Token: 0x060096E0 RID: 38624 RVA: 0x001DC32E File Offset: 0x001DA52E
		public void method_19(IPlayer iPlayer, Vector3 flarePosition, AmmoTemplate ammoTemplate)
		{
			this.method_21(iPlayer.ProfileId, flarePosition, ammoTemplate);
		}

		// Token: 0x060096E1 RID: 38625 RVA: 0x004C0F24 File Offset: 0x004BF124
		public override void UnregisterPlayer(IPlayer player)
		{
			if (!this.RegisteredPlayers.Contains(player))
			{
				return;
			}
			ClientPlayer clientPlayer = player as ClientPlayer;
			if (clientPlayer != null)
			{
				clientPlayer.OnPacketSent -= this.method_22;
			}
			base.UnregisterPlayer(player);
		}

		// Token: 0x060096E2 RID: 38626 RVA: 0x004C0F64 File Offset: 0x004BF164
		public override void OtherElseWorldTick(float dt)
		{
			base.OtherElseWorldTick(dt);
			if (base.SynchronizableObjectLogicProcessor != null && base.SynchronizableObjectLogicProcessor.AirdropManager != null)
			{
				base.SynchronizableObjectLogicProcessor.AirdropManager.ManualUpdate(dt);
			}
			if (this.ClientSynchronizableObjectLogicProcessor != null && this.ClientSynchronizableObjectLogicProcessor.ServerAirdropManager != null)
			{
				this.ClientSynchronizableObjectLogicProcessor.ServerAirdropManager.ManualUpdate(dt);
			}
		}

		// Token: 0x060096E3 RID: 38627 RVA: 0x004C0FC4 File Offset: 0x004BF1C4
		public override void InitAirdrop(string lootTemplateId = null, bool takeNearbyPoint = false, Vector3 position = default(Vector3))
		{
			GameObject gameObject = this.method_20(takeNearbyPoint, position);
			if (gameObject == null)
			{
				UnityEngine.Debug.LogError("There is no airdrop points here!");
				return;
			}
			SynchronizableObject synchronizableObject = this.ClientSynchronizableObjectLogicProcessor.TakeFromPool(SynchronizableObjectType.AirPlane);
			AirplaneLogicClass airplaneLogicClass = synchronizableObject.Logic as AirplaneLogicClass;
			if (airplaneLogicClass != null && airplaneLogicClass.offlineMode)
			{
				airplaneLogicClass.OfflineServerLogic.ContainerTemplateId = lootTemplateId;
			}
			this.ClientSynchronizableObjectLogicProcessor.InitSyncObject(synchronizableObject, gameObject.transform.position, Vector3.forward, -1);
		}

		// Token: 0x060096E4 RID: 38628 RVA: 0x001DC33E File Offset: 0x001DA53E
		public GameObject method_20(bool takeNearbyPoint = false, Vector3 position = default(Vector3))
		{
			return this.ClientSynchronizableObjectLogicProcessor.ServerAirdropManager.TakeAirdropPoint(takeNearbyPoint, position);
		}

		// Token: 0x060096E5 RID: 38629 RVA: 0x004C103C File Offset: 0x004BF23C
		public void method_21(string profileId, Vector3 flarePosition, AmmoTemplate ammoTemplate)
		{
			if (!ammoTemplate.ContainsType(FlareEventType.Airdrop))
			{
				return;
			}
			AirdropEventClass serverAirdropManager = this.ClientSynchronizableObjectLogicProcessor.ServerAirdropManager;
			if (serverAirdropManager != null)
			{
				serverAirdropManager.FlareSuccessEventHandler(profileId, flarePosition, ammoTemplate.AirDropTemplateId);
			}
		}

		// Token: 0x060096E6 RID: 38630 RVA: 0x004C1070 File Offset: 0x004BF270
		public void LateUpdate()
		{
			MovingPlatform.GClass3596[] platformAdapters = this.PlatformAdapters;
			for (int i = 0; i < platformAdapters.Length; i++)
			{
				platformAdapters[i].ApplyStoredPackets();
			}
		}

		// Token: 0x060096E7 RID: 38631 RVA: 0x001DC352 File Offset: 0x001DA552
		public void method_22(ClientPlayer player, int bytes, ulong totalBytes)
		{
			this.ulong_0 += (ulong)((long)bytes);
		}

		// Token: 0x060096E8 RID: 38632 RVA: 0x001DC363 File Offset: 0x001DA563
		public override void SpawnLootCorpse(GClass1402 lootItem)
		{
			base.SpawnLootCorpse<ObservedCorpse>(lootItem);
		}

		// Token: 0x060096E9 RID: 38633 RVA: 0x001DC36C File Offset: 0x001DA56C
		public override void Dispose()
		{
			base.Dispose();
			GClass2346 karmaClientController = this.KarmaClientController;
			if (karmaClientController == null)
			{
				return;
			}
			karmaClientController.Dispose();
		}

		// Token: 0x060096EA RID: 38634 RVA: 0x001DC384 File Offset: 0x001DA584
		public ClientGameWorld()
		{
		}

		// Token: 0x060096EB RID: 38635 RVA: 0x001DC38C File Offset: 0x001DA58C
		[CompilerGenerated]
		[DebuggerHidden]
		public Task method_23()
		{
			return base.PreloadAdditionalData();
		}

		// Token: 0x04007C4E RID: 31822
		[CompilerGenerated]
		private SynchronizableObjectLogicProcessorClass synchronizableObjectLogicProcessorClass;

		// Token: 0x04007C4F RID: 31823
		[CompilerGenerated]
		private GClass2346 gclass2346_0;

		// Token: 0x04007C50 RID: 31824
		private ulong ulong_0;

		// Token: 0x04007C51 RID: 31825
		[CompilerGenerated]
		private float float_0;

		// Token: 0x02002BDD RID: 11229
		[CompilerGenerated]
		public class Class1639
		{
			// Token: 0x06012EC7 RID: 77511 RVA: 0x00245AA1 File Offset: 0x00243CA1
			public void method_0()
			{
				this.clientWorld.OnRpcLampStateChanged -= this.clientGameWorld_0.method_17;
			}

			// Token: 0x06012EC8 RID: 77512 RVA: 0x00245ABF File Offset: 0x00243CBF
			public void method_1()
			{
				this.clientWorld.OnRpcWindowHit -= this.clientGameWorld_0.method_18;
			}

			// Token: 0x0400F7C3 RID: 63427
			public ClientWorld clientWorld;

			// Token: 0x0400F7C4 RID: 63428
			public ClientGameWorld clientGameWorld_0;
		}
	}
}
