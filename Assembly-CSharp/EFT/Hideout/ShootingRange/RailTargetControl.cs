using System;
using System.Runtime.CompilerServices;
using Comfort.Common;
using UnityEngine;

namespace EFT.Hideout.ShootingRange
{
	// Token: 0x02001488 RID: 5256
	public class RailTargetControl : InteractiveShootingRange
	{
		// Token: 0x0600A86C RID: 43116 RVA: 0x001E822B File Offset: 0x001E642B
		public override void Disable()
		{
			base.Disable();
			this._sharedTargetControl.Cancel();
		}

		// Token: 0x0600A86D RID: 43117 RVA: 0x001E823E File Offset: 0x001E643E
		public void TurnOnEnergy()
		{
			this.bool_1 = true;
		}

		// Token: 0x0600A86E RID: 43118 RVA: 0x001E8247 File Offset: 0x001E6447
		public void TurnOffEnergy()
		{
			this.bool_1 = false;
			this._sharedTargetControl.Cancel();
		}

		// Token: 0x0600A86F RID: 43119 RVA: 0x004F936C File Offset: 0x004F756C
		public override ActionsReturnClass InteractionStates(HideoutPlayerOwner owner)
		{
			RailTargetControl.Class2025 @class = new RailTargetControl.Class2025();
			@class.owner = owner;
			@class.railTargetControl_0 = this;
			ActionsReturnClass actionsReturnClass = base.InteractionStates(@class.owner);
			if (this._enabled && this.bool_1)
			{
				actionsReturnClass.Actions.Add(new ActionsTypesClass
				{
					Name = string.Format("hideout/Turn on speed {0}".Localized(null), this.bool_0 ? (this.method_6() + 1) : 1),
					Action = new Action(@class.method_0)
				});
				actionsReturnClass.Actions.Add(new ActionsTypesClass
				{
					Name = "hideout/Stop",
					Action = new Action(this.method_2)
				});
				actionsReturnClass.Actions.Add(new ActionsTypesClass
				{
					Name = "hideout/Inspect",
					Action = new Action(this.method_3)
				});
				actionsReturnClass.Actions.Add(new ActionsTypesClass
				{
					Name = "hideout/Fold",
					Action = new Action(this.method_4)
				});
				if (this.actionsReturnClass == null)
				{
					actionsReturnClass.InitSelected();
				}
				else
				{
					int index = this.actionsReturnClass.Actions.IndexOf(this.actionsReturnClass.SelectedAction);
					actionsReturnClass.SelectedAction = actionsReturnClass.Actions[index];
				}
				this.actionsReturnClass = actionsReturnClass;
				return actionsReturnClass;
			}
			return actionsReturnClass;
		}

		// Token: 0x0600A870 RID: 43120 RVA: 0x004F94D0 File Offset: 0x004F76D0
		public void Start()
		{
			this.gclass2469_0 = new GClass2469(this._targets);
			this.gclass2470_0 = new GClass2470(this._targets);
			this.gclass2468_0 = new GClass2468(this._targets);
			this.gclass2467_0 = new GClass2467(this._targets);
			this.vector3_0 = new Vector3[]
			{
				new Vector3(0f, 0f, 0f),
				new Vector3(0f, 0f, 30f),
				new Vector3(0f, 0f, 60f),
				new Vector3(0f, 0f, 90f)
			};
		}

		// Token: 0x0600A871 RID: 43121 RVA: 0x004F959C File Offset: 0x004F779C
		public void method_1()
		{
			RailTargetControl.Struct708 @struct;
			@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
			@struct.railTargetControl_0 = this;
			@struct.int_0 = -1;
			@struct.asyncVoidMethodBuilder_0.Start<RailTargetControl.Struct708>(ref @struct);
		}

		// Token: 0x0600A872 RID: 43122 RVA: 0x004F95D4 File Offset: 0x004F77D4
		public void method_2()
		{
			RailTargetControl.Struct709 @struct;
			@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
			@struct.railTargetControl_0 = this;
			@struct.int_0 = -1;
			@struct.asyncVoidMethodBuilder_0.Start<RailTargetControl.Struct709>(ref @struct);
		}

