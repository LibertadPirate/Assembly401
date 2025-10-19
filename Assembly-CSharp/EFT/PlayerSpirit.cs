using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT
{
	// Token: 0x02001166 RID: 4454
	[DisallowMultipleComponent]
	public class PlayerSpirit : PlayerSpiritBase
	{
		// Token: 0x06008CE2 RID: 36066 RVA: 0x001D6703 File Offset: 0x001D4903
		public override void Init(Player player, Vector3 position, bool isBodyAnimatorUpdating, CharacterControllerSpawner.Mode characterControllerMode, CharacterControllerSpawner.Mode disconnectedCharacterControllerMode)
		{
			base.Init(player, position, isBodyAnimatorUpdating, characterControllerMode, disconnectedCharacterControllerMode);
			this.InitDebugImage();
		}

		// Token: 0x06008CE3 RID: 36067 RVA: 0x004A1098 File Offset: 0x0049F298
		public override void PlayerSync()
		{
			FootprintStruct footprint = base.CreateFootprint();
			base.PlayerSync(footprint, true);
			this.HideUnusedPartOnNextFrame();
		}

		// Token: 0x06008CE4 RID: 36068 RVA: 0x001D6718 File Offset: 0x001D4918
		public void InitDebugImage()
		{
		}

		// Token: 0x06008CE5 RID: 36069 RVA: 0x001D671A File Offset: 0x001D491A
		public void ConnectToPlayerEvents()
		{
			this._player.InventoryController.AddItemEvent += this.InventoryControllerOnAddItemEvent;
		}

		// Token: 0x06008CE6 RID: 36070 RVA: 0x001D6738 File Offset: 0x001D4938
		public void RecheckSwitch()
		{
			this.Switch(base.IsActive);
		}

		// Token: 0x06008CE7 RID: 36071 RVA: 0x004A10BC File Offset: 0x0049F2BC
		public void Switch(bool toSpirit)
		{
			if (toSpirit)
			{
				toSpirit = this.CanSwitchToSpirit();
			}
			if (toSpirit == base.IsActive)
			{
				return;
			}
			if (toSpirit)
			{
				this.TranslateStateToSpirit();
			}
			else
			{
				this.TranslateStateToPlayer();
			}
			base.SetActive(toSpirit);
			this.HideUnusedPart();
			this._player.MouseLook(true);
			if (!toSpirit)
			{
				this._player.ProceduralWeaponAnimation.MotionReact.Reset();
			}
		}

		// Token: 0x06008CE8 RID: 36072 RVA: 0x004A1124 File Offset: 0x0049F324
		public void TranslateStateToPlayer()
		{
			this.TranslateAnimatorState(this._player._animators[0], this.BodyAnimatorWrapper, this._player.BodyUpdateMode);
			this._player._characterController.CopyFields(base.CharacterController);
			this._player.Transform.SyncOriginal();
			this.TranslateAnimatorState(this._player._animators[1], this.ArmsAnimator, this._player.ArmsUpdateMode);
			this._player.MovementContext.SetDirectlyLookRotations(this.LookRotation, this.PreviousLookRotation);
		}

		// Token: 0x06008CE9 RID: 36073 RVA: 0x004A11BC File Offset: 0x0049F3BC
		public void TranslateStateToSpirit()
		{
			this.TranslateAnimatorState(this.BodyAnimatorWrapper, this._player._animators[0], this._player.BodyUpdateMode);
			base.CharacterController.CopyFields(this._player._characterController);
			this._player.Transform.SyncImitators();
			this.TranslateAnimatorState(this.ArmsAnimator, this._player._animators[1], this._player.ArmsUpdateMode);
			this.LookRotation = this._player.MovementContext.Rotation;
			this.PreviousLookRotation = this._player.MovementContext.PreviousRotation;
		}

		// Token: 0x06008CEA RID: 36074 RVA: 0x001D6746 File Offset: 0x001D4946
		public void TranslateAnimatorState(IAnimator animatorRecipient, IAnimator animatorDonor, Player.EUpdateMode updateMode)
		{
			if (updateMode == Player.EUpdateMode.Auto)
			{
				animatorDonor.enabled = false;
			}
			this.TranslateAnimatorState(animatorRecipient, animatorDonor);
			if (updateMode == Player.EUpdateMode.Auto)
			{
				animatorRecipient.enabled = true;
			}
		}

		// Token: 0x06008CEB RID: 36075 RVA: 0x001D6764 File Offset: 0x001D4964
		public bool CanSwitchToSpirit()
		{
			return !this.HasActiveLightMode();
		}

		// Token: 0x06008CEC RID: 36076 RVA: 0x004A1264 File Offset: 0x0049F464
		public void HideUnusedPart()
		{
			if (base.IsActive)
			{
				this._player.PlayerBones.BodyTransform.Original.localPosition = this._player.PlayerBones.BodyTransform.position + this._unseenPlace;
				return;
			}
			this._bodyTransform.localPosition = this._player.PlayerBones.BodyTransform.position + this._unseenPlace;
		}

		// Token: 0x06008CED RID: 36077 RVA: 0x001D6771 File Offset: 0x001D4971
		public void HideUnusedPartOnNextFrame()
		{
			base.StartCoroutine(this.HideUnusedPartOnNextFrameWorker());
		}

		// Token: 0x06008CEE RID: 36078 RVA: 0x001D6780 File Offset: 0x001D4980
		public IEnumerator HideUnusedPartOnNextFrameWorker()
		{
			PlayerSpirit.Class1404 @class = new PlayerSpirit.Class1404(0);
			@class.playerSpirit_0 = this;
			return @class;
		}

		// Token: 0x06008CEF RID: 36079 RVA: 0x004A12E0 File Offset: 0x0049F4E0
		public bool HasActiveLightMode()
		{
			foreach (Slot slot in this._player.InventoryController.Inventory.Equipment.AllSlots.Where(new Func<Slot, bool>(this.method_54)))
			{
				Weapon weapon = slot.ContainedItem as Weapon;
				if (weapon != null && this.HasActiveLightMode(weapon))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06008CF0 RID: 36080 RVA: 0x004A136C File Offset: 0x0049F56C
		public bool HasActiveLightMode(Weapon weapon)
		{
			using (IEnumerator<LightComponent> enumerator = weapon.AllSlots.Select(new Func<Slot, Item>(PlayerSpirit.Class1403.class1403_0.method_0)).GetComponents<LightComponent>().GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.IsActive)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06008CF1 RID: 36081 RVA: 0x004A13EC File Offset: 0x0049F5EC
		public void InventoryControllerOnAddItemEvent(GEventArgs2 addItemEventArgs)
		{
			if (addItemEventArgs.Status != CommandStatus.Succeed)
			{
				return;
			}
			bool flag = false;
			EFT.InventoryLogic.IContainer[] array = addItemEventArgs.Item.GetPathOfContainers().ToArray<EFT.InventoryLogic.IContainer>();
			if (array.Length >= 2)
			{
				Slot slot = array[1] as Slot;
				if (slot != null && this._slotIdsWithVisibleWeapons.Contains(slot.ID))
				{
					flag = true;
				}
			}
			if (flag)
			{
				this.RecheckSwitch();
			}
		}

		// Token: 0x06008CF2 RID: 36082 RVA: 0x001D678F File Offset: 0x001D498F
		public void OnRenderObject()
		{
		}

		// Token: 0x06008CF4 RID: 36084 RVA: 0x001D6791 File Offset: 0x001D4991
		[CompilerGenerated]
		public bool method_54(Slot slot)
		{
			return this._slotIdsWithVisibleWeapons.Contains(slot.ID);
		}

		// Token: 0x0400744C RID: 29772
		protected SpriteRenderer _spiritDebugImage;

		// Token: 0x0400744D RID: 29773
		protected readonly Vector3 _unseenPlace = new Vector3(0f, -1000f, 0f);

		// Token: 0x0400744E RID: 29774
		protected readonly List<string> _slotIdsWithVisibleWeapons = new List<string>
		{
			EquipmentSlot.FirstPrimaryWeapon.ToString(),
			EquipmentSlot.SecondPrimaryWeapon.ToString(),
			EquipmentSlot.Holster.ToString()
		};

		// Token: 0x0400744F RID: 29775
		private int int_0;

		// Token: 0x04007450 RID: 29776
		private const int int_1 = 10;

		// Token: 0x02002A28 RID: 10792
		[CompilerGenerated]
		[Serializable]
		public class Class1403
		{
			// Token: 0x060128C9 RID: 75977 RVA: 0x00241CA5 File Offset: 0x0023FEA5
			public Item method_0(Slot slot)
			{
				return slot.ContainedItem;
			}

			// Token: 0x0400EFC5 RID: 61381
			public static readonly PlayerSpirit.Class1403 class1403_0 = new PlayerSpirit.Class1403();

			// Token: 0x0400EFC6 RID: 61382
			public static Func<Slot, Item> func_0;
		}
	}
}
