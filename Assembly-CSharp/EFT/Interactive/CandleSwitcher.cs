using System;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001CC5 RID: 7365
	public class CandleSwitcher : MonoBehaviour, GInterface467
	{
		// Token: 0x170026CC RID: 9932
		// (get) Token: 0x0600E12B RID: 57643 RVA: 0x0020DCFD File Offset: 0x0020BEFD
		// (set) Token: 0x0600E12C RID: 57644 RVA: 0x0020DD05 File Offset: 0x0020BF05
		public bool Enabled
		{
			get
			{
				return this.bool_0;
			}
			set
			{
				this.bool_0 = value;
				this.Switch(this.bool_0 ? Turnable.EState.On : Turnable.EState.Off);
			}
		}

		// Token: 0x0600E12D RID: 57645 RVA: 0x00599594 File Offset: 0x00597794
		public void Switch(Turnable.EState switchTo)
		{
			if (!this.bool_0 && (switchTo == Turnable.EState.On || switchTo == Turnable.EState.TurningOn || switchTo == Turnable.EState.ConstantFlickering))
			{
				switchTo = Turnable.EState.Off;
			}
			switch (switchTo)
			{
			case Turnable.EState.TurningOn:
			case Turnable.EState.TurningOff:
			case Turnable.EState.Destroyed:
				return;
			case Turnable.EState.On:
			case Turnable.EState.ConstantFlickering:
				base.gameObject.SmartEnable();
				return;
			case Turnable.EState.Off:
				base.gameObject.SmartDisable();
				return;
			default:
				throw new ArgumentOutOfRangeException("switchTo", switchTo, null);
			}
		}

		// Token: 0x0600E12E RID: 57646 RVA: 0x0020DD20 File Offset: 0x0020BF20
		public void TurnOn()
		{
			base.gameObject.SmartEnable();
			if (!this.method_0())
			{
				return;
			}
			this._meshRenderer.material = this._emissionOnShader;
		}

		// Token: 0x0600E12F RID: 57647 RVA: 0x0020DD47 File Offset: 0x0020BF47
		public void TurnOff()
		{
			base.gameObject.SmartDisable();
			base.gameObject.SetActive(true);
			if (!this.method_0())
			{
				return;
			}
			this._meshRenderer.material = this._emissionOffShader;
		}

		// Token: 0x0600E130 RID: 57648 RVA: 0x00599604 File Offset: 0x00597804
		public bool method_0()
		{
			if (!this._meshRenderer)
			{
				this._meshRenderer = base.gameObject.GetComponent<MeshRenderer>();
			}
			if (this._meshRenderer)
			{
				return true;
			}
			Debug.LogWarning("No mesh renderer for " + base.gameObject.name);
			return false;
		}

		// Token: 0x0400AA0C RID: 43532
		[SerializeField]
		private MeshRenderer _meshRenderer;

		// Token: 0x0400AA0D RID: 43533
		[SerializeField]
		private Material _emissionOnShader;

		// Token: 0x0400AA0E RID: 43534
		[SerializeField]
		private Material _emissionOffShader;

		// Token: 0x0400AA0F RID: 43535
		private bool bool_0 = true;
	}
}
