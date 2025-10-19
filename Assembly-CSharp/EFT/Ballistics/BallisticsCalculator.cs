using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.AssetsManager;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.Ballistics
{
	// Token: 0x02001D3E RID: 7486
	public class BallisticsCalculator : MonoBehaviour, ISharedBallisticsCalculator
	{
		// Token: 0x0600E510 RID: 58640 RVA: 0x00210511 File Offset: 0x0020E711
		public static BallisticsCalculator Create(GameObject gameObject, int seed, GDelegate64 shotCallback, bool showDebug = true)
		{
			BallisticsCalculator ballisticsCalculator = gameObject.AddComponent<BallisticsCalculator>();
			ballisticsCalculator.Randoms = new GClass3725(512, seed);
			ballisticsCalculator.gdelegate64_0 = shotCallback;
			ballisticsCalculator.bool_0 = showDebug;
			ballisticsCalculator.predicate_0 = new Predicate<EftBulletClass>(ballisticsCalculator.method_1);
			BallisticCollider defaultHitBody = BallisticsCalculator.DefaultHitBody;
			return ballisticsCalculator;
		}

		// Token: 0x17002789 RID: 10121
		// (get) Token: 0x0600E511 RID: 58641 RVA: 0x00210550 File Offset: 0x0020E750
		// (set) Token: 0x0600E512 RID: 58642 RVA: 0x00210558 File Offset: 0x0020E758
		public GClass3725 Randoms { get; set; }

		// Token: 0x1700278A RID: 10122
		// (get) Token: 0x0600E513 RID: 58643 RVA: 0x005A7048 File Offset: 0x005A5248
		public static BallisticCollider DefaultHitBody
		{
			get
			{
				if (BallisticsCalculator.ballisticCollider_0 == null)
				{
					GameObject gameObject = Singleton<IEasyAssets>.Instance.InstantiateAsset("assets/content/commonprefabs/defaultballisticcollider.bundle");
					gameObject.transform.position = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
					BallisticsCalculator.ballisticCollider_0 = gameObject.GetComponent<BallisticCollider>();
				}
				return BallisticsCalculator.ballisticCollider_0;
			}
		}

		// Token: 0x0600E514 RID: 58644 RVA: 0x005A70A0 File Offset: 0x005A52A0
		public EftBulletClass Shoot_1(AmmoItemClass ammo, Vector3 shotPosition, Vector3 shotDirection, string playerProfileID, Item item, float speedFactor, int fragmentIndex)
		{
			int num = this.int_0;
			this.int_0 = num + 1;
			EftBulletClass eftBulletClass = this.CreateShot(ammo, shotPosition, shotDirection, num, playerProfileID, item, speedFactor, fragmentIndex);
			this.Shoot(eftBulletClass);
			return eftBulletClass;
		}

		// Token: 0x0600E515 RID: 58645 RVA: 0x005A70D8 File Offset: 0x005A52D8
		public EftBulletClass Shoot_1(AmmoItemClass ammo, Vector3 shotPosition, Vector3 shotDirection, int fireIndex, string playerProfileID, Item item, float speedFactor, int fragmentIndex)
		{
			EftBulletClass eftBulletClass = this.CreateShot(ammo, shotPosition, shotDirection, fireIndex, playerProfileID, item, speedFactor, fragmentIndex);
			this.Shoot(eftBulletClass);
			return eftBulletClass;
		}

		// Token: 0x0600E516 RID: 58646 RVA: 0x005A7104 File Offset: 0x005A5304
		public EftBulletClass Shoot_1(AmmoItemClass ammo, Vector3 shotPosition, Vector3 shotDirection, string playerProfileID, Item item, float speedFactor, int fragmentIndex, Transform ammoPrefab, bool needReturnToPool)
		{
			int num = this.int_0;
			this.int_0 = num + 1;
			EftBulletClass eftBulletClass = this.CreateShot(ammo, shotPosition, shotDirection, num, playerProfileID, item, speedFactor, fragmentIndex);
			this.Shoot(eftBulletClass, ammoPrefab, needReturnToPool);
			return eftBulletClass;
		}

		// Token: 0x0600E517 RID: 58647 RVA: 0x005A7140 File Offset: 0x005A5340
		public void ShotMultiProjectileShot(AmmoItemClass ammo, Vector3 shotPosition, Vector3 shotDirection, float speedFactor, List<EftBulletClass> preAllocatedShots, string playerProfileID, Item item)
		{
			preAllocatedShots.Clear();
			this.CreateMultiProjectileShot(ammo, shotPosition, shotDirection, speedFactor, preAllocatedShots, playerProfileID, item);
			for (int i = 0; i < preAllocatedShots.Count; i++)
			{
				this.Shoot(preAllocatedShots[i]);
			}
		}

		// Token: 0x1700278B RID: 10123
		// (get) Token: 0x0600E518 RID: 58648 RVA: 0x00210561 File Offset: 0x0020E761
		public int ActiveShotsCount
		{
			get
			{
				return this.Shots.Count;
			}
		}

		// Token: 0x0600E519 RID: 58649 RVA: 0x0021056E File Offset: 0x0020E76E
		public EftBulletClass GetActiveShot(int shotsIndex)
		{
			return this.Shots[shotsIndex];
		}

		// Token: 0x1700278C RID: 10124
		// (get) Token: 0x0600E51A RID: 58650 RVA: 0x0021057C File Offset: 0x0020E77C
		public BallisticCollider DefaultHitBody
		{
			get
			{
				return BallisticsCalculator.DefaultHitBody;
			}
		}

		// Token: 0x0600E51B RID: 58651 RVA: 0x005A7188 File Offset: 0x005A5388
		public EftBulletClass CreateShot(AmmoItemClass ammo, Vector3 origin, Vector3 direction, int fireIndex, string player, Item weapon, float speedFactor = 1f, int fragmentIndex = 0)
		{
			int num = UnityEngine.Random.Range(0, 512);
			float num2 = ammo.InitialSpeed * speedFactor;
			return EftBulletClass.Create(ammo, fragmentIndex, num, origin, direction, num2, num2, ammo.BulletMassGram, ammo.BulletDiameterMilimeters, (float)ammo.Damage, BallisticsCalculator.GetAmmoPenetrationPower(ammo, num, this.Randoms), ammo.PenetrationChanceObstacle, ammo.RicochetChance, ammo.FragmentationChance, 1f, ammo.MinFragmentsCount, ammo.MaxFragmentsCount, BallisticsCalculator.DefaultHitBody, this.Randoms, ammo.BallisticCoeficient, player, weapon, fireIndex, null, false);
		}

		// Token: 0x0600E51C RID: 58652 RVA: 0x005A7214 File Offset: 0x005A5414
		public void CreateMultiProjectileShot(AmmoItemClass ammo, Vector3 origin, Vector3 direction, float speedFactor, List<EftBulletClass> preallocatedShots, string playerProfileID, Item weapon)
		{
			int projectileCount = ammo.ProjectileCount;
			int num = this.int_0;
			this.int_0 = num + 1;
			int fireIndex = num;
			for (int i = 0; i < projectileCount; i++)
			{
				preallocatedShots.Add(this.CreateShot(ammo, origin, (direction * 100f + ammo.buckshotDispersion * this.Randoms.GetRandomDirection(UnityEngine.Random.Range(0, 512))).normalized, fireIndex, playerProfileID, weapon, speedFactor, i * 2));
			}
		}

		// Token: 0x0600E51D RID: 58653 RVA: 0x00210583 File Offset: 0x0020E783
		public void ManualUpdate(float deltaTime)
		{
			this.method_2(deltaTime);
			this.method_0();
		}

		// Token: 0x0600E51E RID: 58654 RVA: 0x005A729C File Offset: 0x005A549C
		[Conditional("CLIENT")]
		public void method_0()
		{
			foreach (GStruct439 gstruct in this.list_1)
			{
				gstruct.UpdatePosition();
			}
			for (int i = this.list_1.Count - 1; i >= 0; i--)
			{
				GStruct439 gstruct2 = this.list_1[i];
				if (gstruct2.ShotIsFinished() && gstruct2.VisualAmmoGameObject != null && gstruct2.NeedReturnToPool)
				{
					AssetPoolObject.ReturnToPool(gstruct2.VisualAmmoGameObject, false);
					this.list_1.RemoveAt(i);
				}
				if (gstruct2.VisualAmmoGameObject == null)
				{
					this.list_1.RemoveAt(i);
				}
			}
		}

		// Token: 0x0600E51F RID: 58655 RVA: 0x00210592 File Offset: 0x0020E792
		public bool method_1(EftBulletClass shot)
		{
			bool isShotAndParentFinished = shot.IsShotAndParentFinished;
			if (isShotAndParentFinished)
			{
				this.list_0.Add(shot);
			}
			return isShotAndParentFinished;
		}

		// Token: 0x0600E520 RID: 58656 RVA: 0x005A736C File Offset: 0x005A556C
		public void method_2(float simulationTime)
		{
			if (this.Shots != null && this.Shots.Count != 0)
			{
				this.Shots.RemoveAll(this.predicate_0);
				for (int i = 0; i < this.Shots.Count; i++)
				{
					this.queue_0.Enqueue(new BallisticsCalculator.Struct976(simulationTime, this.Shots[i]));
				}
				while (this.queue_0.Count > 0)
				{
					BallisticsCalculator.Struct976 @struct = this.queue_0.Dequeue();
					EftBulletClass shot = @struct.Shot;
					float simulationTime2 = @struct.SimulationTime;
					try
					{
						shot.Tick(simulationTime2);
						if (shot.HasAchievedTarget && !shot.ShotProcessed)
						{
							this.gdelegate64_0(shot);
							shot.ShotProcessed = true;
							for (int j = 0; j < shot.Fragments.Count; j++)
							{
								EftBulletClass eftBulletClass = shot.Fragments[j];
								if (!this.Shots.Contains(eftBulletClass))
								{
									this.Shots.Add(eftBulletClass);
								}
								this.queue_0.Enqueue(new BallisticsCalculator.Struct976(shot.TimeLeftSinceFrameStart, eftBulletClass));
							}
						}
						else if (!this.Shots.Contains(shot))
						{
							this.Shots.Add(shot);
						}
					}
					catch (Exception exception)
					{
						UnityEngine.Debug.LogException(exception);
						if (this.Shots.Remove(shot))
						{
							EftBulletClass.Release(shot);
						}
					}
				}
				for (int k = this.list_0.Count - 1; k >= 0; k--)
				{
					EftBulletClass eftBulletClass2 = this.list_0[k];
					if (eftBulletClass2.AreAllFragmentsFinished)
					{
						this.list_0.RemoveAt(k);
						EftBulletClass.Release(eftBulletClass2);
					}
				}
				return;
			}
		}

		// Token: 0x0600E521 RID: 58657 RVA: 0x005A751C File Offset: 0x005A571C
		public void Shoot(EftBulletClass shot)
		{
			AmmoItemClass ammoItemClass = shot.Ammo as AmmoItemClass;
			if (ammoItemClass != null && ammoItemClass.ShowBullet)
			{
				this.method_3(shot);
			}
			this.Shots.Add(shot);
		}

		// Token: 0x0600E522 RID: 58658 RVA: 0x002105A9 File Offset: 0x0020E7A9
		public void Shoot(EftBulletClass shot, Transform ammoPrefab, bool needReturnToPool)
		{
			this.method_4(shot, ammoPrefab, needReturnToPool);
			this.Shots.Add(shot);
		}

		// Token: 0x0600E523 RID: 58659 RVA: 0x005A7554 File Offset: 0x005A5754
		[Conditional("CLIENT")]
		public void method_3(EftBulletClass shot)
		{
			GameObject gameObject = Singleton<PoolManagerClass>.Instance.CreateItem(shot.Ammo, false);
			gameObject.SetActive(true);
			gameObject.GetComponent<AmmoPoolObject>();
			GStruct439 item = new GStruct439(shot, gameObject.transform, gameObject, true);
			this.list_1.Add(item);
			item.UpdatePosition();
		}

		// Token: 0x0600E524 RID: 58660 RVA: 0x005A75A4 File Offset: 0x005A57A4
		[Conditional("CLIENT")]
		public void method_4(EftBulletClass shot, Transform ammoPrefab, bool needReturnToPool)
		{
			GStruct439 item = new GStruct439(shot, ammoPrefab, ammoPrefab.gameObject, needReturnToPool);
			this.list_1.Add(item);
			item.UpdatePosition();
		}

		// Token: 0x0600E525 RID: 58661 RVA: 0x002105C0 File Offset: 0x0020E7C0
		public void SimulateShot(EftBulletClass shot, float simulationTime, float simulationStep)
		{
			this.method_5(shot, simulationTime, simulationStep);
			EftBulletClass.Release(shot);
		}

		// Token: 0x0600E526 RID: 58662 RVA: 0x002105D1 File Offset: 0x0020E7D1
		public void PreWarmerSimulateShotNoPool(EftBulletClass shot, float simulationTime, float simulationStep)
		{
			this.method_5(shot, simulationTime, simulationStep);
		}

		// Token: 0x0600E527 RID: 58663 RVA: 0x005A75D4 File Offset: 0x005A57D4
		public void method_5(EftBulletClass shot, float simulationTime, float simulationStep)
		{
			this.Shots.Add(shot);
			float num = 0f;
			while (num < simulationTime)
			{
				num += simulationStep;
				this.method_2(simulationStep);
			}
			this.Shots.Remove(shot);
		}

		// Token: 0x0600E528 RID: 58664 RVA: 0x002105DC File Offset: 0x0020E7DC
		public static float GetAmmoPenetrationPower(AmmoItemClass ammo, int randomInt, GInterface470 randoms)
		{
			return randoms.GetNormalDistributedRandomFloat(randomInt, (float)ammo.PenetrationPower, ammo.PenetrationPowerDiviation);
		}

		// Token: 0x0600E529 RID: 58665 RVA: 0x005A7614 File Offset: 0x005A5814
		public void ClearShots()
		{
			foreach (EftBulletClass shot in this.Shots)
			{
				EftBulletClass.Release(shot);
			}
			this.Shots.Clear();
			foreach (EftBulletClass shot2 in this.list_0)
			{
				EftBulletClass.Release(shot2);
			}
			this.list_0.Clear();
		}

		// Token: 0x0400ACE9 RID: 44265
		public const int RND_COUNT = 512;

		// Token: 0x0400ACEA RID: 44266
		private int int_0;

		// Token: 0x0400ACEB RID: 44267
		public List<EftBulletClass> Shots = new List<EftBulletClass>(64);

		// Token: 0x0400ACEC RID: 44268
		private List<EftBulletClass> list_0 = new List<EftBulletClass>(64);

		// Token: 0x0400ACED RID: 44269
		private readonly Queue<BallisticsCalculator.Struct976> queue_0 = new Queue<BallisticsCalculator.Struct976>(64);

		// Token: 0x0400ACEE RID: 44270
		private GDelegate64 gdelegate64_0;

		// Token: 0x0400ACEF RID: 44271
		private readonly List<GStruct439> list_1 = new List<GStruct439>(64);

		// Token: 0x0400ACF0 RID: 44272
		[CompilerGenerated]
		private GClass3725 gclass3725_0;

		// Token: 0x0400ACF1 RID: 44273
		private bool bool_0;

		// Token: 0x0400ACF2 RID: 44274
		private Predicate<EftBulletClass> predicate_0;

		// Token: 0x0400ACF3 RID: 44275
		private static BallisticCollider ballisticCollider_0;

		// Token: 0x02003397 RID: 13207
		public struct Struct976
		{
			// Token: 0x060148BB RID: 84155 RVA: 0x0025708D File Offset: 0x0025528D
			public Struct976(float simulationTime, EftBulletClass shot)
			{
				this.SimulationTime = simulationTime;
				this.Shot = shot;
			}

			// Token: 0x0401135D RID: 70493
			public readonly float SimulationTime;

			// Token: 0x0401135E RID: 70494
			public readonly EftBulletClass Shot;
		}
	}
}
