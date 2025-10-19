using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.CameraControl;

namespace EFT
{
	// Token: 0x0200110C RID: 4364
	public class PortableRangeFinderController : Player.UsableItemController
	{
		// Token: 0x060087C5 RID: 34757 RVA: 0x00491D64 File Offset: 0x0048FF64
		public override Dictionary<Type, Player.ItemHandsController.OperationFactoryDelegate> GetOperationFactoryDelegates()
		{
			return new Dictionary<Type, Player.ItemHandsController.OperationFactoryDelegate>
			{
				{
					typeof(PortableRangeFinderController.Class1306),
					new Player.ItemHandsController.OperationFactoryDelegate(this.method_15)
				},
				{
					typeof(PortableRangeFinderController.Class1300),
					new Player.ItemHandsController.OperationFactoryDelegate(this.method_16)
				},
				{
					typeof(PortableRangeFinderController.Class1303),
					new Player.ItemHandsController.OperationFactoryDelegate(this.method_17)
				},
				{
					typeof(PortableRangeFinderController.Class1297),
					new Player.ItemHandsController.OperationFactoryDelegate(this.method_18)
				}
			};
		}

		// Token: 0x060087C6 RID: 34758 RVA: 0x00491DE8 File Offset: 0x0048FFE8
		public override void vmethod_0(Player player, WeaponPrefab weaponPrefab)
		{
			base.vmethod_0(player, weaponPrefab);
			this.opticSight_0 = weaponPrefab.GetComponentInChildren<OpticSight>();
			this.tacticalRangeFinderController_0 = this.opticSight_0.GetComponentInChildren<TacticalRangeFinderController>(true);
			player.ProceduralWeaponAnimation.ManualSetVariables(2f, 0f, 0f, 0f);
			base.method_6();
			this.gclass2086_0.AfterGetFromPoolInit(player.ProceduralWeaponAnimation, null, player.IsYourPlayer);
			BaseSoundPlayer component = this._controllerObject.GetComponent<BaseSoundPlayer>();
			if (component != null)
			{
				component.Init(this, player.PlayerBones.WeaponRoot, player);
			}
		}

		// Token: 0x060087C7 RID: 34759 RVA: 0x001D25FD File Offset: 0x001D07FD
		public override void vmethod_2(EPlayerState previousstate, EPlayerState nextstate)
		{
		}

		// Token: 0x060087C8 RID: 34760 RVA: 0x001D25FF File Offset: 0x001D07FF
		public override void vmethod_1(Action callback)
		{
			base.InitiateOperation<PortableRangeFinderController.Class1306>().Start(callback);
		}

		// Token: 0x060087CA RID: 34762 RVA: 0x001D2615 File Offset: 0x001D0815
		[CompilerGenerated]
		public Player.BaseAnimationOperationClass method_15()
		{
			return new PortableRangeFinderController.Class1306(this);
		}

		// Token: 0x060087CB RID: 34763 RVA: 0x001D261D File Offset: 0x001D081D
		[CompilerGenerated]
		public Player.BaseAnimationOperationClass method_16()
		{
			return new PortableRangeFinderController.Class1300(this);
		}

		// Token: 0x060087CC RID: 34764 RVA: 0x001D2625 File Offset: 0x001D0825
		[CompilerGenerated]
		public Player.BaseAnimationOperationClass method_17()
		{
			return new PortableRangeFinderController.Class1303(this);
		}

		// Token: 0x060087CD RID: 34765 RVA: 0x001D262D File Offset: 0x001D082D
		[CompilerGenerated]
		public Player.BaseAnimationOperationClass method_18()
		{
			return new PortableRangeFinderController.Class1297(this);
		}

		// Token: 0x04007137 RID: 28983
		private const float float_3 = 2f;

		// Token: 0x04007138 RID: 28984
		private OpticSight opticSight_0;

		// Token: 0x04007139 RID: 28985
		private TacticalRangeFinderController tacticalRangeFinderController_0;

		// Token: 0x020029FE RID: 10750
		public class Class1297 : Player.UsableItemController.Class1293
		{
			// Token: 0x0601284A RID: 75850 RVA: 0x002417C4 File Offset: 0x0023F9C4
			public Class1297(PortableRangeFinderController controller) : base(controller)
			{
			}

