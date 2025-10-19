using System;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;

namespace EFT.Interactive.SecretExfiltrations
{
	// Token: 0x02001D2A RID: 7466
	public class SecretExfiltrationPoint : ExfiltrationPoint
	{
		// Token: 0x1700277A RID: 10106
		// (get) Token: 0x0600E4AA RID: 58538 RVA: 0x0020FFC5 File Offset: 0x0020E1C5
		// (set) Token: 0x0600E4AB RID: 58539 RVA: 0x0020FFCD File Offset: 0x0020E1CD
		public bool EligibleForScav { get; set; }

		// Token: 0x1700277B RID: 10107
		// (get) Token: 0x0600E4AC RID: 58540 RVA: 0x0020FFD6 File Offset: 0x0020E1D6
		// (set) Token: 0x0600E4AD RID: 58541 RVA: 0x0020FFDE File Offset: 0x0020E1DE
		public bool EligibleForPmc { get; set; }

		// Token: 0x1700277C RID: 10108
		// (get) Token: 0x0600E4AE RID: 58542 RVA: 0x0020FFE7 File Offset: 0x0020E1E7
		// (set) Token: 0x0600E4AF RID: 58543 RVA: 0x005A65E0 File Offset: 0x005A47E0
		public bool ItemTransferred
		{
			get
			{
				return this.bool_2;
			}
			set
			{
				this.bool_2 = value;
				if (value)
				{
					foreach (Player player in this.Entered)
					{
						this.Proceed(player, false);
					}
				}
			}
		}

		// Token: 0x1700277D RID: 10109
		// (get) Token: 0x0600E4B0 RID: 58544 RVA: 0x0020FFEF File Offset: 0x0020E1EF
		// (set) Token: 0x0600E4B1 RID: 58545 RVA: 0x0020FFF7 File Offset: 0x0020E1F7
		public override EExfiltrationStatus Status
		{
			get
			{
				return base.Status;
			}
			set
			{
				if (value != EExfiltrationStatus.Countdown)
				{
					this.ItemTransferred = false;
				}
				base.Status = value;
			}
		}

		// Token: 0x1700277E RID: 10110
		// (get) Token: 0x0600E4B2 RID: 58546 RVA: 0x0021000B File Offset: 0x0020E20B
		public GClass3696 SecretTransferItemRequirement
		{
			get
			{
				return this.Requirements.OfType<GClass3696>().FirstOrDefault<GClass3696>();
			}
		}

		// Token: 0x0600E4B3 RID: 58547 RVA: 0x005A663C File Offset: 0x005A483C
		public void LoadSettings(MongoID exfilId, GClass1432 settings, bool authority)
		{
			base.Id = exfilId;
			this._authorityToChangeStatusExternally = authority;
			this.Settings.Id = settings.Id;
			this.Settings.Name = settings.Name;
			this.Settings.ExfiltrationTime = settings.ExfiltrationTime;
			this.Settings.ExfiltrationType = EExfiltrationType.SharedTimer;
			this.Settings.Chance = 100f;
			this.EligibleForScav = settings.EligibleForScav;
			this.EligibleForPmc = settings.EligibleForPMC;
			ExfiltrationRequirement exfiltrationRequirement = (ExfiltrationRequirement)ExfiltrationRequirement.CreateRequirement(ERequirementState.SecretTransferItem);
			if (exfiltrationRequirement != null)
			{
				exfiltrationRequirement.Requirement = ERequirementState.SecretTransferItem;
				exfiltrationRequirement.Count = 1;
				exfiltrationRequirement.Id = settings.Id;
				exfiltrationRequirement.RequirementTip = "EXFIL_Item";
				exfiltrationRequirement.Start(this);
				this.Requirements = new ExfiltrationRequirement[]
				{
					exfiltrationRequirement
				};
			}
			base.SetStatusLogged(EExfiltrationStatus.Hidden, "");
			base.ChainSubscribe();
			this.Entered.ItemAdded += base.OnPlayerEnter;
			this.Entered.ItemRemoved += base.OnPlayerExit;
		}

		// Token: 0x0600E4B4 RID: 58548 RVA: 0x005A674C File Offset: 0x005A494C
		public void InitSecretExfilPoint(Player player)
		{
			this.player_0 = player;
			if (this.player_0.FoundSecretExits.Contains(this))
			{
				base.SetStatusLogged(EExfiltrationStatus.UncompleteRequirements, "");
				return;
			}
			if (this.InfiltrationMatch(this.player_0))
			{
				this.player_0.InventoryController.AddItemEvent += this.method_5;
			}
		}

