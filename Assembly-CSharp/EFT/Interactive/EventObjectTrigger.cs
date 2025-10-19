using System;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.UI;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001D11 RID: 7441
	public class EventObjectTrigger : MonoBehaviour, IPhysicsTrigger
	{
		// Token: 0x17002760 RID: 10080
		// (get) Token: 0x0600E3F0 RID: 58352 RVA: 0x0020F8C2 File Offset: 0x0020DAC2
		// (set) Token: 0x0600E3F1 RID: 58353 RVA: 0x0020F8CA File Offset: 0x0020DACA
		public bool Inside { get; set; }

		// Token: 0x0600E3F2 RID: 58354 RVA: 0x005A2B6C File Offset: 0x005A0D6C
		public void OnTriggerEnter(Collider col)
		{
			if (this._object.Controller == null || this._object.State == EventObject.EState.Disable)
			{
				return;
			}
			Player player;
			if (!EventObjectTrigger.smethod_1(col, out player))
			{
				return;
			}
			if (!this.method_0(player))
			{
				return;
			}
			this.Inside = true;
			this._object.ShowPanel();
		}

		// Token: 0x0600E3F3 RID: 58355 RVA: 0x005A2BBC File Offset: 0x005A0DBC
		public void OnTriggerExit(Collider col)
		{
			if (this._object.Controller == null || this._object.State == EventObject.EState.Disable)
			{
				return;
			}
			Player player;
			if (!EventObjectTrigger.smethod_1(col, out player))
			{
				return;
			}
			if (!this.method_0(player))
			{
				return;
			}
			this.Inside = false;
			MonoBehaviourSingleton<GameUI>.Instance.EventStatePanel.Close();
		}

		// Token: 0x17002761 RID: 10081
		// (get) Token: 0x0600E3F4 RID: 58356 RVA: 0x0020F8D3 File Offset: 0x0020DAD3
		public string Description
		{
			get
			{
				return string.Format("{0}: {1}", "EventObjectTrigger", this._object.id);
			}
		}

		// Token: 0x0600E3F5 RID: 58357 RVA: 0x005A2C10 File Offset: 0x005A0E10
		public bool method_0(Player player)
		{
			TransitInteractionControllerAbstractClass transitInteractionControllerAbstractClass;
			TransitDataClass transitDataClass;
			return this._object.Controller != null && this._object.Controller.IsValid<TransitInteractionControllerAbstractClass>(player, out transitInteractionControllerAbstractClass, out transitDataClass) && transitDataClass.events;
		}

		// Token: 0x0600E3F6 RID: 58358 RVA: 0x0020F8F4 File Offset: 0x0020DAF4
		public static bool smethod_0(Collider col, out Player player)
		{
			player = Singleton<GameWorld>.Instance.GetPlayerByCollider(col);
			return player != null;
		}

		// Token: 0x0600E3F7 RID: 58359 RVA: 0x0020F90B File Offset: 0x0020DB0B
		public static bool smethod_1(Collider col, out Player player)
		{
			return EventObjectTrigger.smethod_0(col, out player) && GamePlayerOwner.MyPlayer == player;
		}

		// Token: 0x17002762 RID: 10082
		// (get) Token: 0x0600E3F9 RID: 58361 RVA: 0x0020F92C File Offset: 0x0020DB2C
		// (set) Token: 0x0600E3FA RID: 58362 RVA: 0x0020F934 File Offset: 0x0020DB34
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

		// Token: 0x0400AC23 RID: 44067
		[SerializeField]
		private EventObject _object;

		// Token: 0x0400AC24 RID: 44068
		[CompilerGenerated]
		private bool bool_0;
	}
}
