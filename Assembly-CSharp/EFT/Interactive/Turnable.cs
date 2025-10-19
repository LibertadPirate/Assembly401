using System;
using Comfort.Common;
using EFT.Ballistics;
using EFT.NetworkPackets;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001CFB RID: 7419
	public abstract class Turnable : MonoBehaviour, GInterface468
	{
		// Token: 0x17002725 RID: 10021
		// (get) Token: 0x0600E30A RID: 58122 RVA: 0x0020F02B File Offset: 0x0020D22B
		// (set) Token: 0x0600E30B RID: 58123 RVA: 0x0020F033 File Offset: 0x0020D233
		public string IdEditable
		{
			get
			{
				return this.Id;
			}
			set
			{
				this.Id = value;
			}
		}

		// Token: 0x17002726 RID: 10022
		// (get) Token: 0x0600E30C RID: 58124 RVA: 0x0020F03C File Offset: 0x0020D23C
		public GameObject GameObject
		{
			get
			{
				return base.gameObject;
			}
		}

		// Token: 0x17002727 RID: 10023
		// (get) Token: 0x0600E30D RID: 58125 RVA: 0x0020F044 File Offset: 0x0020D244
		public string TypeKey
		{
			get
			{
				return "lamp";
			}
		}

		// Token: 0x17002728 RID: 10024
		// (get) Token: 0x0600E30E RID: 58126 RVA: 0x0020F04B File Offset: 0x0020D24B
		public bool IsDestroyed
		{
			get
			{
				return this.LampState == Turnable.EState.Destroyed;
			}
		}

		// Token: 0x0600E30F RID: 58127 RVA: 0x0020F056 File Offset: 0x0020D256
		[Obsolete("Will be removed with EFT.Interactive.MapEditableGeneratorId")]
		public void CheckUniqueIdOnDuplicateEvent()
		{
		}

		// Token: 0x0600E310 RID: 58128 RVA: 0x0020F058 File Offset: 0x0020D258
		public virtual void Switch(Turnable.EState switchTo)
		{
			this.LampState = switchTo;
		}

		// Token: 0x0600E311 RID: 58129 RVA: 0x005A0050 File Offset: 0x0059E250
		public void RegisterForNetwork()
		{
			this.NetId = this.Id.GetHashCode();
			if (this.BallisticCollider != null && !this.IsDestroyed)
			{
				this.BallisticCollider.NetId = this.NetId;
				this.BallisticCollider.OnHitAction += this.method_0;
				if (this is LampController)
				{
					this.BallisticCollider.HitType = EHitType.Lamp;
				}
			}
			if (Singleton<GameWorld>.Instantiated)
			{
				Singleton<GameWorld>.Instance.RegisterInteractiveObject(this);
			}
		}

		// Token: 0x0600E312 RID: 58130 RVA: 0x0020F061 File Offset: 0x0020D261
		public void method_0(DamageInfoStruct dInfo)
		{
			if (!this.IsDestroyed)
			{
				Singleton<GameWorld>.Instance.ChangeLampState(this, Turnable.EState.Destroyed);
			}
			this.BallisticCollider.OnHitAction -= this.method_0;
		}

		// Token: 0x0600E313 RID: 58131 RVA: 0x0020F08E File Offset: 0x0020D28E
		public Turnable()
		{
		}

		// Token: 0x0400AB86 RID: 43910
		public string Id;

		// Token: 0x0400AB87 RID: 43911
		public int NetId;

		// Token: 0x0400AB88 RID: 43912
		public Turnable.EState LampState;

		// Token: 0x0400AB89 RID: 43913
		public BallisticCollider BallisticCollider;

		// Token: 0x02003366 RID: 13158
		public enum EState
		{
			// Token: 0x040112A2 RID: 70306
			TurningOn,
			// Token: 0x040112A3 RID: 70307
			TurningOff,
			// Token: 0x040112A4 RID: 70308
			On,
			// Token: 0x040112A5 RID: 70309
			Off,
			// Token: 0x040112A6 RID: 70310
			Destroyed,
			// Token: 0x040112A7 RID: 70311
			ConstantFlickering,
			// Token: 0x040112A8 RID: 70312
			SmoothOff
		}
	}
}