		// Token: 0x0600E4B5 RID: 58549 RVA: 0x005A67AC File Offset: 0x005A49AC
		public void method_5(GEventArgs2 args)
		{
			if (args.Status != CommandStatus.Succeed || args.Item.StringTemplateId != this.Settings.Id)
			{
				return;
			}
			base.SetStatusLogged(EExfiltrationStatus.UncompleteRequirements, "");
			this.player_0.InventoryController.AddItemEvent -= this.method_5;
			this.player_0.AddDiscoveredSecretExit(this);
			Action<string, bool> onPointFoundEvent = this.OnPointFoundEvent;
			if (onPointFoundEvent == null)
			{
				return;
			}
			onPointFoundEvent(this.Settings.Name, true);
		}

		// Token: 0x0600E4B6 RID: 58550 RVA: 0x005A6834 File Offset: 0x005A4A34
		public void ExternalDiscoverOfPoint(bool discoverFromTeam = true)
		{
			if (!this.player_0.AddDiscoveredSecretExit(this))
			{
				return;
			}
			this.player_0.InventoryController.AddItemEvent -= this.method_5;
			base.SetStatusLogged(this.ItemTransferred ? EExfiltrationStatus.Countdown : EExfiltrationStatus.UncompleteRequirements, "");
			if (!discoverFromTeam)
			{
				Action<string, bool> onPointFoundEvent = this.OnPointFoundEvent;
				if (onPointFoundEvent == null)
				{
					return;
				}
				onPointFoundEvent(this.Settings.Name, false);
			}
		}

		// Token: 0x0600E4B7 RID: 58551 RVA: 0x0021001D File Offset: 0x0020E21D
		public override bool InfiltrationMatch(Player player)
		{
			return (player.Profile.Side == EPlayerSide.Savage && this.EligibleForScav) || (player.Profile.Side != EPlayerSide.Savage && this.EligibleForPmc);
		}

		// Token: 0x0600E4B8 RID: 58552 RVA: 0x0021004D File Offset: 0x0020E24D
		public override void OnItemTransferred(IPlayer player)
		{
			this.ItemTransferred = true;
		}

		// Token: 0x0600E4B9 RID: 58553 RVA: 0x005A68A4 File Offset: 0x005A4AA4
		public override void Proceed(Player player, bool manuallyStarted = false)
		{
			if (this._playersMetAllRequirements.Contains(player.ProfileId))
			{
				this._playersMetAllRequirements.Remove(player.ProfileId);
			}
			bool flag;
			if (flag = !base.UnmetRequirements(player).ToArray<ExfiltrationRequirement>().Any<ExfiltrationRequirement>())
			{
				if (!this._playersMetAllRequirements.Contains(player.ProfileId))
				{
					this._playersMetAllRequirements.Add(player.ProfileId);
				}
				this.ExternalDiscoverOfPoint(false);
			}
			else
			{
				Action<ExfiltrationPoint, Player> onCancelExtraction = this.OnCancelExtraction;
				if (onCancelExtraction != null)
				{
					onCancelExtraction(this, player);
				}
				if (this.Status == EExfiltrationStatus.Hidden)
				{
					return;
				}
			}
			base.FenceRep = player.Profile.FenceInfo.FenceLoyalty.ExfiltrationPriceModifier;
			base.CharismaLevel = player.Profile.Skills.Charisma.Level;
			player.ExitTriggerStatusChanged(true);
			player.SetExfiltrationPoint(this, this.Status != EExfiltrationStatus.NotPresent);
			if (!flag)
			{
				return;
			}
			if (this.Status == EExfiltrationStatus.UncompleteRequirements)
			{
				switch (this.Settings.ExfiltrationType)
				{
				case EExfiltrationType.Individual:
					base.SetStatusLogged(EExfiltrationStatus.RegularMode, "Proceed-3");
					break;
				case EExfiltrationType.SharedTimer:
					base.SetStatusLogged(EExfiltrationStatus.Countdown, "Proceed-1");
					break;
				case EExfiltrationType.Manual:
					base.SetStatusLogged(EExfiltrationStatus.AwaitsManualActivation, "Proceed-2");
					break;
				}
			}
			if (this.Status == EExfiltrationStatus.RegularMode)
			{
				Action<ExfiltrationPoint, Player> onStartExtraction = this.OnStartExtraction;
				if (onStartExtraction == null)
				{
					return;
				}
				onStartExtraction(this, player);
			}
		}

		// Token: 0x0600E4BA RID: 58554 RVA: 0x00210056 File Offset: 0x0020E256
		public override bool TransferExitItem(Player player, Item item)
		{
			return this.SecretTransferItemRequirement.TransferExitItem(player, item);
		}

		// Token: 0x0400ACB5 RID: 44213
		private const string string_0 = "EXFIL_Item";

		// Token: 0x0400ACB6 RID: 44214
		[CompilerGenerated]
		private bool bool_0;

		// Token: 0x0400ACB7 RID: 44215
		[CompilerGenerated]
		private bool bool_1;

		// Token: 0x0400ACB8 RID: 44216
		public Action<string, bool> OnPointFoundEvent;

		// Token: 0x0400ACB9 RID: 44217
		private bool bool_2;

		// Token: 0x0400ACBA RID: 44218
		private Player player_0;
	}
}
