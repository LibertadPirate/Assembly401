using System;
using System.Runtime.CompilerServices;
using Comfort.Common;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001CF8 RID: 7416
	public class TriggerWithId : MonoBehaviour, IPhysicsTrigger, GInterface177
	{
		// Token: 0x1700271E RID: 10014
		// (get) Token: 0x0600E2F5 RID: 58101 RVA: 0x0020EFB6 File Offset: 0x0020D1B6
		public string Id
		{
			get
			{
				return this._id;
			}
		}

		// Token: 0x1700271F RID: 10015
		// (get) Token: 0x0600E2F6 RID: 58102 RVA: 0x0020EFBE File Offset: 0x0020D1BE
		public string Description { get; } = "TriggerWithId";

		// Token: 0x0600E2F7 RID: 58103 RVA: 0x0020EFC6 File Offset: 0x0020D1C6
		public virtual void Awake()
		{
			base.gameObject.layer = LayerMask.NameToLayer("Triggers");
		}

		// Token: 0x0600E2F8 RID: 58104 RVA: 0x0020EFDD File Offset: 0x0020D1DD
		public void SetId(string id)
		{
			this._id = id;
		}

		// Token: 0x0600E2F9 RID: 58105 RVA: 0x0059FEA0 File Offset: 0x0059E0A0
		public void OnTriggerEnter(Collider col)
		{
			Player playerByCollider = Singleton<GameWorld>.Instance.GetPlayerByCollider(col);
			if (playerByCollider == null)
			{
				return;
			}
			this.TriggerEnter(playerByCollider);
		}

		// Token: 0x0600E2FA RID: 58106 RVA: 0x0020EFE6 File Offset: 0x0020D1E6
		public virtual void TriggerEnter(Player player)
		{
			player.AddTriggerZone(this);
		}

		// Token: 0x0600E2FB RID: 58107 RVA: 0x0059FECC File Offset: 0x0059E0CC
		public void OnTriggerExit(Collider col)
		{
			Player playerByCollider = Singleton<GameWorld>.Instance.GetPlayerByCollider(col);
			if (playerByCollider == null)
			{
				return;
			}
			this.TriggerExit(playerByCollider);
		}

		// Token: 0x0600E2FC RID: 58108 RVA: 0x0020EFEF File Offset: 0x0020D1EF
		public virtual void TriggerExit(Player player)
		{
			player.RemoveTriggerZone(this);
		}

		// Token: 0x17002720 RID: 10016
		// (get) Token: 0x0600E2FE RID: 58110 RVA: 0x0020F00B File Offset: 0x0020D20B
		// (set) Token: 0x0600E2FF RID: 58111 RVA: 0x0020F013 File Offset: 0x0020D213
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

		// Token: 0x0400AB82 RID: 43906
		[SerializeField]
		private string _id;

		// Token: 0x0400AB83 RID: 43907
		[CompilerGenerated]
		private readonly string string_0;
	}
}
