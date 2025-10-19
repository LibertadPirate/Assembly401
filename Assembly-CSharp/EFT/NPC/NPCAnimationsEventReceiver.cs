using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using AnimationEventSystem;
using UnityEngine;

namespace EFT.NPC
{
	// Token: 0x02001362 RID: 4962
	public class NPCAnimationsEventReceiver : MonoBehaviour, IActorEvents
	{
		// Token: 0x14000251 RID: 593
		// (add) Token: 0x06009ECD RID: 40653 RVA: 0x004DDEE4 File Offset: 0x004DC0E4
		// (remove) Token: 0x06009ECE RID: 40654 RVA: 0x004DDF1C File Offset: 0x004DC11C
		public event Action OnCurrentAnimationEnded
		{
			[CompilerGenerated]
			add
			{
				Action action = this.action_0;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.action_0;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x14000252 RID: 594
		// (add) Token: 0x06009ECF RID: 40655 RVA: 0x004DDF54 File Offset: 0x004DC154
		// (remove) Token: 0x06009ED0 RID: 40656 RVA: 0x004DDF8C File Offset: 0x004DC18C
		public event Action<int, bool> OnNeedChangeObjectVisibility
		{
			[CompilerGenerated]
			add
			{
				Action<int, bool> action = this.action_1;
				Action<int, bool> action2;
				do
				{
					action2 = action;
					Action<int, bool> value2 = (Action<int, bool>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<int, bool>>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<int, bool> action = this.action_1;
				Action<int, bool> action2;
				do
				{
					action2 = action;
					Action<int, bool> value2 = (Action<int, bool>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<int, bool>>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x14000253 RID: 595
		// (add) Token: 0x06009ED1 RID: 40657 RVA: 0x004DDFC4 File Offset: 0x004DC1C4
		// (remove) Token: 0x06009ED2 RID: 40658 RVA: 0x004DDFFC File Offset: 0x004DC1FC
		public event Action<string> OnNeedToPlaySomeSound
		{
			[CompilerGenerated]
			add
			{
				Action<string> action = this.action_2;
				Action<string> action2;
				do
				{
					action2 = action;
					Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<string>>(ref this.action_2, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<string> action = this.action_2;
				Action<string> action2;
				do
				{
					action2 = action;
					Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<string>>(ref this.action_2, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x06009ED3 RID: 40659 RVA: 0x001E19CD File Offset: 0x001DFBCD
		public void Awake()
		{
			this.Initialize(base.GetComponent<Animator>());
		}

		// Token: 0x06009ED4 RID: 40660 RVA: 0x004DE034 File Offset: 0x004DC234
		public void Initialize(Animator npcAnimator)
		{
			this.list_0.Add(this);
			this.ianimator_0 = GClass1445.CreateAnimator(npcAnimator);
			this.animationEventsEmitter_0 = new AnimationEventsEmitter();
			this.animationEventsEmitter_0.SetAnimator(this.ianimator_0, AnimationEventsEmitter.EEmitType.EmitOnAnimatorUpdate, "undefined", false);
			this.animationEventsEmitter_0.OnEventAction += this.method_0;
		}

		// Token: 0x06009ED5 RID: 40661 RVA: 0x001E19DB File Offset: 0x001DFBDB
		public void method_0(int functionHashName, AnimationEventParameter parameters)
		{
			GClass756.AnimatorEventHandler(this.list_0, functionHashName, parameters);
		}

		// Token: 0x06009ED6 RID: 40662 RVA: 0x001E19EA File Offset: 0x001DFBEA
		public void OnCurrentAnimStateEnded()
		{
			Action action = this.action_0;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x06009ED7 RID: 40663 RVA: 0x001E19FC File Offset: 0x001DFBFC
		public void OnSetActiveObject(int objectID)
		{
			Action<int, bool> action = this.action_1;
			if (action == null)
			{
				return;
			}
			action(objectID, true);
		}

		// Token: 0x06009ED8 RID: 40664 RVA: 0x001E1A10 File Offset: 0x001DFC10
		public void OnDeactivateObject(int objectID)
		{
			Action<int, bool> action = this.action_1;
			if (action == null)
			{
				return;
			}
			action(objectID, false);
		}

		// Token: 0x06009ED9 RID: 40665 RVA: 0x001E1A24 File Offset: 0x001DFC24
		public void OnSound(string StringParam)
		{
			Action<string> action = this.action_2;
			if (action == null)
			{
				return;
			}
			action(StringParam);
		}

		// Token: 0x06009EDA RID: 40666 RVA: 0x001E1A37 File Offset: 0x001DFC37
		public void OutUse()
		{
		}

		// Token: 0x06009EDB RID: 40667 RVA: 0x001E1A39 File Offset: 0x001DFC39
		public void OnAddAmmoInChamber()
		{
		}

		// Token: 0x06009EDC RID: 40668 RVA: 0x001E1A3B File Offset: 0x001DFC3B
		public void OnAddAmmoInMag()
		{
		}

		// Token: 0x06009EDD RID: 40669 RVA: 0x001E1A3D File Offset: 0x001DFC3D
		public void OnArm()
		{
		}

		// Token: 0x06009EDE RID: 40670 RVA: 0x001E1A3F File Offset: 0x001DFC3F
		public void OnCook()
		{
		}

		// Token: 0x06009EDF RID: 40671 RVA: 0x001E1A41 File Offset: 0x001DFC41
		public void OnDelAmmoChamber()
		{
		}

		// Token: 0x06009EE0 RID: 40672 RVA: 0x001E1A43 File Offset: 0x001DFC43
		public void OnDelAmmoFromMag()
		{
		}

		// Token: 0x06009EE1 RID: 40673 RVA: 0x001E1A45 File Offset: 0x001DFC45
		public void OnDisarm()
		{
		}

		// Token: 0x06009EE2 RID: 40674 RVA: 0x001E1A47 File Offset: 0x001DFC47
		public void OnFireEnd()
		{
		}

		// Token: 0x06009EE3 RID: 40675 RVA: 0x001E1A49 File Offset: 0x001DFC49
		public void OnFiringBullet()
		{
		}

		// Token: 0x06009EE4 RID: 40676 RVA: 0x001E1A4B File Offset: 0x001DFC4B
		public void OnFoldOff()
		{
		}

		// Token: 0x06009EE5 RID: 40677 RVA: 0x001E1A4D File Offset: 0x001DFC4D
		public void OnFoldOn()
		{
		}

		// Token: 0x06009EE6 RID: 40678 RVA: 0x001E1A4F File Offset: 0x001DFC4F
		public void OnIdleStart()
		{
		}

		// Token: 0x06009EE7 RID: 40679 RVA: 0x001E1A51 File Offset: 0x001DFC51
		public void OnMagHide()
		{
		}

		// Token: 0x06009EE8 RID: 40680 RVA: 0x001E1A53 File Offset: 0x001DFC53
		public void OnMagIn()
		{
		}

		// Token: 0x06009EE9 RID: 40681 RVA: 0x001E1A55 File Offset: 0x001DFC55
		public void OnMagOut()
		{
		}

		// Token: 0x06009EEA RID: 40682 RVA: 0x001E1A57 File Offset: 0x001DFC57
		public void OnMagShow()
		{
		}

		// Token: 0x06009EEB RID: 40683 RVA: 0x001E1A59 File Offset: 0x001DFC59
		public void OnMessageName()
		{
		}

		// Token: 0x06009EEC RID: 40684 RVA: 0x001E1A5B File Offset: 0x001DFC5B
		public void OnMalfunctionOff()
		{
		}

		// Token: 0x06009EED RID: 40685 RVA: 0x001E1A5D File Offset: 0x001DFC5D
		public void OnModChanged()
		{
		}

		// Token: 0x06009EEE RID: 40686 RVA: 0x001E1A5F File Offset: 0x001DFC5F
		public void OnOffBoltCatch()
		{
		}

		// Token: 0x06009EEF RID: 40687 RVA: 0x001E1A61 File Offset: 0x001DFC61
		public void OnOnBoltCatch()
		{
		}

		// Token: 0x06009EF0 RID: 40688 RVA: 0x001E1A63 File Offset: 0x001DFC63
		public void OnPutMagToRig()
		{
		}

		// Token: 0x06009EF1 RID: 40689 RVA: 0x001E1A65 File Offset: 0x001DFC65
		public void OnRemoveShell()
		{
		}

		// Token: 0x06009EF2 RID: 40690 RVA: 0x001E1A67 File Offset: 0x001DFC67
		public void OnReplaceSecondMag()
		{
		}

		// Token: 0x06009EF3 RID: 40691 RVA: 0x001E1A69 File Offset: 0x001DFC69
		public void OnShellEject()
		{
		}

		// Token: 0x06009EF4 RID: 40692 RVA: 0x001E1A6B File Offset: 0x001DFC6B
		public void OnShowAmmo(bool BoolParam)
		{
		}

		// Token: 0x06009EF5 RID: 40693 RVA: 0x001E1A6D File Offset: 0x001DFC6D
		public void OnSoundAtPoint(string StringParam)
		{
		}

		// Token: 0x06009EF6 RID: 40694 RVA: 0x001E1A6F File Offset: 0x001DFC6F
		public void OnStartUtilityOperation()
		{
		}

		// Token: 0x06009EF7 RID: 40695 RVA: 0x001E1A71 File Offset: 0x001DFC71
		public void OnUseSecondMagForReload()
		{
		}

		// Token: 0x06009EF8 RID: 40696 RVA: 0x001E1A73 File Offset: 0x001DFC73
		public void OnWeapIn()
		{
		}

		// Token: 0x06009EF9 RID: 40697 RVA: 0x001E1A75 File Offset: 0x001DFC75
		public void OnWeapOut()
		{
		}

		// Token: 0x06009EFA RID: 40698 RVA: 0x001E1A77 File Offset: 0x001DFC77
		public void OnLauncherAppeared()
		{
		}

		// Token: 0x06009EFB RID: 40699 RVA: 0x001E1A79 File Offset: 0x001DFC79
		public void OnLauncherDisappeared()
		{
		}

		// Token: 0x06009EFC RID: 40700 RVA: 0x001E1A7B File Offset: 0x001DFC7B
		public void OnShowMag()
		{
		}

		// Token: 0x06009EFD RID: 40701 RVA: 0x001E1A7D File Offset: 0x001DFC7D
		public void OnSliderOut()
		{
		}

		// Token: 0x06009EFE RID: 40702 RVA: 0x001E1A7F File Offset: 0x001DFC7F
		public void OnUseProp(bool BoolParam)
		{
		}

		// Token: 0x06009EFF RID: 40703 RVA: 0x001E1A81 File Offset: 0x001DFC81
		public void OnBackpackDrop()
		{
		}

		// Token: 0x06009F00 RID: 40704 RVA: 0x001E1A83 File Offset: 0x001DFC83
		public void OnComboPlanning()
		{
		}

		// Token: 0x06009F01 RID: 40705 RVA: 0x001E1A85 File Offset: 0x001DFC85
		public void OnThirdAction(int objectID)
		{
		}

		// Token: 0x06009F02 RID: 40706 RVA: 0x001E1A87 File Offset: 0x001DFC87
		public void AimReady()
		{
		}

		// Token: 0x06009F03 RID: 40707 RVA: 0x001E1A89 File Offset: 0x001DFC89
		public void IdleReady()
		{
		}

		// Token: 0x06009F04 RID: 40708 RVA: 0x001E1A8B File Offset: 0x001DFC8B
		public void DropWeapon()
		{
		}

		// Token: 0x06009F05 RID: 40709 RVA: 0x001E1A8D File Offset: 0x001DFC8D
		public void ReloadTest()
		{
		}

		// Token: 0x06009F06 RID: 40710 RVA: 0x001E1A8F File Offset: 0x001DFC8F
		public void BipodOpen()
		{
		}

		// Token: 0x06009F07 RID: 40711 RVA: 0x001E1A91 File Offset: 0x001DFC91
		public void BipodClose()
		{
		}

		// Token: 0x040080F9 RID: 33017
		[CompilerGenerated]
		private Action action_0;

		// Token: 0x040080FA RID: 33018
		[CompilerGenerated]
		private Action<int, bool> action_1;

		// Token: 0x040080FB RID: 33019
		[CompilerGenerated]
		private Action<string> action_2;

		// Token: 0x040080FC RID: 33020
		private AnimationEventsEmitter animationEventsEmitter_0;

		// Token: 0x040080FD RID: 33021
		private IAnimator ianimator_0;

		// Token: 0x040080FE RID: 33022
		private List<IActorEvents> list_0 = new List<IActorEvents>();
	}
}
