using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x020013AA RID: 5034
	public class HideoutAreaTrigger : MonoBehaviour, IPhysicsTrigger
	{
		// Token: 0x170017C0 RID: 6080
		// (get) Token: 0x0600A0E4 RID: 41188 RVA: 0x001E309A File Offset: 0x001E129A
		public string Description { get; } = "HideoutAreaTrigger";

		// Token: 0x0600A0E5 RID: 41189 RVA: 0x004E2A2C File Offset: 0x004E0C2C
		public void Init(HideoutArea area)
		{
			this.hideoutArea_0 = area;
			foreach (HideoutInteractionTrigger hideoutInteractionTrigger in this._levelTriggers)
			{
				hideoutInteractionTrigger.Init(this.hideoutArea_0);
			}
		}

		// Token: 0x0600A0E6 RID: 41190 RVA: 0x004E2A8C File Offset: 0x004E0C8C
		public void OnTriggerEnter(Collider col)
		{
			if (this.hideoutArea_0 == null)
			{
				return;
			}
			Player playerByCollider = Singleton<GameWorld>.Instance.GetPlayerByCollider(col);
			if (playerByCollider == null)
			{
				return;
			}
			AreaData data = this.hideoutArea_0.Data;
			if (data == null)
			{
				return;
			}
			data.Template.AreaBehaviour.OnEnterLocation(playerByCollider);
		}

		// Token: 0x0600A0E7 RID: 41191 RVA: 0x001E30A2 File Offset: 0x001E12A2
		public void OnTriggerExit(Collider col)
		{
			if (this.hideoutArea_0 == null)
			{
				return;
			}
			if (Singleton<GameWorld>.Instance.GetPlayerByCollider(col) == null)
			{
				return;
			}
			this.hideoutArea_0.Data.Template.AreaBehaviour.OnExitLocation();
		}

		// Token: 0x170017C1 RID: 6081
		// (get) Token: 0x0600A0E9 RID: 41193 RVA: 0x001E30F4 File Offset: 0x001E12F4
		// (set) Token: 0x0600A0EA RID: 41194 RVA: 0x001E30FC File Offset: 0x001E12FC
		public bool enabled
		{
			get
			{
				return base.enabled;
			}
			set
			{
				base.enabled = value;
			}
		}

		// Token: 0x04008342 RID: 33602
		[SerializeField]
		private List<HideoutInteractionTrigger> _levelTriggers;

		// Token: 0x04008343 RID: 33603
		private HideoutArea hideoutArea_0;

		// Token: 0x04008344 RID: 33604
		[CompilerGenerated]
		private readonly string string_0;
	}
}
