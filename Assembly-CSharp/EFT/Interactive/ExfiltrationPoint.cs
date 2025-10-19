using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.Vehicle;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001CAB RID: 7339
	public class ExfiltrationPoint : MonoBehaviour, IPhysicsTrigger, GInterface177
	{
		// Token: 0x170026B2 RID: 9906
		// (get) Token: 0x0600E05E RID: 57438 RVA: 0x0020D518 File Offset: 0x0020B718
		// (set) Token: 0x0600E05F RID: 57439 RVA: 0x0020D520 File Offset: 0x0020B720
		public MongoID Id { get; set; }

		// Token: 0x170026B3 RID: 9907
		// (get) Token: 0x0600E060 RID: 57440 RVA: 0x0020D529 File Offset: 0x0020B729
		public string Description { get; } = "ExfiltrationPoint";

		// Token: 0x170026B4 RID: 9908
		// (get) Token: 0x0600E061 RID: 57441 RVA: 0x0020D531 File Offset: 0x0020B731
		// (set) Token: 0x0600E062 RID: 57442 RVA: 0x0020D539 File Offset: 0x0020B739
		public float FenceRep { get; set; }

		// Token: 0x170026B5 RID: 9909
		// (get) Token: 0x0600E063 RID: 57443 RVA: 0x0020D542 File Offset: 0x0020B742
		// (set) Token: 0x0600E064 RID: 57444 RVA: 0x0020D54A File Offset: 0x0020B74A
		public int CharismaLevel { get; set; }

		// Token: 0x170026B6 RID: 9910
		// (get) Token: 0x0600E065 RID: 57445 RVA: 0x0020D553 File Offset: 0x0020B753
		// (set) Token: 0x0600E066 RID: 57446 RVA: 0x00596988 File Offset: 0x00594B88
		public virtual EExfiltrationStatus Status
		{
			get
			{
				return this._status;
			}
			set
			{
				if (this.ExtendedCollider != null)
				{
					this.ExtendedCollider.enabled = (value == EExfiltrationStatus.UncompleteRequirements);
				}
				if (value != EExfiltrationStatus.Countdown)
				{
					this.ExfiltrationStartTime = -1E-45f;
				}
				if (this._status == value)
				{
					return;
				}
				if (value == EExfiltrationStatus.NotPresent)
				{
					this.Disable(this._status);
				}
				else
				{
					this.Enable();
				}
				EExfiltrationStatus status = this._status;
				this._status = value;
				if (value == EExfiltrationStatus.NotPresent)
				{
					Action<ExfiltrationPoint, EExfiltrationStatus> onStatusChanged = this.OnStatusChanged;
					if (onStatusChanged != null)
					{
						onStatusChanged(this, status);
					}
				}
				else if (!ExfiltrationControllerClass.Instance.IsMyPlayerBanned())
				{
					Action<ExfiltrationPoint, EExfiltrationStatus> onStatusChanged2 = this.OnStatusChanged;
					if (onStatusChanged2 != null)
					{
						onStatusChanged2(this, status);
					}
				}
				foreach (Player player in this.Entered)
				{
					this.Proceed(player, false);
				}
			}
		}

		// Token: 0x170026B7 RID: 9911
		// (get) Token: 0x0600E067 RID: 57447 RVA: 0x0020D55B File Offset: 0x0020B75B
		public TransferItemRequirement TransferItemRequirement
		{
			get
			{
				return this.Requirements.OfType<TransferItemRequirement>().FirstOrDefault<TransferItemRequirement>();
			}
		}

		// Token: 0x140003AF RID: 943
		// (add) Token: 0x0600E068 RID: 57448 RVA: 0x00596A6C File Offset: 0x00594C6C
		// (remove) Token: 0x0600E069 RID: 57449 RVA: 0x00596AA4 File Offset: 0x00594CA4
		public event Action<ExfiltrationPoint, EExfiltrationStatus> OnStatusChanged;

		// Token: 0x170026B8 RID: 9912
		// (get) Token: 0x0600E06A RID: 57450 RVA: 0x0020D56D File Offset: 0x0020B76D
		public bool HasRequirements
		{
			get
			{
				return this.Requirements.Any<ExfiltrationRequirement>();
			}
		}

		// Token: 0x0600E06B RID: 57451 RVA: 0x00596ADC File Offset: 0x00594CDC
		public void Awake()
		{
			base.gameObject.layer = LayerMask.NameToLayer("Triggers");
			this._collider = base.GetComponent<BoxCollider>();
			this._collider.size = Vector3.Scale(this._collider.size, base.transform.localScale);
			base.transform.localScale = Vector3.one;
		}

		// Token: 0x0600E06C RID: 57452 RVA: 0x00596B40 File Offset: 0x00594D40
		public string[] GetTips(string profileId)
		{
			ExfiltrationPoint.Class2649 @class = new ExfiltrationPoint.Class2649();
			@class.profileId = profileId;
			if (!string.IsNullOrEmpty(this._currentTip) && this.Requirements.OfType<GClass3701>().Any<GClass3701>())
			{
				return new string[]
				{
					this._currentTip.Localized(null)
				};
			}
			return this.UnmetRequirements(@class.profileId).Select(new Func<ExfiltrationRequirement, string>(@class.method_0)).ToArray<string>();
		}

		// Token: 0x0600E06D RID: 57453 RVA: 0x0020D57A File Offset: 0x0020B77A
		public virtual bool InfiltrationMatch(Player player)
		{
			return !string.IsNullOrEmpty(player.Profile.Info.EntryPoint) && this.EligibleEntryPoints.Contains(player.Profile.Info.EntryPoint.ToLower());
		}

		// Token: 0x0600E06E RID: 57454 RVA: 0x00596BB4 File Offset: 0x00594DB4
		public virtual void LoadSettings(MongoID exfilId, LocationExitClass settings, bool authority)
		{
			this.Id = exfilId;
			this._authorityToChangeStatusExternally = authority;
			this.Settings.Load(settings, this);
			if (settings.PassageRequirement == ERequirementState.Reference)
			{
				if (Singleton<BackendConfigSettingsClass>.Instance.RequirementReferences.ContainsKey(settings.Id))
				{
					this.Requirements = Singleton<BackendConfigSettingsClass>.Instance.RequirementReferences[settings.Id].Select(new Func<ExfiltrationRequirement, ExfiltrationRequirement>(this.method_4)).ToArray<ExfiltrationRequirement>();
				}
				else
				{
					Debug.LogError(settings.Id + " wrong reference Id");
				}
			}
			else
			{
				ExfiltrationRequirement exfiltrationRequirement = (ExfiltrationRequirement)ExfiltrationRequirement.CreateRequirement(settings.PassageRequirement);
				if (exfiltrationRequirement != null)
				{
					exfiltrationRequirement.Requirement = settings.PassageRequirement;
					exfiltrationRequirement.Count = settings.Count;
					exfiltrationRequirement.Id = settings.Id;
					exfiltrationRequirement.RequiredSlot = settings.RequiredSlot;
					exfiltrationRequirement.RequirementTip = settings.RequirementTip;
					exfiltrationRequirement.Start(this);
					this.Requirements = new ExfiltrationRequirement[]
					{
						exfiltrationRequirement
					};
				}
				else
				{
					this.Requirements = Array.Empty<ExfiltrationRequirement>();
				}
			}
			this.EligibleEntryPoints = (string.IsNullOrEmpty(settings.EntryPoints) ? new string[0] : settings.EntryPoints.ToLower().Split(',', StringSplitOptions.None));
			this.SetInitialStatus();
			this.ChainSubscribe();
			this.Entered.ItemAdded += this.OnPlayerEnter;
			this.Entered.ItemRemoved += this.OnPlayerExit;
		}

		// Token: 0x0600E06F RID: 57455 RVA: 0x00596D28 File Offset: 0x00594F28
		public void OnPlayerExit(Player obj)
		{
			ExfiltrationRequirement[] requirements = this.Requirements;
			for (int i = 0; i < requirements.Length; i++)
			{
				requirements[i].Exit(obj, this);
			}
		}

		// Token: 0x0600E070 RID: 57456 RVA: 0x00596D54 File Offset: 0x00594F54
		public void OnPlayerEnter(Player obj)
		{
			ExfiltrationRequirement[] requirements = this.Requirements;
			for (int i = 0; i < requirements.Length; i++)
			{
				requirements[i].Enter(obj, this);
			}
		}

		// Token: 0x0600E071 RID: 57457 RVA: 0x0020D5B5 File Offset: 0x0020B7B5
		public void SetInitialStatus()
		{
			this.SetStatusLogged((this.Settings.ExfiltrationType == EExfiltrationType.SharedTimer || this.Requirements.OfType<GClass3701>().Any<GClass3701>()) ? EExfiltrationStatus.UncompleteRequirements : EExfiltrationStatus.RegularMode, "SetInitialStatus");
		}

		// Token: 0x0600E072 RID: 57458 RVA: 0x00596D80 File Offset: 0x00594F80
		public void ChainSubscribe()
		{
			this._switches = new List<Switch>();
			if (this.Switch == null)
			{
				return;
			}
			Switch @switch = this.Switch;
			while (@switch != null && !this._switches.Contains(@switch))
			{
				this._switches.Add(@switch);
				@switch = @switch.PreviousSwitch;
			}
			foreach (Switch switch2 in this._switches)
			{
				switch2.OnDoorStateChanged += this.method_1;
			}
			this._currentTip = this.Switch.GetTip();
		}

		// Token: 0x0600E073 RID: 57459 RVA: 0x00596E3C File Offset: 0x0059503C
		public void method_0()
		{
			if (this._switches == null)
			{
				return;
			}
			foreach (Switch @switch in this._switches)
			{
				@switch.OnDoorStateChanged -= this.method_1;
			}
		}

		// Token: 0x0600E074 RID: 57460 RVA: 0x00596EA4 File Offset: 0x005950A4
		public void method_1(WorldInteractiveObject arg1, EDoorState arg2, EDoorState arg3)
		{
			if (arg2 == arg3)
			{
				return;
			}
			string tip = this.Switch.GetTip();
			if (tip == this._currentTip)
			{
				return;
			}
			this._currentTip = tip;
			foreach (Player player in this.Entered)
			{
				this.Proceed(player, false);
			}
		}

		// Token: 0x0600E075 RID: 57461 RVA: 0x00596F1C File Offset: 0x0059511C
		public virtual void OnItemTransferred(IPlayer player)
		{
			if (!this.QueuedPlayers.Contains(player.ProfileId))
			{
				this.QueuedPlayers.Add(player.ProfileId);
				player.OnIPlayerDeadOrUnspawn += this.method_2;
				Action<ExfiltrationPoint, EExfiltrationStatus> onStatusChanged = this.OnStatusChanged;
				if (onStatusChanged != null)
				{
					onStatusChanged(this, this.Status);
				}
			}
			foreach (Player player2 in this.Entered)
			{
				this.Proceed(player2, false);
			}
		}

		// Token: 0x0600E076 RID: 57462 RVA: 0x00596FBC File Offset: 0x005951BC
		public void OnItemTransferred(string playerId)
		{
			ExfiltrationPoint.Class2650 @class = new ExfiltrationPoint.Class2650();
			@class.playerId = playerId;
			IPlayer player = Singleton<GameWorld>.Instance.RegisteredPlayers.FirstOrDefault(new Func<IPlayer, bool>(@class.method_0));
			if (player != null)
			{
				this.OnItemTransferred(player);
			}
		}

		// Token: 0x0600E077 RID: 57463 RVA: 0x00596FFC File Offset: 0x005951FC
		public void method_2(IPlayer iPlayer)
		{
			iPlayer.OnIPlayerDeadOrUnspawn -= this.method_2;
			if (!this.QueuedPlayers.Contains(iPlayer.ProfileId))
			{
				return;
			}
			this.QueuedPlayers.Remove(iPlayer.ProfileId);
			Player player = iPlayer as Player;
			if (player != null && this.Entered.Contains(player))
			{
				this.Entered.Remove(player);
			}
			if (this.QueuedPlayers.Count == 0 && this.Status != EExfiltrationStatus.NotPresent)
			{
				this.SetStatusLogged(EExfiltrationStatus.UncompleteRequirements, "TransferPlayerDied");
				return;
			}
			foreach (Player player2 in this.Entered)
			{
				this.Proceed(player2, false);
			}
			Action<ExfiltrationPoint, EExfiltrationStatus> onStatusChanged = this.OnStatusChanged;
			if (onStatusChanged == null)
			{
				return;
			}
			onStatusChanged(this, this.Status);
		}

		// Token: 0x0600E078 RID: 57464 RVA: 0x0020D5E6 File Offset: 0x0020B7E6
		public void CooperationPlayerDied(Player player, IPlayer lastAgressor, DamageInfoStruct damage, EBodyPart part)
		{
			if (this.Entered.Contains(player))
			{
				this.Entered.Remove(player);
			}
		}

		// Token: 0x0600E079 RID: 57465 RVA: 0x005970E4 File Offset: 0x005952E4
		public virtual bool TransferExitItem(Player player, Item item)
		{
			TransferItemRequirement transferItemRequirement = this.TransferItemRequirement;
			return (this.QueuedPlayers.Count < this.Settings.PlayersCount || this.Settings.PlayersCount <= 0) && transferItemRequirement.TransferExitItem(player, item);
		}

		// Token: 0x0600E07A RID: 57466 RVA: 0x0020D603 File Offset: 0x0020B803
		public void Enable()
		{
			base.gameObject.SetActive(true);
			if (this._root != null)
			{
				this._root.SmartEnable();
			}
		}

		// Token: 0x0600E07B RID: 57467 RVA: 0x00597128 File Offset: 0x00595328
		public void method_3()
		{
			if (this.Switch == null)
			{
				return;
			}
			Switch @switch = this.Switch;
			while (@switch != null)
			{
				@switch.Operatable = false;
				@switch = @switch.PreviousSwitch;
			}
		}

		// Token: 0x0600E07C RID: 57468 RVA: 0x0020D62A File Offset: 0x0020B82A
		public void Disable(EExfiltrationStatus prevStatus)
		{
			if (prevStatus == EExfiltrationStatus.Pending || !this.Reusable)
			{
				this.Disable();
				this.method_3();
			}
			this.Entered.Clear();
			this.ExfiltrationStartTime = -1E-45f;
		}

		// Token: 0x0600E07D RID: 57469 RVA: 0x00597164 File Offset: 0x00595364
		public void Disable()
		{
			base.gameObject.SetActive(false);
			if (this._root != null)
			{
				this._root.SmartDisable();
			}
			this.Entered.Clear();
			if (this._minTimeCoroutine != null)
			{
				base.StopCoroutine(this._minTimeCoroutine);
				this._minTimeCoroutine = null;
			}
			if (this._maxTimeCoroutine != null)
			{
				base.StopCoroutine(this._maxTimeCoroutine);
				this._maxTimeCoroutine = null;
			}
			this.method_0();
		}

		// Token: 0x0600E07E RID: 57470 RVA: 0x005971E0 File Offset: 0x005953E0
		public void DisableInteraction()
		{
			if (this.ExtendedCollider != null)
			{
				this.ExtendedCollider.enabled = false;
			}
			if (this._collider != null)
			{
				this._collider.enabled = false;
			}
			MonoBehaviourSingleton<GameUI>.Instance.TimerPanel.UpdateExfiltrationTimers(this, false, false, false, 0f, EExfiltrationStatus.NotPresent);
			MonoBehaviourSingleton<GameUI>.Instance.TimerPanel.ForceLockedStatus();
		}

		// Token: 0x0600E07F RID: 57471 RVA: 0x0059724C File Offset: 0x0059544C
		public void EnableInteraction()
		{
			if (this.ExtendedCollider != null)
			{
				this.ExtendedCollider.enabled = true;
			}
			if (this._collider != null)
			{
				this._collider.enabled = true;
			}
			MonoBehaviourSingleton<GameUI>.Instance.TimerPanel.UpdateExfiltrationTimers(this, false, false, false, 0f, this.Status);
			MonoBehaviourSingleton<GameUI>.Instance.TimerPanel.ForceNotVisitedStatus();
		}

		// Token: 0x0600E080 RID: 57472 RVA: 0x005972BC File Offset: 0x005954BC
		public void OnDestroy()
		{
			ExfiltrationRequirement[] requirements = this.Requirements;
			for (int i = 0; i < requirements.Length; i++)
			{
				requirements[i].OnDestroy();
			}
			this.Requirements = new ExfiltrationRequirement[0];
		}

		// Token: 0x0600E081 RID: 57473 RVA: 0x005972F4 File Offset: 0x005954F4
		public IEnumerable<ExfiltrationRequirement> UnmetRequirements(Player player)
		{
			ExfiltrationPoint.Class2651 @class = new ExfiltrationPoint.Class2651();
			@class.player = player;
			@class.exfiltrationPoint_0 = this;
			if (!(@class.player == null))
			{
				return this.Requirements.Where(new Func<ExfiltrationRequirement, bool>(@class.method_0));
			}
			return this.Requirements;
		}

		// Token: 0x0600E082 RID: 57474 RVA: 0x00597344 File Offset: 0x00595544
		public IEnumerable<ExfiltrationRequirement> UnmetRequirements(string profileId)
		{
			Player alivePlayerByProfileID = Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(profileId);
			if (alivePlayerByProfileID == null)
			{
				ExfiltrationControllerClass.Instance.LogDebug("There is no {0} among registered players. Who are you?", new object[]
				{
					profileId
				});
			}
			return this.UnmetRequirements(alivePlayerByProfileID);
		}

		// Token: 0x0600E083 RID: 57475 RVA: 0x00597388 File Offset: 0x00595588
		public virtual void Proceed(Player player, bool manuallyStarted = false)
		{
			if (this._playersMetAllRequirements.Contains(player.ProfileId))
			{
				this._playersMetAllRequirements.Remove(player.ProfileId);
			}
			bool flag = !this.UnmetRequirements(player).ToArray<ExfiltrationRequirement>().Any<ExfiltrationRequirement>();
			if (flag)
			{
				if (!this._playersMetAllRequirements.Contains(player.ProfileId))
				{
					this._playersMetAllRequirements.Add(player.ProfileId);
				}
			}
			else
			{
				Action<ExfiltrationPoint, Player> onCancelExtraction = this.OnCancelExtraction;
				if (onCancelExtraction != null)
				{
					onCancelExtraction(this, player);
				}
			}
			this.FenceRep = player.Profile.FenceInfo.FenceLoyalty.ExfiltrationPriceModifier;
			this.CharismaLevel = player.Profile.Skills.Charisma.Level;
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
					this.SetStatusLogged(EExfiltrationStatus.RegularMode, "Proceed-3");
					break;
				case EExfiltrationType.SharedTimer:
					this.SetStatusLogged(EExfiltrationStatus.Countdown, "Proceed-1");
					break;
				case EExfiltrationType.Manual:
					this.SetStatusLogged(EExfiltrationStatus.AwaitsManualActivation, "Proceed-2");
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

		// Token: 0x0600E084 RID: 57476 RVA: 0x005974CC File Offset: 0x005956CC
		public void OnTriggerEnter(Collider col)
		{
			GameWorld instance = Singleton<GameWorld>.Instance;
			Player playerByCollider = instance.GetPlayerByCollider(col);
			if (playerByCollider == null)
			{
				return;
			}
			BTRPassenger btrpassenger;
			if ((instance.BtrController != null && instance.BtrController.BtrVehicle != null && instance.BtrController.BtrVehicle.IsPassenger(playerByCollider, out btrpassenger)) || playerByCollider.BtrState == EPlayerBtrState.Inside)
			{
				return;
			}
			if (ExfiltrationControllerClass.Instance.BannedPlayers.Contains(playerByCollider.Id))
			{
				return;
			}
			if (!this.InfiltrationMatch(playerByCollider))
			{
				return;
			}
			if (this.Entered.Contains(playerByCollider))
			{
				return;
			}
			this.Entered.Add(playerByCollider);
			this.Proceed(playerByCollider, false);
		}

		// Token: 0x0600E085 RID: 57477 RVA: 0x00597570 File Offset: 0x00595770
		public void OnTriggerExit(Collider col)
		{
			if (!base.enabled)
			{
				return;
			}
			Player playerByCollider = Singleton<GameWorld>.Instance.GetPlayerByCollider(col);
			if (playerByCollider == null)
			{
				return;
			}
			this.Entered.Remove(playerByCollider);
			if (!this.InfiltrationMatch(playerByCollider))
			{
				return;
			}
			Action<ExfiltrationPoint, Player> onCancelExtraction = this.OnCancelExtraction;
			if (onCancelExtraction != null)
			{
				onCancelExtraction(this, playerByCollider);
			}
			playerByCollider.ExitTriggerStatusChanged(false);
			playerByCollider.SetExfiltrationPoint(this, false);
		}

		// Token: 0x0600E086 RID: 57478 RVA: 0x0020D65A File Offset: 0x0020B85A
		public bool HasMetRequirements(string profileId)
		{
			return this._playersMetAllRequirements.Contains(profileId);
		}

		// Token: 0x0600E087 RID: 57479 RVA: 0x005975D8 File Offset: 0x005957D8
		public void ExternalSetStatus(EExfiltrationStatus targetStatus, string signature = "")
		{
			if (this._authorityToChangeStatusExternally)
			{
				ExfiltrationControllerClass.Instance.LogDebug("{0}: {1}: {2} => {3}", new object[]
				{
					this.Settings.Name,
					signature,
					this.Status,
					targetStatus
				});
				this.Status = targetStatus;
			}
		}

		// Token: 0x0600E088 RID: 57480 RVA: 0x00597634 File Offset: 0x00595834
		public void SetStatusLogged(EExfiltrationStatus targetStatus, string signature = "")
		{
			ExfiltrationControllerClass.Instance.LogDebug("{0}: {1}: {2} => {3}", new object[]
			{
				this.Settings.Name,
				signature,
				this.Status,
				targetStatus
			});
			this.Status = targetStatus;
		}

		// Token: 0x170026B9 RID: 9913
		// (get) Token: 0x0600E08A RID: 57482 RVA: 0x0020D668 File Offset: 0x0020B868
		// (set) Token: 0x0600E08B RID: 57483 RVA: 0x0020D670 File Offset: 0x0020B870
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

		// Token: 0x0600E08C RID: 57484 RVA: 0x005976FC File Offset: 0x005958FC
		[CompilerGenerated]
		public ExfiltrationRequirement method_4(ExfiltrationRequirement x)
		{
			ExfiltrationRequirement exfiltrationRequirement = (ExfiltrationRequirement)ExfiltrationRequirement.CreateRequirement(x.Requirement);
			if (exfiltrationRequirement != null)
			{
				exfiltrationRequirement.Requirement = x.Requirement;
				exfiltrationRequirement.Count = x.Count;
				exfiltrationRequirement.Id = x.Id;
				exfiltrationRequirement.RequiredSlot = x.RequiredSlot;
				exfiltrationRequirement.RequirementTip = x.RequirementTip;
				exfiltrationRequirement.Start(this);
			}
			return exfiltrationRequirement;
		}

		// Token: 0x0400A998 RID: 43416
		public Collider ExtendedCollider;

		// Token: 0x0400A999 RID: 43417
		public Switch Switch;

		// Token: 0x0400A99A RID: 43418
		private string _currentTip = "";

		// Token: 0x0400A99B RID: 43419
		protected readonly List<string> _playersMetAllRequirements = new List<string>();

		// Token: 0x0400A99C RID: 43420
		[SerializeField]
		private EExfiltrationStatus _status = EExfiltrationStatus.Pending;

		// Token: 0x0400A9A0 RID: 43424
		public float ExfiltrationStartTime;

		// Token: 0x0400A9A2 RID: 43426
		[SerializeField]
		private GameObject _root;

		// Token: 0x0400A9A3 RID: 43427
		[NonSerialized]
		public readonly List<string> QueuedPlayers = new List<string>();

		// Token: 0x0400A9A4 RID: 43428
		public ExitTriggerSettings Settings = new ExitTriggerSettings();

		// Token: 0x0400A9A5 RID: 43429
		public ExfiltrationRequirement[] Requirements = Array.Empty<ExfiltrationRequirement>();

		// Token: 0x0400A9A6 RID: 43430
		public Action<ExfiltrationPoint, Player> OnStartExtraction;

		// Token: 0x0400A9A7 RID: 43431
		public Action<ExfiltrationPoint, Player> OnCancelExtraction;

		// Token: 0x0400A9A8 RID: 43432
		public readonly GClass1628<Player> Entered = new GClass1628<Player>();

		// Token: 0x0400A9A9 RID: 43433
		public string[] EligibleEntryPoints = new string[0];

		// Token: 0x0400A9AA RID: 43434
		public bool Reusable;

		// Token: 0x0400A9AB RID: 43435
		private BoxCollider _collider;

		// Token: 0x0400A9AC RID: 43436
		private Coroutine _maxTimeCoroutine;

		// Token: 0x0400A9AD RID: 43437
		private Coroutine _minTimeCoroutine;

		// Token: 0x0400A9AE RID: 43438
		private List<Switch> _switches;

		// Token: 0x0400A9AF RID: 43439
		protected bool _authorityToChangeStatusExternally;

		// Token: 0x02003330 RID: 13104
		[CompilerGenerated]
		public class Class2649
		{
			// Token: 0x0601474F RID: 83791 RVA: 0x0025635D File Offset: 0x0025455D
			public string method_0(ExfiltrationRequirement x)
			{
				return x.GetLocalizedTip(this.profileId);
			}

			// Token: 0x040111DF RID: 70111
			public string profileId;
		}

		// Token: 0x02003331 RID: 13105
		[CompilerGenerated]
		public class Class2650
		{
			// Token: 0x06014751 RID: 83793 RVA: 0x00256373 File Offset: 0x00254573
			public bool method_0(IPlayer x)
			{
				return x.ProfileId == this.playerId;
			}

			// Token: 0x040111E0 RID: 70112
			public string playerId;
		}

		// Token: 0x02003332 RID: 13106
		[CompilerGenerated]
		public class Class2651
		{
			// Token: 0x06014753 RID: 83795 RVA: 0x0025638E File Offset: 0x0025458E
			public bool method_0(ExfiltrationRequirement x)
			{
				return !x.Met(this.player, this.exfiltrationPoint_0);
			}

			// Token: 0x040111E1 RID: 70113
			public Player player;

			// Token: 0x040111E2 RID: 70114
			public ExfiltrationPoint exfiltrationPoint_0;
		}
	}
}
