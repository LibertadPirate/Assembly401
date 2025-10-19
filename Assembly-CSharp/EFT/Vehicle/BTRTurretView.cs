using System;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.NextObservedPlayer;
using UnityEngine;

namespace EFT.Vehicle
{
	// Token: 0x02001B68 RID: 7016
	public class BTRTurretView : MonoBehaviour
	{
		// Token: 0x0600D53E RID: 54590 RVA: 0x00205216 File Offset: 0x00203416
		public void Start()
		{
			this.float_0 = base.transform.localEulerAngles.y;
			this.float_1 = this.gunsBlockRoot.localEulerAngles.x;
		}

		// Token: 0x0600D53F RID: 54591 RVA: 0x00205244 File Offset: 0x00203444
		public void Update()
		{
			this.method_0();
		}

		// Token: 0x0600D540 RID: 54592 RVA: 0x00574A78 File Offset: 0x00572C78
		public void method_0()
		{
			Quaternion localRotation = base.transform.localRotation;
			Quaternion localRotation2 = this.gunsBlockRoot.localRotation;
			Vector3 localEulerAngles = base.transform.localEulerAngles;
			Vector3 localEulerAngles2 = this.gunsBlockRoot.localEulerAngles;
			localEulerAngles.y = this.float_0;
			localEulerAngles2.x = this.float_1;
			base.transform.localEulerAngles = localEulerAngles;
			this.gunsBlockRoot.localEulerAngles = localEulerAngles2;
			base.transform.localRotation = Quaternion.Lerp(localRotation, base.transform.localRotation, 0.5f);
			this.gunsBlockRoot.localRotation = Quaternion.Lerp(localRotation2, this.gunsBlockRoot.localRotation, 0.5f);
		}

		// Token: 0x0600D541 RID: 54593 RVA: 0x00574B2C File Offset: 0x00572D2C
		public void AttachBot(int btrBotId)
		{
			if (Singleton<AbstractGame>.Instance != null && Singleton<AbstractGame>.Instance.GameType != EGameType.Offline)
			{
				if (!this.valueTuple_0.Item2 && !this.method_7(btrBotId))
				{
					return;
				}
				if (this.valueTuple_0.Item1 == null)
				{
					return;
				}
				this.valueTuple_0.Item1.Transform.Original.position = this.BotRoot.position;
				this.valueTuple_0.Item1.SetWeaponRoot(this.GunRoot);
				WeaponPrefab weaponPrefab;
				Transform transform;
				if (this.method_1(this.valueTuple_0.Item1, out weaponPrefab, out transform))
				{
					weaponPrefab.transform.SetPositionAndRotation(this.GunRoot.position, this.GunRoot.rotation);
					transform.SetPositionAndRotation(this.GunRoot.position, this.GunRoot.rotation);
				}
				if (this.valueTuple_0.Item1.ObservedPlayerController.HandsController.InReloadOperation)
				{
					this.method_4(this.valueTuple_0.Item1);
					return;
				}
			}
			else
			{
				if (!this.valueTuple_1.Item2 && !this.method_7(btrBotId))
				{
					return;
				}
				if (this.valueTuple_1.Item1 == null)
				{
					return;
				}
				if (Singleton<AbstractGame>.Instance.GameType != EGameType.Offline)
				{
					this.valueTuple_1.Item1.Transform.Original.position = this.BotRoot.position;
				}
				this.valueTuple_1.Item1.SetWeaponRoot(this.GunRoot);
				WeaponPrefab weaponPrefab2;
				Transform transform2;
				if (this.method_2(this.valueTuple_1.Item1, out weaponPrefab2, out transform2))
				{
					weaponPrefab2.transform.SetPositionAndRotation(this.GunRoot.position, this.GunRoot.rotation);
					transform2.SetPositionAndRotation(this.GunRoot.position, this.GunRoot.rotation);
				}
				if ((this.valueTuple_1.Item1.HandsController as Player.FirearmController).IsInReloadOperation())
				{
					this.method_5(this.valueTuple_1.Item1);
				}
			}
		}

		// Token: 0x0600D542 RID: 54594 RVA: 0x00574D38 File Offset: 0x00572F38
		public bool method_1(ObservedPlayerView player, out WeaponPrefab weaponPrefab, out Transform weapon)
		{
			ObservedPlayerControllerClass observedPlayerController = player.ObservedPlayerController;
			WeaponPrefab weaponPrefab2;
			if (observedPlayerController == null)
			{
				weaponPrefab2 = null;
			}
			else
			{
				HandsControllerClass handsController = observedPlayerController.HandsController;
				weaponPrefab2 = ((handsController != null) ? handsController.CurrentWeaponPrefab : null);
			}
			weaponPrefab = weaponPrefab2;
			weapon = null;
			if (weaponPrefab == null)
			{
				return false;
			}
			weapon = weaponPrefab.Hierarchy.GetTransform(ECharacterWeaponBones.weapon);
			return weapon != null;
		}

