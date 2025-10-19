using System;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using UnityEngine;

namespace EFT.Hideout.ShootingRange
{
	// Token: 0x02001487 RID: 5255
	public class PopperTargetControl : InteractiveShootingRange
	{
		// Token: 0x0600A856 RID: 43094 RVA: 0x001E803D File Offset: 0x001E623D
		public override void Disable()
		{
			base.Disable();
			this._sharedTargetControl.Cancel();
		}

		// Token: 0x0600A857 RID: 43095 RVA: 0x001E8050 File Offset: 0x001E6250
		public void TurnOnEnergy()
		{
			this.bool_0 = true;
		}

		// Token: 0x0600A858 RID: 43096 RVA: 0x001E8059 File Offset: 0x001E6259
		public void TurnOffEnergy()
		{
			this.bool_0 = false;
			this._sharedTargetControl.Cancel();
		}

		// Token: 0x0600A859 RID: 43097 RVA: 0x004F9014 File Offset: 0x004F7214
		public override ActionsReturnClass InteractionStates(HideoutPlayerOwner owner)
		{
			PopperTargetControl.Class2024 @class = new PopperTargetControl.Class2024();
			@class.owner = owner;
			@class.popperTargetControl_0 = this;
			ActionsReturnClass actionsReturnClass = base.InteractionStates(@class.owner);
			if (this._enabled && this.bool_0)
			{
				if (this.gclass2471_0.Disabled)
				{
					actionsReturnClass.Actions.Add(new ActionsTypesClass
					{
						Name = "hideout/Turn on training",
						Action = new Action(@class.method_0)
					});
				}
				else
				{
					actionsReturnClass.Actions.Add(new ActionsTypesClass
					{
						Name = "hideout/Turn off training",
						Action = new Action(this.method_9)
					});
				}
				if (this.gclass2463_0.Disabled)
				{
					actionsReturnClass.Actions.Add(new ActionsTypesClass
					{
						Name = "hideout/Turn on poppers",
						Action = new Action(@class.method_1)
					});
				}
				else
				{
					actionsReturnClass.Actions.Add(new ActionsTypesClass
					{
						Name = "hideout/Turn off poppers",
						Action = new Action(this.method_12)
					});
				}
				if (this.bool_1)
				{
					actionsReturnClass.Actions.Add(new ActionsTypesClass
					{
						Name = "hideout/Unfold poppers",
						Action = new Action(this.method_14)
					});
				}
				else
				{
					actionsReturnClass.Actions.Add(new ActionsTypesClass
					{
						Name = "hideout/Fold poppers",
						Action = new Action(this.method_13)
					});
				}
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

		// Token: 0x0600A85A RID: 43098 RVA: 0x004F91D8 File Offset: 0x004F73D8
		public void Start()
		{
			this.gclass2463_0 = new GClass2463(this._popperTargets, this._popperTargetStandSettings);
			this.gclass2471_0 = new GClass2471(this._railTargets, this._popperTargets, this._shootTrainingSettings);
			this.gclass2462_0 = new GClass2462(this._popperTargets);
			this.gclass2464_0 = new GClass2464(this._popperTargets);
			this.gclass2463_0.OnStart(new Action(this.method_1));
			this.gclass2463_0.OnComplete(new Action(this.method_2));
			this.gclass2463_0.OnCancel(new Action(this.method_2));
			this.gclass2471_0.OnStart(new Action(this.method_3));
			this.gclass2471_0.OnComplete(new Action(this.method_5));
			this.gclass2471_0.OnCancel(new Action(this.method_4));
			this.gclass2462_0.OnStart(new Action(this.method_6));
			this.gclass2464_0.OnStart(new Action(this.method_1));
			HideoutClass instance = Singleton<HideoutClass>.Instance;
			this.int_0 = ((instance != null) ? instance.GetShootingRangeScore() : 0);
			this.method_11();
		}

		// Token: 0x0600A85B RID: 43099 RVA: 0x001E806D File Offset: 0x001E626D
		public void method_1()
		{
			this.bool_1 = false;
			base.SetStateUpdateTime();
		}

		// Token: 0x0600A85C RID: 43100 RVA: 0x001E807C File Offset: 0x001E627C
		public void method_2()
		{
			base.SetStateUpdateTime();
		}

		// Token: 0x0600A85D RID: 43101 RVA: 0x004F9310 File Offset: 0x004F7510
		public void method_3()
		{
			float duration = this._shootTrainingSettings.Phases.Sum(new Func<GClass2471.PhaseSetting, float>(PopperTargetControl.Class2023.class2023_0.method_0));
			this._shootingScoreInterface.StartCountdown(this._shootTrainingSettings.Delay, duration);
			this.method_1();
		}

		// Token: 0x0600A85E RID: 43102 RVA: 0x001E8084 File Offset: 0x001E6284
		public void method_4()
		{
			this._shootingScoreInterface.StopCountdown();
			this.method_7();
			this.method_2();
		}

		// Token: 0x0600A85F RID: 43103 RVA: 0x001E809D File Offset: 0x001E629D
		public void method_5()
		{
			this._shootingScoreInterface.StopCountdown();
			this.method_7();
			this.method_2();
		}

		// Token: 0x0600A860 RID: 43104 RVA: 0x001E80B6 File Offset: 0x001E62B6
		public void method_6()
		{
			this.bool_1 = true;
			base.SetStateUpdateTime();
		}

		// Token: 0x0600A861 RID: 43105 RVA: 0x001E80C5 File Offset: 0x001E62C5
		public void method_7()
		{
			if (this.int_0 >= this.gclass2471_0.Score())
			{
				return;
			}
			this.int_0 = this.gclass2471_0.Score();
			Singleton<HideoutClass>.Instance.SetShootingRangeScore(this.int_0);
		}

		// Token: 0x0600A862 RID: 43106 RVA: 0x001E80FC File Offset: 0x001E62FC
		public void Update()
		{
			this._shootingScoreInterface.SetBestScore(this.int_0);
			this._shootingScoreInterface.SetCurrentScore(this.gclass2471_0.Score());
		}

		// Token: 0x0600A863 RID: 43107 RVA: 0x001E8125 File Offset: 0x001E6325
		public void method_8()
		{
			if (!this._enabled)
			{
				return;
			}
			this._clickAudio.Play();
			this._sharedTargetControl.Run(this.gclass2471_0);
		}

		// Token: 0x0600A864 RID: 43108 RVA: 0x001E814D File Offset: 0x001E634D
		public void method_9()
		{
			this._clickAudio.Play();
			this._sharedTargetControl.Complete();
		}

		// Token: 0x0600A865 RID: 43109 RVA: 0x001E8166 File Offset: 0x001E6366
		public void method_10()
		{
			if (!this._enabled)
			{
				return;
			}
			this._clickAudio.Play();
			this._sharedTargetControl.Run(this.gclass2463_0);
		}

		// Token: 0x0600A866 RID: 43110 RVA: 0x001E818E File Offset: 0x001E638E
		public void method_11()
		{
			this._sharedTargetControl.Run(this.gclass2463_0);
		}

		// Token: 0x0600A867 RID: 43111 RVA: 0x001E81A2 File Offset: 0x001E63A2
		public void method_12()
		{
			this._clickAudio.Play();
			this._sharedTargetControl.Complete();
		}

		// Token: 0x0600A868 RID: 43112 RVA: 0x001E81BB File Offset: 0x001E63BB
		public void method_13()
		{
			if (!this._enabled)
			{
				return;
			}
			this._clickAudio.Play();
			this._sharedTargetControl.Run(this.gclass2462_0);
		}

		// Token: 0x0600A869 RID: 43113 RVA: 0x001E81E3 File Offset: 0x001E63E3
		public void method_14()
		{
			if (!this._enabled)
			{
				return;
			}
			this._clickAudio.Play();
			this._sharedTargetControl.Run(this.gclass2464_0);
		}

		// Token: 0x0600A86A RID: 43114 RVA: 0x001E820B File Offset: 0x001E640B
		public void OnDestroy()
		{
			this.gclass2471_0.Destroy();
			this.gclass2463_0.Destroy();
		}

		// Token: 0x04008834 RID: 34868
		[Space]
		[SerializeField]
		private RailTargets _railTargets;

		// Token: 0x04008835 RID: 34869
		[SerializeField]
		private PopperTargets _popperTargets;

		// Token: 0x04008836 RID: 34870
		[Space]
		[SerializeField]
		private SharedTargetControl _sharedTargetControl;

		// Token: 0x04008837 RID: 34871
		[SerializeField]
		private GClass2463.Setting _popperTargetStandSettings;

		// Token: 0x04008838 RID: 34872
		[SerializeField]
		private GClass2471.Setting _shootTrainingSettings;

		// Token: 0x04008839 RID: 34873
		[Space]
		[SerializeField]
		private ShootingScoreInterface _shootingScoreInterface;

		// Token: 0x0400883A RID: 34874
		[SerializeField]
		private AudioSource _clickAudio;

		// Token: 0x0400883B RID: 34875
		private GClass2463 gclass2463_0;

		// Token: 0x0400883C RID: 34876
		private GClass2471 gclass2471_0;

		// Token: 0x0400883D RID: 34877
		private GClass2462 gclass2462_0;

		// Token: 0x0400883E RID: 34878
		private GClass2464 gclass2464_0;

		// Token: 0x0400883F RID: 34879
		private ActionsReturnClass actionsReturnClass;

		// Token: 0x04008840 RID: 34880
		private bool bool_0;

		// Token: 0x04008841 RID: 34881
		private bool bool_1;

		// Token: 0x04008842 RID: 34882
		private int int_0;

		// Token: 0x02002E32 RID: 11826
		[CompilerGenerated]
		[Serializable]
		public class Class2023
		{
			// Token: 0x060135DE RID: 79326 RVA: 0x0024A5CE File Offset: 0x002487CE
			public float method_0(GClass2471.PhaseSetting v)
			{
				return v.Duration;
			}

			// Token: 0x040100B8 RID: 65720
			public static readonly PopperTargetControl.Class2023 class2023_0 = new PopperTargetControl.Class2023();

			// Token: 0x040100B9 RID: 65721
			public static Func<GClass2471.PhaseSetting, float> func_0;
		}

		// Token: 0x02002E33 RID: 11827
		[CompilerGenerated]
		public class Class2024
		{
			// Token: 0x060135E0 RID: 79328 RVA: 0x0024A5DE File Offset: 0x002487DE
			public void method_0()
			{
				HideoutClass instance = Singleton<HideoutClass>.Instance;
				if (instance != null)
				{
					instance.ActivateWeapon(this.owner);
				}
				this.popperTargetControl_0.method_8();
			}

			// Token: 0x060135E1 RID: 79329 RVA: 0x0024A601 File Offset: 0x00248801
			public void method_1()
			{
				HideoutClass instance = Singleton<HideoutClass>.Instance;
				if (instance != null)
				{
					instance.ActivateWeapon(this.owner);
				}
				this.popperTargetControl_0.method_10();
			}

			// Token: 0x040100BA RID: 65722
			public HideoutPlayerOwner owner;

			// Token: 0x040100BB RID: 65723
			public PopperTargetControl popperTargetControl_0;
		}
	}
}