		// Token: 0x0600A873 RID: 43123 RVA: 0x004F960C File Offset: 0x004F780C
		public void method_3()
		{
			RailTargetControl.Struct707 @struct;
			@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
			@struct.railTargetControl_0 = this;
			@struct.int_0 = -1;
			@struct.asyncVoidMethodBuilder_0.Start<RailTargetControl.Struct707>(ref @struct);
		}

		// Token: 0x0600A874 RID: 43124 RVA: 0x001E825B File Offset: 0x001E645B
		public void method_4()
		{
			if (!this._enabled)
			{
				return;
			}
			this._clickAudio.Play();
			this.method_7();
			base.SetStateUpdateTime();
			this._sharedTargetControl.Run(this.gclass2467_0);
		}

		// Token: 0x0600A875 RID: 43125 RVA: 0x001E828F File Offset: 0x001E648F
		public void method_5()
		{
			if (this.bool_0)
			{
				this.int_1 = this.method_6();
				this.method_8();
			}
			this.bool_0 = true;
			this.method_9();
		}

		// Token: 0x0600A876 RID: 43126 RVA: 0x004F9644 File Offset: 0x004F7844
		public int method_6()
		{
			int num = this.int_1 + 1;
			if (num > 2)
			{
				return 0;
			}
			return num;
		}

		// Token: 0x0600A877 RID: 43127 RVA: 0x001E82B8 File Offset: 0x001E64B8
		public void method_7()
		{
			this.int_1 = 0;
			this.bool_0 = false;
			this.method_8();
			this.method_9();
		}

		// Token: 0x0600A878 RID: 43128 RVA: 0x001E82D4 File Offset: 0x001E64D4
		public void method_8()
		{
			this._targets.SetSpeed(this.int_1);
		}

		// Token: 0x0600A879 RID: 43129 RVA: 0x004F9664 File Offset: 0x004F7864
		public void method_9()
		{
			if (this.bool_0)
			{
				this._switch.localRotation = Quaternion.Euler(this.vector3_0[this.int_1 + 1]);
				return;
			}
			this._switch.localRotation = Quaternion.Euler(this.vector3_0[0]);
		}

		// Token: 0x04008843 RID: 34883
		[Space]
		[SerializeField]
		private RailTargets _targets;

		// Token: 0x04008844 RID: 34884
		[SerializeField]
		private Transform _switch;

		// Token: 0x04008845 RID: 34885
		[Space]
		[SerializeField]
		private SharedTargetControl _sharedTargetControl;

		// Token: 0x04008846 RID: 34886
		[Space]
		[SerializeField]
		private AudioSource _clickAudio;

		// Token: 0x04008847 RID: 34887
		[SerializeField]
		private AudioSource _switchAudio;

		// Token: 0x04008848 RID: 34888
		private ActionsReturnClass actionsReturnClass;

		// Token: 0x04008849 RID: 34889
		private const int int_0 = 2;

		// Token: 0x0400884A RID: 34890
		private int int_1;

		// Token: 0x0400884B RID: 34891
		private bool bool_0;

		// Token: 0x0400884C RID: 34892
		private bool bool_1;

		// Token: 0x0400884D RID: 34893
		private GClass2469 gclass2469_0;

		// Token: 0x0400884E RID: 34894
		private GClass2470 gclass2470_0;

		// Token: 0x0400884F RID: 34895
		private GClass2468 gclass2468_0;

		// Token: 0x04008850 RID: 34896
		private GClass2467 gclass2467_0;

		// Token: 0x04008851 RID: 34897
		private Vector3[] vector3_0;

		// Token: 0x02002E34 RID: 11828
		[CompilerGenerated]
		public class Class2025
		{
			// Token: 0x060135E3 RID: 79331 RVA: 0x0024A62C File Offset: 0x0024882C
			public void method_0()
			{
				HideoutClass instance = Singleton<HideoutClass>.Instance;
				if (instance != null)
				{
					instance.ActivateWeapon(this.owner);
				}
				this.railTargetControl_0.method_1();
			}

			// Token: 0x040100BC RID: 65724
			public HideoutPlayerOwner owner;

			// Token: 0x040100BD RID: 65725
			public RailTargetControl railTargetControl_0;
		}
	}
}
