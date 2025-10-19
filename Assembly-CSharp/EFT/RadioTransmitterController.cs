using System;
using Comfort.Common;
using EFT.ClientItems.ClientSpecItems;

namespace EFT
{
	// Token: 0x0200110D RID: 4365
	public class RadioTransmitterController : Player.UsableItemController
	{
		// Token: 0x060087CE RID: 34766 RVA: 0x00491E80 File Offset: 0x00490080
		public override void vmethod_0(Player player, WeaponPrefab weaponPrefab)
		{
			base.vmethod_0(player, weaponPrefab);
			if (this.radioTransmitterView_0 == null)
			{
				this.radioTransmitterView_0 = weaponPrefab.GetComponentInChildren<RadioTransmitterView>();
				this.radioTransmitterView_0.Initialiaze(player);
			}
			base.method_6();
			this.gclass2086_0.AfterGetFromPoolInit(player.ProceduralWeaponAnimation, null, player.IsYourPlayer);
			BaseSoundPlayer component = this._controllerObject.GetComponent<BaseSoundPlayer>();
			if (component != null)
			{
				component.Init(this, player.PlayerBones.WeaponRoot, player);
			}
		}

		// Token: 0x060087CF RID: 34767 RVA: 0x001D2635 File Offset: 0x001D0835
		public override void vmethod_2(EPlayerState previousstate, EPlayerState nextstate)
		{
		}

		// Token: 0x060087D0 RID: 34768 RVA: 0x001D2637 File Offset: 0x001D0837
		public override void SetAim(bool value)
		{
		}

		// Token: 0x0400713A RID: 28986
		private RadioTransmitterView radioTransmitterView_0;

		// Token: 0x02002A03 RID: 10755
		public class Class1298 : Player.UsableItemController.Class1293
		{
			// Token: 0x06012857 RID: 75863 RVA: 0x002418F9 File Offset: 0x0023FAF9
			public Class1298(RadioTransmitterController controller) : base(controller)
			{
			}

			// Token: 0x06012858 RID: 75864 RVA: 0x00241902 File Offset: 0x0023FB02
			public override void SetAiming(bool isAiming)
			{
			}

			// Token: 0x06012859 RID: 75865 RVA: 0x00241904 File Offset: 0x0023FB04
			public override void vmethod_0()
			{
				this.UsableItemController_0.InitiateOperation<RadioTransmitterController.Class1301>().Start();
			}
		}

		// Token: 0x02002A04 RID: 10756
		public class Class1296 : Player.UsableItemController.Class1294
		{
			// Token: 0x0601285A RID: 75866 RVA: 0x00241916 File Offset: 0x0023FB16
			public Class1296(RadioTransmitterController controller) : base(controller)
			{
			}
		}

		// Token: 0x02002A05 RID: 10757
		public class Class1301 : Player.UsableItemController.Class1299
		{
			// Token: 0x0601285B RID: 75867 RVA: 0x0024191F File Offset: 0x0023FB1F
			public Class1301(RadioTransmitterController controller) : base(controller)
			{
			}

			// Token: 0x0601285C RID: 75868 RVA: 0x00241928 File Offset: 0x0023FB28
			public override void SetAiming(bool isAiming)
			{
			}

			// Token: 0x0601285D RID: 75869 RVA: 0x0024192A File Offset: 0x0023FB2A
			public override void HideWeapon(Action onHidden, bool fastDrop)
			{
				this.State = Player.EOperationState.Finished;
				this.UsableItemController_0.InitiateOperation<RadioTransmitterController.Class1304>().Start(onHidden, fastDrop);
			}

			// Token: 0x0601285E RID: 75870 RVA: 0x00241945 File Offset: 0x0023FB45
			public override void vmethod_0(GInterface443 oneItemOperation, Callback callback)
			{
				this.UsableItemController_0.InitiateOperation<RadioTransmitterController.Class1298>().Start(oneItemOperation.Item1, callback);
			}
		}

		// Token: 0x02002A06 RID: 10758
		public class Class1304 : Player.UsableItemController.Class1302
		{
			// Token: 0x0601285F RID: 75871 RVA: 0x0024195E File Offset: 0x0023FB5E
			public Class1304(RadioTransmitterController controller) : base(controller)
			{
			}
		}

		// Token: 0x02002A07 RID: 10759
		public class Class1307 : Player.UsableItemController.Class1305
		{
			// Token: 0x06012860 RID: 75872 RVA: 0x00241967 File Offset: 0x0023FB67
			public Class1307(RadioTransmitterController controller) : base(controller)
			{
			}

			// Token: 0x06012861 RID: 75873 RVA: 0x00689A9C File Offset: 0x00687C9C
			public override void vmethod_0()
			{
				RadioTransmitterController.Class1301 @class = this.UsableItemController_0.InitiateOperation<RadioTransmitterController.Class1301>();
				@class.Start();
				this.Action_1();
				if (this.Action_0 != null)
				{
					@class.HideWeapon(this.Action_0, this.Bool_0);
				}
			}

			// Token: 0x06012862 RID: 75874 RVA: 0x00241970 File Offset: 0x0023FB70
			public override void SetLeftStanceAnimOnStartOperation()
			{
				this.Player_0.MovementContext.LeftStanceController.DisableLeftStanceAnimFromHandsAction();
			}
		}
	}
}