		// Token: 0x0600D543 RID: 54595 RVA: 0x00574D8C File Offset: 0x00572F8C
		public bool method_2(LocalPlayer player, out WeaponPrefab weaponPrefab, out Transform weapon)
		{
			Player.FirearmController firearmController = player.HandsController as Player.FirearmController;
			weaponPrefab = firearmController.weaponManagerClass.WeaponPrefab.GetComponentInChildren<WeaponPrefab>();
			weapon = null;
			if (weaponPrefab == null)
			{
				return false;
			}
			weapon = weaponPrefab.Hierarchy.GetTransform(ECharacterWeaponBones.weapon);
			return weapon != null;
		}

		// Token: 0x0600D544 RID: 54596 RVA: 0x00574DE0 File Offset: 0x00572FE0
		public void method_3(ObservedPlayerView player, bool enable)
		{
			WeaponPrefab weaponPrefab;
			Transform transform;
			if (!this.method_1(player, out weaponPrefab, out transform))
			{
				return;
			}
			foreach (object obj in transform)
			{
				Transform transform2 = (Transform)obj;
				foreach (string b in this._gunModsToDisable)
				{
					if (transform2.name == b)
					{
						transform2.gameObject.SetActive(enable);
						break;
					}
				}
			}
		}

		// Token: 0x0600D545 RID: 54597 RVA: 0x00574E80 File Offset: 0x00573080
		public void method_4(ObservedPlayerView player)
		{
			Renderer[] renderers = player.PlayerBody.SlotViews.GetByKey(EquipmentSlot.TacticalVest).Renderers;
			for (int i = 0; i < renderers.Length; i++)
			{
				renderers[i].enabled = false;
			}
		}

		// Token: 0x0600D546 RID: 54598 RVA: 0x00574EBC File Offset: 0x005730BC
		public void method_5(Player player)
		{
			Renderer[] renderers = player.PlayerBody.SlotViews.GetByKey(EquipmentSlot.TacticalVest).Renderers;
			for (int i = 0; i < renderers.Length; i++)
			{
				renderers[i].enabled = false;
			}
		}

		// Token: 0x0600D547 RID: 54599 RVA: 0x00574EF8 File Offset: 0x005730F8
		public void method_6(LocalPlayer player, bool enable)
		{
			WeaponPrefab weaponPrefab;
			Transform transform;
			if (!this.method_2(player, out weaponPrefab, out transform))
			{
				return;
			}
			foreach (object obj in transform)
			{
				Transform transform2 = (Transform)obj;
				foreach (string b in this._gunModsToDisable)
				{
					if (transform2.name == b)
					{
						transform2.gameObject.SetActive(enable);
						break;
					}
				}
			}
		}

		// Token: 0x0600D548 RID: 54600 RVA: 0x00574F98 File Offset: 0x00573198
		public bool method_7(int btrBotId)
		{
			GameWorld instance = Singleton<GameWorld>.Instance;
			if (instance == null)
			{
				return false;
			}
			if (Singleton<AbstractGame>.Instance.GameType != EGameType.Offline)
			{
				ObservedPlayerView observedPlayerView;
				if (!instance.TryGetObservedPlayer(btrBotId, out observedPlayerView))
				{
					return false;
				}
				observedPlayerView.ObservedPlayerController.Culling.Hide();
				this.method_3(observedPlayerView, false);
				this.valueTuple_0 = new ValueTuple<ObservedPlayerView, bool>(observedPlayerView, true);
				return true;
			}
			else
			{
				Player player;
				if (!instance.TryGetAlivePlayer(btrBotId, out player))
				{
					return false;
				}
				LocalPlayer localPlayer = player as LocalPlayer;
				localPlayer.Hide();
				this.method_6(localPlayer, false);
				this.valueTuple_1 = new ValueTuple<LocalPlayer, bool>(localPlayer, true);
				return true;
			}
		}

		// Token: 0x0600D549 RID: 54601 RVA: 0x0020524C File Offset: 0x0020344C
		public void SetTurretRotation(float eulerAngle)
		{
			this.float_0 = eulerAngle;
		}

		// Token: 0x0600D54A RID: 54602 RVA: 0x00205255 File Offset: 0x00203455
		public void SetGunsBlockRotation(float eulerAngle)
		{
			this.float_1 = eulerAngle;
		}

		// Token: 0x0400A495 RID: 42133
		public Transform gunsBlockRoot;

		// Token: 0x0400A496 RID: 42134
		public Transform machineGunRoot;

		// Token: 0x0400A497 RID: 42135
		public Transform machineGunLaunchPoint;

		// Token: 0x0400A498 RID: 42136
		[SerializeField]
		private string[] _gunModsToDisable = Array.Empty<string>();

		// Token: 0x0400A499 RID: 42137
		public Transform GunRoot;

		// Token: 0x0400A49A RID: 42138
		public Transform BotRoot;

		// Token: 0x0400A49B RID: 42139
		private float float_0;

		// Token: 0x0400A49C RID: 42140
		private float float_1;

		// Token: 0x0400A49D RID: 42141
		public float rotateLerpValue = 0.5f;

		// Token: 0x0400A49E RID: 42142
		[TupleElementNames(new string[]
		{
			"player",
			"initialized"
		})]
		private ValueTuple<ObservedPlayerView, bool> valueTuple_0;

		// Token: 0x0400A49F RID: 42143
		[TupleElementNames(new string[]
		{
			"player",
			"initialized"
		})]
		private ValueTuple<LocalPlayer, bool> valueTuple_1;
	}
}
