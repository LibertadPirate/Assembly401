using System;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.Interactive;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x020013B7 RID: 5047
	public class HideoutInteractionTrigger : InteractableObject, GInterface245, IPhysicsTrigger
	{
		// Token: 0x170017D2 RID: 6098
		// (get) Token: 0x0600A150 RID: 41296 RVA: 0x001E34C7 File Offset: 0x001E16C7
		// (set) Token: 0x0600A151 RID: 41297 RVA: 0x001E34CF File Offset: 0x001E16CF
		public HideoutArea Area { get; set; }

		// Token: 0x170017D3 RID: 6099
		// (get) Token: 0x0600A152 RID: 41298 RVA: 0x001E34D8 File Offset: 0x001E16D8
		public string Description { get; } = "HideoutInteractionTrigger";

		// Token: 0x0600A153 RID: 41299 RVA: 0x001E34E0 File Offset: 0x001E16E0
		public void Init(HideoutArea area)
		{
			this.Area = area;
		}

		// Token: 0x0600A154 RID: 41300 RVA: 0x004E45E8 File Offset: 0x004E27E8
		public void OnTriggerEnter(Collider col)
		{
			Player playerByCollider = Singleton<GameWorld>.Instance.GetPlayerByCollider(col);
			if (playerByCollider == null)
			{
				return;
			}
			HideoutPlayerOwner component = playerByCollider.GetComponent<HideoutPlayerOwner>();
			if (component == null)
			{
				return;
			}
			component.HideoutAreaInteraction(this.Area, true);
		}

		// Token: 0x0600A155 RID: 41301 RVA: 0x004E462C File Offset: 0x004E282C
		public void OnTriggerExit(Collider col)
		{
			Player playerByCollider = Singleton<GameWorld>.Instance.GetPlayerByCollider(col);
			if (playerByCollider == null)
			{
				return;
			}
			HideoutPlayerOwner component = playerByCollider.GetComponent<HideoutPlayerOwner>();
			if (component == null)
			{
				return;
			}
			component.HideoutAreaInteraction(this.Area, false);
		}

		// Token: 0x170017D4 RID: 6100
		// (get) Token: 0x0600A157 RID: 41303 RVA: 0x001E34FC File Offset: 0x001E16FC
		// (set) Token: 0x0600A158 RID: 41304 RVA: 0x001E3504 File Offset: 0x001E1704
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

		// Token: 0x0400839C RID: 33692
		[CompilerGenerated]
		private HideoutArea hideoutArea_0;

		// Token: 0x0400839D RID: 33693
		[CompilerGenerated]
		private readonly string string_0;
	}
}
