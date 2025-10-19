using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EFT.Vehicle
{
	// Token: 0x02001B58 RID: 7000
	[Serializable]
	public class BTRDoor : IDisposable
	{
		// Token: 0x17002458 RID: 9304
		// (get) Token: 0x0600D49F RID: 54431 RVA: 0x00204BA3 File Offset: 0x00202DA3
		// (set) Token: 0x0600D4A0 RID: 54432 RVA: 0x00204BAB File Offset: 0x00202DAB
		public bool IsOpen { get; set; }

		// Token: 0x0600D4A1 RID: 54433 RVA: 0x00204BB4 File Offset: 0x00202DB4
		public void Init()
		{
			this.Filter.Init(new Action<float>(this.method_0));
			this.Filter.OnEnd += this.OnEnd;
		}

		// Token: 0x0600D4A2 RID: 54434 RVA: 0x00204BE4 File Offset: 0x00202DE4
		public void Set(bool isOn, bool initial)
		{
			this.Filter.Set(isOn, initial);
			this.IsOpen = isOn;
		}

		// Token: 0x0600D4A3 RID: 54435 RVA: 0x00204BFA File Offset: 0x00202DFA
		public void Dispose()
		{
			this.Filter.Deinit();
			this.Filter.OnEnd -= this.OnEnd;
		}

		// Token: 0x0600D4A4 RID: 54436 RVA: 0x00204C1E File Offset: 0x00202E1E
		public void OnEnd(bool onEnabled, bool isOn)
		{
		}

		// Token: 0x0600D4A6 RID: 54438 RVA: 0x00204C28 File Offset: 0x00202E28
		[CompilerGenerated]
		public void method_0(float x)
		{
			this.HingeTransform.localRotation = Quaternion.Lerp(this.CloseRotation, this.OpenRotation, x);
		}

		// Token: 0x0400A401 RID: 41985
		public Quaternion CloseRotation;

		// Token: 0x0400A402 RID: 41986
		public Quaternion OpenRotation;

		// Token: 0x0400A403 RID: 41987
		public Transform HingeTransform;

		// Token: 0x0400A404 RID: 41988
		public HysteresisFilter Filter;
	}
}
