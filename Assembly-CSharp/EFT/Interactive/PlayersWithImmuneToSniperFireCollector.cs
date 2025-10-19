using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001CED RID: 7405
	public class PlayersWithImmuneToSniperFireCollector : MonoBehaviour
	{
		// Token: 0x0600E27B RID: 57979 RVA: 0x0020EA33 File Offset: 0x0020CC33
		public void Awake()
		{
			this.action_0 = GlobalEventHandlerClass.Instance.SubscribeOnEvent<GClass3552>(new Action<GClass3552>(this.method_2));
		}

		// Token: 0x0600E27C RID: 57980 RVA: 0x0020EA51 File Offset: 0x0020CC51
		public void OnDestroy()
		{
			Action action = this.action_0;
			if (action != null)
			{
				action();
			}
			this.action_0 = null;
			if (this.coroutine_0 != null)
			{
				base.StopCoroutine(this.coroutine_0);
				this.coroutine_0 = null;
			}
		}

		// Token: 0x0600E27D RID: 57981 RVA: 0x0059E500 File Offset: 0x0059C700
		public void method_0(GClass3552 invokedEvent)
		{
			if (invokedEvent.FlareEventType != this.flareTypeForImmune)
			{
				return;
			}
			GClass3552.EZoneEventType zoneEventType = invokedEvent.ZoneEventType;
			if (zoneEventType != GClass3552.EZoneEventType.PlayerEnteredZone)
			{
				if (zoneEventType - GClass3552.EZoneEventType.FiredPlayerAddedInShotList > 1)
				{
					return;
				}
				this.hashSet_0.Add(invokedEvent.PlayerProfileID);
			}
			else if (GamePlayerOwner.MyPlayer != null && GamePlayerOwner.MyPlayer.ProfileId == invokedEvent.PlayerProfileID && this.bool_0)
			{
				NotificationManagerClass.DisplayNotification(this.gclass2550_0);
				this.bool_0 = false;
				this.coroutine_0 = base.StartCoroutine(this.method_1());
				return;
			}
		}

		// Token: 0x0600E27E RID: 57982 RVA: 0x0020EA86 File Offset: 0x0020CC86
		public IEnumerator method_1()
		{
			PlayersWithImmuneToSniperFireCollector.Class2689 @class = new PlayersWithImmuneToSniperFireCollector.Class2689(0);
			@class.playersWithImmuneToSniperFireCollector_0 = this;
			return @class;
		}

		// Token: 0x0600E27F RID: 57983 RVA: 0x0020EA95 File Offset: 0x0020CC95
		public bool IsPlayerImmuneForFire(string profileID)
		{
			return this.hashSet_0.Contains(profileID);
		}

		// Token: 0x0600E281 RID: 57985 RVA: 0x0020EADA File Offset: 0x0020CCDA
		[CompilerGenerated]
		public void method_2(GClass3552 callback)
		{
			this.method_0(callback);
		}

		// Token: 0x0400AB24 RID: 43812
		[SerializeField]
		private FlareEventType flareTypeForImmune = FlareEventType.ExitActivate;

		// Token: 0x0400AB25 RID: 43813
		private GClass2550 gclass2550_0 = new GClass2550();

		// Token: 0x0400AB26 RID: 43814
		private Action action_0;

		// Token: 0x0400AB27 RID: 43815
		private HashSet<string> hashSet_0 = new HashSet<string>();

		// Token: 0x0400AB28 RID: 43816
		private bool bool_0 = true;

		// Token: 0x0400AB29 RID: 43817
		private Coroutine coroutine_0;

		// Token: 0x0400AB2A RID: 43818
		private readonly float float_0 = 20f;
	}
}