			// Token: 0x0601284B RID: 75851 RVA: 0x002417CD File Offset: 0x0023F9CD
			public override void SetAiming(bool isAiming)
			{
				base.SetAiming(isAiming);
				if (this.Player_0.PointOfView == EPointOfView.FirstPerson)
				{
					PortableRangeFinderController portableRangeFinderController = this.UsableItemController_0 as PortableRangeFinderController;
					portableRangeFinderController.opticSight_0.enabled = isAiming;
					portableRangeFinderController.tacticalRangeFinderController_0.gameObject.SetActive(isAiming);
				}
			}

			// Token: 0x0601284C RID: 75852 RVA: 0x0024180A File Offset: 0x0023FA0A
			public override void vmethod_0()
			{
				this.UsableItemController_0.InitiateOperation<PortableRangeFinderController.Class1300>().Start();
			}
		}

		// Token: 0x020029FF RID: 10751
		public class Class1295 : Player.UsableItemController.Class1294
		{
			// Token: 0x0601284D RID: 75853 RVA: 0x0024181C File Offset: 0x0023FA1C
			public Class1295(PortableRangeFinderController controller) : base(controller)
			{
			}
		}

		// Token: 0x02002A00 RID: 10752
		public class Class1300 : Player.UsableItemController.Class1299
		{
			// Token: 0x0601284E RID: 75854 RVA: 0x00241825 File Offset: 0x0023FA25
			public Class1300(PortableRangeFinderController controller) : base(controller)
			{
			}

			// Token: 0x0601284F RID: 75855 RVA: 0x0024182E File Offset: 0x0023FA2E
			public override void SetAiming(bool isAiming)
			{
				base.SetAiming(isAiming);
				if (this.Player_0.PointOfView == EPointOfView.FirstPerson)
				{
					PortableRangeFinderController portableRangeFinderController = this.UsableItemController_0 as PortableRangeFinderController;
					portableRangeFinderController.opticSight_0.enabled = isAiming;
					portableRangeFinderController.tacticalRangeFinderController_0.gameObject.SetActive(isAiming);
				}
			}

			// Token: 0x06012850 RID: 75856 RVA: 0x0024186B File Offset: 0x0023FA6B
			public override void HideWeapon(Action onHidden, bool fastDrop)
			{
				this.State = Player.EOperationState.Finished;
				this.UsableItemController_0.InitiateOperation<PortableRangeFinderController.Class1303>().Start(onHidden, fastDrop);
			}

			// Token: 0x06012851 RID: 75857 RVA: 0x00241886 File Offset: 0x0023FA86
			public override void vmethod_0(GInterface443 oneItemOperation, Callback callback)
			{
				this.UsableItemController_0.InitiateOperation<PortableRangeFinderController.Class1297>().Start(oneItemOperation.Item1, callback);
			}
		}

		// Token: 0x02002A01 RID: 10753
		public class Class1303 : Player.UsableItemController.Class1302
		{
			// Token: 0x06012852 RID: 75858 RVA: 0x0024189F File Offset: 0x0023FA9F
			public Class1303(PortableRangeFinderController controller) : base(controller)
			{
			}

			// Token: 0x06012853 RID: 75859 RVA: 0x002418A8 File Offset: 0x0023FAA8
			public override void Start(Action onHidden, bool fastDrop)
			{
				base.Start(onHidden, fastDrop);
				PortableRangeFinderController portableRangeFinderController = this.UsableItemController_0 as PortableRangeFinderController;
				portableRangeFinderController.opticSight_0.enabled = false;
				portableRangeFinderController.tacticalRangeFinderController_0.gameObject.SetActive(false);
			}
		}

		// Token: 0x02002A02 RID: 10754
		public class Class1306 : Player.UsableItemController.Class1305
		{
			// Token: 0x06012854 RID: 75860 RVA: 0x002418D9 File Offset: 0x0023FAD9
			public Class1306(PortableRangeFinderController controller) : base(controller)
			{
			}

			// Token: 0x06012855 RID: 75861 RVA: 0x00689A58 File Offset: 0x00687C58
			public override void vmethod_0()
			{
				PortableRangeFinderController.Class1300 @class = this.UsableItemController_0.InitiateOperation<PortableRangeFinderController.Class1300>();
				@class.Start();
				this.Action_1();
				if (this.Action_0 != null)
				{
					@class.HideWeapon(this.Action_0, this.Bool_0);
				}
			}

			// Token: 0x06012856 RID: 75862 RVA: 0x002418E2 File Offset: 0x0023FAE2
			public override void SetLeftStanceAnimOnStartOperation()
			{
				this.Player_0.MovementContext.LeftStanceController.DisableLeftStanceAnimFromHandsAction();
			}
		}
	}
}
