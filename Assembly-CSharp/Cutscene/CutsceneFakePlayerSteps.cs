using System;
using System.Collections;
using EFT;
using UnityEngine;

namespace Cutscene
{
	// Token: 0x020009FD RID: 2557
	public class CutsceneFakePlayerSteps : MonoBehaviour
	{
		// Token: 0x0600534D RID: 21325 RVA: 0x001AF97D File Offset: 0x001ADB7D
		public void OnDestroy()
		{
			this.ToggleFakeStepsSound(null, false);
		}

		// Token: 0x0600534E RID: 21326 RVA: 0x003D7F30 File Offset: 0x003D6130
		public void ToggleFakeStepsSound(Player onPlayer, bool toggle)
		{
			if (toggle)
			{
				if (this.coroutine_0 == null)
				{
					this.int_0 = 0;
					this.player_0 = onPlayer;
					this.coroutine_0 = base.StartCoroutine(this.method_1());
					return;
				}
			}
			else if (this.coroutine_0 != null)
			{
				base.StopCoroutine(this.coroutine_0);
				this.coroutine_0 = null;
			}
		}

		// Token: 0x0600534F RID: 21327 RVA: 0x001AF987 File Offset: 0x001ADB87
		public void method_0()
		{
			this.int_0++;
			if (this._maxStepsCount == -1 || this._maxStepsCount >= this.int_0)
			{
				this.player_0.PlayStepSound();
			}
		}

		// Token: 0x06005350 RID: 21328 RVA: 0x001AF9B9 File Offset: 0x001ADBB9
		public IEnumerator method_1()
		{
			CutsceneFakePlayerSteps.Class744 @class = new CutsceneFakePlayerSteps.Class744(0);
			@class.cutsceneFakePlayerSteps_0 = this;
			return @class;
		}

		// Token: 0x040049D3 RID: 18899
		[SerializeField]
		private float _timeBetweenSteps;

		// Token: 0x040049D4 RID: 18900
		[SerializeField]
		private int _maxStepsCount = -1;

		// Token: 0x040049D5 RID: 18901
		private Coroutine coroutine_0;

		// Token: 0x040049D6 RID: 18902
		private Player player_0;

		// Token: 0x040049D7 RID: 18903
		private int int_0;
	}
}
