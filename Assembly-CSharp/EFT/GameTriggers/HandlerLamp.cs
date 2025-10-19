using System;
using Comfort.Common;
using EFT.Interactive;
using UnityEngine;

namespace EFT.GameTriggers
{
	// Token: 0x02001BF1 RID: 7153
	public class HandlerLamp : BaseTriggerHandler
	{
		// Token: 0x0600D8E6 RID: 55526 RVA: 0x00207B12 File Offset: 0x00205D12
		public void Start()
		{
			GClass3592.Instance.Subscribe(this._triggerId, new Action(this.method_2));
		}

		// Token: 0x0600D8E7 RID: 55527 RVA: 0x0057C320 File Offset: 0x0057A520
		public void method_0(LampController lampController)
		{
			Turnable.EState switchTo = this._state ? Turnable.EState.On : Turnable.EState.Off;
			if (this._isToggleMode)
			{
				lampController.Switch((lampController.LampState == Turnable.EState.On) ? Turnable.EState.Off : Turnable.EState.On);
			}
			lampController.Switch(switchTo);
		}

		// Token: 0x0600D8E8 RID: 55528 RVA: 0x00207B30 File Offset: 0x00205D30
		public void method_1(ControlledLampGroup controlledLampGroup)
		{
			if (this._isToggleMode)
			{
				controlledLampGroup.ToggleState();
				return;
			}
			controlledLampGroup.SetLightStateExternal(this._state);
		}

		// Token: 0x0600D8E9 RID: 55529 RVA: 0x0057C35C File Offset: 0x0057A55C
		public void method_2()
		{
			GameWorld instance = Singleton<GameWorld>.Instance;
			if (instance == null)
			{
				return;
			}
			foreach (string id in this._lampControllerIDs)
			{
				LampController lampController;
				if (instance.TryGetLampController(id, out lampController))
				{
					this.method_0(lampController);
				}
			}
			foreach (LampController lampController2 in this._lampControllers)
			{
				this.method_0(lampController2);
			}
			foreach (ulong id2 in this._controlledLampGroupIDs)
			{
				ControlledLampGroup controlledLampGroup;
				if (instance.TryGetControlledLampGroup(id2, out controlledLampGroup))
				{
					this.method_1(controlledLampGroup);
				}
			}
			foreach (ControlledLampGroup controlledLampGroup2 in this._controlledLampGroups)
			{
				this.method_1(controlledLampGroup2);
			}
		}

		// Token: 0x0400A62E RID: 42542
		[SerializeField]
		private ControlledLampGroup[] _controlledLampGroups;

		// Token: 0x0400A62F RID: 42543
		[SerializeField]
		private LampController[] _lampControllers;

		// Token: 0x0400A630 RID: 42544
		[SerializeField]
		private string[] _lampControllerIDs;

		// Token: 0x0400A631 RID: 42545
		[SerializeField]
		private ulong[] _controlledLampGroupIDs;

		// Token: 0x0400A632 RID: 42546
		[SerializeField]
		private bool _state;

		// Token: 0x0400A633 RID: 42547
		[SerializeField]
		private bool _isToggleMode;
	}
}
